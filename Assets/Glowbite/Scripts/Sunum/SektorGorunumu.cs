using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Böcek yuvaları, kırmızı kasalar ve hedef önceliği işareti. Kuralı değiştirmez; simülasyonu gösterir.
    /// ModelYuvalari'ndaki kasa alanı boşken mevcut sandık yer tutucudur; yuva alanı boşsa yalnız zemin gölgesi çizilir.
    /// </summary>
    public sealed class SektorGorunumu : MonoBehaviour
    {
        [Header("Yer tutucular (mevcut modeller)")]
        [SerializeField] private GameObject geciciKasa;
        [SerializeField] private Material geciciKasaMat;
        [Tooltip("Bakır borunun jeneratörden uca 3B yolu; boşsa hat zemindeki simülasyon yolundan çizilir")]
        [SerializeField] private Vector3[] boruYolu;
        [Header("Sefer: jeneratör sırasıyla bakır boru ve hattın zemindeki ışığı")]
        [SerializeField] private Renderer[] hatBorulari = System.Array.Empty<Renderer>();
        [SerializeField] private Renderer[] hatIsiklari = System.Array.Empty<Renderer>();

        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        // Halka mesh'i köşe rengini doğrusal okur; çevrilmezse mercan soluk pembeye döner.
        private static readonly Color SicakMercan = ((Color)new Color32(0xFF, 0x7A, 0x52, 0xFF)).linear;
        private static readonly Color SicakSafran = Safran.linear;
        private const float NabizKalinlik = 0.07f;
        private const float FitilAtimi = 2.5f; // son parlama patlama anına denk gelir
        private static readonly Color Koyu = new Color(0.004f, 0.012f, 0.018f, 1f);

        private sealed class KasaGorseli
        {
            public Transform Kok;
            public Transform Model;
            public VfxHalka Alan;
            public VfxHalka Sayac;
        }

        private sealed class YuvaGorseli
        {
            public Transform Kok;
            public Transform Model;
            public VfxHalka Uyari;
        }

        private readonly List<KasaGorseli> _kasalar = new List<KasaGorseli>(8);
        private readonly List<YuvaGorseli> _yuvalar = new List<YuvaGorseli>(8);
        private GameObject _kok;
        private VfxHalka _isaret;
        private BakirHatGorunumu _hatlar;
        private IsikAgiGorunumu _ag;

        /// <summary>Her koşu başında yeniden kurar.</summary>
        public void Kur(DalgaSavasSimulasyonu sim, ModelYuvalari yuvalar)
        {
            Temizle();
            _kok = new GameObject("SektorGorunumu");
            GameObject kasaModel = yuvalar != null ? yuvalar.KasaPrefab : null;
            GameObject yuvaModel = yuvalar != null ? yuvalar.YuvaPrefab : null;

            foreach (PatlayanKasa k in sim.Kasalar)
            {
                var g = new KasaGorseli { Kok = Kok("KirmiziKasa_" + k.Id, k.Konum) };
                g.Model = Model(g.Kok, kasaModel, geciciKasa, geciciKasaMat, Vector3.one);
                g.Kok.rotation = Quaternion.Euler(0f, k.Id * 53f, 0f);
                // Dinlenmede halka yok: kasa kırmızı gövdesiyle ayrılır, alan yalnız fitil yanarken görünür.
                // Kabartmalı karoda alçak halka zemine gömülüp kesik çizgi gibi görünür.
                float pay = ZeminYuksekligi.Duz ? 0f : 0.09f;
                g.Alan = Halka("PatlamaAlani", g.Kok, 0.05f + pay);
                g.Sayac = Halka("PatlamaSayaci", g.Kok, 0.06f + pay);
                g.Alan.gameObject.SetActive(false);
                g.Sayac.gameObject.SetActive(false);
                _kasalar.Add(g);
            }

            foreach (BocekYuvasi y in sim.Yuvalar)
            {
                var g = new YuvaGorseli { Kok = Kok("BocekYuvasi_" + y.Id, y.Konum) };
                VfxHalka cukur = Halka("Cukur", g.Kok, 0.025f);
                cukur.Ciz(0f, 1.05f, 360f, Renk(Koyu, 0.78f), Renk(Koyu, 0.30f), Renk(Koyu, 0f));
                g.Model = Model(g.Kok, yuvaModel, null, null, Vector3.one);
                g.Uyari = Halka("YuvaUyari", g.Kok, ZeminYuksekligi.Duz ? 0.05f : 0.14f);
                g.Uyari.gameObject.SetActive(false);
                _yuvalar.Add(g);
            }

            if (sim.SeferVar) CukurlariBirlestir();
            if (sim.SeferVar) _ag = IsikAgiGorunumu.Olustur(sim, _kok.transform, hatBorulari, hatIsiklari);
            else _hatlar = BakirHatGorunumu.Olustur(sim, _kok.transform, boruYolu);
            _isaret = Halka("OncelikIsareti", _kok.transform, 0f);
            _isaret.gameObject.SetActive(false);
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            if (_kok == null) return;
            for (int i = 0; i < _kasalar.Count; i++) KasaGuncelle(_kasalar[i], sim.Kasalar[i], sim.Sabitler);
            for (int i = 0; i < _yuvalar.Count; i++) YuvaGuncelle(_yuvalar[i], sim.Yuvalar[i], sim.Sabitler);
            if (_ag != null) _ag.Guncelle(sim);
            else _hatlar.Guncelle(sim);
            IsaretGuncelle(sim);
        }

        /// <summary>Jeneratör uyandı: enerji dalgası bakır hatta dışa akar.</summary>
        public void HatUyandi(int sira) { if (_ag != null) _ag.UyanisDalgasi(sira); }

        public void HatBosaldi(System.Action<Vector3> kivilcim)
        {
            if (_ag != null) _ag.Yak(kivilcim);
            else if (_hatlar != null) _hatlar.Bosalt(kivilcim);
        }

        private void KasaGuncelle(KasaGorseli g, PatlayanKasa k, SavasSabitleri s)
        {
            if (k.Durum == KasaDurumu.Patladi)
            {
                if (g.Kok.gameObject.activeSelf) g.Kok.gameObject.SetActive(false);
                return;
            }
            bool fitil = k.Durum == KasaDurumu.Fitil;
            if (g.Alan.gameObject.activeSelf != fitil)
            {
                g.Alan.gameObject.SetActive(fitil);
                g.Sayac.gameObject.SetActive(fitil);
            }
            if (!fitil) return;

            float oran = 1f - Mathf.Clamp01(k.FitilKalan / s.KasaFitil);
            float r = s.KasaYaricap;
            // Zemin açık kalır: hasar sınırında ince halka fitil boyunca üç kez atar, içerideki tel sınıra yürür.
            float atim = Mathf.Sin(oran * FitilAtimi * Mathf.PI);
            atim *= atim;
            float kalinlik = Mathf.Lerp(0.09f, 0.17f, atim);
            g.Alan.Ciz(r - kalinlik, r, 360f, Renk(SicakMercan, 0f), Renk(SicakMercan, Mathf.Lerp(0.55f, 1f, atim)), Renk(SicakSafran, 0.25f * atim));
            float ic = Mathf.Lerp(0.7f, r - 0.1f, oran);
            g.Sayac.Ciz(ic - 0.05f, ic, 360f, Renk(SicakSafran, 0f), Renk(SicakSafran, 0.6f), Renk(SicakSafran, 0f));
            // Şişip titreyen kasa: gerilim patlamaya doğru artar.
            float nabiz = Mathf.Sin(Time.time * Mathf.Lerp(18f, 46f, oran));
            g.Model.localScale = Vector3.one * (1f + 0.22f * oran + 0.05f * nabiz);
            g.Model.localRotation = Quaternion.Euler(0f, 0f, nabiz * 5f * oran);
        }

        /// <summary>Büyük haritadaki yuva çukurları yerinden oynamaz: hepsi tek çizimdir.</summary>
        private void CukurlariBirlestir()
        {
            var parca = new List<CombineInstance>();
            Material mat = null;
            foreach (YuvaGorseli g in _yuvalar)
            {
                Transform c = g.Kok.Find("Cukur");
                if (c == null || !c.TryGetComponent(out MeshFilter f)) continue;
                mat = c.GetComponent<MeshRenderer>().sharedMaterial;
                parca.Add(new CombineInstance { mesh = f.sharedMesh, transform = _kok.transform.worldToLocalMatrix * c.localToWorldMatrix });
            }
            if (parca.Count == 0) return;
            _cukurMesh = new Mesh { name = "Cukurlar" };
            _cukurMesh.CombineMeshes(parca.ToArray(), true, true);
            var go = new GameObject("Cukurlar", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(_kok.transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = _cukurMesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            foreach (YuvaGorseli g in _yuvalar) g.Kok.Find("Cukur")?.gameObject.SetActive(false);
        }

        private Mesh _cukurMesh;

        private static void YuvaGuncelle(YuvaGorseli g, BocekYuvasi y, SavasSabitleri s)
        {
            bool uyari = y.UyariKalan > 0f;
            if (g.Uyari.gameObject.activeSelf != uyari)
            {
                g.Uyari.gameObject.SetActive(uyari);
                if (!uyari) { g.Model.localPosition = Vector3.zero; g.Model.localScale = Vector3.one; }
            }
            if (!uyari) return;

            float oran = 1f - Mathf.Clamp01(y.UyariKalan / s.YuvaUyari);
            float t = Time.time;
            float genlik = 0.03f + 0.07f * oran;
            g.Model.localPosition = new Vector3(Mathf.Sin(t * 47f) * genlik, 0f, Mathf.Cos(t * 39f) * genlik);
            g.Model.localScale = new Vector3(1f, 1f + 0.35f * oran + 0.1f * Mathf.Sin(t * 26f), 1f);
            // İnce halka uyarı boyunca çukura kapanır: süre okunur, zemin açık kalır.
            float dis = Mathf.Lerp(1.45f, 0.75f, oran);
            g.Uyari.Ciz(dis - NabizKalinlik, dis, 360f, Renk(SicakMercan, 0f), Renk(SicakMercan, 0.45f + 0.45f * oran), Renk(SicakMercan, 0f));
        }

        private void IsaretGuncelle(DalgaSavasSimulasyonu sim)
        {
            DusmanVarligi d = sim.OncelikliDusman;
            PatlayanKasa k = d == null ? sim.OncelikliKasa : null;
            bool acik = sim.OncelikKalan > 0f && (d != null || k != null);
            if (_isaret.gameObject.activeSelf != acik) _isaret.gameObject.SetActive(acik);
            if (!acik) return;

            SimVektor2 p = d != null ? d.Konum : k.Konum;
            float r = (d != null ? d.Yaricap : sim.Sabitler.KasaGovdeYaricap) + 0.55f;
            float gecen = sim.Sabitler.OncelikSuresi - sim.OncelikKalan;
            r *= 1f + 0.5f * Mathf.Clamp01(1f - gecen / 0.16f);
            _isaret.transform.position = ZeminYuksekligi.Yer(p, 0.08f);
            _isaret.transform.rotation = Quaternion.Euler(0f, Time.time * 140f, 0f);
            // Kalan süre halkanın açıklığından okunur.
            float aci = Mathf.Lerp(40f, 330f, sim.OncelikKalan / sim.Sabitler.OncelikSuresi);
            _isaret.Ciz(r * 0.8f, r, aci, Renk(Safran, 0f), Color.white, Renk(Safran, 0.9f));
        }

        public void KasaPatladi(Vector3 yer, float yaricap)
        {
            // Yalın efekt dilinde patlama alanını zemin çatlakları gösterir.
            if (VurusIsiklari.Aktif != null) return;
            Dalga(yer, yaricap, Color.white, 0.2f, 0.9f);
            Dalga(yer, yaricap * 1.15f, SicakMercan, 0.36f, 0.93f);
        }

        public void YuvadanCikti(Vector3 yer)
        {
            if (VurusIsiklari.Aktif == null) Dalga(yer, 1.15f, SicakMercan, 0.26f, 1f - NabizKalinlik / 1.15f);
        }

        /// <summary>Kabuk'un ön zırhı vuruşu kesti: vuruş yönünde kısa krem kalkan yayı.</summary>
        public void ZirhYayi(Vector3 merkez, Vector3 kaynak, float yayDerece)
        {
            Vector3 yon = kaynak - merkez;
            yon.y = 0f;
            if (_kok == null || yon.sqrMagnitude < 0.001f) return;
            VfxHalka h = Halka("ZirhYayi", _kok.transform, 0f);
            h.transform.SetPositionAndRotation(merkez + Vector3.up * 0.7f, Quaternion.LookRotation(yon.normalized));
            var krem = new Color(0.91f, 0.86f, 0.77f);
            h.Ciz(0.8f, 1.15f, yayDerece * 0.7f, Renk(krem, 0f), Renk(krem, 0.95f), Renk(krem, 0.3f));
            h.Oynat(0.18f, 0.85f);
        }

        private void Dalga(Vector3 yer, float yaricap, Color renk, float sure, float icOran)
        {
            if (_kok == null) return;
            VfxHalka h = Halka("Dalga", _kok.transform, 0f);
            h.transform.position = ZeminYuksekligi.Oturt(yer, 0.14f);
            h.Ciz(yaricap * icOran, yaricap, 360f, Renk(renk, icOran > 0f ? 0f : 0.5f), Renk(renk, 0.95f), Renk(renk, 0.3f));
            h.Oynat(sure, 0.2f);
        }

        private Transform Kok(string ad, SimVektor2 p)
        {
            Transform t = new GameObject(ad).transform;
            t.SetParent(_kok.transform, false);
            t.position = ZeminYuksekligi.Yer(p);
            return t;
        }

        private static VfxHalka Halka(string ad, Transform ebeveyn, float yukseklik)
        {
            VfxHalka h = VfxHalka.Olustur(ad, ebeveyn);
            h.transform.localPosition = Vector3.up * yukseklik;
            return h;
        }

        // Yuvaya atanan model kendi malzeme ve ölçeğiyle gelir; yer tutucu renklendirilir.
        private static Transform Model(Transform kok, GameObject atanan, GameObject gecici, Material mat, Vector3 geciciOlcek)
        {
            Transform tutucu = new GameObject("Model").transform;
            tutucu.SetParent(kok, false);
            GameObject kaynak = atanan != null ? atanan : gecici;
            if (kaynak == null) return tutucu;
            GameObject go = Instantiate(kaynak, tutucu, false);
            if (atanan != null) return tutucu;
            go.transform.localScale = Vector3.Scale(go.transform.localScale, geciciOlcek);
            if (mat == null) return tutucu;
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = mat;
            return tutucu;
        }

        private static Color Renk(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private void Temizle()
        {
            if (_cukurMesh != null) Destroy(_cukurMesh);
            _kasalar.Clear();
            _yuvalar.Clear();
            _hatlar = null;
            _ag = null;
            if (_kok == null) return;
            _kok.SetActive(false);
            Destroy(_kok);
            _kok = null;
        }

        private void OnDestroy() => Temizle();
    }
}

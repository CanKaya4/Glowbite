using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Böcek yuvaları, kırmızı kasalar ve hedef önceliği işareti. Kuralı değiştirmez; simülasyonu gösterir.
    /// ModelYuvalari'ndaki kasa/yuva alanı boşken mevcut sandık ve saksı modeli yer tutucudur.
    /// </summary>
    public sealed class SektorGorunumu : MonoBehaviour
    {
        [Header("Yer tutucular (mevcut modeller)")]
        [SerializeField] private GameObject geciciKasa;
        [SerializeField] private Material geciciKasaMat;
        [SerializeField] private GameObject geciciYuva;
        [SerializeField] private Material geciciYuvaMat;
        [SerializeField] private GameObject patlamaEfekti;

        private static readonly Color Mercan = new Color32(0xFF, 0x4F, 0x5A, 0xFF);
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color Koyu = new Color(0.05f, 0.02f, 0.07f, 1f);

        private sealed class KasaGorseli
        {
            public Transform Kok;
            public Transform Model;
            public VfxHalka Alan;
            public VfxHalka Dolgu;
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
                // Sessiz mercan halka: sıradan sandıktan ayırt edilsin.
                VfxHalka iz = Halka("Iz", g.Kok, 0.03f);
                iz.Ciz(0.55f, 0.95f, 360f, Renk(Mercan, 0f), Renk(Mercan, 0.55f), Renk(Mercan, 0f));
                g.Alan = Halka("PatlamaAlani", g.Kok, 0.05f);
                g.Dolgu = Halka("PatlamaDolgu", g.Kok, 0.06f);
                float r = sim.Sabitler.KasaYaricap;
                g.Alan.Ciz(r * 0.86f, r, 360f, Renk(Mercan, 0.1f), Renk(Mercan, 0.95f), Renk(Mercan, 0.5f));
                g.Alan.gameObject.SetActive(false);
                g.Dolgu.gameObject.SetActive(false);
                _kasalar.Add(g);
            }

            foreach (BocekYuvasi y in sim.Yuvalar)
            {
                var g = new YuvaGorseli { Kok = Kok("BocekYuvasi_" + y.Id, y.Konum) };
                VfxHalka cukur = Halka("Cukur", g.Kok, 0.025f);
                cukur.Ciz(0f, 1.5f, 360f, Renk(Koyu, 0.95f), Renk(Koyu, 0.7f), Renk(Koyu, 0f));
                g.Model = Model(g.Kok, yuvaModel, geciciYuva, geciciYuvaMat, new Vector3(1.35f, 1.35f, 0.42f));
                g.Uyari = Halka("YuvaUyari", g.Kok, 0.05f);
                g.Uyari.gameObject.SetActive(false);
                _yuvalar.Add(g);
            }

            _hatlar = BakirHatGorunumu.Olustur(sim, _kok.transform);
            _isaret = Halka("OncelikIsareti", _kok.transform, 0f);
            _isaret.gameObject.SetActive(false);
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            if (_kok == null) return;
            for (int i = 0; i < _kasalar.Count; i++) KasaGuncelle(_kasalar[i], sim.Kasalar[i], sim.Sabitler);
            for (int i = 0; i < _yuvalar.Count; i++) YuvaGuncelle(_yuvalar[i], sim.Yuvalar[i], sim.Sabitler);
            _hatlar.Guncelle(sim);
            IsaretGuncelle(sim);
        }

        public void HatBosaldi() => _hatlar?.Bosalt();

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
                g.Dolgu.gameObject.SetActive(fitil);
            }
            if (!fitil) return;

            float oran = 1f - Mathf.Clamp01(k.FitilKalan / s.KasaFitil);
            float r = s.KasaYaricap * oran;
            g.Dolgu.Ciz(0f, r, 360f, Renk(Safran, 0.35f), Renk(Mercan, 0.4f), Renk(Safran, 0.9f));
            // Şişip titreyen kasa: gerilim patlamaya doğru artar.
            float nabiz = Mathf.Sin(Time.time * Mathf.Lerp(18f, 46f, oran));
            g.Model.localScale = Vector3.one * (1f + 0.22f * oran + 0.05f * nabiz);
            g.Model.localRotation = Quaternion.Euler(0f, 0f, nabiz * 5f * oran);
        }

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
            float dis = Mathf.Lerp(2.3f, 1.35f, oran);
            g.Uyari.Ciz(dis * 0.72f, dis, 360f, Renk(Mercan, 0f), Renk(Mercan, 0.5f + 0.45f * oran), Renk(Safran, 0.25f));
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
            _isaret.transform.position = new Vector3(p.X, 0.08f, p.Y);
            _isaret.transform.rotation = Quaternion.Euler(0f, Time.time * 140f, 0f);
            // Kalan süre halkanın açıklığından okunur.
            float aci = Mathf.Lerp(40f, 330f, sim.OncelikKalan / sim.Sabitler.OncelikSuresi);
            _isaret.Ciz(r * 0.8f, r, aci, Renk(Safran, 0f), Color.white, Renk(Safran, 0.9f));
        }

        public void KasaPatladi(Vector3 yer, float yaricap)
        {
            Dalga(yer, yaricap, Color.white, 0.28f, 0f);
            Dalga(yer, yaricap * 1.25f, Mercan, 0.45f, 0.55f);
            if (patlamaEfekti == null) return;
            GameObject fx = Instantiate(patlamaEfekti, yer + Vector3.up * 0.4f, Quaternion.identity, _kok != null ? _kok.transform : null);
            Destroy(fx, 2.5f);
        }

        public void YuvadanCikti(Vector3 yer) => Dalga(yer, 1.7f, Mercan, 0.3f, 0.4f);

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
            h.transform.position = new Vector3(yer.x, 0.14f, yer.z);
            h.Ciz(yaricap * icOran, yaricap, 360f, Renk(renk, icOran > 0f ? 0f : 0.5f), Renk(renk, 0.95f), Renk(renk, 0.3f));
            h.Oynat(sure, 0.2f);
        }

        private Transform Kok(string ad, SimVektor2 p)
        {
            Transform t = new GameObject(ad).transform;
            t.SetParent(_kok.transform, false);
            t.position = new Vector3(p.X, 0f, p.Y);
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
            _kasalar.Clear();
            _yuvalar.Clear();
            _hatlar = null;
            if (_kok == null) return;
            _kok.SetActive(false);
            Destroy(_kok);
            _kok = null;
        }

        private void OnDestroy() => Temizle();
    }
}

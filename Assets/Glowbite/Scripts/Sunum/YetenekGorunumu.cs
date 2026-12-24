using System.Collections.Generic;
using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Silah ve gelişim yolu yeteneklerinin sahadaki görünümü. Kural içermez: simülasyonun olaylarını ve
    /// durumunu okur. Yer çizimleri düşman uyarılarının altındadır (sıra -1, daha alçak y) ve uyarı rengi
    /// olan mercan kullanılmaz.
    /// </summary>
    public sealed partial class YetenekGorunumu : MonoBehaviour
    {
        private const float ZeminY = 0.035f;
        private const int ZeminSira = -1;
        private const float YerTutucuKuleOlcegi = 1.05f;

        private static readonly Color Nane = new Color32(0x67, 0xE5, 0xC8, 0xFF);
        private static readonly Color Yaprak = new Color32(0x9B, 0xE8, 0x6E, 0xFF);
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color Pirinc = new Color32(0xD9, 0xA4, 0x4E, 0xFF);
        private static readonly Color Bakir = new Color32(0xE0, 0x78, 0x32, 0xFF);
        private static readonly Color Krem = new Color32(0xFF, 0xF4, 0xD6, 0xFF);
        private static readonly Color Buz = new Color32(0x7C, 0xD4, 0xFF, 0xFF);
        private static readonly Color SimsekMor = new Color32(0xB8, 0x7C, 0xFF, 0xFF);

        // Ok biçimi: ince kuyruk, dolgun baş, sivri uç.
        private static readonly AnimationCurve OkEgrisi = new AnimationCurve(
            new Keyframe(0f, 0.08f), new Keyframe(0.82f, 1f), new Keyframe(1f, 0.12f));
        private static readonly AnimationCurve DikenEgrisi = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 0f));

        private sealed class Iz
        {
            public LineRenderer Cizgi;
            public Vector3 Bas, Son;
            public float Sure, Gecen, Ucus, Genislik;
            public Color Renk;
            public bool Zemin;
        }

        private sealed class Isaret
        {
            public VfxHalka Halka;
            public LineRenderer Kristal;
            public bool Goruldu;
        }

        private static Material _mat;

        private readonly List<Iz> _izler = new List<Iz>(48);
        private readonly Stack<LineRenderer> _bosCizgiler = new Stack<LineRenderer>(24);
        private readonly Stack<LineRenderer> _bosZeminCizgiler = new Stack<LineRenderer>(16);
        private readonly Stack<VfxHalka> _bosHalkalar = new Stack<VfxHalka>(16);
        private readonly Stack<Isaret> _bosIsaretler = new Stack<Isaret>(8);
        private readonly Dictionary<int, Isaret> _isaretler = new Dictionary<int, Isaret>(16);
        private readonly List<int> _biten = new List<int>(16);
        private readonly List<VfxHalka> _kisIzleri = new List<VfxHalka>(8);
        private VfxHalka _kalkanZemin, _kalkanBel;
        private LineRenderer[] _ray;

        private GameObject _kulePrefab;
        private Material _kuleMat;
        private bool _kuleYerTutucu;
        private Transform _kule;
        private VfxHalka _kuleTaban;
        private int _kuleSeviyesi = 1;
        private float _namluY = 1f;
        private float _kuleMenzili = DalgaSavasSimulasyonu.KuleTemelMenzil;

        /// <summary>Kule modeli: ModelYuvalari doluysa o prefab, boşsa mevcut fener modeli yer tutucudur.</summary>
        public void KuleModeli(GameObject yuva, GameObject yerTutucu, Material yerTutucuMat)
        {
            _kuleYerTutucu = yuva == null;
            _kulePrefab = _kuleYerTutucu ? yerTutucu : yuva;
            _kuleMat = _kuleYerTutucu ? yerTutucuMat : null;
        }

        public void Temizle()
        {
            foreach (Transform c in transform)
            {
                c.DOKill();
                Destroy(c.gameObject);
            }
            _izler.Clear();
            _bosCizgiler.Clear();
            _bosZeminCizgiler.Clear();
            _bosHalkalar.Clear();
            _bosIsaretler.Clear();
            _isaretler.Clear();
            _kisIzleri.Clear();
            SinifTemizle();
            DonenFenerTemizle();
            _kalkanZemin = null;
            _kalkanBel = null;
            _ray = null;
            _kule = null;
            _kuleTaban = null;
            _kuleSeviyesi = 1;
        }

        // ---- Olaylar ----

        public void OlayIsle(in DalgaOlayi o, Vector3 namlu, Vector3 mira)
        {
            Vector3 bas = Yer(o.Baslangic);
            Vector3 hedef = Yer(o.Hedef);
            SinifOlayi(o, namlu, bas, hedef);
            DonenFenerOlayi(o, mira);
            switch (o.Tur)
            {
                case DalgaOlayTuru.TohumOkuAtildi:
                    OkIzi(namlu, hedef, o.Kritik);
                    break;

                case DalgaOlayTuru.DeliciArkAtisi:
                    OkIzi(namlu, hedef, true);
                    break;

                case DalgaOlayTuru.EkIgneAtildi when _eksenAtis && VurusIsiklari.Aktif != null:
                    VurusIsiklari.Aktif.Ok(namlu, null, hedef);
                    break;

                case DalgaOlayTuru.EkIgneAtildi:
                    IzEkle(bas + Vector3.up * 0.8f, hedef + Vector3.up * 0.5f, o.Kritik ? Safran : Krem, o.Kritik ? 0.2f : 0.12f, 0.2f, 0.07f, OkEgrisi);
                    if (o.Kritik) Isinlar(hedef, 6, 0.2f, 0.75f, Safran, 0.14f, 0.24f);
                    break;

                case DalgaOlayTuru.KuleKuruldu:
                    KuleKur(hedef);
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.KuleKurulumParlamasi(hedef, _kuleSeviyesi);
                    else
                    {
                        Dalga(hedef, _kuleMenzili, 0.1f, Pirinc, 0.45f, 0.2f);
                        Dalga(hedef, 1f, 0.3f, Safran, 0.3f, 0.2f, 0.3f);
                    }
                    break;

                case DalgaOlayTuru.KuleAtesEtti:
                    if (VurusIsiklari.Aktif != null)
                        VurusIsiklari.Aktif.KuleAtisi(bas + Vector3.up * _namluY, hedef + Vector3.up * 0.45f, _kuleSeviyesi, o.Kritik, _kuleSeviyesi >= 2);
                    else
                        IzEkle(bas + Vector3.up * _namluY, hedef + Vector3.up * 0.45f, o.Kritik ? Bakir : Safran, o.Kritik ? 0.13f : 0.18f, 0.18f, 0.08f, OkEgrisi);
                    break;

                case DalgaOlayTuru.KulePatladi:
                    // Yumuşak şok halkasını SavasVfxYoneticisi.Patlama çizer.
                    break;

                case DalgaOlayTuru.KuleCekti:
                    // İçe kapanan iki halka: mıknatıs.
                    float oran = DalgaSavasSimulasyonu.KuleCekimYaricapi / 0.8f;
                    Dalga(hedef, 0.8f, 0.14f, Nane, 0.45f, oran);
                    Dalga(hedef, 0.55f, 0.1f, Krem, 0.32f, oran);
                    break;

                case DalgaOlayTuru.KivilcimCakti:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.SimsekCakmasi(bas, hedef);
                    else if ((bas - hedef).sqrMagnitude < 0.01f) Carpma(hedef);
                    else Simsek(bas + Vector3.up * 0.65f, hedef + Vector3.up * 0.65f, SimsekMor, 0.18f);
                    break;

                case DalgaOlayTuru.KiragiCatladi:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.BuzCatlamasi(hedef, DalgaSavasSimulasyonu.KiragiYaricapi);
                    else Dalga(hedef, DalgaSavasSimulasyonu.KiragiYaricapi, 0.3f, Buz, 0.36f, 0.25f, 0.25f);
                    break;

                case DalgaOlayTuru.DoluYagdi:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.DoluYagisi(hedef, DalgaSavasSimulasyonu.DoluYaricapi);
                    else
                    {
                        Dalga(hedef, DalgaSavasSimulasyonu.DoluYaricapi, 0.25f, Buz, 0.4f, 0.55f, 0.2f);
                        int tane = OyuncuProfili.AzHareket ? 4 : 10;
                        for (int i = 0; i < tane; i++)
                        {
                            Vector2 r = Random.insideUnitCircle * DalgaSavasSimulasyonu.DoluYaricapi;
                            Vector3 alt = hedef + new Vector3(r.x, 0.15f, r.y);
                            IzEkle(alt + Vector3.up * Random.Range(1.8f, 2.6f), alt, Buz, 0.1f, 0.28f, 0.16f, OkEgrisi);
                        }
                    }
                    break;

                case DalgaOlayTuru.KalkanYenilendi:
                    Dalga(mira, 0.9f, 0.22f, Yaprak, 0.36f, 2.2f);
                    break;

                case DalgaOlayTuru.KalkanEmdi:
                    Dalga(mira, 1.15f, 0.3f, Krem, 0.22f, 0.7f, 0.3f);
                    break;

                case DalgaOlayTuru.DikenPatladi:
                    Dalga(hedef, DalgaSavasSimulasyonu.DikenYaricapi, 0.45f, Yaprak, 0.34f, 0.3f);
                    break;

                case DalgaOlayTuru.UgultuItti:
                    Dalga(hedef, DalgaSavasSimulasyonu.UgultuYaricapi, 0.32f, Nane, 0.42f, 0.25f, 0.12f);
                    Dalga(hedef, DalgaSavasSimulasyonu.UgultuYaricapi * 0.7f, 0.18f, Krem, 0.32f, 0.2f);
                    break;

                case DalgaOlayTuru.CanDalgasi:
                    Dalga(hedef, DalgaSavasSimulasyonu.CanDalgasiYaricapi, 0.45f, Safran, 0.5f, 0.15f, 0.18f);
                    Dalga(hedef, DalgaSavasSimulasyonu.CanDalgasiYaricapi * 0.72f, 0.2f, Krem, 0.4f, 0.1f);
                    break;

                case DalgaOlayTuru.KorSicradi:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.KorSicramasi(bas, hedef);
                    break;

                case DalgaOlayTuru.HarlamaPatladi:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.HarlamaPatlamasi(hedef, DalgaSavasSimulasyonu.HarlamaYaricapi);
                    else Dalga(hedef, DalgaSavasSimulasyonu.HarlamaYaricapi, 0.34f, Safran, 0.38f, 0.25f, 0.22f);
                    break;

                case DalgaOlayTuru.AtesCemberiYayildi:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.AtesCemberiDalgasi(mira, o.Deger / 100f);
                    else Dalga(mira, o.Deger / 100f, 0.36f, Safran, 0.50f, 0.30f);
                    break;

                case DalgaOlayTuru.BuharPatlamasi:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.BuharPatlamasi(hedef, DalgaSavasSimulasyonu.BuharYaricapi);
                    else Dalga(hedef, DalgaSavasSimulasyonu.BuharYaricapi, 0.38f, Buz, 0.44f, 0.25f, 0.28f);
                    break;

                case DalgaOlayTuru.BuzKirigi:
                    if (VurusIsiklari.Aktif != null)
                    {
                        if (o.Kritik) VurusIsiklari.Aktif.BuzKirigiPatlamasi(bas);
                        if ((bas - hedef).sqrMagnitude > 0.01f) VurusIsiklari.Aktif.BuzKiymigi(bas, hedef);
                    }
                    else if ((bas - hedef).sqrMagnitude > 0.01f)
                    {
                        IzEkle(bas + Vector3.up * 0.55f, hedef + Vector3.up * 0.5f, Buz, 0.14f, 0.22f, 0.08f, OkEgrisi);
                    }
                    break;

                case DalgaOlayTuru.SimsekKulesiSicradi:
                    if (VurusIsiklari.Aktif != null) VurusIsiklari.Aktif.SimsekKulesiArki(bas, hedef);
                    else Simsek(bas + Vector3.up * 0.65f, hedef + Vector3.up * 0.62f, SimsekMor, 0.18f);
                    break;
            }
        }

        // ---- Süren durum ----

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            Vector3 mira = Yer(sim.OyuncuKonum);
            KuleEsitle(sim);
            RayEsitle(sim);
            IsaretEsitle(sim);
            KisIziEsitle(sim);
            KalkanEsitle(sim, mira);
            SinifEsitle(sim);
            DonenFenerEsitle(sim);
            AtesVeBirlesimEsitle(sim);
        }

        private void AtesVeBirlesimEsitle(DalgaSavasSimulasyonu sim)
        {
            if (VurusIsiklari.Aktif == null) return;
            float zaman = Time.time;

            int yananAdet = 0;
            for (int i = 0; i < sim.Dusmanlar.Count && yananAdet < 16; i++)
            {
                DusmanVarligi d = sim.Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || d.YanmaKalan <= 0f) continue;
                VurusIsiklari.Aktif.YanmaGostergesi(Yer(d.Konum), d.YanmaYuku, zaman);
                yananAdet++;
            }

            for (int i = 0; i < sim.KorIzleri.Count; i++)
            {
                KorIziNoktasi iz = sim.KorIzleri[i];
                VurusIsiklari.Aktif.KorIziNoktasi(Yer(iz.Konum), iz.Kalan / DalgaSavasSimulasyonu.KorIziSuresi, zaman);
            }

            if (sim.KuleVar && sim.SimsekKulesiAktif)
            {
                VurusIsiklari.Aktif.SimsekKulesiTepesi(Yer(sim.KuleKonum) + Vector3.up * (_namluY + 0.18f), zaman);
                if (_kuleTaban != null)
                {
                    float r = 0.95f + (_kuleSeviyesi - 1) * 0.10f;
                    Color mor = SimsekMor.linear;
                    _kuleTaban.Ciz(Mathf.Max(0f, r - 0.22f), r, 360f, Saydam(mor, 0.28f), Saydam(mor, 0.95f), Saydam(mor, 0.65f));
                }
            }
        }

        private void KuleEsitle(DalgaSavasSimulasyonu sim)
        {
            _kuleSeviyesi = Mathf.Max(1, sim.DalSeviyesi("E"));
            if (!sim.KuleVar)
            {
                if (_kule != null) _kule.gameObject.SetActive(false);
                return;
            }
            _kuleMenzili = sim.KuleMenzili;
            Vector3 p = Yer(sim.KuleKonum);
            if (_kule == null) KuleKur(p);
            if (_kule == null) return;
            _kule.gameObject.SetActive(true);
            _kule.position = p;
            float hedefOlcek = 1f + Mathf.Max(0, _kuleSeviyesi - 1) * 0.11f;
            if (!DOTween.IsTweening(_kule) && Mathf.Abs(_kule.localScale.x - hedefOlcek) > 0.01f)
            {
                _kule.DOScale(hedefOlcek, 0.22f).SetEase(Ease.OutBack);
            }
        }

        private void KuleKur(Vector3 konum)
        {
            if (_kulePrefab == null) return;
            if (_kule == null)
            {
                _kule = new GameObject("CepKulesi").transform;
                _kule.SetParent(transform, false);
                _kule.position = konum;

                GameObject model = Instantiate(_kulePrefab, _kule, false);
                model.transform.localPosition = Vector3.zero;
                if (_kuleYerTutucu) model.transform.localScale = Vector3.one * YerTutucuKuleOlcegi;
                float tepe = 1f;
                foreach (Renderer r in model.GetComponentsInChildren<Renderer>(true))
                {
                    if (_kuleMat != null) r.sharedMaterial = _kuleMat;
                    r.receiveShadows = false;
                    tepe = Mathf.Max(tepe, r.bounds.max.y);
                }
                _namluY = Mathf.Max(1f, tepe - konum.y) * 0.85f;

                // Taban halkası kuleyi sahne dekorundaki fenerlerden ayırır.
                _kuleTaban = Halka("KuleTabani", _kule, 0.95f, 0.22f, Safran, 0.25f);
                _kuleTaban.transform.localPosition = new Vector3(0f, ZeminY, 0f);
            }
            float hedefOlcek = 1f + Mathf.Max(0, _kuleSeviyesi - 1) * 0.11f;
            if (_kuleTaban != null)
            {
                float r = 0.95f + (_kuleSeviyesi - 1) * 0.10f;
                Color taban = Color.Lerp(Safran, Bakir, Mathf.Clamp01((_kuleSeviyesi - 1) / 4f)).linear;
                _kuleTaban.Ciz(Mathf.Max(0f, r - 0.22f), r, 360f, Saydam(taban, 0.25f), Saydam(taban, 0.95f), Saydam(taban, 0.6f));
            }
            _kule.gameObject.SetActive(true);
            _kule.position = konum;
            _kule.DOKill();
            _kule.localScale = Vector3.one * (0.35f * hedefOlcek);
            _kule.DOScale(hedefOlcek, 0.24f).SetEase(Ease.OutBack);
        }

        private void RayEsitle(DalgaSavasSimulasyonu sim)
        {
            bool acik = sim.RayKalan > 0f;
            if (!acik)
            {
                if (_ray != null) foreach (LineRenderer lr in _ray) lr.enabled = false;
                return;
            }
            const int Travers = 6;
            if (_ray == null)
            {
                _ray = new LineRenderer[3 + Travers];
                for (int i = 0; i < _ray.Length; i++) _ray[i] = Cizgi("Ray", Krem, 0.1f, true);
                _ray[0].numCapVertices = 0;
            }

            Vector3 bas = Yer(sim.RayBaslangic) + Vector3.up * ZeminY;
            Vector3 son = Yer(sim.RayBitis) + Vector3.up * ZeminY;
            Vector3 yon = (son - bas).normalized;
            Vector3 yan = new Vector3(yon.z, 0f, -yon.x);
            float a = Mathf.Clamp01(sim.RayKalan / 0.4f);
            float yari = DalgaSavasSimulasyonu.RayYariGenislik;

            CizgiAyarla(_ray[0], bas, son, yari * 2f, Saydam(Bakir, 0.3f * a));
            CizgiAyarla(_ray[1], bas + yan * (yari * 0.62f), son + yan * (yari * 0.62f), 0.11f, Saydam(Safran, a));
            CizgiAyarla(_ray[2], bas - yan * (yari * 0.62f), son - yan * (yari * 0.62f), 0.11f, Saydam(Safran, a));
            for (int i = 0; i < Travers; i++)
            {
                Vector3 m = Vector3.Lerp(bas, son, (i + 0.5f) / Travers);
                CizgiAyarla(_ray[3 + i], m - yan * (yari * 0.85f), m + yan * (yari * 0.85f), 0.08f, Saydam(Pirinc, 0.85f * a));
            }
        }

        private void IsaretEsitle(DalgaSavasSimulasyonu sim)
        {
            if (VurusIsiklari.Aktif != null)
            {
                if (_isaretler.Count > 0)
                {
                    foreach (KeyValuePair<int, Isaret> kv in _isaretler)
                    {
                        kv.Value.Halka.gameObject.SetActive(false);
                        kv.Value.Kristal.gameObject.SetActive(false);
                        _bosIsaretler.Push(kv.Value);
                    }
                    _isaretler.Clear();
                }
                int sogukAdet = 0;
                for (int n = 0; n < sim.Dusmanlar.Count && sogukAdet < 16; n++)
                {
                    DusmanVarligi d = sim.Dusmanlar[n];
                    if (!d.Hayatta || d.Gomulu || d.IsaretKalan <= 0f) continue;
                    VurusIsiklari.Aktif.SogukIsaretGostergesi(Yer(d.Konum), d.Yaricap, Time.time);
                    sogukAdet++;
                }
                return;
            }

            foreach (Isaret i in _isaretler.Values) i.Goruldu = false;
            for (int n = 0; n < sim.Dusmanlar.Count; n++)
            {
                DusmanVarligi d = sim.Dusmanlar[n];
                if (!d.Hayatta || d.Gomulu || d.IsaretKalan <= 0f) continue;
                if (!_isaretler.TryGetValue(d.Id, out Isaret i))
                {
                    if (_bosIsaretler.Count > 0)
                    {
                        i = _bosIsaretler.Pop();
                        i.Halka.gameObject.SetActive(true);
                        i.Kristal.gameObject.SetActive(true);
                        Color r = Buz.linear;
                        i.Halka.Ciz(Mathf.Max(0f, d.Yaricap + 0.28f - 0.16f), d.Yaricap + 0.28f, 360f, Saydam(r, 0.3f), Saydam(r, 1f), Saydam(r, 0.6f));
                    }
                    else
                    {
                        i = new Isaret
                        {
                            Halka = Halka("SogukIsaret", transform, d.Yaricap + 0.28f, 0.16f, Buz, 0.3f),
                            Kristal = KarTanesi(0.24f)
                        };
                    }
                    _isaretler[d.Id] = i;
                }
                i.Goruldu = true;
                Vector3 p = Yer(d.Konum);
                i.Halka.transform.position = p + Vector3.up * (ZeminY + 0.004f);
                i.Kristal.transform.position = p + Vector3.up * (1.05f + d.Yaricap * 0.6f);
                i.Kristal.transform.rotation = Quaternion.Euler(90f, Time.time * 60f + d.Id * 37f, 0f);
            }

            _biten.Clear();
            foreach (KeyValuePair<int, Isaret> kv in _isaretler) if (!kv.Value.Goruldu) _biten.Add(kv.Key);
            foreach (int id in _biten)
            {
                Isaret eski = _isaretler[id];
                eski.Halka.gameObject.SetActive(false);
                eski.Kristal.gameObject.SetActive(false);
                _bosIsaretler.Push(eski);
                _isaretler.Remove(id);
            }
        }

        private void KisIziEsitle(DalgaSavasSimulasyonu sim)
        {
            while (_kisIzleri.Count < sim.KisIzleri.Count)
                _kisIzleri.Add(Halka("KisIzi", transform, DalgaSavasSimulasyonu.KisIziYaricapi, 0.14f, Buz, 0.2f));
            Color buz = Buz.linear;
            for (int i = 0; i < _kisIzleri.Count; i++)
            {
                bool acik = i < sim.KisIzleri.Count;
                _kisIzleri[i].gameObject.SetActive(acik);
                if (!acik) continue;
                KisIzi iz = sim.KisIzleri[i];
                float a = Mathf.Clamp01(iz.Kalan / 0.3f);
                float r = DalgaSavasSimulasyonu.KisIziYaricapi;
                _kisIzleri[i].transform.position = Yer(iz.Konum) + Vector3.up * (ZeminY - 0.008f);
                _kisIzleri[i].Ciz(0f, r, 360f, Saydam(buz, 0.1f * a), Saydam(buz, 0.32f * a), Saydam(buz, 0.6f * a));
            }
        }

        private void KalkanEsitle(DalgaSavasSimulasyonu sim, Vector3 mira)
        {
            // Orman'da ayak altına halka çizilmez: kalkanı can yazısındaki +N ve darbe anındaki ışık yayı anlatır.
            if (VurusIsiklari.Aktif != null) return;
            bool acik = sim.Kalkan > 0;
            if (_kalkanZemin == null)
            {
                if (!acik) return;
                _kalkanZemin = Halka("KalkanZemin", transform, 0.95f, 0.26f, Yaprak, 0.1f);
                _kalkanBel = Halka("KalkanBel", transform, 0.78f, 0.12f, Krem, 0f);
            }
            _kalkanZemin.gameObject.SetActive(acik);
            _kalkanBel.gameObject.SetActive(acik);
            if (!acik) return;

            float dolu = Mathf.Clamp01(sim.Kalkan / (float)DalgaSavasSimulasyonu.KalkanSiniri);
            float nabiz = OyuncuProfili.AzHareket ? 0f : Mathf.Sin(Time.time * 4f);
            float a = Mathf.Lerp(0.7f, 1f, dolu) + 0.08f * nabiz;
            Color dis = Yaprak.linear;
            Color ic = Krem.linear;
            _kalkanZemin.transform.position = mira + Vector3.up * (ZeminY + 0.006f);
            _kalkanZemin.Ciz(0.68f, 0.95f, 360f, Saydam(dis, 0.05f), Saydam(ic, a), Saydam(dis, 0.7f * a));
            _kalkanBel.transform.position = mira + Vector3.up * (0.85f + 0.04f * nabiz);
            _kalkanBel.Ciz(0.66f, 0.78f, 360f, Saydam(dis, 0f), Saydam(ic, 0.75f * a), Saydam(dis, 0.3f * a));
        }

        // ---- Çizim parçaları ----

        private void Update()
        {
            for (int i = _izler.Count - 1; i >= 0; i--)
            {
                Iz z = _izler[i];
                z.Gecen += Time.deltaTime;
                float t = z.Gecen / z.Sure;
                if (t >= 1f || z.Cizgi == null)
                {
                    if (z.Cizgi != null)
                    {
                        z.Cizgi.gameObject.SetActive(false);
                        (z.Zemin ? _bosZeminCizgiler : _bosCizgiler).Push(z.Cizgi);
                    }
                    _izler.RemoveAt(i);
                    continue;
                }
                if (z.Ucus > 0f)
                {
                    float u = Mathf.Clamp01(z.Gecen / z.Ucus);
                    z.Cizgi.SetPosition(1, Vector3.Lerp(z.Bas, z.Son, 1f - (1f - u) * (1f - u)));
                }
                Boya(z.Cizgi, Saydam(z.Renk, z.Renk.a * (1f - t * t)));
                z.Cizgi.widthMultiplier = z.Genislik * (1f - 0.55f * t);
            }
        }

        private void OkIzi(Vector3 namlu, Vector3 ucYer, bool ark)
        {
            Vector3 uc = new Vector3(ucYer.x, ucYer.y + (ZeminYuksekligi.Duz ? namlu.y * 0.8f : 0.75f), ucYer.z);
            if (ark)
            {
                IzEkle(namlu, uc, Saydam(Safran, 0.85f), 0.46f, 0.34f, 0.11f, OkEgrisi);
                IzEkle(namlu, uc, Krem, 0.14f, 0.34f, 0.11f, OkEgrisi);
                return;
            }
            IzEkle(namlu, uc, Saydam(Yaprak, 0.8f), 0.3f, 0.26f, 0.1f, OkEgrisi);
            IzEkle(namlu, uc, Krem, 0.09f, 0.26f, 0.1f, OkEgrisi);
        }

        private void Carpma(Vector3 hedef)
        {
            int adet = OyuncuProfili.AzHareket ? 1 : 3;
            for (int i = 0; i < adet; i++)
            {
                Vector2 r = Random.insideUnitCircle * 0.55f;
                Simsek(hedef + new Vector3(r.x, 2f, r.y), hedef + Vector3.up * 0.45f, SimsekMor, 0.18f);
            }
            Dalga(hedef, 0.7f, 0.14f, SimsekMor, 0.22f, 0.3f);
        }

        private void Simsek(Vector3 bas, Vector3 son) => Simsek(bas, son, Buz, 0.18f);

        // Kırık çizgi: dışta renk, içte beyaz çekirdek.
        private void Simsek(Vector3 bas, Vector3 son, Color renk, float genislik)
        {
            const int Nokta = 7;
            var p = new Vector3[Nokta];
            Vector3 yan = Vector3.Cross((son - bas).normalized, Vector3.up);
            if (yan.sqrMagnitude < 0.01f) yan = Vector3.right;
            yan.Normalize();
            for (int i = 0; i < Nokta; i++)
            {
                float sapma = i == 0 || i == Nokta - 1 ? 0f : Random.Range(0.1f, 0.28f) * (i % 2 == 0 ? 1f : -1f);
                p[i] = Vector3.Lerp(bas, son, i / (Nokta - 1f)) + yan * sapma;
            }
            Kirik(p, renk, genislik);
            Kirik(p, Color.white, genislik * 0.34f);
        }

        private void Kirik(Vector3[] p, Color renk, float genislik)
        {
            LineRenderer lr = CizgiAl("Simsek", renk, genislik, false);
            lr.positionCount = p.Length;
            lr.SetPositions(p);
            _izler.Add(new Iz { Cizgi = lr, Sure = 0.22f, Genislik = genislik, Renk = renk, Zemin = false });
        }

        private void IzEkle(Vector3 bas, Vector3 son, Color renk, float genislik, float sure, float ucus, AnimationCurve egri, bool zemin = false)
        {
            LineRenderer lr = CizgiAl("Iz", renk, genislik, zemin);
            lr.positionCount = 2;
            lr.widthCurve = egri;
            lr.widthMultiplier = genislik;
            lr.SetPosition(0, bas);
            lr.SetPosition(1, ucus > 0f ? bas : son);
            _izler.Add(new Iz { Cizgi = lr, Bas = bas, Son = son, Sure = sure, Ucus = ucus, Genislik = genislik, Renk = renk, Zemin = zemin });
        }

        private LineRenderer CizgiAl(string ad, Color renk, float genislik, bool zemin)
        {
            Stack<LineRenderer> havuz = zemin ? _bosZeminCizgiler : _bosCizgiler;
            while (havuz.Count > 0)
            {
                LineRenderer lr = havuz.Pop();
                if (lr == null) continue;
                lr.gameObject.SetActive(true);
                lr.widthMultiplier = genislik;
                Boya(lr, renk);
                return lr;
            }
            return Cizgi(ad, renk, genislik, zemin);
        }

        private void Isinlar(Vector3 merkez, int adet, float ic, float dis, Color renk, float genislik, float sure)
        {
            Vector3 y = Vector3.up * (ZeminY + 0.008f);
            float kayma = Random.Range(0f, 6.28f);
            for (int i = 0; i < adet; i++)
            {
                float aci = kayma + i * Mathf.PI * 2f / adet;
                Vector3 yon = new Vector3(Mathf.Cos(aci), 0f, Mathf.Sin(aci));
                IzEkle(merkez + yon * ic + y, merkez + yon * dis + y, renk, genislik, sure, sure * 0.4f, DikenEgrisi, true);
            }
        }

        private void Dalga(Vector3 konum, float yaricap, float kalinlik, Color renk, float sure, float buyumeBas, float dolgu = 0f)
        {
            // Yalın efekt dilinde dalga ince ve soluk bir izdir; dolgu yoktur.
            if (VurusIsiklari.Aktif != null) { kalinlik = Mathf.Min(kalinlik * 0.4f, 0.09f); dolgu = 0f; renk = Color.Lerp(renk, Color.black, 0.35f); }
            // Dış kenar saydama söner: alan etkisi sert çizgi yerine yumuşak dalga gibi açılır.
            VfxHalka h = null;
            while (_bosHalkalar.Count > 0 && h == null) h = _bosHalkalar.Pop();
            if (h != null)
            {
                Color r = renk.linear;
                h.Ciz(Mathf.Max(0f, yaricap - kalinlik), yaricap, 360f, Saydam(r, dolgu), Saydam(r, 1f), Saydam(r, 0f));
            }
            else h = Halka("Dalga", transform, yaricap, kalinlik, renk, dolgu, 0f);
            h.transform.position = ZeminYuksekligi.Oturt(konum, ZeminY);
            h.Oynat(sure, buyumeBas, 0f, x => { if (x != null) _bosHalkalar.Push(x); });
        }

        private static VfxHalka Halka(string ad, Transform ebeveyn, float yaricap, float kalinlik, Color renk, float dolgu, float disKenar = 0.6f)
        {
            VfxHalka h = VfxHalka.Olustur(ad, ebeveyn);
            h.GetComponent<MeshRenderer>().sortingOrder = ZeminSira;
            Color r = renk.linear;
            h.Ciz(Mathf.Max(0f, yaricap - kalinlik), yaricap, 360f, Saydam(r, dolgu), Saydam(r, 1f), Saydam(r, disKenar));
            return h;
        }

        private LineRenderer KarTanesi(float yaricap)
        {
            LineRenderer lr = Cizgi("KarTanesi", Krem, 0.055f, false);
            lr.useWorldSpace = false;
            lr.alignment = LineAlignment.TransformZ;
            lr.positionCount = 13;
            for (int i = 0; i < 13; i++)
            {
                float aci = (i / 2) * Mathf.PI / 3f;
                lr.SetPosition(i, i % 2 == 0 ? Vector3.zero : new Vector3(Mathf.Cos(aci), Mathf.Sin(aci), 0f) * yaricap);
            }
            Boya(lr, Buz);
            return lr;
        }

        private LineRenderer Cizgi(string ad, Color renk, float genislik, bool zemin)
        {
            LineRenderer lr;
            if (zemin)
            {
                lr = UyariHatti.CizgiKur(ad, transform, ZeminSira);
            }
            else
            {
                if (_mat == null) _mat = new Material(Shader.Find("Sprites/Default"));
                var go = new GameObject(ad);
                go.transform.SetParent(transform, false);
                lr = go.AddComponent<LineRenderer>();
                lr.useWorldSpace = true;
                lr.positionCount = 2;
                lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                lr.receiveShadows = false;
                lr.sharedMaterial = _mat;
            }
            lr.numCapVertices = 4;
            lr.widthMultiplier = genislik;
            Boya(lr, renk);
            return lr;
        }

        private static void CizgiAyarla(LineRenderer lr, Vector3 bas, Vector3 son, float genislik, Color renk)
        {
            lr.enabled = true;
            lr.widthMultiplier = genislik;
            UyariHatti.ZeminiIzle(lr, bas, son);
            Boya(lr, renk);
        }

        private static void Boya(LineRenderer lr, Color renk)
        {
            lr.startColor = renk;
            lr.endColor = renk;
        }

        private static Color Saydam(Color c, float a)
        {
            c.a = a;
            return c;
        }

        private static Vector3 Yer(SimVektor2 v) => ZeminYuksekligi.Yer(v);
    }
}

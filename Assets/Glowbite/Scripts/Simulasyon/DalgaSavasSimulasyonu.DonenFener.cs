using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Dönen Fenerler yan silahı (F1..F4) ve Fener Çemberi evrimi.
    // Sayılar TasarimVerisi/kurallar.json "orbitLantern" ile aynıdır (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const int FenerTemelAdet = 2;
        public const int FenerUcuncuAdet = 3;
        public const int FenerTemelHasar = 16;
        public const int FenerUcuncuHasar = 20;
        public const int FenerFirlamaHasarEki = 10;
        public const float FenerTemelYaricap = 1.95f;
        public const float FenerGenisYaricapEki = 0.70f;
        public const float FenerTemelAciHizi = 2.6f;
        public const float FenerGenisHizCarpani = 1.35f;
        public const float FenerTemasYaricapi = 0.42f;
        public const float FenerHedefBekleme = 0.45f;
        public const float FenerFirlamaBekleme = 0.28f;
        public const float FenerTemelItme = 0.28f;
        public const float FenerGucluItme = 1.4f;
        public const float FenerFirlamaPeriyodu = 4.5f;
        public const float FenerFirlamaSuresi = 0.75f;
        public const float FenerFirlamaEkYaricap = 2.2f;
        public const float FenerFirlamaHizCarpani = 1.65f;

        private const float IkiPi = (float)(Math.PI * 2.0);

        public bool DonenFenerAktif { get; private set; }
        public int DonenFenerAdedi => DonenFenerAktif ? (KartSecildiMi("F2") ? FenerUcuncuAdet : FenerTemelAdet) : 0;
        public float DonenFenerYaricapi => FenerTemelYaricap + (KartSecildiMi("F3") ? FenerGenisYaricapEki : 0f);
        public float DonenFenerAciHizi => FenerTemelAciHizi * (KartSecildiMi("F3") ? FenerGenisHizCarpani : 1f);
        public float DonenFenerAnlikYaricap { get; private set; }
        public float DonenFenerAcisi => _fenerAci;
        public bool FenerFirlamaSuruyor => _fenerFirlamaKalan > 0f;
        public float FenerFirlamaOrani => FenerFirlamaSuruyor ? 1f - (_fenerFirlamaKalan / FenerFirlamaSuresi) : 0f;

        private float _fenerAci;
        private float _fenerFirlamaSoguma;
        private float _fenerFirlamaKalan;
        private readonly Dictionary<int, float> _fenerVurusBekleme = new Dictionary<int, float>(24);
        private readonly List<int> _fenerSil = new List<int>(24);
        private readonly List<int> _fenerGuncelle = new List<int>(24);

        public SimVektor2 DonenFenerKonumu(int indeks)
        {
            int adet = DonenFenerAdedi;
            if (adet <= 0) return OyuncuKonum;
            float aci = _fenerAci + (IkiPi * indeks / adet);
            return OyuncuKonum + new SimVektor2((float)Math.Cos(aci), (float)Math.Sin(aci)) * DonenFenerAnlikYaricap;
        }

        private void DonenFenerSifirla()
        {
            DonenFenerAktif = false;
            DonenFenerAnlikYaricap = FenerTemelYaricap;
            _fenerAci = 0f;
            _fenerFirlamaSoguma = FenerFirlamaPeriyodu;
            _fenerFirlamaKalan = 0f;
            _fenerVurusBekleme.Clear();
            _fenerSil.Clear();
            _fenerGuncelle.Clear();
        }

        private void DonenFenerKartUygulandi()
        {
            _fenerVurusBekleme.Clear();
            if (!FenerFirlamaSuruyor) DonenFenerAnlikYaricap = DonenFenerYaricapi;
            if (FenerCemberiAktif)
            {
                _fenerFirlamaSoguma = Math.Min(_fenerFirlamaSoguma, 0.25f);
            }
        }

        private void DonenFenerIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!DonenFenerAktif) return;

            if (_fenerVurusBekleme.Count > 0)
            {
                _fenerSil.Clear();
                _fenerGuncelle.Clear();
                foreach (KeyValuePair<int, float> kv in _fenerVurusBekleme)
                {
                    if (kv.Value - dt <= 0f) _fenerSil.Add(kv.Key);
                    else _fenerGuncelle.Add(kv.Key);
                }
                for (int i = 0; i < _fenerGuncelle.Count; i++)
                {
                    int id = _fenerGuncelle[i];
                    _fenerVurusBekleme[id] -= dt;
                }
                for (int i = 0; i < _fenerSil.Count; i++)
                {
                    _fenerVurusBekleme.Remove(_fenerSil[i]);
                }
            }

            if (FenerCemberiAktif)
            {
                if (_fenerFirlamaKalan > 0f)
                {
                    _fenerFirlamaKalan = Math.Max(0f, _fenerFirlamaKalan - dt);
                }
                else
                {
                    _fenerFirlamaSoguma -= dt;
                    if (_fenerFirlamaSoguma <= 0f)
                    {
                        _fenerFirlamaKalan = FenerFirlamaSuresi;
                        _fenerFirlamaSoguma = FenerFirlamaPeriyodu;
                        _fenerVurusBekleme.Clear();
                        olaylar?.Add(new DalgaOlayi(
                            DalgaOlayTuru.FenerCemberiFirladi,
                            DonenFenerAdedi,
                            OyuncuKonum,
                            OyuncuKonum,
                            (int)Math.Round((DonenFenerYaricapi + FenerFirlamaEkYaricap) * 100f),
                            true));
                    }
                }
            }

            float ekYaricap = FenerFirlamaSuruyor
                ? (float)Math.Sin(FenerFirlamaOrani * Math.PI) * FenerFirlamaEkYaricap
                : 0f;
            DonenFenerAnlikYaricap = DonenFenerYaricapi + ekYaricap;

            float hizCarpani = FenerFirlamaSuruyor ? FenerFirlamaHizCarpani : 1f;
            _fenerAci += DonenFenerAciHizi * hizCarpani * dt;
            if (_fenerAci >= IkiPi) _fenerAci -= IkiPi;

            int adet = DonenFenerAdedi;
            int hasar = (KartSecildiMi("F2") ? FenerUcuncuHasar : FenerTemelHasar) + (FenerFirlamaSuruyor ? FenerFirlamaHasarEki : 0);
            bool gucluItme = KartSecildiMi("F4");
            float itme = gucluItme ? FenerGucluItme : FenerTemelItme;
            float bekleme = FenerFirlamaSuruyor ? FenerFirlamaBekleme : FenerHedefBekleme;

            for (int f = 0; f < adet; f++)
            {
                SimVektor2 fenerKonum = DonenFenerKonumu(f);

                for (int k = 0; k < Kasalar.Count; k++)
                {
                    PatlayanKasa kasa = Kasalar[k];
                    if (kasa.Durum != KasaDurumu.Hazir) continue;
                    if (SimVektor2.Mesafe(fenerKonum, kasa.Konum) <= FenerTemasYaricapi + Sabitler.KasaGovdeYaricap)
                    {
                        KasaAtesle(kasa, olaylar);
                    }
                }

                for (int i = 0; i < Dusmanlar.Count; i++)
                {
                    DusmanVarligi d = Dusmanlar[i];
                    if (!d.Hayatta || d.Gomulu || _fenerVurusBekleme.ContainsKey(d.Id)) continue;
                    if (SimVektor2.Mesafe(fenerKonum, d.Konum) > FenerTemasYaricapi + d.Yaricap) continue;

                    _fenerVurusBekleme[d.Id] = bekleme;
                    bool vurgulu = gucluItme || FenerFirlamaSuruyor;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DonenFenerVurdu, d.Id, fenerKonum, d.Konum, hasar, vurgulu));
                    DusmanaHasarVer(d, hasar, OyuncuKonum, vurgulu, olaylar, itme);
                    if (KorHalkasiAktif && d.Hayatta) YanmaUygula(d, olaylar);
                }
            }
        }
    }
}

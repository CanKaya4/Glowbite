using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Koruyucu yolu: K2 Yaprak Zırh, K3 Diken, K4 Emniyet, K5 Uğultu, Çan Kabuğu (K1 ana dosyada).
    // Sayılar kurallar.json "guard" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const int KalkanMiktari = 10;
        public const float KalkanAraligi = 8f;
        public const int KalkanSiniri = 25;
        public const int DikenHasari = 18;
        public const float DikenYaricapi = 2f;
        public const float DikenBekleme = 2f;
        public const float EmniyetCarpani = 1.15f;
        public const float UgultuAraligi = 6f;
        public const float UgultuYaricapi = 2.5f;
        public const float UgultuItme = 1f;
        public const int UgultuHasari = 10;
        public const int CanDalgasiHasari = 32;
        public const float CanDalgasiYaricapi = 3f;
        public const float CanDalgasiBekleme = 3f;
        /// <summary>Yaprak Zırh alınmadıysa Çan Kabuğu bu aralıkla çalar.</summary>
        public const float CanDalgasiZamanlayici = 6f;

        /// <summary>Candan önce harcanan kalkan: Yaprak Zırh payı ve Parlak Hücum'un süreli payı.</summary>
        public int Kalkan => _kalkan + _geciciKalkan;

        private int _kalkan;
        private float _kalkanSoguma;
        private float _dikenSoguma;
        private float _ugultuSoguma;
        private float _canSoguma;
        private float _canZaman;
        private bool _dikenBekliyor;

        private void KoruyucuSifirla()
        {
            _kalkan = 0;
            _kalkanSoguma = 0f;
            _dikenSoguma = 0f;
            _ugultuSoguma = 0f;
            _canSoguma = 0f;
            _canZaman = 0f;
            _dikenBekliyor = false;
        }

        private int EmniyetliHasar(int hasar) =>
            Kalkan > 0 && KartSecildiMi("K4") ? (int)Math.Round(hasar * EmniyetCarpani) : hasar;

        /// <summary>Kalkanın soğurduğunu düşer; cana kalan hasarı döndürür.</summary>
        private int KalkanSogur(int hasar, SimVektor2 kaynak, List<DalgaOlayi> olaylar)
        {
            if (KartSecildiMi("K3")) _dikenBekliyor = true;
            int emilen = Math.Min(Kalkan, hasar);
            if (emilen <= 0) return hasar;
            // Süreli pay önce harcanır.
            int gecici = Math.Min(_geciciKalkan, emilen);
            _geciciKalkan -= gecici;
            _kalkan -= emilen - gecici;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KalkanEmdi, 0, kaynak, OyuncuKonum, emilen));
            return hasar - emilen;
        }

        private void KoruyucuIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (_dikenSoguma > 0f) _dikenSoguma -= dt;
            if (_canSoguma > 0f) _canSoguma -= dt;

            if (KartSecildiMi("K2"))
            {
                _kalkanSoguma -= dt;
                if (_kalkanSoguma <= 0f)
                {
                    _kalkanSoguma = KalkanAraligi;
                    _kalkan = Math.Min(KalkanSiniri, _kalkan + KalkanMiktari);
                    _geciciKalkan = Math.Min(_geciciKalkan, KalkanSiniri - _kalkan);
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KalkanYenilendi, 0, OyuncuKonum, OyuncuKonum, Kalkan));
                    if (CanKabuguAktif) CanDalgasi(olaylar);
                }
            }
            else if (CanKabuguAktif)
            {
                _canZaman -= dt;
                if (_canZaman <= 0f && !Gizli)
                {
                    _canZaman = CanDalgasiZamanlayici;
                    CanDalgasi(olaylar);
                }
            }

            // Diken, vuruşu yapan adımın sonunda patlar: düşman döngüsü ortasında liste değişmez.
            if (_dikenBekliyor)
            {
                _dikenBekliyor = false;
                if (_dikenSoguma <= 0f)
                {
                    _dikenSoguma = DikenBekleme;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DikenPatladi, 0, OyuncuKonum, OyuncuKonum, DikenHasari, true));
                    AlanHasari(OyuncuKonum, DikenYaricapi, DikenHasari, null, olaylar);
                }
            }

            if (KartSecildiMi("K5"))
            {
                _ugultuSoguma -= dt;
                if (_ugultuSoguma <= 0f && !Gizli)
                {
                    _ugultuSoguma = UgultuAraligi;
                    Ugultu(olaylar);
                }
            }
        }

        private void CanDalgasi(List<DalgaOlayi> olaylar)
        {
            if (_canSoguma > 0f || Gizli) return;
            _canSoguma = CanDalgasiBekleme;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CanDalgasi, 0, OyuncuKonum, OyuncuKonum, CanDalgasiHasari, true));
            AlanHasari(OyuncuKonum, CanDalgasiYaricapi, CanDalgasiHasari, null, olaylar);
        }

        // Küçükler itilir; boss ve Kabuk yalnız yerinde kalır (hasar da almaz).
        private void Ugultu(List<DalgaOlayi> olaylar)
        {
            int sayi = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || ElitMi(d.Tur)) continue;
                SimVektor2 ara = d.Konum - OyuncuKonum;
                float mesafe = ara.Uzunluk;
                if (mesafe - d.Yaricap > UgultuYaricapi) continue;
                sayi++;
                SimVektor2 yon = mesafe > 1e-4f ? ara / mesafe : SimVektor2.Ileri;
                DusmanaHasarVer(d, UgultuHasari, OyuncuKonum, false, olaylar, 0f);
                if (!d.Hayatta || d.Hucumda || d.HucumHazirligi) continue;
                d.ItmeKalan = 0f;
                d.Konum = EngellerdenCikar(d.Konum + yon * UgultuItme, d.Yaricap);
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.UgultuItti, 0, OyuncuKonum, OyuncuKonum, sayi));
        }
    }
}

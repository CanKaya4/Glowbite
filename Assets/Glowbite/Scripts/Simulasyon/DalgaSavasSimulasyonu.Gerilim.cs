using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    public enum AvciDurumu
    {
        /// <summary>Ortada yok; oyalanma sayacı işler veya duraklar.</summary>
        Yok = 0,
        /// <summary>Uyarı verildi, henüz belirmedi.</summary>
        Yaklasiyor = 1,
        Kovaliyor = 2
    }

    // İntikam Böceği ve Gece Avcısı. İkisi de haritaya bağlıdır (SektorHaritasi.IntikamVar / GeceAvcisi);
    // kapalı haritada hiçbir sayı değişmez. Veri: kurallar.json "revengeBug" ve "nightHunter" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        // Kendi kimlik aralığı: Bit üçlüleri kimlikten gruplanır, araya giren onları kaydırmasın.
        private const int IntikamKimlik = 600000;
        private const int AvciKimlikTabani = 700000;

        // ---- İntikam Böceği ----

        /// <summary>Önceki koşuda oyuncuyu deviren tür; Baslat'tan önce verilir. Derecelide çıkmaz.</summary>
        public DusmanTuru? IntikamHedefi { get; set; }
        /// <summary>Bu koşuda haritada bekleyen veya yenilmiş intikam türü.</summary>
        public DusmanTuru? IntikamTuru { get; private set; }
        public bool IntikamAlindi { get; private set; }
        /// <summary>Koşu sonunda ödenen intikam Poleni; çarpan uygulanmaz.</summary>
        public int IntikamPoleni { get; private set; }
        /// <summary>Oyuncuyu deviren böcek. Boss, Gece Avcısı ve asit birikintisi intikam doğurmaz: null.</summary>
        public DusmanTuru? DevirenTur { get; private set; }

        private bool IntikamVar => Harita != null && Harita.IntikamVar && !DereceliMod;
        private bool _intikamCikti, _intikamGorundu;
        /// <summary>O an işlenen darbenin sahibi; böcek vurmuyorsa null.</summary>
        private DusmanTuru? _vuran;

        public static bool IntikamOlabilir(DusmanTuru tur)
        {
            switch (tur)
            {
                case DusmanTuru.Bit:
                case DusmanTuru.Kosucu:
                case DusmanTuru.Kabuk:
                case DusmanTuru.Tukuren:
                case DusmanTuru.Kazici:
                case DusmanTuru.Anac: return true;
                default: return false;
            }
        }

        private void GerilimSifirla()
        {
            IntikamTuru = IntikamVar && IntikamHedefi.HasValue && IntikamOlabilir(IntikamHedefi.Value) ? IntikamHedefi : null;
            IntikamAlindi = _intikamCikti = _intikamGorundu = false;
            IntikamPoleni = 0;
            DevirenTur = _vuran = null;
            Avci = AvciDurumu.Yok;
            AvciSayaci = _avciUyari = 0f;
            _avciSirasi = 0;
        }

        private void DusmanVurdu(DusmanVarligi d, int hasar, SimVektor2 kaynak, List<DalgaOlayi> olaylar) => TurVurdu(d.Tur, hasar, kaynak, olaylar);

        private void TurVurdu(DusmanTuru tur, int hasar, SimVektor2 kaynak, List<DalgaOlayi> olaylar)
        {
            _vuran = tur;
            OyuncuyaHasarVer(hasar, kaynak, olaylar);
            _vuran = null;
        }

        private void DevireniYaz() => DevirenTur = IntikamVar && _vuran.HasValue && IntikamOlabilir(_vuran.Value) ? _vuran : null;

        // Yerinde devriye gezer; oyuncuyu ötekiler gibi yakından veya fenerde fark eder.
        private void IntikamIlerlet(List<DalgaOlayi> olaylar)
        {
            if (!IntikamTuru.HasValue || IntikamAlindi) return;
            if (!_intikamCikti)
            {
                if (SimVektor2.Mesafe(Harita.Intikam, OyuncuKonum) > Sabitler.SuruCikisMenzili) return;
                _intikamCikti = true;
                DusmanTuru tur = IntikamTuru.Value;
                TekDogur(tur, EngellerdenCikar(Harita.Intikam, TurYaricapi(tur) + 0.15f));
                DusmanVarligi d = Dusmanlar[Dusmanlar.Count - 1];
                _sonrakiDusmanId--;
                d.Id = IntikamKimlik;
                d.Intikam = true;
                d.MaxCan = d.Can = (int)Math.Round(d.MaxCan * Sabitler.IntikamCanCarpani);
                if (d.Gomulu)
                {
                    // İşaret toprağın altında kalmaz: Kazıcı yüzeyde bekler.
                    d.Gomulu = false;
                    d.Hiz = (TurRitmi ? Sabitler.KaziciRitimHiz : Sabitler.KaziciHiz) * AktifBolum.HizCarpani;
                }
                IntikamBeklet(d, d.Konum);
                return;
            }
            if (_intikamGorundu) return;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Intikam || !d.Hayatta || SimVektor2.Mesafe(d.Konum, OyuncuKonum) > Sabitler.IntikamGorunme) continue;
                _intikamGorundu = true;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.IntikamBelirdi, d.Id, OyuncuKonum, d.Konum, (int)d.Tur));
            }
        }

        private static void IntikamBeklet(DusmanVarligi d, SimVektor2 yer)
        {
            d.Algi = DusmanAlgisi.Devriye;
            d.AramaYeri = yer;
            d.AlgiKalan = float.MaxValue;
        }

        private void IntikamAl(DusmanVarligi d, SimVektor2 kaynak, List<DalgaOlayi> olaylar)
        {
            IntikamAlindi = true;
            IntikamPoleni += Sabitler.IntikamPolen;
            OyuncuCan = Math.Min(OyuncuMaxCan, OyuncuCan + Sabitler.IntikamCan);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.IntikamAlindi, d.Id, kaynak, d.Konum, Sabitler.IntikamPolen, true));
        }

        // ---- Gece Avcısı ----

        public AvciDurumu Avci { get; private set; }
        /// <summary>Son jeneratörden beri karanlıkta geçen süre. Işıkta, çalıda ve kuşatmada durur.</summary>
        public float AvciSayaci { get; private set; }

        private float _avciUyari;
        private int _avciSirasi;

        /// <summary>Yanan ışık, çalı ve kuşatma: avcı ne sayar ne kovalar.</summary>
        private bool AvcidanKorunur => !SeferYolda || Guvende || Gizli;

        private void GeceAvcisiIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!Harita.GeceAvcisi) return;
            if (AvcidanKorunur)
            {
                if (Avci != AvciDurumu.Yok) AvciCekil(olaylar);
                return;
            }
            switch (Avci)
            {
                case AvciDurumu.Yok:
                    AvciSayaci += dt;
                    if (AvciSayaci < Sabitler.AvciSuresi) return;
                    Avci = AvciDurumu.Yaklasiyor;
                    _avciUyari = Math.Max(MinUyariSuresi, Sabitler.AvciUyari);
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AvciYaklasiyor, 0, AvciYeri(), OyuncuKonum, (int)(_avciUyari * 1000f)));
                    return;
                case AvciDurumu.Yaklasiyor:
                    _avciUyari -= dt;
                    if (_avciUyari <= 0f) AvciDogur(olaylar);
                    return;
                default:
                    // Düşürülen avcı da sayacı baştan başlatır.
                    if (AvciBul() == null) AvciBitir();
                    return;
            }
        }

        private DusmanVarligi AvciBul()
        {
            for (int i = 0; i < Dusmanlar.Count; i++) if (Dusmanlar[i].Hayatta && Dusmanlar[i].Tur == DusmanTuru.GeceAvcisi) return Dusmanlar[i];
            return null;
        }

        private void AvciBitir()
        {
            Avci = AvciDurumu.Yok;
            AvciSayaci = 0f;
        }

        // Fenerin arkasındaki karanlık; iki yandan haritanın ortasına yakın olanı.
        private SimVektor2 AvciYeri()
        {
            SimVektor2 a = OyuncuKonum + Dondur(FenerYon, 125f) * Sabitler.AvciDogusMesafe, b = OyuncuKonum + Dondur(FenerYon, -125f) * Sabitler.AvciDogusMesafe;
            SimVektor2 p = Math.Abs(a.X) <= Math.Abs(b.X) ? a : b;
            return SimVektor2.Kisitla(p, -ArenaYariGenislik, ArenaYariGenislik, -ArenaYariDerinlik, ArenaYariDerinlik);
        }

        private void AvciDogur(List<DalgaOlayi> olaylar)
        {
            Avci = AvciDurumu.Kovaliyor;
            SimVektor2 yer = AvciYeri();
            var d = new DusmanVarligi
            {
                Id = AvciKimlikTabani + ++_avciSirasi, Tur = DusmanTuru.GeceAvcisi, Konum = yer, Hayatta = true, Can = Sabitler.AvciCan, MaxCan = Sabitler.AvciCan,
                XpDegeri = Sabitler.AvciXp, Hiz = Sabitler.AvciHiz, Yaricap = Sabitler.AvciYaricap, TemasHasari = Sabitler.AvciHasar, SaldiriSoguma = Sabitler.AvciSoguma * 0.5f,
                BakinisYon = (OyuncuKonum - yer).Normalize()
            };
            Dusmanlar.Add(d);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AvciBelirdi, d.Id, d.Konum, OyuncuKonum, 0));
        }

        private void AvciCekil(List<DalgaOlayi> olaylar)
        {
            DusmanVarligi d = AvciBul();
            if (d != null) d.Hayatta = false;
            AvciBitir();
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AvciCekildi, d != null ? d.Id : 0, OyuncuKonum, d != null ? d.Konum : OyuncuKonum, 0));
        }

        // Ağaçların üstünden süzülür: engel tanımaz ama dönüşü geniştir. Yalnız uyarılı dalışla vurur; dalış hattı kilitlidir.
        private void AvciIlerlet(DusmanVarligi d, float dt, bool itiliyor, List<DalgaOlayi> olaylar)
        {
            if (d.Hucumda)
            {
                d.HucumGecen += dt;
                float t = Math.Min(1f, d.HucumGecen / d.HucumSuresi);
                SimVektor2 onceki = d.Konum;
                d.Konum = d.HucumBaslangic + (d.HedefNokta - d.HucumBaslangic) * t;
                if (!d.HucumVurdu && ParcayaMesafe(OyuncuKonum, onceki, d.Konum) <= Sabitler.AvciDalisYari)
                {
                    d.HucumVurdu = true;
                    DusmanVurdu(d, d.TemasHasari, onceki, olaylar);
                }
                if (t < 1f) return;
                d.Hucumda = false;
                d.SaldiriSoguma = Sabitler.AvciSoguma;
                d.ToparlanmaKalan = Sabitler.AvciToparlanma;
                return;
            }
            bool tutuldu = d.SersemKalan > 0f || d.KokKalan > 0f || d.ToparlanmaKalan > 0f;
            if (d.SersemKalan > 0f) d.SersemKalan -= dt;
            if (d.KokKalan > 0f) d.KokKalan -= dt;
            if (d.ToparlanmaKalan > 0f) d.ToparlanmaKalan -= dt;
            if (tutuldu) return;

            if (d.SaldiriHazirliyor)
            {
                d.UyariKalan -= dt;
                if (d.UyariKalan > 0f) return;
                d.SaldiriHazirliyor = d.HucumHazirligi = false;
                d.Hucumda = true;
                d.HucumVurdu = false;
                d.HucumGecen = 0f;
                d.HucumBaslangic = d.Konum;
                d.HucumSuresi = Math.Max(0.05f, SimVektor2.Mesafe(d.Konum, d.HedefNokta) / Sabitler.AvciDalisHizi);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AvciDaldi, d.Id, d.Konum, d.HedefNokta, d.TemasHasari));
                return;
            }

            SimVektor2 fark = OyuncuKonum - d.Konum;
            float mesafe = fark.Uzunluk;
            SimVektor2 yon = mesafe > 1e-4f ? fark / mesafe : d.BakinisYon;
            if (d.SaldiriSoguma <= 0f && !itiliyor && mesafe <= Sabitler.AvciMenzil && NoktaTehlikesiUygun(d, Math.Max(MinUyariSuresi, Sabitler.AvciDalisUyari)))
            {
                d.SaldiriHazirliyor = d.HucumHazirligi = true;
                d.UyariSuresi = d.UyariKalan = Math.Max(MinUyariSuresi, Sabitler.AvciDalisUyari);
                d.HucumBaslangic = d.Konum;
                d.HedefNokta = d.Konum + yon * Sabitler.AvciDalisUzunluk;
                d.BakinisYon = yon;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AvciGerildi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
                return;
            }
            d.BakinisYon = YoneDon(d.BakinisYon, yon, Sabitler.AvciDonusDerece * dt);
            // Soğurken dibe sokulmaz, çevresinde döner.
            float hiz = d.Hiz * YavaslatmaCarpani(d) * (d.SaldiriSoguma > 0f && mesafe < Sabitler.AvciMenzil ? 0.35f : 1f);
            if (!itiliyor && mesafe > Sabitler.OyuncuYaricap + d.Yaricap + 0.4f) d.Konum += d.BakinisYon * (hiz * dt);
        }
    }
}

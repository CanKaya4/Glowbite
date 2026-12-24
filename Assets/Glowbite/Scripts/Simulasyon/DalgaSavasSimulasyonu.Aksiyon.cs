using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Aksiyon paketi: dört sınıfın ritmik güçlü vuruşu, jeneratöre akın, Dikenli ve Karanlık Güve.
    // Pasifler ve akın haritaya bağlıdır (SektorHaritasi.SinifPasifi / KusatmaAkini); iki böcek yalnız seferin sürü
    // tanımlarında geçer. Kapalı haritada hiçbir sayı değişmez.
    // Veri: kurallar.json "classPassives", "siegeRush", "spikeburst", "darkMoth" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        // ---- Sınıf pasifleri ----

        public bool SinifPasifi => Harita != null && Harita.SinifPasifi;
        public int AgirOkHasari => (int)Math.Round(IgneHasari * Sabitler.AgirOkCarpani);
        public int KiranHasari => (int)Math.Round(CekicHasari * Sabitler.KiranCarpani);
        public float KiranMenzili => _cekicMenzil + Sabitler.KiranEkMenzil;
        public int GolgeHasari => (int)Math.Round(EldivenHasari * Sabitler.GolgeCarpani);
        /// <summary>Gölge Patlaması'nın verdiği hızın kalan süresi.</summary>
        public float HizPatlamaKalan { get; private set; }
        /// <summary>Sıradaki ana vuruş sınıfın güçlü vuruşu mu? Asada her küre zincirlenir.</summary>
        public bool SiradakiVurusGuclu
        {
            get
            {
                if (!SinifPasifi) return false;
                switch (Silah)
                {
                    case SilahTuru.IgneTufegi: return (_atisSayaci + 1) % Sabitler.AgirOkHerKac == 0;
                    case SilahTuru.KokCekici: return (CekicYaySayaci + (_cekicBekliyor ? 0 : 1)) % Sabitler.KiranHerKac == 0;
                    case SilahTuru.IsikEldiveni: return SiradakiYumruk == KomboBoyu;
                    default: return false;
                }
            }
        }

        /// <summary>HUD ritim noktası sayısı (0: haritada pasif yok). Asada zincirin sıçrama sayısıdır.</summary>
        public int PasifBoyu
        {
            get
            {
                if (!SinifPasifi) return 0;
                switch (Silah)
                {
                    case SilahTuru.IgneTufegi: return Sabitler.AgirOkHerKac;
                    case SilahTuru.KokCekici: return Sabitler.KiranHerKac;
                    case SilahTuru.IsikEldiveni: return KomboBoyu;
                    default: return Sabitler.ZincirSicrama;
                }
            }
        }

        /// <summary>Ritimde tamamlanan vuruş; asada sıradaki kürenin dolumu. Yalnız gösterge okur, kural değiştirmez.</summary>
        public float PasifDolu
        {
            get
            {
                if (!SinifPasifi) return 0f;
                switch (Silah)
                {
                    case SilahTuru.IgneTufegi: return _atisSayaci % Sabitler.AgirOkHerKac;
                    case SilahTuru.KokCekici: return (CekicYaySayaci + Sabitler.KiranHerKac - (_cekicBekliyor ? 1 : 0)) % Sabitler.KiranHerKac;
                    case SilahTuru.IsikEldiveni: return _yumrukSayaci % KomboBoyu;
                    default: return Sabitler.ZincirSicrama * (1f - Math.Min(1f, Math.Max(0f, _atesSoguma * SaldiriTemposu / AsaPeriyodu)));
                }
            }
        }

        private float _komboBosta;

        private void PasifIlerlet(float dt)
        {
            if (!SinifPasifi) return;
            if (HizPatlamaKalan > 0f) HizPatlamaKalan = Math.Max(0f, HizPatlamaKalan - dt);
            if (_yumrukSayaci == 0 || _komboBosta <= 0f) return;
            _komboBosta -= dt;
            if (_komboBosta <= 0f) _yumrukSayaci = 0;
        }

        /// <summary>Kürenin vurduğu böcekten yakındakilere anında sıçrar; her böceğe bir kez, fenerin ışığında ve azalan güçle.</summary>
        private void ZincirBuyusu(TohumKuresi k, List<DalgaOlayi> olaylar)
        {
            float guc = 1f;
            for (int i = 1; i <= Sabitler.ZincirSicrama; i++)
            {
                DusmanVarligi d = SekmeHedefi(k, Sabitler.ZincirMenzil);
                if (d == null) return;
                guc *= Sabitler.ZincirGucu;
                SimVektor2 bas = k.Konum;
                k.Konum = d.Konum;
                k.Vurulan.Add(d.Id);
                if (d.Tur != DusmanTuru.Tokmak) d.TohumYavasKalan = KureYavaslatmaSuresi;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.ZincirBuyusu, d.Id, bas, d.Konum, i));
                DusmanaHasarVer(d, (int)Math.Round(AsaHasari * guc), bas, false, olaylar);
            }
        }

        /// <summary>Kök Sopası'nın tam turu: çevredeki herkesi feneri beklemeden biçer ve savurur. Dönüş: vurulan sayısı.</summary>
        private int KiranSavur(List<DalgaOlayi> olaylar)
        {
            int isabet = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || SimVektor2.Mesafe(d.Konum, OyuncuKonum) > KiranMenzili) continue;
                isabet++;
                AnaIsabet(d, KiranHasari, OyuncuKonum, true, olaylar, Sabitler.KiranItme);
            }
            return isabet;
        }

        /// <summary>Işık Eldiveni'nin 4. vuruşu: hedefte yüksek kritik, yayın içindekilere itici darbe, oyuncuya kısa hız.</summary>
        private void GolgePatlamasi(DusmanVarligi hedef, SimVektor2 yon, float menzil, List<DalgaOlayi> olaylar)
        {
            SimVektor2 yer = hedef.Konum;
            YumrukBaslat(hedef.Id, yer, olaylar);
            int isabet = 0;
            float esik = YayEsigi(KomboYayDerece);
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || !Aydinlik(d)) continue;
                if (d != hedef && !YayIcinde(d.Konum, OyuncuKonum, yon, menzil, esik) && SimVektor2.Mesafe(d.Konum, OyuncuKonum) > Sabitler.CekicYakinTemas) continue;
                isabet++;
                AnaIsabet(d, d == hedef ? GolgeHasari : KomboHasari, OyuncuKonum, true, olaylar, KomboItme);
            }
            HizPatlamaKalan = Sabitler.GolgeHizSuresi;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.GolgePatlamasi, hedef.Id, OyuncuKonum, yer, isabet, true));
            YaydakiKasalariAtesle(menzil, yon, esik, true, olaylar);
            IgneDongusu(olaylar);
        }

        // ---- Kuşatma akını ----

        /// <summary>Menzildeki bütün uyuyanlar aynı adımda uyanır ve oyuncuyu aramadan jeneratöre koşar.</summary>
        private void AkinBaslat(float yaricap, List<DalgaOlayi> olaylar)
        {
            int uyanan = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Algi != DusmanAlgisi.Uyku || SimVektor2.Mesafe(d.Konum, JeneratorKonum) - d.Yaricap > yaricap) continue;
                Uyandir(d, UyanmaNedeni.Jenerator, olaylar);
                d.AkinKalan = Sabitler.AkinSuresi;
                uyanan++;
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KusatmaAkini, 0, OyuncuKonum, JeneratorKonum, uyanan));
        }

        /// <summary>true: böcek bu adımda jeneratöre koştu. Yanından geçtiği oyuncuyu fark eder.</summary>
        private bool AkinIlerlet(DusmanVarligi d, float dt, float mesafe, bool itiliyor)
        {
            if (d.AkinKalan <= 0f) return false;
            d.AkinKalan -= dt;
            SimVektor2 ara = JeneratorKonum - d.Konum;
            float uzak = ara.Uzunluk;
            if (d.Gomulu || d.Tur == DusmanTuru.Dikenli || uzak <= Sabitler.AkinVaris || mesafe <= Sabitler.AkinOyuncuPayi + d.Yaricap) d.AkinKalan = 0f;
            if (d.AkinKalan <= 0f) return false;
            if (itiliyor) return true;
            SimVektor2 yon = ara / uzak;
            // Kuşatmayı başlatan oyuncu jeneratörün dibindedir: engelin çevresini onun akış alanı gösterir.
            if (!Ucan(d) && Engeller.Count > 0 && !HatAcik(d.Konum, JeneratorKonum - yon * Sabitler.AkinVaris, d.Yaricap) && AkisYonu(d.Konum, out SimVektor2 akis)) yon = akis;
            d.BakinisYon = YoneDon(d.BakinisYon, yon, 540f * dt);
            SimVektor2 adim = yon * (d.Hiz * Sabitler.AkinHizCarpani * YavaslatmaCarpani(d));
            d.Konum = YereOturt(d, d.Konum + (Ucan(d) ? adim : adim + Ayrilma(d)) * dt);
            return true;
        }

        // ---- Ortak ----

        /// <summary>Uçan böcek engel, merdiven ve gövde tanımaz.</summary>
        public static bool Ucan(DusmanVarligi d) => d.Tur == DusmanTuru.GeceAvcisi || d.Tur == DusmanTuru.KaranlikGuve;

        /// <summary>Asit, mantar ve köprü yalnız yere basana değer.</summary>
        private static bool YerdeMi(DusmanVarligi d) => DalgayaSayilir(d) && !Ucan(d);

        private SimVektor2 YereOturt(DusmanVarligi d, SimVektor2 p) => Ucan(d) ? p : EngellerdenCikar(p, d.Yaricap);

        // ---- Dikenli ----

        // Toprağın altında ilerler; kilitlenen nokta oyuncuyu izlemez. Yüzeyde yalnız savunmasız durur, yürümez ve temasla vurmaz.
        private bool DikenliIlerlet(DusmanVarligi d, float dt, SimVektor2 yon, float mesafe, List<DalgaOlayi> olaylar)
        {
            if (!d.Gomulu)
            {
                DikenliGomul(d, olaylar);
                return true;
            }
            d.GomuluSure += dt;
            if (d.SaldiriHazirliyor)
            {
                d.UyariKalan -= dt;
                if (d.UyariKalan > 0.0001f) return true;
                d.SaldiriHazirliyor = false;
                d.Gomulu = false;
                d.Konum = d.HedefNokta;
                d.ItmeKalan = 0f;
                d.ToparlanmaKalan = Sabitler.DikenliAcik;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DikenliFirladi, d.Id, d.Konum, d.HedefNokta, Sabitler.DikenliHasar, true));
                if (SimVektor2.Mesafe(OyuncuKonum, d.HedefNokta) <= Sabitler.DikenliYaricap)
                    DusmanVurdu(d, Sabitler.DikenliHasar, d.HedefNokta, olaylar);
                return true;
            }
            if (d.SaldiriSoguma <= 0f && mesafe <= Sabitler.DikenliKilitMesafe && TehditSirasiUygun(d) && TehlikeUygun(d, Sabitler.DikenliUyari))
            {
                d.SaldiriHazirliyor = true;
                d.UyariSuresi = d.UyariKalan = Sabitler.DikenliUyari;
                d.HedefNokta = EngellerdenCikar(InanilanKonum(d), d.Yaricap);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DikenliKilitlendi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
                return true;
            }
            if (mesafe > 0.1f)
            {
                d.Konum += yon * Math.Min(mesafe, d.Hiz * dt);
                d.BakinisYon = yon;
            }
            return true;
        }

        private void DikenliGomul(DusmanVarligi d, List<DalgaOlayi> olaylar)
        {
            d.Gomulu = true;
            d.GomuluSure = 0f;
            d.ItmeKalan = 0f;
            d.SaldiriSoguma = Math.Max(d.SaldiriSoguma, Sabitler.DikenliSoguma);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DikenliGomuldu, d.Id, d.Konum, d.Konum, 0));
        }

        // ---- Karanlık Güve ----

        // Yalnız uyarılı dalışla vurur; dalış hattı kilitlidir. Dalıştan sonra kısa süre alçakta asılı kalır.
        private void GuveIlerlet(DusmanVarligi d, float dt, bool itiliyor, List<DalgaOlayi> olaylar)
        {
            if (d.Hucumda)
            {
                d.HucumGecen += dt;
                float t = Math.Min(1f, d.HucumGecen / d.HucumSuresi);
                SimVektor2 onceki = d.Konum;
                d.Konum = d.HucumBaslangic + (d.HedefNokta - d.HucumBaslangic) * t;
                if (!d.HucumVurdu && ParcayaMesafe(OyuncuKonum, onceki, d.Konum) <= Sabitler.GuveDalisYari)
                {
                    d.HucumVurdu = true;
                    DusmanVurdu(d, d.TemasHasari, onceki, olaylar);
                }
                if (t < 1f) return;
                d.Hucumda = false;
                d.SaldiriSoguma = Sabitler.GuveSoguma;
                d.ToparlanmaKalan = Sabitler.GuveToparlanma;
                return;
            }
            bool tutuldu = d.SersemKalan > 0f || d.KokKalan > 0f || d.ToparlanmaKalan > 0f;
            if (d.SersemKalan > 0f) d.SersemKalan -= dt;
            if (d.KokKalan > 0f) d.KokKalan -= dt;
            if (d.ToparlanmaKalan > 0f) d.ToparlanmaKalan -= dt;
            if (tutuldu) return;

            SimVektor2 fark = OyuncuKonum - d.Konum;
            float mesafe = fark.Uzunluk;
            if (d.Algi == DusmanAlgisi.Uyku)
            {
                UykuIlerlet(d, dt, mesafe, olaylar);
                return;
            }
            if (d.SaldiriHazirliyor)
            {
                d.UyariKalan -= dt;
                if (d.UyariKalan > 0.0001f) return;
                d.SaldiriHazirliyor = d.HucumHazirligi = false;
                d.Hucumda = true;
                d.HucumVurdu = false;
                d.HucumGecen = 0f;
                d.HucumBaslangic = d.Konum;
                d.HucumSuresi = Math.Max(0.05f, SimVektor2.Mesafe(d.Konum, d.HedefNokta) / Sabitler.GuveDalisHizi);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.GuveDaldi, d.Id, d.Konum, d.HedefNokta, d.TemasHasari));
                return;
            }
            if (AkinIlerlet(d, dt, mesafe, itiliyor)) return;

            SimVektor2 merkez = OyuncuKonum;
            bool biliyor = d.Algi == DusmanAlgisi.Takip;
            if (!biliyor && !Gizli && (mesafe <= Sabitler.FarkEtmeMenzili || KonideMi(d.Konum, d.Yaricap) || (d.AlgiKalan -= dt) <= 0f))
            {
                d.Algi = DusmanAlgisi.Takip;
                biliyor = true;
            }
            if (!biliyor) merkez = d.AramaYeri;
            else if (IsiktanItil(d, dt)) return;

            fark = merkez - d.Konum;
            mesafe = fark.Uzunluk;
            SimVektor2 yon = mesafe > 1e-4f ? fark / mesafe : d.BakinisYon;
            if (biliyor && d.SaldiriSoguma <= 0f && !itiliyor && mesafe <= Sabitler.GuveMenzil && mesafe > 0.6f &&
                GuveSirasiUygun(d) && TehditSirasiUygun(d) && NoktaTehlikesiUygun(d, Sabitler.GuveUyari))
            {
                d.SaldiriHazirliyor = d.HucumHazirligi = true;
                d.UyariSuresi = d.UyariKalan = Sabitler.GuveUyari;
                d.HucumBaslangic = d.Konum;
                d.HedefNokta = SimVektor2.Kisitla(d.Konum + yon * Sabitler.GuveDalisUzunluk, -ArenaYariGenislik, ArenaYariGenislik, -ArenaYariDerinlik, ArenaYariDerinlik);
                d.BakinisYon = yon;
                d.ItmeKalan = 0f;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.GuveGerildi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
                return;
            }

            // Uzakta geniş açıyla yandan gelir; soğurken veya sıra beklerken çevrede döner, dibe sokulmaz.
            float yan = Serit(d.Id) < 0f ? -1f : 1f;
            float aci;
            if (mesafe < Sabitler.GuveMenzil * 0.95f) aci = 90f + 55f * (1f - mesafe / (Sabitler.GuveMenzil * 0.95f));
            else aci = Sabitler.GuveYanAci * Math.Min(1f, (mesafe - Sabitler.GuveMenzil * 0.95f) / 2.5f + (d.SaldiriSoguma > 0f ? 0.5f : 0f));
            d.BakinisYon = YoneDon(d.BakinisYon, Dondur(yon, yan * aci), Sabitler.GuveDonusDerece * dt);
            if (itiliyor) return;
            float hiz = d.Hiz * YavaslatmaCarpani(d) * (biliyor ? mesafe < Sabitler.GuveMenzil ? 0.6f : 1f : 0.5f);
            d.Konum = SimVektor2.Kisitla(d.Konum + d.BakinisYon * (hiz * dt), -ArenaYariGenislik, ArenaYariGenislik, -ArenaYariDerinlik, ArenaYariDerinlik);
        }

        // Kısa uyarılar üst üste binmez: bir güve gerilirken veya dalarken öbürü bekler.
        private bool GuveSirasiUygun(DusmanVarligi kim)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d != kim && d.Hayatta && d.Tur == DusmanTuru.KaranlikGuve && (d.HucumHazirligi || d.Hucumda)) return false;
            }
            return true;
        }
    }
}

using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Fide Tezgâhı akışı: jeneratör kuşatması, bakır hat boşalması, Tokmak çift halkası ve kayıt noktası.
    // Kuşatma dalgası tanımlı olmayan haritalar ve haritasız arena eski akışta kalır.
    public sealed partial class DalgaSavasSimulasyonu
    {
        private enum DalgaGecisi
        {
            Yok = 0,
            Kusatma = 1,
            Boss = 2
        }

        /// <summary>Kart seçilir seçilmez uygulanacak dalga geçişi.</summary>
        private DalgaGecisi _gecis;
        private bool _bossDogdu;
        private bool _hatParladi;
        private float _kusatmaBekleme;
        private float _takviyeSoguma;

        public bool SektorAkisiVar => Harita != null && (Harita.KusatmaDalgasi > 0 || Harita.SeferVar);
        /// <summary>Jeneratörün uyandırılabildiği veya savunulduğu dalga. Seferde Tokmak'tan önceki her aşama böyledir.</summary>
        private bool KusatmaAsamasi => SeferVar ? DalgaNo < ToplamDalga : DalgaNo == Harita.KusatmaDalgasi;

        /// <summary>Kuşatmayı başlatan uzaklık; geniş kaideli haritada harita verir.</summary>
        public float JeneratorErisimi => Harita != null && Harita.JeneratorErisim > 0f ? Harita.JeneratorErisim : Sabitler.JeneratorYaricap;

        /// <summary>Bakır eşik geçilebilir: kuşatma dalgası geldi ve jeneratör henüz uyanmadı.</summary>
        public bool JeneratorHazir => SektorAkisiVar && KusatmaAsamasi && !JeneratorUyandi;
        public bool KusatmaSuruyor => SektorAkisiVar && JeneratorUyandi && !JeneratorTamamlandi;
        public float KusatmaKalan => KusatmaSuruyor ? Math.Max(0f, Sabitler.KusatmaSuresi - JeneratorSarj) : 0f;
        /// <summary>Kuşatmanın son saniyeleri: hat uyarı verir, süre bitince boşalır.</summary>
        public bool BakirHatParliyor => KusatmaSuruyor && KusatmaKalan <= Sabitler.HatUyari;
        /// <summary>Jeneratörü açmayan oyuncuya yön gösterilir.</summary>
        public bool YonOkuGerekli => JeneratorHazir && _kusatmaBekleme >= (SeferVar ? Sabitler.SeferYonGecikme : Sabitler.YonOkuGecikme);

        /// <summary>Bu dalganın kartı olayla gelir; XP eşiği ikinci bir pencere açmaz.</summary>
        private bool KartiGarantiDalga => SektorAkisiVar && DalgaNo < ToplamDalga &&
            (SeferVar ? KusatmaSuruyor : DalgaNo == Harita.KusatmaDalgasi || DalgaNo == Harita.KusatmaDalgasi + 1);

        /// <summary>Sektörde kuşatmanın ardından gelen dalga ve son dalga boss dalgasıdır.</summary>
        public bool BossDalgasiMi(int dalga) => dalga == ToplamDalga || (SektorAkisiVar && !SeferVar && dalga == Harita.KusatmaDalgasi + 1);

        private void SektorAkisiniSifirla()
        {
            _gecis = DalgaGecisi.Yok;
            _bossDogdu = false;
            _hatParladi = false;
            _kusatmaBekleme = 0f;
            _takviyeSoguma = 0f;
        }

        // ---- Kuşatma ----

        /// <summary>Kuşatma sürüyor ama oyuncu halkanın dışında: şarj ve takviye bekler, dolan kısım silinmez.</summary>
        public bool SarjBekliyor => KusatmaSuruyor && Harita.SarjHalkada && SimVektor2.Mesafe(OyuncuKonum, JeneratorKonum) > JeneratorErisimi;

        /// <summary>
        /// Eşik bir kez geçilir; sonra oyuncunun yeri sayacı geri almaz. <see cref="SektorHaritasi.SarjHalkada"/>
        /// haritasında sayaç yalnız oyuncu halkanın içindeyken işler.
        /// </summary>
        private bool KusatmaIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (JeneratorTamamlandi || !KusatmaAsamasi) return false;

            if (!JeneratorUyandi)
            {
                _kusatmaBekleme += dt;
                float uzak = SimVektor2.Mesafe(OyuncuKonum, JeneratorKonum);
                if (SeferVar) YonIpucuIlerlet(uzak);
                if (uzak > JeneratorErisimi) return false;
                JeneratorUyandi = true;
                if (SeferVar) { DalgaNo++; BekleyenleriBirak(); }
                KusatmaDalgasiKur();
                // Büyük haritada yalnız yakındaki sürüler duyar.
                float uyanma = SeferVar ? Sabitler.SeferUyanma : float.MaxValue;
                if (Harita.KusatmaAkini) AkinBaslat(uyanma, olaylar);
                else CevreyiUyandir(JeneratorKonum, uyanma, UyanmaNedeni.Jenerator, olaylar);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.JeneratorSarjBasladi, 0, OyuncuKonum, JeneratorKonum, (int)(Sabitler.KusatmaSuresi * 1000f)));
            }

            if (SarjBekliyor) return false;
            JeneratorSarj += dt;
            if (!_hatParladi && KusatmaKalan <= Sabitler.HatUyari)
            {
                _hatParladi = true;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BakirHatParladi, 0, JeneratorKonum, JeneratorKonum, (int)(Sabitler.HatUyari * 1000f)));
            }
            KusatmaTakviyesi(dt);
            if (JeneratorSarj < Sabitler.KusatmaSuresi - 0.0001f) return false;

            JeneratorSarj = Sabitler.KusatmaSuresi;
            JeneratorTamamlandi = true;
            BekleyenleriBirak();
            BakirHattiBosalt(olaylar);
            if (SeferVar) AgiYak(olaylar);
            else OyuncuCan = Math.Min(OyuncuMaxCan, OyuncuCan + Sabitler.JeneratorCanOdulu);
            GarantiKartAc(DalgaGecisi.Kusatma);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.JeneratorTamamlandi, SeferVar ? AktifJenerator.Id : 0, OyuncuKonum, JeneratorKonum, Sabitler.JeneratorCanOdulu));
            return true;
        }

        private const int SeferKusatmaDuzeni = 4;

        // Öncü grup dalga başında çıktı; kalan bileşim kuşatma saatine yayılır.
        private void KusatmaDalgasiKur()
        {
            _takviyeSoguma = Sabitler.KusatmaTakviyeAraligi;
            if (KusatmaPlaniKur()) return;
            int duzen = SeferVar ? SeferKusatmaDuzeni : Harita.KusatmaDalgasi;
            // Seferde öncü grup yoktur: bekçi sürüsü zaten oradadır.
            GruplaraBol(DusmanTuru.Bit, Math.Max(0, DalgaAdedi(duzen, DusmanTuru.Bit) - (SeferVar ? 0 : Sabitler.KusatmaOncuBit)), _dogusSaat, 0);
            GruplaraBol(DusmanTuru.Kosucu, DalgaAdedi(duzen, DusmanTuru.Kosucu), _dogusSaat, 0);
            GruplaraBol(DusmanTuru.Kabuk, DalgaAdedi(duzen, DusmanTuru.Kabuk), _dogusSaat, 2);
        }

        // Alan boşaldıkça yuvalardan yeni Bit gelir; kuşatma boyunca bekleme anı oluşmaz.
        private void KusatmaTakviyesi(float dt)
        {
            _takviyeSoguma -= dt;
            if (_takviyeSoguma > 0f || KusatmaKalan < Sabitler.YuvaUyari + 1f || CanliDusmanSayisi() >= (KirilganSuru ? Sabitler.KirilganTakviyeEsigi : SuruEsigi)) return;
            _takviyeSoguma = Sabitler.KusatmaTakviyeAraligi;
            GrupEkle(DusmanTuru.Bit, KirilganSuru ? Sabitler.KirilganTakviyeBit : Sabitler.KusatmaTakviyeBit, _dogusSaat);
        }

        private int CanliDusmanSayisi()
        {
            int say = 0;
            for (int i = 0; i < Dusmanlar.Count; i++) if (DalgayaSayilir(Dusmanlar[i])) say++;
            return say;
        }

        /// <summary>Altın Ateşböceği ve Gece Avcısı dalgayı bekletmez: sayaca, takviyeye ve dalga sonuna girmez; yerdeki tuzaklar onlara değmez.</summary>
        private static bool DalgayaSayilir(DusmanVarligi d) => d.Hayatta && d.Tur != DusmanTuru.AltinBocek && d.Tur != DusmanTuru.GeceAvcisi;

        private void BakirHattiBosalt(List<DalgaOlayi> olaylar)
        {
            int isabet = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                // Boss hattan etkilenmez.
                if (!d.Hayatta || d.Gomulu || d.Tur == DusmanTuru.Tokmak) continue;
                float uzak = SeferVar ? SektorHaritasi.HatUzakligi(AktifJenerator.Hat, d.Konum, out SimVektor2 yakin) : Harita.HattaUzaklik(d.Konum, out yakin);
                if (uzak - d.Yaricap > Sabitler.HatYariGenislik) continue;
                isabet++;
                if (d.Tur == DusmanTuru.Bit)
                {
                    DusmanaHasarVer(d, d.Can, yakin, true, olaylar, 0f, true);
                    continue;
                }
                HamleyiBoz(d);
                d.ToparlanmaKalan = 0f;
                d.SersemKalan = Sabitler.HatSersem;
                if (d.Tur != DusmanTuru.Kabuk) continue;
                d.ZirhKirikKalan = Sabitler.HatZirhKirma;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KabukZirhiKirildi, d.Id, yakin, d.Konum, (int)(Sabitler.HatZirhKirma * 1000f)));
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BakirHatBosaldi, 0, JeneratorKonum, JeneratorKonum, isabet));
        }

        // ---- Dalga sonu ve kart ----

        private void SektorDalgaSonu(List<DalgaOlayi> olaylar)
        {
            // Kuşatma dalgasını yalnız jeneratör bitirir; seferin yolu da jeneratörde biter.
            if (KusatmaAsamasi) return;

            if (BossDalgasiMi(DalgaNo))
            {
                if (!_bossDogdu || Dusmanlar.Exists(d => d.Hayatta && d.Tur == DusmanTuru.Tokmak)) return;
                BekleyenleriBirak();
                KalanlariCek(olaylar);
                if (DalgaNo >= ToplamDalga)
                {
                    ZaferIlan(olaylar);
                    return;
                }
                GarantiKartAc(DalgaGecisi.Boss);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossYenildi, 0, OyuncuKonum, OyuncuKonum, DalgaNo));
                return;
            }

            if (BekleyenDusmanSayisi > 0 || CanliDusmanSayisi() > 0) return;
            DalgaNo++;
            DalgaDogur(DalgaNo, olaylar);
        }

        /// <summary>Dalganın tek kartı. Biriken XP eşiği aynı pencerede harcanır, fazlası taşınmaz.</summary>
        private void GarantiKartAc(DalgaGecisi gecis)
        {
            _gecis = gecis;
            if (Xp >= SonrakiSeviyeXp)
            {
                Xp = 0;
                Seviye++;
                SonrakiSeviyeXp += 5;
            }
            if (!YasalKartVar()) return;
            KartTeklifiHazirla();
            Durum = SavasDurumu.KartSecimi;
        }

        private void GecisiUygula(List<DalgaOlayi> olaylar)
        {
            DalgaGecisi gecis = _gecis;
            _gecis = DalgaGecisi.Yok;
            if (SeferVar) { SeferGecisi(olaylar); return; }
            if (gecis == DalgaGecisi.Boss) OyuncuCan = OyuncuMaxCan;
            DalgaNo++;
            // Hattan sağ çıkanlar sahada kalır: kırık zırh yeni dalgada fırsattır.
            DalgaDogur(DalgaNo, olaylar, gecis == DalgaGecisi.Kusatma);
            if (gecis == DalgaGecisi.Boss && !DereceliMod) KayitAl(olaylar);
        }

        private void BekleyenleriBirak()
        {
            _gruplar.Clear();
            Damlalar.Clear();
            for (int i = 0; i < Yuvalar.Count; i++) { Yuvalar[i].UyariKalan = 0f; Yuvalar[i].Mesgul = false; }
        }

        // Boss düşünce küçükler çekilir: ölüm, XP ve Polen sayılmaz.
        private void KalanlariCek(List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta) continue;
                d.Hayatta = false;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanCekildi, d.Id, OyuncuKonum, d.Konum, 0));
            }
        }

        // ---- Tokmak çift halkası ----

        private bool CiftHalkaVar => Harita != null;

        private void IcHalkaHazirla(DusmanVarligi d, SimVektor2 yon, List<DalgaOlayi> olaylar)
        {
            d.SaldiriHazirliyor = true;
            d.HalkaAsamasi = HalkaAsamasi.Ic;
            d.UyariSuresi = Math.Max(MinUyariSuresi, Sabitler.BossDarbeUyari);
            d.UyariKalan = d.UyariSuresi;
            d.HedefNokta = d.Konum;
            d.BakinisYon = yon;
            d.ItmeKalan = 0f;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossUyariBasladi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
        }

        /// <summary>İç çember → dış halka uyarısı → dışa yürüyen cephe → açık sırt. Boss bu sırada yerinden oynamaz.</summary>
        private void HalkaIlerlet(DusmanVarligi d, float dt, List<DalgaOlayi> olaylar)
        {
            d.ItmeKalan = 0f;
            float mesafe = SimVektor2.Mesafe(OyuncuKonum, d.HedefNokta);
            if (d.HalkaAsamasi == HalkaAsamasi.DisYayilma)
            {
                float onceki = d.HalkaCephesi;
                d.HalkaCephesi = Math.Min(Sabitler.HalkaDisYaricap,
                    onceki + (Sabitler.HalkaDisYaricap - Sabitler.HalkaIcYaricap) / Sabitler.HalkaYayilma * dt);
                // Yalnız cephenin üstünden geçtiği oyuncu vurulur; içeride kalan güvendedir.
                if (!d.HucumVurdu && d.HalkaOncekiMesafe > onceki && mesafe > Sabitler.HalkaIcYaricap && mesafe <= d.HalkaCephesi)
                {
                    d.HucumVurdu = true;
                    DusmanVurdu(d, Sabitler.HalkaHasar, d.HedefNokta, olaylar);
                }
                d.HalkaOncekiMesafe = mesafe;
                if (d.HalkaCephesi < Sabitler.HalkaDisYaricap) return;
                d.HalkaAsamasi = HalkaAsamasi.Yok;
                d.SaldiriSoguma = Sabitler.BossDarbeSoguma;
                d.ToparlanmaKalan = Sabitler.HalkaToparlanma;
                return;
            }

            d.UyariKalan -= dt;
            if (d.UyariKalan > 0f) return;
            if (d.HalkaAsamasi == HalkaAsamasi.Ic)
            {
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossDarbeIndi, d.Id, d.Konum, d.HedefNokta, Sabitler.HalkaHasar, true));
                if (mesafe <= Sabitler.HalkaIcYaricap) DusmanVurdu(d, Sabitler.HalkaHasar, d.HedefNokta, olaylar);
                d.HalkaAsamasi = HalkaAsamasi.DisUyari;
                d.UyariSuresi = Math.Max(MinUyariSuresi, Sabitler.HalkaAraligi);
                d.UyariKalan = d.UyariSuresi;
                return;
            }
            d.SaldiriHazirliyor = false;
            d.HalkaAsamasi = HalkaAsamasi.DisYayilma;
            d.HalkaCephesi = Sabitler.HalkaIcYaricap;
            d.HalkaOncekiMesafe = mesafe;
            d.HucumVurdu = false;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossDisHalka, d.Id, d.Konum, d.HedefNokta, Sabitler.HalkaHasar, true));
        }

        // ---- Kayıt noktası ----

        private sealed class KayitNoktasi
        {
            public int DalgaNo, Seviye, Xp, SonrakiSeviyeXp, MaxCan, Olduren, TeklifSayisi;
            public uint KartRng;
            public bool IkizDarbe;
            public string SabitKart;
            public string[] Kartlar;
            // Sefer: çıkmış sürüler geri gelmez, verilmiş ek Polen kalır.
            public bool[] Suruler;
            public int EkPolen;
            // Çevre: kayıttan sonra açılan sandık bedeliyle birlikte geri kapanır; Polen iki kez ödenmez.
            public bool SandikAcildi, KoseAcildi;
            public int KesifPoleni;
        }

        private KayitNoktasi _kayit;
        /// <summary>Bu koşuda şimdiye kadar ödenen Polen; tekrar denemede yalnız üstüne eklenen ödenir.</summary>
        private KosuOdulu _odenen;

        public bool KayitVar => _kayit != null;
        public int KayitDalgasi => _kayit != null ? _kayit.DalgaNo : 0;
        public bool KayittanDevamEdilebilir => Durum == SavasDurumu.Yenilgi && KayitVar;

        private void KayitAl(List<DalgaOlayi> olaylar)
        {
            _kayit = new KayitNoktasi
            {
                DalgaNo = DalgaNo, Seviye = Seviye, Xp = Xp, SonrakiSeviyeXp = SonrakiSeviyeXp, MaxCan = OyuncuMaxCan,
                Olduren = OldurulenSayisi, TeklifSayisi = _kartTeklifSayisi, KartRng = _kartRng, IkizDarbe = IkizDarbeAktif,
                SabitKart = SabitKartId,
                Kartlar = _secimSirasi.ToArray(),
                Suruler = _suruCikti.ToArray(),
                EkPolen = JeneratorEkPoleni,
                SandikAcildi = SandikAcildi,
                KoseAcildi = KoseAcildi,
                KesifPoleni = KesifPoleni
            };
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KayitAlindi, 0, OyuncuKonum, OyuncuKonum, DalgaNo));
        }

        /// <summary>
        /// Yenilgiden sonra kayıtlı dalgaya aynı kartlar ve tam canla döner. Alınmış sandık, patlamış kasa,
        /// harcanmış yenileme ve ödenmiş Polen geri gelmez.
        /// </summary>
        public bool KayittanDevam(List<DalgaOlayi> olaylar = null)
        {
            if (!KayittanDevamEdilebilir) return false;
            KayitNoktasi k = _kayit;
            bool odulAlindi = OdulAlindi;
            int yenileme = KalanYenileme;
            // Çıkmış altın ve kazandırdığı Polen geri gelmez; bekleyen çıkış yerinde kalır.
            int altinPoleni = AltinPoleni, altinDalga1 = _altinDalga1, altinDalga2 = _altinDalga2;
            float altinEsik1 = _altinEsik1, altinEsik2 = _altinEsik2;
            uint altinRng = _altinRng;
            // Alınmış intikam da öyle: böcek ikinci kez çıkmaz, Poleni iki kez ödenmez.
            bool intikamAlindi = IntikamAlindi;
            int intikamPoleni = IntikamPoleni;
            var patlayan = new HashSet<int>();
            for (int i = 0; i < Kasalar.Count; i++) if (Kasalar[i].Durum == KasaDurumu.Patladi) patlayan.Add(Kasalar[i].Id);

            KosuyuSifirla(Silah);

            for (int i = 0; i < k.Kartlar.Length; i++)
            {
                if (!_secilenKartlar.Add(k.Kartlar[i])) continue;
                _secimSirasi.Add(k.Kartlar[i]);
                KartEtkisiUygula(k.Kartlar[i]);
            }
            IkizDarbeAktif = k.IkizDarbe;
            SimsekKulesiAktif = Imza == "EZ";
            KorHalkasiAktif = Imza == "FA";
            SabitKartId = k.SabitKart;
            DalgaNo = k.DalgaNo;
            Seviye = k.Seviye;
            Xp = k.Xp;
            SonrakiSeviyeXp = k.SonrakiSeviyeXp;
            OldurulenSayisi = k.Olduren;
            _kartTeklifSayisi = k.TeklifSayisi;
            _kartRng = k.KartRng;
            KalanYenileme = yenileme;
            OyuncuMaxCan = k.MaxCan;
            OyuncuCan = OyuncuMaxCan;
            if (SeferVar) SeferKaydiniYukle(k);
            else
            {
                JeneratorUyandi = true;
                JeneratorTamamlandi = true;
                JeneratorSarj = JeneratorSarjSuresi;
            }
            CevreKaydiniYukle(k);
            OdulAlindi = odulAlindi;
            AltinPoleni = altinPoleni;
            _altinDalga1 = altinDalga1;
            _altinDalga2 = altinDalga2;
            _altinEsik1 = altinEsik1;
            _altinEsik2 = altinEsik2;
            _altinRng = altinRng;
            IntikamAlindi = intikamAlindi;
            IntikamPoleni = intikamPoleni;
            for (int i = 0; i < Kasalar.Count; i++) if (patlayan.Contains(Kasalar[i].Id)) Kasalar[i].Durum = KasaDurumu.Patladi;

            DalgaDogur(DalgaNo, olaylar);
            return true;
        }
    }
}

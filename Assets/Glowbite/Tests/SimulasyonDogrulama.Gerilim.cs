using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // İntikam Böceği (yenilgi → kayıt → sonraki koşu → ödül) ve Gece Avcısı (oyalanma, kovalama, çalı ve ışıkla kurtulma).
    public static partial class SimulasyonDogrulama
    {
        private static readonly DusmanTuru[] IntikamTurleri = { DusmanTuru.Bit, DusmanTuru.Kosucu, DusmanTuru.Kabuk, DusmanTuru.Tukuren, DusmanTuru.Kazici, DusmanTuru.Anac };

        private static void GerilimTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("GerilimVerisiUyumTesti", () => GerilimVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("DevirenTurKaydedilirTesti", DevirenTurKaydedilirTesti, ref gecen);
            Calistir("BossVeAsitIntikamDogurmazTesti", BossVeAsitIntikamDogurmazTesti, ref gecen);
            Calistir("IntikamKaydiOkunurYazilirTesti", IntikamKaydiOkunurYazilirTesti, ref gecen);
            Calistir("IntikamBocegiDogarTesti", IntikamBocegiDogarTesti, ref gecen);
            Calistir("IntikamAlinincaOdulTesti", IntikamAlinincaOdulTesti, ref gecen);
            Calistir("IntikamKayittanDevamTesti", IntikamKayittanDevamTesti, ref gecen);
            Calistir("AvciOyalanmaSayaciTesti", AvciOyalanmaSayaciTesti, ref gecen);
            Calistir("AvciKovalarVeUyariliDalarTesti", AvciKovalarVeUyariliDalarTesti, ref gecen);
            Calistir("AvciCaliyaGirinceCekilirTesti", AvciCaliyaGirinceCekilirTesti, ref gecen);
            Calistir("AvciIsiktaDuraklarVeCekilirTesti", AvciIsiktaDuraklarVeCekilirTesti, ref gecen);
            Calistir("AvciKusatmadaDuraklarTesti", AvciKusatmadaDuraklarTesti, ref gecen);
            Calistir("AvciDusurulurTesti", AvciDusurulurTesti, ref gecen);
            Calistir("GerilimsizHaritaDegismezTesti", GerilimsizHaritaDegismezTesti, ref gecen);
        }

        // ---- Yardımcılar ----

        private static readonly SimVektor2 AcikYer = new SimVektor2(0f, -39.6f);

        private static DusmanVarligi AvciyiBul(DalgaSavasSimulasyonu sim) => sim.Dusmanlar.Find(d => d.Hayatta && d.Tur == DusmanTuru.GeceAvcisi);

        /// <summary>Duran oyuncuyu avcı belirene kadar karanlıkta bekletir.</summary>
        private static DusmanVarligi AvciyiCagir(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar = null)
        {
            Bekle(sim, sim.Sabitler.AvciSuresi + sim.Sabitler.AvciUyari + 0.1f, olaylar);
            DusmanVarligi a = AvciyiBul(sim);
            Dogrula(a != null && sim.Avci == AvciDurumu.Kovaliyor, "Karanlikta oyalanana Gece Avcisi gelmeli");
            return a;
        }

        /// <summary>Oyuncunun yanındaki tek böcek vurur; oyuncunun canı bir darbeliktir.</summary>
        private static DalgaSavasSimulasyonu Devril(DusmanTuru tur, SimVektor2 yer, List<DalgaOlayi> olaylar)
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(yer);
            typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuCan").SetValue(sim, 1);
            typeof(DalgaSavasSimulasyonu).GetMethod("TekDogur", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(sim, new object[] { tur, yer + new SimVektor2(0f, 2.6f) });
            sim.Dusmanlar[0].SaldiriSoguma = 0f;
            for (int i = 0; i < 60 * 40 && sim.Durum == SavasDurumu.DevamEdiyor; i++) sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.Durum == SavasDurumu.Yenilgi, tur + " oyuncuyu devirebilmeli");
            return sim;
        }

        private static DalgaSavasSimulasyonu IntikamSahnesi(DusmanTuru tur, SimVektor2 ara, bool dereceli = false)
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            h.Baslangic = h.Intikam + ara;
            h.Suruler = Array.Empty<SuruTanimi>();
            h.Gezginler = Array.Empty<float[]>();
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true, FenerKisiti = true, IntikamHedefi = tur, DereceliMod = dereceli };
            sim.Baslat(SilahTuru.IgneTufegi);
            return sim;
        }

        private static void Vur(DalgaSavasSimulasyonu sim, DusmanVarligi d, int hasar, List<DalgaOlayi> olaylar) =>
            typeof(DalgaSavasSimulasyonu).GetMethod("DusmanaHasarVer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(sim, new object[] { d, hasar, sim.OyuncuKonum, false, olaylar, 0f, true });

        // ---- Veri ----

        private static void GerilimVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "revengeBug.hpFactor", s.IntikamCanCarpani }, { "revengeBug.showRange", s.IntikamGorunme }, { "revengeBug.polen", s.IntikamPolen }, { "revengeBug.heal", s.IntikamCan },
                { "nightHunter.idleSeconds", s.AvciSuresi }, { "nightHunter.warnSeconds", s.AvciUyari }, { "nightHunter.spawnRange", s.AvciDogusMesafe }, { "nightHunter.hp", s.AvciCan },
                { "nightHunter.xp", s.AvciXp }, { "nightHunter.speed", s.AvciHiz }, { "nightHunter.radius", s.AvciYaricap }, { "nightHunter.turnDegrees", s.AvciDonusDerece },
                { "nightHunter.damage", s.AvciHasar }, { "nightHunter.strikeRange", s.AvciMenzil }, { "nightHunter.strikeWarn", s.AvciDalisUyari }, { "nightHunter.strikeLength", s.AvciDalisUzunluk },
                { "nightHunter.strikeSpeed", s.AvciDalisHizi }, { "nightHunter.strikeHalfWidth", s.AvciDalisYari }, { "nightHunter.strikeCooldown", s.AvciSoguma }, { "nightHunter.recoverSeconds", s.AvciToparlanma }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", p[1]), 0.0001f, kv.Key);
            }
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            DiziEsit(SayiDizisi(VeriOku(kurallarJsonYolu, "orman_seferi.json"), "revengePlace"), Duz(h.Intikam), "revengePlace");

            Dogrula(s.AvciDalisUyari >= DalgaSavasSimulasyonu.MinUyariSuresi, "Avcinin dalisi en az 0,85 sn uyarmali");
            Dogrula(s.AvciHiz > s.OyuncuHiz, "Avci yuruyen oyuncuya yetismeli");
            Dogrula(h.Intikam.Y > -12f && h.Intikam.Y < h.YariDerinlik && Gezilebilir(h, 0.8f)(h.Intikam) && Aciklik(h, h.Intikam) > 0.9f, "Intikam yeri orta veya ust bolgede ve yurunur olmali");
            foreach (JeneratorTanimi j in h.Jeneratorler) Dogrula(SimVektor2.Mesafe(j.Konum, h.Intikam) > s.GuvenliYaricap + 0.8f, "Intikam yeri guvenli halkanin disinda olmali");
            foreach (AsitBirikintisi a in h.Asitler) Dogrula(SimVektor2.Mesafe(a.Konum, h.Intikam) > a.Yaricap + 1f, "Intikam yeri asitte olmamali");
        }

        // ---- İntikam Böceği ----

        private static void DevirenTurKaydedilirTesti()
        {
            foreach (DusmanTuru tur in IntikamTurleri)
            {
                var olaylar = new List<DalgaOlayi>();
                DalgaSavasSimulasyonu sim = Devril(tur, AcikYer, olaylar);
                // Anaç çoğu kez yavrusuyla vurur: deviren gerçekte vurandır.
                Dogrula(sim.DevirenTur == tur || tur == DusmanTuru.Anac && sim.DevirenTur == DusmanTuru.Bit, $"Deviren tur bilinmeli: {tur} / {sim.DevirenTur}");
                var kayit = new KaliciKayit();
                kayit.KosuIsle(sim);
                Dogrula(kayit.IntikamHedefi == sim.DevirenTur, tur + " intikam hedefi olarak kaydedilmeli");
            }

            // Yeni koşu, devireni sıfırlar.
            DalgaSavasSimulasyonu yeni = Devril(DusmanTuru.Kabuk, AcikYer, null);
            yeni.Baslat(SilahTuru.IgneTufegi);
            Dogrula(yeni.DevirenTur == null, "Yeni kosu temiz baslamali");
        }

        private static void BossVeAsitIntikamDogurmazTesti()
        {
            var kayit = new KaliciKayit();
            kayit.KosuIsle(Devril(DusmanTuru.Kosucu, AcikYer, null));
            Dogrula(kayit.IntikamHedefi == DusmanTuru.Kosucu, "On kosul");

            DalgaSavasSimulasyonu boss = Devril(DusmanTuru.Tokmak, AcikYer, null);
            Dogrula(boss.DevirenTur == null, "Tokmak intikam hedefi olmamali");
            kayit.KosuIsle(boss);

            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            DalgaSavasSimulasyonu asit = CevreSahnesi(h.Asitler[0].Konum);
            Bekle(asit, 20f);
            Dogrula(asit.Durum == SavasDurumu.Yenilgi && asit.DevirenTur == null, "Asit intikam dogurmamali");
            kayit.KosuIsle(asit);

            DalgaSavasSimulasyonu avci = CevreSahnesi(AcikYer);
            AvciyiCagir(avci);
            typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuCan").SetValue(avci, 1);
            for (int i = 0; i < 60 * 20 && avci.Durum == SavasDurumu.DevamEdiyor; i++) avci.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(avci.Durum == SavasDurumu.Yenilgi && avci.DevirenTur == null, "Gece Avcisi intikam dogurmamali");
            kayit.KosuIsle(avci);
            Dogrula(kayit.IntikamHedefi == DusmanTuru.Kosucu, "Eski hedef yerinde kalmali");
        }

        private static void IntikamKaydiOkunurYazilirTesti()
        {
            foreach (DusmanTuru tur in IntikamTurleri)
            {
                var kayit = new KaliciKayit { Polen = 7 };
                kayit.KosuIsle(Devril(tur, AcikYer, null));
                DusmanTuru? hedef = kayit.IntikamHedefi;
                KaliciKayit okunan = KaliciKayit.Oku(kayit.Yaz());
                Dogrula(hedef.HasValue && okunan.IntikamHedefi == hedef && okunan.Polen == kayit.Polen, "Hedef kapanip acilinca kalmali: " + tur);
                Dogrula(!okunan.IntikamTemizle(DusmanTuru.Tokmak) && okunan.IntikamHedefi == hedef, "Baska turun olumu hedefi silmemeli");
                Dogrula(okunan.IntikamTemizle(hedef.Value) && okunan.IntikamHedefi == null && KaliciKayit.Oku(okunan.Yaz()).IntikamHedefi == null, "Alinan intikam silinmeli");
            }
            // Eski kayıtta alan yoktur; bozuk veya boss değeri hedef sayılmaz.
            Dogrula(KaliciKayit.Oku("120;3;4;0;0;1;0;0;0;0;0;1").IntikamHedefi == null, "Eski kayit hedefsiz okunmali");
            foreach (int bozuk in new[] { (int)DusmanTuru.Tokmak + 1, (int)DusmanTuru.AltinBocek + 1, (int)DusmanTuru.GeceAvcisi + 1, 99, -4 })
                Dogrula(KaliciKayit.Oku("120;3;4;0;0;1;0;0;0;0;0;1;" + bozuk).IntikamHedefi == null, "Gecersiz hedef okunmamali: " + bozuk);
        }

        private static void IntikamBocegiDogarTesti()
        {
            foreach (DusmanTuru tur in IntikamTurleri)
            {
                // Merdivendeki oyuncu fark etme menzilinin dışındadır: işaretli böcek yerinde devriye gezer.
                DalgaSavasSimulasyonu sim = IntikamSahnesi(tur, new SimVektor2(-2.2f, -11.2f));
                var olaylar = new List<DalgaOlayi>();
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                List<DusmanVarligi> isaretli = sim.Dusmanlar.FindAll(d => d.Intikam);
                Dogrula(isaretli.Count == 1 && isaretli[0].Tur == tur && !isaretli[0].Gomulu, tur + " tek Intikam Bocegi olarak cikmali");
                DusmanVarligi b = isaretli[0];
                Dogrula(SimVektor2.Mesafe(b.Konum, sim.Harita.Intikam) < 0.5f, "Orta bolgedeki yerinde olmali: " + b.Konum);
                DalgaSavasSimulasyonu duz = CevreSahnesi(AcikYer);
                typeof(DalgaSavasSimulasyonu).GetMethod("TekDogur", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(duz, new object[] { tur, AcikYer });
                Dogrula(b.MaxCan == (int)Math.Round(duz.Dusmanlar[0].MaxCan * sim.Sabitler.IntikamCanCarpani) && b.Can == b.MaxCan, "Hafifce dayanikli olmali: " + b.MaxCan);
                Bekle(sim, 3f, olaylar);
                Dogrula(b.Algi == DusmanAlgisi.Devriye && SimVektor2.Mesafe(b.Konum, sim.Harita.Intikam) < 4f, tur + " oyuncuyu gormeden yerini birakmamali");
                // Yaklaşınca fark eder.
                for (int i = 0; i < 60 * 3 && b.Algi != DusmanAlgisi.Takip; i++) sim.Adim(Adimlik, Git(sim, sim.Harita.Intikam), olaylar);
                Dogrula(b.Algi == DusmanAlgisi.Takip, tur + " yaklasani fark etmeli");
                Bekle(sim, 0.2f, olaylar);
                Dogrula(Say(olaylar, DalgaOlayTuru.IntikamBelirdi) == 1, "Yaklasinca bir kez duyurulmali");
                Dogrula(sim.Dusmanlar.FindAll(d => d.Intikam).Count == 1, "Ikinci kez cikmamali");
            }
            Dogrula(!IntikamAdimi(IntikamSahnesi(DusmanTuru.Bit, new SimVektor2(0f, -5f), true)), "Derecelide intikam cikmamali");
            Dogrula(!IntikamAdimi(IntikamSahnesi(DusmanTuru.Tokmak, new SimVektor2(0f, -5f))), "Boss intikami cikmamali");
        }

        private static bool IntikamAdimi(DalgaSavasSimulasyonu sim)
        {
            Bekle(sim, 0.5f);
            return sim.Dusmanlar.Exists(d => d.Intikam);
        }

        private static void IntikamAlinincaOdulTesti()
        {
            DalgaSavasSimulasyonu sim = IntikamSahnesi(DusmanTuru.Kabuk, new SimVektor2(-0.8f, -8.2f));
            var olaylar = new List<DalgaOlayi>();
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuCan").SetValue(sim, 30);
            DusmanVarligi b = sim.Dusmanlar.Find(d => d.Intikam);
            Vur(sim, b, b.Can, olaylar);
            SavasSabitleri s = sim.Sabitler;
            Dogrula(s.IntikamPolen == 25, "Intikam 25 Polen vermeli");
            Dogrula(!b.Hayatta && sim.IntikamAlindi && sim.IntikamPoleni == 25 && sim.OyuncuCan == 30 + s.IntikamCan, "Polen ve can hemen islenmeli");
            DalgaOlayi o = olaylar.Find(x => x.Tur == DalgaOlayTuru.IntikamAlindi);
            Dogrula(o.Deger == 25 && Say(olaylar, DalgaOlayTuru.IntikamAlindi) == 1 && Say(olaylar, DalgaOlayTuru.DusmanOldu) == 1, "Intikam bir kez duyurulmali");
            Bekle(sim, 4f, olaylar);
            Dogrula(!sim.Dusmanlar.Exists(d => d.Hayatta && d.Intikam), "Yenilen Intikam Bocegi geri gelmemeli");

            // Can tavanı aşılmaz.
            DalgaSavasSimulasyonu tam = IntikamSahnesi(DusmanTuru.Bit, new SimVektor2(-0.8f, -8.2f));
            tam.Adim(Adimlik, HareketNiyeti.Bos);
            Vur(tam, tam.Dusmanlar.Find(d => d.Intikam), 9999, null);
            Dogrula(tam.OyuncuCan == tam.OyuncuMaxCan, "Can azamiyi asmamali");

            typeof(DalgaSavasSimulasyonu).GetMethod("OyuncuyaHasarVer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(sim, new object[] { 9999, sim.OyuncuKonum, olaylar });
            Dogrula(sim.Durum == SavasDurumu.Yenilgi && sim.Odul.Intikam == 25 && sim.Odul.Toplam >= 25, "Ozet Intikam +25 icermeli");
            var kayit = KaliciKayit.Oku("0;1;0;0;0;0;0;0;0;0;0;1;" + ((int)DusmanTuru.Kabuk + 1));
            Dogrula(kayit.IntikamHedefi == DusmanTuru.Kabuk && kayit.IntikamTemizle(sim.IntikamTuru.Value), "Kayit temizlenmeli");
            kayit.KosuIsle(sim);
            Dogrula(kayit.IntikamHedefi == null && kayit.Polen == sim.Odul.Toplam, "Polen cuzdana girmeli, temizlenen hedef geri gelmemeli");
        }

        private static void IntikamKayittanDevamTesti()
        {
            var yenilgi = typeof(DalgaSavasSimulasyonu).GetMethod("OyuncuyaHasarVer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            foreach (bool alindi in new[] { true, false })
            {
                var sim = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.OrmanSeferi(), SaldiriKapali = true, FenerKisiti = true, IntikamHedefi = DusmanTuru.Kosucu };
                sim.Baslat(SilahTuru.IgneTufegi);
                if (alindi)
                {
                    typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").SetValue(sim, sim.Harita.Intikam + new SimVektor2(0f, -8f));
                    sim.Adim(Adimlik, HareketNiyeti.Bos);
                    Vur(sim, sim.Dusmanlar.Find(d => d.Intikam), 9999, null);
                }
                // SeferJeneratoru böcekleri ödülsüz kaldırır: ilk yolda alınmayan intikam kayıtla geri gelir.
                SeferJeneratoru(sim);
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                Dogrula(sim.KayitVar, "Kayit alinmali");
                yenilgi.Invoke(sim, new object[] { 9999, sim.OyuncuKonum, null });
                var kayit = new KaliciKayit();
                kayit.KosuIsle(sim);
                int ilk = sim.Odul.Intikam;
                Dogrula(sim.KayittanDevam(), "Isiktan devam edilebilmeli");
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                Dogrula(sim.Dusmanlar.Exists(d => d.Hayatta && d.Intikam) == !alindi, "Alinan intikam geri gelmemeli, alinmayan beklemeli");
                sim.Baslangictan(yenilgi);
                Dogrula(ilk == (alindi ? 25 : 0) && sim.Odul.Intikam == 0 && sim.IntikamPoleni == ilk, "Intikam Poleni iki kez odenmemeli");
            }
        }

        // Koruma süresini geçirip aynı koşuyu yeniden yenilgiye götürür.
        private static void Baslangictan(this DalgaSavasSimulasyonu sim, System.Reflection.MethodInfo yenilgi)
        {
            yenilgi.Invoke(sim, new object[] { 9999, sim.OyuncuKonum, null });
            Dogrula(sim.Durum == SavasDurumu.Yenilgi, "Ikinci yenilgi");
        }

        // ---- Gece Avcısı ----

        private static void AvciOyalanmaSayaciTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer);
            SavasSabitleri s = sim.Sabitler;
            var olaylar = new List<DalgaOlayi>();
            Dogrula(s.AvciSuresi >= 60f && s.AvciSuresi <= 90f, "Oyalanma suresi 75 sn dolayinda olmali");
            Bekle(sim, s.AvciSuresi - 1f, olaylar);
            Dogrula(sim.Avci == AvciDurumu.Yok && Say(olaylar, DalgaOlayTuru.AvciYaklasiyor) == 0, "Sure dolmadan gelmemeli");
            Yakin(sim.AvciSayaci, s.AvciSuresi - 1f, 0.05f, "Sayac karanlikta islemeli");
            Bekle(sim, 1.1f, olaylar);
            Dogrula(sim.Avci == AvciDurumu.Yaklasiyor && Say(olaylar, DalgaOlayTuru.AvciYaklasiyor) == 1 && AvciyiBul(sim) == null, "Once uyari gelmeli");
            Dogrula(olaylar.Find(o => o.Tur == DalgaOlayTuru.AvciYaklasiyor).Deger >= 850, "Uyari en az 0,85 sn surmeli");
            Bekle(sim, s.AvciUyari, olaylar);
            DusmanVarligi a = AvciyiBul(sim);
            Dogrula(a != null && Say(olaylar, DalgaOlayTuru.AvciBelirdi) == 1, "Uyaridan sonra avci belirmeli");
            Dogrula(SimVektor2.Mesafe(a.Konum, sim.OyuncuKonum) > 5f && !sim.KonideMi(a.Konum, a.Yaricap), "Fenerin disindaki karanliktan gelmeli: " + a.Konum);
            Dogrula(sim.DalgaKalanDusmanSayisi == 0, "Avci dalgaya sayilmamali");

            // Jeneratör yakmak sayacı baştan başlatır.
            DalgaSavasSimulasyonu yakan = CevreSahnesi(JeneratorOnu(SektorHaritasi.OrmanSeferi(), 0) + new SimVektor2(5f, -1f));
            Bekle(yakan, 40f);
            Dogrula(yakan.AvciSayaci > 39f, "On kosul");
            SeferJeneratoru(yakan);
            yakan.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(yakan.SeferYolda && yakan.AvciSayaci < 0.1f, "Yanan jenerator sayaci sifirlamali");
        }

        private static void AvciKovalarVeUyariliDalarTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer);
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi a = AvciyiCagir(sim, olaylar);
            olaylar.Clear();
            float t = 0f, gerildi = -1f, daldi = -1f, vurdu = -1f;
            for (int i = 0; i < 60 * 12 && vurdu < 0f; i++)
            {
                int can = sim.OyuncuCan;
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                t += Adimlik;
                if (gerildi < 0f && Say(olaylar, DalgaOlayTuru.AvciGerildi) > 0) gerildi = t;
                if (daldi < 0f && Say(olaylar, DalgaOlayTuru.AvciDaldi) > 0) daldi = t;
                if (sim.OyuncuCan < can) vurdu = t;
                Dogrula(sim.OyuncuCan == can || daldi > 0f, "Avci uyarisiz vurmamali");
            }
            Dogrula(gerildi > 0f && gerildi < 5f, "Avci oyuncuya yetismeli: " + gerildi);
            Dogrula(daldi - gerildi >= 0.84f && vurdu >= daldi, $"Dalis 0,85 sn onceden belli olmali: {gerildi} {daldi} {vurdu}");
            Dogrula(sim.OyuncuMaxCan - sim.OyuncuCan == sim.Sabitler.AvciHasar, "Dalis bir kez vurmali");

            // Hat kilitlidir: gerilince yana çekilen vurulmaz.
            DalgaSavasSimulasyonu kacan = CevreSahnesi(AcikYer);
            a = AvciyiCagir(kacan, olaylar);
            for (int i = 0; i < 60 * 6 && !a.SaldiriHazirliyor; i++) kacan.Adim(Adimlik, HareketNiyeti.Bos);
            SimVektor2 hat = (a.HedefNokta - a.Konum).Normalize(), yan = new SimVektor2(-hat.Y, hat.X);
            if (Aciklik(kacan.Harita, kacan.OyuncuKonum + yan * 2f) < 0.4f) yan = yan * -1f;
            for (int i = 0; i < 60 * 3 && (a.SaldiriHazirliyor || a.Hucumda); i++) kacan.Adim(Adimlik, Yuru(yan));
            Dogrula(kacan.OyuncuCan == kacan.OyuncuMaxCan, "Yana cekilen oyuncu vurulmamali");
            Dogrula(a.ToparlanmaKalan > 0f, "Iskalayan avci acik kalmali");
        }

        private static void AvciCaliyaGirinceCekilirTesti()
        {
            SimVektor2 cali = SektorHaritasi.OrmanSeferi().Calilar[0];
            DalgaSavasSimulasyonu sim = CevreSahnesi(cali + new SimVektor2(-1.9f, -0.6f));
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi a = AvciyiCagir(sim, olaylar);
            for (int i = 0; i < 120 && !sim.Gizli; i++) sim.Adim(Adimlik, Git(sim, cali), olaylar);
            Dogrula(sim.Gizli, "On kosul: oyuncu calida");
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(!a.Hayatta && AvciyiBul(sim) == null && sim.Avci == AvciDurumu.Yok, "Calida avci hedefini kaybetmeli");
            Dogrula(Say(olaylar, DalgaOlayTuru.AvciCekildi) == 1 && Say(olaylar, DalgaOlayTuru.DusmanOldu) == 0 && sim.OldurulenSayisi == 0, "Cekilme olum sayilmamali");
            Dogrula(sim.AvciSayaci <= 0f, "Sayac sifirlanmali");
            Bekle(sim, 2f, olaylar);
            Dogrula(sim.Gizli && sim.AvciSayaci <= 0f, "Calida sayac islememeli");
            Bekle(sim, 20f, olaylar);
            Dogrula(sim.AvciSayaci > 10f && Say(olaylar, DalgaOlayTuru.AvciBelirdi) == 1, "Cikinca sayac bastan baslamali");

            // Uyarı sırasında saklanan avcıyı hiç görmez.
            DalgaSavasSimulasyonu erken = CevreSahnesi(cali + new SimVektor2(-1.9f, -0.6f));
            Bekle(erken, erken.Sabitler.AvciSuresi + 0.1f);
            Dogrula(erken.Avci == AvciDurumu.Yaklasiyor, "On kosul: uyari");
            olaylar.Clear();
            for (int i = 0; i < 90; i++) erken.Adim(Adimlik, Git(erken, cali), olaylar);
            Dogrula(erken.Avci == AvciDurumu.Yok && Say(olaylar, DalgaOlayTuru.AvciBelirdi) == 0 && olaylar.Find(o => o.Tur == DalgaOlayTuru.AvciCekildi).HedefId == 0, "Uyariya uyan avciyi gormemeli");
        }

        private static void AvciIsiktaDuraklarVeCekilirTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(JeneratorOnu(SektorHaritasi.OrmanSeferi(), 0));
            SeferJeneratoru(sim);
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            HepsiniKaldir(sim);
            SimVektor2 j = sim.Jeneratorler[0].Konum, isik = j + new SimVektor2(2f, 1.6f), karanlik = j + new SimVektor2(7f, 1.6f);
            for (int i = 0; i < 240 && !sim.Guvende; i++) sim.Adim(Adimlik, Git(sim, isik));
            Dogrula(sim.Guvende && sim.SeferYolda, "On kosul: guvenli halka");
            float once = sim.AvciSayaci;
            Bekle(sim, sim.Sabitler.AvciSuresi + 10f);
            Dogrula(sim.Avci == AvciDurumu.Yok && Math.Abs(sim.AvciSayaci - once) < 0.001f, "Guvenli halkada sayac durmali");

            for (int i = 0; i < 240 && sim.Guvende; i++) sim.Adim(Adimlik, Git(sim, karanlik));
            Dogrula(!sim.Guvende, "On kosul: karanlik");
            Bekle(sim, 5f);
            Dogrula(sim.AvciSayaci > once + 4.5f, "Karanlikta sayac kaldigi yerden islemeli");
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi a = AvciyiCagir(sim, olaylar);
            for (int i = 0; i < 240 && !sim.Guvende; i++) sim.Adim(Adimlik, Git(sim, isik), olaylar);
            Dogrula(sim.Guvende, "Oyuncu isiga donebilmeli");
            Dogrula(!a.Hayatta && sim.Avci == AvciDurumu.Yok && sim.AvciSayaci <= 0f && Say(olaylar, DalgaOlayTuru.AvciCekildi) == 1, "Isiga girince avci cekilmeli ve sayac sifirlanmali");
        }

        private static void AvciKusatmadaDuraklarTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(JeneratorOnu(SektorHaritasi.OrmanSeferi(), 0) + new SimVektor2(5f, -1f));
            Bekle(sim, 20f);
            float once = sim.AvciSayaci;
            SimVektor2 on = JeneratorOnu(sim.Harita, 0);
            for (int i = 0; i < 300 && !sim.KusatmaSuruyor; i++) sim.Adim(Adimlik, Git(sim, on));
            Dogrula(sim.KusatmaSuruyor, "On kosul: kusatma");
            float basta = sim.AvciSayaci;
            Dogrula(basta >= once, "On kosul: sayac");
            for (int i = 0; i < 60 * 10; i++) { HepsiniKaldir(sim); sim.Adim(Adimlik, HareketNiyeti.Bos); }
            Dogrula(sim.KusatmaSuruyor && Math.Abs(sim.AvciSayaci - basta) < 0.001f && sim.Avci == AvciDurumu.Yok, "Kusatmada sayac durmali");
        }

        private static void AvciDusurulurTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer);
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi a = AvciyiCagir(sim, olaylar);
            Dogrula(a.MaxCan > sim.Sabitler.KabukCan * 2, "Avci siradan bocekten dayanikli olmali");
            Vur(sim, a, a.Can, olaylar);
            Dogrula(!a.Hayatta && Say(olaylar, DalgaOlayTuru.DusmanOldu) == 1 && sim.Kristaller.Count == 1 && sim.Kristaller[0].Miknatisli, "Dusen avci XP vermeli");
            Bekle(sim, 1f, olaylar);
            Dogrula(sim.Avci == AvciDurumu.Yok && sim.AvciSayaci > 0.5f && sim.AvciSayaci < 1.1f && Say(olaylar, DalgaOlayTuru.AvciCekildi) == 0, "Avci dusunce sayac bastan baslamali");
        }

        private static void GerilimsizHaritaDegismezTesti()
        {
            foreach (SektorHaritasi h in new[] { SektorHaritasi.FideTezgahi(), SektorHaritasi.OrmanGecidi() })
            {
                var olaylar = new List<DalgaOlayi>();
                var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true, IntikamHedefi = DusmanTuru.Bit };
                sim.Baslat(SilahTuru.KokCekici, olaylar);
                YenilgiyeBirak(sim, olaylar);
                Dogrula(sim.IntikamTuru == null && sim.DevirenTur == null && sim.Avci == AvciDurumu.Yok && sim.AvciSayaci <= 0f, h.Ad + " intikam ve avci tanimamali");
                Dogrula(!olaylar.Exists(o => o.Tur >= DalgaOlayTuru.IntikamBelirdi), h.Ad + " gerilim olayi yayinlamamali");
                var kayit = new KaliciKayit();
                kayit.KosuIsle(sim);
                Dogrula(kayit.IntikamHedefi == null, h.Ad + " yenilgisi intikam hedefi yazmamali");
            }
        }
    }
}

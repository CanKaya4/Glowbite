using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Aksiyon paketi: dört sınıf pasifi, jeneratöre akın, Dikenli ve Karanlık Güve. Hepsi yalnız Orman seferinde.
    public static partial class SimulasyonDogrulama
    {
        private static void AksiyonTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("AksiyonVerisiUyumTesti", () => AksiyonVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("AgirOkHerUcuncuAtistaDelerTesti", AgirOkHerUcuncuAtistaDelerTesti, ref gecen);
            Calistir("ZincirBuyusuAzalarakSicrarTesti", ZincirBuyusuAzalarakSicrarTesti, ref gecen);
            Calistir("KiranSavurmaTamTurIterTesti", KiranSavurmaTamTurIterTesti, ref gecen);
            Calistir("GolgePatlamasiDorduncuVurustaTesti", GolgePatlamasiDorduncuVurustaTesti, ref gecen);
            Calistir("GolgeKombosuAradaSifirlanirTesti", GolgeKombosuAradaSifirlanirTesti, ref gecen);
            Calistir("JeneratorYakindakiUyuyanlariKaldirirTesti", JeneratorYakindakiUyuyanlariKaldirirTesti, ref gecen);
            Calistir("DikenliUyarirFirlarVeAcikKalirTesti", DikenliUyarirFirlarVeAcikKalirTesti, ref gecen);
            Calistir("DikenliYanaAdimlaBosaCikarTesti", DikenliYanaAdimlaBosaCikarTesti, ref gecen);
            Calistir("DikenliYuzeydeUyurTesti", DikenliYuzeydeUyurTesti, ref gecen);
            Calistir("GuveEngelUstundenYandanGelirTesti", GuveEngelUstundenYandanGelirTesti, ref gecen);
            Calistir("GuveUyariliDalarTesti", GuveUyariliDalarTesti, ref gecen);
            Calistir("GuveYerTuzagindanEtkilenmezTesti", GuveYerTuzagindanEtkilenmezTesti, ref gecen);
            Calistir("AksiyonBocekleriOrtaVeUstBolgedeTesti", AksiyonBocekleriOrtaVeUstBolgedeTesti, ref gecen);
            Calistir("AksiyonsuzHaritaDegismezTesti", AksiyonsuzHaritaDegismezTesti, ref gecen);
        }

        // ---- Yardımcılar ----

        private static DusmanVarligi Dogur(DalgaSavasSimulasyonu sim, DusmanTuru tur, SimVektor2 yer)
        {
            typeof(DalgaSavasSimulasyonu).GetMethod("TekDogur", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(sim, new object[] { tur, yer });
            return sim.Dusmanlar[sim.Dusmanlar.Count - 1];
        }

        private static int Eksilen(DusmanVarligi d) => d.MaxCan - d.Can;

        /// <summary>Olay sayısı dolana dek duran oyuncuyla ilerler.</summary>
        private static void OlayaDek(DalgaSavasSimulasyonu sim, DalgaOlayTuru tur, int adet, List<DalgaOlayi> olaylar, float enCok = 8f)
        {
            for (int i = 0; i < (int)(enCok / Adimlik) && Say(olaylar, tur) < adet; i++) sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(Say(olaylar, tur) >= adet, $"{tur} {adet} kez gelmeliydi: {Say(olaylar, tur)}");
        }

        // ---- Veri ----

        private static void AksiyonVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "classPassives.heavyArrowEvery", s.AgirOkHerKac }, { "classPassives.heavyArrowFactor", s.AgirOkCarpani }, { "classPassives.heavyArrowPierce", s.AgirOkDelme },
                { "classPassives.chainJumps", s.ZincirSicrama }, { "classPassives.chainRange", s.ZincirMenzil }, { "classPassives.chainPower", s.ZincirGucu },
                { "classPassives.cleaveEvery", s.KiranHerKac }, { "classPassives.cleaveFactor", s.KiranCarpani }, { "classPassives.cleaveExtraRange", s.KiranEkMenzil }, { "classPassives.cleavePush", s.KiranItme },
                { "classPassives.shadowEvery", s.GolgeHerKac }, { "classPassives.shadowFactor", s.GolgeCarpani }, { "classPassives.shadowComboSeconds", s.GolgeKomboSuresi },
                { "classPassives.shadowSpeedSeconds", s.GolgeHizSuresi }, { "classPassives.shadowSpeedFactor", s.GolgeHizCarpani }, { "classPassives.bossHpFactor", s.PasifBossCan },
                { "siegeRush.seconds", s.AkinSuresi }, { "siegeRush.speedFactor", s.AkinHizCarpani }, { "siegeRush.arrive", s.AkinVaris }, { "siegeRush.playerNear", s.AkinOyuncuPayi },
                { "spikeburst.hp", s.DikenliCan }, { "spikeburst.damage", s.DikenliHasar }, { "spikeburst.speed", s.DikenliHiz }, { "spikeburst.lockRange", s.DikenliKilitMesafe },
                { "spikeburst.warn", s.DikenliUyari }, { "spikeburst.radius", s.DikenliYaricap }, { "spikeburst.exposed", s.DikenliAcik }, { "spikeburst.cooldown", s.DikenliSoguma }, { "spikeburst.firstDelay", s.DikenliIlkBekleme },
                { "darkMoth.hp", s.GuveCan }, { "darkMoth.damage", s.GuveHasar }, { "darkMoth.speed", s.GuveHiz }, { "darkMoth.sideAngle", s.GuveYanAci }, { "darkMoth.turnDegrees", s.GuveDonusDerece },
                { "darkMoth.strikeRange", s.GuveMenzil }, { "darkMoth.strikeWarn", s.GuveUyari }, { "darkMoth.strikeLength", s.GuveDalisUzunluk }, { "darkMoth.strikeSpeed", s.GuveDalisHizi },
                { "darkMoth.strikeHalfWidth", s.GuveDalisYari }, { "darkMoth.strikeCooldown", s.GuveSoguma }, { "darkMoth.recoverSeconds", s.GuveToparlanma }, { "darkMoth.firstDelay", s.GuveIlkBekleme }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", p[1]), 0.0001f, kv.Key);
            }
            Yakin(s.DikenliUyari, 0.75f, 0.0001f, "Dikenli 0,75 sn uyarmali");
            Yakin(s.DikenliAcik, 1.5f, 0.0001f, "Dikenli 1,5 sn acik kalmali");
            // Uyarı boyunca yürüyen oyuncu her iki alandan da çıkabilmelidir.
            Dogrula(s.OyuncuHiz * s.DikenliUyari > s.DikenliYaricap * 2f, "Dikenli'nin alanindan yurunerek cikilabilmeli");
            Dogrula(s.OyuncuHiz * s.GuveUyari > s.GuveDalisYari * 2f, "Guve'nin hattindan yurunerek cikilabilmeli");
        }

        // ---- Sınıf pasifleri ----

        private static void AgirOkHerUcuncuAtistaDelerTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer, SilahTuru.IgneTufegi, true);
            DusmanVarligi on = Duran(sim, 1, AcikYer + new SimVektor2(0f, 2f)), orta = Duran(sim, 2, AcikYer + new SimVektor2(0.1f, 3.2f)), arka = Duran(sim, 3, AcikYer + new SimVektor2(-0.1f, 4.2f)),
                yan = Duran(sim, 4, AcikYer + new SimVektor2(1.6f, 2.6f));
            var olaylar = new List<DalgaOlayi>();
            OlayaDek(sim, DalgaOlayTuru.AtesEdildi, 2, olaylar);
            Dogrula(Eksilen(on) == 2 * sim.IgneHasari && Eksilen(orta) == 0 && Eksilen(arka) == 0, "Ilk iki ok tek hedefe normal vurmali");
            Dogrula(Say(olaylar, DalgaOlayTuru.AgirOkAtildi) == 0 && sim.SiradakiVurusGuclu, "Agir ok ucuncu atistir");
            OlayaDek(sim, DalgaOlayTuru.AtesEdildi, 3, olaylar);
            Dogrula(sim.AgirOkHasari >= sim.IgneHasari * 17 / 10, "Agir ok belirgin agir vurmali");
            Dogrula(Eksilen(on) == 2 * sim.IgneHasari + sim.AgirOkHasari && Eksilen(orta) == sim.AgirOkHasari && Eksilen(arka) == sim.AgirOkHasari, "Agir ok hattaki uc bocegi delmeli");
            Dogrula(Eksilen(yan) == 0, "Hat disindaki vurulmamali");
            Dogrula(Say(olaylar, DalgaOlayTuru.AgirOkAtildi) == 1 && olaylar.Find(o => o.Tur == DalgaOlayTuru.AgirOkAtildi).Deger == 3, "Agir ok tek olay ve uc isabet");
            OlayaDek(sim, DalgaOlayTuru.AtesEdildi, 9, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.AgirOkAtildi) == 3, "Dokuz atista uc agir ok olmali");
        }

        private static void ZincirBuyusuAzalarakSicrarTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer, SilahTuru.TohumAsasi, true);
            var dizi = new List<DusmanVarligi>();
            for (int i = 0; i < 5; i++) dizi.Add(Duran(sim, i + 1, AcikYer + new SimVektor2(0f, 1.6f + 1.4f * i)));
            DusmanVarligi karanlik = Duran(sim, 9, AcikYer + new SimVektor2(-2.6f, 1f));
            var olaylar = new List<DalgaOlayi>();
            OlayaDek(sim, DalgaOlayTuru.ZincirBuyusu, 1, olaylar);
            int tam = sim.AsaHasari;
            Dogrula(Say(olaylar, DalgaOlayTuru.ZincirBuyusu) == 3 && Say(olaylar, DalgaOlayTuru.KureSekti) == 0, "Bir isabet uc ark acmali");
            Dogrula(Eksilen(dizi[0]) == tam && Eksilen(dizi[1]) == (int)Math.Round(tam * 0.7) && Eksilen(dizi[2]) == (int)Math.Round(tam * 0.49) && Eksilen(dizi[3]) == (int)Math.Round(tam * 0.343),
                $"Hasar her sicramada azalmali: {Eksilen(dizi[0])} {Eksilen(dizi[1])} {Eksilen(dizi[2])} {Eksilen(dizi[3])}");
            Dogrula(Eksilen(dizi[4]) == 0, "Uc sicramadan sonra zincir bitmeli");
            Dogrula(Eksilen(karanlik) == 0, "Zincir karanliga gecmemeli");
            List<DalgaOlayi> ark = olaylar.FindAll(o => o.Tur == DalgaOlayTuru.ZincirBuyusu);
            for (int i = 0; i < 3; i++)
                Dogrula(ark[i].Deger == i + 1 && ark[i].HedefId == dizi[i + 1].Id && SimVektor2.Mesafe(ark[i].Baslangic, dizi[i].Konum) < 0.05f, "Ark bir bocekten otekine gitmeli");
            Dogrula(sim.Kureler.Count == 0, "Zincirden sonra kure sonmeli");
        }

        private static void KiranSavurmaTamTurIterTesti()
        {
            SimVektor2 yer = new SimVektor2(0f, 24.4f);
            DalgaSavasSimulasyonu sim = CevreSahnesi(yer, SilahTuru.KokCekici, true);
            DusmanVarligi on = Duran(sim, 1, yer + new SimVektor2(0f, 1.5f)), arka = Duran(sim, 2, yer + new SimVektor2(0f, -1.6f)), yan = Duran(sim, 3, yer + new SimVektor2(-1.6f, -0.4f)),
                gomulu = Duran(sim, 4, yer + new SimVektor2(1.2f, -0.6f)), uzak = Duran(sim, 5, yer + new SimVektor2(0f, 6f));
            gomulu.Gomulu = true;
            gomulu.SersemKalan = 100f;
            var olaylar = new List<DalgaOlayi>();
            OlayaDek(sim, DalgaOlayTuru.CekicSavruldu, 2, olaylar);
            Dogrula(Eksilen(on) == 2 * sim.CekicHasari && Eksilen(arka) == 0 && Eksilen(yan) == 0, "Ilk iki savurus yalniz onu bicmeli");
            foreach (DusmanVarligi d in new[] { on, arka, yan }) { d.Hiz = 1f; d.SersemKalan = 100f; }
            OlayaDek(sim, DalgaOlayTuru.KiranSavurma, 1, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.CekicSavruldu) == 3, "Kiran savurma ucuncu vurustur");
            Dogrula(sim.KiranHasari > sim.CekicHasari && Eksilen(on) == 2 * sim.CekicHasari + sim.KiranHasari && Eksilen(arka) == sim.KiranHasari && Eksilen(yan) == sim.KiranHasari, "Tam tur arkadakini ve yandakini de bicmeli");
            Dogrula(gomulu.Can == gomulu.MaxCan && uzak.Can == uzak.MaxCan, "Gomulu ve uzak bocek vurulmamali");
            Dogrula(olaylar.Find(o => o.Tur == DalgaOlayTuru.KiranSavurma).Deger == 3, "Olay uc isabet tasimali");
            sim.SaldiriKapali = true;
            Bekle(sim, 0.4f, olaylar);
            Dogrula(SimVektor2.Mesafe(arka.Konum, sim.OyuncuKonum) > 2.6f && SimVektor2.Mesafe(on.Konum, sim.OyuncuKonum) > 2.6f, $"Kiran savurma belirgin itmeli: {SimVektor2.Mesafe(arka.Konum, sim.OyuncuKonum)}");
        }

        private static void GolgePatlamasiDorduncuVurustaTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer, SilahTuru.IsikEldiveni, true);
            DusmanVarligi hedef = Duran(sim, 1, AcikYer + new SimVektor2(0f, 1.3f)), yan = Duran(sim, 2, AcikYer + new SimVektor2(0.8f, 1.6f));
            var olaylar = new List<DalgaOlayi>();
            OlayaDek(sim, DalgaOlayTuru.YumrukAtildi, 3, olaylar);
            Dogrula(Eksilen(hedef) == 3 * sim.EldivenHasari && Eksilen(yan) == 0 && sim.HizPatlamaKalan <= 0f, "Ilk uc yumruk tek hedefe normal vurmali");
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.YumrukAtildi && o.Kritik) && sim.SiradakiVurusGuclu, "Dorduncu vurus patlamadir");
            OlayaDek(sim, DalgaOlayTuru.GolgePatlamasi, 1, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.YumrukAtildi) == 4, "Patlama dorduncu yumruktur");
            Dogrula(sim.GolgeHasari >= 3 * sim.EldivenHasari && Eksilen(hedef) == 3 * sim.EldivenHasari + sim.GolgeHasari && Eksilen(yan) == sim.KomboHasari, "Hedef yuksek kritik, yandaki itici darbe almali");
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && o.HedefId == 1 && o.Kritik && o.Deger == sim.GolgeHasari), "Patlama kritik gorunmeli");

            // 1,5 sn hız: aynı yönde alınan yol çarpan kadar artar, sonra normale döner.
            Yakin(sim.HizPatlamaKalan, 1.5f, 0.02f, "Hiz artisi 1,5 sn");
            sim.SaldiriKapali = true;
            sim.Dusmanlar.Clear();
            var yuru = Yuru(new SimVektor2(0f, 1f));
            for (int i = 0; i < 12; i++) sim.Adim(Adimlik, yuru);
            Yakin(sim.OyuncuHiz.Uzunluk, sim.Sabitler.OyuncuHiz * 1.25f, 0.01f, "Patlamadan sonra hizli olmali");
            for (int i = 0; i < 90; i++) sim.Adim(Adimlik, yuru);
            Yakin(sim.OyuncuHiz.Uzunluk, sim.Sabitler.OyuncuHiz, 0.01f, "Hiz artisi gecici olmali");
        }

        private static void GolgeKombosuAradaSifirlanirTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer, SilahTuru.IsikEldiveni, true);
            Duran(sim, 1, AcikYer + new SimVektor2(0f, 1.3f));
            var olaylar = new List<DalgaOlayi>();
            OlayaDek(sim, DalgaOlayTuru.YumrukAtildi, 3, olaylar);
            sim.SaldiriKapali = true;
            Bekle(sim, 1.4f, olaylar);
            Dogrula(sim.SiradakiYumruk == 4, "Kisa ara komboyu bozmamali");
            Bekle(sim, 0.2f, olaylar);
            Dogrula(sim.SiradakiYumruk == 1, "1,5 sn vurmayan komboyu yitirmeli");
        }

        // ---- Kuşatma akını ----

        private static void JeneratorYakindakiUyuyanlariKaldirirTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            SimVektor2 jen = h.Jeneratorler[0].Konum;
            DalgaSavasSimulasyonu sim = CevreSahnesi(jen + new SimVektor2(3.4f, -0.6f));
            var yakin = new List<DusmanVarligi>();
            foreach (SimVektor2 yer in new[] { new SimVektor2(4.4f, -7.6f), new SimVektor2(5f, -8f), new SimVektor2(-6.6f, -6.4f), new SimVektor2(-4.4f, 4.4f) }) yakin.Add(Dogur(sim, DusmanTuru.Bit, yer));
            yakin.Add(Dogur(sim, DusmanTuru.KaranlikGuve, new SimVektor2(5f, 0.6f)));
            DusmanVarligi uzak = Dogur(sim, DusmanTuru.Bit, jen + new SimVektor2(0f, -14f));
            foreach (DusmanVarligi d in sim.Dusmanlar) { d.Algi = DusmanAlgisi.Uyku; d.AlgiKalan = float.MaxValue; }
            var once = yakin.ConvertAll(d => SimVektor2.Mesafe(d.Konum, jen));
            Dogrula(!sim.JeneratorUyandi && sim.UyuyanSayisi == 6, "On kosul");

            var olaylar = new List<DalgaOlayi>();
            var yuru = Yuru(new SimVektor2(-1f, 0f));
            int adim = 0;
            while (!sim.JeneratorUyandi && adim++ < 120) sim.Adim(Adimlik, yuru, olaylar);
            Dogrula(sim.JeneratorUyandi, "Jenerator uyanmali");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.DusmanUyandi && o.Deger == (int)UyanmaNedeni.Jenerator).Count == 5, "Yakindaki bes uyuyan ayni adimda uyanmali");
            Dogrula(Say(olaylar, DalgaOlayTuru.KusatmaAkini) == 1 && olaylar.Find(o => o.Tur == DalgaOlayTuru.KusatmaAkini).Deger == 5, "Akin olayi uyanan sayisini tasimali");
            Dogrula(uzak.Algi == DusmanAlgisi.Uyku, "Uzaktaki suru uyumayi surdurmeli");
            foreach (DusmanVarligi d in yakin) Dogrula(d.Algi == DusmanAlgisi.Takip && d.AkinKalan > 0f, "Uyanan jeneratore akmali");

            Bekle(sim, 1.6f, olaylar);
            for (int i = 0; i < yakin.Count; i++)
                Dogrula(SimVektor2.Mesafe(yakin[i].Konum, jen) < Math.Max(4.6f, once[i] - 1.5f), $"{i}. bocek jeneratore yaklasmali: {once[i]} -> {SimVektor2.Mesafe(yakin[i].Konum, jen)}");
            Bekle(sim, 1.5f, olaylar);
            Dogrula(yakin.TrueForAll(d => d.AkinKalan <= 0f), "Akin kisa surmeli, sonra oyuncuya donulmeli");
        }

        // ---- Dikenli ----

        private static void DikenliUyarirFirlarVeAcikKalirTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer);
            DusmanVarligi d = Dogur(sim, DusmanTuru.Dikenli, AcikYer + new SimVektor2(0f, 5f));
            Dogrula(d.Gomulu, "Dikenli topragin altindan gelmeli");
            Vur(sim, d, 10, null);
            Dogrula(d.Can == d.MaxCan, "Gomulu Dikenli vurulamamali");
            var olaylar = new List<DalgaOlayi>();
            int can = sim.OyuncuCan;
            OlayaDek(sim, DalgaOlayTuru.DikenliKilitlendi, 1, olaylar);
            DalgaOlayi kilit = olaylar.Find(o => o.Tur == DalgaOlayTuru.DikenliKilitlendi);
            Dogrula(kilit.Deger == 750 && SimVektor2.Mesafe(kilit.Hedef, sim.OyuncuKonum) < 0.05f, "Oyuncunun yerini 750 ms uyarmali");
            Bekle(sim, 0.7f, olaylar);
            Dogrula(d.Gomulu && sim.OyuncuCan == can, "Uyari bitmeden vurmamali");
            OlayaDek(sim, DalgaOlayTuru.DikenliFirladi, 1, olaylar, 0.2f);
            Dogrula(!d.Gomulu && sim.OyuncuCan == can - sim.Sabitler.DikenliHasar, "Duran oyuncuyu bir kez vurmali");

            // Açık pencere: 1,5 sn yerinde durur, temasla vurmaz, vurulur.
            SimVektor2 yer = d.Konum;
            typeof(DalgaSavasSimulasyonu).GetProperty("HasarKorumaKalan").SetValue(sim, 0f);
            Bekle(sim, 1.4f, olaylar);
            Dogrula(!d.Gomulu && SimVektor2.Mesafe(d.Konum, yer) < 0.01f && sim.OyuncuCan == can - sim.Sabitler.DikenliHasar, "Yuzeyde savunmasiz durmali");
            Vur(sim, d, 10, olaylar);
            Dogrula(Eksilen(d) == 10, "Yuzeydeyken vurulmali");
            Bekle(sim, 0.2f, olaylar);
            Dogrula(d.Gomulu && Say(olaylar, DalgaOlayTuru.DikenliGomuldu) == 1, "Pencere bitince yeniden gomulmeli");
        }

        private static void DikenliYanaAdimlaBosaCikarTesti()
        {
            SimVektor2 yer = new SimVektor2(-1f, 24f);
            DalgaSavasSimulasyonu sim = CevreSahnesi(yer);
            Dogur(sim, DusmanTuru.Dikenli, yer + new SimVektor2(0f, 3f));
            var olaylar = new List<DalgaOlayi>();
            int can = sim.OyuncuCan;
            OlayaDek(sim, DalgaOlayTuru.DikenliKilitlendi, 1, olaylar);
            var yuru = Yuru(new SimVektor2(1f, 0f));
            for (int i = 0; i < 50 && Say(olaylar, DalgaOlayTuru.DikenliFirladi) == 0; i++) sim.Adim(Adimlik, yuru, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.DikenliFirladi) == 1 && sim.OyuncuCan == can, "Uyariyi goren yana adimla kurtulmali");
        }

        private static void DikenliYuzeydeUyurTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            h.Baslangic = new SimVektor2(11.2f, 5.4f);
            h.Suruler = new[] { new SuruTanimi { Konum = new SimVektor2(11.2f, 13.4f), Uyeler = new[] { (float)(int)DusmanTuru.Dikenli, 1f } } };
            h.Gezginler = Array.Empty<float[]>();
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true, FenerKisiti = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Bekle(sim, 0.2f);
            DusmanVarligi d = sim.Dusmanlar.Find(x => x.Tur == DusmanTuru.Dikenli);
            Dogrula(d != null && d.Algi == DusmanAlgisi.Uyku && !d.Gomulu, "Uyuyan Dikenli yuzeyde gorunmeli");
            var olaylar = new List<DalgaOlayi>();
            Vur(sim, d, 5, olaylar);
            Dogrula(d.Algi == DusmanAlgisi.Takip && Eksilen(d) == 5, "Uyurken vurulabilmeli ve uyanmali");
            Bekle(sim, 0.6f, olaylar);
            Dogrula(d.Gomulu, "Uyanan Dikenli topraga dalmali");

            // İzini yitiren yer altında dolanıp kalmaz: yüzeye çıkıp uyur.
            DalgaSavasSimulasyonu uzak = CevreSahnesi(AcikYer);
            DusmanVarligi u = Dogur(uzak, DusmanTuru.Dikenli, AcikYer + new SimVektor2(0f, 40f));
            u.Hiz = 0f;
            Bekle(uzak, uzak.Sabitler.IzKaybiSuresi + 0.5f);
            Dogrula(u.Algi == DusmanAlgisi.Uyku && !u.Gomulu, "Izini yitiren Dikenli uyumali");
        }

        // ---- Karanlık Güve ----

        private static void GuveEngelUstundenYandanGelirTesti()
        {
            // Hat, boğazın kayalığının üstünden geçer: yerdeki böcek dolanır, güve üstünden uçar.
            SimVektor2 bas = new SimVektor2(-3.6f, 6f);
            DalgaSavasSimulasyonu sim = CevreSahnesi(bas);
            DusmanVarligi d = Dogur(sim, DusmanTuru.KaranlikGuve, new SimVektor2(5.6f, 7f));
            var olaylar = new List<DalgaOlayi>();
            bool engelde = false;
            float yanSapma = 0f;
            SimVektor2 ilk = d.Konum, yon = (bas - ilk).Normalize();
            for (int i = 0; i < 60 * 6 && Say(olaylar, DalgaOlayTuru.GuveGerildi) == 0; i++)
            {
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                foreach (ArenaEngeli e in sim.Engeller) engelde |= e.Uzaklik(d.Konum) < 0.05f;
                SimVektor2 ara = d.Konum - ilk;
                yanSapma = Math.Max(yanSapma, Math.Abs(ara.X * yon.Y - ara.Y * yon.X));
            }
            Dogrula(Say(olaylar, DalgaOlayTuru.GuveGerildi) == 1, "Guve oyuncuya ulasip gerilmeli");
            Dogrula(engelde, "Guve kayaligin ustunden gecmeli");
            Dogrula(yanSapma > 0.8f, "Guve duz degil yan aciyla yaklasmali: " + yanSapma);
        }

        private static void GuveUyariliDalarTesti()
        {
            SimVektor2 yer = new SimVektor2(-1f, 24f);
            DalgaSavasSimulasyonu sim = CevreSahnesi(yer);
            DusmanVarligi d = Dogur(sim, DusmanTuru.KaranlikGuve, yer + new SimVektor2(0f, 6f)), es = Dogur(sim, DusmanTuru.KaranlikGuve, yer + new SimVektor2(1f, 6f));
            var olaylar = new List<DalgaOlayi>();
            int can = sim.OyuncuCan;
            OlayaDek(sim, DalgaOlayTuru.GuveGerildi, 1, olaylar);
            Dogrula(olaylar.Find(o => o.Tur == DalgaOlayTuru.GuveGerildi).Deger == 600 && sim.OyuncuCan == can, "Hat 600 ms gorunmeli");
            Bekle(sim, 0.55f, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.GuveDaldi) == 0 && sim.OyuncuCan == can, "Uyari bitmeden dalmamali");
            Dogrula(!(d.HucumHazirligi && es.HucumHazirligi), "Iki guve ayni anda gerilmemeli");
            Bekle(sim, 0.4f, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.GuveDaldi) == 1 && sim.OyuncuCan == can - sim.Sabitler.GuveHasar, "Duran oyuncuyu bir kez vurmali");

            DalgaSavasSimulasyonu kacan = CevreSahnesi(yer);
            Dogur(kacan, DusmanTuru.KaranlikGuve, yer + new SimVektor2(0f, 6f));
            olaylar.Clear();
            OlayaDek(kacan, DalgaOlayTuru.GuveGerildi, 1, olaylar);
            DalgaOlayi hat = olaylar.Find(o => o.Tur == DalgaOlayTuru.GuveGerildi);
            SimVektor2 boy = (hat.Hedef - hat.Baslangic).Normalize();
            var yan = Yuru(new SimVektor2(-boy.Y, boy.X));
            for (int i = 0; i < 66; i++) kacan.Adim(Adimlik, yan, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.GuveDaldi) >= 1 && kacan.OyuncuCan == can, "Hattan yana cikan vurulmamali");
        }

        private static void GuveYerTuzagindanEtkilenmezTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            AsitBirikintisi asit = h.Asitler[2];
            DalgaSavasSimulasyonu sim = CevreSahnesi(asit.Konum + new SimVektor2(-3f, 0f));
            DusmanVarligi guve = Dogur(sim, DusmanTuru.KaranlikGuve, asit.Konum), bit = Duran(sim, 50, asit.Konum);
            guve.SersemKalan = 100f;
            Bekle(sim, 1.2f);
            Dogrula(bit.Can < bit.MaxCan && guve.Can == guve.MaxCan && !guve.Asitte, "Asit yalniz yerdekini yakmali");

            DalgaSavasSimulasyonu mantar = CevreSahnesi(h.Mantarlar[0].A + new SimVektor2(0f, -2.4f));
            DusmanVarligi ucan = Dogur(mantar, DusmanTuru.KaranlikGuve, h.Mantarlar[0].A);
            ucan.SersemKalan = 100f;
            var olaylar = new List<DalgaOlayi>();
            Bekle(mantar, 0.3f, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.MantarFirlatti) == 0 && ucan.UcusKalan <= 0f, "Mantar ucani firlatmamali");
        }

        // ---- Yerleşim ----

        private static void AksiyonBocekleriOrtaVeUstBolgedeTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            bool Yeni(float t) => (int)t == (int)DusmanTuru.Dikenli || (int)t == (int)DusmanTuru.KaranlikGuve;
            int Adet(float[] ikili, DusmanTuru tur)
            {
                int n = 0;
                for (int i = 0; i + 1 < ikili.Length; i += 2) if ((int)ikili[i] == (int)tur) n += (int)ikili[i + 1];
                return n;
            }
            int dikenli = 0, guve = 0;
            foreach (SuruTanimi s in h.Suruler)
            {
                dikenli += Adet(s.Uyeler, DusmanTuru.Dikenli);
                guve += Adet(s.Uyeler, DusmanTuru.KaranlikGuve);
                for (int i = 0; i < s.Uyeler.Length; i += 2)
                    Dogrula(!Yeni(s.Uyeler[i]) || s.Konum.Y > 5f && SimVektor2.Mesafe(s.Konum, h.Jeneratorler[0].Konum) > SavasSabitleri.Varsayilan().SeferUyanma, "Yeni bocek 1. jeneratorden sonra uyumali: " + s.Konum);
            }
            Dogrula(dikenli >= 2 && guve >= 3, "Iki tur de uyuyan surulerde olmali");
            for (int i = 0; i < h.Gezginler[0].Length; i += 2) Dogrula(!Yeni(h.Gezginler[0][i]), "Ilk yolda yeni bocek gezmemeli");
            // İkinci yol iki evredir: orta geçişte Güve, üst avluda Dikenli gezer.
            Dogrula(Adet(h.Gezginler[2], DusmanTuru.Dikenli) > 0 && Adet(h.Gezginler[1], DusmanTuru.KaranlikGuve) > 0, "Ikinci yolda ikisi de gezmeli");
            float[] plan1 = PlanIkilileri(h.Jeneratorler[0].KusatmaPlani), plan2 = PlanIkilileri(h.Jeneratorler[1].KusatmaPlani);
            for (int i = 0; i < plan1.Length; i += 2) Dogrula(!Yeni(plan1[i]), "Ilk kusatmada yeni bocek olmamali");
            Dogrula(Adet(plan2, DusmanTuru.Dikenli) > 0 && Adet(plan2, DusmanTuru.KaranlikGuve) > 0, "Ikinci kusatma ikisini de getirmeli");
        }

        private static void AksiyonsuzHaritaDegismezTesti()
        {
            foreach (SektorHaritasi h in new[] { SektorHaritasi.FideTezgahi(), SektorHaritasi.OrmanGecidi() })
            {
                foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni })
                {
                    var olaylar = new List<DalgaOlayi>();
                    var sim = new DalgaSavasSimulasyonu { Harita = h, FenerKisiti = true };
                    sim.Baslat(silah, olaylar);
                    for (int i = 0; i < 60 * 25; i++)
                    {
                        if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                        sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                    }
                    Dogrula(!sim.SinifPasifi && !sim.SiradakiVurusGuclu && sim.KomboBoyu == 3, h.Ad + " sinif pasifi tanimamali");
                    Dogrula(!olaylar.Exists(o => o.Tur >= DalgaOlayTuru.AgirOkAtildi), h.Ad + " aksiyon olayi yayinlamamali: " + silah);
                }
            }
        }
    }
}

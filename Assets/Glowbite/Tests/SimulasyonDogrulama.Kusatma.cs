using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Fide Tezgâhı 4-10: jeneratör kuşatması, bakır hat, Tokmak çift halkası ve kayıt noktası.
    public static partial class SimulasyonDogrulama
    {
        private static void KusatmaTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("KusatmaVerisiUyumTesti", () => KusatmaVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("KusatmaEsikleBaslarUzaklasincaKorunurTesti", KusatmaEsikleBaslarUzaklasincaKorunurTesti, ref gecen);
            Calistir("KusatmaYuvalardanKesintisizAkarTesti", KusatmaYuvalardanKesintisizAkarTesti, ref gecen);
            Calistir("BakirHatBitTemizlerKabukZirhiKirarTesti", BakirHatBitTemizlerKabukZirhiKirarTesti, ref gecen);
            Calistir("KusatmaTekKartVerirVeTokmakBaslarTesti", KusatmaTekKartVerirVeTokmakBaslarTesti, ref gecen);
            Calistir("TokmakIcSonraDisHalkaZamanlamaTesti", TokmakIcSonraDisHalkaZamanlamaTesti, ref gecen);
            Calistir("TokmakDisHalkaYalnizDisaridakineVururTesti", TokmakDisHalkaYalnizDisaridakineVururTesti, ref gecen);
            Calistir("TokmakSonrasiKartCanVeKayitTesti", TokmakSonrasiKartCanVeKayitTesti, ref gecen);
            Calistir("KayitOncesiYenilgiBastanBaslatirTesti", KayitOncesiYenilgiBastanBaslatirTesti, ref gecen);
            Calistir("KayitTekrarOdulVermezTesti", KayitTekrarOdulVermezTesti, ref gecen);
        }

        // ---- Yardımcılar ----

        private static void Etkisizlestir(DalgaSavasSimulasyonu sim)
        {
            foreach (DusmanVarligi d in sim.Dusmanlar) { d.TemasHasari = 0; d.SaldiriSoguma = 100f; }
        }

        /// <summary>Dalga bitmesin diye diğerleri ölmez; uzak köşede etkisiz bekler.</summary>
        private static void Uzaklastir(DalgaSavasSimulasyonu sim, DusmanVarligi haric)
        {
            Etkisizlestir(sim);
            foreach (DusmanVarligi d in sim.Dusmanlar) if (d != haric) d.Konum = new SimVektor2(12f, -15f);
        }

        private static void HepsiniKaldir(DalgaSavasSimulasyonu sim)
        {
            foreach (DusmanVarligi d in sim.Dusmanlar) d.Hayatta = false;
        }

        private static HareketNiyeti Git(DalgaSavasSimulasyonu sim, SimVektor2 hedef)
        {
            SimVektor2 fark = hedef - sim.OyuncuKonum;
            return fark.Uzunluk > 0.15f ? Yuru(fark.Normalize()) : HareketNiyeti.Bos;
        }

        /// <summary>Düşmanları kaldırarak istenen dalganın başına gelir; 4. dalgada jeneratöre yürür.</summary>
        private static DalgaSavasSimulasyonu SektorDalgasi(int hedef, List<DalgaOlayi> olaylar = null, DalgaSavasSimulasyonu sim = null)
        {
            if (sim == null)
            {
                sim = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.FideTezgahi() };
                sim.Baslat(SilahTuru.KokCekici, olaylar);
            }
            for (int i = 0; i < 60 * 400 && sim.DalgaNo < hedef; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, sim.JeneratorHazir ? Git(sim, sim.JeneratorKonum) : HareketNiyeti.Bos, olaylar);
            }
            Dogrula(sim.DalgaNo == hedef, $"{hedef}. dalgaya ulasilmali: {sim.DalgaNo}");
            return sim;
        }

        private static void KusatmayiBaslat(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < 600 && !sim.JeneratorUyandi; i++)
            {
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, Git(sim, sim.JeneratorKonum), olaylar);
            }
            Dogrula(sim.KusatmaSuruyor, "Bakir esik gecilince kusatma baslamali");
        }

        private static DusmanVarligi Ekle(DalgaSavasSimulasyonu sim, int id, DusmanTuru tur, SimVektor2 konum, int can)
        {
            var d = new DusmanVarligi { Id = id, Tur = tur, Konum = konum, BakinisYon = SimVektor2.Ileri, Can = can, MaxCan = can, Yaricap = 0.4f, Hayatta = true, SaldiriSoguma = 100f };
            sim.Dusmanlar.Add(d);
            return d;
        }

        private static void YenilgiyeBirak(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar = null)
        {
            for (int i = 0; i < 60 * 300 && sim.Durum != SavasDurumu.Yenilgi; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                DusmanVarligi d = sim.Dusmanlar.Find(x => x.Hayatta && x.Tur != DusmanTuru.Tokmak);
                if (d != null) { d.Konum = sim.OyuncuKonum; d.MaxCan = d.Can = 100000; d.TemasHasari = 40; }
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            }
            Dogrula(sim.Durum == SavasDurumu.Yenilgi, "Yenilgiye ulasilmali");
        }

        // ---- Testler ----

        private static void KusatmaVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "siege.seconds", s.KusatmaSuresi }, { "siege.scoutBit", s.KusatmaOncuBit }, { "siege.refillInterval", s.KusatmaTakviyeAraligi },
                { "siege.refillBit", s.KusatmaTakviyeBit }, { "siege.arrowDelay", s.YonOkuGecikme }, { "siege.lineWarn", s.HatUyari },
                { "siege.lineHalfWidth", s.HatYariGenislik }, { "siege.lineStun", s.HatSersem }, { "siege.armorBreak", s.HatZirhKirma },
                { "boss.ringInner", s.HalkaIcYaricap }, { "boss.ringOuter", s.HalkaDisYaricap }, { "boss.ringGap", s.HalkaAraligi },
                { "boss.ringSpread", s.HalkaYayilma }, { "boss.ringDamage", s.HalkaHasar }, { "boss.ringRecover", s.HalkaToparlanma }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", kv.Key), 0.001f, kv.Key);
            }
            Dogrula(s.HalkaAraligi >= DalgaSavasSimulasyonu.MinUyariSuresi && s.BossDarbeUyari >= DalgaSavasSimulasyonu.MinUyariSuresi, "Iki halka da en az 0,85 sn uyarmali");

            string harita = VeriOku(kurallarJsonYolu, "fide_tezgahi.json");
            SektorHaritasi h = SektorHaritasi.FideTezgahi();
            string[] hatlar = { "copperEast", "copperNorth", "copperSouth" };
            Dogrula(h.BakirHatlar.Length == hatlar.Length, "Bakir hat sayisi");
            for (int i = 0; i < hatlar.Length; i++)
            {
                DiziEsit(SayiDizisi(harita, hatlar[i]), Duz(h.BakirHatlar[i]), hatlar[i]);
                Dogrula(h.BakirHatlar[i][0].Equals(h.Jenerator), hatlar[i] + " jeneratorden cikmali");
                for (int k = 1; k < h.BakirHatlar[i].Length; k++)
                {
                    SimVektor2 a = h.BakirHatlar[i][k - 1], b = h.BakirHatlar[i][k];
                    for (float t = 0f; t <= 1f; t += 0.02f) Dogrula(Aciklik(h, a + (b - a) * t) > s.HatYariGenislik * 0.5f, $"{hatlar[i]} saksiya girmemeli: {a + (b - a) * t}");
                }
            }
            Yakin(JsonSayiOku(harita, "\"siegeWave\"\\s*:\\s*([0-9]+)", "siegeWave"), h.KusatmaDalgasi, 0f, "siegeWave");
            Yakin(JsonSayiOku(harita, "\"extraWaves\"\\s*:\\s*([0-9]+)", "extraWaves"), h.EkDalga, 0f, "extraWaves");

            // 6-10: yalnız Makaracı kodda yok; adedi Tokmak'a sayılır.
            string dalgalar = VeriOku(kurallarJsonYolu, "sera_dalgalari.json");
            var karsilik = new Dictionary<DusmanTuru, string[]>
            {
                { DusmanTuru.Bit, new[] { "Bit" } }, { DusmanTuru.Kosucu, new[] { "Koşucu" } },
                { DusmanTuru.Kabuk, new[] { "Kabuk" } }, { DusmanTuru.Tokmak, new[] { "Tokmak", "Makaracı" } },
                { DusmanTuru.Tukuren, new[] { "Tüküren" } }, { DusmanTuru.Kazici, new[] { "Kazıcı" } }, { DusmanTuru.Anac, new[] { "Anaç" } }
            };
            for (int d = 6; d <= 10; d++)
            {
                Match m = Regex.Match(dalgalar, "\"wave\"\\s*:\\s*" + d + "\\b.*?\"counts\"\\s*:\\s*\\{([^}]*)\\}", RegexOptions.Singleline);
                Dogrula(m.Success, "sera_dalgalari dalga " + d);
                foreach (KeyValuePair<DusmanTuru, string[]> kv in karsilik)
                {
                    int adet = 0;
                    foreach (string ad in kv.Value)
                    {
                        Match a = Regex.Match(m.Groups[1].Value, "\"" + ad + "\"\\s*:\\s*([0-9]+)");
                        if (a.Success) adet += int.Parse(a.Groups[1].Value, CultureInfo.InvariantCulture);
                    }
                    Dogrula(DalgaSavasSimulasyonu.DalgaAdedi(d, kv.Key) == adet, $"Dalga {d} {kv.Key}: veri {adet}");
                }
            }
        }

        private static void KusatmaEsikleBaslarUzaklasincaKorunurTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            // Erken gelen oyuncu: 1. dalgada eşikte durmak kuşatma başlatmaz.
            var erken = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.FideTezgahi() };
            erken.Baslat(SilahTuru.KokCekici);
            for (int i = 0; i < 180; i++) { Etkisizlestir(erken); erken.Adim(Adimlik, Git(erken, erken.JeneratorKonum)); }
            Dogrula(!erken.JeneratorUyandi && !erken.JeneratorHazir && erken.JeneratorSarj == 0f, "Jenerator 4. dalgadan once uyumali");

            DalgaSavasSimulasyonu sim = SektorDalgasi(4);
            Dogrula(sim.JeneratorHazir && !sim.YonOkuGerekli, "4. dalgada jenerator hazir, ok henuz yok");
            for (int i = 0; i < 60 * 40; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                if (i == 60 * 3) Dogrula(!sim.YonOkuGerekli, "Ok gecikmeden cikmamali");
                if (i == 60 * 5) Dogrula(sim.YonOkuGerekli, "Gec kalana ok gosterilmeli");
            }
            Dogrula(sim.DalgaNo == 4 && !sim.JeneratorUyandi, "Jenerator acilmadan dalga gecmemeli");

            KusatmayiBaslat(sim, olaylar);
            Dogrula(!sim.YonOkuGerekli, "Kusatma baslayinca ok kapanmali");
            // Uzak doğuya kaç: sayaç her adımda tam dt ilerler.
            float gecen = sim.JeneratorSarj, onceki = gecen;
            float enUzak = 0f;
            for (int i = 0; i < 60 * 30 && sim.KusatmaSuruyor; i++)
            {
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, Git(sim, new SimVektor2(7f, -0.5f)), olaylar);
                gecen += Adimlik;
                enUzak = Math.Max(enUzak, SimVektor2.Mesafe(sim.OyuncuKonum, sim.JeneratorKonum));
                if (!sim.KusatmaSuruyor) break;
                Yakin(sim.JeneratorSarj - onceki, Adimlik, 0.0005f, "Uzaktayken sarj durmamali ve silinmemeli");
                onceki = sim.JeneratorSarj;
                Dogrula(sim.DalgaNo == 4, "Alan bosalsa da kusatma suresinden once dalga bitmemeli");
            }
            Dogrula(enUzak > 12f, "Oyuncu gercekten uzaklasmali: " + enUzak);
            Dogrula(sim.JeneratorTamamlandi, "Uzaktayken de jenerator tamamlanmali");
            Yakin(gecen, 25f, 0.05f, "Kusatma 25 sn surmeli");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.JeneratorTamamlandi).Count == 1, "Tamamlanma tek kez");
        }

        private static void KusatmaYuvalardanKesintisizAkarTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SektorDalgasi(4);
            KusatmayiBaslat(sim, null);
            int yuva = 0, giris = 0, parlama = 0;
            float bos = 0f, enUzunBos = 0f, parlamaKalan = 0f;
            while (sim.KusatmaSuruyor)
            {
                olaylar.Clear();
                bool sonlarda = sim.KusatmaKalan < 3f;
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                bos += Adimlik;
                foreach (DalgaOlayi o in olaylar)
                {
                    if (o.Tur == DalgaOlayTuru.BakirHatParladi) { parlama++; parlamaKalan = sim.KusatmaKalan; }
                    if (o.Tur != DalgaOlayTuru.DusmanDogdu) continue;
                    if (o.Deger == 1) yuva++; else giris++;
                    if (!sonlarda) enUzunBos = Math.Max(enUzunBos, bos);
                    bos = 0f;
                }
            }
            Dogrula(yuva >= 20 && yuva > giris * 4, $"Kusatma yuvalardan akmali: yuva {yuva}, giris {giris}");
            Dogrula(enUzunBos < 4.5f, "Kusatmada uzun bekleme olmamali: " + enUzunBos);
            Dogrula(parlama == 1, "Bakir hat uyarisi tek kez baslamali");
            Yakin(parlamaKalan, 5f, 0.03f, "Hat son 5 sn parlamali");
        }

        private static void BakirHatBitTemizlerKabukZirhiKirarTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SektorDalgasi(4);
            KusatmayiBaslat(sim, null);
            while (sim.KusatmaKalan > 0.05f) { HepsiniKaldir(sim); sim.Adim(Adimlik, HareketNiyeti.Bos); }
            Dogrula(sim.KusatmaSuruyor && sim.BakirHatParliyor, "Hat bosalmadan hemen once parlamali");
            HepsiniKaldir(sim);

            // Doğu hattının ortası: oyuncunun ve kasaların uzağı.
            var hat = new SimVektor2(-0.1f, -1.1f);
            var disari = new SimVektor2(0f, 2.4f);
            DusmanVarligi bitHatta = Ekle(sim, 9001, DusmanTuru.Bit, hat, 12);
            DusmanVarligi bitDisari = Ekle(sim, 9002, DusmanTuru.Bit, disari, 12);
            DusmanVarligi kabukHatta = Ekle(sim, 9003, DusmanTuru.Kabuk, new SimVektor2(2f, -0.8f), 500);
            DusmanVarligi kabukDisari = Ekle(sim, 9004, DusmanTuru.Kabuk, new SimVektor2(2f, 2.6f), 500);
            DusmanVarligi boss = Ekle(sim, 9005, DusmanTuru.Tokmak, new SimVektor2(4.4f, -0.4f), 420);
            for (int i = 0; i < 20 && sim.KusatmaSuruyor; i++) sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);

            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.BakirHatBosaldi).Count == 1, "Hat bir kez bosalmali");
            Dogrula(!bitHatta.Hayatta && bitDisari.Hayatta, "Yalniz hattaki Bit temizlenmeli");
            Dogrula(kabukHatta.Hayatta && kabukHatta.Can == 500 && kabukHatta.SersemKalan > 0.9f, "Kabuk hasar almadan sendelemeli");
            Yakin(kabukHatta.ZirhKirikKalan, 3f, 0.05f, "Kabuk zirhi 3 sn kirilmali");
            Dogrula(kabukDisari.ZirhKirikKalan <= 0f && kabukDisari.SersemKalan <= 0f, "Hat disindaki Kabuk etkilenmemeli");
            Dogrula(boss.Can == 420 && boss.SersemKalan <= 0f, "Hat bossa bedava hasar vermemeli");

            // Kırık zırh önden tam hasar alır; 3 sn sonra zırh döner.
            sim.KartSec(sim.SunulanKartlar[0].Id);
            foreach (bool kirik in new[] { true, false })
            {
                if (!kirik) for (int i = 0; i < 60 * 3; i++) { Uzaklastir(sim, kabukHatta); kabukHatta.Konum = new SimVektor2(9f, 9f); sim.Adim(Adimlik, HareketNiyeti.Bos); }
                Dogrula(kabukHatta.ZirhKirikKalan > 0f == kirik, "Zirh yalniz 3 sn kirik kalmali");
                kabukHatta.Hiz = 0f;
                DalgaOlayi vurus = default;
                for (int i = 0; i < 80 && vurus.Deger == 0; i++)
                {
                    Uzaklastir(sim, kabukHatta);
                    kabukHatta.Konum = sim.OyuncuKonum + new SimVektor2(1.5f, 0f);
                    kabukHatta.BakinisYon = new SimVektor2(-1f, 0f);
                    olaylar.Clear();
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                    vurus = olaylar.Find(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && o.HedefId == kabukHatta.Id && o.Kritik);
                }
                int beklenen = kirik ? 26 : (int)Math.Round(26 * 0.65f);
                Dogrula(vurus.Deger == beklenen, $"Zirh {(kirik ? "kirikken" : "saglamken")} onden {beklenen} beklenir: {vurus.Deger}");
            }
        }

        private static void KusatmaTekKartVerirVeTokmakBaslarTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SektorDalgasi(4);
            KusatmayiBaslat(sim, null);
            int seviye = sim.Seviye, xpId = 90000;
            int kartlar = 0;
            while (sim.KusatmaSuruyor)
            {
                HepsiniKaldir(sim);
                // Eşiği kat kat aşan XP bile kuşatmada pencere açmaz.
                sim.Kristaller.Add(new XpKristali { Id = xpId++, Konum = sim.OyuncuKonum, Deger = 1 });
                if (sim.KusatmaKalan < 0.05f && sim.Dusmanlar.Find(d => d.Id == 9100) == null)
                    Ekle(sim, 9100, DusmanTuru.Kabuk, new SimVektor2(2f, -0.8f), 500);
                foreach (DusmanVarligi d in sim.Dusmanlar) if (d.Id == 9100) d.Hayatta = true;
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                if (sim.Durum == SavasDurumu.KartSecimi) kartlar++;
                Dogrula(kartlar == 0 || !sim.KusatmaSuruyor, "Kusatma surerken kart penceresi acilmamali");
            }
            Dogrula(kartlar == 1 && sim.Durum == SavasDurumu.KartSecimi, "Jenerator tek kart penceresi acmali: " + kartlar);
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.SeviyeAtlandi), "XP ikinci pencere istememeli");
            Dogrula(sim.Seviye == seviye + 1 && sim.Xp == 0, "Biriken seviye ayni kartta harcanmali");
            Dogrula(sim.DalgaNo == 4, "Kart secilmeden 5. dalga baslamamali");

            olaylar.Clear();
            sim.KartSec(sim.SunulanKartlar[0].Id);
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.DalgaNo == 5 && sim.Durum == SavasDurumu.DevamEdiyor, "Karttan sonra 5. dalga hemen baslamali");
            Dogrula(sim.BossDalgasiMi(5) && olaylar.Exists(o => o.Tur == DalgaOlayTuru.DalgaBasladi && o.Deger == 5), "5. dalga boss dalgasi");
            Dogrula(sim.Dusmanlar.Exists(d => d.Id == 9100 && d.Hayatta && d.ZirhKirikKalan > 2.5f), "Zirhi kirilan Kabuk sahada kalmali");
            for (int i = 0; i < 60 * 8 && !sim.Dusmanlar.Exists(d => d.Tur == DusmanTuru.Tokmak); i++)
            {
                Dogrula(sim.Durum == SavasDurumu.DevamEdiyor, "Ikinci kart penceresi acilmamali");
                Etkisizlestir(sim);
                sim.Adim(Adimlik, HareketNiyeti.Bos);
            }
            Dogrula(sim.Dusmanlar.FindAll(d => d.Tur == DusmanTuru.Tokmak).Count == 1, "5. dalgada tek Tokmak girmeli");
        }

        private static DalgaSavasSimulasyonu HalkaKur(float mesafe, out DusmanVarligi boss, List<DalgaOlayi> olaylar)
        {
            var sim = new DalgaSavasSimulasyonu();
            boss = TekDusman(sim, AcikHarita(), DusmanTuru.Tokmak, new SimVektor2(0f, mesafe));
            boss.SaldiriSoguma = 0f;
            Yalniz(sim, boss);
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(boss.HalkaAsamasi == HalkaAsamasi.Ic && !boss.HucumHazirligi, "Yakindaki oyuncuya ic halka hazirlanmali");
            return sim;
        }

        private static void TokmakIcSonraDisHalkaZamanlamaTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = HalkaKur(2.4f, out DusmanVarligi boss, olaylar);
            SimVektor2 merkez = boss.Konum;
            Dogrula(boss.HedefNokta.Equals(merkez), "Halkalar bosstan yayilmali");
            int can = sim.OyuncuCan;
            float t = Adimlik, ic = 0f, dis = 0f, bitis = 0f;
            // Doğru okuma: ilk vuruştan önce dışarı, sonra hemen içeri.
            for (int i = 0; i < 60 * 5 && bitis == 0f; i++)
            {
                olaylar.Clear();
                Yalniz(sim, boss);
                float m = SimVektor2.Mesafe(sim.OyuncuKonum, merkez);
                SimVektor2 yon = (sim.OyuncuKonum - merkez).Normalize();
                HareketNiyeti n = ic == 0f ? (m < 3.8f ? Yuru(yon) : HareketNiyeti.Bos) : (m > 2.4f ? Yuru(yon * -1f) : HareketNiyeti.Bos);
                sim.Adim(Adimlik, n, olaylar);
                t += Adimlik;
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.BossDarbeIndi)) ic = t;
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.BossDisHalka)) dis = t;
                if (dis > 0f && boss.HalkaAsamasi == HalkaAsamasi.Yok) bitis = t;
                Dogrula(boss.HalkaAsamasi == HalkaAsamasi.Yok || boss.Konum.Equals(merkez), "Boss halka boyunca yerinde kalmali");
            }
            Yakin(ic, 1.0f, 0.05f, "Ic vurus 1 sn sonra");
            Yakin(dis - ic, 1.2f, 0.05f, "Dis halka ic vurustan 1,2 sn sonra");
            Yakin(bitis - dis, 0.45f, 0.05f, "Dis halka 0,45 sn'de yayilmali");
            Dogrula(sim.OyuncuCan == can, "Once uzaklasip sonra yaklasan oyuncu hasar almamali: " + sim.OyuncuCan);
            Dogrula(boss.ToparlanmaKalan > 1.9f, "Iki halkadan sonra acik sirt olmali");
        }

        private static void TokmakDisHalkaYalnizDisaridakineVururTesti()
        {
            // İçeride kalan yalnız iç vuruşu yer.
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = HalkaKur(2.4f, out DusmanVarligi boss, olaylar);
            int can = sim.OyuncuCan;
            for (int i = 0; i < 180; i++) { Yalniz(sim, boss); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(sim.OyuncuCan == can - 14, "Iceride kalan tek vurus almali: " + sim.OyuncuCan);

            // Dışarı kaçıp orada bekleyen yalnız dış halkayı yer; vuruş cephe ona ulaşınca gelir.
            sim = HalkaKur(2.4f, out boss, olaylar);
            can = sim.OyuncuCan;
            SimVektor2 merkez = boss.Konum;
            for (int i = 0; i < 180; i++)
            {
                Yalniz(sim, boss);
                bool uzak = SimVektor2.Mesafe(sim.OyuncuKonum, merkez) > 6.5f;
                sim.Adim(Adimlik, uzak ? HareketNiyeti.Bos : Yuru((sim.OyuncuKonum - merkez).Normalize()), olaylar);
                if (sim.OyuncuCan == can) continue;
                Dogrula(boss.HalkaAsamasi == HalkaAsamasi.DisYayilma && boss.HalkaCephesi >= 6.4f, "Dis halka oyuncuya ulasinca vurmali: " + boss.HalkaCephesi);
                break;
            }
            Dogrula(sim.OyuncuCan == can - 14, "Disarida bekleyen dis halkayi yemeli: " + sim.OyuncuCan);
        }

        private static void TokmakSonrasiKartCanVeKayitTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SektorDalgasi(5);
            Dogrula(!sim.KayitVar, "Tokmak yenilmeden kayit olmamali");
            for (int i = 0; i < 60 * 10 && !(sim.Dusmanlar.Exists(d => d.Tur == DusmanTuru.Tokmak) && sim.Dusmanlar.Exists(d => d.Tur == DusmanTuru.Bit)); i++)
            {
                Etkisizlestir(sim);
                sim.Adim(Adimlik, HareketNiyeti.Bos);
            }
            // Oyuncuyu yarala, sonra yalnız boss düşsün.
            DusmanVarligi bit = sim.Dusmanlar.Find(d => d.Tur == DusmanTuru.Bit);
            bit.Can = bit.MaxCan = 100000; bit.TemasHasari = 30; bit.Konum = sim.OyuncuKonum;
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(sim.OyuncuCan < sim.OyuncuMaxCan, "Oyuncu yarali olmali");
            Etkisizlestir(sim);
            int olduren = sim.OldurulenSayisi;
            int kart = sim.DalSeviyesi("K") + sim.DalSeviyesi("N") + sim.DalSeviyesi("P") + sim.DalSeviyesi("M");
            sim.Dusmanlar.Find(d => d.Tur == DusmanTuru.Tokmak).Hayatta = false;
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.Durum == SavasDurumu.KartSecimi && olaylar.Exists(o => o.Tur == DalgaOlayTuru.BossYenildi), "Tokmak dusunce kart acilmali");
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.DusmanCekildi) && sim.DalgaKalanDusmanSayisi == 0, "Kalan bocekler cekilmeli");
            Dogrula(sim.OldurulenSayisi - olduren <= 1, "Cekilen bocek oldurulmus sayilmamali");
            Dogrula(!sim.KayitVar, "Kart secilmeden kayit alinmamali");

            sim.KartSec(sim.SunulanKartlar[0].Id);
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.DalgaNo == 6 && sim.KayitVar && sim.KayitDalgasi == 6, "Karttan sonra 6. dalga kaydi alinmali");
            Dogrula(sim.OyuncuCan == sim.OyuncuMaxCan, "Can tamamen yenilenmeli");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.KayitAlindi).Count == 1, "Kayit bir kez bildirilmeli");
            Dogrula(!sim.KayittanDevamEdilebilir && !sim.KayittanDevam(), "Suren kosu kayda donmemeli");

            int kartSonra = kart + 1, maxCan = sim.OyuncuMaxCan, seviye = sim.Seviye;
            YenilgiyeBirak(sim);
            Dogrula(sim.KayittanDevam() && sim.Durum == SavasDurumu.DevamEdiyor && sim.DalgaNo == 6, "Yenilgide 6. dalgadan devam edilmeli");
            int kartDevam = sim.DalSeviyesi("K") + sim.DalSeviyesi("N") + sim.DalSeviyesi("P") + sim.DalSeviyesi("M");
            Dogrula(kartDevam == kartSonra, $"Kayittaki kartlar korunmali: {kartDevam}/{kartSonra}");
            Dogrula(sim.OyuncuMaxCan == maxCan && sim.OyuncuCan == maxCan && sim.Seviye == seviye, "Tam can ve kayitli seviye");
            Dogrula(sim.JeneratorTamamlandi && !sim.JeneratorHazir, "Jenerator yanik kalmali");
            YenilgiyeBirak(sim);
            Dogrula(sim.KayittanDevam(), "Tekrar deneme ucretsiz ve sinirsiz olmali");

            sim.Baslat(SilahTuru.KokCekici);
            Dogrula(sim.DalgaNo == 1 && !sim.KayitVar, "Yeni kosu kaydi silip 1. dalgadan baslamali");
        }

        private static void KayitOncesiYenilgiBastanBaslatirTesti()
        {
            foreach (int dalga in new[] { 1, 3, 5 })
            {
                DalgaSavasSimulasyonu sim = SektorDalgasi(dalga);
                YenilgiyeBirak(sim);
                Dogrula(!sim.KayitVar && !sim.KayittanDevam() && sim.Durum == SavasDurumu.Yenilgi, dalga + ". dalgada kayittan devam olmamali");
            }
        }

        private static void KayitTekrarOdulVermezTesti()
        {
            var kayit = new KaliciKayit();
            DalgaSavasSimulasyonu sim = SektorDalgasi(6);
            // Sandık ve bir kasa kayıttan sonra harcanır.
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 60 * 20 && !sim.OdulAlindi; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                Etkisizlestir(sim);
                foreach (DusmanVarligi d in sim.Dusmanlar) { d.Konum = new SimVektor2(-12f, -15f); }
                sim.Adim(Adimlik, Git(sim, Math.Abs(sim.OyuncuKonum.Y - 0.4f) > 0.3f && sim.OyuncuKonum.X < 4f ? new SimVektor2(4.2f, 0.2f) : sim.OdulKonum), olaylar);
            }
            Dogrula(sim.OdulAlindi, "Sandik alinmali");
            PatlayanKasa kasa = sim.Kasalar[0];
            kasa.Durum = KasaDurumu.Fitil;
            for (int i = 0; i < 60 && kasa.Durum != KasaDurumu.Patladi; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                sim.Adim(Adimlik, HareketNiyeti.Bos);
            }
            SektorDalgasi(8, null, sim);
            YenilgiyeBirak(sim);
            KosuOdulu ilk = sim.Odul;
            Dogrula(ilk.Dalga == 7 * 8 && ilk.Jenerator == 20, "Ilk yenilgi 7 dalga ve jenerator odemeli");
            kayit.KosuIsle(sim);
            int kasaPatlak = sim.Kasalar.FindAll(k => k.Durum == KasaDurumu.Patladi).Count;
            Dogrula(kasaPatlak >= 1, "En az bir kasa patlamis olmali");

            // Aynı yere kadar gidip yeniden düşmek hiçbir şey ödemez.
            olaylar.Clear();
            Dogrula(sim.KayittanDevam(olaylar), "Kayittan devam");
            Dogrula(sim.OdulAlindi && sim.Kasalar.FindAll(k => k.Durum == KasaDurumu.Patladi).Count == kasaPatlak, "Sandik ve kasa geri gelmemeli");
            Dogrula(sim.Odul.Toplam == 0, "Suren denemede odul dokumu bos olmali");
            YenilgiyeBirak(sim, olaylar);
            Dogrula(sim.Odul.Dalga == 0 && sim.Odul.Jenerator == 0 && sim.Odul.Dusman == 0, "Odenmis dalga ve jenerator tekrar odenmemeli");
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.OdulAlindi || o.Tur == DalgaOlayTuru.JeneratorTamamlandi), "Odul olaylari tekrar etmemeli");
            kayit.KosuIsle(sim);
            Dogrula(kayit.Polen == ilk.Toplam, "Tekrar yenilgi Polen eklememeli");

            // Kayıttan kazanılan koşunun toplamı, tek seferde kazanılanla aynı kurala uyar.
            sim.KayittanDevam();
            for (int i = 0; i < 60 * 400 && sim.Durum != SavasDurumu.Zafer; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                bool boss = sim.Dusmanlar.Exists(d => d.Hayatta && d.Tur == DusmanTuru.Tokmak);
                Dogrula(!boss || sim.DalgaNo == 10, "Kayittan sonra boss yalniz 10. dalgada");
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, HareketNiyeti.Bos);
            }
            Dogrula(sim.Durum == SavasDurumu.Zafer && sim.DalgaNo == 10, "10. dalga boss'u dusunce zafer");
            Dogrula(sim.Odul.Dalga == 3 * 8 && sim.Odul.Jenerator == 0 && sim.Odul.Zafer == 100, "Zafer yalniz odenmemis dalgalari odemeli: " + sim.Odul.Dalga);
            kayit.KosuIsle(sim);
            Dogrula(kayit.ZaferSayisi == 1 && kayit.Polen == ilk.Toplam + sim.Odul.Toplam, "Zafer tek kez islenmeli");
            Dogrula(!sim.KayittanDevam(), "Zaferden sonra kayda donulmez");
        }
    }
}

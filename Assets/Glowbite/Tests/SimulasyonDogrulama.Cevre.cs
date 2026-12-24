using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Çevre silahları (asit, yaylı mantar, çöken köprü), sınıf–nesne birleşimi, lanetli sandık ve gizli köşe.
    public static partial class SimulasyonDogrulama
    {
        private static void CevreTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("CevreVerisiUyumTesti", () => CevreVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("CevreYerlesimiTesti", CevreYerlesimiTesti, ref gecen);
            Calistir("AsitOyuncuyuYakarTesti", AsitOyuncuyuYakarTesti, ref gecen);
            Calistir("AsitBocegiYakarTesti", AsitBocegiYakarTesti, ref gecen);
            Calistir("AsiteItmeBonusuTesti", AsiteItmeBonusuTesti, ref gecen);
            Calistir("YayliMantarOyuncuyuFirlatirTesti", YayliMantarOyuncuyuFirlatirTesti, ref gecen);
            Calistir("YayliMantarBocegiFirlatirTesti", YayliMantarBocegiFirlatirTesti, ref gecen);
            Calistir("KopruCokerVeYolKapanirTesti", KopruCokerVeYolKapanirTesti, ref gecen);
            Calistir("KopruSonrasiSuruDolanirTesti", KopruSonrasiSuruDolanirTesti, ref gecen);
            Calistir("KopruBocegiDusururTesti", KopruBocegiDusururTesti, ref gecen);
            Calistir("LanetliSandikTesti", LanetliSandikTesti, ref gecen);
            Calistir("GizliKoseFenerleAcilirTesti", GizliKoseFenerleAcilirTesti, ref gecen);
            Calistir("DovustenSonraKoseAcilirTesti", DovustenSonraKoseAcilirTesti, ref gecen);
            Calistir("MenzilliSilahNesneyiTetiklerTesti", MenzilliSilahNesneyiTetiklerTesti, ref gecen);
            Calistir("CevreKayitNoktasiTesti", CevreKayitNoktasiTesti, ref gecen);
            Calistir("CevresizHaritaDegismezTesti", CevresizHaritaDegismezTesti, ref gecen);
        }

        // ---- Yardımcılar ----

        /// <summary>Oyuncuyu istenen yerde başlatan, sürüleri ve gezginleri susturulmuş sefer.</summary>
        private static DalgaSavasSimulasyonu CevreSahnesi(SimVektor2 bas, SilahTuru silah = SilahTuru.IgneTufegi, bool saldiri = false)
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            h.Baslangic = bas;
            h.Suruler = Array.Empty<SuruTanimi>();
            h.Gezginler = Array.Empty<float[]>();
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = !saldiri, FenerKisiti = true };
            sim.Baslat(silah);
            HepsiniKaldir(sim);
            sim.Dusmanlar.Clear();
            return sim;
        }

        private static void Bekle(DalgaSavasSimulasyonu sim, float sure, List<DalgaOlayi> olaylar = null)
        {
            for (int i = 0; i < (int)Math.Round(sure / Adimlik); i++) sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
        }

        private static DusmanVarligi Duran(DalgaSavasSimulasyonu sim, int id, SimVektor2 konum, int can = 5000, DusmanTuru tur = DusmanTuru.Bit)
        {
            DusmanVarligi d = Ekle(sim, id, tur, konum, can);
            d.Hiz = 0f;
            d.TemasHasari = 0;
            d.SaldiriSoguma = 999f;
            d.YakinSoguma = 999f;
            return d;
        }

        /// <summary>Köprüyü güneyden kuzeye geçer ve çökene kadar bekler.</summary>
        private static void KopruyuGec(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar = null)
        {
            for (int i = 0; i < 60 * 10 && sim.OyuncuKonum.Y < 13.4f; i++) sim.Adim(Adimlik, Git(sim, new SimVektor2(-0.6f, 13.6f)), olaylar);
            Dogrula(sim.OyuncuKonum.Y >= 13.4f, "Saglam kopruden gecilebilmeli: " + sim.OyuncuKonum);
            Bekle(sim, sim.Sabitler.KopruGecikme + 0.1f, olaylar);
        }

        // ---- Veri ve yerleşim ----

        private static void CevreVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "acid.playerTick", s.AsitOyuncuHasari }, { "acid.bugTick", s.AsitBocekHasari }, { "acid.tickSeconds", s.AsitAraligi }, { "acid.playerGrace", s.AsitOyuncuPayi },
                { "acid.pushBonus", s.AsitItmeHasari }, { "acid.splash", s.AsitSicramaHasari }, { "acid.splashRadius", s.AsitSicramaYaricap }, { "acid.bonusCooldown", s.AsitBonusBekleme },
                { "springMushroom.reach", s.MantarYaricap }, { "springMushroom.cooldown", s.MantarBekleme }, { "springMushroom.speed", s.MantarHizi }, { "springMushroom.bugStun", s.MantarSersem },
                { "bridge.collapseDelay", s.KopruGecikme },
                { "cursedChest.holdSeconds", s.SandikSuresi }, { "cursedChest.reach", s.SandikErisim }, { "cursedChest.drain", s.SandikBosalma },
                { "cursedChest.polen", s.SandikPoleni }, { "cursedChest.lanternFactor", s.LanetFenerCarpani },
                { "hiddenNook.lightSeconds", s.KoseIsikSuresi }, { "hiddenNook.shotAfter", s.KoseAtisPayi }, { "hiddenNook.radius", s.KoseYaricap },
                { "hiddenNook.polen", s.KosePoleni }, { "hiddenNook.xp", s.KoseXp }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", p[1]), 0.0001f, kv.Key);
            }

            string harita = VeriOku(kurallarJsonYolu, "orman_seferi.json");
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            DiziEsit(SayiDizisi(harita, "acids"), Duz(Array.ConvertAll(h.Asitler, a => new[] { a.Konum.X, a.Konum.Y, a.Yaricap })), "acids");
            DiziEsit(SayiDizisi(harita, "mushrooms"), Duz(Array.ConvertAll(h.Mantarlar, m => new[] { m.A.X, m.A.Y, m.B.X, m.B.Y })), "mushrooms");
            DiziEsit(SayiDizisi(harita, "bridge"), new List<float> { h.Kopru.Merkez.X, h.Kopru.Merkez.Y, h.Kopru.YariGenislik, h.Kopru.YariDerinlik }, "bridge");
            DiziEsit(SayiDizisi(harita, "cursedChest"), Duz(h.Sandik), "cursedChest");
            DiziEsit(SayiDizisi(harita, "hiddenNook"), Duz(h.Kose, h.KoseOnu), "hiddenNook");
        }

        private static void CevreYerlesimiTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            Dogrula(h.Asitler.Length >= 2 && h.Asitler.Length <= 3 && h.Mantarlar.Length == 2 && h.KopruVar && h.SandikVar && h.KoseVar, "2-3 asit, 2 mantar, birer kopru, sandik ve kose olmali");

            // Kuru yol: asitlerin hepsi duvar sayılsa bile haritanın her yerine ulaşılır.
            SektorHaritasi kuru = SektorHaritasi.OrmanSeferi();
            var e = new List<ArenaEngeli>(kuru.Engeller);
            foreach (AsitBirikintisi a in h.Asitler) e.Add(ArenaEngeli.Daire(a.Konum, a.Yaricap));
            kuru.Engeller = e.ToArray();
            Func<SimVektor2, bool> kuruYol = Gezilebilir(kuru, 0.6f);
            Dogrula(kuruYol(JeneratorOnu(h, 0)) && kuruYol(JeneratorOnu(h, 1)) && kuruYol(h.Odul) && kuruYol(h.KoseOnu), "Aside basmadan butun hedeflere yurunebilmeli");
            foreach (SimVektor2 k in h.Kasalar) Dogrula(kuruYol(k), "Asit yan cebi kapatmamali: " + k);
            // Köprü çökse de asitsiz bir uzun yol kalır.
            e.Add(h.Kopru);
            kuru.Engeller = e.ToArray();
            Dogrula(Gezilebilir(kuru, 0.6f)(JeneratorOnu(h, 1)), "Kopru cokunce yan patika asitsiz gecilebilmeli");

            Func<SimVektor2, bool> yol = Gezilebilir(h, 0.5f);
            foreach (AsitBirikintisi a in h.Asitler)
            {
                Dogrula(yol(a.Konum), "Asit yurunen yerde olmali: " + a.Konum);
                foreach (JeneratorTanimi j in h.Jeneratorler) Dogrula(SimVektor2.Mesafe(j.Konum, a.Konum) - a.Yaricap > h.JeneratorErisim, "Asit savunma halkasina girmemeli");
                foreach (SimVektor2 c in h.Calilar) Dogrula(SimVektor2.Mesafe(c, a.Konum) > a.Yaricap + s.CaliYaricap, "Asit calinin icine girmemeli: " + c);
                foreach (SimVektor2 y in h.Yuvalar) Dogrula(SimVektor2.Mesafe(y, a.Konum) > a.Yaricap + 0.5f, "Yuva asidin icinde olmamali: " + y);
                foreach (SuruTanimi u in h.Suruler) Dogrula(SimVektor2.Mesafe(u.Konum, a.Konum) > a.Yaricap + 1f, "Suru asidin icinde uyumamali: " + u.Konum);
                Dogrula(SimVektor2.Mesafe(h.Baslangic, a.Konum) > 5f, "Sefer asidin dibinde baslamamali");
            }
            foreach ((SimVektor2 a, SimVektor2 b) in h.Mantarlar)
            {
                Dogrula(yol(a) && yol(b) && Aciklik(h, b) > 0.8f, $"Mantarin iki ucu da acik olmali: {a} {b}");
                Dogrula(SimVektor2.Mesafe(a, b) > 6f, "Mantar gercek bir kestirme olmali");
                foreach (AsitBirikintisi x in h.Asitler) Dogrula(SimVektor2.Mesafe(b, x.Konum) > x.Yaricap + 1f, "Mantar aside indirmemeli");
                foreach ((SimVektor2 c, SimVektor2 _) in h.Mantarlar) Dogrula(SimVektor2.Mesafe(b, c) > s.MantarYaricap + 1f, "Inis yeniden firlatmamali");
                foreach (SimVektor2 c in h.Calilar) Dogrula(SimVektor2.Mesafe(c, a) > s.CaliYaricap + s.MantarYaricap && SimVektor2.Mesafe(c, b) > s.CaliYaricap, "Mantar caliyla cakismamali: " + c);
                foreach (SimVektor2 y in h.Yuvalar) Dogrula(SimVektor2.Mesafe(y, a) > 1.5f && SimVektor2.Mesafe(y, b) > 1.5f, "Mantar yuvayla cakismamali: " + y);
                foreach (SimVektor2 k in h.Kasalar) Dogrula(SimVektor2.Mesafe(k, b) > 1.5f, "Inis ficinin ustune olmamali: " + k);
            }
            foreach (SimVektor2 c in h.Calilar) Dogrula(h.Kopru.Uzaklik(c) > s.CaliYaricap, "Cali koprunun ustunde olmamali: " + c);
            foreach (SimVektor2 y in h.Yuvalar) Dogrula(h.Kopru.Uzaklik(y) > 0.5f, "Yuva koprunun ustunde olmamali: " + y);
            foreach (SimVektor2 k in h.Kasalar) Dogrula(h.Kopru.Uzaklik(k) > 0.5f, "Fici koprunun ustunde olmamali: " + k);
            Dogrula(yol(h.KoseOnu) && Aciklik(h, h.Kose) < 0.3f, "Kose duvarda, onu yurunen yerde olmali");
            // Seyrek yerleşim: farklı türden iki nesne üst üste binmez.
            var yerler = new List<SimVektor2> { h.Sandik, h.Kose, h.Kopru.Merkez };
            foreach (AsitBirikintisi a in h.Asitler) yerler.Add(a.Konum);
            foreach ((SimVektor2 a, SimVektor2 _) in h.Mantarlar) yerler.Add(a);
            for (int i = 0; i < yerler.Count; i++)
                for (int j = 0; j < i; j++) Dogrula(SimVektor2.Mesafe(yerler[i], yerler[j]) > 6f, $"Nesneler seyrek olmali: {yerler[i]} {yerler[j]}");
        }

        // ---- Asit ----

        private static void AsitOyuncuyuYakarTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            AsitBirikintisi a = h.Asitler[0];
            DalgaSavasSimulasyonu sim = CevreSahnesi(a.Konum);
            SavasSabitleri s = sim.Sabitler;
            var olaylar = new List<DalgaOlayi>();
            int can = sim.OyuncuCan;
            Bekle(sim, 0.2f, olaylar);
            Dogrula(sim.AsitteMi && sim.OyuncuCan == can, "Kisa temas yakmamali");
            Bekle(sim, 1.8f, olaylar);
            // 2 saniyede 0,25 / 0,75 / 1,25 / 1,75 anlarında yanar: saniyede 8 can.
            Dogrula(can - sim.OyuncuCan == 4 * s.AsitOyuncuHasari, "Asit saniyede iki kez yakmali: " + (can - sim.OyuncuCan));
            Yakin(s.AsitOyuncuHasari / s.AsitAraligi, 8f, 0.001f, "Saniyelik yanma");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.AsitYakti && o.HedefId == 0).Count == 4 && sim.HasarKorumaKalan <= 0f, "Yanma olay uretmeli, hasar korumasi vermemeli");

            // Kenardan çıkınca yanma biter.
            can = sim.OyuncuCan;
            for (int i = 0; i < 60; i++) sim.Adim(Adimlik, Yuru(new SimVektor2(1f, 0f)));
            Dogrula(!sim.AsitteMi && SimVektor2.Mesafe(sim.OyuncuKonum, a.Konum) > a.Yaricap, "Oyuncu asitten yuruyerek cikabilmeli");
            int cikis = sim.OyuncuCan;
            Bekle(sim, 1f);
            Dogrula(can - cikis <= s.AsitOyuncuHasari && sim.OyuncuCan == cikis, "Disarida yanma surmemeli");

            // Asit öldürebilir ve yenilgi bir kez ilan edilir.
            DalgaSavasSimulasyonu son = CevreSahnesi(a.Konum);
            olaylar.Clear();
            Bekle(son, 20f, olaylar);
            Dogrula(son.Durum == SavasDurumu.Yenilgi && son.OyuncuCan == 0 && Say(olaylar, DalgaOlayTuru.YenilgiOldu) == 1, "Aside duran oyuncu yenilmeli");
        }

        private static void AsitBocegiYakarTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            AsitBirikintisi a = h.Asitler[0];
            DalgaSavasSimulasyonu sim = CevreSahnesi(a.Konum + new SimVektor2(3.2f, 0f));
            SavasSabitleri s = sim.Sabitler;
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi ic = Duran(sim, 9001, a.Konum), dis = Duran(sim, 9002, a.Konum + new SimVektor2(-0.4f, a.Yaricap + 0.5f));
            DusmanVarligi kabuk = Duran(sim, 9003, a.Konum + new SimVektor2(0.6f, 0f), 5000, DusmanTuru.Kabuk);
            DusmanVarligi tokmak = Duran(sim, 9004, a.Konum + new SimVektor2(-0.6f, 0f), 5000, DusmanTuru.Tokmak);
            tokmak.ToparlanmaKalan = 99f;
            Bekle(sim, 2f, olaylar);
            Dogrula(5000 - ic.Can == 4 * s.AsitBocekHasari, "Asitteki bocek saniyede iki kez yanmali: " + (5000 - ic.Can));
            Dogrula(kabuk.Can == ic.Can, "Asit zirhin altindan yakmali");
            Dogrula(dis.Can == 5000 && tokmak.Can == 5000, "Kiyidaki bocek ve Tokmak yanmamali");

            // Oyuncunun peşindeki sürü asitten geçerken can kaybeder; ölen böcek XP bırakır.
            DalgaSavasSimulasyonu cek = CevreSahnesi(a.Konum + new SimVektor2(0.5f, -3.2f));
            DusmanVarligi d = Yuruyen(cek, 9001, a.Konum + new SimVektor2(-0.2f, 2f), 12);
            d.XpDegeri = 1;
            d.TemasHasari = 0;
            for (int i = 0; i < 60 * 3 && d.Hayatta; i++) cek.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(!d.Hayatta && cek.Kristaller.Count == 1 && cek.OldurulenSayisi == 1, "Aside cekilen Bit olmeli ve odulunu vermeli");
        }

        private static void AsiteItmeBonusuTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            AsitBirikintisi a = h.Asitler[0];
            // Oyuncu doğuda, böcekler asidin doğu kıyısında: itme batıya, aside atar.
            foreach (SilahTuru silah in new[] { SilahTuru.KokCekici, SilahTuru.IsikEldiveni })
            {
                DalgaSavasSimulasyonu sim = CevreSahnesi(a.Konum + new SimVektor2(a.Yaricap + 1.6f, 0f), silah, silah == SilahTuru.IsikEldiveni);
                SavasSabitleri s = sim.Sabitler;
                var olaylar = new List<DalgaOlayi>();
                DusmanVarligi itilen = Yuruyen(sim, 9001, a.Konum + new SimVektor2(a.Yaricap + 0.35f, 0f));
                itilen.TemasHasari = 0;
                DusmanVarligi komsu = Duran(sim, 9002, a.Konum + new SimVektor2(-0.2f, -a.Yaricap - 0.55f));
                komsu.ToparlanmaKalan = 99f;
                if (silah == SilahTuru.KokCekici) Dogrula(sim.SkilKullan(), "Kok Sarsintisi hazir olmali");
                for (int i = 0; i < 60 * 3 && Say(olaylar, DalgaOlayTuru.AsitSicradi) == 0; i++)
                {
                    itilen.SaldiriSoguma = itilen.YakinSoguma = 5f;
                    itilen.ToparlanmaKalan = 5f;
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                }
                DalgaOlayi sicrama = olaylar.Find(o => o.Tur == DalgaOlayTuru.AsitSicradi);
                Dogrula(sicrama.HedefId == 9001 && sicrama.Deger >= 1, silah + " itisi asit sicramasi dogurmali");
                Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && o.HedefId == 9001 && o.Deger == s.AsitItmeHasari), "Itilen bocek ek hasar almali");
                if (sicrama.Deger > 1) Dogrula(5000 - komsu.Can >= s.AsitSicramaHasari, "Sicrama yandakini yakmali");
                Dogrula(sim.OyuncuCan == sim.OyuncuMaxCan, "Sicrama oyuncuyu yakmamali");
            }

            // Kendi yürüyen böcek ve tüfeğin hafif sekmesi bonus doğurmaz.
            DalgaSavasSimulasyonu yuruyen = CevreSahnesi(a.Konum + new SimVektor2(0.5f, -3.2f));
            var kayit = new List<DalgaOlayi>();
            DusmanVarligi d = Yuruyen(yuruyen, 9001, a.Konum + new SimVektor2(-0.2f, 2f));
            d.TemasHasari = 0;
            for (int i = 0; i < 120; i++) yuruyen.Adim(Adimlik, HareketNiyeti.Bos, kayit);
            Dogrula(Say(kayit, DalgaOlayTuru.AsitYakti) > 0 && Say(kayit, DalgaOlayTuru.AsitSicradi) == 0, "Yuruyerek giren bocek yalniz yanmali");
        }

        // ---- Yaylı mantar ----

        private static void YayliMantarOyuncuyuFirlatirTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            for (int n = 0; n < h.Mantarlar.Length; n++)
            {
                (SimVektor2 a, SimVektor2 b) = h.Mantarlar[n];
                DalgaSavasSimulasyonu sim = CevreSahnesi(a + new SimVektor2(-1.5f, -0.1f));
                var olaylar = new List<DalgaOlayi>();
                for (int i = 0; i < 120 && !sim.UcusSuruyor; i++) sim.Adim(Adimlik, Git(sim, a), olaylar);
                Dogrula(sim.UcusSuruyor && Say(olaylar, DalgaOlayTuru.MantarFirlatti) == 1, "Mantara basan butonsuz firlamali");
                Yakin(sim.Mantarlar[n].BeklemeKalan, sim.Sabitler.MantarBekleme, 0.05f, "Mantar beklemeye girmeli");

                // Havada joystick, çarpışma ve hasar yok; yay A → B doğrusunu izler.
                typeof(DalgaSavasSimulasyonu).GetMethod("OyuncuyaHasarVer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    .Invoke(sim, new object[] { 30, a, olaylar });
                float sure = 0f, onceki = 0f;
                while (sim.UcusSuruyor && sure < 3f)
                {
                    sim.Adim(Adimlik, Yuru(new SimVektor2(-1f, 0f)), olaylar);
                    sure += Adimlik;
                    float yol = SimVektor2.Mesafe(sim.OyuncuKonum, b);
                    Dogrula(onceki == 0f || yol < onceki, "Ucus B'ye yaklasmali");
                    onceki = yol;
                }
                Dogrula(sim.OyuncuKonum.Equals(b) && Say(olaylar, DalgaOlayTuru.MantarIndi) == 1, $"Oyuncu tam B'ye inmeli: {sim.OyuncuKonum} {b}");
                Yakin(sure, SimVektor2.Mesafe(a, b) / sim.Sabitler.MantarHizi, 0.1f, "Ucus suresi");
                Dogrula(sim.OyuncuCan == sim.OyuncuMaxCan, "Havadaki oyuncu vurulmamali");
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                Dogrula(sim.OyuncuKonum.Equals(b), "Inis noktasi bos olmali");
                Bekle(sim, 1f, olaylar);
                Dogrula(!sim.UcusSuruyor, "B noktasi geri firlatmamali");
            }

            // Bekleme bitmeden aynı mantar yeniden fırlatmaz.
            SimVektor2 ilk = h.Mantarlar[0].A;
            DalgaSavasSimulasyonu tek = CevreSahnesi(ilk);
            tek.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(tek.UcusSuruyor && !tek.Mantarlar[0].Hazir, "Ustunde duran da firlamali");
            Bekle(tek, 2.9f);
            Dogrula(!tek.Mantarlar[0].Hazir, "Mantar 3 sn beklemeli");
            Bekle(tek, 0.2f);
            Dogrula(tek.Mantarlar[0].Hazir, "Mantar 3 sn sonra hazir olmali");
        }

        private static void YayliMantarBocegiFirlatirTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            (SimVektor2 a, SimVektor2 b) = h.Mantarlar[0];
            DalgaSavasSimulasyonu sim = CevreSahnesi(a + new SimVektor2(-2.4f, -1.2f));
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi d = Duran(sim, 9001, a), ikinci = Duran(sim, 9002, a + new SimVektor2(0.3f, 0f)), tokmak = null;
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(d.UcusKalan > 0f && ikinci.UcusKalan <= 0f, "Mantar her seferinde tek bocek firlatmali");
            ikinci.Konum = a + new SimVektor2(2.2f, -1f);
            Bekle(sim, 1.2f, olaylar);
            Dogrula(SimVektor2.Mesafe(d.Konum, b) < 0.6f && Say(olaylar, DalgaOlayTuru.MantarIndi) == 1 && d.Hayatta, "Bocek B'ye inmeli: " + d.Konum);
            Dogrula(!sim.UcusSuruyor && Aciklik(h, d.Konum) > 0f, "Oyuncu yerinde kalmali, bocek acik zemine inmeli");

            DalgaSavasSimulasyonu boss = CevreSahnesi(a + new SimVektor2(-2.4f, -1.2f));
            tokmak = Duran(boss, 9003, a, 5000, DusmanTuru.Tokmak);
            tokmak.ToparlanmaKalan = 99f;
            Bekle(boss, 0.5f);
            Dogrula(tokmak.UcusKalan <= 0f && boss.Mantarlar[0].Hazir, "Mantar Tokmak'i kaldiramamali");
        }

        // ---- Çöken köprü ----

        private static void KopruCokerVeYolKapanirTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(new SimVektor2(-3.8f, 8.4f));
            SektorHaritasi h = sim.Harita;
            var olaylar = new List<DalgaOlayi>();
            int engel = sim.Engeller.Count;
            Bekle(sim, 2f, olaylar);
            Dogrula(sim.Kopru == KopruDurumu.Saglam && olaylar.FindAll(o => o.Tur >= DalgaOlayTuru.KopruCatirdadi).Count == 0, "Basilmayan kopru saglam kalmali");

            // Üstünde bekleyen düşmez: köprü önce çatırdar, oyuncu ayrılınca süre işler.
            for (int i = 0; i < 240 && SimVektor2.Mesafe(sim.OyuncuKonum, h.Kopru.Merkez) > 0.3f; i++) sim.Adim(Adimlik, Git(sim, h.Kopru.Merkez), olaylar);
            Dogrula(sim.Kopru == KopruDurumu.Catirdiyor && Say(olaylar, DalgaOlayTuru.KopruCatirdadi) == 1, "Basinca catirdamali");
            Bekle(sim, 2f, olaylar);
            Dogrula(sim.Kopru == KopruDurumu.Catirdiyor && sim.Engeller.Count == engel, "Oyuncu ustundeyken cokmemeli");

            float ayrildi = -1f, t = 0f;
            for (int i = 0; i < 60 * 4 && sim.Kopru != KopruDurumu.Coktu; i++)
            {
                sim.Adim(Adimlik, Git(sim, new SimVektor2(-0.6f, 13.6f)), olaylar);
                t += Adimlik;
                if (ayrildi < 0f && h.Kopru.Uzaklik(sim.OyuncuKonum) >= sim.Sabitler.OyuncuYaricap) ayrildi = t;
            }
            Dogrula(sim.Kopru == KopruDurumu.Coktu && Say(olaylar, DalgaOlayTuru.KopruCoktu) == 1, "Gecildikten sonra cokmeli");
            Yakin(t - ayrildi, 0.6f, 0.05f, "Cokme gecikmesi");
            Dogrula(sim.Engeller.Count == engel + 1 && h.Engeller.Length == engel, "Bosluk engel olmali, harita verisi degismemeli");

            // Boğaz geri dönüşe kapalıdır.
            for (int i = 0; i < 180; i++) sim.Adim(Adimlik, Yuru(new SimVektor2(-0.3f, -1f).Normalize()));
            Dogrula(sim.OyuncuKonum.Y > h.Kopru.Merkez.Y + h.Kopru.YariDerinlik, "Cokmus kopruden geri donulememeli: " + sim.OyuncuKonum);

            // Kapanan hücreler ve ızgara, engel baştan eklenmiş gibi davranır.
            var hepsi = new List<ArenaEngeli>(h.Engeller) { h.Kopru };
            AkisAlani bastan = new AkisAlani(), sonradan = new AkisAlani();
            bastan.Kur(h.YariGenislik, h.YariDerinlik, hepsi, h.AkisPenceresi);
            sonradan.Kur(h.YariGenislik, h.YariDerinlik, new List<ArenaEngeli>(h.Engeller), h.AkisPenceresi);
            foreach (SimVektor2 oyuncu in new[] { new SimVektor2(-3.6f, 8.6f), new SimVektor2(-0.6f, 13.6f), new SimVektor2(11f, 11f) })
            {
                bastan.Guncelle(oyuncu);
                sonradan.Guncelle(oyuncu);
                Dogrula(sonradan.Erisilir(new SimVektor2(-2.2f, 11f)) || oyuncu.X > 5f, "Saglam kopru yuruyus alanidir");
            }
            sonradan.Kapat(h.Kopru);
            for (float x = -17.5f; x < 18f; x += 0.7f)
                for (float y = 0.3f; y < 25f; y += 0.7f)
                {
                    var p = new SimVektor2(x, y);
                    sonradan.Guncelle(new SimVektor2(-0.6f, 13.6f));
                    bastan.Guncelle(new SimVektor2(-0.6f, 13.6f));
                    bool a = bastan.YonBul(p, out SimVektor2 u), b = sonradan.YonBul(p, out SimVektor2 v);
                    Dogrula(a == b && u.Equals(v), "Kapanan akis bastan kurulanla ayni olmali: " + p);
                }
            Dogrula(!sonradan.Erisilir(new SimVektor2(-3.6f, 8.6f)), "Guney yaka pencereden ulasilamaz olmali");
        }

        private static void KopruSonrasiSuruDolanirTesti()
        {
            // Sağlam köprüde takipçi doğrudan geçer; çökmüşte yan patikadan dolanır.
            for (int kip = 0; kip < 2; kip++)
            {
                DalgaSavasSimulasyonu sim = CevreSahnesi(kip == 0 ? new SimVektor2(-0.6f, 13.6f) : new SimVektor2(-3.8f, 8.4f));
                if (kip == 1) KopruyuGec(sim);
                Dogrula(sim.Kopru == (kip == 0 ? KopruDurumu.Saglam : KopruDurumu.Coktu), "Kopru durumu");
                DusmanVarligi d = Yuruyen(sim, 9001, new SimVektor2(-3.8f, 8.2f));
                d.Hiz = 4f;
                d.TemasHasari = 0;
                float enDogu = -99f, enGuney = 99f;
                int adim = 0;
                for (; adim < 60 * 40 && SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) > 2.4f; adim++)
                {
                    d.IzKaybi = 0f;
                    d.SaldiriSoguma = d.YakinSoguma = 5f;
                    sim.Adim(Adimlik, HareketNiyeti.Bos);
                    enDogu = Math.Max(enDogu, d.Konum.X);
                    enGuney = Math.Min(enGuney, d.Konum.Y);
                    Dogrula(Aciklik(sim.Harita, d.Konum) > -0.05f && (kip == 0 || sim.Harita.Kopru.Uzaklik(d.Konum) > 0.05f), "Dolanan bocek kayaya veya bosluga girmemeli: " + d.Konum);
                }
                Dogrula(SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) <= 2.4f, $"Bocek oyuncuya ulasmali (kip {kip}): {d.Konum}");
                if (kip == 0) Dogrula(enDogu < 4f && adim < 60 * 5, "Saglam kopru kisa yoldur: " + enDogu);
                else Dogrula(enDogu > 8f && enGuney < 0f && adim > 60 * 8, $"Cokmus kopruden sonra uzun yan yol izlenmeli: {enDogu} {enGuney} {adim}");
            }
        }

        private static void KopruBocegiDusururTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(new SimVektor2(-3.8f, 8.4f));
            for (int i = 0; i < 60 * 10 && sim.OyuncuKonum.Y < 13.4f; i++) sim.Adim(Adimlik, Git(sim, new SimVektor2(-0.6f, 13.6f)));
            var olaylar = new List<DalgaOlayi>();
            SimVektor2 orta = sim.Harita.Kopru.Merkez;
            DusmanVarligi ustte = Duran(sim, 9001, orta), kabuk = Duran(sim, 9002, orta + new SimVektor2(-0.8f, 0f), 5000, DusmanTuru.Kabuk), kiyida = Duran(sim, 9003, new SimVektor2(-4f, 8.4f));
            ustte.XpDegeri = 1;
            Bekle(sim, 0.7f, olaylar);
            Dogrula(sim.Kopru == KopruDurumu.Coktu && !ustte.Hayatta && !kabuk.Hayatta && kiyida.Hayatta, "Kopru yalniz ustundekileri dusurmeli");
            Dogrula(olaylar.Find(o => o.Tur == DalgaOlayTuru.KopruCoktu).Deger == 2 && sim.OyuncuCan == sim.OyuncuMaxCan, "Dusen iki bocek sayilmali, oyuncu zarar gormemeli");
            foreach (XpKristali k in sim.Kristaller) Dogrula(k.Toplandi || sim.Harita.Kopru.Uzaklik(k.Konum) > 0.2f, "Dusenin XP'si boslukta kalmamali: " + k.Konum);
        }

        // ---- Keşif ----

        private static void LanetliSandikTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            SimVektor2 onu = h.Sandik + new SimVektor2(1.2f, 0f);
            DalgaSavasSimulasyonu sim = CevreSahnesi(onu);
            SavasSabitleri s = sim.Sabitler;
            var olaylar = new List<DalgaOlayi>();
            float aci = sim.FenerAcisi;
            Bekle(sim, 1f, olaylar);
            Dogrula(!sim.SandikAcildi && sim.SandikDolum > 0.9f && !sim.Lanetli, "Sandik 1,2 sn beklemeden acilmamali");
            // Uzaklaşınca dolan süre boşalır: lanet kazara alınmaz.
            for (int i = 0; i < 50; i++) sim.Adim(Adimlik, Yuru(new SimVektor2(1f, 0f)), olaylar);
            Dogrula(sim.SandikDolum <= 0.2f && !sim.SandikAcildi, "Uzaklasinca sure bosalmali: " + sim.SandikDolum);
            for (int i = 0; i < 240 && !sim.SandikAcildi; i++) sim.Adim(Adimlik, Git(sim, onu), olaylar);
            Dogrula(sim.SandikAcildi && sim.Durum == SavasDurumu.KartSecimi && sim.SunulanKartlar.Count == 3, "Sandik ekstra kart secimi vermeli");
            DalgaOlayi acildi = olaylar.Find(o => o.Tur == DalgaOlayTuru.SandikAcildi);
            Dogrula(acildi.Deger == s.SandikPoleni && acildi.Kritik && sim.KesifPoleni == s.SandikPoleni && s.SandikPoleni > s.AltinPolen, "Sandik yuksek Polen vermeli");
            int asama = sim.DalgaNo;
            sim.KartSec(sim.SunulanKartlar[0].Id);
            Bekle(sim, 1f, olaylar);
            Dogrula(sim.DalgaNo == asama && sim.SeferYolda && Say(olaylar, DalgaOlayTuru.SandikAcildi) == 1, "Kart sefer asamasini atlatmamali, sandik bir kez acilmali");

            Dogrula(sim.Lanetli, "Sandik lanet eklemeli");
            Yakin(sim.FenerAcisi, aci * 0.75f, 0.01f, "Lanet fener konisini %25 daraltmali");
            Yakin(sim.KapanAcisi, s.FenerAci * 0.75f, 0.01f, "Lanet kapan konisini de daraltmali");
            SimVektor2 kenar = sim.OyuncuKonum + new SimVektor2((float)Math.Sin(32.0 * Math.PI / 180.0), (float)Math.Cos(32.0 * Math.PI / 180.0)) * 5f;
            typeof(DalgaSavasSimulasyonu).GetProperty("FenerYon").SetValue(sim, SimVektor2.Ileri);
            Dogrula(!sim.KonideMi(kenar), "Eski koninin kenari artik karanlik olmali");
            SeferJeneratoru(sim);
            Dogrula(sim.Lanetli && sim.FenerAcisi < aci, "Lanet sonraki asamada da surmeli");
            // Sürüleri susturulmuş sahnede yenilgi tek darbeyle gelir.
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            typeof(DalgaSavasSimulasyonu).GetMethod("OyuncuyaHasarVer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(sim, new object[] { 9999, sim.OyuncuKonum, olaylar });
            Dogrula(sim.Durum == SavasDurumu.Yenilgi, "Yenilgiye ulasilmali");
            Dogrula(sim.Odul.Kesif == s.SandikPoleni && sim.Odul.Toplam >= s.SandikPoleni, "Kesif Poleni kosu sonunda odenmeli");
        }

        private static void GizliKoseFenerleAcilirTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            DalgaSavasSimulasyonu sim = CevreSahnesi(h.KoseOnu + new SimVektor2(0f, -1.6f));
            SavasSabitleri s = sim.Sabitler;
            var olaylar = new List<DalgaOlayi>();
            var yon = typeof(DalgaSavasSimulasyonu).GetProperty("FenerYon");
            // Işık başka yöndeyken kapalı kalır.
            for (int i = 0; i < 120; i++) { yon.SetValue(sim, new SimVektor2(0f, -1f)); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(!sim.KoseAcildi && sim.KoseIsik <= 0f, "Isik degmeden acilmamali");
            float t = 0f;
            for (int i = 0; i < 120 && !sim.KoseAcildi; i++) { yon.SetValue(sim, SimVektor2.Ileri); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); t += Adimlik; }
            Yakin(t, 1f, 0.05f, "Kose 1 sn isikla acilmali");
            Dogrula(sim.KoseAcildi && Say(olaylar, DalgaOlayTuru.GizliKoseAcildi) == 1 && sim.KesifPoleni == s.KosePoleni, "Kose Polen vermeli");
            Bekle(sim, 1.5f, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.XpToplandı) == s.KoseXp && Say(olaylar, DalgaOlayTuru.GizliKoseAcildi) == 1, "Zula oyuncuya akmali ve bir kez cikmali");

            // Kısa parıltı birikmez: ışık çekilince söner.
            DalgaSavasSimulasyonu kisa = CevreSahnesi(h.KoseOnu + new SimVektor2(0f, -1.6f));
            for (int tur = 0; tur < 4; tur++)
                for (int i = 0; i < 60; i++) { yon.SetValue(kisa, i < 25 ? SimVektor2.Ileri : new SimVektor2(0f, -1f)); kisa.Adim(Adimlik, HareketNiyeti.Bos); }
            Dogrula(!kisa.KoseAcildi, "Hizla gecen isik koseyi acmamali");
        }

        private static void DovustenSonraKoseAcilirTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            var fener = typeof(DalgaSavasSimulasyonu).GetProperty("FenerYon");
            var bakis = typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuYon");
            var geri = new SimVektor2(0f, -1f);
            foreach (bool donuk in new[] { true, false })
            {
                DalgaSavasSimulasyonu sim = CevreSahnesi(h.KoseOnu + new SimVektor2(0f, -1.4f));
                DusmanVarligi d = Duran(sim, 900, sim.OyuncuKonum + new SimVektor2(0f, -2.5f));
                bakis.SetValue(sim, donuk ? SimVektor2.Ileri : geri);
                fener.SetValue(sim, geri);
                Bekle(sim, 2.5f);
                Dogrula(!sim.KoseAcildi && SimVektor2.Nokta(sim.FenerYon, geri) > 0.9f, "Uyanik dusman varken fener dusmanda kalmali");
                d.Can = 0;
                d.Hayatta = false;
                Bekle(sim, 3f);
                Dogrula(sim.KoseAcildi == donuk, donuk ? "Koseye donuk duran oyuncu dovusten sonra koseyi acabilmeli" : "Sirti donuk oyuncunun feneri koseye donmemeli");
            }
        }

        private static void MenzilliSilahNesneyiTetiklerTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            var yon = typeof(DalgaSavasSimulasyonu).GetProperty("FenerYon");
            SimVektor2 kasa = h.Kasalar[1];
            foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.TohumAsasi })
            {
                // Atış: parlamaya başlayan köşe 1 sn dolmadan vurulur.
                DalgaSavasSimulasyonu sim = CevreSahnesi(h.KoseOnu + new SimVektor2(0f, -1.6f), silah, true);
                float t = 0f;
                for (int i = 0; i < 120 && !sim.KoseAcildi; i++) { yon.SetValue(sim, SimVektor2.Ileri); sim.Adim(Adimlik, HareketNiyeti.Bos); t += Adimlik; }
                Dogrula(sim.KoseAcildi && t < 0.8f && t > sim.Sabitler.KoseAtisPayi - 0.05f, $"{silah} atisi koseyi acmali: {t}");

                // Atış: hedefin önündeki fıçı tutuşur.
                sim = CevreSahnesi(kasa + new SimVektor2(-2.4f, 0f), silah, true);
                Duran(sim, 9001, kasa + new SimVektor2(2.6f, 0f));
                for (int i = 0; i < 180 && sim.Kasalar[1].Durum == KasaDurumu.Hazir; i++) sim.Adim(Adimlik, HareketNiyeti.Bos);
                Dogrula(sim.Kasalar[1].Durum != KasaDurumu.Hazir, silah + " atisi hattaki ficiyi ateslemeli");

                // Skil konisi: fıçı ve köşe hemen tetiklenir.
                sim = CevreSahnesi(kasa + new SimVektor2(-3f, 0f), silah);
                yon.SetValue(sim, new SimVektor2(1f, 0f));
                Dogrula(sim.SkilKullan(), "Skil hazir olmali");
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                Dogrula(sim.Kasalar[1].Durum == KasaDurumu.Fitil && sim.Kasalar[0].Durum == KasaDurumu.Hazir, silah + " skili yalniz konideki ficiyi ateslemeli");
                sim = CevreSahnesi(h.KoseOnu + new SimVektor2(0f, -1.6f), silah);
                yon.SetValue(sim, SimVektor2.Ileri);
                sim.SkilKullan();
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                Dogrula(sim.KoseAcildi, silah + " skili koseyi hemen acmali");
            }
            // Yakın dövüş sınıfı köşeyi yalnız ışıkla açar.
            DalgaSavasSimulasyonu sopa = CevreSahnesi(h.KoseOnu + new SimVektor2(0f, -0.4f), SilahTuru.KokCekici, true);
            for (int i = 0; i < 48; i++) { yon.SetValue(sopa, SimVektor2.Ileri); sopa.Adim(Adimlik, HareketNiyeti.Bos); }
            Dogrula(!sopa.KoseAcildi, "Sopa koseyi atisla acmamali");
        }

        private static void CevreKayitNoktasiTesti()
        {
            DalgaSavasSimulasyonu sim = SeferSahnesi();
            SektorHaritasi h = sim.Harita;
            SeferJeneratoru(sim);
            // Kayıttan sonra: köprü çöker, sandık açılır; yenilince ikisi de kayıt anına döner.
            var rota = new Rota(h, h.Sandik + new SimVektor2(1.4f, 0.2f));
            for (int i = 0; i < 60 * 60 && !sim.SandikAcildi; i++) { HepsiniKaldir(sim); sim.Adim(Adimlik, rota.Yon(sim)); }
            Dogrula(sim.SandikAcildi && sim.Kopru == KopruDurumu.Coktu, "Yol kopruden gecip sandiga varmali");
            sim.KartSec(sim.SunulanKartlar[0].Id);
            int polen = sim.KesifPoleni;
            YenilgiyeBirak(sim);
            Dogrula(sim.Odul.Kesif == polen && polen > 0, "Kesif Poleni yenilgide de odenmeli");
            Dogrula(sim.KayittanDevam(), "Isiktan devam edilebilmeli");
            Dogrula(sim.Kopru == KopruDurumu.Saglam && sim.Engeller.Count == h.Engeller.Length, "Kopru yeniden saglam olmali");
            Dogrula(!sim.SandikAcildi && !sim.Lanetli && sim.KesifPoleni == 0, "Karti geri alinan sandigin laneti de kalkmali");
            // Aynı sandık yeniden açılırsa Poleni ikinci kez ödenmez.
            for (int i = 0; i < 60 * 60 && !sim.SandikAcildi; i++) { HepsiniKaldir(sim); sim.Adim(Adimlik, rota.Yon(sim)); }
            Dogrula(sim.SandikAcildi, "Sandik yeniden acilabilmeli");
            sim.KartSec(sim.SunulanKartlar[0].Id);
            YenilgiyeBirak(sim);
            Dogrula(sim.Odul.Kesif == 0, "Kesif Poleni iki kez odenmemeli: " + sim.Odul.Kesif);
        }

        private static void CevresizHaritaDegismezTesti()
        {
            foreach (SektorHaritasi h in new[] { SektorHaritasi.FideTezgahi(), SektorHaritasi.OrmanGecidi() })
            {
                var olaylar = new List<DalgaOlayi>();
                var sim = new DalgaSavasSimulasyonu { Harita = h };
                sim.Baslat(SilahTuru.KokCekici, olaylar);
                Bekle(sim, 20f, olaylar);
                Dogrula(!sim.CevreVar && sim.Mantarlar.Count == 0 && sim.Kopru == KopruDurumu.Yok && !sim.Lanetli && sim.KesifPoleni == 0, h.Ad + " cevre nesnesi tanimamali");
                Yakin(sim.FenerAcisi, sim.Sabitler.FenerAci, 0f, "Fener acisi degismemeli");
                Dogrula(!olaylar.Exists(o => o.Tur >= DalgaOlayTuru.AsitYakti), h.Ad + " cevre olayi yayinlamamali");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Tohum Yayı, Nişancı, Mühendis, Element ve Koruyucu yolları ile dört yeni ana evrim.
    public static partial class SimulasyonDogrulama
    {
        private static void YetenekTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("YetenekVerisiUyumTesti", () => YetenekVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("TohumYayiDogrultuyuSecipDelerTesti", TohumYayiDogrultuyuSecipDelerTesti, ref gecen);
            Calistir("TohumYayiPolenleAcilirVeKalicidirTesti", TohumYayiPolenleAcilirVeKalicidirTesti, ref gecen);
            Calistir("IgneSekmeCifteUcVeNoktaAtisiTesti", IgneSekmeCifteUcVeNoktaAtisiTesti, ref gecen);
            Calistir("DeliciArkDorduncuAtistaDelerTesti", DeliciArkDorduncuAtistaDelerTesti, ref gecen);
            Calistir("CepKulesiKurulurAtesEderTasinirTesti", CepKulesiKurulurAtesEderTasinirTesti, ref gecen);
            Calistir("KuleMiknatisCaprazVeUzunNamluTesti", KuleMiknatisCaprazVeUzunNamluTesti, ref gecen);
            Calistir("RayUstasiHatCizerTesti", RayUstasiHatCizerTesti, ref gecen);
            Calistir("SogukMuhurKivilcimVeIletkenZinciriTesti", SogukMuhurKivilcimVeIletkenZinciriTesti, ref gecen);
            Calistir("KisIziVeDoluTesti", KisIziVeDoluTesti, ref gecen);
            Calistir("KiragiUcuncuDarbedeCatlarTesti", KiragiUcuncuDarbedeCatlarTesti, ref gecen);
            Calistir("YaprakZirhKalkanVeEmniyetTesti", YaprakZirhKalkanVeEmniyetTesti, ref gecen);
            Calistir("DikenVeUgultuTesti", DikenVeUgultuTesti, ref gecen);
            Calistir("CanKabuguDalgaYayarTesti", CanKabuguDalgaYayarTesti, ref gecen);
            Calistir("AltiYolTekAnaEvrimTesti", AltiYolTekAnaEvrimTesti, ref gecen);
        }

        // ---- Yardımcılar ----

        private static DalgaSavasSimulasyonu SilahliKosu(SilahTuru silah, params string[] kartlar)
        {
            var sim = new DalgaSavasSimulasyonu();
            sim.Baslat(silah);
            Sec(sim, kartlar);
            return sim;
        }

        /// <summary>Verilen süre yürütüp tüm olayları toplar.</summary>
        private static List<DalgaOlayi> Sure(DalgaSavasSimulasyonu sim, List<DusmanVarligi> sahne, float saniye)
        {
            var hepsi = new List<DalgaOlayi>();
            var olaylar = new List<DalgaOlayi>();
            for (float t = 0f; t < saniye - 0.001f; t += 0.02f)
            {
                Ilerlet(sim, sahne, olaylar);
                hepsi.AddRange(olaylar);
            }
            return hepsi;
        }

        /// <summary>İstenen olay görülene kadar yürütür; o adımın olaylarını verir.</summary>
        private static List<DalgaOlayi> OlayaKadar(DalgaSavasSimulasyonu sim, List<DusmanVarligi> sahne, DalgaOlayTuru tur)
        {
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 800; i++)
            {
                Ilerlet(sim, sahne, olaylar);
                if (olaylar.Exists(o => o.Tur == tur)) return olaylar;
            }
            Dogrula(false, tur + " olayi gelmedi");
            return olaylar;
        }

        private static List<int> Hasarlar(List<DalgaOlayi> olaylar, DusmanVarligi d)
        {
            var liste = new List<int>();
            foreach (DalgaOlayi o in olaylar)
                if (o.Tur == DalgaOlayTuru.DusmanVuruldu && o.HedefId == d.Id) liste.Add(o.Deger);
            return liste;
        }

        private static int Say(List<DalgaOlayi> olaylar, DalgaOlayTuru tur) => olaylar.FindAll(o => o.Tur == tur).Count;

        // ---- Veri ----

        private static void YetenekVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            var alanlar = new (string blok, string ad, float deger)[]
            {
                ("seedBow", "damage", DalgaSavasSimulasyonu.TohumHasarTaban), ("seedBow", "range", DalgaSavasSimulasyonu.TohumMenzilTaban),
                ("seedBow", "period", DalgaSavasSimulasyonu.TohumPeriyotTaban), ("seedBow", "pierce", DalgaSavasSimulasyonu.TohumDelme),
                ("seedBow", "arrowHalfWidth", DalgaSavasSimulasyonu.OkYariGenislik), ("seedBow", "price", KaliciKurallar.TohumYayiFiyati),
                ("prices", "seedBow", KaliciKurallar.TohumYayiFiyati),
                ("marksman", "needleDamage", DalgaSavasSimulasyonu.IgneOkHasari), ("marksman", "bounceRange", DalgaSavasSimulasyonu.SekmeMenzili),
                ("marksman", "bouncePower", DalgaSavasSimulasyonu.SekmeGucu), ("marksman", "splitEvery", DalgaSavasSimulasyonu.CifteUcHerKac),
                ("marksman", "splitPower", DalgaSavasSimulasyonu.CifteUcGucu), ("marksman", "focusEvery", DalgaSavasSimulasyonu.NoktaHerKac),
                ("marksman", "focusBonus", DalgaSavasSimulasyonu.NoktaEkHasar), ("marksman", "arkEvery", DalgaSavasSimulasyonu.ArkHerKac),
                ("marksman", "arkPierce", DalgaSavasSimulasyonu.ArkEkDelme),
                ("turret", "redeploy", DalgaSavasSimulasyonu.KuleYenilemeSn), ("turret", "period", DalgaSavasSimulasyonu.KuleAtisSn),
                ("turret", "damage", DalgaSavasSimulasyonu.KuleHasari), ("turret", "range", DalgaSavasSimulasyonu.KuleTemelMenzil),
                ("turret", "longRange", DalgaSavasSimulasyonu.KuleMenzilEki), ("turret", "placeDistance", DalgaSavasSimulasyonu.KuleKurulumMesafesi),
                ("turret", "sideEvery", DalgaSavasSimulasyonu.KuleYanHerKac), ("turret", "sideAngle", DalgaSavasSimulasyonu.KuleYanAci),
                ("turret", "sideDamage", DalgaSavasSimulasyonu.KuleYanHasari), ("turret", "pullRadius", DalgaSavasSimulasyonu.KuleCekimYaricapi),
                ("turret", "pull", DalgaSavasSimulasyonu.KuleCekimMesafesi), ("turret", "blastRadius", DalgaSavasSimulasyonu.KulePatlamaYaricapi),
                ("turret", "blastDamage", DalgaSavasSimulasyonu.KulePatlamaHasari), ("turret", "railSeconds", DalgaSavasSimulasyonu.RaySuresi),
                ("turret", "railDamage", DalgaSavasSimulasyonu.RayHasari), ("turret", "railHalfWidth", DalgaSavasSimulasyonu.RayYariGenislik),
                ("element", "markSeconds", DalgaSavasSimulasyonu.IsaretSuresi), ("element", "markSlow", DalgaSavasSimulasyonu.IsaretYavaslatma),
                ("element", "sparkEvery", DalgaSavasSimulasyonu.KivilcimAraligi), ("element", "sparkDamage", DalgaSavasSimulasyonu.KivilcimHasari),
                ("element", "chainRadius", DalgaSavasSimulasyonu.IletkenYaricapi), ("element", "chainDamage", DalgaSavasSimulasyonu.IletkenHasari),
                ("element", "trailSeconds", DalgaSavasSimulasyonu.KisIziSuresi), ("element", "trailSlow", DalgaSavasSimulasyonu.KisIziYavaslatma),
                ("element", "trailRadius", DalgaSavasSimulasyonu.KisIziYaricapi), ("element", "hailEvery", DalgaSavasSimulasyonu.DoluHerKac),
                ("element", "hailDamage", DalgaSavasSimulasyonu.DoluHasari), ("element", "hailRadius", DalgaSavasSimulasyonu.DoluYaricapi),
                ("element", "frostEvery", DalgaSavasSimulasyonu.KiragiHerKac), ("element", "frostDamage", DalgaSavasSimulasyonu.KiragiHasari),
                ("element", "frostRadius", DalgaSavasSimulasyonu.KiragiYaricapi),
                ("guard", "shield", DalgaSavasSimulasyonu.KalkanMiktari), ("guard", "shieldEvery", DalgaSavasSimulasyonu.KalkanAraligi),
                ("guard", "shieldCap", DalgaSavasSimulasyonu.KalkanSiniri), ("guard", "thornDamage", DalgaSavasSimulasyonu.DikenHasari),
                ("guard", "thornRadius", DalgaSavasSimulasyonu.DikenYaricapi), ("guard", "thornCooldown", DalgaSavasSimulasyonu.DikenBekleme),
                ("guard", "guardedFactor", DalgaSavasSimulasyonu.EmniyetCarpani), ("guard", "humEvery", DalgaSavasSimulasyonu.UgultuAraligi),
                ("guard", "humRadius", DalgaSavasSimulasyonu.UgultuYaricapi), ("guard", "humPush", DalgaSavasSimulasyonu.UgultuItme),
                ("guard", "humDamage", DalgaSavasSimulasyonu.UgultuHasari), ("guard", "bellDamage", DalgaSavasSimulasyonu.CanDalgasiHasari),
                ("guard", "bellRadius", DalgaSavasSimulasyonu.CanDalgasiYaricapi), ("guard", "bellCooldown", DalgaSavasSimulasyonu.CanDalgasiBekleme),
                ("guard", "bellTimer", DalgaSavasSimulasyonu.CanDalgasiZamanlayici)
            };
            foreach (var a in alanlar)
            {
                float veri = JsonSayiOku(json, "\"" + a.blok + "\"\\s*:\\s*\\{[^}]*\"" + a.ad + "\"\\s*:\\s*([0-9.]+)", a.blok + "." + a.ad);
                Yakin(veri, a.deger, 0.001f, a.blok + "." + a.ad);
            }
        }

        // ---- Tohum Yayı ----

        private static void TohumYayiDogrultuyuSecipDelerTesti()
        {
            var sim = SilahliKosu(SilahTuru.TohumYayi);
            // Yakında tek Bit (sağda), ileride aynı doğrultuda üç Bit: ok hatta döner, ikisini deler.
            var s = Sahne(sim, (DusmanTuru.Bit, 2f, 0f), (DusmanTuru.Bit, 0f, 2.5f), (DusmanTuru.Bit, 0.1f, 3.5f), (DusmanTuru.Bit, 0.15f, 4.5f));
            List<DalgaOlayi> atis = OlayaKadar(sim, s, DalgaOlayTuru.TohumOkuAtildi);
            DalgaOlayi ok = atis.Find(o => o.Tur == DalgaOlayTuru.TohumOkuAtildi);
            Dogrula(ok.Deger == 2 && ok.HedefId == s[1].Id, "Ok hattaki ilk iki hedefi almali: " + ok.Deger);
            Dogrula(Hasarlar(atis, s[1]).Contains(20) && Hasarlar(atis, s[2]).Contains(20), "Delinen iki hedef 20 hasar almali");
            Dogrula(Hasarlar(atis, s[0]).Count == 0 && Hasarlar(atis, s[3]).Count == 0, "Tek delis: ucuncu ve yandaki vurulmaz");
            Yakin(SimVektor2.Mesafe(ok.Baslangic, ok.Hedef), 3.5f, 0.05f, "Delme biten ok son hedefte durur");

            // Menzil 5 m.
            var uzak = Sahne(sim, (DusmanTuru.Bit, 0f, 5.6f));
            Dogrula(Say(Sure(sim, uzak, 2f), DalgaOlayTuru.TohumOkuAtildi) == 0, "Menzil disina ok atilmaz");
            var tek = Sahne(sim, (DusmanTuru.Bit, 0f, 4.8f));
            Dogrula(Say(Sure(sim, tek, 2.4f), DalgaOlayTuru.TohumOkuAtildi) == 3, "0,8 sn'de bir atis");
        }

        private static void TohumYayiPolenleAcilirVeKalicidirTesti()
        {
            var kayit = new KaliciKayit { Polen = 299 };
            Dogrula(kayit.SeciliSilah == SilahTuru.KokCekici && !kayit.SilahAcikMi(SilahTuru.TohumYayi), "Basta yay kilitli");
            Dogrula(!kayit.SilahSec(SilahTuru.TohumYayi) && !kayit.SilahAl(SilahTuru.TohumYayi) && kayit.Polen == 299, "299 Polen yetmez");
            Dogrula(kayit.SilahSec(SilahTuru.IgneTufegi), "Ucretsiz silah secilir");
            kayit.Polen = 310;
            Dogrula(kayit.SilahAl(SilahTuru.TohumYayi) && kayit.Polen == 10 && kayit.SeciliSilah == SilahTuru.TohumYayi, "300 Polenle acilir ve secilir");
            Dogrula(!kayit.SilahAl(SilahTuru.TohumYayi) && kayit.Polen == 10, "Ikinci kez odenmez");

            KaliciKayit okunan = KaliciKayit.Oku(kayit.Yaz());
            Dogrula(okunan.SilahAcikMi(SilahTuru.TohumYayi) && okunan.SeciliSilah == SilahTuru.TohumYayi && okunan.Yaz() == kayit.Yaz(), "Kilit ve secim kalici");
            KaliciKayit eski = KaliciKayit.Oku("10;1;5;2;0;0;0;0;1;0");
            Dogrula(!eski.SilahAcikMi(SilahTuru.TohumYayi) && eski.SeciliSilah == SilahTuru.KokCekici, "Eski kayit Kok Cekici ile surer");
            Dogrula(KaliciKayit.Oku("0;1;0;0;0;0;0;0;0;0;0;2").SeciliSilah == SilahTuru.KokCekici, "Kilitli secim gecersizdir");
        }

        // ---- Nişancı ----

        private static void IgneSekmeCifteUcVeNoktaAtisiTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "N1", "N2");
            sim.Baslat(SilahTuru.IgneTufegi);
            Sec(sim, "N1", "N2", "N3", "N4", "N5");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 2f), (DusmanTuru.Bit, 1.5f, 3f), (DusmanTuru.Bit, 0f, 9f));
            for (int dongu = 1; dongu <= 6; dongu++)
            {
                List<DalgaOlayi> adim = OlayaKadar(sim, s, DalgaOlayTuru.EkIgneAtildi);
                List<DalgaOlayi> oklar = adim.FindAll(o => o.Tur == DalgaOlayTuru.EkIgneAtildi);
                bool cifte = dongu % 3 == 0;
                Dogrula(oklar.Count == (cifte ? 3 : 2), $"{dongu}. dongude ok sayisi: {oklar.Count}");
                Dogrula(oklar[0].HedefId == s[0].Id && oklar[0].Deger == (dongu % 3 == 0 ? 28 : 10), $"{dongu}. igne: {oklar[0].Deger}");
                if (cifte) Dogrula(oklar[1].HedefId == s[1].Id && oklar[1].Deger == 7, "Ikinci uc %70 ile baska hedefe");
                DalgaOlayi sekme = oklar[oklar.Count - 1];
                Dogrula(sekme.HedefId == s[1].Id && sekme.Deger == 7, "Sekme %65 ile yandakine");
                Yakin(SimVektor2.Mesafe(sekme.Baslangic, s[0].Konum), 0f, 0.001f, "Sekme ilk hedeften cikar");
                Dogrula(Hasarlar(adim, s[2]).Count == 0, "3 m otesine sekmez");
            }
        }

        private static void DeliciArkDorduncuAtistaDelerTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.TohumYayi, SilahTuru.IgneTufegi })
            {
                var sim = SilahliKosu(silah, "N1", "N2");
                Dogrula(!sim.DeliciArkAktif && sim.AcilacakEvrim("N3") == "Delici Ark", "N3 ile Delici Ark acilir");
                Sec(sim, "N4");
                Dogrula(sim.DeliciArkAktif, "3 nisanci karti Delici Ark acmali");
                var s = Sahne(sim, (DusmanTuru.Bit, 0f, 1.4f), (DusmanTuru.Bit, 0f, 2.3f), (DusmanTuru.Bit, 0f, 3.2f), (DusmanTuru.Bit, 0f, 4.1f), (DusmanTuru.Bit, 0f, 4.9f));
                DalgaOlayTuru atisOlayi = silah == SilahTuru.TohumYayi ? DalgaOlayTuru.TohumOkuAtildi : DalgaOlayTuru.AtesEdildi;
                for (int atis = 1; atis <= 8; atis++)
                {
                    List<DalgaOlayi> adim = OlayaKadar(sim, s, atisOlayi);
                    int delinen = 0;
                    foreach (DalgaOlayi o in adim)
                        if (o.Tur == DalgaOlayTuru.DusmanVuruldu && o.Deger == (silah == SilahTuru.TohumYayi ? 20 : 12)) delinen++;
                    int beklenen = silah == SilahTuru.TohumYayi ? (atis % 4 == 0 ? 4 : 2) : (atis % 4 == 0 ? 3 : 1);
                    Dogrula(delinen == beklenen, $"{silah} {atis}. atis {beklenen} hedef: {delinen}");
                    if (silah == SilahTuru.IgneTufegi) Dogrula(Say(adim, DalgaOlayTuru.DeliciArkAtisi) == (atis % 4 == 0 ? 1 : 0), "Ark izi yalniz 4. atista");
                }
            }

            // Çekiçte atış sayacı ek oktan yürür.
            var cekic = SilahliKosu(SilahTuru.KokCekici, "N1", "N2", "N3");
            var c = Sahne(cekic, (DusmanTuru.Bit, 0f, 1.2f), (DusmanTuru.Bit, 0f, 1.7f), (DusmanTuru.Bit, 0f, 2.1f));
            List<DalgaOlayi> hepsi = Sure(cekic, c, 6f);
            int ark = Say(hepsi, DalgaOlayTuru.DeliciArkAtisi);
            Dogrula(ark >= 1 && hepsi.Find(o => o.Tur == DalgaOlayTuru.DeliciArkAtisi).Deger == 3, "Cekicte 4. igne iki hedef deler");
        }

        // ---- Mühendis ----

        private static void CepKulesiKurulurAtesEderTasinirTesti()
        {
            var sim = SilahliKosu(SilahTuru.KokCekici, "E1");
            var s = Sahne(sim, (DusmanTuru.Bit, -0.9f, 4f));
            List<DalgaOlayi> ilk = Sure(sim, s, 5.9f);
            Dogrula(sim.KuleVar && Say(ilk, DalgaOlayTuru.KuleKuruldu) == 1, "Kule hemen kurulur");
            Yakin(SimVektor2.Mesafe(sim.KuleKonum, sim.OyuncuKonum), 0.9f, 0.001f, "Mira'nin yaninda");
            List<int> vuruslar = Hasarlar(ilk, s[0]);
            Dogrula(vuruslar.Count >= 9 && vuruslar.Count <= 10 && vuruslar.TrueForAll(h => h == 10), "0,6 sn'de bir 10 hasar: " + vuruslar.Count);
            Dogrula(Say(ilk, DalgaOlayTuru.KulePatladi) == 0 && Say(Sure(sim, s, 0.4f), DalgaOlayTuru.KuleKuruldu) == 1, "6 sn'de yeniden kurulur, E5 yokken patlamaz");

            // 5 m dışı vurulmaz.
            var uzak = Sahne(sim, (DusmanTuru.Bit, -0.9f, 5.8f));
            Dogrula(Hasarlar(Sure(sim, uzak, 1.5f), uzak[0]).Count == 0, "Kule menzili 5 m");

            // Bakım: taşınırken eski yerde 20 hasar.
            var yakin = Sahne(sim, (DusmanTuru.Bit, -0.9f, 1.4f));
            Sec(sim, "E5");
            Sure(sim, yakin, 0.1f);
            List<DalgaOlayi> tasinma = OlayaKadar(sim, yakin, DalgaOlayTuru.KulePatladi);
            Dogrula(Hasarlar(tasinma, yakin[0]).Contains(20), "Bakim patlamasi 20 hasar");
        }

        private static void KuleMiknatisCaprazVeUzunNamluTesti()
        {
            var sim = SilahliKosu(SilahTuru.KokCekici, "E1", "E2");
            var s = Sahne(sim, (DusmanTuru.Bit, -0.9f, 2.3f), (DusmanTuru.Kabuk, -2.9f, 0f));
            SimVektor2 bit = s[0].Konum, kabuk = s[1].Konum;
            Sure(sim, s, 0.02f);
            Yakin(SimVektor2.Mesafe(s[0].Konum, bit), 0.8f, 0.001f, "Miknatis kucugu 0,8 m ceker");
            Yakin(SimVektor2.Mesafe(s[1].Konum, kabuk), 0f, 0.001f, "Kabuk cekilmez");

            var capraz = SilahliKosu(SilahTuru.KokCekici, "E1", "E3");
            var c = Sahne(capraz, (DusmanTuru.Bit, -0.9f, 3f), (DusmanTuru.Bit, -0.9f - 3.46f, 2f), (DusmanTuru.Bit, -0.9f + 3.46f, 2f));
            List<DalgaOlayi> olaylar = Sure(capraz, c, 2.2f);
            int yan = olaylar.FindAll(o => o.Tur == DalgaOlayTuru.KuleAtesEtti && o.Kritik).Count;
            Dogrula(yan == 2, "4. atista iki yan ok: " + yan);
            Dogrula(string.Join(",", Hasarlar(olaylar, c[1])) == "8" && string.Join(",", Hasarlar(olaylar, c[2])) == "8", "Yan oklar 60 derecede 8 hasar");

            var uzun = SilahliKosu(SilahTuru.KokCekici, "E1", "E4");
            Yakin(uzun.KuleMenzili, 6.5f, 0.001f, "Uzun Namlu menzili");
            var u = Sahne(uzun, (DusmanTuru.Bit, -0.9f, 3f), (DusmanTuru.Bit, -0.9f, 6f));
            List<DalgaOlayi> u1 = Sure(uzun, u, 2f);
            Dogrula(Hasarlar(u1, u[0]).Count >= 3 && Hasarlar(u1, u[1]).Count == 1, "Yalniz ilk mermi bir kez deler: " + Hasarlar(u1, u[1]).Count);
        }

        private static void RayUstasiHatCizerTesti()
        {
            var sim = SilahliKosu(SilahTuru.KokCekici, "E1", "E3");
            Dogrula(!sim.RayUstasiAktif && sim.AcilacakEvrim("E4") == "Ray Ustası", "E4 ile Ray Ustasi acilir");
            Sec(sim, "E4");
            Dogrula(sim.RayUstasiAktif, "3 muhendis karti Ray Ustasi acmali");
            var s = Sahne(sim, (DusmanTuru.Bit, -0.9f, 3f), (DusmanTuru.Bit, -0.9f, 4f), (DusmanTuru.Bit, 3f, 0f));
            List<DalgaOlayi> olaylar = Sure(sim, s, 2.5f);
            Dogrula(Say(olaylar, DalgaOlayTuru.RayCizildi) == 1, "Kurulusta tek ray");
            Dogrula(Hasarlar(olaylar, s[0]).FindAll(h => h == 20).Count == 1 && Hasarlar(olaylar, s[1]).FindAll(h => h == 20).Count == 1, "Hattaki her dusman bir kez 20 hasar");
            Dogrula(!Hasarlar(olaylar, s[2]).Contains(20), "Hat disi ray hasari almaz");
            Dogrula(sim.RayKalan <= 0f, "Ray 2 sn surer");
            Dogrula(Say(Sure(sim, s, 4f), DalgaOlayTuru.RayCizildi) == 1, "Her kurulumda yeni ray");
        }

        // ---- Element ----

        private static void SogukMuhurKivilcimVeIletkenZinciriTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "Z1");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 2f), (DusmanTuru.Bit, 0f, 4f));
            Sure(sim, s, 0.1f);
            Dogrula(s[0].IsaretKalan > 1.8f && s[1].IsaretKalan <= 0f, "Ana isabet isaretler");
            Yakin(sim.YavaslatmaCarpani(s[0]), 0.85f, 0.001f, "Isaret %15 yavaslatir");
            Yakin(sim.YavaslatmaCarpani(s[1]), 1f, 0.001f, "Isaretsiz yavaslamaz");

            // Yavaşlatma yürüyüşe uygulanır.
            var yuruyen = Sahne(sim, (DusmanTuru.Bit, 0f, 5f));
            yuruyen[0].Hiz = 2f;
            yuruyen[0].IsaretKalan = 2f;
            float once = SimVektor2.Mesafe(yuruyen[0].Konum, sim.OyuncuKonum);
            Sure(sim, yuruyen, 0.2f);
            Yakin(once - SimVektor2.Mesafe(yuruyen[0].Konum, sim.OyuncuKonum), 0.34f, 0.01f, "Yavas yuruyus");

            var zincir = SilahliKosu(SilahTuru.IgneTufegi, "Z1", "Z2");
            var z = Sahne(zincir, (DusmanTuru.Bit, 0f, 2f), (DusmanTuru.Bit, 0f, 4f));
            List<DalgaOlayi> kivilcimlar = Sure(zincir, z, 4.1f);
            Dogrula(Hasarlar(kivilcimlar, z[0]).FindAll(h => h == 10).Count == 3, "2 sn'de bir 10 elektrik");
            Dogrula(Hasarlar(kivilcimlar, z[1]).Count == 0, "Iletken yokken sicramaz");
            Sec(zincir, "Z3");
            List<DalgaOlayi> sicrama = Sure(zincir, z, 2.1f);
            Dogrula(Hasarlar(sicrama, z[1]).Contains(8), "Iletken 8 hasar tasir");
            Dogrula(sicrama.Exists(o => o.Tur == DalgaOlayTuru.KivilcimCakti && o.HedefId == z[1].Id && SimVektor2.Mesafe(o.Baslangic, z[0].Konum) < 0.01f), "Sicrama cizgisi ilk hedeften");

            var boss = Sahne(sim, (DusmanTuru.Tokmak, 0f, 3f));
            Sure(sim, boss, 0.6f);
            Yakin(sim.YavaslatmaCarpani(boss[0]), 1f, 0.001f, "Boss yavaslamaz");
        }

        private static void KisIziVeDoluTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "Z1", "Z4");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 2f), (DusmanTuru.Bit, 0.8f, 2.5f));
            s[0].Can = 12;
            List<DalgaOlayi> olum = Sure(sim, s, 0.02f);
            Dogrula(Say(olum, DalgaOlayTuru.KisIziBirakildi) == 1 && sim.KisIzleri.Count == 1, "Isaretli olum iz birakir");
            s[1].IsaretKalan = 0f;
            Yakin(sim.YavaslatmaCarpani(s[1]), 0.8f, 0.001f, "Iz %20 yavaslatir");
            var bos = Sahne(sim, (DusmanTuru.Bit, 0f, 9f));
            Sure(sim, bos, 1.1f);
            Dogrula(sim.KisIzleri.Count == 0, "Iz 1 sn surer");

            var dolu = SilahliKosu(SilahTuru.IgneTufegi, "Z1", "Z5");
            var d = Sahne(dolu, (DusmanTuru.Bit, 0f, 2f), (DusmanTuru.Bit, 1.2f, 2.5f));
            for (int atis = 1; atis <= 8; atis++)
            {
                List<DalgaOlayi> adim = OlayaKadar(dolu, d, DalgaOlayTuru.AtesEdildi);
                Dogrula(Say(adim, DalgaOlayTuru.DoluYagdi) == (atis % 4 == 0 ? 1 : 0), "Dolu her 4. isaretlemede: " + atis);
                Dogrula(Hasarlar(adim, d[1]).Contains(16) == (atis % 4 == 0), "Dolu cevreye 16");
            }
        }

        private static void KiragiUcuncuDarbedeCatlarTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "Z1", "Z4");
            Dogrula(!sim.KiragiAktif && sim.AcilacakEvrim("Z5") == "Kırağı", "Z5 ile Kiragi acilir");
            Sec(sim, "Z5");
            Dogrula(sim.KiragiAktif, "3 element karti Kiragi acmali");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 2f), (DusmanTuru.Bit, 1.2f, 2.5f));
            for (int darbe = 1; darbe <= 6; darbe++)
            {
                List<DalgaOlayi> adim = OlayaKadar(sim, s, DalgaOlayTuru.AtesEdildi);
                Dogrula(Say(adim, DalgaOlayTuru.KiragiCatladi) == (darbe % 3 == 0 ? 1 : 0), "Catlama her 3. darbede: " + darbe);
                Dogrula(Hasarlar(adim, s[1]).Contains(18) == (darbe % 3 == 0), "Catlama alanina 18");
            }
        }

        // ---- Koruyucu ----

        private static void YaprakZirhKalkanVeEmniyetTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "K1", "K2");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 2f));
            List<DalgaOlayi> ilk = Sure(sim, s, 0.02f);
            Dogrula(sim.Kalkan == 10 && Say(ilk, DalgaOlayTuru.KalkanYenilendi) == 1, "Ilk yuk hemen");
            Dogrula(Hasarlar(ilk, s[0]).Contains(12), "Emniyet yokken 12");
            Sure(sim, s, 16.2f);
            Dogrula(sim.Kalkan == 25, "Kalkan 25'i asmaz: " + sim.Kalkan);

            Sec(sim, "K4");
            Dogrula(Hasarlar(OlayaKadar(sim, s, DalgaOlayTuru.AtesEdildi), s[0]).Contains(14), "Kalkan varken %15 fazla");

            var temas = Sahne(sim, (DusmanTuru.Bit, 0f, 0.4f));
            temas[0].TemasHasari = 9;
            int can = sim.OyuncuCan;
            List<DalgaOlayi> emme = Sure(sim, temas, 0.02f);
            Dogrula(sim.OyuncuCan == can && sim.Kalkan == 16 && Say(emme, DalgaOlayTuru.KalkanEmdi) == 1 && Say(emme, DalgaOlayTuru.OyuncuHasarAldi) == 0,
                "Kalkan hasari emer: " + sim.OyuncuCan + "/" + sim.Kalkan);
            temas[0].TemasHasari = 30;
            Sure(sim, temas, 0.8f);
            Dogrula(sim.Kalkan == 0 && sim.OyuncuCan == can - 14, "Tasan hasar cana gecer: " + sim.OyuncuCan);

            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.Kalkan == 0, "Yeni kosu kalkani sifirlar");
        }

        private static void DikenVeUgultuTesti()
        {
            var sim = SilahliKosu(SilahTuru.KokCekici, "K1", "K3");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 0.4f), (DusmanTuru.Bit, -1.8f, 0f), (DusmanTuru.Bit, 0f, -3f));
            s[0].TemasHasari = 6;
            List<DalgaOlayi> olaylar = Sure(sim, s, 1.9f);
            Dogrula(Say(olaylar, DalgaOlayTuru.DikenPatladi) == 1, "Diken 2 sn beklemeli");
            Dogrula(Hasarlar(olaylar, s[1]).Contains(18) && Hasarlar(olaylar, s[2]).Count == 0, "Yakindakine 18");

            var ugultu = SilahliKosu(SilahTuru.KokCekici, "K1", "K5");
            var u = Sahne(ugultu, (DusmanTuru.Bit, 0f, -2.3f), (DusmanTuru.Kabuk, 2.3f, 0f));
            SimVektor2 bit = u[0].Konum, kabuk = u[1].Konum;
            List<DalgaOlayi> itme = Sure(ugultu, u, 0.02f);
            Dogrula(Say(itme, DalgaOlayTuru.UgultuItti) == 1 && Hasarlar(itme, u[0]).Contains(10) && Hasarlar(itme, u[1]).Count == 0, "Ugultu yalniz kucuge");
            Yakin(SimVektor2.Mesafe(u[0].Konum, bit), 1f, 0.001f, "1 m iter");
            Yakin(SimVektor2.Mesafe(u[1].Konum, kabuk), 0f, 0.001f, "Kabuk itilmez");
            Dogrula(Say(Sure(ugultu, u, 6.1f), DalgaOlayTuru.UgultuItti) == 1, "6 sn'de bir");
        }

        private static void CanKabuguDalgaYayarTesti()
        {
            var sim = SilahliKosu(SilahTuru.KokCekici, "K1", "K2");
            Dogrula(!sim.CanKabuguAktif && sim.AcilacakEvrim("K3") == "Çan Kabuğu", "K3 ile Can Kabugu acilir");
            Sure(sim, Sahne(sim, (DusmanTuru.Bit, 0f, 9f)), 0.1f);
            Sec(sim, "K3");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, -2.8f), (DusmanTuru.Bit, 0f, -4.5f));
            Dogrula(Say(Sure(sim, s, 7.6f), DalgaOlayTuru.CanDalgasi) == 0, "Kalkan yenilenmeden calmaz");
            List<DalgaOlayi> dalga = OlayaKadar(sim, s, DalgaOlayTuru.CanDalgasi);
            Dogrula(Say(dalga, DalgaOlayTuru.KalkanYenilendi) == 1, "Dalga kalkan yenilenince");
            Dogrula(Hasarlar(dalga, s[0]).Contains(32) && Hasarlar(dalga, s[1]).Count == 0, "Cevreye 32 hasar");

            // Yaprak Zırh yoksa 6 sn zamanlayıcı.
            var zamanli = SilahliKosu(SilahTuru.KokCekici, "K1", "K3", "K5");
            var z = Sahne(zamanli, (DusmanTuru.Bit, 0f, 9f));
            int sayi = Say(Sure(zamanli, z, 12.5f), DalgaOlayTuru.CanDalgasi);
            Dogrula(sayi == 3, "K2 yokken 6 sn'de bir: " + sayi);
        }

        // ---- Altı yol ----

        private static void AltiYolTekAnaEvrimTesti()
        {
            var yollar = new (string dal, string ilk, string ikinci, string ucuncu, string ad)[]
            {
                ("M", "M1", "M2", "M3", "Hilal"), ("N", "N1", "N2", "N3", "Delici Ark"), ("P", "P1", "P2", "P4", "Sürü Bağı"),
                ("E", "E1", "E2", "E3", "Ray Ustası"), ("Z", "Z1", "Z2", "Z3", "Kırağı"), ("K", "K1", "K2", "K3", "Çan Kabuğu")
            };
            foreach (var y in yollar)
            {
                var sim = new DalgaSavasSimulasyonu();
                Sec(sim, y.ilk, y.ikinci);
                Dogrula(sim.EvrimIpucu(y.ucuncu) == y.ad + " açılır", $"{y.ucuncu} ipucu: {sim.EvrimIpucu(y.ucuncu)}");

                // Yol sabitlenince sıradaki teklifin ilk yeri o yoldur ve evrim açan kart gelir.
                sim.ZorlaKartTeklifiAc();
                KartVerisi kart = sim.SunulanKartlar[0];
                Dogrula(kart.Dal == y.dal && sim.AcilacakEvrim(kart.Id) == y.ad, $"{y.dal} yolu evrimi sunmali: " + TeklifKimlikleri(sim));
                Dogrula(sim.YolSabitle(kart.Id) && sim.SabitDal == y.dal, "Yol sabitlenebilir");
                sim.KartSec(kart.Id);
                Dogrula(sim.AnaDal == y.dal, "Ana dal " + y.dal);
                int aktif = (sim.HilalAktif ? 1 : 0) + (sim.DeliciArkAktif ? 1 : 0) + (sim.SuruBagiAktif ? 1 : 0) +
                    (sim.RayUstasiAktif ? 1 : 0) + (sim.KiragiAktif ? 1 : 0) + (sim.CanKabuguAktif ? 1 : 0);
                Dogrula(aktif == 1, "Kosuda tek ana evrim");
                foreach (var diger in yollar)
                {
                    if (diger.dal == y.dal) continue;
                    Sec(sim, diger.ilk, diger.ikinci);
                    Dogrula(sim.AcilacakEvrim(diger.ucuncu) == null, "Ikinci ana evrim yok: " + diger.ad);
                    break;
                }
            }
        }
    }
}

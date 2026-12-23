using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Dört oynanış sınıfı: saldırı düzeni, aktif skil etkisi ve bekleme süresi.
    public static partial class SimulasyonDogrulama
    {
        private static void SinifTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("SinifVerisiUyumTesti", () => SinifVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("SinifKilidiTesteAcikVePolenleHazirTesti", SinifKilidiTesteAcikVePolenleHazirTesti, ref gecen);
            Calistir("SinifSaldiriTemposuTesti", SinifSaldiriTemposuTesti, ref gecen);
            Calistir("AsaKuresiSekerVeYavaslatirTesti", AsaKuresiSekerVeYavaslatirTesti, ref gecen);
            Calistir("AsaKuresiOlenHedeftenYeniHedefeGecerTesti", AsaKuresiOlenHedeftenYeniHedefeGecerTesti, ref gecen);
            Calistir("EldivenUcuncuYumrukIterTesti", EldivenUcuncuYumrukIterTesti, ref gecen);
            Calistir("SinifSkilleriVeBeklemeleriTesti", SinifSkilleriVeBeklemeleriTesti, ref gecen);
            Calistir("SarsintiCevreyiVururVeSavururTesti", SarsintiCevreyiVururVeSavururTesti, ref gecen);
            Calistir("KapanYerindeTutarVeDortKezVururTesti", KapanYerindeTutarVeDortKezVururTesti, ref gecen);
            Calistir("KapanBossuTutmazTesti", KapanBossuTutmazTesti, ref gecen);
            Calistir("HucumYoluEzerVeSersemletirTesti", HucumYoluEzerVeSersemletirTesti, ref gecen);
            Calistir("HucumEngeldeDururTesti", HucumEngeldeDururTesti, ref gecen);
            Calistir("HucumKalkaniSureliVeSinirliTesti", HucumKalkaniSureliVeSinirliTesti, ref gecen);
            Calistir("YeniSilahlarKasayiAteslerTesti", YeniSilahlarKasayiAteslerTesti, ref gecen);
        }

        // Skil ölçülürken otomatik saldırı karışmasın.
        private static DalgaSavasSimulasyonu SkilSahnesi(SilahTuru silah)
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(silah);
            sim.SaldiriKapali = true;
            return sim;
        }

        private static void SinifVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SkilTanimi q = Skiller.KokSarsintisi, t = Skiller.IsikKapani, h = Skiller.ParlakHucum;
            var beklenen = new Dictionary<string, float>
            {
                { "rootQuake.cooldown", q.Bekleme }, { "rootQuake.damage", q.Hasar }, { "rootQuake.radius", Skiller.SarsintiYaricapi }, { "rootQuake.push", Skiller.SarsintiItme },
                { "lightTrap.cooldown", t.Bekleme }, { "lightTrap.seconds", t.Sure }, { "lightTrap.damage", t.Hasar }, { "lightTrap.hitEvery", Skiller.KapanVurusAraligi },
                { "brightDash.cooldown", h.Bekleme }, { "brightDash.damage", h.Hasar }, { "brightDash.stunSeconds", h.Sersem }, { "brightDash.distance", Skiller.HucumMesafesi },
                { "brightDash.speed", Skiller.HucumHizi }, { "brightDash.halfWidth", Skiller.HucumYariGenislik }, { "brightDash.shield", Skiller.HucumKalkani }, { "brightDash.shieldSeconds", Skiller.HucumKalkanSuresi },
                { "seedStaff.damage", DalgaSavasSimulasyonu.AsaHasarTaban }, { "seedStaff.range", DalgaSavasSimulasyonu.AsaMenzilTaban }, { "seedStaff.period", DalgaSavasSimulasyonu.AsaPeriyotTaban },
                { "seedStaff.orbSpeed", DalgaSavasSimulasyonu.KureHizi }, { "seedStaff.bounces", DalgaSavasSimulasyonu.KureSekme }, { "seedStaff.bounceRange", DalgaSavasSimulasyonu.KureSekmeMenzili },
                { "seedStaff.bouncePower", DalgaSavasSimulasyonu.KureSekmeGucu }, { "seedStaff.slow", DalgaSavasSimulasyonu.KureYavaslatma }, { "seedStaff.slowSeconds", DalgaSavasSimulasyonu.KureYavaslatmaSuresi },
                { "lightGlove.damage", DalgaSavasSimulasyonu.EldivenHasarTaban }, { "lightGlove.range", DalgaSavasSimulasyonu.EldivenMenzilTaban }, { "lightGlove.period", DalgaSavasSimulasyonu.EldivenPeriyotTaban },
                { "lightGlove.comboEvery", DalgaSavasSimulasyonu.KomboHerKac }, { "lightGlove.comboBonus", DalgaSavasSimulasyonu.KomboEkHasar }, { "lightGlove.comboArc", DalgaSavasSimulasyonu.KomboYayDerece },
                { "lightGlove.comboPush", DalgaSavasSimulasyonu.KomboItme }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] a = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + a[0] + "\"\\s*:\\s*\\{[^}]*\"" + a[1] + "\"\\s*:\\s*([0-9.]+)", kv.Key), 0.001f, kv.Key);
            }

            string[] skilKimligi = { "lanternFlash", "rootQuake", "lightTrap", "brightDash" };
            MatchCollection satirlar = Regex.Matches(json, "\\{ \"id\": \"(\\w+)\", \"skill\": \"(\\w+)\", \"price\": (\\d+), \"openForTest\": (true|false) \\}");
            Dogrula(satirlar.Count == 4 && Siniflar.Tumu.Length == 4, "Dort sinif olmali");
            for (int i = 0; i < 4; i++)
            {
                SinifTanimi s = Siniflar.Tumu[i];
                GroupCollection g = satirlar[i].Groups;
                Dogrula(g[1].Value == s.Id && g[2].Value == skilKimligi[(int)s.Skil.Tur], "classes kimlik/skil " + s.Id);
                Dogrula(int.Parse(g[3].Value) == s.PolenFiyati && g[4].Value == (s.TesteAcik ? "true" : "false"), "classes kilit " + s.Id);
            }
        }

        private static void SinifKilidiTesteAcikVePolenleHazirTesti()
        {
            var kayit = new KaliciKayit();
            foreach (SinifTanimi s in Siniflar.Tumu)
            {
                Dogrula(kayit.SilahAcikMi(s.Silah) && kayit.SilahSec(s.Silah) && kayit.SeciliSilah == s.Silah, s.Ad + " ilk testte acik olmali");
                Dogrula(KaliciKayit.Oku(kayit.Yaz()).SeciliSilah == s.Silah, s.Ad + " secimi kalici olmali");
                var sim = new DalgaSavasSimulasyonu();
                sim.Baslat(kayit.SeciliSilah);
                Dogrula(sim.AktifSkil == s.Skil, s.Ad + " kosuda kendi skilini tasimali");
            }
            Dogrula(kayit.Polen == 0, "Acik sinif Polen harcamamali");
            var kilitli = new SinifTanimi(SilahTuru.IsikEldiveni, "x", "x", "x", 420, false);
            Dogrula(kilitli.GecerliFiyat == 420 && Siniflar.Tumu[3].GecerliFiyat == 0, "Test acikligi kalkinca Polen fiyati gecerli olmali");
        }

        private static void SinifSaldiriTemposuTesti()
        {
            var tempo = new (SilahTuru silah, DalgaOlayTuru olay, float periyot)[]
            {
                (SilahTuru.IgneTufegi, DalgaOlayTuru.AtesEdildi, 0.4f), (SilahTuru.KokCekici, DalgaOlayTuru.CekicHazirlandi, 0.85f),
                (SilahTuru.TohumAsasi, DalgaOlayTuru.KureFirlatildi, 0.9f), (SilahTuru.IsikEldiveni, DalgaOlayTuru.YumrukAtildi, 0.3f)
            };
            foreach (var t in tempo)
            {
                DalgaSavasSimulasyonu sim = FenerSahnesi(t.silah);
                Hedef(sim, 9001, 0f, 1.6f, DusmanTuru.Tokmak).Hiz = 0f;
                sim.Dusmanlar.Find(d => d.Id == 9001).SaldiriSoguma = 100f;
                var olaylar = new List<DalgaOlayi>();
                Kostur(sim, 6f, olaylar);
                float beklenen = 6f / t.periyot;
                Dogrula(Math.Abs(Say(olaylar, t.olay) - beklenen) <= beklenen * 0.1f + 1f, t.silah + " tempo: " + Say(olaylar, t.olay) + " / " + beklenen);
            }
        }

        private static void AsaKuresiSekerVeYavaslatirTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.TohumAsasi);
            DusmanVarligi ilk = Hedef(sim, 9001, 0f, 3f), ikinci = Hedef(sim, 9002, 0f, 5f), ucuncu = Hedef(sim, 9003, 0f, 7f), uzak = Hedef(sim, 9004, 0f, 11.5f);
            foreach (DusmanVarligi d in new[] { ilk, ikinci, ucuncu, uzak }) d.Hiz = 1f;
            var olaylar = new List<DalgaOlayi>();
            Kostur(sim, 0.1f, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.KureFirlatildi) == 1 && sim.Kureler.Count == 1 && ilk.Can == ilk.MaxCan, "Kure ucarken hasar vermemeli");
            Kostur(sim, 0.6f, olaylar);
            Dogrula(Hasarlar(olaylar, ilk).Count == 1 && Hasarlar(olaylar, ilk)[0] == 20, "Ilk hedef 20 almali");
            Dogrula(Hasarlar(olaylar, ikinci).Count == 1 && Hasarlar(olaylar, ikinci)[0] == 14, "Ilk sekme %70 guc");
            Dogrula(Hasarlar(olaylar, ucuncu).Count == 1 && Hasarlar(olaylar, ucuncu)[0] == 10, "Ikinci sekme %49 guc");
            Dogrula(uzak.Can == uzak.MaxCan && sim.Kureler.Count == 0, "Iki sekmeden sonra kure sonmeli");
            Yakin(sim.YavaslatmaCarpani(ucuncu), 0.8f, 0.001f, "Vurulan yavaslamali");
            Yakin(sim.YavaslatmaCarpani(uzak), 1f, 0.001f, "Vurulmayan yavaslamamali");
            sim.SaldiriKapali = true;
            Kostur(sim, 1.3f);
            Yakin(sim.YavaslatmaCarpani(ucuncu), 1f, 0.001f, "Yavaslatma gecici olmali");
        }

        private static void AsaKuresiOlenHedeftenYeniHedefeGecerTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.TohumAsasi);
            DusmanVarligi ilk = Hedef(sim, 9001, 0f, 4f), komsu = Hedef(sim, 9002, 0f, 5.5f);
            Kostur(sim, 0.1f);
            ilk.Hayatta = false;
            sim.SaldiriKapali = true;
            Kostur(sim, 0.5f);
            Dogrula(komsu.MaxCan - komsu.Can == 20, "Hedefi olen kure komsuya tam gucle vurmali: " + (komsu.MaxCan - komsu.Can));
        }

        private static void EldivenUcuncuYumrukIterTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.IsikEldiveni);
            DusmanVarligi yakin = Hedef(sim, 9001, 0f, 1.4f), yan = Hedef(sim, 9002, 25f, 1.7f), arka = Hedef(sim, 9003, 180f, 1.9f);
            foreach (DusmanVarligi d in new[] { yakin, yan, arka }) { d.Hiz = 1f; d.SersemKalan = 100f; }
            var olaylar = new List<DalgaOlayi>();
            Kostur(sim, 0.5f, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.YumrukAtildi) == 2 && yakin.MaxCan - yakin.Can == 20 && yan.Can == yan.MaxCan, "Ilk iki yumruk tek hedefe 10 vurmali");
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.YumrukAtildi && o.Kritik), "Ilk iki yumruk itici olmamali");
            float once = SimVektor2.Mesafe(yakin.Konum, sim.OyuncuKonum);
            sim.Dusmanlar.FindAll(d => d.Id >= 9000).ForEach(d => d.ItmeKalan = 0f);
            Kostur(sim, 0.15f, olaylar);
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.YumrukAtildi && o.Kritik && o.Deger == 3).Count == 1, "Ucuncu yumruk itici olmali");
            Dogrula(yakin.MaxCan - yakin.Can == 42 && yan.MaxCan - yan.Can == 22, "Ucuncu yumruk yaydaki herkese 22 vurmali");
            Kostur(sim, 0.12f, olaylar);
            Dogrula(SimVektor2.Mesafe(yakin.Konum, sim.OyuncuKonum) - once > 1f, "Ucuncu yumruk 1 birimden fazla itmeli");
            Dogrula(arka.Can == arka.MaxCan, "Koni disi zarar gormemeli");
        }

        private static void SinifSkilleriVeBeklemeleriTesti()
        {
            var beklenen = new (SilahTuru silah, SkilTuru skil, float bekleme)[]
            {
                (SilahTuru.IgneTufegi, SkilTuru.FenerParlamasi, 9f), (SilahTuru.KokCekici, SkilTuru.KokSarsintisi, 8f),
                (SilahTuru.TohumAsasi, SkilTuru.IsikKapani, 10f), (SilahTuru.IsikEldiveni, SkilTuru.ParlakHucum, 7f)
            };
            foreach (var b in beklenen)
            {
                DalgaSavasSimulasyonu sim = SkilSahnesi(b.silah);
                Dogrula(sim.AktifSkil.Tur == b.skil, b.silah + " skili");
                Dogrula(sim.SkilKullan() && !sim.SkilKullan(), b.skil + " bir kez kabul edilmeli");
                var olaylar = new List<DalgaOlayi>();
                Kostur(sim, b.bekleme - 0.1f, olaylar);
                Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.SkilKullanildi && o.HedefId == (int)b.skil).Count == 1, b.skil + " tek olay");
                Dogrula(!sim.SkilHazir && !sim.SkilKullan(), b.skil + " bekleme bitmeden reddedilmeli");
                Kostur(sim, 0.2f);
                Dogrula(sim.SkilHazir && sim.SkilKullan(), b.skil + " " + b.bekleme + " sn sonra hazir olmali");
            }
        }

        private static void SarsintiCevreyiVururVeSavururTesti()
        {
            DalgaSavasSimulasyonu sim = SkilSahnesi(SilahTuru.KokCekici);
            DusmanVarligi on = Hedef(sim, 9001, 0f, 2f), arka = Hedef(sim, 9002, 180f, 3f), dis = Hedef(sim, 9003, 90f, 4.6f), boss = Hedef(sim, 9004, -90f, 3f, DusmanTuru.Tokmak);
            foreach (DusmanVarligi d in new[] { on, arka, dis, boss }) { d.Hiz = 1f; d.SersemKalan = 100f; }
            DusmanVarligi hazir = Hedef(sim, 9005, 135f, 3f, DusmanTuru.Kosucu);
            hazir.SaldiriHazirliyor = hazir.HucumHazirligi = true;
            hazir.UyariSuresi = hazir.UyariKalan = 5f;
            sim.SkilKullan();
            Kostur(sim, Adimlik);
            foreach (DusmanVarligi d in new[] { on, arka, boss, hazir }) Dogrula(d.MaxCan - d.Can == 40, d.Id + " 360 derece 40 hasar almali");
            Dogrula(dis.Can == dis.MaxCan, "Yaricap disi etkilenmemeli");
            Dogrula(!hazir.SaldiriHazirliyor && !hazir.HucumHazirligi, "Sarsinti hamleyi bozmali");
            Kostur(sim, 0.2f);
            Yakin(SimVektor2.Mesafe(on.Konum, sim.OyuncuKonum), 4.4f, 0.15f, "Kucukler geri savrulmali");
            Yakin(SimVektor2.Mesafe(arka.Konum, sim.OyuncuKonum), 5.4f, 0.15f, "Arkadakiler de savrulmali");
            Dogrula(SimVektor2.Mesafe(boss.Konum, sim.OyuncuKonum) < 3.6f, "Boss az itilmeli");
            Dogrula(on.MaxCan - on.Can == 40, "Sarsinti tek vurmali");
        }

        private static void KapanYerindeTutarVeDortKezVururTesti()
        {
            DalgaSavasSimulasyonu sim = SkilSahnesi(SilahTuru.TohumAsasi);
            DusmanVarligi ic = Hedef(sim, 9001, 10f, 5f), dis = Hedef(sim, 9002, 90f, 5f), kosucu = Hedef(sim, 9003, -15f, 4f, DusmanTuru.Kosucu);
            ic.Hiz = dis.Hiz = kosucu.Hiz = 2f;
            var olaylar = new List<DalgaOlayi>();
            sim.SkilKullan();
            // Kapan, basıldığı adımın sonunda kurulur; yer o andan ölçülür.
            Kostur(sim, Adimlik, olaylar);
            SimVektor2 icYer = ic.Konum, disYer = dis.Konum, kosucuYer = kosucu.Konum;
            Kostur(sim, 1.9f, olaylar);
            Dogrula(sim.KapanAcik, "Kapan 2 sn surmeli");
            Dogrula(SimVektor2.Mesafe(ic.Konum, icYer) < 0.01f && SimVektor2.Mesafe(kosucu.Konum, kosucuYer) < 0.01f, "Konidekiler yerinde tutulmali " + SimVektor2.Mesafe(ic.Konum, icYer) + " / " + SimVektor2.Mesafe(kosucu.Konum, kosucuYer));
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.KosucuUyariBasladi && o.HedefId == 9003), "Tutulan Kosucu hamle yapamamali");
            Dogrula(SimVektor2.Mesafe(dis.Konum, disYer) > 1f && dis.Can == dis.MaxCan, "Koni disi etkilenmemeli");
            Kostur(sim, 0.6f, olaylar);
            Dogrula(!sim.KapanAcik && Hasarlar(olaylar, ic).Count == 4 && ic.MaxCan - ic.Can == 40, "Kapan tam dort kez 10 vurmali: " + Hasarlar(olaylar, ic).Count);
            Dogrula(SimVektor2.Mesafe(ic.Konum, icYer) > 0.3f, "Kapan bitince yurumeli");

            // Kapan atıldığı yerde kalır: Mira dönse de içerideki tutulur.
            sim = SkilSahnesi(SilahTuru.TohumAsasi);
            ic = Hedef(sim, 9001, 0f, 5f);
            ic.Hiz = 2f;
            sim.SkilKullan();
            Kostur(sim, Adimlik);
            icYer = ic.Konum;
            Kostur(sim, 1f, null, Yuru(SimVektor2.Ileri * -1f));
            Dogrula(!sim.KonideMi(ic.Konum, ic.Yaricap) && SimVektor2.Mesafe(ic.Konum, icYer) < 0.01f, "Kapan fenerle birlikte donmemeli");
        }

        private static void KapanBossuTutmazTesti()
        {
            DalgaSavasSimulasyonu sim = SkilSahnesi(SilahTuru.TohumAsasi);
            DusmanVarligi boss = Hedef(sim, 9001, 0f, 6.5f, DusmanTuru.Tokmak);
            sim.SkilKullan();
            Kostur(sim, 0.2f);
            Dogrula(boss.KokKalan <= 0f && boss.MaxCan - boss.Can == 10, "Boss hasar almali ama tutulmamali");
        }

        private static void HucumYoluEzerVeSersemletirTesti()
        {
            DalgaSavasSimulasyonu sim = SkilSahnesi(SilahTuru.IsikEldiveni);
            DusmanVarligi yolda = Hedef(sim, 9001, 0f, 2f), sonda = Hedef(sim, 9002, 0f, 4.5f), yanda = Hedef(sim, 9003, 90f, 2.5f), boss = Hedef(sim, 9004, 12f, 3f, DusmanTuru.Tokmak);
            foreach (DusmanVarligi d in new[] { yolda, sonda, yanda, boss }) { d.Hiz = 0f; d.SaldiriSoguma = 100f; }
            SimVektor2 bas = sim.OyuncuKonum;
            int can = sim.OyuncuCan;
            sim.SkilKullan();
            // Joystick yana basılıyken bile hücum fener yönünde biter.
            Kostur(sim, Adimlik);
            Kostur(sim, 0.23f, null, Yuru(new SimVektor2(1f, 0f)));
            SimVektor2 yol = sim.OyuncuKonum - bas;
            Yakin(yol.Y, Skiller.HucumMesafesi, 0.02f, "Hucum mesafesi");
            Dogrula(Math.Abs(yol.X) < 0.15f, "Hucum fener yonunde duz gitmeli: " + yol.X);
            Dogrula(yolda.MaxCan - yolda.Can == 24 && sonda.MaxCan - sonda.Can == 24 && boss.MaxCan - boss.Can == 24, "Yoldakiler bir kez 24 almali");
            Dogrula(yolda.SersemKalan > 0.7f && boss.SersemKalan <= 0f, "Yoldaki sersemlemeli, boss sersemlememeli");
            Dogrula(yanda.Can == yanda.MaxCan, "Yandaki etkilenmemeli");
            Dogrula(sim.OyuncuCan == can, "Hucum sirasinda ezilen dusman hasar vermemeli");
            Kostur(sim, 0.3f);
            Dogrula(!sim.HucumSuruyor && SimVektor2.Mesafe(sim.OyuncuKonum, bas + SimVektor2.Ileri * Skiller.HucumMesafesi) < 0.2f, "Hucum bitince Mira durmali");
        }

        private static void HucumEngeldeDururTesti()
        {
            SektorHaritasi harita = AcikHarita();
            harita.Engeller = new[] { ArenaEngeli.Daire(harita.Baslangic + SimVektor2.Ileri * 2.5f, 0.6f) };
            var sim = new DalgaSavasSimulasyonu { Harita = harita, FenerKisiti = true, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IsikEldiveni);
            SimVektor2 bas = sim.OyuncuKonum;
            sim.SkilKullan();
            Kostur(sim, 0.5f);
            float yol = SimVektor2.Mesafe(sim.OyuncuKonum, bas);
            Dogrula(yol > 1.2f && yol < 1.6f, "Hucum engelin onunde durmali: " + yol);

            // Dar arenada sınırdan dışarı taşmaz.
            sim = new DalgaSavasSimulasyonu { Harita = AcikHarita(3f), FenerKisiti = true, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IsikEldiveni);
            sim.SkilKullan();
            Kostur(sim, 0.5f);
            Dogrula(sim.OyuncuKonum.Y <= 3f && !sim.HucumSuruyor, "Hucum arenadan cikmamali: " + sim.OyuncuKonum.Y);
        }

        private static void HucumKalkaniSureliVeSinirliTesti()
        {
            DalgaSavasSimulasyonu sim = SkilSahnesi(SilahTuru.IsikEldiveni);
            sim.SkilKullan();
            Kostur(sim, 0.1f);
            Dogrula(sim.Kalkan == 15 && sim.GeciciKalkan == 15, "Hucum 15 kalkan vermeli");
            Kostur(sim, 1.8f);
            Dogrula(sim.Kalkan == 15, "Kalkan 2 sn surmeli");
            Kostur(sim, 0.2f);
            Dogrula(sim.Kalkan == 0, "Kalkan suresi dolunca silinmeli");

            // Yaprak Zırh 10 + hücum 15 = sınır 25; süre dolunca yalnız hücum payı gider.
            sim = SkilSahnesi(SilahTuru.IsikEldiveni);
            Sec(sim, "K1", "K2");
            Kostur(sim, 0.1f);
            Dogrula(sim.Kalkan == 10, "Yaprak Zirh 10 vermeli: " + sim.Kalkan);
            sim.SkilKullan();
            Kostur(sim, 0.1f);
            Dogrula(sim.Kalkan == DalgaSavasSimulasyonu.KalkanSiniri, "Toplam kalkan 25 olmali: " + sim.Kalkan);
            Kostur(sim, 2.1f);
            Dogrula(sim.Kalkan == 10, "Kalici pay korunmali: " + sim.Kalkan);
        }

        private static void YeniSilahlarKasayiAteslerTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni })
            {
                var yer = new SimVektor2(0f, 0f);
                var sim = new DalgaSavasSimulasyonu { Harita = KasaliHarita(yer), FenerKisiti = true };
                sim.Baslat(silah);
                SimVektor2 ara = yer - sim.OyuncuKonum;
                for (int i = 0; i < 200 && SimVektor2.Mesafe(sim.OyuncuKonum, yer) > 1.6f; i++) Kostur(sim, Adimlik, null, Yuru(ara.Normalize()));
                Dogrula(sim.OncelikVer(yer), silah + " kasayi secebilmeli");
                Kostur(sim, 0.5f);
                Dogrula(sim.Kasalar[0].Durum != KasaDurumu.Hazir, silah + " aydinlik kasayi ateslemeli");
            }
        }
    }
}

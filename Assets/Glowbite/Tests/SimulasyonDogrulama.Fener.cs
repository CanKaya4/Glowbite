using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Fener konisi kısıtı ve aktif skil (Fener Parlaması).
    public static partial class SimulasyonDogrulama
    {
        private static readonly SilahTuru[] TumSilahlar = { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumYayi, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni };

        private static void FenerTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("FenerVerisiUyumTesti", () => FenerVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("FenerKisitiKapaliykenArkayaVurulurTesti", FenerKisitiKapaliykenArkayaVurulurTesti, ref gecen);
            Calistir("FenerDisindakiHedefeSaldirilmazTesti", FenerDisindakiHedefeSaldirilmazTesti, ref gecen);
            Calistir("FenerAcilTemastaArkayaVurulurTesti", FenerAcilTemastaArkayaVurulurTesti, ref gecen);
            Calistir("FenerKoniSiniriTesti", FenerKoniSiniriTesti, ref gecen);
            Calistir("FenerHareketYonuneAkiciDonerTesti", FenerHareketYonuneAkiciDonerTesti, ref gecen);
            Calistir("FenerCekicYayiKaranligaTasmazTesti", FenerCekicYayiKaranligaTasmazTesti, ref gecen);
            Calistir("FenerHilalTamTuruArkayiVururTesti", FenerHilalTamTuruArkayiVururTesti, ref gecen);
            Calistir("FenerPirpiriVeSekmeyiKisitlamazTesti", FenerPirpiriVeSekmeyiKisitlamazTesti, ref gecen);
            Calistir("FenerKaranliktakiKasayaAtesEtmezTesti", FenerKaranliktakiKasayaAtesEtmezTesti, ref gecen);
            Calistir("ParlamaGenisletirSersemletirVeTekVururTesti", ParlamaGenisletirSersemletirVeTekVururTesti, ref gecen);
            Calistir("ParlamaBossuSersemletmezTesti", ParlamaBossuSersemletmezTesti, ref gecen);
            Calistir("SkilBeklemesiTesti", SkilBeklemesiTesti, ref gecen);
        }

        private static DalgaSavasSimulasyonu FenerSahnesi(SilahTuru silah, bool kisit = true)
        {
            var sim = new DalgaSavasSimulasyonu { Harita = AcikHarita(), FenerKisiti = kisit };
            sim.Baslat(silah);
            return sim;
        }

        /// <summary>Mira'ya göre açı (0 = fener yönü, saat yönü) ve uzaklıkta duran hedef.</summary>
        private static DusmanVarligi Hedef(DalgaSavasSimulasyonu sim, int id, float derece, float uzaklik, DusmanTuru tur = DusmanTuru.Bit)
        {
            double r = derece * Math.PI / 180.0;
            DusmanVarligi d = Ekle(sim, id, tur, sim.OyuncuKonum + new SimVektor2((float)Math.Sin(r), (float)Math.Cos(r)) * uzaklik, 5000);
            d.Yaricap = 0.3f;
            return d;
        }

        private static void Kostur(DalgaSavasSimulasyonu sim, float saniye, List<DalgaOlayi> olaylar = null, HareketNiyeti niyet = default)
        {
            for (int i = 0; i < (int)Math.Round(saniye / Adimlik); i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x.Id < 9000) x.Hayatta = false;
                sim.Adim(Adimlik, niyet, olaylar);
            }
        }

        private static void FenerVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            SkilTanimi p = Skiller.FenerParlamasi;
            var beklenen = new Dictionary<string, float>
            {
                { "lantern.arc", s.FenerAci }, { "lantern.range", s.FenerMenzil }, { "lantern.closeRange", s.FenerYakinTemas }, { "lantern.turnDegrees", s.FenerDonusDerece },
                { "lanternFlash.cooldown", p.Bekleme }, { "lanternFlash.seconds", p.Sure }, { "lanternFlash.damage", p.Hasar }, { "lanternFlash.stunSeconds", p.Sersem }, { "lanternFlash.arc", s.FenerGenisAci }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] a = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + a[0] + "\"\\s*:\\s*\\{[^}]*\"" + a[1] + "\"\\s*:\\s*([0-9.]+)", kv.Key), 0.001f, kv.Key);
            }
            Dogrula(!new DalgaSavasSimulasyonu().FenerKisiti, "Fener kisiti varsayilan olarak kapali olmali");
            foreach (SilahTuru silah in TumSilahlar) Dogrula(Skiller.SilahSkili(silah) != null, silah + " icin skil tanimli olmali");
        }

        private static void FenerKisitiKapaliykenArkayaVurulurTesti()
        {
            foreach (SilahTuru silah in TumSilahlar)
            {
                DalgaSavasSimulasyonu sim = FenerSahnesi(silah, false);
                DusmanVarligi arka = Hedef(sim, 9001, 180f, 2f);
                Kostur(sim, 2f);
                Dogrula(arka.Can < arka.MaxCan, silah + " kisit kapaliyken arkaya vurmali");
            }
        }

        private static void FenerDisindakiHedefeSaldirilmazTesti()
        {
            foreach (SilahTuru silah in TumSilahlar)
            {
                DalgaSavasSimulasyonu sim = FenerSahnesi(silah);
                Sec(sim, "N1", "N2", "N4", "M1");
                DusmanVarligi yan = Hedef(sim, 9001, 90f, 2f), arka = Hedef(sim, 9002, 180f, 2f);
                var olaylar = new List<DalgaOlayi>();
                Kostur(sim, 3f, olaylar);
                Dogrula(yan.Can == yan.MaxCan && arka.Can == arka.MaxCan, silah + " karanliktaki dusmana vurmamali");
                Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.AtesEdildi || o.Tur == DalgaOlayTuru.CekicHazirlandi || o.Tur == DalgaOlayTuru.TohumOkuAtildi ||
                    o.Tur == DalgaOlayTuru.KureFirlatildi || o.Tur == DalgaOlayTuru.YumrukAtildi || o.Tur == DalgaOlayTuru.EkIgneAtildi || o.Tur == DalgaOlayTuru.YayBicagiSavruldu), silah + " karanlikta saldiri baslatmamali");

                DusmanVarligi on = Hedef(sim, 9003, 20f, 2f);
                Kostur(sim, 2f);
                Dogrula(on.Can < on.MaxCan, silah + " konideki dusmana vurmali");
                Dogrula(yan.Can == yan.MaxCan && arka.Can == arka.MaxCan, silah + " konideki hedefe vururken karanlik zarar gormemeli");
            }
        }

        private static void FenerAcilTemastaArkayaVurulurTesti()
        {
            foreach (SilahTuru silah in TumSilahlar)
            {
                DalgaSavasSimulasyonu sim = FenerSahnesi(silah);
                DusmanVarligi arka = Hedef(sim, 9001, 180f, sim.Sabitler.FenerYakinTemas + 0.2f);
                Kostur(sim, 2f);
                Dogrula(arka.Can < arka.MaxCan, silah + " acil temastaki dusmana karanlikta da vurmali");
                Dogrula(SimVektor2.Nokta(sim.FenerYon, SimVektor2.Ileri) > 0.999f, "Acil vurus feneri cevirmemeli");
            }
        }

        private static void FenerKoniSiniriTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.IgneTufegi);
            SimVektor2 Nokta(float derece, float uzaklik)
            {
                double r = derece * Math.PI / 180.0;
                return sim.OyuncuKonum + new SimVektor2((float)Math.Sin(r), (float)Math.Cos(r)) * uzaklik;
            }
            float yari = sim.FenerAcisi * 0.5f;
            foreach (float yan in new[] { -1f, 1f })
            {
                Dogrula(sim.KonideMi(Nokta(yan * (yari - 1f), 5f)), "Kenarin ici aydinlik olmali");
                Dogrula(!sim.KonideMi(Nokta(yan * (yari + 1f), 5f)), "Kenarin disi karanlik olmali");
                Dogrula(sim.KonideMi(Nokta(yan * (yari + 3f), 5f), 0.3f), "Govdesi isiga degen dusman aydinlik sayilmali");
                Dogrula(!sim.KonideMi(Nokta(yan * (yari + 5f), 5f), 0.3f), "Govdesi isiga degmeyen dusman karanlikta kalmali");
            }
            Dogrula(sim.KonideMi(Nokta(0f, sim.FenerMenzili - 0.1f)) && !sim.KonideMi(Nokta(0f, sim.FenerMenzili + 0.1f)), "Koni menzilde bitmeli");
        }

        private static void FenerHareketYonuneAkiciDonerTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.KokCekici);
            Kostur(sim, 0.2f, null, Yuru(SimVektor2.Ileri));
            Yakin(SimVektor2.Nokta(sim.FenerYon, SimVektor2.Ileri), 1f, 0.001f, "Fener ileri bakmali");

            // Tam geri dönüş: hiçbir karede sıçrama yok, süre dönüş hızına eşit.
            double enCok = sim.Sabitler.FenerDonusDerece * Adimlik + 0.05;
            int adim = 0;
            while (SimVektor2.Nokta(sim.FenerYon, SimVektor2.Ileri * -1f) < 0.9999f && adim < 120)
            {
                SimVektor2 once = sim.FenerYon;
                Kostur(sim, Adimlik, null, Yuru(SimVektor2.Ileri * -1f));
                double aci = Math.Acos(Math.Min(1.0, SimVektor2.Nokta(once, sim.FenerYon))) * 180.0 / Math.PI;
                Dogrula(aci <= enCok, "Fener kare basina siniri asmamali: " + aci);
                adim++;
            }
            Yakin(adim * Adimlik, 180f / sim.Sabitler.FenerDonusDerece, 0.04f, "Geri donus suresi");

            Kostur(sim, 0.5f);
            Dogrula(SimVektor2.Nokta(sim.FenerYon, SimVektor2.Ileri * -1f) > 0.999f, "Dururken fener son yonunu korumali");
            Dogrula(SimVektor2.Nokta(sim.GovdeYonu, sim.FenerYon) > 0.999f, "Govde fenerle ayni yone bakmali");
            sim.Baslat(SilahTuru.KokCekici);
            Dogrula(SimVektor2.Nokta(sim.FenerYon, SimVektor2.Ileri) > 0.999f, "Yeni kosuda fener sifirlanmali");
        }

        private static void FenerCekicYayiKaranligaTasmazTesti()
        {
            foreach (bool kisit in new[] { false, true })
            {
                DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.KokCekici, kisit);
                DusmanVarligi on = Hedef(sim, 9001, 0f, 2f), yan = Hedef(sim, 9002, 60f, 2f);
                Kostur(sim, 1.5f);
                Dogrula(on.Can < on.MaxCan, "Konideki hedef vurulmali");
                Dogrula(yan.Can < yan.MaxCan == !kisit, "Cekic yayinin karanlikta kalan ucu yalniz kisit kapaliyken vurmali");
            }
        }

        private static void FenerHilalTamTuruArkayiVururTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.IgneTufegi);
            Sec(sim, "M1", "M2", "M3");
            Dogrula(sim.HilalAktif, "Uc M karti Hilal acmali");
            Hedef(sim, 9001, 0f, 2f);
            DusmanVarligi arka = Hedef(sim, 9002, 180f, 2.2f);
            for (int yay = 1; yay <= 3; yay++)
            {
                var olaylar = new List<DalgaOlayi>();
                int once = arka.Can;
                for (int i = 0; i < 200 && !olaylar.Exists(o => o.Tur == DalgaOlayTuru.YayBicagiSavruldu); i++) Kostur(sim, Adimlik, olaylar);
                Dogrula(arka.Can < once == (yay == 3), "Arkayi yalniz Hilal'in tam turu vurmali, yay " + yay);
            }
        }

        private static void FenerPirpiriVeSekmeyiKisitlamazTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.KokCekici);
            Sec(sim, "P1");
            DusmanVarligi arka = Hedef(sim, 9001, 180f, 3f);
            Kostur(sim, 3f);
            Dogrula(arka.Can < arka.MaxCan, "Pirpir karanliktaki dusmana saldirabilmeli");

            sim = FenerSahnesi(SilahTuru.IgneTufegi);
            Sec(sim, "N1", "N2", "N3");
            Hedef(sim, 9001, 30f, 3f);
            DusmanVarligi komsu = Hedef(sim, 9002, 70f, 3f);
            Kostur(sim, 2f);
            Dogrula(komsu.Can < komsu.MaxCan, "Aydinlik hedeften seken igne karanliga gecebilmeli");
        }

        private static void FenerKaranliktakiKasayaAtesEtmezTesti()
        {
            var yer = new SimVektor2(0f, -4f);
            var sim = new DalgaSavasSimulasyonu { Harita = KasaliHarita(yer), FenerKisiti = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(SimVektor2.Mesafe(sim.OyuncuKonum, yer) > 2f && !sim.KonideMi(yer, 0.5f), "Kasa karanlikta baslamali");
            Dogrula(sim.OncelikVer(yer), "Kasa secilebilmeli");
            Kostur(sim, 0.8f);
            Dogrula(sim.Kasalar[0].Durum == KasaDurumu.Hazir, "Karanliktaki kasaya ates edilmemeli");
            // Aşağı kısa bir adım feneri kasaya çevirir.
            Kostur(sim, 0.4f, null, Yuru(new SimVektor2(0f, -1f)));
            Dogrula(sim.Kasalar[0].Durum != KasaDurumu.Hazir, "Fener donunce kasa vurulmali");
        }

        private static void ParlamaGenisletirSersemletirVeTekVururTesti()
        {
            // Parlama artık yalnız Fener Tüfeği'nin skilidir; otomatik atış kapalı, hasar yalnız parlamadan gelir.
            DalgaSavasSimulasyonu sim = SkilSahnesi(SilahTuru.IgneTufegi);
            DusmanVarligi kenar = Hedef(sim, 9001, 60f, 5f), arka = Hedef(sim, 9002, 150f, 5f), hazir = Hedef(sim, 9003, 0f, 6f, DusmanTuru.Kosucu);
            hazir.SaldiriHazirliyor = hazir.HucumHazirligi = true;
            hazir.UyariSuresi = hazir.UyariKalan = 5f;
            Dogrula(!sim.KonideMi(kenar.Konum, kenar.Yaricap), "Kenar once karanlikta olmali");

            var olaylar = new List<DalgaOlayi>();
            Dogrula(sim.SkilKullan(), "Hazir skil kullanilabilmeli");
            Kostur(sim, Adimlik, olaylar);
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.SkilKullanildi).Count == 1, "Tek skil olayi olmali");
            Yakin(sim.FenerAcisi, sim.Sabitler.FenerGenisAci, 0.01f, "Parlamada koni genislemeli");
            int hasar = sim.AktifSkil.Hasar;
            Dogrula(kenar.MaxCan - kenar.Can == hasar && hazir.MaxCan - hazir.Can == hasar, "Genis konidekiler tek parlama hasari almali");
            Dogrula(kenar.SersemKalan > 1f && !hazir.SaldiriHazirliyor && !hazir.HucumHazirligi, "Parlama sersemletmeli ve hamleyi bozmali");
            Dogrula(arka.Can == arka.MaxCan && arka.SersemKalan <= 0f, "Koni disi etkilenmemeli");

            DusmanVarligi gec = Hedef(sim, 9004, -50f, 4f);
            Kostur(sim, sim.AktifSkil.Sure + 0.1f);
            Dogrula(gec.MaxCan - gec.Can == hasar, "Parlama surerken giren de bir kez vurulmali");
            Dogrula(kenar.MaxCan - kenar.Can == hasar, "Ayni parlama ikinci kez vurmamali");
            Yakin(sim.FenerAcisi, sim.Sabitler.FenerAci, 0.01f, "Parlama bitince koni daralmali");
        }

        private static void ParlamaBossuSersemletmezTesti()
        {
            DalgaSavasSimulasyonu sim = SkilSahnesi(SilahTuru.IgneTufegi);
            DusmanVarligi boss = Hedef(sim, 9001, 0f, 6f, DusmanTuru.Tokmak);
            sim.SkilKullan();
            Kostur(sim, 0.2f);
            Dogrula(boss.Can < boss.MaxCan && boss.SersemKalan <= 0f, "Boss hasar almali, sersemlememeli");
        }

        private static void SkilBeklemesiTesti()
        {
            DalgaSavasSimulasyonu sim = FenerSahnesi(SilahTuru.TohumYayi);
            sim.Duraklatildi = true;
            Dogrula(!sim.SkilKullan(), "Duraklatilmisken skil kullanilmamali");
            sim.Duraklatildi = false;
            Dogrula(sim.SkilKullan() && !sim.SkilKullan(), "Ayni kare icinde ikinci istek reddedilmeli");
            Kostur(sim, 1f);
            Dogrula(!sim.SkilHazir && !sim.SkilKullan(), "Bekleme surerken reddedilmeli");
            Yakin(sim.SkilBeklemeOrani, 1f - 1f / sim.AktifSkil.Bekleme, 0.01f, "Bekleme orani dogrusal dolmali");
            float kalan = sim.SkilBekleme;
            sim.ZorlaKartTeklifiAc();
            Kostur(sim, 1f);
            Dogrula(!sim.SkilKullan(), "Kart seciminde skil kullanilmamali");
            Yakin(sim.SkilBekleme, kalan, 0f, "Kart seciminde bekleme durmali");
            sim.KartSec(sim.SunulanKartlar[0].Id);
            Kostur(sim, kalan + 0.05f);
            Dogrula(sim.SkilHazir && sim.SkilBeklemeOrani <= 0f, "Bekleme bitince skil hazir olmali");
            sim.SkilKullan();
            Kostur(sim, 0.1f);
            sim.Baslat(SilahTuru.KokCekici);
            Dogrula(sim.SkilHazir && sim.SkilKalan <= 0f, "Yeni kosuda skil hazir baslamali");
        }
    }
}

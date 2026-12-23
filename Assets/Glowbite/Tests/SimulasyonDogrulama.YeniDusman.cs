using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Tüküren, Kazıcı ve Anaç.
    public static partial class SimulasyonDogrulama
    {
        private static void YeniDusmanTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("YeniDusmanVerisiUyumTesti", () => YeniDusmanVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("TukurenSonKonumaAtarTesti", TukurenSonKonumaAtarTesti, ref gecen);
            Calistir("TukurenAtislariUstUsteBinmezTesti", TukurenAtislariUstUsteBinmezTesti, ref gecen);
            Calistir("KaziciGomuluykenVurulamazTesti", KaziciGomuluykenVurulamazTesti, ref gecen);
            Calistir("KaziciKilitliHalkadanKacilirTesti", KaziciKilitliHalkadanKacilirTesti, ref gecen);
            Calistir("KaziciCikistaTekVurupBeklerTesti", KaziciCikistaTekVurupBeklerTesti, ref gecen);
            Calistir("AnacUcTitresimdenSonraIkiBitDogururTesti", AnacUcTitresimdenSonraIkiBitDogururTesti, ref gecen);
            Calistir("AnacYavrusuXpVePolenVermezTesti", AnacYavrusuXpVePolenVermezTesti, ref gecen);
        }

        // Gerçek doğuş değerleri: düşman kendi sektör dalgasından alınır.
        private static DusmanVarligi DalgadanAl(DusmanTuru tur)
        {
            int dalga = tur == DusmanTuru.Tukuren ? 6 : tur == DusmanTuru.Kazici ? 7 : 8;
            DalgaSavasSimulasyonu sim = SektorDalgasi(dalga);
            for (int i = 0; i < 60 * 60; i++)
            {
                DusmanVarligi d = sim.Dusmanlar.Find(x => x.Tur == tur && x.Hayatta);
                if (d != null) return d;
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, HareketNiyeti.Bos);
            }
            throw new InvalidOperationException($"{tur} {dalga}. dalgada dogmadi");
        }

        private static DalgaSavasSimulasyonu AcikSahne(DusmanVarligi d, SimVektor2 konum, SavasSabitleri s = null)
        {
            var sim = new DalgaSavasSimulasyonu(s) { Harita = AcikHarita() };
            sim.Baslat(SilahTuru.KokCekici);
            d.Id = 9001;
            d.Konum = konum;
            d.Can = d.MaxCan = 5000;
            d.SaldiriSoguma = 0f;
            sim.Dusmanlar.Add(d);
            return sim;
        }

        private static void YeniDusmanVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "spitter.contactDamage", s.TukurenTemasHasar }, { "spitter.dropDamage", s.TukurenHasar }, { "spitter.speed", s.TukurenHiz }, { "spitter.holdDistance", s.TukurenDurMesafe },
                { "spitter.range", s.TukurenMenzil }, { "spitter.warn", s.TukurenUyari }, { "spitter.flight", s.TukurenUcus }, { "spitter.dropRadius", s.TukurenDamlaYaricap },
                { "spitter.cooldown", s.TukurenSoguma }, { "spitter.firstDelay", s.TukurenIlkBekleme },
                { "burrower.damage", s.KaziciHasar }, { "burrower.speed", s.KaziciHiz }, { "burrower.undergroundSpeed", s.KaziciToprakAltiHiz }, { "burrower.lockDistance", s.KaziciKilitMesafe },
                { "burrower.maxUnderground", s.KaziciEnUzunGomulu }, { "burrower.warn", s.KaziciUyari }, { "burrower.ringRadius", s.KaziciHalkaYaricap }, { "burrower.emergeWait", s.KaziciBekleme }, { "burrower.firstDelay", s.KaziciIlkBekleme },
                { "broodmother.contactDamage", s.AnacTemasHasar }, { "broodmother.speed", s.AnacHiz }, { "broodmother.range", s.AnacMenzil }, { "broodmother.warn", s.AnacUyari }, { "broodmother.pulses", s.AnacTitresim },
                { "broodmother.brood", s.AnacYavru }, { "broodmother.maxAlive", s.AnacEnCokYavru }, { "broodmother.cooldown", s.AnacSoguma }, { "broodmother.firstDelay", s.AnacIlkBekleme }, { "broodmother.childWait", s.YavruBekleme },
                { "fairSpawn.hazardSpacing", s.TehlikeAraligi }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", kv.Key), 0.001f, kv.Key);
            }
            var turler = new[] { (DusmanTuru.Tukuren, "Tüküren", s.TukurenCan), (DusmanTuru.Kazici, "Kazıcı", s.KaziciCan), (DusmanTuru.Anac, "Anaç", s.AnacCan) };
            foreach ((DusmanTuru tur, string ad, int can) in turler)
            {
                Yakin(can, JsonSayiOku(json, "\"" + ad + "\"\\s*:\\s*\\{\\s*\"hp\"\\s*:\\s*([0-9.]+)", ad + ".hp"), 0f, ad + " can");
                DusmanVarligi d = DalgadanAl(tur);
                Dogrula(d.MaxCan == can, ad + " bolum carpansiz canla dogmali");
                Yakin(d.XpDegeri, JsonSayiOku(json, "\"" + ad + "\"\\s*:\\s*\\{[^}]*\"xp\"\\s*:\\s*([0-9.]+)", ad + ".xp"), 0f, ad + " xp");
            }
            Dogrula(s.TukurenUyari >= DalgaSavasSimulasyonu.MinUyariSuresi && s.TukurenUcus >= DalgaSavasSimulasyonu.MinUyariSuresi &&
                    s.KaziciUyari >= 1.1f && s.AnacUyari >= 3f && s.YavruBekleme >= DalgaSavasSimulasyonu.MinUyariSuresi, "Uyari sureleri yeterli olmali");
        }

        private static void TukurenSonKonumaAtarTesti()
        {
            foreach (bool kac in new[] { true, false })
            {
                DusmanVarligi d = DalgadanAl(DusmanTuru.Tukuren);
                DalgaSavasSimulasyonu sim = AcikSahne(d, new SimVektor2(0f, 5f));
                var olaylar = new List<DalgaOlayi>();
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                Dogrula(d.SaldiriHazirliyor && olaylar.Exists(o => o.Tur == DalgaOlayTuru.TukurenHazirlandi), "Tukuren hazirliga baslamali");
                Dogrula(DalgaSavasSimulasyonu.TehlikeDuzeyi(d) == 2, "Hazirlanan Tukuren igne onceligine girmeli");

                // Hazırlık boyunca yürü: hedef noktası son konumu izler.
                float hazirlik = Adimlik;
                while (d.SaldiriHazirliyor && hazirlik < 3f)
                {
                    Yalniz(sim, d);
                    sim.Adim(Adimlik, Yuru(new SimVektor2(1f, 0f)), olaylar);
                    hazirlik += Adimlik;
                }
                Yakin(hazirlik, 1f, 0.05f, "Hazirlik 1 sn");
                Dogrula(sim.Damlalar.Count == 1 && olaylar.Exists(o => o.Tur == DalgaOlayTuru.AsitFirlatildi), "Damla firlatilmali");
                SimVektor2 hedef = sim.Damlalar[0].Hedef;
                Yakin(SimVektor2.Mesafe(hedef, sim.OyuncuKonum), 0f, 0.01f, "Damla atis anindaki son konuma gitmeli");
                Dogrula(hedef.X > 3f, "Hedef ilk konumda kalmamali: " + hedef.X);
                Dogrula(DalgaSavasSimulasyonu.TehlikeDuzeyi(d) == 1, "Bosta Tukuren yine tehlikeli sayilmali");

                int can = sim.OyuncuCan;
                d.Hayatta = false; // atılmış damla yine düşer
                float ucus = 0f;
                while (sim.Damlalar.Count > 0 && ucus < 3f)
                {
                    Dogrula(sim.Damlalar[0].Hedef.Equals(hedef), "Kilitli hedef kaymamali");
                    Yalniz(sim, null);
                    sim.Adim(Adimlik, kac ? Yuru(new SimVektor2(1f, 0f)) : HareketNiyeti.Bos, olaylar);
                    ucus += Adimlik;
                }
                Yakin(ucus, 0.9f, 0.05f, "Kilitten dususe 0,9 sn");
                Dogrula(sim.OyuncuCan == (kac ? can : can - 10), $"Damla {(kac ? "kacani vurmamali" : "duranin canini 10 azaltmali")}: {sim.OyuncuCan}");
            }
        }

        private static void TukurenAtislariUstUsteBinmezTesti()
        {
            DusmanVarligi a = DalgadanAl(DusmanTuru.Tukuren), b = DalgadanAl(DusmanTuru.Tukuren);
            DalgaSavasSimulasyonu sim = AcikSahne(a, new SimVektor2(0f, 5f));
            b.Id = 9002; b.Konum = new SimVektor2(0f, -5f); b.Can = b.MaxCan = 5000; b.SaldiriSoguma = 0f;
            sim.Dusmanlar.Add(b);
            var olaylar = new List<DalgaOlayi>();
            var dususler = new List<float>();
            for (int i = 0; i < 60 * 8; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != a && x != b) x.Hayatta = false;
                olaylar.Clear();
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.AsitDustu)) dususler.Add(i * Adimlik);
            }
            Dogrula(dususler.Count >= 3, "Iki Tukuren de atmali: " + dususler.Count);
            for (int i = 1; i < dususler.Count; i++) Dogrula(dususler[i] - dususler[i - 1] >= 0.55f, "Damlalar ayni anda dusmemeli: " + (dususler[i] - dususler[i - 1]));
        }

        private static void KaziciGomuluykenVurulamazTesti()
        {
            DusmanVarligi d = DalgadanAl(DusmanTuru.Kazici);
            Dogrula(d.Gomulu, "Kazici toprak altinda dogmali");
            DalgaSavasSimulasyonu sim = AcikSahne(d, new SimVektor2(0f, 2f));
            d.SaldiriSoguma = 100f;
            var olaylar = new List<DalgaOlayi>();
            int can = sim.OyuncuCan;
            for (int i = 0; i < 180; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(d.Gomulu && d.Can == 5000 && sim.OyuncuCan == can, "Gomuluyken hasar alinmaz ve verilmez");
            Dogrula(!olaylar.Exists(o => o.HedefId == d.Id && o.Tur == DalgaOlayTuru.CekicHazirlandi), "Gomulu Kazici hedeflenmemeli");
            Dogrula(SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) < 0.5f, "Toprak altinda oyuncuya yaklasmali");
        }

        private static DusmanVarligi KaziciKilitle(out DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar)
        {
            var s = SavasSabitleri.Varsayilan();
            s.CekicItme = 0f;
            DusmanVarligi d = DalgadanAl(DusmanTuru.Kazici);
            sim = AcikSahne(d, new SimVektor2(0f, 1.2f), s);
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(d.Gomulu && d.SaldiriHazirliyor && olaylar.Exists(o => o.Tur == DalgaOlayTuru.KaziciKilitlendi), "Yakinda halka kilitlenmeli");
            Yakin(SimVektor2.Mesafe(d.HedefNokta, sim.OyuncuKonum), 0f, 0.01f, "Halka oyuncunun konumuna kurulmali");
            return d;
        }

        private static void KaziciKilitliHalkadanKacilirTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi d = KaziciKilitle(out DalgaSavasSimulasyonu sim, olaylar);
            SimVektor2 nokta = d.HedefNokta;
            int can = sim.OyuncuCan;
            float t = 0f;
            while (d.Gomulu && t < 3f)
            {
                Yalniz(sim, d);
                sim.Adim(Adimlik, Yuru(new SimVektor2(1f, 0f)), olaylar);
                t += Adimlik;
                Dogrula(d.HedefNokta.Equals(nokta), "Kilitlenen nokta oyuncuyu izlememeli");
            }
            Yakin(t, 1.1f, 0.05f, "Halka 1,1 sn gorunmeli");
            Dogrula(t >= 1.1f - 0.001f, "Halka 1,1 sn'den kisa olmamali: " + t);
            Yakin(SimVektor2.Mesafe(d.Konum, nokta), 0f, 0.01f, "Kilitli noktadan cikmali");
            Dogrula(sim.OyuncuCan == can, "Halkadan cikan oyuncu hasar almamali");
        }

        private static void KaziciCikistaTekVurupBeklerTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi d = KaziciKilitle(out DalgaSavasSimulasyonu sim, olaylar);
            int can = sim.OyuncuCan;
            for (int i = 0; i < 180 && d.Gomulu; i++) { olaylar.Clear(); Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(!d.Gomulu && olaylar.FindAll(o => o.Tur == DalgaOlayTuru.OyuncuHasarAldi).Count == 1, "Cikis karesinde tek hasar olmali");
            Dogrula(sim.OyuncuCan == can - 12, "Cikis 12 hasar vermeli: " + (can - sim.OyuncuCan));

            SimVektor2 yer = d.Konum;
            olaylar.Clear();
            // Koruma 0,65 sn'de biter; bekleme 1 sn olduğu için temas yine gelmez.
            for (int i = 0; i < 58; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.OyuncuHasarAldi), "1 sn beklemede temas hasari olmamali");
            Yakin(SimVektor2.Mesafe(d.Konum, yer), 0f, 0.001f, "Beklerken yurumemeli");
            for (int i = 0; i < 12; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.OyuncuHasarAldi), "Beklemeden sonra normal temas baslamali");
        }

        private static DusmanVarligi AnacDogurt(out DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar, out float sure)
        {
            DusmanVarligi ana = DalgadanAl(DusmanTuru.Anac);
            sim = AcikSahne(ana, new SimVektor2(0f, 8f));
            sure = 0f;
            while (!olaylar.Exists(o => o.Tur == DalgaOlayTuru.AnacDogurdu) && sure < 5f)
            {
                Yalniz(sim, ana);
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                sure += Adimlik;
            }
            return ana;
        }

        private static void AnacUcTitresimdenSonraIkiBitDogururTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi ana = AnacDogurt(out DalgaSavasSimulasyonu sim, olaylar, out float sure);
            List<DalgaOlayi> titresim = olaylar.FindAll(o => o.Tur == DalgaOlayTuru.AnacTitredi);
            Dogrula(titresim.Count == 3 && titresim[0].Deger == 1 && titresim[1].Deger == 2 && titresim[2].Deger == 3, "Uc ayri titresim: " + titresim.Count);
            Yakin(sure, 3f, 0.06f, "Dogum 3 sn hazirliktan sonra");
            List<DusmanVarligi> yavrular = sim.Dusmanlar.FindAll(x => x.AnaId == ana.Id);
            Dogrula(yavrular.Count == 2 && yavrular.TrueForAll(x => x.Tur == DusmanTuru.Bit && x.XpDegeri == 0 && x.ToparlanmaKalan > 0.7f), "Iki XP'siz Bit dogmali");

            // Yavrular öldürülmezse sahadaki sayı sınırı aşmaz.
            foreach (DusmanVarligi y in yavrular) { y.Hiz = 0f; y.TemasHasari = 0; y.Konum = new SimVektor2(10f, 10f); }
            for (int i = 0; i < 60 * 40; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar)
                {
                    if (x.AnaId == ana.Id) { x.Hiz = 0f; x.TemasHasari = 0; x.Konum = new SimVektor2(10f, 10f); }
                    else if (x != ana) x.Hayatta = false;
                }
                sim.Adim(Adimlik, HareketNiyeti.Bos);
            }
            int canli = sim.Dusmanlar.FindAll(x => x.Hayatta && x.AnaId == ana.Id).Count;
            Dogrula(canli == 4, "Ayni anda en cok 4 yavru: " + canli);
        }

        private static void AnacYavrusuXpVePolenVermezTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DusmanVarligi ana = AnacDogurt(out DalgaSavasSimulasyonu sim, olaylar, out _);
            int oldurulen = sim.OldurulenSayisi, xp = sim.Xp;
            List<DusmanVarligi> yavrular = sim.Dusmanlar.FindAll(x => x.AnaId == ana.Id);
            foreach (DusmanVarligi y in yavrular) { y.Hiz = 0f; y.TemasHasari = 0; y.Konum = new SimVektor2(0f, 1.4f); }
            for (int i = 0; i < 120; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != ana && x.AnaId != ana.Id) x.Hayatta = false;
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            }
            Dogrula(yavrular.Count == 2 && yavrular.TrueForAll(x => !x.Hayatta), "Yavrular silahla olmeli");
            Dogrula(sim.Kristaller.Count == 0 && sim.Xp == xp, "Yavru XP dusurmemeli");
            Dogrula(sim.OldurulenSayisi == oldurulen, "Yavru Polen sayacina girmemeli");
        }
    }
}

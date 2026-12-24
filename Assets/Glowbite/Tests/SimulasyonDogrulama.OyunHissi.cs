using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Keskin kontrol, yürüyüşten bağımsız nişan (kiting) ve böceklerin tür ritmi.
    public static partial class SimulasyonDogrulama
    {
        private static void OyunHissiTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("OyunHissiVerisiUyumTesti", () => OyunHissiVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("OrmanDalgaPlaniUyumTesti", () => OrmanDalgaPlaniUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("KeskinHareketTesti", KeskinHareketTesti, ref gecen);
            Calistir("KacarkenFenerTehdideKilitlenirTesti", KacarkenFenerTehdideKilitlenirTesti, ref gecen);
            Calistir("TehditYokkenFenerYuruyuseBakarTesti", TehditYokkenFenerYuruyuseBakarTesti, ref gecen);
            Calistir("NisanEnYakinaTitremedenGecerTesti", NisanEnYakinaTitremedenGecerTesti, ref gecen);
            Calistir("HucumKacisYonuneGiderTesti", HucumKacisYonuneGiderTesti, ref gecen);
            Calistir("EskiHaritadaKontrolDegismezTesti", EskiHaritadaKontrolDegismezTesti, ref gecen);
            Calistir("KosucuUzakDururGerilirAtilirTesti", KosucuUzakDururGerilirAtilirTesti, ref gecen);
            Calistir("KosucuIskalayincaCezalandirilirTesti", KosucuIskalayincaCezalandirilirTesti, ref gecen);
            Calistir("KosucularSiraylaAtilirTesti", KosucularSiraylaAtilirTesti, ref gecen);
            Calistir("TurSekmesiAyrisirTesti", TurSekmesiAyrisirTesti, ref gecen);
            Calistir("YuruyusRitmiAyrisirTesti", YuruyusRitmiAyrisirTesti, ref gecen);
            Calistir("TukurenUzakDururTesti", TukurenUzakDururTesti, ref gecen);
            Calistir("OrmanIlkDakikaCesitliTesti", OrmanIlkDakikaCesitliTesti, ref gecen);
        }

        private static DalgaSavasSimulasyonu HisSahnesi(SilahTuru silah = SilahTuru.IgneTufegi, bool acik = true, bool saldiri = false)
        {
            SektorHaritasi h = AcikHarita();
            h.AkilliSuru = h.BagimsizNisan = h.KeskinHareket = h.TurRitmi = acik;
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = !saldiri, FenerKisiti = true };
            sim.Baslat(silah);
            return sim;
        }

        private static void Yalniz(DalgaSavasSimulasyonu sim) { foreach (DusmanVarligi x in sim.Dusmanlar) if (x.Id < 9000) x.Hayatta = false; }

        private static void Ilerle(DalgaSavasSimulasyonu sim, int kare, HareketNiyeti niyet, List<DalgaOlayi> olaylar = null)
        {
            for (int i = 0; i < kare; i++) { Yalniz(sim); sim.Adim(Adimlik, niyet, olaylar); }
        }

        private static HareketNiyeti Yuru(SimVektor2 yon, float buyukluk) =>
            new HareketNiyeti(yon, buyukluk, true, false, SimVektor2.Sifir, SimVektor2.Sifir, SimVektor2.Sifir, 1f);

        private static float AciFarki(SimVektor2 a, SimVektor2 b) =>
            (float)(Math.Acos(Math.Max(-1.0, Math.Min(1.0, SimVektor2.Nokta(a.Normalize(), b.Normalize())))) * 180.0 / Math.PI);

        private static void OyunHissiVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "sharpControl.riseSeconds", s.KalkisSuresi }, { "sharpControl.fullSpeedStick", s.TamHizPayi },
                { "freeAim.releaseRange", s.NisanBirakma }, { "freeAim.switchMargin", s.NisanDegistirmePayi }, { "freeAim.holdSeconds", s.NisanSadakat },
                { "freeAim.idleWait", s.NisanBosBekleme }, { "freeAim.turnDegrees", s.NisanDonusDerece }, { "freeAim.ease", s.NisanYumusama },
                { "rhythm.bitSpeed", s.BitRitimHiz }, { "rhythm.bitLow", s.BitRitimAlt }, { "rhythm.bitRate", s.BitRitimSiklik }, { "rhythm.bitFlank", s.BitYanAci },
                { "rhythm.bitPack", s.BitGrup }, { "rhythm.lightRecoil", s.HafifSekme }, { "rhythm.burrowerSpeed", s.KaziciRitimHiz },
                { "rhythm.runnerHold", s.KosucuTutma }, { "rhythm.runnerHoldBand", s.KosucuTutmaPayi }, { "rhythm.runnerWarn", s.KosucuRitimUyari },
                { "rhythm.runnerLungeSpeed", s.KosucuRitimHamleHizi }, { "rhythm.runnerMissWait", s.KosucuBosKalma }, { "rhythm.runnerSpacing", s.KosucuAraligi },
                { "rhythm.spitterRetreat", s.TukurenKacmaMesafe }, { "rhythm.shellSpeed", s.KabukRitimHiz }, { "rhythm.shellLow", s.KabukRitimAlt },
                { "rhythm.shellRate", s.KabukRitimSiklik }, { "rhythm.shellRecoil", s.KabukSekmePayi }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", p[1]), 0.0001f, kv.Key);
            }
            Dogrula(s.KalkisSuresi >= 0.04f && s.KalkisSuresi <= 0.06f, "Kalkis 0,04-0,06 sn olmali");
            Dogrula(s.OyuncuHiz * s.KosucuRitimUyari > s.OyuncuYaricap + s.KosucuHamleYariGenislik, "Kisa uyari yana kacmaya yetmeli");
        }

        private static void OrmanDalgaPlaniUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "orman_gecidi.json");
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            Dogrula(h.DalgaPlani.Length == 3 && SektorHaritasi.FideTezgahi().DalgaPlani.Length == 0, "Yalniz Orman'in ilk uc dalgasi planli olmali");
            for (int i = 0; i < h.DalgaPlani.Length; i++) DiziEsit(SayiDizisi(json, "wave" + (i + 1)), new List<float>(h.DalgaPlani[i]), "wave" + (i + 1));
        }

        private static void KeskinHareketTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            float t = 0f, tam = sim.Sabitler.OyuncuHiz;
            while (sim.OyuncuHiz.Uzunluk < tam - 0.001f && t < 1f) { Ilerle(sim, 1, Yuru(new SimVektor2(1f, 0f))); t += Adimlik; }
            Dogrula(t >= 0.03f && t <= 0.067f, $"Tam hiza 0,04-0,06 sn icinde cikmali: {t:0.000}");
            Ilerle(sim, 1, Yuru(new SimVektor2(-1f, 0f)));
            Yakin(sim.OyuncuHiz.X, -tam, 0.001f, "Yon degisimi hiz kaybettirmemeli");
            Ilerle(sim, 1, HareketNiyeti.Bos);
            SimVektor2 durdu = sim.OyuncuKonum;
            Ilerle(sim, 10, HareketNiyeti.Bos);
            Dogrula(sim.OyuncuHiz.Uzunluk == 0f && sim.OyuncuKonum.Equals(durdu), "Parmak kalkinca kaymadan durmali");
        }

        private static void KacarkenFenerTehdideKilitlenirTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi(saldiri: true);
            DusmanVarligi d = Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(0f, 3f), 5000);
            var olaylar = new List<DalgaOlayi>();
            Ilerle(sim, 24, Yuru(new SimVektor2(0f, -1f)), olaylar);
            Dogrula(sim.NisanHedefi == d, "En yakin tehdit hedef olmali");
            Dogrula(AciFarki(sim.FenerYon, d.Konum - sim.OyuncuKonum) < 6f, $"Geri kacarken fener tehditte kalmali: {AciFarki(sim.FenerYon, d.Konum - sim.OyuncuKonum):0.0}");
            Dogrula(sim.OyuncuHiz.Y < -4f, "Nisan yuruyusu yavaslatmamali");
            Dogrula(d.Can < 5000, "Geri kacarken arkadaki tehdide isabet etmeli");
            Ilerle(sim, 20, Yuru(new SimVektor2(1f, 0f)));
            Dogrula(AciFarki(sim.FenerYon, d.Konum - sim.OyuncuKonum) < 8f, "Yana kacarken de fener tehditte kalmali");
        }

        private static void TehditYokkenFenerYuruyuseBakarTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            Ilerle(sim, 60, Yuru(new SimVektor2(1f, 0f)));
            Dogrula(sim.NisanHedefi == null && AciFarki(sim.FenerYon, new SimVektor2(1f, 0f)) < 3f, "Tehdit yokken fener yuruyuse bakmali");
            DusmanVarligi d = Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(-11f, 0f), 5000);
            Ilerle(sim, 5, HareketNiyeti.Bos);
            Dogrula(sim.NisanHedefi == null, "Menzil disindaki bocek hedef olmamali");
            d.Konum = sim.OyuncuKonum + new SimVektor2(-4f, 0f);
            d.Gomulu = true;
            Ilerle(sim, 5, HareketNiyeti.Bos);
            Dogrula(sim.NisanHedefi == null, "Yer altindaki bocek hedef olmamali");
        }

        private static void NisanEnYakinaTitremedenGecerTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            DusmanVarligi a = Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(-3f, 0f), 5000);
            DusmanVarligi b = Ekle(sim, 9002, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(3.2f, 0f), 5000);
            int degisim = 0;
            DusmanVarligi son = null;
            for (int i = 0; i < 120; i++)
            {
                // İki tehdit sırayla birkaç santim yakınlaşır: fener ikisi arasında savrulmamalı.
                a.Konum = sim.OyuncuKonum + new SimVektor2(i % 2 == 0 ? -3f : -3.4f, 0f);
                b.Konum = sim.OyuncuKonum + new SimVektor2(3.2f, 0f);
                Ilerle(sim, 1, HareketNiyeti.Bos);
                if (son != null && sim.NisanHedefi != son) degisim++;
                son = sim.NisanHedefi;
            }
            Dogrula(degisim == 0, "Esit uzaklikta hedef titrememeli: " + degisim);
            DusmanVarligi diger = son == a ? b : a;
            diger.Konum = sim.OyuncuKonum + new SimVektor2(0f, 1.3f);
            Ilerle(sim, 24, HareketNiyeti.Bos);
            Dogrula(sim.NisanHedefi == diger && AciFarki(sim.FenerYon, new SimVektor2(0f, 1f)) < 8f, "Belirgin yakin tehdide gecmeli");
            diger.Hayatta = false;
            Ilerle(sim, 1, HareketNiyeti.Bos);
            Dogrula(sim.NisanHedefi == son, "Hedef dusunce siradaki tehdide gecmeli");
        }

        private static void HucumKacisYonuneGiderTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi(SilahTuru.IsikEldiveni);
            Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(0f, 2.5f), 5000);
            Ilerle(sim, 30, Yuru(new SimVektor2(1f, 0f)));
            SimVektor2 once = sim.OyuncuKonum;
            Dogrula(sim.SkilHazir, "Hucum hazir olmali");
            sim.SkilKullan();
            Ilerle(sim, 12, Yuru(new SimVektor2(1f, 0f)));
            SimVektor2 yol = sim.OyuncuKonum - once;
            Dogrula(yol.X > 1.5f && Math.Abs(yol.Y) < 0.3f, $"Hucum parmagin yonune gitmeli: {yol}");
        }

        private static void EskiHaritadaKontrolDegismezTesti()
        {
            SektorHaritasi f = SektorHaritasi.FideTezgahi();
            Dogrula(!f.BagimsizNisan && !f.KeskinHareket && !f.TurRitmi, "Fide Tezgahi eski kontrolde kalmali");
            DalgaSavasSimulasyonu sim = HisSahnesi(acik: false);
            DusmanVarligi k = Ekle(sim, 9001, DusmanTuru.Kosucu, sim.OyuncuKonum + new SimVektor2(0f, 3f), 5000);
            Ilerle(sim, 1, Yuru(new SimVektor2(0f, -1f), 0.5f));
            Yakin(sim.OyuncuHiz.Uzunluk, sim.Sabitler.OyuncuHiz * 0.5f, 0.001f, "Eski haritada hiz joystick yoluyla orantili ve aninda olmali");
            Ilerle(sim, 60, Yuru(new SimVektor2(0f, -1f)));
            Dogrula(sim.NisanHedefi == null && AciFarki(sim.FenerYon, new SimVektor2(0f, -1f)) < 1f, "Eski haritada fener yuruyuse bakmali");
            k.Konum = sim.OyuncuKonum + new SimVektor2(0f, 4f);
            k.SaldiriSoguma = 0f;
            Ilerle(sim, 5, HareketNiyeti.Bos);
            Dogrula(k.HucumHazirligi && k.UyariSuresi >= 0.85f, $"Eski haritada Kosucu en az 0,85 sn uyarmali: {k.UyariSuresi:0.00}");
        }

        private static DusmanVarligi HisKosucu(DalgaSavasSimulasyonu sim, int id, SimVektor2 ara, float soguma)
        {
            DusmanVarligi d = Ekle(sim, id, DusmanTuru.Kosucu, sim.OyuncuKonum + ara, 5000);
            d.Hiz = 2.95f;
            d.Yaricap = 0.5f;
            d.TemasHasari = 0;
            d.SaldiriSoguma = soguma;
            return d;
        }

        private static void KosucuUzakDururGerilirAtilirTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            DusmanVarligi d = HisKosucu(sim, 9001, new SimVektor2(0f, 9f), 6f);
            float enAz = 99f, donus = 0f;
            Ilerle(sim, 150, HareketNiyeti.Bos);
            SimVektor2 bas = d.Konum - sim.OyuncuKonum;
            for (int i = 0; i < 90; i++)
            {
                Ilerle(sim, 1, HareketNiyeti.Bos);
                enAz = Math.Min(enAz, SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum));
                donus = Math.Max(donus, AciFarki(bas, d.Konum - sim.OyuncuKonum));
            }
            Dogrula(enAz > 3f, $"Hazir olmayan Kosucu mesafe korumali: {enAz:0.0}");
            Dogrula(donus > 15f, $"Beklerken yanlayarak dolanmali: {donus:0}");

            var olaylar = new List<DalgaOlayi>();
            float t = 0f, uyari = -1f, atilma = -1f;
            for (int i = 0; i < 300 && atilma < 0f; i++)
            {
                Ilerle(sim, 1, HareketNiyeti.Bos, olaylar);
                t += Adimlik;
                if (uyari < 0f && d.HucumHazirligi) uyari = t;
                if (uyari >= 0f && d.Hucumda) atilma = t;
            }
            Dogrula(atilma > 0f, "Kosucu atilmali");
            Yakin(atilma - uyari, 0.35f, 0.035f, "Kosucu uyarisi");
            SimVektor2 once = d.Konum;
            Ilerle(sim, 6, HareketNiyeti.Bos);
            Dogrula(SimVektor2.Mesafe(once, d.Konum) > 1f, "Atilma hizli olmali");
        }

        private static void KosucuIskalayincaCezalandirilirTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            DusmanVarligi d = HisKosucu(sim, 9001, new SimVektor2(0f, 4.2f), 0f);
            d.TemasHasari = 8;
            bool atildi = false;
            for (int i = 0; i < 240; i++)
            {
                Ilerle(sim, 1, d.HucumHazirligi || d.Hucumda ? Yuru(new SimVektor2(1f, 0f)) : HareketNiyeti.Bos);
                atildi |= d.Hucumda;
                if (atildi && !d.Hucumda) break;
            }
            Dogrula(atildi && sim.OyuncuCan == sim.OyuncuMaxCan, "Yana kacan oyuncu vurulmamali");
            SimVektor2 yer = d.Konum;
            Ilerle(sim, 48, HareketNiyeti.Bos);
            Dogrula(d.ToparlanmaKalan > 0f && SimVektor2.Mesafe(yer, d.Konum) < 0.05f, "Iskalayan Kosucu en az 0,8 sn bosta kalmali");
        }

        private static void KosucularSiraylaAtilirTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            for (int i = 0; i < 4; i++)
            {
                double a = i * Math.PI / 2.0;
                HisKosucu(sim, 9001 + i, new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * 4.2f, 0f);
            }
            int enCok = 0;
            var atilan = new HashSet<int>();
            for (int i = 0; i < 60 * 12; i++)
            {
                Ilerle(sim, 1, HareketNiyeti.Bos);
                enCok = Math.Max(enCok, sim.Dusmanlar.FindAll(x => x.Hayatta && (x.HucumHazirligi || x.Hucumda)).Count);
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x.Hucumda) atilan.Add(x.Id);
            }
            Dogrula(enCok == 1, "Kisa uyarilar ust uste binmemeli: " + enCok);
            Dogrula(atilan.Count >= 3, "Sira tek Kosucuda kalmamali: " + atilan.Count);
        }

        private static float SekmeOlc(DusmanTuru tur, bool acik)
        {
            DalgaSavasSimulasyonu sim = HisSahnesi(acik: acik, saldiri: true);
            DusmanVarligi d = Ekle(sim, 9001, tur, sim.OyuncuKonum + new SimVektor2(0f, 3f), 5000);
            d.Hiz = 0.001f; // Hızı sıfır olan gövde (yuva, kule) hiç itilmez.
            float ilk = d.Konum.Y;
            for (int i = 0; i < 90 && d.Can == 5000; i++) Ilerle(sim, 1, i == 0 ? Yuru(new SimVektor2(0f, 1f), 0.02f) : HareketNiyeti.Bos);
            Dogrula(d.Can < 5000, tur + " vurulmali");
            Ilerle(sim, 8, HareketNiyeti.Bos);
            return d.Konum.Y - ilk;
        }

        private static void TurSekmesiAyrisirTesti()
        {
            float bit = SekmeOlc(DusmanTuru.Bit, true), eski = SekmeOlc(DusmanTuru.Bit, false), kabuk = SekmeOlc(DusmanTuru.Kabuk, true);
            Dogrula(bit > 0.5f && bit > eski * 3f, $"Bit belirgin sekmeli: {bit:0.00} / {eski:0.00}");
            Dogrula(kabuk < 0.06f, $"Kabuk geri itilmeye direnmeli: {kabuk:0.00}");
        }

        /// <summary>Bir saniyelik kare hızlarının en azı ve en çoğu.</summary>
        private static (float enAz, float enCok, float ortalama) HizAraligi(DusmanTuru tur, float hiz)
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            DusmanVarligi d = Ekle(sim, 9001, tur, sim.OyuncuKonum + new SimVektor2(0f, 14f), 5000);
            d.Hiz = hiz;
            d.TemasHasari = 0;
            float enAz = 99f, enCok = 0f, top = 0f;
            for (int i = 0; i < 120; i++)
            {
                SimVektor2 once = d.Konum;
                Ilerle(sim, 1, HareketNiyeti.Bos);
                float v = SimVektor2.Mesafe(once, d.Konum) / Adimlik;
                enAz = Math.Min(enAz, v);
                enCok = Math.Max(enCok, v);
                top += v;
            }
            return (enAz, enCok, top / 120f);
        }

        private static void YuruyusRitmiAyrisirTesti()
        {
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var bit = HizAraligi(DusmanTuru.Bit, s.BitRitimHiz);
            var kabuk = HizAraligi(DusmanTuru.Kabuk, s.KabukRitimHiz);
            Dogrula(bit.enCok <= s.BitRitimHiz + 0.01f && kabuk.enCok <= s.KabukRitimHiz + 0.01f, "Ritim dogus payinin hesapladigi hizi asmamali");
            Dogrula(bit.enAz < bit.enCok * 0.65f, "Bit atila atila kosmali");
            Dogrula(kabuk.enAz < kabuk.enCok * 0.3f, "Kabuk adim aralarinda agirlasmali");
            Dogrula(bit.ortalama > kabuk.ortalama * 2f, $"Bit Kabuk'tan belirgin hizli olmali: {bit.ortalama:0.0} / {kabuk.ortalama:0.0}");
            Dogrula(bit.ortalama < s.OyuncuHiz * 0.7f, "Oyuncu Bit'ten kacabilmeli");
        }

        private static void TukurenUzakDururTesti()
        {
            DalgaSavasSimulasyonu sim = HisSahnesi();
            DusmanVarligi d = Ekle(sim, 9001, DusmanTuru.Tukuren, sim.OyuncuKonum + new SimVektor2(0f, 2.4f), 5000);
            d.Hiz = sim.Sabitler.TukurenHiz;
            d.TemasHasari = 0;
            Ilerle(sim, 120, HareketNiyeti.Bos);
            float ara = SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum);
            Dogrula(ara >= sim.Sabitler.TukurenKacmaMesafe - 0.1f, $"Tukuren yanina sokulani uzaklastirmali: {ara:0.0}");
            Dogrula(sim.Sabitler.TukurenHiz < sim.Sabitler.OyuncuHiz * 0.6f, "Kovalayan oyuncu Tukuren'i yakalayabilmeli");
        }

        private static void OrmanIlkDakikaCesitliTesti()
        {
            var sim = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.OrmanGecidi(), FenerKisiti = true };
            sim.Baslat(SilahTuru.KokCekici);
            var olaylar = new List<DalgaOlayi>();
            var ilk = new HashSet<DusmanTuru>();
            var hepsi = new HashSet<DusmanTuru>();
            var yas = new Dictionary<int, int>();
            for (int i = 0; i < 60 * 60 && sim.Durum != SavasDurumu.Yenilgi; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                foreach (DusmanVarligi d in sim.Dusmanlar)
                {
                    d.TemasHasari = 0;
                    yas[d.Id] = yas.TryGetValue(d.Id, out int y) ? y + 1 : 1;
                    if (yas[d.Id] > 150) d.Hayatta = false;
                }
                olaylar.Clear();
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                foreach (DalgaOlayi o in olaylar)
                {
                    if (o.Tur != DalgaOlayTuru.DusmanDogdu) continue;
                    DusmanTuru tur = sim.Dusmanlar.Find(x => x.Id == o.HedefId).Tur;
                    if (sim.DalgaNo == 1) ilk.Add(tur);
                    hepsi.Add(tur);
                }
            }
            Dogrula(ilk.Contains(DusmanTuru.Bit) && ilk.Contains(DusmanTuru.Kosucu) && ilk.Contains(DusmanTuru.Kabuk), "Ilk dalga uc ayri ritim tanitmali");
            Dogrula(hepsi.Contains(DusmanTuru.Tukuren) && hepsi.Contains(DusmanTuru.Kazici), $"Ilk dakikada bes tur de gorulmeli: {string.Join(",", hepsi)}");
        }
    }
}

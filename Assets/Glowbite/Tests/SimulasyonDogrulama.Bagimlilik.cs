using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Altın Ateşböceği, zincir sayacı ve koşu sonundaki sıradaki ödül.
    public static partial class SimulasyonDogrulama
    {
        private const int AltinId = 9900, KabaId = 9500;

        private static void BagimlilikTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("AltinVeZincirVerisiUyumTesti", () => AltinVeZincirVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("AltinKosudaBirVeyaIkiKezCikarTesti", AltinKosudaBirVeyaIkiKezCikarTesti, ref gecen);
            Calistir("AltinDuranOyuncudanKacarTesti", AltinDuranOyuncudanKacarTesti, ref gecen);
            Calistir("AltinKovalayincaYakalanirTesti", AltinKovalayincaYakalanirTesti, ref gecen);
            Calistir("AltinVurulursaOdulVerirTesti", AltinVurulursaOdulVerirTesti, ref gecen);
            Calistir("AltinDalgayiBekletmezTesti", AltinDalgayiBekletmezTesti, ref gecen);
            Calistir("AltinTehdidinOnuneGecmezTesti", AltinTehdidinOnuneGecmezTesti, ref gecen);
            Calistir("AltinKayittanTekrarOdemezTesti", AltinKayittanTekrarOdemezTesti, ref gecen);
            Calistir("ZincirUcteGorunurSureyleSonerTesti", ZincirUcteGorunurSureyleSonerTesti, ref gecen);
            Calistir("ZincirHerBesteOdulVerirTesti", ZincirHerBesteOdulVerirTesti, ref gecen);
            Calistir("ZincirKasaCokluOlumTesti", ZincirKasaCokluOlumTesti, ref gecen);
            Calistir("ZincirYavruyuSaymazTesti", ZincirYavruyuSaymazTesti, ref gecen);
            Calistir("EskiHaritadaAltinVeZincirYokTesti", EskiHaritadaAltinVeZincirYokTesti, ref gecen);
            Calistir("SiradakiOdulEnYakinHedefTesti", SiradakiOdulEnYakinHedefTesti, ref gecen);
        }

        // Uzaktaki dayanıklı böcek dalgayı açık tutar; sahnede yalnız denenen şey olur.
        private static DalgaSavasSimulasyonu ZincirSahnesi(bool saldiri = true, bool dalgaAcik = true)
        {
            DalgaSavasSimulasyonu sim = HisSahnesi(SilahTuru.IgneTufegi, true, saldiri);
            sim.Harita.ZincirSayaci = true;
            if (dalgaAcik) Ekle(sim, KabaId, DusmanTuru.Bit, new SimVektor2(18f, 18f), 100000);
            return sim;
        }

        private static DusmanVarligi AltinEkle(DalgaSavasSimulasyonu sim, SimVektor2 ara)
        {
            DusmanVarligi d = Ekle(sim, AltinId, DusmanTuru.AltinBocek, sim.OyuncuKonum + ara, sim.Sabitler.AltinCan);
            d.Hiz = sim.Sabitler.AltinHiz;
            d.Yaricap = sim.Sabitler.AltinYaricap;
            d.OmurKalan = sim.Sabitler.AltinOmur;
            d.BakinisYon = ara.Normalize();
            return d;
        }

        private static void Oldur(DalgaSavasSimulasyonu sim, int id, List<DalgaOlayi> olaylar, int anaId = 0)
        {
            DusmanVarligi d = Ekle(sim, id, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(0f, 2.2f), 1);
            d.AnaId = anaId;
            for (int i = 0; i < 90 && d.Hayatta; i++) Ilerle(sim, 1, HareketNiyeti.Bos, olaylar);
            Dogrula(!d.Hayatta, "Hedef olmeliydi: " + id);
        }

        private static void AltinVeZincirVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "goldenBug.firstWaveMin", s.AltinIlkDalga }, { "goldenBug.firstWaveMax", s.AltinIlkSonDalga }, { "goldenBug.secondChance", s.AltinIkinciSans },
                { "goldenBug.secondWaveMin", s.AltinIkinciDalga }, { "goldenBug.secondWaveMax", s.AltinIkinciSonDalga }, { "goldenBug.seconds", s.AltinOmur },
                { "goldenBug.hp", s.AltinCan }, { "goldenBug.speed", s.AltinHiz }, { "goldenBug.radius", s.AltinYaricap }, { "goldenBug.fleeRange", s.AltinKacma },
                { "goldenBug.spawnNear", s.AltinDogusYakin }, { "goldenBug.spawnFar", s.AltinDogusUzak }, { "goldenBug.aimPenalty", s.AltinNisanPayi },
                { "goldenBug.xp", s.AltinXp }, { "goldenBug.polen", s.AltinPolen },
                { "chain.seconds", s.ZincirSuresi }, { "chain.showAt", s.ZincirEsigi }, { "chain.rewardEvery", s.ZincirOdulAraligi }, { "chain.rewardXp", s.ZincirOdulXp }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", p[1]), 0.0001f, kv.Key);
            }
            Dogrula(s.AltinOmur >= 7f && s.AltinOmur <= 8f, "Altin 7-8 sn kalmali");
            Dogrula(s.AltinHiz < s.OyuncuHiz, "Kovalayan oyuncu yetisebilmeli");
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            Dogrula(h.AltinBocek && h.ZincirSayaci, "Orman'da altin ve zincir acik olmali");
        }

        private static void AltinKosudaBirVeyaIkiKezCikarTesti()
        {
            bool tek = false, cift = false, ikinci = false, ucuncu = false;
            string onceki = null;
            for (uint tohum = 1; tohum <= 24; tohum++)
            {
                // Son tohum baştaki tohumun tekrarıdır: aynı tohum aynı koşuyu verir.
                bool tekrar = tohum == 24;
                SektorHaritasi h = AcikHarita();
                h.AltinBocek = true;
                h.EkDalga = SektorHaritasi.FideEkDalga;
                var sim = new DalgaSavasSimulasyonu { Harita = h, AltinTohumu = tekrar ? 1u : tohum, SaldiriKapali = true };
                sim.Baslat(SilahTuru.IgneTufegi);
                var dalgalar = new List<int>();
                string iz = "";
                var olaylar = new List<DalgaOlayi>();
                for (int i = 0; i < 60 * 300 && sim.Durum == SavasDurumu.DevamEdiyor; i++)
                {
                    foreach (DusmanVarligi d in sim.Dusmanlar) if (d.Tur != DusmanTuru.AltinBocek) d.Hayatta = false;
                    olaylar.Clear();
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                    foreach (DalgaOlayi o in olaylar)
                    {
                        if (o.Tur != DalgaOlayTuru.AltinBelirdi) continue;
                        dalgalar.Add(sim.DalgaNo);
                        iz += sim.DalgaNo + "@" + o.Hedef + ";";
                        float m = SimVektor2.Mesafe(o.Hedef, sim.OyuncuKonum);
                        Dogrula(m > sim.Sabitler.AltinDogusYakin - 0.2f && m < sim.Sabitler.AltinDogusUzak + 0.2f, $"Altin gorunur uzaklikta cikmali: {m:0.0}");
                    }
                }
                Dogrula(sim.Durum == SavasDurumu.Zafer, "Kosu bitmeli");
                Dogrula(dalgalar.Count == 1 || dalgalar.Count == 2, $"Altin 1-2 kez cikmali: {dalgalar.Count}");
                Dogrula(dalgalar[0] == 2 || dalgalar[0] == 3, "Ilk altin 2-3. dalgada");
                Dogrula(dalgalar.Count == 1 || dalgalar[1] >= 6 && dalgalar[1] <= 9, "Ikinci altin 6-9. dalgada");
                tek |= dalgalar.Count == 1;
                cift |= dalgalar.Count == 2;
                ikinci |= dalgalar[0] == 2;
                ucuncu |= dalgalar[0] == 3;
                if (tohum == 1) onceki = iz;
                if (tekrar) Dogrula(iz == onceki, "Ayni tohum ayni cikisi vermeli");
            }
            Dogrula(tek && cift && ikinci && ucuncu, "Tohumlar farkli kosular vermeli");
        }

        private static void AltinDuranOyuncudanKacarTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi(false);
            DusmanVarligi d = AltinEkle(sim, new SimVektor2(0f, 3f));
            var olaylar = new List<DalgaOlayi>();
            Ilerle(sim, 60, HareketNiyeti.Bos, olaylar);
            Dogrula(SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) > 4.8f, "Yaklasilan altin uzaklasmali");
            int kare = 60;
            while (d.Hayatta && kare < 60 * 10) { Ilerle(sim, 1, HareketNiyeti.Bos, olaylar); kare++; }
            Yakin(kare * Adimlik, sim.Sabitler.AltinOmur, 0.06f, "Sure dolunca kacmali");
            Dogrula(Say(olaylar, DalgaOlayTuru.AltinKacti) == 1 && Say(olaylar, DalgaOlayTuru.AltinYakalandi) == 0, "Kacis tek olay olmali");
            Dogrula(sim.AltinPoleni == 0 && sim.Kristaller.Count == 0, "Kacan altin odul birakmamali");
        }

        private static void AltinKovalayincaYakalanirTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi(false);
            DusmanVarligi d = AltinEkle(sim, new SimVektor2(0f, 4f));
            d.TemasHasari = 50;
            var olaylar = new List<DalgaOlayi>();
            int can = sim.OyuncuCan;
            for (int i = 0; i < 60 * 8 && d.Hayatta; i++) Ilerle(sim, 1, Yuru((d.Konum - sim.OyuncuKonum).Normalize(), 1f), olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.AltinYakalandi) == 1, "Kovalayan oyuncu dokunarak yakalamali");
            Dogrula(d.OmurKalan > 1f, $"Yakalamak icin pay kalmali: {d.OmurKalan:0.0}");
            Dogrula(sim.OyuncuCan == can && Say(olaylar, DalgaOlayTuru.OyuncuHasarAldi) == 0 && sim.HasarKorumaKalan <= 0f, "Altin zarar vermemeli");
        }

        private static void AltinVurulursaOdulVerirTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi();
            DusmanVarligi d = AltinEkle(sim, new SimVektor2(0f, 3f));
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 60 * 6 && d.Hayatta; i++) Ilerle(sim, 1, HareketNiyeti.Bos, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.AltinYakalandi) == 1 && Say(olaylar, DalgaOlayTuru.DusmanOldu) == 0, "Silahla da yakalanmali, dusman olumu sayilmamali");
            Dogrula(sim.Kristaller.Count == sim.Sabitler.AltinXp && sim.Kristaller.TrueForAll(k => k.Miknatisli), "Bol XP oyuncuya akmali");
            Dogrula(sim.AltinPoleni == sim.Sabitler.AltinPolen && sim.OldurulenSayisi == 0 && sim.ZincirSayisi == 0, "Polen odenmeli, sayaclar oynamamali");

            KosuOdulu a = new KosuOdulu { Dalga = 8, Altin = 15 }, b = new KosuOdulu { Dalga = 8, Altin = 30 };
            Dogrula(a.Toplam == 23 && b.Kalan(a).Toplam == 15 && a.EnCok(b).Altin == 30, "Altin odul toplamina ve farkina girmeli");
        }

        private static void AltinDalgayiBekletmezTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi(false, false);
            DusmanVarligi d = AltinEkle(sim, new SimVektor2(0f, 5f));
            d.OmurKalan = 60f;
            int kalan = sim.DalgaKalanDusmanSayisi;
            d.Hayatta = false;
            Dogrula(sim.DalgaKalanDusmanSayisi == kalan, "Altin dalga sayacina girmemeli");
            d.Hayatta = true;
            for (int i = 0; i < 60 * 40 && sim.DalgaNo < 3; i++) Ilerle(sim, 1, HareketNiyeti.Bos);
            Dogrula(sim.DalgaNo == 3 && d.Hayatta && sim.Dusmanlar.Contains(d), "Altin sahadayken dalga gecmeli, altin silinmemeli");

            // Kırmızı kasayı da ateşlemez.
            SektorHaritasi h = AcikHarita();
            h.Kasalar = new[] { new SimVektor2(6f, 6f) };
            var kasali = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true };
            kasali.Baslat(SilahTuru.IgneTufegi);
            DusmanVarligi yanindaki = AltinEkle(kasali, SimVektor2.Sifir);
            yanindaki.Konum = new SimVektor2(6f, 6.9f);
            yanindaki.Hiz = 0f;
            Ilerle(kasali, 30, HareketNiyeti.Bos);
            Dogrula(kasali.Kasalar[0].Durum == KasaDurumu.Hazir, "Altin kasa fitilini yakmamali");
        }

        private static void AltinTehdidinOnuneGecmezTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi(false);
            DusmanVarligi altin = AltinEkle(sim, new SimVektor2(-2.6f, 0f));
            altin.Hiz = 0f;
            Ilerle(sim, 5, HareketNiyeti.Bos);
            Dogrula(sim.NisanHedefi == altin, "Tehdit yokken fener altina donmeli");
            sim = ZincirSahnesi(false);
            altin = AltinEkle(sim, new SimVektor2(-2.6f, 0f));
            altin.Hiz = 0f;
            DusmanVarligi bit = Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(3.6f, 0f), 5000);
            Ilerle(sim, 5, HareketNiyeti.Bos);
            Dogrula(sim.NisanHedefi == bit, "Yakindaki tehdit altindan once gelmeli");
            Dogrula(sim.OncelikVer(altin.Konum), "Kisa dokunus altini secebilmeli");
            Ilerle(sim, 2, HareketNiyeti.Bos);
            Dogrula(sim.NisanHedefi == altin, "Secilen altin hedef olmali");
        }

        private static void AltinKayittanTekrarOdemezTesti()
        {
            DalgaSavasSimulasyonu sim = SektorDalgasi(6);
            int once = sim.AltinPoleni;
            DusmanVarligi d = AltinEkle(sim, new SimVektor2(0.3f, 0f));
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(!d.Hayatta && sim.AltinPoleni == once + sim.Sabitler.AltinPolen, "Dokunulan altin yakalanmali");
            YenilgiyeBirak(sim);
            Dogrula(sim.Odul.Altin == sim.Sabitler.AltinPolen, "Altin yenilgide de odenmeli");
            Dogrula(sim.KayittanDevam(), "Kayittan devam");
            Dogrula(sim.AltinPoleni == sim.Sabitler.AltinPolen, "Kazanilan altin kayitta korunmali");
            YenilgiyeBirak(sim);
            Dogrula(sim.Odul.Altin == 0, "Ayni altin ikinci kez odenmemeli");
            sim.Baslat(SilahTuru.KokCekici);
            Dogrula(sim.AltinPoleni == 0, "Yeni kosu sifirdan baslamali");
        }

        private static void ZincirUcteGorunurSureyleSonerTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi();
            var olaylar = new List<DalgaOlayi>();
            Oldur(sim, 9101, olaylar);
            Oldur(sim, 9102, olaylar);
            Dogrula(sim.ZincirSayisi == 2 && !sim.ZincirGorunur && Say(olaylar, DalgaOlayTuru.ZincirArtti) == 0, "Iki olum sayac acmamali");
            Oldur(sim, 9103, olaylar);
            Oldur(sim, 9104, olaylar);
            Dogrula(sim.ZincirGorunur && Say(olaylar, DalgaOlayTuru.ZincirArtti) == 2, "Ucuncu olumden sonra her olum gosterilmeli");
            Dogrula(olaylar.FindLast(o => o.Tur == DalgaOlayTuru.ZincirArtti).Deger == 4, "Olay zincir sayisini tasimali");
            Ilerle(sim, 90, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.ZincirSayisi == 4, "1,5 sn'de zincir surmeli");
            Ilerle(sim, 12, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.ZincirSayisi == 0 && !sim.ZincirGorunur && Say(olaylar, DalgaOlayTuru.ZincirBitti) == 1, "1,6 sn dolunca tek kez sonmeli");
            Oldur(sim, 9105, olaylar);
            Dogrula(sim.ZincirSayisi == 1 && !sim.ZincirGorunur, "Yeni zincir birden baslamali");
        }

        private static void ZincirHerBesteOdulVerirTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi();
            var olaylar = new List<DalgaOlayi>();
            for (int i = 1; i <= 11; i++)
            {
                Oldur(sim, 9100 + i, olaylar);
                Dogrula(sim.ZincirSayisi == i, "Zincir kesilmemeli: " + i);
                Dogrula(Say(olaylar, DalgaOlayTuru.ZincirOdulu) == i / 5, "Odul yalniz her beste gelmeli: " + i);
            }
            Dogrula(sim.OldurulenSayisi == 11, "Olum sayisi degismemeli");
            // Eklenen Bitler XP taşımaz: toplanan ve yerdeki XP yalnız zincir ödülüdür.
            int xp = sim.Xp;
            foreach (XpKristali k in sim.Kristaller) if (!k.Toplandi) xp += k.Deger;
            Dogrula(xp == 2 * sim.Sabitler.ZincirOdulXp, "Iki odul 2'ser XP vermeli: " + xp);
        }

        private static void ZincirKasaCokluOlumTesti()
        {
            foreach (int adet in new[] { 1, 2 })
            {
                SektorHaritasi h = AcikHarita();
                h.ZincirSayaci = true;
                h.Kasalar = new[] { new SimVektor2(6f, 6f) };
                var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true };
                sim.Baslat(SilahTuru.IgneTufegi);
                for (int i = 0; i < adet; i++) Ekle(sim, 9101 + i, DusmanTuru.Bit, new SimVektor2(5.4f + 1.2f * i, 7f), 1);
                var olaylar = new List<DalgaOlayi>();
                Ilerle(sim, 90, HareketNiyeti.Bos, olaylar);
                Dogrula(Say(olaylar, DalgaOlayTuru.KasaPatladi) == 1 && Say(olaylar, DalgaOlayTuru.DusmanOldu) == adet, "Kasa yanindakileri oldurmeli");
                Dogrula(Say(olaylar, DalgaOlayTuru.ZincirArtti) == adet - 1, adet + " olumlu kasa sayaci yanlis");
                if (adet == 2) Dogrula(olaylar.Find(o => o.Tur == DalgaOlayTuru.ZincirArtti).Deger == 2, "Sayac x2 gostermeli");
            }
        }

        private static void ZincirYavruyuSaymazTesti()
        {
            DalgaSavasSimulasyonu sim = ZincirSahnesi();
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 6; i++) Oldur(sim, 9101 + i, olaylar, 77);
            Dogrula(sim.ZincirSayisi == 0 && Say(olaylar, DalgaOlayTuru.ZincirOdulu) == 0, "Yavru zincir baslatmamali");
            Oldur(sim, 9110, olaylar);
            for (int i = 0; i < 6; i++) Oldur(sim, 9120 + i, olaylar, 77);
            Dogrula(sim.ZincirSayisi == 1 && sim.ZincirKalan > 1f, "Yavru yalniz sureyi tazelemeli");
        }

        private static void EskiHaritadaAltinVeZincirYokTesti()
        {
            SektorHaritasi fide = SektorHaritasi.FideTezgahi();
            Dogrula(!fide.AltinBocek && !fide.ZincirSayaci, "Fide Tezgahi eski kurallarda kalmali");
            DalgaSavasSimulasyonu sim = HisSahnesi(SilahTuru.IgneTufegi, true, true);
            Ekle(sim, KabaId, DusmanTuru.Bit, new SimVektor2(18f, 18f), 100000);
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 6; i++) Oldur(sim, 9101 + i, olaylar);
            Dogrula(sim.ZincirSayisi == 0 && !olaylar.Exists(o => o.Tur >= DalgaOlayTuru.AltinBelirdi), "Kapali haritada yeni olay cikmamali");
        }

        private static void SiradakiOdulEnYakinHedefTesti()
        {
            var k = new KaliciKayit();
            SiradakiOdul s = k.Siradaki(10);
            Dogrula(s.Tur == SiradakiOdulTuru.Yukseltme && s.Sira == 1 && s.Kalan == 60 && s.Oran == 0f, "Bos kayitta ilk yukseltme gorunmeli");
            k.EnIyiDalga = 1;
            k.Polen = 20;
            s = k.Siradaki(10);
            Dogrula(s.Tur == SiradakiOdulTuru.SeraDalga && s.Sira == 1 && s.Kalan == 1, "Yarisi dolan yuva daha yakin olmali");
            k.Polen = 47;
            s = k.Siradaki(10);
            Dogrula(s.Tur == SiradakiOdulTuru.Yukseltme && s.Kalan == 13, "Kalan Polen dogru olmali: " + s.Kalan);
            k.Polen = 75;
            s = k.Siradaki(10);
            Dogrula(s.Tur == SiradakiOdulTuru.Yukseltme && s.Kalan == 0 && s.Oran == 1f && k.AlinabilirMi(s.Yukseltme), "Alinabilir yukseltme hazir gorunmeli");
            k.Polen = 0;
            k.EnIyiDalga = 10;
            s = k.Siradaki(10);
            Dogrula(s.Tur == SiradakiOdulTuru.SeraZafer && s.Kalan == 1 && s.Oran < 1f, "Son yuva zafer istemeli");
            k.ZaferSayisi = 1;
            k.Polen = 100000;
            foreach (YukseltmeTuru t in new[] { YukseltmeTuru.Hasar, YukseltmeTuru.MenzilHiz, YukseltmeTuru.Can }) while (k.SatinAl(t)) { }
            s = k.Siradaki(10);
            Dogrula(s.Tur == SiradakiOdulTuru.Yok && s.Oran == 1f, "Her sey acikken hedef kalmamali");
        }
    }
}

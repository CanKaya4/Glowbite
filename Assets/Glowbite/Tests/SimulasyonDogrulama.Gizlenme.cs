using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Faz 1 "Gizlen ve Uyan": çalı, son görülen konum, uyuyan sürü, pusu vuruşu ve jeneratör halkası.
    public static partial class SimulasyonDogrulama
    {
        private static void GizlenmeTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("GizlenmeVerisiUyumTesti", () => GizlenmeVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("OrmanCalilariUygunYerdeTesti", OrmanCalilariUygunYerdeTesti, ref gecen);
            Calistir("CaliyaGirinceSaldirilarSusarTesti", CaliyaGirinceSaldirilarSusarTesti, ref gecen);
            Calistir("SonGorulenYerdeArarSonraBirakirTesti", SonGorulenYerdeArarSonraBirakirTesti, ref gecen);
            Calistir("DibindekiBocekKanmazTesti", DibindekiBocekKanmazTesti, ref gecen);
            Calistir("CaliBesSaniyedeDolarSekizSaniyeBeklerTesti", CaliBesSaniyedeDolarSekizSaniyeBeklerTesti, ref gecen);
            Calistir("CalidanCikincaFarkEdilirTesti", CalidanCikincaFarkEdilirTesti, ref gecen);
            Calistir("UyuyanNedeneGoreUyanirTesti", UyuyanNedeneGoreUyanirTesti, ref gecen);
            Calistir("JeneratorVeKasaUyuyanlariUyandirirTesti", JeneratorVeKasaUyuyanlariUyandirirTesti, ref gecen);
            Calistir("OrmanUyuyanSuruDalgayiKilitlemezTesti", OrmanUyuyanSuruDalgayiKilitlemezTesti, ref gecen);
            Calistir("PusuIlkVurusuKatlarVeSersemletirTesti", PusuIlkVurusuKatlarVeSersemletirTesti, ref gecen);
            Calistir("PusuSkiliKatlarBossSersemlemezTesti", PusuSkiliKatlarBossSersemlemezTesti, ref gecen);
            Calistir("PusuSuresiGecinceVeDolanCalidaYokTesti", PusuSuresiGecinceVeDolanCalidaYokTesti, ref gecen);
            Calistir("SarjYalnizHalkadaIslerTesti", SarjYalnizHalkadaIslerTesti, ref gecen);
            Calistir("EskiHaritadaGizlenmeYokTesti", EskiHaritadaGizlenmeYokTesti, ref gecen);
            Calistir("OrmanBolumuMenudenSecilirTesti", OrmanBolumuMenudenSecilirTesti, ref gecen);
        }

        // Oyuncu (0,0)'da başlar, çalı 3 birim sağındadır. Uzaktaki dayanıklı böcek dalgayı açık tutar.
        private static readonly SimVektor2 TestCalisi = new SimVektor2(3f, 0f);

        private static DalgaSavasSimulasyonu CaliSahnesi(SilahTuru silah = SilahTuru.IgneTufegi, bool saldiri = false, bool uyku = false)
        {
            SektorHaritasi h = AcikHarita();
            h.AkilliSuru = h.BagimsizNisan = h.KeskinHareket = h.TurRitmi = true;
            h.Calilar = new[] { TestCalisi };
            h.UyuyanSuru = uyku;
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = !saldiri, FenerKisiti = true };
            sim.Baslat(silah);
            Bekci(sim);
            return sim;
        }

        private static void Bekci(DalgaSavasSimulasyonu sim) => Ekle(sim, KabaId, DusmanTuru.Bit, new SimVektor2(-18f, 18f), 100000).Hiz = 0f;

        private static void CaliyaGir(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar = null)
        {
            for (int i = 0; i < 120 && !sim.Gizli; i++) Ilerle(sim, 1, Yuru((TestCalisi - sim.OyuncuKonum).Normalize(), 1f), olaylar);
            Dogrula(sim.Gizli, "Caliya giren oyuncu kendiliginden gizlenmeli");
        }

        private static void CalidanAyril(DalgaSavasSimulasyonu sim, SimVektor2 yon, List<DalgaOlayi> olaylar = null)
        {
            for (int i = 0; i < 90 && sim.Gizli; i++) Ilerle(sim, 1, Yuru(yon, 1f), olaylar);
            Dogrula(!sim.Gizli, "Calidan cikan oyuncu gorunmeli");
        }

        private static DusmanVarligi Yuruyen(DalgaSavasSimulasyonu sim, int id, SimVektor2 konum, int can = 5000, DusmanTuru tur = DusmanTuru.Bit)
        {
            DusmanVarligi d = Ekle(sim, id, tur, konum, can);
            d.Hiz = 3f;
            d.TemasHasari = 5;
            return d;
        }

        private static void GizlenmeVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "stealth.bushRadius", s.CaliYaricap }, { "stealth.maxSeconds", s.CaliEnUzun }, { "stealth.cooldown", s.CaliBekleme },
                { "stealth.notFooledWithin", s.GizlenmeYakin }, { "stealth.lastSeenMargin", s.SonGorulenPayi }, { "stealth.searchSeconds", s.AramaSuresi },
                { "stealth.searchRadius", s.AramaYaricap }, { "stealth.patrolSeconds", s.DevriyeSuresi }, { "stealth.noticeRange", s.FarkEtmeMenzili },
                { "sleep.every", s.UykuHerKac }, { "sleep.minDistance", s.UykuMinMesafe }, { "sleep.wakeNear", s.UykuYakin }, { "sleep.lightSeconds", s.UykuIsik },
                { "sleep.packRadius", s.UykuSicrama }, { "sleep.crateRadius", s.UykuKasa }, { "sleep.maxSeconds", s.UykuEnUzun }, { "sleep.aloneSeconds", s.UykuYalniz },
                { "sleep.wakeSeconds", s.UyanmaSuresi },
                { "ambush.window", s.PusuSuresi }, { "ambush.factor", s.PusuCarpani }, { "ambush.stunSeconds", s.PusuSersem }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", p[1]), 0.0001f, kv.Key);
            }
            Yakin(s.CaliEnUzun, 5f, 0f, "Cali en cok 5 sn gizler");
            Yakin(s.CaliBekleme, 8f, 0f, "Cali 8 sn bekler");
            Yakin(s.GizlenmeYakin, 2.2f, 0f, "Dip mesafesi 2,2");
            Yakin(s.AramaSuresi, 3f, 0f, "Arama 3 sn");
        }

        private static void OrmanCalilariUygunYerdeTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            Func<SimVektor2, bool> ulasilir = Gezilebilir(h, 0.5f);
            Dogrula(h.Calilar.Length >= 5 && h.Calilar.Length <= 6 && h.UyuyanSuru && h.SarjHalkada, "Orman'da 5-6 cali, uyuyan suru ve halka kurali olmali");
            for (int i = 0; i < h.Calilar.Length; i++)
            {
                SimVektor2 c = h.Calilar[i];
                Dogrula(ulasilir(c), "Caliya yurunebilmeli: " + c);
                Dogrula(SimVektor2.Mesafe(c, h.Jenerator) - s.CaliYaricap > h.JeneratorErisim, "Cali jenerator halkasina degmemeli: " + c);
                Dogrula(SimVektor2.Mesafe(c, h.Baslangic) > s.CaliYaricap + 1f, "Kosu calida baslamamali");
                foreach (SimVektor2 y in h.Yuvalar) Dogrula(SimVektor2.Mesafe(c, y) > s.CaliYaricap + 0.5f, "Cali yuvanin ustunde olmamali: " + c);
                foreach (SimVektor2 k in h.Kasalar) Dogrula(SimVektor2.Mesafe(c, k) > s.CaliYaricap + s.KasaGovdeYaricap, "Cali kasaya girmemeli: " + c);
                for (int j = 0; j < i; j++) Dogrula(SimVektor2.Mesafe(c, h.Calilar[j]) > 4f, "Calilar art arda gizlenmeye izin vermemeli");
            }
        }

        private static void CaliyaGirinceSaldirilarSusarTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni })
            {
                DalgaSavasSimulasyonu sim = CaliSahnesi(silah, true);
                foreach (string kart in new[] { "P1", "M1", "E1", "K1", "K5" })
                {
                    sim.ZorlaKartTeklifiAc();
                    sim.KartSec(kart);
                    Dogrula(sim.KartSecildiMi(kart), "Kart alinmali: " + kart);
                }
                // Kıpırdamayan hedef menzildedir; kanma sınırının hemen dışında.
                Ekle(sim, 9001, DusmanTuru.Bit, new SimVektor2(3f, 4.2f), 100000);
                var once = new List<DalgaOlayi>();
                Ilerle(sim, 60, HareketNiyeti.Bos, once);
                CaliyaGir(sim, once);
                Dogrula(once.Exists(o => o.Tur == DalgaOlayTuru.PetAtesEdildi), "Gizlenmeden once Pirpir atesi surmeli");
                Ilerle(sim, 45, HareketNiyeti.Bos); // Havadaki küre ve işaretler biter.
                var olaylar = new List<DalgaOlayi>();
                Ilerle(sim, 60 * 3, HareketNiyeti.Bos, olaylar);
                Dogrula(sim.Gizli, "Uc saniye sonra hala gizli olmali");
                // Doğuş ve XP dışında hiçbir olay beklenmez: ne atış, ne kule, ne yay, ne uğultu.
                olaylar.RemoveAll(o => o.Tur == DalgaOlayTuru.DusmanDogdu || o.Tur == DalgaOlayTuru.XpToplandı);
                Dogrula(olaylar.Count == 0, silah + ": gizliyken hicbir otomatik saldiri olmamali: " + (olaylar.Count > 0 ? olaylar[0].Tur.ToString() : ""));
                CalidanAyril(sim, new SimVektor2(0f, 1f), olaylar);
                Ilerle(sim, 60, HareketNiyeti.Bos, olaylar);
                Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.DusmanVuruldu), silah + ": cikinca saldiri surmeli");
            }
        }

        private static void SonGorulenYerdeArarSonraBirakirTesti()
        {
            // Uyku kapalı: hepsi devriyeye döner. Uyku açık: kimliği üçe bölünen Bit uyur.
            foreach (bool uyku in new[] { false, true })
            {
                DalgaSavasSimulasyonu sim = CaliSahnesi(uyku: uyku);
                var suru = new List<DusmanVarligi>();
                for (int i = 0; i < 4; i++) suru.Add(Yuruyen(sim, 9002 + i, new SimVektor2(-3.5f, -1.5f + i)));
                var olaylar = new List<DalgaOlayi>();
                CaliyaGir(sim, olaylar);
                SimVektor2 son = sim.SonGorulen;
                Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.CaliyaGirildi && o.Deger >= 4), "Uzaktakiler kanmali");
                Dogrula(SimVektor2.Mesafe(son, TestCalisi) > sim.Sabitler.CaliYaricap + 0.5f && SimVektor2.Mesafe(son, TestCalisi) < 3f, $"Son gorulen yer calinin disinda ve yakininda olmali: {son}");

                bool hepsiAradi = false, devriye = false, uyudu = false;
                for (int i = 0; i < 60 * 5 - 6; i++)
                {
                    Ilerle(sim, 1, HareketNiyeti.Bos, olaylar);
                    hepsiAradi |= suru.TrueForAll(d => d.AramaVardi && SimVektor2.Mesafe(d.Konum, son) < 2.4f);
                    devriye |= suru.Exists(d => d.Algi == DusmanAlgisi.Devriye);
                    uyudu |= suru.Exists(d => d.Algi == DusmanAlgisi.Uyku);
                    foreach (DusmanVarligi d in suru)
                    {
                        Dogrula(d.Algi != DusmanAlgisi.Takip, "Kanan bocek gizli oyuncuyu bilmemeli");
                        Dogrula(SimVektor2.Mesafe(d.Konum, TestCalisi) >= sim.Sabitler.CaliYaricap + d.Yaricap - 0.02f, "Arayan bocek calinin icine girmemeli");
                    }
                }
                Dogrula(sim.Gizli && Say(olaylar, DalgaOlayTuru.OyuncuHasarAldi) == 0, "Gizli oyuncu hasar almamali");
                Dogrula(hepsiAradi, "Suru son gorulen yerde toplanip aramali");
                Dogrula(devriye && uyudu == uyku, $"Uc saniye sonra devriye/uykuya donmeli: devriye {devriye}, uyku {uyudu}");
            }

            // Arama süresi varıştan sonra tam 3 sn'dir.
            DalgaSavasSimulasyonu tek = CaliSahnesi();
            DusmanVarligi b = Yuruyen(tek, 9002, new SimVektor2(-2f, 0f));
            CaliyaGir(tek);
            int kare = 0;
            while (!b.AramaVardi && kare++ < 200) Ilerle(tek, 1, HareketNiyeti.Bos);
            kare = 0;
            while (b.Algi == DusmanAlgisi.Arama && kare < 400) { Ilerle(tek, 1, HareketNiyeti.Bos); kare++; }
            Yakin(kare * Adimlik, 3f, 0.05f, "Arama suresi");
        }

        private static void DibindekiBocekKanmazTesti()
        {
            DalgaSavasSimulasyonu sim = CaliSahnesi();
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            // Girişe kadar sabit duran iki böcek: biri 2,2'nin hemen içinde, biri hemen dışında kalır.
            float sinir = TestCalisi.X - sim.Sabitler.CaliYaricap;
            DusmanVarligi yakin = Ekle(sim, 9001, DusmanTuru.Bit, new SimVektor2(sinir, 2.1f), 5000), uzak = Ekle(sim, 9002, DusmanTuru.Bit, new SimVektor2(sinir, -2.4f), 5000);
            yakin.YakinSoguma = uzak.YakinSoguma = 10f;
            var olaylar = new List<DalgaOlayi>();
            CaliyaGir(sim, olaylar);
            Dogrula(yakin.Algi == DusmanAlgisi.Takip, $"2,2 birimden yakin bocek kanmamali: {SimVektor2.Mesafe(yakin.Konum, sim.OyuncuKonum):0.00}");
            Dogrula(uzak.Algi == DusmanAlgisi.Arama, $"2,2 birimin disindaki kanmali: {SimVektor2.Mesafe(uzak.Konum, sim.OyuncuKonum):0.00}");
            uzak.Hayatta = false;
            yakin.Hiz = 3f;
            yakin.TemasHasari = 5;
            yakin.YakinSoguma = 0f;
            Ilerle(sim, 90, HareketNiyeti.Bos, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.OyuncuHasarAldi) > 0, "Kanmayan bocek calidaki oyuncuya vurmali");
            Dogrula(!sim.Gizli && sim.PusuKalan <= 0f, "Vurulan oyuncu aciga cikmali, pusu kazanmamali");
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.CalidanCikildi && o.Deger == (int)CalidanCikis.Vuruldu), "Cikis nedeni bildirilmeli");
        }

        private static void CaliBesSaniyedeDolarSekizSaniyeBeklerTesti()
        {
            DalgaSavasSimulasyonu sim = CaliSahnesi();
            var olaylar = new List<DalgaOlayi>();
            CaliyaGir(sim, olaylar);
            int kare = 0;
            while (sim.Gizli && kare < 600) { Ilerle(sim, 1, HareketNiyeti.Bos, olaylar); kare++; }
            Yakin(kare * Adimlik, 5f, 0.04f, "Cali 5 sn gizlemeli");
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.CalidanCikildi && o.Deger == (int)CalidanCikis.Doldu), "Dolma olayi gelmeli");
            Dogrula(!sim.Calilar[0].Hazir, "Dolan cali beklemeye girmeli");
            kare = 0;
            while (Say(olaylar, DalgaOlayTuru.CaliHazir) == 0 && kare < 900) { Ilerle(sim, 1, HareketNiyeti.Bos, olaylar); kare++; Dogrula(!sim.Gizli, "Beklemedeki cali gizlememeli"); }
            Yakin(kare * Adimlik, 8f, 0.04f, "Bekleme 8 sn olmali");
            Ilerle(sim, 60, HareketNiyeti.Bos);
            Dogrula(!sim.Gizli, "Icinde bekleyen oyuncu cikmadan yeniden gizlenmemeli");
            Ilerle(sim, 30, Yuru(new SimVektor2(-1f, 0f), 1f));
            CaliyaGir(sim);

            // Erken çıkış da beklemeyi başlatır: girip çıkarak pusu biriktirilemez.
            CalidanAyril(sim, new SimVektor2(-1f, 0f));
            Yakin(sim.Calilar[0].BeklemeKalan, 8f, 0.04f, "Erken cikis da beklemeye sokar");
            Ilerle(sim, 30, Yuru(new SimVektor2(1f, 0f), 1f));
            Dogrula(!sim.Gizli, "Beklemedeki caliya donen gizlenmemeli");
        }

        private static void CalidanCikincaFarkEdilirTesti()
        {
            DalgaSavasSimulasyonu sim = CaliSahnesi();
            DusmanVarligi yakin = Yuruyen(sim, 9001, new SimVektor2(-2.5f, 0f)), uzak = Yuruyen(sim, 9002, new SimVektor2(-15f, 0f));
            CaliyaGir(sim);
            Ilerle(sim, 60, HareketNiyeti.Bos);
            Dogrula(yakin.Algi != DusmanAlgisi.Takip && uzak.Algi != DusmanAlgisi.Takip, "Ikisi de aramali");
            uzak.Hiz = 0f;
            CalidanAyril(sim, new SimVektor2(1f, 0f));
            Ilerle(sim, 2, HareketNiyeti.Bos);
            Dogrula(yakin.Algi == DusmanAlgisi.Takip, "Yakindaki bocek gorunen oyuncuyu fark etmeli");
            Dogrula(uzak.Algi != DusmanAlgisi.Takip, "Uzaktaki hemen bilmemeli");
            sim.Dusmanlar.Remove(uzak);
            DusmanVarligi d = Yuruyen(sim, 9003, new SimVektor2(-15f, 0f));
            d.Algi = DusmanAlgisi.Devriye;
            d.AlgiKalan = sim.Sabitler.DevriyeSuresi;
            d.AramaYeri = d.Konum;
            Ilerle(sim, (int)(sim.Sabitler.DevriyeSuresi * 60f) + 3, HareketNiyeti.Bos);
            Dogrula(d.Algi == DusmanAlgisi.Takip, "Devriye sonsuz surmemeli");
        }

        private static DusmanVarligi Uyuyan(DalgaSavasSimulasyonu sim, int id, SimVektor2 konum, int can = 5000)
        {
            DusmanVarligi d = Yuruyen(sim, id, konum, can);
            d.Algi = DusmanAlgisi.Uyku;
            d.AlgiKalan = 1000f;
            return d;
        }

        private static int UyanmaNedeniBul(List<DalgaOlayi> olaylar, int id)
        {
            DalgaOlayi o = olaylar.Find(x => x.Tur == DalgaOlayTuru.DusmanUyandi && x.HedefId == id);
            return o.HedefId == id ? o.Deger : -1;
        }

        private static void UyuyanNedeneGoreUyanirTesti()
        {
            // Oyuncu +Y'ye bakar: arkadaki uyuyan karanlıkta, öndeki ışıkta kalır.
            DalgaSavasSimulasyonu sim = CaliSahnesi(uyku: true);
            DusmanVarligi arka = Uyuyan(sim, 9001, new SimVektor2(0f, -5f));
            var olaylar = new List<DalgaOlayi>();
            SimVektor2 yer = arka.Konum;
            Ilerle(sim, 120, HareketNiyeti.Bos, olaylar);
            Dogrula(arka.Algi == DusmanAlgisi.Uyku && arka.Konum.Equals(yer), "Karanliktaki uyuyan kipirdamamali");
            Dogrula(sim.NisanHedefi == null, "Fener uyuyana kendiliginden kilitlenmemeli");

            DusmanVarligi on = Uyuyan(sim, 9002, new SimVektor2(0f, 5f)), komsu = Uyuyan(sim, 9003, new SimVektor2(0.8f, -6.8f));
            int kare = 0;
            while (on.Algi == DusmanAlgisi.Uyku && kare < 120) { Ilerle(sim, 1, HareketNiyeti.Bos, olaylar); kare++; }
            Yakin(kare * Adimlik, sim.Sabitler.UykuIsik, 0.04f, "Isikta kalan uyanmali");
            Dogrula(UyanmaNedeniBul(olaylar, 9002) == (int)UyanmaNedeni.Isik, "Neden isik olmali");
            SimVektor2 uyandigi = on.Konum;
            Ilerle(sim, 12, HareketNiyeti.Bos);
            Dogrula(on.Konum.Equals(uyandigi), "Uyanan once silkinmeli");
            Ilerle(sim, 60, HareketNiyeti.Bos);
            Dogrula(SimVektor2.Mesafe(on.Konum, sim.OyuncuKonum) < 4.5f, "Uyanan bocek saldiriya gecmeli");
            on.Hayatta = false;

            // Yaklaşma: sırtından sokulan oyuncu; komşusu da uyanır.
            arka.Konum = sim.OyuncuKonum + new SimVektor2(0f, -1.6f);
            komsu.Konum = arka.Konum + new SimVektor2(0.5f, -1.8f);
            Ilerle(sim, 1, HareketNiyeti.Bos, olaylar);
            Dogrula(UyanmaNedeniBul(olaylar, 9001) == (int)UyanmaNedeni.Yakinlik && UyanmaNedeniBul(olaylar, 9003) == (int)UyanmaNedeni.Surusu, "Cok yaklasinca suruyle uyanmali");
        }

        private static void JeneratorVeKasaUyuyanlariUyandirirTesti()
        {
            SektorHaritasi h = AcikHarita();
            h.UyuyanSuru = h.TurRitmi = h.AkilliSuru = true;
            h.Kasalar = new[] { new SimVektor2(0f, -9f) };
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Bekci(sim);
            DusmanVarligi yakin = Uyuyan(sim, 9001, new SimVektor2(0f, -13f)), uzak = Uyuyan(sim, 9002, new SimVektor2(0f, -16f)), dibinde = Uyuyan(sim, 9003, new SimVektor2(0.9f, -9f));
            var olaylar = new List<DalgaOlayi>();
            Ilerle(sim, 60, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.Kasalar[0].Durum == KasaDurumu.Hazir, "Uyuyan bocek fitil yakmamali");
            dibinde.Hayatta = false;
            Ekle(sim, 9004, DusmanTuru.Bit, new SimVektor2(1f, -9f), 5000);
            Ilerle(sim, 60, HareketNiyeti.Bos, olaylar);
            Dogrula(UyanmaNedeniBul(olaylar, 9001) == (int)UyanmaNedeni.Kasa, "Yakindaki patlama uyandirmali");
            Dogrula(uzak.Algi == DusmanAlgisi.Uyku, "Uzaktaki uyumayi surdurmeli");

            SektorHaritasi f = SektorHaritasi.FideTezgahi();
            f.UyuyanSuru = true;
            var kusatma = new DalgaSavasSimulasyonu { Harita = f };
            kusatma.Baslat(SilahTuru.KokCekici);
            SektorDalgasi(4, null, kusatma);
            kusatma.SaldiriKapali = true;
            DusmanVarligi u = null;
            for (int i = 0; i < 600 && !kusatma.JeneratorUyandi; i++)
            {
                HepsiniKaldir(kusatma);
                if (u == null) u = Uyuyan(kusatma, 9001, new SimVektor2(0f, 14f));
                u.Hayatta = true;
                Dogrula(u.Algi == DusmanAlgisi.Uyku, "Jenerator acilmadan uyanmamali");
                kusatma.Adim(Adimlik, Git(kusatma, kusatma.JeneratorKonum), olaylar);
            }
            Dogrula(kusatma.JeneratorUyandi && UyanmaNedeniBul(olaylar.FindAll(o => o.Deger == (int)UyanmaNedeni.Jenerator), 9001) == (int)UyanmaNedeni.Jenerator, "Jenerator butun haritayi uyandirmali");
        }

        private static void OrmanUyuyanSuruDalgayiKilitlemezTesti()
        {
            var sim = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.OrmanGecidi(), FenerKisiti = true, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            var olaylar = new List<DalgaOlayi>();
            int enCok = 0;
            // Oyuncu kıpırdamaz; uyanıklar elenir. Yalnız uyuyanlar kalınca dalga yine de ilerlemeli.
            for (int i = 0; i < 60 * 90 && sim.DalgaNo < 4; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                foreach (DusmanVarligi d in sim.Dusmanlar) { d.TemasHasari = 0; if (d.Algi != DusmanAlgisi.Uyku) d.Hayatta = false; }
                enCok = Math.Max(enCok, sim.UyuyanSayisi);
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            }
            Dogrula(sim.DalgaNo == 4, "Uyuyanlar dalgayi kilitlememeli: " + sim.DalgaNo);
            Dogrula(enCok >= 3 && Say(olaylar, DalgaOlayTuru.DusmanUyandi) >= 6, $"Ilk uc dalgada uyuyan suruler olmali: {enCok}, {Say(olaylar, DalgaOlayTuru.DusmanUyandi)}");
            Dogrula(Say(olaylar, DalgaOlayTuru.DusmanDogdu) > Say(olaylar, DalgaOlayTuru.DusmanUyandi) * 2, "Yalniz bir kismi uyumali");
        }

        /// <summary>Çalıdan çıkıp hedefe ilk vuruş; dönüş: hedefin kaybettiği can.</summary>
        private static int PusuVurusu(SilahTuru silah, bool cali, out DusmanVarligi d, out List<DalgaOlayi> olaylar, DusmanTuru tur = DusmanTuru.Bit)
        {
            DalgaSavasSimulasyonu sim = CaliSahnesi(silah);
            olaylar = new List<DalgaOlayi>();
            if (cali) CaliyaGir(sim); else { sim.Harita.Calilar = new SimVektor2[0]; sim.Baslat(silah); Bekci(sim); Ilerle(sim, 24, Yuru(new SimVektor2(1f, 0f), 1f)); }
            Ilerle(sim, 6, HareketNiyeti.Bos);
            for (int i = 0; i < 90 && (cali ? sim.Gizli : i < 20); i++) Ilerle(sim, 1, Yuru(new SimVektor2(0f, 1f), 1f), olaylar);
            d = Ekle(sim, 9001, tur, sim.OyuncuKonum + new SimVektor2(0f, 1.3f), 5000);
            sim.SaldiriKapali = false;
            for (int i = 0; i < 60 && d.Can == 5000; i++) Ilerle(sim, 1, HareketNiyeti.Bos, olaylar);
            return 5000 - d.Can;
        }

        private static void PusuIlkVurusuKatlarVeSersemletirTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni })
            {
                int duz = PusuVurusu(silah, false, out DusmanVarligi a, out List<DalgaOlayi> duzOlay);
                int pusu = PusuVurusu(silah, true, out DusmanVarligi b, out List<DalgaOlayi> pusuOlay);
                Dogrula(duz > 0 && pusu == duz * 2, $"{silah}: pusu tam iki kat olmali: {duz} -> {pusu}");
                Dogrula(a.SersemKalan <= 0f && b.SersemKalan > 0.7f && b.SersemKalan <= 0.8f, $"{silah}: pusu 0,8 sn sersemletmeli: {b.SersemKalan:0.00}");
                Dogrula(Say(duzOlay, DalgaOlayTuru.PusuVurusu) == 0 && Say(pusuOlay, DalgaOlayTuru.PusuVurusu) == 1, "Pusu tek olay vermeli");
            }

            // Yalnız ilk saldırı katlanır.
            DalgaSavasSimulasyonu sim = CaliSahnesi();
            CaliyaGir(sim);
            CalidanAyril(sim, new SimVektor2(0f, 1f));
            DusmanVarligi d = Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(0f, 2f), 5000);
            sim.SaldiriKapali = false;
            var olaylar = new List<DalgaOlayi>();
            Ilerle(sim, 60 * 3, HareketNiyeti.Bos, olaylar);
            List<DalgaOlayi> vurus = olaylar.FindAll(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && o.HedefId == 9001);
            Dogrula(vurus.Count >= 3 && vurus[0].Deger == sim.IgneHasari * 2 && vurus[1].Deger == sim.IgneHasari, "Ikinci vurus olagan hasara donmeli");
            Dogrula(Say(olaylar, DalgaOlayTuru.PusuVurusu) == 1 && d.Hayatta, "Tek pusu vurusu olmali");
        }

        private static void PusuSkiliKatlarBossSersemlemezTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni })
            {
                DalgaSavasSimulasyonu sim = CaliSahnesi(silah);
                CaliyaGir(sim);
                // Fener +X'e döner; skil çalının içinden atılır.
                DusmanVarligi d = Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(2.4f, 0f), 5000);
                d.Algi = DusmanAlgisi.Arama;
                d.AramaYeri = d.Konum;
                Ilerle(sim, 30, HareketNiyeti.Bos);
                DusmanVarligi boss = Ekle(sim, 9002, DusmanTuru.Tokmak, d.Konum + new SimVektor2(0.6f, 0f), 5000);
                var olaylar = new List<DalgaOlayi>();
                Dogrula(sim.Gizli && sim.SkilKullan(), "Calidan skil kullanilabilmeli");
                Ilerle(sim, 12, HareketNiyeti.Bos, olaylar);
                Dogrula(!sim.Gizli && sim.PusuKalan <= 0f, "Skil gizliligi bozar ve pusuyu harcar");
                DalgaOlayi ilk = olaylar.Find(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && o.HedefId == 9001);
                Dogrula(ilk.Deger == sim.SkilHasari * 2, $"{silah}: pusu skili iki kat olmali: {ilk.Deger} / {sim.SkilHasari}");
                DalgaOlayi bossVurus = olaylar.Find(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && o.HedefId == 9002);
                Dogrula(bossVurus.Deger == sim.SkilHasari * 2 && boss.SersemKalan <= 0f, $"{silah}: boss iki kat hasar alir ama sersemlemez");
                Dogrula(d.SersemKalan > 0f, "Kucuk bocek sersemlemeli");
            }
        }

        private static void PusuSuresiGecinceVeDolanCalidaYokTesti()
        {
            DalgaSavasSimulasyonu sim = CaliSahnesi();
            var olaylar = new List<DalgaOlayi>();
            CaliyaGir(sim);
            CalidanAyril(sim, new SimVektor2(0f, 1f));
            Yakin(sim.PusuKalan, 1.2f, 0.001f, "Pencere 1,2 sn olmali");
            Ilerle(sim, 74, HareketNiyeti.Bos);
            Dogrula(sim.PusuKalan <= 0f, "Pencere kapanmali");
            Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum + new SimVektor2(0f, 2f), 5000);
            sim.SaldiriKapali = false;
            Ilerle(sim, 30, HareketNiyeti.Bos, olaylar);
            Dogrula(Say(olaylar, DalgaOlayTuru.DusmanVuruldu) > 0 && Say(olaylar, DalgaOlayTuru.PusuVurusu) == 0, "Gec kalan vurus pusu olmamali");

            sim = CaliSahnesi();
            CaliyaGir(sim);
            Ilerle(sim, 60 * 5 + 6, HareketNiyeti.Bos);
            Dogrula(!sim.Gizli && sim.PusuKalan <= 0f, "Dolan cali pusu vermemeli");
        }

        private static void SarjYalnizHalkadaIslerTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            h.Baslangic = new SimVektor2(1.4f, 8.4f);
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            SektorDalgasi(4, null, sim);
            var olaylar = new List<DalgaOlayi>();
            KusatmayiBaslat(sim, olaylar);
            Action<int, Func<HareketNiyeti>> kos = (kare, niyet) => { for (int i = 0; i < kare; i++) { HepsiniKaldir(sim); sim.Adim(Adimlik, niyet(), olaylar); } };
            kos(60, () => HareketNiyeti.Bos);
            float icerde = sim.JeneratorSarj;
            Dogrula(icerde > 0.9f && !sim.SarjBekliyor, $"Halkada sarj islemeli: {icerde:0.00}");

            // Terastaki çalıya kaçan oyuncu sayacı işletemez.
            kos(90, () => Git(sim, h.Calilar[4]));
            Dogrula(sim.Gizli && sim.SarjBekliyor, "Oyuncu halka disindaki calida olmali");
            float disarda = sim.JeneratorSarj;
            int dogan = Say(olaylar, DalgaOlayTuru.DusmanDogdu) + sim.BekleyenDusmanSayisi;
            kos(60 * 4, () => HareketNiyeti.Bos);
            Yakin(sim.JeneratorSarj, disarda, 0.0001f, "Halka disinda sarj ne islemeli ne silinmeli");
            Dogrula(Say(olaylar, DalgaOlayTuru.DusmanDogdu) + sim.BekleyenDusmanSayisi == dogan, "Halka disinda takviye eklenmemeli");
            for (int i = 0; i < 60 * 60 && !sim.JeneratorTamamlandi; i++) kos(1, () => sim.SarjBekliyor ? Git(sim, sim.JeneratorKonum) : HareketNiyeti.Bos);
            Dogrula(sim.JeneratorTamamlandi, "Donen oyuncu kusatmayi bitirebilmeli");

            // Fide Tezgâhı eski kuralda: eşik geçildikten sonra yer önemsiz.
            DalgaSavasSimulasyonu eski = SektorDalgasi(4);
            KusatmayiBaslat(eski, null);
            for (int i = 0; i < 60; i++) { HepsiniKaldir(eski); eski.Adim(Adimlik, Git(eski, SimVektor2.Sifir)); }
            float once = eski.JeneratorSarj;
            for (int i = 0; i < 60; i++) { HepsiniKaldir(eski); eski.Adim(Adimlik, HareketNiyeti.Bos); }
            Dogrula(!eski.SarjBekliyor && SimVektor2.Mesafe(eski.OyuncuKonum, eski.JeneratorKonum) > eski.JeneratorErisimi, "Eski haritada bekleme olmamali");
            Yakin(eski.JeneratorSarj - once, 1f, 0.02f, "Eski haritada uzakta da sarj islemeli");
        }

        private static void EskiHaritadaGizlenmeYokTesti()
        {
            SektorHaritasi f = SektorHaritasi.FideTezgahi();
            Dogrula(f.Calilar.Length == 0 && !f.UyuyanSuru && !f.SarjHalkada, "Fide Tezgahi bayraklari kapali olmali");
            var olaylar = new List<DalgaOlayi>();
            var sim = new DalgaSavasSimulasyonu { Harita = f, FenerKisiti = true };
            sim.Baslat(SilahTuru.IgneTufegi, olaylar);
            for (int i = 0; i < 60 * 40 && sim.Durum != SavasDurumu.Yenilgi; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                foreach (DusmanVarligi d in sim.Dusmanlar) { d.TemasHasari = 0; Dogrula(d.Algi == DusmanAlgisi.Takip, "Eski haritada herkes takipte olmali"); }
                sim.Adim(Adimlik, Yuru(new SimVektor2((float)Math.Sin(i * 0.02f), (float)Math.Cos(i * 0.013f))), olaylar);
            }
            Dogrula(!olaylar.Exists(o => o.Tur >= DalgaOlayTuru.CaliyaGirildi), "Eski haritada yeni olay gelmemeli");
        }

        private static void OrmanBolumuMenudenSecilirTesti()
        {
            var kayit = new KaliciKayit();
            Dogrula(kayit.BolumAcikMi("G") && kayit.BolumSec("G"), "Orman bastan secilebilir olmali");
            Dogrula(kayit.SeciliBolum.SahneAdi == "OrmanGecidi_Savas" && kayit.SeciliBolum.Ad == SektorHaritasi.OrmanGecidi().Ad, "Kart Orman sahnesini acmali");
            Dogrula(KaliciKayit.Oku(kayit.Yaz()).SeciliBolum.Id == "G", "Secim kalici olmali");
            BolumTanimi r = Bolumler.Tumu[0], a = Bolumler.Tumu[1], g = Bolumler.Tumu[3];
            Dogrula(r.SahneAdi == "CamSera_Savas" && Bolumler.SahneBolumu("CamSera_Savas", a) == a && Bolumler.SahneBolumu("CamSera_Savas", g) == r, "Cam Sera sahnesi kendi bolumlerinde kalmali");
            Dogrula(Bolumler.SahneBolumu("OrmanGecidi_Savas", r) == g && Bolumler.SahneBolumu("Baska", a) == a, "Dogrudan acilan Orman kendi bolumuyle kosmali");
        }
    }
}

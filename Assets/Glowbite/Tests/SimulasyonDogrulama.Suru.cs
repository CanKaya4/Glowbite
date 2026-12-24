using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Orman Geçidi haritası ve akıllı sürü: çevreleme, 0,35 sn gerilme ve kısa hamle.
    public static partial class SimulasyonDogrulama
    {
        private static void SuruTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("SuruVerisiUyumTesti", () => SuruVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("OrmanGecidiVerisiUyumTesti", () => OrmanGecidiVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("OrmanGecidiYoluAcikTesti", OrmanGecidiYoluAcikTesti, ref gecen);
            Calistir("OrmanAdilDogusVeDalgaAkisiTesti", OrmanAdilDogusVeDalgaAkisiTesti, ref gecen);
            Calistir("OrmanTokmakMerdiveniCikarTesti", OrmanTokmakMerdiveniCikarTesti, ref gecen);
            Calistir("OrmanKusatmasiKaidedenBaslarTesti", OrmanKusatmasiKaidedenBaslarTesti, ref gecen);
            Calistir("SuruYandanCevrelerTesti", SuruYandanCevrelerTesti, ref gecen);
            Calistir("YakinHamleOnceUyarirSonraVururTesti", YakinHamleOnceUyarirSonraVururTesti, ref gecen);
            Calistir("YakinHamledenYanaKacilirTesti", YakinHamledenYanaKacilirTesti, ref gecen);
            Calistir("YakinHamleSiraylaGelirTesti", YakinHamleSiraylaGelirTesti, ref gecen);
            Calistir("AgirDarbeVeSkilYakinHamleyiBozarTesti", AgirDarbeVeSkilYakinHamleyiBozarTesti, ref gecen);
            Calistir("EskiHaritadaYakinHamleYokTesti", EskiHaritadaYakinHamleYokTesti, ref gecen);
            Calistir("AkilliSuruTekrarlanabilirTesti", AkilliSuruTekrarlanabilirTesti, ref gecen);
        }

        private static DalgaSavasSimulasyonu SuruSahnesi(bool akilli = true)
        {
            SektorHaritasi h = AcikHarita();
            h.AkilliSuru = akilli;
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            return sim;
        }

        private static void SuruVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "flankDegrees", s.SuruYanAci }, { "flankNear", s.SuruYakin }, { "flankFar", s.SuruUzak }, { "waitRadius", s.SuruBeklemeYaricapi },
                { "closeRange", s.YakinHamleMenzil }, { "closeWarn", s.YakinHamleUyari }, { "closeLength", s.YakinHamleUzunluk }, { "closeSpeed", s.YakinHamleHizi },
                { "closeCooldown", s.YakinHamleSoguma }, { "closeRecover", s.YakinHamleToparlanma }, { "closeMaxAtOnce", s.YakinHamleEnCok }, { "closeSpacing", s.YakinHamleAraligi }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
                Yakin(kv.Value, JsonSayiOku(json, "\"swarm\"\\s*:\\s*\\{[^}]*\"" + kv.Key + "\"\\s*:\\s*([0-9.]+)", kv.Key), 0.0001f, "swarm." + kv.Key);
            // Kaçış payı: uyarı süresinde yana koşan oyuncu en iri hamleden bile çıkar.
            Dogrula(s.OyuncuHiz * s.YakinHamleUyari > s.OyuncuYaricap + 0.68f * 0.7f, "Kisa uyari yana kacmaya yetmeli");
        }

        private static void OrmanGecidiVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "orman_gecidi.json");
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            DiziEsit(SayiDizisi(json, "halfSize"), new List<float> { h.YariGenislik, h.YariDerinlik }, "halfSize");
            DiziEsit(SayiDizisi(json, "start"), Duz(h.Baslangic), "start");
            DiziEsit(SayiDizisi(json, "generator"), Duz(h.Jenerator), "generator");
            DiziEsit(SayiDizisi(json, "reward"), Duz(h.Odul), "reward");
            DiziEsit(SayiDizisi(json, "spine"), Duz(SektorHaritasi.OrmanOmurga), "spine");
            DiziEsit(SayiDizisi(json, "stairs"), new List<float> { SektorHaritasi.OrmanMerdivenYari, SektorHaritasi.OrmanMerdivenAlt, SektorHaritasi.OrmanMerdivenUst }, "stairs");
            DiziEsit(SayiDizisi(json, "arch"), new List<float> { SektorHaritasi.OrmanKemerSol, SektorHaritasi.OrmanKemerSag, SektorHaritasi.OrmanKemerAlt, SektorHaritasi.OrmanKemerUst }, "arch");
            DiziEsit(SayiDizisi(json, "beyondArch"), new List<float> { SektorHaritasi.OrmanArkaSol, SektorHaritasi.OrmanArkaSag }, "beyondArch");
            DiziEsit(SayiDizisi(json, "gates"), Duz(h.Girisler), "gates");
            DiziEsit(SayiDizisi(json, "nests"), Duz(h.Yuvalar), "nests");
            DiziEsit(SayiDizisi(json, "crates"), Duz(h.Kasalar), "crates");
            DiziEsit(SayiDizisi(json, "bushes"), Duz(h.Calilar), "bushes");
            DiziEsit(SayiDizisi(json, "copper"), Duz(h.BakirHatlar[0]), "copper");
            foreach (var (ad, deger) in new[] { ("generatorReach", h.JeneratorErisim), ("generatorBody", SektorHaritasi.OrmanKaide), ("northLine", h.KuzeyY),
                ("pathHalf", SektorHaritasi.OrmanPatikaYari), ("terraceHalf", SektorHaritasi.OrmanTerasYari), ("siegeWave", h.KusatmaDalgasi), ("extraWaves", h.EkDalga) })
                Yakin(deger, JsonSayiOku(json, "\"" + ad + "\"\\s*:\\s*([0-9.]+)", ad), 0.001f, ad);
        }

        /// <summary>Başlangıçtan <paramref name="pay"/> yarıçaplı gövdeyle gezilebilen hücreler.</summary>
        private static Func<SimVektor2, bool> Gezilebilir(SektorHaritasi h, float pay)
        {
            const float Hucre = 0.25f;
            int en = (int)(h.YariGenislik * 2f / Hucre), boy = (int)(h.YariDerinlik * 2f / Hucre);
            var gezildi = new bool[en * boy];
            Func<SimVektor2, int> indeks = p => (int)((p.Y + h.YariDerinlik) / Hucre) * en + (int)((p.X + h.YariGenislik) / Hucre);
            var kuyruk = new Queue<int>();
            kuyruk.Enqueue(indeks(h.Baslangic));
            gezildi[indeks(h.Baslangic)] = true;
            while (kuyruk.Count > 0)
            {
                int c = kuyruk.Dequeue();
                foreach (int y in new[] { c - 1, c + 1, c - en, c + en })
                {
                    if (y < 0 || y >= gezildi.Length || gezildi[y]) continue;
                    if (Aciklik(h, new SimVektor2(-h.YariGenislik + (y % en + 0.5f) * Hucre, -h.YariDerinlik + (y / en + 0.5f) * Hucre)) < pay) continue;
                    gezildi[y] = true;
                    kuyruk.Enqueue(y);
                }
            }
            return p => gezildi[indeks(p)];
        }

        private static void OrmanGecidiYoluAcikTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            Func<SimVektor2, bool> kucuk = Gezilebilir(h, 0.6f), boss = Gezilebilir(h, 1.4f);
            var hedefler = new List<SimVektor2> { h.Odul };
            hedefler.AddRange(h.Girisler);
            hedefler.AddRange(h.Yuvalar);
            hedefler.AddRange(h.Kasalar);
            foreach (SimVektor2 p in hedefler) Dogrula(kucuk(p), $"{p} patikadan ulasilir olmali");
            Dogrula(boss(new SimVektor2(0f, -14.5f)) && boss(new SimVektor2(0f, 3.8f)) && boss(new SimVektor2(2f, 8f)), "Tokmak guney girisinden merdivenle terasa sigmali");
            Dogrula(!kucuk(new SimVektor2(3.5f, 3.8f)) && !kucuk(new SimVektor2(-5.5f, -8f)) && !kucuk(h.Jenerator), "Merdiven yani, ucurum ve kaide kapali olmali");

            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.JeneratorKonum.Equals(h.Jenerator), "Jenerator kaidesinden itilmemeli");
        }

        // Gezgin oyuncu iki uç arasında yürür; her doğuş denetlenir ve boss dalgasına kadar akış kilitlenmez.
        private static void OrmanAdilDogusVeDalgaAkisiTesti()
        {
            int giris = 0, yuva = 0, enCokDalga = 0, yakin = 0;
            for (int tohum = 1; tohum <= 6; tohum++)
            {
                var rnd = new Random(tohum);
                SektorHaritasi h = SektorHaritasi.OrmanGecidi();
                var sim = new DalgaSavasSimulasyonu { Harita = h, FenerKisiti = true };
                var olaylar = new List<DalgaOlayi>();
                sim.Baslat(tohum % 2 == 0 ? SilahTuru.IgneTufegi : SilahTuru.KokCekici, olaylar);
                var titreme = new Dictionary<int, float>();
                SimVektor2 yon = SimVektor2.Ileri;
                float t = 0f;
                for (int adim = 0; adim < 60 * 150 && sim.Durum != SavasDurumu.Zafer; adim++)
                {
                    foreach (DalgaOlayi o in olaylar)
                    {
                        if (o.Tur == DalgaOlayTuru.YakinHamleBasladi) yakin++;
                        if (o.Tur == DalgaOlayTuru.YuvaTitredi) titreme[o.HedefId] = t;
                        if (o.Tur != DalgaOlayTuru.DusmanDogdu) continue;
                        DusmanVarligi d = sim.Dusmanlar.Find(x => x.Id == o.HedefId);
                        float ara = SimVektor2.Mesafe(o.Hedef, sim.OyuncuKonum);
                        Dogrula((ara - d.Yaricap - sim.Sabitler.OyuncuYaricap) / d.Hiz >= 1.49f, "Ilk temas payi 1,5 sn olmali");
                        if (o.Deger == 1)
                        {
                            yuva++;
                            BocekYuvasi y = sim.Yuvalar.Find(v => v.Konum.Equals(o.Baslangic));
                            Dogrula(titreme.ContainsKey(y.Id) && t - titreme[y.Id] >= sim.Sabitler.YuvaUyari - 0.02f, "Yuva once titresmeli");
                        }
                        else
                        {
                            giris++;
                            Dogrula(ara >= sim.Sabitler.FenerMenzil - 0.1f, "Ortulu giris fener erisiminin disinda olmali");
                            Dogrula(d.Tur != DusmanTuru.Tokmak || o.Baslangic.Equals(h.Girisler[0]), "Tokmak dar kemerden dogmamali");
                        }
                    }
                    olaylar.Clear();
                    if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                    if (sim.Durum == SavasDurumu.Yenilgi) break;
                    if (adim % 50 == 0)
                    {
                        // Kuşatma dalgasında jeneratöre, diğerlerinde rastgele bir yere.
                        SimVektor2 hedef = sim.JeneratorHazir || sim.KusatmaSuruyor ? h.Jenerator : new SimVektor2((float)rnd.NextDouble() * 8f - 4f, (float)rnd.NextDouble() * 28f - 14f);
                        yon = (hedef - sim.OyuncuKonum).Normalize();
                        if ((sim.JeneratorHazir || sim.KusatmaSuruyor) && sim.OyuncuKonum.Y < 6.5f) yon = (new SimVektor2(SektorHaritasi.OrmanOmurgaX(sim.OyuncuKonum.Y + 1.5f), sim.OyuncuKonum.Y + 1.5f) - sim.OyuncuKonum).Normalize();
                    }
                    foreach (DusmanVarligi d in sim.Dusmanlar) d.TemasHasari = 0;
                    foreach (DusmanVarligi d in sim.Dusmanlar)
                        Dogrula(!d.Hayatta || d.Gomulu || Aciklik(h, d.Konum) > -0.05f, $"{d.Tur} zeminin disina cikmamali: {d.Konum}");
                    t += Adimlik;
                    sim.Adim(Adimlik, Yuru(yon), olaylar);
                }
                enCokDalga = Math.Max(enCokDalga, sim.DalgaNo);
            }
            Dogrula(giris > 15 && yuva > 40, $"Iki kaynak da kullanilmali: giris {giris}, yuva {yuva}");
            Dogrula(yakin > 20, "Bocekler gezgine kisa hamle yapmali: " + yakin);
            Dogrula(enCokDalga >= 5, "Akis kusatmayi gecip Tokmak dalgasina ulasmali: " + enCokDalga);
        }

        private static void OrmanTokmakMerdiveniCikarTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            h.Kasalar = new SimVektor2[0];
            h.Baslangic = new SimVektor2(2f, 8f);
            var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            DusmanVarligi boss = Ekle(sim, 9001, DusmanTuru.Tokmak, h.Girisler[0], 5000);
            boss.Yaricap = 1.35f;
            boss.Hiz = 1.55f;
            boss.TemasHasari = 0;
            boss.SaldiriSoguma = 999f;
            bool vardi = false;
            for (int i = 0; i < 60 * 30 && !vardi; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != boss) x.Hayatta = false;
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                vardi = SimVektor2.Mesafe(boss.Konum, sim.OyuncuKonum) < 2.2f;
            }
            Dogrula(vardi, $"Tokmak merdivende takilmamali: {boss.Konum}");
        }

        private static void OrmanKusatmasiKaidedenBaslarTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanGecidi();
            var sim = new DalgaSavasSimulasyonu { Harita = h };
            sim.Baslat(SilahTuru.IgneTufegi);
            Yakin(sim.JeneratorErisimi, 3.2f, 0.001f, "Erisim haritadan gelmeli");
            Dogrula(sim.JeneratorErisimi > SektorHaritasi.OrmanKaide + sim.Sabitler.OyuncuYaricap + 0.5f, "Kaidenin cevresinde kusatma alani kalmali");
            var eski = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.FideTezgahi() };
            eski.Baslat(SilahTuru.IgneTufegi);
            Yakin(eski.JeneratorErisimi, eski.Sabitler.JeneratorYaricap, 0.0001f, "Fide Tezgahi esigi degismemeli");
        }

        /// <summary>Aynı uzak noktadan art arda gelen altı böceğin, oyuncuya vardıklarındaki açı yayılımı.</summary>
        private static float Yayilim(bool akilli)
        {
            DalgaSavasSimulasyonu sim = SuruSahnesi(akilli);
            var suru = new List<DusmanVarligi>();
            for (int i = 0; i < 6; i++)
            {
                DusmanVarligi d = Ekle(sim, 9001 + i, DusmanTuru.Bit, new SimVektor2(0.1f * i, 9f + 0.7f * i), 5000);
                d.Hiz = 2.15f;
                d.Yaricap = 0.42f;
                d.TemasHasari = 0;
                suru.Add(d);
            }
            float enAz = 0f, enCok = 0f;
            var vardi = new HashSet<int>();
            for (int i = 0; i < 60 * 12 && vardi.Count < 6; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x.Id < 9000) x.Hayatta = false;
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                foreach (DusmanVarligi d in suru)
                {
                    SimVektor2 ara = d.Konum - sim.OyuncuKonum;
                    if (ara.Uzunluk > 2.6f || !vardi.Add(d.Id)) continue;
                    float aci = (float)(Math.Atan2(ara.X, ara.Y) * 180.0 / Math.PI);
                    enAz = Math.Min(enAz, aci);
                    enCok = Math.Max(enCok, aci);
                }
            }
            Dogrula(vardi.Count == 6, "Suru oyuncuya ulasmali: " + vardi.Count);
            return enCok - enAz;
        }

        private static void SuruYandanCevrelerTesti()
        {
            float akilli = Yayilim(true), eski = Yayilim(false);
            Dogrula(akilli > 70f, $"Suru oyuncuyu en az 70 derecelik yaydan sarmali: {akilli:0}");
            Dogrula(akilli > eski * 1.8f, $"Yayilim eski yuruyusten belirgin genis olmali: {akilli:0} / {eski:0}");
            Dogrula(DalgaSavasSimulasyonu.Serit(1) * DalgaSavasSimulasyonu.Serit(2) < 0f, "Ardisik bocekler ayri yanlara acilmali");
        }

        private static DusmanVarligi YakinBit(DalgaSavasSimulasyonu sim, int id, SimVektor2 ara, DusmanTuru tur = DusmanTuru.Bit)
        {
            DusmanVarligi d = Ekle(sim, id, tur, sim.OyuncuKonum + ara, 5000);
            d.Hiz = 2.15f;
            d.Yaricap = 0.42f;
            d.TemasHasari = 6;
            d.BakinisYon = (sim.OyuncuKonum - d.Konum).Normalize();
            return d;
        }

        private static void YakinHamleOnceUyarirSonraVururTesti()
        {
            DalgaSavasSimulasyonu sim = SuruSahnesi();
            DusmanVarligi d = YakinBit(sim, 9001, new SimVektor2(0f, 3f));
            var olaylar = new List<DalgaOlayi>();
            float t = 0f, uyari = -1f, hamle = -1f, hasar = -1f;
            for (int i = 0; i < 180 && hasar < 0f; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                olaylar.Clear();
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                t += Adimlik;
                foreach (DalgaOlayi o in olaylar)
                {
                    if (o.Tur == DalgaOlayTuru.YakinHamleHazirlandi) { uyari = t; Dogrula(d.SaldiriHazirliyor && d.YakinHamle, "Gerilme durumu okunmali"); }
                    if (o.Tur == DalgaOlayTuru.YakinHamleBasladi) hamle = t;
                    if (o.Tur == DalgaOlayTuru.OyuncuHasarAldi) hasar = t;
                }
            }
            Dogrula(uyari > 0f && hamle > uyari && hasar >= hamle, $"Sira uyari, hamle, hasar olmali: {uyari:0.00} {hamle:0.00} {hasar:0.00}");
            Yakin(hamle - uyari, sim.Sabitler.YakinHamleUyari, 0.03f, "Gerilme suresi");
            Dogrula(hasar - hamle < 0.3f, "Hamle kisa ve hizli olmali");
            Dogrula(sim.OyuncuCan == sim.OyuncuMaxCan - 6, "Hamle temas hasari kadar vurmali");

            // Dibindeyken de soğuma bitmeden ve uyarı vermeden vuramaz.
            olaylar.Clear();
            float bekleme = 0f;
            while (bekleme < 1.2f)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                bekleme += Adimlik;
            }
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.OyuncuHasarAldi), "Uyarisiz temas hasari kalmamali");
        }

        private static void YakinHamledenYanaKacilirTesti()
        {
            foreach (DusmanTuru tur in new[] { DusmanTuru.Bit, DusmanTuru.Kabuk })
            {
                DalgaSavasSimulasyonu sim = SuruSahnesi();
                DusmanVarligi d = YakinBit(sim, 9001, new SimVektor2(0f, 1.9f), tur);
                if (tur == DusmanTuru.Kabuk) d.Yaricap = 0.68f;
                var olaylar = new List<DalgaOlayi>();
                bool bitti = false;
                for (int i = 0; i < 90 && !bitti; i++)
                {
                    foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                    sim.Adim(Adimlik, d.YakinHamle ? Yuru(new SimVektor2(1f, 0f)) : HareketNiyeti.Bos, olaylar);
                    bitti = olaylar.Exists(o => o.Tur == DalgaOlayTuru.YakinHamleBasladi) && !d.YakinHamle;
                }
                Dogrula(bitti, tur + " hamlesini tamamlamali");
                Dogrula(sim.OyuncuCan == sim.OyuncuMaxCan, tur + " hamlesinden yana adimla kacilmali");
                Dogrula(d.ToparlanmaKalan > 0f && d.YakinSoguma > 0f, "Iskalayan bocek acik kalmali");
            }
        }

        private static void YakinHamleSiraylaGelirTesti()
        {
            DalgaSavasSimulasyonu sim = SuruSahnesi();
            for (int i = 0; i < 10; i++)
            {
                double a = i * Math.PI / 5.0;
                YakinBit(sim, 9001 + i, new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * 2f).TemasHasari = 0;
            }
            var olaylar = new List<DalgaOlayi>();
            float t = 0f, son = -1f;
            int uyari = 0, enCok = 0;
            for (int i = 0; i < 240; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x.Id < 9000) x.Hayatta = false;
                olaylar.Clear();
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                t += Adimlik;
                enCok = Math.Max(enCok, sim.Dusmanlar.FindAll(x => x.YakinHamle).Count);
                foreach (DalgaOlayi o in olaylar)
                {
                    if (o.Tur != DalgaOlayTuru.YakinHamleHazirlandi) continue;
                    if (son >= 0f) Dogrula(t - son >= sim.Sabitler.YakinHamleAraligi - 0.001f, $"Gerilmeler ayrik olmali: {t - son:0.000}");
                    son = t;
                    uyari++;
                }
            }
            Dogrula(uyari >= 8, "Kalabalik surekli hamle denemeli: " + uyari);
            Dogrula(enCok <= sim.Sabitler.YakinHamleEnCok, "Ayni anda en cok uc bocek hamlede olmali: " + enCok);
        }

        private static void AgirDarbeVeSkilYakinHamleyiBozarTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.KokCekici, SilahTuru.IgneTufegi })
            {
                SektorHaritasi h = AcikHarita();
                h.AkilliSuru = true;
                var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true, FenerKisiti = true };
                sim.Baslat(silah);
                DusmanVarligi d = YakinBit(sim, 9001, new SimVektor2(0f, 1.9f));
                var olaylar = new List<DalgaOlayi>();
                for (int i = 0; i < 60; i++)
                {
                    foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                    if (d.YakinHamle && sim.SkilHazir) sim.SkilKullan();
                }
                Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.YakinHamleHazirlandi), "Bocek gerilmeli");
                Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.YakinHamleBasladi) && !d.YakinHamle, silah + " skili hamleyi bozmali");
                Dogrula(sim.OyuncuCan == sim.OyuncuMaxCan, "Bozulan hamle vurmamali");
            }

            // Kök Sopası'nın sıradan darbesi de yeterince ağırdır.
            SektorHaritasi acik = AcikHarita();
            acik.AkilliSuru = true;
            var cekic = new DalgaSavasSimulasyonu { Harita = acik };
            cekic.Baslat(SilahTuru.KokCekici);
            DusmanVarligi b = YakinBit(cekic, 9001, new SimVektor2(0f, 1.6f));
            bool bozuldu = false;
            for (int i = 0; i < 120 && !bozuldu; i++)
            {
                foreach (DusmanVarligi x in cekic.Dusmanlar) if (x != b) x.Hayatta = false;
                bool gergin = b.YakinHamle && b.SaldiriHazirliyor;
                cekic.Adim(Adimlik, HareketNiyeti.Bos);
                bozuldu = gergin && !b.YakinHamle && b.YakinSoguma > 0f;
            }
            Dogrula(bozuldu, "Cekic darbesi gerilen bocegi durdurmali");
        }

        private static void EskiHaritadaYakinHamleYokTesti()
        {
            DalgaSavasSimulasyonu sim = SuruSahnesi(false);
            DusmanVarligi d = YakinBit(sim, 9001, new SimVektor2(0f, 1.2f));
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 60; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            }
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.YakinHamleHazirlandi), "Kisa hamle yalniz akilli suru haritasinda olmali");
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.OyuncuHasarAldi), "Eski haritada temas hasari surmeli");
            Dogrula(!SektorHaritasi.FideTezgahi().AkilliSuru && !SektorHaritasi.FideTezgahi().GirislerOrtulu, "Fide Tezgahi eski kurallarda kalmali");
        }

        private static void AkilliSuruTekrarlanabilirTesti()
        {
            Func<string> kos = () =>
            {
                var sim = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.OrmanGecidi(), FenerKisiti = true };
                sim.Baslat(SilahTuru.IgneTufegi);
                for (int i = 0; i < 60 * 20 && sim.Durum == SavasDurumu.DevamEdiyor; i++) sim.Adim(Adimlik, Yuru(new SimVektor2((float)Math.Sin(i * 0.02f), (float)Math.Cos(i * 0.013f))));
                string s = $"{sim.OyuncuKonum} {sim.OyuncuCan} {sim.OldurulenSayisi}";
                foreach (DusmanVarligi d in sim.Dusmanlar) s += $"|{d.Id} {d.Konum} {d.Can}";
                return s;
            };
            Dogrula(kos() == kos(), "Ayni girdi ayni sonucu vermeli");
        }
    }
}

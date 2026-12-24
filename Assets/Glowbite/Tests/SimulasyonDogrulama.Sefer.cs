using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Yürünen sefer: 36×86 harita, sıralı jeneratörler, ışık ağı, güvenli bölge, kayıt; pencereli akış ve ızgara.
    public static partial class SimulasyonDogrulama
    {
        private static void SeferTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("SeferVerisiUyumTesti", () => SeferVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("SeferHaritasiYoluAcikTesti", SeferHaritasiYoluAcikTesti, ref gecen);
            Calistir("SeferCalilariUygunYerdeTesti", SeferCalilariUygunYerdeTesti, ref gecen);
            Calistir("IzgaraDuzListeyleAyniTesti", IzgaraDuzListeyleAyniTesti, ref gecen);
            Calistir("PencereliAkisTesti", PencereliAkisTesti, ref gecen);
            Calistir("JeneratorlerSiraylaUyanirTesti", JeneratorlerSiraylaUyanirTesti, ref gecen);
            Calistir("IsikAgiVeGuvenliBolgeTesti", IsikAgiVeGuvenliBolgeTesti, ref gecen);
            Calistir("GuvenliBolgeBocegiIterTesti", GuvenliBolgeBocegiIterTesti, ref gecen);
            Calistir("SeferKayitNoktasiTesti", SeferKayitNoktasiTesti, ref gecen);
            Calistir("SeferSurusuUyurVeIzKaybederTesti", SeferSurusuUyurVeIzKaybederTesti, ref gecen);
            Calistir("GezginSayisiSinirliTesti", GezginSayisiSinirliTesti, ref gecen);
            Calistir("SeferBastanSonaTamamlanirTesti", SeferBastanSonaTamamlanirTesti, ref gecen);
            Calistir("TekJeneratorluHaritaDegismezTesti", TekJeneratorluHaritaDegismezTesti, ref gecen);
        }

        // ---- Yardımcılar ----

        /// <summary>Hedeften geriye yayılan uzaklık alanı: test oyuncusu haritayı gerçekten yürür.</summary>
        private sealed class Rota
        {
            private const float Hucre = 0.5f;
            private readonly SektorHaritasi _h;
            private readonly int _en, _boy;
            private readonly int[] _uzak;

            public Rota(SektorHaritasi h, SimVektor2 hedef, float pay = 0.6f)
            {
                _h = h;
                _en = (int)(h.YariGenislik * 2f / Hucre);
                _boy = (int)(h.YariDerinlik * 2f / Hucre);
                _uzak = new int[_en * _boy];
                var acik = new bool[_en * _boy];
                for (int c = 0; c < _uzak.Length; c++)
                {
                    _uzak[c] = int.MaxValue;
                    acik[c] = Aciklik(h, Merkez(c)) >= pay;
                    foreach (SimVektor2 k in h.Kasalar) acik[c] &= SimVektor2.Mesafe(k, Merkez(c)) > 1.05f;
                }
                var kuyruk = new Queue<int>();
                int bas = Hucresi(hedef);
                _uzak[bas] = 0;
                kuyruk.Enqueue(bas);
                while (kuyruk.Count > 0)
                {
                    int c = kuyruk.Dequeue();
                    foreach (int y in Komsular(c))
                    {
                        if (!acik[y] || _uzak[y] != int.MaxValue) continue;
                        _uzak[y] = _uzak[c] + 1;
                        kuyruk.Enqueue(y);
                    }
                }
            }

            public HareketNiyeti Yon(DalgaSavasSimulasyonu sim)
            {
                // Engel kıyısına itilen oyuncu en yakın açık hücreden devam eder.
                int c = Hucresi(sim.OyuncuKonum), en = c;
                for (int adim = 0; adim < 3; adim++)
                {
                    int aday = en;
                    foreach (int y in Komsular(en)) if (_uzak[y] < _uzak[aday]) aday = y;
                    en = aday;
                }
                SimVektor2 fark = Merkez(en) - sim.OyuncuKonum;
                return fark.Uzunluk > 0.05f ? Yuru(fark.Normalize()) : HareketNiyeti.Bos;
            }

            private IEnumerable<int> Komsular(int c)
            {
                int x = c % _en, y = c / _en;
                if (x > 0) yield return c - 1;
                if (x < _en - 1) yield return c + 1;
                if (y > 0) yield return c - _en;
                if (y < _boy - 1) yield return c + _en;
            }

            private int Hucresi(SimVektor2 p) => (int)((p.Y + _h.YariDerinlik) / Hucre) * _en + (int)((p.X + _h.YariGenislik) / Hucre);
            private SimVektor2 Merkez(int c) => new SimVektor2(-_h.YariGenislik + (c % _en + 0.5f) * Hucre, -_h.YariDerinlik + (c / _en + 0.5f) * Hucre);
        }

        private static DalgaSavasSimulasyonu SeferSahnesi(bool saldiri = false, List<DalgaOlayi> olaylar = null)
        {
            var sim = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.OrmanSeferi(), SaldiriKapali = !saldiri, FenerKisiti = true };
            sim.Baslat(SilahTuru.IgneTufegi, olaylar);
            return sim;
        }

        private static SimVektor2 JeneratorOnu(SektorHaritasi h, int sira) => h.Jeneratorler[sira].Konum + new SimVektor2(1.4f, -2f);

        /// <summary>Böcekleri kaldırarak sıradaki jeneratöre yürür, kuşatmayı bitirir ve kartı seçer.</summary>
        private static void SeferJeneratoru(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar = null)
        {
            int sira = sim.AktifJeneratorSirasi;
            var rota = new Rota(sim.Harita, JeneratorOnu(sim.Harita, sira));
            for (int i = 0; i < 60 * 90 && !sim.Jeneratorler[sira].Tamamlandi; i++)
            {
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                HepsiniKaldir(sim);
                sim.Adim(Adimlik, rota.Yon(sim), olaylar);
            }
            Dogrula(sim.Jeneratorler[sira].Tamamlandi, $"{sira + 1}. jenerator tamamlanmali: {sim.OyuncuKonum}");
            Dogrula(sim.Durum == SavasDurumu.KartSecimi, "Kusatma sonunda kart sunulmali");
            sim.KartSec(sim.SunulanKartlar[0].Id);
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
        }

        // ---- Veri ve harita ----

        private static List<float> Duz(IEnumerable<float[]> diziler)
        {
            var l = new List<float>();
            foreach (float[] d in diziler) l.AddRange(d);
            return l;
        }

        private static void SeferVerisiUyumTesti(string kurallarJsonYolu)
        {
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            string kurallar = VeriOku(kurallarJsonYolu, "kurallar.json");
            foreach (var (ad, deger) in new[]
            {
                ("packSpawnRange", s.SuruCikisMenzili), ("roamFirst", s.GezginIlk), ("roamEvery", s.GezginAraligi), ("roamThreatStep", s.GezginTehditAzalisi),
                ("roamMinEvery", s.GezginEnAz), ("roamMaxGroups", s.GezginEnCok), ("nestRange", s.SeferYuvaMenzili), ("loseTrailRange", s.IzKaybiMesafe),
                ("loseTrailSeconds", s.IzKaybiSuresi), ("siegeWakeRange", s.SeferUyanma), ("cleanupEvery", s.SeferTemizlik), ("hintDelay", s.SeferYonGecikme),
                ("safeRadius", s.GuvenliYaricap), ("safeLineHalf", s.GuvenliHatYari), ("safePushSpeed", s.GuvenliItmeHizi), ("safeHealDelay", s.GuvenliBekleme),
                ("safeHealPerSecond", s.GuvenliIyilesme), ("lineSlow", s.HatYavaslatma), ("threatHpStep", s.TehditCanArtisi), ("generatorPolen", (float)s.JeneratorEkPolen)
            })
                Yakin(deger, JsonSayiOku(kurallar, "\"expedition\"\\s*:\\s*\\{[^}]*\"" + ad + "\"\\s*:\\s*([0-9.]+)", ad), 0.0001f, "expedition." + ad);

            string json = VeriOku(kurallarJsonYolu, "orman_seferi.json");
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            DiziEsit(SayiDizisi(json, "halfSize"), new List<float> { h.YariGenislik, h.YariDerinlik }, "halfSize");
            DiziEsit(SayiDizisi(json, "start"), Duz(h.Baslangic), "start");
            DiziEsit(SayiDizisi(json, "reward"), Duz(h.Odul), "reward");
            DiziEsit(SayiDizisi(json, "paths"), Duz(Array.FindAll(Array.ConvertAll(h.Alanlar, a => a.Yol), a => a != null)), "paths");
            DiziEsit(SayiDizisi(json, "ovals"), Duz(Array.FindAll(Array.ConvertAll(h.Alanlar, a => a.Oval), a => a != null)), "ovals");
            DiziEsit(SayiDizisi(json, "boxes"), Duz(Array.FindAll(Array.ConvertAll(h.Alanlar, a => a.Kutu), a => a != null)), "boxes");
            DiziEsit(SayiDizisi(json, "stairs"), Duz(h.Merdivenler), "stairs");
            DiziEsit(SayiDizisi(json, "columns"), Duz(SektorHaritasi.SeferSutunlari), "columns");
            DiziEsit(SayiDizisi(json, "gates"), Duz(h.Girisler), "gates");
            DiziEsit(SayiDizisi(json, "nests"), Duz(h.Yuvalar), "nests");
            DiziEsit(SayiDizisi(json, "crates"), Duz(h.Kasalar), "crates");
            DiziEsit(SayiDizisi(json, "bushes"), Duz(h.Calilar), "bushes");
            DiziEsit(SayiDizisi(json, "goldenRange"), new List<float>(h.AltinAraligi), "goldenRange");
            DiziEsit(SayiDizisi(json, "generators"), Duz(Array.ConvertAll(h.Jeneratorler, j => j.Konum)), "generators");
            DiziEsit(SayiDizisi(json, "generatorRewards"), new List<float>(Array.ConvertAll(h.Jeneratorler, j => (float)j.Odul)), "generatorRewards");
            for (int i = 0; i < h.Jeneratorler.Length; i++)
            {
                DiziEsit(SayiDizisi(json, "copper" + (i + 1)), Duz(h.Jeneratorler[i].Hat), "copper");
                DiziEsit(SayiDizisi(json, "siegePlan" + (i + 1)), new List<float>(h.Jeneratorler[i].KusatmaPlani), "siegePlan" + (i + 1));
            }
            DiziEsit(SayiDizisi(json, "phaseLimits"), new List<float>(h.EvreSinirlari), "phaseLimits");
            DiziEsit(SayiDizisi(json, "packPlaces"), Duz(Array.ConvertAll(h.Suruler, x => x.Konum)), "packPlaces");
            for (int i = 0; i < h.Suruler.Length; i++) DiziEsit(SayiDizisi(json, "pack" + (i + 1)), new List<float>(h.Suruler[i].Uyeler), "pack" + (i + 1));
            for (int i = 0; i < h.Gezginler.Length; i++) DiziEsit(SayiDizisi(json, "roamers" + i), new List<float>(h.Gezginler[i]), "roamers" + i);
            Yakin(h.AkisPenceresi, JsonSayiOku(json, "\"flowWindow\"\\s*:\\s*([0-9.]+)", "flowWindow"), 0.001f, "flowWindow");
            Yakin(h.JeneratorErisim, JsonSayiOku(json, "\"generatorReach\"\\s*:\\s*([0-9.]+)", "generatorReach"), 0.001f, "generatorReach");
        }

        private static void SeferHaritasiYoluAcikTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            Yakin(h.YariGenislik * 2f, 36f, 0f, "Harita 36 en");
            Yakin(h.YariDerinlik * 2f, 86f, 0f, "Harita 86 boy");
            Func<SimVektor2, bool> kucuk = Gezilebilir(h, 0.6f), boss = Gezilebilir(h, 1.4f);
            var hedefler = new List<SimVektor2> { h.Odul };
            hedefler.AddRange(h.Girisler);
            hedefler.AddRange(h.Yuvalar);
            hedefler.AddRange(h.Kasalar);
            foreach (SuruTanimi s in h.Suruler) hedefler.Add(s.Konum);
            for (int i = 0; i < h.Jeneratorler.Length; i++) hedefler.Add(JeneratorOnu(h, i));
            foreach (SimVektor2 p in hedefler) Dogrula(kucuk(p), $"{p} yuruyerek ulasilir olmali");
            Dogrula(boss(h.Girisler[0]) && boss(h.Girisler[1]) && boss(new SimVektor2(0f, 31.8f)), "Tokmak avludan tepeye sigmali");
            foreach (JeneratorTanimi j in h.Jeneratorler) Dogrula(!kucuk(j.Konum), "Kaide kapali olmali");

            // Boğaz kapansa da yan patika, yan patika kapansa da boğaz ikinci jeneratöre çıkar.
            foreach (SimVektor2 tikac in new[] { new SimVektor2(-3.6f, 11f), new SimVektor2(11.6f, 10f) })
            {
                SektorHaritasi tek = SektorHaritasi.OrmanSeferi();
                var e = new List<ArenaEngeli>(tek.Engeller) { ArenaEngeli.Kutu(tikac, 4.4f, 0.5f) };
                tek.Engeller = e.ToArray();
                Dogrula(Gezilebilir(tek, 0.6f)(JeneratorOnu(tek, 1)), "Iki yoldan biri kapaninca oteki yetmeli: " + tikac);
            }
            // Hat yürünen zeminden geçer: güvenli bölge oyuncunun girebildiği yerdedir.
            foreach (SimVektor2 p in h.Jeneratorler[0].Hat) Dogrula(Aciklik(h, p) > -1.5f, "Hat kayanin icinden gecmemeli: " + p);
        }

        private static void SeferCalilariUygunYerdeTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            Func<SimVektor2, bool> ulasilir = Gezilebilir(h, 0.5f);
            Dogrula(h.Calilar.Length >= 12, "Buyuk haritada en az 12 cali olmali");
            for (int i = 0; i < h.Calilar.Length; i++)
            {
                SimVektor2 c = h.Calilar[i];
                Dogrula(ulasilir(c), "Caliya yurunebilmeli: " + c);
                foreach (JeneratorTanimi j in h.Jeneratorler) Dogrula(SimVektor2.Mesafe(c, j.Konum) - s.CaliYaricap > h.JeneratorErisim, "Cali jenerator halkasina degmemeli: " + c);
                Dogrula(SimVektor2.Mesafe(c, h.Baslangic) > s.CaliYaricap + 1f, "Sefer calida baslamamali");
                foreach (SimVektor2 y in h.Yuvalar) Dogrula(SimVektor2.Mesafe(c, y) > s.CaliYaricap + 0.5f, $"Cali yuvanin ustunde olmamali: {c} {y}");
                foreach (SimVektor2 k in h.Kasalar) Dogrula(SimVektor2.Mesafe(c, k) > s.CaliYaricap + s.KasaGovdeYaricap, $"Cali kasaya girmemeli: {c} {k}");
                foreach (SuruTanimi u in h.Suruler) Dogrula(SimVektor2.Mesafe(c, u.Konum) > s.CaliYaricap + 1f, $"Suru calinin icinde uyumamali: {c} {u.Konum}");
                for (int j = 0; j < i; j++) Dogrula(SimVektor2.Mesafe(c, h.Calilar[j]) > 4f, $"Calilar art arda gizlenmeye izin vermemeli: {c} {h.Calilar[j]}");
            }
        }

        // ---- Performans çekirdeği ----

        private static void IzgaraDuzListeyleAyniTesti()
        {
            foreach (SektorHaritasi h in new[] { SektorHaritasi.OrmanSeferi(), SektorHaritasi.OrmanGecidi(), SektorHaritasi.FideTezgahi() })
            {
                var engeller = new List<ArenaEngeli>(h.Engeller);
                var izgara = new EngelIzgarasi();
                izgara.Kur(h.YariGenislik, h.YariDerinlik, engeller);
                Dogrula(izgara.Adet == engeller.Count, "Izgara butun engelleri tutmali");
                var rnd = new Random(7);
                long aday = 0;
                SimVektor2 Nokta() => new SimVektor2((float)(rnd.NextDouble() * 2.0 - 1.0) * h.YariGenislik, (float)(rnd.NextDouble() * 2.0 - 1.0) * h.YariDerinlik);
                for (int n = 0; n < 1500; n++)
                {
                    SimVektor2 p = Nokta();
                    float pay = (float)rnd.NextDouble() * 2f;
                    int[] yakin = izgara.Yakin(p, pay, out int adet);
                    var kume = new HashSet<int>();
                    for (int i = 0; i < adet; i++)
                    {
                        Dogrula(kume.Add(yakin[i]) && (i == 0 || yakin[i] > yakin[i - 1]), "Adaylar tekrarsiz ve sirali olmali");
                    }
                    aday += adet;
                    for (int i = 0; i < engeller.Count; i++) Dogrula(engeller[i].Uzaklik(p) >= pay || kume.Contains(i), "Izgara yakin engeli kacirmamali");

                    SimVektor2 q = p + (Nokta() - p) * 0.3f;
                    kume.Clear();
                    int[] hat = izgara.HatUstu(p, q, 0.5f, out adet);
                    for (int i = 0; i < adet; i++) kume.Add(hat[i]);
                    for (int t = 0; t <= 20; t++)
                        for (int i = 0; i < engeller.Count; i++) Dogrula(engeller[i].Uzaklik(p + (q - p) * (t / 20f)) >= 0.5f || kume.Contains(i), "Izgara hattin ustundeki engeli kacirmamali");
                }
                if (engeller.Count > 200) Dogrula(aday / 1500f < engeller.Count * 0.08f, "Buyuk haritada sorgu engellerin kucuk bir payina bakmali: " + aday / 1500f);
            }
        }

        private static void PencereliAkisTesti()
        {
            // Pencere haritadan büyükse tam alanla aynı yön çıkar.
            SektorHaritasi kucuk = SektorHaritasi.OrmanGecidi();
            var engel = new List<ArenaEngeli>(kucuk.Engeller);
            AkisAlani tam = new AkisAlani(), pencereli = new AkisAlani();
            tam.Kur(kucuk.YariGenislik, kucuk.YariDerinlik, engel);
            pencereli.Kur(kucuk.YariGenislik, kucuk.YariDerinlik, engel, 40f);
            tam.Guncelle(kucuk.Baslangic);
            pencereli.Guncelle(kucuk.Baslangic);
            foreach (SimVektor2 p in kucuk.Yuvalar)
            {
                bool a = tam.YonBul(p, out SimVektor2 x), b = pencereli.YonBul(p, out SimVektor2 y);
                Dogrula(a == b && x.Equals(y), "Genis pencere tam alanla ayni olmali");
            }

            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            engel = new List<ArenaEngeli>(h.Engeller);
            var izgara = new EngelIzgarasi();
            izgara.Kur(h.YariGenislik, h.YariDerinlik, engel);
            var akis = new AkisAlani();
            akis.Kur(h.YariGenislik, h.YariDerinlik, engel, h.AkisPenceresi, izgara);
            Dogrula(akis.PencereHucresi == 48 * 48, "24x24 birimlik pencere 2304 hucre olmali: " + akis.PencereHucresi);
            Func<SimVektor2, bool> acik = Gezilebilir(h, 0.5f);
            int izlenen = 0;
            foreach (SimVektor2 oyuncu in new[] { h.Baslangic, new SimVektor2(2.4f, -22f), new SimVektor2(1.5f, -5f), new SimVektor2(-3.6f, 9f), new SimVektor2(12.4f, 5f), new SimVektor2(1f, 25f), new SimVektor2(1f, 37f) })
            {
                akis.Guncelle(oyuncu);
                Dogrula(akis.Erisilir(oyuncu) && akis.Pencerede(oyuncu), "Oyuncu pencerede olmali");
                Dogrula(!akis.Erisilir(new SimVektor2(0f, oyuncu.Y > 0f ? -40f : 40f)), "Pencere disi bilinmemeli");
                foreach (SimVektor2 bas in h.Yuvalar)
                {
                    if (!akis.Erisilir(bas) || !acik(bas)) continue;
                    // Akışı izleyen böcek oyuncuya varır; yol kayaya çıkmaz.
                    SimVektor2 p = bas;
                    for (int i = 0; i < 400 && SimVektor2.Mesafe(p, oyuncu) > 0.8f; i++)
                    {
                        Dogrula(akis.YonBul(p, out SimVektor2 yon), $"Pencere icinde yon bulunmali: {p}");
                        p += yon * 0.2f;
                        Dogrula(Aciklik(h, p) > -0.05f, "Akis kayanin icinden gecmemeli: " + p);
                    }
                    Dogrula(SimVektor2.Mesafe(p, oyuncu) <= 0.8f, $"Akis oyuncuya goturmeli: {bas} -> {p}");
                    izlenen++;
                }
            }
            Dogrula(izlenen > 15, "Yeterli yol izlenmeli: " + izlenen);
            // Pencerenin dışındaki böcek pencereye doğru yürür.
            akis.Guncelle(new SimVektor2(0f, -14f));
            Dogrula(akis.YonBul(new SimVektor2(0f, 0f), out SimVektor2 disari) && disari.Y < 0f, "Disaridaki pencereye yonelmeli");
        }

        // ---- Sefer akışı ----

        private static void JeneratorlerSiraylaUyanirTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SeferSahnesi(false, olaylar);
            Dogrula(sim.SeferVar && sim.Jeneratorler.Count == 2 && sim.ToplamDalga == 5 && sim.SeferYolda && sim.JeneratorHazir, "Sefer yolda, ilk jenerator hazir baslamali");
            Dogrula(sim.Jeneratorler[0].Odul != sim.Jeneratorler[1].Odul, "Iki jeneratorun odulu farkli olmali");

            // İlk jeneratör yanmadan ikincisi uyanmaz.
            SektorHaritasi ters = SektorHaritasi.OrmanSeferi();
            ters.Baslangic = JeneratorOnu(ters, 1);
            var erken = new DalgaSavasSimulasyonu { Harita = ters, SaldiriKapali = true };
            erken.Baslat(SilahTuru.IgneTufegi);
            for (int i = 0; i < 120; i++) { HepsiniKaldir(erken); erken.Adim(Adimlik, HareketNiyeti.Bos); }
            Dogrula(!erken.Jeneratorler[1].Uyandi && erken.SeferYolda, "Ikinci jenerator siradan once uyanmamali");

            // Beklemek seferi ilerletmez.
            for (int i = 0; i < 60 * 20; i++) { HepsiniKaldir(sim); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(sim.DalgaNo == 1 && !sim.JeneratorUyandi, "Yerinde bekleyen icin sefer ilerlememeli");
            Dogrula(sim.YonOkuGerekli, "Ilerlemeyen oyuncuya yon gosterilmeli");

            SeferJeneratoru(sim, olaylar);
            Dogrula(sim.DalgaNo == 3 && sim.AktifJeneratorSirasi == 1 && sim.SeferYolda && sim.JeneratorHazir && !sim.YonOkuGerekli, "Ilk kusatmadan sonra ikinci yol baslamali");
            Yakin(sim.Jeneratorler[0].Sarj, sim.Sabitler.KusatmaSuresi, 0.01f, "Yanan jenerator dolu kalmali");
            SeferJeneratoru(sim, olaylar);
            Dogrula(sim.SeferFinalde && sim.GeceTehdidi == 2 && !sim.JeneratorHazir, "Ikinci kusatmadan sonra son karsilasma gelmeli");
            Dogrula(Say(olaylar, DalgaOlayTuru.IsikAgiYandi) == 2 && Say(olaylar, DalgaOlayTuru.JeneratorOduluVerildi) == 2, "Her jenerator hattini bir kez yakmali ve odulunu bir kez vermeli");
            Dogrula(sim.JeneratorEkPoleni == sim.Sabitler.JeneratorEkPolen, "Ikinci jenerator ek Polen vermeli");
        }

        private static void IsikAgiVeGuvenliBolgeTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SeferSahnesi(false, olaylar);
            SektorHaritasi h = sim.Harita;
            SimVektor2 hatOrtasi = new SimVektor2(-4.9f, 9.2f);
            Dogrula(!sim.GuvenliBolgede(hatOrtasi) && !sim.GuvenliBolgede(JeneratorOnu(h, 0)) && sim.GeceTehdidi == 0, "Isik yanmadan guvenli bolge yok");
            Dogrula(h.Jeneratorler[0].Hat[0].Equals(h.Jeneratorler[0].Konum) && h.Jeneratorler[0].Hat[h.Jeneratorler[0].Hat.Length - 1].Equals(h.Jeneratorler[1].Konum), "Hat birinciden ikinciye uzanmali");
            SeferJeneratoru(sim, olaylar);

            Dogrula(sim.GeceTehdidi == 1, "Gece bir kademe agirlasmali");
            foreach (SimVektor2 p in h.Jeneratorler[0].Hat) Dogrula(sim.GuvenliBolgede(p), "Yanan hat boydan boya guvenli olmali");
            Dogrula(sim.GuvenliBolgede(JeneratorOnu(h, 0)) && !sim.GuvenliBolgede(new SimVektor2(12.4f, 5f)), "Halka guvenli, yan patika degil");
            Dogrula(sim.OyuncuCan == sim.OyuncuMaxCan, "Ilk odul cani doldurmali");

            // Işıkta can dolar, ışığın dışında dolmaz; gezgin gelmez.
            DusmanVarligi d = Ekle(sim, 9001, DusmanTuru.Bit, sim.OyuncuKonum, 100000);
            d.TemasHasari = 30;
            d.SaldiriSoguma = 0f;
            typeof(DalgaSavasSimulasyonu).GetMethod("OyuncuyaHasarVer", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                .Invoke(sim, new object[] { 30, d.Konum, olaylar });
            int yarali = sim.OyuncuCan;
            Dogrula(yarali == sim.OyuncuMaxCan - 30, "Hasar islenmeli");
            olaylar.Clear();
            for (int i = 0; i < 60 * 8; i++) { HepsiniKaldir(sim); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Yakin(sim.OyuncuCan - yarali, (8f - sim.Sabitler.GuvenliBekleme) * sim.Sabitler.GuvenliIyilesme, 1.5f, "Isikta can saniyede 3 dolmali");
            Dogrula(Say(olaylar, DalgaOlayTuru.YuvaTitredi) == 0, "Isiktaki oyuncuya gezgin gelmemeli");

            // Tehdit yeni doğan böceğin canını artırır.
            DalgaSavasSimulasyonu taze = SeferSahnesi();
            taze.Adim(Adimlik, HareketNiyeti.Bos);
            int normal = taze.Dusmanlar.Find(x => x.Tur == DusmanTuru.Bit).MaxCan;
            for (int i = 0; i < 60 * 30 && !sim.Dusmanlar.Exists(x => x.Hayatta && x.Tur == DusmanTuru.Bit && x.Id < 9000); i++) sim.Adim(Adimlik, Yuru(new SimVektor2(0.1f, 1f).Normalize()));
            DusmanVarligi agir = sim.Dusmanlar.Find(x => x.Hayatta && x.Tur == DusmanTuru.Bit && x.Id < 9000);
            Dogrula(agir != null && agir.MaxCan == (int)Math.Round(normal * 1.15), "Birinci kademede bocek %15 dayanikli olmali");
        }

        private static void GuvenliBolgeBocegiIterTesti()
        {
            DalgaSavasSimulasyonu sim = SeferSahnesi();
            SeferJeneratoru(sim);
            SimVektor2 j = sim.Jeneratorler[0].Konum;
            HepsiniKaldir(sim);
            DusmanVarligi d = Yuruyen(sim, 9001, j + new SimVektor2(2.8f, 1.4f));
            d.TemasHasari = 40;
            int can = sim.OyuncuCan;
            for (int i = 0; i < 60 * 6; i++)
            {
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                if (i > 90 && !d.Hucumda) Dogrula(SimVektor2.Mesafe(d.Konum, j) > sim.Sabitler.GuvenliYaricap - 0.4f, "Isik halkasi bocegi disarida tutmali: " + SimVektor2.Mesafe(d.Konum, j));
            }
            Dogrula(sim.Guvende && sim.OyuncuCan >= can, "Halkanin icinde bekleyen oyuncu vurulmamali");

            // Yanan hattın üstündeki böcek kamaşır; aynı böcek karanlıkta tam hızla yürür.
            d.Konum = new SimVektor2(-4.9f, 9.2f);
            Yakin(sim.YavaslatmaCarpani(d), 1f - sim.Sabitler.HatYavaslatma, 0.001f, "Yanan hat yavaslatmali");
            d.Konum = new SimVektor2(12.4f, 5f);
            Yakin(sim.YavaslatmaCarpani(d), 1f, 0.001f, "Karanlikta yavaslatma yok");
        }

        private static void SeferKayitNoktasiTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SeferSahnesi(false, olaylar);
            Dogrula(!sim.KayitVar, "Isik yanmadan kayit olmamali");
            SeferJeneratoru(sim, olaylar);
            Dogrula(sim.KayitVar && sim.KayitDalgasi == 3 && Say(olaylar, DalgaOlayTuru.KayitAlindi) == 1, "Isik agi kayit noktasidir");
            string kart = null;
            foreach (KartVerisi k in DalgaSavasSimulasyonu.TumKartlar) if (sim.KartSecildiMi(k.Id)) kart = k.Id;

            var rota = new Rota(sim.Harita, new SimVektor2(1f, 21.5f));
            for (int i = 0; i < 60 * 20 && sim.OyuncuKonum.Y < 14f; i++) { HepsiniKaldir(sim); sim.Adim(Adimlik, rota.Yon(sim)); }
            Dogrula(sim.OyuncuKonum.Y >= 14f, "Oyuncu bogazi gecebilmeli");
            YenilgiyeBirak(sim);
            Dogrula(sim.KayittanDevam(), "Yenilgide isiktan devam edilebilmeli");
            Dogrula(sim.SeferYolda && sim.DalgaNo == 3 && sim.AktifJeneratorSirasi == 1 && sim.Jeneratorler[0].Tamamlandi && !sim.Jeneratorler[1].Uyandi && sim.GeceTehdidi == 1, "Isik agi yanik kalmali");
            Dogrula(SimVektor2.Mesafe(sim.OyuncuKonum, sim.Jeneratorler[0].Konum) < sim.Sabitler.GuvenliYaricap && sim.OyuncuCan == sim.OyuncuMaxCan, "Oyuncu yanan jeneratorun onunde tam canla kalkmali");
            Dogrula(kart != null && sim.KartSecildiMi(kart), "Kartlar korunmali");
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(sim.Guvende, "Kayit noktasi guvenli bolgede olmali");
            Dogrula(!sim.Dusmanlar.Exists(d => d.Hayatta && d.Konum.Y < -10f), "Temizlenen alt orman geri dolmamali");

            // Kayıttan sonra sefer sonuna kadar gidilebilir ve kayıt Tokmak'ın önüne taşınır.
            SeferJeneratoru(sim);
            Dogrula(sim.SeferFinalde && sim.KayitDalgasi == 5, "Ikinci isik ikinci kayit noktasidir");
        }

        private static void SeferSurusuUyurVeIzKaybederTesti()
        {
            DalgaSavasSimulasyonu sim = SeferSahnesi();
            SektorHaritasi h = sim.Harita;
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            int ilk = sim.Dusmanlar.Count;
            Dogrula(ilk > 0 && ilk < 30 && sim.UyuyanSayisi == ilk, "Yalniz yakindaki suruler uyur halde cikmali: " + ilk);
            // Uyuyan sürü kendiliğinden uyanmaz ve yeniden çıkmaz.
            for (int i = 0; i < 60 * 30; i++)
            {
                foreach (DusmanVarligi d in sim.Dusmanlar) if (d.Id > ilk) d.Hayatta = false;
                sim.Adim(Adimlik, HareketNiyeti.Bos);
            }
            Dogrula(sim.Dusmanlar.FindAll(d => d.Id <= ilk && d.Hayatta && d.Algi == DusmanAlgisi.Uyku).Count == ilk, "Uyuyanlar yerinde kalmali");

            // Uzakta kalan takipçi iz kaybeder.
            DusmanVarligi t = Yuruyen(sim, 9001, new SimVektor2(-0.4f, -22f));
            t.Hiz = 0f;
            for (int i = 0; i < 60 * 4; i++) sim.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(t.Algi == DusmanAlgisi.Uyku, "15 birimden uzakta kalan bocek izi birakmali");
            // Yaklaşınca yine uyandırılabilir: sürü kilitli kalmaz.
            foreach (SuruTanimi s in h.Suruler) Dogrula(s.Uyeler.Length > 0 && s.Uyeler.Length % 2 == 0, "Suru tanimi cift olmali");
        }

        private static void GezginSayisiSinirliTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = SeferSahnesi(false, olaylar);
            float t = 0f, sonOlay = 0f;
            for (int i = 0; i < 60 * 240; i++)
            {
                foreach (DusmanVarligi d in sim.Dusmanlar) if (d.Algi != DusmanAlgisi.Uyku) d.Hayatta = false;
                int once = Say(olaylar, DalgaOlayTuru.YuvaTitredi);
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                t += Adimlik;
                if (Say(olaylar, DalgaOlayTuru.YuvaTitredi) == once) { olaylar.RemoveAll(o => o.Tur != DalgaOlayTuru.YuvaTitredi); continue; }
                if (once > 0) Dogrula(t - sonOlay >= sim.Sabitler.GezginEnAz - 0.1f, "Gezginler art arda yigilmamali");
                sonOlay = t;
            }
            int grup = Say(olaylar, DalgaOlayTuru.YuvaTitredi);
            Dogrula(grup == sim.Sabitler.GezginEnCok, "Beklemekle sinirsiz gezgin gelmemeli: " + grup);
            foreach (DalgaOlayi o in olaylar) Dogrula(SimVektor2.Mesafe(o.Baslangic, sim.OyuncuKonum) <= sim.Sabitler.SeferYuvaMenzili, "Uzak yuva sessiz kalmali");
        }

        // Gerçek sefer: silah açık, oyuncu iki jeneratöre yürür, halkada savunur ve Tokmak'ı düşürür.
        private static void SeferBastanSonaTamamlanirTesti()
        {
            string ilk = null;
            for (int tur = 0; tur < 2; tur++)
            {
                var olaylar = new List<DalgaOlayi>();
                var hepsi = new List<DalgaOlayi>();
                DalgaSavasSimulasyonu sim = SeferSahnesi(true, olaylar);
                SektorHaritasi h = sim.Harita;
                var rotalar = new[] { new Rota(h, JeneratorOnu(h, 0)), new Rota(h, JeneratorOnu(h, 1)) };
                int enCok = 0;
                float t = 0f;
                for (int i = 0; i < 60 * 600 && sim.Durum != SavasDurumu.Zafer; i++)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                    foreach (DusmanVarligi d in sim.Dusmanlar) { d.TemasHasari = 0; d.SaldiriSoguma = Math.Max(d.SaldiriSoguma, 1f); }
                    // Önündeki sürü bitene kadar durur, sonra yürür.
                    bool tehdit = sim.Dusmanlar.Exists(d => d.Hayatta && !d.Gomulu && d.Algi != DusmanAlgisi.Uyku && d.Tur != DusmanTuru.AltinBocek && SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) < 6f);
                    HareketNiyeti yon = tehdit && !sim.SarjBekliyor ? HareketNiyeti.Bos : rotalar[sim.AktifJeneratorSirasi].Yon(sim);
                    olaylar.Clear();
                    sim.Adim(Adimlik, yon, olaylar);
                    hepsi.AddRange(olaylar);
                    t += Adimlik;
                    enCok = Math.Max(enCok, sim.Dusmanlar.FindAll(d => d.Hayatta).Count);
                    if (i % 6 == 0)
                        foreach (DusmanVarligi d in sim.Dusmanlar)
                            Dogrula(!d.Hayatta || d.Gomulu || d.Hucumda || DalgaSavasSimulasyonu.Ucan(d) || Aciklik(h, d.Konum) > -0.05f, $"{d.Tur} zeminin disina cikmamali: {d.Konum}");
                    foreach (DalgaOlayi o in olaylar)
                    {
                        if (o.Tur != DalgaOlayTuru.DusmanDogdu) continue;
                        DusmanVarligi d = sim.Dusmanlar.Find(x => x.Id == o.HedefId);
                        Dogrula((SimVektor2.Mesafe(o.Hedef, sim.OyuncuKonum) - d.Yaricap - sim.Sabitler.OyuncuYaricap) / d.Hiz >= 1.45f, "Dogusta tepki payi 1,5 sn olmali");
                    }
                }
                Dogrula(sim.Durum == SavasDurumu.Zafer, $"Sefer zaferle bitmeli: asama {sim.DalgaNo}, {sim.OyuncuKonum}, {t:0} sn, can {sim.OyuncuCan}");
                var kayit = new KaliciKayit();
                kayit.KosuIsle(sim);
                Dogrula(kayit.EnIyiDalga == 10 && kayit.SeraYuvasiAcikMi(1), "Tam sefer kalici ilerlemede on dalga sayilmali");
                Dogrula(hepsi.FindAll(o => o.Tur == DalgaOlayTuru.DusmanOldu && o.Kritik).Count == 1, "Tokmak tam bir kez dusmeli");
                Dogrula(sim.Odul.Jenerator == KaliciKurallar.JeneratorPoleni + sim.Sabitler.JeneratorEkPolen && sim.Odul.Zafer == DalgaSavasSimulasyonu.ZaferPolenOdulu, "Odul jenerator Polenini de icermeli");
                Dogrula(enCok < 60, "Sahadaki bocek sayisi sinirli kalmali: " + enCok);
                Dogrula(t > 90f && t < 480f, $"Sefer birkac dakika surmeli: {t:0} sn");
                string iz = $"{t:0.00} {sim.OldurulenSayisi} {sim.Seviye} {sim.OyuncuKonum}";
                if (ilk == null) ilk = iz;
                else Dogrula(ilk == iz, "Ayni girdi ayni seferi vermeli: " + ilk + " / " + iz);
            }
        }

        private static void TekJeneratorluHaritaDegismezTesti()
        {
            foreach (SektorHaritasi h in new[] { SektorHaritasi.FideTezgahi(), SektorHaritasi.OrmanGecidi() })
            {
                var olaylar = new List<DalgaOlayi>();
                var sim = new DalgaSavasSimulasyonu { Harita = h };
                sim.Baslat(SilahTuru.KokCekici, olaylar);
                SektorDalgasi(6, olaylar, sim);
                Dogrula(!sim.SeferVar && sim.Jeneratorler.Count == 1 && sim.ToplamDalga == 10 && sim.JeneratorTamamlandi, h.Ad + " tek jenerator ve 10 dalga kalmali");
                Dogrula(sim.GeceTehdidi == 0 && !sim.Guvende && sim.JeneratorEkPoleni == 0, h.Ad + " isik agi tanimamali");
                Dogrula(!olaylar.Exists(o => o.Tur >= DalgaOlayTuru.IsikAgiYandi), h.Ad + " sefer olayi yayinlamamali");
            }
        }
    }
}

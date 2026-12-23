using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Fide Tezgâhı: harita, adil doğuş, üç düşman, kırmızı kasa ve hedef önceliği.
    public static partial class SimulasyonDogrulama
    {
        private static void SektorTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("SektorKurallariUyumTesti", () => SektorKurallariUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("FideTezgahiVerisiUyumTesti", () => FideTezgahiVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("FideTezgahiGenisVeKilitsizTesti", FideTezgahiGenisVeKilitsizTesti, ref gecen);
            Calistir("AdilDogusHerYerdeKaynakBulurTesti", AdilDogusHerYerdeKaynakBulurTesti, ref gecen);
            Calistir("AdilDogusDolasanOyuncudaKorunurTesti", AdilDogusDolasanOyuncudaKorunurTesti, ref gecen);
            Calistir("GuvenliGirisYoksaDogusErtelenirTesti", GuvenliGirisYoksaDogusErtelenirTesti, ref gecen);
            Calistir("YuvaTitresirVeUstuneGelinceKayarTesti", YuvaTitresirVeUstuneGelinceKayarTesti, ref gecen);
            Calistir("SuruSaksiAdasiniDolanirTesti", SuruSaksiAdasiniDolanirTesti, ref gecen);
            Calistir("KosucuDuvaraCarpincaSersemlerTesti", KosucuDuvaraCarpincaSersemlerTesti, ref gecen);
            Calistir("KosucuIsabetEderseSersemlemezTesti", KosucuIsabetEderseSersemlemezTesti, ref gecen);
            Calistir("KosucuBoslukIskalarsaSersemlemezTesti", KosucuBoslukIskalarsaSersemlemezTesti, ref gecen);
            Calistir("KabukOnZirhiVeAcikSirtTesti", KabukOnZirhiVeAcikSirtTesti, ref gecen);
            Calistir("PirpirKabukArkasinaGecerTesti", PirpirKabukArkasinaGecerTesti, ref gecen);
            Calistir("KasaFitilPatlamaVeItmeTesti", KasaFitilPatlamaVeItmeTesti, ref gecen);
            Calistir("KasaZincirVeHamleBozmaTesti", KasaZincirVeHamleBozmaTesti, ref gecen);
            Calistir("KisaDokunmaKasayiAteslerTesti", KisaDokunmaKasayiAteslerTesti, ref gecen);
            Calistir("KisaDokunmaElitOnceligiTesti", KisaDokunmaElitOnceligiTesti, ref gecen);
        }

        private const float Adimlik = 1f / 60f;

        private static float[] SayiDizisi(string json, string ad)
        {
            Match m = Regex.Match(json, "\"" + ad + "\"\\s*:\\s*\\[(.*?)\\]\\s*(?:,\\s*\"|\\})", RegexOptions.Singleline);
            Dogrula(m.Success, ad + " bulunamadi");
            MatchCollection sayilar = Regex.Matches(m.Groups[1].Value, "-?[0-9]+(?:\\.[0-9]+)?");
            float[] d = new float[sayilar.Count];
            for (int i = 0; i < d.Length; i++) d[i] = float.Parse(sayilar[i].Value, CultureInfo.InvariantCulture);
            return d;
        }

        private static void DiziEsit(float[] veri, List<float> kod, string ad)
        {
            Dogrula(veri.Length == kod.Count, $"{ad} adedi farkli: veri {veri.Length}, kod {kod.Count}");
            for (int i = 0; i < veri.Length; i++) Yakin(kod[i], veri[i], 0.001f, $"{ad}[{i}]");
        }

        private static List<float> Duz(params SimVektor2[] v)
        {
            var l = new List<float>();
            foreach (SimVektor2 p in v) { l.Add(p.X); l.Add(p.Y); }
            return l;
        }

        private static string VeriOku(string kurallarJsonYolu, string dosya)
        {
            string klasor = string.IsNullOrEmpty(kurallarJsonYolu) ? "TasarimVerisi" : Path.GetDirectoryName(kurallarJsonYolu);
            return File.ReadAllText(Path.Combine(klasor, dosya));
        }

        private static void SektorKurallariUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            var beklenen = new Dictionary<string, float>
            {
                { "runner.contactDamage", s.KosucuHasar }, { "runner.lungeRange", s.KosucuHamleMenzil }, { "runner.warn", s.KosucuUyari },
                { "runner.lungeLength", s.KosucuHamleUzunluk }, { "runner.lungeSpeed", s.KosucuHamleHizi }, { "runner.lungeHalfWidth", s.KosucuHamleYariGenislik },
                { "runner.lungeCooldown", s.KosucuHamleSoguma }, { "runner.recoverSeconds", s.KosucuToparlanma }, { "runner.stunSeconds", s.KosucuSersem },
                { "shell.contactDamage", s.KabukTemasHasar }, { "shell.frontReduction", s.KabukOnAzaltim }, { "shell.frontArc", s.KabukOnYayDerece }, { "shell.turnDegrees", s.KabukDonusDerece },
                { "crate.triggerRadius", s.KasaTetikYaricap }, { "crate.fuseSeconds", s.KasaFitil }, { "crate.radius", s.KasaYaricap }, { "crate.damage", s.KasaHasar }, { "crate.knockback", s.KasaItme }, { "crate.bodyRadius", s.KasaGovdeYaricap },
                { "fairSpawn.reactionSeconds", s.TepkiPayi }, { "fairSpawn.nestWarnSeconds", s.YuvaUyari }, { "fairSpawn.nestMinDistance", s.YuvaMinMesafe }, { "fairSpawn.memberInterval", s.DogusAraligi },
                { "focus.seconds", s.OncelikSuresi }, { "focus.tapRadius", s.OncelikDokunmaPayi }
            };
            foreach (KeyValuePair<string, float> kv in beklenen)
            {
                string[] p = kv.Key.Split('.');
                Yakin(kv.Value, JsonSayiOku(json, "\"" + p[0] + "\"\\s*:\\s*\\{[^}]*\"" + p[1] + "\"\\s*:\\s*([0-9.]+)", kv.Key), 0.001f, kv.Key);
            }
            Yakin(s.BitCan, 12f, 0f, "Bit can");
            Yakin(s.KosucuCan, JsonSayiOku(json, "\"Koşucu\"\\s*:\\s*\\{\\s*\"hp\"\\s*:\\s*([0-9.]+)", "Koşucu.hp"), 0f, "Koşucu can");
            Yakin(s.KabukCan, JsonSayiOku(json, "\"Kabuk\"\\s*:\\s*\\{\\s*\"hp\"\\s*:\\s*([0-9.]+)", "Kabuk.hp"), 0f, "Kabuk can");

            string dalgalar = VeriOku(kurallarJsonYolu, "sera_dalgalari.json");
            for (int d = 1; d <= 3; d++)
            {
                Match m = Regex.Match(dalgalar, "\"wave\"\\s*:\\s*" + d + "\\b.*?\"counts\"\\s*:\\s*\\{([^}]*)\\}", RegexOptions.Singleline);
                Dogrula(m.Success, "sera_dalgalari dalga " + d);
                foreach (DusmanTuru tur in new[] { DusmanTuru.Bit, DusmanTuru.Kosucu, DusmanTuru.Kabuk })
                {
                    string ad = tur == DusmanTuru.Kosucu ? "Koşucu" : tur.ToString();
                    Match a = Regex.Match(m.Groups[1].Value, "\"" + ad + "\"\\s*:\\s*([0-9]+)");
                    int adet = a.Success ? int.Parse(a.Groups[1].Value, CultureInfo.InvariantCulture) : 0;
                    Dogrula(DalgaSavasSimulasyonu.DalgaAdedi(d, tur) == adet, $"Dalga {d} {ad} adedi veriyle ayni olmali");
                }
            }
        }

        private static void FideTezgahiVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "fide_tezgahi.json");
            SektorHaritasi h = SektorHaritasi.FideTezgahi();
            DiziEsit(SayiDizisi(json, "halfSize"), new List<float> { h.YariGenislik, h.YariDerinlik }, "halfSize");
            DiziEsit(SayiDizisi(json, "start"), Duz(h.Baslangic), "start");
            DiziEsit(SayiDizisi(json, "generator"), Duz(h.Jenerator), "generator");
            DiziEsit(SayiDizisi(json, "reward"), Duz(h.Odul), "reward");
            Yakin(JsonSayiOku(json, "\"northLine\"\\s*:\\s*([0-9.]+)", "northLine"), h.KuzeyY, 0.001f, "northLine");
            var saksilar = new List<float>();
            foreach (ArenaEngeli e in h.Engeller) { saksilar.Add(e.Merkez.X); saksilar.Add(e.Merkez.Y); saksilar.Add(e.YariGenislik); }
            DiziEsit(SayiDizisi(json, "planters"), saksilar, "planters");
            DiziEsit(SayiDizisi(json, "gates"), Duz(h.Girisler), "gates");
            DiziEsit(SayiDizisi(json, "nests"), Duz(h.Yuvalar), "nests");
            DiziEsit(SayiDizisi(json, "crates"), Duz(h.Kasalar), "crates");
        }

        private static float Aciklik(SektorHaritasi h, SimVektor2 p)
        {
            float a = Math.Min(h.YariGenislik - Math.Abs(p.X), h.YariDerinlik - Math.Abs(p.Y));
            foreach (ArenaEngeli e in h.Engeller) a = Math.Min(a, e.Uzaklik(p));
            return a;
        }

        // En dar yol en az 2,8 birim: iri düşman ve oyuncu her bölgeye kapı açmadan girebilir.
        private static void FideTezgahiGenisVeKilitsizTesti()
        {
            SektorHaritasi h = SektorHaritasi.FideTezgahi();
            Dogrula(h.YariGenislik * h.YariDerinlik > 4f * 5.2f * 7.6f, "Sektor eski kutu arenanin 4 katindan genis olmali");
            const float Hucre = 0.25f;
            const float Pay = 1.4f;
            int en = (int)(h.YariGenislik * 2f / Hucre), boy = (int)(h.YariDerinlik * 2f / Hucre);
            bool[] gezildi = new bool[en * boy];
            Func<SimVektor2, int> indeks = p => (int)((p.Y + h.YariDerinlik) / Hucre) * en + (int)((p.X + h.YariGenislik) / Hucre);
            Func<int, SimVektor2> nokta = c => new SimVektor2(-h.YariGenislik + (c % en + 0.5f) * Hucre, -h.YariDerinlik + (c / en + 0.5f) * Hucre);
            var kuyruk = new Queue<int>();
            kuyruk.Enqueue(indeks(h.Baslangic));
            gezildi[indeks(h.Baslangic)] = true;
            while (kuyruk.Count > 0)
            {
                int c = kuyruk.Dequeue();
                foreach (int y in new[] { c - 1, c + 1, c - en, c + en })
                {
                    if (y < 0 || y >= gezildi.Length || gezildi[y] || Aciklik(h, nokta(y)) < Pay) continue;
                    gezildi[y] = true;
                    kuyruk.Enqueue(y);
                }
            }
            var hedefler = new List<SimVektor2> { h.Jenerator, h.Odul };
            hedefler.AddRange(h.Girisler);
            hedefler.AddRange(h.Yuvalar);
            hedefler.AddRange(h.Kasalar);
            foreach (SimVektor2 p in hedefler)
            {
                Dogrula(Aciklik(h, p) > 0.6f, $"{p} engel icinde olmamali");
                bool ulasilir = false;
                for (int c = 0; c < gezildi.Length && !ulasilir; c++) ulasilir = gezildi[c] && SimVektor2.Mesafe(nokta(c), p) < 1.6f;
                Dogrula(ulasilir, $"{p} genis yoldan ulasilir olmali");
            }
            // İki dönüş: her adanın dört yanı da geniş yoldan gezilir.
            foreach (float ada in new[] { 6.4f, -6.4f })
            {
                foreach (SimVektor2 p in new[] { new SimVektor2(-7f, ada), new SimVektor2(6.3f, ada), new SimVektor2(0f, ada + 4.6f), new SimVektor2(0f, ada - 4.6f) })
                    Dogrula(gezildi[indeks(p)], $"Ada cevresi donulebilir olmali: {p}");
            }

            var sim = new DalgaSavasSimulasyonu { Harita = h };
            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.BolgeAcik && !sim.KapiVar, "Sektorde kilitli kapi olmamali");
        }

        private static void AdilDogusHerYerdeKaynakBulurTesti()
        {
            SektorHaritasi h = SektorHaritasi.FideTezgahi();
            var sim = new DalgaSavasSimulasyonu { Harita = h, Bolum = Bolumler.Tumu[Bolumler.Tumu.Length - 1] };
            for (float x = -12.5f; x <= 12.5f; x += 1f)
            {
                for (float y = -15.5f; y <= 15.5f; y += 1f)
                {
                    if (Aciklik(h, new SimVektor2(x, y)) < 0.45f) continue;
                    h.Baslangic = new SimVektor2(x, y);
                    sim.Baslat(SilahTuru.IgneTufegi);
                    foreach (DusmanTuru tur in new[] { DusmanTuru.Bit, DusmanTuru.Kosucu, DusmanTuru.Kabuk, DusmanTuru.Tokmak })
                    {
                        int guvenli = 0;
                        foreach (SimVektor2 g in h.Girisler) if (sim.GuvenliMi(g, tur, false)) guvenli++;
                        Dogrula(guvenli >= 2, $"({x},{y}) konumunda {tur} icin en az iki gorus disi giris olmali: {guvenli}");
                    }
                }
            }
        }

        // Oyuncu haritayı rastgele gezer; her doğuş olayı tek tek denetlenir.
        private static void AdilDogusDolasanOyuncudaKorunurTesti()
        {
            int giris = 0, yuva = 0, enCokDalga = 0;
            for (int tohum = 1; tohum <= 12; tohum++)
            {
                var rnd = new Random(tohum);
                var sim = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.FideTezgahi() };
                var olaylar = new List<DalgaOlayi>();
                sim.Baslat(tohum % 2 == 0 ? SilahTuru.IgneTufegi : SilahTuru.KokCekici, olaylar);
                var titreme = new Dictionary<int, float>();
                SimVektor2 yon = SimVektor2.Ileri;
                float t = 0f;
                int doganToplam = 0;
                for (int adim = 0; adim < 60 * 90 && sim.Durum != SavasDurumu.Zafer; adim++)
                {
                    foreach (DalgaOlayi o in olaylar)
                    {
                        if (o.Tur == DalgaOlayTuru.YuvaTitredi) titreme[o.HedefId] = t;
                        if (o.Tur != DalgaOlayTuru.DusmanDogdu) continue;
                        doganToplam++;
                        DusmanVarligi d = sim.Dusmanlar.Find(x => x.Id == o.HedefId);
                        float sure = (SimVektor2.Mesafe(o.Hedef, sim.OyuncuKonum) - d.Yaricap - sim.Sabitler.OyuncuYaricap) / d.Hiz;
                        Dogrula(sure >= 1.49f, $"Ilk temas payi 1,5 sn olmali: {sure:0.00}");
                        if (o.Deger == 1)
                        {
                            yuva++;
                            BocekYuvasi y = sim.Yuvalar.Find(v => v.Konum.Equals(o.Baslangic));
                            Dogrula(titreme.ContainsKey(y.Id) && t - titreme[y.Id] >= sim.Sabitler.YuvaUyari - 0.02f, "Yuva once titresmeli");
                        }
                        else
                        {
                            giris++;
                            Dogrula(!sim.GorusIcinde(o.Hedef, d.Yaricap), $"Giris gorus disinda olmali: {o.Hedef}");
                        }
                    }
                    olaylar.Clear();
                    if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                    // Ölümsüz gezgin: yalnız doğuş kuralı ölçülür.
                    if (sim.Durum == SavasDurumu.Yenilgi) break;
                    if (adim % 45 == 0) yon = new SimVektor2((float)rnd.NextDouble() - 0.5f, (float)rnd.NextDouble() - 0.5f).Normalize();
                    foreach (DusmanVarligi d in sim.Dusmanlar) d.TemasHasari = 0;
                    t += Adimlik;
                    sim.Adim(Adimlik, Yuru(yon), olaylar);
                }
                enCokDalga = Math.Max(enCokDalga, sim.DalgaNo);
                Dogrula(doganToplam >= 12, "Dalga 1 tumuyle dogmali: " + doganToplam);
            }
            Dogrula(giris > 40 && yuva > 20, $"Iki kaynak da kullanilmali: giris {giris}, yuva {yuva}");
            Dogrula(enCokDalga >= 3, "Akis en az 3. dalgaya ulasmali: " + enCokDalga);
        }

        private static SektorHaritasi AcikHarita(float yari = 20f)
        {
            return new SektorHaritasi
            {
                Ad = "Test",
                YariGenislik = yari,
                YariDerinlik = yari,
                Jenerator = new SimVektor2(-yari + 2f, -yari + 2f),
                Odul = new SimVektor2(yari - 2f, -yari + 2f),
                Girisler = new[] { new SimVektor2(yari - 1f, 0f), new SimVektor2(-yari + 1f, 0f) }
            };
        }

        private static void GuvenliGirisYoksaDogusErtelenirTesti()
        {
            SektorHaritasi h = AcikHarita();
            h.Girisler = new[] { new SimVektor2(19f, 0f) };
            h.Baslangic = new SimVektor2(15f, 0f);
            var sim = new DalgaSavasSimulasyonu { Harita = h };
            sim.Baslat(SilahTuru.IgneTufegi);
            for (int i = 0; i < 180; i++) sim.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(sim.Dusmanlar.Count == 0 && sim.BekleyenDusmanSayisi == 12, "Tek giris gorus icindeyken dogus ertelenmeli");
            Dogrula(sim.DalgaNo == 1 && sim.DalgaKalanDusmanSayisi == 12, "Ertelenen dalga bitmis sayilmamali");
            for (int i = 0; i < 300; i++) sim.Adim(Adimlik, Yuru(new SimVektor2(-1f, 0f)));
            Dogrula(sim.Dusmanlar.Count > 0, "Oyuncu uzaklasinca ayni giris acilmali");
        }

        private static void YuvaTitresirVeUstuneGelinceKayarTesti()
        {
            SektorHaritasi h = AcikHarita();
            h.Girisler = new[] { new SimVektor2(2f, 0f) }; // Görüş içinde: hiç kullanılamaz.
            h.Yuvalar = new[] { new SimVektor2(0f, 6f), new SimVektor2(0f, -12f) };
            var sim = new DalgaSavasSimulasyonu { Harita = h };
            var olaylar = new List<DalgaOlayi>();
            sim.Baslat(SilahTuru.IgneTufegi, olaylar);
            BocekYuvasi ilk = sim.Yuvalar.Find(y => y.UyariKalan > 0f);
            Dogrula(ilk != null && sim.Dusmanlar.Count == 0, "Yuva dusman cikmadan titresmeli");
            Dogrula(sim.Sabitler.YuvaUyari >= DalgaSavasSimulasyonu.MinUyariSuresi, "Yuva uyarisi en az 0,85 sn olmali");

            // Titreyen yuvanın üstüne yürü: çıkış diğer yuvaya kayar.
            sim = new DalgaSavasSimulasyonu { Harita = h };
            h.Yuvalar = new[] { new SimVektor2(0f, 5f), new SimVektor2(0f, -12f) };
            h.Baslangic = SimVektor2.Sifir;
            for (int deneme = 0; deneme < 2; deneme++)
            {
                olaylar.Clear();
                sim.Baslat(SilahTuru.IgneTufegi, olaylar);
                ilk = sim.Yuvalar.Find(y => y.UyariKalan > 0f);
                if (ilk.Id == 0) break;
                h.Yuvalar = new[] { h.Yuvalar[1], h.Yuvalar[0] };
            }
            SimVektor2 yuvaYeri = ilk.Konum;
            for (int i = 0; i < 600 && !olaylar.Exists(o => o.Tur == DalgaOlayTuru.DusmanDogdu); i++)
            {
                SimVektor2 fark = yuvaYeri - sim.OyuncuKonum;
                sim.Adim(Adimlik, fark.Uzunluk > 0.2f ? Yuru(fark.Normalize()) : HareketNiyeti.Bos, olaylar);
            }
            DalgaOlayi dogus = olaylar.Find(o => o.Tur == DalgaOlayTuru.DusmanDogdu);
            Dogrula(dogus.Tur == DalgaOlayTuru.DusmanDogdu && !dogus.Baslangic.Equals(yuvaYeri), "Ustunde durulan yuva cikis vermemeli, dogus kaymali");
        }

        private static DusmanVarligi TekDusman(DalgaSavasSimulasyonu sim, SektorHaritasi h, DusmanTuru tur, SimVektor2 konum, SilahTuru silah = SilahTuru.KokCekici)
        {
            // Dalga 3'te her tür vardır; istenen tür doğana kadar ilerlenir, diğerleri kaldırılır.
            sim.Harita = h;
            sim.Baslat(silah);
            for (int adim = 0; adim < 6000; adim++)
            {
                DusmanVarligi d = sim.Dusmanlar.Find(x => x.Tur == tur && x.Hayatta);
                foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                if (d != null)
                {
                    d.Konum = konum;
                    d.Can = d.MaxCan = 5000;
                    return d;
                }
                sim.Adim(0.05f, HareketNiyeti.Bos);
            }
            throw new InvalidOperationException(tur + " dogmadi");
        }

        private static void SuruSaksiAdasiniDolanirTesti()
        {
            SektorHaritasi h = SektorHaritasi.FideTezgahi();
            h.Kasalar = Array.Empty<SimVektor2>();
            h.KusatmaDalgasi = 0; // Yalniz yol bulma olculur: jeneratore yurumeden Tokmak dogsun.
            h.Baslangic = new SimVektor2(-0.8f, 2.6f);
            foreach (DusmanTuru tur in new[] { DusmanTuru.Bit, DusmanTuru.Kabuk, DusmanTuru.Tokmak })
            {
                var sim = new DalgaSavasSimulasyonu();
                DusmanVarligi d = TekDusman(sim, h, tur, new SimVektor2(-0.8f, 10.6f));
                d.SaldiriSoguma = 100f;
                float hiz = d.Hiz;
                bool ulasti = false;
                for (int i = 0; i < (int)(60 * 20f / hiz) && !ulasti; i++)
                {
                    foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
                    d.TemasHasari = 0;
                    sim.Adim(Adimlik, HareketNiyeti.Bos);
                    foreach (ArenaEngeli e in h.Engeller) Dogrula(e.Uzaklik(d.Konum) > d.Yaricap - 0.12f, tur + " saksi icine girmemeli");
                    ulasti = SimVektor2.Mesafe(d.Konum, sim.OyuncuKonum) < d.Yaricap + 1.2f;
                }
                Dogrula(ulasti, tur + " adanin arkasindan oyuncuya ulasmali");
            }
        }

        private static DalgaSavasSimulasyonu KosucuKur(float duvarX, out DusmanVarligi kosucu, List<DalgaOlayi> olaylar)
        {
            SektorHaritasi h = AcikHarita();
            if (duvarX > 0f) h.Engeller = new[] { ArenaEngeli.Kutu(new SimVektor2(duvarX, 0f), 0.5f, 6f) };
            var sim = new DalgaSavasSimulasyonu();
            kosucu = TekDusman(sim, h, DusmanTuru.Kosucu, new SimVektor2(-4f, 0f));
            kosucu.SaldiriSoguma = 0f;
            kosucu.ItmeKalan = 0f;
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(kosucu.HucumHazirligi, "Menzildeki Kosucu cizgi gostermeli");
            Dogrula(kosucu.UyariSuresi >= 0.85f, "Kosucu cizgisi en az 0,85 sn olmali");
            return sim;
        }

        private static void Yalniz(DalgaSavasSimulasyonu sim, DusmanVarligi d)
        {
            foreach (DusmanVarligi x in sim.Dusmanlar) if (x != d) x.Hayatta = false;
        }

        private static void KosucuDuvaraCarpincaSersemlerTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = KosucuKur(2.5f, out DusmanVarligi k, olaylar);
            Dogrula(k.HucumCarpacak, "Hat engelde bitmeli");
            Yakin(k.HedefNokta.X, 2f - k.Yaricap, 0.12f, "Hat govdenin engele degdigi yerde bitmeli");
            int can = sim.OyuncuCan;
            float hamle = 0f, sersem = 0f;
            float enCokHiz = 0f, enAzHiz = float.MaxValue;
            for (int i = 0; i < 240; i++)
            {
                Yalniz(sim, k);
                SimVektor2 once = k.Konum;
                bool hamledeydi = k.Hucumda;
                // Yana çekil ve orada kal.
                sim.Adim(Adimlik, i < 35 ? Yuru(SimVektor2.Ileri) : HareketNiyeti.Bos, olaylar);
                if (hamledeydi && k.Hucumda)
                {
                    float hiz = SimVektor2.Mesafe(once, k.Konum) / Adimlik;
                    enCokHiz = Math.Max(enCokHiz, hiz);
                    enAzHiz = Math.Min(enAzHiz, hiz);
                    hamle += Adimlik;
                }
                if (k.SersemKalan > 0f)
                {
                    sersem += Adimlik;
                    if (hamledeydi) continue;
                    Dogrula(!k.SaldiriHazirliyor && !k.Hucumda, "Sersem Kosucu saldirmamali");
                }
                if (sersem > 0f && k.SersemKalan <= 0f) break;
            }
            Dogrula(hamle > 0.2f && enCokHiz - enAzHiz < 0.1f, $"Hamle sabit hizda olmali: {enAzHiz}-{enCokHiz}");
            Yakin(sersem, 1f, 0.06f, "Duvara carpan Kosucu 1 sn sersemlemeli");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.KosucuSersemledi).Count == 1, "Sersemleme tek kez bildirilmeli");
            Dogrula(sim.OyuncuCan == can, "Yana cikan oyuncu hasar almamali");

            // Savunmasız: sersemken üstüne basmak bile oyuncuya hasar vermez.
            k.SersemKalan = 0.5f;
            k.Konum = sim.OyuncuKonum + new SimVektor2(0.3f, 0f);
            for (int i = 0; i < 20; i++) { Yalniz(sim, k); sim.Adim(Adimlik, HareketNiyeti.Bos); }
            Dogrula(sim.OyuncuCan == can, "Sersem Kosucu temas hasari vermemeli");
        }

        private static void KosucuIsabetEderseSersemlemezTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = KosucuKur(2.5f, out DusmanVarligi k, olaylar);
            int can = sim.OyuncuCan;
            for (int i = 0; i < 90 && sim.OyuncuCan == can; i++) { Yalniz(sim, k); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(sim.OyuncuCan == can - 12, "Hatta kalan oyuncu 12 hasar almali: " + sim.OyuncuCan);
            for (int i = 0; i < 30; i++) { Yalniz(sim, k); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.KosucuSersemledi), "Isabet eden Kosucu sersemlememeli");
        }

        private static void KosucuBoslukIskalarsaSersemlemezTesti()
        {
            var olaylar = new List<DalgaOlayi>();
            DalgaSavasSimulasyonu sim = KosucuKur(0f, out DusmanVarligi k, olaylar);
            Dogrula(!k.HucumCarpacak, "Acik alanda hat duvara deymemeli");
            for (int i = 0; i < 120; i++) { Yalniz(sim, k); sim.Adim(Adimlik, i < 35 ? Yuru(SimVektor2.Ileri) : HareketNiyeti.Bos, olaylar); }
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.KosucuHamleBasladi), "Hamle yapilmali");
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.KosucuSersemledi), "Bosluga iskalayan sersemlememeli");
        }

        private static void KabukOnZirhiVeAcikSirtTesti()
        {
            foreach (bool onden in new[] { true, false })
            {
                var sim = new DalgaSavasSimulasyonu();
                DusmanVarligi k = TekDusman(sim, AcikHarita(), DusmanTuru.Kabuk, new SimVektor2(0f, 1.6f));
                k.Hiz = 0f;
                k.TemasHasari = 0;
                var olaylar = new List<DalgaOlayi>();
                for (int i = 0; i < 60 && !olaylar.Exists(o => o.Tur == DalgaOlayTuru.CekicSavruldu); i++)
                {
                    Yalniz(sim, k);
                    k.BakinisYon = new SimVektor2(0f, onden ? -1f : 1f);
                    olaylar.Clear();
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                }
                DalgaOlayi vurus = olaylar.Find(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && o.Kritik);
                int beklenen = onden ? (int)Math.Round(26 * 0.65f) : 26;
                Dogrula(vurus.Deger == beklenen, $"Kabuk {(onden ? "onden" : "arkadan")} {beklenen} hasar almali: {vurus.Deger}");
                Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.KabukZirhiTuttu) == onden, "Zirh olayi yalniz onden cikmali");
            }

            // Ağır döner: bir adımda arkasını dönemez.
            var s = new DalgaSavasSimulasyonu();
            DusmanVarligi agir = TekDusman(s, AcikHarita(), DusmanTuru.Kabuk, new SimVektor2(0f, 6f));
            agir.BakinisYon = SimVektor2.Ileri;
            Yalniz(s, agir);
            s.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(SimVektor2.Nokta(agir.BakinisYon, SimVektor2.Ileri) > 0.99f, "Kabuk aninda donmemeli");
        }

        private static void PirpirKabukArkasinaGecerTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            DusmanVarligi k = TekDusman(sim, AcikHarita(), DusmanTuru.Kabuk, new SimVektor2(0f, 6f));
            Sec(sim, "P1");
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 180; i++) { Yalniz(sim, k); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            List<DalgaOlayi> vuruslar = olaylar.FindAll(o => o.Tur == DalgaOlayTuru.DusmanVuruldu && !o.Kritik);
            Dogrula(vuruslar.Count >= 2, "Pirpir vurmali");
            Dogrula(vuruslar.TrueForAll(o => o.Deger == 14), "Pirpir sirttan tam 14 vurmali");
            Dogrula(vuruslar.TrueForAll(o => o.Baslangic.Y > o.Hedef.Y), "Pirpir vurusu Kabuk'un arkasindan gelmeli");

            // Arkası duvar doluysa geçemez: önden, azaltılmış vurur.
            SektorHaritasi h = AcikHarita();
            h.Engeller = new[] { ArenaEngeli.Kutu(new SimVektor2(0f, 7.7f), 3f, 1f) };
            sim = new DalgaSavasSimulasyonu();
            k = TekDusman(sim, h, DusmanTuru.Kabuk, new SimVektor2(0f, 6f));
            Sec(sim, "P1");
            k.Hiz = 0f;
            olaylar.Clear();
            for (int i = 0; i < 90; i++) { Yalniz(sim, k); k.BakinisYon = new SimVektor2(0f, -1f); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            DalgaOlayi ilk = olaylar.Find(o => o.Tur == DalgaOlayTuru.DusmanVuruldu);
            Dogrula(ilk.Deger == (int)Math.Round(14 * 0.65f), "Arkasi kapaliysa Pirpir onden vurmali: " + ilk.Deger);
        }

        private static SektorHaritasi KasaliHarita(params SimVektor2[] kasalar)
        {
            SektorHaritasi h = AcikHarita();
            h.Kasalar = kasalar;
            return h;
        }

        private static void KasaFitilPatlamaVeItmeTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            var yer = new SimVektor2(0f, 9.5f);
            DusmanVarligi d = TekDusman(sim, KasaliHarita(yer), DusmanTuru.Bit, new SimVektor2(5f, 9.5f), SilahTuru.IgneTufegi);
            d.Hiz = 0.001f;
            PatlayanKasa kasa = sim.Kasalar[0];
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 30; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(kasa.Durum == KasaDurumu.Hazir, "Uzaktaki dusman fitili yakmamali");

            d.Konum = yer + new SimVektor2(1.6f, 0f);
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(kasa.Durum == KasaDurumu.Fitil, "Yaklasan dusman fitili yakmali");
            int can = d.Can, oyuncuCan = sim.OyuncuCan;
            float fitil = 0f;
            while (kasa.Durum == KasaDurumu.Fitil && fitil < 2f)
            {
                Yalniz(sim, d);
                Dogrula(d.Can == can, "Fitil bitmeden hasar olmamali");
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                fitil += Adimlik;
            }
            Yakin(fitil, 0.6f, 0.03f, "Fitil 0,6 sn olmali");
            Dogrula(d.Can == can - 45, "Patlama 45 hasar vermeli: " + (can - d.Can));
            float once = SimVektor2.Mesafe(d.Konum, yer);
            for (int i = 0; i < 12; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(SimVektor2.Mesafe(d.Konum, yer) - once > 1.5f, "Patlama suruyu geri itmeli");
            d.Konum = yer + new SimVektor2(1f, 0f);
            for (int i = 0; i < 90; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.KasaPatladi).Count == 1, "Kasa bir kez patlamali");
            Dogrula(sim.OyuncuCan == oyuncuCan, "Oyuncu kasadan zarar gormemeli");

            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.Kasalar.Count == 1 && sim.Kasalar[0].Durum == KasaDurumu.Hazir, "Yeni kosuda kasa yenilenmeli");
        }

        private static void KasaZincirVeHamleBozmaTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            SektorHaritasi h = KasaliHarita(new SimVektor2(-4f, 1.7f), new SimVektor2(-4f, 3.9f));
            DusmanVarligi k = TekDusman(sim, h, DusmanTuru.Kosucu, new SimVektor2(-4f, 0f));
            k.SaldiriSoguma = 0f;
            var olaylar = new List<DalgaOlayi>();
            sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
            Dogrula(k.HucumHazirligi && sim.Kasalar[0].Durum == KasaDurumu.Fitil, "Hamle hazirligi ve fitil birlikte baslamali");
            Dogrula(sim.Kasalar[1].Durum == KasaDurumu.Hazir, "Uzak kasa henuz yanmamali");
            for (int i = 0; i < 40; i++) { Yalniz(sim, k); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(!k.HucumHazirligi && !k.Hucumda, "Patlama Kosucu hamlesini bozmali");
            for (int i = 0; i < 40; i++) { Yalniz(sim, k); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(sim.Kasalar[1].Durum == KasaDurumu.Patladi, "Yandaki kasa zincirle patlamali");
        }

        private static void KisaDokunmaKasayiAteslerTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici })
            {
                var sim = new DalgaSavasSimulasyonu();
                var yer = new SimVektor2(0f, 2f);
                DusmanVarligi d = TekDusman(sim, KasaliHarita(yer), DusmanTuru.Bit, new SimVektor2(0f, -7f), silah);
                d.Hiz = 0f;
                for (int i = 0; i < 60; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos); }
                Dogrula(sim.Kasalar[0].Durum == KasaDurumu.Hazir, "Dokunulmadan kasa hedef alinmamali");
                Dogrula(!sim.OncelikVer(new SimVektor2(6f, 6f)), "Bos yere dokunmak oncelik vermemeli");
                Dogrula(sim.OncelikVer(yer + new SimVektor2(0.6f, 0.3f)), "Kasaya dokunmak oncelik vermeli");
                for (int i = 0; i < 100 && sim.Kasalar[0].Durum == KasaDurumu.Hazir; i++) { Yalniz(sim, d); sim.Adim(Adimlik, HareketNiyeti.Bos); }
                Dogrula(sim.Kasalar[0].Durum != KasaDurumu.Hazir, silah + " dokunulan kasayi ateslemeli");
                sim.Adim(Adimlik, HareketNiyeti.Bos);
                Dogrula(sim.OncelikKalan <= 0f, "Yanan kasa onceligi birakmali");
            }
        }

        private static void KisaDokunmaElitOnceligiTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            SektorHaritasi h = AcikHarita();
            DusmanVarligi kabuk = TekDusman(sim, h, DusmanTuru.Kabuk, new SimVektor2(0f, 5f), SilahTuru.IgneTufegi);
            kabuk.Hiz = 0f;
            var bit = new DusmanVarligi { Id = 9001, Tur = DusmanTuru.Bit, Hayatta = true, Can = 5000, MaxCan = 5000, Yaricap = 0.42f, Konum = new SimVektor2(0f, -2f), BakinisYon = SimVektor2.Ileri };
            sim.Dusmanlar.Add(bit);
            Action temizle = () => { foreach (DusmanVarligi x in sim.Dusmanlar) if (x != kabuk && x != bit) x.Hayatta = false; };
            var olaylar = new List<DalgaOlayi>();

            Dogrula(!sim.OncelikVer(bit.Konum), "Bit elit degildir");
            Dogrula(sim.OncelikVer(kabuk.Konum) && sim.OncelikliDusman == kabuk, "Kabuk oncelik almali");
            float t = 0f;
            while (sim.OncelikKalan > 0f && t < 5f)
            {
                olaylar.Clear();
                temizle();
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                t += Adimlik;
                if (sim.OncelikKalan <= 0f) break;
                Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.AtesEdildi && o.HedefId != kabuk.Id), "Oncelik surerken yakin Bit secilmemeli");
            }
            Yakin(t, 2f, 0.05f, "Oncelik 2 sn surmeli");
            olaylar.Clear();
            for (int i = 0; i < 40; i++) { temizle(); sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar); }
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.AtesEdildi && o.HedefId == bit.Id), "Sure bitince en yakin hedefe donulmeli");

            Dogrula(sim.OncelikVer(kabuk.Konum), "Yeniden oncelik verilebilmeli");
            kabuk.Konum = new SimVektor2(0f, sim.OncelikMenzili + 1f);
            temizle();
            sim.Adim(Adimlik, HareketNiyeti.Bos);
            Dogrula(sim.OncelikKalan <= 0f && sim.OncelikliDusman == null, "Menzilden cikan hedef birakilmali");
            Dogrula(!sim.OncelikVer(kabuk.Konum), "Menzil disina oncelik verilmemeli");
        }
    }
}

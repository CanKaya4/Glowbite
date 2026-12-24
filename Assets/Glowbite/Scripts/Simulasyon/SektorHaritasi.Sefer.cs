using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Uyanan jeneratörün verdiği ödül. Kart her jeneratörde vardır; ayırıcı pay budur.</summary>
    public enum JeneratorOdulu
    {
        /// <summary>Can tamamen dolar.</summary>
        CanYenileme = 0,
        /// <summary>Koşu sonunda ödenen ek Polen.</summary>
        EkPolen = 1
    }

    /// <summary>Seferdeki bir jeneratör. Hat, uyanınca yanan bakır borudur: sonraki jeneratöre veya çıkışa uzanır.</summary>
    public sealed class JeneratorTanimi
    {
        public SimVektor2 Konum;
        public JeneratorOdulu Odul;
        public SimVektor2[] Hat = Array.Empty<SimVektor2>();
        /// <summary>Kuşatmanın koreografisi: (saniye, tür, adet) üçlüleri, zamana göre sıralı.</summary>
        public float[] KusatmaPlani = Array.Empty<float>();
    }

    /// <summary>Haritada hazır uyuyan sürü.</summary>
    public sealed class SuruTanimi
    {
        public SimVektor2 Konum;
        /// <summary>(tür, adet) ikilileri.</summary>
        public float[] Uyeler = Array.Empty<float>();
    }

    /// <summary>Yürünen alanın bir parçası. Her satırda (y) tek bir açık aralık verir; parçaların birleşimi haritadır.</summary>
    public sealed class AcikAlan
    {
        /// <summary>Kıvrılan yol: (x, y, yarı genişlik) üçlüleri, güneyden kuzeye.</summary>
        public float[] Yol;
        /// <summary>Oval açıklık: x, y, yarı en, yarı boy.</summary>
        public float[] Oval;
        /// <summary>Kutu: sol, sağ, alt, üst.</summary>
        public float[] Kutu;

        public bool Aralik(float y, out float sol, out float sag)
        {
            sol = sag = 0f;
            if (Kutu != null)
            {
                sol = Kutu[0];
                sag = Kutu[1];
                return y >= Kutu[2] && y <= Kutu[3];
            }
            if (Oval != null)
            {
                float v = (y - Oval[1]) / Oval[3];
                if (v * v >= 1f) return false;
                float yari = Oval[2] * (float)Math.Sqrt(1f - v * v);
                sol = Oval[0] - yari;
                sag = Oval[0] + yari;
                return true;
            }
            int son = Yol.Length - 3;
            if (y < Yol[1] || y > Yol[son + 1]) return false;
            int i = 3;
            while (i < son && y > Yol[i + 1]) i += 3;
            float u = (y - Yol[i - 2]) / Math.Max(1e-4f, Yol[i + 1] - Yol[i - 2]);
            float x = Yol[i - 3] + (Yol[i] - Yol[i - 3]) * u, r = Yol[i - 1] + (Yol[i + 2] - Yol[i - 1]) * u;
            sol = x - r;
            sag = x + r;
            return true;
        }
    }

    // Orman Geçidi seferi: 36×86 birimlik yürünen harita. Alt orman → 1. jeneratör terası → geçiş boğazı ve yan patika →
    // harabe avlusu → tepe terası. Sayılar TasarimVerisi/orman_seferi.json ile aynıdır (test kilitler).
    // Yükseklik burada yoktur; üç merdivenin yalnız yeri verilir.
    public sealed partial class SektorHaritasi
    {
        /// <summary>Boş değilse harita yürünerek oynanır: dalga sayacı yerine jeneratörler sırayla uyandırılır.</summary>
        public JeneratorTanimi[] Jeneratorler = Array.Empty<JeneratorTanimi>();
        /// <summary>Oyuncu yaklaşınca yerinde uyur bulunan sürüler.</summary>
        public SuruTanimi[] Suruler = Array.Empty<SuruTanimi>();
        /// <summary>Karşılaşma evresi başına gezgin gruplar: (tür, adet) ikilileri, sırayla gelir.</summary>
        public float[][] Gezginler = Array.Empty<float[]>();
        public AcikAlan[] Alanlar = Array.Empty<AcikAlan>();
        /// <summary>Merdivenler: orta x, alt y, üst y, yarı genişlik. Aynı y aralığındakiler tek basamaktır.</summary>
        public float[][] Merdivenler = Array.Empty<float[]>();
        /// <summary>Altın Ateşböceği'nin çıkabileceği iki yürüyüş aralığı (y): ilk ve ikinci yol.</summary>
        public float[] AltinAraligi = Array.Empty<float>();

        public bool SeferVar => Jeneratorler.Length > 0;

        /// <summary>Yanından her zaman kuru bir yol geçen asit birikintileri.</summary>
        public AsitBirikintisi[] Asitler = Array.Empty<AsitBirikintisi>();
        /// <summary>Yaylı mantarlar: A'ya basan B'ye fırlar.</summary>
        public (SimVektor2 A, SimVektor2 B)[] Mantarlar = Array.Empty<(SimVektor2, SimVektor2)>();
        /// <summary>Çökünce bu kutu engele dönüşür; o zamana kadar <see cref="Engeller"/> içinde değildir.</summary>
        public ArenaEngeli Kopru;
        public bool KopruVar;
        /// <summary>Lanetli sandık; gövdesi <see cref="Engeller"/> içindedir.</summary>
        public SimVektor2 Sandik;
        public bool SandikVar;
        /// <summary>Fenerle açılan duvar cebi ve zulanın düştüğü önü.</summary>
        public SimVektor2 Kose, KoseOnu;
        public bool KoseVar;

        public bool CevreVar => Asitler.Length > 0 || Mantarlar.Length > 0 || KopruVar || SandikVar || KoseVar;
        public const float SandikGovdeYari = 0.55f;

        /// <summary>Önceki koşuda oyuncuyu deviren türün beklediği yer.</summary>
        public SimVektor2 Intikam;
        public bool IntikamVar;
        /// <summary>Jeneratör yakmadan karanlıkta oyalananı Gece Avcısı kovalar.</summary>
        public bool GeceAvcisi;
        /// <summary>Koşu başında seçilen yan silah aktif başlar; diğer iki yan silahın kartları tekliften çıkar.</summary>
        public bool YanSilahSecimi;
        /// <summary>Her sınıfın ana silahı ritmik bir güçlü vuruş yapar (3. ok, zincir, 3. savurma, 4. yumruk).</summary>
        public bool SinifPasifi;
        /// <summary>Uyanan jeneratör yakındaki uyuyanları hep birden kaldırır ve kendine çeker.</summary>
        public bool KusatmaAkini;
        /// <summary>Zincir sürdükçe saldırı ve yürüyüş hızlanır.</summary>
        public bool KomboAkisi;
        /// <summary>Bit ve Kazıcı temel silahla 1–2 vuruşta ölür (gece tehdidiyle de); kuşatmada bol gelirler.</summary>
        public bool KirilganSuru;
        /// <summary>
        /// Yolun iki evre sınırı (y): altı alt bölge, arası orta geçiş, üstü üst avlu. Doluysa farklı türden tehditler
        /// (Koşucu, Tüküren, Dikenli, Güve) sırayla gelir ve sırayla saldırır.
        /// </summary>
        public float[] EvreSinirlari = Array.Empty<float>();

        public const float SeferSatir = 0.75f;

        /// <summary>Bir satırdaki açık aralıklar: soldan sağa, üst üste binenler birleşik.</summary>
        public void AcikAraliklar(float y, List<(float Sol, float Sag)> liste)
        {
            liste.Clear();
            foreach (AcikAlan a in Alanlar)
                if (a.Aralik(y, out float sol, out float sag)) liste.Add((Math.Max(sol, -YariGenislik), Math.Min(sag, YariGenislik)));
            liste.Sort((p, q) => p.Sol.CompareTo(q.Sol));
            for (int i = 1; i < liste.Count; i++)
            {
                if (liste[i].Sol > liste[i - 1].Sag + 0.05f) continue;
                liste[i - 1] = (liste[i - 1].Sol, Math.Max(liste[i - 1].Sag, liste[i].Sag));
                liste.RemoveAt(i--);
            }
        }

        // Açık aralıkların tümleyeni satır satır kutudur: çizilen kıyı ile çarpılan kıyı aynı sayılardan çıkar.
        private static ArenaEngeli[] SeferEngelleri(SektorHaritasi h, SimVektor2[] sutunlar, float sutunYari)
        {
            const float dis = 2f;
            var e = new List<ArenaEngeli>(320);
            var acik = new List<(float Sol, float Sag)>(6);
            // Satırlar merdivenlerin ağzında da bölünür: rampa ile kutu aynı çizgide biter.
            var kesim = new List<float>();
            for (float y = -h.YariDerinlik; y < h.YariDerinlik - 0.01f; y += SeferSatir) kesim.Add(y);
            foreach (float[] m in h.Merdivenler)
                foreach (float y in new[] { m[1], m[2] })
                    if (!kesim.Exists(k => Math.Abs(k - y) < 0.01f)) kesim.Add(y);
            kesim.Add(h.YariDerinlik);
            kesim.Sort();
            for (int i = 1; i < kesim.Count; i++)
            {
                float alt = kesim[i - 1], ust = kesim[i], y = (alt + ust) * 0.5f, yari = (ust - alt) * 0.5f, x = -h.YariGenislik - dis;
                h.AcikAraliklar(y, acik);
                foreach ((float sol, float sag) in acik)
                {
                    if (sol - x > 0.02f) e.Add(ArenaEngeli.Kutu(V((x + sol) * 0.5f, y), (sol - x) * 0.5f, yari));
                    x = sag;
                }
                float son = h.YariGenislik + dis;
                if (son - x > 0.02f) e.Add(ArenaEngeli.Kutu(V((x + son) * 0.5f, y), (son - x) * 0.5f, yari));
            }
            foreach (JeneratorTanimi j in h.Jeneratorler) e.Add(ArenaEngeli.Daire(j.Konum, OrmanKaide));
            foreach (SimVektor2 s in sutunlar) e.Add(ArenaEngeli.Daire(s, sutunYari));
            return e.ToArray();
        }

        /// <summary>Harabe avlusundaki kırık sütunlar.</summary>
        public static readonly SimVektor2[] SeferSutunlari = { V(-4.6f, 23.4f), V(4.4f, 23.4f), V(-4.6f, 27.6f), V(4.4f, 27.6f), V(-8.6f, 36.6f), V(8.6f, 36.6f) };
        public const float SeferSutunYari = 0.62f;

        private static AcikAlan Yol(params float[] p) => new AcikAlan { Yol = p };
        private static AcikAlan Oval(float x, float y, float en, float boy) => new AcikAlan { Oval = new[] { x, y, en, boy } };
        private static AcikAlan Alan(float sol, float sag, float alt, float ust) => new AcikAlan { Kutu = new[] { sol, sag, alt, ust } };
        private static SuruTanimi Suru(float x, float y, params float[] uyeler) => new SuruTanimi { Konum = V(x, y), Uyeler = uyeler };

        public static SektorHaritasi OrmanSeferi()
        {
            const float m = OrmanMerdivenYari;
            var h = new SektorHaritasi
            {
                Ad = "Orman Geçidi",
                YariGenislik = 18f,
                YariDerinlik = 43f,
                Baslangic = V(0f, -39.6f),
                Jenerator = V(-2.4f, -3.8f),
                Odul = V(-11.2f, 8.4f),
                KuzeyY = 19f,
                AkisPenceresi = 24f,
                Alanlar = new[]
                {
                    // 1. bölge: kıvrılan patika, dört yan cep ve ağızları
                    Yol(0f, -42.2f, 2.8f, -0.4f, -38f, 3.1f, -3.4f, -32f, 3.1f, -2.6f, -27f, 3.2f, 2.4f, -22f, 3.2f, 2.8f, -18f, 3.1f, 0f, -14.2f, 2.9f, 0f, -12.3f, 2.3f),
                    Oval(-11.4f, -30.6f, 5.6f, 3.7f), Alan(-8f, -4f, -32f, -29.2f),
                    Oval(9.4f, -28.4f, 5.6f, 3.9f), Alan(-1f, 5f, -29.8f, -27f),
                    Oval(-9.2f, -19.4f, 5.6f, 3.7f), Alan(-5f, 0.6f, -20.8f, -18f),
                    Oval(12f, -17f, 4.8f, 3.4f), Alan(4f, 9f, -18.4f, -15.6f),
                    // 1. merdiven ve jeneratör terası
                    Alan(-m, m, -12.4f, -8.9f),
                    Alan(-6.2f, 6f, -9f, 1.6f), Oval(-5.4f, -3.6f, 3.4f, 4f),
                    // Geçiş boğazı: dar kayalık
                    Yol(-2.6f, 1.4f, 2.6f, -4.4f, 5f, 2.3f, -3.6f, 9f, 2.3f, -1f, 12.6f, 2.3f, 0f, 15.3f, m),
                    // Batı oyuğu: sandık
                    Oval(-10.8f, 8.2f, 4.2f, 3.3f), Alan(-8f, -4f, 7f, 9.6f),
                    // Doğu yan patikası ve ortasındaki geniş açıklık
                    Alan(5f, 10.6f, -6f, -3f), Yol(10.4f, -6.4f, 2.4f, 12f, -1f, 2.3f, 12.4f, 5.5f, 2.4f, 11.2f, 11f, 2.3f, 10f, 15.3f, m), Oval(12.4f, 5.4f, 4.9f, 4f),
                    // 2. merdivenler (boğaz ve yan patika)
                    Alan(-m, m, 15.1f, 18.6f), Alan(10f - m, 10f + m, 15.1f, 18.6f),
                    // 2. bölge: harabe avlusu
                    Alan(-m, m, 18.5f, 20.4f), Alan(10f - m, 10f + m, 18.5f, 20.4f),
                    Alan(-9f, 12.4f, 19.8f, 29.4f), Oval(-9.6f, 24.8f, 6f, 4.2f), Oval(12f, 25f, 4.8f, 3.8f),
                    // 3. merdiven ve tepe terası
                    Alan(-m, m, 29.3f, 33.6f),
                    Alan(-8f, 8f, 33.5f, 41.6f), Oval(0f, 37.4f, 11.4f, 4.2f)
                },
                Merdivenler = new[]
                {
                    new[] { 0f, -12.4f, -9f, m }, new[] { 0f, 15.1f, 18.5f, m }, new[] { 10f, 15.1f, 18.5f, m }, new[] { 0f, 30.1f, 33.5f, m }
                },
                Jeneratorler = new[]
                {
                    new JeneratorTanimi
                    {
                        Konum = V(-2.4f, -3.8f),
                        Odul = JeneratorOdulu.CanYenileme,
                        // Sürü + az Koşucu → sürü + aralıklı Tüküren → Kabuk liderliğinde sıkıştırma.
                        KusatmaPlani = new[]
                        {
                            0f, Bit, 5f, 3f, Bit, 4f, 5f, Kosucu, 1f, 7f, Bit, 2f,
                            9f, Tukuren, 1f, 10.5f, Bit, 3f, 14f, Tukuren, 1f, 15f, Kazici, 1f, 15.5f, Bit, 2f,
                            17.5f, Kabuk, 1f, 18f, Bit, 4f, 21f, Kabuk, 1f
                        },
                        // Boğazın batı kıyısını, 2. ve 3. merdivenin yanını izler; 2. jeneratörün kaidesinde biter.
                        Hat = new[]
                        {
                            V(-2.4f, -3.8f), V(-3.6f, -1.6f), V(-3.6f, 1.6f), V(-5.6f, 4.8f), V(-4.9f, 9.2f), V(-2.5f, 12.6f), V(-1.75f, 14.9f), V(-1.75f, 19.4f),
                            V(-2.9f, 21.6f), V(-2.9f, 28f), V(-1.75f, 29.6f), V(-1.75f, 34.2f), V(-3f, 36.2f), V(-3f, 38.2f)
                        }
                    },
                    new JeneratorTanimi
                    {
                        Konum = V(-3f, 38.2f),
                        Odul = JeneratorOdulu.EkPolen,
                        Hat = new[] { V(-3f, 38.2f), V(-0.4f, 38.9f), V(3.4f, 38.9f), V(3.4f, 41.6f) },
                        // Sürü + Koşucu → sürü + aralıklı Güve → Dikenli liderliğinde sıkıştırma.
                        KusatmaPlani = new[]
                        {
                            0f, Bit, 5f, 2.5f, Kazici, 1f, 4.5f, Bit, 4f, 5.5f, Kosucu, 1f,
                            9f, Guve, 1f, 10f, Bit, 4f, 13.5f, Guve, 1f, 15f, Kazici, 1f,
                            17.5f, Dikenli, 1f, 18f, Bit, 4f, 20.5f, Bit, 3f, 21f, Dikenli, 1f
                        }
                    }
                },
                // Tokmak'ın kapısı ve avludan çıkan yedek yolu; başka giriş yoktur, gerisi yuvalardan gelir.
                Girisler = new[] { V(4.6f, 40f), V(0f, 27f) },
                Yuvalar = new[]
                {
                    V(-1.8f, -34.8f), V(-8f, -28.8f), V(-3.2f, -26.2f), V(6f, -30.2f), V(4.5f, -20.8f), V(-6.4f, -17.6f), V(9.4f, -15.4f), V(-1.6f, -14.6f),
                    V(4.8f, -7.8f), V(-7.6f, -2f), V(4.8f, 0.2f), V(9f, -5f), V(-1.6f, 2.4f), V(-8.4f, 9.6f), V(14.6f, 7.4f), V(0.5f, 13.4f), V(9.6f, 11.6f),
                    V(-7.8f, 21.2f), V(7.6f, 21f), V(-12.6f, 25.6f), V(1.6f, 26f), V(13.6f, 24f), V(6.4f, 28.4f),
                    V(6.6f, 34.6f), V(-9.4f, 38.2f), V(-6.4f, 34.6f), V(9.6f, 38f)
                },
                Kasalar = new[]
                {
                    V(-10.2f, -32.4f), V(8f, -26.6f), V(-9.6f, -21f), V(13.4f, -18.2f), V(3.6f, -2.2f), V(-5.6f, 6.6f), V(13.6f, 3.6f), V(-9.6f, 27f), V(2.2f, 22f), V(11.4f, 27f), V(6.2f, 37.6f)
                },
                // Ağızların, merdiven diplerinin ve jeneratör halkalarının dışında: her sürüye yaklaşırken bir seçenek.
                Calilar = new[]
                {
                    V(0.2f, -36.4f), V(-7.4f, -31.4f), V(5.2f, -28.6f), V(0.2f, -24.6f), V(-5.6f, -19.2f), V(8.2f, -17.2f), V(0f, -16.4f),
                    V(4.4f, -5.2f), V(-3f, 7.2f), V(9.2f, 5f), V(10f, 9.1f), V(-13f, 9.6f),
                    V(-6.6f, 25f), V(1.6f, 28f), V(8.6f, 25.4f), V(4.8f, 35.4f)
                },
                // Alt bölge: bol sürü ve az Koşucu. Orta: sürüye tek tür eşlik eder. Üst: Kabuk veya Dikenli önderliğinde sıkışma.
                Suruler = new[]
                {
                    Suru(-4.2f, -30.6f, Bit, 5f), Suru(-12.6f, -30f, Bit, 5f), Suru(10.6f, -29.2f, Bit, 5f), Suru(2.6f, -22.4f, Bit, 6f),
                    Suru(-10.8f, -18.6f, Bit, 4f, Kosucu, 1f), Suru(12.6f, -16.2f, Bit, 6f), Suru(2.8f, -7.2f, Bit, 6f),
                    Suru(-4.4f, 4.4f, Bit, 7f), Suru(-11.4f, 6.8f, Bit, 3f, Tukuren, 1f), Suru(12f, 6.2f, Bit, 6f, Guve, 2f), Suru(11.2f, 13.6f, Bit, 4f, Guve, 1f),
                    Suru(-11f, 24.4f, Dikenli, 1f, Bit, 6f), Suru(0f, 24f, Kabuk, 2f, Bit, 6f), Suru(12.6f, 25.6f, Dikenli, 1f, Bit, 6f), Suru(1.6f, 37f, Kabuk, 1f, Bit, 5f)
                },
                Gezginler = new[]
                {
                    new[] { Bit, 4f, Bit, 5f, Kosucu, 1f, Bit, 5f, Kazici, 1f },
                    new[] { Bit, 5f, Guve, 1f, Bit, 6f, Tukuren, 1f, Kazici, 2f },
                    new[] { Bit, 6f, Kabuk, 1f, Bit, 6f, Dikenli, 1f, Kazici, 2f }
                },
                EvreSinirlari = new[] { 1.6f, 18.5f },
                KomboAkisi = true,
                KirilganSuru = true,
                // Çevre silahları: yürüyüşte 20–30 sn'de bir karşılaşma. Her asidin yanında kuru yol, köprünün yanında uzun yol vardır.
                Asitler = new[] { new AsitBirikintisi(V(0.7f, -20.9f), 1.2f), new AsitBirikintisi(V(10.6f, 2.4f), 1.25f), new AsitBirikintisi(V(4.6f, 25.5f), 1.3f) },
                // Doğu cebinden yan patikaya, yan patikadan avluya: ikisi de merdiveni atlayan tek yönlü kestirmedir.
                Mantarlar = new[] { (V(12f, -14.4f), V(11.2f, -4.2f)), (V(12.3f, 10.4f), V(11.2f, 21.6f)) },
                Kopru = ArenaEngeli.Kutu(V(-2.25f, 10.9f), 3.35f, 1.2f),
                KopruVar = true,
                Sandik = V(-13.2f, 23.4f),
                SandikVar = true,
                Kose = V(-12.4f, -26.9f),
                KoseOnu = V(-12.4f, -28.2f),
                KoseVar = true,
                // Haritanın ortası: iki yolun da başladığı terasın kuzeyi, jeneratör halkasının dışı.
                Intikam = V(2.2f, -0.2f),
                IntikamVar = true,
                GeceAvcisi = true,
                YanSilahSecimi = true,
                SinifPasifi = true,
                KusatmaAkini = true,
                AltinAraligi = new[] { -30f, -16f, 4f, 24f },
                BakirHatlar = Array.Empty<SimVektor2[]>(),
                AkilliSuru = true,
                BagimsizNisan = true,
                KeskinHareket = true,
                TurRitmi = true,
                AltinBocek = true,
                ZincirSayaci = true,
                UyuyanSuru = true,
                SarjHalkada = true,
                GirislerOrtulu = true,
                TokmakGirisAdedi = 2,
                JeneratorGovdesiEngel = true,
                JeneratorErisim = 3.2f
            };
            h.BakirHatlar = Array.ConvertAll(h.Jeneratorler, j => j.Hat);
            var engeller = new List<ArenaEngeli>(SeferEngelleri(h, SeferSutunlari, SeferSutunYari)) { ArenaEngeli.Daire(h.Sandik, SandikGovdeYari) };
            h.Engeller = engeller.ToArray();
            return h;
        }
    }
}

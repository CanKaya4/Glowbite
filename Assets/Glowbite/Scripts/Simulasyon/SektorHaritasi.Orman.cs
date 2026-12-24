using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Orman Geçidi: alt patika → taş merdiven → jeneratör terası → kemer. Sayılar TasarimVerisi/orman_gecidi.json
    // ile aynıdır (test kilitler). Yükseklik burada yoktur; onu yalnız sunum katmanı bilir.
    public sealed partial class SektorHaritasi
    {
        /// <summary>Alt patikanın orta çizgisi (güneyden kuzeye).</summary>
        public static readonly SimVektor2[] OrmanOmurga = { V(0.6f, -19f), V(-0.6f, -13f), V(-1.3f, -8f), V(0.1f, -4f), V(1.1f, -1f), V(0.1f, 2.4f) };
        public const float OrmanPatikaYari = 3f, OrmanMerdivenYari = 2.19f, OrmanMerdivenAlt = 2.15f, OrmanMerdivenUst = 5.5f;
        public const float OrmanTerasYari = 4.6f, OrmanKemerAlt = 11.85f, OrmanKemerUst = 12.95f;
        public const float OrmanKemerSol = 0.25f, OrmanKemerSag = 2.35f, OrmanArkaSol = -0.6f, OrmanArkaSag = 3.6f, OrmanKaide = 1.45f;
        private const float OrmanSatir = 0.75f;

        // Saniye, tür, adet. İlk dakikada Bit sürüsü, Koşucu, Kabuk, Tüküren ve Kazıcı sırayla tanıtılır.
        private const float Bit = 0f, Kosucu = 1f, Kabuk = 2f, Tukuren = 4f, Kazici = 5f, Dikenli = 9f, Guve = 10f;
        public static readonly float[][] OrmanDalgalari =
        {
            new[] { 0f, Bit, 3f, 4f, Bit, 3f, 6f, Kosucu, 1f, 10f, Bit, 3f, 12f, Kabuk, 1f },
            new[] { 0f, Bit, 3f, 2f, Kosucu, 1f, 5f, Tukuren, 1f, 7f, Bit, 4f, 10f, Kazici, 1f, 12f, Kosucu, 1f, 15f, Bit, 3f },
            new[] { 0f, Bit, 4f, 2f, Kabuk, 1f, 5f, Kosucu, 2f, 8f, Tukuren, 1f, 10f, Bit, 4f, 12f, Kazici, 1f, 14f, Tukuren, 1f, 16f, Kabuk, 1f }
        };

        public static float OrmanOmurgaX(float y)
        {
            for (int i = 1; i < OrmanOmurga.Length; i++)
            {
                SimVektor2 a = OrmanOmurga[i - 1], b = OrmanOmurga[i];
                if (y <= b.Y || i == OrmanOmurga.Length - 1) return a.X + (b.X - a.X) * Math.Max(0f, Math.Min(1f, (y - a.Y) / (b.Y - a.Y)));
            }
            return 0f;
        }

        public static SektorHaritasi OrmanGecidi()
        {
            var h = new SektorHaritasi
            {
                Ad = "Orman Geçidi",
                YariGenislik = 6f,
                YariDerinlik = 16.5f,
                Baslangic = V(-0.7f, -6.6f),
                Jenerator = V(-1.7f, 9f),
                Odul = V(3.4f, 10.4f),
                KuzeyY = 12.4f,
                Girisler = new[] { V(0.1f, -15.4f), V(1.5f, 15.4f) },
                Yuvalar = new[] { V(1.3f, -13.4f), V(-3f, -11.4f), V(1.2f, -7.6f), V(-2.6f, -5.6f), V(2.5f, -3.2f), V(-1f, -1.2f), V(3.6f, 7f), V(3f, 10.8f) },
                Kasalar = new[] { V(1.2f, -10.6f), V(2.9f, -0.9f), V(-3.9f, 6.5f), V(3.9f, 8.9f) },
                BakirHatlar = new[]
                {
                    new[] { V(-1.7f, 9f), V(-2.47f, 8.2f), V(-2.47f, 2.08f), V(-1.95f, 2.08f), V(-1.95f, -2.3f), V(-2.7f, -2.3f), V(-2.7f, -4.6f) }
                },
                KusatmaDalgasi = 4,
                EkDalga = FideEkDalga,
                AkilliSuru = true,
                BagimsizNisan = true,
                KeskinHareket = true,
                TurRitmi = true,
                AltinBocek = true,
                ZincirSayaci = true,
                // Patikanın kenarları, merdiven dibi, teras girişi ve kemerin ardı; hepsi jeneratör halkasının dışında.
                Calilar = new[] { V(-2.3f, -13.4f), V(-3.3f, -8.8f), V(1.9f, -5.5f), V(2.6f, 1.2f), V(1.9f, 6.2f), V(2.8f, 14.1f) },
                UyuyanSuru = true,
                SarjHalkada = true,
                DalgaPlani = OrmanDalgalari,
                GirislerOrtulu = true,
                TokmakGirisAdedi = 1,
                JeneratorGovdesiEngel = true,
                JeneratorErisim = 3.2f
            };

            var e = new List<ArenaEngeli>(64);
            void Bosluk(float alt, float ust, float sol, float sag)
            {
                const float dis = 8f;
                float y = (alt + ust) * 0.5f, yari = (ust - alt) * 0.5f;
                e.Add(ArenaEngeli.Kutu(V((sol - dis) * 0.5f, y), (sol + dis) * 0.5f, yari));
                e.Add(ArenaEngeli.Kutu(V((sag + dis) * 0.5f, y), (dis - sag) * 0.5f, yari));
            }
            for (float y = -h.YariDerinlik; y < OrmanMerdivenAlt - 0.01f; y += OrmanSatir)
            {
                float ust = Math.Min(y + OrmanSatir, OrmanMerdivenAlt), x = OrmanOmurgaX((y + ust) * 0.5f);
                Bosluk(y, ust, x - OrmanPatikaYari, x + OrmanPatikaYari);
            }
            Bosluk(OrmanMerdivenAlt, OrmanMerdivenUst, -OrmanMerdivenYari, OrmanMerdivenYari);
            Bosluk(OrmanMerdivenUst, OrmanKemerAlt, -OrmanTerasYari, OrmanTerasYari);
            Bosluk(OrmanKemerAlt, OrmanKemerUst, OrmanKemerSol, OrmanKemerSag);
            Bosluk(OrmanKemerUst, h.YariDerinlik, OrmanArkaSol, OrmanArkaSag);
            e.Add(ArenaEngeli.Daire(h.Jenerator, OrmanKaide));
            h.Engeller = e.ToArray();
            return h;
        }
    }
}

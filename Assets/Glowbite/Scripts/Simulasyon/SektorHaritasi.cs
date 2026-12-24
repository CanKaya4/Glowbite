using System;

namespace Glowbite.Simulasyon
{
    /// <summary>
    /// Bir sektörün saf yerleşim verisi. Simülasyon ve sahne kurucu aynı nesneyi okur;
    /// Fide Tezgâhı sayıları TasarimVerisi/fide_tezgahi.json ile aynıdır (test kilitler).
    /// </summary>
    public sealed partial class SektorHaritasi
    {
        public string Ad = "";
        public float YariGenislik;
        public float YariDerinlik;
        public SimVektor2 Baslangic;
        public SimVektor2 Jenerator;
        public SimVektor2 Odul;
        /// <summary>Bu çizginin kuzeyinde ışık tonu serinler. Kural etkisi yoktur.</summary>
        public float KuzeyY;
        public ArenaEngeli[] Engeller = Array.Empty<ArenaEngeli>();
        /// <summary>Kenardaki girişler. Yalnız görüş dışındayken kullanılır.</summary>
        public SimVektor2[] Girisler = Array.Empty<SimVektor2>();
        /// <summary>Görünür böcek yuvaları; önce titreşir, sonra çıkış verir.</summary>
        public SimVektor2[] Yuvalar = Array.Empty<SimVektor2>();
        public SimVektor2[] Kasalar = Array.Empty<SimVektor2>();
        /// <summary>Jeneratörden çıkan bakır hatlar; her biri kırık çizgidir.</summary>
        public SimVektor2[][] BakirHatlar = Array.Empty<SimVektor2[]>();
        /// <summary>Jeneratör kuşatmasının dalgası; sonraki dalga Tokmak'tır. 0 ise sektör akışı kapalıdır.</summary>
        public int KusatmaDalgasi;
        /// <summary>Bölüm dalga sayısına eklenen ilk durak (1-5).</summary>
        public int EkDalga;

        /// <summary>Böcekler yandan açılır ve temas yerine uyarılı kısa hamleyle vurur.</summary>
        public bool AkilliSuru;
        /// <summary>Fener ve ana silah yürüyüşten bağımsız olarak en yakın tehdide kilitlenir (kiting).</summary>
        public bool BagimsizNisan;
        /// <summary>Çok kısa kalkış, anında duruş; joystick tam hıza yarı yolda çıkar.</summary>
        public bool KeskinHareket;
        /// <summary>Böcek türleri ayrı ritimle yürür, sekmesi ve hamlesi türe göre değişir.</summary>
        public bool TurRitmi;
        /// <summary>Koşuda bir iki kez kaçan Altın Ateşböceği çıkar.</summary>
        public bool AltinBocek;
        /// <summary>Art arda ölümler zincir sayılır ve küçük XP ödülü verir.</summary>
        public bool ZincirSayaci;
        /// <summary>Saklanma çalılarının merkezleri. Boşsa gizlenme ve pusu yoktur.</summary>
        public SimVektor2[] Calilar = Array.Empty<SimVektor2>();
        /// <summary>Yuvalardan çıkan küçük grupların bir kısmı uyur.</summary>
        public bool UyuyanSuru;
        /// <summary>Kuşatma sayacı yalnız oyuncu jeneratör halkasındayken işler.</summary>
        public bool SarjHalkada;
        /// <summary>1. dalgadan başlayan özel akış; her dalga (saniye, tür, adet) üçlüleridir. Boş dalga ortak düzeni kullanır.</summary>
        public float[][] DalgaPlani = Array.Empty<float[]>();
        /// <summary>Harita ekrana sığar: girişler görüş dışı aranmaz, sisin örttüğü uzaklıkta kullanılır.</summary>
        public bool GirislerOrtulu;
        /// <summary>Tokmak yalnız listenin başındaki bu kadar girişe sığar.</summary>
        public int TokmakGirisAdedi = int.MaxValue;
        /// <summary>Jeneratör kaidesi Engeller içindedir; konumu oradan itilmez.</summary>
        public bool JeneratorGovdesiEngel;
        /// <summary>Kuşatmayı başlatan uzaklık; 0 ise genel değer.</summary>
        public float JeneratorErisim;
        /// <summary>Akış alanının oyuncu çevresinde güncellediği karenin kenarı; 0 ise bütün harita.</summary>
        public float AkisPenceresi;

        public const int FideEkDalga = 5;

        /// <summary>Noktanın en yakın bakır hatta uzaklığı.</summary>
        public float HattaUzaklik(SimVektor2 p, out SimVektor2 yakin)
        {
            float enKisa = float.MaxValue;
            yakin = p;
            foreach (SimVektor2[] hat in BakirHatlar)
            {
                float m = HatUzakligi(hat, p, out SimVektor2 q);
                if (m >= enKisa) continue;
                enKisa = m;
                yakin = q;
            }
            return enKisa;
        }

        /// <summary>Noktanın tek bir hatta uzaklığı.</summary>
        public static float HatUzakligi(SimVektor2[] hat, SimVektor2 p, out SimVektor2 yakin)
        {
            float enKisa = float.MaxValue;
            yakin = p;
            for (int i = 1; i < hat.Length; i++)
            {
                SimVektor2 ab = hat[i] - hat[i - 1];
                float t = Math.Max(0f, Math.Min(1f, SimVektor2.Nokta(p - hat[i - 1], ab) / Math.Max(1e-6f, ab.UzunlukKare)));
                SimVektor2 q = hat[i - 1] + ab * t;
                float m = SimVektor2.Mesafe(p, q);
                if (m >= enKisa) continue;
                enKisa = m;
                yakin = q;
            }
            return enKisa;
        }

        private static SimVektor2 V(float x, float y) => new SimVektor2(x, y);
        private static ArenaEngeli Saksi(float x, float y, float r) => ArenaEngeli.Daire(V(x, y), r);

        /// <summary>
        /// İki saksı adasının çevresinde iki geniş dönüş, ortada geniş koridor, doğuda tek ağızlı küçük cep.
        /// Bölgeyi kilitleyen kapı veya dar geçit yoktur.
        /// </summary>
        public static SektorHaritasi FideTezgahi()
        {
            return new SektorHaritasi
            {
                Ad = "Fide Tezgâhı",
                YariGenislik = 13f,
                YariDerinlik = 16f,
                Baslangic = V(0f, 0f),
                Jenerator = V(-7.6f, -3.2f),
                Odul = V(11.2f, 0.4f),
                KuzeyY = 9.5f,
                Engeller = new[]
                {
                    // Kuzey adası
                    Saksi(-3.2f, 6.4f, 1.35f), Saksi(-0.6f, 7.4f, 1.35f), Saksi(-0.9f, 5.0f, 1.2f), Saksi(1.7f, 6.2f, 1.35f),
                    // Güney adası
                    Saksi(3.0f, -6.6f, 1.35f), Saksi(0.4f, -7.6f, 1.35f), Saksi(0.6f, -5.2f, 1.2f), Saksi(-2.1f, -6.3f, 1.35f),
                    // Doğu cebi: üst ve alt kol, ağız batıya açık
                    Saksi(8.6f, 3.6f, 0.75f), Saksi(10.0f, 3.9f, 0.75f), Saksi(11.4f, 3.7f, 0.75f), Saksi(12.6f, 3.9f, 0.75f),
                    Saksi(8.6f, -2.8f, 0.75f), Saksi(10.0f, -3.1f, 0.75f), Saksi(11.4f, -2.9f, 0.75f), Saksi(12.6f, -3.1f, 0.75f),
                    // Dış yolları kıran tek saksılar
                    Saksi(-8.5f, 1.8f, 1.05f), Saksi(-8.8f, -9.2f, 1.05f), Saksi(8.0f, 11.0f, 1.05f), Saksi(8.6f, -11.4f, 1.05f)
                },
                Girisler = new[]
                {
                    V(-8f, 15.2f), V(0f, 15.2f), V(8f, 15.2f),
                    V(12.2f, 12f), V(12.2f, 7f), V(12.2f, -7f),
                    V(8f, -15.2f), V(0f, -15.2f), V(-8f, -15.2f),
                    V(-12.2f, -11f), V(-12.2f, -1f), V(-12.2f, 8f)
                },
                Yuvalar = new[] { V(-8.8f, 11.4f), V(6.8f, 7.2f), V(7.4f, -7.8f), V(-5.6f, -12.2f) },
                Kasalar = new[] { V(5.2f, 1.6f), V(-5.4f, 1.0f), V(-7.0f, 7.0f), V(4.8f, 10.2f), V(-5.8f, -7.6f), V(5.6f, -3.0f) },
                // Doğu: orta koridordan cepteki ödüle. Kuzey ve güney: batıdaki iki yuvaya.
                BakirHatlar = new[]
                {
                    new[] { V(-7.6f, -3.2f), V(-3.4f, -1.6f), V(3.2f, -0.6f), V(11.2f, 0.4f) },
                    new[] { V(-7.6f, -3.2f), V(-6.5f, 1.4f), V(-6.0f, 8.6f), V(-8.8f, 11.4f) },
                    new[] { V(-7.6f, -3.2f), V(-6.8f, -8.4f), V(-5.6f, -12.2f) }
                },
                KusatmaDalgasi = 4,
                EkDalga = FideEkDalga
            };
        }
    }
}

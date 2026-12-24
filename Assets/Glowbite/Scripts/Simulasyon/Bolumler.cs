using System;

namespace Glowbite.Simulasyon
{
    public sealed class BolumTanimi
    {
        /// <summary>TasarimVerisi/bolgeler.json kimliği.</summary>
        public readonly string Id;
        public readonly string Ad;
        public readonly int DalgaSayisi;
        public readonly float CanCarpani;
        public readonly float HizCarpani;
        public readonly float OdulCarpani;
        /// <summary>Zaferi bu bölümü açan bölüm; ilk bölümde null.</summary>
        public readonly string Gerekli;
        public readonly string SahneAdi;

        public BolumTanimi(string id, string ad, int dalgaSayisi, float canCarpani, float hizCarpani, float odulCarpani,
            string gerekli = null, string sahneAdi = "CamSera_Savas")
        {
            Id = id;
            Ad = ad;
            DalgaSayisi = dalgaSayisi;
            CanCarpani = canCarpani;
            HizCarpani = hizCarpani;
            OdulCarpani = odulCarpani;
            Gerekli = gerekli;
            SahneAdi = sahneAdi;
        }
    }

    /// <summary>
    /// Bölüm listesi: kurallar.json "chapters" (test kilitler). Kayıt sıraya göre tutulduğu için
    /// yeni bölüm yalnız sona eklenir. Boss her bölümün son dalgasıdır.
    /// </summary>
    public static class Bolumler
    {
        public static readonly BolumTanimi[] Tumu =
        {
            new BolumTanimi("R", "Cam Sera", 5, 1f, 1f, 1f),
            new BolumTanimi("A", "Kızıl Bahçe", 6, 1.25f, 1.08f, 1.25f, "R"),
            new BolumTanimi("I", "Kutup Hattı", 7, 1.55f, 1.15f, 1.5f, "A"),
            new BolumTanimi("G", "Orman Geçidi", 5, 1f, 1f, 1f, null, "OrmanGecidi_Savas")
        };

        public static BolumTanimi Ilk => Tumu[0];

        /// <summary>Fide Tezgâhı'nda koşulan dalga sayısı: ilk durak + bölümün kendi dalgaları.</summary>
        public static int SektorDalgaSayisi(BolumTanimi b) => b.DalgaSayisi + SektorHaritasi.FideEkDalga;

        /// <summary>Kartta ve ana ekranda bölümün boyu: seferde dalga değil uyandırılacak jeneratör sayılır.</summary>
        public static string UzunlukMetni(BolumTanimi b) => b.SahneAdi == "OrmanGecidi_Savas" ? "2 jeneratör + Tokmak" : SektorDalgaSayisi(b) + " dalga";

        /// <summary>Açık sahnenin bölümü: seçili bölüm bu sahnedeyse o, değilse sahnenin ilk bölümü.</summary>
        public static BolumTanimi SahneBolumu(string sahneAdi, BolumTanimi secili)
        {
            if (secili != null && secili.SahneAdi == sahneAdi) return secili;
            return Array.Find(Tumu, b => b.SahneAdi == sahneAdi) ?? secili ?? Ilk;
        }

        /// <summary>Bilinmeyen kimlik -1.</summary>
        public static int Sira(string id) => Array.FindIndex(Tumu, b => b.Id == id);
    }
}

namespace Glowbite.Simulasyon
{
    /// <summary>Aktif skil türleri. Yeni skil: buraya tür, Skiller'e tanım, SkilBaslat'a etki eklenir.</summary>
    public enum SkilTuru
    {
        FenerParlamasi = 0,
        KokSarsintisi = 1,
        IsikKapani = 2,
        ParlakHucum = 3
    }

    public sealed class SkilTanimi
    {
        public readonly SkilTuru Tur;
        public readonly string Ad;
        /// <summary>Kullanım anından sonraki kullanıma kadar geçen süre (sn).</summary>
        public readonly float Bekleme;
        /// <summary>Etkinin sahada kaldığı süre; tek vuruşluk skilde 0.</summary>
        public readonly float Sure;
        /// <summary>Vuruş başına hasar (Işık Kapanı'nda her çarpma).</summary>
        public readonly int Hasar;
        public readonly float Sersem;

        public SkilTanimi(SkilTuru tur, string ad, float bekleme, float sure, int hasar, float sersem)
        {
            Tur = tur;
            Ad = ad;
            Bekleme = bekleme;
            Sure = sure;
            Hasar = hasar;
            Sersem = sersem;
        }
    }

    /// <summary>
    /// Silah/sınıf → aktif skil eşlemesi. Sayılar kurallar.json "lanternFlash", "rootQuake", "lightTrap" ve
    /// "brightDash" (test kilitler).
    /// </summary>
    public static class Skiller
    {
        public static readonly SkilTanimi FenerParlamasi =
            new SkilTanimi(SkilTuru.FenerParlamasi, "Fener Parlaması", 9f, 1.5f, 18, 1.5f);

        public static readonly SkilTanimi KokSarsintisi =
            new SkilTanimi(SkilTuru.KokSarsintisi, "Kök Sarsıntısı", 8f, 0f, 40, 0f);
        public const float SarsintiYaricapi = 4f;
        public const float SarsintiItme = 2.4f;

        public static readonly SkilTanimi IsikKapani =
            new SkilTanimi(SkilTuru.IsikKapani, "Işık Kapanı", 10f, 2f, 10, 0f);
        public const float KapanVurusAraligi = 0.5f;

        // Süre, tam mesafenin hıza bölümüdür; önünde engel varsa hücum daha erken biter.
        public static readonly SkilTanimi ParlakHucum =
            new SkilTanimi(SkilTuru.ParlakHucum, "Parlak Hücum", 7f, HucumMesafesi / HucumHizi, 24, 1f);
        public const float HucumMesafesi = 4f;
        public const float HucumHizi = 18f;
        public const float HucumYariGenislik = 0.9f;
        public const int HucumKalkani = 15;
        public const float HucumKalkanSuresi = 2f;

        public static readonly SkilTanimi[] Tumu = { FenerParlamasi, KokSarsintisi, IsikKapani, ParlakHucum };

        public static SkilTanimi SilahSkili(SilahTuru silah)
        {
            switch (silah)
            {
                case SilahTuru.KokCekici: return KokSarsintisi;
                case SilahTuru.TohumAsasi: return IsikKapani;
                case SilahTuru.IsikEldiveni: return ParlakHucum;
                default: return FenerParlamasi;
            }
        }
    }
}

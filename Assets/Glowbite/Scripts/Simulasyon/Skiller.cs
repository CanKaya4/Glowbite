namespace Glowbite.Simulasyon
{
    /// <summary>Aktif skil türleri. Yeni skil: buraya tür, Skiller'e tanım, SkilIlerlet'e etki eklenir.</summary>
    public enum SkilTuru
    {
        FenerParlamasi = 0
    }

    public sealed class SkilTanimi
    {
        public readonly SkilTuru Tur;
        public readonly string Ad;
        /// <summary>Kullanım anından sonraki kullanıma kadar geçen süre (sn).</summary>
        public readonly float Bekleme;
        public readonly float Sure;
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

    /// <summary>Silah/sınıf → aktif skil eşlemesi. Sayılar kurallar.json "lanternFlash" (test kilitler).</summary>
    public static class Skiller
    {
        public static readonly SkilTanimi FenerParlamasi =
            new SkilTanimi(SkilTuru.FenerParlamasi, "Fener Parlaması", 9f, 1.5f, 18, 1.5f);

        /// <summary>Şimdilik üç silah aynı skili kullanır; sınıf skilleri geldikçe burada ayrılır.</summary>
        public static SkilTanimi SilahSkili(SilahTuru silah)
        {
            switch (silah)
            {
                default: return FenerParlamasi;
            }
        }
    }
}

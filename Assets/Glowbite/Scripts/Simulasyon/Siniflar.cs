namespace Glowbite.Simulasyon
{
    /// <summary>Oynanış sınıfı: silah, kısa tarif ve Polen kilidi.</summary>
    public sealed class SinifTanimi
    {
        public readonly SilahTuru Silah;
        /// <summary>kurallar.json "classes" kimliği.</summary>
        public readonly string Id;
        public readonly string Ad;
        public readonly string Tarz;
        /// <summary>Kilit açıldığında istenecek Polen; 0 ise sınıf her zaman ücretsizdir.</summary>
        public readonly int PolenFiyati;
        /// <summary>İlk test: sınıf fiyatına bakılmadan açık gelir.</summary>
        public readonly bool TesteAcik;

        public SinifTanimi(SilahTuru silah, string id, string ad, string tarz, int polenFiyati, bool testeAcik)
        {
            Silah = silah;
            Id = id;
            Ad = ad;
            Tarz = tarz;
            PolenFiyati = polenFiyati;
            TesteAcik = testeAcik;
        }

        public int GecerliFiyat => TesteAcik ? 0 : PolenFiyati;
        public SkilTanimi Skil => Skiller.SilahSkili(Silah);
    }

    /// <summary>Atölye'de seçilebilen dört sınıf. Kilitleri açmak için kurallar.json ve buradaki TesteAcik birlikte değişir.</summary>
    public static class Siniflar
    {
        public static readonly SinifTanimi[] Tumu =
        {
            new SinifTanimi(SilahTuru.IgneTufegi, "lanternRifle", "Fener Tüfeği", "Nişancı", 0, true),
            new SinifTanimi(SilahTuru.KokCekici, "rootMace", "Kök Sopası", "Yakın dövüş", 0, true),
            new SinifTanimi(SilahTuru.TohumAsasi, "seedStaff", "Tohum Asası", "Botanik", 300, true),
            new SinifTanimi(SilahTuru.IsikEldiveni, "lightGlove", "Işık Eldiveni", "Dövüşçü", 420, true)
        };

        /// <summary>Silahın sınıfı; Atölye'den kalkan Tohum Yayı için null.</summary>
        public static SinifTanimi Bul(SilahTuru silah)
        {
            for (int i = 0; i < Tumu.Length; i++) if (Tumu[i].Silah == silah) return Tumu[i];
            return null;
        }

        public static string Ad(SilahTuru silah) => Bul(silah)?.Ad ?? "Tohum Yayı";
    }
}

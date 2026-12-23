namespace Glowbite.Simulasyon
{
    public sealed class SavasSabitleri
    {
        public int OyuncuCan = 100;
        public float OyuncuHiz = 4.6f;
        public float HasarKorumaSuresi = 0.65f;
        /// <summary>kurallar.json player.magnet</summary>
        public float XpMiknatisMenzili = 2.8f;

        public string IgneKimlik = "needle";
        public int IgneHasar = 12;
        public float IgneMenzil = 6.0f;
        public float IgnePeriyot = 0.4f;

        public int BitCan = 12;
        public int BitTemasHasar = 6;
        public float BitHiz = 2.35f;

        public float HedefSadakatSuresi = 0.25f;

        public float OluAlanDp = 6f;
        public float TamHizDp = 48f;
        public float KisaDokunmaSuresi = 0.18f;

        public float ArenaYariGenislik = 5.4f;
        public float ArenaYariDerinlik = 7.4f;

        public float OyuncuYaricap = 0.45f;
        public float BitYaricap = 0.34f;

        public float HitstopSuresi = 0.035f;

        /// <summary>kurallar.json campaign.maxRerollsPerRun. Derecelide kullanılmaz.</summary>
        public int KosuYenilemeHakki = 1;

        public static SavasSabitleri Varsayilan()
        {
            return new SavasSabitleri();
        }
    }
}


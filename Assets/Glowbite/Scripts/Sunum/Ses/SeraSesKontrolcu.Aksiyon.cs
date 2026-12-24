using UnityEngine;

namespace Glowbite.Sunum
{
    // Aksiyon paketi: güçlü vuruşlar, Pırpır'ın tok tınısı, kuşatma açılışı ve iki yeni böcek.
    public sealed partial class SeraSesKontrolcu
    {
        private SesGrubu _agirOk = new SesGrubu { ses = 0.74f, perde = 1f, perdeOynama = 0.03f, ara = 0.10f };
        private SesGrubu _zincir = new SesGrubu { ses = 0.40f, perde = 1f, perdeOynama = 0.05f, ara = 0.10f };
        private SesGrubu _kiran = new SesGrubu { ses = 0.78f, perde = 1f, perdeOynama = 0.03f, ara = 0.15f };
        private SesGrubu _golge = new SesGrubu { ses = 0.72f, perde = 1f, perdeOynama = 0.03f, ara = 0.15f };
        private SesGrubu _ruh = new SesGrubu { ses = 0.36f, perde = 1f, perdeOynama = 0.05f, ara = 0.12f };
        private SesGrubu _kusatma = new SesGrubu { ses = 0.95f, perde = 1f, perdeOynama = 0f, ara = 1f };
        private SesGrubu _toprak = new SesGrubu { ses = 0.42f, perde = 1f, perdeOynama = 0.06f, ara = 0.20f };
        private SesGrubu _diken = new SesGrubu { ses = 0.66f, perde = 1f, perdeOynama = 0.05f, ara = 0.12f };
        private SesGrubu _guve = new SesGrubu { ses = 0.40f, perde = 1f, perdeOynama = 0.06f, ara = 0.15f };

        private void AksiyonCal(ref SesGrubu g, string ad, float sure, float bas, float son, float sonum, float gurultu, float metal)
        {
            if (g.klipler == null) g.klipler = new[] { Kaydet(SesSentezleyici.TokSes(ad, sure, bas, son, sonum, gurultu, metal)) };
            Cal(ref g);
        }

        /// <summary>Delici Ağır Ok: kalın yay ve alçalan tok gövde.</summary>
        public void AgirOkCal() => AksiyonCal(ref _agirOk, "AgirOk", 0.36f, 240f, 62f, 10f, 0.34f, 0.16f);

        /// <summary>Zincir Büyü: kısa, parlak çatırtı.</summary>
        public void ZincirBuyusuCal() => AksiyonCal(ref _zincir, "ZincirBuyusu", 0.24f, 620f, 300f, 15f, 0.22f, 0.20f);

        /// <summary>Kıran Savurma: geniş hava ve yere vuran ağırlık.</summary>
        public void KiranCal()
        {
            Cal(ref eldivenSavurma, 0.70f);
            AksiyonCal(ref _kiran, "KiranSavurma", 0.42f, 150f, 44f, 8.5f, 0.42f, 0.08f);
        }

        /// <summary>Gölge Patlaması: keskin çatlama ve kısa bas.</summary>
        public void GolgeCal() => AksiyonCal(ref _golge, "GolgePatlamasi", 0.34f, 310f, 58f, 11f, 0.40f, 0.18f);

        /// <summary>Pırpır'ın ışık oku: yumuşak başlayan, tok ve kısa tını. Saniyede bir duyulur; tiz bırakılmaz.</summary>
        public void RuhOkuCal() => AksiyonCal(ref _ruh, "RuhOku", 0.20f, 430f, 262f, 17f, 0.05f, 0.05f);

        /// <summary>Jeneratör uyandı: derin, uzun açılış.</summary>
        public void KusatmaAcilisCal() => AksiyonCal(ref _kusatma, "KusatmaAcilis", 1.30f, 132f, 36f, 2.9f, 0.40f, 0.10f);

        public void ToprakTitremeCal() => AksiyonCal(ref _toprak, "ToprakTitreme", 0.62f, 58f, 84f, 4.2f, 0.60f, 0f);

        public void DikenliFirlamaCal() => AksiyonCal(ref _diken, "DikenliFirlama", 0.28f, 210f, 66f, 12f, 0.55f, 0.10f);

        public void GuveGerilCal() => AksiyonCal(ref _guve, "GuveGerilme", 0.40f, 300f, 460f, 6.5f, 0.30f, 0.06f);

        public void GuveDalisCal() => Cal(ref eldivenSavurma, 1.22f);
    }
}

namespace Glowbite.Sunum
{
    // Gerilim katmanı (Faz 3A): intikam işareti ve zaferi, Gece Avcısı'nın gelişi, gerilmesi ve çekilişi.
    public sealed partial class SeraSesKontrolcu
    {
        private SesGrubu _intikamBelir = new SesGrubu { ses = 0.62f, perde = 1f, perdeOynama = 0f, ara = 0.50f };
        private SesGrubu _intikamZafer = new SesGrubu { ses = 0.80f, perde = 1f, perdeOynama = 0f, ara = 0.50f };
        private SesGrubu _avciUyari = new SesGrubu { ses = 0.88f, perde = 1f, perdeOynama = 0f, ara = 0.50f };
        private SesGrubu _avciGeril = new SesGrubu { ses = 0.58f, perde = 1f, perdeOynama = 0.05f, ara = 0.20f };
        private SesGrubu _avciCekil = new SesGrubu { ses = 0.55f, perde = 1f, perdeOynama = 0f, ara = 0.50f };

        /// <summary>İşaretli böcek göründü: kısa, alçak davul.</summary>
        public void IntikamBelirCal()
        {
            if (_intikamBelir.klipler == null) _intikamBelir.klipler = new[] { Kaydet(SesSentezleyici.TokSes("IntikamBelir", 0.50f, 132f, 62f, 7f, 0.22f, 0.16f)) };
            Cal(ref _intikamBelir);
        }

        /// <summary>İntikam alındı: ağır darbe ve üstünde parlak çan.</summary>
        public void IntikamZaferCal()
        {
            if (_intikamZafer.klipler == null) _intikamZafer.klipler = new[] { Kaydet(SesSentezleyici.TokSes("IntikamZafer", 0.46f, 156f, 48f, 8f, 0.30f, 0.08f)) };
            Cal(ref _intikamZafer);
            AltinCanCal(1.19f);
        }

        /// <summary>Gece Avcısı yaklaşıyor: uzun, tok ve alçalan uğultu.</summary>
        public void AvciUyariCal()
        {
            if (_avciUyari.klipler == null) _avciUyari.klipler = new[] { Kaydet(SesSentezleyici.TokSes("AvciUyari", 1.30f, 88f, 34f, 2.6f, 0.34f, 0.05f)) };
            Cal(ref _avciUyari);
        }

        /// <summary>Dalışa geriliyor: yükselen boğuk çığlık.</summary>
        public void AvciGerilCal()
        {
            if (_avciGeril.klipler == null) _avciGeril.klipler = new[] { Kaydet(SesSentezleyici.TokSes("AvciGeril", 0.55f, 190f, 330f, 4.2f, 0.55f, 0.18f)) };
            Cal(ref _avciGeril);
        }

        /// <summary>Dalış: kanadın kalın savurması.</summary>
        public void AvciDalisCal() => Cal(ref eldivenSavurma, 0.62f);

        /// <summary>İzini kaybetti: uzaklaşan kanat ve sönen alçak ses.</summary>
        public void AvciCekilCal()
        {
            Cal(ref eldivenSavurma, 0.72f);
            if (_avciCekil.klipler == null) _avciCekil.klipler = new[] { Kaydet(SesSentezleyici.TokSes("AvciCekil", 0.80f, 58f, 104f, 4.4f, 0.40f, 0f)) };
            Cal(ref _avciCekil);
        }
    }
}

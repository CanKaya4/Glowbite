using UnityEngine;

namespace Glowbite.Sunum
{
    // Çevre silahları ve keşif ödülleri (Faz 2B): yaylanma, asit cızırtısı, köprü, sandık ve gizli köşe.
    public sealed partial class SeraSesKontrolcu
    {
        private const float AsitYanmaArasi = 0.24f;

        private SesGrubu _mantarYay = new SesGrubu { ses = 0.74f, perde = 1f, perdeOynama = 0.03f, ara = 0.10f };
        private SesGrubu _inis = new SesGrubu { ses = 0.52f, perde = 1f, perdeOynama = 0.04f, ara = 0.10f };
        private SesGrubu _lanet = new SesGrubu { ses = 0.60f, perde = 1f, perdeOynama = 0f, ara = 0.30f };
        private SesGrubu _tasKapi = new SesGrubu { ses = 0.62f, perde = 1f, perdeOynama = 0f, ara = 0.30f };
        private float _sonAsitYanma = -1f;

        /// <summary>Yaylı mantar: tok gövde ve ardından geri yaylanan titreşim.</summary>
        public void MantarCal()
        {
            if (_mantarYay.klipler == null) _mantarYay.klipler = new[] { Kaydet(SesSentezleyici.MantarYay(0)), Kaydet(SesSentezleyici.MantarYay(1)) };
            Cal(ref _mantarYay);
        }

        public void MantarInisCal()
        {
            if (_inis.klipler == null) _inis.klipler = new[] { Kaydet(SesSentezleyici.TokSes("MantarInis", 0.20f, 128f, 58f, 20f, 0.42f, 0f)) };
            Cal(ref _inis);
        }

        /// <summary>Asitte yanma: sürü birlikte yanarken üst üste binmez.</summary>
        public void AsitYanmaCal(bool oyuncu)
        {
            if (!oyuncu && Time.unscaledTime - _sonAsitYanma < AsitYanmaArasi) return;
            _sonAsitYanma = Time.unscaledTime;
            AsitCarpmaCal();
        }

        public void KopruCatirtiCal() => Cal(ref kasaCatirti, 1.22f);

        public void KopruCokmeCal()
        {
            Cal(ref kasaCatirti, 0.74f);
            PatlamaCal();
        }

        /// <summary>Lanetli sandık: ödülün çanı ve altında kalın, alçalan lanet.</summary>
        public void SandikCal()
        {
            AltinCanCal(0.89f);
            if (_lanet.klipler == null) _lanet.klipler = new[] { Kaydet(SesSentezleyici.TokSes("SandikLanet", 0.75f, 116f, 41f, 4.6f, 0.24f, 0.10f)) };
            Cal(ref _lanet);
        }

        /// <summary>Gizli köşe: inen taş kapı ve ince çan.</summary>
        public void KoseCal()
        {
            if (_tasKapi.klipler == null) _tasKapi.klipler = new[] { Kaydet(SesSentezleyici.TokSes("TasKapi", 0.55f, 82f, 47f, 6.5f, 0.85f, 0f)) };
            Cal(ref _tasKapi);
            AltinCanCal(1.12f);
        }
    }
}

using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Ses cilası: XP yükselen nota kombosu, düşman ve 4 silah ayrımı, kart/kuşatma sesleri
    /// ve dinamik 2 katmanlı müzik geçişleri.
    /// </summary>
    public sealed partial class SeraSesKontrolcu
    {
        private const float XpKomboPenceresi = 1.2f;
        private static readonly int[] XpYarimTonlar = { 0, 2, 4, 5, 7, 9, 11, 12 };

        private readonly DinamikMuzikKatmani _muzik = new DinamikMuzikKatmani();
        private readonly List<AudioClip> _uretilenKlipler = new List<AudioClip>(24);

        private SesGrubu _kosucuUyari = new SesGrubu { ses = 0.58f, perde = 1f, perdeOynama = 0f, ara = 0.14f };
        private SesGrubu _asitAtis = new SesGrubu { ses = 0.54f, perde = 1f, perdeOynama = 0f, ara = 0.10f };
        private SesGrubu _asitCarpma = new SesGrubu { ses = 0.52f, perde = 1f, perdeOynama = 0f, ara = 0.08f };
        private SesGrubu _xpKristal = new SesGrubu { ses = 0.56f, perde = 1f, perdeOynama = 0f, ara = AntiSpamArasi };
        private SesGrubu _tufekAtisFallback = new SesGrubu { ses = 0.44f, perde = 1f, perdeOynama = 0f, ara = 0.06f };
        private SesGrubu _tufekIsabet = new SesGrubu { ses = 0.44f, perde = 1f, perdeOynama = 0f, ara = 0.06f };
        private SesGrubu _tohumAtisFallback = new SesGrubu { ses = 0.48f, perde = 1f, perdeOynama = 0f, ara = 0.06f };
        private SesGrubu _tohumIsabetFallback = new SesGrubu { ses = 0.46f, perde = 1f, perdeOynama = 0f, ara = 0.06f };
        private SesGrubu _eldivenHafif = new SesGrubu { ses = 0.52f, perde = 1f, perdeOynama = 0f, ara = 0.06f };
        private SesGrubu _eldivenAgir = new SesGrubu { ses = 0.72f, perde = 1f, perdeOynama = 0f, ara = 0.08f };
        private SesGrubu _sopaSavurmaFallback = new SesGrubu { ses = 0.42f, perde = 1f, perdeOynama = 0f, ara = 0.10f };
        private SesGrubu _sopaDarbeFallback = new SesGrubu { ses = 0.68f, perde = 1f, perdeOynama = 0f, ara = 0.08f };
        private SesGrubu _kartAcilis = new SesGrubu { ses = 0.54f, perde = 1f, perdeOynama = 0f, ara = AntiSpamArasi };
        private SesGrubu _kusatmaAkor = new SesGrubu { ses = 0.62f, perde = 1f, perdeOynama = 0f, ara = 0.40f };
        private SesGrubu _uiTikFallback = new SesGrubu { ses = 0.45f, perde = 1f, perdeOynama = 0f, ara = AntiSpamArasi };

        private int _xpKomboAdim;
        private float _sonXpZamani = -10f;

        /// <summary>Yeni koşuda XP kombosunu ve müzik yoğunluğunu sıfırlar.</summary>
        public void KosuSifirla()
        {
            _xpKomboAdim = 0;
            _sonXpZamani = -10f;
            _muzik.YogunlukAyarla(0f);
            _muzik.KisikAyarla(false);
        }

        /// <summary>XP kristali toplandı: 1,2 sn içinde ardışık toplamalarda perde +1 oktava kadar kademeli yükselir.</summary>
        public void XpToplaCal()
        {
            if (_xpKristal.klipler == null)
            {
                _xpKristal.klipler = new[] { Kaydet(SesSentezleyici.XpKristal()) };
            }
            float simdi = Time.unscaledTime;
            if (simdi - _xpKristal.SonCalis < AntiSpamArasi && _xpKristal.SonCalis > 0f) return;

            if (simdi - _sonXpZamani > XpKomboPenceresi) _xpKomboAdim = 0;
            float perde = Mathf.Pow(2f, XpYarimTonlar[_xpKomboAdim] / 12f);
            _sonXpZamani = simdi;
            _xpKomboAdim = (_xpKomboAdim + 1) % XpYarimTonlar.Length;
            Cal(ref _xpKristal, perde);
        }

        /// <summary>Koşucu: tam 0,35 sn yukarı tırmanan uyarı tıslaması.</summary>
        public void KosucuUyariCal()
        {
            if (_kosucuUyari.klipler == null)
            {
                _kosucuUyari.klipler = new[]
                {
                    Kaydet(SesSentezleyici.KosucuTislama(0)),
                    Kaydet(SesSentezleyici.KosucuTislama(1))
                };
            }
            Cal(ref _kosucuUyari);
        }

        /// <summary>Tüküren: ıslak köpüklü asit atışı.</summary>
        public void AsitAtisCal()
        {
            if (_asitAtis.klipler == null)
            {
                _asitAtis.klipler = new[]
                {
                    Kaydet(SesSentezleyici.AsitAtis(0)),
                    Kaydet(SesSentezleyici.AsitAtis(1))
                };
            }
            Cal(ref _asitAtis);
        }

        /// <summary>Tüküren: asit damlası yere düştü.</summary>
        public void AsitCarpmaCal()
        {
            if (_asitCarpma.klipler == null)
            {
                _asitCarpma.klipler = new[]
                {
                    Kaydet(SesSentezleyici.AsitCarpma(0)),
                    Kaydet(SesSentezleyici.AsitCarpma(1))
                };
            }
            Cal(ref _asitCarpma);
        }

        /// <summary>4 silahın darbe anında birbirinden net ayrılan isabet sesi.</summary>
        public void SilahIsabetCal(SilahTuru silah, bool kritik)
        {
            switch (silah)
            {
                case SilahTuru.IgneTufegi:
                    TufekIsabetCal();
                    break;
                case SilahTuru.TohumAsasi:
                    TohumIsabetCal();
                    break;
                case SilahTuru.IsikEldiveni:
                    YumrukCal(kritik);
                    break;
                case SilahTuru.KokCekici:
                    CekicIsabetCal();
                    break;
                default:
                    if (kritik) CekicIsabetCal();
                    else IsabetCal();
                    break;
            }
        }

        public void TufekIsabetCal()
        {
            if (_tufekIsabet.klipler == null)
            {
                _tufekIsabet.klipler = new[]
                {
                    Kaydet(SesSentezleyici.TufekIsabet(0)),
                    Kaydet(SesSentezleyici.TufekIsabet(1))
                };
            }
            Cal(ref _tufekIsabet);
        }

        /// <summary>Seviye kartı açılışı: 3 kart 0,06 sn arayla hafif yükselen tok sesle açılır.</summary>
        public void KartAcilisCal(int kartIndeks)
        {
            if (_kartAcilis.klipler == null)
            {
                _kartAcilis.klipler = new[] { Kaydet(SesSentezleyici.KartAcilis()) };
            }
            float perde = (0.96f + kartIndeks * 0.045f) * Random.Range(0.97f, 1.03f);
            Cal(ref _kartAcilis, perde);
        }

        /// <summary>Kuşatma tamamlanınca kısa rahatlatıcı akor.</summary>
        public void KusatmaTamamAkorCal()
        {
            if (_kusatmaAkor.klipler == null)
            {
                _kusatmaAkor.klipler = new[] { Kaydet(SesSentezleyici.KusatmaAkor()) };
            }
            Cal(ref _kusatmaAkor, 1f);
        }

        /// <summary>Dinamik müzik yoğunluğunu ayarlar (0 = sakin keşif, 1 = kuşatma/boss/yoğun dalga).</summary>
        public void MuzikYogunluguAyarla(float yogunluk) => _muzik.YogunlukAyarla(yogunluk);

        /// <summary>Duraklatma veya kart seçiminde müziği yumuşakça kısar.</summary>
        public void MuzikKisikAyarla(bool kisik) => _muzik.KisikAyarla(kisik);

        private void TufekAtisFallbackCal()
        {
            if (_tufekAtisFallback.klipler == null)
            {
                _tufekAtisFallback.klipler = new[]
                {
                    Kaydet(SesSentezleyici.TufekAtis(0)),
                    Kaydet(SesSentezleyici.TufekAtis(1))
                };
            }
            Cal(ref _tufekAtisFallback);
        }

        private void TohumAtisFallbackCal()
        {
            if (_tohumAtisFallback.klipler == null)
            {
                _tohumAtisFallback.klipler = new[]
                {
                    Kaydet(SesSentezleyici.TohumAtis(0)),
                    Kaydet(SesSentezleyici.TohumAtis(1))
                };
            }
            Cal(ref _tohumAtisFallback);
        }

        private void TohumIsabetFallbackCal()
        {
            if (_tohumIsabetFallback.klipler == null)
            {
                _tohumIsabetFallback.klipler = new[]
                {
                    Kaydet(SesSentezleyici.TohumIsabet(0)),
                    Kaydet(SesSentezleyici.TohumIsabet(1))
                };
            }
            Cal(ref _tohumIsabetFallback);
        }

        private void EldivenCal(bool agir)
        {
            if (agir)
            {
                if (_eldivenAgir.klipler == null)
                {
                    _eldivenAgir.klipler = new[]
                    {
                        Kaydet(SesSentezleyici.EldivenYumruk(0, true)),
                        Kaydet(SesSentezleyici.EldivenYumruk(1, true))
                    };
                }
                Cal(ref _eldivenAgir);
            }
            else
            {
                if (_eldivenHafif.klipler == null)
                {
                    _eldivenHafif.klipler = new[]
                    {
                        Kaydet(SesSentezleyici.EldivenYumruk(0, false)),
                        Kaydet(SesSentezleyici.EldivenYumruk(1, false))
                    };
                }
                Cal(ref _eldivenHafif);
            }
        }

        private void SopaSavurmaFallbackCal()
        {
            if (_sopaSavurmaFallback.klipler == null)
            {
                _sopaSavurmaFallback.klipler = new[]
                {
                    Kaydet(SesSentezleyici.SopaSavurma(0)),
                    Kaydet(SesSentezleyici.SopaSavurma(1))
                };
            }
            Cal(ref _sopaSavurmaFallback);
        }

        private void SopaDarbeFallbackCal()
        {
            if (_sopaDarbeFallback.klipler == null)
            {
                _sopaDarbeFallback.klipler = new[]
                {
                    Kaydet(SesSentezleyici.SopaDarbe(0)),
                    Kaydet(SesSentezleyici.SopaDarbe(1))
                };
            }
            Cal(ref _sopaDarbeFallback);
        }

        private void UiTikFallbackCal()
        {
            if (_uiTikFallback.klipler == null)
            {
                _uiTikFallback.klipler = new[] { Kaydet(SesSentezleyici.UiTikFallback()) };
            }
            Cal(ref _uiTikFallback);
        }

        private AudioClip Kaydet(AudioClip klip)
        {
            if (klip != null) _uretilenKlipler.Add(klip);
            return klip;
        }

        private void UretilenKlipleriTemizle()
        {
            for (int i = 0; i < _uretilenKlipler.Count; i++)
            {
                if (_uretilenKlipler[i] != null) Destroy(_uretilenKlipler[i]);
            }
            _uretilenKlipler.Clear();
        }
    }
}

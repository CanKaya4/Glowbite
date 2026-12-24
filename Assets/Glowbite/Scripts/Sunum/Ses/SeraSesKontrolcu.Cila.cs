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

        [Header("Gerçek CC0 SFX (Assets/Glowbite/Ses/Sfx)")]
        [SerializeField] private SesGrubu bocekOlum;
        [SerializeField] private SesGrubu zirhVurus;
        [SerializeField] private SesGrubu tufekIsabetGercek;
        [SerializeField] private SesGrubu eldivenAgirGercek;
        [Tooltip("Atışın üstündeki ince cam tınısı (tüfek ve asa). Boş: katman yok.")]
        [SerializeField] private SesGrubu kristalTini;
        [Tooltip("Yumruğun altındaki kısa kumaş hışırtısı. Boş: katman yok.")]
        [SerializeField] private SesGrubu eldivenSavurma;
        [SerializeField] private SesGrubu xpKristalGercek;
        [SerializeField] private SesGrubu kartAcilisGercek;
        [SerializeField] private SesGrubu kartSecimGercek;
        [SerializeField] private SesGrubu jeneratorSarj;
        [SerializeField] private AudioClip jeneratorDongu;
        [SerializeField] private SesGrubu kusatmaAkorGercek;
        [SerializeField] private SesGrubu darbeGercek;
        [SerializeField] private SesGrubu kosucuUyariGercek;
        [SerializeField] private SesGrubu asitAtisGercek;
        [SerializeField] private SesGrubu asitCarpmaGercek;

        private readonly DinamikMuzikKatmani _muzik = new DinamikMuzikKatmani();
        private readonly List<AudioClip> _uretilenKlipler = new List<AudioClip>(24);
        private AudioSource _jeneratorKaynak;
        private bool _jeneratorKisik;
        private float _jeneratorSesOrani;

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
        private SesGrubu _altinCan = new SesGrubu { ses = 0.50f, perde = 1f, perdeOynama = 0f, ara = 0.12f };
        private SesGrubu _evrimSesi = new SesGrubu { ses = 0.78f, perde = 1f, perdeOynama = 0f, ara = 0.30f };
        private SesGrubu _birlesimSesi = new SesGrubu { ses = 0.80f, perde = 1f, perdeOynama = 0f, ara = 0.30f };
        private SesGrubu _buharSesi = new SesGrubu { ses = 0.72f, perde = 1f, perdeOynama = 0.04f, ara = 0.18f };
        private SesGrubu _buzKirigiSesi = new SesGrubu { ses = 0.72f, perde = 1f, perdeOynama = 0.04f, ara = 0.18f };
        private SesGrubu _harlamaSesi = new SesGrubu { ses = 0.64f, perde = 1f, perdeOynama = 0.05f, ara = 0.16f };
        private SesGrubu _bossOlumSesi = new SesGrubu { ses = 0.86f, perde = 1f, perdeOynama = 0f, ara = 0.30f };
        private SesGrubu _uiTikFallback = new SesGrubu { ses = 0.45f, perde = 1f, perdeOynama = 0f, ara = AntiSpamArasi };

        private int _xpKomboAdim;
        private float _sonXpZamani = -10f;

        /// <summary>Yeni koşuda XP kombosunu ve müzik yoğunluğunu sıfırlar.</summary>
        public void KosuSifirla()
        {
            _xpKomboAdim = 0;
            _sonXpZamani = -10f;
            _jeneratorKisik = false;
            _jeneratorSesOrani = 0f;
            if (_jeneratorKaynak != null) _jeneratorKaynak.Stop();
            _muzik.YogunlukAyarla(0f);
            _muzik.KisikAyarla(false);
        }

        /// <summary>XP kristali toplandı: 1,2 sn içinde ardışık toplamalarda perde +1 oktava kadar kademeli yükselir.</summary>
        public void XpToplaCal()
        {
            bool gercekVar = xpKristalGercek.klipler != null && xpKristalGercek.klipler.Length > 0;
            if (!gercekVar && _xpKristal.klipler == null)
            {
                _xpKristal.klipler = new[] { Kaydet(SesSentezleyici.XpKristal()) };
            }
            float simdi = Time.unscaledTime;
            float sonCalis = gercekVar ? xpKristalGercek.SonCalis : _xpKristal.SonCalis;
            if (simdi - sonCalis < AntiSpamArasi && sonCalis > 0f) return;

            if (simdi - _sonXpZamani > XpKomboPenceresi) _xpKomboAdim = 0;
            float perde = Mathf.Pow(2f, XpYarimTonlar[_xpKomboAdim] / 12f) * Random.Range(0.985f, 1.015f);
            _sonXpZamani = simdi;
            _xpKomboAdim = (_xpKomboAdim + 1) % XpYarimTonlar.Length;
            if (gercekVar && Cal(ref xpKristalGercek, perde)) return;
            Cal(ref _xpKristal, perde);
        }

        /// <summary>Koşucu: tam 0,35 sn yukarı tırmanan uyarı tıslaması.</summary>
        public void KosucuUyariCal()
        {
            if (Cal(ref kosucuUyariGercek)) return;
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
            if (Cal(ref asitAtisGercek)) return;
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
            if (Cal(ref asitCarpmaGercek)) return;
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
            if (Cal(ref tufekIsabetGercek)) return;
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

        private const float ZincirPerdeAdimi = 0.6f;
        private const int ZincirPerdeTavani = 8;

        /// <summary>Böcek ölümü: kısa çıtır kabuk dağılma sesi. Zincir büyüdükçe perde en çok beş yarım ses tırmanır.</summary>
        public void BocekOlumCal(int zincir = 0)
        {
            float artis = zincir < 3 ? 0f : Mathf.Pow(2f, Mathf.Min(zincir - 2, ZincirPerdeTavani) * ZincirPerdeAdimi / 12f) * Random.Range(0.98f, 1.02f);
            if (!Cal(ref bocekOlum, artis * bocekOlum.perde)) Cal(ref kabukCatirti, artis * kabukCatirti.perde);
        }

        private void AltinCanCal(float perde)
        {
            if (_altinCan.klipler == null) _altinCan.klipler = new[] { Kaydet(SesSentezleyici.AltinCan()) };
            Cal(ref _altinCan, perde);
        }

        /// <summary>Altın Ateşböceği yakalandı: kısa, sıcak çan.</summary>
        public void AltinYakalaCal() => AltinCanCal(1f);

        /// <summary>Altın Ateşböceği belirdi: aynı çanın alçak, uzaktan gelen hali.</summary>
        public void AltinBelirCal() => AltinCanCal(0.75f);

        /// <summary>Çalıdan çıkan ilk vuruş: kalın, tok darbe.</summary>
        public void PusuCal()
        {
            if (!Cal(ref eldivenAgirGercek, 0.82f)) CekicIsabetCal();
        }

        /// <summary>Çalıya giriş, çıkış ve dolma: kısa yaprak hışırtısı.</summary>
        public void HisirtiCal(float perde) => Cal(ref eldivenSavurma, perde);

        /// <summary>Beşli zincir ödülü: çanın ince hali.</summary>
        public void ZincirOduluCal() => AltinCanCal(1.34f);

        /// <summary>Seviye kartı açılışı: 3 kart 0,06 sn arayla hafif yükselen tok sesle açılır.</summary>
        public void KartAcilisCal(int kartIndeks)
        {
            float perde = (0.96f + kartIndeks * 0.045f) * Random.Range(0.97f, 1.03f);
            if (Cal(ref kartAcilisGercek, perde)) return;
            if (_kartAcilis.klipler == null)
            {
                _kartAcilis.klipler = new[] { Kaydet(SesSentezleyici.KartAcilis()) };
            }
            Cal(ref _kartAcilis, perde);
        }

        /// <summary>Seviye kartı seçildiğinde tok onay sesi.</summary>
        public void KartSecimCal()
        {
            if (!Cal(ref kartSecimGercek)) UiTikCal();
        }

        /// <summary>Evrim açıldığında tok, yükselen pirinç-kristal tören sesi.</summary>
        public void EvrimAcildiCal()
        {
            if (_evrimSesi.klipler == null) _evrimSesi.klipler = new[] { Kaydet(SesSentezleyici.EvrimToreni()) };
            Cal(ref _evrimSesi, 1f);
            Cal(ref kusatmaAkorGercek, 1.08f);
        }

        public void BirlesimAcildiCal()
        {
            if (_birlesimSesi.klipler == null) _birlesimSesi.klipler = new[] { Kaydet(SesSentezleyici.BirlesimAkoru()) };
            Cal(ref _birlesimSesi, 1f);
        }

        public void BuharPatlamasiCal()
        {
            if (_buharSesi.klipler == null) _buharSesi.klipler = new[] { Kaydet(SesSentezleyici.BuharPatlamasi()) };
            Cal(ref _buharSesi, 1f);
        }

        public void BuzKirigiCal()
        {
            if (_buzKirigiSesi.klipler == null) _buzKirigiSesi.klipler = new[] { Kaydet(SesSentezleyici.BuzKirigi()) };
            Cal(ref _buzKirigiSesi, 1f);
        }

        public void HarlamaCal()
        {
            if (_harlamaSesi.klipler == null) _harlamaSesi.klipler = new[] { Kaydet(SesSentezleyici.HarlamaPatlama()) };
            Cal(ref _harlamaSesi, 1f);
        }

        /// <summary>Boss (Tokmak) öldüğünde derin sıcak patlama ve çan yankısı.</summary>
        public void BossOlumCal()
        {
            if (_bossOlumSesi.klipler == null) _bossOlumSesi.klipler = new[] { Kaydet(SesSentezleyici.BossOlum()) };
            Cal(ref _bossOlumSesi, 1f);
            Cal(ref patlama, 0.85f);
        }

        /// <summary>Jeneratör şarjı başladığında enerji uyanış sesi.</summary>
        public void JeneratorSarjBasladiCal()
        {
            Cal(ref jeneratorSarj);
        }

        /// <summary>Jeneratör şarjı boyunca (%0 -> %100) yükselen enerji akışı uğultusu.</summary>
        public void JeneratorSarjGuncelle(bool aktif, float oran)
        {
            if (jeneratorDongu == null) return;
            if (!aktif)
            {
                _jeneratorSesOrani = 0f;
                if (_jeneratorKaynak != null && _jeneratorKaynak.isPlaying) _jeneratorKaynak.Stop();
                return;
            }
            if (_jeneratorKaynak == null)
            {
                var go = new GameObject("JeneratorEnerji");
                go.transform.SetParent(transform, false);
                _jeneratorKaynak = go.AddComponent<AudioSource>();
                _jeneratorKaynak.clip = jeneratorDongu;
                _jeneratorKaynak.loop = true;
                _jeneratorKaynak.playOnAwake = false;
                _jeneratorKaynak.spatialBlend = 0f;
            }
            float t = Mathf.Clamp01(oran);
            _jeneratorSesOrani = Mathf.Lerp(0.08f, 0.24f, t) * (t > 0.8f ? 1.25f : 1f);
            _jeneratorKaynak.volume = _jeneratorSesOrani * Ayarlar.Efekt * (_jeneratorKisik ? 0.25f : 1f);
            _jeneratorKaynak.pitch = Mathf.Lerp(0.85f, 1.32f, t);
            if (!_jeneratorKaynak.isPlaying) _jeneratorKaynak.Play();
        }

        /// <summary>Kuşatma tamamlanınca kısa rahatlatıcı akor ve jeneratör tamamlanma tınısı.</summary>
        public void KusatmaTamamAkorCal()
        {
            if (Cal(ref kusatmaAkorGercek, 1f))
            {
                Cal(ref jeneratorSarj, 1.15f);
                return;
            }
            if (_kusatmaAkor.klipler == null)
            {
                _kusatmaAkor.klipler = new[] { Kaydet(SesSentezleyici.KusatmaAkor()) };
            }
            Cal(ref _kusatmaAkor, 1f);
        }

        /// <summary>Dinamik müzik yoğunluğunu ayarlar (0 = sakin keşif, 1 = kuşatma/boss/yoğun dalga).</summary>
        public void MuzikYogunluguAyarla(float yogunluk) => _muzik.YogunlukAyarla(yogunluk);

        /// <summary>Duraklatma veya kart seçiminde müziği ve jeneratör uğultusunu yumuşakça kısar.</summary>
        public void MuzikKisikAyarla(bool kisik)
        {
            _jeneratorKisik = kisik;
            _muzik.KisikAyarla(kisik);
            if (_jeneratorKaynak != null) _jeneratorKaynak.volume = _jeneratorSesOrani * Ayarlar.Efekt * (_jeneratorKisik ? 0.25f : 1f);
        }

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

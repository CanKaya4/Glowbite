using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed partial class SeraSesKontrolcu : MonoBehaviour
    {
        [SerializeField] private AudioSource ortamKaynak;
        [SerializeField] private AudioSource efektKaynak;
        [SerializeField] private AudioClip yagmurOrtam;
        [SerializeField] private AudioClip igneAtis;
        [SerializeField] private AudioClip isabetKirilma;
        [SerializeField] private AudioClip pirincTik;

        /// <summary>Aynı anın rastgele seçilen klipleri. Ara: iki çalış arasındaki en kısa süre; kalabalık vuruş tek tok duyulur.</summary>
        [System.Serializable]
        private struct SesGrubu
        {
            public AudioClip[] klipler;
            [Range(0f, 1f)] public float ses;
            [Range(0.4f, 2f)] public float perde;
            [Range(0f, 0.2f)] public float perdeOynama;
            [Min(0f)] public float ara;
            [Min(0f)] public float gecikme;
            [Tooltip("Alçak geçiren süzgeç (Hz). 0: kapalı. Tiz çınlamayı keser, gövde kalır.")]
            [Min(0f)] public float kesim;
            [System.NonSerialized] public float SonCalis;
            [System.NonSerialized] public int SonKlip;
        }

        [Header("Savaş sesleri (menü 17)")]
        [SerializeField] private SesGrubu savurma;
        [SerializeField] private SesGrubu cekicIsabet;
        [SerializeField] private SesGrubu kabukCatirti;
        [SerializeField] private SesGrubu hafifIsabet;
        [SerializeField] private SesGrubu yayAtis;
        [SerializeField] private SesGrubu igneAtisYeni;
        [SerializeField] private SesGrubu patlama;
        [SerializeField] private SesGrubu kasaCatirti;
        [SerializeField] private SesGrubu seviye;

        [Header("Sınıf sesleri (menü 20)")]
        [SerializeField] private SesGrubu tohumAtis;
        [SerializeField] private SesGrubu tohumIsabet;
        [SerializeField] private SesGrubu yumruk;
        [SerializeField] private SesGrubu sarsinti;
        [SerializeField] private SesGrubu kapan;
        [SerializeField] private SesGrubu hucum;

        [Header("Dinamik Müzik (Assets/Glowbite/Ses/Muzik)")]
        [SerializeField] private AudioClip kesifMuzik;
        [SerializeField] private AudioClip aksiyonMuzik;
        [SerializeField, Range(0.2f, 5f)] private float muzikGecisSuresi = 1.6f;
        [SerializeField, Range(0f, 1f)] private float muzikTabanSesi = 0.42f;

        // Dosyasız iki tok ses: bir kez hesaplanır. Yalnız ince ark dilini kullanan harita ister.
        private SesGrubu _darbe = new SesGrubu { ses = 0.95f, perde = 1f, perdeOynama = 0.08f, ara = 0.12f };
        private SesGrubu _zirh = new SesGrubu { ses = 0.64f, perde = 1f, perdeOynama = 0.08f, ara = 0.07f };

        // Her ses kendi kaynağında çalar: perde değişimi süren diğer sesleri bükmez.
        private const int KanalSayisi = 12;
        private const float AntiSpamArasi = 0.04f;
        private const float MinPerdeCarpan = 0.92f;
        private const float MaxPerdeCarpan = 1.08f;
        private const float MinSesCarpan = 0.93f;
        private const float MaxSesCarpan = 1.05f;
        private const float HafifIsabetArasi = 0.06f;
        // Aynı anda başlayan seslerin toplam düzeyi. Aşan ses kısılır: kalabalık vuruş yığılıp patlamaz.
        private const float SesButcesi = 1.25f;
        private const float ButcePenceresi = 0.14f;
        private const float PatlamaOnceligi = 0.12f;
        private readonly AudioSource[] _kanal = new AudioSource[KanalSayisi];
        private readonly AudioLowPassFilter[] _suzgec = new AudioLowPassFilter[KanalSayisi];
        private readonly float[] _kanalSes = new float[KanalSayisi];
        private readonly float[] _kanalBas = new float[KanalSayisi];
        private float _patlamaBitis;
        private int _siradaki;
        private float _sonHafifIsabet = -1f;
        private float _sonUiTik = -1f;
        private float _sonEskiAtis = -1f;

        private const float OrtamTabanSesi = 0.28f;

        private void OnEnable()
        {
            Ayarlar.Degisti += SesDuzeyiUygula;
            SesDuzeyiUygula();
        }

        private void OnDisable()
        {
            Ayarlar.Degisti -= SesDuzeyiUygula;
        }

        private void SesDuzeyiUygula()
        {
            if (ortamKaynak != null) ortamKaynak.volume = OrtamTabanSesi * Ayarlar.Muzik;
            if (efektKaynak != null) efektKaynak.volume = Ayarlar.Efekt;
            for (int i = 0; i < _kanal.Length; i++) if (_kanal[i] != null) _kanal[i].volume = _kanalSes[i] * Ayarlar.Efekt;
            if (_jeneratorKaynak != null) _jeneratorKaynak.volume = _jeneratorSesOrani * Ayarlar.Efekt * (_jeneratorKisik ? 0.25f : 1f);
            _muzik.SesDuzeyiUygula();
        }

        private void Start()
        {
            if (ortamKaynak != null && yagmurOrtam != null)
            {
                ortamKaynak.clip = yagmurOrtam;
                ortamKaynak.loop = true;
                ortamKaynak.volume = OrtamTabanSesi * Ayarlar.Muzik;
                ortamKaynak.Play();
            }
            _muzik.Baslat(transform, kesifMuzik, aksiyonMuzik, muzikTabanSesi, muzikGecisSuresi);
        }

        private void Update()
        {
            _muzik.Guncelle(Time.unscaledDeltaTime);
        }

        public void SavurmaCal()
        {
            if (!Cal(ref savurma)) SopaSavurmaFallbackCal();
        }

        /// <summary>Mira darbe aldı: alçalan tok gövde ve kısa kumaş çatırtısı.</summary>
        public void DarbeCal()
        {
            if (Cal(ref darbeGercek)) return;
            if (_darbe.klipler == null) _darbe.klipler = new[] { Kaydet(SesSentezleyici.TokSes("MiraDarbesi", 0.26f, 150f, 46f, 15f, 0.45f, 0f)) };
            Cal(ref _darbe);
        }

        /// <summary>Kabuk'a isabet: diğer böceklerden ağır, metal tınılı tok zırh vuruşu.</summary>
        public void ZirhCal()
        {
            if (Cal(ref zirhVurus)) return;
            if (_zirh.klipler == null)
            {
                _zirh.klipler = new[]
                {
                    Kaydet(SesSentezleyici.TokSes("KabukVurusu1", 0.24f, 118f, 72f, 19f, 0.28f, 0.34f)),
                    Kaydet(SesSentezleyici.TokSes("KabukVurusu2", 0.24f, 104f, 66f, 18f, 0.30f, 0.30f)),
                    Kaydet(SesSentezleyici.TokSes("KabukVurusu3", 0.25f, 96f, 60f, 17f, 0.32f, 0.36f))
                };
            }
            Cal(ref _zirh);
        }

        private void OnDestroy()
        {
            if (_jeneratorKaynak != null) _jeneratorKaynak.Stop();
            _muzik.Durdur();
            UretilenKlipleriTemizle();
        }

        public void TohumCal()
        {
            if (!Cal(ref tohumAtis)) TohumAtisFallbackCal();
            Cal(ref kristalTini);
        }

        public void TohumIsabetCal()
        {
            if (!Cal(ref tohumIsabet)) TohumIsabetFallbackCal();
        }

        public void YumrukCal(bool agir)
        {
            Cal(ref eldivenSavurma);
            if (agir)
            {
                if (Cal(ref eldivenAgirGercek)) return;
                EldivenCal(true);
                return;
            }
            if (!Cal(ref yumruk)) EldivenCal(false);
        }

        public void SarsintiCal()
        {
            PatlamaCal();
            Cal(ref sarsinti);
        }

        public void KapanCal() => Cal(ref kapan);

        public void HucumCal()
        {
            if (!Cal(ref hucum)) SavurmaCal();
        }

        public void YayCal()
        {
            if (!Cal(ref yayAtis)) TohumAtisFallbackCal();
        }

        public void AtesCal()
        {
            if (!Cal(ref igneAtisYeni)) TufekAtisFallbackCal();
            Cal(ref kristalTini);
        }

        /// <summary>Çekiç, yay bıçağı ve ağır darbe: aynı salınımda kaç düşman vurulursa vurulsun tek tok.</summary>
        public void CekicIsabetCal()
        {
            if (!Cal(ref cekicIsabet)) { SopaDarbeFallbackCal(); return; }
            Cal(ref kabukCatirti);
        }

        public void PatlamaCal()
        {
            // Patlama öne çıkar: süren vuruşlar kısılır, bütçe ona kalır.
            for (int i = 0; i < KanalSayisi; i++)
            {
                if (_kanal[i] == null || !_kanal[i].isPlaying) continue;
                _kanalSes[i] *= 0.35f;
                _kanal[i].volume = _kanalSes[i] * Ayarlar.Efekt;
            }
            if (!Cal(ref patlama)) { IsabetCal(); return; }
            _patlamaBitis = Time.unscaledTime + PatlamaOnceligi;
        }

        /// <summary>Kırmızı kasa: kısa tok patlama ve altında ahşap çatırtısı.</summary>
        public void KasaPatlamaCal()
        {
            PatlamaCal();
            Cal(ref kasaCatirti);
        }

        public void SeviyeCal() => Cal(ref seviye);

        /// <summary>Klip yoksa false döner; 0,04 sn anti-spam içinde kalan istek çalınmaz ama karşılanmış sayılır.</summary>
        private bool Cal(ref SesGrubu g, float ozelPerde = 0f)
        {
            if (g.klipler == null || g.klipler.Length == 0) return false;
            float simdi = Time.unscaledTime;
            float minAra = Mathf.Max(AntiSpamArasi, g.ara);
            if (g.SonCalis > 0f && simdi - g.SonCalis < minAra) return true;

            int no = Random.Range(0, g.klipler.Length);
            if (no == g.SonKlip) no = (no + 1) % g.klipler.Length;
            if (g.klipler[no] == null) return false;
            g.SonKlip = no;
            g.SonCalis = simdi;

            float perde = ozelPerde > 0f ? ozelPerde : g.perde * Random.Range(MinPerdeCarpan, MaxPerdeCarpan);
            float sesCarpan = Random.Range(MinSesCarpan, MaxSesCarpan);
            KanalCal(g.klipler[no], g.ses * sesCarpan, perde, g.gecikme, g.kesim);
            return true;
        }

        private void KanalCal(AudioClip klip, float ses, float perde, float gecikme, float kesim)
        {
            if (klip == null) return;
            float simdi = Time.unscaledTime;
            int k = _siradaki;
            _siradaki = (_siradaki + 1) % KanalSayisi;
            KanalKur(k);
            float suren = 0f;
            for (int i = 0; i < KanalSayisi; i++)
            {
                if (i != k && _kanal[i] != null && _kanal[i].isPlaying && simdi - _kanalBas[i] < ButcePenceresi) suren += _kanalSes[i];
            }
            _kanalSes[k] = Mathf.Min(ses, Mathf.Max(ses * 0.3f, SesButcesi - suren));
            _kanalBas[k] = simdi + gecikme;
            _kanal[k].Stop();
            _kanal[k].clip = klip;
            _kanal[k].volume = _kanalSes[k] * Ayarlar.Efekt;
            _kanal[k].pitch = perde;
            _suzgec[k].enabled = kesim > 0f;
            if (kesim > 0f) _suzgec[k].cutoffFrequency = kesim;
            if (gecikme > 0f) _kanal[k].PlayDelayed(gecikme);
            else _kanal[k].Play();
        }

        // Süzgeç aynı nesnedeki bütün kaynakları etkiler; her kanal bu yüzden ayrı çocuktur.
        private void KanalKur(int k)
        {
            if (_kanal[k] != null) return;
            var go = new GameObject("SesKanali_" + k);
            go.transform.SetParent(transform, false);
            _kanal[k] = go.AddComponent<AudioSource>();
            _kanal[k].playOnAwake = false;
            _kanal[k].spatialBlend = 0f;
            _suzgec[k] = go.AddComponent<AudioLowPassFilter>();
        }

        private void EskiAtis()
        {
            if (igneAtis == null) return;
            float simdi = Time.unscaledTime;
            if (_sonEskiAtis > 0f && simdi - _sonEskiAtis < AntiSpamArasi) return;
            _sonEskiAtis = simdi;
            KanalCal(igneAtis, 0.55f * Random.Range(MinSesCarpan, MaxSesCarpan), Random.Range(MinPerdeCarpan, MaxPerdeCarpan), 0f, 0f);
        }

        /// <summary>Hafif isabet. Patlama anında susar: tok gövdenin üstüne tıkırtı binmez.</summary>
        public void IsabetCal()
        {
            if (Time.unscaledTime < _patlamaBitis || Cal(ref hafifIsabet)) return;
            if (isabetKirilma == null) return;
            float simdi = Time.unscaledTime;
            if (_sonHafifIsabet > 0f && simdi - _sonHafifIsabet < Mathf.Max(AntiSpamArasi, HafifIsabetArasi)) return;
            _sonHafifIsabet = simdi;
            KanalCal(isabetKirilma, 0.72f * Random.Range(MinSesCarpan, MaxSesCarpan), Random.Range(MinPerdeCarpan, MaxPerdeCarpan), 0f, 0f);
        }

        public void UiTikCal()
        {
            float simdi = Time.unscaledTime;
            if (_sonUiTik > 0f && simdi - _sonUiTik < AntiSpamArasi) return;
            _sonUiTik = simdi;
            if (pirincTik != null)
            {
                KanalCal(pirincTik, 0.45f * Random.Range(MinSesCarpan, MaxSesCarpan), Random.Range(MinPerdeCarpan, MaxPerdeCarpan), 0f, 0f);
                return;
            }
            UiTikFallbackCal();
        }
    }
}


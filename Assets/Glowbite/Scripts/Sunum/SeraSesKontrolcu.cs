using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class SeraSesKontrolcu : MonoBehaviour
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

        // Dosyasız iki tok ses: bir kez hesaplanır. Yalnız ince ark dilini kullanan harita ister.
        private SesGrubu _darbe = new SesGrubu { ses = 0.95f, perde = 1f, perdeOynama = 0.05f, ara = 0.12f };
        private SesGrubu _zirh = new SesGrubu { ses = 0.62f, perde = 1f, perdeOynama = 0.08f, ara = 0.07f };

        // Her ses kendi kaynağında çalar: perde değişimi süren diğer sesleri bükmez.
        private const int KanalSayisi = 8;
        private const float HafifIsabetArasi = 0.06f;
        // Aynı anda başlayan seslerin toplam düzeyi. Aşan ses kısılır: kalabalık vuruş yığılıp patlamaz.
        private const float SesButcesi = 1.1f;
        private const float ButcePenceresi = 0.14f;
        private const float PatlamaOnceligi = 0.12f;
        private readonly AudioSource[] _kanal = new AudioSource[KanalSayisi];
        private readonly AudioLowPassFilter[] _suzgec = new AudioLowPassFilter[KanalSayisi];
        private readonly float[] _kanalSes = new float[KanalSayisi];
        private readonly float[] _kanalBas = new float[KanalSayisi];
        private float _patlamaBitis;
        private int _siradaki;
        private float _sonHafifIsabet = -1f;

        private int _atisSayac;
        private static readonly float[] PitchSerisi = { 0.96f, 1.04f, 1.0f };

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
        }

        public void SavurmaCal() => Cal(ref savurma);

        /// <summary>Mira darbe aldı: alçalan tok gövde ve kısa kumaş çatırtısı.</summary>
        public void DarbeCal()
        {
            if (_darbe.klipler == null) _darbe.klipler = new[] { TokSes("MiraDarbesi", 0.26f, 150f, 46f, 15f, 0.45f, 0f) };
            Cal(ref _darbe);
        }

        /// <summary>Kabuk'a isabet: diğer böceklerden ağır, metal tınılı tok vuruş.</summary>
        public void ZirhCal()
        {
            if (_zirh.klipler == null) _zirh.klipler = new[] { TokSes("KabukVurusu1", 0.24f, 118f, 72f, 19f, 0.28f, 0.34f), TokSes("KabukVurusu2", 0.24f, 104f, 66f, 18f, 0.30f, 0.30f) };
            Cal(ref _zirh);
        }

        // Alçalan sinüs gövde + ilk milisaniyelerde gürültü + isteğe bağlı uyumsuz metal tınısı.
        private static AudioClip TokSes(string ad, float sure, float basHz, float sonHz, float sonum, float gurultu, float metal)
        {
            const int Hz = 44100;
            int n = Mathf.RoundToInt(sure * Hz);
            var v = new float[n];
            var rnd = new System.Random(ad.GetHashCode());
            float faz = 0f, alcak = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)Hz;
                faz += Mathf.Lerp(sonHz, basHz, Mathf.Exp(-t * 26f)) / Hz;
                alcak += ((float)rnd.NextDouble() * 2f - 1f - alcak) * 0.22f;
                float s = Mathf.Sin(faz * Mathf.PI * 2f) * Mathf.Exp(-t * sonum) + alcak * gurultu * 2.2f * Mathf.Exp(-t * 70f);
                if (metal > 0f)
                    s += metal * Mathf.Exp(-t * 30f) * (Mathf.Sin(t * 641f * 6.2832f) + 0.7f * Mathf.Sin(t * 1187f * 6.2832f) + 0.4f * Mathf.Sin(t * 1933f * 6.2832f)) * 0.5f;
                // Baştaki 1 ms ve sondaki 10 ms yumuşar: tıkırtı kalmaz.
                v[i] = (float)System.Math.Tanh(s * 1.5f) * 0.85f * Mathf.Min(1f, t * 1000f) * Mathf.Min(1f, (sure - t) * 100f);
            }
            AudioClip k = AudioClip.Create(ad, n, 1, Hz, false);
            k.SetData(v, 0);
            return k;
        }

        private void OnDestroy()
        {
            if (_darbe.klipler != null) foreach (AudioClip k in _darbe.klipler) Destroy(k);
            if (_zirh.klipler != null) foreach (AudioClip k in _zirh.klipler) Destroy(k);
        }

        public void TohumCal()
        {
            if (!Cal(ref tohumAtis)) YayCal();
        }

        public void TohumIsabetCal() => Cal(ref tohumIsabet);

        public void YumrukCal(bool agir)
        {
            if (agir || !Cal(ref yumruk)) CekicIsabetCal();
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
            if (!Cal(ref yayAtis)) EskiAtis();
        }

        public void AtesCal()
        {
            if (!Cal(ref igneAtisYeni)) EskiAtis();
        }

        /// <summary>Çekiç, yay bıçağı ve ağır darbe: aynı salınımda kaç düşman vurulursa vurulsun tek tok.</summary>
        public void CekicIsabetCal()
        {
            if (!Cal(ref cekicIsabet)) { IsabetCal(); return; }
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

        /// <summary>Klip yoksa false döner; arada kalan istek çalınmaz ama karşılanmış sayılır.</summary>
        private bool Cal(ref SesGrubu g)
        {
            if (g.klipler == null || g.klipler.Length == 0) return false;
            float simdi = Time.unscaledTime;
            if (g.SonCalis > 0f && simdi - g.SonCalis < g.ara) return true;

            int no = Random.Range(0, g.klipler.Length);
            if (no == g.SonKlip) no = (no + 1) % g.klipler.Length;
            if (g.klipler[no] == null) return false;
            g.SonKlip = no;
            g.SonCalis = simdi;

            int k = _siradaki;
            _siradaki = (_siradaki + 1) % KanalSayisi;
            KanalKur(k);
            float suren = 0f;
            for (int i = 0; i < KanalSayisi; i++)
            {
                if (i != k && _kanal[i] != null && _kanal[i].isPlaying && simdi - _kanalBas[i] < ButcePenceresi) suren += _kanalSes[i];
            }
            _kanalSes[k] = Mathf.Min(g.ses, Mathf.Max(g.ses * 0.3f, SesButcesi - suren));
            _kanalBas[k] = simdi + g.gecikme;
            _kanal[k].Stop();
            _kanal[k].clip = g.klipler[no];
            _kanal[k].volume = _kanalSes[k] * Ayarlar.Efekt;
            _kanal[k].pitch = g.perde * Random.Range(1f - g.perdeOynama, 1f + g.perdeOynama);
            _suzgec[k].enabled = g.kesim > 0f;
            if (g.kesim > 0f) _suzgec[k].cutoffFrequency = g.kesim;
            if (g.gecikme > 0f) _kanal[k].PlayDelayed(g.gecikme);
            else _kanal[k].Play();
            return true;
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
            if (efektKaynak == null || igneAtis == null) return;
            efektKaynak.pitch = PitchSerisi[_atisSayac % PitchSerisi.Length];
            _atisSayac++;
            efektKaynak.PlayOneShot(igneAtis, 0.55f);
        }

        /// <summary>Hafif isabet. Patlama anında susar: tok gövdenin üstüne tıkırtı binmez.</summary>
        public void IsabetCal()
        {
            if (Time.unscaledTime < _patlamaBitis || Cal(ref hafifIsabet)) return;
            if (efektKaynak == null || isabetKirilma == null) return;
            if (Time.unscaledTime - _sonHafifIsabet < HafifIsabetArasi) return;
            _sonHafifIsabet = Time.unscaledTime;
            efektKaynak.pitch = Random.Range(0.95f, 1.06f);
            efektKaynak.PlayOneShot(isabetKirilma, 0.72f);
        }

        public void UiTikCal()
        {
            if (efektKaynak == null || pirincTik == null) return;
            efektKaynak.pitch = 1f;
            efektKaynak.PlayOneShot(pirincTik, 0.45f);
        }
    }
}


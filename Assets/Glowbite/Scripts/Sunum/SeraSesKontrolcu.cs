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
            [System.NonSerialized] public float SonCalis;
            [System.NonSerialized] public int SonKlip;
        }

        [Header("Savaş sesleri (menü 16)")]
        [SerializeField] private SesGrubu savurma;
        [SerializeField] private SesGrubu cekicIsabet;
        [SerializeField] private SesGrubu yayAtis;
        [SerializeField] private SesGrubu igneAtisYeni;
        [SerializeField] private SesGrubu patlama;
        [SerializeField] private SesGrubu seviye;

        // Her ses kendi kaynağında çalar: perde değişimi süren diğer sesleri bükmez.
        private const int KanalSayisi = 8;
        private const float HafifIsabetArasi = 0.06f;
        private readonly AudioSource[] _kanal = new AudioSource[KanalSayisi];
        private readonly float[] _kanalSes = new float[KanalSayisi];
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
            if (!Cal(ref cekicIsabet)) IsabetCal();
        }

        public void PatlamaCal()
        {
            if (!Cal(ref patlama)) IsabetCal();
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
            if (_kanal[k] == null)
            {
                _kanal[k] = gameObject.AddComponent<AudioSource>();
                _kanal[k].playOnAwake = false;
                _kanal[k].spatialBlend = 0f;
            }
            _kanalSes[k] = g.ses;
            _kanal[k].Stop();
            _kanal[k].clip = g.klipler[no];
            _kanal[k].volume = g.ses * Ayarlar.Efekt;
            _kanal[k].pitch = g.perde * Random.Range(1f - g.perdeOynama, 1f + g.perdeOynama);
            if (g.gecikme > 0f) _kanal[k].PlayDelayed(g.gecikme);
            else _kanal[k].Play();
            return true;
        }

        private void EskiAtis()
        {
            if (efektKaynak == null || igneAtis == null) return;
            efektKaynak.pitch = PitchSerisi[_atisSayac % PitchSerisi.Length];
            _atisSayac++;
            efektKaynak.PlayOneShot(igneAtis, 0.55f);
        }

        public void IsabetCal()
        {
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


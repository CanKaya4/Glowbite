using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Güneyden kuzeye yumuşak iklim: nemli petrol orman, sıcak polen → lacivert-gümüş ayaz, seyrek kırağı.
    /// Yalnız mevcut sis, ortam ışığı, ay ışığı ve spor sistemini boyar; ışık, mesh veya parçacık sistemi eklemez.
    /// </summary>
    [DefaultExecutionOrder(-50)]
    public sealed class OrmanIklimi : MonoBehaviour
    {
        [SerializeField] private Transform takip;
        [SerializeField] private Light ay;
        [SerializeField] private Camera kamera;
        [SerializeField] private GorselLabSahne derinlik;
        [SerializeField] private ParticleSystem sporlar;
        [Tooltip("Bu Z'nin güneyi tam nemli orman, ötekinin kuzeyi tam ayaz")]
        [SerializeField] private float altZ = -30f;
        [SerializeField] private float ustZ = 24f;

        private struct Iklim
        {
            public Color Sis, Derin, Ay, Gok, Ufuk, Yer, Tane1, Tane2;
            public float Yogunluk, AySiddeti, Oran, Yukselis, Ruzgar, Boy;
        }

        private static readonly Iklim Nemli = new Iklim
        {
            Sis = new Color(0.046f, 0.056f, 0.044f), Derin = new Color(0.030f, 0.041f, 0.034f), Ay = new Color(0.86f, 0.86f, 0.80f),
            Gok = new Color(0.200f, 0.232f, 0.225f), Ufuk = new Color(0.142f, 0.155f, 0.142f), Yer = new Color(0.076f, 0.074f, 0.056f),
            Tane1 = new Color(1f, 0.72f, 0.34f, 0.70f), Tane2 = new Color(0.93f, 0.86f, 0.46f, 0.52f),
            Yogunluk = 0.0110f, AySiddeti = 1.20f, Oran = 1f, Yukselis = 0.14f, Ruzgar = 0.08f, Boy = 1f
        };

        private static readonly Iklim Ayaz = new Iklim
        {
            Sis = new Color(0.052f, 0.070f, 0.116f), Derin = new Color(0.032f, 0.046f, 0.084f), Ay = new Color(0.62f, 0.76f, 1f),
            Gok = new Color(0.178f, 0.240f, 0.365f), Ufuk = new Color(0.120f, 0.162f, 0.250f), Yer = new Color(0.052f, 0.068f, 0.102f),
            Tane1 = new Color(0.86f, 0.93f, 1f, 0.62f), Tane2 = new Color(0.56f, 0.62f, 0.74f, 0.48f),
            Yogunluk = 0.0125f, AySiddeti = 1.36f, Oran = 0.42f, Yukselis = -0.26f, Ruzgar = 0.34f, Boy = 0.62f
        };

        private const float Yumusama = 1.1f, YazmaEsigi = 0.002f;
        private float _oran = -1f, _yazilan = -1f, _tabanOran;

        /// <summary>0: nemli orman, 1: ayazlı harabe.</summary>
        public float Oran => _oran;

        private void Start()
        {
            if (sporlar != null) _tabanOran = sporlar.emission.rateOverTimeMultiplier;
        }

        private void LateUpdate()
        {
            if (takip == null) return;
            float hedef = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(altZ, ustZ, takip.position.z));
            _oran = _oran < 0f ? hedef : Mathf.Lerp(_oran, hedef, 1f - Mathf.Exp(-Yumusama * Time.deltaTime));
            if (Mathf.Abs(_oran - _yazilan) < YazmaEsigi) return;
            _yazilan = _oran;
            Uygula(_oran);
        }

        private void Uygula(float u)
        {
            Color sis = Color.Lerp(Nemli.Sis, Ayaz.Sis, u);
            RenderSettings.fogColor = sis;
            RenderSettings.fogDensity = Mathf.Lerp(Nemli.Yogunluk, Ayaz.Yogunluk, u);
            RenderSettings.ambientSkyColor = Color.Lerp(Nemli.Gok, Ayaz.Gok, u);
            RenderSettings.ambientEquatorColor = Color.Lerp(Nemli.Ufuk, Ayaz.Ufuk, u);
            RenderSettings.ambientGroundColor = Color.Lerp(Nemli.Yer, Ayaz.Yer, u);
            if (kamera != null) kamera.backgroundColor = sis;
            if (derinlik != null) derinlik.DerinRenk = Color.Lerp(Nemli.Derin, Ayaz.Derin, u);
            if (ay != null)
            {
                ay.color = Color.Lerp(Nemli.Ay, Ayaz.Ay, u);
                ay.intensity = Mathf.Lerp(Nemli.AySiddeti, Ayaz.AySiddeti, u);
            }
            if (sporlar == null) return;
            // Havadaki taneler rengini korur; yenileri yeni iklimle doğar, geçiş kendiliğinden yumuşar.
            ParticleSystem.MainModule m = sporlar.main;
            m.startColor = new ParticleSystem.MinMaxGradient(Color.Lerp(Nemli.Tane1, Ayaz.Tane1, u), Color.Lerp(Nemli.Tane2, Ayaz.Tane2, u));
            float boy = Mathf.Lerp(Nemli.Boy, Ayaz.Boy, u);
            m.startSize = new ParticleSystem.MinMaxCurve(0.09f * boy, 0.17f * boy);
            ParticleSystem.EmissionModule e = sporlar.emission;
            e.rateOverTimeMultiplier = _tabanOran * Mathf.Lerp(Nemli.Oran, Ayaz.Oran, u);
            // Polen yükselir, kırağı yana savrularak iner.
            float dik = Mathf.Lerp(Nemli.Yukselis, Ayaz.Yukselis, u), yan = Mathf.Lerp(Nemli.Ruzgar, Ayaz.Ruzgar, u);
            ParticleSystem.VelocityOverLifetimeModule v = sporlar.velocityOverLifetime;
            v.x = new ParticleSystem.MinMaxCurve(yan - 0.14f, yan + 0.14f);
            v.y = new ParticleSystem.MinMaxCurve(dik - 0.07f, dik + 0.07f);
        }
    }
}

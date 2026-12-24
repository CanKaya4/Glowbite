using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Seranın yavaş nefesi: duvar lambalarının ışığı, çatı çıtalarının yerdeki gölgesi ve bütün ekranda süzülen sporlar.
    /// Yalnız süstür; "Az hareket" ayarında salınım durur. Uyarı süresi ve hasar okumasını etkilemez.
    /// </summary>
    [DefaultExecutionOrder(80)]
    public sealed class AtmosferAkisi : MonoBehaviour
    {
        [SerializeField] private Light[] lambalar;
        [SerializeField] private Light anaIsik;
        [Tooltip("Dünya uzayında 18–24 spor; kutudan çıkan tane karşı kenardan girer.")]
        [SerializeField] private ParticleSystem sporlar;
        [SerializeField] private Transform kamera;

        /// <summary>Kamera sapmasına göre: ekran eni, yükseklik, ekran derinliği (yerde).</summary>
        public static readonly Vector3 SporKutusu = new Vector3(16f, 3.6f, 30f);
        public const int SporTavan = 24;
        public const float SporOrtaYukseklik = 2.1f;

        private const float LambaNefes = 0.055f;
        // Gölge kaymasının yarı genliği (birim) ve kafesin nefes payı: bulut geçer gibi, göze batmadan.
        private const float GolgeKayma = 0.42f, GolgeNefes = 0.012f;

        private readonly ParticleSystem.Particle[] _tane = new ParticleSystem.Particle[SporTavan];
        private float[] _siddet;
        private UniversalAdditionalLightData _ek;
        private Vector2 _cerezBoy, _cerezKayma;

        private void Awake()
        {
            _siddet = new float[lambalar != null ? lambalar.Length : 0];
            for (int i = 0; i < _siddet.Length; i++) _siddet[i] = lambalar[i] != null ? lambalar[i].intensity : 0f;
            if (anaIsik != null && anaIsik.TryGetComponent(out _ek))
            {
                _cerezBoy = _ek.lightCookieSize;
                _cerezKayma = _ek.lightCookieOffset;
            }
        }

        /// <summary>İki yavaş dalganın toplamı, -1..1: tekrar eden bir nabız gibi okunmaz.</summary>
        public static float Nefes(float t, float faz) => 0.68f * Mathf.Sin(t * 1.05f + faz) + 0.32f * Mathf.Sin(t * 2.37f + faz * 1.7f);

        private void LateUpdate()
        {
            float t = Time.time;
            float hareket = OyuncuProfili.AzHareket ? 0f : 1f;
            for (int i = 0; i < _siddet.Length; i++)
                if (lambalar[i] != null) lambalar[i].intensity = _siddet[i] * (1f + LambaNefes * hareket * Nefes(t, i * 1.9f));

            if (_ek != null)
            {
                _ek.lightCookieOffset = _cerezKayma + new Vector2(
                    Mathf.Sin(t * 0.31f) + 0.35f * Mathf.Sin(t * 0.73f + 1.3f),
                    Mathf.Sin(t * 0.23f + 0.8f)) * (GolgeKayma * hareket);
                _ek.lightCookieSize = _cerezBoy * (1f + GolgeNefes * hareket * Mathf.Sin(t * 0.41f));
            }
            SporSar();
        }

        // Kutu kamerayla yürür: Mira koşarken sporlar geride kalıp ekran boşalmaz. Sarma ekran dışında olur.
        private void SporSar()
        {
            if (sporlar == null || kamera == null) return;
            Vector3 ileri = kamera.forward;
            Vector3 merkez = kamera.position + ileri * ((SporOrtaYukseklik - kamera.position.y) / Mathf.Min(ileri.y, -0.1f));
            Quaternion donus = Quaternion.Euler(0f, kamera.eulerAngles.y, 0f);
            sporlar.transform.SetPositionAndRotation(merkez, donus);

            int n = sporlar.GetParticles(_tane);
            Quaternion ters = Quaternion.Inverse(donus);
            bool degisti = false;
            for (int i = 0; i < n; i++)
            {
                Vector3 p = ters * (_tane[i].position - merkez);
                float x = Sar(p.x, SporKutusu.x), z = Sar(p.z, SporKutusu.z);
                if (x == p.x && z == p.z) continue;
                _tane[i].position = merkez + donus * new Vector3(x, p.y, z);
                degisti = true;
            }
            if (degisti) sporlar.SetParticles(_tane, n);
        }

        private static float Sar(float v, float boy)
        {
            float yari = boy * 0.5f;
            return v >= -yari && v <= yari ? v : Mathf.Repeat(v + yari, boy) - yari;
        }

        private void OnDisable()
        {
            for (int i = 0; _siddet != null && i < _siddet.Length; i++) if (lambalar[i] != null) lambalar[i].intensity = _siddet[i];
            if (_ek == null) return;
            _ek.lightCookieOffset = _cerezKayma;
            _ek.lightCookieSize = _cerezBoy;
        }
    }
}

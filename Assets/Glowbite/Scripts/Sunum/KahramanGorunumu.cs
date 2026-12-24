using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Bir sınıfın hazır karakteri: gövde, silah, animatör ve ölçülmüş adım hızı. Mira3DKontrolcu seçilen sınıfınkini açar.
    /// Kural içermez; yalnız silah ucundaki sıcak ışığı nabızlatır.
    /// </summary>
    [DefaultExecutionOrder(60)]
    public sealed class KahramanGorunumu : MonoBehaviour
    {
        [SerializeField] private SilahTuru silah;
        [SerializeField] private Animator animator;
        [SerializeField] private Transform kalca;
        [SerializeField] private Transform omurga;
        [SerializeField] private Transform ayakSol;
        [SerializeField] private Transform ayakSag;
        [Tooltip("Merminin ve parlamanın çıktığı yer.")]
        [SerializeField] private Transform uc;
        [Tooltip("Vuruşta kabaran ışık parçaları; yumrukta sağ ve sol ayrı kabarır.")]
        [SerializeField] private Transform isikSag;
        [SerializeField] private Transform isikSol;
        [SerializeField] private Transform haleSag;
        [SerializeField] private Transform haleSol;
        [Header("Kliplerden ölçüldü (1x hızda ayağın aldığı yol, birim/sn)")]
        [SerializeField] private float walkAyakHizi = 1.25f;
        [SerializeField] private float runAyakHizi = 3.4f;
        [SerializeField, Range(0f, 1f)] private float solBasisFazi = 0.11f;

        private const float HaleOne = 0.16f;
        private float _sag, _sol, _olcekSag, _olcekSol;
        private Transform _kamera;

        public SilahTuru Silah => silah;
        public Animator Animator => animator;
        public Transform Kalca => kalca;
        public Transform Omurga => omurga;
        public Transform AyakSol => ayakSol;
        public Transform AyakSag => ayakSag;
        public Transform Uc => uc;
        public float WalkAyakHizi => walkAyakHizi;
        public float RunAyakHizi => runAyakHizi;
        public float SolBasisFazi => solBasisFazi;

        private void Awake()
        {
            _olcekSag = haleSag != null ? haleSag.localScale.x : 0f;
            _olcekSol = haleSol != null ? haleSol.localScale.x : 0f;
        }

        public void Ates() => _sag = _sol = 1f;

        /// <summary>1 sağ, 2 sol, 3 ikisi birden.</summary>
        public void Yumruk(int adim)
        {
            if (adim != 2) _sag = 1f;
            if (adim != 1) _sol = 1f;
        }

        private void LateUpdate()
        {
            if (_kamera == null)
            {
                Camera c = Camera.main;
                if (c == null) return;
                _kamera = c.transform;
            }
            float dt = Time.deltaTime, soluk = OyuncuProfili.AzHareket ? 0f : 0.05f * Mathf.Sin(Time.time * 3.2f);
            _sag = Mathf.MoveTowards(_sag, 0f, dt * 5f);
            _sol = Mathf.MoveTowards(_sol, 0f, dt * 5f);
            Isilda(isikSag, haleSag, _olcekSag, _sag, soluk);
            Isilda(isikSol, haleSol, _olcekSol, _sol, soluk);
        }

        private void Isilda(Transform isik, Transform hale, float olcek, float guc, float soluk)
        {
            if (isik != null) isik.localScale = Vector3.one * (1f + 0.22f * guc);
            if (hale == null) return;
            hale.localScale = Vector3.one * (olcek * (1f + soluk + 0.6f * guc));
            // Hale silahın içinde kesilmesin diye kameraya doğru biraz öne alınır.
            hale.SetPositionAndRotation(hale.parent.position - _kamera.forward * HaleOne, _kamera.rotation);
        }
    }
}

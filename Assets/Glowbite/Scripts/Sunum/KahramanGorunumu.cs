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
        private float _tutmaKalan;
        private bool _evrimAktif;
        private Color _evrimRenk;
        private MaterialPropertyBlock _evrimBlok;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");
        private Transform _kamera;

        // Ateşli silahın geri tepmesi: atışta anlık geri çekilir ve namlu kalkar, sonra sönerek yerine oturur.
        private const float TepmeSuresi = 0.20f, TepmeSonum = 19f, TepmeGeri = 0.17f, TepmeAci = 11f;
        private Transform _silah;
        private Vector3 _silahYer;
        private Quaternion _silahDonus;
        private float _tepme = TepmeSuresi, _tepmeGuc;
        // Atış kilidi süresince silah ucu gövdenin baktığı eksene çevrilir (kurallar.json freeAim.shotHold ile aynı boy).
        private const float HizaSuresi = 0.12f;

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
            if ((silah == SilahTuru.IgneTufegi || silah == SilahTuru.TohumAsasi) && uc != null && uc.parent != null && uc.parent.name == "Silah")
            {
                _silah = uc.parent;
                _silahYer = _silah.localPosition;
                _silahDonus = _silah.localRotation;
            }
        }

        private void OnDisable()
        {
            _tepme = TepmeSuresi;
            _tutmaKalan = 0f;
            if (_silah != null) _silah.SetLocalPositionAndRotation(_silahYer, _silahDonus);
        }

        /// <summary>Yerel vuruş duraklaması: yalnız silah geri tepmesi ve parlama sönüşü kısa süre bekler.</summary>
        public void Tut(float sure) => _tutmaKalan = Mathf.Max(_tutmaKalan, sure);

        /// <summary>Evrim sonrası silahtaki zarif yol rengi vurgusu (abartısız).</summary>
        public void EvrimVurgusuAyarla(Color renk, bool aktif)
        {
            _evrimAktif = aktif;
            _evrimRenk = renk;
            if (!aktif && _evrimBlok != null)
            {
                if (haleSag != null && haleSag.TryGetComponent(out Renderer rs)) rs.SetPropertyBlock(null);
                if (haleSol != null && haleSol.TryGetComponent(out Renderer rl)) rl.SetPropertyBlock(null);
            }
        }

        public void Ates(bool agir = false)
        {
            _sag = _sol = 1f;
            _tepme = 0f;
            _tepmeGuc = (agir ? 1.7f : 1f) * (OyuncuProfili.AzHareket ? 0.4f : 1f);
        }

        private void Tep(float dt)
        {
            if (_silah == null || _tepme >= TepmeSuresi) return;
            _silah.SetLocalPositionAndRotation(_silahYer, _silahDonus);
            if (silah == SilahTuru.IgneTufegi) Hizala(_tepme <= HizaSuresi ? 1f : 1f - (_tepme - HizaSuresi) / (TepmeSuresi - HizaSuresi));
            float a = _tepmeGuc * Mathf.Exp(-TepmeSonum * _tepme) * (1f - _tepme / TepmeSuresi);
            _tepme += dt;
            if (_tepme >= TepmeSuresi) return;
            Vector3 ileri = transform.forward;
            _silah.SetPositionAndRotation(_silah.position - ileri * (TepmeGeri * a), Quaternion.AngleAxis(-TepmeAci * a, transform.right) * _silah.rotation);
        }

        private void Hizala(float pay)
        {
            Vector3 namlu = uc.position - _silah.position, ileri = transform.forward;
            namlu.y = ileri.y = 0f;
            if (namlu.sqrMagnitude < 0.01f || ileri.sqrMagnitude < 0.01f) return;
            _silah.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(namlu, ileri, Vector3.up) * Mathf.Clamp01(pay), Vector3.up) * _silah.rotation;
        }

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
            float dt = Time.deltaTime;
            if (_tutmaKalan > 0f)
            {
                _tutmaKalan -= dt;
                return;
            }
            Tep(dt);
            float soluk = OyuncuProfili.AzHareket ? 0f : 0.05f * Mathf.Sin(Time.time * 3.2f);
            if (_evrimAktif) soluk *= 1.45f;
            _sag = Mathf.MoveTowards(_sag, 0f, dt * 5f);
            _sol = Mathf.MoveTowards(_sol, 0f, dt * 5f);
            Isilda(isikSag, haleSag, _olcekSag, _sag, soluk);
            Isilda(isikSol, haleSol, _olcekSol, _sol, soluk);
        }

        private void Isilda(Transform isik, Transform hale, float olcek, float guc, float soluk)
        {
            if (isik != null) isik.localScale = Vector3.one * (1f + 0.22f * guc);
            if (hale == null) return;
            float evrimPay = _evrimAktif ? 1.18f : 1f;
            hale.localScale = Vector3.one * (olcek * evrimPay * (1f + soluk + 0.6f * guc));
            if (_evrimAktif && hale.TryGetComponent(out Renderer hr))
            {
                if (_evrimBlok == null) _evrimBlok = new MaterialPropertyBlock();
                _evrimBlok.SetColor(BaseColorId, Color.Lerp(Color.white, _evrimRenk, 0.55f));
                _evrimBlok.SetColor(ColorId, Color.Lerp(Color.white, _evrimRenk, 0.55f));
                hr.SetPropertyBlock(_evrimBlok);
            }
            // Hale silahın içinde kesilmesin diye kameraya doğru biraz öne alınır.
            hale.SetPositionAndRotation(hale.parent.position - _kamera.forward * HaleOne, _kamera.rotation);
        }
    }
}

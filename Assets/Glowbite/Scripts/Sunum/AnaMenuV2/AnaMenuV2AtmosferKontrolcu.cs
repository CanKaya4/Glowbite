using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Görev 01 (AnaMenu.unity) için MiraMenu.fbx (MenuIdle, 3.60 sn) ve arka plan tramvay (18.0 sn)
    /// sunum sürücüsü. Tüm çiziciler (Mira, Pirpir, KokCekici) bağımsız kapatılıp açılabilir.
    /// </summary>
    public sealed class AnaMenuV2AtmosferKontrolcu : MonoBehaviour
    {
        public const float HomeBreathSuresiSn = 3.6f;   // 3600 ms (MenuIdle)
        public const float TramvaySuresiSn = 18.0f;     // 18000 ms

        [Header("Katman Kökleri")]
        [SerializeField] private GameObject katmanArkaPlan;
        [SerializeField] private GameObject katmanGolgeler;
        [SerializeField] private GameObject katmanKarakterler;
        [SerializeField] private GameObject katmanArayuz;

        [Header("MiraMenu Gerçek Model")]
        [SerializeField] private Animator miraAnimator;
        [SerializeField] private string idleKlipAdi = "MenuIdle";
        [SerializeField] private float menuIdleSuresiSn = 3.6f;
        [SerializeField] private Renderer miraRenderer;
        [SerializeField] private Renderer pirpirRenderer;
        [SerializeField] private Renderer cekicRenderer;
        [SerializeField] private Transform yuzOdakTransform;
        [SerializeField] private Transform hammerBone;
        [SerializeField] private Vector3 hammerOfsetDunya;

        [Header("Arka Plan Tramvay (18 sn döngü)")]
        [SerializeField] private Transform tramvayKok;
        [SerializeField] private Renderer tramvayRenderer;
        [SerializeField] private Vector3 tramvayBaslangicYerel;
        [SerializeField] private Vector3 tramvayBitisYerel;

        private float _gecenZaman;
        private MaterialPropertyBlock _mpb;
        private bool _canliAkis = true;

        public bool CanliAkis { get => _canliAkis; set => _canliAkis = value; }

        public float SonTramvayX => tramvayKok != null ? tramvayKok.localPosition.x : 0f;
        public float SonZamanSn => _gecenZaman;
        public float MenuIdleSuresiSn => menuIdleSuresiSn;
        public Vector3 SonEldivenDunyaKonum => Vector3.zero;
        public float SonOmuzY => 0f;
        public float SonAntenAciZ => 0f;
        public float SonAnimatorNorm
        {
            get
            {
                if (miraAnimator == null || miraAnimator.runtimeAnimatorController == null) return 0f;
                return Mathf.Repeat(miraAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime, 1f);
            }
        }

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
        }

        private void Start()
        {
            if (miraAnimator != null)
            {
                miraAnimator.applyRootMotion = false;
                miraAnimator.speed = OyuncuProfili.AzHareket ? 0.15f : 1.0f;
            }
            ZamaniOrnekle(0f);
        }

        private void Update()
        {
            if (!_canliAkis) return;
            _gecenZaman += Time.deltaTime;

            if (miraAnimator != null)
            {
                miraAnimator.speed = OyuncuProfili.AzHareket ? 0.15f : 1.0f;
            }

            TramvayGuncelle(_gecenZaman);
        }

        private void LateUpdate()
        {
            CekicOfsetUygula();
        }

        private void CekicOfsetUygula()
        {
            if (hammerBone != null && hammerOfsetDunya.sqrMagnitude > 0f)
            {
                hammerBone.position += hammerOfsetDunya;
            }
        }

        /// <summary>
        /// Geriye dönük uyumluluk için no-op; MiraMenu Animator tabanlıdır.
        /// </summary>
        public void BaslangicPozlariniKaydet(bool zorla = false) { }

        /// <summary>
        /// Deterministik zaman örneklemesi (hem Play Mode doğrulama hem kare yakalama kullanır).
        /// </summary>
        public void ZamaniOrnekle(float saniye)
        {
            _gecenZaman = saniye;

            if (miraAnimator != null && miraAnimator.runtimeAnimatorController != null)
            {
                float sure = Mathf.Max(0.1f, menuIdleSuresiSn);
                float norm = Mathf.Repeat(saniye / sure, 1f);
                miraAnimator.applyRootMotion = false;
                miraAnimator.Play(idleKlipAdi, 0, norm);
                miraAnimator.Update(0f);
            }

            CekicOfsetUygula();
            TramvayGuncelle(saniye);
        }

        private void TramvayGuncelle(float saniye)
        {
            if (tramvayKok == null) return;

            float u = Mathf.Repeat(saniye / TramvaySuresiSn, 1f);
            tramvayKok.localPosition = Vector3.Lerp(tramvayBaslangicYerel, tramvayBitisYerel, u);

            if (tramvayRenderer != null)
            {
                if (_mpb == null) _mpb = new MaterialPropertyBlock();
                float giris = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u / 0.10f));
                float cikis = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - u) / 0.10f));
                float alfa = Mathf.Min(giris, cikis);
                tramvayRenderer.GetPropertyBlock(_mpb);
                _mpb.SetColor("_BaseColor", new Color(1f, 1f, 1f, alfa));
                tramvayRenderer.SetPropertyBlock(_mpb);
            }
        }

        public Vector3 YuzOdakNoktasi()
        {
            if (yuzOdakTransform != null) return yuzOdakTransform.position;
            if (miraRenderer != null)
            {
                Bounds b = miraRenderer.bounds;
                return b.center + new Vector3(0.08f, b.extents.y * 0.35f, 0f);
            }
            return new Vector3(0f, 1.4f, 0f);
        }

        public void CiziciGorunurluguAyarla(bool miraAcik, bool pirpirAcik, bool cekicAcik)
        {
            if (miraRenderer != null) miraRenderer.enabled = miraAcik;
            if (pirpirRenderer != null) pirpirRenderer.enabled = pirpirAcik;
            if (cekicRenderer != null) cekicRenderer.enabled = cekicAcik;
        }

        public void KatmanGorunurluguAyarla(bool arkaPlan, bool golgeler, bool karakterler, bool arayuz)
        {
            if (katmanArkaPlan != null) katmanArkaPlan.SetActive(arkaPlan);
            if (katmanGolgeler != null) katmanGolgeler.SetActive(golgeler);
            if (katmanKarakterler != null) katmanKarakterler.SetActive(karakterler);
            if (katmanArayuz != null) katmanArayuz.SetActive(arayuz);
        }
    }
}

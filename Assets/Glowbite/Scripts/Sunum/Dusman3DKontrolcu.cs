using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class Dusman3DKontrolcu : MonoBehaviour
    {
        public Animator animator;
        public Renderer[] rendererlar;
        public GameObject uyariHalkasi;
        public Vector3 temelOlcek = Vector3.one;
        public Transform temasGolgesi;
        [System.NonSerialized] public BossBocekGorunumu boss;
        /// <summary>Tüküren, Kazıcı ve Anaç kendi uyarılarını çizer.</summary>
        [System.NonSerialized] public OzelDusmanGorunumu ozel;

        private UyariHatti _hamleHatti;
        private VfxHalka _sersemHalkasi;
        private VfxHalka _kirikZirh;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int WalkSpeedHash = Animator.StringToHash("WalkSpeed");
        private static readonly int CycleOffsetHash = Animator.StringToHash("CycleOffset");
        private static readonly int WalkHash = Animator.StringToHash("Walk");
        private static readonly int WarnHash = Animator.StringToHash("Warn");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private Vector3 _oncekiKonum;
        private bool _oncekiKonumHazir;
        private bool _uyariAktifti;
        private float _faz;

        private const float ParlamaSuresi = 0.08f;
        private const float TutmaSuresi = 0.03f;
        private const float OlumSuresi = 0.18f;
        private static Material _parlamaMat;
        private Renderer[] _parlayan;
        private Material[][] _asilMat;
        private float _parlamaKalan;
        private float _tutmaKalan;
        private float _olumKalan;
        private Vector3 _olumItme;

        private void Awake()
        {
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
        }

        private void OnDestroy()
        {
            transform.DOKill();
            // Ölüm sırasında silinirse paylaşılan materyal geri kalmasın.
            Parlama(false);
            // Halka ayrı bir köktür; uyarı sırasında ölen veya silinen düşman onu yetim bırakmasın.
            if (uyariHalkasi != null) Destroy(uyariHalkasi);
            if (_hamleHatti != null) Destroy(_hamleHatti.gameObject);
        }

        /// <summary>Koşucu: yerdeki hamle çizgisi. Ayrı köktür; düşman dönse de hat sabit kalır.</summary>
        public void HamleHattiKur(float yariGenislik)
        {
            _hamleHatti = UyariHatti.Olustur("KosucuHatti", null, yariGenislik, true);
        }

        /// <summary>Doğan düşman yerden büyüyerek çıkar.</summary>
        public void DogusTepkisi()
        {
            transform.localScale = temelOlcek * 0.3f;
            transform.DOScale(temelOlcek, 0.24f).SetEase(Ease.OutBack);
        }

        private void HatlariGizle()
        {
            if (_hamleHatti != null) _hamleHatti.Gizle();
            if (_sersemHalkasi != null) _sersemHalkasi.gameObject.SetActive(false);
            if (_kirikZirh != null) _kirikZirh.gameObject.SetActive(false);
        }

        // Kırık zırh: Kabuk'un ayağında kalan süreyi gösteren, daralan safran yay.
        private void KirikZirhGoster(DusmanVarligi d)
        {
            bool kirik = d.ZirhKirikKalan > 0f;
            if (kirik && _kirikZirh == null) _kirikZirh = VfxHalka.Olustur("KirikZirh", transform);
            if (_kirikZirh == null) return;
            if (_kirikZirh.gameObject.activeSelf != kirik) _kirikZirh.gameObject.SetActive(kirik);
            if (!kirik) return;
            Color bos = new Color32(0xFC, 0xB8, 0x2D, 0x00);
            Color dolu = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
            _kirikZirh.transform.position = new Vector3(d.Konum.X, 0.07f, d.Konum.Y);
            _kirikZirh.Ciz(1.1f, 1.45f, Mathf.Clamp(d.ZirhKirikKalan * 115f, 20f, 345f), bos, dolu, dolu);
        }

        // Sersem Koşucu yalpalar, başının üstünde safran yay döner: vurma zamanı.
        private void SersemGoster(bool sersem)
        {
            if (sersem && _sersemHalkasi == null)
            {
                _sersemHalkasi = VfxHalka.Olustur("Sersem", transform);
                Color bos = new Color32(0xFC, 0xB8, 0x2D, 0x00);
                Color dolu = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
                _sersemHalkasi.Ciz(0.42f, 0.72f, 250f, bos, dolu, bos);
            }
            if (_sersemHalkasi == null) return;
            if (_sersemHalkasi.gameObject.activeSelf != sersem) _sersemHalkasi.gameObject.SetActive(sersem);
            if (!sersem) return;
            _sersemHalkasi.transform.position = transform.position + Vector3.up * 1.25f;
            _sersemHalkasi.transform.rotation = Quaternion.Euler(0f, Time.time * 420f, 0f);
            transform.rotation *= Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 16f) * 9f);
        }

        public void KosuBitti()
        {
            if (boss != null) boss.Gizle();
            if (ozel != null) ozel.Gizle();
            HatlariGizle();
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
            _parlamaKalan = 0f;
            _tutmaKalan = 0f;
            Parlama(false);
            if (animator != null) animator.speed = 1f;
            if (animator != null && animator.isActiveAndEnabled && ParametreVar(SpeedHash))
            {
                animator.SetFloat(SpeedHash, 0f);
            }
        }

        public void FazAyarla(int id)
        {
            _faz = Mathf.Repeat(Mathf.Abs(id) * 0.37f, 1f);
            if (animator == null || !animator.isActiveAndEnabled) return;

            if (ParametreVar(CycleOffsetHash))
            {
                animator.SetFloat(CycleOffsetHash, _faz);
            }
            if (animator.HasState(0, WalkHash))
            {
                animator.Play(WalkHash, 0, _faz);
            }
        }

        public void DurumUygula(DusmanVarligi d, float dt)
        {
            Vector3 yeniKonum = new Vector3(d.Konum.X, 0f, d.Konum.Y);
            float gercekHiz = 0f;
            if (_oncekiKonumHazir && dt > 0.0001f)
            {
                Vector3 delta = yeniKonum - _oncekiKonum;
                delta.y = 0f;
                gercekHiz = delta.magnitude / dt;
            }
            _oncekiKonum = yeniKonum;
            _oncekiKonumHazir = true;

            // Hitstop yereldir: vurulan böcek 30 ms olduğu yerde kalır, sonra itilmiş konumuna geçer.
            if (_tutmaKalan <= 0f) transform.position = yeniKonum;
            if (d.BakinisYon.UzunlukKare > 1e-4f)
            {
                Vector3 y = new Vector3(d.BakinisYon.X, 0f, d.BakinisYon.Y).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(y, Vector3.up), 1f - Mathf.Exp(-12f * dt));
            }

            if (_hamleHatti != null) _hamleHatti.Guncelle(d);
            if (d.Tur == DusmanTuru.Kosucu || d.Tur == DusmanTuru.Kabuk) SersemGoster(d.SersemKalan > 0f);
            if (d.Tur == DusmanTuru.Kabuk) KirikZirhGoster(d);

            if (temasGolgesi != null)
            {
                temasGolgesi.position = new Vector3(yeniKonum.x, 0.02f, yeniKonum.z);
            }

            if (animator != null && animator.isActiveAndEnabled)
            {
                float walkSpeed = gercekHiz / (0.448f * Mathf.Max(0.25f, temelOlcek.x) / 0.60f);
                if (ParametreVar(WalkSpeedHash))
                {
                    animator.SetFloat(WalkSpeedHash, Mathf.Clamp(walkSpeed, 0.15f, 3.5f));
                }
                if (ParametreVar(SpeedHash))
                {
                    animator.SetFloat(SpeedHash, d.SaldiriHazirliyor ? 0f : Mathf.Clamp01(gercekHiz / 2.2f));
                }

                if (d.SaldiriHazirliyor && !_uyariAktifti && animator.HasState(0, WarnHash))
                {
                    animator.Play(WarnHash, 0, 0f);
                }
            }
            _uyariAktifti = d.SaldiriHazirliyor;

            if (ozel != null)
            {
                if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
                ozel.Guncelle(d);
            }
            else if (uyariHalkasi != null)
            {
                uyariHalkasi.SetActive(d.SaldiriHazirliyor);
                if (d.SaldiriHazirliyor)
                {
                    Vector3 hedefDunya = new Vector3(d.HedefNokta.X, 0.05f, d.HedefNokta.Y);
                    Vector3 yon = hedefDunya - transform.position;
                    yon.y = 0f;

                    float cap = d.Tur == DusmanTuru.Tokmak ? 5.2f : 2.3f;
                    float oran = 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi));

                    uyariHalkasi.transform.position = hedefDunya;
                    if (yon.sqrMagnitude > 0.0004f)
                    {
                        uyariHalkasi.transform.rotation = Quaternion.LookRotation(yon.normalized, Vector3.up);
                    }
                    uyariHalkasi.transform.localScale = Vector3.one * Mathf.Lerp(cap * 0.55f, cap, oran);
                }
            }
        }

        public void VurusTepkisi()
        {
            if (animator != null && animator.isActiveAndEnabled && animator.HasState(0, HitHash))
            {
                animator.Play(HitHash, 0, 0f);
            }

            _parlamaKalan = ParlamaSuresi;
            Parlama(true);

            transform.DOKill(true);
            transform.localScale = temelOlcek;
            transform.DOPunchScale(new Vector3(temelOlcek.x * 0.16f, -temelOlcek.y * 0.14f, temelOlcek.z * 0.16f), 0.14f, 6, 0.6f);
        }

        /// <summary>Çekiç teması: hedef kısa süre donar (Time.timeScale değişmez).</summary>
        public void Tut()
        {
            _tutmaKalan = TutmaSuresi;
            if (animator != null) animator.speed = 0f;
        }

        /// <summary>Ölen böcek parlar, vuruş yönünde savrulup küçülür ve kendini siler.</summary>
        public void Ol(Vector3 itmeYonu)
        {
            if (boss != null) boss.Gizle();
            if (ozel != null) ozel.Gizle();
            HatlariGizle();
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
            transform.DOKill();
            _olumItme = itmeYonu * 0.6f;
            _olumKalan = OlumSuresi;
            _parlamaKalan = ParlamaSuresi;
            Parlama(true);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_parlamaKalan > 0f)
            {
                _parlamaKalan -= dt;
                if (_parlamaKalan <= 0f) Parlama(false);
            }
            if (_tutmaKalan > 0f)
            {
                _tutmaKalan -= dt;
                if (_tutmaKalan <= 0f && animator != null) animator.speed = 1f;
                return;
            }
            if (_olumKalan <= 0f) return;

            _olumKalan -= dt;
            transform.position += _olumItme * (dt / OlumSuresi);
            transform.localScale = temelOlcek * Mathf.Clamp01(_olumKalan / OlumSuresi + 0.15f);
            if (_olumKalan <= 0f) Destroy(gameObject);
        }

        // Emission anahtarı olmayan materyalde de görünsün diye kısa süre düz beyaz materyale geçer.
        private void Parlama(bool acik)
        {
            if (_parlayan == null)
            {
                if (!acik) return;
                _parlayan = rendererlar != null && rendererlar.Length > 0 ? rendererlar : GetComponentsInChildren<Renderer>();
                _asilMat = new Material[_parlayan.Length][];
                for (int i = 0; i < _parlayan.Length; i++)
                {
                    if (_parlayan[i] != null) _asilMat[i] = _parlayan[i].sharedMaterials;
                }
            }
            if (_parlamaMat == null)
            {
                _parlamaMat = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                _parlamaMat.SetColor("_BaseColor", Color.white);
            }
            for (int i = 0; i < _parlayan.Length; i++)
            {
                if (_parlayan[i] == null || !(_parlayan[i] is MeshRenderer || _parlayan[i] is SkinnedMeshRenderer)) continue;
                if (!acik) { _parlayan[i].sharedMaterials = _asilMat[i]; continue; }
                var beyaz = new Material[_asilMat[i].Length];
                for (int j = 0; j < beyaz.Length; j++) beyaz[j] = _parlamaMat;
                _parlayan[i].sharedMaterials = beyaz;
            }
        }

        private bool ParametreVar(int hash)
        {
            if (animator == null) return false;
            AnimatorControllerParameter[] ps = animator.parameters;
            for (int i = 0; i < ps.Length; i++)
            {
                if (ps[i].nameHash == hash) return true;
            }
            return false;
        }
    }
}

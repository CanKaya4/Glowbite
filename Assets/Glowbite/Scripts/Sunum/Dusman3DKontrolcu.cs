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

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int WalkSpeedHash = Animator.StringToHash("WalkSpeed");
        private static readonly int CycleOffsetHash = Animator.StringToHash("CycleOffset");
        private static readonly int WalkHash = Animator.StringToHash("Walk");
        private static readonly int WarnHash = Animator.StringToHash("Warn");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

        private static readonly Color LdrVurusParlamasi = new Color(0.55f, 0.50f, 0.45f, 1f);

        private MaterialPropertyBlock _mpb;
        private int _parlamaKare;
        private Vector3 _oncekiKonum;
        private bool _oncekiKonumHazir;
        private bool _uyariAktifti;
        private float _faz;

        private void Awake()
        {
            _mpb = new MaterialPropertyBlock();
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
        }

        private void OnDestroy()
        {
            transform.DOKill();
            // Halka ayrı bir köktür; uyarı sırasında ölen veya silinen düşman onu yetim bırakmasın.
            if (uyariHalkasi != null) Destroy(uyariHalkasi);
        }

        public void KosuBitti()
        {
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
            _parlamaKare = 0;
            Parlama(0f);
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
            if (_parlamaKare > 0)
            {
                _parlamaKare--;
                if (_parlamaKare <= 0) Parlama(0f);
            }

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

            transform.position = yeniKonum;
            if (d.BakinisYon.UzunlukKare > 1e-4f)
            {
                Vector3 y = new Vector3(d.BakinisYon.X, 0f, d.BakinisYon.Y).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(y, Vector3.up), 1f - Mathf.Exp(-12f * dt));
            }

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

            if (uyariHalkasi != null)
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
            // 35 ms yerel tutma yalnız Mira + silahta uygulanır; hedef dondurulmaz.
            if (animator != null && animator.isActiveAndEnabled && animator.HasState(0, HitHash))
            {
                animator.Play(HitHash, 0, 0f);
            }

            _parlamaKare = 3;
            Parlama(1f);

            transform.DOKill(true);
            transform.localScale = temelOlcek;
            transform.DOPunchScale(new Vector3(temelOlcek.x * 0.16f, -temelOlcek.y * 0.14f, temelOlcek.z * 0.16f), 0.14f, 6, 0.6f);
        }

        private void Parlama(float miktar)
        {
            if (rendererlar == null) return;
            if (_mpb == null) _mpb = new MaterialPropertyBlock();
            _mpb.SetColor(EmissionColorId, miktar > 0.5f ? LdrVurusParlamasi : Color.black);
            for (int i = 0; i < rendererlar.Length; i++)
            {
                if (rendererlar[i] != null) rendererlar[i].SetPropertyBlock(_mpb);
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

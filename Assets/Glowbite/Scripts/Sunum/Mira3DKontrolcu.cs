using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class Mira3DKontrolcu : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private GameObject igneTufegiObjesi;
        [SerializeField] private GameObject kokCekiciObjesi;
        [SerializeField] private Transform namluNoktasi;
        [SerializeField] private Transform fenerIsikNoktasi;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int LanternPosId = Shader.PropertyToID("_LanternWorldPos");

        private Vector3 _yon = Vector3.forward;

        public Vector3 NamluKonumu()
        {
            if (namluNoktasi != null) return namluNoktasi.position;
            return transform.position + _yon * 0.9f + Vector3.up * 0.95f;
        }

        public void SilahDegistir(SilahTuru tur, bool efektli = false)
        {
            if (igneTufegiObjesi != null) igneTufegiObjesi.SetActive(tur == SilahTuru.IgneTufegi);
            if (kokCekiciObjesi != null) kokCekiciObjesi.SetActive(tur == SilahTuru.KokCekici);

            if (efektli)
            {
                transform.DOKill();
                transform.localScale = Vector3.one * 0.92f;
                transform.DOScale(1f, 0.22f).SetEase(Ease.OutBack);
                transform.DORotate(new Vector3(0f, transform.eulerAngles.y + 360f, 0f), 0.38f, RotateMode.FastBeyond360).SetEase(Ease.OutCubic);
            }
        }

        public void SaldiriTetikle()
        {
            if (animator != null && animator.isActiveAndEnabled)
            {
                animator.SetTrigger(AttackHash);
            }
        }

        public void HasarTepkisi()
        {
            transform.DOKill(true);
            transform.DOPunchScale(new Vector3(0.18f, -0.14f, 0.18f), 0.16f, 6, 0.5f);
        }

        public void Guncelle(SimVektor2 konum, SimVektor2 hiz, SimVektor2 bakis, float dt)
        {
            transform.position = new Vector3(konum.X, 0f, konum.Y);

            if (bakinisCheck(bakis))
            {
                Vector3 h = new Vector3(bakis.X, 0f, bakis.Y).normalized;
                _yon = Vector3.Slerp(_yon, h, 1f - Mathf.Exp(-16f * dt));
                transform.rotation = Quaternion.LookRotation(_yon, Vector3.up);
            }

            if (animator != null && animator.isActiveAndEnabled)
            {
                float hizOran = Mathf.Clamp01(hiz.Uzunluk / 4.6f);
                animator.SetFloat(SpeedHash, hizOran, 0.08f, dt);
            }

            Vector3 fp = fenerIsikNoktasi != null ? fenerIsikNoktasi.position : transform.position + Vector3.up * 1.1f;
            Shader.SetGlobalVector(LanternPosId, new Vector4(fp.x, fp.y, fp.z, 1f));
        }

        private static bool bakinisCheck(SimVektor2 v) => v.UzunlukKare > 0.0004f;
    }
}


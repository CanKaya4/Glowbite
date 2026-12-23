using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class Mira3DKontrolcu : MonoBehaviour
    {
        [SerializeField] private Animator animator;
        [SerializeField] private Transform modelKoku;
        [SerializeField] private Transform hammerBone;
        [SerializeField] private Transform pirpirBone;
        [SerializeField] private GameObject igneTufegiObjesi;
        [SerializeField] private GameObject kokCekiciObjesi;
        [SerializeField] private Transform namluNoktasi;
        [SerializeField] private Transform fenerIsikNoktasi;
        [SerializeField] private Transform temasGolgesi;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int HammerHash = Animator.StringToHash("Hammer");
        private static readonly int TwinStrikeHash = Animator.StringToHash("TwinStrike");
        private static readonly int ShootHash = Animator.StringToHash("Shoot");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int VictoryHash = Animator.StringToHash("Victory");
        private static readonly int DownHash = Animator.StringToHash("Down");
        private static readonly int LanternPosId = Shader.PropertyToID("_LanternWorldPos");

        public const float IdleSuresi = 3.60f;
        public const float WalkSuresi = 0.84f;
        public const float RunSuresi = 0.60f;
        public const float HammerSuresi = 0.59f;
        public const float TwinStrikeSuresi = 0.80f;
        public const float ShootSuresi = 0.40f;
        public const float HitSuresi = 0.35f;
        public const float VictorySuresi = 1.60f;
        public const float DownSuresi = 1.10f;
        public const float CekicTutmaBitisSn = 0.215f;

        private Vector3 _yon = Vector3.forward;
        private bool _aktifCekicIkiz;

        public Animator Animator => animator;
        public Transform ModelKoku => modelKoku;
        public Transform HammerBone => hammerBone;
        public Transform PirpirBone => pirpirBone;

        public Vector3 NamluKonumu()
        {
            if (namluNoktasi != null) return namluNoktasi.position;
            return transform.position + _yon * 0.9f + Vector3.up * 0.95f;
        }

        public Vector3 CekicBasiKonumu()
        {
            if (hammerBone != null) return hammerBone.position;
            return transform.position + _yon * 1.15f + Vector3.up * 0.65f;
        }

        public Vector3 PirpirKonumu()
        {
            if (pirpirBone != null) return pirpirBone.position;
            return transform.position + Vector3.up * 1.85f + transform.right * 0.75f;
        }

        private GameObject _tohumYayi;

        /// <summary>ModelYuvalari'ndaki Tohum Yayı modelini İğne Tüfeği'nin elindeki yere takar. Boş yuva: tüfek yer tutucudur.</summary>
        public void TohumYayiModeli(GameObject prefab)
        {
            if (prefab == null || _tohumYayi != null || igneTufegiObjesi == null) return;
            Transform t = igneTufegiObjesi.transform;
            _tohumYayi = Instantiate(prefab, t.parent, false);
            _tohumYayi.transform.SetLocalPositionAndRotation(t.localPosition, t.localRotation);
            _tohumYayi.SetActive(false);
        }

        public void SilahDegistir(SilahTuru tur, bool efektli = false)
        {
            bool yay = tur == SilahTuru.TohumYayi;
            if (_tohumYayi != null) _tohumYayi.SetActive(yay);
            if (igneTufegiObjesi != null) igneTufegiObjesi.SetActive(tur == SilahTuru.IgneTufegi || (yay && _tohumYayi == null));
            if (kokCekiciObjesi != null) kokCekiciObjesi.SetActive(tur == SilahTuru.KokCekici);

            if (efektli)
            {
                Transform hedef = modelKoku != null ? modelKoku : transform;
                hedef.DOKill();
                hedef.localScale = Vector3.one * 0.92f;
                hedef.DOScale(1f, 0.22f).SetEase(Ease.OutBack);
                if (hedef == transform)
                {
                    transform.DORotate(new Vector3(0f, transform.eulerAngles.y + 360f, 0f), 0.38f, RotateMode.FastBeyond360).SetEase(Ease.OutCubic);
                }
            }
        }

        public void SaldiriTetikle()
        {
            CekicBaslat(false);
        }

        public void CekicBaslat(bool ikizDarbe)
        {
            _aktifCekicIkiz = ikizDarbe;
            KlipOynat(ikizDarbe ? TwinStrikeHash : HammerHash, 0f);
        }

        public void CekicTemasSonucu(bool isabetEtti)
        {
            // İsabet ettiğinde klip içinde gömülü 180–215 ms (35 ms) yerel tutma korunur.
            // Animator.speed veya Time.timeScale değiştirilmez.
            if (isabetEtti) return;

            if (animator == null || !animator.isActiveAndEnabled) return;
            float klipSuresi = _aktifCekicIkiz ? TwinStrikeSuresi : HammerSuresi;
            int hash = _aktifCekicIkiz ? TwinStrikeHash : HammerHash;
            float norm = Mathf.Clamp01(CekicTutmaBitisSn / klipSuresi);
            animator.Play(hash, 0, norm);
            animator.Update(0f);
        }

        public void AtesTepkisi()
        {
            KlipOynat(ShootHash, 0f);
        }

        public void HasarTepkisi()
        {
            KlipOynat(HitHash, 0f);
            Transform hedef = modelKoku != null ? modelKoku : transform;
            hedef.DOKill(true);
            hedef.DOPunchScale(new Vector3(0.14f, -0.10f, 0.14f), 0.16f, 5, 0.5f);
        }

        public void ZaferTepkisi()
        {
            Dur();
            KlipOynat(VictoryHash, 0f);
        }

        public void DusmeTepkisi()
        {
            Dur();
            KlipOynat(DownHash, 0f);
        }

        /// <summary>Yürüme/koşu karışımını keser; simülasyon durduğunda yerinde koşmasın.</summary>
        public void Dur()
        {
            if (animator != null && animator.isActiveAndEnabled) animator.SetFloat(SpeedHash, 0f);
        }

        /// <summary>Yeni koşu: düşme/zafer pozundan çıkar.</summary>
        public void Sifirla()
        {
            Transform hedef = modelKoku != null ? modelKoku : transform;
            hedef.DOKill(true);
            _yon = Vector3.forward;
            _aktifCekicIkiz = false;
            if (animator != null && animator.isActiveAndEnabled)
            {
                animator.Rebind();
                animator.Update(0f);
            }
        }

        public void PozOrnekle(string klipAdi, float saniye)
        {
            if (animator == null || string.IsNullOrEmpty(klipAdi)) return;
            float sure = KlipSuresiBul(klipAdi);
            float norm = sure > 0.0001f ? Mathf.Clamp01(saniye / sure) : 0f;
            animator.Play(klipAdi, 0, norm);
            animator.Update(0f);
        }

        public void Guncelle(SimVektor2 konum, SimVektor2 hiz, SimVektor2 bakis, float dt)
        {
            transform.position = new Vector3(konum.X, 0f, konum.Y);

            if (BakisGecerli(bakis))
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

            if (temasGolgesi != null)
            {
                Vector3 gp = transform.position;
                gp.y = 0.02f;
                temasGolgesi.position = gp;
            }

            Vector3 fp = fenerIsikNoktasi != null ? fenerIsikNoktasi.position : transform.position + Vector3.up * 1.1f;
            Shader.SetGlobalVector(LanternPosId, new Vector4(fp.x, fp.y, fp.z, 1f));
        }

        private void KlipOynat(int hash, float normalizedZaman)
        {
            if (animator == null || !animator.isActiveAndEnabled) return;
            if (animator.HasState(0, hash))
            {
                animator.Play(hash, 0, normalizedZaman);
            }
        }

        private float KlipSuresiBul(string klipAdi)
        {
            if (animator != null && animator.runtimeAnimatorController != null)
            {
                AnimationClip[] klipler = animator.runtimeAnimatorController.animationClips;
                for (int i = 0; i < klipler.Length; i++)
                {
                    if (klipler[i] != null && klipler[i].name == klipAdi)
                    {
                        return klipler[i].length;
                    }
                }
            }

            switch (klipAdi)
            {
                case "Idle": return IdleSuresi;
                case "Walk": return WalkSuresi;
                case "Run": return RunSuresi;
                case "Hammer": return HammerSuresi;
                case "TwinStrike": return TwinStrikeSuresi;
                case "Shoot": return ShootSuresi;
                case "Hit": return HitSuresi;
                case "Victory": return VictorySuresi;
                case "Down": return DownSuresi;
                default: return 1.0f;
            }
        }

        private static bool BakisGecerli(SimVektor2 v) => v.UzunlukKare > 0.0004f;
    }
}

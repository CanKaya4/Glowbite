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
        private static readonly int LocomotionHash = Animator.StringToHash("Locomotion");
        private static readonly int BosHash = Animator.StringToHash("Bos");
        private static readonly int YonHash = Animator.StringToHash("KosuYonu");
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

        // Hareket yayı: gövde hıza doğru eğilir, durunca hafifçe taşıp doğrulur.
        private const float EgimDerece = 9f, EgimSertlik = 150f, EgimSonum = 14f;
        // Savurma pozları: x saniye, y omurga dönüşü, z öne eğim, w ileri atılma.
        // 180–215 ms arası sabittir: yerel tutma penceresi. İkinci savurma temastan 250 ms sonradır.
        private static readonly Vector4[] TekSavurma =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.12f, 26f, -9f, -0.05f), new Vector4(0.18f, -34f, 15f, 0.16f),
            new Vector4(0.215f, -34f, 15f, 0.16f), new Vector4(0.48f, 0f, 0f, 0f)
        };
        private static readonly Vector4[] IkizSavurma =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.12f, 26f, -9f, -0.05f), new Vector4(0.18f, -34f, 15f, 0.16f),
            new Vector4(0.215f, -34f, 15f, 0.16f), new Vector4(0.37f, -40f, -7f, 0f), new Vector4(0.43f, 34f, 15f, 0.16f),
            new Vector4(0.465f, 34f, 15f, 0.16f), new Vector4(0.72f, 0f, 0f, 0f)
        };
        private const float GeriTepmeSuresi = 0.2f, SarsilmaSuresi = 0.3f;

        private int _ustKatman = -1;
        private bool _katmanArandi, _yonVar;
        private Transform _kalca, _omurga;
        private Quaternion _govdeDonus = Quaternion.identity;
        private Vector3 _govdeKonum;
        private Vector2 _egim, _egimHiz;
        private float _bacakAcisi, _kosuYonu = 1f;
        private float _savurma = -1f, _tepme = -1f, _sarsilma = -1f;
        private bool _hareketli;

        private Vector3 _yon = Vector3.forward;
        private bool _aktifCekicIkiz;

        private void Awake()
        {
            if (modelKoku != null)
            {
                _govdeDonus = modelKoku.localRotation;
                _govdeKonum = modelKoku.localPosition;
            }
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Hips") _kalca = t;
                else if (t.name == "Spine") _omurga = t;
            }
        }

        // Üst gövde katmanı: saldırırken bacaklar yürümeye devam eder.
        private int UstKatman()
        {
            if (_katmanArandi || animator == null || !animator.isActiveAndEnabled) return _ustKatman;
            _katmanArandi = true;
            _ustKatman = animator.GetLayerIndex("UstGovde");
            foreach (AnimatorControllerParameter p in animator.parameters) if (p.nameHash == YonHash) _yonVar = true;
            return _ustKatman;
        }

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
            _savurma = 0f;
            SaldiriKlibi(ikizDarbe ? TwinStrikeHash : HammerHash);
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
            _savurma = Mathf.Max(_savurma, CekicTutmaBitisSn);
            // Yürürken yalnız üst gövde saldırır; taban katman koşuda kalır.
            if (UstKatman() >= 0) animator.Play(hash, _ustKatman, norm);
            if (_ustKatman < 0 || animator.GetCurrentAnimatorStateInfo(0).shortNameHash == hash) animator.Play(hash, 0, norm);
            animator.Update(0f);
        }

        public void AtesTepkisi()
        {
            _tepme = 0f;
            SaldiriKlibi(ShootHash);
        }

        public void HasarTepkisi()
        {
            _sarsilma = 0f;
            SaldiriKlibi(HitHash);
            Transform hedef = modelKoku != null ? modelKoku : transform;
            hedef.DOKill(true);
            hedef.DOPunchScale(new Vector3(0.14f, -0.10f, 0.14f), 0.16f, 5, 0.5f);
        }

        public void ZaferTepkisi()
        {
            Dur();
            UstBirak();
            KlipOynat(VictoryHash, 0f);
        }

        public void DusmeTepkisi()
        {
            Dur();
            UstBirak();
            KlipOynat(DownHash, 0f);
        }

        /// <summary>Yürüme/koşu karışımını keser; simülasyon durduğunda yerinde koşmasın.</summary>
        public void Dur()
        {
            if (animator != null && animator.isActiveAndEnabled) animator.SetFloat(SpeedHash, 0f);
            _hareketli = false;
            _hizHedef = Vector2.zero;
        }

        /// <summary>Yeni koşu: düşme/zafer pozundan çıkar.</summary>
        public void Sifirla()
        {
            Transform hedef = modelKoku != null ? modelKoku : transform;
            hedef.DOKill(true);
            _yon = Vector3.forward;
            _aktifCekicIkiz = false;
            _egim = _egimHiz = _hizHedef = Vector2.zero;
            _bacakAcisi = 0f;
            _kosuYonu = 1f;
            _savurma = _tepme = _sarsilma = -1f;
            _hareketli = false;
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
                BacakYonu(hiz, dt);

                bool hareketli = hizOran > 0.12f;
                // Yerinde başlayan savurma sürerken yürünürse bacaklar hemen koşuya geçer: ayak kaymaz.
                if (hareketli && !_hareketli && UstKatman() >= 0 && animator.GetCurrentAnimatorStateInfo(0).shortNameHash != LocomotionHash)
                    animator.CrossFadeInFixedTime(LocomotionHash, 0.08f, 0);
                _hareketli = hareketli;
            }
            _hizHedef = new Vector2(hiz.X, hiz.Y) / 4.6f;

            if (temasGolgesi != null)
            {
                Vector3 gp = transform.position;
                gp.y = 0.02f;
                temasGolgesi.position = gp;
            }

            Vector3 fp = fenerIsikNoktasi != null ? fenerIsikNoktasi.position : transform.position + Vector3.up * 1.1f;
            Shader.SetGlobalVector(LanternPosId, new Vector4(fp.x, fp.y, fp.z, 1f));
        }

        private Vector2 _hizHedef;

        // Mira hedefe bakarken başka yöne koşabilir: kalça koşu yönüne döner, geri geri giderken adım ters oynar.
        private void BacakYonu(SimVektor2 hiz, float dt)
        {
            float hedef = 0f;
            if (hiz.UzunlukKare > 0.3f)
            {
                float fark = Vector3.SignedAngle(_yon, new Vector3(hiz.X, 0f, hiz.Y), Vector3.up);
                // Sınırda titremesin diye geri yürüyüşe giriş ve çıkış eşiği farklıdır.
                float esik = _kosuYonu < 0f ? 95f : 115f;
                _kosuYonu = Mathf.Abs(fark) > esik ? -1f : 1f;
                hedef = _kosuYonu < 0f ? fark - Mathf.Sign(fark) * 180f : fark;
                hedef = Mathf.Clamp(hedef, -80f, 80f);
            }
            _bacakAcisi = Mathf.Lerp(_bacakAcisi, hedef, 1f - Mathf.Exp(-14f * dt));
            UstKatman();
            if (_yonVar) animator.SetFloat(YonHash, _kosuYonu);
        }

        // Kemikler Animator'dan sonra, yalnız sunumda döndürülür; simülasyon konumu ve yönü değişmez.
        private void LateUpdate()
        {
            float dt = Mathf.Min(Time.deltaTime, 0.033f);
            if (modelKoku == null) return;

            _egimHiz += ((_hizHedef - _egim) * EgimSertlik - _egimHiz * EgimSonum) * dt;
            _egim += _egimHiz * dt;
            Vector4[] poz = _aktifCekicIkiz ? IkizSavurma : TekSavurma;
            Vector4 savurma = _savurma >= 0f ? Ornekle(poz, _savurma) : Vector4.zero;
            Vector3 eksen = new Vector3(_egim.y, 0f, -_egim.x);
            Quaternion yatma = Quaternion.AngleAxis(Mathf.Min(eksen.magnitude, 1.3f) * EgimDerece, eksen.sqrMagnitude > 1e-6f ? eksen.normalized : Vector3.right);
            modelKoku.rotation = yatma * transform.rotation * _govdeDonus;
            modelKoku.localPosition = _govdeKonum + Vector3.forward * savurma.w;

            KemikleriDondur(savurma.y, savurma.z);
            Ilerlet(ref _savurma, dt, poz[poz.Length - 1].x);
            Ilerlet(ref _tepme, dt, GeriTepmeSuresi);
            Ilerlet(ref _sarsilma, dt, SarsilmaSuresi);
        }

        private void KemikleriDondur(float donus, float egim)
        {
            if (_kalca == null || _omurga == null) return;
            Quaternion ust = _omurga.rotation;
            if (Mathf.Abs(_bacakAcisi) > 0.1f) _kalca.rotation = Quaternion.AngleAxis(_bacakAcisi, Vector3.up) * _kalca.rotation;

            if (_tepme >= 0f) egim -= 10f * Sonum(_tepme / GeriTepmeSuresi);
            if (_sarsilma >= 0f) egim -= 14f * Sonum(_sarsilma / SarsilmaSuresi);
            // Omurga bacak dönüşünden etkilenmez: silah hedefe bakmayı sürdürür.
            _omurga.rotation = Quaternion.AngleAxis(donus, Vector3.up) * Quaternion.AngleAxis(egim, transform.right) * ust;
        }

        private static Vector4 Ornekle(Vector4[] poz, float t)
        {
            for (int i = 1; i < poz.Length; i++)
            {
                if (t > poz[i].x) continue;
                return Vector4.Lerp(poz[i - 1], poz[i], Yumusat((t - poz[i - 1].x) / (poz[i].x - poz[i - 1].x)));
            }
            return poz[poz.Length - 1];
        }

        private static float Yumusat(float u) => Mathf.SmoothStep(0f, 1f, u);
        // Anında tepe, yumuşak sönüş.
        private static float Sonum(float u) => u < 0.18f ? u / 0.18f : (1f - Yumusat((u - 0.18f) / 0.82f));

        private static void Ilerlet(ref float t, float dt, float sure)
        {
            if (t < 0f) return;
            t += dt;
            if (t >= sure) t = -1f;
        }

        private void SaldiriKlibi(int hash)
        {
            if (animator == null || !animator.isActiveAndEnabled) return;
            int ust = UstKatman();
            if (ust < 0) { KlipOynat(hash, 0f); return; }
            if (animator.HasState(ust, hash)) animator.Play(hash, ust, 0f);
            if (!_hareketli) KlipOynat(hash, 0f);
        }

        private void UstBirak()
        {
            _savurma = _tepme = _sarsilma = -1f;
            if (animator != null && animator.isActiveAndEnabled && UstKatman() >= 0) animator.Play(BosHash, _ustKatman, 0f);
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

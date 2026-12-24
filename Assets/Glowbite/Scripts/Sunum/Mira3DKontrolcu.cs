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

        [Header("Akıcı hareket (0: kapalı, gövde simülasyona kilitli)")]
        [Tooltip("Kalkış ve duruşta gövdenin simülasyon noktasına yetişme süresi. Vuruş yeri değişmez.")]
        [SerializeField, Range(0f, 0.1f)] private float ivmeSuresi;

        [Header("Sınıf karakterleri (boş: tek gövdeli Mira)")]
        [Tooltip("Her sınıfın kendi gövdesi, silahı ve animatörü. Doluysa eski gövde ve torna silahlar çizilmez, Pırpır kalır.")]
        [SerializeField] private KahramanGorunumu[] kahramanlar = System.Array.Empty<KahramanGorunumu>();
        [SerializeField] private Renderer[] eskiGovde = System.Array.Empty<Renderer>();

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int HammerHash = Animator.StringToHash("Hammer");
        private static readonly int TwinStrikeHash = Animator.StringToHash("TwinStrike");
        private static readonly int ShootHash = Animator.StringToHash("Shoot");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int VictoryHash = Animator.StringToHash("Victory");
        private static readonly int DownHash = Animator.StringToHash("Down");
        private static readonly int LocomotionHash = Animator.StringToHash("Locomotion");
        private static readonly int ShootSolHash = Animator.StringToHash("ShootSol");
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

        // Kök yalnız Y ekseninde, en kısa açıdan döner. Eğilme ve savurma ayrı görsel pivotta her karede sıfırdan yazılır.
        private const float NisanDonusHizi = 1080f, YuruyusDonusHizi = 720f;
        // Çekilirken iki vuruş arasında yüz düşmanda kalır; her vuruşta 180 derece gidip gelmez.
        private const float NisanBekletme = 0.7f;
        private const float EgimDerece = 5f, EnCokEgim = 8f, EgimHizi = 14f, KalcaSiniri = 40f;
        // Savurma pozları: x saniye, y gövde dönüşü, z öne eğim, w ileri atılma.
        // 180–215 ms arası sabittir: yerel tutma penceresi. İkinci savurma temastan 250 ms sonradır.
        private static readonly Vector4[] TekSavurma =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.12f, 16f, -5f, -0.05f), new Vector4(0.18f, -20f, 8f, 0.16f),
            new Vector4(0.215f, -20f, 8f, 0.16f), new Vector4(0.48f, 0f, 0f, 0f)
        };
        private static readonly Vector4[] IkizSavurma =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.12f, 16f, -5f, -0.05f), new Vector4(0.18f, -20f, 8f, 0.16f),
            new Vector4(0.215f, -20f, 8f, 0.16f), new Vector4(0.37f, -22f, -4f, 0f), new Vector4(0.43f, 20f, 8f, 0.16f),
            new Vector4(0.465f, 20f, 8f, 0.16f), new Vector4(0.72f, 0f, 0f, 0f)
        };
        // Yumruk vuruşu olay anındadır: poz ilk 50 ms'de temasa varır. Sağ, sol, sonra bütün gövdeyle ağır darbe.
        private static readonly Vector4[] SagYumruk =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.05f, -24f, 6f, 0.20f), new Vector4(0.10f, -24f, 6f, 0.20f), new Vector4(0.26f, 0f, 0f, 0f)
        };
        private static readonly Vector4[] SolYumruk =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.05f, 24f, 6f, 0.20f), new Vector4(0.10f, 24f, 6f, 0.20f), new Vector4(0.26f, 0f, 0f, 0f)
        };
        private static readonly Vector4[] AgirYumruk =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.05f, -34f, 9f, 0.36f), new Vector4(0.13f, -34f, 9f, 0.36f), new Vector4(0.32f, 0f, 0f, 0f)
        };
        private static readonly Vector4[] HucumPozu =
        {
            new Vector4(0f, 0f, 0f, 0f), new Vector4(0.04f, -14f, 8f, 0.22f), new Vector4(0.24f, -14f, 8f, 0.22f), new Vector4(0.44f, 0f, 0f, 0f)
        };
        private const float GeriTepmeSuresi = 0.2f, SarsilmaSuresi = 0.3f;

        private int _ustKatman = -1;
        private bool _katmanArandi, _yonVar;
        private Transform _kalca, _omurga;
        private Transform _pivot;
        private Vector2 _egim;
        private float _aci, _hedefAci, _sonDonusIsareti = 1f, _nisanBekle;
        private bool _arkayaDonuyor;
        private Quaternion _kalcaHam, _kalcaYazilan, _omurgaHam, _omurgaYazilan;
        private float _bacakAcisi, _kosuYonu = 1f;
        private float _savurma = -1f, _tepme = -1f, _sarsilma = -1f;
        private bool _hareketli;

        private const float EnCokKayma = 0.22f, AkiciEnCokEgim = 12f, IvmeEgimi = 7f, DonusYatma = 5f;
        private const float AdimZiplama = 0.035f, AdimYalpa = 1.7f, AdimSikligi = 2.35f;
        private Vector3 _hizi, _simHiz;
        private Vector2 _ivmeEgim;
        private float _donusYatma, _oncekiAci, _adim, _tutma;
        private Quaternion _golgeHam = Quaternion.identity;
        private bool Akici => ivmeSuresi > 0f;

        // Keskin gövde (KeskinAyarla): kök simülasyona kilitlidir, yalnız yatma yumuşar.
        // Ayak hızı kliplerden ölçüldü: 1x oynarken Walk 1,25 ve Run 3,1 birim/sn yol alır.
        private float _walkAyakHizi = 1.25f, _runAyakHizi = 3.1f, _solBasisFazi = 0.185f;
        // Sınıf karakterlerinin klipleri gövdeyi zaten döndürür; pivotun payı yarıya iner.
        private const float KahramanSavurma = 0.5f;
        private KahramanGorunumu _kahraman;
        private const float KeskinKalcaSiniri = 60f, KeskinTepmeGeri = 0.075f, KeskinTepmeEgim = 7.5f, KeskinTepmeSuresi = 0.17f;
        private const float VurguSuresi = 0.09f, VurguGucu = 0.30f, YanipSonme = 0.13f;
        private static readonly int HitFlashId = Shader.PropertyToID("_HitFlash");
        private static readonly int HitRenkId = Shader.PropertyToID("_HitRenk");
        private static readonly Color DarbeRengi = new Color(1.25f, 0.40f, 0.34f);
        private bool _keskin, _blokDolu;
        private float _vurgu, _koruma, _korumaToplam, _oncekiFaz;
        private Color _vurguRengi = new Color(1.5f, 1.15f, 0.55f);
        private Renderer[] _govde;
        private MaterialPropertyBlock _blok;
        private Transform _ayakSol, _ayakSag;

        /// <summary>Koşarken ayak yere bastı: yer ve gidiş yönü.</summary>
        public event System.Action<Vector3, Vector3> AyakBasti;

        /// <summary>Anlık kalkış/duruş, gerçek hıza oturan adım, güçlü geri tepme ve gövde vurgusu.</summary>
        public void KeskinAyarla(bool acik)
        {
            _keskin = acik;
            if (_silahlar != null) _silahlar.Keskin = acik;
        }

        /// <summary>Darbe sonrası dokunulmazlık: süre boyunca gövde yanıp söner.</summary>
        public void DokunulmazlikGoster(float kalan)
        {
            if (kalan > _koruma + 0.05f) _korumaToplam = kalan;
            _koruma = kalan;
        }

        // Çalıda gövde yapraklara çömelir ve koyu bir silüete iner; oyuncu yerini yine seçer.
        private const float GizliCokme = 0.46f, GizliKoyu = 0.86f, GizliHizi = 6f;
        private static readonly Color GizliRenk = new Color(0.030f, 0.075f, 0.070f);
        private bool _gizli;
        private float _gizlilik, _isikSiddet;
        private Light _isik;

        public void GizlilikAyarla(bool gizli) => _gizli = gizli;

        private void GizlilikIlerlet(float dt)
        {
            float hedef = _gizli ? 1f : 0f;
            if (Mathf.Approximately(_gizlilik, hedef)) return;
            _gizlilik = Mathf.MoveTowards(_gizlilik, hedef, GizliHizi * dt);
            if (_isik != null) _isik.intensity = _isikSiddet * (1f - _gizlilik);
        }

        private Vector3 _yon = Vector3.forward;
        private bool _aktifCekicIkiz;
        private Vector4[] _poz = TekSavurma;
        private MiraSilahGorunumu _silahlar;

        /// <summary>Eğilme ve savurmanın uygulandığı görsel pivot; dinlenirken yerel dönüşü tam olarak identity'dir.</summary>
        public Transform GorselPivot => _pivot;

        private void Awake()
        {
            PivotKur();
            _isik = GetComponentInChildren<Light>(true);
            if (_isik != null) _isikSiddet = _isik.intensity;
            if (temasGolgesi != null) _golgeHam = Quaternion.Inverse(transform.rotation) * temasGolgesi.rotation;
            Transform solEl = null, sagEl = null;
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name == "Hand.L") solEl = t;
                else if (t.name == "Hand.R") sagEl = t;
                else if (t.name == "Foot.L") _ayakSol = t;
                else if (t.name == "Foot.R") _ayakSag = t;
                if (t.name == "Hips") _kalca = t;
                else if (t.name == "Spine") _omurga = t;
            }
            if (kahramanlar.Length > 0)
            {
                foreach (Renderer r in eskiGovde) if (r != null) r.enabled = false;
                KahramanSec(OyuncuProfili.SeciliSilah);
            }
            else if (TryGetComponent(out _silahlar))
            {
                _silahlar.Kur(solEl, sagEl);
                _silahlar.Keskin = _keskin;
            }
        }

        // Model, kökün altındaki boş pivota taşınır: Animator modeli, kök yönü, pivot eğilmeyi yazar; hiçbiri diğerini ezmez.
        private void PivotKur()
        {
            if (modelKoku == null || modelKoku == transform || _pivot != null) return;
            _pivot = new GameObject("GorselPivot").transform;
            _pivot.SetParent(transform, false);
            modelKoku.SetParent(_pivot, false);
        }

        // Seçilen sınıfın gövdesini açar; animatör, kalça, ayak ve adım ölçüsü onunkine geçer.
        private void KahramanSec(SilahTuru tur)
        {
            if (tur == SilahTuru.TohumYayi) tur = SilahTuru.IgneTufegi;
            KahramanGorunumu yeni = null;
            foreach (KahramanGorunumu k in kahramanlar) if (k != null && k.Silah == tur) yeni = k;
            if (yeni == null) yeni = kahramanlar[0];
            if (yeni == null || yeni == _kahraman) return;
            foreach (KahramanGorunumu k in kahramanlar) if (k != null) k.gameObject.SetActive(k == yeni);
            _kahraman = yeni;
            if (_pivot != null && yeni.transform.parent != _pivot) yeni.transform.SetParent(_pivot, false);
            animator = yeni.Animator;
            _ustKatman = -1;
            _katmanArandi = _yonVar = false;
            _kalca = yeni.Kalca;
            _omurga = yeni.Omurga;
            _kalcaHam = _kalcaYazilan = _kalca.localRotation;
            _omurgaHam = _omurgaYazilan = _omurga.localRotation;
            _ayakSol = yeni.AyakSol;
            _ayakSag = yeni.AyakSag;
            _walkAyakHizi = yeni.WalkAyakHizi;
            _runAyakHizi = yeni.RunAyakHizi;
            _solBasisFazi = yeni.SolBasisFazi;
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
            if (_kahraman != null && _kahraman.Uc != null) return _kahraman.Uc.position;
            if (_silahlar != null && _silahlar.UcKonumu(out Vector3 uc)) return uc;
            return transform.position + _yon * 0.9f + Vector3.up * 0.95f;
        }

        public Vector3 CekicBasiKonumu()
        {
            if (_kahraman != null && _kahraman.Uc != null) return _kahraman.Uc.position;
            if (hammerBone != null) return hammerBone.position;
            return transform.position + _yon * 1.15f + Vector3.up * 0.65f;
        }

        public Vector3 OmuzKonumu() => transform.position + Vector3.up * 1.15f;

        /// <summary>Evrim sonrası silahta ve omuz çevresinde zarif yol rengi vurgusu.</summary>
        public void EvrimVurgusuAyarla(Color anaRenk, Color haleRenk)
        {
            _vurguRengi = anaRenk;
            _kahraman?.EvrimVurgusuAyarla(anaRenk, true);
        }

        public void EvrimVurgusuTemizle()
        {
            _kahraman?.EvrimVurgusuAyarla(Color.white, false);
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
            if (kokCekiciObjesi != null) kokCekiciObjesi.SetActive(tur == SilahTuru.KokCekici && kahramanlar.Length == 0);
            if (kahramanlar.Length > 0) KahramanSec(tur);
            if (_silahlar != null) _silahlar.Sec(tur);
            _vurguRengi = kahramanlar.Length == 0 && tur == SilahTuru.TohumAsasi || tur == SilahTuru.TohumYayi ? new Color(0.75f, 1.35f, 0.45f)
                : tur == SilahTuru.IsikEldiveni && kahramanlar.Length == 0 ? new Color(0.65f, 1.25f, 1.45f) : new Color(1.5f, 1.15f, 0.55f);

            if (efektli)
            {
                Transform hedef = _pivot != null ? _pivot : transform;
                hedef.DOKill();
                hedef.localScale = Vector3.one * 0.92f;
                hedef.DOScale(1f, 0.22f).SetEase(Ease.OutBack);
            }
        }

        public void SaldiriTetikle()
        {
            CekicBaslat(false);
        }

        public void CekicBaslat(bool ikizDarbe)
        {
            _aktifCekicIkiz = ikizDarbe;
            _poz = ikizDarbe ? IkizSavurma : TekSavurma;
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

        public void AtesTepkisi(bool agir = false)
        {
            _tepme = 0f;
            _tepmeGuc = agir ? 2.1f : 1f;
            _vurgu = 1f;
            if (_silahlar != null) _silahlar.Ates();
            if (_kahraman != null) _kahraman.Ates(agir);
            SaldiriKlibi(ShootHash);
        }

        /// <summary>Işık Eldiveni kombosu: 1 sağ, 2 sol, 3 ağır darbe.</summary>
        public void YumrukBaslat(int adim)
        {
            _poz = adim == 1 ? SagYumruk : adim == 2 ? SolYumruk : AgirYumruk;
            _savurma = 0f;
            _vurgu = adim < 3 ? 0.6f : 1f;
            if (_silahlar != null) _silahlar.Yumruk(adim);
            if (_kahraman != null) _kahraman.Yumruk(adim);
            if (adim < 3) SaldiriKlibi(_kahraman != null && adim == 2 ? ShootSolHash : ShootHash);
            // Çekiç klibinin savuruş anından girilir: hazırlık kısmı komboyu geciktirmez.
            else SaldiriKlibi(HammerHash, 0.12f / HammerSuresi);
        }

        private const float TamTurSuresi = 0.26f;
        private float _tepmeGuc = 1f, _tamTur = -1f;

        /// <summary>Kıran Savurma: gövde baltayla birlikte bir tam tur döner. Kural yönü ve fener değişmez.</summary>
        public void TamTurBaslat() => _tamTur = OyuncuProfili.AzHareket ? -1f : 0f;

        public void HucumTepkisi()
        {
            _poz = HucumPozu;
            _savurma = 0f;
            if (_silahlar != null) _silahlar.Yumruk(3);
            if (_kahraman != null) _kahraman.Yumruk(3);
            SaldiriKlibi(ShootHash);
        }

        /// <summary>Kök Sarsıntısı: çekiç yere iner.</summary>
        public void SarsintiTepkisi()
        {
            _aktifCekicIkiz = false;
            _poz = TekSavurma;
            _savurma = 0.12f;
            SaldiriKlibi(HammerHash, 0.12f / HammerSuresi);
        }

        public void HasarTepkisi()
        {
            _sarsilma = 0f;
            SaldiriKlibi(HitHash);
            Transform hedef = _pivot != null ? _pivot : transform;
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
            Transform hedef = _pivot != null ? _pivot : transform;
            hedef.DOKill(true);
            _yon = Vector3.forward;
            _aktifCekicIkiz = false;
            _poz = TekSavurma;
            _egim = _hizHedef = Vector2.zero;
            _aci = _hedefAci = _nisanBekle = 0f;
            transform.rotation = Quaternion.identity;
            if (_pivot != null) _pivot.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            _bacakAcisi = 0f;
            _kosuYonu = 1f;
            _savurma = _tepme = _sarsilma = _tamTur = -1f;
            _hizi = _simHiz = Vector3.zero;
            _ivmeEgim = Vector2.zero;
            _donusYatma = _oncekiAci = _adim = 0f;
            if (_tutma > 0f && animator != null) animator.speed = 1f;
            _tutma = 0f;
            _vurgu = _koruma = 0f;
            _hareketli = false;
            EvrimVurgusuTemizle();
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

        /// <summary>Yaylı mantarla uçarken zeminden yükseklik; yerdeyken 0.</summary>
        public float UcusYuksekligi { get; set; }

        public void Guncelle(SimVektor2 konum, SimVektor2 hiz, SimVektor2 bakis, bool nisanda, float dt)
        {
            KonumYaz(ZeminYuksekligi.Yer(konum), hiz, dt);
            // Temas gölgesi yerde kalır: gövde yalnız yukarı kalkar.
            if (UcusYuksekligi > 0f) transform.position += Vector3.up * UcusYuksekligi;
            YonuGuncelle(hiz, bakis, nisanda, dt);

            if (animator != null && animator.isActiveAndEnabled)
            {
                float hizOran = Mathf.Clamp01(hiz.Uzunluk / 4.6f);
                animator.SetFloat(SpeedHash, hizOran, _keskin ? 0.025f : 0.08f, dt);
                BacakYonu(hiz, dt);

                bool hareketli = hizOran > 0.12f;
                // Yerinde başlayan savurma sürerken yürünürse bacaklar hemen koşuya geçer: ayak kaymaz.
                if (hareketli && !_hareketli && UstKatman() >= 0 && animator.GetCurrentAnimatorStateInfo(0).shortNameHash != LocomotionHash)
                    animator.CrossFadeInFixedTime(LocomotionHash, 0.08f, 0);
                _hareketli = hareketli;
            }
            _hizHedef = Akici ? new Vector2(_hizi.x, _hizi.z) / 4.6f : new Vector2(hiz.X, hiz.Y) / 4.6f;

            if (temasGolgesi != null)
            {
                temasGolgesi.position = ZeminYuksekligi.Oturt(transform.position, ZeminYuksekligi.GolgePayi);
                if (!ZeminYuksekligi.Duz) temasGolgesi.rotation = ZeminYuksekligi.Egim(transform.position.z) * transform.rotation * _golgeHam;
            }

            Vector3 fp = fenerIsikNoktasi != null ? fenerIsikNoktasi.position : transform.position + Vector3.up * 1.1f;
            Shader.SetGlobalVector(LanternPosId, new Vector4(fp.x, fp.y, fp.z, 1f));
        }

        private Vector2 _hizHedef;

        // Kalkış ve duruş yumuşar; gövde simülasyon noktasından en çok EnCokKayma ayrılır.
        private void KonumYaz(Vector3 hedef, SimVektor2 hiz, float dt)
        {
            _simHiz = new Vector3(hiz.X, 0f, hiz.Y);
            if (_keskin)
            {
                // Gövde bir kare bile geride kalmaz; _hizi yalnız yatma ve ivme eğimini besler.
                transform.position = hedef;
                _hizi = dt > 0f ? Vector3.Lerp(_hizi, _simHiz, 1f - Mathf.Exp(-20f * dt)) : _hizi;
                return;
            }
            if (!Akici || dt <= 0f || (hedef - transform.position).sqrMagnitude > 4f)
            {
                transform.position = hedef;
                _hizi = _simHiz;
                return;
            }
            Vector3 p = Vector3.SmoothDamp(transform.position, hedef, ref _hizi, ivmeSuresi, Mathf.Infinity, dt);
            Vector3 fark = p - hedef;
            fark.y = 0f;
            transform.position = ZeminYuksekligi.Oturt(hedef + Vector3.ClampMagnitude(fark, EnCokKayma));
        }

        /// <summary>Kritik ve öldürücü vuruşta yerel duraklama: yalnız Mira'nın pozu ve silahı donar, zaman ve dünya akar.</summary>
        public void Tut(float sure)
        {
            if ((!Akici && !_keskin) || animator == null || !animator.isActiveAndEnabled) return;
            _tutma = Mathf.Max(_tutma, sure);
            _kahraman?.Tut(sure);
            animator.speed = 0f;
        }

        /// <summary>
        /// Atış anı: gövde, namlu okunmadan önce atışın eksenine ve simülasyon noktasına oturur.
        /// Dönüş hızı sınırı burada uygulanmaz; yoksa ok, gövdenin bakmadığı yöne çıkar.
        /// </summary>
        public void AtisKilidi(SimVektor2 konum, SimVektor2 yon)
        {
            if (!BakisGecerli(yon)) return;
            _aci = _hedefAci = Mathf.Atan2(yon.X, yon.Y) * Mathf.Rad2Deg;
            _yon = new Vector3(yon.X, 0f, yon.Y).normalized;
            _nisanBekle = NisanBekletme;
            _arkayaDonuyor = false;
            transform.SetPositionAndRotation(ZeminYuksekligi.Yer(konum) + Vector3.up * Mathf.Max(0f, UcusYuksekligi), Quaternion.AngleAxis(_aci, Vector3.up));
            if (_pivot != null) _pivot.localRotation = Quaternion.identity;
        }

        // Nişandayken hedefe, yürürken gidilen yöne döner; dururken son yönünü korur.
        private void YonuGuncelle(SimVektor2 hiz, SimVektor2 bakis, bool nisanda, float dt)
        {
            if (nisanda) _nisanBekle = NisanBekletme;
            else _nisanBekle = Mathf.Max(0f, _nisanBekle - dt);

            bool yuruyor = hiz.UzunlukKare > 0.3f;
            if (nisanda && BakisGecerli(bakis)) _hedefAci = Mathf.Atan2(bakis.X, bakis.Y) * Mathf.Rad2Deg;
            else if (yuruyor && _nisanBekle <= 0f) _hedefAci = Mathf.Atan2(hiz.X, hiz.Y) * Mathf.Rad2Deg;

            // Akıcı gövde fener konisinden geri kalmaz: hedef düştüyse beklemeden gidilen yöne, büyük açıda daha hızlı döner.
            if (Akici && !nisanda && yuruyor) _hedefAci = Mathf.Atan2(hiz.X, hiz.Y) * Mathf.Rad2Deg;
            float adim = (nisanda ? NisanDonusHizi : YuruyusDonusHizi) * dt;
            float fark = Mathf.DeltaAngle(_aci, _hedefAci);
            if (Akici) adim *= Mathf.Lerp(0.85f, 1.9f, Mathf.InverseLerp(20f, 110f, Mathf.Abs(fark)));
            // Tam arkaya dönüşte iki yan eşittir: önceki dönüşün tersi seçilir ki ardışık dönüşler tura birikmesin.
            if (Mathf.Abs(fark) > 170f)
            {
                if (!_arkayaDonuyor) _sonDonusIsareti = -_sonDonusIsareti;
                _arkayaDonuyor = true;
                float ilk = Mathf.Min(adim, 15f);
                _aci += _sonDonusIsareti * ilk;
                adim -= ilk;
            }
            else
            {
                _arkayaDonuyor = false;
                if (Mathf.Abs(fark) > 1f) _sonDonusIsareti = Mathf.Sign(fark);
            }

            Quaternion simdi = Quaternion.AngleAxis(_aci, Vector3.up);
            Quaternion yeni = Quaternion.RotateTowards(simdi, Quaternion.AngleAxis(_hedefAci, Vector3.up), adim);
            _yon = yeni * Vector3.forward;
            _yon.y = 0f;
            _yon.Normalize();
            _aci = Mathf.Atan2(_yon.x, _yon.z) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.AngleAxis(_aci, Vector3.up);
        }

        // Mira hedefe bakarken başka yöne koşabilir: kalça koşu yönüne döner, geri geri giderken adım ters oynar.
        private void BacakYonu(SimVektor2 hiz, float dt)
        {
            float hedef = 0f, sinir = _keskin ? KeskinKalcaSiniri : KalcaSiniri;
            if (hiz.UzunlukKare > 0.3f)
            {
                float fark = Vector3.SignedAngle(_yon, new Vector3(hiz.X, 0f, hiz.Y), Vector3.up);
                // Sınırda titremesin diye geri yürüyüşe giriş ve çıkış eşiği farklıdır.
                float esik = _kosuYonu < 0f ? 95f : 115f;
                _kosuYonu = Mathf.Abs(fark) > esik ? -1f : 1f;
                hedef = _kosuYonu < 0f ? fark - Mathf.Sign(fark) * 180f : fark;
                hedef = Mathf.Clamp(hedef, -sinir, sinir);
            }
            _bacakAcisi = Mathf.Lerp(_bacakAcisi, hedef, 1f - Mathf.Exp((_keskin ? -22f : -14f) * dt));
            UstKatman();
            if (_yonVar) animator.SetFloat(YonHash, _kosuYonu * (_keskin ? AdimOrani(hiz.Uzunluk) : 1f));
        }

        // KosuYonu oynatma hızıdır: ayak yerde kaldığı sürece gövdeyle aynı yolu almalı, yoksa buzda kayar.
        private float AdimOrani(float hiz)
        {
            if (hiz < 0.2f) return 1f;
            float klip = Mathf.Lerp(_walkAyakHizi, _runAyakHizi, Mathf.InverseLerp(0.5f, 1f, hiz / 4.6f));
            return Mathf.Clamp(hiz / klip, 0.6f, 1.9f);
        }

        // Adım fazı doğrudan klipten okunur: yaylanma ve toz, görünen ayakla aynı karededir.
        private bool KlipFazi(out float faz)
        {
            faz = 0f;
            if (!_keskin || !_hareketli || animator == null || !animator.isActiveAndEnabled) return false;
            AnimatorStateInfo d = animator.GetCurrentAnimatorStateInfo(0);
            if (d.shortNameHash != LocomotionHash) return false;
            faz = Mathf.Repeat(d.normalizedTime - _solBasisFazi, 1f);
            return true;
        }

        private void AyakIzle(float faz)
        {
            float once = _oncekiFaz;
            _oncekiFaz = faz;
            bool sol = Mathf.Abs(faz - once) > 0.5f, sag = !sol && (once < 0.5f) != (faz < 0.5f);
            if ((!sol && !sag) || AyakBasti == null) return;
            Transform ayak = sol ? _ayakSol : _ayakSag;
            AyakBasti(ayak != null ? ayak.position : transform.position, _simHiz);
        }

        // Atış vurgusu ile dokunulmazlık yanıp sönmesi tek blokta taşınır; ikisi de bitince blok kalkar.
        private void GovdeVurgusu(float dt)
        {
            _vurgu = Mathf.MoveTowards(_vurgu, 0f, dt / VurguSuresi);
            float guc = _vurgu * VurguGucu;
            Color renk = _vurguRengi;
            if (_koruma > 0f)
            {
                float gecen = _korumaToplam - _koruma;
                float yanma = OyuncuProfili.AzHareket ? 0.22f : gecen < 0.07f ? 0.60f : Mathf.Repeat(gecen, YanipSonme) < YanipSonme * 0.5f ? 0.42f : 0f;
                if (yanma >= guc) { guc = yanma; renk = DarbeRengi; }
            }
            if (_gizlilik > 0f && _gizlilik * GizliKoyu > guc) { guc = _gizlilik * GizliKoyu; renk = GizliRenk; }
            bool dolu = guc > 0.004f;
            if (!dolu && !_blokDolu) return;
            if (_govde == null)
            {
                _govde = GetComponentsInChildren<Renderer>(true);
                _blok = new MaterialPropertyBlock();
            }
            _blok.SetFloat(HitFlashId, guc);
            _blok.SetColor(HitRenkId, renk);
            for (int i = 0; i < _govde.Length; i++) if (_govde[i] != null && _govde[i].transform != temasGolgesi) _govde[i].SetPropertyBlock(dolu ? _blok : null);
            _blokDolu = dolu;
        }

        // Animator'dan sonra çalışır; simülasyon konumu ve yönü değişmez.
        private void LateUpdate()
        {
            if (_pivot == null) return;
            float dt = Mathf.Min(Time.deltaTime, 0.033f);
            GizlilikIlerlet(dt);
            if (_keskin)
            {
                GovdeVurgusu(dt);
                if (_tutma <= 0f && KlipFazi(out float faz)) AyakIzle(faz);
            }
            if (_tutma > 0f)
            {
                _tutma -= Time.deltaTime;
                if (_tutma > 0f) { KalcaDondur(); return; }
                if (animator != null) animator.speed = 1f;
            }

            // Yerel eğilme: x öne, y yana. Taşma yok; dururken tam sıfıra oturur.
            Vector3 yerel = Quaternion.Inverse(transform.rotation) * new Vector3(_hizHedef.x, 0f, _hizHedef.y);
            Vector2 hedef = Vector2.ClampMagnitude(new Vector2(yerel.z, yerel.x), 1f) * EgimDerece;
            _egim = Vector2.Lerp(_egim, hedef, 1f - Mathf.Exp(-EgimHizi * dt));
            if (hedef == Vector2.zero && _egim.sqrMagnitude < 0.0025f) _egim = Vector2.zero;

            Vector4[] poz = _poz;
            Vector4 savurma = _savurma >= 0f ? Ornekle(poz, _savurma) : Vector4.zero;
            float egilmeX = _egim.x + savurma.z;
            float tepmeSuresi = _keskin ? KeskinTepmeSuresi : GeriTepmeSuresi, tepme = _tepme >= 0f ? Sonum(_tepme / tepmeSuresi) * _tepmeGuc : 0f;
            egilmeX -= (_keskin ? KeskinTepmeEgim : 5f) * tepme;
            if (_sarsilma >= 0f) egilmeX -= 7f * Sonum(_sarsilma / SarsilmaSuresi);
            float yanEgim = -_egim.y, zipla = 0f;
            if (Akici) AkiciPoz(dt, ref egilmeX, ref yanEgim, out zipla);
            float sinir = Akici ? AkiciEnCokEgim : EnCokEgim;
            egilmeX = Mathf.Clamp(egilmeX, -sinir, sinir);
            float tur = _tamTur >= 0f ? 360f * Yumusat(_tamTur / TamTurSuresi) : 0f;
            _pivot.localRotation = Quaternion.Euler(egilmeX, (_kahraman != null ? savurma.y * KahramanSavurma : savurma.y) + tur, yanEgim);
            _pivot.localPosition = Vector3.forward * (savurma.w - (_keskin ? KeskinTepmeGeri * tepme : 0f)) + Vector3.up * (zipla - GizliCokme * _gizlilik);

            KalcaDondur();
            Ilerlet(ref _savurma, dt, poz[poz.Length - 1].x);
            Ilerlet(ref _tepme, dt, tepmeSuresi);
            Ilerlet(ref _sarsilma, dt, SarsilmaSuresi);
            Ilerlet(ref _tamTur, dt, TamTurSuresi);
        }

        // Kalkarken öne, dururken geriye; dönüşte içe yatar; adımla birlikte hafif yaylanır.
        private void AkiciPoz(float dt, ref float one, ref float yana, out float zipla)
        {
            float az = OyuncuProfili.AzHareket ? 0.4f : 1f;
            Vector3 ivme = Quaternion.Inverse(transform.rotation) * (_simHiz - _hizi) / 4.6f;
            _ivmeEgim = Vector2.Lerp(_ivmeEgim, Vector2.ClampMagnitude(new Vector2(ivme.z, ivme.x), 1f) * IvmeEgimi, 1f - Mathf.Exp(-18f * dt));
            float donusHizi = dt > 0.0001f ? Mathf.DeltaAngle(_oncekiAci, _aci) / dt : 0f;
            _oncekiAci = _aci;
            _donusYatma = Mathf.Lerp(_donusYatma, Mathf.Clamp(donusHizi / 420f, -1f, 1f) * DonusYatma, 1f - Mathf.Exp(-10f * dt));

            float hiz = Mathf.Clamp01(new Vector2(_hizi.x, _hizi.z).magnitude / 4.6f);
            _adim = KlipFazi(out float faz) ? faz : Mathf.Repeat(_adim + AdimSikligi * hiz * dt, 1f);
            float s = Mathf.Sin(_adim * Mathf.PI * 2f);
            zipla = s * s * AdimZiplama * hiz * az;
            // Merdiven çıkarken gövde yokuşa yaslanır.
            float yokus = ZeminYuksekligi.Duz ? 0f : (ZeminYuksekligi.Al(transform.position.z + _hizi.z * 0.12f) - ZeminYuksekligi.Al(transform.position.z)) * 22f;
            one += (_ivmeEgim.x + yokus) * az;
            yana += (s * AdimYalpa * hiz - _ivmeEgim.y - _donusYatma) * az;
        }

        // Yana koşuda yalnız bacaklar gidiş yönüne döner, gövde düz kalır. Animator bu kare kemiği yazmadıysa
        // önceki sonuç üstüne eklenmez: dönüş hiçbir koşulda birikmez.
        private void KalcaDondur()
        {
            if (_kalca == null || _omurga == null) return;
            if (_kalca.localRotation != _kalcaYazilan) _kalcaHam = _kalca.localRotation;
            if (_omurga.localRotation != _omurgaYazilan) _omurgaHam = _omurga.localRotation;
            _kalca.localRotation = _kalcaHam;
            _omurga.localRotation = _omurgaHam;
            if (Mathf.Abs(_bacakAcisi) > 0.1f)
            {
                Quaternion ust = _omurga.rotation;
                _kalca.rotation = Quaternion.AngleAxis(_bacakAcisi, transform.up) * _kalca.rotation;
                _omurga.rotation = ust;
            }
            _kalcaYazilan = _kalca.localRotation;
            _omurgaYazilan = _omurga.localRotation;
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

        private void SaldiriKlibi(int hash, float norm = 0f)
        {
            if (animator == null || !animator.isActiveAndEnabled) return;
            int ust = UstKatman();
            if (ust < 0) { KlipOynat(hash, norm); return; }
            if (animator.HasState(ust, hash)) animator.Play(hash, ust, norm);
            if (!_hareketli) KlipOynat(hash, norm);
        }

        private void UstBirak()
        {
            _savurma = _tepme = _sarsilma = _tamTur = -1f;
            if (animator != null && animator.isActiveAndEnabled && UstKatman() >= 0) animator.Play(BosHash, _ustKatman, 0f);
        }

        /// <summary>Seviye atlama gibi yerel ağır çekimlerde animatör hızını ayarlar.</summary>
        public void AnimasyonHiziAyarla(float hiz)
        {
            if (animator != null) animator.speed = hiz;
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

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
        [Tooltip("Yürüme klibinin 1x hızda aldığı yol (birim/sn, ölçek 1). 0: eski böcek oranı.")]
        public float yuruyusHizi;
        [System.NonSerialized] public BossBocekGorunumu boss;
        /// <summary>Tüküren, Kazıcı ve Anaç kendi uyarılarını çizer.</summary>
        [System.NonSerialized] public OzelDusmanGorunumu ozel;
        [System.NonSerialized] public AltinBocekGorunumu altin;
        [System.NonSerialized] public GeceAvcisiGorunumu avci;
        [System.NonSerialized] public KaranlikGuveGorunumu guve;
        /// <summary>Koşucu'nun ayak tozu buradan çıkar; boşsa toz çizilmez.</summary>
        [System.NonSerialized] public SavasVfxYoneticisi efekt;
        /// <summary>Tür ritimli harita: ölüm, toz ve boşta kalma işareti türe göre ayrışır.</summary>
        [System.NonSerialized] public bool ritim;
        [System.NonSerialized] public DusmanTuru tur;
        /// <summary>Sert darbe dili (Orman): keskin sıcak parlama, vuruş ekseninde ezilme ve belirgin geri sekme.</summary>
        [System.NonSerialized] public bool sert;
        /// <summary>Kuşatma gerilimi (0..1): damar ve gözler daha agresif parlar, adım temposu gerginleşir.</summary>
        [System.NonSerialized] public float kusatmaGerilimi;
        private float _olumSuresi = OlumSuresi, _olumDevrilme = OlumDevrilme;
        [Tooltip("Gövdenin adım ritmi: 1 normal; Kazıcı daha sık ve kısa basar.")]
        public float adimSikligi = 1f;

        [Header("Kabuk (kademeli harita prefab'ları)")]
        [Tooltip("Sırt damarı olan gövde: her hazırlıkta damar ve göz parlar, son 0,35 sn tam kızarır")]
        public bool damarli;
        [Tooltip("Sırtın tepesi ve gövde yarıçapı (kök ölçeği 1 iken). 0: varsayılan")]
        public float kabukTepe, kabukYaricap;

        private UyariHatti _hamleHatti;
        private VfxHalka _sersemHalkasi;
        private VfxHalka _kirikZirh;

        private static readonly int SpeedHash = Animator.StringToHash("Speed");
        private static readonly int WalkSpeedHash = Animator.StringToHash("WalkSpeed");
        private static readonly int CycleOffsetHash = Animator.StringToHash("CycleOffset");
        private static readonly int WalkHash = Animator.StringToHash("Walk");
        private static readonly int WarnHash = Animator.StringToHash("Warn");
        private static readonly int HitHash = Animator.StringToHash("Hit");
        private static readonly int AttackHash = Animator.StringToHash("Attack");
        private static readonly int WarnSpeedHash = Animator.StringToHash("WarnSpeed");
        private bool _hizVar, _yurumeHiziVar, _uyariHiziVar, _saldiriVar, _parametreHazir;
        private Vector3 _oncekiKonum;
        private bool _oncekiKonumHazir;
        private bool _uyariAktifti;
        private float _faz;

        private const float ParlamaSuresi = 0.08f;
        // Sıcak tonla karışım tavanı: böcek kendi kitinini korur, beyaz silüete dönmez.
        private const float ParlamaGucu = 0.33f;
        private const float SertParlama = 0.06f, SertHafifEzilme = 0.22f, SertAgirEzilme = 0.33f, SertSavrulma = 0.42f, SertYetisme = 15f;
        private Vector3 _ezilmeYon;
        private static readonly int HitFlashId = Shader.PropertyToID("_HitFlash");
        private static readonly int UyariId = Shader.PropertyToID("_Uyari");
        // Uyku: sırt damarı ve gözler neredeyse söner, gövde yavaşça soluk alır.
        private static readonly int DamarGucId = Shader.PropertyToID("_DamarGuc"), GozId = Shader.PropertyToID("_GozRenk"), GozIsikId = Shader.PropertyToID("_EmissionColor");
        private const float UykuDamar = 0.10f, UykuSoluk = 0.045f, UykuCokme = 0.10f;
        private float _uyku, _damarGuc;
        private Color _gozRenk, _gozIsik;
        private bool _uyuyor;
        // Mira'nın saldırı pozundaki tutmayla aynı süre (DECISIONS.md madde 6).
        private const float TutmaSuresi = 0.035f;
        private const float YetismeHizi = 26f;
        private const float GeriEgim = 17f, HucumEgim = 11f;
        // Ölüm: gövde kısa an dikleşir, vuruş yönünde devrilirken çöker; kıymıkları SavasVfxYoneticisi saçar.
        private const float OlumSuresi = 0.30f, OlumDevrilme = 38f;
        private const float DonusEgim = 9f, YuruyusEgim = 4f, AdimYalpa = 2.6f, AdimZiplama = 0.028f;
        private const float TozAraligi = 0.42f, HucumTozAraligi = 0.26f, TozHizi = 1.1f;
        private static MaterialPropertyBlock _parlamaBlok;
        private Renderer[] _parlayan;
        private float _parlamaKalan;
        private float _tutmaKalan;
        private float _olumKalan;
        private Vector3 _olumItme, _olumEksen;
        private Quaternion _olumDonus;
        private float _guc, _uyari;
        private Vector3 _modelKonum;
        private float _adimFazi, _egimHiz, _donusEgim, _oncekiAci, _tozYolu;

        // Kenar girişinde gövde ekranın dışından yürüyerek gelir; fark kısa sürede kapanır ve kural konumuna oturur.
        private const float GirisHizi = 2.4f;
        private Vector3 _girisFarki;

        // Hamle öncesi gerilme: gövde geriye çöker, damar yanar.
        private const float GerilmeEgim = 13f, GerilmeGeri = 0.17f, GerilmeEzme = 0.15f;
        private const float DamarSonParlama = 0.42f;
        private float _gerilme;
        private Quaternion _egim = Quaternion.identity;

        private Vector3 _tutmaFarki;
        private Transform _model;
        private Quaternion _modelDonus = Quaternion.identity;
        private Vector3 _itmeYon = Vector3.forward;
        private float _geri, _geriHiz, _hucum;
        private bool _gomuluydu;

        // Ezilme-esneme: darbede basıklaşır, tutma boyunca basık kalır, sonra sönümlü salınımla doğrulur.
        private const float EzilmeSuresi = 0.34f;
        private const float EzilmeSonum = 11f, EzilmeFrekans = 5.5f;
        private const float AgirEzilme = 0.26f, HafifEzilme = 0.15f;
        private float _ezilmeGenlik;
        private float _ezilmeGecen = EzilmeSuresi;
        private float _sisme = 1f;

        private void Awake()
        {
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
            if (animator != null && animator.transform != transform)
            {
                _model = animator.transform;
                _modelDonus = _model.localRotation;
                _modelKonum = _model.localPosition;
            }
        }

        // animator.parameters her çağrıda dizi ayırır; bir kez okunur.
        private void ParametreleriOku()
        {
            if (_parametreHazir || animator == null || !animator.isActiveAndEnabled) return;
            _parametreHazir = true;
            _hizVar = ParametreVar(SpeedHash);
            _yurumeHiziVar = ParametreVar(WalkSpeedHash);
            _uyariHiziVar = ParametreVar(WarnSpeedHash);
            _saldiriVar = animator.HasState(0, AttackHash);
        }

        // ---- Havuz ----

        private DusmanHavuzu _havuz;
        private Vector3 _hamOlcek;
        public GameObject HavuzPrefab { get; private set; }

        public void HavuzaBagla(DusmanHavuzu havuz, GameObject prefab)
        {
            _havuz = havuz;
            HavuzPrefab = prefab;
            _hamOlcek = transform.localScale;
        }

        /// <summary>Önceki böcekten kalan her sunum durumunu siler; gövde yeni doğmuş gibi başlar.</summary>
        public void HavuzdanCik()
        {
            transform.DOKill();
            transform.localScale = temelOlcek = _hamOlcek;
            kusatmaGerilimi = 0f;
            _oncekiKonumHazir = _uyariAktifti = _gomuluydu = _uyuyor = false;
            _parlamaKalan = _tutmaKalan = _olumKalan = 0f;
            _olumSuresi = OlumSuresi;
            _olumDevrilme = OlumDevrilme;
            _guc = _uyari = _uyku = _gerilme = _geri = _geriHiz = _hucum = 0f;
            _egimHiz = _donusEgim = _oncekiAci = _tozYolu = _adimFazi = 0f;
            _girisFarki = _tutmaFarki = _olumItme = Vector3.zero;
            _egim = Quaternion.identity;
            _itmeYon = Vector3.forward;
            _ezilmeGecen = EzilmeSuresi;
            _ezilmeYon = Vector3.zero;
            _sisme = 1f;
            if (_model != null)
            {
                _model.localRotation = _modelDonus;
                _model.localPosition = _modelKonum;
            }
            if (animator != null) animator.speed = 1f;
            if (temasGolgesi != null) temasGolgesi.gameObject.SetActive(true);
            if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
            HatlariGizle();
            _intikam = false;
            _uyanisKalan = 0f;
            BlokYaz();
        }

        /// <summary>Kendi çıkış hareketini bitiren gövde (Gece Avcısı) yerine döner.</summary>
        public void HavuzaDon()
        {
            if (_havuz == null || !_havuz.Birak(this)) Destroy(gameObject);
        }

        // İntikam Böceği: kabuk koyu kızıla, kenar ve damar altına döner. Yalnız bu gövdenin bloğudur, materyal değişmez.
        private static readonly int KoyuId = Shader.PropertyToID("_KoyuRenk"), AcikId = Shader.PropertyToID("_BaseColor"), KenarId = Shader.PropertyToID("_KenarRenk"),
            KenarGucId = Shader.PropertyToID("_KenarGuc"), DamarRenkId = Shader.PropertyToID("_DamarRenk"), LosId = Shader.PropertyToID("_LosTaban");
        private static readonly Color IntikamKoyu = new Color(0.20f, 0.030f, 0.028f), IntikamAcik = new Color(0.52f, 0.105f, 0.050f), IntikamKenar = new Color(1f, 0.56f, 0.18f),
            IntikamDamar = new Color(1.70f, 0.78f, 0.20f);
        private bool _intikam;

        public void IntikamGoster()
        {
            _intikam = true;
            BlokYaz();
        }

        private void OnDestroy()
        {
            transform.DOKill();
            // Halka ayrı bir köktür; uyarı sırasında ölen veya silinen düşman onu yetim bırakmasın.
            if (uyariHalkasi != null) Destroy(uyariHalkasi);
            if (_hamleHatti != null) Destroy(_hamleHatti.gameObject);
        }

        /// <summary>Koşucu: yerdeki hamle çizgisi. Ayrı köktür; düşman dönse de hat sabit kalır.</summary>
        public void HamleHattiKur(float yariGenislik)
        {
            if (_hamleHatti == null) _hamleHatti = UyariHatti.Olustur("KosucuHatti", null, yariGenislik, true);
        }

        /// <summary>Doğan düşman yerden büyüyerek çıkar.</summary>
        public void DogusTepkisi()
        {
            _ezilmeGecen = EzilmeSuresi;
            transform.localScale = temelOlcek * 0.3f;
            transform.DOScale(temelOlcek, 0.24f).SetEase(Ease.OutBack);
        }

        /// <summary>Kenar girişinden doğdu: çizim, görüş dışına taşınmış noktadan başlar.</summary>
        public void KenardanGir(Vector3 gorusDisiFarki) => _girisFarki = gorusDisiFarki;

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
            _kirikZirh.transform.position = ZeminYuksekligi.Yer(d.Konum, 0.07f);
            _kirikZirh.Ciz(damarli ? 1.02f : 1.1f, damarli ? 1.09f : 1.45f, Mathf.Clamp(d.ZirhKirikKalan * 115f, 20f, 345f), bos, dolu, dolu);
        }

        // Sersem Koşucu yalpalar, başının üstünde safran yay döner: vurma zamanı.
        private void SersemGoster(bool sersem)
        {
            if (sersem && _sersemHalkasi == null)
            {
                _sersemHalkasi = VfxHalka.Olustur("Sersem", transform);
                Color bos = new Color32(0xFC, 0xB8, 0x2D, 0x00);
                Color dolu = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
                if (damarli) _sersemHalkasi.Ciz(0.27f, 0.325f, 150f, dolu, dolu, bos);
                else _sersemHalkasi.Ciz(0.42f, 0.72f, 250f, bos, dolu, bos);
            }
            if (_sersemHalkasi == null) return;
            if (_sersemHalkasi.gameObject.activeSelf != sersem) _sersemHalkasi.gameObject.SetActive(sersem);
            if (!sersem) return;
            _sersemHalkasi.transform.position = transform.position + Vector3.up * (damarli ? 0.85f : 1.25f);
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
            _uyari = 0f;
            kusatmaGerilimi = 0f;
            Parlama(0f);
            if (animator != null) animator.speed = 1f;
            if (animator != null && animator.isActiveAndEnabled && _hizVar)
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
            Vector3 yeniKonum = ZeminYuksekligi.Yer(d.Konum);
            float gercekHiz = 0f;
            if (_oncekiKonumHazir && dt > 0.0001f)
            {
                Vector3 delta = yeniKonum - _oncekiKonum;
                delta.y = 0f;
                gercekHiz = delta.magnitude / dt;
            }
            _oncekiKonum = yeniKonum;
            _oncekiKonumHazir = true;

            // Hitstop yereldir: vurulan böcek 35 ms olduğu yerde kalır, sonra itilmiş konumuna savrularak yetişir.
            _girisFarki = Vector3.MoveTowards(_girisFarki, Vector3.zero, GirisHizi * dt);
            if (_tutmaKalan > 0f) _tutmaFarki = transform.position - yeniKonum - _girisFarki;
            else
            {
                _tutmaFarki = _tutmaFarki.sqrMagnitude > 4f ? Vector3.zero : _tutmaFarki * Mathf.Exp(-(sert ? SertYetisme : YetismeHizi) * dt);
                Vector3 p = yeniKonum + _tutmaFarki + _girisFarki;
                transform.position = ZeminYuksekligi.Duz ? p : ZeminYuksekligi.Oturt(p);
                if (d.UcusKalan > 0f)
                    transform.position += Vector3.up * CevreSilahlariGorunumu.UcusYayi(ZeminYuksekligi.Yer(d.UcusBas), ZeminYuksekligi.Yer(d.UcusBit), d.Konum, 1f - d.UcusKalan / d.UcusSuresi);
            }
            if (d.BakinisYon.UzunlukKare > 1e-4f)
            {
                Vector3 y = new Vector3(d.BakinisYon.X, 0f, d.BakinisYon.Y).normalized;
                // Merdivende gövde eğime yatar; yön, eğimden bağımsız olarak düzlükteki gibi döner.
                Quaternion duz = Quaternion.Slerp(Quaternion.Inverse(_egim) * transform.rotation, Quaternion.LookRotation(y, Vector3.up), 1f - Mathf.Exp(-12f * dt));
                _egim = ZeminYuksekligi.Egim(transform.position.z);
                transform.rotation = _egim * duz;
            }

            if (_hamleHatti != null) _hamleHatti.Guncelle(d);
            UykuIlerlet(d.Algi == DusmanAlgisi.Uyku, dt);
            if (d.Tur != DusmanTuru.Tokmak) SersemGoster(d.SersemKalan > 0f || d.Tur == DusmanTuru.Dikenli && !d.Gomulu && d.ToparlanmaKalan > 0.1f || ritim && d.Tur == DusmanTuru.Kosucu && d.ToparlanmaKalan > 0.15f && !d.HucumVurdu);
            if (d.Tur == DusmanTuru.Kabuk) KirikZirhGoster(d);
            if (altin != null) altin.Guncelle(d.OmurKalan);
            if (avci != null) avci.Guncelle(d);
            if (guve != null) guve.Guncelle(d);

            if (temasGolgesi != null)
            {
                temasGolgesi.position = ZeminYuksekligi.Oturt(yeniKonum + _girisFarki, ZeminYuksekligi.GolgePayi);
            }

            if (animator != null && animator.isActiveAndEnabled)
            {
                ParametreleriOku();
                float adim = yuruyusHizi > 0f ? yuruyusHizi * temelOlcek.x : 0.448f * Mathf.Max(0.25f, temelOlcek.x) / 0.60f;
                float gerginTempo = 1f + 0.24f * kusatmaGerilimi;
                if (_yurumeHiziVar) animator.SetFloat(WalkSpeedHash, Mathf.Clamp((gercekHiz / adim) * gerginTempo, 0.15f, 3.8f));
                if (_hizVar) animator.SetFloat(SpeedHash, d.SaldiriHazirliyor ? 0f : Mathf.Clamp01(gercekHiz / 2.2f));

                if (d.SaldiriHazirliyor && !_uyariAktifti && animator.HasState(0, WarnHash))
                {
                    // Uyarı klibi 1 sn'dir; pozun bitişi kuralın uyarı süresine oturur.
                    if (_uyariHiziVar) animator.SetFloat(WarnSpeedHash, 1f / Mathf.Max(0.1f, d.UyariSuresi));
                    animator.Play(WarnHash, 0, 0f);
                }
                else if (_uyariAktifti && !d.SaldiriHazirliyor && d.SersemKalan <= 0f) SaldiriOyna();
            }
            _uyariAktifti = d.SaldiriHazirliyor;

            // Topraktan çıkan Kazıcı büyüyerek fırlar.
            if (_gomuluydu && !d.Gomulu)
            {
                DogusTepkisi();
                SaldiriOyna();
            }
            _gomuluydu = d.Gomulu;
            GovdeEgimi(d, gercekHiz, dt);
            if (d.Tur == DusmanTuru.Kosucu || damarli) HucumParlamasi(d, dt);
            if (d.Tur == DusmanTuru.Kosucu || ritim && d.Tur == DusmanTuru.Kabuk) AyakTozu(d, gercekHiz, dt);

            if (ozel != null)
            {
                if (uyariHalkasi != null) uyariHalkasi.SetActive(false);
                ozel.Guncelle(d);
            }
            else if (uyariHalkasi != null)
            {
                // Kısa hamlenin uyarısı gövdededir; yere halka çizilmez.
                bool halka = d.SaldiriHazirliyor && !d.YakinHamle;
                uyariHalkasi.SetActive(halka);
                if (halka)
                {
                    Vector3 hedefDunya = ZeminYuksekligi.Yer(d.HedefNokta, 0.05f);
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

        private void SaldiriOyna()
        {
            if (_saldiriVar && animator.isActiveAndEnabled) animator.Play(AttackHash, 0, 0f);
        }

        // İtilen gövde vuruş yönünde geriye yatar ve yaylanarak doğrulur; hücumda başını öne eğer.
        // Yürürken hafifçe öne eğilir, dönüşe yatar ve adımla birlikte salınır; temas gölgesi yerde sabit kalır.
        private void GovdeEgimi(DusmanVarligi d, float hiz, float dt)
        {
            if (_model == null || boss != null) return;
            bool itiliyor = d.ItmeKalan > 0f && d.ItmeHizi.UzunlukKare > 0.01f;
            if (itiliyor) _itmeYon = new Vector3(d.ItmeHizi.X, 0f, d.ItmeHizi.Y).normalized;
            float hedef = itiliyor ? Mathf.Clamp01(d.ItmeHizi.Uzunluk / 3f) : 0f;
            float adim = Mathf.Min(dt, 0.033f);
            _geriHiz += ((hedef - _geri) * 520f - _geriHiz * 24f) * adim;
            _geri += _geriHiz * adim;
            _hucum = Mathf.MoveTowards(_hucum, d.Hucumda ? 1f : 0f, dt * 9f);

            // Gerilme uyarının ilk üçte ikisinde dolar, hamle başlayınca hızla boşalır.
            bool geriliyor = d.YakinHamle && d.SaldiriHazirliyor;
            float onceki = _gerilme;
            _gerilme = Mathf.MoveTowards(_gerilme, geriliyor ? 1f : 0f, dt * (geriliyor ? 1.5f / Mathf.Max(0.1f, d.UyariSuresi) : 12f));
            if (_gerilme != onceki) OlcekYaz();
            float ger = Mathf.SmoothStep(0f, 1f, _gerilme);

            Quaternion yatma = Quaternion.AngleAxis(_geri * GeriEgim, Vector3.Cross(Vector3.up, _itmeYon));

            float az = OyuncuProfili.AzHareket ? 0.35f : 1f;
            float yumusak = 1f - Mathf.Exp(-9f * dt);
            // Hazırlıkta ve sersemken gövde kendi pozunu oynar, adım ritmi söner.
            float hedefHiz = d.SaldiriHazirliyor || d.SersemKalan > 0f || itiliyor ? 0f : Mathf.Clamp01(hiz / 2.2f);
            _egimHiz = Mathf.Lerp(_egimHiz, hedefHiz, yumusak);
            float aci = transform.eulerAngles.y;
            float donusHizi = dt > 0.0001f ? Mathf.DeltaAngle(_oncekiAci, aci) / dt : 0f;
            _oncekiAci = aci;
            _donusEgim = Mathf.Lerp(_donusEgim, Mathf.Clamp(donusHizi / 240f, -1f, 1f) * DonusEgim * az, yumusak);
            float adimCarpani = 1f + 0.30f * kusatmaGerilimi;
            float gerginGenlik = 1f + 0.22f * kusatmaGerilimi;
            _adimFazi = Mathf.Repeat(_adimFazi + (5.5f + 5f * _egimHiz) * adimSikligi * adimCarpani * dt, Mathf.PI * 2f);
            float adimSalinim = Mathf.Sin(_adimFazi + _faz * Mathf.PI * 2f);
            float yalpa = adimSalinim * AdimYalpa * _egimHiz * az * gerginGenlik;
            // Her adımda bir yükselme: yalpanın iki katı sıklıkta, hep yukarı doğru.
            float zipla = adimSalinim * adimSalinim * AdimZiplama * _egimHiz * az * gerginGenlik;

            _model.rotation = yatma * transform.rotation * Quaternion.Euler(_hucum * HucumEgim + _egimHiz * YuruyusEgim * az - ger * GerilmeEgim, 0f, yalpa - _donusEgim) * _modelDonus;
            _model.localPosition = _modelKonum + Vector3.up * zipla - Vector3.forward * (ger * GerilmeGeri);
        }

        // Hücum hazırlığı: sırt ve boynuz kenarı mercan-amber ısınır, hamle başlayınca hızla söner.
        private void HucumParlamasi(DusmanVarligi d, float dt)
        {
            float hedef = 0f;
            if (d.SaldiriHazirliyor)
            {
                float oran = 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi));
                // Damarlı gövde: uzun uyarıda sakin başlar, son anda tam yanar; kısa hamlede hemen yanar.
                hedef = damarli ? Mathf.Lerp(0.35f, 1f, Mathf.Clamp01((DamarSonParlama - d.UyariKalan) / 0.12f)) : 0.55f + 0.45f * oran;
            }
            else if (damarli && d.Hucumda) hedef = 1f;
            if (damarli && kusatmaGerilimi > 0.01f)
            {
                float ofke = Mathf.Lerp(0.28f, 0.62f, kusatmaGerilimi) * (0.82f + 0.18f * Mathf.Sin(Time.time * Mathf.Lerp(7f, 15f, kusatmaGerilimi) + _faz * 6.283f));
                hedef = Mathf.Max(hedef, ofke);
            }
            if (_uyanisKalan > 0f)
            {
                _uyanisKalan -= dt;
                hedef = Mathf.Max(hedef, 0.72f + 0.28f * Mathf.Cos(_uyanisKalan * 26f));
            }
            float yeni = Mathf.MoveTowards(_uyari, hedef, dt * (hedef > _uyari ? (damarli ? 14f : 6f) : 4f));
            if (Mathf.Approximately(yeni, _uyari)) return;
            _uyari = yeni;
            BlokYaz();
        }

        private void UykuIlerlet(bool uyuyor, float dt)
        {
            if (!damarli) return;
            _uyuyor = uyuyor;
            float hedef = uyuyor ? 1f : 0f;
            if (!Mathf.Approximately(_uyku, hedef))
            {
                // Uykuya ağır dalar, bir anda uyanır.
                _uyku = Mathf.MoveTowards(_uyku, hedef, dt * (uyuyor ? 2.2f : 7f));
                BlokYaz();
                if (!uyuyor) OlcekYaz();
            }
            if (uyuyor && _ezilmeGecen >= EzilmeSuresi && !DOTween.IsTweening(transform)) OlcekYaz();
        }

        private float _uyanisKalan;

        /// <summary>Uyandı: sırtı bir an uyarı rengine çakar, gövde silkinir. <paramref name="parlama"/>: kuşatmada ne kadar yanık kalacağı.</summary>
        public void Uyan(float parlama = 0f)
        {
            _uyanisKalan = parlama;
            _uyari = 1f;
            _ezilmeGecen = 0f;
            _ezilmeYon = Vector3.zero;
            _ezilmeGenlik = HafifEzilme * (OyuncuProfili.AzHareket ? 0.5f : 1f);
            BlokYaz();
        }

        private void AyakTozu(DusmanVarligi d, float hiz, float dt)
        {
            if (efekt == null || hiz < TozHizi || d.SersemKalan > 0f) return;
            _tozYolu += Mathf.Min(hiz * dt, 0.6f);
            if (_tozYolu < (d.Hucumda ? HucumTozAraligi : TozAraligi)) return;
            _tozYolu = 0f;
            Vector3 yer = transform.position - transform.forward * 0.45f;
            efekt.AyakTozu(ZeminYuksekligi.Oturt(yer, 0.06f), d.Hucumda);
        }

        /// <summary>Tepki anlık ve kısadır; ağır (çekiç/yay) isabet daha çok ezer.</summary>
        public void VurusTepkisi(bool agir, Vector3 yon = default)
        {
            // Uyarı pozu darbeyle bölünmez: tehlike okunur kalır, isabeti parlama ve ezilme gösterir.
            if (!_uyariAktifti && animator != null && animator.isActiveAndEnabled && animator.HasState(0, HitHash))
            {
                animator.Play(HitHash, 0, 0f);
            }

            ParlamaBaslat();

            transform.DOKill(true);
            yon.y = 0f;
            _ezilmeYon = sert && yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.zero;
            _ezilmeGenlik = (sert ? (agir ? SertAgirEzilme : SertHafifEzilme) : agir ? AgirEzilme : HafifEzilme) * (OyuncuProfili.AzHareket ? 0.5f : 1f);
            _ezilmeGecen = 0f;
            OlcekYaz();
        }

        private void ParlamaBaslat()
        {
            _parlamaKalan = sert ? SertParlama : ParlamaSuresi;
            Parlama(ParlamaDegeri());
        }

        // Sert darbede parlama sürenin çoğunda tam kalır, sonda kesilir: yumuşak sönüş çamur gibi okunurdu.
        private float ParlamaDegeri()
        {
            if (!sert) return ParlamaGucu * Mathf.Clamp01(_parlamaKalan / ParlamaSuresi);
            return (OyuncuProfili.AzHareket ? 0.55f : 1f) * Mathf.Clamp01(_parlamaKalan / (SertParlama * 0.35f));
        }

        /// <summary>Tüküren ve Anaç'ın hazırlık şişmesi.</summary>
        public void SismeAyarla(float carpan)
        {
            _sisme = carpan;
            OlcekYaz();
        }

        // Hacim korunur: boy kısalınca en genişler.
        private void OlcekYaz()
        {
            float boy = 1f;
            Vector3 eksen = Vector3.one;
            if (_ezilmeGecen < EzilmeSuresi)
            {
                float e = _ezilmeGenlik * Mathf.Exp(-EzilmeSonum * _ezilmeGecen) * Mathf.Cos(2f * Mathf.PI * EzilmeFrekans * _ezilmeGecen);
                if (_ezilmeYon == Vector3.zero) boy -= e;
                else
                {
                    // Vuruş ekseninde kısalır, öteki iki eksende kabarır; salınımın dönüşünde aynı eksende uzar.
                    Vector3 y = Quaternion.Inverse(transform.rotation) * _ezilmeYon;
                    float x2 = y.x * y.x, z2 = y.z * y.z;
                    eksen = new Vector3(1f + e * (0.5f - 1.5f * x2), 1f + 0.45f * e, 1f + e * (0.5f - 1.5f * z2));
                }
            }
            boy -= GerilmeEzme * _gerilme;
            if (_uyku > 0f) boy -= _uyku * (UykuCokme + (OyuncuProfili.AzHareket ? 0f : UykuSoluk * Mathf.Sin(Time.time * 2.1f + _faz * 6.283f)));
            float en = 1f / Mathf.Sqrt(boy);
            transform.localScale = Vector3.Scale(temelOlcek * _sisme, new Vector3(en * eksen.x, boy * eksen.y, en * eksen.z));
        }

        /// <summary>Darbe yönünde kısa çizim savrulması; simülasyon konumu değişmez.</summary>
        public void Savur(Vector3 yon, float miktar)
        {
            yon.y = 0f;
            if (boss != null || yon.sqrMagnitude < 0.0001f) return;
            _itmeYon = yon.normalized;
            _geriHiz += 34f * miktar;
            if (_tutmaKalan > 0f) return;
            Vector3 once = _tutmaFarki;
            _tutmaFarki = Vector3.ClampMagnitude(once + _itmeYon * miktar, sert ? SertSavrulma : 0.32f);
            // Gövde aynı karede yer değiştirir: ardından gelen tutma geri sekmeyi silmez, sekmiş hâlde dondurur.
            if (sert) transform.position += _tutmaFarki - once;
        }

        /// <summary>Sırt tepesi ve gövde yarıçapı, dünya biriminde.</summary>
        public void KabukOlcusu(out float tepe, out float yaricap)
        {
            float o = temelOlcek.x;
            tepe = (kabukTepe > 0f ? kabukTepe : 0.6f) * o;
            yaricap = (kabukYaricap > 0f ? kabukYaricap : 0.4f) * o;
        }

        /// <summary>Seviye atlama gibi yerel ağır çekimlerde (tutma yokken) animatör hızını ayarlar.</summary>
        public void AnimasyonHiziAyarla(float hiz)
        {
            if (animator != null && _tutmaKalan <= 0f) animator.speed = hiz;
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
            _uyari = 0f;
            float savrulma = 0.75f;
            if (ritim)
            {
                // Hafif gövde anında dağılır; Koşucu hızıyla savrulur; Kabuk ağır ağır devrilir.
                if (tur == DusmanTuru.Bit || tur == DusmanTuru.Kazici || tur == DusmanTuru.KaranlikGuve) { _olumSuresi = 0.14f; _olumDevrilme = 55f; savrulma = 0.55f; }
                else if (tur == DusmanTuru.Kosucu) { _olumSuresi = 0.26f; _olumDevrilme = 72f; savrulma = 1.25f; }
                else if (tur == DusmanTuru.Kabuk) { _olumSuresi = 0.46f; _olumDevrilme = 64f; savrulma = 0.25f; }
            }
            _olumItme = itmeYonu * savrulma;
            _olumDonus = transform.rotation;
            _olumEksen = itmeYonu.sqrMagnitude > 0.001f ? Vector3.Cross(Vector3.up, itmeYonu) : transform.right;
            _olumKalan = _olumSuresi;
            if (temasGolgesi != null) temasGolgesi.gameObject.SetActive(false);
            ParlamaBaslat();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_parlamaKalan > 0f)
            {
                _parlamaKalan -= dt;
                Parlama(ParlamaDegeri());
            }
            if (_tutmaKalan > 0f)
            {
                _tutmaKalan -= dt;
                if (_tutmaKalan <= 0f && animator != null) animator.speed = 1f;
                return;
            }
            if (_ezilmeGecen < EzilmeSuresi && _olumKalan <= 0f)
            {
                _ezilmeGecen += dt;
                OlcekYaz();
            }
            if (_olumKalan <= 0f) return;

            _olumKalan -= dt;
            float o = 1f - Mathf.Clamp01(_olumKalan / _olumSuresi);
            // İtme başta hızlı, sonda durgun; küçülme başta yavaş, sonda hızlıdır: gövde silinmez, çöker.
            transform.position += _olumItme * ((1f - o) * 2f * dt / _olumSuresi);
            if (!ZeminYuksekligi.Duz) transform.position = ZeminYuksekligi.Oturt(transform.position);
            transform.rotation = Quaternion.AngleAxis(_olumDevrilme * o * (2f - o), _olumEksen) * _olumDonus;
            float en = 1f + 0.10f * Mathf.Sin(Mathf.Min(o * 3f, 1f) * Mathf.PI) - o * o * o;
            float boy = Mathf.Max(0f, 1f - o * o);
            transform.localScale = Vector3.Scale(temelOlcek, new Vector3(Mathf.Max(en, 0.02f), Mathf.Max(boy, 0.02f), Mathf.Max(en, 0.02f)));
            if (_olumKalan <= 0f && (_havuz == null || !_havuz.Birak(this))) Destroy(gameObject);
        }

        // Materyal değişmez: kitin shader'ının _HitFlash değeri kısa süre yükselip söner.
        private void Parlama(float guc)
        {
            _guc = Mathf.Max(0f, guc);
            BlokYaz();
        }

        // İsabet parlaması ile hücum ısınması aynı blokta taşınır; biri ötekini silmez.
        private void BlokYaz()
        {
            bool dolu = _guc > 0f || _uyari > 0f || _uyku > 0f || _intikam;
            if (_parlayan == null)
            {
                if (!dolu) return;
                _parlayan = rendererlar != null && rendererlar.Length > 0 ? rendererlar : GetComponentsInChildren<Renderer>();
            }
            if (_parlamaBlok == null) _parlamaBlok = new MaterialPropertyBlock();
            // Blok ortaktır: önceki gövdenin intikam rengi taşınmaz.
            _parlamaBlok.Clear();
            _parlamaBlok.SetFloat(HitFlashId, _guc);
            _parlamaBlok.SetFloat(UyariId, _uyari);
            if (damarli)
            {
                if (_damarGuc <= 0f) DamarOku();
                _parlamaBlok.SetFloat(DamarGucId, Mathf.Lerp(_damarGuc, UykuDamar, _uyku));
                float goz = Mathf.Lerp(1f, 0.08f, _uyku);
                _parlamaBlok.SetColor(GozId, _gozRenk * goz);
                _parlamaBlok.SetColor(GozIsikId, _gozIsik * goz);
            }
            if (_intikam)
            {
                _parlamaBlok.SetColor(KoyuId, IntikamKoyu);
                _parlamaBlok.SetColor(AcikId, IntikamAcik);
                _parlamaBlok.SetColor(KenarId, IntikamKenar);
                _parlamaBlok.SetFloat(KenarGucId, 1.5f);
                _parlamaBlok.SetColor(DamarRenkId, IntikamDamar);
                _parlamaBlok.SetFloat(LosId, 0.34f);
            }
            for (int i = 0; i < _parlayan.Length; i++)
            {
                if (_parlayan[i] == null || !(_parlayan[i] is MeshRenderer || _parlayan[i] is SkinnedMeshRenderer)) continue;
                // Blok kalkınca SRP Batcher yeniden devreye girer.
                _parlayan[i].SetPropertyBlock(dolu ? _parlamaBlok : null);
            }
        }

        private void DamarOku()
        {
            _damarGuc = 0.82f;
            _gozRenk = _gozIsik = Color.black;
            for (int i = 0; i < _parlayan.Length; i++)
            {
                Material m = _parlayan[i] != null ? _parlayan[i].sharedMaterial : null;
                if (m == null || !m.HasFloat(DamarGucId)) continue;
                _damarGuc = Mathf.Max(0.01f, m.GetFloat(DamarGucId));
                _gozRenk = m.GetColor(GozId);
                _gozIsik = m.GetColor(GozIsikId);
                return;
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

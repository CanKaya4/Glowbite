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
        /// <summary>Koşucu'nun ayak tozu buradan çıkar; boşsa toz çizilmez.</summary>
        [System.NonSerialized] public SavasVfxYoneticisi efekt;
        [Tooltip("Gövdenin adım ritmi: 1 normal; Kazıcı daha sık ve kısa basar.")]
        public float adimSikligi = 1f;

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
        private static readonly int HitFlashId = Shader.PropertyToID("_HitFlash");
        private static readonly int UyariId = Shader.PropertyToID("_Uyari");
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
            _hamleHatti = UyariHatti.Olustur("KosucuHatti", null, yariGenislik, true);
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
            _uyari = 0f;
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

            // Hitstop yereldir: vurulan böcek 35 ms olduğu yerde kalır, sonra itilmiş konumuna savrularak yetişir.
            _girisFarki = Vector3.MoveTowards(_girisFarki, Vector3.zero, GirisHizi * dt);
            if (_tutmaKalan > 0f) _tutmaFarki = transform.position - yeniKonum - _girisFarki;
            else
            {
                _tutmaFarki = _tutmaFarki.sqrMagnitude > 4f ? Vector3.zero : _tutmaFarki * Mathf.Exp(-YetismeHizi * dt);
                transform.position = yeniKonum + _tutmaFarki + _girisFarki;
            }
            if (d.BakinisYon.UzunlukKare > 1e-4f)
            {
                Vector3 y = new Vector3(d.BakinisYon.X, 0f, d.BakinisYon.Y).normalized;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(y, Vector3.up), 1f - Mathf.Exp(-12f * dt));
            }

            if (_hamleHatti != null) _hamleHatti.Guncelle(d);
            if (d.Tur != DusmanTuru.Tokmak) SersemGoster(d.SersemKalan > 0f);
            if (d.Tur == DusmanTuru.Kabuk) KirikZirhGoster(d);

            if (temasGolgesi != null)
            {
                temasGolgesi.position = new Vector3(yeniKonum.x + _girisFarki.x, 0.02f, yeniKonum.z + _girisFarki.z);
            }

            if (animator != null && animator.isActiveAndEnabled)
            {
                ParametreleriOku();
                float adim = yuruyusHizi > 0f ? yuruyusHizi * temelOlcek.x : 0.448f * Mathf.Max(0.25f, temelOlcek.x) / 0.60f;
                if (_yurumeHiziVar) animator.SetFloat(WalkSpeedHash, Mathf.Clamp(gercekHiz / adim, 0.15f, 3.5f));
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
            if (d.Tur == DusmanTuru.Kosucu)
            {
                HucumParlamasi(d, dt);
                AyakTozu(d, gercekHiz, dt);
            }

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
            _adimFazi = Mathf.Repeat(_adimFazi + (5.5f + 5f * _egimHiz) * adimSikligi * dt, Mathf.PI * 2f);
            float adimSalinim = Mathf.Sin(_adimFazi + _faz * Mathf.PI * 2f);
            float yalpa = adimSalinim * AdimYalpa * _egimHiz * az;
            // Her adımda bir yükselme: yalpanın iki katı sıklıkta, hep yukarı doğru.
            float zipla = adimSalinim * adimSalinim * AdimZiplama * _egimHiz * az;

            _model.rotation = yatma * transform.rotation * Quaternion.Euler(_hucum * HucumEgim + _egimHiz * YuruyusEgim * az, 0f, yalpa - _donusEgim) * _modelDonus;
            _model.localPosition = _modelKonum + Vector3.up * zipla;
        }

        // Hücum hazırlığı: sırt ve boynuz kenarı mercan-amber ısınır, hamle başlayınca hızla söner.
        private void HucumParlamasi(DusmanVarligi d, float dt)
        {
            float hedef = 0f;
            if (d.SaldiriHazirliyor)
            {
                float oran = 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi));
                hedef = 0.55f + 0.45f * oran;
            }
            float yeni = Mathf.MoveTowards(_uyari, hedef, dt * (hedef > _uyari ? 6f : 4f));
            if (Mathf.Approximately(yeni, _uyari)) return;
            _uyari = yeni;
            BlokYaz();
        }

        private void AyakTozu(DusmanVarligi d, float hiz, float dt)
        {
            if (efekt == null || hiz < TozHizi || d.SersemKalan > 0f) return;
            _tozYolu += Mathf.Min(hiz * dt, 0.6f);
            if (_tozYolu < (d.Hucumda ? HucumTozAraligi : TozAraligi)) return;
            _tozYolu = 0f;
            Vector3 yer = transform.position - transform.forward * 0.45f;
            efekt.AyakTozu(new Vector3(yer.x, 0.06f, yer.z), d.Hucumda);
        }

        /// <summary>Tepki anlık ve kısadır; ağır (çekiç/yay) isabet daha çok ezer.</summary>
        public void VurusTepkisi(bool agir)
        {
            // Uyarı pozu darbeyle bölünmez: tehlike okunur kalır, isabeti parlama ve ezilme gösterir.
            if (!_uyariAktifti && animator != null && animator.isActiveAndEnabled && animator.HasState(0, HitHash))
            {
                animator.Play(HitHash, 0, 0f);
            }

            _parlamaKalan = ParlamaSuresi;
            Parlama(ParlamaGucu);

            transform.DOKill(true);
            _ezilmeGenlik = (agir ? AgirEzilme : HafifEzilme) * (OyuncuProfili.AzHareket ? 0.5f : 1f);
            _ezilmeGecen = 0f;
            OlcekYaz();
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
            if (_ezilmeGecen < EzilmeSuresi)
            {
                boy -= _ezilmeGenlik * Mathf.Exp(-EzilmeSonum * _ezilmeGecen) * Mathf.Cos(2f * Mathf.PI * EzilmeFrekans * _ezilmeGecen);
            }
            float en = 1f / Mathf.Sqrt(boy);
            transform.localScale = Vector3.Scale(temelOlcek * _sisme, new Vector3(en, boy, en));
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
            _olumItme = itmeYonu * 0.75f;
            _olumDonus = transform.rotation;
            _olumEksen = itmeYonu.sqrMagnitude > 0.001f ? Vector3.Cross(Vector3.up, itmeYonu) : transform.right;
            _olumKalan = OlumSuresi;
            if (temasGolgesi != null) temasGolgesi.gameObject.SetActive(false);
            _parlamaKalan = ParlamaSuresi;
            Parlama(ParlamaGucu);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            if (_parlamaKalan > 0f)
            {
                _parlamaKalan -= dt;
                Parlama(ParlamaGucu * Mathf.Clamp01(_parlamaKalan / ParlamaSuresi));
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
            float o = 1f - Mathf.Clamp01(_olumKalan / OlumSuresi);
            // İtme başta hızlı, sonda durgun; küçülme başta yavaş, sonda hızlıdır: gövde silinmez, çöker.
            transform.position += _olumItme * ((1f - o) * 2f * dt / OlumSuresi);
            transform.rotation = Quaternion.AngleAxis(OlumDevrilme * o * (2f - o), _olumEksen) * _olumDonus;
            float en = 1f + 0.10f * Mathf.Sin(Mathf.Min(o * 3f, 1f) * Mathf.PI) - o * o * o;
            float boy = Mathf.Max(0f, 1f - o * o);
            transform.localScale = Vector3.Scale(temelOlcek, new Vector3(Mathf.Max(en, 0.02f), Mathf.Max(boy, 0.02f), Mathf.Max(en, 0.02f)));
            if (_olumKalan <= 0f) Destroy(gameObject);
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
            bool dolu = _guc > 0f || _uyari > 0f;
            if (_parlayan == null)
            {
                if (!dolu) return;
                _parlayan = rendererlar != null && rendererlar.Length > 0 ? rendererlar : GetComponentsInChildren<Renderer>();
            }
            if (_parlamaBlok == null) _parlamaBlok = new MaterialPropertyBlock();
            _parlamaBlok.SetFloat(HitFlashId, _guc);
            _parlamaBlok.SetFloat(UyariId, _uyari);
            for (int i = 0; i < _parlayan.Length; i++)
            {
                if (_parlayan[i] == null || !(_parlayan[i] is MeshRenderer || _parlayan[i] is SkinnedMeshRenderer)) continue;
                // Blok kalkınca SRP Batcher yeniden devreye girer.
                _parlayan[i].SetPropertyBlock(dolu ? _parlamaBlok : null);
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

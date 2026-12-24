using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>Fener jeneratörü ve bölge kapısı. Kuralı değiştirmez; simülasyon durumunu gösterir.</summary>
    public sealed partial class BolgeJeneratorGorunumu : MonoBehaviour
    {
        [SerializeField] private Material pirincMat;
        [SerializeField] private Material camMat;
        [SerializeField] private Material isikMat;
        [SerializeField] private TMP_FontAsset font;
        [Tooltip("Çekirdeğin çevresindeki sıcak hale (SoftDisc).")]
        [SerializeField] private Material haleMat;
        [SerializeField] private Light isik;
        [Header("Gövdesi sahnede duran jeneratör (kademeli harita)")]
        [SerializeField] private bool govdeSahnede;
        [Tooltip("Sahnedeki sıcak hale: dolumla büyür")]
        [SerializeField] private Transform sahneHalesi;
        [Tooltip("0: taban borusunun yarıçapı")]
        [SerializeField] private float dolumYaricap;
        [SerializeField] private float etiketYukseklik = 3.0f;
        [Header("Sefer: her jeneratörün kendi görünümü")]
        [Tooltip("SektorHaritasi.Jeneratorler sırası; -1: haritanın tek jeneratörü")]
        [SerializeField] private int sira = -1;
        [Tooltip("Ödül simgeleri: JeneratorOdulu sırası (can, Polen)")]
        [SerializeField] private Sprite[] odulSimgeleri = System.Array.Empty<Sprite>();
        [Tooltip("Uyanınca yanan güvenli halkanın zemindeki ışığı")]
        [SerializeField] private Renderer guvenliIsik;
        [Tooltip("Oyuncu bundan uzaktayken nokta ışığı söner: aynı anda en çok biri yanar")]
        [SerializeField] private float isikMenzili = 20.5f;

        /// <summary>Yalnız görünüm: çarpışma ve dolum yarıçapı simülasyondadır.</summary>
        private const float GovdeOlcek = 1.4f;
        // Kapağın tepesi 1,86 birimdedir; yazı kuşatma nabzında ve kenara kayınca da ona değmez.
        private const float IsikNefes = 0.055f;
        /// <summary>Gövdeyi çevreleyen zemindeki pirinç boru (menü 22); dolum çemberi tam üstünde yanar.</summary>
        public const float TabanHalkaYaricap = 1.28f;
        private const float DolumYukseklik = 0.052f;
        // Dolum kameraya bakan yandan başlar: ilk saniyeler gövdenin arkasında kalmaz.
        private const float DolumBaslangic = 220f;
        private const float EtiketKenarPayi = 0.03f;

        private const int HalkaParca = 48;
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color Nane = new Color32(0x67, 0xE5, 0xC8, 0xFF);
        private static readonly Color Mercan = new Color32(0xFF, 0x4F, 0x5A, 0xFF);
        private static readonly Color Pirinc = new Color32(0xB8, 0x92, 0x4E, 0xFF);
        private static readonly Color DolumBos = new Color32(0x30, 0x2A, 0x20, 0xFF);
        private static readonly Color DolumAmber = new Color32(0xFF, 0xA8, 0x36, 0xFF);
        private static readonly Color DolumAltin = new Color32(0xFF, 0xDC, 0x86, 0xFF);

        private GameObject _kok;
        private Transform _jenerator;
        private Transform _cekirdek;
        private Transform _hale;
        private Vector3 _haleOlcek;
        private LineRenderer _dolumYatak, _dolum;
        private Camera _kamera;
        private float _isikSiddet = -1f;
        private bool _sahneYerHazir;
        private Vector3 _haleTemelYer, _isikTemelYer;
        private float _kivilcimSayac, _nefesSayac;
        private Transform _kapi;
        private LineRenderer _alanHalkasi;
        private LineRenderer _kapiIsigi;
        private Transform _solKanat, _sagKanat, _solPano, _sagPano;
        private VfxHalka _isikHavuzu;
        private Transform _odul;
        private Transform _odulElmas;
        private TextMeshPro _etiket;
        private Material _cizgiMat;
        private float _yaricap;
        private bool _acik;
        private bool _hazir;
        private int _sonYuzde = -1;
        private JeneratorDurumu _d;
        private SpriteRenderer _odulSimge;
        private float _guvenliGuc, _yakinlik = 1f;
        private MaterialPropertyBlock _guvenliBlok;
        private static readonly int RenkId = Shader.PropertyToID("_BaseColor");

        private bool SeferMi => sira >= 0;

        /// <summary>Her koşu başında yeniden kurar.</summary>
        public void Kur(DalgaSavasSimulasyonu sim, GameObject govdePrefab = null)
        {
            Temizle();
            _acik = false;
            _sonYuzde = -1;
            _d = SeferMi && sira < sim.Jeneratorler.Count ? sim.Jeneratorler[sira] : sim.Jeneratorler[0];
            _yaricap = sim.JeneratorErisimi;
            CanliKur();
            if (_cizgiMat == null) _cizgiMat = new Material(Shader.Find("Sprites/Default"));

            _kok = new GameObject("BolgeJenerator");

            _jenerator = new GameObject("FenerJeneratoru").transform;
            _jenerator.SetParent(_kok.transform, false);
            _jenerator.position = ZeminYuksekligi.Yer(_d.Konum);

            if (govdeSahnede)
            {
                _cekirdek = Grup("Cekirdek", _jenerator, Vector3.zero);
                if (!_sahneYerHazir)
                {
                    if (sahneHalesi != null) _haleTemelYer = sahneHalesi.localPosition;
                    if (isik != null) _isikTemelYer = isik.transform.localPosition;
                    _sahneYerHazir = true;
                }
            }
            else if (govdePrefab != null)
            {
                Instantiate(govdePrefab, _jenerator, false);
                _cekirdek = Grup("Cekirdek", _jenerator, Vector3.zero);
            }
            else
            {
                GeciciGovde();
            }

            _kamera = Camera.main;
            HaleKur();
            DolumKur();

            _alanHalkasi = Cizgi("AlanHalkasi", _jenerator, 0.06f);
            YayCiz(_alanHalkasi, _yaricap, 1f, 0.05f);
            Renklendir(_alanHalkasi, Safran, 0.35f);

            var yazi = new GameObject("Etiket");
            yazi.transform.SetParent(_jenerator, false);
            yazi.transform.localPosition = new Vector3(0f, etiketYukseklik, 0f);
            if (_kamera != null) yazi.transform.rotation = _kamera.transform.rotation;
            _etiket = yazi.AddComponent<TextMeshPro>();
            if (font != null) _etiket.font = font;
            _etiket.fontSize = 3.4f;
            _etiket.fontStyle = FontStyles.Bold;
            _etiket.alignment = TextAlignmentOptions.Center;
            _etiket.color = new Color(1f, 0.95f, 0.82f);
            _etiket.sortingOrder = 5; // parlayan bakır hatların ve yön okunun üstünde okunur
            _etiket.text = sim.SektorAkisiVar || govdeSahnede ? string.Empty : "FENERİ YAK";
            _hazir = !sim.SektorAkisiVar;
            if (SeferMi) OdulEtiketiKur(sim.Sabitler.JeneratorEkPolen);
            // Kayıttan devamda yanmış jeneratör yanık açılır.
            if (SeferMi && _d.Tamamlandi) { _acik = true; Renklendir(_alanHalkasi, Pirinc, 0.25f); OdulEtiketi(false); }
            GuvenliYaz(_acik ? 1f : 0f);

            _isikHavuzu = VfxHalka.Olustur("IsikHavuzu", _jenerator);
            _isikHavuzu.transform.localPosition = new Vector3(0f, 0.03f, 0f);

            if (sim.KapiVar) KapiKur(sim.Sabitler.BolgeSinirY, sim.ArenaYariGenislik);
            else _kapi = null;
            if (sira <= 0) OdulKur(ZeminYuksekligi.Yer(sim.OdulKonum), sim.Sabitler.OdulYaricap);
            else _odul = _odulElmas = null;
        }

        // Ödül simgesi yazının üstünde durur: yaklaşan oyuncu ne kazanacağını kuşatmadan önce bilir.
        private void OdulEtiketiKur(int ekPolen)
        {
            _etiket.fontSize = 2.5f;
            _etiket.text = _d.Odul == JeneratorOdulu.CanYenileme ? "TAM CAN + KART" : $"+{ekPolen} POLEN + KART";
            int o = (int)_d.Odul;
            _odulSimge = null;
            if (o >= odulSimgeleri.Length || odulSimgeleri[o] == null) return;
            _odulSimge = new GameObject("OdulSimgesi").AddComponent<SpriteRenderer>();
            _odulSimge.transform.SetParent(_etiket.transform, false);
            _odulSimge.sprite = odulSimgeleri[o];
            _odulSimge.sortingOrder = 5;
            _odulSimge.transform.localPosition = new Vector3(0f, 0.5f, 0f);
            _odulSimge.transform.localScale = Vector3.one * (0.62f / Mathf.Max(0.01f, _odulSimge.sprite.bounds.size.y));
        }

        private void OdulEtiketi(bool acik)
        {
            if (!acik) _etiket.text = string.Empty;
            if (_odulSimge != null) _odulSimge.gameObject.SetActive(acik);
        }

        private void GuvenliYaz(float guc)
        {
            _guvenliGuc = guc;
            if (guvenliIsik == null) return;
            guvenliIsik.enabled = guc > 0.01f;
            if (_guvenliBlok == null) _guvenliBlok = new MaterialPropertyBlock();
            _guvenliBlok.SetColor(RenkId, new Color(1f, 1f, 1f, guc));
            guvenliIsik.SetPropertyBlock(_guvenliBlok);
        }

        // Kameraya dönük sıcak hale: gerçek ışığın mobildeki ucuz hacmi.
        private void HaleKur()
        {
            _hale = sahneHalesi;
            if (_hale != null)
            {
                if (_haleOlcek == Vector3.zero) _haleOlcek = _hale.localScale;
                return;
            }
            if (haleMat == null) return;
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(q.GetComponent<Collider>());
            q.name = "Hale";
            q.transform.SetParent(_jenerator, false);
            q.transform.localPosition = new Vector3(0f, 0.68f * GovdeOlcek, 0f);
            if (Camera.main != null) q.transform.rotation = Camera.main.transform.rotation;
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = haleMat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows = false;
            _hale = q.transform;
        }

        // Dolum çemberi taban borusunun üstünde yere yatık durur: ekran kenarında kesilen bir çubuk kalmaz.
        private void DolumKur()
        {
            _dolumYatak = UyariHatti.CizgiKur("DolumYatagi", _jenerator, 2);
            _dolumYatak.widthMultiplier = 0.15f;
            // Dolmamış kısım taban borusunu karartır; parlak yay ondan net ayrılır.
            Renklendir(_dolumYatak, DolumBos, 0.86f);
            DolumCiz(_dolumYatak, 1f);
            _dolum = UyariHatti.CizgiKur("DolumCemberi", _jenerator, 3);
            _dolum.widthMultiplier = 0.12f;
            _dolumYatak.enabled = false;
            _dolum.enabled = false;
        }

        private void DolumCiz(LineRenderer lr, float oran)
        {
            int parca = Mathf.Max(1, Mathf.CeilToInt(HalkaParca * oran));
            Vector3 merkez = _jenerator.position;
            float r = dolumYaricap > 0f ? dolumYaricap : TabanHalkaYaricap;
            lr.positionCount = parca + 1;
            for (int i = 0; i <= parca; i++)
            {
                float a = (DolumBaslangic + 360f * oran * i / parca) * Mathf.Deg2Rad;
                lr.SetPosition(i, new Vector3(merkez.x + Mathf.Sin(a) * r, merkez.y + DolumYukseklik, merkez.z + Mathf.Cos(a) * r));
            }
        }

        // Yalnız kuşatma veya şarj sürerken görünür.
        private void DolumGuncelle(bool suruyor, float oran, float nabiz)
        {
            _dolumYatak.enabled = suruyor;
            _dolum.enabled = suruyor && oran > 0.004f;
            if (!_dolum.enabled) return;
            DolumCiz(_dolum, oran);
            Color uc = Color.Lerp(DolumAmber, DolumAltin, 0.45f + 0.55f * oran) * nabiz;
            uc.a = 1f;
            _dolum.startColor = DolumAmber;
            _dolum.endColor = uc;
        }

        // Yazı jeneratörün üstünde durur; jeneratör kenara yaklaşınca harfler ekranın içinde kalır, gövde çıkınca gizlenir.
        private void EtiketYerlestir()
        {
            bool dolu = _etiket.text.Length > 0;
            if (_kamera == null || !dolu) { _etiket.enabled = dolu; return; }
            Transform k = _kamera.transform;
            Vector3 yer = _jenerator.position + Vector3.up * etiketYukseklik;
            Vector3 v = _kamera.WorldToViewportPoint(yer);
            float yariBoy = v.z * Mathf.Tan(_kamera.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float yari = _etiket.preferredWidth * 0.5f / (2f * yariBoy * Mathf.Max(_kamera.aspect, 0.2f)) + EtiketKenarPayi;
            _etiket.enabled = v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f;
            if (!_etiket.enabled) return;
            float x = Mathf.Clamp(v.x, yari, Mathf.Max(yari, 1f - yari));
            _etiket.transform.SetPositionAndRotation(yer + k.right * ((x - v.x) * 2f * yariBoy * _kamera.aspect), k.rotation);
        }

        private void IsikGuncelle(float oran, float nabiz, float gerilim)
        {
            float titreme = gerilim > 0f && !OyuncuProfili.AzHareket ? Mathf.Sin(Time.time * 22f) * 0.12f * gerilim : 0f;
            if (_hale != null)
            {
                float haleCarpan = (sahneHalesi != null ? (0.92f + 0.34f * oran + 0.32f * gerilim) : (2.5f + 1.3f * oran + 0.65f * gerilim)) * (nabiz + titreme * 0.5f);
                _hale.localScale = sahneHalesi != null ? _haleOlcek * haleCarpan : Vector3.one * haleCarpan;
            }
            if (isik == null) return;
            if (_isikSiddet < 0f) _isikSiddet = isik.intensity;
            float gucCarpan = Mathf.Lerp(0.85f, 1.55f, oran) + 0.60f * gerilim + titreme + CanliIsik();
            isik.intensity = _isikSiddet * gucCarpan * nabiz * _yakinlik;
        }

        private void TitresimGuncelle(DalgaSavasSimulasyonu sim, float gerilim)
        {
            Vector3 temelYer = ZeminYuksekligi.Yer(_d.Konum);
            if (gerilim <= 0f || OyuncuProfili.AzHareket)
            {
                _jenerator.position = temelYer;
                if (_sahneYerHazir)
                {
                    if (sahneHalesi != null) sahneHalesi.localPosition = _haleTemelYer;
                    if (isik != null) isik.transform.localPosition = _isikTemelYer;
                }
                _kivilcimSayac = 0f;
                return;
            }
            float amp = 0.045f * gerilim;
            float t = Time.time;
            var sars = new Vector3(Mathf.Sin(t * 53f) * amp, Mathf.Cos(t * 41f) * amp * 0.4f, Mathf.Sin(t * 47f) * amp);
            _jenerator.position = temelYer + sars;
            if (_sahneYerHazir)
            {
                if (sahneHalesi != null) sahneHalesi.localPosition = _haleTemelYer + sars;
                if (isik != null) isik.transform.localPosition = _isikTemelYer + sars;
            }
            if (VurusIsiklari.Aktif != null)
            {
                _kivilcimSayac -= Time.deltaTime;
                if (_kivilcimSayac <= 0f)
                {
                    _kivilcimSayac = Random.Range(0.22f, 0.38f);
                    VurusIsiklari.Aktif.KivilcimSac(temelYer + Vector3.up * 1.4f, Vector3.up * 1.5f, 3, DolumAltin, 2.8f, 0.028f);
                }
            }
        }

        // Model yuvası boşken kullanılan geçici siluet: pirinç taban, cam fanus, sıcak çekirdek, kapak.
        private void GeciciGovde()
        {
            Transform govde = Grup("Govde", _jenerator, Vector3.zero);
            govde.localScale = Vector3.one * GovdeOlcek;
            Parca(PrimitiveType.Cylinder, govde, pirincMat, new Vector3(0f, 0.07f, 0f), new Vector3(0.95f, 0.07f, 0.95f));
            Parca(PrimitiveType.Cylinder, govde, pirincMat, new Vector3(0f, 0.22f, 0f), new Vector3(0.66f, 0.09f, 0.66f));
            _cekirdek = Parca(PrimitiveType.Sphere, govde, isikMat, new Vector3(0f, 0.68f, 0f), Vector3.one * 0.26f);
            Parca(PrimitiveType.Sphere, govde, camMat, new Vector3(0f, 0.68f, 0f), new Vector3(0.62f, 0.72f, 0.62f));
            for (int i = 0; i < 4; i++)
            {
                float a = (i * 90f + 45f) * Mathf.Deg2Rad;
                // Ayaklar: geniş oturan taban, uzaktan okunan ağır siluet.
                Parca(PrimitiveType.Cube, govde, pirincMat,
                    new Vector3(Mathf.Cos(a) * 0.46f, 0.1f, Mathf.Sin(a) * 0.46f), new Vector3(0.2f, 0.2f, 0.2f)).localRotation = Quaternion.Euler(0f, 45f - i * 90f, 0f);
                Parca(PrimitiveType.Cylinder, govde, pirincMat,
                    new Vector3(Mathf.Cos(a) * 0.34f, 0.68f, Mathf.Sin(a) * 0.34f), new Vector3(0.06f, 0.4f, 0.06f));
            }
            Parca(PrimitiveType.Cylinder, govde, pirincMat, new Vector3(0f, 1.11f, 0f), new Vector3(0.5f, 0.06f, 0.5f));
            Parca(PrimitiveType.Sphere, govde, pirincMat, new Vector3(0f, 1.24f, 0f), Vector3.one * 0.18f);
        }

        public void OdulToplandi()
        {
            if (_odul == null) return;
            SokHalkasi(_odul.position, 2.2f, Safran);
            _odul.DOScale(0f, 0.3f).SetEase(Ease.InBack).OnComplete(() => _odul.gameObject.SetActive(false));
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            if (_kok == null) return;

            // Sırası gelmeyen jeneratör şarj göstermez; tek jeneratörlü haritada hep etkin olandır.
            bool etkin = _d == sim.AktifJenerator;
            float oran = etkin ? sim.JeneratorSarjOrani : _d.Tamamlandi ? 1f : 0f;
            bool suruyor = _d.Uyandi && !_d.Tamamlandi;
            float gerilim = suruyor ? Mathf.InverseLerp(SeferMi ? TempoEsigi : 0.80f, 1.0f, oran) : 0f;
            CanliDurum(oran);
            float nabiz = 1f + Mathf.Sin(SeferMi ? _nabizFaz : Time.time * (_d.Uyandi ? Mathf.Lerp(8f, 14f, gerilim) : 2.5f)) * (0.08f + 0.05f * gerilim);
            _cekirdek.localScale = Vector3.one * (0.30f + 0.24f * oran) * nabiz;
            _yakinlik = 1f;
            if (SeferMi && isik != null)
            {
                _yakinlik = Mathf.InverseLerp(isikMenzili, isikMenzili - 5f, SimVektor2.Mesafe(sim.OyuncuKonum, _d.Konum));
                isik.enabled = _yakinlik > 0f;
            }
            // Seferde kuşatma baştan canlıdır: ışık derin soluk alır, çekirdekten köz yükselir.
            bool canli = SeferMi && suruyor && !OyuncuProfili.AzHareket;
            float nefes = OyuncuProfili.AzHareket ? 1f : canli ? 1.10f + Mathf.Lerp(0.12f, 0.27f, _tempo) * Mathf.Sin(_nabizFaz) : 1f + IsikNefes * AtmosferAkisi.Nefes(Time.time, 2.6f);
            IsikGuncelle(_d.Tamamlandi ? 1f : oran, nefes, gerilim);
            if (canli && VurusIsiklari.Aktif != null && (_nefesSayac -= Time.deltaTime) <= 0f)
            {
                _nefesSayac = Mathf.Lerp(0.42f, 0.24f, oran);
                VurusIsiklari.Aktif.JeneratorNefesi(_jenerator.position, oran);
            }
            TitresimGuncelle(sim, gerilim);
            DolumGuncelle(suruyor, oran, nabiz);

            if (_d.Tamamlandi)
            {
                if (!_acik) Ac(sim.Sabitler.SokYaricap, sira <= 0 && !sim.OdulAlindi);
                if (SeferMi && _guvenliGuc < 1f) GuvenliYaz(Mathf.MoveTowards(_guvenliGuc, 1f, Time.deltaTime * 1.6f));
                if (_odulElmas != null)
                {
                    _odulElmas.localPosition = new Vector3(0f, 1.15f + Mathf.Sin(Time.time * 3f) * 0.18f, 0f);
                    _odulElmas.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World);
                }
                return;
            }

            // 4. dalgaya kadar uyur: soluk halka, etiket yok. Hazır olunca eşik parlar.
            if (!_hazir && etkin && sim.JeneratorHazir)
            {
                _hazir = true;
                // Orman'da aynı sözü üst şerit söyler; dünyada yalnız dolum yüzdesi yazılır.
                if (!SeferMi) _etiket.text = govdeSahnede ? string.Empty : "FENERİ YAK";
                _jenerator.DOPunchScale(Vector3.one * 0.18f, 0.4f, 5, 0.6f);
            }
            // Alan sınırı dolum sırasında geri çekilir: zeminde tek belirgin çember dolumdur.
            Renklendir(_alanHalkasi, Safran, etkin && sim.JeneratorHazir ? 0.55f + 0.4f * Mathf.PingPong(Time.time * 1.6f, 1f) : suruyor ? 0.16f : _hazir ? 0.35f : 0.12f);
            float yogunluk = suruyor ? (0.05f + 0.20f * oran) * nabiz : 0f;
            _isikHavuzu.Ciz(0f, _yaricap * (0.7f + 0.3f * oran), 360f,
                new Color(1f, 0.8f, 0.35f, yogunluk), new Color(1f, 0.72f, 0.18f, yogunluk * 0.45f), new Color(1f, 0.72f, 0.18f, 0f));
            int yuzde = Mathf.FloorToInt(oran * 100f);
            if (_d.Uyandi && yuzde != _sonYuzde)
            {
                _sonYuzde = yuzde;
                if (_odulSimge != null) _odulSimge.gameObject.SetActive(false);
                _etiket.SetText("FENER %{0}", yuzde);
            }
        }

        // Kamera LateUpdate'te oturur; yazı ondan bir kare geride kalsa da kenar payı bunu örter.
        private void LateUpdate()
        {
            if (_kok != null && _etiket != null) EtiketYerlestir();
        }

        private void Ac(float sokYaricap, bool odulVar)
        {
            _acik = true;
            _parilti = 1f;
            OdulEtiketi(false);
            Renklendir(_alanHalkasi, Pirinc, 0.25f);
            _jenerator.DOPunchScale(Vector3.one * 0.22f, 0.45f, 6, 0.6f);
            if (VurusIsiklari.Aktif == null) SokHalkasi(_jenerator.position, sokYaricap, Safran);
            if (_kapi != null)
            {
                _kapiIsigi.enabled = false;
                // Kanatlar yana kayar, sonra bütün geçit zemine iner: sınır kalktığı için duvar kalmaz.
                KanatAc(_solKanat, -1.6f);
                KanatAc(_sagKanat, 1.6f);
                _solPano.DOMoveY(-1.5f, 0.5f).SetDelay(0.15f).SetEase(Ease.InBack);
                _sagPano.DOMoveY(-1.5f, 0.5f).SetDelay(0.15f).SetEase(Ease.InBack);
            }
            if (!odulVar) return;
            _odul.gameObject.SetActive(true);
            _odul.localScale = Vector3.zero;
            _odul.DOScale(1f, 0.4f).SetDelay(0.35f).SetEase(Ease.OutBack);
        }

        private static void KanatAc(Transform kanat, float kayma)
        {
            DOTween.Sequence().SetTarget(kanat)
                .Append(kanat.DOLocalMoveX(kanat.localPosition.x + kayma, 0.45f).SetEase(Ease.InOutCubic))
                .Append(kanat.DOLocalMoveY(-2f, 0.3f).SetEase(Ease.InCubic));
        }

        private void SokHalkasi(Vector3 merkez, float yaricap, Color renk)
        {
            VfxHalka h = VfxHalka.Olustur("SokDalgasi", _kok.transform);
            h.transform.position = ZeminYuksekligi.Oturt(merkez, 0.15f);
            Color ic = renk; ic.a = 0f;
            Color dis = renk; dis.a = 0.7f;
            h.Ciz(yaricap * 0.55f, yaricap, 360f, ic, new Color(1f, 0.97f, 0.85f, 0.95f), dis);
            h.Oynat(0.45f, 0.15f);
        }

        // Sera geçidi: iki yanda cam pano, ortada pirinç kemer ve iki cam kanat.
        private void KapiKur(float z, float yariGenislik)
        {
            _kapi = new GameObject("BolgeKapisi").transform;
            _kapi.SetParent(_kok.transform, false);
            _kapi.position = new Vector3(0f, 0f, z);

            const float gecitYari = 1.5f;
            _solPano = Grup("SolPano", _kapi, Vector3.zero);
            _sagPano = Grup("SagPano", _kapi, Vector3.zero);
            PanoKur(_solPano, -yariGenislik, -gecitYari);
            PanoKur(_sagPano, gecitYari, yariGenislik);

            _solKanat = Grup("SolKanat", _kapi, new Vector3(-gecitYari * 0.5f, 0f, 0f));
            _sagKanat = Grup("SagKanat", _kapi, new Vector3(gecitYari * 0.5f, 0f, 0f));
            KanatKur(_solKanat, gecitYari, 1f);
            KanatKur(_sagKanat, gecitYari, -1f);

            // Kemer dikmeleri açılıştan sonra da kalır: geçidin yeri okunur.
            for (int i = -1; i <= 1; i += 2)
            {
                Parca(PrimitiveType.Cylinder, _kapi, pirincMat, new Vector3(i * (gecitYari + 0.12f), 0.85f, 0f), new Vector3(0.24f, 0.85f, 0.24f));
                Parca(PrimitiveType.Sphere, _kapi, isikMat, new Vector3(i * (gecitYari + 0.12f), 1.82f, 0f), Vector3.one * 0.3f);
            }

            _kapiIsigi = Cizgi("KapiIsigi", _kapi, 0.09f);
            _kapiIsigi.positionCount = 2;
            _kapiIsigi.SetPosition(0, new Vector3(-yariGenislik, 0.95f, -0.12f));
            _kapiIsigi.SetPosition(1, new Vector3(yariGenislik, 0.95f, -0.12f));
            Renklendir(_kapiIsigi, Mercan, 0.8f);
        }

        private void PanoKur(Transform kok, float x0, float x1)
        {
            float genislik = x1 - x0;
            float orta = (x0 + x1) * 0.5f;
            Parca(PrimitiveType.Cube, kok, camMat, new Vector3(orta, 0.45f, 0f), new Vector3(genislik, 0.66f, 0.05f));
            Parca(PrimitiveType.Cube, kok, pirincMat, new Vector3(orta, 0.08f, 0f), new Vector3(genislik, 0.16f, 0.18f));
            Parca(PrimitiveType.Cube, kok, pirincMat, new Vector3(orta, 0.82f, 0f), new Vector3(genislik, 0.09f, 0.12f));
            int dikme = Mathf.Max(2, Mathf.RoundToInt(genislik) + 1);
            for (int i = 0; i < dikme; i++)
            {
                float x = Mathf.Lerp(x0, x1, i / (float)(dikme - 1));
                Parca(PrimitiveType.Cube, kok, pirincMat, new Vector3(x, 0.45f, 0f), new Vector3(0.09f, 0.82f, 0.14f));
            }
        }

        private void KanatKur(Transform kanat, float genislik, float icYon)
        {
            Parca(PrimitiveType.Cube, kanat, camMat, new Vector3(0f, 0.62f, 0f), new Vector3(genislik - 0.1f, 1.05f, 0.05f));
            for (int i = 0; i < 3; i++)
            {
                Parca(PrimitiveType.Cube, kanat, pirincMat, new Vector3(0f, 0.1f + i * 0.54f, 0f), new Vector3(genislik - 0.06f, 0.11f, 0.14f));
            }
            for (int i = -1; i <= 1; i += 2)
            {
                Parca(PrimitiveType.Cube, kanat, pirincMat, new Vector3(i * (genislik * 0.5f - 0.07f), 0.64f, 0f), new Vector3(0.11f, 1.18f, 0.14f));
            }
            Parca(PrimitiveType.Sphere, kanat, isikMat, new Vector3(icYon * (genislik * 0.5f - 0.2f), 0.64f, -0.12f), Vector3.one * 0.18f);
        }

        private void OdulKur(Vector3 konum, float yaricap)
        {
            _odul = Grup("SeraOdulu", _kok.transform, konum);
            Parca(PrimitiveType.Cylinder, _odul, pirincMat, new Vector3(0f, 0.08f, 0f), new Vector3(0.8f, 0.08f, 0.8f));
            _odulElmas = Parca(PrimitiveType.Cube, _odul, isikMat, new Vector3(0f, 1.15f, 0f), Vector3.one * 0.42f);
            _odulElmas.localRotation = Quaternion.Euler(45f, 0f, 45f);

            VfxHalka halka = VfxHalka.Olustur("Halka", _odul);
            halka.transform.localPosition = new Vector3(0f, 0.04f, 0f);
            Color bos = Safran; bos.a = 0f;
            halka.Ciz(yaricap * 0.55f, yaricap * 1.15f, 360f, bos, Safran, bos);

            LineRenderer isin = Cizgi("Isin", _odul, 0.45f);
            isin.positionCount = 2;
            isin.SetPosition(0, new Vector3(0f, 0.2f, 0f));
            isin.SetPosition(1, new Vector3(0f, 3.4f, 0f));
            Color alt = Safran; alt.a = 0.6f;
            isin.startColor = alt;
            isin.endColor = bos;

            var yazi = new GameObject("Etiket").AddComponent<TextMeshPro>();
            yazi.transform.SetParent(_odul, false);
            yazi.transform.localPosition = new Vector3(0f, 1.95f, 0f);
            if (Camera.main != null) yazi.transform.rotation = Camera.main.transform.rotation;
            if (font != null) yazi.font = font;
            yazi.fontSize = 3.4f;
            yazi.fontStyle = FontStyles.Bold;
            yazi.alignment = TextAlignmentOptions.Center;
            yazi.color = Safran;
            yazi.text = "ÖDÜL";
            _odul.gameObject.SetActive(false);
        }

        private static Transform Grup(string ad, Transform ebeveyn, Vector3 konum)
        {
            Transform t = new GameObject(ad).transform;
            t.SetParent(ebeveyn, false);
            t.localPosition = konum;
            return t;
        }

        private static Transform Parca(PrimitiveType tip, Transform ebeveyn, Material mat, Vector3 konum, Vector3 olcek)
        {
            GameObject go = GameObject.CreatePrimitive(tip);
            Destroy(go.GetComponent<Collider>());
            go.transform.SetParent(ebeveyn, false);
            go.transform.localPosition = konum;
            go.transform.localScale = olcek;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go.transform;
        }

        private LineRenderer Cizgi(string ad, Transform ebeveyn, float genislik)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(ebeveyn, false);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = false;
            lr.widthMultiplier = genislik;
            lr.numCapVertices = 3;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sharedMaterial = _cizgiMat;
            return lr;
        }

        private static void Renklendir(LineRenderer lr, Color renk, float saydamlik)
        {
            renk.a = saydamlik;
            lr.startColor = renk;
            lr.endColor = renk;
        }

        private static void YayCiz(LineRenderer lr, float yaricap, float oran, float yukseklik)
        {
            int parca = oran <= 0f ? 0 : Mathf.Max(1, Mathf.CeilToInt(HalkaParca * oran));
            lr.positionCount = parca == 0 ? 0 : parca + 1;
            for (int i = 0; i <= parca && parca > 0; i++)
            {
                float a = (i / (float)parca) * oran * Mathf.PI * 2f;
                lr.SetPosition(i, new Vector3(Mathf.Sin(a) * yaricap, yukseklik, Mathf.Cos(a) * yaricap));
            }
        }

        private void Temizle()
        {
            if (_sahneYerHazir)
            {
                if (sahneHalesi != null) sahneHalesi.localPosition = _haleTemelYer;
                if (isik != null) isik.transform.localPosition = _isikTemelYer;
            }
            if (_kok == null) return;
            if (_jenerator != null) _jenerator.DOKill();
            foreach (Transform t in _kok.GetComponentsInChildren<Transform>(true)) t.DOKill();
            _kok.SetActive(false);
            Destroy(_kok);
            _kok = null;
        }

        private void OnDestroy()
        {
            Temizle();
            if (_cizgiMat != null) Destroy(_cizgiMat);
        }
    }
}

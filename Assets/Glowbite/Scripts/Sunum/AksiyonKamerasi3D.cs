using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(Camera))]
    public sealed class AksiyonKamerasi3D : MonoBehaviour
    {
        [SerializeField] private Transform takipHedefi;
        [SerializeField] private bool ortografikKullan = true;
        [SerializeField] private float hedefYatayGenislik = 12.0f;
        [SerializeField] private float egimDerece = 48f;
        [SerializeField] private float sapmaDerece = 40f;
        [Tooltip("Yalnız ortografik kamerada; perspektifte uzaklık görüş genişliğinden hesaplanır.")]
        [SerializeField] private float mesafe = 22f;
        [SerializeField] private float odakZOfset = 1.2f;
        [SerializeField] private float takipYumusaklik = 7.5f;
        [Tooltip("Dikey açı. Dar açı + uzak kamera: perspektif bozulması azdır, sahne maket gibi okunur.")]
        [SerializeField] private float fov = 24f;
        [Tooltip("Sisin odak uzaklığından sonra başladığı ve bittiği yer")]
        [SerializeField] private Vector2 sisPayi = new Vector2(4f, 50f);

        [Tooltip("Gölge menzilinin odak uzaklığından sonraki payı")]
        [SerializeField] private float golgePayi = 26f;
        [SerializeField, Range(0f, 1f)] private float sarsintiCarpani = 1f;

        [Header("Zemin Sınırı")]
        [SerializeField] private bool sinirKisitla = true;
        [SerializeField] private Vector2 zeminMinXZ = new Vector2(-17.8f, -25.8f);
        [SerializeField] private Vector2 zeminMaxXZ = new Vector2(17.8f, 25.8f);
        [SerializeField] private float kenarGuvenlikPayi = 0.65f;

        private Camera _cam;
        private Vector3 _sarsintiOfset, _darbe, _darbeHizi;
        private Vector3 _tok;
        private float _yakin, _yakinOran, _yakinSure, _yakinGecen = 9f, _tokSiddet, _tokSure, _tokGecen = 9f;
        private Vector3 _yumusakOdak;
        private float _golgeOnceki = -1f;

        /// <summary>Y ekseni dönüşü; joystick yönü bu açıyla dünyaya çevrilir.</summary>
        public float SapmaDerece => sapmaDerece;

        private Vector3 IleriYatay => Quaternion.Euler(0f, sapmaDerece, 0f) * Vector3.forward;

        // Hedef tam takip edilir: adil doğuşun "görüş dışı" hesabı (SavasSabitleri.Gorus*) buna dayanır.
        private Vector3 OdakHedefi(Vector3 p) => ZeminYuksekligi.Oturt(p, 0.3f) + IleriYatay * odakZOfset;

        // Perspektifte ekranın üstü zeminde altından daha uzağa bakar. Odak o farkın yarısı kadar geri çekilir;
        // görünen zemin aralığı ortografik kameradaki gibi GorusIleri çevresinde ortalı kalır.
        private float PerspektifMesafe => hedefYatayGenislik / (2f * Mathf.Max(_cam.aspect, 0.35f)) / Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad);

        private float PerspektifKaymasi()
        {
            float h = PerspektifMesafe * Mathf.Sin(egimDerece * Mathf.Deg2Rad);
            float orta = h / Mathf.Tan(egimDerece * Mathf.Deg2Rad);
            float ust = h / Mathf.Tan((egimDerece - fov * 0.5f) * Mathf.Deg2Rad) - orta;
            float alt = orta - h / Mathf.Tan((egimDerece + fov * 0.5f) * Mathf.Deg2Rad);
            return (ust - alt) * 0.5f;
        }

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            HedefeAnindaOdaklan();
        }

        private void LateUpdate()
        {
            if (takipHedefi != null)
            {
                Vector3 hedef = OdakKisitla(OdakHedefi(takipHedefi.position));
                _yumusakOdak = Vector3.Lerp(_yumusakOdak, hedef, 1f - Mathf.Exp(-takipYumusaklik * Time.deltaTime));
            }
            _yumusakOdak = OdakKisitla(_yumusakOdak);
            DarbeIlerlet(Mathf.Min(Time.deltaTime, 0.033f));
            VurguIlerlet(Time.deltaTime);
            KonumUygula();
        }

        // Sönümlü yay: vuruş yönünde sert itilir, bir kez geri sekip durur.
        private void DarbeIlerlet(float dt)
        {
            if (_darbe == Vector3.zero && _darbeHizi == Vector3.zero) return;
            _darbeHizi += (-900f * _darbe - 34f * _darbeHizi) * dt;
            _darbe += _darbeHizi * dt;
            if (_darbe.sqrMagnitude < 1e-6f && _darbeHizi.sqrMagnitude < 1e-4f) _darbe = _darbeHizi = Vector3.zero;
        }

        /// <summary>Yönlü darbe: kamera vuruşun geldiği yönden uzağa itilir. Az hareket ayarında kapalıdır.</summary>
        public void Darbe(Vector3 yon, float siddet)
        {
            yon.y = 0f;
            if (OyuncuProfili.AzHareket || yon.sqrMagnitude < 0.0001f) return;
            _darbeHizi = yon.normalized * (siddet * 60f * sarsintiCarpani);
        }

        private const float DurtmeTavani = 0.20f;

        /// <summary>Yönlü mikro dürtme: üst üste gelen vuruşlar toplanır ama tavanı aşmaz. Az hareket ayarında kapalıdır.</summary>
        public void Durt(Vector3 yon, float siddet)
        {
            yon.y = 0f;
            if (OyuncuProfili.AzHareket || yon.sqrMagnitude < 0.0001f) return;
            _darbeHizi = Vector3.ClampMagnitude(_darbeHizi + yon.normalized * (siddet * 60f * sarsintiCarpani), DurtmeTavani * 60f);
        }

        /// <summary>Kısa yakınlaşma ve yumuşak geri oturma. Oran: odak uzaklığının payı.</summary>
        public void Yakinlas(float oran, float sure)
        {
            if (OyuncuProfili.AzHareket) return;
            _yakinOran = oran;
            _yakinSure = sure;
            _yakinGecen = 0f;
        }

        /// <summary>Tok, düşük frekanslı sarsıntı: ağır gövdenin yere oturuşu. Rastgele titreme içermez.</summary>
        public void TokSars(float siddet, float sure)
        {
            if (OyuncuProfili.AzHareket) return;
            _tokSiddet = siddet * sarsintiCarpani;
            _tokSure = sure;
            _tokGecen = 0f;
        }

        private void VurguIlerlet(float dt)
        {
            _yakin = 0f;
            if (_yakinGecen < _yakinSure)
            {
                _yakinGecen += dt;
                float t = Mathf.Clamp01(_yakinGecen / _yakinSure);
                _yakin = _yakinOran * (t < 0.35f ? 1f - (1f - t / 0.35f) * (1f - t / 0.35f) : Mathf.SmoothStep(1f, 0f, (t - 0.35f) / 0.65f));
            }
            _tok = Vector3.zero;
            if (_tokGecen >= _tokSure) return;
            _tokGecen += dt;
            float u = Mathf.Clamp01(_tokGecen / _tokSure), sonme = (1f - u) * (1f - u) * _tokSiddet;
            _tok = transform.up * (-Mathf.Sin(_tokGecen * 50f) * sonme) + transform.right * (Mathf.Sin(_tokGecen * 31f) * 0.35f * sonme);
        }

        public void HedefeAnindaOdaklan()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            _yumusakOdak = OdakHedefi(takipHedefi != null ? takipHedefi.position : Vector3.zero);
            _yumusakOdak = OdakKisitla(_yumusakOdak);
            KonumUygula();
        }

        private Vector3 OdakKisitla(Vector3 odak)
        {
            if (!sinirKisitla) return odak;
            if (_cam == null) _cam = GetComponent<Camera>();
            if (_cam == null || !ortografikKullan) return odak;

            float aspect = Mathf.Max(_cam.aspect, 0.35f);
            float orthoSize = hedefYatayGenislik / (2f * aspect);
            float sinEgim = Mathf.Max(0.2f, Mathf.Sin(egimDerece * Mathf.Deg2Rad));
            float tanEgim = Mathf.Max(0.2f, Mathf.Tan(egimDerece * Mathf.Deg2Rad));
            float yariEn = hedefYatayGenislik * 0.5f;
            float yariBoy = orthoSize / sinEgim;
            // Görüş alanı zeminde dönük bir dikdörtgendir; sınır onun eksen hizalı kutusuna göre tutulur.
            float cos = Mathf.Abs(Mathf.Cos(sapmaDerece * Mathf.Deg2Rad));
            float sin = Mathf.Abs(Mathf.Sin(sapmaDerece * Mathf.Deg2Rad));
            float yariX = cos * yariEn + sin * yariBoy;
            float yariZ = sin * yariEn + cos * yariBoy;
            Vector3 ofset = IleriYatay * (odak.y / tanEgim);

            float minX = zeminMinXZ.x + yariX + kenarGuvenlikPayi - ofset.x;
            float maxX = zeminMaxXZ.x - yariX - kenarGuvenlikPayi - ofset.x;
            float minZ = zeminMinXZ.y + yariZ + kenarGuvenlikPayi - ofset.z;
            float maxZ = zeminMaxXZ.y - yariZ - kenarGuvenlikPayi - ofset.z;

            odak.x = minX <= maxX ? Mathf.Clamp(odak.x, minX, maxX) : (zeminMinXZ.x + zeminMaxXZ.x) * 0.5f - ofset.x;
            odak.z = minZ <= maxZ ? Mathf.Clamp(odak.z, minZ, maxZ) : (zeminMinXZ.y + zeminMaxXZ.y) * 0.5f - ofset.z;
            return odak;
        }

        /// <summary>
        /// Perspektifte görüş ekranın üstünde adil doğuş dikdörtgeninden (SavasSabitleri.Gorus*) geniştir. Kenar
        /// girişinden doğan gövde görünür alana düşüyorsa onu en kısa yoldan ekranın dışına taşıyan farkı verir;
        /// dışarıdaysa sıfırdır. Yalnız çizim içindir, simülasyon konumu değişmez.
        /// </summary>
        public Vector3 GorusDisiFarki(Vector3 yer, float yariCap, float boy)
        {
            if (_cam == null) return Vector3.zero;
            Vector3 sag = transform.right, ileri = IleriYatay;
            float yan = _cam.WorldToViewportPoint(yer).x < 0.5f ? -1f : 1f;
            const float Adim = 0.1f, Tavan = 3.5f;
            for (float s = 0f; s <= Tavan; s += Adim)
            {
                Vector3 y = yer + sag * (yan * s);
                if (Disarida(y, sag, ileri, yariCap, boy)) return y - yer;
                Vector3 z = yer + ileri * s;
                if (Disarida(z, sag, ileri, yariCap, boy)) return z - yer;
                // Çok uzun ekranda (9:21) alt kenar da kural dikdörtgeninden biraz taşar.
                Vector3 a = yer - ileri * s;
                if (Disarida(a, sag, ileri, yariCap, boy)) return a - yer;
            }
            return Vector3.zero;
        }

        private bool Disarida(Vector3 yer, Vector3 sag, Vector3 ileri, float r, float boy)
        {
            return _cam.WorldToViewportPoint(yer + sag * r).x < 0f || _cam.WorldToViewportPoint(yer - sag * r).x > 1f ||
                   _cam.WorldToViewportPoint(yer - ileri * r).y > 1f || _cam.WorldToViewportPoint(yer + ileri * r + Vector3.up * boy).y < 0f;
        }

        public void KonumUygula()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            _cam.orthographic = ortografikKullan;
            float uzaklik = mesafe;
            Vector3 odak = _yumusakOdak = OdakKisitla(_yumusakOdak);
            if (ortografikKullan)
            {
                float aspect = Mathf.Max(_cam.aspect, 0.35f);
                _cam.orthographicSize = hedefYatayGenislik / (2f * aspect);
            }
            else
            {
                _cam.fieldOfView = fov;
                uzaklik = PerspektifMesafe;
                odak -= IleriYatay * PerspektifKaymasi();
                DerinlikAyarla(uzaklik);
            }

            Quaternion donus = Quaternion.Euler(egimDerece, sapmaDerece, 0f);
            transform.rotation = donus;
            transform.position = odak - donus * Vector3.forward * (uzaklik * (1f - _yakin)) + _sarsintiOfset + _darbe + _tok;
        }

        // Uzaklık ekran oranıyla değişir: kırpma düzlemleri, sis ve gölge menzili onu izler.
        private void DerinlikAyarla(float uzaklik)
        {
            _cam.nearClipPlane = uzaklik * 0.55f;
            _cam.farClipPlane = uzaklik + 70f;
            RenderSettings.fogStartDistance = uzaklik + sisPayi.x;
            RenderSettings.fogEndDistance = uzaklik + sisPayi.y;
            if (!Application.isPlaying || !(GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp)) return;
            if (_golgeOnceki < 0f) _golgeOnceki = urp.shadowDistance;
            float menzil = uzaklik + golgePayi;
            if (!Mathf.Approximately(urp.shadowDistance, menzil)) urp.shadowDistance = menzil;
        }

        // Gölge menzili ortak ayardır; sahneden çıkınca eski değerine döner.
        private void OnDisable()
        {
            if (_golgeOnceki >= 0f && GraphicsSettings.currentRenderPipeline is UniversalRenderPipelineAsset urp) urp.shadowDistance = _golgeOnceki;
            _golgeOnceki = -1f;
        }

        public void Sars(float siddet = 0.22f, float sure = 0.14f)
        {
            if (OyuncuProfili.AzHareket)
            {
                DOTween.Kill(this);
                _sarsintiOfset = Vector3.zero;
                return;
            }

            DOTween.Kill(this);
            DOTween.Shake(
                () => _sarsintiOfset,
                v => _sarsintiOfset = v,
                sure,
                siddet * sarsintiCarpani,
                18,
                90f,
                true).SetTarget(this).OnComplete(() => _sarsintiOfset = Vector3.zero);
        }
    }
}

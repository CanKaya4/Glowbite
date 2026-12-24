using UnityEngine;

namespace Glowbite.Sunum
{
    // Canlı çekirdek: uyanınca kalkıp hızlanan taş, nefes alan cam kafes. Yalnız çizilir; dolum simülasyondan okunur.
    public sealed partial class BolgeJeneratorGorunumu
    {
        [Header("Canlı çekirdek (menü 23). Boş: çekirdek yerinde durur")]
        [SerializeField] private Renderer canliCekirdek;
        [SerializeField] private Renderer camKafes;

        private const float UyanisSuresi = 0.45f, Kalkis = 0.17f, SakinKalkis = 0.09f;
        // Derece/sn: kuşatma, son çeyrek, yanmış.
        private const float KusatmaDonus = 150f, SonDonus = 470f, SakinDonus = 24f;
        /// <summary>Dolumun bu payından sonra çekirdek ve ışık nabzı hızlanır.</summary>
        private const float TempoEsigi = 0.75f;
        private static readonly Color CamParlak = new Color(1.95f, 1.62f, 0.92f);
        private static readonly int IsimaId = Shader.PropertyToID("_EmissionColor");

        private MaterialPropertyBlock _canliBlok;
        private Vector3 _canliYer;
        private Quaternion _canliDonus;
        private Color _camRenk, _isima;
        private bool _canliHazir, _uyandi;
        private float _uyanis, _donusHizi, _donusAci, _kalkis, _parilti, _tempo, _nabizFaz;

        private void CanliKur()
        {
            _uyandi = _d.Uyandi;
            _uyanis = _uyandi ? 9f : 0f;
            _parilti = _tempo = _nabizFaz = _donusAci = 0f;
            _kalkis = _d.Tamamlandi ? SakinKalkis : _uyandi ? Kalkis : 0f;
            _donusHizi = _d.Tamamlandi ? SakinDonus : _uyandi ? KusatmaDonus : 0f;
            if (canliCekirdek == null || _canliHazir) return;
            _canliHazir = true;
            _canliBlok = new MaterialPropertyBlock();
            _canliYer = canliCekirdek.transform.localPosition;
            _canliDonus = canliCekirdek.transform.localRotation;
            _isima = canliCekirdek.sharedMaterial.GetColor(IsimaId);
            _camRenk = camKafes.sharedMaterial.GetColor(RenkId);
        }

        private void CanliDurum(float oran)
        {
            if (_d.Uyandi && !_uyandi) { _uyandi = true; _uyanis = 0f; }
            _tempo = _d.Uyandi && !_d.Tamamlandi ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(TempoEsigi, 0.92f, oran)) : 0f;
            // Sıklık değişirken faz birikir; zamanla çarpılsa nabız titrerdi.
            _nabizFaz += Time.deltaTime * (_d.Tamamlandi ? 1.5f : Mathf.Lerp(4.6f, 11.5f, _tempo));
        }

        // Kart paneli açıkken de sürer: tamamlanma parıltısı donup kalmaz.
        private void Update()
        {
            if (!_canliHazir || _kok == null) return;
            float dt = Time.deltaTime;
            bool az = OyuncuProfili.AzHareket, bitti = _d.Tamamlandi;
            if (_uyandi) _uyanis += dt;
            _parilti = Mathf.MoveTowards(_parilti, 0f, dt / 0.34f);
            float k = _uyandi ? Mathf.Clamp01(_uyanis / UyanisSuresi) : 0f;

            // Hafif taşıp oturan kalkış; yandıktan sonra ağır ağır alçalır.
            float asma = az ? 0f : 1.5f, t = k - 1f;
            float hedefYer = bitti ? SakinKalkis : _uyandi ? Kalkis * (1f + (asma + 1f) * t * t * t + asma * t * t) : 0f;
            _kalkis = bitti ? Mathf.Lerp(hedefYer, _kalkis, Mathf.Exp(-1.6f * dt)) : hedefYer;

            float hedefHiz = !_uyandi ? 0f : bitti ? SakinDonus : Mathf.Lerp(KusatmaDonus, SonDonus, _tempo) * k * k;
            _donusHizi = bitti ? Mathf.Lerp(hedefHiz, _donusHizi, Mathf.Exp(-2.4f * dt)) : Mathf.MoveTowards(_donusHizi, hedefHiz, 520f * dt);
            _donusAci = Mathf.Repeat(_donusAci + _donusHizi * (az ? 0.35f : 1f) * dt, 360f);
            float salinim = _uyandi && !az ? 0.018f * Mathf.Sin(Time.time * 2.3f) * k : 0f;
            canliCekirdek.transform.SetLocalPositionAndRotation(_canliYer + Vector3.up * (_kalkis + salinim), Quaternion.AngleAxis(_donusAci, Vector3.up) * _canliDonus);

            // Cam: uykuda sönük, uyanınca kabarıp nefes alır, son çeyrekte belirgin atar, sonunda sakinleşir.
            float nabiz = 0.5f + 0.5f * Mathf.Sin(_nabizFaz), genlik = az ? 0.25f : 1f, cak = _parilti * _parilti * (az ? 0.45f : 1f);
            float kabar = Mathf.Sin(Mathf.PI * k) * genlik;
            float guc = !_uyandi ? 0.8f : bitti ? 1.45f + 0.20f * nabiz * genlik : Mathf.Lerp(0.8f, 1.35f, k) + 1.5f * kabar + (0.45f + 1.05f * _tempo) * nabiz * genlik * k;
            Color cam = Color.Lerp(_camRenk, CamParlak, Mathf.Clamp01(0.16f * _tempo * nabiz + 0.35f * kabar + cak));
            cam.a = Mathf.Min(0.92f, _camRenk.a * guc + 0.72f * cak);
            _canliBlok.Clear();
            _canliBlok.SetColor(RenkId, cam);
            camKafes.SetPropertyBlock(_canliBlok);

            float isima = !_uyandi ? 0.62f : bitti ? 0.92f : Mathf.Lerp(0.62f, 0.86f + 0.14f * nabiz, k);
            Color c = _isima * isima;
            c.g += 0.45f * cak;
            c.b += 0.60f * cak;
            c.a = 1f;
            _canliBlok.Clear();
            _canliBlok.SetColor(IsimaId, c);
            canliCekirdek.SetPropertyBlock(_canliBlok);
        }

        /// <summary>Nokta ışığına eklenen pay: uyanışta kabarma, tamamlanınca kısa keskin parıltı.</summary>
        private float CanliIsik()
        {
            if (!_canliHazir) return 0f;
            float k = _uyandi ? Mathf.Clamp01(_uyanis / UyanisSuresi) : 0f;
            return (0.55f * Mathf.Sin(Mathf.PI * k) + 0.85f * _parilti * _parilti) * (OyuncuProfili.AzHareket ? 0.4f : 1f);
        }
    }
}

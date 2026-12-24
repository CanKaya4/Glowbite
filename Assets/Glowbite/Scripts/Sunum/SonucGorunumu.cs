using System;
using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>Zafer / Düştü ekranını doldurur. Ödül hesabı simülasyondan gelir; burada yalnız gösterilir.</summary>
    public sealed class SonucGorunumu : MonoBehaviour
    {
        private static readonly Color ZaferRengi = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color YenilgiRengi = new Color32(0xF3, 0x80, 0x5E, 0xFF);

        [SerializeField] private TMP_Text baslik;
        [SerializeField] private TMP_Text altBilgi;
        [SerializeField] private TMP_Text dalga;
        [SerializeField] private TMP_Text dusman;
        [SerializeField] private TMP_Text jenerator;
        [SerializeField] private TMP_Text zafer;
        [SerializeField] private TMP_Text sera;
        [SerializeField] private GameObject seraSatir;
        [SerializeField] private TMP_Text toplam;
        [SerializeField] private TMP_Text cuzdan;
        [SerializeField] private GameObject yeniBolumRozet;
        [SerializeField] private TMP_Text yeniBolumYazi;
        [SerializeField] private ModernButonEfekti kayitButon;
        [SerializeField] private TMP_Text kayitYazi;
        [SerializeField] private TMP_Text tekrarYazi;

        // Sıradaki ödül satırı çalışma anında kurulur; istenmeyen sahnede panel eski yerleşiminde kalır.
        private static readonly string[] YukseltmeAdlari = { "Hasar", "Menzil ve hız", "Can" };
        private static readonly string[] SaksiAdlari = { "Altın Filiz", "Nane Yaprağı", "Altın Çiçek" };
        private static readonly Color CubukZemin = new Color(1f, 0.93f, 0.78f, 0.16f);
        private const float SiradakiPay = 76f, CubukEn = 640f, CubukBoy = 10f;
        private TMP_Text _siradakiYazi;
        private RectTransform _siradakiCubuk;
        private GameObject _altinSatir, _intikamSatir;
        private TMP_Text _altinYazi, _intikamYazi;

        /// <summary>Yenilgide "kayıttan devam" seçildi.</summary>
        public event Action KayittanDevamTiklandi;

        private void Awake()
        {
            if (kayitButon != null) kayitButon.Tiklandi += () => KayittanDevamTiklandi?.Invoke();
        }

        /// <param name="kayitDalgasi">Devam edilebilecek dalga; kayıt yoksa 0.</param>
        public void Goster(bool kazandi, KosuOdulu odul, string kosuBilgisi, int cuzdandakiPolen, string acilanBolum, int kayitDalgasi = 0, SiradakiOdul? siradaki = null, string kayitMetni = null)
        {
            bool devam = !kazandi && kayitDalgasi > 0;
            if (kayitButon != null) kayitButon.gameObject.SetActive(devam);
            if (kayitYazi != null) kayitYazi.text = kayitMetni ?? $"{kayitDalgasi}. DALGADAN DEVAM";
            if (tekrarYazi != null) tekrarYazi.text = devam ? "YENİ KOŞU" : "TEKRAR OYNA";
            baslik.text = kazandi ? "ZAFER!" : "DÜŞTÜ";
            baslik.color = kazandi ? ZaferRengi : YenilgiRengi;
            altBilgi.text = kosuBilgisi;
            dalga.text = $"+{odul.Dalga}";
            dusman.text = $"+{odul.Dusman}";
            jenerator.text = $"+{odul.Jenerator}";
            zafer.text = $"+{odul.Zafer + odul.BolumEki}";
            sera.text = $"+{odul.SeraEki}";
            seraSatir.SetActive(odul.SeraEki > 0);
            AltinGoster(odul.Altin, odul.Kesif);
            IntikamGoster(odul.Intikam);
            toplam.text = $"+{odul.Toplam} Polen";
            cuzdan.text = $"Cüzdanda {cuzdandakiPolen} Polen";

            bool acildi = kazandi && !string.IsNullOrEmpty(acilanBolum);
            yeniBolumRozet.SetActive(acildi);
            if (acildi) yeniBolumYazi.text = $"Yeni bölüm açıldı: {acilanBolum}";
            if (siradaki.HasValue) SiradakiGoster(siradaki.Value);
        }

        // Toplam, görünen kalemlerle tutsun diye altın ve keşif ayrı satırdır; Sera satırının kopyasıdır.
        private void AltinGoster(int altin, int kesif)
        {
            int ek = altin + kesif;
            if (_altinSatir == null)
            {
                if (ek <= 0) return;
                _altinSatir = Instantiate(seraSatir, seraSatir.transform.parent);
                _altinSatir.name = "AltinSatir";
                _altinSatir.transform.SetSiblingIndex(seraSatir.transform.GetSiblingIndex() + 1);
                _altinYazi = _altinSatir.transform.Find(sera.name).GetComponent<TMP_Text>();
            }
            foreach (TMP_Text t in _altinSatir.GetComponentsInChildren<TMP_Text>(true))
                if (t != _altinYazi) t.text = kesif <= 0 ? "Altın Ateşböceği" : altin <= 0 ? "Keşif" : "Altın ve Keşif";
            _altinSatir.SetActive(ek > 0);
            _altinYazi.text = $"+{ek}";
        }

        private void IntikamGoster(int intikam)
        {
            if (_intikamSatir == null && intikam > 0)
            {
                _intikamSatir = Instantiate(seraSatir, seraSatir.transform.parent);
                _intikamSatir.name = "IntikamSatir";
                _intikamSatir.transform.SetSiblingIndex((_altinSatir != null ? _altinSatir : seraSatir).transform.GetSiblingIndex() + 1);
                _intikamYazi = _intikamSatir.transform.Find(sera.name).GetComponent<TMP_Text>();
                foreach (TMP_Text t in _intikamSatir.GetComponentsInChildren<TMP_Text>(true))
                {
                    if (t != _intikamYazi) t.text = "İntikam";
                    t.color = ZaferRengi;
                }
            }
            if (_intikamSatir != null)
            {
                _intikamSatir.SetActive(intikam > 0);
                _intikamYazi.text = $"+{intikam}";
            }
            // Birden çok ek satır döküm kutusuna sığsın diye aralık daralır.
            int ek = (seraSatir.activeSelf ? 1 : 0) + (_altinSatir != null && _altinSatir.activeSelf ? 1 : 0) + (intikam > 0 ? 1 : 0);
            if (seraSatir.transform.parent.TryGetComponent(out VerticalLayoutGroup duzen)) duzen.spacing = ek > 2 ? -15f : ek > 1 ? -9f : 0f;
        }

        private void SiradakiGoster(SiradakiOdul s)
        {
            if (_siradakiYazi == null)
            {
                if (s.Tur == SiradakiOdulTuru.Yok) return;
                SiradakiKur();
            }
            bool var = s.Tur != SiradakiOdulTuru.Yok;
            _siradakiYazi.text = var ? SiradakiMetni(s) : "Atölye ve saksılar tamam";
            _siradakiCubuk.DOKill();
            _siradakiCubuk.sizeDelta = new Vector2(0f, CubukBoy);
            _siradakiCubuk.DOSizeDelta(new Vector2(CubukEn * Mathf.Clamp01(s.Oran), CubukBoy), 0.7f).SetDelay(0.25f).SetEase(Ease.OutCubic).SetUpdate(true);
        }

        private static string SiradakiMetni(SiradakiOdul s)
        {
            switch (s.Tur)
            {
                case SiradakiOdulTuru.SeraDalga: return $"Sıradaki: {SaksiAdlari[s.Sira - 1]} saksısı  •  {s.Kalan} dalga kaldı";
                case SiradakiOdulTuru.SeraZafer: return $"Sıradaki: {SaksiAdlari[s.Sira - 1]} saksısı  •  ilk zaferle açılır";
                default:
                    string ad = $"{YukseltmeAdlari[(int)s.Yukseltme]} {s.Sira}. seviye";
                    return s.Kalan > 0 ? $"Sıradaki: {ad}  •  {s.Kalan} Polen kaldı" : $"Atölye'de hazır: {ad}";
            }
        }

        // Kart biraz uzar, cüzdanın altındaki rozet ve butonlar aynı aralıkla aşağı kayar.
        private void SiradakiKur()
        {
            var kart = (RectTransform)cuzdan.transform.parent;
            RectTransform cuzdanYer = cuzdan.rectTransform;
            float sinir = cuzdanYer.anchoredPosition.y;
            foreach (Transform t in kart)
            {
                var r = (RectTransform)t;
                if (r != cuzdanYer && r.anchorMin == cuzdanYer.anchorMin && r.anchorMax == cuzdanYer.anchorMax && r.anchoredPosition.y < sinir)
                    r.anchoredPosition -= new Vector2(0f, SiradakiPay);
            }
            kart.sizeDelta += new Vector2(0f, SiradakiPay);

            _siradakiYazi = Instantiate(cuzdan, kart);
            _siradakiYazi.name = "SiradakiOdul";
            _siradakiYazi.color = ZaferRengi;
            _siradakiYazi.rectTransform.anchoredPosition = new Vector2(cuzdanYer.anchoredPosition.x, sinir - 46f);

            RectTransform zemin = Cubuk("SiradakiZemin", kart, CubukZemin);
            zemin.anchorMin = zemin.anchorMax = new Vector2(0.5f, 1f);
            zemin.pivot = new Vector2(0.5f, 1f);
            zemin.anchoredPosition = new Vector2(0f, sinir - 94f);
            zemin.sizeDelta = new Vector2(CubukEn, CubukBoy);
            _siradakiCubuk = Cubuk("Dolgu", zemin, ZaferRengi);
            _siradakiCubuk.anchorMin = _siradakiCubuk.anchorMax = _siradakiCubuk.pivot = new Vector2(0f, 0.5f);
            _siradakiCubuk.anchoredPosition = Vector2.zero;
        }

        private static RectTransform Cubuk(string ad, Transform ebeveyn, Color renk)
        {
            var img = new GameObject(ad, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(ebeveyn, false);
            img.color = renk;
            img.raycastTarget = false;
            return img.rectTransform;
        }

        private void OnDestroy()
        {
            if (_siradakiCubuk != null) _siradakiCubuk.DOKill();
        }
    }
}

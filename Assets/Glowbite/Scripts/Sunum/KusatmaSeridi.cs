using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Kuşatma açılışının uyarı şeridi: üst-ortada yandan kayarak girer, bakır çizgileri açılır ve öbür yana kayıp söner.
    /// Toplam 2 sn. Oyunu durdurmaz, dokunuş yutmaz, savaş alanını örtmez.
    /// </summary>
    public sealed class KusatmaSeridi : MonoBehaviour
    {
        public const float Sure = 2.0f;
        private const float Giris = 0.30f, Cikis = 0.36f, En = 1000f, Boy = 104f, Yer = -204f;

        private static readonly Color Bakir = new Color32(0xFF, 0x9A, 0x4A, 0xFF);
        private static readonly Color Krem = new Color32(0xFF, 0xE9, 0xC4, 0xFF);
        private static readonly Color Kor = new Color32(0xFF, 0x72, 0x4C, 0xFF);
        private static Sprite _solanBant;

        private RectTransform _rect;
        private CanvasGroup _grup;
        private TextMeshProUGUI _baslik, _alt;
        private Image _ust, _altCizgi;
        private RectTransform _solBaklava, _sagBaklava;
        private Sequence _dizi;

        public static KusatmaSeridi Olustur(Transform ebeveyn, TMP_FontAsset font)
        {
            var go = new GameObject("KusatmaSeridi", typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(ebeveyn, false);
            var s = go.AddComponent<KusatmaSeridi>();
            s._rect = (RectTransform)go.transform;
            s._rect.anchorMin = s._rect.anchorMax = s._rect.pivot = new Vector2(0.5f, 1f);
            s._rect.sizeDelta = new Vector2(En, Boy);
            s._grup = go.GetComponent<CanvasGroup>();
            s._grup.blocksRaycasts = s._grup.interactable = false;

            // İki ucu saydama sönen koyu bant: kutu kenarı görünmez.
            s.Goruntu("Zemin", Vector2.zero, new Vector2(En, Boy), new Color(0.045f, 0.030f, 0.050f, 0.86f), SolanBant());
            s._ust = s.Goruntu("UstCizgi", new Vector2(0f, Boy * 0.5f - 2f), new Vector2(En * 0.82f, 3f), Bakir, SolanBant());
            s._altCizgi = s.Goruntu("AltCizgi", new Vector2(0f, -Boy * 0.5f + 2f), new Vector2(En * 0.82f, 3f), Bakir, SolanBant());
            s._solBaklava = s.Goruntu("SolBaklava", new Vector2(-En * 0.445f, 13f), new Vector2(15f, 15f), Kor, null).rectTransform;
            s._sagBaklava = s.Goruntu("SagBaklava", new Vector2(En * 0.445f, 13f), new Vector2(15f, 15f), Kor, null).rectTransform;
            s._baslik = s.Yazi("Baslik", font, 36f, new Vector2(0f, 13f), Krem);
            s._alt = s.Yazi("Sure", font, 22f, new Vector2(0f, -27f), Bakir);
            s._alt.characterSpacing = 6f;
            go.SetActive(false);
            return s;
        }

        public void Goster(string baslik, string alt)
        {
            _dizi?.Kill();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            _baslik.text = baslik;
            _alt.text = alt;
            bool az = OyuncuProfili.AzHareket;
            _grup.alpha = 0f;
            _rect.anchoredPosition = new Vector2(az ? 0f : -620f, Yer);
            _ust.transform.localScale = _altCizgi.transform.localScale = new Vector3(az ? 1f : 0f, 1f, 1f);
            _baslik.characterSpacing = az ? 3f : 20f;
            _solBaklava.localRotation = _sagBaklava.localRotation = Quaternion.Euler(0f, 0f, 45f);

            _dizi = DOTween.Sequence().SetTarget(this);
            _dizi.Append(DOTween.To(() => _grup.alpha, a => _grup.alpha = a, 1f, 0.16f));
            if (!az)
            {
                _dizi.Insert(0f, DOTween.To(() => _rect.anchoredPosition, p => _rect.anchoredPosition = p, new Vector2(0f, Yer), Giris).SetEase(Ease.OutCubic));
                _dizi.Insert(0.04f, DOTween.To(() => _baslik.characterSpacing, c => _baslik.characterSpacing = c, 3f, 0.42f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.14f, _ust.transform.DOScaleX(1f, 0.34f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.20f, _altCizgi.transform.DOScaleX(1f, 0.34f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.10f, _solBaklava.DOLocalRotate(new Vector3(0f, 0f, 225f), 0.6f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.10f, _sagBaklava.DOLocalRotate(new Vector3(0f, 0f, -135f), 0.6f).SetEase(Ease.OutCubic));
                // Tutuşta tek hafif nabız: şerit donuk durmaz.
                _dizi.Insert(0.62f, _baslik.transform.DOPunchScale(Vector3.one * 0.045f, 0.4f, 2, 0.4f));
                _dizi.Insert(Sure - Cikis, DOTween.To(() => _rect.anchoredPosition, p => _rect.anchoredPosition = p, new Vector2(420f, Yer), Cikis).SetEase(Ease.InCubic));
            }
            _dizi.Insert(Sure - Cikis, DOTween.To(() => _grup.alpha, a => _grup.alpha = a, 0f, Cikis).SetEase(Ease.InQuad));
            _dizi.OnComplete(() => gameObject.SetActive(false));
        }

        public void Gizle()
        {
            _dizi?.Kill();
            gameObject.SetActive(false);
        }

        private void OnDestroy() => _dizi?.Kill();

        private Image Goruntu(string ad, Vector2 yer, Vector2 boy, Color renk, Sprite sprite)
        {
            var i = new GameObject(ad, typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            i.transform.SetParent(transform, false);
            i.rectTransform.anchoredPosition = yer;
            i.rectTransform.sizeDelta = boy;
            i.sprite = sprite;
            i.color = renk;
            i.raycastTarget = false;
            return i;
        }

        private TextMeshProUGUI Yazi(string ad, TMP_FontAsset font, float boy, Vector2 yer, Color renk)
        {
            var y = new GameObject(ad, typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            y.transform.SetParent(transform, false);
            y.rectTransform.anchoredPosition = yer;
            y.rectTransform.sizeDelta = new Vector2(En, 48f);
            if (font != null) y.font = font;
            y.fontSize = boy;
            y.fontStyle = FontStyles.Bold;
            y.alignment = TextAlignmentOptions.Center;
            y.textWrappingMode = TextWrappingModes.NoWrap;
            y.overflowMode = TextOverflowModes.Overflow;
            y.color = renk;
            y.raycastTarget = false;
            return y;
        }

        private static Sprite SolanBant()
        {
            if (_solanBant != null) return _solanBant;
            const int n = 64;
            var doku = new Texture2D(n, 1, TextureFormat.RGBA32, false) { name = "KusatmaBandi", wrapMode = TextureWrapMode.Clamp };
            for (int x = 0; x < n; x++)
            {
                float u = Mathf.Abs((x + 0.5f) / n * 2f - 1f);
                doku.SetPixel(x, 0, new Color(1f, 1f, 1f, 1f - Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((u - 0.72f) / 0.28f))));
            }
            doku.Apply();
            _solanBant = Sprite.Create(doku, new Rect(0f, 0f, n, 1f), new Vector2(0.5f, 0.5f));
            return _solanBant;
        }
    }
}

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Evrim "Büyük Anı" şeridi: üst-ortada yol rengi çift çizgi ve pirinç baklavalarla açılır.
    /// Toplam ~1,15 sn. Time.timeScale'ı durdurmaz, dokunuş yutmaz, savaş alanını örtmez.
    /// </summary>
    public sealed class EvrimSeridi : MonoBehaviour
    {
        public const float Sure = 1.15f;
        private const float Giris = 0.22f, Cikis = 0.28f, En = 960f, Boy = 108f, Yer = -204f;

        private static readonly Color Krem = new Color32(0xFF, 0xF0, 0xCF, 0xFF);
        private static readonly Color SicakAltin = new Color32(0xFF, 0xC4, 0x5C, 0xFF);
        private static Sprite _solanBant;

        private RectTransform _rect;
        private CanvasGroup _grup;
        private TextMeshProUGUI _baslik, _alt;
        private Image _ust, _altCizgi, _solBaklava, _sagBaklava;
        private Sequence _dizi;

        public static EvrimSeridi Olustur(Transform ebeveyn, TMP_FontAsset font)
        {
            var go = new GameObject("EvrimSeridi", typeof(RectTransform), typeof(CanvasGroup));
            go.layer = ebeveyn.gameObject.layer;
            go.transform.SetParent(ebeveyn, false);
            var s = go.AddComponent<EvrimSeridi>();
            s._rect = (RectTransform)go.transform;
            s._rect.anchorMin = s._rect.anchorMax = s._rect.pivot = new Vector2(0.5f, 1f);
            s._rect.sizeDelta = new Vector2(En, Boy);
            s._grup = go.GetComponent<CanvasGroup>();
            s._grup.blocksRaycasts = s._grup.interactable = false;

            Sprite bant = SolanBant();
            s.Goruntu("Zemin", Vector2.zero, new Vector2(En, Boy), new Color(0.04f, 0.04f, 0.06f, 0.88f), bant);
            s._ust = s.Goruntu("UstCizgi", new Vector2(0f, Boy * 0.5f - 2f), new Vector2(En * 0.86f, 3.5f), SicakAltin, bant);
            s._altCizgi = s.Goruntu("AltCizgi", new Vector2(0f, -Boy * 0.5f + 2f), new Vector2(En * 0.86f, 3.5f), SicakAltin, bant);
            s._solBaklava = s.Goruntu("SolBaklava", new Vector2(-En * 0.425f, 12f), new Vector2(16f, 16f), SicakAltin, null);
            s._sagBaklava = s.Goruntu("SagBaklava", new Vector2(En * 0.425f, 12f), new Vector2(16f, 16f), SicakAltin, null);
            s._baslik = s.Yazi("Baslik", font, 37f, new Vector2(0f, 13f), Krem);
            s._alt = s.Yazi("Alt", font, 23f, new Vector2(0f, -26f), SicakAltin);
            s._alt.characterSpacing = 5f;
            go.SetActive(false);
            return s;
        }

        public void Goster(string baslik, string alt, Color yolRenk)
        {
            _dizi?.Kill();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            _baslik.text = baslik;
            _alt.text = alt;
            _ust.color = _altCizgi.color = yolRenk;
            _solBaklava.color = _sagBaklava.color = Color.Lerp(yolRenk, SicakAltin, 0.45f);
            _alt.color = Color.Lerp(yolRenk, Krem, 0.35f);

            bool az = OyuncuProfili.AzHareket;
            _grup.alpha = 0f;
            _rect.anchoredPosition = new Vector2(0f, az ? Yer : Yer + 24f);
            _rect.localScale = Vector3.one * (az ? 1f : 0.92f);
            _ust.transform.localScale = _altCizgi.transform.localScale = new Vector3(az ? 1f : 0f, 1f, 1f);
            _baslik.characterSpacing = az ? 3f : 16f;
            _solBaklava.rectTransform.localRotation = _sagBaklava.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);

            _dizi = DOTween.Sequence().SetTarget(this);
            _dizi.Append(DOTween.To(() => _grup.alpha, a => _grup.alpha = a, 1f, 0.14f));
            if (!az)
            {
                _dizi.Insert(0f, _rect.DOAnchorPosY(Yer, Giris).SetEase(Ease.OutBack, 1.25f));
                _dizi.Insert(0f, _rect.DOScale(1f, Giris).SetEase(Ease.OutCubic));
                _dizi.Insert(0.04f, DOTween.To(() => _baslik.characterSpacing, c => _baslik.characterSpacing = c, 3f, 0.34f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.08f, _ust.transform.DOScaleX(1f, 0.28f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.12f, _altCizgi.transform.DOScaleX(1f, 0.28f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.08f, _solBaklava.rectTransform.DOLocalRotate(new Vector3(0f, 0f, 225f), 0.50f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.08f, _sagBaklava.rectTransform.DOLocalRotate(new Vector3(0f, 0f, -135f), 0.50f).SetEase(Ease.OutCubic));
                _dizi.Insert(0.42f, _baslik.transform.DOPunchScale(Vector3.one * 0.055f, 0.28f, 2, 0.4f));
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
            var go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.layer = gameObject.layer;
            var i = go.GetComponent<Image>();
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
            var go = new GameObject(ad, typeof(RectTransform));
            go.layer = gameObject.layer;
            var y = go.AddComponent<TextMeshProUGUI>();
            y.transform.SetParent(transform, false);
            y.rectTransform.anchoredPosition = yer;
            y.rectTransform.sizeDelta = new Vector2(En, 50f);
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
            var doku = new Texture2D(n, 1, TextureFormat.RGBA32, false) { name = "EvrimBandi", wrapMode = TextureWrapMode.Clamp };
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

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>Güvenli alanın üst-orta bandında kısa bildirim. Dokunuş yutmaz.</summary>
    public sealed class HudBanner : MonoBehaviour
    {
        private CanvasGroup _grup;
        private RectTransform _rect;
        private TextMeshProUGUI _yazi;
        private Image _serit;
        private Sequence _dizi;

        public static HudBanner Olustur(Transform ebeveyn, TMP_FontAsset font, Sprite zemin)
        {
            var go = new GameObject("HudBanner", typeof(RectTransform), typeof(CanvasGroup), typeof(Image));
            go.transform.SetParent(ebeveyn, false);
            var b = go.AddComponent<HudBanner>();

            b._rect = (RectTransform)go.transform;
            b._rect.anchorMin = b._rect.anchorMax = new Vector2(0.5f, 1f);
            b._rect.pivot = new Vector2(0.5f, 1f);
            b._rect.sizeDelta = new Vector2(640f, 96f);

            var arka = go.GetComponent<Image>();
            arka.sprite = zemin;
            arka.type = zemin != null && zemin.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            arka.color = new Color32(0x14, 0x2C, 0x30, 0xEB);
            arka.raycastTarget = false;

            var serit = new GameObject("Serit", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            serit.transform.SetParent(go.transform, false);
            serit.rectTransform.anchorMin = new Vector2(0.14f, 0f);
            serit.rectTransform.anchorMax = new Vector2(0.86f, 0f);
            serit.rectTransform.sizeDelta = new Vector2(0f, 5f);
            serit.rectTransform.anchoredPosition = new Vector2(0f, 12f);
            serit.raycastTarget = false;
            b._serit = serit;

            b._yazi = new GameObject("Yazi", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            b._yazi.transform.SetParent(go.transform, false);
            b._yazi.rectTransform.anchorMin = Vector2.zero;
            b._yazi.rectTransform.anchorMax = Vector2.one;
            b._yazi.rectTransform.offsetMin = b._yazi.rectTransform.offsetMax = Vector2.zero;
            if (font != null) b._yazi.font = font;
            b._yazi.fontSize = 40f;
            b._yazi.fontStyle = FontStyles.Bold;
            b._yazi.alignment = TextAlignmentOptions.Center;
            b._yazi.raycastTarget = false;

            b._grup = go.GetComponent<CanvasGroup>();
            b._grup.blocksRaycasts = false;
            go.SetActive(false);
            return b;
        }

        public void Goster(string metin, Color renk)
        {
            _dizi?.Kill();
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
            _yazi.text = metin;
            _yazi.color = renk;
            _serit.color = renk;
            _grup.alpha = 0f;
            _rect.anchoredPosition = new Vector2(0f, -200f);

            _dizi = DOTween.Sequence();
            _dizi.Append(DOTween.To(() => _grup.alpha, a => _grup.alpha = a, 1f, 0.14f));
            _dizi.Join(DOTween.To(() => _rect.anchoredPosition, p => _rect.anchoredPosition = p, new Vector2(0f, -236f), 0.26f).SetEase(Ease.OutBack));
            _dizi.AppendInterval(1.4f);
            _dizi.Append(DOTween.To(() => _grup.alpha, a => _grup.alpha = a, 0f, 0.3f));
            _dizi.OnComplete(() => gameObject.SetActive(false));
        }

        public void Gizle()
        {
            _dizi?.Kill();
            gameObject.SetActive(false);
        }

        private void OnDestroy() => _dizi?.Kill();
    }
}

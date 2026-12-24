using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Sağ üstte sade altın zincir sayacı: "x5" ve altında kalan süreyi gösteren ince çizgi.
    /// Sayıyı simülasyon verir; zincir bitince sessizce söner, dokunuş yutmaz.
    /// </summary>
    public sealed class ZincirSayaci : MonoBehaviour
    {
        private static readonly Color AltinYazi = new Color32(0xFF, 0xD2, 0x6A, 0xFF);
        private static readonly Color OdulYazi = new Color32(0xFF, 0xF1, 0xC2, 0xFF);
        private const float CizgiBoy = 92f;

        private CanvasGroup _grup;
        private TextMeshProUGUI _yazi;
        private RectTransform _cizgi;
        private int _sayi = -1;
        private bool _gorunur;

        public static ZincirSayaci Olustur(Transform ebeveyn, TMP_FontAsset font)
        {
            var go = new GameObject("ZincirSayaci", typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(ebeveyn, false);
            var z = go.AddComponent<ZincirSayaci>();
            var r = (RectTransform)go.transform;
            r.anchorMin = r.anchorMax = new Vector2(1f, 1f);
            r.pivot = new Vector2(1f, 0.5f);
            r.sizeDelta = new Vector2(180f, 100f);
            r.anchoredPosition = new Vector2(-40f, -372f);

            z._yazi = new GameObject("Sayi", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            z._yazi.transform.SetParent(go.transform, false);
            RectTransform y = z._yazi.rectTransform;
            y.anchorMin = Vector2.zero;
            y.anchorMax = Vector2.one;
            y.offsetMin = new Vector2(0f, 14f);
            y.offsetMax = Vector2.zero;
            y.pivot = new Vector2(1f, 0.5f);
            if (font != null) z._yazi.font = font;
            z._yazi.fontSize = 66f;
            z._yazi.fontStyle = FontStyles.Bold;
            z._yazi.alignment = TextAlignmentOptions.MidlineRight;
            z._yazi.textWrappingMode = TextWrappingModes.NoWrap;
            z._yazi.color = AltinYazi;
            z._yazi.raycastTarget = false;

            var cizgi = new GameObject("Sure", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            cizgi.transform.SetParent(go.transform, false);
            cizgi.color = new Color(AltinYazi.r, AltinYazi.g, AltinYazi.b, 0.85f);
            cizgi.raycastTarget = false;
            z._cizgi = cizgi.rectTransform;
            z._cizgi.anchorMin = z._cizgi.anchorMax = z._cizgi.pivot = new Vector2(1f, 0f);
            z._cizgi.anchoredPosition = new Vector2(0f, 8f);
            z._cizgi.sizeDelta = new Vector2(CizgiBoy, 4f);

            z._grup = go.GetComponent<CanvasGroup>();
            z._grup.blocksRaycasts = z._grup.interactable = false;
            z._grup.alpha = 0f;
            return z;
        }

        public void Guncelle(bool gorunur, int sayi, float sureOrani, bool akis = false)
        {
            if (gorunur != _gorunur)
            {
                _gorunur = gorunur;
                _grup.DOKill();
                _grup.DOFade(gorunur ? 1f : 0f, gorunur ? 0.10f : 0.28f).SetUpdate(true);
            }
            if (!gorunur) return;
            _cizgi.sizeDelta = new Vector2(CizgiBoy * Mathf.Clamp01(sureOrani), 4f);
            if (sayi == _sayi) return;
            _sayi = sayi;
            // Akış sürerken saldırı ve yürüyüş hızlıdır: sayacın yanında yazar.
            _yazi.SetText(akis ? "<size=38%>AKIŞ </size>x{0}" : "x{0}", sayi);
            Vur(0.16f);
        }

        /// <summary>Her beşinci ölüm: sayı bir an parlar ve daha belirgin zıplar.</summary>
        public void OdulParlamasi()
        {
            Vur(0.34f);
            _yazi.DOKill();
            _yazi.color = OdulYazi;
            _yazi.DOColor(AltinYazi, 0.45f).SetEase(Ease.InQuad).SetUpdate(true);
        }

        public void Sifirla()
        {
            _grup.DOKill();
            _grup.alpha = 0f;
            _gorunur = false;
            _sayi = -1;
        }

        private void Vur(float miktar)
        {
            Transform t = _yazi.transform;
            t.DOKill();
            t.localScale = Vector3.one * (1f + (OyuncuProfili.AzHareket ? 0.06f : miktar));
            t.DOScale(1f, 0.22f).SetEase(Ease.OutBack).SetUpdate(true);
        }

        private void OnDestroy()
        {
            if (_grup != null) _grup.DOKill();
            if (_yazi == null) return;
            _yazi.DOKill();
            _yazi.transform.DOKill();
        }
    }
}

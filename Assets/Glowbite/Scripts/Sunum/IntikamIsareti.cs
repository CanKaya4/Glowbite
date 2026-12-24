using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// İntikam Böceği'nin üstündeki işaret: "İNTİKAM" yazısı, altında ince çizgi ve küçük baklava. Dünyadaki gövdeyi izler,
    /// dokunuş yutmaz. Yaklaştıkça belirginleşir; gövdenin çevresinde kızıl-altın köz süzülür.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public sealed class IntikamIsareti : MonoBehaviour
    {
        private static readonly Color Yazi = new Color32(0xFF, 0xC4, 0x5E, 0xFF);
        private static readonly Color Kizil = new Color32(0xFF, 0x5A, 0x3C, 0xFF);
        private const float KozAraligi = 0.11f, UstPay = 0.55f;

        private RectTransform _rect, _ebeveyn;
        private CanvasGroup _grup;
        private Canvas _tuval;
        private Camera _kamera;
        private Dusman3DKontrolcu _hedef;
        private float _alfa, _koz;

        public static IntikamIsareti Olustur(Transform ebeveyn, TMP_FontAsset font, Camera kamera)
        {
            var go = new GameObject("IntikamIsareti", typeof(RectTransform), typeof(CanvasGroup));
            go.transform.SetParent(ebeveyn, false);
            // HUD'un altında kalır: can ve bildirim örtülmez.
            go.transform.SetAsFirstSibling();
            var i = go.AddComponent<IntikamIsareti>();
            i._rect = (RectTransform)go.transform;
            i._ebeveyn = (RectTransform)ebeveyn;
            i._tuval = ebeveyn.GetComponentInParent<Canvas>().rootCanvas;
            i._kamera = kamera;
            i._rect.anchorMin = i._rect.anchorMax = new Vector2(0.5f, 0.5f);
            i._rect.pivot = new Vector2(0.5f, 0f);
            i._rect.sizeDelta = new Vector2(260f, 64f);

            var y = new GameObject("Yazi", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            y.transform.SetParent(go.transform, false);
            y.rectTransform.anchorMin = Vector2.zero;
            y.rectTransform.anchorMax = Vector2.one;
            y.rectTransform.offsetMin = new Vector2(0f, 22f);
            y.rectTransform.offsetMax = Vector2.zero;
            if (font != null) y.font = font;
            y.text = "İNTİKAM";
            y.fontSize = 32f;
            y.fontStyle = FontStyles.Bold;
            y.characterSpacing = 9f;
            y.alignment = TextAlignmentOptions.Center;
            y.textWrappingMode = TextWrappingModes.NoWrap;
            y.color = Yazi;
            y.raycastTarget = false;

            Cizgi(go.transform, new Vector2(-46f, 14f), new Vector2(56f, 2.5f), 0f, Kizil);
            Cizgi(go.transform, new Vector2(46f, 14f), new Vector2(56f, 2.5f), 0f, Kizil);
            Cizgi(go.transform, new Vector2(0f, 14f), new Vector2(12f, 12f), 45f, Yazi);

            i._grup = go.GetComponent<CanvasGroup>();
            i._grup.blocksRaycasts = i._grup.interactable = false;
            i._grup.alpha = 0f;
            return i;
        }

        private static void Cizgi(Transform ust, Vector2 yer, Vector2 boy, float aci, Color renk)
        {
            var img = new GameObject("Cizgi", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
            img.transform.SetParent(ust, false);
            img.color = renk;
            img.raycastTarget = false;
            RectTransform r = img.rectTransform;
            r.anchorMin = r.anchorMax = new Vector2(0.5f, 0f);
            r.anchoredPosition = yer;
            r.sizeDelta = boy;
            r.localRotation = Quaternion.Euler(0f, 0f, aci);
        }

        public void Izle(Dusman3DKontrolcu hedef)
        {
            _hedef = hedef;
            _alfa = 0f;
        }

        /// <summary>Yaklaşınca bir kez: işaret büyüyüp yerine oturur.</summary>
        public void Vurgula()
        {
            _rect.DOKill();
            _rect.localScale = Vector3.one * (OyuncuProfili.AzHareket ? 1.12f : 1.45f);
            _rect.DOScale(1f, 0.32f).SetEase(Ease.OutBack);
        }

        public void Birak() => _hedef = null;

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            bool acik = false;
            if (_hedef != null && _hedef.isActiveAndEnabled && _kamera != null)
            {
                _hedef.KabukOlcusu(out float tepe, out float yari);
                Vector3 govde = _hedef.transform.position;
                Vector3 e = _kamera.WorldToScreenPoint(govde + Vector3.up * (tepe + UstPay));
                acik = e.z > 0f && e.x > 0f && e.x < Screen.width && e.y > 0f && e.y < Screen.height * 0.9f;
                if (acik && RectTransformUtility.ScreenPointToLocalPointInRectangle(_ebeveyn, e, _tuval.renderMode == RenderMode.ScreenSpaceOverlay ? null : _tuval.worldCamera, out Vector2 yer))
                {
                    // Yerel nokta ebeveynin pivotuna göredir; işaret ortaya bağlıdır.
                    float sal = OyuncuProfili.AzHareket ? 0f : Mathf.Sin(Time.time * 2.6f) * 4f;
                    _rect.anchoredPosition = yer - _ebeveyn.rect.center + Vector2.up * sal;
                    _koz += dt;
                    if (_koz > KozAraligi && VurusIsiklari.Aktif != null)
                    {
                        _koz = 0f;
                        VurusIsiklari.Aktif.IntikamKozu(govde + Vector3.up * (tepe * 0.6f), yari);
                    }
                    VurusIsiklari.Aktif?.IntikamIsigi(govde + Vector3.up * (tepe * 0.7f), 0.8f + 0.2f * Mathf.Sin(Time.time * 4.2f));
                }
            }
            float hedefAlfa = acik ? 1f : 0f;
            if (Mathf.Approximately(_alfa, hedefAlfa)) return;
            _alfa = Mathf.MoveTowards(_alfa, hedefAlfa, dt * 5f);
            _grup.alpha = _alfa;
        }

        private void OnDestroy()
        {
            if (_rect != null) _rect.DOKill();
        }
    }
}

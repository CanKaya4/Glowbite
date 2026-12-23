using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static Glowbite.Sunum.ArayuzKurucu;

namespace Glowbite.Sunum
{
    /// <summary>
    /// İlk girişte ana menünün üstünde duran kısa açılış. Dokununca veya süre dolunca kalkar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class AcilisEkrani : MonoBehaviour, IPointerClickHandler
    {
        public const float OtomatikSureSn = 2.4f;
        private const float SolmaSn = 0.28f;

        private static bool _gosterildi;
        private CanvasGroup _grup;
        private bool _kapaniyor;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Sifirla() => _gosterildi = false;

        /// <summary>Oturumda bir kez gösterir; sahneye dönüşlerde null döner.</summary>
        public static AcilisEkrani Goster(Transform guvenliKok, TMP_FontAsset font, Sprite logo)
        {
            if (_gosterildi || guvenliKok == null) return null;
            _gosterildi = true;

            Image zemin = Resim("AcilisEkrani", guvenliKok, null, Murekkep, true);
            Doldur(zemin.rectTransform, 400f);
            var ekran = zemin.gameObject.AddComponent<AcilisEkrani>();
            ekran.Kur(font, logo);
            return ekran;
        }

        private void Kur(TMP_FontAsset font, Sprite logo)
        {
            _grup = gameObject.AddComponent<CanvasGroup>();

            RectTransform marka;
            if (logo != null)
            {
                Image img = Resim("Logo", transform, logo, Color.white);
                img.preserveAspect = true;
                marka = img.rectTransform;
                marka.sizeDelta = new Vector2(840f, 420f);
            }
            else
            {
                marka = Yazi("Logo", transform, font, "GLOWBITE", 128f, Krem).rectTransform;
                marka.sizeDelta = new Vector2(900f, 180f);
            }
            marka.anchorMin = marka.anchorMax = new Vector2(0.5f, 0.5f);
            marka.anchoredPosition = new Vector2(0f, 160f);

            Image cizgi = Resim("SafranCizgi", transform, null, Safran);
            cizgi.rectTransform.sizeDelta = new Vector2(360f, 6f);
            cizgi.rectTransform.anchoredPosition = new Vector2(0f, -110f);

            TextMeshProUGUI alt = Yazi("Altyazi", transform, font, "Gece serası", 48f, Nane);
            alt.rectTransform.sizeDelta = new Vector2(900f, 72f);
            alt.rectTransform.anchoredPosition = new Vector2(0f, -170f);

            TextMeshProUGUI ipucu = Yazi("Ipucu", transform, font, "Başlamak için dokun", 40f, Krem);
            ipucu.rectTransform.sizeDelta = new Vector2(900f, 64f);
            ipucu.rectTransform.anchoredPosition = new Vector2(0f, -560f);

            if (!OyuncuProfili.AzHareket)
            {
                marka.localScale = Vector3.one * 0.94f;
                marka.DOScale(1f, 0.9f).SetEase(Ease.OutCubic).SetUpdate(true).SetLink(gameObject);
                cizgi.rectTransform.localScale = new Vector3(0f, 1f, 1f);
                cizgi.rectTransform.DOScaleX(1f, 0.7f).SetDelay(0.2f).SetEase(Ease.OutQuad).SetUpdate(true).SetLink(gameObject);
                ipucu.DOFade(0.35f, 0.8f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetUpdate(true).SetLink(gameObject);
            }

            DOVirtual.DelayedCall(OtomatikSureSn, Kapat).SetLink(gameObject);
        }

        public void OnPointerClick(PointerEventData eventData) => Kapat();

        public void Kapat()
        {
            if (_kapaniyor) return;
            _kapaniyor = true;
            // Solarken dokunuş perdede kalır; alttaki bilet yanlışlıkla tetiklenmez.
            _grup.DOFade(0f, SolmaSn).SetUpdate(true).SetLink(gameObject).OnComplete(() => Destroy(gameObject));
        }
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>Çalışma zamanında kurulan paneller için ortak uGUI yardımcıları ve palet.</summary>
    internal static class ArayuzKurucu
    {
        public static readonly Color Murekkep = new Color32(0x06, 0x25, 0x33, 0xFF);
        public static readonly Color KartIc = new Color32(0x0E, 0x33, 0x44, 0xFF);
        public static readonly Color Tas = new Color32(0x2E, 0x4D, 0x5A, 0xFF);
        public static readonly Color Krem = new Color32(0xFC, 0xE7, 0xBE, 0xFF);
        public static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        public static readonly Color Nane = new Color32(0x67, 0xE5, 0xC8, 0xFF);

        public static RectTransform Kutu(string ad, Transform ebeveyn)
        {
            var go = new GameObject(ad, typeof(RectTransform));
            go.layer = ebeveyn.gameObject.layer;
            go.transform.SetParent(ebeveyn, false);
            return (RectTransform)go.transform;
        }

        /// <summary>Üst-orta kökenli yerleşim: y aşağı doğru artar.</summary>
        public static RectTransform Ust(RectTransform rt, float x, float y, float genislik, float yukseklik)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(x, -y);
            rt.sizeDelta = new Vector2(genislik, yukseklik);
            return rt;
        }

        public static void Doldur(RectTransform rt, float tasma = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(-tasma, -tasma);
            rt.offsetMax = new Vector2(tasma, tasma);
        }

        public static Image Resim(string ad, Transform ebeveyn, Sprite sprite, Color renk, bool dokunulur = false)
        {
            var img = Kutu(ad, ebeveyn).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.color = renk;
            img.raycastTarget = dokunulur;
            return img;
        }

        public static TextMeshProUGUI Yazi(string ad, Transform ebeveyn, TMP_FontAsset font, string metin, float boyut, Color renk,
            TextAlignmentOptions hiza = TextAlignmentOptions.Center)
        {
            var tmp = Kutu(ad, ebeveyn).gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = metin;
            tmp.fontSize = boyut;
            tmp.color = renk;
            tmp.alignment = hiza;
            tmp.raycastTarget = false;
            return tmp;
        }

        public static ModernButonEfekti Buton(string ad, Transform ebeveyn, Sprite sprite, Color renk, TMP_FontAsset font,
            string metin, float boyut, Color yaziRenk, out Image zemin, out TextMeshProUGUI etiket)
        {
            zemin = Resim(ad, ebeveyn, sprite, renk, true);
            etiket = Yazi("Etiket", zemin.transform, font, metin, boyut, yaziRenk);
            Doldur(etiket.rectTransform);
            return zemin.gameObject.AddComponent<ModernButonEfekti>();
        }
    }
}

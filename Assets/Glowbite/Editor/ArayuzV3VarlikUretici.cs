using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    /// <summary>
    /// Panel ve sonuç ekranı kurucularının ortak dili: gece camı, parşömen, çentikli bilet,
    /// pirinç ayraç ve kalın konturlu simgeler. Dokular PNG olarak yazılır, sahne onlara bağlanır.
    /// </summary>
    internal static class ArayuzV3
    {
        private const string Klasor = "Assets/Glowbite/Art/UI/ArayuzV3";
        private const string Menu01 = "Assets/Glowbite/Art/UI/Menu01";
        private const string Secim = "Assets/Glowbite/Art/UI/Savas06/Secim";

        public static readonly Color Murekkep = Hex("#062533");
        public static readonly Color KartIc = Hex("#0E3344");
        public static readonly Color Tas = Hex("#2E4D5A");
        public static readonly Color Krem = Hex("#FCE7BE");
        public static readonly Color KremSoluk = new Color(Krem.r, Krem.g, Krem.b, 0.72f);
        public static readonly Color Safran = Hex("#FCB82D");
        public static readonly Color Nane = Hex("#67E5C8");
        public static readonly Color Pirinc = Hex("#B8924E");

        public static TMP_FontAsset Kalin => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Menu01 + "/Yazi/OpenSans-Bold SDF.asset");
        public static TMP_FontAsset EkKalin => AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(Menu01 + "/Yazi/OpenSans-ExtraBold SDF.asset");

        public static Sprite Kart => Yukle("Assets/Glowbite/Art/UI/GorselV2/UI_Yuvarlak_Kart.png");
        public static Sprite AvatarPortre => Yukle("Assets/Glowbite/Art/UI/GorselV2/UI_Avatar_Mira.png");
        public static Sprite Parilti => Yukle(Klasor + "/UI_V3_SkilParilti.png");
        public static Sprite Ikon(string ad) => Yukle($"{Menu01}/Ikonlar/{ad}.png");
        public static Sprite SecimSprite(string ad) => Yukle($"{Secim}/UI_Secim_{ad}.png");

        private static Sprite Yukle(string yol)
        {
            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
            if (sp == null) Debug.LogError("ARAYUZV3_HATA: sprite yok: " + yol);
            return sp;
        }

        // ---- Hiyerarşi yardımcıları (sol-üst kökenli, pivot merkezde) ----

        public static RectTransform Kutu(string ad, Transform ebeveyn)
        {
            var go = new GameObject(ad, typeof(RectTransform));
            go.layer = ebeveyn.gameObject.layer;
            go.transform.SetParent(ebeveyn, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Yerles(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
            rt.sizeDelta = new Vector2(w, h);
            return rt;
        }

        public static void Doldur(RectTransform rt, float icBosluk = 0f)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(icBosluk, icBosluk);
            rt.offsetMax = new Vector2(-icBosluk, -icBosluk);
        }

        public static Image Resim(string ad, Transform ebeveyn, Sprite sprite, Color renk, float x, float y, float w, float h)
        {
            var img = Kutu(ad, ebeveyn).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.color = renk;
            img.raycastTarget = false;
            Yerles(img.rectTransform, x, y, w, h);
            return img;
        }

        public static TextMeshProUGUI Yazi(string ad, Transform ebeveyn, string metin, TMP_FontAsset font, float boyut, Color renk,
            TextAlignmentOptions hiza, float x, float y, float w, float h)
        {
            var tmp = Kutu(ad, ebeveyn).gameObject.AddComponent<TextMeshProUGUI>();
            tmp.font = font;
            tmp.text = metin;
            tmp.fontSize = boyut;
            tmp.color = renk;
            tmp.alignment = hiza;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.NoWrap;
            tmp.enableAutoSizing = true;
            tmp.fontSizeMin = boyut * 0.7f;
            tmp.fontSizeMax = boyut;
            tmp.overflowMode = TextOverflowModes.Ellipsis;
            Yerles(tmp.rectTransform, x, y, w, h);
            return tmp;
        }

        /// <summary>Pirinç çerçeveli iki katman: dış kutu çerçeve rengi, "Ic" dolgu.</summary>
        public static Image Cerceveli(string ad, Transform ebeveyn, Color cerceve, Color dolgu, float x, float y, float w, float h, float kalinlik = 3f)
        {
            Image dis = Resim(ad, ebeveyn, Kart, cerceve, x, y, w, h);
            Image ic = Resim("Ic", dis.transform, Kart, dolgu, 0f, 0f, 1f, 1f);
            Doldur(ic.rectTransform, kalinlik);
            return dis;
        }

        /// <summary>İnce pirinç çizgi, ortasında elmas.</summary>
        public static void Ayrac(string ad, Transform ebeveyn, float x, float y, float genislik)
        {
            RectTransform kok = Yerles(Kutu(ad, ebeveyn), x, y, genislik, 24f);
            float yarim = genislik * 0.5f - 22f;
            Resim("Sol", kok, null, Pirinc, 0f, 10.5f, yarim, 3f);
            Resim("Elmas", kok, SecimSprite("Elmas"), Safran, genislik * 0.5f - 9f, 1f, 18f, 22f);
            Resim("Sag", kok, null, Pirinc, genislik - yarim, 10.5f, yarim, 3f);
        }

        // ---- Dokular ----

        public static Dictionary<string, Sprite> Uret()
        {
            Directory.CreateDirectory(Klasor);
            var s = new Dictionary<string, Sprite>();
            Kaydet(s, "GeceCam", GeceCam(), new Vector4(40f, 40f, 40f, 40f));
            Kaydet(s, "ParsomenProfil", Parsomen(876, 230), Vector4.zero);
            Kaydet(s, "ParsomenKart", Parsomen(876, 260), Vector4.zero);
            Kaydet(s, "ParsomenDokum", Parsomen(824, 470), Vector4.zero);
            Kaydet(s, "BiletKucuk", Bilet(220, 104, false), Vector4.zero);
            Kaydet(s, "BiletBuyuk", Bilet(640, 136, false), Vector4.zero);
            Kaydet(s, "BiletCerceve", Bilet(640, 116, true), Vector4.zero);
            Kaydet(s, "Rozet", Bilet(760, 88, false), Vector4.zero);
            Kaydet(s, "Pip", Ciz(72, 20, p => Katman(Color.clear, Color.white, Kutucuk(p, new Vector2(36f, 10f), new Vector2(35f, 9f), 9f))), Vector4.zero);
            Kaydet(s, "Kilit", Ciz(128, 128, KilitIkonu), Vector4.zero);
            Kaydet(s, "Onay", Ciz(96, 96, OnayIkonu), Vector4.zero);
            Kaydet(s, "Hasar", Ciz(128, 128, HasarIkonu), Vector4.zero);
            Kaydet(s, "Menzil", Ciz(128, 128, MenzilIkonu), Vector4.zero);
            Kaydet(s, "Asa", Ciz(128, 128, AsaIkonu), Vector4.zero);
            Kaydet(s, "Eldiven", Ciz(128, 128, EldivenIkonu), Vector4.zero);
            Kaydet(s, "YanYay", Ciz(128, 128, YanYayIkonu), Vector4.zero);
            Kaydet(s, "YanKule", Ciz(128, 128, YanKuleIkonu), Vector4.zero);
            Kaydet(s, "YanFener", Ciz(128, 128, YanFenerIkonu), Vector4.zero);
            Kaydet(s, "Ates", Ciz(128, 128, AtesIkonu), Vector4.zero);
            Kaydet(s, "YanKart", Ciz(128, 128, p => YanKartZemini(p, 128f, false)), new Vector4(36f, 36f, 36f, 36f));
            Kaydet(s, "YanKartSecili", Ciz(128, 128, p => YanKartZemini(p, 128f, true)), new Vector4(36f, 36f, 36f, 36f));
            return s;
        }

        // Obsidyen + antika pirinç yan silah kart zemini.
        private static Color YanKartZemini(Vector2 p, float boy, bool secili)
        {
            float d = Kutucuk(p, new Vector2(boy * 0.5f, boy * 0.5f), new Vector2(boy * 0.5f - 1.5f, boy * 0.5f - 1.5f), 16f);
            float u = p.y / boy;
            Color govde = secili
                ? Color.Lerp(Hex("#141210"), Hex("#2D2212"), u)
                : Color.Lerp(Hex("#0C1016"), Hex("#1B212A"), u);
            float isik = Mathf.Clamp01(0.4f + (p.y - p.x) / boy * 0.7f);
            Color pirinc = secili
                ? Color.Lerp(Hex("#B88838"), Hex("#FFD578"), isik)
                : Color.Lerp(Hex("#5C4625"), Hex("#A8844A"), isik);
            Color c = Katman(Color.clear, govde, d);
            c = Katman(c, pirinc, Mathf.Abs(d + (secili ? 3.5f : 2.5f)) - (secili ? 3.5f : 2.2f));
            c = Katman(c, new Color(pirinc.r, pirinc.g, pirinc.b, secili ? 0.55f : 0.25f), Mathf.Abs(d + 10f) - 1.2f);
            return c;
        }

        // Kıvrık pirinç-altın yay bıçağı.
        private static Color YanYayIkonu(Vector2 p)
        {
            Vector2 m = p - new Vector2(58f, 64f);
            float r = m.magnitude;
            float aci = Mathf.Atan2(m.y, m.x);
            float yay = Mathf.Max(Mathf.Abs(r - 39f) - 10f, Mathf.Abs(aci) - 1.38f);
            Color c = Parca(Color.clear, Hex("#D9A44E"), yay);
            float keskin = Mathf.Max(Mathf.Abs(r - 45f) - 3.6f, Mathf.Abs(aci) - 1.25f);
            c = Katman(c, Hex("#FFE49A"), keskin);
            c = Parca(c, Hex("#6F4D2A"), Cizgi(p, new Vector2(44f, 64f), new Vector2(72f, 64f), 6f));
            return Katman(c, Hex("#FFF4D6"), Daire(p, 96f, 64f, 5f));
        }

        // Pirinç cep kulesi ve altın namlu.
        private static Color YanKuleIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Hex("#6E5434"), Kutucuk(p, new Vector2(64f, 34f), new Vector2(30f, 12f), 6f));
            c = Parca(c, Hex("#B8924E"), Kutucuk(p, new Vector2(64f, 64f), new Vector2(20f, 22f), 8f));
            c = Parca(c, Hex("#D9A44E"), Cizgi(p, new Vector2(64f, 76f), new Vector2(96f, 92f), 7f));
            c = Parca(c, Hex("#D9A44E"), Daire(p, 64f, 78f, 15f));
            return Katman(c, Hex("#FFE6A0"), Daire(p, 96f, 92f, 7f));
        }

        // Koyu pirinç kafesli sıcak altın-amber fener ve ince yörünge halkası.
        private static Color YanFenerIkonu(Vector2 p)
        {
            float halka = Mathf.Abs(Daire(p, 64f, 64f, 47f)) - 3.2f;
            Color c = Katman(Color.clear, new Color(1f, 0.78f, 0.36f, 0.85f), halka);
            c = Parca(c, Hex("#8C6A34"), Kutucuk(p, new Vector2(64f, 64f), new Vector2(20f, 26f), 6f));
            c = Parca(c, Hex("#5A4120"), Kutucuk(p, new Vector2(64f, 92f), new Vector2(26f, 8f), 4f));
            c = Parca(c, Hex("#5A4120"), Kutucuk(p, new Vector2(64f, 36f), new Vector2(24f, 7f), 4f));
            c = Katman(c, Hex("#FFC45C"), Daire(p, 64f, 64f, 14f));
            c = Katman(c, Hex("#FFF2C2"), Daire(p, 64f, 66f, 7.5f));
            c = Katman(c, Hex("#FFE08C"), Daire(p, 111f, 64f, 7f));
            c = Katman(c, Hex("#FFE08C"), Daire(p, 17f, 64f, 7f));
            return c;
        }

        // Eğik kök sap, iki pençe, tepede ışıyan tohum.
        private static Color AsaIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Hex("#8A5A33"), Cizgi(p, new Vector2(30f, 18f), new Vector2(74f, 76f), 7f));
            c = Parca(c, Hex("#8A5A33"), Mathf.Min(Cizgi(p, new Vector2(74f, 76f), new Vector2(62f, 104f), 5.5f), Cizgi(p, new Vector2(74f, 76f), new Vector2(106f, 74f), 5.5f)));
            c = Parca(c, Pirinc, Cizgi(p, new Vector2(62f, 72f), new Vector2(76f, 61f), 6f));
            c = Parca(c, Hex("#9BE86E"), Daire(p, 90f, 95f, 19f));
            return Katman(c, Hex("#F2FFD9"), Daire(p, 84f, 101f, 7f));
        }

        // Pirinç manşetli yumruk: dört boğum, üstünde buz mavisi ışık.
        private static Color EldivenIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Pirinc, Kutucuk(p, new Vector2(64f, 24f), new Vector2(29f, 12f), 6f));
            c = Parca(c, Hex("#D9A44E"), Kutucuk(p, new Vector2(64f, 60f), new Vector2(36f, 25f), 13f));
            for (int i = 0; i < 4; i++) c = Parca(c, Hex("#8FD0FF"), Kutucuk(p, new Vector2(35f + i * 19.4f, 92f), new Vector2(8.6f, 14f), 8f));
            c = Parca(c, Hex("#D9A44E"), Cizgi(p, new Vector2(34f, 52f), new Vector2(66f, 58f), 9f));
            return Katman(c, Hex("#FFF4D6"), Cizgi(p, new Vector2(33f, 98f), new Vector2(95f, 98f), 2.2f));
        }

        internal static void Kaydet(Dictionary<string, Sprite> s, string ad, Texture2D doku, Vector4 kenar)
        {
            string yol = $"{Klasor}/UI_V3_{ad}.png";
            File.WriteAllBytes(yol, doku.EncodeToPNG());
            Object.DestroyImmediate(doku);
            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);

            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.npotScale = TextureImporterNPOTScale.None;
            ti.spriteBorder = kenar;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
            s[ad] = Yukle(yol);
        }

        internal delegate Color Boyayici(Vector2 p);

        internal static Texture2D Ciz(int w, int h, Boyayici boyayici)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var piksel = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    piksel[y * w + x] = boyayici(new Vector2(x + 0.5f, y + 0.5f));
            t.SetPixels(piksel);
            t.Apply();
            return t;
        }

        private static float Gurultu(Vector2 p, float olcek) => Mathf.PerlinNoise(p.x * olcek + 17.3f, p.y * olcek + 41.7f) - 0.5f;

        // İşaretli mesafe (negatif = içeride) ile yumuşak kenarlı katman.
        internal static Color Katman(Color alt, Color ust, float d)
        {
            float a = ust.a * Mathf.Clamp01(0.5f - d);
            float toplam = a + alt.a * (1f - a);
            if (toplam <= 0.0001f) return Color.clear;
            Color c = (ust * a + alt * (alt.a * (1f - a))) / toplam;
            c.a = toplam;
            return c;
        }

        internal static float Kutucuk(Vector2 p, Vector2 merkez, Vector2 yari, float r)
        {
            Vector2 d = new Vector2(Mathf.Abs(p.x - merkez.x), Mathf.Abs(p.y - merkez.y)) - yari + new Vector2(r, r);
            return Mathf.Min(Mathf.Max(d.x, d.y), 0f) + new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude - r;
        }

        internal static float Daire(Vector2 p, float x, float y, float r) => Vector2.Distance(p, new Vector2(x, y)) - r;

        internal static float Cizgi(Vector2 p, Vector2 a, Vector2 b, float r)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / ba.sqrMagnitude);
            return (pa - ba * h).magnitude - r;
        }

        private static Color Parca(Color alt, Color renk, float d) => Katman(Katman(alt, Murekkep, d - 7f), renk, d);

        private static Texture2D GeceCam()
        {
            return Ciz(128, 128, p =>
            {
                float d = Kutucuk(p, new Vector2(64f, 64f), new Vector2(63f, 63f), 30f);
                Color c = Color.Lerp(Hex("#072130"), Hex("#0C3143"), p.y / 128f);
                // Üst kenarda ince cam parıltısı.
                if (d > -5f && d < -2f && p.y > 88f) c = Color.Lerp(c, Hex("#7FC4CF"), 0.35f);
                return Katman(Color.clear, c, d);
            });
        }

        // Görev 09 kartlarındaki yırtık kenarlı, lifli krem kâğıt.
        private static Texture2D Parsomen(int w, int h)
        {
            var orta = new Vector2(w * 0.5f, h * 0.5f);
            return Ciz(w, h, p =>
            {
                float yirtik = Gurultu(p, 0.045f) * 8f + Gurultu(p, 0.19f) * 4f;
                float d = Kutucuk(p, orta, orta - new Vector2(8f, 8f), 26f) + yirtik;
                float leke = Gurultu(p, 0.011f) * 0.09f + Gurultu(p, 0.09f) * 0.045f + Gurultu(new Vector2(p.x * 0.12f, p.y), 0.35f) * 0.035f;
                Color kagit = Krem;
                kagit = new Color(kagit.r + leke, kagit.g + leke, kagit.b + leke, 1f);
                float kenarKoyu = Mathf.InverseLerp(-30f, 0f, d);
                kagit = Color.Lerp(kagit, Hex("#D9B57C"), kenarKoyu * kenarKoyu * 0.8f);
                return Katman(Color.clear, kagit, d);
            });
        }

        // Yanları çentikli tren bileti; iç çizgi tonu Image.color ile birlikte koyulaşır.
        private static Texture2D Bilet(int w, int h, bool yalnizCerceve)
        {
            var orta = new Vector2(w * 0.5f, h * 0.5f);
            float centik = h * 0.15f;
            return Ciz(w, h, p =>
            {
                float govde = Kutucuk(p, orta, orta - Vector2.one, 16f);
                float oyuk = Mathf.Min(Daire(p, 0f, orta.y, centik), Daire(p, w, orta.y, centik));
                float d = Mathf.Max(govde, -oyuk);
                if (yalnizCerceve)
                {
                    Color c = Katman(Color.clear, new Color(1f, 1f, 1f, 0f), d);
                    return Katman(c, Color.white, Mathf.Abs(d + 3f) - 2f);
                }
                Color dolgu = Katman(Color.clear, Color.white, d);
                return Katman(dolgu, new Color(0.74f, 0.7f, 0.66f, 1f), Mathf.Abs(d + 10f) - 1.6f);
            });
        }

        private static Color KilitIkonu(Vector2 p)
        {
            float halka = Mathf.Max(Mathf.Abs(Daire(p, 64f, 74f, 25f)) - 8f, 74f - p.y);
            halka = Mathf.Min(halka, Mathf.Min(Cizgi(p, new Vector2(39f, 60f), new Vector2(39f, 74f), 8f), Cizgi(p, new Vector2(89f, 60f), new Vector2(89f, 74f), 8f)));
            Color c = Parca(Color.clear, Hex("#C9D6D9"), halka);
            c = Parca(c, Pirinc, Kutucuk(p, new Vector2(64f, 44f), new Vector2(40f, 30f), 10f));
            c = Katman(c, Murekkep, Daire(p, 64f, 50f, 8f));
            return Katman(c, Murekkep, Cizgi(p, new Vector2(64f, 48f), new Vector2(64f, 32f), 4f));
        }

        private static Color OnayIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Safran, Daire(p, 48f, 48f, 36f));
            float tik = Mathf.Min(Cizgi(p, new Vector2(30f, 48f), new Vector2(43f, 35f), 7f), Cizgi(p, new Vector2(43f, 35f), new Vector2(68f, 62f), 7f));
            return Katman(c, Murekkep, tik);
        }

        private static Color HasarIkonu(Vector2 p)
        {
            Vector2 v = p - new Vector2(64f, 64f);
            float aci = Mathf.Atan2(v.y, v.x);
            float uc = 34f + 20f * Mathf.Pow(Mathf.Max(0f, Mathf.Cos(aci * 8f)), 0.6f);
            Color c = Parca(Color.clear, Hex("#F3805E"), (v.magnitude - uc) * 0.8f);
            return Katman(c, Krem, Daire(p, 64f, 64f, 15f));
        }

        private static Color MenzilIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Nane, Mathf.Abs(Daire(p, 64f, 64f, 44f)) - 8f);
            c = Parca(c, Nane, Mathf.Abs(Daire(p, 64f, 64f, 20f)) - 6f);
            return Parca(c, Safran, Daire(p, 64f, 64f, 7f));
        }

        // Sıcak amber-altın stilize alev/kor damlası (kırmızı-turuncu yok).
        internal static Color AtesIkonu(Vector2 p)
        {
            Vector2 m = p - new Vector2(64f, 54f);
            float h = Mathf.Clamp01((p.y - 24f) / 76f);
            float yari = Mathf.Lerp(32f, 2f, Mathf.Pow(h, 0.78f)) * Mathf.Sin(Mathf.Clamp01(h * 1.15f) * Mathf.PI * 0.85f + 0.12f);
            float egri = Mathf.Sin(h * Mathf.PI * 1.35f) * 7f;
            float dis = Mathf.Max(Mathf.Abs(m.x - egri) - yari, Mathf.Max(22f - p.y, p.y - 102f));
            Color c = Parca(Color.clear, Hex("#D99B2B"), dis);
            float icYari = yari * 0.56f;
            float ic = Mathf.Max(Mathf.Abs(m.x - egri * 0.5f) - icYari, Mathf.Max(30f - p.y, p.y - 78f));
            c = Katman(c, Hex("#FFE07A"), ic);
            c = Katman(c, Hex("#FFF6CE"), Daire(p, 64f, 48f, 11f));
            c = Katman(c, Hex("#FFD15A"), Daire(p, 44f, 84f, 5.5f));
            c = Katman(c, Hex("#FFE48F"), Daire(p, 84f, 88f, 4.5f));
            return c;
        }

        public static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }
    }
}

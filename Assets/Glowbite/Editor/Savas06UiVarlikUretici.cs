using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Glowbite.Editor
{
    /// <summary>
    /// 06 Cam Sera Savaş Sahnesi (CamSera_Savas.unity) için anti-aliased SDF UI sprite üreticisi.
    /// Hedef: Assets/Glowbite/Art/UI/Savas06/
    /// </summary>
    public static class Savas06UiVarlikUretici
    {
        public const string HedefKlasor = "Assets/Glowbite/Art/UI/Savas06";
        public const string IkonKlasor = "Assets/Glowbite/Art/UI/Savas06/Ikonlar";

        private static readonly Color GeceMurekkebi = Hex("#062533");
        private static readonly Color IslakTas = Hex("#2E4D5A");
        private static readonly Color KirikKrem = Hex("#FCE7BE");
        private static readonly Color Cizgi = Hex("#386270");

        public static Dictionary<string, Sprite> TumSpriteLariUretVeYukle()
        {
            KlasoruHazirla(HedefKlasor);

            UretVeKaydet("UI_Savas_BarKanal", BarKanalUret(96, 48, 22f), new Vector4(24f, 20f, 24f, 20f));
            UretVeKaydet("UI_Savas_BarDolgu", BarDolguUret(96, 48, 20f), new Vector4(22f, 18f, 22f, 18f));
            UretVeKaydet("UI_Savas_AvatarHalka", AvatarHalkaUret(160), Vector4.zero);
            UretVeKaydet("UI_Savas_JoystickHalka", JoystickHalkaUret(256), Vector4.zero);
            UretVeKaydet("UI_Savas_JoystickTopuz", JoystickTopuzUret(128), Vector4.zero);
            UretVeKaydet("UI_Savas_KartPanel", KartPanelUret(128, 128, 24f), new Vector4(28f, 28f, 28f, 28f));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var sozluk = new Dictionary<string, Sprite>();
            string[] uretilenAdlar =
            {
                "UI_Savas_BarKanal",
                "UI_Savas_BarDolgu",
                "UI_Savas_AvatarHalka",
                "UI_Savas_JoystickHalka",
                "UI_Savas_JoystickTopuz",
                "UI_Savas_KartPanel"
            };

            foreach (string ad in uretilenAdlar)
            {
                string yol = $"{HedefKlasor}/{ad}.png";
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
                if (sp != null) sozluk[ad] = sp;
            }

            string[] ikonAdlar = { "Avatar", "Can", "Dalga", "Deneyim", "Duraklat", "Seviye" };
            foreach (string ad in ikonAdlar)
            {
                string yol = $"{IkonKlasor}/{ad}.png";
                SpriteIceriAktarmaAyarla(yol, Vector4.zero);
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
                if (sp != null) sozluk[ad] = sp;
            }

            return sozluk;
        }

        private static void SpriteIceriAktarmaAyarla(string yol, Vector4 border)
        {
            var ti = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (ti == null) return;

            bool degisti = false;
            if (ti.textureType != TextureImporterType.Sprite) { ti.textureType = TextureImporterType.Sprite; degisti = true; }
            if (ti.spriteImportMode != SpriteImportMode.Single) { ti.spriteImportMode = SpriteImportMode.Single; degisti = true; }
            if (!ti.alphaIsTransparency) { ti.alphaIsTransparency = true; degisti = true; }
            if (ti.mipmapEnabled) { ti.mipmapEnabled = false; degisti = true; }
            if (ti.wrapMode != TextureWrapMode.Clamp) { ti.wrapMode = TextureWrapMode.Clamp; degisti = true; }
            if (ti.filterMode != FilterMode.Bilinear) { ti.filterMode = FilterMode.Bilinear; degisti = true; }
            if (ti.spriteBorder != border) { ti.spriteBorder = border; degisti = true; }
            if (!ti.sRGBTexture) { ti.sRGBTexture = true; degisti = true; }
            if (ti.textureCompression != TextureImporterCompression.Uncompressed) { ti.textureCompression = TextureImporterCompression.Uncompressed; degisti = true; }

            if (degisti) ti.SaveAndReimport();
        }

        private static void KlasoruHazirla(string yol)
        {
            if (AssetDatabase.IsValidFolder(yol)) return;

            string[] parcalar = yol.Split('/');
            string mevcut = parcalar[0];
            for (int i = 1; i < parcalar.Length; i++)
            {
                string sonraki = $"{mevcut}/{parcalar[i]}";
                if (!AssetDatabase.IsValidFolder(sonraki))
                {
                    AssetDatabase.CreateFolder(mevcut, parcalar[i]);
                }
                mevcut = sonraki;
            }
        }

        private static void UretVeKaydet(string ad, Texture2D doku, Vector4 border)
        {
            string yol = $"{HedefKlasor}/{ad}.png";
            File.WriteAllBytes(yol, doku.EncodeToPNG());
            Object.DestroyImmediate(doku);

            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
            SpriteIceriAktarmaAyarla(yol, border);
        }

        private static Texture2D BosDoku(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.SetPixels32(new Color32[w * h]);
            return t;
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        private static float SdfYuvarlakKutu(Vector2 p, Vector2 halfSize, float r)
        {
            Vector2 d = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - halfSize + new Vector2(r, r);
            return Mathf.Min(Mathf.Max(d.x, d.y), 0f) + new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude - r;
        }

        private static float SmoothAlpha(float d, float aa = 1.25f)
        {
            return 1f - Mathf.Clamp01((d + aa * 0.5f) / aa);
        }

        private static Color Karistir(Color alt, Color ust)
        {
            float a = ust.a + alt.a * (1f - ust.a);
            if (a <= 0.0001f) return Color.clear;
            Color rgb = (ust * ust.a + alt * alt.a * (1f - ust.a)) / a;
            rgb.a = a;
            return rgb;
        }

        private static Texture2D BarKanalUret(int w, int h, float r)
        {
            Texture2D t = BosDoku(w, h);
            Vector2 half = new Vector2(w * 0.5f - 2f, h * 0.5f - 2f);
            Color icKoyu = new Color(GeceMurekkebi.r * 0.75f, GeceMurekkebi.g * 0.85f, GeceMurekkebi.b * 0.90f, 0.92f);
            Color icAlt = new Color(IslakTas.r, IslakTas.g, IslakTas.b, 0.58f);

            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)(h - 1);
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f - w * 0.5f, y + 0.5f - h * 0.5f);
                    float d = SdfYuvarlakKutu(p, half, r);
                    float disA = SmoothAlpha(d, 1.3f);
                    if (disA <= 0f) continue;

                    Color c = Color.Lerp(icAlt, icKoyu, Mathf.Clamp01(ny * 0.85f + 0.1f));
                    c.a *= disA;

                    // İnce çerçeve (#386270)
                    float borderD = Mathf.Abs(d + 1.5f) - 1.15f;
                    float bA = SmoothAlpha(borderD, 1.1f) * disA;
                    if (bA > 0f)
                    {
                        Color bc = new Color(Cizgi.r, Cizgi.g, Cizgi.b, bA * 0.92f);
                        c = Karistir(c, bc);
                    }

                    t.SetPixel(x, y, c);
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D BarDolguUret(int w, int h, float r)
        {
            Texture2D t = BosDoku(w, h);
            Vector2 half = new Vector2(w * 0.5f - 2f, h * 0.5f - 2f);

            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)(h - 1);
                // Hafif kabartmalı üst parlaklık ve alt derinlik (Image.color ile renklendirilecek)
                float v = Mathf.Lerp(0.86f, 1.0f, Mathf.SmoothStep(0.15f, 0.88f, ny));
                if (ny > 0.72f && ny < 0.90f) v = Mathf.Min(1.0f, v + 0.08f);

                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f - w * 0.5f, y + 0.5f - h * 0.5f);
                    float d = SdfYuvarlakKutu(p, half, r);
                    float a = SmoothAlpha(d, 1.25f);
                    if (a <= 0f) continue;

                    t.SetPixel(x, y, new Color(v, v, v, a));
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D AvatarHalkaUret(int boyut)
        {
            Texture2D t = BosDoku(boyut, boyut);
            float c = boyut * 0.5f;
            float disR = c - 4f;
            float icR = disR - 6.5f;

            for (int y = 0; y < boyut; y++)
            {
                for (int x = 0; x < boyut; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Koyu gece mürekkebi zemin dolgusu
                    Color col = Color.clear;
                    float diskA = SmoothAlpha(dist - (disR - 2.5f), 1.4f);
                    if (diskA > 0f)
                    {
                        col = new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, diskA);
                    }

                    // Kırık krem ince dış halka
                    float ringDist = Mathf.Max(dist - disR, icR - dist);
                    float ringA = SmoothAlpha(ringDist, 1.35f);
                    if (ringA > 0f)
                    {
                        Color rc = new Color(KirikKrem.r, KirikKrem.g, KirikKrem.b, ringA * 0.96f);
                        col = Karistir(col, rc);
                    }

                    if (col.a > 0f) t.SetPixel(x, y, col);
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D JoystickHalkaUret(int boyut)
        {
            Texture2D t = BosDoku(boyut, boyut);
            float c = boyut * 0.5f;
            float disR = c - 5f;
            float kalinlik = 4.6f;

            for (int y = 0; y < boyut; y++)
            {
                for (int x = 0; x < boyut; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    Color col = Color.clear;

                    // Hafif yarı saydam gece mürekkebi iç yüzey (06_Cam_Sera.png referansı)
                    float icA = SmoothAlpha(dist - (disR - kalinlik * 0.5f), 1.5f);
                    if (icA > 0f)
                    {
                        float grad = Mathf.Clamp01(dist / disR);
                        float dolguAlfa = Mathf.Lerp(0.28f, 0.44f, grad * grad);
                        col = new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, dolguAlfa * icA);
                    }

                    // İnce dış koyu kontur (zemin üstünde ayrışma)
                    float shadowD = Mathf.Abs(dist - (disR + 1.4f)) - 1.5f;
                    float shA = SmoothAlpha(shadowD, 1.4f);
                    if (shA > 0f)
                    {
                        col = Karistir(col, new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, shA * 0.48f));
                    }

                    // Crisp kırık krem çember (#FCE7BE)
                    float ringD = Mathf.Abs(dist - disR) - kalinlik * 0.5f;
                    float ringA = SmoothAlpha(ringD, 1.4f);
                    if (ringA > 0f)
                    {
                        col = Karistir(col, new Color(KirikKrem.r, KirikKrem.g, KirikKrem.b, ringA * 0.90f));
                    }

                    if (col.a > 0f) t.SetPixel(x, y, col);
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D JoystickTopuzUret(int boyut)
        {
            Texture2D t = BosDoku(boyut, boyut);
            float c = boyut * 0.5f;
            float r = c - 8f;

            for (int y = 0; y < boyut; y++)
            {
                for (int x = 0; x < boyut; x++)
                {
                    float dx = x + 0.5f - c;
                    float dy = y + 0.5f - c;
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    // Hafif alt gölge
                    float shDist = Mathf.Sqrt(dx * dx + (dy + 3.5f) * (dy + 3.5f));
                    Color col = Color.clear;
                    float shA = SmoothAlpha(shDist - (r + 1.5f), 4.0f);
                    if (shA > 0f)
                    {
                        col = new Color(GeceMurekkebi.r, GeceMurekkebi.g, GeceMurekkebi.b, shA * 0.40f);
                    }

                    // Ana krem topuz
                    float bodyA = SmoothAlpha(dist - r, 1.4f);
                    if (bodyA > 0f)
                    {
                        float isik = Mathf.Clamp01(0.55f + dy / (r * 2.2f));
                        Color topuz = Color.Lerp(new Color(0.84f, 0.78f, 0.64f, 0.94f), new Color(KirikKrem.r, KirikKrem.g, KirikKrem.b, 0.96f), isik);
                        topuz.a *= bodyA;
                        col = Karistir(col, topuz);
                    }

                    // Dış ince krem halka vurgusu
                    float kenarD = Mathf.Abs(dist - (r - 2.0f)) - 2.0f;
                    float kA = SmoothAlpha(kenarD, 1.25f) * bodyA;
                    if (kA > 0f)
                    {
                        col = Karistir(col, new Color(1f, 0.97f, 0.90f, kA * 0.85f));
                    }

                    if (col.a > 0f) t.SetPixel(x, y, col);
                }
            }
            t.Apply();
            return t;
        }

        private static Texture2D KartPanelUret(int w, int h, float r)
        {
            Texture2D t = BosDoku(w, h);
            Vector2 half = new Vector2(w * 0.5f - 4f, h * 0.5f - 4f);

            for (int y = 0; y < h; y++)
            {
                float ny = y / (float)(h - 1);
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x + 0.5f - w * 0.5f, y + 0.5f - h * 0.5f);
                    float d = SdfYuvarlakKutu(p, half, r);
                    float a = SmoothAlpha(d, 1.4f);
                    if (a <= 0f) continue;

                    // Nötr açık ton (Image.color ile gece mürekkebi veya kırık krem olarak boyanabilir)
                    float v = Mathf.Lerp(0.92f, 1.0f, ny);
                    Color col = new Color(v, v, v, a);

                    // İnce dış kenar konturu
                    float borderD = Mathf.Abs(d + 2.2f) - 1.5f;
                    float bA = SmoothAlpha(borderD, 1.2f) * a;
                    if (bA > 0f)
                    {
                        col = Karistir(col, new Color(0.82f, 0.84f, 0.86f, bA * 0.45f));
                    }

                    t.SetPixel(x, y, col);
                }
            }
            t.Apply();
            return t;
        }
    }
}

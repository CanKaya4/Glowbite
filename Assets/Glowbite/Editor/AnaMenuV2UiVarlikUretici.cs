using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Glowbite.Editor
{
    public static class AnaMenuV2UiVarlikUretici
    {
        public const string HedefKlasor = "Assets/Glowbite/Art/UI/GorselV2";

        public static Dictionary<string, Sprite> TumSpriteLariUretVeYukle()
        {
            KlasoruHazirla(HedefKlasor);

            UretVeKaydet("UI_Bilet_Safran", BiletSafranUret(720, 180), Vector4.zero);
            UretVeKaydet("UI_Bilet_KesikCizgi", KesikCizgiUret(24, 140), Vector4.zero);
            UretVeKaydet("UI_Ikon_OynatDolu", OynatDoluUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Sera", SeraIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Atolye", AtolyeIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Oyna", OynaIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Istasyon", IstasyonIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Profil", ProfilIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Ayarlar", AyarlarIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Polen", PolenIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Ikon_Filiz", FilizIkonUret(128), Vector4.zero);
            UretVeKaydet("UI_Avatar_Cerceve", AvatarCerceveUret(144), Vector4.zero);
            UretVeKaydet("UI_Daire_Maske", DaireMaskeUret(144), Vector4.zero);
            UretVeKaydet("UI_Yuvarlak_Kart", YuvarlakKartUret(96, 22f), new Vector4(24f, 24f, 24f, 24f));
            UretVeKaydet("UI_Ust_Degrade", UstDegradeUret(16, 256), Vector4.zero);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            var sozluk = new Dictionary<string, Sprite>();
            string[] adlar =
            {
                "UI_Bilet_Safran", "UI_Bilet_KesikCizgi", "UI_Ikon_OynatDolu",
                "UI_Ikon_Sera", "UI_Ikon_Atolye", "UI_Ikon_Oyna", "UI_Ikon_Istasyon", "UI_Ikon_Profil",
                "UI_Ikon_Ayarlar", "UI_Ikon_Polen", "UI_Ikon_Filiz",
                "UI_Avatar_Cerceve", "UI_Daire_Maske", "UI_Yuvarlak_Kart", "UI_Ust_Degrade"
            };

            foreach (string ad in adlar)
            {
                string yol = $"{HedefKlasor}/{ad}.png";
                Sprite sp = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
                if (sp != null)
                {
                    sozluk[ad] = sp;
                }
            }

            return sozluk;
        }

        private static void KlasoruHazirla(string yol)
        {
            if (AssetDatabase.IsValidFolder(yol))
            {
                return;
            }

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
            byte[] png = doku.EncodeToPNG();
            File.WriteAllBytes(yol, png);
            UnityEngine.Object.DestroyImmediate(doku);

            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
            var ti = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (ti != null)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.spriteBorder = border;
                ti.sRGBTexture = true;
                ti.maxTextureSize = 1024;
                ti.textureCompression = TextureImporterCompression.Uncompressed;
                ti.SaveAndReimport();
            }
        }

        private static Texture2D BosDoku(int w, int h)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var bos = new Color32[w * h];
            t.SetPixels32(bos);
            return t;
        }

        // ---- SDF ve Boyama Yardımcıları ----

        private static float SdfYuvarlakKutu(Vector2 p, Vector2 halfSize, float r)
        {
            Vector2 d = new Vector2(Mathf.Abs(p.x), Mathf.Abs(p.y)) - halfSize + new Vector2(r, r);
            return Mathf.Min(Mathf.Max(d.x, d.y), 0f) + new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude - r;
        }

        private static float SdfDaire(Vector2 p, Vector2 c, float r)
        {
            return (p - c).magnitude - r;
        }

        private static float SdfCizgi(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 pa = p - a;
            Vector2 ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / Mathf.Max(0.0001f, Vector2.Dot(ba, ba)));
            return (pa - ba * h).magnitude;
        }

        private static float SdfUcgen(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            Vector2 e0 = b - a, e1 = c - b, e2 = a - c;
            Vector2 v0 = p - a, v1 = p - b, v2 = p - c;
            Vector2 pq0 = v0 - e0 * Mathf.Clamp01(Vector2.Dot(v0, e0) / Vector2.Dot(e0, e0));
            Vector2 pq1 = v1 - e1 * Mathf.Clamp01(Vector2.Dot(v1, e1) / Vector2.Dot(e1, e1));
            Vector2 pq2 = v2 - e2 * Mathf.Clamp01(Vector2.Dot(v2, e2) / Vector2.Dot(e2, e2));
            float s = Mathf.Sign(e0.x * e2.y - e0.y * e2.x);
            Vector2 d0 = new Vector2(Vector2.Dot(pq0, pq0), s * (v0.x * e0.y - v0.y * e0.x));
            Vector2 d1 = new Vector2(Vector2.Dot(pq1, pq1), s * (v1.x * e1.y - v1.y * e1.x));
            Vector2 d2 = new Vector2(Vector2.Dot(pq2, pq2), s * (v2.x * e2.y - v2.y * e2.x));
            Vector2 d = new Vector2(
                Mathf.Min(d0.x, Mathf.Min(d1.x, d2.x)),
                Mathf.Min(d0.y, Mathf.Min(d1.y, d2.y)));
            return -Mathf.Sqrt(d.x) * Mathf.Sign(d.y);
        }

        private static float AaMask(float dist, float yumusak = 1.15f)
        {
            return Mathf.Clamp01(0.5f - dist / yumusak);
        }

        private static float Hash2D(float x, float y)
        {
            float n = Mathf.Sin(x * 127.1f + y * 311.7f) * 43758.5453123f;
            return n - Mathf.Floor(n);
        }

        private static float SmoothNoise(float x, float y)
        {
            float ix = Mathf.Floor(x);
            float iy = Mathf.Floor(y);
            float fx = x - ix;
            float fy = y - iy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash2D(ix, iy);
            float b = Hash2D(ix + 1f, iy);
            float c = Hash2D(ix, iy + 1f);
            float d = Hash2D(ix + 1f, iy + 1f);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        private static float Fbm(float x, float y)
        {
            float v = 0f;
            v += 0.55f * SmoothNoise(x, y);
            v += 0.30f * SmoothNoise(x * 2.1f + 7.3f, y * 2.1f + 3.1f);
            v += 0.15f * SmoothNoise(x * 4.3f + 1.9f, y * 4.3f + 9.2f);
            return v;
        }

        // ---- Sprite Üreticileri ----

        private static Texture2D BiletSafranUret(int w, int h)
        {
            Texture2D doku = BosDoku(w, h);
            Color safranUst = new Color(1.00f, 0.78f, 0.25f, 1f);    // sıcak üst guaj tonu
            Color safranAna = new Color(0.9882f, 0.7216f, 0.1765f, 1f); // #FCB82D
            Color safranAlt = new Color(0.92f, 0.62f, 0.11f, 1f);
            Color kabartmaAlt = new Color(0.7725f, 0.4941f, 0.0784f, 1f); // #C57E14
            Color ustVurgu = new Color(1.00f, 0.91f, 0.56f, 0.55f);
            Color koyuKenar = new Color(0.45f, 0.26f, 0.04f, 0.55f);

            float merkezX = w * 0.5f;
            float merkezY = h * 0.5f;
            float yariW = w * 0.5f - 6f;
            float yariH = h * 0.5f - 8f;
            float koseR = 26f;
            float centikR = 28f;
            float altKalinlik = 14f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    Vector2 p = new Vector2(x - merkezX, y - merkezY);

                    // Organik çok hafif kâğıt kenarı titreşimi
                    float kagitDalga = (Fbm(x * 0.035f, y * 0.035f) - 0.5f) * 2.4f;

                    // Alt kalınlık gövdesi (y aşağı)
                    Vector2 pAlt = new Vector2(p.x, p.y + 4f);
                    float dAlt = SdfYuvarlakKutu(pAlt, new Vector2(yariW, yariH), koseR) + kagitDalga * 0.35f;
                    float centikSolAlt = SdfDaire(pAlt, new Vector2(-yariW - 2f, 0f), centikR);
                    float centikSagAlt = SdfDaire(pAlt, new Vector2(yariW + 2f, 0f), centikR);
                    dAlt = Mathf.Max(dAlt, -centikSolAlt);
                    dAlt = Mathf.Max(dAlt, -centikSagAlt);

                    // Üst ana bilet yüzeyi
                    Vector2 pUst = new Vector2(p.x, p.y - (altKalinlik * 0.42f));
                    float dUst = SdfYuvarlakKutu(pUst, new Vector2(yariW, yariH - altKalinlik * 0.42f), koseR) + kagitDalga * 0.35f;
                    float centikSolUst = SdfDaire(pUst, new Vector2(-yariW - 2f, 0f), centikR);
                    float centikSagUst = SdfDaire(pUst, new Vector2(yariW + 2f, 0f), centikR);
                    dUst = Mathf.Max(dUst, -centikSolUst);
                    dUst = Mathf.Max(dUst, -centikSagUst);

                    float aDis = AaMask(dAlt, 1.6f);
                    if (aDis <= 0.001f)
                    {
                        continue;
                    }

                    // Guaj kâğıt dokusu
                    float guaj = Fbm(x * 0.045f + 2.3f, y * 0.07f + 5.1f);
                    float ince = Fbm(x * 0.19f, y * 0.19f);
                    float leke = (guaj - 0.5f) * 0.14f + (ince - 0.5f) * 0.06f;

                    float vOran = Mathf.Clamp01((y - 16f) / (h - 32f));
                    Color yuzeyRenk = Color.Lerp(safranAlt, safranUst, vOran);
                    yuzeyRenk = Color.Lerp(yuzeyRenk, safranAna, 0.35f);
                    yuzeyRenk.r = Mathf.Clamp01(yuzeyRenk.r + leke);
                    yuzeyRenk.g = Mathf.Clamp01(yuzeyRenk.g + leke * 0.85f);
                    yuzeyRenk.b = Mathf.Clamp01(yuzeyRenk.b + leke * 0.45f);

                    // Üst sıcak iç kenar vurgusu
                    if (dUst > -7.5f && dUst < -1.5f && pUst.y > 0f)
                    {
                        float vMask = Mathf.Clamp01(1f - Mathf.Abs(dUst + 4.5f) / 3.0f);
                        yuzeyRenk = Color.Lerp(yuzeyRenk, ustVurgu, vMask * 0.48f);
                    }

                    // Alt kalınlık + hafif kenar gölgesi
                    float altR = Mathf.Clamp01(kabartmaAlt.r + leke * 0.45f);
                    float altG = Mathf.Clamp01(kabartmaAlt.g + leke * 0.4f);
                    float altB = Mathf.Clamp01(kabartmaAlt.b + leke * 0.2f);
                    Color tabanRenk = new Color(altR, altG, altB, 1f);

                    float aUst = AaMask(dUst, 1.5f);
                    Color sonuc = Color.Lerp(tabanRenk, yuzeyRenk, aUst);

                    // Çok ince sıcak dış kontur derinliği
                    if (dAlt > -2.5f)
                    {
                        float kMask = Mathf.Clamp01((dAlt + 2.5f) / 2.5f);
                        sonuc = Color.Lerp(sonuc, koyuKenar, kMask * 0.42f);
                    }

                    sonuc.a = aDis;
                    doku.SetPixel(x, y, sonuc);
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D KesikCizgiUret(int w, int h)
        {
            Texture2D doku = BosDoku(w, h);
            float cx = w * 0.5f;
            int adet = 6;
            float kenar = 12f;
            float adim = (h - kenar * 2f) / adet;
            float parcaYariH = adim * 0.28f;
            float parcaYariW = 4.2f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float minD = 999f;
                    for (int i = 0; i < adet; i++)
                    {
                        float cy = kenar + adim * (i + 0.5f);
                        float d = SdfYuvarlakKutu(new Vector2(x - cx, y - cy), new Vector2(parcaYariW, parcaYariH), 3.6f);
                        minD = Mathf.Min(minD, d);
                    }

                    float a = AaMask(minD, 1.2f);
                    if (a > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D OynatDoluUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 a = new Vector2(size * 0.28f, size * 0.16f);
            Vector2 b = new Vector2(size * 0.28f, size * 0.84f);
            Vector2 c = new Vector2(size * 0.85f, size * 0.50f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = SdfUcgen(new Vector2(x, y), a, c, b) - 7f;
                    float aMask = AaMask(d, 1.4f);
                    if (aMask > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, aMask));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D SeraIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            float kal = 4.2f;
            float cx = size * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float d = 999f;

                    // Taban çizgisi
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(16, 28), new Vector2(112, 28)) - kal);
                    // Yan duvarlar
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(24, 28), new Vector2(24, 58)) - kal);
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(104, 28), new Vector2(104, 58)) - kal);
                    // Kubbe
                    Vector2 dp = p - new Vector2(cx, 58);
                    if (dp.y >= -2f)
                    {
                        float dKubbe = Mathf.Abs(dp.magnitude - 40f) - kal;
                        d = Mathf.Min(d, dKubbe);
                        // Orta kemer kaburgası
                        float elips = new Vector2(dp.x / 20f, dp.y / 40f).magnitude;
                        float dKab = Mathf.Abs(elips - 1f) * 24f - (kal * 0.85f);
                        d = Mathf.Min(d, dKab);
                    }
                    // Orta dikey çizgi
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(cx, 28), new Vector2(cx, 98)) - kal * 0.7f);
                    // Yatay kuşak
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(24, 58), new Vector2(104, 58)) - kal * 0.75f);
                    // Küçük filiz
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(cx, 28), new Vector2(cx, 46)) - 2.6f);
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(cx, 42), new Vector2(cx - 10, 50)) - 2.6f);
                    d = Mathf.Min(d, SdfCizgi(p, new Vector2(cx, 42), new Vector2(cx + 10, 50)) - 2.6f);

                    float a = AaMask(d, 1.4f);
                    if (a > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D AtolyeIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            // Çapraz Kök Çekici silueti (çizgisel)
            Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
            float aci = -45f * Mathf.Deg2Rad;
            float cos = Mathf.Cos(aci);
            float sin = Mathf.Sin(aci);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 r = new Vector2(x, y) - c;
                    Vector2 p = new Vector2(r.x * cos - r.y * sin, r.x * sin + r.y * cos);

                    // Sap dış çerçeve
                    float sap = SdfYuvarlakKutu(p - new Vector2(0, -14), new Vector2(6.5f, 34f), 5f);
                    // Çekiç başı dış çerçeve
                    float bas = SdfYuvarlakKutu(p - new Vector2(0, 26), new Vector2(28f, 14f), 6f);
                    float basIc = SdfYuvarlakKutu(p - new Vector2(0, 26), new Vector2(19f, 5.5f), 2.5f);

                    float dBas = Mathf.Abs(bas) - 4.0f;
                    float dSap = Mathf.Abs(sap) - 3.6f;
                    float d = Mathf.Min(dBas, dSap);
                    d = Mathf.Min(d, basIc);

                    // Çekiç başındaki sapla kesişimi temizle
                    if (bas < 0f && sap < 0f)
                    {
                        d = Mathf.Max(d, -sap - 0.5f);
                    }

                    float a = AaMask(d, 1.4f);
                    if (a > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D OynaIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
            Vector2 a = new Vector2(size * 0.42f, size * 0.34f);
            Vector2 b = new Vector2(size * 0.42f, size * 0.66f);
            Vector2 t = new Vector2(size * 0.70f, size * 0.50f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    float dHalka = Mathf.Abs(SdfDaire(p, c, 46f)) - 4.8f;
                    float dUcgen = SdfUcgen(p, a, t, b) - 3.8f;
                    float d = Mathf.Min(dHalka, dUcgen);
                    float alpha = AaMask(d, 1.4f);
                    if (alpha > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D IstasyonIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 c = new Vector2(size * 0.5f, size * 0.52f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    // Gövde dış çizgi
                    float govde = Mathf.Abs(SdfYuvarlakKutu(p - c, new Vector2(30f, 34f), 11f)) - 4.2f;
                    // Pencere
                    float cam = Mathf.Abs(SdfYuvarlakKutu(p - new Vector2(c.x, c.y + 8f), new Vector2(20f, 13f), 4f)) - 3.2f;
                    // Pantograf
                    float panto1 = SdfCizgi(p, new Vector2(c.x - 16, c.y + 44), new Vector2(c.x + 16, c.y + 44)) - 3.2f;
                    float panto2 = SdfCizgi(p, new Vector2(c.x, c.y + 34), new Vector2(c.x, c.y + 44)) - 3.2f;
                    // Farlar
                    float farSol = SdfDaire(p, new Vector2(c.x - 14, c.y - 16), 5.0f);
                    float farSag = SdfDaire(p, new Vector2(c.x + 14, c.y - 16), 5.0f);
                    // Raylar
                    float raySol = SdfCizgi(p, new Vector2(c.x - 20, c.y - 35), new Vector2(c.x - 28, 16)) - 3.4f;
                    float raySag = SdfCizgi(p, new Vector2(c.x + 20, c.y - 35), new Vector2(c.x + 28, 16)) - 3.4f;

                    float d = Mathf.Min(govde, cam);
                    d = Mathf.Min(d, Mathf.Min(panto1, panto2));
                    d = Mathf.Min(d, Mathf.Min(farSol, farSag));
                    d = Mathf.Min(d, Mathf.Min(raySol, raySag));

                    float alpha = AaMask(d, 1.4f);
                    if (alpha > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D ProfilIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            float cx = size * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    // Baş halkası
                    float bas = Mathf.Abs(SdfDaire(p, new Vector2(cx, 82f), 20f)) - 4.4f;
                    // Omuz/büst yayı
                    Vector2 om = p - new Vector2(cx, 26f);
                    float omuz = 999f;
                    if (om.y >= -2f)
                    {
                        float el = new Vector2(om.x / 36f, om.y / 28f).magnitude;
                        omuz = Mathf.Abs(el - 1f) * 32f - 4.4f;
                    }
                    // Alt çizgi
                    float alt = SdfCizgi(p, new Vector2(cx - 36f, 26f), new Vector2(cx + 36f, 26f)) - 4.2f;

                    float d = Mathf.Min(bas, Mathf.Min(omuz, alt));
                    float alpha = AaMask(d, 1.4f);
                    if (alpha > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D AyarlarIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 c = new Vector2(size * 0.5f, size * 0.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 dVec = new Vector2(x, y) - c;
                    float r = dVec.magnitude;
                    float aci = Mathf.Atan2(dVec.y, dVec.x);

                    // 8 dişli profil
                    float disDalga = Mathf.Clamp01((Mathf.Cos(aci * 8f) + 0.35f) * 1.6f);
                    float disR = Mathf.Lerp(35f, 48f, disDalga);
                    float dDis = r - disR;
                    float dDelik = 17f - r;
                    float d = Mathf.Max(dDis, dDelik);

                    float alpha = AaMask(d, 1.6f);
                    if (alpha > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D PolenIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
            Color disRenk = new Color(0.9882f, 0.7216f, 0.1765f, 1f); // #FCB82D
            Color icRenk = new Color(0.996f, 0.88f, 0.45f, 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y) - c;
                    float minD = 999f;
                    for (int i = 0; i < 5; i++)
                    {
                        float aci = (i * 72f + 18f) * Mathf.Deg2Rad;
                        float cos = Mathf.Cos(aci);
                        float sin = Mathf.Sin(aci);
                        Vector2 lp = new Vector2(p.x * cos + p.y * sin, -p.x * sin + p.y * cos);
                        // Yaprak elips
                        Vector2 ep = new Vector2((lp.x - 27f) / 21f, lp.y / 11.5f);
                        float dYap = (ep.magnitude - 1f) * 14f;
                        minD = Mathf.Min(minD, dYap);
                    }

                    float alpha = AaMask(minD, 1.5f);
                    if (alpha <= 0.001f)
                    {
                        continue;
                    }

                    float merkezYakin = Mathf.Clamp01(1f - p.magnitude / 22f);
                    Color renk = Color.Lerp(disRenk, icRenk, merkezYakin * 0.7f);
                    // İnce merkez koyuluğu
                    if (p.magnitude < 9.5f)
                    {
                        renk = Color.Lerp(renk, new Color(0.45f, 0.24f, 0.03f, 1f), 0.78f);
                    }

                    renk.a = alpha;
                    doku.SetPixel(x, y, renk);
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D FilizIkonUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Color ana = new Color(0.9882f, 0.7216f, 0.1765f, 1f); // #FCB82D
            Color acik = new Color(1f, 0.90f, 0.50f, 1f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    Vector2 p = new Vector2(x, y);
                    // Sap
                    float sap = SdfCizgi(p, new Vector2(60f, 14f), new Vector2(64f, 64f)) - 4.5f;

                    // Sol yaprak
                    Vector2 pSol = p - new Vector2(40f, 76f);
                    float aSol = 38f * Mathf.Deg2Rad;
                    Vector2 lSol = new Vector2(pSol.x * Mathf.Cos(aSol) - pSol.y * Mathf.Sin(aSol), pSol.x * Mathf.Sin(aSol) + pSol.y * Mathf.Cos(aSol));
                    float yapSol = (new Vector2(lSol.x / 26f, lSol.y / 12f).magnitude - 1f) * 14f;

                    // Sağ yaprak
                    Vector2 pSag = p - new Vector2(86f, 80f);
                    float aSag = -28f * Mathf.Deg2Rad;
                    Vector2 lSag = new Vector2(pSag.x * Mathf.Cos(aSag) - pSag.y * Mathf.Sin(aSag), pSag.x * Mathf.Sin(aSag) + pSag.y * Mathf.Cos(aSag));
                    float yapSag = (new Vector2(lSag.x / 28f, lSag.y / 12.5f).magnitude - 1f) * 14f;

                    float d = Mathf.Min(sap, Mathf.Min(yapSol, yapSag));
                    float alpha = AaMask(d, 1.6f);
                    if (alpha > 0.001f)
                    {
                        float t = Mathf.Clamp01((y - 20f) / 80f);
                        Color col = Color.Lerp(ana, acik, t * 0.45f);
                        col.a = alpha;
                        doku.SetPixel(x, y, col);
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D AvatarCerceveUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
            Color krem = new Color(0.9882f, 0.9059f, 0.7451f, 1f); // #FCE7BE
            float r = size * 0.5f - 4f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = Mathf.Abs(SdfDaire(new Vector2(x, y), c, r - 3f)) - 3.6f;
                    float a = AaMask(d, 1.5f);
                    if (a > 0.001f)
                    {
                        krem.a = a;
                        doku.SetPixel(x, y, krem);
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D DaireMaskeUret(int size)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
            float r = size * 0.5f - 2f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = SdfDaire(new Vector2(x, y), c, r);
                    float a = AaMask(d, 1.5f);
                    if (a > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D YuvarlakKartUret(int size, float radius)
        {
            Texture2D doku = BosDoku(size, size);
            Vector2 c = new Vector2(size * 0.5f, size * 0.5f);
            Vector2 hs = new Vector2(size * 0.5f - 1.5f, size * 0.5f - 1.5f);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float d = SdfYuvarlakKutu(new Vector2(x, y) - c, hs, radius);
                    float a = AaMask(d, 1.4f);
                    if (a > 0.001f)
                    {
                        doku.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                    }
                }
            }

            doku.Apply();
            return doku;
        }

        private static Texture2D UstDegradeUret(int w, int h)
        {
            Texture2D doku = BosDoku(w, h);
            Color gece = new Color(0.02352941f, 0.1450980f, 0.2f, 1f); // #062533

            for (int y = 0; y < h; y++)
            {
                // y = h-1 (üst) en opak, y = 0 (alt) tamamen şeffaf
                float t = Mathf.Clamp01(y / (float)(h - 1));
                float alpha = t * t * 0.62f;
                Color c = new Color(gece.r, gece.g, gece.b, alpha);
                for (int x = 0; x < w; x++)
                {
                    doku.SetPixel(x, y, c);
                }
            }

            doku.Apply();
            return doku;
        }
    }
}

using System.Collections.Generic;
using System.IO;
using Glowbite.Sunum;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Glowbite.Editor
{
    /// <summary>
    /// Görev 09 parşömen seviye seçimi. Ölçüler arayuz.json layout.choice (360x640) x 3 = 1080x1920.
    /// "Kart Panelini Yenile" yalnız bu paneli değiştirir; sahnenin kalanına dokunmaz.
    /// </summary>
    public static class Savas06KartPaneliKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string Klasor = "Assets/Glowbite/Art/UI/Savas06/Secim";
        private const string FontBoldYolu = "Assets/Glowbite/Art/UI/Menu01/Yazi/OpenSans-Bold SDF.asset";
        private const string FontExtraYolu = "Assets/Glowbite/Art/UI/Menu01/Yazi/OpenSans-ExtraBold SDF.asset";

        private static readonly Color Murekkep = Hex("#062533");
        private static readonly Color Krem = Hex("#FCE7BE");
        private static readonly Color Safran = Hex("#FCB82D");
        private static readonly Color Nane = Hex("#67E5C8");

        [MenuItem("Glowbite/GorselV2/09 Kart Panelini Yenile")]
        public static void PaneliYenile()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("SECIM09_HATA: Once Play modundan cikin.");
                return;
            }
            Scene sahne = SceneManager.GetActiveScene();
            if (sahne.path != SahneYolu)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                sahne = EditorSceneManager.OpenScene(SahneYolu);
            }

            Savas3DOyunKontrolcu ctrl = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>();
            GuvenliAlanUyarlayici safe = Object.FindAnyObjectByType<GuvenliAlanUyarlayici>();
            if (ctrl == null || safe == null)
            {
                Debug.LogError("SECIM09_HATA: Savas3DOyunKontrolcu veya guvenli alan bulunamadi.");
                return;
            }

            Transform eski = safe.transform.Find("KartSecimPaneli");
            int sira = eski != null ? eski.GetSiblingIndex() : safe.transform.childCount;
            if (eski != null) Object.DestroyImmediate(eski.gameObject);

            KartSecimGorunumu gorunum = Kur(safe.transform);
            gorunum.transform.SetSiblingIndex(sira);

            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("kartGorunumu").objectReferenceValue = gorunum;
            // Ikiz Darbe artik kartla acilir (P1 M1 M2 M3 + P2).
            so.FindProperty("ikizDarbeBaslangicAcik").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("SECIM09_PANEL_KURULDU");
        }

        private const string KuleModeli = "Assets/Glowbite/External3D/Local3D/Savas06/Lamba.fbx";
        private const string KuleMalzemesi = "Assets/Glowbite/Materials/Savas06/MatSavas06_BitPalet.mat";

        /// <summary>
        /// Paneli yeniden kurmadan altı yolun simgelerini ve Cep Kulesi yer tutucusunu bağlar.
        /// </summary>
        [MenuItem("Glowbite/GorselV2/14 Yetenek Baglantilari")]
        public static void YetenekBaglantilari()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("YETENEK_HATA: Once Play modundan cikin.");
                return;
            }
            Scene sahne = SceneManager.GetActiveScene();
            if (sahne.path != SahneYolu)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                sahne = EditorSceneManager.OpenScene(SahneYolu);
            }

            Savas3DOyunKontrolcu ctrl = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>();
            KartSecimGorunumu gorunum = Object.FindAnyObjectByType<KartSecimGorunumu>(FindObjectsInactive.Include);
            GameObject kule = AssetDatabase.LoadAssetAtPath<GameObject>(KuleModeli);
            Material kuleMat = AssetDatabase.LoadAssetAtPath<Material>(KuleMalzemesi);
            if (ctrl == null || gorunum == null || kule == null || kuleMat == null)
            {
                Debug.LogError($"YETENEK_HATA: ctrl={ctrl != null} panel={gorunum != null} model={kule != null} mat={kuleMat != null}");
                return;
            }

            var sozluk = new Dictionary<string, Sprite>();
            Kaydet(sozluk, "IkonKule", Ciz(256, 256, KuleIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonElement", Ciz(256, 256, ElementIkonu), Vector4.zero);
            // Atölye ve Profil kartlarındaki Tohum Yayı simgesi (menü 13 kullanır).
            Kaydet(sozluk, "IkonYay", Ciz(256, 256, YayIkonu), Vector4.zero);

            SerializedObject panel = new SerializedObject(gorunum);
            SerializedProperty ikon = panel.FindProperty("dalIkonlari");
            ikon.arraySize = 6;
            ikon.GetArrayElementAtIndex(4).objectReferenceValue = sozluk["IkonKule"];
            ikon.GetArrayElementAtIndex(5).objectReferenceValue = sozluk["IkonElement"];
            panel.ApplyModifiedPropertiesWithoutUndo();

            SerializedObject so = new SerializedObject(ctrl);
            so.FindProperty("geciciKule").objectReferenceValue = kule;
            so.FindProperty("geciciKuleMat").objectReferenceValue = kuleMat;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("YETENEK_BAGLANDI");
        }

        public static KartSecimGorunumu Kur(Transform guvenliAlan)
        {
            Dictionary<string, Sprite> sp = SpriteleriUret();
            TMP_FontAsset bold = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontBoldYolu);
            TMP_FontAsset extra = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontExtraYolu) ?? bold;

            RectTransform panel = Kutu("KartSecimPaneli", guvenliAlan);
            panel.anchorMin = Vector2.zero;
            panel.anchorMax = Vector2.one;
            panel.offsetMin = panel.offsetMax = Vector2.zero;
            KartSecimGorunumu gorunum = panel.gameObject.AddComponent<KartSecimGorunumu>();

            // Karartma güvenli alan boşluklarını da örter.
            Image karartma = Resim("Karartma", panel, null, new Color(Murekkep.r, Murekkep.g, Murekkep.b, 0.86f));
            karartma.raycastTarget = true;
            karartma.rectTransform.anchorMin = Vector2.zero;
            karartma.rectTransform.anchorMax = Vector2.one;
            karartma.rectTransform.offsetMin = new Vector2(-400f, -400f);
            karartma.rectTransform.offsetMax = new Vector2(400f, 400f);

            RectTransform icerik = Kutu("Icerik", panel);
            icerik.anchorMin = icerik.anchorMax = icerik.pivot = new Vector2(0.5f, 0.5f);
            icerik.sizeDelta = new Vector2(1080f, 1920f);

            Yerlestir(Resim("Elmas", icerik, sp["Elmas"], Nane).rectTransform, 506f, 170f, 68f, 80f);
            TMP_Text seviye = Yazi("SeviyeBaslik", icerik, "SEVİYE 2", extra, 116f, Krem, TextAlignmentOptions.Center);
            Yerlestir(seviye.rectTransform, 40f, 260f, 1000f, 136f);
            TMP_Text alt = Yazi("AltBaslik", icerik, "Bir güç seç", bold, 50f, Krem, TextAlignmentOptions.Center);
            Yerlestir(alt.rectTransform, 240f, 400f, 600f, 66f);
            Yerlestir(Resim("CizgiSol", icerik, null, Nane).rectTransform, 220f, 432f, 90f, 6f);
            Yerlestir(Resim("CizgiSag", icerik, null, Nane).rectTransform, 770f, 432f, 90f, 6f);

            ParsomenKart[] kartlar = new ParsomenKart[3];
            for (int i = 0; i < 3; i++)
            {
                kartlar[i] = KartKur(icerik, i, sp, bold, extra);
            }

            // Yenile: 152x48 dp dokunma alanı.
            RectTransform yenile = Kutu("YenileButon", icerik);
            Yerlestir(yenile, 312f, 1596f, 456f, 144f);
            Image hit = yenile.gameObject.AddComponent<Image>();
            hit.color = new Color(1f, 1f, 1f, 0f);
            CanvasGroup yenileGrup = yenile.gameObject.AddComponent<CanvasGroup>();
            ModernButonEfekti yenileButon = yenile.gameObject.AddComponent<ModernButonEfekti>();
            BasisAyarla(yenileButon);
            Yerlestir(Resim("Ikon", yenile, sp["Yenile"], Krem).rectTransform, 34f, 32f, 80f, 80f);
            TMP_Text yenileYazi = Yazi("Metin", yenile, "Yenile (1)", extra, 52f, Krem, TextAlignmentOptions.Left);
            Yerlestir(yenileYazi.rectTransform, 136f, 30f, 300f, 84f);

            SerializedObject so = new SerializedObject(gorunum);
            so.FindProperty("icerik").objectReferenceValue = icerik;
            so.FindProperty("seviyeBaslik").objectReferenceValue = seviye;
            so.FindProperty("normalZemin").objectReferenceValue = sp["Parsomen"];
            so.FindProperty("altinZemin").objectReferenceValue = sp["ParsomenAltin"];
            so.FindProperty("yenileButon").objectReferenceValue = yenileButon;
            so.FindProperty("yenileGrup").objectReferenceValue = yenileGrup;
            so.FindProperty("yenileYazi").objectReferenceValue = yenileYazi;

            string[] ikonlar = { "IkonKalp", "IkonIgne", "IkonPirpir", "IkonCekic", "IkonKule", "IkonElement" };
            SerializedProperty ikonProp = so.FindProperty("dalIkonlari");
            ikonProp.arraySize = ikonlar.Length;
            for (int i = 0; i < ikonlar.Length; i++)
            {
                ikonProp.GetArrayElementAtIndex(i).objectReferenceValue = sp[ikonlar[i]];
            }

            SerializedProperty kartProp = so.FindProperty("kartlar");
            kartProp.arraySize = kartlar.Length;
            for (int i = 0; i < kartlar.Length; i++)
            {
                SerializedProperty e = kartProp.GetArrayElementAtIndex(i);
                ParsomenKart k = kartlar[i];
                e.FindPropertyRelative("buton").objectReferenceValue = k.buton;
                e.FindPropertyRelative("grup").objectReferenceValue = k.grup;
                e.FindPropertyRelative("zemin").objectReferenceValue = k.zemin;
                e.FindPropertyRelative("ikonKutusu").objectReferenceValue = k.ikonKutusu;
                e.FindPropertyRelative("ikon").objectReferenceValue = k.ikon;
                e.FindPropertyRelative("baslik").objectReferenceValue = k.baslik;
                e.FindPropertyRelative("etki").objectReferenceValue = k.etki;
                e.FindPropertyRelative("dalYazi").objectReferenceValue = k.dalYazi;
                e.FindPropertyRelative("birlesimEtiketi").objectReferenceValue = k.birlesimEtiketi;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            panel.gameObject.SetActive(false);
            return gorunum;
        }

        // Alan y=492, kart 984x332, aralık 36: üç hit alanı ayrık.
        private static ParsomenKart KartKur(RectTransform ebeveyn, int i, Dictionary<string, Sprite> sp, TMP_FontAsset bold, TMP_FontAsset extra)
        {
            ParsomenKart k = new ParsomenKart();
            RectTransform kart = Kutu($"Kart_{i}", ebeveyn);
            Yerlestir(kart, 48f, 492f + i * 368f, 984f, 332f);

            k.zemin = kart.gameObject.AddComponent<Image>();
            k.zemin.sprite = sp["Parsomen"];
            k.grup = kart.gameObject.AddComponent<CanvasGroup>();
            k.buton = kart.gameObject.AddComponent<ModernButonEfekti>();
            BasisAyarla(k.buton);

            k.ikonKutusu = Resim("IkonKutusu", kart, sp["Boya"], Color.white);
            Yerlestir(k.ikonKutusu.rectTransform, 34f, 34f, 264f, 264f);
            k.ikon = Resim("Ikon", k.ikonKutusu.transform, sp["IkonKalp"], Color.white);
            k.ikon.preserveAspect = true;
            Yerlestir(k.ikon.rectTransform, 30f, 30f, 204f, 204f);

            Yerlestir(Resim("Ayrac", kart, null, new Color(Murekkep.r, Murekkep.g, Murekkep.b, 0.45f)).rectTransform, 324f, 48f, 5f, 236f);

            k.baslik = Yazi("Baslik", kart, "Zırhlı Kalp", extra, 62f, Murekkep, TextAlignmentOptions.Left);
            Yerlestir(k.baslik.rectTransform, 356f, 34f, 590f, 86f);
            SigdirmaAyarla(k.baslik, 42f, 62f);

            k.etki = Yazi("Etki", kart, "Açıklama", bold, 40f, Murekkep, TextAlignmentOptions.TopLeft);
            Yerlestir(k.etki.rectTransform, 356f, 124f, 590f, 124f);
            SigdirmaAyarla(k.etki, 32f, 40f);

            k.dalYazi = Yazi("DalSeviye", kart, "DAYANIKLILIK · Sv. 1", extra, 30f, Murekkep, TextAlignmentOptions.Left);
            Yerlestir(k.dalYazi.rectTransform, 356f, 254f, 590f, 46f);

            // Birleşim etiketi kartın içinde kalır; alttaki karta taşmaz.
            Image etiket = Resim("BirlesimEtiketi", kart, sp["Etiket"], Safran);
            etiket.type = Image.Type.Sliced;
            Yerlestir(etiket.rectTransform, 344f, 242f, 606f, 64f);
            Yerlestir(Resim("Cekic", etiket.transform, sp["IkonCekic"], Color.white).rectTransform, 18f, 6f, 52f, 52f);
            TMP_Text etiketYazi = Yazi("Metin", etiket.transform, "İkiz Darbe açılır", extra, 34f, Murekkep, TextAlignmentOptions.Center);
            Yerlestir(etiketYazi.rectTransform, 76f, 6f, 510f, 52f);
            k.birlesimEtiketi = etiket.gameObject;
            etiket.gameObject.SetActive(false);
            return k;
        }

        private static void BasisAyarla(ModernButonEfekti buton)
        {
            SerializedObject so = new SerializedObject(buton);
            so.FindProperty("yanlisDokunmaKorumaSuresi").floatValue = KartSecimGorunumu.SecimKorumaSn;
            so.FindProperty("basisOlcek").floatValue = 0.965f;
            so.FindProperty("basisSuresi").floatValue = 0.075f;
            so.FindProperty("donusSuresi").floatValue = 0.125f;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static RectTransform Kutu(string ad, Transform ebeveyn)
        {
            GameObject go = new GameObject(ad, typeof(RectTransform));
            go.layer = ebeveyn.gameObject.layer;
            go.transform.SetParent(ebeveyn, false);
            return go.GetComponent<RectTransform>();
        }

        // Üst-sol köşeden tasarım koordinatı; pivot merkezde (ölçek animasyonu için).
        private static void Yerlestir(RectTransform rt, float x, float y, float w, float h)
        {
            rt.anchorMin = rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = new Vector2(x + w * 0.5f, -(y + h * 0.5f));
            rt.sizeDelta = new Vector2(w, h);
        }

        private static Image Resim(string ad, Transform ebeveyn, Sprite sprite, Color renk)
        {
            Image img = Kutu(ad, ebeveyn).gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = renk;
            img.raycastTarget = false;
            return img;
        }

        private static TMP_Text Yazi(string ad, Transform ebeveyn, string metin, TMP_FontAsset font, float boyut, Color renk, TextAlignmentOptions hiza)
        {
            TextMeshProUGUI tmp = Kutu(ad, ebeveyn).gameObject.AddComponent<TextMeshProUGUI>();
            if (font != null) tmp.font = font;
            tmp.text = metin;
            tmp.fontSize = boyut;
            tmp.color = renk;
            tmp.alignment = hiza;
            tmp.raycastTarget = false;
            tmp.textWrappingMode = TextWrappingModes.Normal;
            return tmp;
        }

        private static void SigdirmaAyarla(TMP_Text yazi, float enAz, float enCok)
        {
            yazi.enableAutoSizing = true;
            yazi.fontSizeMin = enAz;
            yazi.fontSizeMax = enCok;
        }

        private static Color Hex(string hex)
        {
            ColorUtility.TryParseHtmlString(hex, out Color c);
            return c;
        }

        // ---- Dokular ----

        private static Dictionary<string, Sprite> SpriteleriUret()
        {
            Directory.CreateDirectory(Klasor);
            var sozluk = new Dictionary<string, Sprite>();
            Kaydet(sozluk, "Parsomen", Parsomen(false), Vector4.zero);
            Kaydet(sozluk, "ParsomenAltin", Parsomen(true), Vector4.zero);
            Kaydet(sozluk, "Boya", Boya(), Vector4.zero);
            Kaydet(sozluk, "Etiket", Ciz(128, 64, p => Katman(Color.clear, Color.white, Kutucuk(p, new Vector2(64f, 32f), new Vector2(62f, 30f), 28f))), new Vector4(32f, 30f, 32f, 30f));
            Kaydet(sozluk, "Elmas", Ciz(80, 96, p => Katman(Color.clear, Color.white, (Mathf.Abs(p.x - 40f) / 36f + Mathf.Abs(p.y - 48f) / 44f - 1f) * 28f)), Vector4.zero);
            Kaydet(sozluk, "Yenile", Ciz(128, 128, YenileIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonKalp", Ciz(256, 256, KalpIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonIgne", Ciz(256, 256, IgneIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonPirpir", Ciz(256, 256, PirpirIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonCekic", Ciz(256, 256, CekicIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonKule", Ciz(256, 256, KuleIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonElement", Ciz(256, 256, ElementIkonu), Vector4.zero);
            Kaydet(sozluk, "IkonYay", Ciz(256, 256, YayIkonu), Vector4.zero);
            return sozluk;
        }

        private static void Kaydet(Dictionary<string, Sprite> sozluk, string ad, Texture2D doku, Vector4 kenar)
        {
            string yol = $"{Klasor}/UI_Secim_{ad}.png";
            File.WriteAllBytes(yol, doku.EncodeToPNG());
            Object.DestroyImmediate(doku);
            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);

            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.alphaIsTransparency = true;
            ti.mipmapEnabled = false;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.spriteBorder = kenar;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.SaveAndReimport();
            sozluk[ad] = AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        }

        private delegate Color Boyayici(Vector2 p);

        private static Texture2D Ciz(int w, int h, Boyayici boyayici)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var piksel = new Color[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    piksel[y * w + x] = boyayici(new Vector2(x + 0.5f, y + 0.5f));
                }
            }
            t.SetPixels(piksel);
            t.Apply();
            return t;
        }

        private static float Gurultu(Vector2 p, float olcek)
        {
            return Mathf.PerlinNoise(p.x * olcek + 17.3f, p.y * olcek + 41.7f) - 0.5f;
        }

        // İşaretli mesafe (negatif = içeride) ile yumuşak kenarlı katman.
        private static Color Katman(Color alt, Color ust, float d)
        {
            float a = ust.a * Mathf.Clamp01(0.5f - d);
            float toplam = a + alt.a * (1f - a);
            if (toplam <= 0.0001f) return Color.clear;
            Color c = (ust * a + alt * (alt.a * (1f - a))) / toplam;
            c.a = toplam;
            return c;
        }

        private static float Kutucuk(Vector2 p, Vector2 merkez, Vector2 yari, float r)
        {
            Vector2 d = new Vector2(Mathf.Abs(p.x - merkez.x), Mathf.Abs(p.y - merkez.y)) - yari + new Vector2(r, r);
            return Mathf.Min(Mathf.Max(d.x, d.y), 0f) + new Vector2(Mathf.Max(d.x, 0f), Mathf.Max(d.y, 0f)).magnitude - r;
        }

        private static float Daire(Vector2 p, float x, float y, float r)
        {
            return Vector2.Distance(p, new Vector2(x, y)) - r;
        }

        private static float Cizgi(Vector2 p, Vector2 a, Vector2 b, float r)
        {
            Vector2 pa = p - a, ba = b - a;
            float h = Mathf.Clamp01(Vector2.Dot(pa, ba) / ba.sqrMagnitude);
            return (pa - ba * h).magnitude - r;
        }

        // Yırtık kenarlı, lifli krem kâğıt; altın sürümde safran çerçeve (yalnız birleşim açan kart).
        private static Texture2D Parsomen(bool altin)
        {
            return Ciz(984, 332, p =>
            {
                float yirtik = Gurultu(p, 0.045f) * 9f + Gurultu(p, 0.19f) * 4f;
                float d = Kutucuk(p, new Vector2(492f, 166f), new Vector2(482f, 156f), 34f) + yirtik;
                float leke = Gurultu(p, 0.011f) * 0.09f + Gurultu(p, 0.09f) * 0.045f + Gurultu(new Vector2(p.x * 0.12f, p.y), 0.35f) * 0.035f;
                Color kagit = Hex("#FCE7BE");
                kagit = new Color(kagit.r + leke, kagit.g + leke, kagit.b + leke, 1f);
                float kenarKoyu = Mathf.InverseLerp(-30f, 0f, d);
                kagit = Color.Lerp(kagit, Hex("#D9B57C"), kenarKoyu * kenarKoyu * 0.8f);
                if (altin && d > -13f) kagit = Color.Lerp(Safran, Hex("#FFE08A"), Gurultu(p, 0.06f) + 0.3f);
                return Katman(Color.clear, kagit, d);
            });
        }

        // Guaj fırça lekesi; Image.color ile dal rengine boyanır.
        private static Texture2D Boya()
        {
            return Ciz(264, 264, p =>
            {
                float d = Kutucuk(p, new Vector2(132f, 132f), new Vector2(122f, 122f), 30f) + Gurultu(p, 0.035f) * 18f + Gurultu(p, 0.14f) * 6f;
                float v = 0.92f + Gurultu(p, 0.022f) * 0.28f + Gurultu(p, 0.16f) * 0.12f;
                return Katman(Color.clear, new Color(v, v, v, 1f), d);
            });
        }

        private static Color Parca(Color alt, Color renk, float d)
        {
            return Katman(Katman(alt, Murekkep, d - 8f), renk, d);
        }

        private static float Kalp(Vector2 p)
        {
            float x = Mathf.Abs(p.x - 128f);
            float lob = Daire(new Vector2(x, p.y), 40f, 152f, 56f);
            float uc = Mathf.Max(Cizgi(new Vector2(x, p.y), new Vector2(0f, 72f), new Vector2(42f, 126f), 38f), -(p.y - 36f));
            return Mathf.Min(lob, Mathf.Min(uc, Kutucuk(new Vector2(x, p.y), new Vector2(24f, 126f), new Vector2(30f, 34f), 10f)));
        }

        private static Color KalpIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Hex("#D8434A"), Kalp(p));
            c = Katman(c, new Color(1f, 0.72f, 0.68f, 0.9f), Daire(p, 80f, 170f, 17f));
            return c;
        }

        private static Color IgneIkonu(Vector2 p)
        {
            Color c = Color.clear;
            for (int i = -1; i <= 1; i++)
            {
                Vector2 kay = new Vector2(i * 52f, -i * 52f);
                Vector2 a = new Vector2(62f, 62f) + kay * 0.7f, b = new Vector2(190f, 190f) + kay * 0.7f;
                c = Parca(c, Hex("#FCE7BE"), Cizgi(p, a, b, 8f));
                c = Parca(c, Hex("#67E5C8"), Daire(p, b.x, b.y, 17f));
                c = Parca(c, Hex("#FCB82D"), Cizgi(p, a, a + new Vector2(18f, 18f), 14f));
            }
            return c;
        }

        private static Color PirpirIkonu(Vector2 p)
        {
            Color kanat = Hex("#BFF3E6");
            Vector2 q = new Vector2(128f - Mathf.Abs(p.x - 128f), p.y);
            Color c = Parca(Color.clear, kanat, Cizgi(q, new Vector2(86f, 150f), new Vector2(52f, 186f), 30f));
            c = Parca(c, kanat, Cizgi(q, new Vector2(84f, 128f), new Vector2(46f, 118f), 22f));
            c = Parca(c, Hex("#FFD65A"), Daire(p, 128f, 82f, 40f));
            c = Parca(c, Hex("#B98A3E"), Daire(p, 128f, 144f, 50f));
            c = Katman(c, Murekkep, Kutucuk(p, new Vector2(128f, 142f), new Vector2(36f, 24f), 22f));
            c = Katman(c, Nane, Daire(q, 112f, 144f, 8f));
            c = Katman(c, Murekkep, Cizgi(q, new Vector2(110f, 188f), new Vector2(94f, 222f), 5f));
            c = Parca(c, Hex("#FFD65A"), Daire(q, 94f, 222f, 9f));
            return c;
        }

        private static Color CekicIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Hex("#8A5A34"), Cizgi(p, new Vector2(54f, 50f), new Vector2(152f, 148f), 17f));
            Vector2 eksen = new Vector2(0.7071f, -0.7071f);
            Vector2 merkez = new Vector2(164f, 160f);
            c = Parca(c, Hex("#AEBFC4"), Cizgi(p, merkez - eksen * 52f, merkez + eksen * 52f, 34f));
            c = Katman(c, Hex("#FCB82D"), Cizgi(p, new Vector2(132f, 128f), new Vector2(194f, 190f), 9f));
            return c;
        }

        // Kavisli filiz yayı, kiriş ve safran uçlu ok.
        private static Color YayIkonu(Vector2 p)
        {
            var merkez = new Vector2(60f, 60f);
            float kol = 1000f;
            var onceki = Vector2.zero;
            for (int i = 0; i <= 12; i++)
            {
                float a = Mathf.Lerp(-8f, 98f, i / 12f) * Mathf.Deg2Rad;
                Vector2 n = merkez + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 146f;
                if (i > 0) kol = Mathf.Min(kol, Cizgi(p, onceki, n, 14f));
                onceki = n;
            }
            Color c = Parca(Color.clear, Hex("#FCE7BE"), Cizgi(p, new Vector2(204f, 40f), new Vector2(40f, 204f), 4f));
            c = Parca(c, Hex("#6FBF5A"), kol);
            c = Parca(c, Hex("#8A5A34"), Cizgi(p, new Vector2(64f, 64f), new Vector2(188f, 188f), 7f));
            c = Parca(c, Hex("#FCB82D"), Ucgen(p, new Vector2(214f, 214f), new Vector2(166f, 198f), new Vector2(198f, 166f)));
            c = Parca(c, Hex("#67E5C8"), Daire(p, 62f, 62f, 18f));
            return c;
        }

        private static Color KuleIkonu(Vector2 p)
        {
            Color c = Parca(Color.clear, Hex("#8A5A34"), Kutucuk(p, new Vector2(128f, 98f), new Vector2(20f, 44f), 8f));
            c = Parca(c, Hex("#D9A44E"), Kutucuk(p, new Vector2(128f, 50f), new Vector2(72f, 22f), 16f));
            c = Parca(c, Hex("#D9A44E"), Cizgi(p, new Vector2(150f, 168f), new Vector2(214f, 188f), 18f));
            c = Parca(c, Hex("#FCB82D"), Daire(p, 118f, 160f, 54f));
            c = Parca(c, Hex("#FCE7BE"), Daire(p, 112f, 166f, 20f));
            c = Katman(c, Murekkep, Daire(p, 116f, 166f, 8f));
            return c;
        }

        // Altı kollu kar kristali.
        private static Color ElementIkonu(Vector2 p)
        {
            var orta = new Vector2(128f, 128f);
            float kol = 1000f;
            for (int i = 0; i < 6; i++)
            {
                float a = (i * 60f + 30f) * Mathf.Deg2Rad;
                var yon = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Vector2 bogum = orta + yon * 56f;
                kol = Mathf.Min(kol, Cizgi(p, orta, orta + yon * 90f, 10f));
                for (int s = -1; s <= 1; s += 2)
                {
                    float b = a + s * 50f * Mathf.Deg2Rad;
                    kol = Mathf.Min(kol, Cizgi(p, bogum, bogum + new Vector2(Mathf.Cos(b), Mathf.Sin(b)) * 30f, 8f));
                }
            }
            Color c = Parca(Color.clear, Hex("#A8DEFF"), kol);
            c = Parca(c, Hex("#FCE7BE"), Daire(p, 128f, 128f, 22f));
            return c;
        }

        private static Color YenileIkonu(Vector2 p)
        {
            Vector2 v = p - new Vector2(64f, 64f);
            float halka = Mathf.Abs(v.magnitude - 40f) - 7f;
            float aci = Mathf.Atan2(v.y, v.x) * Mathf.Rad2Deg;
            if ((aci > 5f && aci < 50f) || (aci > -175f && aci < -130f)) halka = 20f;
            Color c = Katman(Color.clear, Color.white, halka);
            // İki ok ucu.
            c = Katman(c, Color.white, Ucgen(p, new Vector2(88f, 66f), new Vector2(120f, 66f), new Vector2(104f, 46f)));
            c = Katman(c, Color.white, Ucgen(p, new Vector2(40f, 62f), new Vector2(8f, 62f), new Vector2(24f, 82f)));
            return c;
        }

        private static float Ucgen(Vector2 p, Vector2 a, Vector2 b, Vector2 c)
        {
            float Kenar(Vector2 u, Vector2 v) => Vector2.Dot(p - u, new Vector2(v.y - u.y, u.x - v.x).normalized);
            float d1 = Kenar(a, b), d2 = Kenar(b, c), d3 = Kenar(c, a);
            float yon = Mathf.Sign((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x));
            return Mathf.Max(d1 * yon, Mathf.Max(d2 * yon, d3 * yon));
        }
    }
}

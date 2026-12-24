using System.Collections.Generic;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using V3 = Glowbite.Editor.ArayuzV3;

namespace Glowbite.Editor
{
    /// <summary>
    /// Ilk_Fikir gecesi: koyu petrol ortam gölgesi, eğik temiz ay ışığı, tek dilli indigo böcekler, baskın jeneratör, fener konisi ve skil butonu.
    /// 12, 15 veya 18 yeniden çalıştırılırsa ardından menü 22 çalıştırılır; 22 bu menüyü de çağırır.
    /// </summary>
    public static class Savas06GeceKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string Mat = "Assets/Glowbite/Materials/";
        private const string Prefab = "Assets/Glowbite/Prefabs3D/Savas06/";
        private const string FenerAd = "MiraFeneri";

        // Gece tonu. Böcek ve zemin okunmazsa önce GokOrtam açılır, fener kısılmaz.
        // Yönlü ışık cam çatıdan süzülen hafif sıcak ay, gölge derin petrol-laciverttir: karşıtlık ikisinin arasındadır.
        public static readonly Color AyRenk = new Color(0.98f, 0.89f, 0.77f);
        public const float AySiddet = 1.55f;
        public const float DolguSiddet = 0.10f;
        public const float AyGolge = 0.92f;
        public static readonly Color GokOrtam = new Color(0.112f, 0.238f, 0.372f);
        public static readonly Color UfukOrtam = new Color(0.080f, 0.176f, 0.288f);
        public static readonly Color YerOrtam = new Color(0.034f, 0.076f, 0.136f);
        public static readonly Color Sis = new Color(0.032f, 0.094f, 0.150f);
        public static readonly Color ArkaPlan = new Color(0.017f, 0.055f, 0.095f);
        public const float SpotSiddet = 420f;

        [MenuItem("Glowbite/GorselV2/19 Gece, Fener Konisi ve Skil Butonu")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var oyun = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>(FindObjectsInactive.Include);
            if (sahne.path != SahneYolu || oyun == null) { Debug.LogError("GECE_HATA: CamSera_Savas açık değil"); return; }

            IsikKur();
            BocekKur();
            JeneratorKur();
            var so = new SerializedObject(oyun);
            so.FindProperty("fener").objectReferenceValue = FenerKur();
            so.FindProperty("skilButonu").objectReferenceValue = SkilButonuKur();
            so.ApplyModifiedPropertiesWithoutUndo();

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("GECE_KURULDU");
        }

        // ---- Işık ----

        private static void IsikKur()
        {
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (l.name == "SeraAnaIsik")
                {
                    l.color = AyRenk;
                    l.intensity = AySiddet;
                    l.shadowStrength = AyGolge;
                    Savas06CamSeraKurucu.PencereCerezi(l);
                }
                else if (l.name == "SeraDolguIsik") l.intensity = DolguSiddet;
                else if (l.name == "JeneratorIsik") { l.intensity = Savas06AtmosferKurucu.JeneratorSiddet; l.range = 8.5f; }
                else if (l.name.StartsWith("LambaIsik_")) l.intensity = Savas06AtmosferKurucu.FenerSiddet;
            }
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = GokOrtam;
            RenderSettings.ambientEquatorColor = UfukOrtam;
            RenderSettings.ambientGroundColor = YerOrtam;
            RenderSettings.fogColor = Sis;
            if (Camera.main != null) Camera.main.backgroundColor = ArkaPlan;

            // Jeneratör yanınca sera ısınır ama gece kalır.
            var mimari = new SerializedObject(Object.FindAnyObjectByType<SeraMimariGorunumu>(FindObjectsInactive.Include));
            mimari.FindProperty("kuzeyIsik").colorValue = new Color(0.62f, 0.84f, 0.82f);
            mimari.FindProperty("kuzeyGok").colorValue = new Color(0.098f, 0.236f, 0.322f);
            mimari.FindProperty("kuzeyUfuk").colorValue = new Color(0.070f, 0.176f, 0.240f);
            mimari.FindProperty("fenerIsik").colorValue = new Color(1.00f, 0.86f, 0.66f);
            mimari.FindProperty("fenerSiddet").floatValue = 1.3f;
            mimari.FindProperty("fenerOrtam").floatValue = 1.3f;
            mimari.ApplyModifiedPropertiesWithoutUndo();
        }

        // ---- Böcekler ----

        public static void BocekKur()
        {
            Savas06DusmanKurucu.MateryalleriYenile();
            Texture palet = AssetDatabase.LoadAssetAtPath<Material>(Mat + "Savas06/MatSavas06_BitPalet.mat").GetTexture("_BaseMap");
            Material bit = Savas06DusmanKurucu.KitinMateryali(Mat + "Dusman/Mat_Bit_Kitin.mat", palet, new Color(0.205f, 0.265f, 0.405f), Savas06DusmanKurucu.KoyuKitin, 0.096f);
            bit.SetFloat("_PaletGozu", 1f);
            // Boss aynı mat indigo, bir ton mora yakın: dizinin en ağır üyesi.
            Savas06DusmanKurucu.KitinMateryali(Mat + "Savas06/MatSavas06_BossKabuk.mat", palet, new Color(0.265f, 0.240f, 0.420f), new Color(0.125f, 0.110f, 0.215f), 0.096f).SetFloat("_PaletGozu", 1f);
            foreach (string ad in new[] { "PF_Bit_V2", "PF_Kosucu_V2", "PF_Kabuk_V2", "PF_Tokmak_V2" })
            {
                using (var p = new PrefabUtility.EditPrefabContentsScope(Prefab + ad + ".prefab"))
                {
                    foreach (SkinnedMeshRenderer r in p.prefabContentsRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true)) r.sharedMaterial = bit;
                }
            }
        }

        // ---- Jeneratör ----

        private static void JeneratorKur()
        {
            var so = new SerializedObject(Object.FindAnyObjectByType<BolgeJeneratorGorunumu>(FindObjectsInactive.Include));
            so.FindProperty("haleMat").objectReferenceValue = HaleMat();
            GameObject isik = GameObject.Find("JeneratorIsik");
            so.FindProperty("isik").objectReferenceValue = isik != null ? isik.GetComponent<Light>() : null;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Material HaleMat()
        {
            Material m = Al("Savas06/MatSavas06_JeneratorHale", "Glowbite/SoftDisc");
            m.SetColor("_BaseColor", new Color(1.35f, 0.74f, 0.24f, 0.46f));
            m.SetFloat("_Inner", 0f);
            m.SetFloat("_Outer", 0.5f);
            m.renderQueue = 2995;
            return m;
        }

        private static Material Al(string ad, string shader)
        {
            string yol = Mat + ad + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, yol); }
            EditorUtility.SetDirty(m);
            return m;
        }

        // ---- Fener ----

        public static FenerGorunumu FenerKur()
        {
            GameObject eski = GameObject.Find(FenerAd);
            if (eski != null) Object.DestroyImmediate(eski);

            var kok = new GameObject(FenerAd);
            var isik = new GameObject("FenerSpot").AddComponent<Light>();
            isik.transform.SetParent(kok.transform, false);
            FenerGorunumu.SpotYerlestir(isik.transform);
            isik.type = LightType.Spot;
            isik.color = new Color(1f, 0.72f, 0.36f);
            isik.intensity = SpotSiddet;
            isik.range = 18f;
            isik.spotAngle = 42f;
            isik.innerSpotAngle = 9f;
            // Mobil RP ek ışık gölgesi desteklemez; gölge ana ışıktan gelir.
            isik.shadows = LightShadows.None;
            isik.renderMode = LightRenderMode.ForcePixel;

            Material koni = Al("Savas06/MatSavas06_FenerKonisi", "Glowbite/FenerKonisi");
            koni.SetColor("_BaseColor", new Color(1f, 0.70f, 0.28f));
            koni.SetFloat("_Zemin", 0.03f);
            koni.SetFloat("_Hava", 0.17f);
            koni.SetFloat("_Ortu", 0f);

            var f = kok.AddComponent<FenerGorunumu>();
            var so = new SerializedObject(f);
            so.FindProperty("spot").objectReferenceValue = isik;
            so.FindProperty("koniMat").objectReferenceValue = koni;
            so.FindProperty("toz").objectReferenceValue = TozKur(kok.transform);
            so.ApplyModifiedPropertiesWithoutUndo();
            return f;
        }

        // Koninin içinde ağır ağır yükselen en çok 12 minik altın tane. Yerel uzaydadır: ışık döndükçe yeni tozları gösterir.
        private static ParticleSystem TozKur(Transform kok)
        {
            var go = new GameObject("AltinToz");
            go.transform.SetParent(kok, false);
            var ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule m = ps.main;
            m.loop = true;
            m.prewarm = true;
            m.maxParticles = 12;
            m.startLifetime = new ParticleSystem.MinMaxCurve(2.2f, 3.2f);
            m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.10f);
            m.startColor = new Color(1f, 0.80f, 0.38f);
            m.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.EmissionModule e = ps.emission;
            e.rateOverTime = 4.4f;

            ParticleSystem.ShapeModule s = ps.shape;
            s.shapeType = ParticleSystemShapeType.Circle;
            s.radius = 5.8f;
            s.radiusThickness = 0.75f;
            s.arc = 54f;
            // Daire XY düzlemindedir: önce yayı ileri eksene ortala, sonra zemine yatır.
            s.rotation = new Vector3(90f, 0f, 63f);
            s.position = new Vector3(0f, 0.45f, 0f);

            ParticleSystem.VelocityOverLifetimeModule v = ps.velocityOverLifetime;
            v.enabled = true;
            v.space = ParticleSystemSimulationSpace.Local;
            v.x = new ParticleSystem.MinMaxCurve(-0.10f, 0.10f);
            v.y = new ParticleSystem.MinMaxCurve(0.08f, 0.32f);
            v.z = new ParticleSystem.MinMaxCurve(-0.10f, 0.10f);

            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[]
            {
                new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.25f), new GradientAlphaKey(0.55f, 0.5f), new GradientAlphaKey(1f, 0.72f), new GradientAlphaKey(0f, 1f)
            });
            ParticleSystem.ColorOverLifetimeModule c = ps.colorOverLifetime;
            c.enabled = true;
            c.color = g;

            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Mat + "Savas06/MatSavas06_Polen.mat");
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
            return ps;
        }

        // ---- Skil butonu ----

        public static SkilButonu SkilButonuKur()
        {
            Dictionary<string, Sprite> s = SpriteUret();
            Transform hud = GameObject.Find("SavasCanvas").transform.Find("SafeArea/HudKatman");
            Transform eski = hud.Find("SkilButonu");
            if (eski != null) Object.DestroyImmediate(eski.gameObject);

            // Dokunma alanı görselden geniştir; başparmak kenara kaysa da basar.
            RectTransform kok = V3.Kutu("SkilButonu", hud);
            kok.anchorMin = kok.anchorMax = new Vector2(1f, 0f);
            kok.pivot = new Vector2(0.5f, 0.5f);
            kok.anchoredPosition = new Vector2(-154f, 262f);
            kok.sizeDelta = new Vector2(248f, 248f);
            var alan = kok.gameObject.AddComponent<Image>();
            alan.color = Color.clear;
            alan.raycastTarget = true;

            RectTransform govde = V3.Kutu("Govde", kok);
            govde.anchorMin = govde.anchorMax = govde.pivot = new Vector2(0.5f, 0.5f);
            govde.anchoredPosition = Vector2.zero;
            govde.sizeDelta = new Vector2(212f, 212f);

            Kat("Zemin", govde, s["SkilButonZemin"], Color.white, 212f);
            // Sınıf rengi yalnız cam diskin içindeki bu hafif ışıkta görünür; çemberin dışına taşmaz.
            Image parilti = Kat("Parilti", govde, s["SkilParilti"], new Color(1f, 0.72f, 0.18f, 0.2f), 184f);
            // Şeffaf ikon maskesiz, cam diskin içine sığar. Dosya yoksa çizgi fener kalır.
            Image ikon = Kat("Ikon", govde, s["SkilFener"], new Color32(0xFF, 0xE2, 0x9A, 0xFF), 154f);
            ikon.preserveAspect = true;
            Image karartma = Kat("Karartma", govde, s["SkilDaire"], new Color(0.01f, 0.05f, 0.08f, 0.58f), 188f);
            Dolgu(karartma, false);
            Image halka = Kat("Halka", govde, s["SkilButonHalka"], Color.white, 212f);
            Dolgu(halka, true);

            var yazi = new GameObject("Sayac", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
            yazi.transform.SetParent(govde, false);
            V3.Doldur(yazi.rectTransform);
            yazi.font = V3.EkKalin;
            yazi.fontSize = 78f;
            yazi.alignment = TextAlignmentOptions.Center;
            yazi.color = V3.Krem;
            yazi.raycastTarget = false;
            yazi.text = "9";
            yazi.enabled = false;

            var b = kok.gameObject.AddComponent<SkilButonu>();
            var so = new SerializedObject(b);
            so.FindProperty("govde").objectReferenceValue = govde;
            so.FindProperty("ikon").objectReferenceValue = ikon;
            so.FindProperty("karartma").objectReferenceValue = karartma;
            so.FindProperty("halka").objectReferenceValue = halka;
            so.FindProperty("parilti").objectReferenceValue = parilti;
            so.FindProperty("sayac").objectReferenceValue = yazi;
            SerializedProperty dizi = so.FindProperty("ikonlar");
            dizi.arraySize = Skiller.Tumu.Length;
            for (int i = 0; i < Skiller.Tumu.Length; i++)
            {
                SkilTuru tur = Skiller.Tumu[i].Tur;
                SerializedProperty d = dizi.GetArrayElementAtIndex(i);
                d.FindPropertyRelative("tur").enumValueIndex = (int)tur;
                d.FindPropertyRelative("ikon").objectReferenceValue = Savas06SinifKurucu.SkilIkonu(tur);
                d.FindPropertyRelative("renk").colorValue = Savas06SinifKurucu.SkilRengi(tur);
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return b;
        }

        private static Image Kat(string ad, Transform ebeveyn, Sprite sprite, Color renk, float boy)
        {
            var img = new GameObject(ad, typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(ebeveyn, false);
            img.sprite = sprite;
            img.color = renk;
            img.raycastTarget = false;
            img.rectTransform.sizeDelta = new Vector2(boy, boy);
            return img;
        }

        // Karartma saat yönünde açılır, halka saat yönünde dolar: ikisi aynı kenarda buluşur.
        private static void Dolgu(Image img, bool saatYonu)
        {
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Radial360;
            img.fillOrigin = (int)Image.Origin360.Top;
            img.fillClockwise = saatYonu;
            img.fillAmount = saatYonu ? 1f : 0f;
        }

        private static Dictionary<string, Sprite> SpriteUret()
        {
            var s = new Dictionary<string, Sprite>();
            V3.Kaydet(s, "SkilZemin", V3.Ciz(256, 256, Zemin), Vector4.zero);
            V3.Kaydet(s, "SkilDaire", V3.Ciz(256, 256, p => V3.Katman(Color.clear, Color.white, V3.Daire(p, 128f, 128f, 126f))), Vector4.zero);
            V3.Kaydet(s, "SkilButonZemin", V3.Ciz(256, 256, ButonZemini), Vector4.zero);
            V3.Kaydet(s, "SkilButonHalka", V3.Ciz(256, 256, p => V3.Katman(Color.clear, PirincMetal(p), Mathf.Abs(V3.Daire(p, 128f, 128f, HalkaYaricap)) - HalkaYari)), Vector4.zero);
            V3.Kaydet(s, "SkilParilti", V3.Ciz(256, 256, p =>
            {
                float u = Mathf.Clamp01(1f - Vector2.Distance(p, new Vector2(128f, 128f)) / 127f);
                return new Color(1f, 1f, 1f, u * u * (3f - 2f * u));
            }), Vector4.zero);
            V3.Kaydet(s, "SkilFener", V3.Ciz(256, 256, FenerIkonu), Vector4.zero);
            return s;
        }

        private const float HalkaYaricap = 119f, HalkaYari = 3.6f;

        // Savaş butonunun yatağı: gece camı disk ve sönük pirinç çember. Bekleme bitince üstündeki parlak çember tamamlanır.
        private static Color ButonZemini(Vector2 p)
        {
            Color cam = Color.Lerp(new Color32(0x06, 0x1C, 0x29, 0xEC), new Color32(0x12, 0x42, 0x55, 0xEC), Mathf.Clamp01((p.y - 40f) / 200f));
            Color c = V3.Katman(Color.clear, new Color(0.01f, 0.05f, 0.08f, 0.70f), V3.Daire(p, 128f, 128f, 126f));
            c = V3.Katman(c, cam, V3.Daire(p, 128f, 128f, 114f));
            return V3.Katman(c, new Color32(0x4E, 0x40, 0x28, 0xFF), Mathf.Abs(V3.Daire(p, 128f, 128f, HalkaYaricap)) - HalkaYari + 0.8f);
        }

        // Fırçalanmış pirinç: sol üstte açık altın, sağ altta küçük ikinci parıltı, arada koyu bronz.
        private static Color PirincMetal(Vector2 p)
        {
            Vector2 d = (p - new Vector2(128f, 128f)).normalized;
            float g = Vector2.Dot(d, new Vector2(-0.6f, 0.8f));
            float isik = Mathf.Pow(Mathf.Clamp01(g * 0.5f + 0.5f), 2.2f) + 0.45f * Mathf.Pow(Mathf.Clamp01(-g), 6f);
            return Color.Lerp(new Color32(0xA0, 0x74, 0x36, 0xFF), new Color32(0xFF, 0xE0, 0x9C, 0xFF), Mathf.Clamp01(isik));
        }

        // Gece camı diski: üstten hafif ışık, pirinç yatak. Atölye ve profil rozetleri bunu kullanır.
        private static Color Zemin(Vector2 p)
        {
            Color cam = Color.Lerp(new Color32(0x06, 0x1C, 0x29, 0xEC), new Color32(0x12, 0x42, 0x55, 0xEC), Mathf.Clamp01((p.y - 40f) / 200f));
            Color c = V3.Katman(Color.clear, new Color(0.01f, 0.05f, 0.08f, 0.85f), V3.Daire(p, 128f, 128f, 126f));
            c = V3.Katman(c, cam, V3.Daire(p, 128f, 128f, 104f));
            return V3.Katman(c, new Color32(0x5A, 0x4A, 0x2C, 0xFF), Mathf.Abs(V3.Daire(p, 128f, 128f, 114f)) - 6.5f);
        }

        // El feneri: eksen sağ üste bakar, önünde üç ışık çizgisi.
        private static Color FenerIkonu(Vector2 p)
        {
            Vector2 q = p - new Vector2(116f, 116f);
            const float k = 0.70710678f;
            q = new Vector2((q.x + q.y) * k, (q.y - q.x) * k);
            float d = V3.Kutucuk(q, new Vector2(-48f, 0f), new Vector2(46f, 17f), 9f);
            d = Mathf.Min(d, V3.Kutucuk(q, new Vector2(12f, 0f), new Vector2(17f, 27f), 8f));
            d = Mathf.Min(d, V3.Kutucuk(q, new Vector2(38f, 0f), new Vector2(6f, 34f), 5f));
            d = Mathf.Max(d, -V3.Kutucuk(q, new Vector2(-40f, 0f), new Vector2(15f, 5.5f), 5f));
            d = Mathf.Max(d, 2.2f - Mathf.Abs(q.x - 29.5f) > 0f && Mathf.Abs(q.y) < 40f ? 1f : -999f);
            d = Mathf.Min(d, V3.Cizgi(q, new Vector2(62f, 0f), new Vector2(98f, 0f), 6f));
            d = Mathf.Min(d, V3.Cizgi(q, new Vector2(58f, 26f), new Vector2(86f, 50f), 6f));
            d = Mathf.Min(d, V3.Cizgi(q, new Vector2(58f, -26f), new Vector2(86f, -50f), 6f));
            return V3.Katman(Color.clear, Color.white, d);
        }
    }
}

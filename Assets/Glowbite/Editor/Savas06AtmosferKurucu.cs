using System.Collections.Generic;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Glowbite.Editor
{
    /// <summary>
    /// Masalsı gece atmosferi: jeneratör çevresinde birkaç altın toz, sıcak-soğuk ışık karşıtlığı ve nane XP ışıltısı.
    /// Yağmur yoktur. Fener konisinde 12 (menü 19), jeneratörde 6 altın toz, bütün ekranda en çok 24 soluk spor süzülür.
    /// Bloom clamp 2 kalır (DECISIONS 2); parlaklık renk ve ışık havuzundan gelir.
    /// </summary>
    public static class Savas06AtmosferKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string SavasMat = "Assets/Glowbite/Materials/Savas06/";
        private const string KokAd = "Katman_Atmosfer";

        public const float FenerSiddet = 3.6f;
        public const float JeneratorSiddet = 7.5f;
        public const float Kontrast = 10f;
        public const float Doygunluk = 13f;
        // Yalnız gerçek ışığı olmayan giriş fenerlerinin dibindeki küçük, soluk disk.
        public static readonly Color MerkezRenk = new Color(1f, 0.66f, 0.26f, 0.20f);
        // URP Unlit rengi sRGB'dir (HDR değil): yeşil biraz 1 üstünde, mavi altında kalmalı; yoksa nane camgöbeğine kayar.
        public static readonly Color XpRenk = new Color(0.42f, 1.2f, 0.8f, 1f);

        private const int PolenTavan = 6;

        [MenuItem("Glowbite/GorselV2/18 Atmosfer (Toz, Isik)")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var vfx = Object.FindAnyObjectByType<SavasVfxYoneticisi>(FindObjectsInactive.Include);
            if (sahne.path != SahneYolu || vfx == null) { Debug.LogError("ATMOSFER_HATA: CamSera_Savas açık değil"); return; }

            Renk("MatSavas06_ZeminIsikMerkez", MerkezRenk);
            Renk("MatSavas06_XpElmas", XpRenk);

            var so = new SerializedObject(vfx);
            so.FindProperty("xpIsiltiMat").objectReferenceValue = Disk("MatSavas06_XpIsilti", new Color(0.3f, 1f, 0.76f, 0.42f), 0f, 2990);
            so.FindProperty("xpIzMat").objectReferenceValue = IzMat("MatSavas06_XpIz", new Color(0.5f, 1.3f, 0.86f, 1f));
            so.ApplyModifiedPropertiesWithoutUndo();

            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                bool jenerator = l.name == "JeneratorIsik";
                if (l.type != LightType.Point || !jenerator && !l.name.StartsWith("LambaIsik_")) continue;
                l.intensity = jenerator ? JeneratorSiddet : FenerSiddet;
            }
            TozKur();

            var vol = Object.FindAnyObjectByType<Volume>();
            if (vol != null && vol.sharedProfile != null && vol.sharedProfile.TryGet(out ColorAdjustments ca))
            {
                ca.contrast.Override(Kontrast);
                ca.saturation.Override(Doygunluk);
                EditorUtility.SetDirty(ca);
                EditorUtility.SetDirty(vol.sharedProfile);
            }
            else Debug.LogError("ATMOSFER_HATA: ColorAdjustments yok");

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("ATMOSFER_KURULDU");
        }

        /// <summary>Atmosfer katmanını yeniden kurar: jeneratör tozu, ekranı dolaşan sporlar, lamba ve gölge nefesi.</summary>
        public static void TozKur()
        {
            GameObject eski = GameObject.Find(KokAd);
            if (eski != null) Object.DestroyImmediate(eski);
            GameObject isik = GameObject.Find("JeneratorIsik");
            if (isik == null) { Debug.LogError("ATMOSFER_HATA: JeneratorIsik yok"); return; }
            var kok = new GameObject(KokAd);
            Material mat = Disk("MatSavas06_Polen", new Color(1.7f, 1.7f, 1.7f, 0.95f), 0.02f, 3060);
            ParticleSystem toz = Polen(kok.transform, "Toz_Jenerator", isik.transform.position, mat);
            ParticleSystem spor = Spor(kok.transform, mat);
            var p = new SerializedObject(kok.AddComponent<AtmosferParcaciklari>());
            SerializedProperty dizi = p.FindProperty("polenler");
            dizi.arraySize = 2;
            dizi.GetArrayElementAtIndex(0).objectReferenceValue = toz;
            dizi.GetArrayElementAtIndex(1).objectReferenceValue = spor;
            p.ApplyModifiedPropertiesWithoutUndo();
            AkisKur(kok, spor);
        }

        private static void AkisKur(GameObject kok, ParticleSystem spor)
        {
            var lambalar = new List<Light>();
            Light ana = null;
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                if (l.name.StartsWith("LambaIsik_")) lambalar.Add(l);
                else if (l.name == "SeraAnaIsik") ana = l;
            }
            lambalar.Sort((a, b) => string.CompareOrdinal(a.name, b.name));
            if (ana == null || lambalar.Count == 0 || Camera.main == null) Debug.LogError("ATMOSFER_HATA: ana ışık, lamba veya kamera yok");

            var so = new SerializedObject(kok.AddComponent<AtmosferAkisi>());
            SerializedProperty d = so.FindProperty("lambalar");
            d.arraySize = lambalar.Count;
            for (int i = 0; i < lambalar.Count; i++) d.GetArrayElementAtIndex(i).objectReferenceValue = lambalar[i];
            so.FindProperty("anaIsik").objectReferenceValue = ana;
            so.FindProperty("sporlar").objectReferenceValue = spor;
            so.FindProperty("kamera").objectReferenceValue = Camera.main != null ? Camera.main.transform : null;
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        // Ekranın her yerinde ağır ağır yükselen soluk nane ve amber zerreler. XP kristalinden küçük, soluk ve ışıltısızdır.
        private static ParticleSystem Spor(Transform kok, Material mat)
        {
            ParticleSystem ps = Sistem(kok, "Sporlar", Vector3.up * AtmosferAkisi.SporOrtaYukseklik, mat, AtmosferAkisi.SporTavan, 8f, 11f);
            ParticleSystem.MainModule m = ps.main;
            m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.09f, 0.17f);
            m.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var renk = new Gradient { mode = GradientMode.Fixed };
            Color nane = new Color(0.56f, 0.86f, 0.74f), amber = new Color(1f, 0.74f, 0.40f);
            renk.SetKeys(new[] { new GradientColorKey(nane, 0.6f), new GradientColorKey(amber, 1f) },
                new[] { new GradientAlphaKey(0.62f, 0f), new GradientAlphaKey(0.62f, 1f) });
            m.startColor = new ParticleSystem.MinMaxGradient(renk) { mode = ParticleSystemGradientMode.RandomColor };

            ParticleSystem.ShapeModule s = ps.shape;
            s.shapeType = ParticleSystemShapeType.Box;
            s.scale = AtmosferAkisi.SporKutusu;

            ParticleSystem.VelocityOverLifetimeModule v = ps.velocityOverLifetime;
            v.enabled = true;
            v.space = ParticleSystemSimulationSpace.World;
            v.x = new ParticleSystem.MinMaxCurve(-0.05f, 0.22f);
            v.y = new ParticleSystem.MinMaxCurve(0.07f, 0.20f);
            v.z = new ParticleSystem.MinMaxCurve(-0.12f, 0.12f);

            ParticleSystem.NoiseModule n = ps.noise;
            n.enabled = true;
            n.quality = ParticleSystemNoiseQuality.Low;
            n.octaveCount = 1;
            n.strength = 0.18f;
            n.frequency = 0.22f;

            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[]
            {
                new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0.6f, 0.5f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f)
            });
            ParticleSystem.ColorOverLifetimeModule c = ps.colorOverLifetime;
            c.enabled = true;
            c.color = g;
            return ps;
        }

        // Işığın çevresinde ağır ağır yükselip savrulan altın tanecikler.
        private static ParticleSystem Polen(Transform kok, string ad, Vector3 isik, Material mat)
        {
            ParticleSystem ps = Sistem(kok, ad, new Vector3(isik.x, 1.1f, isik.z), mat, PolenTavan, 5f, 8f);
            ParticleSystem.MainModule m = ps.main;
            m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.11f);
            m.startColor = new Color(1f, 0.78f, 0.34f);

            ParticleSystem.ShapeModule s = ps.shape;
            s.shapeType = ParticleSystemShapeType.Box;
            s.scale = new Vector3(3.6f, 1.6f, 3.6f);

            ParticleSystem.VelocityOverLifetimeModule v = ps.velocityOverLifetime;
            v.enabled = true;
            v.space = ParticleSystemSimulationSpace.World;
            v.x = new ParticleSystem.MinMaxCurve(-0.16f, 0.16f);
            v.y = new ParticleSystem.MinMaxCurve(0.04f, 0.2f);
            v.z = new ParticleSystem.MinMaxCurve(-0.16f, 0.16f);

            ParticleSystem.NoiseModule n = ps.noise;
            n.enabled = true;
            n.quality = ParticleSystemNoiseQuality.Low;
            n.octaveCount = 1;
            n.strength = 0.22f;
            n.frequency = 0.35f;

            // Ateşböceği: belirir, iki kez kısılıp parlar, söner.
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[]
            {
                new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.18f), new GradientAlphaKey(0.35f, 0.38f),
                new GradientAlphaKey(1f, 0.56f), new GradientAlphaKey(0.4f, 0.74f), new GradientAlphaKey(0.9f, 0.86f), new GradientAlphaKey(0f, 1f)
            });
            ParticleSystem.ColorOverLifetimeModule c = ps.colorOverLifetime;
            c.enabled = true;
            c.color = g;
            return ps;
        }

        public static ParticleSystem Sistem(Transform kok, string ad, Vector3 yer, Material mat, int tavan, float omurAz, float omurCok)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(kok, false);
            go.transform.position = yer;
            var ps = go.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule m = ps.main;
            m.loop = true;
            m.prewarm = true;
            m.playOnAwake = true;
            m.maxParticles = tavan;
            m.startLifetime = new ParticleSystem.MinMaxCurve(omurAz, omurCok);
            m.simulationSpace = ParticleSystemSimulationSpace.World;
            m.cullingMode = ParticleSystemCullingMode.Automatic;
            ParticleSystem.EmissionModule e = ps.emission;
            e.rateOverTime = tavan / omurCok;
            var r = go.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
            return ps;
        }

        // ---- Materyal ----

        private static Material Al(string ad, string shader)
        {
            string yol = SavasMat + ad + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(Shader.Find(shader)); AssetDatabase.CreateAsset(m, yol); }
            EditorUtility.SetDirty(m);
            return m;
        }

        public static Material Disk(string ad, Color renk, float ic, int sira)
        {
            Material m = Al(ad, "Glowbite/SoftDisc");
            m.SetColor("_BaseColor", renk);
            m.SetFloat("_Inner", ic);
            m.SetFloat("_Outer", 0.5f);
            m.renderQueue = sira;
            return m;
        }

        private static Material IzMat(string ad, Color renk)
        {
            Material m = Al(ad, "Universal Render Pipeline/Particles/Unlit");
            m.SetColor("_BaseColor", renk);
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_Cull", 0f);
            m.SetOverrideTag("RenderType", "Transparent");
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.renderQueue = 3040;
            return m;
        }

        private static void Renk(string ad, Color renk)
        {
            var m = AssetDatabase.LoadAssetAtPath<Material>(SavasMat + ad + ".mat");
            if (m == null) { Debug.LogError("ATMOSFER_HATA: materyal yok " + ad); return; }
            m.SetColor("_BaseColor", renk);
            EditorUtility.SetDirty(m);
        }
    }
}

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
    /// Masalsı gece atmosferi: ince yağmur, fener poleni, sıcak-soğuk ışık karşıtlığı ve nane XP ışıltısı.
    /// Toplam parçacık tavanı 140'tır. Bloom clamp 2 kalır (DECISIONS 2); parlaklık renk ve ışık havuzundan gelir.
    /// </summary>
    public static class Savas06AtmosferKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string SavasMat = "Assets/Glowbite/Materials/Savas06/";
        private const string KokAd = "Katman_Atmosfer";

        public const float FenerSiddet = 2.9f;
        public const float JeneratorSiddet = 4.4f;
        public const float Kontrast = 10f;
        public const float Doygunluk = 13f;
        public static readonly Color HavuzRenk = new Color(1f, 0.5f, 0.1f, 0.34f);
        public static readonly Color MerkezRenk = new Color(1.15f, 0.64f, 0.18f, 0.42f);
        // URP Unlit rengi sRGB'dir (HDR değil): yeşil biraz 1 üstünde, mavi altında kalmalı; yoksa nane camgöbeğine kayar.
        public static readonly Color XpRenk = new Color(0.42f, 1.2f, 0.8f, 1f);

        private const int YagmurTavan = 70;
        private const int PolenTavan = 14;
        private const float YagmurYukseklik = 11f;

        [MenuItem("Glowbite/GorselV2/18 Atmosfer (Yagmur, Polen, Isik)")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var vfx = Object.FindAnyObjectByType<SavasVfxYoneticisi>(FindObjectsInactive.Include);
            var kamera = Object.FindAnyObjectByType<AksiyonKamerasi3D>(FindObjectsInactive.Include);
            if (sahne.path != SahneYolu || vfx == null || kamera == null) { Debug.LogError("ATMOSFER_HATA: CamSera_Savas açık değil"); return; }

            Material yagmurMat = Disk("MatSavas06_Yagmur", new Color(0.72f, 0.9f, 1f, 0.34f), 0f, 3050);
            Material polenMat = Disk("MatSavas06_Polen", new Color(1.7f, 1.7f, 1.7f, 0.95f), 0.02f, 3060);
            Renk("MatSavas06_ZeminIsikHavuzu", HavuzRenk);
            Renk("MatSavas06_ZeminIsikMerkez", MerkezRenk);
            Renk("MatSavas06_XpElmas", XpRenk);

            var so = new SerializedObject(vfx);
            so.FindProperty("xpIsiltiMat").objectReferenceValue = Disk("MatSavas06_XpIsilti", new Color(0.3f, 1f, 0.76f, 0.42f), 0f, 2990);
            so.FindProperty("xpIzMat").objectReferenceValue = IzMat("MatSavas06_XpIz", new Color(0.5f, 1.3f, 0.86f, 1f));
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject eski = GameObject.Find(KokAd);
            if (eski != null) Object.DestroyImmediate(eski);
            var kok = new GameObject(KokAd);
            ParticleSystem yagmur = Yagmur(kok.transform, yagmurMat);

            var polenler = new List<ParticleSystem>();
            foreach (Light l in Object.FindObjectsByType<Light>(FindObjectsInactive.Include))
            {
                bool jenerator = l.name == "JeneratorIsik";
                if (l.type != LightType.Point || !jenerator && !l.name.StartsWith("LambaIsik_")) continue;
                l.intensity = jenerator ? JeneratorSiddet : FenerSiddet;
                if (jenerator)
                {
                    Havuz(kok.transform, "Havuz_Jenerator", l.transform.position, 0.016f, 8.4f, "MatSavas06_ZeminIsikHavuzu");
                    Havuz(kok.transform, "Merkez_Jenerator", l.transform.position, 0.019f, 4f, "MatSavas06_ZeminIsikMerkez");
                }
                polenler.Add(Polen(kok.transform, "Polen_" + l.name, l.transform.position, polenMat));
            }

            var p = new SerializedObject(kok.AddComponent<AtmosferParcaciklari>());
            p.FindProperty("kamera").objectReferenceValue = kamera.transform;
            p.FindProperty("yagmur").objectReferenceValue = yagmur;
            SerializedProperty dizi = p.FindProperty("polenler");
            dizi.arraySize = polenler.Count;
            for (int i = 0; i < polenler.Count; i++) dizi.GetArrayElementAtIndex(i).objectReferenceValue = polenler[i];
            p.ApplyModifiedPropertiesWithoutUndo();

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
            Debug.Log("ATMOSFER_KURULDU polen=" + polenler.Count);
        }

        // Yalnız görünen zemini örter; damla yere değdiği anda ömrü biter.
        private static ParticleSystem Yagmur(Transform kok, Material mat)
        {
            const float hiz = 19f;
            ParticleSystem ps = Sistem(kok, "Yagmur", new Vector3(0f, YagmurYukseklik, 0f), mat, YagmurTavan, YagmurYukseklik / hiz, YagmurYukseklik / hiz);
            ParticleSystem.MainModule m = ps.main;
            m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.035f, 0.055f);
            m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 1f, 1f, 0.55f), Color.white);

            ParticleSystem.ShapeModule s = ps.shape;
            s.shapeType = ParticleSystemShapeType.Box;
            s.scale = new Vector3(17f, 0.1f, 34f);

            ParticleSystem.VelocityOverLifetimeModule v = ps.velocityOverLifetime;
            v.enabled = true;
            v.space = ParticleSystemSimulationSpace.World;
            v.x = new ParticleSystem.MinMaxCurve(-1.6f);
            v.y = new ParticleSystem.MinMaxCurve(-hiz);
            v.z = new ParticleSystem.MinMaxCurve(0.6f);

            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Stretch;
            r.lengthScale = 1f;
            r.velocityScale = 0.05f;
            return ps;
        }

        // Fener çevresinde ağır ağır yükselip savrulan altın ve nane tanecikleri.
        private static ParticleSystem Polen(Transform kok, string ad, Vector3 isik, Material mat)
        {
            ParticleSystem ps = Sistem(kok, ad, new Vector3(isik.x, 1.1f, isik.z), mat, PolenTavan, 5f, 8f);
            ParticleSystem.MainModule m = ps.main;
            m.startSpeed = 0f;
            m.startSize = new ParticleSystem.MinMaxCurve(0.09f, 0.19f);
            m.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.74f, 0.28f), new Color(0.48f, 1f, 0.76f)) { mode = ParticleSystemGradientMode.TwoColors };

            ParticleSystem.ShapeModule s = ps.shape;
            s.shapeType = ParticleSystemShapeType.Box;
            s.scale = new Vector3(6.4f, 1.8f, 6.4f);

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

        private static ParticleSystem Sistem(Transform kok, string ad, Vector3 yer, Material mat, int tavan, float omurAz, float omurCok)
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

        private static void Havuz(Transform kok, string ad, Vector3 isik, float yukseklik, float boyut, string mat)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.name = ad;
            q.transform.SetParent(kok, false);
            q.transform.SetPositionAndRotation(new Vector3(isik.x, yukseklik, isik.z), Quaternion.Euler(90f, 0f, 0f));
            q.transform.localScale = new Vector3(boyut, boyut, 1f);
            var r = q.GetComponent<MeshRenderer>();
            r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(SavasMat + mat + ".mat");
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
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

        private static Material Disk(string ad, Color renk, float ic, int sira)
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

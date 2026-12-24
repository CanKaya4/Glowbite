using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace Glowbite.Editor
{
    /// <summary>
    /// Paket efektlerini tek atımlık, URP uyumlu prefab varyantına çevirir; savaş seslerini ve kart ikonlarını bağlar.
    /// Paket dosyalarına dokunmaz: varyant ve materyal kopyaları Glowbite altındadır.
    /// </summary>
    public static class Savas06VfxKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string Prefab = "Assets/Glowbite/Prefabs3D/Vfx/";
        private const string Mat = "Assets/Glowbite/Materials/Vfx/";
        private const string Slash = "Assets/Free Slash VFX/Prefabs/Slash VFX.prefab";
        private const string Hit = "Assets/Travis Game Assets/Hit Impact Effects/Prefabs/Hits/";
        private const string Quick = "Assets/GabrielAguiarProductions/FreeQuickEffectsVol1/Prefabs/";
        private const string Zap = "Assets/Vefects/Zap VFX URP/VFX/Zap/Particles/";
        // Uyarı çizgileri 0 ve üstündedir: efekt hiçbir zaman tehlike işaretinin üstüne çizilmez.
        private const int Sira = -1;

        private static readonly Color Nane = new Color32(0x67, 0xE5, 0xC8, 0xFF);

        [MenuItem("Glowbite/GorselV2/16 Savas Efektleri, Sesler ve Yol Ikonlari")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            if (sahne.path != SahneYolu)
            {
                if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                sahne = EditorSceneManager.OpenScene(SahneYolu);
            }
            var vfx = Object.FindAnyObjectByType<SavasVfxYoneticisi>(FindObjectsInactive.Include);
            var ses = Object.FindAnyObjectByType<SeraSesKontrolcu>(FindObjectsInactive.Include);
            var kart = Object.FindAnyObjectByType<KartSecimGorunumu>(FindObjectsInactive.Include);
            if (vfx == null || ses == null || kart == null) { Debug.LogError("VFX_HATA: sahnede vfx/ses/kart yok"); return; }
            Directory.CreateDirectory(Prefab);
            Directory.CreateDirectory(Mat);
            AssetDatabase.Refresh();

            var so = new SerializedObject(vfx);
            Bagla(so, "savurmaFx", Uret("Vfx_Savurma", Slash, SavurmaAyarla));
            VurusEfektleri(so);
            Bagla(so, "namluFx", Uret("Vfx_Namlu", Quick + "vfx_MuzzleFlash_01.prefab", g => TekAtim(g, 0.3f)));
            Bagla(so, "kalkanFx", Uret("Vfx_Kalkan", Quick + "vfx_Shield_01.prefab", KalkanAyarla));
            AlanEfektleri(so);
            Bagla(so, "kivilcimBakirFx", Uret("Vfx_KivilcimBakir", Zap + "VFX_Zap_03_Yellow.prefab", ZapAyarla));
            Bagla(so, "kivilcimBuzFx", Uret("Vfx_KivilcimBuz", Zap + "VFX_Zap_02_Blue.prefab", ZapAyarla));
            SinifEfektleri(so);
            so.ApplyModifiedPropertiesWithoutUndo();

            Savas06SesKurucu.Bagla(new SerializedObject(ses));
            IkonBagla(new SerializedObject(kart));

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("VFX_BAGLANDI");
        }

        /// <summary>İsabet ve ölüm: kısa, küçük ve keskin. Paketin pus, duman ve uzun süren parlama katmanları yerde leke bıraktığı için yoktur.</summary>
        public static void VurusEfektleri(SerializedObject so)
        {
            Bagla(so, "isabetFx", Uret("Vfx_Isabet", Hit + "Hit_02.prefab", g => { Sil(g, "Haze Flash", "Particles"); Olcekle(g, 1.7f); Boya(g, new Color(1f, 0.93f, 0.72f, 1f)); }));
            Bagla(so, "agirIsabetFx", Uret("Vfx_AgirIsabet", Hit + "Hit_01.prefab", g => { Sil(g, "Smoke", "Smoke Flash"); Olcekle(g, 2.2f); }));
            Bagla(so, "olumFx", Uret("Vfx_Olum", Quick + "vfx_Impact_01.prefab", g => { Sil(g, "Darkback", "BrightHold"); TekAtim(g, 0.5f); Olcekle(g, 0.6f); }));
        }

        /// <summary>Tohum Asası ve Işık Kapanı'nın yeşil arkı; diğer sınıflar mevcut efektleri kullanır.</summary>
        public static void SinifEfektleri(SerializedObject so) =>
            Bagla(so, "kivilcimYesilFx", Uret("Vfx_KivilcimYesil", Zap + "VFX_Zap_04_Green.prefab", ZapAyarla));

        /// <summary>Alan etkileri: paket patlamasının sivri yıldızı yerine yere yatık yumuşak halka ve kısa kıvılcım.</summary>
        public static void AlanEfektleri(SerializedObject so)
        {
            Directory.CreateDirectory(Mat);
            Bagla(so, "patlamaFx", SokUret("Vfx_Patlama", new Color(1f, 0.46f, 0.20f), 26));
            Bagla(so, "sokFx", SokUret("Vfx_SokDalgasi", new Color(1f, 0.62f, 0.26f), 20));
        }

        // Halkanın parlak çizgisi yarıçapın bu oranındadır; dışında yumuşakça söner.
        private const float HalkaTepe = 0.86f;

        private static GameObject SokUret(string ad, Color halka, int kivilcim)
        {
            // Eski prefab dosyasının üstüne yazılır: kimliği (GUID) ve sahne bağı korunur.
            var g = new GameObject(ad);
            try
            {
                Material halkaMat = Toplamali("Vfx_SokHalkasi", u =>
                {
                    float d = u - HalkaTepe;
                    float s = d < 0f ? 0.20f : 0.055f;
                    return Mathf.Exp(-d * d / (2f * s * s)) * Mathf.Clamp01((1f - u) * 14f);
                });
                Material noktaMat = Toplamali("Vfx_YumusakNokta", u => (1f - u) * (1f - u));

                ParticleSystem h = Atim(g, halkaMat, 1, 0.46f);
                ParticleSystem.MainModule m = h.main;
                m.startSize = 2f / HalkaTepe;
                m.startColor = halka;
                ParticleSystem.ShapeModule sekil = h.shape;
                sekil.enabled = false;
                ParticleSystem.SizeOverLifetimeModule boy = h.sizeOverLifetime;
                boy.enabled = true;
                boy.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.10f, 0f, 3.2f), new Keyframe(0.7f, 1f, 0.25f, 0f), new Keyframe(1f, 1f)));
                h.GetComponent<ParticleSystemRenderer>().renderMode = ParticleSystemRenderMode.HorizontalBillboard;

                var alt = new GameObject("Kivilcim");
                alt.transform.SetParent(g.transform, false);
                alt.transform.localRotation = Quaternion.Euler(-90f, 0f, 0f);
                ParticleSystem k = Atim(alt, noktaMat, kivilcim, 0.5f);
                m = k.main;
                m.startLifetime = new ParticleSystem.MinMaxCurve(0.24f, 0.5f);
                m.startSpeed = new ParticleSystem.MinMaxCurve(0.7f, 1.7f);
                m.startSize = new ParticleSystem.MinMaxCurve(0.032f, 0.065f);
                m.startColor = new ParticleSystem.MinMaxGradient(new Color(0.72f, 0.38f, 0.16f), new Color(1f, 0.74f, 0.34f));
                m.gravityModifier = 0.6f;
                sekil = k.shape;
                sekil.enabled = true;
                sekil.shapeType = ParticleSystemShapeType.Cone;
                sekil.angle = 62f;
                sekil.radius = 0.22f;
                var r = k.GetComponent<ParticleSystemRenderer>();
                r.renderMode = ParticleSystemRenderMode.Stretch;
                r.lengthScale = 2.2f;
                r.velocityScale = 0.03f;
                return PrefabUtility.SaveAsPrefabAsset(g, Prefab + ad + ".prefab");
            }
            finally { Object.DestroyImmediate(g); }
        }

        private static ParticleSystem Atim(GameObject g, Material mat, int adet, float omur)
        {
            var ps = g.AddComponent<ParticleSystem>();
            ParticleSystem.MainModule m = ps.main;
            m.duration = 0.6f;
            m.loop = false;
            m.playOnAwake = false;
            m.startSpeed = 0f;
            m.startLifetime = omur;
            m.maxParticles = 32;
            m.scalingMode = ParticleSystemScalingMode.Hierarchy;
            ParticleSystem.EmissionModule e = ps.emission;
            e.rateOverTime = 0f;
            e.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)adet) });
            var solma = new Gradient();
            solma.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0.9f, 0f), new GradientAlphaKey(0.65f, 0.45f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule renk = ps.colorOverLifetime;
            renk.enabled = true;
            renk.color = solma;
            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = mat;
            r.sortingOrder = Sira;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return ps;
        }

        // Yumuşak toplamalı materyal; doku merkezden uzaklığa göre (0-1) kodla çizilir.
        private static Material Toplamali(string ad, Func<float, float> profil)
        {
            const int N = 256;
            var t = new Texture2D(N, N, TextureFormat.RGBA32, false);
            var px = new Color[N * N];
            for (int i = 0; i < px.Length; i++)
            {
                float x = (i % N + 0.5f) / N * 2f - 1f, y = (i / N + 0.5f) / N * 2f - 1f;
                px[i] = new Color(1f, 1f, 1f, Mathf.Clamp01(profil(Mathf.Min(1f, Mathf.Sqrt(x * x + y * y)))));
            }
            t.SetPixels(px);
            string yol = Mat + "T_" + ad + ".png";
            File.WriteAllBytes(yol, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(yol);
            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            ti.alphaIsTransparency = true;
            ti.wrapMode = TextureWrapMode.Clamp;
            ti.SaveAndReimport();

            var k = AssetDatabase.LoadAssetAtPath<Material>(Mat + ad + ".mat");
            if (k == null) { k = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); AssetDatabase.CreateAsset(k, Mat + ad + ".mat"); }
            k.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(yol));
            k.SetColor("_BaseColor", Color.white);
            k.SetFloat("_Surface", 1f);
            k.SetFloat("_Blend", 2f);
            k.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            k.SetFloat("_DstBlend", (float)BlendMode.One);
            k.SetFloat("_SrcBlendAlpha", (float)BlendMode.Zero);
            k.SetFloat("_DstBlendAlpha", (float)BlendMode.One);
            k.SetFloat("_ZWrite", 0f);
            k.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            k.SetOverrideTag("RenderType", "Transparent");
            k.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(k);
            return k;
        }

        // ---- Prefab ----

        private static GameObject Uret(string ad, string kaynak, Action<GameObject> ayar)
        {
            var paket = AssetDatabase.LoadAssetAtPath<GameObject>(kaynak);
            if (paket == null) { Debug.LogWarning("VFX paketi yok, eski efekt kalir: " + kaynak); return null; }
            var g = (GameObject)PrefabUtility.InstantiatePrefab(paket);
            try
            {
                g.name = ad;
                g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                g.transform.localScale = Vector3.one;
                foreach (Light l in g.GetComponentsInChildren<Light>(true)) Object.DestroyImmediate(l.gameObject);
                // Kapalı alt nesneler ve paketin kendi ömür/sarsıntı betikleri havuzla çakışır.
                foreach (Transform t in g.GetComponentsInChildren<Transform>(true).Where(t => t != g.transform && !t.gameObject.activeSelf).ToArray())
                    if (t != null) Object.DestroyImmediate(t.gameObject);
                foreach (MonoBehaviour b in g.GetComponentsInChildren<MonoBehaviour>(true)) if (b != null) Object.DestroyImmediate(b);
                foreach (Animator a in g.GetComponentsInChildren<Animator>(true)) Object.DestroyImmediate(a);

                ayar(g);

                foreach (ParticleSystem ps in g.GetComponentsInChildren<ParticleSystem>(true))
                {
                    ParticleSystem.MainModule m = ps.main;
                    m.loop = false;
                    m.playOnAwake = false;
                    m.scalingMode = ParticleSystemScalingMode.Hierarchy;
                    m.stopAction = ParticleSystemStopAction.None;
                }
                foreach (ParticleSystemRenderer r in g.GetComponentsInChildren<ParticleSystemRenderer>(true))
                {
                    r.sortingOrder = Sira;
                    r.shadowCastingMode = ShadowCastingMode.Off;
                    r.receiveShadows = false;
                    r.sharedMaterials = r.sharedMaterials.Select(UrpMateryal).ToArray();
                }
                return PrefabUtility.SaveAsPrefabAsset(g, Prefab + ad + ".prefab");
            }
            finally { Object.DestroyImmediate(g); }
        }

        /// <summary>URP geçişi olmayan materyali Particles/Unlit kopyasına çevirir; uyumlu olana dokunmaz.</summary>
        private static Material UrpMateryal(Material m)
        {
            if (m == null || UrpUyumlu(m.shader)) return m;
            string yol = Mat + m.name + "_URP.mat";
            var k = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (k == null)
            {
                k = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                AssetDatabase.CreateAsset(k, yol);
            }
            if (m.HasProperty("_MainTex")) k.SetTexture("_BaseMap", m.GetTexture("_MainTex"));
            k.SetColor("_BaseColor", m.HasProperty("_TintColor") ? m.GetColor("_TintColor") : m.HasProperty("_Color") ? m.GetColor("_Color") : Color.white);
            k.SetFloat("_Surface", 1f);
            k.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            k.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            k.SetFloat("_ZWrite", 0f);
            k.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            k.SetOverrideTag("RenderType", "Transparent");
            k.renderQueue = (int)RenderQueue.Transparent;
            EditorUtility.SetDirty(k);
            return k;
        }

        public static bool UrpUyumlu(Shader s)
        {
            if (s == null || !s.isSupported || ShaderUtil.ShaderHasError(s)) return false;
            var rp = new ShaderTagId("RenderPipeline");
            var mod = new ShaderTagId("LightMode");
            for (int i = 0; i < s.subshaderCount; i++)
            {
                if (s.FindSubshaderTagValue(i, rp).name == "UniversalPipeline") return true;
                for (int p = 0; p < s.GetPassCountInSubshader(i); p++)
                    if (s.FindPassTagValue(i, p, mod).name.StartsWith("Universal", StringComparison.Ordinal)) return true;
            }
            return false;
        }

        private static Material Kopya(Material m, string ad, Action<Material> ayar)
        {
            string yol = Mat + ad + ".mat";
            var k = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (k == null) { k = new Material(m); AssetDatabase.CreateAsset(k, yol); }
            else { k.shader = m.shader; k.CopyPropertiesFromMaterial(m); }
            ayar(k);
            EditorUtility.SetDirty(k);
            return k;
        }

        private static void Sil(GameObject g, params string[] adlar)
        {
            foreach (Transform t in g.GetComponentsInChildren<Transform>(true).Where(t => t != g.transform && adlar.Contains(t.name)).ToArray())
                if (t != null) Object.DestroyImmediate(t.gameObject);
        }

        // Unity'nin "...Multiplier" alanları iki sabitli eğride yalnız üst değeri çarpar; burada iki uç da çarpılır.
        private static ParticleSystem.MinMaxCurve Carp(ParticleSystem.MinMaxCurve c, float kat)
        {
            switch (c.mode)
            {
                case ParticleSystemCurveMode.Constant: c.constant *= kat; break;
                case ParticleSystemCurveMode.TwoConstants: c.constantMin *= kat; c.constantMax *= kat; break;
                default: c.curveMultiplier *= kat; break;
            }
            return c;
        }

        private static void BoyCarp(ParticleSystem.MainModule m, float kat)
        {
            if (!m.startSize3D) { m.startSize = Carp(m.startSize, kat); return; }
            m.startSizeX = Carp(m.startSizeX, kat);
            m.startSizeY = Carp(m.startSizeY, kat);
            m.startSizeZ = Carp(m.startSizeZ, kat);
        }

        private static void Olcekle(GameObject g, float kat)
        {
            foreach (ParticleSystem ps in g.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule m = ps.main;
                BoyCarp(m, kat);
                m.startSpeed = Carp(m.startSpeed, Mathf.Sqrt(kat));
            }
        }

        // Döngülü efektin ilk anı: yayım ve ömür kısalır.
        private static void TekAtim(GameObject g, float enUzunOmur)
        {
            foreach (ParticleSystem ps in g.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule m = ps.main;
                if (m.startLifetime.constantMax > enUzunOmur) m.startLifetime = Carp(m.startLifetime, enUzunOmur / m.startLifetime.constantMax);
            }
        }

        private static void Boya(GameObject g, Color renk)
        {
            foreach (ParticleSystem ps in g.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule m = ps.main;
                m.startColor = renk;
            }
        }

        private static void SavurmaAyarla(GameObject g)
        {
            foreach (Transform t in g.transform.Cast<Transform>().ToArray()) Object.DestroyImmediate(t.gameObject);
            var ps = g.GetComponent<ParticleSystem>();
            ParticleSystem.MainModule m = ps.main;
            // Mesh oyunda yarıçapı 1 olan yatay dilimle değişir: boy ve dönüş sabit kalmalı.
            m.startSize3D = false;
            m.startSize = 1f;
            m.startRotation3D = false;
            m.startRotation = 0f;
            m.startSpeed = 0f;
            m.startLifetime = 0.34f;
            m.startColor = Color.white;
            m.simulationSpace = ParticleSystemSimulationSpace.Local;
            ParticleSystem.ShapeModule s = ps.shape;
            s.enabled = false;
            var r = g.GetComponent<ParticleSystemRenderer>();
            r.sharedMaterial = Kopya(r.sharedMaterial, "Vfx_Savurma", k => k.SetColor("_Color", new Color(1.9f, 1.9f, 1.9f, 1f)));
        }

        private static void KalkanAyarla(GameObject g)
        {
            Sil(g, "BlackBack");
            var solma = new Gradient();
            solma.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0.8f, 0.45f), new GradientAlphaKey(0f, 1f) });
            foreach (ParticleSystem ps in g.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule m = ps.main;
                m.startSize = ps.transform == g.transform ? 2.3f : 2.5f;
                m.startLifetime = 0.5f;
                ParticleSystem.EmissionModule e = ps.emission;
                e.rateOverTime = 0f;
                e.SetBursts(new[] { new ParticleSystem.Burst(0f, 2) });
                ParticleSystem.ColorOverLifetimeModule renk = ps.colorOverLifetime;
                renk.enabled = true;
                renk.color = solma;
                Color c = Nane * 0.55f; c.a = 0.55f;
                m.startColor = c;
            }
        }

        private static void ZapAyarla(GameObject g)
        {
            Sil(g, "Scorch", "Zap BG", "Light Spawn", "Zap Add Floor");
            Olcekle(g, 0.8f);
            foreach (ParticleSystemRenderer r in g.GetComponentsInChildren<ParticleSystemRenderer>(true))
            {
                if (r.renderMode != ParticleSystemRenderMode.Stretch) continue;
                // Paketteki yıldırım gökten iner (7 birim); burada yerden sıçrayan kısa ark gerekir.
                ParticleSystem.MainModule m = r.GetComponent<ParticleSystem>().main;
                if (m.startSize3D) m.startSizeY = Carp(m.startSizeY, 0.25f);
                r.lengthScale *= 0.25f;
            }
        }

        private static void Bagla(SerializedObject so, string alan, Object deger) => so.FindProperty(alan).objectReferenceValue = deger;

        // ---- Kart ikonları ----

        // İkon kendi şeffaf biçimiyle, gece camı rozetin (skil butonuyla aynı disk) ortasında durur.
        private static void RozetKur(SerializedObject so)
        {
            Sprite rozet = Savas06SinifKurucu.Rozet();
            SerializedProperty kartlar = so.FindProperty("kartlar");
            for (int i = 0; i < kartlar.arraySize; i++)
            {
                SerializedProperty k = kartlar.GetArrayElementAtIndex(i);
                var kutu = (Image)k.FindPropertyRelative("ikonKutusu").objectReferenceValue;
                var ikon = (Image)k.FindPropertyRelative("ikon").objectReferenceValue;
                kutu.sprite = rozet;
                kutu.color = Color.white;
                kutu.preserveAspect = true;
                Transform maske = ikon.transform.parent;
                ikon.transform.SetParent(kutu.transform, false);
                if (maske.name == "IkonMaske") Object.DestroyImmediate(maske.gameObject);
                ikon.preserveAspect = true;
                Doldur(ikon.rectTransform, 30f);
            }
        }

        private static void Doldur(RectTransform rt, float bosluk)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = Vector2.one * bosluk;
            rt.offsetMax = Vector2.one * -bosluk;
            rt.localScale = Vector3.one;
        }

        public static void IkonBagla(SerializedObject so)
        {
            // Sıra KartSecimGorunumu.DalKodlari ile aynıdır: K, N, P, M, E, Z.
            string[] yollar = { "yol_koruyucu", "yol_nisanci", "yol_yoldas", "yol_yakin", "yol_muhendis", "yol_element" };
            SerializedProperty dizi = so.FindProperty("yolIkonlari");
            dizi.arraySize = yollar.Length;
            for (int i = 0; i < yollar.Length; i++)
                dizi.GetArrayElementAtIndex(i).objectReferenceValue = Savas06SinifKurucu.OzelIkon(yollar[i]);
            RozetKur(so);
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

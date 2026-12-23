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
        private const string Cfxr = "Assets/JMO Assets/Cartoon FX Remaster/CFXR Prefabs/Explosions/";
        private const string Zap = "Assets/Vefects/Zap VFX URP/VFX/Zap/Particles/";
        private const string Ses = "Assets/Bow and Hammer Sound Effects/";
        private const string Ikon = "Assets/Blink/Art/Icons/Classes/";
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
            Bagla(so, "isabetFx", Uret("Vfx_Isabet", Hit + "Hit_02.prefab", g => { Sil(g, "Haze Flash"); Olcekle(g, 2.4f); Boya(g, new Color(1f, 0.93f, 0.72f, 1f)); }));
            Bagla(so, "agirIsabetFx", Uret("Vfx_AgirIsabet", Hit + "Hit_01.prefab", g => { Sil(g, "Smoke"); Olcekle(g, 3f); }));
            Bagla(so, "olumFx", Uret("Vfx_Olum", Quick + "vfx_Impact_01.prefab", g => { Sil(g, "Darkback"); TekAtim(g, 0.5f); }));
            Bagla(so, "namluFx", Uret("Vfx_Namlu", Quick + "vfx_MuzzleFlash_01.prefab", g => TekAtim(g, 0.3f)));
            Bagla(so, "kalkanFx", Uret("Vfx_Kalkan", Quick + "vfx_Shield_01.prefab", KalkanAyarla));
            Bagla(so, "patlamaFx", Uret("Vfx_Patlama", Cfxr + "CFXR Explosion 1.prefab", g => PatlamaAyarla(g, false)));
            Bagla(so, "sokFx", Uret("Vfx_SokDalgasi", Cfxr + "CFXR Explosion 1.prefab", g => PatlamaAyarla(g, true)));
            Bagla(so, "kivilcimBakirFx", Uret("Vfx_KivilcimBakir", Zap + "VFX_Zap_03_Yellow.prefab", ZapAyarla));
            Bagla(so, "kivilcimBuzFx", Uret("Vfx_KivilcimBuz", Zap + "VFX_Zap_02_Blue.prefab", ZapAyarla));
            so.ApplyModifiedPropertiesWithoutUndo();

            SesBagla(new SerializedObject(ses));
            IkonBagla(new SerializedObject(kart));

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("VFX_BAGLANDI");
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

        // Paket patlamasının parlak gövdesi yaklaşık 3,2 birim yarıçaplıdır; prefab 1 birime indirilir.
        private static void PatlamaAyarla(GameObject g, bool sok)
        {
            // Paketin halkası küçük ölçekte köşeli görünür; hasar sınırını oyunun kendi halkası çizer.
            Sil(g, "Smoke", "Ring");
            if (sok) Sil(g, "Impact small");
            foreach (ParticleSystem ps in g.GetComponentsInChildren<ParticleSystem>(true))
            {
                ParticleSystem.MainModule m = ps.main;
                BoyCarp(m, sok ? 0.3f : 0.36f);
                m.startSpeed = Carp(m.startSpeed, 0.2f);
                // Kıvılcımlar merkezden çıkar ve hasar dairesini belirgin aşmaz.
                ParticleSystem.ShapeModule s = ps.shape;
                s.radius *= 0.15f;
                // Yere yatık çizilir: zemine gömülüp kesilmez, Mira'nın önüne geçmez, hasar dairesiyle aynı elipsi doldurur.
                var r = ps.GetComponent<ParticleSystemRenderer>();
                if (r.renderMode == ParticleSystemRenderMode.Billboard) r.renderMode = ParticleSystemRenderMode.HorizontalBillboard;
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

        // ---- Ses ----

        private static void SesBagla(SerializedObject so)
        {
            // Balta klibinin tepesi 100 ms'dedir; 80 ms gecikme onu 180 ms'deki temasa oturtur.
            Grup(so, "savurma", 0.34f, 1.12f, 0.06f, 0.12f, 0.08f, "Hammer/Battleaxe", 1, 2, 3, 5);
            Grup(so, "cekicIsabet", 0.62f, 0.96f, 0.07f, 0.10f, 0f, "Hammer/HammerFlesh", 1, 2, 4);
            Grup(so, "yayAtis", 0.42f, 1f, 0.05f, 0.08f, 0f, "Bow/Bow", 3, 4, 5, 7);
            Grup(so, "igneAtisYeni", 0.32f, 1.34f, 0.05f, 0.08f, 0f, "Bow/Bow", 3, 5, 7);
            Grup(so, "patlama", 0.8f, 0.72f, 0.05f, 0.16f, 0f, "Hammer/HammerImpact", 2, 3, 12);
            Grup(so, "seviye", 0.5f, 1.12f, 0f, 0.4f, 0f, "Bow/BowIce", 2);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static void Grup(SerializedObject so, string ad, float ses, float perde, float oynama, float ara, float gecikme, string yol, params int[] no)
        {
            SerializedProperty g = so.FindProperty(ad);
            var klipler = new List<AudioClip>();
            foreach (int n in no)
            {
                var c = AssetDatabase.LoadAssetAtPath<AudioClip>(Ses + yol + n + ".wav");
                if (c != null) klipler.Add(c);
                else Debug.LogWarning("Ses klibi yok: " + yol + n);
            }
            SerializedProperty dizi = g.FindPropertyRelative("klipler");
            dizi.arraySize = klipler.Count;
            for (int i = 0; i < klipler.Count; i++) dizi.GetArrayElementAtIndex(i).objectReferenceValue = klipler[i];
            g.FindPropertyRelative("ses").floatValue = ses;
            g.FindPropertyRelative("perde").floatValue = perde;
            g.FindPropertyRelative("perdeOynama").floatValue = oynama;
            g.FindPropertyRelative("ara").floatValue = ara;
            g.FindPropertyRelative("gecikme").floatValue = gecikme;
        }

        // ---- Kart ikonları ----

        // İkon, kutunun yırtık kâğıt biçimiyle kırpılır; dal rengi çevresinde çerçeve olarak kalır.
        private static void MaskeKur(SerializedObject so)
        {
            SerializedProperty kartlar = so.FindProperty("kartlar");
            for (int i = 0; i < kartlar.arraySize; i++)
            {
                SerializedProperty k = kartlar.GetArrayElementAtIndex(i);
                var kutu = (Image)k.FindPropertyRelative("ikonKutusu").objectReferenceValue;
                var ikon = (Image)k.FindPropertyRelative("ikon").objectReferenceValue;
                if (ikon.transform.parent.name == "IkonMaske") continue;
                var maske = new GameObject("IkonMaske", typeof(RectTransform), typeof(Image), typeof(Mask));
                maske.layer = kutu.gameObject.layer;
                maske.transform.SetParent(kutu.transform, false);
                Doldur((RectTransform)maske.transform, 16f);
                var g = maske.GetComponent<Image>();
                g.sprite = kutu.sprite;
                g.raycastTarget = false;
                maske.GetComponent<Mask>().showMaskGraphic = false;
                ikon.transform.SetParent(maske.transform, false);
                Doldur(ikon.rectTransform, 0f);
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

        private static void IkonBagla(SerializedObject so)
        {
            // Sıra KartSecimGorunumu.DalKodlari ile aynıdır: K, N, P, M, E, Z.
            string[] yollar =
            {
                "HolyDarkness/Paladin/Paladin14.png", "Assassin/Ranger/Ranger7.png", "Symbiose/Druid/Druid2.png",
                "Warrior/Barbarian/Barbarian14.png", "HolyDarkness/Priest/Priest8.png", "Elementalist/Cryomancer/Cryomancer4.png"
            };
            SerializedProperty dizi = so.FindProperty("yolIkonlari");
            dizi.arraySize = yollar.Length;
            for (int i = 0; i < yollar.Length; i++)
            {
                var s = AssetDatabase.LoadAssetAtPath<Sprite>(Ikon + yollar[i]);
                if (s == null) Debug.LogWarning("Yol ikonu yok, eski simge kalir: " + yollar[i]);
                dizi.GetArrayElementAtIndex(i).objectReferenceValue = s;
            }
            MaskeKur(so);
            Bagla(so, "seviyeYildizi", AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Skyden_Games/Free_Casual_GUI/Demo/Sprites/Colored Vectors/Star.png"));
            so.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}

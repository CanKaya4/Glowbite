using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Glowbite.Editor
{
    /// <summary>
    /// Tur 10: böcek tür ayrımı ve kabuk kıymıkları, iki katmanlı fener, spor/lamba/gölge nefesi ve köşe derinliği.
    /// Menü 22 bunu kendisi çağırır; tek başına çalıştırılınca zemin, dekor ve kart panelini yeniden kurmaz.
    /// </summary>
    public static class Savas09CanlilikKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string SavasMat = "Assets/Glowbite/Materials/Savas06/";
        private const string KokAd = "KabukVeToz";

        [MenuItem("Glowbite/GorselV2/23 Bocek Ayrimi, Fener Hacmi, Yasayan Atmosfer")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var oyun = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>(FindObjectsInactive.Include);
            var kamera = Object.FindAnyObjectByType<AksiyonKamerasi3D>(FindObjectsInactive.Include);
            var vfx = Object.FindAnyObjectByType<SavasVfxYoneticisi>(FindObjectsInactive.Include);
            if (EditorApplication.isPlayingOrWillChangePlaymode || sahne.path != SahneYolu || oyun == null || kamera == null || vfx == null)
            {
                Debug.LogError("CANLILIK_HATA: CamSera_Savas düzenleme modunda açık değil");
                return;
            }

            Savas06GeceKurucu.BocekKur();
            var so = new SerializedObject(oyun);
            so.FindProperty("fener").objectReferenceValue = Savas06GeceKurucu.FenerKur();
            so.ApplyModifiedPropertiesWithoutUndo();
            Savas06AtmosferKurucu.TozKur();
            Kur(vfx, kamera);

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("CANLILIK_KURULDU");
        }

        /// <summary>Fener ve atmosfer dışındaki parçalar.</summary>
        public static void Kur(SavasVfxYoneticisi vfx, AksiyonKamerasi3D kamera)
        {
            Savas06DusmanKurucu.AyrimlariKur();
            KiymikKur(vfx);
            DerinlikKur(kamera);
        }

        // ---- Kıymık ve toz ----

        private static void KiymikKur(SavasVfxYoneticisi vfx)
        {
            var so = new SerializedObject(vfx);
            var katman = so.FindProperty("efektKatmani").objectReferenceValue as GameObject;
            Transform ebeveyn = katman != null ? katman.transform : vfx.transform;
            Transform eski = ebeveyn.Find(KokAd);
            if (eski != null) Object.DestroyImmediate(eski.gameObject);
            var kok = new GameObject(KokAd).transform;
            kok.SetParent(ebeveyn, false);

            Material koyu = Savas08LowPolyKurucu.MatYuzey(SavasMat + "MatSavas06_KiymikKoyu.mat", null, new Color(0.17f, 0.21f, 0.37f), 0f, 1f);
            koyu.SetFloat("_LosTaban", 0.42f);
            Material pirinc = Savas08LowPolyKurucu.MatYuzey(SavasMat + "MatSavas06_KiymikPirinc.mat", null, new Color(0.80f, 0.50f, 0.20f), 0f, 1f);
            pirinc.SetFloat("_LosTaban", 0.42f);
            pirinc.SetColor("_EmissionColor", new Color(0.30f, 0.15f, 0.04f));
            Mesh mesh = Savas06DusmanKurucu.Kiymik();
            so.FindProperty("kiymikKoyu").objectReferenceValue = Kiymik(kok, "Kiymik_Koyu", koyu, mesh, 96);
            so.FindProperty("kiymikPirinc").objectReferenceValue = Kiymik(kok, "Kiymik_Pirinc", pirinc, mesh, 40);
            so.FindProperty("ayakTozu").objectReferenceValue = Toz(kok);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static ParticleSystem Elle(Transform kok, string ad, Material mat, int tavan)
        {
            ParticleSystem ps = Savas06AtmosferKurucu.Sistem(kok, ad, Vector3.zero, mat, tavan, 0.5f, 0.8f);
            ParticleSystem.MainModule m = ps.main;
            m.prewarm = false;
            m.startSpeed = 0f;
            m.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            // Yalnız Emit ile beslenir.
            ParticleSystem.EmissionModule e = ps.emission;
            e.enabled = false;
            ParticleSystem.ShapeModule s = ps.shape;
            s.enabled = false;
            return ps;
        }

        private static ParticleSystem Kiymik(Transform kok, string ad, Material mat, Mesh mesh, int tavan)
        {
            ParticleSystem ps = Elle(kok, ad, mat, tavan);
            ParticleSystem.MainModule m = ps.main;
            m.startRotation3D = true;
            m.gravityModifier = 1.15f;
            ParticleSystem.RotationOverLifetimeModule d = ps.rotationOverLifetime;
            d.enabled = true;
            d.separateAxes = true;
            ParticleSystem.SizeOverLifetimeModule b = ps.sizeOverLifetime;
            b.enabled = true;
            b.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.7f), new Keyframe(0.12f, 1f), new Keyframe(0.6f, 0.9f), new Keyframe(1f, 0f)));
            var r = ps.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Mesh;
            r.mesh = mesh;
            r.alignment = ParticleSystemRenderSpace.World;
            r.enableGPUInstancing = false;
            return ps;
        }

        private static ParticleSystem Toz(Transform kok)
        {
            Material mat = Savas06AtmosferKurucu.Disk("MatSavas06_AyakTozu", new Color(0.46f, 0.55f, 0.62f, 0.34f), 0.02f, 2992);
            ParticleSystem ps = Elle(kok, "AyakTozu", mat, 40);
            ParticleSystem.SizeOverLifetimeModule b = ps.sizeOverLifetime;
            b.enabled = true;
            b.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 1.35f)));
            var g = new Gradient();
            g.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.15f), new GradientAlphaKey(0f, 1f) });
            ParticleSystem.ColorOverLifetimeModule c = ps.colorOverLifetime;
            c.enabled = true;
            c.color = g;
            return ps;
        }

        // ---- Derinlik ----

        /// <summary>Uzak üst ve yan köşeler petrol-laciverte çekilir; merkez aşağıda olduğundan Mira ve alt köşeler açık kalır.</summary>
        private static void DerinlikKur(AksiyonKamerasi3D kamera)
        {
            var so = new SerializedObject(kamera);
            so.FindProperty("sisPayi").vector2Value = new Vector2(4f, 38f);
            so.ApplyModifiedPropertiesWithoutUndo();

            var vol = Object.FindAnyObjectByType<Volume>();
            if (vol == null || vol.sharedProfile == null || !vol.sharedProfile.TryGet(out Vignette v)) { Debug.LogError("CANLILIK_HATA: Vignette yok"); return; }
            v.color.Override(new Color(0.012f, 0.050f, 0.085f));
            v.center.Override(new Vector2(0.5f, 0.42f));
            v.intensity.Override(0.27f);
            v.smoothness.Override(0.60f);
            EditorUtility.SetDirty(v);
            EditorUtility.SetDirty(vol.sharedProfile);
        }
    }
}

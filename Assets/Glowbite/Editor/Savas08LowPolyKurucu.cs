using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Editor
{
    /// <summary>
    /// Minimalist low-poly sanat yönü (DECISIONS 9): dar açılı maket kamera, dokusuz karo zemin, tek mat yüzey dili,
    /// temiz fener kaması ve koyu cam kartlar. Zincirin son menüsüdür; 06, 09, 12, 15, 16, 18, 19 veya 20 yeniden
    /// çalıştırılırsa ardından bu çalıştırılır.
    /// </summary>
    public static class Savas08LowPolyKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string SavasMat = "Assets/Glowbite/Materials/Savas06/";
        private const string Atlas = "Assets/Glowbite/External3D/Local3D/Savas06/Mira_Atlas.png";
        private const string Palet = "Assets/Glowbite/External3D/Local3D/Savas06/BitPalet.png";

        /// <summary>Bütün mat yüzeylerin pürüzsüzlüğü 0,15–0,28 aralığındadır.</summary>
        private const float Puruzsuz = 0.2f;

        [MenuItem("Glowbite/GorselV2/22 Minimalist Low-Poly Sanat Yonu")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var oyun = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>(FindObjectsInactive.Include);
            var kamera = Object.FindAnyObjectByType<AksiyonKamerasi3D>(FindObjectsInactive.Include);
            var vfx = Object.FindAnyObjectByType<SavasVfxYoneticisi>(FindObjectsInactive.Include);
            if (EditorApplication.isPlayingOrWillChangePlaymode || sahne.path != SahneYolu || oyun == null || kamera == null || vfx == null)
            {
                Debug.LogError("LOWPOLY_HATA: CamSera_Savas düzenleme modunda açık değil");
                return;
            }

            KarakterMateryalleri();
            Savas06CamSeraKurucu.ZeminVeIsikYenile();
            GameObject atmosfer = GameObject.Find("Katman_Atmosfer");
            foreach (string ad in new[] { "Havuz_Jenerator", "Merkez_Jenerator" })
            {
                Transform t = atmosfer != null ? atmosfer.transform.Find(ad) : null;
                if (t != null) Object.DestroyImmediate(t.gameObject);
            }
            var merkez = AssetDatabase.LoadAssetAtPath<Material>(SavasMat + "MatSavas06_ZeminIsikMerkez.mat");
            merkez.SetColor("_BaseColor", Savas06AtmosferKurucu.MerkezRenk);
            EditorUtility.SetDirty(merkez);

            Savas06DekorKurucu.YuvalariBagla(oyun);
            Savas06DekorKurucu.SektorBagla(oyun);
            Savas06DekorKurucu.KameraAyarla(kamera);
            DekorPaletiAyir();

            var v = new SerializedObject(vfx);
            Savas06VfxKurucu.VurusEfektleri(v);
            v.ApplyModifiedPropertiesWithoutUndo();

            Savas06GeceKurucu.Uygula();
            Savas06KartPaneliKurucu.PaneliYenile();
            Savas06VfxKurucu.IkonBagla(new SerializedObject(Object.FindAnyObjectByType<KartSecimGorunumu>(FindObjectsInactive.Include)));

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("LOWPOLY_KURULDU");
        }

        private static void KarakterMateryalleri()
        {
            var atlas = AssetDatabase.LoadAssetAtPath<Texture2D>(Atlas);
            // Sarı yağmurluk ve lacivert atkı en doygun yüzeylerdir; karanlıkta da okunur.
            Material mira = MatYuzey(SavasMat + "MatSavas06_MiraKanvas.mat", atlas, Color.white, 0.5f, 1.12f);
            mira.SetFloat("_Smoothness", 0.18f);
            mira.SetFloat("_LosTaban", 0.34f);
            Material isik = MatYuzey(SavasMat + "MatSavas06_MiraIsik.mat", atlas, Color.white, 0f, 1.1f);
            isik.SetFloat("_LosTaban", 0.40f);
            isik.SetColor("_EmissionColor", new Color(0.55f, 0.55f, 0.50f));

            // Fener camı paletin tek parlak sıcak rengidir; ahşap ve pirinç eşiğin altında kalır.
            Material palet = MatYuzey(SavasMat + "MatSavas06_BitPalet.mat", AssetDatabase.LoadAssetAtPath<Texture2D>(Palet), Color.white, 0f, 0.95f);
            palet.SetFloat("_LosTaban", 0.12f);
            palet.SetColor("_EmissionColor", new Color(1.5f, 1.15f, 0.8f));
            palet.SetFloat("_SicakEsik", 0.40f);
        }

        /// <summary>Saksı ağzı da paletin sıcak rengindedir: ışıma yalnız fenerde kalsın diye saksı ve sandık ışımasız palet kullanır.</summary>
        private static void DekorPaletiAyir()
        {
            Material dekor = MatYuzey(SavasMat + "MatSavas06_DekorPalet.mat", AssetDatabase.LoadAssetAtPath<Texture2D>(Palet), Color.white, 0f, 0.9f);
            dekor.SetFloat("_LosTaban", 0.12f);
            var palet = AssetDatabase.LoadAssetAtPath<Material>(SavasMat + "MatSavas06_BitPalet.mat");
            foreach (MeshFilter mf in Object.FindObjectsByType<MeshFilter>(FindObjectsInactive.Include))
            {
                if (mf.sharedMesh == null || (mf.sharedMesh.name != "Saksi" && mf.sharedMesh.name != "Sandik")) continue;
                var r = mf.GetComponent<MeshRenderer>();
                if (r != null && r.sharedMaterial == palet) r.sharedMaterial = dekor;
            }
        }

        /// <summary>Patlayan kasa: bağırmayan koyu kiremit-bakır. Tehlikeyi fitil halkası ve titreme anlatır.</summary>
        public static Material KasaMateryali()
        {
            Material m = MatYuzey(SavasMat + "MatSavas06_KirmiziKasa.mat", AssetDatabase.LoadAssetAtPath<Texture2D>(Palet), new Color(0.56f, 0.27f, 0.18f), 0f, 1f);
            m.SetFloat("_TekRenk", 0.8f);
            m.SetFloat("_LosTaban", 0.14f);
            return m;
        }

        /// <summary>Glowbite/MatLowPoly materyali; bütün değerleri her çağrıda baştan yazar.</summary>
        public static Material MatYuzey(string yol, Texture doku, Color renk, float yumusat, float doygunluk)
        {
            Shader s = Shader.Find("Glowbite/MatLowPoly");
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); }
            m.shader = s;
            m.shaderKeywords = System.Array.Empty<string>();
            m.SetOverrideTag("RenderType", string.Empty);
            m.SetTexture("_BaseMap", doku);
            m.SetColor("_BaseColor", renk);
            m.SetFloat("_Yumusat", yumusat);
            m.SetFloat("_Doygunluk", doygunluk);
            m.SetFloat("_TekRenk", 0f);
            m.SetFloat("_DokuOrta", 0.12f);
            m.SetFloat("_Smoothness", Puruzsuz);
            m.SetFloat("_LosTaban", 0.06f);
            m.SetColor("_EmissionColor", Color.black);
            m.SetFloat("_SicakEsik", 0f);
            m.SetFloat("_AlphaClip", 0f);
            m.SetFloat("_Cull", (float)CullMode.Back);
            m.renderQueue = -1;
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }
    }
}

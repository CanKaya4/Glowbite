using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Glowbite.Editor
{
    /// <summary>
    /// Dört oynanış sınıfının sahne bağları: Mira'nın elindeki silah parçaları, yeşil ark efekti ve sınıf sesleri.
    /// Skil butonunun ikonları menü 19'da, Atölye kartları menü 13'te aynı eşlemeden kurulur.
    /// </summary>
    public static class Savas06SinifKurucu
    {
        private const string SahneYolu = "Assets/Glowbite/Scenes/CamSera_Savas.unity";
        private const string Mat = "Assets/Glowbite/Materials/Savas06/MatSavas06_Silah";
        private const string Ikon = "Assets/Glowbite/Ikonlar/";

        [MenuItem("Glowbite/GorselV2/20 Dort Sinif Silahi, Efekti ve Sesleri")]
        public static void Uygula()
        {
            var sahne = EditorSceneManager.GetActiveScene();
            var mira = Object.FindAnyObjectByType<Mira3DKontrolcu>(FindObjectsInactive.Include);
            var vfx = Object.FindAnyObjectByType<SavasVfxYoneticisi>(FindObjectsInactive.Include);
            var ses = Object.FindAnyObjectByType<SeraSesKontrolcu>(FindObjectsInactive.Include);
            if (sahne.path != SahneYolu || mira == null || vfx == null || ses == null) { Debug.LogError("SINIF_HATA: CamSera_Savas açık değil"); return; }

            var silah = mira.GetComponent<MiraSilahGorunumu>();
            if (silah == null) silah = mira.gameObject.AddComponent<MiraSilahGorunumu>();
            var so = new SerializedObject(silah);
            so.FindProperty("pirinc").objectReferenceValue = Lit("Pirinc", new Color(0.72f, 0.46f, 0.17f), 0.45f, 0.62f);
            so.FindProperty("ahsap").objectReferenceValue = Lit("Kok", new Color(0.30f, 0.17f, 0.09f), 0f, 0.30f);
            so.FindProperty("safranIsik").objectReferenceValue = Isik("Safran", new Color(1.90f, 1.12f, 0.34f));
            so.FindProperty("yesilIsik").objectReferenceValue = Isik("Yesil", new Color(0.90f, 1.80f, 0.50f));
            so.FindProperty("buzIsik").objectReferenceValue = Isik("Buz", new Color(0.70f, 1.35f, 1.90f));
            so.ApplyModifiedPropertiesWithoutUndo();

            var v = new SerializedObject(vfx);
            Savas06VfxKurucu.SinifEfektleri(v);
            v.ApplyModifiedPropertiesWithoutUndo();
            Savas06SesKurucu.Bagla(new SerializedObject(ses));

            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Debug.Log("SINIF_KURULDU");
        }

        /// <summary>Skilin özel ikonu: savaş butonu, Atölye sınıf kartı ve skil şeridi aynı resmi kullanır.</summary>
        public static Sprite SkilIkonu(SkilTuru tur) =>
            OzelIkon(tur == SkilTuru.KokSarsintisi ? "skill_kok_sarsintisi"
                : tur == SkilTuru.IsikKapani ? "skill_isik_kapani"
                : tur == SkilTuru.ParlakHucum ? "skill_parlak_hucum"
                : "skill_fener_parlamasi");

        /// <summary>Gece camı disk ve pirinç çember (menü 19 üretir): ikonların ortak yuvarlak rozeti.</summary>
        public static Sprite Rozet() => AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Glowbite/Art/UI/ArayuzV3/UI_V3_SkilZemin.png");

        /// <summary>Assets/Glowbite/Ikonlar altındaki şeffaf ikon; içe aktarma ayarı yanlışsa düzeltilir.</summary>
        public static Sprite OzelIkon(string ad)
        {
            string yol = Ikon + ad + ".png";
            var ti = AssetImporter.GetAtPath(yol) as TextureImporter;
            if (ti == null) { Debug.LogError("IKON_HATA: dosya yok " + yol); return null; }
            if (ti.textureType != TextureImporterType.Sprite || ti.spriteImportMode != SpriteImportMode.Single || !ti.alphaIsTransparency || ti.mipmapEnabled || ti.maxTextureSize != 512)
            {
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                // Kaynak 2048 px; ekranda en çok 264 px çizilir.
                ti.maxTextureSize = 512;
                ti.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(yol);
        }

        public static Color SkilRengi(SkilTuru tur)
        {
            switch (tur)
            {
                case SkilTuru.KokSarsintisi: return new Color32(0xE0, 0x78, 0x32, 0xFF);
                case SkilTuru.IsikKapani: return new Color32(0x9B, 0xE8, 0x6E, 0xFF);
                case SkilTuru.ParlakHucum: return new Color32(0x8F, 0xD0, 0xFF, 0xFF);
                default: return new Color32(0xFC, 0xB8, 0x2D, 0xFF);
            }
        }

        private static Material Lit(string ad, Color renk, float metalik, float puruzsuzluk)
        {
            Material m = Al(ad, "Universal Render Pipeline/Lit");
            m.SetColor("_BaseColor", renk);
            m.SetFloat("_Metallic", metalik);
            m.SetFloat("_Smoothness", puruzsuzluk);
            return m;
        }

        private static Material Isik(string ad, Color renk)
        {
            Material m = Al(ad, "Universal Render Pipeline/Unlit");
            m.SetColor("_BaseColor", renk);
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
    }
}

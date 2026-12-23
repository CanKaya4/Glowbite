using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Glowbite.Editor
{
    public static class Savas06MimariKurucu
    {
        private const string Kok = "Assets/Glowbite/Materials/";

        [MenuItem("Glowbite/GorselV2/11 Sera Mimarisi ve Boss Bagla")]
        public static void Bagla()
        {
            var kontrolcu = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>();
            if (kontrolcu == null)
            {
                Debug.LogError("Savas06: CamSera_Savas sahnesi acik degil.");
                return;
            }

            var mimari = kontrolcu.GetComponent<SeraMimariGorunumu>();
            if (mimari == null) mimari = kontrolcu.gameObject.AddComponent<SeraMimariGorunumu>();

            var m = new SerializedObject(mimari);
            Ata(m, "demirMat", Kok + "Mat_SeraDemir.mat");
            Ata(m, "pirincMat", Kok + "V2/MatV2_Pirinc.mat");
            Ata(m, "camMat", Kok + "V2/MatV2_YagmurluCam.mat");
            Ata(m, "isikMat", Kok + "V2/MatV2_FenerGlow.mat");
            Ata(m, "bordurMat", Kok + "Mat_SeraBordur.mat");
            Ata(m, "yaprakMat", Kok + "V2/MatV2_FidanYaprak.mat");
            m.FindProperty("yolMat").objectReferenceValue =
                Turev("MatSavas06_YuruyusYolu", "MatSavas06_IslakTas", new Color(1.45f, 1.28f, 1.08f, 1f));
            GameObject isik = GameObject.Find("SeraAnaIsik");
            m.FindProperty("anaIsik").objectReferenceValue = isik != null ? isik.GetComponent<Light>() : null;
            m.ApplyModifiedPropertiesWithoutUndo();

            var k = new SerializedObject(kontrolcu);
            k.FindProperty("mimari").objectReferenceValue = mimari;
            k.FindProperty("bossKabukMat").objectReferenceValue =
                Turev("MatSavas06_BossKabuk", "MatSavas06_BitPalet", new Color(1.25f, 0.46f, 0.52f, 1f));
            k.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(kontrolcu.gameObject.scene);
            EditorSceneManager.SaveScene(kontrolcu.gameObject.scene);
            Debug.Log("Savas06: sera mimarisi ve Boss materyalleri baglandi.");
        }

        private static Material Turev(string ad, string kaynakAd, Color renk)
        {
            string yol = Kok + "Savas06/" + ad + ".mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (mat == null)
            {
                var kaynak = AssetDatabase.LoadAssetAtPath<Material>(Kok + "Savas06/" + kaynakAd + ".mat");
                mat = new Material(kaynak) { name = ad };
                AssetDatabase.CreateAsset(mat, yol);
            }
            mat.SetColor("_BaseColor", renk);
            EditorUtility.SetDirty(mat);
            AssetDatabase.SaveAssetIfDirty(mat);
            return mat;
        }

        private static void Ata(SerializedObject so, string alan, string yol)
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (mat == null) Debug.LogError("Savas06: materyal yok " + yol);
            so.FindProperty(alan).objectReferenceValue = mat;
        }
    }
}

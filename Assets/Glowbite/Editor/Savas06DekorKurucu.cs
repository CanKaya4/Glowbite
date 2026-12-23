using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Glowbite.Editor
{
    /// <summary>
    /// CamSera_Savas için takip kamerası ve model yuvaları. Zemin, sera duvarı, bitki adaları ve
    /// ışık Savas06CamSeraKurucu içindedir; menü 12 ikisini birlikte uygular.
    /// </summary>
    public static class Savas06DekorKurucu
    {
        private const string Modeller = "Assets/Glowbite/External3D/Local3D/Savas06/";

        [MenuItem("Glowbite/GorselV2/12 Dekor, Kamera ve Model Yuvalari")]
        public static void Uygula()
        {
            var ctrl = Object.FindAnyObjectByType<Savas3DOyunKontrolcu>();
            var kamera = Object.FindAnyObjectByType<AksiyonKamerasi3D>();
            if (ctrl == null || kamera == null)
            {
                Debug.LogError("Savas06: CamSera_Savas sahnesi acik degil.");
                return;
            }

            Savas06CamSeraKurucu.Kur();

            GameObject mira = GameObject.Find("MiraKok");
            SimVektor2 bas = SektorHaritasi.FideTezgahi().Baslangic;
            if (mira != null) mira.transform.position = new Vector3(bas.X, 0f, bas.Y);

            KameraAyarla(kamera);
            YuvalariBagla(ctrl);
            SektorBagla(ctrl);

            EditorSceneManager.MarkSceneDirty(ctrl.gameObject.scene);
            EditorSceneManager.SaveScene(ctrl.gameObject.scene);
            Debug.Log("Savas06: Fide Tezgahi dekoru, takip kamerasi ve model yuvalari hazir.");
        }

        public static void KameraAyarla(AksiyonKamerasi3D kamera)
        {
            var so = new SerializedObject(kamera);
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            so.FindProperty("hedefYatayGenislik").floatValue = s.GorusYariEn * 2f;
            so.FindProperty("egimDerece").floatValue = 48f;
            so.FindProperty("sapmaDerece").floatValue = s.GorusSapma;
            // Odak 0,3 birim yukarıdadır; yerdeki görüş merkezi bu kadar ileri düşer.
            so.FindProperty("odakZOfset").floatValue = s.GorusIleri - 0.3f / Mathf.Tan(48f * Mathf.Deg2Rad);
            so.FindProperty("mesafe").floatValue = 30f;
            so.FindProperty("sinirKisitla").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();
            kamera.HedefeAnindaOdaklan();
        }

        /// <summary>Kasa ve yuva görünümünü bağlar. Yer tutucular mevcut sandık ve saksı modelidir.</summary>
        public static void SektorBagla(Savas3DOyunKontrolcu ctrl)
        {
            var g = ctrl.GetComponent<SektorGorunumu>();
            if (g == null) g = ctrl.gameObject.AddComponent<SektorGorunumu>();
            var so = new SerializedObject(g);
            so.FindProperty("geciciKasa").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Sandik.fbx");
            so.FindProperty("geciciKasaMat").objectReferenceValue = Savas06MimariKurucu.Turev("MatSavas06_KirmiziKasa", "MatSavas06_BitPalet", new Color(1.7f, 0.30f, 0.26f, 1f));
            so.FindProperty("geciciYuva").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Saksi.fbx");
            so.FindProperty("geciciYuvaMat").objectReferenceValue = Savas06MimariKurucu.Turev("MatSavas06_BocekYuvasi", "MatSavas06_BitPalet", new Color(0.62f, 0.34f, 0.72f, 1f));
            so.FindProperty("patlamaEfekti").objectReferenceValue = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/GabrielAguiarProductions/FreeQuickEffectsVol1/Prefabs/vfx_Explosion_01.prefab");
            so.ApplyModifiedPropertiesWithoutUndo();

            var c = new SerializedObject(ctrl);
            c.FindProperty("sektor").objectReferenceValue = g;
            c.ApplyModifiedPropertiesWithoutUndo();

            var giris = new SerializedObject(ctrl.GetComponent<TekParmakGirisKontrolcu>());
            giris.FindProperty("dinlenmedeGorunur").boolValue = false;
            giris.ApplyModifiedPropertiesWithoutUndo();
        }

        public static void YuvalariBagla(Savas3DOyunKontrolcu ctrl)
        {
            var yuvalar = Object.FindAnyObjectByType<ModelYuvalari>();
            if (yuvalar == null) yuvalar = new GameObject("ModelYuvalari").AddComponent<ModelYuvalari>();

            var so = new SerializedObject(yuvalar);
            so.FindProperty("duvarYuvasi").objectReferenceValue = Cocuk(yuvalar.transform, "Yuva_Duvar");
            so.FindProperty("zeminYuvasi").objectReferenceValue = Cocuk(yuvalar.transform, "Yuva_Zemin");
            so.FindProperty("mevcutZemin").objectReferenceValue = GameObject.Find("Katman_Zemin");
            so.ApplyModifiedPropertiesWithoutUndo();

            var c = new SerializedObject(ctrl);
            c.FindProperty("yuvalar").objectReferenceValue = yuvalar;
            c.ApplyModifiedPropertiesWithoutUndo();
        }

        private static Transform Cocuk(Transform ebeveyn, string ad)
        {
            Transform t = ebeveyn.Find(ad);
            if (t != null) return t;
            t = new GameObject(ad).transform;
            t.SetParent(ebeveyn, false);
            return t;
        }
    }
}

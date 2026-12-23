using System.Collections.Generic;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Editor
{
    /// <summary>
    /// CamSera_Savas kenar dekoru (gerçek saksı/fener/sandık modelleri), diyagonal kamera ve model yuvaları.
    /// Sahnenin geri kalanına dokunmaz; orta oyun alanı boş kalır.
    /// </summary>
    public static class Savas06DekorKurucu
    {
        private const string Modeller = "Assets/Glowbite/External3D/Local3D/Savas06/";
        private const string Matlar = "Assets/Glowbite/Materials/Savas06/";

        private static readonly Vector2[] Saksilar =
        {
            new Vector2(-6.1f, 7.2f), new Vector2(-6.8f, 6.1f), new Vector2(-6.0f, 5.3f),
            new Vector2(6.0f, 5.6f), new Vector2(6.9f, 4.7f),
            new Vector2(-6.0f, -0.6f), new Vector2(-6.8f, -1.6f), new Vector2(-6.0f, -2.5f),
            new Vector2(6.0f, -3.3f), new Vector2(6.9f, -2.4f),
            new Vector2(-5.7f, -7.6f), new Vector2(-4.7f, -8.6f),
            new Vector2(5.9f, -7.3f), new Vector2(4.6f, -8.7f), new Vector2(6.6f, -8.5f),
            new Vector2(-3.5f, 8.7f), new Vector2(-2.4f, 9.2f), new Vector2(3.6f, 8.9f),
            // Dış kümeler: diyagonal görüşte köşeler boş kalmasın.
            new Vector2(-9.6f, 2.0f), new Vector2(-10.3f, 3.2f), new Vector2(9.5f, -7.0f),
            new Vector2(10.2f, -5.8f), new Vector2(8.6f, 9.8f), new Vector2(-8.8f, -10.2f)
        };

        private static readonly Vector2[] Sandiklar =
        {
            new Vector2(-6.4f, 4.2f), new Vector2(6.3f, -1.1f), new Vector2(-6.4f, -8.7f)
        };

        private static readonly Vector2[] Fenerler =
        {
            new Vector2(-5.7f, 6.3f), new Vector2(6.0f, 6.6f), new Vector2(-5.8f, -3.8f),
            new Vector2(6.1f, -4.6f), new Vector2(5.2f, -7.9f)
        };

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

            foreach (string ad in new[] { "Katman_Dekor", "Katman_ZeminIsigi" })
            {
                GameObject eski = GameObject.Find(ad);
                if (eski != null) Object.DestroyImmediate(eski);
            }

            List<DekorEngelVerisi> engeller = DekorKur();
            var so = new SerializedObject(ctrl);
            SerializedProperty dizi = so.FindProperty("dekorEngelleri");
            dizi.arraySize = engeller.Count;
            for (int i = 0; i < engeller.Count; i++)
            {
                SerializedProperty el = dizi.GetArrayElementAtIndex(i);
                el.FindPropertyRelative("merkez").vector2Value = engeller[i].merkez;
                el.FindPropertyRelative("yariBoyut").vector2Value = engeller[i].yariBoyut;
                el.FindPropertyRelative("kutuMu").boolValue = engeller[i].kutuMu;
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            KameraAyarla(kamera);
            YuvalariBagla(ctrl);

            EditorSceneManager.MarkSceneDirty(ctrl.gameObject.scene);
            EditorSceneManager.SaveScene(ctrl.gameObject.scene);
            Debug.Log($"Savas06: dekor ({engeller.Count} engel), kamera ve model yuvalari hazir.");
        }

        public static void KameraAyarla(AksiyonKamerasi3D kamera)
        {
            var so = new SerializedObject(kamera);
            so.FindProperty("hedefYatayGenislik").floatValue = 13f;
            so.FindProperty("egimDerece").floatValue = 48f;
            so.FindProperty("sapmaDerece").floatValue = 40f;
            so.FindProperty("odakZOfset").floatValue = 1.4f;
            so.ApplyModifiedPropertiesWithoutUndo();
            kamera.HedefeAnindaOdaklan();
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

        public static List<DekorEngelVerisi> DekorKur()
        {
            var dekor = new GameObject("Katman_Dekor").transform;
            var isik = new GameObject("Katman_ZeminIsigi").transform;
            var palet = AssetDatabase.LoadAssetAtPath<Material>(Matlar + "MatSavas06_BitPalet.mat");
            var havuzMat = AssetDatabase.LoadAssetAtPath<Material>(Matlar + "MatSavas06_ZeminIsikHavuzu.mat");
            var merkezMat = AssetDatabase.LoadAssetAtPath<Material>(Matlar + "MatSavas06_ZeminIsikMerkez.mat");
            var saksi = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Saksi.fbx");
            var sandik = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Sandik.fbx");
            var fener = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Lamba.fbx");
            var engeller = new List<DekorEngelVerisi>(32);

            for (int i = 0; i < Saksilar.Length; i++)
            {
                GameObject go = Koy(saksi, dekor, $"Saksi_{i}", Saksilar[i], (i * 47f) % 360f, 1.1f + (i % 3) * 0.16f, palet);
                Bounds b = Sinirlar(go);
                float r = Mathf.Clamp(Mathf.Max(b.extents.x, b.extents.z) * 0.72f, 0.55f, 0.90f);
                Kapsul(go, b, r);
                EngelEkle(engeller, b, new Vector2(r, r), false);
            }

            for (int i = 0; i < Sandiklar.Length; i++)
            {
                GameObject go = Koy(sandik, dekor, $"Sandik_{i}", Sandiklar[i], i * 37f - 16f, 1.05f, palet);
                Bounds b = Sinirlar(go);
                var yari = new Vector2(b.extents.x + 0.08f, b.extents.z + 0.08f);
                Vector3 olcek = go.transform.lossyScale;
                BoxCollider bc = go.AddComponent<BoxCollider>();
                bc.size = new Vector3(yari.x * 2f / Mathf.Max(0.1f, olcek.x), b.size.y / Mathf.Max(0.1f, olcek.y), yari.y * 2f / Mathf.Max(0.1f, olcek.z));
                bc.center = go.transform.InverseTransformPoint(b.center);
                EngelEkle(engeller, b, yari, true);
            }

            for (int i = 0; i < Fenerler.Length; i++)
            {
                GameObject go = Koy(fener, dekor, $"Lamba_{i}", Fenerler[i], i * 35f, 1.25f, palet);
                Bounds b = Sinirlar(go);
                float r = Mathf.Clamp(Mathf.Max(b.extents.x, b.extents.z) * 0.75f, 0.45f, 0.65f);
                Kapsul(go, b, r);
                EngelEkle(engeller, b, new Vector2(r, r), false);

                var yer = new Vector3(Fenerler[i].x, 0f, Fenerler[i].y);
                Havuz(isik, $"ZeminIsikHavuzu_{i}", yer + Vector3.up * 0.016f, 6.8f, havuzMat);
                Havuz(isik, $"ZeminIsikMerkez_{i}", yer + Vector3.up * 0.019f, 3.0f, merkezMat);

                var lambaIsik = new GameObject($"LambaIsik_{i}");
                lambaIsik.transform.SetParent(isik, false);
                lambaIsik.transform.position = yer + Vector3.up * 1.35f;
                Light nokta = lambaIsik.AddComponent<Light>();
                nokta.type = LightType.Point;
                nokta.color = new Color32(0xFF, 0xC4, 0x5A, 0xFF);
                nokta.intensity = 1.65f;
                nokta.range = 6f;
                nokta.shadows = LightShadows.None;
            }
            return engeller;
        }

        private static GameObject Koy(GameObject pref, Transform ebeveyn, string ad, Vector2 xz, float yRot, float olcek, Material mat)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(pref, ebeveyn);
            go.name = ad;
            go.transform.position = new Vector3(xz.x, 0f, xz.y);
            go.transform.rotation = Quaternion.Euler(0f, yRot, 0f) * go.transform.rotation;
            go.transform.localScale = Vector3.one * olcek;
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                r.sharedMaterial = mat;
                r.shadowCastingMode = ShadowCastingMode.On;
                r.receiveShadows = false;
            }
            return go;
        }

        private static Bounds Sinirlar(GameObject go)
        {
            Renderer[] rs = go.GetComponentsInChildren<Renderer>(true);
            Bounds b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        private static void Kapsul(GameObject go, Bounds b, float yaricap)
        {
            Vector3 olcek = go.transform.lossyScale;
            CapsuleCollider cc = go.AddComponent<CapsuleCollider>();
            cc.radius = yaricap / Mathf.Max(0.1f, olcek.x);
            cc.height = Mathf.Max(1f, b.size.y / Mathf.Max(0.1f, olcek.y));
            cc.center = go.transform.InverseTransformPoint(b.center);
        }

        // Yalnız oynanış alanına yakın dekor simülasyon engeli olur.
        private static void EngelEkle(List<DekorEngelVerisi> liste, Bounds b, Vector2 yari, bool kutu)
        {
            if (Mathf.Abs(b.center.x) > 7f || Mathf.Abs(b.center.z) > 10f) return;
            liste.Add(new DekorEngelVerisi { merkez = new Vector2(b.center.x, b.center.z), yariBoyut = yari, kutuMu = kutu });
        }

        private static void Havuz(Transform ebeveyn, string ad, Vector3 konum, float boyut, Material mat)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = ad;
            q.transform.SetParent(ebeveyn, false);
            q.transform.SetPositionAndRotation(konum, Quaternion.Euler(90f, 0f, 0f));
            q.transform.localScale = new Vector3(boyut, boyut, 1f);
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = mat;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
            Object.DestroyImmediate(q.GetComponent<Collider>());
        }
    }
}

using System.Collections.Generic;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Editor
{
    /// <summary>
    /// CamSera_Savas için Fide Tezgâhı dekoru, takip kamerası ve model yuvaları. Saksı engelleri
    /// SektorHaritasi.FideTezgahi() verisinden dizilir; böylece görülen saksı ile çarpılan daire aynıdır.
    /// </summary>
    public static class Savas06DekorKurucu
    {
        private const string Modeller = "Assets/Glowbite/External3D/Local3D/Savas06/";
        private const string Matlar = "Assets/Glowbite/Materials/Savas06/";

        private const float ZeminYariX = 34f, ZeminYariZ = 38f;
        private const float KenarPayi = 0.75f;

        // Ada fenerleri saksıların ortasındaki kapalı boşlukta durur; kenar fenerleri sınırın dışındadır.
        private static readonly Vector2[] IsikliFenerler =
        {
            new Vector2(-0.75f, 6.25f), new Vector2(0.55f, -6.45f), new Vector2(13.9f, 0.4f), new Vector2(-13.9f, 3.4f)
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

            GameObject zemin = GameObject.Find("Katman_Zemin");
            if (zemin != null) ZeminTamamla(zemin.transform, zemin.GetComponentInChildren<Renderer>().sharedMaterial);
            DekorKur();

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

        /// <summary>Kamera sınıra yaklaşınca boşluk görünmesin diye eksik zemin parçalarını ekler; var olanlara dokunmaz.</summary>
        public static void ZeminTamamla(Transform katman, Material mat)
        {
            var pref = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Zemin4x4.fbx");
            int nx = Mathf.CeilToInt((ZeminYariX - 2f) / 4f), nz = Mathf.CeilToInt((ZeminYariZ - 2f) / 4f);
            for (int gz = -nz; gz <= nz; gz++)
            {
                for (int gx = -nx; gx <= nx; gx++)
                {
                    string ad = $"Tas_{gx}_{gz}";
                    if (katman.Find(ad) != null) continue;
                    var t = (GameObject)PrefabUtility.InstantiatePrefab(pref, katman);
                    t.name = ad;
                    t.transform.position = new Vector3(gx * 4f, 0f, gz * 4f);
                    bool cevir = ((gx * 7 + gz * 13) & 1) != 0;
                    t.transform.rotation = Quaternion.Euler(0f, cevir ? 180f : 0f, 0f) * t.transform.rotation;
                    foreach (Renderer r in t.GetComponentsInChildren<Renderer>(true))
                    {
                        r.sharedMaterial = mat;
                        r.shadowCastingMode = ShadowCastingMode.Off;
                        r.receiveShadows = true;
                    }
                }
            }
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

        public static void DekorKur()
        {
            var dekor = new GameObject("Katman_Dekor").transform;
            var isik = new GameObject("Katman_ZeminIsigi").transform;
            var palet = AssetDatabase.LoadAssetAtPath<Material>(Matlar + "MatSavas06_BitPalet.mat");
            var havuzMat = AssetDatabase.LoadAssetAtPath<Material>(Matlar + "MatSavas06_ZeminIsikHavuzu.mat");
            var merkezMat = AssetDatabase.LoadAssetAtPath<Material>(Matlar + "MatSavas06_ZeminIsikMerkez.mat");
            var saksi = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Saksi.fbx");
            var sandik = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Sandik.fbx");
            var fener = AssetDatabase.LoadAssetAtPath<GameObject>(Modeller + "Lamba.fbx");
            SektorHaritasi h = SektorHaritasi.FideTezgahi();

            // Oynanış engelleri: geniş ama alçak saksı, arkasındaki Mira görünür kalsın.
            for (int i = 0; i < h.Engeller.Length; i++)
            {
                ArenaEngeli e = h.Engeller[i];
                float s = e.YariGenislik / 0.66f;
                GameObject go = Koy(saksi, dekor, $"Saksi_{i}", new Vector2(e.Merkez.X, e.Merkez.Y), (i * 47f) % 360f, s, palet);
                Vector3 o = go.transform.localScale;
                go.transform.localScale = new Vector3(o.x, o.y, Mathf.Min(o.z, 1.1f));
                Kapsul(go, Sinirlar(go), e.YariGenislik);
            }

            KenarKur(h, dekor, isik, saksi, sandik, fener, palet, havuzMat, merkezMat);

            for (int i = 0; i < IsikliFenerler.Length; i++)
            {
                FenerKoy(fener, dekor, isik, $"Lamba_{i}", IsikliFenerler[i], i * 35f, 1.55f, palet, havuzMat, merkezMat);
                var lambaIsik = new GameObject($"LambaIsik_{i}");
                lambaIsik.transform.SetParent(isik, false);
                lambaIsik.transform.position = new Vector3(IsikliFenerler[i].x, 1.9f, IsikliFenerler[i].y);
                Light nokta = lambaIsik.AddComponent<Light>();
                nokta.type = LightType.Point;
                nokta.color = new Color32(0xFF, 0xC4, 0x5A, 0xFF);
                nokta.intensity = 1.65f;
                nokta.range = 7f;
                nokta.shadows = LightShadows.None;
            }
        }

        // Sınırın hemen dışında saksı sırası; girişlerde boşluk kalır ve yanında fener yanar.
        private static void KenarKur(SektorHaritasi h, Transform dekor, Transform isik, GameObject saksi, GameObject sandik, GameObject fener,
            Material palet, Material havuzMat, Material merkezMat)
        {
            const float Aralik = 2.3f, GirisYari = 1.7f;
            float x = h.YariGenislik + KenarPayi, z = h.YariDerinlik + KenarPayi;
            var noktalar = new List<Vector2>();
            int nx = Mathf.RoundToInt(2f * x / Aralik), nz = Mathf.RoundToInt(2f * z / Aralik);
            for (int i = 0; i < nx; i++) { float t = Mathf.Lerp(-x, x, i / (float)nx); noktalar.Add(new Vector2(t, z)); noktalar.Add(new Vector2(-t, -z)); }
            for (int i = 0; i < nz; i++) { float t = Mathf.Lerp(-z, z, i / (float)nz); noktalar.Add(new Vector2(-x, t)); noktalar.Add(new Vector2(x, -t)); }

            int n = 0;
            foreach (Vector2 p in noktalar)
            {
                bool bos = false;
                foreach (SimVektor2 g in h.Girisler) bos |= Vector2.Distance(p, KenaraTasi(g, x, z)) < GirisYari;
                foreach (Vector2 f in IsikliFenerler) bos |= Vector2.Distance(p, f) < 1.2f;
                if (bos) continue;
                n++;
                bool kutu = n % 7 == 3;
                float kay = (n % 3) * 0.22f;
                Vector2 disari = Mathf.Abs(p.x) >= x - 0.01f ? new Vector2(Mathf.Sign(p.x), 0f) : new Vector2(0f, Mathf.Sign(p.y));
                Koy(kutu ? sandik : saksi, dekor, $"Kenar_{n}", p + disari * kay, (n * 67f) % 360f, 1.0f + (n % 4) * 0.13f, palet);
            }

            for (int i = 0; i < h.Girisler.Length; i++)
            {
                Vector2 g = KenaraTasi(h.Girisler[i], x, z);
                bool yan = Mathf.Abs(g.x) >= x - 0.01f;
                Vector2 yer = g + (yan ? new Vector2(Mathf.Sign(g.x) * 0.5f, 1.45f) : new Vector2(1.45f, Mathf.Sign(g.y) * 0.5f));
                FenerKoy(fener, dekor, isik, $"GirisLamba_{i}", yer, i * 41f, 1.2f, palet, havuzMat, merkezMat);
            }
        }

        private static Vector2 KenaraTasi(SimVektor2 g, float x, float z)
        {
            bool yan = x - Mathf.Abs(g.X) < z - Mathf.Abs(g.Y);
            return yan ? new Vector2(Mathf.Sign(g.X) * x, g.Y) : new Vector2(g.X, Mathf.Sign(g.Y) * z);
        }

        private static void FenerKoy(GameObject fener, Transform dekor, Transform isik, string ad, Vector2 p, float donus, float olcek,
            Material palet, Material havuzMat, Material merkezMat)
        {
            Koy(fener, dekor, ad, p, donus, olcek, palet);
            var yer = new Vector3(p.x, 0f, p.y);
            Havuz(isik, "Havuz_" + ad, yer + Vector3.up * 0.016f, 7.4f, havuzMat);
            Havuz(isik, "Merkez_" + ad, yer + Vector3.up * 0.019f, 3.2f, merkezMat);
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

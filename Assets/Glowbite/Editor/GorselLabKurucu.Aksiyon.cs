using System;
using System.Collections.Generic;
using System.Linq;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Glowbite.EditorAraclari
{
    // Aksiyon paketi: Dikenli (Kazıcı gövdesinden), Karanlık Güve ve Pirinç Fener Ruhu. Işık eklemez (menü 21).
    public static partial class GorselLabKurucu
    {
        private const string RuhAdi = "FenerRuhu";

        [MenuItem("Glowbite/OrmanGecidi/21 Dikenli, Guve ve Fener Ruhunu kur ve bagla")]
        public static void AksiyonKur()
        {
            var oyun = Tek<Savas3DOyunKontrolcu>();
            if (oyun == null || !oyun.gameObject.scene.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");
            Scene sahne = oyun.gameObject.scene;
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanAksiyon.asset");
            Mesh diken = Ekle(DikenMesh(), "Dikenler"), guve = Ekle(GuveMesh(), "KaranlikGuve");
            Mesh Ekle(Mesh m, string ad)
            {
                m.name = ad;
                AssetDatabase.AddObjectToAsset(m, kap);
                return m;
            }
            EditorUtility.SetDirty(kap);
            AssetDatabase.SaveAssetIfDirty(kap);
            Yaz(Tek<ModelYuvalari>(), ("dikenliPrefab", DikenliPrefab(diken)), ("guvePrefab", GuvePrefab(guve)));

            foreach (GameObject eski in sahne.GetRootGameObjects().Where(g => g.name == RuhAdi).ToList()) Object.DestroyImmediate(eski);
            var pirpir = Tek<Pirpir3DKontrolcu>();
            var ruh = new GameObject(RuhAdi, typeof(MeshFilter), typeof(MeshRenderer)).AddComponent<FenerRuhuGorunumu>();
            SceneManager.MoveGameObjectToScene(ruh.gameObject, sahne);
            ruh.transform.position = pirpir.transform.position + new Vector3(0.8f, 1.9f, 0f);
            var cizer = ruh.GetComponent<MeshRenderer>();
            cizer.sharedMaterial = RuhPirinci();
            cizer.shadowCastingMode = ShadowCastingMode.Off;
            Renderer eskiGovde = pirpir.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r => r.name == "Pirpir");
            eskiGovde.enabled = false;
            Yaz(ruh, ("takip", pirpir.transform), ("eskiGovde", eskiGovde));
            Yaz(pirpir, ("ruh", ruh));
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor($"ORMAN aksiyon: diken {Ucgen(diken)}, guve {Ucgen(guve)} ucgen, ruh bagli");
        }

        private static Material RuhPirinci()
        {
            var kaynak = AssetDatabase.FindAssets("Lab_FenerPirinc t:Material").Select(AssetDatabase.GUIDToAssetPath).Select(AssetDatabase.LoadAssetAtPath<Material>).First(m => m.name == "Lab_FenerPirinc");
            Material m = OrmanMat("RuhPirinc", kaynak.shader.name, x => x.CopyPropertiesFromMaterial(kaynak));
            // Koyu pirinç: altın çekirdeğin önünde halka silueti okunur.
            foreach (string ad in new[] { "_BaseColor", "_YanRenk" })
                if (m.HasColor(ad)) { Color c = m.GetColor(ad) * 0.62f; c.a = 1f; m.SetColor(ad, c); }
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssetIfDirty(m);
            return m;
        }

        // ---------------------------------------------------------------- Dikenli

        /// <summary>Sırtta geriye yatık dört kenarlı dikenler: Kazıcı gövdesini uzaktan ayıran siluet.</summary>
        private static Mesh DikenMesh()
        {
            var v = new List<Vector3>();
            void Diken(Vector3 taban, Vector3 yon, float boy, float r)
            {
                yon.Normalize();
                Vector3 x = Vector3.Cross(yon, Vector3.forward).normalized, z = Vector3.Cross(x, yon).normalized, tepe = taban + yon * boy;
                for (int i = 0; i < 4; i++)
                {
                    float a = i * Mathf.PI * 0.5f, b = (i + 1) * Mathf.PI * 0.5f;
                    Vector3 p = taban + (x * Mathf.Cos(a) + z * Mathf.Sin(a)) * r, q = taban + (x * Mathf.Cos(b) + z * Mathf.Sin(b)) * r;
                    // Sarım dışa bakar.
                    if (Vector3.Dot(Vector3.Cross(tepe - p, q - p), (p + q) * 0.5f - taban) > 0f) { v.Add(p); v.Add(tepe); v.Add(q); }
                    else { v.Add(p); v.Add(q); v.Add(tepe); }
                }
            }
            Diken(new Vector3(0f, 0.27f, 0.16f), new Vector3(0f, 1f, -0.10f), 0.24f, 0.052f);
            Diken(new Vector3(0f, 0.29f, -0.04f), new Vector3(0f, 1f, -0.35f), 0.32f, 0.060f);
            Diken(new Vector3(0f, 0.25f, -0.26f), new Vector3(0f, 1f, -0.75f), 0.28f, 0.052f);
            foreach (float y in new[] { 1f, -1f })
            {
                Diken(new Vector3(0.13f * y, 0.23f, 0.10f), new Vector3(0.75f * y, 1f, -0.05f), 0.24f, 0.046f);
                Diken(new Vector3(0.16f * y, 0.22f, -0.10f), new Vector3(0.95f * y, 1f, -0.35f), 0.28f, 0.050f);
                Diken(new Vector3(0.12f * y, 0.19f, -0.29f), new Vector3(0.85f * y, 0.9f, -0.95f), 0.23f, 0.042f);
            }
            return YuzluMesh(v, null);
        }

        private static GameObject DikenliPrefab(Mesh diken)
        {
            var kaynakMat = AssetDatabase.LoadAssetAtPath<Material>(OrmanKok + "Materials/Orman_Kitin_Kazici.mat");
            Material govde = OrmanMat("Kitin_Dikenli", kaynakMat.shader.name, m =>
            {
                m.CopyPropertiesFromMaterial(kaynakMat);
                m.SetColor("_KoyuRenk", Renk(0.075f, 0.020f, 0.028f));
                m.SetColor("_BaseColor", Renk(0.265f, 0.062f, 0.050f));
                m.SetColor("_KenarRenk", Renk(1.00f, 0.36f, 0.10f));
                m.SetFloat("_KenarGuc", 1.05f);
                m.SetColor("_DamarRenk", Renk(1.60f, 0.52f, 0.10f));
                m.SetColor("_GozRenk", Renk(2.00f, 0.80f, 0.14f));
                m.SetColor("_EmissionColor", Renk(2.00f, 0.80f, 0.14f));
                m.SetColor("_UyariRenk", Renk(1.20f, 0.10f, 0.04f));
                m.SetFloat("_LosTaban", 0.16f);
            });
            Material sivri = OrmanMat("DikenliDiken", "Glowbite/GorselLabKitin", m =>
            {
                m.SetColor("_KoyuRenk", Renk(0.20f, 0.045f, 0.030f));
                m.SetColor("_BaseColor", Renk(0.78f, 0.26f, 0.08f));
                m.SetColor("_KenarRenk", Renk(1.20f, 0.56f, 0.16f));
                m.SetColor("_UyariRenk", Renk(1.50f, 0.24f, 0.06f));
                m.SetFloat("_KenarGuc", 1.2f);
                m.SetFloat("_DokuPay", 0f);
                m.SetFloat("_LosTaban", 0.30f);
                m.SetFloat("_Smoothness", 0.35f);
            });
            AssetDatabase.SaveAssetIfDirty(govde);
            AssetDatabase.SaveAssetIfDirty(sivri);
            var kok = (GameObject)Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(OrmanKok + "Prefabs/PF_Kazici_Orman.prefab"));
            try
            {
                kok.name = "PF_Dikenli_Orman";
                kok.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var k = kok.GetComponent<Dusman3DKontrolcu>();
                foreach (Renderer r in kok.GetComponentsInChildren<Renderer>(true))
                    if (r.sharedMaterials.Contains(kaynakMat)) r.sharedMaterials = r.sharedMaterials.Select(m => m == kaynakMat ? govde : m).ToArray();
                GameObject d = Parca(kok.transform, "Dikenler", diken, sivri, Vector3.zero, Quaternion.identity, Vector3.one, false);
                if (k.animator != null && k.animator.transform != kok.transform) d.transform.SetParent(k.animator.transform, true);
                k.rendererlar = (k.rendererlar ?? Array.Empty<Renderer>()).Append(d.GetComponent<MeshRenderer>()).ToArray();
                k.temelOlcek = kok.transform.localScale;
                return PrefabUtility.SaveAsPrefabAsset(kok, OrmanKok + "Prefabs/PF_Dikenli_Orman.prefab");
            }
            finally { Object.DestroyImmediate(kok); }
        }

        // ---------------------------------------------------------------- Karanlık Güve

        /// <summary>Geniş üst kanat, kuyruklu alt kanat, tombul gövde ve iki anten: yukarıdan bakınca güve diye okunan sade siluet.</summary>
        private static Mesh GuveMesh()
        {
            var v = new List<Vector3>();
            void Yuz(Vector3 a, Vector3 b, Vector3 c) { v.Add(a); v.Add(b); v.Add(c); }
            var kesit = new[] { (0.40f, 0.015f, 0.02f), (0.30f, 0.090f, 0.03f), (0.17f, 0.075f, 0.02f), (0.02f, 0.115f, 0.02f), (-0.26f, 0.090f, 0f), (-0.52f, 0.010f, -0.02f) };
            const int kenar = 6;
            Vector3 K(int s, int i)
            {
                float a = (i % kenar + 0.5f) * Mathf.PI * 2f / kenar;
                return new Vector3(Mathf.Sin(a) * kesit[s].Item2, kesit[s].Item3 + Mathf.Cos(a) * kesit[s].Item2, kesit[s].Item1);
            }
            for (int s = 0; s < kesit.Length - 1; s++)
                for (int i = 0; i < kenar; i++)
                {
                    Yuz(K(s, i), K(s + 1, i + 1), K(s + 1, i));
                    Yuz(K(s, i), K(s, i + 1), K(s + 1, i + 1));
                }
            foreach (float y in new[] { 1f, -1f })
            {
                Vector3 P(float x, float h, float z) => new Vector3(x * y, h, z);
                // Kanat çırparken altı da görünür: iki yüz çizilir.
                void Zar(Vector3 a, Vector3 b, Vector3 c)
                {
                    Vector3 alt = Vector3.down * 0.012f;
                    if (y > 0f) { Yuz(a, b, c); Yuz(a + alt, c + alt, b + alt); }
                    else { Yuz(a, c, b); Yuz(a + alt, b + alt, c + alt); }
                }
                Vector3 on = P(0.08f, 0.05f, 0.24f), orta = P(0.08f, 0.04f, 0.00f), arka = P(0.07f, 0.03f, -0.20f);
                // Üst kanat: öne kavisli sivri uç, dişli dış kenar.
                Vector3 b1 = P(0.50f, 0.09f, 0.52f), uc = P(1.00f, 0.05f, 0.50f), d1 = P(0.88f, 0.03f, 0.22f), d2 = P(0.92f, 0.02f, 0.02f), d3 = P(0.62f, 0.03f, -0.06f), merkez = P(0.50f, 0.055f, 0.20f);
                Zar(on, b1, merkez); Zar(b1, uc, d1); Zar(b1, d1, merkez); Zar(d1, d2, merkez); Zar(d2, d3, merkez); Zar(d3, orta, merkez); Zar(orta, on, merkez);
                // Alt kanat: aşağı uzayan tek kuyruk.
                Vector3 e1 = P(0.66f, 0.015f, -0.22f), e2 = P(0.44f, 0f, -0.42f), kuyruk = P(0.52f, -0.02f, -0.78f), e3 = P(0.26f, 0f, -0.46f);
                Zar(orta, d3, e1); Zar(orta, e1, e2); Zar(orta, e2, e3); Zar(orta, e3, arka); Zar(e2, kuyruk, e3);
                // Anten.
                Zar(P(0.035f, 0.08f, 0.35f), P(0.24f, 0.15f, 0.66f), P(0.065f, 0.08f, 0.32f));
            }
            return YuzluMesh(v, null);
        }

        private static GameObject GuvePrefab(Mesh mesh)
        {
            Material mat = OrmanMat("Guve", "Glowbite/GorselLabKitin", m =>
            {
                m.SetColor("_KoyuRenk", Renk(0.13f, 0.045f, 0.19f));
                m.SetColor("_BaseColor", Renk(0.34f, 0.13f, 0.44f));
                m.SetColor("_KenarRenk", Renk(0.95f, 0.36f, 1.00f));
                m.SetColor("_UyariRenk", Renk(1.60f, 0.18f, 0.40f));
                m.SetFloat("_KenarGuc", 1.2f);
                m.SetFloat("_DokuPay", 0f);
                m.SetFloat("_LosTaban", 0.36f);
                m.SetFloat("_Smoothness", 0.22f);
            });
            AssetDatabase.SaveAssetIfDirty(mat);
            var kok = new GameObject("PF_KaranlikGuve_Orman");
            try
            {
                GameObject govde = Parca(kok.transform, "Govde", mesh, mat, new Vector3(0f, 1.05f, 0f), Quaternion.identity, Vector3.one);
                var bit = AssetDatabase.LoadAssetAtPath<GameObject>(OrmanKok + "Prefabs/PF_Bit_Orman.prefab").GetComponent<Dusman3DKontrolcu>();
                GameObject golge = Object.Instantiate(bit.temasGolgesi.gameObject, kok.transform);
                golge.name = bit.temasGolgesi.name;
                golge.transform.localScale = Vector3.Scale(bit.temasGolgesi.lossyScale, new Vector3(0.9f, 1f, 0.7f));
                var k = kok.AddComponent<Dusman3DKontrolcu>();
                kok.transform.localScale = Vector3.one * 0.95f;
                k.rendererlar = new Renderer[] { govde.GetComponent<MeshRenderer>() };
                k.temasGolgesi = golge.transform;
                k.damarli = true;
                k.kabukTepe = 1.45f;
                k.kabukYaricap = 0.34f;
                k.temelOlcek = kok.transform.localScale;
                Yaz(kok.AddComponent<KaranlikGuveGorunumu>(), ("govde", govde.GetComponent<MeshFilter>()));
                return PrefabUtility.SaveAsPrefabAsset(kok, OrmanKok + "Prefabs/PF_KaranlikGuve_Orman.prefab");
            }
            finally { Object.DestroyImmediate(kok); }
        }
    }
}

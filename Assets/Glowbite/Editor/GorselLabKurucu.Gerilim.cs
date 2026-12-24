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
    // Faz 3A: Gece Avcısı gövdesi ve iklim geçişi bağları. Işık veya çevre mesh'i eklemez (menü 19).
    public static partial class GorselLabKurucu
    {
        private const string IklimKoku = "OrmanIklimi";

        [MenuItem("Glowbite/OrmanGecidi/19 Gece Avcisi ve iklimi kur ve bagla")]
        public static void GerilimKur()
        {
            var oyun = Tek<Savas3DOyunKontrolcu>();
            if (oyun == null || !oyun.gameObject.scene.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");
            Scene sahne = oyun.gameObject.scene;
            GameObject avci = AvciPrefab();
            Yaz(Tek<ModelYuvalari>(), ("avciPrefab", avci));

            foreach (GameObject eski in sahne.GetRootGameObjects().Where(g => g.name == IklimKoku).ToList()) Object.DestroyImmediate(eski);
            var iklim = new GameObject(IklimKoku).AddComponent<OrmanIklimi>();
            SceneManager.MoveGameObjectToScene(iklim.gameObject, sahne);
            Light ay = RenderSettings.sun;
            ParticleSystem spor = Tek<AtmosferAkisi>().GetComponentsInChildren<ParticleSystem>(true).First(p => p.name == "Sporlar");
            if (ay == null || ay.type != LightType.Directional) throw new InvalidOperationException("Ay isigi yok");
            Yaz(iklim, ("takip", Tek<Mira3DKontrolcu>().transform), ("ay", ay), ("kamera", Tek<AksiyonKamerasi3D>().GetComponent<Camera>()), ("derinlik", Tek<GorselLabSahne>()), ("sporlar", spor));
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor($"ORMAN gerilim: avci {Ucgen(avci.GetComponentInChildren<GeceAvcisiGorunumu>().GetComponentsInChildren<MeshFilter>().First(f => f.name == "Govde").sharedMesh)} ucgen, iklim bagli");
        }

        /// <summary>Kavisli, dişli kenarlı iki geniş kanat ve sivri gövde: yukarıdan bakınca tek hamlede okunan gece kuşu silüeti.</summary>
        private static Mesh AvciMesh()
        {
            var v = new List<Vector3>();
            void Yuz(Vector3 a, Vector3 b, Vector3 c) { v.Add(a); v.Add(b); v.Add(c); }
            // Gövde: burundan kuyruğa altıgen kesitler.
            var kesit = new[] { (0.98f, 0.02f, 0.06f), (0.74f, 0.15f, 0.10f), (0.42f, 0.24f, 0.07f), (0.02f, 0.25f, 0.04f), (-0.42f, 0.16f, 0.02f), (-1.18f, 0.015f, 0.05f) };
            const int kenar = 6;
            Vector3 K(int s, int i)
            {
                float a = (i % kenar + 0.5f) * Mathf.PI * 2f / kenar;
                return new Vector3(Mathf.Sin(a) * kesit[s].Item2, kesit[s].Item3 + Mathf.Cos(a) * kesit[s].Item2 * 0.85f, kesit[s].Item1);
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
                // İki yüz de çizilir: kanat çırparken altı görünür.
                void Zar(Vector3 a, Vector3 b, Vector3 c)
                {
                    Vector3 alt = Vector3.down * 0.015f;
                    if (y > 0f) { Yuz(a, b, c); Yuz(a + alt, c + alt, b + alt); }
                    else { Yuz(a, c, b); Yuz(a + alt, b + alt, c + alt); }
                }
                Vector3 kokOn = P(0.14f, 0.12f, 0.50f), kokArka = P(0.12f, 0.06f, -0.46f), bilek = P(0.80f, 0.30f, 0.86f), dirsek = P(1.34f, 0.26f, 0.68f), uc = P(1.92f, 0.12f, 0.02f),
                    g1 = P(1.40f, 0.12f, -0.14f), d1 = P(1.30f, 0.02f, -0.82f), g2 = P(0.86f, 0.12f, -0.34f), d2 = P(0.62f, 0.00f, -1.08f), g3 = P(0.34f, 0.10f, -0.52f);
                Zar(kokOn, bilek, g2); Zar(kokOn, g2, g3); Zar(kokOn, g3, kokArka);
                Zar(bilek, g1, g2); Zar(bilek, dirsek, g1); Zar(dirsek, uc, g1);
                Zar(g1, d1, g2); Zar(g2, d2, g3);
                // Ön kenardaki kemik: silüete kalınlık ve ışık yakalayan bir sırt verir.
                Vector3[] kemik = { kokOn, bilek, dirsek, uc };
                float[] kalin = { 0.075f, 0.065f, 0.045f, 0.006f };
                for (int i = 0; i < 3; i++)
                    for (int k = 0; k < 3; k++)
                    {
                        Vector3 Halka(int n, int q)
                        {
                            float a = q % 3 * Mathf.PI * 2f / 3f;
                            return kemik[n] + new Vector3(0f, Mathf.Cos(a), Mathf.Sin(a)) * kalin[n];
                        }
                        Vector3 a0 = Halka(i, k), a1 = Halka(i, k + 1), b0 = Halka(i + 1, k), b1 = Halka(i + 1, k + 1);
                        if (y > 0f) { Yuz(a0, b1, b0); Yuz(a0, a1, b1); }
                        else { Yuz(a0, b0, b1); Yuz(a0, b1, a1); }
                    }
                // Geriye kıvrık boynuz.
                Vector3 bo = P(0.09f, 0.20f, 0.70f), bi = P(0.02f, 0.21f, 0.62f), ba = P(0.13f, 0.17f, 0.56f), bu = P(0.30f, 0.56f, 0.40f);
                if (y > 0f) { Yuz(bo, bi, bu); Yuz(bi, ba, bu); Yuz(ba, bo, bu); }
                else { Yuz(bo, bu, bi); Yuz(bi, bu, ba); Yuz(ba, bu, bo); }
            }
            return YuzluMesh(v, null);
        }

        private static GameObject AvciPrefab()
        {
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanAvci.asset");
            Mesh mesh = AvciMesh();
            mesh.name = "GeceAvcisi";
            AssetDatabase.AddObjectToAsset(mesh, kap);
            EditorUtility.SetDirty(kap);
            Material mat = OrmanMat("Avci", "Glowbite/GorselLabKitin", m =>
            {
                m.SetColor("_KoyuRenk", Renk(0.10f, 0.05f, 0.20f));
                m.SetColor("_BaseColor", Renk(0.23f, 0.12f, 0.40f));
                m.SetColor("_KenarRenk", Renk(0.60f, 0.32f, 1.00f));
                m.SetColor("_UyariRenk", Renk(1.60f, 0.16f, 0.42f));
                m.SetFloat("_KenarGuc", 1.2f);
                m.SetFloat("_DokuPay", 0f);
                m.SetFloat("_LosTaban", 0.34f);
                m.SetFloat("_Smoothness", 0.28f);
            });
            var kok = new GameObject("PF_GeceAvcisi_Orman");
            try
            {
                var govde = Parca(kok.transform, "Govde", mesh, mat, new Vector3(0f, 1.25f, 0f), Quaternion.identity, Vector3.one);
                // Temas gölgesi öteki böceklerle aynı disktir: havuz hepsini tek mesh'te çizer.
                var bit = AssetDatabase.LoadAssetAtPath<GameObject>(OrmanKok + "Prefabs/PF_Bit_Orman.prefab").GetComponent<Dusman3DKontrolcu>();
                var golge = Object.Instantiate(bit.temasGolgesi.gameObject, kok.transform);
                golge.name = bit.temasGolgesi.name;
                golge.transform.localScale = Vector3.Scale(bit.temasGolgesi.lossyScale, new Vector3(1.7f, 1f, 1.7f));
                var k = kok.AddComponent<Dusman3DKontrolcu>();
                kok.transform.localScale = Vector3.one * 0.86f;
                k.rendererlar = new Renderer[] { govde.GetComponent<MeshRenderer>() };
                k.temasGolgesi = golge.transform;
                k.damarli = true;
                k.kabukTepe = 1.6f;
                k.kabukYaricap = 0.45f;
                k.temelOlcek = kok.transform.localScale;
                Yaz(kok.AddComponent<GeceAvcisiGorunumu>(), ("govde", govde.GetComponent<MeshFilter>()));
                AssetDatabase.SaveAssetIfDirty(mat);
                AssetDatabase.SaveAssetIfDirty(kap);
                return PrefabUtility.SaveAsPrefabAsset(kok, OrmanKok + "Prefabs/PF_GeceAvcisi_Orman.prefab");
            }
            finally { Object.DestroyImmediate(kok); }
        }
    }
}

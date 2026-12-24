using System;
using System.Collections.Generic;
using System.Linq;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Glowbite.EditorAraclari
{
    // Faz 1 "Gizlen ve Uyan": saklanma çalıları ve Orman Geçidi'nin menü/build bağlantısı.
    public static partial class GorselLabKurucu
    {
        private const string CaliKoku = "SaklanmaCalilari", MenuSahnesi = "Assets/Glowbite/Scenes/AnaMenu.unity";

        /// <summary>
        /// Simülasyondaki her çalı noktasına KayKit çalı kümesi kurar: ortası boş, önü alçak; çömelen kahraman içinde kalır.
        /// Yalnız kendi kökünü yeniler, sahnenin kalanına dokunmaz.
        /// </summary>
        [MenuItem("Glowbite/OrmanGecidi/12 Saklanma Calilarini kur ve bagla")]
        public static void CaliKur()
        {
            var oyun = Tek<Savas3DOyunKontrolcu>();
            if (oyun == null || !oyun.gameObject.scene.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");
            Scene sahne = oyun.gameObject.scene;
            foreach (GameObject eski in sahne.GetRootGameObjects().Where(g => g.name == CaliKoku).ToList()) Object.DestroyImmediate(eski);

            // Dekor çalısından bir ton canlı ve kenarı ay ışıklı: saklanılan çalı halka olmadan seçilir.
            Material kaynak = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/GorselLab/Materials/Lab_Cali.mat");
            Material cali = OrmanMat("SaklanmaCali", kaynak.shader.name, m =>
            {
                m.CopyPropertiesFromMaterial(kaynak);
                m.SetColor("_BaseColor", Renk(0.15f, 0.44f, 0.22f));
                m.SetColor("_YanRenk", Renk(0.06f, 0.24f, 0.15f));
                m.SetColor("_KenarRenk", Renk(0.42f, 0.86f, 0.56f));
                m.SetFloat("_KenarGuc", 0.42f);
                m.SetFloat("_LosTaban", 0.13f);
            });
            Material ot = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/GorselLab/Materials/Lab_Egrelti.mat");

            _ot = new System.Random(47);
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanCalilar.asset");
            var kok = new GameObject(CaliKoku);
            SceneManager.MoveGameObjectToScene(kok, sahne);
            SimVektor2[] yerler = SektorHaritasi.OrmanGecidi().Calilar;
            var kumeler = new Transform[yerler.Length];
            // Mobil bütçe: ailenin 132–168 üçgenlik modelleri; küme başına en çok ~1700 üçgen.
            string[] otlar = { "Grass_1_A_Color1", "Grass_1_B_Color1" };
            for (int i = 0; i < yerler.Length; i++)
            {
                Transform kume = Grup("Cali_" + (i + 1), kok.transform);
                float don = Ot(-18f, 18f);
                Vector3 Cevre(float aci, float uzak) => Quaternion.Euler(0f, aci + don, 0f) * Vector3.forward * uzak;
                Koy(kume, Orman + "Bush_1_D_Color1", Cevre(-62f, 0.82f), Ot(0f, 360f), new Vector3(0.72f, 1.05f, 0.72f), cali);
                Koy(kume, Orman + "Bush_1_D_Color1", Cevre(8f, 0.88f), Ot(0f, 360f), new Vector3(0.88f, 1.32f, 0.88f), cali);
                Koy(kume, Orman + "Bush_1_C_Color1", Cevre(60f, 0.92f), Ot(0f, 360f), new Vector3(0.90f, 1.10f, 0.90f), cali);
                Koy(kume, Orman + "Bush_1_D_Color1", Cevre(112f, 0.82f), Ot(0f, 360f), new Vector3(0.78f, 1.10f, 0.78f), cali);
                // Kameraya bakan yüz alçaktır: silüet yaprakların üstünden seçilir.
                Koy(kume, Orman + "Bush_1_D_Color1", Cevre(205f, 0.80f), Ot(0f, 360f), new Vector3(0.80f, 0.70f, 0.80f), cali);
                Koy(kume, Orman + "Bush_1_C_Color1", Cevre(252f, 0.90f), Ot(0f, 360f), new Vector3(0.86f, 0.80f, 0.86f), cali);
                for (int k = 0; k < 5; k++)
                    Koy(kume, Orman + otlar[_ot.Next(otlar.Length)], Cevre(120f + k * 46f, Ot(0.95f, 1.2f)), Ot(0f, 360f), Vector3.one * Ot(0.9f, 1.3f), ot, false);
                Birlestir(kume, kap);
                kume.position = new Vector3(yerler[i].X, (yerler[i].Y < OrtaZ ? 0f : Teras) - 0.04f, yerler[i].Y);
                kumeler[i] = kume;
            }
            EditorUtility.SetDirty(kap);

            var g = kok.AddComponent<SaklanmaCalisiGorunumu>();
            var so = new SerializedObject(g);
            SerializedProperty dizi = so.FindProperty("kumeler");
            dizi.arraySize = kumeler.Length;
            for (int i = 0; i < kumeler.Length; i++) dizi.GetArrayElementAtIndex(i).objectReferenceValue = kumeler[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            Yaz(oyun, ("calilar", g));

            AssetDatabase.SaveAssetIfDirty(kap);
            AssetDatabase.SaveAssetIfDirty(cali);
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor($"ORMAN: {kumeler.Length} saklanma calisi, {kok.GetComponentsInChildren<MeshFilter>().Sum(f => Ucgen(f.sharedMesh))} ucgen, {kok.GetComponentsInChildren<Renderer>().Length} cizici");
        }

        // Kümenin parçaları materyal başına tek mesh olur.
        private static void Birlestir(Transform kume, GorselLabMeshler kap)
        {
            var eski = new List<GameObject>();
            foreach (Transform c in kume) eski.Add(c.gameObject);
            foreach (var grup in kume.GetComponentsInChildren<MeshRenderer>().GroupBy(r => r.sharedMaterial).ToList())
            {
                var parca = new List<CombineInstance>();
                foreach (MeshRenderer r in grup)
                {
                    Mesh m = r.GetComponent<MeshFilter>().sharedMesh;
                    for (int s = 0; s < m.subMeshCount; s++) parca.Add(new CombineInstance { mesh = m, subMeshIndex = s, transform = kume.worldToLocalMatrix * r.transform.localToWorldMatrix });
                }
                var birlesik = new Mesh { name = kume.name + "_" + grup.Key.name };
                birlesik.CombineMeshes(parca.ToArray(), true, true);
                birlesik.UploadMeshData(false);
                AssetDatabase.AddObjectToAsset(birlesik, kap);
                var go = new GameObject(grup.Key.name, typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(kume, false);
                go.GetComponent<MeshFilter>().sharedMesh = birlesik;
                var cizici = go.GetComponent<MeshRenderer>();
                cizici.sharedMaterial = grup.Key;
                cizici.shadowCastingMode = grup.Key.name == "Lab_Egrelti" ? ShadowCastingMode.Off : ShadowCastingMode.On;
            }
            foreach (GameObject go in eski) Object.DestroyImmediate(go);
        }

        /// <summary>
        /// İstasyon paneline Orman Geçidi durağını ekler ve sahneyi build listesine yazar. Var olan kartlar yalnız
        /// sıkıştırılır (ArayuzPanelKurucu.IstasyonAdimi ile aynı ölçü); tekrar çalışınca bir şey değişmez.
        /// </summary>
        [MenuItem("Glowbite/OrmanGecidi/13 Menuye ve build listesine bagla")]
        public static void MenuBagla()
        {
            List<EditorBuildSettingsScene> liste = EditorBuildSettings.scenes.ToList();
            if (!liste.Any(s => s.path == OrmanSahne))
            {
                liste.Add(new EditorBuildSettingsScene(OrmanSahne, true));
                EditorBuildSettings.scenes = liste.ToArray();
            }

            Scene sahne = EditorSceneManager.OpenScene(MenuSahnesi, OpenSceneMode.Single);
            const float eskiAdim = 288f, adim = 222f, ust = 152f, pay = (eskiAdim - adim) * 0.5f;
            Transform ornek = Resources.FindObjectsOfTypeAll<RectTransform>().First(t => t.gameObject.scene == sahne && t.name == "Bolum_R");
            Transform panel = ornek.parent;
            if (panel.Find("Bolum_G") == null)
            {
                foreach (string id in new[] { "R", "A", "I" })
                {
                    var kart = (RectTransform)panel.Find("Bolum_" + id);
                    kart.sizeDelta -= new Vector2(0f, eskiAdim - adim);
                    foreach (RectTransform c in kart)
                    {
                        // Kartın boyunu dolduran çizim katmanları küçülür, içerik yukarı kayar.
                        if (c.rect.height > 200f && c.anchorMin == c.anchorMax) c.sizeDelta -= new Vector2(0f, eskiAdim - adim);
                        else if (c.anchorMin == c.anchorMax) c.anchoredPosition += new Vector2(0f, pay);
                    }
                }
                var son = (RectTransform)panel.Find("Bolum_I");
                GameObject yeni = Object.Instantiate(son.gameObject, panel);
                yeni.name = "Bolum_G";
                yeni.transform.SetSiblingIndex(son.GetSiblingIndex() + 1);
                yeni.transform.Find("IkonKutu/Numara").GetComponent<TMPro.TMP_Text>().text = (Bolumler.Sira("G") + 1).ToString();
                yeni.transform.Find("Baslik").GetComponent<TMPro.TMP_Text>().text = Bolumler.Tumu[Bolumler.Sira("G")].Ad;
            }
            // Pivot ortadadır: yerler her çalışmada baştan yazılır.
            for (int i = 0; i < Bolumler.Tumu.Length; i++)
            {
                var kart = (RectTransform)panel.Find("Bolum_" + Bolumler.Tumu[i].Id);
                kart.anchoredPosition = new Vector2(kart.anchoredPosition.x, -(ust + adim * i + kart.sizeDelta.y * 0.5f));
                var parsomen = (RectTransform)kart.Find("Parsomen");
                parsomen.anchoredPosition = new Vector2(parsomen.anchoredPosition.x, -kart.sizeDelta.y * 0.5f);
            }
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor("ORMAN: menu bagli -> " + string.Join(", ", EditorBuildSettings.scenes.Select(s => s.path)));
        }
    }
}

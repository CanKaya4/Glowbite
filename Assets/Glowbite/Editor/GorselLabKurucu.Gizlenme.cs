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
        /// Simülasyondaki her çalı noktasına KayKit çalı kümesi kurar: uzun ot, eğrelti ve alçak çalı; bel hizasında yayvan, çömelen kahraman içinde kalır.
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
            // Küme tek çizimdir: yaprağın ve otun rengi köşede taşınır, ailenin kenar ışığı ve yüzlü gölgesi ortaktır.
            Material kume_ = AileMat("SaklanmaKume", cali, 0.80f, 1.10f, 0.36f, 0.17f, 0.13f);
            kume_.SetFloat("_Yuzlu", 0.6f);
            Material ot = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/GorselLab/Materials/Lab_Egrelti.mat");

            _ot = new System.Random(47);
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanCalilar.asset");
            var kok = new GameObject(CaliKoku);
            SceneManager.MoveGameObjectToScene(kok, sahne);
            SektorHaritasi harita = SektorHaritasi.OrmanSeferi();
            SimVektor2[] yerler = harita.Calilar;
            _rampalar = harita.Merdivenler.Select(m => m[1]).Distinct().OrderBy(z => z).ToArray();
            var kumeler = new Transform[yerler.Length];
            for (int i = 0; i < yerler.Length; i++)
            {
                Transform kume = Grup("Cali_" + (i + 1), kok.transform);
                float don = Ot(-18f, 18f);
                Vector3 Cevre(float aci, float uzak) => Quaternion.Euler(0f, aci + don, 0f) * Vector3.forward * uzak;
                // Uzun yaprak dışa yatar: çömelen kahramanın çevresinde eğrelti gibi açılır, küre silüeti kalmaz.
                void Yaprak(string model, float aci, float uzak, float yatik, Vector3 olcek, Material m)
                {
                    GameObject go = Koy(kume, Orman + model, Cevre(aci, uzak), Ot(0f, 360f), olcek, m, false);
                    Vector3 disari = Cevre(aci, 1f);
                    go.transform.RotateAround(Cevre(aci, uzak), Vector3.Cross(Vector3.up, disari), yatik);
                }
                // Alçak gövde: yatayda yayvan, boyu eninin ~0,6'sı. Kameraya bakan yüz daha da alçaktır.
                for (int k = 0; k < 6; k++)
                {
                    float aci = k * 60f + Ot(-9f, 9f), arka = Mathf.Cos((aci + don) * Mathf.Deg2Rad), en = Ot(0.92f, 1.12f);
                    Koy(kume, Orman + (k % 2 == 0 ? "Bush_4_B_Color1" : "Bush_3_A_Color1"), Cevre(aci, 0.80f), Ot(0f, 360f),
                        new Vector3(en, en * (k % 2 == 0 ? 0.62f : 0.80f) * (1f + 0.22f * arka), en), cali);
                }
                for (int k = 0; k < 9; k++)
                {
                    float aci = k * 40f + Ot(-10f, 10f), arka = Mathf.Cos((aci + don) * Mathf.Deg2Rad), boy = Ot(0.78f, 0.98f) + 0.14f * arka;
                    Yaprak(k % 3 == 0 ? "Grass_2_B_Color1" : "Grass_1_B_Color1", aci, Ot(0.62f, 0.86f), Ot(24f, 38f), new Vector3(1.75f, boy * (k % 3 == 0 ? 1f : 1.45f), 1.75f), cali);
                }
                for (int k = 0; k < 11; k++)
                    Yaprak(k % 2 == 0 ? "Grass_2_A_Color1" : "Grass_1_A_Color1", k * 33f + Ot(-9f, 9f), Ot(1.02f, 1.2f), Ot(34f, 52f), new Vector3(1.9f, Ot(0.72f, 0.95f), 1.9f), k % 3 == 0 ? cali : ot);
                Birlestir(kume, kap, kume_);
                CaliBuda(kume, kap);
                kume.position = new Vector3(yerler[i].X, SeferKat(yerler[i].Y) - 0.04f, yerler[i].Y);
                kumeler[i] = kume;
            }
            RenkliBosalt();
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
            AssetDatabase.SaveAssetIfDirty(kume_);
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor($"ORMAN: {kumeler.Length} saklanma calisi, {kok.GetComponentsInChildren<MeshFilter>().Sum(f => Ucgen(f.sharedMesh))} ucgen, {kok.GetComponentsInChildren<Renderer>().Length} cizici");
        }

        // Kamera açısı sabittir: kümenin hiçbir yerden görülmeyen arka ve iç yüzleri atılır (hışırtı 7° ile sınırlıdır).
        private static void CaliBuda(Transform kume, GorselLabMeshler kap)
        {
            Quaternion bakis = Quaternion.Euler(KameraEgim, KameraSapma, 0f);
            var kameralar = new List<Vector3>();
            for (float z = -12f; z <= 12f; z += 6f)
                for (float x = -5f; x <= 5f; x += 5f) kameralar.Add(new Vector3(x, 0.3f, z) - bakis * Vector3.forward * KameraUzaklik);
            var parcalar = kume.GetComponentsInChildren<MeshRenderer>().Select(r => (r, m: r.GetComponent<MeshFilter>().sharedMesh)).ToList();
            var eski = parcalar.Select(p => p.m).ToList();
            GorunmeyeniBuda(parcalar, kameralar);
            foreach (var (r, _) in parcalar) AssetDatabase.AddObjectToAsset(r.GetComponent<MeshFilter>().sharedMesh, kap);
            foreach (Mesh m in eski) Object.DestroyImmediate(m, true);
        }

        // Kümenin parçaları materyal başına tek mesh olur.
        private static void Birlestir(Transform kume, GorselLabMeshler kap, Material tek)
        {
            var eski = new List<GameObject>();
            foreach (Transform c in kume) eski.Add(c.gameObject);
            foreach (var grup in kume.GetComponentsInChildren<MeshRenderer>().GroupBy(r => tek).ToList())
            {
                var parca = new List<CombineInstance>();
                foreach (MeshRenderer r in grup)
                {
                    Mesh m = KoseyeYaz(r.GetComponent<MeshFilter>().sharedMesh, r.sharedMaterial);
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
                cizici.shadowCastingMode = ShadowCastingMode.On;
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

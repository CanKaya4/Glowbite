using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Glowbite.Sunum;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Glowbite.EditorAraclari
{
    /// <summary>
    /// İzole vitrin sahnesi <c>GorselLab.unity</c>'yi baştan kurar. Oyun sahnelerini ve oyun varlıklarını değiştirmez:
    /// savaş sahnesinden yalnız HUD kopyalanır (kaydedilmeden kapatılır), materyallerin kopyaları alınır.
    /// </summary>
    public static partial class GorselLabKurucu
    {
        private const string Sahne = "Assets/Glowbite/Scenes/GorselLab.unity";
        private const string Kok = "Assets/Glowbite/GorselLab/";
        private const string Zindan = "Assets/KayKit/DungeonRemastered/fbx(unity)/";
        private const string Orman = "Assets/KayKit/ForestNature/fbx(unity)/";
        private const string SavasSahnesi = "Assets/Glowbite/Scenes/CamSera_Savas.unity";

        private const float Teras = 1.8f, Dip = -1.5f, Karo = 1.5f;
        private const float FenerMenzil = 7.5f, FenerYariAci = 33f;

        private static System.Random _r;
        private static Material _patika, _patikaKirik, _tas, _tasKoyu, _kaya, _cam, _cali, _egrelti, _dip,
            _pirinc, _bakir, _cekirdek, _zerre, _xp, _basamak, _caliKoyu, _fenerPirinc, _cam_isik, _hale, _arkHale, _arkCekirdek, _kivilcim, _huzme, _zeminIsik;
        private static System.Random _ot;
        private static int _caliSira;

        // Alt patikanın omurgası (x, z).
        private static readonly Vector2[] Omurga =
        {
            new Vector2(0.6f, -19f), new Vector2(-0.6f, -13f), new Vector2(-1.3f, -8f),
            new Vector2(0.1f, -4f), new Vector2(1.1f, -1f), new Vector2(0.1f, 2.4f)
        };

        [MenuItem("Glowbite/GorselLab/1 Sahneyi Kur")]
        public static void Kur()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("GORSELLAB: Play modunda kurulmaz."); return; }
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.isDirty && s.path.Length > 0 && s.path != Sahne) { Debug.LogError("GORSELLAB: kaydedilmemis sahne var: " + s.path); return; }
            }

            _r = new System.Random(7);
            _ot = new System.Random(31);
            _caliSira = 0;
            ZeminSifirla();
            Directory.CreateDirectory(Kok + "Materials");
            Directory.CreateDirectory(Kok + "Meshes");
            AssetDatabase.Refresh();

            Scene lab = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Materyaller();

            Transform harita = Grup("Harita", null);
            AltPatika(Grup("AltPatika", harita));
            MerdivenVeTeras(Grup("MerdivenTeras", harita));
            Kemer(Grup("Kemer", harita));
            Ucurum(Grup("Ucurum", harita));
            Orman3B(Grup("Orman", harita));

            var zerreler = new List<Transform>();
            Jenerator(Grup("Jenerator", null), new Vector3(-1.7f, Teras, 9f), zerreler);
            BakirBoru(Grup("BakirHat", null));
            XpKristalleri(Grup("XpKristalleri", null));

            Transform mira = Mira(new Vector3(-0.5f, 0.06f, -5.0f), new Vector3(0.6f, 0.06f, -2.8f));
            Transform hedef = Bocekler(Grup("Bocekler", null), mira);
            Transform fenerUcu = mira.Find("FenerUcu");
            Huzme(mira, fenerUcu.position);
            Aksiyon(Grup("Aksiyon", null), fenerUcu.position, hedef);

            Kamera();
            Isik();
            Hacim();

            var sahne = new GameObject("GorselLabSahne").AddComponent<GorselLabSahne>();
            var so = new SerializedObject(sahne);
            so.FindProperty("fener").objectReferenceValue = fenerUcu;
            so.FindProperty("menzil").floatValue = FenerMenzil;
            so.FindProperty("yariAci").floatValue = FenerYariAci;
            SerializedProperty z = so.FindProperty("zerreler");
            z.arraySize = zerreler.Count;
            for (int i = 0; i < zerreler.Count; i++) z.GetArrayElementAtIndex(i).objectReferenceValue = zerreler[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            sahne.Uygula();

            HudKopyala(lab);

            // Yalnız hiç kıpırdamayan taş, ağaç, boru ve fener parçaları materyal başına tek mesh olur.
            // Böcekler, XP kristalleri ve altın toz oyunda hareket edeceği için ayrı kalır.
            foreach (string ad in new[] { "Harita", "Jenerator", "BakirHat", "Mira" })
                Birlestir(lab.GetRootGameObjects().First(g => g.name == ad).transform);
            ZeminKur(Grup("ZeminIsiklari", null));
            MeshleriKaydet(lab);

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(lab, Sahne);
            KullanilmayanlariSil();
            Debug.Log("GORSELLAB: sahne kuruldu -> " + Sahne);
        }

        // ---------------------------------------------------------------- Materyaller

        private static Color Renk(float r, float g, float b, float a = 1f) => new Color(r, g, b, a);

        private static Material Mat(string ad, string shader, Action<Material> ayar)
        {
            string yol = Kok + "Materials/Lab_" + ad + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            Shader s = Shader.Find(shader);
            if (s == null) throw new InvalidOperationException("Shader yok: " + shader);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); }
            m.shader = s;
            m.enableInstancing = true;
            ayar(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static Material Yuzey(string ad, Texture2D palet, Color ust, Color yan, float puruz = 0.18f, Action<Material> ek = null)
        {
            return Mat(ad, "Glowbite/GorselLabMat", m =>
            {
                m.SetTexture("_BaseMap", palet);
                m.SetColor("_BaseColor", ust);
                m.SetColor("_YanRenk", yan);
                m.SetFloat("_Smoothness", puruz);
                m.SetFloat("_IkinciPay", 0f);
                m.SetFloat("_DokuPay", 0.45f);
                m.SetFloat("_DokuOrta", 0.25f);
                m.SetFloat("_FenerPay", 1f);
                m.SetFloat("_KenarGuc", 0.12f);
                m.SetFloat("_LosTaban", 0.02f);
                m.SetFloat("_DerinUst", -0.1f);
                m.SetFloat("_DerinBoy", 1.5f);
                m.SetFloat("_DerinKoyu", 0.7f);
                m.SetFloat("_Yuzlu", 0f);
                m.SetColor("_EmissionColor", Color.black);
                ek?.Invoke(m);
            });
        }

        private static void Materyaller()
        {
            var zindan = AssetDatabase.LoadAssetAtPath<Texture2D>(Zindan + "dungeon_texture.png");
            if (zindan == null) zindan = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/KayKit/DungeonRemastered/textures/dungeon_texture.png");
            var orman = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/KayKit/ForestNature/Textures/forest_texture.png");
            if (orman == null) orman = AssetDatabase.LoadAssetAtPath<Texture2D>(Orman + "forest_texture.png");
            Texture2D beyaz = Texture2D.whiteTexture;

            _patika = Yuzey("Patika", zindan, Renk(0.235f, 0.262f, 0.292f), Renk(0.095f, 0.105f, 0.125f), 0.3f);
            _patikaKirik = Yuzey("PatikaKoyu", zindan, Renk(0.185f, 0.208f, 0.236f), Renk(0.085f, 0.095f, 0.115f), 0.24f);
            _tas = Yuzey("Tas", zindan, Renk(0.39f, 0.425f, 0.465f), Renk(0.175f, 0.192f, 0.222f), 0.32f, m => m.SetFloat("_KenarGuc", 0.2f));
            _tasKoyu = Yuzey("TasKoyu", zindan, Renk(0.25f, 0.278f, 0.312f), Renk(0.112f, 0.124f, 0.148f), 0.24f);
            _basamak = Yuzey("Basamak", zindan, Renk(0.258f, 0.29f, 0.325f), Renk(0.128f, 0.145f, 0.172f), 0.2f, m => m.SetFloat("_KenarGuc", 0.13f));
            _kaya = Yuzey("Kaya", orman, Renk(0.235f, 0.268f, 0.285f), Renk(0.095f, 0.112f, 0.128f), 0.22f, m => m.SetFloat("_KenarGuc", 0.24f));
            _cam = Yuzey("Cam", orman, Renk(0.105f, 0.315f, 0.145f), Renk(0.042f, 0.165f, 0.088f), 0.15f, m =>
            {
                m.SetFloat("_IkinciPay", 1f);
                m.SetColor("_IkinciRenk", Renk(0.11f, 0.075f, 0.055f));
                m.SetFloat("_KenarGuc", 0.42f);
                m.SetColor("_KenarRenk", Renk(0.20f, 0.52f, 0.30f));
                m.SetFloat("_DerinUst", 0.2f);
                m.SetFloat("_DerinBoy", 2.6f);
                m.SetFloat("_DerinKoyu", 0.55f);
                m.SetFloat("_LosTaban", 0.07f);
            });
            // İki koyu yeşil: orman yeşili ve sarıya çalan yosun.
            Action<Material> caliAyar = m =>
            {
                m.SetFloat("_KenarGuc", 0.2f);
                m.SetColor("_KenarRenk", Renk(0.30f, 0.58f, 0.28f));
                m.SetFloat("_FenerPay", 0.8f);
                m.SetFloat("_Yuzlu", 0.85f);
                m.SetFloat("_LosTaban", 0.08f);
            };
            _cali = Yuzey("Cali", orman, Renk(0.135f, 0.385f, 0.19f), Renk(0.05f, 0.19f, 0.11f), 0.18f, caliAyar);
            _caliKoyu = Yuzey("CaliYosun", orman, Renk(0.225f, 0.34f, 0.115f), Renk(0.095f, 0.17f, 0.06f), 0.16f, caliAyar);
            _egrelti = Yuzey("Egrelti", orman, Renk(0.19f, 0.42f, 0.14f), Renk(0.11f, 0.29f, 0.11f), 0.15f, m => m.SetFloat("_LosTaban", 0.11f));
            _dip = Yuzey("OrmanZemini", beyaz, Renk(0.036f, 0.068f, 0.052f), Renk(0.025f, 0.048f, 0.04f), 0.15f, m =>
            {
                m.SetFloat("_DokuPay", 0f);
                m.SetFloat("_FenerPay", 0f);
                m.SetFloat("_DerinKoyu", 0f);
            });
            _pirinc = Yuzey("Pirinc", beyaz, Renk(0.70f, 0.50f, 0.20f), Renk(0.46f, 0.30f, 0.11f), 0.45f, m =>
            {
                m.SetFloat("_DokuPay", 0f);
                m.SetFloat("_LosTaban", 0.14f);
                m.SetFloat("_KenarGuc", 0.45f);
                m.SetColor("_KenarRenk", Renk(1f, 0.76f, 0.38f));
                m.SetColor("_EmissionColor", Renk(0.085f, 0.046f, 0.008f));
            });
            _fenerPirinc = Yuzey("FenerPirinc", beyaz, Renk(0.34f, 0.24f, 0.10f), Renk(0.18f, 0.125f, 0.055f), 0.45f, m =>
            {
                m.SetFloat("_DokuPay", 0f);
                m.SetFloat("_LosTaban", 0.16f);
                m.SetFloat("_FenerPay", 0f);
                m.SetFloat("_KenarGuc", 0.7f);
                m.SetColor("_KenarRenk", Renk(1f, 0.72f, 0.34f));
            });
            // Koyu saten pirinç boru: parlak turuncu değil.
            _bakir = Yuzey("Bakir", beyaz, Renk(0.33f, 0.245f, 0.115f), Renk(0.17f, 0.125f, 0.058f), 0.42f, m =>
            {
                m.SetFloat("_DokuPay", 0f);
                m.SetFloat("_LosTaban", 0.07f);
                m.SetFloat("_KenarGuc", 0.3f);
                m.SetColor("_KenarRenk", Renk(0.85f, 0.68f, 0.36f));
                m.SetColor("_EmissionColor", Renk(0.006f, 0.004f, 0.001f));
                m.SetFloat("_DerinKoyu", 0f);
            });
            _cekirdek = Yuzey("JeneratorCekirdek", beyaz, Color.black, Color.black, 0.1f, m =>
            {
                m.SetColor("_EmissionColor", Renk(2.0f, 1.28f, 0.40f));
                m.SetFloat("_FenerPay", 0f);
                m.SetFloat("_KenarGuc", 0f);
            });
            _xp = Yuzey("XpKristal", beyaz, Renk(0.10f, 0.45f, 0.36f), Renk(0.06f, 0.30f, 0.27f), 0.28f, m =>
            {
                m.SetColor("_EmissionColor", Renk(0.16f, 0.95f, 0.68f));
                m.SetFloat("_KenarGuc", 1.2f);
                m.SetColor("_KenarRenk", Renk(0.7f, 1.2f, 1.0f));
            });
            _zeminIsik = Isik_("ZeminIsik", Color.white);
            _hale = Hale("FenerHale", Renk(1.5f, 0.95f, 0.36f, 0.55f));
            _zerre = Isik_("AltinToz", Renk(1.25f, 0.74f, 0.2f));
            _cam_isik = Isik_("JeneratorCami", Renk(1.0f, 0.58f, 0.14f, 0.17f));
            _huzme = Isik_("Huzme", Renk(1.0f, 0.70f, 0.24f));
            _arkHale = Isik_("ArkHale", Renk(0.22f, 1.05f, 1.45f));
            _arkCekirdek = Isik_("ArkCekirdek", Renk(1.85f, 1.95f, 1.75f));
            _kivilcim = Isik_("Kivilcim", Renk(1.9f, 1.55f, 0.75f));
        }

        private static Material Isik_(string ad, Color renk) => Mat(ad, "Glowbite/GorselLabIsik", m => m.SetColor("_BaseColor", renk));

        private static Material Hale(string ad, Color renk) => Mat(ad, "Glowbite/SoftDisc", m =>
        {
            m.SetColor("_BaseColor", renk);
            m.SetFloat("_Inner", 0f);
            m.SetFloat("_Outer", 0.5f);
        });

        /// <summary>Kameraya dönük yumuşak ışık diski.</summary>
        private static void Parilti(Transform ust, string ad, Material m, Vector3 yer, float cap)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = ad;
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(ust, false);
            q.transform.position = yer;
            q.transform.rotation = Quaternion.Euler(KameraEgim, KameraSapma, 0f);
            q.transform.localScale = Vector3.one * cap;
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        // ---------------------------------------------------------------- Zemin ışığı (gerçek ışık yerine toplamalı disk)

        private static readonly List<Vector3> ZeminKose = new List<Vector3>();
        private static readonly List<Color> ZeminRenk = new List<Color>();
        private static readonly List<int> ZeminUcgen = new List<int>();

        private static void ZeminSifirla() { ZeminKose.Clear(); ZeminRenk.Clear(); ZeminUcgen.Clear(); }

        /// <summary>Ortadan kenara sönen yatık ışık diski; bütün diskler tek mesh'te toplanır.</summary>
        private static void ZeminParilti(Vector3 merkez, float yaricap, Color renk)
        {
            const int dilim = 28;
            var halkalar = new[] { new Vector2(0f, 1f), new Vector2(0.3f, 0.72f), new Vector2(0.62f, 0.3f), new Vector2(1f, 0f) };
            int taban = ZeminKose.Count;
            foreach (Vector2 h in halkalar)
                for (int i = 0; i < dilim; i++)
                {
                    float a = i * Mathf.PI * 2f / dilim;
                    ZeminKose.Add(merkez + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * (yaricap * h.x));
                    ZeminRenk.Add(new Color(renk.r, renk.g, renk.b, renk.a * h.y));
                }
            for (int j = 0; j < halkalar.Length - 1; j++)
                for (int i = 0; i < dilim; i++)
                {
                    int a = taban + j * dilim + i, b = taban + j * dilim + (i + 1) % dilim, c = a + dilim, d = b + dilim;
                    ZeminUcgen.Add(a); ZeminUcgen.Add(c); ZeminUcgen.Add(d); ZeminUcgen.Add(a); ZeminUcgen.Add(d); ZeminUcgen.Add(b);
                }
        }

        private static void ZeminKur(Transform ust)
        {
            var m = new Mesh();
            m.SetVertices(ZeminKose);
            m.SetColors(ZeminRenk);
            m.SetTriangles(ZeminUcgen, 0);
            m.RecalculateBounds();
            Parca(ust, "ZeminIsiklari", MeshKaydet("ZeminIsiklari", m), _zeminIsik, Vector3.zero, Quaternion.identity, Vector3.one, false);
        }

        // ---------------------------------------------------------------- Mobil bütçe

        /// <summary>Kökün altındaki durağan mesh'leri materyal ve gölge ayarına göre tek çiziciye indirir.</summary>
        private static void Birlestir(Transform kok)
        {
            foreach (Transform t in kok.GetComponentsInChildren<Transform>(true))
                if (t != null && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))
                    PrefabUtility.UnpackPrefabInstance(t.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            // Kameraya dönen diskler, yükselen toz ve temas gölgesi tek başına kalır.
            var ciziciler = kok.GetComponentsInChildren<MeshRenderer>()
                .Where(r => !(r.name.EndsWith("Parilti") || r.name == "Hale" || r.name == "AltinToz" || r.name == "TemasGolge" || r.name == "Huzme"))
                .ToList();
            var bosalan = new List<GameObject>();
            foreach (var grup in ciziciler.GroupBy(r => (r.sharedMaterial, r.shadowCastingMode)).ToList())
            {
                var parcalar = new List<CombineInstance>();
                foreach (MeshRenderer r in grup)
                {
                    Mesh kaynak = r.GetComponent<MeshFilter>().sharedMesh;
                    for (int i = 0; i < kaynak.subMeshCount; i++)
                        parcalar.Add(new CombineInstance { mesh = kaynak, subMeshIndex = i, transform = kok.worldToLocalMatrix * r.transform.localToWorldMatrix });
                }
                var m = new Mesh { name = "Birlesik_" + kok.name + "_" + grup.Key.sharedMaterial.name, indexFormat = IndexFormat.UInt32 };
                m.CombineMeshes(parcalar.ToArray(), true, true);
                m.tangents = null;
                m.uv2 = null;
                if (grup.Key.sharedMaterial.shader.name != "Glowbite/GorselLabIsik") m.colors = null;
                m.RecalculateBounds();
                MeshUtility.SetMeshCompression(m, ModelImporterMeshCompression.Low);

                var go = new GameObject(m.name, typeof(MeshFilter), typeof(MeshRenderer));
                go.transform.SetParent(kok, false);
                go.GetComponent<MeshFilter>().sharedMesh = m;
                var yeni = go.GetComponent<MeshRenderer>();
                yeni.sharedMaterial = grup.Key.sharedMaterial;
                yeni.shadowCastingMode = grup.Key.shadowCastingMode;

                foreach (MeshRenderer r in grup)
                {
                    GameObject eski = r.gameObject;
                    Object.DestroyImmediate(r);
                    Object.DestroyImmediate(eski.GetComponent<MeshFilter>());
                    bosalan.Add(eski);
                }
            }
            // Boşalan nesneler ve onlardan boşalan üst gruplar silinir; işaret noktaları (FenerUcu) kalır.
            foreach (GameObject g in bosalan)
            {
                GameObject su = g;
                while (su != null && su.transform != kok && su.transform.childCount == 0 && su.GetComponents<Component>().Length == 1)
                {
                    GameObject ust = su.transform.parent.gameObject;
                    Object.DestroyImmediate(su);
                    su = ust;
                }
            }
        }

        private const string MeshKabi = Kok + "Meshes/GorselLabMeshler.asset";

        private static void MeshleriKaydet(Scene lab)
        {
            var kap = AssetDatabase.LoadAssetAtPath<GorselLabMeshler>(MeshKabi);
            if (kap == null)
            {
                kap = ScriptableObject.CreateInstance<GorselLabMeshler>();
                AssetDatabase.CreateAsset(kap, MeshKabi);
            }
            foreach (Object eski in AssetDatabase.LoadAllAssetsAtPath(MeshKabi))
                if (eski is Mesh) Object.DestroyImmediate(eski, true);
            var meshler = lab.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true))
                .Select(f => f.sharedMesh).Where(m => m != null && !AssetDatabase.Contains(m)).Distinct().ToList();
            foreach (Mesh m in meshler) AssetDatabase.AddObjectToAsset(m, kap);
            EditorUtility.SetDirty(kap);
        }

        /// <summary>Sahnenin artık başvurmadığı Lab materyali ve mesh'i depoda kalmaz.</summary>
        private static void KullanilmayanlariSil()
        {
            var kullanilan = new HashSet<string>(AssetDatabase.GetDependencies(Sahne, true));
            foreach (string klasor in new[] { "Materials", "Meshes" })
                foreach (string dosya in Directory.GetFiles(Kok + klasor))
                {
                    string yol = dosya.Replace('\\', '/');
                    if (!yol.EndsWith(".meta") && !kullanilan.Contains(yol)) AssetDatabase.DeleteAsset(yol);
                }
        }

        // ---------------------------------------------------------------- Harita

        private static float Rast(float a, float b) => a + (float)_r.NextDouble() * (b - a);

        private static Transform Grup(string ad, Transform ust)
        {
            var g = new GameObject(ad).transform;
            if (ust != null) g.SetParent(ust, false);
            return g;
        }

        /// <summary>Modeli, sınır kutusunun tabanı <paramref name="yer"/> noktasına ortalanacak şekilde koyar.</summary>
        private static GameObject Koy(Transform ust, string yol, Vector3 yer, float yaw, Vector3 olcek, Material mat, bool golge = true)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(yol + ".fbx");
            if (model == null) throw new InvalidOperationException("Model yok: " + yol);
            var go = (GameObject)PrefabUtility.InstantiatePrefab(model, ust.gameObject.scene);
            go.transform.SetParent(ust, false);
            go.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * model.transform.rotation;
            go.transform.localScale = Vector3.Scale(model.transform.localScale, olcek);
            Renderer[] rs = go.GetComponentsInChildren<Renderer>();
            Bounds b = rs[0].bounds;
            foreach (Renderer r in rs)
            {
                b.Encapsulate(r.bounds);
                r.sharedMaterials = Enumerable.Repeat(mat, r.sharedMaterials.Length).ToArray();
                r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off;
            }
            go.transform.position += yer - new Vector3(b.center.x, b.min.y, b.center.z);
            return go;
        }

        private static float Ot(float a, float b) => a + (float)_ot.NextDouble() * (b - a);

        /// <summary>Çalı ve eteğindeki ot öbekleri: çokgen top tek başına durmasın. İki yeşil sırayla.</summary>
        private static void Cali(Transform ust, string model, Vector3 yer, float yaw, float olcek)
        {
            GameObject go = Koy(ust, Orman + model, yer, yaw, Vector3.one * olcek, _caliSira++ % 2 == 0 ? _cali : _caliKoyu);
            Bounds b = go.GetComponentInChildren<Renderer>().bounds;
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) b.Encapsulate(r.bounds);
            float yaricap = Mathf.Max(b.extents.x, b.extents.z);
            string[] otlar = { "Grass_1_A_Color1", "Grass_1_B_Color1", "Grass_2_C_Color1", "Grass_1_D_Color1" };
            // Açılar +z'den ölçülür; öbekler kameraya bakan yay ile yanlara düşer.
            float aci = Ot(95f, 130f);
            for (int i = 0; i < 4; i++, aci += Ot(38f, 62f))
            {
                Vector3 d = Quaternion.Euler(0f, aci, 0f) * Vector3.forward;
                Vector3 p = new Vector3(b.center.x, yer.y - 0.05f, b.center.z) + d * (yaricap * Ot(0.82f, 1.12f));
                Koy(ust, Orman + otlar[_ot.Next(otlar.Length)], p, Ot(0f, 360f), Vector3.one * (olcek * Ot(0.55f, 1.05f)), _egrelti, false);
            }
        }

        private static float OmurgaUzakligi(Vector2 p)
        {
            float en = float.MaxValue;
            for (int i = 0; i < Omurga.Length - 1; i++)
            {
                Vector2 a = Omurga[i], ab = Omurga[i + 1] - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                en = Mathf.Min(en, Vector2.Distance(p, a + ab * t));
            }
            return en;
        }

        private static void KaroKoy(Transform ust, float x, float z, float y)
        {
            double zar = _r.NextDouble();
            string ad = zar < 0.08 ? "floor_tile_small_broken_A" : zar < 0.15 ? "floor_tile_small_broken_B" : "floor_tile_small";
            Material m = _r.NextDouble() < 0.28 ? _patikaKirik : _patika;
            float kalin = 1.1f;
            Koy(ust, Zindan + ad, new Vector3(x, y - 0.11f + Rast(-0.025f, 0.035f), z), 90f * _r.Next(4) + Rast(-2.5f, 2.5f),
                new Vector3(0.756f, kalin, 0.756f), m, false);
        }

        private static void Blok(Transform ust, float x, float z, float taban, float tavan, float genislik, Material m)
        {
            Koy(ust, Zindan + "floor_foundation_allsides", new Vector3(x, taban, z), 0f,
                new Vector3(genislik / 2.2f, (tavan - taban) / 2f, genislik / 2.2f), m);
        }

        private static void Kutu(Transform ust, float x, float z, float taban, float tavan, float en, float boy, Material m)
        {
            Koy(ust, Zindan + "floor_foundation_allsides", new Vector3(x, taban, z), 0f,
                new Vector3(en / 2.2f, (tavan - taban) / 2f, boy / 2.2f), m);
        }

        private static bool AltKaro(int i, int j, out float x, out float z)
        {
            x = i * Karo;
            z = 2.2f - Karo * 0.5f - j * Karo;
            float yari = 2.55f + 0.55f * Mathf.PerlinNoise(j * 0.37f, 3.1f) + (z > -9f && z < -3f ? 0.45f : 0f);
            return j >= 0 && z > -20f && OmurgaUzakligi(new Vector2(x, z)) < yari;
        }

        private static void AltPatika(Transform ust)
        {
            for (int j = 0; j <= 15; j++)
                for (int i = -5; i <= 5; i++)
                {
                    if (!AltKaro(i, j, out float x, out float z)) continue;
                    KaroKoy(ust, x, z, 0f);
                    // Yalnız kenar karolarının altı doludur: uçurum yüzü orada görünür, iç bloklar çizim harcamasın.
                    bool kenar = !AltKaro(i - 1, j, out _, out _) || !AltKaro(i + 1, j, out _, out _);
                    if (kenar) Blok(ust, x, z, Dip, -0.09f - Rast(0f, 0.06f), Karo * 1.04f, _tasKoyu);
                }

            // Alçak kırık duvarlar: patikanın iki yanında, ön görüş hattının dışında.
            Koy(ust, Zindan + "barrier_half", new Vector3(-3.75f, 0f, -10.2f), 80f, new Vector3(1.1f, 0.75f, 1f), _tas);
            Koy(ust, Zindan + "barrier_half", new Vector3(3.55f, 0f, -5.4f), 96f, new Vector3(1.0f, 0.7f, 1f), _tas);
            Koy(ust, Zindan + "barrier_half", new Vector3(-3.95f, 0f, -1.5f), 87f, new Vector3(1.15f, 0.8f, 1f), _tas);
            Koy(ust, Zindan + "barrier_half", new Vector3(3.7f, 0f, 1.3f), 101f, new Vector3(0.9f, 0.65f, 1f), _tasKoyu);
            Koy(ust, Zindan + "column", new Vector3(-3.7f, 0f, -11.6f), 15f, new Vector3(1f, 0.8f, 1f), _tas);
            Koy(ust, Zindan + "column", new Vector3(3.7f, 0f, -3.9f), -10f, new Vector3(1f, 0.6f, 1f), _tas);

            // Saklanma çalıları.
            Cali(ust, "Bush_1_E_Color1", new Vector3(-2.65f, 0f, -6.0f), 20f, 1.2f);
            Cali(ust, "Bush_1_D_Color1", new Vector3(-3.2f, 0f, -4.5f), -35f, 1.0f);
            Cali(ust, "Bush_1_F_Color1", new Vector3(2.9f, 0f, -8.4f), 40f, 1.05f);
            Cali(ust, "Bush_1_E_Color1", new Vector3(3.7f, 0f, 0.3f), -15f, 0.95f);
            Cali(ust, "Bush_1_D_Color1", new Vector3(-2.9f, 0f, 1.2f), 60f, 1.0f);
            Cali(ust, "Bush_1_F_Color1", new Vector3(-2.4f, 0f, -13.4f), 5f, 1.1f);
        }

        private static void MerdivenVeTeras(Transform ust)
        {
            for (int k = -1; k <= 1; k += 2)
                Koy(ust, Zindan + "stairs_modular_center", new Vector3(k * 1.1f, 0f, 3.8f), 180f, new Vector3(1.1f, 0.46f, 0.8f), _basamak);

            // Kademeli yanak duvarları: üç basamaklı taş, üstünde ince silme. Bakır hat soldakinin üstünden iner.
            for (int k = -1; k <= 1; k += 2)
            {
                var kademe = new[] { new Vector3(2.15f, 3.25f, 0.75f), new Vector3(3.25f, 4.3f, 1.35f), new Vector3(4.3f, 5.5f, 1.98f) };
                foreach (Vector3 kd in kademe)
                {
                    float z = (kd.x + kd.y) * 0.5f, boy = kd.y - kd.x;
                    Kutu(ust, k * 2.47f, z, Dip, kd.z, 0.56f, boy, _tasKoyu);
                    Kutu(ust, k * 2.47f, z, kd.z - 0.02f, kd.z + 0.08f, 0.68f, boy + 0.02f, _tas);
                }
            }

            // Teras zemini.
            for (int j = 0; j < 6; j++)
                for (int i = -4; i <= 4; i++)
                {
                    float x = i * Karo, z = 5.4f + Karo * 0.5f + j * Karo;
                    float yari = j == 0 ? 6.1f : j == 5 ? 3.2f : j == 4 ? 4.7f : 5.0f;
                    if (Mathf.Abs(x) > yari) continue;
                    KaroKoy(ust, x, z, Teras);
                    bool kenar = j == 0 || Mathf.Abs(x) + Karo > yari || j == 5;
                    if (kenar && !(j == 0 && Mathf.Abs(x) < 2.2f))
                        Blok(ust, x, z, Dip, Teras - 0.1f, Karo * 1.02f, j == 0 ? _tas : _tasKoyu);
                }
            // Merdivenin üstündeki iç dolgu ve ön yüzün üst silmesi.
            for (int k = -1; k <= 1; k += 2)
                for (float x = 3.3f; x <= 6.0f; x += 1.3f)
                    Blok(ust, k * x, 5.55f, Teras - 0.34f, Teras - 0.06f, 1.42f, _tas);

            // Kemerden sonra karanlığa devam eden patika.
            for (int j = 0; j < 5; j++)
                for (int i = 0; i <= 2; i++)
                {
                    float x = i * Karo + (j > 2 ? Karo * 0.5f : 0f), z = 14.4f + Karo * 0.5f + j * Karo;
                    if (j > 2 && i == 0) continue;
                    KaroKoy(ust, x, z, Teras);
                    Blok(ust, x, z, Dip, Teras - 0.1f, Karo, _tasKoyu);
                }

            Koy(ust, Zindan + "wall_broken", new Vector3(-3.6f, Teras, 12.6f), 4f, new Vector3(0.62f, 0.55f, 0.6f), _tas);
            Koy(ust, Zindan + "wall_half", new Vector3(-5.2f, Teras, 11.2f), 80f, new Vector3(0.7f, 0.4f, 0.6f), _tasKoyu);
            Koy(ust, Zindan + "wall_broken", new Vector3(4.75f, Teras, 12.0f), -12f, new Vector3(0.45f, 0.4f, 0.6f), _tasKoyu);
            Koy(ust, Zindan + "barrier_half", new Vector3(-4.85f, Teras, 7.6f), 91f, new Vector3(1.1f, 0.8f, 1f), _tas);
            Koy(ust, Zindan + "barrier_half", new Vector3(4.85f, Teras, 7.2f), 88f, new Vector3(1.1f, 0.8f, 1f), _tas);
            Koy(ust, Zindan + "column", new Vector3(4.6f, Teras, 9.4f), 0f, Vector3.one, _tas);
            Cali(ust, "Bush_1_E_Color1", new Vector3(3.9f, Teras, 6.7f), 33f, 1.1f);
            Cali(ust, "Bush_1_D_Color1", new Vector3(-4.0f, Teras, 10.2f), -20f, 0.95f);
            Cali(ust, "Bush_1_F_Color1", new Vector3(4.2f, Teras, 10.8f), 10f, 0.85f);
        }

        private static void Kemer(Transform ust)
        {
            const float merkezX = 1.3f, z = 12.4f, yaricap = 1.7f, omuz = 2.15f;
            for (int k = -1; k <= 1; k += 2)
            {
                float x = merkezX + k * yaricap;
                Blok(ust, x, z, Teras - 0.05f, Teras + 0.35f, 1.3f, _tasKoyu);
                for (int i = 0; i < 3; i++)
                    Koy(ust, Zindan + "floor_foundation_allsides", new Vector3(x + Rast(-0.03f, 0.03f), Teras + 0.33f + i * 0.6f, z), Rast(-3f, 3f),
                        new Vector3(0.43f, 0.29f, 0.43f), _tas);
            }
            // Taş kemer: sağ üst omuz kırık.
            var acilar = new float[] { 172f, 155f, 138f, 121f, 104f, 87f, 70f, 8f };
            foreach (float a in acilar)
            {
                float rad = a * Mathf.Deg2Rad;
                var p = new Vector3(merkezX + Mathf.Cos(rad) * yaricap, Teras + omuz + Mathf.Sin(rad) * yaricap, z);
                GameObject tas = Koy(ust, Zindan + "floor_foundation_allsides", Vector3.zero, 0f, new Vector3(0.25f, 0.28f, 0.40f), _tas);
                Renderer r = tas.GetComponentInChildren<Renderer>();
                tas.transform.RotateAround(r.bounds.center, Vector3.forward, a - 90f + (a < 80f && a > 60f ? -9f : 0f));
                tas.transform.position += p - r.bounds.center;
            }
            ZeminParilti(new Vector3(merkezX, Teras + 0.07f, z + 1.3f), 2.3f, new Color(0.10f, 0.28f, 0.62f, 0.2f));
            // Dökülen taşlar.
            var dusen = new[] { new Vector4(3.0f, 11.3f, 0.30f, 28f), new Vector4(3.9f, 11.7f, 0.22f, -40f), new Vector4(2.3f, 10.8f, 0.16f, 65f) };
            foreach (Vector4 d in dusen)
                Koy(ust, Zindan + "floor_foundation_allsides", new Vector3(d.x, Teras, d.y), d.w, new Vector3(d.z, d.z, d.z * 1.3f), _tas);
        }

        private static void Ucurum(Transform ust)
        {
            var zemin = GameObject.CreatePrimitive(PrimitiveType.Plane);
            zemin.name = "OrmanZemini";
            Object.DestroyImmediate(zemin.GetComponent<Collider>());
            zemin.transform.SetParent(ust, false);
            zemin.transform.position = new Vector3(0f, Dip, 4f);
            zemin.transform.localScale = new Vector3(9f, 1f, 10f);
            zemin.GetComponent<Renderer>().sharedMaterial = _dip;
            zemin.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;

            // x, z, tepe yüksekliği, ölçek
            void Kaya(string ad, float x, float z, float tepe, float olcek, float yaw)
            {
                GameObject go = Koy(ust, Orman + ad, new Vector3(x, Dip, z), yaw, Vector3.one * olcek, _kaya);
                Bounds b = go.GetComponentInChildren<Renderer>().bounds;
                float k = (tepe - Dip) / Mathf.Max(0.1f, b.size.y);
                go.transform.localScale = Vector3.Scale(go.transform.localScale, new Vector3(1f, k, 1f));
                b = go.GetComponentInChildren<Renderer>().bounds;
                go.transform.position += new Vector3(x - b.center.x, Dip - b.min.y, z - b.center.z);
            }

            Kaya("Rock_1_J_Color1", -5.0f, -12.4f, 0.5f, 0.85f, 20f);
            Kaya("Rock_1_J_Color1", -5.3f, -8.6f, 0.2f, 0.75f, 80f);
            Kaya("Rock_1_Q_Color1", -4.8f, -5.0f, 1.0f, 0.85f, 150f);
            Kaya("Rock_1_J_Color1", -5.6f, -1.6f, 0.9f, 0.8f, 230f);
            Kaya("Rock_1_Q_Color1", -5.0f, 2.0f, 0.5f, 0.75f, 10f);
            Kaya("Rock_1_Q_Color1", 4.8f, -11.4f, 0.1f, 0.7f, 200f);
            Kaya("Rock_1_J_Color1", 5.0f, -7.3f, 0.6f, 0.75f, 100f);
            Kaya("Rock_1_Q_Color1", 5.2f, -3.6f, 1.1f, 0.85f, 300f);
            Kaya("Rock_1_J_Color1", 4.9f, -0.2f, 0.3f, 0.7f, 140f);
            Kaya("Rock_1_J_Color1", 5.3f, 2.6f, 1.2f, 0.7f, 40f);
            Kaya("Rock_1_Q_Color1", -6.2f, 5.6f, 2.0f, 0.8f, 60f);
            Kaya("Rock_1_J_Color1", -6.4f, 9.4f, 1.6f, 0.8f, 170f);
            Kaya("Rock_1_J_Color1", 6.4f, 6.4f, 1.5f, 0.75f, 290f);
            Kaya("Rock_1_Q_Color1", 6.2f, 10.4f, 2.6f, 0.85f, 15f);
            Kaya("Rock_1_J_Color1", -3.6f, 15.8f, 2.4f, 0.9f, 75f);
            Kaya("Rock_1_Q_Color1", 6.0f, 15.6f, 2.2f, 0.9f, 250f);

            // Patika kenarına dökülmüş küçük taşlar.
            string[] kucuk = { "Rock_3_A_Color1", "Rock_3_J_Color1", "Rock_3_E_Color1", "Rock_1_A_Color1" };
            float[] buyuk = { 0.55f, 0.28f, 0.42f, 0.8f };
            for (int i = 0; i < 24; i++)
            {
                float z = Rast(-16f, 1.8f);
                float yan = _r.Next(2) == 0 ? -1f : 1f;
                float x = OmurgaX(z) + yan * Rast(3.0f, 3.9f);
                int k = _r.Next(kucuk.Length);
                Koy(ust, Orman + kucuk[k], new Vector3(x, -0.14f, z), Rast(0f, 360f), Vector3.one * (buyuk[k] * Rast(0.7f, 1.25f)), _kaya, false);
            }
        }

        private static float OmurgaX(float z)
        {
            for (int i = 0; i < Omurga.Length - 1; i++)
                if (z >= Omurga[i].y && z <= Omurga[i + 1].y)
                    return Mathf.Lerp(Omurga[i].x, Omurga[i + 1].x, Mathf.InverseLerp(Omurga[i].y, Omurga[i + 1].y, z));
            return 0f;
        }

        private static void Orman3B(Transform ust)
        {
            string[] camlar = { "Tree_4_A_Color1", "Tree_4_B_Color1", "Tree_4_C_Color1" };
            var yerler = new List<Vector2>();
            bool Uzak(Vector2 p, float m) => yerler.All(q => (q - p).sqrMagnitude > m * m);
            void Cam(float x, float z, float olcek)
            {
                yerler.Add(new Vector2(x, z));
                Koy(ust, Orman + camlar[_r.Next(camlar.Length)], new Vector3(x, Dip - 0.2f, z), Rast(0f, 360f),
                    new Vector3(olcek * 1.15f, olcek, olcek * 1.15f), _cam, false);
            }

            for (int deneme = 0; deneme < 900 && yerler.Count < 46; deneme++)
            {
                var p = new Vector2((_r.Next(2) == 0 ? -1f : 1f) * Rast(6.3f, 12f), Rast(-18f, 16f));
                float olcek = p.y < 1f ? Rast(0.55f, 0.9f) : Rast(0.8f, 1.2f);
                if (Uzak(p, 1.5f)) Cam(p.x, p.y, olcek);
            }
            for (int deneme = 0; deneme < 900 && yerler.Count < 92; deneme++)
            {
                var p = new Vector2(Rast(-12f, 12f), Rast(15.5f, 30f));
                if (p.x > -0.8f && p.x < 4.2f && p.y < 23f) continue;
                if (Uzak(p, 1.45f)) Cam(p.x, p.y, Rast(1.0f, 1.55f));
            }
            // Patikanın bittiği yerde karanlığı kapatan sıra.
            for (float x = -1f; x <= 5f; x += 1.5f) Cam(x, 24f + Rast(0f, 2f), Rast(1.1f, 1.4f));

            // Eğrelti ve ot öbekleri.
            string[] otlar = { "Grass_1_A_Color1", "Grass_1_B_Color1", "Grass_2_C_Color1", "Grass_1_D_Color1" };
            void Obek(Vector3 merkez, int adet, float olcek)
            {
                for (int i = 0; i < adet; i++)
                    Koy(ust, Orman + otlar[_r.Next(otlar.Length)], merkez + new Vector3(Rast(-0.3f, 0.3f), 0f, Rast(-0.3f, 0.3f)),
                        Rast(0f, 360f), Vector3.one * (olcek * Rast(0.75f, 1.2f)), _egrelti, false);
            }
            for (float z = -15f; z <= 1.6f; z += 1.35f)
            {
                Obek(new Vector3(OmurgaX(z) - Rast(2.9f, 3.5f), -0.08f, z), 2, 0.95f);
                Obek(new Vector3(OmurgaX(z + 0.6f) + Rast(2.9f, 3.5f), -0.08f, z + 0.6f), 2, 0.95f);
            }
            foreach (var c in new[] { new Vector2(-2.3f, -6.7f), new Vector2(-3.0f, -5.2f), new Vector2(3.0f, -9.0f), new Vector2(-2.6f, 0.6f) })
                Obek(new Vector3(c.x, 0f, c.y), 3, 0.7f);
            var teras = new[] { new Vector2(-4.3f, 6.2f), new Vector2(4.6f, 8.3f), new Vector2(-4.4f, 9.3f), new Vector2(-2.3f, 12.6f),
                new Vector2(3.6f, 11.6f), new Vector2(-1.0f, 13.4f), new Vector2(5.0f, 6.2f), new Vector2(3.3f, 14.6f) };
            foreach (Vector2 t in teras) Obek(new Vector3(t.x, Teras, t.y), 3, 0.85f);
            for (int i = 0; i < 16; i++)
                Obek(new Vector3((_r.Next(2) == 0 ? -1f : 1f) * Rast(4.2f, 7.5f), Dip, Rast(-16f, 14f)), 2, 1.5f);
        }

        // ---------------------------------------------------------------- Jeneratör, boru, kristal

        // Mesh'ler bellekte üretilir; sahnede kalanlar sonda tek kaba yazılır (MeshleriKaydet).
        private static Mesh MeshKaydet(string ad, Mesh m)
        {
            m.name = ad;
            return m;
        }

        /// <summary>Düz yüzlü (flat) çokgen kesik koni; taban y=0.</summary>
        private static Mesh Prizma(int kenar, float alt, float ust, float boy)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            void Ucgen(Vector3 a, Vector3 b, Vector3 c) { t.Add(v.Count); v.Add(a); t.Add(v.Count); v.Add(b); t.Add(v.Count); v.Add(c); }
            for (int i = 0; i < kenar; i++)
            {
                float a0 = (i + 0.5f) * Mathf.PI * 2f / kenar, a1 = (i + 1.5f) * Mathf.PI * 2f / kenar;
                Vector3 d0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0)), d1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1));
                Vector3 p0 = d0 * alt, p1 = d1 * alt, q0 = d0 * ust + Vector3.up * boy, q1 = d1 * ust + Vector3.up * boy;
                Ucgen(p0, p1, q1); Ucgen(p0, q1, q0);
                Ucgen(Vector3.up * boy, q0, q1);
                Ucgen(Vector3.zero, p1, p0);
            }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.uv = new Vector2[v.Count];
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static GameObject Parca(Transform ust, string ad, Mesh mesh, Material m, Vector3 yer, Quaternion donus, Vector3 olcek, bool golge = true)
        {
            var go = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(ust, false);
            go.transform.position = yer;
            go.transform.rotation = donus;
            go.transform.localScale = olcek;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off;
            return go;
        }

        private static Mesh Elmas(string ad, float yari, float boy, Color renk)
        {
            Vector3 u = Vector3.up * boy, a = Vector3.down * boy;
            Vector3[] k = { new Vector3(yari, 0, 0), new Vector3(0, 0, yari), new Vector3(-yari, 0, 0), new Vector3(0, 0, -yari) };
            var v = new List<Vector3>();
            for (int i = 0; i < 4; i++)
            {
                v.Add(k[i]); v.Add(u); v.Add(k[(i + 1) % 4]);
                v.Add(k[(i + 1) % 4]); v.Add(a); v.Add(k[i]);
            }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetTriangles(Enumerable.Range(0, v.Count).ToArray(), 0);
            m.uv = new Vector2[v.Count];
            m.colors = Enumerable.Repeat(renk, v.Count).ToArray();
            m.RecalculateNormals();
            m.RecalculateBounds();
            return MeshKaydet(ad, m);
        }

        /// <summary>Düz yüzlü sekizgen halka; taban y=0.</summary>
        private static Mesh Halka(string ad, float dis, float icteki, float boy)
        {
            var v = new List<Vector3>();
            void Dortgen(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { v.Add(a); v.Add(b); v.Add(c); v.Add(a); v.Add(c); v.Add(d); }
            Vector3 up = Vector3.up * boy;
            for (int i = 0; i < 8; i++)
            {
                float a0 = (i + 0.5f) * Mathf.PI / 4f, a1 = (i + 1.5f) * Mathf.PI / 4f;
                Vector3 d0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0)), d1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1));
                Dortgen(d0 * dis, d1 * dis, d1 * dis + up, d0 * dis + up);
                Dortgen(d1 * icteki, d0 * icteki, d0 * icteki + up, d1 * icteki + up);
                Dortgen(d0 * dis + up, d1 * dis + up, d1 * icteki + up, d0 * icteki + up);
            }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetTriangles(Enumerable.Range(0, v.Count).ToArray(), 0);
            m.uv = new Vector2[v.Count];
            m.colors = Enumerable.Repeat(Color.white, v.Count).ToArray();
            m.RecalculateNormals();
            m.RecalculateBounds();
            return MeshKaydet(ad, m);
        }

        /// <summary>Kafesin camı: sekiz açık pano, altta yoğun üstte soluk.</summary>
        private static Mesh CamTupu(string ad, float yari, float boy)
        {
            var v = new List<Vector3>();
            var c = new List<Color>();
            var t = new List<int>();
            for (int i = 0; i < 8; i++)
            {
                float a0 = (i + 0.5f) * Mathf.PI / 4f, a1 = (i + 1.5f) * Mathf.PI / 4f;
                Vector3 p0 = new Vector3(Mathf.Sin(a0), 0f, Mathf.Cos(a0)) * yari, p1 = new Vector3(Mathf.Sin(a1), 0f, Mathf.Cos(a1)) * yari;
                int n = v.Count;
                v.Add(p0); v.Add(p1); v.Add(p1 + Vector3.up * boy); v.Add(p0 + Vector3.up * boy);
                c.Add(Color.white); c.Add(Color.white); c.Add(new Color(1f, 1f, 1f, 0.35f)); c.Add(new Color(1f, 1f, 1f, 0.35f));
                t.Add(n); t.Add(n + 1); t.Add(n + 2); t.Add(n); t.Add(n + 2); t.Add(n + 3);
            }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetColors(c);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return MeshKaydet(ad, m);
        }

        private static void Jenerator(Transform ust, Vector3 yer, List<Transform> zerreler)
        {
            Mesh tas1 = MeshKaydet("Kaide1", Prizma(8, 1.45f, 1.32f, 0.32f));
            Mesh tas2 = MeshKaydet("Kaide2", Prizma(8, 1.14f, 1.04f, 0.3f));
            Mesh etek = MeshKaydet("Etek", Prizma(8, 1.0f, 0.88f, 0.22f));
            Mesh taban = MeshKaydet("Taban", Prizma(8, 0.84f, 0.68f, 0.34f));
            Mesh bilezik = Halka("BilezikGenis", 0.76f, 0.5f, 0.09f);
            Mesh kusak = Halka("Kusak", 0.66f, 0.56f, 0.07f);
            Mesh citak = MeshKaydet("Citak", Prizma(4, 0.052f, 0.052f, 1f));
            Mesh camTupu = CamTupu("CamTupu", 0.58f, 1.22f);
            Mesh sacak = MeshKaydet("Sacak", Prizma(8, 0.92f, 0.76f, 0.13f));
            Mesh kubbe = MeshKaydet("Kapak", Prizma(8, 0.74f, 0.34f, 0.34f));
            Mesh boyun = MeshKaydet("Boyun", Prizma(8, 0.30f, 0.14f, 0.24f));
            Mesh tepe = Elmas("Tepe", 0.14f, 0.24f, Color.white);
            Mesh cekirdek = Elmas("Cekirdek", 0.34f, 0.52f, Color.white);

            Quaternion d = Quaternion.identity;
            Vector3 bir = Vector3.one;
            Parca(ust, "Kaide1", tas1, _tas, yer + Vector3.up * 0.02f, d, bir);
            Parca(ust, "Kaide2", tas2, _tas, yer + Vector3.up * 0.34f, d, bir);
            Parca(ust, "Etek", etek, _pirinc, yer + Vector3.up * 0.64f, d, bir);
            Parca(ust, "Taban", taban, _pirinc, yer + Vector3.up * 0.86f, d, bir);
            Parca(ust, "BilezikAlt", bilezik, _pirinc, yer + Vector3.up * 1.18f, d, bir);
            Parca(ust, "Cekirdek", cekirdek, _cekirdek, yer + Vector3.up * 1.86f, Quaternion.Euler(0f, 20f, 0f), bir, false);
            Parca(ust, "CekirdekIc", cekirdek, _cekirdek, yer + Vector3.up * 1.86f, Quaternion.Euler(0f, 65f, 0f), Vector3.one * 0.8f, false);
            Parca(ust, "Cam", camTupu, _cam_isik, yer + Vector3.up * 1.24f, d, bir, false);
            for (int i = 0; i < 8; i++)
            {
                Quaternion yon = Quaternion.Euler(0f, i * 45f + 22.5f, 0f);
                Parca(ust, "Citak", citak, _fenerPirinc, yer + Vector3.up * 1.24f + yon * new Vector3(0f, 0f, 0.605f), yon * Quaternion.Euler(0f, 45f, 0f), new Vector3(1f, 1.24f, 1f), false);
            }
            Parca(ust, "Kusak", kusak, _pirinc, yer + Vector3.up * 1.58f, d, bir, false);
            Parca(ust, "Sacak", sacak, _pirinc, yer + Vector3.up * 2.46f, d, bir, false);
            Parca(ust, "Kapak", kubbe, _fenerPirinc, yer + Vector3.up * 2.59f, d, bir, false);
            Parca(ust, "Boyun", boyun, _pirinc, yer + Vector3.up * 2.91f, d, bir, false);
            Parca(ust, "Tepe", tepe, _pirinc, yer + Vector3.up * 3.34f, d, bir);
            Parilti(ust, "CekirdekParilti", _hale, yer + new Vector3(0f, 1.86f, -0.65f), 1.5f);
            Parilti(ust, "Hale", Hale("JeneratorHaleDis", Renk(1.35f, 0.70f, 0.20f, 0.3f)), yer + new Vector3(0f, 1.9f, 0.2f), 5.2f);

            var isik = new GameObject("JeneratorIsik").AddComponent<Light>();
            isik.transform.SetParent(ust, false);
            isik.transform.position = yer + new Vector3(0f, 1.9f, -0.15f);
            isik.type = LightType.Point;
            isik.color = Renk(1f, 0.63f, 0.22f);
            isik.intensity = 17f;
            isik.range = 10.5f;
            isik.shadows = LightShadows.None;
            // Taşlara sıçrayan amber: gerçek ışık değil, zemin diski.
            ZeminParilti(new Vector3(yer.x + 0.15f, yer.y + 0.07f, yer.z - 1.55f), 2.3f, new Color(0.85f, 0.34f, 0.06f, 0.15f));

            Mesh toz = Elmas("Zerre", 0.03f, 0.065f, Color.white);
            for (int i = 0; i < 11; i++)
            {
                float a = i * 137.5f * Mathf.Deg2Rad, r = Rast(0.8f, 1.5f);
                var p = yer + new Vector3(Mathf.Sin(a) * r, 0.9f + i * 0.21f + Rast(-0.1f, 0.1f), Mathf.Cos(a) * r * 0.7f - 0.2f);
                zerreler.Add(Parca(ust, "AltinToz", toz, _zerre, p, Quaternion.identity, Vector3.one * Rast(0.7f, 1.3f), false).transform);
            }
        }

        private static Mesh Boru(string ad, Vector3[] yol, float yaricap, int kenar)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            for (int s = 0; s < yol.Length - 1; s++)
            {
                Vector3 a = yol[s], b = yol[s + 1], f = (b - a).normalized;
                Vector3 x = Vector3.Cross(Mathf.Abs(f.y) > 0.95f ? Vector3.right : Vector3.up, f).normalized, y = Vector3.Cross(f, x);
                a -= f * yaricap * 0.6f; b += f * yaricap * 0.6f;
                for (int i = 0; i < kenar; i++)
                {
                    float a0 = i * Mathf.PI * 2f / kenar, a1 = (i + 1) * Mathf.PI * 2f / kenar;
                    Vector3 d0 = (x * Mathf.Cos(a0) + y * Mathf.Sin(a0)) * yaricap, d1 = (x * Mathf.Cos(a1) + y * Mathf.Sin(a1)) * yaricap;
                    int n = v.Count;
                    v.Add(a + d0); v.Add(a + d1); v.Add(b + d1); v.Add(b + d0);
                    t.Add(n); t.Add(n + 1); t.Add(n + 2); t.Add(n); t.Add(n + 2); t.Add(n + 3);
                }
            }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetTriangles(t, 0);
            m.uv = new Vector2[v.Count];
            m.RecalculateNormals();
            m.RecalculateBounds();
            return MeshKaydet(ad, m);
        }

        // Hat taşa oturur ve yalnız dik açıyla döner: kaide, teras, yanak kademeleri, alt patika kenarı.
        private static Vector3[] BoruYolu()
        {
            const float x = -2.47f, t = Teras + 0.12f, a = 0.13f;
            return new[]
            {
                new Vector3(x, t, 8.2f), new Vector3(x, t, 5.56f), new Vector3(x, 2.125f, 5.56f), new Vector3(x, 2.125f, 4.37f),
                new Vector3(x, 1.495f, 4.37f), new Vector3(x, 1.495f, 3.32f), new Vector3(x, 0.895f, 3.32f), new Vector3(x, 0.895f, 2.08f),
                new Vector3(x, a, 2.08f), new Vector3(-1.95f, a, 2.08f), new Vector3(-1.95f, a, -2.3f), new Vector3(-2.7f, a, -2.3f),
                new Vector3(-2.7f, a, -4.6f)
            };
        }

        private static void BakirBoru(Transform ust)
        {
            Vector3[] yol = BoruYolu();
            Parca(ust, "Boru", Boru("BakirBoru", yol, 0.07f, 8), _bakir, Vector3.zero, Quaternion.identity, Vector3.one);
            Mesh dirsek = MeshKaydet("Dirsek", Prizma(4, 0.122f, 0.122f, 0.172f));
            for (int i = 1; i < yol.Length; i++)
                Parca(ust, "Dirsek", dirsek, _bakir, yol[i] - Vector3.up * 0.086f, Quaternion.identity, Vector3.one);
        }

        private static void Disk(Transform ust, string ad, Material m, Vector3 yer, Vector2 olcek, float yaw = 0f)
        {
            var q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            q.name = ad;
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.transform.SetParent(ust, false);
            q.transform.position = yer;
            q.transform.rotation = Quaternion.Euler(0f, yaw, 0f) * Quaternion.Euler(90f, 0f, 0f);
            q.transform.localScale = new Vector3(olcek.x, olcek.y, 1f);
            var r = q.GetComponent<Renderer>();
            r.sharedMaterial = m;
            r.shadowCastingMode = ShadowCastingMode.Off;
        }

        private static void XpKristalleri(Transform ust)
        {
            Mesh k = Elmas("XpKristal", 0.15f, 0.27f, Color.white);
            var yerler = new[] { new Vector3(1.3f, 0f, -5.4f), new Vector3(-1.3f, 0f, -1.3f), new Vector3(1.9f, 0f, 0.9f), new Vector3(-0.1f, Teras, 7.6f) };
            foreach (Vector3 p in yerler)
            {
                Parca(ust, "XpKristal", k, _xp, p + Vector3.up * 0.46f, Quaternion.Euler(9f, Rast(0f, 90f), 7f), Vector3.one, false);
                Parca(ust, "XpKirinti", k, _xp, p + new Vector3(0.24f, 0.24f, 0.08f), Quaternion.Euler(30f, 20f, -25f), Vector3.one * 0.45f, false);
                ZeminParilti(p + Vector3.up * 0.075f, 0.68f, new Color(0.12f, 0.85f, 0.6f, 0.2f));
            }
        }

        // ---------------------------------------------------------------- Karakterler ve aksiyon

        private static Transform Mira(Vector3 yer, Vector3 bakis)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Glowbite/External3D/Local3D/Savas06/Mira.fbx");
            Transform kok = Grup("Mira", null);
            Vector3 d = bakis - yer;
            d.y = 0f;
            kok.position = yer;
            kok.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);

            var go = (GameObject)PrefabUtility.InstantiatePrefab(model, kok.gameObject.scene);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = "Mira_Model";
            go.transform.SetParent(kok, false);
            go.transform.localScale = Vector3.one * 0.8f;
            // Çekiç bu vitrinde yok: Mira fener tutar.
            Object.DestroyImmediate(go.transform.Find("KokCekici").gameObject);
            var kanvas = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/Materials/Savas06/MatSavas06_MiraKanvas.mat");
            var isikMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/Materials/Savas06/MatSavas06_MiraIsik.mat");
            foreach (var r in go.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                r.sharedMaterials = r.sharedMaterials.Length > 1 ? new[] { kanvas, isikMat } : new[] { kanvas };
                r.updateWhenOffscreen = true;
            }
            var ctrl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/Glowbite/Animations/Savas06/AC_MiraSavas06.controller");
            AnimationClip atis = ctrl.animationClips.First(c => c.name == "Shoot");
            atis.SampleAnimation(go, atis.length * 0.45f);
            var an = go.GetComponent<Animator>();
            if (an != null) { an.runtimeAnimatorController = ctrl; an.enabled = false; }

            Disk(kok, "TemasGolge", AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/Materials/Savas06/MatSavas06_TemasGolge.mat"),
                yer + Vector3.up * 0.1f, new Vector2(0.9f, 0.74f));

            // İnce koyu pirinç el feneri: sap, ağza doğru açılan başlık, mercek.
            Transform el = go.GetComponentsInChildren<Transform>().First(t => t.name == "Hand.R");
            Vector3 ileri = Quaternion.AngleAxis(12f, kok.right) * kok.forward;
            Quaternion yon = Quaternion.FromToRotation(Vector3.up, ileri);
            Vector3 p = el.position + ileri * 0.04f;
            Parca(kok, "FenerSap", MeshKaydet("FenerSap", Prizma(8, 0.034f, 0.034f, 0.3f)), _fenerPirinc, p - ileri * 0.11f, yon, Vector3.one);
            Parca(kok, "FenerDip", MeshKaydet("FenerDip", Prizma(8, 0.048f, 0.048f, 0.04f)), _pirinc, p - ileri * 0.13f, yon, Vector3.one, false);
            Parca(kok, "FenerBaslik", MeshKaydet("FenerBaslik", Prizma(8, 0.042f, 0.088f, 0.13f)), _fenerPirinc, p + ileri * 0.18f, yon, Vector3.one);
            Parca(kok, "FenerAgiz", Halka("FenerAgiz", 0.096f, 0.07f, 0.03f), _pirinc, p + ileri * 0.3f, yon, Vector3.one, false);
            Parca(kok, "FenerMercek", MeshKaydet("FenerMercek", Prizma(8, 0.07f, 0.07f, 0.012f)), _cekirdek, p + ileri * 0.306f, yon, Vector3.one, false);
            var ucu = Grup("FenerUcu", kok);
            ucu.position = p + ileri * 0.33f;
            ucu.rotation = kok.rotation;
            Parilti(kok, "FenerParilti", _hale, ucu.position + ileri * 0.02f, 0.62f);

            var isik = new GameObject("MiraIsik").AddComponent<Light>();
            isik.transform.SetParent(kok, false);
            isik.transform.localPosition = new Vector3(0.25f, 1.55f, -0.1f);
            isik.type = LightType.Point;
            isik.color = Renk(1f, 0.82f, 0.52f);
            isik.intensity = 1.3f;
            isik.range = 2.7f;
            return kok;
        }

        private static Material Kitin(string tur, bool pusuda)
        {
            var kaynak = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/Materials/Dusman/Mat_" + tur + "_URP.mat");
            return Mat("Kitin_" + tur + (pusuda ? "_Pusu" : ""), "Glowbite/GorselLabKitin", m => KitinAyarla(m, kaynak, pusuda));
        }

        private static void KitinAyarla(Material m, Material kaynak, bool pusuda)
        {
            // Opsidyen lacivert / derin mor saten; renk yalnız gözde ve kabuk kenarında.
            m.CopyPropertiesFromMaterial(kaynak);
            m.SetColor("_KoyuRenk", Renk(0.035f, 0.040f, 0.095f));
            m.SetColor("_BaseColor", Renk(0.105f, 0.085f, 0.205f));
            m.SetFloat("_Smoothness", 0.3f);
            m.SetFloat("_LosTaban", 0.08f);
            m.SetColor("_KenarRenk", Renk(0.33f, 0.15f, 0.52f));
            m.SetFloat("_KenarGuc", pusuda ? 0.45f : 0.75f);
            Color goz = pusuda ? Renk(1.35f, 0.04f, 0.45f) : Renk(2.0f, 0.06f, 0.6f);
            m.SetColor("_EmissionColor", goz);
            m.SetColor("_GozRenk", goz);
        }

        private static GameObject Bocek(Transform ust, string tur, Vector3 yer, Vector3 bakis, float olcek, bool pusuda, string klip, float an01)
        {
            var on = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Glowbite/Prefabs3D/Dusman/PF_" + tur + "_Bocek.prefab");
            var go = (GameObject)PrefabUtility.InstantiatePrefab(on, ust.gameObject.scene);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            go.name = "Bocek_" + tur + (pusuda ? "_Pusu" : "");
            go.transform.SetParent(ust, false);
            foreach (MonoBehaviour mb in go.GetComponents<MonoBehaviour>()) Object.DestroyImmediate(mb);
            Vector3 d = bakis - yer;
            d.y = 0f;
            go.transform.position = yer;
            go.transform.rotation = Quaternion.LookRotation(d.normalized, Vector3.up);
            go.transform.localScale = Vector3.one * olcek;

            Material kitin = Kitin(tur, pusuda);
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>())
            {
                // Kabuktaki düz çizgi ve kor çekirdek bu vitrinde yok.
                if (r.name == "Sus_KabukCizgi" || r.name == "Sus_KorCekirdek") { Object.DestroyImmediate(r.gameObject); continue; }
                if (r.name == "Sus_TemasGolge") continue;
                r.sharedMaterials = Enumerable.Repeat(kitin, r.sharedMaterials.Length).ToArray();
                if (r is SkinnedMeshRenderer s) s.updateWhenOffscreen = true;
            }
            var anim = go.GetComponentInChildren<Animator>();
            if (anim != null && anim.runtimeAnimatorController != null)
            {
                AnimationClip c = anim.runtimeAnimatorController.animationClips.FirstOrDefault(x => x.name.EndsWith(klip));
                if (c != null) c.SampleAnimation(anim.gameObject, c.length * an01);
            }
            return go;
        }

        private static LineRenderer Cizgi(Transform ust, string ad, Material m, Vector3[] yol, AnimationCurve en, Color bas, Color son)
        {
            var g = new GameObject(ad);
            g.transform.SetParent(ust, true);
            var l = g.AddComponent<LineRenderer>();
            l.useWorldSpace = true;
            l.positionCount = yol.Length;
            l.SetPositions(yol);
            l.widthCurve = en;
            l.startColor = bas;
            l.endColor = son;
            l.numCapVertices = 2;
            l.sharedMaterial = m;
            l.shadowCastingMode = ShadowCastingMode.Off;
            l.receiveShadows = false;
            return l;
        }

        private static Vector3 Ileri(Transform mira, float uzaklik, float aci) => mira.position + Quaternion.Euler(0f, aci, 0f) * mira.forward * uzaklik;

        private static Transform Bocekler(Transform ust, Transform mira)
        {
            // Vurulan: fener konisinin içinde, arkın ucunda.
            GameObject hedef = Bocek(ust, "Kosucu", Ileri(mira, 2.75f, 14f), mira.position, 1.5f, false, "Hit", 0.45f);
            Bocek(ust, "Kabuk", Ileri(mira, 4.55f, -15f), mira.position, 1.35f, false, "walk_normal", 0.3f);
            Bocek(ust, "Kazici", Ileri(mira, 4.9f, 20f), mira.position, 1.4f, false, "walk_normal", 0.65f);
            // Fener dışında, yan karanlıkta pusuda.
            Bocek(ust, "Kabuk", new Vector3(-3.0f, 0.02f, -0.5f), new Vector3(0f, 0f, -3.5f), 1.2f, true, "idle", 0.2f);
            Bocek(ust, "Kazici", new Vector3(2.5f, 0.02f, -5.7f), mira.position, 1.25f, true, "idle", 0.6f);
            return hedef.transform;
        }

        /// <summary>Fenerin ağzından yere açılan toplamalı hava hüzmesi: iki yumuşak katman.</summary>
        private static void Huzme(Transform mira, Vector3 uc)
        {
            const int en = 24, boy = 12;
            var v = new List<Vector3>();
            var c = new List<Color>();
            var t = new List<int>();
            var katmanlar = new[] { new Vector3(0.07f, 1f, 0.15f), new Vector3(0.62f, 0.62f, 0.08f) };
            foreach (Vector3 kt in katmanlar)
            {
                int taban = v.Count;
                for (int i = 0; i <= en; i++)
                {
                    float yan = i * 2f / en - 1f;
                    Vector3 uzak = mira.position + Quaternion.Euler(0f, yan * FenerYariAci * kt.y, 0f) * mira.forward * 5.4f;
                    uzak.y = kt.x;
                    for (int j = 0; j <= boy; j++)
                    {
                        float u = j / (float)boy;
                        v.Add(Vector3.Lerp(uc, uzak, u));
                        float a = kt.z * Mathf.Pow(1f - u, 1.35f) * Mathf.SmoothStep(0f, 1f, u * 9f) * (1f - Mathf.Pow(Mathf.Abs(yan), 4f));
                        c.Add(new Color(1f, 1f, 1f, a));
                        if (i == en || j == boy) continue;
                        int n = taban + i * (boy + 1) + j;
                        t.Add(n); t.Add(n + boy + 1); t.Add(n + 1); t.Add(n + 1); t.Add(n + boy + 1); t.Add(n + boy + 2);
                    }
                }
            }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetColors(c);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            Parca(mira, "Huzme", MeshKaydet("Huzme", m), _huzme, Vector3.zero, Quaternion.identity, Vector3.one, false);
        }

        private static void Aksiyon(Transform ust, Vector3 uc, Transform hedef)
        {
            Vector3 carpma = hedef.position + Vector3.up * 0.5f + (uc - hedef.position).normalized * 0.34f;
            Vector3 yon = (carpma - uc).normalized, sag = Vector3.Cross(Vector3.up, yon).normalized;

            const int n = 16;
            var yol = new Vector3[n + 1];
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n, zarf = Mathf.Sin(Mathf.PI * u);
                float kirik = i == 0 || i == n ? 0f : (i % 2 == 0 ? 1f : -1f) * Rast(0.03f, 0.13f);
                yol[i] = Vector3.Lerp(uc, carpma, u) + Vector3.up * (0.16f * zarf + kirik * 0.6f * zarf) + sag * (kirik * zarf);
            }
            Color camgobegi = Renk(0.55f, 1f, 1f, 1f), altin = Renk(1f, 0.82f, 0.45f, 1f);
            Cizgi(ust, "ArkHale", _arkHale, yol, AnimationCurve.EaseInOut(0f, 0.05f, 1f, 0.11f), Renk(1f, 1f, 1f, 0.26f), Renk(1f, 1f, 1f, 0.38f));
            Cizgi(ust, "ArkCekirdek", _arkCekirdek, yol, new AnimationCurve(new Keyframe(0f, 0.020f), new Keyframe(0.6f, 0.034f), new Keyframe(1f, 0.024f)), altin, camgobegi);
            // İki kısa çatal.
            foreach (var (kok, taraf) in new[] { (6, 1f), (11, -1f) })
            {
                Vector3 a = yol[kok], b = a + yon * 0.22f + sag * (0.2f * taraf) + Vector3.up * 0.07f, c = b + yon * 0.17f + sag * (0.05f * taraf) - Vector3.up * 0.06f;
                Cizgi(ust, "ArkCatal", _arkCekirdek, new[] { a, b, c }, AnimationCurve.Linear(0f, 0.012f, 1f, 0.001f), camgobegi, Renk(0.55f, 1f, 1f, 0.3f));
            }

            // Kabuğu saran üç kısa dal: böceğin pozlanmış sırtını izler.
            var govde = hedef.GetComponentInChildren<SkinnedMeshRenderer>();
            var pisirilen = new Mesh();
            govde.BakeMesh(pisirilen, true);
            Vector3[] kose = pisirilen.vertices.Select(p => govde.transform.TransformPoint(p)).ToArray();
            Object.DestroyImmediate(pisirilen);
            Vector3 Sirt(Vector3 p)
            {
                float tepe = float.MinValue;
                foreach (Vector3 q in kose)
                {
                    float dx = q.x - p.x, dz = q.z - p.z;
                    if (dx * dx + dz * dz < 0.13f * 0.13f) tepe = Mathf.Max(tepe, q.y);
                }
                if (tepe > float.MinValue) p.y = tepe + 0.035f;
                return p;
            }
            Vector3 duz = new Vector3(yon.x, 0f, yon.z).normalized;
            foreach (Vector2 dal in new[] { new Vector2(0.95f, 0.04f), new Vector2(0.55f, 0.46f), new Vector2(0.46f, -0.50f) })
            {
                const int parca = 6;
                var p = new Vector3[parca + 1];
                p[0] = carpma;
                Vector3 son = carpma + duz * dal.x + sag * dal.y;
                for (int i = 1; i <= parca; i++)
                {
                    float u = i / (float)parca;
                    Vector3 q = Vector3.Lerp(carpma, son, u) + sag * ((i % 2 == 0 ? 1f : -1f) * Rast(0.035f, 0.085f));
                    q.y = Mathf.Lerp(carpma.y, hedef.position.y + 0.15f, u);
                    p[i] = Sirt(q);
                }
                Cizgi(ust, "ArkDal", _arkCekirdek, p, AnimationCurve.Linear(0f, 0.023f, 1f, 0.004f), camgobegi, Renk(0.55f, 1f, 1f, 0.6f));
            }

            // Keskin nokta kıvılcımlar: hepsi tek mesh.
            Mesh nokta = Elmas("Nokta", 0.5f, 1f, Color.white);
            var noktalar = new List<CombineInstance>();
            for (int i = 0; i < 11; i++)
            {
                Vector3 d = new Vector3(Rast(-1f, 1f), Rast(-0.1f, 1f), Rast(-1f, 1f)).normalized;
                float uzak = Rast(0.17f, 0.52f), boy = Rast(0.022f, 0.042f);
                noktalar.Add(new CombineInstance { mesh = nokta, transform = Matrix4x4.TRS(carpma + d * uzak, Quaternion.FromToRotation(Vector3.up, d), new Vector3(boy, boy * 1.7f, boy)) });
            }
            var kivilcimlar = new Mesh();
            kivilcimlar.CombineMeshes(noktalar.ToArray(), true, true);
            Parca(ust, "Kivilcimlar", MeshKaydet("Kivilcimlar", kivilcimlar), _kivilcim, Vector3.zero, Quaternion.identity, Vector3.one, false);
            Parilti(ust, "CarpmaParilti", Hale("CarpmaHale", Renk(0.35f, 1.1f, 1.45f, 0.4f)), carpma, 0.5f);
            ZeminParilti(new Vector3(carpma.x, 0.08f, carpma.z), 1.15f, new Color(0.15f, 0.65f, 0.95f, 0.17f));
        }

        // ---------------------------------------------------------------- Kamera, ışık, hacim

        private const float KameraEgim = 42f, KameraSapma = -15f, KameraAcisi = 33f, KameraUzaklik = 39f;
        private static readonly Vector3 KameraOdak = new Vector3(-0.75f, 0.6f, 1.9f);
        private static readonly Color GeceRengi = new Color(0.022f, 0.040f, 0.048f);

        private static void Kamera()
        {
            var cam = new GameObject("OyunKamerasi").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.fieldOfView = KameraAcisi;
            cam.nearClipPlane = 0.5f;
            cam.farClipPlane = 120f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = GeceRengi;
            cam.allowMSAA = false;
            cam.transform.rotation = Quaternion.Euler(KameraEgim, KameraSapma, 0f);
            cam.transform.position = KameraOdak - cam.transform.forward * KameraUzaklik;
            UniversalAdditionalCameraData d = cam.GetUniversalAdditionalCameraData();
            d.renderPostProcessing = true;
            d.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            cam.gameObject.AddComponent<AudioListener>();
        }

        private static void Isik()
        {
            var ay = new GameObject("AyIsigi").AddComponent<Light>();
            ay.type = LightType.Directional;
            ay.color = Renk(0.72f, 0.83f, 0.97f);
            ay.intensity = 1.25f;
            ay.shadows = LightShadows.Soft;
            ay.shadowStrength = 0.8f;
            ay.transform.rotation = Quaternion.Euler(46f, 34f, 0f);
            RenderSettings.sun = ay;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = Renk(0.175f, 0.23f, 0.29f);
            RenderSettings.ambientEquatorColor = Renk(0.115f, 0.155f, 0.19f);
            RenderSettings.ambientGroundColor = Renk(0.055f, 0.072f, 0.076f);
            RenderSettings.skybox = null;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = GeceRengi;
            RenderSettings.fogDensity = 0.0085f;
        }

        private static void Hacim()
        {
            const string yol = Kok + "GorselLab_Volume.asset";
            var p = AssetDatabase.LoadAssetAtPath<VolumeProfile>(yol);
            if (p == null)
            {
                p = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(p, yol);
            }
            T Al<T>() where T : VolumeComponent
            {
                if (p.TryGet(out T c)) return c;
                c = p.Add<T>(true);
                AssetDatabase.AddObjectToAsset(c, p);
                return c;
            }
            var v = Al<Vignette>();
            v.color.Override(Renk(0.006f, 0.018f, 0.022f));
            v.intensity.Override(0.38f);
            v.smoothness.Override(0.55f);
            var b = Al<Bloom>();
            b.threshold.Override(1.45f);
            b.intensity.Override(0.14f);
            b.clamp.Override(2f);
            b.highQualityFiltering.Override(false);
            var c2 = Al<ColorAdjustments>();
            c2.contrast.Override(12f);
            c2.saturation.Override(4f);
            EditorUtility.SetDirty(p);

            var vol = new GameObject("GlobalVolume").AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = p;
        }

        // ---------------------------------------------------------------- HUD

        private static void HudKopyala(Scene lab)
        {
            Scene savas = EditorSceneManager.OpenScene(SavasSahnesi, OpenSceneMode.Additive);
            try
            {
                GameObject kaynak = savas.GetRootGameObjects().First(g => g.name == "SavasCanvas");
                GameObject hud = Object.Instantiate(kaynak);
                hud.name = "HudOnizleme";
                SceneManager.MoveGameObjectToScene(hud, lab);
                Transform guvenli = hud.transform.Find("SafeArea");
                foreach (string ad in new[] { "DuraklatPanel", "KartSecimPaneli", "SonucPaneli", "HudKatman/BossPanel" })
                {
                    Transform t = guvenli != null ? guvenli.Find(ad) : null;
                    if (t != null) Object.DestroyImmediate(t.gameObject);
                }
                foreach (MonoBehaviour mb in hud.GetComponentsInChildren<MonoBehaviour>(true))
                {
                    if (mb == null) continue;
                    string ns = mb.GetType().Namespace ?? "";
                    if (ns.StartsWith("Glowbite")) Object.DestroyImmediate(mb);
                }
                Canvas canvas = hud.GetComponent<Canvas>();
                canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            }
            finally
            {
                EditorSceneManager.CloseScene(savas, true);
                SceneManager.SetActiveScene(lab);
            }
        }

        // ---------------------------------------------------------------- Kare ve denetim

        [MenuItem("Glowbite/GorselLab/2 Kareleri Al")]
        public static void KareAl()
        {
            if (SceneManager.GetActiveScene().path != Sahne) EditorSceneManager.OpenScene(Sahne, OpenSceneMode.Single);
            var sahne = Object.FindAnyObjectByType<GorselLabSahne>();
            sahne.Uygula();
            Camera cam = Camera.main;
            Canvas hud = Object.FindAnyObjectByType<Canvas>();
            Directory.CreateDirectory("GorselKanit/GorselLab");

            int kalite = QualitySettings.GetQualityLevel();
            int mobil = Array.IndexOf(QualitySettings.names, "Mobile");
            Vector3 yer = cam.transform.position;
            Quaternion donus = cam.transform.rotation;
            float fov = cam.fieldOfView;
            try
            {
                if (mobil >= 0) QualitySettings.SetQualityLevel(mobil, true);
                Cek(cam, hud, "GorselKanit/GorselLab/GorselLab_01_Genel.png");

                // İkinci açı: merdiven, kaide ve böcek/fener karşıtlığı.
                cam.fieldOfView = 32f;
                cam.transform.rotation = Quaternion.Euler(37f, -28f, 0f);
                cam.transform.position = new Vector3(-0.75f, 0.8f, 0.9f) - cam.transform.forward * 29f;
                // Kameraya dönük diskler ikinci açıya çevrilir.
                foreach (Renderer r in Object.FindObjectsByType<Renderer>())
                    if (r.name.EndsWith("Parilti") || r.name == "Hale") r.transform.rotation = cam.transform.rotation;
                hud.gameObject.SetActive(false);
                Cek(cam, null, "GorselKanit/GorselLab/GorselLab_02_Detay.png");
            }
            finally
            {
                foreach (Renderer r in Object.FindObjectsByType<Renderer>())
                    if (r.name.EndsWith("Parilti") || r.name == "Hale") r.transform.rotation = donus;
                if (hud != null) hud.gameObject.SetActive(true);
                cam.transform.SetPositionAndRotation(yer, donus);
                cam.fieldOfView = fov;
                QualitySettings.SetQualityLevel(kalite, true);
            }
            Debug.Log("GORSELLAB: iki kare yazildi -> GorselKanit/GorselLab");
        }

        private static void Cek(Camera cam, Canvas hud, string yol)
        {
            var rt = new RenderTexture(1080, 1920, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            RenderMode eskiMod = hud != null ? hud.renderMode : RenderMode.ScreenSpaceOverlay;
            try
            {
                cam.targetTexture = rt;
                if (hud != null)
                {
                    hud.renderMode = RenderMode.ScreenSpaceCamera;
                    hud.worldCamera = cam;
                    hud.planeDistance = 1f;
                    Canvas.ForceUpdateCanvases();
                }
                var istek = new RenderPipeline.StandardRequest { destination = rt };
                RenderPipeline.SubmitRenderRequest(cam, istek);
                RenderPipeline.SubmitRenderRequest(cam, istek);
                RenderTexture.active = rt;
                var tex = new Texture2D(1080, 1920, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 1080, 1920), 0, 0);
                tex.Apply();
                File.WriteAllBytes(yol, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
            }
            finally
            {
                RenderTexture.active = null;
                cam.targetTexture = null;
                if (hud != null) { hud.renderMode = eskiMod; hud.worldCamera = null; }
                rt.Release();
                Object.DestroyImmediate(rt);
            }
        }

        [MenuItem("Glowbite/GorselLab/3 Materyal Denetimi")]
        public static void Denetle()
        {
            int bozuk = 0, cizici = 0;
            long ucgen = 0;
            foreach (Renderer r in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
            {
                cizici++;
                foreach (Material m in r.sharedMaterials)
                    if (m == null || m.shader == null || !m.shader.isSupported || m.shader.name == "Hidden/InternalErrorShader" || ShaderUtil.ShaderHasError(m.shader))
                    {
                        bozuk++;
                        Debug.LogWarning("GORSELLAB bozuk materyal: " + r.name + " / " + (m != null ? m.name : "bos"));
                    }
                Mesh mesh = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent(out MeshFilter f) ? f.sharedMesh : null;
                if (mesh != null)
                    for (int i = 0; i < mesh.subMeshCount; i++) ucgen += mesh.GetIndexCount(i) / 3;
            }
            Debug.Log($"GORSELLAB denetim: cizici={cizici} ucgen={ucgen} bozukMateryal={bozuk} isik={Object.FindObjectsByType<Light>(FindObjectsInactive.Include).Length}");
        }
    }
}

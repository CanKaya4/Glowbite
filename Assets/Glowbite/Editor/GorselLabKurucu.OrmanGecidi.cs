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
    /// Oynanabilir <c>OrmanGecidi_Savas.unity</c>: çevre, ışık ve materyal vitrinle aynı koddan gelir;
    /// HUD, oyuncu, ses ve savaş bağları savaş sahnesinin kopyasından. Vitrin sahnesine ve savaş sahnesine yazmaz.
    /// </summary>
    public static partial class GorselLabKurucu
    {
        private const string OrmanSahne = "Assets/Glowbite/Scenes/OrmanGecidi_Savas.unity";
        private const string OrmanKok = "Assets/Glowbite/OrmanGecidi/";
        private const string OrmanKanit = "GorselKanit/OrmanGecidi/";

        // Bölge sınırları (z): alt avlu, merdiven/orta, üst teras.
        private const float OrtaZ = 1.5f, UstZ = 6.4f;
        // Kameranın kural olarak görebileceği en geniş açı (yarım): 9:21 ekran ve küçük pay dahil.
        private const float GorusDikey = 22f, GorusYatay = 11.8f;
        private const float OyunOdakOfseti = 10.6f;

        [MenuItem("Glowbite/OrmanGecidi/1 Bocekleri Hazirla")]
        public static void OrmanBocekleri()
        {
            foreach (string k in new[] { "Materials", "Meshes", "Prefabs", "Textures" }) Directory.CreateDirectory(OrmanKok + k);
            AssetDatabase.Refresh();
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanBocekler.asset");
            // Vitrindeki ölçekler; Bit küçük, Anaç iri. Üçgen hedefi ekrandaki ~100 piksellik gövdeye göredir.
            BocekHazirla(kap, "Kosucu", "Kosucu", 1.55f, 2100);
            BocekHazirla(kap, "Kabuk", "Kabuk", 1.55f, 2500);
            BocekHazirla(kap, "Kazici", "Kazici", 1.5f, 1900);
            BocekHazirla(kap, "Anac", "Anac", 1.95f, 2500);
            BocekHazirla(kap, "Kazici", "Bit", 1.08f, 1200);
            EditorUtility.SetDirty(kap);
            AssetDatabase.SaveAssets();
            Rapor("ORMAN: bocekler hazir");
        }

        [MenuItem("Glowbite/OrmanGecidi/2 Sahneyi Kur")]
        public static void OrmanKur()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("ORMAN: Play modunda kurulmaz."); return; }
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene s = SceneManager.GetSceneAt(i);
                if (s.isDirty && s.path.Length > 0 && s.path != OrmanSahne) { Debug.LogError("ORMAN: kaydedilmemis sahne var: " + s.path); return; }
            }

            _r = new System.Random(7);
            _ot = new System.Random(31);
            _caliSira = 0;
            ZeminSifirla();

            // Savaş sahnesinin kopyası: "farklı kaydet" sonrası kaynak dosyaya dokunulmaz.
            Scene sahne = EditorSceneManager.OpenScene(SavasSahnesi, OpenSceneMode.Single);
            EditorSceneManager.SaveScene(sahne, OrmanSahne);
            sahne = SceneManager.GetActiveScene();
            foreach (string ad in new[] { "GlobalVolume", "SeraAnaIsik", "SeraDolguIsik", "Katman_Sera", "Katman_Zemin", "Katman_ZeminIsigi", "Katman_Dekor" })
                Object.DestroyImmediate(sahne.GetRootGameObjects().First(g => g.name == ad));

            Materyaller();
            Transform harita = Grup("Harita", null);
            AltPatika(Grup("AltPatika", harita));
            MerdivenVeTeras(Grup("MerdivenTeras", harita));
            Kemer(Grup("Kemer", harita));
            Ucurum(Grup("Ucurum", harita));
            Orman3B(Grup("Orman", harita));
            var zerreler = new List<Transform>();
            Transform jenerator = Grup("Jenerator", null);
            Jenerator(jenerator, new Vector3(-1.7f, Teras, 9f), zerreler);
            BakirBoru(Grup("BakirHat", null));
            Isik();
            Hacim();

            BolgelereAyir(sahne);
            ZeminKur(Grup("ZeminIsiklari", null));
            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanCevre.asset");
            foreach (Mesh m in sahne.GetRootGameObjects().SelectMany(g => g.GetComponentsInChildren<MeshFilter>(true))
                         .Select(f => f.sharedMesh).Where(m => m != null && !AssetDatabase.Contains(m)).Distinct().ToList())
                AssetDatabase.AddObjectToAsset(m, kap);
            EditorUtility.SetDirty(kap);

            Bagla(sahne, jenerator, zerreler);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne, OrmanSahne);
            ButunlukKur();
            CaliKur();
            Rapor("ORMAN: sahne kuruldu -> " + OrmanSahne);
        }

        private static void Rapor(string s)
        {
            Debug.LogFormat(LogType.Log, LogOption.NoStacktrace, null, "{0}", s);
            File.AppendAllText("Temp/OrmanRapor.txt", s + "\n");
        }

        // ---------------------------------------------------------------- Üç bölge ve üçgen budama

        private static void BolgelereAyir(Scene sahne)
        {
            GameObject[] kokler = { Kokte(sahne, "Harita"), Kokte(sahne, "Jenerator"), Kokte(sahne, "BakirHat") };
            foreach (Transform t in kokler.SelectMany(k => k.GetComponentsInChildren<Transform>(true)).ToList())
                if (t != null && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))
                    PrefabUtility.UnpackPrefabInstance(t.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);

            var cizici = kokler.SelectMany(k => k.GetComponentsInChildren<MeshRenderer>())
                .Where(r => !(r.name.EndsWith("Parilti") || r.name == "Hale" || r.name == "AltinToz")).ToList();
            long once = cizici.Sum(r => Ucgen(r.GetComponent<MeshFilter>().sharedMesh));

            // Aşırı sık otlar: her üç öbekten biri kalkar (sıra sabit, sonuç her kurulumda aynı).
            int ot = 0;
            foreach (MeshRenderer r in cizici.Where(r => r.sharedMaterial == _egrelti).ToList())
                if (ot++ % 3 == 1) { cizici.Remove(r); Object.DestroyImmediate(r.gameObject); }

            Transform kok = Grup("Cevre", null);
            Transform[] bolge = { Grup("Bolge1_AltAvlu", kok), Grup("Bolge2_Merdiven", kok), Grup("Bolge3_UstTeras", kok) };
            var parcalar = new List<(MeshRenderer r, Mesh m)>();
            foreach (var grup in cizici.GroupBy(r => (b: r.bounds.center.z < OrtaZ ? 0 : r.bounds.center.z < UstZ ? 1 : 2, r.sharedMaterial, r.shadowCastingMode)).ToList())
            {
                var birlesim = new List<CombineInstance>();
                foreach (MeshRenderer r in grup)
                {
                    Mesh kaynak = r.GetComponent<MeshFilter>().sharedMesh;
                    for (int i = 0; i < kaynak.subMeshCount; i++)
                        birlesim.Add(new CombineInstance { mesh = kaynak, subMeshIndex = i, transform = r.transform.localToWorldMatrix });
                }
                var m = new Mesh { name = bolge[grup.Key.b].name + "_" + grup.Key.sharedMaterial.name, indexFormat = IndexFormat.UInt32 };
                m.CombineMeshes(birlesim.ToArray(), true, true);
                GameObject go = Parca(bolge[grup.Key.b], m.name, m, grup.Key.sharedMaterial, Vector3.zero, Quaternion.identity, Vector3.one, grup.Key.shadowCastingMode != ShadowCastingMode.Off);
                parcalar.Add((go.GetComponent<MeshRenderer>(), m));
            }
            // Boşalan modeller silinir; ışık, hale ve toz yerinde kalır.
            foreach (MeshRenderer r in cizici) Object.DestroyImmediate(r.gameObject);
            Object.DestroyImmediate(kokler[0]);
            Object.DestroyImmediate(kokler[2]);

            double bas = EditorApplication.timeSinceStartup;
            GorunmeyeniBuda(parcalar);
            Rapor("ORMAN: budama " + (EditorApplication.timeSinceStartup - bas).ToString("0") + " sn");
            long sonra = parcalar.Sum(p => Ucgen(p.r.GetComponent<MeshFilter>().sharedMesh));
            Rapor($"ORMAN: statik ucgen {once} -> {sonra}, cizici {parcalar.Count}; " +
                      string.Join(", ", bolge.Select(b => b.name + "=" + b.GetComponentsInChildren<MeshFilter>().Sum(f => Ucgen(f.sharedMesh)))));
        }

        /// <summary>
        /// Oyun kamerasının açısı sabittir. Mira'nın gezebileceği her yerden bakılıp hiç görülmeyen üçgen atılır
        /// (alt yüzler, arka yüzler, taşın içinde kalanlar). Gölge düşüren mesh'te aya açık yüzler de korunur.
        /// </summary>
        private static void GorunmeyeniBuda(List<(MeshRenderer r, Mesh m)> parcalar)
        {
            Quaternion bakis = Quaternion.Euler(KameraEgim, KameraSapma, 0f);
            Vector3 ileri = bakis * Vector3.forward, yatay = Quaternion.Euler(0f, KameraSapma, 0f) * Vector3.forward, ay = -(Quaternion.Euler(46f, 34f, 0f) * Vector3.forward);
            var kameralar = new List<Vector3>();
            for (float z = -16f; z <= 16f; z += 2.5f)
                foreach (float x in new[] { -4f, 0f, 4f })
                {
                    float y = z < 2f ? 0.3f : z > 5.3f ? 2.1f : Mathf.Lerp(0.3f, 2.1f, (z - 2f) / 3.3f);
                    // Odak, Mira'nın 3–6 birim önünde gezer (takip gecikmesi dahil).
                    kameralar.Add(new Vector3(x, y, z) + yatay * 4.3f - ileri * KameraUzaklik);
                }

            bool eskiArka = Physics.queriesHitBackfaces;
            var carpan = new List<MeshCollider>();
            try
            {
                Physics.queriesHitBackfaces = true;
                foreach (var (r, m) in parcalar)
                {
                    if (r.sharedMaterial.shader.name == "Glowbite/GorselLabIsik") continue;
                    var c = r.gameObject.AddComponent<MeshCollider>();
                    c.sharedMesh = m;
                    carpan.Add(c);
                }
                Physics.SyncTransforms();

                Quaternion ters = Quaternion.Inverse(bakis);
                float tanX = Mathf.Tan(GorusYatay * Mathf.Deg2Rad), tanY = Mathf.Tan(GorusDikey * Mathf.Deg2Rad);
                bool Acik(Vector3 p, Vector3 n, Vector3 yon, float uzak) => !Physics.Raycast(p + n * 0.006f + yon * 0.006f, yon, uzak);
                foreach (var (r, m) in parcalar)
                {
                    if (r.sharedMaterial.shader.name == "Glowbite/GorselLabIsik") continue;
                    bool golge = r.shadowCastingMode != ShadowCastingMode.Off;
                    Vector3[] v = m.vertices;
                    int[] t = m.triangles;
                    var kalan = new List<int>(t.Length);
                    for (int i = 0; i < t.Length; i += 3)
                    {
                        Vector3 a = v[t[i]], b = v[t[i + 1]], c = v[t[i + 2]], n = Vector3.Cross(b - a, c - a);
                        if (n.sqrMagnitude < 1e-14f) continue;
                        n.Normalize();
                        // Büyük üçgende daha sık örnek: ucundan görünen taş delik bırakmaz.
                        float boy = Mathf.Max((b - a).magnitude, (c - b).magnitude, (a - c).magnitude);
                        int bol = boy < 0.35f ? 2 : boy < 1.2f ? 3 : Mathf.Min(14, Mathf.CeilToInt(boy / 0.35f));
                        bool gorunur = false;
                        for (int s = 0; s <= bol && !gorunur; s++)
                            for (int q = 0; q <= bol - s && !gorunur; q++)
                            {
                                float u = Mathf.Lerp(0.04f, 0.92f, s / (float)bol), w = Mathf.Lerp(0.04f, 0.92f, q / (float)bol);
                                if (u + w > 0.97f) { float k = 0.97f / (u + w); u *= k; w *= k; }
                                Vector3 p = a + (b - a) * u + (c - a) * w;
                                foreach (Vector3 kam in kameralar)
                                {
                                    Vector3 d = kam - p;
                                    if (Vector3.Dot(n, d) <= 0f) continue;
                                    Vector3 y = ters * -d;
                                    if (Mathf.Abs(y.x) > y.z * tanX || Mathf.Abs(y.y) > y.z * tanY) continue;
                                    if (Acik(p, n, d.normalized, 60f)) { gorunur = true; break; }
                                }
                                if (!gorunur && golge && Vector3.Dot(n, ay) > 0f && Acik(p, n, ay, 40f)) gorunur = true;
                            }
                        if (gorunur) { kalan.Add(t[i]); kalan.Add(t[i + 1]); kalan.Add(t[i + 2]); }
                    }
                    r.GetComponent<MeshFilter>().sharedMesh = Sikistir(m, kalan, null);
                }
            }
            finally
            {
                Physics.queriesHitBackfaces = eskiArka;
                foreach (MeshCollider c in carpan) Object.DestroyImmediate(c);
            }
            foreach (var (r, _) in parcalar)
                if (Ucgen(r.GetComponent<MeshFilter>().sharedMesh) == 0) Object.DestroyImmediate(r.gameObject);
            parcalar.RemoveAll(p => p.r == null);
        }

        private static long Ucgen(Mesh m)
        {
            long n = 0;
            for (int i = 0; m != null && i < m.subMeshCount; i++) n += m.GetIndexCount(i) / 3;
            return n;
        }

        /// <summary>Yalnız verilen üçgenlerin köşelerini taşıyan yeni mesh. Kemikli mesh'te ağırlık ve bağ pozu korunur.</summary>
        private static Mesh Sikistir(Mesh kaynak, List<int> ucgen, Matrix4x4[] bagPozu)
        {
            var yeni = new Dictionary<int, int>();
            var sira = new List<int>();
            var t = new int[ucgen.Count];
            for (int i = 0; i < t.Length; i++)
            {
                if (!yeni.TryGetValue(ucgen[i], out int k)) { k = sira.Count; yeni.Add(ucgen[i], k); sira.Add(ucgen[i]); }
                t[i] = k;
            }
            T[] Sec<T>(T[] dizi) => dizi != null && dizi.Length > 0 ? sira.Select(i => dizi[i]).ToArray() : null;
            var m = new Mesh { name = kaynak.name, indexFormat = sira.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
            m.vertices = Sec(kaynak.vertices);
            m.normals = Sec(kaynak.normals);
            m.uv = Sec(kaynak.uv);
            if (bagPozu != null)
            {
                m.boneWeights = Sec(kaynak.boneWeights);
                m.bindposes = bagPozu;
            }
            else if (kaynak.colors.Length > 0) m.colors = Sec(kaynak.colors);
            m.triangles = t;
            m.RecalculateBounds();
            MeshUtility.Optimize(m);
            MeshUtility.SetMeshCompression(m, ModelImporterMeshCompression.Low);
            return m;
        }

        // ---------------------------------------------------------------- Böcek: sade mesh ve organik sırt damarı

        private static void BocekHazirla(GorselLabMeshler kap, string kaynakTur, string ad, float olcek, int hedefUcgen)
        {
            var on = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Glowbite/Prefabs3D/Dusman/PF_" + kaynakTur + "_Bocek.prefab");
            GameObject go = Object.Instantiate(on);
            try
            {
                go.name = "PF_" + ad + "_Orman";
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                go.transform.localScale = Vector3.one;
                foreach (Transform t in go.GetComponentsInChildren<Transform>(true).ToList())
                    if (t != null && t.name.StartsWith("Sus_") && t.name != "Sus_TemasGolge") Object.DestroyImmediate(t.gameObject);

                var govde = go.GetComponentInChildren<SkinnedMeshRenderer>();
                Mesh ham = govde.sharedMesh;
                var poz = new Mesh();
                govde.BakeMesh(poz, true);
                Matrix4x4 d = govde.transform.localToWorldMatrix;
                Vector3[] yer = poz.vertices.Select(p => d.MultiplyPoint3x4(p)).ToArray();
                Vector3[] normal = poz.normals.Select(p => d.MultiplyVector(p).normalized).ToArray();
                Object.DestroyImmediate(poz);

                Texture2D damar = null;
                string damarYolu = OrmanKok + "Textures/T_Damar_" + kaynakTur + ".png";
                float tepe = DamarCiz(damarYolu, yer, normal, ham.uv, ham.triangles, kaynakTur.Length * 1.7f, out float yaricap);
                damar = AssetDatabase.LoadAssetAtPath<Texture2D>(damarYolu);

                Mesh sade = Sadelestir(ham, hedefUcgen);
                sade.name = "Bocek_" + ad;
                AssetDatabase.AddObjectToAsset(sade, kap);
                Bounds sinir = govde.localBounds;
                govde.sharedMesh = sade;
                govde.localBounds = sinir;

                Material kitin = OrmanMat("Kitin_" + kaynakTur, "Glowbite/GorselLabKitin", m =>
                {
                    var kaynak = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/Materials/Dusman/Mat_" + kaynakTur + "_URP.mat");
                    KitinAyarla(m, kaynak, false);
                    // Kopyalama özellik tablosunu kaynağınkiyle değiştirir; shader yeniden bağlanınca damar alanları geri gelir.
                    Shader s = m.shader;
                    m.shader = kaynak.shader;
                    m.shader = s;
                    m.SetTexture("_DamarMap", damar);
                    m.SetColor("_DamarRenk", Renk(0.60f, 0.20f, 1.10f));
                    m.SetColor("_UyariRenk", Renk(0.55f, 0.008f, 0.065f));
                    m.SetFloat("_DamarGuc", 0.82f);
                });
                if (kitin.GetFloat("_DamarGuc") < 0.5f || kitin.GetTexture("_DamarMap") == null) throw new InvalidOperationException("Damar yazilmadi: " + kitin.name);
                govde.sharedMaterials = Enumerable.Repeat(kitin, govde.sharedMaterials.Length).ToArray();

                var k = go.GetComponent<Dusman3DKontrolcu>();
                k.rendererlar = k.rendererlar.Where(r => r != null).ToArray();
                k.damarli = true;
                k.kabukTepe = tepe;
                k.kabukYaricap = yaricap;
                go.transform.localScale = Vector3.one * olcek;
                k.temelOlcek = go.transform.localScale;
                PrefabUtility.SaveAsPrefabAsset(go, OrmanKok + "Prefabs/" + go.name + ".prefab");
                Rapor($"ORMAN bocek {ad}: {ham.triangles.Length / 3} -> {Ucgen(sade)} ucgen, tepe {tepe:0.00}, yaricap {yaricap:0.00}");
            }
            finally { Object.DestroyImmediate(go); }
        }

        /// <summary>
        /// Tüküren: Anaç'ın şişkin karnını küçük ölçekte ve asit yeşili damarla taşır; ayrı mesh üretmez.
        /// Açık Orman sahnesindeki model yuvasına da bağlar, sahnenin kalanına dokunmaz.
        /// </summary>
        [MenuItem("Glowbite/OrmanGecidi/6 Tukureni kur ve bagla")]
        public static void TukurenKur()
        {
            GameObject prefab = TukurenPrefab();
            var yuva = Tek<ModelYuvalari>();
            if (yuva == null || !yuva.gameObject.scene.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");
            Yaz(yuva, ("tukurenPrefab", prefab));
            EditorSceneManager.MarkSceneDirty(yuva.gameObject.scene);
            EditorSceneManager.SaveScene(yuva.gameObject.scene);
        }

        /// <summary>
        /// Altın Ateşböceği: Bit'in gövdesi altın kitinle, yerden biraz yukarıda süzülür; ayrı mesh üretmez.
        /// Açık Orman sahnesindeki model yuvasına bağlar, sahnenin kalanına dokunmaz.
        /// </summary>
        [MenuItem("Glowbite/OrmanGecidi/10 Altin Atesbocegini kur ve bagla")]
        public static void AltinKur()
        {
            var yuva = Tek<ModelYuvalari>();
            if (yuva == null || !yuva.gameObject.scene.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");
            Yaz(yuva, ("altinPrefab", AltinPrefab()));
            EditorSceneManager.MarkSceneDirty(yuva.gameObject.scene);
            EditorSceneManager.SaveScene(yuva.gameObject.scene);
        }

        private static GameObject AltinPrefab()
        {
            GameObject go = PrefabUtility.LoadPrefabContents(OrmanKok + "Prefabs/PF_Bit_Orman.prefab");
            try
            {
                go.name = "PF_AltinBocek_Orman";
                var govde = go.GetComponentInChildren<SkinnedMeshRenderer>();
                Material kaynak = govde.sharedMaterial;
                Material kitin = OrmanMat("Kitin_Altin", "Glowbite/GorselLabKitin", m =>
                {
                    m.CopyPropertiesFromMaterial(kaynak);
                    m.SetColor("_KoyuRenk", Renk(0.30f, 0.13f, 0.02f));
                    m.SetColor("_BaseColor", Renk(0.95f, 0.56f, 0.13f));
                    m.SetColor("_KenarRenk", Renk(1.00f, 0.66f, 0.22f));
                    m.SetFloat("_KenarGuc", 1.1f);
                    m.SetFloat("_LosTaban", 0.42f);
                    m.SetFloat("_Smoothness", 0.55f);
                    m.SetColor("_EmissionColor", Renk(1.60f, 1.10f, 0.40f));
                    m.SetColor("_GozRenk", Renk(1.60f, 1.10f, 0.40f));
                    m.SetColor("_DamarRenk", Renk(1.55f, 0.95f, 0.24f));
                    m.SetColor("_UyariRenk", Renk(1.55f, 0.95f, 0.24f));
                    m.SetFloat("_DamarGuc", 1.1f);
                });
                govde.sharedMaterials = Enumerable.Repeat(kitin, govde.sharedMaterials.Length).ToArray();
                var k = go.GetComponent<Dusman3DKontrolcu>();
                go.transform.localScale = Vector3.one * 1.2f;
                k.temelOlcek = go.transform.localScale;
                // Uçar: gövde temas gölgesinden ayrılır.
                k.animator.transform.localPosition += Vector3.up * 0.26f;
                return PrefabUtility.SaveAsPrefabAsset(go, OrmanKok + "Prefabs/PF_AltinBocek_Orman.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(go); }
        }

        private static GameObject TukurenPrefab()
        {
            GameObject go = PrefabUtility.LoadPrefabContents(OrmanKok + "Prefabs/PF_Anac_Orman.prefab");
            try
            {
                go.name = "PF_Tukuren_Orman";
                var kaynak = AssetDatabase.LoadAssetAtPath<Material>(OrmanKok + "Materials/Orman_Kitin_Anac.mat");
                Material kitin = OrmanMat("Kitin_Tukuren", "Glowbite/GorselLabKitin", m =>
                {
                    m.CopyPropertiesFromMaterial(kaynak);
                    m.SetColor("_DamarRenk", Renk(0.34f, 1.05f, 0.06f));
                    m.SetColor("_UyariRenk", Renk(0.80f, 1.45f, 0.08f));
                });
                var govde = go.GetComponentInChildren<SkinnedMeshRenderer>();
                govde.sharedMaterials = Enumerable.Repeat(kitin, govde.sharedMaterials.Length).ToArray();
                go.transform.localScale = Vector3.one * 1.25f;
                go.GetComponent<Dusman3DKontrolcu>().temelOlcek = go.transform.localScale;
                return PrefabUtility.SaveAsPrefabAsset(go, OrmanKok + "Prefabs/PF_Tukuren_Orman.prefab");
            }
            finally { PrefabUtility.UnloadPrefabContents(go); }
        }

        private static Mesh Sadelestir(Mesh ham, int hedef)
        {
            var m = new Mesh { name = ham.name, indexFormat = IndexFormat.UInt32 };
            m.vertices = ham.vertices;
            m.normals = ham.normals;
            m.uv = ham.uv;
            m.boneWeights = ham.boneWeights;
            m.bindposes = ham.bindposes;
            m.triangles = ham.triangles;
            MeshLodUtility.GenerateMeshLods(m, -1);
            var ucgen = new List<int>();
            using (Mesh.MeshDataArray veri = MeshUtility.AcquireReadOnlyMeshData(m))
            {
                var indis = veri[0].GetIndexData<int>();
                MeshLodRange sec = m.GetLod(0, 0);
                for (int l = 1; l < m.lodCount && sec.indexCount / 3 > hedef * 1.25f; l++) sec = m.GetLod(0, l);
                for (int i = 0; i < sec.indexCount; i++) ucgen.Add(indis[(int)sec.indexStart + i]);
            }
            Mesh sade = Sikistir(m, ucgen, ham.bindposes);
            Object.DestroyImmediate(m);
            return sade;
        }

        /// <summary>
        /// Sırtın üstten görünüşüne kıvrılan bir omurga ve ondan kuyruğa doğru açılan ince dallar çizer, sonucu modelin
        /// kendi UV'sine işler: damar kabuğun kabartısına oturur, düz şerit olmaz. r: çekirdek, g: yumuşak hale.
        /// </summary>
        private static float DamarCiz(string yol, Vector3[] v, Vector3[] n, Vector2[] uv, int[] t, float tohum, out float yaricap)
        {
            const int boy = 512, dilim = 40;
            float zMin = v.Min(p => p.z), zMax = v.Max(p => p.z), dz = (zMax - zMin) / dilim;
            var tepe = new float[dilim];
            foreach (Vector3 p in v)
                if (Mathf.Abs(p.x) < 0.09f)
                {
                    int i = Mathf.Clamp((int)((p.z - zMin) / dz), 0, dilim - 1);
                    tepe[i] = Mathf.Max(tepe[i], p.y);
                }
            float enTepe = tepe.Max();
            float Tepe(float z) => tepe[Mathf.Clamp((int)((z - zMin) / dz), 0, dilim - 1)];
            int bas = Array.FindIndex(tepe, y => y > enTepe * 0.62f), son = Array.FindLastIndex(tepe, y => y > enTepe * 0.62f);
            float z0 = zMin + (bas + 0.5f) * dz, z1 = zMin + (son + 0.2f) * dz;
            // Gövde yarı eni: bacakları dışarıda bırakmak için yalnız yüksek ve yukarı bakan köşeler.
            float[] yanlar = v.Where((p, i) => p.z > z0 && p.z < z1 && n[i].y > 0.35f && p.y > Tepe(p.z) * 0.66f).Select(p => Mathf.Abs(p.x)).OrderBy(x => x).ToArray();
            float en = yanlar.Length > 0 ? yanlar[(int)(yanlar.Length * 0.9f)] : 0.2f;
            yaricap = Mathf.Max(en * 1.25f, 0.24f);

            var parca = new List<(Vector2 a, Vector2 b, float ra, float rb)>();
            Vector2 Omurga_(float s) => new Vector2(en * (0.13f * Mathf.Sin(s * 6.1f + tohum) + 0.06f * Mathf.Sin(s * 15.3f + tohum * 2f)), Mathf.Lerp(z0, z1, s));
            float OmurgaR(float s) => 0.0175f * (0.30f + 0.70f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp(s, 0.02f, 0.98f)), 0.6f));
            for (int i = 0; i < 48; i++) parca.Add((Omurga_(i / 48f), Omurga_((i + 1) / 48f), OmurgaR(i / 48f), OmurgaR((i + 1) / 48f)));
            for (int k = 0; k < 6; k++)
            {
                float s0 = 0.16f + 0.125f * k, yan = k % 2 == 0 ? 1f : -1f, uzun = en * (0.55f + 0.30f * Mathf.Abs(Mathf.Sin(k * 2.3f + tohum)));
                Vector2 b0 = Omurga_(s0);
                Vector2 Dal(float u) => b0 + new Vector2(yan * uzun * u, -0.13f * Mathf.Pow(u, 1.5f) + 0.012f * Mathf.Sin(u * 9f + k));
                for (int i = 0; i < 12; i++) parca.Add((Dal(i / 12f), Dal((i + 1) / 12f), Mathf.Lerp(0.011f, 0.003f, i / 12f), Mathf.Lerp(0.011f, 0.003f, (i + 1) / 12f)));
                // Uçtaki kısa çatal.
                Vector2 c0 = Dal(0.58f), c1 = c0 + new Vector2(yan * uzun * 0.20f, 0.05f);
                parca.Add((c0, c1, 0.0065f, 0.002f));
            }

            var piksel = new Color[boy * boy];
            var dolu = new bool[boy * boy];
            for (int i = 0; i < piksel.Length; i++) piksel[i] = Color.black;
            for (int i = 0; i < t.Length; i += 3)
            {
                Vector2 a = uv[t[i]] * boy, b = uv[t[i + 1]] * boy, c = uv[t[i + 2]] * boy;
                float alan = (b.x - a.x) * (c.y - a.y) - (c.x - a.x) * (b.y - a.y);
                if (Mathf.Abs(alan) < 1e-5f) continue;
                int xa = Mathf.FloorToInt(Mathf.Min(a.x, b.x, c.x)) - 1, xb = Mathf.CeilToInt(Mathf.Max(a.x, b.x, c.x)) + 1;
                int ya = Mathf.FloorToInt(Mathf.Min(a.y, b.y, c.y)) - 1, yb = Mathf.CeilToInt(Mathf.Max(a.y, b.y, c.y)) + 1;
                if (xb - xa > boy || yb - ya > boy) continue;
                float tasma = 1.2f * boy * 0.004f / Mathf.Sqrt(Mathf.Abs(alan));
                for (int y = ya; y <= yb; y++)
                    for (int x = xa; x <= xb; x++)
                    {
                        var p = new Vector2(x + 0.5f, y + 0.5f);
                        float wb = ((p.x - a.x) * (c.y - a.y) - (c.x - a.x) * (p.y - a.y)) / alan, wc = ((b.x - a.x) * (p.y - a.y) - (p.x - a.x) * (b.y - a.y)) / alan, wa = 1f - wb - wc;
                        if (wa < -tasma || wb < -tasma || wc < -tasma) continue;
                        Vector3 yer = v[t[i]] * wa + v[t[i + 1]] * wb + v[t[i + 2]] * wc, nor = (n[t[i]] * wa + n[t[i + 1]] * wb + n[t[i + 2]] * wc).normalized;
                        float ust = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.02f, 0.30f, nor.y)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.50f, 0.66f, yer.y / Mathf.Max(Tepe(yer.z), enTepe * 0.5f)));
                        if (ust <= 0f) continue;
                        float cek = 0f, enYakin = 9f;
                        var q = new Vector2(yer.x, yer.z);
                        foreach (var (pa, pb, ra, rb) in parca)
                        {
                            Vector2 ab = pb - pa;
                            float h = Mathf.Clamp01(Vector2.Dot(q - pa, ab) / Mathf.Max(ab.sqrMagnitude, 1e-9f)), uzak = Vector2.Distance(q, pa + ab * h), r = Mathf.Lerp(ra, rb, h);
                            cek = Mathf.Max(cek, 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(r * 0.45f, r * 1.25f, uzak)));
                            enYakin = Mathf.Min(enYakin, uzak - r * 0.5f);
                        }
                        float hale = Mathf.Exp(-Mathf.Pow(Mathf.Max(enYakin, 0f) / 0.042f, 2f));
                        int j = (y % boy + boy) % boy * boy + (x % boy + boy) % boy;
                        piksel[j] = new Color(Mathf.Max(piksel[j].r, cek * ust), Mathf.Max(piksel[j].g, hale * ust), 0f, 1f);
                        dolu[j] = true;
                    }
            }
            var tex = new Texture2D(boy, boy, TextureFormat.RGB24, false, true);
            tex.SetPixels(piksel);
            File.WriteAllBytes(yol, tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceSynchronousImport);
            var imp = (TextureImporter)AssetImporter.GetAtPath(yol);
            imp.sRGBTexture = false;
            imp.mipmapEnabled = true;
            imp.maxTextureSize = boy;
            imp.textureCompression = TextureImporterCompression.CompressedHQ;
            imp.SaveAndReimport();
            return enTepe;
        }

        // ---------------------------------------------------------------- Oynanış bağları

        private static GameObject Kokte(Scene s, string ad) => s.GetRootGameObjects().First(g => g.name == ad);

        private static GorselLabMeshler MeshKabiAc(string yol)
        {
            var kap = AssetDatabase.LoadAssetAtPath<GorselLabMeshler>(yol);
            if (kap == null)
            {
                kap = ScriptableObject.CreateInstance<GorselLabMeshler>();
                AssetDatabase.CreateAsset(kap, yol);
            }
            foreach (Object eski in AssetDatabase.LoadAllAssetsAtPath(yol))
                if (eski is Mesh) Object.DestroyImmediate(eski, true);
            return kap;
        }

        private static Material OrmanMat(string ad, string shader, Action<Material> ayar)
        {
            string yol = OrmanKok + "Materials/Orman_" + ad + ".mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            Shader s = Shader.Find(shader);
            if (s == null) throw new InvalidOperationException("Shader yok: " + shader);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); }
            m.shader = s;
            ayar(m);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static void Yaz(Component hedef, params (string alan, object deger)[] alanlar)
        {
            var so = new SerializedObject(hedef);
            foreach (var (alan, deger) in alanlar)
            {
                SerializedProperty p = so.FindProperty(alan);
                if (p == null) throw new InvalidOperationException(hedef.GetType().Name + "." + alan + " yok");
                switch (deger)
                {
                    case null: p.objectReferenceValue = null; break;
                    case Object o: p.objectReferenceValue = o; break;
                    case float f: p.floatValue = f; break;
                    case bool b: p.boolValue = b; break;
                    case int i: p.intValue = i; break;
                    case Vector2 v2: p.vector2Value = v2; break;
                    case Vector3[] d:
                        p.arraySize = d.Length;
                        for (int k = 0; k < d.Length; k++) p.GetArrayElementAtIndex(k).vector3Value = d[k];
                        break;
                    case Transform[] ts:
                        p.arraySize = ts.Length;
                        for (int k = 0; k < ts.Length; k++) p.GetArrayElementAtIndex(k).objectReferenceValue = ts[k];
                        break;
                    default: throw new InvalidOperationException("Tur desteklenmiyor: " + deger.GetType());
                }
            }
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        private static T Tek<T>() where T : Component => Object.FindAnyObjectByType<T>(FindObjectsInactive.Include);

        private static void Bagla(Scene sahne, Transform jenerator, List<Transform> zerreler)
        {
            GameObject Bocek_(string ad) => AssetDatabase.LoadAssetAtPath<GameObject>(OrmanKok + "Prefabs/PF_" + ad + "_Orman.prefab");
            var oyun = Tek<Savas3DOyunKontrolcu>();
            var vfx = Tek<SavasVfxYoneticisi>();

            // Vuruş dili.
            var isiklar = vfx.gameObject.AddComponent<VurusIsiklari>();
            Yaz(isiklar, ("isik", OrmanMat("VurusIsik", "Glowbite/GorselLabIsik", m => m.SetColor("_BaseColor", Color.white))));
            Yaz(vfx, ("xpKristalMat", _xp));

            Object.DestroyImmediate(Tek<SeraMimariGorunumu>());
            Yaz(oyun, ("harita", 1), ("isiklar", isiklar), ("mimari", null), ("bitPrefab", Bocek_("Bit")));
            var yuva = Tek<ModelYuvalari>();
            var ys = new SerializedObject(yuva);
            ys.FindProperty("temalar").arraySize = 0;
            ys.ApplyModifiedPropertiesWithoutUndo();
            Yaz(yuva, ("mevcutZemin", null), ("zeminPrefab", null), ("duvarPrefab", null), ("jeneratorPrefab", null),
                ("kosucuPrefab", Bocek_("Kosucu")), ("kabukPrefab", Bocek_("Kabuk")), ("kaziciPrefab", Bocek_("Kazici")), ("anacPrefab", Bocek_("Anac")), ("tukurenPrefab", TukurenPrefab()), ("altinPrefab", AltinPrefab()));

            // Yükseklik ve derin sis.
            var zemin = new GameObject("KademeliZemin").AddComponent<KademeliZemin>();
            zemin.transform.SetAsFirstSibling();
            var lab = new GameObject("OrmanAtmosferi").AddComponent<GorselLabSahne>();
            lab.transform.position = new Vector3(0f, Teras, 0f);
            Yaz(lab, ("fener", null), ("zerreler", zerreler.ToArray()));

            // Jeneratör gövdesi sahnede durur; ışığı ve halesi dolumu gösterir.
            Yaz(Tek<BolgeJeneratorGorunumu>(), ("govdeSahnede", true), ("sahneHalesi", jenerator.Find("Hale")), ("dolumYaricap", 1.62f), ("etiketYukseklik", 3.95f),
                ("isik", jenerator.GetComponentInChildren<Light>()));
            Vector3[] yol = BoruYolu().Select(p => p + Vector3.up * 0.075f).ToArray();
            Yaz(Tek<SektorGorunumu>(), ("boruYolu", yol));

            // Mira: hafif ivme, fenerin kendi ışığı zemine ve kabuğa shader'da düşer; spot yerine zayıf bir dolgu ışığı kalır.
            var mira = Tek<Mira3DKontrolcu>();
            Yaz(mira, ("ivmeSuresi", 0.045f));
            var fener = Tek<FenerGorunumu>();
            Object.DestroyImmediate(fener.Spot.gameObject);
            var koniKaynak = AssetDatabase.LoadAssetAtPath<Material>("Assets/Glowbite/Materials/Savas06/MatSavas06_FenerKonisi.mat");
            Yaz(fener, ("spot", null), ("donusSuresi", 0.095f), ("enCokDonusHizi", 1500f), ("koniMat", OrmanMat("FenerKonisi", "Glowbite/FenerKonisi", m =>
            {
                m.CopyPropertiesFromMaterial(koniKaynak);
                m.SetColor("_BaseColor", Renk(1f, 0.70f, 0.24f));
                m.SetFloat("_Zemin", 0f);
                m.SetFloat("_Ortu", 0f);
                m.SetFloat("_Hava", 0.13f);
            })));
            var dolgu = new GameObject("MiraIsik").AddComponent<Light>();
            dolgu.transform.SetParent(mira.transform, false);
            dolgu.transform.localPosition = new Vector3(0.25f, 1.55f, -0.1f);
            dolgu.type = LightType.Point;
            dolgu.color = Renk(1f, 0.82f, 0.52f);
            dolgu.intensity = 1.3f;
            dolgu.range = 2.7f;

            // Kamera: vitrindeki 33° FOV, 42° eğim, 15° çapraz.
            var aks = Tek<AksiyonKamerasi3D>();
            var cam = aks.GetComponent<Camera>();
            cam.fieldOfView = KameraAcisi;
            cam.nearClipPlane = 0.5f;
            cam.farClipPlane = 120f;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = GeceRengi;
            cam.allowMSAA = false;
            UniversalAdditionalCameraData cd = cam.GetUniversalAdditionalCameraData();
            cd.renderPostProcessing = true;
            cd.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
            Yaz(aks, ("hedefYatayGenislik", 13f), ("egimDerece", KameraEgim), ("sapmaDerece", KameraSapma), ("fov", KameraAcisi), ("odakZOfset", OyunOdakOfseti),
                ("golgePayi", 14f), ("sarsintiCarpani", 0.6f));

            // Atmosfer: seranın lamba ve çatı gölgesi yok; toz jeneratörün üstünde.
            var akis = Tek<AtmosferAkisi>();
            var akisSo = new SerializedObject(akis);
            akisSo.FindProperty("lambalar").arraySize = 0;
            akisSo.FindProperty("anaIsik").objectReferenceValue = null;
            akisSo.ApplyModifiedPropertiesWithoutUndo();
            Transform toz = akis.transform.Find("Toz_Jenerator");
            if (toz != null) toz.position = new Vector3(-1.7f, Teras + 1.2f, 9f);
        }

        // ---------------------------------------------------------------- Bütçe ve kare

        /// <summary>Oyun kamerasının kadrajındaki çizici ve üçgenler (gölge geçişi hariç). Play modunda da çalışır.</summary>
        [MenuItem("Glowbite/OrmanGecidi/3 Butce ve Materyal Denetimi")]
        public static void OrmanButce()
        {
            Camera cam = Camera.main;
            Plane[] kadraj = GeometryUtility.CalculateFrustumPlanes(cam);
            int cizici = 0, gorunen = 0, bozuk = 0;
            long tum = 0, kadrajda = 0, statik = 0, bocek = 0;
            foreach (Renderer r in Object.FindObjectsByType<Renderer>())
            {
                if (!r.enabled || r.GetComponentInParent<Canvas>() != null) continue;
                cizici++;
                foreach (Material m in r.sharedMaterials)
                    if (m == null || m.shader == null || !m.shader.isSupported || m.shader.name == "Hidden/InternalErrorShader" || ShaderUtil.ShaderHasError(m.shader))
                    {
                        if (r is ParticleSystemRenderer && m == null) continue;
                        bozuk++;
                        Debug.LogWarning("ORMAN bozuk materyal: " + r.name + " / " + (m != null ? m.name : "bos"));
                    }
                Mesh mesh = r is SkinnedMeshRenderer s ? s.sharedMesh : r.TryGetComponent(out MeshFilter f) ? f.sharedMesh : null;
                long u = Ucgen(mesh);
                tum += u;
                if (!GeometryUtility.TestPlanesAABB(kadraj, r.bounds)) continue;
                gorunen++;
                kadrajda += u;
                if (r.transform.root.name == "Cevre") statik += u;
                if (r.GetComponentInParent<Dusman3DKontrolcu>() != null) bocek += u;
            }
            Light[] isik = Object.FindObjectsByType<Light>();
            Rapor($"ORMAN butce: kadraj ucgen={kadrajda} (statik {statik}, bocek {bocek}), sahne ucgen={tum}, kadraj cizici={gorunen}, sahne cizici={cizici}, " +
                      $"nokta isik={isik.Count(l => l.type == LightType.Point)}, spot={isik.Count(l => l.type == LightType.Spot)}, bozukMateryal={bozuk}, " +
                      $"stat: ucgen={UnityStats.triangles} cizim={UnityStats.drawCalls} setpass={UnityStats.setPassCalls}");
        }

        /// <summary>Oyun ekranının kendisi (HUD dahil); kare sonunda çağrılır.</summary>
        public static void OrmanKare(string ad)
        {
            Directory.CreateDirectory(OrmanKanit);
            Texture2D t = ScreenCapture.CaptureScreenshotAsTexture();
            Directory.CreateDirectory(Path.GetDirectoryName(OrmanKanit + ad));
            File.WriteAllBytes(OrmanKanit + ad + ".png", t.EncodeToPNG());
            Object.DestroyImmediate(t);
        }
    }
}

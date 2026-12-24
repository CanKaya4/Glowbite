using System.Collections.Generic;
using System.IO;
using Glowbite.Simulasyon;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Glowbite.Editor
{
    /// <summary>
    /// CamSera_Savas çevresi: karo zemin, sera duvarları, bitki adaları, ışık ve sis.
    /// Engel konumu ve yarıçapı SektorHaritasi.FideTezgahi() verisinden gelir; saksı kümesi çarpışma
    /// dairesini doldurur. Paket dosyalarına dokunmaz, URP kopya materyal kullanır.
    /// </summary>
    public static class Savas06CamSeraKurucu
    {
        private const string Sera = "Assets/Cosmic_Retro_GreenHouse_Free/Prefabs/";
        private const string SeraDoku = "Assets/Cosmic_Retro_GreenHouse_Free/Textures/Cosmic_Retro_Albedo.png";
        private const string Bahce = "Assets/MamkinEnthusiast/3D Mini Garden Props/Prefabs/";
        private const string BahceDoku = "Assets/MamkinEnthusiast/3D Mini Garden Props/Textures/TextureAtlas.png";
        private const string Doga = "Assets/Glowbite/External3D/NatureMegaKit/";
        private const string Yerel = "Assets/Glowbite/External3D/Local3D/Savas06/";
        private const string SavasMat = "Assets/Glowbite/Materials/Savas06/";
        private const string Mat = "Assets/Glowbite/Materials/CamSera/";
        private const string Prefab = "Assets/Glowbite/Prefabs3D/CamSera/";

        // Duvar ekseni oynanan alanın 1,5-1,8 birim dışındadır; 5 birimlik zemin parçalarının bittiği çizgidir.
        private const float DuvarX = 15f, DuvarZ = 17.5f;
        private const float DuvarYariKalinlik = 0.34f, KoseBoyu = 1.13f;
        private const float YuksekOlcek = 1.2f, AlcakOlcek = 0.4f;
        private const float ZeminParca = 5f;
        private const float KenarPayi = 0.75f;
        // Dinlenen bakır hat: 11 cm genişlikte yarım boru ve onu zemine gömen koyu oluk. Tepesi uyarı çizgilerinin (4,5 cm) altındadır.
        private const float BoruYari = 0.055f, BoruYukseklik = 0.034f, OlukYari = 0.085f;
        // Borunun iki yanında zemine sönen yumuşak temas gölgesi.
        private const float BoruGolgeYari = 0.24f;
        // Taş çiçeklik: dış köşesi çarpışma dairesinin üstündedir, yürüme alanına taşmaz.
        private const float BordurKalinlik = 0.20f, BordurPah = 0.045f, BordurDerz = 0.014f;
        private const int BordurKenar = 8;
        // Çatı çıtalarının çerezi: ışık uzayında 14 birimde bir tekrar eder, kafes ışığın kendi ekseninde yatırılır.
        private const float CitaBoy = 14f;
        public const float CitaDonus = 28f;

        private static readonly Color Amber = new Color32(0xFF, 0xB6, 0x45, 0xFF);

        // Ada fenerleri engellerin ortasındaki kapalı boşlukta durur; kenar fenerleri sınırın dışındadır.
        private static readonly Vector2[] IsikliFenerler =
        {
            new Vector2(-0.75f, 6.25f), new Vector2(0.55f, -6.45f), new Vector2(13.9f, 0.4f), new Vector2(-13.9f, 3.4f)
        };

        private static Dictionary<string, Material> _esleme;

        public static void Kur()
        {
            foreach (string ad in new[] { "Katman_Zemin", "Katman_Sera", "Katman_Dekor", "Katman_ZeminIsigi" })
            {
                GameObject eski = GameObject.Find(ad);
                if (eski != null) Object.DestroyImmediate(eski);
            }

            Klasor(Mat);
            Klasor(Prefab);
            MateryalleriHazirla();
            SektorHaritasi h = SektorHaritasi.FideTezgahi();

            ZeminKur(h, new GameObject("Katman_Zemin").transform);
            SeraKur(new GameObject("Katman_Sera").transform);
            DekorKur(h, new GameObject("Katman_Dekor").transform);
            IsikKur(h, new GameObject("Katman_ZeminIsigi").transform);
            AtmosferKur();
            AssetDatabase.SaveAssets();
        }

        // ---------------------------------------------------------------- Materyaller

        /// <summary>Zemin ve dekorun mat paleti. Doku yalnız renk verir; normal map, kir ve parlama yoktur.</summary>
        public static void MateryalleriHazirla()
        {
            // Koyu petrol-arduvaz karo: düşük kontrast, ince derz. Karakterler ve uyarı çizgileri öne çıkar.
            Karo("Mat_CamSera_KaroZemin", new Color(0.210f, 0.318f, 0.338f), new Color(0.128f, 0.200f, 0.226f), new Color(4.8f, 2.65f, 0.62f));
            Karo("Mat_CamSera_KaroDis", new Color(0.118f, 0.196f, 0.215f), new Color(0.078f, 0.136f, 0.156f), Color.black);
            BordurMateryalleri();
            BakirMateryalleri();

            Material metal = Mat3B("Mat_CamSera_SeraMetal", SeraDoku, new Color(0.62f, 0.84f, 0.86f), 0f, 0.8f);
            Material cam = Lit("Mat_CamSera_SeraCam", SeraDoku, new Color(0.70f, 1.00f, 1.00f, 0.46f), new Color(0.05f, 0.16f, 0.18f));
            Saydam(cam);
            Material bahce = Mat3B("Mat_CamSera_Bahce", BahceDoku, new Color(0.86f, 0.90f, 0.90f), 0f, 0.85f);
            Mat3B("Mat_CamSera_Toprak", BahceDoku, new Color(1.10f, 1.10f, 1.05f), 0f, 0.7f);
            Material yaprak = Mat3B("Mat_CamSera_Yaprak", Doga + "Textures/Leaves.png", new Color(0.72f, 0.98f, 0.84f), 2f, 0.85f);
            Kesim(yaprak);
            Kesim(Mat3B("Mat_CamSera_YaprakGece", Doga + "Textures/Leaves.png", new Color(0.22f, 0.40f, 0.42f), 2f, 0.7f));
            Material cicek = Mat3B("Mat_CamSera_Cicek", Doga + "Textures/Flowers.png", new Color(0.92f, 0.92f, 0.92f), 1f, 0.9f);
            Kesim(cicek);

            _esleme = new Dictionary<string, Material>
            {
                { "Cosmic_Retro", metal }, { "Cosmic_Retro_Opacity", cam }, { "GardenPropsMaterial", bahce },
                { "Leaves", yaprak }, { "Flowers", cicek }
            };
        }

        private static Material Mat3B(string ad, string doku, Color renk, float yumusat, float doygunluk)
        {
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(doku);
            if (t == null) Debug.LogError("CamSera: doku yok, paket eksik: " + doku);
            return Savas08LowPolyKurucu.MatYuzey(Mat + ad + ".mat", t, renk, yumusat, doygunluk);
        }

        private static void Karo(string ad, Color tas, Color derz, Color fener)
        {
            string yol = Mat + ad + ".mat";
            Shader s = Shader.Find("Glowbite/KaroZemin");
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); }
            m.shader = s;
            m.SetColor("_BaseColor", tas);
            m.SetColor("_DerzRenk", derz);
            m.SetColor("_FenerRenk", fener);
            m.SetFloat("_Karo", 1.35f);
            m.SetFloat("_Derz", 0.024f);
            m.SetFloat("_Pah", 0.075f);
            m.SetFloat("_PahEgim", 0.5f);
            m.SetFloat("_TonFarki", 0.045f);
            m.SetFloat("_Smoothness", 0.2f);
            EditorUtility.SetDirty(m);
        }

        private static Material Lit(string ad, string doku, Color renk, Color isima)
        {
            string yol = Mat + ad + ".mat";
            Shader s = Shader.Find("Universal Render Pipeline/Simple Lit");
            var m = AssetDatabase.LoadAssetAtPath<Material>(yol);
            if (m == null) { m = new Material(s); AssetDatabase.CreateAsset(m, yol); }
            m.shader = s;
            var t = AssetDatabase.LoadAssetAtPath<Texture2D>(doku);
            if (t == null) Debug.LogError("CamSera: doku yok, paket eksik: " + doku);
            m.SetTexture("_BaseMap", t);
            m.SetColor("_BaseColor", renk);
            m.SetFloat("_SpecularHighlights", 0f);
            m.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            m.SetColor("_SpecColor", Color.black);
            m.SetFloat("_Smoothness", 0f);
            m.SetColor("_EmissionColor", isima);
            bool parlar = isima.maxColorComponent > 0f;
            CoreUtils.SetKeyword(m, "_EMISSION", parlar);
            m.globalIlluminationFlags = parlar ? MaterialGlobalIlluminationFlags.None : MaterialGlobalIlluminationFlags.EmissiveIsBlack;
            m.enableInstancing = true;
            EditorUtility.SetDirty(m);
            return m;
        }

        private static void Kesim(Material m)
        {
            m.SetFloat("_AlphaClip", 1f);
            m.SetFloat("_Cutoff", 0.4f);
            m.SetFloat("_Cull", (float)CullMode.Off);
            m.EnableKeyword("_ALPHATEST_ON");
            m.SetOverrideTag("RenderType", "TransparentCutout");
            m.renderQueue = (int)RenderQueue.AlphaTest;
        }

        private static void Saydam(Material m)
        {
            m.SetFloat("_Surface", 1f);
            m.SetFloat("_Blend", 0f);
            m.SetFloat("_SrcBlend", (float)BlendMode.SrcAlpha);
            m.SetFloat("_DstBlend", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_SrcBlendAlpha", (float)BlendMode.One);
            m.SetFloat("_DstBlendAlpha", (float)BlendMode.OneMinusSrcAlpha);
            m.SetFloat("_ZWrite", 0f);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            m.SetOverrideTag("RenderType", "Transparent");
            m.renderQueue = (int)RenderQueue.Transparent;
        }

        // ---------------------------------------------------------------- Zemin

        private static void BakirMateryalleri()
        {
            Material boru = Savas08LowPolyKurucu.MatYuzey(Mat + "Mat_CamSera_BakirPlaka.mat", null, new Color(0.70f, 0.50f, 0.27f), 0f, 1f);
            // Saten pirinç: sırtında kesintisiz parlama çizgisi vardır ama yanmaz; kuşatmanın amber ışıltısı ayrı okunur.
            boru.SetFloat("_Smoothness", 0.5f);
            boru.SetFloat("_LosTaban", 0.12f);
            boru.SetFloat("_Saten", 1.6f);
            Material golge = AssetDatabase.LoadAssetAtPath<Material>(Mat + "Mat_CamSera_BoruGolge.mat");
            if (golge == null) { golge = new Material(Shader.Find("Glowbite/SoftDisc")); AssetDatabase.CreateAsset(golge, Mat + "Mat_CamSera_BoruGolge.mat"); }
            golge.SetColor("_BaseColor", new Color(0.008f, 0.024f, 0.045f, 0.62f));
            golge.SetFloat("_Inner", 0.10f);
            golge.SetFloat("_Outer", 0.5f);
            golge.renderQueue = 2900;
            EditorUtility.SetDirty(golge);
            Savas08LowPolyKurucu.MatYuzey(Mat + "Mat_CamSera_BakirCerceve.mat", null, new Color(0.090f, 0.155f, 0.185f), 0f, 1f);
        }

        // Bordür zeminden bir ton koyu ve soğuk arduvazdır; üst pahı ay ışığını alır.
        private static void BordurMateryalleri()
        {
            Savas08LowPolyKurucu.MatYuzey(Mat + "Mat_CamSera_TasBordur.mat", null, new Color(0.168f, 0.232f, 0.278f), 0f, 1f);
            Savas08LowPolyKurucu.MatYuzey(Mat + "Mat_CamSera_CiceklikToprak.mat", null, new Color(0.098f, 0.108f, 0.104f), 0f, 1f);
        }

        /// <summary>Bitki adalarını, kenar dekorunu ve taş çiçeklikleri veriden yeniden kurar; çarpışma daireleri aynıdır.</summary>
        public static void DekorYenile()
        {
            GameObject eski = GameObject.Find("Katman_Dekor");
            if (eski != null) Object.DestroyImmediate(eski);
            MateryalleriHazirla();
            DekorKur(SektorHaritasi.FideTezgahi(), new GameObject("Katman_Dekor").transform);
        }

        /// <summary>Zemin ve ışık katmanını yeniden kurar; duvar, dekor ve çarpışma nesnelerine dokunmaz.</summary>
        public static void ZeminVeIsikYenile()
        {
            foreach (string ad in new[] { "Katman_Zemin", "Katman_ZeminIsigi" })
            {
                GameObject eski = GameObject.Find(ad);
                if (eski != null) Object.DestroyImmediate(eski);
            }
            MateryalleriHazirla();
            SektorHaritasi h = SektorHaritasi.FideTezgahi();
            ZeminKur(h, new GameObject("Katman_Zemin").transform);
            IsikKur(h, new GameObject("Katman_ZeminIsigi").transform);
        }

        private static void ZeminKur(SektorHaritasi h, Transform kok)
        {
            Mesh parca = MeshKaydet("CamSera_ZeminParca", KareMesh(ZeminParca));
            Mesh disParca = MeshKaydet("CamSera_DisZeminParca", KareMesh(ZeminParca * 2f));

            // Parçalar küçük tutulur: her biri en çok 4 nokta ışığı alır ve görünmeyen kısmı elenir.
            for (float z = -DuvarZ + 2.5f; z < DuvarZ; z += ZeminParca)
                for (float x = -DuvarX + 2.5f; x < DuvarX; x += ZeminParca)
                    Yuzey(kok, $"Tas_{x:0.#}_{z:0.#}", new Vector3(x, 0f, z), parca, "Mat_CamSera_KaroZemin");
            for (int z = -4; z <= 4; z++)
                for (int x = -4; x <= 4; x++)
                    Yuzey(kok, $"Dis_{x}_{z}", new Vector3(x * 10f, -0.06f, z * 10f), disParca, "Mat_CamSera_KaroDis");

            // Yarım gömülü ince bakır boru; kuşatmanın son saniyelerinde aynı hat BakirHatGorunumu ile parlar.
            for (int i = 0; i < h.BakirHatlar.Length; i++)
            {
                var hat = new List<Vector2>();
                foreach (SimVektor2 p in h.BakirHatlar[i]) hat.Add(V(p));
                BoruKoy(kok, i.ToString(), hat, false);
            }
            const int N = 32;
            var halka = new List<Vector2>();
            for (int i = 0; i < N; i++)
            {
                float a = i * Mathf.PI * 2f / N;
                halka.Add(V(h.Jenerator) + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * Sunum.BolgeJeneratorGorunumu.TabanHalkaYaricap);
            }
            BoruKoy(kok, "Jenerator", halka, true);
        }

        private static void BoruKoy(Transform kok, string ad, List<Vector2> hat, bool kapali)
        {
            Yuzey(kok, "BoruGolge_" + ad, Vector3.up * 0.003f, MeshKaydet("CamSera_BoruGolge_" + ad, BoruMesh(hat, kapali, BoruGolgeYari, 0f, false)), "Mat_CamSera_BoruGolge");
            Yuzey(kok, "BakirCerceve_" + ad, Vector3.up * 0.004f, MeshKaydet("CamSera_BakirCerceve_" + ad, BoruMesh(hat, kapali, OlukYari, 0f, false)), "Mat_CamSera_BakirCerceve");
            Yuzey(kok, "BakirPlaka_" + ad, Vector3.up * 0.006f, MeshKaydet("CamSera_BakirPlaka_" + ad, BoruMesh(hat, kapali, BoruYari, BoruYukseklik, !kapali)), "Mat_CamSera_BakirPlaka");
        }

        private static void Yuzey(Transform kok, string ad, Vector3 konum, Mesh mesh, string mat)
        {
            var go = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(kok, false);
            go.transform.localPosition = konum;
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(Mat + mat + ".mat");
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = true;
            GameObjectUtility.SetStaticEditorFlags(go, StaticEditorFlags.BatchingStatic);
        }

        private static Mesh KareMesh(float boy)
        {
            float y = boy * 0.5f;
            return MeshYap(
                new[] { new Vector3(-y, 0f, -y), new Vector3(-y, 0f, y), new Vector3(y, 0f, y), new Vector3(y, 0f, -y) },
                new[] { 0, 1, 2, 0, 2, 3 });
        }

        // Yarım boru: kesit soldan sağa beş köşedir. Yükseklik sıfırsa düz oluk olur. Bilezikler dönüşleri ve uçları kapatır.
        private static Mesh BoruMesh(List<Vector2> hat, bool kapali, float yari, float yukseklik, bool bilezik)
        {
            int kesit = yukseklik > 0f ? 5 : 2, n = hat.Count;
            var v = new List<Vector3>();
            var uv = new List<Vector2>();
            var t = new List<int>();
            for (int i = 0; i < n; i++)
            {
                Vector2 p = hat[i];
                Vector2 once = i > 0 || kapali ? (p - hat[(i + n - 1) % n]).normalized : (hat[1] - p).normalized;
                Vector2 sonra = i < n - 1 || kapali ? (hat[(i + 1) % n] - p).normalized : once;
                Vector2 n1 = new Vector2(-once.y, once.x), n2 = new Vector2(-sonra.y, sonra.x);
                Vector2 orta = (n1 + n2).normalized;
                Vector2 yan = orta / Mathf.Max(0.5f, Vector2.Dot(orta, n1));
                for (int k = 0; k < kesit; k++)
                {
                    float a = Mathf.PI * k / (kesit - 1);
                    Vector2 q = p + yan * (Mathf.Cos(a) * yari);
                    v.Add(new Vector3(q.x, Mathf.Sin(a) * yukseklik, q.y));
                    // Enine 0..1, boyuna sabit: SoftDisc bunu iki kenarı sönen şerit olarak çizer.
                    uv.Add(new Vector2(k / (float)(kesit - 1), 0.5f));
                }
                if (i == n - 1 && !kapali) continue;
                int bu = i * kesit, ileri = (i + 1) % n * kesit;
                for (int k = 0; k < kesit - 1; k++)
                    t.AddRange(new[] { bu + k, ileri + k, bu + k + 1, ileri + k, ileri + k + 1, bu + k + 1 });
            }
            if (bilezik) foreach (Vector2 p in hat) Bilezik(v, t, p, yari * 1.9f, yukseklik + 0.004f);
            Mesh m = MeshYap(v.ToArray(), t.ToArray());
            if (uv.Count == v.Count) m.uv = uv.ToArray();
            return m;
        }

        // Sekizgen alçak somun; üst ve yan yüzler ayrı köşelidir, kenarı keskin okunur.
        private static void Bilezik(List<Vector3> v, List<int> t, Vector2 p, float r, float y)
        {
            const int N = 8;
            for (int i = 0; i < N; i++)
            {
                float a0 = i * Mathf.PI * 2f / N, a1 = (i + 1) * Mathf.PI * 2f / N;
                Vector3 u0 = new Vector3(p.x + Mathf.Sin(a0) * r, y, p.y + Mathf.Cos(a0) * r), u1 = new Vector3(p.x + Mathf.Sin(a1) * r, y, p.y + Mathf.Cos(a1) * r);
                int k = v.Count;
                v.AddRange(new[] { new Vector3(p.x, y, p.y), u0, u1, u1, u0, new Vector3(u0.x, 0f, u0.z), new Vector3(u1.x, 0f, u1.z) });
                t.AddRange(new[] { k, k + 1, k + 2, k + 3, k + 4, k + 5, k + 3, k + 5, k + 6 });
            }
        }

        private static Mesh MeshYap(Vector3[] v, int[] t)
        {
            var m = new Mesh { vertices = v, triangles = t };
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        private static Mesh MeshKaydet(string ad, Mesh yeni)
        {
            string yol = Prefab + ad + ".asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
            yeni.name = ad;
            if (m == null) { AssetDatabase.CreateAsset(yeni, yol); return yeni; }
            // CopySerialized ekran kartındaki eski köşeleri bırakır; içerik yeniden yazılır.
            m.Clear();
            m.vertices = yeni.vertices;
            m.uv = yeni.uv;
            m.triangles = yeni.triangles;
            m.RecalculateNormals();
            m.RecalculateBounds();
            m.UploadMeshData(false);
            EditorUtility.SetDirty(m);
            Object.DestroyImmediate(yeni);
            return m;
        }

        // ---------------------------------------------------------------- Sera iskeleti

        // Kamera güneybatıdan bakar. Kuzey ve doğu tam boydur; güney ve batı bel hizasında alçak etektir.
        private static void SeraKur(Transform kok)
        {
            GameObject camli = DuvarPrefab("PF_SeraDuvar4_Camli", "GH_Wall_Plain_01_Window", "GH_Wall_Plain_01_Window");
            GameObject karma = DuvarPrefab("PF_SeraDuvar4_Karma", "GH_Wall_Plain_01_Window", "GH_Wall_Plain_01");
            GameObject duz = DuvarPrefab("PF_SeraDuvar4_Duz", "GH_Wall_Plain_01", "GH_Wall_Plain_01");
            GameObject kose = KosePrefab();

            Kenar(kok, "Kuzey", new Vector3(-DuvarX, 0f, DuvarZ), new Vector3(DuvarX, 0f, DuvarZ), 180f, YuksekOlcek, camli, karma);
            Kenar(kok, "Dogu", new Vector3(DuvarX, 0f, -DuvarZ), new Vector3(DuvarX, 0f, DuvarZ), -90f, YuksekOlcek, camli, karma);
            Kenar(kok, "Bati", new Vector3(-DuvarX, 0f, -DuvarZ), new Vector3(-DuvarX, 0f, DuvarZ), 90f, AlcakOlcek, duz, duz);
            Kenar(kok, "Guney", new Vector3(-DuvarX, 0f, -DuvarZ), new Vector3(DuvarX, 0f, -DuvarZ), 0f, AlcakOlcek, duz, duz);

            KoseKoy(kok, kose, "Kose_KD", 1f, 1f, -90f, YuksekOlcek);
            KoseKoy(kok, kose, "Kose_KB", -1f, 1f, 180f, YuksekOlcek);
            KoseKoy(kok, kose, "Kose_GD", 1f, -1f, 0f, AlcakOlcek);
            KoseKoy(kok, kose, "Kose_GB", -1f, -1f, 90f, AlcakOlcek);
        }

        // Uzunluk yerel X, iç yüz +Z, pivot tabanın ortası.
        private static GameObject DuvarPrefab(string ad, string sol, string sag)
        {
            var kok = new GameObject(ad);
            Koy(Yukle(Sera + "Environments/" + sag + ".prefab"), kok.transform, sag + "_A", new Vector3(2f, 0f, 0f), 0f, Vector3.one, true);
            Koy(Yukle(Sera + "Environments/" + sol + ".prefab"), kok.transform, sol + "_B", Vector3.zero, 0f, Vector3.one, true);
            return PrefabKaydet(kok, ad);
        }

        // Pivot dış köşenin kendisidir; iç yüzler -X ve +Z.
        private static GameObject KosePrefab()
        {
            var kok = new GameObject("PF_SeraKose");
            Koy(Yukle(Sera + "Environments/GH_Wall_Corner_01.prefab"), kok.transform, "Kose", new Vector3(0f, 0f, 0.337f), 0f, Vector3.one, true);
            return PrefabKaydet(kok, "PF_SeraKose");
        }

        private static GameObject PrefabKaydet(GameObject kok, string ad)
        {
            GameObject p = PrefabUtility.SaveAsPrefabAsset(kok, Prefab + ad + ".prefab");
            Object.DestroyImmediate(kok);
            return p;
        }

        private static void Kenar(Transform kok, string ad, Vector3 a, Vector3 b, float yon, float yukseklik, GameObject tek, GameObject cift)
        {
            // Köşe parçaları iki uçtan yer; kalan boy 4 birimlik modüllere bölünür.
            Vector3 dogru = (b - a).normalized;
            float pay = KoseBoyu - DuvarYariKalinlik;
            a += dogru * pay;
            b -= dogru * pay;
            float boy = Vector3.Distance(a, b);
            int adet = Mathf.RoundToInt(boy / 4f);
            for (int i = 0; i < adet; i++)
            {
                var go = (GameObject)PrefabUtility.InstantiatePrefab(i % 3 == 1 ? cift : tek, kok);
                go.name = $"Duvar_{ad}_{i}";
                go.transform.SetPositionAndRotation(Vector3.Lerp(a, b, (i + 0.5f) / adet), Quaternion.Euler(0f, yon, 0f));
                go.transform.localScale = new Vector3(boy / (adet * 4f), yukseklik, 1f);
                Duragan(go);
            }
        }

        private static void KoseKoy(Transform kok, GameObject kose, string ad, float sx, float sz, float yon, float yukseklik)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(kose, kok);
            go.name = ad;
            go.transform.SetPositionAndRotation(new Vector3(sx * (DuvarX + DuvarYariKalinlik), 0f, sz * (DuvarZ + DuvarYariKalinlik)), Quaternion.Euler(0f, yon, 0f));
            go.transform.localScale = new Vector3(1f, yukseklik, 1f);
            Duragan(go);
        }

        // ---------------------------------------------------------------- Bitki adaları

        private enum Ada { Saksi, Tezgah, ToprakSaksi, MaviSaksi, Tekne }

        // SektorHaritasi.Engeller sırasıyla: kuzey adası, güney adası, doğu cebi, tek saksılar.
        private static readonly Ada[] AdaDuzeni =
        {
            Ada.Tezgah, Ada.ToprakSaksi, Ada.Saksi, Ada.MaviSaksi,
            Ada.Saksi, Ada.MaviSaksi, Ada.ToprakSaksi, Ada.Tezgah,
            Ada.Tekne, Ada.Saksi, Ada.Tekne, Ada.Saksi,
            Ada.Saksi, Ada.Tekne, Ada.Saksi, Ada.Tekne,
            Ada.ToprakSaksi, Ada.Saksi, Ada.MaviSaksi, Ada.Saksi
        };

        private static void DekorKur(SektorHaritasi h, Transform kok)
        {
            for (int i = 0; i < h.Engeller.Length; i++)
            {
                ArenaEngeli e = h.Engeller[i];
                var ada = new GameObject($"Saksi_{i}").transform;
                ada.SetParent(kok, false);
                ada.localPosition = new Vector3(e.Merkez.X, 0f, e.Merkez.Y);
                ada.localRotation = Quaternion.Euler(0f, (i * 47f) % 360f, 0f);
                AdaKur(ada, i < AdaDuzeni.Length ? AdaDuzeni[i] : Ada.Saksi, e.YariGenislik, i);

                var cc = ada.gameObject.AddComponent<CapsuleCollider>();
                cc.radius = e.YariGenislik;
                cc.height = Mathf.Max(1.4f, e.YariGenislik * 2f);
                cc.center = new Vector3(0f, cc.height * 0.5f, 0f);
            }

            CiceklikKur(h, kok);
            KenarDekoru(h, kok);
            DisBahce(kok);
        }

        // Her engelin dibinde sekiz taş bloktan alçak bir çiçeklik. Bloklar dünya eksenine hizalıdır: komşu
        // çiçeklikler tek mimari sıra gibi okunur. Görünümdür; çarpışma engelin kendi kapsülünden gelir.
        private static void CiceklikKur(SektorHaritasi h, Transform kok)
        {
            var v = new List<Vector3>();
            var t = new List<int>();
            var tv = new List<Vector3>();
            var tt = new List<int>();
            for (int i = 0; i < h.Engeller.Length; i++)
            {
                Vector2 c = V(h.Engeller[i].Merkez);
                float r = h.Engeller[i].YariGenislik;
                float boy = r < 1f ? 0.17f : 0.22f;
                for (int k = 0; k < BordurKenar; k++)
                {
                    // Blok boyları birkaç santim oynar: kesme taş ritmi.
                    float y = boy + ((i * 5 + k * 3) % 4 - 1.5f) * 0.008f;
                    TasBlok(v, t, c, r, (k + 0.5f) * 360f / BordurKenar, (k + 1.5f) * 360f / BordurKenar, y);
                }
                for (int k = 0; k < BordurKenar; k++)
                {
                    Vector3 orta = new Vector3(c.x, boy * 0.55f, c.y);
                    Vector3 a = orta + Yon((k + 0.5f) * 360f / BordurKenar, r - BordurKalinlik * 0.5f), b = orta + Yon((k + 1.5f) * 360f / BordurKenar, r - BordurKalinlik * 0.5f);
                    int n = tv.Count;
                    tv.AddRange(new[] { orta, a, b });
                    tt.AddRange(new[] { n, n + 1, n + 2 });
                }
            }
            Yuzey(kok, "Ciceklik_Bordur", Vector3.zero, MeshKaydet("CamSera_CiceklikBordur", MeshYap(v.ToArray(), t.ToArray())), "Mat_CamSera_TasBordur");
            kok.Find("Ciceklik_Bordur").GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.On;
            Yuzey(kok, "Ciceklik_Toprak", Vector3.zero, MeshKaydet("CamSera_CiceklikToprak", MeshYap(tv.ToArray(), tt.ToArray())), "Mat_CamSera_CiceklikToprak");
        }

        // Dış yüz, pah, üst ve iç yüz; her yüz ayrı köşelidir, kenar keskin okunur.
        private static void TasBlok(List<Vector3> v, List<int> t, Vector2 c, float r, float a0, float a1, float y)
        {
            Vector3 o = new Vector3(c.x, 0f, c.y);
            Vector3 d0 = Yon(a0, 1f), d1 = Yon(a1, 1f);
            Vector3 boyuna = (d1 - d0).normalized * BordurDerz, disa = (d0 + d1).normalized, yukari = Vector3.up;
            Vector3 p0 = o + d0 * r + boyuna, p1 = o + d1 * r - boyuna;
            Vector3 u0 = o + d0 * (r - BordurPah) + boyuna, u1 = o + d1 * (r - BordurPah) - boyuna;
            Vector3 q0 = o + d0 * (r - BordurKalinlik) + boyuna, q1 = o + d1 * (r - BordurKalinlik) - boyuna;
            Vector3 alt = yukari * (y - BordurPah), ust = yukari * y;
            Dortgen(v, t, p0, p1, p1 + alt, p0 + alt, disa);
            Dortgen(v, t, p0 + alt, p1 + alt, u1 + ust, u0 + ust, disa + yukari);
            Dortgen(v, t, u0 + ust, u1 + ust, q1 + ust, q0 + ust, yukari);
            Dortgen(v, t, q0, q1, q1 + ust, q0 + ust, -disa);
            Dortgen(v, t, p0, q0, q0 + ust, p0 + alt, -boyuna);
            Dortgen(v, t, p1, q1, q1 + ust, p1 + alt, boyuna);
        }

        private static void Dortgen(List<Vector3> v, List<int> t, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 disari)
        {
            int n = v.Count;
            v.AddRange(new[] { a, b, c, d });
            bool duz = Vector3.Dot(Vector3.Cross(b - a, c - a), disari) > 0f;
            t.AddRange(duz ? new[] { n, n + 1, n + 2, n, n + 2, n + 3 } : new[] { n, n + 2, n + 1, n, n + 3, n + 2 });
        }

        private static void AdaKur(Transform ada, Ada tur, float r, int i)
        {
            if (tur == Ada.Saksi)
            {
                float s = r / 0.66f;
                YerelKoy("Saksi", ada, Vector3.zero, 0f, new Vector3(s, Mathf.Min(s, 1.1f), s));
                return;
            }

            // Tepsi yok: saksılar doğrudan taşta durur. Aralarını dolduran yapraklar kümeyi çarpışma
            // dairesi kadar dolu gösterir; oyuncu görünmeyen bir şeye çarpmaz.
            float k = r / 1.35f;
            switch (tur)
            {
                case Ada.Tezgah:
                    FideTezgahi(ada, new Vector3(0f, 0.04f, -0.08f * k), 0f, 0.8f * k, i);
                    break;
                case Ada.ToprakSaksi:
                    SaksiKoy(ada, "PotBig", Yon(20f, 0.62f * k), 1.95f * k, i % 2 == 0 ? "TulipRed" : "Fern", i);
                    SaksiKoy(ada, "PotBig", Yon(150f, 0.66f * k), 1.55f * k, "Mint", i + 1);
                    SaksiKoy(ada, "PotSmall", Yon(262f, 0.74f * k), 1.9f * k, "TulipYellow", i + 2);
                    Dolgu(ada, 205f, 0.72f * k, 0.13f * k);
                    Dolgu(ada, 85f, 0.80f * k, 0.10f * k);
                    Dolgu(ada, 318f, 0.82f * k, 0.10f * k);
                    break;
                case Ada.MaviSaksi:
                    SaksiKoy(ada, "PotSmall", Yon(75f, 0.60f * k), 2.7f * k, "Fern", i);
                    SaksiKoy(ada, "PotSmall", Yon(195f, 0.72f * k), 2.0f * k, "Mint", i + 1);
                    SaksiKoy(ada, "PotBig", Yon(318f, 0.62f * k), 1.6f * k, "TulipYellow", i + 2);
                    Dolgu(ada, 255f, 0.72f * k, 0.12f * k);
                    Dolgu(ada, 135f, 0.82f * k, 0.11f * k);
                    Dolgu(ada, 15f, 0.86f * k, 0.09f * k);
                    break;
                case Ada.Tekne:
                    TekneKoy(ada, Vector3.zero, 0f, r / 0.75f * 2.05f, i);
                    break;
            }
        }

        private static void Dolgu(Transform ada, float derece, float uzaklik, float olcek) =>
            Koy(Yukle(Doga + "FBX/Fern_1.fbx"), ada, "Dolgu", Yon(derece, uzaklik), derece * 1.7f, Vector3.one * olcek, true);

        private static void FideTezgahi(Transform ebeveyn, Vector3 yer, float yon, float s, int cesit)
        {
            Transform t = Grup(ebeveyn, "FideTezgahi", yer, yon);
            YerelKoyYol(Sera + "GH_PlantGrowingBed_02.prefab", t, Vector3.zero, 0f, Vector3.one * s);
            for (int k = 0; k < 6; k++)
            {
                var p = new Vector3((k % 3 - 1) * 0.70f * s, 0.93f * s, (k < 3 ? -0.33f : 0.36f) * s);
                string tur = (k + cesit) % 4 == 0 ? "TulipYellow" : (k + cesit) % 4 == 2 ? "TulipRed" : "Mint";
                YerelKoy(tur, t, p, k * 73f, Vector3.one * ((tur == "Mint" ? 2.9f : 2.1f) * s * (0.88f + 0.12f * (k % 3))));
            }
        }

        // Saksı, içindeki toprak ve tek bitki.
        private static void SaksiKoy(Transform ebeveyn, string saksi, Vector3 yer, float s, string bitki, int i)
        {
            Transform t = Grup(ebeveyn, saksi, yer + Vector3.up * 0.05f, i * 61f);
            float agiz = saksi == "PotBig" ? 0.44f : 0.24f, r = saksi == "PotBig" ? 0.17f : 0.11f;
            YerelKoy(saksi, t, Vector3.zero, 0f, Vector3.one * s);
            Tumsek(t, new Vector3(0f, agiz * s, 0f), r * s, 0.05f * s);
            Vector3 ust = new Vector3(0f, (agiz + 0.03f) * s, 0f);
            if (bitki == "Fern") Bitki(t, "Fern_1", ust, 0f, (saksi == "PotBig" ? 0.09f : 0.062f) * s);
            else if (bitki == "Hydrangea") YerelKoy(bitki, t, ust, 0f, Vector3.one * (0.8f * s));
            else if (bitki == "Mint") YerelKoy(bitki, t, ust, 0f, Vector3.one * (2.2f * s));
            else
            {
                // Lale demeti: tek sap saksıda cılız kalıyor.
                for (int k = 0; k < 3; k++)
                    YerelKoy(bitki, t, ust + Yon(k * 120f, 0.055f * s), k * 95f, Vector3.one * ((1.25f - 0.14f * k) * s));
            }

        }

        private static void TekneKoy(Transform ebeveyn, Vector3 yer, float yon, float s, int i)
        {
            Transform t = Grup(ebeveyn, "Tekne", yer + Vector3.up * 0.04f, yon);
            YerelKoy("PotRectangle", t, Vector3.zero, 0f, Vector3.one * s);
            for (int k = 0; k < 3; k++)
                YerelKoy((i + k) % 3 == 0 ? "Mint" : i % 2 == 0 ? "TulipYellow" : "TulipRed", t,
                    new Vector3(0f, 0.13f * s, (k - 1) * 0.19f * s), k * 95f, Vector3.one * (0.9f + 0.12f * ((i + k) % 2)) * s * 1.02f);
        }

        // Sınırın hemen dışında dekor sırası; girişlerde boşluk kalır. Kamera tarafında yalnız alçak türler vardır.
        private static void KenarDekoru(SektorHaritasi h, Transform kok)
        {
            const float Aralik = 1.95f, GirisYari = 1.7f;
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
                bool yan = Mathf.Abs(p.x) >= x - 0.01f;
                bool arka = yan ? p.x > 0f : p.y > 0f;
                // Duvar boyunca küçük kayma: düz sıra görünümünü bozar.
                float kay = ((n * 37) % 11 / 10f - 0.5f) * 0.7f;
                Vector2 yer = p + (yan ? new Vector2(0f, kay) : new Vector2(kay, 0f));
                Transform t = Grup(kok, $"Kenar_{n}", new Vector3(yer.x, 0f, yer.y), yan ? 0f : 90f);
                KenarParcasi(t, arka, n);
                // Duvar dibi eğreltisi: parçaların arasını düzensiz doldurur.
                if (n % 3 != 1) Bitki(t, "Fern_1", new Vector3(yan == arka ? 0.35f : -0.35f, 0.02f, 0.98f), n * 53f, 0.085f + 0.015f * (n % 3));

            }
        }

        private static void KenarParcasi(Transform t, bool arka, int n)
        {
            switch (arka ? n % 7 : 7 + n % 4)
            {
                case 0:
                    YerelKoy("Saksi", t, Vector3.zero, n * 67f, Vector3.one * 1.05f);
                    break;
                case 1:
                    SaksiKoy(t, "PotBig", new Vector3(0.1f, 0f, 0.35f), 2.3f, n % 14 == 8 ? "Hydrangea" : "Fern", n);
                    SaksiKoy(t, "PotSmall", new Vector3(-0.15f, 0f, -0.55f), 1.9f, "Mint", n + 3);
                    break;
                case 2:
                case 8:
                    TekneKoy(t, Vector3.zero, (n % 3 - 1) * 9f, arka ? 2.4f : 2.05f, n);
                    break;
                case 3:
                    Bitki(t, "Flower_3_Group", new Vector3(0f, 0f, 0.2f), n * 50f, 0.55f);
                    Bitki(t, "Fern_1", new Vector3(-0.1f, 0.02f, -0.4f), n * 31f, 0.12f);
                    break;
                case 4:
                    YerelKoy("Sandik", t, Vector3.zero, n * 67f, Vector3.one * 1.1f);
                    break;
                case 5:
                    FideTezgahi(t, Vector3.zero, 90f, 0.62f, n);
                    break;
                case 6:
                    SaksiKoy(t, "PotSmall", new Vector3(0f, 0f, 0.4f), 2.6f, "TulipRed", n);
                    Bitki(t, "Fern_1", new Vector3(0f, 0.02f, -0.45f), n * 31f, 0.13f);
                    break;
                case 7:
                    Bitki(t, "Fern_1", new Vector3(0f, 0.02f, 0f), n * 31f, 0.15f);
                    break;
                case 9:
                    SaksiKoy(t, "PotSmall", new Vector3(0f, 0f, 0.35f), 1.4f, "Mint", n);
                    SaksiKoy(t, "PotSmall", new Vector3(0.05f, 0f, -0.4f), 1.35f, "TulipYellow", n + 1);
                    break;
                case 10:
                    Bitki(t, "Flower_3_Group", Vector3.zero, n * 50f, 0.4f);
                    break;
            }
        }

        // Camın arkasındaki gece bahçesi: iki yüksek duvarın dışında koyu yaprak siluetleri.
        private static void DisBahce(Transform kok)
        {
            Transform t = Grup(kok, "DisBahce", Vector3.zero, 0f);
            var gece = AssetDatabase.LoadAssetAtPath<Material>(Mat + "Mat_CamSera_YaprakGece.mat");
            for (int i = 0; i < 20; i++)
            {
                bool kuzey = i % 2 == 0;
                float boyunca = Mathf.Lerp(-15f, 19f, i / 19f) + (i * 29 % 7 - 3) * 0.5f;
                float uzak = 2.8f + (i * 13 % 5) * 1.1f;
                Vector3 yer = kuzey ? new Vector3(boyunca, -0.05f, DuvarZ + uzak) : new Vector3(DuvarX + uzak, -0.05f, boyunca);
                GameObject go = Bitki(t, i % 5 == 3 ? "Plant_1" : "Fern_1", yer, i * 83f, i % 5 == 3 ? 2.4f : 0.34f + 0.06f * (i % 4));
                foreach (Renderer r in go.GetComponentsInChildren<Renderer>()) r.sharedMaterial = gece;
            }
        }

        // ---------------------------------------------------------------- Işık ve atmosfer

        private static void IsikKur(SektorHaritasi h, Transform kok)
        {
            float x = h.YariGenislik + KenarPayi, z = h.YariDerinlik + KenarPayi;
            for (int i = 0; i < IsikliFenerler.Length; i++)
            {
                FenerKoy(kok, $"Lamba_{i}", IsikliFenerler[i], i * 35f, 1.55f, 0f);
                NoktaIsik(kok, $"LambaIsik_{i}", new Vector3(IsikliFenerler[i].x, 1.9f, IsikliFenerler[i].y), Savas06AtmosferKurucu.FenerSiddet, 7f);
            }
            NoktaIsik(kok, "JeneratorIsik", new Vector3(h.Jenerator.X, 1.7f, h.Jenerator.Y), Savas06AtmosferKurucu.JeneratorSiddet, 7f);

            // Kamera tarafında havuz küçüktür: ışık alçak eteğin dışına taşmaz.
            for (int i = 0; i < h.Girisler.Length; i++)
            {
                Vector2 g = KenaraTasi(h.Girisler[i], x, z);
                bool yan = Mathf.Abs(g.x) >= x - 0.01f;
                FenerKoy(kok, $"GirisLamba_{i}", g + (yan ? new Vector2(0f, 1.45f) : new Vector2(1.45f, 0f)), i * 41f, 1.2f, (yan ? g.x : g.y) < 0f ? 0.55f : 1f);
            }
        }

        private static void FenerKoy(Transform kok, string ad, Vector2 p, float donus, float olcek, float havuz = 1f)
        {
            GameObject go = YerelKoy("Lamba", kok, new Vector3(p.x, 0f, p.y), donus, Vector3.one * olcek);
            go.name = ad;
            // Gerçek nokta ışığı olan fenerin altında disk yoktur; zemini ışığın kendisi boyar.
            if (havuz > 0f) Havuz(kok, "Merkez_" + ad, new Vector3(p.x, 0.019f, p.y), 3f * havuz, "MatSavas06_ZeminIsikMerkez");
        }

        private static void NoktaIsik(Transform kok, string ad, Vector3 yer, float siddet, float menzil)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(kok, false);
            go.transform.localPosition = yer;
            Light l = go.AddComponent<Light>();
            l.type = LightType.Point;
            l.color = Amber;
            l.intensity = siddet;
            l.range = menzil;
            l.shadows = LightShadows.None;
        }

        private static void Havuz(Transform kok, string ad, Vector3 konum, float boyut, string mat)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.name = ad;
            q.transform.SetParent(kok, false);
            q.transform.SetPositionAndRotation(konum, Quaternion.Euler(90f, 0f, 0f));
            q.transform.localScale = new Vector3(boyut, boyut, 1f);
            var mr = q.GetComponent<MeshRenderer>();
            mr.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(SavasMat + mat + ".mat");
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        /// <summary>
        /// Kamera dışındaki cam çatının çıtaları: ana ışığa bağlı, yinelenen yumuşak kafes. Işık kendi ekseninde
        /// döndürülür; gölge yönü değişmez, kafes ekranda çapraz düşer.
        /// </summary>
        public static void PencereCerezi(Light ana)
        {
            const string yol = Mat + "T_CamSera_PencereCita.png";
            const int N = 512, Sutun = 4, Satir = 3;
            var piksel = new Color[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float u = (x + 0.5f) / N * Sutun, w = (y + 0.5f) / N * Satir;
                    float dx = Mathf.Abs(u - Mathf.Round(u)) * CitaBoy / Sutun, dy = Mathf.Abs(w - Mathf.Round(w)) * CitaBoy / Satir;
                    float ince = Mathf.Abs(Mathf.Repeat(u, 1f) - 0.5f) * CitaBoy / Sutun;
                    float kalin = Mathf.Max(Cita(dx, 0.09f, 0.18f), Cita(dy, 0.08f, 0.16f));
                    // Camlar birbirinden biraz farklı geçirir: kafes desen kağıdı gibi durmaz.
                    int cam = Mathf.FloorToInt(u) * 7 + Mathf.FloorToInt(w) * 5;
                    float isik = (1f - 0.16f * (cam % 4) / 3f) * (1f - 0.28f * Cita(ince, 0.05f, 0.10f)) * (1f - 0.58f * kalin);
                    piksel[y * N + x] = new Color(isik, isik, isik, isik);
                }
            var t = new Texture2D(N, N, TextureFormat.RGBA32, false);
            t.SetPixels(piksel);
            File.WriteAllBytes(yol, t.EncodeToPNG());
            Object.DestroyImmediate(t);
            AssetDatabase.ImportAsset(yol, ImportAssetOptions.ForceUpdate);
            var ti = (TextureImporter)AssetImporter.GetAtPath(yol);
            ti.textureType = TextureImporterType.Default;
            ti.sRGBTexture = false;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.filterMode = FilterMode.Trilinear;
            ti.mipmapEnabled = true;
            ti.maxTextureSize = N;
            ti.SaveAndReimport();

            ana.cookie = AssetDatabase.LoadAssetAtPath<Texture2D>(yol);
            UniversalAdditionalLightData ek = ana.GetUniversalAdditionalLightData();
            ek.lightCookieSize = new Vector2(CitaBoy, CitaBoy);
            ek.lightCookieOffset = Vector2.zero;
            Vector3 aci = ana.transform.eulerAngles;
            ana.transform.rotation = Quaternion.Euler(aci.x, aci.y, CitaDonus);
            EditorUtility.SetDirty(ek);
            EditorUtility.SetDirty(ana);
        }

        private static float Cita(float uzaklik, float yari, float yumusak) => 1f - Mathf.SmoothStep(0f, 1f, (uzaklik - yari) / yumusak);

        /// <summary>Tek ışık şemsiyesi: petrol ortam ve gölge, sıcak ana ışık, uzakta hafif sis, sınırlı Bloom.</summary>
        public static void AtmosferKur()
        {
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color32(0x3E, 0x70, 0x82, 0xFF);
            RenderSettings.ambientEquatorColor = new Color32(0x2D, 0x57, 0x67, 0xFF);
            RenderSettings.ambientGroundColor = new Color32(0x12, 0x2C, 0x38, 0xFF);

            // Kamera odağa 30 birimdedir: oyuncu çevresi sissiz, ekranın en uzak köşesi yaklaşık %20 sislidir.
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color32(0x1C, 0x46, 0x55, 0xFF);
            RenderSettings.fogStartDistance = 34f;
            RenderSettings.fogEndDistance = 80f;

            // Eğik sıcak ışık: gölge ekranda sola ve yukarı düşer, gövdenin altında gizlenmez.
            Isik("SeraAnaIsik", new Color32(0xFF, 0xDC, 0xAE, 0xFF), 1.45f, 0.85f, new Vector3(43f, 328f, 0f));
            Isik("SeraDolguIsik", new Color32(0x5F, 0xA6, 0xBE, 0xFF), 0.20f, 0f, new Vector3(26f, 145f, 0f));

            var vol = Object.FindAnyObjectByType<Volume>();
            VolumeProfile p = vol != null ? vol.sharedProfile : null;
            if (p == null) { Debug.LogError("CamSera: GlobalVolume yok."); return; }
            if (p.TryGet(out Bloom b))
            {
                b.clamp.Override(2f);
                b.threshold.Override(1.45f);
                b.intensity.Override(0.14f);
                b.tint.Override(new Color(1f, 0.90f, 0.74f));
            }
            if (!p.TryGet(out ShadowsMidtonesHighlights ton))
            {
                ton = p.Add<ShadowsMidtonesHighlights>(true);
                AssetDatabase.AddObjectToAsset(ton, p);
            }
            ton.shadows.Override(new Vector4(0.90f, 1.00f, 1.07f, 0f));
            ton.midtones.Override(new Vector4(1f, 1f, 1f, 0f));
            ton.highlights.Override(new Vector4(1.04f, 1.00f, 0.94f, 0f));
            EditorUtility.SetDirty(p);
        }

        private static void Isik(string ad, Color renk, float siddet, float golge, Vector3 aci)
        {
            GameObject go = GameObject.Find(ad);
            if (go == null) return;
            Light l = go.GetComponent<Light>();
            l.color = renk;
            l.intensity = siddet;
            l.shadows = golge > 0f ? LightShadows.Soft : LightShadows.None;
            if (golge > 0f) l.shadowStrength = golge;
            l.transform.rotation = Quaternion.Euler(aci);
        }

        // ---------------------------------------------------------------- Yerleştirme yardımcıları

        private static Vector2 V(SimVektor2 p) => new Vector2(p.X, p.Y);

        private static Vector3 Yon(float derece, float r) =>
            new Vector3(Mathf.Sin(derece * Mathf.Deg2Rad) * r, 0f, Mathf.Cos(derece * Mathf.Deg2Rad) * r);

        private static Vector2 KenaraTasi(SimVektor2 g, float x, float z)
        {
            bool yan = x - Mathf.Abs(g.X) < z - Mathf.Abs(g.Y);
            return yan ? new Vector2(Mathf.Sign(g.X) * x, g.Y) : new Vector2(g.X, Mathf.Sign(g.Y) * z);
        }

        private static Transform Grup(Transform ebeveyn, string ad, Vector3 yer, float yon)
        {
            Transform t = new GameObject(ad).transform;
            t.SetParent(ebeveyn, false);
            t.localPosition = yer;
            t.localRotation = Quaternion.Euler(0f, yon, 0f);
            return t;
        }

        // EarthHill en uzak köşesinde 0,124 birim yarıçaplı ve 0,06 birim yüksektir.
        private static void Tumsek(Transform ebeveyn, Vector3 yer, float r, float yukseklik)
        {
            GameObject go = YerelKoy("EarthHill", ebeveyn, yer, 0f, new Vector3(r / 0.124f, yukseklik / 0.06f, r / 0.124f));
            var toprak = AssetDatabase.LoadAssetAtPath<Material>(Mat + "Mat_CamSera_Toprak.mat");
            foreach (Renderer k in go.GetComponentsInChildren<Renderer>()) k.sharedMaterial = toprak;
        }


        private static GameObject YerelKoy(string ad, Transform ebeveyn, Vector3 yer, float yon, Vector3 olcek)
        {
            bool yerel = ad == "Saksi" || ad == "Sandik" || ad == "Lamba";
            return YerelKoyYol(yerel ? Yerel + ad + ".fbx" : Bahce + ad + ".prefab", ebeveyn, yer, yon, olcek);
        }

        private static GameObject YerelKoyYol(string yol, Transform ebeveyn, Vector3 yer, float yon, Vector3 olcek)
        {
            GameObject pref = Yukle(yol);
            return Koy(pref, ebeveyn, pref.name, yer, yon, olcek, true);
        }

        private static GameObject Bitki(Transform ebeveyn, string ad, Vector3 yer, float yon, float olcek, float yassi = 1f) =>
            Koy(Yukle(Doga + "FBX/" + ad + ".fbx"), ebeveyn, ad, yer, yon, new Vector3(olcek, olcek * yassi, olcek), ad != "Fern_1");

        private static GameObject Koy(GameObject pref, Transform ebeveyn, string ad, Vector3 yer, float yon, Vector3 olcek, bool golge)
        {
            var go = (GameObject)PrefabUtility.InstantiatePrefab(pref, ebeveyn);
            go.name = ad;
            Transform t = go.transform;
            Quaternion kaynak = pref.transform.localRotation;
            // FBX kökü -90 derece yatıktır; ölçek dünyaya göre verildiği için yerel eksene çevrilir.
            Vector3 k = pref.transform.localScale;
            bool yatik = Mathf.Abs(Mathf.DeltaAngle(kaynak.eulerAngles.x, 270f)) < 1f;
            t.localPosition = yer;
            t.localRotation = Quaternion.Euler(0f, yon, 0f) * kaynak;
            t.localScale = Vector3.Scale(k, yatik ? new Vector3(olcek.x, olcek.z, olcek.y) : olcek);

            foreach (Collider c in go.GetComponentsInChildren<Collider>(true)) Object.DestroyImmediate(c);
            foreach (Renderer r in go.GetComponentsInChildren<Renderer>(true))
            {
                Material[] m = r.sharedMaterials;
                for (int i = 0; i < m.Length; i++)
                {
                    if (m[i] == null) { Debug.LogError("CamSera: bos materyal " + pref.name); continue; }
                    if (_esleme.TryGetValue(m[i].name, out Material kopya)) m[i] = kopya;
                    else if (!m[i].name.StartsWith("MatSavas06_")) Debug.LogError($"CamSera: eslenmemis materyal {m[i].name} ({pref.name})");
                }
                r.sharedMaterials = m;
                r.shadowCastingMode = golge ? ShadowCastingMode.On : ShadowCastingMode.Off;
                // Toon gölgesini kendi rampası çizer; URP kopyaları sahne gölgesini alır.
                r.receiveShadows = !m[0].name.StartsWith("MatSavas06_");
            }
            Duragan(go);
            return go;
        }

        private static void Duragan(GameObject go)
        {
            foreach (Transform t in go.GetComponentsInChildren<Transform>(true))
                GameObjectUtility.SetStaticEditorFlags(t.gameObject, StaticEditorFlags.BatchingStatic);
        }

        private static GameObject Yukle(string yol)
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(yol);
            if (go == null) throw new FileNotFoundException("CamSera: model yok, paket eksik", yol);
            return go;
        }

        private static void Klasor(string yol)
        {
            if (Directory.Exists(yol)) return;
            Directory.CreateDirectory(yol);
            AssetDatabase.Refresh();
        }
    }
}

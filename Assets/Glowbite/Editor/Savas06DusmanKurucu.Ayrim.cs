using System.Collections.Generic;
using System.IO;
using Glowbite.Sunum;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Editor
{
    /// <summary>
    /// Boya maskesi olmadan tür ayrımı: oran ve adım ritmi, yumuşak temas gölgesi, Kabuk'un pirinç kabuk çizgisi ve
    /// kor çekirdeği, Anaç'ın sırt ışıkları. Süsler kodla üretilen küçük mesh'lerdir ve gövde kemiğini izler;
    /// yerleri dinlenme pozundaki yüzeye ışın atılarak bulunur. Paket dosyalarına dokunmaz.
    /// </summary>
    public static partial class Savas06DusmanKurucu
    {
        private const string SusOnEk = "Sus_";

        /// <summary>Var olan prefab'lara ayrımı uygular; klip ve Animator yeniden üretilmez.</summary>
        public static void AyrimlariKur()
        {
            foreach (Tanim t in Tanimlar) AyrimKur(t);
        }

        private static void AyrimKur(Tanim t)
        {
            string yol = Prefab + "PF_" + t.Ad + "_Bocek.prefab";
            if (AssetDatabase.LoadAssetAtPath<GameObject>(yol) == null) { Debug.LogError("Savas06: once menu 15, prefab yok " + t.Ad); return; }
            using (var p = new PrefabUtility.EditPrefabContentsScope(yol))
            {
                Transform kok = p.prefabContentsRoot.transform;
                foreach (Transform x in kok.GetComponentsInChildren<Transform>(true))
                    if (x != null && x.name.StartsWith(SusOnEk)) Object.DestroyImmediate(x.gameObject);

                kok.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                kok.localScale = t.KokOlcek;
                var k = kok.GetComponent<Dusman3DKontrolcu>();
                k.temelOlcek = t.KokOlcek;
                k.adimSikligi = t.AdimSikligi;

                var smr = kok.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if (smr == null || smr.sharedMesh == null) { Debug.LogError("Savas06: paket eksik " + t.Klasor); return; }
                var y = new Yuzey(smr);
                k.temasGolgesi = TemasGolgesi(kok, y);
                if (t.Ad == "Kabuk") KabukSusu(kok, y);
                else if (t.Ad == "Anac") AnacSusu(kok, y);
            }
        }

        // ---- Temas gölgesi ----

        private static Transform TemasGolgesi(Transform kok, Yuzey y)
        {
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Object.DestroyImmediate(q.GetComponent<Collider>());
            q.name = SusOnEk + "TemasGolge";
            q.transform.SetParent(kok, false);
            q.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            // Bacak ucu ve anten dışarıda kalır: leke gövdenin altına oturur.
            Vector3 b = y.Sinir.size;
            q.transform.localScale = new Vector3(b.x * 1.05f / kok.localScale.x, b.z * 1.05f / kok.localScale.z, 1f);
            q.transform.position = new Vector3(0f, 0.02f, 0f);
            CizerAyarla(q.GetComponent<MeshRenderer>(), Savas06AtmosferKurucu.Disk("MatSavas06_BocekGolge", new Color(0.002f, 0.010f, 0.020f, 0.86f), 0.10f, 2985));
            return q.transform;
        }

        // ---- Kabuk ----

        private static void KabukSusu(Transform kok, Yuzey y)
        {
            Transform govde = Kemik(kok, "DEF_body");
            Vector3 orta = new Vector3(0f, 0f, govde.position.z);
            float ust = y.Tepe(orta);
            float boy = Mathf.Lerp(govde.position.y, ust, 0.42f);

            // Kabuğun arka ve yan kenarını dolaşan iki ince çizgi; tam arkada kor çekirdek için boşluk kalır.
            var kose = new List<Vector3>();
            var ucgen = new List<int>();
            const int Parca = 20;
            const float Bosluk = 17f, Bitis = 118f, YariEn = 0.034f, Disari = 0.016f;
            for (int yan = -1; yan <= 1; yan += 2)
            {
                var alt = new float[Parca + 1];
                var ustu = new float[Parca + 1];
                for (int i = 0; i <= Parca; i++)
                {
                    Vector3 d = Yon(yan * Mathf.Lerp(Bosluk, Bitis, i / (float)Parca));
                    alt[i] = y.Uzak(new Vector3(orta.x, boy - YariEn, orta.z), d);
                    ustu[i] = y.Uzak(new Vector3(orta.x, boy + YariEn, orta.z), d);
                }
                Yumusat(alt);
                Yumusat(ustu);
                for (int i = 0; i < Parca; i++)
                {
                    Vector3 a = Nokta(i, alt, -1f), b = Nokta(i, ustu, 1f), c = Nokta(i + 1, alt, -1f), e = Nokta(i + 1, ustu, 1f);
                    if (yan > 0) Dortgen(kose, ucgen, a, b, c, e);
                    else Dortgen(kose, ucgen, c, e, a, b);
                }

                Vector3 Nokta(int i, float[] r, float yon)
                {
                    float o = i / (float)Parca;
                    // Uçlara doğru incelir.
                    float en = YariEn * Mathf.Clamp01(Mathf.Min(o, 1f - o) * 6f + 0.12f);
                    return new Vector3(orta.x, boy + yon * en, orta.z) + Yon(yan * Mathf.Lerp(Bosluk, Bitis, o)) * (r[i] + Disari);
                }
            }
            Material pirinc = Savas08LowPolyKurucu.MatYuzey(Mat + "Mat_Kabuk_Cizgi.mat", null, new Color(0.66f, 0.50f, 0.27f), 0f, 1f);
            pirinc.SetFloat("_Smoothness", 0.28f);
            pirinc.SetFloat("_LosTaban", 0.26f);
            pirinc.SetFloat("_Cull", (float)CullMode.Off);
            Sus("KabukCizgi", govde, MeshKaydet("Mesh_KabukCizgi", kose, ucgen), pirinc, Vector3.zero, Vector3.one);

            Vector3 arka = Yon(0f);
            Vector3 merkez = new Vector3(orta.x, boy, orta.z);
            Sus("KorCekirdek", govde, Cokyuzlu(), IsikMat("Mat_Kabuk_Kor", new Color(1.55f, 0.56f, 0.15f)), merkez + arka * (y.Uzak(merkez, arka) - 0.01f), new Vector3(0.19f, 0.19f, 0.13f));
        }

        // 0 derece tam arkadır (-Z), artı açı sağa döner.
        private static Vector3 Yon(float derece) => Quaternion.Euler(0f, derece, 0f) * Vector3.back;

        private static void Yumusat(float[] r)
        {
            for (int tur = 0; tur < 3; tur++)
            {
                var e = (float[])r.Clone();
                for (int i = 0; i < r.Length; i++) r[i] = (e[Mathf.Max(i - 1, 0)] + 2f * e[i] + e[Mathf.Min(i + 1, r.Length - 1)]) * 0.25f;
            }
        }

        // ---- Anaç ----

        private static void AnacSusu(Transform kok, Yuzey y)
        {
            Material isik = IsikMat("Mat_Anac_SirtIsik", new Color(0.42f, 0.55f, 1.15f));
            string[] kemik = { "DEF_abdomen_01", "DEF_abdomen_02", "DEF_abdomen_03", "DEF_abdomen_04" };
            float[] cap = { 0.13f, 0.17f, 0.15f, 0.10f };
            for (int i = 0; i < kemik.Length; i++)
            {
                Transform b = Kemik(kok, kemik[i]);
                Vector3 yer = new Vector3(0f, 0f, b.position.z);
                yer.y = y.Tepe(yer) - 0.005f;
                Sus("SirtIsik_" + i, b, Cokyuzlu(), isik, yer, new Vector3(cap[i], cap[i] * 0.45f, cap[i]));
            }
        }

        // ---- Ortak ----

        private static Material IsikMat(string ad, Color isima)
        {
            Material m = Savas08LowPolyKurucu.MatYuzey(Mat + ad + ".mat", null, new Color(isima.r, isima.g, isima.b) * 0.25f, 0f, 1f);
            m.SetColor("_EmissionColor", isima);
            return m;
        }

        private static void Sus(string ad, Transform kemik, Mesh mesh, Material mat, Vector3 yer, Vector3 boy)
        {
            var go = new GameObject(SusOnEk + ad, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetPositionAndRotation(yer, Quaternion.identity);
            go.transform.localScale = boy;
            go.transform.SetParent(kemik, true);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            CizerAyarla(go.GetComponent<MeshRenderer>(), mat);
        }

        private static void CizerAyarla(MeshRenderer r, Material mat)
        {
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            r.lightProbeUsage = LightProbeUsage.Off;
        }

        private static Transform Kemik(Transform kok, string ad)
        {
            foreach (Transform x in kok.GetComponentsInChildren<Transform>(true)) if (x.name == ad) return x;
            throw new InvalidDataException("Kemik yok: " + ad);
        }

        private static void Dortgen(List<Vector3> kose, List<int> ucgen, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
        {
            int n = kose.Count;
            kose.AddRange(new[] { a, b, c, d });
            ucgen.AddRange(new[] { n, n + 1, n + 2, n + 2, n + 1, n + 3 });
        }

        /// <summary>Çapı 1 olan yirmi yüzlü: düz gölgeli, 20 üçgen.</summary>
        private static Mesh Cokyuzlu()
        {
            float f = (1f + Mathf.Sqrt(5f)) * 0.5f;
            Vector3[] v =
            {
                new Vector3(-1, f, 0), new Vector3(1, f, 0), new Vector3(-1, -f, 0), new Vector3(1, -f, 0), new Vector3(0, -1, f), new Vector3(0, 1, f),
                new Vector3(0, -1, -f), new Vector3(0, 1, -f), new Vector3(f, 0, -1), new Vector3(f, 0, 1), new Vector3(-f, 0, -1), new Vector3(-f, 0, 1)
            };
            int[] u =
            {
                0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8,
                3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1
            };
            var kose = new List<Vector3>();
            var ucgen = new List<int>();
            for (int i = 0; i < u.Length; i++) { kose.Add(v[u[i]].normalized * 0.5f); ucgen.Add(i); }
            return MeshKaydet("Mesh_Cokyuzlu", kose, ucgen);
        }

        /// <summary>İki sivri tepeli ince üçgen kıymık: düz gölgeli, 6 üçgen.</summary>
        public static Mesh Kiymik()
        {
            Vector3[] taban = { new Vector3(-0.50f, 0f, -0.34f), new Vector3(0.02f, 0.03f, 0.56f), new Vector3(0.48f, -0.02f, -0.22f) };
            Vector3 ust = new Vector3(0.02f, 0.17f, -0.02f), alt = new Vector3(-0.03f, -0.11f, 0.02f);
            var kose = new List<Vector3>();
            var ucgen = new List<int>();
            for (int i = 0; i < 3; i++)
            {
                Vector3 a = taban[i], b = taban[(i + 1) % 3];
                kose.AddRange(new[] { a, b, ust, b, a, alt });
            }
            for (int i = 0; i < kose.Count; i++) ucgen.Add(i);
            return MeshKaydet("Mesh_KabukKiymik", kose, ucgen);
        }

        // Köşeler paylaşılmaz: her üçgen kendi düz normalini alır. Var olan dosyanın kimliği korunur.
        private static Mesh MeshKaydet(string ad, List<Vector3> kose, List<int> ucgen)
        {
            string yol = Prefab + ad + ".asset";
            var m = AssetDatabase.LoadAssetAtPath<Mesh>(yol);
            bool yeni = m == null;
            if (yeni) m = new Mesh();
            m.Clear();
            m.name = ad;
            m.SetVertices(kose);
            m.SetUVs(0, new List<Vector2>(new Vector2[kose.Count]));
            m.SetTriangles(ucgen, 0);
            m.RecalculateNormals();
            m.RecalculateBounds();
            if (yeni) AssetDatabase.CreateAsset(m, yol);
            else EditorUtility.SetDirty(m);
            return m;
        }

        /// <summary>Dinlenme pozundaki yüzey, dünya uzayında. Paket mesh'i okumaya kapalıdır; pişmiş kopya okunur.</summary>
        private sealed class Yuzey
        {
            private readonly Vector3[] _v;
            private readonly int[] _u;
            public readonly Bounds Sinir;

            public Yuzey(SkinnedMeshRenderer smr)
            {
                var poz = new Mesh();
                smr.BakeMesh(poz, true);
                _v = poz.vertices;
                _u = poz.triangles;
                for (int i = 0; i < _v.Length; i++) _v[i] = smr.transform.TransformPoint(_v[i]);
                Sinir = new Bounds(_v[0], Vector3.zero);
                foreach (Vector3 p in _v) Sinir.Encapsulate(p);
                Object.DestroyImmediate(poz);
            }

            public float Tepe(Vector3 yer)
            {
                float y = Uzak(new Vector3(yer.x, 0f, yer.z), Vector3.up);
                return y;
            }

            /// <summary>Işının yüzeyi en son kestiği uzaklık; kesmezse 0.</summary>
            public float Uzak(Vector3 o, Vector3 d)
            {
                float en = 0f;
                for (int i = 0; i < _u.Length; i += 3)
                {
                    Vector3 a = _v[_u[i]], e1 = _v[_u[i + 1]] - a, e2 = _v[_u[i + 2]] - a;
                    Vector3 h = Vector3.Cross(d, e2);
                    float det = Vector3.Dot(e1, h);
                    if (Mathf.Abs(det) < 1e-9f) continue;
                    Vector3 s = o - a;
                    float u = Vector3.Dot(s, h) / det;
                    if (u < 0f || u > 1f) continue;
                    Vector3 q = Vector3.Cross(s, e1);
                    float w = Vector3.Dot(d, q) / det;
                    if (w < 0f || u + w > 1f) continue;
                    en = Mathf.Max(en, Vector3.Dot(e2, q) / det);
                }
                return en;
            }
        }
    }
}

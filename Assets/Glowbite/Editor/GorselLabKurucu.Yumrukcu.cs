using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object = UnityEngine.Object;

namespace Glowbite.EditorAraclari
{
    // Yumrukçu (menü 8): KayKit Barbarian gövdesine kabile dövmesi ve ağır pirinç eldiven.
    // KayKit dokusu renk paletidir, tenin tamamı aynı kareyi paylaşır; dövme oraya çizilemez. Bu yüzden projedeki doku kopyası
    // iki kat genişler: sol yarı özgün palet, sağ yarı tenin gövdeden izdüşümü. KayKit klasörüne yazılmaz.
    public static partial class GorselLabKurucu
    {
        private const string DovmeYolu = OrmanKok + "Textures/T_Kahraman_Dovmeli.png";
        private const int DovmeBoy = 1024;
        private static readonly Color Murekkebi = new Color(0.075f, 0.125f, 0.165f);

        // İzdüşüm karoları: sağ yarıdaki piksel köşesi, metre başına piksel ve metrik başlangıç.
        private enum DovmeKaro { Yok = -1, GovdeOn, GovdeArka, KolOn, KolArka, KolUst, Tepe }
        private static readonly (int x, int y, float olcek, Vector2 bas)[] DovmeKarolari =
        {
            (10, 10, 480f, new Vector2(-0.42f, 0.72f)), (430, 10, 480f, new Vector2(-0.42f, 0.72f)),
            (10, 330, 480f, new Vector2(-0.62f, 0.94f)), (10, 500, 480f, new Vector2(-0.62f, 0.94f)),
            (10, 670, 480f, new Vector2(-0.62f, -0.16f)), (640, 330, 310f, new Vector2(-0.58f, -0.58f))
        };
        // Eldiven renkleri: koyu pirinç, sıcak altın, gölgeli iç.
        private static readonly (Vector2 uv, Color alt, Color ust)[] EldivenRenk =
        {
            (new Vector2(700f, 760f), new Color(0.30f, 0.18f, 0.075f), new Color(0.46f, 0.29f, 0.12f)),
            (new Vector2(800f, 760f), new Color(0.80f, 0.48f, 0.13f), new Color(1.00f, 0.72f, 0.28f)),
            (new Vector2(900f, 760f), new Color(0.15f, 0.09f, 0.045f), new Color(0.20f, 0.12f, 0.06f))
        };

        private static Vector2 KaroYeri(DovmeKaro k, Vector3 p)
        {
            var (x, y, olcek, bas) = DovmeKarolari[(int)k];
            Vector2 m = k == DovmeKaro.KolUst || k == DovmeKaro.Tepe ? new Vector2(p.x, p.z) : new Vector2(p.x, p.y);
            return new Vector2(x, y) + (m - bas) * olcek;
        }

        private static DovmeKaro KaroSec(Vector3 orta, Vector3 nor, Vector2 uv)
        {
            if (uv.x > 0.125f || uv.y < 0.75f) return DovmeKaro.Yok; // Ten dışı: kuşak, kürk, sakal.
            if (orta.y > 1.35f) return orta.y > 1.62f && nor.y > 0.30f ? DovmeKaro.Tepe : DovmeKaro.Yok;
            bool kol = Mathf.Abs(orta.x) > 0.10f && new Vector2(orta.y - 1.10f, orta.z).magnitude < 0.135f;
            if (!kol) return nor.z >= 0f ? DovmeKaro.GovdeOn : DovmeKaro.GovdeArka;
            if (nor.y > 0.60f) return DovmeKaro.KolUst;
            return nor.y < -0.70f ? DovmeKaro.Yok : nor.z >= 0f ? DovmeKaro.KolOn : DovmeKaro.KolArka;
        }

        private static float Hat(Vector2 p, Vector2 a, Vector2 b, float yari) => ArayuzCizgi(p, a, b) - yari;
        private static float ArayuzCizgi(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            return (p - a - ab * Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude)).magnitude;
        }

        /// <summary>Kabile deseni gövdedeki konumdan okunur: karolar arasında kesilmez. Negatif değer mürekkep içidir (metre).</summary>
        private static float Desen(DovmeKaro k, Vector3 p)
        {
            float ax = Mathf.Abs(p.x), d = 9f;
            void Ekle(float v) => d = Mathf.Min(d, v);
            if (k == DovmeKaro.GovdeOn)
            {
                // Göğüsten omza açılan pençe çizgileri ve göbek üstünde rün.
                var q = new Vector2(ax, p.y);
                for (int i = 0; i < 3; i++)
                    Ekle(Hat(q, new Vector2(0.07f + i * 0.045f, 0.85f + i * 0.030f), new Vector2(0.33f, 1.02f + i * 0.055f), 0.016f - i * 0.002f));
                Ekle(Mathf.Abs(Mathf.Abs(p.x) + Mathf.Abs(p.y - 0.875f) - 0.048f) - 0.011f);
                Ekle(Hat(q, new Vector2(0f, 0.93f), new Vector2(0f, 1.04f), 0.011f));
            }
            else if (k == DovmeKaro.GovdeArka)
            {
                // Omurga boyunca rün direği; yukarı açılan üç dal.
                var q = new Vector2(ax, p.y);
                Ekle(Hat(q, new Vector2(0f, 0.80f), new Vector2(0f, 1.24f), 0.016f));
                for (int i = 0; i < 3; i++) Ekle(Hat(q, new Vector2(0f, 0.82f + i * 0.105f), new Vector2(0.27f - i * 0.02f, 0.94f + i * 0.105f), 0.018f));
                Ekle(Mathf.Abs(ax + Mathf.Abs(p.y - 1.00f) - 0.085f) - 0.013f);
            }
            else if (k == DovmeKaro.Tepe)
            {
                // Kel başta alından enseye üç koşut hat ve iki çentik.
                var q = new Vector2(ax, p.z);
                Ekle(Hat(q, new Vector2(0f, -0.42f), new Vector2(0f, 0.30f), 0.026f));
                Ekle(Hat(q, new Vector2(0.13f, -0.38f), new Vector2(0.13f, 0.12f), 0.020f));
                Ekle(Hat(q, new Vector2(0.13f, 0.12f), new Vector2(0.27f, 0.26f), 0.020f));
                Ekle(Hat(q, new Vector2(0.13f, -0.12f), new Vector2(0.31f, 0.04f), 0.020f));
            }
            else
            {
                // Omuzda sivri dişler, ön kolda iki halka.
                float aci = Mathf.Atan2(p.y - 1.10f, p.z) / (Mathf.PI * 2f), dis = Mathf.Abs(Mathf.Repeat(aci * 6f, 1f) * 2f - 1f);
                Ekle(Mathf.Max(ax - (0.165f + 0.10f * dis), 0.12f - ax));
                Ekle(Mathf.Abs(ax - 0.415f) - 0.013f);
                Ekle(Mathf.Abs(ax - 0.455f) - 0.008f);
                Ekle(Mathf.Abs(ax - (0.485f + 0.035f * dis)) - 0.010f);
            }
            return d;
        }

        /// <summary>Tene dövme karosu açar, eldiveni el kemiğine kaynatır: karakter yine tek mesh ve tek çizimdir.</summary>
        private static Mesh YumrukcuGovdesi(Mesh ham, Transform[] kemik, Dictionary<string, Transform> b, out Texture2D doku)
        {
            var palet = new Texture2D(2, 2);
            if (!palet.LoadImage(File.ReadAllBytes(KayKitKarakter + "barbarian_texture.png"))) throw new InvalidOperationException("barbarian_texture okunamadi");
            var hedef = new Color[DovmeBoy * 2 * DovmeBoy];
            var dolu = new byte[hedef.Length];
            for (int y = 0; y < DovmeBoy; y++)
                for (int x = 0; x < DovmeBoy; x++)
                    hedef[y * DovmeBoy * 2 + x] = palet.GetPixelBilinear((x + 0.5f) / DovmeBoy, (y + 0.5f) / DovmeBoy);
            Color ten = palet.GetPixelBilinear(0.0625f, 0.875f);
            for (int y = 0; y < DovmeBoy; y++) for (int x = DovmeBoy; x < DovmeBoy * 2; x++) hedef[y * DovmeBoy * 2 + x] = ten;

            Vector3[] hv = ham.vertices, hn = ham.normals;
            Vector2[] hu = ham.uv;
            BoneWeight[] hw = ham.boneWeights;
            int[] ht = ham.triangles;
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var uv = new List<Vector2>();
            var w = new List<BoneWeight>();
            var t = new List<int>();
            var sira = new Dictionary<(int, DovmeKaro), int>();
            int tenUcgen = 0;
            for (int i = 0; i < ht.Length; i += 3)
            {
                int a = ht[i], c = ht[i + 1], e = ht[i + 2];
                DovmeKaro k = KaroSec((hv[a] + hv[c] + hv[e]) / 3f, (hn[a] + hn[c] + hn[e]).normalized, (hu[a] + hu[c] + hu[e]) / 3f);
                if (k != DovmeKaro.Yok) { Pisir(k, hv[a], hv[c], hv[e], hu[a], hu[c], hu[e]); tenUcgen++; }
                for (int j = 0; j < 3; j++)
                {
                    int s = ht[i + j];
                    if (!sira.TryGetValue((s, k), out int yeni))
                    {
                        sira[(s, k)] = yeni = v.Count;
                        v.Add(hv[s]); n.Add(hn[s]); w.Add(hw[s]);
                        uv.Add(k == DovmeKaro.Yok ? new Vector2(hu[s].x * 0.5f, hu[s].y) : KaroUv(KaroYeri(k, hv[s])));
                    }
                    t.Add(yeni);
                }
            }
            if (tenUcgen < 200) throw new InvalidOperationException("Dovme icin ten ucgeni bulunamadi: " + tenUcgen);

            void Pisir(DovmeKaro k, Vector3 a, Vector3 c, Vector3 e, Vector2 ua, Vector2 uc, Vector2 ue)
            {
                Vector2 pa = KaroYeri(k, a), pc = KaroYeri(k, c), pe = KaroYeri(k, e);
                float alan = (pc.x - pa.x) * (pe.y - pa.y) - (pe.x - pa.x) * (pc.y - pa.y);
                if (Mathf.Abs(alan) < 1e-4f) return;
                const int pay = 4; // Küçülen dokuda komşu renk sızmasın.
                int x0 = Mathf.FloorToInt(Mathf.Min(pa.x, pc.x, pe.x)) - pay, x1 = Mathf.CeilToInt(Mathf.Max(pa.x, pc.x, pe.x)) + pay;
                int y0 = Mathf.FloorToInt(Mathf.Min(pa.y, pc.y, pe.y)) - pay, y1 = Mathf.CeilToInt(Mathf.Max(pa.y, pc.y, pe.y)) + pay;
                for (int y = Mathf.Max(0, y0); y <= Mathf.Min(DovmeBoy - 1, y1); y++)
                    for (int x = Mathf.Max(0, x0); x <= Mathf.Min(DovmeBoy - 1, x1); x++)
                    {
                        var p = new Vector2(x + 0.5f, y + 0.5f);
                        float g = ((p.x - pa.x) * (pe.y - pa.y) - (pe.x - pa.x) * (p.y - pa.y)) / alan, h = ((pc.x - pa.x) * (p.y - pa.y) - (p.x - pa.x) * (pc.y - pa.y)) / alan, f = 1f - g - h;
                        bool ic = f >= -0.001f && g >= -0.001f && h >= -0.001f;
                        int no = y * DovmeBoy * 2 + DovmeBoy + x;
                        if (dolu[no] == 2 || !ic && dolu[no] == 1) continue;
                        if (!ic)
                        {
                            f = Mathf.Max(0f, f); g = Mathf.Max(0f, g); h = Mathf.Max(0f, h);
                            float top = f + g + h;
                            f /= top; g /= top; h /= top;
                            if ((pa * f + pc * g + pe * h - p).sqrMagnitude > pay * pay) continue;
                        }
                        dolu[no] = (byte)(ic ? 2 : 1);
                        Vector2 u = ua * f + uc * g + ue * h;
                        float mur = Mathf.Clamp01(0.5f - Desen(k, a * f + c * g + e * h) * DovmeKarolari[(int)k].olcek * 0.6f);
                        Color c0 = palet.GetPixelBilinear(u.x, u.y);
                        hedef[no] = Color.Lerp(c0, Murekkebi, 0.90f * mur);
                    }
            }

            foreach (var (yer, alt, ust) in EldivenRenk)
                for (int y = -40; y < 40; y++) for (int x = -40; x < 40; x++)
                    hedef[((int)yer.y + y) * DovmeBoy * 2 + DovmeBoy + (int)yer.x + x] = Color.Lerp(alt, ust, (y + 40f) / 80f);

            foreach (string y in new[] { "r", "l" })
            {
                Transform el = b["hand." + y];
                int kemikNo = Array.IndexOf(kemik, el);
                if (kemikNo < 0) throw new InvalidOperationException("El kemigi gövdede yok");
                (Vector3 kok, Quaternion yon) = EldivenEkseni(b, y);
                void Kaynat(Mesh m, float boy, int renk)
                {
                    Vector3[] mv = m.vertices, mn = m.normals;
                    int taban = v.Count;
                    float enBuyuk = Mathf.Max(0.001f, mv.Max(p => p.y));
                    for (int i = 0; i < mv.Length; i++)
                    {
                        v.Add(kok + yon * (mv[i] + Vector3.up * boy));
                        n.Add(yon * mn[i]);
                        uv.Add(KaroUv(EldivenRenk[renk].uv + Vector2.up * Mathf.Lerp(-32f, 32f, mv[i].y / enBuyuk)));
                        w.Add(new BoneWeight { boneIndex0 = kemikNo, weight0 = 1f });
                    }
                    t.AddRange(m.triangles.Select(i => i + taban));
                    Object.DestroyImmediate(m);
                }
                // Kol ağzına doğru açılan bilezik, kalın dudaklar, üstte ağır yumruk bloğu ve muşta plakası.
                Kaynat(Prizma(8, 0.215f, 0.165f, 0.215f), 0.575f, 0);
                Kaynat(Halka("AgizDudak", 0.236f, 0.150f, 0.045f), 0.560f, 1);
                Kaynat(Halka("BilekDudak", 0.200f, 0.120f, 0.032f), 0.775f, 1);
                Kaynat(Prizma(8, 0.175f, 0.215f, 0.120f), 0.805f, 0);
                Kaynat(Halka("Musta", 0.232f, 0.140f, 0.042f), 0.900f, 1);
                Kaynat(Prizma(8, 0.215f, 0.150f, 0.075f), 0.940f, 0);
                Kaynat(Prizma(8, 0.110f, 0.085f, 0.022f), 1.010f, 2);
            }

            var g2 = new Mesh { name = ham.name, indexFormat = IndexFormat.UInt16 };
            g2.SetVertices(v);
            g2.SetNormals(n);
            g2.SetUVs(0, uv);
            g2.boneWeights = w.ToArray();
            g2.bindposes = ham.bindposes;
            g2.SetTriangles(t, 0);
            g2.RecalculateBounds();
            MeshUtility.Optimize(g2);
            MeshUtility.SetMeshCompression(g2, ModelImporterMeshCompression.Low);
            Object.DestroyImmediate(palet);
            Object.DestroyImmediate(ham);

            var cikti = new Texture2D(DovmeBoy * 2, DovmeBoy, TextureFormat.RGB24, false);
            cikti.SetPixels(hedef);
            File.WriteAllBytes(DovmeYolu, cikti.EncodeToPNG());
            Object.DestroyImmediate(cikti);
            AssetDatabase.ImportAsset(DovmeYolu, ImportAssetOptions.ForceSynchronousImport);
            var imp = (TextureImporter)AssetImporter.GetAtPath(DovmeYolu);
            imp.textureType = TextureImporterType.Default;
            imp.maxTextureSize = DovmeBoy * 2;
            imp.mipmapEnabled = true;
            imp.wrapMode = TextureWrapMode.Clamp;
            imp.SaveAndReimport();
            doku = AssetDatabase.LoadAssetAtPath<Texture2D>(DovmeYolu);
            Rapor($"ORMAN yumrukcu: {tenUcgen} ten ucgeni dovmeli, govde {t.Count / 3} ucgen");
            return g2;
        }

        private static Vector2 KaroUv(Vector2 piksel) => new Vector2((DovmeBoy + piksel.x) / (DovmeBoy * 2f), piksel.y / DovmeBoy);

        /// <summary>Eldiven uzunlukları gövde ortasından ölçülür; +Y kolun ucuna bakar (bağ pozunda kol yana açıktır).</summary>
        private static (Vector3 kok, Quaternion yon) EldivenEkseni(Dictionary<string, Transform> b, string y)
        {
            Vector3 el = b["hand." + y].position, d = new Vector3(Mathf.Sign(el.x), 0f, 0f);
            return (new Vector3(0f, el.y, el.z), Quaternion.FromToRotation(Vector3.up, d));
        }

        /// <summary>Eldivenin ışıyan parçaları tek mesh: bilezik damarı ve üç muşta gözü. Merkezi bilektedir, vuruşta kabarır.</summary>
        private static Mesh EldivenIsigi(float merkez)
        {
            var parca = new List<CombineInstance>();
            void Koy(Mesh m, Vector3 yer) => parca.Add(new CombineInstance { mesh = m, transform = Matrix4x4.Translate(yer - Vector3.up * merkez) });
            Koy(Halka("IsikDamar", 0.206f, 0.150f, 0.038f), Vector3.up * 0.675f);
            for (int i = 0; i < 3; i++)
            {
                float a = i * Mathf.PI * 2f / 3f;
                Koy(Prizma(6, 0.040f, 0.022f, 0.040f), new Vector3(Mathf.Sin(a) * 0.105f, 1.008f, Mathf.Cos(a) * 0.105f));
            }
            var mesh = new Mesh { name = "EldivenIsigi" };
            mesh.CombineMeshes(parca.ToArray(), true, true);
            foreach (CombineInstance c in parca) Object.DestroyImmediate(c.mesh);
            return mesh;
        }
    }
}

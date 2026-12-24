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
    // Faz 2B: çevre silahları ve keşif ödülleri. Yerler ve boylar SektorHaritasi.OrmanSeferi'nden okunur.
    // Duran parçalar (çanak, köprü başı, niş, kaide) haritayla birleşir; oynayanlar kendi kökünde kalır (menü 16).
    public static partial class GorselLabKurucu
    {
        private const string CevreKoku = "CevreSilahlari";
        private static readonly Color AhsapRenk = new Color(0.33f, 0.225f, 0.135f), TasRenk = new Color(0.115f, 0.135f, 0.165f),
            YosunRenk = new Color(0.135f, 0.215f, 0.120f), KokRenk = new Color(0.135f, 0.085f, 0.150f);

        // ---------------------------------------------------------------- Köşe renkli mesh yardımcıları

        /// <summary>_KoseRenk açık materyalin okuduğu renk: üst yüzün karekökü ve yan yüzün üst yüze oranı.</summary>
        private static Color Kod(Color ust, float yan)
        {
            Color c = ust.linear;
            return new Color(Mathf.Sqrt(c.r), Mathf.Sqrt(c.g), Mathf.Sqrt(c.b), yan);
        }

        private sealed class MeshYigini
        {
            private readonly List<CombineInstance> _parca = new List<CombineInstance>();
            private readonly List<Mesh> _gecici = new List<Mesh>();

            public void Ekle(Mesh kaynak, Matrix4x4 d, Color ust, float yan)
            {
                Mesh m = Object.Instantiate(kaynak);
                m.colors = Enumerable.Repeat(Kod(ust, yan), m.vertexCount).ToArray();
                _gecici.Add(m);
                for (int s = 0; s < m.subMeshCount; s++) _parca.Add(new CombineInstance { mesh = m, subMeshIndex = s, transform = d });
            }

            public void Ekle(Mesh hazirRenkli, Matrix4x4 d) => _parca.Add(new CombineInstance { mesh = hazirRenkli, transform = d });

            public Mesh Bitir(string ad)
            {
                var m = new Mesh { name = ad };
                m.CombineMeshes(_parca.ToArray(), true, true);
                m.RecalculateBounds();
                foreach (Mesh g in _gecici) Object.DestroyImmediate(g);
                return m;
            }
        }

        private static Mesh ModelMesh(string yol, string dugum = null)
        {
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>(yol + ".fbx");
            if (fbx == null) throw new InvalidOperationException("Model yok: " + yol);
            return fbx.GetComponentsInChildren<MeshFilter>().First(f => dugum == null || f.name == dugum).sharedMesh;
        }

        private static Mesh YuzluMesh(List<Vector3> v, List<Color> c)
        {
            var m = new Mesh();
            m.SetVertices(v);
            if (c != null) m.SetColors(c);
            m.SetTriangles(Enumerable.Range(0, v.Count).ToArray(), 0);
            m.uv = new Vector2[v.Count];
            m.RecalculateNormals();
            m.RecalculateBounds();
            return m;
        }

        /// <summary>Kenarları pahlı kutu, ortası sıfırda: tahta ve kiriş düz kesik durmaz.</summary>
        private static Mesh PahliKutu(float en, float boy, float derin, float pah)
        {
            var v = new List<Vector3>();
            void Dort(Vector3 a, Vector3 b, Vector3 c, Vector3 d) { v.Add(a); v.Add(b); v.Add(c); v.Add(a); v.Add(c); v.Add(d); }
            float x = en * 0.5f, y = boy * 0.5f, z = derin * 0.5f;
            Vector3 P(float a, float b, float c) => new Vector3(a, b, c);
            float xi = x - pah, zi = z - pah;
            Dort(P(-xi, y, -zi), P(-xi, y, zi), P(xi, y, zi), P(xi, y, -zi));
            float o = y - pah;
            Dort(P(-xi, y, -zi), P(xi, y, -zi), P(x, o, -z), P(-x, o, -z));
            Dort(P(xi, y, zi), P(-xi, y, zi), P(-x, o, z), P(x, o, z));
            Dort(P(-xi, y, zi), P(-xi, y, -zi), P(-x, o, -z), P(-x, o, z));
            Dort(P(xi, y, -zi), P(xi, y, zi), P(x, o, z), P(x, o, -z));
            Dort(P(-x, o, -z), P(x, o, -z), P(x, -y, -z), P(-x, -y, -z));
            Dort(P(x, o, z), P(-x, o, z), P(-x, -y, z), P(x, -y, z));
            Dort(P(-x, o, z), P(-x, o, -z), P(-x, -y, -z), P(-x, -y, z));
            Dort(P(x, o, -z), P(x, o, z), P(x, -y, z), P(x, -y, -z));
            Dort(P(-x, -y, -z), P(x, -y, -z), P(x, -y, z), P(-x, -y, z));
            return YuzluMesh(v, null);
        }

        /// <summary>Yüzlü torna: profil noktaları (yarıçap, y), her kuşağın kendi rengi. Kenarlar hafif düzensizdir.</summary>
        private static Mesh Torna(Vector2[] profil, Color[] kusak, int kenar, float sapma, System.Random r)
        {
            var oran = new float[kenar];
            for (int i = 0; i < kenar; i++) oran[i] = 1f + ((float)r.NextDouble() - 0.5f) * 2f * sapma;
            Vector3 N(int p, int i)
            {
                float a = (i % kenar) * Mathf.PI * 2f / kenar + p * 0.16f;
                return new Vector3(Mathf.Sin(a) * profil[p].x * oran[i % kenar], profil[p].y, Mathf.Cos(a) * profil[p].x * oran[i % kenar]);
            }
            var v = new List<Vector3>();
            var c = new List<Color>();
            for (int p = 0; p < profil.Length - 1; p++)
                for (int i = 0; i < kenar; i++)
                {
                    Vector3 a = N(p, i), b = N(p, i + 1), d = N(p + 1, i), e = N(p + 1, i + 1);
                    if (profil[p].x > 0.001f) { v.Add(a); v.Add(b); v.Add(e); for (int k = 0; k < 3; k++) c.Add(kusak[p]); }
                    if (profil[p + 1].x > 0.001f) { v.Add(a); v.Add(e); v.Add(d); for (int k = 0; k < 3; k++) c.Add(kusak[p]); }
                }
            return YuzluMesh(v, c);
        }

        /// <summary>Toplamalı ışık şeridi: çizginin ortası dolu, iki yanı sıfır.</summary>
        private static Mesh IsikSeridi(IEnumerable<Vector3[]> yollar, float en, Vector3 disari)
        {
            var v = new List<Vector3>();
            var c = new List<Color>();
            var t = new List<int>();
            foreach (Vector3[] y in yollar)
                for (int i = 0; i < y.Length - 1; i++)
                {
                    Vector3 yan = Vector3.Cross(disari, (y[i + 1] - y[i]).normalized).normalized * en;
                    float g0 = i == 0 ? 0.35f : 1f, g1 = i == y.Length - 2 ? 0.35f : 1f;
                    int n = v.Count;
                    v.AddRange(new[] { y[i] - yan, y[i], y[i] + yan, y[i + 1] - yan, y[i + 1], y[i + 1] + yan });
                    c.AddRange(new[] { new Color(1, 1, 1, 0), new Color(1, 1, 1, g0), new Color(1, 1, 1, 0), new Color(1, 1, 1, 0), new Color(1, 1, 1, g1), new Color(1, 1, 1, 0) });
                    foreach (int k in new[] { 0, 3, 4, 0, 4, 1, 1, 4, 5, 1, 5, 2 }) t.Add(n + k);
                }
            var m = new Mesh();
            m.SetVertices(v);
            m.SetColors(c);
            m.SetTriangles(t, 0);
            m.RecalculateBounds();
            return m;
        }

        // ---------------------------------------------------------------- Haritayla birleşen duran parçalar

        private static bool KopruAraligi(float z, out float sol, out float sag)
        {
            _sefer.AcikAraliklar(z, _aralik);
            foreach ((float a, float b) in _aralik)
                if (_sefer.Kopru.Merkez.X > a && _sefer.Kopru.Merkez.X < b) { sol = a; sag = b; return true; }
            sol = sag = 0f;
            return false;
        }

        // Köprünün altındaki boşluk: karo satırı kutunun kenarında biter, köprüye sarkmaz.
        private static bool BoslukKes(float x, ref float za, ref float zb)
        {
            if (!_sefer.KopruVar || Mathf.Abs(x - _sefer.Kopru.Merkez.X) > _sefer.Kopru.YariGenislik + 0.5f) return true;
            float alt = _sefer.Kopru.Merkez.Y - _sefer.Kopru.YariDerinlik, ust = _sefer.Kopru.Merkez.Y + _sefer.Kopru.YariDerinlik;
            if (za < alt && zb > alt) zb = alt;
            else if (za < ust && zb > ust) za = ust;
            else if (za >= alt && zb <= ust) return false;
            return zb - za > 0.12f;
        }

        private static bool KosedeMi(float x, float z) =>
            _sefer.KoseVar && Mathf.Abs(x - _sefer.Kose.X) < 1.95f && z > _sefer.Kose.Y - 0.35f && z < _sefer.Kose.Y + 2.9f;

        private static void SeferCevreDekor(Transform ust)
        {
            Material aile = AileMat("AileTas", _patika, 0.99f, 1.06f, 0.15f, 0.27f, 0.02f);
            var r = new System.Random(83);
            float R(float a, float b) => a + (float)r.NextDouble() * (b - a);

            // Asit çanağı: kırık taş halka, içi koyu. Kıyı alçaktır; yürüyen ayağı örtmez.
            for (int i = 0; i < _sefer.Asitler.Length; i++)
            {
                AsitBirikintisi a = _sefer.Asitler[i];
                float y = SeferKat(a.Konum.Y) + 0.03f, yari = a.Yaricap;
                Color dip = Kod(new Color(0.045f, 0.060f, 0.035f), 0.8f), dis = Kod(TasRenk * 0.92f, 0.55f), ic = Kod(new Color(0.105f, 0.118f, 0.062f), 0.6f);
                Mesh canak = Torna(new[] { new Vector2(yari * 1.24f, -0.02f), new Vector2(yari * 1.15f, 0.085f), new Vector2(yari * 1.03f, 0.10f), new Vector2(yari * 0.96f, 0.028f), new Vector2(0f, 0.022f) },
                    new[] { dis, dis, ic, dip }, 17, 0.075f, r);
                Parca(ust, "AsitCanagi", MeshKaydet("AsitCanagi", canak), aile, new Vector3(a.Konum.X, y, a.Konum.Y), Quaternion.identity, Vector3.one);
                string[] tas = { "Rock_3_A_Color1", "Rock_1_A_Color1", "Rock_3_E_Color1", "Rock_1_C_Color1" };
                for (int k = 0; k < 9; k++)
                {
                    float aci = (k * 40f + R(-13f, 13f)) * Mathf.Deg2Rad, uzak = yari * R(1.12f, 1.27f), o = R(0.26f, 0.44f);
                    Koy(ust, Orman + tas[k % tas.Length], new Vector3(a.Konum.X + Mathf.Sin(aci) * uzak, y - 0.05f, a.Konum.Y + Mathf.Cos(aci) * uzak), R(0f, 360f), new Vector3(o, o * 0.62f, o), _kaya);
                }
            }

            // Mantarın dibindeki ot ve indiği yerdeki yosun halkası.
            foreach (var (a, b) in _sefer.Mantarlar)
            {
                float ya = SeferKat(a.Y) + 0.02f, yb = SeferKat(b.Y) + 0.03f;
                for (int k = 0; k < 7; k++)
                {
                    float aci = (k * 51f + R(-10f, 10f)) * Mathf.Deg2Rad;
                    Koy(ust, Orman + (k % 2 == 0 ? "Grass_1_B_Color1" : "Grass_2_A_Color1"), new Vector3(a.X + Mathf.Sin(aci) * 0.72f, ya, a.Y + Mathf.Cos(aci) * 0.72f), R(0f, 360f), Vector3.one * R(0.65f, 0.9f), _egrelti, false);
                }
                var yigin = new MeshYigini();
                for (int k = 0; k < 7; k++)
                {
                    float aci = (k * 51.4f + R(-8f, 8f)) * Mathf.Deg2Rad;
                    yigin.Ekle(MantarMesh(0.17f, 8, r, false), Matrix4x4.TRS(new Vector3(Mathf.Sin(aci), 0f, Mathf.Cos(aci)) * R(0.86f, 1.0f), Quaternion.Euler(R(-9f, 9f), R(0f, 360f), R(-9f, 9f)), Vector3.one * R(0.75f, 1.25f)));
                }
                Parca(ust, "InisMantarlari", MeshKaydet("InisMantarlari", yigin.Bitir("InisMantarlari")), aile, new Vector3(b.X, yb, b.Y), Quaternion.identity, Vector3.one, false);
            }

            if (_sefer.KopruVar) KopruBaslari(ust, aile, R);
            if (_sefer.SandikVar)
            {
                var p = new Vector3(_sefer.Sandik.X, SeferKat(_sefer.Sandik.Y), _sefer.Sandik.Y);
                var yigin = new MeshYigini();
                yigin.Ekle(Prizma(8, 1.02f, 0.94f, 0.13f), Matrix4x4.Translate(Vector3.up * 0.01f), TasRenk, 0.6f);
                yigin.Ekle(Prizma(8, 0.86f, 0.80f, 0.10f), Matrix4x4.Translate(Vector3.up * 0.13f), TasRenk * 1.18f, 0.6f);
                // Lanetli kökler kaideyi sarar ve içe kıvrılır; kapağın açılacağı yer boştur.
                for (int k = 0; k < 6; k++)
                {
                    float aci = (k * 60f + R(-14f, 14f)) * Mathf.Deg2Rad, boy = R(0.42f, 0.78f), don = R(0.35f, 0.6f);
                    Vector3 K(float u) => new Vector3(Mathf.Sin(aci + don * u), 0f, Mathf.Cos(aci + don * u)) * Mathf.Lerp(1.22f, 0.80f, u * u) + Vector3.up * (boy * Mathf.Sin(u * 2.2f) + 0.02f);
                    for (int s = 0; s < 4; s++)
                        yigin.Ekle(Boru("Kok", new[] { K(s / 4f), K((s + 1) / 4f) }, Mathf.Lerp(0.075f, 0.022f, s / 3.4f), 5), Matrix4x4.identity, KokRenk, 0.55f);
                }
                Parca(ust, "SandikKaidesi", MeshKaydet("SandikKaidesi", yigin.Bitir("SandikKaidesi")), aile, p, Quaternion.identity, Vector3.one);
            }
            if (_sefer.KoseVar) KoseNisi(ust, R);
        }

        private static void KopruBaslari(Transform ust, Material aile, Func<float, float, float> R)
        {
            float alt = _sefer.Kopru.Merkez.Y - _sefer.Kopru.YariDerinlik, son = _sefer.Kopru.Merkez.Y + _sefer.Kopru.YariDerinlik, kat = SeferKat(_sefer.Kopru.Merkez.Y);
            var yigin = new MeshYigini();
            // Boşluğun dibi: koyu, ışıksız taş; derinlik karanlıktan okunur.
            yigin.Ekle(PahliKutu(9f, 0.1f, son - alt + 1.6f, 0.01f), Matrix4x4.Translate(new Vector3(_sefer.Kopru.Merkez.X, -1.44f, _sefer.Kopru.Merkez.Y)), new Color(0.022f, 0.030f, 0.042f), 0.7f);
            foreach (float z in new[] { alt, son })
            {
                if (!KopruAraligi(z, out float sol, out float sag)) continue;
                float ic = z == alt ? 1f : -1f;
                // Köprü başındaki eşik taşı, iki yanda birer direk.
                yigin.Ekle(PahliKutu(sag - sol + 0.3f, 0.16f, 0.30f, 0.03f), Matrix4x4.TRS(new Vector3((sol + sag) * 0.5f, 0.0f, z - ic * 0.12f), Quaternion.Euler(0f, R(-0.6f, 0.6f), 0f), Vector3.one), TasRenk * 1.25f, 0.55f);
                foreach (float x in new[] { sol - 0.02f, sag + 0.02f })
                {
                    yigin.Ekle(Prizma(6, 0.115f, 0.095f, 1.35f), Matrix4x4.TRS(new Vector3(x, -0.45f, z - ic * 0.10f), Quaternion.Euler(R(-4f, 4f), R(0f, 60f), R(-4f, 4f)), Vector3.one), AhsapRenk * 0.85f, 0.6f);
                    yigin.Ekle(Prizma(6, 0.135f, 0.105f, 0.07f), Matrix4x4.Translate(new Vector3(x, 0.86f, z - ic * 0.10f)), AhsapRenk * 1.2f, 0.6f);
                }
                // Çöktükten sonra kıyıda kalan kırık tahta uçları; sağlam köprünün altında görünmez.
                for (float x = sol + 0.35f; x < sag - 0.2f; x += R(0.42f, 0.7f))
                    yigin.Ekle(PahliKutu(R(0.20f, 0.30f), 0.07f, R(0.42f, 0.75f), 0.015f),
                        Matrix4x4.TRS(new Vector3(x, -0.20f, z + ic * 0.20f), Quaternion.Euler(ic * R(24f, 48f), R(-14f, 14f), R(-8f, 8f)), Vector3.one), AhsapRenk * R(0.7f, 0.95f), 0.6f);
            }
            Parca(ust, "KopruBaslari", MeshKaydet("KopruBaslari", yigin.Bitir("KopruBaslari")), aile, new Vector3(0f, kat, 0f), Quaternion.identity, Vector3.one);
        }

        private static void KoseNisi(Transform ust, Func<float, float, float> R)
        {
            float x = _sefer.Kose.X, z = _sefer.Kose.Y, y = SeferKat(z);
            // Karanlık oyuk: iki yan duvar, arka duvar, taban; önünde kaya ayaklar ve kırık lento.
            Kutu(ust, x, z + 0.95f, y - 1.4f, y + 0.02f, 2.5f, 2.2f, _tasKoyu);
            Kutu(ust, x, z + 2.05f, y - 0.2f, y + 1.95f, 2.6f, 0.5f, _tasKoyu);
            foreach (float k in new[] { -1f, 1f })
            {
                Kutu(ust, x + k * 1.22f, z + 1.2f, y - 1.4f, y + 1.85f, 0.55f, 1.6f, _tasKoyu);
                for (int i = 0; i < 3; i++)
                    Koy(ust, Zindan + "floor_foundation_allsides", new Vector3(x + k * (1.18f + R(-0.03f, 0.03f)), y - 0.06f + i * 0.60f, z + 0.28f), R(-4f, 4f), new Vector3(0.29f, 0.30f, 0.31f), i == 1 ? _tasKoyu : _tas);
                Koy(ust, Orman + "Rock_3_K_Color1", new Vector3(x + k * 2.15f, y - 1.0f, z + 1.05f), R(0f, 360f), new Vector3(0.72f, 1.16f, 0.72f), _kaya);
            }
            for (int i = -1; i <= 1; i++)
                Koy(ust, Zindan + "floor_foundation_allsides", new Vector3(x + i * 0.92f, y + 1.72f + R(-0.03f, 0.03f), z + 0.28f), R(-3f, 3f), new Vector3(0.41f, 0.20f, 0.34f), i == 0 ? _yosun : _tas);
            Koy(ust, Orman + "Rock_3_J_Color1", new Vector3(x + 0.3f, y + 1.75f, z + 1.5f), 40f, new Vector3(1.25f, 0.42f, 0.9f), _kaya);
            for (int i = 0; i < 9; i++)
                Koy(ust, Orman + (i % 2 == 0 ? "Grass_1_B_Color1" : "Grass_2_B_Color1"), new Vector3(x - 1.5f + i * 0.375f, i % 3 == 1 ? y - 0.02f : y + 2.08f, z + (i % 3 == 1 ? 0.02f : R(0.15f, 0.5f))), R(0f, 360f), Vector3.one * R(0.7f, 1.05f), _egrelti, false);
        }

        // ---------------------------------------------------------------- Oynayan parçalar

        /// <summary>Yüzlü dev mantar: dolgun şapka, krem benek ve çizgili alt yüz. Boyu şapka yarıçapına göredir.</summary>
        private static Mesh MantarMesh(float yari, int kenar, System.Random r, bool benekli)
        {
            Color sap = Kod(new Color(0.60f, 0.53f, 0.41f), 0.62f), solungac = Kod(new Color(0.36f, 0.27f, 0.21f), 0.9f), dudak = Kod(new Color(0.13f, 0.43f, 0.39f), 0.7f),
                orta = Kod(new Color(0.21f, 0.60f, 0.52f), 0.66f), tepe = Kod(new Color(0.33f, 0.74f, 0.62f), 0.7f);
            Vector2 P(float a, float y) => new Vector2(a * yari, y * yari);
            Mesh govde = Torna(new[] { P(0.46f, 0f), P(0.30f, 0.24f), P(0.27f, 0.46f), P(0.92f, 0.50f), P(1.02f, 0.62f), P(0.94f, 0.80f), P(0.62f, 0.98f), P(0f, 1.05f) },
                new[] { sap, sap, solungac, dudak, dudak, orta, tepe }, kenar, 0.045f, r);
            if (!benekli) return govde;
            var y = new MeshYigini();
            y.Ekle(govde, Matrix4x4.identity);
            foreach (var (aci, uzak, boy) in new[] { (20f, 0.30f, 0.17f), (95f, 0.62f, 0.14f), (150f, 0.34f, 0.12f), (205f, 0.66f, 0.17f), (262f, 0.42f, 0.14f), (318f, 0.70f, 0.12f), (58f, 0.82f, 0.10f), (238f, 0.86f, 0.09f), (170f, 0.84f, 0.11f) })
            {
                float h = uzak < 0.62f ? Mathf.Lerp(1.05f, 0.98f, uzak / 0.62f) : Mathf.Lerp(0.98f, 0.80f, (uzak - 0.62f) / 0.32f), egim = uzak < 0.62f ? 7f : 29f;
                Quaternion d = Quaternion.Euler(0f, aci, 0f);
                y.Ekle(Prizma(6, 1f, 0.72f, 0.32f), Matrix4x4.TRS((d * Vector3.forward * uzak + Vector3.up * (h - 0.015f)) * yari, d * Quaternion.Euler(egim, 0f, 0f), new Vector3(boy, 0.12f, boy) * yari), new Color(0.80f, 0.74f, 0.58f), 0.7f);
            }
            return y.Bitir("Mantar");
        }

        /// <summary>Çevre silahlarının oynayan parçalarını kurar ve oyuna bağlar. Yalnız kendi kökünü yeniler.</summary>
        [MenuItem("Glowbite/OrmanGecidi/16 Cevre Silahlarini kur ve bagla")]
        public static void CevreKur()
        {
            var oyun = Tek<Savas3DOyunKontrolcu>();
            if (oyun == null || !oyun.gameObject.scene.path.EndsWith("OrmanGecidi_Savas.unity")) throw new InvalidOperationException("OrmanGecidi_Savas acik olmali");
            Scene sahne = oyun.gameObject.scene;
            foreach (GameObject eski in sahne.GetRootGameObjects().Where(g => g.name == CevreKoku).ToList()) Object.DestroyImmediate(eski);
            SeferYerleri();

            var aile = AssetDatabase.LoadAssetAtPath<Material>(OrmanKok + "Materials/Orman_AileTas.mat");
            Material nesne = OrmanMat("CevreNesne", aile.shader.name, m =>
            {
                m.CopyPropertiesFromMaterial(aile);
                m.SetFloat("_KenarGuc", 0.30f);
                m.SetFloat("_LosTaban", 0.22f);
                m.SetFloat("_Yuzlu", 1f);
                m.SetFloat("_DokuPay", 0f);
            });
            Material asit = OrmanMat("Asit", "Glowbite/GorselLabAsit", m => m.renderQueue = -1);
            Material sandikMat = OrmanMat("Sandik", "Glowbite/MatLowPoly", m =>
            {
                m.CopyPropertiesFromMaterial(AssetDatabase.LoadAssetAtPath<Material>(OrmanKok + "Materials/Orman_Kasa.mat"));
                m.SetColor("_BaseColor", Renk(0.80f, 0.68f, 0.86f));
                m.SetFloat("_LosTaban", 0.13f);
            });
            Material isik = OrmanMat("Sizinti", "Glowbite/GorselLabIsik", m => m.SetColor("_BaseColor", Color.white));
            var altin = AssetDatabase.LoadAssetAtPath<Material>(OrmanKok + "Materials/Orman_XpAltin.mat");

            GorselLabMeshler kap = MeshKabiAc(OrmanKok + "Meshes/OrmanCevreNesneleri.asset");
            Mesh Sakla(string ad, Mesh m) { m.name = ad; AssetDatabase.AddObjectToAsset(m, kap); return m; }
            var kok = new GameObject(CevreKoku);
            SceneManager.MoveGameObjectToScene(kok, sahne);
            Transform k_ = kok.transform;
            var r = new System.Random(59);
            float R(float a, float b) => a + (float)r.NextDouble() * (b - a);

            // Asit yüzeyi: kıyıda sıfıra inen doluluk köşede taşınır, kabarma shader'dadır.
            for (int i = 0; i < _sefer.Asitler.Length; i++)
            {
                AsitBirikintisi a = _sefer.Asitler[i];
                const int dilim = 26, halka = 5;
                var v = new List<Vector3> { Vector3.zero };
                var c = new List<Color> { Color.white };
                var t = new List<int>();
                for (int h = 1; h <= halka; h++)
                    for (int d = 0; d < dilim; d++)
                    {
                        float aci = d * Mathf.PI * 2f / dilim, u = h / (float)halka, girinti = 1f + 0.05f * Mathf.Sin(aci * 3f + i * 2f) + 0.035f * Mathf.Sin(aci * 7f + i);
                        v.Add(new Vector3(Mathf.Sin(aci), 0f, Mathf.Cos(aci)) * (a.Yaricap * 1.03f * u * girinti));
                        c.Add(new Color(1f, 1f, 1f, Mathf.Sqrt(Mathf.Max(0f, 1f - u))));
                        int n = 1 + (h - 1) * dilim + d, s = 1 + (h - 1) * dilim + (d + 1) % dilim;
                        if (h == 1) t.AddRange(new[] { 0, n, s });
                        else t.AddRange(new[] { n - dilim, n, s, n - dilim, s, s - dilim });
                    }
                var m = new Mesh();
                m.SetVertices(v);
                m.SetColors(c);
                m.SetTriangles(t, 0);
                m.RecalculateBounds();
                Parca(k_, "Asit" + (i + 1), Sakla("Asit" + (i + 1), m), asit, new Vector3(a.Konum.X, SeferKat(a.Konum.Y) + 0.085f, a.Konum.Y), Quaternion.identity, Vector3.one, false);
            }

            var mantarlar = new Object[_sefer.Mantarlar.Length];
            for (int i = 0; i < mantarlar.Length; i++)
            {
                var (a, b) = _sefer.Mantarlar[i];
                // Şapka fırlatacağı yöne hafif yatıktır.
                Vector3 yon = new Vector3(b.X - a.X, 0f, b.Y - a.Y).normalized;
                mantarlar[i] = Parca(k_, "Mantar" + (i + 1), Sakla("Mantar" + (i + 1), MantarMesh(0.86f, 14, r, true)), nesne, new Vector3(a.X, SeferKat(a.Y) + 0.01f, a.Y),
                    Quaternion.AngleAxis(8f, Vector3.Cross(Vector3.up, yon)) * Quaternion.Euler(0f, R(0f, 360f), 0f), Vector3.one).transform;
            }

            KopruKur(k_, nesne, Sakla, R, out Transform saglam, out Object[] tahtalar);

            // Sandık yüzünü oyuncunun geldiği doğuya ve kameraya döner.
            Transform sandik = Grup("Sandik", k_);
            sandik.SetPositionAndRotation(new Vector3(_sefer.Sandik.X, SeferKat(_sefer.Sandik.Y) + 0.23f, _sefer.Sandik.Y), Quaternion.Euler(0f, 146f, 0f));
            sandik.localScale = Vector3.one * 0.76f;
            GameObject Yerel(Transform ust, string ad, Mesh m, Material mat, Vector3 yer, bool golge)
            {
                GameObject g_ = Parca(ust, ad, m, mat, Vector3.zero, Quaternion.identity, Vector3.one, golge);
                g_.transform.SetLocalPositionAndRotation(yer, Quaternion.identity);
                return g_;
            }
            Yerel(sandik, "Govde", Sakla("SandikGovde", Object.Instantiate(ModelMesh(Zindan + "chest_gold", "chest_gold"))), sandikMat, Vector3.zero, true);
            Transform kapak = Yerel(sandik, "Kapak", Sakla("SandikKapak", Object.Instantiate(ModelMesh(Zindan + "chest_gold", "chest_gold_lid"))), sandikMat, new Vector3(0f, 0.50f, -0.56f), true).transform;
            const float sx = 0.875f, sz = 0.70f, sy = 0.53f;
            Mesh sizinti = IsikSeridi(new[]
            {
                new[] { new Vector3(-sx, sy, sz), new Vector3(-0.3f, sy, sz), new Vector3(0.3f, sy, sz), new Vector3(sx, sy, sz) }
            }, 0.13f, Vector3.forward);
            Mesh yanSizinti = IsikSeridi(new[]
            {
                new[] { new Vector3(sx, sy, -sz * 0.7f), new Vector3(sx, sy, 0f), new Vector3(sx, sy, sz) },
                new[] { new Vector3(-sx, sy, -sz * 0.7f), new Vector3(-sx, sy, 0f), new Vector3(-sx, sy, sz) }
            }, 0.13f, Vector3.right);
            var ikisi = new Mesh();
            ikisi.CombineMeshes(new[] { new CombineInstance { mesh = sizinti }, new CombineInstance { mesh = yanSizinti } }, true, false);
            Renderer sandikIsik = Yerel(sandik, "Sizinti", Sakla("SandikSizinti", ikisi), isik, Vector3.zero, false).GetComponent<Renderer>();

            // Gizli köşenin yosunlu kapısı: iki sıra taş, üstünden sarkan yosun, ortasında çatlak.
            float ky = SeferKat(_sefer.Kose.Y);
            var kapiYigin = new MeshYigini();
            Mesh blok = ModelMesh(Zindan + "floor_foundation_allsides");
            Bounds bb = blok.bounds;
            for (int s = 0; s < 4; s++)
                for (int q = 0; q < 2; q++)
                {
                    float en = s % 2 == 0 ? (q == 0 ? 0.98f : 0.76f) : (q == 0 ? 0.76f : 0.98f), x = q == 0 ? -0.87f + en * 0.5f : 0.87f - en * 0.5f;
                    var olcek = new Vector3((en - 0.015f) / bb.size.x, 0.425f / bb.size.y, R(0.36f, 0.42f) / bb.size.z);
                    kapiYigin.Ekle(blok, Matrix4x4.TRS(new Vector3(x, 0.215f + s * 0.43f, R(-0.02f, 0.02f)), Quaternion.Euler(0f, R(-1.5f, 1.5f), R(-0.8f, 0.8f)), olcek) * Matrix4x4.Translate(-bb.center),
                        Color.Lerp(TasRenk * 1.25f, YosunRenk, R(0.45f, 1f)), 0.7f);
                }
            Mesh sarkik = ModelMesh(Orman + "Grass_2_B_Color1"), cali = ModelMesh(Orman + "Bush_3_A_Color1");
            for (int s = 0; s < 7; s++)
                kapiYigin.Ekle(sarkik, Matrix4x4.TRS(new Vector3(-0.78f + s * 0.26f, 1.70f - 0.12f * (s % 2), -0.20f), Quaternion.Euler(196f + R(-10f, 10f), R(-20f, 20f), R(-12f, 12f)), new Vector3(0.8f, R(0.7f, 1.35f), 0.5f)), new Color(0.125f, 0.33f, 0.15f), 0.6f);
            foreach (float q in new[] { -0.72f, 0.70f })
                kapiYigin.Ekle(cali, Matrix4x4.TRS(new Vector3(q, 0f, -0.26f), Quaternion.Euler(0f, R(0f, 360f), 0f), new Vector3(0.34f, 0.26f, 0.30f)), new Color(0.115f, 0.30f, 0.14f), 0.6f);
            Transform kapi = Parca(k_, "KoseKapi", Sakla("KoseKapi", kapiYigin.Bitir("KoseKapi")), nesne, new Vector3(_sefer.Kose.X, ky, _sefer.Kose.Y + 0.22f), Quaternion.identity, Vector3.one).transform;
            const float on = -0.245f;
            Vector3 C(float x, float y) => new Vector3(x, y, on);
            Mesh catlak = IsikSeridi(new[]
            {
                new[] { C(0.05f, 0.08f), C(-0.06f, 0.40f), C(0.11f, 0.66f), C(0.02f, 0.95f), C(0.14f, 1.22f), C(0.06f, 1.62f) },
                new[] { C(-0.06f, 0.40f), C(-0.30f, 0.52f), C(-0.42f, 0.80f), C(-0.66f, 0.90f) },
                new[] { C(0.02f, 0.95f), C(0.27f, 1.02f), C(0.44f, 0.88f), C(0.70f, 1.00f) },
                new[] { C(0.14f, 1.22f), C(-0.14f, 1.36f), C(-0.36f, 1.30f) }
            }, 0.065f, Vector3.back);
            Renderer koseIsik = Yerel(kapi, "Catlak", Sakla("KoseCatlak", catlak), isik, Vector3.zero, false).GetComponent<Renderer>();

            var zula = new MeshYigini();
            Mesh sikke = ModelMesh(Zindan + "coin_stack_small");
            foreach (var (x, z, o) in new[] { (-0.42f, 0.35f, 0.95f), (0.36f, 0.45f, 1.1f), (0f, 0.05f, 0.7f) })
                zula.Ekle(sikke, Matrix4x4.TRS(new Vector3(x, 0.02f, z), Quaternion.Euler(0f, R(0f, 360f), 0f), Vector3.one * o), Color.white, 1f);
            GameObject zulaGo = Parca(k_, "KoseZula", Sakla("KoseZula", zula.Bitir("KoseZula")), altin, new Vector3(_sefer.Kose.X, ky + 0.02f, _sefer.Kose.Y + 0.55f), Quaternion.identity, Vector3.one, false);
            zulaGo.SetActive(false);
            EditorUtility.SetDirty(kap);

            var g = kok.AddComponent<CevreSilahlariGorunumu>();
            Yaz(g, ("mantarlar", mantarlar), ("kopruSaglam", saglam), ("tahtalar", tahtalar), ("sandik", sandik), ("sandikKapak", kapak), ("sandikSizinti", sandikIsik),
                ("koseKapi", kapi), ("koseSizinti", koseIsik), ("koseZula", zulaGo));
            Yaz(oyun, ("cevre", g));
            foreach (Object o in new Object[] { kap, nesne, asit, sandikMat, isik }) AssetDatabase.SaveAssetIfDirty(o);
            EditorSceneManager.MarkSceneDirty(sahne);
            EditorSceneManager.SaveScene(sahne);
            Rapor($"ORMAN cevre silahlari: {_sefer.Asitler.Length} asit, {mantarlar.Length} mantar, kopru, sandik, kose; {kok.GetComponentsInChildren<MeshFilter>(true).Sum(f => Ucgen(f.sharedMesh))} ucgen, {kok.GetComponentsInChildren<Renderer>().Length} acik cizici");
        }

        private static void KopruKur(Transform ust, Material nesne, Func<string, Mesh, Mesh> sakla, Func<float, float, float> R, out Transform saglam, out Object[] tahtalar)
        {
            const int adet = 9;
            float alt = _sefer.Kopru.Merkez.Y - _sefer.Kopru.YariDerinlik, boy = _sefer.Kopru.YariDerinlik * 2f, adim = boy / adet, kat = SeferKat(_sefer.Kopru.Merkez.Y);
            var tum = new MeshYigini();
            tahtalar = new Object[adet];
            for (int i = 0; i < adet; i++)
            {
                float z = alt + (i + 0.5f) * adim;
                KopruAraligi(z, out float sol, out float sag);
                // Uçları düzensiz, arası açık tahtalar: geçilir ama güvenilmez görünür.
                float en = sag - sol + R(0.12f, 0.42f);
                Mesh m = PahliKutu(en, 0.085f, adim - R(0.025f, 0.06f), 0.018f);
                Color renk = AhsapRenk * R(0.82f, 1.22f);
                var yer = new Vector3((sol + sag) * 0.5f + R(-0.06f, 0.06f), kat + 0.005f + R(-0.012f, 0.012f), z);
                Quaternion don = Quaternion.Euler(R(-1f, 1f), R(-2.2f, 2.2f), R(-0.6f, 0.6f));
                tum.Ekle(m, Matrix4x4.TRS(yer, don, Vector3.one), renk, 0.55f);
                var tek = new MeshYigini();
                tek.Ekle(m, Matrix4x4.identity, renk, 0.55f);
                GameObject go = Parca(ust, "Tahta" + (i + 1), sakla("KopruTahta" + (i + 1), tek.Bitir("Tahta")), nesne, yer, don, Vector3.one, false);
                go.SetActive(false);
                tahtalar[i] = go.transform;
            }
            KopruAraligi(alt, out float s0, out float g0);
            KopruAraligi(alt + boy, out float s1, out float g1);
            foreach (var (a, b, ic) in new[] { (s0, s1, 1f), (g0, g1, -1f) })
            {
                Vector3 p = new Vector3(a, 0f, alt + 0.1f), q = new Vector3(b, 0f, alt + boy - 0.1f), d = q - p;
                tum.Ekle(PahliKutu(0.17f, 0.17f, d.magnitude + 0.5f, 0.02f), Matrix4x4.TRS((p + q) * 0.5f + new Vector3(ic * 0.45f, kat - 0.12f, 0f), Quaternion.LookRotation(d), Vector3.one), AhsapRenk * 0.7f, 0.6f);
                // Direkten direğe sarkan ip.
                var ip = new Vector3[7];
                for (int k = 0; k < ip.Length; k++)
                {
                    float u = k / 6f;
                    ip[k] = Vector3.Lerp(new Vector3(a - ic * 0.02f, 0f, alt - 0.1f), new Vector3(b - ic * 0.02f, 0f, alt + boy + 0.1f), u) + Vector3.up * (kat + 0.80f - 0.26f * 4f * u * (1f - u));
                }
                tum.Ekle(Boru("Ip", ip, 0.030f, 5), Matrix4x4.identity, new Color(0.46f, 0.37f, 0.23f), 0.7f);
            }
            saglam = Parca(ust, "KopruSaglam", sakla("KopruSaglam", tum.Bitir("KopruSaglam")), nesne, Vector3.zero, Quaternion.identity, Vector3.one).transform;
        }
    }
}

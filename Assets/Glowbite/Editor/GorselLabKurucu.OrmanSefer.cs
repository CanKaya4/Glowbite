using System;
using System.Collections.Generic;
using System.Linq;
using Glowbite.Simulasyon;
using Glowbite.Sunum;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Glowbite.EditorAraclari
{
    // Yürünen büyük Orman: 36×86'lık sefer haritasını simülasyonun açık alanlarından döşer. Kıyı, merdiven, sütun ve
    // hat yerleri SektorHaritasi.OrmanSeferi'nden okunur; burada yalnız görünüş vardır.
    public static partial class GorselLabKurucu
    {
        private const float RampaBoy = 3.25f, DipPayi = 1.5f, IzgaraAdim = 0.5f;
        // Kadraj ~13×34 birimdir: hücre bundan küçük tutulur ki görünmeyen yan ve sıra gerçekten elensin.
        private static readonly float[] SeferBolgeSiniri = { -30f, -18f, -6f, 6f, 18f, 30f }, SeferSutunSiniri = { -7f, 7f };
        private static readonly string[] SeferBolgeAdi = { "Bolge1_Giris", "Bolge2_Cepler", "Bolge3_Merdiven", "Bolge4_IlkTeras", "Bolge5_Bogaz", "Bolge6_Avlu", "Bolge7_Tepe" }, SeferSutunAdi = { "Bati", "Orta", "Dogu" };

        private static SektorHaritasi _sefer;
        private static float[] _rampalar;
        private static Material _yosun, _ahsap;

        // Kaba ızgara: açık mı, en yakın açık yere uzaklık.
        private static int _gx, _gz;
        private static float _gSol, _gAlt;
        private static bool[] _gAcik;
        private static float[] _gUzak;

        private static float SeferKat(float z) => Teras * _rampalar.Count(r => z > r + RampaBoy * 0.5f);
        private static float SeferDip(float z)
        {
            float y = -DipPayi;
            foreach (float r in _rampalar) y += Teras * Mathf.Clamp01((z - r) / RampaBoy);
            return y;
        }

        private static readonly List<(float Sol, float Sag)> _aralik = new List<(float Sol, float Sag)>();
        private static bool SeferAcik(float x, float z, float pay = 0f)
        {
            _sefer.AcikAraliklar(z, _aralik);
            foreach ((float sol, float sag) in _aralik) if (x > sol - pay && x < sag + pay) return true;
            return false;
        }

        private static float KiyiUzakligi(float x, float z)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((x - _gSol) / IzgaraAdim), 0, _gx - 1), j = Mathf.Clamp(Mathf.RoundToInt((z - _gAlt) / IzgaraAdim), 0, _gz - 1);
            return _gUzak[j * _gx + i];
        }

        private static void SeferHazirla()
        {
            SeferYerleri();
            ZeminYuksekligi.RampaKur(_rampalar[0], _rampalar[0] + RampaBoy, Teras, 0.3f, 0.05f, 8, 0.88f);
            for (int i = 1; i < _rampalar.Length; i++) ZeminYuksekligi.RampaEkle(_rampalar[i]);

            _yosun = OrmanMat("PatikaYosun", _patikaKirik.shader.name, m =>
            {
                m.CopyPropertiesFromMaterial(_patikaKirik);
                m.SetColor("_BaseColor", Renk(0.155f, 0.222f, 0.176f));
                m.SetColor("_YanRenk", Renk(0.070f, 0.102f, 0.086f));
            });
            _ahsap = OrmanMat("Ahsap", _tas.shader.name, m =>
            {
                m.CopyPropertiesFromMaterial(_tas);
                m.SetColor("_BaseColor", Renk(0.30f, 0.205f, 0.125f));
                m.SetColor("_YanRenk", Renk(0.165f, 0.108f, 0.070f));
            });

            _gSol = -27f; _gAlt = -53f;
            _gx = Mathf.RoundToInt(54f / IzgaraAdim) + 1;
            _gz = Mathf.RoundToInt(114f / IzgaraAdim) + 1;
            _gAcik = new bool[_gx * _gz];
            _gUzak = new float[_gx * _gz];
            for (int j = 0; j < _gz; j++)
            {
                _sefer.AcikAraliklar(_gAlt + j * IzgaraAdim, _aralik);
                foreach ((float sol, float sag) in _aralik)
                    for (int i = 0; i < _gx; i++)
                        if (_gSol + i * IzgaraAdim > sol && _gSol + i * IzgaraAdim < sag) _gAcik[j * _gx + i] = true;
            }
            const int cap = 30;
            for (int j = 0; j < _gz; j++)
                for (int i = 0; i < _gx; i++)
                {
                    int en = cap * cap + 1;
                    for (int b = Math.Max(0, j - cap); b <= Math.Min(_gz - 1, j + cap); b++)
                        for (int a = Math.Max(0, i - cap); a <= Math.Min(_gx - 1, i + cap); a++)
                            if (_gAcik[b * _gx + a]) en = Math.Min(en, (a - i) * (a - i) + (b - j) * (b - j));
                    _gUzak[j * _gx + i] = Mathf.Sqrt(en) * IzgaraAdim;
                }
        }

        /// <summary>Kameranın baktığı yönde arkasında yürünen yer varsa oyuncuyu örtmeyecek en yüksek tepe (dünya y).</summary>
        private static float EnCokTepe(float x, float z, float yari)
        {
            Vector3 ileri = Quaternion.Euler(0f, KameraSapma, 0f) * Vector3.forward, sag = Quaternion.Euler(0f, KameraSapma, 0f) * Vector3.right;
            float en = 99f;
            for (float d = 0.25f; d < 9f; d += 0.5f)
                for (int k = -1; k <= 1; k++)
                {
                    Vector3 p = new Vector3(x, 0f, z) + ileri * d + sag * (k * yari);
                    if (SeferAcik(p.x, p.z)) en = Mathf.Min(en, SeferKat(p.z) + 0.45f + Mathf.Max(0f, d - yari * 0.6f) * 0.86f);
                }
            return en;
        }

        private static void SeferHaritasiKur(Transform harita)
        {
            SeferZemin(Grup("Zemin", harita));
            SeferMerdivenler(Grup("Merdivenler", harita));
            SeferHarabe(Grup("Harabe", harita));
            SeferCevreDekor(Grup("CevreDekor", harita));
            SeferKiyi(Grup("Kiyi", harita));
            SeferAgaclar(Grup("Agaclar", harita));
            SeferTaban(Grup("Taban", harita));
        }

        // ---------------------------------------------------------------- Zemin ve merdiven

        private static void SeferZemin(Transform ust)
        {
            // Karolar merdiven ağızlarında tam biter: her kat kendi satır aralığıyla döşenir.
            var kesim = new List<(float alt, float son)>();
            float bas = -43f;
            foreach (float r in _rampalar) { kesim.Add((bas, r + 0.05f)); bas = r + RampaBoy + 0.1f; }
            kesim.Add((bas, 43f));
            for (int s = 0; s < kesim.Count; s++)
            {
                int satir = Mathf.RoundToInt((kesim[s].son - kesim[s].alt) / Karo);
                float adim = (kesim[s].son - kesim[s].alt) / satir, y = s * Teras;
                bool Kesik(int i, int j, out float za, out float zb)
                {
                    za = kesim[s].alt + j * adim;
                    zb = za + adim;
                    return BoslukKes(i * Karo, ref za, ref zb);
                }
                bool Dolu(int i, int j) => j >= 0 && j < satir && SeferAcik(i * Karo, kesim[s].alt + (j + 0.5f) * adim, 0.45f) && Kesik(i, j, out _, out _);
                for (int j = 0; j < satir; j++)
                    for (int i = -12; i <= 12; i++)
                    {
                        if (!Dolu(i, j)) continue;
                        Kesik(i, j, out float za, out float zb);
                        float x = i * Karo, z = (za + zb) * 0.5f, boy = zb - za;
                        bool kesik = boy < adim - 0.01f;
                        double zar = _r.NextDouble();
                        string ad = zar < 0.08 ? "floor_tile_small_broken_A" : zar < 0.15 ? "floor_tile_small_broken_B" : "floor_tile_small";
                        bool cep = !_sefer.Alanlar.Any(a => (a.Yol != null || a.Kutu != null) && a.Aralik(z, out float sol, out float sag) && x > sol - 0.4f && x < sag + 0.4f);
                        Material m = _r.NextDouble() < (cep ? 0.8 : 0.10) ? _yosun : _r.NextDouble() < 0.28 ? _patikaKirik : _patika;
                        Koy(ust, Zindan + ad, new Vector3(x, y - 0.11f + Rast(-0.025f, 0.035f), z), kesik ? 0f : 90f * _r.Next(4) + Rast(-2f, 2f),
                            new Vector3(0.756f, 1.1f, 0.756f * (kesik ? boy / Karo : Mathf.Max(1f, adim / Karo))), m);
                        // Yalnız kameraya bakan kenarların altı doludur: uçurum ve teras yüzü orada görünür.
                        bool on = !Dolu(i, j - 1) || za > kesim[s].alt + j * adim + 0.01f, yan = !Dolu(i - 1, j) || !Dolu(i + 1, j);
                        if (!on && !yan) continue;
                        bool terasYuzu = j == 0 && s > 0;
                        if (terasYuzu && _sefer.Merdivenler.Any(b => Mathf.Abs(b[1] - _rampalar[s - 1]) < 0.1f && Mathf.Abs(x - b[0]) < 2.2f)) continue;
                        float taban = SeferDip(terasYuzu ? _rampalar[s - 1] : z) - 0.05f;
                        if (kesik) Kutu(ust, x, z, taban, y - 0.09f - Rast(0f, 0.05f), Karo * 1.03f, boy, _tasKoyu);
                        else Blok(ust, x, z, taban, y - 0.09f - Rast(0f, 0.05f), Karo * 1.03f, terasYuzu ? _tas : _tasKoyu);
                    }
            }
        }

        private static void SeferMerdivenler(Transform ust)
        {
            foreach (float[] m in _sefer.Merdivenler)
            {
                float x = m[0], z0 = m[1], y0 = SeferKat(z0), dip = y0 - DipPayi;
                for (int k = -1; k <= 1; k += 2)
                {
                    Koy(ust, Zindan + "stairs_modular_center", new Vector3(x + k * 1.1f, y0, z0 + 1.8f), 180f, new Vector3(1.1f, 0.46f, 0.8f), _basamak);
                    foreach (Vector3 kd in new[] { new Vector3(0.15f, 1.25f, 0.75f), new Vector3(1.25f, 2.3f, 1.35f), new Vector3(2.3f, 3.5f, 1.98f) })
                    {
                        float z = z0 + (kd.x + kd.y) * 0.5f, boy = kd.y - kd.x;
                        Kutu(ust, x + k * 2.5f, z, dip, y0 + kd.z, 0.56f, boy, _tasKoyu);
                        Kutu(ust, x + k * 2.5f, z, y0 + kd.z - 0.02f, y0 + kd.z + 0.08f, 0.68f, boy + 0.02f, _tas);
                    }
                }
            }
        }

        private static void SeferTaban(Transform ust)
        {
            // Zemin dört birimlik karelere bölünür: bölge birleştirme ve budama küçük parçayla çalışır.
            var kesim = new List<float>();
            for (float z = -56f; z <= 64f; z += 4f) kesim.Add(z);
            foreach (float r in _rampalar) { kesim.Add(r); kesim.Add(r + RampaBoy); }
            kesim.Sort();
            for (int j = 1; j < kesim.Count; j++)
            {
                if (kesim[j] - kesim[j - 1] < 0.05f) continue;
                var v = new List<Vector3>();
                var t = new List<int>();
                for (float x = -30f; x < 29f; x += 4f)
                {
                    int n = v.Count;
                    v.Add(new Vector3(x, SeferDip(kesim[j - 1]), kesim[j - 1])); v.Add(new Vector3(x, SeferDip(kesim[j]), kesim[j]));
                    v.Add(new Vector3(x + 4f, SeferDip(kesim[j]), kesim[j])); v.Add(new Vector3(x + 4f, SeferDip(kesim[j - 1]), kesim[j - 1]));
                    t.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 });
                }
                var m = new Mesh();
                m.SetVertices(v);
                m.SetTriangles(t, 0);
                m.uv = new Vector2[v.Count];
                m.RecalculateNormals();
                m.RecalculateBounds();
                Parca(ust, "OrmanZemini", MeshKaydet("OrmanZemini", m), _dip, Vector3.zero, Quaternion.identity, Vector3.one, false);
            }
        }

        // ---------------------------------------------------------------- Harabe

        private static void SeferHarabe(Transform ust)
        {
            // Avludaki ve tepedeki kırık sütunlar: çarpışması simülasyondaki daire kadardır.
            float en = SektorHaritasi.SeferSutunYari * 2f;
            float[] boylar = { 0.40f, 0.30f, 0.27f, 0.42f, 0.34f, 0.28f };
            for (int i = 0; i < SektorHaritasi.SeferSutunlari.Length; i++)
            {
                SimVektor2 s = SektorHaritasi.SeferSutunlari[i];
                float y = SeferKat(s.Y);
                Kutu(ust, s.X, s.Y, y - 0.05f, y + 0.22f, en * 1.08f, en * 1.08f, _tasKoyu);
                Koy(ust, Zindan + "pillar", new Vector3(s.X, y + 0.18f, s.Y), 8f * i, new Vector3(en / 1.72f, boylar[i], en / 1.72f), _tas);
            }

            // Kemerler yürünen yerin kuzey duvarında durur: oyuncuyu örtmez, siluet verir.
            SeferKemer(ust, -6.4f, 30.35f, 1.55f);
            SeferKemer(ust, 6.8f, 30.35f, 1.55f);
            SeferKemer(ust, 3.4f, 42.35f, 1.6f);
            void Duvar(string ad, float x, float z, float yaw, Vector3 olcek, Material m) => Koy(ust, Zindan + ad, new Vector3(x, SeferKat(z) - 0.05f, z), yaw, olcek, m);
            Duvar("wall_broken", -10.4f, 30.3f, 4f, new Vector3(0.72f, 0.62f, 0.8f), _tas);
            Duvar("wall_half", -3.6f, 30.3f, -3f, new Vector3(0.62f, 0.36f, 0.8f), _tasKoyu);
            Duvar("wall_half", 3.8f, 30.3f, 3f, new Vector3(0.62f, 0.5f, 0.8f), _tas);
            Duvar("wall_broken", 10.6f, 30.2f, 186f, new Vector3(0.72f, 0.55f, 0.8f), _tasKoyu);
            Duvar("wall_broken", -1.2f, 42.4f, 2f, new Vector3(0.8f, 0.6f, 0.8f), _tas);
            Duvar("wall_half", -5.2f, 42.2f, -5f, new Vector3(0.9f, 0.42f, 0.8f), _tasKoyu);
            Duvar("wall_half", 7.2f, 42.2f, 6f, new Vector3(0.8f, 0.5f, 0.8f), _tas);
            // Boğazın ağzındaki kapı ayakları ve ilk terasın korkulukları.
            foreach (var (x, z, yaw, boy) in new[] { (-4.6f, -9.25f, 0f, 0.62f), (4.6f, -9.25f, 0f, 0.62f), (-7.4f, 19.6f, 3f, 0.6f), (-4.6f, 19.55f, -2f, 0.7f), (5f, 19.55f, 2f, 0.65f), (-5.4f, 33.3f, 0f, 0.6f), (5.4f, 33.3f, 2f, 0.7f) })
                Koy(ust, Zindan + "barrier_half", new Vector3(x, SeferKat(z + 0.5f) - 0.02f, z), yaw, new Vector3(1.15f, boy, 1f), _tas);

            // Fıçı ve kasa öbekleri: yürünen yerin hemen dışında; patlayan kırmızı kasalardan rengiyle ayrılır.
            foreach (var (ad, x, z, yaw, o) in new[]
            {
                ("barrel_small_stack", -9.9f, 20.3f, 20f, 0.62f), ("barrel_large", 13.6f, 20.9f, 0f, 0.55f), ("barrel_small", 12.7f, 20.2f, 50f, 0.7f), ("crates_stacked", -15.9f, 26.9f, 30f, 0.6f),
                ("barrel_large", 16.6f, 26.6f, 15f, 0.55f), ("crates_stacked", 9.4f, 41.3f, 12f, 0.6f), ("barrel_small_stack", -9.6f, 41.2f, -15f, 0.62f), ("barrel_small", 6.8f, -2.4f, 0f, 0.75f)
            })
                if (KiyiUzakligi(x, z) > 0.2f) Koy(ust, Zindan + ad, new Vector3(x, SeferKat(z) - 0.12f, z), yaw, Vector3.one * o, _ahsap);
        }

        private static void SeferKemer(Transform ust, float merkezX, float z, float yaricap)
        {
            const float omuz = 1.75f;
            float y = SeferKat(z);
            for (int k = -1; k <= 1; k += 2)
            {
                float x = merkezX + k * yaricap;
                Kutu(ust, x, z, y - 0.3f, y + 0.3f, 1.1f, 1.0f, _tasKoyu);
                for (int i = 0; i < 3; i++)
                    Koy(ust, Zindan + "floor_foundation_allsides", new Vector3(x + Rast(-0.03f, 0.03f), y + 0.28f + i * 0.5f, z), Rast(-3f, 3f), new Vector3(0.38f, 0.245f, 0.38f), _tas);
            }
            float kirik = Rast(0f, 1f) < 0.5f ? 1f : -1f;
            foreach (float a in new[] { 172f, 155f, 138f, 121f, 104f, 87f, 70f, 8f })
            {
                float aci = kirik > 0f ? a : 180f - a, rad = aci * Mathf.Deg2Rad;
                var p = new Vector3(merkezX + Mathf.Cos(rad) * yaricap, y + omuz + Mathf.Sin(rad) * yaricap, z);
                GameObject tas = Koy(ust, Zindan + "floor_foundation_allsides", Vector3.zero, 0f, new Vector3(0.23f, 0.25f, 0.36f), _tas);
                Renderer r = tas.GetComponentInChildren<Renderer>();
                tas.transform.RotateAround(r.bounds.center, Vector3.forward, aci - 90f);
                tas.transform.position += p - r.bounds.center;
            }
            ZeminParilti(new Vector3(merkezX, y + 0.08f, z - 1.6f), 2.1f, new Color(0.10f, 0.28f, 0.62f, 0.2f));
        }

        // ---------------------------------------------------------------- Kıyı ve orman

        private static void SeferKiyi(Transform ust)
        {
            bool Merdivende(float z, float pay = 0.3f) => _rampalar.Any(r => z > r - pay && z < r + RampaBoy + pay);
            var kayalar = new List<Vector3>();
            string[] buyuk = { "Rock_1_J_Color1", "Rock_1_Q_Color1", "Rock_2_G_Color1" };
            float[] taban = { 3.6f, 2.6f, 3.4f };
            for (int deneme = 0; deneme < 6000; deneme++)
            {
                float x = Rast(-21f, 21f), z = Rast(-46f, 46f), uzak = KiyiUzakligi(x, z);
                int k = _r.Next(buyuk.Length);
                float olcek = Rast(0.55f, 0.95f), yari = taban[k] * olcek * 0.5f;
                if (uzak < yari - 0.15f || uzak > yari + 0.75f) continue;
                if (kayalar.Any(q => (new Vector2(q.x, q.y) - new Vector2(x, z)).magnitude < (q.z + yari) * 0.92f)) continue;
                if (z > 29f && z < 31.4f || z > 41.4f || KosedeMi(x, z)) continue;
                float kat = SeferKat(z), tepe = Mathf.Min(EnCokTepe(x, z, yari), kat + Rast(0.5f, 2.3f));
                float dip = SeferDip(z);
                if (tepe < kat - 0.2f) continue;
                kayalar.Add(new Vector3(x, z, yari));
                GameObject go = Koy(ust, Orman + buyuk[k], new Vector3(x, dip, z), Rast(0f, 360f), Vector3.one * olcek, _kaya);
                Bounds b = go.GetComponentInChildren<Renderer>().bounds;
                go.transform.localScale = Vector3.Scale(go.transform.localScale, new Vector3(1f, (tepe - dip) / Mathf.Max(0.1f, b.size.y), 1f));
                b = go.GetComponentInChildren<Renderer>().bounds;
                go.transform.position += new Vector3(x - b.center.x, dip - b.min.y, z - b.center.z);
            }

            // Kıyı şeridi: ot öbeği, küçük taş ve dekor çalısı karoyla ormanın çizgisini kırar.
            string[] otlar = { "Grass_1_A_Color1", "Grass_1_B_Color1", "Grass_2_A_Color1", "Grass_2_B_Color1" }, kucuk = { "Rock_3_A_Color1", "Rock_3_J_Color1", "Rock_3_E_Color1", "Rock_1_A_Color1" };
            float[] kucukOlcek = { 0.55f, 0.28f, 0.42f, 0.8f };
            var ot = new List<Vector2>();
            var cali = new List<Vector2>();
            for (int deneme = 0; deneme < 22000; deneme++)
            {
                float x = Rast(-19f, 19f), z = Rast(-44f, 44f), uzak = KiyiUzakligi(x, z);
                if (uzak < 0.1f || uzak > 1.4f || Merdivende(z) || KosedeMi(x, z)) continue;
                var p = new Vector2(x, z);
                if (kayalar.Any(q => (new Vector2(q.x, q.y) - p).magnitude < q.z * 0.8f) || ot.Any(q => (q - p).sqrMagnitude < 0.72f)) continue;
                ot.Add(p);
                float y = uzak < 0.75f ? SeferKat(z) - 0.08f : SeferDip(z) + DipPayi * 0.45f;
                double zar = _r.NextDouble();
                if (zar < 0.14)
                {
                    int k = _r.Next(kucuk.Length);
                    Koy(ust, Orman + kucuk[k], new Vector3(x, y - 0.06f, z), Rast(0f, 360f), Vector3.one * (kucukOlcek[k] * Rast(0.8f, 1.4f)), _kaya, false);
                    continue;
                }
                if (zar < 0.24 && cali.All(q => (q - p).sqrMagnitude > 9f))
                {
                    cali.Add(p);
                    float o = Rast(0.75f, 1.05f);
                    Koy(ust, Orman + "Bush_1_C_Color1", new Vector3(x, y - 0.1f, z), Rast(0f, 360f), new Vector3(o * 1.2f, o * 0.62f, o * 1.2f), _r.Next(2) == 0 ? _cali : _caliKoyu, false);
                }
                for (int i = 0; i < 2; i++)
                    Koy(ust, Orman + otlar[_r.Next(otlar.Length)], new Vector3(x + Rast(-0.25f, 0.25f), y, z + Rast(-0.25f, 0.25f)), Rast(0f, 360f), Vector3.one * Rast(0.8f, 1.25f), _egrelti, false);
            }
            Rapor($"ORMAN sefer: {kayalar.Count} kaya, {ot.Count} kiyi obegi, {cali.Count} dekor cali");
        }

        private static void SeferAgaclar(Transform ust)
        {
            string[] camlar = { "Tree_4_A_Color1", "Tree_4_B_Color1", "Tree_4_C_Color1" };
            float[] boy = { 5.3f, 6.9f, 10.8f };
            var yerler = new List<Vector2>();
            for (int deneme = 0; deneme < 24000; deneme++)
            {
                var p = new Vector2(Rast(-26f, 26f), Rast(-51f, 60f));
                float uzak = KiyiUzakligi(p.x, p.y), sinir = p.y > 42f ? 15f : 8.5f;
                if (uzak < 1.5f || uzak > sinir) continue;
                // Kemerlerin ve kuzey duvarlarının önü açık kalır.
                if (Mathf.Abs(p.x) < 12.5f && (p.y > 28.5f && p.y < 31.6f || p.y > 40.5f && p.y < 43.6f)) continue;
                if (KosedeMi(p.x, p.y)) continue;
                float aralik = uzak < 4f ? 1.95f : 2.7f;
                if (yerler.Any(q => (q - p).sqrMagnitude < aralik * aralik)) continue;
                int k = _r.NextDouble() < 0.12 ? 2 : _r.Next(2);
                float dip = SeferDip(p.y) - 0.2f, olcek = Mathf.Min(k == 2 ? Rast(0.6f, 0.8f) : Rast(0.75f, 1.2f), (EnCokTepe(p.x, p.y, 0.4f) + 0.5f - dip) / boy[k]);
                if (k == 2 && olcek < 0.55f) { k = 0; olcek *= boy[2] / boy[0]; }
                if (olcek < 0.38f) continue;
                yerler.Add(p);
                Koy(ust, Orman + camlar[k], new Vector3(p.x, dip, p.y), Rast(0f, 360f), new Vector3(Mathf.Max(olcek, 0.6f) * 1.15f, olcek, Mathf.Max(olcek, 0.6f) * 1.15f), _cam, false);
            }
            Rapor($"ORMAN sefer: {yerler.Count} cam");
        }

        // ---------------------------------------------------------------- Bakır hat ve zemindeki ışığı

        private static Mesh IsikMeshi(string ad)
        {
            var m = new Mesh { name = ad };
            m.SetVertices(ZeminKose);
            m.SetColors(ZeminRenk);
            m.SetTriangles(ZeminUcgen, 0);
            m.RecalculateBounds();
            ZeminSifirla();
            return m;
        }

        /// <summary>Her hat için bir boru, bir zemin ışığı ve jeneratörün güvenli halkası. Işıklar kapalı durur; yanınca sunum açar.</summary>
        private static void SeferHatlari(Transform ust, out Renderer[] borular, out Renderer[] hatIsiklari, out Renderer[] halkalar)
        {
            Material bakir = OrmanMat("BakirHat", _bakir.shader.name, m => m.CopyPropertiesFromMaterial(_bakir));
            int n = _sefer.Jeneratorler.Length;
            borular = new Renderer[n];
            hatIsiklari = new Renderer[n];
            halkalar = new Renderer[n];
            float yaricap = SavasSabitleri.Varsayilan().GuvenliYaricap;
            for (int i = 0; i < n; i++)
            {
                JeneratorTanimi j = _sefer.Jeneratorler[i];
                Vector3[] yol = IsikAgiGorunumu.HatYolu(j.Hat, 0.10f);
                // Aynı doğrultudaki noktalar atılır: boru az üçgenle döner.
                var sade = new List<Vector3> { yol[0] };
                for (int k = 1; k < yol.Length - 1; k++)
                    if (Vector3.Angle(yol[k] - sade[sade.Count - 1], yol[k + 1] - yol[k]) > 1.5f) sade.Add(yol[k]);
                sade.Add(yol[yol.Length - 1]);
                borular[i] = Parca(ust, "Boru" + (i + 1), Boru("BakirBoru" + (i + 1), sade.ToArray(), 0.085f, 7), bakir, Vector3.zero, Quaternion.identity, Vector3.one, false).GetComponent<Renderer>();

                ZeminSifirla();
                float son = -9f;
                for (int k = 0; k < yol.Length; k++)
                {
                    if (k * 0.45f - son < 1.2f || _rampalar.Any(r => yol[k].z > r - 0.9f && yol[k].z < r + RampaBoy + 0.9f)) continue;
                    // Köprü çökünce ışık boşlukta asılı kalmasın.
                    if (_sefer.KopruVar && Mathf.Abs(yol[k].z - _sefer.Kopru.Merkez.Y) < _sefer.Kopru.YariDerinlik + 1.2f && yol[k].x < 5f) continue;
                    son = k * 0.45f;
                    ZeminParilti(new Vector3(yol[k].x, SeferKat(yol[k].z) + 0.085f, yol[k].z), 1.75f, new Color(0.95f, 0.46f, 0.09f, 0.15f));
                }
                hatIsiklari[i] = Parca(ust, "HatIsigi" + (i + 1), IsikMeshi("HatIsigi" + (i + 1)), _zeminIsik, Vector3.zero, Quaternion.identity, Vector3.one, false).GetComponent<Renderer>();

                var merkez = new Vector3(j.Konum.X, SeferKat(j.Konum.Y) + 0.09f, j.Konum.Y);
                ZeminParilti(merkez, yaricap, new Color(0.95f, 0.50f, 0.12f, 0.20f));
                int taban = ZeminKose.Count;
                for (int k = 0; k <= 64; k++)
                {
                    float a = k * Mathf.PI * 2f / 64f;
                    var d = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                    foreach (var (r, g) in new[] { (yaricap - 0.34f, 0f), (yaricap - 0.05f, 0.5f), (yaricap, 0f) }) { ZeminKose.Add(merkez + d * r); ZeminRenk.Add(new Color(1f, 0.66f, 0.22f, g)); }
                    if (k == 0) continue;
                    for (int h = 0; h < 2; h++)
                    {
                        int p = taban + (k - 1) * 3 + h, q = p + 3;
                        ZeminUcgen.AddRange(new[] { p, p + 1, q + 1, p, q + 1, q });
                    }
                }
                halkalar[i] = Parca(ust, "GuvenliHalka" + (i + 1), IsikMeshi("GuvenliHalka" + (i + 1)), _zeminIsik, Vector3.zero, Quaternion.identity, Vector3.one, false).GetComponent<Renderer>();
                hatIsiklari[i].enabled = halkalar[i].enabled = false;
            }
        }

        // ---------------------------------------------------------------- Köşe rengiyle tek materyal

        private static readonly Dictionary<(Mesh, Material), Mesh> _renkli = new Dictionary<(Mesh, Material), Mesh>();

        /// <summary>Aynı dokuyu kullanan materyallerin rengini köşeye yazar; aile tek materyalle, tek çizimde birleşir.</summary>
        private static Mesh KoseyeYaz(Mesh kaynak, Material m)
        {
            if (_renkli.TryGetValue((kaynak, m), out Mesh hazir) && hazir != null) return hazir;
            Color ust = m.GetColor("_BaseColor").linear, yan = m.GetColor("_YanRenk").linear;
            var renk = new Color(Mathf.Sqrt(ust.r), Mathf.Sqrt(ust.g), Mathf.Sqrt(ust.b), Mathf.Clamp01(yan.g / Mathf.Max(ust.g, 0.0001f)));
            Mesh kopya = Object.Instantiate(kaynak);
            kopya.colors = Enumerable.Repeat(renk, kopya.vertexCount).ToArray();
            return _renkli[(kaynak, m)] = kopya;
        }

        private static readonly Dictionary<(Mesh, int), Mesh> _ince = new Dictionary<(Mesh, int), Mesh>();

        /// <summary>
        /// Telefonda ayrıntısı seçilmeyen parçaların az üçgenli hâli: kıyıdaki çam bir, arkadaki iki basamak iner;
        /// karoların altını dolduran taş blok bir basamak iner. Diğer modeller olduğu gibi kalır.
        /// </summary>
        private static Mesh Incelt(Mesh kaynak, MeshRenderer r)
        {
            int hedef = 0;
            if (r.sharedMaterial == _cam)
            {
                Vector3 p = r.bounds.center;
                hedef = (int)(Ucgen(kaynak) * (KiyiUzakligi(p.x, p.z) < 3.2f ? 0.55f : 0.30f));
            }
            else if (kaynak.name.StartsWith("floor_foundation_allsides")) hedef = 160;
            if (hedef == 0) return kaynak;
            if (_ince.TryGetValue((kaynak, hedef), out Mesh hazir) && hazir != null) return hazir;
            return _ince[(kaynak, hedef)] = Sadelestir(kaynak, hedef);
        }

        private static void RenkliBosalt()
        {
            foreach (Mesh m in _ince.Values) if (m != null) Object.DestroyImmediate(m);
            _ince.Clear();
            foreach (Mesh m in _renkli.Values) if (m != null) Object.DestroyImmediate(m);
            _renkli.Clear();
        }

        /// <summary>Yan yüzün renk eğimi (yeşile göre) ailede ortaktır; geri kalan ayarlar örnek materyalden gelir.</summary>
        private static Material AileMat(string ad, Material ornek, float egimR, float egimB, float kenar, float puruz, float los)
        {
            return OrmanMat(ad, ornek.shader.name, m =>
            {
                m.CopyPropertiesFromMaterial(ornek);
                m.SetColor("_BaseColor", Color.white);
                m.SetColor("_YanRenk", new Color(egimR, 1f, egimB, 1f));
                m.SetFloat("_KoseRenk", 1f);
                m.SetFloat("_KenarGuc", kenar);
                m.SetFloat("_Smoothness", puruz);
                m.SetFloat("_LosTaban", los);
            });
        }

        // ---------------------------------------------------------------- Bölgeler

        /// <summary>Oyuncunun durabileceği her yerden 9:16 kadraj: böceksiz sahnede en yoğun üçgen ve çizici.</summary>
        [MenuItem("Glowbite/OrmanGecidi/17 Kadraj Taramasi")]
        public static void SeferKadrajTara()
        {
            SeferYerleri();
            Quaternion bakis = Quaternion.Euler(KameraEgim, KameraSapma, 0f);
            Vector3 yatay = Quaternion.Euler(0f, KameraSapma, 0f) * Vector3.forward;
            Matrix4x4 izdusum = Matrix4x4.Perspective(KameraAcisi, 9f / 16f, 0.5f, 120f);
            var cizici = Object.FindObjectsByType<MeshRenderer>(FindObjectsInactive.Exclude)
                .Where(r => r.enabled && r.GetComponentInParent<Canvas>() == null && r.TryGetComponent(out MeshFilter f) && f.sharedMesh != null)
                .Select(r => (r, u: Ucgen(r.GetComponent<MeshFilter>().sharedMesh))).ToList();
            long en = 0, toplam = 0;
            int enCizici = 0, yer = 0;
            string dokum = "";
            for (float z = -41f; z <= 42f; z += 2f)
                for (float x = -17f; x <= 17f; x += 2f)
                {
                    if (!SeferAcik(x, z)) continue;
                    Vector3 kam = new Vector3(x, SeferKat(z) + 0.3f, z) + yatay * 4.3f - bakis * Vector3.forward * KameraUzaklik;
                    Plane[] kadraj = GeometryUtility.CalculateFrustumPlanes(izdusum * Matrix4x4.Scale(new Vector3(1f, 1f, -1f)) * Matrix4x4.TRS(kam, bakis, Vector3.one).inverse);
                    var icinde = cizici.Where(c => GeometryUtility.TestPlanesAABB(kadraj, c.r.bounds)).ToList();
                    long n = icinde.Sum(c => c.u);
                    toplam += n;
                    yer++;
                    enCizici = Mathf.Max(enCizici, icinde.Count);
                    if (n <= en) continue;
                    en = n;
                    dokum = $"({x}, {z}) " + string.Join(", ", icinde.GroupBy(c => c.r.sharedMaterial.name).OrderByDescending(g => g.Sum(c => c.u)).Take(6).Select(g => g.Key + "=" + g.Sum(c => c.u)));
                }
            Rapor($"ORMAN kadraj taramasi: {yer} yer, boceksiz en cok {en} ucgen, ortalama {toplam / Mathf.Max(1, yer)}, en cok {enCizici} cizici; {dokum}");
        }

        private static void SeferYerleri()
        {
            _sefer = SektorHaritasi.OrmanSeferi();
            _rampalar = _sefer.Merdivenler.Select(m => m[1]).Distinct().OrderBy(z => z).ToArray();
        }

        private static void SeferBolgelereAyir(params GameObject[] kokler)
        {
            foreach (Transform t in kokler.SelectMany(k => k.GetComponentsInChildren<Transform>(true)).ToList())
                if (t != null && PrefabUtility.IsAnyPrefabInstanceRoot(t.gameObject))
                    PrefabUtility.UnpackPrefabInstance(t.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            var cizici = kokler.SelectMany(k => k.GetComponentsInChildren<MeshRenderer>()).Where(r => !(r.name.EndsWith("Parilti") || r.name == "Hale" || r.name == "AltinToz")).ToList();
            long once = cizici.Sum(r => Ucgen(r.GetComponent<MeshFilter>().sharedMesh));

            Transform kok = Grup("Cevre", null);
            Transform[] bolge = SeferBolgeAdi.Select(a => Grup(a, kok)).ToArray();
            int Bolge(float z) { int b = 0; while (b < SeferBolgeSiniri.Length && z >= SeferBolgeSiniri[b]) b++; return b; }
            // Zemin düzlemi birkaç yüz üçgendir: bölünmez, haritada tek çizim kalır.
            int Sutun(MeshRenderer r) { if (r.sharedMaterial == _dip) return 1; int s = 0; while (s < SeferSutunSiniri.Length && r.bounds.center.x >= SeferSutunSiniri[s]) s++; return s; }
            var parcalar = new List<(MeshRenderer r, Mesh m)>();
            Material tasAile = AileMat("AileTas", _patika, 0.99f, 1.06f, 0.15f, 0.27f, 0.02f),
                otAile = AileMat("AileOt", _egrelti, 0.84f, 1.13f, 0.14f, 0.16f, 0.10f);
            Material Aile(MeshRenderer r)
            {
                Material m = r.sharedMaterial;
                if (m == _tas || m == _tasKoyu || m == _basamak || m == _ahsap || m == _patika || m == _patikaKirik || m == _yosun) return tasAile;
                if (m == _egrelti || m == _cali || m == _caliKoyu || m == _kaya && r.shadowCastingMode == ShadowCastingMode.Off) return otAile;
                return m;
            }
            foreach (var grup in cizici.GroupBy(r => (b: r.sharedMaterial == _dip ? 0 : Bolge(r.bounds.center.z), s: Sutun(r), sharedMaterial: Aile(r), r.shadowCastingMode)).ToList())
            {
                var birlesim = new List<CombineInstance>();
                foreach (MeshRenderer r in grup)
                {
                    Mesh kaynak = Incelt(r.GetComponent<MeshFilter>().sharedMesh, r);
                    if (r.sharedMaterial != grup.Key.sharedMaterial) kaynak = KoseyeYaz(kaynak, r.sharedMaterial);
                    for (int i = 0; i < kaynak.subMeshCount; i++) birlesim.Add(new CombineInstance { mesh = kaynak, subMeshIndex = i, transform = r.transform.localToWorldMatrix });
                }
                var m = new Mesh { name = bolge[grup.Key.b].name + "_" + SeferSutunAdi[grup.Key.s] + "_" + grup.Key.sharedMaterial.name, indexFormat = IndexFormat.UInt32 };
                m.CombineMeshes(birlesim.ToArray(), true, true);
                GameObject go = Parca(bolge[grup.Key.b], m.name, m, grup.Key.sharedMaterial, Vector3.zero, Quaternion.identity, Vector3.one, grup.Key.shadowCastingMode != ShadowCastingMode.Off);
                parcalar.Add((go.GetComponent<MeshRenderer>(), m));
            }
            foreach (MeshRenderer r in cizici) Object.DestroyImmediate(r.gameObject);
            RenkliBosalt();

            // Oyuncunun durabileceği her yerin kamerası (odak takip gecikmesiyle 3–6 birim önde gezer).
            Quaternion bakis = Quaternion.Euler(KameraEgim, KameraSapma, 0f);
            Vector3 ileri = bakis * Vector3.forward, yatay = Quaternion.Euler(0f, KameraSapma, 0f) * Vector3.forward;
            var kameralar = new List<Vector3>();
            for (float z = -41.5f; z <= 42f; z += 2.5f)
                for (float x = -17.5f; x <= 17.5f; x += 2.5f)
                    if (SeferAcik(x, z)) kameralar.Add(new Vector3(x, ZeminYuksekligi.RampaAl(z) + 0.3f, z) + yatay * 4.3f - ileri * KameraUzaklik);
            double bas = EditorApplication.timeSinceStartup;
            GorunmeyeniBuda(parcalar, kameralar);
            Rapor($"ORMAN: {kameralar.Count} kamera ile budama {EditorApplication.timeSinceStartup - bas:0} sn");
            Rapor($"ORMAN: statik ucgen {once} -> {parcalar.Sum(p => Ucgen(p.r.GetComponent<MeshFilter>().sharedMesh))}, cizici {parcalar.Count}; " +
                      string.Join(", ", bolge.Select(b => b.name + "=" + b.GetComponentsInChildren<MeshFilter>().Sum(f => Ucgen(f.sharedMesh)))));
        }
    }
}

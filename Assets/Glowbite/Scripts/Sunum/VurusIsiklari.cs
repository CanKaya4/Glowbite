using System.Collections.Generic;
using Glowbite.Simulasyon;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Sunum
{
    /// <summary>
    /// GorselLab'daki vuruş dili: ince kırık ark, kabuğu saran üç dal, keskin hilaller ve nokta kıvılcımlar.
    /// Hepsi tek dinamik mesh'tir (tek çizim). Havuzlar baştan ayrılır; atış başına nesne veya dizi üretilmez.
    /// Sahnede varsa <see cref="Aktif"/> dolar ve yere yatık büyük halkalar çizilmez. Kural içermez.
    /// </summary>
    [DefaultExecutionOrder(90)]
    public sealed class VurusIsiklari : MonoBehaviour
    {
        [Tooltip("Köşe rengiyle toplamalı ışık (Glowbite/GorselLabIsik)")]
        [SerializeField] private Material isik;

        public static VurusIsiklari Aktif { get; private set; }

        private const int NoktaTavan = 24, SeritTavan = 72, KivilcimTavan = 160, ParlakTavan = 24, ParlakDilim = 12;
        private const float Yercekimi = 9f;

        private static readonly Color Camgobegi = new Color(0.95f, 1.85f, 1.85f);
        private static readonly Color CamgobegiHale = new Color(0.22f, 1.05f, 1.45f);
        private static readonly Color Altin = new Color(1.85f, 1.60f, 0.80f);
        private static readonly Color AltinHale = new Color(1.10f, 0.62f, 0.16f);
        private static readonly Color Yosun = new Color(1.15f, 1.70f, 0.55f);
        private static readonly Color YosunHale = new Color(0.34f, 0.95f, 0.22f);
        private static readonly Color Toprak = new Color(1.70f, 1.05f, 0.42f);
        private static readonly Color Eflatun = new Color(1.60f, 0.30f, 1.20f);

        private sealed class Serit
        {
            public readonly Vector3[] Yol = new Vector3[NoktaTavan];
            public int Adet;
            public float En0, EnOrta, En1, Sure, Gecen, Supurme, Hale;
            public Color Bas, Son, HaleRenk;
            // Uç hedefe bağlıysa böcek itilirken ark kabuktan kopmaz. Pay: 0 yalnız uç, 1 bütün şerit.
            public Transform Bagli;
            public Vector3 BagliIlk;
            public bool TumuBagli;
        }

        private struct Kivilcim { public Vector3 Yer, Hiz; public Color Renk; public float Sure, Gecen, Boy; }
        private struct Parlak { public Vector3 Yer; public Color Renk; public float Sure, Gecen, Cap; }

        private readonly Serit[] _serit = new Serit[SeritTavan];
        private readonly Kivilcim[] _kivilcim = new Kivilcim[KivilcimTavan];
        private readonly Parlak[] _parlak = new Parlak[ParlakTavan];
        private int _sSira, _kSira, _pSira;
        private readonly List<Vector3> _kose = new List<Vector3>(4096);
        private readonly List<Color> _renk = new List<Color>(4096);
        private readonly List<int> _ucgen = new List<int>(12288);
        private Mesh _mesh;
        private MeshRenderer _cizer;
        private Transform _kamera;

        private void Awake()
        {
            for (int i = 0; i < SeritTavan; i++) _serit[i] = new Serit { Sure = -1f };
            for (int i = 0; i < KivilcimTavan; i++) _kivilcim[i].Sure = -1f;
            for (int i = 0; i < ParlakTavan; i++) _parlak[i].Sure = -1f;
            _mesh = new Mesh { name = "VurusIsiklari", indexFormat = IndexFormat.UInt16 };
            _mesh.MarkDynamic();
            var go = new GameObject("VurusIsiklariMesh", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            go.GetComponent<MeshFilter>().sharedMesh = _mesh;
            _cizer = go.GetComponent<MeshRenderer>();
            _cizer.sharedMaterial = isik;
            _cizer.shadowCastingMode = ShadowCastingMode.Off;
            _cizer.receiveShadows = false;
            _cizer.enabled = false;
        }

        private void OnEnable() => Aktif = this;
        private void OnDisable() { if (Aktif == this) Aktif = null; }
        private void OnDestroy() { if (_mesh != null) Destroy(_mesh); }

        public void Temizle()
        {
            for (int i = 0; i < SeritTavan; i++) { _serit[i].Sure = -1f; _serit[i].Bagli = null; }
            for (int i = 0; i < KivilcimTavan; i++) _kivilcim[i].Sure = -1f;
            for (int i = 0; i < ParlakTavan; i++) _parlak[i].Sure = -1f;
            if (_cizer != null) _cizer.enabled = false;
        }

        // ---- Sınıf vuruşları ----

        /// <summary>Fener Tüfeği: namludan kabuğa ince altın-camgöbeği ark, iki çatal, kabuğu saran üç dal.</summary>
        public void Ark(Vector3 namlu, Dusman3DKontrolcu hedef, Vector3 hedefYer, bool guclu)
        {
            float tepe = 0.7f, yari = 0.45f;
            Transform bag = null;
            if (hedef != null)
            {
                bag = hedef.transform;
                hedefYer = bag.position;
                hedef.KabukOlcusu(out tepe, out yari);
            }
            Vector3 geri = namlu - hedefYer;
            geri.y = 0f;
            geri = geri.sqrMagnitude > 0.0001f ? geri.normalized : Vector3.back;
            Vector3 carpma = hedefYer + geri * (yari * 0.72f) + Vector3.up * (tepe * 0.62f);
            Vector3 yon = (carpma - namlu).normalized, sag = Vector3.Cross(Vector3.up, yon).normalized;
            float sure = guclu ? 0.22f : 0.17f, kalin = guclu ? 1.35f : 1f;

            const int n = 16;
            Serit ana = Yeni(n + 1, sure, 0.024f * kalin, 0.040f * kalin, 0.030f * kalin, Altin, Camgobegi, 3.6f, CamgobegiHale);
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n, zarf = Mathf.Sin(Mathf.PI * u);
                float kirik = i == 0 || i == n ? 0f : (i % 2 == 0 ? 1f : -1f) * Random.Range(0.03f, 0.13f);
                ana.Yol[i] = Vector3.Lerp(namlu, carpma, u) + Vector3.up * (0.16f * zarf + kirik * 0.6f * zarf) + sag * (kirik * zarf);
            }
            Bagla(ana, bag, false);
            for (int k = 0; k < 2; k++)
            {
                float taraf = k == 0 ? 1f : -1f;
                Serit c = Yeni(3, sure * 0.8f, 0.016f, 0.010f, 0.002f, Camgobegi, Camgobegi * 0.5f, 0f, default);
                c.Yol[0] = ana.Yol[k == 0 ? 6 : 11];
                c.Yol[1] = c.Yol[0] + yon * 0.22f + sag * (0.2f * taraf) + Vector3.up * 0.07f;
                c.Yol[2] = c.Yol[1] + yon * 0.17f + sag * (0.05f * taraf) - Vector3.up * 0.06f;
            }
            Dallar(bag, hedefYer, carpma, -geri, sag, tepe, yari, sure + 0.07f, kalin);
            KivilcimSac(carpma, geri, guclu ? 16 : 11, Altin, guclu ? 4.6f : 3.6f, 0.030f);
            Parla(carpma, new Color(0.35f, 1.1f, 1.45f, 0.42f), guclu ? 0.85f : 0.55f, 0.13f);
        }

        /// <summary>Atışın çıktığı uçta küçük parıltı ve ileri saçılan birkaç nokta.</summary>
        public void NamluCakmasi(Vector3 namlu, Vector3 yon, bool yesil)
        {
            yon.y = 0f;
            Parla(namlu, yesil ? new Color(0.65f, 1.4f, 0.40f, 0.45f) : new Color(1.5f, 1.0f, 0.42f, 0.50f), 0.50f, 0.09f);
            KivilcimSac(namlu, yon.sqrMagnitude > 0.0001f ? yon.normalized * 2.2f : Vector3.zero, 3, yesil ? Yosun : Altin, 2.2f, 0.024f);
        }

        // Dallar kabuğun elips kabartısını izler: sırtın üstünden öbür yana sarar.
        private void Dallar(Transform bag, Vector3 merkez, Vector3 carpma, Vector3 ileri, Vector3 sag, float tepe, float yari, float sure, float kalin)
        {
            const int parca = 7;
            for (int d = 0; d < 3; d++)
            {
                float boy = (d == 0 ? 1.75f : 1.25f) * yari, yan = (d == 0 ? 0.05f : d == 1 ? 0.95f : -1.0f) * yari;
                Serit s = Yeni(parca + 1, sure, 0.028f * kalin, 0.022f * kalin, 0.005f, Camgobegi, Camgobegi * 0.7f, 2.6f, CamgobegiHale);
                Vector3 son = carpma + ileri * boy + sag * yan;
                s.Yol[0] = carpma;
                for (int i = 1; i <= parca; i++)
                {
                    float u = i / (float)parca;
                    Vector3 q = Vector3.Lerp(carpma, son, u) + sag * ((i % 2 == 0 ? 1f : -1f) * Random.Range(0.03f, 0.075f));
                    float dx = q.x - merkez.x, dz = q.z - merkez.z;
                    float r = Mathf.Clamp01((dx * dx + dz * dz) / (yari * yari * 1.35f));
                    q.y = merkez.y + tepe * Mathf.Sqrt(Mathf.Max(0.10f, 1f - r)) + 0.045f;
                    s.Yol[i] = q;
                }
                Bagla(s, bag, true);
            }
        }

        /// <summary>Kök Sopası: savurma yayının ucunda iki ince altın-yosun hilal. Dış hilal menzildir.</summary>
        public void SopaYayi(Vector3 merkez, Vector3 yon, float yaricap, float aci)
        {
            Hilal(merkez, yon, yaricap * 0.96f, aci, 0.62f, 0.070f, 0.20f, false, Altin, Yosun, AltinHale);
            Hilal(merkez, yon, yaricap * 0.80f, aci * 0.72f, 0.56f, 0.030f, 0.16f, false, Yosun, Yosun, YosunHale);
        }

        public void SopaTemasi(Vector3 yer, Vector3 yon)
        {
            Vector3 p = yer + Vector3.up * 0.5f;
            Dikenler(p, yon, 4, 0.55f, Altin, AltinHale);
            KivilcimSac(p, yon, 12, Altin, 4.4f, 0.034f);
            Parla(p, new Color(1.3f, 0.75f, 0.25f, 0.45f), 0.7f, 0.12f);
        }

        /// <summary>Işık Eldiveni: ilk iki vuruş dar ve ters yönlü hilal, üçüncü itme yayının tamamı.</summary>
        public void YumrukYayi(Vector3 merkez, Vector3 yon, float yaricap, float aci, int adim)
        {
            bool agir = adim >= 3;
            Hilal(merkez, yon, agir ? yaricap * 0.96f : yaricap * 0.82f, agir ? aci : 46f, agir ? 0.6f : 0.78f, agir ? 0.065f : 0.045f, agir ? 0.20f : 0.13f,
                adim == 2, Camgobegi, Camgobegi, CamgobegiHale);
            Vector3 uc = merkez + yon * (yaricap * 0.72f) + Vector3.up * 0.7f;
            if (agir) Dikenler(uc, yon, 5, 0.7f, Camgobegi, CamgobegiHale);
            KivilcimSac(uc, yon, agir ? 12 : 5, Camgobegi, agir ? 4.8f : 3.2f, 0.028f);
        }

        /// <summary>Tohum Asası: çarpmada açılan kısa filiz dikenleri.</summary>
        public void TohumCarpmasi(Vector3 yer)
        {
            Vector3 p = yer + Vector3.up * 0.55f;
            Dikenler(p, Vector3.zero, 5, 0.5f, Yosun, YosunHale);
            KivilcimSac(p, Vector3.zero, 9, Yosun, 3.2f, 0.030f);
            Parla(p, new Color(0.55f, 1.3f, 0.35f, 0.40f), 0.6f, 0.12f);
        }

        /// <summary>Kritik/öldürücü vuruşta keskin çakma ve eflatun kan-ışık kıvılcımı.</summary>
        public void OlumCakmasi(Vector3 yer, Vector3 itme, bool buyuk)
        {
            Vector3 p = yer + Vector3.up * 0.5f;
            KivilcimSac(p, itme.sqrMagnitude > 0.0001f ? itme.normalized : Vector3.zero, buyuk ? 26 : 12, Eflatun, buyuk ? 5.5f : 3.8f, 0.034f);
            Parla(p, new Color(1.2f, 0.45f, 1.1f, 0.40f), buyuk ? 1.8f : 0.8f, 0.14f);
        }

        /// <summary>Kök Sarsıntısı, patlama ve jeneratör boşalması: halka yerine alanın ucuna yürüyen ince zemin çatlakları.</summary>
        public void Catlak(Vector3 merkez, float yaricap, bool sicak)
        {
            int kol = OyuncuProfili.AzHareket ? 6 : 11;
            Color renk = sicak ? Toprak : Yosun, hale = sicak ? AltinHale : YosunHale;
            float kayma = Random.Range(0f, 360f);
            for (int k = 0; k < kol; k++)
            {
                const int parca = 8;
                Vector3 y = Quaternion.Euler(0f, kayma + 360f * k / kol + Random.Range(-9f, 9f), 0f) * Vector3.forward, yan = new Vector3(y.z, 0f, -y.x);
                Serit s = Yeni(parca + 1, 0.36f, 0.060f, 0.045f, 0.006f, renk, renk * 0.6f, 2.4f, hale);
                s.Supurme = 0.10f;
                for (int i = 0; i <= parca; i++)
                {
                    float u = i / (float)parca;
                    Vector3 p = merkez + y * (yaricap * Mathf.Lerp(0.10f, 1f, u)) + yan * (i == 0 ? 0f : (i % 2 == 0 ? 1f : -1f) * Random.Range(0.05f, 0.16f));
                    s.Yol[i] = ZeminYuksekligi.Oturt(p, 0.07f);
                }
            }
            KivilcimSac(merkez + Vector3.up * 0.15f, Vector3.zero, 18, renk, 4.6f, 0.036f);
        }

        // ---- Yapı taşları ----

        private void Hilal(Vector3 merkez, Vector3 yon, float yaricap, float aci, float yukseklik, float en, float sure, bool ters, Color bas, Color son, Color hale)
        {
            yon.y = 0f;
            yon = yon.sqrMagnitude > 0.0001f ? yon.normalized : Vector3.forward;
            const int n = 20;
            Serit s = Yeni(n + 1, sure, 0.004f, en, 0.012f, bas, son, 2.8f, hale);
            s.Supurme = sure * 0.42f;
            for (int i = 0; i <= n; i++)
            {
                float u = i / (float)n, a = (ters ? 1f - u : u) - 0.5f;
                Vector3 p = merkez + Quaternion.AngleAxis(a * aci, Vector3.up) * yon * yaricap;
                s.Yol[i] = ZeminYuksekligi.Oturt(p, yukseklik);
            }
        }

        private void Dikenler(Vector3 p, Vector3 yon, int adet, float boy, Color renk, Color hale)
        {
            for (int k = 0; k < adet; k++)
            {
                Vector3 d = new Vector3(Random.Range(-1f, 1f), Random.Range(0.1f, 0.9f), Random.Range(-1f, 1f)).normalized;
                d = (d + yon * 0.8f).normalized;
                Serit s = Yeni(3, 0.15f, 0.034f, 0.024f, 0.002f, renk, renk * 0.7f, 2.4f, hale);
                s.Supurme = 0.04f;
                Vector3 yan = Vector3.Cross(d, Vector3.up) * Random.Range(-0.06f, 0.06f);
                s.Yol[0] = p + d * 0.10f;
                s.Yol[1] = p + d * (boy * 0.55f) + yan;
                s.Yol[2] = p + d * (boy * Random.Range(0.8f, 1.15f));
            }
        }

        public void KivilcimSac(Vector3 yer, Vector3 yon, int adet, Color renk, float hiz, float boy)
        {
            if (OyuncuProfili.AzHareket) adet = (adet + 1) / 2;
            for (int i = 0; i < adet; i++)
            {
                Vector3 d = new Vector3(Random.Range(-1f, 1f), Random.Range(-0.1f, 1f), Random.Range(-1f, 1f)).normalized;
                _kivilcim[_kSira] = new Kivilcim
                {
                    Yer = yer + d * 0.08f,
                    Hiz = (d + yon * 0.45f) * (hiz * Random.Range(0.45f, 1f)),
                    Renk = renk,
                    Sure = Random.Range(0.16f, 0.34f),
                    Boy = boy * Random.Range(0.75f, 1.35f)
                };
                _kSira = (_kSira + 1) % KivilcimTavan;
            }
        }

        private void Parla(Vector3 yer, Color renk, float cap, float sure)
        {
            _parlak[_pSira] = new Parlak { Yer = yer, Renk = renk, Cap = cap, Sure = sure };
            _pSira = (_pSira + 1) % ParlakTavan;
        }

        private Serit Yeni(int adet, float sure, float en0, float enOrta, float en1, Color bas, Color son, float hale, Color haleRenk)
        {
            Serit s = _serit[_sSira];
            _sSira = (_sSira + 1) % SeritTavan;
            s.Adet = Mathf.Min(adet, NoktaTavan);
            s.Sure = sure;
            s.Gecen = 0f;
            s.En0 = en0; s.EnOrta = enOrta; s.En1 = en1;
            s.Bas = bas; s.Son = son;
            s.Hale = hale; s.HaleRenk = haleRenk;
            s.Supurme = 0f;
            s.Bagli = null;
            return s;
        }

        private static void Bagla(Serit s, Transform hedef, bool tumu)
        {
            s.Bagli = hedef;
            s.TumuBagli = tumu;
            if (hedef != null) s.BagliIlk = hedef.position;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            _kose.Clear();
            _renk.Clear();
            _ucgen.Clear();
            if (_kamera == null)
            {
                Camera c = Camera.main;
                if (c == null) return;
                _kamera = c.transform;
            }
            Vector3 bakis = _kamera.forward;
            for (int i = 0; i < SeritTavan; i++) if (_serit[i].Sure > 0f) SeritCiz(_serit[i], bakis, dt);
            for (int i = 0; i < KivilcimTavan; i++) if (_kivilcim[i].Sure > 0f) KivilcimCiz(ref _kivilcim[i], bakis, dt);
            for (int i = 0; i < ParlakTavan; i++) if (_parlak[i].Sure > 0f) ParlakCiz(ref _parlak[i], dt);

            _cizer.enabled = _ucgen.Count > 0;
            if (_ucgen.Count == 0) return;
            _mesh.Clear();
            _mesh.SetVertices(_kose);
            _mesh.SetColors(_renk);
            _mesh.SetTriangles(_ucgen, 0, false);
            _mesh.RecalculateBounds();
        }

        private void SeritCiz(Serit s, Vector3 bakis, float dt)
        {
            float t = s.Gecen / s.Sure;
            if (t >= 1f) { s.Sure = -1f; s.Bagli = null; return; }
            Vector3 fark = s.Bagli != null ? s.Bagli.position - s.BagliIlk : Vector3.zero;
            float sonme = (1f - t * t) * (0.86f + 0.14f * Mathf.Sin(s.Gecen * 170f));
            float bas = s.Supurme > 0f ? Mathf.Clamp01(s.Gecen / s.Supurme) * 1.25f : 9f;
            if (s.Hale > 0f) Bant(s, bakis, fark, sonme * 0.34f, bas, s.Hale, true);
            Bant(s, bakis, fark, sonme, bas, 1f, false);
            s.Gecen += dt;
        }

        // Hale üç köşelidir: ortası dolu, iki kenarı saydama söner; çekirdek düz ve keskindir.
        private void Bant(Serit s, Vector3 bakis, Vector3 fark, float alfa, float bas, float enCarpan, bool hale)
        {
            int kesit = hale ? 3 : 2, taban = _kose.Count, n = s.Adet;
            for (int i = 0; i < n; i++)
            {
                float u = i / (float)(n - 1);
                Vector3 yon = s.Yol[Mathf.Min(i + 1, n - 1)] - s.Yol[Mathf.Max(i - 1, 0)];
                Vector3 yan = Vector3.Cross(yon, bakis).normalized;
                Vector3 p = s.Yol[i] + fark * (s.TumuBagli ? 1f : u * u);
                float en = (u < 0.5f ? Mathf.Lerp(s.En0, s.EnOrta, u * 2f) : Mathf.Lerp(s.EnOrta, s.En1, u * 2f - 1f)) * enCarpan * (hale ? 1f : 0.5f);
                // Süpürme: ışık başı ilerler, arkasında kuyruk söner.
                float iz = bas > 2f ? 1f : u > bas ? 0f : 0.25f + 0.75f * Mathf.Clamp01(1f - (bas - u) * 1.1f);
                Color c = hale ? s.HaleRenk : Color.LerpUnclamped(s.Bas, s.Son, u);
                c.a = alfa * iz;
                Color kenar = c;
                if (hale) kenar.a = 0f;
                _kose.Add(p - yan * en); _renk.Add(kenar);
                if (hale) { _kose.Add(p); _renk.Add(c); }
                _kose.Add(p + yan * en); _renk.Add(kenar);
                if (i == n - 1) continue;
                for (int k = 0; k < kesit - 1; k++)
                {
                    int a = taban + i * kesit + k, b = a + kesit;
                    _ucgen.Add(a); _ucgen.Add(b); _ucgen.Add(a + 1);
                    _ucgen.Add(a + 1); _ucgen.Add(b); _ucgen.Add(b + 1);
                }
            }
        }

        private void KivilcimCiz(ref Kivilcim k, Vector3 bakis, float dt)
        {
            float t = k.Gecen / k.Sure;
            if (t >= 1f) { k.Sure = -1f; return; }
            k.Hiz.y -= Yercekimi * dt;
            k.Hiz *= Mathf.Exp(-3.2f * dt);
            k.Yer += k.Hiz * dt;
            float zemin = ZeminYuksekligi.Al(k.Yer.z) + 0.03f;
            if (k.Yer.y < zemin) { k.Yer.y = zemin; k.Hiz.y = Mathf.Abs(k.Hiz.y) * 0.35f; }
            k.Gecen += dt;

            Vector3 yon = k.Hiz.sqrMagnitude > 0.01f ? k.Hiz.normalized : Vector3.up;
            Vector3 yan = Vector3.Cross(yon, bakis).normalized;
            float en = k.Boy * (1f - 0.6f * t), boy = en * (1.6f + 0.35f * k.Hiz.magnitude);
            Color c = k.Renk;
            c.a = 1f - t * t;
            int v = _kose.Count;
            _kose.Add(k.Yer - yon * boy); _kose.Add(k.Yer - yan * en); _kose.Add(k.Yer + yon * boy); _kose.Add(k.Yer + yan * en);
            for (int i = 0; i < 4; i++) _renk.Add(c);
            _ucgen.Add(v); _ucgen.Add(v + 1); _ucgen.Add(v + 2); _ucgen.Add(v); _ucgen.Add(v + 2); _ucgen.Add(v + 3);
        }

        private void ParlakCiz(ref Parlak p, float dt)
        {
            float t = p.Gecen / p.Sure;
            if (t >= 1f) { p.Sure = -1f; return; }
            p.Gecen += dt;
            Vector3 x = _kamera.right, y = _kamera.up;
            float r = p.Cap * 0.5f * (0.75f + 0.35f * t);
            Color c = p.Renk;
            c.a *= 1f - t;
            int v = _kose.Count;
            _kose.Add(p.Yer); _renk.Add(c);
            Color orta = c, dis = c;
            orta.a = c.a * 0.32f;
            dis.a = 0f;
            for (int i = 0; i < ParlakDilim; i++)
            {
                float a = i * Mathf.PI * 2f / ParlakDilim;
                Vector3 d = x * Mathf.Cos(a) + y * Mathf.Sin(a);
                _kose.Add(p.Yer + d * (r * 0.42f)); _renk.Add(orta);
                _kose.Add(p.Yer + d * r); _renk.Add(dis);
                int a0 = v + 1 + i * 2, b0 = v + 1 + (i + 1) % ParlakDilim * 2;
                _ucgen.Add(v); _ucgen.Add(a0); _ucgen.Add(b0);
                _ucgen.Add(a0); _ucgen.Add(a0 + 1); _ucgen.Add(b0 + 1);
                _ucgen.Add(a0); _ucgen.Add(b0 + 1); _ucgen.Add(b0);
            }
        }
    }
}

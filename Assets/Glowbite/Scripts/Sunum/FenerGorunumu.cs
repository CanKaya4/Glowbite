using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Mira'nın iki katmanlı feneri: el hizasından çıkan hacimli hava hüzmesi ve yerdeki ışık havuzu (KaroZemin
    /// shader'ında çizilir; değerlerini buradan alır), bir Spot Light ve içinde yüzen altın toz.
    /// Açı ve menzil simülasyondan okunur. Yön yumuşak izlenir; gecikme en çok <see cref="EnCokGecikme"/> derecedir,
    /// böylece görülen koni vurulan koniden kopmaz.
    /// </summary>
    public sealed class FenerGorunumu : MonoBehaviour
    {
        [SerializeField] private Light spot;
        [SerializeField] private Material koniMat;
        [Tooltip("Koninin içinde en çok 12 altın toz tanesi")]
        [SerializeField] private ParticleSystem toz;

        // Spot, Mira'nın arkasından ve üstünden bakar: yakın zemin yanmaz, ışık lekesi koninin içine oturur.
        private const float SpotGeri = 3f, SpotYukseklik = 5f, SpotOdak = 4.2f;
        private const float SpotDar = 42f, SpotGenis = 80f;
        // Geniş yarı gölge: spotun kendi kenarı zeminde çizgi bırakmaz.
        private const float SpotIcOran = 0.22f;
        // İlk şerit yerdeki yelpaze, ikincisi kapalı hacim konisidir.
        private const int Dilim = 32, Boy = 10, Katman = 2;
        private const float DonusSuresi = 0.075f, EnCokGecikme = 24f;
        private const float Nefes = 0.05f;
        private const float AcilmaHizi = 900f, KapanmaHizi = 260f;

        private static readonly int YariAciId = Shader.PropertyToID("_YariAci");
        private static readonly int MenzilId = Shader.PropertyToID("_Menzil");
        private static readonly int GucId = Shader.PropertyToID("_Guc");
        private static readonly int FenerYerId = Shader.PropertyToID("_GBFenerYer");
        private static readonly int FenerYonId = Shader.PropertyToID("_GBFenerYon");

        private Mesh _mesh;
        private Material _mat;
        private MeshRenderer _koni, _kapan;
        private Material _kapanMat;
        private float _kapanGuc;
        // Yeşil alan altın konidan ayrılır; mercan uyarı renginden uzak durur.
        private static readonly Color KapanRenk = new Color(0.22f, 1f, 0.36f);
        private float _aci = -1f, _spotSiddet, _parlama, _nefes, _yon, _yonHizi;

        /// <summary>Ekranda çizilen anlık tam açı (derece).</summary>
        public float CizilenAci => _aci;
        public Light Spot => spot;

        private void Awake()
        {
            _mesh = KoniMesh();
            _mat = new Material(koniMat);
            var go = new GameObject("FenerKonisi", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = _mesh;
            _koni = go.GetComponent<MeshRenderer>();
            _koni.sharedMaterial = _mat;
            _koni.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _koni.receiveShadows = false;
            KapanKur();
            if (spot != null) _spotSiddet = spot.intensity;
        }

        /// <summary>Fener Parlaması başladı: ışık kısa bir an yükselir, sonra skil süresince söner.</summary>
        public void Parla() => _parlama = 1f;

        public void Sifirla()
        {
            _aci = -1f;
            _parlama = 0f;
            _kapanGuc = 0f;
            if (_kapan != null) _kapan.enabled = false;
        }

        // Işık Kapanı aynı koni mesh'ini kullanır ama atıldığı yerde kalır: Mira dönünce alan onunla dönmez.
        private void KapanKur()
        {
            _kapanMat = new Material(koniMat);
            _kapanMat.SetColor("_BaseColor", KapanRenk);
            _kapanMat.SetFloat("_Zemin", 0.5f);
            _kapanMat.SetFloat("_Hava", 0.16f);
            _kapanMat.SetFloat("_Ortu", 0.35f);
            _kapanMat.renderQueue = koniMat.renderQueue + 1;
            var go = new GameObject("IsikKapani", typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(transform, false);
            go.GetComponent<MeshFilter>().sharedMesh = _mesh;
            _kapan = go.GetComponent<MeshRenderer>();
            _kapan.sharedMaterial = _kapanMat;
            _kapan.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            _kapan.receiveShadows = false;
            _kapan.enabled = false;
        }

        private void KapanGuncelle(DalgaSavasSimulasyonu sim, float dt)
        {
            _kapanGuc = Mathf.MoveTowards(_kapanGuc, sim.KapanAcik ? 1f : 0f, dt * (sim.KapanAcik ? 9f : 4f));
            _kapan.enabled = _kapanGuc > 0.001f;
            if (!_kapan.enabled) return;
            if (sim.KapanAcik)
            {
                _kapanMat.SetFloat(YariAciId, sim.KapanAcisi * 0.5f * Mathf.Deg2Rad);
                _kapanMat.SetFloat(MenzilId, sim.FenerMenzili);
            }
            _kapan.transform.SetPositionAndRotation(new Vector3(sim.KapanMerkez.X, 0.01f, sim.KapanMerkez.Y),
                Quaternion.LookRotation(new Vector3(sim.KapanYon.X, 0f, sim.KapanYon.Y), Vector3.up));
            // Her yarım saniyelik çarpmada alan kısa bir an kabarır.
            float nabiz = OyuncuProfili.AzHareket ? 0f : 0.35f * Mathf.Abs(Mathf.Cos(sim.SkilKalan * Mathf.PI / Skiller.KapanVurusAraligi));
            _kapanMat.SetFloat(GucId, _kapanGuc * (1f + nabiz));
        }

        public void Guncelle(DalgaSavasSimulasyonu sim, float dt)
        {
            bool ilk = _aci < 0f;
            float hedef = sim.FenerAcisi;
            _aci = _aci < 0f ? hedef : Mathf.MoveTowards(_aci, hedef, (hedef > _aci ? AcilmaHizi : KapanmaHizi) * dt);
            _parlama = Mathf.MoveTowards(_parlama, 0f, dt / Mathf.Max(0.1f, sim.AktifSkil.Sure));
            _nefes += dt;

            transform.SetPositionAndRotation(new Vector3(sim.OyuncuKonum.X, 0f, sim.OyuncuKonum.Y),
                Quaternion.Euler(0f, YonIzle(Mathf.Atan2(sim.FenerYon.X, sim.FenerYon.Y) * Mathf.Rad2Deg, ilk, dt), 0f));

            // Az hareket ayarında parlama yumuşar, nefes kapanır.
            bool sakin = OyuncuProfili.AzHareket;
            float alev = sakin ? 1f : 1f + Nefes * AtmosferAkisi.Nefes(_nefes, 0f);
            float parlama = _parlama * _parlama * (sakin ? 0.35f : 1f);
            _mat.SetFloat(YariAciId, _aci * 0.5f * Mathf.Deg2Rad);
            _mat.SetFloat(MenzilId, sim.FenerMenzili);
            float guc = alev * (1f + 0.9f * parlama);
            _mat.SetFloat(GucId, guc);
            Shader.SetGlobalVector(FenerYerId, new Vector4(sim.OyuncuKonum.X, sim.OyuncuKonum.Y, sim.FenerMenzili, guc));
            Vector3 ileri = transform.forward;
            Shader.SetGlobalVector(FenerYonId, new Vector4(ileri.x, ileri.z, _aci * 0.5f * Mathf.Deg2Rad, 0f));
            TozAyarla(!sakin);

            KapanGuncelle(sim, dt);

            if (spot == null) return;
            float genislik = Mathf.InverseLerp(sim.Sabitler.FenerAci, sim.Sabitler.FenerGenisAci, _aci);
            spot.spotAngle = Mathf.Lerp(SpotDar, SpotGenis, genislik);
            spot.innerSpotAngle = spot.spotAngle * SpotIcOran;
            spot.intensity = _spotSiddet * alev * (1f + 0.7f * parlama);
        }

        // Sönümlü takip: sert yön kırılmaz. Ani dönüşte gecikme tavana takılır, ışık vurulan yönü hemen yakalar.
        private float YonIzle(float hedef, bool aninda, float dt)
        {
            if (aninda) { _yonHizi = 0f; return _yon = hedef; }
            if (dt <= 0f) return _yon;
            _yon = Mathf.SmoothDampAngle(_yon, hedef, ref _yonHizi, DonusSuresi, Mathf.Infinity, dt);
            float fark = Mathf.DeltaAngle(hedef, _yon);
            if (Mathf.Abs(fark) > EnCokGecikme) _yon = hedef + Mathf.Sign(fark) * EnCokGecikme;
            return _yon;
        }

        private void TozAyarla(bool acik)
        {
            if (toz == null || toz.isEmitting == acik) return;
            if (acik) toz.Play();
            else toz.Stop(true, ParticleSystemStopBehavior.StopEmitting);
        }

        // Zemin shader'ı değeri geneldir: sahne kapanınca koni yerde asılı kalmaz.
        private void OnDisable() => Shader.SetGlobalVector(FenerYerId, Vector4.zero);

        /// <summary>Sahne kurucu ve Awake aynı yerleşimi kullanır.</summary>
        public static void SpotYerlestir(Transform t)
        {
            t.localPosition = new Vector3(0f, SpotYukseklik, -SpotGeri);
            t.localRotation = Quaternion.LookRotation(new Vector3(0f, -SpotYukseklik, SpotGeri + SpotOdak), Vector3.up);
        }

        // Köşe yeri shader'da açı ve menzilden hesaplanır: açı değişirken mesh yeniden üretilmez.
        private static Mesh KoniMesh()
        {
            int satir = Dilim + 1, sutun = Boy + 1;
            var kose = new Vector3[Katman * satir * sutun];
            var uv = new Vector2[kose.Length];
            var ucgen = new int[Katman * Dilim * Boy * 6];
            int t = 0;
            for (int k = 0; k < Katman; k++)
                for (int i = 0; i < satir; i++)
                    for (int j = 0; j < sutun; j++)
                    {
                        int v = (k * satir + i) * sutun + j;
                        kose[v] = new Vector3(0f, k, 0f);
                        uv[v] = new Vector2(i * 2f / Dilim - 1f, j / (float)Boy);
                        if (i == Dilim || j == Boy) continue;
                        ucgen[t++] = v; ucgen[t++] = v + sutun; ucgen[t++] = v + 1;
                        ucgen[t++] = v + 1; ucgen[t++] = v + sutun; ucgen[t++] = v + sutun + 1;
                    }
            var m = new Mesh { name = "FenerKonisi", vertices = kose, uv = uv, triangles = ucgen };
            m.bounds = new Bounds(Vector3.up, new Vector3(21f, 4f, 21f));
            m.UploadMeshData(true);
            return m;
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
            if (_mat != null) Destroy(_mat);
            if (_kapanMat != null) Destroy(_kapanMat);
        }
    }
}

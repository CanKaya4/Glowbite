using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Mira'nın fener konisi: bir Spot Light ve tek çizimlik ışık mesh'i (zemin + iki hava katmanı).
    /// Yön, açı ve menzil simülasyondan okunur; ekranda aydınlık kenar, vurulabilen alanın kenarıdır.
    /// </summary>
    public sealed class FenerGorunumu : MonoBehaviour
    {
        [SerializeField] private Light spot;
        [SerializeField] private Material koniMat;

        // Spot, Mira'nın arkasından ve üstünden bakar: yakın zemin yanmaz, ışık lekesi koninin içine oturur.
        private const float SpotGeri = 3f, SpotYukseklik = 5f, SpotOdak = 4.2f;
        private const float SpotDar = 36f, SpotGenis = 74f;
        private const int Dilim = 28, Boy = 6, Katman = 3;
        private const float AcilmaHizi = 900f, KapanmaHizi = 260f;

        private static readonly int YariAciId = Shader.PropertyToID("_YariAci");
        private static readonly int MenzilId = Shader.PropertyToID("_Menzil");
        private static readonly int GucId = Shader.PropertyToID("_Guc");

        private Mesh _mesh;
        private Material _mat;
        private MeshRenderer _koni;
        private float _aci = -1f, _spotSiddet, _parlama, _titreme;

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
            if (spot != null) _spotSiddet = spot.intensity;
        }

        /// <summary>Fener Parlaması başladı: ışık kısa bir an yükselir, sonra skil süresince söner.</summary>
        public void Parla() => _parlama = 1f;

        public void Sifirla()
        {
            _aci = -1f;
            _parlama = 0f;
        }

        public void Guncelle(DalgaSavasSimulasyonu sim, float dt)
        {
            float hedef = sim.FenerAcisi;
            _aci = _aci < 0f ? hedef : Mathf.MoveTowards(_aci, hedef, (hedef > _aci ? AcilmaHizi : KapanmaHizi) * dt);
            _parlama = Mathf.MoveTowards(_parlama, 0f, dt / Mathf.Max(0.1f, sim.AktifSkil.Sure));
            _titreme += dt;

            transform.SetPositionAndRotation(new Vector3(sim.OyuncuKonum.X, 0f, sim.OyuncuKonum.Y),
                Quaternion.LookRotation(new Vector3(sim.FenerYon.X, 0f, sim.FenerYon.Y), Vector3.up));

            // Az hareket ayarında parlama yumuşar, titreşim kapanır.
            bool sakin = OyuncuProfili.AzHareket;
            float alev = sakin ? 1f : 1f + 0.03f * Mathf.Sin(_titreme * 7.3f) * Mathf.Sin(_titreme * 3.1f);
            float parlama = _parlama * _parlama * (sakin ? 0.35f : 1f);
            _mat.SetFloat(YariAciId, _aci * 0.5f * Mathf.Deg2Rad);
            _mat.SetFloat(MenzilId, sim.FenerMenzili);
            _mat.SetFloat(GucId, alev * (1f + 0.9f * parlama));

            if (spot == null) return;
            float genislik = Mathf.InverseLerp(sim.Sabitler.FenerAci, sim.Sabitler.FenerGenisAci, _aci);
            spot.spotAngle = Mathf.Lerp(SpotDar, SpotGenis, genislik);
            spot.innerSpotAngle = spot.spotAngle * 0.62f;
            spot.intensity = _spotSiddet * alev * (1f + 0.7f * parlama);
        }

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
            m.bounds = new Bounds(Vector3.up, new Vector3(18f, 4f, 18f));
            m.UploadMeshData(true);
            return m;
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
            if (_mat != null) Destroy(_mat);
        }
    }
}

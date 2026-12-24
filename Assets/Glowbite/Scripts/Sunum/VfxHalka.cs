using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>Yerde duran halka dilimi: çekiç yayı, ışık havuzu ve şok dalgası aynı mesh'i kullanır.</summary>
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class VfxHalka : MonoBehaviour
    {
        private const int Parca = 40;
        private static Material _mat;

        private readonly Vector3[] _kose = new Vector3[(Parca + 1) * 3];
        private readonly Color[] _renk = new Color[(Parca + 1) * 3];
        private Mesh _mesh;

        private float _sure;
        private float _gecen;
        private float _ic, _dis, _aci;
        private float _buyumeBas = 1f;
        private float _supurmeOrani;
        private Color _icRenk, _ortaRenk, _disRenk;
        private System.Action<VfxHalka> _bitti;

        public static VfxHalka Olustur(string ad, Transform ebeveyn)
        {
            var go = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(ebeveyn, false);
            var h = go.AddComponent<VfxHalka>();
            h.Hazirla();
            return h;
        }

        private void Hazirla()
        {
            if (_mat == null) _mat = new Material(Shader.Find("Sprites/Default"));
            var mr = GetComponent<MeshRenderer>();
            mr.sharedMaterial = _mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            mr.receiveShadows = false;

            var ucgen = new int[Parca * 12];
            int t = 0;
            for (int i = 0; i < Parca; i++)
            {
                for (int k = 0; k < 2; k++)
                {
                    int a = i * 3 + k, b = a + 3;
                    ucgen[t++] = a; ucgen[t++] = b; ucgen[t++] = a + 1;
                    ucgen[t++] = a + 1; ucgen[t++] = b; ucgen[t++] = b + 1;
                }
            }
            _mesh = new Mesh { name = "VfxHalka" };
            _mesh.MarkDynamic();
            _mesh.vertices = _kose;
            _mesh.triangles = ucgen;
            GetComponent<MeshFilter>().sharedMesh = _mesh;
            enabled = false;
        }

        /// <summary>Açı derece cinsinden, +Z eksenine ortalı. Orta renk halkanın parlak çizgisidir.</summary>
        public void Ciz(float ic, float dis, float aci, Color icRenk, Color ortaRenk, Color disRenk)
        {
            _ic = ic; _dis = dis; _aci = aci;
            _icRenk = icRenk; _ortaRenk = ortaRenk; _disRenk = disRenk;
            Uret(1f, 1f, 1f);
        }

        /// <summary>Süre sonunda kendini yok eder (havuz callback'i varsa havuza döner).</summary>
        public void Oynat(float sure, float buyumeBas = 1f, float supurme = 0f, System.Action<VfxHalka> bitti = null)
        {
            _sure = sure;
            _gecen = 0f;
            _buyumeBas = buyumeBas;
            _supurmeOrani = supurme;
            _bitti = bitti;
            gameObject.SetActive(true);
            enabled = true;
            Ilerlet(0f);
        }

        private void Update() => Ilerlet(Time.deltaTime);

        private void Ilerlet(float dt)
        {
            _gecen += dt;
            float t = Mathf.Clamp01(_gecen / _sure);
            float supurme = _supurmeOrani > 0f ? Mathf.Clamp01(t / _supurmeOrani) : 1f;
            float olcek = Mathf.Lerp(_buyumeBas, 1f, 1f - (1f - t) * (1f - t));
            Uret(olcek, supurme, 1f - t * t);
            if (_gecen >= _sure)
            {
                if (_bitti != null)
                {
                    var cb = _bitti;
                    _bitti = null;
                    enabled = false;
                    gameObject.SetActive(false);
                    cb(this);
                }
                else Destroy(gameObject);
            }
        }

        private void Uret(float olcek, float supurme, float saydamlik)
        {
            float orta = Mathf.Lerp(_ic, _dis, 0.78f);
            for (int i = 0; i <= Parca; i++)
            {
                float u = i / (float)Parca;
                float rad = (-_aci * 0.5f + _aci * supurme * u) * Mathf.Deg2Rad;
                Vector3 yon = new Vector3(Mathf.Sin(rad), 0f, Mathf.Cos(rad)) * olcek;
                // Açık yaylarda kuyruk sönük, savrulan uç parlak; tam halka tekdüze.
                float a = saydamlik * (_aci < 359f ? Mathf.Lerp(0.25f, 1f, u) : 1f);
                int v = i * 3;
                _kose[v] = yon * _ic;
                _kose[v + 1] = yon * orta;
                _kose[v + 2] = yon * _dis;
                _renk[v] = Saydam(_icRenk, a);
                _renk[v + 1] = Saydam(_ortaRenk, a);
                _renk[v + 2] = Saydam(_disRenk, a);
            }
            ZemineSer();
            _mesh.vertices = _kose;
            _mesh.colors = _renk;
            _mesh.RecalculateBounds();
        }

        // Kademeli haritada halka merdivene gömülmez: her köşe kendi altındaki zemine göre yükselir.
        private void ZemineSer()
        {
            if (ZeminYuksekligi.Duz) return;
            Matrix4x4 m = transform.localToWorldMatrix;
            Vector3 merkez = transform.position;
            float taban = ZeminYuksekligi.Al(merkez.z), olcek = Mathf.Max(0.01f, transform.lossyScale.y);
            for (int i = 0; i < _kose.Length; i++)
            {
                float z = m.MultiplyPoint3x4(new Vector3(_kose[i].x, 0f, _kose[i].z)).z;
                _kose[i].y = (ZeminYuksekligi.Al(z) - taban) / olcek;
            }
        }

        private static Color Saydam(Color c, float carpan)
        {
            c.a *= carpan;
            return c;
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}

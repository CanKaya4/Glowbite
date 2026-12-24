using System.Collections.Generic;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Pırpır'ın Orman bedeni: minik Pirinç Fener Ruhu. Koyu pirinç iki halka ve küçük kapak tek mesh'tir (tek çizim);
    /// altın çekirdek ve kuyruk <see cref="VurusIsiklari"/> mesh'indedir. Yer ve atış kuralı simülasyondadır, burada yalnız süzülür.
    /// </summary>
    [DefaultExecutionOrder(70)]
    [RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
    public sealed class FenerRuhuGorunumu : MonoBehaviour
    {
        [SerializeField] private Transform takip;
        [Tooltip("Ruhun yerini aldığı eski gövde")]
        [SerializeField] private Renderer eskiGovde;

        private const float Yaricap = 1.02f, Derinlik = 0.45f, Yukseklik = 1.78f, Yukselme = 0.52f, DonusHizi = 1.35f, Yetisme = 6.5f;
        private const int HalkaParca = 22, HalkaKenar = 4, IzBoyu = 20;
        private const float IzAraligi = 0.022f;

        private readonly Vector3[] _iz = new Vector3[IzBoyu];
        private readonly List<int> _halkaBas = new List<int>(3);
        private int _izBas, _izAdet;
        private Mesh _mesh;
        private MeshRenderer _cizer;
        private Vector3[] _taban, _tabanYon, _kose, _yon;
        private Vector3 _hiz, _tepme, _bakis = Vector3.forward;
        private float _aci, _izSayac, _cakma, _belirme = 1f, _hedefBelirme = 1f, _a1, _a2;
        private float _seviyeOlcek = 1f;
        private bool _suruBagi;
        private Vector3 _sag = Vector3.right, _ileri = Vector3.forward;
        private bool _yerlesti;

        public Vector3 Konum => transform.position;

        private void Awake()
        {
            _cizer = GetComponent<MeshRenderer>();
            if (eskiGovde != null) eskiGovde.enabled = false;
            MeshKur();
            // Oyun kamerasının dönüşü sabittir; bir kez okunur.
            Camera kamera = Camera.main;
            if (kamera == null) return;
            _sag = kamera.transform.right;
            _ileri = Vector3.Cross(_sag, Vector3.up);
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }

        public void SahadaAyarla(bool sahada, bool aninda)
        {
            _hedefBelirme = sahada ? 1f : 0f;
            if (aninda) _belirme = _hedefBelirme;
        }

        public void SeviyeAyarla(int seviye, bool suruBagi)
        {
            _seviyeOlcek = 1f + Mathf.Max(0, seviye - 1) * 0.14f + (suruBagi ? 0.10f : 0f);
            _suruBagi = suruBagi;
        }

        public void ParlaTepkisi()
        {
            _cakma = 1.25f;
        }

        /// <summary>Atış: ruh geri teper, çekirdek çakar.</summary>
        public void Ates(Vector3 hedef)
        {
            Vector3 yon = hedef - transform.position;
            if (yon.sqrMagnitude < 0.01f) return;
            _bakis = yon.normalized;
            _tepme = -_bakis * 2.6f;
            _cakma = 1f;
        }

        /// <summary><paramref name="agirlik"/>: simülasyonun verdiği dolanma noktasına ne kadar bağlı (0 omuz çevresi).</summary>
        public void Ilerlet(Vector3 dolanma, float agirlik)
        {
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            _belirme = Mathf.MoveTowards(_belirme, _hedefBelirme, Time.unscaledDeltaTime * 4f);
            bool gorunur = _belirme > 0.001f;
            if (_cizer.enabled != gorunur) _cizer.enabled = gorunur;
            if (takip == null) return;

            float az = OyuncuProfili.AzHareket ? 0.4f : 1f;
            _aci = Mathf.Repeat(_aci + DonusHizi * dt, Mathf.PI * 2f);
            float t = Time.time;
            // Yörünge kameranın sağına göre kurulur ve arkadan geçerken yükselir: geniş şapka ruhu hiç örtmez.
            float on = Mathf.Sin(_aci);
            Vector3 hedef = takip.position + _sag * (Mathf.Cos(_aci) * Yaricap) + _ileri * (on * Derinlik)
                + Vector3.up * (Yukseklik + Yukselme * on + (0.09f * Mathf.Sin(t * 2.7f) + 0.04f * Mathf.Sin(t * 5.3f)) * az);
            hedef = Vector3.Lerp(hedef, dolanma, agirlik);
            if (!_yerlesti || (hedef - transform.position).sqrMagnitude > 36f)
            {
                _yerlesti = true;
                transform.position = hedef;
                _hiz = Vector3.zero;
                _izAdet = 0;
            }
            _tepme *= Mathf.Exp(-13f * dt);
            transform.position = Vector3.SmoothDamp(transform.position, hedef, ref _hiz, 1f / Yetisme, 40f, Mathf.Max(dt, 0.0001f)) + _tepme * dt;
            _cakma = Mathf.MoveTowards(_cakma, 0f, dt * 6f);
            if (!gorunur) { _izAdet = 0; return; }

            _izSayac += dt;
            if (_izSayac >= IzAraligi || _izAdet == 0)
            {
                _izSayac = 0f;
                _izBas = (_izBas + 1) % IzBoyu;
                if (_izAdet < IzBoyu) _izAdet++;
            }
            _iz[_izBas] = transform.position;

            Vector3 yatay = _hiz;
            yatay.y = 0f;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(Mathf.Clamp(yatay.z * 5f, -22f, 22f), 0f, Mathf.Clamp(-yatay.x * 5f, -22f, 22f)), 1f - Mathf.Exp(-8f * dt));
            transform.localScale = Vector3.one * (_belirme * _seviyeOlcek * (1f + 0.22f * _cakma));
            float hizli = (1f + 3.5f * _cakma) * Mathf.Lerp(1f, 1.35f, Mathf.Clamp01((_seviyeOlcek - 1f) / 0.5f));
            _a1 += 150f * hizli * az * dt;
            _a2 -= 112f * hizli * az * dt;
            HalkaYaz(0, Quaternion.Euler(0f, _a1, 0f) * Quaternion.Euler(68f, 0f, 0f));
            HalkaYaz(1, Quaternion.Euler(0f, _a2, 24f) * Quaternion.Euler(0f, 0f, 74f));
            _mesh.SetVertices(_kose);
            _mesh.SetNormals(_yon);

            VurusIsiklari.Aktif?.FenerRuhu(transform.position, _iz, _izBas, _izAdet, _belirme * Mathf.Lerp(1f, 1.25f, Mathf.Clamp01((_seviyeOlcek - 1f) / 0.5f)), _cakma, _seviyeOlcek, _suruBagi);
        }

        private void HalkaYaz(int halka, Quaternion q)
        {
            for (int i = _halkaBas[halka]; i < _halkaBas[halka + 1]; i++)
            {
                _kose[i] = q * _taban[i];
                _yon[i] = q * _tabanYon[i];
            }
        }

        private void MeshKur()
        {
            var v = new List<Vector3>();
            var n = new List<Vector3>();
            var u = new List<int>();
            Halka(0.255f, 0.020f);
            Halka(0.200f, 0.017f);
            _halkaBas.Add(v.Count);
            // Fener kapağı ve tabanı: çekirdeği üstten ve alttan tutan iki küçük koni.
            Koni(0.105f, 0.125f, 0.215f);
            Koni(0.085f, -0.120f, -0.185f);
            _taban = v.ToArray();
            _tabanYon = n.ToArray();
            _kose = v.ToArray();
            _yon = n.ToArray();
            _mesh = new Mesh { name = "FenerRuhu" };
            _mesh.MarkDynamic();
            _mesh.SetVertices(_kose);
            _mesh.SetNormals(_yon);
            _mesh.uv = new Vector2[_kose.Length];
            _mesh.SetTriangles(u, 0);
            _mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 0.65f);
            GetComponent<MeshFilter>().sharedMesh = _mesh;

            void Halka(float r, float kalin)
            {
                int bas = v.Count;
                _halkaBas.Add(bas);
                for (int i = 0; i < HalkaParca; i++)
                {
                    float a = i * Mathf.PI * 2f / HalkaParca;
                    var dis = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                    for (int k = 0; k < HalkaKenar; k++)
                    {
                        float b = k * Mathf.PI * 2f / HalkaKenar;
                        Vector3 d = dis * Mathf.Cos(b) + Vector3.up * Mathf.Sin(b);
                        v.Add(dis * r + new Vector3(d.x * kalin, d.y * kalin * 1.9f, d.z * kalin));
                        n.Add(d);
                        int s = (i + 1) % HalkaParca, q = (k + 1) % HalkaKenar;
                        int a0 = bas + i * HalkaKenar + k, a1 = bas + i * HalkaKenar + q, b0 = bas + s * HalkaKenar + k, b1 = bas + s * HalkaKenar + q;
                        u.Add(a0); u.Add(a1); u.Add(b0); u.Add(b0); u.Add(a1); u.Add(b1);
                    }
                }
            }

            void Koni(float r, float taban, float tepe)
            {
                const int kenar = 7;
                for (int i = 0; i < kenar; i++)
                {
                    float a = i * Mathf.PI * 2f / kenar, b = (i + 1) * Mathf.PI * 2f / kenar;
                    var p = new Vector3(Mathf.Cos(a) * r, taban, Mathf.Sin(a) * r);
                    var q = new Vector3(Mathf.Cos(b) * r, taban, Mathf.Sin(b) * r);
                    var t = new Vector3(0f, tepe, 0f);
                    bool yukari = tepe > taban;
                    Vector3 yon = Vector3.Cross(t - p, q - p).normalized * (yukari ? 1f : -1f);
                    int c = v.Count;
                    v.Add(p); v.Add(t); v.Add(q);
                    n.Add(yon); n.Add(yon); n.Add(yon);
                    // Koninin iki yüzü de görünür: alttan bakınca boş durmaz.
                    u.Add(c); u.Add(c + 1); u.Add(c + 2); u.Add(c); u.Add(c + 2); u.Add(c + 1);
                }
            }
        }
    }
}

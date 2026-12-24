using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Sunum
{
    /// <summary>Havuzdaki böceklerin temas gölgelerini tek mesh'te çizer: böcek başına ayrı çizici kalmaz.</summary>
    public sealed class TemasGolgeleri : MonoBehaviour
    {
        private struct Leke { public Transform Yer; public Vector3[] Kose; public Vector2[] Uv; }

        private readonly List<Leke> _lekeler = new List<Leke>(96);
        private readonly List<Vector3> _kose = new List<Vector3>(512);
        private readonly List<Vector2> _uv = new List<Vector2>(512);
        private readonly List<int> _ucgen = new List<int>(768);
        private readonly Dictionary<Mesh, (Vector3[] kose, Vector2[] uv, int[] ucgen)> _kaynak = new Dictionary<Mesh, (Vector3[], Vector2[], int[])>();
        private int[] _yuz;
        private Mesh _mesh;
        private MeshRenderer _cizici;

        /// <summary>Gölge diskinin çizicisini kapatıp listeye alır; farklı mesh veya materyal kendi çizicisinde kalır.</summary>
        public void Ekle(MeshRenderer r)
        {
            if (r == null || !r.TryGetComponent(out MeshFilter f) || f.sharedMesh == null) return;
            if (!_kaynak.TryGetValue(f.sharedMesh, out var k))
            {
                if (_kaynak.Count > 0) return;
                _kaynak[f.sharedMesh] = k = (f.sharedMesh.vertices, f.sharedMesh.uv, f.sharedMesh.triangles);
                _yuz = k.ucgen;
            }
            if (_cizici == null)
            {
                _mesh = new Mesh { name = "TemasGolgeleri" };
                _mesh.MarkDynamic();
                gameObject.AddComponent<MeshFilter>().sharedMesh = _mesh;
                _cizici = gameObject.AddComponent<MeshRenderer>();
                _cizici.sharedMaterial = r.sharedMaterial;
                _cizici.shadowCastingMode = ShadowCastingMode.Off;
                _cizici.receiveShadows = false;
            }
            if (r.sharedMaterial != _cizici.sharedMaterial) return;
            r.enabled = false;
            _lekeler.Add(new Leke { Yer = r.transform, Kose = k.kose, Uv = k.uv });
        }

        private void LateUpdate()
        {
            if (_mesh == null) return;
            _kose.Clear();
            _uv.Clear();
            _ucgen.Clear();
            for (int i = 0; i < _lekeler.Count; i++)
            {
                Leke l = _lekeler[i];
                if (l.Yer == null || !l.Yer.gameObject.activeInHierarchy) continue;
                int n = _kose.Count;
                Matrix4x4 m = l.Yer.localToWorldMatrix;
                for (int k = 0; k < l.Kose.Length; k++) { _kose.Add(m.MultiplyPoint3x4(l.Kose[k])); _uv.Add(l.Uv[k]); }
                for (int k = 0; k < _yuz.Length; k++) _ucgen.Add(_yuz[k] + n);
            }
            _mesh.Clear();
            _mesh.SetVertices(_kose);
            _mesh.SetUVs(0, _uv);
            _mesh.SetTriangles(_ucgen, 0);
            _cizici.enabled = _kose.Count > 0;
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }
    }
}

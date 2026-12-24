using UnityEngine;
using UnityEngine.Rendering;

namespace Glowbite.Sunum
{
    /// <summary>XP kristali: yerde yaylanarak salınır, mıknatısa girince nane izi bırakarak Mira'ya akar.</summary>
    public sealed class XpKristalGorunumu : MonoBehaviour
    {
        private const float IzSuresi = 0.26f;
        private static readonly Vector3 GovdeOlcek = new Vector3(0.18f, 0.28f, 0.18f);
        private static readonly Color IzBas = new Color(1f, 1f, 1f, 0.95f);
        private static readonly Color IzSon = new Color(0.55f, 1f, 0.9f, 0f);
        private static Mesh _dortgen;

        private Transform _govde;
        private Transform _isilti;
        private TrailRenderer _iz;
        private float _faz;
        private float _donus;
        private float _akis;

        public static XpKristalGorunumu Olustur(Vector3 yer, Mesh elmas, Material govdeMat, Material isiltiMat, Material izMat)
        {
            var go = new GameObject("XP_Kristal");
            go.transform.position = yer;
            var k = go.AddComponent<XpKristalGorunumu>();
            k._faz = Random.Range(0f, Mathf.PI * 2f);
            k._donus = Random.Range(0f, 360f);

            k._govde = Parca("Govde", go.transform, elmas, govdeMat);
            k._govde.localScale = GovdeOlcek;
            if (isiltiMat != null)
            {
                k._isilti = Parca("Isilti", go.transform, Dortgen(), isiltiMat);
                k._isilti.localPosition = Vector3.up * 0.03f;
            }

            var izGo = new GameObject("Iz");
            izGo.transform.SetParent(go.transform, false);
            k._iz = izGo.AddComponent<TrailRenderer>();
            k._iz.sharedMaterial = izMat;
            k._iz.time = IzSuresi;
            k._iz.startWidth = 0.24f;
            k._iz.endWidth = 0f;
            k._iz.startColor = IzBas;
            k._iz.endColor = IzSon;
            k._iz.minVertexDistance = 0.12f;
            k._iz.numCapVertices = 2;
            k._iz.shadowCastingMode = ShadowCastingMode.Off;
            k._iz.receiveShadows = false;
            k._iz.emitting = false;
            k.Guncelle(yer, false, 0f);
            return k;
        }

        public void Guncelle(Vector3 yer, bool akiyor, float dt)
        {
            if (akiyor && _akis <= 0f) _iz.widthMultiplier = ZeminYuksekligi.Duz ? 0.24f : 0.08f;
            transform.position = yer;
            _akis = Mathf.MoveTowards(_akis, akiyor ? 1f : 0f, dt * 8f);
            float t = Time.time + _faz;
            float hareket = OyuncuProfili.AzHareket ? 0.4f : 1f;
            _donus = Mathf.Repeat(_donus + Mathf.Lerp(80f, 420f, _akis) * dt, 360f);

            float yukseklik = Mathf.Lerp(0.42f + Mathf.Sin(t * 2.6f) * 0.08f * hareket, 0.6f, _akis);
            float salinim = 13f * hareket * (1f - _akis);
            _govde.localPosition = new Vector3(0f, yukseklik, 0f);
            _govde.localRotation = Quaternion.Euler(Mathf.Sin(t * 1.9f) * salinim, _donus, Mathf.Cos(t * 1.5f) * salinim);
            _iz.transform.localPosition = _govde.localPosition;
            _iz.emitting = akiyor;
            if (_isilti != null) _isilti.localScale = Vector3.one * (0.95f + 0.1f * Mathf.Sin(t * 2.6f) * hareket);
        }

        /// <summary>Kristal kaybolur; izi kopup kendi süresinde söner.</summary>
        public void Topla()
        {
            if (_iz.positionCount > 1)
            {
                _iz.transform.SetParent(null, true);
                _iz.autodestruct = true;
                _iz.emitting = false;
                Destroy(_iz.gameObject, IzSuresi * 2f);
            }
            Destroy(gameObject);
        }

        private static Transform Parca(string ad, Transform ebeveyn, Mesh mesh, Material mat)
        {
            var go = new GameObject(ad, typeof(MeshFilter), typeof(MeshRenderer));
            go.transform.SetParent(ebeveyn, false);
            go.GetComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.GetComponent<MeshRenderer>();
            r.sharedMaterial = mat;
            r.shadowCastingMode = ShadowCastingMode.Off;
            r.receiveShadows = false;
            return go.transform;
        }

        // SoftDisc köşe rengini çarpar; beyaz verilmezse disk görünmez.
        private static Mesh Dortgen()
        {
            if (_dortgen != null) return _dortgen;
            _dortgen = new Mesh
            {
                name = "XP_Isilti",
                vertices = new[] { new Vector3(-0.5f, 0f, -0.5f), new Vector3(-0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, 0.5f), new Vector3(0.5f, 0f, -0.5f) },
                uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right },
                colors = new[] { Color.white, Color.white, Color.white, Color.white },
                triangles = new[] { 0, 1, 2, 0, 2, 3 }
            };
            return _dortgen;
        }
    }
}

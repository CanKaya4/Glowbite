using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Karanlık Güve'nin uçuşu: tek mesh'te hızlı kanat çırpma, süzülüş, gerilme ve dalış. Uyurken kanatlarını kapatıp alçalır.
    /// Kural içermez; yön, uyarı ve dalış simülasyondan gelir.
    /// </summary>
    public sealed class KaranlikGuveGorunumu : MonoBehaviour
    {
        [SerializeField] private MeshFilter govde;

        private const float Ucus = 1.05f, Gerilme = 0.45f, Dalis = 0.55f, Uyku = 0.12f, KokPayi = 0.09f;

        private Vector3[] _taban, _kose;
        private Mesh _mesh;
        private float _faz, _yukseklik = Ucus, _yunus, _yatis, _oncekiAci, _genlik = 1f, _kaldir, _hiz = 1f;
        private bool _geriliyor, _daliyor, _uyuyor, _yorgun;

        private void Awake()
        {
            _mesh = Instantiate(govde.sharedMesh);
            _mesh.MarkDynamic();
            _mesh.bounds = new Bounds(Vector3.zero, new Vector3(2.6f, 2.4f, 2f));
            govde.sharedMesh = _mesh;
            _taban = _mesh.vertices;
            _kose = new Vector3[_taban.Length];
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }

        /// <summary>Havuzdan çıktı: önceki güvenin pozu taşınmaz.</summary>
        public void Ac(DusmanVarligi d)
        {
            _faz = Mathf.Repeat(d.Id * 1.7f, Mathf.PI * 2f);
            _yatis = _yunus = 0f;
            _oncekiAci = transform.eulerAngles.y;
            Guncelle(d);
            _yukseklik = _uyuyor ? Uyku : Ucus;
            _kaldir = _uyuyor ? 1.25f : 0.12f;
            _genlik = _uyuyor ? 0.03f : 1f;
        }

        public void Guncelle(DusmanVarligi d)
        {
            _geriliyor = d.SaldiriHazirliyor;
            _daliyor = d.Hucumda;
            _uyuyor = d.Algi == DusmanAlgisi.Uyku;
            _yorgun = d.ToparlanmaKalan > 0f || d.SersemKalan > 0f;
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            float az = OyuncuProfili.AzHareket ? 0.6f : 1f, yumusak = 1f - Mathf.Exp(-11f * dt);
            float hedefYer = _uyuyor ? Uyku : _geriliyor ? Ucus + Gerilme : _daliyor ? Dalis : _yorgun ? 0.62f : Ucus;
            _yukseklik = Mathf.Lerp(_yukseklik, hedefYer, 1f - Mathf.Exp(-(_daliyor ? 20f : 5f) * dt));
            _hiz = Mathf.Lerp(_hiz, _uyuyor ? 0.08f : _geriliyor ? 1.7f : _yorgun ? 1.35f : 1f, yumusak);
            _genlik = Mathf.Lerp(_genlik, _uyuyor ? 0.03f : _geriliyor ? 0.28f : _daliyor ? 0.07f : 1f, yumusak);
            _kaldir = Mathf.Lerp(_kaldir, _uyuyor ? 1.25f : _geriliyor ? 0.85f : _daliyor ? -0.10f : 0.12f, yumusak);
            _faz = Mathf.Repeat(_faz + dt * 17f * _hiz, Mathf.PI * 2f);
            KanatYaz(_kaldir, 0.78f * _genlik * az, _daliyor ? 0.7f : 0f);

            float aci = transform.eulerAngles.y;
            _yatis = Mathf.Lerp(_yatis, Mathf.Clamp(-Mathf.DeltaAngle(_oncekiAci, aci) / dt / 7f, -30f, 30f) * az, 1f - Mathf.Exp(-6f * dt));
            _oncekiAci = aci;
            _yunus = Mathf.Lerp(_yunus, _uyuyor ? 0f : _geriliyor ? -30f : _daliyor ? 26f : 8f, yumusak);
            Transform g = govde.transform;
            g.localRotation = Quaternion.Euler(_yunus, 0f, _yatis);
            float salinim = _uyuyor ? 0f : 0.09f * az * Mathf.Sin(Time.time * 3.1f + _faz * 0.1f) - 0.05f * _genlik * Mathf.Sin(_faz);
            g.localPosition = Vector3.up * ((_yukseklik + salinim) / Mathf.Max(0.05f, transform.localScale.y));

            if (!_uyuyor) VurusIsiklari.Aktif?.GuveBenekleri(g.TransformPoint(Benek(1f)), g.TransformPoint(Benek(-1f)), _geriliyor || _daliyor);
        }

        private Vector3 Benek(float yan) => Bukul(new Vector3(yan * 0.52f, 0.05f, 0.10f), _kaldir, 0.78f * _genlik, _daliyor ? 0.7f : 0f);

        private Vector3 Bukul(Vector3 p, float kaldir, float genlik, float topla)
        {
            float kol = Mathf.Abs(p.x) - KokPayi;
            if (kol <= 0f) return p;
            float u = Mathf.Clamp01(kol / 0.9f), a = Mathf.Min(1.45f, kaldir + genlik * Mathf.Sin(_faz - u * 0.8f)) * Mathf.Lerp(0.75f, 1f, u);
            return new Vector3(Mathf.Sign(p.x) * (KokPayi + kol * Mathf.Cos(a) * (1f - 0.35f * topla)), p.y + kol * Mathf.Sin(a), p.z - kol * topla);
        }

        private void KanatYaz(float kaldir, float genlik, float topla)
        {
            for (int i = 0; i < _taban.Length; i++) _kose[i] = Bukul(_taban[i], kaldir, genlik, topla);
            _mesh.SetVertices(_kose);
            _mesh.RecalculateNormals();
        }
    }
}

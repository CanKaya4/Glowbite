using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Gece Avcısı'nın uçuşu: tek mesh'te kanat çırpma, dönüşe yatış, dalış öncesi yükselip gerilme ve karanlığa çekiliş.
    /// Gözleri ve kanat izi <see cref="VurusIsiklari"/> mesh'indedir. Kural içermez; yön, uyarı ve dalış simülasyondan gelir.
    /// </summary>
    public sealed class GeceAvcisiGorunumu : MonoBehaviour
    {
        [SerializeField] private MeshFilter govde;
        [Tooltip("Mesh'in ön ucundaki gözler (yerel)")]
        [SerializeField] private Vector3 gozYeri = new Vector3(0.12f, 0.16f, 0.72f);

        private const float Ucus = 1.25f, Gerilme = 0.75f, Dalis = 0.45f, KokPayi = 0.14f;
        private const float CekilisSuresi = 1.1f, IzAraligi = 0.06f;

        private Vector3[] _taban, _kose;
        private Mesh _mesh;
        private Dusman3DKontrolcu _k;
        private float _faz, _yukseklik = Ucus, _yatis, _yunus, _oncekiAci, _iz, _cekilis = -1f, _hiz = 1f, _genlik = 1f;
        private Vector3 _yon;
        private bool _geriliyor, _daliyor;

        private void Awake()
        {
            _k = GetComponent<Dusman3DKontrolcu>();
            _mesh = Instantiate(govde.sharedMesh);
            _mesh.MarkDynamic();
            // Çırpan kanat sınır kutusundan taşmaz.
            _mesh.bounds = new Bounds(Vector3.zero, new Vector3(4.4f, 3.6f, 3.4f));
            govde.sharedMesh = _mesh;
            _taban = _mesh.vertices;
            _kose = new Vector3[_taban.Length];
        }

        private void OnDestroy()
        {
            if (_mesh != null) Destroy(_mesh);
        }

        /// <summary>Karanlıktan süzülür: yüksekten ve küçük başlar.</summary>
        public void Belir()
        {
            _cekilis = -1f;
            _yukseklik = 4.2f;
            _yatis = _yunus = _iz = 0f;
            _geriliyor = _daliyor = false;
            _oncekiAci = transform.eulerAngles.y;
            govde.transform.localScale = Vector3.one * 0.35f;
        }

        public void Guncelle(DusmanVarligi d)
        {
            _geriliyor = d.SaldiriHazirliyor;
            _daliyor = d.Hucumda;
        }

        /// <summary>Hedefini kaybetti: geriye dönüp karanlığa yükselir, sonra havuza döner.</summary>
        public void Cekil(Vector3 oyuncudanUzaga)
        {
            _k.KosuBitti();
            _cekilis = 0f;
            _geriliyor = _daliyor = false;
            oyuncudanUzaga.y = 0f;
            _yon = oyuncudanUzaga.sqrMagnitude > 0.01f ? oyuncudanUzaga.normalized : -transform.forward;
            if (_k.temasGolgesi != null) _k.temasGolgesi.gameObject.SetActive(false);
        }

        private void LateUpdate()
        {
            float dt = Time.deltaTime;
            if (dt <= 0f) return;
            Transform g = govde.transform;
            float olcek = 1f;
            if (_cekilis >= 0f)
            {
                _cekilis += dt;
                float u = Mathf.Clamp01(_cekilis / CekilisSuresi);
                transform.position += _yon * ((3f + 11f * u) * dt);
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_yon), 1f - Mathf.Exp(-9f * dt));
                _yukseklik += (1.5f + 4.5f * u) * dt;
                olcek = 1f - u * u;
                if (u >= 1f)
                {
                    _cekilis = -1f;
                    _k.HavuzaDon();
                    return;
                }
            }
            else
            {
                float hedef = _geriliyor ? Ucus + Gerilme : _daliyor ? Dalis : Ucus;
                _yukseklik = Mathf.Lerp(_yukseklik, hedef, 1f - Mathf.Exp(-(_daliyor ? 22f : 4.5f) * dt));
            }

            // Gerilirken kanatlar açık ve titrek, dalışta geriye toplanmış, takipte derin ve ağır çırpar.
            float az = OyuncuProfili.AzHareket ? 0.6f : 1f;
            float yumusak = 1f - Mathf.Exp(-10f * dt);
            _hiz = Mathf.Lerp(_hiz, _geriliyor ? 1.9f : _cekilis >= 0f ? 1.5f : 1f, yumusak);
            _genlik = Mathf.Lerp(_genlik, _geriliyor ? 0.30f : _daliyor ? 0.06f : 1f, yumusak);
            _faz = Mathf.Repeat(_faz + dt * 8.4f * _hiz, Mathf.PI * 2f);
            float kaldir = _geriliyor ? 0.55f : _daliyor ? -0.35f : 0.10f;
            KanatYaz(kaldir, 0.62f * _genlik * az, _daliyor ? 0.55f : 0f);

            float aci = transform.eulerAngles.y;
            _yatis = Mathf.Lerp(_yatis, Mathf.Clamp(-Mathf.DeltaAngle(_oncekiAci, aci) / dt / 5f, -34f, 34f) * az, 1f - Mathf.Exp(-6f * dt));
            _oncekiAci = aci;
            _yunus = Mathf.Lerp(_yunus, _geriliyor ? -26f : _daliyor ? 20f : 7f, yumusak);
            g.localRotation = Quaternion.Euler(_yunus, 0f, _yatis);
            // Kanat aşağı vururken gövde yükselir.
            g.localPosition = Vector3.up * (_yukseklik - 0.10f * _genlik * az * Mathf.Sin(_faz));
            g.localScale = Vector3.Lerp(g.localScale, Vector3.one * olcek, _cekilis >= 0f ? 1f : 1f - Mathf.Exp(-6f * dt));

            VurusIsiklari isik = VurusIsiklari.Aktif;
            if (isik == null) return;
            float parlak = _geriliyor ? 1.7f : 1f;
            isik.AvciGozleri(g.TransformPoint(gozYeri), g.TransformPoint(new Vector3(-gozYeri.x, gozYeri.y, gozYeri.z)), parlak * olcek, _geriliyor || _daliyor);
            _iz += dt;
            if (_iz < IzAraligi) return;
            _iz = 0f;
            isik.AvciIzi(g.TransformPoint(new Vector3(1.6f, 0.1f, -0.3f)), g.TransformPoint(new Vector3(-1.6f, 0.1f, -0.3f)));
        }

        // Köşe, gövdeden uzaklığına göre omuz çevresinde döner; uç gecikmeli gelir, kanat bükülür.
        private void KanatYaz(float kaldir, float genlik, float topla)
        {
            for (int i = 0; i < _taban.Length; i++)
            {
                Vector3 p = _taban[i];
                float ax = Mathf.Abs(p.x), kol = ax - KokPayi;
                if (kol > 0f)
                {
                    float u = Mathf.Clamp01(kol / 1.7f), a = kaldir * u + genlik * Mathf.Sin(_faz - u * 1.15f);
                    float yan = Mathf.Sign(p.x);
                    p = new Vector3(yan * (KokPayi + kol * Mathf.Cos(a) * (1f - 0.42f * topla)), p.y + kol * Mathf.Sin(a), p.z - kol * topla);
                }
                _kose[i] = p;
            }
            _mesh.SetVertices(_kose);
            _mesh.RecalculateNormals();
        }
    }
}

using DG.Tweening;
using UnityEngine;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(Camera))]
    public sealed class AksiyonKamerasi3D : MonoBehaviour
    {
        [SerializeField] private Transform takipHedefi;
        [SerializeField] private bool ortografikKullan = true;
        [SerializeField] private float hedefYatayGenislik = 12.0f;
        [SerializeField] private float egimDerece = 55f;
        [SerializeField] private float mesafe = 22f;
        [SerializeField] private float odakZOfset = 1.2f;
        [SerializeField] private float takipYumusaklik = 7.5f;
        [SerializeField] private float fov = 44f;

        [Header("Zemin Sınırı")]
        [SerializeField] private bool sinirKisitla = true;
        [SerializeField] private Vector2 zeminMinXZ = new Vector2(-17.8f, -25.8f);
        [SerializeField] private Vector2 zeminMaxXZ = new Vector2(17.8f, 25.8f);
        [SerializeField] private float kenarGuvenlikPayi = 0.65f;

        private Camera _cam;
        private Vector3 _sarsintiOfset;
        private Vector3 _yumusakOdak;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            HedefeAnindaOdaklan();
        }

        private void LateUpdate()
        {
            if (takipHedefi != null)
            {
                Vector3 hedef = new Vector3(takipHedefi.position.x * 0.55f, 0.3f, takipHedefi.position.z * 0.55f + odakZOfset);
                hedef = OdakKisitla(hedef);
                _yumusakOdak = Vector3.Lerp(_yumusakOdak, hedef, 1f - Mathf.Exp(-takipYumusaklik * Time.deltaTime));
            }
            _yumusakOdak = OdakKisitla(_yumusakOdak);
            KonumUygula();
        }

        public void HedefeAnindaOdaklan()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            if (takipHedefi != null)
            {
                _yumusakOdak = new Vector3(takipHedefi.position.x * 0.55f, 0.3f, takipHedefi.position.z * 0.55f + odakZOfset);
            }
            else
            {
                _yumusakOdak = new Vector3(0f, 0.3f, odakZOfset);
            }
            _yumusakOdak = OdakKisitla(_yumusakOdak);
            KonumUygula();
        }

        private Vector3 OdakKisitla(Vector3 odak)
        {
            if (!sinirKisitla) return odak;
            if (_cam == null) _cam = GetComponent<Camera>();
            if (_cam == null || !ortografikKullan) return odak;

            float aspect = Mathf.Max(_cam.aspect, 0.35f);
            float orthoSize = hedefYatayGenislik / (2f * aspect);
            float yariGenislik = hedefYatayGenislik * 0.5f;
            float sinEgim = Mathf.Max(0.2f, Mathf.Sin(egimDerece * Mathf.Deg2Rad));
            float tanEgim = Mathf.Max(0.2f, Mathf.Tan(egimDerece * Mathf.Deg2Rad));
            float yariDerinlik = orthoSize / sinEgim;
            float zeminMerkezOfsetZ = odak.y / tanEgim;

            float minX = zeminMinXZ.x + yariGenislik + kenarGuvenlikPayi;
            float maxX = zeminMaxXZ.x - yariGenislik - kenarGuvenlikPayi;
            float minZ = zeminMinXZ.y + yariDerinlik + kenarGuvenlikPayi - zeminMerkezOfsetZ;
            float maxZ = zeminMaxXZ.y - yariDerinlik - kenarGuvenlikPayi - zeminMerkezOfsetZ;

            odak.x = minX <= maxX ? Mathf.Clamp(odak.x, minX, maxX) : (zeminMinXZ.x + zeminMaxXZ.x) * 0.5f;
            odak.z = minZ <= maxZ ? Mathf.Clamp(odak.z, minZ, maxZ) : (zeminMinXZ.y + zeminMaxXZ.y) * 0.5f - zeminMerkezOfsetZ;
            return odak;
        }

        public void KonumUygula()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            _cam.orthographic = ortografikKullan;
            if (ortografikKullan)
            {
                float aspect = Mathf.Max(_cam.aspect, 0.35f);
                _cam.orthographicSize = hedefYatayGenislik / (2f * aspect);
            }
            else
            {
                _cam.fieldOfView = fov;
            }

            _yumusakOdak = OdakKisitla(_yumusakOdak);
            Quaternion donus = Quaternion.Euler(egimDerece, 0f, 0f);
            transform.rotation = donus;
            transform.position = _yumusakOdak - donus * Vector3.forward * mesafe + _sarsintiOfset;
        }

        public void Sars(float siddet = 0.22f, float sure = 0.14f)
        {
            if (OyuncuProfili.AzHareket)
            {
                DOTween.Kill(this);
                _sarsintiOfset = Vector3.zero;
                return;
            }

            DOTween.Kill(this);
            DOTween.Shake(
                () => _sarsintiOfset,
                v => _sarsintiOfset = v,
                sure,
                siddet,
                18,
                90f,
                true).SetTarget(this).OnComplete(() => _sarsintiOfset = Vector3.zero);
        }
    }
}

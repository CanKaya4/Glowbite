using DG.Tweening;
using UnityEngine;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(Camera))]
    public sealed class AksiyonKamerasi3D : MonoBehaviour
    {
        [SerializeField] private Transform takipHedefi;
        [SerializeField] private float egimDerece = 50f;
        [SerializeField] private float mesafe = 17.5f;
        [SerializeField] private float takipYumusaklik = 7.5f;
        [SerializeField] private float fov = 44f;

        private Camera _cam;
        private Vector3 _sarsintiOfset;
        private Vector3 _yumusakOdak;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (takipHedefi != null) _yumusakOdak = new Vector3(takipHedefi.position.x, 0.3f, takipHedefi.position.z);
            KonumUygula();
        }

        private void LateUpdate()
        {
            if (takipHedefi != null)
            {
                Vector3 hedef = new Vector3(takipHedefi.position.x * 0.55f, 0.3f, takipHedefi.position.z * 0.55f);
                _yumusakOdak = Vector3.Lerp(_yumusakOdak, hedef, 1f - Mathf.Exp(-takipYumusaklik * Time.deltaTime));
            }
            KonumUygula();
        }

        public void KonumUygula()
        {
            if (_cam == null) _cam = GetComponent<Camera>();
            _cam.orthographic = false;
            _cam.fieldOfView = fov;
            Quaternion donus = Quaternion.Euler(egimDerece, 0f, 0f);
            transform.rotation = donus;
            transform.position = _yumusakOdak - donus * Vector3.forward * mesafe + _sarsintiOfset;
        }

        public void Sars(float siddet = 0.22f, float sure = 0.14f)
        {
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


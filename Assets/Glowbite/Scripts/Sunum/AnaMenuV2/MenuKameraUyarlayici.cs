using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// 9:16 referans oranını koruyarak uzun telefon ekranlarında (ör. 9:20) ortografik
    /// kameranın yatay kadrajını kesintisiz tutan hafif uyarlayıcı.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public sealed class MenuKameraUyarlayici : MonoBehaviour
    {
        [SerializeField] private float bazOrthoSize = 2.963f;
        [SerializeField] private float referansAspect = 9f / 16f;

        private Camera _kamera;
        private float _sonAspect = -1f;

        public float BazOrthoSize => bazOrthoSize;

        public void Ayarla(float orthoSize, float refAspect)
        {
            bazOrthoSize = orthoSize;
            referansAspect = refAspect;
            _sonAspect = -1f;
            Uygula();
        }

        private void Awake()
        {
            _kamera = GetComponent<Camera>();
            Uygula();
        }

        private void LateUpdate()
        {
            if (_kamera == null) return;
            float aspect = _kamera.aspect;
            if (Mathf.Abs(aspect - _sonAspect) > 0.001f)
            {
                Uygula();
            }
        }

        public void Uygula()
        {
            if (_kamera == null) _kamera = GetComponent<Camera>();
            if (_kamera == null || !_kamera.orthographic) return;

            float aspect = _kamera.aspect;
            if (aspect <= 0.01f) aspect = referansAspect;
            _sonAspect = aspect;

            if (aspect < referansAspect)
            {
                _kamera.orthographicSize = bazOrthoSize * (referansAspect / aspect);
            }
            else
            {
                _kamera.orthographicSize = bazOrthoSize;
            }
        }
    }
}

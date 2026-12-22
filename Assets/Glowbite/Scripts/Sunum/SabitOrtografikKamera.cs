using UnityEngine;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(Camera))]
    public sealed class SabitOrtografikKamera : MonoBehaviour
    {
        [SerializeField] private float hedefYatayGenislik = 12.6f;
        [SerializeField] private float minDikeyBoyut = 9.2f;
        [SerializeField] private Vector3 odakNoktasi = new Vector3(0f, 0.4f, 0.3f);
        [SerializeField] private float egimDerece = 50f;
        [SerializeField] private float mesafe = 22f;

        private Camera _kamera;
        private int _sonGenislik;
        private int _sonYukseklik;

        private void Awake()
        {
            _kamera = GetComponent<Camera>();
            Uygula();
        }

        private void LateUpdate()
        {
            if (Screen.width != _sonGenislik || Screen.height != _sonYukseklik)
            {
                Uygula();
            }
        }

        public void Uygula(float? zorunluAspect = null)
        {
            if (_kamera == null)
            {
                _kamera = GetComponent<Camera>();
            }

            _kamera.orthographic = true;

            float aspect = zorunluAspect.HasValue
                ? zorunluAspect.Value
                : (Screen.height > 0 ? Screen.width / (float)Screen.height : 9f / 16f);

            float yataydanBoyut = hedefYatayGenislik / (2f * Mathf.Max(aspect, 0.35f));
            _kamera.orthographicSize = Mathf.Max(minDikeyBoyut, yataydanBoyut);

            Quaternion donus = Quaternion.Euler(egimDerece, 0f, 0f);
            transform.rotation = donus;
            transform.position = odakNoktasi - donus * Vector3.forward * mesafe;

            _sonGenislik = Screen.width;
            _sonYukseklik = Screen.height;
        }
    }
}


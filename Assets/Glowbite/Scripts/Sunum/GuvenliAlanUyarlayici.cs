using UnityEngine;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class GuvenliAlanUyarlayici : MonoBehaviour
    {
        [SerializeField] private bool ozelGuvenliAlanKullan;
        [SerializeField] private Vector4 ozelLTRB;
        private int _ozelEkranGenislik;
        private int _ozelEkranYukseklik;

        private RectTransform _rect;
        private Rect _sonGuvenliAlan;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            Uygula();
        }

        private void Update()
        {
            if (ozelGuvenliAlanKullan)
            {
                return;
            }

            if (Screen.safeArea != _sonGuvenliAlan)
            {
                Uygula();
            }
        }

        public void OzelGuvenliAlanAyarla(bool aktif, float sol, float ust, float sag, float alt, int ekranGenislik, int ekranYukseklik)
        {
            ozelGuvenliAlanKullan = aktif;
            ozelLTRB = new Vector4(sol, ust, sag, alt);
            _ozelEkranGenislik = ekranGenislik;
            _ozelEkranYukseklik = ekranYukseklik;
            Uygula();
        }

        public void Uygula()
        {
            if (_rect == null)
            {
                _rect = GetComponent<RectTransform>();
            }

            if (ozelGuvenliAlanKullan && _ozelEkranGenislik > 0 && _ozelEkranYukseklik > 0)
            {
                float minX = Mathf.Clamp01(ozelLTRB.x / _ozelEkranGenislik);
                float maxX = Mathf.Clamp01(1f - ozelLTRB.z / _ozelEkranGenislik);
                float minY = Mathf.Clamp01(ozelLTRB.w / _ozelEkranYukseklik);
                float maxY = Mathf.Clamp01(1f - ozelLTRB.y / _ozelEkranYukseklik);
                _rect.anchorMin = new Vector2(minX, minY);
                _rect.anchorMax = new Vector2(maxX, maxY);
                _rect.offsetMin = Vector2.zero;
                _rect.offsetMax = Vector2.zero;
                return;
            }

            Rect guvenli = Screen.safeArea;
            _sonGuvenliAlan = guvenli;

            if (Screen.width <= 0 || Screen.height <= 0)
            {
                return;
            }

            Vector2 minAnchor = guvenli.position;
            Vector2 maxAnchor = guvenli.position + guvenli.size;
            minAnchor.x /= Screen.width;
            minAnchor.y /= Screen.height;
            maxAnchor.x /= Screen.width;
            maxAnchor.y /= Screen.height;

            _rect.anchorMin = minAnchor;
            _rect.anchorMax = maxAnchor;
            _rect.offsetMin = Vector2.zero;
            _rect.offsetMax = Vector2.zero;
        }
    }
}


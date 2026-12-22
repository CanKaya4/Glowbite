using UnityEngine;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class GuvenliAlanUyarlayici : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _sonGuvenliAlan;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
            Uygula();
        }

        private void Update()
        {
            if (Screen.safeArea != _sonGuvenliAlan)
            {
                Uygula();
            }
        }

        public void Uygula()
        {
            if (_rect == null)
            {
                _rect = GetComponent<RectTransform>();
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


using Glowbite.Simulasyon;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

namespace Glowbite.Sunum
{
    public sealed class TekParmakGirisKontrolcu : MonoBehaviour
    {
        [SerializeField] private Canvas parentCanvas;
        [SerializeField] private RectTransform analogHalka;
        [SerializeField] private RectTransform analogNokta;

        private readonly TekParmakNiyet _niyetMotoru = new TekParmakNiyet();
        private bool _fareBasili;
        private const int FareKimlik = -1;

        private void OnEnable()
        {
            EnhancedTouchSupport.Enable();
            if (analogHalka != null) analogHalka.gameObject.SetActive(false);
        }

        private void OnDisable()
        {
            _niyetMotoru.Iptal();
            _fareBasili = false;
            if (analogHalka != null) analogHalka.gameObject.SetActive(false);
        }

        public void Sifirla()
        {
            _niyetMotoru.Iptal();
            _fareBasili = false;
            if (analogHalka != null) analogHalka.gameObject.SetActive(false);
        }

        public HareketNiyeti OkuVeTuket()
        {
            float dpi = Screen.dpi > 0f ? Screen.dpi : 160f;
            float simdi = Time.unscaledTime;

            if (Touch.activeTouches.Count > 0)
            {
                for (int i = 0; i < Touch.activeTouches.Count; i++)
                {
                    Touch t = Touch.activeTouches[i];
                    SimVektor2 konum = new SimVektor2(t.screenPosition.x, t.screenPosition.y);

                    switch (t.phase)
                    {
                        case TouchPhase.Began:
                            if (!UiUzerinde(t.touchId))
                                _niyetMotoru.Basla(t.touchId, konum, simdi, dpi);
                            break;
                        case TouchPhase.Moved:
                        case TouchPhase.Stationary:
                            _niyetMotoru.Tasi(t.touchId, konum, dpi);
                            break;
                        case TouchPhase.Ended:
                        case TouchPhase.Canceled:
                            _niyetMotoru.Bitir(t.touchId, konum, simdi, dpi);
                            break;
                    }
                }
            }
            else if (Mouse.current != null)
            {
                Vector2 p = Mouse.current.position.ReadValue();
                SimVektor2 konum = new SimVektor2(p.x, p.y);

                if (Mouse.current.leftButton.wasPressedThisFrame && !UiUzerinde(-1))
                {
                    _fareBasili = true;
                    _niyetMotoru.Basla(FareKimlik, konum, simdi, dpi);
                }
                else if (_fareBasili && Mouse.current.leftButton.isPressed)
                {
                    _niyetMotoru.Tasi(FareKimlik, konum, dpi);
                }
                else if (_fareBasili && Mouse.current.leftButton.wasReleasedThisFrame)
                {
                    _niyetMotoru.Bitir(FareKimlik, konum, simdi, dpi);
                    _fareBasili = false;
                }
            }

            HareketNiyeti niyet = _niyetMotoru.NiyetiTuket();
            GorselGuncelle(niyet);
            return niyet;
        }

        private bool UiUzerinde(int pointerId)
        {
            if (EventSystem.current == null) return false;
            return pointerId < 0
                ? EventSystem.current.IsPointerOverGameObject()
                : EventSystem.current.IsPointerOverGameObject(pointerId);
        }

        private void GorselGuncelle(HareketNiyeti niyet)
        {
            if (analogHalka == null || analogNokta == null) return;

            if (!niyet.Surukleniyor)
            {
                if (analogHalka.gameObject.activeSelf) analogHalka.gameObject.SetActive(false);
                return;
            }

            if (!analogHalka.gameObject.activeSelf) analogHalka.gameObject.SetActive(true);

            RectTransform parentRect = analogHalka.parent as RectTransform;
            Camera uiCam = parentCanvas != null && parentCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? parentCanvas.worldCamera
                : null;

            if (parentRect != null && RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    parentRect,
                    new Vector2(niyet.MerkezPx.X, niyet.MerkezPx.Y),
                    uiCam,
                    out Vector2 localPos))
            {
                analogHalka.anchoredPosition = localPos;
            }

            float maxOffset = 58f;
            analogNokta.anchoredPosition = new Vector2(
                niyet.Yon.X * niyet.Buyukluk * maxOffset,
                niyet.Yon.Y * niyet.Buyukluk * maxOffset);
        }
    }
}


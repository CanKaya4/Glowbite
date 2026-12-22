using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
#endif

namespace PixeliusVita.AlienBugsFree.Demo
{
    public static class FreeBugInput
    {
#if ENABLE_INPUT_SYSTEM && !ENABLE_LEGACY_INPUT_MANAGER
        static Key Map(KeyCode k)
        {
            if (k >= KeyCode.A && k <= KeyCode.Z) return Key.A + (k - KeyCode.A);
            if (k >= KeyCode.Alpha1 && k <= KeyCode.Alpha9) return Key.Digit1 + (k - KeyCode.Alpha1);
            switch (k)
            {
                case KeyCode.Alpha0: return Key.Digit0;
                case KeyCode.UpArrow: return Key.UpArrow;
                case KeyCode.DownArrow: return Key.DownArrow;
                case KeyCode.LeftArrow: return Key.LeftArrow;
                case KeyCode.RightArrow: return Key.RightArrow;
                case KeyCode.Space: return Key.Space;
                case KeyCode.Escape: return Key.Escape;
                case KeyCode.Tab: return Key.Tab;
                case KeyCode.Return: return Key.Enter;
                case KeyCode.LeftShift: return Key.LeftShift;
                case KeyCode.RightShift: return Key.RightShift;
                case KeyCode.LeftControl: return Key.LeftCtrl;
                case KeyCode.RightControl: return Key.RightCtrl;
                default: return Key.None;
            }
        }

        public static bool Pressed(KeyCode k)
        {
            var kb = Keyboard.current; var key = Map(k);
            return kb != null && key != Key.None && kb[key].wasPressedThisFrame;
        }

        public static bool Held(KeyCode k)
        {
            var kb = Keyboard.current; var key = Map(k);
            return kb != null && key != Key.None && kb[key].isPressed;
        }

        public static bool SecondaryDown => Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;

        public static float ScrollY
        {
            get
            {
                var m = Mouse.current; if (m == null) return 0f;
                float y = m.scroll.ReadValue().y;
                return Mathf.Abs(y) > 10f ? y / 120f : y;
            }
        }

        public static int TouchCount => Touchscreen.current == null ? 0 : CountTouches();

        static int CountTouches()
        {
            int n = 0;
            foreach (var t in Touchscreen.current.touches) if (t.press.isPressed) n++;
            return n;
        }

        public static Vector2 TouchPosition(int index)
        {
            int n = 0;
            foreach (var t in Touchscreen.current.touches)
            {
                if (!t.press.isPressed) continue;
                if (n == index) return t.position.ReadValue();
                n++;
            }
            return Vector2.zero;
        }

        public static bool PointerDown => Mouse.current != null ? Mouse.current.leftButton.wasPressedThisFrame : Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame;
        public static bool PointerHeld => Mouse.current != null ? Mouse.current.leftButton.isPressed : Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed;
        public static bool PointerUp => Mouse.current != null ? Mouse.current.leftButton.wasReleasedThisFrame : Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasReleasedThisFrame;
        public static bool SecondaryHeld => Mouse.current != null && (Mouse.current.rightButton.isPressed || Mouse.current.middleButton.isPressed);
        public static Vector3 PointerPosition => Mouse.current != null ? (Vector3)Mouse.current.position.ReadValue() : Touchscreen.current != null ? (Vector3)Touchscreen.current.primaryTouch.position.ReadValue() : Vector3.zero;

        public static void SetupUIModule(GameObject go)
        {
            var old = go.GetComponent<StandaloneInputModule>();
            if (old != null) Object.DestroyImmediate(old);
            if (go.GetComponent<InputSystemUIInputModule>() == null) go.AddComponent<InputSystemUIInputModule>();
        }
#else
        public static bool Pressed(KeyCode k) => Input.GetKeyDown(k);
        public static bool Held(KeyCode k) => Input.GetKey(k);
        public static bool SecondaryDown => Input.GetMouseButtonDown(1);
        public static float ScrollY => Input.mouseScrollDelta.y;
        public static int TouchCount => Input.touchCount;
        public static Vector2 TouchPosition(int index) => index < Input.touchCount ? Input.GetTouch(index).position : Vector2.zero;
        public static bool PointerDown => Input.GetMouseButtonDown(0);
        public static bool PointerHeld => Input.GetMouseButton(0);
        public static bool PointerUp => Input.GetMouseButtonUp(0);
        public static bool SecondaryHeld => Input.GetMouseButton(1) || Input.GetMouseButton(2);
        public static Vector3 PointerPosition => Input.mousePosition;

        public static void SetupUIModule(GameObject go)
        {
            if (go.GetComponent<BaseInputModule>() == null) go.AddComponent<StandaloneInputModule>();
        }
#endif

        public static bool PointerOverUI()
        {
            var es = EventSystem.current;
            if (es == null) return false;
            if (es.IsPointerOverGameObject()) return true;
            if (TouchCount > 0)
            {
                for (int i = 0; i < 5; i++)
                    if (es.IsPointerOverGameObject(i)) return true;
            }
            return false;
        }
    }
}

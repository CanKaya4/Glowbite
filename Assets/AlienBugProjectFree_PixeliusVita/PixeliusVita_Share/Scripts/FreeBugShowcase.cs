using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PixeliusVita.AlienBugsFree.Demo
{
    public class FreeBugShowcase : MonoBehaviour
    {
        public Animator creature;
        public FreeBugOrbitCamera orbitCamera;
        public string creatureName = "Creature";
        public string tagline = "Alien Bugs  |  Free Creature";
        [TextArea] public string footer = "";
        public string idleState = "idle";
        public string walkState = "walk_normal";
        public float crossFade = 0.15f;
        public float pivotHeight = 0.35f;
        public Sprite panelSprite;
        public Sprite buttonSprite;
        public Sprite buttonActiveSprite;

        static readonly Color NameColor = new Color(0.96f, 0.91f, 0.79f);
        static readonly Color AccentColor = new Color(0.5f, 0.89f, 0.82f);
        static readonly Color MutedColor = new Color(0.8f, 0.78f, 0.88f, 0.9f);
        static readonly Color InkColor = new Color(0.16f, 0.1f, 0.06f);

        static readonly int WalkingId = Animator.StringToHash("Walking");
        bool walking;
        bool hasWalkingParam;
        Font font;
        Image idleButton, walkButton, orbitButton;

        void Start()
        {
            if (creature == null) { enabled = false; return; }
            creature.applyRootMotion = false;
            foreach (var p in creature.parameters)
                if (p.nameHash == WalkingId && p.type == AnimatorControllerParameterType.Bool) hasWalkingParam = true;
            creature.Play(idleState, 0, 0f);
            if (orbitCamera != null)
            {
                orbitCamera.pivot = creature.transform.position + Vector3.up * pivotHeight;
                orbitCamera.SnapNow();
            }
            BuildUI();
            Refresh();
        }

        void Update()
        {
            if (FreeBugInput.Pressed(KeyCode.Alpha1)) SetWalking(false);
            if (FreeBugInput.Pressed(KeyCode.Alpha2)) SetWalking(true);
            if (FreeBugInput.Pressed(KeyCode.O)) ToggleOrbit();

            if (orbitCamera != null) orbitCamera.pivot = creature.transform.position + Vector3.up * pivotHeight;
        }

        public void SetWalking(bool on)
        {
            if (walking == on) return;
            walking = on;
            if (hasWalkingParam) creature.SetBool(WalkingId, on);
            else creature.CrossFadeInFixedTime(on ? walkState : idleState, crossFade);
            Refresh();
        }

        public void ToggleOrbit()
        {
            if (orbitCamera == null) return;
            orbitCamera.autoOrbit = !orbitCamera.autoOrbit;
            Refresh();
        }

        void Refresh()
        {
            Mark(idleButton, !walking);
            Mark(walkButton, walking);
            Mark(orbitButton, orbitCamera != null && orbitCamera.autoOrbit);
        }

        void Mark(Image img, bool on)
        {
            if (img == null) return;
            if (buttonSprite != null) img.sprite = on && buttonActiveSprite != null ? buttonActiveSprite : buttonSprite;
            else img.color = on ? new Color(0.25f, 0.55f, 0.52f, 0.95f) : new Color(0.1f, 0.08f, 0.14f, 0.85f);
            var label = img.GetComponentInChildren<Text>();
            if (label != null) label.color = on && buttonActiveSprite != null ? InkColor : NameColor;
        }

        void BuildUI()
        {
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (EventSystem.current == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem));
                FreeBugInput.SetupUIModule(es);
            }

            var canvasGo = new GameObject("Showcase UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;
            Transform root = canvasGo.transform;

            var plate = Box(root, "Title", new Vector2(0f, 1f), new Vector2(40f, -40f), new Vector2(640f, 140f), panelSprite);
            Label(plate, creatureName, 46, NameColor, FontStyle.Bold, TextAnchor.UpperLeft, new Vector2(30f, -20f), new Vector2(590f, 60f));
            Label(plate, tagline, 22, AccentColor, FontStyle.Normal, TextAnchor.UpperLeft, new Vector2(32f, -84f), new Vector2(590f, 36f));

            idleButton = MakeButton(root, "IDLE", new Vector2(-230f, 40f), () => SetWalking(false));
            walkButton = MakeButton(root, "WALK", new Vector2(0f, 40f), () => SetWalking(true));
            orbitButton = MakeButton(root, "AUTO ORBIT", new Vector2(230f, 40f), ToggleOrbit);

            var hint = Rect(root, "Hint", new Vector2(0f, 0f), new Vector2(40f, 30f), new Vector2(560f, 60f));
            Text(hint, "Drag: orbit    Scroll: zoom\n1 / 2: idle / walk    O: auto orbit", 18, MutedColor, FontStyle.Normal, TextAnchor.LowerLeft);
            if (!string.IsNullOrEmpty(footer))
            {
                var foot = Rect(root, "Footer", new Vector2(1f, 0f), new Vector2(-40f, 30f), new Vector2(560f, 60f));
                Text(foot, footer, 18, MutedColor, FontStyle.Normal, TextAnchor.LowerRight);
            }
        }

        Image MakeButton(Transform parent, string caption, Vector2 pos, UnityAction onClick)
        {
            var rt = Box(parent, caption, new Vector2(0.5f, 0f), pos, new Vector2(200f, 64f), buttonSprite);
            var img = rt.GetComponent<Image>();
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            btn.onClick.AddListener(onClick);
            var label = Rect(rt, "Label", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(200f, 64f));
            Text(label, caption, 22, NameColor, FontStyle.Bold, TextAnchor.MiddleCenter);
            return img;
        }

        RectTransform Box(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size, Sprite sprite)
        {
            var rt = Rect(parent, name, anchor, pos, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.type = sprite != null && sprite.border != Vector4.zero ? Image.Type.Sliced : Image.Type.Simple;
            img.color = sprite != null ? Color.white : new Color(0.08f, 0.06f, 0.12f, 0.8f);
            return rt;
        }

        void Label(Transform parent, string value, int size, Color color, FontStyle style, TextAnchor align, Vector2 pos, Vector2 box)
        {
            var rt = Rect(parent, "Text", new Vector2(0f, 1f), pos, box);
            Text(rt, value, size, color, style, align);
        }

        void Text(RectTransform rt, string value, int size, Color color, FontStyle style, TextAnchor align)
        {
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.text = value;
            t.fontSize = size;
            t.fontStyle = style;
            t.color = color;
            t.alignment = align;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            var sh = rt.gameObject.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.6f);
            sh.effectDistance = new Vector2(1.5f, -1.5f);
        }

        static RectTransform Rect(Transform parent, string name, Vector2 anchor, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }
    }
}

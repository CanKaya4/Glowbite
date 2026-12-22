using UnityEngine;

namespace PixeliusVita.AlienBugsFree.Demo
{
    [RequireComponent(typeof(Camera))]
    public class FreeBugOrbitCamera : MonoBehaviour
    {
        public Vector3 pivot = new Vector3(0f, 0.6f, 0f);
        public float distance = 3.2f;
        public float minDistance = 1.2f;
        public float maxDistance = 9f;
        public float yaw = 205f;
        public float pitch = 18f;
        public float minPitch = -5f;
        public float maxPitch = 70f;
        public float dragSpeed = 0.25f;
        public float zoomSpeed = 0.6f;
        public float smoothing = 10f;
        public bool autoOrbit = false;
        public float autoOrbitSpeed = 12f;
        public Vector2 viewOffset = new Vector2(0f, 0f);

        Vector3 curPivot;
        float curDistance, curYaw, curPitch;
        bool dragging;
        Vector3 lastPointer;
        float lastPinch;

        void Start()
        {
            curPivot = pivot; curDistance = distance; curYaw = yaw; curPitch = pitch;
            Apply();
        }

        public void Frame(Bounds b, float padding = 1.15f)
        {
            pivot = new Vector3(b.center.x, b.center.y, b.center.z);
            var cam = GetComponent<Camera>();
            float radius = Mathf.Max(b.extents.magnitude, 0.25f);
            float fov = cam.fieldOfView * Mathf.Deg2Rad * 0.5f;
            float fit = radius * padding / Mathf.Sin(fov);
            distance = Mathf.Clamp(fit, minDistance, maxDistance);
        }

        void LateUpdate()
        {
            HandleInput();
            if (autoOrbit && !dragging) yaw += autoOrbitSpeed * Time.deltaTime;
            float k = 1f - Mathf.Exp(-smoothing * Time.deltaTime);
            curPivot = Vector3.Lerp(curPivot, pivot, k);
            curDistance = Mathf.Lerp(curDistance, distance, k);
            curYaw = Mathf.LerpAngle(curYaw, yaw, k);
            curPitch = Mathf.Lerp(curPitch, pitch, k);
            Apply();
        }

        void HandleInput()
        {
            if (FreeBugInput.TouchCount >= 2)
            {
                dragging = false;
                float d = Vector2.Distance(FreeBugInput.TouchPosition(0), FreeBugInput.TouchPosition(1));
                if (lastPinch > 0f) distance = Mathf.Clamp(distance * (lastPinch / Mathf.Max(d, 1f)), minDistance, maxDistance);
                lastPinch = d;
                return;
            }
            lastPinch = 0f;

            if (FreeBugInput.PointerDown && !FreeBugInput.PointerOverUI())
            {
                dragging = true;
                lastPointer = FreeBugInput.PointerPosition;
            }
            if (dragging && FreeBugInput.PointerHeld)
            {
                Vector3 p = FreeBugInput.PointerPosition;
                Vector3 delta = p - lastPointer;
                lastPointer = p;
                yaw += delta.x * dragSpeed;
                pitch = Mathf.Clamp(pitch - delta.y * dragSpeed, minPitch, maxPitch);
            }
            if (FreeBugInput.PointerUp) dragging = false;

            float scroll = FreeBugInput.ScrollY;
            if (Mathf.Abs(scroll) > 0.001f && !FreeBugInput.PointerOverUI())
                distance = Mathf.Clamp(distance * (1f - scroll * zoomSpeed * 0.1f), minDistance, maxDistance);
        }

        public bool IsDragging => dragging;

        void Apply()
        {
            Quaternion rot = Quaternion.Euler(curPitch, curYaw, 0f);
            Vector3 offset = rot * new Vector3(viewOffset.x, viewOffset.y, -curDistance);
            transform.position = curPivot + offset;
            transform.rotation = rot;
        }

        public void SnapNow()
        {
            curPivot = pivot; curDistance = distance; curYaw = yaw; curPitch = pitch;
            Apply();
        }
    }
}

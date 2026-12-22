using UnityEngine;

namespace PixeliusVita.AlienBugsFree.Demo
{
    public class FreeBugFloatBob : MonoBehaviour
    {
        public float amplitude = 0.08f;
        public float speed = 0.8f;
        public float spin = 10f;
        Vector3 start;
        float seed;

        void Awake()
        {
            start = transform.localPosition;
            seed = Random.value * 10f;
        }

        void Update()
        {
            transform.localPosition = start + Vector3.up * Mathf.Sin(Time.time * speed + seed) * amplitude;
            transform.Rotate(0f, spin * Time.deltaTime, 0f, Space.Self);
        }
    }
}

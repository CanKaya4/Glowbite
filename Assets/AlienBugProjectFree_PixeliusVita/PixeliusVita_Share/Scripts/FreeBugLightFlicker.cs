using UnityEngine;

namespace PixeliusVita.AlienBugsFree.Demo
{
    public class FreeBugLightFlicker : MonoBehaviour
    {
        public float baseIntensity = 2f;
        public float flicker = 0.35f;
        public float speed = 7f;
        public float rangeFlicker = 0.08f;
        Light lt;
        float seed, baseRange;

        void Awake()
        {
            lt = GetComponent<Light>();
            seed = Random.value * 100f;
            if (lt != null) baseRange = lt.range;
        }

        void Update()
        {
            if (lt == null) return;
            float t = Time.time * speed + seed;
            float n = Mathf.PerlinNoise(t, seed) * 2f - 1f;
            float n2 = Mathf.PerlinNoise(seed, t * 1.7f) * 2f - 1f;
            lt.intensity = baseIntensity * (1f + n * flicker);
            lt.range = baseRange * (1f + n2 * rangeFlicker);
        }
    }
}

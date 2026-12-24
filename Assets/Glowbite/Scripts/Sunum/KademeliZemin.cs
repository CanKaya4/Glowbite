using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>Sahnedeki merdivenin rampasını sunuma tanıtır. Kural ve çarpışma içermez.</summary>
    [DefaultExecutionOrder(-200)]
    public sealed class KademeliZemin : MonoBehaviour
    {
        [Tooltip("Rampanın başladığı ve bittiği dünya z'si")]
        [SerializeField] private float altZ = 2f;
        [SerializeField] private float ustZ = 5.25f;
        [SerializeField] private float yukseklik = 1.8f;
        [Tooltip("Rampanın iki ucundaki yuvarlatma (birim)")]
        [SerializeField] private float yumusak = 0.3f;

        [Tooltip("Karo üst yüzünün y=0'dan payı")]
        [SerializeField] private float taban = 0.05f;

        [Tooltip("0: düz rampa. Doluysa yükseklik basamakları yumuşakça izler")]
        [SerializeField] private int basamak = 8;
        [SerializeField, Range(0f, 1f)] private float basamakPay = 0.88f;

        private void Awake() => ZeminYuksekligi.RampaKur(altZ, ustZ, yukseklik, yumusak, taban, basamak, basamakPay);
        private void OnDestroy() => ZeminYuksekligi.Sifirla();
    }
}

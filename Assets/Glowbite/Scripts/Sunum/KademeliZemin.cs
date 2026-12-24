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

        [Tooltip("Daha kuzeydeki aynı boyda merdivenlerin başladığı dünya z'leri, güneyden kuzeye")]
        [SerializeField] private float[] ekAltZ = System.Array.Empty<float>();

        /// <summary>Kurucu, sahneyi aynı yükseklikle döşemek için düzenleme modunda da çağırır.</summary>
        public void Uygula()
        {
            ZeminYuksekligi.RampaKur(altZ, ustZ, yukseklik, yumusak, taban, basamak, basamakPay);
            foreach (float z in ekAltZ) ZeminYuksekligi.RampaEkle(z);
        }

        private void Awake() => Uygula();
        private void OnDestroy() => ZeminYuksekligi.Sifirla();
    }
}

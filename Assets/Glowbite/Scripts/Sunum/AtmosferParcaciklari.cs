using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Jeneratör çevresinde süzülen altın toz. Yalnız süstür: "Az hareket" ve düşük grafik ayarında seyrelir,
    /// uyarı ve hasar okumasını etkilemez.
    /// </summary>
    public sealed class AtmosferParcaciklari : MonoBehaviour
    {
        [SerializeField] private ParticleSystem[] polenler;

        private const float SeyrekPolen = 0.5f;

        private void OnEnable()
        {
            Ayarlar.Degisti += AyarUygula;
            AyarUygula();
        }

        private void OnDisable() => Ayarlar.Degisti -= AyarUygula;

        private void AyarUygula()
        {
            bool seyrek = OyuncuProfili.AzHareket || Ayarlar.Grafik == Ayarlar.GrafikDusuk;
            if (polenler == null) return;
            foreach (ParticleSystem p in polenler) YogunlukAyarla(p, seyrek ? SeyrekPolen : 1f);
        }

        // Taban sıklık kurulumla aynıdır: tavan sayı / en uzun ömür.
        private static void YogunlukAyarla(ParticleSystem p, float oran)
        {
            if (p == null) return;
            ParticleSystem.EmissionModule e = p.emission;
            e.rateOverTimeMultiplier = oran * p.main.maxParticles / p.main.startLifetime.constantMax;
        }
    }
}

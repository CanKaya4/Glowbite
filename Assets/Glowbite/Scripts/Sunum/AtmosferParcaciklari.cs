using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Kamerayı izleyen ince yağmur ve fener çevresindeki polen. Yalnız süstür: "Az hareket" ve düşük grafik
    /// ayarında seyrelir, uyarı ve hasar okumasını etkilemez.
    /// </summary>
    public sealed class AtmosferParcaciklari : MonoBehaviour
    {
        [SerializeField] private Transform kamera;
        [SerializeField] private ParticleSystem yagmur;
        [SerializeField] private ParticleSystem[] polenler;

        private const float SeyrekYagmur = 0.4f, SeyrekPolen = 0.5f;

        private void OnEnable()
        {
            Ayarlar.Degisti += AyarUygula;
            AyarUygula();
        }

        private void OnDisable() => Ayarlar.Degisti -= AyarUygula;

        private void AyarUygula()
        {
            bool seyrek = OyuncuProfili.AzHareket || Ayarlar.Grafik == Ayarlar.GrafikDusuk;
            YogunlukAyarla(yagmur, seyrek ? SeyrekYagmur : 1f);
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

        // Damlalar dünya uzayındadır: yayıcı kameranın baktığı zemin noktasına taşınır, düşen damla yerinde kalır.
        private void LateUpdate()
        {
            if (kamera == null || yagmur == null) return;
            Vector3 ileri = kamera.forward;
            if (ileri.y > -0.1f) return;
            Vector3 yer = kamera.position + ileri * (kamera.position.y / -ileri.y);
            yagmur.transform.SetPositionAndRotation(new Vector3(yer.x, yagmur.transform.position.y, yer.z),
                Quaternion.Euler(0f, kamera.eulerAngles.y, 0f));
        }
    }
}

using UnityEngine;

namespace Glowbite.Sunum
{
    public sealed class SeraSesKontrolcu : MonoBehaviour
    {
        [SerializeField] private AudioSource ortamKaynak;
        [SerializeField] private AudioSource efektKaynak;
        [SerializeField] private AudioClip yagmurOrtam;
        [SerializeField] private AudioClip igneAtis;
        [SerializeField] private AudioClip isabetKirilma;
        [SerializeField] private AudioClip pirincTik;

        private int _atisSayac;
        private static readonly float[] PitchSerisi = { 0.96f, 1.04f, 1.0f };

        private const float OrtamTabanSesi = 0.28f;

        private void OnEnable()
        {
            Ayarlar.Degisti += SesDuzeyiUygula;
            SesDuzeyiUygula();
        }

        private void OnDisable()
        {
            Ayarlar.Degisti -= SesDuzeyiUygula;
        }

        private void SesDuzeyiUygula()
        {
            if (ortamKaynak != null) ortamKaynak.volume = OrtamTabanSesi * Ayarlar.Muzik;
            if (efektKaynak != null) efektKaynak.volume = Ayarlar.Efekt;
        }

        private void Start()
        {
            if (ortamKaynak != null && yagmurOrtam != null)
            {
                ortamKaynak.clip = yagmurOrtam;
                ortamKaynak.loop = true;
                ortamKaynak.volume = OrtamTabanSesi * Ayarlar.Muzik;
                ortamKaynak.Play();
            }
        }

        public void AtesCal()
        {
            if (efektKaynak == null || igneAtis == null) return;
            efektKaynak.pitch = PitchSerisi[_atisSayac % PitchSerisi.Length];
            _atisSayac++;
            efektKaynak.PlayOneShot(igneAtis, 0.55f);
        }

        public void IsabetCal()
        {
            if (efektKaynak == null || isabetKirilma == null) return;
            efektKaynak.pitch = Random.Range(0.95f, 1.06f);
            efektKaynak.PlayOneShot(isabetKirilma, 0.72f);
        }

        public void UiTikCal()
        {
            if (efektKaynak == null || pirincTik == null) return;
            efektKaynak.pitch = 1f;
            efektKaynak.PlayOneShot(pirincTik, 0.45f);
        }
    }
}


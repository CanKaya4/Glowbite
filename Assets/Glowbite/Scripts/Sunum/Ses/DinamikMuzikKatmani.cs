using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// İki senkron döngülü müzik katmanı: sakin keşif ve kuşatma/yoğun dalga aksiyonu.
    /// Eşit güçlü (cos/sin) yumuşak crossfade kullanır; klip yoksa sessiz ve hatasız kalır.
    /// </summary>
    public sealed class DinamikMuzikKatmani
    {
        private AudioSource _kesif;
        private AudioSource _aksiyon;
        private float _tabanSes = 0.42f;
        private float _gecisSuresi = 1.6f;
        private float _yogunluk;
        private float _hedefYogunluk;
        private float _kisikCarpan = 1f;
        private float _hedefKisik = 1f;
        private bool _basladi;

        public float Yogunluk => _yogunluk;
        public bool Aktif => (_kesif != null && _kesif.clip != null) || (_aksiyon != null && _aksiyon.clip != null);
        public AudioClip KesifKlibi => _kesif != null ? _kesif.clip : null;
        public AudioClip AksiyonKlibi => _aksiyon != null ? _aksiyon.clip : null;

        public void Baslat(Transform ebeveyn, AudioClip kesif, AudioClip aksiyon, float tabanSes, float gecisSuresi)
        {
            _tabanSes = Mathf.Clamp01(tabanSes);
            _gecisSuresi = Mathf.Max(0.15f, gecisSuresi);
            if (kesif == null && aksiyon == null) return;

            if (kesif != null)
            {
                _kesif = KaynakKur(ebeveyn, "Muzik_Kesif", kesif);
            }
            if (aksiyon != null)
            {
                _aksiyon = KaynakKur(ebeveyn, "Muzik_Aksiyon", aksiyon);
            }

            double bas = AudioSettings.dspTime + 0.05;
            if (_kesif != null) _kesif.PlayScheduled(bas);
            if (_aksiyon != null) _aksiyon.PlayScheduled(bas);
            _basladi = true;
            SesDuzeyiUygula();
        }

        public void YogunlukAyarla(float hedef) => _hedefYogunluk = Mathf.Clamp01(hedef);

        public void KisikAyarla(bool kisik) => _hedefKisik = kisik ? 0.55f : 1f;

        public void Guncelle(float unscaledDt)
        {
            if (!_basladi || unscaledDt <= 0f) return;
            float hiz = unscaledDt / _gecisSuresi;
            float yeniYogunluk = Mathf.MoveTowards(_yogunluk, _hedefYogunluk, hiz);
            float yeniKisik = Mathf.MoveTowards(_kisikCarpan, _hedefKisik, unscaledDt * 3.5f);
            if (Mathf.Approximately(yeniYogunluk, _yogunluk) && Mathf.Approximately(yeniKisik, _kisikCarpan)) return;
            _yogunluk = yeniYogunluk;
            _kisikCarpan = yeniKisik;
            SesDuzeyiUygula();
        }

        public void SesDuzeyiUygula()
        {
            float ortak = _tabanSes * Ayarlar.Muzik * _kisikCarpan;
            bool ikisiVar = _kesif != null && _aksiyon != null;
            float aci = _yogunluk * (Mathf.PI * 0.5f);
            if (_kesif != null) _kesif.volume = ortak * (ikisiVar ? Mathf.Cos(aci) : 1f);
            if (_aksiyon != null) _aksiyon.volume = ortak * (ikisiVar ? Mathf.Sin(aci) : 1f);
        }

        public void Durdur()
        {
            if (_kesif != null) _kesif.Stop();
            if (_aksiyon != null) _aksiyon.Stop();
            _basladi = false;
        }

        private static AudioSource KaynakKur(Transform ebeveyn, string ad, AudioClip klip)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(ebeveyn, false);
            var src = go.AddComponent<AudioSource>();
            src.clip = klip;
            src.loop = true;
            src.playOnAwake = false;
            src.spatialBlend = 0f;
            src.volume = 0f;
            return src;
        }
    }
}

using System;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Cihaz tercihleri (PlayerPrefs). Yalnız sunumu etkiler; uyarı süresi ve oyun sonucu buradan okunmaz.
    /// </summary>
    public static class Ayarlar
    {
        public const int GrafikDusuk = 0;
        public const int GrafikOrta = 1;
        public const int GrafikYuksek = 2;

        private const string MuzikAnahtar = "gb.ayar.muzik";
        private const string EfektAnahtar = "gb.ayar.efekt";
        private const string TitresimAnahtar = "gb.ayar.titresim";
        private const string GrafikAnahtar = "gb.ayar.grafik";
        private const string AzHareketAnahtar = "gb.ayar.azhareket";

        private static UniversalRenderPipelineAsset _asil;
        private static UniversalRenderPipelineAsset _kopya;

        public static event Action Degisti;

        public static float Muzik { get; private set; } = 1f;
        public static float Efekt { get; private set; } = 1f;
        public static bool Titresim { get; private set; } = true;
        public static int Grafik { get; private set; } = GrafikYuksek;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void Yukle()
        {
            Muzik = Mathf.Clamp01(PlayerPrefs.GetFloat(MuzikAnahtar, 1f));
            Efekt = Mathf.Clamp01(PlayerPrefs.GetFloat(EfektAnahtar, 1f));
            Titresim = PlayerPrefs.GetInt(TitresimAnahtar, 1) == 1;
            Grafik = Mathf.Clamp(PlayerPrefs.GetInt(GrafikAnahtar, GrafikYuksek), GrafikDusuk, GrafikYuksek);
            OyuncuProfili.AzHareket = PlayerPrefs.GetInt(AzHareketAnahtar, 0) == 1;
            GrafikUygula();
        }

        public static void MuzikAyarla(float deger)
        {
            Muzik = Mathf.Clamp01(deger);
            PlayerPrefs.SetFloat(MuzikAnahtar, Muzik);
            Degisti?.Invoke();
        }

        public static void EfektAyarla(float deger)
        {
            Efekt = Mathf.Clamp01(deger);
            PlayerPrefs.SetFloat(EfektAnahtar, Efekt);
            Degisti?.Invoke();
        }

        public static void TitresimAyarla(bool acik)
        {
            Titresim = acik;
            PlayerPrefs.SetInt(TitresimAnahtar, acik ? 1 : 0);
            Kaydet();
            Degisti?.Invoke();
        }

        public static void AzHareketAyarla(bool acik)
        {
            OyuncuProfili.AzHareket = acik;
            PlayerPrefs.SetInt(AzHareketAnahtar, acik ? 1 : 0);
            Kaydet();
            Degisti?.Invoke();
        }

        public static void GrafikAyarla(int seviye)
        {
            Grafik = Mathf.Clamp(seviye, GrafikDusuk, GrafikYuksek);
            PlayerPrefs.SetInt(GrafikAnahtar, Grafik);
            Kaydet();
            GrafikUygula();
            Degisti?.Invoke();
        }

        public static void Kaydet() => PlayerPrefs.Save();

        /// <summary>Kısa titreşim; ayar kapalıysa hiçbir şey yapmaz.</summary>
        public static void Titret(int milisaniye = 40)
        {
            if (!Titresim) return;
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var oyuncu = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var etkinlik = oyuncu.GetStatic<AndroidJavaObject>("currentActivity");
                using var titretici = etkinlik.Call<AndroidJavaObject>("getSystemService", "vibrator");
                titretici.Call("vibrate", (long)milisaniye);
            }
            catch (Exception)
            {
                // Handheld.Vibrate aynı zamanda VIBRATE iznini manifeste ekletir.
                Handheld.Vibrate();
            }
#endif
        }

        private static void GrafikUygula()
        {
            Application.targetFrameRate = Grafik == GrafikDusuk ? 30 : 60;

            // Proje varlığını değiştirmemek için çalışma zamanı kopyası kullanılır.
            if (_kopya == null)
            {
                _asil = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
                if (_asil == null) return;
                if (Grafik == GrafikYuksek) return;
                _kopya = UnityEngine.Object.Instantiate(_asil);
                _kopya.name = _asil.name + " (Ayar)";
            }

            if (Grafik == GrafikYuksek)
            {
                QualitySettings.renderPipeline = _asil;
                return;
            }

            _kopya.renderScale = _asil.renderScale * (Grafik == GrafikOrta ? 0.85f : 0.7f);
            QualitySettings.renderPipeline = _kopya;
        }
    }
}

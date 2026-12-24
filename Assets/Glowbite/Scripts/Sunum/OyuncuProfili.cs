using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    public static class OyuncuProfili
    {
        /// <summary>Kalıcı kayıttaki silah; kilitli silah seçilemez.</summary>
        public static SilahTuru SeciliSilah
        {
            get => Kayit.SeciliSilah;
            set { if (Kayit.SilahSec(value)) Kaydet(); }
        }

        public static YanSilahTuru SeciliYanSilah
        {
            get => Kayit.SeciliYanSilah;
            set { if (Kayit.YanSilahSec(value)) Kaydet(); }
        }
        private const string KayitAnahtari = "glowbite.kalici";
        private static KaliciKayit _kayit;

        /// <summary>Kalıcı kayıt; değiştiren taraf Kaydet() çağırır.</summary>
        public static KaliciKayit Kayit => _kayit ?? (_kayit = Oku());

        // Tohum Yayı Atölye'den kalktı: eski kaydın seçimi aynı ailenin yeni sınıfına geçer.
        private static KaliciKayit Oku()
        {
            KaliciKayit k = KaliciKayit.Oku(PlayerPrefs.GetString(KayitAnahtari, ""));
            if (Siniflar.Bul(k.SeciliSilah) == null) k.SilahSec(SilahTuru.TohumAsasi);
            return k;
        }

        public static void Kaydet()
        {
            PlayerPrefs.SetString(KayitAnahtari, Kayit.Yaz());
            PlayerPrefs.Save();
        }

        public static int Polen { get => Kayit.Polen; set => Kayit.Polen = value; }
        public static int Seviye { get => Kayit.Seviye; set => Kayit.Seviye = value; }
        public static bool KazanilanCicek => Kayit.ZaferSayisi > 0;
        public static string OyuncuAdi = "Ali";
        /// <summary>Yalnız editör kanıt araçları yazar; arayüz bölümü Kayit.SeciliBolum üzerinden gösterir.</summary>
        public static int MevcutDalga = 1;
        public static bool AzHareket = false;
        public static bool SesAcik = true;
    }
}


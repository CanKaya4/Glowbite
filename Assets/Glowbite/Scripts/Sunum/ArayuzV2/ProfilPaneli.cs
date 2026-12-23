using System.Globalization;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>Profil sekmesi: kimlik, 2x2 ölçü ve ilerleme özeti. Yalnız KaliciKayit okur.</summary>
    internal static class ProfilPaneli
    {
        public static void Yenile(Transform panel)
        {
            if (panel == null || panel.Find("Kimlik") == null) return;
            KaliciKayit kayit = OyuncuProfili.Kayit;
            int seviye = Mathf.Max(1, kayit.Seviye);
            SilahTuru silah = OyuncuProfili.SeciliSilah;

            Yaz(panel, "Kimlik/SeviyeRozet/Sayi", seviye.ToString());
            Yaz(panel, "Kimlik/Unvan", $"Bahçıvan · Seviye {seviye}");
            Yaz(panel, "KutuPolen/Deger", Mathf.Max(0, kayit.Polen).ToString("N0", CultureInfo.GetCultureInfo("tr-TR")));
            Yaz(panel, "KutuRota/Deger", kayit.SeciliBolum.Ad);
            Yaz(panel, "KutuSilah/Deger", silah == SilahTuru.KokCekici ? "Kök Çekici" : silah == SilahTuru.TohumYayi ? "Tohum Yayı" : "İğne Tüfeği");
            Yaz(panel, "KutuCicek/Deger", OyuncuProfili.KazanilanCicek ? "Kazanıldı" : "Kilitli");
            panel.Find("KutuSilah/IkonCekic").gameObject.SetActive(silah == SilahTuru.KokCekici);
            panel.Find("KutuSilah/IkonIgne").gameObject.SetActive(silah == SilahTuru.IgneTufegi);
            Transform yayIkonu = panel.Find("KutuSilah/IkonYay");
            if (yayIkonu != null) yayIkonu.gameObject.SetActive(silah == SilahTuru.TohumYayi);

            int acik = 0;
            foreach (BolumTanimi b in Bolumler.Tumu)
                if (kayit.BolumAcikMi(b.Id)) acik++;
            int yukseltme = 0;
            for (int i = 0; i < 3; i++) yukseltme += kayit.YukseltmeSeviyesi((YukseltmeTuru)i);
            int azami = 3 * KaliciKurallar.AzamiSeviye;

            Yaz(panel, "Ilerleme/BolumDeger", $"{acik}/{Bolumler.Tumu.Length}");
            Yaz(panel, "Ilerleme/AtolyeDeger", $"{yukseltme}/{azami}");
            Yaz(panel, "Ilerleme/ZaferDeger", $"{kayit.ZaferSayisi} zafer · en iyi dalga {kayit.EnIyiDalga}");
            Doldur(panel, "Ilerleme/BolumDolgu", (float)acik / Bolumler.Tumu.Length);
            Doldur(panel, "Ilerleme/AtolyeDolgu", (float)yukseltme / azami);
        }

        private static void Yaz(Transform panel, string yol, string metin)
        {
            panel.Find(yol).GetComponent<TMP_Text>().text = metin;
        }

        private static void Doldur(Transform panel, string yol, float oran)
        {
            panel.Find(yol).GetComponent<Image>().fillAmount = oran;
        }
    }
}

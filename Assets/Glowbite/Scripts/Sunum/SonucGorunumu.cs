using System;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>Zafer / Düştü ekranını doldurur. Ödül hesabı simülasyondan gelir; burada yalnız gösterilir.</summary>
    public sealed class SonucGorunumu : MonoBehaviour
    {
        private static readonly Color ZaferRengi = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color YenilgiRengi = new Color32(0xF3, 0x80, 0x5E, 0xFF);

        [SerializeField] private TMP_Text baslik;
        [SerializeField] private TMP_Text altBilgi;
        [SerializeField] private TMP_Text dalga;
        [SerializeField] private TMP_Text dusman;
        [SerializeField] private TMP_Text jenerator;
        [SerializeField] private TMP_Text zafer;
        [SerializeField] private TMP_Text sera;
        [SerializeField] private GameObject seraSatir;
        [SerializeField] private TMP_Text toplam;
        [SerializeField] private TMP_Text cuzdan;
        [SerializeField] private GameObject yeniBolumRozet;
        [SerializeField] private TMP_Text yeniBolumYazi;
        [SerializeField] private ModernButonEfekti kayitButon;
        [SerializeField] private TMP_Text kayitYazi;
        [SerializeField] private TMP_Text tekrarYazi;

        /// <summary>Yenilgide "kayıttan devam" seçildi.</summary>
        public event Action KayittanDevamTiklandi;

        private void Awake()
        {
            if (kayitButon != null) kayitButon.Tiklandi += () => KayittanDevamTiklandi?.Invoke();
        }

        /// <param name="kayitDalgasi">Devam edilebilecek dalga; kayıt yoksa 0.</param>
        public void Goster(bool kazandi, KosuOdulu odul, string kosuBilgisi, int cuzdandakiPolen, string acilanBolum, int kayitDalgasi = 0)
        {
            bool devam = !kazandi && kayitDalgasi > 0;
            if (kayitButon != null) kayitButon.gameObject.SetActive(devam);
            if (kayitYazi != null) kayitYazi.text = $"{kayitDalgasi}. DALGADAN DEVAM";
            if (tekrarYazi != null) tekrarYazi.text = devam ? "YENİ KOŞU" : "TEKRAR OYNA";
            baslik.text = kazandi ? "ZAFER!" : "DÜŞTÜ";
            baslik.color = kazandi ? ZaferRengi : YenilgiRengi;
            altBilgi.text = kosuBilgisi;
            dalga.text = $"+{odul.Dalga}";
            dusman.text = $"+{odul.Dusman}";
            jenerator.text = $"+{odul.Jenerator}";
            zafer.text = $"+{odul.Zafer + odul.BolumEki}";
            sera.text = $"+{odul.SeraEki}";
            seraSatir.SetActive(odul.SeraEki > 0);
            toplam.text = $"+{odul.Toplam} Polen";
            cuzdan.text = $"Cüzdanda {cuzdandakiPolen} Polen";

            bool acildi = kazandi && !string.IsNullOrEmpty(acilanBolum);
            yeniBolumRozet.SetActive(acildi);
            if (acildi) yeniBolumYazi.text = $"Yeni bölüm açıldı: {acilanBolum}";
        }
    }
}

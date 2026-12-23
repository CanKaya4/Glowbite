using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Glowbite.Sunum
{
    public sealed class AnaMenu3DKontrolcu : MonoBehaviour
    {
        [SerializeField] private Mira3DKontrolcu miraVitrin;
        [SerializeField] private GameObject kazanilanCicekObjesi;
        [SerializeField] private TMP_Text polenYazi;
        [SerializeField] private TMP_Text seviyeYazi;
        [SerializeField] private ModernButonEfekti oynaButon;
        [SerializeField] private ModernButonEfekti sekmeSera;
        [SerializeField] private ModernButonEfekti sekmeYolculuk;
        [SerializeField] private ModernButonEfekti sekmeAtolye;
        [SerializeField] private ModernButonEfekti sekmeKlan;

        [SerializeField] private GameObject atolyePanel;
        [SerializeField] private ModernButonEfekti silahTufekButon;
        [SerializeField] private ModernButonEfekti silahCekicButon;
        [SerializeField] private TMP_Text seciliSilahYazi;

        [SerializeField] private GameObject bilgiPanel;
        [SerializeField] private TMP_Text bilgiBaslik;
        [SerializeField] private TMP_Text bilgiIcerik;
        [SerializeField] private ModernButonEfekti bilgiKapat;
        [SerializeField] private SeraSesKontrolcu sesKontrolcu;

        private void Start()
        {
            if (polenYazi != null) polenYazi.text = OyuncuProfili.Polen.ToString();
            if (seviyeYazi != null) seviyeYazi.text = $"Sv. {OyuncuProfili.Seviye}";
            if (miraVitrin != null) miraVitrin.SilahDegistir(OyuncuProfili.SeciliSilah, false);
            if (kazanilanCicekObjesi != null) kazanilanCicekObjesi.SetActive(OyuncuProfili.KazanilanCicek);
            SilahMetniniGuncelle();

            Bagla(oynaButon, () => SceneManager.LoadScene(OyuncuProfili.Kayit.SeciliBolum.SahneAdi));
            Bagla(sekmeYolculuk, PanelleriKapat);
            Bagla(sekmeSera, () =>
            {
                if (atolyePanel != null) atolyePanel.SetActive(false);
                if (kazanilanCicekObjesi != null) kazanilanCicekObjesi.SetActive(true);
                BilgiAc("Sera • Sığınak", OyuncuProfili.KazanilanCicek
                    ? "Altın Sera çiçeğin açtı! Yeni tohumlar seni bekliyor."
                    : "5. dalgayı (Tokmak Boss) yenerek ilk altın çiçeğini kazan!");
            });
            Bagla(sekmeAtolye, () =>
            {
                if (bilgiPanel != null) bilgiPanel.SetActive(false);
                if (atolyePanel != null)
                {
                    atolyePanel.SetActive(true);
                    atolyePanel.transform.localScale = Vector3.one * 0.85f;
                    atolyePanel.transform.DOScale(1f, 0.22f).SetEase(Ease.OutBack);
                }
            });
            Bagla(sekmeKlan, () =>
            {
                if (atolyePanel != null) atolyePanel.SetActive(false);
                BilgiAc("Klan • Büyük İstila", "100 TP bütçeli Kök Muhafızı\nve haftalık Büyük İstila yakında açılıyor.");
            });
            Bagla(silahTufekButon, () => SilahSec(SilahTuru.IgneTufegi));
            Bagla(silahCekicButon, () => SilahSec(SilahTuru.KokCekici));
            Bagla(bilgiKapat, PanelleriKapat);

            PanelleriKapat();
        }

        private void Bagla(ModernButonEfekti btn, System.Action aksiyon)
        {
            if (btn == null) return;
            btn.Tiklandi += aksiyon;
            if (sesKontrolcu != null) btn.SesIstegi += sesKontrolcu.UiTikCal;
        }

        private void SilahSec(SilahTuru tur)
        {
            OyuncuProfili.SeciliSilah = tur;
            if (miraVitrin != null) miraVitrin.SilahDegistir(OyuncuProfili.SeciliSilah, true);
            SilahMetniniGuncelle();
        }

        private void SilahMetniniGuncelle()
        {
            if (seciliSilahYazi == null) return;
            SilahTuru silah = OyuncuProfili.SeciliSilah;
            seciliSilahYazi.text = silah == SilahTuru.IgneTufegi
                ? "Seçili: İğne Tüfeği"
                : silah == SilahTuru.TohumYayi ? "Seçili: Tohum Yayı" : "Seçili: Kök Çekici";
        }

        private void BilgiAc(string baslik, string icerik)
        {
            if (bilgiBaslik != null) bilgiBaslik.text = baslik;
            if (bilgiIcerik != null) bilgiIcerik.text = icerik;
            if (bilgiPanel != null)
            {
                bilgiPanel.SetActive(true);
                bilgiPanel.transform.localScale = Vector3.one * 0.85f;
                bilgiPanel.transform.DOScale(1f, 0.22f).SetEase(Ease.OutBack);
            }
        }

        private void PanelleriKapat()
        {
            if (atolyePanel != null) atolyePanel.SetActive(false);
            if (bilgiPanel != null) bilgiPanel.SetActive(false);
        }
    }
}


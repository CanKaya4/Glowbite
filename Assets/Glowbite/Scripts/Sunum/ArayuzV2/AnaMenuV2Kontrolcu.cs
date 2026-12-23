using System;
using System.Collections.Generic;
using System.Globalization;
using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    [DisallowMultipleComponent]
    public sealed class AnaMenuV2Kontrolcu : MonoBehaviour
    {
        public const float PanelGecisSuresiSn = 0.22f;
        public const int OynaSekmeIndeks = 2;

        private static readonly CultureInfo TrKultur = CultureInfo.GetCultureInfo("tr-TR");
        private static readonly Color SeciliCerceve = new Color(0.9882353f, 0.7215686f, 0.1764706f, 1f); // #FCB82D
        private static readonly Color PasifCerceve = new Color(0.1803922f, 0.3019608f, 0.3529412f, 1f); // #2E4D5A
        private static readonly Color AcikAnahtar = new Color(0.4039216f, 0.8980392f, 0.7843137f, 1f);   // #67E5C8
        private static readonly Color KapaliAnahtar = new Color(0.1803922f, 0.3019608f, 0.3529412f, 1f); // #2E4D5A

        [Header("Temel Referanslar")]
        [SerializeField] private Canvas anaCanvas;
        [SerializeField] private Camera uiKamera;
        [SerializeField] private SeraSesKontrolcu sesKontrolcu;
        [SerializeField] private GameObject arayuzKok;

        [Header("Hesap Şeridi")]
        [SerializeField] private Image avatarGorsel;
        [SerializeField] private TextMeshProUGUI seviyeMetin;
        [SerializeField] private TextMeshProUGUI oyuncuAdiMetin;
        [SerializeField] private RectTransform oyuncuAdiRect;
        [SerializeField] private RectTransform polenKapsulRect;
        [SerializeField] private TextMeshProUGUI polenMetin;
        [SerializeField] private Button ayarlarButon;
        [SerializeField] private RectTransform ayarlarButonRect;

        [Header("Konum ve Bilet")]
        [SerializeField] private TextMeshProUGUI konumMetin;
        [SerializeField] private BiletButonKontrolcu biletButon;
        [SerializeField] private RectTransform biletRect;

        [Header("Alt Sekmeler (nav0..nav4)")]
        [SerializeField] private SekmeButonKontrolcu[] sekmeler = new SekmeButonKontrolcu[5];

        [Header("Çekmeceler")]
        [SerializeField] private GameObject cekmecePerde;
        [SerializeField] private Button cekmecePerdeButon;
        [SerializeField] private RectTransform cekmeceKok;
        [SerializeField] private CanvasGroup cekmeceGrup;
        [SerializeField] private GameObject seraPanel;
        [SerializeField] private GameObject atolyePanel;
        [SerializeField] private GameObject istasyonPanel;
        [SerializeField] private GameObject profilPanel;
        [SerializeField] private GameObject ayarlarPanel;

        [Header("Atölye Silah Seçimi")]
        [SerializeField] private Button igneTufegiButon;
        [SerializeField] private Image igneTufegiZemin;
        [SerializeField] private Button kokCekiciButon;
        [SerializeField] private Image kokCekiciZemin;
        [SerializeField] private TextMeshProUGUI atolyeDurumMetin;

        [Header("Profil & Ayarlar İçeriği")]
        [SerializeField] private TextMeshProUGUI profilAdMetin;
        [SerializeField] private TextMeshProUGUI profilOzetMetin;
        [SerializeField] private Button azHareketButon;
        [SerializeField] private Image azHareketZemin;
        [SerializeField] private TextMeshProUGUI azHareketEtiket;
        [SerializeField] private Button sesAcikButon;
        [SerializeField] private Image sesAcikZemin;
        [SerializeField] private TextMeshProUGUI sesAcikEtiket;
        [SerializeField] private Button cekmeceKapatButon;

        private int _aktifSekme = OynaSekmeIndeks;
        private bool _ayarlarAcik;
        private Tween _cekmeceTween;

        public event Action<bool> AzHareketDegisti;

        public bool TestKipi { get; set; }
        public int GecisSayisi { get; private set; }
        public int AktifSekmeIndeks => _aktifSekme;
        public bool CekmecePerdeAktifMi => cekmecePerde != null && cekmecePerde.activeSelf;

        public RectTransform OyuncuAdiRect => oyuncuAdiRect;
        public RectTransform PolenKapsulRect => polenKapsulRect;
        public BiletButonKontrolcu BiletButon => biletButon;
        public Image AvatarGorsel => avatarGorsel;

        public void TemelBagla(Canvas canvas, Camera kamera, SeraSesKontrolcu ses, GameObject kok)
        {
            anaCanvas = canvas;
            uiKamera = kamera;
            sesKontrolcu = ses;
            arayuzKok = kok;
        }

        public void HesapBagla(
            Image avatar,
            TextMeshProUGUI seviye,
            TextMeshProUGUI ad,
            RectTransform adRect,
            RectTransform polenKapsul,
            TextMeshProUGUI polen,
            Button ayarlar,
            RectTransform ayarlarRect)
        {
            avatarGorsel = avatar;
            seviyeMetin = seviye;
            oyuncuAdiMetin = ad;
            oyuncuAdiRect = adRect;
            polenKapsulRect = polenKapsul;
            polenMetin = polen;
            ayarlarButon = ayarlar;
            ayarlarButonRect = ayarlarRect;
        }

        public void BiletVeSekmeBagla(
            TextMeshProUGUI konum,
            BiletButonKontrolcu bilet,
            RectTransform biletDisRect,
            SekmeButonKontrolcu[] navSekmeler)
        {
            konumMetin = konum;
            biletButon = bilet;
            biletRect = biletDisRect;
            sekmeler = navSekmeler;
        }

        public void CekmecePerdeBagla(GameObject perde, Button perdeButon)
        {
            cekmecePerde = perde;
            cekmecePerdeButon = perdeButon;
        }

        public void PerdeTikla()
        {
            SesCal();
            SekmeSec(OynaSekmeIndeks, false);
        }

        public void CekmeceBagla(
            RectTransform kok,
            CanvasGroup grup,
            GameObject sera,
            GameObject atolye,
            GameObject istasyon,
            GameObject profil,
            GameObject ayarlar,
            Button kapat)
        {
            cekmeceKok = kok;
            cekmeceGrup = grup;
            seraPanel = sera;
            atolyePanel = atolye;
            istasyonPanel = istasyon;
            profilPanel = profil;
            ayarlarPanel = ayarlar;
            cekmeceKapatButon = kapat;
        }

        public void AtolyeBagla(
            Button igneBtn,
            Image igneZemin,
            Button cekicBtn,
            Image cekicZemin,
            TextMeshProUGUI durum)
        {
            igneTufegiButon = igneBtn;
            igneTufegiZemin = igneZemin;
            kokCekiciButon = cekicBtn;
            kokCekiciZemin = cekicZemin;
            atolyeDurumMetin = durum;
        }

        public void ProfilAyarlarBagla(
            TextMeshProUGUI profilAd,
            TextMeshProUGUI profilOzet,
            Button azHareketBtn,
            Image azHareketBg,
            TextMeshProUGUI azHareketLbl,
            Button sesBtn,
            Image sesBg,
            TextMeshProUGUI sesLbl)
        {
            profilAdMetin = profilAd;
            profilOzetMetin = profilOzet;
            azHareketButon = azHareketBtn;
            azHareketZemin = azHareketBg;
            azHareketEtiket = azHareketLbl;
            sesAcikButon = sesBtn;
            sesAcikZemin = sesBg;
            sesAcikEtiket = sesLbl;
        }

        private void Awake()
        {
            OlaylariBagla();
            ProfiliYenile();
            SekmeSec(OynaSekmeIndeks, true);
        }

        private void OnEnable()
        {
            if (biletButon != null)
            {
                biletButon.KilidiSifirla();
            }
            ProfiliYenile();
        }

        private void OnDisable()
        {
            _cekmeceTween?.Kill();
            _cekmeceTween = null;
        }

        private void OnDestroy()
        {
            _cekmeceTween?.Kill();
            OlaylariCoz();
        }

        public void AvatarBagla(Sprite sp)
        {
            if (avatarGorsel != null && sp != null)
            {
                avatarGorsel.sprite = sp;
                avatarGorsel.color = Color.white;
            }
        }

        public void KatmanArayuzAyarla(bool acik)
        {
            if (arayuzKok != null)
            {
                arayuzKok.SetActive(acik);
            }
            else if (anaCanvas != null)
            {
                anaCanvas.gameObject.SetActive(acik);
            }
        }

        public void ProfiliYenile()
        {
            string ad = string.IsNullOrWhiteSpace(OyuncuProfili.OyuncuAdi) ? "Ali" : OyuncuProfili.OyuncuAdi;
            if (oyuncuAdiMetin != null)
            {
                oyuncuAdiMetin.text = ad;
                oyuncuAdiMetin.overflowMode = TextOverflowModes.Ellipsis;
                oyuncuAdiMetin.textWrappingMode = TextWrappingModes.NoWrap;
            }

            if (seviyeMetin != null)
            {
                seviyeMetin.text = Mathf.Max(1, OyuncuProfili.Seviye).ToString(TrKultur);
            }

            if (polenMetin != null)
            {
                polenMetin.text = Mathf.Max(0, OyuncuProfili.Polen).ToString("N0", TrKultur);
            }

            if (konumMetin != null)
            {
                int dalga = Mathf.Max(1, OyuncuProfili.MevcutDalga);
                konumMetin.text = $"Cam Sera  •  Dalga {dalga}";
            }

            if (profilAdMetin != null)
            {
                profilAdMetin.text = ad;
            }

            if (profilOzetMetin != null)
            {
                string silahAdi = OyuncuProfili.SeciliSilah == SilahTuru.KokCekici ? "Kök Çekici" : "İğne Tüfeği";
                string cicekDurum = OyuncuProfili.KazanilanCicek ? "Kazanıldı" : "Henüz açılmadı";
                profilOzetMetin.text =
                    $"Seviye: {Mathf.Max(1, OyuncuProfili.Seviye)}\n" +
                    $"Polen: {Mathf.Max(0, OyuncuProfili.Polen).ToString("N0", TrKultur)}\n" +
                    $"Aktif Rota: Cam Sera • Dalga {Mathf.Max(1, OyuncuProfili.MevcutDalga)}\n" +
                    $"Silah: {silahAdi}\n" +
                    $"Sera Çiçeği: {cicekDurum}";
            }

            AtolyeDurumunuYenile();
            AyarlarDurumunuYenile();

            if (biletButon != null)
            {
                biletButon.AzHareketUygula(OyuncuProfili.AzHareket);
            }
        }

        public void SekmeSec(int indeks, bool aninda = false)
        {
            if (indeks < 0 || indeks >= 5)
            {
                indeks = OynaSekmeIndeks;
            }

            _aktifSekme = indeks;
            _ayarlarAcik = false;

            if (sekmeler != null)
            {
                for (int i = 0; i < sekmeler.Length; i++)
                {
                    if (sekmeler[i] != null)
                    {
                        sekmeler[i].AktiflikAyarla(i == indeks, aninda);
                    }
                }
            }

            if (indeks == OynaSekmeIndeks)
            {
                PanelleriKapat();
                return;
            }

            CekmeceGoster(indeks, false, aninda);
        }

        public void AyarlarPaneliAc(bool acik)
        {
            _ayarlarAcik = acik;
            if (!acik)
            {
                SekmeSec(OynaSekmeIndeks, false);
                return;
            }

            SesCal();
            AyarlarDurumunuYenile();
            CekmeceGoster(-1, true, false);
        }

        public void PanelleriKapat()
        {
            _ayarlarAcik = false;
            _cekmeceTween?.Kill();

            if (cekmecePerde != null)
            {
                cekmecePerde.SetActive(false);
            }

            if (cekmeceKok != null)
            {
                cekmeceKok.gameObject.SetActive(false);
            }

            if (seraPanel != null) seraPanel.SetActive(false);
            if (atolyePanel != null) atolyePanel.SetActive(false);
            if (istasyonPanel != null) istasyonPanel.SetActive(false);
            if (profilPanel != null) profilPanel.SetActive(false);
            if (ayarlarPanel != null) ayarlarPanel.SetActive(false);

            if (biletRect != null)
            {
                biletRect.gameObject.SetActive(true);
            }
            if (konumMetin != null && konumMetin.transform.parent != null)
            {
                konumMetin.transform.parent.gameObject.SetActive(true);
            }
        }

        /// <summary>
        /// Verilen ekran çözünürlüğü için gerçek UI hedef kutularını sol-üst kökenli piksel [x, y, w, h] olarak döndürür.
        /// Anahtarlar: ticket, nav0..nav4, settings.
        /// </summary>
        public Dictionary<string, int[]> HedefKutulariniOlc(int ekranW, int ekranH)
        {
            var sonuc = new Dictionary<string, int[]>();
            Canvas.ForceUpdateCanvases();

            Camera kam = uiKamera;
            if (anaCanvas != null && anaCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
            {
                kam = null;
            }
            else if (kam == null && anaCanvas != null)
            {
                kam = anaCanvas.worldCamera;
            }

            float sx = (kam == null && Screen.width > 0) ? (float)ekranW / Screen.width : 1f;
            float sy = (kam == null && Screen.height > 0) ? (float)ekranH / Screen.height : 1f;

            void Ekle(string id, RectTransform rt)
            {
                if (rt == null)
                {
                    return;
                }

                var koseler = new Vector3[4];
                rt.GetWorldCorners(koseler);

                float minX = float.MaxValue;
                float minY = float.MaxValue;
                float maxX = float.MinValue;
                float maxY = float.MinValue;

                for (int i = 0; i < 4; i++)
                {
                    Vector2 ekranNokta;
                    if (kam != null)
                    {
                        Vector3 vp = kam.WorldToViewportPoint(koseler[i]);
                        ekranNokta = new Vector2(vp.x * ekranW, vp.y * ekranH);
                    }
                    else
                    {
                        Vector2 sp = RectTransformUtility.WorldToScreenPoint(null, koseler[i]);
                        ekranNokta = new Vector2(sp.x * sx, sp.y * sy);
                    }

                    if (ekranNokta.x < minX) minX = ekranNokta.x;
                    if (ekranNokta.x > maxX) maxX = ekranNokta.x;
                    if (ekranNokta.y < minY) minY = ekranNokta.y;
                    if (ekranNokta.y > maxY) maxY = ekranNokta.y;
                }

                int x = Mathf.RoundToInt(minX);
                int y = Mathf.RoundToInt(ekranH - maxY);
                int w = Mathf.RoundToInt(maxX - minX);
                int h = Mathf.RoundToInt(maxY - minY);
                sonuc[id] = new[] { x, y, w, h };
            }

            Ekle("ticket", biletRect);
            if (sekmeler != null)
            {
                for (int i = 0; i < sekmeler.Length; i++)
                {
                    if (sekmeler[i] != null)
                    {
                        Ekle($"nav{i}", sekmeler[i].GetComponent<RectTransform>());
                    }
                }
            }
            Ekle("settings", ayarlarButonRect);

            return sonuc;
        }

        private void CekmeceGoster(int sekmeIndeks, bool ayarlarMi, bool aninda)
        {
            if (cekmeceKok == null)
            {
                return;
            }

            ProfiliYenile();

            if (seraPanel != null) seraPanel.SetActive(!ayarlarMi && sekmeIndeks == 0);
            if (atolyePanel != null) atolyePanel.SetActive(!ayarlarMi && sekmeIndeks == 1);
            if (istasyonPanel != null) istasyonPanel.SetActive(!ayarlarMi && sekmeIndeks == 3);
            if (profilPanel != null) profilPanel.SetActive(!ayarlarMi && sekmeIndeks == 4);
            if (ayarlarPanel != null) ayarlarPanel.SetActive(ayarlarMi);

            if (biletRect != null)
            {
                biletRect.gameObject.SetActive(false);
            }
            if (konumMetin != null && konumMetin.transform.parent != null)
            {
                konumMetin.transform.parent.gameObject.SetActive(false);
            }

            if (cekmecePerde != null)
            {
                cekmecePerde.SetActive(true);
            }
            cekmeceKok.gameObject.SetActive(true);
            _cekmeceTween?.Kill();

            if (cekmeceGrup != null)
            {
                if (aninda || OyuncuProfili.AzHareket)
                {
                    cekmeceGrup.alpha = 1f;
                }
                else
                {
                    cekmeceGrup.alpha = 0f;
                    _cekmeceTween = cekmeceGrup.DOFade(1f, PanelGecisSuresiSn).SetEase(Ease.OutQuad).SetUpdate(true);
                }
            }
        }

        private void BiletTiklandi()
        {
            GecisSayisi++;
            if (TestKipi)
            {
                return;
            }

            SceneManager.LoadScene("CamSera_Savas");
        }

        private void SekmeTiklandi(int indeks)
        {
            SesCal();
            SekmeSec(indeks, false);
        }

        private void AyarlarButonTiklandi()
        {
            AyarlarPaneliAc(!_ayarlarAcik);
        }

        private void CekmeceKapatTiklandi()
        {
            SesCal();
            SekmeSec(OynaSekmeIndeks, false);
        }

        private void SilahSec(SilahTuru silah)
        {
            SesCal();
            OyuncuProfili.SeciliSilah = silah;
            AtolyeDurumunuYenile();
            ProfiliYenile();
        }

        private void AzHareketDegistir()
        {
            SesCal();
            OyuncuProfili.AzHareket = !OyuncuProfili.AzHareket;
            AyarlarDurumunuYenile();
            if (biletButon != null)
            {
                biletButon.AzHareketUygula(OyuncuProfili.AzHareket);
            }
            AzHareketDegisti?.Invoke(OyuncuProfili.AzHareket);
        }

        private void SesAcikDegistir()
        {
            OyuncuProfili.SesAcik = !OyuncuProfili.SesAcik;
            AudioListener.volume = OyuncuProfili.SesAcik ? 1f : 0f;
            AyarlarDurumunuYenile();
            if (OyuncuProfili.SesAcik)
            {
                SesCal();
            }
        }

        private void AtolyeDurumunuYenile()
        {
            bool cekic = OyuncuProfili.SeciliSilah == SilahTuru.KokCekici;
            if (igneTufegiZemin != null) igneTufegiZemin.color = cekic ? PasifCerceve : SeciliCerceve;
            if (kokCekiciZemin != null) kokCekiciZemin.color = cekic ? SeciliCerceve : PasifCerceve;
            if (atolyeDurumMetin != null)
            {
                atolyeDurumMetin.text = cekic
                    ? "Seçili: Kök Çekici  •  Geniş nane yayı"
                    : "Seçili: İğne Tüfeği  •  Hızlı keskin atış";
            }
        }

        private void AyarlarDurumunuYenile()
        {
            if (azHareketZemin != null)
            {
                azHareketZemin.color = OyuncuProfili.AzHareket ? AcikAnahtar : KapaliAnahtar;
            }
            if (azHareketEtiket != null)
            {
                azHareketEtiket.text = OyuncuProfili.AzHareket ? "AÇIK" : "KAPALI";
                azHareketEtiket.color = OyuncuProfili.AzHareket
                    ? new Color(0.02352941f, 0.1450980f, 0.2f, 1f)
                    : new Color(0.9882353f, 0.9058824f, 0.7450981f, 1f);
            }

            if (sesAcikZemin != null)
            {
                sesAcikZemin.color = OyuncuProfili.SesAcik ? AcikAnahtar : KapaliAnahtar;
            }
            if (sesAcikEtiket != null)
            {
                sesAcikEtiket.text = OyuncuProfili.SesAcik ? "AÇIK" : "KAPALI";
                sesAcikEtiket.color = OyuncuProfili.SesAcik
                    ? new Color(0.02352941f, 0.1450980f, 0.2f, 1f)
                    : new Color(0.9882353f, 0.9058824f, 0.7450981f, 1f);
            }
        }

        private void SesCal()
        {
            if (OyuncuProfili.SesAcik && sesKontrolcu != null)
            {
                sesKontrolcu.UiTikCal();
            }
        }

        public void OlaylariBagla()
        {
            if (biletButon != null)
            {
                biletButon.Tiklandi -= BiletTiklandi;
                biletButon.Tiklandi += BiletTiklandi;
                biletButon.SesIstegi -= SesCal;
                biletButon.SesIstegi += SesCal;
            }

            if (sekmeler != null)
            {
                for (int i = 0; i < sekmeler.Length; i++)
                {
                    if (sekmeler[i] != null)
                    {
                        sekmeler[i].Secildi -= SekmeTiklandi;
                        sekmeler[i].Secildi += SekmeTiklandi;
                    }
                }
            }

            if (ayarlarButon != null)
            {
                ayarlarButon.onClick.RemoveListener(AyarlarButonTiklandi);
                ayarlarButon.onClick.AddListener(AyarlarButonTiklandi);
            }
            if (cekmecePerdeButon != null)
            {
                cekmecePerdeButon.onClick.RemoveListener(PerdeTikla);
                cekmecePerdeButon.onClick.AddListener(PerdeTikla);
            }
            if (cekmeceKapatButon != null)
            {
                cekmeceKapatButon.onClick.RemoveListener(CekmeceKapatTiklandi);
                cekmeceKapatButon.onClick.AddListener(CekmeceKapatTiklandi);
            }
            if (igneTufegiButon != null)
            {
                igneTufegiButon.onClick.RemoveAllListeners();
                igneTufegiButon.onClick.AddListener(() => SilahSec(SilahTuru.IgneTufegi));
            }
            if (kokCekiciButon != null)
            {
                kokCekiciButon.onClick.RemoveAllListeners();
                kokCekiciButon.onClick.AddListener(() => SilahSec(SilahTuru.KokCekici));
            }
            if (azHareketButon != null)
            {
                azHareketButon.onClick.RemoveListener(AzHareketDegistir);
                azHareketButon.onClick.AddListener(AzHareketDegistir);
            }
            if (sesAcikButon != null)
            {
                sesAcikButon.onClick.RemoveListener(SesAcikDegistir);
                sesAcikButon.onClick.AddListener(SesAcikDegistir);
            }
        }

        private void OlaylariCoz()
        {
            if (biletButon != null)
            {
                biletButon.Tiklandi -= BiletTiklandi;
                biletButon.SesIstegi -= SesCal;
            }

            if (sekmeler != null)
            {
                for (int i = 0; i < sekmeler.Length; i++)
                {
                    if (sekmeler[i] != null)
                    {
                        sekmeler[i].Secildi -= SekmeTiklandi;
                    }
                }
            }

            if (ayarlarButon != null)
            {
                ayarlarButon.onClick.RemoveListener(AyarlarButonTiklandi);
            }
            if (cekmecePerdeButon != null)
            {
                cekmecePerdeButon.onClick.RemoveListener(PerdeTikla);
            }
            if (cekmeceKapatButon != null)
            {
                cekmeceKapatButon.onClick.RemoveListener(CekmeceKapatTiklandi);
            }
            if (igneTufegiButon != null)
            {
                igneTufegiButon.onClick.RemoveAllListeners();
            }
            if (kokCekiciButon != null)
            {
                kokCekiciButon.onClick.RemoveAllListeners();
            }
            if (azHareketButon != null)
            {
                azHareketButon.onClick.RemoveListener(AzHareketDegistir);
            }
            if (sesAcikButon != null)
            {
                sesAcikButon.onClick.RemoveListener(SesAcikDegistir);
            }
        }
    }
}

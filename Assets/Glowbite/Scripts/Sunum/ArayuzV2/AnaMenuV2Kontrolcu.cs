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

        [Serializable]
        public struct SinifKarti
        {
            public Button buton;
            public Image zemin;
            public TMP_Text alt;
        }

        [Serializable]
        public struct YanSilahKarti
        {
            public Button buton;
            public Image zemin;
            public TMP_Text ad;
            public TMP_Text alt;
        }

        [Header("Atölye Sınıf Seçimi (menü 13)")]
        [Tooltip("Sıra Siniflar.Tumu ile aynıdır.")]
        [SerializeField] private SinifKarti[] sinifKartlari;
        [SerializeField] private Image skilIkon;
        [SerializeField] private TMP_Text skilAd;
        [SerializeField] private TMP_Text skilOzet;
        [Tooltip("Sıra SkilTuru ile aynıdır; paket yoksa boş kalır.")]
        [SerializeField] private Sprite[] skilIkonlari;

        [Header("Atölye Yan Silah Seçimi (Tur 2)")]
        [Tooltip("Sıra YanSilahlar.Tumu ile aynıdır.")]
        [SerializeField] private YanSilahKarti[] yanSilahKartlari;
        [SerializeField] private Sprite yanKartNormal;
        [SerializeField] private Sprite yanKartSecili;

        // Sıra SkilTuru ile aynıdır.
        private static readonly string[] SkilOzetleri =
        {
            "Feneri 140° açar, yakar ve sersemletir",
            "Çevrendeki sürüyü ezer ve geri savurur",
            "Konidekileri 2 sn köklerle tutar ve yakar",
            "İleri atılır, ezer ve 2 sn kalkan verir"
        };

        [Header("Profil & Ayarlar İçeriği")]
        [SerializeField] private TextMeshProUGUI profilAdMetin;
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
        private AyarlarPaneli _ayarlarKatmani;
        private KaliciPaneller _kalici;
        private BolumPaneli _bolumPaneli;
        private readonly TMP_Text[] _olcuMetinleri = new TMP_Text[3];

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

        public void ProfilAyarlarBagla(
            TextMeshProUGUI profilAd,
            Button azHareketBtn,
            Image azHareketBg,
            TextMeshProUGUI azHareketLbl,
            Button sesBtn,
            Image sesBg,
            TextMeshProUGUI sesLbl)
        {
            profilAdMetin = profilAd;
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
            AtolyeOlculeriniBagla();
            KaliciPanelleriBagla();
            BolumPaneliniBagla();
        }

        private void Start()
        {
            if (!TestKipi)
            {
                AcilisEkrani.Goster(GuvenliKok(), MenuFont(), LogoBul());
            }
        }

        public AyarlarPaneli AyarlarKatmani => _ayarlarKatmani;

        private Transform GuvenliKok()
        {
            return cekmeceKok != null ? cekmeceKok.parent : null;
        }

        private TMP_FontAsset MenuFont()
        {
            return oyuncuAdiMetin != null ? oyuncuAdiMetin.font : null;
        }

        private Sprite LogoBul()
        {
            if (anaCanvas == null) return null;
            foreach (Image img in anaCanvas.GetComponentsInChildren<Image>(true))
            {
                if (img.sprite != null && img.sprite.name.StartsWith("GlowbiteLogo", StringComparison.Ordinal))
                {
                    return img.sprite;
                }
            }
            return null;
        }

        private void KaliciPanelleriBagla()
        {
            if (atolyePanel == null || seraPanel == null || _kalici != null) return;

            _kalici = new KaliciPaneller(() => { SesCal(); ProfiliYenile(); });
            _kalici.AtolyeBagla(atolyePanel.transform);
            _kalici.SeraBagla(seraPanel.transform);
            _kalici.Yenile();
        }

        private void BolumPaneliniBagla()
        {
            if (istasyonPanel == null || _bolumPaneli != null) return;

            _bolumPaneli = new BolumPaneli(() => { SesCal(); ProfiliYenile(); });
            _bolumPaneli.Bagla(istasyonPanel.transform);
            _bolumPaneli.Yenile();
        }

        /// <summary>Atölye: silahı denemeden önce üç ölçü birlikte okunur (değerler simülasyondan).</summary>
        private void AtolyeOlculeriniBagla()
        {
            if (atolyePanel == null) return;
            for (int i = 0; i < 3; i++)
            {
                Transform deger = atolyePanel.transform.Find("Olcu" + i + "/Deger");
                _olcuMetinleri[i] = deger != null ? deger.GetComponent<TMP_Text>() : null;
            }
            AtolyeDurumunuYenile();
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
                BolumTanimi bolum = OyuncuProfili.Kayit.SeciliBolum;
                konumMetin.text = $"{bolum.Ad}  •  {Bolumler.UzunlukMetni(bolum)}";
            }

            if (profilAdMetin != null)
            {
                profilAdMetin.text = ad;
            }

            if (profilPanel != null)
            {
                ProfilPaneli.Yenile(profilPanel.transform);
            }

            AtolyeDurumunuYenile();
            _kalici?.Yenile();
            _bolumPaneli?.Yenile();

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

            CekmeceGoster(indeks, aninda);
        }

        public void AyarlarPaneliAc(bool acik)
        {
            if (!acik)
            {
                _ayarlarAcik = false;
                _ayarlarKatmani?.Kapat();
                return;
            }

            SesCal();
            SekmeSec(OynaSekmeIndeks, false);
            if (_ayarlarKatmani == null)
            {
                Transform kok = GuvenliKok();
                if (kok == null) return;
                Image ornek = sinifKartlari != null && sinifKartlari.Length > 0 ? sinifKartlari[0].zemin : null;
                Sprite kart = ornek != null ? ornek.sprite : null;
                _ayarlarKatmani = AyarlarPaneli.Kur(kok, MenuFont(), kart, SesCal);
                _ayarlarKatmani.Kapandi += AyarlarKapandi;
            }
            _ayarlarAcik = true;
            _ayarlarKatmani.Ac();
        }

        private void AyarlarKapandi()
        {
            _ayarlarAcik = false;
            if (biletButon != null)
            {
                biletButon.AzHareketUygula(OyuncuProfili.AzHareket);
            }
            AzHareketDegisti?.Invoke(OyuncuProfili.AzHareket);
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

        private void CekmeceGoster(int sekmeIndeks, bool aninda)
        {
            if (cekmeceKok == null)
            {
                return;
            }

            ProfiliYenile();

            if (seraPanel != null) seraPanel.SetActive(sekmeIndeks == 0);
            if (atolyePanel != null) atolyePanel.SetActive(sekmeIndeks == 1);
            if (istasyonPanel != null) istasyonPanel.SetActive(sekmeIndeks == 3);
            if (profilPanel != null) profilPanel.SetActive(sekmeIndeks == 4);
            if (ayarlarPanel != null) ayarlarPanel.SetActive(false);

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

            SceneManager.LoadScene(OyuncuProfili.Kayit.SeciliBolum.SahneAdi);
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
            KaliciKayit kayit = OyuncuProfili.Kayit;
            if (kayit.SilahAcikMi(silah))
            {
                OyuncuProfili.SeciliSilah = silah;
            }
            else if (kayit.SilahAl(silah))
            {
                // Satın alınan silah seçili gelir.
                OyuncuProfili.Kaydet();
                KartiSars(KartZemini(silah), 0.08f);
            }
            else
            {
                KartiSars(KartZemini(silah), -0.05f);
                if (skilOzet != null) skilOzet.text = $"Polen yetersiz: {KaliciKurallar.SilahFiyati(silah)} gerekli";
                return;
            }
            AtolyeDurumunuYenile();
            ProfiliYenile();
        }

        private Image KartZemini(SilahTuru silah)
        {
            for (int i = 0; sinifKartlari != null && i < sinifKartlari.Length && i < Siniflar.Tumu.Length; i++)
                if (Siniflar.Tumu[i].Silah == silah) return sinifKartlari[i].zemin;
            return null;
        }

        private void YanSilahSec(YanSilahTuru tur)
        {
            SesCal();
            OyuncuProfili.SeciliYanSilah = tur;
            for (int i = 0; yanSilahKartlari != null && i < yanSilahKartlari.Length && i < YanSilahlar.Tumu.Length; i++)
            {
                if (YanSilahlar.Tumu[i].Tur == tur) KartiSars(yanSilahKartlari[i].zemin, 0.06f);
            }
            AtolyeDurumunuYenile();
        }

        private static void TabanOlculer(SilahTuru silah, out int hasar, out float menzil, out float periyot)
        {
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            switch (silah)
            {
                case SilahTuru.KokCekici: hasar = s.CekicHasar; menzil = s.CekicMenzil; periyot = s.CekicPeriyot; break;
                case SilahTuru.TohumAsasi:
                    hasar = DalgaSavasSimulasyonu.AsaHasarTaban; menzil = DalgaSavasSimulasyonu.AsaMenzilTaban; periyot = DalgaSavasSimulasyonu.AsaPeriyotTaban; break;
                case SilahTuru.IsikEldiveni:
                    hasar = DalgaSavasSimulasyonu.EldivenHasarTaban; menzil = DalgaSavasSimulasyonu.EldivenMenzilTaban; periyot = DalgaSavasSimulasyonu.EldivenPeriyotTaban; break;
                default: hasar = s.IgneHasar; menzil = s.IgneMenzil; periyot = s.IgnePeriyot; break;
            }
        }

        private static void KartiSars(Image kart, float siddet)
        {
            if (kart == null || OyuncuProfili.AzHareket) return;
            Transform t = kart.transform;
            t.DOKill(true);
            t.DOPunchScale(Vector3.one * siddet, 0.28f, 7, 0.6f).SetUpdate(true);
        }

        private void AtolyeDurumunuYenile()
        {
            SilahTuru secili = OyuncuProfili.SeciliSilah;
            if (_olcuMetinleri[0] != null)
            {
                KosuBonusu b = OyuncuProfili.Kayit.Bonus();
                TabanOlculer(secili, out int tabanHasar, out float tabanMenzil, out float tabanPeriyot);
                int hasar = (int)Math.Round(tabanHasar * (1f + b.HasarArtisi));
                float menzil = tabanMenzil * (1f + b.MenzilArtisi);
                float periyot = tabanPeriyot * (1f - b.PeriyotAzalisi);
                _olcuMetinleri[0].text = hasar.ToString(TrKultur);
                _olcuMetinleri[1].text = menzil.ToString("0.0", TrKultur) + " m";
                _olcuMetinleri[2].text = periyot.ToString("0.00", TrKultur) + " sn";
            }
            for (int i = 0; sinifKartlari != null && i < sinifKartlari.Length && i < Siniflar.Tumu.Length; i++)
            {
                SinifTanimi sinif = Siniflar.Tumu[i];
                SinifKarti kart = sinifKartlari[i];
                bool secildi = sinif.Silah == secili;
                bool acik = OyuncuProfili.Kayit.SilahAcikMi(sinif.Silah);
                if (kart.zemin != null)
                {
                    kart.zemin.color = secildi ? SeciliCerceve : PasifCerceve;
                    Transform kilit = kart.zemin.transform.Find("KilitIsareti");
                    if (kilit != null) kilit.gameObject.SetActive(!acik);
                }
                SecimIsareti(kart.zemin, secildi);
                if (kart.alt != null) kart.alt.text = acik ? sinif.Tarz : $"{sinif.PolenFiyati} Polen";
            }
            SkilTanimi skil = Skiller.SilahSkili(secili);
            if (skilAd != null) skilAd.text = $"{skil.Ad} · {skil.Bekleme.ToString("0", TrKultur)} sn";
            if (skilOzet != null) skilOzet.text = SkilOzetleri[(int)skil.Tur];
            if (skilIkon != null)
            {
                Sprite sp = skilIkonlari != null && (int)skil.Tur < skilIkonlari.Length ? skilIkonlari[(int)skil.Tur] : null;
                skilIkon.sprite = sp;
                skilIkon.enabled = sp != null;
            }
            YanSilahTuru seciliYan = OyuncuProfili.SeciliYanSilah;
            for (int i = 0; yanSilahKartlari != null && i < yanSilahKartlari.Length && i < YanSilahlar.Tumu.Length; i++)
            {
                YanSilahTanimi yan = YanSilahlar.Tumu[i];
                YanSilahKarti kart = yanSilahKartlari[i];
                bool secildi = yan.Tur == seciliYan;
                if (kart.zemin != null)
                {
                    if (yanKartSecili != null && yanKartNormal != null)
                    {
                        kart.zemin.sprite = secildi ? yanKartSecili : yanKartNormal;
                        kart.zemin.color = Color.white;
                    }
                    else
                    {
                        kart.zemin.color = secildi ? SeciliCerceve : PasifCerceve;
                    }
                }
                SecimIsareti(kart.zemin, secildi);
                if (kart.ad != null) kart.ad.color = secildi ? new Color32(0xFF, 0xC4, 0x5C, 0xFF) : new Color32(0xFC, 0xE7, 0xBE, 0xFF);
                if (kart.alt != null) kart.alt.text = yan.KisaAciklama;
            }
        }

        private static void SecimIsareti(Image kart, bool secili)
        {
            Transform isaret = kart != null ? kart.transform.Find("SecimIsareti") : null;
            if (isaret != null) isaret.gameObject.SetActive(secili);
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
            for (int i = 0; sinifKartlari != null && i < sinifKartlari.Length && i < Siniflar.Tumu.Length; i++)
            {
                if (sinifKartlari[i].buton == null) continue;
                SilahTuru silah = Siniflar.Tumu[i].Silah;
                sinifKartlari[i].buton.onClick.RemoveAllListeners();
                sinifKartlari[i].buton.onClick.AddListener(() => SilahSec(silah));
            }
            for (int i = 0; yanSilahKartlari != null && i < yanSilahKartlari.Length && i < YanSilahlar.Tumu.Length; i++)
            {
                if (yanSilahKartlari[i].buton == null) continue;
                YanSilahTuru tur = YanSilahlar.Tumu[i].Tur;
                yanSilahKartlari[i].buton.onClick.RemoveAllListeners();
                yanSilahKartlari[i].buton.onClick.AddListener(() => YanSilahSec(tur));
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
            for (int i = 0; sinifKartlari != null && i < sinifKartlari.Length; i++)
                if (sinifKartlari[i].buton != null) sinifKartlari[i].buton.onClick.RemoveAllListeners();
            for (int i = 0; yanSilahKartlari != null && i < yanSilahKartlari.Length; i++)
                if (yanSilahKartlari[i].buton != null) yanSilahKartlari[i].buton.onClick.RemoveAllListeners();
        }
    }
}

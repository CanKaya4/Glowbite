using System;
using System.Collections.Generic;
using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    public sealed partial class Savas3DOyunKontrolcu : MonoBehaviour
    {
        private enum HaritaSecimi { FideTezgahi, OrmanGecidi }

        [Header("Harita ve efekt dili")]
        [SerializeField] private HaritaSecimi harita;
        [Tooltip("Doluysa vuruşlar ince ark/hilal/kıvılcım diliyle çizilir, yere büyük halka konmaz")]
        [SerializeField] private VurusIsiklari isiklar;

        [Header("Oynanış")]
        [SerializeField] private TekParmakGirisKontrolcu girisKontrolcu;
        [SerializeField] private Mira3DKontrolcu mira3D;
        [SerializeField] private Pirpir3DKontrolcu pirpir3D;
        [SerializeField] private AksiyonKamerasi3D kamera;
        [SerializeField] private SavasVfxYoneticisi vfx;
        [SerializeField] private SeraSesKontrolcu ses;
        [SerializeField] private BolgeJeneratorGorunumu jenerator;
        [Tooltip("Seferdeki sonraki jeneratörler")]
        [SerializeField] private BolgeJeneratorGorunumu[] ekJeneratorler = Array.Empty<BolgeJeneratorGorunumu>();
        [SerializeField] private bool ikizDarbeBaslangicAcik;
        [SerializeField] private SeraMimariGorunumu mimari;
        [SerializeField] private ModelYuvalari yuvalar;
        [SerializeField] private SektorGorunumu sektor;
        [SerializeField] private FenerGorunumu fener;
        [Tooltip("Saklanma çalıları. Boş: haritada çalı yoktur")]
        [SerializeField] private SaklanmaCalisiGorunumu calilar;
        [Tooltip("Çevre silahları ve keşif ödülleri. Boş: haritada yoktur")]
        [SerializeField] private CevreSilahlariGorunumu cevre;
        [SerializeField] private SkilButonu skilButonu;
        [Header("Cep Kulesi yer tutucusu (ModelYuvalari.cepKulesiPrefab doluysa o kullanılır)")]
        [SerializeField] private GameObject geciciKule;
        [SerializeField] private Material geciciKuleMat;

        [Header("Boss Böcek")]
        [SerializeField] private Material bossKabukMat;

        [Header("3B Prefablar")]
        [SerializeField] private GameObject bitPrefab;
        [SerializeField] private GameObject kosucuPrefab;
        [SerializeField] private GameObject kabukPrefab;
        [SerializeField] private GameObject tokmakPrefab;

        [Header("HUD")]
        [SerializeField] private GameObject hudKatmanKok;
        [SerializeField] private Image avatarGorsel;
        [Tooltip("SilahTuru sırasıyla sınıf amblemi. Boş: portre değişmez.")]
        [SerializeField] private Sprite[] sinifAmblemleri = System.Array.Empty<Sprite>();
        [SerializeField] private Image canBarDolgu;
        [SerializeField] private TMP_Text canYazi;
        [SerializeField] private TMP_Text dalgaYazi;
        [SerializeField] private Image dalgaIlerlemeDolgu;
        [SerializeField] private Image xpBarDolgu;
        [SerializeField] private TMP_Text seviyeYazi;
        [SerializeField] private GameObject bossBarKok;
        [SerializeField] private Image bossBarDolgu;
        [SerializeField] private ModernButonEfekti menuButon;
        [SerializeField] private ModernButonEfekti duraklatButon;
        [SerializeField] private GuvenliAlanUyarlayici safeAreaUyarlayici;
        [SerializeField] private RectTransform pauseHedefRect;
        [SerializeField] private RectTransform stickHedefRect;
        [Tooltip("İnce cam HUD (menü 23). Boş: eski üst şerit")]
        [SerializeField] private SavasHudGorunumu hud;

        [Header("Duraklatma")]
        [SerializeField] private GameObject duraklatPanel;
        [SerializeField] private ModernButonEfekti devamButon;
        [SerializeField] private ModernButonEfekti duraklatTekrarButon;
        [SerializeField] private ModernButonEfekti duraklatMenuButon;

        [Header("3'lü Kart Seçimi")]
        [SerializeField] private KartSecimGorunumu kartGorunumu;

        [Header("Zafer / Yenilgi")]
        [SerializeField] private GameObject sonucPanel;
        [SerializeField] private SonucGorunumu sonucGorunumu;
        [SerializeField] private ModernButonEfekti tekrarButon;
        [SerializeField] private ModernButonEfekti sonucMenuButon;

        private DalgaSavasSimulasyonu _sim;
        private AyarlarPaneli _ayarlarKatmani;
        private AsitDamlaGorunumu _damlalar;
        private YetenekGorunumu _yetenek;
        private HasarDarbesi _hasarDarbesi;
        // Darbe anında simülasyon adımı kısa süre atlanır; Time.timeScale'a dokunulmaz (DECISIONS.md madde 6).
        private const float DarbeDurmasi = 0.035f;
        private const float SeviyeAgirCekimSuresi = 0.22f;
        private const float OrmanKartAraligi = 0.06f;
        private float _durma;
        private float _seviyeAgirCekimKalan;
        private Vector3 _xpBarTemelOlcek;
        private bool _xpBarOlcekHazir;
        private bool OrmanCilasi => _sim != null && _sim.Harita != null && _sim.Harita.KeskinHareket;
        private readonly HashSet<int> _buKareOlenler = new HashSet<int>();
        private readonly List<DalgaOlayi> _olaylar = new List<DalgaOlayi>(24);
        private readonly Dictionary<int, Dusman3DKontrolcu> _dusmanObjeleri = new Dictionary<int, Dusman3DKontrolcu>();
        private readonly Dictionary<int, XpKristalGorunumu> _xpObjeleri = new Dictionary<int, XpKristalGorunumu>();
        private int _sonOynananDalga;
        private Camera _kameraBileseni;
        private string _acilanBolum;
        private HudBanner _banner;
        private EvrimSeridi _evrimSeridi;
        private ZincirSayaci _zincir;
        private bool _evrimAktif;
        private Color _evrimAnaRenk, _evrimHaleRenk;
        private GameObject _bossSandik;
        private Material _bossSandikMat;
        private TextMeshProUGUI _lanetYazi;
        private IntikamIsareti _intikam;
        private DusmanHavuzu _havuz;
        private TMP_Text _bossAd;
        private int _sonBossCan = -1;
        private static readonly Color BannerMercan = new Color32(0xFF, 0x6B, 0x6B, 0xFF);
        private static readonly Color BannerNane = new Color32(0x67, 0xE5, 0xC8, 0xFF);
        private static readonly Color BannerSafran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color BannerLanet = new Color32(0xC9, 0x8C, 0xFF, 0xFF);

        public DalgaSavasSimulasyonu SimulasyonErisim => _sim;

        private void Awake()
        {
            _sim = new DalgaSavasSimulasyonu(SavasSabitleri.Varsayilan());
            // Sahne dekoru da aynı veriden kurulur (Savas06DekorKurucu).
            _sim.Harita = harita == HaritaSecimi.OrmanGecidi ? SektorHaritasi.OrmanSeferi() : SektorHaritasi.FideTezgahi();
            // Oyunun kuralı: Mira yalnız fenerinin gösterdiğine saldırır. Görünüm yoksa oyuncu göremeyeceği kurala uymaz.
            _sim.FenerKisiti = fener != null;
            if (_sim.Harita.KeskinHareket)
            {
                if (mira3D != null)
                {
                    mira3D.KeskinAyarla(true);
                    if (vfx != null) mira3D.AyakBasti += vfx.ArduvazTozu;
                }
                if (fener != null) fener.KeskinAyarla();
                if (dalgaYazi != null) _hasarDarbesi = HasarDarbesi.Olustur(dalgaYazi.canvas);
            }
            if (skilButonu != null) skilButonu.Basildi += SkilBasildi;
            _kameraBileseni = kamera != null ? kamera.GetComponent<Camera>() : Camera.main;

            if (menuButon != null) menuButon.Tiklandi += () => SceneManager.LoadScene("AnaMenu");
            if (duraklatButon != null) duraklatButon.Tiklandi += DuraklatToggle;
            if (devamButon != null) devamButon.Tiklandi += () => DuraklatAyarla(false);
            if (duraklatTekrarButon != null) duraklatTekrarButon.Tiklandi += YenidenBaslat;
            if (duraklatMenuButon != null) duraklatMenuButon.Tiklandi += () => SceneManager.LoadScene("AnaMenu");
            if (sonucMenuButon != null) sonucMenuButon.Tiklandi += () => SceneManager.LoadScene("AnaMenu");
            if (tekrarButon != null) tekrarButon.Tiklandi += YenidenBaslat;
            if (sonucGorunumu != null) sonucGorunumu.KayittanDevamTiklandi += KayittanDevamEt;

            if (kartGorunumu != null)
            {
                kartGorunumu.KartTiklandi += KartSecildi;
                kartGorunumu.PinTiklandi += KartSabitle;
                kartGorunumu.YenileTiklandi += KartlariYenile;
            }

            DuraklatAyarlarButonuKur();
            _damlalar = new GameObject("AsitDamlalari").AddComponent<AsitDamlaGorunumu>();
            _yetenek = new GameObject("Yetenekler").AddComponent<YetenekGorunumu>();
            _yetenek.KureSondu += KureCarpti;
        }

        /// <summary>Duraklatma kartına "Ana Menü"nün kopyasından bir AYARLAR butonu ekler.</summary>
        private void DuraklatAyarlarButonuKur()
        {
            if (duraklatPanel == null || duraklatMenuButon == null) return;

            var menuRect = (RectTransform)duraklatMenuButon.transform;
            var kart = (RectTransform)menuRect.parent;
            ModernButonEfekti buton = Instantiate(duraklatMenuButon, kart);
            buton.name = "DuraklatAyarlarButon";
            TMP_Text etiket = buton.GetComponentInChildren<TMP_Text>(true);
            if (etiket != null) etiket.text = "AYARLAR";

            // Üç butonun aralığı korunur, kart dördüncüye göre uzar.
            const float Aralik = 164f;
            kart.sizeDelta += new Vector2(0f, Aralik);
            foreach (ModernButonEfekti b in new[] { devamButon, duraklatTekrarButon })
            {
                if (b != null) ((RectTransform)b.transform).anchoredPosition += new Vector2(0f, Aralik * 0.5f);
            }
            ((RectTransform)buton.transform).anchoredPosition = menuRect.anchoredPosition + new Vector2(0f, Aralik * 0.5f);
            menuRect.anchoredPosition -= new Vector2(0f, Aralik * 0.5f);

            buton.Tiklandi += () =>
            {
                ses?.UiTikCal();
                if (_ayarlarKatmani == null)
                {
                    Image zemin = kart.GetComponent<Image>();
                    _ayarlarKatmani = AyarlarPaneli.Kur(duraklatPanel.transform.parent, etiket != null ? etiket.font : null,
                        zemin != null ? zemin.sprite : null, () => ses?.UiTikCal());
                }
                _ayarlarKatmani.Ac();
            };
        }

        private void Start()
        {
            // Edit modundaki önizleme düşmanlarını temizle ve Dalga 1 başlat
            GameObject onizleme = GameObject.Find("OnizlemeSavasGrubu");
            if (onizleme != null) Destroy(onizleme);

            YenidenBaslat();
        }

        public void YenidenBaslat() => KosuAc(false);

        /// <summary>Yenilgide kayıtlı dalgadan, kayıttaki kartlar ve tam canla sürdürür.</summary>
        public void KayittanDevamEt()
        {
            if (_sim.KayittanDevamEdilebilir) KosuAc(true);
        }

        private void KosuAc(bool kayittan)
        {
            DOTween.Kill(this);
            if (_banner != null) _banner.Gizle();
            if (_evrimSeridi != null) _evrimSeridi.Gizle();
            if (_kusatmaSeridi != null) _kusatmaSeridi.Gizle();
            if (_zincir != null) _zincir.Sifirla();
            if (_intikam != null) _intikam.Birak();
            _evrimAktif = false;
            if (_bossSandik != null) { _bossSandik.transform.DOKill(); Destroy(_bossSandik); _bossSandik = null; }
            foreach (var kv in _dusmanObjeleri)
                if (kv.Value != null && (_havuz == null || !_havuz.Birak(kv.Value))) Destroy(kv.Value.gameObject);
            _dusmanObjeleri.Clear();
            vfx?.Temizle();
            if (isiklar != null) isiklar.Temizle();
            if (_hasarDarbesi != null) _hasarDarbesi.Temizle();
            _durma = 0f;
            _seviyeAgirCekimKalan = 0f;
            _buKareOlenler.Clear();
            if (_xpBarOlcekHazir && xpBarDolgu != null)
            {
                Transform bar = xpBarDolgu.transform.parent != null ? xpBarDolgu.transform.parent : xpBarDolgu.transform;
                bar.DOKill();
                bar.localScale = _xpBarTemelOlcek;
            }
            AnimasyonHizlariAyarla(1f);
            ses?.KosuSifirla();
            _damlalar.Temizle();
            _yetenek.Temizle();
            _yetenek.KuleModeli(yuvalar != null ? yuvalar.CepKulesiPrefab : null, geciciKule, geciciKuleMat);
            foreach (var kv in _xpObjeleri)
                if (kv.Value != null)
                {
                    if (vfx != null) vfx.XpKristalBirak(kv.Value);
                    else Destroy(kv.Value.gameObject);
                }
            _xpObjeleri.Clear();

            if (kartGorunumu != null) kartGorunumu.Gizle();
            if (sonucPanel != null)
            {
                sonucPanel.transform.DOKill();
                sonucPanel.SetActive(false);
            }
            if (duraklatPanel != null) duraklatPanel.SetActive(false);
            _ayarlarKatmani?.Kapat();
            if (duraklatButon != null) duraklatButon.gameObject.SetActive(true);
            if (girisKontrolcu != null) girisKontrolcu.Sifirla();
            if (mira3D != null)
            {
                mira3D.Sifirla();
                mira3D.TohumYayiModeli(yuvalar != null ? yuvalar.TohumYayiPrefab : null);
                mira3D.SilahDegistir(OyuncuProfili.SeciliSilah, false);
            }
            int sinif = (int)OyuncuProfili.SeciliSilah;
            if (avatarGorsel != null && sinif < sinifAmblemleri.Length && sinifAmblemleri[sinif] != null) avatarGorsel.sprite = sinifAmblemleri[sinif];

            _olaylar.Clear();
            if (kayittan) _sim.KayittanDevam(_olaylar);
            else
            {
                _sim.Bonus = OyuncuProfili.Kayit.Bonus();
                _sim.Bolum = Bolumler.SahneBolumu(gameObject.scene.name, OyuncuProfili.Kayit.SeciliBolum);
                if (yuvalar != null) yuvalar.TemaSec(_sim.Bolum.Id);
                _sim.AltinTohumu = (uint)UnityEngine.Random.Range(1, int.MaxValue);
                _sim.IntikamHedefi = OyuncuProfili.Kayit.IntikamHedefi;
                _sim.BaslangicYanSilahi = _sim.Harita != null && _sim.Harita.YanSilahSecimi
                    ? OyuncuProfili.SeciliYanSilah
                    : (YanSilahTuru?)null;
                _sim.Baslat(OyuncuProfili.SeciliSilah, _olaylar);
                _sim.IkizDarbeAyarla(ikizDarbeBaslangicAcik);
            }
            _sim.Duraklatildi = false;
            _sonOynananDalga = _sim.DalgaNo;
            if (_sim.SeferVar) HavuzKur();
            if (jenerator != null) jenerator.Kur(_sim, yuvalar != null ? yuvalar.JeneratorPrefab : null);
            foreach (BolgeJeneratorGorunumu j in ekJeneratorler) j.Kur(_sim);
            if (sektor != null) sektor.Kur(_sim, yuvalar);
            if (pirpir3D != null) pirpir3D.DolanmaAyarla(false, Vector3.zero);
            if (mimari != null)
            {
                mimari.Kur();
                if (_sim.JeneratorTamamlandi) mimari.Aydinlat(0.01f);
            }
            if (yuvalar != null) yuvalar.CevreKur(_sim.ArenaYariGenislik, _sim.ArenaYariDerinlik);
            if (cevre != null) cevre.Kur(_sim, dalgaYazi != null ? dalgaYazi.font : null);
            _sonBossCan = -1;
            DusmanlariEsitle(0f);
            UcusYaz();
            if (mira3D != null) mira3D.Guncelle(_sim.OyuncuKonum, _sim.OyuncuHiz, _sim.GovdeYonu, _sim.FenerKisiti || _sim.Nisanda, 0f);
            if (kamera != null) kamera.HedefeAnindaOdaklan();
            if (fener != null)
            {
                fener.Sifirla();
                fener.Guncelle(_sim, 0f);
            }
            if (OrmanCilasi) skilButonu?.GorunurAyarla(true, true);
            HudGuncelle();
            if (hud != null) hud.Sifirla();
            if (kayittan) BannerGoster(_sim.SeferVar ? "IŞIKTAN DEVAM" : _sim.DalgaNo + ". DALGADAN DEVAM", BannerNane);
            else if (_sim.SeferVar) BannerGoster("JENERATÖRE GİDEN YOLU İZLE", BannerSafran);
        }

        // Büyük haritada gövdeler koşudan önce açılır; oyun sırasında yeni nesne üretilmez.
        private void HavuzKur()
        {
            if (_havuz == null) _havuz = new GameObject("DusmanHavuzu").AddComponent<DusmanHavuzu>();
            _havuz.Hazirla(bitPrefab, 60);
            if (yuvalar == null) return;
            _havuz.Hazirla(yuvalar.KabukPrefab, 12);
            _havuz.Hazirla(yuvalar.KosucuPrefab, 8);
            _havuz.Hazirla(yuvalar.TukurenPrefab, 4);
            _havuz.Hazirla(yuvalar.KaziciPrefab, 5);
            _havuz.Hazirla(yuvalar.AvciPrefab, 1);
            _havuz.Hazirla(yuvalar.DikenliPrefab, 4);
            _havuz.Hazirla(yuvalar.GuvePrefab, 6);
        }

        public void DuraklatToggle()
        {
            if (_sim == null || _sim.Durum != SavasDurumu.DevamEdiyor) return;
            DuraklatAyarla(!_sim.Duraklatildi);
        }

        public void DuraklatAyarla(bool acik)
        {
            if (_sim == null) return;
            _sim.Duraklatildi = acik;
            if (!acik) _ayarlarKatmani?.Kapat();
            if (duraklatPanel != null)
            {
                duraklatPanel.SetActive(acik);
                if (acik)
                {
                    Transform t = duraklatPanel.transform;
                    t.DOKill();
                    t.localScale = Vector3.one * 0.92f;
                    t.DOScale(1f, 0.14f).SetEase(Ease.OutCubic).SetUpdate(true);
                }
            }
            if (acik && girisKontrolcu != null) girisKontrolcu.Sifirla();
        }

        public void KatmanHudAyarla(bool acik)
        {
            if (hudKatmanKok != null)
            {
                hudKatmanKok.SetActive(acik);
                return;
            }
            if (canBarDolgu != null && canBarDolgu.transform.root != null)
            {
                Transform ust = canBarDolgu.transform.parent != null ? canBarDolgu.transform.parent.parent : null;
                if (ust != null) ust.gameObject.SetActive(acik);
            }
            if (xpBarDolgu != null && xpBarDolgu.transform.parent != null) xpBarDolgu.transform.parent.gameObject.SetActive(acik);
            if (bossBarKok != null && !acik) bossBarKok.SetActive(false);
            if (stickHedefRect != null) stickHedefRect.gameObject.SetActive(acik);
        }

        public Dictionary<string, int[]> HedefKutulariniOlc(int ekranW, int ekranH)
        {
            var sonuc = new Dictionary<string, int[]>();
            if (ekranW <= 0 || ekranH <= 0) return sonuc;

            if (pauseHedefRect != null)
            {
                sonuc["pause"] = RectToTopLeftXywhPx(pauseHedefRect, ekranH);
            }

            RectTransform stick = stickHedefRect != null
                ? stickHedefRect
                : (girisKontrolcu != null ? girisKontrolcu.AnalogHalkaRect : null);
            if (stick != null)
            {
                sonuc["stick"] = RectToTopLeftXywhPx(stick, ekranH);
            }

            return sonuc;
        }

        private static int[] RectToTopLeftXywhPx(RectTransform rt, int ekranH)
        {
            Vector3[] corners = new Vector3[4];
            rt.GetWorldCorners(corners);
            float minX = Mathf.Min(corners[0].x, corners[2].x);
            float maxX = Mathf.Max(corners[0].x, corners[2].x);
            float minY = Mathf.Min(corners[0].y, corners[2].y);
            float maxY = Mathf.Max(corners[0].y, corners[2].y);

            int x = Mathf.RoundToInt(minX);
            int y = Mathf.RoundToInt(ekranH - maxY);
            int w = Mathf.RoundToInt(maxX - minX);
            int h = Mathf.RoundToInt(maxY - minY);
            return new[] { x, y, w, h };
        }

        private void BannerGoster(string metin, Color renk)
        {
            if (_banner == null)
            {
                Transform ebeveyn = safeAreaUyarlayici != null ? safeAreaUyarlayici.transform
                    : (dalgaYazi != null ? dalgaYazi.canvas.transform : null);
                if (ebeveyn == null) return;
                Image kaynak = canBarDolgu != null && canBarDolgu.transform.parent != null
                    ? canBarDolgu.transform.parent.GetComponent<Image>() : null;
                _banner = HudBanner.Olustur(ebeveyn, dalgaYazi != null ? dalgaYazi.font : null, kaynak != null ? kaynak.sprite : null, OrmanCilasi);
            }
            _banner.Goster(metin, renk);
        }

        // Zincir yalnız savaş sürerken görünür; kart ve sonuç panelinde söner, dönüşte zincir sürüyorsa geri gelir.
        private void ZincirGuncelle(bool savasta)
        {
            bool gorunur = savasta && _sim.ZincirGorunur;
            if (_zincir == null)
            {
                if (!gorunur) return;
                Transform ebeveyn = safeAreaUyarlayici != null ? safeAreaUyarlayici.transform : dalgaYazi != null ? dalgaYazi.canvas.transform : null;
                if (ebeveyn == null) return;
                _zincir = ZincirSayaci.Olustur(ebeveyn, dalgaYazi != null ? dalgaYazi.font : null);
                // Kart ve sonuç panelinin altında kalır.
                if (skilButonu != null && skilButonu.transform.parent == ebeveyn) _zincir.transform.SetSiblingIndex(skilButonu.transform.GetSiblingIndex());
            }
            _zincir.Guncelle(gorunur, _sim.ZincirSayisi, _sim.ZincirKalan / _sim.Sabitler.ZincirSuresi, _sim.AkisSuruyor);
        }

        // Lanet sefer sonuna dek sürer: sol üstte tek sade satır, koşu yenilenince söner.
        private void LanetGuncelle()
        {
            if (_lanetYazi == null)
            {
                if (!_sim.Lanetli || dalgaYazi == null) return;
                Transform ebeveyn = safeAreaUyarlayici != null ? safeAreaUyarlayici.transform : dalgaYazi.canvas.transform;
                _lanetYazi = new GameObject("LanetSatiri", typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
                RectTransform r = _lanetYazi.rectTransform;
                r.SetParent(ebeveyn, false);
                r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);
                r.sizeDelta = new Vector2(420f, 48f);
                r.anchoredPosition = new Vector2(44f, -348f);
                if (skilButonu != null && skilButonu.transform.parent == ebeveyn) r.SetSiblingIndex(skilButonu.transform.GetSiblingIndex());
                _lanetYazi.font = dalgaYazi.font;
                _lanetYazi.fontSize = 32f;
                _lanetYazi.fontStyle = FontStyles.Bold;
                _lanetYazi.alignment = TextAlignmentOptions.MidlineLeft;
                _lanetYazi.color = BannerLanet;
                _lanetYazi.raycastTarget = false;
                _lanetYazi.text = "LANET  •  FENER -%" + Mathf.RoundToInt((1f - _sim.Sabitler.LanetFenerCarpani) * 100f);
            }
            if (_lanetYazi.enabled != _sim.Lanetli) _lanetYazi.enabled = _sim.Lanetli;
        }

        private void OnDestroy() => DOTween.Kill(this);

        private void Update()
        {
            if (_sim.Durum != SavasDurumu.DevamEdiyor && _seviyeAgirCekimKalan <= 0f)
            {
                ses?.MuzikKisikAyarla(_sim.Durum == SavasDurumu.KartSecimi);
                return;
            }

            if (_seviyeAgirCekimKalan > 0f)
            {
                float unscaledDt = Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                _seviyeAgirCekimKalan -= unscaledDt;
                float u = 1f - Mathf.Clamp01(_seviyeAgirCekimKalan / SeviyeAgirCekimSuresi);
                float agirCarpan = Mathf.Lerp(0.30f, 0.08f, u);
                float yavasDt = unscaledDt * agirCarpan;
                AnimasyonHizlariAyarla(agirCarpan);
                if (mira3D != null) mira3D.Guncelle(_sim.OyuncuKonum, _sim.OyuncuHiz, _sim.GovdeYonu, _sim.FenerKisiti || _sim.Nisanda, yavasDt);
                DusmanlariEsitle(yavasDt);
                XpEsitle(yavasDt);
                if (fener != null) fener.Guncelle(_sim, yavasDt);
                ses?.MuzikKisikAyarla(true);
                if (_seviyeAgirCekimKalan <= 0f)
                {
                    _seviyeAgirCekimKalan = 0f;
                    AnimasyonHizlariAyarla(1f);
                    KartSeciminiAc();
                }
                return;
            }

            MuzikYogunluguGuncelle();
            float dt = Mathf.Min(Time.deltaTime, 0.05f);
            HareketNiyeti niyet = girisKontrolcu != null ? girisKontrolcu.OkuVeTuket() : HareketNiyeti.Bos;
            if (kamera != null) niyet = niyet.Dondur(kamera.SapmaDerece);

            if (niyet.KisaDokunmaOldu) OncelikDokun(niyet.KisaDokunmaKonumPx);

            _olaylar.Clear();
            // Yerel hitstop: simülasyon ve Time.timeScale durmaz; yalnız darbe alan düşman ve silah ~35 ms donar.
            if (_durma > 0f) _durma = Mathf.Max(0f, _durma - dt);
            _sim.Adim(dt, niyet, _olaylar);

            _buKareOlenler.Clear();
            for (int i = 0; i < _olaylar.Count; i++)
            {
                if (_olaylar[i].Tur == DalgaOlayTuru.DusmanOldu) _buKareOlenler.Add(_olaylar[i].HedefId);
            }
            // Atış olayları işlenmeden önce gövde atış eksenine oturur: namlu eski pozdan okunmaz.
            if (_sim.AtisKilitli && mira3D != null) mira3D.AtisKilidi(_sim.OyuncuKonum, _sim.FenerYon);
            for (int i = 0; i < _olaylar.Count; i++) OlayIsle(_olaylar[i]);

            // Koşu bu karede bittiyse sonuç pozu ve kapanan uyarılar ezilmesin.
            if (_sim.Durum != SavasDurumu.Zafer && _sim.Durum != SavasDurumu.Yenilgi)
            {
                if (mira3D != null && _sim.Durum == SavasDurumu.DevamEdiyor)
                {
                    UcusYaz();
                    // Fener kısıtında gövde her an fenerle aynı yöne bakar.
                    mira3D.Guncelle(_sim.OyuncuKonum, _sim.OyuncuHiz, _sim.GovdeYonu, _sim.FenerKisiti || _sim.Nisanda, dt);
                    if (_sim.KeskinHareket) mira3D.DokunulmazlikGoster(_sim.HasarKorumaKalan);
                }
                // Kart panelinde düşmanlar beklemede: şok dalgası savurması ezilmesin.
                if (_sim.Durum == SavasDurumu.DevamEdiyor) DusmanlariEsitle(dt);
            }
            XpEsitle(dt);
            if (fener != null) fener.Guncelle(_sim, dt);
            if (jenerator != null) jenerator.Guncelle(_sim);
            foreach (BolgeJeneratorGorunumu j in ekJeneratorler) j.Guncelle(_sim);
            if (sektor != null) sektor.Guncelle(_sim);
            if (_sim.Durum != SavasDurumu.Zafer && _sim.Durum != SavasDurumu.Yenilgi)
            {
                _damlalar.Guncelle(_sim);
                _yetenek.Guncelle(_sim);
            }
            if (pirpir3D != null)
            {
                pirpir3D.SahadaAyarla(_sim.PirpirAktif && !_sim.Gizli);
                pirpir3D.SeviyeAyarla(_sim.DalSeviyesi("P"), _sim.SuruBagiAktif);
                pirpir3D.DolanmaAyarla(_sim.PetDolaniyor, ZeminYuksekligi.Yer(_sim.PetKonum, 1.15f));
            }
            if (_evrimAktif && isiklar != null && mira3D != null && !_sim.Gizli && _sim.Durum == SavasDurumu.DevamEdiyor)
            {
                isiklar.EvrimAurasi(mira3D.OmuzKonumu(), mira3D.NamluKonumu(), _evrimAnaRenk, _evrimHaleRenk, Time.time);
            }
            if (mimari != null) mimari.Guncelle(_sim, dt);
            if (calilar != null) calilar.Guncelle(_sim, dt);
            if (cevre != null) cevre.Guncelle(_sim, isiklar, dt);
            if (mira3D != null) mira3D.GizlilikAyarla(_sim.Gizli);
            if (OrmanCilasi && _hasarDarbesi != null)
            {
                _hasarDarbesi.DusukCanAyarla(_sim.Durum == SavasDurumu.DevamEdiyor && _sim.OyuncuMaxCan > 0 && _sim.OyuncuCan * 4 < _sim.OyuncuMaxCan);
            }
            if (OrmanCilasi)
            {
                bool sarjAktif = _sim.Durum == SavasDurumu.DevamEdiyor && !_sim.Duraklatildi && !_sim.SarjBekliyor && _sim.JeneratorUyandi && !_sim.JeneratorTamamlandi;
                ses?.JeneratorSarjGuncelle(sarjAktif, _sim.JeneratorSarjOrani);
            }
            ZincirGuncelle(_sim.Durum == SavasDurumu.DevamEdiyor);
            LanetGuncelle();
            HizIziGuncelle(dt);
            HudGuncelle();
        }

        private void AnimasyonHizlariAyarla(float hiz)
        {
            if (mira3D != null) mira3D.AnimasyonHiziAyarla(hiz);
            foreach (var kv in _dusmanObjeleri) if (kv.Value != null) kv.Value.AnimasyonHiziAyarla(hiz);
        }

        private void MuzikYogunluguGuncelle()
        {
            if (ses == null) return;
            ses.MuzikKisikAyarla(_sim.Duraklatildi);
            int canli = 0;
            bool bossVar = false;
            for (int i = 0; i < _sim.Dusmanlar.Count; i++)
            {
                DusmanVarligi d = _sim.Dusmanlar[i];
                if (!d.Hayatta || d.Tur == DusmanTuru.AltinBocek) continue;
                canli++;
                if (d.Tur == DusmanTuru.Tokmak || d.Tur == DusmanTuru.GeceAvcisi) bossVar = true;
            }
            float hedef = (_sim.KusatmaSuruyor || bossVar) ? 1f : Mathf.InverseLerp(4f, 12f, canli);
            ses.MuzikYogunluguAyarla(hedef);
        }

        private Vector3 _ucusBas, _ucusSon;

        // Simülasyon yükseklik bilmez: yay burada, iki ucun zemininden çizilir.
        private void UcusYaz()
        {
            if (mira3D == null) return;
            mira3D.UcusYuksekligi = _sim.UcusSuruyor ? Mathf.Max(0f, CevreSilahlariGorunumu.UcusYayi(_ucusBas, _ucusSon, _sim.OyuncuKonum, _sim.UcusOrani)) : 0f;
        }

        private void CevreOlayi(in DalgaOlayi o)
        {
            switch (o.Tur)
            {
                case DalgaOlayTuru.AsitYakti:
                    isiklar?.AsitYanmasi(ZeminYuksekligi.Yer(o.Hedef));
                    ses?.AsitYanmaCal(o.HedefId == 0);
                    if (o.HedefId != 0) break;
                    // Yanma darbe değildir: kenar kısa ve hafif kızarır, zaman durmaz.
                    _hasarDarbesi?.Vur(0.35f);
                    Ayarlar.Titret(18);
                    break;

                case DalgaOlayTuru.AsitSicradi:
                    isiklar?.AsitSicramasi(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.AsitSicramaYaricap);
                    _damlalar.Sicrama(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.AsitSicramaYaricap * 0.7f);
                    kamera?.Sars(0.14f, 0.14f);
                    ses?.AsitYanmaCal(true);
                    break;

                case DalgaOlayTuru.MantarFirlatti:
                    cevre?.MantarFirlat(o.Baslangic);
                    isiklar?.SporPatlamasi(ZeminYuksekligi.Yer(o.Baslangic));
                    ses?.MantarCal();
                    if (o.HedefId != 0) break;
                    _ucusBas = ZeminYuksekligi.Yer(o.Baslangic);
                    _ucusSon = ZeminYuksekligi.Yer(o.Hedef);
                    mira3D?.HucumTepkisi();
                    kamera?.Sars(0.08f, 0.10f);
                    Ayarlar.Titret(30);
                    break;

                case DalgaOlayTuru.MantarIndi:
                    vfx?.AyakTozu(ZeminYuksekligi.Yer(o.Hedef, 0.06f), true);
                    ses?.MantarInisCal();
                    if (o.HedefId == 0) kamera?.Sars(0.10f, 0.12f);
                    break;

                case DalgaOlayTuru.KopruCatirdadi:
                    isiklar?.TahtaTozu(ZeminYuksekligi.Yer(o.Baslangic, 0.1f), 10);
                    kamera?.Sars(0.07f, 0.16f);
                    ses?.KopruCatirtiCal();
                    Ayarlar.Titret(20);
                    break;

                case DalgaOlayTuru.KopruCoktu:
                    cevre?.KopruCok();
                    for (int i = -1; i <= 1; i++) isiklar?.TahtaTozu(ZeminYuksekligi.Yer(o.Hedef + new SimVektor2(i * 1.4f, 0f), 0.15f), 10);
                    kamera?.Sars(0.26f, 0.30f);
                    ses?.KopruCokmeCal();
                    Ayarlar.Titret(40);
                    BannerGoster(o.Deger > 0 ? "KÖPRÜ ÇÖKTÜ  •  " + o.Deger + " BÖCEK DÜŞTÜ" : "KÖPRÜ ÇÖKTÜ  •  YAN YOL AÇIK", BannerSafran);
                    break;

                case DalgaOlayTuru.SandikAcildi:
                    cevre?.SandikAc();
                    isiklar?.SandikParlamasi(ZeminYuksekligi.Yer(o.Hedef), ZeminYuksekligi.Yer(_sim.OyuncuKonum));
                    kamera?.Sars(0.16f, 0.22f);
                    ses?.SandikCal();
                    Ayarlar.Titret(45);
                    BannerGoster("+" + o.Deger + " POLEN  •  FENERİN LANETLENDİ", BannerLanet);
                    // Kapağın açılışı ve lanet görünsün.
                    if (o.Kritik) GecikmeliKartAc(1f);
                    break;

                case DalgaOlayTuru.GizliKoseAcildi:
                    cevre?.KoseAc();
                    isiklar?.AltinPatlama(ZeminYuksekligi.Yer(_sim.Harita.KoseOnu));
                    kamera?.Sars(0.12f, 0.20f);
                    ses?.KoseCal();
                    Ayarlar.Titret(35);
                    BannerGoster("GİZLİ KÖŞE  •  +" + o.Deger + " POLEN", BannerSafran);
                    break;
            }
        }

        private void CaliTepkisi(int caliId, SimVektor2 yer, int yaprak, float perde)
        {
            if (calilar != null) calilar.Hisirda(caliId);
            isiklar?.CaliHisirtisi(ZeminYuksekligi.Yer(yer), yaprak);
            ses?.HisirtiCal(perde);
        }

        private void SkilBasildi()
        {
            if (_sim.SkilKullan())
            {
                skilButonu.KullanildiTepkisi();
                Ayarlar.Titret(25);
            }
            else if (_sim.Durum == SavasDurumu.DevamEdiyor && !_sim.Duraklatildi) skilButonu.ReddedildiTepkisi();
        }

        // Konide kalan vuruş alanı kadar yay çizilir: görülen yay vurulan alandır.
        private float FenerliYay(float aci) => _sim.FenerKisiti ? Mathf.Min(aci, _sim.FenerAcisi) : aci;

        /// <summary>Elit düşmana veya kırmızı kasaya kısa dokunuş: yer düzlemine izdüşüm, kural simülasyonda.</summary>
        private void OncelikDokun(SimVektor2 ekranPx)
        {
            if (_kameraBileseni == null) return;
            Ray isin = _kameraBileseni.ScreenPointToRay(new Vector3(ekranPx.X, ekranPx.Y, 0f));
            if (isin.direction.y > -0.01f) return;
            Vector3 p = isin.GetPoint((0.5f - isin.origin.y) / isin.direction.y);
            // Kademeli zeminde ışın, düştüğü yerin yüksekliğine göre birkaç adımda oturur.
            for (int i = 0; i < 4 && !ZeminYuksekligi.Duz; i++) p = isin.GetPoint((ZeminYuksekligi.Al(p.z) + 0.5f - isin.origin.y) / isin.direction.y);
            if (!_sim.OncelikVer(new SimVektor2(p.x, p.z))) return;
            ses?.UiTikCal();
            Ayarlar.Titret(15);
        }

        private void KureCarpti(Vector3 yer)
        {
            if (isiklar != null && _sim.SinifPasifi) isiklar.BuyuCarpmasi(yer);
            else if (isiklar != null) isiklar.TohumCarpmasi(yer);
            else vfx?.YesilKivilcim(yer, 0.6f);
            ses?.TohumIsabetCal();
        }

        /// <summary>Dört sınıfın aktif skili: ışık, sarsıntı, ses ve Mira'nın pozu. Alan boyları simülasyondandır.</summary>
        private void SkilGoster(in DalgaOlayi o)
        {
            Vector3 mira = ZeminYuksekligi.Yer(o.Baslangic);
            if (isiklar != null)
            {
                mira3D?.Tut(YerelTutma);
                YakinlariTut(o.Baslangic, Skiller.SarsintiYaricapi);
            }
            switch ((SkilTuru)o.HedefId)
            {
                case SkilTuru.FenerParlamasi:
                    fener?.Parla();
                    if (isiklar != null) isiklar.FenerParlamasi(mira3D != null ? mira3D.NamluKonumu() : mira + Vector3.up, mira, SkilYonu(o), _sim.FenerAcisi, _sim.FenerMenzili);
                    kamera?.Sars(0.12f, 0.16f);
                    ses?.SavurmaCal();
                    break;

                case SkilTuru.KokSarsintisi:
                    mira3D?.SarsintiTepkisi();
                    if (isiklar != null) isiklar.KokSarsintisi(mira, Skiller.SarsintiYaricapi);
                    else vfx?.SokDalgasi(mira, Skiller.SarsintiYaricapi);
                    kamera?.Sars(0.30f, 0.28f);
                    ses?.SarsintiCal();
                    Ayarlar.Titret(45);
                    break;

                case SkilTuru.IsikKapani:
                    mira3D?.AtesTepkisi();
                    if (isiklar != null) isiklar.IsikKapani(mira3D != null ? mira3D.NamluKonumu() : mira + Vector3.up, mira, SkilYonu(o), _sim.KapanAcisi, _sim.FenerMenzili);
                    kamera?.Sars(0.10f, 0.16f);
                    ses?.KapanCal();
                    break;

                case SkilTuru.ParlakHucum:
                    mira3D?.HucumTepkisi();
                    if (isiklar != null) isiklar.ParlakHucum(mira, ZeminYuksekligi.Yer(o.Hedef), SimVektor2.Mesafe(o.Baslangic, o.Hedef) / Skiller.HucumHizi);
                    else
                    {
                        vfx?.KalkanParlamasi(mira);
                        vfx?.BuzKivilcim(mira);
                        vfx?.BuzKivilcim(ZeminYuksekligi.Yer(o.Hedef));
                    }
                    kamera?.Sars(0.14f, 0.18f);
                    ses?.HucumCal();
                    break;
            }
        }

        private static Vector3 SkilYonu(in DalgaOlayi o) => new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y).normalized;

        // Yerel tutma: Time.timeScale'a dokunulmaz (DECISIONS.md madde 6).
        private const float YerelTutma = 0.032f;

        private void YakinlariTut(SimVektor2 merkez, float yaricap)
        {
            for (int i = 0; i < _sim.Dusmanlar.Count; i++)
            {
                DusmanVarligi d = _sim.Dusmanlar[i];
                if (d.Hayatta && SimVektor2.Mesafe(d.Konum, merkez) <= yaricap && _dusmanObjeleri.TryGetValue(d.Id, out Dusman3DKontrolcu k) && k != null) k.Tut();
            }
        }

        private void Namlu(Vector3 namlu, Vector3 hedef, bool yesil)
        {
            if (isiklar != null) isiklar.NamluCakmasi(namlu, hedef - namlu, yesil);
            else vfx?.NamluParlamasi(namlu, hedef);
        }

        // Alan patlaması: yalın dilde halka yerine alanın ucuna yürüyen çatlaklar.
        private void AlanPatlamasi(Vector3 yer, float yaricap)
        {
            if (isiklar != null) isiklar.Catlak(yer, yaricap, true);
            else vfx?.Patlama(yer, yaricap);
        }

        private void OlayIsle(DalgaOlayi o)
        {
            Vector3 namlu = mira3D != null ? mira3D.NamluKonumu() : ZeminYuksekligi.Yer(o.Baslangic, 0.9f);
            if (_sim.BagimsizNisan) namlu = EksenNamlusu(o, namlu);
            _yetenek.OlayIsle(o, namlu, ZeminYuksekligi.Yer(_sim.OyuncuKonum));

            switch (o.Tur)
            {
                case DalgaOlayTuru.TohumOkuAtildi:
                    mira3D?.AtesTepkisi();
                    Namlu(namlu, ZeminYuksekligi.Yer(o.Hedef), true);
                    ses?.YayCal();
                    break;

                case DalgaOlayTuru.SkilKullanildi:
                    SkilGoster(o);
                    break;

                case DalgaOlayTuru.KureFirlatildi:
                    mira3D?.AtesTepkisi();
                    if (isiklar != null && _sim.SinifPasifi) isiklar.BuyuParlamasi(namlu, ZeminYuksekligi.Yer(o.Hedef) - namlu);
                    else if (isiklar != null) isiklar.AsaParlamasi(namlu, ZeminYuksekligi.Yer(o.Hedef) - namlu);
                    else Namlu(namlu, ZeminYuksekligi.Yer(o.Hedef), true);
                    ses?.TohumCal();
                    break;

                case DalgaOlayTuru.KureSekti:
                    KureCarpti(ZeminYuksekligi.Yer(o.Baslangic));
                    break;

                case DalgaOlayTuru.YumrukAtildi:
                    {
                        // Deger kombodaki sıra; Kritik itici üçüncü darbe.
                        Vector3 bas = ZeminYuksekligi.Yer(o.Baslangic);
                        Vector3 yon = ZeminYuksekligi.Yer(o.Hedef) - bas;
                        if (yon.sqrMagnitude < 1e-4f) yon = mira3D != null ? mira3D.transform.forward : Vector3.forward;
                        // Dört vuruşluk komboda üçüncü yumruk sağdandır, ağır poz dördüncüye kalır.
                        int poz = _sim.KomboBoyu == 4 ? (o.Deger >= 4 ? 3 : o.Deger == 3 ? 1 : o.Deger) : o.Deger;
                        mira3D?.YumrukBaslat(poz);
                        yon.y = 0f;
                        float yumrukYay = FenerliYay(DalgaSavasSimulasyonu.KomboYayDerece);
                        if (isiklar != null) isiklar.YumrukYayi(bas, yon.normalized, _sim.EldivenMenzili, yumrukYay, poz);
                        else vfx?.YumrukYayi(bas, yon.normalized, _sim.EldivenMenzili, yumrukYay, poz);
                        ses?.YumrukCal(o.Kritik);
                        if (o.Kritik)
                        {
                            kamera?.Sars(0.10f, 0.10f);
                            Ayarlar.Titret(15);
                        }
                        break;
                    }

                case DalgaOlayTuru.KulePatladi:
                    AlanPatlamasi(ZeminYuksekligi.Yer(o.Hedef), DalgaSavasSimulasyonu.KulePatlamaYaricapi);
                    kamera?.Sars(0.16f, 0.18f);
                    ses?.PatlamaCal();
                    break;

                case DalgaOlayTuru.CanDalgasi:
                    kamera?.Sars(0.16f, 0.18f);
                    ses?.IsabetCal();
                    break;

                case DalgaOlayTuru.FenerCemberiFirladi:
                    kamera?.Sars(0.08f, 0.12f);
                    ses?.SavurmaCal();
                    break;

                case DalgaOlayTuru.HarlamaPatladi:
                    kamera?.Sars(0.11f, 0.12f);
                    ses?.HarlamaCal();
                    break;

                case DalgaOlayTuru.AtesCemberiYayildi:
                    kamera?.Sars(0.08f, 0.12f);
                    ses?.HarlamaCal();
                    break;

                case DalgaOlayTuru.BuharPatlamasi:
                    vfx?.TepkimeYazisiGoster(ZeminYuksekligi.Yer(o.Hedef), "BUHAR PATLAMASI", new Color32(0xD8, 0xF3, 0xFF, 0xFF));
                    kamera?.Sars(0.14f, 0.16f);
                    ses?.BuharPatlamasiCal();
                    break;

                case DalgaOlayTuru.BuzKirigi:
                    if (o.Kritik)
                    {
                        vfx?.TepkimeYazisiGoster(ZeminYuksekligi.Yer(o.Baslangic), "BUZ KIRIĞI", new Color32(0x7C, 0xD4, 0xFF, 0xFF));
                        kamera?.Sars(0.12f, 0.14f);
                        ses?.BuzKirigiCal();
                    }
                    break;

                case DalgaOlayTuru.SimsekKulesiSicradi:
                    if (isiklar == null) vfx?.BuzKivilcim(ZeminYuksekligi.Yer(o.Hedef, 0.3f));
                    break;

                case DalgaOlayTuru.KivilcimCakti:
                    if (isiklar == null) vfx?.BuzKivilcim(ZeminYuksekligi.Yer(o.Hedef, 0.3f));
                    break;

                case DalgaOlayTuru.KalkanYenilendi:
                case DalgaOlayTuru.KalkanEmdi:
                    if (isiklar != null) isiklar.KalkanArki(ZeminYuksekligi.Yer(_sim.OyuncuKonum));
                    else vfx?.KalkanParlamasi(ZeminYuksekligi.Yer(_sim.OyuncuKonum));
                    break;

                case DalgaOlayTuru.KiragiCatladi:
                case DalgaOlayTuru.DoluYagdi:
                case DalgaOlayTuru.UgultuItti:
                    ses?.IsabetCal();
                    break;

                case DalgaOlayTuru.DalgaBasladi:
                    if (_sim.BossDalgasiMi(o.Deger))
                    {
                        BannerGoster("TOKMAK GELİYOR!", BannerMercan);
                        kamera?.Sars(0.3f, 0.35f);
                    }
                    else if (_sim.SeferYolda) BannerGoster("YANAN HATTI İZLE", BannerSafran);
                    else if (_sim.JeneratorHazir) BannerGoster("JENERATÖR HAZIR  •  FENERİ YAK", BannerSafran);
                    break;

                case DalgaOlayTuru.BakirHatParladi:
                    BannerGoster("BAKIR HAT YÜKLENİYOR", BannerSafran);
                    break;

                case DalgaOlayTuru.BakirHatBosaldi:
                    sektor?.HatBosaldi(vfx != null ? vfx.BakirKivilcim : (Action<Vector3>)null);
                    ses?.PatlamaCal();
                    Ayarlar.Titret(40);
                    break;

                case DalgaOlayTuru.KabukZirhiKirildi:
                    vfx?.KabukSicramaEfekti(ZeminYuksekligi.Yer(o.Hedef));
                    break;

                case DalgaOlayTuru.BossDisHalka:
                    kamera?.Sars(0.24f, 0.4f);
                    ses?.IsabetCal();
                    break;

                case DalgaOlayTuru.DusmanCekildi:
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu cekilen) && cekilen != null)
                    {
                        vfx?.KabukDagilmasi(cekilen.transform.position, Vector3.zero, false);
                        cekilen.Ol(new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y).normalized);
                        _dusmanObjeleri.Remove(o.HedefId);
                    }
                    break;

                case DalgaOlayTuru.BossYenildi:
                    BannerGoster("TOKMAK DEVRİLDİ", BannerNane);
                    GecikmeliKartAc(1f);
                    break;

                case DalgaOlayTuru.KayitAlindi:
                    BannerGoster("KAYIT ALINDI  •  TAM CAN", BannerNane);
                    break;

                case DalgaOlayTuru.BossHucumBasladi:
                    kamera?.Sars(0.2f, 0.3f);
                    break;

                case DalgaOlayTuru.AtesEdildi:
                    // Ağır okun ışığı ve sesi AgirOkAtildi olayındadır.
                    mira3D?.AtesTepkisi(_sim.SinifPasifi && o.Kritik);
                    if (_sim.SinifPasifi && o.Kritik) break;
                    if (isiklar != null && _sim.SinifPasifi)
                    {
                        _dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu okHedefi);
                        isiklar.Ok(namlu, okHedefi, ZeminYuksekligi.Yer(o.Hedef));
                    }
                    else if (isiklar != null)
                    {
                        _dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu arkHedefi);
                        isiklar.Ark(namlu, arkHedefi, ZeminYuksekligi.Yer(o.Hedef), o.Kritik);
                    }
                    else
                    {
                        vfx?.IgneIziGoster(namlu, ZeminYuksekligi.Yer(o.Hedef));
                        vfx?.TufekKivilcimi(ZeminYuksekligi.Yer(o.Hedef, 0.2f));
                    }
                    Namlu(namlu, ZeminYuksekligi.Yer(o.Hedef), false);
                    ses?.AtesCal();
                    break;

                case DalgaOlayTuru.CekicHazirlandi:
                    mira3D?.CekicBaslat(o.Kritik);
                    ses?.SavurmaCal();
                    break;

                case DalgaOlayTuru.CekicSavruldu:
                    {
                        Vector3 bas = ZeminYuksekligi.Yer(o.Baslangic);
                        Vector3 hedef = ZeminYuksekligi.Yer(o.Hedef);
                        bool temasVar = o.Deger > 0;
                        mira3D?.CekicTemasSonucu(temasVar);
                        Vector3 yon = hedef - bas;
                        yon.y = 0f;
                        if (yon.sqrMagnitude < 1e-4f)
                        {
                            yon = mira3D != null ? mira3D.transform.forward : Vector3.forward;
                        }
                        float sopaYay = FenerliYay(_sim.Sabitler.CekicYayDerece);
                        // Tam turu KiranSavurma çizer.
                        if (_sim.SinifPasifi && o.Kritik) { }
                        else if (isiklar != null) isiklar.SopaYayi(bas, yon.normalized, _sim.CekicMenzili, sopaYay);
                        else vfx?.CekicYayiGoster(bas, yon.normalized, _sim.CekicMenzili, sopaYay);
                        if (temasVar)
                        {
                            if (isiklar != null) isiklar.SopaTemasi(hedef, yon.normalized);
                            vfx?.KabukSicramaEfekti(hedef);
                            kamera?.Sars(0.09f, 0.09f);
                            ses?.CekicIsabetCal();
                        }
                        break;
                    }

                case DalgaOlayTuru.YayBicagiSavruldu:
                    {
                        // Hedef yayın ucudur; HedefId açı, Kritik Hilal turu.
                        Vector3 merkez = ZeminYuksekligi.Yer(o.Baslangic);
                        Vector3 uc = ZeminYuksekligi.Yer(o.Hedef) - merkez;
                        float aci = o.Kritik ? o.HedefId : FenerliYay(o.HedefId);
                        if (isiklar != null) isiklar.YayBicagiYayi(merkez, uc, uc.magnitude, aci, o.Kritik, _sim.DalSeviyesi("M"));
                        else vfx?.YayBicagiGoster(merkez, uc, uc.magnitude, aci, o.Kritik);
                        if (o.Kritik) kamera?.Sars(0.07f, 0.1f);
                        break;
                    }

                case DalgaOlayTuru.IkizDarbeYankisi:
                    {
                        // Baslangic yankının çıktığı karşı uç, Hedef ilk yayın merkezi, HedefId açı.
                        Vector3 karsi = ZeminYuksekligi.Yer(o.Baslangic);
                        Vector3 merkez = ZeminYuksekligi.Yer(o.Hedef);
                        Vector3 uc = karsi - merkez;
                        Vector3 bas = pirpir3D != null ? pirpir3D.Konum() : karsi + Vector3.up * 1.4f;
                        pirpir3D?.AtesTepkisi(merkez + Vector3.up * 0.5f);
                        vfx?.PirpirYankiYayiGoster(bas, karsi, 0.19f);
                        vfx?.IkizDarbeBirlesmesi(merkez, uc.normalized, uc.magnitude, o.HedefId);
                        ses?.IsabetCal();
                        break;
                    }

                case DalgaOlayTuru.YavruAtesEdildi:
                    {
                        // Yavru ayrı model değildir: Pırpır'dan ters yöne kıvrılan ince nane izi.
                        Vector3 bas = pirpir3D != null
                            ? pirpir3D.Konum()
                            : ZeminYuksekligi.Yer(o.Baslangic, 1.4f);
                        Vector3 hedef = ZeminYuksekligi.Yer(o.Hedef);
                        vfx?.YavruIziGoster(bas, hedef + Vector3.up * 0.5f);
                        break;
                    }

                case DalgaOlayTuru.PetAtesEdildi:
                    {
                        Vector3 bas = pirpir3D != null
                            ? pirpir3D.Konum()
                            : ZeminYuksekligi.Yer(o.Baslangic, 1.4f);
                        Vector3 hedef = ZeminYuksekligi.Yer(o.Hedef);
                        pirpir3D?.AtesTepkisi(hedef + Vector3.up * 0.5f);
                        if (isiklar != null && OrmanCilasi)
                        {
                            isiklar.RuhOku(bas, hedef + Vector3.up * 0.55f);
                            ses?.RuhOkuCal();
                            break;
                        }
                        vfx?.PirpirYankiYayiGoster(bas, hedef, 0.19f);
                        vfx?.MermiFirlat(bas, hedef + Vector3.up * 0.5f);
                        break;
                    }

                case DalgaOlayTuru.DusmanVuruldu:
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu dk) && dk != null)
                    {
                        var vurusYonu = new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y);
                        dk.VurusTepkisi(o.Kritik, vurusYonu);
                        if (isiklar != null) dk.Savur(vurusYonu, dk.sert ? (o.Kritik ? 0.34f : 0.19f) : o.Kritik ? 0.24f : 0.13f);
                        if (isiklar != null && dk.sert)
                        {
                            dk.KabukOlcusu(out float darbeTepe, out _);
                            isiklar.DarbeCizgileri(ZeminYuksekligi.Yer(o.Hedef, darbeTepe * 0.6f), vurusYonu, o.Kritik);
                        }
                        // Kritik = çekiç/yay isabeti.
                        if (o.Kritik) dk.Tut();
                    }
                    if (isiklar == null) vfx?.IsabetEfekti(ZeminYuksekligi.Yer(o.Hedef), o.Kritik);
                    else if (o.Kritik)
                    {
                        mira3D?.Tut(YerelTutma);
                        if (OrmanCilasi) kamera?.Durt(new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y), 0.03f);
                        else kamera?.Sars(0.09f, 0.08f);
                    }
                    if (_sim.KapanAcik && isiklar == null) vfx?.YesilKivilcim(ZeminYuksekligi.Yer(o.Hedef), 0.7f);
                    bool vurgulu = OrmanCilasi && (o.Kritik || _buKareOlenler.Contains(o.HedefId));
                    vfx?.HasarSayisiGoster(ZeminYuksekligi.Yer(o.Hedef), o.Deger, o.Kritik, vurgulu, OrmanCilasi);
                    if (_sim.TurRitmi && dk != null && dk.tur == DusmanTuru.Kabuk)
                    {
                        isiklar?.MetalKivilcim(ZeminYuksekligi.Yer(o.Hedef), new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y));
                        ses?.ZirhCal();
                    }
                    else if (OrmanCilasi) ses?.SilahIsabetCal(_sim.Silah, o.Kritik);
                    else if (o.Kritik) ses?.CekicIsabetCal();
                    else ses?.IsabetCal();
                    break;

                case DalgaOlayTuru.DusmanOldu:
                    if (o.Kritik && isiklar != null)
                    {
                        Vector3 bossYer = ZeminYuksekligi.Yer(o.Hedef);
                        isiklar.BossOlumPatlamasi(bossYer);
                        kamera?.TokSars(0.28f, 0.45f);
                        kamera?.Yakinlas(0.035f, 0.24f);
                        ses?.BossOlumCal();
                        Ayarlar.Titret(65);
                        if (OrmanCilasi) BossSandikDusur(bossYer);
                    }
                    else if (isiklar != null)
                    {
                        isiklar.OlumCakmasi(ZeminYuksekligi.Yer(o.Hedef), new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y), o.Kritik);
                        mira3D?.Tut(YerelTutma);
                        if (OrmanCilasi) OlumDarbesi(new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y));
                        else if (!o.Kritik) kamera?.Sars(0.10f, 0.09f);
                    }
                    else vfx?.OlumEfekti(ZeminYuksekligi.Yer(o.Hedef), o.Kritik);
                    bool oluVar = _dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu olu) && olu != null;
                    if (_sim.TurRitmi && oluVar) vfx?.KabukDagilmasi(ZeminYuksekligi.Yer(o.Hedef), new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y), olu.tur);
                    else vfx?.KabukDagilmasi(ZeminYuksekligi.Yer(o.Hedef), new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y), o.Kritik);
                    if (o.Kritik) kamera?.Sars(0.35f, 0.25f);
                    if (oluVar)
                    {
                        if (_sim.TurRitmi && olu.tur == DusmanTuru.Kabuk)
                        {
                            ses?.ZirhCal();
                            kamera?.Sars(0.16f, 0.14f);
                        }
                        else if (OrmanCilasi)
                        {
                            ses?.BocekOlumCal(_sim.ZincirSayisi);
                        }
                        Vector3 itme = new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y).normalized;
                        olu.Ol(itme);
                        // Öldürücü vuruşta gövde önce kısa an donar, sonra devrilir.
                        if (isiklar != null) olu.Tut();
                        _dusmanObjeleri.Remove(o.HedefId);
                    }
                    break;

                case DalgaOlayTuru.AsitYakti:
                case DalgaOlayTuru.AsitSicradi:
                case DalgaOlayTuru.MantarFirlatti:
                case DalgaOlayTuru.MantarIndi:
                case DalgaOlayTuru.KopruCatirdadi:
                case DalgaOlayTuru.KopruCoktu:
                case DalgaOlayTuru.SandikAcildi:
                case DalgaOlayTuru.GizliKoseAcildi:
                    CevreOlayi(o);
                    break;

                case DalgaOlayTuru.CaliyaGirildi:
                    CaliTepkisi(o.HedefId, o.Hedef, 5, 1.05f);
                    break;

                case DalgaOlayTuru.CalidanCikildi:
                    CaliTepkisi(o.HedefId, o.Baslangic, 7, 1.25f);
                    break;

                case DalgaOlayTuru.CaliHazir:
                    CaliTepkisi(o.HedefId, o.Hedef, 3, 0.85f);
                    break;

                case DalgaOlayTuru.DusmanUyandi:
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu uyanan) && uyanan != null)
                    {
                        bool akin = o.Deger == (int)UyanmaNedeni.Jenerator && _sim.Harita != null && _sim.Harita.KusatmaAkini;
                        uyanan.Uyan(akin ? 0.75f : 0f);
                        if (akin && isiklar != null)
                        {
                            uyanan.KabukOlcusu(out float tepe, out _);
                            isiklar.UyanisParlamasi(uyanan.transform.position, uyanan.transform.forward, tepe);
                        }
                    }
                    break;

                case DalgaOlayTuru.AgirOkAtildi:
                case DalgaOlayTuru.ZincirBuyusu:
                case DalgaOlayTuru.KiranSavurma:
                case DalgaOlayTuru.GolgePatlamasi:
                case DalgaOlayTuru.DikenliKilitlendi:
                case DalgaOlayTuru.DikenliFirladi:
                case DalgaOlayTuru.DikenliGomuldu:
                case DalgaOlayTuru.GuveGerildi:
                case DalgaOlayTuru.GuveDaldi:
                    AksiyonOlayi(o, namlu);
                    break;

                case DalgaOlayTuru.PusuVurusu:
                    isiklar?.PusuParlamasi(ZeminYuksekligi.Yer(o.Hedef), new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y).normalized);
                    kamera?.Sars(0.10f, 0.10f);
                    ses?.PusuCal();
                    Ayarlar.Titret(20);
                    break;

                case DalgaOlayTuru.AltinBelirdi:
                    BannerGoster("ALTIN ATEŞBÖCEĞİ  •  YAKALA!", BannerSafran);
                    ses?.AltinBelirCal();
                    break;

                case DalgaOlayTuru.AltinYakalandi:
                    BannerGoster("ALTIN ATEŞBÖCEĞİ  •  +" + o.Deger + " POLEN", BannerSafran);
                    isiklar?.AltinPatlama(ZeminYuksekligi.Yer(o.Hedef));
                    kamera?.Sars(0.12f, 0.14f);
                    ses?.AltinYakalaCal();
                    Ayarlar.Titret(35);
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu yakalanan) && yakalanan != null)
                    {
                        if (yakalanan.altin != null) yakalanan.altin.enabled = false;
                        yakalanan.Ol(Vector3.zero);
                    }
                    _dusmanObjeleri.Remove(o.HedefId);
                    break;

                case DalgaOlayTuru.AltinKacti:
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu kacan) && kacan != null)
                    {
                        if (kacan.altin != null) kacan.altin.Kac(new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y));
                        else kacan.Ol(Vector3.zero);
                    }
                    _dusmanObjeleri.Remove(o.HedefId);
                    break;

                case DalgaOlayTuru.IntikamBelirdi:
                    BannerGoster("SENİ DEVİREN " + TurAdi((DusmanTuru)o.Deger) + " BURADA", BannerIntikam);
                    if (_intikam != null) _intikam.Vurgula();
                    ses?.IntikamBelirCal();
                    break;

                case DalgaOlayTuru.IntikamAlindi:
                    if (_intikam != null) _intikam.Birak();
                    if (_sim.IntikamTuru.HasValue && OyuncuProfili.Kayit.IntikamTemizle(_sim.IntikamTuru.Value)) OyuncuProfili.Kaydet();
                    BannerGoster("İNTİKAM ALINDI  •  +" + o.Deger + " POLEN  •  +" + _sim.Sabitler.IntikamCan + " CAN", BannerSafran);
                    isiklar?.IntikamZaferi(ZeminYuksekligi.Yer(o.Hedef), ZeminYuksekligi.Yer(_sim.OyuncuKonum));
                    kamera?.Sars(0.16f, 0.16f);
                    ses?.IntikamZaferCal();
                    Ayarlar.Titret(45);
                    break;

                case DalgaOlayTuru.AvciYaklasiyor:
                    BannerGoster("GECE AVCISI YAKLAŞIYOR", BannerLanet);
                    ses?.AvciUyariCal();
                    kamera?.Sars(0.07f, 0.45f);
                    Ayarlar.Titret(50);
                    break;

                case DalgaOlayTuru.AvciBelirdi:
                    BannerGoster("ÇALIYA SAKLAN VEYA IŞIĞA KAÇ", BannerLanet);
                    break;

                case DalgaOlayTuru.AvciGerildi:
                    ses?.AvciGerilCal();
                    break;

                case DalgaOlayTuru.AvciDaldi:
                    isiklar?.AvciSavrulmasi(ZeminYuksekligi.Yer(o.Baslangic), new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y).normalized);
                    ses?.AvciDalisCal();
                    break;

                case DalgaOlayTuru.AvciCekildi:
                    BannerGoster("GECE AVCISI İZİNİ KAYBETTİ", BannerNane);
                    ses?.AvciCekilCal();
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu karanliga) && karanliga != null)
                    {
                        var uzaga = new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y);
                        isiklar?.AvciSavrulmasi(ZeminYuksekligi.Yer(o.Hedef), uzaga.normalized);
                        if (karanliga.avci != null) karanliga.avci.Cekil(uzaga);
                        else karanliga.Ol(Vector3.zero);
                    }
                    _dusmanObjeleri.Remove(o.HedefId);
                    break;

                case DalgaOlayTuru.ZincirOdulu:
                    isiklar?.ZincirPariltisi(ZeminYuksekligi.Yer(o.Hedef));
                    ZincirGuncelle(true);
                    if (_zincir != null) _zincir.OdulParlamasi();
                    ses?.ZincirOduluCal();
                    break;

                case DalgaOlayTuru.OyuncuHasarAldi:
                    mira3D?.HasarTepkisi();
                    Ayarlar.Titret(60);
                    if (_hasarDarbesi == null)
                    {
                        kamera?.Sars(0.26f, 0.16f);
                        break;
                    }
                    {
                        // Darbe kaynaktan oyuncuya gelir: kamera ve kıvılcım o yöne savrulur.
                        var darbe = new Vector3(o.Hedef.X - o.Baslangic.X, 0f, o.Hedef.Y - o.Baslangic.Y);
                        _hasarDarbesi.Vur(o.Deger / Mathf.Max(1f, _sim.OyuncuMaxCan * 0.2f));
                        kamera?.Sars(0.10f, 0.14f);
                        kamera?.Darbe(darbe, 0.24f);
                        if (isiklar != null) isiklar.MiraDarbesi(ZeminYuksekligi.Yer(_sim.OyuncuKonum), darbe.normalized);
                        ses?.DarbeCal();
                        _durma = DarbeDurmasi;
                        mira3D?.Tut(DarbeDurmasi);
                        YakinlariTut(_sim.OyuncuKonum, 12f);
                    }
                    break;

                case DalgaOlayTuru.BossDarbeIndi:
                    if (isiklar != null) isiklar.Catlak(ZeminYuksekligi.Yer(o.Hedef), 3f, true);
                    else vfx?.OlumEfekti(ZeminYuksekligi.Yer(o.Hedef), true);
                    kamera?.Sars(0.32f, 0.22f);
                    break;

                case DalgaOlayTuru.KabukZirhiTuttu:
                    if (isiklar != null) isiklar.ZirhArki(ZeminYuksekligi.Yer(o.Hedef), ZeminYuksekligi.Yer(o.Baslangic), _sim.Sabitler.KabukOnYayDerece);
                    else sektor?.ZirhYayi(ZeminYuksekligi.Yer(o.Hedef), ZeminYuksekligi.Yer(o.Baslangic), _sim.Sabitler.KabukOnYayDerece);
                    break;

                case DalgaOlayTuru.KosucuUyariBasladi:
                    if (!_sim.TurRitmi) break;
                    // Kısa uyarı üç kanaldan okunur: yanan damar, baştaki yıldız ve 0,35 sn tıslama sesi.
                    if (_dusmanObjeleri.TryGetValue(o.HedefId, out Dusman3DKontrolcu gerilen) && gerilen != null)
                        isiklar?.HamleUyarisi(gerilen.transform.position + gerilen.transform.forward * 0.45f + Vector3.up * 0.75f);
                    ses?.KosucuUyariCal();
                    break;

                case DalgaOlayTuru.YakinHamleHazirlandi:
                    // Uyarının kendisi böceğin gerilen gövdesi ve yanan damarıdır; kısa ses onu destekler.
                    ses?.UiTikCal();
                    break;

                case DalgaOlayTuru.YakinHamleBasladi:
                    vfx?.AyakTozu(ZeminYuksekligi.Yer(o.Baslangic, 0.06f), true);
                    break;

                case DalgaOlayTuru.AsitFirlatildi:
                    ses?.AsitAtisCal();
                    break;

                case DalgaOlayTuru.AsitDustu:
                    _damlalar.Sicrama(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.TukurenDamlaYaricap);
                    ses?.AsitCarpmaCal();
                    break;

                case DalgaOlayTuru.XpToplandı:
                    ses?.XpToplaCal();
                    if (OrmanCilasi)
                    {
                        isiklar?.XpEmilimParlamasi(ZeminYuksekligi.Yer(_sim.OyuncuKonum));
                        XpBarNabiz();
                    }
                    break;

                case DalgaOlayTuru.KaziciCikti:
                    sektor?.YuvadanCikti(ZeminYuksekligi.Yer(o.Hedef));
                    vfx?.KabukSicramaEfekti(ZeminYuksekligi.Yer(o.Hedef));
                    kamera?.Sars(0.18f, 0.18f);
                    break;

                case DalgaOlayTuru.AnacDogurdu:
                    sektor?.YuvadanCikti(ZeminYuksekligi.Yer(o.Hedef));
                    break;

                case DalgaOlayTuru.KosucuSersemledi:
                    vfx?.KabukSicramaEfekti(ZeminYuksekligi.Yer(o.Hedef));
                    kamera?.Sars(0.1f, 0.12f);
                    ses?.IsabetCal();
                    break;

                case DalgaOlayTuru.DusmanDogdu:
                    if (o.Deger == 1) sektor?.YuvadanCikti(ZeminYuksekligi.Yer(o.Baslangic));
                    break;

                case DalgaOlayTuru.KasaPatladi:
                    sektor?.KasaPatladi(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.KasaYaricap);
                    AlanPatlamasi(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.KasaYaricap);
                    vfx?.KabukSicramaEfekti(ZeminYuksekligi.Yer(o.Hedef));
                    kamera?.Sars(0.34f, 0.24f);
                    ses?.KasaPatlamaCal();
                    Ayarlar.Titret(40);
                    break;

                case DalgaOlayTuru.JeneratorSarjBasladi:
                    if (_sim.Harita != null && _sim.Harita.KusatmaAkini)
                    {
                        isiklar?.JeneratorUyanisi(ZeminYuksekligi.Yer(o.Hedef));
                        sektor?.HatUyandi(_sim.AktifJeneratorSirasi);
                        kamera?.Yakinlas(0.032f, 0.18f);
                        kamera?.TokSars(0.16f, 0.42f);
                        ses?.KusatmaAcilisCal();
                        ses?.JeneratorSarjBasladiCal();
                        Ayarlar.Titret(60);
                        KusatmaSeridiGoster(o.Deger / 1000);
                        break;
                    }
                    kamera?.Sars(0.14f, 0.18f);
                    vfx?.BakirKivilcim(ZeminYuksekligi.Yer(o.Hedef, 0.3f));
                    if (OrmanCilasi) ses?.JeneratorSarjBasladiCal();
                    if (_sim.KusatmaSuruyor) BannerGoster($"KUŞATMA  •  {o.Deger / 1000} SN DAYAN", BannerMercan);
                    break;

                case DalgaOlayTuru.JeneratorTamamlandi:
                    ses?.JeneratorSarjGuncelle(false, 0f);
                    jenerator?.Guncelle(_sim);
                    foreach (BolgeJeneratorGorunumu j in ekJeneratorler) j.Guncelle(_sim);
                    if (mimari != null) mimari.Aydinlat(0.7f);
                    kamera?.Sars(0.3f, 0.25f);
                    if (isiklar != null) isiklar.Catlak(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.SokYaricap, true);
                    else vfx?.SokDalgasi(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.SokYaricap);
                    if (OrmanCilasi)
                    {
                        _hasarDarbesi?.RahatlamaParlamasi();
                        isiklar?.KusatmaParlamasi(ZeminYuksekligi.Yer(o.Hedef), _sim.Sabitler.SokYaricap);
                        ses?.KusatmaTamamAkorCal();
                    }
                    else ses?.PatlamaCal();
                    SokSavur();
                    if (!_sim.SeferVar) BannerGoster((_sim.KapiVar ? "KAPI AÇILDI" : "FENER YANDI") + "  •  +" + o.Deger + " CAN", BannerNane);
                    // Bakır hat boşalması ve aydınlanma görünsün.
                    GecikmeliKartAc(0.8f);
                    break;

                case DalgaOlayTuru.JeneratorOduluVerildi:
                    BannerGoster("IŞIK AĞI YANDI  •  " + (_sim.Jeneratorler[o.HedefId - 1].Odul == JeneratorOdulu.EkPolen ? "+" + o.Deger + " POLEN" : "TAM CAN"), BannerNane);
                    break;

                case DalgaOlayTuru.OdulAlindi:
                    jenerator?.OdulToplandi();
                    BannerGoster("SERA ÖDÜLÜ  •  +" + o.Deger + " XP", BannerSafran);
                    break;

                case DalgaOlayTuru.SeviyeAtlandi:
                    ses?.SeviyeCal();
                    if (OrmanCilasi)
                    {
                        isiklar?.SeviyeHalkasi(ZeminYuksekligi.Yer(_sim.OyuncuKonum));
                        _hasarDarbesi?.SeviyeParlamasi();
                        girisKontrolcu?.Sifirla();
                        _seviyeAgirCekimKalan = SeviyeAgirCekimSuresi;
                    }
                    else KartSeciminiAc();
                    break;

                case DalgaOlayTuru.ZaferKazanildi:
                    KosuyuKaydet();
                    girisKontrolcu?.Sifirla();
                    mira3D?.ZaferTepkisi();
                    if (OrmanCilasi) DOVirtual.DelayedCall(1.35f, () => SonucAc(true), false).SetTarget(this);
                    else SonucAc(true);
                    break;

                case DalgaOlayTuru.YenilgiOldu:
                    KosuyuKaydet();
                    mira3D?.DusmeTepkisi();
                    SonucAc(false);
                    break;
            }
        }

        /// <summary>Simülasyon kartta beklerken olay görünsün diye panel kısa gecikmeyle açılır.</summary>
        private void GecikmeliKartAc(float gecikme)
        {
            if (_sim.Durum != SavasDurumu.KartSecimi) return;
            girisKontrolcu?.Sifirla();
            mira3D?.Dur();
            DOVirtual.DelayedCall(gecikme, () => { ses?.SeviyeCal(); KartSeciminiAc(); }, false).SetTarget(this);
        }

        private void SokSavur()
        {
            for (int i = 0; i < _sim.Dusmanlar.Count; i++)
            {
                DusmanVarligi d = _sim.Dusmanlar[i];
                if (!d.Hayatta || !_dusmanObjeleri.TryGetValue(d.Id, out Dusman3DKontrolcu k) || k == null) continue;
                Vector3 yeni = ZeminYuksekligi.Yer(d.Konum);
                if ((yeni - k.transform.position).sqrMagnitude > 0.25f) k.transform.DOMove(yeni, 0.3f).SetEase(Ease.OutCubic);
            }
        }

        private void DusmanlariEsitle(float dt)
        {
            for (int i = 0; i < _sim.Dusmanlar.Count; i++)
            {
                DusmanVarligi d = _sim.Dusmanlar[i];
                if (!d.Hayatta) continue;

                if (!_dusmanObjeleri.TryGetValue(d.Id, out Dusman3DKontrolcu k) || k == null)
                {
                    // Yuva boşsa mevcut böcek (yeni türlerde farklı ölçekle) yer tutar.
                    GameObject yuvaModeli = null;
                    GameObject pref;
                    float olcek = 1f;
                    switch (d.Tur)
                    {
                        case DusmanTuru.Tokmak: pref = tokmakPrefab; break;
                        case DusmanTuru.Kabuk: yuvaModeli = yuvalar != null ? yuvalar.KabukPrefab : null; pref = kabukPrefab; break;
                        case DusmanTuru.Kosucu: yuvaModeli = yuvalar != null ? yuvalar.KosucuPrefab : null; pref = kosucuPrefab; break;
                        case DusmanTuru.Tukuren: yuvaModeli = yuvalar != null ? yuvalar.TukurenPrefab : null; pref = kosucuPrefab; olcek = 0.85f; break;
                        case DusmanTuru.Kazici: yuvaModeli = yuvalar != null ? yuvalar.KaziciPrefab : null; pref = bitPrefab; olcek = 1.35f; break;
                        case DusmanTuru.AltinBocek: yuvaModeli = yuvalar != null ? yuvalar.AltinPrefab : null; pref = bitPrefab; break;
                        case DusmanTuru.GeceAvcisi: yuvaModeli = yuvalar != null ? yuvalar.AvciPrefab : null; pref = kosucuPrefab; break;
                        case DusmanTuru.Dikenli: yuvaModeli = yuvalar != null ? yuvalar.DikenliPrefab : null; pref = bitPrefab; olcek = 1.2f; break;
                        case DusmanTuru.KaranlikGuve: yuvaModeli = yuvalar != null ? yuvalar.GuvePrefab : null; pref = bitPrefab; break;
                        case DusmanTuru.Anac: yuvaModeli = yuvalar != null ? yuvalar.AnacPrefab : null; pref = kabukPrefab; olcek = 1.2f; break;
                        default: pref = bitPrefab; olcek = d.AnaId != 0 ? 0.75f : 1f; break;
                    }
                    if (yuvaModeli != null) { pref = yuvaModeli; olcek = 1f; }
                    bool bossModeli = d.Tur == DusmanTuru.Tokmak && yuvalar != null && yuvalar.BossPrefab != null;
                    if (bossModeli) pref = yuvalar.BossPrefab;
                    if (pref == null) continue;
                    GameObject go;
                    // Tokmak ve Altın tektir ve kendi bileşenlerini taşır; sürü gövdeleri havuzdan gelir.
                    if (_havuz != null && d.Tur != DusmanTuru.Tokmak && d.Tur != DusmanTuru.AltinBocek)
                    {
                        k = _havuz.Al(pref, ZeminYuksekligi.Yer(d.Konum));
                        go = k.gameObject;
                    }
                    else
                    {
                        go = Instantiate(pref, ZeminYuksekligi.Yer(d.Konum), Quaternion.identity);
                        if (!go.TryGetComponent(out k)) k = go.AddComponent<Dusman3DKontrolcu>();
                    }
                    // Yuvaya atanan model kendi ölçeğiyle gelir.
                    if (d.Tur == DusmanTuru.Tokmak && !bossModeli) go.transform.localScale *= BossBocekGorunumu.OlcekCarpani;
                    go.transform.localScale *= olcek;
                    k.temelOlcek = go.transform.localScale;
                    k.efekt = vfx;
                    k.tur = d.Tur;
                    k.ritim = _sim.TurRitmi;
                    k.sert = isiklar != null && OrmanCilasi;
                    k.FazAyarla(d.Id);
                    if (kamera != null && KenardanDogdu(d)) k.KenardanGir(kamera.GorusDisiFarki(go.transform.position, GovdeYariCapi(go, d), GovdeBoyu));
                    if (d.Tur == DusmanTuru.Tokmak)
                    {
                        // Boss kendi uyarılarını çizer: daire darbe, hat hücum.
                        k.boss = go.AddComponent<BossBocekGorunumu>();
                        k.boss.Kur(_sim.Sabitler, bossKabukMat);
                    }
                    else if (_sim.Harita != null) k.DogusTepkisi();
                    if (d.Tur == DusmanTuru.Kosucu) k.HamleHattiKur(_sim.Sabitler.KosucuHamleYariGenislik);
                    if (d.Tur == DusmanTuru.AltinBocek) k.altin = go.AddComponent<AltinBocekGorunumu>();
                    if (d.Tur == DusmanTuru.GeceAvcisi)
                    {
                        k.HamleHattiKur(_sim.Sabitler.AvciDalisYari);
                        if (go.TryGetComponent(out k.avci)) k.avci.Belir();
                    }
                    if (d.Tur == DusmanTuru.KaranlikGuve)
                    {
                        k.HamleHattiKur(_sim.Sabitler.GuveDalisYari);
                        if (go.TryGetComponent(out k.guve)) k.guve.Ac(d);
                    }
                    if (d.Intikam) IntikamIsaretle(k);
                    if (d.Tur == DusmanTuru.Tukuren || d.Tur == DusmanTuru.Kazici || d.Tur == DusmanTuru.Anac || d.Tur == DusmanTuru.Dikenli)
                    {
                        if (k.ozel != null) k.ozel.Ac();
                        else
                        {
                            k.ozel = go.AddComponent<OzelDusmanGorunumu>();
                            k.ozel.Kur(k, d.Tur, _sim.Sabitler, yuvaModeli == null);
                        }
                    }
                    _dusmanObjeleri[d.Id] = k;
                }
                k.kusatmaGerilimi = (OrmanCilasi && _sim.KusatmaSuruyor) ? Mathf.Lerp(0.35f, 1f, _sim.JeneratorSarjOrani) : 0f;
                k.DurumUygula(d, dt);
                if (k.boss != null) k.boss.Guncelle(d);
            }
        }

        private static readonly Color BannerIntikam = new Color32(0xFF, 0x8A, 0x4C, 0xFF);

        private static string TurAdi(DusmanTuru tur)
        {
            switch (tur)
            {
                case DusmanTuru.Kosucu: return "KOŞUCU";
                case DusmanTuru.Kabuk: return "KABUK";
                case DusmanTuru.Tukuren: return "TÜKÜREN";
                case DusmanTuru.Kazici: return "KAZICI";
                case DusmanTuru.Anac: return "ANAÇ";
                case DusmanTuru.Dikenli: return "DİKENLİ";
                case DusmanTuru.KaranlikGuve: return "GÜVE";
                default: return "BÖCEK";
            }
        }

        // Kızıl-altın kabuk, biraz iri gövde ve üstünde dünyayı izleyen yazı.
        private void IntikamIsaretle(Dusman3DKontrolcu k)
        {
            k.temelOlcek *= 1.14f;
            k.IntikamGoster();
            k.DogusTepkisi();
            if (_intikam == null)
            {
                Transform ebeveyn = safeAreaUyarlayici != null ? safeAreaUyarlayici.transform : dalgaYazi != null ? dalgaYazi.canvas.transform : null;
                if (ebeveyn == null) return;
                _intikam = IntikamIsareti.Olustur(ebeveyn, dalgaYazi != null ? dalgaYazi.font : null, _kameraBileseni);
            }
            _intikam.Izle(k);
        }

        private const float GovdeBoyu = 1.6f, GirisYakinligi = 1.7f;

        // Yuvadan ve Anaç'tan doğanlar bilerek görüş içindedir; yalnız kenar girişleri ekran dışından gelir.
        private bool KenardanDogdu(DusmanVarligi d)
        {
            // Örtülü girişte böcek karanlıktan yürüyerek gelir; ekran dışına taşınmaz.
            if (_sim.Harita == null || _sim.Harita.GirislerOrtulu || d.AnaId != 0) return false;
            SimVektor2[] g = _sim.Harita.Girisler;
            for (int i = 0; i < g.Length; i++) if (SimVektor2.Mesafe(g[i], d.Konum) <= GirisYakinligi) return true;
            return false;
        }

        // Bacaklar kural yarıçapından taşar; çizilen gövdenin eni ölçülür, dönüş ve perspektif için az pay eklenir.
        private static float GovdeYariCapi(GameObject go, DusmanVarligi d)
        {
            float r = d.Yaricap;
            foreach (Renderer c in go.GetComponentsInChildren<Renderer>())
                if (c is SkinnedMeshRenderer || c is MeshRenderer) r = Mathf.Max(r, Mathf.Max(c.bounds.extents.x, c.bounds.extents.z));
            return Mathf.Min(r * 1.1f + 0.05f, 2.4f);
        }

        private void XpEsitle(float dt)
        {
            for (int i = 0; i < _sim.Kristaller.Count; i++)
            {
                XpKristali x = _sim.Kristaller[i];
                if (x.Toplandi)
                {
                    if (_xpObjeleri.TryGetValue(x.Id, out XpKristalGorunumu eski) && eski != null)
                    {
                        if (vfx != null) vfx.XpKristalBirak(eski);
                        else eski.Topla();
                        _xpObjeleri.Remove(x.Id);
                    }
                    continue;
                }

                var yer = ZeminYuksekligi.Yer(x.Konum);
                if (!_xpObjeleri.TryGetValue(x.Id, out XpKristalGorunumu kristal) || kristal == null)
                {
                    kristal = vfx != null ? vfx.XpKristaliOlustur(yer, OrmanCilasi) : null;
                    if (kristal != null) _xpObjeleri[x.Id] = kristal;
                }
                else kristal.Guncelle(yer, x.Miknatisli, ZeminYuksekligi.Yer(_sim.OyuncuKonum), OrmanCilasi, dt);
            }
        }

        private void HudGuncelle()
        {
            if (canBarDolgu != null) canBarDolgu.fillAmount = _sim.OyuncuMaxCan > 0 ? _sim.OyuncuCan / (float)_sim.OyuncuMaxCan : 0f;
            if (canYazi != null) canYazi.text = _sim.Kalkan > 0 ? $"{_sim.OyuncuCan}/{_sim.OyuncuMaxCan}  +{_sim.Kalkan}" : $"{_sim.OyuncuCan}/{_sim.OyuncuMaxCan}";
            if (dalgaYazi != null) dalgaYazi.text = _sim.SarjBekliyor ? "HALKAYA DÖN" : _sim.KusatmaSuruyor ? $"KUŞATMA {Mathf.CeilToInt(_sim.KusatmaKalan)}" : _sim.SeferVar ? SeferMetni() : $"DALGA {_sim.DalgaNo}/{_sim.ToplamDalga}";

            if (dalgaIlerlemeDolgu != null)
            {
                if (_sim.DalgaNo != _sonOynananDalga)
                {
                    _sonOynananDalga = _sim.DalgaNo;
                }
                int baslangic = Mathf.Max(1, _sim.DalgaBaslangicDusmanSayisi);
                int kalan = Mathf.Clamp(_sim.DalgaKalanDusmanSayisi, 0, baslangic);
                float oran = Mathf.Clamp01(kalan / (float)baslangic);
                if (_sim.SeferVar) oran = SeferOrani();
                // İnce HUD dolumu gösterir; eski şerit kalan süreyi.
                if (_sim.KusatmaSuruyor) oran = hud != null ? _sim.JeneratorSarjOrani : 1f - _sim.JeneratorSarjOrani;
                dalgaIlerlemeDolgu.fillAmount = oran;
            }

            if (xpBarDolgu != null) xpBarDolgu.fillAmount = _sim.SonrakiSeviyeXp > 0 ? _sim.Xp / (float)_sim.SonrakiSeviyeXp : 0f;
            if (skilButonu != null) skilButonu.Guncelle(_sim);
            if (hud != null) hud.Guncelle(_sim);
            if (seviyeYazi != null) seviyeYazi.text = $"Sv. {_sim.Seviye}";

            DusmanVarligi boss = _sim.Dusmanlar.Find(d => d.Tur == DusmanTuru.Tokmak && d.Hayatta);
            if (bossBarKok != null) bossBarKok.SetActive(boss != null);
            if (boss == null) return;
            if (bossBarDolgu != null) bossBarDolgu.fillAmount = boss.Can / (float)boss.MaxCan;
            if (_bossAd == null && bossBarKok != null)
            {
                Transform ad = bossBarKok.transform.Find("BossAd");
                if (ad != null) _bossAd = ad.GetComponent<TMP_Text>();
            }
            if (_bossAd != null && boss.Can != _sonBossCan)
            {
                _sonBossCan = boss.Can;
                _bossAd.text = $"TOKMAK  •  {boss.Can}/{boss.MaxCan}";
            }
        }

        private string SeferMetni() => _sim.SeferFinalde ? "TOKMAK" : _sim.Guvende ? "GÜVENLİ IŞIK" : _sim.AktifJeneratorSirasi == 0 ? "1. JENERATÖR" : "2. JENERATÖR";

        // Yolda çubuk jeneratöre kalan yolu gösterir: yaklaştıkça dolar.
        private float SeferOrani()
        {
            if (!_sim.SeferYolda) return 1f;
            float bas = _sim.AktifJeneratorSirasi == 0 ? _sim.Harita.Baslangic.Y : _sim.Jeneratorler[_sim.AktifJeneratorSirasi - 1].Konum.Y;
            return Mathf.InverseLerp(bas, _sim.JeneratorKonum.Y - _sim.JeneratorErisimi, _sim.OyuncuKonum.Y);
        }

        private void KartSeciminiAc()
        {
            // Açılış gecikmeli çağrılır; kart bu arada seçildiyse panel dokunuşları yutarak açık kalırdı.
            if (_sim.Durum != SavasDurumu.KartSecimi) return;
            // Panel açıkken parmak bırakışı okunmaz; eski sürükleme seçimden sonra sürmesin.
            if (girisKontrolcu != null) girisKontrolcu.Sifirla();
            mira3D?.Dur();
            if (kartGorunumu == null) return;
            ZincirGuncelle(false);
            if (OrmanCilasi) skilButonu?.GorunurAyarla(false);
            // Kart açıkken oyun döngüsü HUD'a uğramaz: rozet, başlıkla aynı seviyeyi burada alır.
            if (OrmanCilasi) HudGuncelle();
            if (OrmanCilasi) kartGorunumu.Goster(_sim, i => ses?.KartAcilisCal(i), OrmanKartAraligi);
            else kartGorunumu.Goster(_sim);
        }

        private void XpBarNabiz()
        {
            if (xpBarDolgu == null) return;
            if (hud != null) { hud.XpNabzi(); return; }
            Transform bar = xpBarDolgu.transform.parent != null ? xpBarDolgu.transform.parent : xpBarDolgu.transform;
            if (!_xpBarOlcekHazir)
            {
                _xpBarTemelOlcek = bar.localScale;
                _xpBarOlcekHazir = true;
            }
            float carpan = OyuncuProfili.AzHareket ? 1.02f : 1.06f;
            bar.DOKill();
            bar.localScale = _xpBarTemelOlcek;
            bar.DOScale(_xpBarTemelOlcek * carpan, 0.055f).SetEase(Ease.OutQuad).SetUpdate(true)
                .OnComplete(() =>
                {
                    if (bar != null) bar.DOScale(_xpBarTemelOlcek, 0.12f).SetEase(Ease.InOutQuad).SetUpdate(true);
                });
        }

        private void KartSecildi(int index)
        {
            if (_sim.Durum != SavasDurumu.KartSecimi || index < 0 || index >= _sim.SunulanKartlar.Count) return;
            string secilenId = _sim.SunulanKartlar[index].Id;
            string oncekiAna = _sim.AnaDal;
            string oncekiImza = _sim.Imza;
            ses?.KartSecimCal();
            _sim.KartSec(secilenId);
            if (OrmanCilasi && _sim.Durum == SavasDurumu.DevamEdiyor) skilButonu?.GorunurAyarla(true);
            if (_sim.Durum == SavasDurumu.DevamEdiyor && kartGorunumu != null)
            {
                if (OrmanCilasi) kartGorunumu.SecimleGizle(index);
                else kartGorunumu.Gizle();
            }
            if (OrmanCilasi && _sim.Durum == SavasDurumu.DevamEdiyor)
            {
                KartSecimTepkisi(secilenId);
                bool yeniEvrim = oncekiAna == null && _sim.AnaDal != null;
                string yeniBirlesim = oncekiImza == null ? DalgaSavasSimulasyonu.BirlesimAdi(_sim.Imza) : null;
                if (yeniBirlesim != null)
                {
                    EvrimToreniBaslat(_sim.AnaDal ?? secilenId.Substring(0, 1), _sim.Imza);
                }
                else if (yeniEvrim)
                {
                    EvrimToreniBaslat(_sim.AnaDal, null);
                }
            }
            HudGuncelle();
        }

        private void KartSecimTepkisi(string kartId)
        {
            if (string.IsNullOrEmpty(kartId) || mira3D == null) return;
            Vector3 mira = ZeminYuksekligi.Yer(_sim.OyuncuKonum);
            Vector3 ileri = mira3D.transform.forward;
            switch (kartId[0])
            {
                case 'M':
                    isiklar?.YayBicagiYayi(mira, ileri, _sim.YayMenzili, _sim.YayAcisi, false, _sim.DalSeviyesi("M"));
                    ses?.SavurmaCal();
                    break;
                case 'P':
                    if (pirpir3D != null)
                    {
                        pirpir3D.SahadaAyarla(true);
                        pirpir3D.SeviyeAyarla(_sim.DalSeviyesi("P"), _sim.SuruBagiAktif);
                        pirpir3D.ParlaTepkisi();
                    }
                    isiklar?.RuhBelirme(pirpir3D != null ? pirpir3D.Konum() : mira + Vector3.up * 1.4f);
                    break;
                case 'K':
                    isiklar?.KoruyucuParlamasi(mira);
                    break;
                case 'N':
                    isiklar?.NisanciParlamasi(mira3D.NamluKonumu(), ileri);
                    break;
                case 'Z':
                    isiklar?.ElementParlamasi(mira, kartId == "Z2" || kartId == "Z3");
                    break;
                case 'F':
                    _yetenek?.FenerKartTepkisi(_sim);
                    ses?.SavurmaCal();
                    break;
                case 'A':
                    isiklar?.AtesParlamasi(mira);
                    ses?.HarlamaCal();
                    break;
            }
        }

        private void EvrimToreniBaslat(string dal, string imza)
        {
            string birlesimAdi = DalgaSavasSimulasyonu.BirlesimAdi(imza);
            bool birlesim = birlesimAdi != null;
            string ad = (birlesim ? birlesimAdi : (DalgaSavasSimulasyonu.EvrimAdi(dal) ?? dal)).ToUpper(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"));
            string alt;
            Color anaRenk, haleRenk;
            if (birlesim)
            {
                switch (imza)
                {
                    case "EZ":
                        alt = "Cep Kulesi isabetleri mor şimşek arkıyla sıçrar";
                        anaRenk = new Color(1.45f, 0.65f, 2.0f);
                        haleRenk = new Color(0.68f, 0.24f, 1.55f);
                        break;
                    case "FA":
                        alt = "Dönen fenerler yörüngede yakan amber alev izi bırakır";
                        anaRenk = new Color(2.0f, 1.56f, 0.44f);
                        haleRenk = new Color(1.32f, 0.88f, 0.14f);
                        break;
                    default: // MP: İkiz Darbe
                        alt = "Pırpır her 2. yayı öte yandan yineler";
                        anaRenk = new Color(1.90f, 1.45f, 0.55f);
                        haleRenk = new Color(1.25f, 0.65f, 0.16f);
                        break;
                }
            }
            else switch (dal)
            {
                case "N":
                    alt = "Her 4. atış iki ek hedef deler";
                    anaRenk = new Color(0.55f, 1.75f, 1.85f);
                    haleRenk = new Color(0.18f, 0.95f, 1.25f);
                    break;
                case "K":
                    alt = "Kalkanla çevrene çan dalgası yayılır";
                    anaRenk = new Color(0.55f, 1.75f, 1.15f);
                    haleRenk = new Color(0.18f, 1.05f, 0.65f);
                    break;
                case "P":
                    alt = "Yavru her 4. atışta ikinci hedefi vurur";
                    anaRenk = new Color(1.95f, 1.45f, 0.55f);
                    haleRenk = new Color(1.30f, 0.72f, 0.14f);
                    break;
                case "Z":
                    alt = "Soğuk mühür 3. darbede kırağı çatlatır";
                    anaRenk = new Color(0.85f, 1.45f, 2.0f);
                    haleRenk = new Color(0.45f, 0.45f, 1.75f);
                    break;
                case "E":
                    alt = "Kule her kurulumda enerji rayı çizer";
                    anaRenk = new Color(1.90f, 1.18f, 0.46f);
                    haleRenk = new Color(1.25f, 0.58f, 0.16f);
                    break;
                case "F":
                    alt = "Fenerler 4,5 sn'de bir dışa fırlayıp sürüyü süpürür";
                    anaRenk = new Color(2.0f, 1.52f, 0.52f);
                    haleRenk = new Color(1.35f, 0.85f, 0.18f);
                    break;
                case "A":
                    alt = "Çevrende sıcak amber alev çemberi sürüyü yakar";
                    anaRenk = new Color(2.0f, 1.56f, 0.44f);
                    haleRenk = new Color(1.32f, 0.88f, 0.14f);
                    break;
                default: // M: Hilal
                    alt = "Her 3. yay tam tur dönüp çevreyi biçer";
                    anaRenk = new Color(1.90f, 1.18f, 0.46f);
                    haleRenk = new Color(1.25f, 0.58f, 0.16f);
                    break;
            }
            _evrimAktif = true;
            _evrimAnaRenk = anaRenk;
            _evrimHaleRenk = haleRenk;

            Vector3 mira = ZeminYuksekligi.Yer(_sim.OyuncuKonum);
            // Time.timeScale durdurulmaz!
            isiklar?.EvrimToreni(mira, anaRenk, haleRenk);
            mira3D?.EvrimVurgusuAyarla(anaRenk, haleRenk);
            kamera?.Yakinlas(0.025f, 0.25f);
            if (birlesim) ses?.BirlesimAcildiCal();
            else ses?.EvrimAcildiCal();
            Ayarlar.Titret(30);

            if (_evrimSeridi == null)
            {
                Transform ebeveyn = safeAreaUyarlayici != null ? safeAreaUyarlayici.transform : dalgaYazi != null ? dalgaYazi.canvas.transform : null;
                if (ebeveyn != null) _evrimSeridi = EvrimSeridi.Olustur(ebeveyn, dalgaYazi != null ? dalgaYazi.font : null);
            }
            if (_banner != null) _banner.Gizle();
            Color uiRenk = new Color(Mathf.Clamp01(anaRenk.r * 0.65f), Mathf.Clamp01(anaRenk.g * 0.65f), Mathf.Clamp01(anaRenk.b * 0.65f), 1f);
            _evrimSeridi?.Goster((birlesim ? "BİRLEŞİM AÇILDI  •  " : "EVRİM AÇILDI  •  ") + ad, alt, uiRenk);
        }

        private void BossSandikDusur(Vector3 yer)
        {
            if (_bossSandik != null) { _bossSandik.transform.DOKill(); Destroy(_bossSandik); }
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = "BossOdulSandigi";
            if (go.TryGetComponent(out Collider c)) Destroy(c);
            if (_bossSandikMat == null)
            {
                Shader sh = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Universal Render Pipeline/Unlit");
                _bossSandikMat = new Material(sh) { name = "M_BossOdulSandigi" };
                Color pirinc = new Color32(0xD9, 0xA4, 0x4E, 0xFF);
                if (_bossSandikMat.HasProperty("_BaseColor")) _bossSandikMat.SetColor("_BaseColor", pirinc);
                if (_bossSandikMat.HasProperty("_Metallic")) _bossSandikMat.SetFloat("_Metallic", 0.72f);
                if (_bossSandikMat.HasProperty("_Smoothness")) _bossSandikMat.SetFloat("_Smoothness", 0.42f);
                if (_bossSandikMat.HasProperty("_EmissionColor"))
                {
                    _bossSandikMat.EnableKeyword("_EMISSION");
                    _bossSandikMat.SetColor("_EmissionColor", new Color(0.95f, 0.62f, 0.16f));
                }
            }
            if (go.TryGetComponent(out Renderer r))
            {
                r.sharedMaterial = _bossSandikMat;
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            }
            go.transform.position = yer + Vector3.up * 0.35f;
            go.transform.localScale = new Vector3(0.68f, 0.46f, 0.50f);
            _bossSandik = go;
            Vector3 hedef = ZeminYuksekligi.Oturt(yer, 0.24f);
            go.transform.DOJump(hedef, 1.35f, 1, 0.55f).SetEase(Ease.OutBounce).OnComplete(() =>
            {
                if (go == null) return;
                isiklar?.BossSandikParlamasi(hedef);
            });
            go.transform.DORotate(new Vector3(0f, 360f, 0f), 0.55f, RotateMode.FastBeyond360).SetEase(Ease.OutCubic);
        }

        private void KartSabitle(int index)
        {
            if (_sim.Durum != SavasDurumu.KartSecimi || index < 0 || index >= _sim.SunulanKartlar.Count) return;
            if (_sim.YolSabitle(_sim.SunulanKartlar[index].Id) && kartGorunumu != null) kartGorunumu.PinleriGuncelle(_sim);
        }

        private void KartlariYenile()
        {
            if (_sim.KartlariYenile()) KartSeciminiAc();
        }

        private void KosuyuKaydet()
        {
            _acilanBolum = null;
            foreach (BolumTanimi b in Bolumler.Tumu)
            {
                if (_sim.Durum == SavasDurumu.Zafer && b.Gerekli == _sim.AktifBolum.Id && !OyuncuProfili.Kayit.BolumAcikMi(b.Id))
                    _acilanBolum = b.Ad;
            }
            OyuncuProfili.Kayit.KosuIsle(_sim);
            OyuncuProfili.Kaydet();
        }

        private void SonucAc(bool zafer)
        {
            // Koşu kapanışı: giriş, uyarı halkaları ve yürüyen düşmanlar sonuç ekranının altında durur.
            _seviyeAgirCekimKalan = 0f;
            AnimasyonHizlariAyarla(1f);
            _hasarDarbesi?.DusukCanAyarla(false);
            ZincirGuncelle(false);
            if (_intikam != null) _intikam.Birak();
            if (OrmanCilasi) skilButonu?.GorunurAyarla(false);
            if (girisKontrolcu != null) girisKontrolcu.Sifirla();
            if (kartGorunumu != null) kartGorunumu.Gizle();
            if (duraklatButon != null) duraklatButon.gameObject.SetActive(false);
            foreach (var kv in _dusmanObjeleri) if (kv.Value != null) kv.Value.KosuBitti();
            _damlalar.Temizle();
            _yetenek.Temizle();

            if (sonucPanel == null) return;
            sonucPanel.SetActive(true);
            sonucPanel.transform.DOKill();
            sonucPanel.transform.localScale = Vector3.one * 0.8f;
            sonucPanel.transform.DOScale(1f, 0.28f).SetEase(Ease.OutBack).SetUpdate(true);
            if (sonucGorunumu != null)
            {
                string yol = _sim.SeferVar ? $"Jeneratör {_sim.Jeneratorler.FindAll(j => j.Tamamlandi).Count}/{_sim.Jeneratorler.Count}" : $"Dalga {_sim.DalgaNo}/{_sim.ToplamDalga}";
                string bilgi = $"{_sim.AktifBolum.Ad} · {yol} · {_sim.OldurulenSayisi} düşman";
                sonucGorunumu.Goster(zafer, _sim.Odul, bilgi, OyuncuProfili.Polen, _acilanBolum, _sim.KayittanDevamEdilebilir ? _sim.KayitDalgasi : 0,
                    OrmanCilasi ? OyuncuProfili.Kayit.Siradaki(_sim.IlerlemeToplami) : (SiradakiOdul?)null, _sim.SeferVar ? "IŞIKTAN DEVAM" : null);
            }
            if (zafer && vfx != null) vfx.OlumEfekti(ZeminYuksekligi.Yer(_sim.OyuncuKonum, 0.5f), true);
        }
    }
}


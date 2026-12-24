using System;
using System.Globalization;
using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    [Serializable]
    public struct SecimKarti
    {
        public ModernButonEfekti buton;
        public CanvasGroup grup;
        public Image zemin;
        public Image ikonKutusu;
        public Image ikon;
        public TMP_Text baslik;
        public TMP_Text etki;
        public TMP_Text dalYazi;
        public GameObject birlesimEtiketi;
    }

    /// <summary>Yalın kartın ek parçaları (menü 23). Dizi boşsa kart eski düzeninde kalır.</summary>
    [Serializable]
    public struct SecimKartiEki
    {
        public Image isik;
        public Image[] noktalar;
    }

    /// <summary>
    /// Koyu camdan seviye seçimi. Yalnız simülasyondaki teklifi gösterir ve tıklamayı bildirir;
    /// hangi kartın geleceğine ve yenileme hakkına simülasyon karar verir.
    /// </summary>
    public sealed class KartSecimGorunumu : MonoBehaviour
    {
        public const float SecimKorumaSn = 0.18f;

        [SerializeField] private RectTransform icerik;
        [SerializeField] private TMP_Text seviyeBaslik;
        [SerializeField] private SecimKarti[] kartlar;
        [SerializeField] private Sprite normalZemin;
        [SerializeField] private Sprite altinZemin;
        [Tooltip("Sıra: K, N, P, M, E, Z")]
        [SerializeField] private Sprite[] dalIkonlari;
        [Tooltip("Aynı sıra, renkli büyük kart ikonları (menü 16). Boş alan dalIkonlari'na döner")]
        [SerializeField] private Sprite[] yolIkonlari;
        [SerializeField] private ModernButonEfekti yenileButon;
        [SerializeField] private CanvasGroup yenileGrup;
        [SerializeField] private TMP_Text yenileYazi;
        [Header("Yalın kart (menü 23)")]
        [SerializeField] private SecimKartiEki[] ekler = Array.Empty<SecimKartiEki>();
        [SerializeField] private Sprite kartMaskesi;
        [SerializeField] private Sprite pinSimgesi;
        [Tooltip("dalIkonlari ile aynı sıra, pirinç kabartma (menü 23)")]
        [SerializeField] private Sprite[] oymaIkonlari = Array.Empty<Sprite>();

        private static readonly string[] DalKodlari = { "K", "N", "P", "M", "E", "Z", "F", "A" };
        private static readonly string[] DalAdlari = { "KORUYUCU", "NİŞANCI", "YOLDAŞ", "YAKIN DÖVÜŞ", "MÜHENDİS", "ELEMENT", "FENERLER", "ATEŞ" };
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
        // Dalın koyu cam üstünde okunan açık yazı tonu; ikon rozeti bütün dallarda aynı gece camıdır.
        private static readonly Color32[] DalYaziRengi =
        {
            new Color32(0x8F, 0xE3, 0xC6, 0xFF), new Color32(0x9F, 0xD4, 0xEA, 0xFF),
            new Color32(0xCD, 0xB8, 0xE8, 0xFF), new Color32(0xF0, 0xB2, 0x7A, 0xFF),
            new Color32(0xE8, 0xD7, 0x74, 0xFF), new Color32(0x8E, 0xC5, 0xFF, 0xFF),
            new Color32(0xFF, 0xD0, 0x72, 0xFF), new Color32(0xFF, 0xCB, 0x5C, 0xFF)
        };

        // Yalın kart tek dildir: obsidyen, antika pirinç ve sıcak altın. Türü renk değil yazı ayırır. Sıra DalKodlari.
        private static readonly int[] DalTuru = { 1, 0, 2, 0, 2, 0, 0, 0 };
        private static readonly string[] TurAdlari = { "SALDIRI", "SAVUNMA", "YOLDAŞ", "EVRİM" };
        private static readonly Color32 PirincYazi = new Color32(0xC9, 0xA2, 0x62, 0xFF);
        private static readonly Color32 SicakAltin = new Color32(0xFF, 0xC4, 0x5C, 0xFF);
        private static readonly Color NoktaBos = new Color(0.62f, 0.50f, 0.32f, 0.30f);
        private const float PinEgik = -32f;

        // Panel açıkken dünyadaki yazılar (jeneratör ödülü, sandık, hasar sayısı) çizilmez.
        private readonly System.Collections.Generic.List<Renderer> _gizlenen = new System.Collections.Generic.List<Renderer>();

        private bool Yalin => ekler.Length > 0;
        private float _acilisZamani;
        private bool _seciliyor;
        private Image _karartma;
        private Color _karartmaRenk;
        private Vector2[] _kartHedefPos;
        private GameObject[] _shimmerKlip;
        private RectTransform[] _shimmerSerit;
        private Image[] _secimParlama;
        private Texture2D _shimmerDoku;
        private Sprite _shimmerSprite;
        private Tween _kapatmaTween;
        private Image[] _pinZemin;
        private TMP_Text[] _pinYazi;
        private KartOnizleme[] _onizlemeler;

        private static readonly Color32 PinBosZemin = new Color32(0x67, 0xE5, 0xC8, 0x26);
        private static readonly Color32 PinBosYazi = new Color32(0xFC, 0xE7, 0xBE, 0xE6);
        private static readonly Color32 PinDoluZemin = new Color32(0x67, 0xE5, 0xC8, 0xFF);
        private static readonly Color32 PinDoluYazi = new Color32(0x06, 0x25, 0x33, 0xFF);

        public event Action<int> KartTiklandi;
        public event Action<int> PinTiklandi;
        public event Action YenileTiklandi;

        private void Awake()
        {
            Transform karartmaT = transform.Find("Karartma");
            if (karartmaT != null && karartmaT.TryGetComponent(out _karartma))
            {
                _karartmaRenk = _karartma.color;
            }
            KartKatmanlariniKur();
            PinleriKur();
            for (int i = 0; i < kartlar.Length; i++)
            {
                int idx = i;
                kartlar[i].buton.Tiklandi += () =>
                {
                    if (Hazir) KartTiklandi?.Invoke(idx);
                };
            }
            yenileButon.Tiklandi += () =>
            {
                if (Hazir) YenileTiklandi?.Invoke();
            };
        }

        private Sprite DalIkonu(int dal, Sprite eski) => Yalin && dal < oymaIkonlari.Length && oymaIkonlari[dal] != null ? oymaIkonlari[dal] : eski;

        private Sprite YolIkonu(int dal)
        {
            if (yolIkonlari != null && dal < yolIkonlari.Length && yolIkonlari[dal] != null) return yolIkonlari[dal];
            return dalIkonlari != null && dal < dalIkonlari.Length ? dalIkonlari[dal] : null;
        }

        private bool Hazir => !_seciliyor && Time.unscaledTime - _acilisZamani >= SecimKorumaSn;

        public void Goster(DalgaSavasSimulasyonu sim, Action<int> kartAcildiSesi = null, float kartAraligi = 0.035f)
        {
            _kapatmaTween?.Kill();
            _kapatmaTween = null;
            _seciliyor = false;
            gameObject.SetActive(true);
            _acilisZamani = Time.unscaledTime;
            IcerigiSigdir();
            seviyeBaslik.text = "SEVİYE " + sim.Seviye;
            if (Yalin) DunyaYazilari(false);

            if (_karartma != null)
            {
                _karartma.DOKill();
                Color bas = _karartmaRenk;
                bas.a = 0f;
                _karartma.color = bas;
                _karartma.DOFade(_karartmaRenk.a, 0.20f).SetEase(Ease.OutQuad).SetUpdate(true);
            }

            bool az = OyuncuProfili.AzHareket;
            for (int i = 0; i < kartlar.Length; i++)
            {
                SecimKarti k = kartlar[i];
                var rt = (RectTransform)k.buton.transform;
                rt.DOKill();
                k.grup.DOKill();
                if (_shimmerSerit != null && _shimmerSerit[i] != null) _shimmerSerit[i].DOKill();
                if (_secimParlama != null && _secimParlama[i] != null)
                {
                    _secimParlama[i].DOKill();
                    Color sp = _secimParlama[i].color;
                    sp.a = 0f;
                    _secimParlama[i].color = sp;
                }

                bool dolu = i < sim.SunulanKartlar.Count;
                k.buton.gameObject.SetActive(dolu);
                if (!dolu) continue;

                KartVerisi veri = sim.SunulanKartlar[i];
                int dal = Mathf.Max(0, Array.IndexOf(DalKodlari, veri.Dal));
                string ipucu = sim.EvrimIpucu(veri.Id);
                bool birlesim = ipucu != null;
                bool nadir = birlesim || sim.KurtarmaKartiMi(veri.Id) || sim.DalSeviyesi(veri.Dal) >= 2;
                if (birlesim)
                {
                    k.birlesimEtiketi.GetComponentInChildren<TMP_Text>(true).text = ipucu;
                    // Etiketin simgesi açan kartın yolunu gösterir.
                    Transform simge = k.birlesimEtiketi.transform.Find("Cekic");
                    if (simge != null && dalIkonlari != null && dal < dalIkonlari.Length) simge.GetComponent<Image>().sprite = DalIkonu(dal, dalIkonlari[dal]);
                }

                k.baslik.text = veri.Ad;
                k.etki.text = Yalin ? KartMetni.Etki(veri) : veri.Etki;
                string yol = sim.KurtarmaKartiMi(veri.Id) ? DalgaSavasSimulasyonu.EvrimAdi(veri.Dal).ToUpper(Turkce) + " YOLU" : DalAdlari[dal];
                k.dalYazi.text = $"{yol} · Sv. {sim.DalSeviyesi(veri.Dal) + 1}";
                k.dalYazi.color = DalYaziRengi[dal];
                k.dalYazi.gameObject.SetActive(!birlesim);
                k.birlesimEtiketi.SetActive(birlesim);
                k.zemin.sprite = birlesim ? altinZemin : normalZemin;
                if (Yalin) EkGuncelle(i, veri.Id, veri.Dal, birlesim ? 3 : DalTuru[dal], yol, sim.DalSeviyesi(veri.Dal));
                k.ikon.sprite = DalIkonu(dal, YolIkonu(dal));
                if (Yalin && _onizlemeler != null && _onizlemeler[i] != null)
                {
                    KartMineRengi(veri.Id, out Color mineKoyu, out Color mineVurgu);
                    _onizlemeler[i].Ayarla(veri.Id, mineKoyu, mineVurgu, birlesim);
                }

                k.buton.KorumayiSifirla();
                Vector2 hedefPos = _kartHedefPos != null ? _kartHedefPos[i] : rt.anchoredPosition;
                rt.anchoredPosition = hedefPos + new Vector2(0f, az ? -24f : -135f);
                rt.localScale = Vector3.one * 0.90f;
                k.grup.alpha = 0f;
                float gecikme = i * kartAraligi;
                int kartIdx = i;
                rt.DOAnchorPos(hedefPos, 0.26f).SetDelay(gecikme).SetEase(Ease.OutBack, 1.35f).SetUpdate(true);
                Tween olcekTween = rt.DOScale(1f, 0.24f).SetDelay(gecikme).SetEase(Ease.OutBack, 1.25f).SetUpdate(true);
                if (kartAcildiSesi != null) olcekTween.OnStart(() => kartAcildiSesi(kartIdx));
                k.grup.DOFade(1f, 0.16f).SetDelay(gecikme).SetUpdate(true);

                if (_shimmerKlip != null && _shimmerKlip[i] != null)
                {
                    bool gosterShimmer = nadir && !az;
                    _shimmerKlip[i].SetActive(gosterShimmer);
                    if (gosterShimmer && _shimmerSerit[i] != null)
                    {
                        _shimmerSerit[i].anchoredPosition = new Vector2(-640f, 0f);
                        DOTween.Sequence()
                            .SetTarget(_shimmerSerit[i])
                            .SetUpdate(true)
                            .AppendInterval(gecikme + 0.18f)
                            .Append(_shimmerSerit[i].DOAnchorPosX(640f, 2.3f).SetEase(Ease.InOutSine))
                            .AppendInterval(0.7f)
                            .SetLoops(-1, LoopType.Restart);
                    }
                }
            }

            PinleriGuncelle(sim);
            YenileGuncelle(sim);
        }

        private static void KartMineRengi(string kartId, out Color koyu, out Color vurgu)
        {
            if (string.IsNullOrEmpty(kartId))
            {
                koyu = new Color32(0x16, 0x1A, 0x20, 0xFF);
                vurgu = SicakAltin;
                return;
            }
            if (kartId == "Z2" || kartId == "Z3")
            {
                koyu = new Color32(0x20, 0x12, 0x33, 0xFF);
                vurgu = new Color32(0xB8, 0x7C, 0xFF, 0xFF);
                return;
            }
            switch (kartId[0])
            {
                case 'N':
                    koyu = new Color32(0x10, 0x2B, 0x30, 0xFF);
                    vurgu = new Color32(0x5B, 0xE0, 0xE5, 0xFF);
                    break;
                case 'K':
                    koyu = new Color32(0x0F, 0x2D, 0x22, 0xFF);
                    vurgu = new Color32(0x45, 0xD9, 0xA0, 0xFF);
                    break;
                case 'P':
                    koyu = new Color32(0x30, 0x1E, 0x0B, 0xFF);
                    vurgu = new Color32(0xFF, 0xB8, 0x4D, 0xFF);
                    break;
                case 'Z':
                    koyu = new Color32(0x10, 0x24, 0x36, 0xFF);
                    vurgu = new Color32(0x7C, 0xD4, 0xFF, 0xFF);
                    break;
                case 'F':
                    koyu = new Color32(0x2B, 0x1E, 0x0A, 0xFF);
                    vurgu = new Color32(0xFF, 0xC4, 0x5C, 0xFF);
                    break;
                case 'A':
                    koyu = new Color32(0x2F, 0x20, 0x08, 0xFF);
                    vurgu = new Color32(0xFF, 0xCB, 0x4A, 0xFF);
                    break;
                default: // M, E yan silahlar: bakır-altın
                    koyu = new Color32(0x2E, 0x1A, 0x0E, 0xFF);
                    vurgu = new Color32(0xE8, 0x92, 0x48, 0xFF);
                    break;
            }
        }

        private void EkGuncelle(int i, string kartId, string dal, int tur, string yol, int seviye)
        {
            SecimKartiEki e = ekler[i];
            KartMineRengi(kartId, out _, out Color vurgu);
            Color renk = tur == 3 ? (Color)SicakAltin : Color.Lerp(vurgu, SicakAltin, 0.35f);
            e.isik.DOKill();
            e.isik.color = new Color(renk.r, renk.g, renk.b, 0f);
            TMP_Text etiket = kartlar[i].dalYazi;
            etiket.gameObject.SetActive(true);
            etiket.text = TurAdlari[tur] == yol ? yol : TurAdlari[tur] + "  ·  " + yol;
            etiket.color = tur == 3 ? (Color)SicakAltin : Color.Lerp(vurgu, PirincYazi, 0.45f);
            int toplam = 0;
            foreach (KartVerisi v in DalgaSavasSimulasyonu.TumKartlar) if (v.Dal == dal) toplam++;
            for (int n = 0; n < e.noktalar.Length; n++)
            {
                Image p = e.noktalar[n];
                p.gameObject.SetActive(n < toplam);
                // Dolu: eldeki seviye. Parlak ve büyük: bu kartla kazanılacak seviye.
                p.color = n < seviye ? renk : n == seviye ? Color.Lerp(renk, Color.white, 0.72f) : NoktaBos;
                p.rectTransform.localScale = Vector3.one * (n == seviye ? 1.32f : 1f);
            }
        }

        /// <summary>Seçilen kart kısa bir altın parlamayla büyüyüp kapanırken diğer ikisi hızla solar.</summary>
        public void SecimleGizle(int secilenIdx)
        {
            if (_seciliyor) return;
            _seciliyor = true;
            _kapatmaTween?.Kill();

            if (_karartma != null)
            {
                _karartma.DOKill();
                _karartma.DOFade(0f, 0.19f).SetEase(Ease.OutQuad).SetUpdate(true);
            }

            for (int i = 0; i < kartlar.Length; i++)
            {
                SecimKarti k = kartlar[i];
                if (k.buton == null || !k.buton.gameObject.activeSelf) continue;
                var rt = (RectTransform)k.buton.transform;
                rt.DOKill();
                k.grup.DOKill();
                if (_shimmerSerit != null && _shimmerSerit[i] != null) _shimmerSerit[i].DOKill();

                if (i == secilenIdx)
                {
                    if (_secimParlama != null && _secimParlama[i] != null)
                    {
                        Image p = _secimParlama[i];
                        p.DOKill();
                        DOTween.Sequence()
                            .SetTarget(p)
                            .SetUpdate(true)
                            .Append(p.DOFade(Yalin ? 0.24f : 0.55f, 0.06f).SetEase(Ease.OutQuad))
                            .Append(p.DOFade(0f, 0.12f).SetEase(Ease.InQuad));
                    }
                    if (Yalin)
                    {
                        // Kartın çevresinden taşan yumuşak ışık; kart grubuyla birlikte söner.
                        ekler[i].isik.DOKill();
                        ekler[i].isik.DOFade(1f, 0.06f).SetEase(Ease.OutQuad).SetUpdate(true);
                    }
                    rt.DOScale(Yalin ? 1.035f : 1.07f, 0.08f).SetEase(Ease.OutQuad).SetUpdate(true);
                    k.grup.DOFade(0f, 0.12f).SetDelay(0.07f).SetEase(Ease.InQuad).SetUpdate(true);
                }
                else
                {
                    rt.DOScale(0.93f, 0.11f).SetEase(Ease.InQuad).SetUpdate(true);
                    k.grup.DOFade(0f, 0.11f).SetEase(Ease.InQuad).SetUpdate(true);
                }
            }

            _kapatmaTween = DOVirtual.DelayedCall(0.20f, Gizle, false).SetUpdate(true);
        }

        /// <summary>Sabit yolun kartları dolu rozet taşır; ilk karttan önce rozet görünmez.</summary>
        public void PinleriGuncelle(DalgaSavasSimulasyonu sim)
        {
            for (int i = 0; i < kartlar.Length && i < sim.SunulanKartlar.Count; i++)
            {
                _pinZemin[i].transform.parent.gameObject.SetActive(sim.SabitlenebilirMi);
                bool sabit = sim.SabitDal == sim.SunulanKartlar[i].Dal;
                if (Yalin)
                {
                    // Boşta eğik ve sönük; sabitlenince dik saplanır, büyür ve parlar.
                    _pinZemin[i].color = sabit ? (Color)SicakAltin : new Color(PirincYazi.r / 255f, PirincYazi.g / 255f, PirincYazi.b / 255f, 0.62f);
                    _pinZemin[i].rectTransform.localRotation = Quaternion.Euler(0f, 0f, sabit ? 0f : PinEgik);
                    _pinZemin[i].rectTransform.localScale = Vector3.one * (sabit ? 1.18f : 1f);
                    continue;
                }
                _pinZemin[i].color = sabit ? PinDoluZemin : PinBosZemin;
                _pinYazi[i].color = sabit ? PinDoluYazi : PinBosYazi;
                _pinYazi[i].text = sabit ? "SABİT" : "SABİTLE";
            }
        }

        private void KartKatmanlariniKur()
        {
            _kartHedefPos = new Vector2[kartlar.Length];
            _shimmerKlip = new GameObject[kartlar.Length];
            _shimmerSerit = new RectTransform[kartlar.Length];
            _secimParlama = new Image[kartlar.Length];
            if (Yalin) _onizlemeler = new KartOnizleme[kartlar.Length];

            _shimmerDoku = new Texture2D(32, 4, TextureFormat.RGBA32, false)
            {
                name = "AltinShimmerDoku",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int x = 0; x < 32; x++)
            {
                float u = (x + 0.5f) / 32f;
                float a = Mathf.Sin(u * Mathf.PI);
                a *= a;
                Color c = new Color(1f, 0.894f, 0.518f, a * 0.34f);
                for (int y = 0; y < 4; y++) _shimmerDoku.SetPixel(x, y, c);
            }
            _shimmerDoku.Apply(false, true);
            _shimmerSprite = Sprite.Create(_shimmerDoku, new Rect(0f, 0f, 32f, 4f), new Vector2(0.5f, 0.5f), 100f);

            for (int i = 0; i < kartlar.Length; i++)
            {
                var rt = (RectTransform)kartlar[i].buton.transform;
                _kartHedefPos[i] = rt.anchoredPosition;

                // Altın shimmer maskeli katmanı
                var klipGo = new GameObject("AltinYansimaKlip", typeof(RectTransform), typeof(RectMask2D));
                klipGo.layer = rt.gameObject.layer;
                var klipRt = (RectTransform)klipGo.transform;
                klipRt.SetParent(rt, false);
                klipRt.anchorMin = Vector2.zero;
                klipRt.anchorMax = Vector2.one;
                klipRt.offsetMin = new Vector2(6f, 6f);
                klipRt.offsetMax = new Vector2(-6f, -6f);

                var seritGo = new GameObject("AltinSerit", typeof(RectTransform), typeof(Image));
                seritGo.layer = rt.gameObject.layer;
                var seritRt = (RectTransform)seritGo.transform;
                seritRt.SetParent(klipRt, false);
                seritRt.anchorMin = seritRt.anchorMax = seritRt.pivot = new Vector2(0.5f, 0.5f);
                seritRt.sizeDelta = new Vector2(Yalin ? 90f : 220f, 620f);
                seritRt.localRotation = Quaternion.Euler(0f, 0f, -22f);
                var seritImg = seritGo.GetComponent<Image>();
                seritImg.sprite = _shimmerSprite;
                if (Yalin) seritImg.color = new Color(1f, 0.80f, 0.62f, 0.26f);
                seritImg.raycastTarget = false;
                klipGo.SetActive(false);

                _shimmerKlip[i] = klipGo;
                _shimmerSerit[i] = seritRt;

                // Seçim anında kısa sıcak parlama katmanı
                var parlamaGo = new GameObject("SecimParlama", typeof(RectTransform), typeof(Image));
                parlamaGo.layer = rt.gameObject.layer;
                var parlamaRt = (RectTransform)parlamaGo.transform;
                parlamaRt.SetParent(rt, false);
                parlamaRt.anchorMin = Vector2.zero;
                parlamaRt.anchorMax = Vector2.one;
                parlamaRt.offsetMin = Vector2.zero;
                parlamaRt.offsetMax = Vector2.zero;
                var parlamaImg = parlamaGo.GetComponent<Image>();
                parlamaImg.color = new Color(1f, 0.90f, 0.56f, 0f);
                if (kartMaskesi != null) { parlamaImg.sprite = kartMaskesi; parlamaImg.type = Image.Type.Sliced; }
                parlamaImg.raycastTarget = false;
                _secimParlama[i] = parlamaImg;

                if (Yalin && kartlar[i].ikonKutusu != null)
                {
                    _onizlemeler[i] = KartOnizleme.Kur(kartlar[i].ikonKutusu.rectTransform, kartlar[i].ikon != null ? kartlar[i].ikon.rectTransform : null);
                }
            }
        }

        // Rozet kayıtlı panele çalışma anında eklenir; kendi tıklaması kartı seçmez.
        private void PinleriKur()
        {
            _pinZemin = new Image[kartlar.Length];
            _pinYazi = new TMP_Text[kartlar.Length];
            for (int i = 0; i < kartlar.Length; i++)
            {
                int idx = i;
                SecimKarti k = kartlar[i];
                RectTransform alan = PinKutusu("Pin", k.buton.transform, new Vector2(1f, 1f), Yalin ? new Vector2(-8f, -8f) : new Vector2(-10f, -4f), Yalin ? new Vector2(128f, 128f) : new Vector2(190f, 118f));
                alan.gameObject.AddComponent<Image>().color = Color.clear;
                alan.gameObject.AddComponent<ModernButonEfekti>().Tiklandi += () =>
                {
                    if (Hazir) PinTiklandi?.Invoke(idx);
                };

                if (Yalin)
                {
                    _pinZemin[i] = PinKutusu("Raptiye", alan, new Vector2(0.5f, 0.5f), new Vector2(10f, 10f), new Vector2(50f, 50f)).gameObject.AddComponent<Image>();
                    _pinZemin[i].sprite = pinSimgesi;
                    _pinZemin[i].raycastTarget = false;
                    continue;
                }

                RectTransform rozet = PinKutusu("Rozet", alan, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(170f, 58f));
                _pinZemin[i] = rozet.gameObject.AddComponent<Image>();
                _pinZemin[i].sprite = k.birlesimEtiketi.GetComponent<Image>().sprite;
                _pinZemin[i].type = Image.Type.Sliced;
                _pinZemin[i].raycastTarget = false;

                TextMeshProUGUI yazi = PinKutusu("Metin", rozet, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(160f, 50f))
                    .gameObject.AddComponent<TextMeshProUGUI>();
                yazi.font = k.dalYazi.font;
                yazi.fontSize = 30f;
                yazi.alignment = TextAlignmentOptions.Center;
                yazi.raycastTarget = false;
                _pinYazi[i] = yazi;

                // Başlık rozetin altına girmesin.
                RectTransform baslik = k.baslik.rectTransform;
                baslik.offsetMax = new Vector2(baslik.offsetMax.x - 150f, baslik.offsetMax.y);
            }
        }

        private void DunyaYazilari(bool acik)
        {
            if (acik)
            {
                foreach (Renderer r in _gizlenen) if (r != null) r.forceRenderingOff = false;
                _gizlenen.Clear();
                return;
            }
            // Yalnız panel açılırken bir kez taranır.
            foreach (TextMeshPro yazi in FindObjectsByType<TextMeshPro>(FindObjectsInactive.Include))
                foreach (Renderer r in yazi.GetComponentsInChildren<Renderer>(true))
                {
                    if (r.forceRenderingOff) continue;
                    r.forceRenderingOff = true;
                    _gizlenen.Add(r);
                }
        }

        private void OnDisable() => DunyaYazilari(true);

        private static RectTransform PinKutusu(string ad, Transform ebeveyn, Vector2 capa, Vector2 konum, Vector2 boyut)
        {
            var rt = (RectTransform)new GameObject(ad, typeof(RectTransform)).transform;
            rt.gameObject.layer = ebeveyn.gameObject.layer;
            rt.SetParent(ebeveyn, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = capa;
            rt.anchoredPosition = konum;
            rt.sizeDelta = boyut;
            return rt;
        }

        public void Gizle()
        {
            _kapatmaTween?.Kill();
            _kapatmaTween = null;
            _seciliyor = false;
            if (_karartma != null)
            {
                _karartma.DOKill();
                _karartma.color = _karartmaRenk;
            }
            for (int i = 0; i < ekler.Length; i++) ekler[i].isik.DOKill();
            for (int i = 0; i < kartlar.Length; i++)
            {
                if (kartlar[i].buton != null)
                {
                    var rt = (RectTransform)kartlar[i].buton.transform;
                    rt.DOKill();
                    if (_kartHedefPos != null) rt.anchoredPosition = _kartHedefPos[i];
                }
                if (kartlar[i].grup != null) kartlar[i].grup.DOKill();
                if (_shimmerSerit != null && _shimmerSerit[i] != null) _shimmerSerit[i].DOKill();
                if (_shimmerKlip != null && _shimmerKlip[i] != null) _shimmerKlip[i].SetActive(false);
                if (_secimParlama != null && _secimParlama[i] != null) _secimParlama[i].DOKill();
                if (_onizlemeler != null && _onizlemeler[i] != null) _onizlemeler[i].Kapat();
            }
            gameObject.SetActive(false);
        }

        private void YenileGuncelle(DalgaSavasSimulasyonu sim)
        {
            yenileButon.gameObject.SetActive(!sim.DereceliMod);
            if (sim.DereceliMod) return;

            bool acik = sim.YenilenebilirMi;
            yenileButon.KorumayiSifirla();
            yenileYazi.text = $"Yenile ({sim.KalanYenileme})";
            yenileGrup.alpha = acik ? 1f : 0.2f;
            yenileGrup.interactable = acik;
            yenileGrup.blocksRaycasts = acik;
        }

        // Tasarım 1080x1920'dir; daha kısa (geniş) ekranda küçültülerek güvenli alana sığar.
        private void IcerigiSigdir()
        {
            float yukseklik = ((RectTransform)transform).rect.height;
            float olcek = yukseklik > 1f ? Mathf.Min(1f, yukseklik / icerik.sizeDelta.y) : 1f;
            icerik.localScale = Vector3.one * olcek;
        }

        private void OnDestroy()
        {
            _kapatmaTween?.Kill();
            if (_karartma != null) _karartma.DOKill();
            for (int i = 0; i < ekler.Length; i++) if (ekler[i].isik != null) ekler[i].isik.DOKill();
            if (_shimmerSerit != null)
            {
                for (int i = 0; i < _shimmerSerit.Length; i++) if (_shimmerSerit[i] != null) _shimmerSerit[i].DOKill();
            }
            if (_secimParlama != null)
            {
                for (int i = 0; i < _secimParlama.Length; i++) if (_secimParlama[i] != null) _secimParlama[i].DOKill();
            }
            if (_shimmerSprite != null) Destroy(_shimmerSprite);
            if (_shimmerDoku != null) Destroy(_shimmerDoku);
        }
    }
}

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
    public struct ParsomenKart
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

    /// <summary>
    /// Parşömen seviye seçimi. Yalnız simülasyondaki teklifi gösterir ve tıklamayı bildirir;
    /// hangi kartın geleceğine ve yenileme hakkına simülasyon karar verir.
    /// </summary>
    public sealed class KartSecimGorunumu : MonoBehaviour
    {
        public const float SecimKorumaSn = 0.18f;

        [SerializeField] private RectTransform icerik;
        [SerializeField] private TMP_Text seviyeBaslik;
        [SerializeField] private ParsomenKart[] kartlar;
        [SerializeField] private Sprite normalZemin;
        [SerializeField] private Sprite altinZemin;
        [Tooltip("Sıra: K, N, P, M, E, Z")]
        [SerializeField] private Sprite[] dalIkonlari;
        [Tooltip("Aynı sıra, renkli büyük kart ikonları (menü 16). Boş alan dalIkonlari'na döner")]
        [SerializeField] private Sprite[] yolIkonlari;
        [Tooltip("Seviye başlığının iki yanındaki yıldız (Free Casual GUI). Boşsa çizilmez")]
        [SerializeField] private Sprite seviyeYildizi;
        [SerializeField] private ModernButonEfekti yenileButon;
        [SerializeField] private CanvasGroup yenileGrup;
        [SerializeField] private TMP_Text yenileYazi;

        private static readonly string[] DalKodlari = { "K", "N", "P", "M", "E", "Z" };
        private static readonly string[] DalAdlari = { "KORUYUCU", "NİŞANCI", "YOLDAŞ", "YAKIN DÖVÜŞ", "MÜHENDİS", "ELEMENT" };
        private static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
        // Kutu boyası ve aynı dalın krem üstünde okunan koyu yazı tonu.
        private static readonly Color32[] DalKutu =
        {
            new Color32(0x54, 0x83, 0x72, 0xFF), new Color32(0x2E, 0x4D, 0x5A, 0xFF),
            new Color32(0x5F, 0x4E, 0x6E, 0xFF), new Color32(0x9A, 0x62, 0x3A, 0xFF),
            new Color32(0x6E, 0x66, 0x30, 0xFF), new Color32(0x2F, 0x5E, 0x8A, 0xFF)
        };
        private static readonly Color32[] DalYaziRengi =
        {
            new Color32(0x2F, 0x5C, 0x4C, 0xFF), new Color32(0x2E, 0x4D, 0x5A, 0xFF),
            new Color32(0x5F, 0x4E, 0x6E, 0xFF), new Color32(0x7E, 0x4C, 0x28, 0xFF),
            new Color32(0x5A, 0x51, 0x1C, 0xFF), new Color32(0x1F, 0x4E, 0x7A, 0xFF)
        };

        private float _acilisZamani;
        private RectTransform[] _yildiz;
        private Image[] _pinZemin;
        private TMP_Text[] _pinYazi;

        private static readonly Color32 PinBosZemin = new Color32(0x2B, 0x22, 0x33, 0x2E);
        private static readonly Color32 PinBosYazi = new Color32(0x2B, 0x22, 0x33, 0xE0);
        private static readonly Color32 PinDoluZemin = new Color32(0x2F, 0x5C, 0x4C, 0xFF);
        private static readonly Color32 PinDoluYazi = new Color32(0xF4, 0xEA, 0xD5, 0xFF);

        public event Action<int> KartTiklandi;
        public event Action<int> PinTiklandi;
        public event Action YenileTiklandi;

        private void Awake()
        {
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

        private Sprite YolIkonu(int dal) =>
            yolIkonlari != null && dal < yolIkonlari.Length && yolIkonlari[dal] != null ? yolIkonlari[dal] : dalIkonlari[dal];

        // Yıldızlar yazının gerçek genişliğine göre durur: iki haneli seviyede de binmez.
        private void YildizlariYerlestir()
        {
            if (seviyeYildizi == null) return;
            if (_yildiz == null)
            {
                _yildiz = new RectTransform[2];
                for (int i = 0; i < 2; i++)
                {
                    _yildiz[i] = PinKutusu("Yildiz", seviyeBaslik.transform, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(84f, 84f));
                    Image g = _yildiz[i].gameObject.AddComponent<Image>();
                    g.sprite = seviyeYildizi;
                    g.preserveAspect = true;
                    g.raycastTarget = false;
                }
            }
            float yari = seviyeBaslik.preferredWidth * 0.5f + 70f;
            for (int i = 0; i < 2; i++)
            {
                Vector2 hedef = seviyeBaslik.rectTransform.rect.center;
                _yildiz[i].localPosition = new Vector3(hedef.x + (i == 0 ? -yari : yari), hedef.y, 0f);
                _yildiz[i].DOKill();
                _yildiz[i].localScale = Vector3.zero;
                _yildiz[i].DOScale(1f, 0.26f).SetDelay(0.08f).SetEase(Ease.OutBack).SetUpdate(true);
            }
        }

        private void OnDestroy()
        {
            if (_yildiz != null) foreach (RectTransform y in _yildiz) y.DOKill();
        }

        private bool Hazir => Time.unscaledTime - _acilisZamani >= SecimKorumaSn;

        public void Goster(DalgaSavasSimulasyonu sim)
        {
            gameObject.SetActive(true);
            _acilisZamani = Time.unscaledTime;
            IcerigiSigdir();
            seviyeBaslik.text = "SEVİYE " + sim.Seviye;
            YildizlariYerlestir();

            for (int i = 0; i < kartlar.Length; i++)
            {
                ParsomenKart k = kartlar[i];
                Transform t = k.buton.transform;
                t.DOKill();
                k.grup.DOKill();

                bool dolu = i < sim.SunulanKartlar.Count;
                k.buton.gameObject.SetActive(dolu);
                if (!dolu) continue;

                KartVerisi veri = sim.SunulanKartlar[i];
                int dal = Mathf.Max(0, Array.IndexOf(DalKodlari, veri.Dal));
                string ipucu = sim.EvrimIpucu(veri.Id);
                bool birlesim = ipucu != null;
                if (birlesim)
                {
                    k.birlesimEtiketi.GetComponentInChildren<TMP_Text>(true).text = ipucu;
                    // Etiketin simgesi açan kartın yolunu gösterir.
                    Transform simge = k.birlesimEtiketi.transform.Find("Cekic");
                    if (simge != null) simge.GetComponent<Image>().sprite = dalIkonlari[dal];
                }

                k.baslik.text = veri.Ad;
                k.etki.text = veri.Etki;
                string yol = sim.KurtarmaKartiMi(veri.Id) ? DalgaSavasSimulasyonu.EvrimAdi(veri.Dal).ToUpper(Turkce) + " YOLU" : DalAdlari[dal];
                k.dalYazi.text = $"{yol} · Sv. {sim.DalSeviyesi(veri.Dal) + 1}";
                k.dalYazi.color = DalYaziRengi[dal];
                k.dalYazi.gameObject.SetActive(!birlesim);
                k.birlesimEtiketi.SetActive(birlesim);
                k.zemin.sprite = birlesim ? altinZemin : normalZemin;
                k.ikonKutusu.color = DalKutu[dal];
                k.ikon.sprite = YolIkonu(dal);

                k.buton.KorumayiSifirla();
                t.localScale = Vector3.one * 0.88f;
                k.grup.alpha = 0f;
                float gecikme = i * 0.035f;
                t.DOScale(1f, 0.11f).SetDelay(gecikme).SetEase(Ease.OutCubic).SetUpdate(true);
                k.grup.DOFade(1f, 0.11f).SetDelay(gecikme).SetUpdate(true);
            }

            PinleriGuncelle(sim);
            YenileGuncelle(sim);
        }

        /// <summary>Sabit yolun kartları dolu rozet taşır; ilk karttan önce rozet görünmez.</summary>
        public void PinleriGuncelle(DalgaSavasSimulasyonu sim)
        {
            for (int i = 0; i < kartlar.Length && i < sim.SunulanKartlar.Count; i++)
            {
                _pinZemin[i].transform.parent.gameObject.SetActive(sim.SabitlenebilirMi);
                bool sabit = sim.SabitDal == sim.SunulanKartlar[i].Dal;
                _pinZemin[i].color = sabit ? PinDoluZemin : PinBosZemin;
                _pinYazi[i].color = sabit ? PinDoluYazi : PinBosYazi;
                _pinYazi[i].text = sabit ? "SABİT" : "SABİTLE";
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
                ParsomenKart k = kartlar[i];
                RectTransform alan = PinKutusu("Pin", k.buton.transform, new Vector2(1f, 1f), new Vector2(-10f, -4f), new Vector2(190f, 118f));
                alan.gameObject.AddComponent<Image>().color = Color.clear;
                alan.gameObject.AddComponent<ModernButonEfekti>().Tiklandi += () =>
                {
                    if (Hazir) PinTiklandi?.Invoke(idx);
                };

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
    }
}

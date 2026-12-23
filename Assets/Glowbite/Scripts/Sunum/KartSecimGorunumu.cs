using System;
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
        [Tooltip("Sıra: K, N, P, M")]
        [SerializeField] private Sprite[] dalIkonlari;
        [SerializeField] private ModernButonEfekti yenileButon;
        [SerializeField] private CanvasGroup yenileGrup;
        [SerializeField] private TMP_Text yenileYazi;

        private static readonly string[] DalKodlari = { "K", "N", "P", "M" };
        private static readonly string[] DalAdlari = { "DAYANIKLILIK", "NİŞANCI", "YOLDAŞ", "YAKIN DÖVÜŞ" };
        // Kutu boyası ve aynı dalın krem üstünde okunan koyu yazı tonu.
        private static readonly Color32[] DalKutu =
        {
            new Color32(0x54, 0x83, 0x72, 0xFF), new Color32(0x2E, 0x4D, 0x5A, 0xFF),
            new Color32(0x5F, 0x4E, 0x6E, 0xFF), new Color32(0x9A, 0x62, 0x3A, 0xFF)
        };
        private static readonly Color32[] DalYaziRengi =
        {
            new Color32(0x2F, 0x5C, 0x4C, 0xFF), new Color32(0x2E, 0x4D, 0x5A, 0xFF),
            new Color32(0x5F, 0x4E, 0x6E, 0xFF), new Color32(0x7E, 0x4C, 0x28, 0xFF)
        };

        private float _acilisZamani;

        public event Action<int> KartTiklandi;
        public event Action YenileTiklandi;

        private void Awake()
        {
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

        private bool Hazir => Time.unscaledTime - _acilisZamani >= SecimKorumaSn;

        public void Goster(DalgaSavasSimulasyonu sim)
        {
            gameObject.SetActive(true);
            _acilisZamani = Time.unscaledTime;
            IcerigiSigdir();
            seviyeBaslik.text = "SEVİYE " + sim.Seviye;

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
                bool birlesim = sim.IkizDarbeAcar(veri.Id);

                k.baslik.text = veri.Ad;
                k.etki.text = veri.Etki;
                k.dalYazi.text = $"{DalAdlari[dal]} · Sv. {sim.DalSeviyesi(veri.Dal) + 1}";
                k.dalYazi.color = DalYaziRengi[dal];
                k.dalYazi.gameObject.SetActive(!birlesim);
                k.birlesimEtiketi.SetActive(birlesim);
                k.zemin.sprite = birlesim ? altinZemin : normalZemin;
                k.ikonKutusu.color = DalKutu[dal];
                k.ikon.sprite = dalIkonlari[dal];

                k.buton.KorumayiSifirla();
                t.localScale = Vector3.one * 0.88f;
                k.grup.alpha = 0f;
                float gecikme = i * 0.035f;
                t.DOScale(1f, 0.11f).SetDelay(gecikme).SetEase(Ease.OutCubic).SetUpdate(true);
                k.grup.DOFade(1f, 0.11f).SetDelay(gecikme).SetUpdate(true);
            }

            YenileGuncelle(sim);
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

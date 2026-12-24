using System;
using DG.Tweening;
using Glowbite.Simulasyon;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Sağ alttaki aktif skil butonu. Skili bilmez: tanım ve bekleme simülasyondan gelir, ikon türe göre seçilir.
    /// Etki parmak değdiği anda istenir; kabul kararı simülasyonundur.
    /// </summary>
    public sealed class SkilButonu : MonoBehaviour, IPointerDownHandler
    {
        [Serializable]
        public struct SkilIkonu
        {
            public SkilTuru tur;
            public Sprite ikon;
            [Tooltip("Yalnız cam diskin içindeki hafif ışık: sınıfın vurgu rengi.")]
            public Color renk;
        }

        [SerializeField] private RectTransform govde;
        [SerializeField] private Image ikon;
        [Tooltip("Filled / Radial 360: bekleme boyunca saat yönünde açılan karartma.")]
        [SerializeField] private Image karartma;
        [Tooltip("Filled / Radial 360: bekleme boyunca tamamlanan pirinç yay; her sınıfta aynı renktir.")]
        [SerializeField] private Image halka;
        [SerializeField] private Image parilti;
        [SerializeField] private TMP_Text sayac;
        [SerializeField] private SkilIkonu[] ikonlar;

        private static readonly Color HazirIkon = new Color32(0xFF, 0xE2, 0x9A, 0xFF);
        private static readonly Color BekleyenIkon = new Color(0.55f, 0.66f, 0.70f, 0.55f);
        private static readonly Color BekleyenBoyali = new Color(0.50f, 0.56f, 0.62f, 1f);
        private const float IcIsik = 0.24f, IcIsikNabiz = 0.06f;

        // Boyalı özel ikon beyazla çizilir; ikon bağlı değilse sahnedeki çizgi fener krem kalır.
        private bool _boyali;

        private int _sonSaniye = -1;
        private int _sonTur = -1;
        private bool _hazir = true;
        private CanvasGroup _grup;
        private bool _gorunur = true;
        private const float SonmeSuresi = 0.2f;

        public event Action Basildi;
        public float HalkaOrani => halka != null ? halka.fillAmount : 0f;
        public string SayacMetni => sayac != null && sayac.enabled ? sayac.text : string.Empty;

        public void OnPointerDown(PointerEventData eventData) => Basildi?.Invoke();

        /// <summary>Kart ve sonuç panelinde buton arka planla birlikte söner; koşu sürünce geri gelir.</summary>
        public void GorunurAyarla(bool gorunur, bool aninda = false)
        {
            if (_gorunur == gorunur && !aninda) return;
            _gorunur = gorunur;
            if (_grup == null && !TryGetComponent(out _grup)) _grup = gameObject.AddComponent<CanvasGroup>();
            _grup.DOKill();
            _grup.interactable = _grup.blocksRaycasts = gorunur;
            float hedef = gorunur ? 1f : 0f;
            if (aninda) _grup.alpha = hedef;
            else _grup.DOFade(hedef, SonmeSuresi).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        /// <summary>Simülasyon isteği kabul etti.</summary>
        public void KullanildiTepkisi()
        {
            if (govde == null) return;
            govde.DOKill(true);
            govde.localScale = Vector3.one * 0.88f;
            govde.DOScale(1f, 0.28f).SetEase(Ease.OutBack);
        }

        /// <summary>Bekleme sürüyor: buton yerinde hafifçe sallanır, istek yutulmuş gibi görünmez.</summary>
        public void ReddedildiTepkisi()
        {
            if (govde == null) return;
            govde.DOKill(true);
            govde.DOPunchAnchorPos(new Vector2(8f, 0f), 0.2f, 14, 0.6f);
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            if (_sonTur != (int)sim.AktifSkil.Tur) IkonAyarla(sim.AktifSkil.Tur);

            float oran = sim.SkilBeklemeOrani;
            if (karartma != null) karartma.fillAmount = oran;
            if (halka != null) halka.fillAmount = 1f - oran;

            bool hazir = sim.SkilHazir;
            if (hazir != _hazir)
            {
                _hazir = hazir;
                IkonBoya();
                if (sayac != null) sayac.enabled = !hazir;
                if (hazir && govde != null)
                {
                    govde.DOKill(true);
                    govde.DOPunchScale(Vector3.one * 0.14f, 0.34f, 5, 0.6f);
                }
            }
            if (parilti != null)
            {
                Color c = parilti.color;
                c.a = hazir ? IcIsik + (OyuncuProfili.AzHareket ? 0f : IcIsikNabiz * Mathf.Sin(Time.time * 2.6f)) : 0f;
                parilti.color = c;
            }

            int saniye = hazir ? 0 : Mathf.CeilToInt(sim.SkilBekleme);
            if (saniye == _sonSaniye || sayac == null) return;
            _sonSaniye = saniye;
            sayac.SetText("{0}", saniye);
        }

        private void IkonAyarla(SkilTuru tur)
        {
            _sonTur = (int)tur;
            if (ikon == null || ikonlar == null) return;
            for (int i = 0; i < ikonlar.Length; i++)
            {
                if (ikonlar[i].tur != tur) continue;
                _boyali = ikonlar[i].ikon != null;
                if (_boyali) ikon.sprite = ikonlar[i].ikon;
                if (parilti != null) parilti.color = ikonlar[i].renk;
            }
            IkonBoya();
        }

        private void IkonBoya()
        {
            if (ikon != null) ikon.color = _hazir ? (_boyali ? Color.white : HazirIkon) : _boyali ? BekleyenBoyali : BekleyenIkon;
        }

        private void Awake()
        {
            if (sayac != null) sayac.enabled = false;
            if (ikon != null) ikon.color = HazirIkon;
        }

        private void OnDisable()
        {
            if (govde != null) govde.DOKill(true);
            if (_grup != null) _grup.DOKill(true);
        }
    }
}

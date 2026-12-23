using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    [DisallowMultipleComponent]
    public sealed class SekmeButonKontrolcu : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
    {
        public const float GecisSuresiSn = 0.135f; // tabFade: 135 ms

        private static readonly Color PasifRenk = new Color(0.9882353f, 0.9058824f, 0.7450981f, 1f); // #FCE7BE
        private static readonly Color AktifRenk = new Color(0.9882353f, 0.7215686f, 0.1764706f, 1f); // #FCB82D
        private static readonly Color GostergeGizliRenk = new Color(0.9882353f, 0.7215686f, 0.1764706f, 0f);

        [SerializeField] private int indeks;
        [SerializeField] private Image ikonGorsel;
        [SerializeField] private TextMeshProUGUI etiketMetin;
        [SerializeField] private Image gosterge;
        [SerializeField] private RectTransform gorselGrup;

        private bool _icerde;
        private bool _aktif;
        private Tween _ikonTween;
        private Tween _metinTween;
        private Tween _gostergeRenkTween;
        private Tween _gostergeOlcekTween;
        private Tween _basiliTween;

        public event Action<int> Secildi;

        public int Indeks => indeks;
        public bool AktifMi => _aktif;

        public void Bagla(int sekmeIndeks, Image ikon, TextMeshProUGUI etiket, Image altGosterge, RectTransform grup = null)
        {
            indeks = sekmeIndeks;
            ikonGorsel = ikon;
            etiketMetin = etiket;
            gosterge = altGosterge;
            gorselGrup = grup;
        }

        private void OnDisable()
        {
            TweenleriTemizle();
            _icerde = false;
            if (gorselGrup != null)
            {
                gorselGrup.localScale = Vector3.one;
            }
        }

        private void OnDestroy()
        {
            TweenleriTemizle();
        }

        public void AktiflikAyarla(bool aktif, bool aninda = false)
        {
            _aktif = aktif;
            Color hedefRenk = aktif ? AktifRenk : PasifRenk;
            Color hedefGostergeRenk = aktif ? AktifRenk : GostergeGizliRenk;
            float hedefGostergeX = aktif ? 1f : 0.2f;

            TweenleriTemizle();

            if (aninda || !isActiveAndEnabled)
            {
                if (ikonGorsel != null) ikonGorsel.color = hedefRenk;
                if (etiketMetin != null) etiketMetin.color = hedefRenk;
                if (gosterge != null)
                {
                    gosterge.color = hedefGostergeRenk;
                    gosterge.rectTransform.localScale = new Vector3(hedefGostergeX, 1f, 1f);
                }
                return;
            }

            if (ikonGorsel != null)
            {
                _ikonTween = ikonGorsel.DOColor(hedefRenk, GecisSuresiSn).SetEase(Ease.OutQuad).SetUpdate(true);
            }

            if (etiketMetin != null)
            {
                _metinTween = etiketMetin.DOColor(hedefRenk, GecisSuresiSn).SetEase(Ease.OutQuad).SetUpdate(true);
            }

            if (gosterge != null)
            {
                _gostergeRenkTween = gosterge.DOColor(hedefGostergeRenk, GecisSuresiSn).SetEase(Ease.OutQuad).SetUpdate(true);
                if (OyuncuProfili.AzHareket)
                {
                    gosterge.rectTransform.localScale = new Vector3(hedefGostergeX, 1f, 1f);
                }
                else
                {
                    _gostergeOlcekTween = gosterge.rectTransform
                        .DOScaleX(hedefGostergeX, GecisSuresiSn)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData == null || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            _icerde = true;
            if (!OyuncuProfili.AzHareket && gorselGrup != null)
            {
                _basiliTween?.Kill();
                _basiliTween = gorselGrup.DOScale(0.94f, 0.075f).SetEase(Ease.OutQuad).SetUpdate(true);
            }
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _icerde = false;
            GorselOlcegiGeriDondur();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            GorselOlcegiGeriDondur();
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!_icerde || eventData == null || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            _icerde = false;
            Secildi?.Invoke(indeks);
        }

        private void GorselOlcegiGeriDondur()
        {
            if (gorselGrup == null)
            {
                return;
            }

            _basiliTween?.Kill();
            if (OyuncuProfili.AzHareket)
            {
                gorselGrup.localScale = Vector3.one;
            }
            else
            {
                _basiliTween = gorselGrup.DOScale(1f, 0.125f).SetEase(Ease.OutQuad).SetUpdate(true);
            }
        }

        private void TweenleriTemizle()
        {
            _ikonTween?.Kill();
            _ikonTween = null;
            _metinTween?.Kill();
            _metinTween = null;
            _gostergeRenkTween?.Kill();
            _gostergeRenkTween = null;
            _gostergeOlcekTween?.Kill();
            _gostergeOlcekTween = null;
            _basiliTween?.Kill();
            _basiliTween = null;

            if (ikonGorsel != null) ikonGorsel.DOKill();
            if (etiketMetin != null) etiketMetin.DOKill();
            if (gosterge != null)
            {
                gosterge.DOKill();
                gosterge.rectTransform.DOKill();
            }
            if (gorselGrup != null) gorselGrup.DOKill();
        }
    }
}

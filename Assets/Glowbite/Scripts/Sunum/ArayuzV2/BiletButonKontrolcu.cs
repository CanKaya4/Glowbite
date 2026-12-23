using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    [DisallowMultipleComponent]
    public sealed class BiletButonKontrolcu : MonoBehaviour,
        IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
    {
        public const float BasisSuresiSn = 0.075f;
        public const float GeriDonusSuresiSn = 0.125f;
        public const float NefesYarimDonguSn = 1.8f; // Toplam 3600 ms
        public const float BasisOlcek = 0.965f;
        public const float NefesMaksOlcek = 1.016f;

        private static readonly Color NormalRenk = Color.white;
        private static readonly Color AzHareketBasiliRenk = new Color(0.8784314f, 0.6196079f, 0.1215686f, 1f); // #E09E1F

        [SerializeField] private RectTransform gorselYuzey;
        [SerializeField] private Image biletGorsel;

        private bool _icerde;
        private bool _basili;
        private bool _kilitli;
        private bool _nefesAktif = true;
        private Tween _olcekTween;
        private Tween _renkTween;
        private Tween _nefesTween;

        public event Action Tiklandi;
        public event Action SesIstegi;

        public bool Kilitli => _kilitli;
        public RectTransform GorselYuzey => gorselYuzey;
        public Image BiletGorsel => biletGorsel;
        public Vector3 GorselOlcek => gorselYuzey != null ? gorselYuzey.localScale : Vector3.one;

        public void Bagla(RectTransform yuzey, Image gorsel)
        {
            gorselYuzey = yuzey;
            biletGorsel = gorsel;
        }

        private void OnEnable()
        {
            _icerde = false;
            _basili = false;
            DurumuSifirlaVeNefesiGuncelle();
        }

        private void OnDisable()
        {
            TweenleriTemizle();
            _icerde = false;
            _basili = false;
        }

        private void OnDestroy()
        {
            TweenleriTemizle();
        }

        public void KilidiSifirla()
        {
            _kilitli = false;
        }

        public void AzHareketUygula(bool azHareket)
        {
            _nefesAktif = !azHareket;
            if (azHareket)
            {
                _nefesTween?.Kill();
                _nefesTween = null;
                if (gorselYuzey != null)
                {
                    gorselYuzey.DOKill();
                    gorselYuzey.localScale = Vector3.one;
                }
            }
            else if (isActiveAndEnabled && !_basili)
            {
                NefesBaslat();
            }
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (_kilitli || eventData == null || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            _icerde = true;
            _basili = true;
            BasisAnimasyonuOynat(OyuncuProfili.AzHareket);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _icerde = false;
            if (_basili)
            {
                _basili = false;
                GeriDonusAnimasyonuOynat(OyuncuProfili.AzHareket);
            }
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!_basili)
            {
                return;
            }

            _basili = false;
            GeriDonusAnimasyonuOynat(OyuncuProfili.AzHareket);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_kilitli || !_icerde || eventData == null || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            _icerde = false;
            _kilitli = true;
            SesIstegi?.Invoke();
            Tiklandi?.Invoke();
        }

        /// <summary>
        /// Deterministik test ve ekran görüntüsü doğrulaması için basılı durumu örnekler.
        /// 0..75 ms basış (1.0 -> 0.965), 75..200 ms geri dönüş (0.965 -> 1.0), >200 ms nötr (1.0).
        /// </summary>
        public void BasiliDurumOrnekle(float tMs, bool azHareket)
        {
            TweenleriTemizle();
            float basisMs = BasisSuresiSn * 1000f;
            float donusMs = GeriDonusSuresiSn * 1000f;
            float eased;

            if (tMs <= 0f)
            {
                eased = 0f;
            }
            else if (tMs <= basisMs)
            {
                float oran = Mathf.Clamp01(tMs / basisMs);
                eased = 1f - (1f - oran) * (1f - oran);
            }
            else if (tMs <= basisMs + donusMs)
            {
                float ret = Mathf.Clamp01((tMs - basisMs) / donusMs);
                float retEased = 1f - (1f - ret) * (1f - ret);
                eased = 1f - retEased;
            }
            else
            {
                eased = 0f;
            }

            if (azHareket)
            {
                if (gorselYuzey != null)
                {
                    gorselYuzey.localScale = Vector3.one;
                }

                if (biletGorsel != null)
                {
                    biletGorsel.color = Color.Lerp(NormalRenk, AzHareketBasiliRenk, eased);
                }
            }
            else
            {
                float olcek = Mathf.Lerp(1f, BasisOlcek, eased);
                if (gorselYuzey != null)
                {
                    gorselYuzey.localScale = new Vector3(olcek, olcek, 1f);
                }

                if (biletGorsel != null)
                {
                    biletGorsel.color = NormalRenk;
                }
            }
        }

        /// <summary>
        /// Deterministik test ve kare yakalama için 3600 ms nefes döngüsünü örnekler.
        /// </summary>
        public void NefesGuncelle(float saniye)
        {
            if (gorselYuzey == null)
            {
                return;
            }

            if (OyuncuProfili.AzHareket)
            {
                gorselYuzey.localScale = Vector3.one;
                return;
            }

            float toplamDongu = NefesYarimDonguSn * 2f;
            float faz = Mathf.Repeat(saniye, toplamDongu) / toplamDongu;
            float sinDeger = 0.5f - 0.5f * Mathf.Cos(faz * Mathf.PI * 2f);
            float olcek = Mathf.Lerp(1f, NefesMaksOlcek, sinDeger);
            gorselYuzey.localScale = new Vector3(olcek, olcek, 1f);
        }

        private void BasisAnimasyonuOynat(bool azHareket)
        {
            _nefesTween?.Kill();
            _nefesTween = null;
            _olcekTween?.Kill();
            _renkTween?.Kill();

            if (azHareket)
            {
                if (gorselYuzey != null)
                {
                    gorselYuzey.localScale = Vector3.one;
                }

                if (biletGorsel != null)
                {
                    _renkTween = biletGorsel
                        .DOColor(AzHareketBasiliRenk, BasisSuresiSn)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }
            }
            else
            {
                if (gorselYuzey != null)
                {
                    _olcekTween = gorselYuzey
                        .DOScale(BasisOlcek, BasisSuresiSn)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }

                if (biletGorsel != null)
                {
                    biletGorsel.color = NormalRenk;
                }
            }
        }

        private void GeriDonusAnimasyonuOynat(bool azHareket)
        {
            _olcekTween?.Kill();
            _renkTween?.Kill();

            if (azHareket)
            {
                if (gorselYuzey != null)
                {
                    gorselYuzey.localScale = Vector3.one;
                }

                if (biletGorsel != null)
                {
                    _renkTween = biletGorsel
                        .DOColor(NormalRenk, GeriDonusSuresiSn)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }
            }
            else
            {
                if (gorselYuzey != null)
                {
                    _olcekTween = gorselYuzey
                        .DOScale(1f, GeriDonusSuresiSn)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true)
                        .OnComplete(() =>
                        {
                            if (isActiveAndEnabled && !_basili && _nefesAktif && !OyuncuProfili.AzHareket)
                            {
                                NefesBaslat();
                            }
                        });
                }

                if (biletGorsel != null)
                {
                    _renkTween = biletGorsel
                        .DOColor(NormalRenk, GeriDonusSuresiSn)
                        .SetEase(Ease.OutQuad)
                        .SetUpdate(true);
                }
            }
        }

        private void DurumuSifirlaVeNefesiGuncelle()
        {
            TweenleriTemizle();
            if (gorselYuzey != null)
            {
                gorselYuzey.localScale = Vector3.one;
            }

            if (biletGorsel != null)
            {
                biletGorsel.color = NormalRenk;
            }

            _nefesAktif = !OyuncuProfili.AzHareket;
            if (_nefesAktif)
            {
                NefesBaslat();
            }
        }

        private void NefesBaslat()
        {
            if (gorselYuzey == null || OyuncuProfili.AzHareket)
            {
                return;
            }

            _nefesTween?.Kill();
            gorselYuzey.localScale = Vector3.one;
            _nefesTween = gorselYuzey
                .DOScale(NefesMaksOlcek, NefesYarimDonguSn)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        private void TweenleriTemizle()
        {
            _olcekTween?.Kill();
            _olcekTween = null;
            _renkTween?.Kill();
            _renkTween = null;
            _nefesTween?.Kill();
            _nefesTween = null;

            if (gorselYuzey != null)
            {
                gorselYuzey.DOKill();
            }

            if (biletGorsel != null)
            {
                biletGorsel.DOKill();
            }
        }
    }
}

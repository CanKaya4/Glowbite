using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Glowbite.Sunum
{
    [RequireComponent(typeof(RectTransform))]
    public sealed class ModernButonEfekti : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler, IPointerClickHandler
    {
        [SerializeField] private bool nefesAlsın;
        [SerializeField] private float yanlisDokunmaKorumaSuresi;

        private RectTransform _rect;
        private Tween _nefesTween;
        private float _etkinlesmeZamani;

        public event Action Tiklandi;
        public event Action SesIstegi;

        private void Awake()
        {
            _rect = GetComponent<RectTransform>();
        }

        private void OnEnable()
        {
            _etkinlesmeZamani = Time.unscaledTime;
            if (_rect != null) _rect.localScale = Vector3.one;
            NefesBaslat();
        }

        private void OnDisable()
        {
            _nefesTween?.Kill();
            if (_rect != null) _rect.DOKill();
        }

        private void NefesBaslat()
        {
            if (!nefesAlsın || _rect == null) return;
            _nefesTween?.Kill();
            _nefesTween = _rect.DOScale(1.035f, 0.95f)
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo)
                .SetUpdate(true);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _nefesTween?.Pause();
            _rect.DOKill();
            _rect.DOScale(0.93f, 0.06f).SetEase(Ease.OutQuad).SetUpdate(true);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _rect.DOKill();
            _rect.DOScale(1.04f, 0.08f).SetEase(Ease.OutQuad).SetUpdate(true)
                .OnComplete(() =>
                {
                    _rect.DOScale(1f, 0.09f).SetEase(Ease.OutBack).SetUpdate(true)
                        .OnComplete(() => _nefesTween?.Play());
                });
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            _rect.DOKill();
            _rect.DOScale(1f, 0.12f).SetEase(Ease.OutQuad).SetUpdate(true)
                .OnComplete(() => _nefesTween?.Play());
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (yanlisDokunmaKorumaSuresi > 0f && Time.unscaledTime - _etkinlesmeZamani < yanlisDokunmaKorumaSuresi)
                return;
            SesIstegi?.Invoke();
            Tiklandi?.Invoke();
        }
    }
}


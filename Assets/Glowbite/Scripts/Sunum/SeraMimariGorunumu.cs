using DG.Tweening;
using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>Kuzey bölgesinin ışık tonu. Duvar ve zemin modelleri <see cref="ModelYuvalari"/> üzerinden gelir.</summary>
    public sealed class SeraMimariGorunumu : MonoBehaviour
    {
        [SerializeField] private Light anaIsik;

        [Header("Kuzey Atmosferi")]
        [SerializeField] private Color kuzeyIsik = new Color(0.72f, 0.93f, 0.90f);
        [SerializeField] private Color kuzeyGok = new Color(0.24f, 0.50f, 0.50f);
        [SerializeField] private Color kuzeyUfuk = new Color(0.18f, 0.39f, 0.38f);

        [Header("Jeneratör Yandı")]
        [SerializeField] private Color fenerIsik = new Color(1f, 0.88f, 0.66f);
        [SerializeField] private float fenerSiddet = 1.28f;
        [SerializeField] private float fenerOrtam = 1.35f;

        private Color _isik, _gok, _ufuk;
        private float _siddet;
        private float _aydinlik;
        private float _kuzeylik;

        private bool _renklerHazir;

        public float Kuzeylik => _kuzeylik;

        public void Kur()
        {
            DOTween.Kill(this);
            _kuzeylik = 0f;
            _aydinlik = 0f;
            if (_renklerHazir) { Isik(); return; }

            if (anaIsik != null) { _isik = anaIsik.color; _siddet = anaIsik.intensity; }
            _gok = RenderSettings.ambientSkyColor;
            _ufuk = RenderSettings.ambientEquatorColor;
            _renklerHazir = true;
        }

        /// <summary>Oyuncu kuzeye geçtikçe sıcak fener ışığı serin, nemli fidelik tonuna döner.</summary>
        public void Guncelle(DalgaSavasSimulasyonu sim, float dt)
        {
            float hedef = sim.BolgeAcik
                ? Mathf.InverseLerp(sim.KuzeyCizgisi - 0.6f, sim.KuzeyCizgisi + 1.2f, sim.OyuncuKonum.Y)
                : 0f;
            float yeni = Mathf.MoveTowards(_kuzeylik, hedef, dt * 1.6f);
            if (Mathf.Approximately(yeni, _kuzeylik)) return;
            _kuzeylik = yeni;
            Isik();
        }

        /// <summary>Jeneratör tamamlandı: bütün sektör sıcak fener ışığıyla aydınlanır.</summary>
        public void Aydinlat(float sure)
        {
            if (!_renklerHazir) return;
            DOTween.Kill(this);
            DOTween.To(() => _aydinlik, a => { _aydinlik = a; Isik(); }, 1f, sure).SetEase(Ease.OutCubic).SetTarget(this);
        }

        private void OnDestroy() => DOTween.Kill(this);

        private void Isik()
        {
            if (anaIsik != null)
            {
                anaIsik.color = Color.Lerp(Color.Lerp(_isik, fenerIsik, _aydinlik), kuzeyIsik, _kuzeylik);
                anaIsik.intensity = _siddet * Mathf.Lerp(1f, fenerSiddet, _aydinlik);
            }
            float ortam = Mathf.Lerp(1f, fenerOrtam, _aydinlik);
            RenderSettings.ambientSkyColor = Color.Lerp(_gok, kuzeyGok, _kuzeylik) * ortam;
            RenderSettings.ambientEquatorColor = Color.Lerp(_ufuk, kuzeyUfuk, _kuzeylik) * ortam;
        }
    }
}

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

        private Color _isik, _gok, _ufuk;
        private float _kuzeylik;

        private bool _renklerHazir;

        public float Kuzeylik => _kuzeylik;

        public void Kur()
        {
            _kuzeylik = 0f;
            if (_renklerHazir) { Isik(); return; }

            if (anaIsik != null) _isik = anaIsik.color;
            _gok = RenderSettings.ambientSkyColor;
            _ufuk = RenderSettings.ambientEquatorColor;
            _renklerHazir = true;
        }

        /// <summary>Oyuncu kuzeye geçtikçe sıcak fener ışığı serin, nemli fidelik tonuna döner.</summary>
        public void Guncelle(DalgaSavasSimulasyonu sim, float dt)
        {
            float hedef = sim.BolgeAcik
                ? Mathf.InverseLerp(sim.Sabitler.BolgeSinirY - 0.6f, sim.Sabitler.BolgeSinirY + 1.2f, sim.OyuncuKonum.Y)
                : 0f;
            float yeni = Mathf.MoveTowards(_kuzeylik, hedef, dt * 1.6f);
            if (Mathf.Approximately(yeni, _kuzeylik)) return;
            _kuzeylik = yeni;
            Isik();
        }

        private void Isik()
        {
            if (anaIsik != null) anaIsik.color = Color.Lerp(_isik, kuzeyIsik, _kuzeylik);
            RenderSettings.ambientSkyColor = Color.Lerp(_gok, kuzeyGok, _kuzeylik);
            RenderSettings.ambientEquatorColor = Color.Lerp(_ufuk, kuzeyUfuk, _kuzeylik);
        }
    }
}

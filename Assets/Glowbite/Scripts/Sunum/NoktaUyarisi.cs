using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Yerdeki nokta saldırısı uyarısı (asit damlası, Kazıcı çıkışı): mercan halka, dolan süre
    /// ve menzilli atışta geliş yönünü gösteren kesik çizgi. Yarıçap simülasyonun vurduğu alandır.
    /// </summary>
    internal sealed class NoktaUyarisi
    {
        // Halka mesh'i köşe rengini doğrusal okur.
        private static readonly Color Mercan = ((Color)new Color32(0xFF, 0x4F, 0x5A, 0xFF)).linear;
        private static readonly Color Safran = ((Color)new Color32(0xFC, 0xB8, 0x2D, 0xFF)).linear;

        private readonly GameObject _kok;
        private readonly VfxHalka _alan, _dolgu;
        private readonly UyariHatti _gelis;

        public NoktaUyarisi(string ad)
        {
            _kok = new GameObject(ad);
            _alan = VfxHalka.Olustur("Alan", _kok.transform);
            _dolgu = VfxHalka.Olustur("Dolgu", _kok.transform);
            _gelis = UyariHatti.Olustur("GelisYonu", _kok.transform, 0.18f, true);
            Gizle();
        }

        public void Goster(Vector3 nokta, float yaricap, float oran, Vector3? kaynak = null)
        {
            _kok.SetActive(true);
            float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * 14f);
            _alan.transform.position = new Vector3(nokta.x, 0.06f, nokta.z);
            _alan.Ciz(yaricap * 0.82f, yaricap, 360f, Saydam(Mercan, 0.15f), Saydam(Mercan, 0.8f + 0.2f * nabiz), Saydam(Mercan, 0.55f));
            _dolgu.transform.position = new Vector3(nokta.x, 0.07f, nokta.z);
            _dolgu.Ciz(0f, Mathf.Max(0.08f, yaricap * oran), 360f, Saydam(Safran, 0.3f), Saydam(Mercan, 0.4f), Saydam(Safran, 0.85f));
            if (kaynak.HasValue) _gelis.Goster(new Vector3(kaynak.Value.x, 0.07f, kaynak.Value.z), new Vector3(nokta.x, 0.07f, nokta.z), oran);
            else _gelis.Gizle();
        }

        public void Gizle()
        {
            if (_kok != null) _kok.SetActive(false);
        }

        public void Yok()
        {
            if (_kok != null) Object.Destroy(_kok);
        }

        private static Color Saydam(Color c, float a)
        {
            c.a = a;
            return c;
        }
    }
}

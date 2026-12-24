using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Yerdeki nokta saldırısı uyarısı (asit damlası, Kazıcı çıkışı): mercan halka, dolan süre
    /// ve menzilli atışta geliş yönünü gösteren kesik çizgi. Yarıçap simülasyonun vurduğu alandır.
    /// Kademeli haritada Tokmak'la aynı dil: dolgusuz ince kızıl-amber çerçeve, geliş çizgisi yok.
    /// </summary>
    internal sealed class NoktaUyarisi
    {
        // Halka mesh'i köşe rengini doğrusal okur.
        private static readonly Color Mercan = ((Color)new Color32(0xFF, 0x4F, 0x5A, 0xFF)).linear;
        private static readonly Color Safran = ((Color)new Color32(0xFC, 0xB8, 0x2D, 0xFF)).linear;

        private static readonly Color Kizil = new Color(1f, 0.20f, 0.13f);
        // Doğrusal okunan derin kızıl: ince halkada pembeye kaçmaz.
        private static readonly Color DerinKizil = new Color(1f, 0.045f, 0.022f);
        private static readonly Color Amber = new Color(1f, 0.56f, 0.18f);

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

        public void Goster(Vector3 nokta, float yaricap, float oran, Vector3? kaynak = null, bool ince = false)
        {
            _kok.SetActive(true);
            float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * 14f);
            if (!ZeminYuksekligi.Duz)
            {
                // Halka düz bir mesh'tir; merdivende zeminin eğimine yatar.
                Quaternion egim = ZeminYuksekligi.Egim(nokta.z);
                _alan.transform.SetPositionAndRotation(ZeminYuksekligi.Oturt(nokta, 0.08f), egim);
                _dolgu.transform.SetPositionAndRotation(ZeminYuksekligi.Oturt(nokta, 0.09f), egim);
                if (ince)
                {
                    BossBocekGorunumu.IncecikHalka(_alan, yaricap, 0.036f, DerinKizil, 0.70f + 0.28f * nabiz);
                    BossBocekGorunumu.IncecikHalka(_dolgu, Mathf.Lerp(0.12f, yaricap * 0.86f, oran), 0.022f, DerinKizil, 0.55f);
                    _gelis.Gizle();
                    return;
                }
                BossBocekGorunumu.IncecikHalka(_alan, yaricap, 0.055f, Color.Lerp(Amber, Kizil, 0.35f + 0.65f * oran), 0.62f + 0.24f * nabiz);
                BossBocekGorunumu.IncecikHalka(_dolgu, Mathf.Lerp(0.12f, yaricap, oran), 0.035f, Amber, 0.50f);
                _gelis.Gizle();
                return;
            }
            _alan.transform.position = ZeminYuksekligi.Oturt(nokta, 0.06f);
            _alan.Ciz(yaricap * 0.82f, yaricap, 360f, Saydam(Mercan, 0.15f), Saydam(Mercan, 0.8f + 0.2f * nabiz), Saydam(Mercan, 0.55f));
            _dolgu.transform.position = ZeminYuksekligi.Oturt(nokta, 0.07f);
            _dolgu.Ciz(0f, Mathf.Max(0.08f, yaricap * oran), 360f, Saydam(Safran, 0.3f), Saydam(Mercan, 0.4f), Saydam(Safran, 0.85f));
            if (kaynak.HasValue) _gelis.Goster(ZeminYuksekligi.Oturt(kaynak.Value, 0.07f), ZeminYuksekligi.Oturt(nokta, 0.07f), oran);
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

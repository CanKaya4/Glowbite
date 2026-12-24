using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Mira darbe alınca ekran kenarında 0,22 sn süren koyu kızıl çerçeve. Ortası tamamen saydamdır: savaş alanı
    /// ve uyarılar kapanmaz. HUD'un altında durur, dokunmayı kesmez; boştayken çizilmez.
    /// </summary>
    public sealed class HasarDarbesi : MonoBehaviour
    {
        public const float Sure = 0.22f;
        private const float Cikis = 0.03f, Guc = 0.74f;
        private static readonly Color Kizil = new Color(0.42f, 0.015f, 0.05f, 1f);

        private Image _cerceve;
        private Texture2D _doku;
        private Sprite _gorsel;
        private float _gecen = -1f, _tepe;

        public static HasarDarbesi Olustur(Canvas tuval)
        {
            if (tuval == null) return null;
            var go = new GameObject("HasarDarbesi", typeof(RectTransform), typeof(Image));
            var r = (RectTransform)go.transform;
            r.SetParent(tuval.rootCanvas.transform, false);
            r.SetAsFirstSibling();
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
            return go.AddComponent<HasarDarbesi>();
        }

        private void Awake()
        {
            _doku = CerceveDokusu();
            _gorsel = Sprite.Create(_doku, new Rect(0f, 0f, _doku.width, _doku.height), new Vector2(0.5f, 0.5f), 100f);
            _cerceve = GetComponent<Image>();
            _cerceve.sprite = _gorsel;
            _cerceve.raycastTarget = false;
            _cerceve.enabled = false;
        }

        /// <summary><paramref name="agirlik"/>: 0 hafif, 1 canın büyük bölümünü alan darbe.</summary>
        public void Vur(float agirlik)
        {
            _gecen = 0f;
            _tepe = Guc * Mathf.Lerp(0.72f, 1f, Mathf.Clamp01(agirlik)) * (OyuncuProfili.AzHareket ? 0.5f : 1f);
            _cerceve.enabled = true;
            Boya(0f);
        }

        public void Temizle()
        {
            _gecen = -1f;
            if (_cerceve != null) _cerceve.enabled = false;
        }

        private void Update()
        {
            if (_gecen < 0f) return;
            _gecen += Time.unscaledDeltaTime;
            if (_gecen >= Sure) { Temizle(); return; }
            float sonme = Mathf.Clamp01((_gecen - Cikis) / (Sure - Cikis));
            Boya(_gecen < Cikis ? _gecen / Cikis : (1f - sonme) * (1f - sonme));
        }

        private void Boya(float guc)
        {
            Color c = Kizil;
            c.a = _tepe * guc;
            _cerceve.color = c;
        }

        // Köşeleri yuvarlak dikdörtgen: dar ekranda yan kenarlar da üst ve alt kadar okunur.
        private static Texture2D CerceveDokusu()
        {
            const int En = 48, Boy = 96;
            var t = new Texture2D(En, Boy, TextureFormat.RGBA32, false) { name = "HasarCercevesi", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var p = new Color32[En * Boy];
            for (int y = 0; y < Boy; y++)
                for (int x = 0; x < En; x++)
                {
                    float u = Mathf.Abs((x + 0.5f) / En * 2f - 1f), v = Mathf.Abs((y + 0.5f) / Boy * 2f - 1f);
                    float d = Mathf.Pow(Mathf.Pow(u, 5f) + Mathf.Pow(v, 7f), 1f / 5f);
                    float a = Mathf.InverseLerp(0.76f, 1.12f, d);
                    p[y * En + x] = new Color32(255, 255, 255, (byte)(255f * Mathf.Clamp01(a * a * (3f - 2f * a))));
                }
            t.SetPixels32(p);
            t.Apply(false, true);
            return t;
        }

        private void OnDestroy()
        {
            if (_gorsel != null) Destroy(_gorsel);
            if (_doku != null) Destroy(_doku);
        }
    }
}

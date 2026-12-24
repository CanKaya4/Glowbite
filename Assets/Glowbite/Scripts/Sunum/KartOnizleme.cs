using UnityEngine;
using UnityEngine.UI;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Kart madalyonunun içindeki mine dolgusu ve hafif canlı UI önizlemesi.
    /// RenderTexture ve çalışma zamanı bellek ayırması kullanmaz; Time.unscaledDeltaTime ile çalışır.
    /// </summary>
    public sealed class KartOnizleme : MonoBehaviour
    {
        private const int ParcaSayisi = 6;
        private static readonly Color SicakAltin = new Color32(0xFF, 0xC4, 0x5C, 0xFF);

        private static Sprite _noktaSprite;
        private static Sprite _halkaSprite;
        private static Sprite _hilalSprite;
        private static Sprite _kristalSprite;
        private static Sprite _cizgiSprite;
        private static Sprite _mineDiskSprite;
        private static Texture2D[] _dokular;

        private Image _mineZemin;
        private Image _mineKenar;
        private Image[] _parcalar;
        private RectTransform[] _parcaRt;
        private string _kartId;
        private Color _koyu;
        private Color _vurgu;
        private bool _evrim;
        private float _t;

        public static KartOnizleme Kur(RectTransform ikonKutusu, RectTransform ikonRt)
        {
            SpriteleriHazirla();
            var kokGo = new GameObject("KartOnizleme", typeof(RectTransform), typeof(KartOnizleme));
            kokGo.layer = ikonKutusu.gameObject.layer;
            var kokRt = (RectTransform)kokGo.transform;
            kokRt.SetParent(ikonKutusu, false);
            kokRt.anchorMin = kokRt.anchorMax = kokRt.pivot = new Vector2(0.5f, 0.5f);
            kokRt.anchoredPosition = Vector2.zero;
            kokRt.sizeDelta = new Vector2(170f, 170f);
            // Oyma pirinç ikonun altında durur, pirinç madalyon çerçevesinin içinde kalır.
            int ikonIdx = ikonRt != null ? ikonRt.GetSiblingIndex() : 0;
            kokRt.SetSiblingIndex(Mathf.Max(0, ikonIdx));

            var o = kokGo.GetComponent<KartOnizleme>();
            o._mineZemin = Katman(kokRt, "MineZemin", _mineDiskSprite, 158f);
            o._mineKenar = Katman(kokRt, "MineKenar", _halkaSprite, 166f);

            var maskeGo = new GameObject("Animasyon", typeof(RectTransform), typeof(RectMask2D));
            maskeGo.layer = kokGo.layer;
            var maskeRt = (RectTransform)maskeGo.transform;
            maskeRt.SetParent(kokRt, false);
            maskeRt.anchorMin = maskeRt.anchorMax = maskeRt.pivot = new Vector2(0.5f, 0.5f);
            maskeRt.sizeDelta = new Vector2(154f, 154f);

            o._parcalar = new Image[ParcaSayisi];
            o._parcaRt = new RectTransform[ParcaSayisi];
            for (int i = 0; i < ParcaSayisi; i++)
            {
                Image img = Katman(maskeRt, "P" + i, _noktaSprite, 18f);
                o._parcalar[i] = img;
                o._parcaRt[i] = img.rectTransform;
                img.enabled = false;
            }
            return o;
        }

        public void Ayarla(string kartId, Color mineKoyu, Color mineVurgu, bool evrim)
        {
            SpriteleriHazirla();
            _kartId = kartId ?? string.Empty;
            _koyu = mineKoyu;
            _vurgu = mineVurgu;
            _evrim = evrim;
            _t = 0f;

            _mineZemin.color = mineKoyu;
            Color kenar = evrim ? Color.Lerp(mineVurgu, SicakAltin, 0.58f) : mineVurgu;
            kenar.a = evrim ? 0.90f : 0.68f;
            _mineKenar.color = kenar;
            for (int i = 0; i < ParcaSayisi; i++) _parcalar[i].enabled = false;
            gameObject.SetActive(true);
            KareCiz(0f);
        }

        public void Kapat()
        {
            gameObject.SetActive(false);
        }

        private void Update()
        {
            if (string.IsNullOrEmpty(_kartId)) return;
            float hiz = OyuncuProfili.AzHareket ? 0f : 1f;
            _t += Time.unscaledDeltaTime * hiz;
            KareCiz(_t);
        }

        private void KareCiz(float t)
        {
            Color ana = _vurgu;
            Color altin = SicakAltin;
            switch (_kartId)
            {
                case "N1":
                    for (int i = 0; i < 3; i++)
                    {
                        float u = Mathf.Repeat(t * 1.45f + i * 0.33f, 1f);
                        float x = Mathf.Lerp(-68f, 68f, u);
                        float y = (i - 1) * 26f + (i == 1 ? 0f : 4f);
                        float a = Mathf.Sin(u * Mathf.PI);
                        Cizgi(i, new Vector2(x, y), 0f, new Vector2(44f, 6f), i == 1 ? altin : ana, a * 0.85f);
                    }
                    break;

                case "N2":
                    for (int i = 0; i < 2; i++)
                    {
                        float u = Mathf.Repeat(t * 1.05f + i * 0.5f, 1f);
                        Vector2 p = Vector2.Lerp(new Vector2(-46f, -34f + i * 26f), new Vector2(46f, 22f + i * 16f), u);
                        Cizgi(i, p, 31f, new Vector2(46f, 7f), i == 0 ? altin : ana, Mathf.Sin(u * Mathf.PI) * 0.90f);
                    }
                    Nokta(2, new Vector2(46f, 22f), 16f, altin, 0.35f + 0.35f * Mathf.Sin(t * 6.5f));
                    break;

                case "N3":
                    {
                        Vector2 a = new Vector2(-48f, -22f), b = new Vector2(4f, 44f), c = new Vector2(50f, -18f);
                        float u = Mathf.Repeat(t * 0.82f, 1f);
                        Vector2 pos = u < 0.5f ? Vector2.Lerp(a, b, u * 2f) : Vector2.Lerp(b, c, (u - 0.5f) * 2f);
                        float izA = u < 0.5f ? 0.55f : 0.28f;
                        CizgiArasi(0, a, b, 3.5f, ana, izA);
                        CizgiArasi(1, b, c, 3.5f, ana, u < 0.5f ? 0.28f : 0.62f);
                        Nokta(2, a, 12f, ana, 0.48f);
                        Nokta(3, b, 13f, altin, 0.52f);
                        Nokta(4, c, 12f, ana, 0.48f);
                        Nokta(5, pos, 22f, Color.Lerp(ana, altin, 0.5f), 0.95f);
                        break;
                    }

                case "N4":
                    {
                        float u = Mathf.Repeat(t * 0.95f, 1f);
                        if (u < 0.42f)
                        {
                            float p = u / 0.42f;
                            Cizgi(0, Vector2.Lerp(new Vector2(-56f, 0f), Vector2.zero, p), 0f, new Vector2(36f, 6.5f), ana, 0.88f);
                        }
                        else
                        {
                            float p = (u - 0.42f) / 0.58f;
                            float a = 1f - p * p;
                            Cizgi(0, Vector2.Lerp(Vector2.zero, new Vector2(52f, 32f), p), 32f, new Vector2(34f, 6f), altin, a * 0.92f);
                            Cizgi(1, Vector2.Lerp(Vector2.zero, new Vector2(52f, -32f), p), -32f, new Vector2(34f, 6f), ana, a * 0.92f);
                        }
                        Nokta(2, Vector2.zero, 14f, altin, u > 0.36f && u < 0.62f ? 0.85f : 0.22f);
                        break;
                    }

                case "N5":
                    {
                        float u = Mathf.Repeat(t * 0.9f, 1f);
                        float olcek = Mathf.Lerp(1.15f, 0.46f, u);
                        Halka(0, Vector2.zero, 118f * olcek, ana, (1f - u * 0.5f) * 0.65f, t * 24f);
                        bool pat = u > 0.78f;
                        Nokta(1, Vector2.zero, pat ? 44f : 18f, altin, pat ? 0.90f : 0.42f);
                        Cizgi(2, new Vector2(0f, 44f * olcek), 90f, new Vector2(18f, 3.5f), ana, 0.6f);
                        Cizgi(3, new Vector2(0f, -44f * olcek), 90f, new Vector2(18f, 3.5f), ana, 0.6f);
                        break;
                    }

                case "K1":
                    {
                        float nabiz = Mathf.Sin(t * 3.1f) * 0.5f + 0.5f;
                        Halka(0, Vector2.zero, Mathf.Lerp(88f, 132f, nabiz), ana, (1f - nabiz) * 0.55f, 0f);
                        Halka(1, Vector2.zero, Mathf.Lerp(64f, 102f, Mathf.Repeat(nabiz + 0.35f, 1f)), altin, 0.28f, 0f);
                        break;
                    }

                case "K2":
                    Hilal(0, Vector2.zero, 134f, t * 72f, ana, 0.78f);
                    Hilal(1, Vector2.zero, 114f, t * -48f + 180f, altin, 0.42f);
                    break;

                case "K3":
                    {
                        float u = Mathf.Repeat(t * 0.85f, 1f);
                        float d = Mathf.Lerp(26f, 62f, u);
                        float a = Mathf.Sin(u * Mathf.PI);
                        for (int i = 0; i < 6; i++)
                        {
                            float rad = i * Mathf.PI / 3f;
                            Cizgi(i, new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * d, i * 60f, new Vector2(22f, 5f), i % 2 == 0 ? ana : altin, a * 0.78f);
                        }
                        break;
                    }

                case "K4":
                    Halka(0, Vector2.zero, 126f, ana, 0.50f + 0.16f * Mathf.Sin(t * 2.8f), 0f);
                    Nokta(1, new Vector2(0f, Mathf.Sin(t * 2.4f) * 18f), 18f, altin, 0.75f);
                    Nokta(2, new Vector2(-34f, Mathf.Cos(t * 2.1f) * 20f), 11f, ana, 0.52f);
                    Nokta(3, new Vector2(34f, Mathf.Sin(t * 2.1f + 1f) * 20f), 11f, ana, 0.52f);
                    break;

                case "K5":
                    for (int i = 0; i < 2; i++)
                    {
                        float u = Mathf.Repeat(t * 0.75f + i * 0.5f, 1f);
                        Halka(i, Vector2.zero, Mathf.Lerp(40f, 146f, u), i == 0 ? ana : altin, (1f - u) * 0.72f, 0f);
                    }
                    break;

                case "P1":
                case "P2":
                case "P4":
                    {
                        float hiz = _kartId == "P4" ? 2.8f : _kartId == "P2" ? 1.8f : 1.55f;
                        float r = 54f;
                        for (int i = 0; i < 5; i++)
                        {
                            float a = t * hiz - i * 0.34f;
                            float s = Mathf.Lerp(22f, 8f, i / 4f);
                            Nokta(i, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, s, i == 0 ? altin : ana, Mathf.Lerp(0.95f, 0.18f, i / 4f));
                        }
                        if (_kartId == "P2")
                        {
                            float a2 = t * hiz + Mathf.PI;
                            Nokta(5, new Vector2(Mathf.Cos(a2), Mathf.Sin(a2)) * (r * 0.85f), 15f, ana, 0.72f);
                        }
                        break;
                    }

                case "M1":
                case "M2":
                case "M3":
                case "M4":
                case "M5":
                    {
                        float hiz = _kartId == "M5" ? 175f : _kartId == "M2" ? 95f : 122f;
                        float boy = _kartId == "M2" ? 150f : _kartId == "M3" ? 138f : 128f;
                        float aci = t * hiz;
                        Hilal(0, Vector2.zero, boy, aci, ana, 0.86f);
                        if (_kartId == "M3")
                        {
                            float rad = (aci + 40f) * Mathf.Deg2Rad;
                            Nokta(1, new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * (boy * 0.42f), 22f, altin, 0.85f);
                        }
                        else if (_kartId == "M4")
                        {
                            float u = Mathf.Repeat(t * 0.85f, 1f);
                            Halka(1, Vector2.zero, Mathf.Lerp(56f, 144f, u), altin, (1f - u) * 0.55f, 0f);
                        }
                        else if (_kartId == "M2" || _kartId == "M5")
                        {
                            Hilal(1, Vector2.zero, boy * 0.82f, aci - 34f, altin, 0.45f);
                        }
                        break;
                    }

                case "E1":
                    {
                        Halka(0, Vector2.zero, 118f, ana, 0.34f, 0f);
                        float u = Mathf.Repeat(t * 1.15f, 1f);
                        float rad = Mathf.Floor(t * 1.15f) * 1.2f;
                        Vector2 yon = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
                        Cizgi(1, yon * Mathf.Lerp(18f, 62f, u), rad * Mathf.Rad2Deg, new Vector2(26f, 6f), altin, 1f - u * 0.7f);
                        break;
                    }

                case "E2":
                    {
                        float u = Mathf.Repeat(t * 0.9f, 1f);
                        float r = Mathf.Lerp(62f, 16f, u);
                        for (int i = 0; i < 4; i++)
                        {
                            float a = i * Mathf.PI * 0.5f + t * 0.7f;
                            Nokta(i, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r, 14f, i % 2 == 0 ? altin : ana, Mathf.Sin(u * Mathf.PI) * 0.9f);
                        }
                        break;
                    }

                case "E3":
                    {
                        float u = Mathf.Repeat(t * 1.0f, 1f);
                        float d = Mathf.Lerp(14f, 62f, u);
                        float a = 1f - u * 0.75f;
                        for (int i = -1; i <= 1; i++)
                        {
                            float aci = 90f + i * 34f;
                            float rad = aci * Mathf.Deg2Rad;
                            Cizgi(i + 1, new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)) * d, aci, new Vector2(24f, 5.5f), i == 0 ? altin : ana, a);
                        }
                        break;
                    }

                case "E4":
                    {
                        float u = Mathf.Repeat(t * 1.1f, 1f);
                        Cizgi(0, new Vector2(Mathf.Lerp(-66f, 66f, u), 0f), 0f, new Vector2(68f, 7f), altin, Mathf.Sin(u * Mathf.PI) * 0.95f);
                        Cizgi(1, Vector2.zero, 0f, new Vector2(138f, 3f), ana, 0.30f);
                        break;
                    }

                case "E5":
                    {
                        float u = Mathf.Repeat(t * 0.95f, 1f);
                        Halka(0, Vector2.zero, Mathf.Lerp(26f, 146f, u), altin, (1f - u) * 0.85f, 0f);
                        for (int i = 0; i < 4; i++)
                        {
                            float a = i * Mathf.PI * 0.5f + 0.785f;
                            Nokta(i + 1, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(12f, 58f, u), 14f * (1f - u * 0.4f), ana, (1f - u) * 0.9f);
                        }
                        break;
                    }

                case "Z1":
                    Kristal(0, Vector2.zero, 128f, t * 28f, ana, 0.58f);
                    Kristal(1, Vector2.zero, 76f, -t * 42f, Color.white, 0.34f);
                    break;

                case "Z2":
                    {
                        float fl = (Mathf.Sin(t * 17f) > 0.25f) ? 0.92f : 0.35f;
                        Vector2 p0 = new Vector2(-34f, 56f), p1 = new Vector2(12f, 14f), p2 = new Vector2(-14f, -12f), p3 = new Vector2(30f, -56f);
                        CizgiArasi(0, p0, p1, 6f, ana, fl);
                        CizgiArasi(1, p1, p2, 5.5f, Color.Lerp(ana, Color.white, 0.4f), fl);
                        CizgiArasi(2, p2, p3, 5f, ana, fl);
                        break;
                    }

                case "Z3":
                    {
                        float fl = 0.45f + 0.5f * Mathf.Abs(Mathf.Sin(t * 7.5f));
                        Vector2 l = new Vector2(-46f, -14f), m = new Vector2(0f, 36f), r = new Vector2(46f, -14f);
                        CizgiArasi(0, l, m, 5f, ana, fl);
                        CizgiArasi(1, m, r, 5f, Color.Lerp(ana, Color.white, 0.35f), fl);
                        Nokta(2, l, 15f, ana, 0.85f);
                        Nokta(3, m, 17f, Color.white, 0.72f);
                        Nokta(4, r, 15f, ana, 0.85f);
                        break;
                    }

                case "Z4":
                    Halka(0, new Vector2(0f, -14f), 118f, ana, 0.52f + 0.14f * Mathf.Sin(t * 2.5f), 0f);
                    for (int i = 0; i < 3; i++)
                    {
                        float u = Mathf.Repeat(t * 0.65f + i * 0.33f, 1f);
                        Kristal(i + 1, new Vector2((i - 1) * 32f, Mathf.Lerp(44f, -44f, u)), 26f, t * 40f + i * 40f, ana, Mathf.Sin(u * Mathf.PI) * 0.75f);
                    }
                    break;

                case "Z5":
                    for (int i = 0; i < 3; i++)
                    {
                        float u = Mathf.Repeat(t * 1.1f + i * 0.33f, 1f);
                        Vector2 p = Vector2.Lerp(new Vector2(-28f + i * 28f, 62f), new Vector2(-44f + i * 28f, -52f), u);
                        Cizgi(i, p, 72f, new Vector2(22f, 5.5f), i == 1 ? Color.white : ana, Mathf.Sin(u * Mathf.PI) * 0.88f);
                    }
                    Halka(3, new Vector2(-8f, -34f), Mathf.Lerp(26f, 84f, Mathf.Repeat(t * 1.1f, 1f)), ana, 0.55f, 0f);
                    break;

                case "F1":
                case "F2":
                case "F3":
                case "F4":
                    {
                        int adet = _kartId == "F2" || _evrim ? 3 : 2;
                        float hiz = _kartId == "F3" ? 3.2f : 2.15f;
                        float temelR = _kartId == "F3" ? 60f : 48f;
                        float firlama = _evrim ? Mathf.Max(0f, Mathf.Sin(Mathf.Repeat(t * 0.72f, 1f) * Mathf.PI) * 20f) : 0f;
                        float r = Mathf.Min(68f, temelR + firlama);
                        Halka(0, Vector2.zero, r * 2f, ana, _evrim ? 0.55f : 0.34f, t * 18f);
                        for (int i = 0; i < adet; i++)
                        {
                            float a = t * hiz + i * (Mathf.PI * 2f / adet);
                            Vector2 p = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                            float boy = _kartId == "F2" ? 26f : 22f;
                            Nokta(1 + i, p, boy, altin, 0.96f);
                        }
                        if (_kartId == "F4")
                        {
                            float u = Mathf.Repeat(t * 0.9f, 1f);
                            Halka(4, Vector2.zero, Mathf.Lerp(46f, 146f, u), altin, (1f - u) * 0.65f, 0f);
                        }
                        else
                        {
                            float aIz = t * hiz - 0.38f;
                            Nokta(4, new Vector2(Mathf.Cos(aIz), Mathf.Sin(aIz)) * r, 12f, ana, 0.52f);
                        }
                        break;
                    }

                case "A1":
                    for (int i = 0; i < 5; i++)
                    {
                        float u = Mathf.Repeat(t * 0.92f + i * 0.20f, 1f);
                        float x = Mathf.Sin(t * 3.0f + i * 1.7f) * 28f + (i - 2) * 14f;
                        float y = Mathf.Lerp(-54f, 58f, u);
                        Nokta(i, new Vector2(x, y), Mathf.Lerp(24f, 9f, u), i % 2 == 0 ? altin : ana, Mathf.Sin(u * Mathf.PI) * 0.94f);
                    }
                    Halka(5, new Vector2(0f, -8f), 112f, ana, 0.34f + 0.14f * Mathf.Sin(t * 4f), 0f);
                    break;

                case "A2":
                    {
                        Vector2 m0 = new Vector2(0f, -24f), m1 = new Vector2(-46f, 34f), m2 = new Vector2(46f, 30f);
                        float u = Mathf.Repeat(t * 0.88f, 1f);
                        Nokta(0, m0, 26f * (1f - u * 0.35f), ana, 0.72f);
                        Nokta(1, m1, 18f, altin, 0.45f + 0.45f * u);
                        Nokta(2, m2, 18f, altin, 0.45f + 0.45f * u);
                        CizgiArasi(3, m0, m1, 4f, ana, 0.55f);
                        CizgiArasi(4, m0, m2, 4f, ana, 0.55f);
                        Nokta(5, Vector2.Lerp(m0, u < 0.5f ? m1 : m2, Mathf.Repeat(u * 2f, 1f)), 20f, altin, 0.96f);
                        break;
                    }

                case "A3":
                    {
                        float u = Mathf.Repeat(t * 0.86f, 1f);
                        if (u < 0.64f)
                        {
                            int aktifYuk = u < 0.22f ? 1 : u < 0.44f ? 2 : 3;
                            for (int i = 0; i < 3; i++)
                            {
                                float a = i * Mathf.PI * 2f / 3f + Mathf.PI * 0.5f;
                                Vector2 p = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * 34f;
                                Nokta(i, p, i < aktifYuk ? 24f : 14f, i < aktifYuk ? altin : ana, i < aktifYuk ? 0.96f : 0.30f);
                            }
                            Halka(3, Vector2.zero, 94f, ana, 0.35f + 0.12f * aktifYuk, 0f);
                        }
                        else
                        {
                            float p = (u - 0.64f) / 0.36f;
                            Halka(0, Vector2.zero, Mathf.Lerp(40f, 150f, p), altin, (1f - p) * 0.92f, 0f);
                            for (int i = 0; i < 4; i++)
                            {
                                float a = i * Mathf.PI * 0.5f + 0.785f;
                                Nokta(1 + i, new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(14f, 64f, p), 18f * (1f - p * 0.4f), ana, (1f - p) * 0.92f);
                            }
                        }
                        break;
                    }

                default:
                    Halka(0, Vector2.zero, 124f, ana, 0.36f + 0.15f * Mathf.Sin(t * 2.5f), 0f);
                    break;
            }
        }

        private void Nokta(int idx, Vector2 pos, float boy, Color renk, float alpha)
        {
            Image img = _parcalar[idx];
            img.enabled = alpha > 0.01f;
            if (!img.enabled) return;
            img.sprite = _noktaSprite;
            renk.a = alpha;
            img.color = renk;
            RectTransform rt = _parcaRt[idx];
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(boy, boy);
            rt.localRotation = Quaternion.identity;
        }

        private void Halka(int idx, Vector2 pos, float boy, Color renk, float alpha, float aci)
        {
            Image img = _parcalar[idx];
            img.enabled = alpha > 0.01f;
            if (!img.enabled) return;
            img.sprite = _halkaSprite;
            renk.a = alpha;
            img.color = renk;
            RectTransform rt = _parcaRt[idx];
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(boy, boy);
            rt.localRotation = Quaternion.Euler(0f, 0f, aci);
        }

        private void Hilal(int idx, Vector2 pos, float boy, float aci, Color renk, float alpha)
        {
            Image img = _parcalar[idx];
            img.enabled = alpha > 0.01f;
            if (!img.enabled) return;
            img.sprite = _hilalSprite;
            renk.a = alpha;
            img.color = renk;
            RectTransform rt = _parcaRt[idx];
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(boy, boy);
            rt.localRotation = Quaternion.Euler(0f, 0f, aci);
        }

        private void Kristal(int idx, Vector2 pos, float boy, float aci, Color renk, float alpha)
        {
            Image img = _parcalar[idx];
            img.enabled = alpha > 0.01f;
            if (!img.enabled) return;
            img.sprite = _kristalSprite;
            renk.a = alpha;
            img.color = renk;
            RectTransform rt = _parcaRt[idx];
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(boy, boy);
            rt.localRotation = Quaternion.Euler(0f, 0f, aci);
        }

        private void Cizgi(int idx, Vector2 pos, float aci, Vector2 boy, Color renk, float alpha)
        {
            Image img = _parcalar[idx];
            img.enabled = alpha > 0.01f;
            if (!img.enabled) return;
            img.sprite = _cizgiSprite;
            renk.a = alpha;
            img.color = renk;
            RectTransform rt = _parcaRt[idx];
            rt.anchoredPosition = pos;
            rt.sizeDelta = boy;
            rt.localRotation = Quaternion.Euler(0f, 0f, aci);
        }

        private void CizgiArasi(int idx, Vector2 a, Vector2 b, float kalinlik, Color renk, float alpha)
        {
            Vector2 d = b - a;
            float boy = d.magnitude;
            if (boy < 1f) return;
            float aci = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            Cizgi(idx, (a + b) * 0.5f, aci, new Vector2(boy, kalinlik), renk, alpha);
        }

        private static Image Katman(Transform ebeveyn, string ad, Sprite sprite, float boy)
        {
            var go = new GameObject(ad, typeof(RectTransform), typeof(Image));
            go.layer = ebeveyn.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(ebeveyn, false);
            rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(boy, boy);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }

        private static void SpriteleriHazirla()
        {
            if (_noktaSprite != null) return;
            var nokta = DokuOlustur(32, 32, (x, y) =>
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 15.5f;
                float a = Mathf.Clamp01(1f - r);
                return new Color(1f, 1f, 1f, a * a * (3f - 2f * a));
            });
            var halka = DokuOlustur(64, 64, (x, y) =>
            {
                float r = Vector2.Distance(new Vector2(x, y), new Vector2(31.5f, 31.5f));
                float a = Mathf.Clamp01(1f - Mathf.Abs(r - 28.5f) / 2.2f);
                return new Color(1f, 1f, 1f, a);
            });
            var hilal = DokuOlustur(64, 64, (x, y) =>
            {
                Vector2 m = new Vector2(x - 31.5f, y - 31.5f);
                float r = m.magnitude;
                float aci = Mathf.Atan2(m.y, m.x); // -pi..pi
                float yay = Mathf.Clamp01(1f - Mathf.Abs(aci) / 1.32f);
                float en = Mathf.Lerp(1f, 4.2f, yay);
                float h = Mathf.Clamp01(1f - Mathf.Abs(r - 25.5f) / en);
                return new Color(1f, 1f, 1f, h * Mathf.Clamp01(yay * 1.35f));
            });
            var kristal = DokuOlustur(48, 48, (x, y) =>
            {
                Vector2 m = new Vector2(x - 23.5f, y - 23.5f);
                float r = m.magnitude / 22f;
                float a = Mathf.Atan2(m.y, m.x);
                float kol = Mathf.Pow(Mathf.Abs(Mathf.Cos(a * 3f)), 10f);
                float c = Mathf.Clamp01((kol * 0.9f + 0.16f - r) * 5.2f);
                float dis = Mathf.Clamp01(1f - r);
                return new Color(1f, 1f, 1f, c * dis);
            });
            var cizgi = DokuOlustur(32, 8, (x, y) =>
            {
                float u = x / 31f;
                float v = Mathf.Abs(y - 3.5f) / 3.5f;
                float kenar = Mathf.Sin(u * Mathf.PI);
                return new Color(1f, 1f, 1f, Mathf.Clamp01(1f - v) * Mathf.Clamp01(kenar * 1.4f));
            });
            var mine = DokuOlustur(128, 128, (x, y) =>
            {
                Vector2 m = new Vector2(x - 63.5f, y - 63.5f);
                float r = m.magnitude / 62f;
                float parla = Mathf.Clamp01(1f - r * 0.85f);
                float ust = Mathf.Clamp01(0.55f + (m.y - m.x) / 150f);
                float ton = Mathf.Lerp(0.62f, 1.18f, parla * 0.7f + ust * 0.3f);
                return new Color(ton, ton, ton, Mathf.Clamp01((1f - r) * 24f));
            });

            _dokular = new[] { nokta, halka, hilal, kristal, cizgi, mine };
            _noktaSprite = SpriteOlustur(nokta);
            _halkaSprite = SpriteOlustur(halka);
            _hilalSprite = SpriteOlustur(hilal);
            _kristalSprite = SpriteOlustur(kristal);
            _cizgiSprite = SpriteOlustur(cizgi);
            _mineDiskSprite = SpriteOlustur(mine);
        }

        private static Texture2D DokuOlustur(int w, int h, System.Func<int, int, Color> f)
        {
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                    t.SetPixel(x, y, f(x, y));
            t.Apply(false, true);
            return t;
        }

        private static Sprite SpriteOlustur(Texture2D t) =>
            Sprite.Create(t, new Rect(0f, 0f, t.width, t.height), new Vector2(0.5f, 0.5f), 100f);
    }
}

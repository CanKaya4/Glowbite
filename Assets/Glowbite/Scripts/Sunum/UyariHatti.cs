using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Yerde mercan hücum hattı (Boss Böcek ve Koşucu). Başlangıç, bitiş ve genişlik simülasyondan gelir:
    /// çizilen alan vurulan alandır. Kademeli haritada hepsi zemine oturan ince kızıl-amber çerçevedir;
    /// düz haritada Koşucu hattının iki kenarı kesik çizgiyle gösterilir.
    /// </summary>
    public sealed class UyariHatti : MonoBehaviour
    {
        private static readonly Color Mercan = new Color32(0xFF, 0x4F, 0x5A, 0xFF);
        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static Material _mat;
        private static Material _kesikMat;

        private LineRenderer _alan, _dolgu;
        private float _yariGenislik;
        private LineRenderer _digerKenar;
        private bool _ince;

        // Kademeli harita: dolgu yerine zemine oturan ince çerçeve. Basamak ve gölge altında okunur kalır.
        private const int CerceveBoy = 26, CerceveUc = 5, CerceveNokta = (CerceveBoy + CerceveUc) * 2;
        private const float CerceveEn = 0.055f, CerceveHale = 0.26f;
        private static readonly Color Kizil = new Color(1f, 0.20f, 0.13f);
        private static readonly Color Amber = new Color(1f, 0.56f, 0.18f);
        private LineRenderer _hale;
        private readonly Vector3[] _cerceve = new Vector3[CerceveNokta];

        public static UyariHatti Olustur(string ad, Transform ebeveyn, float yariGenislik, bool ince = false)
        {
            var go = new GameObject(ad);
            go.transform.SetParent(ebeveyn, false);
            var h = go.AddComponent<UyariHatti>();
            h._yariGenislik = yariGenislik;
            h._ince = ince;
            h._alan = CizgiKur("HucumAlani", h.transform, 0);
            h._dolgu = CizgiKur("HucumDolgu", h.transform, 1);
            if (ince)
            {
                h._digerKenar = CizgiKur("HucumKenar", h.transform, 0);
                Kesikle(h._alan);
                Kesikle(h._digerKenar);
                h._dolgu.numCapVertices = 0;
            }
            h.Gizle();
            return h;
        }

        public void Guncelle(DusmanVarligi d)
        {
            bool acik = (d.SaldiriHazirliyor && d.HucumHazirligi) || d.Hucumda;
            _alan.enabled = acik;
            _dolgu.enabled = acik;
            if (_ince) _digerKenar.enabled = acik && ZeminYuksekligi.Duz;
            if (_hale != null) _hale.enabled = acik;
            if (!acik) return;

            float oran = d.SaldiriHazirliyor ? 1f - Mathf.Clamp01(d.UyariKalan / Mathf.Max(0.1f, d.UyariSuresi)) : 1f;
            float nabiz = 0.5f + 0.5f * Mathf.Sin(Time.time * (d.SaldiriHazirliyor ? 14f : 4f));
            Vector3 bas = ZeminYuksekligi.Yer(d.HucumBaslangic, 0.07f);
            Vector3 son = ZeminYuksekligi.Yer(d.HedefNokta, 0.07f);
            if (!ZeminYuksekligi.Duz)
            {
                CerceveCiz(bas, son, oran, nabiz);
                return;
            }
            if (_ince)
            {
                InceCiz(bas, son, oran, nabiz);
                return;
            }
            Ciz(_alan, bas, son, _yariGenislik * 2f, Mercan, 0.32f + 0.12f * nabiz);
            Vector3 kalk = Vector3.up * 0.01f;
            Ciz(_dolgu, bas + kalk, Vector3.Lerp(bas, son, oran) + kalk, _yariGenislik * 2f * (0.25f + 0.55f * oran), Color.Lerp(Safran, Mercan, oran), 0.6f);
        }

        // Vurulan koridorun dış sınırı: iki uzun kenar ve yuvarlak uçlar. İçerisi boştur; tek ince cephe çizgisi süreyi anlatır.
        private void CerceveCiz(Vector3 bas, Vector3 son, float oran, float nabiz)
        {
            if (_hale == null)
            {
                _hale = CizgiKur("HucumHale", transform, 0);
                foreach (LineRenderer lr in new[] { _alan, _hale })
                {
                    lr.loop = true;
                    lr.sharedMaterial = _mat;
                    lr.textureMode = LineTextureMode.Stretch;
                    lr.textureScale = Vector2.one;
                    lr.numCapVertices = 0;
                    lr.numCornerVertices = 2;
                    lr.positionCount = CerceveNokta;
                }
                _dolgu.numCapVertices = 0;
            }
            Vector3 yon = son - bas;
            yon.y = 0f;
            yon = yon.sqrMagnitude > 1e-4f ? yon.normalized : Vector3.forward;
            Vector3 yan = new Vector3(yon.z, 0f, -yon.x);
            const float pay = 0.08f;
            int n = 0;
            for (int i = 0; i < CerceveBoy; i++) _cerceve[n++] = Vector3.Lerp(bas, son, i / (CerceveBoy - 1f)) + yan * _yariGenislik;
            for (int i = 1; i <= CerceveUc; i++) _cerceve[n++] = son + Uc(yon, yan, i / (CerceveUc + 1f));
            for (int i = 0; i < CerceveBoy; i++) _cerceve[n++] = Vector3.Lerp(son, bas, i / (CerceveBoy - 1f)) - yan * _yariGenislik;
            for (int i = 1; i <= CerceveUc; i++) _cerceve[n++] = bas - Uc(yon, yan, i / (CerceveUc + 1f));
            for (int i = 0; i < CerceveNokta; i++) _cerceve[i] = ZeminYuksekligi.Oturt(_cerceve[i], pay);

            Color renk = Color.Lerp(Amber, Kizil, 0.35f + 0.65f * oran);
            // Koşucu'nun çerçevesi Tokmak'ınkinden daha incedir: tehdit büyüklüğü çizgiden okunur.
            float incelik = _ince ? 0.72f : 1f;
            Boya(_alan, renk, CerceveEn * incelik * (1f + 0.35f * nabiz * oran), 0.62f + 0.24f * nabiz);
            Boya(_hale, renk, CerceveHale * incelik, 0.07f + 0.07f * nabiz);
            _alan.SetPositions(_cerceve);
            _hale.SetPositions(_cerceve);

            Vector3 cephe = Vector3.Lerp(bas, son, oran);
            _dolgu.widthMultiplier = 0.045f * incelik;
            ZeminiIzle(_dolgu, ZeminYuksekligi.Oturt(cephe - yan * (_yariGenislik * 0.94f), pay), ZeminYuksekligi.Oturt(cephe + yan * (_yariGenislik * 0.94f), pay));
            Color c = Amber;
            c.a = 0.55f;
            _dolgu.startColor = _dolgu.endColor = c;
        }

        // Yarım elips uç: hattın sonu yumuşak kapanır, vurulan alanın dışına belirgin taşmaz.
        private Vector3 Uc(Vector3 yon, Vector3 yan, float u)
        {
            float a = u * Mathf.PI;
            return yan * (Mathf.Cos(a) * _yariGenislik) + yon * (Mathf.Sin(a) * _yariGenislik * 0.35f);
        }

        private static void Boya(LineRenderer lr, Color renk, float genislik, float saydamlik)
        {
            renk.a = saydamlik;
            lr.widthMultiplier = genislik;
            lr.startColor = lr.endColor = renk;
        }

        /// <summary>Düşman verisi olmadan kesik çizgi (yalnız ince hat): atışın geliş yönü.</summary>
        public void Goster(Vector3 bas, Vector3 son, float oran)
        {
            _alan.enabled = true;
            _dolgu.enabled = true;
            _digerKenar.enabled = true;
            InceCiz(bas, son, oran, 0.5f + 0.5f * Mathf.Sin(Time.time * 14f));
        }

        // Zemin açık kalır: iki kesik kenar vurulan genişliği, ortadaki ince çizgi kalan süreyi gösterir.
        private void InceCiz(Vector3 bas, Vector3 son, float oran, float nabiz)
        {
            Vector3 yon = (son - bas).normalized;
            Vector3 yan = new Vector3(yon.z, 0f, -yon.x) * _yariGenislik;
            float saydamlik = 0.75f + 0.25f * nabiz;
            Ciz(_alan, bas - yan, son - yan, 0.09f, Mercan, saydamlik);
            Ciz(_digerKenar, bas + yan, son + yan, 0.09f, Mercan, saydamlik);
            Ciz(_dolgu, bas, Vector3.Lerp(bas, son, oran), 0.07f + 0.09f * oran, Mercan, 1f);
        }

        private static void Kesikle(LineRenderer lr)
        {
            if (_kesikMat == null)
            {
                var doku = new Texture2D(8, 1, TextureFormat.RGBA32, false) { name = "KesikCizgi", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Point };
                for (int x = 0; x < 8; x++) doku.SetPixel(x, 0, x < 5 ? Color.white : new Color(1f, 1f, 1f, 0f));
                doku.Apply();
                _kesikMat = new Material(Shader.Find("Sprites/Default")) { mainTexture = doku };
            }
            lr.sharedMaterial = _kesikMat;
            lr.numCapVertices = 0;
            lr.textureMode = LineTextureMode.Tile;
            // Döşeme birimi dünya metresidir: her 0,55 birimde bir çizgi.
            lr.textureScale = new Vector2(1f / 0.55f, 1f);
        }

        public void Gizle()
        {
            if (_ince) _digerKenar.enabled = false;
            if (_hale != null) _hale.enabled = false;
            _alan.enabled = false;
            _dolgu.enabled = false;
        }

        /// <summary>Yere yatık, gölgesiz çizgi; yerdeki bütün çizgi efektleri bunu kullanır.</summary>
        internal static LineRenderer CizgiKur(string ad, Transform ebeveyn, int sira)
        {
            if (_mat == null) _mat = new Material(Shader.Find("Sprites/Default"));
            var go = new GameObject(ad);
            go.transform.SetParent(ebeveyn, false);
            go.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            LineRenderer lr = go.AddComponent<LineRenderer>();
            lr.useWorldSpace = true;
            lr.alignment = LineAlignment.TransformZ;
            lr.numCapVertices = 12;
            lr.positionCount = 2;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            lr.sharedMaterial = _mat;
            lr.sortingOrder = sira;
            return lr;
        }

        private const int EgimNokta = 9;

        /// <summary>Düzlükte iki nokta; kademeli haritada çizgi zeminin üstünden örneklenir.</summary>
        internal static void ZeminiIzle(LineRenderer lr, Vector3 bas, Vector3 son)
        {
            float a = ZeminYuksekligi.Al(bas.z), b = ZeminYuksekligi.Al(son.z);
            int nokta = Mathf.Approximately(a, b) ? 2 : EgimNokta;
            if (lr.positionCount != nokta) lr.positionCount = nokta;
            float ust = bas.y - a;
            for (int i = 0; i < nokta; i++)
            {
                Vector3 p = Vector3.Lerp(bas, son, i / (nokta - 1f));
                lr.SetPosition(i, ZeminYuksekligi.Oturt(p, ust));
            }
        }

        private static void Ciz(LineRenderer lr, Vector3 bas, Vector3 son, float genislik, Color renk, float saydamlik)
        {
            renk.a = saydamlik;
            lr.widthMultiplier = genislik;
            ZeminiIzle(lr, bas, son);
            lr.startColor = renk;
            lr.endColor = renk;
        }
    }
}

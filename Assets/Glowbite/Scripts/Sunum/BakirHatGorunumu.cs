using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Bakır hattın kuşatma sonundaki ince amber parlaması ve geç kalan oyuncuya jeneratör yön oku. Hat yalnız
    /// düşmana vurur; bu yüzden vurulan genişlik değil, telin kendisi parlar. Sönük tel zemin mesh'idir (menü 12).
    /// </summary>
    public sealed class BakirHatGorunumu : MonoBehaviour
    {
        private const float BosalmaSuresi = 0.6f;
        private const float AkisSuresi = 0.3f;
        private const int UcNokta = 10;
        private const int OkSayisi = 3;
        // Yarım gömülü bakır borunun (menü 12) hemen üstü.
        private const float Yukseklik = 0.046f;
        // Kenarı sönen doku yüzünden görünen çekirdek bunun yaklaşık yarısıdır.
        private const float HatGenislik = 0.18f;
        private const float AkisDongusu = 1.3f;
        private const float KivilcimBoyu = 0.09f;

        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color Amber = new Color32(0xF2, 0x8A, 0x2E, 0xFF);
        private static readonly Color Kor = new Color32(0xFF, 0xD9, 0x9A, 0xFF);
        private static Material _yumusakMat;

        // Kademeli haritada parlama, borunun gerçek 3B yolunu izler (jeneratörden uca).
        private Vector3[] _boruYolu;
        private Vector3[][] _hatlar;
        private float[] _boylar;
        private LineRenderer[] _tel, _uc;
        private LineRenderer[] _ok;
        private float _bosalmaKalan;
        private float _uyari = -1f;
        private bool _kusatmaSuruyor;
        private float _sarjOrani;
        private System.Action<Vector3> _kivilcim;
        private int _kivilcimSira;
        private static readonly float[] KivilcimYerleri = { 0.12f, 0.45f, 0.8f };

        public static BakirHatGorunumu Olustur(DalgaSavasSimulasyonu sim, Transform ebeveyn, Vector3[] boruYolu = null)
        {
            var go = new GameObject("BakirHatlar");
            go.transform.SetParent(ebeveyn, false);
            var g = go.AddComponent<BakirHatGorunumu>();
            g._boruYolu = boruYolu != null && boruYolu.Length > 1 ? boruYolu : null;
            g.Kur(sim);
            return g;
        }

        private void Kur(DalgaSavasSimulasyonu sim)
        {
            SimVektor2[][] kaynak = sim.Harita != null ? sim.Harita.BakirHatlar : new SimVektor2[0][];
            int n = kaynak.Length;
            _hatlar = new Vector3[n][];
            _boylar = new float[n];
            _tel = new LineRenderer[n];
            _uc = new LineRenderer[n];
            for (int i = 0; i < n; i++)
            {
                bool boru = i == 0 && _boruYolu != null;
                _hatlar[i] = new Vector3[boru ? _boruYolu.Length : kaynak[i].Length];
                for (int k = 0; k < _hatlar[i].Length; k++)
                {
                    _hatlar[i][k] = boru ? _boruYolu[k] : ZeminYuksekligi.Yer(kaynak[i][k], Yukseklik);
                    if (k > 0) _boylar[i] += Vector3.Distance(_hatlar[i][k - 1], _hatlar[i][k]);
                }
                _tel[i] = TamHat("Tel" + i, i, 1);
                _uc[i] = UyariHatti.CizgiKur("Uc" + i, transform, 2);
                _uc[i].positionCount = UcNokta;
                _uc[i].sharedMaterial = YumusakMat();
                _uc[i].widthMultiplier = HatGenislik;
                if (_boruYolu != null) _uc[i].alignment = LineAlignment.View;
                _uc[i].enabled = false;
            }

            _ok = new LineRenderer[OkSayisi];
            for (int i = 0; i < OkSayisi; i++)
            {
                _ok[i] = UyariHatti.CizgiKur("YonOku" + i, transform, 3);
                _ok[i].positionCount = 3;
                _ok[i].numCornerVertices = 4;
                _ok[i].widthMultiplier = 0.16f;
                _ok[i].enabled = false;
            }
            Ciz();
        }

        private LineRenderer TamHat(string ad, int hat, int sira)
        {
            LineRenderer lr = UyariHatti.CizgiKur(ad, transform, sira);
            lr.numCornerVertices = 6;
            lr.sharedMaterial = YumusakMat();
            lr.widthMultiplier = HatGenislik;
            if (_boruYolu != null) lr.alignment = LineAlignment.View;
            lr.positionCount = _hatlar[hat].Length;
            lr.SetPositions(_hatlar[hat]);
            return lr;
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            _uyari = sim.BakirHatParliyor ? 1f - Mathf.Clamp01(sim.KusatmaKalan / sim.Sabitler.HatUyari) : -1f;
            _kusatmaSuruyor = sim.KusatmaSuruyor || (sim.JeneratorUyandi && !sim.JeneratorTamamlandi);
            _sarjOrani = sim.JeneratorSarjOrani;
            OkCiz(sim);
        }

        /// <summary>Süre doldu: enerji jeneratörden uçlara akar, sonra hat söner.</summary>
        public void Bosalt(System.Action<Vector3> kivilcim)
        {
            _kivilcim = kivilcim;
            _kivilcimSira = 0;
            _bosalmaKalan = BosalmaSuresi;
            _uyari = -1f;
            _kusatmaSuruyor = false;
            for (int i = 0; i < _ok.Length; i++) _ok[i].enabled = false;
        }

        // Boşalma kart paneli açılırken de sürer; bu yüzden kendi zamanıyla çizilir.
        private void Update()
        {
            if (_hatlar == null) return;
            if (_bosalmaKalan > 0f) _bosalmaKalan = Mathf.Max(0f, _bosalmaKalan - Time.deltaTime);
            KivilcimSac();
            Ciz();
        }

        // Akan uç geçtikçe her hatta aynı anda çakar.
        private void KivilcimSac()
        {
            if (_kivilcim == null || _bosalmaKalan <= 0f) return;
            float t = (BosalmaSuresi - _bosalmaKalan) / AkisSuresi;
            while (_kivilcimSira < KivilcimYerleri.Length && t >= KivilcimYerleri[_kivilcimSira])
            {
                for (int i = 0; i < _hatlar.Length; i++) _kivilcim(Nokta(i, KivilcimYerleri[_kivilcimSira]));
                _kivilcimSira++;
            }
        }

        private void Ciz()
        {
            bool uyari = _uyari >= 0f;
            bool bosalma = _bosalmaKalan > 0f;
            bool boruAkisi = _boruYolu != null && _kusatmaSuruyor && !bosalma;
            float gerilim = Mathf.InverseLerp(0.80f, 1.0f, _sarjOrani);
            // Atım son saniyelere doğru hafifçe sıklaşır; hiçbir an düz sarı şeride dönmez.
            float nabiz = (!uyari && !boruAkisi) || OyuncuProfili.AzHareket
                ? 0.5f
                : 0.5f + 0.5f * Mathf.Sin(Time.time * (boruAkisi && !uyari ? Mathf.Lerp(6f, 13f, _sarjOrani) : Mathf.Lerp(4f, 11f, uyari ? _uyari : _sarjOrani)));
            float sonme = _bosalmaKalan / BosalmaSuresi;
            float dongu = boruAkisi ? Mathf.Lerp(1.15f, 0.50f, _sarjOrani) : AkisDongusu;
            float kuyrukBoy = boruAkisi ? 0.24f : KivilcimBoyu;
            // Kıvılcım uyarıda ve kuşatmada sürekli akar, boşalmada bir kez hızla uca koşar.
            float t = bosalma ? (BosalmaSuresi - _bosalmaKalan) / AkisSuresi : Mathf.Repeat(Time.time / dongu, 1f + kuyrukBoy);
            bool akis = bosalma ? t <= 1f + KivilcimBoyu : (uyari || boruAkisi) && !OyuncuProfili.AzHareket;
            float hatEn = boruAkisi ? HatGenislik * (1.10f + 0.40f * nabiz + 0.25f * gerilim) : HatGenislik;
            for (int i = 0; i < _hatlar.Length; i++)
            {
                _tel[i].enabled = uyari || bosalma || boruAkisi;
                _tel[i].widthMultiplier = hatEn;
                if (uyari) Boya(_tel[i], Color.Lerp(Amber, Safran, 0.35f * nabiz), 0.30f + 0.30f * _uyari + 0.15f * nabiz);
                else if (bosalma) Boya(_tel[i], Color.Lerp(Amber, Kor, sonme), 0.9f * sonme);
                else if (boruAkisi) Boya(_tel[i], Color.Lerp(Amber, Safran, 0.25f + 0.45f * _sarjOrani), Mathf.Lerp(0.32f, 0.62f, _sarjOrani) + (0.24f + 0.08f * gerilim) * nabiz);

                _uc[i].enabled = akis;
                _uc[i].widthMultiplier = hatEn;
                if (!akis) continue;
                for (int k = 0; k < UcNokta; k++)
                {
                    float u = Mathf.Clamp01(t - kuyrukBoy + kuyrukBoy * k / (UcNokta - 1));
                    _uc[i].SetPosition(k, Nokta(i, u) + Vector3.up * 0.01f);
                }
                Color kuyruk = Amber;
                kuyruk.a = 0f;
                _uc[i].startColor = kuyruk;
                _uc[i].endColor = Color.Lerp(Safran, Kor, 0.55f + 0.45f * _sarjOrani);
            }
        }

        // Çizginin iki kenarı saydama söner: tel zemine gömülü ısı gibi okunur, düz bant gibi değil.
        internal static Material YumusakMat()
        {
            if (_yumusakMat != null) return _yumusakMat;
            const int N = 32;
            var doku = new Texture2D(1, N, TextureFormat.RGBA32, false) { name = "YumusakHat", wrapMode = TextureWrapMode.Clamp };
            for (int y = 0; y < N; y++)
            {
                float d = Mathf.Abs((y + 0.5f) / N * 2f - 1f);
                doku.SetPixel(0, y, new Color(1f, 1f, 1f, (1f - d) * (1f - d) * (1f + 2f * d)));
            }
            doku.Apply();
            _yumusakMat = new Material(Shader.Find("Sprites/Default")) { mainTexture = doku };
            return _yumusakMat;
        }

        private Vector3 Nokta(int hat, float u)
        {
            Vector3[] h = _hatlar[hat];
            float kalan = u * _boylar[hat];
            for (int k = 1; k < h.Length; k++)
            {
                float boy = Vector3.Distance(h[k - 1], h[k]);
                if (kalan <= boy) return Vector3.Lerp(h[k - 1], h[k], kalan / Mathf.Max(0.001f, boy));
                kalan -= boy;
            }
            return h[h.Length - 1];
        }

        // Mira'nın ayak ucunda jeneratöre bakan üç kısa ok ucu.
        private void OkCiz(DalgaSavasSimulasyonu sim)
        {
            Vector3 bas = ZeminYuksekligi.Yer(sim.OyuncuKonum, 0.09f);
            Vector3 fark = ZeminYuksekligi.Yer(sim.JeneratorKonum, 0.09f) - bas;
            float mesafe = fark.magnitude;
            bool acik = sim.YonOkuGerekli && mesafe > 3.4f;
            Vector3 yon = acik ? fark / mesafe : Vector3.forward;
            Vector3 yan = new Vector3(yon.z, 0f, -yon.x);
            for (int i = 0; i < _ok.Length; i++)
            {
                _ok[i].enabled = acik;
                if (!acik) continue;
                Vector3 tepe = bas + yon * (1.5f + i * 0.42f);
                _ok[i].SetPosition(0, tepe - yon * 0.32f - yan * 0.34f);
                _ok[i].SetPosition(1, tepe);
                _ok[i].SetPosition(2, tepe - yon * 0.32f + yan * 0.34f);
                Boya(_ok[i], Safran, 0.35f + 0.65f * Mathf.Clamp01(Mathf.Sin(Time.time * 7f - i * 0.9f)));
            }
        }

        private static void Boya(LineRenderer lr, Color renk, float saydamlik)
        {
            renk.a = saydamlik;
            lr.startColor = renk;
            lr.endColor = renk;
        }
    }
}

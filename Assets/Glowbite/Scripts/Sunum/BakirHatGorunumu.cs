using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Bakır hattın kuşatma sonundaki parlaması ve geç kalan oyuncuya jeneratör yön oku. Yalnız çizgi
    /// efektidir; parlama genişliği simülasyonun vurduğu genişliktir. Sönük tel zemin mesh'idir (menü 12).
    /// </summary>
    public sealed class BakirHatGorunumu : MonoBehaviour
    {
        private const float BosalmaSuresi = 0.6f;
        private const float AkisSuresi = 0.3f;
        private const int UcNokta = 10;
        private const int OkSayisi = 3;
        private const float Yukseklik = 0.045f;

        private static readonly Color Safran = new Color32(0xFC, 0xB8, 0x2D, 0xFF);
        private static readonly Color Kor = new Color32(0xFF, 0xF1, 0xC9, 0xFF);

        private Vector3[][] _hatlar;
        private float[] _boylar;
        private LineRenderer[] _tel, _isima, _uc;
        private LineRenderer[] _ok;
        private float _genislik;
        private float _bosalmaKalan;
        private float _uyari = -1f;
        private System.Action<Vector3> _kivilcim;
        private int _kivilcimSira;
        private static readonly float[] KivilcimYerleri = { 0.12f, 0.45f, 0.8f };

        public static BakirHatGorunumu Olustur(DalgaSavasSimulasyonu sim, Transform ebeveyn)
        {
            var go = new GameObject("BakirHatlar");
            go.transform.SetParent(ebeveyn, false);
            var g = go.AddComponent<BakirHatGorunumu>();
            g.Kur(sim);
            return g;
        }

        private void Kur(DalgaSavasSimulasyonu sim)
        {
            SimVektor2[][] kaynak = sim.Harita != null ? sim.Harita.BakirHatlar : new SimVektor2[0][];
            _genislik = sim.Sabitler.HatYariGenislik * 2f;
            int n = kaynak.Length;
            _hatlar = new Vector3[n][];
            _boylar = new float[n];
            _tel = new LineRenderer[n];
            _isima = new LineRenderer[n];
            _uc = new LineRenderer[n];
            for (int i = 0; i < n; i++)
            {
                _hatlar[i] = new Vector3[kaynak[i].Length];
                for (int k = 0; k < kaynak[i].Length; k++)
                {
                    _hatlar[i][k] = new Vector3(kaynak[i][k].X, Yukseklik, kaynak[i][k].Y);
                    if (k > 0) _boylar[i] += Vector3.Distance(_hatlar[i][k - 1], _hatlar[i][k]);
                }
                _isima[i] = TamHat("Isima" + i, i, 0);
                _tel[i] = TamHat("Tel" + i, i, 1);
                _uc[i] = UyariHatti.CizgiKur("Uc" + i, transform, 2);
                _uc[i].positionCount = UcNokta;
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
            lr.positionCount = _hatlar[hat].Length;
            lr.SetPositions(_hatlar[hat]);
            return lr;
        }

        public void Guncelle(DalgaSavasSimulasyonu sim)
        {
            _uyari = sim.BakirHatParliyor ? 1f - Mathf.Clamp01(sim.KusatmaKalan / sim.Sabitler.HatUyari) : -1f;
            OkCiz(sim);
        }

        /// <summary>Süre doldu: enerji jeneratörden uçlara akar, sonra hat söner.</summary>
        public void Bosalt(System.Action<Vector3> kivilcim)
        {
            _kivilcim = kivilcim;
            _kivilcimSira = 0;
            _bosalmaKalan = BosalmaSuresi;
            _uyari = -1f;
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
            // Atım son saniyelere doğru sıklaşır.
            float nabiz = uyari ? 0.5f + 0.5f * Mathf.Sin(Time.time * Mathf.Lerp(7f, 24f, _uyari)) : 0f;
            float sonme = _bosalmaKalan / BosalmaSuresi;
            for (int i = 0; i < _hatlar.Length; i++)
            {
                _isima[i].enabled = uyari || bosalma;
                _tel[i].enabled = uyari || bosalma;
                if (uyari)
                {
                    _isima[i].widthMultiplier = _genislik;
                    Boya(_isima[i], Safran, 0.1f + 0.18f * _uyari + 0.14f * nabiz);
                    _tel[i].widthMultiplier = 0.16f + 0.1f * _uyari;
                    Boya(_tel[i], Color.Lerp(Safran, Kor, nabiz), 0.95f);
                }
                else if (bosalma)
                {
                    _isima[i].widthMultiplier = _genislik * (1f + 0.25f * sonme);
                    Boya(_isima[i], Kor, 0.75f * sonme);
                    _tel[i].widthMultiplier = 0.16f + 0.2f * sonme;
                    Boya(_tel[i], Kor, 1f);
                }

                float t = (BosalmaSuresi - _bosalmaKalan) / AkisSuresi;
                _uc[i].enabled = bosalma && t <= 1.3f;
                if (!_uc[i].enabled) continue;
                for (int k = 0; k < UcNokta; k++)
                {
                    float u = Mathf.Clamp01(t - 0.3f + 0.3f * k / (UcNokta - 1));
                    _uc[i].SetPosition(k, Nokta(i, u) + Vector3.up * 0.03f);
                }
                _uc[i].widthMultiplier = 0.6f;
                Color kuyruk = Safran;
                kuyruk.a = 0f;
                _uc[i].startColor = kuyruk;
                _uc[i].endColor = Color.white;
            }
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
            Vector3 bas = new Vector3(sim.OyuncuKonum.X, 0.09f, sim.OyuncuKonum.Y);
            Vector3 fark = new Vector3(sim.JeneratorKonum.X, 0.09f, sim.JeneratorKonum.Y) - bas;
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

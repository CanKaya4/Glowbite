using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>
    /// Durağan parçalar (engel, çalı) için 2B kova ızgarası. Sorgu yalnız yakındaki hücreleri gezer;
    /// sonuç düz liste taramasıyla aynıdır, numaralar küçükten büyüğe verilir. Ayırma yalnız kurulumdadır.
    /// </summary>
    internal sealed class EngelIzgarasi
    {
        public const float Hucre = 2f;

        private int _en, _boy, _adet, _soru;
        private float _yariEn, _yariBoy;
        private int[] _bas = Array.Empty<int>(); // Hücre c'nin parçaları: _parca[_bas[c] .. _bas[c + 1])
        private int[] _parca = Array.Empty<int>();
        private int[] _damga = Array.Empty<int>();
        private int[] _aday = Array.Empty<int>();

        /// <summary>Kurulduğu parça sayısı; liste sonradan değiştiyse ızgara eskimiştir. Kurulmadıysa -1.</summary>
        public int Adet => _adet;

        public EngelIzgarasi() { _adet = -1; }

        public void Birak() => _adet = -1;

        public void Kur(float yariGenislik, float yariDerinlik, List<ArenaEngeli> engeller)
        {
            _yariEn = yariGenislik;
            _yariBoy = yariDerinlik;
            _en = Math.Max(1, (int)Math.Ceiling(yariGenislik * 2f / Hucre));
            _boy = Math.Max(1, (int)Math.Ceiling(yariDerinlik * 2f / Hucre));
            _adet = engeller.Count;
            _soru = 0;
            _damga = new int[_adet];
            _aday = new int[_adet];
            _bas = new int[_en * _boy + 1];
            for (int gecis = 0; gecis < 2; gecis++)
            {
                for (int i = 0; i < _adet; i++)
                {
                    ArenaEngeli e = engeller[i];
                    float yx = e.YariGenislik, yy = e.KutuMu ? e.YariDerinlik : e.YariGenislik;
                    int x0 = X(e.Merkez.X - yx), x1 = X(e.Merkez.X + yx), y0 = Y(e.Merkez.Y - yy), y1 = Y(e.Merkez.Y + yy);
                    for (int y = y0; y <= y1; y++)
                        for (int x = x0; x <= x1; x++)
                        {
                            int c = y * _en + x;
                            if (gecis == 0) _bas[c + 1]++;
                            else _parca[_bas[c] + _doluluk[c]++] = i;
                        }
                }
                if (gecis == 1) break;
                for (int c = 0; c < _en * _boy; c++) _bas[c + 1] += _bas[c];
                _parca = new int[_bas[_en * _boy]];
                _doluluk = new int[_en * _boy];
            }
            _doluluk = null;
        }

        private int[] _doluluk;

        /// <summary>Kareyle (merkez ± pay) kesişen hücrelerdeki parçalar. Dönen dizi sonraki sorguya kadar geçerlidir.</summary>
        public int[] Yakin(SimVektor2 p, float pay, out int adet)
        {
            _soru++;
            adet = 0;
            int y1 = Y(p.Y + pay), x0 = X(p.X - pay), x1 = X(p.X + pay);
            for (int y = Y(p.Y - pay); y <= y1; y++) SatirEkle(y, x0, x1, ref adet);
            Sirala(adet);
            return _aday;
        }

        /// <summary>Doğru parçasının (pay kadar şişirilmiş) geçtiği hücrelerdeki parçalar.</summary>
        public int[] HatUstu(SimVektor2 a, SimVektor2 b, float pay, out int adet)
        {
            _soru++;
            adet = 0;
            int y0 = Y(Math.Min(a.Y, b.Y) - pay), y1 = Y(Math.Max(a.Y, b.Y) + pay);
            float dy = b.Y - a.Y;
            for (int y = y0; y <= y1; y++)
            {
                float t0 = 0f, t1 = 1f;
                if (Math.Abs(dy) > 1e-4f)
                {
                    // Uçtaki hücreler arena dışını da taşır: kırpılmaz.
                    float alt = y == 0 ? float.MinValue : -_yariBoy + y * Hucre - pay, ust = y == _boy - 1 ? float.MaxValue : -_yariBoy + (y + 1) * Hucre + pay;
                    float u0 = (alt - a.Y) / dy, u1 = (ust - a.Y) / dy;
                    t0 = Math.Max(0f, Math.Min(1f, Math.Min(u0, u1)));
                    t1 = Math.Min(1f, Math.Max(0f, Math.Max(u0, u1)));
                }
                float xa = a.X + (b.X - a.X) * t0, xb = a.X + (b.X - a.X) * t1;
                SatirEkle(y, X(Math.Min(xa, xb) - pay), X(Math.Max(xa, xb) + pay), ref adet);
            }
            return _aday;
        }

        private void SatirEkle(int y, int x0, int x1, ref int adet)
        {
            for (int k = _bas[y * _en + x0]; k < _bas[y * _en + x1 + 1]; k++)
            {
                int i = _parca[k];
                if (_damga[i] == _soru) continue;
                _damga[i] = _soru;
                _aday[adet++] = i;
            }
        }

        // Aday sayısı küçüktür; araya sokma yeterlidir ve ayırmaz.
        private void Sirala(int adet)
        {
            for (int i = 1; i < adet; i++)
            {
                int v = _aday[i], j = i - 1;
                while (j >= 0 && _aday[j] > v) { _aday[j + 1] = _aday[j]; j--; }
                _aday[j + 1] = v;
            }
        }

        private int X(float x) => Math.Max(0, Math.Min(_en - 1, (int)Math.Floor((x + _yariEn) / Hucre)));
        private int Y(float y) => Math.Max(0, Math.Min(_boy - 1, (int)Math.Floor((y + _yariBoy) / Hucre)));
    }
}

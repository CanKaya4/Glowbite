using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>
    /// Oyuncuya giden en kısa yolun ızgarası. Büyük saksı adalarında sürünün takılmadan dolanması içindir.
    /// Ayırma yalnız <see cref="Kur"/> içinde yapılır.
    /// </summary>
    internal sealed class AkisAlani
    {
        private const float Hucre = 0.5f;
        private const float KatiPay = 0.1f;
        private const float DarPay = 0.75f;
        private const int DarCarpan = 4;
        private const int Erisilmez = int.MaxValue;

        private static readonly int[] Dx = { 1, -1, 0, 0, 1, 1, -1, -1 };
        private static readonly int[] Dy = { 0, 0, 1, -1, 1, -1, 1, -1 };

        private int _en, _boy;
        private float _yariEn, _yariBoy;
        private byte[] _carpan = Array.Empty<byte>(); // 0 = katı
        private int[] _maliyet = Array.Empty<int>();
        private int[] _kuyruk = Array.Empty<int>();
        private bool[] _kuyrukta = Array.Empty<bool>();
        private int _hedef = -1;

        public void Kur(float yariGenislik, float yariDerinlik, List<ArenaEngeli> engeller)
        {
            _yariEn = yariGenislik;
            _yariBoy = yariDerinlik;
            _en = Math.Max(1, (int)Math.Ceiling(yariGenislik * 2f / Hucre));
            _boy = Math.Max(1, (int)Math.Ceiling(yariDerinlik * 2f / Hucre));
            int n = _en * _boy;
            if (_carpan.Length != n)
            {
                _carpan = new byte[n];
                _maliyet = new int[n];
                _kuyruk = new int[n];
                _kuyrukta = new bool[n];
            }
            for (int c = 0; c < n; c++)
            {
                SimVektor2 m = Merkez(c);
                float enYakin = float.MaxValue;
                for (int i = 0; i < engeller.Count; i++) enYakin = Math.Min(enYakin, engeller[i].Uzaklik(m));
                _carpan[c] = (byte)(enYakin < KatiPay ? 0 : enYakin < DarPay ? DarCarpan : 1);
            }
            _hedef = -1;
        }

        public void Guncelle(SimVektor2 oyuncu)
        {
            int hedef = HucreBul(oyuncu);
            if (hedef == _hedef) return;
            _hedef = hedef;

            int n = _maliyet.Length;
            for (int i = 0; i < n; i++) { _maliyet[i] = Erisilmez; _kuyrukta[i] = false; }
            int bas = 0, adet = 1;
            _maliyet[hedef] = 0;
            _kuyruk[0] = hedef;
            _kuyrukta[hedef] = true;
            while (adet > 0)
            {
                int c = _kuyruk[bas];
                bas = (bas + 1) % n;
                adet--;
                _kuyrukta[c] = false;
                for (int k = 0; k < 8; k++)
                {
                    int y = Komsu(c, k);
                    if (y < 0) continue;
                    int yeni = _maliyet[c] + (k < 4 ? 10 : 14) * _carpan[y];
                    if (yeni >= _maliyet[y]) continue;
                    _maliyet[y] = yeni;
                    if (_kuyrukta[y]) continue;
                    _kuyrukta[y] = true;
                    _kuyruk[(bas + adet) % n] = y;
                    adet++;
                }
            }
        }

        public bool YonBul(SimVektor2 p, out SimVektor2 yon)
        {
            int c = HucreBul(p);
            int enIyi = -1;
            int enAz = _maliyet[c];
            for (int k = 0; k < 8; k++)
            {
                int y = Komsu(c, k);
                if (y < 0 || _maliyet[y] >= enAz) continue;
                enAz = _maliyet[y];
                enIyi = y;
            }
            yon = enIyi < 0 ? SimVektor2.Sifir : (Merkez(enIyi) - p).Normalize();
            return enIyi >= 0 && yon.UzunlukKare > 0.5f;
        }

        /// <summary>Oyuncunun bulunduğu alandan bu noktaya yürünebiliyor mu?</summary>
        public bool Erisilir(SimVektor2 p) => _maliyet[HucreBul(p)] != Erisilmez;

        private int Komsu(int c, int k)
        {
            int x = c % _en + Dx[k], y = c / _en + Dy[k];
            if (x < 0 || y < 0 || x >= _en || y >= _boy) return -1;
            int h = y * _en + x;
            if (_carpan[h] == 0) return -1;
            // Çapraz adım katı köşeyi kesmez.
            if (k >= 4 && (_carpan[c / _en * _en + x] == 0 || _carpan[y * _en + c % _en] == 0)) return -1;
            return h;
        }

        private int HucreBul(SimVektor2 p)
        {
            int x = Math.Max(0, Math.Min(_en - 1, (int)((p.X + _yariEn) / Hucre)));
            int y = Math.Max(0, Math.Min(_boy - 1, (int)((p.Y + _yariBoy) / Hucre)));
            return y * _en + x;
        }

        private SimVektor2 Merkez(int c) => new SimVektor2(-_yariEn + (c % _en + 0.5f) * Hucre, -_yariBoy + (c / _en + 0.5f) * Hucre);
    }
}

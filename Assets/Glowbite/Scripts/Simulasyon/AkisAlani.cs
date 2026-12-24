using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>
    /// Oyuncuya giden en kısa yolun ızgarası. Büyük saksı adalarında sürünün takılmadan dolanması içindir.
    /// Büyük haritada yalnız oyuncunun çevresindeki kare pencere hesaplanır; pencere haritadan büyükse sonuç
    /// tam haritayla aynıdır. Ayırma yalnız <see cref="Kur"/> içinde yapılır.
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
        private byte[] _pencere = Array.Empty<byte>(); // _carpan'ın pencereye düşen kopyası
        private int[] _maliyet = Array.Empty<int>();
        private int[] _kuyruk = Array.Empty<int>();
        private bool[] _kuyrukta = Array.Empty<bool>();
        private int _hedef = -1;
        // Pencere: _pEn × _pBoy hücre, sol alt köşesi haritanın (_ox, _oy) hücresinde. Maliyet dizileri pencereye göredir.
        private int _pEn, _pBoy, _ox, _oy;

        /// <summary>Her güncellemede taranan en çok hücre sayısı.</summary>
        public int PencereHucresi => _pEn * _pBoy;

        /// <param name="pencere">Güncellenen karenin kenarı (birim); 0 ise bütün harita.</param>
        /// <param name="izgara">Verilirse hücre açıklığı yalnız yakındaki engellerle ölçülür.</param>
        public void Kur(float yariGenislik, float yariDerinlik, List<ArenaEngeli> engeller, float pencere = 0f, EngelIzgarasi izgara = null)
        {
            _yariEn = yariGenislik;
            _yariBoy = yariDerinlik;
            _en = Math.Max(1, (int)Math.Ceiling(yariGenislik * 2f / Hucre));
            _boy = Math.Max(1, (int)Math.Ceiling(yariDerinlik * 2f / Hucre));
            int kenar = pencere > 0f ? Math.Max(2, (int)Math.Ceiling(pencere / Hucre)) : int.MaxValue;
            _pEn = Math.Min(_en, kenar);
            _pBoy = Math.Min(_boy, kenar);
            _ox = _oy = 0;
            int toplam = _en * _boy, n = _pEn * _pBoy;
            if (_carpan.Length != toplam) _carpan = new byte[toplam];
            if (_maliyet.Length != n)
            {
                _pencere = new byte[n];
                _maliyet = new int[n];
                _kuyruk = new int[n];
                _kuyrukta = new bool[n];
            }
            for (int c = 0; c < toplam; c++)
            {
                var m = new SimVektor2(-_yariEn + (c % _en + 0.5f) * Hucre, -_yariBoy + (c / _en + 0.5f) * Hucre);
                float enYakin = float.MaxValue;
                if (izgara != null)
                {
                    int[] aday = izgara.Yakin(m, DarPay, out int adet);
                    for (int i = 0; i < adet; i++) enYakin = Math.Min(enYakin, engeller[aday[i]].Uzaklik(m));
                }
                else for (int i = 0; i < engeller.Count; i++) enYakin = Math.Min(enYakin, engeller[i].Uzaklik(m));
                _carpan[c] = (byte)(enYakin < KatiPay ? 0 : enYakin < DarPay ? DarCarpan : 1);
            }
            _hedef = -1;
        }

        /// <summary>
        /// Sonradan gelen tek engeli işler: yalnız çevresindeki hücreler değişir, sonuç <see cref="Kur"/> ile aynıdır.
        /// Yol sonraki <see cref="Guncelle"/>'de yeniden hesaplanır.
        /// </summary>
        public void Kapat(ArenaEngeli e)
        {
            float px = e.YariGenislik + DarPay + Hucre, py = (e.KutuMu ? e.YariDerinlik : e.YariGenislik) + DarPay + Hucre;
            int x1 = HaritaX(e.Merkez + new SimVektor2(px, 0f)), y1 = HaritaY(e.Merkez + new SimVektor2(0f, py));
            for (int y = HaritaY(e.Merkez - new SimVektor2(0f, py)); y <= y1; y++)
                for (int x = HaritaX(e.Merkez - new SimVektor2(px, 0f)); x <= x1; x++)
                {
                    float u = e.Uzaklik(new SimVektor2(-_yariEn + (x + 0.5f) * Hucre, -_yariBoy + (y + 0.5f) * Hucre));
                    int c = y * _en + x;
                    if (u < KatiPay) _carpan[c] = 0;
                    else if (u < DarPay && _carpan[c] == 1) _carpan[c] = DarCarpan;
                }
            _hedef = -1;
        }

        public void Guncelle(SimVektor2 oyuncu)
        {
            int gx = HaritaX(oyuncu), gy = HaritaY(oyuncu);
            if (gy * _en + gx == _hedef) return;
            _hedef = gy * _en + gx;
            // Oyuncu ortada kalır; harita kenarında pencere içeride durur.
            _ox = Math.Max(0, Math.Min(_en - _pEn, gx - _pEn / 2));
            _oy = Math.Max(0, Math.Min(_boy - _pBoy, gy - _pBoy / 2));
            for (int y = 0; y < _pBoy; y++) Array.Copy(_carpan, (y + _oy) * _en + _ox, _pencere, y * _pEn, _pEn);
            int hedef = (gy - _oy) * _pEn + gx - _ox;

            int n = _pEn * _pBoy;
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
                    int yeni = _maliyet[c] + (k < 4 ? 10 : 14) * _pencere[y];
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
            // Pencerenin dışındaki böcek önce pencerenin ona en yakın hücresine yürür.
            if (enAz != Erisilmez && !Pencerede(p)) enIyi = c;
            yon = enIyi < 0 ? SimVektor2.Sifir : (Merkez(enIyi) - p).Normalize();
            return enIyi >= 0 && yon.UzunlukKare > 0.5f;
        }

        /// <summary>Oyuncunun bulunduğu alandan bu noktaya yürünebiliyor mu? Pencerenin dışı bilinmez: hayır.</summary>
        public bool Erisilir(SimVektor2 p) => Pencerede(p) && _maliyet[HucreBul(p)] != Erisilmez;

        public bool Pencerede(SimVektor2 p)
        {
            int x = HaritaX(p) - _ox, y = HaritaY(p) - _oy;
            return x >= 0 && y >= 0 && x < _pEn && y < _pBoy;
        }

        private int Komsu(int c, int k)
        {
            int cx = c % _pEn, cy = c / _pEn, x = cx + Dx[k], y = cy + Dy[k];
            if (x < 0 || y < 0 || x >= _pEn || y >= _pBoy) return -1;
            int h = y * _pEn + x;
            if (_pencere[h] == 0) return -1;
            // Çapraz adım katı köşeyi kesmez.
            if (k >= 4 && (_pencere[cy * _pEn + x] == 0 || _pencere[y * _pEn + cx] == 0)) return -1;
            return h;
        }


        private int HaritaX(SimVektor2 p) => Math.Max(0, Math.Min(_en - 1, (int)((p.X + _yariEn) / Hucre)));
        private int HaritaY(SimVektor2 p) => Math.Max(0, Math.Min(_boy - 1, (int)((p.Y + _yariBoy) / Hucre)));

        private int HucreBul(SimVektor2 p)
        {
            int x = Math.Max(0, Math.Min(_pEn - 1, HaritaX(p) - _ox)), y = Math.Max(0, Math.Min(_pBoy - 1, HaritaY(p) - _oy));
            return y * _pEn + x;
        }

        private SimVektor2 Merkez(int c) => new SimVektor2(-_yariEn + (c % _pEn + _ox + 0.5f) * Hucre, -_yariBoy + (c / _pEn + _oy + 0.5f) * Hucre);
    }
}

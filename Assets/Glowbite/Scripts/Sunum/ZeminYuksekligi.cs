using Glowbite.Simulasyon;
using UnityEngine;

namespace Glowbite.Sunum
{
    /// <summary>
    /// Yalnız sunum: 2B simülasyon noktasının dünyadaki zemin yüksekliği. Simülasyon yükseklik bilmez.
    /// Varsayılan her yerde 0'dır (düz haritalar değişmez); kademeli harita <see cref="KademeliZemin"/> ile rampasını yazar.
    /// </summary>
    public static class ZeminYuksekligi
    {
        private const int EnCokRampa = 6;
        // Rampalar güneyden kuzeye sıralıdır ve üst üste binmez; hepsi aynı eğimdedir.
        private static readonly float[] _altlar = new float[EnCokRampa];
        private static int _rampaAdet;
        private static float _boy, _fark, _yumusak, _taban, _basamakPay;
        private static int _basamak;

        public static bool Duz { get; private set; } = true;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Sifirla() => Duz = true;

        /// <summary>Temas gölgesinin zeminden payı: kademeli haritada karoların pürüzünün üstünde kalır.</summary>
        public static float GolgePayi => Duz ? 0.02f : 0.055f;

        /// <summary>Rampa <paramref name="altZ"/> ile <paramref name="ustZ"/> arasında yükselir; iki ucu <paramref name="yumusak"/> boyunca yuvarlanır.</summary>
        public static void RampaKur(float altZ, float ustZ, float yukseklik, float yumusak, float taban, int basamak, float basamakPay)
        {
            _taban = taban;
            _basamak = basamak;
            _basamakPay = Mathf.Clamp01(basamakPay);
            _altlar[0] = altZ;
            _rampaAdet = 1;
            _boy = ustZ - altZ;
            _fark = yukseklik;
            _yumusak = Mathf.Clamp(yumusak, 0.01f, _boy * 0.5f);
            Duz = false;
        }

        /// <summary>Daha kuzeydeki aynı boyda bir merdiven: zemin her birinde bir basamak daha yükselir.</summary>
        public static void RampaEkle(float altZ)
        {
            if (Duz || _rampaAdet >= EnCokRampa || altZ < _altlar[_rampaAdet - 1] + _boy) return;
            _altlar[_rampaAdet++] = altZ;
        }

        public static float Al(float z)
        {
            if (Duz) return 0f;
            float y = _taban;
            for (int i = 0; i < _rampaAdet && z > _altlar[i] - _yumusak; i++) y += Rampa(z, _altlar[i], _altlar[i] + _boy);
            return y;
        }

        /// <summary>Basamaksız rampa yüksekliği: merdivenden inen boru basamak basamak kırılmaz.</summary>
        public static float RampaAl(float z)
        {
            if (Duz) return 0f;
            float y = _taban;
            for (int i = 0; i < _rampaAdet; i++) y += _fark / _boy * (Mentese(z - _altlar[i]) - Mentese(z - _altlar[i] - _boy));
            return y;
        }

        private static float Rampa(float z, float alt, float ust)
        {
            float egim = _fark / (ust - alt);
            float rampa = egim * (Mentese(z - alt) - Mentese(z - ust));
            if (_basamak > 0 && _basamakPay > 0f && z > alt && z < ust)
            {
                // Taban basamağın üstüne yaklaşır: rampa ile basamak arasındaki pay, her basamağın iki ucunda sıfırdır.
                float adim = (ust - alt) / _basamak, u = (z - alt) / adim;
                float k = Mathf.Floor(u), f = u - k;
                float basamak = _fark / _basamak * (k + Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.2f, 0.7f, f)));
                rampa = Mathf.Lerp(rampa, basamak, _basamakPay * Mathf.Clamp01(Mathf.Min(z - alt, ust - z) / _yumusak));
            }
            return rampa;
        }

        // Köşesi yuvarlatılmış max(0, d): eğim de sürekli olur, yürüyen gövde sıçramaz.
        private static float Mentese(float d)
        {
            if (d <= -_yumusak) return 0f;
            if (d >= _yumusak) return d;
            float u = d + _yumusak;
            return u * u / (4f * _yumusak);
        }

        private static float MenteseEgimi(float d) => Mathf.Clamp01((d + _yumusak) / (2f * _yumusak));

        public static Vector3 Yer(SimVektor2 v, float ust = 0f) => new Vector3(v.X, Al(v.Y) + ust, v.Y);

        /// <summary>Noktayı bulunduğu yerin zeminine indirir.</summary>
        public static Vector3 Oturt(Vector3 p, float ust = 0f) => new Vector3(p.x, Al(p.z) + ust, p.z);

        /// <summary>Dik duran nesneyi zeminin eğimine yatıran dönüş; düzlükte birimdir.</summary>
        public static Quaternion Egim(float z)
        {
            if (Duz) return Quaternion.identity;
            float egim = 0f;
            for (int i = 0; i < _rampaAdet; i++) egim += _fark / _boy * (MenteseEgimi(z - _altlar[i]) - MenteseEgimi(z - _altlar[i] - _boy));
            return egim > 0.0005f ? Quaternion.AngleAxis(-Mathf.Atan(egim) * Mathf.Rad2Deg, Vector3.right) : Quaternion.identity;
        }
    }
}

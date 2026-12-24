using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Silah zekâları: çekiç ve yay kalabalığa, iğne tehlikeye, Pırpır zırhlıya bakar.
    public sealed partial class DalgaSavasSimulasyonu
    {
        /// <summary>Aynı tehlike düzeyinde hedef değiştirmek için yeni adayın bu kadar daha yakın olması gerekir.</summary>
        public const float IgneHedefDegistirmePayi = 0.75f;

        private int _igneHedefId;
        private float _igneSadakat;
        private int _petHedefId;
        private readonly List<DusmanVarligi> _menzildekiler = new List<DusmanVarligi>(48);

        private void NisanZekasiSifirla()
        {
            _igneHedefId = 0;
            _igneSadakat = 0f;
            _petHedefId = 0;
        }

        /// <summary>
        /// Verilen açıdaki yaya en çok düşman sığdıran yön. Eşitlikte en yakın düşmanı alan yön kazanır.
        /// yakinTemas içindekiler yönden bağımsız vurulur. Öncelikli düşman menzildeyse yay onu kapsar.
        /// </summary>
        private bool KalabalikYonu(float menzil, float aciDerece, float yakinTemas, out SimVektor2 yon, out DusmanVarligi temsil)
        {
            yon = SimVektor2.Ileri;
            temsil = null;
            _menzildekiler.Clear();
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d.Hayatta && !d.Gomulu && SimVektor2.Mesafe(OyuncuKonum, d.Konum) <= menzil && Aydinlik(d)) _menzildekiler.Add(d);
            }
            if (_menzildekiler.Count == 0) return false;

            DusmanVarligi oncelik = OncelikliDusman;
            if (oncelik != null && !_menzildekiler.Contains(oncelik)) oncelik = null;

            float esik = YayEsigi(aciDerece);
            double kenar = Math.Max(0.0, aciDerece * 0.5 - 1.0) * Math.PI / 180.0;
            var en = new YayPuani { Sayi = -1 };
            for (int i = 0; i < _menzildekiler.Count; i++)
            {
                SimVektor2 ara = _menzildekiler[i].Konum - OyuncuKonum;
                SimVektor2 merkez = ara.UzunlukKare > 1e-8f ? ara.Normalize() : OyuncuYon;
                // Düşmanın üstü ve iki kenarı: en kalabalık yay her zaman bir düşmana dayanır.
                for (int k = -1; k <= 1; k++)
                {
                    SimVektor2 aday = k == 0 ? merkez : Dondur(merkez, kenar * k);
                    YayPuani p = YayiPuanla(aday, esik, yakinTemas, oncelik);
                    if (p.DahaIyi(en)) { en = p; yon = aday; }
                }
            }

            // Kenara dayalı yön kazandıysa aynı grubu ortalayan yöne dön.
            SimVektor2 ortalama = SimVektor2.Sifir;
            for (int i = 0; i < _menzildekiler.Count; i++)
            {
                SimVektor2 ara = _menzildekiler[i].Konum - OyuncuKonum;
                if (ara.UzunlukKare > 1e-8f && SimVektor2.Nokta(ara.Normalize(), yon) >= esik) ortalama += ara.Normalize();
            }
            if (ortalama.UzunlukKare > 1e-6f)
            {
                SimVektor2 aday = ortalama.Normalize();
                YayPuani p = YayiPuanla(aday, esik, yakinTemas, oncelik);
                if (p.Sayi >= en.Sayi && p.Oncelikli == en.Oncelikli && p.Toplam > en.Toplam) { en = p; yon = aday; }
            }
            temsil = oncelik ?? en.EnYakin;
            return true;
        }

        private struct YayPuani
        {
            public bool Oncelikli;
            public int Sayi;
            public float EnKisa;
            public float Toplam;
            public DusmanVarligi EnYakin;

            public bool DahaIyi(YayPuani o)
            {
                if (o.Sayi < 0) return true;
                if (Oncelikli != o.Oncelikli) return Oncelikli;
                if (Sayi != o.Sayi) return Sayi > o.Sayi;
                if (Math.Abs(EnKisa - o.EnKisa) > 1e-3f) return EnKisa < o.EnKisa;
                return Toplam > o.Toplam + 1e-4f;
            }
        }

        private YayPuani YayiPuanla(SimVektor2 yon, float esik, float yakinTemas, DusmanVarligi oncelik)
        {
            var p = new YayPuani { EnKisa = float.MaxValue };
            for (int i = 0; i < _menzildekiler.Count; i++)
            {
                DusmanVarligi d = _menzildekiler[i];
                SimVektor2 ara = d.Konum - OyuncuKonum;
                float uzaklik = ara.Uzunluk;
                float nokta = uzaklik > 1e-4f ? SimVektor2.Nokta(ara / uzaklik, yon) : 1f;
                if (nokta < esik && uzaklik > yakinTemas) continue;
                p.Sayi++;
                p.Toplam += nokta;
                if (d == oncelik) p.Oncelikli = true;
                if (uzaklik < p.EnKisa) { p.EnKisa = uzaklik; p.EnYakin = d; }
            }
            return p;
        }

        private static SimVektor2 Dondur(SimVektor2 v, double radyan)
        {
            float c = (float)Math.Cos(radyan), s = (float)Math.Sin(radyan);
            return new SimVektor2(v.X * c - v.Y * s, v.X * s + v.Y * c);
        }

        /// <summary>2: saldırı hazırlığında veya hamlede. 1: yaklaşan Koşucu ve Tüküren. 0: diğerleri.</summary>
        public static int TehlikeDuzeyi(DusmanVarligi d)
        {
            if (d.SaldiriHazirliyor || d.Hucumda) return 2;
            return (d.Tur == DusmanTuru.Kosucu || d.Tur == DusmanTuru.Tukuren) && d.SersemKalan <= 0f ? 1 : 0;
        }

        /// <summary>İğne hedefi: öncelik, sonra tehlike, sonra yakınlık. Eşit adaylar arasında gidip gelmez.</summary>
        private DusmanVarligi IgneHedefi(float menzil)
        {
            DusmanVarligi oncelik = OncelikliDusman;
            if (oncelik != null && SimVektor2.Mesafe(oncelik.Konum, OyuncuKonum) <= menzil && Aydinlik(oncelik)) return IgneKilitle(oncelik);
            // Bağımsız nişanda ateş, fenerin gösterdiği tehdide gider: ışık ile mermi ayrı hedef seçmez.
            if (BagimsizNisan && NisanHedefi != null && SimVektor2.Mesafe(NisanHedefi.Konum, OyuncuKonum) <= menzil && Aydinlik(NisanHedefi)) return IgneKilitle(NisanHedefi);

            DusmanVarligi en = null, eski = null;
            int enDuzey = -1;
            float enMesafe = float.MaxValue;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu) continue;
                float mesafe = SimVektor2.Mesafe(OyuncuKonum, d.Konum);
                if (mesafe > menzil || !Aydinlik(d)) continue;
                if (d.Id == _igneHedefId) eski = d;
                int duzey = TehlikeDuzeyi(d);
                if (duzey < enDuzey || (duzey == enDuzey && mesafe >= enMesafe)) continue;
                en = d; enDuzey = duzey; enMesafe = mesafe;
            }

            if (eski != null && en != eski && enDuzey <= TehlikeDuzeyi(eski) &&
                (_igneSadakat > 0f || enMesafe > SimVektor2.Mesafe(OyuncuKonum, eski.Konum) - IgneHedefDegistirmePayi))
            {
                return eski;
            }
            return en != null ? IgneKilitle(en) : null;
        }

        private DusmanVarligi IgneKilitle(DusmanVarligi d)
        {
            if (d.Id != _igneHedefId) _igneSadakat = Sabitler.HedefSadakatSuresi;
            _igneHedefId = d.Id;
            return d;
        }

        private bool ZirhliHedefMi(DusmanVarligi d) =>
            d.Hayatta && d.Algi != DusmanAlgisi.Uyku && d.Tur == DusmanTuru.Kabuk && d.ZirhKirikKalan <= 0f && SimVektor2.Mesafe(OyuncuKonum, d.Konum) <= PetMenzil;

        /// <summary>Pırpır: öncelik, sonra zırhı sağlam Kabuk (seçtiğini bırakmaz), sonra en yakın.</summary>
        private DusmanVarligi PetHedefi()
        {
            DusmanVarligi oncelik = OncelikliDusman;
            if (oncelik != null && SimVektor2.Mesafe(oncelik.Konum, OyuncuKonum) <= PetMenzil) return oncelik;

            DusmanVarligi zirhli = null;
            float enKisa = float.MaxValue;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!ZirhliHedefMi(d)) continue;
                if (d.Id == _petHedefId) return d;
                float mesafe = SimVektor2.Mesafe(OyuncuKonum, d.Konum);
                if (mesafe < enKisa) { enKisa = mesafe; zirhli = d; }
            }
            _petHedefId = zirhli != null ? zirhli.Id : 0;
            return zirhli ?? EnYakinDusman(PetMenzil);
        }

        // Tam arkası doluysa iki arka çaprazı dener; ikisi de ön zırh yayının dışındadır.
        private bool ArkaNoktaBul(DusmanVarligi kabuk, out SimVektor2 nokta)
        {
            SimVektor2 arka = kabuk.BakinisYon * -1f;
            for (int i = 0; i < ArkaAcilari.Length; i++)
            {
                nokta = kabuk.Konum + Dondur(arka, ArkaAcilari[i] * Math.PI / 180.0) * (kabuk.Yaricap + 0.7f);
                if (NoktaBos(nokta, 0.1f)) return true;
            }
            nokta = default;
            return false;
        }

        private static readonly double[] ArkaAcilari = { 0.0, 45.0, -45.0 };
    }
}

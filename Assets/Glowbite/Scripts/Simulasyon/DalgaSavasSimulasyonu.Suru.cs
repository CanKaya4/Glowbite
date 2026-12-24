using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Akıllı sürü (yalnız Harita.AkilliSuru): yan açıyla çevreleme ve uyarılı yakın hamle.
    // Yakın hamle bu haritada uyarısız temas hasarının yerine geçer. Sayılar kurallar.json "swarm" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public bool AkilliSuru => Harita != null && Harita.AkilliSuru;

        private float _yakinHamleAraligi;

        private static bool YakinHamleYapar(DusmanTuru tur) => tur == DusmanTuru.Bit || tur == DusmanTuru.Kabuk || tur == DusmanTuru.Kazici;

        /// <summary>Uyarısız temas hasarı: akıllı sürüde hamlesi olan böcek yalnız hamlesiyle vurur.</summary>
        private bool TemasHasariVar(DusmanVarligi d) => !AkilliSuru || !(YakinHamleYapar(d.Tur) || d.Tur == DusmanTuru.Kosucu);

        /// <summary>Böceğin değişmeyen şeridi, -1..1: ardışık doğanlar oyuncunun farklı yanlarına düşer.</summary>
        public static float Serit(int id)
        {
            double u = id * 0.6180339887498949;
            return (float)((u - Math.Floor(u)) * 2.0 - 1.0);
        }

        /// <summary>
        /// Uzakta şeridine göre yandan açılır, yaklaştıkça doğrudan döner; hamlesini bekleyen böcek oyuncunun
        /// dibine yığılmak yerine çevresinde dolanır.
        /// </summary>
        private SimVektor2 KusatmaYonu(DusmanVarligi d, SimVektor2 yon, float mesafe)
        {
            if (d.Tur == DusmanTuru.Tokmak || d.Tur == DusmanTuru.Tukuren || d.Tur == DusmanTuru.Anac) return yon;
            if (TurRitmi && d.Tur == DusmanTuru.Kosucu && mesafe < Sabitler.KosucuTutma + Sabitler.KosucuTutmaPayi) return KosucuGezin(d, yon, mesafe);
            float serit = TurRitmi && d.Tur == DusmanTuru.Bit ? GrupSeridi(d.Id) : Serit(d.Id);
            bool bekliyor = d.Tur == DusmanTuru.Kosucu ? d.SaldiriSoguma > 0f : d.YakinSoguma > 0f;
            if (bekliyor && mesafe < Sabitler.SuruBeklemeYaricapi)
            {
                // Çok yakınsa dışarı doğru, sınırdaysa yana.
                float ic = 1f - Math.Max(0f, Math.Min(1f, (mesafe - Sabitler.OyuncuYaricap - d.Yaricap) / Sabitler.SuruBeklemeYaricapi));
                return Dondur(yon, (serit < 0f ? -1f : 1f) * (90f + 70f * ic));
            }
            float u = Math.Max(0f, Math.Min(1f, (mesafe - Sabitler.SuruYakin) / (Sabitler.SuruUzak - Sabitler.SuruYakin)));
            // Şeridin ortasındakiler de az açılır: iki böcek bile aynı çizgide üst üste gelmez.
            float yanal = (serit < 0f ? -1f : 1f) * (0.35f + 0.65f * Math.Abs(serit));
            return Dondur(yon, yanal * (TurRitmi && d.Tur == DusmanTuru.Bit ? Sabitler.BitYanAci : Sabitler.SuruYanAci) * u * u * (3f - 2f * u));
        }

        private static SimVektor2 Dondur(SimVektor2 v, float derece)
        {
            double a = derece * Math.PI / 180.0;
            float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
            return new SimVektor2(v.X * c - v.Y * s, v.X * s + v.Y * c);
        }

        /// <summary>true: böcek gerilmiş durumda, bu adımda yürümez.</summary>
        private bool YakinHamleIlerlet(DusmanVarligi d, float dt, SimVektor2 yon, float mesafe, bool itiliyor, List<DalgaOlayi> olaylar)
        {
            if (!YakinHamleYapar(d.Tur)) return false;
            if (d.YakinHamle)
            {
                d.UyariKalan -= dt;
                if (d.UyariKalan > 0.0001f) return true;
                d.SaldiriHazirliyor = false;
                d.Hucumda = true;
                d.HucumVurdu = false;
                d.HucumGecen = 0f;
                d.HucumBaslangic = d.Konum;
                d.HucumSuresi = Math.Max(0.05f, SimVektor2.Mesafe(d.HucumBaslangic, d.HedefNokta) / Sabitler.YakinHamleHizi);
                d.ItmeKalan = 0f;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YakinHamleBasladi, d.Id, d.HucumBaslangic, d.HedefNokta, d.TemasHasari));
                return true;
            }

            if (d.YakinSoguma > 0f) { d.YakinSoguma -= dt; return false; }
            if (itiliyor || _yakinHamleAraligi > 0f || mesafe > Sabitler.YakinHamleMenzil + d.Yaricap) return false;
            // Kabuk ağır döner: sırtı dönükken hamle yapamaz.
            if (d.Tur == DusmanTuru.Kabuk && SimVektor2.Nokta(d.BakinisYon, yon) < 0.77f) return false;
            if (GerilenBocek() >= Sabitler.YakinHamleEnCok || !HatAcik(d.Konum, OyuncuKonum, d.Yaricap * 0.5f)) return false;

            float boy = HatBoyu(d.Konum, yon, d.Yaricap * 0.9f, Sabitler.YakinHamleUzunluk + d.Yaricap, out _);
            if (boy < 0.4f) return false;
            _yakinHamleAraligi = Sabitler.YakinHamleAraligi;
            d.YakinHamle = true;
            d.SaldiriHazirliyor = true;
            d.UyariSuresi = Sabitler.YakinHamleUyari;
            d.UyariKalan = d.UyariSuresi;
            d.HedefNokta = d.Konum + yon * boy;
            d.BakinisYon = yon;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YakinHamleHazirlandi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
            return true;
        }

        private int GerilenBocek()
        {
            int say = 0;
            for (int i = 0; i < Dusmanlar.Count; i++) if (Dusmanlar[i].Hayatta && Dusmanlar[i].YakinHamle) say++;
            return say;
        }

        // Hat gerilirken kilitlenir: yana adım atan oyuncu vurulmaz. İsabette durur.
        private void YakinHamleKos(DusmanVarligi d, float dt, List<DalgaOlayi> olaylar)
        {
            d.ItmeKalan = 0f;
            d.HucumGecen += dt;
            float t = Math.Min(1f, d.HucumGecen / d.HucumSuresi);
            SimVektor2 onceki = d.Konum;
            d.Konum = EngellerdenCikar(d.HucumBaslangic + (d.HedefNokta - d.HucumBaslangic) * t, d.Yaricap);
            if (ParcayaMesafe(OyuncuKonum, onceki, d.Konum) <= Sabitler.OyuncuYaricap + d.Yaricap * 0.7f)
            {
                d.HucumVurdu = true;
                OyuncuyaHasarVer(d.TemasHasari, onceki, olaylar);
            }
            if (t < 1f && !d.HucumVurdu) return;
            d.Hucumda = false;
            d.YakinHamle = false;
            d.YakinSoguma = Sabitler.YakinHamleSoguma;
            d.ToparlanmaKalan = Sabitler.YakinHamleToparlanma;
        }
    }
}

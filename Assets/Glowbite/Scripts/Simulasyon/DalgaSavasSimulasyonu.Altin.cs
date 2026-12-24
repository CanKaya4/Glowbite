using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Altın Ateşböceği ve zincir sayacı. İkisi de haritaya bağlıdır (SektorHaritasi.AltinBocek / ZincirSayaci);
    // kapalı haritada hiçbir sayı değişmez. Veri: kurallar.json "goldenBug" ve "chain" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        // ---- Altın Ateşböceği ----

        private const uint AltinSabitTohum = 1979339339u;
        // Kendi kimlik aralığı: Bit üçlüleri kimlikten gruplanır, altın araya girip onları kaydırmasın.
        private const int AltinKimlikTabani = 500000;
        private const int AltinYonAdedi = 16;

        /// <summary>Çıkış dalgası ve yeri. Sunum her koşuda değiştirir; aynı tohum aynı koşuyu verir. Derecelide sabittir.</summary>
        public uint AltinTohumu { get; set; } = AltinSabitTohum;
        /// <summary>Bu koşuda altın böceklerden kazanılan Polen; çarpan uygulanmaz.</summary>
        public int AltinPoleni { get; private set; }

        /// <summary>Kalan çıkış dalgaları; 0 = yok veya çıktı.</summary>
        private int _altinDalga1, _altinDalga2;
        private uint _altinRng;
        private int _altinSira;

        private void AltinSifirla()
        {
            AltinPoleni = 0;
            _altinDalga1 = _altinDalga2 = _altinSira = 0;
            _altinRng = DereceliMod || AltinTohumu == 0u ? AltinSabitTohum : AltinTohumu;
            if (Harita == null || !Harita.AltinBocek) return;
            // Yakın tohumlar ilk adımda benzer sayı verir; birkaç tur ayrıştırır.
            for (int i = 0; i < 8; i++) AltinRnd();
            if (SeferVar) { SeferAltinSec(); return; }
            _altinDalga1 = AltinDalgaSec(Sabitler.AltinIlkDalga, Sabitler.AltinIlkSonDalga);
            if (AltinRnd() < Sabitler.AltinIkinciSans) _altinDalga2 = AltinDalgaSec(Sabitler.AltinIkinciDalga, Sabitler.AltinIkinciSonDalga);
        }

        private int AltinDalgaSec(int ilk, int son) => Math.Min(son, ilk + (int)(AltinRnd() * (son - ilk + 1)));

        // Sıra gelince dalganın başındaki sessiz aralıkta belirir. Kuşatma ve boss dalgası kendi gerilimini korur.
        private void AltinDogusu(List<DalgaOlayi> olaylar)
        {
            if (Harita == null || !Harita.AltinBocek || DalgaNo != _altinDalga1 && DalgaNo != _altinDalga2) return;
            if (BossDalgasiMi(DalgaNo) || SektorAkisiVar && DalgaNo == Harita.KusatmaDalgasi || !AltinZamani) return;
            if (!AltinYeriBul(out SimVektor2 yer)) return;
            if (DalgaNo == _altinDalga1) _altinDalga1 = 0;
            else _altinDalga2 = 0;

            var d = new DusmanVarligi
            {
                Id = AltinKimlikTabani + ++_altinSira, Tur = DusmanTuru.AltinBocek, Konum = yer, Hayatta = true,
                Can = Sabitler.AltinCan, MaxCan = Sabitler.AltinCan, Hiz = Sabitler.AltinHiz, Yaricap = Sabitler.AltinYaricap,
                OmurKalan = Sabitler.AltinOmur, BakinisYon = (yer - OyuncuKonum).Normalize()
            };
            Dusmanlar.Add(d);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AltinBelirdi, d.Id, OyuncuKonum, d.Konum, (int)(Sabitler.AltinOmur * 1000f)));
        }

        // Oyuncunun görebileceği açık bir nokta; bulunmazsa sonraki adımda yine denenir.
        private bool AltinYeriBul(out SimVektor2 yer)
        {
            for (int i = 0; i < 12; i++)
            {
                double a = AltinRnd() * Math.PI * 2.0;
                float r = Sabitler.AltinDogusYakin + (Sabitler.AltinDogusUzak - Sabitler.AltinDogusYakin) * AltinRnd();
                yer = OyuncuKonum + new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * r;
                if (AltinGecebilir(yer) && HatAcik(OyuncuKonum, yer, 0.1f)) return true;
            }
            yer = OyuncuKonum;
            return false;
        }

        private bool AltinGecebilir(SimVektor2 p) =>
            NoktaBos(p, Sabitler.AltinYaricap + 0.05f) && (BolgeAcik || p.Y < Sabitler.BolgeSinirY - Sabitler.AltinYaricap);

        /// <summary>Hasar vermez, dalgayı bekletmez. Süre her durumda işler; sersem veya köklü altın yalnız yerinde kalır.</summary>
        private void AltinIlerlet(DusmanVarligi d, float dt, bool itiliyor, List<DalgaOlayi> olaylar)
        {
            d.OmurKalan -= dt;
            if (d.OmurKalan <= 0f)
            {
                d.Hayatta = false;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AltinKacti, d.Id, OyuncuKonum, d.Konum, 0));
                return;
            }
            float mesafe = SimVektor2.Mesafe(d.Konum, OyuncuKonum);
            if (mesafe <= Sabitler.OyuncuYaricap + d.Yaricap)
            {
                AltinYakala(d, OyuncuKonum, olaylar);
                return;
            }
            bool tutuldu = d.SersemKalan > 0f || d.KokKalan > 0f;
            if (d.SersemKalan > 0f) d.SersemKalan -= dt;
            if (d.KokKalan > 0f) d.KokKalan -= dt;
            if (tutuldu || itiliyor) return;

            bool kaciyor = mesafe < Sabitler.AltinKacma;
            d.KararKalan -= dt;
            if (d.KararKalan <= 0f)
            {
                d.KararKalan = 0.1f;
                d.HedefNokta = AltinYonu(d, kaciyor);
            }
            d.BakinisYon = YoneDon(d.BakinisYon, d.HedefNokta, 620f * dt);
            float hiz = d.Hiz * (kaciyor ? 1f : 0.3f) * YavaslatmaCarpani(d);
            d.Konum = EngellerdenCikar(d.Konum + d.BakinisYon * (hiz * dt), d.Yaricap);
        }

        // Kaçarken oyuncudan en çok uzaklaştıran açık yönü seçer; çıkmazda yanından sıyrılır. Uzaktayken ağır ağır döner.
        private SimVektor2 AltinYonu(DusmanVarligi d, bool kaciyor)
        {
            SimVektor2 enIyi = d.BakinisYon.UzunlukKare > 0.5f ? d.BakinisYon : SimVektor2.Ileri;
            SimVektor2 gezinti = Dondur(enIyi, 9f);
            float enPuan = float.MinValue;
            for (int i = 0; i < AltinYonAdedi; i++)
            {
                double a = i * Math.PI * 2.0 / AltinYonAdedi;
                var yon = new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a));
                if (!AltinGecebilir(d.Konum + yon * 0.6f)) continue;
                SimVektor2 uzak = d.Konum + yon * 2f;
                float puan = kaciyor
                    ? SimVektor2.Mesafe(uzak, OyuncuKonum) + 0.4f * SimVektor2.Nokta(yon, d.BakinisYon)
                    : 2f * SimVektor2.Nokta(yon, gezinti);
                if (!AltinGecebilir(uzak)) puan -= 1.6f;
                if (puan > enPuan) { enPuan = puan; enIyi = yon; }
            }
            return enIyi;
        }

        private void AltinYakala(DusmanVarligi d, SimVektor2 kaynak, List<DalgaOlayi> olaylar)
        {
            d.Can = 0;
            d.Hayatta = false;
            AltinPoleni += Sabitler.AltinPolen;
            for (int i = 0; i < Sabitler.AltinXp; i++)
            {
                double a = i * Math.PI * 2.0 / Sabitler.AltinXp;
                SimVektor2 yer = EngellerdenCikar(d.Konum + new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * 1.1f, 0.2f);
                Kristaller.Add(new XpKristali { Id = _sonrakiKristalId++, Konum = yer, Deger = 1, Miknatisli = true });
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AltinYakalandi, d.Id, kaynak, d.Konum, Sabitler.AltinPolen, true));
        }

        private float AltinRnd()
        {
            _altinRng ^= _altinRng << 13;
            _altinRng ^= _altinRng >> 17;
            _altinRng ^= _altinRng << 5;
            return (_altinRng & 0xFFFF) / 65536f;
        }

        // ---- Zincir ----

        /// <summary>Süren zincirdeki ölüm sayısı; zincir yoksa 0.</summary>
        public int ZincirSayisi { get; private set; }
        public float ZincirKalan { get; private set; }
        /// <summary>Zincir ekranda: en az üç art arda ölüm veya kasayla çoklu ölüm.</summary>
        public bool ZincirGorunur { get; private set; }

        /// <summary>Kombo akışı: zincir eşiğin üstünde sürdükçe saldırı ve yürüyüş hızlanır; zincir kopunca biter.</summary>
        public bool AkisSuruyor => Harita != null && Harita.KomboAkisi && ZincirSayisi >= Sabitler.AkisEsigi;
        /// <summary>Kartların saldırı hızı ile kombo akışının çarpımı; ana silahın soğuması buna bölünür.</summary>
        public float SaldiriTemposu => SaldiriHizCarpani * (AkisSuruyor ? 1f + Sabitler.AkisSaldiri : 1f);

        private void ZincirSifirla()
        {
            ZincirSayisi = 0;
            ZincirKalan = 0f;
            ZincirGorunur = false;
        }

        private void ZincirIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (ZincirKalan <= 0f) return;
            ZincirKalan -= dt;
            if (ZincirKalan > 0f) return;
            int son = ZincirSayisi;
            bool gorunur = ZincirGorunur;
            ZincirSifirla();
            if (gorunur) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.ZincirBitti, 0, OyuncuKonum, OyuncuKonum, son));
        }

        // Anaç yavrusu süreyi tazeler ama saymaz: bedava yavruyla zincir ödülü biriktirilemez.
        private void ZincirOlumu(DusmanVarligi d, List<DalgaOlayi> olaylar)
        {
            if (Harita == null || !Harita.ZincirSayaci) return;
            if (d.AnaId != 0)
            {
                if (ZincirSayisi > 0) ZincirKalan = Sabitler.ZincirSuresi;
                return;
            }
            ZincirKalan = Sabitler.ZincirSuresi;
            ZincirSayisi++;
            if (ZincirGorunur || ZincirSayisi >= Sabitler.ZincirEsigi) ZincirGoster(d.Konum, olaylar);
            if (ZincirSayisi % Sabitler.ZincirOdulAraligi != 0) return;
            Kristaller.Add(new XpKristali { Id = _sonrakiKristalId++, Konum = d.Konum, Deger = Sabitler.ZincirOdulXp, Miknatisli = true });
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.ZincirOdulu, 0, OyuncuKonum, d.Konum, Sabitler.ZincirOdulXp));
        }

        private void ZincirGoster(SimVektor2 yer, List<DalgaOlayi> olaylar)
        {
            ZincirGorunur = true;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.ZincirArtti, 0, OyuncuKonum, yer, ZincirSayisi));
        }
    }
}

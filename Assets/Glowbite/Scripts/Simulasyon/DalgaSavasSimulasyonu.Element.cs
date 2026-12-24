using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Kış İzi: işaretli düşmanın öldüğü yerde kalan yavaşlatma alanı.</summary>
    public sealed class KisIzi
    {
        public SimVektor2 Konum;
        public float Kalan;
    }

    // Element yolu: Z1 Soğuk Mühür, Z2 Kıvılcım, Z3 İletken, Z4 Kış İzi, Z5 Dolu, Kırağı.
    // Sayılar kurallar.json "element" (test kilitler). Ek hasarlar işaret koymaz, kendini tetiklemez.
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const float IsaretSuresi = 2f;
        public const float IsaretYavaslatma = 0.15f;
        public const float KivilcimAraligi = 2f;
        public const int KivilcimHasari = 10;
        public const float IletkenYaricapi = 2.5f;
        public const int IletkenHasari = 8;
        public const float KisIziSuresi = 1f;
        public const float KisIziYavaslatma = 0.2f;
        public const float KisIziYaricapi = 1.6f;
        public const int DoluHerKac = 4;
        public const int DoluHasari = 16;
        public const float DoluYaricapi = 1.8f;
        public const int KiragiHerKac = 3;
        public const int KiragiHasari = 18;
        public const float KiragiYaricapi = 1.8f;

        public List<KisIzi> KisIzleri { get; } = new List<KisIzi>(8);
        private int _doluSayaci;
        private bool _donguIsaretledi;

        private void ElementSifirla()
        {
            KisIzleri.Clear();
            _doluSayaci = 0;
            _donguIsaretledi = false;
        }

        // Bir savurma beş düşmana değse de tek "uygulama" sayılır.
        private void AnaDonguBaslat() => _donguIsaretledi = false;

        /// <summary>Ana silah isabeti: Emniyet çarpanı, soğuk işaret, hasar ve işarete bağlı alan etkileri.</summary>
        private void AnaIsabet(DusmanVarligi d, int hasar, SimVektor2 kaynak, bool kritik, List<DalgaOlayi> olaylar, float itme = -1f)
        {
            if (!d.Hayatta || d.Gomulu) return;
            bool onceYaniyordu = d.YanmaKalan > 0f;
            bool onceSoguktu = d.IsaretKalan > 0f;
            bool isaretli = KartSecildiMi("Z1");
            if (isaretli && !onceYaniyordu) d.IsaretKalan = IsaretSuresi;
            DusmanaHasarVer(d, PusuluHasar(d, EmniyetliHasar(hasar), _pusuVurus, kaynak, olaylar), kaynak, kritik || _pusuVurus, olaylar, itme);
            if (isaretli && onceYaniyordu && d.TepkimeBekleme <= 0f)
            {
                BuharPatlamasiTetikle(d, olaylar);
            }
            else if (KartSecildiMi("A1") && d.Hayatta)
            {
                YanmaUygula(d, olaylar, true, !isaretli || onceSoguktu);
            }
            if (!isaretli) return;

            if (KartSecildiMi("Z5") && !_donguIsaretledi)
            {
                _donguIsaretledi = true;
                if (++_doluSayaci % DoluHerKac == 0)
                {
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DoluYagdi, d.Id, d.Konum, d.Konum, DoluHasari, true));
                    AlanHasari(d.Konum, DoluYaricapi, DoluHasari, null, olaylar);
                }
            }

            if (KiragiAktif && ++d.KiragiDarbe >= KiragiHerKac)
            {
                d.KiragiDarbe = 0;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KiragiCatladi, d.Id, d.Konum, d.Konum, KiragiHasari, true));
                AlanHasari(d.Konum, KiragiYaricapi, KiragiHasari, null, olaylar);
            }
        }

        private void ElementIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = KisIzleri.Count - 1; i >= 0; i--)
            {
                KisIzleri[i].Kalan -= dt;
                if (KisIzleri[i].Kalan <= 0f) KisIzleri.RemoveAt(i);
            }
            if (!KartSecildiMi("Z1")) return;

            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta) continue;
                if (d.YanmaKalan > 0f && d.TepkimeBekleme <= 0f && !d.Gomulu)
                {
                    for (int k = 0; k < KisIzleri.Count; k++)
                    {
                        if (SimVektor2.Mesafe(d.Konum, KisIzleri[k].Konum) <= KisIziYaricapi)
                        {
                            BuharPatlamasiTetikle(d, olaylar);
                            break;
                        }
                    }
                }
                if (d.KivilcimSoguma > 0f) d.KivilcimSoguma -= dt;
                if (d.IsaretKalan <= 0f) continue;
                d.IsaretKalan -= dt;
                if (d.IsaretKalan <= 0f)
                {
                    d.KiragiDarbe = 0;
                    continue;
                }
                if (d.Gomulu || d.KivilcimSoguma > 0f || !KartSecildiMi("Z2")) continue;

                d.KivilcimSoguma = KivilcimAraligi;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KivilcimCakti, d.Id, d.Konum, d.Konum, KivilcimHasari));
                DusmanaHasarVer(d, KivilcimHasari, d.Konum, false, olaylar, 0f);
                if (!KartSecildiMi("Z3")) continue;
                DusmanVarligi diger = EnYakin(d.Konum, IletkenYaricapi, d);
                if (diger == null) continue;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KivilcimCakti, diger.Id, d.Konum, diger.Konum, IletkenHasari));
                DusmanaHasarVer(diger, IletkenHasari, d.Konum, false, olaylar, 0f);
            }
        }

        private void KisIziBirak(DusmanVarligi d, List<DalgaOlayi> olaylar)
        {
            if (d.IsaretKalan <= 0f || !KartSecildiMi("Z4")) return;
            KisIzleri.Add(new KisIzi { Konum = d.Konum, Kalan = KisIziSuresi });
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KisIziBirakildi, d.Id, d.Konum, d.Konum, (int)(KisIziSuresi * 1000f)));
        }

        /// <summary>Yürüme hızı çarpanı. Aynı anda birden çok yavaşlatmadan en güçlüsü geçerlidir; hamle hızı değişmez.</summary>
        public float YavaslatmaCarpani(DusmanVarligi d)
        {
            if (d.Tur == DusmanTuru.Tokmak) return 1f;
            float yavaslatma = d.IsaretKalan > 0f && !ElitMi(d.Tur) ? IsaretYavaslatma : 0f;
            if (d.TohumYavasKalan > 0f) yavaslatma = Math.Max(yavaslatma, KureYavaslatma);
            if (HatKamastirir(d)) yavaslatma = Math.Max(yavaslatma, Sabitler.HatYavaslatma);
            for (int i = 0; i < KisIzleri.Count; i++)
                if (SimVektor2.Mesafe(d.Konum, KisIzleri[i].Konum) <= KisIziYaricapi) yavaslatma = Math.Max(yavaslatma, KisIziYavaslatma);
            return 1f - yavaslatma;
        }

        /// <summary>Daire içindeki her düşmana aynı hasar; hasar yönü merkezden dışarıdır.</summary>
        private void AlanHasari(SimVektor2 merkez, float yaricap, int hasar, DusmanVarligi haric, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || d == haric || SimVektor2.Mesafe(d.Konum, merkez) - d.Yaricap > yaricap) continue;
                DusmanaHasarVer(d, hasar, merkez, false, olaylar);
            }
        }
    }
}

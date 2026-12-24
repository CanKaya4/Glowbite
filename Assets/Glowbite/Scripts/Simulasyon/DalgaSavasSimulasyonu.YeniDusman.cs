using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Tüküren'in havadaki asit damlası: hedefi atış anında kilitlenir, atan ölse de düşer.</summary>
    public sealed class AsitDamlasi
    {
        public int Id;
        public SimVektor2 Baslangic;
        public SimVektor2 Hedef;
        public float Kalan;
        public float Sure;
    }

    // Tüküren (menzilli asit), Kazıcı (toprak altından) ve Anaç (yavrulayan): Docs/07_Yaratiklar.md.
    public sealed partial class DalgaSavasSimulasyonu
    {
        public List<AsitDamlasi> Damlalar { get; } = new List<AsitDamlasi>(8);
        private int _sonrakiDamlaId = 1;

        /// <summary>true: düşman bu adımda özel davranışta; ortak yürüyüş ve temas hasarı atlanır.</summary>
        private bool OzelDusmanIlerlet(DusmanVarligi d, float dt, SimVektor2 yon, float mesafe, bool itiliyor, List<DalgaOlayi> olaylar)
        {
            switch (d.Tur)
            {
                case DusmanTuru.Tukuren: return TukurenIlerlet(d, dt, yon, mesafe, itiliyor, olaylar);
                case DusmanTuru.Kazici: return KaziciIlerlet(d, dt, yon, mesafe, olaylar);
                case DusmanTuru.Anac: return AnacIlerlet(d, dt, yon, mesafe, olaylar);
                case DusmanTuru.Dikenli: return DikenliIlerlet(d, dt, yon, mesafe, olaylar);
                default: return false;
            }
        }

        // ---- Tüküren ----

        // Hazırlık boyunca hedef noktası oyuncuyu izler; atışta kilitlenir. Kaçış süresi damlanın uçuşudur.
        private bool TukurenIlerlet(DusmanVarligi d, float dt, SimVektor2 yon, float mesafe, bool itiliyor, List<DalgaOlayi> olaylar)
        {
            if (d.SaldiriHazirliyor)
            {
                d.UyariKalan -= dt;
                d.BakinisYon = yon;
                d.HedefNokta = OyuncuKonum;
                if (d.UyariKalan > 0f) return true;

                d.SaldiriHazirliyor = false;
                d.SaldiriSoguma = Sabitler.TukurenSoguma;
                float ucus = Math.Max(MinUyariSuresi, Sabitler.TukurenUcus);
                Damlalar.Add(new AsitDamlasi { Id = _sonrakiDamlaId++, Baslangic = d.Konum, Hedef = d.HedefNokta, Kalan = ucus, Sure = ucus });
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AsitFirlatildi, d.Id, d.Konum, d.HedefNokta, (int)(ucus * 1000f)));
                return true;
            }

            if (d.SaldiriSoguma <= 0f && mesafe <= Sabitler.TukurenMenzil && TehditSirasiUygun(d) && TehlikeUygun(d, Sabitler.TukurenUyari + Sabitler.TukurenUcus))
            {
                d.SaldiriHazirliyor = true;
                d.UyariSuresi = Math.Max(MinUyariSuresi, Sabitler.TukurenUyari);
                d.UyariKalan = d.UyariSuresi;
                d.HedefNokta = OyuncuKonum;
                d.BakinisYon = yon;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.TukurenHazirlandi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
                return true;
            }

            // Menzilli: atış mesafesinde durur, dibine gelinirse teması yine can yakar.
            if (mesafe > Sabitler.TukurenDurMesafe || itiliyor) return false;
            d.BakinisYon = yon;
            // Yanına sokulan oyuncudan geri çekilir; yavaştır, kovalayan yakalar.
            if (TurRitmi && mesafe < Sabitler.TukurenKacmaMesafe) d.Konum = EngellerdenCikar(d.Konum - yon * (d.Hiz * YavaslatmaCarpani(d) * dt), d.Yaricap);
            if (mesafe < Sabitler.OyuncuYaricap + d.Yaricap) DusmanVurdu(d, d.TemasHasari, d.Konum, olaylar);
            return true;
        }

        private void AsitIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Damlalar.Count; i++)
            {
                AsitDamlasi a = Damlalar[i];
                a.Kalan -= dt;
                if (a.Kalan > 0.0001f) continue;
                Damlalar.RemoveAt(i--);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AsitDustu, a.Id, a.Baslangic, a.Hedef, Sabitler.TukurenHasar));
                if (SimVektor2.Mesafe(OyuncuKonum, a.Hedef) <= Sabitler.TukurenDamlaYaricap)
                    TurVurdu(DusmanTuru.Tukuren, Sabitler.TukurenHasar, a.Baslangic, olaylar);
            }
        }

        // ---- Kazıcı ----

        // Gömülüyken vurulamaz ve temas etmez. Halka kilitlenince nokta oyuncuyu izlemez.
        private bool KaziciIlerlet(DusmanVarligi d, float dt, SimVektor2 yon, float mesafe, List<DalgaOlayi> olaylar)
        {
            if (!d.Gomulu) return false;
            d.GomuluSure += dt;

            if (d.SaldiriHazirliyor)
            {
                d.UyariKalan -= dt;
                if (d.UyariKalan <= 0f) KaziciCikar(d, olaylar);
                return true;
            }

            bool yakin = mesafe <= Sabitler.KaziciKilitMesafe;
            // Kaçan oyuncuya yetişemezse olduğu yerden çıkar: dalga gömülü düşmana takılmaz.
            bool sureDoldu = d.GomuluSure >= Sabitler.KaziciEnUzunGomulu;
            if (d.SaldiriSoguma <= 0f && (yakin || sureDoldu) && TehlikeUygun(d, Sabitler.KaziciUyari))
            {
                d.SaldiriHazirliyor = true;
                d.UyariSuresi = Math.Max(MinUyariSuresi, Sabitler.KaziciUyari);
                d.UyariKalan = d.UyariSuresi;
                d.HedefNokta = EngellerdenCikar(yakin ? InanilanKonum(d) : d.Konum, d.Yaricap);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KaziciKilitlendi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
                return true;
            }

            // Toprak altında engel tanımaz.
            if (mesafe > 0.1f)
            {
                d.Konum += yon * Math.Min(mesafe, d.Hiz * dt);
                d.BakinisYon = yon;
            }
            return true;
        }

        // Çıkış tek vuruştur: ardından bekler, bu sürede temas hasarı da yoktur.
        private void KaziciCikar(DusmanVarligi d, List<DalgaOlayi> olaylar)
        {
            d.SaldiriHazirliyor = false;
            d.Gomulu = false;
            d.Konum = d.HedefNokta;
            d.Hiz = (TurRitmi ? Sabitler.KaziciRitimHiz : Sabitler.KaziciHiz) * AktifBolum.HizCarpani;
            d.ToparlanmaKalan = Sabitler.KaziciBekleme;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KaziciCikti, d.Id, d.Konum, d.HedefNokta, Sabitler.KaziciHasar, true));
            if (SimVektor2.Mesafe(OyuncuKonum, d.HedefNokta) <= Sabitler.KaziciHalkaYaricap)
                DusmanVurdu(d, Sabitler.KaziciHasar, d.HedefNokta, olaylar);
        }

        // ---- Anaç ----

        private bool AnacIlerlet(DusmanVarligi d, float dt, SimVektor2 yon, float mesafe, List<DalgaOlayi> olaylar)
        {
            if (d.SaldiriHazirliyor)
            {
                d.UyariKalan -= dt;
                int titresim = Math.Min(Sabitler.AnacTitresim, 1 + (int)((d.UyariSuresi - d.UyariKalan) / (d.UyariSuresi / Sabitler.AnacTitresim)));
                if (d.UyariKalan > 0f && titresim > d.TitresimSayisi)
                {
                    d.TitresimSayisi = titresim;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AnacTitredi, d.Id, d.Konum, d.Konum, titresim));
                }
                if (d.UyariKalan <= 0f) YavruDogur(d, yon, olaylar);
                return true;
            }

            // Sahadaki yavru sınırı: öldürülmeyen Anaç alanı sonsuza dek doldurmaz.
            if (d.SaldiriSoguma > 0f || mesafe > Sabitler.AnacMenzil || YasayanYavru(d.Id) + Sabitler.AnacYavru > Sabitler.AnacEnCokYavru)
                return false;

            d.SaldiriHazirliyor = true;
            d.UyariSuresi = Math.Max(MinUyariSuresi, Sabitler.AnacUyari);
            d.UyariKalan = d.UyariSuresi;
            d.HedefNokta = d.Konum;
            d.TitresimSayisi = 1;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AnacTitredi, d.Id, d.Konum, d.Konum, 1));
            return true;
        }

        private int YasayanYavru(int anaId)
        {
            int say = 0;
            for (int i = 0; i < Dusmanlar.Count; i++) if (Dusmanlar[i].Hayatta && Dusmanlar[i].AnaId == anaId) say++;
            return say;
        }

        // Yavru XP ve Polen getirmez; doğar doğmaz temas etmesin diye kısa süre bekler.
        private void YavruDogur(DusmanVarligi ana, SimVektor2 yon, List<DalgaOlayi> olaylar)
        {
            ana.SaldiriHazirliyor = false;
            ana.SaldiriSoguma = Sabitler.AnacSoguma;
            var yan = new SimVektor2(-yon.Y, yon.X);
            for (int i = 0; i < Sabitler.AnacYavru; i++)
            {
                SimVektor2 yer = ana.Konum + yan * (i % 2 == 0 ? 1.1f : -1.1f) - yon * (0.3f + 0.5f * (i / 2));
                TekDogur(DusmanTuru.Bit, EngellerdenCikar(yer, TurYaricapi(DusmanTuru.Bit) + 0.05f));
                DusmanVarligi yavru = Dusmanlar[Dusmanlar.Count - 1];
                yavru.AnaId = ana.Id;
                yavru.XpDegeri = 0;
                yavru.ToparlanmaKalan = Sabitler.YavruBekleme;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AnacDogurdu, yavru.Id, ana.Konum, yavru.Konum, ana.Id));
            }
            DalgaBaslangicDusmanSayisi += Sabitler.AnacYavru;
        }

        // ---- Adil saldırı aralığı ----

        /// <summary>Yeni alan saldırısı, bekleyen başka bir saldırıyla aynı ana denk gelmesin.</summary>
        private bool TehlikeUygun(DusmanVarligi kim, float varis)
        {
            if (!NoktaTehlikesiUygun(kim, varis)) return false;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d != kim && d.Hayatta && d.Tur == DusmanTuru.Kosucu && d.HucumHazirligi && Math.Abs(d.UyariKalan - varis) < Sabitler.TehlikeAraligi)
                    return false;
            }
            return true;
        }

        /// <summary>Yalnız damla ve Kazıcı/Tüküren/Dikenli hazırlıkları; Koşucu hamlesi bunlara yol verir.</summary>
        private bool NoktaTehlikesiUygun(DusmanVarligi kim, float varis)
        {
            for (int i = 0; i < Damlalar.Count; i++)
                if (Math.Abs(Damlalar[i].Kalan - varis) < Sabitler.TehlikeAraligi) return false;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d == kim || !d.Hayatta || !d.SaldiriHazirliyor || d.YakinHamle) continue;
                if (d.Tur != DusmanTuru.Tukuren && d.Tur != DusmanTuru.Kazici && d.Tur != DusmanTuru.Dikenli) continue;
                float diger = d.Tur == DusmanTuru.Tukuren ? d.UyariKalan + Sabitler.TukurenUcus : d.UyariKalan;
                if (Math.Abs(diger - varis) < Sabitler.TehlikeAraligi) return false;
            }
            return true;
        }
    }
}

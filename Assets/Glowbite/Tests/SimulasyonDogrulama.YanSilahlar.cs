using System;
using System.Collections.Generic;
using System.IO;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Yükseltme Ağacı Adım 2: koşu başı yan silah seçimi ve Dönen Fenerler (F1..F4 + Fener Çemberi).
    public static partial class SimulasyonDogrulama
    {
        private static void YanSilahTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("YanSilahVerisiVeKayitUyumTesti", () => YanSilahVerisiVeKayitUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("YanSilahBaslangicVeTeklifFiltresiTesti", YanSilahBaslangicVeTeklifFiltresiTesti, ref gecen);
            Calistir("DonenFenerTemasVeItmeTesti", DonenFenerTemasVeItmeTesti, ref gecen);
            Calistir("DonenFenerUcuncuVeGenisYorungeTesti", DonenFenerUcuncuVeGenisYorungeTesti, ref gecen);
            Calistir("DonenFenerItenIsikAsitSinerjisiTesti", DonenFenerItenIsikAsitSinerjisiTesti, ref gecen);
            Calistir("FenerCemberiEvrimiTesti", FenerCemberiEvrimiTesti, ref gecen);
        }

        private static void YanSilahVerisiVeKayitUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            var alanlar = new (string ad, float deger)[]
            {
                ("baseCount", DalgaSavasSimulasyonu.FenerTemelAdet),
                ("thirdCount", DalgaSavasSimulasyonu.FenerUcuncuAdet),
                ("baseDamage", DalgaSavasSimulasyonu.FenerTemelHasar),
                ("thirdDamage", DalgaSavasSimulasyonu.FenerUcuncuHasar),
                ("sweepBonusDamage", DalgaSavasSimulasyonu.FenerFirlamaHasarEki),
                ("baseRadius", DalgaSavasSimulasyonu.FenerTemelYaricap),
                ("wideRadiusBonus", DalgaSavasSimulasyonu.FenerGenisYaricapEki),
                ("baseAngularSpeed", DalgaSavasSimulasyonu.FenerTemelAciHizi),
                ("wideSpeedFactor", DalgaSavasSimulasyonu.FenerGenisHizCarpani),
                ("hitRadius", DalgaSavasSimulasyonu.FenerTemasYaricapi),
                ("hitCooldown", DalgaSavasSimulasyonu.FenerHedefBekleme),
                ("sweepHitCooldown", DalgaSavasSimulasyonu.FenerFirlamaBekleme),
                ("basePush", DalgaSavasSimulasyonu.FenerTemelItme),
                ("strongPush", DalgaSavasSimulasyonu.FenerGucluItme),
                ("sweepPeriod", DalgaSavasSimulasyonu.FenerFirlamaPeriyodu),
                ("sweepDuration", DalgaSavasSimulasyonu.FenerFirlamaSuresi),
                ("sweepExtraRadius", DalgaSavasSimulasyonu.FenerFirlamaEkYaricap),
                ("sweepSpeedFactor", DalgaSavasSimulasyonu.FenerFirlamaHizCarpani)
            };
            foreach (var a in alanlar)
            {
                float veri = JsonSayiOku(json, "\"orbitLantern\"\\s*:\\s*\\{[^}]*\"" + a.ad + "\"\\s*:\\s*([0-9.]+)", a.ad);
                Yakin(veri, a.deger, 0.001f, "orbitLantern." + a.ad);
            }

            Dogrula(YanSilahlar.Tumu.Length == 3, "3 yan silah tanimli olmali");
            var kayit = new KaliciKayit();
            Dogrula(kayit.SeciliYanSilah == YanSilahTuru.YayBicagi, "Varsayilan yan silah Yay Bicagi");
            Dogrula(kayit.YanSilahSec(YanSilahTuru.DonenFenerler), "Donen Fenerler secilebilmeli");
            KaliciKayit okunan = KaliciKayit.Oku(kayit.Yaz());
            Dogrula(okunan.SeciliYanSilah == YanSilahTuru.DonenFenerler, "Yan silah secimi kayitta korunmali");

            KaliciKayit eski = KaliciKayit.Oku("50;2;3;1;0;0;0;0;1;0;0;0;0");
            Dogrula(eski.SeciliYanSilah == YanSilahTuru.YayBicagi, "Eski kayit geriye uyumlu olarak Yay Bicagi olmali");
        }

        private static void YanSilahBaslangicVeTeklifFiltresiTesti()
        {
            foreach (YanSilahTuru secili in new[] { YanSilahTuru.YayBicagi, YanSilahTuru.CepKulesi, YanSilahTuru.DonenFenerler })
            {
                string seciliDal = YanSilahlar.Dal(secili);
                string kokKart = YanSilahlar.KokKart(secili);
                var sim = new DalgaSavasSimulasyonu
                {
                    Harita = SektorHaritasi.OrmanSeferi(),
                    BaslangicYanSilahi = secili
                };
                sim.Baslat(SilahTuru.IgneTufegi);
                Dogrula(sim.YanSilahSecimiAktif, "Orman seferinde yan silah secimi aktif olmali");
                Dogrula(sim.KartSecildiMi(kokKart), $"{secili} kok karti {kokKart} aktif baslamali");
                Dogrula(sim.DalSeviyesi(seciliDal) == 1, $"{secili} dal seviyesi 1 olmali (evrime 2 kart kaldi)");
                if (secili == YanSilahTuru.YayBicagi) Dogrula(sim.YayBicagiAktif, "Yay Bicagi aktif baslamali");
                if (secili == YanSilahTuru.DonenFenerler) Dogrula(sim.DonenFenerAktif && sim.DonenFenerAdedi == 2, "Donen Fenerler 2 fenerle aktif baslamali");

                for (int tur = 0; tur < 8; tur++)
                {
                    sim.ZorlaKartTeklifiAc();
                    if (sim.Durum != SavasDurumu.KartSecimi) break;
                    foreach (KartVerisi kart in sim.SunulanKartlar)
                    {
                        if (YanSilahlar.YanSilahDaliMi(kart.Dal))
                        {
                            Dogrula(kart.Dal == seciliDal, $"Secilmeyen yan silah karti ({kart.Id}) teklifte cikmamali ({secili})");
                        }
                    }
                    if (tur == 0 && sim.YenilenebilirMi)
                    {
                        sim.KartlariYenile();
                        foreach (KartVerisi kart in sim.SunulanKartlar)
                        {
                            if (YanSilahlar.YanSilahDaliMi(kart.Dal))
                                Dogrula(kart.Dal == seciliDal, $"Yenilemede de secilmeyen yan silah ({kart.Id}) cikmamali");
                        }
                    }
                    sim.KartSec(sim.SunulanKartlar[0].Id);
                }
            }

            // CamSera / FideTezgahi eski teklif havuzunda F kartları çıkmaz, yan silah otomatik başlamaz.
            var cam = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.FideTezgahi() };
            cam.Baslat(SilahTuru.KokCekici);
            Dogrula(!cam.YanSilahSecimiAktif && !cam.YayBicagiAktif && !cam.DonenFenerAktif, "CamSera yan silah secimi kapali");
            for (int tur = 0; tur < 12; tur++)
            {
                cam.ZorlaKartTeklifiAc();
                if (cam.Durum != SavasDurumu.KartSecimi) break;
                Dogrula(!cam.SunulanKartlar.Exists(k => k.Dal == "F"), "CamSera tekliflerinde F karti cikmamali");
                cam.KartSec(cam.SunulanKartlar[0].Id);
            }
        }

        private static void DonenFenerTemasVeItmeTesti()
        {
            var sim = new DalgaSavasSimulasyonu { SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Sec(sim, "F1");
            Dogrula(sim.DonenFenerAktif && sim.DonenFenerAdedi == 2, "F1 ile 2 fener aktif olmali");
            Yakin(sim.DonenFenerYaricapi, DalgaSavasSimulasyonu.FenerTemelYaricap, 0.001f, "Temel yorunge yaricapi");

            var s = Sahne(sim, (DusmanTuru.Bit, DalgaSavasSimulasyonu.FenerTemelYaricap, 0f));
            s[0].Hiz = 1f;
            float basMesafe = SimVektor2.Mesafe(sim.OyuncuKonum, s[0].Konum);
            var olaylar = new List<DalgaOlayi>();
            bool vurdu = false;
            for (int i = 0; i < 60 && !vurdu; i++)
            {
                Ilerlet(sim, s, olaylar, 0.02f);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.DonenFenerVurdu && o.HedefId == s[0].Id && o.Deger == DalgaSavasSimulasyonu.FenerTemelHasar))
                    vurdu = true;
            }
            Dogrula(vurdu, "Donen fener yorungedeki bocege 16 hasar vurmalidir");
            Dogrula(s[0].ItmeKalan > 0f || SimVektor2.Mesafe(sim.OyuncuKonum, s[0].Konum) > basMesafe, "Hafif itme uygulamali");
        }

        private static void DonenFenerUcuncuVeGenisYorungeTesti()
        {
            var sim = new DalgaSavasSimulasyonu { SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Sec(sim, "F1");
            float temelHiz = sim.DonenFenerAciHizi;
            float temelR = sim.DonenFenerYaricapi;

            Sec(sim, "F2", "F3");
            Dogrula(sim.DonenFenerAdedi == 3, "F2 ucuncu feneri eklemeli");
            Yakin(sim.DonenFenerYaricapi, temelR + DalgaSavasSimulasyonu.FenerGenisYaricapEki, 0.001f, "F3 yaricapi +0,7 m artirmali");
            Yakin(sim.DonenFenerAciHizi, temelHiz * DalgaSavasSimulasyonu.FenerGenisHizCarpani, 0.001f, "F3 hizi %35 artirmali");

            var s = Sahne(sim, (DusmanTuru.Bit, sim.DonenFenerYaricapi, 0f));
            var olaylar = new List<DalgaOlayi>();
            bool vurdu = false;
            for (int i = 0; i < 80 && !vurdu; i++)
            {
                Ilerlet(sim, s, olaylar, 0.02f);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.DonenFenerVurdu && o.Deger == DalgaSavasSimulasyonu.FenerUcuncuHasar))
                    vurdu = true;
            }
            Dogrula(vurdu, "F2 ile her fener 20 hasar vurmalidir");
        }

        private static void DonenFenerItenIsikAsitSinerjisiTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            AsitBirikintisi asit = h.Asitler[2];
            SimVektor2 hedefYer = asit.Konum + new SimVektor2(-asit.Yaricap - 0.35f, 0f);
            SimVektor2 oyuncuYer = hedefYer + new SimVektor2(-DalgaSavasSimulasyonu.FenerTemelYaricap, 0f);
            h.Baslangic = oyuncuYer;
            h.Suruler = Array.Empty<SuruTanimi>();
            h.Gezginler = Array.Empty<float[]>();
            h.Calilar = Array.Empty<SimVektor2>();

            var sim = new DalgaSavasSimulasyonu { Harita = h, BaslangicYanSilahi = YanSilahTuru.DonenFenerler, SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Sec(sim, "F4");

            var hedef = new DusmanVarligi
            {
                Id = 9001, Tur = DusmanTuru.Bit, Konum = hedefYer,
                Hayatta = true, Can = 200, MaxCan = 200, Hiz = 0.2f, Yaricap = 0.34f, BakinisYon = SimVektor2.Sifir
            };
            sim.Dusmanlar.Clear();
            sim.Dusmanlar.Add(hedef);

            var olaylar = new List<DalgaOlayi>();
            bool sicradi = false, vurdu = false;
            for (int i = 0; i < 120 && !sicradi; i++)
            {
                olaylar.Clear();
                sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.DonenFenerVurdu && o.Kritik)) vurdu = true;
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.AsitSicradi)) sicradi = true;
            }
            Dogrula(vurdu, "F4 Iten Isik kritik/guclu itme vurmali");
            Dogrula(sicradi, "F4 ile aside itilen bocekte AsitSicradi sinerjisi tetiklenmeli");
        }

        private static void FenerCemberiEvrimiTesti()
        {
            var sim = new DalgaSavasSimulasyonu { SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Sec(sim, "F1", "F2");
            Dogrula(!sim.FenerCemberiAktif && sim.EvrimIpucu("F3") == "Fener Çemberi açılır", "F3 ile Fener Cemberi acilacagini gostermeli");
            Sec(sim, "F3");
            Dogrula(sim.FenerCemberiAktif && sim.AnaDal == "F", "3 fener karti Fener Cemberi evrimini acmali");

            float uzakMesafe = sim.DonenFenerYaricapi + DalgaSavasSimulasyonu.FenerFirlamaEkYaricap - 0.1f;
            var s = Sahne(sim, (DusmanTuru.Bit, uzakMesafe, 0f));
            var olaylar = new List<DalgaOlayi>();
            bool firladi = false, uzakVuruldu = false;
            for (int i = 0; i < 120; i++)
            {
                Ilerlet(sim, s, olaylar, 0.02f);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.FenerCemberiFirladi)) firladi = true;
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.DonenFenerVurdu && o.HedefId == s[0].Id && o.Kritik)) uzakVuruldu = true;
            }
            Dogrula(firladi, "Fener Cemberi disari firlama olayi uretmeli");
            Dogrula(uzakVuruldu, "Firlayan fenerler uzak suruyu supurmeli");
            Yakin(sim.DonenFenerAnlikYaricap, sim.DonenFenerYaricapi, 0.01f, "Firlama bitince yorungeye donmeli");
        }
    }
}

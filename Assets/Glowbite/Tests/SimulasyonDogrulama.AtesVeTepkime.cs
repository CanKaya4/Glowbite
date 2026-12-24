using System;
using System.Collections.Generic;
using System.IO;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Yükseltme Ağacı Adım 3: Ateş Yolu (A1..A3 + Ateş Çemberi), 2 Tepkime (Buhar Patlaması, Buz Kırığı)
    // ve 2 Yeni Birleşim (Şimşek Kulesi: EZ, Kor Halkası: FA).
    public static partial class SimulasyonDogrulama
    {
        private static void AtesVeTepkimeTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("AtesTepkimeBirlesimVerisiUyumTesti", () => AtesTepkimeBirlesimVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("AtesYoluTeklifVeCamSeraKorumaTesti", AtesYoluTeklifVeCamSeraKorumaTesti, ref gecen);
            Calistir("KorUcYanmaVeSicrayanKorTesti", KorUcYanmaVeSicrayanKorTesti, ref gecen);
            Calistir("HarlamaVeAtesCemberiEvrimiTesti", HarlamaVeAtesCemberiEvrimiTesti, ref gecen);
            Calistir("BuharPatlamasiTepkimesiTesti", BuharPatlamasiTepkimesiTesti, ref gecen);
            Calistir("BuzKirigiTepkimesiTesti", BuzKirigiTepkimesiTesti, ref gecen);
            Calistir("SimsekKulesiBirlesimiTesti", SimsekKulesiBirlesimiTesti, ref gecen);
            Calistir("KorHalkasiBirlesimiTesti", KorHalkasiBirlesimiTesti, ref gecen);
        }

        private static void AtesTepkimeBirlesimVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);

            var alanlar = new (string blok, string ad, float deger)[]
            {
                ("fire", "burnSeconds", DalgaSavasSimulasyonu.YanmaSuresi),
                ("fire", "burnInterval", DalgaSavasSimulasyonu.YanmaAraligi),
                ("fire", "burnDamage", DalgaSavasSimulasyonu.YanmaHasari),
                ("fire", "spreadCount", DalgaSavasSimulasyonu.SicrayanKorAdedi),
                ("fire", "spreadRadius", DalgaSavasSimulasyonu.SicrayanKorYaricapi),
                ("fire", "flareStacks", DalgaSavasSimulasyonu.HarlamaYuku),
                ("fire", "flareDamage", DalgaSavasSimulasyonu.HarlamaHasari),
                ("fire", "flareRadius", DalgaSavasSimulasyonu.HarlamaYaricapi),
                ("fire", "ringPeriod", DalgaSavasSimulasyonu.AtesCemberiPeriyodu),
                ("fire", "ringRadius", DalgaSavasSimulasyonu.AtesCemberiYaricapi),
                ("fire", "ringDamage", DalgaSavasSimulasyonu.AtesCemberiHasari),
                ("reactions", "cooldown", DalgaSavasSimulasyonu.TepkimeBeklemeSuresi),
                ("reactions", "steamDamage", DalgaSavasSimulasyonu.BuharHasari),
                ("reactions", "steamRadius", DalgaSavasSimulasyonu.BuharYaricapi),
                ("reactions", "shatterDamage", DalgaSavasSimulasyonu.BuzKirigiHasari),
                ("reactions", "shatterRadius", DalgaSavasSimulasyonu.BuzKirigiYaricapi),
                ("reactions", "shatterShards", DalgaSavasSimulasyonu.BuzKirigiAdedi),
                ("fusions", "lightningTurretJumps", DalgaSavasSimulasyonu.SimsekKuleSicramaAdedi),
                ("fusions", "lightningTurretRadius", DalgaSavasSimulasyonu.SimsekKuleSicramaYaricapi),
                ("fusions", "lightningTurretDamage", DalgaSavasSimulasyonu.SimsekKuleSicramaHasari),
                ("fusions", "emberTrailInterval", DalgaSavasSimulasyonu.KorIziAraligi),
                ("fusions", "emberTrailSeconds", DalgaSavasSimulasyonu.KorIziSuresi),
                ("fusions", "emberTrailRadius", DalgaSavasSimulasyonu.KorIziYaricapi),
                ("fusions", "emberTrailDamage", DalgaSavasSimulasyonu.KorIziHasari),
                ("fusions", "emberTrailCooldown", DalgaSavasSimulasyonu.KorIziVurusBekleme),
                ("fusions", "emberTrailMaxNodes", DalgaSavasSimulasyonu.KorIziTavan)
            };
            foreach (var a in alanlar)
            {
                float veri = JsonSayiOku(json, "\"" + a.blok + "\"\\s*:\\s*\\{[^}]*\"" + a.ad + "\"\\s*:\\s*([0-9.]+)", a.blok + "." + a.ad);
                Yakin(veri, a.deger, 0.001f, a.blok + "." + a.ad);
            }
        }

        private static void AtesYoluTeklifVeCamSeraKorumaTesti()
        {
            // CamSera / FideTezgahi eski teklif havuzunda A kartları çıkmaz.
            var cam = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.FideTezgahi() };
            cam.Baslat(SilahTuru.KokCekici);
            for (int tur = 0; tur < 12; tur++)
            {
                cam.ZorlaKartTeklifiAc();
                if (cam.Durum != SavasDurumu.KartSecimi) break;
                Dogrula(!cam.SunulanKartlar.Exists(k => k.Dal == "A"), "CamSera tekliflerinde Ates karti cikmamali");
                cam.KartSec(cam.SunulanKartlar[0].Id);
            }

            // OrmanGecidi_Savas teklif havuzunda A kartları yasaldır.
            var orman = new DalgaSavasSimulasyonu { Harita = SektorHaritasi.OrmanSeferi(), BaslangicYanSilahi = YanSilahTuru.YayBicagi };
            orman.Baslat(SilahTuru.IgneTufegi);
            bool atesGoruldu = false;
            for (int tur = 0; tur < 15 && !atesGoruldu; tur++)
            {
                orman.ZorlaKartTeklifiAc();
                if (orman.Durum != SavasDurumu.KartSecimi) break;
                if (orman.SunulanKartlar.Exists(k => k.Dal == "A")) atesGoruldu = true;
                orman.KartSec(orman.SunulanKartlar[0].Id);
            }
            Dogrula(atesGoruldu, "OrmanGecidi teklif havuzunda Ates karti cikabilmeli");
        }

        private static void KorUcYanmaVeSicrayanKorTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "A1");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 3f));
            List<DalgaOlayi> ilk = OlayaKadar(sim, s, DalgaOlayTuru.AtesEdildi);
            Dogrula(s[0].YanmaKalan > 2.5f, "Kor Uc 3 sn yanma vermeli");

            sim.SaldiriKapali = true;
            List<DalgaOlayi> yanma = Sure(sim, s, 1.2f);
            Dogrula(Say(yanma, DalgaOlayTuru.YanmaHasari) >= 2, "Yanma periyodik hasar vermeli: " + Say(yanma, DalgaOlayTuru.YanmaHasari));
            Dogrula(Hasarlar(yanma, s[0]).Contains(DalgaSavasSimulasyonu.YanmaHasari), "Yanma 6 hasar vurmali");

            // Sıçrayan Kor (A2): yanarken ölen düşman 2 komşusuna geçirir.
            var s2 = Sahne(sim, (DusmanTuru.Bit, 0f, 2f), (DusmanTuru.Bit, -1f, 2.5f), (DusmanTuru.Bit, 1f, 2.5f), (DusmanTuru.Bit, 0f, 7f));
            Sec(sim, "A2");
            s2[0].YanmaKalan = 2f;
            s2[0].Can = 1;
            sim.SaldiriKapali = false;
            List<DalgaOlayi> olum = OlayaKadar(sim, s2, DalgaOlayTuru.KorSicradi);
            Dogrula(Say(olum, DalgaOlayTuru.KorSicradi) == 2, "Sicrayan Kor 2 komsuya gecmeli: " + Say(olum, DalgaOlayTuru.KorSicradi));
            Dogrula(s2[1].YanmaKalan > 0f && s2[2].YanmaKalan > 0f, "Iki yakin komsu yanmali");
            Dogrula(s2[3].YanmaKalan <= 0f, "Uzak dusman yanmamali");
        }

        private static void HarlamaVeAtesCemberiEvrimiTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "A1", "A3");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 2.5f), (DusmanTuru.Bit, 1.1f, 2.8f));
            var hepsi = new List<DalgaOlayi>();
            for (int atis = 0; atis < 3; atis++)
                hepsi.AddRange(OlayaKadar(sim, s, DalgaOlayTuru.AtesEdildi));
            Dogrula(Say(hepsi, DalgaOlayTuru.HarlamaPatladi) >= 1, "3. yanma birikince Harlama patlamali");
            Dogrula(Hasarlar(hepsi, s[1]).Contains(DalgaSavasSimulasyonu.HarlamaHasari), "Harlama cevreye 28 hasar vermeli");

            // Ateş Çemberi evrimi (3 Ateş kartıyla açılır).
            var evrim = SilahliKosu(SilahTuru.IgneTufegi, "A1", "A2");
            evrim.SaldiriKapali = true;
            Dogrula(!evrim.AtesCemberiAktif && evrim.EvrimIpucu("A3") == "Ateş Çemberi açılır", "A3 ipucu Ates Cemberi acilir olmali");
            Sec(evrim, "A3");
            Dogrula(evrim.AtesCemberiAktif && evrim.AnaDal == "A", "3 Ates karti Ates Cemberi acmali");
            var cevre = Sahne(evrim, (DusmanTuru.Bit, 0f, 2.4f), (DusmanTuru.Bit, 2.2f, 0f));
            List<DalgaOlayi> halka = OlayaKadar(evrim, cevre, DalgaOlayTuru.AtesCemberiYayildi);
            Dogrula(halka.Exists(o => o.Tur == DalgaOlayTuru.AtesCemberiYayildi && o.HedefId >= 2), "Ates Cemberi yakindaki suruyu vurmali");
            Dogrula(cevre[0].YanmaKalan > 0f && cevre[1].YanmaKalan > 0f, "Ates Cemberi suruyu yakmali");
        }

        private static void BuharPatlamasiTepkimesiTesti()
        {
            var sim = SilahliKosu(SilahTuru.IgneTufegi, "Z1");
            var s = Sahne(sim, (DusmanTuru.Kosucu, 0f, 3f), (DusmanTuru.Bit, 1.3f, 3.2f));
            // Koşucu yanarken uyarı veriyor olsun: Buhar Patlaması uyarı süresini bozmamalı.
            s[0].YanmaKalan = 2.5f;
            s[0].SaldiriHazirliyor = true;
            s[0].UyariSuresi = 0.85f;
            s[0].UyariKalan = 0.85f;

            List<DalgaOlayi> adim = OlayaKadar(sim, s, DalgaOlayTuru.BuharPatlamasi);
            Dogrula(Say(adim, DalgaOlayTuru.BuharPatlamasi) == 1, "Yanan dusmana soguk degince Buhar Patlamasi tetiklenmeli");
            Dogrula(Hasarlar(adim, s[1]).Contains(DalgaSavasSimulasyonu.BuharHasari), "Buhar Patlamasi cevreye 34 alan hasari vermeli");
            Dogrula(s[0].YanmaKalan <= 0f && s[0].IsaretKalan <= 0f, "Buhar Patlamasi yanma ve sogugu tuketmeli");
            Dogrula(s[0].SaldiriHazirliyor && s[0].UyariSuresi >= DalgaSavasSimulasyonu.MinUyariSuresi, "Buhar Patlamasi dusman uyarisini bozmamali");
        }

        private static void BuzKirigiTepkimesiTesti()
        {
            // 1. Sınıf: Fener Tüfeği -> Fener Parlaması
            var tufek = SilahliKosu(SilahTuru.IgneTufegi, "Z1");
            tufek.SaldiriKapali = true;
            var s1 = Sahne(tufek, (DusmanTuru.Bit, 0f, 2.5f), (DusmanTuru.Bit, 1.2f, 2.8f), (DusmanTuru.Bit, -1.2f, 2.8f));
            s1[0].IsaretKalan = 2f;
            Dogrula(tufek.SkilKullan(), "Fener Parlamasi kullanilabilmeli");
            List<DalgaOlayi> k1 = OlayaKadar(tufek, s1, DalgaOlayTuru.BuzKirigi);
            Dogrula(Say(k1, DalgaOlayTuru.BuzKirigi) >= 2, "Buz Kirigi yakindaki dusmanlara kiymik yollamali");
            Dogrula(Hasarlar(k1, s1[1]).Contains(DalgaSavasSimulasyonu.BuzKirigiHasari), "Kiymik 24 hasar vermeli");

            // 2. Sınıf: Kök Sopası -> Kök Sarsıntısı
            var sopa = SilahliKosu(SilahTuru.KokCekici, "Z1");
            sopa.SaldiriKapali = true;
            var s2 = Sahne(sopa, (DusmanTuru.Bit, 0f, 2.2f), (DusmanTuru.Bit, 1.4f, 2.4f));
            s2[0].IsaretKalan = 2f;
            Dogrula(sopa.SkilKullan(), "Kok Sarsintisi kullanilabilmeli");
            List<DalgaOlayi> k2 = OlayaKadar(sopa, s2, DalgaOlayTuru.BuzKirigi);
            Dogrula(Hasarlar(k2, s2[1]).Contains(DalgaSavasSimulasyonu.BuzKirigiHasari), "Kok Sarsintisi ile Buz Kirigi kiymigi 24 hasar vermeli");
        }

        private static void SimsekKulesiBirlesimiTesti()
        {
            var sim1 = new DalgaSavasSimulasyonu { SaldiriKapali = true };
            sim1.Baslat(SilahTuru.IgneTufegi);
            Sec(sim1, "E1", "E2", "E3", "Z1");
            Dogrula(!sim1.SimsekKulesiAktif && sim1.SimsekKulesiAcar("Z2"), "3E + 2Z ile Simsek Kulesi acilacagini gostermeli");
            Sec(sim1, "Z2");
            Dogrula(sim1.SimsekKulesiAktif && sim1.Imza == "EZ", "3E + 2Z Simsek Kulesi acmali");

            var s = Sahne(sim1, (DusmanTuru.Bit, -0.9f, 2.6f), (DusmanTuru.Bit, 0.8f, 2.8f), (DusmanTuru.Bit, 2.2f, 2.8f));
            List<DalgaOlayi> olaylar = Sure(sim1, s, 1.2f);
            Dogrula(Say(olaylar, DalgaOlayTuru.SimsekKulesiSicradi) >= 2, "Simsek Kulesi mor arkla sicramali");
            Dogrula(Hasarlar(olaylar, s[1]).Contains(DalgaSavasSimulasyonu.SimsekKuleSicramaHasari), "Sicrayan ark 12 hasar vermeli");

            // Ters sıra: 3Z + 2E
            var sim2 = new DalgaSavasSimulasyonu { SaldiriKapali = true };
            sim2.Baslat(SilahTuru.IgneTufegi);
            Sec(sim2, "Z1", "Z2", "Z3", "E1", "E2");
            Dogrula(sim2.SimsekKulesiAktif && sim2.Imza == "EZ", "3Z + 2E de Simsek Kulesi acmali");
        }

        private static void KorHalkasiBirlesimiTesti()
        {
            var sim = new DalgaSavasSimulasyonu { SaldiriKapali = true };
            sim.Baslat(SilahTuru.IgneTufegi);
            Sec(sim, "F1", "F2", "F3", "A1");
            Dogrula(!sim.KorHalkasiAktif && sim.KorHalkasiAcar("A2"), "3F + 2A ile Kor Halkasi acilacagini gostermeli");
            Sec(sim, "A2");
            Dogrula(sim.KorHalkasiAktif && sim.Imza == "FA", "3F + 2A Kor Halkasi acmali");

            var s = Sahne(sim, (DusmanTuru.Bit, sim.DonenFenerYaricapi, 0f));
            Sure(sim, s, 0.8f);
            Dogrula(sim.KorIzleri.Count > 0, "Kor Halkasi yorungede amber alev izi birakmali");
            Dogrula(s[0].YanmaKalan > 0f, "Alev izinden veya fenerden gecen bocek yanmali");

            // Ters sıra: 3A + 2F
            var sim2 = new DalgaSavasSimulasyonu { SaldiriKapali = true };
            sim2.Baslat(SilahTuru.IgneTufegi);
            Sec(sim2, "A1", "A2", "A3", "F1", "F2");
            Dogrula(sim2.KorHalkasiAktif && sim2.Imza == "FA", "3A + 2F de Kor Halkasi acmali");
        }
    }
}

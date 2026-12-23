using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    public static partial class SimulasyonDogrulama
    {
        public static string TumunuCalistir(string kurallarJsonYolu = null)
        {
            int gecen = 0;

            Calistir("KurallarJsonUyumTesti", () => KurallarJsonUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("SuruklemeYuzde0Testi", SuruklemeYuzde0Testi, ref gecen);
            Calistir("SuruklemeYuzde50Testi", SuruklemeYuzde50Testi, ref gecen);
            Calistir("SuruklemeYuzde100VeMerkezTakibiTesti", SuruklemeYuzde100VeMerkezTakibiTesti, ref gecen);
            Calistir("ParmakKalkincaAnindaDurusTesti", ParmakKalkincaAnindaDurusTesti, ref gecen);
            Calistir("KisaDokunmaAyrimiTesti", KisaDokunmaAyrimiTesti, ref gecen);
            Calistir("IkinciParmakYonuCalmazTesti", IkinciParmakYonuCalmazTesti, ref gecen);
            Calistir("FareVeDokunmaBirebirNiyetTesti", FareVeDokunmaBirebirNiyetTesti, ref gecen);
            Calistir("KenarSiniriTitremesizKilitTesti", KenarSiniriTitremesizKilitTesti, ref gecen);
            Calistir("BitTekIsabetteOlurVeTekrarTetiklenmezTesti", BitTekIsabetteOlurVeTekrarTetiklenmezTesti, ref gecen);
            Calistir("HareketVeAtesBirbiriniKesmezTesti", HareketVeAtesBirbiriniKesmezTesti, ref gecen);
            Calistir("TemasHasariVeKorumaSuresiTesti", TemasHasariVeKorumaSuresiTesti, ref gecen);
            Calistir("DeterministikTekrarlanabilirlikVeSifirlamaTesti", DeterministikTekrarlanabilirlikVeSifirlamaTesti, ref gecen);
            Calistir("BesDalgaVeBossOlusumTesti", BesDalgaVeBossOlusumTesti, ref gecen);
            Calistir("IlkKartTeklifiK1N1P1Testi", IlkKartTeklifiK1N1P1Testi, ref gecen);
            Calistir("KartEtkileriUygulanirTesti", KartEtkileriUygulanirTesti, ref gecen);
            Calistir("BossUyariEnAz850MsTesti", BossUyariEnAz850MsTesti, ref gecen);
            Calistir("ZaferOduluYuzPolenTesti", ZaferOduluYuzPolenTesti, ref gecen);
            Calistir("KokCekiciTemas180MsVeIkizDarbeCiftYayTesti", KokCekiciTemas180MsVeIkizDarbeCiftYayTesti, ref gecen);
            Calistir("KokCekiciBosSavurusYankiUretmezTesti", KokCekiciBosSavurusYankiUretmezTesti, ref gecen);
            Calistir("IkizDarbeKapaliykenYankiCikmazTesti", IkizDarbeKapaliykenYankiCikmazTesti, ref gecen);
            Calistir("DekorEngelCarpismaTesti", DekorEngelCarpismaTesti, ref gecen);

            Calistir("KartVerisiTasarimUyumTesti", () => KartVerisiTasarimUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("KartHavuzuYasallikVeTukenmeTesti", KartHavuzuYasallikVeTukenmeTesti, ref gecen);
            Calistir("YenilemeYeniKartGetirirVeBirKezCalisirTesti", YenilemeYeniKartGetirirVeBirKezCalisirTesti, ref gecen);
            Calistir("DereceliYenilemeKapaliTesti", DereceliYenilemeKapaliTesti, ref gecen);
            Calistir("YenilemeDeterministikTesti", YenilemeDeterministikTesti, ref gecen);
            Calistir("IkizDarbeKartlaAcilirTesti", IkizDarbeKartlaAcilirTesti, ref gecen);
            Calistir("IlkImzaKilitlenirTesti", IlkImzaKilitlenirTesti, ref gecen);
            Calistir("KeskinKanatUcuncuSaldiridaIkinciHedefTesti", KeskinKanatUcuncuSaldiridaIkinciHedefTesti, ref gecen);
            Calistir("GercekXpToplamaSeviyeAtlatirVeUcKartAcarTesti", GercekXpToplamaSeviyeAtlatirVeUcKartAcarTesti, ref gecen);
            Calistir("YenilgiKesindirZaferVeKartAcilmazTesti", YenilgiKesindirZaferVeKartAcilmazTesti, ref gecen);
            Calistir("KartSonrasiCanVeYeniKosuSenkronTesti", KartSonrasiCanVeYeniKosuSenkronTesti, ref gecen);

            Calistir("JeneratorVerisiUyumTesti", () => JeneratorVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("BolgeSiniriKapaliykenGecilemezTesti", BolgeSiniriKapaliykenGecilemezTesti, ref gecen);
            Calistir("JeneratorTakviyeSarjOdulVeBolgeAcmaTesti", JeneratorTakviyeSarjOdulVeBolgeAcmaTesti, ref gecen);
            Calistir("JeneratorAlanDisindaBosalirTesti", JeneratorAlanDisindaBosalirTesti, ref gecen);
            Calistir("CekicYalnizNisanYayiniVururTesti", CekicYalnizNisanYayiniVururTesti, ref gecen);
            Calistir("CekicVerisiUyumTesti", () => CekicVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("GeriItmeTesti", GeriItmeTesti, ref gecen);
            Calistir("JeneratorSokDalgasiTesti", JeneratorSokDalgasiTesti, ref gecen);
            Calistir("KuzeyOduluTekSeferTesti", KuzeyOduluTekSeferTesti, ref gecen);

            Calistir("BossVerisiUyumTesti", () => BossVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("BossDalgaAkisiTekBossVeZaferTesti", BossDalgaAkisiTekBossVeZaferTesti, ref gecen);
            Calistir("BossHucumUyariSonraIsabetTesti", BossHucumUyariSonraIsabetTesti, ref gecen);
            Calistir("BossHucumdanYanaKacilirTesti", BossHucumdanYanaKacilirTesti, ref gecen);
            Calistir("IgneTufegiVeriMenzilVePeriyotTesti", IgneTufegiVeriMenzilVePeriyotTesti, ref gecen);
            Calistir("JoystickKameraSapmasinaHizalanirTesti", JoystickKameraSapmasinaHizalanirTesti, ref gecen);
            Calistir("DalgaAkisiBossYalnizBesinciDalgadaTesti", DalgaAkisiBossYalnizBesinciDalgadaTesti, ref gecen);
            Calistir("BossDarbeUyaridanSonraIsabetTesti", BossDarbeUyaridanSonraIsabetTesti, ref gecen);

            Calistir("KaliciVerisiUyumTesti", () => KaliciVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("KosuOduluZaferVeYenilgideKaydaIslenirTesti", KosuOduluZaferVeYenilgideKaydaIslenirTesti, ref gecen);
            Calistir("YukseltmeSatinAlmaVeKayitTesti", YukseltmeSatinAlmaVeKayitTesti, ref gecen);
            Calistir("YukseltmeKosuBasinaAktarilirTesti", YukseltmeKosuBasinaAktarilirTesti, ref gecen);
            Calistir("SeraYuvaKilidiVeBonusTesti", SeraYuvaKilidiVeBonusTesti, ref gecen);

            Calistir("BolumVerisiUyumTesti", () => BolumVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("BolumKilidiZaferleAcilirVeKalicidirTesti", BolumKilidiZaferleAcilirVeKalicidirTesti, ref gecen);
            Calistir("BolumCarpanlariVeDalgaSayisiUygulanirTesti", BolumCarpanlariVeDalgaSayisiUygulanirTesti, ref gecen);

            SektorTestleri(kurallarJsonYolu, ref gecen);
            KusatmaTestleri(kurallarJsonYolu, ref gecen);

            return $"SIMULASYON_TESTLERI_BASARILI: {gecen}/{gecen} test gecti.";
        }

        private static void KaliciVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            string[] adlar = { "wavePolen", "killsPerPolen", "generatorPolen", "upgradeMaxLevel", "damageStep", "rangeStep", "periodStep", "hpStep", "seraSlot1Wave", "seraSlot2Wave", "seraHp", "seraMagnet", "seraPolenBonus" };
            float[] degerler = { KaliciKurallar.DalgaPoleni, KaliciKurallar.PolenBasinaDusman, KaliciKurallar.JeneratorPoleni, KaliciKurallar.AzamiSeviye, KaliciKurallar.HasarAdimi, KaliciKurallar.MenzilAdimi, KaliciKurallar.PeriyotAdimi, KaliciKurallar.CanAdimi, KaliciKurallar.SeraYuva1Dalga, KaliciKurallar.SeraYuva2Dalga, KaliciKurallar.SeraCan, KaliciKurallar.SeraMiknatis, KaliciKurallar.SeraPolenArtisi };
            for (int i = 0; i < adlar.Length; i++)
            {
                float veri = JsonSayiOku(json, "\"meta\"\\s*:\\s*\\{[^}]*\"" + adlar[i] + "\"\\s*:\\s*([0-9.]+)", adlar[i]);
                Yakin(veri, degerler[i], 0.001f, "meta." + adlar[i]);
            }
            Match fiyatlar = Regex.Match(json, "\"upgradePrices\"\\s*:\\s*\\[([^\\]]*)\\]");
            Dogrula(fiyatlar.Success && fiyatlar.Groups[1].Value.Replace(" ", "") == string.Join(",", KaliciKurallar.Fiyatlar), "meta.upgradePrices koddaki fiyatlarla ayni olmali");
            Dogrula(KaliciKurallar.Fiyatlar.Length == KaliciKurallar.AzamiSeviye, "Her seviyenin fiyati olmali");
        }

        private static void BolumVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            MatchCollection satirlar = Regex.Matches(json,
                "\\{ \"id\": \"(\\w+)\", \"waveCount\": (\\d+), \"hpFactor\": ([0-9.]+), \"speedFactor\": ([0-9.]+), \"rewardFactor\": ([0-9.]+), \"requires\": (null|\"\\w+\") \\}");
            Dogrula(satirlar.Count == Bolumler.Tumu.Length, "chapters sayisi kodla ayni olmali");
            for (int i = 0; i < satirlar.Count; i++)
            {
                GroupCollection g = satirlar[i].Groups;
                BolumTanimi b = Bolumler.Tumu[i];
                Dogrula(g[1].Value == b.Id && g[6].Value.Trim('"') == (b.Gerekli ?? "null"), "chapters kimlik/kilit " + b.Id);
                float[] veri = { float.Parse(g[2].Value, CultureInfo.InvariantCulture), float.Parse(g[3].Value, CultureInfo.InvariantCulture), float.Parse(g[4].Value, CultureInfo.InvariantCulture), float.Parse(g[5].Value, CultureInfo.InvariantCulture) };
                float[] kod = { b.DalgaSayisi, b.CanCarpani, b.HizCarpani, b.OdulCarpani };
                for (int k = 0; k < veri.Length; k++) Yakin(veri[k], kod[k], 0.001f, "chapters " + b.Id);
            }
        }

        /// <summary>Her dalgadaki düşmanları eleyip koşuyu zafere götürür.</summary>
        private static void ZafereZorla(DalgaSavasSimulasyonu sim)
        {
            for (int i = 0; i < 2000 && sim.Durum != SavasDurumu.Zafer; i++)
            {
                for (int k = 0; k < sim.Dusmanlar.Count; k++) sim.Dusmanlar[k].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos);
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
            }
            Dogrula(sim.Durum == SavasDurumu.Zafer, "Zafere ulasilmali");
        }

        private static void BolumKilidiZaferleAcilirVeKalicidirTesti()
        {
            var kayit = new KaliciKayit();
            Dogrula(kayit.BolumAcikMi("R") && !kayit.BolumAcikMi("A") && !kayit.BolumAcikMi("I"), "Basta yalniz Cam Sera acik");
            Dogrula(!kayit.BolumSec("A") && !kayit.BolumSec("yok") && kayit.SeciliBolum.Id == "R", "Kilitli bolum secilemez");

            var sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            for (int k = 0; k < sim.Dusmanlar.Count; k++) sim.Dusmanlar[k].Hayatta = false;
            sim.Adim(0.02f, HareketNiyeti.Bos);
            YenilgiyeZorla(sim);
            kayit.KosuIsle(sim);
            Dogrula(!kayit.BolumAcikMi("A"), "Yenilgi bolum acmaz");

            sim.Baslat(SilahTuru.KokCekici);
            ZafereZorla(sim);
            kayit.KosuIsle(sim);
            Dogrula(kayit.BolumAcikMi("A") && !kayit.BolumAcikMi("I"), "Zafer yalniz sonraki bolumu acar");
            Dogrula(kayit.BolumSec("A"), "Acik bolum secilmeli");

            KaliciKayit okunan = KaliciKayit.Oku(kayit.Yaz());
            Dogrula(okunan.BolumAcikMi("A") && !okunan.BolumAcikMi("I") && okunan.SeciliBolum.Id == "A", "Kilit ve secim kalici olmali");

            KaliciKayit eski = KaliciKayit.Oku("10;1;5;2;0;0;0;0");
            Dogrula(eski.BolumAcikMi("A") && eski.SeciliBolum.Id == "R", "Eski kayittaki zafer Cam Sera sayilir");
            Dogrula(KaliciKayit.Oku("0;1;0;0;0;0;0;0;0;9").SeciliBolum.Id == "R", "Bozuk secim ilk bolume doner");
        }

        private static void BolumCarpanlariVeDalgaSayisiUygulanirTesti()
        {
            var taban = new DalgaSavasSimulasyonu();
            taban.Baslat(SilahTuru.KokCekici);
            DusmanVarligi bit = taban.Dusmanlar.Find(d => d.Tur == DusmanTuru.Bit);

            BolumTanimi kizil = Bolumler.Tumu[1];
            var sim = new DalgaSavasSimulasyonu { Bolum = kizil };
            sim.Baslat(SilahTuru.KokCekici);
            DusmanVarligi zor = sim.Dusmanlar.Find(d => d.Tur == DusmanTuru.Bit);
            Dogrula(sim.ToplamDalga == 6, "Kizil Bahce 6 dalga");
            Dogrula(zor.MaxCan == 15 && zor.Can == 15, "Can carpani uygulanmali");
            Yakin(zor.Hiz, bit.Hiz * kizil.HizCarpani, 0.001f, "hiz carpani");

            bool bossGoruldu = false;
            for (int i = 0; i < 2000 && sim.Durum != SavasDurumu.Zafer; i++)
            {
                if (sim.Dusmanlar.Exists(d => d.Hayatta && d.Tur == DusmanTuru.Tokmak))
                {
                    Dogrula(sim.DalgaNo == 6, "Boss yalniz son dalgada");
                    bossGoruldu = true;
                }
                for (int k = 0; k < sim.Dusmanlar.Count; k++) sim.Dusmanlar[k].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos);
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
            }
            Dogrula(bossGoruldu && sim.Durum == SavasDurumu.Zafer && sim.DalgaNo == 6, "6. dalgada boss ve zafer");
            KosuOdulu o = sim.Odul;
            int tabanToplam = o.Dalga + o.Dusman + o.Jenerator + o.Zafer;
            Dogrula(o.Dalga == 48 && o.BolumEki == (int)Math.Round(tabanToplam * 0.25f) && o.Toplam == tabanToplam + o.BolumEki, "Odul carpani");

            sim.DereceliMod = true;
            sim.Baslat(SilahTuru.KokCekici);
            Dogrula(sim.ToplamDalga == 5 && sim.Dusmanlar[0].MaxCan == taban.Dusmanlar[0].MaxCan, "Derecelide bolum carpani yok");
        }

        private static void YenilgiyeZorla(DalgaSavasSimulasyonu sim)
        {
            for (int i = 0; i < 20000 && sim.Durum != SavasDurumu.Yenilgi; i++)
            {
                DusmanVarligi d = sim.Dusmanlar.Find(x => x.Hayatta);
                if (d != null) { d.Konum = sim.OyuncuKonum; d.MaxCan = d.Can = 100000; }
                sim.Adim(0.05f, HareketNiyeti.Bos);
                if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
            }
            Dogrula(sim.Durum == SavasDurumu.Yenilgi, "Yenilgiye ulasilmali");
        }

        private static void KosuOduluZaferVeYenilgideKaydaIslenirTesti()
        {
            var kayit = new KaliciKayit();
            var sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            kayit.KosuIsle(sim);
            Dogrula(kayit.Polen == 0, "Suren kosu odul vermemeli");

            BosaIlerle(sim, null);
            for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            sim.Adim(0.02f, HareketNiyeti.Bos);
            Dogrula(sim.Durum == SavasDurumu.Zafer, "Zafer beklenir");
            Dogrula(sim.Odul.Dalga == 5 * 8 && sim.Odul.Zafer == 100, "Zaferde 5 dalga ve zafer odulu");
            kayit.KosuIsle(sim);
            Dogrula(kayit.Polen == sim.Odul.Toplam && kayit.ZaferSayisi == 1 && kayit.EnIyiDalga == 5, "Zafer kayda islenmeli");

            int onceki = kayit.Polen;
            sim.Baslat(SilahTuru.KokCekici);
            Dogrula(sim.Odul.Toplam == 0, "Yeni kosu odul dokumunu sifirlar");
            for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            sim.Adim(0.02f, HareketNiyeti.Bos);
            YenilgiyeZorla(sim);
            Dogrula(sim.Odul.Dalga >= 8 && sim.Odul.Zafer == 0, "Yenilgide tamamlanan dalga odenir, zafer odulu yok");
            kayit.KosuIsle(sim);
            Dogrula(kayit.Polen == onceki + sim.Odul.Toplam && kayit.ZaferSayisi == 1, "Yenilgi odulu kayda eklenmeli");

            KosuOdulu o = KaliciKurallar.OdulHesapla(2, 9, true, 0, 0.10f);
            Dogrula(o.Dalga == 16 && o.Dusman == 4 && o.Jenerator == 20 && o.SeraEki == 4 && o.Toplam == 44, "Odul dokumu");
        }

        private static void YukseltmeSatinAlmaVeKayitTesti()
        {
            var kayit = new KaliciKayit { Polen = 59 };
            Dogrula(!kayit.SatinAl(YukseltmeTuru.Hasar) && kayit.Polen == 59, "Yetersiz Polen ile alinmaz");
            kayit.Polen = 2000;
            for (int i = 0; i < KaliciKurallar.AzamiSeviye; i++) Dogrula(kayit.SatinAl(YukseltmeTuru.Hasar), "Seviye alinmali");
            Dogrula(kayit.Polen == 2000 - 1100, "Fiyatlar toplami dusmeli");
            Dogrula(kayit.Fiyat(YukseltmeTuru.Hasar) == -1 && !kayit.SatinAl(YukseltmeTuru.Hasar), "Azami seviye asilmaz");
            Dogrula(kayit.SatinAl(YukseltmeTuru.Can), "Can alinmali");

            kayit.Seviye = 3; kayit.EnIyiDalga = 4; kayit.ZaferSayisi = 2; kayit.SeraSec(2);
            KaliciKayit okunan = KaliciKayit.Oku(kayit.Yaz());
            Dogrula(okunan.Yaz() == kayit.Yaz(), "Kayit yaz-oku ayni kalmali");
            Dogrula(okunan.YukseltmeSeviyesi(YukseltmeTuru.Hasar) == 5 && okunan.YukseltmeSeviyesi(YukseltmeTuru.Can) == 1, "Seviyeler korunmali");

            KaliciKayit bos = KaliciKayit.Oku("");
            Dogrula(bos.Polen == 0 && bos.Seviye == 1, "Bos kayit varsayilan");
            KaliciKayit bozuk = KaliciKayit.Oku("-5;x;1;0;9;99");
            Dogrula(bozuk.Polen == 0 && bozuk.AktifSeraYuvasi == 3 && bozuk.YukseltmeSeviyesi(YukseltmeTuru.Hasar) == 5, "Bozuk kayit kirpilmali");
        }

        private static void YukseltmeKosuBasinaAktarilirTesti()
        {
            var kayit = new KaliciKayit { Polen = 5000 };
            kayit.SatinAl(YukseltmeTuru.Hasar);
            kayit.SatinAl(YukseltmeTuru.Hasar);
            kayit.SatinAl(YukseltmeTuru.MenzilHiz);
            kayit.SatinAl(YukseltmeTuru.Can);

            var sim = new DalgaSavasSimulasyonu { Bonus = kayit.Bonus() };
            var olaylar = new List<DalgaOlayi>();
            for (int tekrar = 0; tekrar < 2; tekrar++)
            {
                sim.Baslat(SilahTuru.IgneTufegi);
                Dogrula(sim.OyuncuMaxCan == 110 && sim.OyuncuCan == 110, "Can yukseltmesi birikmeden uygulanmali");
                Dogrula(sim.IgneHasari == 14 && sim.CekicHasari == 30, "Hasar yukseltmesi");
                Yakin(sim.IgneMenzili, 6.24f, 0.001f, "igne menzili");
                Yakin(sim.CekicPeriyodu, 0.816f, 0.001f, "cekic araligi");
            }

            // Ates gercekten artirilmis hasar ve menzille cikar.
            DusmanVarligi hedef = sim.Dusmanlar[0];
            for (int i = 1; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            hedef.MaxCan = hedef.Can = 500;
            hedef.Konum = sim.OyuncuKonum + new SimVektor2(0f, 6.15f);
            sim.Adim(0.001f, HareketNiyeti.Bos, olaylar);
            Dogrula(olaylar.Exists(e => e.Tur == DalgaOlayTuru.AtesEdildi && e.Deger == 14), "6.15 m hedefe 14 hasarla ates edilmeli");

            sim.DereceliMod = true;
            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.OyuncuMaxCan == 100 && sim.IgneHasari == 12, "Derecelide kalici yukseltme uygulanmaz");
        }

        private static void SeraYuvaKilidiVeBonusTesti()
        {
            var kayit = new KaliciKayit();
            Dogrula(!kayit.SeraSec(1) && !kayit.SeraSec(2) && !kayit.SeraSec(3), "Ilerleme yokken yuvalar kilitli");
            kayit.EnIyiDalga = 2;
            Dogrula(kayit.SeraSec(1) && !kayit.SeraSec(2), "2. dalga yalniz ilk yuvayi acar");
            Dogrula(kayit.Bonus().EkCan == 10, "1. yuva +10 can");
            kayit.EnIyiDalga = 3;
            Dogrula(kayit.SeraSec(2) && kayit.Bonus().EkCan == 0, "Tek yuva etkin");
            var sim = new DalgaSavasSimulasyonu { Bonus = kayit.Bonus() };
            sim.Baslat(SilahTuru.IgneTufegi);
            Yakin(sim.MiknatisMenzili, 3.4f, 0.001f, "miknatis");
            kayit.ZaferSayisi = 1;
            Dogrula(kayit.SeraSec(3), "Zafer 3. yuvayi acar");
            Yakin(kayit.Bonus().PolenArtisi, 0.10f, 0.001f, "polen artisi");
            Dogrula(kayit.SeraSec(3) && kayit.AktifSeraYuvasi == 0, "Ayni yuvaya basmak kapatir");
        }

        private static void BossVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            string[] adlar = { "slamRadius", "slamWarn", "slamCooldown", "chargeMinDistance", "chargeMaxDistance", "chargeWarn", "chargeLength", "chargeHalfWidth", "chargeSpeed", "chargeDamage", "chargeCooldown", "recoverSeconds" };
            float[] degerler = { s.BossDarbeYaricap, s.BossDarbeUyari, s.BossDarbeSoguma, s.BossHucumMinMesafe, s.BossHucumMaxMesafe, s.BossHucumUyari, s.BossHucumUzunluk, s.BossHucumYariGenislik, s.BossHucumHizi, s.BossHucumHasar, s.BossHucumSoguma, s.BossToparlanma };
            for (int i = 0; i < adlar.Length; i++)
            {
                float veri = JsonSayiOku(json, "\"boss\"\\s*:\\s*\\{[^}]*\"" + adlar[i] + "\"\\s*:\\s*([0-9.]+)", adlar[i]);
                Yakin(veri, degerler[i], 0.001f, "boss." + adlar[i]);
            }
        }

        private static DusmanVarligi BosaIlerle(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar)
        {
            for (int d = 1; d < 5; d++)
            {
                for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            }
            return sim.Dusmanlar.Find(x => x.Tur == DusmanTuru.Tokmak);
        }

        // Yalnız boss kalır; 5 birim kuzeyden hücum hazırlığına başlar.
        private static DusmanVarligi HucumKur(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar)
        {
            sim.Baslat(SilahTuru.KokCekici);
            DusmanVarligi boss = BosaIlerle(sim, null);
            for (int i = 0; i < sim.Dusmanlar.Count; i++) if (sim.Dusmanlar[i] != boss) sim.Dusmanlar[i].Hayatta = false;
            boss.Konum = sim.OyuncuKonum + new SimVektor2(0f, 5f);
            boss.SaldiriSoguma = 0f;
            sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(boss.SaldiriHazirliyor && boss.HucumHazirligi, "Uzaktaki oyuncuya hucum hazirligi baslamali");
            return boss;
        }

        private static void BossDalgaAkisiTekBossVeZaferTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            DusmanVarligi boss = BosaIlerle(sim, olaylar);
            Dogrula(boss != null && sim.Dusmanlar.FindAll(x => x.Tur == DusmanTuru.Tokmak).Count == 1, "5. dalgada tek boss olmali");
            Dogrula(olaylar.Exists(o => o.Tur == DalgaOlayTuru.DalgaBasladi && o.Deger == 5), "Boss dalgasi bildirilmeli");
            for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            boss.Hayatta = true;
            sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.Durum == SavasDurumu.DevamEdiyor, "Boss hayattayken zafer olmamali");
            boss.Hayatta = false;
            sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.Durum == SavasDurumu.Zafer, "Boss dusunce zafer olmali");
        }

        private static void BossHucumUyariSonraIsabetTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            DusmanVarligi boss = HucumKur(sim, olaylar);
            Dogrula(boss.UyariSuresi >= DalgaSavasSimulasyonu.MinUyariSuresi, "Hucum uyarisi en az 0.85 sn olmali");
            Dogrula(boss.HedefNokta.Y < sim.OyuncuKonum.Y, "Hucum hatti oyuncunun otesine uzanmali");

            int can = sim.OyuncuCan;
            float t = 0.02f;
            while (t < boss.UyariSuresi - 0.03f) { sim.Adim(0.02f, HareketNiyeti.Bos, olaylar); t += 0.02f; }
            Dogrula(sim.OyuncuCan == can && !boss.Hucumda, "Uyari bitmeden hasar verilmemeli");

            for (int i = 0; i < 60; i++) sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.OyuncuCan == can - sim.Sabitler.BossHucumHasar, "Hatta kalan oyuncu tek kez hucum hasari almali: " + sim.OyuncuCan);
            Dogrula(!boss.Hucumda && boss.ToparlanmaKalan > 0f, "Hucum sonrasi toparlanma olmali");
            Yakin(SimVektor2.Mesafe(boss.Konum, boss.HedefNokta), 0f, 0.01f, "Boss hattin ucunda durmali");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.BossHucumBasladi).Count == 1, "Hucum tek kez bildirilmeli");
        }

        private static void BossHucumdanYanaKacilirTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            DusmanVarligi boss = HucumKur(sim, null);
            int can = sim.OyuncuCan;
            for (int i = 0; i < 40; i++) sim.Adim(0.02f, Yuru(new SimVektor2(1f, 0f)));
            for (int i = 0; i < 60; i++) sim.Adim(0.02f, HareketNiyeti.Bos);
            Dogrula(!boss.Hucumda && boss.ToparlanmaKalan > 0f, "Hucum tamamlanmali");
            Dogrula(sim.OyuncuCan == can, "Hattan cikan oyuncu hasar almamali: " + sim.OyuncuCan);
        }

        private static void IgneTufegiVeriMenzilVePeriyotTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            DusmanVarligi d = TekDayanikliDusmanHazirla(sim, sim.Sabitler.IgneMenzil + 0.3f);
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 50; i++) sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.AtesEdildi), "Veri menzili disina ates edilmemeli");

            d.Konum = sim.OyuncuKonum + new SimVektor2(0f, sim.Sabitler.IgneMenzil - 0.2f);
            olaylar.Clear();
            for (int i = 0; i < 200; i++) sim.Adim(0.01f, HareketNiyeti.Bos, olaylar);
            int atis = olaylar.FindAll(o => o.Tur == DalgaOlayTuru.AtesEdildi).Count;
            Dogrula(atis == 5, "2 sn icinde 0.4 periyotla 5 atis olmali: " + atis);
        }

        private static void JoystickKameraSapmasinaHizalanirTesti()
        {
            HareketNiyeti ileri = Yuru(new SimVektor2(0f, 1f)).Dondur(40f);
            Yakin(ileri.Yon.X, 0.6428f, 0.001f, "ekran yukari X");
            Yakin(ileri.Yon.Y, 0.7660f, 0.001f, "ekran yukari Y");
            HareketNiyeti sag = Yuru(new SimVektor2(1f, 0f)).Dondur(90f);
            Yakin(sag.Yon.X, 0f, 0.001f, "ekran sag X");
            Yakin(sag.Yon.Y, -1f, 0.001f, "ekran sag Y");
            Yakin(ileri.Buyukluk, 1f, 0.001f, "buyukluk korunmali");
        }

        private static void DalgaAkisiBossYalnizBesinciDalgadaTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            sim.Baslat(SilahTuru.KokCekici, olaylar);
            for (int dalga = 1; dalga < Bolumler.Ilk.DalgaSayisi; dalga++)
            {
                Dogrula(sim.DalgaNo == dalga, "Dalga sirasi bozuk: " + sim.DalgaNo);
                Dogrula(!sim.Dusmanlar.Exists(x => x.Tur == DusmanTuru.Tokmak), "Boss erken dogmamali, dalga " + dalga);
                for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            }
            Dogrula(sim.DalgaNo == 5 && sim.Dusmanlar.FindAll(x => x.Tur == DusmanTuru.Tokmak && x.Hayatta).Count == 1, "5. dalgada tek canli boss");
        }

        private static void BossDarbeUyaridanSonraIsabetTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            sim.Baslat(SilahTuru.KokCekici);
            DusmanVarligi boss = BosaIlerle(sim, null);
            for (int i = 0; i < sim.Dusmanlar.Count; i++) if (sim.Dusmanlar[i] != boss) sim.Dusmanlar[i].Hayatta = false;
            boss.Konum = sim.OyuncuKonum + new SimVektor2(0f, 3f);
            boss.SaldiriSoguma = 0f;
            sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(boss.SaldiriHazirliyor && !boss.HucumHazirligi, "Yakindaki oyuncuya darbe hazirligi baslamali");
            Dogrula(boss.UyariSuresi >= DalgaSavasSimulasyonu.MinUyariSuresi, "Darbe uyarisi en az 0.85 sn olmali");

            int can = sim.OyuncuCan;
            float t = 0.02f;
            while (t < boss.UyariSuresi - 0.03f) { sim.Adim(0.02f, HareketNiyeti.Bos, olaylar); t += 0.02f; }
            Dogrula(sim.OyuncuCan == can, "Uyari bitmeden hasar verilmemeli");
            for (int i = 0; i < 5; i++) sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.BossDarbeIndi).Count == 1, "Darbe tek kez inmeli");
            Dogrula(sim.OyuncuCan == can - boss.TemasHasari * 2, "Alanda kalan oyuncu darbe hasari almali: " + sim.OyuncuCan);
        }

        private static HareketNiyeti Yuru(SimVektor2 yon)
        {
            return new HareketNiyeti(yon, 1f, true, false, SimVektor2.Sifir, SimVektor2.Sifir, SimVektor2.Sifir, 1f);
        }

        // Jeneratöre yürür; düşmanlar etkisizdir (ölü), dalga ilerlemesin diye biri uzakta sabit tutulur.
        private static void JeneratoreYurut(DalgaSavasSimulasyonu sim, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < 300; i++)
            {
                SimVektor2 fark = sim.JeneratorKonum - sim.OyuncuKonum;
                if (fark.Uzunluk < 1.0f) return;
                sim.Adim(1f / 60f, Yuru(fark.Normalize()), olaylar);
            }
        }

        private static void JeneratorVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            string[] adlar = { "zoneLimitY", "x", "y", "radius", "chargeSeconds", "drainPerSecond", "killCharge", "ambushBit", "ambushRunner", "healReward" };
            float[] degerler = { s.BolgeSinirY, s.JeneratorX, s.JeneratorY, s.JeneratorYaricap, s.JeneratorSarjSuresi, s.JeneratorBosalmaHizi, s.JeneratorOlumEnerjisi, s.JeneratorTakviyeBit, s.JeneratorTakviyeKosucu, s.JeneratorCanOdulu, s.SokYaricap, s.SokItme, s.OdulX, s.OdulY, s.OdulYaricap, s.OdulXp };
            for (int i = 0; i < adlar.Length; i++)
            {
                float veri = JsonSayiOku(json, "\"generator\"\\s*:\\s*\\{[^}]*\"" + adlar[i] + "\"\\s*:\\s*([0-9.]+)", adlar[i]);
                Yakin(veri, degerler[i], 0.001f, "generator." + adlar[i]);
            }
            Yakin(JsonSayiOku(json, "\"id\"\\s*:\\s*\"root\"[^}]*\"arc\"\\s*:\\s*([0-9.]+)", "root.arc"), s.CekicYayDerece, 0.001f, "root.arc");
        }

        private static void BolgeSiniriKapaliykenGecilemezTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            DusmanVarligi d = TekDayanikliDusmanHazirla(sim, 20f);
            d.Konum = new SimVektor2(-20f, 20f);
            for (int i = 0; i < 180; i++) sim.Adim(1f / 60f, Yuru(SimVektor2.Ileri));
            Yakin(sim.OyuncuKonum.Y, sim.Sabitler.BolgeSinirY - sim.Sabitler.OyuncuYaricap, 0.001f, "Kapali bolge siniri gecilememeli");
            Dogrula(!sim.BolgeAcik, "Bolge jenerator dolmadan acilmamali");
        }

        private static void JeneratorTakviyeSarjOdulVeBolgeAcmaTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Sabitler.JeneratorTakviyeKosucu = 1;
            DusmanVarligi bekci = TekDayanikliDusmanHazirla(sim, 20f);
            bekci.Konum = new SimVektor2(-20f, 20f);
            int once = sim.Dusmanlar.Count;
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            JeneratoreYurut(sim, olaylar);
            Dogrula(sim.JeneratorUyandi && sim.Dusmanlar.Count == once + 5, "Ilk temas 5 takviye cagirmali");
            Dogrula(!sim.JeneratorTamamlandi, "Jenerator aninda dolmamali");

            // Takviyeyi etkisizlestir: yalniz sarj ve odul olculur.
            for (int i = once; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            for (int i = 0; i < 600 && sim.Durum == SavasDurumu.DevamEdiyor; i++) sim.Adim(1f / 60f, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.JeneratorTamamlandi && sim.BolgeAcik, "Alanda beklemek jeneratoru doldurmali");
            Dogrula(sim.Durum == SavasDurumu.KartSecimi && sim.SunulanKartlar.Count == 3, "Odul 3 kartlik secim olmali");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.JeneratorTamamlandi).Count == 1, "Tamamlanma tek kez bildirilmeli");

            sim.KartSec(sim.SunulanKartlar[1].Id);
            for (int i = 0; i < 180; i++) sim.Adim(1f / 60f, Yuru(SimVektor2.Ileri));
            Dogrula(sim.OyuncuKonum.Y > sim.Sabitler.BolgeSinirY + 1f, "Acilan bolgeye gecilebilmeli");

            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.Sabitler.JeneratorGovdeYaricap < sim.Sabitler.JeneratorYaricap && !sim.BolgeAcik && sim.JeneratorSarj == 0f && !sim.JeneratorUyandi, "Yeni kosu jeneratoru sifirlamali");
        }

        private static void JeneratorAlanDisindaBosalirTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Sabitler.JeneratorTakviyeBit = 0;
            sim.Sabitler.JeneratorTakviyeKosucu = 0;
            DusmanVarligi bekci = TekDayanikliDusmanHazirla(sim, 20f);
            bekci.Konum = new SimVektor2(-20f, 20f);
            JeneratoreYurut(sim, null);
            for (int i = 0; i < 60; i++) sim.Adim(1f / 60f, HareketNiyeti.Bos);
            float dolu = sim.JeneratorSarj;
            for (int i = 0; i < 150; i++) sim.Adim(1f / 60f, Yuru(new SimVektor2(-1f, 0f)));
            Dogrula(dolu > 1f && sim.JeneratorSarj < dolu, "Alan terk edilince sarj bosalmali");
        }

        private static void CekicYalnizNisanYayiniVururTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            DusmanVarligi on = TekDayanikliDusmanHazirla(sim, 1.5f);
            DusmanVarligi arka = sim.Dusmanlar[1];
            arka.Hayatta = true;
            arka.MaxCan = arka.Can = 500;
            arka.Hiz = 0f;
            arka.Konum = sim.OyuncuKonum + new SimVektor2(0f, -2.0f);
            // Pirpir en yakini vurur (on); arkadaki yalniz cekicten hasar alabilir.
            for (int i = 0; i < 20; i++) sim.Adim(0.02f, HareketNiyeti.Bos);
            Dogrula(on.Can < 500, "Nisandaki dusman vurulmali");
            Dogrula(arka.Can == 500, "Yayin arkasindaki dusman vurulmamali");
            Yakin(sim.OyuncuBakis.Y, 1f, 0.001f, "Karakter hedefe bakmali");
        }

        private static void CekicVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            string kok = "\"id\"\\s*:\\s*\"root\"[^}]*\"";
            string itme = "\"knockback\"\\s*:\\s*\\{[^}]*\"";
            string sayi = "\"\\s*:\\s*([0-9.]+)";
            Yakin(JsonSayiOku(json, kok + "damage" + sayi, "root.damage"), s.CekicHasar, 0.001f, "root.damage");
            Yakin(JsonSayiOku(json, kok + "range" + sayi, "root.range"), s.CekicMenzil, 0.001f, "root.range");
            Yakin(JsonSayiOku(json, kok + "period" + sayi, "root.period"), s.CekicPeriyot, 0.001f, "root.period");
            Yakin(JsonSayiOku(json, itme + "hammer" + sayi, "knockback.hammer"), s.CekicItme, 0.001f, "knockback.hammer");
            Yakin(JsonSayiOku(json, itme + "other" + sayi, "knockback.other"), s.DigerItme, 0.001f, "knockback.other");
            Yakin(JsonSayiOku(json, itme + "seconds" + sayi, "knockback.seconds"), s.ItmeSuresi, 0.001f, "knockback.seconds");
            Yakin(JsonSayiOku(json, itme + "bossFactor" + sayi, "knockback.bossFactor"), s.BossItmeCarpani, 0.001f, "knockback.bossFactor");
        }

        private static void GeriItmeTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            DusmanVarligi hedef = TekDayanikliDusmanHazirla(sim, 1.8f);
            hedef.Hiz = 0.001f;
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 100 && !olaylar.Exists(o => o.Tur == DalgaOlayTuru.CekicSavruldu); i++)
                sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            float once = SimVektor2.Mesafe(sim.OyuncuKonum, hedef.Konum);
            for (int i = 0; i < 8; i++) sim.Adim(0.02f, HareketNiyeti.Bos);
            float sonra = SimVektor2.Mesafe(sim.OyuncuKonum, hedef.Konum);
            Dogrula(sonra - once > 0.4f && sonra - once < 0.8f, "Cekic isabeti dusmani yaklasik 0.5 geri itmeli: " + (sonra - once));
        }

        private static void JeneratorSokDalgasiTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Sabitler.JeneratorTakviyeBit = 0;
            sim.Sabitler.JeneratorTakviyeKosucu = 0;
            sim.Baslat(SilahTuru.KokCekici);
            DusmanVarligi d = TekDayanikliDusmanHazirla(sim, 1f);
            JeneratoreYurut(sim, null);
            d.Konum = sim.JeneratorKonum + new SimVektor2(-2f, 0f);
            d.Hiz = 0.001f;
            d.Can = d.MaxCan = 100000;
            for (int i = 0; i < 200 && !sim.JeneratorTamamlandi; i++) sim.Adim(0.05f, HareketNiyeti.Bos);
            Dogrula(sim.JeneratorTamamlandi, "Jenerator dolmali");
            Dogrula(SimVektor2.Mesafe(d.Konum, sim.JeneratorKonum) > 3.5f, "Sok dalgasi yakindaki dusmani geri itmeli");
        }

        private static void KuzeyOduluTekSeferTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Sabitler.JeneratorTakviyeBit = 0;
            sim.Sabitler.JeneratorTakviyeKosucu = 0;
            sim.Baslat(SilahTuru.KokCekici);
            DusmanVarligi d = TekDayanikliDusmanHazirla(sim, 1f);
            d.Konum = new SimVektor2(-7f, -9f);
            JeneratoreYurut(sim, null);
            for (int i = 0; i < 200 && !sim.JeneratorTamamlandi; i++) sim.Adim(0.05f, HareketNiyeti.Bos);
            if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 300 && sim.Durum == SavasDurumu.DevamEdiyor; i++)
            {
                SimVektor2 fark = sim.OdulKonum - sim.OyuncuKonum;
                HareketNiyeti niyet = fark.Uzunluk > 0.3f ? Yuru(fark.Normalize()) : HareketNiyeti.Bos;
                sim.Adim(0.02f, niyet, olaylar);
            }
            Dogrula(sim.OdulAlindi, "Kuzeydeki odul alinabilmeli");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.OdulAlindi).Count == 1, "Odul tek kez verilmeli");
            Dogrula(sim.Durum == SavasDurumu.KartSecimi, "Odul XP'si seviye atlatmali");
        }

        // Durum elle kurulmaz: düşman otomatik saldırıyla ölür, Mira küreye yürür, mıknatıs toplar.
        private static void GercekXpToplamaSeviyeAtlatirVeUcKartAcarTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            int esik = sim.SonrakiSeviyeXp;
            int toplanan = 0;
            bool araDolum = false;
            bool seviyeOlayi = false;
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();

            for (int adim = 0; adim < 3000 && sim.Durum == SavasDurumu.DevamEdiyor; adim++)
            {
                XpKristali hedef = null;
                for (int i = 0; i < sim.Kristaller.Count; i++)
                {
                    XpKristali k = sim.Kristaller[i];
                    if (!k.Toplandi) { hedef = k; break; }
                }

                HareketNiyeti niyet = HareketNiyeti.Bos;
                if (hedef != null)
                {
                    SimVektor2 yon = (hedef.Konum - sim.OyuncuKonum).Normalize();
                    niyet = new HareketNiyeti(yon, 1f, true, false, SimVektor2.Sifir, SimVektor2.Sifir, SimVektor2.Sifir, 1f);
                }

                olaylar.Clear();
                sim.Adim(1f / 60f, niyet, olaylar);
                for (int i = 0; i < olaylar.Count; i++)
                {
                    if (olaylar[i].Tur == DalgaOlayTuru.XpToplandı) toplanan += olaylar[i].Deger;
                    if (olaylar[i].Tur == DalgaOlayTuru.SeviyeAtlandi) seviyeOlayi = true;
                }
                if (sim.Seviye == 1 && sim.Xp > 0 && sim.Xp < esik) araDolum = true;
            }

            Dogrula(araDolum, "Toplanan XP bari ara degerlerde doldurmali");
            Dogrula(seviyeOlayi && sim.Seviye == 2, "Esik dolunca seviye atlanmali");
            Dogrula(toplanan >= esik && sim.Xp == toplanan - esik, "XP toplanan kristallerden gelmeli");
            Dogrula(sim.Durum == SavasDurumu.KartSecimi && sim.SunulanKartlar.Count == 3, "3 kartlik secim acilmali");
        }

        // Ölümcül temasın olduğu adımda pet/XP sürerse Zafer veya kart seçimi Yenilgi'yi ezer.
        private static void YenilgiKesindirZaferVeKartAcilmazTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            for (int d = 1; d < 5; d++)
            {
                for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos);
            }
            for (int i = 1; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            DusmanVarligi son = sim.Dusmanlar[0];
            son.Konum = sim.OyuncuKonum;
            son.Hiz = 0f;
            son.Can = 1;
            son.TemasHasari = 10000;
            son.SaldiriSoguma = 10f;
            // Aynı adımda hem temas öldürür hem hazır saldırı son düşmanı vurur.
            for (int i = 0; i < 40 && sim.Durum == SavasDurumu.DevamEdiyor; i++) sim.Adim(0.02f, HareketNiyeti.Bos);
            Dogrula(sim.Durum == SavasDurumu.Yenilgi && sim.OyuncuCan == 0, "Olumcul temas Yenilgi olarak kalmali");

            sim.Baslat(SilahTuru.IgneTufegi);
            for (int i = 1; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            son = sim.Dusmanlar[0];
            son.Konum = sim.OyuncuKonum;
            son.Hiz = 0f;
            son.TemasHasari = 10000;
            sim.Kristaller.Add(new XpKristali { Id = 999, Konum = sim.OyuncuKonum, Deger = 100 });
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(sim.Durum == SavasDurumu.Yenilgi && sim.SunulanKartlar.Count == 0, "Yenilgi adiminda kart secimi acilmamali");
            Dogrula(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.SeviyeAtlandi || o.Tur == DalgaOlayTuru.ZaferKazanildi).Count == 0,
                "Yenilgiden sonra olay uretilmemeli");
        }

        private static void KartSonrasiCanVeYeniKosuSenkronTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            int taban = sim.OyuncuMaxCan;
            DusmanVarligi d = sim.Dusmanlar[0];
            d.Konum = sim.OyuncuKonum;
            d.Hiz = 0f;
            sim.Adim(0.02f, HareketNiyeti.Bos);
            int hasarli = sim.OyuncuCan;
            Dogrula(hasarli < taban, "Temas hasari alinmali");

            Sec(sim, "K1");
            Dogrula(sim.OyuncuMaxCan == taban + 25 && sim.OyuncuCan == hasarli + 25, "K1 can ve azami cani birlikte guncellemeli");

            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.OyuncuMaxCan == taban && sim.OyuncuCan == taban && sim.Seviye == 1 && sim.Xp == 0 && sim.DalgaNo == 1,
                "Yeni kosu statlari basa sarmali");
        }

        private static void Calistir(string ad, Action test, ref int gecen)
        {
            try
            {
                test();
                gecen++;
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Test basarisiz [{ad}]: {ex.Message}", ex);
            }
        }

        private static void Dogrula(bool kosul, string mesaj)
        {
            if (!kosul)
            {
                throw new InvalidOperationException(mesaj);
            }
        }

        private static void Yakin(float gercek, float beklenen, float tolerans, string mesaj)
        {
            if (Math.Abs(gercek - beklenen) > tolerans)
            {
                throw new InvalidOperationException($"{mesaj} (beklenen={beklenen:0.####}, gercek={gercek:0.####})");
            }
        }

        private static float JsonSayiOku(string json, string pattern, string alan)
        {
            Match m = Regex.Match(json, pattern, RegexOptions.Singleline);
            Dogrula(m.Success, $"kurallar.json icinde '{alan}' alani bulunamadi.");
            return float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
        }

        private static void KurallarJsonUyumTesti(string kurallarJsonYolu)
        {
            if (string.IsNullOrEmpty(kurallarJsonYolu) || !File.Exists(kurallarJsonYolu))
            {
                return;
            }

            string json = File.ReadAllText(kurallarJsonYolu);
            SavasSabitleri s = SavasSabitleri.Varsayilan();

            Yakin(JsonSayiOku(json, "\"baseHp\"\\s*:\\s*([0-9.]+)", "baseHp"), s.OyuncuCan, 0.001f, "baseHp uyusmuyor");
            Yakin(JsonSayiOku(json, "\"speed\"\\s*:\\s*([0-9.]+)", "speed"), s.OyuncuHiz, 0.001f, "speed uyusmuyor");
            Yakin(JsonSayiOku(json, "\"hurtIFrameSeconds\"\\s*:\\s*([0-9.]+)", "hurtIFrameSeconds"), s.HasarKorumaSuresi, 0.001f, "hurtIFrameSeconds uyusmuyor");
            Yakin(JsonSayiOku(json, "\"id\"\\s*:\\s*\"needle\"[^}]*\"damage\"\\s*:\\s*([0-9.]+)", "needle.damage"), s.IgneHasar, 0.001f, "needle.damage uyusmuyor");
            Yakin(JsonSayiOku(json, "\"id\"\\s*:\\s*\"needle\"[^}]*\"range\"\\s*:\\s*([0-9.]+)", "needle.range"), s.IgneMenzil, 0.001f, "needle.range uyusmuyor");
            Yakin(JsonSayiOku(json, "\"id\"\\s*:\\s*\"needle\"[^}]*\"period\"\\s*:\\s*([0-9.]+)", "needle.period"), s.IgnePeriyot, 0.001f, "needle.period uyusmuyor");
            Yakin(JsonSayiOku(json, "\"Bit\"\\s*:\\s*\\{\\s*\"hp\"\\s*:\\s*([0-9.]+)", "Bit.hp"), s.BitCan, 0.001f, "Bit.hp uyusmuyor");
        }

        private static void SuruklemeYuzde0Testi()
        {
            TekParmakNiyet n = new TekParmakNiyet();
            n.Basla(1, new SimVektor2(100f, 100f), 0f, 160f);

            HareketNiyeti n0 = n.NiyetiTuket();
            Yakin(n0.Buyukluk, 0f, 0.0001f, "0 dp surukleme %0 olmali");
            Dogrula(n0.Yon.UzunlukKare < 1e-6f, "0 dp yon sifir olmali");

            n.Tasi(1, new SimVektor2(105.9f, 100f), 160f);
            HareketNiyeti n59 = n.NiyetiTuket();
            Yakin(n59.Buyukluk, 0f, 0.0001f, "5.9 dp olu alan icinde %0 olmali");
        }

        private static void SuruklemeYuzde50Testi()
        {
            TekParmakNiyet n = new TekParmakNiyet();
            n.Basla(1, new SimVektor2(100f, 100f), 0f, 320f); // 2 px = 1 dp
            n.Tasi(1, new SimVektor2(154f, 100f), 320f);     // 27 dp => (27 - 6) / (48 - 6) = 0.50

            HareketNiyeti niyet = n.NiyetiTuket();
            Yakin(niyet.Buyukluk, 0.5f, 0.01f, "27 dp surukleme %50 olmali");
            Yakin(niyet.Yon.X, 1f, 0.001f, "Yon +X olmali");
            Yakin(niyet.Yon.Y, 0f, 0.001f, "Yon Y sifir olmali");
        }

        private static void SuruklemeYuzde100VeMerkezTakibiTesti()
        {
            TekParmakNiyet n = new TekParmakNiyet();
            n.Basla(1, new SimVektor2(0f, 0f), 0f, 160f);
            n.Tasi(1, new SimVektor2(48f, 0f), 160f);
            HareketNiyeti n48 = n.NiyetiTuket();
            Yakin(n48.Buyukluk, 1f, 0.001f, "48 dp tam hiz (%100) olmali");

            n.Tasi(1, new SimVektor2(96f, 0f), 160f);
            HareketNiyeti n96 = n.NiyetiTuket();
            Yakin(n96.Buyukluk, 1f, 0.001f, "96 dp tam hiz (%100) olmali");
            Yakin(n96.MerkezPx.X, 48f, 0.01f, "Dinamik merkez parmagi 48 dp geriden takip etmeli");
        }

        private static void ParmakKalkincaAnindaDurusTesti()
        {
            TekParmakNiyet n = new TekParmakNiyet();
            OdaSimulasyonu sim = new OdaSimulasyonu();

            n.Basla(1, new SimVektor2(0f, 0f), 0f, 160f);
            n.Tasi(1, new SimVektor2(48f, 0f), 160f);
            sim.Adim(0.02f, n.NiyetiTuket());
            Dogrula(sim.Oyuncu.Hiz.Uzunluk > 4f, "Suruklerken oyuncu tam hiza ulasmali");

            n.Bitir(1, new SimVektor2(48f, 0f), 0.30f, 160f);
            HareketNiyeti dur = n.NiyetiTuket();
            Yakin(dur.Buyukluk, 0f, 0.0001f, "Parmak kalkinca buyukluk 0 olmali");
            sim.Adim(0.02f, dur);
            Yakin(sim.Oyuncu.Hiz.Uzunluk, 0f, 0.0001f, "Parmak kalkinca oyuncu hizi aninda 0 olmali");
        }

        private static void KisaDokunmaAyrimiTesti()
        {
            TekParmakNiyet n = new TekParmakNiyet();
            n.Basla(1, new SimVektor2(50f, 50f), 1.0f, 160f);
            n.Tasi(1, new SimVektor2(52f, 51f), 160f);
            n.Bitir(1, new SimVektor2(52f, 51f), 1.12f, 160f);

            HareketNiyeti ilk = n.NiyetiTuket();
            Dogrula(ilk.KisaDokunmaOldu, "180 ms alti ve <6 dp birakma kisa dokunma sayilmali");
            Yakin(ilk.Buyukluk, 0f, 0.0001f, "Kisa dokunmada hareket olmamali");

            HareketNiyeti ikinci = n.NiyetiTuket();
            Dogrula(!ikinci.KisaDokunmaOldu, "Kisa dokunma bayragi tek kez tuketilmeli");
        }

        private static void IkinciParmakYonuCalmazTesti()
        {
            TekParmakNiyet n = new TekParmakNiyet();
            n.Basla(1, new SimVektor2(0f, 0f), 0f, 160f);
            n.Tasi(1, new SimVektor2(48f, 0f), 160f);

            // Ikinci parmak sola surukleyip birakiyor
            n.Basla(2, new SimVektor2(200f, 0f), 0.05f, 160f);
            n.Tasi(2, new SimVektor2(100f, 0f), 160f);
            n.Bitir(2, new SimVektor2(100f, 0f), 0.10f, 160f);

            HareketNiyeti niyet = n.NiyetiTuket();
            Dogrula(niyet.Surukleniyor, "Birinci parmak aktif kalmali");
            Yakin(niyet.Yon.X, 1f, 0.001f, "Ikinci parmak yonu calmamali");
            Yakin(niyet.Buyukluk, 1f, 0.001f, "Birinci parmak buyuklugu degismemeli");
        }

        private static void FareVeDokunmaBirebirNiyetTesti()
        {
            TekParmakNiyet dokunma = new TekParmakNiyet();
            TekParmakNiyet fare = new TekParmakNiyet();

            dokunma.Basla(7, new SimVektor2(120f, 300f), 0f, 240f);
            dokunma.Tasi(7, new SimVektor2(160f, 340f), 240f);

            fare.Basla(-1, new SimVektor2(120f, 300f), 0f, 240f);
            fare.Tasi(-1, new SimVektor2(160f, 340f), 240f);

            HareketNiyeti nd = dokunma.NiyetiTuket();
            HareketNiyeti nf = fare.NiyetiTuket();

            Yakin(nd.Yon.X, nf.Yon.X, 0.00001f, "Fare ve dokunma Yon.X birebir ayni olmali");
            Yakin(nd.Yon.Y, nf.Yon.Y, 0.00001f, "Fare ve dokunma Yon.Y birebir ayni olmali");
            Yakin(nd.Buyukluk, nf.Buyukluk, 0.00001f, "Fare ve dokunma Buyukluk birebir ayni olmali");
        }

        private static void KenarSiniriTitremesizKilitTesti()
        {
            OdaSimulasyonu sim = new OdaSimulasyonu();
            float sinirX = sim.Sabitler.ArenaYariGenislik - sim.Sabitler.OyuncuYaricap;
            float sinirY = sim.Sabitler.ArenaYariDerinlik - sim.Sabitler.OyuncuYaricap;

            SimVektor2[] yonler =
            {
                new SimVektor2(1f, 0f),
                new SimVektor2(-1f, 0f),
                new SimVektor2(0f, 1f),
                new SimVektor2(0f, -1f)
            };

            foreach (SimVektor2 yon in yonler)
            {
                sim.Sifirla();
                HareketNiyeti n = new HareketNiyeti(yon, 1f, true, false, SimVektor2.Sifir, SimVektor2.Sifir, SimVektor2.Sifir, 1f);
                SimVektor2 onceki = sim.Oyuncu.Konum;
                bool siniraUlasti = false;

                for (int i = 0; i < 180; i++)
                {
                    sim.Adim(1f / 60f, n);
                    Dogrula(Math.Abs(sim.Oyuncu.Konum.X) <= sinirX + 0.0001f, "Oyuncu X sinirini asti");
                    Dogrula(Math.Abs(sim.Oyuncu.Konum.Y) <= sinirY + 0.0001f, "Oyuncu Y sinirini asti");

                    bool sinirda = Math.Abs(sim.Oyuncu.Konum.X - Math.Sign(yon.X) * sinirX) < 0.0001f && Math.Abs(yon.X) > 0.5f
                        || Math.Abs(sim.Oyuncu.Konum.Y - Math.Sign(yon.Y) * sinirY) < 0.0001f && Math.Abs(yon.Y) > 0.5f;
                    if (sinirda)
                    {
                        if (siniraUlasti)
                        {
                            Yakin(sim.Oyuncu.Konum.X, onceki.X, 0.00001f, "Kenarda X titremesi olmamali");
                            Yakin(sim.Oyuncu.Konum.Y, onceki.Y, 0.00001f, "Kenarda Y titremesi olmamali");
                        }
                        siniraUlasti = true;
                    }
                    onceki = sim.Oyuncu.Konum;
                }
                Dogrula(siniraUlasti, "Oyuncu 2 saniyede sinira ulasmali");
            }
        }

        private static void BitTekIsabetteOlurVeTekrarTetiklenmezTesti()
        {
            OdaSimulasyonu sim = new OdaSimulasyonu();
            sim.Bit.Konum = sim.Oyuncu.Konum + new SimVektor2(0f, 5.0f);

            List<SimulasyonOlayi> olaylar = new List<SimulasyonOlayi>();
            sim.Adim(0.016f, HareketNiyeti.Bos, olaylar);

            Dogrula(!sim.Bit.Hayatta, "Bit tek Igne isabetinde (12/12) olmali");
            Dogrula(sim.Bit.Can == 0, "Bit cani 0 olmali");
            Dogrula(sim.AtesSayisi == 1, "Ates sayisi 1 olmali");
            Dogrula(sim.BitOlumSayisi == 1, "Bit olum sayisi 1 olmali");

            int olumOlayi = 0;
            foreach (SimulasyonOlayi o in olaylar)
            {
                if (o.Tur == SimulasyonOlayTuru.BitOldu) olumOlayi++;
            }
            Dogrula(olumOlayi == 1, "BitOldu olayi tam 1 kez uretilmeli");

            olaylar.Clear();
            for (int i = 0; i < 60; i++)
            {
                sim.Adim(0.016f, HareketNiyeti.Bos, olaylar);
            }
            Dogrula(olaylar.Count == 0, "Olu Bit icin yeni olay uretilmemeli");
            Dogrula(sim.AtesSayisi == 1, "Olu Bit icin tekrar ates edilmemeli");
        }

        private static void HareketVeAtesBirbiriniKesmezTesti()
        {
            OdaSimulasyonu sim = new OdaSimulasyonu();
            sim.Bit.Konum = sim.Oyuncu.Konum + new SimVektor2(0f, 4.5f);
            float baslangicX = sim.Oyuncu.Konum.X;
            float dt = 0.02f;

            HareketNiyeti sagTam = new HareketNiyeti(SimVektor2.Sag, 1f, true, false, SimVektor2.Sifir, SimVektor2.Sifir, SimVektor2.Sifir, 1f);
            List<SimulasyonOlayi> olaylar = new List<SimulasyonOlayi>();
            sim.Adim(dt, sagTam, olaylar);

            Dogrula(sim.AtesSayisi == 1, "Hareket ederken otomatik ates calismali");
            Yakin(sim.Oyuncu.Konum.X, baslangicX + sim.Sabitler.OyuncuHiz * dt, 0.0001f, "Ates hareketi kesmemeli");
        }

        private static void TemasHasariVeKorumaSuresiTesti()
        {
            OdaSimulasyonu sim = new OdaSimulasyonu();
            sim.Oyuncu.AtesSogumaKalan = 10f; // Sadece temas testi
            sim.Bit.Konum = sim.Oyuncu.Konum + new SimVektor2(0f, 0.2f);

            sim.Adim(0.016f, HareketNiyeti.Bos);
            Dogrula(sim.Oyuncu.Can == sim.Sabitler.OyuncuCan - sim.Sabitler.BitTemasHasar, "Ilk temasta 6 hasar alinmali");

            for (int i = 0; i < 10; i++)
            {
                sim.Adim(0.02f, HareketNiyeti.Bos);
            }
            Dogrula(sim.Oyuncu.Can == sim.Sabitler.OyuncuCan - sim.Sabitler.BitTemasHasar, "Koruma suresi (0.65 sn) icinde tekrar hasar alinmamali");

            sim.Adim(0.05f, HareketNiyeti.Bos);
            // Kalan sureyi tamamla
            for (int i = 0; i < 10; i++)
            {
                sim.Adim(0.05f, HareketNiyeti.Bos);
            }
            Dogrula(sim.Oyuncu.Can == sim.Sabitler.OyuncuCan - 2 * sim.Sabitler.BitTemasHasar, "Koruma bitince temas tekrar hasar vermeli");
        }

        private static void DeterministikTekrarlanabilirlikVeSifirlamaTesti()
        {
            OdaSimulasyonu a = new OdaSimulasyonu();
            OdaSimulasyonu b = new OdaSimulasyonu();

            for (int i = 0; i < 100; i++)
            {
                SimVektor2 yon = i < 40 ? new SimVektor2(0.6f, 0.8f).Normalize() : new SimVektor2(-1f, 0f);
                HareketNiyeti n = new HareketNiyeti(yon, i < 80 ? 0.8f : 0f, i < 80, false, SimVektor2.Sifir, SimVektor2.Sifir, SimVektor2.Sifir, 1f);
                a.Adim(0.02f, n);
                b.Adim(0.02f, n);
            }

            Dogrula(a.Oyuncu.Konum.Equals(b.Oyuncu.Konum), "Ayni girdi dizisi ayni oyuncu konumunu uretmeli");
            Dogrula(a.Bit.Konum.Equals(b.Bit.Konum), "Ayni girdi dizisi ayni Bit konumunu uretmeli");
            Dogrula(a.Bit.Hayatta == b.Bit.Hayatta, "Ayni girdi dizisi ayni Bit durumunu uretmeli");
            Dogrula(a.AtesSayisi == b.AtesSayisi, "Ayni girdi dizisi ayni ates sayisini uretmeli");

            a.Sifirla();
            Dogrula(a.Bit.Hayatta && a.Bit.Can == a.Sabitler.BitCan, "Sifirla Bit durumunu basa sarmali");
            Dogrula(a.Oyuncu.Can == a.Sabitler.OyuncuCan && a.AtesSayisi == 0, "Sifirla oyuncu durumunu basa sarmali");
        }

        private static void BesDalgaVeBossOlusumTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            Dogrula(sim.DalgaNo == 1 && sim.Dusmanlar.Count == 12, "Dalga 1 icinde 12 Bit olmali");

            for (int d = 1; d < 5; d++)
            {
                for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos);
                Dogrula(sim.DalgaNo == d + 1, $"Dalga {d + 1} acilmali");
            }

            bool bossVar = false;
            foreach (DusmanVarligi v in sim.Dusmanlar) if (v.Tur == DusmanTuru.Tokmak) bossVar = true;
            Dogrula(bossVar, "Dalga 5 icinde Tokmak Boss olmali");
        }

        private static void IlkKartTeklifiK1N1P1Testi()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.Durum == SavasDurumu.KartSecimi, "Kart secimi durumu acilmali");
            Dogrula(sim.SunulanKartlar.Count == 3, "3 kart sunulmali");
            Dogrula(sim.SunulanKartlar[0].Id == "K1" && sim.SunulanKartlar[1].Id == "N1" && sim.SunulanKartlar[2].Id == "P1", "Ilk teklif K1, N1, P1 olmali");
        }

        private static void KartEtkileriUygulanirTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            int oncekiCan = sim.OyuncuMaxCan;
            sim.ZorlaKartTeklifiAc();
            sim.KartSec("K1");
            Dogrula(sim.OyuncuMaxCan == oncekiCan + 25 && sim.Durum == SavasDurumu.DevamEdiyor, "K1 maks cani 25 artirmali");

            sim.ZorlaKartTeklifiAc();
            sim.KartSec("N1");
            Dogrula(sim.SaldiriHizCarpani > 1.19f, "N1 saldiri hizini artirmali");
        }

        private static void Sec(DalgaSavasSimulasyonu sim, params string[] kartlar)
        {
            foreach (string id in kartlar)
            {
                sim.ZorlaKartTeklifiAc();
                sim.KartSec(id);
                Dogrula(sim.KartSecildiMi(id), $"{id} secilebilmeli");
            }
        }

        private static string TeklifKimlikleri(DalgaSavasSimulasyonu sim)
        {
            List<string> ids = new List<string>();
            foreach (KartVerisi k in sim.SunulanKartlar) ids.Add(k.Id);
            return string.Join(",", ids);
        }

        // kurallar.json ile ayni klasordeki kartlar.json: kimlik, on kosul ve yenileme hakki kilidi.
        private static void KartVerisiTasarimUyumTesti(string kurallarJsonYolu)
        {
            string klasor = string.IsNullOrEmpty(kurallarJsonYolu) ? "TasarimVerisi" : Path.GetDirectoryName(kurallarJsonYolu);
            string kartlar = File.ReadAllText(Path.Combine(klasor, "kartlar.json"));
            string kurallar = File.ReadAllText(Path.Combine(klasor, "kurallar.json"));

            foreach (KartVerisi k in DalgaSavasSimulasyonu.TumKartlar)
            {
                Match m = Regex.Match(kartlar, "\"id\"\\s*:\\s*\"" + k.Id + "\".*?\"requires\"\\s*:\\s*\\[\\s*(?:\"(\\w+)\")?\\s*\\]", RegexOptions.Singleline);
                Dogrula(m.Success, $"{k.Id} kartlar.json icinde olmali");
                string gerekli = m.Groups[1].Success ? m.Groups[1].Value : null;
                Dogrula(gerekli == k.Gerekli, $"{k.Id} on kosulu kartlar.json ile ayni olmali");
            }

            SavasSabitleri sabit = SavasSabitleri.Varsayilan();
            Yakin(sabit.KosuYenilemeHakki, JsonSayiOku(kurallar, "\"maxRerollsPerRun\"\\s*:\\s*(\\d+)", "maxRerollsPerRun"), 0f, "Yenileme hakki");
        }

        private static void KartHavuzuYasallikVeTukenmeTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            HashSet<string> secilen = new HashSet<string>();
            for (int tur = 0; tur < DalgaSavasSimulasyonu.TumKartlar.Length; tur++)
            {
                sim.ZorlaKartTeklifiAc();
                Dogrula(sim.Durum == SavasDurumu.KartSecimi && sim.SunulanKartlar.Count > 0, "Havuz bitmeden teklif acilmali");
                HashSet<string> teklif = new HashSet<string>();
                foreach (KartVerisi k in sim.SunulanKartlar)
                {
                    Dogrula(teklif.Add(k.Id), "Teklifte ayni kart iki kez olamaz");
                    Dogrula(!secilen.Contains(k.Id), "Secilmis kart yeniden sunulamaz");
                    Dogrula(k.Gerekli == null || secilen.Contains(k.Gerekli), $"{k.Id} on kosulsuz sunulamaz");
                }
                if (tur == 1) Dogrula(teklif.Contains("M1"), "Ikinci teklifte M1 garanti olmali");
                string ilk = sim.SunulanKartlar[0].Id;
                sim.KartSec(ilk);
                secilen.Add(ilk);
            }

            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.Durum == SavasDurumu.DevamEdiyor && sim.SunulanKartlar.Count == 0, "Havuz bitince secim ekrani acilmamali");
        }

        private static void YenilemeYeniKartGetirirVeBirKezCalisirTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            Dogrula(!sim.KartlariYenile(), "Secim disinda yenileme calismamali");

            sim.ZorlaKartTeklifiAc();
            string once = TeklifKimlikleri(sim);
            Dogrula(sim.KalanYenileme == 1 && sim.KartlariYenile(), "Ilk yenileme calismali");
            Dogrula(sim.KalanYenileme == 0 && sim.SunulanKartlar.Count == 3, "Yenileme hakki dusmeli, 3 kart kalmali");
            Dogrula(sim.Durum == SavasDurumu.KartSecimi, "Yenileme secimi kapatmamali");

            bool yeniKart = false;
            foreach (KartVerisi k in sim.SunulanKartlar) if (!once.Contains(k.Id)) yeniKart = true;
            Dogrula(yeniKart, "Yenileme en az bir yeni kart getirmeli");

            string sonra = TeklifKimlikleri(sim);
            Dogrula(!sim.KartlariYenile() && TeklifKimlikleri(sim) == sonra, "Ikinci yenileme islevsiz olmali");

            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.KalanYenileme == 1, "Yeni kosuda hak geri gelmeli");
        }

        private static void DereceliYenilemeKapaliTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu { DereceliMod = true };
            sim.ZorlaKartTeklifiAc();
            string once = TeklifKimlikleri(sim);
            Dogrula(!sim.YenilenebilirMi && !sim.KartlariYenile(), "Derecelide yenileme calismamali");
            Dogrula(TeklifKimlikleri(sim) == once && sim.KalanYenileme == 1, "Derecelide teklif degismemeli");
        }

        private static void YenilemeDeterministikTesti()
        {
            DalgaSavasSimulasyonu a = new DalgaSavasSimulasyonu();
            DalgaSavasSimulasyonu b = new DalgaSavasSimulasyonu();
            foreach (DalgaSavasSimulasyonu s in new[] { a, b })
            {
                Sec(s, "K1");
                s.ZorlaKartTeklifiAc();
                s.KartlariYenile();
            }
            Dogrula(TeklifKimlikleri(a) == TeklifKimlikleri(b), "Ayni gecmis ayni yenilemeyi vermeli");
        }

        private static void IkizDarbeKartlaAcilirTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            Sec(sim, "P1", "M1", "M2");
            Dogrula(!sim.IkizDarbeAcar("P2"), "3 M karti olmadan P2 etiketi cikmamali");
            Sec(sim, "M3");
            Dogrula(sim.IkizDarbeAcar("P2") && !sim.IkizDarbeAktif, "P1 M1 M2 M3 sonrasi P2 birlesimi acar");
            Dogrula(!sim.IkizDarbeAcar("N1"), "Ilgisiz kart etiket almamali");
            Sec(sim, "P2");
            Dogrula(sim.IkizDarbeAktif, "P2 secilince Ikiz Darbe acilmali");
            Dogrula(!sim.IkizDarbeAcar("P4"), "Acik birlesim icin etiket tekrarlanmamali");
        }

        private static void IlkImzaKilitlenirTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            Sec(sim, "M1", "M2", "M3", "N1", "N2", "P1");
            Dogrula(!sim.IkizDarbeAcar("P2"), "Once MN kilitlendiyse MP etiketi cikmamali");
            Sec(sim, "P2");
            Dogrula(!sim.IkizDarbeAktif, "Ilk imza kilitli kalmali");
        }

        private static void KeskinKanatUcuncuSaldiridaIkinciHedefTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            Sec(sim, "P1", "P2");
            for (int i = 0; i < sim.Dusmanlar.Count; i++)
            {
                DusmanVarligi d = sim.Dusmanlar[i];
                d.Hayatta = i < 2;
                if (i >= 2) continue;
                d.MaxCan = d.Can = 5000;
                d.Hiz = 0f;
                // Cekic menzili disinda, pet menzili icinde.
                d.Konum = sim.OyuncuKonum + new SimVektor2(i == 0 ? -1f : 1f, 5f + i * 0.5f);
            }

            List<int> atisSayilari = new List<int>();
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            for (int adim = 0; adim < 200 && atisSayilari.Count < 3; adim++)
            {
                olaylar.Clear();
                sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
                int say = olaylar.FindAll(o => o.Tur == DalgaOlayTuru.PetAtesEdildi).Count;
                if (say > 0) atisSayilari.Add(say);
            }
            Dogrula(atisSayilari.Count == 3 && atisSayilari[0] == 1 && atisSayilari[1] == 1 && atisSayilari[2] == 2,
                "Yalniz 3. pet saldirisi ikinci hedefe de vurmali");
        }

        private static void BossUyariEnAz850MsTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            for (int d = 1; d < 5; d++)
            {
                for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos);
            }
            DusmanVarligi boss = sim.Dusmanlar.Find(x => x.Tur == DusmanTuru.Tokmak);
            Dogrula(boss != null, "Boss bulunmali");
            boss.SaldiriSoguma = 0f;
            boss.Konum = sim.OyuncuKonum + new SimVektor2(0f, 3.0f);
            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            sim.Adim(0.02f, HareketNiyeti.Bos, olaylar);
            Dogrula(boss.SaldiriHazirliyor && boss.UyariSuresi >= 0.85f, "Boss uyarisi en az 0.85 sn olmali");
        }

        private static void ZaferOduluYuzPolenTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            for (int d = 1; d < 5; d++)
            {
                for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
                sim.Adim(0.02f, HareketNiyeti.Bos);
            }
            for (int i = 0; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            sim.Adim(0.02f, HareketNiyeti.Bos);
            Dogrula(sim.Durum == SavasDurumu.Zafer && sim.KazanilanPolen == 100, "5. dalga sonunda Zafer ve +100 Polen verilmeli");
        }

        private static DusmanVarligi TekDayanikliDusmanHazirla(DalgaSavasSimulasyonu sim, float mesafeY)
        {
            DusmanVarligi hedef = sim.Dusmanlar[0];
            for (int i = 1; i < sim.Dusmanlar.Count; i++)
            {
                sim.Dusmanlar[i].Hayatta = false;
            }
            hedef.Hayatta = true;
            hedef.MaxCan = 500;
            hedef.Can = 500;
            hedef.Hiz = 0f;
            hedef.Konum = sim.OyuncuKonum + new SimVektor2(0f, mesafeY);
            return hedef;
        }

        private static void KokCekiciTemas180MsVeIkizDarbeCiftYayTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Silah = SilahTuru.KokCekici;
            sim.IkizDarbeAyarla(true);
            TekDayanikliDusmanHazirla(sim, 1.8f);

            const float dt = 0.01f;
            float t = 0f;
            int aktifYay = 0;
            int[] yankiSayisi = new int[5];
            float[] hazirZamani = new float[5];
            float[] savrulmaZamani = new float[5];
            float[] yankiZamani = new float[5];
            int[] yankiDeger = new int[5];
            bool[] yankiKritik = new bool[5];
            bool[] hazirKritik = new bool[5];
            int[] yankiAnindaSayac = new int[5];
            float dorduncuYaySonrasiSure = 0f;
            bool dorduncuSavruldu = false;

            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            while (t < 6.0f && !(dorduncuSavruldu && dorduncuYaySonrasiSure >= 0.55f))
            {
                olaylar.Clear();
                t += dt;
                sim.Adim(dt, HareketNiyeti.Bos, olaylar);

                for (int i = 0; i < olaylar.Count; i++)
                {
                    DalgaOlayi o = olaylar[i];
                    if (o.Tur == DalgaOlayTuru.CekicHazirlandi)
                    {
                        aktifYay = o.Deger;
                        if (aktifYay >= 1 && aktifYay <= 4)
                        {
                            hazirZamani[aktifYay] = t;
                            hazirKritik[aktifYay] = o.Kritik;
                        }
                    }
                    else if (o.Tur == DalgaOlayTuru.CekicSavruldu)
                    {
                        if (aktifYay >= 1 && aktifYay <= 4)
                        {
                            savrulmaZamani[aktifYay] = t;
                        }
                        if (aktifYay == 4)
                        {
                            dorduncuSavruldu = true;
                        }
                    }
                    else if (o.Tur == DalgaOlayTuru.IkizDarbeYankisi)
                    {
                        if (aktifYay >= 1 && aktifYay <= 4)
                        {
                            yankiSayisi[aktifYay]++;
                            yankiZamani[aktifYay] = t;
                            yankiDeger[aktifYay] = o.Deger;
                            yankiKritik[aktifYay] = o.Kritik;
                            yankiAnindaSayac[aktifYay] = sim.CekicYaySayaci;
                        }
                    }
                }

                if (dorduncuSavruldu)
                {
                    dorduncuYaySonrasiSure += dt;
                }
            }

            Dogrula(dorduncuSavruldu, "4 cekic yayi tamamlanmali");
            Dogrula(yankiSayisi[1] == 0 && !hazirKritik[1], "1. yayda yanki uretilmemeli");
            Dogrula(yankiSayisi[2] == 1 && hazirKritik[2], "2. yayda tek yanki uretilmeli");
            Yakin(savrulmaZamani[2] - hazirZamani[2], 0.180f, 0.025f, "2. yayda temas ~180 ms olmali");
            Yakin(yankiZamani[2] - savrulmaZamani[2], 0.250f, 0.025f, "2. yayda yanki temastan ~250 ms sonra olmali");
            Yakin(yankiZamani[2] - hazirZamani[2], 0.430f, 0.030f, "2. yayda yanki hazirliktan ~430 ms sonra olmali");
            Dogrula(yankiDeger[2] == 14, "Ikiz Darbe yankisi degeri 14 olmali");
            Dogrula(!yankiKritik[2], "Ikiz Darbe yankisi kritik olmamali");
            Dogrula(yankiAnindaSayac[2] == 2, "CekicYaySayaci yankida artmamali");
            Dogrula(yankiSayisi[3] == 0, "3. yayda yanki uretilmemeli");
            Dogrula(yankiSayisi[4] == 1 && yankiDeger[4] == 14, "4. yayda tek 14 hasarli yanki uretilmeli");
        }

        private static void KokCekiciBosSavurusYankiUretmezTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Silah = SilahTuru.KokCekici;
            sim.IkizDarbeAyarla(true);
            DusmanVarligi hedef = TekDayanikliDusmanHazirla(sim, 1.8f);

            const float dt = 0.01f;
            float t = 0f;
            bool ikinciYayBasladi = false;
            bool ikinciSavrulmaGeldi = false;
            int ikinciSavrulmaDeger = -1;
            int yankiSayisi = 0;
            float takipSuresi = 0f;

            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            while (t < 4.0f && takipSuresi < 0.6f)
            {
                olaylar.Clear();
                t += dt;
                sim.Adim(dt, HareketNiyeti.Bos, olaylar);

                for (int i = 0; i < olaylar.Count; i++)
                {
                    DalgaOlayi o = olaylar[i];
                    if (o.Tur == DalgaOlayTuru.CekicHazirlandi && o.Deger == 2)
                    {
                        ikinciYayBasladi = true;
                        hedef.Konum = new SimVektor2(50f, 50f);
                    }
                    else if (ikinciYayBasladi && o.Tur == DalgaOlayTuru.CekicSavruldu && !ikinciSavrulmaGeldi)
                    {
                        ikinciSavrulmaGeldi = true;
                        ikinciSavrulmaDeger = o.Deger;
                    }
                    else if (o.Tur == DalgaOlayTuru.IkizDarbeYankisi)
                    {
                        yankiSayisi++;
                    }
                }

                if (ikinciYayBasladi)
                {
                    takipSuresi += dt;
                }
            }

            Dogrula(ikinciYayBasladi && ikinciSavrulmaGeldi, "2. yay hazirlanip savrulmali");
            Dogrula(ikinciSavrulmaDeger == 0, "Bos savurusta CekicSavruldu degeri 0 olmali");
            Dogrula(yankiSayisi == 0, "Bos savurustan sonraki 0.6 sn boyunca yanki uretilmemeli");
        }

        private static void IkizDarbeKapaliykenYankiCikmazTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            sim.Silah = SilahTuru.KokCekici;
            sim.IkizDarbeAyarla(false);
            TekDayanikliDusmanHazirla(sim, 1.8f);

            const float dt = 0.01f;
            float t = 0f;
            int hazirSayisi = 0;
            int savrulmaSayisi = 0;
            int yankiSayisi = 0;
            float ekSure = 0f;

            List<DalgaOlayi> olaylar = new List<DalgaOlayi>();
            while (t < 4.0f && !(savrulmaSayisi >= 2 && ekSure >= 0.6f))
            {
                olaylar.Clear();
                t += dt;
                sim.Adim(dt, HareketNiyeti.Bos, olaylar);

                for (int i = 0; i < olaylar.Count; i++)
                {
                    DalgaOlayi o = olaylar[i];
                    if (o.Tur == DalgaOlayTuru.CekicHazirlandi) hazirSayisi++;
                    else if (o.Tur == DalgaOlayTuru.CekicSavruldu) savrulmaSayisi++;
                    else if (o.Tur == DalgaOlayTuru.IkizDarbeYankisi) yankiSayisi++;
                }

                if (savrulmaSayisi >= 2)
                {
                    ekSure += dt;
                }
            }

            Dogrula(hazirSayisi >= 2 && savrulmaSayisi >= 2, "En az 2 ardisik cekic yayi tamamlanmali");
            Dogrula(yankiSayisi == 0, "Ikiz Darbe kapaliyken hic yanki uretilmemeli");
        }

        private static void DekorEngelCarpismaTesti()
        {
            DalgaSavasSimulasyonu sim = new DalgaSavasSimulasyonu();
            ArenaEngeli sandik = ArenaEngeli.Kutu(new SimVektor2(0f, 0.2f), 0.75f, 0.65f);
            ArenaEngeli saksi = ArenaEngeli.Daire(new SimVektor2(-3.2f, 0.2f), 0.72f);
            sim.ArenaYariGenislik = 5.2f;
            sim.ArenaYariDerinlik = 7.6f;
            sim.EngelleriAyarla(new[] { sandik, saksi });
            sim.Baslat(SilahTuru.KokCekici);
            sim.IkizDarbeAyarla(true);

            // Spawn kontrolü: hiçbir düşman engel içinde doğmamalı
            for (int i = 0; i < sim.Dusmanlar.Count; i++)
            {
                DusmanVarligi d = sim.Dusmanlar[i];
                bool sandikIcinde = Math.Abs(d.Konum.X - sandik.Merkez.X) < sandik.YariGenislik + d.Yaricap - 0.02f
                    && Math.Abs(d.Konum.Y - sandik.Merkez.Y) < sandik.YariDerinlik + d.Yaricap - 0.02f;
                Dogrula(!sandikIcinde, $"Dusman {d.Id} sandik icinde dogmamali");
                Dogrula(SimVektor2.Mesafe(d.Konum, saksi.Merkez) >= saksi.YariGenislik + d.Yaricap - 0.02f, $"Dusman {d.Id} saksi icinde dogmamali");
            }

            // Oyuncuyu sandığa doğru sürükle -> içeri girememeli
            HareketNiyeti yukari = new HareketNiyeti(SimVektor2.Ileri, 1f, true, false, SimVektor2.Sifir, SimVektor2.Sifir, SimVektor2.Sifir, 1f);
            for (int i = 0; i < 60; i++)
            {
                sim.Adim(1f / 60f, yukari);
                bool icerde = Math.Abs(sim.OyuncuKonum.X - sandik.Merkez.X) < sandik.YariGenislik + sim.Sabitler.OyuncuYaricap - 0.02f
                    && Math.Abs(sim.OyuncuKonum.Y - sandik.Merkez.Y) < sandik.YariDerinlik + sim.Sabitler.OyuncuYaricap - 0.02f;
                Dogrula(!icerde, "Oyuncu sandik icine girememeli");
            }

            // Bit'i sandığın arkasına koy, oyuncuya doğru ilerlerken engelin içine girmeden etrafından dolanmalı
            DusmanVarligi bit = sim.Dusmanlar[0];
            for (int i = 1; i < sim.Dusmanlar.Count; i++) sim.Dusmanlar[i].Hayatta = false;
            bit.Hayatta = true;
            bit.MaxCan = 500;
            bit.Can = 500;
            bit.Konum = new SimVektor2(0.05f, 3.2f);
            float basMesafe = SimVektor2.Mesafe(bit.Konum, sim.OyuncuKonum);

            for (int i = 0; i < 150; i++)
            {
                sim.Adim(1f / 60f, HareketNiyeti.Bos);
                bool bitIcerde = Math.Abs(bit.Konum.X - sandik.Merkez.X) < sandik.YariGenislik + bit.Yaricap - 0.02f
                    && Math.Abs(bit.Konum.Y - sandik.Merkez.Y) < sandik.YariDerinlik + bit.Yaricap - 0.02f;
                Dogrula(!bitIcerde, "Bit sandik icine girememeli");
                Dogrula(SimVektor2.Mesafe(bit.Konum, saksi.Merkez) >= saksi.YariGenislik + bit.Yaricap - 0.02f, "Bit saksi icine girememeli");
            }

            float sonMesafe = SimVektor2.Mesafe(bit.Konum, sim.OyuncuKonum);
            Dogrula(sonMesafe < basMesafe - 0.5f, "Bit sandigin etrafindan dolanip oyuncuya yaklasmali");
        }
    }
}


using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Fide Tezgâhı Adım 3: Yay Bıçağı, Hilal, İkiz Darbe, kart teklifi ve silah zekâsı.
    public static partial class SimulasyonDogrulama
    {
        private static void EvrimTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("EvrimVerisiUyumTesti", () => EvrimVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("EvrimSenaryolariTasarimUyumTesti", () => EvrimSenaryolariTasarimUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("YayAcisiUzunSapVeAgirlikTesti", YayAcisiUzunSapVeAgirlikTesti, ref gecen);
            Calistir("HilalUcuncuYaydaTamTurTesti", HilalUcuncuYaydaTamTurTesti, ref gecen);
            Calistir("IkizDarbeYalnizIkinciYaydaTesti", IkizDarbeYalnizIkinciYaydaTesti, ref gecen);
            Calistir("SuruBagiDorduncuSaldiridaYavruTesti", SuruBagiDorduncuSaldiridaYavruTesti, ref gecen);
            Calistir("SuruBagiTekAnaEvrimTesti", SuruBagiTekAnaEvrimTesti, ref gecen);
            Calistir("PirpirYalnizP1IleSahayaInerTesti", PirpirYalnizP1IleSahayaInerTesti, ref gecen);
            Calistir("TeklifKopyasizVeYasalTesti", TeklifKopyasizVeYasalTesti, ref gecen);
            Calistir("TeklifAktifYoluIlerletirTesti", TeklifAktifYoluIlerletirTesti, ref gecen);
            Calistir("YolSabitlemeVeYenilemeTesti", YolSabitlemeVeYenilemeTesti, ref gecen);
            Calistir("DusukCandaSavunmaKartiTesti", DusukCandaSavunmaKartiTesti, ref gecen);
            Calistir("DorduncuSecimdeEvrimYoluTesti", DorduncuSecimdeEvrimYoluTesti, ref gecen);
            Calistir("EvrimIpucuBirKartKalaTesti", EvrimIpucuBirKartKalaTesti, ref gecen);
            Calistir("CekicKalabalikGrubaVururTesti", CekicKalabalikGrubaVururTesti, ref gecen);
            Calistir("IgneTehlikeliHedefiSecerTesti", IgneTehlikeliHedefiSecerTesti, ref gecen);
            Calistir("IgneHedefiTitremezTesti", IgneHedefiTitremezTesti, ref gecen);
            Calistir("PirpirZirhliyiArkadanVururTesti", PirpirZirhliyiArkadanVururTesti, ref gecen);
        }

        // ---- Sahne yardımcıları ----

        /// <summary>Dalganın düşmanlarını atar; yalnız verilen, hareketsiz ve dayanıklı düşmanlar kalır.</summary>
        private static List<DusmanVarligi> Sahne(DalgaSavasSimulasyonu sim, params (DusmanTuru tur, float x, float y)[] yerler)
        {
            var liste = new List<DusmanVarligi>();
            for (int i = 0; i < yerler.Length; i++)
            {
                SimVektor2 konum = sim.OyuncuKonum + new SimVektor2(yerler[i].x, yerler[i].y);
                liste.Add(new DusmanVarligi
                {
                    Id = 1000 + i, Tur = yerler[i].tur, Konum = konum, Hayatta = true, Can = 5000, MaxCan = 5000,
                    Yaricap = 0.34f, BakinisYon = (sim.OyuncuKonum - konum).Normalize()
                });
            }
            sim.Dusmanlar.Clear();
            sim.Dusmanlar.AddRange(liste);
            return liste;
        }

        private static void Ilerlet(DalgaSavasSimulasyonu sim, List<DusmanVarligi> sahne, List<DalgaOlayi> olaylar, float dt = 0.02f)
        {
            sim.Dusmanlar.RemoveAll(d => !sahne.Contains(d));
            olaylar.Clear();
            sim.Adim(dt, HareketNiyeti.Bos, olaylar);
        }

        /// <summary>İstenen sayıda Yay Bıçağı atılana kadar yürütür; her yayın o adımdaki olaylarını verir.</summary>
        private static List<List<DalgaOlayi>> YaylariTopla(DalgaSavasSimulasyonu sim, List<DusmanVarligi> sahne, int adet)
        {
            var yaylar = new List<List<DalgaOlayi>>();
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 2000 && yaylar.Count < adet; i++)
            {
                Ilerlet(sim, sahne, olaylar);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.YayBicagiSavruldu)) yaylar.Add(new List<DalgaOlayi>(olaylar));
            }
            Dogrula(yaylar.Count == adet, $"{adet} Yay Bicagi atilmali");
            return yaylar;
        }

        // İğne tüfeği kritik vurmaz: kritik isabet yaydan gelir.
        private static int YayIsabeti(List<DalgaOlayi> adim, DusmanVarligi d)
        {
            DalgaOlayi o = adim.Find(x => x.Tur == DalgaOlayTuru.DusmanVuruldu && x.Kritik && x.HedefId == d.Id);
            return o.Tur == DalgaOlayTuru.DusmanVuruldu ? o.Deger : 0;
        }

        // ---- Veri ----

        private static void EvrimVerisiUyumTesti(string kurallarJsonYolu)
        {
            string yol = string.IsNullOrEmpty(kurallarJsonYolu) ? Path.Combine("TasarimVerisi", "kurallar.json") : kurallarJsonYolu;
            string json = File.ReadAllText(yol);
            var alanlar = new (string blok, string ad, float deger)[]
            {
                ("blade", "damage", DalgaSavasSimulasyonu.YayHasari), ("blade", "period", DalgaSavasSimulasyonu.YayPeriyodu),
                ("blade", "fastPeriod", DalgaSavasSimulasyonu.YayHizliPeriyot), ("blade", "range", DalgaSavasSimulasyonu.YayTemelMenzil),
                ("blade", "reach", DalgaSavasSimulasyonu.YayUzunSapEki), ("blade", "arc", DalgaSavasSimulasyonu.YayTemelAci),
                ("blade", "reachArc", DalgaSavasSimulasyonu.YayUzunSapAci), ("blade", "tipBand", DalgaSavasSimulasyonu.YayUcBandi),
                ("blade", "tipFactor", DalgaSavasSimulasyonu.YayUcCarpani),
                ("evolution", "crescentEvery", DalgaSavasSimulasyonu.HilalHerKacYay),
                ("evolution", "twinEvery", DalgaSavasSimulasyonu.IkizDarbeHerKacYay),
                ("evolution", "twinDelaySeconds", DalgaSavasSimulasyonu.IkizDarbeGecikmeSn),
                ("evolution", "twinPower", DalgaSavasSimulasyonu.IkizDarbeGucCarpani),
                ("evolution", "swarmEvery", DalgaSavasSimulasyonu.SuruBagiHerKacSaldiri),
                ("evolution", "swarmPower", DalgaSavasSimulasyonu.YavruGucCarpani),
                ("draft", "needBelowHpRatio", DalgaSavasSimulasyonu.IhtiyacCanOrani),
                ("draft", "catchupAfterPicks", DalgaSavasSimulasyonu.KurtarmaSecimEsigi),
                ("targeting", "needleLoyaltySeconds", SavasSabitleri.Varsayilan().HedefSadakatSuresi),
                ("targeting", "needleSwitchMargin", DalgaSavasSimulasyonu.IgneHedefDegistirmePayi)
            };
            foreach (var a in alanlar)
            {
                float veri = JsonSayiOku(json, "\"" + a.blok + "\"\\s*:\\s*\\{[^}]*\"" + a.ad + "\"\\s*:\\s*([0-9.]+)", a.ad);
                Yakin(veri, a.deger, 0.001f, a.blok + "." + a.ad);
            }
        }

        // evrim_testleri.json: ana evrim ve imza adları (kodlanmamış kartlar dahil) sıra kuralıyla tutmalı.
        private static void EvrimSenaryolariTasarimUyumTesti(string kurallarJsonYolu)
        {
            string klasor = string.IsNullOrEmpty(kurallarJsonYolu) ? "TasarimVerisi" : Path.GetDirectoryName(kurallarJsonYolu);
            string Oku(string ad) => File.ReadAllText(Path.Combine(klasor, ad));
            var evrim = new Dictionary<string, string>();
            var imza = new Dictionary<string, string>();
            foreach (Match m in Regex.Matches(Oku("dallar.json"), "\"id\"\\s*:\\s*\"(\\w)\"[^}]*?\"evo\"\\s*:\\s*\"([^\"]+)\"[^}]*?\"pure\"\\s*:\\s*\"([^\"]+)\""))
            {
                evrim[m.Groups[1].Value] = m.Groups[2].Value;
                imza[m.Groups[1].Value + m.Groups[1].Value] = m.Groups[3].Value;
            }
            foreach (Match m in Regex.Matches(Oku("birlesimler.json"), "\"id\"\\s*:\\s*\"(\\w\\w)\"\\s*,\\s*\"name\"\\s*:\\s*\"([^\"]+)\""))
                imza[m.Groups[1].Value] = m.Groups[2].Value;

            MatchCollection senaryolar = Regex.Matches(Oku("evrim_testleri.json"),
                "\"cards\"\\s*:\\s*\\[([^\\]]*)\\]\\s*,\\s*\"expected\"\\s*:\\s*\\{\\s*\"main\"\\s*:\\s*(null|\"\\w\")[^}]*?\"signature\"\\s*:\\s*(null|\"[^\"]+\")");
            Dogrula(senaryolar.Count > 30, "Evrim senaryolari okunmali: " + senaryolar.Count);
            foreach (Match s in senaryolar)
            {
                var kartlar = new List<string>();
                foreach (Match k in Regex.Matches(s.Groups[1].Value, "\\w\\d")) kartlar.Add(k.Value);
                string dizi = string.Join(",", kartlar);
                string ana = DalgaSavasSimulasyonu.AnaDalBul(kartlar);
                string beklenenAna = s.Groups[2].Value.Trim('"');
                Dogrula((ana ?? "null") == beklenenAna, $"{dizi}: ana dal {beklenenAna} olmali, {ana ?? "null"}");

                string kod = DalgaSavasSimulasyonu.ImzaBul(kartlar);
                // MN ile NM aynı birleşimdir.
                string ad = null;
                if (kod != null && !imza.TryGetValue(kod, out ad)) imza.TryGetValue("" + kod[1] + kod[0], out ad);
                string beklenen = s.Groups[3].Value.Trim('"');
                Dogrula((ad ?? "null") == beklenen, $"{dizi}: imza {beklenen} olmali, {ad ?? "null"}");
            }
            Dogrula(evrim["M"] == "Hilal", "M evrimi Hilal");
        }

        // ---- Yay Bıçağı ve evrim ----

        private static void YayAcisiUzunSapVeAgirlikTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            Sec(sim, "M1");
            // Önde iki kişilik grup, 150° arkada biri, menzilin hemen dışında biri.
            var s = Sahne(sim, (DusmanTuru.Bit, -0.3f, 1.5f), (DusmanTuru.Bit, 0.3f, 1.5f), (DusmanTuru.Bit, 0.8f, -1.4f), (DusmanTuru.Bit, 0f, 2.7f));
            List<DalgaOlayi> yay = YaylariTopla(sim, s, 1)[0];
            DalgaOlayi olay = yay.Find(o => o.Tur == DalgaOlayTuru.YayBicagiSavruldu);
            Dogrula(olay.HedefId == 120 && !olay.Kritik, "Temel yay 120 derece olmali");
            Yakin(SimVektor2.Mesafe(olay.Baslangic, olay.Hedef), 2.4f, 0.001f, "Temel erisim 2,4 m");
            Dogrula(YayIsabeti(yay, s[0]) == 30 && YayIsabeti(yay, s[1]) == 30, "Grup 30 hasar almali");
            Dogrula(YayIsabeti(yay, s[2]) == 0 && YayIsabeti(yay, s[3]) == 0, "Arka ve menzil disi vurulmamali");

            Sec(sim, "M2", "M3");
            yay = YaylariTopla(sim, s, 1)[0];
            olay = yay.Find(o => o.Tur == DalgaOlayTuru.YayBicagiSavruldu);
            Dogrula(olay.HedefId == 150, "Uzun Sap yayi 150 derece olmali");
            Yakin(SimVektor2.Mesafe(olay.Baslangic, olay.Hedef), 3.1f, 0.001f, "Uzun Sap 0,7 m uzatir");
            Dogrula(YayIsabeti(yay, s[3]) == (int)Math.Round(30 * 1.35f), "Uctaki dusman Agirlik ile %35 fazla almali");
            Dogrula(YayIsabeti(yay, s[0]) == 30, "Ic taraf ek hasar almaz");
        }

        private static void HilalUcuncuYaydaTamTurTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            Sec(sim, "M1", "M2");
            var s = Sahne(sim, (DusmanTuru.Bit, -0.3f, 1.5f), (DusmanTuru.Bit, 0.3f, 1.5f), (DusmanTuru.Bit, 0f, -1.8f));
            foreach (List<DalgaOlayi> yay in YaylariTopla(sim, s, 3))
                Dogrula(YayIsabeti(yay, s[2]) == 0, "Hilal yokken arkadaki yaydan hasar almaz");

            Dogrula(!sim.HilalAktif && sim.HilalAcar("M3"), "M3 ile Hilal acilir");
            Sec(sim, "M3");
            Dogrula(sim.HilalAktif, "3 yakin dovus karti Hilal acmali");
            foreach (List<DalgaOlayi> yay in YaylariTopla(sim, s, 6))
            {
                DalgaOlayi olay = yay.Find(o => o.Tur == DalgaOlayTuru.YayBicagiSavruldu);
                bool ucuncu = olay.Kritik;
                Dogrula(olay.HedefId == (ucuncu ? 360 : 150), "Tam tur yayi 360, digerleri 150 derece");
                Dogrula((YayIsabeti(yay, s[2]) > 0) == ucuncu, "Arkadaki yalniz tam turda vurulmali");
            }
            // Sayaç koşu boyunca yürür: 3, 6, 9. yaylar tam turdur.
            Dogrula(sim.YaySayaci == 9, "9 yay atilmis olmali");
            var sayilar = new List<int>();
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 1000 && sim.YaySayaci < 15; i++)
            {
                Ilerlet(sim, s, olaylar);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.YayBicagiSavruldu && o.Kritik)) sayilar.Add(sim.YaySayaci);
            }
            Dogrula(string.Join(",", sayilar) == "12,15", "Yalniz her 3. yay tam tur: " + string.Join(",", sayilar));
        }

        private static void IkizDarbeYalnizIkinciYaydaTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            Sec(sim, "P1", "M1", "M2", "M3");
            Dogrula(!sim.IkizDarbeAktif, "1 yoldas karti yetmez");
            Sec(sim, "P2");
            Dogrula(sim.IkizDarbeAktif && sim.HilalAktif, "3 yakin + 2 yoldas Ikiz Darbe acar");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 1.5f));

            const float dt = 0.01f;
            float t = 0f;
            var yayZamani = new List<float>();
            var yankiSirasi = new List<int>();
            int cekic = 0;
            var olaylar = new List<DalgaOlayi>();
            while (sim.YaySayaci < 8 || t < yayZamani[yayZamani.Count - 1] + 0.6f)
            {
                t += dt;
                Ilerlet(sim, s, olaylar, dt);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.CekicSavruldu)) cekic++;
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.YayBicagiSavruldu)) yayZamani.Add(t);
                foreach (DalgaOlayi o in olaylar)
                {
                    if (o.Tur != DalgaOlayTuru.IkizDarbeYankisi) continue;
                    yankiSirasi.Add(yayZamani.Count);
                    Yakin(t - yayZamani[yayZamani.Count - 1], 0.250f, 0.015f, "Yanki yaydan 0,25 sn sonra");
                    const int beklenen = 17; // 30 hasarın %55'i, yukarı yuvarlanır.
                    Dogrula(o.Deger == beklenen, "Yanki %55 gucte olmali: " + o.Deger);
                    Dogrula(olaylar.Exists(v => v.Tur == DalgaOlayTuru.DusmanVuruldu && !v.Kritik && v.Deger == beklenen), "Yanki hasar vermeli");
                    Dogrula(SimVektor2.Mesafe(o.Baslangic, sim.OyuncuKonum) > 2.5f, "Yanki karsi taraftan gelmeli");
                }
                if (t > 30f) break;
            }
            Dogrula(cekic >= 8, "Cekic de savrulmali: " + cekic);
            Dogrula(string.Join(",", yankiSirasi) == "2,4,6,8", "Yanki yalniz 2., 4., 6., 8. yayda ve birer kez: " + string.Join(",", yankiSirasi));

            // Yalnız İkiz Darbe'siz: yay döner ama yankı çıkmaz.
            var kapali = new DalgaSavasSimulasyonu();
            Sec(kapali, "P1", "M1", "M2", "M3");
            var k = Sahne(kapali, (DusmanTuru.Bit, 0f, 1.5f));
            for (int i = 0; i < 400; i++)
            {
                Ilerlet(kapali, k, olaylar);
                Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.IkizDarbeYankisi), "Imza yokken yanki olmaz");
            }
            Dogrula(kapali.YaySayaci >= 4, "Yaylar atilmali");
        }

        /// <summary>Pırpır'ın ilk adet saldırısı; her biri o adımın pet ve yavru olaylarıyla.</summary>
        private static List<List<DalgaOlayi>> PetSaldirilari(DalgaSavasSimulasyonu sim, List<DusmanVarligi> sahne, int adet)
        {
            var saldirilar = new List<List<DalgaOlayi>>();
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 2000 && saldirilar.Count < adet; i++)
            {
                Ilerlet(sim, sahne, olaylar);
                if (olaylar.Exists(o => o.Tur == DalgaOlayTuru.PetAtesEdildi))
                    saldirilar.Add(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.PetAtesEdildi || o.Tur == DalgaOlayTuru.YavruAtesEdildi));
            }
            Dogrula(saldirilar.Count == adet, adet + " Pirpir saldirisi olmali");
            return saldirilar;
        }

        private static void SuruBagiDorduncuSaldiridaYavruTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            Sec(sim, "P1", "P2");
            Dogrula(!sim.SuruBagiAktif && sim.SuruBagiAcar("P4"), "2 yoldas karti yetmez, ucuncusu acar");
            Dogrula(sim.EvrimIpucu("P4") == "Sürü Bağı açılır", "Ipucu: " + sim.EvrimIpucu("P4"));
            Sec(sim, "P4");
            Dogrula(sim.SuruBagiAktif && !sim.HilalAktif, "3 yoldas karti Suru Bagi acmali");

            // Çekiç menzili dışında, Pırpır menzili içinde üç düşman.
            var s = Sahne(sim, (DusmanTuru.Bit, -1f, 4f), (DusmanTuru.Bit, 0f, 4.5f), (DusmanTuru.Bit, 1f, 5f));
            List<List<DalgaOlayi>> saldirilar = PetSaldirilari(sim, s, 12);
            for (int i = 0; i < saldirilar.Count; i++)
            {
                List<DalgaOlayi> yavru = saldirilar[i].FindAll(o => o.Tur == DalgaOlayTuru.YavruAtesEdildi);
                Dogrula(yavru.Count == ((i + 1) % 4 == 0 ? 1 : 0), "Yavru yalniz her 4. saldirida: " + (i + 1));
                if (yavru.Count == 0) continue;
                Dogrula(yavru[0].Deger == 8, "Yavru 14'un %60'i ile vurmali: " + yavru[0].Deger);
                Dogrula(saldirilar[i].TrueForAll(o => o.Tur == DalgaOlayTuru.YavruAtesEdildi || o.HedefId != yavru[0].HedefId),
                    "Uc dusman varken yavru ayri hedefe gider: " + (i + 1));
            }

            // İkinci hedef yoksa yavru çıkmaz.
            var tek = Sahne(sim, (DusmanTuru.Bit, 0f, 4f));
            foreach (List<DalgaOlayi> saldiri in PetSaldirilari(sim, tek, 8))
                Dogrula(!saldiri.Exists(o => o.Tur == DalgaOlayTuru.YavruAtesEdildi), "Tek dusmanda yavru olmaz");
        }

        private static void SuruBagiTekAnaEvrimTesti()
        {
            // Yoldaş önce üçe ulaşırsa Hilal açılmaz; iki yakın dövüş kartı yine İkiz Darbe verir.
            var sim = new DalgaSavasSimulasyonu();
            Sec(sim, "P1", "P2", "P4", "M1");
            Dogrula(sim.EvrimIpucu("M2") == "İkiz Darbe açılır", "M2 ipucu: " + sim.EvrimIpucu("M2"));
            Sec(sim, "M2", "M3");
            Dogrula(sim.SuruBagiAktif && !sim.HilalAktif && sim.IkizDarbeAktif, "Tek ana evrim ve Ikiz Darbe");

            // Yakın dövüş önce gelirse yavru hiç çıkmaz.
            var hilal = new DalgaSavasSimulasyonu();
            hilal.Baslat(SilahTuru.KokCekici);
            Sec(hilal, "M1", "M2", "M3", "P1", "P2", "P4");
            Dogrula(hilal.HilalAktif && !hilal.SuruBagiAktif, "Hilal ana evrim kalir");
            var s = Sahne(hilal, (DusmanTuru.Bit, -1f, 5f), (DusmanTuru.Bit, 1f, 5f));
            foreach (List<DalgaOlayi> saldiri in PetSaldirilari(hilal, s, 8))
                Dogrula(!saldiri.Exists(o => o.Tur == DalgaOlayTuru.YavruAtesEdildi), "Hilal kosusunda yavru olmaz");
        }

        private static void PirpirYalnizP1IleSahayaInerTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 7f));
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 120; i++)
            {
                Ilerlet(sim, s, olaylar);
                Dogrula(!olaylar.Exists(o => o.Tur == DalgaOlayTuru.PetAtesEdildi), "P1 yokken Pirpir saldirmaz");
            }
            Sec(sim, "P1");
            Dogrula(sim.PirpirAktif, "P1 Pirpir'i sahaya indirmeli");
            var zamanlar = new List<int>();
            for (int i = 0; i < 160; i++)
            {
                Ilerlet(sim, s, olaylar);
                DalgaOlayi o = olaylar.Find(x => x.Tur == DalgaOlayTuru.PetAtesEdildi);
                if (o.Tur != DalgaOlayTuru.PetAtesEdildi) continue;
                Dogrula(o.Deger == 14, "Pirpir 14 vurmali: " + o.Deger);
                zamanlar.Add(i);
            }
            Dogrula(zamanlar.Count >= 3 && Math.Abs(zamanlar[2] - zamanlar[1] - 50) <= 1, "Pirpir saniyede bir vurmali");
        }

        // ---- Kart teklifi ----

        private static void TeklifKopyasizVeYasalTesti()
        {
            // Her turda farklı bir sıradaki kart seçilerek havuz sonuna kadar yürünür.
            for (int desen = 0; desen < 27; desen++)
            {
                var sim = new DalgaSavasSimulasyonu();
                for (int tur = 0, d = desen; tur < DalgaSavasSimulasyonu.TumKartlar.Length; tur++, d /= 3)
                {
                    sim.ZorlaKartTeklifiAc();
                    if (sim.Durum != SavasDurumu.KartSecimi) break;
                    int yasal = 0;
                    foreach (KartVerisi k in DalgaSavasSimulasyonu.TumKartlar)
                        if (!sim.KartSecildiMi(k.Id) && (k.Gerekli == null || sim.KartSecildiMi(k.Gerekli))) yasal++;
                    var gorulen = new HashSet<string>();
                    foreach (KartVerisi k in sim.SunulanKartlar)
                    {
                        Dogrula(gorulen.Add(k.Id), "Teklifte kopya olmaz: " + TeklifKimlikleri(sim));
                        Dogrula(!sim.KartSecildiMi(k.Id) && (k.Gerekli == null || sim.KartSecildiMi(k.Gerekli)), "Yasal kart: " + k.Id);
                    }
                    Dogrula(sim.SunulanKartlar.Count == Math.Min(3, yasal), "Havuz yeterken 3 kart sunulmali");
                    if (tur == 1 && !sim.KartSecildiMi("M1")) Dogrula(gorulen.Contains("M1"), "Ikinci teklifte M1");
                    sim.KartSec(sim.SunulanKartlar[d % sim.SunulanKartlar.Count].Id);
                }
            }
        }

        private static void TeklifAktifYoluIlerletirTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            Sec(sim, "M1", "M2");
            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.SunulanKartlar[0].Dal == "M", "Ilk yer aktif yolu ilerletmeli: " + TeklifKimlikleri(sim));
            Dogrula(sim.SunulanKartlar.Exists(k => k.Dal != "M"), "Alternatif yol da sunulmali: " + TeklifKimlikleri(sim));
            Dogrula(sim.SunulanKartlar.Exists(k => k.Id == "P1"), "Pirpir yokken destek karti sunulmali: " + TeklifKimlikleri(sim));
        }

        private static void YolSabitlemeVeYenilemeTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            sim.ZorlaKartTeklifiAc();
            Dogrula(!sim.SabitlenebilirMi && !sim.YolSabitle("N1"), "Ilk karttan once sabitleme yok");
            sim.KartSec("N1"); // N2 açılır: yenilemenin getireceği dördüncü kart olur.

            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.SunulanKartlar.Exists(k => k.Id == "M1") && sim.YolSabitle("M1"), "M1 sabitlenebilmeli");
            Dogrula(sim.SabitDal == "M" && !sim.YolSabitle("E9"), "Teklifte olmayan kart sabitlenmez");
            string once = TeklifKimlikleri(sim);
            Dogrula(sim.KartlariYenile(), "Yenileme calismali");
            Dogrula(sim.SunulanKartlar.Exists(k => k.Id == "M1"), "Yenileme sabit karti korumali: " + once + " -> " + TeklifKimlikleri(sim));

            // Başka yoldan kart alınsa da sabit yol bir sonraki teklifin ilk yerindedir.
            sim.KartSec(sim.SunulanKartlar.Find(k => k.Dal != "M").Id);
            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.SunulanKartlar[0].Id == "M1", "Sabit kart ilk yerde: " + TeklifKimlikleri(sim));
            sim.KartSec("M1");
            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.SabitDal == "M" && sim.SunulanKartlar[0].Dal == "M", "Kart alininca yol sabit kalir: " + TeklifKimlikleri(sim));
            Dogrula(sim.YolSabitle(sim.SunulanKartlar[0].Id) && sim.SabitDal == null, "Ikinci dokunus sabitlemeyi kaldirir");

            sim.Baslat(SilahTuru.IgneTufegi);
            Dogrula(sim.SabitKartId == null, "Yeni kosu sabitlemeyi sifirlar");
        }

        private static void DusukCandaSavunmaKartiTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            Sec(sim, "M1", "M2");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 0.4f));
            s[0].TemasHasari = 70;
            var olaylar = new List<DalgaOlayi>();
            Ilerlet(sim, s, olaylar);
            Dogrula(sim.OyuncuCan == 30, "Can %35 altina dusmeli: " + sim.OyuncuCan);
            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.SunulanKartlar.Exists(k => k.Id == "K1"), "Dusuk canda savunma karti: " + TeklifKimlikleri(sim));
        }

        // Altı dalın da evrimi var: en ilerideki yol plan kartıdır; başka yol sabitlenirse kurtarma olarak gelir.
        private static void DorduncuSecimdeEvrimYoluTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            Sec(sim, "K1", "N1");
            sim.ZorlaKartTeklifiAc();
            Dogrula(!sim.SunulanKartlar.Exists(k => sim.KurtarmaKartiMi(k.Id)), "3. secimde kurtarma yok");
            sim.KartSec("N2");

            sim.ZorlaKartTeklifiAc();
            KartVerisi ilk = sim.SunulanKartlar[0];
            Dogrula(ilk.Dal == "N" && sim.EvrimIpucu(ilk.Id) == "Delici Ark açılır", "4. secimde en ilerideki evrim yolu: " + TeklifKimlikleri(sim));

            KartVerisi baska = sim.SunulanKartlar.Find(k => k.Dal != "N");
            Dogrula(sim.YolSabitle(baska.Id) && sim.KartlariYenile(), "Baska yol sabitlenip yenilenebilmeli");
            KartVerisi kurtarma = sim.SunulanKartlar.Find(k => sim.KurtarmaKartiMi(k.Id));
            Dogrula(kurtarma.Id != null && kurtarma.Dal == "N", "Sabit yol baskaysa kurtarma ilerideki yol: " + TeklifKimlikleri(sim));
            Dogrula(sim.SunulanKartlar[0].Dal == baska.Dal, "Sabit yol ilk yerde kalir: " + TeklifKimlikleri(sim));

            // Yoldaş yolu daha ilerideyse o gösterilir.
            var yoldas = new DalgaSavasSimulasyonu();
            Sec(yoldas, "K1", "P1", "P2");
            yoldas.ZorlaKartTeklifiAc();
            Dogrula(yoldas.SunulanKartlar[0].Dal == "P" && yoldas.SuruBagiAcar(yoldas.SunulanKartlar[0].Id),
                "Ilerideki yoldas yolu ilk yerde: " + TeklifKimlikleri(yoldas));

            var evrimli = new DalgaSavasSimulasyonu();
            Sec(evrimli, "M1", "M2", "M3");
            evrimli.ZorlaKartTeklifiAc();
            Dogrula(!evrimli.SunulanKartlar.Exists(k => evrimli.KurtarmaKartiMi(k.Id)), "Evrim varken kurtarma yok");
        }

        private static void EvrimIpucuBirKartKalaTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            Sec(sim, "P1", "M1");
            Dogrula(sim.EvrimIpucu("M2") == null, "2 kart kala ipucu yok");
            Sec(sim, "M2");
            Dogrula(sim.EvrimIpucu("M3") == "Hilal açılır", "M3 ipucu: " + sim.EvrimIpucu("M3"));
            sim.ZorlaKartTeklifiAc();
            Dogrula(sim.SunulanKartlar.Exists(k => sim.EvrimIpucu(k.Id) != null), "Evrim acan kart teklifte: " + TeklifKimlikleri(sim));
            sim.KartSec("M3");
            Dogrula(sim.EvrimIpucu("P2") == "İkiz Darbe açılır", "P2 ipucu: " + sim.EvrimIpucu("P2"));

            var ikili = new DalgaSavasSimulasyonu();
            Sec(ikili, "P1", "P2", "M1", "M2");
            Dogrula(ikili.EvrimIpucu("M3") == "Hilal + İkiz Darbe açılır", "Yan dal hazirken M3 ikisini birden acar: " + ikili.EvrimIpucu("M3"));
        }

        // ---- Silah zekâsı ----

        private static void CekicKalabalikGrubaVururTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 1.2f), (DusmanTuru.Bit, -0.4f, -1.8f), (DusmanTuru.Bit, 0f, -1.9f), (DusmanTuru.Bit, 0.4f, -1.8f));
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 40 && !olaylar.Exists(o => o.Tur == DalgaOlayTuru.CekicSavruldu); i++) Ilerlet(sim, s, olaylar);
            DalgaOlayi yay = olaylar.Find(o => o.Tur == DalgaOlayTuru.CekicSavruldu);
            Dogrula(yay.Deger == 3, "Cekic 3'luk gruba inmeli: " + yay.Deger);
            Dogrula(s[0].Can == 5000 && s[1].Can < 5000 && s[2].Can < 5000 && s[3].Can < 5000, "Yakin tek dusman degil grup vurulmali");
        }

        private static int IlkIgneHedefi(DalgaSavasSimulasyonu sim, List<DusmanVarligi> s)
        {
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 60; i++)
            {
                Ilerlet(sim, s, olaylar);
                DalgaOlayi o = olaylar.Find(x => x.Tur == DalgaOlayTuru.AtesEdildi);
                if (o.Tur == DalgaOlayTuru.AtesEdildi && olaylar.Exists(x => x.Tur == DalgaOlayTuru.AtesEdildi)) return o.HedefId;
            }
            return 0;
        }

        private static void IgneTehlikeliHedefiSecerTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, 1.5f), (DusmanTuru.Kosucu, 0f, 5.5f));
            Dogrula(IlkIgneHedefi(sim, s) == s[1].Id, "Yaklasan Kosucu yakindaki Bit'ten once");

            sim = new DalgaSavasSimulasyonu();
            s = Sahne(sim, (DusmanTuru.Kosucu, 0f, 2f), (DusmanTuru.Kosucu, 3f, 4.5f));
            s[1].SaldiriHazirliyor = s[1].HucumHazirligi = true;
            s[1].UyariKalan = 10f;
            s[0].SaldiriSoguma = 100f; // yakındaki kendi hamlesine hazırlanmasın
            Dogrula(IlkIgneHedefi(sim, s) == s[1].Id, "Hazirlanan, yaklasandan once");

            sim = new DalgaSavasSimulasyonu();
            s = Sahne(sim, (DusmanTuru.Bit, 0f, 1.5f), (DusmanTuru.Kosucu, 0f, 5.5f));
            s[1].SersemKalan = 10f;
            Dogrula(IlkIgneHedefi(sim, s) == s[0].Id, "Sersem Kosucu tehlike sayilmaz");
        }

        private static void IgneHedefiTitremezTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            var s = Sahne(sim, (DusmanTuru.Bit, -1f, 3f), (DusmanTuru.Bit, 1f, 3.1f));
            var hedefler = new List<int>();
            var olaylar = new List<DalgaOlayi>();
            SimVektor2 a = s[0].Konum, b = s[1].Konum;
            for (int i = 0; i < 300; i++)
            {
                // İkisi sırayla 30 cm öne geçer.
                float salinim = (i / 25) % 2 == 0 ? 0f : 0.3f;
                s[0].Konum = a + new SimVektor2(0f, salinim);
                s[1].Konum = b - new SimVektor2(0f, salinim);
                Ilerlet(sim, s, olaylar);
                DalgaOlayi o = olaylar.Find(x => x.Tur == DalgaOlayTuru.AtesEdildi);
                if (olaylar.Exists(x => x.Tur == DalgaOlayTuru.AtesEdildi)) hedefler.Add(o.HedefId);
            }
            Dogrula(hedefler.Count > 10 && hedefler.TrueForAll(h => h == hedefler[0]), "Yakin iki hedef arasinda titreme olmamali");

            // Belirgin biçimde yaklaşan düşman hedefi alır.
            s[1].Konum = sim.OyuncuKonum + new SimVektor2(0.5f, 1.2f);
            Dogrula(IlkIgneHedefi(sim, s) == s[1].Id, "Belirgin yakin hedefe gecilmeli");
        }

        private static void PirpirZirhliyiArkadanVururTesti()
        {
            var sim = new DalgaSavasSimulasyonu();
            sim.Baslat(SilahTuru.KokCekici);
            Sec(sim, "P1");
            var s = Sahne(sim, (DusmanTuru.Bit, 0f, -3f), (DusmanTuru.Kabuk, 0f, 6f));
            var olaylar = new List<DalgaOlayi>();
            var vuruslar = new List<DalgaOlayi>();
            for (int i = 0; i < 200; i++)
            {
                Ilerlet(sim, s, olaylar);
                vuruslar.AddRange(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.PetAtesEdildi));
            }
            Dogrula(vuruslar.Count >= 2 && vuruslar.TrueForAll(o => o.HedefId == s[1].Id), "Pirpir yakin Bit yerine Kabuk'u secmeli");
            Dogrula(vuruslar.TrueForAll(o => o.Baslangic.Y > o.Hedef.Y), "Vurus arkadan gelmeli");
            Dogrula(5000 - s[1].Can == vuruslar.Count * 14, "Arkadan tam hasar");

            s[1].ZirhKirikKalan = 100f;
            vuruslar.Clear();
            for (int i = 0; i < 100; i++)
            {
                Ilerlet(sim, s, olaylar);
                vuruslar.AddRange(olaylar.FindAll(o => o.Tur == DalgaOlayTuru.PetAtesEdildi));
            }
            Dogrula(vuruslar.Count > 0 && vuruslar.TrueForAll(o => o.HedefId == s[0].Id), "Zirhi kirik Kabuk oncelik almaz");
        }
    }
}

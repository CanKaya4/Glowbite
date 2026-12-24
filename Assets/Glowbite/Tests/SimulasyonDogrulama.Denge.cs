using System;
using System.Collections.Generic;
using Glowbite.Simulasyon;

namespace Glowbite.Tests
{
    // Denge turu: atışın tek ekseni, bol ve kırılgan sürü, karşılaşma evreleri ve kombo akışı. Hepsi yalnız Orman seferinde.
    public static partial class SimulasyonDogrulama
    {
        private static void DengeTestleri(string kurallarJsonYolu, ref int gecen)
        {
            Calistir("DengeVerisiUyumTesti", () => DengeVerisiUyumTesti(kurallarJsonYolu), ref gecen);
            Calistir("AtisGovdeFenerVeOkTekEksenTesti", AtisGovdeFenerVeOkTekEksenTesti, ref gecen);
            Calistir("AtisKilidiHedefDegisinceKorunurTesti", AtisKilidiHedefDegisinceKorunurTesti, ref gecen);
            Calistir("EkOkAnaAtisYonundeTesti", EkOkAnaAtisYonundeTesti, ref gecen);
            Calistir("KirilganSuruIkiVurustaOlurTesti", KirilganSuruIkiVurustaOlurTesti, ref gecen);
            Calistir("SuruBolluguTesti", SuruBolluguTesti, ref gecen);
            Calistir("GeridekiSuruYerineDonerTesti", GeridekiSuruYerineDonerTesti, ref gecen);
            Calistir("KarsilasmaEvreleriTesti", KarsilasmaEvreleriTesti, ref gecen);
            Calistir("FarkliTehditlerSiraylaSaldirirTesti", FarkliTehditlerSiraylaSaldirirTesti, ref gecen);
            Calistir("TehditSirasiAkisiKilitlemezTesti", TehditSirasiAkisiKilitlemezTesti, ref gecen);
            Calistir("KomboAkisiHizlandirirTesti", KomboAkisiHizlandirirTesti, ref gecen);
            Calistir("DengeProfiliOrmanaOzelTesti", DengeProfiliOrmanaOzelTesti, ref gecen);
        }

        /// <summary>(saniye, tür, adet) planını (tür, adet) ikililerine indirir.</summary>
        private static float[] PlanIkilileri(float[] plan)
        {
            var l = new List<float>();
            for (int i = 0; i + 2 < plan.Length; i += 3) { l.Add(plan[i + 1]); l.Add(plan[i + 2]); }
            return l.ToArray();
        }

        private static void CaniDoldur(DalgaSavasSimulasyonu sim) =>
            typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuCan").GetSetMethod(true).Invoke(sim, new object[] { sim.OyuncuMaxCan });

        private static int SuruSay(float[] ikili)
        {
            int n = 0;
            for (int i = 0; i + 1 < ikili.Length; i += 2) if (DalgaSavasSimulasyonu.SuruUyesi((DusmanTuru)(int)ikili[i])) n += (int)ikili[i + 1];
            return n;
        }

        private static void DengeVerisiUyumTesti(string kurallarJsonYolu)
        {
            string json = VeriOku(kurallarJsonYolu, "kurallar.json");
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            foreach (var (blok, ad, deger) in new (string, string, float)[]
            {
                ("freeAim", "shotHold", s.AtisKilidi), ("flow", "chainAt", s.AkisEsigi), ("flow", "attackSpeed", s.AkisSaldiri), ("flow", "moveSpeed", s.AkisHareket),
                ("swarmProfile", "bitHp", s.KirilganBitCan), ("swarmProfile", "burrowerHp", s.KirilganKaziciCan), ("swarmProfile", "refillBelow", s.KirilganTakviyeEsigi), ("swarmProfile", "refillBit", s.KirilganTakviyeBit),
                ("encounter", "middleAt", s.EvreOrta), ("encounter", "finalAt", s.EvreSon), ("encounter", "threatWait", s.TehditBekleme), ("encounter", "threatRange", s.TehditAlani)
            })
                Yakin(deger, JsonSayiOku(json, "\"" + blok + "\"\\s*:\\s*\\{[^}]*\"" + ad + "\"\\s*:\\s*([0-9.]+)", ad), 0.0001f, blok + "." + ad);
            Dogrula(s.AkisEsigi == 5, "Akis x5'te baslamali");
            Yakin(s.AkisSaldiri, 0.10f, 0.0001f, "Akis saldiriyi %10 hizlandirmali");
            Yakin(s.AkisHareket, 0.06f, 0.0001f, "Akis yuruyusu %6 hizlandirmali");
        }

        // ---- Atış ekseni ----

        private static bool AtisOlayi(DalgaOlayTuru t) => t == DalgaOlayTuru.AtesEdildi || t == DalgaOlayTuru.AgirOkAtildi || t == DalgaOlayTuru.KureFirlatildi || t == DalgaOlayTuru.YumrukAtildi || t == DalgaOlayTuru.CekicHazirlandi;

        // Hedefler dört yanda belirip kaybolur: her atışta fener, gövde ve olayın taşıdığı uçuş yönü aynı eksendedir.
        private static void AtisGovdeFenerVeOkTekEksenTesti()
        {
            foreach (SilahTuru silah in new[] { SilahTuru.IgneTufegi, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni, SilahTuru.KokCekici })
            {
                DalgaSavasSimulasyonu sim = CevreSahnesi(new SimVektor2(0f, 24.4f), silah, true);
                CaniDoldur(sim);
                var olaylar = new List<DalgaOlayi>();
                float yakin = silah == SilahTuru.IgneTufegi || silah == SilahTuru.TohumAsasi ? 3.4f : 1.5f;
                int atis = 0, agir = 0, id = 1;
                for (int i = 0; i < 60 * 14; i++)
                {
                    if (i % 37 == 0)
                    {
                        // Aynı anda üç hedef: ağır ok hattı ile ilk hedefin yönü bilerek ayrışır.
                        sim.Dusmanlar.Clear();
                        double a = id * 2.1;
                        for (int k = 0; k < 3; k++)
                        {
                            double b = a + (k - 1) * 0.22;
                            Duran(sim, id++, sim.OyuncuKonum + new SimVektor2((float)Math.Cos(b), (float)Math.Sin(b)) * (yakin + k * 0.5f * (yakin > 2f ? 1f : 0.2f)));
                        }
                    }
                    olaylar.Clear();
                    SimVektor2 once = sim.OyuncuKonum;
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                    foreach (DalgaOlayi o in olaylar)
                    {
                        if (!AtisOlayi(o.Tur)) continue;
                        atis++;
                        if (o.Tur == DalgaOlayTuru.AgirOkAtildi) agir++;
                        SimVektor2 ucus = o.Hedef - o.Baslangic;
                        Dogrula(AciFarki(sim.FenerYon, ucus) < 0.1f, $"{silah} {o.Tur}: fener atis yonunde olmali, sapma {AciFarki(sim.FenerYon, ucus):0.00}");
                        Dogrula(AciFarki(sim.GovdeYonu, ucus) < 0.1f, $"{silah} {o.Tur}: govde atis yonunde olmali, sapma {AciFarki(sim.GovdeYonu, ucus):0.00}");
                        Dogrula(sim.AtisKilitli, "Atis ekseni kilitlemeli");
                    }
                }
                Dogrula(atis >= 12, $"{silah} yeterince ates etmeli: {atis}");
                Dogrula(silah != SilahTuru.IgneTufegi || agir >= 3, "Agir ok da olculmeli: " + agir);
            }
        }

        private static void AtisKilidiHedefDegisinceKorunurTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(new SimVektor2(0f, 24.4f), SilahTuru.IgneTufegi, true);
            DusmanVarligi ilk = Duran(sim, 1, sim.OyuncuKonum + new SimVektor2(3f, 0f));
            var olaylar = new List<DalgaOlayi>();
            OlayaDek(sim, DalgaOlayTuru.AtesEdildi, 1, olaylar);
            SimVektor2 yon = sim.FenerYon;
            ilk.Hayatta = false;
            Duran(sim, 2, sim.OyuncuKonum + new SimVektor2(-2.5f, 0f));
            int adim = (int)(sim.Sabitler.AtisKilidi / Adimlik) - 1;
            for (int i = 0; i < adim; i++)
            {
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                Dogrula(AciFarki(sim.GovdeYonu, yon) < 0.1f, "Ok ucarken govde yeni hedefe kaymamali");
            }
            OlayaDek(sim, DalgaOlayTuru.AtesEdildi, 2, olaylar);
            Dogrula(AciFarki(sim.GovdeYonu, new SimVektor2(-1f, 0f)) < 0.1f, "Sonraki atis yeni hedefe kilitlenmeli");
        }

        private static void EkOkAnaAtisYonundeTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(new SimVektor2(0f, 24.4f), SilahTuru.IgneTufegi, true);
            typeof(DalgaSavasSimulasyonu).GetMethod("KartEtkisiUygula", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic).Invoke(sim, new object[] { "N2" });
            Dogrula(sim.CifteIgneAktif, "N2 acilmali");
            // Yandaki daha yakındır ama hattın dışındadır.
            DusmanVarligi on = Duran(sim, 1, sim.OyuncuKonum + new SimVektor2(0f, 3f), 5000, DusmanTuru.Kosucu);
            var olaylar = new List<DalgaOlayi>();
            OlayaDek(sim, DalgaOlayTuru.AtesEdildi, 1, olaylar);
            Duran(sim, 2, sim.OyuncuKonum + new SimVektor2(1.2f, 2.4f));
            olaylar.Clear();
            OlayaDek(sim, DalgaOlayTuru.EkIgneAtildi, 1, olaylar);
            DalgaOlayi ana = olaylar.Find(o => o.Tur == DalgaOlayTuru.AtesEdildi), ek = olaylar.Find(o => o.Tur == DalgaOlayTuru.EkIgneAtildi);
            Dogrula(AciFarki(ana.Hedef - ana.Baslangic, ek.Hedef - ek.Baslangic) < 0.1f, "Ek ok ana atisin yonunde cikmali");
            Dogrula(on.Hayatta && ek.HedefId == ana.HedefId, "Ek ok ayni hedefe gitmeli");
        }

        // ---- Sürü ----

        private static void KirilganSuruIkiVurustaOlurTesti()
        {
            // Can çarpanı tam buçuğa düşerse .NET ve Mono farklı yuvarlar; can cihaza göre değişmemeli.
            foreach (int can in new[] { SavasSabitleri.Varsayilan().KirilganBitCan, SavasSabitleri.Varsayilan().KirilganKaziciCan })
                foreach (double carpan in new[] { 1.15, 1.30 })
                    Dogrula(Math.Abs(can * carpan - Math.Floor(can * carpan) - 0.5) > 0.05, $"Kirilgan can bucuga dusmemeli: {can} x {carpan}");
            var sinif = new[] { SilahTuru.IgneTufegi, SilahTuru.KokCekici, SilahTuru.TohumAsasi, SilahTuru.IsikEldiveni };
            foreach (SilahTuru silah in sinif)
            {
                DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer, silah);
                int hasar = silah == SilahTuru.IgneTufegi ? sim.IgneHasari : silah == SilahTuru.KokCekici ? sim.CekicHasari : silah == SilahTuru.TohumAsasi ? sim.AsaHasari : sim.EldivenHasari;
                // Gece tehdidi canı artırır; ikinci jeneratörden sonra da sınır iki vuruştur.
                for (int gece = 0; gece <= 2; gece++)
                {
                    typeof(DalgaSavasSimulasyonu).GetProperty("GeceTehdidi").GetSetMethod(true).Invoke(sim, new object[] { gece });
                    DusmanVarligi bit = Dogur(sim, DusmanTuru.Bit, AcikYer + new SimVektor2(0f, 3f)), kazici = Dogur(sim, DusmanTuru.Kazici, AcikYer + new SimVektor2(0f, 3f));
                    Dogrula(bit.MaxCan <= hasar * (gece == 0 ? 1 : 2), $"{silah}: Bit en cok iki, gece baslamadan tek vurusta olmeli ({bit.MaxCan} can, {hasar} hasar, gece {gece})");
                    Dogrula(kazici.MaxCan <= hasar * 2, $"{silah}: Kazici iki vurusta olmeli ({kazici.MaxCan} can, {hasar} hasar, gece {gece})");
                }
            }
        }

        // Önceki tur: sürülerde 54 Bit, kuşatmalarda 14 ve 15 Bit/Kazıcı vardı.
        private static void SuruBolluguTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            int suru = 0;
            foreach (SuruTanimi s in h.Suruler) suru += SuruSay(s.Uyeler);
            void Oran(int yeni, int eski, string ad)
            {
                float artis = yeni / (float)eski - 1f;
                Dogrula(artis >= 0.35f && artis <= 0.501f, $"{ad} %35-50 daha kalabalik olmali: {eski} -> {yeni}");
            }
            Oran(suru, 54, "Uyuyan suru");
            Oran(SuruSay(PlanIkilileri(h.Jeneratorler[0].KusatmaPlani)), 14, "1. kusatma");
            Oran(SuruSay(PlanIkilileri(h.Jeneratorler[1].KusatmaPlani)), 15, "2. kusatma");
        }

        // Uzaklaşınca sahadan kalkan sürü, dönünce eksiksiz yerindedir; eksilen sürü geri dolmaz.
        private static void GeridekiSuruYerineDonerTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            h.Suruler = new[] { new SuruTanimi { Konum = new SimVektor2(-4.2f, -30.6f), Uyeler = new[] { (float)(int)DusmanTuru.Bit, 4f } } };
            h.Gezginler = Array.Empty<float[]>();
            foreach (bool eksik in new[] { false, true })
            {
                var sim = new DalgaSavasSimulasyonu { Harita = h, SaldiriKapali = true, FenerKisiti = true };
                sim.Baslat(SilahTuru.IgneTufegi);
                Bekle(sim, 0.2f);
                int Sag() => sim.Dusmanlar.FindAll(d => d.Hayatta && d.Tur == DusmanTuru.Bit).Count;
                Dogrula(Sag() == 4, "Suru yerinde olmali");
                if (eksik) sim.Dusmanlar[0].Hayatta = false;
                void Isinla(SimVektor2 p) => typeof(DalgaSavasSimulasyonu).GetProperty("OyuncuKonum").GetSetMethod(true).Invoke(sim, new object[] { p });
                Isinla(new SimVektor2(1f, -6f));
                Bekle(sim, sim.Sabitler.SeferTemizlik + 0.2f);
                Dogrula(Sag() == (eksik ? 3 : 0), "Yalniz dokunulmamis uzak suru kalkmali: " + Sag());
                Isinla(h.Baslangic);
                Bekle(sim, sim.Sabitler.SeferTemizlik + 0.2f);
                Dogrula(Sag() == (eksik ? 3 : 4), "Donunce suru ayni sayida olmali: " + Sag());
            }
        }

        // ---- Evreler ----

        private static void KarsilasmaEvreleriTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            SavasSabitleri s = SavasSabitleri.Varsayilan();
            // Evre → izin verilen özel türler. Sürü her evrede vardır.
            void Denetle(int evre, float[] uyeler, string yer)
            {
                int suru = SuruSay(uyeler), ozel = 0;
                var turler = new HashSet<DusmanTuru>();
                for (int i = 0; i + 1 < uyeler.Length; i += 2)
                {
                    var t = (DusmanTuru)(int)uyeler[i];
                    if (DalgaSavasSimulasyonu.SuruUyesi(t)) continue;
                    turler.Add(t);
                    ozel += (int)uyeler[i + 1];
                    bool uygun = evre == 0 ? t == DusmanTuru.Kosucu : evre == 1 ? t == DusmanTuru.Tukuren || t == DusmanTuru.KaranlikGuve : t == DusmanTuru.Kabuk || t == DusmanTuru.Dikenli;
                    Dogrula(uygun, $"{yer}: {t} {evre}. evreye uymaz");
                }
                Dogrula(turler.Count <= 1, yer + ": bir grupta tek ozel tur olmali");
                Dogrula(suru >= ozel * 2, $"{yer}: suru baskin olmali ({suru} / {ozel})");
            }
            foreach (SuruTanimi u in h.Suruler) Denetle(u.Konum.Y < h.EvreSinirlari[0] ? 0 : u.Konum.Y < h.EvreSinirlari[1] ? 1 : 2, u.Uyeler, "Suru " + u.Konum);
            foreach (JeneratorTanimi j in h.Jeneratorler)
            {
                var evreler = new[] { new List<float>(), new List<float>(), new List<float>() };
                float once = 0f;
                for (int i = 0; i < j.KusatmaPlani.Length; i += 3)
                {
                    float t = j.KusatmaPlani[i], oran = t / s.KusatmaSuresi;
                    Dogrula(t >= once && t < s.KusatmaSuresi - 3f, "Plan sirali olmali ve kusatma bitmeden sahaya cikmali: " + t);
                    once = t;
                    List<float> l = evreler[oran < s.EvreOrta ? 0 : oran < s.EvreSon ? 1 : 2];
                    l.Add(j.KusatmaPlani[i + 1]);
                    l.Add(j.KusatmaPlani[i + 2]);
                }
                for (int e = 0; e < 3; e++) Denetle(e, evreler[e].ToArray(), $"Kusatma {j.Konum} evre {e}");
                Dogrula((int)evreler[2][0] == (int)DusmanTuru.Kabuk || (int)evreler[2][0] == (int)DusmanTuru.Dikenli, "Sikistirmayi agir tur acmali");
            }

            // Simülasyon aynı evreleri yolda konumdan, kuşatmada şarjdan okur.
            DalgaSavasSimulasyonu sim = CevreSahnesi(new SimVektor2(0f, -39f));
            Dogrula(sim.KarsilasmaEvresi == KarsilasmaEvresi.Suru, "Alt orman suru evresidir");
            Dogrula(CevreSahnesi(new SimVektor2(12f, 5f)).KarsilasmaEvresi == KarsilasmaEvresi.Karisik, "Gecis karisik evredir");
            Dogrula(CevreSahnesi(new SimVektor2(0f, 24f)).KarsilasmaEvresi == KarsilasmaEvresi.Sikistirma, "Avlu sikistirma evresidir");
            DalgaSavasSimulasyonu k = CevreSahnesi(JeneratorOnu(h, 0));
            void Savun(float sure) { for (int i = 0; i < (int)Math.Round(sure / Adimlik); i++) { CaniDoldur(k); k.Adim(Adimlik, HareketNiyeti.Bos); } }
            Savun(1f);
            Dogrula(k.KusatmaSuruyor && k.KarsilasmaEvresi == KarsilasmaEvresi.Suru, "Kusatma suruyle baslamali");
            Savun(s.KusatmaSuresi * 0.5f - 1f);
            Dogrula(k.KarsilasmaEvresi == KarsilasmaEvresi.Karisik, "Kusatmanin ortasi karisiktir");
            Savun(s.KusatmaSuresi * 0.3f);
            Dogrula(k.KarsilasmaEvresi == KarsilasmaEvresi.Sikistirma, "Kusatmanin sonu sikistirmadir");
        }

        private static bool TekBasinaOkunur(DalgaSavasSimulasyonu sim, out string kim)
        {
            var turler = new HashSet<DusmanTuru>();
            foreach (DusmanVarligi d in sim.Dusmanlar)
                if (d.Hayatta && DalgaSavasSimulasyonu.OzelTehdit(d.Tur) && !d.YakinHamle && (d.SaldiriHazirliyor || d.Hucumda)) turler.Add(d.Tur);
            kim = string.Join(" + ", turler);
            return turler.Count <= 1;
        }

        // Dört tür aynı anda oyuncunun çevresinde: hepsi saldırır ama hiçbir an iki farklı uyarı birlikte görünmez.
        private static void FarkliTehditlerSiraylaSaldirirTesti()
        {
            SimVektor2 yer = new SimVektor2(-1f, 24.4f);
            DalgaSavasSimulasyonu sim = CevreSahnesi(yer);
            Dogur(sim, DusmanTuru.Kosucu, yer + new SimVektor2(4f, 0f));
            Dogur(sim, DusmanTuru.Tukuren, yer + new SimVektor2(0f, 4.4f));
            Dogur(sim, DusmanTuru.Dikenli, yer + new SimVektor2(-3f, 0f));
            Dogur(sim, DusmanTuru.KaranlikGuve, yer + new SimVektor2(2f, -3.6f));
            var olaylar = new List<DalgaOlayi>();
            for (int i = 0; i < 60 * 40; i++)
            {
                CaniDoldur(sim);
                foreach (DusmanVarligi d in sim.Dusmanlar) d.Can = d.MaxCan = 100000; // Kasa ve asit sırayı bozmasın.
                sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                Dogrula(TekBasinaOkunur(sim, out string kim), $"Iki farkli uyari ust uste binmemeli: {kim} ({i * Adimlik:0.0} sn)");
            }
            foreach (DalgaOlayTuru t in new[] { DalgaOlayTuru.KosucuUyariBasladi, DalgaOlayTuru.TukurenHazirlandi, DalgaOlayTuru.DikenliKilitlendi, DalgaOlayTuru.GuveGerildi })
                Dogrula(Say(olaylar, t) >= 2, $"Sira hicbir turu susturmamali: {t} {Say(olaylar, t)}");
        }

        // Gerçek kuşatma: türler sırayla sahaya çıkar, plan bütünüyle gelir ve sayı sınırlı kalır.
        private static void TehditSirasiAkisiKilitlemezTesti()
        {
            SektorHaritasi h = SektorHaritasi.OrmanSeferi();
            for (int sira = 0; sira < 2; sira++)
            {
                SektorHaritasi k = SektorHaritasi.OrmanSeferi();
                k.Jeneratorler = new[] { k.Jeneratorler[sira], k.Jeneratorler[1 - sira] };
                k.Baslangic = h.Jeneratorler[sira].Konum + new SimVektor2(1.4f, -2f);
                k.Suruler = Array.Empty<SuruTanimi>();
                k.Gezginler = Array.Empty<float[]>();
                var sim = new DalgaSavasSimulasyonu { Harita = k, FenerKisiti = true };
                sim.Baslat(SilahTuru.IgneTufegi);
                var olaylar = new List<DalgaOlayi>();
                var gelen = new HashSet<int>();
                int enCok = 0, zincir = 0;
                var ozel = new Dictionary<DusmanTuru, int>();
                for (int i = 0; i < 60 * 40 && !sim.Jeneratorler[0].Tamamlandi; i++)
                {
                    if (sim.Durum == SavasDurumu.KartSecimi) sim.KartSec(sim.SunulanKartlar[0].Id);
                    CaniDoldur(sim);
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                    zincir = Math.Max(zincir, sim.ZincirSayisi);
                    int canli = 0;
                    foreach (DusmanVarligi d in sim.Dusmanlar)
                    {
                        if (d.Hayatta) canli++;
                        if (gelen.Add(d.Id) && !DalgaSavasSimulasyonu.SuruUyesi(d.Tur)) { ozel.TryGetValue(d.Tur, out int n); ozel[d.Tur] = n + 1; }
                    }
                    enCok = Math.Max(enCok, canli);
                    Dogrula(TekBasinaOkunur(sim, out string kim), $"{sira + 1}. kusatmada iki uyari ust uste: {kim}");
                }
                Dogrula(sim.Jeneratorler[0].Tamamlandi, "Kusatma bitmeli");
                float[] plan = PlanIkilileri(k.Jeneratorler[0].KusatmaPlani);
                for (int i = 0; i < plan.Length; i += 2)
                {
                    var t = (DusmanTuru)(int)plan[i];
                    if (!DalgaSavasSimulasyonu.SuruUyesi(t)) Dogrula(ozel.ContainsKey(t), $"{sira + 1}. kusatmada {t} sahaya cikmali");
                }
                Dogrula(enCok <= 34, $"{sira + 1}. kusatmada saha okunur kalmali: {enCok}");
                Dogrula(zincir >= 10, $"{sira + 1}. kusatma x10 zincire izin vermeli: {zincir}");
            }
        }

        // ---- Kombo akışı ----

        private static void KomboAkisiHizlandirirTesti()
        {
            DalgaSavasSimulasyonu sim = CevreSahnesi(AcikYer, SilahTuru.IgneTufegi, true);
            Duran(sim, 900, AcikYer + new SimVektor2(0f, 3f), 1000000);
            var olaylar = new List<DalgaOlayi>();
            int Atis(float sure)
            {
                olaylar.Clear();
                for (int i = 0; i < (int)Math.Round(sure / Adimlik); i++)
                {
                    if (sim.ZincirSayisi > 0) ZinciriTazele(sim);
                    sim.Adim(Adimlik, HareketNiyeti.Bos, olaylar);
                }
                return Say(olaylar, DalgaOlayTuru.AtesEdildi);
            }
            int Adet(int n) { for (int i = 0; i < n; i++) Vur(sim, Duran(sim, 1000 + sim.OldurulenSayisi, AcikYer + new SimVektor2(6f, 0f), 1), 5, olaylar); return sim.ZincirSayisi; }

            Dogrula(!sim.AkisSuruyor && Math.Abs(sim.SaldiriTemposu - sim.SaldiriHizCarpani) < 1e-6f, "Zincir yokken akis olmamali");
            Dogrula(Adet(4) == 4 && !sim.AkisSuruyor, "x4 akis vermemeli");
            Dogrula(Adet(1) == 5 && sim.AkisSuruyor, "x5'te akis baslamali");
            Yakin(sim.SaldiriTemposu, sim.SaldiriHizCarpani * 1.10f, 0.0001f, "Akis saldiriyi %10 hizlandirmali");
            int akisli = Atis(24f);
            sim.Adim(Adimlik, Yuru(new SimVektor2(1f, 0f)));
            for (int i = 0; i < 6; i++) { ZinciriTazele(sim); sim.Adim(Adimlik, Yuru(new SimVektor2(i % 2 == 0 ? 1f : -1f, 0f))); }
            Yakin(sim.OyuncuHiz.Uzunluk, sim.Sabitler.OyuncuHiz * 1.06f, 0.001f, "Akis yuruyusu %6 hizlandirmali");
            Dogrula(Adet(7) == 12 && sim.AkisSuruyor, "x5 ustunde akis surmeli");

            // Zincir kopunca ikisi de aynı anda biter.
            Bekle(sim, sim.Sabitler.ZincirSuresi + 0.05f);
            Dogrula(sim.ZincirSayisi == 0 && !sim.AkisSuruyor && Math.Abs(sim.SaldiriTemposu - sim.SaldiriHizCarpani) < 1e-6f, "Zincir kopunca akis bitmeli");
            int duz = Atis(24f);
            float oran = akisli / (float)duz;
            Dogrula(oran > 1.05f && oran < 1.13f, $"Akis gercek atis sayisini artirmali: {duz} -> {akisli}");
            for (int i = 0; i < 6; i++) sim.Adim(Adimlik, Yuru(new SimVektor2(i % 2 == 0 ? 1f : -1f, 0f)));
            Yakin(sim.OyuncuHiz.Uzunluk, sim.Sabitler.OyuncuHiz, 0.001f, "Akis bitince yuruyus eski hizina donmeli");
        }

        private static void ZinciriTazele(DalgaSavasSimulasyonu sim) =>
            typeof(DalgaSavasSimulasyonu).GetProperty("ZincirKalan").GetSetMethod(true).Invoke(sim, new object[] { sim.Sabitler.ZincirSuresi });

        // ---- Kapsam ----

        // Cam Sera ve eski tek arenalı Orman haritası: can, tempo, nişan ve kuşatma bileşimi değişmedi.
        private static void DengeProfiliOrmanaOzelTesti()
        {
            foreach (SektorHaritasi h in new[] { SektorHaritasi.FideTezgahi(), SektorHaritasi.OrmanGecidi() })
            {
                Dogrula(!h.KomboAkisi && !h.KirilganSuru && h.EvreSinirlari.Length == 0, h.Ad + " denge profilini acmamali");
                var sim = new DalgaSavasSimulasyonu { Harita = h, FenerKisiti = true };
                sim.Baslat(SilahTuru.IgneTufegi);
                Dogrula(Dogur(sim, DusmanTuru.Bit, new SimVektor2(0f, 0f)).MaxCan == sim.Sabitler.BitCan && Dogur(sim, DusmanTuru.Kazici, new SimVektor2(0f, 0f)).MaxCan == sim.Sabitler.KaziciCan, h.Ad + " canlari degismemeli");
                typeof(DalgaSavasSimulasyonu).GetProperty("ZincirSayisi").GetSetMethod(true).Invoke(sim, new object[] { 20 });
                Dogrula(!sim.AkisSuruyor && Math.Abs(sim.SaldiriTemposu - 1f) < 1e-6f, h.Ad + " kombo akisi tanimamali");
            }
            Dogrula(SavasSabitleri.Varsayilan().BitCan == 12 && SavasSabitleri.Varsayilan().KaziciCan == 30, "Cam Sera canlari sabit kalmali");
        }
    }
}

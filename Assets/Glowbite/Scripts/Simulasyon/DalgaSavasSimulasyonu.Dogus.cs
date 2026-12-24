using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    public sealed class BocekYuvasi
    {
        public int Id;
        public SimVektor2 Konum;
        /// <summary>Sıfırdan büyükken yuva titreşir; bitmeden düşman çıkmaz.</summary>
        public float UyariKalan;
        public bool Mesgul;
    }

    // Adil doğuş: her düşman görüş dışı bir girişten veya titreşmiş bir yuvadan gelir.
    // Güvenli kaynak yoksa grup bekler; çıkış anında kaynak güvensizse başka kaynağa kayar.
    public sealed partial class DalgaSavasSimulasyonu
    {
        private sealed class DogusGrubu
        {
            public readonly List<DusmanTuru> Uyeler = new List<DusmanTuru>(4);
            public float Zaman;
            public int Sonraki;
            public float AralikKalan;
            /// <summary>-1 seçilmedi; 0..giriş-1 giriş; sonrası yuva.</summary>
            public int Kaynak = -1;
            public int Kacinilan = -1;
            public bool Uyur;
            /// <summary>Sahadaki başka tür tehdidi beklediği süre.</summary>
            public float Bekledi;
        }

        private static readonly float[] GrupZamanlari = { 0f, 5f, 10f, 15f }; // kurallar.json campaign.spawnAt
        private const float DalgaArasiSn = 1.2f;
        private const float BosAlandaBeklemeSn = 0.6f;
        private const int SuruEsigi = 6;
        private const int YakinKaynakSecenegi = 3;

        public List<BocekYuvasi> Yuvalar { get; } = new List<BocekYuvasi>(8);
        private readonly List<DogusGrubu> _gruplar = new List<DogusGrubu>(16);
        private readonly List<SimVektor2> _girisler = new List<SimVektor2>(16);
        private readonly List<int> _kaynakAday = new List<int>(24);
        private float _dogusSaat;
        private int _sonKaynak = -1;

        public int BekleyenDusmanSayisi
        {
            get
            {
                int say = 0;
                for (int i = 0; i < _gruplar.Count; i++) say += _gruplar[i].Uyeler.Count - _gruplar[i].Sonraki;
                return say;
            }
        }

        private void KaynaklariKur()
        {
            _girisler.Clear();
            Yuvalar.Clear();
            _gruplar.Clear();
            Damlalar.Clear();
            _sonrakiDamlaId = 1;
            _dogusSaat = 0f;
            _sonKaynak = -1;
            if (Harita != null)
            {
                _girisler.AddRange(Harita.Girisler);
                for (int i = 0; i < Harita.Yuvalar.Length; i++) Yuvalar.Add(new BocekYuvasi { Id = i, Konum = Harita.Yuvalar[i] });
                return;
            }
            // Haritasız arenada (test) girişler kenar ve köşelerdir.
            float x = ArenaYariGenislik - 0.8f, y = ArenaYariDerinlik - 0.8f;
            for (int i = -1; i <= 1; i++)
            {
                for (int j = -1; j <= 1; j++)
                {
                    if (i != 0 || j != 0) _girisler.Add(new SimVektor2(i * x, j * y));
                }
            }
        }

        // 6-10. dalgalar. Makaracı henüz kodda yok; yerine Tokmak gelir (test kilitler).
        private static readonly int[,] IkinciDurak =
        {
            // Bit, Koşucu, Kabuk, Tokmak, Tüküren, Kazıcı, Anaç
            { 12, 0, 3, 0, 2, 0, 0 },
            { 12, 4, 0, 0, 0, 2, 0 },
            { 14, 0, 0, 0, 4, 0, 2 },
            { 16, 3, 4, 0, 0, 0, 0 },
            { 8, 0, 0, 1, 0, 0, 0 }
        };

        /// <summary>Dalga bileşimi. 1-3 ve 6-10 TasarimVerisi/sera_dalgalari.json ile uyumludur (test kilitler).</summary>
        public static int DalgaAdedi(int duzen, DusmanTuru tur)
        {
            if (duzen >= 6 && duzen <= 10) return IkinciDurak[duzen - 6, (int)tur];
            switch (tur)
            {
                case DusmanTuru.Bit: return duzen == 3 ? 10 : duzen == 4 ? 14 : duzen == 5 ? 6 : 12;
                case DusmanTuru.Kosucu: return duzen == 2 ? 2 : duzen == 3 ? 3 : duzen == 4 ? 4 : 0;
                case DusmanTuru.Kabuk: return duzen == 3 ? 1 : duzen == 4 ? 2 : 0;
                case DusmanTuru.Tokmak: return duzen == 5 ? 1 : 0;
                default: return 0;
            }
        }

        // Son dalga boss. Eski arenada fazladan dalgalar 4., sektörde 9. dalga düzenini tekrarlar.
        private int DalgaDuzeni(int dalga)
        {
            if (SektorAkisiVar) return dalga >= ToplamDalga ? 10 : Math.Min(dalga, 9);
            return dalga >= ToplamDalga ? 5 : Math.Min(dalga, 4);
        }

        private void DalgaDogur(int dalga, List<DalgaOlayi> olaylar, bool kalanlariKoru = false)
        {
            if (kalanlariKoru) Dusmanlar.RemoveAll(d => !d.Hayatta);
            else Dusmanlar.RemoveAll(d => !d.Hayatta || d.Tur != DusmanTuru.AltinBocek);
            BekleyenleriBirak();
            _bossDogdu = false;

            int duzen = DalgaDuzeni(dalga);
            float ilk = dalga == 1 ? 0f : DalgaArasiSn;
            GruplaraBol(DusmanTuru.Tokmak, DalgaAdedi(duzen, DusmanTuru.Tokmak), ilk, 0);
            if (SeferVar && KusatmaAsamasi)
            {
                // Yolun sürüleri haritadadır; gezginler SeferIlerlet'ten gelir.
            }
            else if (JeneratorHazir)
            {
                // Eşik geçilene kadar yalnız öncü grup vardır; gerisi kuşatmayla akar.
                GrupEkle(DusmanTuru.Bit, Sabitler.KusatmaOncuBit, ilk);
            }
            else if (!PlaniKur(duzen, ilk))
            {
                GruplaraBol(DusmanTuru.Bit, DalgaAdedi(duzen, DusmanTuru.Bit), ilk, 0);
                // Koşucu ve Kabuk ilk gruptan sonra, sürüden ayrı bir kaynaktan gelir.
                GruplaraBol(DusmanTuru.Kosucu, DalgaAdedi(duzen, DusmanTuru.Kosucu), ilk, 1);
                GruplaraBol(DusmanTuru.Kabuk, DalgaAdedi(duzen, DusmanTuru.Kabuk), ilk, 1);
                GruplaraBol(DusmanTuru.Tukuren, DalgaAdedi(duzen, DusmanTuru.Tukuren), ilk, 1);
                GruplaraBol(DusmanTuru.Kazici, DalgaAdedi(duzen, DusmanTuru.Kazici), ilk, 1);
                GruplaraBol(DusmanTuru.Anac, DalgaAdedi(duzen, DusmanTuru.Anac), ilk, 1);
            }

            _dogusSaat = 0f;
            DalgaBaslangicDusmanSayisi = BekleyenDusmanSayisi + CanliDusmanSayisi();
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DalgaBasladi, dalga, OyuncuKonum, OyuncuKonum, dalga));
            DogusIlerlet(0f, olaylar);
        }

        private void GruplaraBol(DusmanTuru tur, int adet, float ilk, int ilkGrup)
        {
            if (Harita == null || tur == DusmanTuru.Tokmak)
            {
                for (int i = 0; i < adet; i++) GrupEkle(tur, 1, Harita == null ? 0f : ilk);
                return;
            }
            int dilim = GrupZamanlari.Length - ilkGrup;
            for (int g = 0; g < dilim; g++)
            {
                int pay = adet * (g + 1) / dilim - adet * g / dilim;
                if (pay > 0) GrupEkle(tur, pay, ilk + GrupZamanlari[ilkGrup + g]);
            }
        }

        private void GrupEkle(DusmanTuru tur, int adet, float zaman)
        {
            var g = new DogusGrubu { Zaman = zaman };
            for (int i = 0; i < adet; i++) g.Uyeler.Add(tur);
            _gruplar.Add(g);
        }

        private void DogusIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            _dogusSaat += dt;
            if (Harita != null && !KusatmaSuruyor) BosAlandaIleriAl();

            for (int i = 0; i < _gruplar.Count; i++)
            {
                DogusGrubu g = _gruplar[i];
                if (g.Zaman > _dogusSaat) continue;

                if (g.Kaynak < 0)
                {
                    if (TehditBekler(g, dt)) continue;
                    g.Kaynak = KaynakSec(g.Uyeler[g.Sonraki], g.Kacinilan);
                    if (g.Kaynak < 0) { g.Kacinilan = -1; continue; } // Ertelendi: sonraki adımda yine denenir.
                    g.AralikKalan = 0f;
                    _sonKaynak = g.Kaynak;
                    BocekYuvasi yeni = YuvaBul(g.Kaynak);
                    if (yeni != null)
                    {
                        if (g.Sonraki == 0) g.Uyur = GrupUyurMu(g.Uyeler[0], yeni.Konum);
                        yeni.Mesgul = true;
                        yeni.UyariKalan = Sabitler.YuvaUyari;
                        olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YuvaTitredi, yeni.Id, yeni.Konum, OyuncuKonum, (int)(Sabitler.YuvaUyari * 1000f)));
                        continue;
                    }
                }

                BocekYuvasi yuva = YuvaBul(g.Kaynak);
                if (yuva != null && yuva.UyariKalan > 0f)
                {
                    yuva.UyariKalan = Math.Max(0f, yuva.UyariKalan - dt);
                    if (yuva.UyariKalan > 0f) continue;
                }

                g.AralikKalan -= dt;
                while (g.Sonraki < g.Uyeler.Count && g.AralikKalan <= 0f)
                {
                    DusmanTuru tur = g.Uyeler[g.Sonraki];
                    SimVektor2 yer = CikisNoktasi(g.Kaynak, g.Sonraki, tur);
                    if (!GuvenliMi(yer, tur, yuva != null))
                    {
                        if (yuva != null) yuva.Mesgul = false;
                        g.Kacinilan = g.Kaynak;
                        g.Kaynak = -1;
                        break;
                    }
                    TekDogur(tur, yer);
                    if (g.Uyur) Uyut(Dusmanlar[Dusmanlar.Count - 1]);
                    g.Sonraki++;
                    if (Harita != null) g.AralikKalan += Sabitler.DogusAraligi;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanDogdu, _sonrakiDusmanId - 1, KaynakKonumu(g.Kaynak < 0 ? 0 : g.Kaynak), yer, yuva != null ? 1 : 0));
                }

                if (g.Sonraki < g.Uyeler.Count) continue;
                if (yuva != null) yuva.Mesgul = false;
                _gruplar.RemoveAt(i--);
            }
        }

        // Sahada az düşman kaldıysa sıradaki grubun saati beklenmez: sürü kalabalık akar, alan boş kalmaz.
        private void BosAlandaIleriAl()
        {
            if (DalgaNo > 1 && _dogusSaat < DalgaArasiSn) return;
            if (CanliDusmanSayisi() - UyuyanSayisi > SuruEsigi) return;
            float sonraki = float.MaxValue;
            for (int i = 0; i < _gruplar.Count; i++) sonraki = Math.Min(sonraki, _gruplar[i].Zaman);
            if (sonraki < float.MaxValue && sonraki > _dogusSaat + BosAlandaBeklemeSn)
                _dogusSaat = sonraki - BosAlandaBeklemeSn;
        }

        // Güvenli kaynaklardan yakın olanlar arasından seçer; bir öncekini ve kaçınılanı mümkünse tekrarlamaz.
        private int KaynakSec(DusmanTuru tur, int kacinilan)
        {
            _kaynakAday.Clear();
            int toplam = _girisler.Count + Yuvalar.Count;
            for (int k = 0; k < toplam; k++)
            {
                BocekYuvasi y = YuvaBul(k);
                if (k == kacinilan || (y != null && (y.Mesgul || tur == DusmanTuru.Tokmak && !GirislerOrtulu))) continue;
                if (tur == DusmanTuru.Tokmak && y == null && Harita != null && k >= Harita.TokmakGirisAdedi) continue;
                // Seferde küçükler yalnız yakındaki yuvalardan çıkar; uzaktaki yuva ve ışığın değdiği yer sessizdir.
                if (tur != DusmanTuru.Tokmak && SeferVar && (y == null || SimVektor2.Mesafe(y.Konum, OyuncuKonum) > Sabitler.SeferYuvaMenzili || GuvenliBolgede(y.Konum))) continue;
                if (GuvenliMi(CikisNoktasi(k, 0, tur), tur, y != null)) _kaynakAday.Add(k);
            }
            // Kuşatma yuvalardan akar; güvenli yuva kalmadıysa kenar girişleri devreye girer.
            if (KusatmaSuruyor && _kaynakAday.Exists(k => k >= _girisler.Count)) _kaynakAday.RemoveAll(k => k < _girisler.Count);
            if (_kaynakAday.Count > 1) _kaynakAday.Remove(_sonKaynak);
            if (_kaynakAday.Count == 0) return -1;

            int secenek = Harita == null ? _kaynakAday.Count : Math.Min(YakinKaynakSecenegi, _kaynakAday.Count);
            for (int i = 0; i < secenek && Harita != null; i++)
            {
                int enYakin = i;
                for (int j = i + 1; j < _kaynakAday.Count; j++)
                {
                    if (SimVektor2.Mesafe(KaynakKonumu(_kaynakAday[j]), OyuncuKonum) < SimVektor2.Mesafe(KaynakKonumu(_kaynakAday[enYakin]), OyuncuKonum)) enYakin = j;
                }
                int gecici = _kaynakAday[i]; _kaynakAday[i] = _kaynakAday[enYakin]; _kaynakAday[enYakin] = gecici;
            }
            return _kaynakAday[Math.Min(secenek - 1, (int)(Rnd01() * secenek))];
        }

        private bool GirislerOrtulu => Harita != null && Harita.GirislerOrtulu;

        private BocekYuvasi YuvaBul(int kaynak) => kaynak >= _girisler.Count ? Yuvalar[kaynak - _girisler.Count] : null;

        private SimVektor2 KaynakKonumu(int kaynak) => kaynak < _girisler.Count ? _girisler[kaynak] : Yuvalar[kaynak - _girisler.Count].Konum;

        // Üyeler üst üste binmesin diye kaynağın çevresine dizilir; engel ve kenar düzeltmesi burada biter.
        private SimVektor2 CikisNoktasi(int kaynak, int sira, DusmanTuru tur)
        {
            SimVektor2 p = KaynakKonumu(kaynak);
            if (sira > 0)
            {
                double a = sira * 2.4;
                p += new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * 0.7f;
            }
            return EngellerdenCikar(p, TurYaricapi(tur) + 0.15f);
        }

        /// <summary>
        /// Çıkış noktası adil mi? Düşman en hızlı hâliyle bile <see cref="SavasSabitleri.TepkiPayi"/> saniyeden önce
        /// duran oyuncuya değemez; kenar girişi ayrıca ekranda görünmez.
        /// </summary>
        public bool GuvenliMi(SimVektor2 yer, DusmanTuru tur, bool yuva)
        {
            float mesafe = SimVektor2.Mesafe(yer, OyuncuKonum);
            float gereken = TurHizi(tur) * AktifBolum.HizCarpani * Sabitler.TepkiPayi + TurYaricapi(tur) + Sabitler.OyuncuYaricap;
            if (mesafe < gereken) return false;
            if (yuva) return mesafe >= Sabitler.YuvaMinMesafe;
            // Harita ekrana sığıyorsa giriş, fenerin erişemediği siste örtülüdür.
            if (GirislerOrtulu) return mesafe >= Sabitler.FenerMenzil;
            return Harita == null || !GorusIcinde(yer, TurYaricapi(tur) + Sabitler.GorusPayi);
        }

        /// <summary>
        /// Takip kamerasının yerde gördüğü dönük dikdörtgen. En uzun telefon oranına (9:21) göre sabittir;
        /// böylece doğuş yeri cihaza bağlı değişmez.
        /// </summary>
        public bool GorusIcinde(SimVektor2 p, float pay = 0f)
        {
            double r = Sabitler.GorusSapma * Math.PI / 180.0;
            var ileri = new SimVektor2((float)Math.Sin(r), (float)Math.Cos(r));
            var sag = new SimVektor2(ileri.Y, -ileri.X);
            SimVektor2 fark = p - (OyuncuKonum + ileri * Sabitler.GorusIleri);
            return Math.Abs(SimVektor2.Nokta(fark, sag)) <= Sabitler.GorusYariEn + pay &&
                   Math.Abs(SimVektor2.Nokta(fark, ileri)) <= Sabitler.GorusYariBoy + pay;
        }

        private float TurHizi(DusmanTuru tur)
        {
            switch (tur)
            {
                // Ritimli haritada bu, adımın en hızlı anıdır; ortalama RitimCarpani ile düşer.
                case DusmanTuru.Bit: return TurRitmi ? Sabitler.BitRitimHiz : 2.15f;
                case DusmanTuru.Kosucu: return 2.95f;
                case DusmanTuru.Kabuk: return TurRitmi ? Sabitler.KabukRitimHiz : 1.45f;
                case DusmanTuru.Tukuren: return Sabitler.TukurenHiz;
                // Kazıcı gömülü doğar; adil doğuş payı en hızlı hâline göre ölçülür.
                case DusmanTuru.Kazici: return Sabitler.KaziciToprakAltiHiz;
                case DusmanTuru.Anac: return Sabitler.AnacHiz;
                case DusmanTuru.Dikenli: return Sabitler.DikenliHiz;
                case DusmanTuru.KaranlikGuve: return Sabitler.GuveHiz;
                default: return 1.55f;
            }
        }

        private static float TurYaricapi(DusmanTuru tur)
        {
            switch (tur)
            {
                case DusmanTuru.Bit: return 0.42f;
                case DusmanTuru.Kosucu: return 0.50f;
                case DusmanTuru.Kabuk: return 0.68f;
                case DusmanTuru.Tukuren: return 0.50f;
                case DusmanTuru.Kazici: return 0.55f;
                case DusmanTuru.Anac: return 0.75f;
                case DusmanTuru.Dikenli: return 0.52f;
                case DusmanTuru.KaranlikGuve: return 0.42f;
                default: return 1.35f;
            }
        }

        private void TakviyeDogur(List<DalgaOlayi> olaylar)
        {
            if (Harita == null)
            {
                for (int i = 0; i < Sabitler.JeneratorTakviyeBit; i++) GrupEkle(DusmanTuru.Bit, 1, _dogusSaat);
                for (int i = 0; i < Sabitler.JeneratorTakviyeKosucu; i++) GrupEkle(DusmanTuru.Kosucu, 1, _dogusSaat);
            }
            else
            {
                if (Sabitler.JeneratorTakviyeBit > 0) GrupEkle(DusmanTuru.Bit, Sabitler.JeneratorTakviyeBit, _dogusSaat);
                if (Sabitler.JeneratorTakviyeKosucu > 0) GrupEkle(DusmanTuru.Kosucu, Sabitler.JeneratorTakviyeKosucu, _dogusSaat);
            }
            DalgaBaslangicDusmanSayisi += Sabitler.JeneratorTakviyeBit + Sabitler.JeneratorTakviyeKosucu;
            DogusIlerlet(0f, olaylar);
        }

        private void TekDogur(DusmanTuru tur, SimVektor2 konum)
        {
            DusmanVarligi d = new DusmanVarligi { Id = _sonrakiDusmanId++, Tur = tur, Konum = konum, Hayatta = true, Hiz = TurHizi(tur), Yaricap = TurYaricapi(tur) };
            switch (tur)
            {
                case DusmanTuru.Bit:
                    d.MaxCan = KirilganSuru ? Sabitler.KirilganBitCan : Sabitler.BitCan; d.XpDegeri = 1; d.TemasHasari = Sabitler.BitTemasHasar;
                    break;
                case DusmanTuru.Kosucu:
                    d.MaxCan = Sabitler.KosucuCan; d.XpDegeri = 2; d.TemasHasari = Sabitler.KosucuHasar; d.SaldiriSoguma = 1.4f;
                    break;
                case DusmanTuru.Kabuk:
                    d.MaxCan = Sabitler.KabukCan; d.XpDegeri = 3; d.TemasHasari = Sabitler.KabukTemasHasar;
                    break;
                case DusmanTuru.Tokmak:
                    d.MaxCan = SinifPasifi ? (int)Math.Round(420 * Sabitler.PasifBossCan) : 420; d.XpDegeri = 0; d.TemasHasari = 16; d.SaldiriSoguma = 1.8f;
                    break;
                case DusmanTuru.Tukuren:
                    d.MaxCan = Sabitler.TukurenCan; d.XpDegeri = 2; d.TemasHasari = Sabitler.TukurenTemasHasar; d.SaldiriSoguma = Sabitler.TukurenIlkBekleme;
                    break;
                case DusmanTuru.Kazici:
                    d.MaxCan = KirilganSuru ? Sabitler.KirilganKaziciCan : Sabitler.KaziciCan; d.XpDegeri = 3; d.TemasHasari = Sabitler.KaziciHasar; d.SaldiriSoguma = Sabitler.KaziciIlkBekleme;
                    d.Gomulu = true;
                    break;
                case DusmanTuru.Anac:
                    d.MaxCan = Sabitler.AnacCan; d.XpDegeri = 4; d.TemasHasari = Sabitler.AnacTemasHasar; d.SaldiriSoguma = Sabitler.AnacIlkBekleme;
                    break;
                case DusmanTuru.Dikenli:
                    d.MaxCan = Sabitler.DikenliCan; d.XpDegeri = 3; d.TemasHasari = Sabitler.DikenliHasar; d.SaldiriSoguma = Sabitler.DikenliIlkBekleme;
                    d.Gomulu = true;
                    break;
                case DusmanTuru.KaranlikGuve:
                    d.MaxCan = Sabitler.GuveCan; d.XpDegeri = 2; d.TemasHasari = Sabitler.GuveHasar; d.SaldiriSoguma = Sabitler.GuveIlkBekleme;
                    break;
            }
            if (tur == DusmanTuru.Tokmak) _bossDogdu = true;
            // Tokmak'ın canı tehditle artmaz: iki jeneratörü de yakmak ceza olmaz.
            float gece = tur == DusmanTuru.Tokmak ? 1f : 1f + Sabitler.TehditCanArtisi * GeceTehdidi;
            d.MaxCan = (int)Math.Round(d.MaxCan * AktifBolum.CanCarpani * gece);
            d.Hiz *= AktifBolum.HizCarpani;
            d.Can = d.MaxCan;
            d.BakinisYon = (OyuncuKonum - konum).Normalize();
            if (d.BakinisYon.UzunlukKare < 0.5f) d.BakinisYon = new SimVektor2(0f, -1f);
            Dusmanlar.Add(d);
            // Oyuncu gizliyken çıkan böcek de onun yerini bilmez.
            if (Gizli) AramayaGec(d);
        }
    }
}

using System;
using System.Globalization;

namespace Glowbite.Simulasyon
{
    public enum YukseltmeTuru
    {
        Hasar = 0,
        MenzilHiz = 1,
        Can = 2
    }

    /// <summary>Koşu başında uygulanan kalıcı artışlar. default = hiçbir etki yok.</summary>
    public struct KosuBonusu
    {
        public float HasarArtisi;
        public float MenzilArtisi;
        public float PeriyotAzalisi;
        public int EkCan;
        public float EkMiknatis;
        public float PolenArtisi;
    }

    /// <summary>Koşu sonunda kazanılan Polen dökümü.</summary>
    public struct KosuOdulu
    {
        public int Dalga;
        public int Dusman;
        public int Jenerator;
        public int Zafer;
        /// <summary>Bölüm ödül çarpanının eklediği pay.</summary>
        public int BolumEki;
        public int SeraEki;
        /// <summary>Altın Ateşböceği; hiçbir çarpan uygulanmaz.</summary>
        public int Altin;
        /// <summary>Lanetli sandık ve gizli köşe; hiçbir çarpan uygulanmaz.</summary>
        public int Kesif;
        /// <summary>İntikam Böceği; hiçbir çarpan uygulanmaz.</summary>
        public int Intikam;
        public int Toplam => Dalga + Dusman + Jenerator + Zafer + BolumEki + SeraEki + Altin + Kesif + Intikam;

        /// <summary>Daha önce ödenenin üstünde kalan pay; hiçbir kalem eksiye düşmez.</summary>
        public KosuOdulu Kalan(KosuOdulu odenen) => Birlestir(odenen, (a, b) => Math.Max(0, a - b));
        public KosuOdulu EnCok(KosuOdulu diger) => Birlestir(diger, Math.Max);

        private KosuOdulu Birlestir(KosuOdulu o, Func<int, int, int> f) => new KosuOdulu
        {
            Dalga = f(Dalga, o.Dalga),
            Dusman = f(Dusman, o.Dusman),
            Jenerator = f(Jenerator, o.Jenerator),
            Zafer = f(Zafer, o.Zafer),
            BolumEki = f(BolumEki, o.BolumEki),
            SeraEki = f(SeraEki, o.SeraEki),
            Altin = f(Altin, o.Altin),
            Kesif = f(Kesif, o.Kesif),
            Intikam = f(Intikam, o.Intikam)
        };
    }

    public enum SiradakiOdulTuru
    {
        /// <summary>Alınacak bir şey kalmadı.</summary>
        Yok = 0,
        /// <summary>Kalan: Polen. 0 ise yükseltme hemen alınabilir.</summary>
        Yukseltme = 1,
        /// <summary>Kalan: ulaşılacak dalga sayısı.</summary>
        SeraDalga = 2,
        /// <summary>İlk zaferle açılan son yuva. Kalan: zafere kadar geçilecek dalga.</summary>
        SeraZafer = 3
    }

    /// <summary>Koşu sonunda gösterilen en yakın somut hedef.</summary>
    public struct SiradakiOdul
    {
        public SiradakiOdulTuru Tur;
        public YukseltmeTuru Yukseltme;
        /// <summary>Yükseltmenin çıkacağı seviye veya Sera yuvası.</summary>
        public int Sira;
        public int Kalan;
        /// <summary>0..1 tamamlanan pay.</summary>
        public float Oran;
    }

    /// <summary>
    /// Kalıcı ödül, yükseltme ve Sera kuralları. Değerler kurallar.json "meta" (test kilitler).
    /// Polen yalnız oynayarak kazanılır; dereceli koşuda hiçbir artış uygulanmaz.
    /// </summary>
    public static class KaliciKurallar
    {
        public const int DalgaPoleni = 8;
        public const int PolenBasinaDusman = 2;
        public const int JeneratorPoleni = 20;

        public const int AzamiSeviye = 5;
        public static readonly int[] Fiyatlar = { 60, 120, 200, 300, 420 };
        public const float HasarAdimi = 0.08f;
        public const float MenzilAdimi = 0.04f;
        public const float PeriyotAdimi = 0.04f;
        public const int CanAdimi = 10;

        public const int SeraYuvaSayisi = 3;
        public const int SeraYuva1Dalga = 2;
        public const int SeraYuva2Dalga = 3;
        public const int SeraCan = 10;
        public const float SeraMiknatis = 0.6f;
        public const float SeraPolenArtisi = 0.10f;

        public const int TohumYayiFiyati = 300;
        /// <summary>Şu an istenen Polen; sınıf teste açıksa 0. Kilit fiyatı Siniflar.Tumu içinde bekler.</summary>
        public static int SilahFiyati(SilahTuru silah) => silah == SilahTuru.TohumYayi ? TohumYayiFiyati : Siniflar.Bul(silah).GecerliFiyat;

        public static KosuOdulu OdulHesapla(int tamamlananDalga, int oldurulen, bool jenerator, int zaferPoleni, float polenArtisi, float bolumCarpani = 1f)
        {
            var odul = new KosuOdulu
            {
                Dalga = Math.Max(0, tamamlananDalga) * DalgaPoleni,
                Dusman = Math.Max(0, oldurulen) / PolenBasinaDusman,
                Jenerator = jenerator ? JeneratorPoleni : 0,
                Zafer = Math.Max(0, zaferPoleni)
            };
            odul.BolumEki = (int)Math.Round(odul.Toplam * (bolumCarpani - 1f));
            odul.SeraEki = (int)Math.Round(odul.Toplam * polenArtisi);
            return odul;
        }
    }

    /// <summary>Kalıcı oyuncu kaydı. Depolama (PlayerPrefs) sunum katmanındadır.</summary>
    public sealed class KaliciKayit
    {
        public int Polen;
        public int Seviye = 1;
        public int EnIyiDalga;
        public int ZaferSayisi;
        /// <summary>0 = seçili yuva yok, 1..3 = aktif Sera yuvası.</summary>
        public int AktifSeraYuvasi;

        private readonly int[] _seviyeler = new int[3];
        /// <summary>Bit i = Bolumler.Tumu[i] en az bir kez kazanıldı.</summary>
        private int _kazanilanBolumler;
        private int _seciliBolum;
        /// <summary>Bit i = (SilahTuru)i Polenle açıldı. Ücretsiz silahlar bit gerektirmez.</summary>
        private int _acikSilahlar;
        private int _seciliSilah = (int)SilahTuru.KokCekici;
        private int _seciliYanSilah = (int)YanSilahTuru.YayBicagi;

        /// <summary>Oyuncuyu son deviren böcek; sonraki seferde İntikam Böceği olur. Yoksa null.</summary>
        public DusmanTuru? IntikamHedefi { get; private set; }

        /// <summary>İntikam alınınca çağrılır. Aynı koşuda başka bir tür oyuncuyu devirdiyse yeni hedef kalır.</summary>
        public bool IntikamTemizle(DusmanTuru yenilen)
        {
            if (IntikamHedefi != yenilen) return false;
            IntikamHedefi = null;
            return true;
        }

        public bool SilahAcikMi(SilahTuru silah) =>
            KaliciKurallar.SilahFiyati(silah) == 0 || (_acikSilahlar & (1 << (int)silah)) != 0;

        public SilahTuru SeciliSilah => SilahAcikMi((SilahTuru)_seciliSilah) ? (SilahTuru)_seciliSilah : SilahTuru.KokCekici;

        /// <summary>Yalnız açık silah seçilir.</summary>
        public bool SilahSec(SilahTuru silah)
        {
            if (!SilahAcikMi(silah)) return false;
            _seciliSilah = (int)silah;
            return true;
        }

        public YanSilahTuru SeciliYanSilah => (YanSilahTuru)_seciliYanSilah;

        public bool YanSilahSec(YanSilahTuru yanSilah)
        {
            int idx = (int)yanSilah;
            if (idx < 0 || idx >= YanSilahlar.Tumu.Length) return false;
            _seciliYanSilah = idx;
            return true;
        }

        /// <summary>Kilitli silahı Polenle bir kez açar ve seçer.</summary>
        public bool SilahAl(SilahTuru silah)
        {
            int fiyat = KaliciKurallar.SilahFiyati(silah);
            if (SilahAcikMi(silah) || Polen < fiyat) return false;
            Polen -= fiyat;
            _acikSilahlar |= 1 << (int)silah;
            return SilahSec(silah);
        }

        public bool BolumKazanildiMi(string id)
        {
            int sira = Bolumler.Sira(id);
            return sira >= 0 && (_kazanilanBolumler & (1 << sira)) != 0;
        }

        public bool BolumAcikMi(string id)
        {
            int sira = Bolumler.Sira(id);
            if (sira < 0) return false;
            string gerekli = Bolumler.Tumu[sira].Gerekli;
            return gerekli == null || BolumKazanildiMi(gerekli);
        }

        public BolumTanimi SeciliBolum
        {
            get
            {
                BolumTanimi b = Bolumler.Tumu[_seciliBolum];
                return BolumAcikMi(b.Id) ? b : Bolumler.Ilk;
            }
        }

        /// <summary>Yalnız açık bölüm seçilir.</summary>
        public bool BolumSec(string id)
        {
            if (!BolumAcikMi(id)) return false;
            _seciliBolum = Bolumler.Sira(id);
            return true;
        }

        public int YukseltmeSeviyesi(YukseltmeTuru tur) => _seviyeler[(int)tur];

        /// <summary>Sonraki seviyenin fiyatı; azami seviyede -1.</summary>
        public int Fiyat(YukseltmeTuru tur)
        {
            int seviye = _seviyeler[(int)tur];
            return seviye >= KaliciKurallar.AzamiSeviye ? -1 : KaliciKurallar.Fiyatlar[seviye];
        }

        public bool AlinabilirMi(YukseltmeTuru tur)
        {
            int fiyat = Fiyat(tur);
            return fiyat >= 0 && Polen >= fiyat;
        }

        public bool SatinAl(YukseltmeTuru tur)
        {
            if (!AlinabilirMi(tur)) return false;
            Polen -= Fiyat(tur);
            _seviyeler[(int)tur]++;
            return true;
        }

        public bool SeraYuvasiAcikMi(int yuva)
        {
            switch (yuva)
            {
                case 1: return EnIyiDalga >= KaliciKurallar.SeraYuva1Dalga;
                case 2: return EnIyiDalga >= KaliciKurallar.SeraYuva2Dalga;
                case 3: return ZaferSayisi > 0;
                default: return false;
            }
        }

        /// <summary>Tamamlanmaya en yakın hedef: Atölye yükseltmesi (Polen) veya sıradaki Sera yuvası (dalga, ilk zafer).</summary>
        public SiradakiOdul Siradaki(int toplamDalga)
        {
            var en = new SiradakiOdul { Oran = -1f };
            for (int i = 0; i < _seviyeler.Length; i++)
            {
                int fiyat = Fiyat((YukseltmeTuru)i);
                if (fiyat < 0) continue;
                SiradakiSec(ref en, new SiradakiOdul
                {
                    Tur = SiradakiOdulTuru.Yukseltme, Yukseltme = (YukseltmeTuru)i, Sira = _seviyeler[i] + 1,
                    Kalan = Math.Max(0, fiyat - Polen), Oran = Math.Min(1f, Polen / (float)fiyat)
                });
            }
            for (int yuva = 1; yuva <= KaliciKurallar.SeraYuvaSayisi; yuva++)
            {
                if (SeraYuvasiAcikMi(yuva)) continue;
                bool zafer = yuva == KaliciKurallar.SeraYuvaSayisi;
                int hedef = yuva == 1 ? KaliciKurallar.SeraYuva1Dalga : yuva == 2 ? KaliciKurallar.SeraYuva2Dalga : toplamDalga + 1;
                SiradakiSec(ref en, new SiradakiOdul
                {
                    Tur = zafer ? SiradakiOdulTuru.SeraZafer : SiradakiOdulTuru.SeraDalga, Sira = yuva,
                    Kalan = Math.Max(1, hedef - EnIyiDalga), Oran = Math.Min(0.95f, EnIyiDalga / (float)hedef)
                });
                break;
            }
            if (en.Tur == SiradakiOdulTuru.Yok) en.Oran = 1f;
            return en;
        }

        // Eşitlikte önce gelen (ucuz ve hemen alınabilir yükseltme) kalır.
        private static void SiradakiSec(ref SiradakiOdul en, SiradakiOdul aday)
        {
            if (aday.Oran > en.Oran) en = aday;
        }

        /// <summary>Açık yuvayı aktif eder; aktif yuvaya yeniden basmak kapatır. Aynı anda tek bonus.</summary>
        public bool SeraSec(int yuva)
        {
            if (!SeraYuvasiAcikMi(yuva)) return false;
            AktifSeraYuvasi = AktifSeraYuvasi == yuva ? 0 : yuva;
            return true;
        }

        public KosuBonusu Bonus()
        {
            var bonus = new KosuBonusu
            {
                HasarArtisi = _seviyeler[0] * KaliciKurallar.HasarAdimi,
                MenzilArtisi = _seviyeler[1] * KaliciKurallar.MenzilAdimi,
                PeriyotAzalisi = _seviyeler[1] * KaliciKurallar.PeriyotAdimi,
                EkCan = _seviyeler[2] * KaliciKurallar.CanAdimi
            };
            if (SeraYuvasiAcikMi(AktifSeraYuvasi))
            {
                if (AktifSeraYuvasi == 1) bonus.EkCan += KaliciKurallar.SeraCan;
                else if (AktifSeraYuvasi == 2) bonus.EkMiknatis = KaliciKurallar.SeraMiknatis;
                else bonus.PolenArtisi = KaliciKurallar.SeraPolenArtisi;
            }
            return bonus;
        }

        /// <summary>Biten koşunun ödülünü ve ilerlemesini kayda işler. Koşu sürüyorsa bir şey yapmaz.</summary>
        public void KosuIsle(DalgaSavasSimulasyonu sim)
        {
            if (sim.Durum != SavasDurumu.Zafer && sim.Durum != SavasDurumu.Yenilgi) return;
            Polen += sim.Odul.Toplam;
            Seviye = Math.Max(Seviye, sim.Seviye);
            EnIyiDalga = Math.Max(EnIyiDalga, sim.IlerlemeDalgasi);
            // Boss, avcı veya asit devirdiyse eski hedef yerinde kalır.
            if (sim.DevirenTur.HasValue) IntikamHedefi = sim.DevirenTur;
            if (sim.Durum == SavasDurumu.Zafer)
            {
                ZaferSayisi++;
                _kazanilanBolumler |= 1 << Bolumler.Sira(sim.AktifBolum.Id);
            }
        }

        public string Yaz()
        {
            return string.Join(";", new[] { Polen, Seviye, EnIyiDalga, ZaferSayisi, AktifSeraYuvasi, _seviyeler[0], _seviyeler[1], _seviyeler[2], _kazanilanBolumler, _seciliBolum, _acikSilahlar, _seciliSilah, IntikamHedefi.HasValue ? (int)IntikamHedefi.Value + 1 : 0, _seciliYanSilah });
        }

        /// <summary>Boş veya bozuk alanlar varsayılana döner; değerler geçerli aralığa kırpılır.</summary>
        public static KaliciKayit Oku(string metin)
        {
            var kayit = new KaliciKayit();
            string[] p = (metin ?? "").Split(';');
            int Al(int i) => i < p.Length && int.TryParse(p[i], NumberStyles.Integer, CultureInfo.InvariantCulture, out int v) ? Math.Max(0, v) : 0;

            kayit.Polen = Al(0);
            kayit.Seviye = Math.Max(1, Al(1));
            kayit.EnIyiDalga = Al(2);
            kayit.ZaferSayisi = Al(3);
            kayit.AktifSeraYuvasi = Math.Min(Al(4), KaliciKurallar.SeraYuvaSayisi);
            for (int i = 0; i < 3; i++) kayit._seviyeler[i] = Math.Min(Al(5 + i), KaliciKurallar.AzamiSeviye);
            kayit._kazanilanBolumler = Al(8) & ((1 << Bolumler.Tumu.Length) - 1);
            // Bölüm öncesi kayıtlarda her zafer Cam Sera zaferidir.
            if (p.Length <= 8 && kayit.ZaferSayisi > 0) kayit._kazanilanBolumler = 1;
            kayit._seciliBolum = Al(9) < Bolumler.Tumu.Length ? Al(9) : 0;
            kayit._acikSilahlar = Al(10);
            // Silah seçimi saklanmayan eski kayıtlarda savaş Kök Çekici ile oynanıyordu.
            if (p.Length > 11) kayit._seciliSilah = Math.Min(Al(11), (int)SilahTuru.IsikEldiveni);
            // 0 = hedef yok; eski kayıtlarda alan bulunmaz.
            int intikam = Al(12) - 1;
            if (intikam >= 0 && DalgaSavasSimulasyonu.IntikamOlabilir((DusmanTuru)intikam)) kayit.IntikamHedefi = (DusmanTuru)intikam;
            if (p.Length > 13)
            {
                int ys = Al(13);
                if (ys < YanSilahlar.Tumu.Length) kayit._seciliYanSilah = ys;
            }
            return kayit;
        }
    }
}

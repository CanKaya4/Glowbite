using System;

namespace Glowbite.Simulasyon
{
    // Keskin hareket, bağımsız nişan ve tür ritmi. Üçü de haritaya bağlıdır (SektorHaritasi.KeskinHareket /
    // BagimsizNisan / TurRitmi); kapalı haritada hiçbir sayı değişmez. Veri: kurallar.json "sharpControl",
    // "freeAim", "rhythm" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public bool KeskinHareket => Harita != null && Harita.KeskinHareket;
        /// <summary>Fener ve ana silah yürüyüş yönünden bağımsız olarak en yakın tehdide döner.</summary>
        public bool BagimsizNisan => FenerKisiti && Harita != null && Harita.BagimsizNisan;
        public bool TurRitmi => Harita != null && Harita.TurRitmi;

        /// <summary>Fenerin kilitlendiği tehdit; menzilde kimse yoksa null.</summary>
        public DusmanVarligi NisanHedefi { get; private set; }

        private float _kalkis, _nisanKilit, _nisanBos, _atisKilit;
        /// <summary>Gövde, fener ve silah son atışın yönünde kilitli (yalnız bağımsız nişanda).</summary>
        public bool AtisKilitli => _atisKilit > 0f;

        private void KontrolSifirla()
        {
            NisanHedefi = null;
            _kalkis = _nisanKilit = _nisanBos = _atisKilit = 0f;
        }

        // ---- Hareket ----

        // Yön anında döner; yalnız durgundan kalkışta hız çok kısa sürede dolar. Parmak kalkınca hız sıfırdır.
        private void KeskinHizAyarla(float dt, HareketNiyeti niyet)
        {
            if (niyet.Buyukluk <= 0f || niyet.Yon.UzunlukKare <= 1e-6f)
            {
                _kalkis = 0f;
                OyuncuHiz = SimVektor2.Sifir;
                return;
            }
            _kalkis = Math.Min(1f, _kalkis + dt / Sabitler.KalkisSuresi);
            OyuncuYon = niyet.Yon.Normalize();
            OyuncuHiz = OyuncuYon * (Sabitler.OyuncuHiz * Math.Min(1f, niyet.Buyukluk / Sabitler.TamHizPayi) * _kalkis * (HizPatlamaKalan > 0f ? Sabitler.GolgeHizCarpani : 1f) * (AkisSuruyor ? 1f + Sabitler.AkisHareket : 1f));
        }

        // ---- Bağımsız nişan ----

        private void NisanIlerlet(float dt)
        {
            if (_nisanKilit > 0f) _nisanKilit -= dt;
            DusmanVarligi yeni = NisanSec();
            if (yeni != NisanHedefi) _nisanKilit = Sabitler.NisanSadakat;
            NisanHedefi = yeni;
            // Ok yoldayken ışık ve gövde başka hedefe kaymaz.
            if (_atisKilit > 0f) { _atisKilit -= dt; return; }

            SimVektor2 hedefYon;
            if (yeni != null)
            {
                _nisanBos = Sabitler.NisanBosBekleme;
                hedefYon = yeni.Konum - OyuncuKonum;
                if (hedefYon.UzunlukKare < 0.01f) return;
                hedefYon = hedefYon.Normalize();
            }
            else
            {
                // İki düşman arasında fener savrulmaz; duran oyuncunun ışığı da son baktığı yerde kalır.
                if (_nisanBos > 0f) { _nisanBos -= dt; return; }
                if (OyuncuHiz.UzunlukKare >= 0.01f) hedefYon = OyuncuYon;
                else if (!KoseyeDonuk(out hedefYon)) return;
            }

            double nokta = Math.Max(-1.0, Math.Min(1.0, SimVektor2.Nokta(FenerYon, hedefYon)));
            float fark = (float)(Math.Acos(nokta) * 180.0 / Math.PI);
            // Uzak açıda sabit hız, yaklaşınca yumuşak oturma. Üstel pay kare hızından bağımsızdır.
            float adim = Math.Min(Sabitler.NisanDonusDerece * dt, fark * (1f - (float)Math.Exp(-Sabitler.NisanYumusama * dt)) + 20f * dt);
            FenerYon = YoneDon(FenerYon, hedefYon, adim);
        }

        private DusmanVarligi NisanSec()
        {
            DusmanVarligi oncelik = OncelikliDusman;
            if (oncelik != null && !oncelik.Gomulu && NisanUzakligi(oncelik) <= Sabitler.FenerMenzil) return oncelik;

            DusmanVarligi en = null;
            float enKisa = Sabitler.FenerMenzil;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                // Fener uyuyana kendiliğinden kilitlenmez; onu oyuncunun yürüyüş yönü aydınlatır.
                if (!d.Hayatta || d.Gomulu || d.Algi == DusmanAlgisi.Uyku) continue;
                float m = NisanUzakligi(d);
                if (m <= enKisa) { enKisa = m; en = d; }
            }

            DusmanVarligi eski = NisanHedefi;
            if (eski == null || !eski.Hayatta || eski.Gomulu || en == eski) return en;
            float eskiUzaklik = NisanUzakligi(eski);
            if (eskiUzaklik > Sabitler.NisanBirakma) return en;
            return en == null || _nisanKilit > 0f || enKisa > eskiUzaklik - Sabitler.NisanDegistirmePayi ? eski : en;
        }

        // Altın yalnız tehditler yakında değilken hedef olur: ödül oyuncuyu savunmasız bırakmaz.
        private float NisanUzakligi(DusmanVarligi d) =>
            SimVektor2.Mesafe(d.Konum, OyuncuKonum) - d.Yaricap + (d.Tur == DusmanTuru.AltinBocek ? Sabitler.AltinNisanPayi : 0f);

        // ---- Tür ritmi ----

        /// <summary>Bit atıla atıla, Kabuk ağır ağır basar. Tavan 1'dir: d.Hiz her zaman en hızlı andır.</summary>
        private float RitimCarpani(DusmanVarligi d)
        {
            if (!TurRitmi) return 1f;
            bool bit = d.Tur == DusmanTuru.Bit;
            if (!bit && d.Tur != DusmanTuru.Kabuk) return 1f;
            float alt = bit ? Sabitler.BitRitimAlt : Sabitler.KabukRitimAlt;
            // Aynı grubun üyeleri birlikte atılır.
            float faz = d.AdimFazi * (bit ? Sabitler.BitRitimSiklik : Sabitler.KabukRitimSiklik) + (bit ? GrupNo(d.Id) : d.Id) * 0.37f;
            float s = 0.5f + 0.5f * (float)Math.Sin(faz * 2.0 * Math.PI);
            return alt + (1f - alt) * s * s * (3f - 2f * s);
        }

        private int GrupNo(int id) => (Math.Max(1, id) - 1) / Sabitler.BitGrup;

        // Üçlü aynı yandan gelir, ardışık üçlüler ayrı yanlara açılır: sürü değil, küçük gruplar çevreler.
        private float GrupSeridi(int id)
        {
            float serit = Serit(GrupNo(id) + 1) + ((Math.Max(1, id) - 1) % Sabitler.BitGrup - 1) * 0.12f;
            return Math.Max(-1f, Math.Min(1f, serit));
        }

        // Koşucu dibe girmez: tutma uzaklığında yan yan dolanır, fazla yaklaşan oyuncudan açılır.
        private SimVektor2 KosucuGezin(DusmanVarligi d, SimVektor2 yon, float mesafe)
        {
            float yan = Serit(d.Id) < 0f ? -1f : 1f;
            if (Math.Sin(d.AdimFazi * 1.1 + d.Id) < -0.45) yan = -yan;
            float r = Math.Max(-1f, Math.Min(1f, (mesafe - Sabitler.KosucuTutma) / Sabitler.KosucuTutmaPayi));
            var dik = new SimVektor2(-yon.Y, yon.X);
            return (yon * r + dik * (yan * (1f - 0.6f * Math.Abs(r)))).Normalize();
        }

        /// <summary>Ortak kural 0,85 sn tabanıdır; ritimli haritada Koşucu kısa ama parlak uyarır (DECISIONS.md madde 11).</summary>
        private float KosucuUyariSuresi => TurRitmi ? Sabitler.KosucuRitimUyari : Math.Max(MinUyariSuresi, Sabitler.KosucuUyari);

        // Kısa uyarılar üst üste binmez: bir Koşucu gerilirken veya atılırken öbürü bekler.
        private bool KosucuSirasiUygun(DusmanVarligi kim)
        {
            if (!TurRitmi) return true;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d == kim || !d.Hayatta || d.Tur != DusmanTuru.Kosucu) continue;
                if (d.HucumHazirligi || d.Hucumda && !d.YakinHamle) return false;
                // Yeni bitmiş hamle: soğuma henüz baştadır.
                if (d.SaldiriSoguma > Sabitler.KosucuHamleSoguma - Sabitler.KosucuAraligi) return false;
            }
            return true;
        }

        // Hafif gövde belirgin seker, zırhlı gövde yerinden oynamaz; gerisi ortak değerde kalır.
        private float SekmeMesafesi(DusmanVarligi d, float itme)
        {
            if (!TurRitmi) return itme;
            switch (d.Tur)
            {
                case DusmanTuru.Bit:
                case DusmanTuru.KaranlikGuve:
                case DusmanTuru.Kazici: return Math.Max(itme, Sabitler.HafifSekme + 0.4f * itme);
                case DusmanTuru.Kabuk: return itme * Sabitler.KabukSekmePayi;
                default: return itme;
            }
        }

        // ---- Dalga planı ----

        private bool PlaniKur(int duzen, float ilk)
        {
            if (Harita == null || duzen < 1 || duzen > Harita.DalgaPlani.Length) return false;
            float[] p = Harita.DalgaPlani[duzen - 1];
            for (int i = 0; i + 2 < p.Length; i += 3) GrupEkle((DusmanTuru)(int)p[i + 1], (int)p[i + 2], ilk + p[i]);
            return p.Length > 0;
        }
    }
}

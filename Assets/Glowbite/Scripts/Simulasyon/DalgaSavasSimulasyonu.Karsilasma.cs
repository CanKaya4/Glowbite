using System;

namespace Glowbite.Simulasyon
{
    public enum KarsilasmaEvresi
    {
        /// <summary>Alt bölge / kuşatmanın başı: bol kırılgan sürü, az Koşucu.</summary>
        Suru = 0,
        /// <summary>Orta geçiş / kuşatmanın ortası: sürüye aralıklı Tüküren veya Güve eşlik eder.</summary>
        Karisik = 1,
        /// <summary>Üst avlu / kuşatmanın sonu: Kabuk veya Dikenli önderliğinde sıkıştırma.</summary>
        Sikistirma = 2
    }

    // Karşılaşma koreografisi: hangi evrede kim gelir ve farklı türden tehditler nasıl sıraya girer.
    // Yalnız SektorHaritasi.EvreSinirlari / KirilganSuru haritalarında; kapalı haritada hiçbir sayı değişmez.
    // Veri: kurallar.json "encounter", "swarmProfile" ve orman_seferi.json "siegePlan" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        private bool KirilganSuru => Harita != null && Harita.KirilganSuru;
        private bool EvreVar => Harita != null && Harita.EvreSinirlari.Length >= 2;

        public static bool SuruUyesi(DusmanTuru tur) => tur == DusmanTuru.Bit || tur == DusmanTuru.Kazici;

        /// <summary>Kendi okuma biçimi olan tür: atılan, tüküren, yerden fırlayan, uçan. İki farklısı üst üste binmez.</summary>
        public static bool OzelTehdit(DusmanTuru tur) =>
            tur == DusmanTuru.Kosucu || tur == DusmanTuru.Tukuren || tur == DusmanTuru.Dikenli || tur == DusmanTuru.KaranlikGuve;

        /// <summary>Kuşatmada şarj oranına, yolda oyuncunun bulunduğu bölgeye göre.</summary>
        public KarsilasmaEvresi KarsilasmaEvresi
        {
            get
            {
                if (KusatmaSuruyor)
                    return JeneratorSarjOrani < Sabitler.EvreOrta ? Simulasyon.KarsilasmaEvresi.Suru : JeneratorSarjOrani < Sabitler.EvreSon ? Simulasyon.KarsilasmaEvresi.Karisik : Simulasyon.KarsilasmaEvresi.Sikistirma;
                if (!EvreVar || OyuncuKonum.Y < Harita.EvreSinirlari[0]) return Simulasyon.KarsilasmaEvresi.Suru;
                return OyuncuKonum.Y < Harita.EvreSinirlari[1] ? Simulasyon.KarsilasmaEvresi.Karisik : Simulasyon.KarsilasmaEvresi.Sikistirma;
            }
        }

        private bool KusatmaPlaniKur()
        {
            if (!SeferVar) return false;
            float[] p = Harita.Jeneratorler[AktifJeneratorSirasi].KusatmaPlani;
            for (int i = 0; i + 2 < p.Length; i += 3) GrupEkle((DusmanTuru)(int)p[i + 1], (int)p[i + 2], _dogusSaat + p[i]);
            return p.Length > 0;
        }

        // Yeni tür, sahadaki öteki türün hesabı görülene dek bekler; süre sınırlıdır, oyuncu oyalanarak akışı durduramaz.
        private bool TehditBekler(DogusGrubu g, float dt)
        {
            DusmanTuru tur = g.Uyeler[g.Sonraki];
            if (!EvreVar || !OzelTehdit(tur) || g.Bekledi >= Sabitler.TehditBekleme || !BaskaTehditVar(tur)) return false;
            g.Bekledi += dt;
            return true;
        }

        private bool BaskaTehditVar(DusmanTuru tur)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d.Hayatta && d.Tur != tur && OzelTehdit(d.Tur) && d.Algi != DusmanAlgisi.Uyku && SimVektor2.Mesafe(d.Konum, OyuncuKonum) <= Sabitler.TehditAlani) return true;
            }
            return false;
        }

        /// <summary>Başka türden bir tehdit gerilirken veya atılırken hamle başlamaz: her uyarı tek başına okunur.</summary>
        private bool TehditSirasiUygun(DusmanVarligi kim)
        {
            if (!EvreVar) return true;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d != kim && d.Hayatta && d.Tur != kim.Tur && OzelTehdit(d.Tur) && !d.YakinHamle && (d.SaldiriHazirliyor || d.Hucumda)) return false;
            }
            return true;
        }
    }
}

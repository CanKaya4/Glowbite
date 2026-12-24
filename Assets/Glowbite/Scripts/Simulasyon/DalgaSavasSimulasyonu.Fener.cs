using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    // Fener konisi ve aktif skil akışı. Sayılar kurallar.json "lantern" ve "lanternFlash" (test kilitler).
    // Diğer sınıf skillerinin etkisi DalgaSavasSimulasyonu.Siniflar.cs içindedir.
    public sealed partial class DalgaSavasSimulasyonu
    {
        /// <summary>
        /// Açıkken Mira'nın silahları (ana silah, İğne, Yay Bıçağı) yalnız fener konisindeki veya acil temas
        /// mesafesindeki hedefe kilitlenir ve vurur. Pırpır, Cep Kulesi, alan etkileri ve sekmeler etkilenmez.
        /// Kapalıyken eski hedefleme aynen geçerlidir.
        /// </summary>
        public bool FenerKisiti { get; set; }

        /// <summary>
        /// Koninin ekseni: yürüyüş yönünü sınırlı dönüş hızıyla izler, dururken son yönünü korur.
        /// <see cref="BagimsizNisan"/> haritasında önce menzildeki en yakın tehdide döner.
        /// </summary>
        public SimVektor2 FenerYon { get; private set; } = SimVektor2.Ileri;

        /// <summary>Koninin anlık tam açısı (derece).</summary>
        public float FenerAcisi => (ParlamaSuruyor ? Sabitler.FenerGenisAci : Sabitler.FenerAci) * LanetCarpani;
        public float FenerMenzili => Sabitler.FenerMenzil;

        /// <summary>
        /// Gövdenin baktığı yön: fenerle aynı; yalnız koni dışındaki acil hedefe vururken ona döner.
        /// Bağımsız nişanda atış feneri de döndürür, bu yüzden ikisi hiç ayrılmaz.
        /// </summary>
        public SimVektor2 GovdeYonu
        {
            get
            {
                if (!FenerKisiti) return OyuncuBakis;
                if (BagimsizNisan) return FenerYon;
                return Nisanda && SimVektor2.Nokta(_nisanYon, FenerYon) < YariAciKosinusu(FenerAcisi) ? _nisanYon : FenerYon;
            }
        }

        private void FenerSifirla()
        {
            FenerYon = OyuncuYon;
            SkilBekleme = 0f;
            SkilKalan = 0f;
            _skilIstendi = false;
            _parlamaVurulan.Clear();
        }

        private void FenerIlerlet(float dt)
        {
            if (BagimsizNisan) NisanIlerlet(dt);
            else FenerYon = YoneDon(FenerYon, OyuncuYon, Sabitler.FenerDonusDerece * dt);
        }

        /// <summary>Gövdesi ışığa değen hedef konide sayılır: ekranda aydınlık görünen vurulabilir.</summary>
        public bool KonideMi(SimVektor2 nokta, float yaricap = 0f) =>
            KoniIcinde(OyuncuKonum, FenerYon, FenerAcisi, FenerMenzili, nokta, yaricap);

        private static bool KoniIcinde(SimVektor2 merkez, SimVektor2 yon, float aci, float menzil, SimVektor2 nokta, float yaricap)
        {
            SimVektor2 ara = nokta - merkez;
            float uzaklik = ara.Uzunluk;
            if (uzaklik <= yaricap || uzaklik < 1e-4f) return true;
            if (uzaklik - yaricap > menzil) return false;
            double yari = aci * 0.5 * Math.PI / 180.0 + Math.Asin(yaricap / uzaklik);
            return yari >= Math.PI || SimVektor2.Nokta(ara / uzaklik, yon) >= (float)Math.Cos(yari) - 1e-5f;
        }

        /// <summary>Mira'nın silahları bu noktadaki hedefe saldırabilir mi?</summary>
        public bool FenerIzinVerir(SimVektor2 nokta, float yaricap) =>
            !FenerKisiti || SimVektor2.Mesafe(nokta, OyuncuKonum) - yaricap <= Sabitler.FenerYakinTemas || KonideMi(nokta, yaricap);

        private bool Aydinlik(DusmanVarligi d) => FenerIzinVerir(d.Konum, d.Yaricap);
        private bool Aydinlik(PatlayanKasa k) => FenerIzinVerir(k.Konum, Sabitler.KasaGovdeYaricap);

        private static float YariAciKosinusu(float derece) => (float)Math.Cos(derece * 0.5f * Math.PI / 180.0);

        // ---- Aktif skil ----

        /// <summary>Eldeki silahın skili.</summary>
        public SkilTanimi AktifSkil => Skiller.SilahSkili(Silah);
        public float SkilBekleme { get; private set; }
        /// <summary>Süren skilin kalan etkisi.</summary>
        public float SkilKalan { get; private set; }
        public bool SkilHazir => SkilBekleme <= 0f && !_skilIstendi;
        /// <summary>1: yeni kullanıldı, 0: hazır.</summary>
        public float SkilBeklemeOrani => Math.Max(0f, Math.Min(1f, SkilBekleme / AktifSkil.Bekleme));

        /// <summary>Atölye hasar artışı eklenmiş skil hasarı.</summary>
        public int SkilHasari => (int)Math.Round(AktifSkil.Hasar * (1f + _bonus.HasarArtisi));

        private bool ParlamaSuruyor => SkilKalan > 0f && AktifSkil.Tur == SkilTuru.FenerParlamasi;
        private bool _skilIstendi;
        private readonly HashSet<int> _parlamaVurulan = new HashSet<int>();

        /// <summary>Buton isteği; etki bir sonraki Adim'da başlar. Bekleme sürerken veya savaş durmuşken reddedilir.</summary>
        public bool SkilKullan()
        {
            if (Durum != SavasDurumu.DevamEdiyor || Duraklatildi || !SkilHazir) return false;
            _skilIstendi = true;
            return true;
        }

        private void SkilIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (SkilBekleme > 0f) SkilBekleme = Math.Max(0f, SkilBekleme - dt);
            if (SkilKalan > 0f) SkilKalan = Math.Max(0f, SkilKalan - dt);
            // Mantarın yayında basılan skil inişte başlar.
            if (_skilIstendi && !UcusSuruyor)
            {
                _skilIstendi = false;
                // Çalıdan atılan skil oyuncuyu açığa çıkarır ve pusu sayılır.
                CalidanCik(CalidanCikis.Kendi, olaylar);
                _skilPusu = PusuHarca();
                SkilBekleme = AktifSkil.Bekleme;
                SkilKalan = AktifSkil.Sure;
                SkilBaslat(olaylar);
            }
            if (SkilKalan <= 0f) return;

            switch (AktifSkil.Tur)
            {
                case SkilTuru.FenerParlamasi: ParlamaUygula(olaylar); break;
                case SkilTuru.IsikKapani: KapanIlerlet(dt, olaylar); break;
            }
        }

        private void SkilBaslat(List<DalgaOlayi> olaylar)
        {
            SkilTuru tur = AktifSkil.Tur;
            if (tur == SkilTuru.ParlakHucum) HucumaKalk();
            SimVektor2 uc = tur == SkilTuru.KokSarsintisi ? OyuncuKonum : tur == SkilTuru.ParlakHucum ? _hucumBitis : OyuncuKonum + FenerYon * FenerMenzili;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.SkilKullanildi, (int)tur, OyuncuKonum, uc, (int)(AktifSkil.Sure * 1000f)));
            switch (tur)
            {
                case SkilTuru.FenerParlamasi: _parlamaVurulan.Clear(); break;
                case SkilTuru.KokSarsintisi: Sarsinti(SkilHasari, olaylar); break;
                case SkilTuru.IsikKapani: KapanKur(); break;
                case SkilTuru.ParlakHucum: HucumVuruslari(olaylar); break;
            }
        }

        // Geniş koniye giren her düşman parlama başına bir kez hasar alır ve sersemler. Boss sersemlemez.
        private void ParlamaUygula(List<DalgaOlayi> olaylar)
        {
            KonidekileriTetikle(OyuncuKonum, FenerYon, FenerAcisi, olaylar);
            int hasar = SkilHasari;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || !KonideMi(d.Konum, d.Yaricap) || !_parlamaVurulan.Add(d.Id)) continue;
                if (d.Tur != DusmanTuru.Tokmak)
                {
                    HamleyiBoz(d);
                    d.SersemKalan = Math.Max(d.SersemKalan, AktifSkil.Sersem);
                }
                DusmanaHasarVer(d, PusuluHasar(d, hasar, _skilPusu, OyuncuKonum, olaylar), OyuncuKonum, _skilPusu, olaylar, 0f);
            }
        }
    }
}

using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    public enum KasaDurumu
    {
        Hazir = 0,
        Fitil = 1,
        Patladi = 2
    }

    public sealed class PatlayanKasa
    {
        public int Id;
        public SimVektor2 Konum;
        public KasaDurumu Durum;
        public float FitilKalan;
    }

    // Kırmızı kasa, kısa dokunma önceliği ve Pırpır'ın Kabuk arkasına geçişi.
    public sealed partial class DalgaSavasSimulasyonu
    {
        public List<PatlayanKasa> Kasalar { get; } = new List<PatlayanKasa>(8);

        public float OncelikKalan { get; private set; }
        private int _oncelikDusmanId;
        private int _oncelikKasaId;

        /// <summary>Pırpır'ın sahadaki yeri; Kabuk'a vururken hasar yönü buradan ölçülür.</summary>
        public SimVektor2 PetKonum { get; private set; }
        /// <summary>Pırpır şu an bir Kabuk'un arkasına uçuyor veya orada bekliyor.</summary>
        public bool PetDolaniyor { get; private set; }
        private bool _petArkada;
        private float _petBekleme;

        private const float PetMenzil = 8f;

        private void KasalariKur()
        {
            Kasalar.Clear();
            OncelikBirak();
            if (Harita == null) return;
            for (int i = 0; i < Harita.Kasalar.Length; i++) Kasalar.Add(new PatlayanKasa { Id = i + 1, Konum = Harita.Kasalar[i] });
        }

        private void KasaAtesle(PatlayanKasa k, List<DalgaOlayi> olaylar)
        {
            if (k.Durum != KasaDurumu.Hazir) return;
            k.Durum = KasaDurumu.Fitil;
            k.FitilKalan = Sabitler.KasaFitil;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KasaFitilYandi, k.Id, k.Konum, k.Konum, (int)(Sabitler.KasaFitil * 1000f)));
        }

        private void KasalariIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Kasalar.Count; i++)
            {
                PatlayanKasa k = Kasalar[i];
                if (k.Durum == KasaDurumu.Hazir)
                {
                    for (int j = 0; j < Dusmanlar.Count; j++)
                    {
                        DusmanVarligi d = Dusmanlar[j];
                        if (!DalgayaSayilir(d) || d.Gomulu || d.Algi == DusmanAlgisi.Uyku || SimVektor2.Mesafe(d.Konum, k.Konum) - d.Yaricap > Sabitler.KasaTetikYaricap) continue;
                        KasaAtesle(k, olaylar);
                        break;
                    }
                }
                else if (k.Durum == KasaDurumu.Fitil)
                {
                    k.FitilKalan -= dt;
                    if (k.FitilKalan <= 0.0001f) KasaPatlat(k, olaylar);
                }
            }
        }

        // Oyuncu patlamadan zarar görmez (Docs/03_Kontrol.md). Her kasa koşuda bir kez patlar.
        private void KasaPatlat(PatlayanKasa k, List<DalgaOlayi> olaylar)
        {
            k.Durum = KasaDurumu.Patladi;
            k.FitilKalan = 0f;
            int isabet = 0, zincirOnce = ZincirSayisi;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || SimVektor2.Mesafe(d.Konum, k.Konum) - d.Yaricap > Sabitler.KasaYaricap) continue;
                isabet++;
                if (d.Tur != DusmanTuru.Tokmak) HamleyiBoz(d);
                DusmanaHasarVer(d, Sabitler.KasaHasar, k.Konum, true, olaylar, Sabitler.KasaItme, true);
            }
            CevreyiUyandir(k.Konum, Sabitler.UykuKasa, UyanmaNedeni.Kasa, olaylar);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KasaPatladi, k.Id, k.Konum, k.Konum, isabet, true));
            // Kasayla çoklu ölüm eşik beklemeden görünür.
            if (!ZincirGorunur && ZincirSayisi - zincirOnce >= 2) ZincirGoster(k.Konum, olaylar);
            for (int i = 0; i < Kasalar.Count; i++)
            {
                if (SimVektor2.Mesafe(Kasalar[i].Konum, k.Konum) <= Sabitler.KasaYaricap) KasaAtesle(Kasalar[i], olaylar);
            }
        }

        private void HamleyiBoz(DusmanVarligi d)
        {
            if (!d.SaldiriHazirliyor && !d.Hucumda) return;
            d.SaldiriHazirliyor = false;
            d.HucumHazirligi = false;
            d.Hucumda = false;
            if (d.YakinHamle) { d.YakinHamle = false; d.YakinSoguma = Sabitler.YakinHamleSoguma; }
            d.SaldiriSoguma = 1.2f;
        }

        /// <summary>Yay içindeki kasalar da hasar almış sayılır.</summary>
        private void YaydakiKasalariAtesle(float menzil, SimVektor2 yon, float esik, bool fenerli, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Kasalar.Count; i++)
            {
                SimVektor2 ara = Kasalar[i].Konum - OyuncuKonum;
                float uzaklik = ara.Uzunluk;
                if (uzaklik - Sabitler.KasaGovdeYaricap > menzil || fenerli && !Aydinlik(Kasalar[i])) continue;
                if (uzaklik <= Sabitler.CekicYakinTemas || SimVektor2.Nokta(ara / uzaklik, yon) >= esik) KasaAtesle(Kasalar[i], olaylar);
            }
        }

        // ---- Hedef önceliği ----

        public static bool ElitMi(DusmanTuru tur) => tur == DusmanTuru.Kabuk || tur == DusmanTuru.Tokmak;

        private bool PetSaldirabilir => PirpirAktif;

        private float SilahMenzili
        {
            get
            {
                switch (Silah)
                {
                    case SilahTuru.IgneTufegi: return IgneMenzili;
                    case SilahTuru.TohumYayi: return TohumMenzili;
                    case SilahTuru.TohumAsasi: return AsaMenzili;
                    case SilahTuru.IsikEldiveni: return EldivenMenzili;
                    default: return CekicMenzili;
                }
            }
        }

        /// <summary>En uzun otomatik saldırının menzili; hedef bunun dışına çıkınca öncelik düşer.</summary>
        public float OncelikMenzili => PetSaldirabilir ? Math.Max(SilahMenzili, PetMenzil) : SilahMenzili;

        /// <summary>Kısa dokunulan yerdeki elit düşmana veya kasaya öncelik verir. Hedef yoksa mevcut öncelik değişmez.</summary>
        public bool OncelikVer(SimVektor2 nokta)
        {
            if (Durum != SavasDurumu.DevamEdiyor || Duraklatildi) return false;
            float enIyi = Sabitler.OncelikDokunmaPayi;
            int dusman = 0, kasa = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                float m = SimVektor2.Mesafe(d.Konum, nokta) - d.Yaricap;
                if (!d.Hayatta || d.Gomulu || !ElitMi(d.Tur) && d.Tur != DusmanTuru.AltinBocek || m > enIyi || SimVektor2.Mesafe(d.Konum, OyuncuKonum) > OncelikMenzili) continue;
                enIyi = m; dusman = d.Id; kasa = 0;
            }
            for (int i = 0; i < Kasalar.Count; i++)
            {
                PatlayanKasa k = Kasalar[i];
                float m = SimVektor2.Mesafe(k.Konum, nokta) - Sabitler.KasaGovdeYaricap;
                if (k.Durum != KasaDurumu.Hazir || m > enIyi || SimVektor2.Mesafe(k.Konum, OyuncuKonum) > OncelikMenzili) continue;
                enIyi = m; dusman = 0; kasa = k.Id;
            }
            if (dusman == 0 && kasa == 0) return false;
            _oncelikDusmanId = dusman;
            _oncelikKasaId = kasa;
            OncelikKalan = Sabitler.OncelikSuresi;
            return true;
        }

        public DusmanVarligi OncelikliDusman
        {
            get
            {
                for (int i = 0; _oncelikDusmanId != 0 && i < Dusmanlar.Count; i++)
                    if (Dusmanlar[i].Id == _oncelikDusmanId && Dusmanlar[i].Hayatta) return Dusmanlar[i];
                return null;
            }
        }

        public PatlayanKasa OncelikliKasa
        {
            get
            {
                for (int i = 0; _oncelikKasaId != 0 && i < Kasalar.Count; i++)
                    if (Kasalar[i].Id == _oncelikKasaId && Kasalar[i].Durum == KasaDurumu.Hazir) return Kasalar[i];
                return null;
            }
        }

        private void OncelikBirak()
        {
            _oncelikDusmanId = 0;
            _oncelikKasaId = 0;
            OncelikKalan = 0f;
        }

        private void OncelikIlerlet(float dt)
        {
            if (OncelikKalan <= 0f) return;
            OncelikKalan -= dt;
            DusmanVarligi d = OncelikliDusman;
            PatlayanKasa k = OncelikliKasa;
            bool gecerli = OncelikKalan > 0f && (d != null || k != null) &&
                SimVektor2.Mesafe(d != null ? d.Konum : k.Konum, OyuncuKonum) <= OncelikMenzili;
            if (!gecerli) OncelikBirak();
        }

        /// <summary>Mira'nın ek oku: öncelikli düşman menzildeyse o, değilse en yakın. Fener kısıtına uyar.</summary>
        private DusmanVarligi HedefSec(float menzil)
        {
            DusmanVarligi d = OncelikliDusman;
            return d != null && SimVektor2.Mesafe(d.Konum, OyuncuKonum) <= menzil && Aydinlik(d) ? d : EnYakinDusman(menzil, null, true);
        }

        private PatlayanKasa KasaHedefi(float menzil)
        {
            PatlayanKasa k = OncelikliKasa;
            return k != null && SimVektor2.Mesafe(k.Konum, OyuncuKonum) <= menzil ? k : null;
        }

        // ---- Pırpır ----

        private void PetIlerlet(float dt)
        {
            DusmanVarligi hedef = PirpirAktif && !Gizli && KasaHedefi(PetMenzil) == null ? PetHedefi() : null;
            SimVektor2 varis = OyuncuKonum;
            PetDolaniyor = false;
            if (hedef != null && hedef.Tur == DusmanTuru.Kabuk && hedef.ZirhKirikKalan <= 0f)
            {
                if (ArkaNoktaBul(hedef, out SimVektor2 arka)) { varis = arka; PetDolaniyor = true; }
            }
            SimVektor2 fark = varis - PetKonum;
            float adim = Sabitler.PetHiz * dt;
            PetKonum = fark.Uzunluk <= adim ? varis : PetKonum + fark.Normalize() * adim;
            _petArkada = PetDolaniyor && SimVektor2.Mesafe(PetKonum, varis) < 0.35f;
            _petBekleme = PetDolaniyor && !_petArkada && _petSoguma <= 0f ? _petBekleme + dt : 0f;
        }

        /// <summary>Arkaya varış için saldırı kısa süre tutulur; yetişemezse olduğu yerden vurur.</summary>
        private bool PetHazir => !PetDolaniyor || _petArkada || _petBekleme >= Sabitler.PetDolanmaBekleme;

        private SimVektor2 PetVurusKaynagi(DusmanVarligi hedef) => hedef.Tur == DusmanTuru.Kabuk ? PetKonum : OyuncuKonum;

        private bool NoktaBos(SimVektor2 p, float pay)
        {
            if (Math.Abs(p.X) > ArenaYariGenislik - pay || Math.Abs(p.Y) > ArenaYariDerinlik - pay) return false;
            for (int i = 0; i < Engeller.Count; i++) if (Engeller[i].Uzaklik(p) < pay) return false;
            return true;
        }
    }
}

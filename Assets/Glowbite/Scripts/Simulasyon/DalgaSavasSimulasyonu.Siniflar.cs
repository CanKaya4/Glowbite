using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Tohum Asası'nın uçan küresi: hedefini izler, vurunca yakındaki yeni hedefe seker.</summary>
    public sealed class TohumKuresi
    {
        public int Id;
        public SimVektor2 Konum;
        public DusmanVarligi Hedef;
        /// <summary>Hedef kasaysa Hedef boştur.</summary>
        public PatlayanKasa Kasa;
        public SimVektor2 HedefKonum;
        public int KalanSekme;
        public float Guc;
        public bool Sekti;
        /// <summary>Çalı pusundan atıldı: ilk isabeti katlanır.</summary>
        public bool Pusu;
        /// <summary>Hedefi gizli köşedir: varınca açar.</summary>
        internal bool Kose;
        internal readonly HashSet<int> Vurulan = new HashSet<int>();
    }

    // Tohum Asası, Işık Eldiveni ve üç sınıf skili (Kök Sarsıntısı, Işık Kapanı, Parlak Hücum).
    // Sayılar kurallar.json "seedStaff", "lightGlove", "rootQuake", "lightTrap", "brightDash" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public const int AsaHasarTaban = 20;
        public const float AsaMenzilTaban = 6f;
        public const float AsaPeriyotTaban = 0.9f;
        public const float KureHizi = 16f;
        public const int KureSekme = 2;
        public const float KureSekmeMenzili = 3f;
        public const float KureSekmeGucu = 0.7f;
        public const float KureYavaslatma = 0.2f;
        public const float KureYavaslatmaSuresi = 1.2f;

        public const int EldivenHasarTaban = 10;
        public const float EldivenMenzilTaban = 2.1f;
        public const float EldivenPeriyotTaban = 0.3f;
        public const int KomboHerKac = 3;
        public const int KomboEkHasar = 12;
        public const float KomboYayDerece = 100f;
        public const float KomboItme = 1.2f;

        public int AsaHasari => (int)Math.Round(AsaHasarTaban * (1f + _bonus.HasarArtisi));
        public float AsaMenzili => AsaMenzilTaban * (1f + _bonus.MenzilArtisi);
        public float AsaPeriyodu => AsaPeriyotTaban * (1f - _bonus.PeriyotAzalisi);
        public int EldivenHasari => (int)Math.Round(EldivenHasarTaban * (1f + _bonus.HasarArtisi));
        public int KomboHasari => (int)Math.Round((EldivenHasarTaban + KomboEkHasar) * (1f + _bonus.HasarArtisi));
        public float EldivenMenzili => EldivenMenzilTaban * (1f + _bonus.MenzilArtisi);
        public float EldivenPeriyodu => EldivenPeriyotTaban * (1f - _bonus.PeriyotAzalisi);

        public List<TohumKuresi> Kureler { get; } = new List<TohumKuresi>(8);
        private int _sonrakiKureId = 1;
        private int _yumrukSayaci;

        private void SinifSifirla()
        {
            Kureler.Clear();
            _sonrakiKureId = 1;
            _yumrukSayaci = 0;
            _komboBosta = HizPatlamaKalan = 0f;
            _hucumGecen = _hucumSuresi = 0f;
            _hucumVurulan.Clear();
            _geciciKalkan = 0;
            _geciciKalkanKalan = 0f;
        }

        private void SinifIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
                if (Dusmanlar[i].TohumYavasKalan > 0f) Dusmanlar[i].TohumYavasKalan -= dt;
            if (_geciciKalkanKalan > 0f)
            {
                _geciciKalkanKalan -= dt;
                if (_geciciKalkanKalan <= 0f) _geciciKalkan = 0;
            }
            PasifIlerlet(dt);
            KureleriIlerlet(dt, olaylar);
        }

        // ---- Tohum Asası ----

        private void AsaAtisi(float menzil, List<DalgaOlayi> olaylar)
        {
            DusmanVarligi hedef = IgneHedefi(menzil);
            if (hedef == null)
            {
                if (!KoseHedefi(menzil)) return;
                NisanAl(Harita.Kose);
                KureFirlat(null, null, Harita.KoseOnu, olaylar);
                Kureler[Kureler.Count - 1].Kose = true;
                return;
            }
            NisanAl(hedef.Konum);
            KureFirlat(hedef, null, hedef.Konum, olaylar);
            IgneDongusu(olaylar);
        }

        private void KureFirlat(DusmanVarligi hedef, PatlayanKasa kasa, SimVektor2 yer, List<DalgaOlayi> olaylar)
        {
            _atesSoguma = AsaPeriyodu / SaldiriHizCarpani;
            var k = new TohumKuresi { Id = _sonrakiKureId++, Konum = OyuncuKonum, Hedef = hedef, Kasa = kasa, HedefKonum = yer, KalanSekme = KureSekme, Guc = 1f, Pusu = _pusuVurus };
            Kureler.Add(k);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KureFirlatildi, hedef != null ? hedef.Id : 0, OyuncuKonum, yer, k.Id));
        }

        private void KureleriIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = Kureler.Count - 1; i >= 0; i--)
                if (!KureIlerlet(Kureler[i], dt, olaylar)) Kureler.RemoveAt(i);
        }

        /// <summary>Dönüş: küre uçmayı sürdürüyor mu?</summary>
        private bool KureIlerlet(TohumKuresi k, float dt, List<DalgaOlayi> olaylar)
        {
            bool canli = k.Hedef != null && k.Hedef.Hayatta && !k.Hedef.Gomulu;
            if (canli) k.HedefKonum = k.Hedef.Konum;
            SimVektor2 ara = k.HedefKonum - k.Konum;
            float uzaklik = ara.Uzunluk;
            float adim = KureHizi * dt;
            if (uzaklik > adim)
            {
                SimVektor2 once = k.Konum;
                k.Konum += ara * (adim / uzaklik);
                HattakiKasalariAtesle(once, k.Konum, olaylar);
                return true;
            }

            SimVektor2 gelis = k.Konum;
            k.Konum = k.HedefKonum;
            HattakiKasalariAtesle(gelis, k.Konum, olaylar);
            if (k.Kose)
            {
                KoseyiAc(olaylar);
                return false;
            }
            if (k.Kasa != null)
            {
                KasaAtesle(k.Kasa, olaylar);
                return false;
            }
            if (canli)
            {
                KureVur(k, gelis, olaylar);
                if (SinifPasifi)
                {
                    ZincirBuyusu(k, olaylar);
                    return false;
                }
                if (k.KalanSekme <= 0) return false;
                k.KalanSekme--;
                k.Guc *= KureSekmeGucu;
                k.Sekti = true;
            }
            // Hedefi yolda ölen küre sekme harcamadan yeni hedef arar. Sekme de fener kuralına uyar: karanlığa geçmez.
            DusmanVarligi yeni = SekmeHedefi(k);
            if (yeni == null) return false;
            k.Hedef = yeni;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KureSekti, yeni.Id, k.Konum, yeni.Konum, k.Id));
            return true;
        }

        private void KureVur(TohumKuresi k, SimVektor2 gelis, List<DalgaOlayi> olaylar)
        {
            DusmanVarligi d = k.Hedef;
            k.Vurulan.Add(d.Id);
            if (d.Tur != DusmanTuru.Tokmak) d.TohumYavasKalan = KureYavaslatmaSuresi;
            // Kartların ana silah etkileri yalnız ilk isabette doğar; sekmeler onları çoğaltmaz.
            if (k.Sekti)
            {
                DusmanaHasarVer(d, (int)Math.Round(AsaHasari * k.Guc), gelis, false, olaylar);
                return;
            }
            AnaDonguBaslat();
            _pusuVurus = k.Pusu;
            AnaIsabet(d, AsaHasari, gelis, false, olaylar);
            _pusuVurus = false;
        }

        private DusmanVarligi SekmeHedefi(TohumKuresi k, float menzil = KureSekmeMenzili)
        {
            DusmanVarligi en = null;
            float enKisa = menzil;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || k.Vurulan.Contains(d.Id) || !FenerIzinVerir(d.Konum, d.Yaricap)) continue;
                float m = SimVektor2.Mesafe(k.Konum, d.Konum);
                if (m <= enKisa) { enKisa = m; en = d; }
            }
            return en;
        }

        // ---- Işık Eldiveni ----

        /// <summary>Kombodaki sıradaki yumruk. Sonuncusu iticidir; pasifli haritada kombo dört vuruştur ve Gölge Patlaması ile biter.</summary>
        public int SiradakiYumruk => _yumrukSayaci % KomboBoyu + 1;
        public int KomboBoyu => SinifPasifi ? Sabitler.GolgeHerKac : KomboHerKac;

        private void YumrukAtisi(float menzil, List<DalgaOlayi> olaylar)
        {
            if (SiradakiYumruk == KomboBoyu)
            {
                if (!KalabalikYonu(menzil, KomboYayDerece, Sabitler.CekicYakinTemas, out SimVektor2 yon, out DusmanVarligi temsil)) return;
                if (SinifPasifi) GolgePatlamasi(temsil, yon, menzil, olaylar);
                else KomboVurusu(temsil.Id, yon, menzil, olaylar);
                return;
            }
            DusmanVarligi hedef = HedefSec(menzil);
            if (hedef == null) return;
            YumrukBaslat(hedef.Id, hedef.Konum, olaylar);
            AnaIsabet(hedef, EldivenHasari, OyuncuKonum, false, olaylar);
            IgneDongusu(olaylar);
        }

        private void KomboVurusu(int hedefId, SimVektor2 yon, float menzil, List<DalgaOlayi> olaylar)
        {
            YumrukBaslat(hedefId, OyuncuKonum + yon * menzil, olaylar);
            float esik = YayEsigi(KomboYayDerece);
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || !Aydinlik(d)) continue;
                if (!YayIcinde(d.Konum, OyuncuKonum, yon, menzil, esik) && SimVektor2.Mesafe(d.Konum, OyuncuKonum) > Sabitler.CekicYakinTemas) continue;
                AnaIsabet(d, KomboHasari, OyuncuKonum, true, olaylar, KomboItme);
            }
            YaydakiKasalariAtesle(menzil, yon, esik, true, olaylar);
            IgneDongusu(olaylar);
        }

        private void YumrukBaslat(int hedefId, SimVektor2 yer, List<DalgaOlayi> olaylar)
        {
            int sira = SiradakiYumruk;
            // Fıçıya inen yumruk pasifli haritada patlamayı harcamaz.
            if (hedefId != 0 || !SinifPasifi) _yumrukSayaci++;
            else sira = Math.Min(sira, KomboBoyu - 1);
            _komboBosta = Sabitler.GolgeKomboSuresi;
            _atesSoguma = EldivenPeriyodu / SaldiriHizCarpani;
            NisanAl(yer);
            AnaDonguBaslat();
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YumrukAtildi, hedefId, OyuncuKonum, yer, sira, sira == KomboBoyu));
        }

        // ---- Kök Sarsıntısı ----

        /// <summary>Mira'nın çevresindeki tam daire: fener yönüne bakmaz, sürüyü geri savurur ve hamleleri bozar.</summary>
        private void Sarsinti(int hasar, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || SimVektor2.Mesafe(d.Konum, OyuncuKonum) - d.Yaricap > Skiller.SarsintiYaricapi) continue;
                if (d.Tur != DusmanTuru.Tokmak) HamleyiBoz(d);
                DusmanaHasarVer(d, PusuluHasar(d, hasar, _skilPusu, OyuncuKonum, olaylar), OyuncuKonum, true, olaylar, Skiller.SarsintiItme);
            }
            for (int i = 0; i < Kasalar.Count; i++)
                if (SimVektor2.Mesafe(Kasalar[i].Konum, OyuncuKonum) - Sabitler.KasaGovdeYaricap <= Skiller.SarsintiYaricapi) KasaAtesle(Kasalar[i], olaylar);
        }

        // ---- Işık Kapanı ----

        /// <summary>Kapan, atıldığı andaki fener konisinin yerinde kalır; Mira yürüyüp uzaklaşabilir.</summary>
        public bool KapanAcik => SkilKalan > 0f && AktifSkil.Tur == SkilTuru.IsikKapani;
        public SimVektor2 KapanMerkez { get; private set; }
        public SimVektor2 KapanYon { get; private set; } = SimVektor2.Ileri;
        public float KapanAcisi => Sabitler.FenerAci * LanetCarpani;

        private float _kapanVurus;
        private int _kapanKalanVurus;
        private readonly HashSet<int> _kapanTutulan = new HashSet<int>();

        private void KapanKur()
        {
            KapanMerkez = OyuncuKonum;
            KapanYon = FenerYon;
            _kapanVurus = 0f;
            _kapanKalanVurus = (int)Math.Round(AktifSkil.Sure / Skiller.KapanVurusAraligi);
            _kapanTutulan.Clear();
        }

        private void KapanIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            KonidekileriTetikle(KapanMerkez, KapanYon, KapanAcisi, olaylar);
            _kapanVurus -= dt;
            bool vurus = _kapanVurus <= 0.0001f && _kapanKalanVurus > 0;
            if (vurus)
            {
                _kapanVurus += Skiller.KapanVurusAraligi;
                _kapanKalanVurus--;
            }
            int hasar = SkilHasari;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || !KoniIcinde(KapanMerkez, KapanYon, KapanAcisi, FenerMenzili, d.Konum, d.Yaricap)) continue;
                if (d.Tur != DusmanTuru.Tokmak && _kapanTutulan.Add(d.Id))
                {
                    HamleyiBoz(d);
                    d.KokKalan = SkilKalan;
                }
                if (vurus) DusmanaHasarVer(d, PusuluHasar(d, hasar, _skilPusu, KapanMerkez, olaylar), KapanMerkez, _skilPusu, olaylar, 0f);
            }
        }

        // ---- Parlak Hücum ----

        public bool HucumSuruyor => _hucumGecen < _hucumSuresi;
        private SimVektor2 _hucumBas, _hucumBitis, _hucumOnceki;
        private float _hucumGecen, _hucumSuresi;
        private readonly HashSet<int> _hucumVurulan = new HashSet<int>();

        private int _geciciKalkan;
        private float _geciciKalkanKalan;
        /// <summary>Hücumun verdiği, süresi dolunca silinen kalkan payı.</summary>
        public int GeciciKalkan => _geciciKalkan;

        private void HucumaKalk()
        {
            // Fener tehdide kilitliyken hücum yine parmağın yönüne gider: oyuncu kaçış yolunu kendi seçer.
            if (BagimsizNisan && OyuncuHiz.UzunlukKare > 0.01f) FenerYon = OyuncuYon;
            // Uç önceden bulunur: Mira duvarın, saksının, jeneratörün veya kasanın içinden geçmez.
            float boy = HatBoyu(OyuncuKonum, FenerYon, Sabitler.OyuncuYaricap * 0.9f, Skiller.HucumMesafesi, out _);
            boy = DaireOnundeKes(boy, JeneratorKonum, Sabitler.JeneratorGovdeYaricap);
            for (int i = 0; i < Kasalar.Count; i++)
                if (Kasalar[i].Durum != KasaDurumu.Patladi) boy = DaireOnundeKes(boy, Kasalar[i].Konum, Sabitler.KasaGovdeYaricap);
            _hucumBas = _hucumOnceki = OyuncuKonum;
            _hucumBitis = OyuncuKonum + FenerYon * boy;
            _hucumGecen = 0f;
            _hucumSuresi = boy / Skiller.HucumHizi;
            _hucumVurulan.Clear();
            // Toplam kalkan sınırı (shieldCap) hücumla da aşılmaz.
            _geciciKalkan = Math.Min(Skiller.HucumKalkani, KalkanSiniri - _kalkan);
            _geciciKalkanKalan = Skiller.HucumKalkanSuresi;
        }

        private float DaireOnundeKes(float boy, SimVektor2 merkez, float yaricap)
        {
            SimVektor2 ara = merkez - OyuncuKonum;
            float boyunca = SimVektor2.Nokta(ara, FenerYon), sinir = yaricap + Sabitler.OyuncuYaricap;
            float yanalKare = ara.UzunlukKare - boyunca * boyunca;
            if (boyunca <= 0f || yanalKare >= sinir * sinir) return boy;
            return Math.Max(0f, Math.Min(boy, boyunca - (float)Math.Sqrt(sinir * sinir - yanalKare)));
        }

        /// <summary>Hücum boyunca joystick yerine önceden çizilmiş hat yürünür.</summary>
        private SimVektor2 HucumAdimi(float dt)
        {
            _hucumGecen = Math.Min(_hucumSuresi, _hucumGecen + dt);
            return _hucumBas + (_hucumBitis - _hucumBas) * (_hucumGecen / _hucumSuresi);
        }

        private void HucumVuruslari(List<DalgaOlayi> olaylar)
        {
            int hasar = SkilHasari;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || _hucumVurulan.Contains(d.Id)) continue;
                if (ParcayaMesafe(d.Konum, _hucumOnceki, OyuncuKonum) - d.Yaricap > Skiller.HucumYariGenislik) continue;
                _hucumVurulan.Add(d.Id);
                if (d.Tur != DusmanTuru.Tokmak)
                {
                    HamleyiBoz(d);
                    d.SersemKalan = Math.Max(d.SersemKalan, AktifSkil.Sersem);
                }
                DusmanaHasarVer(d, PusuluHasar(d, hasar, _skilPusu, _hucumOnceki, olaylar), _hucumOnceki, true, olaylar, Sabitler.CekicItme);
            }
            for (int i = 0; i < Kasalar.Count; i++)
                if (ParcayaMesafe(Kasalar[i].Konum, _hucumOnceki, OyuncuKonum) - Sabitler.KasaGovdeYaricap <= Skiller.HucumYariGenislik) KasaAtesle(Kasalar[i], olaylar);
            _hucumOnceki = OyuncuKonum;
        }
    }
}

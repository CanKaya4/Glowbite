using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Yerinde duran asit birikintisi: içine basan oyuncu da böcek de yanar.</summary>
    public readonly struct AsitBirikintisi
    {
        public readonly SimVektor2 Konum;
        public readonly float Yaricap;
        public AsitBirikintisi(SimVektor2 konum, float yaricap) { Konum = konum; Yaricap = yaricap; }
        public bool Icinde(SimVektor2 p) => SimVektor2.Mesafe(p, Konum) <= Yaricap;
    }

    /// <summary>Üstüne basanı A noktasından B noktasına fırlatan mantar. Yönü tektir.</summary>
    public sealed class YayliMantar
    {
        public int Id;
        public SimVektor2 A, B;
        public float BeklemeKalan;
        public bool Hazir => BeklemeKalan <= 0f;
    }

    public enum KopruDurumu
    {
        Yok = 0,
        Saglam = 1,
        /// <summary>Oyuncu üstüne bastı; ayrıldıktan kısa süre sonra çöker.</summary>
        Catirdiyor = 2,
        Coktu = 3
    }

    // Çevre silahları (asit birikintisi, yaylı mantar, çöken köprü) ve keşif nesneleri (lanetli sandık, gizli köşe).
    // Hepsi haritanın verisine bağlıdır (SektorHaritasi.Asitler …); boş haritada hiçbir sayı ve olay değişmez.
    // Hiçbiri buton istemez. Veri: kurallar.json "acid", "springMushroom", "bridge", "cursedChest", "hiddenNook" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public bool CevreVar => Harita != null && Harita.CevreVar;

        public List<YayliMantar> Mantarlar { get; } = new List<YayliMantar>(2);
        public KopruDurumu Kopru { get; private set; }
        /// <summary>Oyuncu ayrıldıktan sonra çökmeye kalan süre; üstündeyken dolu durur.</summary>
        public float KopruKalan { get; private set; }

        public bool SandikAcildi { get; private set; }
        /// <summary>Sandığın yanında geçen süre (sn).</summary>
        public float SandikDolum { get; private set; }
        /// <summary>Sandığın bedeli: fener konisi sefer sonuna kadar dardır.</summary>
        public bool Lanetli { get; private set; }

        public bool KoseAcildi { get; private set; }
        /// <summary>Gizli köşenin üstünde fenerin kaldığı süre (sn).</summary>
        public float KoseIsik { get; private set; }

        /// <summary>Sandığın ve gizli köşenin koşu sonunda ödenen Poleni.</summary>
        public int KesifPoleni { get; private set; }

        /// <summary>Oyuncu yaylı mantarın yayında: çarpışma, hasar ve skil yoktur.</summary>
        public bool UcusSuruyor => _ucusGecen < _ucusSuresi;
        public float UcusOrani => UcusSuruyor ? _ucusGecen / _ucusSuresi : 0f;
        /// <summary>Oyuncu asidin içinde.</summary>
        public bool AsitteMi { get; private set; }

        private float _ucusGecen, _ucusSuresi, _asitSayac;
        private SimVektor2 _ucusBas, _ucusBit;
        // Köprü çökünce iki yakanın uzun yolu: pencereli akışın göremediği böcek bunlarla dolanır.
        private AkisAlani _dolanKuzey, _dolanGuney;

        private void CevreSifirla()
        {
            Mantarlar.Clear();
            Kopru = KopruDurumu.Yok;
            KopruKalan = SandikDolum = KoseIsik = 0f;
            SandikAcildi = Lanetli = KoseAcildi = AsitteMi = false;
            KesifPoleni = 0;
            _ucusGecen = _ucusSuresi = 0f;
            _asitSayac = Sabitler.AsitOyuncuPayi;
            if (!CevreVar) return;
            for (int i = 0; i < Harita.Mantarlar.Length; i++)
                Mantarlar.Add(new YayliMantar { Id = i + 1, A = Harita.Mantarlar[i].A, B = Harita.Mantarlar[i].B });
            if (!Harita.KopruVar) return;
            Kopru = KopruDurumu.Saglam;
            DolanmaKur();
        }

        // Koşu başında bir kez: çökme anında ayırma ve bekleme olmaz.
        private void DolanmaKur()
        {
            if (_dolanKuzey == null) { _dolanKuzey = new AkisAlani(); _dolanGuney = new AkisAlani(); }
            float pay = Harita.Kopru.YariDerinlik + 0.8f;
            foreach (AkisAlani a in new[] { _dolanKuzey, _dolanGuney })
            {
                a.Kur(ArenaYariGenislik, ArenaYariDerinlik, Engeller, 0f, IzgaraVar ? _izgara : null);
                a.Kapat(Harita.Kopru);
            }
            _dolanKuzey.Guncelle(EngellerdenCikar(Harita.Kopru.Merkez + new SimVektor2(1f, pay), 0.6f));
            _dolanGuney.Guncelle(EngellerdenCikar(Harita.Kopru.Merkez + new SimVektor2(-1f, -pay), 0.6f));
        }

        /// <summary>Çökmüş köprünün öte yakasındaki böcek, oyuncunun bulunduğu yakaya uzun yoldan gider.</summary>
        private bool DolanmaYonu(SimVektor2 p, out SimVektor2 yon)
        {
            yon = SimVektor2.Sifir;
            if (Kopru != KopruDurumu.Coktu) return false;
            AkisAlani alan = (Gizli ? SonGorulen : OyuncuKonum).Y > Harita.Kopru.Merkez.Y ? _dolanKuzey : _dolanGuney;
            return alan.YonBul(p, out yon);
        }

        private bool AkisYonu(SimVektor2 p, out SimVektor2 yon) => _akis.YonBul(p, out yon) || DolanmaYonu(p, out yon);

        private void CevreIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!CevreVar || Durum != SavasDurumu.DevamEdiyor) return;
            MantarlariIlerlet(dt, olaylar);
            KopruIlerlet(dt, olaylar);
            BirikintiIlerlet(dt, olaylar);
            KoseIlerlet(dt, olaylar);
        }

        // ---- Asit birikintisi ----

        private bool AsitIcinde(SimVektor2 p)
        {
            for (int i = 0; i < Harita.Asitler.Length; i++) if (Harita.Asitler[i].Icinde(p)) return true;
            return false;
        }

        private void BirikintiIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (Harita.Asitler.Length == 0) return;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d.AsitSayac > 0f) d.AsitSayac -= dt;
                if (d.AsitBonusBekleme > 0f) d.AsitBonusBekleme -= dt;
                bool itildi = d.AsitItmeKalan > 0f;
                if (itildi) d.AsitItmeKalan -= dt;
                // Tokmak'ı asit tutmaz; altın ve toprağın altındaki de yanmaz.
                if (!DalgayaSayilir(d) || d.Gomulu || d.UcusKalan > 0f || d.Tur == DusmanTuru.Tokmak) { d.Asitte = false; continue; }
                bool once = d.Asitte;
                d.Asitte = AsitIcinde(d.Konum);
                if (!d.Asitte) continue;
                if (!once && itildi && d.AsitBonusBekleme <= 0f) { AsiteItildi(d, olaylar); if (!d.Hayatta) continue; }
                if (d.AsitSayac > 0f) continue;
                d.AsitSayac = Sabitler.AsitAraligi;
                AsitYak(d, Sabitler.AsitBocekHasari, olaylar);
            }

            AsitteMi = !UcusSuruyor && AsitIcinde(OyuncuKonum);
            // Kıyıya değip çekilen yanmaz; içeride kalan saniyede iki kez yanar.
            if (!AsitteMi) { _asitSayac = Math.Min(Sabitler.AsitAraligi, Math.Max(_asitSayac, Sabitler.AsitOyuncuPayi)); return; }
            _asitSayac -= dt;
            if (_asitSayac > 0f) return;
            _asitSayac += Sabitler.AsitAraligi;
            OyuncuyuYak(Sabitler.AsitOyuncuHasari, olaylar);
        }

        private void AsitYak(DusmanVarligi d, int hasar, List<DalgaOlayi> olaylar)
        {
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AsitYakti, d.Id, d.Konum, d.Konum, hasar));
            DusmanaHasarVer(d, hasar, d.Konum, false, olaylar, 0f, true);
        }

        // Yanma darbe değildir: hasar koruma süresini harcamaz ve ondan etkilenmez, önce kalkanı eritir.
        private void OyuncuyuYak(int hasar, List<DalgaOlayi> olaylar)
        {
            _hasarsiz = 0f;
            int kalan = Kalkan > 0 ? KalkanSogur(hasar, OyuncuKonum, olaylar) : hasar;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AsitYakti, 0, OyuncuKonum, OyuncuKonum, kalan));
            OyuncuCan = Math.Max(0, OyuncuCan - kalan);
            if (OyuncuCan <= 0) YenilgiIlan(olaylar);
        }

        /// <summary>Güçlü itme böceği aside düşürdü: ek hasar alır, sıçrayan asit yanındakileri de yakar.</summary>
        private void AsiteItildi(DusmanVarligi d, List<DalgaOlayi> olaylar)
        {
            d.AsitBonusBekleme = Sabitler.AsitBonusBekleme;
            SimVektor2 yer = d.Konum;
            int isabet = 1;
            DusmanaHasarVer(d, Sabitler.AsitItmeHasari, yer, true, olaylar, 0f, true);
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi o = Dusmanlar[i];
                if (o == d || !DalgayaSayilir(o) || o.Gomulu || SimVektor2.Mesafe(o.Konum, yer) - o.Yaricap > Sabitler.AsitSicramaYaricap) continue;
                isabet++;
                DusmanaHasarVer(o, Sabitler.AsitSicramaHasari, yer, false, olaylar, 0f, true);
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AsitSicradi, d.Id, OyuncuKonum, yer, isabet, true));
        }

        // ---- Yaylı mantar ----

        private void MantarlariIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Mantarlar.Count; i++)
            {
                YayliMantar m = Mantarlar[i];
                if (m.BeklemeKalan > 0f) { m.BeklemeKalan = Math.Max(0f, m.BeklemeKalan - dt); continue; }
                float sure = SimVektor2.Mesafe(m.A, m.B) / Sabitler.MantarHizi;
                if (!UcusSuruyor && !HucumSuruyor && SimVektor2.Mesafe(OyuncuKonum, m.A) <= Sabitler.MantarYaricap)
                {
                    m.BeklemeKalan = Sabitler.MantarBekleme;
                    _ucusBas = OyuncuKonum;
                    _ucusBit = m.B;
                    _ucusGecen = 0f;
                    _ucusSuresi = sure;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.MantarFirlatti, 0, m.A, m.B, (int)(sure * 1000f)));
                    continue;
                }
                for (int k = 0; k < Dusmanlar.Count; k++)
                {
                    DusmanVarligi d = Dusmanlar[k];
                    if (!DalgayaSayilir(d) || d.Gomulu || d.Tur == DusmanTuru.Tokmak || d.Algi == DusmanAlgisi.Uyku || d.Hucumda || d.UcusKalan > 0f) continue;
                    if (SimVektor2.Mesafe(d.Konum, m.A) > Sabitler.MantarYaricap) continue;
                    m.BeklemeKalan = Sabitler.MantarBekleme;
                    HamleyiBoz(d);
                    d.ItmeKalan = 0f;
                    d.UcusBas = d.Konum;
                    d.UcusBit = m.B;
                    d.UcusKalan = d.UcusSuresi = sure;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.MantarFirlatti, d.Id, m.A, m.B, (int)(sure * 1000f)));
                    break;
                }
            }
        }

        /// <summary>true: oyuncu bu adımda havadaydı; joystick, hücum ve çarpışma işlemez.</summary>
        private bool UcusIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!UcusSuruyor) return false;
            _ucusGecen = Math.Min(_ucusSuresi, _ucusGecen + dt);
            float t = _ucusGecen / _ucusSuresi;
            OyuncuHiz = (_ucusBit - _ucusBas) * (1f / _ucusSuresi);
            OyuncuKonum = _ucusBas + (_ucusBit - _ucusBas) * t;
            if (t >= 1f) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.MantarIndi, 0, _ucusBas, _ucusBit, 0));
            return true;
        }

        private void DusmanUcur(DusmanVarligi d, float dt, List<DalgaOlayi> olaylar)
        {
            d.ItmeKalan = 0f;
            d.UcusKalan = Math.Max(0f, d.UcusKalan - dt);
            d.Konum = d.UcusBas + (d.UcusBit - d.UcusBas) * (1f - d.UcusKalan / d.UcusSuresi);
            if (d.UcusKalan > 0f) return;
            d.Konum = EngellerdenCikar(d.UcusBit, d.Yaricap);
            d.SersemKalan = Math.Max(d.SersemKalan, Sabitler.MantarSersem);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.MantarIndi, d.Id, d.UcusBas, d.Konum, 0));
        }

        // ---- Çöken köprü ----

        private bool KopruUstunde(SimVektor2 p, float pay) =>
            Math.Abs(p.X - Harita.Kopru.Merkez.X) <= Harita.Kopru.YariGenislik + pay && Math.Abs(p.Y - Harita.Kopru.Merkez.Y) <= Harita.Kopru.YariDerinlik + pay;

        private void KopruIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (Kopru == KopruDurumu.Saglam)
            {
                if (UcusSuruyor || !KopruUstunde(OyuncuKonum, -0.3f)) return;
                Kopru = KopruDurumu.Catirdiyor;
                KopruKalan = Sabitler.KopruGecikme;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KopruCatirdadi, 0, OyuncuKonum, Harita.Kopru.Merkez, (int)(Sabitler.KopruGecikme * 1000f)));
                return;
            }
            if (Kopru != KopruDurumu.Catirdiyor) return;
            // Oyuncu üstündeyken çökmez: sayaç gövdesi köprüden tamamen çıkınca işler.
            if (KopruUstunde(OyuncuKonum, Sabitler.OyuncuYaricap)) { KopruKalan = Sabitler.KopruGecikme; return; }
            KopruKalan -= dt;
            if (KopruKalan > 0.0001f) return;
            KopruyuCokert(olaylar);
        }

        private void KopruyuCokert(List<DalgaOlayi> olaylar)
        {
            Kopru = KopruDurumu.Coktu;
            KopruKalan = 0f;
            Engeller.Add(Harita.Kopru);
            _izgara.Kur(ArenaYariGenislik, ArenaYariDerinlik, Engeller);
            _akis.Kapat(Harita.Kopru);
            _akis.Guncelle(Gizli ? SonGorulen : OyuncuKonum);

            int dusen = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.UcusKalan > 0f || !KopruUstunde(d.Konum, 0f)) continue;
                if (DalgayaSayilir(d) && !d.Gomulu && d.Tur != DusmanTuru.Tokmak)
                {
                    dusen++;
                    HamleyiBoz(d);
                    DusmanaHasarVer(d, d.Can, d.Konum, true, olaylar, 0f, true);
                }
                else if (d.Tur != DusmanTuru.GeceAvcisi) d.Konum = EngellerdenCikar(d.Konum, d.Yaricap);
            }
            // Boşluğa düşenin küresi yakındaki kıyıda kalır: ulaşılamaz XP olmaz.
            for (int i = 0; i < Kristaller.Count; i++)
                if (!Kristaller[i].Toplandi && KopruUstunde(Kristaller[i].Konum, 0f)) Kristaller[i].Konum = EngellerdenCikar(Kristaller[i].Konum, 0.3f);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KopruCoktu, 0, OyuncuKonum, Harita.Kopru.Merkez, dusen, true));
        }

        // ---- Lanetli sandık ----

        /// <summary>true: kart seçimi açıldı, adım burada biter.</summary>
        private bool SandikIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!CevreVar || !Harita.SandikVar || SandikAcildi) return false;
            if (UcusSuruyor || SimVektor2.Mesafe(OyuncuKonum, Harita.Sandik) > Sabitler.SandikErisim)
            {
                SandikDolum = Math.Max(0f, SandikDolum - Sabitler.SandikBosalma * dt);
                return false;
            }
            SandikDolum += dt;
            if (SandikDolum < Sabitler.SandikSuresi - 0.0001f) return false;
            SandikDolum = Sabitler.SandikSuresi;
            SandikAcildi = true;
            Lanetli = true;
            KesifPoleni += Sabitler.SandikPoleni;
            bool kart = YasalKartVar();
            if (kart)
            {
                KartTeklifiHazirla();
                Durum = SavasDurumu.KartSecimi;
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.SandikAcildi, 0, OyuncuKonum, Harita.Sandik, Sabitler.SandikPoleni, kart));
            return kart;
        }

        private float LanetCarpani => Lanetli ? Sabitler.LanetFenerCarpani : 1f;

        // ---- Fenerle açılan gizli köşe ----

        private bool KoseKapali => CevreVar && Harita.KoseVar && !KoseAcildi;

        private void KoseIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (!KoseKapali) return;
            KoseIsik = KoseAydinlik(OyuncuKonum, FenerYon, FenerAcisi) && !Gizli ? KoseIsik + dt : Math.Max(0f, KoseIsik - dt);
            if (KoseIsik >= Sabitler.KoseIsikSuresi - 0.0001f) KoseyiAc(olaylar);
        }

        /// <summary>Kapalı köşeye dönük duran oyuncunun boştaki feneri köşeye döner: dövüşten sonra ışık son düşmanın yönünde takılmaz.</summary>
        private bool KoseyeDonuk(out SimVektor2 yon)
        {
            yon = SimVektor2.Sifir;
            if (!KoseKapali) return false;
            SimVektor2 ara = Harita.Kose - OyuncuKonum;
            if (ara.Uzunluk > FenerMenzili || !HatAcik(OyuncuKonum, Harita.KoseOnu, 0.05f)) return false;
            yon = ara.Normalize();
            return SimVektor2.Nokta(yon, OyuncuYon) > 0.5f;
        }

        // Duvarın önü görünmüyorsa ışık arkadan geçip köşeyi açmaz.
        private bool KoseAydinlik(SimVektor2 merkez, SimVektor2 yon, float aci) =>
            KoniIcinde(merkez, yon, aci, FenerMenzili, Harita.Kose, Sabitler.KoseYaricap) && HatAcik(merkez, Harita.KoseOnu, 0.05f);

        private void KoseyiAc(List<DalgaOlayi> olaylar)
        {
            if (!KoseKapali) return;
            KoseAcildi = true;
            KoseIsik = Sabitler.KoseIsikSuresi;
            KesifPoleni += Sabitler.KosePoleni;
            for (int i = 0; i < Sabitler.KoseXp; i++)
            {
                double a = i * Math.PI * 2.0 / Sabitler.KoseXp;
                SimVektor2 yer = Harita.KoseOnu + new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * 0.6f;
                Kristaller.Add(new XpKristali { Id = _sonrakiKristalId++, Konum = yer, Deger = 1, Miknatisli = true });
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.GizliKoseAcildi, 0, OyuncuKonum, Harita.Kose, Sabitler.KosePoleni, true));
        }

        // ---- Sınıf ve nesne ----

        /// <summary>Hedefsiz kalan Fener Tüfeği veya Tohum Asası, ışıkta parlamaya başlamış köşeye ateş eder.</summary>
        private bool KoseHedefi(float menzil) =>
            KoseKapali && KoseIsik >= Sabitler.KoseAtisPayi && SimVektor2.Mesafe(OyuncuKonum, Harita.KoseOnu) <= menzil && KoseAydinlik(OyuncuKonum, FenerYon, FenerAcisi);

        /// <summary>Atışın geçtiği hattaki fıçılar hasar almış sayılır.</summary>
        private void HattakiKasalariAtesle(SimVektor2 bas, SimVektor2 son, List<DalgaOlayi> olaylar)
        {
            if (!CevreVar) return;
            for (int i = 0; i < Kasalar.Count; i++)
                if (Kasalar[i].Durum == KasaDurumu.Hazir && ParcayaMesafe(Kasalar[i].Konum, bas, son) <= Sabitler.KasaGovdeYaricap) KasaAtesle(Kasalar[i], olaylar);
        }

        /// <summary>Fener Parlaması ve Işık Kapanı: konideki fıçılar tutuşur, gizli köşe hemen açılır.</summary>
        private void KonidekileriTetikle(SimVektor2 merkez, SimVektor2 yon, float aci, List<DalgaOlayi> olaylar)
        {
            if (!CevreVar) return;
            for (int i = 0; i < Kasalar.Count; i++)
                if (Kasalar[i].Durum == KasaDurumu.Hazir && KoniIcinde(merkez, yon, aci, FenerMenzili, Kasalar[i].Konum, Sabitler.KasaGovdeYaricap)) KasaAtesle(Kasalar[i], olaylar);
            if (KoseKapali && KoseAydinlik(merkez, yon, aci)) KoseyiAc(olaylar);
        }

        // ---- Kayıt ----

        /// <summary>Işıktan devam eden sefer, kayıt anındaki keşifle sürer; köprü yeniden sağlamdır.</summary>
        private void CevreKaydiniYukle(KayitNoktasi k)
        {
            SandikAcildi = Lanetli = k.SandikAcildi;
            KoseAcildi = k.KoseAcildi;
            KesifPoleni = k.KesifPoleni;
        }
    }
}

using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    /// <summary>Böceğin oyuncu hakkında bildiği. Takip dışındakiler oyuncunun gerçek yerini okumaz.</summary>
    public enum DusmanAlgisi
    {
        Takip = 0,
        /// <summary>Son görülen yere gider, varınca çevresini arar.</summary>
        Arama = 1,
        Devriye = 2,
        Uyku = 3
    }

    /// <summary>Çalıdan çıkış nedeni (CalidanCikildi olayının Deger alanı).</summary>
    public enum CalidanCikis
    {
        /// <summary>Oyuncu yürüdü veya skil kullandı: pusu penceresi açılır.</summary>
        Kendi = 0,
        /// <summary>Çalı doldu: pusu yok.</summary>
        Doldu = 1,
        /// <summary>Kanmamış bir böcek vurdu: pusu yok.</summary>
        Vuruldu = 2
    }

    public enum UyanmaNedeni
    {
        Isik = 0,
        Kasa = 1,
        Yakinlik = 2,
        Jenerator = 3,
        Hasar = 4,
        Surusu = 5,
        Kendi = 6
    }

    public sealed class SaklanmaCalisi
    {
        public int Id;
        public SimVektor2 Konum;
        /// <summary>Sıfırdan büyükken gizlemez.</summary>
        public float BeklemeKalan;
        /// <summary>Oyuncu içindeyken bekleme dolsa da yeniden gizlemez; önce çıkması gerekir.</summary>
        internal bool CikisBekliyor;
        public bool Hazir => BeklemeKalan <= 0f && !CikisBekliyor;
    }

    // Çalıda gizlenme, son görülen konumda arama, uyuyan sürü ve pusu vuruşu. Hepsi haritaya bağlıdır
    // (SektorHaritasi.Calilar / UyuyanSuru); boş haritada her böcek Takip'tedir ve hiçbir sayı değişmez.
    // Veri: kurallar.json "stealth", "sleep", "ambush" (test kilitler).
    public sealed partial class DalgaSavasSimulasyonu
    {
        public List<SaklanmaCalisi> Calilar { get; } = new List<SaklanmaCalisi>(6);
        /// <summary>Oyuncu çalıda ve görünmez: fener sönük, otomatik saldırılar susar.</summary>
        public bool Gizli => _gizliCali != null;
        /// <summary>Oyuncuyu gizleyen çalı; yoksa null.</summary>
        public SaklanmaCalisi GizliCali => _gizliCali;
        /// <summary>Çalının gizlemeyi bırakmasına kalan süre.</summary>
        public float GizliKalan => Gizli ? Math.Max(0f, Sabitler.CaliEnUzun - _gizliSure) : 0f;
        /// <summary>Kanan böceklerin gittiği yer: oyuncunun çalıya sokulmadan önceki son açık noktası.</summary>
        public SimVektor2 SonGorulen { get; private set; }
        /// <summary>Pusu penceresinin kalanı; ilk ana saldırı veya skil harcar.</summary>
        public float PusuKalan { get; private set; }

        private SaklanmaCalisi _gizliCali;
        private float _gizliSure, _yalnizUyku;
        private int _uykuGrubu;
        /// <summary>O an işlenen ana saldırı pusudan doğdu.</summary>
        private bool _pusuVurus, _cekicPusu, _skilPusu;
        private readonly HashSet<int> _pusuVurulan = new HashSet<int>();
        // Çalı sorgusu ızgaradan okunur; yalnız dolmayı veya çıkışı bekleyen çalıların saati işler.
        private readonly EngelIzgarasi _caliIzgara = new EngelIzgarasi();
        private readonly List<SaklanmaCalisi> _bekleyenCali = new List<SaklanmaCalisi>(8);

        private void GizlenmeSifirla()
        {
            _gizliCali = null;
            _gizliSure = _yalnizUyku = 0f;
            _uykuGrubu = 0;
            PusuKalan = 0f;
            _pusuVurus = _cekicPusu = _skilPusu = false;
            _pusuVurulan.Clear();
            SonGorulen = OyuncuKonum;
            Calilar.Clear();
            _bekleyenCali.Clear();
            if (Harita == null || Harita.Calilar.Length == 0) return;
            var alan = new List<ArenaEngeli>(Harita.Calilar.Length);
            for (int i = 0; i < Harita.Calilar.Length; i++)
            {
                Calilar.Add(new SaklanmaCalisi { Id = i + 1, Konum = Harita.Calilar[i] });
                alan.Add(ArenaEngeli.Daire(Harita.Calilar[i], Sabitler.CaliYaricap + Sabitler.SonGorulenPayi));
            }
            _caliIzgara.Kur(ArenaYariGenislik, ArenaYariDerinlik, alan);
        }

        // ---- Çalı ----

        private void GizlenmeIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (PusuKalan > 0f) PusuKalan = Math.Max(0f, PusuKalan - dt);
            if (Calilar.Count == 0) return;

            for (int i = 0; i < _bekleyenCali.Count; i++)
            {
                SaklanmaCalisi c = _bekleyenCali[i];
                if (SimVektor2.Mesafe(c.Konum, OyuncuKonum) > Sabitler.CaliYaricap) c.CikisBekliyor = false;
                if (c.BeklemeKalan > 0f)
                {
                    c.BeklemeKalan -= dt;
                    if (c.BeklemeKalan <= 0f) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CaliHazir, c.Id, c.Konum, c.Konum, 0));
                }
                if (c.Hazir) _bekleyenCali.RemoveAt(i--);
            }

            SaklanmaCalisi icinde = null;
            bool yaninda = false;
            int[] aday = _caliIzgara.Yakin(OyuncuKonum, 0f, out int adet);
            for (int i = 0; i < adet; i++)
            {
                SaklanmaCalisi c = Calilar[aday[i]];
                float m = SimVektor2.Mesafe(c.Konum, OyuncuKonum);
                if (m <= Sabitler.CaliYaricap) icinde = c;
                if (c.Hazir && m <= Sabitler.CaliYaricap + Sabitler.SonGorulenPayi) yaninda = true;
            }

            if (Gizli)
            {
                _gizliSure += dt;
                if (icinde != _gizliCali) CalidanCik(CalidanCikis.Kendi, olaylar);
                else if (_gizliSure >= Sabitler.CaliEnUzun - 0.0001f) CalidanCik(CalidanCikis.Doldu, olaylar);
                return;
            }
            // Hücum ederken veya fener parlarken saklanılmaz.
            if (icinde != null && icinde.Hazir && !HucumSuruyor && !UcusSuruyor && !ParlamaSuruyor) Gizlen(icinde, olaylar);
            else if (!yaninda) SonGorulen = OyuncuKonum;
        }

        private void Gizlen(SaklanmaCalisi c, List<DalgaOlayi> olaylar)
        {
            _gizliCali = c;
            _gizliSure = 0f;
            PusuKalan = 0f;
            // Yarım kalan savurma ve yankı da susar.
            _cekicBekliyor = false;
            _yankiBekliyor = false;
            int kanan = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!DalgayaSayilir(d) || d.Algi == DusmanAlgisi.Uyku) continue;
                // Dibindeki böcek girişi gördü: kanmaz.
                if (SimVektor2.Mesafe(d.Konum, OyuncuKonum) < Sabitler.GizlenmeYakin) { d.Algi = DusmanAlgisi.Takip; continue; }
                AramayaGec(d);
                kanan++;
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CaliyaGirildi, c.Id, SonGorulen, c.Konum, kanan));
        }

        private void CalidanCik(CalidanCikis neden, List<DalgaOlayi> olaylar)
        {
            if (!Gizli) return;
            SaklanmaCalisi c = _gizliCali;
            _gizliCali = null;
            c.BeklemeKalan = Sabitler.CaliBekleme;
            c.CikisBekliyor = true;
            if (!_bekleyenCali.Contains(c)) _bekleyenCali.Add(c);
            SonGorulen = OyuncuKonum;
            if (neden == CalidanCikis.Kendi) PusuKalan = Sabitler.PusuSuresi;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CalidanCikildi, c.Id, c.Konum, OyuncuKonum, (int)neden, neden == CalidanCikis.Kendi));
        }

        // ---- Arama ve devriye ----

        /// <summary>Böceğin oyuncuyu sandığı yer.</summary>
        private SimVektor2 InanilanKonum(DusmanVarligi d) => d.Algi == DusmanAlgisi.Takip ? OyuncuKonum : d.AramaYeri;

        private void AramayaGec(DusmanVarligi d)
        {
            d.Algi = DusmanAlgisi.Arama;
            d.AramaYeri = SonGorulen;
            d.AlgiKalan = Sabitler.AramaSuresi;
            d.AramaVardi = false;
            // Tüküren'in hedefi atışa kadar oyuncuyu izler; kilitlenmemiş atış iptal olur. Kilitli hamleler yerine iner.
            if (d.Tur == DusmanTuru.Tukuren) HamleyiBoz(d);
        }

        private void TakibeGec(DusmanVarligi d)
        {
            if (Gizli) AramayaGec(d);
            else d.Algi = DusmanAlgisi.Takip;
        }

        /// <summary>true: böcek bu adımda oyuncuyu bilmeden davrandı; saldırı ve takip atlanır.</summary>
        private bool AlgiIlerlet(DusmanVarligi d, float dt, float mesafe, bool itiliyor, List<DalgaOlayi> olaylar)
        {
            if (d.Algi == DusmanAlgisi.Takip) return false;
            if (d.Algi == DusmanAlgisi.Uyku)
            {
                UykuIlerlet(d, dt, mesafe, olaylar);
                return true;
            }
            // Dikenli yüzeyde yürümez: aramaya da toprağın altından gider.
            if (d.Tur == DusmanTuru.Dikenli && !d.Gomulu) DikenliGomul(d, olaylar);
            // Kilitlenmiş hamle iner; hedefi değişmez.
            if (d.SaldiriHazirliyor && !d.Gomulu) return false;
            if (!Gizli && (mesafe <= Sabitler.FarkEtmeMenzili || KonideMi(d.Konum, d.Yaricap)))
            {
                d.Algi = DusmanAlgisi.Takip;
                return false;
            }

            if (d.Gomulu)
            {
                SimVektor2 ara = d.AramaYeri - d.Konum;
                float uzak = ara.Uzunluk;
                SimVektor2 altYon = uzak > 1e-4f ? ara / uzak : SimVektor2.Ileri;
                if (d.Tur != DusmanTuru.Dikenli) return KaziciIlerlet(d, dt, altYon, uzak, olaylar);
                d.AlgiKalan -= dt;
                if (d.AlgiKalan <= 0f && !Gizli) d.Algi = DusmanAlgisi.Takip;
                return DikenliIlerlet(d, dt, altYon, uzak, olaylar);
            }

            float aci = Serit(d.Id) * 180f + d.AdimFazi * (d.Id % 2 == 0 ? 75f : -75f);
            if (d.Algi == DusmanAlgisi.Arama)
            {
                if (!d.AramaVardi)
                {
                    AlgiYuru(d, d.AramaYeri, 1f, dt, itiliyor);
                    d.AramaVardi = SimVektor2.Mesafe(d.Konum, d.AramaYeri) <= Sabitler.AramaYaricap + d.Yaricap;
                    return true;
                }
                d.AlgiKalan -= dt;
                if (d.AlgiKalan > 0f)
                {
                    AlgiYuru(d, d.AramaYeri + Dondur(SimVektor2.Ileri, aci) * Sabitler.AramaYaricap, 0.6f, dt, itiliyor);
                    return true;
                }
                // Bulamayan küçüklerin bir kısmı uyur, gerisi devriye gezer.
                if (Harita.UyuyanSuru && !d.Intikam && d.Tur == DusmanTuru.Bit && d.Id % Sabitler.UykuHerKac == 0) { Uyut(d); return true; }
                d.Algi = DusmanAlgisi.Devriye;
                d.AlgiKalan = Sabitler.DevriyeSuresi;
                return true;
            }

            d.AlgiKalan -= dt;
            if (d.AlgiKalan <= 0f && !Gizli)
            {
                // Devriye sonsuz sürmez: dalga, oyuncuyu bulamayan böceğe takılmaz.
                d.Algi = DusmanAlgisi.Takip;
                return false;
            }
            AlgiYuru(d, d.AramaYeri + Dondur(SimVektor2.Ileri, aci * 0.5f) * (Sabitler.AramaYaricap * 2f), 0.45f, dt, itiliyor);
            return true;
        }

        // Dondur(…, float derece) sürü dosyasındadır. Arayan böcek gizleyen çalının içine girmez.
        private void AlgiYuru(DusmanVarligi d, SimVektor2 hedef, float pay, float dt, bool itiliyor)
        {
            SimVektor2 ara = hedef - d.Konum;
            float uzak = ara.Uzunluk;
            if (uzak < 0.15f || itiliyor) return;
            SimVektor2 yon = ara / uzak;
            if (Engeller.Count > 0 && !HatAcik(d.Konum, hedef, d.Yaricap) && AkisYonu(d.Konum, out SimVektor2 akis)) yon = akis;
            d.BakinisYon = YoneDon(d.BakinisYon, yon, (d.Tur == DusmanTuru.Kabuk ? Sabitler.KabukDonusDerece : 420f) * dt);
            SimVektor2 yer = EngellerdenCikar(d.Konum + (yon * (d.Hiz * pay * YavaslatmaCarpani(d) * RitimCarpani(d)) + Ayrilma(d)) * dt, d.Yaricap);
            if (Gizli) yer = EngellerdenCikar(DairedenCikar(yer, _gizliCali.Konum, Sabitler.CaliYaricap + d.Yaricap), d.Yaricap);
            d.Konum = yer;
        }

        // ---- Uyuyan sürü ----

        public bool UyuyanSuru => Harita != null && Harita.UyuyanSuru;

        /// <summary>Yuvadan çıkan her üçüncü küçük grup uyur. Kuşatma ve boss dalgası kendi gerilimini korur.</summary>
        private bool GrupUyurMu(DusmanTuru tur, SimVektor2 yuva)
        {
            // Seferde uyuyanlar haritaya yerleştirilmiştir; yuvadan çıkan gezgindir.
            if (!UyuyanSuru || SeferVar || tur != DusmanTuru.Bit && tur != DusmanTuru.Kabuk) return false;
            if (BossDalgasiMi(DalgaNo) || SektorAkisiVar && DalgaNo == Harita.KusatmaDalgasi) return false;
            if (++_uykuGrubu % Sabitler.UykuHerKac != 2 % Sabitler.UykuHerKac) return false;
            if (SimVektor2.Mesafe(yuva, OyuncuKonum) >= Sabitler.UykuMinMesafe) return true;
            _uykuGrubu--; // Sıra yanmaz: yakındaki yuvadan çıkan uyumaz, sonraki grup dener.
            return false;
        }

        private void Uyut(DusmanVarligi d)
        {
            d.Algi = DusmanAlgisi.Uyku;
            // Seferin sürüsü kendiliğinden uyanmaz: onu ışık, adım, ses veya vuruş uyandırır.
            d.AlgiKalan = SeferVar ? float.MaxValue : Sabitler.UykuEnUzun;
            d.IsikGecen = 0f;
            // Uyuyan Dikenli'nin sırtı yüzeydedir: görülür ve pusuya düşürülebilir.
            if (d.Tur == DusmanTuru.Dikenli) d.Gomulu = d.SaldiriHazirliyor = false;
        }

        private void UykuIlerlet(DusmanVarligi d, float dt, float mesafe, List<DalgaOlayi> olaylar)
        {
            d.AlgiKalan -= dt;
            bool isikta = !Gizli && KonideMi(d.Konum, d.Yaricap);
            d.IsikGecen = isikta ? d.IsikGecen + dt : 0f;
            if (d.IsikGecen >= Sabitler.UykuIsik) SuruyuUyandir(d, UyanmaNedeni.Isik, olaylar);
            else if (!Gizli && mesafe <= Sabitler.UykuYakin + d.Yaricap) SuruyuUyandir(d, UyanmaNedeni.Yakinlik, olaylar);
            else if (d.AlgiKalan <= 0f) SuruyuUyandir(d, UyanmaNedeni.Kendi, olaylar);
        }

        private void Uyandir(DusmanVarligi d, UyanmaNedeni neden, List<DalgaOlayi> olaylar)
        {
            if (!d.Hayatta || d.Algi != DusmanAlgisi.Uyku) return;
            TakibeGec(d);
            // Kısa silkinme: sırt parlar, sonra saldırır.
            d.ToparlanmaKalan = Math.Max(d.ToparlanmaKalan, Sabitler.UyanmaSuresi);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanUyandi, d.Id, OyuncuKonum, d.Konum, (int)neden));
        }

        private void SuruyuUyandir(DusmanVarligi d, UyanmaNedeni neden, List<DalgaOlayi> olaylar)
        {
            Uyandir(d, neden, olaylar);
            CevreyiUyandir(d.Konum, Sabitler.UykuSicrama, UyanmaNedeni.Surusu, olaylar);
        }

        private void CevreyiUyandir(SimVektor2 merkez, float yaricap, UyanmaNedeni neden, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (d.Algi == DusmanAlgisi.Uyku && SimVektor2.Mesafe(d.Konum, merkez) - d.Yaricap <= yaricap) Uyandir(d, neden, olaylar);
            }
        }

        // Sahada yalnız uyuyanlar kaldıysa dalga onları bekleyip donmaz.
        private void YalnizUyuyanlariUyandir(float dt, List<DalgaOlayi> olaylar)
        {
            if (!UyuyanSuru || SeferVar) return;
            int uyuyan = UyuyanSayisi;
            if (uyuyan == 0 || BekleyenDusmanSayisi > 0 || CanliDusmanSayisi() > uyuyan) { _yalnizUyku = 0f; return; }
            _yalnizUyku += dt;
            if (_yalnizUyku < Sabitler.UykuYalniz) return;
            _yalnizUyku = 0f;
            CevreyiUyandir(OyuncuKonum, float.MaxValue, UyanmaNedeni.Kendi, olaylar);
        }

        public int UyuyanSayisi
        {
            get
            {
                int say = 0;
                for (int i = 0; i < Dusmanlar.Count; i++) if (Dusmanlar[i].Hayatta && Dusmanlar[i].Algi == DusmanAlgisi.Uyku) say++;
                return say;
            }
        }

        // ---- Pusu ----

        /// <summary>Pusu penceresini harcar; dönüş: bu saldırı pusu vuruşudur.</summary>
        private bool PusuHarca()
        {
            if (PusuKalan <= 0f) return false;
            PusuKalan = 0f;
            _pusuVurulan.Clear();
            return true;
        }

        /// <summary>Pusuysa hasarı katlar ve hedefi kısa süre sersemletir. Boss yalnız hasarı alır.</summary>
        private int PusuluHasar(DusmanVarligi d, int hasar, bool pusu, SimVektor2 kaynak, List<DalgaOlayi> olaylar)
        {
            if (!pusu) return hasar;
            hasar = (int)Math.Round(hasar * Sabitler.PusuCarpani);
            if (!_pusuVurulan.Add(d.Id)) return hasar;
            if (d.Tur != DusmanTuru.Tokmak)
            {
                HamleyiBoz(d);
                d.SersemKalan = Math.Max(d.SersemKalan, Sabitler.PusuSersem);
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.PusuVurusu, d.Id, kaynak, d.Konum, hasar, true));
            return hasar;
        }
    }
}

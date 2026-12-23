using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    public enum SilahTuru
    {
        IgneTufegi = 0,
        KokCekici = 1
    }

    public enum DusmanTuru
    {
        Bit = 0,
        Kosucu = 1,
        Kabuk = 2,
        Tokmak = 3
    }

    public enum SavasDurumu
    {
        DevamEdiyor = 0,
        KartSecimi = 1,
        Zafer = 2,
        Yenilgi = 3
    }

    public readonly struct ArenaEngeli
    {
        public readonly SimVektor2 Merkez;
        public readonly float YariGenislik;
        public readonly float YariDerinlik;
        public readonly bool KutuMu;

        public ArenaEngeli(SimVektor2 merkez, float yariGenislik, float yariDerinlik, bool kutuMu)
        {
            Merkez = merkez;
            YariGenislik = Math.Max(0f, yariGenislik);
            YariDerinlik = Math.Max(0f, yariDerinlik);
            KutuMu = kutuMu;
        }

        public static ArenaEngeli Daire(SimVektor2 merkez, float yaricap)
        {
            float r = Math.Max(0f, yaricap);
            return new ArenaEngeli(merkez, r, r, false);
        }

        public static ArenaEngeli Kutu(SimVektor2 merkez, float yariGenislik, float yariDerinlik)
        {
            return new ArenaEngeli(merkez, yariGenislik, yariDerinlik, true);
        }
    }

    public readonly struct KartVerisi
    {
        public readonly string Id;
        public readonly string Ad;
        public readonly string Etki;

        public KartVerisi(string id, string ad, string etki)
        {
            Id = id;
            Ad = ad;
            Etki = etki;
        }
    }

    public sealed class DusmanVarligi
    {
        public int Id;
        public DusmanTuru Tur;
        public SimVektor2 Konum;
        public SimVektor2 BakinisYon;
        public int Can;
        public int MaxCan;
        public int XpDegeri;
        public float Hiz;
        public float Yaricap;
        public int TemasHasari;
        public bool Hayatta;
        public bool SaldiriHazirliyor;
        public float UyariSuresi;
        public float UyariKalan;
        public float SaldiriSoguma;
        public SimVektor2 HedefNokta;
        public float AdimFazi;
    }

    public sealed class XpKristali
    {
        public int Id;
        public SimVektor2 Konum;
        public int Deger;
        public bool Toplandi;
        public bool Miknatisli;
    }

    public enum DalgaOlayTuru
    {
        AtesEdildi = 0,
        CekicSavruldu = 1,
        PetAtesEdildi = 2,
        DusmanVuruldu = 3,
        DusmanOldu = 4,
        OyuncuHasarAldi = 5,
        BossUyariBasladi = 6,
        BossDarbeIndi = 7,
        XpToplandı = 8,
        SeviyeAtlandi = 9,
        DalgaBasladi = 10,
        ZaferKazanildi = 11,
        YenilgiOldu = 12,
        CekicHazirlandi = 13,
        IkizDarbeYankisi = 14
    }

    public readonly struct DalgaOlayi
    {
        public readonly DalgaOlayTuru Tur;
        public readonly int HedefId;
        public readonly SimVektor2 Baslangic;
        public readonly SimVektor2 Hedef;
        public readonly int Deger;
        public readonly bool Kritik;

        public DalgaOlayi(DalgaOlayTuru tur, int hedefId, SimVektor2 baslangic, SimVektor2 hedef, int deger, bool kritik = false)
        {
            Tur = tur;
            HedefId = hedefId;
            Baslangic = baslangic;
            Hedef = hedef;
            Deger = deger;
            Kritik = kritik;
        }
    }

    public sealed class DalgaSavasSimulasyonu
    {
        public const int ToplamDalga = 5;
        public const float MinUyariSuresi = 0.85f;
        public const int ZaferPolenOdulu = 100;
        public const float CekicTemasGecikmesiSn = 0.180f;
        public const float CekicYerelTutmaSn = 0.035f;
        public const float IkizDarbeGecikmeSn = 0.250f;
        public const float IkizDarbeGucCarpani = 0.55f;

        public static readonly KartVerisi[] TumKartlar =
        {
            new KartVerisi("K1", "Zırhlı Kalp", "+25 maks ve mevcut can."),
            new KartVerisi("N1", "Seri Atış", "Ana silah saldırı hızı +%20 artar."),
            new KartVerisi("P1", "Pırpır", "Pırpır her 1 sn'de 14 hasar verir."),
            new KartVerisi("M1", "Yay Bıçağı", "1,25 sn'de bir yakına 30 alan hasarı."),
            new KartVerisi("N2", "Çifte İğne", "Her atışta +10 hasarlı ek ok."),
            new KartVerisi("P2", "Keskin Kanat", "Pırpır +%25 hasar kazanır.")
        };

        public SavasSabitleri Sabitler { get; }
        public SavasDurumu Durum { get; private set; } = SavasDurumu.DevamEdiyor;
        public SilahTuru Silah { get; set; } = SilahTuru.IgneTufegi;

        public SimVektor2 OyuncuKonum { get; private set; }
        public SimVektor2 OyuncuHiz { get; private set; }
        public SimVektor2 OyuncuYon { get; private set; } = SimVektor2.Ileri;
        public int OyuncuCan { get; private set; }
        public int OyuncuMaxCan { get; private set; }
        public float HasarKorumaKalan { get; private set; }

        public int DalgaNo { get; private set; } = 1;
        public int Seviye { get; private set; } = 1;
        public int Xp { get; private set; }
        public int SonrakiSeviyeXp { get; private set; } = 6;
        public int KazanilanPolen { get; private set; }
        public int OldurulenSayisi { get; private set; }

        public bool PirpirAktif { get; private set; } = true;
        public float SaldiriHizCarpani { get; private set; } = 1f;
        public bool YayBicagiAktif { get; private set; }
        public bool CifteIgneAktif { get; private set; }
        public float PetHasarCarpani { get; private set; } = 1f;

        public bool IkizDarbeAktif { get; private set; }
        public int CekicYaySayaci { get; private set; }
        public int DalgaBaslangicDusmanSayisi { get; private set; }
        public bool Duraklatildi { get; set; }

        public int DalgaKalanDusmanSayisi
        {
            get
            {
                int say = 0;
                for (int i = 0; i < Dusmanlar.Count; i++)
                {
                    if (Dusmanlar[i].Hayatta) say++;
                }
                return say;
            }
        }

        public void IkizDarbeAyarla(bool aktif)
        {
            IkizDarbeAktif = aktif;
        }

        public List<DusmanVarligi> Dusmanlar { get; } = new List<DusmanVarligi>(48);
        public List<XpKristali> Kristaller { get; } = new List<XpKristali>(64);
        public List<KartVerisi> SunulanKartlar { get; } = new List<KartVerisi>(3);
        public List<ArenaEngeli> Engeller { get; } = new List<ArenaEngeli>(24);
        private readonly HashSet<string> _secilenKartlar = new HashSet<string>();

        public void EngelleriAyarla(IReadOnlyList<ArenaEngeli> engeller)
        {
            Engeller.Clear();
            if (engeller == null) return;
            for (int i = 0; i < engeller.Count; i++)
            {
                Engeller.Add(engeller[i]);
            }
        }

        public void EngelleriTemizle()
        {
            Engeller.Clear();
        }

        public float ArenaYariGenislik = 7.5f;
        public float ArenaYariDerinlik = 9.5f;

        private int _sonrakiDusmanId = 1;
        private int _sonrakiKristalId = 1;
        private float _atesSoguma;
        private float _petSoguma;
        private float _yaySoguma;
        private bool _cekicBekliyor;
        private float _cekicKalan;
        private bool _cekicCiftYay;
        private int _cekicHedefId;
        private SimVektor2 _cekicHedefKonum;
        private float _cekicMenzil;
        private bool _yankiBekliyor;
        private float _yankiKalan;
        private int _yankiHedefId;
        private SimVektor2 _yankiHedefKonum;
        private int _kartTeklifSayisi;
        private uint _rng = 2463534242u;

        public DalgaSavasSimulasyonu(SavasSabitleri sabitler = null)
        {
            Sabitler = sabitler ?? SavasSabitleri.Varsayilan();
            Baslat(SilahTuru.IgneTufegi);
        }

        public void Baslat(SilahTuru silah, List<DalgaOlayi> olaylar = null)
        {
            Silah = silah;
            Durum = SavasDurumu.DevamEdiyor;
            OyuncuKonum = new SimVektor2(0f, -2.2f);
            OyuncuHiz = SimVektor2.Sifir;
            OyuncuYon = SimVektor2.Ileri;
            OyuncuMaxCan = Sabitler.OyuncuCan;
            OyuncuCan = OyuncuMaxCan;
            HasarKorumaKalan = 0f;

            DalgaNo = 1;
            Seviye = 1;
            Xp = 0;
            SonrakiSeviyeXp = 6;
            KazanilanPolen = 0;
            OldurulenSayisi = 0;

            PirpirAktif = true;
            SaldiriHizCarpani = 1f;
            YayBicagiAktif = false;
            CifteIgneAktif = false;
            PetHasarCarpani = 1f;

            IkizDarbeAktif = false;
            CekicYaySayaci = 0;
            Duraklatildi = false;
            _cekicBekliyor = false;
            _cekicKalan = 0f;
            _cekicCiftYay = false;
            _cekicHedefId = 0;
            _cekicHedefKonum = SimVektor2.Sifir;
            _cekicMenzil = 2.9f;
            _yankiBekliyor = false;
            _yankiKalan = 0f;
            _yankiHedefId = 0;
            _yankiHedefKonum = SimVektor2.Sifir;

            _atesSoguma = 0f;
            _petSoguma = 0.6f;
            _yaySoguma = 0.8f;
            _kartTeklifSayisi = 0;
            _sonrakiDusmanId = 1;
            _sonrakiKristalId = 1;
            _rng = 2463534242u;

            Dusmanlar.Clear();
            Kristaller.Clear();
            SunulanKartlar.Clear();
            _secilenKartlar.Clear();

            DalgaDogur(1, olaylar);
        }

        public void KartSec(string kartId)
        {
            if (Durum != SavasDurumu.KartSecimi) return;

            _secilenKartlar.Add(kartId);
            switch (kartId)
            {
                case "K1":
                    OyuncuMaxCan += 25;
                    OyuncuCan += 25;
                    break;
                case "N1":
                    SaldiriHizCarpani *= 1.20f;
                    break;
                case "P1":
                    PirpirAktif = true;
                    PetHasarCarpani *= 1.15f;
                    break;
                case "M1":
                    YayBicagiAktif = true;
                    break;
                case "N2":
                    CifteIgneAktif = true;
                    break;
                case "P2":
                    PetHasarCarpani *= 1.25f;
                    break;
            }

            SunulanKartlar.Clear();
            Durum = SavasDurumu.DevamEdiyor;
        }

        public void ZorlaKartTeklifiAc()
        {
            KartTeklifiHazirla();
            Durum = SavasDurumu.KartSecimi;
        }

        public void Adim(float dt, HareketNiyeti niyet, List<DalgaOlayi> olaylar = null)
        {
            if (Durum != SavasDurumu.DevamEdiyor || Duraklatildi || dt <= 0f) return;
            if (dt > 0.05f) dt = 0.05f;

            if (HasarKorumaKalan > 0f) HasarKorumaKalan = Math.Max(0f, HasarKorumaKalan - dt);
            if (_atesSoguma > 0f) _atesSoguma = Math.Max(0f, _atesSoguma - dt);
            if (_petSoguma > 0f) _petSoguma = Math.Max(0f, _petSoguma - dt);
            if (_yaySoguma > 0f) _yaySoguma = Math.Max(0f, _yaySoguma - dt);

            if (niyet.Buyukluk > 0f && niyet.Yon.UzunlukKare > 1e-6f)
            {
                SimVektor2 y = niyet.Yon.Normalize();
                OyuncuHiz = y * (Sabitler.OyuncuHiz * niyet.Buyukluk);
                OyuncuYon = y;
            }
            else
            {
                OyuncuHiz = SimVektor2.Sifir;
            }

            float sx = ArenaYariGenislik - Sabitler.OyuncuYaricap;
            float sy = ArenaYariDerinlik - Sabitler.OyuncuYaricap;
            OyuncuKonum = SimVektor2.Kisitla(OyuncuKonum + OyuncuHiz * dt, -sx, sx, -sy, sy);
            OyuncuKonum = EngellerdenCikar(OyuncuKonum, Sabitler.OyuncuYaricap);

            int canliSayisi = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta) continue;
                canliSayisi++;

                d.AdimFazi += dt;
                if (d.SaldiriSoguma > 0f) d.SaldiriSoguma -= dt;

                SimVektor2 fark = OyuncuKonum - d.Konum;
                float mesafe = fark.Uzunluk;
                SimVektor2 yon = mesafe > 1e-4f ? fark / mesafe : SimVektor2.Ileri;

                if (d.SaldiriHazirliyor)
                {
                    d.UyariKalan -= dt;
                    if (d.UyariKalan <= 0f)
                    {
                        d.SaldiriHazirliyor = false;
                        d.SaldiriSoguma = d.Tur == DusmanTuru.Tokmak ? 2.8f : 2.2f;
                        float alan = d.Tur == DusmanTuru.Tokmak ? 2.6f : 1.15f;
                        olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossDarbeIndi, d.Id, d.Konum, d.HedefNokta, d.TemasHasari * 2, true));

                        if (SimVektor2.Mesafe(OyuncuKonum, d.HedefNokta) <= alan)
                        {
                            OyuncuyaHasarVer(d.TemasHasari * 2, d.Konum, olaylar);
                        }
                    }
                    continue;
                }

                if ((d.Tur == DusmanTuru.Tokmak || d.Tur == DusmanTuru.Kosucu) && d.SaldiriSoguma <= 0f && mesafe < (d.Tur == DusmanTuru.Tokmak ? 5.2f : 4.2f))
                {
                    d.SaldiriHazirliyor = true;
                    d.UyariSuresi = d.Tur == DusmanTuru.Tokmak ? 1.0f : MinUyariSuresi;
                    d.UyariKalan = d.UyariSuresi;
                    d.HedefNokta = OyuncuKonum;
                    d.BakinisYon = yon;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossUyariBasladi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
                    continue;
                }

                d.BakinisYon = yon;
                float adimUzunluk = d.Hiz * dt;
                SimVektor2 aday = d.Konum + yon * adimUzunluk;
                SimVektor2 cozulmus = EngellerdenCikar(aday, d.Yaricap);
                if (Engeller.Count > 0 && adimUzunluk > 1e-4f && SimVektor2.Mesafe(d.Konum, cozulmus) < adimUzunluk * 0.35f)
                {
                    SimVektor2 dikSol = new SimVektor2(-yon.Y, yon.X);
                    SimVektor2 dikSag = new SimVektor2(yon.Y, -yon.X);
                    SimVektor2 adaySol = EngellerdenCikar(d.Konum + dikSol * (adimUzunluk * 0.85f), d.Yaricap);
                    SimVektor2 adaySag = EngellerdenCikar(d.Konum + dikSag * (adimUzunluk * 0.85f), d.Yaricap);
                    float mesSol = SimVektor2.Mesafe(adaySol, OyuncuKonum);
                    float mesSag = SimVektor2.Mesafe(adaySag, OyuncuKonum);
                    cozulmus = mesSol <= mesSag ? adaySol : adaySag;
                }
                d.Konum = cozulmus;

                if (mesafe < Sabitler.OyuncuYaricap + d.Yaricap)
                {
                    OyuncuyaHasarVer(d.TemasHasari, d.Konum, olaylar);
                }
            }

            if (_yankiBekliyor)
            {
                _yankiKalan -= dt;
                if (_yankiKalan <= 0.0001f)
                {
                    _yankiBekliyor = false;
                    DusmanVarligi yankiHedef = null;
                    for (int i = 0; i < Dusmanlar.Count; i++)
                    {
                        if (Dusmanlar[i].Hayatta && Dusmanlar[i].Id == _yankiHedefId)
                        {
                            yankiHedef = Dusmanlar[i];
                            break;
                        }
                    }
                    if (yankiHedef == null)
                    {
                        yankiHedef = EnYakinDusman(8.0f);
                    }
                    if (yankiHedef != null)
                    {
                        int yankiHasar = (int)Math.Round(28f * IkizDarbeGucCarpani);
                        olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.IkizDarbeYankisi, yankiHedef.Id, OyuncuKonum, yankiHedef.Konum, yankiHasar, false));
                        DusmanaHasarVer(yankiHedef, yankiHasar, OyuncuKonum, false, olaylar);
                    }
                }
            }

            if (canliSayisi > 0 && _cekicBekliyor)
            {
                _cekicKalan -= dt;
                if (_cekicKalan <= 0.0001f)
                {
                    _cekicBekliyor = false;
                    SimVektor2 guncelHedefKonum = _cekicHedefKonum;
                    int isabetSayisi = 0;
                    for (int i = 0; i < Dusmanlar.Count; i++)
                    {
                        DusmanVarligi d = Dusmanlar[i];
                        if (!d.Hayatta) continue;
                        if (d.Id == _cekicHedefId) guncelHedefKonum = d.Konum;
                        if (SimVektor2.Mesafe(OyuncuKonum, d.Konum) <= _cekicMenzil)
                        {
                            isabetSayisi++;
                            DusmanaHasarVer(d, 28, OyuncuKonum, true, olaylar);
                        }
                    }
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CekicSavruldu, _cekicHedefId, OyuncuKonum, guncelHedefKonum, isabetSayisi, _cekicCiftYay));
                    if (isabetSayisi > 0 && _cekicCiftYay)
                    {
                        _yankiBekliyor = true;
                        _yankiKalan = IkizDarbeGecikmeSn;
                        _yankiHedefId = _cekicHedefId;
                        _yankiHedefKonum = guncelHedefKonum;
                    }
                }
            }
            else if (_cekicBekliyor && canliSayisi == 0)
            {
                _cekicBekliyor = false;
            }

            if (canliSayisi > 0 && _atesSoguma <= 0f && !_cekicBekliyor)
            {
                float menzil = Silah == SilahTuru.IgneTufegi ? 7.2f : 2.9f;
                DusmanVarligi hedef = EnYakinDusman(menzil);
                if (hedef != null)
                {
                    if (Silah == SilahTuru.IgneTufegi)
                    {
                        _atesSoguma = 0.36f / SaldiriHizCarpani;
                        olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.AtesEdildi, hedef.Id, OyuncuKonum, hedef.Konum, 12));
                        DusmanaHasarVer(hedef, 12, OyuncuKonum, false, olaylar);
                        if (CifteIgneAktif && hedef.Hayatta)
                        {
                            DusmanaHasarVer(hedef, 10, OyuncuKonum, true, olaylar);
                        }
                    }
                    else
                    {
                        _atesSoguma = 0.85f / SaldiriHizCarpani;
                        CekicYaySayaci++;
                        bool uygunCiftYay = IkizDarbeAktif && PirpirAktif && (CekicYaySayaci % 2 == 0);
                        _cekicBekliyor = true;
                        _cekicKalan = CekicTemasGecikmesiSn;
                        _cekicCiftYay = uygunCiftYay;
                        _cekicHedefId = hedef.Id;
                        _cekicHedefKonum = hedef.Konum;
                        _cekicMenzil = menzil;
                        olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CekicHazirlandi, hedef.Id, OyuncuKonum, hedef.Konum, CekicYaySayaci, uygunCiftYay));
                    }
                }
            }

            if (PirpirAktif && canliSayisi > 0 && _petSoguma <= 0f && !(Silah == SilahTuru.KokCekici && IkizDarbeAktif && !_secilenKartlar.Contains("P1")))
            {
                DusmanVarligi hedef = EnYakinDusman(8.0f);
                if (hedef != null)
                {
                    _petSoguma = 1.0f;
                    int dmg = (int)Math.Round(14f * PetHasarCarpani);
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.PetAtesEdildi, hedef.Id, OyuncuKonum, hedef.Konum, dmg));
                    DusmanaHasarVer(hedef, dmg, OyuncuKonum, false, olaylar);
                }
            }

            if (YayBicagiAktif && canliSayisi > 0 && _yaySoguma <= 0f)
            {
                DusmanVarligi hedef = EnYakinDusman(2.8f);
                if (hedef != null)
                {
                    _yaySoguma = 1.25f;
                    for (int i = 0; i < Dusmanlar.Count; i++)
                    {
                        DusmanVarligi d = Dusmanlar[i];
                        if (!d.Hayatta) continue;
                        if (SimVektor2.Mesafe(OyuncuKonum, d.Konum) <= 2.8f)
                        {
                            DusmanaHasarVer(d, 30, OyuncuKonum, true, olaylar);
                        }
                    }
                }
            }

            for (int i = 0; i < Kristaller.Count; i++)
            {
                XpKristali k = Kristaller[i];
                if (k.Toplandi) continue;
                float dist = SimVektor2.Mesafe(OyuncuKonum, k.Konum);
                if (dist < Sabitler.MagnetMenzili()) k.Miknatisli = true;
                if (k.Miknatisli && dist > 0.05f)
                {
                    SimVektor2 dir = (OyuncuKonum - k.Konum) / dist;
                    k.Konum += dir * (10.5f * dt);
                }
                if (dist < 0.65f)
                {
                    k.Toplandi = true;
                    Xp += k.Deger;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.XpToplandı, k.Id, k.Konum, OyuncuKonum, k.Deger));
                    if (Xp >= SonrakiSeviyeXp)
                    {
                        Xp -= SonrakiSeviyeXp;
                        Seviye++;
                        SonrakiSeviyeXp += 5;
                        KartTeklifiHazirla();
                        Durum = SavasDurumu.KartSecimi;
                        olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.SeviyeAtlandi, Seviye, OyuncuKonum, OyuncuKonum, Seviye));
                        return;
                    }
                }
            }

            bool kalanVar = false;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                if (Dusmanlar[i].Hayatta) { kalanVar = true; break; }
            }

            if (!kalanVar)
            {
                if (DalgaNo >= ToplamDalga)
                {
                    KazanilanPolen = ZaferPolenOdulu;
                    Durum = SavasDurumu.Zafer;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.ZaferKazanildi, 0, OyuncuKonum, OyuncuKonum, KazanilanPolen));
                }
                else
                {
                    DalgaNo++;
                    DalgaDogur(DalgaNo, olaylar);
                }
            }
        }

        private void DalgaDogur(int dalga, List<DalgaOlayi> olaylar)
        {
            Dusmanlar.Clear();
            switch (dalga)
            {
                case 1:
                    CemberDogur(DusmanTuru.Bit, 12, 5.8f, 7.2f);
                    break;
                case 2:
                    CemberDogur(DusmanTuru.Bit, 12, 6.0f, 7.5f);
                    CemberDogur(DusmanTuru.Kosucu, 2, 6.8f, 7.8f);
                    break;
                case 3:
                    CemberDogur(DusmanTuru.Bit, 10, 6.2f, 7.6f);
                    CemberDogur(DusmanTuru.Kosucu, 3, 6.9f, 8.0f);
                    TekDogur(DusmanTuru.Kabuk, new SimVektor2(0f, 7.2f));
                    break;
                case 4:
                    CemberDogur(DusmanTuru.Bit, 14, 6.2f, 8.0f);
                    CemberDogur(DusmanTuru.Kosucu, 4, 7.0f, 8.2f);
                    TekDogur(DusmanTuru.Kabuk, new SimVektor2(-4.2f, 7.2f));
                    TekDogur(DusmanTuru.Kabuk, new SimVektor2(4.2f, 7.2f));
                    break;
                case 5:
                    TekDogur(DusmanTuru.Tokmak, new SimVektor2(0f, 6.4f));
                    CemberDogur(DusmanTuru.Bit, 6, 5.8f, 7.4f);
                    break;
            }
            DalgaBaslangicDusmanSayisi = Dusmanlar.Count;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DalgaBasladi, dalga, OyuncuKonum, OyuncuKonum, dalga));
        }

        private void CemberDogur(DusmanTuru tur, int adet, float minYaricap, float maxYaricap)
        {
            for (int i = 0; i < adet; i++)
            {
                float aci = (float)(i * Math.PI * 2.0 / adet) + Rnd01() * 0.25f;
                float r = minYaricap + Rnd01() * (maxYaricap - minYaricap);
                float x = Math.Max(-ArenaYariGenislik + 0.8f, Math.Min(ArenaYariGenislik - 0.8f, (float)Math.Cos(aci) * r));
                float y = Math.Max(-ArenaYariDerinlik + 0.8f, Math.Min(ArenaYariDerinlik - 0.8f, (float)Math.Sin(aci) * r + 1.8f));
                TekDogur(tur, new SimVektor2(x, y));
            }
        }

        private void TekDogur(DusmanTuru tur, SimVektor2 konum)
        {
            DusmanVarligi d = new DusmanVarligi { Id = _sonrakiDusmanId++, Tur = tur, Konum = konum, Hayatta = true, BakinisYon = new SimVektor2(0f, -1f) };
            switch (tur)
            {
                case DusmanTuru.Bit:
                    d.MaxCan = 12; d.XpDegeri = 1; d.Hiz = 2.15f; d.Yaricap = 0.42f; d.TemasHasari = 6;
                    break;
                case DusmanTuru.Kosucu:
                    d.MaxCan = 24; d.XpDegeri = 2; d.Hiz = 2.95f; d.Yaricap = 0.50f; d.TemasHasari = 10; d.SaldiriSoguma = 1.4f;
                    break;
                case DusmanTuru.Kabuk:
                    d.MaxCan = 48; d.XpDegeri = 3; d.Hiz = 1.45f; d.Yaricap = 0.68f; d.TemasHasari = 12;
                    break;
                case DusmanTuru.Tokmak:
                    d.MaxCan = 420; d.XpDegeri = 0; d.Hiz = 1.55f; d.Yaricap = 1.35f; d.TemasHasari = 16; d.SaldiriSoguma = 1.8f;
                    break;
            }
            d.Can = d.MaxCan;
            d.Konum = EngellerdenCikar(d.Konum, d.Yaricap + 0.15f);
            Dusmanlar.Add(d);
        }

        private SimVektor2 EngellerdenCikar(SimVektor2 konum, float yaricap)
        {
            SimVektor2 p = konum;
            for (int iter = 0; iter < 2; iter++)
            {
                for (int i = 0; i < Engeller.Count; i++)
                {
                    ArenaEngeli e = Engeller[i];
                    if (e.KutuMu)
                    {
                        float minX = e.Merkez.X - e.YariGenislik;
                        float maxX = e.Merkez.X + e.YariGenislik;
                        float minY = e.Merkez.Y - e.YariDerinlik;
                        float maxY = e.Merkez.Y + e.YariDerinlik;

                        float cx = Math.Max(minX, Math.Min(maxX, p.X));
                        float cy = Math.Max(minY, Math.Min(maxY, p.Y));

                        float dx = p.X - cx;
                        float dy = p.Y - cy;
                        float distKare = dx * dx + dy * dy;

                        if (distKare < 1e-8f)
                        {
                            // Merkez kutunun içinde: en kısa kenardan dışarı it
                            float solMes = Math.Abs(p.X - minX);
                            float sagMes = Math.Abs(maxX - p.X);
                            float altMes = Math.Abs(p.Y - minY);
                            float ustMes = Math.Abs(maxY - p.Y);
                            float enKisa = Math.Min(Math.Min(solMes, sagMes), Math.Min(altMes, ustMes));
                            if (enKisa == solMes) p = new SimVektor2(minX - yaricap, p.Y);
                            else if (enKisa == sagMes) p = new SimVektor2(maxX + yaricap, p.Y);
                            else if (enKisa == altMes) p = new SimVektor2(p.X, minY - yaricap);
                            else p = new SimVektor2(p.X, maxY + yaricap);
                        }
                        else if (distKare < yaricap * yaricap)
                        {
                            float dist = (float)Math.Sqrt(distKare);
                            float itme = yaricap - dist;
                            p = new SimVektor2(p.X + (dx / dist) * itme, p.Y + (dy / dist) * itme);
                        }
                    }
                    else
                    {
                        float dx = p.X - e.Merkez.X;
                        float dy = p.Y - e.Merkez.Y;
                        float minMesafe = e.YariGenislik + yaricap;
                        float distKare = dx * dx + dy * dy;
                        if (distKare < minMesafe * minMesafe)
                        {
                            if (distKare < 1e-10f)
                            {
                                p = new SimVektor2(e.Merkez.X + minMesafe, e.Merkez.Y);
                            }
                            else
                            {
                                float dist = (float)Math.Sqrt(distKare);
                                float itme = minMesafe - dist;
                                p = new SimVektor2(p.X + (dx / dist) * itme, p.Y + (dy / dist) * itme);
                            }
                        }
                    }
                }
                p = SimVektor2.Kisitla(p, -ArenaYariGenislik + yaricap, ArenaYariGenislik - yaricap, -ArenaYariDerinlik + yaricap, ArenaYariDerinlik - yaricap);
            }
            return p;
        }

        private void DusmanaHasarVer(DusmanVarligi d, int hamHasar, SimVektor2 kaynak, bool kritik, List<DalgaOlayi> olaylar)
        {
            if (!d.Hayatta) return;
            int hasar = d.Tur == DusmanTuru.Kabuk ? (int)Math.Max(1, Math.Round(hamHasar * 0.85f)) : hamHasar;
            d.Can -= hasar;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanVuruldu, d.Id, kaynak, d.Konum, hasar, kritik));

            if (d.Can <= 0)
            {
                d.Can = 0;
                d.Hayatta = false;
                OldurulenSayisi++;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanOldu, d.Id, kaynak, d.Konum, d.XpDegeri, d.Tur == DusmanTuru.Tokmak));
                if (d.XpDegeri > 0)
                {
                    Kristaller.Add(new XpKristali { Id = _sonrakiKristalId++, Konum = d.Konum, Deger = d.XpDegeri });
                }
            }
        }

        private void OyuncuyaHasarVer(int hasar, SimVektor2 kaynak, List<DalgaOlayi> olaylar)
        {
            if (HasarKorumaKalan > 0f || Durum != SavasDurumu.DevamEdiyor) return;
            OyuncuCan = Math.Max(0, OyuncuCan - hasar);
            HasarKorumaKalan = Sabitler.HasarKorumaSuresi;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.OyuncuHasarAldi, 0, kaynak, OyuncuKonum, hasar));

            if (OyuncuCan <= 0)
            {
                Durum = SavasDurumu.Yenilgi;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YenilgiOldu, 0, OyuncuKonum, OyuncuKonum, 0));
            }
        }

        private DusmanVarligi EnYakinDusman(float maxMenzil)
        {
            DusmanVarligi secilen = null;
            float enKisa = maxMenzil;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta) continue;
                float m = SimVektor2.Mesafe(OyuncuKonum, d.Konum);
                if (m <= enKisa)
                {
                    enKisa = m;
                    secilen = d;
                }
            }
            return secilen;
        }

        private void KartTeklifiHazirla()
        {
            SunulanKartlar.Clear();
            if (_kartTeklifSayisi == 0)
            {
                SunulanKartlar.Add(TumKartlar[0]);
                SunulanKartlar.Add(TumKartlar[1]);
                SunulanKartlar.Add(TumKartlar[2]);
            }
            else
            {
                for (int i = 0; i < TumKartlar.Length && SunulanKartlar.Count < 3; i++)
                {
                    if (!_secilenKartlar.Contains(TumKartlar[i].Id))
                        SunulanKartlar.Add(TumKartlar[i]);
                }
                while (SunulanKartlar.Count < 3)
                {
                    SunulanKartlar.Add(TumKartlar[SunulanKartlar.Count]);
                }
            }
            _kartTeklifSayisi++;
        }

        private float Rnd01()
        {
            _rng ^= _rng << 13;
            _rng ^= _rng >> 17;
            _rng ^= _rng << 5;
            return (_rng & 0xFFFF) / 65535f;
        }
    }

    internal static class SabitExtensions
    {
        public static float MagnetMenzili(this SavasSabitleri _) => 3.2f;
    }
}

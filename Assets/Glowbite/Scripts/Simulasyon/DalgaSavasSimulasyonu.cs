using System;
using System.Collections.Generic;

namespace Glowbite.Simulasyon
{
    public enum SilahTuru
    {
        IgneTufegi = 0,
        KokCekici = 1,
        /// <summary>Atölye'de artık sunulmaz; yerini Tohum Asası aldı.</summary>
        TohumYayi = 2,
        TohumAsasi = 3,
        IsikEldiveni = 4
    }

    public enum DusmanTuru
    {
        Bit = 0,
        Kosucu = 1,
        Kabuk = 2,
        Tokmak = 3,
        Tukuren = 4,
        Kazici = 5,
        Anac = 6,
        /// <summary>Altın Ateşböceği: saldırmaz, kaçar, dalga sayımına girmez.</summary>
        AltinBocek = 7,
        /// <summary>Yürünen seferde karanlıkta oyalananı kovalayan gölge; hiçbir sürüde veya yuvada yoktur.</summary>
        GeceAvcisi = 8,
        /// <summary>Toprağın altından ilerler, oyuncunun dibinden fırlar; ardından yüzeyde savunmasız kalır.</summary>
        Dikenli = 9,
        /// <summary>Engellerin üstünden yan açıyla süzülür, ince uyarı hattından sonra dalar.</summary>
        KaranlikGuve = 10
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

        /// <summary>Noktanın engel yüzeyine uzaklığı; içerideyse sıfır veya negatif.</summary>
        public float Uzaklik(SimVektor2 p)
        {
            if (!KutuMu) return SimVektor2.Mesafe(p, Merkez) - YariGenislik;
            float dx = Math.Max(0f, Math.Abs(p.X - Merkez.X) - YariGenislik);
            float dy = Math.Max(0f, Math.Abs(p.Y - Merkez.Y) - YariDerinlik);
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }

    public readonly struct KartVerisi
    {
        public readonly string Id;
        public readonly string Ad;
        public readonly string Etki;

        /// <summary>Dal kodu: M, N, P, E, Z, K (dallar.json).</summary>
        public readonly string Dal;
        /// <summary>Önce seçilmiş olması gereken kart; kök kartta null.</summary>
        public readonly string Gerekli;

        public KartVerisi(string id, string ad, string etki, string gerekli = null)
        {
            Id = id;
            Ad = ad;
            Etki = etki;
            Dal = id.Substring(0, 1);
            Gerekli = gerekli;
        }
    }

    public enum HalkaAsamasi
    {
        Yok = 0,
        Ic = 1,
        DisUyari = 2,
        DisYayilma = 3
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
        public SimVektor2 ItmeHizi;
        public float ItmeKalan;

        // Boss Böcek hücumu ve Koşucu hamlesi: uyarı hattı HucumBaslangic → HedefNokta, sonra aynı hat üzerinde koşu.
        public bool HucumHazirligi;
        public bool Hucumda;
        public SimVektor2 HucumBaslangic;
        public float HucumGecen;
        public float HucumSuresi;
        public bool HucumVurdu;
        public float ToparlanmaKalan;
        /// <summary>Hattın ucu duvar veya engel: ıskalayan Koşucu orada sersemler.</summary>
        public bool HucumCarpacak;
        /// <summary>Koşucu duvara çarptı veya bakır hat çarptı: hareket, hamle ve temas hasarı yok.</summary>
        public float SersemKalan;
        /// <summary>Kabuk'un ön zırhı bu süre boyunca kırıktır.</summary>
        public float ZirhKirikKalan;

        // Tokmak çift halkası: merkez HedefNokta.
        public HalkaAsamasi HalkaAsamasi;
        /// <summary>Dışa yürüyen halkanın anlık yarıçapı.</summary>
        public float HalkaCephesi;
        public float HalkaOncekiMesafe;

        /// <summary>Kazıcı toprak altında: vurulamaz, hedeflenemez, temas etmez.</summary>
        public bool Gomulu;
        public float GomuluSure;
        /// <summary>Anaç'ın doğurduğu yavruda annesinin kimliği; diğerlerinde 0.</summary>
        public int AnaId;
        public int TitresimSayisi;

        /// <summary>Soğuk Mühür işaretinin kalan süresi.</summary>
        public float IsaretKalan;
        public float KivilcimSoguma;
        /// <summary>Kırağı: işaretliyken alınan ana darbe sayısı.</summary>
        public int KiragiDarbe;

        /// <summary>Ateş yolu: kalan yanma süresi, sonraki yanma tiki, Harlama yükü ve tepkime koruması.</summary>
        public float YanmaKalan;
        public float YanmaSayac;
        public int YanmaYuku;
        public float TepkimeBekleme;

        /// <summary>Işık Kapanı: yerinden kıpırdayamaz ve hamle yapamaz; değene yine temas hasarı verir.</summary>
        public float KokKalan;
        /// <summary>Tohum küresinin hafif yavaşlatması.</summary>
        public float TohumYavasKalan;

        /// <summary>Akıllı sürünün kısa hamlesi: önce gerilme (SaldiriHazirliyor), sonra koşu (Hucumda).</summary>
        public bool YakinHamle;
        public float YakinSoguma;

        /// <summary>Altın Ateşböceği: karanlığa kaçana kadar kalan süre ve sıradaki yön kararı.</summary>
        public float OmurKalan;
        public float KararKalan;

        /// <summary>Oyuncuyu biliyor mu, arıyor mu, uyuyor mu. Çalısı ve uyuyan sürüsü olmayan haritada hep Takip.</summary>
        public DusmanAlgisi Algi;
        /// <summary>Sürdüğü algı durumunun kalan süresi.</summary>
        public float AlgiKalan;
        public SimVektor2 AramaYeri;
        public bool AramaVardi;
        /// <summary>Uyurken fener konisinde kesintisiz geçen süre.</summary>
        public float IsikGecen;
        /// <summary>Oyuncudan çok uzakta kesintisiz geçen süre (sefer).</summary>
        public float IzKaybi;

        /// <summary>Asit birikintisinin içinde.</summary>
        public bool Asitte;
        /// <summary>Sonraki yanmaya, itme bonusunun yeniden işlemesine ve son güçlü itmenin bitmesine kalan süreler.</summary>
        internal float AsitSayac, AsitBonusBekleme, AsitItmeKalan;
        /// <summary>Yaylı mantarın yayında kalan süre.</summary>
        public float UcusKalan;
        public float UcusSuresi;
        public SimVektor2 UcusBas, UcusBit;

        /// <summary>Önceki koşuda oyuncuyu deviren tür: işaretli, dayanıklı ve ödüllü.</summary>
        public bool Intikam;

        /// <summary>Jeneratör sesine uyanan böceğin oyuncudan önce jeneratöre koştuğu süre.</summary>
        public float AkinKalan;
        /// <summary>Haritadaki sürü tanımının sırası + 1; sürüden gelmeyende 0.</summary>
        internal int SuruNo;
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
        IkizDarbeYankisi = 14,
        JeneratorSarjBasladi = 15,
        JeneratorTamamlandi = 16,
        OdulAlindi = 17,
        BossHucumBasladi = 18,
        KosucuUyariBasladi = 19,
        KosucuHamleBasladi = 20,
        KosucuSersemledi = 21,
        KabukZirhiTuttu = 22,
        YuvaTitredi = 23,
        DusmanDogdu = 24,
        KasaFitilYandi = 25,
        KasaPatladi = 26,
        BakirHatParladi = 27,
        BakirHatBosaldi = 28,
        KabukZirhiKirildi = 29,
        BossDisHalka = 30,
        BossYenildi = 31,
        DusmanCekildi = 32,
        KayitAlindi = 33,
        YayBicagiSavruldu = 34,
        YavruAtesEdildi = 35,
        TukurenHazirlandi = 36,
        AsitFirlatildi = 37,
        AsitDustu = 38,
        KaziciKilitlendi = 39,
        KaziciCikti = 40,
        AnacTitredi = 41,
        AnacDogurdu = 42,
        TohumOkuAtildi = 43,
        EkIgneAtildi = 44,
        DeliciArkAtisi = 45,
        KuleKuruldu = 46,
        KuleAtesEtti = 47,
        KulePatladi = 48,
        KuleCekti = 49,
        RayCizildi = 50,
        KivilcimCakti = 51,
        KiragiCatladi = 52,
        DoluYagdi = 53,
        KisIziBirakildi = 54,
        KalkanYenilendi = 55,
        KalkanEmdi = 56,
        DikenPatladi = 57,
        UgultuItti = 58,
        CanDalgasi = 59,
        /// <summary>HedefId: SkilTuru, Hedef: koninin ucu, Deger: süre (ms).</summary>
        SkilKullanildi = 60,
        /// <summary>Deger: küre kimliği (Kureler).</summary>
        KureFirlatildi = 61,
        KureSekti = 62,
        /// <summary>Deger: kombodaki sıra (1..3), Kritik: itici son yumruk.</summary>
        YumrukAtildi = 63,
        /// <summary>Kısa hamle için gerilme başladı. Deger: uyarı (ms).</summary>
        YakinHamleHazirlandi = 64,
        YakinHamleBasladi = 65,
        /// <summary>Altın Ateşböceği çıktı. Deger: ömür (ms).</summary>
        AltinBelirdi = 66,
        /// <summary>Deger: kazanılan Polen.</summary>
        AltinYakalandi = 67,
        AltinKacti = 68,
        /// <summary>Zincir görünür ve büyüdü. Hedef: son ölümün yeri, Deger: zincirdeki ölüm.</summary>
        ZincirArtti = 69,
        /// <summary>Her beşinci ölümde. Deger: ekstra XP.</summary>
        ZincirOdulu = 70,
        /// <summary>Süre doldu. Deger: son sayı.</summary>
        ZincirBitti = 71,
        /// <summary>HedefId: çalı, Baslangic: son görülen yer, Deger: kanan böcek.</summary>
        CaliyaGirildi = 72,
        /// <summary>Deger: CalidanCikis. Kritik: pusu penceresi açıldı.</summary>
        CalidanCikildi = 73,
        /// <summary>Dolan çalı yeniden gizleyebilir.</summary>
        CaliHazir = 74,
        /// <summary>Deger: UyanmaNedeni.</summary>
        DusmanUyandi = 75,
        /// <summary>Çalıdan çıkınca ilk vuruş; hedef başına bir kez. Deger: katlanmış hasar.</summary>
        PusuVurusu = 76,
        /// <summary>Sefer: kuşatması biten jeneratörün hattı kalıcı yandı. HedefId: jeneratör, Baslangic → Hedef: hattın uçları, Deger: yeni gece tehdidi.</summary>
        IsikAgiYandi = 77,
        /// <summary>HedefId: jeneratör, Deger: ek Polen veya dolan can.</summary>
        JeneratorOduluVerildi = 78,
        /// <summary>Oyuncu yanan ışığın içine girdi.</summary>
        GuvenliBolgeyeGirildi = 79,
        /// <summary>Asit birikintisi yaktı. HedefId: böcek, 0 ise oyuncu. Deger: cana işleyen hasar.</summary>
        AsitYakti = 80,
        /// <summary>Güçlü itme böceği aside düşürdü. HedefId: böcek, Hedef: sıçrama yeri, Deger: yanan böcek.</summary>
        AsitSicradi = 81,
        /// <summary>HedefId: böcek, 0 ise oyuncu. Baslangic → Hedef: A → B, Deger: uçuş (ms).</summary>
        MantarFirlatti = 82,
        MantarIndi = 83,
        /// <summary>Oyuncu köprüye bastı. Deger: ayrıldıktan sonra çökmeye kalacak süre (ms).</summary>
        KopruCatirdadi = 84,
        /// <summary>Deger: boşluğa düşen böcek.</summary>
        KopruCoktu = 85,
        /// <summary>Deger: Polen. Kritik: kart seçimi açıldı.</summary>
        SandikAcildi = 86,
        /// <summary>Deger: Polen.</summary>
        GizliKoseAcildi = 87,
        /// <summary>İntikam Böceği görülecek kadar yakın. Deger: DusmanTuru.</summary>
        IntikamBelirdi = 88,
        /// <summary>Deger: Polen.</summary>
        IntikamAlindi = 89,
        /// <summary>Baslangic: geleceği yön, Deger: belirmesine kalan süre (ms).</summary>
        AvciYaklasiyor = 90,
        AvciBelirdi = 91,
        /// <summary>Hedefini kaybetti. HedefId: avcı, henüz belirmediyse 0.</summary>
        AvciCekildi = 92,
        /// <summary>Dalış hattı kilitlendi. Baslangic → Hedef: hat, Deger: uyarı (ms).</summary>
        AvciGerildi = 93,
        AvciDaldi = 94,

        // Aksiyon paketi: sınıf pasifleri, kuşatma akını, Dikenli ve Karanlık Güve.
        /// <summary>Fener Tüfeği'nin 3. atışı. Baslangic → Hedef: okun yolu, Deger: vurulan sayısı.</summary>
        AgirOkAtildi = 95,
        /// <summary>Tohum Asası'nın arkı bir böcekten ötekine sıçradı. Deger: sıçrama sırası (1'den).</summary>
        ZincirBuyusu = 96,
        /// <summary>Kök Sopası'nın 3. vuruşu tam tur döndü. Deger: vurulan sayısı.</summary>
        KiranSavurma = 97,
        /// <summary>Işık Eldiveni'nin 4. vuruşu. Hedef: patlayan böceğin yeri, Deger: vurulan sayısı.</summary>
        GolgePatlamasi = 98,
        /// <summary>Uyanan jeneratör yakındaki sürüyü ayağa kaldırdı. Hedef: jeneratör, Deger: uyanan sayısı.</summary>
        KusatmaAkini = 99,
        /// <summary>Çıkış yeri kilitlendi. Hedef: nokta, Deger: uyarı (ms).</summary>
        DikenliKilitlendi = 100,
        DikenliFirladi = 101,
        DikenliGomuldu = 102,
        /// <summary>Dalış hattı kilitlendi. Baslangic → Hedef: hat, Deger: uyarı (ms).</summary>
        GuveGerildi = 103,
        GuveDaldi = 104,

        // Yükseltme Ağacı Adım 2: Dönen Fenerler yan silahı ve Fener Çemberi evrimi.
        /// <summary>Dönen fener bir böceğe çarptı. HedefId: düşman, Baslangic: fener, Hedef: düşman, Deger: hasar, Kritik: güçlü itme veya fırlama.</summary>
        DonenFenerVurdu = 105,
        /// <summary>Fener Çemberi dışa doğru fırladı. HedefId: fener adedi, Baslangic/Hedef: oyuncu, Deger: hedef yarıçap (cm).</summary>
        FenerCemberiFirladi = 106,

        // Yükseltme Ağacı Adım 3: Ateş Yolu, 2 Tepkime ve 2 Yeni Birleşim.
        YanmaHasari = 107,
        KorSicradi = 108,
        HarlamaPatladi = 109,
        AtesCemberiYayildi = 110,
        BuharPatlamasi = 111,
        BuzKirigi = 112,
        SimsekKulesiSicradi = 113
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

    public sealed partial class DalgaSavasSimulasyonu
    {
        /// <summary>Koşulan bölümün dalga sayısı (haritalı sektörde ek durakla); son dalga boss dalgasıdır.</summary>
        /// <remarks>Seferde aşama sayısıdır: her jeneratöre bir yol ve bir kuşatma, sonda Tokmak.</remarks>
        public int ToplamDalga => SeferVar ? Harita.Jeneratorler.Length * 2 + 1 : AktifBolum.DalgaSayisi + (Harita != null ? Harita.EkDalga : 0);
        public const float MinUyariSuresi = 0.85f;
        public const int ZaferPolenOdulu = 100;
        public const float CekicTemasGecikmesiSn = 0.180f;
        public const float CekicYerelTutmaSn = 0.035f;

        // Kimlikler ve ön koşullar TasarimVerisi/kartlar.json ile aynıdır (test kilitler).
        // Açıklamalar bu sahnede gerçekten olan etkiyi anlatır.
        public static readonly KartVerisi[] TumKartlar =
        {
            new KartVerisi("K1", "Zırhlı Kalp", "Azami canın 25 artar, 25 can yenilenir."),
            new KartVerisi("N1", "Seri Atış", "Ana silah %20 daha sık vurur."),
            new KartVerisi("P1", "Pırpır", "Pırpır sahaya iner, saniyede bir 14 hasar verir."),
            new KartVerisi("M1", "Yay Bıçağı", "1,25 sn'de bir kalabalığa 30 hasarlık, 120°'lik yay çizer."),
            new KartVerisi("N2", "İğne", "Her ana vuruşta 10 hasarlık ek ok fırlar.", "N1"),
            new KartVerisi("P2", "Keskin Kanat", "Pırpır her 3. saldırıda ikinci hedefe %75 güçle vurur.", "P1"),
            new KartVerisi("P4", "Çevik Kanat", "Pırpır %20 daha sık saldırır.", "P1"),
            new KartVerisi("M2", "Uzun Sap", "Yayın erişimi 0,7 m uzar, açısı 150° olur.", "M1"),
            new KartVerisi("M3", "Ağırlık", "Yayın ucundaki düşmanlar %35 fazla hasar alır.", "M1"),
            new KartVerisi("M4", "Geri Savur", "Her 2. yay küçükleri 0,8 m iter, irilere +8 hasar.", "M1"),
            new KartVerisi("M5", "Hızlı Bilek", "Yay Bıçağı 1 sn'de bir döner.", "M1"),
            new KartVerisi("N3", "Sekme", "İğne 3 m içindeki başka düşmana %65 güçle sıçrar.", "N2"),
            new KartVerisi("N4", "Çifte Uç", "Her 3. iğne ikiye ayrılır; ikinci ok %70 güçte.", "N2"),
            new KartVerisi("N5", "Nokta Atışı", "Aynı hedefe 3. iğne 18 ek hasar verir.", "N2"),
            new KartVerisi("E1", "Cep Kulesi", "6 sn'de bir yanına kule kurulur; 5 m'ye 10 hasar atar."),
            new KartVerisi("E2", "Mıknatıs", "Kule kurulunca yakındaki küçükleri 0,8 m çeker.", "E1"),
            new KartVerisi("E3", "Çapraz Ateş", "Kule her 4. atışta 60° açıyla iki yan ok yollar.", "E1"),
            new KartVerisi("E4", "Uzun Namlu", "Kule menzili +1,5 m; ilk mermisi bir kez deler.", "E1"),
            new KartVerisi("E5", "Bakım", "Kule taşınırken eski yerde 20 hasarlık patlama bırakır.", "E1"),
            new KartVerisi("Z1", "Soğuk Mühür", "Ana isabet 2 sn işaretler ve %15 yavaşlatır."),
            new KartVerisi("Z2", "Kıvılcım", "İşaretli düşmana 2 sn'de bir 10 elektrik hasarı.", "Z1"),
            new KartVerisi("Z3", "İletken", "Kıvılcım yakındaki ikinci düşmana 8 hasar sıçratır.", "Z2"),
            new KartVerisi("Z4", "Kış İzi", "İşaretli düşman ölünce 1 sn yavaşlatma alanı bırakır.", "Z1"),
            new KartVerisi("Z5", "Dolu", "Her 4. işaretlemede hedef çevresine 16 hasar.", "Z1"),
            new KartVerisi("K2", "Yaprak Zırh", "8 sn'de bir 10 kalkan; ilk yük hemen gelir.", "K1"),
            new KartVerisi("K3", "Diken", "Hasar alınca yakındaki düşmanlara 18 hasar.", "K1"),
            new KartVerisi("K4", "Emniyet", "Kalkan varken ana silah %15 daha güçlü.", "K2"),
            new KartVerisi("K5", "Uğultu", "6 sn'de bir küçükleri 1 m iter ve 10 hasar verir.", "K1"),
            new KartVerisi("F1", "Dönen Fenerler", "Çevrende 2 pirinç fener döner; değdiği böceğe 16 hasar verip hafifçe iter."),
            new KartVerisi("F2", "Üçüncü Fener", "Yörüngeye 1 fener daha eklenir, toplam 3 fener 20 hasarla döner.", "F1"),
            new KartVerisi("F3", "Geniş Yörünge", "Yörünge yarıçapı +0,7 m genişler, dönüş hızı %35 artar.", "F1"),
            new KartVerisi("F4", "İten Işık", "Fenerler değdiği böceği 1,4 m geri savurur; asit birikintisine düşeni sıçratır.", "F1"),
            new KartVerisi("A1", "Kor Uç", "Ana vuruşlar düşmanı 3 sn yakar; her 0,5 sn'de 6 amber yanma hasarı verir."),
            new KartVerisi("A2", "Sıçrayan Kor", "Yanarken ölen düşman ateşi 2,6 m içindeki 2 komşusuna geçirir.", "A1"),
            new KartVerisi("A3", "Harlama", "Üst üste 3 yanma biriken düşman patlar, 2,2 m çevreye 28 hasar verir.", "A1")
        };

        public const float XpCekimHizi = 10.5f;
        public const float XpToplamaYaricapi = 0.65f;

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

        /// <summary>Kalıcı yükseltme ve Sera artışı; Baslat'tan önce verilir. Derecelide uygulanmaz.</summary>
        public KosuBonusu Bonus { get; set; }
        private KosuBonusu _bonus;
        /// <summary>Oynanacak bölüm; Baslat'tan önce verilir.</summary>
        public BolumTanimi Bolum { get; set; } = Bolumler.Ilk;
        /// <summary>Süren koşunun bölümü. Derecelide her zaman ilk bölüm.</summary>
        public BolumTanimi AktifBolum { get; private set; } = Bolumler.Ilk;
        /// <summary>Zafer veya yenilgide hesaplanan Polen dökümü.</summary>
        public KosuOdulu Odul { get; private set; }

        public int IgneHasari => (int)Math.Round(Sabitler.IgneHasar * (1f + _bonus.HasarArtisi));
        public int CekicHasari => (int)Math.Round(Sabitler.CekicHasar * (1f + _bonus.HasarArtisi));
        public float IgneMenzili => Sabitler.IgneMenzil * (1f + _bonus.MenzilArtisi);
        public float CekicMenzili => Sabitler.CekicMenzil * (1f + _bonus.MenzilArtisi);
        public float IgnePeriyodu => Sabitler.IgnePeriyot * (1f - _bonus.PeriyotAzalisi);
        public float CekicPeriyodu => Sabitler.CekicPeriyot * (1f - _bonus.PeriyotAzalisi);
        public float MiknatisMenzili => Sabitler.XpMiknatisMenzili + _bonus.EkMiknatis;

        public bool PirpirAktif { get; private set; }
        public float SaldiriHizCarpani { get; private set; } = 1f;
        public bool YayBicagiAktif { get; private set; }
        public bool CifteIgneAktif { get; private set; }
        public float PetHasarCarpani { get; private set; } = 1f;

        /// <summary>Koşu başında seçilen yan silah; yalnız Harita.YanSilahSecimi açıkken uygulanır.</summary>
        public YanSilahTuru? BaslangicYanSilahi { get; set; }
        public bool YanSilahSecimiAktif => Harita != null && Harita.YanSilahSecimi && BaslangicYanSilahi.HasValue;

        public bool IkizDarbeAktif { get; private set; }
        public int CekicYaySayaci { get; private set; }
        public int DalgaBaslangicDusmanSayisi { get; private set; }
        public bool Duraklatildi { get; set; }
        /// <summary>Test ve kanıt anahtarı: ana silahın otomatik saldırısını durdurur. Oyun açmaz.</summary>
        public bool SaldiriKapali { get; set; }

        // Jeneratör durumu Jeneratorler listesindedir (Sefer dosyası); JeneratorKonum/Sarj/Uyandi/Tamamlandi sıradakini okur.
        public float JeneratorSarjOrani => Math.Min(1f, JeneratorSarj / JeneratorSarjSuresi);
        private float JeneratorSarjSuresi => SektorAkisiVar ? Sabitler.KusatmaSuresi : Sabitler.JeneratorSarjSuresi;
        /// <summary>Oynanacak sektör; Baslat'tan önce verilir. Boşsa kapılı eski arena kuralları geçerlidir.</summary>
        public SektorHaritasi Harita { get; set; }
        /// <summary>Haritalı sektörde kilitli kapı yoktur.</summary>
        public bool KapiVar => Harita == null;
        /// <summary>Kapılı arenada kuzey, jeneratör dolana kadar kapalıdır.</summary>
        public bool BolgeAcik => !KapiVar || JeneratorTamamlandi;
        /// <summary>Kuzey ışık tonunun başladığı çizgi (yalnız görünüm).</summary>
        public float KuzeyCizgisi => Harita != null ? Harita.KuzeyY : Sabitler.BolgeSinirY;
        public SimVektor2 OdulKonum { get; private set; }
        public bool OdulAlindi { get; private set; }

        private const float NisanTutmaSn = 0.45f;
        private SimVektor2 _nisanYon = SimVektor2.Ileri;
        private float _nisanKalan;
        /// <summary>Karakterin baktığı yön: saldırırken hedef, aksi halde yürüyüş yönü.</summary>
        public SimVektor2 OyuncuBakis => _nisanKalan > 0f ? _nisanYon : OyuncuYon;
        /// <summary>Bakış yönü bir saldırı hedefinden geliyor (yalnız görünüm okur).</summary>
        public bool Nisanda => _nisanKalan > 0f;

        public int DalgaKalanDusmanSayisi
        {
            get
            {
                int say = 0;
                for (int i = 0; i < Dusmanlar.Count; i++)
                {
                    if (DalgayaSayilir(Dusmanlar[i])) say++;
                }
                return say + BekleyenDusmanSayisi;
            }
        }

        public List<DusmanVarligi> Dusmanlar { get; } = new List<DusmanVarligi>(48);
        public List<XpKristali> Kristaller { get; } = new List<XpKristali>(64);
        public List<KartVerisi> SunulanKartlar { get; } = new List<KartVerisi>(3);
        public List<ArenaEngeli> Engeller { get; } = new List<ArenaEngeli>(24);
        private readonly HashSet<string> _secilenKartlar = new HashSet<string>();
        private readonly List<string> _secimSirasi = new List<string>(16);
        private int _petSaldiriSayaci;
        private uint _kartRng;

        /// <summary>Derecelide yenileme gizli ve işlevsizdir (kurallar.json ranked.allowedRerolls = 0).</summary>
        public bool DereceliMod { get; set; }
        public int KalanYenileme { get; private set; }

        public bool YenilenebilirMi =>
            Durum == SavasDurumu.KartSecimi && !DereceliMod && KalanYenileme > 0 && SunulmayanYasalKartVar();

        public void EngelleriAyarla(IReadOnlyList<ArenaEngeli> engeller)
        {
            Engeller.Clear();
            _izgara.Birak();
            if (engeller == null) return;
            for (int i = 0; i < engeller.Count; i++)
            {
                Engeller.Add(engeller[i]);
            }
        }

        public void EngelleriTemizle()
        {
            Engeller.Clear();
            _izgara.Birak();
        }

        public float ArenaYariGenislik = 7.5f;
        public float ArenaYariDerinlik = 9.5f;

        private readonly AkisAlani _akis = new AkisAlani();
        // Kalabalık haritada engel sorguları ızgaradan, az engelde düz listeden okunur; sonuç aynıdır.
        private const int IzgaraEsigi = 24;
        private readonly EngelIzgarasi _izgara = new EngelIzgarasi();
        private bool IzgaraVar => Engeller.Count >= IzgaraEsigi && _izgara.Adet == Engeller.Count;
        private int _sonrakiDusmanId = 1;
        private int _sonrakiKristalId = 1;
        private float _atesSoguma;
        private float _petSoguma;
        private bool _cekicBekliyor;
        private float _cekicKalan;
        private int _cekicHedefId;
        private SimVektor2 _cekicHedefKonum;
        private float _cekicMenzil;
        private int _kartTeklifSayisi;
        private uint _rng = 2463534242u;

        public DalgaSavasSimulasyonu(SavasSabitleri sabitler = null)
        {
            Sabitler = sabitler ?? SavasSabitleri.Varsayilan();
            Baslat(SilahTuru.IgneTufegi);
        }

        /// <summary>Yeni koşu: 1. dalga, kayıt noktası yok.</summary>
        public void Baslat(SilahTuru silah, List<DalgaOlayi> olaylar = null)
        {
            _kayit = null;
            _odenen = default;
            KosuyuSifirla(silah);
            DalgaDogur(1, olaylar);
        }

        private void KosuyuSifirla(SilahTuru silah)
        {
            Silah = silah;
            Durum = SavasDurumu.DevamEdiyor;
            if (Harita != null)
            {
                ArenaYariGenislik = Harita.YariGenislik;
                ArenaYariDerinlik = Harita.YariDerinlik;
                EngelleriAyarla(Harita.Engeller);
            }
            OyuncuKonum = Harita != null ? Harita.Baslangic : new SimVektor2(0f, -2.2f);
            PetKonum = OyuncuKonum;
            PetDolaniyor = false;
            _petBekleme = 0f;
            if (Engeller.Count >= IzgaraEsigi) _izgara.Kur(ArenaYariGenislik, ArenaYariDerinlik, Engeller);
            if (Engeller.Count > 0) _akis.Kur(ArenaYariGenislik, ArenaYariDerinlik, Engeller, Harita != null ? Harita.AkisPenceresi : 0f, IzgaraVar ? _izgara : null);
            OyuncuHiz = SimVektor2.Sifir;
            OyuncuYon = SimVektor2.Ileri;
            _bonus = DereceliMod ? default : Bonus;
            AktifBolum = DereceliMod || Bolum == null ? Bolumler.Ilk : Bolum;
            Odul = default;
            OyuncuMaxCan = Sabitler.OyuncuCan + _bonus.EkCan;
            OyuncuCan = OyuncuMaxCan;
            HasarKorumaKalan = 0f;

            DalgaNo = 1;
            Seviye = 1;
            Xp = 0;
            SonrakiSeviyeXp = 6;
            KazanilanPolen = 0;
            OldurulenSayisi = 0;

            PirpirAktif = false;
            SaldiriHizCarpani = 1f;
            YayBicagiAktif = false;
            CifteIgneAktif = false;
            PetHasarCarpani = 1f;

            EvrimSifirla();
            NisanZekasiSifirla();
            FenerSifirla();
            KontrolSifirla();
            SinifSifirla();
            NisanciSifirla();
            KuleSifirla();
            ElementSifirla();
            KoruyucuSifirla();
            DonenFenerSifirla();
            AtesSifirla();
            SabitKartId = null;
            _kurtarmaKartId = null;
            CekicYaySayaci = 0;
            Duraklatildi = false;
            _cekicBekliyor = false;
            _cekicKalan = 0f;
            _cekicHedefId = 0;
            _cekicHedefKonum = SimVektor2.Sifir;
            _cekicMenzil = CekicMenzili;
            _atesSoguma = 0f;
            _petSoguma = 0.6f;
            _kartTeklifSayisi = 0;
            _sonrakiDusmanId = 1;
            _sonrakiKristalId = 1;
            _rng = 2463534242u;
            _kartRng = 88675123u;
            KalanYenileme = Sabitler.KosuYenilemeHakki;
            _petSaldiriSayaci = 0;
            _secimSirasi.Clear();

            Dusmanlar.Clear();
            Kristaller.Clear();
            SunulanKartlar.Clear();
            _secilenKartlar.Clear();

            if (YanSilahSecimiAktif)
            {
                string kok = YanSilahlar.KokKart(BaslangicYanSilahi.Value);
                _secilenKartlar.Add(kok);
                _secimSirasi.Add(kok);
                KartEtkisiUygula(kok);
            }

            KaynaklariKur();
            KasalariKur();
            JeneratorleriKur();
            _yakinHamleAraligi = 0f;
            _nisanYon = SimVektor2.Ileri;
            _nisanKalan = 0f;
            OdulAlindi = false;
            OdulKonum = EngellerdenCikar(Harita != null ? Harita.Odul : new SimVektor2(Sabitler.OdulX, Sabitler.OdulY), Sabitler.OyuncuYaricap);
            SektorAkisiniSifirla();
            AltinSifirla();
            ZincirSifirla();
            GizlenmeSifirla();
            CevreSifirla();
            GerilimSifirla();
        }

        public void KartSec(string kartId)
        {
            if (Durum != SavasDurumu.KartSecimi || !YasalMi(kartId)) return;

            _secilenKartlar.Add(kartId);
            _secimSirasi.Add(kartId);
            if (Imza == "MP") IkizDarbeAktif = true;
            if (Imza == "EZ") SimsekKulesiAktif = true;
            if (Imza == "FA") KorHalkasiAktif = true;
            KartEtkisiUygula(kartId);

            SunulanKartlar.Clear();
            Durum = SavasDurumu.DevamEdiyor;
        }

        private void KartEtkisiUygula(string kartId)
        {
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
                    break;
                case "M1":
                    YayBicagiAktif = true;
                    break;
                case "N2":
                    CifteIgneAktif = true;
                    break;
                case "K2":
                    _kalkanSoguma = 0f;
                    break;
                case "K5":
                    _ugultuSoguma = 0f;
                    break;
                case "F1":
                    DonenFenerAktif = true;
                    DonenFenerAnlikYaricap = FenerTemelYaricap;
                    break;
            }
            // Her Mühendis kartında kule hemen yeniden kurulur; Yakın dövüş kartında yay hemen savrulur.
            if (kartId[0] == 'E') _kuleYenileme = 0f;
            if (kartId[0] == 'M') _yaySoguma = 0f;
            if (kartId[0] == 'F') DonenFenerKartUygulandi();
            if (kartId[0] == 'A') AtesKartUygulandi();
        }

        public bool KartSecildiMi(string kartId) => _secilenKartlar.Contains(kartId);

        public int DalSeviyesi(string dal)
        {
            int adet = 0;
            for (int i = 0; i < _secimSirasi.Count; i++)
            {
                if (_secimSirasi[i].StartsWith(dal, StringComparison.Ordinal)) adet++;
            }
            return adet;
        }

        private static KartVerisi? KartBul(string kartId)
        {
            for (int i = 0; i < TumKartlar.Length; i++)
            {
                if (TumKartlar[i].Id == kartId) return TumKartlar[i];
            }
            return null;
        }

        private bool YasalMi(string kartId)
        {
            KartVerisi? k = KartBul(kartId);
            if (k == null || _secilenKartlar.Contains(kartId)) return false;
            if (YanSilahSecimiAktif && YanSilahlar.YanSilahDaliMi(k.Value.Dal) && k.Value.Dal != YanSilahlar.Dal(BaslangicYanSilahi.Value))
                return false;
            if (!YanSilahSecimiAktif && Harita != null && !Harita.YanSilahSecimi && (k.Value.Dal == "F" || k.Value.Dal == "A"))
                return false;
            return k.Value.Gerekli == null || _secilenKartlar.Contains(k.Value.Gerekli);
        }

        private bool SunulmayanYasalKartVar()
        {
            for (int i = 0; i < TumKartlar.Length; i++)
            {
                string id = TumKartlar[i].Id;
                if (!YasalMi(id)) continue;
                bool ekranda = false;
                for (int j = 0; j < SunulanKartlar.Count; j++)
                {
                    if (SunulanKartlar[j].Id == id) { ekranda = true; break; }
                }
                if (!ekranda) return true;
            }
            return false;
        }

        private bool YasalKartVar()
        {
            for (int i = 0; i < TumKartlar.Length; i++)
            {
                if (YasalMi(TumKartlar[i].Id)) return true;
            }
            return false;
        }

        private void TeklifeEkle(string kartId)
        {
            if (SunulanKartlar.Count >= 3 || !YasalMi(kartId)) return;
            for (int i = 0; i < SunulanKartlar.Count; i++)
            {
                if (SunulanKartlar[i].Id == kartId) return;
            }
            SunulanKartlar.Add(KartBul(kartId).Value);
        }

        public void ZorlaKartTeklifiAc()
        {
            if (!YasalKartVar()) return;
            KartTeklifiHazirla();
            Durum = SavasDurumu.KartSecimi;
        }

        public void Adim(float dt, HareketNiyeti niyet, List<DalgaOlayi> olaylar = null)
        {
            if (Durum != SavasDurumu.DevamEdiyor || Duraklatildi || dt <= 0f) return;
            if (dt > 0.05f) dt = 0.05f;
            if (_gecis != DalgaGecisi.Yok) GecisiUygula(olaylar);

            if (HasarKorumaKalan > 0f) HasarKorumaKalan = Math.Max(0f, HasarKorumaKalan - dt);
            if (_atesSoguma > 0f) _atesSoguma = Math.Max(0f, _atesSoguma - dt);
            if (_petSoguma > 0f) _petSoguma = Math.Max(0f, _petSoguma - dt);
            if (_yaySoguma > 0f) _yaySoguma = Math.Max(0f, _yaySoguma - dt);
            if (_igneSadakat > 0f) _igneSadakat -= dt;
            if (_nisanKalan > 0f) _nisanKalan = Math.Max(0f, _nisanKalan - dt);
            if (_yakinHamleAraligi > 0f) _yakinHamleAraligi -= dt;
            ZincirIlerlet(dt, olaylar);
            AltinDogusu(olaylar);

            if (KeskinHareket) KeskinHizAyarla(dt, niyet);
            else if (niyet.Buyukluk > 0f && niyet.Yon.UzunlukKare > 1e-6f)
            {
                SimVektor2 y = niyet.Yon.Normalize();
                OyuncuHiz = y * (Sabitler.OyuncuHiz * niyet.Buyukluk);
                OyuncuYon = y;
            }
            else
            {
                OyuncuHiz = SimVektor2.Sifir;
            }

            bool ucuyor = UcusIlerlet(dt, olaylar);
            bool hucum = !ucuyor && HucumSuruyor;
            SimVektor2 varis = ucuyor ? OyuncuKonum : OyuncuKonum + OyuncuHiz * dt;
            if (hucum)
            {
                varis = HucumAdimi(dt);
                OyuncuHiz = FenerYon * Skiller.HucumHizi;
            }

            float sx = ArenaYariGenislik - Sabitler.OyuncuYaricap;
            float sy = ArenaYariDerinlik - Sabitler.OyuncuYaricap;
            OyuncuKonum = SimVektor2.Kisitla(varis, -sx, sx, -sy, sy);
            // Mantarın yayı kayanın üstünden geçer; iniş noktası boştur.
            if (!ucuyor) OyuncuKonum = EngellerdenCikar(OyuncuKonum, Sabitler.OyuncuYaricap);
            SimVektor2 govdeden = OyuncuKonum - JeneratorKonum;
            float govdeMesafe = govdeden.Uzunluk;
            float govdeSinir = Sabitler.JeneratorGovdeYaricap + Sabitler.OyuncuYaricap;
            if (govdeMesafe > 1e-4f && govdeMesafe < govdeSinir) OyuncuKonum = JeneratorKonum + govdeden * (govdeSinir / govdeMesafe);
            float kuzeySinir = Sabitler.BolgeSinirY - Sabitler.OyuncuYaricap;
            if (!BolgeAcik && OyuncuKonum.Y > kuzeySinir) OyuncuKonum = new SimVektor2(OyuncuKonum.X, kuzeySinir);

            // Hücumda fener kilitlidir. Yoldakiler değme hasarı vermeden önce sersemler.
            if (hucum) HucumVuruslari(olaylar);
            else FenerIlerlet(dt);
            OncelikIlerlet(dt);
            GizlenmeIlerlet(dt, olaylar);
            if (Engeller.Count > 0) _akis.Guncelle(Gizli ? SonGorulen : OyuncuKonum);

            int canliSayisi = 0;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta) continue;
                canliSayisi++;

                d.AdimFazi += dt;
                if (d.SaldiriSoguma > 0f) d.SaldiriSoguma -= dt;
                if (d.ZirhKirikKalan > 0f) d.ZirhKirikKalan -= dt;
                if (d.UcusKalan > 0f)
                {
                    DusmanUcur(d, dt, olaylar);
                    continue;
                }

                // Çizilen hat ile koşulan hat aynı kalsın: hamle boyunca itilmez.
                if (d.HucumHazirligi || d.HalkaAsamasi != HalkaAsamasi.Yok || d.KokKalan > 0f) d.ItmeKalan = 0f;
                bool itiliyor = d.ItmeKalan > 0f;
                if (itiliyor)
                {
                    float sure = Math.Min(dt, d.ItmeKalan);
                    d.ItmeKalan -= dt;
                    d.Konum += d.ItmeHizi * sure;
                    d.Konum = YereOturt(d, d.Konum);
                }

                if (d.Tur == DusmanTuru.AltinBocek)
                {
                    AltinIlerlet(d, dt, itiliyor, olaylar);
                    continue;
                }
                if (d.Tur == DusmanTuru.GeceAvcisi)
                {
                    AvciIlerlet(d, dt, itiliyor, olaylar);
                    continue;
                }
                if (d.Tur == DusmanTuru.KaranlikGuve)
                {
                    GuveIlerlet(d, dt, itiliyor, olaylar);
                    continue;
                }
                if (d.Hucumda)
                {
                    HucumIlerlet(d, dt, olaylar);
                    continue;
                }
                if (d.HalkaAsamasi != HalkaAsamasi.Yok)
                {
                    HalkaIlerlet(d, dt, olaylar);
                    continue;
                }
                if (d.SersemKalan > 0f)
                {
                    d.SersemKalan -= dt;
                    continue;
                }
                if (d.ToparlanmaKalan > 0f)
                {
                    // Hücum sonrası açık sırt: boss durur, vurulabilir.
                    d.ToparlanmaKalan -= dt;
                    continue;
                }

                SimVektor2 fark = OyuncuKonum - d.Konum;
                float mesafe = fark.Uzunluk;
                SimVektor2 yon = mesafe > 1e-4f ? fark / mesafe : SimVektor2.Ileri;

                if (d.KokKalan > 0f)
                {
                    d.KokKalan -= dt;
                    if (d.Tur != DusmanTuru.Dikenli && mesafe < Sabitler.OyuncuYaricap + d.Yaricap) DusmanVurdu(d, d.TemasHasari, d.Konum, olaylar);
                    continue;
                }

                if (AkinIlerlet(d, dt, mesafe, itiliyor)) continue;
                if (AlgiIlerlet(d, dt, mesafe, itiliyor, olaylar)) continue;
                if (IsiktanItil(d, dt)) continue;
                if (OzelDusmanIlerlet(d, dt, yon, mesafe, itiliyor, olaylar)) continue;
                if (AkilliSuru && YakinHamleIlerlet(d, dt, yon, mesafe, itiliyor, olaylar)) continue;

                if (d.SaldiriHazirliyor)
                {
                    d.UyariKalan -= dt;
                    if (d.UyariKalan <= 0f && d.HucumHazirligi)
                    {
                        HucumBaslat(d, olaylar);
                    }
                    else if (d.UyariKalan <= 0f)
                    {
                        d.SaldiriHazirliyor = false;
                        d.SaldiriSoguma = Sabitler.BossDarbeSoguma;
                        olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossDarbeIndi, d.Id, d.Konum, d.HedefNokta, d.TemasHasari * 2, true));

                        if (SimVektor2.Mesafe(OyuncuKonum, d.HedefNokta) <= Sabitler.BossDarbeYaricap)
                        {
                            DusmanVurdu(d, d.TemasHasari * 2, d.Konum, olaylar);
                        }
                    }
                    continue;
                }

                if (d.Tur == DusmanTuru.Tokmak && d.SaldiriSoguma <= 0f && mesafe > Sabitler.BossHucumMinMesafe && mesafe <= Sabitler.BossHucumMaxMesafe)
                {
                    if (HucumHazirla(d, yon, olaylar)) continue;
                }

                if (d.Tur == DusmanTuru.Kosucu && d.SaldiriSoguma <= 0f && !itiliyor && mesafe <= Sabitler.KosucuHamleMenzil &&
                    NoktaTehlikesiUygun(d, KosucuUyariSuresi) && KosucuSirasiUygun(d) && TehditSirasiUygun(d) && HatAcik(d.Konum, OyuncuKonum, d.Yaricap) && HucumHazirla(d, yon, olaylar))
                {
                    continue;
                }

                if (d.Tur == DusmanTuru.Tokmak && CiftHalkaVar && d.SaldiriSoguma <= 0f)
                {
                    if (mesafe <= Sabitler.HalkaIcYaricap)
                    {
                        IcHalkaHazirla(d, yon, olaylar);
                        continue;
                    }
                }
                else if (d.Tur == DusmanTuru.Tokmak && d.SaldiriSoguma <= 0f && mesafe < 5.2f)
                {
                    d.SaldiriHazirliyor = true;
                    d.UyariSuresi = Math.Max(MinUyariSuresi, Sabitler.BossDarbeUyari);
                    d.UyariKalan = d.UyariSuresi;
                    d.HedefNokta = OyuncuKonum;
                    d.BakinisYon = yon;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.BossUyariBasladi, d.Id, d.Konum, d.HedefNokta, (int)(d.UyariSuresi * 1000f)));
                    continue;
                }

                SimVektor2 gidis = GidisYonu(d, yon, mesafe);
                // Kabuk ağır döner: çevresinde dolaşan oyuncu veya Pırpır sırtını yakalar.
                d.BakinisYon = d.Tur == DusmanTuru.Kabuk ? YoneDon(d.BakinisYon, gidis, Sabitler.KabukDonusDerece * dt) : gidis;
                if (TurRitmi && d.Tur == DusmanTuru.Kosucu && mesafe < Sabitler.KosucuTutma + 1.5f) d.BakinisYon = yon;
                if (itiliyor) continue;
                if (d.Hiz > 0f) d.Konum = EngellerdenCikar(d.Konum + (gidis * (d.Hiz * YavaslatmaCarpani(d) * RitimCarpani(d)) + Ayrilma(d)) * dt, d.Yaricap);

                if (mesafe < Sabitler.OyuncuYaricap + d.Yaricap && TemasHasariVar(d))
                {
                    DusmanVurdu(d, d.TemasHasari, d.Konum, olaylar);
                }
            }

            AsitIlerlet(dt, olaylar);
            CevreIlerlet(dt, olaylar);

            // Yenilgi kesindir: aynı adımda saldırı, XP veya dalga ilerlemesi onu ezemez.
            if (Durum != SavasDurumu.DevamEdiyor) return;

            SkilIlerlet(dt, olaylar);
            SinifIlerlet(dt, olaylar);
            KasalariIlerlet(dt, olaylar);
            PetIlerlet(dt);
            KoruyucuIlerlet(dt, olaylar);
            ElementIlerlet(dt, olaylar);
            AtesIlerlet(dt, olaylar);
            KuleIlerlet(dt, olaylar);

            YankiIlerlet(dt, olaylar);

            if (_cekicBekliyor && (canliSayisi > 0 || _cekicHedefId == 0))
            {
                _cekicKalan -= dt;
                if (_cekicKalan <= 0.0001f)
                {
                    _cekicBekliyor = false;
                    SimVektor2 guncelHedefKonum = _cekicHedefKonum;
                    int hedefId = _cekicHedefId;
                    int isabetSayisi = 0;
                    // Yay hedefin güncel konumuna döner; yalnız yay içindekiler vurulur.
                    for (int i = 0; i < Dusmanlar.Count; i++)
                    {
                        if (Dusmanlar[i].Id == _cekicHedefId) guncelHedefKonum = Dusmanlar[i].Konum;
                    }
                    // Sürü 180 ms içinde yer değiştirir: yay temas anındaki en kalabalık yöne iner.
                    if (hedefId != 0 && KalabalikYonu(_cekicMenzil, Sabitler.CekicYayDerece, Sabitler.CekicYakinTemas, out SimVektor2 kalabalik, out DusmanVarligi temsil))
                    {
                        hedefId = temsil.Id;
                        guncelHedefKonum = OyuncuKonum + kalabalik * SimVektor2.Mesafe(OyuncuKonum, temsil.Konum);
                    }
                    NisanAl(guncelHedefKonum);
                    float yayEsik = (float)Math.Cos(Sabitler.CekicYayDerece * 0.5f * Math.PI / 180.0);
                    bool kiran = SinifPasifi && CekicYaySayaci % Sabitler.KiranHerKac == 0;
                    AnaDonguBaslat();
                    _pusuVurus = _cekicPusu;
                    if (kiran) isabetSayisi = KiranSavur(olaylar);
                    for (int i = 0; i < Dusmanlar.Count && !kiran; i++)
                    {
                        DusmanVarligi d = Dusmanlar[i];
                        if (!d.Hayatta || d.Gomulu || !Aydinlik(d)) continue;
                        SimVektor2 ara = d.Konum - OyuncuKonum;
                        float uzaklik = ara.Uzunluk;
                        if (uzaklik <= _cekicMenzil &&
                            (uzaklik <= Sabitler.CekicYakinTemas || SimVektor2.Nokta(ara / uzaklik, _nisanYon) >= yayEsik))
                        {
                            isabetSayisi++;
                            AnaIsabet(d, CekicHasari, OyuncuKonum, true, olaylar, Sabitler.CekicItme);
                        }
                    }
                    _pusuVurus = _cekicPusu = false;
                    YaydakiKasalariAtesle(kiran ? KiranMenzili : _cekicMenzil, _nisanYon, kiran ? -2f : yayEsik, !kiran, olaylar);
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CekicSavruldu, hedefId, OyuncuKonum, guncelHedefKonum, isabetSayisi, kiran));
                    if (kiran) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KiranSavurma, hedefId, OyuncuKonum, guncelHedefKonum, isabetSayisi, true));
                }
            }
            else if (_cekicBekliyor)
            {
                _cekicBekliyor = false;
            }

            if (_atesSoguma <= 0f && !_cekicBekliyor && !SaldiriKapali && !Gizli)
            {
                _pusuVurus = PusuKalan > 0f;
                if (_pusuVurus) _pusuVurulan.Clear();
                AnaSaldiri(olaylar);
                // Soğuma başladıysa saldırı gerçekten çıktı: pencere harcandı.
                if (_pusuVurus && _atesSoguma > 0f) PusuHarca();
                _pusuVurus = false;
            }

            if (PetSaldirabilir && !Gizli && _petSoguma <= 0f && PetHazir)
            {
                PatlayanKasa kasa = KasaHedefi(PetMenzil);
                DusmanVarligi hedef = kasa == null ? PetHedefi() : null;
                if (kasa != null)
                {
                    _petSoguma = KartSecildiMi("P4") ? 1.0f / 1.2f : 1.0f;
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.PetAtesEdildi, 0, OyuncuKonum, kasa.Konum, 0));
                    KasaAtesle(kasa, olaylar);
                }
                else if (hedef != null)
                {
                    _petSoguma = KartSecildiMi("P4") ? 1.0f / 1.2f : 1.0f;
                    _petSaldiriSayaci++;
                    int dmg = (int)Math.Round(14f * PetHasarCarpani);
                    SimVektor2 petKaynak = PetVurusKaynagi(hedef);
                    olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.PetAtesEdildi, hedef.Id, petKaynak, hedef.Konum, dmg));
                    DusmanaHasarVer(hedef, dmg, petKaynak, false, olaylar);

                    DusmanVarligi ikinci = null;
                    if (KartSecildiMi("P2") && _petSaldiriSayaci % 3 == 0)
                    {
                        ikinci = EnYakinDusman(PetMenzil, hedef);
                        if (ikinci != null)
                        {
                            int ikinciHasar = (int)Math.Round(dmg * 0.75f);
                            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.PetAtesEdildi, ikinci.Id, hedef.Konum, ikinci.Konum, ikinciHasar));
                            DusmanaHasarVer(ikinci, ikinciHasar, hedef.Konum, false, olaylar);
                        }
                    }
                    YavruVur(hedef, ikinci, dmg, olaylar);
                }
            }

            if (!Gizli) YayBicagiIlerlet(canliSayisi, olaylar);
            if (!Gizli) DonenFenerIlerlet(dt, olaylar);

            // Seviye atlandıysa sahne kart seçiminde durur; dalga ilerlemesi seçimden sonraya kalır.
            OdulKontrol(olaylar);
            if (SandikIlerlet(dt, olaylar)) return;
            if (XpKristalleriniTopla(dt, olaylar)) return;
            if (JeneratorIlerlet(dt, olaylar)) return;

            SeferIlerlet(dt, olaylar);
            DogusIlerlet(dt, olaylar);
            YalnizUyuyanlariUyandir(dt, olaylar);
            if (SektorAkisiVar)
            {
                SektorDalgaSonu(olaylar);
                return;
            }
            if (BekleyenDusmanSayisi + CanliDusmanSayisi() == 0)
            {
                if (DalgaNo >= ToplamDalga)
                {
                    ZaferIlan(olaylar);
                }
                else
                {
                    DalgaNo++;
                    DalgaDogur(DalgaNo, olaylar);
                }
            }
        }

        private void AnaSaldiri(List<DalgaOlayi> olaylar)
        {
            float menzil = SilahMenzili;
            PatlayanKasa kasa = KasaHedefi(menzil);
            if (kasa != null && Aydinlik(kasa))
            {
                NisanAl(kasa.Konum);
                if (MenzilliSilah)
                {
                    bool tohum = Silah == SilahTuru.TohumYayi;
                    _atesSoguma = (tohum ? TohumPeriyodu : IgnePeriyodu) / SaldiriTemposu;
                    olaylar?.Add(new DalgaOlayi(tohum ? DalgaOlayTuru.TohumOkuAtildi : DalgaOlayTuru.AtesEdildi,
                        0, OyuncuKonum, kasa.Konum, tohum ? 0 : IgneHasari));
                    KasaAtesle(kasa, olaylar);
                }
                else if (Silah == SilahTuru.TohumAsasi)
                {
                    KureFirlat(null, kasa, kasa.Konum, olaylar);
                }
                else if (Silah == SilahTuru.IsikEldiveni)
                {
                    YumrukBaslat(0, kasa.Konum, olaylar);
                    KasaAtesle(kasa, olaylar);
                }
                else
                {
                    CekicHazirla(0, kasa.Konum, menzil, olaylar);
                }
                return;
            }

            if (Silah == SilahTuru.IgneTufegi) IgneTufegiAtisi(menzil, olaylar);
            else if (Silah == SilahTuru.TohumYayi) TohumAtisi(menzil, olaylar);
            else if (Silah == SilahTuru.TohumAsasi) AsaAtisi(menzil, olaylar);
            else if (Silah == SilahTuru.IsikEldiveni) YumrukAtisi(menzil, olaylar);
            else if (KalabalikYonu(menzil, Sabitler.CekicYayDerece, Sabitler.CekicYakinTemas, out SimVektor2 yayYonu, out DusmanVarligi hedef))
            {
                SimVektor2 nisan = OyuncuKonum + yayYonu * SimVektor2.Mesafe(OyuncuKonum, hedef.Konum);
                NisanAl(nisan);
                // İğne en yakına gider; çekicin yayı kalabalığa bakar.
                IgneDongusu(olaylar);
                CekicHazirla(hedef.Id, nisan, menzil, olaylar);
            }
        }

        private void CekicHazirla(int hedefId, SimVektor2 nisan, float menzil, List<DalgaOlayi> olaylar)
        {
            _atesSoguma = CekicPeriyodu / SaldiriTemposu;
            CekicYaySayaci++;
            _cekicBekliyor = true;
            _cekicKalan = CekicTemasGecikmesiSn;
            _cekicHedefId = hedefId;
            _cekicHedefKonum = nisan;
            _cekicMenzil = menzil;
            _cekicPusu = _pusuVurus;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.CekicHazirlandi, hedefId, OyuncuKonum, nisan, CekicYaySayaci, SinifPasifi && CekicYaySayaci % Sabitler.KiranHerKac == 0));
        }

        private void ZaferIlan(List<DalgaOlayi> olaylar)
        {
            KazanilanPolen = ZaferPolenOdulu;
            Durum = SavasDurumu.Zafer;
            OduluHesapla(ToplamDalga, KazanilanPolen);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.ZaferKazanildi, 0, OyuncuKonum, OyuncuKonum, KazanilanPolen));
        }

        // Hat, gövdenin duvara veya engele değeceği yerde biter; çizilen hat = vurulan hat.
        private bool HucumHazirla(DusmanVarligi d, SimVektor2 yon, List<DalgaOlayi> olaylar)
        {
            bool bossMu = d.Tur == DusmanTuru.Tokmak;
            float boy = HatBoyu(d.Konum, yon, d.Yaricap, bossMu ? Sabitler.BossHucumUzunluk : Sabitler.KosucuHamleUzunluk, out bool carpar);
            if (boy < EnKisaHucum) return false;

            d.SaldiriHazirliyor = true;
            d.HucumHazirligi = true;
            d.HucumCarpacak = carpar;
            d.UyariSuresi = bossMu ? Math.Max(MinUyariSuresi, Sabitler.BossHucumUyari) : KosucuUyariSuresi;
            d.UyariKalan = d.UyariSuresi;
            d.HucumBaslangic = d.Konum;
            d.HedefNokta = d.Konum + yon * boy;
            d.BakinisYon = yon;
            d.ItmeKalan = 0f;
            olaylar?.Add(new DalgaOlayi(bossMu ? DalgaOlayTuru.BossUyariBasladi : DalgaOlayTuru.KosucuUyariBasladi,
                d.Id, d.HucumBaslangic, d.HedefNokta, (int)(d.UyariSuresi * 1000f), true));
            return true;
        }

        private const float EnKisaHucum = 1.5f;

        private float HatBoyu(SimVektor2 bas, SimVektor2 yon, float yaricap, float enUzun, out bool carpar)
        {
            const float Adimlik = 0.1f;
            float sx = ArenaYariGenislik - yaricap, sy = ArenaYariDerinlik - yaricap;
            carpar = true;
            for (float t = Adimlik; t <= enUzun; t += Adimlik)
            {
                SimVektor2 p = bas + yon * t;
                if (Math.Abs(p.X) > sx || Math.Abs(p.Y) > sy) return t - Adimlik;
                if (EngelYakin(p, yaricap)) return t - Adimlik;
            }
            carpar = false;
            return enUzun;
        }

        private bool EngelYakin(SimVektor2 p, float pay)
        {
            if (IzgaraVar)
            {
                int[] aday = _izgara.Yakin(p, pay, out int adet);
                for (int i = 0; i < adet; i++) if (Engeller[aday[i]].Uzaklik(p) < pay) return true;
                return false;
            }
            for (int i = 0; i < Engeller.Count; i++) if (Engeller[i].Uzaklik(p) < pay) return true;
            return false;
        }

        private bool HatAcik(SimVektor2 a, SimVektor2 b, float yaricap)
        {
            if (IzgaraVar)
            {
                int[] aday = _izgara.HatUstu(a, b, yaricap, out int adet);
                for (int i = 0; i < adet; i++) if (HattiKeser(Engeller[aday[i]], a, b, yaricap)) return false;
                return true;
            }
            for (int i = 0; i < Engeller.Count; i++) if (HattiKeser(Engeller[i], a, b, yaricap)) return false;
            return true;
        }

        private static bool HattiKeser(ArenaEngeli e, SimVektor2 a, SimVektor2 b, float yaricap)
        {
            if (!e.KutuMu) return ParcayaMesafe(e.Merkez, a, b) < e.YariGenislik + yaricap;
            // Şişirilmiş kutuya karşı dilim testi.
            float t0 = 0f, t1 = 1f;
            return Dilim(a.X, b.X - a.X, e.Merkez.X, e.YariGenislik + yaricap, ref t0, ref t1) &&
                   Dilim(a.Y, b.Y - a.Y, e.Merkez.Y, e.YariDerinlik + yaricap, ref t0, ref t1);
        }

        private static bool Dilim(float bas, float fark, float merkez, float yari, ref float t0, ref float t1)
        {
            if (Math.Abs(fark) < 1e-6f) return Math.Abs(bas - merkez) < yari;
            float a = (merkez - yari - bas) / fark, b = (merkez + yari - bas) / fark;
            t0 = Math.Max(t0, Math.Min(a, b));
            t1 = Math.Min(t1, Math.Max(a, b));
            return t0 < t1;
        }

        // Görüş açıksa doğrudan oyuncuya, değilse engellerin çevresinden dolanan akışa göre.
        private SimVektor2 GidisYonu(DusmanVarligi d, SimVektor2 yon, float mesafe)
        {
            if (Engeller.Count == 0 || HatAcik(d.Konum, OyuncuKonum, d.Yaricap)) return AkilliSuru ? KusatmaYonu(d, yon, mesafe) : yon;
            return AkisYonu(d.Konum, out SimVektor2 akis) ? akis : yon;
        }

        // Sürü tek noktaya yığılmaz; yayla toplanabilecek kadar sıkı kalır.
        private SimVektor2 Ayrilma(DusmanVarligi d)
        {
            if (d.Tur == DusmanTuru.Tokmak) return SimVektor2.Sifir;
            SimVektor2 toplam = SimVektor2.Sifir;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi o = Dusmanlar[i];
                if (o == d || !o.Hayatta || o.Hucumda || o.Gomulu || o.Tur == DusmanTuru.AltinBocek || Ucan(o)) continue;
                SimVektor2 ara = d.Konum - o.Konum;
                float sinir = (d.Yaricap + o.Yaricap) * 0.9f;
                float m = ara.Uzunluk;
                if (m >= sinir) continue;
                if (m > 1e-3f) toplam += ara * ((sinir - m) / (sinir * m));
                else toplam += new SimVektor2(d.Id < o.Id ? 1f : -1f, 0f);
            }
            float boy = toplam.Uzunluk;
            return boy > 1f ? toplam * (AyrilmaHizi / boy) : toplam * AyrilmaHizi;
        }

        private const float AyrilmaHizi = 1.6f;

        private static SimVektor2 YoneDon(SimVektor2 simdi, SimVektor2 hedef, float enCokDerece)
        {
            double a = Math.Atan2(simdi.Y, simdi.X);
            double fark = Math.Atan2(hedef.Y, hedef.X) - a;
            while (fark > Math.PI) fark -= Math.PI * 2.0;
            while (fark < -Math.PI) fark += Math.PI * 2.0;
            double sinir = enCokDerece * Math.PI / 180.0;
            a += Math.Max(-sinir, Math.Min(sinir, fark));
            return new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a));
        }

        private void HucumBaslat(DusmanVarligi d, List<DalgaOlayi> olaylar)
        {
            bool bossMu = d.Tur == DusmanTuru.Tokmak;
            d.SaldiriHazirliyor = false;
            d.HucumHazirligi = false;
            d.Hucumda = true;
            d.HucumVurdu = false;
            d.HucumGecen = 0f;
            d.HucumSuresi = Math.Max(0.05f, SimVektor2.Mesafe(d.HucumBaslangic, d.HedefNokta) / (bossMu ? Sabitler.BossHucumHizi : TurRitmi ? Sabitler.KosucuRitimHamleHizi : Sabitler.KosucuHamleHizi));
            d.Konum = d.HucumBaslangic;
            d.ItmeKalan = 0f;
            olaylar?.Add(new DalgaOlayi(bossMu ? DalgaOlayTuru.BossHucumBasladi : DalgaOlayTuru.KosucuHamleBasladi,
                d.Id, d.HucumBaslangic, d.HedefNokta, bossMu ? Sabitler.BossHucumHasar : Sabitler.KosucuHasar, true));
        }

        private void HucumIlerlet(DusmanVarligi d, float dt, List<DalgaOlayi> olaylar)
        {
            if (d.YakinHamle) { YakinHamleKos(d, dt, olaylar); return; }
            d.ItmeKalan = 0f;
            d.HucumGecen += dt;
            float t = Math.Min(1f, d.HucumGecen / d.HucumSuresi);
            SimVektor2 onceki = d.Konum;
            d.Konum = d.HucumBaslangic + (d.HedefNokta - d.HucumBaslangic) * t;

            bool bossMu = d.Tur == DusmanTuru.Tokmak;
            if (!d.HucumVurdu && ParcayaMesafe(OyuncuKonum, onceki, d.Konum) <= (bossMu ? Sabitler.BossHucumYariGenislik : Sabitler.KosucuHamleYariGenislik))
            {
                d.HucumVurdu = true;
                DusmanVurdu(d, bossMu ? Sabitler.BossHucumHasar : Sabitler.KosucuHasar, onceki, olaylar);
            }

            if (!bossMu)
            {
                // Koşucu isabette durur; ıskalayıp duvara veya engele çarparsa sersemler.
                if (t < 1f && !d.HucumVurdu) return;
                d.Hucumda = false;
                d.SaldiriSoguma = Sabitler.KosucuHamleSoguma;
                // Iskalayan Koşucu bu haritada boşta kalır: kaçan oyuncunun ceza penceresi.
                d.ToparlanmaKalan = TurRitmi && !d.HucumVurdu ? Sabitler.KosucuBosKalma : Sabitler.KosucuToparlanma;
                d.Konum = EngellerdenCikar(d.Konum, d.Yaricap);
                if (d.HucumVurdu || !d.HucumCarpacak) return;
                d.SersemKalan = Sabitler.KosucuSersem;
                d.ToparlanmaKalan = 0f;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KosucuSersemledi, d.Id, d.HucumBaslangic, d.Konum, (int)(Sabitler.KosucuSersem * 1000f)));
                return;
            }

            if (t < 1f) return;
            d.Hucumda = false;
            d.SaldiriSoguma = Sabitler.BossHucumSoguma;
            d.ToparlanmaKalan = Sabitler.BossToparlanma;
            d.Konum = EngellerdenCikar(d.Konum, d.Yaricap);
        }

        private static float ParcayaMesafe(SimVektor2 p, SimVektor2 a, SimVektor2 b)
        {
            SimVektor2 ab = b - a;
            float kare = ab.UzunlukKare;
            float t = kare > 1e-8f ? Math.Max(0f, Math.Min(1f, SimVektor2.Nokta(p - a, ab) / kare)) : 0f;
            return SimVektor2.Mesafe(p, a + ab * t);
        }

        private void NisanAl(SimVektor2 hedef)
        {
            SimVektor2 yon = (hedef - OyuncuKonum).Normalize();
            if (yon.UzunlukKare < 1e-6f) return;
            _nisanYon = yon;
            _nisanKalan = NisanTutmaSn;
            if (!BagimsizNisan) return;
            // Atış, gövde ve ışık tek eksendir: fener atış anında hedefe oturur, geriden gelmez.
            FenerYon = yon;
            _atisKilit = Sabitler.AtisKilidi;
        }

        /// <summary>Risk: alanda beklemek gerekir ve ilk temas takviye çağırır. Ödül: kuzey bölgesi, can ve kart.</summary>
        private bool JeneratorIlerlet(float dt, List<DalgaOlayi> olaylar)
        {
            if (SektorAkisiVar) return KusatmaIlerlet(dt, olaylar);
            if (JeneratorTamamlandi) return false;

            if (SimVektor2.Mesafe(OyuncuKonum, JeneratorKonum) > Sabitler.JeneratorYaricap)
            {
                JeneratorSarj = Math.Max(0f, JeneratorSarj - Sabitler.JeneratorBosalmaHizi * dt);
                return false;
            }

            if (!JeneratorUyandi)
            {
                JeneratorUyandi = true;
                TakviyeDogur(olaylar);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.JeneratorSarjBasladi, 0, OyuncuKonum, JeneratorKonum, 0));
            }

            JeneratorSarj += dt;
            if (JeneratorSarj < Sabitler.JeneratorSarjSuresi) return false;

            JeneratorSarj = Sabitler.JeneratorSarjSuresi;
            JeneratorTamamlandi = true;
            OyuncuCan = Math.Min(OyuncuMaxCan, OyuncuCan + Sabitler.JeneratorCanOdulu);
            SokDalgasi();
            bool kartVar = YasalKartVar();
            if (kartVar)
            {
                KartTeklifiHazirla();
                Durum = SavasDurumu.KartSecimi;
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.JeneratorTamamlandi, 0, OyuncuKonum, JeneratorKonum, Sabitler.JeneratorCanOdulu));
            return kartVar;
        }

        private void SokDalgasi()
        {
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || d.Hiz <= 0f) continue;
                SimVektor2 ara = d.Konum - JeneratorKonum;
                float mesafe = ara.Uzunluk;
                if (mesafe > Sabitler.SokYaricap) continue;
                SimVektor2 yon = mesafe > 1e-4f ? ara / mesafe : SimVektor2.Ileri;
                float itme = Sabitler.SokItme * (d.Tur == DusmanTuru.Tokmak ? Sabitler.BossItmeCarpani : 1f);
                d.ItmeKalan = 0f;
                d.Konum = EngellerdenCikar(d.Konum + yon * itme, d.Yaricap);
            }
        }

        private void OdulKontrol(List<DalgaOlayi> olaylar)
        {
            if (!Jeneratorler[0].Tamamlandi || OdulAlindi || SimVektor2.Mesafe(OyuncuKonum, OdulKonum) > Sabitler.OdulYaricap) return;
            OdulAlindi = true;
            for (int i = 0; i < Sabitler.OdulXp; i++)
            {
                double a = i * Math.PI * 2.0 / Sabitler.OdulXp;
                SimVektor2 yer = OdulKonum + new SimVektor2((float)Math.Cos(a), (float)Math.Sin(a)) * 1.4f;
                Kristaller.Add(new XpKristali { Id = _sonrakiKristalId++, Konum = yer, Deger = 1, Miknatisli = true });
            }
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.OdulAlindi, 0, OyuncuKonum, OdulKonum, Sabitler.OdulXp));
        }

        private bool XpKristalleriniTopla(float dt, List<DalgaOlayi> olaylar)
        {
            for (int i = 0; i < Kristaller.Count; i++)
            {
                XpKristali k = Kristaller[i];
                if (k.Toplandi) continue;
                float mesafe = SimVektor2.Mesafe(OyuncuKonum, k.Konum);
                if (mesafe < MiknatisMenzili) k.Miknatisli = true;
                if (k.Miknatisli && mesafe > 0.05f)
                {
                    SimVektor2 yon = (OyuncuKonum - k.Konum) / mesafe;
                    k.Konum += yon * Math.Min(mesafe, XpCekimHizi * dt);
                }
                if (mesafe >= XpToplamaYaricapi) continue;

                k.Toplandi = true;
                Xp += k.Deger;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.XpToplandı, k.Id, k.Konum, OyuncuKonum, k.Deger));
                if (KartiGarantiDalga) Xp = Math.Min(Xp, SonrakiSeviyeXp);
                if (Xp < SonrakiSeviyeXp || KartiGarantiDalga) continue;

                Xp -= SonrakiSeviyeXp;
                Seviye++;
                SonrakiSeviyeXp += 5;
                // Havuz tükendiyse boş panel açıp sahneyi kilitleme.
                if (!YasalKartVar()) continue;

                KartTeklifiHazirla();
                Durum = SavasDurumu.KartSecimi;
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.SeviyeAtlandi, Seviye, OyuncuKonum, OyuncuKonum, Seviye));
                return true;
            }
            return false;
        }

        private SimVektor2 EngellerdenCikar(SimVektor2 konum, float yaricap)
        {
            SimVektor2 p = konum;
            for (int iter = 0; iter < 2; iter++)
            {
                if (IzgaraVar) p = IzgaradanCikar(p, yaricap);
                else for (int i = 0; i < Engeller.Count; i++) p = EngeldenCikar(Engeller[i], p, yaricap);
                for (int i = 0; i < Kasalar.Count; i++)
                {
                    if (Kasalar[i].Durum != KasaDurumu.Patladi) p = DairedenCikar(p, Kasalar[i].Konum, Sabitler.KasaGovdeYaricap + yaricap);
                }
                p = SimVektor2.Kisitla(p, -ArenaYariGenislik + yaricap, ArenaYariGenislik - yaricap, -ArenaYariDerinlik + yaricap, ArenaYariDerinlik - yaricap);
            }
            return p;
        }

        // Engeller listedeki sırayla uygulanır; itilen nokta sorgulanan kareden uzaklaşırsa kalan sıra için yeniden sorulur.
        private SimVektor2 IzgaradanCikar(SimVektor2 p, float yaricap)
        {
            const float Pay = 1f;
            SimVektor2 merkez = p;
            int[] aday = _izgara.Yakin(p, yaricap + Pay, out int adet);
            for (int k = 0; k < adet; k++)
            {
                int i = aday[k];
                p = EngeldenCikar(Engeller[i], p, yaricap);
                if (Math.Abs(p.X - merkez.X) <= Pay && Math.Abs(p.Y - merkez.Y) <= Pay) continue;
                merkez = p;
                aday = _izgara.Yakin(p, yaricap + Pay, out adet);
                for (k = 0; k < adet && aday[k] <= i; k++) { }
                k--;
            }
            return p;
        }

        private static SimVektor2 EngeldenCikar(ArenaEngeli e, SimVektor2 p, float yaricap)
        {
            if (!e.KutuMu) return DairedenCikar(p, e.Merkez, e.YariGenislik + yaricap);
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
                if (enKisa == solMes) return new SimVektor2(minX - yaricap, p.Y);
                if (enKisa == sagMes) return new SimVektor2(maxX + yaricap, p.Y);
                if (enKisa == altMes) return new SimVektor2(p.X, minY - yaricap);
                return new SimVektor2(p.X, maxY + yaricap);
            }
            if (distKare >= yaricap * yaricap) return p;
            float dist = (float)Math.Sqrt(distKare);
            float itme = yaricap - dist;
            return new SimVektor2(p.X + (dx / dist) * itme, p.Y + (dy / dist) * itme);
        }

        private static SimVektor2 DairedenCikar(SimVektor2 p, SimVektor2 merkez, float minMesafe)
        {
            SimVektor2 ara = p - merkez;
            float kare = ara.UzunlukKare;
            if (kare >= minMesafe * minMesafe) return p;
            if (kare < 1e-10f) return new SimVektor2(merkez.X + minMesafe, merkez.Y);
            return merkez + ara * (minMesafe / (float)Math.Sqrt(kare));
        }

        /// <summary>Vuruş Kabuk'un zırhlı ön yayından mı geliyor?</summary>
        public bool KabukOnundenMi(DusmanVarligi d, SimVektor2 kaynak)
        {
            SimVektor2 yon = (kaynak - d.Konum).Normalize();
            return SimVektor2.Nokta(yon, d.BakinisYon) >= (float)Math.Cos(Sabitler.KabukOnYayDerece * 0.5f * Math.PI / 180.0);
        }

        private void DusmanaHasarVer(DusmanVarligi d, int hamHasar, SimVektor2 kaynak, bool kritik, List<DalgaOlayi> olaylar, float itme = -1f, bool zirhiDeler = false)
        {
            if (!d.Hayatta || d.Gomulu) return;
            // Ağır darbe gerilmiş böceğin kısa hamlesini bozar.
            if (d.YakinHamle && d.SaldiriHazirliyor && itme >= Sabitler.CekicItme) HamleyiBoz(d);
            SimVektor2 itmeYonu = (d.Konum - kaynak).Normalize();
            if (d.Hiz > 0f && itme != 0f && itmeYonu.UzunlukKare > 0.5f)
            {
                float mesafe = SekmeMesafesi(d, itme < 0f ? Sabitler.DigerItme : itme) * (d.Tur == DusmanTuru.Tokmak ? Sabitler.BossItmeCarpani : 1f);
                d.ItmeKalan = Sabitler.ItmeSuresi;
                d.ItmeHizi = itmeYonu * (mesafe / Sabitler.ItmeSuresi);
                // Kök Sopası, Kök Sarsıntısı, Işık Eldiveni ve fıçı: aside düşerse bonus doğar. Hafif sekmeler yalnız eldivende sayılır.
                if (itme >= Sabitler.CekicItme || Silah == SilahTuru.IsikEldiveni) d.AsitItmeKalan = Sabitler.ItmeSuresi + 0.1f;
            }
            bool zirh = d.Tur == DusmanTuru.Kabuk && !zirhiDeler && d.ZirhKirikKalan <= 0f && KabukOnundenMi(d, kaynak);
            int hasar = zirh ? (int)Math.Max(1, Math.Round(hamHasar * (1f - Sabitler.KabukOnAzaltim))) : hamHasar;
            if (zirh) olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.KabukZirhiTuttu, d.Id, kaynak, d.Konum, hamHasar - hasar));
            d.Can -= hasar;
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanVuruldu, d.Id, kaynak, d.Konum, hasar, kritik));

            if (d.Can > 0 && d.Algi != DusmanAlgisi.Takip)
            {
                if (d.Algi == DusmanAlgisi.Uyku) SuruyuUyandir(d, UyanmaNedeni.Hasar, olaylar);
                else if (!Gizli) d.Algi = DusmanAlgisi.Takip;
            }
            if (d.Can <= 0)
            {
                if (d.Tur == DusmanTuru.AltinBocek)
                {
                    AltinYakala(d, kaynak, olaylar);
                    return;
                }
                d.Can = 0;
                d.Hayatta = false;
                if (d.AnaId == 0) OldurulenSayisi++;
                KisIziBirak(d, olaylar);
                YanmaSicrat(d, olaylar);
                olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.DusmanOldu, d.Id, kaynak, d.Konum, d.XpDegeri, d.Tur == DusmanTuru.Tokmak));
                // Yakında ölen böceğin enerjisi uyanmış jeneratöre akar; dolum yine oyuncu alandayken biter.
                if (!SektorAkisiVar && JeneratorUyandi && !JeneratorTamamlandi &&
                    SimVektor2.Mesafe(d.Konum, JeneratorKonum) <= Sabitler.JeneratorYaricap * 2f)
                {
                    JeneratorSarj = Math.Min(Sabitler.JeneratorSarjSuresi, JeneratorSarj + Sabitler.JeneratorOlumEnerjisi);
                }
                if (d.XpDegeri > 0)
                {
                    // Kapalı bölgede ölenin küresi sınırın beri tarafına düşer; ulaşılamaz XP kalmaz.
                    SimVektor2 yer = d.Konum;
                    if (!BolgeAcik && yer.Y > Sabitler.BolgeSinirY - 0.5f) yer = new SimVektor2(yer.X, Sabitler.BolgeSinirY - 0.5f);
                    // Ağaçların üstünde düşenin küresi oyuncuya akar.
                    Kristaller.Add(new XpKristali { Id = _sonrakiKristalId++, Konum = yer, Deger = d.XpDegeri, Miknatisli = Ucan(d) });
                }
                if (d.Intikam) IntikamAl(d, kaynak, olaylar);
                ZincirOlumu(d, olaylar);
            }
        }

        private void OyuncuyaHasarVer(int hasar, SimVektor2 kaynak, List<DalgaOlayi> olaylar)
        {
            if (HasarKorumaKalan > 0f || UcusSuruyor || Durum != SavasDurumu.DevamEdiyor) return;
            HasarKorumaKalan = Sabitler.HasarKorumaSuresi;
            _hasarsiz = 0f;
            CalidanCik(CalidanCikis.Vuruldu, olaylar);
            hasar = KalkanSogur(hasar, kaynak, olaylar);
            if (hasar <= 0) return;
            OyuncuCan = Math.Max(0, OyuncuCan - hasar);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.OyuncuHasarAldi, 0, kaynak, OyuncuKonum, hasar));

            if (OyuncuCan <= 0) YenilgiIlan(olaylar);
        }

        private void YenilgiIlan(List<DalgaOlayi> olaylar)
        {
            Durum = SavasDurumu.Yenilgi;
            DevireniYaz();
            OduluHesapla(DalgaNo - 1, 0);
            olaylar?.Add(new DalgaOlayi(DalgaOlayTuru.YenilgiOldu, 0, OyuncuKonum, OyuncuKonum, 0));
        }

        private void OduluHesapla(int tamamlananDalga, int zaferPoleni)
        {
            KosuOdulu tam = KaliciKurallar.OdulHesapla(tamamlananDalga, OldurulenSayisi, Jeneratorler[0].Tamamlandi, zaferPoleni, _bonus.PolenArtisi, AktifBolum.OdulCarpani);
            // Jeneratörün üstünde yazan Polen neyse o ödenir: çarpan uygulanmaz.
            tam.Jenerator += JeneratorEkPoleni;
            tam.Altin = AltinPoleni;
            tam.Kesif = KesifPoleni;
            tam.Intikam = IntikamPoleni;
            Odul = tam.Kalan(_odenen);
            _odenen = tam.EnCok(_odenen);
        }

        private DusmanVarligi EnYakinDusman(float maxMenzil, DusmanVarligi haric = null, bool fenerli = false)
        {
            DusmanVarligi secilen = null;
            float enKisa = maxMenzil;
            for (int i = 0; i < Dusmanlar.Count; i++)
            {
                DusmanVarligi d = Dusmanlar[i];
                if (!d.Hayatta || d.Gomulu || d == haric || (fenerli ? !Aydinlik(d) : d.Algi == DusmanAlgisi.Uyku)) continue;
                float m = SimVektor2.Mesafe(OyuncuKonum, d.Konum);
                if (m <= enKisa)
                {
                    enKisa = m;
                    secilen = d;
                }
            }
            return secilen;
        }

        private float Rnd01()
        {
            _rng ^= _rng << 13;
            _rng ^= _rng >> 17;
            _rng ^= _rng << 5;
            return (_rng & 0xFFFF) / 65535f;
        }
    }
}

namespace Glowbite.Simulasyon
{
    public sealed class SavasSabitleri
    {
        public int OyuncuCan = 100;
        public float OyuncuHiz = 4.6f;
        public float HasarKorumaSuresi = 0.65f;
        /// <summary>kurallar.json player.magnet</summary>
        public float XpMiknatisMenzili = 2.8f;

        public string IgneKimlik = "needle";
        public int IgneHasar = 12;
        public float IgneMenzil = 6.0f;
        public float IgnePeriyot = 0.4f;

        public int BitCan = 12;
        public int BitTemasHasar = 6;
        public float BitHiz = 2.35f;

        public float HedefSadakatSuresi = 0.25f;

        public float OluAlanDp = 6f;
        public float TamHizDp = 48f;
        public float KisaDokunmaSuresi = 0.18f;

        public float ArenaYariGenislik = 5.4f;
        public float ArenaYariDerinlik = 7.4f;

        public float OyuncuYaricap = 0.45f;
        public float BitYaricap = 0.34f;

        public float HitstopSuresi = 0.035f;

        /// <summary>kurallar.json campaign.maxRerollsPerRun. Derecelide kullanılmaz.</summary>
        public int KosuYenilemeHakki = 1;

        // Bölge sınırı ve jeneratör: kurallar.json "generator" (test kilitler).
        public float BolgeSinirY = 2.6f;
        public float JeneratorX = 2.4f;
        public float JeneratorY = 1.2f;
        public float JeneratorYaricap = 1.6f;
        /// <summary>Gövde çarpışması: oyuncu fanusun içine giremez.</summary>
        public float JeneratorGovdeYaricap = 0.5f;
        public float JeneratorSarjSuresi = 6f;
        /// <summary>Alan dışındayken saniyede kaybedilen şarj saniyesi.</summary>
        public float JeneratorBosalmaHizi = 0.5f;
        /// <summary>Jeneratör yakınında ölen her düşmanın kattığı şarj saniyesi.</summary>
        public float JeneratorOlumEnerjisi = 0.5f;
        public int JeneratorTakviyeBit = 4;
        public int JeneratorTakviyeKosucu = 1;
        public int JeneratorCanOdulu = 20;

        /// <summary>Jeneratör dolunca yarıçap içindekiler hasarsız geri itilir.</summary>
        public float SokYaricap = 4.5f;
        public float SokItme = 2.2f;
        /// <summary>Kuzey bölgesindeki tek seferlik XP ödülü.</summary>
        public float OdulX = 0f;
        public float OdulY = 5.4f;
        public float OdulYaricap = 0.9f;
        public int OdulXp = 6;

        /// <summary>kurallar.json combat.knockback: sabit (hızı 0) hedef itilmez.</summary>
        public float CekicItme = 0.5f;
        public float DigerItme = 0.12f;
        public float ItmeSuresi = 0.12f;
        public float BossItmeCarpani = 0.2f;

        /// <summary>kurallar.json root.damage / range / period</summary>
        public int CekicHasar = 26;
        public float CekicMenzil = 2.2f;
        public float CekicPeriyot = 0.85f;
        /// <summary>kurallar.json root.arc</summary>
        public float CekicYayDerece = 140f;
        /// <summary>Bu mesafeden yakın (temas eden) düşman yay yönüne bakılmadan vurulur.</summary>
        public float CekicYakinTemas = 0.9f;

        /// <summary>Boss Böcek (Tokmak): kurallar.json "boss" (test kilitler).</summary>
        public float BossDarbeYaricap = 2.6f;
        public float BossDarbeUyari = 1.0f;
        public float BossDarbeSoguma = 2.8f;
        /// <summary>Bu mesafeden uzaktaki oyuncuya darbe yerine hücum edilir.</summary>
        public float BossHucumMinMesafe = 3.2f;
        public float BossHucumMaxMesafe = 9f;
        public float BossHucumUyari = 1.1f;
        public float BossHucumUzunluk = 7.5f;
        public float BossHucumYariGenislik = 1.35f;
        public float BossHucumHizi = 12f;
        public int BossHucumHasar = 24;
        public float BossHucumSoguma = 2.6f;
        public float BossToparlanma = 1.2f;

        // Tokmak çift halkası (yalnız haritalı sektör): Docs/08_Boss.md, kurallar.json "boss" (test kilitler).
        /// <summary>İlk vuruşun yarıçapı ve ikinci halkanın iç sınırı.</summary>
        public float HalkaIcYaricap = 3.4f;
        public float HalkaDisYaricap = 9.5f;
        /// <summary>İç vuruştan dış halkanın yürümesine kadar geçen, uyarısı çizili süre.</summary>
        public float HalkaAraligi = 1.2f;
        public float HalkaYayilma = 0.45f;
        public int HalkaHasar = 14;
        public float HalkaToparlanma = 2f;

        // Jeneratör kuşatması ve bakır hat: kurallar.json "siege" (test kilitler).
        public float KusatmaSuresi = 25f;
        public int KusatmaOncuBit = 4;
        public float KusatmaTakviyeAraligi = 2.5f;
        public int KusatmaTakviyeBit = 4;
        public float YonOkuGecikme = 4f;
        /// <summary>Boşalmadan önce hattın parladığı süre.</summary>
        public float HatUyari = 5f;
        public float HatYariGenislik = 0.7f;
        public float HatSersem = 1f;
        public float HatZirhKirma = 3f;

        // Koşucu: kurallar.json "runner" (test kilitler).
        public int KosucuCan = 24;
        public int KosucuHasar = 12;
        public float KosucuHamleMenzil = 5.2f;
        public float KosucuUyari = 0.85f;
        public float KosucuHamleUzunluk = 7f;
        public float KosucuHamleHizi = 11f;
        /// <summary>Oyuncu merkezi hatta bu kadar yakınsa vurulur; çizilen hattın yarı genişliğidir.</summary>
        public float KosucuHamleYariGenislik = 0.8f;
        public float KosucuHamleSoguma = 2.2f;
        public float KosucuToparlanma = 0.35f;
        public float KosucuSersem = 1f;

        // Kabuk: kurallar.json "shell" (test kilitler).
        public int KabukCan = 48;
        public int KabukTemasHasar = 9;
        public float KabukOnAzaltim = 0.35f;
        public float KabukOnYayDerece = 150f;
        public float KabukDonusDerece = 110f;

        // Tüküren: kurallar.json "spitter" (test kilitler).
        public int TukurenCan = 22;
        public int TukurenHasar = 10;
        public int TukurenTemasHasar = 6;
        public float TukurenHiz = 1.6f;
        public float TukurenDurMesafe = 5.5f;
        public float TukurenMenzil = 8.5f;
        public float TukurenUyari = 1f;
        /// <summary>Hedef kilitlendikten sonra damlanın havada kaldığı süre: kaçış payı.</summary>
        public float TukurenUcus = 0.9f;
        public float TukurenDamlaYaricap = 1f;
        public float TukurenSoguma = 3.2f;
        public float TukurenIlkBekleme = 1.2f;

        // Kazıcı: kurallar.json "burrower" (test kilitler).
        public int KaziciCan = 30;
        public int KaziciHasar = 12;
        public float KaziciHiz = 2.2f;
        public float KaziciToprakAltiHiz = 3f;
        public float KaziciKilitMesafe = 1.5f;
        public float KaziciEnUzunGomulu = 6f;
        public float KaziciUyari = 1.1f;
        public float KaziciHalkaYaricap = 1.5f;
        public float KaziciBekleme = 1f;
        public float KaziciIlkBekleme = 1f;

        // Anaç: kurallar.json "broodmother" (test kilitler).
        public int AnacCan = 45;
        public int AnacTemasHasar = 8;
        public float AnacHiz = 1.1f;
        public float AnacMenzil = 10f;
        public float AnacUyari = 3f;
        public int AnacTitresim = 3;
        public int AnacYavru = 2;
        public int AnacEnCokYavru = 4;
        public float AnacSoguma = 5f;
        public float AnacIlkBekleme = 2f;
        public float YavruBekleme = 0.85f;

        /// <summary>Damla, Kazıcı ve Koşucu vuruş anları arasındaki en az süre (fairSpawn.hazardSpacing).</summary>
        public float TehlikeAraligi = 0.6f;

        // Kırmızı kasa: kurallar.json "crate", Docs/03_Kontrol.md (test kilitler).
        public float KasaTetikYaricap = 1.2f;
        public float KasaFitil = 0.6f;
        public float KasaYaricap = 2.5f;
        public int KasaHasar = 45;
        public float KasaItme = 1.8f;
        public float KasaGovdeYaricap = 0.5f;

        // Adil doğuş: kurallar.json "fairSpawn" (test kilitler).
        /// <summary>Doğan düşman duran oyuncuya bu süreden önce değemez.</summary>
        public float TepkiPayi = 1.5f;
        public float YuvaUyari = 1.2f;
        public float YuvaMinMesafe = 4.5f;
        public float DogusAraligi = 0.2f;

        // Takip kamerasının yerdeki görüş dikdörtgeni; sahne kurucu kamerayı bunlardan ayarlar.
        public float GorusYariEn = 6.5f;
        /// <summary>9:21 oranında, 48° eğimde yere izdüşen yarı boy.</summary>
        public float GorusYariBoy = 20.5f;
        public float GorusIleri = 1.67f;
        public float GorusSapma = 40f;
        public float GorusPayi = 0.8f;

        // Fener konisi: kurallar.json "lantern" (test kilitler). Kısıt DalgaSavasSimulasyonu.FenerKisiti ile açılır.
        public float FenerAci = 70f;
        public float FenerMenzil = 7.5f;
        /// <summary>Gövdesi bu kadar yakındaki düşmana karanlıkta da vurulur.</summary>
        public float FenerYakinTemas = 1.2f;
        public float FenerDonusDerece = 540f;
        /// <summary>Fener Parlaması sürerken koninin açısı (lanternFlash.arc).</summary>
        public float FenerGenisAci = 140f;

        // Akıllı sürü: kurallar.json "swarm" (test kilitler). Yalnız SektorHaritasi.AkilliSuru haritalarında.
        /// <summary>Uzaktan yaklaşırken doğrudan hattan en çok bu kadar sapılır.</summary>
        public float SuruYanAci = 46f;
        public float SuruYakin = 1.8f;
        public float SuruUzak = 5f;
        /// <summary>Hamlesi soğuyan böcek bu yarıçapın içinde oyuncunun çevresinde dolanır.</summary>
        public float SuruBeklemeYaricapi = 2f;
        /// <summary>Gövde yarıçapı ayrıca eklenir.</summary>
        public float YakinHamleMenzil = 1.7f;
        /// <summary>Uyarısız temas hasarının yerine geçen kısa gerilme; büyük hamlelerin 0,85 sn tabanı değişmez.</summary>
        public float YakinHamleUyari = 0.35f;
        public float YakinHamleUzunluk = 1.9f;
        public float YakinHamleHizi = 9f;
        public float YakinHamleSoguma = 1.3f;
        public float YakinHamleToparlanma = 0.3f;
        /// <summary>Aynı anda gerilen böcek sınırı ve iki gerilme arasındaki en az süre: uyarılar tek tek okunur.</summary>
        public int YakinHamleEnCok = 3;
        public float YakinHamleAraligi = 0.15f;

        // Keskin kontrol: kurallar.json "sharpControl" (test kilitler). Yalnız SektorHaritasi.KeskinHareket haritalarında.
        /// <summary>Durgundan tam hıza geçen süre; duruş anındadır.</summary>
        public float KalkisSuresi = 0.05f;
        /// <summary>Joystick yolunun bu oranında tam hıza ulaşılır.</summary>
        public float TamHizPayi = 0.55f;

        // Bağımsız nişan: kurallar.json "freeAim" (test kilitler). Yalnız SektorHaritasi.BagimsizNisan haritalarında.
        /// <summary>Kilitli hedef bu uzaklığa kadar bırakılmaz; yeni hedef FenerMenzil içinden seçilir.</summary>
        public float NisanBirakma = 8.4f;
        /// <summary>Kilit, ancak bu kadar daha yakın bir tehdide geçer.</summary>
        public float NisanDegistirmePayi = 0.9f;
        public float NisanSadakat = 0.25f;
        /// <summary>Hedef düşünce fener yürüyüş yönüne dönmeden önce bu kadar bekler.</summary>
        public float NisanBosBekleme = 0.3f;
        public float NisanDonusDerece = 900f;
        /// <summary>Hedefe yaklaşırken dönüşün yumuşaması (1/sn).</summary>
        public float NisanYumusama = 16f;

        // Tür ritmi: kurallar.json "rhythm" (test kilitler). Yalnız SektorHaritasi.TurRitmi haritalarında.
        /// <summary>Atılım anındaki hız; atılımlar arasında BitRitimAlt oranına düşer.</summary>
        public float BitRitimHiz = 3.2f;
        public float BitRitimAlt = 0.55f;
        public float BitRitimSiklik = 1.7f;
        public float BitYanAci = 64f;
        public int BitGrup = 3;
        /// <summary>Hafif isabette Bit ve Kazıcı'nın geri sekmesi.</summary>
        public float HafifSekme = 0.6f;
        public float KaziciRitimHiz = 2.8f;
        /// <summary>Koşucu bu uzaklıkta yanlayarak dolanır, hazır olunca gerilir.</summary>
        public float KosucuTutma = 4.2f;
        public float KosucuTutmaPayi = 0.8f;
        /// <summary>Koşucu'nun bu haritadaki kısa ve parlak uyarısı (DECISIONS.md madde 11).</summary>
        public float KosucuRitimUyari = 0.35f;
        public float KosucuRitimHamleHizi = 14f;
        /// <summary>Iskaladıktan sonra boşta kaldığı ceza penceresi.</summary>
        public float KosucuBosKalma = 0.95f;
        /// <summary>İki Koşucu gerilmesi arasındaki en az süre.</summary>
        public float KosucuAraligi = 0.6f;
        public float TukurenKacmaMesafe = 3.8f;
        /// <summary>Kabuk'un ağır adımının en hızlı anı; iki adım arasında neredeyse durur.</summary>
        public float KabukRitimHiz = 1.7f;
        public float KabukRitimAlt = 0.2f;
        public float KabukRitimSiklik = 1.1f;
        public float KabukSekmePayi = 0.15f;

        // Altın Ateşböceği: kurallar.json "goldenBug" (test kilitler).
        public int AltinIlkDalga = 2;
        public int AltinIlkSonDalga = 3;
        public float AltinIkinciSans = 0.5f;
        public int AltinIkinciDalga = 6;
        public int AltinIkinciSonDalga = 9;
        public float AltinOmur = 7.5f;
        public int AltinCan = 36;
        /// <summary>Oyuncudan yavaştır: kovalayan yetişir, durup bakan yetişemez.</summary>
        public float AltinHiz = 3.7f;
        public float AltinYaricap = 0.35f;
        public float AltinKacma = 5f;
        public float AltinDogusYakin = 4f;
        public float AltinDogusUzak = 5.5f;
        /// <summary>Nişanda gerçek tehdit bu kadar öne geçer.</summary>
        public float AltinNisanPayi = 1.5f;
        public int AltinXp = 8;
        public int AltinPolen = 15;

        // Zincir sayacı: kurallar.json "chain" (test kilitler).
        public float ZincirSuresi = 1.6f;
        public int ZincirEsigi = 3;
        public int ZincirOdulAraligi = 5;
        public int ZincirOdulXp = 2;
        // Kombo akışı: kurallar.json "flow" (test kilitler). Yalnız SektorHaritasi.KomboAkisi haritalarında.
        public int AkisEsigi = 5;
        public float AkisSaldiri = 0.10f;
        public float AkisHareket = 0.06f;

        // Bağımsız nişanda atış kilidi: kurallar.json "freeAim.shotHold" (test kilitler).
        /// <summary>Atıştan sonra fener ve gövdenin atış yönünde kaldığı süre.</summary>
        public float AtisKilidi = 0.12f;

        // Bol, kırılgan sürü: kurallar.json "swarmProfile" (test kilitler). Yalnız SektorHaritasi.KirilganSuru haritalarında.
        public int KirilganBitCan = 9;
        public int KirilganKaziciCan = 14;
        /// <summary>Kuşatmada saha bu sayının altına inince yeni sürü gelir.</summary>
        public int KirilganTakviyeEsigi = 9;
        public int KirilganTakviyeBit = 6;

        // Karşılaşma evreleri: kurallar.json "encounter" (test kilitler). Yalnız SektorHaritasi.EvreSinirlari dolu haritalarda.
        /// <summary>Kuşatmanın orta ve son evresi bu şarj oranlarında başlar.</summary>
        public float EvreOrta = 0.35f;
        public float EvreSon = 0.70f;
        /// <summary>Başka türden bir tehdit sahadayken yenisi en çok bu kadar bekletilir.</summary>
        public float TehditBekleme = 6f;
        public float TehditAlani = 12f;

        // Çalıda gizlenme: kurallar.json "stealth" (test kilitler). Yalnız SektorHaritasi.Calilar dolu haritalarda.
        public float CaliYaricap = 1.1f;
        public float CaliEnUzun = 5f;
        public float CaliBekleme = 8f;
        /// <summary>Çalıya girilirken bundan yakın olan böcek kanmaz.</summary>
        public float GizlenmeYakin = 2.2f;
        /// <summary>Son görülen yer, çalının kenarından bu kadar dışarıdaki son nokta: arayanlar oyuncunun üstüne yığılmaz.</summary>
        public float SonGorulenPayi = 1f;
        public float AramaSuresi = 3f;
        public float AramaYaricap = 1.4f;
        public float DevriyeSuresi = 6f;
        /// <summary>Arayan veya devriyedeki böcek, açıktaki oyuncuyu bu uzaklıktan fark eder.</summary>
        public float FarkEtmeMenzili = 7f;

        // Uyuyan sürü: kurallar.json "sleep" (test kilitler). Yalnız SektorHaritasi.UyuyanSuru haritalarında.
        public int UykuHerKac = 3;
        public float UykuMinMesafe = 5f;
        public float UykuYakin = 1.8f;
        /// <summary>Fener üzerinde bu kadar kalırsa uyanır; hızla geçen ışık uyandırmaz.</summary>
        public float UykuIsik = 0.35f;
        /// <summary>Uyanan böcek bu yarıçaptaki komşularını da uyandırır.</summary>
        public float UykuSicrama = 2.5f;
        public float UykuKasa = 5f;
        public float UykuEnUzun = 20f;
        /// <summary>Sahada yalnız uyuyanlar kaldıysa bu süre sonunda kendiliğinden uyanırlar.</summary>
        public float UykuYalniz = 4f;
        public float UyanmaSuresi = 0.35f;

        // Pusu vuruşu: kurallar.json "ambush" (test kilitler).
        public float PusuSuresi = 1.2f;
        public float PusuCarpani = 2f;
        public float PusuSersem = 0.8f;

        // Yürünen sefer: kurallar.json "expedition" (test kilitler). Yalnız SektorHaritasi.Jeneratorler dolu haritalarda.
        /// <summary>Uyuyan sürü bu uzaklıkta, kadraja girmeden yerine konur.</summary>
        public float SuruCikisMenzili = 21f;
        public float GezginIlk = 6f;
        public float GezginAraligi = 11f;
        /// <summary>Her tehdit kademesinde aralık bu kadar kısalır; GezginEnAz'ın altına inmez.</summary>
        public float GezginTehditAzalisi = 3f;
        public float GezginEnAz = 6f;
        /// <summary>Bir yolda çıkabilecek gezgin grup sayısı: beklemekle XP birikmez.</summary>
        public int GezginEnCok = 12;
        public float SeferYuvaMenzili = 13f;
        public float IzKaybiMesafe = 15f;
        public float IzKaybiSuresi = 3f;
        /// <summary>Uyanan jeneratörün sesi bu yarıçaptaki uyuyanları kaldırır.</summary>
        public float SeferUyanma = 11f;
        public float SeferTemizlik = 3f;
        public float SeferYonGecikme = 7f;
        public float GuvenliYaricap = 4.2f;
        public float GuvenliHatYari = 1.3f;
        public float GuvenliItmeHizi = 6f;
        public float GuvenliBekleme = 2f;
        /// <summary>Saniyede dolan can.</summary>
        public float GuvenliIyilesme = 3f;
        public float HatYavaslatma = 0.35f;
        public float TehditCanArtisi = 0.15f;
        public int JeneratorEkPolen = 40;

        // Çevre silahları ve keşif: kurallar.json "acid", "springMushroom", "bridge", "cursedChest", "hiddenNook" (test kilitler).
        // Yalnız SektorHaritasi.CevreVar haritalarında.
        /// <summary>Her yanmada giden can; yanma AsitAraligi'nda bir işler.</summary>
        public int AsitOyuncuHasari = 4;
        public int AsitBocekHasari = 7;
        public float AsitAraligi = 0.5f;
        /// <summary>Oyuncu bu süreden kısa kalırsa yanmaz.</summary>
        public float AsitOyuncuPayi = 0.25f;
        /// <summary>Güçlü itmeyle aside düşen böceğin aldığı ek hasar.</summary>
        public int AsitItmeHasari = 20;
        public int AsitSicramaHasari = 8;
        public float AsitSicramaYaricap = 1.7f;
        public float AsitBonusBekleme = 2f;
        public float MantarYaricap = 0.7f;
        public float MantarBekleme = 3f;
        public float MantarHizi = 13f;
        /// <summary>Fırlatılan böcek indiği yerde bu kadar sersem kalır.</summary>
        public float MantarSersem = 0.6f;
        public float KopruGecikme = 0.6f;
        public float SandikSuresi = 1.2f;
        public float SandikErisim = 1.7f;
        /// <summary>Uzaklaşınca dolan sürenin saniyede boşalan kısmı.</summary>
        public float SandikBosalma = 2f;
        public int SandikPoleni = 40;
        /// <summary>Lanet: fener konisi sefer sonuna kadar bu oranda kalır.</summary>
        public float LanetFenerCarpani = 0.75f;
        public float KoseIsikSuresi = 1f;
        /// <summary>Köşe bu kadar ışık alınca menzilli silah hedefsizken ona da ateş eder.</summary>
        public float KoseAtisPayi = 0.35f;
        public float KoseYaricap = 0.6f;
        public int KosePoleni = 10;
        public int KoseXp = 6;

        // Kısa dokunma önceliği: kurallar.json "focus" (test kilitler).
        public float OncelikSuresi = 2f;
        public float OncelikDokunmaPayi = 0.9f;

        // İntikam Böceği: kurallar.json "revengeBug" (test kilitler). Yalnız SektorHaritasi.IntikamVar haritalarında.
        public float IntikamCanCarpani = 1.5f;
        /// <summary>Bu uzaklıkta duyurulur.</summary>
        public float IntikamGorunme = 9f;
        public int IntikamPolen = 25;
        /// <summary>Yenince dolan can.</summary>
        public int IntikamCan = 20;

        // Gece Avcısı: kurallar.json "nightHunter" (test kilitler). Yalnız SektorHaritasi.GeceAvcisi haritalarında.
        /// <summary>Jeneratör yakmadan karanlıkta geçebilecek süre.</summary>
        public float AvciSuresi = 75f;
        /// <summary>Duyuru ile belirme arası.</summary>
        public float AvciUyari = 2f;
        public float AvciDogusMesafe = 11f;
        public int AvciCan = 140;
        public int AvciXp = 6;
        /// <summary>Yürüyen oyuncudan hızlıdır: kaçmak değil, saklanmak veya ışığa girmek kurtarır.</summary>
        public float AvciHiz = 5.2f;
        public float AvciYaricap = 0.6f;
        public float AvciDonusDerece = 200f;
        public int AvciHasar = 14;
        public float AvciMenzil = 3.4f;
        public float AvciDalisUyari = 0.85f;
        public float AvciDalisUzunluk = 5.4f;
        public float AvciDalisHizi = 13f;
        public float AvciDalisYari = 0.75f;
        public float AvciSoguma = 1.6f;
        public float AvciToparlanma = 1.1f;

        // Sınıf pasifleri: kurallar.json "classPassives" (test kilitler). Yalnız SektorHaritasi.SinifPasifi haritalarında.
        /// <summary>Fener Tüfeği'nin her 3. atışı ağır oktur: hattaki ilk hedeften sonra 4 böceği daha deler.</summary>
        public int AgirOkHerKac = 3;
        public float AgirOkCarpani = 1.8f;
        public int AgirOkDelme = 4;
        /// <summary>Tohum Asası'nın zinciri: sıçrama başına hasar bu payla azalır.</summary>
        public int ZincirSicrama = 3;
        public float ZincirMenzil = 3.2f;
        public float ZincirGucu = 0.7f;
        /// <summary>Kök Sopası'nın her 3. vuruşu tam turdur ve fenere bakmaz.</summary>
        public int KiranHerKac = 3;
        public float KiranCarpani = 1.4f;
        public float KiranEkMenzil = 0.35f;
        public float KiranItme = 1.8f;
        /// <summary>Işık Eldiveni'nin 4. vuruşu Gölge Patlaması'dır; ara verilirse sayaç başa döner.</summary>
        public int GolgeHerKac = 4;
        public float GolgeCarpani = 3.6f;
        public float GolgeKomboSuresi = 1.5f;
        public float GolgeHizSuresi = 1.5f;
        public float GolgeHizCarpani = 1.25f;
        /// <summary>Güçlü vuruşlar son karşılaşmayı kısaltmasın: Tokmak'ın canı bu haritada bu kadar artar.</summary>
        public float PasifBossCan = 1.75f;

        // Kuşatma akını: kurallar.json "siegeRush" (test kilitler). Yalnız SektorHaritasi.KusatmaAkini haritalarında.
        /// <summary>Jeneratöre uyanan böcek en çok bu kadar süre oyuncuya bakmadan jeneratöre koşar.</summary>
        public float AkinSuresi = 2.5f;
        public float AkinHizCarpani = 1.3f;
        public float AkinVaris = 3.4f;
        public float AkinOyuncuPayi = 2.4f;

        // Dikenli: kurallar.json "spikeburst" (test kilitler). Uyarısı Orman'a özgü istisnadır (DECISIONS.md madde 13).
        public int DikenliCan = 26;
        public int DikenliHasar = 12;
        public float DikenliHiz = 3.3f;
        public float DikenliKilitMesafe = 1.4f;
        public float DikenliUyari = 0.75f;
        public float DikenliYaricap = 1f;
        /// <summary>Fırladıktan sonra yüzeyde savunmasız kaldığı süre; ardından yeniden gömülür.</summary>
        public float DikenliAcik = 1.5f;
        public float DikenliSoguma = 1.2f;
        public float DikenliIlkBekleme = 0.8f;

        // Karanlık Güve: kurallar.json "darkMoth" (test kilitler). Uyarısı Orman'a özgü istisnadır (DECISIONS.md madde 13).
        public int GuveCan = 18;
        public int GuveHasar = 9;
        public float GuveHiz = 4.2f;
        /// <summary>Uzaktan bu açıyla yandan açılır.</summary>
        public float GuveYanAci = 62f;
        public float GuveDonusDerece = 260f;
        public float GuveMenzil = 3.6f;
        public float GuveUyari = 0.6f;
        public float GuveDalisUzunluk = 4.8f;
        public float GuveDalisHizi = 14f;
        public float GuveDalisYari = 0.5f;
        public float GuveSoguma = 2.4f;
        public float GuveToparlanma = 0.8f;
        public float GuveIlkBekleme = 1f;

        public float PetHiz = 9f;
        public float PetDolanmaBekleme = 0.8f;

        public static SavasSabitleri Varsayilan()
        {
            return new SavasSabitleri();
        }
    }
}


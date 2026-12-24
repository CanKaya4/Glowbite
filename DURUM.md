# Son durum
## Son Çalışan Motor
Claude Code (2026-12-24). Unity `6000.7.1f1`, URP.
## Son Commit
`OrmanGecidi: Faz 3A Gerilim, İklim ve Ertesi Gün` (hash: `git log -1`)

## Tamamlananlar
- **Faz 3A "Gerilim, İklim ve Ertesi Gün" (yalnız Orman; kural `DalgaSavasSimulasyonu.Gerilim.cs`, veri `kurallar.json` `revengeBug`/`nightHunter`, kurucu `GorselLabKurucu.Gerilim.cs`, menü `OrmanGecidi/19`):**
  - **İntikam Böceği:** deviren tür (boss, asit ve avcı hariç) `KaliciKayit.IntikamHedefi`'ne yazılır; sonraki koşuda terasta 1,5x canla, kızıl-altın kabuk ve `İNTİKAM` işaretiyle bekler. Yenince +25 Polen, +20 can, kayıt silinir, özette `İntikam +25`. Derecelide çıkmaz.
  - **Gece Avcısı:** karanlıkta 75 sn (halka, çalı ve kuşatmada durur) → 2 sn uyarı → kovalama, 0,85 sn uyarılı dalış. Çalı veya güvenli halka onu kaçırır ve sayacı sıfırlar; 140 canla düşürülebilir. Gövde 134 üçgen, tek çizici.
  - **İklim:** `OrmanIklimi.cs` Mira'nın Z'sine göre sis, ortam, ay ışığı ve mevcut sporları nemli petrolden lacivert ayaza boyar; ek ışık veya parçacık sistemi yok.
- **Faz 2B "Çevre Silahları ve Keşif" (yalnız Orman; kural `DalgaSavasSimulasyonu.Cevre.cs`, görünüm `CevreSilahlariGorunumu.cs`, veri `orman_seferi.json` + `kurallar.json`, kurucu `GorselLabKurucu.Cevre.cs`, menü `OrmanGecidi/16`):**
  - **Silahlar:** 3 asit (oyuncu ve böcek yanar, itme bonus sıçrama verir), 2 yaylı mantar (A→B, 3 sn bekleme, böceği de fırlatır), boğazda çöken köprü (0,6 sn; akış alanı, ızgara ve yön oku yan yola döner).
  - **Keşif:** lanetli sandık (1,2 sn durunca +40 Polen + kart, sefer boyu fener %25 dar), fenerle 1 sn'de açılan gizli köşe (+10 Polen + XP). Tüfek ve asa fıçıyı ve köşeyi tetikler. Dövüş bitince köşeye dönük duran oyuncunun feneri köşeye döner.
  - **Bütçe:** çevre 7×3 hücreye bölündü, çam, taş altı ve çalı inceltildi (statik ~192 bin → ~153 bin üçgen). Menü `17` her yürünen yerden kadrajı tarar.
- **Faz 2A "Yürünen Büyük Dünya" (yalnız Orman; `SektorHaritasi.OrmanSeferi`, kural `DalgaSavasSimulasyonu.Sefer.cs`, veri `orman_seferi.json` + `kurallar.json` `expedition`):**
  - **Harita:** 36×86 şerit, 4 basamaklı kat (0 / 1,8 / 3,6 / 5,4), yan cepler, boğaz + yan patika, harabe avlusu, tepe terası. Kurucu `Editor/GorselLabKurucu.OrmanSefer.cs` (menü `OrmanGecidi/2`, ~1,5 dk); kıyı ve merdivenler simülasyonun açık alanlarından döşenir. Eski küçük harita (`OrmanGecidi()`) yalnız testlerde yaşar.
  - **Sefer:** yol → 1. jeneratör (tam can + kart) → boğaz → 2. jeneratör (+40 Polen + kart) → Tokmak. Kuşatma bitince bakır hat boydan boya yanar, halka güvenli bölge ve kayıt noktasıdır, gece tehdidi +1; yenilince "IŞIKTAN DEVAM".
  - **Performans:** akış alanı oyuncu çevresinde 24×24 pencere, engel/çalı sorgusu `EngelIzgarasi`, böcekler `DusmanHavuzu`, gölgeleri `TemasGolgeleri` tek mesh; çevre hücrelere ve köşe rengiyle ortak materyale birleşir (`_KoseRenk`, vitrinde kapalı).
- **Faz 1 "Gizlen ve Uyan"** (`DalgaSavasSimulasyonu.Gizlenme.cs`, veri `stealth`/`sleep`/`ambush`): çalıda en çok 5 sn gizlenme + 8 sn bekleme; son görülen yeri arayan, devriye gezen ve uyuyan böcekler; çıkıştan sonraki 1,2 sn içinde 2x pusu + 0,8 sn sersem (boss hariç); jeneratör şarjı yalnız halkada işler. İstasyon panelinde 4. kart `G` (menü `OrmanGecidi/13`).
- **Bağımlılık turu (yalnız Orman Geçidi; `SektorHaritasi.AltinBocek` / `ZincirSayaci` bayrakları, CamSera'da kapalı):**
  - **Altın Ateşböceği:** koşuda 1–2 kez (2.–3. dalga kesin, 6.–9. dalga %50), 7,5 sn kaçar; dokunarak veya vurarak yakalanınca 8 XP + 15 Polen, altın patlama ve çan. Dalgayı bekletmez, fıçı fitili yakmaz. Kural `DalgaSavasSimulasyonu.Altin.cs`, görünüm `AltinBocekGorunumu.cs`, prefab menü `OrmanGecidi/10`. **Zincir:** 1,6 sn içinde 3+ ölümde sağ üstte altın `xN` (`ZincirSayaci.cs`); ölüm sesi perdesi tırmanır, her 5'te +2 XP ve parıltı.
- **Orman Geçidi bütünlük turu. Üretici: `Editor/GorselLabKurucu.OrmanKahraman.cs`, menü `OrmanGecidi/8`:**
  - **Karakterler:** Tüfek = Ranger + ucunda fener olan tatar yayı, Asa = Mage, Sopa = Barbarian + çift ağızlı balta, Eldiven = Rogue + ışıyan bilezikler. KayKit klipleri oyunun sabit vuruş zamanına (180 ms temas) oturtuldu; karakter tek mesh. `KahramanGorunumu.cs` + `Mira3DKontrolcu.kahramanlar`; liste boşsa (CamSera) eski Mira çalışır.
  - **Pürüzler:** ayak halkaları kalktı; XP altın tanecik + ince iz; Tokmak obsidyen kabuk + mor kenar + amber damar, hücum uyarısı dolgusuz ince çerçeve; kasa = KayKit fıçı + kutu; bildirim tek satır, dünya etiketi kalktı; seviye sütunu inceldi; portre = sınıf amblemi.
- **Önceki:** gerçek CC0 SFX, XP fışkırma, kart töreni, kuşatma gerilimi; oyun hissi turu; oynanabilir dilim; GorselLab şablonu; Tur 1–10 (Cam Sera, dört sınıf, fener konisi, minimalist low-poly, arayüz V3, Paket B/C).

## Doğrulama
- `SimulasyonDogrulama`: **253/253** (239 + 14 gerilim testi; Unity + `dotnet`).
- Faz 3A Play Mode (menü `OrmanGecidi/20`; oyuncu taşınır, avcı sayacı ileri alınır): yenilgi → kayıt → doğuş → ödül → temizlik, avcı → dalış → çalıda çekilme ve özet satırı çalıştı. Console **0 hata**, bozuk materyal 0. Kareler: `GorselKanit/Faz3A/` (2 adet). Avcının halkada çekilişi yalnız birim testte denendi; sesler dinlenmedi.
- Faz 2B Play Mode (menü `18`): çevre silahları ve keşif çalıştı; **çöken köprü ve gizli köşe gözle incelenmedi**. Sefer (menü `15`) bu turda yeniden baştan zafere yürüdü, havuz taşması 0; hasar kısıldı, kuşatmanın ortası atlandı: denge ölçümü değildir.
- Bütçe (Editör, işaretli böcek ve kuşatma dahil sefer): kadrajda en çok **~122 bin üçgen** (sınır 130), **115 çizici** (sınır 120), 2 nokta ışık. Gölge geçişleri dahil Unity istatistiği ~470 bin. Telefonda ölçülmedi.
- `CamSera_Savas`: 34 sn oynadı, 2. dalgaya geldi, 0 oyun hatası; intikam, avcı ve iklim yok.
- Kareler: `GorselKanit/Faz2A/` (2 adet). Sefer dengesi **elle oynanmadı**, telefonda **denenmedi**; vitrin sahnesi (GorselLab) shader değişikliğinden sonra **gözle bakılmadı**.

## Gerçek Eksikler
- **Faz 3A dengesi elle oynanmadı** (75 sn sınırı, avcı hızı ve canı). **Faz 2B:** sürünme geçidi (`DECISIONS.md` 12) kodlanmadı; asit, mantar ve lanet dengesi elle oynanmadı. Kullanılmayan `Orman_AilePatika.mat` bu PC'de kaldı (commit edilmedi, silinebilir).
- `Assets/Glowbite/Materials/` içindeki 6 eski materyal (`Mat_Bit25D`, `Mat_Mira25D`, `Mat_Sera{Agac,Fener,Kemer,Yaprak}`) ilk kurulumdan beri depoda olmayan bir shader'a bağlı; hiçbir sahne veya prefab kullanmıyor.
- **Orman Geçidi:** ilk üç dalga, Koşucu'nun 0,35 sn uyarısı ve sürü dengesi elle ayarlanmadı.
- **Sınıf ve fener dengesi elle oynanmadı:** arkadan gelen böcek 1,2 birime girmeden vurulamaz. Orman dışındaki sahnelerde tüfek, asa ve eldiven kodla üretilen yer tutucu; ana menüdeki Mira sınıftan bağımsız hep çekiç taşır. Sınıf skil ikonları Blink paketine bağlı. `Vfx_Isabet/Sparks` parçacığında boş materyal yuvası var (Tur 3 paketi).
- **Diğer PC:** `Assets/KayKit/` commit edilmedi; karakter, silah ve kasa **dokuları** oradan okunur, klasör yoksa Orman karakterleri beyaz görünür (mesh ve klipler repoda). KayKit ve Alien Bugs klasörleri kopyalanıp menü `OrmanGecidi/1` çalıştırılmalı (`OrmanBocekler.asset`, paketten türediği için `.gitignore`'da). depo herkese açık olduğundan Asset Store paketleri push edilmedi. Sahne için `Cosmic Retro Greenhouse Demo`, `3D Mini Garden Props`, `FREE Hand Painted Texture Pack`, `Alien Bugs 01/24/39`; Tur 3 için `Free Slash VFX`, `Hit Impact Effects` (Travis), `Free Quick Effects Vol 1` (Gabriel Aguiar), `Zap VFX URP` (Vefects), `Bow and Hammer Sound Effects` (yalnız yay/iğne atışı ve seviye sesi), `FREE Casual GUI` Asset Store'dan aynı yola içe aktarılmalı; yoksa duvar/bitki/zemin eksik görünür, düşmanlar eski yer tutucuya döner, efekt/ses/ikon bağları boş kalır. Bu PC'deki paket `.meta`, `Packages/` ve TMP font değişiklikleri commit edilmedi.
- Adım 3 dengesi elle oynanmadı; başlangıç zorlaştı (Pırpır yok, yay dar). Sürü Bağı dengesi de oynanmadı. `Editor/Savas06PlayModeKanit.cs` hâlâ çekiç yankısı arar; kanıt aracı güncel değil. Kayıt noktası yalnız koşu açıkken geçerlidir; ana menüye dönünce veya uygulama kapanınca silinir.
- CamSera'da kasa yer tutucu (boyalı sandık), böcek yuvası modelsiz. Tüküren'in CamSera modeli, üç yeni düşmanın sesi yok; Bit ve Tokmak eski modelde. `Savas06CamSeraKurucu.Lit` ışıma anahtarı URP doğrulamasında siliniyor (cam/yaprak ışıması etkisiz; düşmanlarda düzeltildi). Mobil gölge maliyeti ölçülmedi. 10. dalgada Makaracı yerine Tokmak gelir. Yeni düşman dengesi (tutma mesafesi, hızlar, bekleme süreleri) elle ayarlanmadı; Tüküren ve Anaç kısa dokunma önceliğine dahil değil.
- A ve I aynı sahne, düşman ve müzikle oynanır; tema prefab'ları ve elle denge yok. Müzik parçası yok; "Müzik ve ortam" sürgüsü yağmur sesini ayarlıyor. Paket B fiyat/ödül dengesi elle oynanarak ayarlanmadı. Jeneratörde 6'lı ödül seçimi (vizyon §2) yok; CamSera'da tek jeneratör. Kuşatma ve halka dengesi elle ayarlanmadı.
- Jeneratör, ödül ve tehlike efektleri hâlâ ilkel mesh; model yuvaları boş. İkonlar ve parşömen kodla üretilen düz dokular. `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" kodda yok; "fazla XP taşınmaz" yalnız 4. ve 5. dalgada uygulanır. P3, P5 ve MP dışı birleşimler kodlanmadı. Sıra 1 yollarının ve Tohum Yayı'nın dengesi elle oynanmadı; yeteneklere özel ses yok (mevcut isabet/atış sesi).
- Fiziksel Android, MP4, performans ölçümü, hakem ajanları çalıştırılmadı. `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
Seferi telefonda dört sınıfla elle oynayıp süre, sürü yoğunluğu, çevre silahı dengesi ve 60 FPS ölçümü.

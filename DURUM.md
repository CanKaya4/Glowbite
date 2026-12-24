# Son durum
## Son Çalışan Motor
Claude Code (2026-12-24). Unity `6000.7.1f1`, URP.

## Son Commit
`OrmanGecidi: Faz 2A Yürünen Büyük Dünya` (hash: `git log -1`)

## Tamamlananlar
- **Faz 2A "Yürünen Büyük Dünya" (yalnız Orman; `SektorHaritasi.OrmanSeferi`, kural `DalgaSavasSimulasyonu.Sefer.cs`, veri `orman_seferi.json` + `kurallar.json` `expedition`):**
  - **Harita:** 36×86 şerit, 4 basamaklı kat (0 / 1,8 / 3,6 / 5,4), yan cepler, boğaz + yan patika, harabe avlusu, tepe terası. Kurucu `Editor/GorselLabKurucu.OrmanSefer.cs` (menü `OrmanGecidi/2`, ~1,5 dk); kıyı ve merdivenler simülasyonun açık alanlarından döşenir. Eski küçük harita (`OrmanGecidi()`) yalnız testlerde yaşar.
  - **Sefer:** yol → 1. jeneratör (tam can + kart) → boğaz → 2. jeneratör (+40 Polen + kart) → Tokmak. Kuşatma bitince bakır hat boydan boya yanar, halka güvenli bölge ve kayıt noktasıdır, gece tehdidi +1; yenilince "IŞIKTAN DEVAM".
  - **Çalılar:** 16 alçak, yayvan ot/eğrelti kümesi (küre yok), küme başına tek çizim.
  - **Performans:** akış alanı oyuncu çevresinde 24×24 pencere, engel/çalı sorgusu `EngelIzgarasi`, böcekler `DusmanHavuzu`, gölgeleri `TemasGolgeleri` tek mesh; çevre 5 bölgeye ve köşe rengiyle ortak materyale birleşir (`_KoseRenk`, vitrinde kapalı).
- **Faz 1 "Gizlen ve Uyan"** (`DalgaSavasSimulasyonu.Gizlenme.cs`, veri `stealth`/`sleep`/`ambush`): çalıda en çok 5 sn gizlenme + 8 sn bekleme; son görülen yeri arayan, devriye gezen ve uyuyan böcekler; çıkıştan sonraki 1,2 sn içinde 2x pusu + 0,8 sn sersem (boss hariç); jeneratör şarjı yalnız halkada işler. İstasyon panelinde 4. kart `G` (menü `OrmanGecidi/13`).
- **Bağımlılık turu (yalnız Orman Geçidi; `SektorHaritasi.AltinBocek` / `ZincirSayaci` bayrakları, CamSera'da kapalı):**
  - **Altın Ateşböceği:** koşuda 1–2 kez (2.–3. dalga kesin, 6.–9. dalga %50), 7,5 sn kaçar; dokunarak veya vurarak yakalanınca 8 XP + 15 Polen, altın patlama ve çan. Dalgayı bekletmez, fıçı fitili yakmaz. Kural `DalgaSavasSimulasyonu.Altin.cs`, görünüm `AltinBocekGorunumu.cs`, prefab menü `OrmanGecidi/10`.
  - **Zincir:** 1,6 sn içinde 3+ ölümde sağ üstte altın `xN` (`ZincirSayaci.cs`); ölüm sesi perdesi tırmanır, her 5'te +2 XP ve parıltı.
  - **Sıradaki ödül:** sonuç ekranında tek satır + çubuk (`KaliciKayit.Siradaki`); TEKRAR OYNA tek dokunuş kaldı.
  - **Pürüzler:** Koşucu/Tüküren uyarısı dolgusuz ince çerçeve, böcek uyarısı derin kızıl; fıçı/yuva halkası zemine gömülmüyor; hasar sayıları ayrık doğar; kart ve sonuç panelinde skil butonu söner.
  - Faz 2 mekanik listesi: `DECISIONS.md` madde 12.
- **Orman Geçidi bütünlük turu. Üretici: `Editor/GorselLabKurucu.OrmanKahraman.cs`, menü `OrmanGecidi/8`:**
  - **Karakterler:** Tüfek = Ranger + ucunda fener olan tatar yayı, Asa = Mage, Sopa = Barbarian + çift ağızlı balta, Eldiven = Rogue + ışıyan bilezikler. KayKit klipleri oyunun sabit vuruş zamanına (180 ms temas) oturtuldu; karakter tek mesh. `KahramanGorunumu.cs` + `Mira3DKontrolcu.kahramanlar`; liste boşsa (CamSera) eski Mira çalışır.
  - **Pürüzler:** ayak halkaları kalktı; XP altın tanecik + ince iz; Tokmak obsidyen kabuk + mor kenar + amber damar, hücum uyarısı dolgusuz ince çerçeve; kasa = KayKit fıçı + kutu; bildirim tek satır, dünya etiketi kalktı; seviye sütunu inceldi; portre = sınıf amblemi.
  - **Ses:** `SesMuzikBaglayici.cs` içinde SciFi (lazer, motor uğultusu) kalmadı; büyü = yumuşak tok darbe + kısık cam tınısı, yakın dövüş = kumaş savurma + yumruk/ahşap. Müzik klasörlerinde yalnız kısa SFX kopyası var, yuvalar bilerek boş.
- **Önceki:** gerçek CC0 SFX, XP fışkırma, kart töreni, kuşatma gerilimi; oyun hissi turu; oynanabilir dilim; GorselLab şablonu; Tur 1–10 (Cam Sera, dört sınıf, fener konisi, minimalist low-poly, arayüz V3, Paket B/C).

## Doğrulama
- `SimulasyonDogrulama`: **223/223** (210 + 13 sefer testi: çoklu jeneratör, ışık ağı/kayıt, güvenli halka, pencereli akış, ızgara, sefer sonu; Unity + `dotnet`).
- Play Mode (menü `OrmanGecidi/15`, sanal dokunmatik): sefer baştan zafere yürüdü; yenilgi → ışıktan devam, 2. jeneratör +40 Polen, Tokmak. Console **0 hata**, bozuk materyal 0, havuz taşması 0. Hasar kısılıp kuşatmanın ortası atlandı, Tokmak'ın canı düşürüldü: denge ölçümü değildir.
- Bütçe: kadrajda en çok **105 çizici**, 2 nokta ışık. **Üçgen arttı:** kadrajda en çok ~236 bin (Faz 1'de ~89 bin); telefonda ölçülmedi.
- `CamSera_Savas`: 27 sn oynadı, 2. dalgaya geldi, 0 hata, tek jeneratör, havuz ve çalı yok.
- Kareler: `GorselKanit/Faz2A/` (2 adet). Sefer dengesi **elle oynanmadı**, telefonda **denenmedi**; vitrin sahnesi (GorselLab) shader değişikliğinden sonra **gözle bakılmadı**.

## Gerçek Eksikler
- **Faz 2A:** Faz 2B mekanikleri (asit, mantar, köprü, geçit; `DECISIONS.md` 12) kodlanmadı, boğaz ve yan patikada yerleri boş. Kullanılmayan `Orman_AilePatika.mat` bu PC'de kaldı (commit edilmedi, silinebilir).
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
Seferi telefonda dört sınıfla elle oynayıp süre, sürü yoğunluğu ve 60 FPS ölçümü; ardından Faz 2B.

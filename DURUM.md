# Son durum
## Son Çalışan Motor
Claude Code (2026-12-24). Unity `6000.7.1f1`, URP.

## Son Commit
`OrmanGecidi: Altın Ateşböceği, zincir sayacı, sıradaki ödül ve ince uyarılar` (hash: `git log -1`)

## Tamamlananlar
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
- `SimulasyonDogrulama`: **194/194** (eski 180 + 14 yeni; Unity + `dotnet`).
- `OrmanGecidi_Savas` Play Mode kanıtı (menü `OrmanGecidi/11`): Console **0 hata**, sahnede bozuk materyal 0; kart açıkken skil butonu saydamlığı 0, sonra 1; altın +15 Polen toplamla tutuyor; tekrar temiz başlıyor.
- `CamSera_Savas` Play Mode'da 17 sn açıldı: 0 hata, 0 bozuk materyal, altın ve zincir kapalı.
- Kareler: `GorselKanit/Bagimlilik/` (2 adet). Doğuş yerleri ve yenilgi kare için sahnelendi; patlama, zincir, uyarı ve sonuç ekranı oyunun kendisi.
- Yeni çan ve perde **kulakla dinlenmedi**; altın kaçış hızı ve zincir süresi **elle oynanmadı**; telefonda **denenmedi**.

## Gerçek Eksikler
- `Assets/Glowbite/Materials/` içindeki 6 eski materyal (`Mat_Bit25D`, `Mat_Mira25D`, `Mat_Sera{Agac,Fener,Kemer,Yaprak}`) ilk kurulumdan beri depoda olmayan bir shader'a bağlı; hiçbir sahne veya prefab kullanmıyor.
- **Orman Geçidi:** menüden ve build ayarından bağlı değil, sahne editörden açılır; ilk üç dalga, Koşucu'nun 0,35 sn uyarısı ve sürü dengesi elle ayarlanmadı.
- **Sınıf ve fener dengesi elle oynanmadı:** arkadan gelen böcek 1,2 birime girmeden vurulamaz. Orman dışındaki sahnelerde tüfek, asa ve eldiven kodla üretilen yer tutucu; ana menüdeki Mira sınıftan bağımsız hep çekiç taşır. Sınıf skil ikonları Blink paketine bağlı. `Vfx_Isabet/Sparks` parçacığında boş materyal yuvası var (Tur 3 paketi).
- **Diğer PC:** `Assets/KayKit/` commit edilmedi; karakter, silah ve kasa **dokuları** oradan okunur, klasör yoksa Orman karakterleri beyaz görünür (mesh ve klipler repoda). KayKit ve Alien Bugs klasörleri kopyalanıp menü `OrmanGecidi/1` çalıştırılmalı (`OrmanBocekler.asset`, paketten türediği için `.gitignore`'da). depo herkese açık olduğundan Asset Store paketleri push edilmedi. Sahne için `Cosmic Retro Greenhouse Demo`, `3D Mini Garden Props`, `FREE Hand Painted Texture Pack`, `Alien Bugs 01/24/39`; Tur 3 için `Free Slash VFX`, `Hit Impact Effects` (Travis), `Free Quick Effects Vol 1` (Gabriel Aguiar), `Zap VFX URP` (Vefects), `Bow and Hammer Sound Effects` (yalnız yay/iğne atışı ve seviye sesi), `FREE Casual GUI` Asset Store'dan aynı yola içe aktarılmalı; yoksa duvar/bitki/zemin eksik görünür, düşmanlar eski yer tutucuya döner, efekt/ses/ikon bağları boş kalır. Bu PC'deki paket `.meta`, `Packages/` ve TMP font değişiklikleri commit edilmedi.
- Adım 3 dengesi elle oynanmadı; başlangıç zorlaştı (Pırpır yok, yay dar). Sürü Bağı dengesi de oynanmadı. `Editor/Savas06PlayModeKanit.cs` hâlâ çekiç yankısı arar; kanıt aracı güncel değil. Kayıt noktası yalnız koşu açıkken geçerlidir; ana menüye dönünce veya uygulama kapanınca silinir.
- CamSera'da kasa yer tutucu (boyalı sandık), böcek yuvası modelsiz. Tüküren'in CamSera modeli, üç yeni düşmanın sesi yok; Bit ve Tokmak eski modelde. `Savas06CamSeraKurucu.Lit` ışıma anahtarı URP doğrulamasında siliniyor (cam/yaprak ışıması etkisiz; düşmanlarda düzeltildi). Mobil gölge maliyeti ölçülmedi. 10. dalgada Makaracı yerine Tokmak gelir. Yeni düşman dengesi (tutma mesafesi, hızlar, bekleme süreleri) elle ayarlanmadı; Tüküren ve Anaç kısa dokunma önceliğine dahil değil.
- A ve I aynı sahne, düşman ve müzikle oynanır; tema prefab'ları ve elle denge yok. Müzik parçası yok; "Müzik ve ortam" sürgüsü yağmur sesini ayarlıyor. Paket B fiyat/ödül dengesi elle oynanarak ayarlanmadı. Jeneratörde 6'lı ödül seçimi (vizyon §2) yok; tek jeneratör. Kuşatma ve halka dengesi elle ayarlanmadı.
- Jeneratör, ödül ve tehlike efektleri hâlâ ilkel mesh; model yuvaları boş. İkonlar ve parşömen kodla üretilen düz dokular. `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" kodda yok; "fazla XP taşınmaz" yalnız 4. ve 5. dalgada uygulanır. P3, P5 ve MP dışı birleşimler kodlanmadı. Sıra 1 yollarının ve Tohum Yayı'nın dengesi elle oynanmadı; yeteneklere özel ses yok (mevcut isabet/atış sesi).
- Fiziksel Android, MP4, performans ölçümü, hakem ajanları çalıştırılmadı. `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
1–10. dalgayı telefonda dört sınıfla elle oynayıp denge ve okunurluk ayarı (skiller, altı yol, kuşatma, Tokmak, yeni düşmanlar).

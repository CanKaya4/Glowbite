# Son durum
## Son Çalışan Motor
Claude Code (2026-12-24). Unity `6000.7.1f1`, URP.

## Son Commit
`OrmanGecidi: Faz 1 Gizlen ve Uyan` (hash: `git log -1`)

## Tamamlananlar
- **Faz 1 "Gizlen ve Uyan" (yalnız Orman; `SektorHaritasi.Calilar` / `UyuyanSuru` / `SarjHalkada`; kural `DalgaSavasSimulasyonu.Gizlenme.cs`, veri `kurallar.json` `stealth`/`sleep`/`ambush`):**
  - **Çalı:** 6 saklanma çalısı (menü `OrmanGecidi/12`, `SaklanmaCalisiGorunumu.cs`). Girince fener söner, silüet kalır, bütün otomatik saldırılar susar. En çok 5 sn; her çıkışta 8 sn bekler (çöker, solar). Kahraman çalıdayken vurulursa açığa çıkar.
  - **Algı:** böcekler son görülen yere gider, 3 sn arar, sonra devriye/uyku; devriye en çok 6 sn, çünkü dalga kilitlenmemeli. Girişte 2,2 birimden yakın olan kanmaz.
  - **Uyku ve pusu:** her üçüncü Bit/Kabuk grubu uyur (kuşatma ve boss dalgası hariç); ışık 0,35 sn, fıçı 5 birim, yakınlık, hasar veya jeneratör uyandırır. Çıkıştan sonraki 1,2 sn içindeki ilk ana saldırı veya skil 2x + 0,8 sn sersem (boss sersemlemez).
  - **Jeneratör ve menü:** şarj ve takviye yalnız halkada işler, dışarıda birikim korunur (HUD "HALKAYA DÖN"). İstasyon panelinde 4. kart `G`, baştan açık (menü `OrmanGecidi/13`); sonuç başlığı "Orman Geçidi".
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
- `SimulasyonDogrulama`: **210/210** (eski 194 + 16 yeni; Unity + `dotnet`). `OrmanAdilDogusVeDalgaAkisiTesti` gezgini yeni halka kuralı için kuşatmada jeneratöre döner; beklenen değerler aynı.
- Play Mode (menü `OrmanGecidi/14`): Console **0 hata**, üç sahnede bozuk materyal 0; pusu 5 → 10 hasar, 0,80 sn sersem; menüden kart + bilet ile Orman açıldı, `CamSera_Savas` da açıldı. Çalılar +8 bin üçgen.
- Kareler: `GorselKanit/Faz1/` (2 adet). Böceklerin yeri kare için sahnelendi; gizlenme, arama, uyku ve pusu oyunun kendisi.
- Pusu/hışırtı sesi, çan ve perde **kulakla dinlenmedi**; çalı, uyku ve pusu dengesi **elle oynanmadı**; 4 kartlı İstasyon paneli yalnız ölçüyle denetlendi, **gözle bakılmadı**; telefonda **denenmedi**.

## Gerçek Eksikler
- `Assets/Glowbite/Materials/` içindeki 6 eski materyal (`Mat_Bit25D`, `Mat_Mira25D`, `Mat_Sera{Agac,Fener,Kemer,Yaprak}`) ilk kurulumdan beri depoda olmayan bir shader'a bağlı; hiçbir sahne veya prefab kullanmıyor.
- **Orman Geçidi:** ilk üç dalga, Koşucu'nun 0,35 sn uyarısı ve sürü dengesi elle ayarlanmadı.
- **Sınıf ve fener dengesi elle oynanmadı:** arkadan gelen böcek 1,2 birime girmeden vurulamaz. Orman dışındaki sahnelerde tüfek, asa ve eldiven kodla üretilen yer tutucu; ana menüdeki Mira sınıftan bağımsız hep çekiç taşır. Sınıf skil ikonları Blink paketine bağlı. `Vfx_Isabet/Sparks` parçacığında boş materyal yuvası var (Tur 3 paketi).
- **Diğer PC:** `Assets/KayKit/` commit edilmedi; karakter, silah ve kasa **dokuları** oradan okunur, klasör yoksa Orman karakterleri beyaz görünür (mesh ve klipler repoda). KayKit ve Alien Bugs klasörleri kopyalanıp menü `OrmanGecidi/1` çalıştırılmalı (`OrmanBocekler.asset`, paketten türediği için `.gitignore`'da). depo herkese açık olduğundan Asset Store paketleri push edilmedi. Sahne için `Cosmic Retro Greenhouse Demo`, `3D Mini Garden Props`, `FREE Hand Painted Texture Pack`, `Alien Bugs 01/24/39`; Tur 3 için `Free Slash VFX`, `Hit Impact Effects` (Travis), `Free Quick Effects Vol 1` (Gabriel Aguiar), `Zap VFX URP` (Vefects), `Bow and Hammer Sound Effects` (yalnız yay/iğne atışı ve seviye sesi), `FREE Casual GUI` Asset Store'dan aynı yola içe aktarılmalı; yoksa duvar/bitki/zemin eksik görünür, düşmanlar eski yer tutucuya döner, efekt/ses/ikon bağları boş kalır. Bu PC'deki paket `.meta`, `Packages/` ve TMP font değişiklikleri commit edilmedi.
- Adım 3 dengesi elle oynanmadı; başlangıç zorlaştı (Pırpır yok, yay dar). Sürü Bağı dengesi de oynanmadı. `Editor/Savas06PlayModeKanit.cs` hâlâ çekiç yankısı arar; kanıt aracı güncel değil. Kayıt noktası yalnız koşu açıkken geçerlidir; ana menüye dönünce veya uygulama kapanınca silinir.
- CamSera'da kasa yer tutucu (boyalı sandık), böcek yuvası modelsiz. Tüküren'in CamSera modeli, üç yeni düşmanın sesi yok; Bit ve Tokmak eski modelde. `Savas06CamSeraKurucu.Lit` ışıma anahtarı URP doğrulamasında siliniyor (cam/yaprak ışıması etkisiz; düşmanlarda düzeltildi). Mobil gölge maliyeti ölçülmedi. 10. dalgada Makaracı yerine Tokmak gelir. Yeni düşman dengesi (tutma mesafesi, hızlar, bekleme süreleri) elle ayarlanmadı; Tüküren ve Anaç kısa dokunma önceliğine dahil değil.
- A ve I aynı sahne, düşman ve müzikle oynanır; tema prefab'ları ve elle denge yok. Müzik parçası yok; "Müzik ve ortam" sürgüsü yağmur sesini ayarlıyor. Paket B fiyat/ödül dengesi elle oynanarak ayarlanmadı. Jeneratörde 6'lı ödül seçimi (vizyon §2) yok; tek jeneratör. Kuşatma ve halka dengesi elle ayarlanmadı.
- Jeneratör, ödül ve tehlike efektleri hâlâ ilkel mesh; model yuvaları boş. İkonlar ve parşömen kodla üretilen düz dokular. `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" kodda yok; "fazla XP taşınmaz" yalnız 4. ve 5. dalgada uygulanır. P3, P5 ve MP dışı birleşimler kodlanmadı. Sıra 1 yollarının ve Tohum Yayı'nın dengesi elle oynanmadı; yeteneklere özel ses yok (mevcut isabet/atış sesi).
- Fiziksel Android, MP4, performans ölçümü, hakem ajanları çalıştırılmadı. `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
1–10. dalgayı telefonda dört sınıfla elle oynayıp denge ve okunurluk ayarı (skiller, altı yol, kuşatma, Tokmak, yeni düşmanlar).

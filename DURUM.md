# Son durum
## Son Çalışan Motor
Antigravity (2026-12-25). Unity `6000.7.1f1`, URP.
## Son Commit
`OrmanGecidi: Yükseltme Ağacı Adım 2 — Koşu Başı Yan Silah Seçimi ve Dönen Fenerler` (hash: `git log -1`)

## Tamamlananlar
- **Yükseltme Ağacı Adım 2 (Ateş yolu/tepkime/gece kuralı yok):**
  - **Koşu Başı Yan Silah Seçimi (`YanSilahlar.cs`, `KaliciIlerleme.cs`, `OyuncuProfili.cs`, `SektorHaritasi.Sefer.cs`, `DalgaSavasSimulasyonu*.cs`, `AnaMenuV2Kontrolcu.cs`, `ArayuzPanelKurucu.cs`, `ArayuzV3VarlikUretici.cs`):** `AnaMenu` Atölye içinde obsidyen + antika pirinç dilinde 3 yan silah seçimi (`Yay Bıçağı`, `Cep Kulesi`, `Dönen Fenerler`). Seçilen yan silah `OrmanGecidi_Savas`'ta aktif başlar (evrime 2 kart kalır); diğer 2 yan silahın kartları teklif havuzundan ve yenilemeden çıkar. `KayittanDevam` çiftleme koruması eklendi; `CamSera_Savas` eski teklif düzeni korundu.
  - **Dönen Fenerler & Fener Çemberi (`DalgaSavasSimulasyonu.DonenFener.cs`, `YetenekGorunumu.DonenFener.cs`, `VurusIsiklari.Yukseltme.cs`, `KartMetni.cs`, `KartOnizleme.cs`, `KartSecimGorunumu.cs`, `TasarimVerisi/{kartlar,dallar,kurallar}.json`):** Çevrede 2 küçük pirinç-amber fener döner (temas hasarı `16`, hafif itme). 3 kart: `F2` Üçüncü Fener (`3` fener, `20` hasar), `F3` Geniş Yörünge (`+0,7 m`, `+%35` hız), `F4` İten Işık (`1,4 m` güçlü itme + asit birikintisi sinerjisi). 3 fener kartında **Fener Çemberi** evrimi açılır (4,5 sn'de bir dışa fırlayıp sürüyü süpürür + 1 sn `EvrimSeridi` töreni).
  - **Görsel & Bütçe:** 0 `Point Light`, fener başına tek `MeshRenderer` (2 alt-meshli koyu pirinç kafes + sıcak altın-amber çekirdek, kırmızı-turuncu yok), izler `VurusIsiklari` tek mesh'inde. `KartMetni.cs` 32/32 kısa cümle + altın sayı; `KartOnizleme.cs` canlı madalyon önizlemesi; `UI_Oyma_YanFener.png` 7. dal ikonu bağlandı.
- **Yükseltme Ağacı Adım 1 (28 kart hissi, `EvrimSeridi.cs`, VFX havuzu):**
  - 28 kart kısa metin + canlı madalyon önizlemesi + ilk 3 sn tepkileri + seviyeyle büyüyen `Cep Kulesi`/`Yay Bıçağı`/`Pırpır`; `timeScale` durmadan ~1 sn evrim töreni; `Tokmak` patlaması + ödül sandığı + hasar/iz/halka/XP havuzları.
- **Atış & kahramanlar (menü `8`):** `AtisKilidi` gövde/fener/oku tek hedefe bağlar; Eldiven = dövmeli `Barbarian`, Sopa = `Knight`, Tüfek = `Ranger`, Asa = `Mage`.
- **Denge (`DalgaSavasSimulasyonu.Karsilasma.cs`):** Bit/Kazıcı sayısı +%47–50, 1–2 vuruşta ölür; üç evre (sürü, karışık, sıkışma); zincir x5+ +%10 saldırı, +%6 yürüyüş hızı; uzak sürü sahadan kalkar, dönünce geri gelir.
- **Kart ekranı, ince HUD, jeneratör & vuruş hissi (menü `23`):** obsidyen + pirinç kartlar, raptiye, cam HUD, gecikmeli can izi, pasif noktaları, XP şeridi; çekirdek kalkışı, ezilme, geri sekme, 28–35 ms duraklama (`DECISIONS.md` 13).
- **Savaş Ritmi & Aksiyon Paketi (`DalgaSavasSimulasyonu.Aksiyon.cs`):** dört sınıf pasifi, kuşatma akını ve `KusatmaSeridi.cs`, Pırpır (`FenerRuhuGorunumu.cs`), Dikenli ve Karanlık Güve.
- **Faz 3A "Gerilim, İklim ve Ertesi Gün" (`DalgaSavasSimulasyonu.Gerilim.cs`, menü `19`):** İntikam Böceği (+25 Polen, +20 can), Gece Avcısı (75 sn karanlıkta), `OrmanIklimi.cs`.
- **Faz 2B "Çevre Silahları ve Keşif" (`DalgaSavasSimulasyonu.Cevre.cs`, menü `16`):** 3 asit, 2 yaylı mantar, çöken köprü; lanetli sandık, gizli köşe.
- **Faz 2A "Yürünen Büyük Dünya" (`SektorHaritasi.OrmanSeferi`, menü `2`):** 36×86 şerit, 4 kat, 2 jeneratör, güvenli ışık halkası ("IŞIKTAN DEVAM").
- **Faz 1 "Gizlen ve Uyan" (`DalgaSavasSimulasyonu.Gizlenme.cs`):** çalıda gizlenme, uyuyan böcekler, pusu vuruşu.
- **Bağımlılık turu:** Altın Ateşböceği ve zincir sayacı (`ZincirSayaci.cs`).
- **Önceki:** gerçek CC0 SFX, XP fışkırma, kart töreni, kuşatma gerilimi; Tur 1–10 (Cam Sera, dört sınıf, fener konisi, low-poly, arayüz V3, Paket B/C).

## Doğrulama
- `SimulasyonDogrulama`: **286/286** (`csc.dll` + `net10.0` ref **286/286** ve Unity menü `27` **286/286**). `KartMetni.Uyusmayan() == null` (**32/32 uyumlu**).
- Play Mode (menü `27`, `GorselKanit/YukseltmeTur2/` 2 kare gözle incelendi):
  - **Kare 1 (`Kare1_AnaMenuYanSilah.png`):** `AnaMenu` Atölye içinde 3 obsidyen-pirinç yan silah kartı (`Dönen Fenerler` seçili); onay rozeti çakışması düzeltilip yeniden yakalandı.
  - **Kare 2 (`Kare2_DonenFenerAksiyon.png`):** `BASLANGIC: yanSilah=DonenFenerler, F1=True, F_seviye=1, donenAdet=2`, `TEKLIF: K1,N1,P1, yabanciYanSilah=False`, `KARE2: AnaDal=F, FenerCemberi=True, adet=3, firlama=True, anlikR=4,64, evrimSeridi=True, timeScale=1,00`, `BITTI hata=0`. 3 pirinç-amber fener sıcak altın izlerle sürüyü süpürüyor, kırmızı-turuncu yok.
- Bütçe (`Temp/OrmanRapor.txt`): **118.350 üçgen** (<130 bin), **115 çizici** (<120), **2 nokta ışık** (<=2), **0 bozuk materyal**, Console **0 hata**.
- `CamSera_Savas` regresyon: Play Mode **0 hata**; `YanSilahSecimiAktif=False, DonenFenerAktif=False, YayBicagiAktif=False`. Menü `15` ve `17` bu turda **çalıştırılmadı**. Telefonda **ölçülmedi**.

## Gerçek Eksikler
- **İlk Yayın Yükseltme Ağacı Adım 2:** `Dönen Fenerler` dengesi ve asit sinerjisi elle uzun oynanışta denenmedi (yalnız simülasyon testi ve kısa Play Mode kanıtı). `Kare1` yeniden çekildikten sonra `AnaMenu`'deki 3 yan silahın dokunmayla geçişi yalnız API üzerinden test edildi.
- **Adım 1:** Yeni evrim/boss sesleri elle dinlenmedi; uzun oynanışta gözle incelenmedi.
- **Yeni sürü dengesi, evreler, kombo akışı ve Faz 3A/2B** elle oynanmadı; sürünme geçidi (`DECISIONS.md` 12) kodlanmadı.
- `Assets/Glowbite/Materials/` içindeki 6 eski materyal ilk kurulumdan beri depoda olmayan bir shader'a bağlı; hiçbir sahne veya prefab kullanmıyor.
- **Diğer PC:** `Assets/KayKit/` commit edilmedi; karakter/silah/kasa dokuları oradan okunur. Asset Store paketleri (`Alien Bugs`, `Cosmic Retro Greenhouse Demo`, `3D Mini Garden Props`, `FREE Hand Painted Texture Pack`, VFX/SFX/GUI) push edilmedi (`OrmanBocekler.asset` `.gitignore`'da). Bu PC'deki paket `.meta`, `Packages/` ve TMP font değişiklikleri commit edilmedi.
- `Editor/Savas06PlayModeKanit.cs` güncel değil. Kayıt noktası yalnız koşu açıkken geçerlidir.
- CamSera'da kasa yer tutucu, böcek yuvası modelsiz; müzik parçası yok; mobil gölge maliyeti ölçülmedi; fiziksel Android/MP4/hakem ajanları çalıştırılmadı. `GorselKanit/` Git'te yok.

## Sıradaki 1 Adım
İlk Yayın Yükseltme Ağacı Adım 3 veya dört sınıfla üç yan silahın telefonda elle oynanış/denge/FPS testi.

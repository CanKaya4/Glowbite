# Son durum

## Son Çalışan Motor
Claude Code (2026-12-23). Unity `6000.7.1f1`, URP.

## Son Commit
`Uc yeni dusman: Tukuren, Kazici, Anac`  (hash: `git log -1`)

## Tamamlananlar
- **Üç yeni düşman (6–8. dalga):** Tüküren 22 can: 1 sn şişme, hedef halkası oyuncuyu izler, atışta son konuma kilitlenir, 0,9 sn uçuş, 10 hasar, kesik geliş çizgisi. Kazıcı 30 can: toprak altında vurulamaz; 1,1 sn kilitli mercan halka, çıkışta 12 hasar, 1 sn bekler (kaçana 6 sn sonra olduğu yerden çıkar). Anaç 45 can: 3 titreşim / 3 sn, 2 Bit (en çok 4 canlı); yavru XP ve Polen vermez. Damla, Kazıcı ve Koşucu vuruşları en az 0,6 sn aralıklı. Kod: `DalgaSavasSimulasyonu.YeniDusman.cs`, `OzelDusmanGorunumu.cs`, `AsitDamlaGorunumu.cs`, `NoktaUyarisi.cs`; veri: `kurallar.json` → `spitter/burrower/broodmother`. Model yuvaları: `ModelYuvalari` → `tukurenPrefab`, `kaziciPrefab`, `anacPrefab`. Boşken Koşucu x0,85 / Bit x1,35 / Kabuk x1,2 ve renkli ayak halkası.
- **Adım 3 (evrim, teklif, nişan):** M1 artık 2,4 m / 120° yay (M2: 3,1 m / 150°), P1 Pırpır'ı sahaya indirir (koşu başında yok), P2'nin +%25 hasarı kalktı. Hilal: 3 M kartı, her 3. yay 360°. İkiz Darbe: her 2. Yay Bıçağı, 0,25 sn sonra %55 (30→17), çekiçten ve yankıdan doğmaz. Sürü Bağı: 3 P kartı, her 4. Pırpır saldırısında yavru ikinci hedefe %60 (14→8); ayrı model yok, nane iz. Teklif: sabit/aktif yol > kurtarma (4. seçim, ilerideki M/P) > can <%35 savunma > evrim açan > farklı dal > Pırpır; kartta SABİTLE rozeti ve "Hilal / Sürü Bağı / İkiz Darbe açılır". Çekiç ve yay kalabalığa, iğne tehlikeliye (titremesiz), Pırpır sağlam Kabuk arkasına. Kod: `DalgaSavasSimulasyonu.Evrim/.Teklif/.Nisan.cs`; veri: `kurallar.json` → `blade/evolution/draft/targeting`.
- **Fide Tezgâhı Adım 2 (Dalga 4–10):** koşu = 5 dalgalık ilk durak + bölümün kendi dalgaları (R 10, A 11, I 12). 4. dalgada bakır eşik 25 sn'lik kuşatmayı başlatır; sayaç uzaklaşınca durmaz, sürü yuvalardan akar, 4 sn geciken oyuncuya yön oku çıkar. Son 5 sn üç bakır hat parlar; boşalınca hattaki Bit ölür, Koşucu ve Kabuk 1 sn sendeler, Kabuk zırhı 3 sn kırılır, boss etkilenmez. Tek kart verilir (biriken XP aynı pencerede harcanır), sağ kalanlar 5. dalgaya geçer.
- **Tokmak (5. ve son dalga):** iç çember 3,4 birim (1 sn uyarı, 14) → 1,2 sn sonra 9,5 birime yayılan dış halka (14) → 2 sn açık sırt; uzakta hücum sürer. Düşünce küçükler çekilir, kart, tam can ve 6. dalga kaydı gelir.
- **Kayıt noktası:** yenilgide `6. DALGADAN DEVAM` veya `YENİ KOŞU`. Sandık, kasa, yenileme hakkı ve ödenmiş Polen geri gelmez; derecelide kayıt yok. Kod: `DalgaSavasSimulasyonu.SektorAkisi.cs`, `BakirHatGorunumu.cs`; veri: `kurallar.json` → `siege`, `boss.ring*`; `fide_tezgahi.json` → `copper*`, `siegeWave`, `extraWaves`.
- **Fide Tezgâhı (Dalga 1–3 çekirdeği):** 26x32 birim harita, iki saksı adası çevresinde iki geniş dönüş + doğu cebi; kapı yok. Düşmanlar yalnız görüş dışı 12 girişten veya titreşen 4 yuvadan gelir, ilk temas ≥ 1,5 sn, güvenli kaynak yoksa bekler; akış alanıyla engelleri dolanır. Koşucu 0,85 sn hat + sabit hızlı hamle, çarpınca 1 sn sersem. Kabuk önden %35 az hasar alır, yavaş döner; Pırpır arkasına dolanır. Kırmızı kasa: 0,6 sn fitil, 2,5 birim, 45 hasar + itme, Mira'ya zararsız, zincirleme. Elit düşmana/kasaya kısa dokunuş 2 sn öncelik. Veri: `fide_tezgahi.json` (harita kodda `SektorHaritasi.cs`), `kurallar.json` → `runner/shell/crate/fairSpawn/focus`; kod: `AkisAlani.cs`, `DalgaSavasSimulasyonu.Dogus.cs/.Kasa.cs`, `SektorGorunumu.cs`, `UyariHatti.cs`.
- **Joystick:** dokunulan yerde doğar, 6 dp ölü alan, 48 dp tam hız, merkez parmağı izler; dinlenmede gizli, kalkınca yürüyüş durur.
- **Arayüz V3:** gece camı + parşömen + pirinç ayraç + çentikli bilet dili. Zafer/Düştü (döküm satırları, yeni bölüm rozeti), Atölye (ikonlu silah kartı, 5'li pip), Profil (kimlik, 2x2 ölçü, ilerleme), Sera/İstasyon (ortak aktif/kilitli kart). Paneller artık sahneye kayıtlı; menüler `13` (AnaMenu) ve `14` (sonuç). Kod: `Editor/ArayuzV3VarlikUretici.cs`, `ArayuzPanelKurucu.cs`, `SonucPaneliKurucu.cs`; `SonucGorunumu.cs`, `DurumKarti.cs`, `ProfilPaneli.cs`.
- **Paket C:** 3 bölüm (R Cam Sera 5 dalga; A Kızıl Bahçe 6 dalga, can x1,25, hız x1,08, Polen x1,25; I Kutup Hattı 7 dalga, x1,55 / x1,15 / x1,5). Zafer sonrakini açar; kayıtlı. Boss son dalga, ara dalgalar 4. düzeni tekrarlar. İstasyon sekmesinde seçim; bilet seçili bölümü başlatır. Derecelide çarpan yok. Veri: `kurallar.json` → `chapters`; kod: `Bolumler.cs`, `BolumPaneli.cs`; tema yuvası: `ModelYuvalari.temalar`.
- **Paket B:** zafer ve yenilgide Polen (dalga 8, 2 düşman 1, jeneratör 20, zafer 100), `PlayerPrefs` kaydı `glowbite.kalici` (başlangıç 0), sonuç ekranında döküm. Atölye: Hasar / Menzil+vuruş hızı / Can, 5 seviye (60-420). Sera: 3 yuva, tek etkin bonus (+10 can / mıknatıs / Polen %10). Derecelide uygulanmaz. Veri: `kurallar.json` → `meta`; kod: `KaliciIlerleme.cs`, `KaliciPaneller.cs`.
- **Arayüz paketi:** oturumda bir kez açılış ekranı (dokunuş veya 2,4 sn); ana menü + duraklatma için ortak Ayarlar (müzik/ortam, efekt, titreşim, az hareket, grafik; `PlayerPrefs`); Atölye üç ölçü; Sera boş yuvada yalnız artı. Kod: `Scripts/Sunum/ArayuzV2/` (açılış ve Ayarlar çalışma anında kurulur).
- **Sahne:** yalnız mevcut saksı/fener/sandık prefab'ları; menü `12` haritayı veriden kurar. Sahne menüleri: `Glowbite/GorselV2/09` (kart), `10` (jeneratör), `11` (ışık/Boss materyali), `12` (dekor, kamera, yuvalar).
- **Kamera:** ortografik, 48° eğim, 40° sapma, 13 birim, Mira'yı yumuşak ve tam takip; joystick yönü `HareketNiyeti.Dondur` ile hizalı.
- **Model yuvaları:** sahnede `ModelYuvalari` → `duvarPrefab`, `zeminPrefab`, `jeneratorPrefab`, `bossPrefab`, `kasaPrefab`, `yuvaPrefab`. **Önceki:** Milestone 01 `AnaMenu.unity`, Milestone 02 `CamSera_Savas.unity`; vuruş hissi, hasar sayıları, kart seçimi, XP/seviye, koşu sonu.

## Doğrulama
- `SimulasyonDogrulama`: **110/110 geçti** (`dotnet` ve Unity); 8 yeni test. 6–10. dalga veri testi artık yeni türleri birebir bekler.
- Play modunda yeni düşmanlar (kodla 8. dalgaya gelinip yerleştirildi, temas hasarı kısmen kapalı; Console 0 hata): tek karede Tüküren halkası/çizgisi, Anaç titreşimi, Kazıcı halkası görüldü; 4 yavru doğdu. Uçan damla, Kazıcı'nın toprak altı yürüyüşü ve çıkışı karede **incelenmedi**; elle oynanmadı.
- Play modunda Adım 3 (kodla sürüldü, Console 0 hata): kart paneli karesi (rozet, "Hilal açılır"), pin tıklaması, Hilal halkası karesi, P1 öncesi/sonrası Pırpır, 3 yay. Sürü Bağı: kart ipucu ve yavru izi karede görüldü, gerçek olay akışı izi üretti. İkiz Darbe efekti karede **incelenmedi**; elle oynanmadı.
- Play modunda Fide Tezgâhı 1–3 (1080x2400): dokunmayla sürükleme, bırakma, öncelik; hamle hattı, fitil, yuva, Pırpır dolanması karede görüldü.
- Play modunda Adım 2 (Console 0 hata; dalgalar kodla ilerletildi, temas hasarı kapalı): kuşatma uzaktayken sürdü, tek kart, Tokmak, 6. dalga kaydı 125/125 can, yenilgi +80 Polen, `6. DALGADAN DEVAM` tıklaması çalıştı. Karede görüldü: bakır hat, iki halka, can barı, kesik Koşucu çizgisi, yenilgi paneli. Karede **incelenmedi**: yön oku, hat boşalması, aydınlanma, kırık zırh yayı, `FENER %` yazısının hat üstüne alınması. Elle bir Kutup Hattı koşusu 12/12 bitti ama 4. dalgaya kodla geçildi ve ~90 sn düşman hasarı kapalıydı; denge kanıtı sayılmaz.
- Play modunda Paket C: İstasyon kart metinleri, kilit/seçim, Kızıl Bahçe koşusu `DALGA 1/6`; Console 0 hata/uyarı. Görsel kare ve dokunma denenmedi. Paket B: satın alma, yuva seçimi, koşu başı can/hasar, zafer ve yenilgi kaydı (düşmanlar kodla elendi, elle oynanmadı).
- Arayüz V3: 58/58 (Unity içinde), Console 0 hata/uyarı. 9:16 kare: Zafer, Düştü, Atölye, Profil, Sera, İstasyon; taşma yok. Sonuç karesi panel doğrudan doldurularak alındı (koşu oynanmadı). İstasyon seçimi ve silah değişimi kodla tıklandı; satın alma, sera seçimi ve sonuç butonları tıklanmadı. 9:20 kare, dokunarak gezinme ve cihazda titreşim **denenmedi**.

## Gerçek Eksikler
- Adım 3 dengesi elle oynanmadı; başlangıç zorlaştı (Pırpır yok, yay dar). Sürü Bağı dengesi de oynanmadı.
- `Editor/Savas06PlayModeKanit.cs` hâlâ çekiç yankısı arar; kanıt aracı güncel değil.
- Kırmızı kasa ve yuva modelleri yer tutucu (boyalı sandık/saksı). Tüküren/Kazıcı/Anaç modeli ve sesi yok. 10. dalgada Makaracı yerine Tokmak gelir. Yeni düşman dengesi (tutma mesafesi, hızlar, bekleme süreleri) elle ayarlanmadı; Tüküren ve Anaç kısa dokunma önceliğine dahil değil.
- Kayıt noktası yalnız koşu açıkken geçerlidir; ana menüye dönünce veya uygulama kapanınca silinir.
- A ve I aynı sahne, düşman ve müzikle oynanır; tema prefab'ları ve elle denge yok.
- Müzik parçası yok; "Müzik ve ortam" sürgüsü yağmur sesini ayarlıyor. Paket B fiyat/ödül dengesi elle oynanarak ayarlanmadı.
- Jeneratörde 6'lı ödül seçimi (vizyon §2) yok; tek jeneratör. Kuşatma ve halka dengesi elle ayarlanmadı.
- Jeneratör, ödül ve tehlike efektleri hâlâ ilkel mesh; model yuvaları boş.
- `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" kodda yok; "fazla XP taşınmaz" yalnız 4. ve 5. dalgada uygulanır.
- İkonlar ve parşömen kodla üretilen düz dokular.
- Cep Kulesi (E), Element (Z), K2-K5, N3-N5, P3, P5 ve MP dışı birleşimler kodlanmadı.
- Fiziksel Android, MP4, performans ölçümü, hakem ajanları çalıştırılmadı.
- `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
1–10. dalgayı telefonda elle oynayıp denge ayarı (Pırpır'sız açılış, yay, kuşatma, Tokmak, üç yeni düşman).

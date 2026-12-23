# Son durum

## Son Çalışan Motor
Claude Code (2026-12-23). Unity `6000.7.1f1`, URP.

## Son Commit
`Fide Tezgahi: genis harita, adil suru, Kosucu/Kabuk, patlayan kasa`  (hash: `git log -1`)

## Tamamlananlar
- **Fide Tezgâhı (Dalga 1–3 çekirdeği):** 26x32 birim harita, iki saksı adası çevresinde iki geniş dönüş + doğu cebi; kapı yok. Düşmanlar yalnız görüş dışı 12 girişten veya titreşen 4 yuvadan gelir, ilk temas ≥ 1,5 sn, güvenli kaynak yoksa bekler; akış alanıyla engelleri dolanır. Koşucu 0,85 sn hat + sabit hızlı hamle, çarpınca 1 sn sersem. Kabuk önden %35 az hasar alır, yavaş döner; Pırpır arkasına dolanır. Kırmızı kasa: 0,6 sn fitil, 2,5 birim, 45 hasar + itme, Mira'ya zararsız, zincirleme. Elit düşmana/kasaya kısa dokunuş 2 sn öncelik. Veri: `fide_tezgahi.json` (harita kodda `SektorHaritasi.cs`), `kurallar.json` → `runner/shell/crate/fairSpawn/focus`; kod: `AkisAlani.cs`, `DalgaSavasSimulasyonu.Dogus.cs/.Kasa.cs`, `SektorGorunumu.cs`, `UyariHatti.cs`.
- **Joystick:** dokunulan yerde doğar, 6 dp ölü alan, 48 dp tam hız, merkez parmağı izler; dinlenmede gizli, kalkınca yürüyüş durur.
- **Arayüz V3:** gece camı + parşömen + pirinç ayraç + çentikli bilet dili. Zafer/Düştü (döküm satırları, yeni bölüm rozeti), Atölye (ikonlu silah kartı, 5'li pip), Profil (kimlik, 2x2 ölçü, ilerleme), Sera/İstasyon (ortak aktif/kilitli kart). Paneller artık sahneye kayıtlı; menüler `13` (AnaMenu) ve `14` (sonuç). Kod: `Editor/ArayuzV3VarlikUretici.cs`, `ArayuzPanelKurucu.cs`, `SonucPaneliKurucu.cs`; `SonucGorunumu.cs`, `DurumKarti.cs`, `ProfilPaneli.cs`.
- **Paket C:** 3 bölüm (R Cam Sera 5 dalga; A Kızıl Bahçe 6 dalga, can x1,25, hız x1,08, Polen x1,25; I Kutup Hattı 7 dalga, x1,55 / x1,15 / x1,5). Zafer sonrakini açar; kayıtlı. Boss son dalga, ara dalgalar 4. düzeni tekrarlar. İstasyon sekmesinde seçim; bilet seçili bölümü başlatır. Derecelide çarpan yok. Veri: `kurallar.json` → `chapters`; kod: `Bolumler.cs`, `BolumPaneli.cs`; tema yuvası: `ModelYuvalari.temalar`.
- **Paket B:** zafer ve yenilgide Polen (dalga 8, 2 düşman 1, jeneratör 20, zafer 100), `PlayerPrefs` kaydı `glowbite.kalici` (başlangıç 0), sonuç ekranında döküm. Atölye: Hasar / Menzil+vuruş hızı / Can, 5 seviye (60-420). Sera: 3 yuva, tek etkin bonus (+10 can / mıknatıs / Polen %10). Derecelide uygulanmaz. Veri: `kurallar.json` → `meta`; kod: `KaliciIlerleme.cs`, `KaliciPaneller.cs`.
- **Arayüz paketi:** oturumda bir kez açılış ekranı (dokunuş veya 2,4 sn); ana menü + duraklatma için ortak Ayarlar (müzik/ortam, efekt, titreşim, az hareket, grafik; `PlayerPrefs`); Atölye üç ölçü; Sera boş yuvada yalnız artı. Kod: `Scripts/Sunum/ArayuzV2/` (açılış ve Ayarlar çalışma anında kurulur).
- **Milestone 01** `AnaMenu.unity`; **Milestone 02** `CamSera_Savas.unity` (3B Mira/Bit, V2 HUD, Kök Çekici).
- **Sahne:** yalnız mevcut saksı/fener/sandık prefab'ları; menü `12` haritayı veriden kurar.
- **Kamera:** ortografik, 48° eğim, 40° sapma, 13 birim, Mira'yı yumuşak ve tam takip; joystick yönü `HareketNiyeti.Dondur` ile hizalı.
- **Model yuvaları:** sahnede `ModelYuvalari` → `duvarPrefab`, `zeminPrefab`, `jeneratorPrefab`, `bossPrefab`, `kasaPrefab`, `yuvaPrefab`.
- **Boss Böcek** (5. dalga, kimlik `Tokmak`): 1,18x ölçek, kızıl kabuk, aura; yakında daire darbe, uzakta hat uyarılı hücum (1,1 sn, 24 hasar), ardından 1,2 sn açık sırt. Uyarı şekli vurulan alanla aynı. Üstte "BOSS BÖCEK • can" barı, giriş bannerı. Veri: `kurallar.json` → `boss`.
- **İğne tüfeği:** koddaki 7,2 / 0,36 sabitleri kaldırıldı; veri (6 / 0,4 / 12) kullanılıyor.
- **Önceki:** vuruş hissi, jeneratör/kapı, hasar sayıları, kart seçimi, XP/seviye, koşu sonu.
- Sahne menüleri: `Glowbite/GorselV2/09` (kart), `10` (jeneratör), `11` (ışık/Boss materyali), `12` (dekor, kamera, yuvalar).

## Doğrulama
- `SimulasyonDogrulama`: **75/75 geçti** (eski 58 değişmedi + 17 yeni; `dotnet` ve Unity içinde). 5 kural bilerek bozuldu, 5'i de testte yakalandı.
- Play modunda Fide Tezgâhı (1080x2400, Console 0 hata): sanal dokunmayla sürükleme, bırakma, öncelik; hamle hattı, fitil, yuva, Pırpır dolanması karede görüldü (Koşucu, Kabuk ve fitil kodla kuruldu). Koşucu sersemi, Kabuk zırh yayı, jeneratör ve boss yeni haritada Play'de **denenmedi**; elle tam koşu **oynanmadı**.
- Play modunda Paket C: İstasyon kart metinleri, kilit/seçim, Kızıl Bahçe koşusu `DALGA 1/6`; Console 0 hata/uyarı. Görsel kare ve dokunma denenmedi.
- Play modunda Paket B: satın alma, yuva seçimi, koşu başı can/hasar, zafer ve yenilgi kaydı (düşmanlar kodla elendi, elle oynanmadı).
- Play modunda: açılış, Sera/Atölye metinleri, ses düzeyi, render ölçeği, duraklatmadan Ayarlar denendi; `Unity_GetConsoleLogs` 0 hata.
- Arayüz V3: 58/58 (Unity içinde), Console 0 hata/uyarı. 9:16 kare: Zafer, Düştü, Atölye, Profil, Sera, İstasyon; taşma yok. Sonuç karesi panel doğrudan doldurularak alındı (koşu oynanmadı). İstasyon seçimi ve silah değişimi kodla tıklandı; satın alma, sera seçimi ve sonuç butonları tıklanmadı.
- 9:20 kare, dokunarak gezinme ve cihazda titreşim **denenmedi**.

## Gerçek Eksikler
- Kırmızı kasa ve yuva modelleri yer tutucu (boyalı sandık/saksı). Dalga 4+ yeni haritada yalnız bot ile koşuldu; elle denge yok.
- A ve I aynı sahne, düşman ve müzikle oynanır; tema prefab'ları ve elle denge yok.
- Müzik parçası yok; "Müzik ve ortam" sürgüsü yağmur sesini ayarlıyor. Paket B fiyat/ödül dengesi elle oynanarak ayarlanmadı.
- Jeneratörde 6'lı ödül seçimi (vizyon §2) yok; tek jeneratör. Denge elle oynanarak ayarlanmadı.
- `Docs/08_Boss.md` Tokmak çift halkası (14+14) kodda yok; tek daire (32) korunuyor.
- Jeneratör, ödül ve tehlike efektleri hâlâ ilkel mesh; model yuvaları boş.
- `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" ve "fazla XP taşınmaz" kuralları kodda yok.
- İkonlar ve parşömen kodla üretilen düz dokular.
- Cep Kulesi (E), Element (Z), K2-K5, N3-N5, P3, P5 ve MP dışı birleşimler kodlanmadı.
- P1 kartı "%15 güç" veriyor; `kartlar.json` P1'i pet'in sahaya inişi olarak tanımlıyor.
- Fiziksel Android, MP4, performans ölçümü, hakem ajanları çalıştırılmadı.
- `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
Fide Tezgâhı'nda telefonda veya fareyle dalga 1–5'i elle oynayıp yoğunluk ve kasa dengesini ayarlamak.

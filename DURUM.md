# Son durum

## Son Çalışan Motor
Claude Code (2026-12-23). Unity `6000.7.1f1`, URP.

## Son Commit
`Paket B: kalici kaynak, Atolye yukseltme, Sera bonusu` (hash: `git log -1`)

## Tamamlananlar
- **Paket B:** zafer ve yenilgide Polen (dalga 8, 2 düşman 1, jeneratör 20, zafer 100), `PlayerPrefs` kaydı `glowbite.kalici` (başlangıç 0), sonuç ekranında döküm. Atölye: Hasar / Menzil+vuruş hızı / Can, 5 seviye (60-420). Sera: 3 yuva, tek etkin bonus (+10 can / mıknatıs / Polen %10). Derecelide uygulanmaz. Veri: `kurallar.json` → `meta`; kod: `KaliciIlerleme.cs`, `KaliciPaneller.cs`.
- **Arayüz paketi:** oturumda bir kez açılış ekranı (dokunuş veya 2,4 sn); ana menü + duraklatma için ortak Ayarlar (müzik/ortam, efekt, titreşim, az hareket, grafik; `PlayerPrefs`); Atölye üç ölçü; Sera boş yuvada yalnız artı. Kod: `Scripts/Sunum/ArayuzV2/` (çalışma anında kurulur).
- **Milestone 01** `AnaMenu.unity`; **Milestone 02** `CamSera_Savas.unity` (3B Mira/Bit, V2 HUD, Kök Çekici).
- **Sahne:** kodla kurulan duvar/bordür/yol/kemer/dış fidelik kaldırıldı. Kenarlarda saksı, fener, sandık grupları; orta alan boş. Kuzey ışık tonu duruyor.
- **Kamera:** ortografik, 48° eğim, 40° sapma, 13 birim; joystick yönü `HareketNiyeti.Dondur` ile hizalı.
- **Model yuvaları:** sahnede `ModelYuvalari` → `duvarPrefab` (tek parça, uzunluk X, varsayılan 4), `zeminPrefab`, `jeneratorPrefab`, `bossPrefab`.
- **Boss Böcek** (5. dalga, kimlik `Tokmak`): 1,18x ölçek, kızıl kabuk, aura; yakında daire darbe, uzakta hat uyarılı hücum (1,1 sn, 24 hasar), ardından 1,2 sn açık sırt. Uyarı şekli vurulan alanla aynı. Üstte "BOSS BÖCEK • can" barı, giriş bannerı. Veri: `kurallar.json` → `boss`.
- **İğne tüfeği:** koddaki 7,2 / 0,36 sabitleri kaldırıldı; veri (6 / 0,4 / 12) kullanılıyor.
- **Önceki:** vuruş hissi, jeneratör/kapı, hasar sayıları, kart seçimi, XP/seviye, koşu sonu.
- Sahne menüleri: `Glowbite/GorselV2/09` (kart), `10` (jeneratör), `11` (ışık/Boss materyali), `12` (dekor, kamera, yuvalar).

## Doğrulama
- `SimulasyonDogrulama`: **55/55 geçti** (`dotnet` ve Unity içinde).
- Play modunda Paket B: satın alma, yuva seçimi, koşu başı can/hasar, zafer ve yenilgi kaydı (düşmanlar kodla elendi, elle oynanmadı).
- Play modunda: açılış, Sera/Atölye metinleri, ses düzeyi, render ölçeği, duraklatmadan Ayarlar denendi; `Unity_GetConsoleLogs` 0 hata.
- Görsel kare (9:16/9:20), dokunarak gezinme ve cihazda titreşim **denenmedi**.

## Gerçek Eksikler
- Müzik parçası yok; "Müzik ve ortam" sürgüsü yağmur sesini ayarlıyor. Paket B fiyat/ödül dengesi elle oynanarak ayarlanmadı.
- Jeneratörde 6'lı ödül seçimi (vizyon §2) yok; tek jeneratör. Denge elle oynanarak ayarlanmadı.
- `Docs/08_Boss.md` Tokmak çift halkası (14+14) kodda yok; tek daire (32) korunuyor.
- Jeneratör, kapı, ödül ve tehlike efektleri hâlâ ilkel mesh; model yuvaları boş. Kapının model yuvası yok.
- `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" ve "fazla XP taşınmaz" kuralları kodda yok.
- İkonlar ve parşömen kodla üretilen düz dokular.
- Cep Kulesi (E), Element (Z), K2-K5, N3-N5, P3, P5 ve MP dışı birleşimler kodlanmadı.
- P1 kartı "%15 güç" veriyor; `kartlar.json` P1'i pet'in sahaya inişi olarak tanımlıyor.
- Fiziksel Android, MP4, performans ölçümü, hakem ajanları çalıştırılmadı.
- `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
Akşam gelen 3B modelleri `ModelYuvalari` yuvalarına bağlayıp Play modunda bir koşu oynamak.

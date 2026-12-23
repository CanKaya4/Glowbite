# Son durum

## Son Çalışan Motor
Claude Code (2026-12-23). Unity `6000.7.1f1`, URP.

## Son Commit
`Paket 3: diyagonal kamera, sade sahne ve model yuvalari` (hash: `git log -1`)

## Tamamlananlar
- **Milestone 01** `AnaMenu.unity`; **Milestone 02** `CamSera_Savas.unity` (3B Mira/Bit, V2 HUD, Kök Çekici).
- **Sahne:** kodla kurulan duvar/bordür/yol/kemer/dış fidelik kaldırıldı. Kenarlarda saksı, fener, sandık grupları; orta alan boş. Kuzey ışık tonu duruyor.
- **Kamera:** ortografik, 48° eğim, 40° sapma, 13 birim; joystick yönü `HareketNiyeti.Dondur` ile hizalı.
- **Model yuvaları:** sahnede `ModelYuvalari` → `duvarPrefab` (tek parça, uzunluk X, varsayılan 4), `zeminPrefab`, `jeneratorPrefab`, `bossPrefab`.
- **Boss Böcek** (5. dalga, kimlik `Tokmak`): 1,18x ölçek, kızıl kabuk, aura; yakında daire darbe, uzakta hat uyarılı hücum (1,1 sn, 24 hasar), ardından 1,2 sn açık sırt. Uyarı şekli vurulan alanla aynı. Üstte "BOSS BÖCEK • can" barı, giriş bannerı. Veri: `kurallar.json` → `boss`.
- **İğne tüfeği:** koddaki 7,2 / 0,36 sabitleri kaldırıldı; veri (6 / 0,4 / 12) kullanılıyor.
- **Önceki:** vuruş hissi, jeneratör/kapı, hasar sayıları, kart seçimi, XP/seviye, koşu sonu.
- Sahne menüleri: `Glowbite/GorselV2/09` (kart), `10` (jeneratör), `11` (ışık/Boss materyali), `12` (dekor, kamera, yuvalar).

## Doğrulama
- `SimulasyonDogrulama`: **50/50 geçti** (`dotnet`; 3 yeni test: joystick, dalga akışı, Boss darbesi). Unity içinde test paketi bu tur çalıştırılmadı.
- Unity derlemesi ve Play modunda Boss dalgasına atlama: `Unity_GetConsoleLogs` 0 hata; Boss barı "420/420".
- Kamera tek karede kontrol edildi (Play dışı, HUD'suz). Joystick yönü ve Boss hücumu elle oynanarak **doğrulanmadı**.

## Gerçek Eksikler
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

# Son durum

## Son Çalışan Motor
Claude Code (2026-12-23). Önceki: Antigravity. Unity `6000.7.1f1`, URP.

## Son Commit
`XP toplama ve seviye atlama akisi geri getirildi` (hash: `git log -1`)

## Tamamlananlar
- **Milestone 01** `AnaMenu.unity`; **Milestone 02** `CamSera_Savas.unity` (3B Mira/Bit, V2 HUD, Kök Çekici).
- **Görev 09:** 3 parşömen kart (`KartSecimGorunumu`), koşu başı 1 `Yenile` (derecelide gizli), 180 ms koruma, 0/35/70 ms giriş, 0.965 basış.
- **XP hatası düzeltildi:** Görev 09 commit'i mıknatıs/toplama döngüsünü silmişti; `XpKristalleriniTopla` ile geri geldi. Yarıçap 2,8 m (`kurallar.json magnet`).
- Kart havuzu 11 kart (K1, N1-N2, P1-P2-P4, M1-M5), ön koşullar `kartlar.json` ile testle kilitli.
- İkiz Darbe baştan açık değil; M ≥3 + P ≥2 ile açılır, ilk imza kilitlenir.
- Sahne paneli menüsü: `Glowbite/GorselV2/09 Kart Panelini Yenile`; kanıt: `09 Kart Secimi Kaniti (Play Mode)`.

## Doğrulama
- `SimulasyonDogrulama`: **31/31 geçti** (Unity dışında `dotnet`); yeni test gerçek toplama → seviye 2 → 3 kart.
- Unity yenileme sonrası konsolda 0 hata; `XpDolgu` (Filled) ve `KartSecimPaneli` sahnede bağlı.

## Gerçek Eksikler
- Düzeltme Play modunda elle oynanarak denenmedi (panel açılışı ve bar dolumu görsel olarak doğrulanmadı).
- `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" ve "fazla XP taşınmaz / temizleme darbesi" kuralları kodda yok.
- İkonlar ve parşömen kodla üretilen düz dokular; referanstaki boyalı ikon/başlık sanatı yok.
- Cep Kulesi (E), Element (Z), K2-K5, N3-N5, P3, P5 ve MP dışı birleşimler kodlanmadı.
- P1 kartı "%15 güç" veriyor; `kartlar.json` P1'i pet'in sahaya inişi olarak tanımlıyor (pet baştan sahada).
- Fiziksel Android, MP4, hakem ajanları çalıştırılmadı.
- Eski `VerticalSlice3DKurucu` yeni panele bağlandı, menüsü çalıştırılmadı.
- Milestone 02 eksikleri sürüyor: VFX karesi yenilenmedi, performans ölçülmedi.
- `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
Kullanıcı Play modunda bir koşu oynayıp XP barını, kartları ve İkiz Darbe'nin kartla açılmasını onaylasın.

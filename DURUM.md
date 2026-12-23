# Son durum

## Son Çalışan Motor
Claude Code (2026-12-23). Önceki: Antigravity. Unity `6000.7.1f1`, URP.

## Son Commit
`Gorev 09: parsomen seviye secim kartlari ve Yenile` (hash: `git log -1`)

## Tamamlananlar
- **Milestone 01** `AnaMenu.unity`; **Milestone 02** `CamSera_Savas.unity` (3B Mira/Bit, V2 HUD, Kök Çekici).
- **Görev 09:** 3 parşömen kart (`KartSecimGorunumu`), koşu başı 1 `Yenile` (derecelide gizli), 180 ms koruma, 0/35/70 ms giriş, 0.965 basış.
- Kart havuzu 11 kart (K1, N1-N2, P1-P2-P4, M1-M5), ön koşullar `kartlar.json` ile testle kilitli.
- **Davranış değişti:** İkiz Darbe artık baştan açık değil; M ≥3 + P ≥2 ile açılır, ilk imza kilitlenir.
- Sahne paneli menüsü: `Glowbite/GorselV2/09 Kart Panelini Yenile`; kanıt: `09 Kart Secimi Kaniti (Play Mode)`.

## Doğrulama
- `SimulasyonDogrulama`: **30/30 geçti** (Unity dışında `dotnet`).
- Play modu `GorselKanit/Secim09/davranis.txt`: 5/5 (koruma, Yenile, seçim, birleşim teklifi); Unity derlemesi temiz.
- 9:16 ve 9:20 kareleri gözle incelendi (tuval geçici olarak kameraya bağlanarak alındı, Overlay değil).

## Gerçek Eksikler
- İkonlar ve parşömen kodla üretilen düz dokular; referanstaki boyalı ikon/başlık sanatı yok.
- Cep Kulesi (E), Element (Z), K2-K5, N3-N5, P3, P5 ve MP dışı birleşimler kodlanmadı.
- P1 kartı "%15 güç" veriyor; `kartlar.json` P1'i pet'in sahaya inişi olarak tanımlıyor (pet baştan sahada).
- Seviye atlama gerçek oynanışta XP ile elle denenmedi; fiziksel Android, MP4, hakem ajanları çalıştırılmadı.
- Eski `VerticalSlice3DKurucu` yeni panele bağlandı, menüsü çalıştırılmadı.
- Milestone 02 eksikleri sürüyor: VFX karesi yenilenmedi, performans ölçülmedi.
- `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
Kullanıcı Play modunda bir koşu oynayıp kartları ve İkiz Darbe'nin kartla açılmasını onaylasın.

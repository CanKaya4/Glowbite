# Son durum

## Son Çalışan Motor
Claude Code (2026-12-23). Unity `6000.7.1f1`, URP.

## Son Commit
`Vurus hissi, sera kapisi, sok dalgasi ve cekic dengesi` (hash: `git log -1`)

## Tamamlananlar
- **Milestone 01** `AnaMenu.unity`; **Milestone 02** `CamSera_Savas.unity` (3B Mira/Bit, V2 HUD, Kök Çekici).
- **Vuruş hissi:** 140° yay (120 ms, dış kenar = menzil), 80 ms beyaz parlama, geri itme (simülasyonda), vurulan böcekte 30 ms yerel tutma (`timeScale` yok), isabette mikro sarsıntı; ölen böcek savrulup küçülür.
- **Okunabilirlik:** küçük, saçılan, süzülen hasar sayıları; üst-orta `HudBanner` (kapı ve ödül).
- **Jeneratör/kapı:** dolumla yoğunlaşan halka ve ışık havuzu; dolunca hasarsız şok dalgası; cam/pirinç sera geçidi açılır; kuzeyde tek seferlik 6 XP ödülü. Kart paneli 0,8 sn sonra açılır.
- **Denge:** çekiç `kurallar.json` ile aynı (26 hasar, 2,2 menzil, 0,85 sn); İkiz Darbe yankısı 14. Yeni veri: `combat.knockback`, `generator.shock*/reward*`.
- **Önceki:** kart seçimi ve `Yenile`, XP/seviye, koşu sonu ve Tekrar Oyna sıfırlaması.
- Sahne menüleri: `Glowbite/GorselV2/09` (kart paneli), `10` (jeneratör).

## Doğrulama
- `SimulasyonDogrulama`: **42/42 geçti** (`dotnet` ve Unity içinde).
- `Unity_GetConsoleLogs`: 0 hata.
- Play modu (oyuncu ve şarj reflection ile ayarlandı), tek kare: banner, açılan kapı, ödül işareti okunuyor.
- Yay, parlama, itme, hitstop, sarsıntı ve hasar sayıları hareket halinde **görsel olarak doğrulanmadı**.

## Gerçek Eksikler
- İğne tüfeği `kurallar.json` ile uyumsuz: kodda menzil 7,2 / 0,36 sn, veride 6 / 0,4.
- Jeneratörde 6'lı ödül seçimi (vizyon §2) yok; tek jeneratör. Denge elle oynanarak ayarlanmadı.
- Jeneratör ve kapı ilkel mesh; 3B model yok. Kapı dekor engelleriyle hizalanmadı.
- Zafer ekranı Play modunda doğrulanmadı.
- `Docs/09_Secimler.md` "dalga sonunda kalan parçalar toplanır" ve "fazla XP taşınmaz" kuralları kodda yok.
- İkonlar ve parşömen kodla üretilen düz dokular.
- Cep Kulesi (E), Element (Z), K2-K5, N3-N5, P3, P5 ve MP dışı birleşimler kodlanmadı.
- P1 kartı "%15 güç" veriyor; `kartlar.json` P1'i pet'in sahaya inişi olarak tanımlıyor.
- Fiziksel Android, MP4, performans ölçümü, hakem ajanları çalıştırılmadı.
- `GorselKanit/` Git'te yok, yalnız bu PC'de.

## Sıradaki 1 Adım
Kullanıcı Play modunda bir koşu oynayıp vuruş hissini, çekiç menzilini ve kapı akışını onaylasın.

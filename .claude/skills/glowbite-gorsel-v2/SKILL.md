---
name: glowbite-gorsel-v2
description: "Glowbite'ta UI ekranı, HUD, kart, buton, animasyon, VFX veya yerel 3B model eklerken ya da düzenlerken kullan. GorselV2 arayuz.json ve hareket.json standartlarının kısa özeti."
---

# Görsel V2

Kaynak veri `GorselV2/Veri/arayuz.json` ve `GorselV2/Veri/hareket.json`; bu özetle çelişirse JSON geçerlidir. Yalnız ilgili `GorselV2/Gorev/NN.md` ve tek referansı aç.

## Arayüz
- Tuval `360×640`, ızgara `4`, kenar `16`; dokunma hedefi en az `48 dp`. Gövde yazısı `16`, sekme `14`.
- Güvenli alan LTRB px: 9:16 (`1080×1920`) `0,0,0,0`; 9:20 (`1080×2400`) `0,96,0,72`. İkisini de denetle.
- **Dokunsal bilet:** safran `#FCB82D`, mürekkep `#062533` yazı, çentikli kısa kenar. Basış `75 ms`, dönüş `125 ms`, ölçek `0.965`.
- **Parşömen kart:** krem `#FCE7BE` zemin, mürekkep yazı (nane yazı yok). Alan `[16,164,328,356]`, aralık `12`. Kart başına `35 ms` gecikme, `110 ms` açılış, ilk `180 ms` seçim kapalı.
- **Türkçe font:** TextMeshPro; `ÇĞİÖŞÜ çğıöşü` ve büyüyen metin denenir. Yazıyı görsele gömme.
- Renk tek işaret olmasın; simge veya biçimle destekle.

## Vuruş zamanlaması
- Temas `180 ms` (110 hazırlık + 70 savuruş), yalnız model ve silahta `35 ms` duraklama (`215`), bitiş `355`, ıska `320`.
- İkiz Darbe temastan `250 ms` sonra (`430`), güç `0.55`, özyineleme yok, sönme `590`.
- Boss uyarısı en az `850 ms`. `timeScale` durdurulmaz.

## Yerel 3B model kontrol listesi
- [ ] Kaynak `Assets/Glowbite/External3D/Local3D/<Sahne>/`, `.meta` ile birlikte; ham üretim dosyası repoya girmez
- [ ] Ölçek, ileri yön ve zemin pivotu doğru
- [ ] URP/Gouache materyal bağlı, pembe veya eksik doku yok
- [ ] Animator dolu, T-pose yok; silah el soketinde
- [ ] Siluet oyun kamerasında küçük boyda okunuyor
- [ ] Prefab `Prefabs3D/<Sahne>/` altında

## Kanıt
Önce `olaylar.json`, `poz.csv` ve Console; sonra gerekiyorsa en fazla 1-2 PNG. Hakem ajanlar yalnız Milestone kapanışında.

---
trigger: model_decision
description: "GLOWBITE Görsel V2 (Gece Serası) renk paleti, dokunsal UI düzeni, hareket zamanlaması ve çift hakem kabul kuralları."
---

# GLOWBITE Görsel V2 ("Gece serası")

Kaynak sözleşmeler: `GorselV2/Rehber/{Sanat.md, Hareket.md, Kabul.md, Uretim.md}`, `GorselV2/Veri/{arayuz.json, hareket.json}` ve `GorselV2/Referans/01–09` (`Mira.png`, `Pirpir_Kok.png`).

## 1. Renk ve Malzeme Dili (sRGB)

- Gece mürekkebi `#062533`, Islak taş `#2E4D5A`, Kırık krem `#FCE7BE`, Safran `#FCB82D`, Nane `#67E5C8`, Mercan `#F3805E`, Mürdüm `#5F4E6E`, Adaçayı `#548372`.
- Krem üstünde nane metin kullanma. Renk tek işaret olmasın (can=kalp, XP=elmas, tehlike=kesik çizgi + yön oku).
- Dokunsal/kabartmalı (*light skeuomorphic*) arayüz: çentikli safran bilet, eskiz kâğıdı parşömen kart, 5'li alt sekme (`Sera`, `Atölye`, `Oyna`, `İstasyon`, `Profil`).

## 2. Hareket ve Zaman Sözleşmesi

- Çekiç: hazırlık `110 ms`, savuruş `70 ms` → temas `180 ms`, yalnız model + silahta `35 ms` yerel duraklama (`180–215 ms`), toparlanma `140 ms` (`355 ms`); isabetsiz savuruşta `320 ms`.
- Tüm oyunun `timeScale` değerini durdurmak yasaktır.
- İkiz Darbe (`MP`): uygun 2. ana yaydan `250 ms` sonra (`430 ms`), `%55` güç, `recursion: false`, sönme `590 ms`.
- UI: bilet `75/125 ms` (`0.965`), sekme `135 ms`, kart sıralaması `35 ms`, kart açılış `110 ms`, yanlış dokunma koruması `180 ms`.

## 3. Yasaklar ve Çift Hakem Kapısı

- Tek PNG'yi arka plan/ekran diye yapıştırmak, T-pose/boş Animator bırakmak, düz gri Unity UI kullanmak yasaktır.
- Her görsel, sahne, 3B model, animasyon veya UI teslimi **`gb-goruntu-hakemi`** ve **`gb-hareket-hakemi`** onayından geçmelidir. Kanıtlar `GorselKanit/NN/<kosu>/` altında saklanır.

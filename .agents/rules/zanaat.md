---
trigger: model_decision
description: "Herhangi bir sahne, 3B model, shader, animasyon, VFX veya UI ekranı üretilirken ya da güncellenirken ZORUNLU kullan."
---

Eski 2D karton billboard yaklaşımı (`GlowbiteBillboard25D`, düz PNG kesim karakterler) ve eskitilmiş/antika pirinç ortaçağ UI stili **İPTAL EDİLDİ**.

Yeni görsel hedef: **Canlı, keskin, modern, yüksek kaliteli gerçek 3B mobil aksiyon** (`Sanat/Bolgeler.png` renk canlılığı + yoğun mermi/sürü aksiyon hissi).

YASAKLAR:
- C# koduyla prosedürel karakter, düşman, yaprak veya düz gri UI çizmek yasaktır.
- Eski 2D karton billboard karakter/çevre yaklaşımını veya antika/ortaçağ pirinç UI şablonlarını geri getirmek yasaktır.
- `HQ Racing Car`, `PUN 2`, `Sunny Land`, `Doctor's 2D pack`, `Free Pixel Art Hill` gibi alakasız eski paketlere dokunmak yasaktır.
- URP'de pembe (Built-in shader) görünen materyal veya beyaz arka planlı UI ikonu bırakmak yasaktır.
- Hareketsiz/kaskatı karakterler ve vuruş hissi olmayan sessiz isabetler bırakmak yasaktır.

ZORUNLULUKLAR:
- Projeye eklenen gerçek 3B modelleri, animasyonları (`Animator`), VFX paketlerini (`Free Quick Effects Vol 1`, `Hit Impact Effects FREE`, `Easy Impact Frames - URP`), hacimli sisi (`AERO - Volumetric Fog and Mist`) ve modern mobil UI paketlerini (`Free Casual GUI`, `UX Flat Icons [Free]`, `DOTween`, `TextMeshPro`) kullan.
- Kullanılan tüm materyalleri URP Lit / SimpleLit / Particles shader'larına çevir; sahnede tek bir pembe materyal kalmamalı.
- Renk ve ışık canlılığını `Sanat/Bolgeler.png` referansıyla hizala: okunur gölgeler, canlı sarı yağmurluk ve mavi atkı vurgusu, koyu mor/erik parlak düşman kabukları ve turuncu çekirdek, mercan tehlike halkaları (`#FF4F5A`).
- Her sahneyi `Unity_Camera_Capture` ve 9:16 dikey çözünürlükte çekip kendi gözünle incelemeden, ucuz/bozuk detayları düzeltmeden teslim etme.
- TextMeshPro ile tutarlı tipografi hiyerarşisi ve Android en az 48 dp dokunma alanı kur.

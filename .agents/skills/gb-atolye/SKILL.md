---
name: gb-atolye
description: GLOWBITE için yerel görsel ve 3B üretim komutlarını seçer. Menü, Mira, Bit, statik nesne, UI simgesi, tek görselden taslak ve FBX denetimi isteklerinde kullan.
---

# Yerel GLOWBITE atölyesi

Proje kökü altında GlowbiteSanat dizinini bul. Bu iş için gereken tek referans ve GlowbiteSanat/OTOMASYON.md yeterli. Bir üretim sahibine tek görev ver. gb-sanat-ustasi varsa ona net girdi, istenen çıktı ve ölçütü ilet. Yoksa aynı komutu yerel terminalde uygula. Kullanıcının mevcut ajanlarını yeniden kurma.

- Önce üretim türünü seç. Hazır modeli ölçmek için kontrol veya incele. Aynı altı ayaklı düşmanda farklı renk için bit. Kapüşonlu kostüm için mira. Bank oturuşu için menu. Savaş yerleşimi için savas. Tek PNG’den sabit aksesuar için resim. Köşe renkli tek GLB için renk. Dokulu tek nesnenin bütün olarak hareketi için nesne. Yeni bağımsız çizgi ikon için ikon.
- Belirtilen parametreleri ve dosyayı kontrol et. Windows PowerShell’de proje kökünden örnek komut `& ".\GlowbiteSanat\URET.cmd" bit Gece`. Önceki aynı işin çıktısı kullanılabiliyorsa tekrarlama. Üretim için canlı Unity gerekli değil. Program kurma, bulut API’si veya ücretli yedek kullanma.
- Yeni dosya isteniyorsa görevin uygun reçetesini veya kaynak SVG’sini üret. Betikler sınırlı şablonlardır. Yeni anatomi, poz ve ışık ayrı hazırlık gerektirir. Tek resimden çıkan taslağın UV, arka yüz, üçgen sayısı, kesişme, göz ve pivot kontrolü olmadan oyuna taşınmasını önle.
- Terminalde çıkan CIKTI dizinindeki Sonuc_Atolye.json, ilgili _denetim.json ve oluşan küçük görüntüyü aç. Hata varsa sadece Hata.txt ve islem.log son kısmı. Gerçek kanıt yoksa onay yok. Sonuç ve dosya yollarını Türkçe bildir.
- Bir sahneye aktarım açıkça istendiyse yalnız o kapsama geç. 01 için GlowbiteSanat/01_ANTIGRAVITY.txt, 06 için GlowbiteSanat/06_SAVAS.txt kullan. Bu iki işi birleştirme. Sadece istenen FBX ve PNG dosyalarını taşı. Render, MP4, tam arayüz görüntüsü, .blend veya otomasyon kodunu Assets içine kopyalama.


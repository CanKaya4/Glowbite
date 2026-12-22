---
name: gb-sanat
description: "Görsel dil, 3B stilize model, shader, animasyon, VFX, UI zanaatı ve oyun sesinin ritmini üretirken kullan."
---

# gb-sanat (Zanaat ve Anti-AI-Slop Üretim Hattı)

Proje kökünde yalnızca ihtiyaç olan kaynağı aç. Docs/33_Gorsel.md • Docs/34_Ekran.md • Docs/35_His.md • Docs/43_Zanaat_ve_Estetik.md

## 5 Aşamalı Zanaat Sırası

1. **Referans ve Palet Kilidi:** Yalnızca ilgili tek sanat örneğine bak (Sanat/Kor.png veya Sanat/Sera.png). Görseli kopyalama; ondan siluet oranını, iki baskın rengi (soğuk gece/cam vs. sıcak kehribar/sarı) ve tek tehlike vurgusunu (mercan) çıkar.
2. **Siluet ve Okunurluk Geçişi (Önce Form):** Materyal/efekt eklemeden önce nesneyi tek koyu renkte kontrol et. Mira (yağmurluk konisi + atkı + sırt feneri), Bit, Koşucu, Kabuk ve Kök Muhafızı parçaları yalnızca gölgesinden ayırt edilebilmeli.
3. **Stilize Yüzey ve Işık (URP):** Düz plastik PBR yerine kontrollü toon/stilize gölge rampası, kenar ışığı (rim light) ve önceden hesaplanmış (baked/faked) cam yansıması kur. Zeminde kontrastı düşük tut ki karakter ve mercan tehlike çizgisi parlasın.
4. **Animasyon ve Vuruş Ağırlığı:** Lineer lerp kullanma; özel AnimationCurve (ease-out-back, ağır kurma / keskin vuruş / yumuşak toparlanma) yaz. İkincil hareket ekle (atkı 100 ms geriden gelsin, Pırpır kanat katlasın, vuruşta 35 ms hitstop + 1-2 kare beyaz parlama).
5. **UI ve Ses Zanaatı:** Varsayılan Unity UI yasak. Pirinç/cam sera çerçeveli özel bileşenler, 180 ms yanlış dokunma koruması, basınca esneyen (0.94x -> 1.02x -> 1.0x) butonlar ve sese bağımlı olmayan görsel uyarılar kur.

## Anti-Slop Reddetme Kontrolü

- Ekranda tek bir varsayılan gri Unity butonu veya kapsül düşman kaldıysa teslimi reddet.
- Parçacık efektleri zemindeki mercan tehlike çizgisini örtüyorsa efekti kıs veya sil.
- Ses kapalı ve az hareket modunda boss saldırıları hâlâ net okunuyor mu doğrula.

## Teslim

Aynı açıdan önce/sonra (veya siluet + son hâl) kontrol notu, uygulanan animasyon eğrileri, silinen gereksiz efekt ve Test/CIHAZ.md ölçüm durumu.

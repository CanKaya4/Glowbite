# AI Slop’a Karşı Zanaat Standartları

GLOWBITE’ın yıllarca oynanması yalnızca mekanikle değil, oyuncunun ekrana her baktığında hissettiği **el işçiliği ve özenle** mümkündür. Ucuz mobil şablonları, ham yapay zekâ görselleri ve ruhsuz varsayılan Unity bileşenleri oyunun marka değerini ilk 10 saniyede öldürür.

## Kesin Yasaklar (AI Slop Kırmızı Çizgileri)

1. **Ham Konsept Yapıştırma Yok:** `Sanat/*.png` eskizleri yalnızca renk, ışık ve atmosfer pusulasıdır. Bu görseller kesilip arka plan, kart ikonu veya buton dokusu olarak oyuna konulamaz.
2. **Çıplak Primitif Yok:** T01 prototipinde bile oyuncu ve düşmanlar tek bir Unity kapsülü/küpü olamaz. En erken aşamada dahi çok parçalı stilize siluet (kapüşon konisi, salınan atkı, fener küresi, böcek kabuğu kubbesi) kurulur.
3. **Jenerik Mobil UI Yok:** Parlak neon mor-mavi gradyanlar, ağır drop-shadow’lu standart yuvarlak dikdörtgenler, düz beyaz/gri Unity butonları ve kalabalık bildirim balonları yasaktır.
4. **Cansız Lineer Hareket Yok:** Sabit hızda açılıp kapanan pencereler, vuruş anında tepki vermeyen düşmanlar ve yürürken sabit duran gövdeler kabul edilmez.

## 4 Sütunlu Zanaat Standardı

| Katman | Zanaat Kuralı | Somut Uygulama |
| --- | --- | --- |
| **3B Siluet & Yüzey** | Sıcak/soğuk değer ayrımı ve boyanmış his | Oyuncu sıcak sarı yağmurluk (#F2B830) + kobalt atkı (#2A68D6) + kehribar sırt ışığı; düşman koyu erik kabuk (#4A235A) + turuncu zayıf çekirdek (#FF7A1A); zemin düşük kontrastlı ıslak arduvaz (#1E2A38). Kontrollü URP stilize gölge rampası + rim light. |
| **Animasyon & His** | 12 ilkeden en az 3'ü her eylemde aktif | Hareket başlarken 70 ms ileri eğilme, atkıda 100 ms gecikmeli yaylanma (spring chain), çekiçte 110 ms kurma / 70 ms savurma / 140 ms toparlanma, isabette 35 ms yerel hitstop + 2 kare beyaz parlama + hedef yönde hafif itilme. |
| **UI / UX Malzemesi** | Dünya içi malzeme dili (Cam + Pirinç + Botanik) | Paneller yarı saydam koyu cam (#0E1722 %88) üzerinde ince eskitilmiş pirinç çerçeve (#C89B54) ve köşe yaprak çentiği taşır. Basılan her buton 60 ms’de 0,94 ölçeğe iner, bırakınca 1,03’e yaylanıp oturur. |
| **VFX & Okunurluk** | Bilgi her zaman şovun önündedir | Mercan tehlike çizgisi (#FF4F5A) ve açık turkuaz faydalı alan (#3DE0D0) hiçbir parçacık efektinin altında kalamaz. Efektler sade, keskin şekilli (stylized alpha cutout) ve kısa ömürlüdür. |

## Her Görsel Görev İçin 4 Soruluk Kabul Kapısı

1. **Posta Pulu Testi:** Ekran görüntüsünü telefon genişliğinin yarısına küçült. Oyuncu, tehlike ve güvenli yol 0,5 saniyede okunuyor mu?
2. **Siyah-Beyaz Değer Testi:** Rengi sıfırla. Zemin en sakin orta-koyu tonda, oyuncu en parlak odakta, tehlike uyarısı en yüksek kontrastta mı?
3. **Sessiz Test:** Sesi kapat. Vuruş, boss hazırlığı, kalkan kırılması ve seviye atlama hâlâ tatmin edici mi?
4. **Düşük Kalite Testi:** Ekonomik 30 FPS modunda gölgeler ve yağış azaldığında oyunun sanat kimliği bozulmadan ayakta kalıyor mu?

# Süre, poz ve olay sözleşmesi

Bu dosya hareketin nedenini, Veri/hareket.json ise ana pozları ve varsayılan süreleri taşır. Glowbite_Hareket_Provasi.html aynı verinin bu sürüme ait gömülü kopyasını kullanır. Prova yandan bir zaman şemasıdır. Oyun kamerası yukarıdadır. Önce hareketin ağırlığını burada değerlendir. Malzeme ve silueti 06 ekranında, modeli iki paftada kontrol et.

## İlk örnek · 06

Deneme için uygun ikinci yay ile çekiç temasını aynı anda sahnele. Oyun sırasında bunlar bağımsız zamanlanabilir. MP'yi taban çekicinin her ikinci vuruşuna bağlamak hatadır. Gerçek saldırı olayını animasyondan üretme. Planlanan simülasyon zamanına göre pozu önden kur, gecikmiş olayda animasyon fazını yakala. Hasarı süs hareketini bekletmek için erteleme.

| ms | Gözlenen poz | Kontrol |
|---|---|---|
| 0 | Ağırlık arkaya gider | Girdi ve kök hareketi kesilmez |
| 110 | Hazırlık biter | Başlık kapüşondan ayrılır |
| 180 | İlk temas, nane yayı en güçlü | Yalnız ana model ile bağlı silah 35 ms bekler |
| 215 | Tutma biter | Hedef ve pet aynı anda donmamış |
| 355 | Mira 140 ms içinde toparlandı | İlk yay etkisini kaybeder |
| 430 | Pırpır karşı taraftan bir kez vurur | 180 + 250, her ikinci uygun yayda %55 güç |
| 590 | İzler temizlenir | Yeni tetik veya iz birikimi yok |

İsabetsiz savuruşta tutmayı atla. Toparlanma 320 ms’de biter. 180 ile 215 arasındaki boşluk yalnız temas içindir. Pırpır yalnız MP açıksa ve uygun çift numaralı birincil yay geldiyse harekete geçer. Yankı sayacı artırmaz, kendini tetiklemez. Ana saldırı hızı artarsa sunumun hazırlığını kısaltabilirsin. MP kuralı ve gerçek sonuç değişmez.

## Rig’e çeviri

- Omuz, dirsek ve el aynı sapı taşımalı. Çekiç ayrı yuvada. Kök ve oyun çarpışma şekli görsel eğimden ayrılır. Ayaklar yere bastığında kök hızından türeyen adım uzunluğu kullan. Görüntü sınırlıysa arkadaki eli omuzla hizala. Ellerin ikisi de yuvayı hedeflesin, hedef noktası elin alt nesnesi olmasın.
- Veri dosyasındaki açı, sağa doğru yatay eksenden saat yönünde alınan **ekran** açısıdır. Yerel kemik açısı değildir. Önce karakter yönüne göre vuruş düzlemini kur, iki uç hedefi kameradan bakarak doğrula, sonrasında klibi kaydet. Gövde düşüşü karakter boyunun yüzdesidir. Atkı gövdeyi takip eder. Ara değerler için u = clamp01((t − a) / (b − a)), karışım u²(3 − 2u). Temas tutması boyunca aynı pozu koru. Tüm oyunun zaman ölçeğine dokunma.
- Pırpır’ın uçuş kökü, göğsü ve kanat çiftleri ayrı. 340–430 ms karşı yöne açılsın. Ana yay ile öteki yay aynı tehlike hattını kapatmasın. Sönme 590 ms. Kamera sarsıntısı şart değil. Az harekette kafa yatışı, atkı, kanat çırpma ve kıvılcımları azalt. İpuçları, süre ve vuruş değişmez.
- 30 ve 60 FPS'te ms değerlerini kare sayısı gibi kullanma. 35 ms düşük hızda yaklaşık bir kare, yüksek hızda yaklaşık iki kare görünür. Olay kaydı ile görüntü zamanını ayır. 250 ms simülasyon kararını ±1 kareye yuvarlayarak yanlış hasarı kabul etme. Ana kare yakalamada en fazla bir gösterim karesi farkına izin ver. Zaman damgalı gerçek çekimde iki sabit değer arasındaki farkı raporla.
- Hareket anında 70 ms eğim, atkıda 100 ms takip. Namlu 50 ms geri çekilir ve 90 ms döner. XP, yere düşüşten sonra 120–180 ms’de toplanır. Evrim 250 ms siluet ve 350 ms yeni hareket. Boss alanı en az 850 ms önceden ses kapalıyken okunur. Bu süreler önceki tasarım hedeflerini sürdürür.
- Menüde biletin görsel yüzeyi 75 ms’de 0,965 katsayısına iner, 125 ms’de döner. Dokunma dikdörtgeni değişmez. Hareket iptalinde ve ekran kapanışında bekleyen geçişi ve ikinci tıklamayı temizle. Az harekette yalnız renk değişsin. Kart girişlerinde 0 / 35 / 70 ms gecikme ve 110 ms açılış. İlk 180 ms içindeki girdiyi yut, kart açıkken yeni parmak teması iste.

## Üç ayrı kanıt

1. Sabit zamanlı pozlar geometrik karşılaştırma içindir. Yedi karede yakın kayıt, sağ ve sol el. Geometri için deterministik adımlama olabilir.
2. Hissiyat için normal gerçek zamanlı video, FPS ve olay günlüğü. İki tam döngü, boş vuruş, iptal, düşük kalite, az hareket. Sabit örneklemeyi performans kanıtı sayma.
3. Gerçek cihazda kontrol ve maliyet. Kaydın kendisi kare süresini bozabileceği için performansı ekran görüntüsü almadan ölç.

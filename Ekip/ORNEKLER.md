# İlk beş görev için karşı örnekler

Bu tablo bir çalıştırma raporu değildir. Her satır, ilgili görevin kabul ölçütlerine ek bir deneme önerir.

| Görev | EditMode odağı | PlayMode veya editör odağı | Cihazda veya insanla |
| --- | --- | --- | --- |
| T01 | Yönü bırakınca girdi sıfırlanıyor mu? 12 cana 12 hasar tek ölüm olayı mı üretiyor? | Kenara doğru sürükle. Parmağı kaldır veya dokunmayı iptal et. Yeniden başlatmada tek Mira ve tek Bit var mı? | Tek elle yön değiştir. 9:16 ve 9:20 önizlemeleriyle telefondaki davranışı ayrı kaydet. |
| T02 | XP eşiği ve süre aynı adımda bitince tam bir teklif oluşsun. K1, 100 canı 125 yapsın. | Menüyü açan dokunuş kartı seçmemeli. Bir seçimin ardından yalnız bir güç eklenmeli. | Sol elde kartlar parmağın arkasında mı? |
| T03 | Beşinci dalgada süre bitince Tokmak hayattaysa başarı verme. Her kasayı en çok bir kez say. | İç ve dış halka sırasını, uyarıyı ve ölümden sonra dalga 1 dönüşünü dene. | Ses kapalıyken nereye kaçılacağı tahmin ediliyor mu? |
| T04 | P1 M1 M2 M3 ile Hilal, sonrasında P2 ile İkiz Darbe. P1 P1 yinelenmesi reddedilsin. | İkinci yaydan 0,25 simülasyon saniyesi sonra tek yankı. Zaman adımı toleransını kaydet. Yeni bir yay yokken başka yankı oluşmasın. | Diğer oyuncu petin yaptığı vuruşu kendi kelimeleriyle açıklıyor mu? |
| T05 | Aynı koşuyu kapatma işlemini iki kez ilet. Tek filiz, kapanışta sıfır ödül. | Demo kapanışından sonra uygulamayı kapatıp aç. Kartlar sıfırlanır, filiz kalır. | Sonuç ekranında kimse yönlendirmeden tekrar denemek istiyor mu? |

## T04 için gerçek kanıt

TasarimVerisi/demo.json ve TasarimVerisi/evrim_testleri.json beklenen örnekleri içerir. Testte bu girdileri oyunun çalışan evrim seçicisine ver. Beklenen listeyi aynen geri döndüren test geçersizdir. T04'te yalnız demo alt kümesi zorunludur. Tam 48 örneğe T07 içinde ilgili katalog hazır olduğunda geçilir.

## Rapor örneği

Aşağıdaki boşluklara yalnız gerçekleşen kontrolleri yaz.

- Görev ve son değişiklik zamanı
- Uygulama, test ve bağımsız hakem sahipleri
- Değişen üretim ve test dosyaları
- Derleme sonucu, ilk hata ve kısa çıktı
- EditMode ve PlayMode için ayrı ayrı test adları, geçti, kaldı, atlandı ve test bulunamadı durumu
- Son değişiklik sonrası tekrar kontrol
- Fiziksel cihaz ve gözlem, varsa ekran görüntüsü
- Karar ve hâlâ eksik olan kanıt

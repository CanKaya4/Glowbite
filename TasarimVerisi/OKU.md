# Sürüm 0.1 • tasarım girdileri

- kartlar.json için requires alanı önce seçilmiş kimliklerin tamamını ister. Aynı kimlik bir kez kullanılabilir. Bir dal için seçilen yasal kart sayılır, son sayıdaki rakam dal seviyesini göstermez.
- dallar.json altı ana evrim ile altı saf biçimi, birlesimler.json sırasız çiftleri içerir. MP ve PM tek etkidir. Ana dal ilk üçe ulaşan daldır. Aynı anda birden fazla yan dal hazırsa ikinci kartını ilk almış olan kazanır. İlk imza kilitlenir. Birleşim tüketim yapmaz.
- evrim_testleri.json 48 örnek içerir. Bunlar gelecekteki Unity testlerinin girdisi ve beklenen sonucudur. Türkçe adlar sunum içindir. Kalıcı kayıtlar ana dal kodu, son biçim türü ve eşsiz çift kimliğini saklasın.
- demo.json yalnızca belli tercihlerin denendiği kısa rota içindir. Oyuncu farklı seçim yaptığında geçersiz kartı önerme. Kurallar ön koşullara uygun kartlardan teklif üretir.
- sera_dalgalari.json içinde counts alanı düşman başına kesin adedi verir. spawn alanı okunabilir özettir. Boss süreleri hikâyede boştur. Kayıt 5 ve 10. boss'tan ve tek seçimden sonra oluşur. Son boss kart bırakmaz.
- kurallar.json saniye, metre, HP ve tamsayı Polen kullanır. Süreler simülasyonda tanımlı adımlara çevrilir. Üç karttan az kaldığında uygun olanları göster. İlk 30 karttan sonra sonsuzda geçici yuva kullan.
- durum_testleri.json örnek olaylar ve beklentilerdir. Yalnızca kimlik kontrolü testleri geçti diye Unity çalıştı varsayma.

## Teklif önceliği

İlk teklif sabit. Sonra oyuncunun sabitlediği yasal dalı, 4 veya 9'da yakınlaşan rotayı, farklı dalı, ihtiyaç kartını ve kalanları sırayla dene. İkinci seçimde M1 garantisi ayrı bir yer kullanır. Birbirinden farklı üç kimliğe ulaşınca dur. Uygun seçeneği aynı anahtar ve seçim geçmişiyle yeniden üret. Rastgelelikte kart, yaratık ve dekor alt akışları ayrı olsun.

## Kenar durumlar

K1 azami ve gerçek canı eşit artırır. K2'nin kalkanı ligde can oranına dahil olmaz. M1 tüm ana silahlarla ek yay üretir. N1 ana silah aralığını 1,2’ye böler. Tetik sayaçları her atışa aittir. N dalının evrimindeki delici atış N2 iğnesini kullanır. N dalında üç yasal kart N2 olmadan oluşamaz. Proje verisini taşırken görüntü adlarını kimlik gibi kullanma.

## Sürüm 0.2 (v2.0) • Kök Muhafızı, Büyük İstila ve Vitrin Verileri

- `kok_muhafizi.json` 16 mekanik parçayı (4 Kafa, 4 Gövde, 4 Kol, 4 Bacak), 100 TP bütçe kuralını, >= 0,85 sn haberci süresi sınırını ve 0 TP kozmetik örneklerini içerir.
- `klan_savasi.json` 48 saatlik (24s Hazırlık + 24s İstila) döngüyü, 5/10/16 kadro dilimlerini, ortak can havuzunu (`N × 1.500 HP`), kişi başı 2 bileti, 3 kişilik co-op bilet düşüm kuralını ve eşitlik bozma sırasını tanımlar.
- `vitrin_ekonomi.json` Polen ile açılan mekanik içerikler ile gerçek parayla sunulan prestij/vitrin kalemleri arasındaki sıfır P2W sınırını kilitler.
- `klan_testleri.json` (K01–K12) T14, T15 ve T16 görevleri için zorunlu C# birim ve entegrasyon kabul senaryolarıdır.

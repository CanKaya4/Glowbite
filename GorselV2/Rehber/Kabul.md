# Kanıt ve hakem kararı

Her koşuda proje kökünden GorselKanit/NN/yeni-kimlik/ aç. Kod farkı veya materyal değişirse yeni kimlik gerekir. Daha önceki kanıtı değiştirme. Görev, sürüm, sahne, kamera, sabit başlangıç, çözünürlük ve gerçek saat kaydını yaz. Kişisel verileri ve bildirimleri çekime katma. Referans görselini gerçek ekran kaydı olarak kullanma.

## Hangi işte hangi kanıt?

- Parça için kaynak, arka ve yan görünüş veya alfa testi, hedef ölçekte siluet, düzenlenebilir dosya ve varlık günlüğü. Formlar/varlik.md kullan. Tam oyun testine zorlama.
- Unity ekranı ve prova için Formlar/kanit.json ve inceleme.md dosyalarını koşu klasörüne kopyala. Örnek 06 içindir. “screen” iki haneli kimlik. “run” koşu klasörü adı. “build” sürüm veya değişiklik özeti. “source” gerçek sahne yolu ve oynatma kaynağı. “scope” ya probe (izole prova) ya runtime (canlı oyun bağlantısı). FPS denemesi başına ayrı kayıt. Boş alanı sonuç gibi sunma.
- İki dikey test düzeni sabit. 9x16 için 1080×1920, 9x20 için 1080×2400, ikincide üst 96 ve alt 72 piksel örnek sistem boşluğu. Bu iki geliştirme testinde bir dp üç piksel. Başka cihazda gerçek yoğunluğu ve güvenli alanı ölç. Yerleşimi sahneye uydurmak için son PNG’yi esnetme. Her çözünürlükte image ve stateImage iki farklı gerçek, tam ekran PNG. İkinci çekim şu değişimlerden birini kanıtlasın. El değişimi, değişen sayaç ve hareket, silah değişimi, açılan kart, uzamış yerelleştirme veya boş saksı.
- targets listesine bütün görünür buton ve sekmelerin gerçek dokunma alanını arayüz sisteminden ölçerek koy. Sol üst kökenli xywhPx = [x,y,genişlik,yükseklik]. En az 48 dp. Beş sekmeye nav0, nav1, nav2, nav3, nav4, ana bilete ticket, seçime card0, card1, card2, duraklatmaya pause, sanal dokunma alanına stick kimliği ver. 06 ve 08 için pause ile stick, 07 için stick gereklidir. Tek örnek satırı gerçek listeyle değiştir. Kaynak motor sol alt kökenliyse yTop = ekranYüksekliği − yBottom − yükseklik. Hareketli analog için deneme anındaki temas çemberini kullan. Kesişen butonlar ve taşmalar kontrol edilir. Hiyerarşi nedeniyle bilinçli şekilde tek etkin hedef olan alt simgeyi iki defa sayma.
- 06 için 9x16 düzeninde 7 poz PNG’si. poseMs istenen an, observedMs gerçek görüntü zamanı. Her biri aynı klibin başlangıcına göre. Birden fazla hedef aynı görüntü anına düşerse kontrollü ayrı örnekleme yap ve bunu yaz. events gerçek günlükten çıkarılan tek uygun saldırının primary, holdEnd ve echo zamanlarıdır. Tam milisaniye kaydı veya denetlenebilir zamanlayıcı verisi kullan. Sadece video ile mantık doğrulama. echoPower bir katsayıdır. echoRecursive gerçek doğrulama sonucudur. Kanıt olmadığında null kalsın. Diğer ekranlarda events ve frames boş liste olabilir. Ekranın kendi hareket klibini rapora ekle.
- Her hareketli teslim için ayrıca olay kaydı ve tam hız video veya kesintisiz zamanlı kare dizisi gerekir. Formdaki report bunlara, komutlara ve test sonuçlarına göreli yoldan bağlansın. Hareketli klibi okuyamayan hakeme zaman damgalı kareler de ver. Duruş ve gerçek akıcılık ayrı kararlardır.

## Mekanik ön kontrol

Proje kökünden Python 3.9+ bulunuyorsa tek satır çalıştır. Windows’ta python yerine py -3 de olur. Ek paket gerektirmez. Python yoksa aynı kontrolleri ölçerek kayda geçir.

~~~text
python GorselV2/Araclar/denetle.py GorselKanit/06/deneme01/kanit.json
~~~

Kod 0 yalnızca temel kanıt yapısı sağlıklı demektir. Kod 1 bir tutarsızlık, 2 eksik girdi anlamındadır. Araç PNG yapısını, boyutu, farklı durumları, alanları, 06 poz ve beyan edilen olay sürelerini sınar. Kaynağın gerçekliğini, dosya ile beyanın eşleşmesini, hareketin güzelliğini, anlamlı farklılıkları veya performansı doğrulayamaz. Otomatik kontrolü sanat onayı diye raporlama. Dosya biçimi uyuşmazlığında doğru kaydı yeniden üret. Değerleri testi geçirmek için elle düzeltme.

## Görüntü hakemi

- Referans ve adayın aynı açısında ilk odak, siluet ve en önemli eylemi belirt. Görsel değişiklikte en az bir somut konum ver. 360 birim genişlikte ve büyütülmüş yazıda önemli metinler, çentik, kaydırma, kapatma ve iki el kontrolü. Ekran merkezi ve çevre dekoru ayrılıyor mu?
- Menüde bilet ve sekme merkezi 9:16 kılavuzuna göre 6 dp, kutu boyutu %5 başlangıç toleransı. Uzun ekranda alt güvenli kenara göre ölç. Okunurluk veya erişim gereği değiştiyse açıklayıp yeni ölçüyü kaydet. Renk tek işaret olmasın. Örnek resmin yerleşimi fiziksel dokunma kuralını geçersiz kılmaz.
- Unity katmanlarının bağımsız olduğunu doğrula. HUD kapalı sahne, farklı poz ve farklı metin. Önceki parlak hedefe dönme. Çizik ve bitkiler oynanışı örtmesin. İkon, başlık ve eylemle simülasyon sırasını karıştırma.

## Hareket hakemi

Gerçek logu ve kareleri ayrı oku. Klibin ortasında durdur, en hızlı kısmı normal hızda ve çeyrek hızda incele. Hedefle temas, ayak kayması, kırılan kemik, sapın elden çıkması, titreşim, arkaya geçiş, döngü dikişi, giriş kaybı ve önceki efektten kalan iz. 06 için tek sayılı yay, çift sayılı yay, boş vuruş ve yinelenmeyen yankı. 08 için görünür ilk uyarıdan gerçek hasara kadar süre. 09 için erken parmak ve iki dokunuş. Erişilemeyen kaynak açıkça eksik.

## Karar sırası

1. **DÜZELT** doğrulanmış davranış, kimlik, okunurluk, zamanlama veya kapsam sorunu. Bir satırda beklenen, gözlenen, dosya ve konum.
2. **EKSİK KANIT** iş için gereken kare, kaynak, test, gerçek alt ajan veya erişim yok. Tam olarak hangi gözlemin eksik olduğunu belirt.
3. **CİHAZ BEKLİYOR** gereken editör kontrolleri geçti ama cihaz zorunlu ve ölçülmedi. Standart 60 FPS için p95 16,7 ms, ekonomik 30 FPS için 33,3 ms hedef. İki Android cihazda 15 dk ve aynı sahne. 80 düşman ve 160 mermi yalnız sentetik stres testi. Bu hedefler ölçüm sonucu değildir.
4. **GEÇTİ** yalnız raporlanan, kanıtlanmış kapsam. Prova onayı canlı oyun, sanat taslağı model veya editör testi mobil performans onayı sayılmaz. Kararlar ortalanmaz. Her kusur için yeni koşuda aynı ayarlarla tekrar yap.

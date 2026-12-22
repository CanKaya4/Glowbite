# Tek parça üretimi ve Unity’ye hazırlama

## Başlamadan

01–05 menüler, 06–08 savaşlar, 09 seçim. Görev kartı tam parça listesini gösterir. Referans klasörü yapım hedefine aittir. Orijinal ekranlar 941 piksel genişlikte ve yaklaşık 9:16’dır. Güvenli alan, tipografi ve oyuncu sayacı için JSON ve mevcut tasarım kuralları geçerli. Görsel model girdisi olarak hedef kadraj ve gerekiyorsa bir ilgili model paftası ver. Tam referans görüntüsünü oynanabilir arka plan gibi yapıştırma. Her üretimde yalnız bir zorunlu parçayı iste, dosya ve süre tüketimini raporla.

## Metin şablonu

~~~text
GLOWBITE • [NN ve parça kimliği] için yalnız [tek varlık] üret.
Referans [hedef PNG] içinden [korunacak üç biçim] al. [Ekran yazıları, geçici değerler ve diğer nesneler] gelmesin.
Kamera [ön / yan / arka / ortografik oyun açısı]. Kadraj [sınır, yön, pivot, boşluk]. Birim [oyuncu boyu H veya dp].
Malzeme [iki ana yüzey ve bir kullanım izi]. Tek ışık [yönü]. Gölge [ayrı / yerinde].
Çıktı [format, ölçü, arka plan veya gerçek alfa, dosya adı]. Ayrı hareketli parçalar [liste].
Reddetme [silüet değişimi, yanlış bakış, çift gölge]. Aynı sürümde bir kez yalnız hatalı kısmı düzelt.
~~~

Önceki paragrafı Rehber/Sanat.md sonundaki kısa sanat tarifiyle birleştir. Tarih, kaynak, üretici, seed varsa seed, referans kimliği, hak/kullanım bilgisi, çıktı yolu ve yeni sürümü Formlar/varlik.md içinde kaydet. Üretici çıktıyı konuşma alanına yazdıysa projeye alınan gerçek kopyayı ve yolunu doğrula. Oturumda üretim yoksa aşağıdaki girdiyi hazırla ve gerçekten hangi aşamanın yapılmadığını söyle.

## Çalışmaya hazır örnekler

- **06 zemin** · 06_Cam_Sera içindeki geniş taş plakalar, fırça gölgeleri ve iki yakın petrol tonu. Tepeden ortografik, 1024² tekrarlanabilir taban, orta kısmı sakin. Karakter, yağmur, pencere yansıması, kanal, gider, UI, metin ve temas gölgesi yok. 2×2 kaplamada dikiş kontrolü. Kanal ve gider daha sonra ayrı birleştirilir.
- **06 mira** · Mira.png. Yan görünüşteki yamanın olduğu tarafı bir kez seç, diğer tarafa çoğaltma. Önden bakışta atkı ucu karakterin sağ omzundan, arka görünüşte yine aynı omuzdan düşer. Yaklaşık 2,7 baş. Gövde, kafa, kapüşon, daralan eldiven, iki bot ve arka hazne kütlelerini temiz ayır. Geometri belirsizliğinde paftadaki arka hazne ve yandan tutamak korunur. Çalışma pozu, ışık sabit, doku 1024² başlangıç. Çoklu görünüş 3B kaynağı tarif eder. Rig ve kaplamayı ayrıca üret.
- **06 pirpir** · Pirpir_Kok.png üst bölüm. Koyu yuvarlak yüz, küçük iki anten, yaprak damarlı iki çift kanat. Üst ve alt kanatlar gövdeye tek tek bağlı. Arka açıdaki kapanmış kanatlar birbirini örtebilir. Pivot kanat kökünde. Gövde ışığı kendi katmanında. Açık ve kapalı kanat için bağımsız eklem, simetrik çiftlere ufak faz farkı.
- **06 cekic** · Pirpir_Kok.png alt bölüm. Küt çelik başlığın her iki yanında aynı perçin planını ve merkezde tek filiz damgasını koru. Oyunda görünen yüzü önceliklendir. Deri sapta sağ el tutuşu, serbest el hedefi, baş merkezinde etki noktası. Modelin yönünü değiştirirken filiz ters dönmesin. Kök Çekici 03’te ve 06’da aynı kayıtlı modeldir.
- **06 dusman** · Küçük mürdüm Bit, üç çift ayak ve iki sıcak göz. Kabuğun üç okunur plakası. Kabuk varyantında tek yaprak plaka. Ortografik oyunda küçük boyda okunmalı. Temas gölgesi ve vuruş izi dışarıda. Yaprak başlık hasar alanını değiştirmez. İklime göre mor tabanı koru.
- **01 bilet** · Sade safran kâğıt, kısa kenarlarda yarım daire çentikleri, mat alt kenar. 720×180 örnek tuval. Yazı, oynat simgesi ve kesik çizgi ayrı. Dokuz dilimli ölçeklemede çentiğin merkezi bozuluyorsa iki uç kapağı ve tekrar eden orta şeridi ayrı bağla.
- **01 ikon** · Tek nesnenin 24 birimlik çizgisel silueti. Tutarlı 2 birim çizgi, yuvarlatılmış birleşimler. Çıktı tek renk maske, saydam PNG veya düzenlenebilir vektör. Bir ekran görüntüsünden bulanık kırpma alma. Şeffaflığı açık ve koyu fonda kontrol et.
- **09 kart** · Eskiz kâğıdı gövde, kısa ince ayırıcı, ikonun altında serbest boya, ayrı etki yazısı ve koşullu etiket. Görünür doku yazı alanında sönsün. İlk açılıştaki teklif öğretici verisinden gelir.

## Aynı modelden sahneye

1. 3B üretim aracı varsa temiz nötr görüntüden yalnız bir ilk ağ al. Yüz, kapüşon boşluğu, parmak yerine eldiven, sırt ve aksesuarların birleştiği yerleri dört açıdan incele. Modeli kenar akışı, UV, normal, gölge, bozuk yüzey ve pivot açısından düzelt. Otomatik ağ tek başına animasyona hazır kabul edilmez. Araç yoksa aynı ölçülerle eklemli geçici model oluştur, teslim türünü prova yaz.
2. Karakter boyunu H kabul et. Ayakların ortası kök, +Y yukarı, +Z ileri. Aynı Avatar ve iskeleti paylaş. Omurga, baş, kol/önkol/el, uyluk/baldır/ayak, iki atkı eklemi ve ayrı silah yuvası. Çekici tek bir bağlantı noktasına sabitle. Petin kanatları ayrı. Yürümede ayak kayması ve sıkışan omuzları yan ve tepeden incele.
3. Oyuncu yüksekliğinin yaklaşık 0,5 katı Bit, 1,5 katı Kabuk, en çok 3,2 katı boss. Zemin 12 m görünür genişlik başlangıcı. Sabit ortografik kamera, hafif eğim. Referansı oyuncuyu büyüterek yakalamaya çalışma. Oynanabilirlik ve rakiple eşit görüş öncelikli. Kamerayı, etkin savaş dikdörtgenini, boşlukları ve başlangıç pozunu bir defa kaydet.
4. Arka planın ışığını boyayarak veya önceden hesaplayarak kur. Su yansıması, yağmur, halka ve darbe izi ayrı. Etkiden veya renkten bağımsız yön ve hedef bilgisi. Parçacıkları havuzdan al. Dinamik ek ışık gerekçesini cihazda ölç. Oyuncu, düşman ve silahın siluetini aynı anda karartma.
5. Sahnede mevcut UI altyapısını kullan. Bileti, sekme çubuğunu, sağ üst kaynağı, barları ve kâğıt kartı tekil tekrar kullanılabilir bileşenler yap. Metinleri yerelleştirilebilir tut. HUD değerleri gerçek oyun verisine bağlansın. Görsel izler, tıklama yüzeyleri ve oynanış çarpışmaları ayrı olsun.
6. Alt planı, karakteri ve üst UI'ı ayrı açıp kapatan geliştirme görünümü hazırla. İkinci yakalamada poz, sayı ve arka planı değiştir. Devre dışı bırakıldığında sadece o katman kaybolmalı. Bu test tam ekran görüntü hilesini ve gömülü yazıyı yakalar.

## Boyutlandırma

Veri/arayuz.json içindeki menü kutuları [sol, üst, genişlik, yükseklik] sırasındadır. 360×640 tasarım birimi 9:16 güvenli içeriğe örnektir. Hareketli ekran kırpılmaz. Uzun telefonda hesap ve başlık üstte, bilet ve sekmeler altta kalır, ek boşluğu dekor taşır. 9:20'de hedef Y, alt bağlantılı öğeler için taban farkı kadar artar. Savaş alanına fazladan görüş verme. Kalıcı UI fiziksel kesik ve sistem hareketi alanından içeride olmalı. Gerçek dokunma alanı her eksende en az 48 dp. Piksel, tasarım noktası ve dp’yi birbirine eşitleme. Oyundaki analog merkezini parmak belirler. Varsayılan alt sol yalnız görsel örnektir.

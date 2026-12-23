# Üretim ve teslim notları

## Önceki turda ne var?

Gönderilen Antigravity raporunda görev 01 ana menüyle sınırlı. Hesap satırı, logo, bilet etkileşimi, sekmeler, iki ekran oranı, boyama ve cam shader denemesi, sahne kurucusu ve Yerel3DYuva bağlantıları hazırlanmış. Geçici eklemli modellerin nedeni Local3D klasörünün boş olması. Hareket günlüğü 34/34, bilet 6/6 ve mekanik ön kontrol 4/4. Bunlar rapordaki izole ölçümler. Görüntü hakemi 09, hareket hakemi 10 numaralı kanıta bakmış. Nihai karar CİHAZ BEKLİYOR. Canlı Play Mode videosu ve fiziksel Android testi eksik. Savaş sahnesi bu eski görevin dışındaymış.

İlk ekran görüntülerinde ışık odağı Mira ile Sera/Atölye yazılarının üzerine geliyor. Tek kare sebebi saptamaya yetmez. İlk iş, gerçek oyunun son karesinde sebebi tek değişkenle ayırmak. Sonra özel oturma klibi ve canlı üst arayüz. Bir sonraki iş ilk dalganın gerçek 20–30 saniyesi.

## Bu paketin yeni ve eski parçaları

| Öğe | Kaynak ve kullanım | Ölçü |
|---|---|---|
| MiraMenu.fbx | Yeni oturma pozu, el hedefi, baş, atkı ve Pırpır’ın kanatları. Çekiç rafta, ayrı kemik bağlantısı. | 24 kemik, 22.068 üçgen, MenuIdle 3,60 sn |
| Mira.fbx | Önceki yerel Safran savaşçısı. Önceki model korunarak buraya alındı. | 24 kemik, üç çizici toplam 22.068 üçgen, 9 klip |
| Mira_Atlas.png | İki Mira için aynı renk dokusu. GB_Kanvas mat, GB_Isik yalnız sınırlı parıltı | 2048² kaynak |
| Bit.fbx | Yeni Mürdüm Bit. 6 ayak, gövde, yüz, amber göz, kabuk plakaları | 15 kemik, 1.720 üçgen, 4 klip |
| Saksi.fbx, Sandik.fbx, Lamba.fbx | Yeni tekrar kullanılabilir dekor. Bit ile BitPalet.png ortak | Tek 384² kaynak paleti |
| Zemin4x4.fbx | 12 taşlı, pahlı modül, IslakTas.png | 4×4 Blender birimi |
| GeceSerasi.png | Menü için yazısız, karaktersiz arka dekor. Cam, uzak çevre, bank ve büyük saksı burada | 941×1672 |
| GlowbiteLogo.png, Bilet.png | Ayrı saydam öğeler. Logo çizimi sabit, bilet yazısız | Her biri 2172×724 kaynak |
| Ikonlar | Avatar ve Tramvay renkli. Diğerleri UI ile renklendirilebilen maskeler. SVG karşılıkları Kaynak içinde | 17 PNG, 192² |
| SavasHUD.svg | Can, dalga, duraklatma ve XP için ayrı gruplu vektör yerleşim | Örnek değerler, canlı veriyle değiştir |
| Sera.blend | Model yerleşimi, ışık havuzları, yaprak, ray ve hareket provası | Şablon. Hazır Unity sahnesi yerine kullanılmaz |

Mira, KokCekici ve Pirpir üç ayrı çizici olarak aynı iskelete bağlı. Her biri için ayrı bir iskelet ekleme. Savaş ve oturuş modelleri farklı çekiç ebeveynine sahip. Klipleri körlemesine birbirine aktarma. Kıyafet renkleri aynı UV’de yeni materyalle değişebilir. Silah sınıfı gerçekten değiştiğinde aynı yuvada yalnız bir görünür silah tut.

### Klipler

| Model | Döngü | Tek oynatım |
|---|---|---|
| MiraMenu | MenuIdle 3,60 sn | — |
| Mira | Idle 3,60 sn · Walk 0,84 sn · Run 0,60 sn | Hammer 0,59 · TwinStrike 0,80 · Shoot 0,40 · Hit 0,35 · Victory 1,60 · Down 1,10 sn |
| Bit | Idle 1,50 sn · Walk 0,60 sn | Warn 0,90 sn · Hit 0,30 sn |

Shoot bir poz denemesi. Mermi, yeni silah veya hasar üretmez. Hammer ve TwinStrike mevcut görsel klipler. Saldırı, yankı, düşman yapay zekâsı ve tetikleme oyunun sorumluluğunda. Hareketin hangi duruma geçeceğini Unity’de mevcut sunum kontrolcüsü belirlemeli.

## Kaliteyi neye göre değerlendireceğiz?

1. Oyuncu ilk bakışta kimin kontrol edildiğini, nereye dokunacağını ve hangi taraftan tehdit geldiğini seçebilmeli. 360 birim genişlikte ve kendi telefonda dene. İki kişiye açıklama yapmadan göster. Kaç saniyede ilk eylemi bulduklarını ve neyi yanlış okuduklarını not al.
2. Karşılaştırmada aynı kamera, aynı canlı sürüm ve benzer poz kullan. Biri sahneyi kurar. Bir bağımsız inceleme önce gördüğü kusuru ve konumunu yazar. Teknik kontrol ayrı kalır. Zayıf görünüşe yüksek otomatik puan verildiğinde, aynı çekime insan gözüyle yeniden bak.
3. Ayrı kapatma testleri yap. UI kapalıyken hiçbir sayaç, sekme, logo ve bilet kalmamalı. Mira çizicisi kapalıyken arka dekorda ikinci Mira olmamalı. Pırpır ve çekiç ayrı kapatılabilmeli. Efekt kapalıyken Bit’in önünü görebilmelisin.
4. Harekette eklem kopması, ayak kayması, yanlış yön, yüzü örten efekt, teker gibi dönen gövde ve döngü sıçraması kontrol edilir. Klibi normal hızda ve dörtte bir hızda izle. Durağan PNG üzerinden akıcılık kararı verme.
5. İlk cihaz denemesinde tek oyuncu ve tek düşman, sonra gerçek tipik dalga, ardından yoğun dalga. Telefon, çözünürlük, grafik kademesi, düşman/mermi sayısı, CPU/GPU kare süreleri ve bellek kaydedilsin. Hedef 60 FPS için kare başına yaklaşık 16,7 ms, ekonomik 30 FPS için 33,3 ms. Önceki kalite planının p95 hedefi bunlar. Isınma için 15 dakika ve mümkünse iki cihaz. Profili kesintisiz ekran kaydından ayrı ölç. 80 böcek ve 160 mermi örneği isteğe bağlı sentetik yük. Bu pakette FPS sonucu bulunmuyor.
6. Darboğazı ölçmeden tüm dokuları küçültme. İlk cihaz denemesinde Mira kaynak atlasının 1024 ve 2048 içe aktarımını, ikonların 128 ve 192 sürümünü cihazda karşılaştır. Üçgen, gölgelendirici, animasyon, çizim, şeffaf katmanlar ve belleği ayrı izle. Önce ikincil parçacık ve uzaktaki gölgeyi azalt. Hasar uyarıları, kontroller ve karakter kimliğini koru.

## Burada sınananlar

Blender 4.3.2’de FBX’ler yeniden açıldı. Hazır klip süreleri, UV’ler, temel kemik ağırlıkları, hareket örnekleri ve dokular için raporlar Denetim dizininde. Bir animasyonsuz üst nesne üzerinde yerleşim denendi. Bu ölçüm Unity’de Animator, kamera ve kök konumunun ayrıca sınanmasını gerektirir. Orman Mira, Gece renkli Bit, oturma, savaş yerleşimi, köşe renkli GLB’den doku ve tek nesneye beş hareket üretimi ayrı örneklerle çalıştı. Sera ikonu SVG’den PNG’ye çevrildi.

Windows başlatıcıları, Antigravity’de ajan yükleme, TripoSR ile NVIDIA çıkarımı, Unity, dokunma ve Android performansı bu ortamda çalıştırılmadı. TripoSR yokken komutun işlemi durdurduğu kontrol edildi. MP4 sessizdir. Savaş ekranının sonunda inceleme için kısa bir sabit kare var.

## Bir sonraki üretim kuralı

Her varlığa “nerede görünüyor, neyi ifade ediyor, hangi ölçekte okunuyor, hangi parça hareket ediyor” sorularını sor. Önce bir örnek hazırla. Uygunsa görünüş varyantını aynı iskeletle çıkar. Farklı işlevli düşmana farklı siluet ver. Örneğin Kovan Taşıyıcı için boyalı Bit kopyası yerine geniş sırt kesesi, yavaş ağırlık aktarımı ve doğum öncesi açılan kapak gerekir. Bunun için yeni geometri, bağlantı, hareket ve gerçek oyun olayı ayrı işlerdir.

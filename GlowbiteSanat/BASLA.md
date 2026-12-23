# GLOWBITE • Gece Serası

Ali, ilk denemede sadece menüyü değiştir. Sonraki denemede aynı Mira’yı bir böcekle karşılaştır. Geçen bölüm, Polen, silah, harita ilerleyişi ve oyun kuralları aynen kalsın.

## İlk üç adım

1. Klasörü Unity proje köküne aç. Örnek yerleşim `C:\Oyunlar\Glowbite\GlowbiteSanat\BASLA.md`. `GlowbiteSanat` ve `Assets` kardeş klasörler. Paketin tamamını Assets içine sürükleme. Eski GorselV2 ve yerel model klasörlerini koru.
2. Önce `Prova/Glowbite_Hareket_Provasi.mp4` videosunu ve `Prova/Menu.png` görüntüsünü aç. Ardından Unity projen açıkken Antigravity’ye şu tek cümleyi ver.

> GlowbiteSanat/00_BASLA.txt içindeki “AJANIN UYGULAYACAĞI İŞ” bölümünü oku ve uygula. Yalnız menü görevinde kal.

3. Açılan ilk ekranı kendi telefonun kadar küçült. Pırpır, iki göz, iki bot, bilet ve alt sekmeler aynı anda okunmalı. Yazılar gerçek kayıtla değişmeli. Yüzde parlak delik veya menü metninin altında ışık varsa önce kaynağını buldur. Görünümü beğendiğinde aşağıdaki ikinci komuta geç.

> GlowbiteSanat/06_SAVAS.txt dosyasını oku. Sadece Cam Sera’nın ayrı bir sunum kopyasında ilk 20–30 saniyeyi uygula. Mevcut mantığı koru ve telefondaki video ile Editör görüntüsünü ayrı raporla.

İkinci görev 06 adını eski GorselV2 numaralandırmasından alır. Aradaki ekranları otomatik başlatmaz. Bu iki denemeyi geçmeden yeni biyom, düşman ordusu veya menü sistemi üretme.

## Hangi dosya ne işe yarar?

| Klasör | Kullanım |
|---|---|
| 00_BASLA.txt | Antigravity tanımlarının kurulumu ve ilk iş. |
| OTOMASYON.md | Sonraki varlıklar için yerel üretim komutları. |
| DOSYALAR.csv | Dosya yolu, işlevi ve boyutu ile tam liste. |
| Prova | Bakılacak PNG ve MP4. Bunlar Blender’da hazırlanmış hareket ve kompozisyon örnekleri. Unity’ye taşınmayacak. |
| Aktarim | Sadece o görevde kullanılan FBX, doku, simge, yazı tipi ve görsel parçaları buradan seç. |
| Kaynak | Düzenlenebilir Blender sahneleri, SVG çizimleri ve Blender 4.3.2 üretim betikleri. Oynatmak için zorunlu değil. |
| 01_ANTIGRAVITY.txt | Menü için tek iş emri. |
| 06_SAVAS.txt | Çekiçli hareket denemesi için ikinci iş emri. |
| URETIM.md | Sonraki varlıkların ölçüleri, dosya eşleştirmesi ve bağımsız kontrol listesi. |

## Neyi satın almaya gerek yok?

FBX ve PNG hazır. Bu deneme için ücretli model, otomatik rig üyeliği, görsel API’si, yeni MCP veya ayrı Python gerekmiyor. Modeli düzenlemek istersen Blender’da Kaynak içinden ilgili dosyayı aç. Video ve dosyaların hepsi yerel kullanılabilir. Mevcut editör veya ajan aboneliklerinin koşulları geçerlidir.

## Denemenin sınırları

Burada çalışan Unity projesi veya Android derlemesi bulunmuyor. Blender önizlemesi canlı kayıt sayılmaz. Menüde yalnız karakter ve arka tramvay hareketli, arayüz örnek değerlerle dizildi. İkon ve yazıların oyundaki işlevlerini mevcut bileşenlerin sağlayacak. Savaş önizlemesi, yön ve yürüme denemesi. Oyuncu kontrolü, hasar, HUD, efektler, ses ve performans kontrolü Unity turuna ait.

Menüde uzak cam, saksı ve bank tek bir sabit çizimde birleştirildi. Bu, düşük maliyetli sabit kamera denemesi. Önceki çok katmanlı hedefin sadeleştirilmiş hâli. Karakter, arkadaşı, çekiç, tramvay, yazılar ve bilet ayrı kaldı. Kamerayı gezdirmek veya saksıları tek tek büyütmek istediğinde yalnız gereken parçayı ayrıca üret. Cam Sera savaşında her şey gerçek 3B parçalarla yerleşiyor.

## Sonraki iki ekran

- **Sera.** Oyuncu bir saksıya dokunur. Filiz açılır, alt çekmecede bitkinin adı, ilerleme ve tek kullanılabilir işlem görünür. Hareketsiz bitki bile dolu, boş ve hazır hâllerini şekliyle anlatmalı. Mevcut verinin desteklemediği bonus ekleme.
- **Atölye.** Seçili silahın 3B görüntüsü yukarıda yer alır. Altta aynı kart düzeninde silahlar, seçili işareti ve gerçek değer farkı vardır. Seçimde Kök Çekici bir kere örnek vuruş yapar. Silah değişince hem vitrin hem savaş bunu gösterir. Arkadaki Devam Et düğmesi panel açıkken dokunma almaz.

İlk iki sahne işe yaradığında bu parçaları tüm oyuna yay. İlerlemeyi ayrı ekranlarda tekrar tekrar anlatmak yerine Mira’nın tuttuğu silah, seradaki yeni çiçek ve seçilen pet üzerinde göster.

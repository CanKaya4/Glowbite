# Antigravity ile kendi bilgisayarında üretim

İlk menü denemesi için bu sayfayı geçebilirsin. Hazır FBX ve PNG dosyaları pakette. Aşağıdaki düzen sonraki siparişleri aynı ölçülerde üretmeye yarar.

## Bir kez yapılacaklar

1. ZIP’i proje köküne çıkar. Proje kökünü Antigravity’de aç. İlk komut 00_BASLA.txt içinde. Ajan, yalnız iki tanımı projenin .agents dizinine ekler. Mevcut dosyalar korunur. Elle kurmak istersen Antigravity/agents/gb-sanat-ustasi.md dosyasını .agents/agents/ altına, Antigravity/skills/gb-atolye klasörünü .agents/skills/ altına kopyala. Projenin kökündeki .agents dizinini başka bir klasörle değiştirme.
2. Yeni yerel görüşmede /gb-atolye komutunu ve gb-sanat-ustasi adını kontrol et. Listede görünmezse proje kökünü kontrol et, tanım dosyalarını doğrudan okut. Bilgisayarındaki Blender’ı çalıştırmak için yerel oturum seç. Komutlar için açık bir web sunucusu gerekmez.
3. Yeniden model ve klip üretiminde [Blender 4.3.2](https://download.blender.org/release/Blender4.3/) ile sınandı. Hazır parçaları Unity’ye almak için ayrıca Blender gerekmez. URET.cmd, Windows altında Program Files ve PATH’e bakar. Farklı konum için GlowbiteSanat/Blender_Yolu.txt oluşturup ilk satıra blender.exe tam yolunu tırnaksız yaz. Farklı sürümde önce küçük kontrolü dene. Yeni Blender sürümlerinde animasyon API’si değişebilir.
4. PowerShell’de Unity proje kökünden `& ".\GlowbiteSanat\URET.cmd" kontrol` çalıştır. Her iş Ciktilar içinde yeni, farklı bir klasör açar. Sonuc_Atolye.json ile dosya listesini, ilgili denetim dosyasıyla ölçümü incele. Hata.txt oluştuysa bitmiş sayma. İşler Assets dizinine otomatik yazmaz.

## Ne söyleyebilirim?

- `/gb-atolye Mürdüm Bit’in Gece varyantını üret. Bit.fbx, BitPalet.png ve dört klibin ölçümünü ver. Yeni tür diye kaydetme. Unity’ye aktarma.`
- `/gb-atolye Mira için Orman kostümünü çıkar. Mevcut hareket sürelerini koru. Yalnız kostüm değişiyorsa atlasın yeni bir materyal kopyasında kullanılmasını öner.`
- `/gb-atolye Atölye için şeffaf, tek renk 24 birimlik bir çekiç simgesi çiz. Geçerli simgelerle kalınlığı karşılaştır. SVG ve 192 px PNG hazırla.`
- `/gb-atolye Verdiğim tek saksı resmini kurulu yerel araçla statik modele dönüştür. Kaynak resme dokunma. Arkasını, UV’yi ve ölçeği kontrol et. Sonucu önce taslak olarak göster.`

## Yerel komutlar

Aşağıdaki satırları GlowbiteSanat dizininde PowerShell ile çalıştır. Antigravity de aynı şeyleri yapabilir.

| İstek | Komut | Beklenen sonuç |
|---|---|---|
| Hazır yedi modeli denetle | `.\URET.cmd kontrol` | FBX başına rapor, doku, UV, üçgen, varsa kemik ve klip örneklemesi |
| Tek FBX incele | `.\URET.cmd incele "Aktarim\Sera\Bit.fbx"` | Yeni klasörde Bit_denetim.json |
| Oturuşu yeniden kur | `.\URET.cmd menu` | Safran Mira’nın oturan sürümü, FBX, atlas, iki poz ve kaynak |
| Savaşçı Mira | `.\URET.cmd mira Orman` | Safran, Orman veya Gece seçeneklerinden biri. FBX ve atlas Unity/MiraLocal/Art altında |
| Düşman ve çevre | `.\URET.cmd bit Bakir` | Murdum, Bakir veya Gece. Aynı iskelet ve hareketlerle kabuk renkleri. Çevre parçaları da çıkar |
| Savaş örneği | `.\URET.cmd savas` | Aktarim altındaki ana parçalarla iki kare ve Sera.blend. Son oluşturulan varyanta kendiliğinden geçmez |
| Köşe renklerini dokuya aktar | `.\URET.cmd renk "Arac\Ornek\Pirpir_Renk_Deneme.glb"` | Tek statik, köşe renkli ağdan UV, Renkli.png, FBX ve GLB |
| Tek nesne hareketi | `.\URET.cmd nesne "Arac\Ornek\Pirpir_Dokulu.glb"` | Hover, Turn, Hop, Lunge ve Hit. Nesne bütünüyle hareket eder. Uçan ödül, salınan aksesuar için uygundur |
| İkon dışa aktar | `.\URET.cmd ikon "Kaynak\Ikonlar\Can.svg"` | [Inkscape](https://inkscape.org/) kuruluysa yerel bağımsız SVG’den 192×192 şeffaf PNG |
| Tek resimden dekor | `.\URET.cmd resim "D:\Cizimler\saksi.png" 0` | Kurulu TripoSR yardımcı ortamı ile Ham.glb, ardından Blender’da statik Renkli.fbx ve Renkli.png |

Renk ve resim komutlarının sonuna gerekirse X düzeltme açısı olarak 90, -90 veya 180 yaz. Girdiyi tam yolla ver. Komut satırına güvenmediğin metinleri yapıştırma. Yeni bir taşıyıcı projede çalıştırmadan önce kaynaklarını gözden geçir.

## Görselden 3B’ye isteğe bağlı kurulum

Önce basit bir saksı veya sandık üzerinde dene. Tüm karakter paftası, gölge, arka plan veya üç ayrı kamera görüntüsü verme. Tercihen saydam PNG içinde tek nesne, çapraz görünüş ve dış çizgi çevresinde boşluk kullan. Altı ayaklı düşmanda eklemleri elle tasarlanmış Bit reçetesi daha güvenilir.

- Daha önceki **TripoSR_Windows** yardımcısı kuruluysa onun dizinini GlowbiteSanat/TripoSR_Yolu.txt ilk satırına koy. Bu yardımcı app/uygulama.py ve .venv/kurulum-tamam bekler. Rastgele bir GitHub klonu veya sadece Python yolu aynı yapıya uymaz.
- Yardımcı kurulu değilse Arac/TripoSR_Windows/OKU.txt içindeki gereksinimleri incele. Windows ve NVIDIA CUDA için hazırlanmış yardımcı, 64 bit Python 3.11 veya 3.12 ister. Uygun makinede bu klasörü proje dışında, örneğin D:\AI\TripoSR_Windows altına kopyala. Klasördeki 1_KUR.cmd bir defalık indirme yapar. Sonra yolu yukarıdaki metin dosyasına yaz. ZIP model ağırlıklarını taşımaz. Bu aşamayı isteyen kişi ayrıca başlatır. Blender işlemlerini bağımsız kullanabilirsin.
- Üretimde OOM görürsen açık GPU uygulamalarını kapat. Arac/Ayarlar.json içinde tripo.geometri ilk denemede 192, gerekirse 160 veya 128 kullan. Ekran kartın sınanmadı. Bu rakamlar performans sözü değildir.
- Şekil çıkarma başarılı olup renk aşaması başarısız olursa Ham.glb dosyasını sakla. Renkli ama dokusuz köşe verisi ile önceden dokulu GLB farklı girdilerdir. Araç eksik köşe renginden kıyafet uydurmaz. Siyah, gri veya eksik arka yüzleri gözle incele.
- Bir fotoğraf arka tarafı tarif etmez. Ham ağın oyun ölçeğini, yüz sayısını, kapalı boşluklarını ve keskin kenarlarını denetle. Gerektiğinde Blender’da temizle ve sadeleştir. Hareket edecekse parçaları, eklem yerlerini, ağırlıkları ve hareket kliplerini ayrıca tasarla. Yeni anatomi otomatik üretilmiyor. Aynı karakterin her kostümü için geometriyi yeniden tahmin ettirme.

## Hangi araç ne kadar otomatik?

Atölye yeni bir yapay zekâ modeli eğitmez. Betikler belirli varlık ailelerini yeniden üretir. Ajan yeni model, simge veya poz için ilgili Blender ya da SVG kaynağını yazabilir. Dayanıklı sonuç, küçük bir parça üretip yeni dosyayı açarak ve oyun kamerasından görerek alınır. Açık uçlu çizim üretimi için sınırsız yerel bir görsel modeli bu pakete dâhil edilmedi. Ek ücretli API çağrısı yoktur. Kuruluşundaki ajan kotası, donanım, indirme ve elektrik maliyetleri ayrıca geçerlidir.

## Başvuru

- [Antigravity ajan tanımları](https://antigravity.google/docs/subagents/)
- [Antigravity görev komutları](https://antigravity.google/docs/skills/)
- [TripoSR kodu ve tek görüntü yöntemi](https://github.com/VAST-AI-Research/TripoSR)
- [Blender arka plan seçenekleri](https://docs.blender.org/manual/en/latest/advanced/command_line/arguments.html)

Kullanılan önceki yerel Mira üreticisinin gerekli parçaları ve TripoSR_Windows yardımcısı burada bir araya getirildi. TripoSR tarafının kaynak sürümü, lisans dosyaları ve ek gereksinimler Arac/TripoSR_Windows içinde. Open Sans dosyalarının lisanslarını kendi klasörlerinde koru.

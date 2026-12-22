# GLOWBITE · Görsel üretim ve denetim

Bu eklenti bir Unity projesi için sanat şablonudur. Dokuz ekran, iki model paftası, bir hareket provası, üretim tarifleri ve kanıta dayalı inceleme içerir. PNG’ler model, çalışan oyun, katmanlı kaynak veya lisanslı font dosyası değildir. Ajanın bilgisayarında erişebildiği araçlar sonucu belirler.

## Bir kez yerleştir

1. Paketi önce ayrı bir klasöre çıkar. Projenin kökünü Assets, Packages ve ProjectSettings’i birlikte görerek doğrula. Bu üçü yoksa sadece referansları incele. Mevcut projeni koru.
2. Bu dosyayı, GorselV2 klasörünü ve gizli olabilen .agents klasörünü aynı köke **içerikleri birleşecek** şekilde kopyala. Assets’in içine koyma. Çakışan kişisel dosyaları ezme. Kök altındaki yol .agents/skills/gb-gorsel/SKILL.md olmalı. Başka bir .agents katmanı açma.
3. Antigravity’de bu kökü aç, yeni görüşmede / yaz ve gb-gorsel’i bul. Önce yalnızca aşağıdaki komutu çalıştır.

~~~text
/gb-gorsel kontrol
~~~

Ana ajan kökü, görsel okuyabilmeyi, üretici erişimini, iki yeni hakemi, Unity bağlantısını ve kayıt alabilmeyi ayrı ayrı raporlar. Biri yoksa kullanılabilir kısmı yapar. İki komutu aynı anda başlatma. Yeni bir paket, internet hizmeti veya API anahtarı şart değil. Gerçek çalışma ve görüntü üretimi için ilgili araçlar oturumda ayrıca bulunmalı.

## İlk görsel hedef

~~~text
/gb-gorsel deneme 06 ekip
~~~

Bu görev yalnızca Cam Sera’daki İkiz Darbe için ayrı bir hareket denemesi ister. Oynanış prototipin yoksa sunum provası yapılabilir. Proje kökü geçersizse oyun yazılmaz. Doğru 3B modeller yoksa öncelik siluet, kamera ve zamandır. Deneme modeli nihai sanat olarak onaylanamaz. Model ve iskelet gerçekten mevcutsa onları bağla. Ayrı bir oynanış sistemi üretme. Önceki T04 varsa gerçek birleşimden alınan olayı kullan. Yoksa temsili ikinci yay olduğunu kayda yaz.

## Bir sonraki ihtiyaca göre tek komut seç

| İstek | Mesaj |
|---|---|
| Yalnız temiz zemin ve duvar parçası | /gb-gorsel parca 06 zemin |
| Pırpır görseli | /gb-gorsel parca 06 pirpir |
| Ana ekranı çalışan bileşenlerle kur | /gb-gorsel sahne 01 ekip |
| Mevcut kayıt ve testleri incele | /gb-gorsel denetle 06 GorselKanit/06/deneme01 ekip |
| Yeni sanat için tarif hazırla | /gb-gorsel tarif 07 dusman |
| Yerel tek ajanla arayüz | /gb-gorsel sahne 05 tek |

“Sahne” etkin oyun görevinin kapsamındaysa çalışır. Tasarım dokümanındaki canlı sunucu, ekonomi veya diğer özellikleri kendiliğinden başlatmaz. Varsayılan tek ajandır. “ekip” bu dosyayla tanımlanan metin parametresidir. Ayrı ayrı komutları göndermeden önce mevcut işin bitmesini bekle. Normal /gb-gorev akışı yalnız kendi testçisiyle hakemini kullanır. O tur bittikten sonra yeni komutla görsel inceleme isteyebilirsin.

## Kısayol görünmezse

~~~text
Proje kökündeki .agents/skills/gb-gorsel/SKILL.md dosyasını aç. Girdi olarak "kontrol" kullan. Yalnızca ön kontrolü yap. Erişemediğin üretim, resim okuma veya bağımsız denetim aracını varmış gibi raporlama.
~~~

Kişisel kurulumda menü ve yetkiler sürüme göre değişebilir. Ayrı hakem çalışmıyorsa tek ajan öz incelemesi yap ve bağımsız denetimi açık bırak. Görsel okuma yoksa yazılı değerlendirme ile sanat onayı verme. Kayıtlar ana ajanın vereceği kimlik altında GorselKanit içine gider. Bu dizini Build’e ve kişisel veri içeren yakalamaları paylaşıma gönderme.

## Nereden başlarım?

- GorselV2/Galeri.html dokuz yeni tasarımı ve yüklediğin yerel PNG veya videoyu yan yana gösterir. Dosyayı klasöründen aç. İnternet gerekmez.
- GorselV2/Glowbite_Hareket_Provasi.html ikinci yayı milisaniye milisaniye gösterir. Zaman ve poz örneğidir.
- GorselV2/Rehber/Sanat.md kısa görsel sözlük ve yeniden kullanılacak tariftir.
- GorselV2/Rehber/Kabul.md, Formlar ve Araclar dosyaları hakemin doğrulayacağı kanıtı tanımlar.
- Tamamen kaldırmak için sadece bu ekle gelen dosyaları proje dışına al. Kendin ya da ajanların sonradan ürettiği varlıkları ve .meta kimliklerini koru.

## Resmî belgeler

[Antigravity proje komutları](https://antigravity.google/docs/skills/) · [Alt ajanlar ve görüntü üreticisi](https://antigravity.google/docs/subagents/) · [Proje kuralları](https://antigravity.google/docs/rules/) · [Unity bağlantısı için isteğe bağlı eklenti](https://docs.unity.com/en-us/ai/unity-plugin/antigravity) · [Unity ekran yakalama](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/ScreenCapture.CaptureScreenshotAsTexture.html). Eklentinin bulunması editörün bağlandığını kanıtlamaz.

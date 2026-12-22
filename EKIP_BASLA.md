# GLOWBITE • Antigravity ile başlama

Bu küçük ek, daha önce hazırlanan Glowbite_Antigravity.zip içindeki proje talimatlarını tamamlar. Çalışır bir Unity projesi içermez. Unity ve Antigravity'yi bu dosyalar kurmaz.

## Bir kere yap

1. Paketleri önce ayrı geçici klasörlere çıkar. Önceki paketin Glowbite dizinindeki AGENTS.md, DURUM.md ve Gorevler, kendi Unity projenin kökünde bulunmalı. Assets, Packages ve ProjectSettings burada görünür.
2. Bu yeni paketteki Glowbite_Ekip klasörünün **içeriğini** aynı köke kopyala. .agents klasörlerini birleştir ve eski içeriği koru. Yeni bir .agents/.agents katmanı oluşturmamaya dikkat et. Kendi projenin aynı adlı özel dosyaları varsa bunları ezme. İstersen önce Git ile bir başlangıç kaydı al.
3. Unity bağlantısı için Ekip/UNITY.md içindeki bir defalık kuruluma bak. Unity eklentisi görev bilgisini, Unity CLI ile Pipeline çalışan editör bağlantısını sağlar. Kurulum olmadan da proje talimatlarını kullanabilirsin.
4. Antigravity App içinde Unity kökünü aç. Yeni sohbette / yazıp gb-gorev seçeneğini ara. Çıkmıyorsa kök klasörü ve .agents/skills/gb-gorev/SKILL.md yolunu kontrol et. Aşağıdaki düz metin yedeğini de kullanabilirsin.

## İlk deneme

Her komutu ayrı mesaj olarak gönder. Tekrar edilen komutun aynı işi yeniden yürütme olasılığı vardır. T00 zaten yapıldıysa mevcut ortamı ve son görevi kontrol et.

~~~text
/gb-gorev T00
~~~

Ön kontrol tamamlandıysa ilk sahneyi ve bağımsız incelemeyi dene.

~~~text
/gb-gorev T01 ekip
~~~

Sıradan tek görev için örnek.

~~~text
/gb-gorev T02 tek
~~~

Görev kodu ve son sözcük özel talimatta okunur. "tek" ile tek ajan, "ekip" ile ana ajan ve iki özel alt ajan istenir. Bunlar /swarm ile birleştirilecek bayraklar değildir. Görevi yalnız kendi sıranda çalıştır. Aynı sahne için ayrı sohbet başlatma.

## Komut görünmüyorsa

~~~text
Proje kökündeki .agents/skills/gb-gorev/SKILL.md talimatını aç ve T00 için uygula. Yalnızca ortamı kontrol et. Sonra dur. gb-testci ve gb-hakem özel alt ajanlarını gerçekten keşfedip keşfedemediğini, keşif bilgisi erişilebiliyorsa belirt. Dosya varlığı ile çalıştırma kanıtını ayrı raporla.
~~~

T01 sırasında ayrı ajanlar kullanılamıyorsa görev akışını tek başına inceleyebilir veya Ekip/SWARM.md içindeki yerleşik yöntemi ayrı bir denemede kullanabilirsin. Aynı çalışmayı iki kez başlatma. Testçi terminal ve test dosyaları için yetkilidir. Yalnız atanmış test yollarına yazması talimatla sınırlandırılır. Hakemin araç listesi yalnızca okuma ve mesaj içindir. Antigravity izinlerini ayrıca kontrol et. Ekip sayısı ve düzeltme turu sınırı bir istemdir, otomatik harcama tavanı sağlamaz.

## Diğer dosyalar

- [Unity ve test bağlantısı](Ekip/UNITY.md)
- [İlk sahne ile İkiz Darbe için Swarm metinleri](Ekip/SWARM.md)
- [İlk beş görevde denenmesi gereken hatalar](Ekip/ORNEKLER.md)
- [Resmî kaynaklar](Ekip/KAYNAKLAR.md)

## Geri alma

Önce çalışan ajanları durdur. Bu ekle gelen gb-hakem.md, gb-testci.md ve gb-gorev klasörünü proje dışına taşı. Ekip rehberleri pasif belgelerdir. İlk paket ve Unity dosyalarına dokunma. Kullanıcı tarafından ayrıca kurulan Unity paket ve eklentileri bu taşıma ile kaldırılmaz.

# Swarm nasıl çalıştırılır?

Bu, özel /gb-gorev akışının alternatifidir. Aynı görev için ikisini ayrı sohbetlerde eşzamanlı başlatma. Antigravity App içinde proje sohbetine /swarm yaz, Tab ile seç ve aşağıdaki metinlerden birini ekle. Uygulama /swarm komutunu zaten eklediyse ikinci kez yazma. T00 ön kontrolünün başarılı olduğunu ve istenen görevin sırasının geldiğini doğrula.

## T01 • İki işçi, bir doğrulayıcı

~~~text
GLOWBITE için yalnız Gorevler/T01.md görevini uygula. Önce AGENTS.md ve DURUM.md ile başla. T00 eksikse yalnız eksiği bildir. İki uygulama işçisi ve bir bağımsız @verifier yeterli. Üyelerin yollarını, girdi/çıktı sözleşmesini ve bitti ölçütünü panoya yaz.

@oyun tek sahne sahibi. Mira, kamera, hareket, bir Bit ve otomatik İğne. Üretim kodu ve sahne dosyalarını yalnız o düzenlesin. @test yalnız test dosyalarını yazsın. Önce kabul örneklerini belirlesin. Girdi bırakma ve iptal, sınırda hareket, 12 cana tek 12 hasar, yeniden başlatmada ikinci oyuncu oluşmaması denensin. Test altyapısı gereksiniminde uygulama sahibi ile anlaşsın. Aynı dosyaya yazmayın.

Dosya değişiklikleri birleşip durduktan sonra Unity'yi yalnız @verifier kullansın. Ekip/UNITY.md doğrulama bölümünden doğru projede derleme ve ilgili EditMode/PlayMode testlerini çalıştırsın. Testleri değiştirmesin. Test sayısını, adlarını ve güncel kısa sonuçları versin. Test yoksa geçme. Telefon kanıtı yoksa açık yaz. Hata varsa sahibine dön, en fazla iki düzeltme ve yeniden test turu yap. Sonucu ve eksikleri tek özetle bildir. DURUM.md dosyasını finalde sadece @oyun güncellesin. T02'ye geçme. Dış paket veya canlı servis ekleme.
~~~

## T04 • İlk anlamlı paralel iş

~~~text
GLOWBITE T04 için AGENTS.md, DURUM.md ve Gorevler/T04.md ile başla. T03 hazır değilse oyunu genişletme. Yalnız demo kapsamı. İş listesini panoya koy, çalışan kodun gerçek sınıf adlarını ve sahiplerini kararlaştır. Yeni ajanlar başka ekip başlatmasın.

@kural yalnız saf C# seçim ve evrim kuralı üzerinde çalışsın. @sahne tek Unity sahnesi sahibi olsun, Pırpır ve çift darbe sunumunu bağlasın. @test yalnız test dosyalarına yazsın. Önce davranış sözleşmesi, sonra paralel uygulama. Farklı kopyalar kullanıldıysa tüm değişiklikleri test edilecek aynı kopyada birleştir.

@verifier salt okunur incelemeyi ve tek Unity koşusunu yönetsin. Ekip/UNITY.md doğrulama bölümünü kullan. P1 M1 M2 M3 ile Hilal, P2 ile İkiz Darbe, P1 P1 reddi ve her ikinci yaydan 0,25 sn sonra tek yankı ölçülsün. Yankı kendini tetiklemesin. Önce test farkını, ardından üretimi denetle. Son değişiklikten sonra kanıt yenilensin. Sorunları sahibine gönder, en fazla iki düzeltme turu. Güncel başarılı, başarısız ve çalıştırılmayan kontrolleri ayrı bildir. DURUM.md dosyasını sadece @sahne son özetle güncellesin. Başka özellik veya paket ekleme.
~~~

## Panoya ne zaman müdahale etmeli?

- Aynı sahneye iki kişi yazıyorsa "Sahneyi tek kişiye bırakın, ikinci kişi salt okunur inceleme yapsın."
- Ekip raporları tekrar okuyorsa "Görevin işaret ettiği sayfalarla sınırlayın. Sonucu 10 satırda birleştirin."
- Sadece derleme yapıldıysa "Son değişiklikten sonra gerçekten koşan test adlarını ve çıktıyı gösterin. Yoksa eksik kanıt olarak kapatın."
- Kotayı korumak istiyorsan "Yeni işçi eklemeyin. Mevcut işi toparlayın ve kalan açığı yazın."

Buradaki isimler koordinatöre verdiğin rol önerileridir. Swarm'ın yerleşik doğrulayıcısı, özel gb-hakem dosyasıyla otomatik olarak aynı kişi olmaz. Paylaşılan pano görevleri herkese gösterir. Günlüklere gizli anahtar, kimlik veya özel veri eklemeyin.

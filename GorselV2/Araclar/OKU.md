# Kullanım sınırları

Önce Rehber/Kabul.md dosyasındaki klasör ve kanıt biçimine bak. denetle.py Python 3.9+ ile yerel çalışır. Şablonu olduğu gibi verirsen eksik kanıt döner. Deneme verisini gerçek sonuç klasörüne koyma.

GbPoseCapture.cs.txt isteğe bağlı geliştirici örneğidir. İçeriği yalnız ihtiyaç varsa mevcut Unity sürümünde deneme dizininde inceleyerek .cs dosyasına al. Sahneye MonoBehaviour eklemez. Kurulu test sürücüsünden, doğru karenin zamanını gerçekten okuduktan sonra çağır. Play Mode'da Game görünümü aktifken, grafikli ortamda bir kare için tek çağrı yap. Editörün batch modunda WaitForEndOfFrame ile görüntü elde ettiğini varsayma. PNG kayıt sırasında kare süresi ölçme. Telefon çıktısı uygulamanın veri dizinindedir. İnceleme için kişisel veri içermeyen test görüntülerini proje kanıt klasörüne kopyala.

CSV sütunları istenen ms, gözlenen ms, gerçek kare numarası, en ve boy. Bunları gözlenen haliyle kanıt dosyasına bağla. Görüntü zamanı oyun olay günlüğünün yerini tutmaz. 06 denemesinde 1080×1920 yedi örnek için tasarlandı. Diğer iki durum görüntüsünü ve uzun ekran denemesini mevcut editörün gerçek görüntü yakalama yöntemiyle ayrıca al. İsim, sürüm ve ölçüleri doğrula. Bu örnek kullanıcı Unity kurulumunda derlenmedi. Kamera sahne görünümünü Game görüntüsü diye kullanma.

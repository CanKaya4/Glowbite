# Bir koşu, ayrı sorumluluklar

Antigravity’nin ilk üretimi küçük ve değiştirilebilir kalmalı. Kuralları Unity sahne nesnelerinden ayırmak, aynı dalgayı otomatik sınamayı ve ileride sunucuda doğrulamayı kolaylaştırır.

| Katman | Sahibi olduğu iş | Örnek sınama |
| --- | --- | --- |
| Kurallar • C# | Can, sayaç, XP, kart yasallığı, evrim, proje katkısı. | Kart dizisi hangi evrimi üretti? |
| İçerik | Kalıcı kimlikler, sürümlü tarifler, ayar verileri. | Silinen ID eski kaydı bozuyor mu? |
| Koşu yönetimi | Hazırlık, dalga, seçim, boss, kayıt, bitiş. | Seçim ekranında kapanınca neresi açılıyor? |
| Unity görünümü | Giriş çevirisi, kamera, animasyon, ses, arayüz, havuzlar. | Efekt kapalıyken uyarı aynı mı? |
| Yerel kayıt | Geçici dosya, tutarlılık kontrolü, son sağlam kopya, sürüm taşıma. | Yarım yazma halinde son tam duruma dön. |
| Çevrimiçi hizmet | Kimlik, yetkili sonuç, ödül defteri, izinli paylaşım. | Aynı ödül iki cihazda bir kez mi? |

## Hangi dosya gerçeği belirler?

Tasarım verisindeki JSON dosyaları kimlikleri, başlangıç sayılarını ve Türkçe davranış açıklamalarını taşır. Açıklamalar doğrudan çalıştırılacak formüller değildir. Her etki için ayrı test yaz. Kimlikleri içerik adından türetme. Dengede değişiklik yapıldığında sürüm ve örnek kaydı birlikte güncelle.

> **Sürüm geçişi**  
> Her desteklenen sürüm için gerçek bir kayıt örneği sakla. Önce kopyada taşı, doğrula, sonra değiştir. Uyuşmayan eski tarifin görselini koru. Ulaşılamayan kayıt kullanıcı onayı olmadan silinmez.

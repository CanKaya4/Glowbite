# GLOWBITE v2.0 • Buradan başla

Bu paket oyun tasarımı, anti-AI-slop zanaat standartları, klan canavarı / büyük istila kurgusu ve Antigravity üretim talimatıdır. Kurulu Unity, çalışır bir proje, APK veya hazır sunucu içermez.

## İlk çalıştırma

1. Unity Hub içinde desteklenen bir Unity 6 LTS sürümü ile Android Build Support ve onun SDK, NDK ve OpenJDK bileşenlerini kur. Universal 3D (URP) şablonuyla yeni bir proje oluştur. Örnek kök `D:/Oyunlar/Glowbite`. İlk içe aktarmanın bitmesini bekle ve TextMeshPro temel paketini (Essentials) içe aktar.
2. ZIP'i önce ayrı bir dizine aç. İçindeki `Glowbite` klasörünün içeriğini, gizli `.agents` klasörü dahil, proje köküne kopyala. `AGENTS.md` ile `Assets`, `Packages`, `ProjectSettings` aynı seviyede olmalı. Var olan dosyalarda çakışma varsa iki dosyayı karşılaştır. Başka bir projeyi veya `.meta` dosyalarını ezme.
3. Antigravity'de bu kökü aç. `ILK_ISTEK.md` metnini ilk komut olarak gönder. İlk turda yalnızca ortam kontrolü (T00) ve yüksek zanaat kalitesinde ilk oynanabilir oda (T01) amaçlanıyor.
4. T01'den sonra Unity'de ajan tarafından bildirilen test sahnesini aç ve Play'e bas. Kendine şu 3 soruyu sor:
   - Parmağın veya faren yön değiştirdiğinde Mira bunu anında ve ağırlığıyla (eğilme, atkı gecikmesi, ışık izi) hissettiriyor mu?
   - Tek Bit'e isabet ettiğinde vuruşun tokluğunu (hitstop, parlama, ses, kırılma) hissediyor musun?
   - Ekranda "ucuz şablon / AI slop" hissi veren tek bir ham kapsül veya çirkin buton var mı?
5. Sonraki iletide tek görev belirt. Örnek: “AGENTS.md ve DURUM.md ile başla. Yalnızca Gorevler/T02.md kapsamını uygula. `.agents/rules/zanaat.md` kurallarına uy. Çalıştırdığın testi ve eksik kalan doğrulamayı yaz.”

## Dosya rehberi (v2.0)

- `AGENTS.md` her turda uyulacak çekirdek kurallar, `DURUM.md` devam kaydıdır.
- `Gorevler` klasörü `T00–T16` üretim sırasını verir (T14–T16 Kök Muhafızı, Büyük İstila ve Co-op/Vitrin fazlarıdır).
- `Docs` içinde 46 odaklı tasarım belgesi var (`43_Zanaat_ve_Estetik.md`, `44_Kok_Muhafizi.md`, `45_Buyuk_Istila.md`, `46_Klan_Vitrini.md` yeni eklendi). Dizin için `DIZIN.md` dosyasını aç.
- `TasarimVerisi` sabit kimlikler, denge tabloları ve otomatik test girdileridir (`kok_muhafizi.json`, `klan_savasi.json`, `vitrin_ekonomi.json`, `klan_testleri.json` eklendi).
- `.agents/rules` ve `.agents/skills` içinde `zanaat.md` kuralı ile `gb-klan` becerisi eklendi. Kurulumdaki ajan bunları otomatik algılamazsa ilgili dosya yolunu komuta ekle.
- `Sanat` klasöründeki eskizler ve ses yalnızca renk/atmosfer/ritim hedefi gösterir; **asla oyuna doğrudan kesilip yapıştırılmaz**.

## Sınırı koru (Fazlama disiplini)

Büyük hayalimiz (Kök Muhafızı, Büyük İstila, 3 kişilik eşzamanlı baskın, Klan Vitrini) bu pakette uçtan uca tasarlandı; ancak üretim sırası disiplinlidir:
- **Faz 1 (T00–T07):** Tek parmak çekirdek savaş, 6 dal / 15 birleşim, zanaat görsel/UI kalitesi ve tam Cam Sera.
- **Faz 2 (T08–T12):** Canlı Tarif, İstasyon, 1v1 Düello ve Sezon altyapısı.
- **Faz 3 (T13–T15):** Dar yayın hazırlığı, Kök Muhafızı 100 TP Atölyesi ve Asenkron Büyük İstila (v1).
- **Faz 4 (T16+):** Canlı 2–3 Kişilik Co-op Baskın, Klan Vitrini (İstasyon Feneri) ve yeni iklimler.

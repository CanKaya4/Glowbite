# Kök Muhafızı • Modüler Klan Canavarı

Her klan (İstasyon), kendi koyduğu isimle benzersiz bir **Kök Muhafızı** tasarlar ve Büyük İstila savaşlarında bunu rakip klana gönderir. Bu sistem hem klanın ortak kimliğini yaratır hem de her hafta yeni bir strateji bulmacası doğurur.

## 5 Slotlu Mimari ve 100 Tehdit Puanı (TP) Bütçesi

Kök Muhafızı dört mekanik slot ve bir saf prestij/kozmetik slotundan oluşur. Tüm klanlar için **100 TP** sert bütçe sınırı geçerlidir; böylece "en pahalı parçaları tak, herkes aynı canavarı yapsın" sorunu doğmaz.

- **Kafa (Zorunlu • 20–30 TP):** Alan kontrolü, ses dalgası veya menzilli zemin tehdidi.
- **Gövde (Zorunlu • 20–30 TP):** Savunma kimliği, zayıf nokta konumu, kalkan veya sürü çağırma.
- **Kollar (Zorunlu • 20–30 TP):** Yakın/orta mesafe ana darbe ritmi veya harita bölme.
- **Bacaklar (Zorunlu • 15–25 TP):** Hareket hızı, sıçrama, kayma veya sarsılmazlık.
- **Aksesuar / Aura / Giriş Şovu (Opsiyonel • 0 TP • %0 Güç):** Taç, parlayan mantar omuz, klan sancağı, yürüyüş izi ve arenaya iniş sinematiği.

## Parça Kataloğu (v2.0 Başlangıç — 16 Mekanik Parça)

Tam sayısal değerler `TasarimVerisi/kok_muhafizi.json` dosyasındadır.

| Slot | Parçalar (TP) | Kısa Kimlik |
| --- | --- | --- |
| **Kafa** | Çan Miğferi (25), Asit Ağzı (30), Fener Göz (25), Dikenli Taç (20) | Ses halkası / zehir göleti / odak ışını / hızlı koni atışı |
| **Gövde** | Demir Kabuk (30), Kovan Gövde (25), Kristal Çekirdek (25), Yosun Zırh (20) | Önden %35 azaltım / %75-50-25 sürü / ayna sekmesi / yenilenen küçük kalkan |
| **Kollar** | İkili Tokmak (25), İpek Ağı (20), Kıskaç Halat (30), Fırtına Püskürtücü (25) | İç-dış halka / kesilebilir bariyer / çekme-savurma / elektrikli şerit |
| **Bacaklar** | Sıçrayan Pençe (20), Ağır Kök (15), Buz Kayağı (25), Kırkayak Adımı (20) | Halka sıçraması / +15% can & itilmez / hızlı kayma izi / akıcı kovalama |

## Parçalar Nasıl Açılır?

- Tüm 16 mekanik parça **yalnızca oynanışla** açılır (İstasyon haftalık ortak projeleri, bireysel zaferlerden gelen Kök Taslakları ve klan savaşı katılımı).
- Para ile TP limiti artırılamaz, gizli güçlü parça satılamaz.
- **İklim Sinerjisi:** Her haftanın savaş iklimi (Cam Sera, Kızıl Bahçe, Kutup Hattı, Ayna Çölü, Yörünge) belirli mekanik etkileşimleri öne çıkarır (ör. Cam Sera suyunda Fırtına Püskürtücü parlar; Kutup Hattı rayında Ağır Kök vagon çarpışmasına direnir). Bu sayede tek bir "en iyi canavar" metası oluşmaz.

## Görsel Prestij ve Adalet Kilidi

- Üst düzey klanlar ve gerçek para ile kozmetik havuzuna katkı yapan klanlar, Kök Muhafızı’na **efsanevi malzeme kaplamaları** (Obsidyen Cam, Altın Polen, Yıldız Porseleni), **özel aura efektleri** ve **arenaya giriş kükremesi** takabilir.
- **Kırmızı Çizgi:** Kozmetik katman hitbox yarıçapını, uyarı çizgisinin rengini (#FF4F5A), haberci süresini (>= 0,85 sn) ve hasar/can değerlerini **sıfır (%0)** değiştirir.

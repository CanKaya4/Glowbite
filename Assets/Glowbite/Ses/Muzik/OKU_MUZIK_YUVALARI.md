# Dinamik Müzik Yuvaları

Bu klasöre iki adet döngüsel (loop) müzik dosyası (`.ogg`, `.wav` veya `.mp3`) bırakabilirsiniz:

- `Kesif.ogg` (veya `Kesif.wav`) — Sakin keşif / normal dalga katmanı.
- `Aksiyon.ogg` (veya `Aksiyon.wav`) — Kuşatma, boss veya yoğun dalga katmanı.

Dosyaları bıraktıktan sonra:
1. Unity üst menüsünden **`Glowbite/Ses/Muzik Kliplerini Bagla`** komutunu çalıştırın; **veya**
2. Sahnede `SeraSesKontrolcu` bileşenindeki **`kesifMuzik`** ve **`aksiyonMuzik`** yuvalarına klipleri elle sürükleyin.

İki katman örnek-0'dan senkron başlar ve savaş yoğunluğuna göre eşit güçlü (`cos`/`sin`) yumuşak `crossfade` ile geçiş yapar. Klipler boşsa sistem sessiz ve hatasız çalışır.

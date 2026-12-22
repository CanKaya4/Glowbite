---
name: gb-dokunus
description: "Bir parmak hareket, kamera, dokunma hedefleri, UI mikro etkileşimleri ve savaş ekranı üretiminde kullan."
---

# gb-dokunus

Proje kökünde yalnızca ihtiyaç olan kaynağı aç. Docs/03_Kontrol.md • Docs/34_Ekran.md • Docs/43_Zanaat_ve_Estetik.md

1. Sahneyi 9:16 ve 9:20 çözünürlüklerinde aç. Çentiği ve alt sistem çubuğunu hesaba kat.
2. Dokunma kimliğini tut. Kısa dokunmayı (180 ms altı, <6 dp) sürüklemeden ayır. El değişimi, ikinci parmak ve menü kapatmayı dene.
3. İlk algılanan kare, durma gecikmesi (parmak kalkınca anında fren + 70 ms gövde toparlanması) ve yanlış seçimleri raporla.
4. UI etkileşimlerinde varsayılan statik geçiş kullanma: kart açılışında kademeli yaylanma, 180 ms dokunma yutma koruması ve dokunulan kartta net pirinç vurgu kur.
5. Sağ ve sol el için aynı üç hareketi yap.

## Teslim

Kısa deneme adımları, ilk tepki gecikmesi notu ve kalan iki giriş riski.

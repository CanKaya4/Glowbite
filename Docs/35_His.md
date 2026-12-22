# Vuruşun ağırlığı, petin kişiliği (v2.0)

Bir düşmanın öldüğünü anlamak için sayı okumak gerekmemeli. Vuruşun başlangıcı, isabeti ve ödülü farklı zamanlarda hissedilmeli. Lineer animasyon yerine el yapımı eğriler (AnimationCurve) kullanılır.

| Olay | Animasyon ve Zanaat Fikri | Ses ve Dokunma |
| --- | --- | --- |
| **Hareket** | Gövde 70 ms’de hareket yönüne yatar. Mavi atkı 100 ms geriden yaylanır. Parmak kalkınca 60 ms’de dikilip oturur. | Adım sesini gruba göre azalt. Her adımda titreşim yok. |
| **Çekiç** | 110 ms kur, 70 ms savur, 140 ms toparla. İsabette yalnız model 35 ms duraklar (hitstop) + 2 kare beyaz parlama. | Ahşap gövde, kısa tok alt ses, elit vuruşta tek nabız. |
| **Tüfek** | Namlu 50 ms geri gider, 90 ms’de yaylanır. İzin sonu hızlı söner. | Üç yakın tını sırayla çalar. Tiz ses üst üste yığılmaz. |
| **XP** | Önce yere sekme, 120–180 ms toplanma. Tek tek simgeler gruplansın. | Dört yükselen nota, ardından köke dönüş. |
| **Pırpır** | Göz kırpma, kanat katlama, çağrıda omuz etrafında tek yay. | İki notalık kimlik, savaşta daha kısa sürüm. |
| **Evrim** | 250 ms siluet değişimi, 350 ms yeni hareket gösterimi. | Müzik kısa süre çekilir. Yeni dalın motifi girer. |
| **Boss & Kök Muhafızı** | Darbe çizgisi hasardan en az 0,85 sn önce görünür. Ekip baskınında Takım Kırılması anında 200 ms kısa kamera vurgusu. | Özgün çift çan veya klan canavarının seçili kükreme tınısı. Uyarı diğer sesleri bastırır. |
| **UI Etkileşimi** | Buton basınca 60 ms’de 0,94x ölçeğe iner, bırakınca 1,03x -> 1,0x yaylanır. | İnce pirinç tıklaması / cam tınısı (jenerik bip sesi yok). |

## Sahne başına ses bütçesi

İlk denemede aynı anda 16 ses. Uyarı, hasar, pet, ortam sırasıyla önceliklendir. Aynı türden 80 ms içinde gelen küçük isabetleri grupla. Üç ayrı kaydırıcıyla müzik, efekt ve titreşim yönetilir. Lig ve Büyük İstila sırasında oyun saati giriş animasyonu yüzünden durmaz.

# Kilit kararlar

Yalnız kalıcı mimari kararlar. Değiştirmek için kullanıcı onayı gerekir; güncel iş durumu `DURUM.md` içindedir.

1. **NaN-güvenli shader:** `GlowbiteGouacheToon` ve `GlowbiteGouacheGlass` içinde `pow` tabanı `max(x, 0.0001)`, üssü `max(p, 0.5)` ile korunur; çıkış rengi `0–2` aralığına kırpılır. Neden: NaN pikselin Bloom ile beyaz patlamaya dönüşmesi.
2. **Bloom:** `clamp = 2.0` sabittir (mevcut profiller: `threshold 1.45`, `intensity 0.14`). Parlaklık Bloom artırılarak değil renk ve ışık havuzuyla kurulur.
3. **Git LFS sınırı:** `GorselKanit/`, `Karsilastirma/` ve `GlowbiteSanat/{Prova,Kaynak,Ciktilar,Aktarim,Arac}/` `.gitignore` içinde kalır. Repoya yalnız `Assets/` altında kullanılan FBX/PNG girer. Kanıtlar bu yüzden sadece üretildiği PC'dedir; sonucu `DURUM.md` taşır.
4. **8 aşamalı kapsam disiplini:** Yol haritası `Tasarim/OYUN_VIZYONU_V2.md`. Aktif odak Aşama 1 + Görsel V2 Temeli (Cam Sera). Sonraki aşamanın sistemi kullanıcı istemeden kodlanmaz.
5. **Saf simülasyon:** `Assets/Glowbite/Scripts/Simulasyon/` UnityEngine kullanmaz; sunum olayları okur, kuralı değiştirmez.
6. **Vuruş zamanı:** temas `180 ms`, yerel duraklama `35 ms`, İkiz Darbe temastan `250 ms` sonra, `%55` güç, özyineleme yok. Genel `timeScale` durdurulmaz.
7. **Kontrol ve fener savaşı:** Sol başparmak yüzen joystick, saldırı otomatik, sağ altta tek aktif skil butonu. Ana silah yalnız fener konisinde (70°, 7,5 birim) veya 1,2 birim temas mesafesinde vurur; karanlıktaki düşman loş görünür kalır. Eski "zorunlu fener yok" ve "yalnız tek parmak" kuralları geçersizdir; eski belgelerle çelişkide bu madde geçerlidir. Pil ve yakıt yoktur.
8. **Dört sınıf:** Silah sınıfı belirler: Fener Tüfeği → Fener Parlaması (9 sn), Kök Sopası → Kök Sarsıntısı (8 sn), Tohum Asası → Işık Kapanı (10 sn), Işık Eldiveni → Parlak Hücum (7 sn). Tanımlar `Siniflar.cs` ve `Skiller.cs`, sayılar `kurallar.json`. İlk testte dördü de açıktır; Polen fiyatı `classes` verisinde hazır bekler, gerçek parayla açılmaz.
9. **Minimalist Low-Poly sanat yönü (Tunic / Monument Valley çizgisi):** Eski "parlak mor/erik kabuk", "parşömen kart" ve "ıslak/tapınak taşı" ifadeleri geçersizdir; eski belge ve becerilerle çelişkide bu madde geçerlidir.
   - **Kamera:** perspektif, dikey FOV `24–28°` (şu an 24), uzakta durur; 48° eğim, 40° sapma ve oynanabilir alan (13 birim en) korunur. Adil doğuş sabitleri kameraya göre değiştirilmez.
   - **Yüzey:** fotoğraf dokusu, kir ve normal-map yok. Zemin prosedürel petrol-arduvaz karo, düşük kontrast ince derz (`Glowbite/KaroZemin`). Mira, böcek, bitki, kasa ve sera tek ışık dilini paylaşır (`GlowbiteMatIsik.hlsl`), pürüzsüzlük `0,15–0,28`.
   - **Renk:** böcek koyu mat lacivert-indigo, sıcak turuncu yalnız gözde; istisna: Kabuk'un arkasındaki küçük kor ve Koşucu'nun hücum hazırlığındaki sırt kenarı. Karanlıkta soluk arduvaz-lavanta kenar ışığı silueti korur. Kasa koyu kiremit-bakır. En doygun yüzey Mira'nın sarı yağmurluğu ve lacivert atkısı.
   - **Işık:** eğik tek Directional Light, petrol ortam; amber yalnız fener ve jeneratörde. Yere bulanık turuncu leke/disk konmaz. Fener konisi altın, kenarı temiz ve yumuşak söner, içinde 8–12 toz.
   - **Seviye kartı:** yarı saydam koyu petrol-lacivert cam, ince turkuaz kenarlık (evrim açan kartta altın), krem yazı; başlıkta yıldız yok.
   - **Kurulum:** menü `Glowbite/GorselV2/22` (`Editor/Savas08LowPolyKurucu.cs`); `09–20` arası bir menüden sonra yeniden ve en son çalıştırılır. `23` (böcek ayrımı, fener hacmi, atmosfer) onun içindedir, tek başına da çalışır.
10. **Yakın hamle (yalnız Orman Geçidi):** Sürü böcekleri temas hasarı yerine `0,35 sn` gerilme uyarısı + kısa hamle kullanır. `≥ 0,85 sn` uyarı kuralı Koşucu, boss ve alan saldırılarında aynen geçerlidir.

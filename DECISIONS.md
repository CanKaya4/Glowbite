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

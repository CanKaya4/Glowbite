---
name: gb-klan
description: "Kök Muhafızı (klan canavarı), 100 TP bütçesi, Büyük İstila klan savaşı ve İstasyon Feneri vitrini geliştirirken kullan."
---

# gb-klan

Proje kökünde yalnızca ihtiyaç olan kaynağı aç. Docs/44_Kok_Muhafizi.md • Docs/45_Buyuk_Istila.md • Docs/46_Klan_Vitrini.md

1. Önce saf C# katmanında kuralları doğrula: 4 zorunlu mekanik slot (Kafa, Gövde, Kollar, Bacaklar) dolu olmalı ve toplam Tehdit Puanı (TP) 100'ü aşmamalı.
2. 5. slot (Aksesuar/Aura) ve kaplamaların TP'ye, cana, hasara, hitbox boyutuna ve uyarı süresine sıfır (0) etkisi olduğunu otomatik testle kanıtla.
3. Her mekanik parçanın haberci süresi >= 0,85 sn ve 4,6 m/sn oyuncu hızıyla kesintisiz kaçılabilir olmalı.
4. Savaş biletleri (kişi başı 2) ve ortak can havuzu (N × 1.500 HP) sunucu/yetkili işlem anahtarıyla atomik düşülmeli; 3 kişilik eşzamanlı giriş 3 ayrı bilet tüketmeli.
5. Vitrin (İstasyon Feneri) sadece keşif/görünürlük katmanında çalışır; eşleştirme MMR'ını veya savaş parametrelerini okuyamaz.

## Teslim

TasarimVerisi/klan_testleri.json içindeki ilgili Knn testlerinin geçiş sonucu, kalan risk ve tek sonraki adım.

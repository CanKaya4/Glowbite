---
name: unity-urp-mobile
description: "Glowbite'ta C# betiği, simülasyon, sahne, prefab, materyal, shader veya URP/post-process ayarı değiştirirken kullan. Unity 6 URP mobil sınırları, .meta güvenliği ve SimulasyonDogrulama kilidi."
---

# Unity 6 URP mobil

## Sınırlar
- Sürüm `6000.7.1f1`. Unity sürümünü, paketleri ve `ProjectSettings` değerlerini istenmeden değiştirme.
- `Scripts/Simulasyon/` saf C#: `UnityEngine`/`UnityEditor` yok, vektör için `SimVektor2`. Can, kart, zaman ve ödül kuralı burada; `Scripts/Sunum/` yalnız olayları gösterir.
- Sabit değer ve kimlikler `TasarimVerisi/` dosyalarından gelir. Denge değişirse veri ve test birlikte güncellenir.

## .meta ve sahne güvenliği
- Varlığı `.meta` dosyasıyla birlikte taşı veya sil; GUID yeniden üretme. Yeni varlığın `.meta` dosyası da commit'e girer.
- `.unity`/`.prefab` YAML'ını elle düzenleme. Savaş sahnesini `Editor/Savas06SahneKurucu.cs` ve `Savas06UiKurucu.cs` üzerinden değiştir.
- Editör açıkken aynı projede `-batchmode` çalıştırma. Kaydedilmemiş sahne varsa üzerine yazma.

## Shader ve ışık
- URP uyumlu shader kullan; pembe materyal bırakma. `pow` tabanını `max(x, 0.0001)` ile koru, HDR çıkışı `0–2` aralığına kırp.
- Bloom `clamp = 2.0` kalır. Ek gerçek zamanlı Point Light yerine ışık havuzu materyali kullan.

## Mobil
- `Update` içinde ayırma (`new`, LINQ, `GetComponent`) yapma; sık efektlerde havuz tercih et.
- Yok edilen nesnenin tween'ini `OnDestroy` içinde `DOKill()` ile durdur.
- Editör FPS'i cihaz performansı sayılmaz; cihaz denemesi yoksa "çalıştırılmadı" yaz.

## Test eşiği kilidi
- `Assets/Glowbite/Tests/SimulasyonDogrulama.cs` → `SimulasyonDogrulama.TumunuCalistir(kurallarJsonYolu)`. Güncel taban: 22/22.
- Beklenen değeri veya toleransı gevşetme, test silme ya da atlama. Yeni kural yeni testle gelir; sayı azalmaz.
- Simülasyon saf C# olduğundan Unity açıkken de repo dışında geçici bir `dotnet` konsol projesiyle (`Simulasyon/*.cs` + test dosyası) koşulabilir. Bu, Unity derlemesini doğrulamaz.

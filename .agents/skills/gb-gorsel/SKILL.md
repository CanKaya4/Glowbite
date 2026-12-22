---
name: gb-gorsel
description: "GLOWBITE Görsel V2 üretim ve denetim komutlarını (kontrol, parca, sahne, deneme, denetle, tarif) GorselV2 rehberleri ve çift hakem (gb-goruntu-hakemi, gb-hareket-hakemi) ile yürütür."
---

# gb-gorsel

`GB_GORSEL_BASLA.md`, `GorselV2/Rehber/*` ve `GorselV2/Veri/{arayuz.json, hareket.json}` sözleşmelerini kullanarak görsel üretim ve denetim akışını yönetir.

## Komut Biçimi

`/gb-gorsel <kontrol|parca|sahne|deneme|denetle|tarif> [NN] [hedef] [tek|ekip]`

- **`kontrol`:** Proje kökünü, görsel okuma/üretim erişimini, `gb-goruntu-hakemi` ve `gb-hareket-hakemi` varlığını, `unity-mcp` bağlantısını, Python `GorselV2/Araclar/denetle.py` ve `GbPoseCapture.cs` durumunu ayrı ayrı raporlar.
- **`parca NN <parca>`:** Yalnızca tek bir varlık parçası (`GorselV2/Rehber/Uretim.md`) hazırlar; `Formlar/varlik.md` kaydını oluşturur.
- **`sahne NN [tek|ekip]`:** Etkin oyun görevi kapsamındaki sahneyi çalışan bileşenlerle (`arayuz.json` + `hareket.json`) kurar.
- **`deneme 06 [tek|ekip]`:** Cam Sera'daki İkiz Darbe için izole hareket provası (`scope: probe`) üretir (`0, 110, 180, 215, 355, 430, 590 ms`).
- **`denetle NN <GorselKanit/NN/kosu> [tek|ekip]`:** `denetle.py` mekanik ön kontrolü (Python yoksa elle ölçüm) + `gb-goruntu-hakemi` + `gb-hareket-hakemi` bağımsız denetimini yürütür.
- **`tarif NN <parca>`:** `GorselV2/Rehber/Sanat.md` ve `Uretim.md` şablonuna uygun tek parça üretim tarifi hazırlar.

## Kurallar

- Kayıtlar `GorselKanit/NN/<kosu>/` altına yazılır; Build'e eklenmez.
- Referans PNG'leri doğrudan ekran/arka plan kopyası olarak kullanılamaz.
- `ekip` kipinde çift hakem (`gb-goruntu-hakemi` + `gb-hareket-hakemi`) onayı olmadan `GEÇTİ` verilmez.
- Mevcut oyun görevinin kapsamı (`Tasarim/OYUN_VIZYONU_V2.md`: Aşama 1 + Görsel V2 Temeli) dışına kendiliğinden çıkılmaz.

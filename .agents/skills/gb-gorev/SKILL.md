---
name: gb-gorev
description: "GLOWBITE görevlerini (T00..Tnn) tek veya ekip kipinde, uzman alt ajanlar (gb-ui-uzmani, gb-3b-entegrator, gb-testci, gb-goruntu-hakemi, gb-hareket-hakemi, gb-hakem) ve zorunlu doğrulama kapılarıyla yürütür."
---

# gb-gorev

GLOWBITE görevlerini tek veya ekip kipinde kontrollü yürütmek için kullanılır.

## Aktif Kapsam Kilidi

Mevcut geliştirme odağı `Tasarim/OYUN_VIZYONU_V2.md` uyarınca yalnızca **Aşama 1 + Görsel V2 Temeli (Cam Sera)** ile sınırlıdır. Sonraki aşamaların sistemleri istenmeden kodlanmaz.

## Komut Biçimi

`/gb-gorev <Tnn> [tek|ekip]`

- `T00` her zaman salt okunur ortam doğrulamasıdır; oyun koduna, sahnelere veya paketlere dokunmaz.
- `tek` tek ajanla, `ekip` ana ajan + ilgili uzman alt ajanlarla yürütülür.

## 1. T00 Akışı (Ortam Doğrulaması)

1. `DURUM.md`, `Gorevler/T00.md`, `ProjectSettings/ProjectVersion.txt`, `Packages/manifest.json`, `Assets` kökü, `.agents` yapısı ve `unity-mcp` bağlantısını denetle.
2. Unity sürümünü, URP/giriş paketlerini, Build Settings sahnelerini, `.agents` durumunu ve test/CLI erişimini raporla.
3. Proje paketlerine, Unity sürümüne ve oyun koduna dokunmadan dur.

## 2. Görev Başlangıcı (T01+)

1. Önce yalnızca `DURUM.md`, istenen tek `Gorevler/Tnn.md` ve orada işaret edilen belge/tasarım verisi okunur.
2. Dosya sahipliği ve kabul ölçütleri kilitlenir. Aynı sahne veya dosyaya iki ajan eşzamanlı yazmaz.

## 3. Uzman Ajan İş Bölümü (`ekip` Kipi)

- **Ana ajan:** Görev koordinasyonu, simülasyon (`Assets/Glowbite/Scripts/Simulasyon`), sahne bağlama ve kapanışta `DURUM.md` güncellemesi.
- **`gb-ui-uzmani`:** Yalnızca `GorselV2/Veri/arayuz.json`, `GorselV2/Veri/hareket.json` ve `Referans/01–09` ile uyumlu UI prefabları, `Canvas`/`SafeArea`, `TextMeshPro`, dokunsal bilet/parşömen tasarım dili ve `DOTween` geçişleri (simülasyona ve 3B sahne objelerine dokunmaz).
- **`gb-3b-entegrator`:** `Assets/Glowbite/External3D/Local3D/` altındaki yerel `.fbx`/`.glb` modellerini Unity URP'ye ve `GorselV2/Veri/hareket.json` sürelerine uyarlama (ölçek, zemin pivotu, URP Lit materyal, silah el soketi, `Animator` `Idle`/`Run`/`Attack`; T-pose veya boş `Animator` yasak).
- **`gb-testci`:** Kabul testlerini tasarlar, yalnızca izinli test dosyalarını yazar ve editör açıkça devredildikten sonra `Ekip/UNITY.md` doğrulama sırasıyla tek başına Unity test doğrulamasını yürütür. Beklenen test değeri düşürülerek veya test atlanarak yeşil gösterilen hiçbir değişiklik kabul edilemez.
- **`gb-goruntu-hakemi`:** Görsel, sahne, 3B model veya UI içeren her görevde salt okunur olarak `GorselV2/Rehber/Kabul.md`, `GorselV2/Veri/arayuz.json` ve `GorselV2/Referans/01–09` üzerinden aday görselleri, Türkçe arayüzü ve siluet tutarlılığını bağımsız denetler.
- **`gb-hareket-hakemi`:** Hareket, silah, efekt ve UI geçişi içeren her görevde salt okunur olarak `GorselV2/Veri/hareket.json`, `GorselV2/Rehber/Hareket.md`, kaynak olay kayıtları ve zaman damgalı kareleri bağımsız denetler.
- **`gb-hakem`:** Son bağımsız salt okunur denetimi yapar. Görsel, sahne, 3B model, animasyon veya UI içeren görevlerde hem `gb-goruntu-hakemi` hem `gb-hareket-hakemi` geçer notu olmadan teslim edilemez.

## 4. Düzeltme ve Kapanış Sınırı

- En fazla 2 düzeltme ve yeniden doğrulama turu uygulanır.
- Son değişiklikten sonra test ve görsel/hareket kanıtı yenilenir.
- Yalnızca ana ajan `DURUM.md` içine kısa gerçek kanıtı yazar; yapılmayan teste `"çalıştırılmadı"` yazar.
- Sonraki göreve kendiliğinden geçilmez.

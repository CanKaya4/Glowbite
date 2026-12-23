---
trigger: always_on
description: "Her oturumda geçerli kota, okuma sınırı, görsel kontrol, alt-ajan ve oturum yönlendirme kuralları (Antigravity + Claude Code ortak)."
---

# Kota ve yönlendirme

Diğer kural veya becerilerle okuma, PNG inceleme ya da ajan çağırma sıklığında çelişirse bu dosya geçerlidir. Kabul ölçütleri değişmez.

## Hızlı başlangıç

- Tüm repoyu tarama. Oturum başında yalnızca `DURUM.md` (en çok 50 satır), `DECISIONS.md` ve `git status` oku.
- Sonra yalnız istenen görev dosyasını ve değişikliğe doğrudan bağlı dosyaları aç.

## Gerektiğinde görsel kontrol

1. Önce sayısal kanıt: `SimulasyonDogrulama`, `olaylar.json`, `poz.csv`, Console log.
2. PNG'yi yalnız görsel, UI veya sahne değiştiyse aç: en fazla 1-2 kare (`normal.png` + sorunlu kare).
3. Kanıt, ilgili kodun son değişikliğinden eskiyse bunu `DURUM.md` içinde belirt.

## Gerektiğinde ajan açma

- Küçük ve orta düzeltmede tek ajan çalış, alt-ajan açma.
- Uzman ajanları (`gb-ui-uzmani`, `gb-3b-entegrator`, `gb-sanat-ustasi`, `gb-testci`) yalnız kapsamlı alan işinde çağır.
- `gb-goruntu-hakemi` ve `gb-hareket-hakemi` yalnız Milestone kapanışında, birer kez çağrılır. Ara teslimde sayısal kanıt yeterlidir.

## Kota ve oturum

- 1 görev = 1 kısa oturum. Bitince devret, yeni göreve yeni oturumda başla.
- Unity Editor, sahne veya görsel gerektirmeyen izole C# test/refactor işini `DURUM.md` içinde `jules-ready` etiketiyle yaz: hedef dosyalar, kabul testi, dokunulmayacak yollar.

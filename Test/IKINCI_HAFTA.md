# İki haftayı aşma deneyi

## Önce en büyük riski ayır

- Soru A • Oyuncu ilk beş dalgayı aynı gün, ödülsüz bir kez daha oynamak istiyor mu?
- Soru B • Aynı dizilime alıştıktan sonra bir arkadaşın tercihi ikinci hafta savaşma isteği doğuruyor mu?
- Soru C • Bunu sağlamak için üreticinin her hafta yeni bölüm yapması gerekiyor mu?

A zayıfsa yeni bölge üretimini beklet. B için iki basit profil yeter. C için ilk 14 gün boyunca yeni silah veya düşman çıkarmadan aynı içerikle dene.

## Takip planı

| Zaman | Deney | Gözlem |
| --- | --- | --- |
| D0 | Beş dalga ve filiz. Ödülsüz tekrar seçimi. | İlk isabet, ilk evrim ve yeni deneme. |
| D1–3 | Yeni bir yan dal denemesi, saksı düzenleme. | Oyuncu kendi yolunu tarif edebiliyor mu? |
| D4–7 | İlk arkadaş tarifini açma fırsatı. | Bağlantıyı alan kişi denemeyi bitirip geri gönderiyor mu? |
| D8–13 | Aynı bölgeyi bir önceki haftanın farklı rotasıyla aç. | Yeni bölüm olmadan yeni tercih oluştu mu? |
| D14 | Teşvik mesajı göndermeden gerçek oyun dönüşünü ölç. | Dönüş nedeni rekabet, paylaşım, ustalık veya başka bir şey mi? |
| D30 | İzinli örnekle takip görüşmesi. | İlk haftaya göre ne kalıcı, ne tekrara döndü? |

## Daha geniş pilot

Önce grup büyüklüğünü, süreyi, taban D14 değerini, gereken en küçük farkı ve bırakma kararını yaz. Sosyal bağlar iki grubu karıştırabilir. Uygun ölçeğe gelindiğinde hazır arkadaş çiftlerini veya bağlı grupları birlikte ata, analizde de aynı gruplamayı hesaba kat. İki gruba aynı savaş ve ödüller. A'da dekoratif çiçek, B'de ek olarak denenebilir tarif. Ana ölçüt atanan uygun tüm oyuncularda D14, ikincil ölçüt farklı rotaya geçiş. Yalnız ziyaret edenleri seçip karşılaştırmak yanlılık doğurur.

Takvim gününü ilk açılışta seçilen sabit saat dilimiyle say. Günlük aktif sayılması için savaş başlatılmalı. Yalnızca bildirim veya menü açılışını geri dönüş sayma. İzin ve veri minimizasyonu ile anonim toplu istatistik kullan. Oyuncu adını, rehberi, mesajı veya bağlantı içeriğini analitik olayına ekleme.

## Olay örnekleri

| Olay | Gerekli alanlar |
| --- | --- |
| run_start | mode, content_version, region_id, entry_wave |
| offer_chosen | wave, option_ids, selected_id, prior_branch |
| form_ready | main_branch, pair_id, wave |
| run_end | wave, cause, seconds, voluntary_retry |
| plant_displayed | region_id, main_branch, pair_id |
| challenge_open / challenge_finish / challenge_reply | rule_version, changed_branch, entry_source |
| project_credit | project_kind, contribution_index, accepted |
| duel_finish | rule_version, queue_seconds, visitor_choices, converted_count, disconnect |

## Sonuçtan eyleme

D1 güçlü ama D7 zayıfsa hangi iki dalın birbirine benzediğine bak. D7 güçlü ama D14 zayıfsa yeni bir boss üretmeden önce eski hedefin hafta içinde bitip bitmediğini incele. Ziyaret yüksek ama karşılık düşükse 90 saniyenin ilk seçiminden önce terk ölç. İki grup da tekrar oynamıyor ve ilk boss anlaşılıyorsa dövüşün eğlencesini gözden geçir. Küçük veriyle gelir veya yıllık tutunma vaadi verme.

## v2.0 Klan ve Zanaat Ek Olayları

| Olay | Gerekli alanlar |
| --- | --- |
| monster_saved | part_ids, total_tp, cosmetic_equipped, climate_id |
| war_raid_finish | bracket_n, party_size, tickets_spent, damage_dealt, scout_triggered |
| showcase_click | source_strip (featured / organic), applied |

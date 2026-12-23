# GLOWBITE — Ana Oyun Vizyonu v2

Bu belge projenin kilitli uzun vadeli tasarım yönünü ve **mevcut geliştirme sınırını** tanımlar.

## 1. Aktif Geliştirme Odağı (KESİN SINIR)

- **Şu anki tek odak:** **Aşama 1 + Görsel V2 Temeli (Cam Sera)**.
- Hareket, kamera, otomatik saldırı, temel düşman döngüsü ve Görsel V2 ("Gece serası") temel sahne/UI/hareket dili oturtulmadan **Aşama 2–8 sistemleri kodlanmaz**.

---

## 2. Jeneratör Mekaniği *(Aşama 2 Tasarım Kilidi)*

Haritada **2–3 jeneratör** bulunur. Yakınında ölen böceklerin enerjisini toplar; dolduğunda oyuncu aşağıdaki **6 ödülden birini** seçer:

1. **Aşırı Yükleme:** 12 sn boyunca saldırı hızı artışı.
2. **Elektrik Patlaması:** Yakındaki düşmanlara zincir hasar.
3. **Destek Çağrısı:** Geçici yardımcı pet çağrısı.
4. **Manyetik Alan:** Geniş XP toplama ve düşman yavaşlatma.
5. **Enerji Kalkanı:** Geçici hasar soğuran koruma kalkanı.
6. **Evrim Kıvılcımı:** Evrim ilerlemesini / birleşimini hızlandıran ödül.

---

## 3. 12 Silahlık Uzun Vadeli Katalog

### İlk Yayın MVP (4 Silah)
1. **Kök Çekici**
2. **İğne Tüfeği**
3. **Tohum Yayı**
4. **Çift Kıskaç**

### Katalogda Kayıtlı Diğer 8 Silah
5. **Polen Asası**
6. **Mantar Topu**
7. **Sarmaşık Kamçısı**
8. **Arı Kovanı**
9. **Pervane Diski**
10. **Reçine Kalkanı**
11. **Tesla Çubuğu**
12. **Mekanik Eldiven**

---

## 4. 3 Çekirdek Meta Özellik

1. **Evrim Ansiklopedisi:** Keşfedilmemiş birleşimler için siluet + ipucu gösteren koleksiyon rehberi.
2. **Koşu Sonu Savaş Raporu:** Koşu istatistikleri + **Tekrar Oyna** + **Dizilimini Paylaş**.
3. **Günün Ortak Mücadelesi:** Herkes için aynı seed, aynı harita, aynı kart havuzu ve eşit güçler (ücretli güç/avantaj kesinlikle yok).

---

## 5. 8 Aşamalı Yol Haritası

1. **Aşama 1 *(AKTİF ODAK)*:** Hareket / kamera / saldırı / temel düşman + Görsel V2 Temeli (Cam Sera)
2. **Aşama 2:** Kartlar / evrim / 5 dalga / ilk boss / jeneratör
3. **Aşama 3:** Görsel / animasyon / ses cilası
4. **Aşama 4:** Kalıcı gelişim / ekipman / sera / kayıt
5. **Aşama 5:** İlk 3 biyom (Cam Sera, Kızıl Bahçe, Kutup Hattı)
6. **Aşama 6:** Günlük mücadele / sıralama
7. **Aşama 7:** Test / optimizasyon / mağaza
8. **Aşama 8 (Yayın Sonrası):** Co-op, Klanlar, Kök Muhafızı

---

## 6. Bağlı Sözleşmeler

- **Görsel & UI:** `GorselV2/Veri/arayuz.json`, `GorselV2/Referans/01–09`, `GorselV2/Rehber/Sanat.md`, `.agents/rules/gb-gorsel-v2.md`
- **Hareket & Zaman:** `GorselV2/Veri/hareket.json`, `GorselV2/Rehber/Hareket.md`
- **Kanıt & Çift Hakem:** `GorselV2/Rehber/Kabul.md` (`gb-goruntu-hakemi` + `gb-hareket-hakemi`)
- **Adalet & Kurallar:** `AGENTS.md` ve `DECISIONS.md` 7–8 (sol joystick, fener konisi, sınıf skili butonu, otomatik saldırı, ücretli güç yok, boss uyarısı ≥ 0,85 sn)

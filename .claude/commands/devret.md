---
description: "Oturumu kapat: DURUM.md güncelle, LFS güvenliğini denetle, commit ve push yap."
disable-model-invocation: true
---

# Devret

1. Bu oturumda yapılan işi en çok 5 satırda özetle. Test veya kanıt eksikse açıkça yaz.
2. `DURUM.md` dosyasını en çok 50 satırda yeniden yaz: **Son Çalışan Motor**, **Son Commit**, **Tamamlananlar**, **Gerçek Eksikler**, **Sıradaki 1 Adım**. Son Commit alanına commit mesajını yaz; hash `git log -1` ile görülür. Kalıcı mimari karar varsa `DECISIONS.md` dosyasına ekle.
3. `git status --short` ile değişenleri gözden geçir. Tanımadığın dosya, sır veya kaydedilmemiş sahne varsa durup sor.
4. LFS güvenliği: `git check-ignore GorselKanit GlowbiteSanat/Prova GlowbiteSanat/Kaynak` üç yolu da yazmalı. İlgili dosyaları `.meta` dosyalarıyla sahnele. `git lfs status` çıktısında yeni PNG/FBX dosyaları `LFS` görünmeli; `GorselKanit/` veya ham sanat dosyası sahnede olmamalı.
5. Commit oluştur, bulunduğun dalı `git push` ile gönder. Reddedilirse zorla gönderme; `git pull --rebase` dene, çakışma varsa kullanıcıya bildir.
6. `git status -sb` ile uzak dalla eşitliği doğrula ve kısa özet ver.

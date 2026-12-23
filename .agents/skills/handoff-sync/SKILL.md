---
name: handoff-sync
description: "Antigravity ile Claude Code arasında devir-teslim. Kullanıcı devret, devral, oturumu kapat veya kaldığın yerden devam et dediğinde kullan."
---

# handoff-sync

Claude tarafındaki `/devret` ve `/devral` ile aynı akıştır. Birini değiştirirsen diğerini de güncelle. Yalnız istenen bölümü uygula.

## devral

1. `git status --short` çalıştır. Yerel değişiklik varsa silme veya stash yapma; çekmeyi engelliyorsa kullanıcıya bildir.
2. `git pull --ff-only` yap. Dallar ayrışmışsa durup bildir.
3. Yalnızca `DURUM.md`, `DECISIONS.md` ve `git status` çıktısını oku; repoyu tarama.
4. `DURUM.md` içindeki **Sıradaki 1 Adım** ile ilgili görev dosyasını aç ve soru sormadan başla.

## devret

1. Bu oturumda yapılan işi en çok 5 satırda özetle. Test veya kanıt eksikse açıkça yaz.
2. `DURUM.md` dosyasını en çok 50 satırda yeniden yaz: **Son Çalışan Motor**, **Son Commit**, **Tamamlananlar**, **Gerçek Eksikler**, **Sıradaki 1 Adım**. Son Commit alanına commit mesajını yaz; hash `git log -1` ile görülür. Kalıcı mimari karar varsa `DECISIONS.md` dosyasına ekle.
3. `git status --short` ile değişenleri gözden geçir. Tanımadığın dosya, sır veya kaydedilmemiş sahne varsa durup sor.
4. LFS güvenliği: `git check-ignore GorselKanit GlowbiteSanat/Prova GlowbiteSanat/Kaynak` üç yolu da yazmalı. İlgili dosyaları `.meta` dosyalarıyla sahnele. `git lfs status` çıktısında yeni PNG/FBX dosyaları `LFS` görünmeli; `GorselKanit/` veya ham sanat dosyası sahnede olmamalı.
5. Commit oluştur, bulunduğun dalı `git push` ile gönder. Reddedilirse zorla gönderme; `git pull --rebase` dene, çakışma varsa kullanıcıya bildir.
6. `git status -sb` ile uzak dalla eşitliği doğrula ve kısa özet ver.

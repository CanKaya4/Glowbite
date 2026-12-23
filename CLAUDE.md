@AGENTS.md

# Claude Code için ek kurallar

- Ortak anayasa `AGENTS.md`, kota kuralı `.agents/rules/kota-ve-yonlendirme.md` dosyasıdır; burada tekrarlanmaz.
- Gereksiz dosya ve PNG okuma. Büyük `.unity`, `.asset`, `.prefab` ve log dosyalarında tamamını açma, hedefli arama yap.
- Kullanıcı istemedikçe alt-ajan açma. `.agents/agents/` altındaki 7 ajan Antigravity biçimindedir; silme veya dönüştürme.
- Beceriler gerektiğinde yüklenir: C#/URP/sahne işi `unity-urp-mobile`, UI/hareket/model işi `glowbite-gorsel-v2`.
- Oturumu `/devral` ile aç, `/devret` ile kapat. İş sonunda en çok 5 satırlık özet ver.

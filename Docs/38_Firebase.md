# Firebase, Gerçek Zamanlı Düello ve Klan Savaşı (v2.0)

İlk haftalarda çevrimdışı savaş çalışır. Sosyal katman ve Büyük İstila v1 (asenkron) için seyrek yetkili olaylar yeterlidir. Puanlı canlı düello ve 2–3 kişilik canlı ekip baskınına (T16) geçildiğinde yetkili maç sunucusu devreye girer.

| İş | Tercih | Yapılmayacak |
| --- | --- | --- |
| **Profil ve arkadaş** | Firebase Auth ile kimlik. İzinli özet kayıtları ve süreli davet kodu. | E-posta, ad ve kişisel bilgileri vitrine koymak. |
| **Sera, İstasyon ve Muhafız** | Sürümlü görünüm, 100 TP sunucu doğrulaması, atomik katkı ve ödül defteri. | İstemcinin kendi cüzdanını, TP bütçesini veya lig puanını yazması. |
| **Büyük İstila v1 (Asenkron)** | Callable Functions ile bilet rezervasyonu (tek işlem anahtarı), baskın bitiminde ortak HP’den atomik düşüm ve Öncü Raporu kaydı. | Aynı biletin iki cihazda birden kullanılmasına veya istemcinin ham hasar sayısı göndermesine izin vermek. |
| **Klan Vitrini & Sandık** | Doğrulanmış mağaza fişi -> sunucu tarafında vitrin bitiş tarihi ve şeffaf aktiflik metriği güncellemesi. | Vitrin parametresini eşleştirme kuyruğuna sokmak. |
| **Canlı Lig & Co-op Baskın (T16)** | Ayrı yetkili maç sunucusu. 2–3 oyuncunun giriş komutlarını, canavar aggro’sunu, Takım Kırılması penceresini ve süreyi belirler. | Cihazın “kazandım” veya “5000 vurdum” bildirimiyle sonuç yazması. |

Bağlantı koptuğunda maç sürer. 10 sn içinde yeniden katılan oyuncuya yetkili anlık durum gönderilir. Co-op baskında kopan oyuncunun yerini kalan sürede güvenli “Otomatik yardımcı” alır.

App Check ek sinyaldir; kimlik ve sunucu doğrulaması zorunludur [19]. Canlı servis öncesi bütçe uyarısı, istek tavanı ve ayrı test ortamı kur.

# SON CEPHE – Geliştirme İlerlemesi (20 aşamalık plan)

Son güncelleme: 2026-12-22. Aşamalar önce tarayıcı/sunucu sürümünde yapılır ve test edilir (Unity Editor bu ortamda yok).
"Test edildi" = otomatik tarayıcı testi (Chromium, yazılımsal çizim). Gerçek iPhone/Android'de ölçüm YAPILMADI.

| # | Aşama | Durum |
|---|---|---|
| 1 | Performans + sunucu | Kısmen: takımda düşmanlar tek cihazda hesaplanır, herkes aynısını görür; kaldırma ve kayıtlı istatistikler sunucuda doğrulanır; ses sunucudan aktarılır; evler oyuncu yaklaştıkça yüklenir. Botlar ve hasar sunucuda DEĞİL, takım liderinin cihazında hesaplanır. Telefonda kare hızı/ısınma ÖLÇÜLMEDİ |
| 2 | Şehir | Yapıldı: 0,82 × 1,8 km (v20'de evlerin bittiği yere kısaltıldı), hastane, 4 okul, stadyum, gar, pazar, benzinlik, yıkık viyadük, demiryolu + 5 tünel, orman/yanık orman, 210 su birikintisi. Yürüyüş ve araç testleri geçti |
| 3 | Tripo | 18 üretim, en çok 900 kredi (defter: Belgeler/KREDI_DEFTERI.md) |
| 4 | Yatay açılış | Yapıldı, test edildi |
| 5-9 | Lobi, envanter, karakter, profil, ayarlar | Yapıldı, test edildi |
| 10 | Kontrol düzenleyici | Yapıldı, test edildi |
| 11 | Görselli çanta | Yapıldı, test edildi |
| 12 | 40 sn bekleme alanı | Yapıldı; iki oyuncuda geri sayım farkı 0,21 sn |
| 13 | Uçak, füze, paraşüt | Yapıldı, test edildi |
| 14 | Takım numaraları, ses yönleri, harita işareti | Yapıldı, iki oyuncuyla test edildi |
| 15 | Yaralanma / tek seferlik kaldırma | Yapıldı; sunucu hileli denemeleri reddediyor |
| 16 | İzleyici | Yapıldı, test edildi |
| 17 | Jiroskop | Eksen hesabı benzetimle doğrulandı; gerçek telefonda denenmedi |
| 18 | Animasyonlar | 64 gerçek klip bağlı; eksikler Belgeler/EKSIKLER.md |
| 19 | APK / IPA | GitHub Actions'ta derleniyor: APK ve imzasız IPA (19.1-2) başarıyla derlendi; telefona kurulup denenmedi |
| 20 | Testler | Tarayıcı testleri yapıldı (Belgeler/TEST_RAPORU.md, v19 bölümü); telefon testi kullanıcıda |

Test betikleri: Gelistirme/WebOyun/testler.

v19.2 (2026-12-22): telefonda maç/uçak açılışındaki bellek çökmesine karşı `bellek.js` (küçük dokular, sıralı yükleme, çökme bekçisi), temizlenmiş lobi arka planı, eğilme butonunu basılı tutunca dürbün açma (Ayarlar > Genel).

v20 (2026-12-22): sayaçlar sol üstte; joystick mesafesine göre hız ve Koş kilidi; ayak kayması düzeltildi; takımda botlar bir kez bayılır; yeşil ışıklı ölüm sandığı; gecikmesiz ATLA; kalite düşüşünün nedeni (ayarın kalıcı düşürülmesi) kaldırıldı; ayarlar hesapta saklanır, oyuncu ID'siyle giriş; yeni ikon; harita sınırı. Testler: Belgeler/TEST_RAPORU.md bölüm H.

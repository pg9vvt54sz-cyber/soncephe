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

## v21 – Mobil optimizasyon, otomatik gece görüşü, yeni HUD, ağ (2026-12-22)

Bulunan gerçek kasma nedenleri ve düzeltmeler (yazılımsal ekran kartlı test ortamında ölçüldü, telefonda değil):
- Sahne kökü her karede ~27.900 nesneyi zorla yeniden hesaplatıyordu (sabit şehir + 55 m ötedeki gizli eşyalar). Artık ~2.560 nesne: 7,42 ms → 0,34 ms/kare.
- Yeni gölgelendiriciler maç içinde derleniyordu (anlık donma). Maç öncesi hazırlanıyor: girişten sonra 19 → 4, çatışma sırasında 7 → 0 derleme.
- "Modeller yükleniyor…" sonsuza kadar kalabiliyordu: duran indirme fark edilmiyordu ve başarısız dosya bir daha denenmiyordu. Artık 15 sn veri gelmezse kesilir, 3 kez denenir, hata + TEKRAR DENE çıkar. Bozuk model yerine vekil model konur.
- Lobi için indirilen 21 MB → 13 MB (seçilmeyen karakter ve köpek sonra iner). İlerleme çubuğu gerçek bayt.
- Oyun güncellenince bütün modeller (90 MB) yeniden iniyordu; artık yalnız değişen dosya (agir.json özeti).
Ağ:
- Sunucu yalnız değişen alanları yollar: oyuncu başına 17,5 → 6,5 KB/sn. 40 oyuncu: tek çekirdeğin %4,6'sı; 200 oyuncu: %11,4, 81 MB bellek (bu makinede, sahte istemcilerle).
- Zayıf hatta paket birikmez, en son durum gider. Hareketsiz oyuncu daha seyrek yollar.
- Diğer oyuncular iki paket arasında oynatılır (ara.js, 90–320 ms gecikme): %8 kayıplı hatta bile geri sıçrama yok.
- Kopan oyuncu aynı maça döner; dönen lider önce güncel durumu öğrenir (ölü düşman dirilmez).
- Hata: takım liderinin başlangıç noktası sınır dışında kalıp kırpılınca arkadaşlarda farklı yağma/rehine oluşuyordu. Düzeltildi.
Gece görüşü: kasktaki dörtlü gözlük modelden ayrıldı (Tripo kredisi yok), karanlıkta kendiliğinden iner, mercek ışığı yanar, gündüz kalkar; takımda eşitlenir. Yeşil görüntü ton eşlemede yapılır, ek çizim yok. Saat sunucudan gelir, herkeste aynıdır (gündüz 13 dk, gece 7 dk).
HUD: oyunun kendi askerinden üretilen simgeler, tek yerleşim, gerçek MS göstergesi, isim değiştirme düzeltmesi, köpek satırı kaldırıldı.
Testler: ad 9/9, HUD düzenleyici, 7 ekran boyu çakışmasız, koşma 19/19, sandık 12/12, çanta 8/8, kopma/dönme 11/11, gece eşitleme 5/5, yükleme 2/2+2/2+3/3, hesap 8/8, giriş, eğilme, araç, ayak kayması %5–10.
Kalan: düşman yapay zekâsı ve hasar hâlâ takımın lider telefonunda hesaplanır, sunucuda değil. Gerçek telefon FPS/ısı/pil ölçümü yapılmadı. Unity projesi bu sürümde değişmedi.
Tripo: 0 kredi.

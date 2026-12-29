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

## v22 – 100 kişilik sunucu maçı, hesap sistemi, sesli konuşma, yeni sesler (2026-12-22)

Yedek: değişiklikten önce v21 kaynakları ayrı klasöre alındı; v21 depoda 1010bca kaydında durur.

Maç sunucusu (sunucu/mac.js, bot.js, harita.js, ganimet.mjs):
- Botlar, hasar, bayılma, kaldırma, eleme, ganimet, araçlar, zombiler ve füze artık VPS'te hesaplanır; telefon yalnız kendi hareketini ve atış isteğini yollar. v21'deki "takım liderinin telefonu hesaplar" kısıtı kalktı.
- Gerçek oyuncu + bot = 100. Tekli / İkili / Manga; aynı kipteki takımlar 40 saniyelik bekleme alanında aynı maçta toplanır, bot sayısı her gelenle azalır. Takım bölünmez. Süren maça yeni oyuncu alınmaz; kopan oyuncu kendi maçına döner.
- Birden çok maç aynı anda çalışır; sunucu doluysa sıra bildirilir.
Hesap (sunucu/hesap.js, web/kapi.js): logo → sunucu denetimi → oturum denetimi → giriş/kayıt → lobi. Argon2id, 15 dakikalık erişim anahtarı, tek kullanımlık yenileme anahtarı, deneme sınırı, sunucunun verdiği sayısal oyuncu ID'si, Hesap > Çıkış Yap (onaylı), kurtarma kodu. Eski hesaplar korunur ve ilk girişte yeni şifre biçimine geçer. Uygulamada oturum anahtarı Android Keystore / iOS Keychain'de tutulur.
Sesli konuşma (sunucu/sesoda.js, web/sesag.js, web/sohbet.js, livekit_kur.sh): kullanıcının VPS'inde ücretsiz LiveKit. Takım / Yakındakiler / Herkes kanalı, sürekli ya da bas-konuş, kişi susturma, engelleme, şikâyet. Hoparlör butonu yalnız oyuncu seslerini kapatır. Kurulu değilse takım için eski yol çalışır.
Sesler (web/sesler.js): 95 yeni ücretsiz kayıt; silah türüne göre şarjör, zemine göre ayak sesi (asfalt, beton, toprak, çimen, metal, tahta, moloz, su) animasyondaki gerçek basış anında; 3B yön, duvar arkası boğukluğu, bina içi yankı, uzak atış sesi, gündüz/gece ortamı, yangın, paraşüt, nefes, fren, kapı, lobi müziği. Ayarlar > Ses: 9 ayrı düzey.

Denemeler (bu makinede, tarayıcı + gerçek oyun sunucusu; telefon ve VPS DEĞİL):
- Hesap: 37/37 (kayıt, aynı ad, yanlış şifre, oturum yenileme, çıkış, ikinci cihaz, sunucu kapalı) ve giriş ekranları 23/23.
- Üç gerçek tarayıcı, aynı maç (ikili + tek): takım kurma, bekleme alanı, vurma, bayılma, kaldırma, ikinci bayılmada eleme, izleyici, ölüm sandığı, eşya, araç: geçti. Maça dönüş (44 sn, yavaş test tarayıcısında), sonuç ekranları ve istatistik kaydı ayrı denemede 19/19. Tek uzun koşuda dönüş 60 saniyelik deneme süresini aştığı için iki parçaya bölündü.
- Sesli konuşma, gerçek LiveKit sunucusuyla 17/17: takım özel, karşı takım duymaz, Herkes, Yakındakiler, susturma, bas-konuş, maçtan çıkınca oda kapanır. Tek yön gecikme 69–80 ms.
- Çevrimdışı kip ve sesler 9/9.
- Yük (sahte istemcilerle, tek çekirdek yüzdesi): 4+4 manga aynı maçta, 92 bot: %5. 20 gerçek + 80 bot: %8. 50 + 50: %11. 100 gerçek + 0 bot: %9, 4,9 Mbit/sn, oyuncu başına 6 KB/sn. Aynı anda 3 maç (27 gerçek + 273 bot): %8.
- LiveKit yükü: 8 kişilik 25 oda, bir çekirdeğin %84'ü ve 415 MB.
- HTTPS ayarı gerçek Caddy 2.10 ile doğrulandı; sunucudaki başka siteler korunur.

Bilinen eksikler:
- iOS: v21 derlemesinde GitHub hiç Mac makinesi vermediği için IPA çıkmadı; v22 sonucu derleme ekranından izlenir.
- Gerçek telefonda kare hızı, bellek, ısı, Bluetooth kulaklık ve telefon araması sırasında ses DENENMEDİ. Uygulamada Keychain/Keystore yolu yalnız kod olarak hazır, cihazda denenmedi.
- VPS'te LiveKit kurulumu, dış kapılar ve sertifika kullanıcının sunucusunda DENENMEDİ.
- Mangada tek başına giren oyuncunun takımı bir kişilik kalır; o durumda takım sayısı 26 olur.
- Evlerde açılır kapı olmadığı için kapı sesi yalnız araçlardadır.
- Birebir kaydı bulunamayan sesler benzer kayıtla karşılandı: Skorpion vz. 61, M60, paraşüt açılması, gece gözlüğü, zırhlı araç motoru, toprak/tahta mermi çarpması, mermi sekmesi.
Tripo: 0 kredi.

## v23 – Yarım arkadaş/mesaj paneli, takip-devret, süzülme, sis bombası, gerçek AKM/M416 sesleri (2026-12-22)

Yedek: değişiklikten önce v22 kaynakları ayrı klasöre alındı; v22 depoda f22e382 kaydında durur.

Lobi (web/sosyal.js, sunucu/sosyal.js):
- Arkadaşlar artık tam sayfa değil: soldan açılan yarım panel. Sekmeler: Arkadaşlar, Son oynananlar, İstekler, Mesajlar. Ad ya da ID ile arama, istek gönder/kabul/ret, takıma davet, sil, engelle, sabitle, takım liderliğini devret.
- Mesajlar butonu kalktı; lobinin altında tek satırlık sohbet var. Global ve arkadaş mesajları aynı yarım panelde. Mesajlar sunucuda saklanır (Global son 60, arkadaş başına son 60), hız sınırı vardır, özel mesaj yalnız karşılıklı arkadaşa gider, engellenen kişiden hiçbir şey ulaşmaz.
Maç:
- Bekleme alanında Takip et / Devret (web/takip.js): takip eden, öndeki atlayınca kendiliğinden atlar ve yanında uçar.
- Süzülme: düz bakınca ileri uzun süzülme, aşağı bakıp ileri itince başaşağı hızlı dalış. Uçak yüksekliği 260 → 340 m. Dalış pozu, serbest düşüş ve ayakta duruş kliplerinin karışımıdır (ayrı bir hareket kaydı değildir).
- Büyük ve mini haritada takım numaraları ve bakış yönü.
- Sis bombası (web/sis.js): yayılır, 7 sn yoğun kalır, 4,5 sn'de dağılır. Botlar ve nişan yardımı sisin arkasını görmez. Bomba butonundaki EL/SİS ile tür değişir.
- Çantada aynı çaptaki mermi tek satır; aynı çaptaki silahlar ortak yedek kullanır.
- AKM: gerçek AK-47 kaydı; M416: gerçek AR-15/M4 (5.56) kaydı. İkisi de CC0, üçer değişik atış + uzak sesi. HK416'nın kendi ücretsiz kaydı bulunamadı. Sis bombası tıslaması bizim üretimimizdir, kayıt değildir.
- Görme özelliği (web/gorme.js): iki parmakla art arda iki dokunuş. Kişilerin yeri yalnız sunucuda yetki verilen hesaba yollanır (sunucu/yetki.js: ver / al / liste). Kurulum betiği yetkiyi bir kez, "Ali" adıyla kayıtlı hesap varsa verir. Gerçek oyunculara karşı üstünlük sağlar.

Denemeler (bu makinede, tarayıcı + gerçek oyun sunucusu; telefon ve VPS DEĞİL):
- Sosyal sunucu 50/50, yarım panel iki oyuncuyla 18/18, maç üç oyuncuyla 15/15, sis + çanta 8/8, görme hareketi 4/4.
- Eski sistemler: hesap 37/37, giriş ekranları 23/23, sesli konuşma 17/17, çevrimdışı kip 9/9, maça dönüş ve sonuç 19/19, eleme denemesi geçti. Uzun üç oyunculu eski deneme 300 sn süre sınırında kesildi; o ana kadarki bütün adımları geçti, kalan adımları maça dönüş denemesi kapsar.

Bilinen eksikler:
- iPhone: v21 ve v22 derlemelerinde GitHub 15 dakika içinde boş Mac makinesi veremediği için işler iptal oldu ve IPA çıkmadı. Kod hatası görülmedi; yeni eklentilerin Xcode'da derlendiği de henüz doğrulanmadı.
- Gerçek telefonda deneme yapılmadı; sesleri kulakla dinleyen olmadı.
Tripo: 0 kredi.


## v24 – Düşman yazıları, tam görünen harita, renkli mermiler, 3 sivil karakter ve kıyafetler (2026-12-22)

Yedek: değişiklikten önce v23 kaynakları ayrı klasöre alındı; v23 depoda 486603c kaydında durur.

- Oyundaki ve sunucudaki bütün "Terörist" yazıları "Düşman" oldu. Rehine kurtarma ve zombiler oyundan ve sunucudan kaldırıldı (özgün model dosyaları silinmedi). Unity projesinde bu değişiklik yapılmadı.
- Büyük harita (web/harita.js): açılınca bütün bölge görünür; iki parmak ya da + / - ile yakınlaşır; parmakla kaydırma yoktur. Dokununca işaret konur, takım arkadaşları görür, İŞARETİ KALDIR ile kalkar; rengi takım numarasının rengidir.
- Mermi renkleri: 5.56 yeşil, 7.62 (AKM) kahverengi, keskin nişancı kırmızı, diğerleri sarı. Yerdeki kutu, çanta ve sandıkta aynı.
- Üç yeni karakter (Tripo: 3 üretim + 3 iskelet = 225 kredi): Can, Mert, Elif. El tutuşları her silah için yeniden hesaplandı. Mert ve Elif'in sağ elleri Tripo iskeletinde bozuktu, sol elden aynalandı.
- Kıyafetler (web/kiyafet.js): düz, çizgili ve uzun kollu üstler, şort, pantolon, kısa etek (yalnız Elif), spor ayakkabı. Bunları yalnız Can, Mert ve Elif giyer; Ali ve Esma asker kıyafetiyle kalır. Sivil karakterin yüzü lobide görünsün diye varsayılan kask lobide gizlenir, maçta takılır.
- Bulunan eski hata: oyuncunun karakteri, kıyafeti ve silahı maç sunucusuna hiç gönderilmiyordu; çevrim içi maçta herkes Ali görünüyordu. Düzeltildi.
- Envanter kartlarının üst üste binmesi düzeltildi.

Denemeler (bu makinede, tarayıcı + gerçek oyun sunucusu; telefon ve VPS DEĞİL):
- Harita 12/12; iki oyuncuyla karakter, işaret ve mermi 12/12; sosyal sunucu 50/50, arkadaş paneli 18/18; hesap 37/37; giriş 23/23; sesli konuşma 17/17; çevrimdışı 9/9; sis 8/8; v23 üç oyunculu maç 15/15.
- Maça dönüş ve sonuç denemesi 230 sn sınırında kesildi; o ana kadarki adımları geçti. Süzülme denemesi paraşüt açıldıktan sonraki son ekran görüntülerinde süre sınırına takıldı.
- Denenmedi: gerçek telefon, kullanıcının VPS'i.


## v25 – Kopma düzeltmesi, maça dönüş, gündüz/gece sırası, silahsız atlayış, profil ve maç geçmişi (2026-12-22)

Yedek: değişiklikten önce v24 kaynakları ayrı klasöre alındı; v24 depoda b250f4c kaydında durur.

Bağlantı:
- Bulunan asıl hata: bozuk ya da çok büyük tek bir ağ paketi bütün oyun sunucusunu kapatıyordu; o an oynayan herkes "bağlantı koptu" görüp lobiye düşüyordu. Artık yalnız o bağlantı kapanır, sunucu çalışmaya devam eder. (Kullanıcının sunucusundaki kayıtlar görülmedi; oradaki kopmaların tek nedeni bu olmayabilir.)
- Kısa kesintiler artık lobiye atmaz: oyun kendisi yeniden bağlanır, 2,5 saniyeden uzun sürerse küçük bir yazı ve LOBİ butonu çıkar. Karakter ve silahlar sunucuda 25 dakika saklanır; maçta bağlı gerçek oyuncu kalmazsa maç 7 dakika sonra kapanır.
- Caddy ayarına stream_close_delay eklendi (Caddy 2.7+): web ayarı yenilenince açık oyun bağlantıları hemen kesilmez.
- Oyunu kapatıp açan ya da lobiye dönen oyuncuya, maçı sürüyorsa "MAÇIN DEVAM EDİYOR" penceresi çıkar: MAÇA TEKRAR GİR / LOBİ. LOBİ seçilirse maçtan ayrılır.
Maç:
- Saat sırası (uçağa binişten sayılır): 5 dk gündüz, 5 dk gece, 10 dk gündüz, 5 dk gece, sonra maç bitene kadar gündüz. Bekleme alanı gündüzdür.
- Uçaktan herkes silahsız atlar (oyuncular ve düşmanlar). Silahlar yerden alınır; haritaya 230 ek silah kondu. Silahsızken ateş butonu bıçak kullanır. Bekleme alanında silah denemesi sürer.
- Öldürme bildirimleri soldan girer, 3 saniye sonra kaybolur, en çok 4 satırdır.
Lobi:
- Profil sayfası yeniden yapıldı: ortada karakter; solda kimlik, sayılar, arkadaş/mesaj/karakter butonları; sağda rütbe, istatistikler, üç başarım ve üç silah. Bütün sayılar gerçek maç kayıtlarından gelir.
- K/D ve leş kutusuna basınca tam sayfa maç geçmişi açılır (son 20 maç, satıra dokununca ayrıntı). Takım sayısı, kişisel sıra ve mod bilgisi v25'ten önceki maçlarda kayıtlı değildir.
İzinler ve tarayıcılar:
- Mikrofon ve jiroskop için önce oyunun kendi "Son Cephe" penceresi çıkar (web/izin.js). Tarayıcının kendi izin penceresindeki site adresini hiçbir site değiştiremez; uygulamada (APK/IPA) telefon izin penceresinde "Son Cephe" yazar.
- Paketlenen web sürümünden "import map" kaldırıldı; Safari'nin 16.4'ten eski sürümleri de modülleri yükleyebilsin diye. Eski iPhone'da denenmedi.

Denemeler (bu makinede, gerçek oyun sunucusuyla; telefon ve VPS DEĞİL):
- Safari'nin motoru WebKit (MiniBrowser 2.52.6) ve Firefox 162: kayıt → lobi → profil → maç → uçak, ikisinde de sayfa hatası yok. Gerçek Safari değildir.
- Kopma: bekleme alanında ve maçta 25 sn sessiz kesinti, sayfayı yenileme, maça dönüş, lobiye çıkış. Çevrimdışı akış (saat, bildirim, silahsız atlayış) hatasız. Profil sayfası 6 ekran boyunda denendi.
- Yeni özellikler: profil 24/24, izin penceresi 6/6, saat/bildirim/silahsız atlayış 9/9, kopma ve maça dönüş (iki satır testin kendi ayarından kaldı; aynı ikisi çevrimdışı denemede geçti). Eski sistemler: hesap 37/37, giriş 23/23, sosyal 50/50, arkadaş paneli 18/18, harita 12/12, işaret 12/12, sis 8/8, çevrimdışı 9/9, üç oyunculu maç 15/15, maça dönüş ve sonuç 19/19. Sesli konuşma 18/18; mikrofon artık önce "Son Cephe" penceresinde DEVAM isteyerek açılıyor.
- Denenmedi: gerçek telefon, kullanıcının VPS'i, Caddy ayarı.
Tripo: 0 kredi.



## v26 (2026-12-22) – yeni harita, araçlar, kademe, desenler, uçakta ortak ses

Yedek: v26/site_yedek, v26/sunucu_yedek (çalışma klasöründe), depo geçmişi (v25 = edd3197).

Ana oturumun yaptıkları:
- Görme (Ali hesabı): yalnız kişiler, 50 m içinde, başlarının üstünde can çubuğu. Uzaklık sınırı sunucudadır; daha uzaktaki kişinin yeri gönderilmez.
- Büyük harita ekranın ortasında kare açılır; yakınlaştırma, işaret ve ayak izleri çalışır.
- Ayak izi: kendi izin hiç çıkmaz. 10 m içindeki başka birinin adımı ekranda yönüyle, mini haritada ve büyük haritada görünür.
- Yerdeki eşya: üstüne gelince resmi ve adı listelenir (en çok 5), dokununca alınır; bilgisayarda F.
- Mikrofon ve hoparlör: dokununca sola küçük seçim açılır: Tümü / Takım. Seçiliye dokunmak kapatır.
- Uçakta herkes (rakipler dahil) birbirini duyar; atlayınca mikrofon önceki kanala döner. Takım kanalında açık olan mikrofon uçakta da takımda kalır (gizlilik).
- Uçak artık haritayı baştan sona geçer; 6. saniyeden sonra atlanır, haritanın sonunda kalanlar otomatik atlar. Füze ve bina patlamaları iki haritadan da kaldırıldı.
- Kontroller düzenleyicisinde ayarlar butonu ve ekrandaki bütün butonlar taşınabilir.
- Düzeltilen eski hata: takımda lider olmayan oyuncuda dünya kurulduktan sonra sahneden çıkarılıyordu; maçta zemin ve binaları göremiyordu (v25'te de vardı). Takımda lider olmayan oyuncunun ekranı normal akışla yeniden denendi.
- Havadan bakınca ufuk sisle aynı renge döner; yerin bittiği sert çizgi kalktı.

Yeni harita "Yeşil Vadi" (haritalar.js, vadi.js; sunucu: vadi.json.gz):
- 900×900 m ada; 14 bölge, 174 girilebilir ev (tek katlıdan üç katlıya), yıkık kale, liman (hangar, konteyner), askerî üs, depo, pazar, çiftlik, sahil, havaalanı. Hep gündüz, 15 dakikalık daralan bölge, patlama ve yanmış araç yok. Gerçek bir haritanın kopyası değildir.
- Lobide harita kartından seçilir; takımda liderin seçimi geçerlidir. İki harita ayrı maç açar.
- Eşyalar evlerin içindedir (vadide odaların yaklaşık %92'si, şehirde %60'ı dolu).

Araçlar (arac.js, garaj.js): Kızıl GT, Mavi Hatch (yalnız özel hesaplar: Ali ve Esma adlı hesaplar; sunucu denetler), Toros, Taksi, Motosiklet, zırhlı araç, askerî kamyon. Solda ileri/geri, sağda sol/sağ okları; şoförde ateş ve diğer butonlar gizlenir; koltuk değiştirme, yolcunun camdan ateş etmesi, 1. şahısta direksiyon ve gösterge, 3. şahısta yakın kamera. Marka adı ve logosu kullanılmadı.

Kademe (kademe.js, istemci ve sunucuda aynı tablo): Gümüş I–V, Altın (500), Platin (1100), Taç (1850), As (2850), Fatih (4100). Puanı yalnız sunucu yazar. Benzetimde ortalama oyuncu Altın II'de, iyi oyuncu Platin IV–V civarında durur; Fatih için yüzlerce iyi maç gerekir.
Desenler (desen.js, serit.js): 11 silah deseni, 8 sandık deseni, Taç/As/Fatih çerçeveleri, silah desenine uyan öldürme şeridi (soldan sağa, 3 sn). Kilitler sunucuda denetlenir.
Hareket (hareket.js, golge.js): depar 2,27 → 3,12 adım/sn, koşu 1,75 → 2,72 adım/sn. 3. şahıstaki çift görüntünün nedeni gölge haritası yenilenmeyen karede gövdenin eski yerde çizilmesiydi (deparda 20–21 cm fark → 0). Duruşta nefes hareketi ve soluma sesi kaldırıldı. Uçaktan atlayınca ileri süzülme, dalış, düzleme; paraşüt pozu ve inişte takla.
Tripo: 6 model (sandık, hatchback, klasik sedan, motosiklet, spor araba, traktör), en çok 300 kredi; toplam en çok 1.425, 2.000 sınırına en az 575 var.

Denemeler (bu makinede, gerçek oyun sunucusuyla; gerçek telefon ve VPS DEĞİL):
- İki oyuncu normal akış (ada → uçak → atlayış → iniş): şehir ve Yeşil Vadi'de ikisi de zemini ve binaları görüyor, sayfa hatası yok.
- Yeşil Vadi: iki oyuncuyla 13/13; evlere giriş 174/174 (şehirde 980/980); 99 botla hızlandırılmış maç 13,7 dakikada bitti; harita/mod eşleştirme 6/6.
- Araç: sunucu kuralları 13/13, düzen 16/16, iki oyuncu 27/27. Merminin araca işlemesi ayrıca ölçüldü (9 m ve 5 m'den, gövdeye giden her mermi hasar verdi).
- Desen/kademe: 18/18, güvenlik 14/14. Görme, kare harita, ayak izi, eşya kartı, mikrofon/hoparlör menüsü, buton taşıma geçti. Uçakta ortak ses 28/28 (kendi ses sunucusuyla, yapay mikrofonla).
- Tarayıcılar: Safari'nin motoru WebKit ve Firefox'ta kayıttan maça kadar hatasız. Gerçek Safari değildir.
- Eski sistemler: hesap 37/37, giriş 23/23, sosyal 50/50, sis 8/8, bilgisayar/ses 9/9, işaret, izin, menü, profil, uçak, çevrimdışı akış, bozuk paket dayanıklılığı geçti.

Bilinen eksikler / denenmeyenler:
- Gerçek telefon, gerçek Safari, kullanıcının VPS'i ve gerçek FPS denenmedi.
- Tarayıcı önizlemesinde dosya sayısı sınırı (512) yüzünden silah deseni resimleri tek pakette gelir (desen_paket.json); sunucuda ve uygulamada tek tek yüklenir.
- Başka oyuncunun dalış/düzleme/paraşüt pozu çevrim içi görüntüyle doğrulanamadı (tek başına oynarken doğrulandı).
- Kızıl GT'de 1. şahısta eller direksiyona tam oturmuyor. Bilgisayarda klavyeyle sürüş ve korna sesi denenmedi.
- Aynı oturumda haritalar arasında geçince bellek ilk değerine tam dönmüyor; uzun oturumda izlenmeli.
- Kademe eski hesaplarda 0 puandan başlar. Özel araç/desen hakkı ada göredir: Ali ve Esma adlı hesaplar.

## v26.1 – Sunucu donmasına karşı ara düzeltme (2026-12-22)

- `sunucu/harita.js`: geçersiz ya da çok büyük bir koordinat (NaN, sonsuz, 1e17) gelince üç döngü hiç bitmiyordu ve bütün sunucu donuyordu. Döngüler sınırlandı, geçersiz koordinat hesaba girmiyor ve kayda geçiyor. Canlı sunucudaki donmanın kesin nedeni bu mu, kanıtlanamadı: donma burada kendiliğinden yeniden oluşturulamadı.
- `sunucu/bekci.js`, `tani.js`: ana işlem 8 saniye takılırsa neden (çağrı yığını) `veri/tani` klasörüne yazılır ve yalnız takılan iş kesilir.
- Test: bilerek dondurulan sunucu 7,4 saniyede kendiliğinden yanıt verdi (sınır 4 sn ile); geçersiz koordinat denemeleri, 37 hesap, 50 sosyal, eleme ve bozuk paket denemeleri geçti.

## v28-B/C – Windows uygulaması ve parçalı güncelleme (2026-12-22)

Yapılanlar:
- `uygulama/windows`: Electron uygulaması ve `SON_CEPHE_Setup.exe` kurulumu. Oyun dosyaları bilgisayardan okunur (`soncephe://oyun`), sunucudan sayfa açılmaz. Tam ekran, F11, pencere boyu ve 3B çözünürlük ayarı, tek kopya, maçta Alt+F4 onayı, şifreli oturum.
- `uygulama/ortak/guncelle.js`: üç uygulamanın ortak güncelleme kodu. `sunucu/paket_uret.js`: kaynak listesi (`/paket.json`). Android ve iPhone kabuğunda güncellenen dosyayı uygulama klasöründen okuyan küçük yerel kod (`uygulama/yerel`).
- GitHub iş akışına Windows işi eklendi; `sunucu/server.js` Range ve uygulama kökeni başlıklarını verir.

Ölçülen boyutlar (geliştirme makinesinde derlendi): `SON_CEPHE_Setup.exe` 171,5 MB, kurulu 420 MB; hata ayıklama imzalı APK 83,2 MB; paketteki oyun dosyaları 112 MB. IPA ölçülmedi.

Test edildi:
- Güncelleme çekirdeği gerçek sunucuya karşı 58/58. İkinci açılışta yalnız `/paket.json` soruldu (yaklaşık 28 KB). 111,6 MB'lık oyunda 4,7 MB'lık tek dosya değişince ağdan 2,7 MB indi. Kesilen indirme 982.758. bayttan sürdü. Bozuk dosya onarımı, bozuk sürümden dönüş, kötü dosya adları ve HTTPS şartı da denendi.
- Windows uygulamasının kodu Linux'ta Electron 45 ile, yerel sunucuya karşı: kayıt, lobi, 100 kişilik maç, ikinci açılış, tek dosya güncelleme, bozuk dosya, bozuk sürüm, sayfa çökmesi, pencere ayarları, kısayollar, izinler, Alt+F4 ve maçta indirme yapılmaması.
- Kurulum dosyası Wine 9'da sessiz kuruldu ve kaldırıldı (Wine'da çalışmayan PowerShell denetimi taklit edildi). Kurulan oyun Wine'da başladı ama sayfası açılmadı.
- Telefon yolu Chromium'da, dosya eklentisi ve yerel yönlendirme taklit edilerek 7/7. Android yönlendirme kodu Java'da, iPhone yönlendirme kodu Linux'ta Swift 5.10 ile çalıştırıldı.

Denenmedi:
- Gerçek Windows, gerçek Android ve iPhone. IPA derlemesi (Mac gerekir). GitHub'daki yeni Windows işi henüz çalıştırılmadı.
- Gerçek ekran kartında FPS, sıcaklık ve bellek; 60 dakikalık oyun ve arka arkaya 10 maç bu bölümde yapılmadı.
- Kurulum imzasızdır: SmartScreen uyarısı çıkabilir (BENIOKU.md bölüm 4).

## v27 – Koşu, desen ızgarası, bıçak/eldiven, 8v8 arena, bilgisayar tuşları (2026-12-22)

- Koşu ve depar gerçek insan kayıtlarından (CMU hareket yakalama) yeniden kuruldu, koşu hızı artırıldı.
- Envanterde silah desenleri aşağı doğru kayan ızgara oldu. Karambit ve diğer bıçaklar, bıçak desenleri, eldivenler, bıçak sallama; desene göre öldürme efekti ve ganimet sandığı. Desenler, sandıklar, efektler ve araç kaplamaları diğer oyunculara sunucudan gider; açık olmayan desen sunucuda reddedilir.
- 8'e 8 arena "Kum Kale" (kendi tasarımımız): raunt, satın alma, takım kıyafetleri, sunucu botları.
- Şehirde daralan bölge; geri sayım mini haritanın altında; büyük harita ortada ve boşluksuz; üstte yön şeridi; dar lobi paneli.
- Bilgisayar/emülatör: tuş atama, fare kilitleme ve gizleme, sol tuş ateş, sağ tuş dürbün.
- Bilinenler: yürürken ayak kayması ~9 cm, geri koşuda 2–4 cm, yön değiştirirken 11–60 cm. Arena botları raundu çoğu zaman süreyle bitiriyor.

## v28-A – Sunucu: her maç ayrı iş parçacığında (2026-12-22)

- `sunucu/yonetici.js` + `isci.js`: maçlar ana işlemden ayrıldı; bir maç takılırsa yalnız o işçi kurtarılır ya da kapatılır, sağlık denetimi ve lobi yanıt vermeye devam eder. `sikistir.js`: dosyalar önceden sıkıştırılır. `bekci.js`/`tani.js`: takılma nedeni `veri/tani` klasörüne yazılır.
- Ölçüm (bu makine): 40 bağlantı, 3 × 100 kişilik maç: işlemci %12, oyuncu başına 2,8 KB/sn, en uzun adım 73 ms.
- Canlı sunucudaki donmanın kesin tetikleyicisi yeniden üretilemedi; tekrarlarsa neden kendiliğinden kaydedilir.

## v28-D – Boyut, bellek ve grafik düzeyleri (2026-12-22)

- 56 model ikili `.glb` (Meshopt + KTX2). Model dosyaları 103,9 → 92,8 MB. Ekran kartı doku belleği: telefon şehir 409 → 161 MB, telefon vadi 311 → 137 MB, bilgisayar şehir 1082 → 306 MB. Özgün modeller duruyor.
- Maç sonunda model, harita, ses ve gölge bırakılıyor: arka arkaya 10 maçta lobide doku 39,4 MB'ta sabit, hata 0. Uzak bölgenin tamponu atılıp yaklaşınca yerel depodan okunuyor.
- Çok düşük / Düşük / Orta / Yüksek / Ultra / Otomatik; 30–120 FPS; dinamik çözünürlük (Ultra'da kısma yok).
- Telefonun "bellek azaldı" uyarısı oyuna iletiliyor (Android `onTrimMemory`, iPhone `didReceiveMemoryWarning`).
- Ölçümler yazılımsal ekran kartlı tarayıcıda yapıldı. Yapılmadı: gerçek cihazda FPS, ısı, pil, RAM; 60 dakikalık oyun (en uzun kesintisiz deneme 283 sn).

## v29-A – Dürbün ve nişangâh sistemi (2026-12-22)

- 8 Tripo dürbün modeli (kırmızı nokta, holo, 2x, 3x, 4x, 6x, 8x, yan) her silahın kendi rayına oturur. 6x 3–6, 8x 4–8 arası kademesiz: solda kaydırıcı, bilgisayarda tekerlek/tuş; değer hatırlanır.
- Dürbünsüz silah kendi gez-arpacığını kullanır. 2x ve üstünde yuvarlak optik görüntü ve dürbüne özel çizgiler. Ana dürbün ve yan nişangâh arasında geçiş (`U` ya da düğme). Dürbünler ganimet; savaşa dürbünsüz başlanır. Dürbün başına ayrı hassasiyet.
- Test: oturma 64/64 (boşluk 0,00 mm, gömülme 0,30 mm), ana + yan 56/56, oyun içi 27/27, ayarlar 8/8, bilgisayar 4/4, gerçek sunucuda iki oyuncu 16/16, eski istemci 11/11.
- Birleştirmede düzeltilen: arenaya girerken lobideki köpeğin dokusu erken bırakılıyordu; rozet dosyası aynı anda iki kez iniyordu.
- Denenmedi: gerçek cihaz, araç yolcusunun dürbünlü nişanı, izleme modu. Sunucu, bildirilen dürbünün oyuncuda gerçekten olduğunu denetlemiyor.

## v29-B – Rank, sezon ve çerçeveler (2026-12-22)

- Bronz 0, Gümüş 400, Altın 900, Platin 1500, Elmas 2250, Taç 3150, As 4150, As Ustası 4750, As Hâkimi 5450, Fatih (en az 5450 puan ve ilk 100). Puanı yalnız sunucu verir. Sezon, liderlik tablosu, çerçeve seçme, yükselme animasyonu.
- Eski hesaplar bir kez aktarılır; önce `rank_yedek_<tarih>.json` alınır, geri dönüş `node sunucu/rank.js geri <dosya>`.
- Test: birim 61/61, sunucu 41/41, görünüm 10/10, sosyal 8/8, maç 9/9, güvenlik 14/14.

## v30 – Karakter görünürlüğü, kamera ve netlik (2026-12-22)

Karşılaştırma aynı haritada, aynı yerde, aynı 8 mesafede (10–500 m) v26 ile yapıldı. Ölçümler yazılımla çizen başsız tarayıcıdandır; **gerçek telefon veya ekran kartı FPS, RAM ve ısı değeri yoktur.**

**Nedenler ve düzeltmeler**
- Dikey görüş açısı çok genişti (72°), kişiler bu yüzden küçük görünüyordu. Şimdi FPP 58,7°, TPP 50,5°, 4x 13,5°, 8x 6,8°. FPP ve TPP açısı Ayarlar'da ayrı. Kişilerin boyu büyütülmedi (1,8 m; kapı 2,25 m, kat 3 m).
- Sis 50 m'de başlıyordu; şimdi 140–190 m'de başlıyor ve dürbünle bakınca uzuyor.
- Düşmanların turuncu kenar ışığı uzakta kırmızı lekeye dönüyordu; ince, doğal bir ışık oldu.
- Uzak çalılardaki siyah noktalar ve gece görüşünde lila görünen sis, deniz ve ufuk düzeltildi.
- Ayrıntı düzeyi (LOD 0–3) ekrandaki boya göre seçiliyor; dürbünde yüksek ayrıntılı model geliyor.
- Uzak kişilerin animasyonu saniyede 4–12 yerine 55–60 kez yenileniyor. Seyrek gelen konumlar eğriyle birleştiriliyor.
- Sunucu dürbünle bakılan yöndeki kişileri 640 m'ye kadar, saniyede 12,5 kez gönderiyor (önceden 380 m, 3,1 kez).

| Aynı kare | Eski | Yeni |
|---|---|---|
| 100 m'deki kişi, TPP / 4x / 8x (ekran noktası) | 10 / 47 / 95 | 15 / 63 / 127 |
| 500 m'deki kişi, 4x / 8x | 9 / 19 | 13 / 25 |
| Üçgen, vadi TPP / 4x / 8x | 1,32 / 1,01 / 0,96 milyon | 0,60 / 0,40 / 0,40 milyon |
| Üçgen, şehir TPP / 4x | 1,67 / 1,20 milyon | 0,80 / 0,64 milyon |
| Çizim çağrısı, şehir TPP / 4x | 525 / 285 | 383 / 239 |

**Testler**
- Gerçek sunucu, 5 düşman (koşma, eğilme, yatarak ve ayakta ateş, şarjör), 60 m 2x, 150 m 4x, 300 m 8x: 60 ve 150 m'de donma ya da sıçrama yok, sayfa hatası 0. 300 m'de koşan kişi görüşten çıkarken 4 saniyede üç kez 0,5 m atladı.
- Ara değer: 1,58 milyon rastgele karede geçersiz sayı 0. İlk yazımda bir sıra hatası vardı ve kişiyi donduruyordu; bu test yakaladı, düzeltildi.
- Nişangâhın gösterdiği yere isabet (yayılma kapalı; TPP, FPP, 4x; 25–200 m; iki harita): 24 atışın 24'ü isabet.
- Sunucu: 40 bağlantı, 3 × 100 kişilik maç, işlemci %12, kişi başı 2,8 KB/sn. Yakın çatışmada kişi başı trafik ölçümü 11,8 → 15,2 KB/sn, dürbünde 20,3 KB/sn.

**Bilinmesi gereken:** Silah menzilleri değişmedi (M416 220 m, keskin nişancı 420 m). 4x ile 300 m'deki kişi artık net görülüyor ama M416 mermisi oraya ulaşmıyor.

## v30 ek düzeltme (2026-12-23)
- Hata: elenen oyuncunun yere düşen silahı 15 sn sahnede kalıyordu; maç bu sürede biterse silah lobiye taşınıyor, dürbün dokusu bellekten silindiği için "uploadTexture … width" hatası çıkıyordu. Maç bitince bu silahlar da kaldırılıyor (`game.js: yerSil`).
- Doğrulama: arena, aynı takım, iki tarayıcı, gerçek sunucu: iki koşu 20/20 (sahnede dokusu boş nesne arayan dedektörle).
- iPhone IPA: GitHub 15 dakikada boş macOS makinesi bulamayınca işi düşürüyor; yeniden deneniyor. `codemagic.yaml` yedek yoldur, denenmedi.

## v31 – Lobi sohbeti, yönetim, yumruk, pencere, güncelleme (2026-12-23)

Denemeler: yazılımla çizilen tarayıcı + gerçek sunucu kodu. Gerçek telefonda DENENMEDİ.

- **Lobi**: BAŞLAT'ın solunda mikrofon/hoparlör (mikrofon yalnız basınca açılır); ayak hizasında isim + ok menüsü (Profili gör; sahipte Odadan at, Lobiyi devret; yetki sunucuda); başkasının tam sayfa profili; okundu bilgisi hesapta; açılışta "Giriş yap". Sunucu 29/29, üç oyunculu arayüz 40/40 (844×390 ve 640×300), ses 20/20 ve 24/24.
- **Yönetim** (yalnız yetkili hesap): 1/7/365 gün ban + zorunlu neden, banı kaldırma, girişte uyarı; ID ile 111 kilitli eşyayı gönderme; 75 m görme, açıkta yeşil, engel arkasında kırmızı siluet. Birim 22/22, sunucu 45/45, görme yayını 8/8. Ban ekranının son adımında (ban kalkınca yeniden giriş) ağır yük altında bir zaman aşımı görüldü; bir önceki koşuda geçmişti.
- **Maç**: arena listesi skor şeridinden; arena 5 dakika (sunucu saati; 7 tur alan yine hemen kazanır; taraflar yarıda değişir, para sıfırlanmaz); isim yanında Takip et/Bırak, onaylı Devret; takım listesi hep 1-2-3-4; işarete mesafeli çizgi. Kurallar 30/30, arena 17/17, takip 25/25, uçak+çizgi 22/22.
- **Hareket**: pencereden geçme 624/624 (312 pencere, üç harita), alçak engel şehir 174/174, vadi 184/184, arena 193/195; Ayarlar › Genel › Tırmanma; enerji barı (sunucu yetkili, 100 sn'de yaklaşık 45 can); direksiyon 90° dönüşte 1,5–3 kat hızlı; beş parmak 16/16.
- **Silah**: desene göre namlu/iz/isabet efekti, ölüm sandığında ölenin hareketli deseni, silah sırttayken ateş ve dürbün yok, ateş butonu elde bıçak varsa bıçağa, yoksa yumruğa döner; gerçek kayıttan yumruk; bütün bıçaklarda yeni el tutuşu. İki oyunculu 22/22, yumruk hasarı 20/20.
- **Güncelleme**: sunucu yeniden kurulunca/çökünce hesap açık kalır (eski sürüm 6 adımda kalıyordu, şimdi 17/17); "Oyunu güncelle" ekranı ve sürüm; Android'de APK indir + kur (son onay oyuncuda); CDN'in eski kodu saatlerce göstermesi düzeltildi.
- **Bellek**: maçta görünüp kaybolan karakterlerin iskelet dokuları artık bırakılıyor. v30 dayanıklılık ölçümü: 62,8 dk, 11 maç, hata 0.
- **Bilinen**: arenada iki sandığın kenarından oyuncu kayabiliyor. Android sessiz kuruluma, iPhone uygulama içinden IPA kurmaya izin vermez.

## v32 – Silah desenli ölüm sandığı, kaynak paketleri, uygulama sesi, kaydırma (2026-12-23)

Denemeler: yazılımla çizilen tarayıcı + gerçek sunucu kodu. Gerçek telefonda DENENMEDİ.

- **Ölüm sandığı**: sandık artık silahın desenini taşır; üstünde aynı desende, elinde tüfekli asker heykeli var (`heykel.js`, oyunun kendi askerinden bir kez pişirilir, yeni model dosyası yok). Sıra: ölenin elindeki silah → öldürenin silahı → ölenin sandık deseni → öldürenin sandık deseni. Kural sunucuda ve oyunda aynı; iki oyunculu 23/23.
- **Yönetim penceresi**: sekmeler yana, eşya listesi aşağı parmakla kayıyor (gerçek dokunuş olayıyla: v31'de 0 piksel, şimdi kayıyor, 3/3). Neden: oyunun genel dokunma engeli kaydırmayı da durduruyordu.
- **Ateş efekti**: desene bağlı namlu/iz/isabet efekti kaldırıldı, normal ateş kaldı.
- **Görme**: bot yazısı ve metre kaldırıldı; yalnız gerçek oyuncunun adı.
- **Uygulama sesi**: iPhone kabuğunun mp3 için verdiği "durum 0" yanıtı taklit edildi: v31'de 0 ses açılıyordu, şimdi 110/110 ses ve ölçülen gerçek ses çıkışı. Bütün sesler tek pakette (`s/ses.bin`). Ayarlar › Ses › SESİ DENE düğmesi durumu yazar. Android'deki sessizliğin kesin nedeni bulunamadı; aynı düzeltmeler ona da uygulanıyor.
- **Kaynak paketleri**: Ayarlar › Paketler. Uygulamada hepsi telefonda; tarayıcıda harita/desen/araç/karakter ayrı ayrı iner, desen paketi olmayan desenleri göremez, inmemiş haritaya girerken sorulur (8/8).
- **Yükleme**: uygulamada modeller lobide telefondan belleğe açılır ve maçlar arasında kalır (yalnız seçili harita; bellek tasarrufu, düşük bellek uyarısı ve çökme sonrası kapanır). Ölçüm: ikinci maçta model beklemesi 17,1 sn → 0 sn, maça giriş 23,7 → 7,2 sn; harita değiştirince sayfa hatası yok.
- **Başka**: kask ayrıntı düzeyi bütün uzaklıklarda işliyor (karakter başına daha az üçgen); küçültülmüş mini haritada "DARALIYOR" yazısı sığıyor.
- v31 denemeleri yeniden: arena 17/17, lobi 40/40, beş parmak 16/16, yönetim birim 22/22.
- Bellek (v31): 25 dakikada üç uzun maç sonrası lobide doku sayısı sabit (65/65/65).

## v33 – Lobide indirme butonu ve telefona inen paketler (2026-12-23)
- **Lobi**: sol üstte, logonun yanında İNDİR butonu. Eksik paket varsa kırmızı nokta, inerken yüzde ve çubuk gösterir. Dokununca küçük bir sayfa açılır: 7 paket, her birinde boyut + İNDİR / DURDUR, üstte toplam ve HEPSİNİ İNDİR. Ayarlar › Paketler aynı listeyi gösterir.
- **APK / IPA artık küçük**: haritalar, araçlar, karakterler ve desenler (85 dosya, 55 MB) uygulamanın içinde değil. Oyuncu lobiden telefonuna indirir; dosyalar uygulamanın kalıcı klasörüne yazılır, SHA-256 ile doğrulanır, yarıda kalan indirme kaldığı yerden sürer. Haritası inmemiş maça girilmez, sorulur; inmeyen karakterin yerine asker görünür, inmeyen desen görünmez.
- Güncellemede yalnız inmiş paketlerin değişen dosyaları iner; uygulama yeniden kurulunca (silinmeden) paketler kalır. Eksik ya da bozuk paket oyunun açılışını engellemez. Paketleri içinde gelen eski uygulamalar (v32 ve öncesi) ve Windows sürümü değişmeden çalışır.
- Yeni: `web/paketler.js` (tanım), `web/paketler.json` (derlemede üretilir), `uygulama/ortak/paket-ayir.js`, `uygulama/deneme/paket.deneme.mjs`; `paket.json` içinde `istege` ve (uygulamada) `dis` alanları.
- Denemeler: indirme çekirdeği 24/24 (gerçek sunucu ve disk: durdur/sürdür, güncelleme, internetsiz, yeniden kurulum), eski güncelleme denemesi 64/64, uygulama kipi 17/17, az paketle maç 10/10, tarayıcıda paket 8/8, altı ekran boyutunda yerleşim, üç oyunculu lobi 40/40, iki oyunculu maç. Gerçek telefonda denenmedi (iPhone ve Android köprüsü tarayıcıda taklit edildi).

## v34 – Ajans, bütün sistemlerin denetimi, yeni hareketler, bomba (2026-12-23)

Denemeler: yazılımla çizilen tarayıcı + gerçek sunucu kodu. Gerçek telefonda DENENMEDİ. Ayrıntı: BUG_FIX_REPORT.md, PERFORMANCE_REPORT.md, TEST_REPORT.md, RELEASE_NOTES.md, Belgeler/ANIMASYON_RAPORU.md.

- **Ajans**: kurma, katılma, yönetim ve puan (sunucu 94/94, puan 13/13, ekran 32/32).
- **Hareketler**: silahsız ve silahlı koşu gönderilen iki videoya göre; ayak kilidi (`salin.js`), belden eğilme, merdiven ayağı, zıplama, araca binme, yüzme, hareket çarkı (`jest.js`, `sosyalklip.js`). Ücretsiz ve ticari kullanıma açık kayıtlar; Tripo 0 kredi.
- **Bomba** (`bombaat.js`): ele alınır, ateş basılıyken kırmızı çizgi ve işaret, yalnız bırakınca atılır, çarpıyla iptal. İki oyuncuda 17/17. Paket: 19. bayt bit 4 bomba, bit 5-6 eğilme; sunucudan 20. bayt bit 7, 21. bayt bit 6-7.
- **Sunucu denetimi**: 12 tür hata (hesap klasörü izni, deneme sınırı yarışı, eşya çoğaltma, bellek şişmesi, hayalet oyuncu…); her gece yedek ve `kurulum.sh --geri`.
- **Oyun denetimi**: 1.336 düğme basışı, 0 sayfa hatası; yutulan ateş basışı, 120/144 Hz ölçümü ve ekran kusurları düzeltildi; Windows'ta kenarlıksız pencere ve VSync.
- **Uygulama**: v33'teki "paketler sonradan iner" kararı kullanıcının yeni isteğiyle değişti: bütün paketler yeniden uygulamanın içinde. İNDİR sayfası duruyor.
- **Eksik**: hareketli kapı, fizikli düşme, dalma, telefon ölçümü; Unity'ye bomba tutuşu ve belden eğilme aktarılmadı.

## v35 – Performans, sunucu ve çok oyunculu (2026-12-23)

Ayrıntı: PERFORMANCE_REPORT.md, BUG_FIX_REPORT.md, TEST_REPORT.md. Gerçek telefonda ve canlı VPS'te ölçüm YOK.

- **Sunucu**: maç sınırı donanıma göre (`yonetici.js`), aşırı yük koruması, yük günlüğü (`izle.js`), isteğe bağlı ikinci maç sunucusu (`uzak.js`, ayar `/etc/soncephe/mac.env`).
- **Oyun**: gölge malzemeleri ayrıldı (`golge.js`), uzak parmaklar (`karlod.js`), dürbün malzemesi (`durbun.js`), mermi yolu ve lambalar (`game.js`), kötü hatta yumuşak yetişme (`ara.js`).
- **Grafik**: altı düzey ve HDR (`duzey.js`, `gece.js`).
- **Unity**: aynı düzey adları ve FPS seçenekleri, derleme ayarları (`SCBuild.cs`, `SCSetup.cs`), dinamik çözünürlük, bellek uyarısında doku bütçesini kısma. Yalnız derlendi.

## v36 – Yeni lobi düzeni, silahlı koşu, genel sıralama, kasma (2026-12-23)

Gerçek telefonda DENENMEDİ; telefon ölçümü artık oyunun kendisinden geliyor (`/saglik` → `telefon`).

- **Lobi** (`stil36.css`, `index.html`, `lobiad.js`, `jest.js`, `sosyal.js`): profil solda, BAŞLAT + harita + mod sol altta, beş buton sağ altta, ses butonları yalnız takımda.
- **Koşu** (`kavrama.js`, `game.js`): göğüs önünde iki elle, namlu sola; 4,2 / 6,4 m/sn.
- **Sıralama** (`rutbe.js`, `sayfalar.js`, `sunucu/rank.js` → `genel`): herkes en iyi moduyla.
- **Kasma** (`isik.js`, `duzey.js`, `kalite.js`): ışık ve gölge işi azaltıldı, ağır seçimler bir kez Otomatik'e alındı.
- **Ölçüm** (`olcum.js`, `sunucu/olcum.js`): maçta 40 saniyede bir kare hızı; son 120 kayıt, ad ve kimlik yok.

## v37 – Nişangâh, çanta, hep gündüz, araç kamerası, şans sandığı, lobi (2026-12-23)

Gerçek telefonda DENENMEDİ.

- **Nişangâh ve dürbün** (`durbun.js`, `durbunray.js`, `durbuncanta.js`, `otoal.js`, `mj/Durbunler.json`): yeni model Tripo ile bir kez üretildi (kredi defterinde).
- **Çanta** (`canta.js`, `ganimet.js`): sürükleyip atma/takma, otomatik toplama sınırları.
- **Maç** (`gece.js`, `game.js`, `harita.js`, `bolgeciz.js`, `sehir.js`, `arac.js`, `gosterge.js`): hep gündüz, HIZ + KOŞ, kare harita, 500 m, kamera, can çubuğu, ayrılma onayı.
- **Lobi** (`stil37.css`, `lobiad.js`, `sosyal.js`; `sunucu/server.js`, `sunucu/sosyal.js`): otomatik takım, tam boy arkadaş listesi, Ayrıl, çevrim içi/dışı, mikrofon simgesi.
- **Şans sandığı** (`sans.js`, `stil38sans.css`, `sunucu/sans.js`): çekiliş ve bakiye yalnız sunucuda; seviye/rütbe kilitleri kalktı, eski açılmış eşyalar bir kez hesaba yazıldı.
- **Ağ** (`vps/ws-isci.js`, `vps/net-vps.js`): bağlantı ayrı iş parçacığında.
- **Yetkili hesap** (`gorme.js`, `sunucu/mac.js`): ayar kartı.

## v38 – Bekleme alanı duruşu, arenada silah alma, hızlı konum iletimi, hafif arayüz (2026-12-23)
- **Karakter** (`game.js`): Yeşil Vadi'de bekleme alanı deniz sayılmıyor, karakter yere gömülmüyor.
- **Arena** (`sunucu/arena.js`, `arenaui.js`, `mac.js`): elenenin silahı yere düşer, sunucu onayıyla alınır; joystick yanındaki para yazısı kalktı.
- **Ağ** (`sunucu/mac.js`, `sunucu/isci.js`, `ara.js`): iki adımın ortasında ek görüntü, yakında gerçek oyuncu varken sık gönderim; hat süresi ayrıca ölçülür.
- **Akıcılık** (`pusula.js`, `gorme.js`, `duzey.js`, `olcum.js`): pusula ve can çubukları hafifledi, 60 Hz ekran doğru tanınıyor.
- Kalan: telefondaki yeni kare hızı ve hat süresi, kullanıcı sunucuyu ve uygulamayı güncelleyince okunacak.

## v39 – AUG, Groza, AWM; yardım uçağı ve sandığı; lobi düzeni (2026-12-23)

| İstek | Yapılan | Test (yazılımsal ekran kartlı tarayıcı, gerçek sunucu kodu) |
|---|---|---|
| AUG, Groza, AWM | Modeller, 6 karakterde el tutuşu, kendi sesleri, 28'er desen, dürbün rayı, simge, uzak modeller, sunucu hasar değerleri. Yalnız yardım sandığından çıkar | Eller 18/18 hesaplandı ve gözle bakıldı; ateş, dürbün, şarjör çalıştı; desenli öldürme efekti ve sandık iki oyuncuda da göründü |
| Gökyüzündeki uçaklar | Kalktı | Görüntü |
| Yardım sandığı | 5 dakikada bir uçak, paraşütlü sandık, kırmızı duman, uçak sesi, harita işareti. İçinde üç silahtan biri + mermi + dürbün + 3. seviye kask ve yelek | İki oyuncu 12/12; yeni gölgelendirici derlemesi 3 → 0 (ilk sandıkta takılma olmasın) |
| Lobi | GLOBAL ve ÖZEL ayrı buton, global mesaj bildirimi yok, son oynananlar en çok 10 kişi ve gece 00.00'da (Türkiye) sıfırlanır, satırda DAVET ET / İSTEK YOLLA / KATIL, ajans sohbeti 00.00'da sıfırlanır, şans sandığı gizli | Üç oyuncu 12/12, sunucu 15/15 |
| Sıralama | Seçili mod ile gelen liste karışıyordu; düzeltildi | 6/6 |
| Envanter | Yalnız sahip olunan eşya ve desen görünür | Bütün bölümler gezildi, kilitli eşya 0 |
| iPhone kasması | Karakter iskelet verisi çizimden önce gönderiliyor; çizim geçişi bölünmüyor (kare başına 4 → 0) | Telefonda ÖLÇÜLMEDİ, güncellemeden sonra okunacak |

Genel testler (16 grup) hatasız. Bilinen sınırlar: AUG/Groza/AWM ve yardım sandığı yalnız tarayıcı/uygulama sürümünde, Unity projesinde yok. AUG ve Groza elde yapılmış modellerdir (Tripo'nun AUG çıktısı AUG'ye benzemedi, Groza isteğini Tripo reddetti). IPA imzasız, EXE imzasız.

## v40 – Koşma ve buton hataları, sabit MS, gizli Hız çizgisi (2026-12-23)

| Sorun / istek | Neden | Yapılan | Test (gerçek dokunma olaylarıyla, bilgisayarda) |
|---|---|---|---|
| Bazen koşmuyor | Hızlı koşu yalnız parmak Hız butonunun tam üstündeyken açıktı; biraz yukarı kaçınca kapanıyordu. Eğilip kalkınca geri gelmiyordu, çömelikken yukarı itince çömelik kalıyordu | Çizginin üstündeki her yer sayılır; durum her karede hesaplanır; çömelikken yukarı itince ayağa kalkıp koşar | Eski sürüm 13 koşma durumunun 5'inde kaldı, yenisi hepsini geçti (dürbünsüz yana eğilme ile birlikte 15 satır) |
| Joystick bazen ölü | Kaybolan ilk parmak ya da odak kaybı joystick'i kilitliyordu; dairenin hemen dışına basınca kamera dönüyordu | Yeni parmak devralır, kıpırdayan parmak yeniden tutulur, dairenin çevresi de joystick sayılır | Aynı test |
| Butonlar birbirini engelliyor | Açık sandık penceresi dürbün, bıçak ve iki yana eğilme butonunu tamamen, nişan ve şarjörü kısmen örtüyordu | Pencere butonların soluna alındı | Dolu sandıkta örtülen buton 6 -> 0; joystick basılıyken 17 buton yürürken, hızlı koşarken, telefon dik tutulurken ve üç parmakla işini yaptı |
| MS | Düzenleyicideydi | Sol en alt köşede sabit (lobi + oyun), düzenleyicide yok | 9/9 |
| Hız butonu ve çizgisi | Oyunda görünüyordu | Oyunda gizli; yalnız düzenleyicide görünür, yalnız yukarı/aşağı taşınır, yüksekliği hızlı koşunun başladığı yerdir | 9/9 |

Hızlı koşu yalnız yukarı itince açılır; yana ve geriye çekmek açmaz. Gerçek iPhone'da denenmedi.

## v41 – büyük haritalar (2026-12-23)

| | Yıkık Şehir | Yeşil Vadi |
|---|---|---|
| Boyut / alan | 8 × 8 km / 64 km² (deniz dahil) | 2 × 2 km / 4 km² (deniz dahil) |
| Oyuncu | 100 | 52 |
| Hızlandırılmış deneme maçında süre | 1.722 sn (28,7 dk) | 814 sn (13,6 dk) |
| Yerleşim | 16 | 10 |
| Girilebilir ev | 1.933 yeni + 418 eski merkez | 209 |
| Eşya noktası | 12.550 | 833 |
| Araç | 141 | 50 |
| Köprü | 3 | 4 |

- Eski şehir (0,82 × 1,8 km) değişmeden yeni haritanın ortasında duruyor. Eski Yeşil Vadi'nin yerini yeni harita aldı.
- Ağaç, çalı, taş, çimen, zemin, duvar ve çatı dokuları Poly Haven (CC0); kaynak listesi LISANSLAR.md içinde. Tripo kredisi harcanmadı.
- Arazi 8 m (şehir) / 4 m (vadi) aralıklı yükseklik verisi; evler ve ağaçlar oyuncu yaklaştıkça kuruluyor. Yerde görüş 500 m sınırında, uçaktan yaklaşık 1.900 m.
- Sunucu aynı arazi, ev, ağaç, taş ve çit çarpışmasını kullanıyor: harita yükleme 0,14 sn (vadi) / 1,1 sn (şehir), maç adımı ortalama 0,18–0,25 ms.
- Eşya taraması yalnız yakındakilere bakıyor: şehirde kare başına 0,95 → 0,19 ms (bu makinede).
- Protokol 4: eski uygulamalar maça giremez, "Oyunu güncelle" ekranı çıkar.

Çevrim içi deneme (gerçek sunucu kodu, iki oyuncu): uçak konumu, atlayış, iniş yüksekliği, uzak köşede takım arkadaşını görme, eşya listesi, silah alma, araç sürme iki haritada da çalıştı.
Yapılmayanlar: gerçek iPhone/Android'de kare hızı ölçülmedi; haritalar yalnız tarayıcı/uygulama sürümünde, Unity projesinde yok.

## v42 – hasar, isabet, hareket, sürükleme, yeni eşya modelleri (2026-12-23)

- Hasar kuralları sunucuda da aynı: AWM tek, KSR-29 iki mermi; silah hasarlarının hepsi farklı.
- Vurma alanı çizilen gövdeyle sekiz pozda üst üste konup karşılaştırıldı; son ölçümden sonra yarıçaplar 1,2 cm daha daraltıldı.
- Botların çatışmadaki ortalama hızı 0,5 → 1,6–1,7 m/sn; ateş sayısı ve hasarları aynı düzeyde.
- Yön değiştirme (sağdan sola) 0,18 sn, tam hıza çıkma 0,17 sn.
- Çanta 2.400–2.600 üçgen, tek çizim; askı yolu her karakterin gövdesine ışın atılarak ölçüldü.

Gerçek iPhone/Android'de denenmedi. Bu değişiklikler Unity projesinde yok.

## Sürüm 43
Tamamlandı: kendiliğinden silah alma, aynı silahtan iki tane, birleşik ölüm sandığı penceresi (üçlü sıra), namlu yönünde alev ve uçan mermi izi, çubuğu az itince hızlı hareket. Yeni dosyalar: `ikiz.js`, `ates.js`. Tripo kredisi harcanmadı.

## Sürüm 44
Tamamlandı: özel oda sistemi (`oda.js`, `odaui.js`), 4'e 4 Ambar haritası (`ambarplan.js`, `ambar.js`, `ambarmac.js`), mini haritada uçak yolu (`rota.js`) ve belirgin alan çizgileri, yavaşlatılmış botlar, sabit sol üst satırlar, iyileştirme seçme oku (`iyisec.js`), tek mesaj satırı, gece sıfırlanan Global sohbet, sormadan ayrılma. Ambar kendi kodumuz ve oyunun mevcut dokularıyla yapıldı; Tripo kredisi harcanmadı.

## Sürüm 51

- Lobi ve profil: tek dokunuşla atma ve devretme, sade profil, lobi simgesi ve sağa kaydırma; Bronz, Gümüş ve Altın çerçeveleri kalktı.
- Tank topu. (Uçulabilir helikopter ve küçük uçak da yapıldı; istek üzerine oyunculara kapatıldı, haritaya konmuyor.)
- Tüneller: Yıkık Şehir'de üç, Yeşil Vadi'de bir.
- Botlar merdiven, üst kat, pencere ve tünel kullanır.
- Yeni hareketler: silah inceleme, yöne göre düşme, yere ve suya atılma, kenara tutunma, kask takma, yaralı yürüyüş, kurma kolu.
- Ayarlar › Grafik ve FPS altında 20 saniyelik FPS testi: kasmanın nedenini telefonda ölçer.
- Bağlantı sürümü 5 oldu: 50 ve öncesi uygulamalar güncelleme ekranını görür.
- Sıradaki sürüm 52: Yıkık Şehir'in yerine Çanakkale haritası.

## Sürüm 50

On yeni silah modeli ve altı karaktere ayrı tutuş, mermi türleri, dürbün görünümleri ve kuralları (`durbunray.js`, `optik50.js`), her desene kendi isabet/öldürme efekti ve ölüm kutusu (`efekt50*.js`, `kutu50.js`, `desen50.js`, `vitrin50.js`), kafa vuruşu sesi, destansı kıyafetler (`kostum50.js`), göz butonu (`gozbak.js`), araç camları (`arabacam.js`) ve bitmeyen turbo.

Kayıtlı bütün istekler tek tek denetlendi; eksik çıkanlar yapıldı: yaralının yardım çağrısı, hazır ol düğmesi, uygulama yeniden açılınca takıma dönüş, omuz ve kamera uzaklığı ayarı, kişi başı ses düzeyi, sessiz çömelme, Türkçe "ilk yardım" sesi, açılır kapanır kapılar (`kapi50.js`: şehirde 14.443, vadide 991, Kum Kale'de 4 kapı).

Profil sayfası araba salonu düzeninde (`profil50.js`, sunucuda `salon.js`). Firavun Zırhı siyah-altın, Firavun Selamı ve üç seviye çanta. Hareketler 52 durumda ölçüldü ve düzeltildi. Çizim yükü azaltıldı (`hafif50.js`, `golge.js`): üçgen sayısı şehirde %47, vadide %48 az.

Tripo harcaması 1.980 / 2.000 krediye ulaştı; yeni model üretilemez.

Açık işler: botların merdiven kullanması ve zıplaması; silahsız yatarken gövdenin 11-17 cm yere girmesi; araca binerken ilk karede sıçrama; çömelip yana ve geriye yürürken hafif ayak kayması; iPhone'da ekran kartı yükü (telefon ölçümü bekleniyor); tünel, tank topu, kullanılabilir helikopter ve uçak; RP, Mağaza ve etkinlik içerikleri; gerçek ödeme bağlantısı. Gerçek telefonda denenmedi. Bu değişiklikler Unity projesinde yok.

## Sürüm 49

Kırmızı bölge (`sunucu/kirmizi.js`, `kirmizi.js`), 7. dakikada başlayan alan, Ambar'da çanta ve dürbün, sağda mesaj kartı, turbo ve araçta iyileşme, katı ağaçlar ve siper taşları, yeni yüzeyler ve sesler, yeni rozet ve çerçeveler (sezon plakalı), Fatih girişi (`fatihgir.js`), yeni lobi, envanter ve isim kutuları, UC paketleri (`sunucu/uc.js`, `uc.js`: talep → yönetici onayı → yükleme), RP, Mağaza ve etkinlik yer tutucuları. 

Aynı sürümün ikinci yarısı: ülke bayrağı (`sunucu/ulke.js`, `ulke.bin.gz`, `bayrak.js`), sağ yarıda açılan büyük harita (`harita.js`), videoya göre silahlı duruş ve hareket (`ince.js`, `salin.js`, `kavrama.js`), yerde ve kutuda mermiler (`yerde.js`, `kovan.js`), bomba atışı (`bombaat.js`) ve yukarı açılan seçim listeleri (`iyisec.js`), 7. dakikaya kadar gizli alan, yeni yol ve zemin (`yol.js`), 1500 m atlayış ve uçak ekranı (`ucakui.js`, `sunucu/ucak.js`), bildirme ve yetkili rolü (`bildir.js`, `sunucu/bildir.js`), düşman işareti (`dusman.js`), seyrek ağaç (`arazi.js`), birbirinden bağımsız dokunuş (`dokun.js`), maç içi denetim (`sunucu/denetim.js`), araçlar: sınıflar ve boya desenleri (`arac.js`), görünüm seçme (`aracsec.js`), ölçüden üretilen iç mekân (`kokpit.js`), turbo izi ve rüzgâr (`turboiz.js`).

Tripo ile araçlar üretildi (hiper araba, iki üstü açık araba, üç motosiklet, üç taksi, üç tank) ve sıradaki sürümün on silahı hazırlandı; harcama yayımlanan en yüksek fiyata göre üst sınır olarak kredi defterinde. Askerî kamyon oyundan çıkarıldı, kaynağı duruyor. Bu değişiklikler Unity projesinde yok.

Açık işler: iPhone'da ekran kartı yükü; iPhone'da üst kenar kaydırma koruması (yeni Mac derlemesi gerekir); RP, Mağaza ve etkinlik içerikleri; gerçek ödeme bağlantısı; sürüm 50: on yeni silah, silah desenleri ve efektleri, dürbün görünümleri.

## Sürüm 48

Karakter belirginliği, canlı görme renkleri, haritada iri takım numaraları + bakış konisi, kalın alan çizgisi, uyarlamalı çözünürlük düzeltmesi. Açık iş: iPhone'da ekran kartı yükü.

## Sürüm 47

Grafik ve FPS sayfası birleştirildi, FPS ekrana göre kendiliğinden seçiliyor, Android kabuğu yüksek yenileme hızı istiyor. Açık iş: kasmanın nedeni (yeni `hiz` ölçümü telefondan bekleniyor).

## Sürüm 46

Menülerin iPhone kenar payı ve lobide kalan gökyüzü düzeltildi. Açık iş: iPhone ve Android'de kasma.

## Sürüm 45
Tamamlandı: oyuncu atmadan sunucu güncellemesi (`kok.js`, `ac.js`, `devir.js`), Kum Kale 8 el ve taraf değişimi, masalı Ambar, AWM ortada, can yenileme, arkadaşın maçını izleme, ölünce süren ses, açılan nişangâh, satır içi takip, oyun içi mesaj (`oyunyaz.js`), ayrı taşınan silah yuvaları, yeni arkadaş ve harita sayfaları (`sosyal.js`, `haritasayfa.js`). Tripo kredisi harcanmadı.
Gerçek iPhone/Android'de denenmedi. Bu değişiklikler Unity projesinde yok.

## v52 – Çanakkale haritası, hava saldırısı, özel yardım sandığı (2026-12-24)

Kullanıcının 52–58 numaralı istekleri. Yıkık Şehir listelerden kalktı, yerine Çanakkale geldi. Yıkık Şehir verisi sunucuda duruyor (eski uygulamalar için), oyuncuya gösterilmiyor.

- **Harita (`harita/canakkale.json` + `.bin`, `arazi.js`, `siper52.js`, `siperag52.js`, `siperyol52.js`):** 2 × 2 km, 2 m aralıklı arazi, 7,1 km siper, 9 karşılıklı cephe, 15 tünel (1.031 m, 12'si karşı sipere çıkar), 16 ahşap kule, 5,6 km tel, 400 demir engel, 3 yanık tank, 8 sürülebilir tank. Ev yok, ağaç yok. Sunucu ve telefon aynı geometriyi hesaplıyor (961.980 değerin 9'u farklı, en büyük fark 3e-14).
- **Görünüş (`siperciz52.js`, `zemin52.js`, `gok52.js`):** kullanıcının seçtiği 1., 3. ve 8. görsele uygun toprak dokuları, dik yerde kireçtaşı, 42 km'ye kadar çizilen deniz ve karşı kıyı. Yakın arazi dört çeyreğe bölündü, ekran dışındaki çeyrekler çizilmiyor.
- **Modeller:** SiperKit, TankEnkaz, KayaKit, SiperTanki, SavasJeti, Fuzeatar. Hepsi kodla ya da CC0 taramalardan yapıldı; Tripo kredisi harcanmadı.
- **Silahlar (`silahsec52.js`):** uçaktan önce Groza, AKM, M416, M16, Kar98, M24 içinden iki silah seçilir. Haritada başka silah çıkmaz. Kurallar sunucuda.
- **Hava saldırısı (`hucum52.js`):** 2–3 jet rasgele geçer, bomba ya da füze atar. Hasar sunucuda hesaplanır, siper korur.
- **Saldırı helikopteri (`heli52.js`):** rasgele gelir, kendi ateş eder, kimse binemez; omuz füzesi ve mermiyle düşer.
- **Yardım sandığı (`ganimet.js`):** 5 dakikada bir; Fuzeatar + 10 füze, AWM + 25 mermi, 8x, kask 1-2-3, yelek 3, iki kamuflaj, 2 ilk yardım, 3 enerji.
- **Omuz füzesi (`fuzeatar52.js`):** hedefe kilitlenir (sarı → kırmızı), hedefteki uyarı alır, tank ve helikopteri vurur.
- **Kamuflaj (`kamo52.js`):** toprak ve yeşil; altı karakterin gövdesine göre üretilir, herkes görür, botlar daha geç fark eder, ölünce sandıktan çıkar.
- **Siper Tankı:** şoför sürer, ikinci kişi top atar; şoför yalnızsa kendisi atar.

Testte bulunup düzeltilenler: sandıkta tanınmayan bir eşya öteki eşyaların sırasını kaydırıyordu (kask isteyene mermi geliyordu); kamuflaj karşı oyuncunun ekranında görünmüyordu; hava saldırısı Çanakkale'de hiç başlamıyordu; kuşbakışında ekran kenarında beyaz üçgenler vardı; zemindeki kaya dokusu yosun yeşiliydi.

## v53 – Mobil performans (2026-12-24)
- Ölçüm: gerçek iPhone (sürüm 52, Çanakkale, yerde) 28–39 kare/sn; darboğaz çizim komutlarının işlenmesi ve oyunun kare hesabı.
- Yapılan: tek kemik dokusu, ekran dışı atlama, önceden hazırlama, daha az geçici bellek, işlemci sınırını tanıyan çözünürlük, ısınma yönetimi, %0,1 düşük FPS ve ısınma ölçümü, tankın ezdiği telin herkeste görünmesi.
- Unity: performans sistemleri eklendi, yalnız derlendi.
- Tutmayan hedefler: ortalama 220 bin üçgen, 0 B geçici bellek. Gerçek telefonda denenmedi.
- Rapor: `Belgeler/OPTIMIZASYON_RAPORU_53.md`.

## v54 – Çanakkale büyük güncelleme ve telefon ısınması (2026-12-24)

Kullanıcının 60–64 numaralı istekleri. Ağ sürümü 6 oldu: 53 ve daha eski uygulamalar güncelleme ekranı görür.

- **Harita (`siper52.js`, `siperciz52.js`, `tirman.js`, `siperyol52.js`):** 19 tünel (3,0 × 3,2 m), siperler 3 m geniş ve 2,1 m derin, 263 merdiven, 6 yüksek tepe, 27 kule, 287 torba duvarı, 814 büyük taş, 752 demir engel, 44 saklanma yeri, 20 tank (7'si taramalı), 8 revir, 8 komuta çadırı.
- **Canlanma (`can55.js`, sunucu ve istemci):** 1 hak; revir, kadın doktor, kişiye özel uçak. 52 kişi. Dörtlüde dört rol. İlk daralma 9. dakikada.
- **Çadır ve tören (`doktor55.js`, `zafer55.js`):** Türk bayrağı, selam, 10 saniyelik türkü. Ezgi ezberden yazıldı, basılı notayla karşılaştırılmadı.
- **Tank ve hava (`tank52.js`, `ates55.js`, `hava51.js`, `hucum52.js`, `heli52.js`):** içeridekiler vurulamaz, kendi topu zarar vermez, füzenin ikinci isabetinde patlar. İki dakikada bir jet ya da helikopter; bombalar öldürmez.
- **Hareket (`savas55.js`, `savasklip55.js`):** CMU insan kaydından, yalnız bu haritada.
- **1915 üniforması (`uniforma55.js`):** tek parça, 52 kişide 139.724 üçgen (eski bot 334.192). Ali ve Esma karakterleri kalktı; hesaplara dokunulmadı.
- **Isınma (`kalite.js` Isi/Tempo/lobiHizi, `olcum.js`):** iPhone saatinin 1 ms adımı korumayı kör ediyordu. Ayrıntı: `PERFORMANCE_REPORT.md`.

- **53.1-1 birleştirmesi:** depoya ayrıca gelen mobil iyileştirmeler (`duzey.js`, `kalite.js`, `karlod.js`, `game.js`) korunarak eklendi. Testi: `testler/v54/mobil531.mjs`; kalkan Ali modeli yerine Can modelini kullanır.

Tutmayan hedef: Çanakkale'de ortalama 220 bin üçgen. Ölçülen ortalama 235 bin; tünel sayılmazsa 250 bin (sürüm 53'te 225 bin). Botların 60 uzun yürüyüşünden 58–60'ı hedefe varıyor.
Denenmeyen: gerçek telefon; Unity projesinde bu yenilikler yok.

## v55 – Karargâh, topçu, 1. Şahıs maçları, karakter ve harita temizliği (2026-12-25)

Kullanıcının 65–98 numaralı istekleri. Ağ sürümü 7 oldu: 54 ve daha eski uygulamalar güncelleme ekranı görür; önce sunucu güncellenir.

- **Karargâh (`kale56.js`, `kaleciz56.js`, `kale56ui.js`; sunucu `kale56.js`, `buyuk/kale56.mjs`):** üç kat, çevre duvarı, 12 gözcü kulesi, 5. dakikada kalkan kubbe, ele geçirme duyurusu, ortaklık. Son savunan yaşarken alınamaz. Alan hep burada biter. Kamyon, tank, savaş uçağı ve helikopteri yalnız elinde tutan taraf kullanır.
- **Topçu (`gemi56.js`, `havan56.js`, `obus56.js`, `obusmodel56.js`):** üç gemi, 16 havan (150 mermi), 6 obüs (40 mermi). Hepsinde yol, hasar ve atış hızı sunucudadır.
- **Merdiven ve siper (`merdiven56.js`, `tirman.js`):** yandan düşme giderildi, siperden zıplayıp tırmanarak çıkılır.
- **Silahlar:** herkes silahsız atlar (`silahsec52.js` kalktı). Çanakkale'de 12 silah yerden, AWM ve omuz füzesi sandıktan çıkar (`ganimet.js`, `buyukharita.js`). Her silahın ayrı tepmesi var, atış hızları düştü. Altı silahın sesi lisanslı (CC0) kayıtlardan yeniden düzenlendi; kaynaklar `SES_LISANS_EK.md`'de.
- **Dürbün (`keskin81.js`, `eldurbun.js`):** yeni keskin nişancı görüntüsü ve çift gözlü el dürbünü (4x/8x/16x). Holografik nişangâh kalktı.
- **Taramalı tank (`tarama83.js`):** yeni kendi yapımımız model; biri sürer, yanındaki makineli tüfeği kullanır.
- **3. / 1. Şahıs:** harita sayfasında ve odalarda seçilir. 1. Şahıs maçında kamera kilitlidir (`game.js` `BAK.k`), düğmesi gizlenir. Eşleşme, puan, sıralama, sezon ve Fatih ayrı tutulur (`rank.js`: `tekli1`, `ikili1`, `manga1`). Eski puanlar 3. Şahıs'ta kalır. Uçak ve paraşüt dışarıdan görülür.
- **Karakterler (`karakterler.js`, `kar55.js`):** Mert ve ona ait dosyalar kalktı, seçmiş hesaplar Can kimliğine geçer. Can "Kasırga", Elif "Kobra" adıyla görünür; hesaplardaki kimlikler değişmedi.
- **Araçlar (`arac.js`, `motorses.js`, `stil92.css`):** görseldeki sürüş düzeni, sabit düğmeler (HUD düzenleyicisinden çıktı, kayıtlı eski yerleri yok sayılır), Otomatik gaz, basılı tutmalı turbo, her araca ayrı motor sesi, yeni ön/arka cam. Çanakkale'ye 8 araba kondu (`canakkale.json`).
- **Takım kartları, takip, mini harita (`stil93.css`, `takip.js`, `stil96.css`):** küçük kartlar, yeni numara renkleri (`gosterge.js` `RENK`), kart içinde takip simgesi, takip edenin kartının sağında paraşüt + takip ettiği numara (uçaktaki ayrı düğme kalktı), yuvarlak mini harita.
- **Silah sesleri:** Kar98, M24, UMP, Uzi ve Groza yeniden biçimlendi; on silahın sesleri ölçülen bantlarda birbirinden ayrılıyor (en yakın iki ses arası 5 dB). Hepsi lisanslı gerçek atış kayıtlarından.
- **3. şahıs duruşu:** gövde yana yatmaz, karakter ortada ve dik.
- **54.1-3 birleştirildi:** depoya ayrıca gelen tüfekli hareketler (`tufekHareket`) bu sürümün içinde. MoCap Online Sampler lisansının ticari izni doğrulanmadı.
- **Kalkanlar:** Yıkık Şehir ve Yeşil Vadi (harita verisi, dokular, paketler, sunucu dosyaları) ile duvar arkası görme özelliği.
- **Ekranlar:** maç içi çanta sağda açılır ve desenleri gösterir (`canta.js`, `stil78.css`); yeni profil salonu (`profilsalon.js`). "Manga" yazıları "4’lü".
- **Akıcılık (`zemin52.js`, `kalite.js`, `olcum.js`):** telefonda zemin gölgelendirici sadeleşti; "31 karede kaldı" sorusu kalktı.
- **iPhone kabuğu:** maçta üst kenarın ilk kaydırması yalnız küçük tutamağı gösterir. İkinci kaydırma bildirim ekranını yine açar; tam kilit yalnız iPhone'un Denetimli Erişim ayarıyla olur.

Bilinen sınırlar: botlar tank sürmez. El dürbünü başka oyuncunun elinde görünmez. Telsiz sesini üreten Piper modelinin ticari kullanım lisansı doğrulanmadı.
Denenmeyen: gerçek telefon; Unity projesinde bu yenilikler yok.

## v56 – Yeni asker, maç sonu sayfası, karargâh uyarısı, tepme (2026-12-25)

Kullanıcının 100–105 numaralı istekleri. Ağ sürümü 7 kaldı: 55 uygulaması yeni sunucuya bağlanır, yeni iletileri yok sayar.

- **Asker (`karakterler.js`, `uniforma55.js`, `mj/Can.json`, `img/kostum/asker56.bin`; üretim `karakter_uretici/v57`):** gövde ve yüz Microsoft Rocketbox (MIT), üniforma ve miğfer kendi yapımımız. Tek karakter kaldı; hesaplardaki eski seçimler ona geçer. İskelet ve klipler aynı. Doktor (oyuncu olmayan) eski kadın gövdesini kullanmaya devam eder.
- **Maç sonu (`sonuc57.js`, `stil57son.css`; sunucu `sonuc57.js`):** pencere yerine sağ üstte düğme, ardından tam ekran sayfa. Takım sayıları sunucudan `sonT` iletisiyle gelir. Sayfa açıkken maç çizilmez.
- **Karargâh (`kale56ui.js`, `telsiz56.js`; sunucu `kale56.js`, `bot.js`, `kurulu56.js`):** uyarıya sunucu karar verir (100 m, araçla 145 m, görülen ya da susturucusuz ateş eden düşman), istemciye yalnız 22,5 derecelik yön ve kat gider. Destek en çok 8 kişi, 12 saniyede yanıt yoksa sıradaki.
- **Tepme (`kavrama.js`, `game.js` `xhGap`):** 3. şahısta silah en çok 8,5 cm geri gelir, seri atışta namlu yükselir; artı 1. ve 3. şahısta aynı açılır.
- **Dürbün (`optik.js`):** 3x, 4x, 6x ve 8x tek görünüm (`keskin81.js`); 3x 0,80 ve 4x 0,86 boyda. `optik50.js` kalktı.
- **Görüntü (`gece.js`, `duzey.js`, `kalite.js`, `zemin52.js`):** renk stili hep Renkli. HD altındaki çözünürlük tabanları yükseldi. Zemin kabartmasındaki 2×2 piksellik siyah noktalar giderildi. Uzaktaki asker koyu zeytin rengine döner.
- **Profil ve lobi (`profil50.js`, `profilsalon.js`, `sayfalar.js`):** yeni alt sıra, K/D'den maç geçmişi, sabit sahne, kaydırarak geçiş, baş üstünde ünvan.

Bilinen sınırlar: savunan botlar artık duvarın dışına kovalamaz; destek botlarının 200 metreden gelmesi 90–120 saniye sürer. Takımdan erken ayrılanın sonuç sayfası sonradan güncellenmez.
Denenmeyen: gerçek telefon. Yükselen çözünürlük tabanlarının telefondaki kare hızına etkisi ölçülmedi. Unity projesinde bu yenilikler yok.


## v65 – Kıyafet deseni silindi, yüzler korundu; Ali animasyonsuz (2026-12-26)

- Yüz ile kıyafet aynı renk resminde olduğu için dosya silinmedi. Üçgen başına maske (baş yüksekliği, saç/örtü, ten rengi, el kemikleri) ile yalnız kıyafet noktaları tek renge boyandı. Üretici: `Gelistirme/WebOyun/karakter_uretici/v65/` (`duz.py` maske, `yaz.py` yazma, `dene.py` denetim).
- Can, Ali ve Askim kabartma dokusunda kıyafetteki aşırı eğim sınırlandı; düz renkte koyu leke yapıyordu. Geometri, iskelet ve öbür veriler bayt bayt aynı.
- `img/kostum/asker59.webp` (Çanakkale üniforması), 7 kart, 4 profil resmi ve Unity'deki `Askim_BaseColor` / `Erkek_BaseColor` da yenilendi.
- `dene.py`: 7/7; yüz, saç ve ten noktalarında ortalama fark 0,20–0,47 (255 üzerinden, JPEG yeniden yazımı), üniformalarda renk sapması 0.
- Asıl dosyalar git geçmişinde, 64.0-1 sürümünde. Gerçek telefonda test edilmedi.
- Ali (`donuk65.js`): kemikler ve eldeki silah dört sabit duruştan (ayakta, eğilmiş, yatmış, araçta) birinde tutulur, geçiş yoktur. Klip saati ve hareket adı işlemeye devam eder; ağ, adım sesi ve isabet kutusu bunları kullanır. Birinci şahısta şarjör el hareketi de kapalı.
- `testler/v65/ali126.cjs`: 14 harekette Ali 0 mm, öteki karakter oynuyor. `testler/v65/ali_mac.cjs`: gerçek sunucuda iki oyuncu, iki ekranda da çizilen gövde sabit, yol alıyor (14/14).

## v64 – Çanakkale: saldırı helikopteri, gemiler ve deniz kalktı; geçilmez sınır (2026-12-25)

- Silinen: `heli52.js`, `gemi56.js` (istemci + sunucu), `Gemi56` modeli, su dokusu, gemi/helikopter telsiz sesleri, omuz füzesinin helikopter hedefi, 21 kayık ile iskele. Çatıdaki binilebilir helikopter duruyor.
- Sınır: `arazi.js` / `arazi.mjs` içinde `sinirKur` (kara çizgisine tam uzaklık, 4 m ızgara). İstemci ve sunucu aynı işlevi kullanır. Kara çizgisinin dışı 0,6 m'de düz toprak.
- İstemci: yaya ve kara aracı `collide` içinde, paraşüt `sinirCek`, helikopter ve yerdeki uçak `hava51 sinirla` (hasarsız), havadaki uçak `kenar` (130 m önden döner).
- Sunucu: dışarıdaki yaya, kara aracı (1,5 m pay) ve helikopter konumu (3 m pay) geri çevrilir; bot yolu sınırdan 3 m içeride kalır. Protokol 8.
- Görünüş: `zemin52.js` deniz yerine tek renk toprak halkası, `gok52.js` ufukta her yönde dağ sırası, haritalarda sınır çizgisi.
- Denendi (bulut makinesi): sınır tek kapalı parça, 2.416 ganimet / 45 araç / 1.932 siper noktası içeride; dört yönde koşu, tank, paraşüt, helikopter, jet; sunucuda 420 oyun saniyesi 51 bot, 32.043 konum, dışarıda 0. Testler `Gelistirme/WebOyun/testler/v64/`.
- Bilinen: havadaki jet dönerken sınırı kısa süre aşabilir (ölçülen en çok 53 m). Gerçek telefonda test edilmedi.

## v63 – Lobi dizilişi, izleme sırası, jet bombası, oda, bellek ve ısınma (2026-12-25)

- 62.0-3, 62.0-4 ve 62.0-5 (mobil koruma, iniş donması) bu sürüme birleştirildi.
- **Lobi:** dört kişilik diziliş ve isim kutuları. Kamera takımın kişi sayısına bağlıdır; sayfa açıp kapatmak onu oynatmaz. `testler/v63/lobi122.cjs`, üç ekran boyunda 18/18. `testler/v61/lobi116.cjs` 16/17: "takım gelince kamera oynamadı" maddesi yeni dizilişle geçersizdir.
- **İzleme (`sunucu/izle63.js`):** ölen oyuncu önce takım arkadaşını, takımı bitince kendilerini bitiren takımı, o da ölürse sıradaki takımı izler. İzleyenin kendi karakteri çizilmez (`izleyenGizle`). `iz63.cjs`, `sey_iki63.cjs`, `sey_cnk63.cjs`.
- **Jet bombası:** oyuncunun kullandığı jette sınırsız. İsabet eden bayılır; yerdekini ikinci bomba bitirmez. Kamera 1. ve 3. şahısta düşen bombayı izler, patlamadan sonra uçağa döner (`arac56.js` `bakis`, `hava51.js` `bombaKam`). Alçakta ya da önü yükselen arazide dönmez. `jet63.cjs` 22/22, kare kare görüntü: `bomba63.cjs`.
- **Oda (`sunucu/oda.js`):** maç açılınca oda dağılır; maçtan sonra herkes boş lobidedir, yeni oda sıfırdan kurulur. `oda63.cjs` Ambar 15/15, Çanakkale 15/15.
- **Bellek:** Çanakkale maçında, Ultra HD telefon ayarıyla, bulut makinesinde ölçülen toplam 546 → yaklaşık 450 MB. Arazi ve çalı dokuları sıkıştırılmış (KTX2), kullanılan doku ve model kopyaları bırakılır, telefonda gölge haritası en çok 1536, sesler 24 kHz, üç kişisel karakter yaklaşık 26 bin üçgen.
- **Isınma:** yalnız izlerken 30 kare. Kayıtlı ayarlar değişmez.
- **Mobil korumada gölge:** `shadowMap.enabled` değiştiği için inişte 20 program yeniden derleniyordu. Artık gölge geçişi atlanır ve ışığın bias'ı ile gölge haritası hiç okunmaz: 0 yeniden derleme (`golgegecis.cjs`).
- **Gerçek iPhone ölçümü (62.0-5):** en uzun kare aralığı paraşütte 15,5 sn, inişte 3,3 sn; 62.0-2 ölçümlerinde böyle bir donma yok. Bulut makinesinde aynı iniş (`inis63.cjs`): 62.0-5'in gölge kapatma yolu 21 program derliyor, 63 hiç derlemiyor. 63'ün iPhone ölçümü bekleniyor.
- iPhone'da oyundan atmanın bittiği, telefon ısısı ve gerçek kare hızı: Test edilmedi (gerçek telefon gerekir).

## v62 – Yeni yürüme, koşma, eğilme, yatma ve sürünme hareketleri (2026-12-25)

- 23 hareket için 25 yeni klip (`klip62.js`), kaynak CMU hareket kayıtları (ücretsiz, ticari kullanıma açık). Mixamo hesapsız indirmeye izin vermediği için kullanılmadı.
- `anim62.js`: tek seçici (`sec62`); kendi karakteri, takım arkadaşı, düşman ve botlar aynı yerden seçer. Duruş değişince geçiş klibi oynar, vazgeçilirse geri sarılır. Ağ kimlikleri değişmedi; yeni ileti yok.
- Bu hareketlerin eski klipleri ve seçicileri `savas55.js`, `kosuklip.js`, `savasklip55.js`, `hareket.js`, `kavrama.js`, `salin.js` ile model paketlerinden çıkarıldı.
- Düzeltilen: duran takım arkadaşı, ekran takılınca koşarak zıplıyor görünüyordu; seçim artık zıplamadan önceki duruşa da bakar.
- 62.0-2, eski bir hata: `siperciz52.js` ısınması bayrak ve duman gölgelendiricisini çoğaltmasız derliyordu; derleme başarısız olup konsola "program not valid" düşüyordu. Artık oyundaki gibi çoğaltılmış nesneyle ısınır. İzleyen test: `testler/v62/uygk.cjs`.
- Üretim: `Unity/Tools/Animasyon/hareket62`. Test: `testler/v62` (iki oyuncu, gerçek sunucu: `iki62.cjs`; geçişler: `gecis62.cjs`).
- Birebir kayıt olmayan: yüzüstü sürünme (yatış kaydı + emekleme ritmi), yere yatma (kalkma kaydının tersi).
- Bilinen: yere yatarken ayak biraz kayar. Unity Animator'ı değişmedi.
- Telefonda ölçüm: Test edilmedi.

## v61 – Kişisel karakterlerde bütün giysiler, sabit lobi kamerası, sabit koşu hızı (2026-12-25)

- Lobi (`game.js` `VLOBI`, `gorunum`): sayfa kapanınca profil görünümü lobinin kamerasında kalıyordu; artık tek ve sabit kamera. 896×414, 800×360 ve 667×320'de dört kişiyle, altı sayfa açılıp kapatılarak ölçüldü (`testler/v61/lobi116.cjs`, 17/17).
- `lobiad.js`: durum yazısı etkinlik kartının, isim kutusu mikrofonun altında kalmaz.
- Koşu hızı (`game.js` `KOS_K`): silahla 1,3, silahsız 1,4; HIZ çubuğu, `HZC`, `bAuto`, `hizYol` ve stilleri kaldırıldı. Kayıtlı eski çubuk yeri yok sayılır. Gerçek maçta ölçüm: silahla 6,76, silahsız 7,84 m/sn (`testler/v61/hiz117.cjs`).
- `mac.js` `durumAl`: yayanın hız sınırı 16 → 10 m/sn. Değiştirilmiş istemci bundan hızlı ilerleyemez (bağlantı takılması için 2 saniyelik pay durur).
- `yetki.js`: `seviye` komutu ve `kar:<Karakter>` ile hesap bulma (`rank.js` `seviyeVer`; `testler/v61/yetki116.cjs`, 6/6).
- Kişisel karakterde bütün giysiler: `kiyafet.js` `sahipMi`/`giyerMi`/`eqDuzelt`, sunucuda `kar55.js` `kisisel` ve `server.js` (`kisiTemiz`, `pres`). Hak yalnız sahibin hesabında ve o karakter seçiliyken geçerli; ortak karaktere geçince sahip olunmayan parça standarda döner.
- Giysilerin oturtulması (`karakter_uretici/v61/oturt119.py`): beş destansı kıyafet Ahu, Aysun ve Kumru'nun iskeletine taşındı (`img/kostum/<ad>_<Kar>.bin`); sivil gövde Askeri, Ali, Esma, Ahu, Aysun ve Kumru'ya oturtuldu (`sivil_*.bin/.webp`, `sivil61.js`). Karakterin kendi başı, başörtüsü ve kaskı durur; eldivenler (kumaş ve desenli) sivil gövdede de görünür. Tripo kredisi harcanmadı.
- Gerçek sunucu, iki oyuncu (`testler/v61/giysi119.cjs`): Ali, Esma, Ahu, Aysun, Kumru ayrı ayrı 10/10. Katalogdaki her giysi açık, arkadaşı görür, sahip olmayanın gönderdiği sandık giysisi sunucuda standarda döner.
- Maçta Çanakkale üniforması ve Kum Kale/Ambar takım kıyafeti önceliklidir; destansı kıyafet kuşanılıyken birinci şahıs kolları da artık üniformada (`game.js` `vmArms`).
- Telefonda ölçüm: Test edilmedi.

## v60 – Silahla öne eğik gövde, %250 koşu hızı (2026-12-25)

- `salin.js` `dikGovde`: silahla en az öne eğim .40 (dur/yürü), .48 (koş), .55 rad (hızlı koşu). Ölçüm: 22,9° / 27,5° / 31,4°.
- `game.js` `hizOlc`: çubuğun boyu artık ekranın üst kenarına kadar; `HZ_EN` 2,5. Olağan yer yine %100.
- Hızlı koşuda bir karedeki yol en çok .25 m'lik adımlara bölünür, her adımda çarpışma çözülür. 15 cm duvar, saniyede 10–60 kare: geçilmedi (`testler/v60/duvar114.cjs`).
- `mac.js` `durumAl`: yayanın hız sınırı 9 → 16 m/sn (en yüksek koşu 5,6 × 2,5 = 14). Yan etkisi: değiştirilmiş bir istemci de bu hıza kadar fark edilmez.
- Gerçek maç, gerçek dokunuş (`hiz114.cjs`, 896×414 ve 806×360): hızlı koşu 5,2 → 13,0 m/sn, sunucuyla sapma .03 m.
- Telefonda ölçüm: Test edilmedi.
- 59.0-2 (ayrı gelen kayıt: Ahu, Aysun ve hesaba bağlı seçim) üstüne birleştirildi; çakışma çıkmadı. Eğilme Ahu ve Aysun'da da ölçüldü: 22,9° / 27,5° / 31,5°. `sunucu/testler/karakter59.cjs` geçti.
- Ahu ve Aysun modelleri ötekilerden ağır (yaklaşık 90 bin üçgen, 5,2 MB); telefondaki etkisi test edilmedi.
- Kişisel karakterler gerçek sunucu ve iki oyuncuyla denendi (`testler/v60/sahip115.cjs`): Ali, Esma, Ahu, Aysun ayrı ayrı 8/8; yalnız sahibi görür ve seçer, sahte seçim askere döner, arkadaşı sahibini o karakterle görür. Sahip ID'leri depoda tutulmaz.
- Merdiven, %250 hız: siper 112/112, karargâhta düşme yok. Karargâhın dar dönüşlerinde deneme oyuncusu bu hızda bazı yolları tamamlayamadı (%100 hızda tamamladı).

## v59 – Karakterler, düşman kıyafeti, bayrak, koşu hızı (2026-12-25)

- Ali (`Ali`, eski kimlik `Erkek`), Esma (`Askim`), kız (`Elif`, adı Kobra) geri geldi; her birinin 1915 üniforması `asker59_*.bin` (üretici: `karakter_uretici/v59`). Sunucu eşlemesi `kar55.js`.
- `salin.js`: silahla en az öne eğim .22/.32/.40 rad, silahsız koşuda dar kol yönleri. Gerçek maçta kendinde ve arkadaş ekranında ölçüldü (kos109: 11/11).
- `uniforma55.js`: düşman üniforması aynı ağ ve dokudan gölgelendiricide boyanır (`DUS_GLSL`), miğfer kodla üretilir; kimin düşman olduğu `mac.js` `dusmanMi`. Bulunan eski hata: kendi karakterinin sıra numarası yerine maç numarası kullanılıyordu, bu yüzden kendi rolü ve kaskı da uygulanmıyordu; düzeldi.
- `boy59.js`: maçta kök ölçeği 1,14; isabet kapsülleri (`isabet.js`) ölçekle büyür. Baş (15 ve 40 m) ve gövde isabeti gerçek sunucuda doğrulandı.
- Bayrak: `server.js` 'bayrak' iletisi, `ulke.js` bilinen kod listesi; girişteki ülke yalnız bayrak boşsa yazılır.
- HIZ çubuğu: `game.js` `HZC`, `hizOlc`; hızlı koşu eşiği artık sabit (`hizEsik`). Gerçek dokunuşla ölçüm: hızlı koşu 5,2 → en üstte 6,4 m/sn; sunucuyla sapma 0,03 m.
- Telefonda ölçüm: Test edilmedi.

## v58 – Zafer töreni her maçta, joystick çevresi, asker temposu, renk stili (2026-12-25)

- `zafer55.js`: tören süreyle, tuşla ya da dokunmayla bitmez; sonuç arka planda yazılır, bayrak ve kamera "LOBİYE DÖN"e kadar kalır (`perde`). Yer seçimi düz, kuru ve üstü açık yeri arar; kamera yayı engelleri ışınla ölçer (`yay`). Dar yerde direk boyu kamera uzaklığına göre kısalır (`boy`, 4-7,1 m).
- `game.js` joystick: bakış alanı joystick'in soluna ve altına uzanmıyordu, oradaki dokunuş çizim yüzeyine düşüp kayboluyordu (dairenin hemen dışında ölçülen 613 noktanın 176'sı). Artık bu köşe de joystick'i tutar (`joyBolge`).
- Hızlar (`HIZ`, m/sn): yürüyüş 1,1-1,7; koşu 3,8; ateşte 3,2; hızlı koşu 5,2 (silahsız 4,1 ve 5,6). Çubuğun ilk yarısı yürüyüştür. `savas55.js` hızlı koşu klibi eşiği 4,7. Sunucudaki üst sınır eski uygulamalar için değişmedi.
- Renk stili seçimi geri geldi (`gece.js` `STIL_NO`, 5 stil + Renkli'nin büyük harita hâli). Eski varsayılan Klasik kayıtları Renkli olur, elle seçilmiş ötekiler korunur (`stilG`).
- Takımla başlatma: lider hazır olmayan arkadaşa rağmen onaylayınca istek sunucuya onaylı gider (`game.js` `MC.zorla`); reddedilen istekte boşta kalan söz de susturuldu (`mac.js`).

## v57.1 – En altta kalan çözünürlüğün net görüntüyü denemesi (2026-12-25)
- `kalite.js` `ustDene`: en alt basamakta hız hedefin %82-95'i arasındayken 6 sn ölçer, bir üst basamağı 6 sn dener; ortalama en çok %6 düşerse kalır, yoksa döner (60 sn'den başlayıp 480 sn'ye uzayan ara). Yalnız bu dosya değişti.

## v57 – Yavaş telefonlarda akıcılık (2026-12-25)

- Kaynak: canlı sunucuya gelen gerçek ölçüm (Android, PowerVR ekran kartı, Kum Kale, Akıcı, hedef 30): 8,7–20 kare. Kare işi 41–89 ms, ekran kartının kareyi bitirmesi 73–142 ms, çözünürlük oranı hiç kısılmamış (1).
- Neden: `kalite.js` kare işi uzunsa sınırı işlemci sayıp çözünürlüğü denemiyordu. Ekran kartı yetişemediğinde tarayıcının bekletmesi de kare işine yazılıyor olabilir; bu telefonda bölüm bölüm ölçülmedi, bu yüzden tahmin yerine deneme kondu.
- 56, Akıcı düzeyin çözünürlüğünü 1'den 1,3'e çıkarıp en düşük sınırı 0,75'ten 1'e yükseltmişti; bu telefonu daha da yavaşlatacaktı.
- `kalite.js`: işlemci sınırı görünen ve hedefin %72'sinin altında kalan telefonda 3 saniyelik deneme (`dnm`); kazanç en az %12 ise sınır ekran kartıdır (`kartli`). Tutmazsa sonraki deneme 120 sn sonra, her seferinde iki kat geç. Yeni son basamak `derin` (Akıcı 0,75, Dengeli 0,85); eşit 30 kareye inildiğinde kullanılmaz.
- `game.js`: sokak lambası ışıkları yalnız karanlıkta sahnede. Ölçüme eklenenler: `bsm`, `krt`, `tuv` (harita ve pusula), `krk` (karakterler); `sunucu/olcum.js` bunları kabul eder.

v66 (2026-12-26): istek (127): yüklenen Mixamo "Rifle Run" kaydı yalnız Ali'nin silahlı koşusunda. `klip66.js` (üreticisi Unity/Tools/Animasyon/ali66/uret66.py: bağlanma duruşu farkıyla aktarma + ayak kilidi), `anim62.js` kayıt seçimi, `donuk65.js` koşu sırasında donukluğu kaldırıp giriş/çıkışı karıştırır. Laboratuvar: ayak kayması 0 cm/kare, el sapması 0,1 mm, dokuz silah. Gerçek sunucuda iki oyuncu: 27/27. Ham FBX depoda yok. Telefonda denenmedi; Unity'ye eklenmedi.

v67 (2026-12-26): istek (128): yüklenen Mixamo "Running" kaydı Ali'nin varsayılan koşusu, silahlı ve silahsız. `klip66.js` yeniden üretildi (Unity/Tools/Animasyon/ali67/uret67.py: döngüsel eğriyle ara kare, ayak kilidi, parmaklar), `anim62.js` `serbest62` (kolların kayıttan geldiği durum), `kavrama.js` (silah sağ eli izler, uzun namlu yerden uzak tutulur), `salin.js` (kol salınımı ve silahlı eğim katmanı kapalı), `donuk65.js` (silahsız koşu da canlı). Ham FBX depoda yok. Telefonda denenmedi; Unity'ye eklenmedi. Denemeler: `testler/v67`.

## Karayel Adası (sürüm 91.0-1, 2026-12-26)
- 4 × 4 km, 100 kişi, yaklaşık 27 dakika. Üretici: `Gelistirme/WebOyun/harita_uretici/ada/` (`plan89.mjs` yerleşim, `pisir89.mjs` çıktı). Çizim `ada89.js`, camlar `cam89.js`, eşitleme `testler/v89/esitle89.sh`.
- 319 ev ayrı ayrı durur, hepsine kapıdan ve pencereden girilir. Geniş ev ölçüleri `OLC[1]` takımıdır (`evler.js`, `kapiveri50.js`, `camveri89.js` içinde aynı satır); eski haritalar `OLC[0]` ile değişmeden kalır.
- Cephe, çatı, iç duvar, döşeme, kapı ve mobilya yüzeyleri gerçek fotoğraf taramasıdır (Poly Haven, ambientCG).
- Test edildi: 100 kişilik tekli, ikili ve manga maçı (sanal saat), gerçek sunucuda iki tarayıcı (kapı ve cam eşitliği). Gerçek telefonda ölçüm yapılmadı. Tripo kullanılmadı (bu ortamda anahtar ve erişim yok).

## Ali – Aşama 11–16 (2026-12-27, sürüm 113.0-1 → 117.0-1)

| Aşama | Durum |
|---|---|
| 11 Gövde katmanları, el ve ayak IK | Yapıldı (113.0-1, 114.0-1) |
| 12 Nişan, dürbün, eğilme | Yapıldı, test edildi (115.0-1) |
| 13 Ateş, geri tepme, şarjör, silah değiştirme | Yapıldı, test edildi (115.0-1) |
| 14 Vurulma, yaralanma, kaldırma, bomba, ölüm, doğma | Yapıldı, test edildi (115.0-1, 116.0-1) |
| 15 Çok oyunculu eşitleme, sunucu denetimi | Yapıldı; iki tarayıcı + gerçek sunucu, 100 ms gecikme + 60 ms oynama + %5 kayba kadar (116.0-1) |
| 16 Performans, telefon | Yapıldı (117.0-1). Gerçek telefonda FPS, ısınma ve pil ÖLÇÜLMEDİ |

Ölçümler: `Gelistirme/WebOyun/testler/v115`. Kalabalık sahnede çizim çağrısı duruşta 357 → 305, koşuda 328 → 299. Sunucu: 100 gerçek oyuncu 80 m içinde tek çekirdeğin %5,7'si, 4 maç / 400 oyuncu %20,8'i (ağ kartı ve şifreleme hariç, geliştirme makinesinde).
Bilinen sınırlar: şarjör, bomba, kaldırma ve vurulma hareketleri kayıt değil hesaptır. Sunucu, 2 saniye duran oyuncunun tek pakette en çok ~20 m ilerlemesini ağ gecikmesi payı olarak kabul eder. Bıçak, yumruk ve ilaç kullanma Ali'de hâlâ hareketsizdir.

v118.0-1 (2026-12-27): ADA'da havada duran kütükler yere indi; ağaca/taşa çarpan araç az can kaybeder; araçlar büyüdü, sürücü ve yolcu araçta görünür; Mavi Hiper kalktı, Toros'a binince bütün binek desenleri ve üstü açıklar seçilir, desen efektsiz değişir; Çanakkale'de karargâhtaki jet kalktı, 2 bomba + 2 taramalı tank; silah eldeyken tırmanma. Ayarlar: Genel iki sütunlu yeni sayfa (`genel118.js`: atış modu, eğilme/dürbün modu, duvar engeli, yan nişangâh, kamera uzaklığı – araçta da geçerli), Grafikler › Ses alt sekmesi (kutular, ses kalitesi), Kontroller doğrudan düğme düzenleyiciyi açar (yedek + paylaşım kodu, `kod118.js`), Jiroskop Hassasiyet'in, Dil Hesap'ın içinde; Paketler, Mikrofon, Klavye bölümleri kalktı. Performans: ADA araçlarının hesabı ve uzak kaya üçgenleri yarıya indi, ilk kullanım donmaları yükleme ekranına alındı. Testler: `testler/v118`. Gerçek telefonda FPS/ısı ÖLÇÜLMEDİ.

v119.0-1 (2026-12-27): Ayarlar › Grafikler sayfasında FPS, Grafik ve Stil başlıkları kalktı; düğmeler aynı.

v120.0-1 (2026-12-27): Ayarlar › Grafikler › Ses: Silah, Araç, Ayak ve Hareket, Çevre seslerine de aç/kapat kutusu eklendi.

v121.0-1 (2026-12-28): Karakter boyu 1,80 m (`boy59.js`), Ali çömelik ~1,21 m, yarıçap 0,30; araç ölçeği aynı oranda (`ARAC_BOY`, `sunucu/mac.js`), 3. şahıs kamera 2,85→3,6 m. Yükleme, giriş ve maça giriş ekranları çubuksuz, yazısız ve karaktersiz (`web/img/acilis.jpg`, `yuk_*.jpg`); yazı yalnız hatada ve sırada. İzleme ekranı (`izle121.js`), kare oyuncu kartı, izlenen oyuncunun harita numarası. Mesaj penceresi üç sekmeli, beni izleyen arkadaşlar (`sunucu/izleyen121.js`). Lobiye dönüşte takılma giderildi (`lobiyeGec`). Envanterde araç desenleri. Sırttaki iki uzun silah ayrı omuzda (Ali'de yan dağıtılmıyordu). Emoji düğmesi gülen yüz; lobide Global'in sağında. Ayarlardan lisans yazısı (metin `web/LISANSLAR.md`), kenar omuz ve yan nişangâh düğmeleri kalktı.

v122.0-1 (2026-12-28): Oyun içi mesaj penceresinde yalnız o maçta gelen takım ve özel mesajlar görünür; özel yazışmanın tamamı lobide kalır. Karakter boyu 1,80→1,90 m, araç ölçeği aynı oranda. Lobideki mesaj penceresi daraldı: solda alt alta Global ve Mesaj, kişiler resim ve adla liste, dokununca yazışma; Geçmiş ve İstek kalktı (istekler arkadaş sayfasının zilinde, son oynananlar En Son'da).

v123.0-1 (2026-12-28): Ayarlardan FPS testi, grafikleri sıfırlama ve ses deneme butonları kaldırıldı. Arkadaş ve mesaj paneli boş alana dokununca kapanır. Arkadaş panelinde de sekmeler (Arkadaşlar, En Son, Klan) solda alt alta, panel mesajlar kadar dar; rütbe etiketi durum satırında. Lobinin sol altından grafik adı, ms ve tarih/saat kaldırıldı (ms maçta duruyor).

v124.0-1 (2026-12-28): Bağlantı/pil göstergesi lobide açılan panel ve sayfaların altında kalır; açılışta ve maça girerken görünmez, yükleme tamamen bitince gelir. Vitrinine üç araç koymamış oyuncuda profil sayfasının yarım açılması düzeltildi (kaldırılan 'spor' sınıfı). Lobide açık kalan hareket çarkı maça taşınmaz.

v125.0-1 (2026-12-28): Arkadaş silinince kişi artık "istek gönderdi" gibi görünmez ve bildirim çıkmaz; silinenin listesinden de sessizce düşer (o an kapalıysa açınca). Kart ve durum bilgisine sl (sildiklerim) ve is (gönderdiğim istekler) eklendi; sonradan gönderilen gerçek istek görünür.

v145.0-1: Araçlar. Dört teker ayrı basar, gövdenin altı toprağa/taşa değmez, ~0,7 m'den alçak taşların üstünden geçer. Tepeden uçar, sert çarpma ve yakın patlamada takla atar, ters kalınca düzelir (takla145.js, 'tkl' iletisi). yol_ses/turbo hışırtısı kaldırıldı; motor sesleri devir devir gerçek CC0 kayıt (motorses.js). Test: testler/v145/arac145.cjs. Gerçek telefonda denenmedi; iki oyunculu takla görüntüsü denenmedi.
v143.0-1 (2026-12-28): 138.0-1 ile geri gelen “Allah Allah” sesi ve yazısı oyun sahibinin isteğiyle yeniden kaldırıldı (haykir126.js, hk_allah.mp3 silindi); bir daha eklenmez. Öteki asker sözleri aynı. Test: testler/v138/ses138.cjs a.

v142.0-1 (2026-12-28): Çanakkale'de dikenli telin, tel rulosunun, demir X ve yuvarlak demir engelin üstünden zıplama düğmesiyle atlanır (siper52.js engelTir; buyuk.js siperTirman). Dururken ve koşarken çalışır, sıralı teller tek atlayışta aşılır, demir X'te gövde kolların birleştiği çataldan geçer, ardı kapalıysa geçiş başlamaz. Düğmesiz yürüyen yine durur, botlar ve tankın tel ezmesi değişmedi. Test: testler/v142/teltirman142.cjs.

v137.0-1 (2026-12-28): Çanakkale donma ve kasma: kaya ağlarında köşeler paylaşılır ve blok dörde bölünür (en büyük tek karelik yükleme 9 MB → yaklaşık 2 MB), mini harita ayrıntısı 16 kareye bölünerek çizilir, yakın zemin öteki katı nesnelerden sonra çizilir, telefonda bulanıklık kısa ve seyrek (kare hızı düşükken yalnız kenar kararır). “Vuruldum, çok kan akıyor” ve “Allah Allah” sesleri ve yazıları kaldırıldı; “Dayanın” kaldı. Ölçüm (yazılım çizicisi, aynı bakış): 547 → 441 ms ve 378 → 340 ms. Gerçek telefonda denenmedi.

v136.0-1 (2026-12-28; 135.0-1 ile birleşik): Jiroskop: ayakta, çömelik ve yürürken, 1. ve 3. şahısta kamera ile karakter telefonla aynı açıda döner. Oyun takılınca kaybolan ölçümler gerçek süreyle tamamlanır (kamera telefondan geri kalmaz); telefon yatayken ekran açısını 0 bildiren uygulama pencerelerinde yön yerçekiminden bulunur. Ayarda “Her zaman açık” açıklaması. Testler: testler/v135. Gerçek telefonda denenmedi.

v134.0-1 (2026-12-28; 133.0-1 ile birleşik): Çanakkale soluk bej toprağa, tozlu havaya, ufuktaki ağaç, minare ve duman siluetlerine kavuştu; kar kalktı, ot kurudu. 30 kerpiç burç, 121 yerde ikişer at arabası, 29 kırık araba eklendi (ekle133.mjs; eski yapıların yeri aynı, burç altına gelen 25 çukur kalktı). Vurulan ya da bayılan “Vuruldum, çok kan akıyor” der, cepheden 24–38 sn'de bir “Allah Allah” gelir (gerçek insan kayıtlarından). Vurulunca ve 22 m içinde bomba düşünce görüntü kısa süre bulanıklaşır (bulanik133.js). Telefon belleği: Çanakkale 690 → ~640 MB, ada 604 → ~585 MB (45 sn gezinti, ölçüm: kanca133.js); maç ortasında kapanırsa kendiliğinden maça döner (10 dakikada en çok 2 kez, sonra sorar).

v132.0-1 (2026-12-28; 126–131 ile birleşik): Çanakkale yeniden kuruldu. Gerçek kum ve çakıl zemin, ayak izleri, bol ot; 40 kale, 84 kışla, 90 kule, 190 yıkık duvar (içine girilir), 680 kum torbalı çukur, 180 kayalık, 64 top. Kim seçilirse seçilsin herkes 1915 üniformasıyla görünür. Siperlerden sürekli bomba atılır, düştüğü yer yanar (hasar 60, yarıçap 6 m; gerçek oyuncuya en az 15 m uzağa nişan alınır). Hücum, dayanma ve yaralı nidaları gerçek insan sesi + yazı. Çanakkale türküsü sözsüz ve kısık çalar. Başarım: ekran dışındaki asker çizilmez, telefonda ayrıntı uzaklığı kısaltıldı; ölçülen 12 bakışta üçgen sayısı eski sürüme yakın, kale içinde %20-30 az.

v144.0-1 (2026-12-28; 143.0-1 ile birleşik): Telefon ısınması ve kasma. Çanakkale'de ekran kartı süresinin %78'i toprak gölgelendiricisiydi: yavaş değişen bölüm maç başında bir kez hazır haritaya yazılır (zemin52.js pisir/HAZIR; siper kenarı dalda/KAZIK aynı haritayı kullanır), aynı çözünürlükte kare 565 → 222 ms (yazılım çizicisi). Payın bir bölümü netliğe: çözünürlük alt sınırı 0,8 → 1,0, üst 1,3 → 1,5 (netK). gl.getError 35-93 ms'lik dönemsel takılma yapıyordu, kaldırıldı. Telefonda kendiliğinden hedef 60; 90/120 elle seçilir (gv 48). Son maç yarı hızda bittiyse yenisi öyle başlar (TEMPO.hazirla). Gölgelendirici hatası oyunda gizlidir: zemin/siper gölgelendiricisi değişince testler/v142/golgehata142.cjs çalıştırılmalı. Gerçek telefonda ölçülmedi; canlı /saglik kaydına bakılacak.

v146.0-1 (2026-12-28): Çanakkale uçaksız ve beklemesiz. Takımlar rastgele bölgede yan yana doğar, ilk 60 sn ateşkes (geç açılan 45 sn korunur), süren maça ilk 4 dakikada katılınır, revirden yürüyerek dönülür. Uçak motoru, bomba/füze ıslığı, rüzgâr, kuş, gece ve uzak uğultu susturuldu; patlamalar durur. Karayel Adası değişmedi. Test: testler/v145.
148.0-1: RP Sezon 01 (Pembe Kraliçe) ana sürüme eklendi. Sezon, sunucuda `node yetki.js rp baslat` yazılana kadar kapalıdır.
147.0-1: Araçlar artık takla atmaz (145'teki takla kaldırıldı). Gövde öne/arkaya en çok 24°, yana 17° yatar; çarpma, düşme ve patlama devirmez. Sınama: testler/v147/devrilmez147.cjs, Çanakkale ve Karayel'de geçti. Gerçek telefonda denenmedi.

RP Sezon 01 (2026-12-29): `claude/rp-sezon1` dalında tamamlandı, 148.0-1 ile ana sürüme girdi. Sunucu, 100 seviye, görevler, 9 ana ödül, RP ekranı, sınamalar. Ayrıntı: Belgeler/RP_SEZON01.md

149.0-1: RP'deki sıradan desen, araba ve kıyafet ödüllerinin yerine toplam 600 UC kondu (premium 65 seviyede 540, ücretsiz 12 seviyede 60). Maçlar UC vermez (`sans.js` maç kazancı kaldırıldı). RP'de başka ödüle basınca araba hemen kalkar. Sınama: rp1/sunucu_rp 164/164, rp1/ekran_rp a, b, c, d, v149/macuc149. Gerçek telefonda denenmedi.

149.0-2: RP'ye üç sade eşya (22 `o.AKM.6`, 43 `e.kiz`, 82 `y.set.pembe`; kural `rp: 1`, elle gönderilemez, efektsizler `kademe.js` EFEKTSIZ / `desen.js` sadeMi). Rütbe sezonu bitişini RP'den alır (`rp.js` sezonBit → `rank.js` esitle), ikisi 03.00 TSİ'de döner, puanlar tam sıfırlanır. Sınama: rp1/sunucu_rp 176/176, v149/sezon149, rp1/ekran_rp a–e, rp1/mac_yeni, rp1/mac_rp, v149/macuc149. Gerçek telefonda denenmedi.

150.0-1: Buz Perisi kıyafeti (`kis*.py`, `kostum50.js` buzperisi: `etek`, `eld`, GLSL `ortu`), RP saçı kaldırıldı (`rp.js` goc hakkı çevirir), ücretsiz sırada 20/22/82. `basEl` önbelleğindeki eksik el bölgesi (eldivenin yüze boyanması) ve 1. şahısta dirseği aşan üçgenlerin atılması düzeltildi. Sınama: `testler/v150/mac150.cjs`.
Unity (2026-12-29, `unity-migration`): Derleme #3'ün hataları giderildi (Missing Script, eksik AudioSource, küp doku), Terörist ve Zombi kaldırıldı, derleme öncesi denetim (`SCDenetim.cs`, `kaynak_denetimi.py`) eklendi. C# 50/50 temiz. Unity Editor'de çalıştırılmadı; 4. derlemeyi kullanıcı başlatacak. Ayrıntı: Unity/Belgeler/GECIS_DURUMU.md

Unity (2026-12-29, `unity-migration`): Derleme #4'ün hatası (okunamayan efekt dokusu) ve sıradaki malzemesiz uçak sorunu giderildi, PNG yazımı tek yere (`SCDokuYazici`) toplandı. Unity Editor'de çalıştırılmadı; 5. derlemeyi kullanıcı başlatacak.

Unity (2026-12-29): Android derlemesi #5 başarılı (kullanıcı bildirdi). Telefonda denenmedi.

## 151.0-1 – takılma düzeltmeleri (29.12.2026)

Web oyununda maç içi takılmalar giderildi, yeni oyun özelliği eklenmedi. Unity'ye merkezî optimizasyon yöneticisi, harita profilleri ve geliştirici paneli eklendi; Editor'de ve telefonda denenmedi. Ayrıntı: `Belgeler/OPTIMIZASYON_RAPORU_151.md`, `Unity/Belgeler/PERFORMANS_UNITY.md`. IPA, kabuk değişmedikçe Mac beklemeden hazırlanır (`uygulama/kabuk/ipa_doldur.py`).

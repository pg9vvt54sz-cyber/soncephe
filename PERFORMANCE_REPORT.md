# SON CEPHE – Performans raporu, sürüm 55

**Sürüm 55 gerçek telefonda henüz denenmedi.** iPhone satırları sürüm 54.1'den; zemin süreleri bulut bilgisayarının yazılımsal çiziminden, yalnız birbirleriyle karşılaştırılabilir.

## 151.0-1 – takılma düzeltmeleri

Bütün tablolar ve koşullar: `Belgeler/OPTIMIZASYON_RAPORU_151.md`. Bulut bilgisayarında ölçüldü; telefonda Test edilmedi.

| 30 dakikalık oyun | 150.0-1 | 151.0-1 |
|---|---|---|
| Ortalama FPS | 36,3 | 37,2 |
| İşlemci işi, ms/kare | 7,94 | 7,18 |
| 16,7 ms'yi aşan kare | 500 | 241 |
| En uzun iş, ms | 130,6 | 60,0 |

## RP Sezon 01 – çizim yükü

Sayılan yük, yazılımsal çizimli test tarayıcısında; FPS ölçümü değildir. Gerçek telefon ve Unity Profiler: Test edilmedi.

| Uzaklık | RP seti tam giyimli: çizim çağrısı / üçgen | Sıradan oyuncu: çizim çağrısı / üçgen |
|---|---|---|
| 3 m | 12 / 64.700 | 21 / 21.700 |
| 12 m | 10 / 21.900 | 14 / 5.700 |
| 25 m | 6 / 3.100 | 6 / 1.500 |

Tam giyimli oyuncu daha az çağrıyla ama yakında yaklaşık üç kat üçgenle çizilir. 40 m için sonuç yok (oyuncu duvarın arkasında kaldı).

## Ultra HD neden 30 karede kalıyordu (sürüm 54.1, gerçek iPhone, hedef 60)

- 12 ölçümün 11'inde yaklaşık 30 kare/sn.
- Kare başına ekran kartı işi 27 ms (çözünürlük oranı 1,6), işlemci işi 4–10 ms. 60 kare için sınır 16,7 ms: darboğaz ekran kartı.

## Çanakkale'de zemin çizimi

| Nokta | Zemin, önce | Zemin, sonra | Bütün kare, önce | Bütün kare, sonra |
|---|---|---|---|---|
| Karargâh yanı | 248 ms | 162 ms | 320 ms | 235 ms |
| Güney meydan | 466 ms | 313 ms | 519 ms | 377 ms |
| Siper | 509 ms | 407 ms | 576 ms | 469 ms |
| Güney ucu | 488 ms | 449 ms | 550 ms | 519 ms |

Zemin süresi bu ölçümde noktaya göre %8–35 azaldı; bütün kare %6–27.

## Yapılanlar

- Zemin gölgelendiricisi aynı görüntüyü daha az doku okumasıyla çiziyor.
- Ultra HD seçili telefonda 60'a yetişilemezse çözünürlük oranı kendiliğinden 1,3'e kadar iner, yer açılınca geri çıkar. Kayıtlı grafik ve FPS ayarı değişmez.
- Lobideki "31 karede kaldı" sorusu kalktı.

iPhone'da Ultra HD'nin 60 kareyi tutup tutmadığı **test edilmedi**; güncellemeden sonra gelen ölçümden okunacak.

# SON CEPHE – Performans raporu, sürüm 54

**Sürüm 54 gerçek telefonda henüz denenmedi.** Aşağıdaki iPhone ölçümleri sürüm 53'ten, öteki sayılar bulut bilgisayarından.

## Telefon neden ısınıyordu (sürüm 53, gerçek iPhone, 24 Aralık)

| Maçın saniyesi | Kare/sn | Kare başına işlemci | Aynı küçük hesabın süresi | Isınma koruması |
|---|---|---|---|---|
| 46 (Yeşil Vadi) | 57,3 | 2,9 ms | 0,73 ms | 0 |
| 86 | 54,2 | 5,7 ms | 0,65 ms | 0 |
| 126 | 41,5 | 9,2 ms | 1,00 ms | 0 |
| 166 | 27,3 | 18,8 ms | 1,20 ms | 0 |
| 127 (Çanakkale) | 14,2 | 40,2 ms | 1,38 ms | 0 |

- Aynı hesabın süresi iki katına çıkıyor: telefon ısınıp işlemcisini yavaşlatıyor. Bulut bilgisayarında oyunun hesabı kare başına 2,8 ms; kare içinde ekran kartını bekleten bir çağrı yok.
- Koruma hep 0 kalmış. iPhone'da `performance.now()` 1 ms adımlı; 0,7 ms'lik hesap 0 ya da 1 görünüyor. Kod 0 gelen örnekleri atıyordu, geriye hep 1 kalıyordu.

## Yapılanlar

| Değişiklik | Önce | Sonra |
|---|---|---|
| Isınma tespiti, yukarıdaki gerçek değerlerle | hiç bulmuyor | Yeşil Vadi ve Çanakkale verisinde buluyor |
| Seçilen hıza yetişemeyen telefon | 20–45 arasında zıplar | eşit aralıklı yarı hız; ölçülen 30,2 kare/sn, sapma 2,9 ms |
| Lobi, sahne dururken | 60 kare/sn | 30 |
| Lobi, örten tam sayfa açıkken | 60 kare/sn | 4 |
| Karakter (52 kişi) | 334.192 üçgen | 139.724 üçgen |

Kayıtlı kare hızı ve grafik ayarı değişmez. 53.1-1'deki uyarlanabilir ayrıntı (uzak mesafe, gölge sıklığı, uzak animasyon) bunlarla birlikte çalışır. Sürüm 54 telefondan iki yeni bilgi yollar: oyun hesabının payı (`gun`) ve o anki tempo (`tem`). Isınmanın gerçek telefonda ne kadar azaldığı bu ölçümlerle görülecek.

# SON CEPHE – Performans raporu, sürüm 53

Yeni ölçümler ve istenen başlıkların tamamı: [Belgeler/OPTIMIZASYON_RAPORU_53.md](Belgeler/OPTIMIZASYON_RAPORU_53.md). Aşağısı eski sürümlerin raporudur.

# SON CEPHE – Performans raporu (sürüm 38)

**Gerçek telefonda FPS, sıcaklık, RAM ve pil ölçülmedi. Canlı VPS'e yük testi yapılmadı.** Bütün sayılar 4 çekirdekli, 16 GB bellekli bulut bilgisayarında alındı.

## Sürüm 38: telefondan gelen ölçümler ve konum iletimi

Gerçek iPhone'dan gelen 12 ölçüm (sürüm 37, 8v8 arena): 40–56 kare/sn, oyunun kendi hesabı kare başına 3,8–7,8 ms, MS 121–143. Oyunun hesabı 16,7 ms'lik kare süresinin çok altında; gecikme ekrana çizme aşamasında. Bu yüzden arayüz çizimi hafifletildi. **Sürüm 38'in telefondaki kare hızı henüz ölçülmedi.**

| Konumun gönderilip karşı oyuncuya yollanması (sunucu tarafı, bulut makinesi, arena) | Ortalama | En kötü %5 |
|---|---|---|
| Sürüm 37 | 82 ms | 118 ms |
| Sürüm 38 | 34 ms | 49 ms |

Bu süre telefon ile sunucu arasındaki hat süresini içermez. Hat süresi oyun kodundan bağımsızdır; artık `/saglik` yanıtında `hat` olarak ayrıca görünür.

## Sürüm 37: ağ gecikmesi ve 500 metre sınırı

Ana iş parçacığı bilerek meşgul edilerek ölçülen MS (aynı bilgisayarda çalışan sunucu, gerçek uzaklık yok): eski yöntem 91,5 ms, yeni yöntem 0,9 ms. Telefon ile sunucu arasındaki gerçek hat süresi değişmez.

| Harita, 20 bakışın ortalaması | Çizim çağrısı, önce → sonra | Üçgen, önce → sonra |
|---|---|---|
| Yıkık Şehir | 227 → 223 | 430.455 → 414.372 |
| Yeşil Vadi | 156 → 142 | 360.692 → 336.992 |

Kazanç küçük: yerde görüş zaten 503 ve 585 metreydi. Asıl fark uçakta ve paraşütte beklenir, orada ölçülmedi.

## Sürüm 36: ekran kartı yükü

Aynı kare yazılımla çizildi (844×390). Bu sayılar telefon FPS'i değildir, yalnız iki yöntemi karşılaştırır.

| Kare | Önce | Sonra | Görüntü farkı |
|---|---|---|---|
| Gündüz, şehir | 358 ms | 323 ms | %0,6 |
| Gece, gözlük açık | 320 ms | 334 ms | %0,3 |

Ölçümler başka testler çalışırken alındı, birkaç yüzdelik oynama olabilir. Gündüz kazanç var, gece yok. Kasmanın telefonda ne kadar azaldığı ölçülmedi; oyun artık maçtaki kare hızını kendi sunucusuna bildiriyor (`/saglik` içindeki `telefon`).

## Sunucu: 10 oyuncudan 2.000 oyuncuya

Sahte telefon bağlantıları gerçek oyuncu gibi yürür, ateş eder ve konum yollar; maçların boş yerleri botla dolar. İşlemci yüzdesi tek çekirdeğe göredir (%400 = makinenin tamamı).

| Bağlı oyuncu | Maç | Bot | İşlemci | Bellek | En uzun adım | Paket aralığı (%99) | Sunucu gidiş-dönüşü (%99) |
|---|---|---|---|---|---|---|---|
| 10 | 1 | 90 | %6,5 | 184 MB | 12 ms | 87 ms | 0,7 ms |
| 50 | 2 | 150 | %21 | 281 MB | 17 ms | 89 ms | 0,7 ms |
| 100 | 4 | 300 | %33 | 465 MB | – | – | – |
| 300 | 10 | 700 | %75 | 713 MB | 35 ms | 92 ms | 2,6 ms |
| 500 | 13 | 800 | %101 | 818 MB | 32 ms | 97 ms | 5,5 ms |
| 1.000 | 26 | 1.600 | %186 | 1.025 MB | 43 ms | 101 ms | 10,8 ms |
| 1.000 (yeni sürüm, şifreli bağlantı vekili arkasında) | 26 | 1.600 | %176 | 1.025 MB | 68 ms | 112 ms | 25,3 ms |
| 2.000 (eski sınırla: 1.600 maçta, 400 sırada) | 40 | 2.400 | %264 | 1.240 MB | 99 ms | 122 ms | 28,7 ms |
| 2.000 (yeni sınırla, hepsi maçta) | 53 | 3.350 | %314 | 1.399 MB | 173 ms | 204 ms | 90,7 ms |

- Hedef paket aralığı 80 ms. Hiçbir basamakta takılma ya da çökme olmadı.
- **1.000 oyuncu rahat, 2.000 oyuncu sınırda.** 2.000'de makine, sahte oyuncuların kendi yüküyle birlikte %96 doldu ve hareketler belirgin seyrekleşti. Bu ölçümden sonra koruma %88 yerine %80 işlemcide devreye girecek şekilde değiştirildi; 2.000 oyuncu yeni eşikle yeniden denenmedi.
- 250 oyuncu ayrıca denenmedi; 100 ile 300 arasında kalır.
- "Gidiş-dönüş" aynı makine içindedir, internet gecikmesi yoktur. Oyuncunun göreceği MS, kendi hattı ile sunucu arasındaki uzaklığa bağlıdır.
- Oyuncu başına yaklaşık 6 KB/sn. 1.000 oyuncu yaklaşık 48 Mbit/sn gönderim ister.
- Şifreli vekilin kendi işlemci payı ayrıca okunamadı. **Sesli konuşma yükü ölçülmedi.**

**Önceki sürümde sınır:** 4 çekirdekte en çok 12 maç açılıyordu; 1.000 oyuncunun bir kısmı sırada kalırdı. Yeni sınır 56 maç; işlemci %80'i geçince yeni maçlar sıraya alınır. 28 sınırı da denendi: 300 oyuncu elenip yeniden girdikçe az kişili maçlar birikiyor ve sınır, işlemcinin yalnız beşte biri kullanılırken doluyordu.

**Dayanıklılık:** 300 oyuncu, 60 dakika: 0 takılma, 0 kopma, 0 hata satırı, 2.294 yeniden giriş. En uzun adım 86 ms, ping %99'luk en çok 4,3 ms (aynı makine içinde), bellek 721 MB'den 1.297 MB'ye çıkıp son 20 dakikada sabit kaldı. Oyuncuların en az 293'ü hep maçtaydı. 3 ve 24 saatlik testler yapılmadı.

### Kötü mobil hat

Karşı oyuncunun ekrandaki hareketi, gecikme, dalgalanma ve kayıp paket benzetimiyle ölçüldü (2 dakikalık koşu, `Gelistirme/WebOyun/testler/v36/hat.mjs`). Gerçek telefon hattı değildir.

| Hat | Donuk kare, önce → sonra | En uzun donma | Ani sıçrama (7.125 karede) | Görüntü gecikmesi |
|---|---|---|---|---|
| Ev interneti | %0 → %0 | 0 → 0 ms | 0 → 0 | 134 → 134 ms |
| 4G | %0,66 → %0,01 | 128 → 16 ms | 7 → 0 | 187 → 207 ms |
| Zayıf 4G (kayıp %2) | %3,19 → %0,46 | 208 → 80 ms | 22 → 1 | 282 → 353 ms |
| Çok kötü (kayıp %5) | %9,81 → %3,23 | 320 → 176 ms | 65 → 18 | 513 → 553 ms |

Bedeli: kötü hatta karşı oyuncu 20–70 ms daha geç görünür. Çok kötü hatta takılma azaldı ama bitmedi.

**1.000 oyuncu için gereken:** bu ölçüme göre 4 çekirdek ve 8 GB oyun için yeter; sesli konuşma için pay kalması adına 6–8 çekirdek, 16 GB ve en az 200 Mbit/sn hat önerilir. Tek sunucu yetmezse ikinci bir maç sunucusu eklenebilir (BENIOKU.md, "Kalabalık").

## Oyun: aynı sahnede önce ve sonra

Gerçek sunucu maçı, etrafta 10–140 metrede 40 kişi. Yalnız oyunun işlemci işi ölçüldü; ekran kartının işi dahil değil.

| | Şehir önce | Şehir sonra | Vadi önce | Vadi sonra |
|---|---|---|---|---|
| Kare başına iş, ortalama | 9,62 ms | 8,13 ms | 6,46 ms | 5,78 ms |
| En yavaş %5 | 14,1 ms | 10,5 ms | 8,1 ms | 7,1 ms |
| Kare başına ayrılan bellek | 501 KB | 312 KB | 558 KB | 330 KB |
| Çizim çağrısı | 461 | 439 | 284 | 274 |

Bunlar tek koşunun sonuçlarıdır. Görüntü kalitesi değişmedi.

Kapatılan gereksiz işler:

- Gölge çiziminde malzeme karede yaklaşık 30 kez yeniden seçiliyordu; artık seçilmiyor.
- Ekranda 60 pikselden küçük görünen karakterlerde 40 parmak kemiği ayrıca hesaplanmıyor. Yakındakiler aynı.
- Gündüz sokak lambaları her karede uzaklığa göre sıralanıyordu; artık yalnız gece ve sıralamasız.
- Mermi yolu hesabı her engelde geçici diziler açmıyor.
- Birinci şahıs dürbünü ile dünyadaki dürbün aynı malzeme için çekişmiyor.

### Grafik düzeyleri

Bu makinede ekran kartı yok, çizim yazılımla yapılıyor. Süreler telefon FPS'i değildir. 1x ekranda ölçüldü, bu yüzden Akıcı ve üstü aynı çözünürlükte çizildi.

| Düzey | Piksel oranı sınırı | Gölge | Zengin ışık | Şehir (ms / çizim çağrısı) |
|---|---|---|---|---|
| Ultra Akıcı | 0,8 | yok | – | 277 / 292 |
| Akıcı | 1 | 512 | – | 473 / 396 |
| Dengeli | 1,3 | 1024 | – | 465 / 304 |
| HD | 1,6 | 2048 | – | 424 / 298 |
| HDR | 2 | 2048 | var | 433 / 298 |
| Ultra HD | 3 | 2048 | var | 463 / 298 |

3x telefon ekranında (844×390) düzeylerin gerçek çizim boyu: 675×312, 844×390, 1097×507, 1350×624, 1688×780, 2532×1170.

HDR ekranın kendi HDR kipi değildir; ışık ve renk işlemesidir. 30, 45 ve 60 FPS sınırları çalışıyor. 90 ve 120 yalnız ekran destekliyorsa açılır; burada görülemedi.

### Bellek

- Arka arkaya 10 maçta kod belleği 21,7 MB'tan 23,4 MB'a çıktı, doku sayısı 65'te sabit kaldı (sürüm 34 ölçümü, tekrarlanmadı).

## Boyut

| Dosya | Boyut |
|---|---|
| APK | 114 MB |
| IPA (imzasız) | 110 MB |
| Oyun dosyaları (uygulamanın içinde) | 113 MB |

EXE GitHub Actions'ta derlenir; boyutu derleme sayfasında görünür.

- Bütün harita, karakter, araç, silah, desen ve ses dosyaları uygulamanın içinde. İlk açılışta kaynak indirilmez.
- Güncellemede yalnız değişen dosyalar iner.

## Ölçülmeyenler

- Telefonda 60 dakikalık kesintisiz oyun.
- Sunucuda 3 ve 24 saatlik dayanıklılık.
- Gerçek mobil hatta oyun (yalnız benzetim yapıldı).
- Telefonda RAM, GPU belleği, sıcaklık ve pil.

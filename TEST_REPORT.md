# SON CEPHE – Test raporu

Bütün testler otomatik ve bulut bilgisayarında yapıldı. Tarayıcı testlerinde Chromium kullanıldı, çok oyunculu testlerde oyunun kendi sunucusu çalıştırıldı.

## 151.0-1 – takılma düzeltmeleri

| Sınama | Sonuç |
|---|---|
| Aynı oturumda haritadan haritaya (`v151/sira151`, 9 giriş, her harita en az iki kez) | 9 giriş, 4,9 dakika, 0 hata |
| Çanakkale'ye ikinci giriş ve bombalı saldırı (`v151/tekrar151`) | yarıda kalan kare 0 |
| Havan ve obüs (`v151/havan151`) | 7/7, eski sürümle aynı |
| Kutu, zemin, itme, ışın (`v151/kutu151`) | eski sürümle 0 fark |
| Gölge (`v151/golge_ayni`) | görüntü bayt bayt aynı |
| RP seti gerçek maçta (`rp1/mac_rp`) | 8/8 |
| Sunucu RP kuralları (`rp1/sunucu_rp`) | 184/184 |
| Gölgelendirici, dört harita | bozuk 0 |
| Yüz, bellek, tel tırmanma, araç devrilme, sezon, dondurma (`v131` `v142` `v147` `v149` `v133`) | Geçti (tank ve havan düzeltmesinden önceki kodla) |
| `v138/ucak141` | 4/1; aynı madde 150.0-1'de de kalıyor (sınama eski: Çanakkale 145'ten beri yerde başlıyor) |

Gerçek telefon: Test edilmedi.

## 149.0-2 – üç yeni RP eşyası ve birlikte sıfırlanan sezonlar

`rp1/sunucu_rp` 176/176. `rp1/ekran_rp` c ve e (896×414): üç eşyanın 3B önizlemesi, AL, KULLAN, takma ve hesaba yazılma. `rp1/mac_yeni` (iki oyuncu, gerçek sunucu): sahibinde görünür, öteki ekranda pembe takım görünür, hakkı olmayanınkini sunucu siler, AKM ateş eder, efekt yok. `v149/sezon149` (saat ileri alınarak): RP başlayınca rütbe sezonunun bitişi eşitlenir, 03.00'te ikisi birlikte döner, puanlar sıfırlanır, geçmiş sezon saklanır, sonraki sezon da 03.00'te biter. `rp1/ekran_rp` a, b, d, `rp1/mac_rp`, `v149/macuc149` yeniden geçti. Gerçek telefonda ve canlı sunucuda test edilmedi.

## 149.0-1 – RP'de UC ödülleri (toplam 600)

`rp1/sunucu_rp` 164/164: 660 UC'ye RP alan hesap 100. seviyede toplam 600 UC almış olur, premium açılmadan premium UC verilmez, aynı seviye ikinci kez ödenmez, "tümünü al" ve sezon sonu teslimi doğru toplamı bir kez ekler. `rp1/ekran_rp` a, b, c (896×414): kutular, önizleme, toplu alma penceresi ve sayfadaki bakiye. `rp1/ekran_rp` d (normal ve düşük grafik): ödüle ya da bölüme basınca araba aynı anda kalkar, kapatınca geri gelir. `v149/macuc149`: kazanılan, kaybedilen ve Kum Kale maçı bakiyeyi değiştirmez; istatistik, deneyim ve RP görevleri işler. Gerçek telefonda denenmedi.

## 148.0-1 – 147'den geçiş

`v148/yukselt148`: 147 sunucusunda açılan hesap 148'de aynı giysi, silah ve UC ile, yeniden giriş istemeden açılıyor. Sezon başlatılmadan RP kapalı. `rp baslat hemen` çalışan sunucuda işliyor ve açık oyunda kendiliğinden görünüyor; sunucu yeniden başlayınca sezon sürüyor. `sunucu_rp` 150 geçti. APK ve IPA içindeki 1.227 dosya kaynakla aynı. Gerçek telefon: test edilmedi.

## RP Sezon 01 – Pembe Kraliçe (148.0-1)

| Sınama (`testler/rp1`) | Ne denendi | Sonuç |
|---|---|---|
| `sunucu_rp` | Satın alma, yetersiz UC, aynı anda iki istek, görev, puan, seviye, geç alım, ödül, sezon sonu, sahte istekler | 150/150 |
| `ekran_rp` | RP ekranı, satın alma, ödül alma, kutlama, sezon bitişi; 896×414 ve 640×320 | Geçti |
| `lobi_rp` | Envanterde giy, çıkar, varsayılana dön; seçim kalıcı; başkaları lobide görür | Geçti |
| `mac_rp` | Bütün set gerçek maçta, iki oyuncunun ekranında | Geçti |
| `mac_gorev` | Görevler gerçek maçta ilerler | Geçti |
| `mac_m416` | Kelebekler, namlu, eleme bildirimi, şarjör efekti; şarjör süresi eskisiyle aynı (2,3 sn) | Geçti |
| `mac_incele` | Silah inceleme hareketi iki ekranda ve 1. şahısta | Geçti |
| `mac_dans` | Kelebek Dansı lobide ve maçta; hakkı olmayan yapamaz | Geçti (iki parça hâlinde koşuldu) |
| `mac_araba` | Cabrio: binme, sürüş, direksiyon, fren, 1. şahıs, enkaz; hız ötekilerle aynı | Geçti |
| `mac_yolcu` | Cabrioda yolcu; pembe paraşütle iniş, öteki oyuncunun gözünden | Geçti |
| `mac_sus` | Avatar, çerçeve, arka plan, ünvan, emoji | Geçti |
| `mac_yuk` | Çizim yükü ve RP ekranının bellek iadesi | Geçti |

Eski sistemler: Karayel, Çanakkale ve Ambar genel denemesi, iki oyunculu araç, genel ayarlar, ses, düzen kodları, araçta oturuş, araçların devrilmemesi, tırmanma ve eski kostümler geçti.
`v118/desen118` 7 adımda, `v51/efekt_ayri` 6 adımda kalıyor; ikisi de RP öncesi sürümde (147.0-1) aynı adımlarda kalıyor.

Gerçek telefonda test edilmedi.

## Sürüm 58

| Test | Sonuç |
|---|---|
| Zafer töreni, gerçek maçlar (`v58/zafer58.cjs`): Çanakkale 1. ve 3. şahıs, Kum Kale, Ambar | 15/15, 14/14, 27/27 |
| Joystick, hız ve renk stili, gerçek dokunuşla gerçek maç (`v58/joyhiz.cjs`), 896×414 | 14/14; daire ve çevresinde 48 noktanın hepsinde tutuyor |
| Aynı test 806×360 (stil adımları olmadan) | 8/8 |
| Kayıtlı eski renk stilinin taşınması (`v58/stilgec.cjs`) | 5/5 |
| Takım başlatma, uçak, süzülme ve iniş, iki oyuncu (`v50/ucak_ag49.cjs`) | 19/19. Önce kalıyordu: lider onaylasa da sunucu "hazır değil" diye geri çeviriyordu; düzeltildi |
| Genel testler | Ambar 27/27, araç 9/9, Çanakkale maçı 27/27, dokunma 12/12, düğme düzeni 24/24, hareket 16/16, koşu 12/12, nişan 4/4, çark 8/8 |
| APK ve IPA içeriği depoyla | 948 dosya aynı; yalnız beklenen iki ayar dosyası farklı. Paketlenmiş uygulamanın açılışı 11/11 |

Gerçek telefonda test edilmedi.

## Sürüm 57.1

| Test | Sonuç |
|---|---|
| Telefon benzetimi (`v58/kart57.mjs`) | 11/11; 57.0'ın kodu "net görüntüye dönme" adımında kalıyor |
| Gerçek maçta basamak dönüşü, çizicinin gerçek çözünürlüğü (`v58/ust571.cjs`; kare süreleri verilir) | 5/5 |
| Isınma kuralı, eşit tempo | 6/6, 7/7 |
| Dokunma, araç, Ambar | 12/12, 9/9, 27/27 |
| Çanakkale iki oyunculu maç (D_mac) | 27/27 |
| APK ve IPA içeriği depoyla | 944 dosya aynı, paketler sağlam |

Gerçek telefon, 57.0 (iPhone, Çanakkale, Akıcı 60, 12 ölçüm): 48-58 kare, oran 0,75; önceki sürümde (55) 30-43 kare. 57.1'in kendisi gerçek telefonda test edilmedi. Android (PowerVR) için 57 ölçümü henüz yok.

## Sürüm 57

| Test | Sonuç |
|---|---|
| Yavaş telefon benzetimi (`v58/kart57.mjs`) | 8/8; aynı testte 56'nın kodu 4/8 (PowerVR benzeri telefonda 8,6 kareye karşı 20) |
| Çok yavaş çizimli gerçek maç, Kum Kale (`v58/yavas57.cjs`) | 56: çözünürlük 1'de kalıyor, 36. saniyede 4,6 kare. 57: 0,75'e iniyor, 6,6 kare (yazılımsal çizim; oran anlamlı, mutlak değer değil) |
| Isınma kuralı, eşit tempo | 6/6, 7/7 |
| Sunucunun yeni ölçüm alanları | geçti |
| Arena ve Ambar maç sonu | 21/21 |
| Çanakkale iki oyunculu maç (D_mac) | 27/27 (kuyrukta 200 sn sınırına takıldı, 23/0; tek başına yeniden koşuldu) |
| Ambar, araç, çark, dokunma, elle ateş, hareket, koşu, nişan, uçak ağı | 27/27, 9/9, 8/8, 12/12, 24/24, 16/16, 12/12, 4/4, 19/19 |
| Paketlenmiş uygulamanın açılışı; APK ve IPA içeriği | 11/11; 944 dosya birebir aynı |

Test edilmedi: gerçek telefon. Düzeltmenin ölçümün geldiği Android'deki ve iPhone'daki etkisi ancak 57 kurulunca görülecek. Bu sürümde 56'nın sunucu testleri yinelenmedi; sunucuda yalnız ölçüm alanları değişti.

## Sürüm 56

Aksi yazmıyorsa gerçek oyun sunucusuyla ve telefon görünümünde. **Gerçek telefonda deneme yapılmadı.**

| Test | Sonuç |
|---|---|
| Sunucu grubu: birim, hata, rasgele ileti, canlanma, tank, füze, helikopter, karargâh, gemi, havan, obüs, ısınma, tepme | 17 test, 0 hata |
| Herkes aynı asker (Çanakkale ve Kum Kale maçı) | geçti |
| Karakter eşlemesi: 12 eski ya da bozuk seçim, silinen dosyalar | 21/21 |
| El tutuşu, 110 durum | sol el en çok 0,7 mm, sağ el en çok 7,9 mm kayıyor (en büyük değer yalnız gerçekte olmayan hızda ateşte) |
| Maç sonu sayfası: ölüm ve tekli | 23/23 |
| Maç sonu sayfası: Kum Kale ve Ambar, izleme | 21/21, 8/8 |
| Karargâh kuralları, uyarı ve destek | 91/91, 66/66, 40/40, 41/41 |
| 3x, 4x, 6x ve 8x dürbün aynı görünüyor, 3x ve 4x küçük | 5/5 (iki ekran boyu) |
| Tepme, gerçek maç, 3. şahıs AKM serisi | nişan 12° yükseliyor, artı 11 pikselden 36 piksele açılıyor |
| Profil düğmeleri, maç geçmişi, kaydırma | 17/17 (üç ekran boyu) |
| Baş üstünde ünvan | 7/7 (üç ekran boyu) |
| Kum Kale silah seçme penceresinde yazı taşması | iki ekran boyunda yok |
| 50 metredeki askerin zeminden ayrımı | parlaklık farkı 40 (35 metrede 67) |
| Maç çantası, Ambar maçı, araç turbosu, hareket çarkı | 14/14, 27/27, 9/9, 8/8 |
| Paketlenmiş uygulamanın açılışı, eksik dosya | 11/11 |
| Karargâh uyarısı ve destek, gerçek maçta | 40/40 |
| Keskin nişancı dürbünü: açma, ateş, isabet çatlağı | 20/20 |
| El dürbünü, dokunma, koşu, nişan, tuşlar | 17/17, 12/12, 12/12, 4/4, 16/16 |
| Elle ve otomatik eşya alma | 24/24 (yoğun makinede bir kez kaldı; 55 ve 56 yan yana yeniden denendi, ikisi de geçti) |
| 55 uygulaması, 56 sunucusu: karargâh maçı | 41/41 |
| Tanımsız değişken taraması (bütün istemci ve sunucu kodu) | temiz |
| Zafer ve sonuç sayfası (ikili) / Çanakkale maçı: canlanma, revir, ikinci ölüm | 18/18, 27/27 |

Sürümden önce yakalanıp düzeltilen: dürbün açıkken ateş edince ve isabet alınca `optik.js` hata veriyordu (tanımlar bir açıklama satırının arkasında kalmıştı). Tarama bu yüzden eklendi.

Ölçülmeyen: yükselen çözünürlük tabanlarının telefondaki kare hızına ve ısınmaya etkisi.

## Sürüm 55

Aksi yazmıyorsa gerçek oyun sunucusuyla ve telefon görünümünde. **Gerçek telefonda deneme yapılmadı.**

| Test | Sonuç |
|---|---|
| Karargâh kuralları: kalkan, ele geçirme, son savunan, ortaklık, geri alma | 91/91 |
| Karargâh ve takım adı duyurusu, gerçek maçta | 18/18 |
| Karargâh kamyonu: binme, yük, patlama, yeniden gelme | 17/17 |
| Gemi topçusu: sunucu kuralları / gerçek maç | 24/24, 10/10 |
| Havan topu | 64/64 |
| Obüs | 62/62 |
| Çanakkale'de 12 silahın hepsi yerde bulunuyor, botlar da kullanıyor | 21/21 |
| Silah tepmesi ve atış hızları | 29/29 |
| 1. Şahıs maçı: kamera kilidi, düğme, koltuklar, kopup dönme | 39/40 (kalan madde testin yanlış beklentisiydi: uçakta düğme zaten görünmez) |
| 1. Şahıs ve 3. Şahıs oyuncuları ayrı maçlara düşüyor | geçti |
| Ayrı puan, sıralama, sezon, oyuncu kartı, oda | 12/12 |
| 1. Şahıs, havan ve obüs | 5/5 |
| Mert'i seçmiş eski hesabın geçişi, yeni adlar, eksik dosya | 13/13 |
| Karakter eşlemesi, sunucu ve istemci | 19/19 |
| Kum Kale bot gövdeleri | 4/4 |
| Canlanma, tank, füze, helikopter, hava kuralları | 50/50, 28/28, 38/38, 21/21, 33/33 |
| Isınma koruması | 16/16 |
| Dokunma (maç ve lobi), koşu, hareket | 12/12 ve 11/11, 12/12, 16/16 |
| İki oyuncu, bomba, yardım sandığı, oda | 15/15, 18/18, 12/12, 21/21 |
| Ambar ve Kum Kale maçı | 27/27, 4/4 |
| Araç turbosu, seçim çarkı, düzen | 9/9, 8/8, 24/24 |
| Sunucu: birim, hata, bozuk ileti | 9/9, 9/9, 10/10 |
| Araçların motor sesi | 10/10 |
| Araçlar, iki oyuncuyla gerçek maçta: 8 araba, binme, motor sesi, turbo | 14/14 |
| Sürüş düğmeleri: yer, sabitlik, Otomatik, 896×414 ve 667×375 | 16/16, 16/16 |
| Tüfekli hareketler gerçek maçta / uçak ve atlama | 27/27, 19/19 |
| Takım kartları / takip, üç oyuncuyla | 4/4, 27/27 |
| Telefon uygulaması paketi (IPA/APK'nın içi) | 11/11 |

Denenmeyen: gerçek telefon, gerçek telefonda 60 kare/sn, iPhone üst kenar koruması. Yeni silah sesleri kulakla değil, ölçülen ses bantlarıyla karşılaştırıldı.

## Sürüm 54

Aksi yazmıyorsa gerçek oyun sunucusuyla ve telefon görünümünde. **Gerçek telefonda deneme yapılmadı.**

| Test | Sonuç |
|---|---|
| Canlanma, revir, uçak, ikinci ölüm: sunucu kuralları | 52/52 |
| Aynısı gerçek maçta, 52 kişi | 27/27 (ilk turda yük altında süre yetmedi ve bir madde kaldı; tekrarında geçti) |
| İki takım arkadaşı, roller, iki yatak | 14/14 |
| Revirdeyken ve uçaktayken kopup dönme | 9/9 |
| Tank kuralları | 28/28 |
| Omuz füzesi | 38/38 |
| Helikopter | 21/21 |
| Yeni hava ve tank kuralları | 45/45 |
| Ali ve Esma karakterlerinin yerine geçiş | 19/19 |
| Isınma koruması, gerçek iPhone değerleri ve 1 ms'lik saatle | 16/16 |
| Eşit aralıklı yarı hız, gerçek oyun sayfasında yapay yükle | 6/6 |
| Lobi kare hızı (dokunurken, dururken, sayfa örtünce) | 6/6 |
| 53.1-1 mobil testleri, birleşik kodda | 11/11 |
| Merdiven / tünel / kule yürüyüşü | 511/511, 38/38, 27/27 |
| Botların 700 m'lik 60 yürüyüşü | 58–60 hedefe varıyor |
| Son harita ile gerçek maç | 8/8 |
| Üniformalı gerçek maç | 8/8 |
| Tören, gerçek maçta | 8/8 |
| Dokunma, koşu, iki oyuncu, bomba, yardım sandığı | 12/12, 12/12, 15/15, 18/18, 12/12 |
| Yeşil Vadi hareket, uçaktan atlama | 29/29, 15/15 |
| Ambar, lobi, güncelleme uyarısı | 27/27 ve 4/4, 7/7, 12/12 |
| Sunucu: birim, hata, bozuk ileti | 9/9, 9/9, 10/10 |

Tutmayan: Çanakkale'de 220 bin üçgen hedefi (ortalama 235 bin; tünel sayılmazsa 250 bin). Helikopter gerçek maç ekran görüntüsünde yakalanmadı; hareketi sunucu testinde ve ayrı sahnede denendi.

## Sürüm 53

Aksi yazmıyorsa gerçek oyun sunucusuyla ve telefon görünümünde. **Gerçek telefonda deneme yapılmadı.**

| Test | Sonuç |
|---|---|
| Tek kemik dokusu: görüntü önceki yolla aynı mı (lobi ve maç) | aynı |
| Kaya dokusu hesabı, önce ve sonra | fark 0 |
| Isınma ve işlemci sınırı kuralları | 6/6 |
| Takılma avı, 100 oyunculu maç: atladıktan sonra 50 ms'yi aşan kare | 0 |
| 8 maç üst üste: bellek, model, doku | sabit (27,0 → 26,9 MB) |
| Sunucuya 170 saniye bozuk ileti: süreç ayakta, maç kesintisiz | 9/10; kalan madde toplam bellek (542 → 937 MB) |
| Aynı deneme, zorla çöp temizliğiyle: maçın kendi belleği | sabit (52 → 53 MB), sızıntı yok |
| Güvenlik | 41/41 (ilk turda 40/41; kalan madde rastgele araç sıçraması, tekrarında geçti) |
| Koşu | 12/12 (son turda 10/12: şarjör boşaldığı için; iki tekrarında 12/12) |
| Düşman işareti | 25/25 (ilk turda 22/25: rastgele seçilen yerde görüş kapalıydı; iki tekrarında 25/25) |
| Çanakkale ikili takım / bomba / yardım sandığı | 15/15, 18/18, 12/12 |
| Hareket / çark / bağımsız dokunma: lobi, maç | 16/16, 8/8, 11/11, 12/12 |
| Lobi / profil / nişangâh / kenar boşlukları | 7/7, 17/17, 4/4, 8/8 |
| Uçak / alan / araç / elde silah / Ambar | 19/19, 10/10, 9/9, 24/24, 27/27 |
| Son derlemede sunucu birimleri / hata dayanıklılığı / saldırı helikopteri | 9/9, 9/9, 16/16 |
| Özel oda | 19/20, sürüm 52 ile aynı ("Selin bir kez öldü" maddesi) |
| Çanta | 22/22, ardından süre doldu; sürüm 52'de de aynı |
| Unity: Runtime (iki biçim), Editor, Tests derlemesi | 0 hata, 0 uyarı; Unity'de çalıştırılmadı |

Eski Yıkık Şehir için yazılmış iki test (ikili takım, bomba) artık geçerli değil; Çanakkale karşılıkları yukarıda.

## Sürüm 52

Sunucu ve tarayıcı denemeleri; aksi yazmıyorsa gerçek oyun sunucusuyla ve telefon görünümünde. **Gerçek telefonda deneme yapılmadı.**

| Test | Sonuç |
|---|---|
| Çanakkale, iki gerçek oyuncu: 6 silah, seçilen silahlar elde, yardım sandığı, kask 1-2-3, iki kamuflaj iki ekranda, füzeatar, AWM, jet saldırısı, helikopterin düşmesi, sandıkta kamuflaj | 21/21 |
| Çanakkale, ikili takım: birlikte başlama, aynı takım, silah seçimi, arkadaşta kamuflaj | 7/7 |
| Omuz füzesi: sunucu kuralları / gerçek sunucuda kilit, tank ve helikopter vurma | 38/38, 34/34 |
| Siper Tankı: sunucu / üç tarayıcı | 28/28, 30/30 |
| Saldırı helikopteri, sunucu | 16/16 |
| 100 oyunculu, 30 dakikalık maç benzetimi (4 kez) | hata yok; adım ortalaması 0,53–0,83 ms |
| Haritada yasak silah araması (20 tohum) | 0 |
| Tünel ganimeti: 117 yer, 429 eşya; sunucu ve telefon listesi | birebir aynı |
| Sunucu birimleri / hata dayanıklılığı / sıra / hasar / silah değerleri | 9/9, 9/9, 5/5, 9/9, kalan yok |
| Yönetim / klan sunucusu / güvenlik / rastgele bozuk ileti | 45/45, 94/94, 41/41, 10/10 |
| Ülke bayrağı / envanter | 18/18, 53/53 |
| Koşu / çanta / aynı anda basılan butonlar / hareket çarkı | 12/12, 22/22, 16/16, 8/8 |
| Bağımsız dokunma: lobi / maç | 11/11, 12/12 |
| Lobi ekranı (iki boy) / kenar boşlukları / profil / nişangâh | 7/7, 7/7, 8/8, 17/17, 4/4 |
| Yeşil Vadi: atlayış ve süzülme / alan ve kırmızı bölge | 23/23, 10/10 |
| Araç sürme / oyun sesleri | 9/9, 10/10 |
| Çanakkale'de davet, takım, hareketler, araç, iki oyuncu | 15/15 |
| Uçaktan gelen yardım sandığı, iki oyuncu | 12/12 |
| Bomba atma ve eğilme / uçaktan atlama, iki oyuncu | 18/18, 19/19 |
| Düşman işareti / elle alma / büyük harita paneli | 25/25, 24/24, 29/29 |
| Ambar / Kum Kale | 27/27, 4/4 |
| Özel oda (Çanakkale ile) | 21/21 (ilk denemede 19/20: botlar o dakikada oyuncuyu öldürmedi) |
| Fatih girişi / odadan atma ve devretme, üç hesap | 12/12, 12/12 |
| Ağaç ve kaya siperi | 12/12 |

Çizim yükü (896×414, bilgisayarda sayıldı): siper görünüşü 347.740 → 305.750 üçgen, tünel ağzı 392.856 → 326.831 üçgen. Hedef olan 220.000'e inilemedi; gerçek telefonda kare hızı ölçülmedi.

Denenmeyenler: gerçek telefon, omuz füzesiyle çömelme/yatma/koşma duruşları, füzeatarın dört karakterdeki 1. şahıs görünüşü, eski uygulamanın yeni sunucuya bağlanması.

Bilinen eksik: tankın ezdiği tel yalnız ezenin ekranında yatar.

## Sürüm 51

Sunucu ve tarayıcı denemeleri; aksi yazmıyorsa gerçek oyun sunucusuyla ve 896×414 telefon görünümünde. **Gerçek telefonda deneme yapılmadı.**

| Test | Sonuç |
|---|---|
| Odadan atma, lobiyi devretme (tek dokunuş), S1 plakası; üç gerçek hesap | 12/12 |
| Bronz, Gümüş, Altın çerçevelerinin kalkması | 6/6 |
| Yeni nişangâh: dört ayrı ince çizgi | 4/4 |
| Sade profil, lobi simgesi, sağa kaydırınca lobi (896×414 / 800×360) | 17/17, 17/17 |
| Helikopter ve uçak: sunucu kuralları / uçak kalkışı | 56/56, 9/9 |
| Tüneller: sunucu / tarayıcı / iki oyuncu iki ayrı tünelde | 50/50, 7/7, 17/17 ve 17/17 |
| Botlar: eve girme / üst kata çıkıp kovalama / tünel | 696/700, 190/200 ve 92/100, 16/16 |
| Botların 5 saniyeden uzun takılması (iki maç) | 334 → 37, 178 → 9 |
| Yeni hareketler, iki oyuncu / iki ekranda aynı görünüm | 55/55, 63/63 |
| Telefonda FPS testi ekranı | 8/8 |
| Sunucu birimleri / hata dayanıklılığı / sıra / hasar / silah değerleri | 9/9, 9/9, 5/5, 9/9, 29/29 |
| Yönetim: sunucu / birim | 45/45, 22/22 |
| Klan sunucusu / güvenlik / rastgele bozuk ileti | 94/94, 40/40, 10/10 |
| Ülke bayrağı / envanter | 18/18, 53/53 ve 44/44 |
| Koşu / çanta / aynı anda basılan butonlar / hareket çarkı | 12/12, 22/22, 16/16, 8/8 |
| Bağımsız dokunma: lobi / maç | 11/11, 12/12 |
| Oyun sesleri / boş kovan | 10/10, 9/9 |
| Tank topu, helikopter ve uçak, iki oyuncu (hava araçları sonradan isteğiniz üzerine haritadan kaldırıldı) | 37/37, 11/11 |
| Davet, takım, maç, hasar, kopma ve dönüş, iki oyuncu | 15/15, 12/12 |
| Bomba / yardım sandığı / araç sürme | 18/18, 12/12, 9/9 ve 3/3 ve 3/3 |
| Ağaç ve kaya siperi / el ve ayağın duvardan geçmemesi | 12/12, 4/4, 2/2 |
| Uçaktan atlama, süzülme ve dalış (iki harita / iki oyuncu) | 23/23, 23/23, 19/19 |
| Alan ve kırmızı bölge / düşman işareti / elle alma / bildirme | 10/10, 25/25, 24/24, 33/33 |
| Büyük harita paneli / Fatih girişi / klan ekranı | 29/29, 12/12, 32/32 ve 23/23 |
| Lobi ekranı (iki boy) / kenar boşlukları (iki boy) | 7/7, 7/7, 8/8, 7/7 |
| Kum Kale / Ambar: masada silah, taraf, 30 öldürme | 16/16, 27/27, 3/3, 4/4 |
| Lobide ses butonları / bomba ve sağlık seçme sütunu / yönetim penceresi | 20/20, 14/14, 18/18 |
| Envanterde yalnız sahip olunanlar | 8/8 |
| Bilgisayarda klavye ve fare | 34/34 |
| Kırmızı bölge ve ilk alan, iki oyuncu | 12/12 |
| Özel oda (numara, şifre, davet, atma, devir) | 21/21 |
| Görme (yetkili hesap), yumruk, sırt silahı | 20/23 (kalan üçü eski sandık kuralını bekliyor: sürüm 50'den beri kutu, öldürenin seçtiği kutu deseninde) |
| Turbo, iki oyuncu | 7/8 (geçmeyen satır, turbosu olmayan helikopteri de turbo sınırıyla karşılaştırıyordu; denemenin hatası) |
| Takip ve devret, üç oyuncu | 25/26 (takım satırı, üçüncü oyuncunun bilgisi gelmeden okundu; tek başına yinelenince önceki sürümlerde geçmişti) |
| Maç ekranında Bildir düğmesi | 8 kontrol geçti, son ekran görüntüsü zaman aşımına düştü |
| Grafik düzeyleri | 12/13 (deneme bilgisayarında çözünürlük artışı ölçülemiyor) |
| Rütbe sayfası | 8/10 (yeniden açılınca bazı rozet resimleri tarayıcıda bir kez daha okunuyor; uygulamada resimler cihazda) |
| Uzun süre açık sunucu (45 maç art arda) | 4/5 (bellek 628 → 733 MB; sızıntı kanıtlanmadı, izlenecek) |

Denenmeyenler: gerçek telefonda uçma ve top atışı, uçarken kopup geri dönme, botların helikoptere ateşi, bilgisayarda uçuş tuşlarının tamamı, eski uygulamanın yeni sunucuya bağlanması (yalnız "güncelle" ekranı denendi).

## Sürüm 50

Sunucu ve tarayıcı denemeleri; aksi yazmıyorsa gerçek oyun sunucusuyla ve 896×414 telefon görünümünde. **Gerçek telefonda deneme yapılmadı.**

| Test | Sonuç |
|---|---|
| Profil sayfası, iki gerçek hesap: beğeni, hediye, vitrin | 15/15 |
| Firavun kıyafeti ve Firavun Selamı, iki oyuncu | 11/12 (kalan satır denemenin yanlış alanı okuması; kural sunucu testinde geçti) |
| Firavun çantası, üç seviye, iki oyuncu: lobide, maçta, hesapta | 13/13 |
| Kapılar: Yıkık Şehir / Yeşil Vadi / sunucu kuralları / iki oyuncu | 8/8, 8/8, 16/16, 13/13 |
| Güvenlik: yeni açıklar / eski açıklar / rastgele bozuk ileti | 36/36, 40/40, 10/10 |
| İki oyuncu: davet, takım, maç, hasar, kopma ve dönüş | 15/15, 12/12 |
| Uçak, süzülme ve dalış, iki oyuncu | 19/19 |
| Düşman işareti / elle alma / harita paneli | 25/25, 24/24, 29/29 |
| Bomba ve sis / yardım sandığı / kırmızı bölge | 18/18, 12/12, 12/12 |
| Ambar / silah seçimi / Kum Kale | 27/27, 3/3, 16/16 |
| Özel oda | 19/20 (oyuncunun ölmesi botların isabetine bağlı; ölüp yeniden doğma Ambar denemesinde geçti) |
| Takip ve devret, üç oyuncu | 25/26 (üçüncü oyuncu o anda maça yeni giriyordu; sonraki adımlar geçti) |
| Oyuncu bildirme ve yetkili | 32/33 (deneme eski profil sayfasını arıyordu; yeni sayfa ekran görüntüsünde açık) |
| Yönetim: ban, ban kaldırma, eşya gönderme | 18/18 |
| Klan ekranı / ülke bayrağı / Fatih lobisi / envanter | 32/32, 18/18, 12/12, 53/53 ve 8/8 |
| Turbo: iki oyuncu / araç içi / hiç bitmemesi | 8/8, 9/9, 13/13 |
| Sesli konuşma ekranı / oyun sesleri | 20/20, 10/10 |
| Bilgisayar: klavye ve fare | 34/34 |
| Koşu / aynı anda basılan butonlar / çanta / sağlık ve bomba seçimi | 12/12, 16/16, 22/22, 14/14 |
| Hasar: AWM tek, Kar98 ve M24 iki mermi | 9/9 |
| Eksik istek denetimi (yardım çağrısı, hazır ol, takıma dönüş, omuz, kişi sesi) | 12/12, 14/14 |
| 52 hareketin ölçümü | sayısal hata yok, el sapması en çok 2 mm |
| Sunucu: 14 tur, 74 maç aç-kapat, işçi kilitleme ve çökertme | 11/12 (bellek 620–680 MB arasında kaldı; sınır en düşük tura göre hesaplandığı için bir satır kaldı) |
| Rütbe sayfası | 8/10 (aşağıda) |
| APK ve IPA içindeki 863 dosya depodakiyle aynı, APK imzası 49 ile aynı | geçti |

**Bilinen eksikler**
- Tarayıcıda iki çerçeve resmi (toplam 210 KB) aynı oturumda en çok üç kez isteniyor; uygulamada dosyalar telefonda olduğu için indirme yok.
- Profil salonu ilk açılınca bellekteki model ve doku sayısı bir miktar artıyor, nedeni bulunmadı.
- Silahsız yatışta gövde 11–17 cm yere giriyor; araca binişin ilk karesinde sıçrama var; çömelerek yana ve geri gidişte ayak kayıyor.
- Kum Kale kapıları yalnız sunucu testinde denendi. Botlar merdiven çıkmıyor.
- Hızdaki kazanç bilgisayarda çizilen üçgen sayısıyla ölçüldü; telefondaki kare hızı ölçülmedi.

## Sürüm 49

Sunucu ve tarayıcı testleri; aksi yazmıyorsa gerçek oyun sunucusuyla, 896×414 telefon görünümünde.

| Test | Sonuç |
|---|---|
| Araç görseli değiştirme: her araçta yalnız kendi desenleri (896×414 ve 568×320); iki oyuncu birbirinin seçimini görüyor | 22/22, 22/22, 16/16 |
| Turbo efekti ve yan rüzgâr: iki oyuncuda da görünüyor | 8/8 |
| Uçaktan atlama: 1500 m, düz süzülme ve dalış, butonlar (iki harita); iki oyunculu atlayış | 23/23, 23/23, 19/19 ×2 |
| Alan çemberi: 7. dakikadan önce haritada yok, sonra rastgele yerde; geri sayım kutusu | Yeşil Vadi 10/10; Yıkık Şehir 9/10 (deneme çizim anını kaçırdı; ekran görüntüsünde çember haritada) |
| Ambar: çanta, 2 uzun silah, dürbün değiştirme | 27/27 |
| Kum Kale | 16/16 |
| Büyük harita paneli (Yeşil Vadi, iki oyuncu) | 29/29 |
| "Düşman" işareti ve isabet metresi | 25/25 |
| Elle sınırsız alma, sıraya giren iyileştirme | 24/24 |
| Bildir ekranı, yönetici ve yetkili rolü | 33/33 |
| Güvenlik: araya sokulan sahte paketler, hız, uçma, hasar, hesap | 40/40 (üç kez) |
| Dokunma bağımsızlığı: beş parmak, avuç, üst kenar (lobi ve maç) | 11/11, 12/12 |
| Ağaca girmeme, siper, turbo, elde duruş, kovan, ses | 12/12, 6/6, 9/9, 10/10 |
| Ülke bayrağı (lobi, oyun, bilinmeyen adres) | 18/18 |
| Ultra HD'de kare hızı düşünce çözünürlüğün kısılması (benzetim: ekran kartı sınırı, işlemci sınırı, hızlı telefon) | 3/3 |
| Uygulama paketi: hiçbir dosya sunucudan inmiyor | 11/11 |
| Kırmızı bölge, iki oyuncu: haritada görünme, bombalar, bayıltma, bayılanı öldürme | 12/12 |
| Bomba: elde hazırlama, atış, sis; karşı oyuncuda da görünüyor | 18/18, 14/14 |
| Envanter, UC sayfası ve talepler | 53/53, 44/44 |
| Lobi, klan, Fatih girişi, takip, odalar, arkadaş izleme, yardım sandığı | 19/20 (deneme "Ajans" yazısını arıyordu, artık "Klan"), 94/94, 12/12, 26/26, 21/21, 15/15, 12/12 |
| Çanta, hızlı koşu, beş parmak, kenar boşlukları | 22/22, 12/12, 16/16, 8/8 |
| Hareketler çarkı açıkken öteki butonlar | 8/8 |
| Bilgisayar tuşları | 34/34 |
| Sunucu: birim, hata, sıra, uyum | 9/9, 9/9, 5/5; rastgele ileti denemesi 9/10 (bellek satırı; eski sürümde de aynı) |
| Arka arkaya maç açma, işçi kilitlenmesi ve çökmesi | Bütün satırlar geçti; son adımda yeni maç, bulut bilgisayarı %94 doluyken aşırı yük korumasıyla sıraya alındığı için açılmadı |

Testlerin bulduğu ve düzeltilenler:

- Uçaktan geç giden atlama paketi yüzünden dürüst oyuncu bir kez geri çekiliyordu. Sunucu artık son 4 saniyedeki uçak yoluna bakıyor.
- Yokuşta araçla giden dürüst oyuncunun 144.000 paketinden 3'ü reddediliyordu. Dikey pay artırıldı; uçma hilesi sınırları aynı kaldı.

Bilinen eksikler:

- Hiçbir şey gerçek telefonda denenmedi. iPhone'da üst kenar koruması yeni bir Mac derlemesi ister.
- Büyük harita testi Yıkık Şehir'de iki oyuncuyla zaman aşımına uğradı (bulut bilgisayarı yavaş); şehir tek oyuncuyla denendi.
- Duvar arkasındaki düşmanın konumu hâlâ istemciye gidiyor, nişan hilesi sunucudan ayırt edilemiyor. Ayrıntı: BUG_FIX_REPORT.md.
- 46–48 sürümlerinin bazı gerileme testleri eski istemci paketiyle çalışmıştı; bu sürümde yeni paketle yeniden çalıştırıldı.

## Sürüm 47

- Grafik ve FPS sayfası, taklit edilen 60 / 90 / 120 Hz ekranda: 10/10, 11/11, 11/11 (seçenekler, kendiliğinden en yüksek FPS, seçimin yeniden açılınca kalması, stil).
- Düzeye göre çözünürlük (ekran yoğunluğu 2 ve 3): geçti. Maç içinde 30/45/60 FPS sınırı: geçti.
- Telefon ölçümünün yeni alanları: 5/5. Lobi 20/20, maç ekranı 3/3, kenar boşlukları 8/8 ve 7/7, çentik 12/12, arkadaş izleme 26/26, bilgisayar 34/34, uygulama paketi 11/11.
- Denenmeyenler: Android'in 90/120 Hz isteği yalnız derlendi, gerçek telefonda denenmedi. iPhone'da denenmedi.

## Sürüm 46

| Test | Sonuç |
|---|---|
| Lobi ve arkadaş sayfası, sahte iPhone çentiğiyle: çentik solda, sağda, yönü bilinmiyor, adacıklı iPhone, çentiksiz telefon | 8/8, 7/7, 8/8, 8/8, 8/8 |
| Yeşil Vadi maçından lobiye dönüş: gökyüzü kalmıyor | 2/2 |
| Harita, ayarlar ve envanter sayfaları, görüntüye bakılarak | Uygun |
| Çentik (Android tarzı pay) ve lobi testleri | 12/12, 20/20 |

Gerçek iPhone'da denenmedi.

## Sürüm 45

| Test | Sonuç |
|---|---|
| Sunucu oyuncu atmadan güncelleniyor: süren maç, bağlantı, takım ve oda yeni sürece geçiyor | 21/21 |
| Kurulum betiği: güncelleme beklemeden yapılıyor | 25/25 |
| Kum Kale: 8 el, 4. elden sonra yer ve renk değişimi, parasız silah seçimi, AWM yalnız ortada | 8/8 |
| Ambar: masadaki silahlar, 30'da bitiş, yeniden doğma, can yenilenmesi | 6/6 |
| Aynı iki harita gerçek ekranda | 10/10, 3/3, 4/4 |
| Arkadaşın maçını izleme: sunucu; şehirde uçaktaki arkadaş, sonra Ambar'daki arkadaşa geçiş | 16/16; 10/10 |
| Lobi: arkadaş sayfası, harita sayfası, ayrı Global | 20/20 |
| Takip satırı ve numarası, uçak çizgisinin kalkması | 26/26 |
| Maç ekranı ve kontrol düzenleyici: kalkan ve yuvarlak butonlar, ayrı taşınan yuvalar, nişangâh, eğilme | 3/3, 16/16 |
| Mikrofon: lobi, maç, ölüm ve lobiye dönüşte aynı kalması | 13/13 |
| Özel oda, iki telefon ekranı | 21/21 |
| Oda sunucusu; bozuk ve yetkisiz mesajlar | 35/35; 9/9 |
| Sunucu: birim, hatalar, bozuk veri, sıra, yedek; ajans | 9/9, 9/9, 10/10, 5/5, 13/13; 94/94 |
| İki oyuncu, bomba, yardım sandığı | 23/23, 17/17, 12/12 |
| Butonlar 844 ekranda, çentik, bilgisayar tuşları, çanta, birlikte basılan butonlar, hareket, hareket çarkı | 37/38, 12/12, 34/34, 22/22, 17/17, 12/12, 10/10 |
| Telefon paketi: haritalar açılıyor, dosya eksik değil | 11/11 |

Butonlardaki tek eksik eski sürümdekiyle aynıdır: bekleme alanında can hep 100 olduğu için sargı kullanılmaz. Arkadaş izleme denemesi bir hatayı ortaya çıkardı: arkadaş uçaktayken kamera bekleme alanında kalıyordu; düzeltildi. Bazı iki oyunculu denemeler bilgisayar yoğunken ilk seferde kaldı, tek başına tekrarlanınca geçti. Gerçek iPhone ve Android telefonda, Docker ile kurulumda denenmedi. Unity projesinde bu değişiklikler yoktur.

## Sürüm 44

| Test | Sonuç |
|---|---|
| Oda sunucusu: numara, şifre, sınırlar (100/52/16/8), davet, atma, devir, kapalı maç, puan yazılmaması | 35/35 |
| İki telefon ekranı: Ambar odası kur, numara ve şifreyle gir, karşı takım, silah seç, öl, yeniden doğ, maç sonu, ikinci maç | 23/23 |
| Aynı anda üç oda: Yıkık Şehir 100, Yeşil Vadi 52, Kum Kale 16 kişi | 9/9 |
| Ambar planı: çarpışma, yollar, üsten üsse görüş olmaması | 5/5 |
| Uçak yolu: 40'ar maçta son üç uçuştan en az 25° farklı | 2/2 |
| Bot hızı: çatışırken %75'i 1,5, %95'i 1,8 m/sn altında | 6/6 |
| Hızlandırılmış tam maç: şehir 30, vadi 14 dakikada bitti; botlar alana yetişti | Uygun |
| Sol üst satırlar: takip, devir ve yürüme sırasında aynı yerde (iki oyuncu) | 9/9 |
| Uçak çizgisi, iyileştirme oku, sabit sayaç | 9/9 |
| Lobi: tek mesaj satırı, yalnız yazışılanlar, gece sıfırlaması, sormadan ayrılma | 14/14 |
| Sunucu: birim, hatalar, bozuk veri, sıra, yedek; ajans | 9/9, 9/9, 10/10, 5/5, 13/13; 94/94 |
| Oda mesajlarına bozuk ve yetkisiz veri (yaklaşık 6.000 mesaj) | 9/9 |
| Kum Kale, iki oyuncu, bomba, yardım sandığı, silah ve ölüm sandığı | 16/16, 15/15, 17/17, 12/12, 23/23 |
| Maç ekranı butonları (667 ve 844), çentik, bilgisayar tuşları, sesler, çanta, birlikte basılan butonlar, hareket, hareket çarkı, hasar | 38/39, 38/39, 12/12, 34/34, 20/20, 22/22, 3/3, 12/12, 10/10, 9/9 |
| Telefon paketi: üç harita açılıyor, dosya eksik değil, sunucudan dosya inmiyor | 11/11 |

Maç ekranı denemesindeki tek eksik, bekleme alanında can hep 100 olduğu için sargının kullanılmamasıdır; sargı ayrı denemede çalıştı. Gerçek iPhone ve Android telefonda denenmedi. Unity projesinde bu değişiklikler yok.

## Sürüm 43

| Test | Sonuç |
|---|---|
| Kendiliğinden silah alma, iki M416 (şarjör, eklenti, dürbün, çanta kartı, bırakma, kayıt), birleşik sandık penceresi; 844×390 ve 667×375 ekran | 18/18, 18/18 |
| Aynı işler gerçek sunucuda iki oyuncuyla; takım arkadaşının alevi ve izi doğru yönde | 12/12 |
| Hareket: çubuk %45 → 6,4 m/sn, %69 çapraz ileri → 7,4, yana 6,4, geri 5,0, ateş ederken 5,3 | 12/12 |
| Birlikte basılan butonlar ve hızlı koşu (yeni hızlara göre güncellendi) | 3/3, 15/15 |
| Namlu alevi ve mermi izi: dört silah, beş an, görüntüye bakılarak | Uygun |
| Sunucu: birim, hatalar, bozuk veri, sıra, yedek; ajans | 9/9, 9/9, 10/10, 5/5, 13/13; 94/94 |
| Arena, iki oyuncu, bomba, yardım sandığı, kopup dönme, silah ve ölüm sandığı | 16/16, 15/15, 17/17, 12/12, 10/10, 23/23 |
| Çanta, hasar, botlar, maç ekranı (667 ve 844), çentik, bilgisayar tuşları, sesler | 22/22, 9/9, 6/6, 39/39, 39/39, 12/12, 34/34, 20/20 |

Aynı anda çok deneme çalışınca üç deneme (bomba, silah, bilgisayar tuşları) yarım kaldı ya da takıldı; tek başına yeniden çalıştırılınca hepsi geçti. Gerçek iPhone ve Android telefonda denenmedi. Unity projesinde bu değişiklikler yok.

## Sürüm 42

| Test | Sonuç |
|---|---|
| Silah hasarları (AWM tek mermi, KSR-29 iki mermi, diğerleri kendi hasarı), yaralıyı bitirme | 9/9 |
| Merminin isabet ettiği alan, çizilen gövdeyle karşılaştırma (8 hareket, önden ve yandan) | Gövdenin %94–99'u vurulabiliyor; dışarı taşma kenarda, çoğunlukla 5 cm'nin altında |
| Çantada sürükleme: dürbün ve eklentiler silahtan silaha, sargı bezi sınırı, mermi 130 | 22/22 |
| Koşma: silahla tam ileri 7,2 m/sn, yana 5,3, geri 4,1 | 9/9 |
| Sağdan sola dönüş 0,18 sn; tam hıza çıkış 0,17 sn | 2/2 |
| Bot hareketi: çatışmada ortalama hız 0,52'den yaklaşık 1,6 m/sn'ye çıktı, atış sayısı artmadı | 6/6 |
| Sunucu: birim, hatalar, sıra, bozuk veri, yedek; ajans | 9/9, 9/9, 5/5, 10/10, 13/13; 94/94 |
| Arena, iki oyuncu, bomba, yardım sandığı, maç ortasında kopup dönme | 16/16, 15/15, 17/17, 12/12, 10/10 |
| Silah, yumruk, görme, ölüm sandığı (iki oyuncu) | 23/23 |
| Uygulama paketi: üç harita uygulamanın içinden, sunucudan dosya inmeden | 11/11 |
| Maç ekranı (667 ve 844), çentik, bilgisayar tuşları, butonlar, sesler | 39/39, 39/39, 12/12, 34/34, 15/15, 20/20 |
| Yeni çanta Erkek, Elif ve Can üzerinde görüntüyle bakıldı | Doğru; Aşkım ve Mert'te görüntüyle bakılmadı |

Birkaç test bilgisayar çok yüklüyken zaman aşımına uğradı ya da yanlış ölçtü; bunlar tek başına yeniden çalıştırıldı, tabloda son sonuçlar var.
Üç testin beklentisi yeni kurallara göre güncellendi (koşma hızları, sargı bezi sınırı). Gerçek iPhone ve Android'de denenmedi.

## Sürüm 41

| Test | Sonuç |
|---|---|
| Sunucu: birim, hatalar, sıra, bozuk veri; ajans | 9/9, 9/9, 5/5, 10/10; 94/94 |
| Hızlandırılmış tam maç (yalnız sunucu, botlarla) | Yeşil Vadi 814 sn, Yıkık Şehir 1.722 sn; suya giren ya da gömülen bot yok |
| İki oyuncu, gerçek sunucu, iki yeni harita: uçak, atlayış, iniş, uzak köşe, eşya, silah, araç | Hatasız; eşyaların birkaçında iki taraf arasında en çok 1,8 m yer farkı (alma sınırı 6 m) |
| Yardım sandığı | 12/12 |
| Maç ortasında kopma, kendiliğinden dönme, sayfayı yenileyip dönme (iki yeni harita) | 10/10, 10/10 (geri bağlanma yaklaşık 0,4 sn) |
| Uygulama paketi: üç harita uygulamanın içinden, sunucudan dosya inmeden | 11/11 |
| Bilgisayar tuşları | 34/34 |
| Arena, iki oyuncu, bomba, silah/yumruk | 16/16, 15/15, 17/17, 23/23 |
| Maç ekranı (844), çentik, koşma/butonlar, sesler | 39/39, 12/12, 15/15, 20/20 |
| Bellek (maçta, JS + tampon) | Şehir 191 MB (v40: 144), Vadi 79 MB; haritayı iki kez dolaşınca artmadı |
| Çizim yükü | Yeni bölgeler 168–376 çizim (v40 şehri 380–427); eski şehir merkezi %5–12 ağırlaştı |

Gerçek iPhone ve Android'de kare hızı ölçülmedi.

## Sürüm 38

| Test | Sonuç |
|---|---|
| Sunucu: birim, hatalar, sıra, bozuk veri; ajans | 9/9, 9/9, 5/5, 10/10; 94/94 |
| Bekleme alanı, serbest düşüş, paraşüt (Yeşil Vadi iki karakter, şehir bir karakter) | 9/9, görüntüyle de bakıldı |
| Arenada ölenin silahını alma, değiştirme, yeni tur | 9/9 |
| Yeni can çubukları ve nişan dairesi | 2/2, 23/23 |
| Arena, iki oyuncu, takım canı, bomba | 16/16, 15/15, 10/10, 17/17 |
| Maç ekranı (844), çentik, HIZ/KOŞ, sesler | 39/39, 12/12, 7/7, 20/20 |
| Bilgisayar | Testler birlikte çalışırken 29/34, tek başına 34/34 |
| Yük: 4 maç, 100 gerçek + 300 bot | Takılma 0. Maç başına işlemci: bir çekirdeğin %7,5'i → %10,4'ü |

Gerçek telefonda deneme yapılmadı. Bütün düğmelere basma taraması bu sürümde tekrarlanmadı.

## Sürüm 37

| Test | Sonuç |
|---|---|
| Sunucu: birim, hatalar, sıra, bozuk veri | 9/9, 9/9, 5/5, 10/10 |
| Ajans | 94/94 |
| Şans sandığı: birim (200 bin çekiliş dahil), tarayıcı, Kum Kale, ekran boyları | 256/256, 20/20, 13/13, 27/27 |
| Lobi: yerleşim, iki kişi, eşleştirme, maça geçiş, kopma | 15/15, 35/35, 12/12, 5/5, 5/5 |
| Nişangâh 8 silahta; çanta ve otomatik toplama | 8/8, 14/14 |
| Gündüz, HIZ/KOŞ, kare harita, ayrılma onayı | 15/15 |
| HIZ ve KOŞ, gerçek dokunma olayları | 7/7 |
| Yetkili hesap kartı | 13/13 |
| İki oyuncu: hareketler; can çubuğu ve ilk yardım; bomba | 15/15, 10/10, 17/17 |
| Maç ekranı (844 ve 667) | 39/39, 39/39 |
| Arena, bilgisayar, çentik | 16/16, 34/34, 12/12 |
| Bütün düğmelere basma (667×375) | 0 sayfa hatası |

Gerçek telefonda deneme yapılmadı. Mikrofon simgesi gerçek sesle değil, taklit edilen "konuşuyor" bilgisiyle denendi. Büyük maçta kazanılan UC yalnız birim testinde denendi.

## Sürüm 36

| Test | Sonuç |
|---|---|
| Sunucu: birim, hatalar, sıra, bozuk veri | 9/9, 9/9, 5/5, 10/10 |
| Genel sıralama birim | 6/6 |
| Ajans | 94/94 |
| Lobi: at, devret, davet, isim | 40/40 |
| Lobi yerleşimi, 4 kişi, 640×300 – 1280×720 | çakışma yok |
| KOŞ butonu, gerçek dokunma olayları | 7/7 |
| Telefon ölçümü: sunucu ve maç içi | 4/4, 3/3 |
| Maç ekranı (844 ve 667) | 39/39, 39/39 |
| İki oyuncu, iki oyuncu bomba, bomba, çark | 15/15, 17/17, 15/15, 10/10 |
| Arena, bilgisayar, çentik, sesli konuşma | 17/17, 35/35, 12/12, 20/20 |
| Bütün düğmelere basma (667×375 ve 1280×720) | 0 sayfa hatası |

Kadın karakterde yeni koşu duruşu ayrıca görüntülenmedi. Gerçek telefonda deneme yapılmadı.

## Sürüm 35

| Test | Sonuç |
|---|---|
| Sunucu: birim, hatalar, sıra | 9/9, 9/9, 5/5 |
| Sunucu: bozuk veri, yedek | 10/10, 13/13 |
| Ajans, ajans puanı | 94/94, 13/13 |
| Aşırı yük koruması ve ikinci sunucu | 21/21 |
| Yük: 10 → 2.000 oyuncu | bkz. PERFORMANCE_REPORT.md |
| Maç ekranı (844 ve 667) | 39/39, 39/39 |
| Bilgisayar ayarları, çentikli ekran | 35/35, 12/12 |
| Arena, ses | 17/17, 20/20 |
| Bomba (tek), bomba (iki oyuncu) | 15/15 ve 3/3, 17/17 |
| Hareket çarkı | 10/10 |
| İki oyuncu | 15/15 |
| Dolarken uzayan bekleme | 6/6 |
| 20 maç bellek | 9/10. JS belleği, doku, sahne, ses ve dinleyici artmıyor; geometri sayısı 11. maçta 111'e çıkıp 20. maça kadar aynı kalıyor, yani sınırsız büyüme yok; testin eşiğini aştığı için madde kaldı sayılıyor |
| Bütün düğmelere basma (667×375 ve 1280×720) | 0 sayfa hatası; profil envanterinde iki uzun kıyafet adı kısaltılıyor |
| Silah tutuşu | 6 karakter, 528 durum, en çok 9,8 mm |
| Kötü hat benzetimi | 4 hattan 3'ü sınırın içinde; çok kötü hatta hâlâ sıçrama var |
| Grafik düzeyleri | 14/15; kalan madde (çözünürlük artışı) 3x telefon ekranında ayrıca denendi ve geçti |
| Dayanıklılık (300 oyuncu, 60 dakika) | 0 takılma, 0 kopma, 0 hata satırı, bellek son 20 dakikada 1.297 MB'de sabit |
| Unity | Üç proje derlendi, Editor'de çalıştırılmadı |

## Sürüm 34 (tekrarlanmayanlar için)

### Sunucu

| Test | Sonuç |
|---|---|
| Birim | 9/9 |
| Düzeltilen hatalar | 9/9 |
| Rastgele bozuk veri | 3 × 10/10, ayrıca 82 maçta 0 hata |
| Arka arkaya 62 maç | 12/12 |
| Eşleştirme sırası | 5/5 |
| Günlük yedek | 13/13 |
| Kurulum ve geri dönüş (benzetim) | 27/27 ve 25/25 |
| Ajans | 94/94 |
| Ajans puanı | 13/13 |
| Rütbe | 61/61 |
| Lobi | 29/29 |
| Yumruk ve sandık | 19/20 |

Yumruk testinde kalan tek madde (sandık deseni önceliği) önceki sürümde de kalıyordu.

### Oyun

| Test | Sonuç |
|---|---|
| Bütün düğmelere basma (667×375, 844×390, 1280×720) | 1.336 basış, 0 sayfa hatası, ölü düğme yok |
| Maç ekranı | 844: 39/39, 667: 38/38 |
| Bilgisayar tuşları ve ayarları | 35/35 |
| Çentikli ekran | 12/12 |
| Ekran hızı (60–144 Hz) | 52/52 |
| Dürbün | 64/64 |
| Jiroskop yönleri | 96/96 (benzetim) |
| Ajans ekranı | 32/32 |
| Bomba (dokunuşla) | 12/12 |
| Bomba, sis ve eğilme, iki oyuncu | 17/17 |
| Hareketler, iki oyuncu | 14/14 |
| Hareket çarkı | 10/10 (iki telefon boyunda) |
| Eller silahta | 528 durum, en çok 9,8 mm |
| Güncelleme ve kaynak paketi | 64/64 ve 24/24 |
| Windows kabuğu (Linux'ta) | 22/22, eski kabukla 7/7 |
| Arena 8'e 8 | 17/17 |
| Beş parmak | 16/16 (yeni Hareketler düğmesi bu testin dışında) |
| Ses aktarma / LiveKit | 20/20 ve 24/24 |
| İki oyuncu, maçın tamamı | 23/23 |
| Araca binme görüntüsü | 3/3 |
| 10 maç bellek | 9/10 (geometri artışı, bkz. PERFORMANCE_REPORT.md) |
| Grafik düzeyleri | 32/32 |

Bu testlerin bir kısmı son hareket ve bomba değişikliklerinden önce koştu. Değişiklikten sonra maç ekranı (844), iki oyuncu, araca binme, bomba, çark ve sunucu testleri yeniden geçti.

## Denenmeyenler

- Gerçek iPhone, Android telefon ve Windows bilgisayar.
- Gerçek telefonda mikrofon, titreşim, jiroskop ve ısınma.
- Telefonda 60 dakikalık kesintisiz oyun; sunucuda 3 ve 24 saatlik dayanıklılık.
- Gerçek sistemde LiveKit kurulumu ve Docker derlemesi.
- Unity Editor: kod yalnızca derlendi.

## İmzalama

- APK sabit anahtarla imzalı; eski sürümün üstüne kurulur.
- iOS sertifikası olmadığı için IPA imzasız.
- Windows sertifikası olmadığı için EXE imzasız; Windows uyarı gösterebilir.

## 150.0-1 (2026-12-29)
- Sunucu RP: 184 geçti. Rütbe sezonu ve maç UC sınamaları geçti.
- Gerçek sunucu + gerçek tarayıcı: RP ekranı (açılış, satın alma, toplu alma, önizleme, araba kalkışı, KULLAN), iki oyunculu lobi ve maç, Buz Perisi iki oyunculu maç (hak denetimi, öteki ekranda görünüş, eldiven, 1. şahıs, ateş) geçti.
- Gerçek iPhone ve Android'de test edilmedi.

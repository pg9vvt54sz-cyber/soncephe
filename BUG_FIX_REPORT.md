# SON CEPHE – Hata düzeltme raporu

Testler bulut bilgisayarında yapıldı; gerçek telefonda ve gerçek VPS'te denenmedi.

## Sürüm 51

| Hata | Neden | Düzeltme |
|---|---|---|
| "Odadan at" ve "Lobiyi devret" iki dokunuş istiyordu | Yanlış dokunuşa karşı ikinci onay vardı | İlk dokunuşta yapılır, sonucu yazıyla bildirilir |
| Fatih çerçevesi takılıyken profil resmindeki S1 plakası bozuk duruyordu | Plaka küçük resimde yerine oturmuyordu | Plaka yeniden yerleştirildi; üç oyunculu denemede 12/12 |
| Nişangâhın çizgileri birleşik görünüyordu | Çizgiler arasındaki boşluk küçük ekranda kayboluyordu | Dört ayrı ince çizgi, aralarında sabit en az boşluk |
| Botlar evlerin içinde ve duvar dibinde takılıyordu | Üst katlar ve merdivenler yol ağında yoktu | Merdiven, pencere ve tünel yol ağına eklendi; 5 saniyeden uzun takılma iki maçta 334 → 37 ve 178 → 9 |
| Silahla koşarken sol el silahtan ayrılıyordu | Koşu sarsıntısında silah tek karede 7 cm'ye kadar kayıyor, sol el yetişemiyordu | Kayma yumuşatıldı, kısa kollu karakterde silah omza birkaç mm–cm yaklaşır; en kötü silahta sapma 46–55 mm'den 6–22 mm'ye indi |
| Bıçak vuruşu bitince karakter tek karede eski duruşa atlıyordu | Vuruştan duruşa geçiş kesikti | Geçiş yumuşatıldı; tek karedeki en büyük sıçrama sağ vuruşta 10–16° → 3–6°, solda 15–23° → 7–10°, ağır saplamada 20–21° → 3° |
| Suya dalarken gövde yukarı aşağı zıplıyor, baş aniden dönüyordu | Dalış kaydı yüzme duruşuna farklı yükseklikte bağlanıyordu | Kalça sıçraması 83 cm → en çok 6 cm, başın tek karedeki dönüşü 58° → 19° |
| Helikopter yamaca inince gövdesi yaklaşık 1,5 m havada kalıyordu | Araç düz duruyor, kuyruğu yamaca değince iniş duruyordu | Üç teker yere basar, gövde eğime yatar; 10 yerde teker boşluğu en çok 9 cm. Yumuşak iniş artık can götürmez |
| Araçta Korna butonu ilk yardım kutusuna değiyordu | Kısa ekran için ayrı yer verilmemişti | 15 araç durumu, iki ekran boyunda çakışma 0 |
| Kaya, köpek ve enkaz modelleri uzakta da tam ayrıntılı çiziliyordu | Ayrıntı düzeyleri yoktu | Üç ayrıntı düzeyi; Yeşil Vadi'de en yüksek düzeyde 415 bin → 268 bin üçgen |

## Sürüm 50

- Asker yere yatınca sırtından uzun bir diken çıkıyordu: modeldeki üç nokta, hiç oynamayan artık bir kemiğe bağlıydı. Model yüklenirken bu bağ kaldırılıyor (`kemik.js`). Hata 49'da da vardı.
- Yeni keskin nişancılar geliştirilirken kafadan tek mermide öldürüyordu; istenen kural geri kondu: yalnız AWM tek mermi, Kar98 ve M24 her yerden iki mermi (istemci + sunucu, testli).
- Dört ortak desen 13 silahta birebir aynıydı; listeden kalktı, her silah kendi desenleriyle kaldı.
- Uygulama yeniden açılınca lobideki takım kayboluyordu; takım kodu cihazda tutulup bağlantı kurulunca yeniden katılınıyor (iki oyunculu testle doğrulandı).
- Çömelme yürüyüşünde de ayak sesi çalınıyordu.
- Göz butonu bazı ekranlarda mini haritanın ve nişan düğmesinin üstüne biniyordu; mikrofonun altına taşındı.
- Takımda hazır olmayan biri varken lider maçı ancak üçüncü dokunuşta başlatabiliyordu (harita paketi denetimi onayı siliyordu).
- Ölen askerin sırtındaki tüfek ve belindeki tabanca, gövde düşerken havada kalıyordu (`kavrama.js`).
- Animasyon ölçümünde bulunanlar (önce → sonra): yatınca ayak yerin altında 58 → 6 cm, kalkarken 27 → 3 cm, inişte 13 → 3 cm; silah değiştirirken sağ el 138° → 19°, içerken 116° → 17°, sola eğilirken ön kol 102° → 1°, geri yürürken diz 48° → 11°, silahsız sürünme 86° → 5°, yaralı sürünme 99° → 25°, tırmanma 104° → 23°, ilk yardım 83° → 18° sıçrama.
- Sunucu güvenliği: yavaş ateş eden silahlarda birikmiş atış hakkı en çok üç; kapıyı açanın kimliği yalnız kendi takımına gider; araca inip binerek görünüm iletisi yağdırılamaz; takım odasında JavaScript iç adları süzülür; şoför değişince turbo izi söner; bozuk sohbet ve bildirim mesajları geri çevrilir; beğeni ve hediye bildiriminde isimdeki `&` ve `<` güvenli yazılır.

## Sürüm 49

- Kasma (iPhone, Ultra HD): sürüm 48'in telefon ölçümünde Yeşil Vadi'de 24–35 kare/sn; oyunun kare işi yalnız 4,4–6,9 ms, çözünürlük oranı hep 2. Ultra HD hiç kısılmıyordu. Artık kare hızı düşünce en çok 1,6 orana iner (benzetimde 28 → 44 kare/sn; işlemci sınırında tam çözünürlüğe döner). Telefonda ölçülmedi.
- Ağaç gövdeleri büyük haritalarda çarpışmasızdı; artık oyuncu, bot, mermi ve kamera için katı.
- Karakterin eli, ayağı ve silahı ince duvardan öbür yana çıkıyordu; duvara yakınken geri çekiliyor (`uzuv.js`).
- Camdan sarkarak ateş eden yolcunun bir ayağı aracın dışında kalıyordu.
- Araçta iyileşme butonu çalışmıyordu; şoför ve yolcu için açıldı.
- Hareketler çarkı açıkken bütün ekranı örtüyor, öteki butonlara basılamıyordu; artık basılan buton çalışır ve çark kapanır (`jest.js`).
- Envanterde desen listesinden çıkınca başlıkta eski silahın adı kalıyordu.
- 568–640 piksel genişlikteki ekranlarda lobinin alt sıra yazıları kesiliyordu.
- Araç görünümü listesinde bütün araçlar bir arada çıkıyordu; artık yalnız binilen aracın kendi görünümleri var.
- Üçüncü şahısta aracın dışında görünen siyah iç parçalar artık yalnız birinci şahısta çiziliyor.
- Uçaktan atlarken paketi geciken oyuncuyu sunucu uçağa geri çekebiliyordu; atlama yeri artık uçağın son 4 saniyede geçtiği yoldan bulunuyor.
- Yokuş ve zıplama arka arkaya geldiğinde dürüst oyuncu çok nadiren geri çekiliyordu; yükselme payı genişletildi (uçma sınırı aynı).
- Büyük harita açıkken atlama geri sayımı takım satırındaki TAKİP yazısının üstüne geliyordu.
- Derin iç içe geçmiş bir ileti, aynı maçtaki başkalarının iletilerini düşürebiliyordu (`denetim.js`, `server.js`).
- Test düzeni: eski regresyon testlerinin bir bölümü (bilgisayar, görme, çentik, lobi, mesaj/takip, arena, oda) sayfaları 45.0-1 paketinden açıyordu. Bu yüzden 46–48 için yazılan bazı regresyon sonuçları o sürümlerin istemcisini denetlememişti. Testler artık derlenen pakete bağlı ve 49 paketiyle yeniden çalıştırıldı.

## Sürüm 48

- Kasma: iPhone ölçümünde sabit hesabın süresi maç boyunca değişmedi (0,63–0,81 ms), oyunun kare işi 3–6 ms. Yani telefon işlemcisi yavaşlamıyor; sınır büyük olasılıkla ekran kartında. HD'de 53 → 39, Ultra HD'de 31–38 kare/sn.
- Uyarlamalı çözünürlük, çözünürlüğü yalnız %10 kısıp kazanç göremeyince 1–8 dakika vazgeçiyordu. Artık karar en az %19 kısıldıktan sonra veriliyor (benzetimde ağır yükte 30 → 42 kare/sn; telefonda ölçülmedi).

## Sürüm 47

- Görüntü stili: uygulayan satır bir açıklamanın içinde kalmıştı, 43'ten beri çalışmıyordu.
- Maç ilerledikçe ağırlaşma: 4 dakikalık yoğun oyundan sonra bilgisayarda kare işi 5,7 → 7,3 ms (40 kişi yakındayken). Telefonda görülen 4 kat artışı açıklayan bir birikme bulunmadı. Telefonun ısınıp yavaşladığını ayırmak için ölçümlere sabit bir hesabın süresi (`hiz`) ve maçın kaçıncı saniyesi (`mac`) eklendi.

## Sürüm 46

- iPhone yatayda çentik payını iki yana da verir; menüler bu payı iki yanda da kullandığı için boşluk kalıyordu. Çentiğin hangi yanda olduğu telefonun yönünden bulunuyor (`kenar.js`, `stil46.css`).
- Büyük haritanın fotoğraf gökyüzü maç bitince sahneden kaldırılmıyordu; lobi kurulurken kaldırılıyor.

## Sürüm 45

| Hata | Düzeltme |
|---|---|
| Güncelleme maçtakileri bekliyor ya da atıyordu | Yeni süreç açılır, maçlar ve bağlantılar ona devredilir (`kok.js`, `devir.js`) |
| Maç bitip lobiye dönünce güncelleme uyarısı çıkıyordu | Yalnız uygulama yeniden açılınca gösterilir (`surum.js`) |
| Ölünce sesli konuşma kapanıyordu | Ses oturumu maç bitene dek açık kalır (`sesag.js`) |
| Takip butonları satırın dışında kalınca basılmıyordu | Satır taşması düzeltildi (`stil45.css`) |
| Haritada uçak gittikten sonra çizgisi kalıyordu | Çizgi yalnız uçak varken çizilir (`rota.js`) |

## Sürüm 44

| Hata | Düzeltme |
|---|---|
| Botlar gerçek oyuncudan hızlı hareket ediyordu | Yürüme, koşma ve yana kaçma hızları düşürüldü (`bot.js`) |
| Paraşütle inerken mini haritada alan çizgisi seçilmiyordu | Kalın, kenarlı çizgi ve yüksekliğe göre açılan mini harita (`bolgeciz.js`, `rota.js`) |
| Art arda maçlarda uçak benzer yoldan geçebiliyordu | Son üç uçuştan en az 25° farklı yön (`mac.js`) |
| Takip edince sol üstteki satır yana kayıyordu | Satır sabitlendi (`takip.js`, `stil44.css`) |
| Hiç yazışılmayan arkadaşlar özel mesaj listesinde görünüyordu | Yalnız yazışması olanlar listelenir (`sosyal.js`) |
| Docker kurulumu yalnız `server.js` dosyasını kopyalıyordu | Bütün sunucu dosyaları kopyalanır (`Dockerfile`; Docker'da denenmedi) |

## Sürüm 43

| Hata | Düzeltme |
|---|---|
| Aynı yerde birkaç kişi ölünce yalnız açılan sandığın eşyası görünüyordu | Uzanılabilen bütün sandıklar aynı pencerede (`sandik.js`) |
| Elde M416 varken yerdeki M416 yalnız mermi veriyordu | İkinci silah olarak alınır, durumu ayrı tutulur (`ikiz.js`) |
| Namluda boncuk gibi yuvarlak ışık çıkıyordu | Yönlü alev ve uçan mermi izi (`ates.js`) |
| Birinci şahısta mermi izi ekranın altından geliyordu | İz namlunun önünden başlar (`game.js`) |
| Takım arkadaşının mermi izi arkasına doğru gidiyordu | Yön düzeltildi; iki oyuncuyla denendi (`game.js`) |
| Hızlı gitmek için çubuğu sonuna kadar itmek gerekiyordu | Eşik ve hız eğrisi değişti (`game.js`) |

## Sürüm 42

| Hata | Düzeltme |
|---|---|
| Namlu düşmanın yanındaki boşluğa bakarken de vuruyordu (geniş silindir + nişan yardımı) | Vurma alanı çizilen kemiklere bağlı kapsüller (`isabet.js`); nişan yardımı kaldırıldı |
| Bayılan (yerde yatan) düşman vurulamıyordu: vurma alanı ayakta duruyormuş gibi kalıyordu | Aynı kapsüller yatan gövdeyi izler |
| Takılı dürbün başka silaha sürüklenemiyordu, önce çıkarmak gerekiyordu | Takılı parça her yöne sürüklenir (`canta.js`, `durbuncanta.js`) |
| Çanta sırtta 90° yan duruyor, askıları boşa bakıyordu | Yeni model, ölçülmüş askı yolu (`esya3d.js`) |
| Silah eldeyken çubuk sona dayansa da hızlı koşu açılmıyordu | Çubuk ileri sonda ya da KOŞ basılıyken açılır (`game.js`) |

## Sürüm 38

| Hata | Düzeltme |
|---|---|
| Yeşil Vadi'de bekleme alanı "deniz" sayılıyordu: karakter pistte yüzüyor, 1,3 metre yere batıyordu | Kıyı hesabı yalnız haritanın içinde yapılır (`game.js`) |
| 60 Hz iPhone ekranı 67–72 Hz sanılıyordu; otomatik grafik ulaşılamayacak bir hedefe göre kaliteyi düşürüyordu | Kare zamanlarının ekran adımlarına oturması aranır (`duzey.js`) |
| Görme katmanı ekran boyu bir tuvali saniyede 30 kez silip çiziyordu | Can çubukları ve daire küçük öğeler oldu (`gorme.js`) |
| Pusulanın gölgeli yazıları her karede yeniden çiziliyordu | Şerit bir kez çizilir, sonra kaydırılır (`pusula.js`) |
| Görünmeyen saat yazısı her karede, sayaçlar değişmese de saniyede 10 kez yeniden yazılıyordu | Saat yazısı kalktı, sayaçlar yalnız değişince yazılır |

## Sürüm 37

| Hata | Düzeltme |
|---|---|
| Ağ, oyunla aynı iş parçacığındaydı; ağır karede paketler bekliyor, MS olduğundan yüksek görünüyordu | Bağlantı ayrı iş parçacığında (`web/ws-isci.js`) |
| Takım listesindeki can çubuğu kutunun dışında kalıp görünmüyordu | Satır düzeni düzeltildi |
| Araç kamerası alçaktı, araba yolu kapatıyordu | Yükseltildi; sürücü gözü cama yaklaştırıldı (`arac.js`) |
| Çantadan çapraz sürükleme algılanmıyordu, atılan eşya hemen geri toplanıyordu | Algılama genişletildi, elle atılan 30 saniye toplanmaz |
| Başkasının üstündeki kıyafetin sahibine ait olduğu sunucuda denetlenmiyordu | Denetleniyor |

## Sürüm 36

| Hata | Düzeltme |
|---|---|
| Gündüz sönük duran 4 sokak lambası, fener ve namlu ışığı her pikselde hesaplanıyordu | Sönük ve menzil dışı ışık atlanıyor (`web/isik.js`) |
| Güneşe arkası dönük yüzeylerde gölge haritası boşuna okunuyordu | Okuma atlanıyor |
| Otomatik grafik, çözünürlüğü telefonda belli bir sınırın altına indiremiyordu | Sınır düşürüldü |
| Ekran boyutu değişince lobideki karakterler ve isimler eski yerinde kalıyordu | Lobi kamerası yeniden hesaplanıyor |
| Silahla koşu gereğinden hızlıydı; çubuğu yukarı çekmek hızlı koşuya kilitliyordu | Hız ayrıldı, silahlıyken kilit yalnız KOŞ butonunda |
| 4 kişilik lobide isimler butonların üstüne biniyordu | Yerleşim ekran boyutuna göre ayarlandı |

## Sürüm 35

| Sorun | Düzeltme | Kanıt |
|---|---|---|
| 4 çekirdekte en çok 12 maç açılıyordu, 1.000 oyuncu sığmıyordu | Sınır işlemci ve belleğe göre hesaplanıyor (56 maç), gerçek yükü izleyen koruma var | 1.000 oyuncu, 26 maç, 0 takılma |
| Koruma tek maçta bile oyuncuyu sıraya alabilirdi (yedek ya da derleme işlemciyi doldurunca) | Yalnız maç sayısı çekirdek sayısına ulaşınca devreye giriyor | 21/21 |
| Elenip yeniden giren oyuncular az kişili maçlar açtırıyor, sunucu 300 oyuncuyla doluyordu | Sunucunun maç yeri %40'ı geçince yeni maç 40 yerine en çok 80 saniye bekleyip daha çok oyuncu toplar | 6/6 |
| Birinci şahıs kolları yeniden kurulunca eski kopya bellekte kalıyordu | Eski kopya siliniyor | Maç ekranı 39/39, bomba 15/15; kazanılan bellek ayrıca ölçülmedi |
| İkinci maç sunucusu kendi kurallarıyla çalışıyordu | Kurallar ana sunucudan geliyor, farklı oyun sürümü reddediliyor | 21/21 |
| Zayıf hatta karşı oyuncu donup sıçrıyordu | Geciken paketten sonra yumuşak yetişiyor | Zayıf 4G'de donuk kare %3,19 → %0,46 |
| Gölge ve dürbün çiziminde aynı malzeme karede 36 kez yeniden seçiliyordu | Ayrı malzemeler | 36 → 4 |
| Uzaktaki karakterlerin parmakları da hesaplanıyordu | 60 pikselin altında hesaplanmıyor, yakında aynı | Gövde farkı 0 |
| Mermi yolu ve sokak lambaları her karede gereksiz bellek ayırıyordu | Kaldırıldı | 501 → 312 KB/kare |

O gün açık kalanlar: kafadan vuruş, dikey hız, kilitli kıyafet ve duvar arkasından bıçak denetimi (dördü de sonraki sürümlerde sunucuda kapandı); "Zıpla" düğmesi üç koşuda bir kez kaçtı. Hareketli kapı, fizikli düşme ve dalma yok.

## Sürüm 34

Hatalar önem sırasıyla yazıldı. "Önce / sonra" sütunu aynı testin düzeltmeden önceki ve sonraki sonucudur.

## Yüksek önem

| Hata | Düzeltme | Önce / sonra |
|---|---|---|
| Sunucudaki hesap klasörü (şifre özetleri) diğer kullanıcılarca okunabiliyordu | Klasör yalnız oyunun kendi kullanıcısına açık | Kurulum testi geçti |
| Aynı anda yollanan isteklerle giriş ve kod deneme sınırı aşılıyordu | Sınır istek başlarken sayılıyor | 80 denemenin 80'i geçiyordu, şimdi 6'sı |
| Alınmamış eşya yere atılarak çoğaltılabiliyordu | Sunucu yalnız gerçekten taşınan eşyayı kabul ediyor | Hata testi 0/9, şimdi 9/9 |
| Yanıtları okumayan bir bağlantı sunucu belleğini şişiriyordu | 4 MB birikince bağlantı kesiliyor | Hata testi 0/9, şimdi 9/9 |
| Maç kurulurken kopan oyuncu maçta hayalet olarak kalıyordu | Kopan oyuncu maça alınmıyor | Hata testi 0/9, şimdi 9/9 |
| İki kare arasında basılıp bırakılan ateş yutuluyordu | Basış bir kare bekletiliyor | HUD testi 34/38, şimdi 38/38 |

## Orta önem

| Hata | Düzeltme |
|---|---|
| Bomba butona basınca hemen atılıyordu | Bomba ele geliyor, yalnız ateş bırakılınca atılıyor, çarpıyla iptal ediliyor |
| Koşarken ve depar atarken ayak kayıyordu | Basan ayak yere kilitli (koşuda 23,6 cm'den 0,2 cm'ye) |
| Merdivende ayak basamağa giriyordu | Her ayak kendi basamağına basıyor (karelerin %25'inden %0,5'ine) |
| Sağa ve sola eğilince bütün gövde ayaklarla birlikte yatıyordu, karşı oyuncu bunu görmüyordu | Belden eğiliyor, ayaklar yerinde, karşı oyuncu da görüyor |
| Silahsız çömelirken gövde öne çöküyordu | Gövde dik |
| 120 Hz ekran açılışta 60 Hz sanılıyordu, 144 Hz ekranda 120 sınırı işlemiyordu | Ölçüm yükleme bitince yapılıyor (benzetim 52/52) |
| Her aracın direksiyon mili ekran kartı belleğinde ayrı kopya bırakıyordu | 12 araç tek kopyayı paylaşıyor |
| Bozulan oyuncu dosyası hesapları kaybettirebilirdi | Bozuk dosya ayrı saklanıyor, her gece yedek alınıyor (13/13) |
| Docker kurulumunda bir dosya eksikti | Eklendi (Docker derlemesi denenmedi) |

## Düşük önem (ekranlar)

- "Görüş açısı" ayarı çalışmıyordu. Kaldırıldı.
- Profildeki ENVANTER levhası dokunuş almıyordu.
- Arkadaş kartında rütbe simgesi adın ilk harfini örtüyordu.
- Karakter kartlarının ikinci sırası kesikti, grafik kartları sıkışıktı.
- Maçta ses kanalı seçimi fener düğmesiyle karışıyordu.
- Büyük haritanın düğmeleri telefon çentiğinin altında kalıyordu.
- Bilgisayarda "telefonunda" yazan metinler düzeltildi.

## Bilinen ve açık kalan

- (Sonraki sürümlerde kapandı: kafa vuruşunun, dikey hızın, kilitli kıyafetin ve bıçak ile kurban arasındaki duvarın sunucuda denetlenmesi.)
- Hafif koşuya kalkarken ayak en çok 11,7 cm kayabiliyor.
- Zıpla düğmesi üç denemenin birinde algılanmadı, sonraki ikisinde geçti. Nedeni bulunamadı.

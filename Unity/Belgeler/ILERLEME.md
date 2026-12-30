# Unity 6 geçişi: ilerleme

Kesilen iş buradan sürer. Tam özellik listesi: `GECIS_LISTESI.md`. Aktarım araçları: `Unity/Tools/Aktarim/BENIOKU.md`.
Durum sözcükleri: **Tamam** = yazıldı ve bu ortamda yapılabilen bütün denetimlerden geçti; Unity'de ya da telefonda çalıştığı anlamına GELMEZ.

Kaynak web sürümü: 150.0-1 (`d289c1c`). Son başarılı Unity derlemesi: Android #5 (29.12.2026; yeni içerik o pakette yok).

## Devam et
Kullanıcı yalnız "Devam et" dediğinde ya da zamanlanmış görev çalıştığında:
1. İş kolları hâlâ çalışıyorsa yenisini başlatma. Çalışmıyorsa 2'den sürdür.
2. `git fetch && git switch unity-migration && git pull`, sonra `Unity/Tools/Devam/devam_kur.sh <geçici klasör S>`: derleyici, web kaynağı ve yarım kolların son hâli (GitHub'daki `calisma/<kol>` dalları) kurulur.
3. Aşağıdaki tabloda bitmemiş her kol için bir ajan aç: yönergesi `Unity/Tools/Devam/kollar/<kol>.md`, ortak kurallar `S/ORTAK.md`. Ajana "yarım işin `S/is/<kol>` içinde; git günlüğüne bak, biteni yineleme" de.
4. Otomatik kaydı aç: `Unity/Tools/Devam/kaydet.sh S 115` (arka planda; 10 dakikada bir, commit edilmemiş dosyalar dahil).
5. Biten kolu unity-migration'a birleştir, denetle, gönder, bu dosyayı güncelle. Sonra "Sıradaki işlem".

**Aynı dalda başka bir çalışma da commit atıyor** (son: `0e5f03d`). Her göndermeden önce `git fetch` + birleştirme yapılır, zorla gönderilmez; o çalışmanın yazdığı araç yeniden yazılmaz.

## İş kollarının son durumu
<!-- DURUM -->
Güncelleme: 29.12.2026 16:26 UTC, unity-migration `e1f9660` üstünde. Ayrıntı: `git log calisma/<kol>`.

| Kol | Kapsam | Durum | Son commit | Değişen dosyalar | Ara kayıt (calisma/) |
|---|---|---|---|---|---|
| acilis | İlk açılış ve Eğitim yolu incelemesi | Birleşti | | | |
| agtest | Bomba araştırması, ağ testleri, LiveKit | Birleşti | | | |
| catisma | Ateş, hasar, bomba, eşya, efekt | Birleşti | | | |
| doku | Araç lastiği kabartması düzeltmesi | Birleşti | | | |
| harita | Beş harita ve sunucuyla aynı çarpışma | Birleşti | | | |
| hud | Maç içi göstergeler ve ekranlar | Birleşti | | | |
| insa | Bulut derleme zinciri incelemesi | Birleşti | | | |
| karakter | Karakterler, kıyafetler, kumaş, köpek | Birleşti | | | |
| lobi | Arayüz çekirdeği, giriş, lobi, envanter, RP | Birleşti | | | |
| oyun | Sahne bağlantıları ve bütün akış | Birleşti | | | |
| surus | Araç, uçak, paraşüt, ağır silah | Birleşti | | | |
<!-- /DURUM -->

## Sahne bağlantıları
Bütün bağlantıların kodu yazıldı. Sahneler (`Web_Acilis` ilk, `Web_Lobi`, `Web_Mac`) derleme sırasında bulutta üretilir; **Unity'de henüz hiç üretilmedi ve çalıştırılmadı.** Eski akışa dönüş: `SCOyunAyar.YeniAkis = false`.
| Bağlantı | Kod | Sınama |
|---|---|---|
| Açılış → içerik, ayarlar, giriş ekranı → lobi | Var | Akış geliştirme sunucusunda geçti |
| Lobi → eşleşme → yükleme → maç → sonuç → lobi | Var | Ambar, Çanakkale ve Kum Kale (8 el, kopma ve dönüş) geçti: 65/65, sahnenin yerinde kukla |
| Karakter, silah, IK, kamera, uzak oyuncular, araç, kapı, göstergeler | Var | Yalnız ayrı parçaların mantık sınamaları |
| Çevrim dışı Eğitim | Var | Doğuş, hareket, araç/hedef/masa yerleri motorsuz sınandı (27/27); açılış hatasında Türkçe hata ekranı var |

## Sıradaki işlem
1. iOS #2 imzada durdu (profil "Xcode managed"). Yeni yol yazıldı: `GITHUB_DERLEME.md` → "GEÇERLİ YOL". `unity-xcode-ipa.yml` izinle `main`e kondu. Bekleyen: kullanıcının Mac kotası denetimi (iOS #2: 12 dk 5 sn), Unity hizmet hesabı anahtarı, GitHub anahtarı, `SC_ZIP_PAROLA` ve iOS alanları, sonra yeni iOS derlemesi (IPA işi kendiliğinden başlar). iOS #4'te aktarım panel alanına bağlı olduğu için atlandı; artık kod kendisi çalıştırıyor. #6 ve #7'de ön denetim geçti, IPA işi gelmedi: Unity günlüğü gerekiyor. Android'in yeni içerikle derlenmesi de kullanıcıda. Sonuç gelince düzelt.
2. Paket çıkarsa telefonda: açılış, giriş ekranı, çevrim dışı Eğitim (yürü, koş, zıpla, çömel, sürün, silah, 1. şahıs, araç), çık ve yeniden gir. Hata olursa "HATA n" düğmesi → PAYLAŞ.
3. Çevrim içi deneme için ayrı test sunucusu (`Unity/TestSunucusu`, kullanıcı onayıyla).
Kalan küçük işler (ilk Unity görüntüsü görüldükten sonra; görmeden gölgelendirici değiştirilmez): Ada'da güneş parlaması, yüksek çözünürlüklü mini harita, asker sözlerinin ayrı öğesi.

Ön denetim (29.12.2026, `e0e108c`, düzeltilmiş katı denetimle): C# Editor 28/28, Android 21/21, iOS 21/21; GitHub denetimi başarılı; .meta 3351/0 sorun, kaynak denetimi 0 sorun, Windows yol/ad denetimi temiz.

## Hatalar
| Hata | Durum |
|---|---|
| Android #3 ve #4 derleme hataları | Düzeltildi (`GECIS_DURUMU.md`) |
| 12 araçta lastik kabartması ters görünecekti | Düzeltildi, araçlar yeniden döküldü; silah ve eşyalarda bu hata yoktu |
| Ağ sınamasında bomba patladı ama hasar vermedi | **Düzeltildi.** Neden: Unity istemcisi başlangıçta oyuncunun yüksekliğini 0 bildiriyordu; sunucu oyuncuyu yerin altında sayıyor, arazi patlamayı kesiyordu. Sunucu doğru hesaplıyor. 2720 mesafe/siper/duruş ölçümü doğru, eski senaryo 42/42 (`AG_TESTLERI.md`) |
| Bulut derlemesi incelemesi: pakete giremeyen dosyalar, kapanmayan sahne, atılan sis ve desen verisi, küçülen dokular, iki kez aktarılan arayüz dokuları | Düzeltildi, kalıcı denetimleri eklendi. Unity'de doğrulanmadı. Tahminî APK 600-700 MB. Kalan risk: Windows Micro'nun belleği ("out of memory" görülürse) |
| Füze bir koşuda patladı ama aracı bulmadı | Nedeni bulunamadı, sonraki 11 koşuda yinelenmedi |

## Tamam
| İş | Denetim |
|---|---|
| Aktarım temeli: web oyununu tarayıcıda açıp içeriği oyunun kendi kodundan döken araçlar (`Unity/Tools/Aktarim`) | 6 örnek model döküldü, görüntüsü doğru |
| `.glb` içe aktarıcı, malzeme, Humanoid iskelet ve klip çevirici (`Scripts/Editor/SCWeb*.cs`) | C# derlemesi 36/36 temiz; okuyucu 6 gerçek dosyada koşuldu, 0 hata. İçe aktarmanın kendisi Unity'de denenmedi |
| Gölgelendirici denetimi ve Unity'siz C# mantık testi (`Tools/Derleme/golge_denetimi.py`, `mantik_calistir.py`) | SC_WebLit 36 türev, 0 hata |
| Oyun içi güncelleme: içerik grupları, uzak katalog, kaldığı yerden devam eden indirici, bütünlük denetimi, geri dönüş (`Web/Guncelleme`, `GUNCELLEME.md`) | Gerçek yerel HTTP sunucusuyla 61 denetim, paket planı 36, yayım klasörü 8: 0 hata. Paket üretimi ve telefonda indirme denenmedi |
| Performans altyapısı: 5 grafik düzeyi, renk stilleri, kare bütçesi, havuzlar, ses havuzu, ısınma ve ölçüm kaydı (`Web/Performans`, `PERFORMANS_UNITY.md` 10. bölüm) | Web kodundan üretilen değerlerle 324 denetim, 0 hata. Cihazda FPS, ısı ve bellek ölçülmedi |
| Hareket, animasyon, kamera, dokunmatik, jiroskop, hassasiyet kodları (`Web/Hareket`, `Art/Web/Klip`): 22 klip dosyası | Web koduyla kare kare karşılaştırma geçti: yürüyüş 36.000, kamera 45.600, zıplama 30.970 kare; paylaşım kodu 25/25. IK, Animator geçişleri ve klibin Unity'deki görüntüsü denenmedi; sahneye henüz bağlı değil |
| Karakterler (7 + köpek), 114 kayıtlık kıyafet kataloğu, Buz Perisi, etek kumaşı, eldiven, çanta, taç, kanat, paraşüt deseni, doktor (`Web/Karakter`; ~135 MB) | Web'e karşı sayısal sınamaların hepsi 0 fark; 372 model ve 285 gölgelendirici çeşidi 0 hata; tarayıcıda web'le yan yana bakıldı. Unity'de görülmedi. Bakılacak: gaz maskesi, siyah çanta, doktor önlüğü, paraşüt desenleri, hareket hâlinde kumaş |
| Mağaza ve Ay Yıldız Çantası (`MAGAZA.md`; 30.12.2026) | Sunucu 53, arayüz 22, giydirme karşılaştırması 0 fark; Unity derlemesi ve telefon bekliyor |
| Silahlar, bıçaklar, dürbünler, desenler, sandıklar, araç modelleri, eşyalar, sesler ve denge tabloları (`Web/Silah`, `Web/Arac`, `Web/Esya`, `Web/Ses`; ~220 MB kaynak) | 222 model dosyası okundu, 202 gölgelendirici çeşidi, 589 dosyalık katalog: 0 hata/eksik. Web koduyla sayısal karşılaştırma geçti. Unity'deki görüntü ve ses denenmedi |
| Çatışma: ateş, tepme, hasar, bomba, sis, füze, bıçak, çanta, yağma, ölüm sandığı, dürbünler, efektler, Eğitim poligonu (`Web/Savas`) | Yağma listesi 4 harita × 4 tohumda (79.452 eşya) sunucuyla aynı; geliştirme sunucusunda iki istemciyle 18/18. Bileşenler Unity'de koşmadı. Ağda sınanmadı: füze, araç vurma, yardım sandığı, kaldırma, arena silah seçimi. Çanakkale asker sesleri henüz yok (oyun kolunda) |
| Araç sürüşü (kara, motosiklet, tank, helikopter, uçak), uçaktan atlayış, düşüş, paraşüt, bekleme alanı, havan, obüs, hava saldırısı (`Web/Surus`) | 77 sürüş ölçüsü ve 24 düşüş web ile aynı; ağda 30/30 (yalnız Ada, yalnız Uaz, düz zemin). Ağda sınanmadı: havan, obüs, tank, hava araçları (agtest kolunda). Oyunda görülmedi |
| Maç içi arayüz: düğmeler, düzenleyici, göstergeler, haritalar, çanta, jest çarkı, yazışma, öldürme şeridi, izleme, zafer, sonuç, Kum Kale, Ambar, karargâh, Eğitim (`Web/Arayuz/Mac`) | Kukla veriyle 50/50, geliştirme sunucusunda 12/12 (Kum Kale, Ada, Çanakkale). Web görüntüsüyle yalnız ana maç ekranı ve büyük harita karşılaştırıldı. Dokunma ve görüntü Unity'de denenmedi. Eksik: çantadaki kamuflaj kutusu, sonuç ekranının karakter sahnesi (oyun kolunda) |
| Lobi arayüzü: giriş, lobi, Fatih girişi, envanter, mağaza ve UC, RP (UC ile seviye alma dahil), rütbe, arkadaş, klan, profil, ayarlar; 3B lobi, garaj, rozetler (`Web/Arayuz`) | 2B ekranlar yerel sınama sunucusuna bağlı sınandı; birleşmiş kodda yönetim, UC, klan, profil, RP, rütbe, sosyal, lobi 165/165. Garaj, önizleme ve ayar köprüsünün çalışan sınaması yok. Unity'de görülmedi. Web'den farklar: bilgisayara özel ayarlar, garaj fotoğrafını galeriye kaydetme ve Elif'in saçtığı kelebekler yok |
| Haritalar: Ambar, Kum Kale, Eğitim, Çanakkale, Karayel Adası; çarpışma, parça parça yükleme, su, gök, kapı, cam, bölge duvarı (`Web/Harita`; ~158 MB) | Çarpışma 11 sorgu × 4000 noktada sunucuyla aynı; 658 gölgelendirici çeşidi 0 hata; web çizicisinde yan yana görüntü farkı düşük (en çok Eğitim zemini: biraz bulanık). Unity görüntüsü, FPS ve bellek ölçülmedi. Eksik: Ada'da güneş parlaması (Standard malzemeler), yüksek çözünürlüklü mini harita; Çanakkale siper içi görüntüsü karşılaştırılamadı |
| Sahne bağlantıları: `Web_Acilis` → `Web_Lobi` → `Web_Mac`, sonuç, zafer töreni, kopunca maça dönme, çevrim dışı Eğitim (`Web/Oyun`) | Geliştirme sunucusuna karşı akış 50/50 (Ambar ve Çanakkale; sahnenin yerinde kukla oyuncu). 539 merdiven ve 240 tören yeri sınandı. Kum Kale uçtan uca sınanmadı. Unity'de ve telefonda hiç çalışmadı |
| Ağ istemcisi: hesap, takım, eşleşme, maç, sohbet, klan, RP, UC, şans, rütbe, takım sesi, yeniden bağlanma (`Web/Ag`, `AG_PROTOKOLU.md`) | Yerel geliştirme sunucusunda iki istemciyle 126/126 denetim (birleştirme sonrası iki koşunun birinde bomba hasarı ve ona bağlı iyileşme adımı tutmadı, ikincisi 126/126; nedeni kesinleşmedi, sınama oyuncusunun durduğu yer olabilir); konum paketi, bölge ve ara değer web ile aynı. Araç, kapı, havan, Kum Kale ve Karayel iletileri yazıldı ama henüz koşulmadı; telefonda ve wss ile denenmedi |
| Ayrı test sunucusu yapılandırması (`Unity/TestSunucusu`): ayrı klasör, kullanıcı, veri, 8092/8444 kapıları | Sahte canlı ortamda 20/20; sınırlı ayarlarla Ambar maçı 112/112. **VPS'e kurulmadı, yayında değil** |

## Test bekleyen
- Unity Editor içe aktarması, `SCDenetim`, sahne üretimi, IL2CPP, paket: yalnız Unity Cloud'da görülebilir.
- Telefonda görüntü, dokunma, FPS, ısınma: çalışan bir paket gerekir.

## Engellenen
| İş | Neden | Gereken |
|---|---|---|
| Unity Cloud derleme sonucu | Bu ortamdan günlük okunamıyor. Android #5 başarılı (29.12.2026); paket telefonda denenmedi (`GECIS_DURUMU.md`) | Kullanıcı sonucu ya da günlüğü iletir |
| iPhone IPA | Unity Cloud ücretsiz Apple hesabının profilini imzada kabul etmiyor. ZIP aktarımı ve Mac iş akışı yazıldı, yalnız sahte sunucuyla denendi | Kullanıcı: Unity anahtarı, iOS alanları, Mac dakikası denetimi |
| Uzak içerik dağıtımı | Canlı VPS'e yükleme yapılmayacak | Kullanıcı kararı |
| LiveKit ses (yakın ve herkes kanalı) | Resmî SDK 2.2.0'ın büyük kitaplıkları depoya konmadı (`LIVEKIT.md`: liste, boyut, özet). Bağlayıcı yazıldı ve kapalı; takım sesi sunucu aktarmasıyla çalışacak | Paketin Unity'den eklenmesi (`SC_LIVEKIT`) |
| Unity istemcisinin yayın sunucusu adresi | Bilerek boş; yalnız geliştirme adresi var. Paket bu hâliyle canlı sunucuya bağlanmaz | Test sunucusunun kurulması (`Unity/TestSunucusu/BENIOKU.md`, kullanıcı onayıyla) |

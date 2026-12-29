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
Güncelleme: 29.12.2026 15:25 UTC, unity-migration `9474b6f` üstünde. Ayrıntı: `git log calisma/<kol>`.

| Kol | Kapsam | Durum | Son commit | Değişen dosyalar | Ara kayıt (calisma/) |
|---|---|---|---|---|---|
| agtest | Bomba araştırması, ağ testleri, LiveKit | Sürüyor | 61428f1 Uçağın boyası ve hızı başlangıç iletisinden okunur; ağ sınamaları genişledi | 17: Tools (9), Ag (6), Scripts (1), Belgeler (1) | `a57ec05` 29.12 15:15 |
| catisma | Ateş, hasar, bomba, eşya, efekt | Birleşti | | | |
| doku | Araç lastiği kabartması düzeltmesi | Birleşti | | | |
| harita | Beş harita ve sunucuyla aynı çarpışma | Sürüyor | 835dcdb Harita: ada karşılaştırması ve aktarma belgesi | 947: Veri (446), Dokular (290), Harita (119), Shaders (48), Tools (33), WebHarita (4) | `b16ede1` 29.12 15:15 |
| hud | Maç içi göstergeler ve ekranlar | Birleşti | | | |
| karakter | Karakterler, kıyafetler, kumaş, köpek | Birleşti | | | |
| lobi | Arayüz çekirdeği, giriş, lobi, envanter, RP | Sürüyor | 2553185 Arayüz: lobinin 3B sahnesi (karakter, takım, köpek, hareketler, Fatih girişi) ve envanter vitrini | 1068: Arayuz (772), Tools (253), Resources (36), Arayuz.meta (2), WebArayuz (2), WebArayuz.meta (1) | `6c94816` 29.12 15:15 |
| oyun | Sahne bağlantıları ve bütün akış | Sürüyor | 50f5067 Karargâh kalkanı (görüntü, engel, mermi, bomba), siper duvarı ve dikenli tel tırmanışı, tankın ezdiği  | 134: Tools (45), Arayuz (42), Oyun (30), Savas (4), Belgeler (3), WebOyun (2) | `bc9c32d` 29.12 15:15 |
| surus | Araç, uçak, paraşüt, ağır silah | Birleşti | | | |
<!-- /DURUM -->

## Sahne bağlantıları
**Yeni içerik henüz hiçbir oyun sahnesine bağlı değil.** Bugünkü derleme listesi: eski Lobi ve Sahne_KarakterTest.
| Bağlantı | Durum |
|---|---|
| Açılış → `AgSurucu.Al()`, içerik güncelleme, giriş ekranı | lobi kolunda yazılıyor |
| Lobi sahnesi: karakter, köpek, araç, ekranlar | lobi kolunda; karakter kolunu bekliyor |
| Harita yükleme → `HareketKurucu.Oyuncu/Uzak` | oyun kolunda, başladı |
| Karakter + silah + IK + kamera | oyun kolunda, başladı |
| Ağ maçı → uzak oyuncular, eşya, araç, kapı | oyun kolunda, başladı |
| Maç içi göstergeler → `OyunDurumu` | hud kolunda |
| Maç sonu → lobi | oyun kolunda, başladı |

## Sıradaki işlem
1. harita kolunu birleştir (karakter birleşti). 2. lobi ve agtest kollarını birleştir (catisma, surus ve hud birleşti). 3. **oyun** aşaması: yukarıdaki sahne bağlantılarını kur (giriş → lobi → eşleşme → harita → maç → sonuç → lobi; Eğitim çevrim dışı), derleme listesine yeni sahneleri ekle. 4. Kullanıcıdan Android derlemesi iste.

## Hatalar
| Hata | Durum |
|---|---|
| Android #3 ve #4 derleme hataları | Düzeltildi (`GECIS_DURUMU.md`) |
| 12 araçta lastik kabartması ters görünecekti | Düzeltildi, araçlar yeniden döküldü; silah ve eşyalarda bu hata yoktu |
| Ağ sınamasında bir koşuda bomba patladı ama hasar vermedi | Araştırılıyor (agtest). Sunucunun hasar formülü için ayrı bir sınama depoya eklendi (`mantik/ag_saha.cjs`, başka oturum: 9663099); gerçek maçtaki neden henüz kanıtlanmadı |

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
| Silahlar, bıçaklar, dürbünler, desenler, sandıklar, araç modelleri, eşyalar, sesler ve denge tabloları (`Web/Silah`, `Web/Arac`, `Web/Esya`, `Web/Ses`; ~220 MB kaynak) | 222 model dosyası okundu, 202 gölgelendirici çeşidi, 589 dosyalık katalog: 0 hata/eksik. Web koduyla sayısal karşılaştırma geçti. Unity'deki görüntü ve ses denenmedi |
| Çatışma: ateş, tepme, hasar, bomba, sis, füze, bıçak, çanta, yağma, ölüm sandığı, dürbünler, efektler, Eğitim poligonu (`Web/Savas`) | Yağma listesi 4 harita × 4 tohumda (79.452 eşya) sunucuyla aynı; geliştirme sunucusunda iki istemciyle 18/18. Bileşenler Unity'de koşmadı. Ağda sınanmadı: füze, araç vurma, yardım sandığı, kaldırma, arena silah seçimi. Çanakkale asker sesleri henüz yok (oyun kolunda) |
| Araç sürüşü (kara, motosiklet, tank, helikopter, uçak), uçaktan atlayış, düşüş, paraşüt, bekleme alanı, havan, obüs, hava saldırısı (`Web/Surus`) | 77 sürüş ölçüsü ve 24 düşüş web ile aynı; ağda 30/30 (yalnız Ada, yalnız Uaz, düz zemin). Ağda sınanmadı: havan, obüs, tank, hava araçları (agtest kolunda). Oyunda görülmedi |
| Maç içi arayüz: düğmeler, düzenleyici, göstergeler, haritalar, çanta, jest çarkı, yazışma, öldürme şeridi, izleme, zafer, sonuç, Kum Kale, Ambar, karargâh, Eğitim (`Web/Arayuz/Mac`) | Kukla veriyle 50/50, geliştirme sunucusunda 12/12 (Kum Kale, Ada, Çanakkale). Web görüntüsüyle yalnız ana maç ekranı ve büyük harita karşılaştırıldı. Dokunma ve görüntü Unity'de denenmedi. Eksik: çantadaki kamuflaj kutusu, sonuç ekranının karakter sahnesi (oyun kolunda) |
| Ağ istemcisi: hesap, takım, eşleşme, maç, sohbet, klan, RP, UC, şans, rütbe, takım sesi, yeniden bağlanma (`Web/Ag`, `AG_PROTOKOLU.md`) | Yerel geliştirme sunucusunda iki istemciyle 126/126 denetim (birleştirme sonrası iki koşunun birinde bomba hasarı ve ona bağlı iyileşme adımı tutmadı, ikincisi 126/126; nedeni kesinleşmedi, sınama oyuncusunun durduğu yer olabilir); konum paketi, bölge ve ara değer web ile aynı. Araç, kapı, havan, Kum Kale ve Karayel iletileri yazıldı ama henüz koşulmadı; telefonda ve wss ile denenmedi |
| Ayrı test sunucusu yapılandırması (`Unity/TestSunucusu`): ayrı klasör, kullanıcı, veri, 8092/8444 kapıları | Sahte canlı ortamda 20/20; sınırlı ayarlarla Ambar maçı 112/112. **VPS'e kurulmadı, yayında değil** |

## Test bekleyen
- Unity Editor içe aktarması, `SCDenetim`, sahne üretimi, IL2CPP, paket: yalnız Unity Cloud'da görülebilir.
- Telefonda görüntü, dokunma, FPS, ısınma: çalışan bir paket gerekir.

## Engellenen
| İş | Neden | Gereken |
|---|---|---|
| Unity Cloud derleme sonucu | Bu ortamdan günlük okunamıyor. Android #5 başarılı (29.12.2026); paket telefonda denenmedi (`GECIS_DURUMU.md`) | Kullanıcı sonucu ya da günlüğü iletir |
| iPhone paketi | İmza dosyaları yok | Apple Developer üyeliği |
| Uzak içerik dağıtımı | Canlı VPS'e yükleme yapılmayacak | Kullanıcı kararı |
| LiveKit ses (yakın ve herkes kanalı) | Resmî SDK'nın ~260 MB'lık kitaplıkları Git LFS'te, buradan indirilemiyor. Bağlayıcı yazıldı ve kapalı; takım sesi sunucu aktarmasıyla çalışacak | Paketin Unity'den eklenmesi (`SC_LIVEKIT`) |
| Unity istemcisinin yayın sunucusu adresi | Bilerek boş; yalnız geliştirme adresi var. Paket bu hâliyle canlı sunucuya bağlanmaz | Test sunucusunun kurulması (`Unity/TestSunucusu/BENIOKU.md`, kullanıcı onayıyla) |

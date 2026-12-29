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
Güncelleme: 29.12.2026 14:11 UTC, unity-migration `6c3e3bb` üstünde. Ayrıntı: `git log calisma/<kol>`.

| Kol | Kapsam | Durum | Son commit | Değişen dosyalar | Ara kayıt (calisma/) |
|---|---|---|---|---|---|
| agtest | Bomba araştırması, ağ testleri, LiveKit | Sürüyor | 633d193 Ses: oda kendiliğinden kurulur, LiveKit yoksa sunucu aktarması; SesTesti ve ortak kukla | 11: Tools (7), Ag (3), Scripts (1) | `21fb05b` 29.12 14:03 |
| catisma | Ateş, hasar, bomba, eşya, efekt | Sürüyor | a80f57b Mermi ve hedef katmanı, silah sesleri, birinci şahıs silahı ve kolları, ekran bulanıklığı | 143: Savas (82), Efekt (24), Shaders (22), Tools (7), Veri (3), Silah (2) | `f37c014` 29.12 14:03 |
| harita | Beş harita ve sunucuyla aynı çarpışma | Sürüyor | c293cf3 Harita: Çanakkale yakın ayrıntısı (çakıl, ayak izi, toz), füze ve bomba modelleri | 662: Dokular (251), Veri (203), Harita (117), Shaders (48), Tools (31), WebHarita (4) | `f6072e7` 29.12 14:03 |
| hud | Maç içi göstergeler ve ekranlar | Sürüyor | 0f4900a Maç göstergeleri: joystick, nişangâh, pusula, mini harita, sayaç, takım, etiketler | 872: Arayuz (661), Tools (165), Resources (38), Arayuz.meta (2), WebArayuz (2), WebArayuz.meta (1) | `252694b` 29.12 14:03 |
| karakter | Karakterler, kıyafetler, kumaş, köpek | Sürüyor | ce96920 Karakter düzeltmeleri: eksik dokular, sivil baş ve eller, etek kumaşı, gece görüş gözlüğü | 484: Kostum (168), Dokular (105), Aksesuar (72), KarakterDoku (50), Karakter (42), Shaders (14) | `0f67cd7` 29.12 14:03 |
| lobi | Arayüz çekirdeği, giriş, lobi, envanter, RP | Sürüyor | 746dae4 Arayüz: RP sayfası, UC ile seviye alma penceresi, desen küçük resimleri, sınama sunucusu | 891: Arayuz (676), Tools (172), Resources (36), Arayuz.meta (2), WebArayuz (2), WebArayuz.meta (1) | `2b0f6d5` 29.12 14:03 |
| surus | Araç, uçak, paraşüt, ağır silah | Sürüyor | 10d06fa Sürüş: parçacık, yer izi ve turbo izi yöneticileri, oturuş ölçüleri, dokunma ve kamera ekleri | 106: Surus (35), Shaders (16), Agir (16), Malzeme (16), Hareket (5), Tools (5) | `730bc16` 29.12 14:03 |
<!-- /DURUM -->

## Sahne bağlantıları
**Yeni içerik henüz hiçbir oyun sahnesine bağlı değil.** Bugünkü derleme listesi: eski Lobi ve Sahne_KarakterTest.
| Bağlantı | Durum |
|---|---|
| Açılış → `AgSurucu.Al()`, içerik güncelleme, giriş ekranı | lobi kolunda yazılıyor |
| Lobi sahnesi: karakter, köpek, araç, ekranlar | lobi kolunda; karakter kolunu bekliyor |
| Harita yükleme → `HareketKurucu.Oyuncu/Uzak` | Bağlanmadı ("oyun" aşaması) |
| Karakter + silah + IK + kamera | Bağlanmadı ("oyun" aşaması) |
| Ağ maçı → uzak oyuncular, eşya, araç, kapı | Bağlanmadı ("oyun" aşaması) |
| Maç içi göstergeler → `OyunDurumu` | hud kolunda |
| Maç sonu → lobi | Bağlanmadı ("oyun" aşaması) |

## Sıradaki işlem
1. karakter ve harita kollarını birleştir. 2. catisma, surus, lobi, hud, agtest kollarını birleştir. 3. **oyun** aşaması: yukarıdaki sahne bağlantılarını kur (giriş → lobi → eşleşme → harita → maç → sonuç → lobi; Eğitim çevrim dışı), derleme listesine yeni sahneleri ekle. 4. Kullanıcıdan Android derlemesi iste.

## Hatalar
| Hata | Durum |
|---|---|
| Android #3 ve #4 derleme hataları | Düzeltildi (`GECIS_DURUMU.md`) |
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
| Silahlar, bıçaklar, dürbünler, desenler, sandıklar, araç modelleri, eşyalar, sesler ve denge tabloları (`Web/Silah`, `Web/Arac`, `Web/Esya`, `Web/Ses`; ~220 MB kaynak) | 222 model dosyası okundu, 202 gölgelendirici çeşidi, 589 dosyalık katalog: 0 hata/eksik. Web koduyla sayısal karşılaştırma geçti. Unity'deki görüntü ve ses denenmedi |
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

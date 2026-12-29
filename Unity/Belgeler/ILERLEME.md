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
Güncelleme: 29.12.2026 14:55 UTC, unity-migration `034491d` üstünde. Ayrıntı: `git log calisma/<kol>`.

| Kol | Kapsam | Durum | Son commit | Değişen dosyalar | Ara kayıt (calisma/) |
|---|---|---|---|---|---|
| agtest | Bomba araştırması, ağ testleri, LiveKit | Sürüyor | 97ef0c0 Karayel uçağının hızı düzeltildi (92 m/sn), ağ ve ses sınamaları, LIVEKIT.md | 17: Tools (9), Ag (6), Scripts (1), Belgeler (1) | `b991571` 29.12 14:54 |
| catisma | Ateş, hasar, bomba, eşya, efekt | Birleşti | ilk commit bekleniyor | 0:  | `8e1bcca` 29.12 14:55 |
| doku |  | Sürüyor | f3bf7d7 Ara kayıt: doku 29.12.2026 14:34 UTC (yarım iş, birleştirilmez) | 13: Arac (8), Tools (3), Dokular (1), Silah (1) | `f3bf7d7` 29.12 14:34 |
| harita | Beş harita ve sunucuyla aynı çarpışma | Sürüyor | 152377a Harita: Karayel Adası evlerinin üçgenleri düzeltildi, mini harita | 954: Veri (446), Dokular (294), Harita (119), Shaders (48), Tools (33), WebHarita (4) | `f333423` 29.12 14:55 |
| hud | Maç içi göstergeler ve ekranlar | Sürüyor | 2719257 Maç içi arayüz: düğmeler, göstergeler, paneller, karargâh, arena, araç, ağır silah ve düğme düzenleyic | 2343: Arayuz (769), Veri (456), Tools (302), Dokular (292), Harita (117), Savas (110) | `e7a0f71` 29.12 14:55 |
| karakter | Karakterler, kıyafetler, kumaş, köpek | Birleşti | ilk commit bekleniyor | 0:  | `42f2fab` 29.12 14:13 |
| lobi | Arayüz çekirdeği, giriş, lobi, envanter, RP | Sürüyor | f4f79ff Unity arayüz: klan sayfası (bul, kur, davet, üyeler, yetkiler, sohbet, istekler, sıralama, olaylar, dü | 1044: Arayuz (751), Tools (250), Resources (36), Arayuz.meta (2), WebArayuz (2), WebArayuz.meta (1) | `d5e2663` 29.12 14:55 |
| oyun | Sahne bağlantıları ve bütün akış | Sürüyor | 51885be Oyun: uzak oyuncular ve izleme kamerası | 2214: Arayuz (780), Veri (452), Tools (304), Dokular (294), Harita (119), Shaders (66) | `11f4b93` 29.12 14:55 |
| surus | Araç, uçak, paraşüt, ağır silah | Sürüyor | fdb7ea9 Sürüş 3: uçak ve atlayış, bekleme alanı, ağ sınaması | 169: Surus (62), Agir (20), Shaders (18), Malzeme (18), Tools (11), Dokular (10) | `e58dc44` 29.12 14:55 |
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
1. harita kolunu birleştir (karakter birleşti). 2. lobi, hud, agtest kollarını birleştir (catisma ve surus birleşti). 3. **oyun** aşaması: yukarıdaki sahne bağlantılarını kur (giriş → lobi → eşleşme → harita → maç → sonuç → lobi; Eğitim çevrim dışı), derleme listesine yeni sahneleri ekle. 4. Kullanıcıdan Android derlemesi iste.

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

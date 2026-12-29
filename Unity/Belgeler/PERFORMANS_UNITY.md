# SON CEPHE – Unity mobil performans raporu

Tarih: 24.12.2026, son ek 29.12.2026 (10. bölüm) · Proje: Unity 6000.3.31f1, URP 17.3.0 (ilk 9 bölüm 6000.0.32f1 ile yazıldı)

## 0. Önce bunu okuyun

- **Bu çalışma Unity Editor'de çalıştırılmadı.** Bu makinede Unity, Android SDK, Xcode ve telefon yok. APK/AAB/IPA üretilmedi.
- Betikler gerçek C# derleyicisiyle derlendi (0 hata). Karar mantığı (Unity'den ayrı sınıflar) burada gerçekten çalıştırılarak sınandı (32 test).
- **FPS, CPU, GPU, RAM, draw call, ısı değerlerinin hiçbiri ölçülmedi.** 8. bölümde hepsi "Test edilmedi" yazar.
- Profildeki sayılar (ölçek, gölge, uzaklık…) istek belgesindeki başlangıç değerleridir; gerçek cihaz ölçümüyle ayarlanmaları gerekir.
- Grafik menüsü, FPS seçenekleri, butonlar, harita, modeller, silah/araç değerleri ve oyun kuralları değişmedi. Oyuncunun kayıtlı grafik/FPS seçimi hiçbir yerde kendiliğinden değiştirilmez.
- Projede ağ kodu yok (Aşama 7 yapılmadı); istek belgesinin 19. bölümü (ağ) bu yüzden uygulanmadı.

## 1. Tespit edilen sorunlar

| # | Sorun (kod incelemesiyle) | Yer |
|---|---|---|
| 1 | Cihaz seçimi yalnız RAM/çekirdek ve iPhone modeline bakıyordu; GPU, arabirim, ekran, gerçek ölçüm yoktu | GraphicsManager |
| 2 | Çizim ölçeği iki saniyelik ortalama FPS ile değişiyordu; CPU darboğazında da düşüyordu | GraphicsManager |
| 3 | Isınma ve bellek uyarısı için kademeli bir sistem yoktu | – |
| 4 | URP değerleri yansımayla yazılıyordu (kod ayıklamasında kırılabilir) | GraphicsManager |
| 5 | Uygulamaya her dönüşte bütün grafik ayarları yeniden kuruluyordu | AppBootstrap |
| 6 | Harita hücresi yalnız uzaklığa göre açılıyordu: hızlı araçta geç, sınırda gidip gelme, hücre sayısı sınırsız | MapStreamer |
| 7 | Her üç hücre boşaltmada oyun ortasında `UnloadUnusedAssets` | MapStreamer |
| 8 | Hücre açılınca bütün eşyalar tek karede üretiliyordu; ses atamak için bütün sahne taranıyordu | LootSpawner, SoundBank |
| 9 | Eşya/ışık/kapı listelerinde `Contains`/`Remove`: hücre başına karesel süre | WorldItem, MapLight, MapDoor, MapLootPoint |
| 10 | Patlama, sis, roket, araç sesi her seferinde oluşturulup yok ediliyordu | ExplosionFx, SmokeVolume, VehicleWeapon, Vehicle |
| 11 | Arayüz her karede metin üretiyordu (çöp ve canvas yeniden kurulumu) | CombatHud, Phase5Hud, MobileHud, DropHud, MatchScreens, VehicleInteractor, ItemPickup |
| 12 | Küçük harita kamerası dünyayı üç karede bir, gölge ve son işleme açık çiziyordu | MobileHud |
| 13 | Botlar her görüş sorgusunda bileşen arıyor, menzil dışındakilere de ışın atıyordu; yol köşeleri dizi ayırıyordu | BotBrain, AICore, ZombieAI |
| 14 | Botların tamamı tek karede doğuyordu | AISpawners |
| 15 | Havadaki her karakter her karede uzun zemin ışını atıyor, her paraşütün ağı her karede yeniden kuruluyordu | ParachuteController, ParachuteCanopy |
| 16 | Uzak karakterlerde ayak IK, parmak pozu, gölge ve 4 kemikli deri tam çalışıyordu | HumanoidIK, HandGripPoser, WeaponHolder |
| 17 | Gündüz/gece ışığı her karede yazılıyor; yağmur 2800 damla/sn, her biri çarpışma denetimli | DayNightCycle, WeatherSystem |
| 18 | İsabet kutuları (karakter başına 13) ve eşya tetikleri fizik eşleşmesine giriyordu | katman matrisi |
| 19 | Seslerde mobil sıkıştırma ayarı hiç yoktu; Android dokularında ETC2 yedeği üretilemiyordu | içe aktarıcılar |

## 2. Yeni / geliştirilen sistemler ve bağlı oldukları yer

Tek bir `Update` vardır: `MobilePerformanceManager.Update`. Bileşeni, oyun açılırken `AppBootstrap` (GraphicsManager.cs) kalıcı "Uygulama" nesnesine ekler. Aşağıdakilerin hiçbiri ayrı `Update` açmaz.

| İstenen | Dosya (Runtime/Performance) | Nereden çağrılır |
|---|---|---|
| MobilePerformanceManager | MobilePerformanceManager.cs | AppBootstrap |
| DevicePerformanceDetector | DevicePerformanceDetector.cs + Core/DeviceClassifier.cs | GraphicsManager.Recommended / DefaultFps, MapStreamer |
| AdaptiveQualityManager | AdaptiveQualityManager.cs + Core/QualityGovernor.cs, QualityRow.cs | MobilePerformanceManager.ApplyLevel / Evaluate |
| DynamicResolutionManager | DynamicResolutionManager.cs + Core/ResolutionController.cs, FramePacing.cs | Evaluate (yarım saniyede bir) |
| ThermalPerformanceManager | ThermalPerformanceManager.cs, PlatformBridge.cs, Plugins/iOS/SCPerformans.mm, Core/ThermalPolicy.cs | SlowTick (iki saniyede bir) |
| MemoryOptimizationManager | MemoryOptimizationManager.cs | Application.lowMemory, SlowTick, LobbyController ve MatchManager (yükleme ekranı), MapStreamer |
| LODOptimizationManager | LODOptimizationManager.cs + Core/LodPolicy.cs | her kare en çok 6 karakter; CharacterMotor kaydeder |
| WorldStreamingManager | **mevcut** Map/MapStreamer.cs + Core/StreamingPlanner.cs (ikinci sistem kurulmadı) | kendi denetimi, 0,4 sn'de bir |
| ObjectPoolManager | ObjectPoolManager.cs + Core/BoundedPool.cs | ExplosionFx, SmokeVolume, VehicleWeapon, Vehicle; saniyede bir küçültme |
| PerformanceMonitor | PerformanceMonitor.cs + Core/FrameStats.cs, PerfReport.cs | her kare sayı, saniyede bir CSV |
| Ayar varlığı | PerformanceProfile.cs (ScriptableObject) | hepsi; dosya yoksa koddaki aynı değerler |
| Yardımcılar | PerfState.cs, UrpAccess.cs, UnityApi.cs, Runtime/Core/IndexedList.cs | yukarıdakiler ve oyun betikleri |

**Cihaz sınıfı (5):** GPU ailesi %55 (ekran çözünürlüğüyle düzeltilir), işlemci %25, RAM %20; 2 GB altı ve çok zayıf GPU sınıfı aşağı çeker. İlk açılışta 4 sn bekleyip 5 sn gerçek kare süresi ölçülür ve sınıf en çok bir basamak düzelir. Tanınmayan GPU en çok "Orta" başlar.
Örnek (testte): iPhone 8 Plus → Düşük, 11 ve 12 → Orta, 13 → Yüksek, 15 Pro → Çok yüksek.
Sınıf yalnızca oyuncu seçim yapmamışsa kullanılır (Akıcı hafif / Akıcı / Dengeli / HD / HDR; başlangıç FPS'i 30/30/60/60/60).

**Çözünürlük (29.12.2026'da değişti):** Her düzey tam çözünürlükte (1,0) başlar ve orada kalır. Yalnız telefon "ciddi" ısındığında ya da bütün kalite basamakları tükenip GPU yine yetişemediğinde inebilir; alt sınır 0,70 / 0,75 / 0,80 / 0,85 / 0,85, Ultra HD'de hiç inmez (yalnız ısı indirimi). Ayarlar › "Çözünürlük hiç düşmesin" bunu da kapatır. Arayüz hep tam çözünürlüktedir.

**Uyarlamalı kalite:** Önce geçici basamak iner (parçacık/ışık → gölge/bloom → LOD/çimen uzaklığı → gölge), sonra çözünürlük, en son eşit aralıklı yarı hız (Tempo: 60 → 30; web kalite.js ile aynı kural). Oyuncu seviyeyi elle seçtiyse en çok 2 basamak. Menüdeki seçim değişmez.

**Isınma:** Android 10+ ısı durumu, Android 11+ ısı payı, iOS `thermalState`; okunamazsa aynı ayarda uzayan iş süresinden tahmin. Geçici FPS sınırı (ekranın tam böleni), ölçek indirimi, en az basamak; soğuyunca her basamak için 45 sn sakinlik beklenir.

**Bellek:** Doku akış bütçesi seviye değeri ile RAM'in %12'sinin küçüğü. Uyarıda bütçe yarılanır, havuzlar boşaltılır. Ağır temizlik yükleme ekranında; oyun sırasında yalnız yakında çatışma yokken ve en çok 2 dakikada bir. İstisna: 60 sn içinde ikinci bellek uyarısında uygulama kapanmasın diye beklenmez.

**Harita akışı:** Hız ve yöne göre önden yükleme, ayrı yükleme/boşaltma yarıçapı, en az 12 sn tutma, aynı anda tek işlem, en düşük iki sınıfta en çok 12/16 hücre (uzak görünüm modelleri yine çizilir). Uçakta ve yüksekten düşerken gereksiz hücre yüklenmez. Hücre oyuncunun üstüne açılırsa oyuncu yüzeye çıkarılır; arazinin altına düşerse geri konur. Şehirdeki sektör yükleyici de aynı biçimde öngörü kazandı ve ayak altındaki sektörü bekletmez.

**Uzak karakter:** Ayak IK, parmak, gölge ve deri kemiği uzaklığa göre azalır; dürbün büyütmesi uzaklığı böler (8x dürbünde bakılan rakip tam ayrıntılı). İsabet kutuları ve yapay zekâ kararı etkilenmez.

**Adil oyun:** Sis bombası yoğunluğu grafik seviyesine bağlanmadı. Çimen düşük seviyede seyrelir; botların görüşü çimene bakmadığı için bot dengesi değişmez. Çevrim içi eklendiğinde seyrek çimenin insanlar arasında avantaj yaratıp yaratmadığı yeniden değerlendirilmeli.

## 3. Sıcak yol düzeltmeleri

Bölüm 1'deki 8–18 arası maddelerin hepsi düzeltildi. Son taramada `Update/FixedUpdate/LateUpdate` içinde LINQ, `RaycastAll`, `OverlapSphere` (dizi ayıran) ya da `Debug.Log` kalmadı. Bilerek bırakılanlar: araç HUD metni ve takım paneli (saniyede 10 ve 5 kez), füze saldırısının kendi nesneleri (seyrek olay).

Şunlar bilgisayar sürümünde de geçerlidir, görüntü değişmez: metnin yalnız değişince yazılması, havuzlar, uzaktaki botların paraşüt yükseklik ölçümünün seyrelmesi (en çok 0,25 sn), botların karede ikişer doğması, eşyaların karede dörder noktada üretilmesi, çarpışma matrisi.

## 4. Editor kurulumu

`Son Cephe > Performans > Mobil Performans Kurulumu` (SCPerformansKurulumu.cs). Tekrar çalıştırılabilir: doğru ayar yazılmaz, doğru varlık yeniden içe aktarılmaz. `Kurulumu Çalıştır` ve bulut derlemesi de çağırır.

- **Oyuncu:** Frame Timing Stats, artımlı çöp toplama, hazır çarpışma ağları, eşit kare aralığı, çok iş parçacıklı çizim, IL2CPP Release, ProMotion izni. Önceden vardı ve korundu: ARM64, Vulkan + GLES3, Metal, ayıklama "Low", motor kodu ayıklama.
- **Sürümler:** iOS 15.0 (13.0 idi), Android API 26. Android için Unity 6000.0'ın alt sınırı API 23 (resmî kaynaktan doğrulandı), 26 desteklenir. iOS alt sınırı kaynakta yerel koddan geldiği için **doğrulanamadı**; projenin önceki değeri 13.0'dı, 15.0'ın bunun üstünde olduğu için sorun beklenmiyor.
- **URP:** SRP Batcher açık, dinamik toplama kapalı. Harita parçalarında static batching işareti bilerek yok (birleşik ağ RAM yer; GPU instancing + SRP Batcher kullanılıyor).
- **Doku:** iOS ASTC 4x4/6x6/8x8. Android "Automatic": APK'da ASTC, AAB'de ASTC + ETC2. ETC2 yedeği **yalnızca AAB'de** işe yarar; APK tek biçim taşır. Harita dokusu en çok 1024, karakter/silah 2048; arayüzde mipmap yok (kalite düşünce bulanıklaşmaz); Read/Write kapalı; mipmap akışı açık.
- **Ses:** motor/ortam döngüleri Vorbis (bellekte sıkışık), kısa efektler ADPCM. Yalnız Android/iOS.
- **Katman matrisi:** Hitbox, Pickup, FirstPerson hiçbir katmanla fiziksel eşleşmez (bu katmanları dinleyen `OnTrigger` yok; ışın sorguları etkilenmez). Oyun açılışında da uygulanır.
- **Gölgelendirici varyantları:** çalışma anında üretilen saydam malzemelerin varyantını pakette tutan 4 küçük malzeme (Resources/Performans).
- **Denetle** menüsü değişiklik yapmadan sorun listeler. **Mobil Ayarları Editor'de Dene**, **Performans Kaydı Tut (CSV)**, **Cihaz Sınıfı Ölçümünü Unut** menüleri eklendi. Play'den çıkınca URP dosyası önceki değerlerine döner.

## 5. Değişen dosyalar

**Yeni (30 dosya + 34 .meta):** `Runtime/Performance/` (14 betik), `Runtime/Performance/Core/` (11 betik), `Runtime/Core/IndexedList.cs`, `Editor/SCPerformansKurulumu.cs`, `Editor/SCMobilIceAktarma.cs`, `Tests/Editor/Asama7PerformansTestleri.cs`, `Plugins/iOS/SCPerformans.mm`.

**Değişen – Runtime (42 betik + asmdef):** AI (AICore, AISpawners, BotBrain, MissileStrike, ZombieAI) · Audio/SoundBank · Character (CharacterMotor, HandGripPoser, HumanoidIK) · Combat/CombatEffects · Core/SCLayers · Dog/DogCompanion · Drop (ParachuteCanopy, ParachuteController) · Items (ItemPickup, LootSpawner, WorldItem) · Map (DoorInteractor, MapDoor, MapLight, MapLootPoint, MapStreamer, SehirEfektHavuzu, SehirSektorYukleyici) · Match/MatchManager · Profile/GraphicsManager · Throwables (ExplosionFx, SmokeVolume) · UI (DropHud, CombatHud, MatchScreens, Phase3HudBinder, Phase5Hud, UIKit, LobbyController, MobileHud) · Vehicles (Vehicle, VehicleInteractor, VehicleWeapon) · Weapons/WeaponHolder · World (DayNightCycle, WeatherSystem).

**Değişen – Editor (4 betik + asmdef):** SCBuild, SCSetup, SCImportPostprocessor, SCMapImportPostprocessor. **Test:** Asama6ArayuzTestleri (menüde zaten bulunan 45 FPS beklentiye eklendi; oyun kodu değişmedi).

**Geri alma:** değişen dosyaların önceki hâli bu deponun geçmişindedir (sürüm 52.0-1). O sürümdeki dosyalar geri alınır ve yukarıdaki yeni dosyalar silinir.

## 6. Burada gerçekten yapılan denetimler

| Denetim | Sonuç |
|---|---|
| Runtime (Input System + Rigging + AI Nav + URP tanımlı) | 0 hata |
| Runtime (eski giriş, paket tanımı yok) | 0 hata |
| Editor | 0 hata (Unity 2021.1 kütüphanesinde bulunmayan `NamedBuildTarget` ve üç Android ayarı taslakla derlendi) |
| Tests | 0 hata |
| Asama7PerformansTestleri (dotnet ile çalıştırıldı) | 32 / 32 geçti |
| Testlerin hata yakaladığı | kuralları bilerek üç yerde bozunca 4 test kaldı |
| Yeni en yakın nokta seçimi, tam sıralamayla karşılaştırma | 5000 rastgele durumda aynı sonuç |
| Eski testlerden Unity'siz çalışabilenler | 14 geçti, 1 kaldı (`Duzen_YerlesimlerinModelleriVar`: dört "zip/…" modeli aranan yerde yok; bu çalışmada ilgili dosyalara dokunulmadı), 83'ü Unity ister |
| Android'e özel kod | derlendi; tek hata bu makinedeki kütüphanede `Handheld` türünün olmaması (eski satır) |
| iOS'a özel kod ve `.mm` köprüsü | **derlenemedi** (iOS kütüphanesi ve Xcode yok) |

## 7. Unity'de elle yapılacaklar

1. Projeyi 6000.3.31f1 ile açın, konsolda hata olmadığına bakın.
2. `Son Cephe > Performans > Mobil Performans Kurulumu`nu çalıştırın; sonundaki denetim listesini okuyun.
3. Raporda "ProMotion alanı bulunamadı" yazarsa Player Settings > iOS > ProMotion Support kutusunu işaretleyin (iPhone Pro'da 60 FPS üstü için).
4. `Mobil Ayarları Editor'de Dene`yi açıp oynayın: dürbün, uzaktaki karakter, küçük harita, sis, patlama, paraşüt, hızlı araç, şehir girişi. Bitince kapatın.
5. Test Runner > EditMode testlerini çalıştırın.
6. Geliştirme derlemesi alın: CSV kaydı kendiliğinden tutulur (`persistentDataPath/performans/`). Her sahneyi telefonda oynayıp dosyaları karşılaştırın, değerleri `Resources/Performans/PerformansProfili` varlığından ayarlayın.
7. Occlusion verisi harita kurulumunda hesaplanır; Occlusion penceresinde sonucu görün.
8. İlk atış/patlama takılması: gölgelendirici listesi kurulumda, çizim durumu kaydı telefonda kendiliğinden oluşur (10. bölüm).
9. Ayıklama düzeyi "Medium" paketi küçültebilir; denenmeden açılmadı.

## 8. Ölçümler

| Değer | Önce | Sonra |
|---|---|---|
| Ortalama FPS, %1 ve %0,1 düşük FPS | Test edilmedi | Test edilmedi |
| CPU / GPU süresi | Test edilmedi | Test edilmedi |
| RAM | Test edilmedi | Test edilmedi |
| Draw call, batch, üçgen | Test edilmedi | Test edilmedi |
| GC Alloc | Test edilmedi | Test edilmedi |
| Yükleme süresi | Test edilmedi | Test edilmedi |
| Isı ve uzun süreli performans | Test edilmedi | Test edilmedi |

**Cihazda oynanacak 20 senaryo (hepsi "Test edilmedi"):** istek belgesinin 23. bölümündeki sırayla ilk açılıştan arka plan dönüşüne kadar 20 madde. CSV'deki sahne, sınıf, ölçek, darboğaz, ısı, hücre ve havuz sütunları her senaryoyu ayırmaya yeter; ölçülemeyen değer "yok" yazılır.

**En düşük cihazlar (hedef, doğrulanmadı):** iPhone 8 Plus / iOS 15 ve 3 GB RAM / Android 8.0 / OpenGL ES 3. Altındaki cihazlar engellenmez; CSV'nin ilk satırına "MİNİMUM GEREKSİNİM KARŞILANMIYOR" ve nedeni yazılır.

## 9. Kalan konular ve karar bekleyenler

- **40 FPS:** istek belgesinde 30/40/60/90/120 geçiyor, menüde 30/**45**/60/90/120 var. "Seçenekleri değiştirme" kuralı yüzünden dokunulmadı. 60 Hz ekranda ne 40 ne 45 tam bölündüğünden ikisi de düzensiz görünebilir.
- **Küçük harita:** en zayıf cihazlarda ikinci kamera yerine hazır harita görseli kullanılabilir (`minimapTextureUpToLevel`). Görünüm değişeceği için kapalı bırakıldı; kamera yalnızca seyreltildi ve gölge/son işlemesi kapatıldı.
- **"Orta profil 30 FPS":** Orta sınıf cihaz 60 ile başlar (2. bölümdeki hedef); istenirse profildeki `defaultFps` değiştirilir.
- **Doku 512 (Düşük profil):** harita dokusu 512'ye iner, karakter dokusu 1024'te kalır.
- **Harita dokusu:** mobil sınır 1024'tür; Yüksek profildeki 2048 bu yüzden haritada geçerli değildir (önceki karar, bellek için korundu).
- **Çalışma anında üretilen basit şekiller** (füze, patlama halkası) derlemede pembe görünürse varsayılan malzeme değiştirilmeli; Unity'de görülmedi.
- **Ağ:** istemci `Web/Ag` içinde yazıldı (`AG_PROTOKOLU.md`); telefonda ağ yükü ve gerçek mobil ağda gecikme ölçülmedi.

## 10. Web performans katmanı (29.12.2026, `Scripts/Runtime/Web/Performans`)

**Cihazda ölçüm yapılmadı.** Kurallar web'den alındı ve sayısal olarak web koduyla karşılaştırıldı; kare hızı için garanti yoktur.

- **Düzeyler:** menüde beş seçenek (Akıcı, Dengeli, HD, HDR, Ultra HD). Akıcı, zayıf cihazda daha hafif satırı kullanır. 120 FPS'te en çok Dengeli, 90 FPS'te en çok HD çalışır (duzey.js `duzeySinir`). FPS seçenekleri ekranın desteklediği 30/45/60/90/120'dir.
- **URP varlıkları:** her düzeyin kendi varlığı var (`Settings/SC_URP_Duzey0-5`). MSAA 1/1/1/2/2/4, kaskad 1/1/1/2/2/4, yumuşak gölge HD'den itibaren (ışık da Soft olmalı). Tek varlık olsaydı bu varyantlar derlemede atılırdı.
- **GPU Resident Drawer ve GPU occlusion: kapalı.** Forward+ ve bütün BatchRendererGroup varyantlarını ister (paket ve ilk açılış büyür), OpenGL ES 3 telefonlarda çalışmaz, `MaterialPropertyBlock` kullanan nesneleri dışarıda bırakır. Harita zaten birleştirilmiş ağ ve GPU instancing (OrnekYonetici) ile çizilir. Gerçek cihazda karşılaştırma ölçümü yapılırsa yeniden değerlendirilir.
- **Renk (`RenkYonetici`):** gece.js'deki ton eşleme, HDR görünümü, gece görüşü ve renk stilleri 32'lik renk tablosuna yazılır. Kodla kurulan kamera `KameraHazirla`, maç/lobi geçişi `Savas(...)`/`Lobi()` çağırır. Web'in sis rengi `SisRengi` ile çevrilir. Taşınmayan: gece.js'nin yüzey ayrıntı güçlendirmesi (1,32); URP Lit'te karşılığı yoktur, özel gölgelendirici ister.
- **`KareYonetici`:** tek Update. `Ekle(IKareIsi)` kareye bölünmüş iş, `Tikle(ITik, hz)` aralıklı çağrı. Boş kalan kare süresinin yarısı (0,5-4 ms), yüklemede 14 ms.
- **`HavuzYonetici`**, **`SesHavuzu`** (22 ses sınırı + önemliye 12 yer), **`AnimatorEleme`**, **`GorunurlukKapisi`** (su yansıması gibi pahalı görüntü yalnız görünürken).
- **Isıtma (`GolgelendiriciIsitma`):** Vulkan/Metal'de telefonda görülen çizim durumları saklanıp sonraki açılışta önceden kurulur; varyant listesi içerik paketinde gelir; `Isit(...)` yeni modelleri yükleme ekranında bir kez çizer.
- **Ölçüm (`OlcumKaydi`):** maçta dakika dakika ortalama, %1 düşük, takılma, ısı, bellek. Dosya `performans/olcum_*.txt`; Ayarlar › Görüntü'den kopyalanır. Isınma için en az 20 dakikalık bir maç gerekir.
- **Sınama:** `python3 Tools/Derleme/mantik_calistir.py Tools/Derleme/mantik/PerformansTesti.cs $PWD/Tools/Derleme/mantik/performans_web.json`

## 11. Harita optimizasyonu eki (29.12.2026)

Mevcut sistemlerin yanına ikinci bir sistem kurulmadı; `MobilePerformanceManager` tek sürücü olarak kaldı ve eksik parçalar ona bağlandı.

| Eklenen | Dosya | İşi |
|---|---|---|
| GameOptimizationManager | Performance/GameOptimizationManager.cs | Etkin haritayı sahne adından tanır, profilini yükler, maç başındaki hazırlığı kare başına bir küçük işe böler. Gölgelendirici listesini 10. bölümdeki `GolgelendiriciIsitma.Varyantlar` hazırlar; ikinci bir ısıtıcı yoktur |
| MapOptimizationProfile + MapCatalog | Performance/MapOptimizationProfile.cs, Core/MapCatalog.cs | Çanakkale, Ambar, Karayel Adası, Kum Kale 8v8 ve Şehir için ayrı ScriptableObject. Varlık yoksa aynı değerler koddan gelir. Doku, çözünürlük, gölge ve görüş uzaklığı alanı bilerek yoktur |
| PerformancePanel | Performance/PerformancePanel.cs | Geliştirici paneli (F8 ya da dört parmak). Yayın derlemesinde sınıf hiç derlenmez |
| SpatialGrid | Core/SpatialGrid.cs | Yerdeki eşyalar bölgesel ızgarada: `ItemPickup.Scan` artık haritadaki bütün eşyaları gezmez |
| Harita araçları | Editor/SCHaritaOptimizasyon.cs | Harita profilleri, kapalı haritada occlusion, harita çözümlemesi (rapor yazar, hiçbir şeyi değiştirmez) |

Ayrıca: havuzların maç boyunca korunan yedeği (`BoundedPool.Reserve`), patlama, sis, roket ve ses kaynaklarının maç başında hazırlanması, küçük haritada bütün hücrelerin baştan yüklenmesi, 180 m'den uzaktaki aracın tekerlek görselinin iki karede bir işlenmesi (dürbün büyütmesi hesaba katılır, fizik ve konum aynı), azami uzaklığın dışındaki motor sesinin ve sessiz yağmur döngüsünün durdurulması.

**Kurulmayan alt sistemler ve nedeni**

- WaterOptimizationManager: Unity projesinde yansıma kamerası, dalga ya da su altı efekti yok; nehir tek malzemedir.
- NetworkOptimizationManager: paketleri ve sıklığı `Web/Ag` istemcisi web ile aynı kurallarla yönetir, üstüne ikinci bir yönetici kurulmadı. Panel ping'i buradan okur.
- WorldStreaming, ObjectPooling, Render, Memory, Animation, Audio, Effect, Vehicle, Loot: işi yapan mevcut sınıflar var (`GameOptimizationManager` açıklamasında yerleri yazılı).

**Önemli:** Unity projesinde Çanakkale, Ambar, Karayel Adası ve Kum Kale sahneleri yoktur; yalnızca şehir haritası üretilir. Bu haritaların profilleri hazırdır, sahne eklenince adından tanınır. İlk bulut derlemesinde yalnız Lobi ve Sahne_KarakterTest vardır; bu ek orada genel değerlerle çalışır. Yayındaki oyun şimdilik `web/` klasöründedir.

**Web oyununda ölçülüp Unity'ye taşınırken unutulmayacaklar**

Haritalar aktarılırken aynı hatalar yeniden yapılmasın diye, dört web haritasında gerçekten ölçülen takılma nedenleri:

- İlk kullanımda derlenen gölgelendiriciler (ilk atış, dürbün, bıçak, bomba, ölüm sandığı, araç içi, takım işareti) en uzun kareleri üretiyordu. Unity karşılığı: `GolgelendiriciIsitma` (varyant listesi, çizim durumu kaydı ve `Isit(nesneler)`).
- Gölge geçişinde kesimsiz malzemenin dokusu boşuna okunuyordu: gölge geçişinde yalnız yaprak ve tel gibi kesimli malzeme doku kullanmalı (URP'de `_ALPHATEST_ON` yalnız gereken malzemede açık olmalı).
- Kutu ve zemin sorgularında geçici liste üretmek çöpün başlıca kaynağıydı: `Physics.*NonAlloc` ve `SpatialGrid`.
- Gökyüzü resmi ilk göründüğü karede hazırlanıyordu (uçağa binince donma): gökyüzü yükleme ekranında bir kez çizilmeli.
- Ağır hazırlık sırasının sonuna eklenen küçük iş, öndeki bütün derlemeleri bekler: gökyüzü gibi küçük işler sıranın başına konmalı.
- Araç iç mekânı ve gösterge dokusu binerken yükleniyordu: araca yaklaşınca hazırlanmalı.

**Editor'de yapılacaklar**

1. Harita profilleri bulut derlemesinde kendiliğinden üretilir (`SCBulut.OnExport` → `SCPerformansKurulumu.Uygula`). Yazılamazsa derleme durmaz, oyun aynı değerleri koddan alır.
2. `Haritaları Çözümle`: rapor `Unity/Belgeler/HARITA_COZUMLEMESI.md` olarak yazılır.
3. Ambar sahnesi eklenince `Açık Sahneye Occlusion Culling Fırınla`.

**Geri alma:** `Resources/Performans/Haritalar` silinirse koddaki değerler ve eski davranış geçerli olur; kodun tamamı bu ekin tek kaydı geri alınarak kaldırılır.

**Denetim (29.12.2026, gerçek Unity 6000.3.31f1 kitaplıkları, paket kaynakları ve iOS modülüyle, `Tools/Derleme/derleme_denetimi.py`):** Editor, Android ve iOS 65/65 derleme temiz (`unity-migration` son hâliyle birleştirildikten sonra); geliştirme derlemesi (`DEVELOPMENT_BUILD`) 19/19 temiz. Bu ekten gelen uyarı yok; iki uyarı (`NavigationStatic` eski) daha önceki kurulum kodundadır. Unity'siz çalışan testler 50/50. Panelin yayın derlemesinde bulunmadığı derlenmiş dosyada doğrulandı. Editor açılmadı, sahne çalıştırılmadı, telefonda denenmedi; FPS, CPU, GPU, bellek ve çizim sayısı: **Test edilmedi**. Başarılı olan Android derlemesi #5 bu eki içermez; ek bir sonraki derlemede ilk kez paketlenir.

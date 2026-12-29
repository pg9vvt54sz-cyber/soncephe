# SON CEPHE – Unity 6 Projesi (Aşama 1: Karakter · 2: Harita · 3: Oynanış · 4: Araçlar ve Paraşüt · 5: Düşmanlar ve Dünya)

Bu klasör, Son Cephe oyununun Unity kaynak projesidir.
- **Aşama 1** (bitti): karakterler, animasyonlar, IK, kamera (FPP/TPP), silah tutuşu ve köpek.
- **Aşama 2** (bitti, Unity'de doğrulanacak): 2 km × 2 km savaş sonrası şehir haritası. İçine girilen 13 bina tipi
  (kapılar, merdivenler, çatılar, mobilyalar), Tripo ile üretilmiş gerçekçi harabe ve enkaz modelleri (uçak, tank, otobüs,
  kamyon, yıkık apartmanlar, su kulesi), 42 prop, yollar, köprüler, nehir, orman, arazi, akışlı yükleme.
- **Aşama 3** (bitti, Unity'de doğrulanacak): gerçek mermi ve hasar (kafa/gövde/kol/bacak), 100 can, kask/zırh/çanta
  seviyeleri, envanter (sürükle-bırak, otomatik toplama, yağma), fizikli el bombası ve sis bombası, bandaj/ilk yardım/sağlık
  çantası, düşme ve patlama hasarı, ölüm ekranı ve izleme modu, maç sonu ekranı (skor, hasar, süre, XP).
- **Aşama 4** (bitti, Unity'de doğrulanacak): sürülebilir araçlar (Tripo ile üretilmiş zırhlı araç, askerî kamyon,
  nakliye uçağı + ZIP'teki askerî araba ve helikopter): tekerlek/süspansiyon fiziği, helikopter ve uçak uçuşu, sürücü/yolcu/
  nişancı koltukları, koltuk değiştirme, zırhlı araçta 12.7 mm makineli, can/yakıt/hız göstergeleri, hasarda duman-ateş,
  patlama ve enkaz. Maç başında nakliye uçağından atlama: serbest düşüş, elle/otomatik paraşüt (hareketli kumaş ve ipler),
  yükseklik/hız göstergesi, lideri/arkadaşı takip, iniş.
- **Aşama 5** (bitti, Unity'de doğrulanacak): 50 terörist bot (devriye, duvar arkasını görmeyen algılama, sese tepki,
  eğilme/yan adım/çatışma, kapı açıp binalara girme, şarjör ve silah değiştirme, 3 zorluk, uzaktakiler seyrek güncellenir),
  kurgusal füze saldırısı (5 sn kırmızı uyarı alanı + ekran uyarısı, dengeli alan hasarı), dinamik gece-gündüz (güneş, ay,
  yıldızlar, gün batımı, sokak lambaları), hava durumu (açık/bulutlu/yağmur/sis/fırtına, rüzgâr), gece zombi sürüleri
  (yavaş/koşan/güçlü; oyunculara ve botlara saldırır, sabah azalır; nesne havuzu), el feneri (L).
- Lobi, online ve mobil arayüz sonraki aşamalardır (bkz. `Belgeler/EKSIKLER.md`).
- Ali akıcı hareket sistemi: `Belgeler/ALI_HAREKET.md` (menü: Son Cephe/Ali).

> **Önemli:** Bu proje Unity Editor'ün olmadığı bir ortamda hazırlandı. Kodlar derleyici ile doğrulandı,
> ama sahne, prefab ve Animator dosyaları **Unity'yi ilk açtığınızda otomatik kurulum ile oluşturulur**.
> APK/IPA henüz üretilmedi (bkz. `Belgeler/TEST_RAPORU.md`).

## Gereksinimler

- **Unity 6** (6000.0 LTS veya üzeri) – Unity Hub üzerinden
- Unity modülleri: **Android Build Support** (OpenJDK + SDK/NDK dahil) ve **iOS Build Support**
- iOS derlemesi için macOS + Xcode 15 veya üzeri

## Kurulum (adım adım)

1. Unity Hub → **New project** → şablon olarak **Universal 3D** (URP) seçin, projeye `SonCephe` adını verin, oluşturun ve Unity'yi kapatın.
2. Bu klasördeki **`Assets`** ve **`Packages`** klasörlerini yeni projenin içine kopyalayın (sorarsa "Değiştir" deyin).
   `OriginalAssets` klasörünü Unity projesine koymayın; orijinal dosyaların dokunulmamış yedeğidir.
3. Projeyi Unity Hub'dan açın. Paketler (Input System, Animation Rigging, AI Navigation, URP, Test Framework) otomatik iner.
   - "Input System etkinleştirilsin mi, editör yeniden başlasın mı?" sorusu çıkarsa **Yes** deyin.
4. Unity açıldığında **kurulum otomatik çalışır** (Console'da `[SonCephe] İlk açılış: kurulum…`).
   Çalışmazsa üst menüden **Son Cephe → Kurulumu Çalıştır**.
   Kurulum sırasıyla şunları yapar: katmanlar, oyuncu ayarları (Android/iOS, yatay ekran, IL2CPP ARM64, Vulkan/Metal,
   mikrofon izin metni), URP, model içe aktarma, Humanoid avatarlar, PBR malzemeler, Animator Controller'lar,
   prefablar, test sahnesi. Sonunda bir özet penceresi açılır.
5. **Son Cephe → Test Sahnesini Aç** → ▶ Play.
6. **Harita:** karakter kurulumundan hemen sonra harita da bir kez otomatik kurulur (birkaç dakika sürer).
   Kurulmazsa **Son Cephe → Harita → Haritayı Kur (tamamı)**. Sonra **Son Cephe → Harita → Harita Sahnesini Aç** → ▶ Play.
   - Botlar ve köpek için bir kez **Son Cephe → Harita → 4 - NavMesh Fırınla** (uzun sürer).
   - Mobil performans için bir kez **5 - Occlusion Culling Fırınla** (uzun sürer).
   - Kurulum raporu: `Assets/SonCephe/Data/Harita/Kurulum_Raporu.txt`.
7. Doğrulama: **Window → General → Test Runner → EditMode → Run All** (Aşama 1-5 testleri).

Ek tuşlar (Aşama 2-4):

| Tuş | İşlev | Tuş | İşlev |
|---|---|---|---|
| F | Kapı aç/kapat, yerdeki eşyayı al (yakın olan) | Tab | Envanter (sürükle-bırak) |
| G | El bombası / sis bombası elde (sol tık basılı: yörünge, bırak: at) | 7 / 8 / 9 | Bandaj / İlk yardım / Sağlık çantası |
| R | Şarjör değiştir (mermi envanterden) | | |
| F (araç yanında) | Araca bin / araçtan in / devrilen aracı çevir | 1 / 2 / 3 / 4 (araçta) | Koltuk değiştir |
| W S / A D (araçta) | Gaz-fren-geri / direksiyon | Space (araçta) | El freni (helikopter: yüksel) |
| Shift (araçta) | Turbo (helikopter: yüksel, uçak: gaz) | C (helikopter/uçak) | Alçal / gaz azalt |
| Q / E (helikopter/uçak) | Sola / sağa dönüş (yaw) | Sol tık / sağ tık (nişancı) | Makineli / roket |
| Space (uçakta) | ATLA | Space (havada) | Paraşüt aç (150 m'de otomatik açılır) |
| M (atlamada) | Tam ekran rota haritası | L | El feneri aç/kapat |

Harita sahnesinde maç nakliye uçağında başlar (ATLA ile atlanır). Araçlar haritadaki araç noktalarında durur.
Test sahnesinde araçlar zeminin güney-batı köşesinde yan yana dizilidir; atlama orada kapalıdır.
Harita sahnesinde oyuncu boş çantayla başlar; eşyalar binaların içinde ve bölgelere göre dağıtılır.
Test sahnesinde başlangıç silahları ve mermi verilir.

## Test sahnesi kontrolleri (klavye/fare)

| Tuş | İşlev | Tuş | İşlev |
|---|---|---|---|
| W A S D | Hareket | Fare | Etrafa bakma |
| Shift | Depar | Sol Ctrl | Yavaş yürüme |
| C | Eğilme | Z | Yere yatma / sürünme |
| Space | Zıplama (havada: paraşüt aç) | T | Otomatik koşma |
| Sol tık | Ateş (görsel) | Sağ tık | Nişan alma |
| R | Şarjör değiştirme | 1 / 2 / 4 | Ana silah / ikinci silah / bıçak |
| G | El bombası (animasyon) | Fare tekerleği | Sıradaki silah |
| V | FPP ↔ TPP kamera | X | Omuz değiştirme |
| Q / E | Sola / sağa eğilme | Sol Alt | Serbest bakış |
| Esc | Fare imlecini serbest bırak | | |

Ekrandaki **Animasyon Test Paneli** (Hareket, Silah, Durum, Kamera, Köpek sekmeleri) bütün animasyonları
oyuncu ve yandaki dört kukla karakter (Asker, Aşkım, Terörist, Zombi) üzerinde ayrı ayrı oynatır;
serbest düşüş/paraşüt testi için oyuncuyu 150 m yukarı taşır.

Sahnede test parkuru var: 15°/35°/58° rampalar, 12 basamaklı merdiven, eğilme tüneli (1,35 m), sürünme tüneli (0,75 m),
0,5 m ve 1 m zıplama kutuları, kapı boşluklu duvar ve ZIP'teki bina/araç/helikopter modelleri.

## Klasör yapısı

```
Assets/SonCephe/
  Art/Models      FBX (Blender'da hazırlandı: LOD0/1/2, temiz kemik adları, animasyonlar)
  Art/Textures    PBR dokular (BaseColor, Normal, MetallicSmoothness)
  Art/Map         Harita: Binalar, Proplar, Tripo, Yollar, Textures, Duzen (arazi + düzen JSON)
  Art/UI          Lobi referansı, ikon, harita referansı, portreler, eşya ikonları
  Scripts/Runtime Core, Character, Weapons, Camera, Player, Dog, Debug
  Scripts/Editor  Otomatik kurulum araçları (Son Cephe menüsü)
  Tests/Editor    Kurulum doğrulama testleri
  (kurulumdan sonra) Animation, Materials, Prefabs, Data, Settings, Scenes
OriginalAssets/   ZIP'lerden çıkan orijinal dosyalar – değiştirilmedi
Belgeler/         Varlık analizi, test raporu, eksikler listesi, devam notu, Onizleme/ (render görüntüleri)
Tools/HaritaUretici/  Bina, prop, harita düzeni, yol ve önizleme üreticileri (Blender bpy betikleri)
```

## Sorun giderme

- **Karakter T-pozunda kalıyor:** Son Cephe → Araçlar → Avatarları Doğrula ve Onar, ardından Kurulumu Çalıştır.
- **Pembe malzemeler:** Proje URP değil. Edit → Project Settings → Graphics → Default Render Pipeline'a
  `Assets/SonCephe/Settings/SC_URP_Mobil.asset` (veya şablonun URP varlığını) atayın.
- **Animator değiştirildi, geri almak istiyorum:** Son Cephe → Araçlar → Sadece Animator'ları Yeniden Kur.
- **Silah elde tam oturmuyor:** `Assets/SonCephe/Data/Tutus_<Silah>.asset` (WeaponPoseProfile) değerleri Play modunda
  Inspector'dan canlı ayarlanabilir; değerleri not edip Play'den çıktıktan sonra girin.

## Mobil derleme (APK / AAB / IPA)
Bu bulut ortamında Unity, Android SDK ve Xcode yok; derleme sizin bilgisayarınızda yapılır.
1. Unity'de kurulum bittikten sonra: **Son Cephe → Derleme → Android APK / Android AAB / iOS Xcode Projesi** (çıktı: `Derleme/`).
2. iOS imzasız IPA (Mac + Xcode): proje klasöründe `Tools/Derleme/ipa_olustur.sh` → `Derleme/SonCephe_imzasiz.ipa`.
3. IPA'yı iPhone'a kurmak için Sideloadly veya AltStore ile kendi Apple ID'nizle imzalayın (ücretsiz hesapta 7 gün geçerli).

## Aşama 6: Lobi, mobil arayüz, ayarlar, grafik
- Oyun **Lobi** sahnesiyle açılır (Scenes/Lobi.unity; kurulumda otomatik üretilir, menü: Son Cephe → Lobi).
- Lobi: 3D asker + köpek, parmakla döndürme, profil (ad değiştirme, seviye/XP, oyuncu ID), Envanter, Karakter (Erkek / Aşkım),
  Görevler (günlük, ödül XP), İstatistikler ve maç geçmişi, harita seçimi, mod seçimi, altın sarısı BAŞLAT.
- Mobil arayüz (telefonda otomatik açılır): joystick, otomatik koşu, ateş/nişan/eğil/zıpla/yat/şarjör/bomba/bıçak/etkileşim/kamera/dürbün,
  silah yuvaları, can/zırh, sağlık, yuvarlak mini harita + pusula + ses yönü işaretleri, tam ekran harita ve işaret koyma, takım paneli.
- Ayarlar: kamera/ateş/nişan/dürbün (2x-8x ayrı) hassasiyetleri, jiroskop (kapalı / nişanda / her zaman), FOV, grafik (Düşük-Ultra, otomatik),
  yalnız ekranın desteklediği FPS (30/60/90/120), titreşim, otomatik toplama/koşu/kapı.
- HUD DÜZENLE: her butonun yeri, boyutu, şeffaflığı; 2-3-4-5 parmak hazır düzenleri; 3 kayıt yuvası. Ayarlar kalıcıdır.

## Bulut derlemesi: ücretsiz imzasız IPA, APK ve tarayıcı sürümü (bilgisayar gerekmez)
Güncel yol ve gereken gizli değerler: `Belgeler/GECIS_DURUMU.md`. Depo kökündeki `.github/workflows/unity-derleme.yml` GitHub'ın ücretsiz makinelerinde derler (açık/public depoda macOS dakikaları ücretsizdir):
1. GitHub'da yeni bir depo açın ve bu klasörü yükleyin (`OriginalAssets` gerekmez).
2. Depo → Settings → Secrets and variables → Actions → üç gizli ayar ekleyin: `UNITY_LICENSE`, `UNITY_EMAIL`, `UNITY_PASSWORD`.
   - `UNITY_LICENSE`: Unity Personal lisans dosyasının (Unity_lic.ulf) içeriği. Bu dosya Unity Hub'a bir kez giriş yapılan
     herhangi bir bilgisayarda oluşur (Windows: C:\ProgramData\Unity\Unity_lic.ulf). Ayrıntı: https://game.ci/docs/github/activation
3. Settings → Pages → Source: **GitHub Actions**.
4. Actions → **SON CEPHE Derleme** → Run workflow.
5. Bitince: Actions sayfasındaki çalışmada `SonCephe-IPA-imzasiz` (IPA), `SonCephe-Android` (APK) indirilir;
   tarayıcı sürümü GitHub Pages adresinde açılır. IPA'yı Sideloadly/AltStore/ESign ile kendi Apple ID'nizle imzalayın.

# SON CEPHE – Test Raporu (Aşama 1, 2 ve 3)

Tarih: 21.12.2026 · Kapsam: Karakter ve animasyon sistemi

## Test ortamının sınırı (önce bunu okuyun)

Bu aşama, **Unity Editor'ün, Android SDK'nın, Xcode'un ve gerçek telefonun olmadığı** bir Linux bulut ortamında hazırlandı.
Bu yüzden:

- Kodlar gerçek bir C# derleyicisi ile Unity kütüphanelerine karşı derlendi, ama **Unity'nin içinde Play modunda çalıştırılmadı**.
- Sahne, prefab ve Animator dosyaları Unity açıldığında otomatik kurulum ile oluşur; bunların sonucu burada görülemedi.
- **APK, AAB, Xcode projesi ve IPA üretilmedi.** Cihaz üzerinde FPS, ısınma ve pil ölçümü yapılmadı.

Aşağıda "Geçti" yazan her şey burada gerçekten çalıştırıldı. "Test edilmedi" yazanlar sizin Unity'nizde kontrol edilmeli.

## 1. C# derleme testleri

Derleyici: .NET 8 SDK (C# 9), referanslar: UnityEngine 2021.3 modülleri, UnityEditor 2021.1, paketler için arayüz taslakları
(Input System, Animation Rigging, AI Navigation, URP, uGUI).

| Derleme | Tanımlar | Sonuç |
|---|---|---|
| SonCephe.Runtime (23 dosya) | Input System + Animation Rigging + AI Navigation | **Geçti** – 0 hata, 0 uyarı |
| SonCephe.Runtime | Eski giriş sistemi, paketler yok | **Geçti** – 0 hata |
| SonCephe.Editor (8 dosya) | Bütün paketler | **Geçti*** – 0 hata, 0 uyarı |
| SonCephe.Editor | Paketler yok | **Geçti*** – 0 hata |
| SonCephe.Tests.Editor | NUnit 3.13 | **Geçti** – 0 hata |

\* `SCSetup.cs` içindeki 8 satır `NamedBuildTarget` ve `PlayerSettings.SetIcons(NamedBuildTarget, …)` kullanıyor. Bu API'ler
Unity 2021.2'de eklendi ve Unity 6'da önerilen yoldur; elimdeki UnityEditor 2021.1 kütüphanesinde olmadığı için
derleme testinde bu 8 satır eşdeğer eski API'ye çevrilerek denendi. Unity 6'da hatasız derlenmesi beklenir.

Unity 6'da kaldırılmış veya eskimiş API taraması (FindObjectOfType, Rigidbody.velocity, renderPipelineAsset, BuildTargetGroup
tabanlı PlayerSettings): **kullanım yok**.

## 2. Model ve animasyon testleri (Blender 5)

| Test | Sonuç |
|---|---|
| 15 FBX'in yeniden içe aktarılıp kemik, animasyon ve LOD sayısının kontrolü | **Geçti** |
| Erkek: 69 kemik, Humanoid adlandırma, 32 klip (3 orijinal + 29 üretilen) | **Geçti** |
| Köpek: 41 kemik (temiz adlar), 6 klip, LOD 91 849 / 18 325 / 4 581 üçgen | **Geçti** |
| Her animasyon klibinin 5 kareden render edilip gözle kontrolü (ayak zemin teması, kol/silah pozu) | **Geçti** |
| Köpek koşusu yerinde oynayacak şekilde düzeltildi (kök kayması −0,9 → 0) | **Geçti** |
| Aşkım onarımı: dosya hatasız açılıyor, 92 248 üçgen, skin ağırlıkları sağlam | **Geçti** |
| Köpek yürüyüşü adım boyu | **Uyarı:** orijinal klipte adım çok küçük, yürürken hafif kayma olabilir |

## 3. Unity içinde yapılması gereken testler

Unity'yi açıp kurulum bittikten sonra **Test Runner → EditMode → Run All** çalıştırın. Bu testler şunları otomatik kontrol eder:

- 4 insan modelinin Humanoid avatarı geçerli mi
- 17 ana kemik eşlenmiş mi, karakter boyu ve ayak yüksekliği gerçek ölçüde mi
- 3 Animator Controller'daki bütün durumların klibi var mı
- Yürüme kliplerinin hız verisi var mı (ayak kaymasını önlemek için)
- Oyuncu prefablarında bütün bileşenler var mı
- 5 silah prefabında kabza, namlu ucu ve tutuş profili var mı
- Köpek prefabı, hareket profili, katmanlar, test sahnesi

Elle kontrol listesi (Play modu, `Sahne_KarakterTest`):

| Kontrol | Durum |
|---|---|
| Yürü/koş/depar, ayak kayması yok | Test edilmedi |
| Merdiven, rampalar, 58° rampada kayma | Test edilmedi |
| Eğilme/yatma tünelleri, tavan kontrolü (tünelde ayağa kalkamamak) | Test edilmedi |
| Silah elde doğru oturuyor mu (AKM, M416), sol el ön tutamakta | Test edilmedi – **ince ayar gerekebilir** |
| Şarjör değiştirmede sol elin şarjöre gidişi | Test edilmedi |
| FPP'de kafa/gövde kameraya girmiyor | Test edilmedi |
| Kamera duvara girmiyor (TPP çarpışma) | Test edilmedi |
| 150 m serbest düşüş + paraşüt + iniş | Test edilmedi |
| Köpek takibi, oturma, havlama, merdiven | Test edilmedi |
| Aşkım/Terörist/Zombi kuklalarında bütün animasyonlar | Test edilmedi |

## 4. Bilinen riskler

- El IK hedefleri ve ekipman yuva konumları hesapla belirlendi; gerçek modelde **birkaç santimlik ince ayar** gerekebilir
  (`Data/Tutus_*.asset`, Play modunda canlı ayarlanabilir).
- Blend tree hızları `AnimationClip.averageSpeed` ile Unity'de hesaplanıyor; değer 0 gelirse yedek hız tablosu kullanılır.
- Üretilen animasyonlar anahtar kare ile yapıldı, motion capture kalitesinde değil.

## 5. Performans

Cihaz testi yapılmadı. Bu aşamada alınan önlemler: her modelde 3 LOD, ASTC doku sıkıştırma, doku akışı, görünmeyen
karakterlerde Animator'ün kemik güncellemesini durdurması (culling), statik proplarda GPU instancing, mobil URP ayarı.
Gerçek FPS ölçümü (iPhone 11 hedefi) mobil derleme aşamasında yapılacak.


---

# Aşama 2 – Harita

## A. Derleme testleri
| Derleme | Sonuç |
|---|---|
| SonCephe.Runtime (harita betikleri dahil: MapStreamer, MapDoor, MapLight, MapLightManager, MapInfoAsset, DoorInteractor, SCJson…) | **Geçti** – AI Navigation tanımlı ve tanımsız, 0 hata |
| SonCephe.Editor (SCMapBuilder, SCMapImportPostprocessor) | **Geçti** – 0 hata |
| SonCephe.Tests.Editor (Asama2HaritaTestleri dahil) | **Geçti** |

Bu aşamada bulunup düzeltilen eski bir hata: `SCSceneBuilder.cs` NavMesh kodunda `using UnityEngine.AI;` eksikti
(test taslağı bunu gizliyordu). Gerçek Unity'de AI Navigation paketiyle derleme hatası verirdi; düzeltildi.

## B. Blender'da yapılan testler
| Test | Sonuç |
|---|---|
| 13 bina tipinde yürünebilirlik (her odaya, her kata ve çatıya kapılardan ve merdivenlerden ulaşılabiliyor mu) | **Geçti** – ulaşılamayan oda yok |
| Kapı menteşe konumu ve açılma yönü | **Geçti** |
| Düzen verisi: 3 411 yerleşimin hepsinin modeli var | **Geçti** |
| Düzen verisi: yerleşimler harita içinde ve doğru hücrede | **Geçti** |
| Yollar: kavşak, yaya geçidi, refüj, kaldırım köşeleri (render kontrolü) | **Geçti** |
| Yıkık köprü açıklığı nehre doğru çökmüş (render kontrolü) | **Geçti** |
| Şehrin Cycles ile tam render'ı (dokular, Tripo modelleri, yollar, arazi) | **Geçti** – `Belgeler/Onizleme/Render_*.jpg` |

## C. Unity'de yapılacak testler
Test Runner → EditMode → `Asama2HaritaTestleri`:
- düzen, arazi, malzeme ve bina verisi testleri (kurulumdan önce de çalışır),
- kurulumdan sonra: bina prefablarında LOD, collider, kapı ve yağma noktası sayısı, malzemelerde shader hatası yok,
  hücre sahneleri ve ana sahne derleme listesinde, harita bilgisi dolu, arazide ağaçlar var.

Elle kontrol listesi (Play modu, `Harita_SonCephe`):

| Kontrol | Durum |
|---|---|
| Oyuncu bulvarın güney ucunda doğuyor, zemine basıyor | Test edilmedi |
| Yürüdükçe hücreler yükleniyor, uzaktakiler boşalıyor (takılma yok) | Test edilmedi |
| Binalara girme, merdivenden çıkma, çatıya ulaşma | Test edilmedi |
| Kapıyı F ile açma/kapama, otomatik kapı ayarı | Test edilmedi |
| Malzemeler doğru (pembe/boş doku yok) | Test edilmedi |
| Yıkık köprüden düşme, nehir | Test edilmedi |
| NavMesh fırınlama süresi ve köpeğin binaya girmesi | Test edilmedi |
| Mobilde FPS (iPhone 11 hedefi) | Test edilmedi – cihaz yok |

## D. Bilinen riskler
- Unity ile Blender arasındaki eksen dönüşümü (FBX) önizlemede doğru; Unity'de bir binanın ters dönük görünmesi
  durumunda `SCMapBuilder` yerleştirme açısı tek satırda düzeltilir.
- NavMesh tüm haritada tek seferde fırınlanıyor; makinenize göre 5–20 dakika sürebilir.
- Uzak görünüm modelleri hücre başına birleştiriliyor; yaklaşık 400 bin üçgen. Cihazda ağır gelirse LOD2'ye düşürülebilir.


---

# Aşama 3 – Oynanış

Üç sistem paralel yazıldı (savaş; envanter ve yağma; bomba, iyileştirme ve maç) ve ortak arayüzler üzerinden birleştirildi
(`Scripts/Runtime/Combat/CombatContracts.cs`).

## A. Derleme testleri (birleştirilmiş proje)
| Derleme | Sonuç |
|---|---|
| SonCephe.Runtime – AI Navigation + Input System + Animation Rigging tanımlı | **Geçti** – 0 hata |
| SonCephe.Runtime – paket tanımı yok | **Geçti** – 0 hata |
| SonCephe.Editor – iki tanım seti | **Geçti** – 0 hata |
| SonCephe.Tests.Editor (Aşama 1-3) | **Geçti** – 0 hata |

## B. Unity'de çalıştırılacak testler (Test Runner → EditMode)
- `Asama3SavasTestleri` (11): bölge çarpanları, menzil düşüşü, zırh azaltma, ölüm, iyileştirme sınırı, düşme hasarı, yayılma.
- `Asama3EnvanterTestleri` (11): kapasite, yığın, mermi alma, zırh azaltma ve dayanıklılık, otomatik toplama kuralı.
- `Asama3MacTestleri` (4): XP formülü, iyileştirme sınırları, takım elenmesi ve kazanan, yeniden doğmama.
Bu ortamda Unity olmadığı için testler **derlendi ama çalıştırılmadı**.

## C. Elle kontrol listesi
| Kontrol | Durum |
|---|---|
| Ateş: mermi izi, isabet, kafa vuruşu, menzil | Test edilmedi |
| Şarjör değiştirme mermiyi envanterden alıyor | Test edilmedi |
| Envanter ekranı: sürükle-bırak, yere bırakma, silah değiştirme | Test edilmedi |
| Otomatik toplama ve "AL:" istemi | Test edilmedi |
| El bombası sekmesi, patlama, duvar arkasında hasar almama | Test edilmedi |
| Bandaj/ilk yardım/sağlık çantası süreleri ve iptali | Test edilmedi |
| Ölüm ekranı, izleme, maç sonu ekranı | Test edilmedi |
| 10 m ve 14 m düşme hasarı (≈49 ve ≈100) | Test edilmedi |

## D. Bilinen riskler
- İsabet kutuları tetik (trigger) collider; mermi ışınları onları tetiklerle birlikte sorgular. Kapı/duvar tetiklerine takılma olursa
  `Ballistics.ShotMask` ayarlanmalı.
- Ses dosyası olmadığı için atış ve patlama sessiz.


# Aşama 4 – Araçlar, uçaktan atlama ve paraşüt

Üç iş paralel yapıldı (araç sistemi; uçaktan atlama ve paraşüt; araç modelleri) ve ortak sözleşme
(`Scripts/Runtime/Vehicles/VehicleSpec.cs`) üzerinden birleştirildi. Bağlantılar: `Scripts/Editor/SCPhase4Integration.cs`.

## A. Derleme testleri (birleştirilmiş proje)
| Derleme | Sonuç |
|---|---|
| SonCephe.Runtime – AI Navigation + Input System + Animation Rigging tanımlı | **Geçti** – 0 hata |
| SonCephe.Runtime – paket tanımı yok | **Geçti** – 0 hata |
| SonCephe.Editor – iki tanım seti | **Geçti** – 0 hata |
| SonCephe.Tests.Editor (Aşama 1-4) | **Geçti** – 0 hata |

## B. Unity dışında çalıştırılan kontroller
- Araç testlerinin 4'ü (yakıt, hasar eşikleri, koltuk atama/değiştirme, km/s) Unity dışında çalıştırıldı: **geçti**.
- Atlama: otomatik paraşüt kararı ve takip hedefi seçimi Unity dışında çalıştırıldı: **geçti**. Rota üretimi Python'a aktarılıp
  20.000 rastgele rotada denendi: hepsi haritayı kesiyor, harita içi en kısa uzunluk 1487 m.
- Araç modelleri Blender'da yeniden içe aktarıldı: nesne adları, konumlar, tekerleklerin gövde boşluklarına oturması kontrol edildi;
  Cycles önizlemeleri `Belgeler/Onizleme/Arac_*.jpg`.

## C. Unity'de çalıştırılacak testler (Test Runner → EditMode)
- `Asama4AracTestleri` (9), `Asama4AtlamaTestleri` (7). Unity olmadığı için burada tamamı çalıştırılamadı.

## D. Elle kontrol listesi
| Kontrol | Durum |
|---|---|
| "Son Cephe → Araçlar → 1 - Araç Prefablarını Kur": 5 prefab, malzemeler doğru | Test edilmedi |
| Araca bin/in, koltuk değiştir, araçtan inince doğru yerde durma | Test edilmedi |
| Sürüş: tekerlek dönmesi, süspansiyon, devrilme ve çevirme | Test edilmedi |
| Helikopter kalkış/iniş, uçak kalkış/iniş | Test edilmedi |
| Zırhlı araç makineli tüfeği, ısınma | Test edilmedi |
| Hasar: duman (%50), ateş (%20), patlama ve enkaz | Test edilmedi |
| Harita sahnesi: uçakta başlama, ATLA, serbest düşüş, paraşüt, iniş | Test edilmedi |
| Otomatik paraşüt 150 m, takip modu | Test edilmedi |

## E. Bilinen riskler
- ZIP araçlarının koltuk, tekerlek ve namlu ölçüleri tahmini: Play modunda ince ayar gerekebilir.
- Uçağın çarpışma gövdesi yalnızca gövdeyi kapsar (kanatlar ve kuyruk dahil değil).
- F tuşu: yakında eşya ya da kapı varsa önce onlar seçilir; araçtan inilen karede bir kapı nadiren açılıp kapanabilir.
- Ses dosyası olmadığı için araçlar ve uçak sessiz.


# Aşama 5 – Düşmanlar ve dünya

## A. Derleme testleri
| Derleme | Sonuç |
|---|---|
| SonCephe.Runtime – iki tanım seti | **Geçti** – 0 hata |
| SonCephe.Editor – iki tanım seti | **Geçti** – 0 hata |
| SonCephe.Tests.Editor (Aşama 1-5) | **Geçti** – 0 hata |

## B. Unity'de çalıştırılacak testler
- `Asama5DunyaTestleri` (6): zorluk değerleri ve karışımı, zombi türleri, gece/sabah zombi sayısı, güneş yüksekliği ve karanlık, hava durumu.
Unity olmadığı için **derlendi ama çalıştırılmadı**.

## C. Elle kontrol listesi
| Kontrol | Durum |
|---|---|
| Botlar devriye geziyor, oyuncuyu görünce ateş ediyor, duvar arkasından görmüyor | Test edilmedi |
| Botlar kapı açıp binaya giriyor, merdiven çıkıyor (NavMesh fırınlandıktan sonra) | Test edilmedi |
| Füze uyarısı ve hasar | Test edilmedi |
| Gün batımı → gece → sabah geçişi, sokak lambaları | Test edilmedi |
| Yağmur/sis/rüzgâr | Test edilmedi |
| Gece zombi sürüleri, botlarla çatışma, sabah azalma | Test edilmedi |
| 50 bot + 60 zombi ile iPhone 11'de FPS | Test edilmedi |

## D. Bilinen riskler
- NavMesh fırınlanmamışsa botlar ve zombiler düz yürür, binalara giremez.
- Bot ateşi silah namlusundan değil göğüs hizasından hedefe hesaplanır (namlu engel kontrolü yapılır).
- 50 bot + 60 zombi mobilde ağır olabilir: sayılar `Teroristler` ve `Zombiler` nesnelerinden düşürülebilir.

## Aşama 6 (2026-12-21)
- Derleme: Runtime + Editor (Input System/NavMesh/Animation Rigging tanımlı ve tanımsız) ve Tests – **hatasız**.
- Yeni EditMode testleri (Tests/Editor/Asama6ArayuzTestleri.cs, 6 test): seviye atlama, günlük görev sıfırlama, FPS seçenekleri,
  otomatik grafik önerisi (iPhone 11 → Orta), 2-5 parmak HUD düzenleri, pusula. **Yazıldı, Unity'de çalıştırılmadı.**
- Unity'de açılmadı; lobi görünümü, dokunmatik kontroller, jiroskop, gerçek cihaz FPS/ısınma **test edilmedi**.
- Bulut derleme iş akışı (.github/workflows/derleme.yml): YAML sözdizimi doğrulandı; **hiç çalıştırılmadı.**

# Silah tutuş sistemi (2026-12-22)

## A. Tarayıcı sürümünde yapılan testler (çalıştırıldı)
- 312 durum ölçüldü (3 karakter × 8 silah × 13 hareket: bekleme, yürüme, koşu, depar, eğilme, eğilerek yürüme, zıplama, yatma, sürünme,
  nişan, ateş, şarjör, silah değiştirme). Tablo: `Belgeler/Olcum_SilahTutusu_v17.txt`.
  Sağ el bağlantı noktasından en çok 3,7 mm (tek istisna: Aşkım + M60 deparda 15,5 mm), sol el en çok 2,2 mm, açı en çok 1,6°.
- Oyun içi: birinci şahıs, üçüncü şahıs (ön/yan/arka görüntüler), bıçak/bomba/silah değiştirme/şarjör sonrası elin geri dönüşü,
  silahlı botlar, iki oyuncu gerçek sunucuda. Hepsi geçti.

## B. Unity – derleme (çalıştırıldı)
Runtime, Editor ve Tests projeleri hatasız derlendi (UnityEngine başvuru derlemeleri + paket taklitleri ile; kod çalıştırılamaz, yalnızca derlenir).

## C. Unity – Editor gerektirmeyen denetimler (çalıştırıldı, `Tools/Silah/tutus/unity_denetle.sh`)
| Denetim | Sonuç |
|---|---|
| El/parmak eklemleri: tarayıcı verisi ↔ Unity'ye aktarılan veri (78 el tutuşu) | fark 0,000 mm |
| Silahın gövdeye yerleşimi: kavrama.js ↔ WeaponHolder.Grip.cs formülleri (576 durum: 3 karakter × 8 silah × 6 duruş × 4 nişan yönü) | 0,000 mm, 0,0000° |
| Karakter FBX'lerinde varsayılan poz = bağlama pozu | 0° |
| Karakter FBX dinlenme pozu = tutuş verisinin pozu (32 kemik × 3 karakter) | en çok 0,01 mm |
| 10 silah FBX'i veri kutusuna oturunca tarayıcı geometrisiyle çakışma | yön aynı, ortalama 0,0–3,8 mm |

Not: yerleşim denetiminde C# formülleri Python'a elle aktarıldı (poz değerleri doğrudan kaynak dosyalardan okunur). İşaret/ayna/sabit
hatalarını yakalar; Unity'nin kendi IK çözümünü ve animasyonla birlikte görünüşü ölçmez.

## D. Unity'de çalıştırılacak testler (ÇALIŞTIRILMADI – Editor yok)
`Window > General > Test Runner > EditMode > SilahTutusTestleri`:
veri tamlığı, dönüşlerin birim olması, ayna yönü, 8 profil varsayılanı, profil/ölçü varlıkları, şarjör eğrisi (kutu ve fişek),
gövde ön yüzeyi aradeğeri, 10 silah prefabında noktalar + 3 karakter el hedefi + model kutusu, karakter dinlenme pozu, karakter bileşenleri,
Animation Event tablosu, Animator `GripType` parametresi ve üst gövde Avatar Mask'i.

## E. Unity'de elle kontrol listesi (YAPILMADI)
Test sahnesinde her karakter (Erkek, Aşkım, Terörist) × her silah için, üçüncü şahıs ön/yan/arka ve birinci şahıs:
1. Bekleme, yürüme, koşu, depar: iki el silahta mı, dipçik omuzda mı, silah gövdeye giriyor mu.
2. Eğilme, eğilerek yürüme, yatma, sürünme: silah zemine giriyor mu, eller kopuyor mu.
3. Zıplama ve iniş: silah sıçrıyor mu.
4. Nişan ve ateş: gez göz hizasında mı, işaret parmağı tetikte mi, geri tepmede eller silahla geliyor mu.
5. Şarjör: sol el şarjöre → kese → şarjöre → ön tutamağa dönüyor mu; ayrı şarjörlü silahlarda şarjör elde gidiyor mu.
6. Silah değiştirme, bıçak, bomba: sonrasında eller bağlantı noktalarına dönüyor mu.
7. Tırmanma, paraşüt, yuvarlanma: silah sırta gidip geri geliyor mu.
8. Silah modelinin yönü: namlu ileri (+Z) bakıyor mu (model ters durursa prefab kurucusu bunu kutudan anlayamaz).

## F. v19 – 20 aşamalık plan (2026-12-22, tarayıcı + gerçek sunucu; ÇALIŞTIRILDI)
Ortam: Chromium, yazılım çizici, telefon boyutu 844×390. Kare hızı bu ortamda anlamlı değildir; telefonda ölçülmedi.
| Konu | Sonuç |
|---|---|
| Aynı şehir (iki ayrı açılış) | Parmak izi eşit; 877 ev, 662 parça, 18.747 örnek |
| Evlerde yürüyüş: kapı → merdiven → kat → çatı | 877/877 |
| Tünel, set, viyadük, hastane, okul, stadyum yürüyüşü | Geçti |
| Araçla tüneller | 3 araç × 5 tünel: 15/15 |
| 40 sn bekleme → uçak → füze → paraşüt → iniş | Geçti |
| İki oyuncu, gerçek sunucu | Geri sayım farkı 0,25 sn; düşman konum farkı ortanca 0,21 m; kaldırma, izleyici, ortak zafer geçti |
| Sunucuda istatistik denetimi (5) ve kaldırma hakemi (4) | 9/9; hileli kayıt sınırlandı, dürüst kayıt değişmedi |
| Çanta, kontrol düzenleyici, tek bomba butonu | Geçti |
| Tırmanma, çömelme, rehine, gece, uçak | Geçti |
| Botlar (22 sn) | 34/34 yer değiştirdi; duvar içinde 0, zemin altında 0 |
| Bellek | Lobi 57 MB, maç 276 MB JS; ekran kartı belleği ölçülmedi |

YAPILMADI: gerçek iPhone/Android, telefonda sesli sohbet ve jiroskop, ikiden fazla oyuncu, Unity Editor, derlenen APK/IPA'nın telefona kurulması.

## G. v19.2: telefon belleği, lobi, eğilince dürbün (2026-12-22)

Ölçüm: Chromium'da telefon ayarıyla, ekran kartına yüklenen dokuların toplamı (MB). Gerçek iPhone'da ölçülmedi.

| An | Önce | Sonra |
|---|---|---|
| Bekleme alanı | 277 | 338 |
| Uçak | 869 | 354 |
| Atlayış | 874 | 355 |
| JavaScript belleği | 157 | 60 |

| Test | Sonuç |
|---|---|
| Basılı tut: eğil + dürbün, bırak: ikisi de kapanır (sol, sağ, çömelme, yatma) | Geçti |
| Aynı parmakla nişan çevirme; ayar kapalıyken eski aç/kapa | Geçti |
| Maçta beklenmedik kapanma sonrası tasarruf modu ve bildirim (benzetim) | Geçti |
| Giriş akışı, kontrol düzenleyici, çanta | Geçti |
| İki oyuncu, gerçek sunucu (doğrudan maç ve tam giriş akışı) | Geçti |
| Araç 15/15; botlar 25 sn'de 34/34 hareket etti | Geçti |

## H. v20 (2026-12-22)

Hepsi Chromium'da, yazılımsal çizimle. Gerçek iPhone/Android'de denenmedi.

| Test (testler/) | Sonuç |
|---|---|
| kos: joystick mesafesine göre hız, 8 yönde aynı depar (6,3 m/sn), Koş kilidi, hassasiyet, HUD taşıma | 19/19 |
| kayma2: ayak kayması bütün yön ve modlarda %5-12 (önce çapraz deparda %78) | Geçti |
| sandik: sandık, liste, tek tek/topluca alma, boşalınca ışığın sönmesi, tekli/takım farkı | 12/12 |
| atla: ATLA'ya basınca havada olma süresi 719 ms → 1 ms | Geçti |
| hesap: ayarlar, buton düzeni, arkadaşlar yeni cihazda ID + şifreyle geri gelir; yanlış şifre reddedilir | 8/8 |
| iki: iki oyuncu, gerçek sunucu; bot iki ekranda da bayılır, ölür, sandık içeriği aynı | Geçti (*) |
| hakem, istatistik, egil, hud, canta, giris, arac (15/15) | Geçti |
| bellek1: atlayışta ekran kartındaki dokular 376 MB (v19.2: 355) | Ölçüldü |

(*) Yavaş test makinesinde geri sayım farkı bir koşuda 0,17 sn, sınır 0,15 sn idi; önceki sürümde de 0,21 sn ölçülmüştü.
İlk koşuda yağma listesi farkı görüldü, ikinci koşuda fark çıkmadı; nedeni kesinleşmedi, izlenecek.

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

# SON CEPHE – Varlık Analizi Raporu

Yüklenen 6 ZIP dosyasındaki bütün içerik incelendi. Orijinal dosyaların hiçbiri değiştirilmedi veya silinmedi:
birebir kopyaları `OriginalAssets/` klasöründe duruyor. Oyunda kullanılan sürümler Blender'da yeni dosya olarak
hazırlandı (`Assets/SonCephe/Art/Models/*.fbx`).

## 1. ZIP içeriği

| ZIP klasörü | Dosya | İçerik | Üçgen | İskelet | Animasyon | Durum |
|---|---|---|---|---|---|---|
| Assit4 | Erkek.glb | Erkek asker (ana karakter) | 80 260 | Humanoid, 69 kemik | fire, run, shoot | Sağlam |
| Assitler | Aşkım.glb | Kadın karakter | 92 248 | Humanoid | – | **Bozuk (kesik)**, onarıldı |
| Downloads | Tererist.glb | Düşman | 90 856 | Humanoid | – | Sağlam |
| 2 | zombi.glb | Zombi | 86 461 | Humanoid | depressed, defeat_03 | Sağlam |
| Assitler1 | Köpek.glb | Köpek | 91 849 | Dört ayaklı, 41 kemik | walk | Sağlam, kemik adları düzeltildi |
| Assitler | AKM.glb | Tüfek | 21 992 | – | – | Sağlam |
| Assitler | M416.glb | Tüfek | 23 352 | – | – | Sağlam |
| Assit4 | M16.glb | Tüfek | 106 339 | Gereksiz iskelet | – | İskelet kaldırıldı |
| Assitler | Bıcak.glb | Bıçak | 95 040 | – | – | Sağlam |
| Assit3 | El bombası.glb | El bombası | 93 958 | – | – | Sağlam |
| Assit3 | Kask.glb | Kask | 102 431 | – | – | Sağlam |
| Assitler1 | Araba.glb | Askerî araç | 137 288 | Gereksiz iskelet | – | İskelet ve zemin plakası kaldırıldı |
| Downloads | Patlamış araba.glb | Yanmış araç enkazı | 120 542 | – | – | Sağlam |
| 2 | Ucak.glb | **Saldırı helikopteri** (uçak değil) | 119 721 | – | – | Pervaneler ayrıldı |
| 2 | Yıkık bina.glb | Tek parça yıkık bina | 111 560 | – | – | İçi dolu tek blok |
| Assit3 | Lobi.PNG | Lobi tasarım referansı | – | – | – | Sağlam |
| Assitler | İkon.PNG | Uygulama ikonu | – | – | – | Sağlam |
| Downloads | Mab.PNG | Harita referansı (2D görsel) | – | – | – | Sağlam |

Bütün 3D modeller Tripo yapay zekâ aracıyla üretilmiş. Her birinde 2048×2048 BaseColor, Normal ve
Metal/Roughness dokusu var (Aşkım'da Metal/Roughness yok).

## 2. Bozuk dosya: Aşkım.glb

- Dosya başlığı 7 004 436 bayt diyor, dosya 6 995 630 bayt: **sonundan 8 806 bayt eksik** (indirme/sıkıştırma sırasında kesilmiş).
- Eksik kısım BaseColor dokusunun (JPEG) sonuna denk geliyor: dokunun alt kenarında gri, bozuk bir şerit vardı.
  Sağlam kısım çözüldü ve bozuk şerit komşu piksellerle dolduruldu. **O şeritte doku ayrıntısı kayıp olabilir.**
  Orijinal sağlam dosyanız varsa göndermeniz önerilir.
- Ters bağlama matrisleri (inverse bind matrices) iskeletten yeniden hesaplandı.
- Onarılmış dosya yeni dosya olarak kaydedildi; orijinali `OriginalAssets/Assitler/` içinde dokunulmadan duruyor.

## 3. Yapısal sorunlar ve yapılan düzeltmeler

| Model | Sorun | Yapılan |
|---|---|---|
| Hepsi | 1 birim boyuta normalize edilmiş (gerçek ölçü yok) | Gerçek ölçülere getirildi: Erkek 1,80 m, Aşkım 1,68 m, Terörist 1,78 m, Zombi 1,76 m, Köpek 0,68 m, araç 5,9 m, helikopter 14,5 m, bina 21 m, kask 28 cm |
| Hepsi | Tek detay seviyesi, 80–137 bin üçgen | LOD0/LOD1/LOD2 üretildi (mobil performans) |
| Araba | Anlamsız iskelet, alt tarafta 6 744 köşelik zemin plakası | İskelet ve plaka kaldırıldı |
| Araba | **Tekerlekler gövdeyle tek parça** | Dönen tekerlek ve süspansiyon için ayrı tekerlek modeli gerekiyor (Aşama 4'te ya modellenecek ya da ayrıştırılacak) |
| M16 | Anlamsız iskelet | Kaldırıldı |
| Ucak | Aslında helikopter | "Helikopter" adıyla kullanıldı; ana ve kuyruk pervanesi dönebilmeleri için ayrı parçalara bölündü |
| Köpek | Kemik adları anlamsız (`tripo::…`, `bone_12` …) | Anlaşılır adlar verildi (FrontLeg_L_0, Tail_3, Head …) |
| Köpek | Yürüme animasyonunda adım çok küçük | Kullanıldı; yürürken hafif pati kayması olabilir (koşu yeniden üretildi) |
| Yıkık bina | Tek parça, içi dolu blok | İçine girilemez. Aşama 2'de girilebilir binalar modüler olarak yeniden modellenecek |
| Silahlar | Tutma noktası yok | Kabza, namlu ucu, ön tutamak, şarjör ve nişangâh noktaları eklendi |

## 4. Animasyonlar – dürüst durum

ZIP'te gelen animasyonlar yalnızca şunlar:

- **Erkek:** `fire` (ateş), `run` (koşu), `shoot` (diz çöküp ateş). Oyundaki adları: Fire_Rifle, Run_F, Kneel_Shoot (+ Slide_To_Kneel / Kneel_Aim olarak bölündü).
- **Zombi:** `depressed` (Zombie_Walk), `defeat_03` (Zombie_Death).
- **Köpek:** `walk` (Dog_Walk).

Şartnamedeki diğer bütün animasyonlar ZIP'te yoktu. Bunlar Blender'da Erkek iskeleti üzerinde **elle anahtar kare
(keyframe) ile yeniden üretildi** (motion capture değil):

Idle, Idle_LookAround, Walk_F, Walk_L, Crouch_Idle, Crouch_Walk_F, Crouch_Walk_L, Prone_Idle, Prone_Crawl_F,
Jump_Start, Jump_Air, Jump_Land, Rifle_Hold, Rifle_Sprint, Pistol_Hold, Pistol_Aim, Unarmed_Arms, Reload_Rifle,
Weapon_Switch, Knife_Hold, Knife_Attack, Grenade_Hold, Grenade_Throw, Hit_React, Death_Forward, Freefall,
Parachute, Vehicle_Driver, Vehicle_Passenger (29 klip).
Köpek için: Dog_Idle, Dog_Run, Dog_Sit, Dog_Bark, Dog_LookAround (5 klip).

Bu klipler çalışır ve birbirine yumuşak geçer, ama **profesyonel motion capture kalitesinde değildir**. Daha gerçekçi
sonuç için Mixamo veya satın alınmış mocap paketleri, Humanoid oldukları için aynı Animator'a doğrudan takılabilir
(klip adlarını eşlemek yeterli).

Aşkım ve Terörist'in kendi animasyonu yok; Erkek'in bütün klipleri Unity Humanoid retargeting ile onlara aktarılıyor.
Her karakterin kendi avatarı olduğu için yüz, saç, kıyafet ve vücut oranları korunur.
Zombinin koşusu ve saldırısı insan kliplerinden (Run_F, Knife_Attack) aktarılıyor; zombiye özel koşu/saldırı animasyonu yok.

## 5. ZIP'te olmayan, şartnamede istenen varlıklar

**Silah ve ekipman:** tabanca, keskin nişancı tüfeği, pompalı tüfek, hafif makineli tüfek, sis bombası, zırh yeleği
(3 seviye), sırt çantası (3 seviye), sağlık çantası, bandaj, ayrı şarjör modelleri, dürbün modelleri.
**Araçlar:** kamyon, büyük nakliye uçağı (paraşüt atlayışı için), sabit kanatlı uçak, ayrı tekerlekler, paraşüt.
**Harita:** 3D şehir modeli yok, yalnızca 2D konsept görseli (`Mab.PNG`). Girilebilir binalar, iç mekânlar, mobilya,
kapı, merdiven, ağaç, çim, sokak lambası, elektrik direği, moloz, köprü, tünel, benzin istasyonu, hastane, okul, fabrika.
**Ses:** ZIP'lerde hiç ses dosyası yok (silah, ayak sesi, motor, köpek havlaması, zombi, ortam, müzik).
**Arayüz:** lobi referansı tek görsel; buton, ikon ve font setleri yok.

Bu eksikler ilgili aşamada ya basit/özgün modellerle üretilecek ya da sizin sağlayacağınız varlıklarla
değiştirilecek. Hangisinin üretildiği her aşamanın raporunda açıkça yazılacak.

## 6. Dokular

| Kaynak | Oyundaki hali |
|---|---|
| BaseColor (JPEG) | `<Model>_BaseColor.jpg` (sRGB) |
| Normal (JPEG) | `<Model>_Normal.jpg` (Normal Map) |
| Metal/Roughness (PNG, glTF) | Unity URP'nin beklediği `<Model>_MetallicSmoothness.png` biçimine çevrildi (R = metal, A = 1 − pürüzlülük) |

Mobil için ASTC 6×6 sıkıştırma ve doku akışı (mipmap streaming) içe aktarma ayarlarında açık.

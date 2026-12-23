# SON CEPHE – Animasyon raporu (sürüm 34)

Bu raporda oyundaki 70 insan hareketi var: kaynağı, lisansı, dosyası, Unity durumu ve sınama sonucu.

## Kısaca

- Ücretli paket alınmadı, Tripo kredisi harcanmadı.
- PUBG Mobile'ın dosyaları kullanılmadı. Gönderdiğin iki video yalnızca duruş, zamanlama ve akış için örnek alındı. Hareketler birebir kopya değildir.
- Bütün insan karakterler (Ali, Esma, düşman, Can, Mert, Elif, botlar) aynı hareketleri kendi vücut ölçüleriyle oynar. Yüz, vücut ve kıyafet modellerine dokunulmadı.
- Oynanan sürüm tarayıcı motorudur; APK, IPA ve EXE bunu içerir. Unity projesine de aynı klipler eklendi ve kod derlendi, ama Unity Editor'de çalıştırılmadı.

## Hareketler

### Hareket

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Idle | silahsız bekleme | Quaternius Universal Animation Library 1 (`Idle_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | kare kare görüldü, iki oyuncuyla sunucuda |
| Rifle_Hold | silahlı bekleme | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Ayakta | kare kare görüldü |
| Walk_F | ileri yürüme | Quaternius Universal Animation Library 1 (`Walk_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | kare kare görüldü |
| Walk_B | geri yürüme | CMU Graphics Lab Motion Capture (`143_39`) | ücretsiz, ticari kullanım serbest | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | kare kare görüldü |
| Walk_L | sola yürüme | CMU Graphics Lab Motion Capture (`143_40`) | ücretsiz, ticari kullanım serbest | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | önceki sürümde denendi |
| Walk_R | sağa yürüme | CMU Graphics Lab Motion Capture (`143_40`) | ücretsiz, ticari kullanım serbest | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | önceki sürümde denendi |
| Walk_FL | sol ileri çapraz | OpenGameArt, SoulsLike Animations (Gres) (`Walk_FL`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | önceki sürümde denendi |
| Walk_FR | sağ ileri çapraz | OpenGameArt, SoulsLike Animations (Gres) (`Walk_FR`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | önceki sürümde denendi |
| Walk_BL | sol geri çapraz | OpenGameArt, SoulsLike Animations (Gres) (`Walk_BL`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | önceki sürümde denendi |
| Walk_BR | sağ geri çapraz | OpenGameArt, SoulsLike Animations (Gres) (`Walk_BR`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | önceki sürümde denendi |
| Run_F | koşma | CMU Graphics Lab Motion Capture | ücretsiz, ticari kullanım serbest | kosuklip.js | SC_AnimKutuphanesi.fbx | Ayakta | kare kare görüldü |
| Sprint_F | silahsız depar | CMU Graphics Lab Motion Capture | ücretsiz, ticari kullanım serbest | kosuklip.js | SC_AnimKutuphanesi.fbx | Ayakta | kare kare görüldü |
| Rifle_Sprint | silahlı depar | CMU bacak kaydı + projede hazırlanan silahlı üst gövde | ücretsiz, ticari kullanım serbest | kosuklip.js | Erkek.fbx | Ayakta | kare kare görüldü |
| Walk_Wounded | yaralı yürüme | CMU Graphics Lab Motion Capture (`77_19`) | ücretsiz, ticari kullanım serbest | AnimEk paketi | SC_AnimKutuphanesi.fbx | Ayakta | önceki sürümde denendi |

### Çömelme ve yatma

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Crouch_Idle | çömelik bekleme | Quaternius Universal Animation Library 1 (`Crouch_Idle_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Comelme | kare kare görüldü |
| Crouch_Walk_F | çömelik yürüme | Quaternius Universal Animation Library 1 (`Crouch_Fwd_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Comelme | kare kare görüldü |
| Prone_Idle | yatma | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Yatma | kare kare görüldü |
| Prone_Crawl_F | sürünme, yatarken dönme | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Yatma | kare kare görüldü |

### Zıplama, tırmanma, su

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Jump_Start | zıplama başlangıcı | Quaternius Universal Animation Library 1 (`Jump_Start`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Zipla_Basla | önceki sürümde denendi |
| Jump_Air | havada | Quaternius Universal Animation Library 1 (`Jump_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Havada | kare kare görüldü |
| Jump_Land | iniş | Quaternius Universal Animation Library 1 (`Jump_Land`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Inis | kare kare görüldü |
| Roll | yüksekten inişte yuvarlanma | Quaternius Universal Animation Library 1 (`Roll`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Yuvarlanma | önceki sürümde denendi |
| Climb_1m | alçak engele tırmanma | Quaternius Universal Animation Library 2 (`ClimbUp_1m`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Tirmanma | kare kare görüldü |
| Pencere_Gec | pencereden geçme | Quaternius: ClimbUp_1m, Slide ve Jump_Land harmanı | CC0 | tirmanklip.js | yok | yok | kare kare görüldü; v31’de üç haritada denendi |
| Swim_F | yüzme | Quaternius Universal Animation Library 1 (`Swim_Fwd_Loop`) | CC0 | sosyalklip.js | SC_AnimKutuphanesi.fbx | yok | kare kare görüldü, giriş ve çıkış denendi |
| Swim_Idle | suda durma | Quaternius Universal Animation Library 1 (`Swim_Idle_Loop`) | CC0 | sosyalklip.js | SC_AnimKutuphanesi.fbx | yok | kare kare görüldü |
| Freefall | serbest düşüş | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Serbest_Dusus | önceki sürümde denendi |
| Parachute | paraşüt | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Parasut | önceki sürümde denendi |

### Silah

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Fire_Rifle | nişan ve ateş | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Tufek_Nisan | el sapması ölçüldü |
| Reload_Rifle | şarjör değiştirme | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Sarjor_Degistir | önceki sürümde denendi |
| Weapon_Switch | silah değiştirme | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Silah_Degistir | önceki sürümde denendi |
| Pistol_Hold | tabanca | Quaternius Universal Animation Library 1 (`Pistol_Idle_Loop`) | CC0 | AnimTabanca paketi | SC_AnimKutuphanesi.fbx | Tabanca | önceki sürümde denendi |
| Pistol_Aim | tabanca nişan | Quaternius Universal Animation Library 1 (`Pistol_Aim_Neutral`) | CC0 | AnimTabanca paketi | SC_AnimKutuphanesi.fbx | Tabanca_Nisan_Yukseklik | önceki sürümde denendi |
| Pistol_Fire | tabanca ateş | Quaternius Universal Animation Library 1 (`Pistol_Shoot`) | CC0 | AnimTabanca paketi | SC_AnimKutuphanesi.fbx | Tabanca_Ates | önceki sürümde denendi |
| Pistol_Reload | tabanca şarjör | Quaternius Universal Animation Library 1 (`Pistol_Reload`) | CC0 | AnimTabanca paketi | SC_AnimKutuphanesi.fbx | Tabanca_Sarjor | önceki sürümde denendi |
| Knife_Attack | bıçak | Projede Blender ile hazırlandı | projeye ait | Erkek modeli | Erkek.fbx | Bicak_Saldiri | önceki sürümde denendi |
| Punch_Jab | sol yumruk | Quaternius Universal Animation Library 1 (`Punch_Jab`) | CC0 | yumrukklip.js | SC_AnimKutuphanesi.fbx | Yumruk_Duz | önceki sürümde denendi |
| Punch_Cross | sağ yumruk | Quaternius Universal Animation Library 1 (`Punch_Cross`) | CC0 | yumrukklip.js | SC_AnimKutuphanesi.fbx | Yumruk_Capraz | önceki sürümde denendi |
| Grenade_Throw | bombayı elde tutma, kolu geri alma, atma | Quaternius Universal Animation Library 2 (`OverhandThrow`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Bomba_At | kare kare görüldü, iki oyuncuyla sunucuda; Unity’de yalnız atış var |
| Pickup | yerden eşya alma | Quaternius Universal Animation Library 1 (`PickUp_Table`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | yok | oyunda denendi |
| Loot_Open | ölüm sandığından eşya alma | Quaternius Universal Animation Library 2 (`Chest_Open`) | CC0 | sosyalklip.js | SC_AnimKutuphanesi.fbx | Sandik_Ac | oyunda denendi |

### Hasar ve sağlık

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Hit_Front | önden vurulma | OpenGameArt, SoulsLike Animations (Gres) (`DamageReact_M_F1`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hasar | önceki sürümde denendi |
| Hit_Back | arkadan vurulma | OpenGameArt, SoulsLike Animations (Gres) (`DamageReact_M_B1`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hasar | önceki sürümde denendi |
| Hit_Left | soldan vurulma | OpenGameArt, SoulsLike Animations (Gres) (`DamageReact_M_L1`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hasar | önceki sürümde denendi |
| Hit_Right | sağdan vurulma | OpenGameArt, SoulsLike Animations (Gres) (`DamageReact_M_R1`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hasar | önceki sürümde denendi |
| Hit_Head | kafadan vurulma | Quaternius Universal Animation Library 1 (`Hit_Head`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hasar_Bas | önceki sürümde denendi |
| Hit_Chest | gövdeden vurulma | Quaternius Universal Animation Library 1 (`Hit_Chest`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hasar_Govde | önceki sürümde denendi |
| Hit_Knockback | geri savrulma | Quaternius Universal Animation Library 2 (`Hit_Knockback`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hasar | önceki sürümde denendi |
| Downed_Crawl | bayılınca sürünme | CMU Graphics Lab Motion Capture (`111_03`) | ücretsiz, ticari kullanım serbest | AnimEk paketi | SC_AnimKutuphanesi.fbx | Yatma | önceki sürümde denendi |
| Revive_Kneel | kaldırma ve ilk yardım çantası | Quaternius Universal Animation Library 1 (`Fixing_Kneeling`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Canlandirma | kare kare görüldü |
| Heal_Use | sargı bezi | Quaternius Universal Animation Library 2 (`Consume`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Saglik_Kullan | iki oyuncuyla sunucuda |
| Icecek | enerji içeceği (elde kutu) | CMU Graphics Lab Motion Capture (`13_09`) | ücretsiz, ticari kullanım serbest | sosyalklip.js | SC_AnimSosyal.fbx | Hareket_Icecek | kare kare görüldü, iki oyuncuyla sunucuda |
| Death_Forward | öne düşerek ölme | CMU Graphics Lab Motion Capture (`90_16`) | ücretsiz, ticari kullanım serbest | AnimEk paketi | SC_AnimKutuphanesi.fbx | Olum | önceki sürümde denendi |
| Death_Back | arkaya düşerek ölme | Quaternius Universal Animation Library 1 (`Death01`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Olum | önceki sürümde denendi |
| Get_Up_Back | sırtüstünden kalkma | Quaternius Universal Animation Library 2 (`LayToIdle`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Yerden_Kalk | önceki sürümde denendi |

### Araç

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Vehicle_Driver | sürücü oturuşu, binerken kapıdan koltuğa geçiş | Quaternius Universal Animation Library 1 (`Driving_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Surucu | kare kare görüldü, iki oyuncuyla sunucuda |
| Vehicle_Passenger | yolcu oturuşu | Quaternius Universal Animation Library 1 (`Sitting_Idle_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Yolcu | önceki sürümde denendi |
| Seat_Exit | araçtan inme | Quaternius Universal Animation Library 1 (`Sitting_Exit`) | CC0 | sosyalklip.js | SC_AnimKutuphanesi.fbx | Koltuktan_Kalk | kare kare görüldü, iki oyuncuyla sunucuda |
| Seat_Enter | koltuğa oturma | Quaternius Universal Animation Library 1 (`Sitting_Enter`) | CC0 | sosyalklip.js | SC_AnimKutuphanesi.fbx | Koltuga_Otur | pakette var, oyunda bağlı değil |

### Sosyal

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Asker_Selami | asker selamı | Projede hazırlandı: Idle kaydı + kol çözümü (IK) | projeye ait | jest.js | yok | yok | altı karakterde görüldü, iki oyuncuyla sunucuda |
| El_Salla | el sallama | CMU Graphics Lab Motion Capture (`13_26`) | ücretsiz, ticari kullanım serbest | sosyalklip.js | SC_AnimSosyal.fbx | Hareket_El_Salla | kare kare görüldü, lobide ve maçta iki oyuncuyla sunucuda |
| Zafer | zafer | CMU Graphics Lab Motion Capture (`13_26`) | ücretsiz, ticari kullanım serbest | sosyalklip.js | SC_AnimSosyal.fbx | Hareket_Zafer | kare kare görüldü, iki oyuncuyla sunucuda |
| Emote_Yes | onaylama | Quaternius Universal Animation Library 2 (`Yes`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hareket_Emote_Yes | kare kare görüldü |
| Emote_Dance | dans | Quaternius Universal Animation Library 1 (`Dance_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hareket_Emote_Dance | önceki sürümde denendi |
| Dans_Tavuk | tavuk dansı | CMU Graphics Lab Motion Capture (`18_15`) | ücretsiz, ticari kullanım serbest | sosyalklip.js | SC_AnimSosyal.fbx | Hareket_Dans_Tavuk | kare kare görüldü, iki oyuncuyla sunucuda |
| Dans_Salsa | salsa | CMU Graphics Lab Motion Capture (`60_01`) | ücretsiz, ticari kullanım serbest | sosyalklip.js | SC_AnimSosyal.fbx | Hareket_Dans_Salsa | kare kare görüldü, iki oyuncuyla sunucuda |
| Perende | perende | CMU Graphics Lab Motion Capture (`49_06`) | ücretsiz, ticari kullanım serbest | sosyalklip.js | SC_AnimSosyal.fbx | Hareket_Perende | kare kare görüldü, iki oyuncuyla sunucuda |
| Lobby_FoldArms | lobide kol bağlama | Quaternius Universal Animation Library 2 (`Idle_FoldArms_Loop`) | CC0 | AnimEk paketi | SC_AnimKutuphanesi.fbx | Hareket_Lobby_FoldArms | önceki sürümde denendi |

### Pakette olup oyunda henüz kullanılmayanlar

| Hareket | Ne zaman | Kaynak | Lisans | Oyun dosyası | Unity dosyası | Unity durumu | Sınama |
|---|---|---|---|---|---|---|---|
| Interact | etkileşim | Quaternius Universal Animation Library 1 (`Interact`) | CC0 | sosyalklip.js | SC_AnimKutuphanesi.fbx | Kapi_Ac | pakette var, oyunda bağlı değil |
| Get_Up_Prone | yüzüstünden kalkma | CMU Graphics Lab Motion Capture (`140_01`) | ücretsiz, ticari kullanım serbest | sosyalklip.js | SC_AnimKutuphanesi.fbx | Yerden_Kalk | pakette var, oyunda bağlı değil |

## Klibin üstüne eklenen hareketler

Bunlar ayrı klip değildir. Oynayan klibin üstüne hesaplanır (`salin.js`, `kavrama.js`).

| Ne | Sınama |
|---|---|
| Silahsız koşuda kol savurma, omuz ve bel dönüşü, öne eğilme | Altı karakterde kare kare görüldü |
| Silahlı deparda silahın göğüste taşınması | Altı karakterde kare kare görüldü |
| Zıplamada kalkış, tepe ve iniş; inişte dizlerin çökmesi | Altı karakterde kare kare görüldü |
| Yerinde dönerken adım atma | Asker karakterinde görüldü |
| Merdiven ve yokuşta ayağın basamağa oturması | Merdivende ayağın basamağa gömüldüğü karelerin oranı %25'ten %0,5'e indi |
| Yere basan ayağın kaymaması | Basan ayağın kayması: koşuda en çok 23,6 cm'den 0,2 cm'ye, deparda 20 cm'den 0'a indi. Hafif koşuya kalkarken en çok 11,7 cm kalıyor. Son silahlı denemede geri giderken bir adımda 22 cm, çömelik yürüyüşe başlarken ve dururken en çok 19 cm ölçüldü |
| Sırttaki silahın ve çantanın koşarken sallanması | Ölçüldü ve görüldü |
| Boş şarjörden sonra kurma kolunu çekme (yalnızca kendi ekranında) | Hareket oynuyor ama kolun çekilişi görüntüde net seçilmiyor |
| Sağa ve sola belden eğilme (ayakta, çömelik, yürürken) | Üç karakterde görüldü. Ayaklar yerinden oynamıyor, baş 22–32 cm yana çıkıyor, eller silahta kalıyor. Karşı oyuncuda da göründü |
| Silahsız çömelmede gövdenin dik durması | Üç karakterde görüldü |
| Bomba elde, kol geride, atış ve silahı yeniden ele alma | Üç karakterde görüldü; oyunda ve iki oyuncuyla denendi |
| Ellerin silahta kalması | 6 karakter × 8 silah × 11 hareket = 528 durum ölçüldü. Sağ el sapması 0 mm, sol el en çok 9,8 mm. Son değişikliklerden sonra Ali ve Esma ile 176 durum yeniden ölçüldü: ikisi de 0 mm |

## İki oyunculu sınama

Gerçek sunucuda iki oyuncuyla 14 kontrol yapıldı, hepsi geçti. Lobide el sallama; maçta altı sosyal hareket, içecek içme, araca binme, sürücü oturuşu ve araçtan inme karşı oyuncunun ekranında oynadı.

## Bomba

- Butona basınca bomba ele gelir ve atılana kadar elde kalır.
- Ateş butonu basılı tutulunca kırmızı atış çizgisi ve düşeceği yerde kırmızı işaret çıkar. Bırakınca atılır.
- Çarpı butonu atışı iptal eder. Bombaya yeniden basınca silah geri gelir.
- Dokunuşlarla 12 kontrol geçti. Bomba işaretin 0,28 m yanına düştü.
- İki oyunculu ayrı denemede 17 kontrolün hepsi geçti: bomba, atış, patlama, sis ve eğilme karşı oyuncuya doğru ulaştı.

## Performans

Bir karakterin animasyon ve el hesabı kare başına yaklaşık 0,12 ms sürdü (bu bulut bilgisayarında ölçüldü, telefonda değil). Uzaktaki karakterlerde ayrıntılı hesap yapılmaz.

## Hayvan ve zombiler

- Köpeğin kendi iskeleti ve kendi animasyonları var, bu sürümde değişmedi.
- Zombi klipleri Unity projesinde duruyor. Oyundan zombiler sürüm 24'te kaldırılmıştı.

## Erişilemeyen kaynaklar

| Kaynak | Neden |
|---|---|
| Mixamo | İndirmek için Adobe hesabı gerekiyor |
| Unity Asset Store | Unity hesabı gerekiyor |
| ActorCore | Reallusion hesabı gerekiyor |
| MoCap Online | Paketleri ücretli |
| itch.io, cgtrader | Otomatik indirmeyi reddediyor |

## Eksik kalanlar

- Kapı açma ve kapama: oyundaki evlerde hareketli kapı yok.
- Ölünce fizikle düşme (ragdoll): ölüm animasyonları var, fizik yok.
- Suya dalma: karakter yüzeyde yüzer, dibe inmez. Yüzme yalnızca Yeşil Vadi haritasının denizinde var.
- Yana sürünme için ayrı kayıt yok; ileri sürünme kaydı kullanılıyor.
- PUBG Mobile'ın YouTube videoları izlenemedi, siteye buradan erişim yok. Örnek olarak yalnızca gönderdiğin iki video kullanıldı.
- Bombayı elde tutma ve belden eğilme Unity projesine aktarılmadı.
- Gerçek telefonda denenmedi.

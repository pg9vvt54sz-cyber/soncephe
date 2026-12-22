# SON CEPHE – Devam Noktası (kaldığımız yer)

Son güncelleme: 2026-12-21

## Aşama durumu
| Aşama | Durum |
|---|---|
| 1 – Karakter ve animasyon sistemi | Bitti, teslim edildi (`SonCephe_Asama1.zip`) |
| 2a – Harita doku kütüphanesi (PBR, 28 malzeme) | Bitti: `Assets/SonCephe/Art/Map/Textures` |
| 2b – Bina ve iç mekân üreticisi | Büyük kısmı bitti (13 bina tipi, hepsi yürünebilirlik testinden geçti) |
| 2b+ – Tripo ile gerçekçi modeller | Bitti: 11 model (Art/Map/Tripo), ~14 HD üretim |
| 2c – Prop kiti (uçak enkazı, harabeler, araç enkazları, ağaçlar, sokak eşyası) | Bitti: 42 prosedürel prop (Tools/HaritaUretici/pgen_props.py → Art/Map/Proplar, _proplar.json) + Art/Map/_malzemeler.json (68 malzeme) |
| 2d – Harita düzeni (Mab.PNG'ye göre), arazi, yollar | Bitti: hgen_layout.py (2048x2048 m; 3189 yerleşim, 8798 ağaç, yükseklik RAW 1025, splat 1024, mini harita) + hgen_roads.py (52 yol hücresi FBX, 2 köprü, nehir) |
| 2e – Unity harita kurulumu (LOD, collider, NavMesh, kapılar, loot, akışlı yükleme) | Bitti (derlendi, Unity'de çalıştırılmadı): Scripts/Editor/SCMapBuilder.cs, Scripts/Runtime/Map/*, Tests/Editor/Asama2HaritaTestleri.cs; Cycles önizleme: Tools/HaritaUretici/city_preview.py |
| 3 – Oynanış (mermi/hasar, can-kask-zırh, envanter, loot üretimi, el bombası, ölüm/izleme, maç sonu) | Bitti (derlendi, Unity'de çalıştırılmadı), SonCephe_Asama3.zip |
| 4 – Araçlar ve uçaktan atlama/paraşüt | BİTTİ (SonCephe_Asama4.zip) |
| 4+ – Araçlar, düşmanlar, gece/zombi, lobi, çok oyunculu, mobil arayüz, derleme | Sonra |

## Üretilen binalar (`Assets/SonCephe/Art/Map/Binalar/*.fbx` + `_binalar.json`)
Apt_A1, Apt_A2 (hasarlı, dükkânlı), Okul_1, Hastane_1 (hasarlı), Ev_1, Ev_2 (çatısı çökmüş),
Ev_3 (düz çatı, çatıya çıkış), Dukkan_1 (4 dükkân, bir çatı çökmüş), Depo_1 (testere çatı, asma kat),
Fabrika_1 (baca, çatı enkazı), Otopark_1 (3 kat, %15 rampa), Benzinlik_1, Kule_1 (gözetleme kulesi).

Her binada:
- LOD0 / Detay / Ic (mobilya) / LOD1 / LOD2 / COL nesneleri,
- menteşesi doğru konumda Kapi_NN kapı kanatları,
- JSON'da loot noktaları, ışıklar, girişler, araç enkazı yuvaları (props) ve yürünebilirlik sonucu.

Önizlemeler: `Belgeler/Onizleme/*.jpg`

## Üretici araçlar (`Tools/HaritaUretici/`)
- `tex_lib.py`: dokular
- `bgen_core.py`, `bgen_build.py`, `bgen_furn.py`, `bgen_plans.py`, `bgen_plans2.py`: bina üreticisi
- `bgen_variants.py`: varyant listesi
- `bgen_run.py`: çalıştırıcı. Kullanım: `python -I bgen_run.py -- all [noprev noexport noverify]`

Ortam: Python 3.13 venv, `pip install bpy==5.3.1 numpy scipy pillow`. Önizleme render'ı için apt ile `libegl1 libegl-mesa0 libgl1-mesa-dri` gerekir.

## Tripo ilerlemesi (Assets/SonCephe/Art/Map/Tripo/<ad>/)
Bağlantı: Tripo Studio MCP bağlayıcısı (kullanıcının hesabı). İndirme sunucusu tripo-data.rg1.data.tripo3d.com ortam ağ listesine eklendi.

İşleme hattı:
- GLB, EXT_meshopt sıkıştırmalı geliyor. Çözme: `scratchpad/gltf/decode.mjs` (npm `@gltf-transform/core`, `@gltf-transform/extensions`, `meshoptimizer`).
- Ardından `Tools/HaritaUretici/tripo_proc.py`: otomatik düzleme (SC_LEVEL=0 ile kapatılır), ölçek (`<yükseklik>` ya da `L=<uzunluk>`), LOD1/LOD2/COL, URP dokuları.

Hazır modeller:
- Harabe_Apt_1 (Mab.PNG kırpıntısından; 31x19x15,5 m)
- Depo_Tripo_1 (kırpıntıdan; basık, arka plan için)
- Tugla_Bina_1 (kırpıntıdan)
- Ucak_Enkaz_1 (metinden; C-130 tipi; çok iyi)
- Harabe_Apt_2 (metinden; 5 katlı Sovyet tipi blok, 27x18x16.5 m; iyi)
- Otobus_Enkaz_1 (metinden; paslı PAZ tipi otobüs, L=7.5 m; iyi)
- Harabe_Ev_1 (metinden; bahçe çitli 2 katlı ev, 7 m; biraz stilize, arka plan için)

Ders: kuşbakışı kırpıntılar kötü sonuç veriyor (yüksek apartman başarısız oldu, silindi). Metin + sokak seviyesinden tarif daha iyi.

- Kamyon_Enkaz_1 (metinden; yanmış 6x6 askerî kamyon, L=8 m; iyi)
- Tank_Enkaz_1 (metinden; paslı tank, L=9.5 m; iyi)

Gönderilen (2026-12-21 08:07), işlenecek:
- Su_Kulesi_1 (metinden; paslı su kulesi 18 m; çok iyi) — işlendi
- Harabe_Apt_3 (metinden; yanı çökmüş dar blok 19.5 m; iyi) — işlendi
Moloz yığınları artık prosedürel (prop kiti), Tripo'ya gerek yok. Ders: hava görüntüsü kırpıntısı yerine sokak seviyesinden tarif eden metin istemi çok daha iyi sonuç veriyor.
- Kullanılan HD üretim: ~10 (bakiye aracı yok; kesin kredi Tripo Studio'dan görülür).

Plan: devrilmiş askeri kamyon, tank enkazı, su kulesi, moloz yığını.

## Sıradaki adımlar (2026-12-21 güncel)
1. Aşama 2 teslim edildi: SonCephe_Asama2.zip (/home/user). Kullanıcıya önizleme render'ları gönderildi.
2. Aşama 3 – Oynanış:
   - Runtime/Combat: hitscan + mermi izi, hasar modeli (kafa/gövde/uzuv), kask/zırh seviyeleri ve dayanıklılık, düşme ve patlama hasarı.
   - Runtime/Inventory: ekipman yuvaları (ana, ikinci, tabanca, bıçak, bomba, kask, zırh, çanta), sürükle-bırak, otomatik toplama.
   - MapLootPoint'lerden loot üretimi (MapInfoAsset bölge kalitesine göre), yerdeki eşya etiketi.
   - Fizikli el bombası ve sis bombası (sekme, alan hasarı, efektler), sağlık eşyaları.
   - Ölüm, izleme modu, maç sonu ekranı (Türkçe).
3. Sonra Aşama 4 (araçlar ve uçaktan atlama), 5 (botlar, gece/gündüz, zombiler), 6 (lobi), 7 (online, UGS hesabı gerekli), 8 (mobil HUD), 9 (grafik ve derleme).

Harita kurulumunda bilinmesi gerekenler:
- Unity'de "Son Cephe/Harita/Haritayı Kur": malzemeler (Materials/Harita), prefablar (Prefabs/Harita), arazi + hücre sahneleri (Scenes/Harita), Data/Harita/HaritaBilgisi.asset.
- Yerleşim dönüşümü: Unity konumu (x, z, y), açı Euler(0, yaw, 0). Blender önizlemede (-x, -y, z) ve rot_z = -yaw.


## Aşama 3 durumu (2026-12-21)
Ortak sözleşmeler: Scripts/Runtime/Combat/CombatContracts.cs (IDamageable, IHealable, IArmorProvider, IAmmoSource, IConsumableSource, CombatEvents), Combat/Explosion.cs, Items/ItemIds.cs.
3 paralel ajan yazdı:
- A Savaş: Runtime/Combat/* (CharacterHealth, Hitbox, GunStats, WeaponController, CombatEffects), PlayerController.HandleFire, Editor/SCCombatSetup.cs (InstallOnCharacter, BuildGunStats), Tests/Editor/Asama3SavasTestleri.cs
- B Envanter: Runtime/Items/* (Inventory, InventoryModel, ItemDefinition, WorldItem, ItemPickup, LootSpawner), Runtime/UI/Inventory/*, Editor/SCItemBuilder.cs (BuildItems, InstallOnPlayer, InstallInScene), Tests/Editor/Asama3EnvanterTestleri.cs
- C Maç: Runtime/Throwables, Healing, Match, UI/Hud, Editor/SCMatchSetup.cs (InstallOnPlayer, InstallInScene), Tests/Editor/Asama3MacTestleri.cs
TAMAMLANDI (entegrasyon: Editor/SCPhase3Integration.cs; HUD bağlantısı: Runtime/UI/Hud/Phase3HudBinder.cs). Eski kontrol listesi:
1. Eksik dosyaları tamamla (Editor kurulum dosyaları, testler varsa yoksa yaz).
2. Entegrasyon: SCPrefabBuilder.BuildCharacter içinde SetLayerRecursive'den önce SCCombatSetup.InstallOnCharacter(root, player); player ise SCItemBuilder.InstallOnPlayer + SCMatchSetup.InstallOnPlayer. BuildAll: SCCombatSetup.BuildGunStats(), SCItemBuilder.BuildItems() (silah prefablarından sonra). Sahneler: SCSceneBuilder.Build ve SCMapBuilder.SpawnTestPlayer içinde SCItemBuilder.InstallInScene(db) + SCMatchSetup.InstallInScene(). PlayerController'daki PlayThrow ile ThrowController çift tetiklenmesin.
3. Hepsini birlikte derle (scratchpad/compile; Runtime iki tanım seti, Editor shim ile, Tests).
4. Belgeler (README tuşlar, EKSIKLER Aşama 3 tablosu, TEST_RAPORU), SonCephe_Asama3.zip hazırla ve kullanıcıya gönder.

## Aşama 2d çıktıları (2026-12-21)
- Art/Map/Duzen/_harita_duzeni.json: yollar, kavşaklar, köprüler, bölgeler, yerlesimler (asset, kind bina|tripo|prop|zip, x=Unity X, y=Unity Z, z=yükseklik, yaw=Unity Y derece, cell), agaclar, noktalar (bot devriye, zombi bölgeleri, araç doğma, yağma bölgeleri, helikopter pisti).
- Arazi_Yukseklik_1025.raw: 16 bit LE, satır 0 = güney (z=0); yükseklik ölçeği 120 m; kasaba zemini 20 m; su 15 m.
- Arazi_Splat_1024.png: RGBA = Cim, Toprak, Orman_Zemini, Moloz; PNG üstü = kuzey (Unity'de dikey çevir).
- Art/Map/Yollar/Yol_cx_cy.fbx: hücre kökeni (cx*256, 0, cy*256); köşe yükseklikleri mutlak. _COL nesnesi MeshCollider. Nehir_cx_cy suyu.
- Köprüler: Kuzey_Koprusu_Yikik (orta açıklık nehre çökmüş), Bati_Koprusu (sağlam).
- UI/Harita/Harita_Tam_2048.png (1 px = 1 m, üst = kuzey) tam ekran harita + mini harita.
- Tüm FBX: Blender'da (-X, -Z, Y) kuruldu, FBX dönüşümüyle Unity'de doğru yön.
- Sıradaki: 2e Unity SCMapBuilder (Editor menüsü): terrain, malzemeler (_malzemeler.json + Textures), prefablar (LODGroup + COL), hücre sahneleri/akışlı yükleme, NavMesh, kapı/loot/ışık bileşenleri, mini harita.

## Aşama 4 durumu (2026-12-21, BİTTİ — entegrasyon SCPhase4Integration.cs, derleme geçti, ZIP gönderildi)
- Sırada Aşama 5: botlar (~50 terörist), gece/gündüz, hava, zombiler, el feneri.
- Sözleşme: Scripts/Runtime/Vehicles/VehicleSpec.cs (derlendi).
- 3 paralel ajan başlatıldı:
  - A: Runtime/Vehicles/*, UI/Vehicle/*, Editor/SCVehicleSetup.cs, Tests/Editor/Asama4AracTestleri.cs (derleme kopyası compile_V)
  - B: Runtime/Drop/*, UI/Drop/*, Editor/SCDropSetup.cs, Tests/Editor/Asama4AtlamaTestleri.cs (compile_D)
  - C: Tripo+Blender araç modelleri → Art/Models/Araclar/{ZirhliArac,AskeriKamyon,NakliyeUcagi}/ (fbx+json+dokular), Tools/HaritaUretici/vehicle_proc.py, Belgeler/Onizleme/Arac_*.jpg
- Kalan: ajanlar bitince SCPhase4Integration (SCPrefabBuilder oyuncuya InstallOnPlayer; SCMapBuilder: PlaceVehiclesInMap + SCDropSetup.InstallInScene(true); SCSceneBuilder: PlaceVehiclesInTestScene + InstallInScene(false)), stub birleştirme, tam derleme, belgeler, SonCephe_Asama4.zip.
- Ajanlar yarıda kesildiyse: dosyalara bak, eksik kısmı tamamla (yeniden baştan yazma).


## Aşama 5 durumu (2026-12-21, BİTTİ — SonCephe_Asama5.zip)
- Kod: Runtime/AI (AICore, BotBrain, ZombieAI, MissileStrike, AISpawners), Runtime/World (DayNightCycle, WeatherSystem+Flashlight),
  UI/Hud/Phase5Hud, Editor/SCPhase5Integration, Tests/Editor/Asama5DunyaTestleri. SCInput'a Flashlight (L) eklendi.
- Sırada Aşama 6: lobi (referans görsel), menüler, karakter seçimi.
- IPA: bu ortamda yapılamaz (Mac/Xcode + Unity lisansı yok). SCBuild.cs + Tools/Derleme/ipa_olustur.sh hazır.

## Aşama 6 durumu (2026-12-21, BİTTİ — SonCephe_Asama6.zip)
- Runtime/Profile (PlayerProfile, GraphicsManager, AppBootstrap, LocalPlayerSelector), Runtime/UI/Mobile (MobileHud, SettingsScreen),
  Runtime/UI/Lobby/LobbyController, Editor/SCPhase6Integration (lobi sahnesi), testler Asama6ArayuzTestleri.
- Bulut derleme: SCBuild.CI + WebGL menüsü, .github/workflows/derleme.yml (GameCI; IPA macOS işinde, WebGL → Pages).
- Sırada: kullanıcı GitHub deposu + Unity lisansı ile derlemeyi çalıştıracak; hata çıkarsa düzelt.
  Aşama 7 (online/ses) kullanıcının UGS hesabını bekliyor.

## Sesler + tarayıcı sürümü (2026-12-21)
- Sesler: Resources/Ses/*.wav + Runtime/Audio/SoundBank.cs (otomatik bağlama), üretici Tools/ses_uretici.py.
- Tarayıcı sürümü: Web/ (game.js, index.html, mj/*.json = base64 GLB, s/*.mp3). Claude artifact olarak da açıldı:
  https://claude.ai/artifact/Fb47BQTT9e52JHzEWMxwdu (slug 762124d6-3a24-412f-96f6-6aa6c1964aac).
- Aşama 7 (online/ses) kullanıcının UGS hesabını bekliyor. IPA/APK: GitHub Actions + Unity lisansı bekleniyor.

## Web sürümü v8 (2026-12-21)
- Lobi Lobi.PNG'nin aynısı: arka plan orijinal görselden (karakter/arayüz çıkarıldı), üstünde gerçek zamanlı 3B asker + köpek; arayüz aynı yerlerde (logo, menü, arkadaşlar, profil, ayarlar, harita kartı, BAŞLAT).
- Ayarlar tasarımlardaki gibi: Hassasiyet (TPP/FPP genel + omuz, demir/kırmızı nokta/2x/3x/4x/6x/8x için dürbün modu + ATEŞ, −/+), Jiroskop (dürbüne göre), Grafik (Savaş/Lobi, tercihler, 6 grafik seviyesi, kare hızı, manuel/akıllı, stil, sıfırla), Ana ekran rehberi.
- HUD düzenleyici: 3 düzen, sürükle, boyut, şeffaflık, sıfırla/kaydet/çıkış.
- Nişangâh düzeltildi: ateş kamera ışınına/nişangâh noktasına gider; dinamik nişangâh; kırmızı nokta, demir nişangâh, 2x–8x dürbün (yağma), DÜRBÜN ve TEK/OTO butonları, geri tepme toparlanması.
- PWA: manifest.json, ikonlar, sw.js (Claude bağlantısında ana ekran Claude sayfasını açar; tam ekran uygulama için Web klasörü bir web adresinde yayınlanmalı).
- v8.1: HUD butonları kullanıcının gönderdiği düzendeki gibi simgeli (mermi, hedef, koş, eğil, yat, zıpla, sola/sağa eğilme, bıçak, çanta, şarjör, bomba; Bin/İn çerçeveli ve yalnız araç yakınında). Silah yuvalarında Tek/Oto sekmesi. Nişan alınca birinci şahıs: silah modeli + kırmızı nokta nişangâhı (çerçeve + lens + kırmızı nokta) veya demir nişangâh; 2x+ dürbün tam ekran.

## Web v9 (2026-12-21)
- Botlar: oyuncunun üstüne koşmuyor; 18–34 m'de durup yana adım atıyor, 9 m'den yakınsa geri çekiliyor, koşarken ateş etmiyor. İlk görüşte 0,7–1,3 sn tepki gecikmesi, ilk 2 sn daha isabetsiz.
- Bot hasarı oyuncuya: Kolay/Orta/Zor çarpanı 0,22/0,30/0,42 (eskiden 0,45/0,60/0,80). Seri 2–4 mermi.
- Vuruş: düşman isabet silindiri r=0,52 m; nişan yardımı (Ayarlar > Oynanış'tan kapatılabilir). Vurulan bot kısa sendeliyor.
- Arkadaş sistemi (game.js "çevrim içi" bölümü): Claude artifact yetenekleri user + room + db.
  - Oyuncu ID = kullanıcı kimliğinden türetilen 9 hane (taklit edilemez). ID ile arama, istek, kabul/red, silme, takıma davet, takımdan ayrılma.
  - db kuralları: oyuncular (herkes okur, sahibi yazar), oyuncular/{self} (Contributor ve üstü kendi kaydını yazar).
  - Takım: room.join('takim-<kod>'); lider BAŞLAT'a basınca herkes aynı noktadan iner; konum/can/animasyon/atış 10 Hz paylaşılır. Düşmanlar her cihazda ayrı hesaplanır.
  - Sınır: yalnızca oyunu açabilen kişiler (Paylaş menüsü) görünür; Viewer/dışarıdan davetliler db'ye yazamaz (istekler yalnız ikisi de çevrim içiyken görünür).
- Lobi: giriş animasyonları, közler, vinyet, BAŞLAT parıltısı, çevrim içi sayısı, takım arkadaşları 3B, karaktere dokununca hareket.

## Web v10 + VPS paketi (2026-12-21)
- Silah tutuşu: sol el iki kemikli IK ile namlu altına oturuyor (Rig.attachWeapon grip noktası, leftHandIK). Duruş geçişlerinde kamera yumuşak.
- Gece görüşü (yeşil): N tuşu / ekrandaki gözlük butonu. Botların ve zombilerin hasarı düşürüldü. Takımda gerçek oyuncu sayısına göre bot sayısı azalıyor (16 → en az 8).
- HUD düzenleyici: takım paneli, mini harita ve gece görüşü butonu taşınabiliyor; "⇅ ÇUBUK" ile düzenleyici çubuğu alta alınabiliyor.
- VPS paketi: /home/user/SonCephe_VPS (web/, sunucu/server.js Node+ws, kurulum.sh, Dockerfile, uygulama/ Capacitor, .github/workflows/uygulama.yml). net-vps.js window.claude arayüzünü WebSocket'e bağlar.
- Uygulama modunda (Capacitor) sunucu adresi Arkadaşlar panelinden girilebilir (localStorage sc_sunucu).
- Testler: iki tarayıcı gerçek sunucuda (arkadaş/takım/maç), harita yürüyüşü, kurulum.sh boş Ubuntu 24.04 konteynerinde, Docker imajı. Test edilmedi: systemd/Caddy gerçek VPS'te, GitHub IPA/APK iş akışı.
- APK derlendi (dl.google.com izni verildi; cimg/android Docker imajı, Gradle vekil sunucu üzerinden): SonCephe_VPS/derlenmis/SonCephe.apk ve /home/user/SonCephe.apk. Gerçek cihazda denenmedi.

## v11 (21.12.2026) – tamamlandı
- Silah gövdeye bağlı + iki el IK (holdWeapon), FPP varsayılan, TPP yakın, eğilme sesi yok.
- Ayarlar: HESAP / OYNANIŞ / JİROSKOP / KONTROLLER / SES / ANA EKRAN. Grafik sabit en yüksek.
- Sunucu: kayit / giris / psave / sifre (scrypt, veri/hesaplar.json, IP başına 10 hatalı giriş / 10 dk).
- Takımda yaralanma + KALDIR (4 sn), 4 rehine + 2'şer bekçi, KURTAR (3 sn), geçen nakliye uçakları.
- Harita 920 m, 9x9 yol, çarpışma ızgarası (40 m), parçalı instancing. Yağmur yok, 09:00 başlangıç, gece 7 dk.
- GitHub: pg9vvt54sz-cyber/soncephe, dal claude/oyun. VPS: cd ~/soncephe && git pull && bash kurulum.sh <alan adı>
- Açık: sesli sohbet yok; IPA yalnızca GitHub Actions (macOS) ile.

## Web v12 (21.12.2026) – tamamlandı
- Hareket (PUBG gibi): joystick az itilince yürüme (1,9 m/s), çok itilince koşu (4,7), depar (6,3; silah sırttayken 7,0). Animasyon hızı gerçek hıza eşlenir; kök hareketi (kalça kayması) klip içinden silinir. Depar klibi = Run_F bacakları + Rifle_Sprint üst gövde (eski depar klibinde bacak hareketi yoktu). Yana yürürken bacaklar hareket yönüne döner, gövde nişan yönünde kalır; geri yürürken klip tersine oynar.
- Silahı indirme: yeni buton (bHol) / X tuşu / dolu silah yuvasına tekrar dokunma. Silah sırtta çapraz; ateşe basınca silah ele alınır. Atış modu tuşu artık T. Ağda `u` bayrağı.
- Silah tutuşu: dirsek yön kontrolü (elbowPole), sağ el kabzayla aynı yönde, IK iki geçiş. Lobide karakter sabit (Idle pozunda donar), silah çapraz hazır tutuşta.
- Karakter adları: Ali (Erkek), Esma (Askim). Profil butonu → PROFİL paneli: ad değiştirme + kaydet (sunucuya pubNow), ID, seviye, karakter seçimi, istatistikler.
- Lobi arkadaş kareleri: takım üyeleri yoksa çevrim içi arkadaşlar (yeşil çerçeve, “● Çevrim içi”), dokununca takıma davet.
- Jiroskop: iOS izni ilk dokunuşta (capture) tekrar istenir; yumuşatma + ölü bölge; ayarlarda canlı “Sensör çalışıyor” durumu. Headless testte izin verilince bakış dönüyor.
- Çoklu dokunuş: her parmak ayrı izlenir (lookTs Map), ateş butonu bakışı çalmaz, touchcancel, gesture olayları engellenir. Test: joystick + bakış + ateş aynı anda çalıştı.
- Görünürlük: karakterlere kenar ışığı (düşman kırmızımsı, lobide kapalı), nişangâh çevresinde ateş yönü göstergesi (#shotRing), haritada ateş eden düşmana kırmızı halka, bot mermi izi 170 m. Gündüz sisi açık mavi, zemin yeşil.
- Harita: renkli, bir kez çizilen katman (buildMapCanvas): yeşil zemin, parklar, kaldırımlı yollar + sarı şerit, turuncu binalar, gri enkazlar, mavi araçlar.
- Çarpışma: Tripo modellerinin taban alanı geometriden (0,25–2 m bandı, 0,5 m ızgara, iç doldurma, dikdörtgen birleştirme), döndürülmüş modeller 1 m parçalar; sürülebilir araçlar döndürülmüş kutu; 0,85 m üstü taşlar katı; rayBoxes ızgara boyunca yürür (DDA); birinci şahısta kamera duvara girmez, eğilirken duvar arkası görünmez.
- Girilebilir evler: site/evler.js (buildHouse/makeMaterials). Yuvaların ~%62'si prosedürel ev (ev 1–2 kat, apartman 2–3 kat + balkon, dükkân vitrinli), kalanı Tripo harabeleri (içi dolu). Kapı, pencere çerçeveleri, iç odalar, merdiven (rampa fizik + basamak görüntü + yan duvar), çatı korkuluğu, eşyalar, içeride ganimet. Döşemeler groundAt ile (0,45 m basamak), döşemeler mermi/görüş için ray kutusu. Yüksekten düşme hasarı. Aynı bölgedeki evler malzemeye göre birleştirilir. Test: 6 adet 3 katlı apartmanda kapı→merdiven→3→6→9 m çatı, düşme yok, duvar engelliyor.
- Gerçek silah sesleri (CC0, The Free Firearm Sound Library): ates_m416, ates_akm, sarjor_degistir, bos_tetik (+ tabanca/pompalı/keskin dosyaları). Lisans: s/SES_LISANS.md. Araç/uçak/patlama sesleri hâlâ sentez (gerçek CC0 kayıt bulunamadı).
- Performans (swiftshader ölçümü): kare başına 450–800 çizim çağrısı, 2,6–3,5 milyon üçgen (gölge dahil); evlerin payı ~%12, asıl yük Tripo modelleri ve karakterler.
- Testler: scratchpad/web/t21–t27.cjs (repo: Gelistirme/WebOyun/).

## Animasyon sistemi (2026-12-22, web v13)

- 56 gerçek klip (Quaternius CC0 + CMU mocap) Erkek iskeletine aktarıldı. Ayrıntı ve lisans: `Tools/Animasyon/BENIOKU.md`.
- Unity: `SCAnimLibrary.cs`, menü **Son Cephe → Araçlar → Animasyon Kütüphanesini Kur**. Yalnız derleme kontrolü yapıldı; Unity Editor'da ÇALIŞTIRILMADI.
- Web v13: yön yürüyüşleri, koşu/depar, tırmanma (zıplama tuşu, 0,5-2,3 m), iniş/yuvarlanma, ölüm çeşitleri, iyileştirme, kaldırma. Tüfek duruşu (`rifleStance`, `leftPalm`). İki oyuncuyla sunucuda denendi.
- Eksik: yatarak ateş/şarjör, merdiven, pencereden geçme, araca binme/inme (web), tabanca (web'de tabanca yok), yüzme, kask/bandaj, 180° dönüş. Mixamo için kullanıcının Adobe hesabı gerekir.
- v14: OpenGameArt'tan 8 CC0 klip daha (toplam 64). Yönlü hasar tepkisi web + Unity, çapraz yürüyüş yalnız Unity.
- v15: birinci şahısta silah koşarken kaybolmuyor; karakterin kendi kolları/elleri görünüyor, şarjör değiştirme hareketi var; sağ el kabzayı kavrıyor (iki kamerada).
- v16 (web): M1911 tabanca eklendi (CC0 model, Quaternius CC0 klipleri: Pistol_Hold/Fire/Reload → mj/AnimTabanca.json). Üçüncü silah yuvası, tek atış, 7+35 mermi, kendi gez-arpacığı, sürgü/şarjör hareketi, kalçada taşıma, takım arkadaşında doğru silah modeli. AnimEk.json kayıpsız küçültüldü (8 → 1,9 MB).
  - Bilinen kusur (v16 öncesinden): yatarken gövde yerden birkaç cm yüksekte duruyor.

## Silah tutuş sistemi (2026-12-22, web v17)

- Web tamam ve yayında (artifact + depo `ba91912`). Modül: `Web/kavrama.js` (mantık) + `Web/tutus.js` (üretilmiş veri). `game.js` elle değil
  `Tools/Silah/tutus/web/yama17.py` ile v16'dan üretildi.
- Veri: `Tools/Silah/tutus/` (çözücü, sonuçlar, `tutus_unity.json`). Okuma kılavuzu: `Tools/Silah/tutus/BENIOKU.md`.
- 8 profil: taarruz, keskin, hafif, pompali, agir, tabanca, bicak, bomba. Yeni silahlar: M16, KSR29, R870, M60, VZ61 (+ gerçek Bicak/ElBombasi modeli).
- Ölçüm (312 durum = 3 karakter × 8 silah × 13 hareket): `Belgeler/Olcum_SilahTutusu_v17.txt`. El sapması ≤ 3,7 mm (Aşkım M60 deparda 15,5 mm),
  silah zemine girmiyor, şarjörde gövdeye girme 0. Dipçik omuz kumaşına 1–5 cm giriyor (bilerek: omuza yaslı).
- Oyun içi testler (hepsi geçti): t50 (FPP), t51 (TPP ön/yan/arka), t52 (bıçak/bomba/değiştirme sonrası el dönüşü, silahlı botlar), t53 (şarjör),
  t41b (iki oyuncu, gerçek sunucu, yeni silahlar), eski t28/t30/t40/t41.
- Kalan kusurlar: yana koşarken/deparda ayak kayması; bazı Aşkım/Terörist sol el parmakları hafif açık; iPhone'da denenmedi.
- Unity aktarımı: aşağıdaki "Unity silah tutuşu" bölümüne bak (bu dosyanın sonu).

## Unity silah tutuşu (2026-12-22) – kod ve varlıklar hazır, Unity Editor'de HİÇ çalıştırılmadı

Tarayıcıdaki sistemin (kavrama.js + tutus.js) Unity karşılığı. Bu ortamda Unity Editor yok: betikler yalnızca derlendi, matematik
Python'la tarayıcı sürümüne karşı doğrulandı. Prefablar/varlıklar editör aracı çalışınca oluşur.

**Unity'de yapılacak tek şey:** `Son Cephe > Kurulumu Çalıştır` (ya da yalnızca tutuş için `Son Cephe > Araçlar > Silah Tutuşlarını Kur`),
ardından `Window > General > Test Runner > EditMode > SilahTutusTestleri`.

Veri akışı: `Tools/Silah/tutus/tutus_unity.json` (tarayıcı uzayı) → `unity_aktar.py` → `Assets/SonCephe/Data/Tutus/tutus_unity.json`
(Unity prefab uzayı: +X sağ, kök kabza noktasında, +Z namlu). `SCGripBuilder` bunu varlıklara çevirir.

Çalışma zamanı (`Scripts/Runtime`):
- `Weapons/WeaponGripProfile.cs`: 8 tür profili (taarruz, keskin nişancı, hafif makineli, pompalı, ağır makineli, tabanca, bıçak, bomba):
  hazır/nişan/koşu/depar/yatma/lobi pozları, dirsek ipuçları, geri tepme, şarjör zamanları. `ApplyDefaults` değerleri kavrama.js `PROFIL`'den.
- `Weapons/WeaponGripSet.cs`: silah başına 3 karakterin el bağlantıları (bilek + 15 parmak, "dinlenme pozundan fark").
- `Weapons/CharacterGripMetrics.cs`: karakter başına omuz cebi, göz, kol boyu, gövde ön yüzeyi ızgarası.
- `Weapons/WeaponHolder.Grip.cs`: silahın yeri (dipçik omuz cebinde, tabanca kol boyunda, depar çapraz taşıma, yatarken zemin, göğse girmeme,
  erişemeyen el için geri çekme), el hedefleri, şarjör yolu (`ReloadCurve`), şarjörün sol ele yapışması, sırta alma (eller serbestken).
- `Character/HandGripPoser.cs`: parmak pozları (LateUpdate, IK'den sonra). `Character/WeaponAnimationEvents.cs`: `SC_SarjorCikar/Tak`,
  `SC_EllerBirak/Tut`, `SC_SolElBirak/Tut`, `SC_SagElBirak/Tut`.
- IK: `HandIKRig` (Animation Rigging: RigBuilder + iki TwoBoneIKConstraint + dirsek ipucu). Yedek: `HumanoidIK.OnAnimatorIK`.
- Animator: `GripType` int parametresi; keskin/pompalı/ağır için ayrı şarjör durumları (`SCAnimatorBuilder.GripReloads`).

Editör (`Scripts/Editor/SCGripBuilder.cs`): 8 `Profil_*.asset`, 3 `Olcu_*.asset`, 10 `Kavrama_*.asset`, 10 silah prefabı
(noktalar: Kabza, NamluUcu, Dipcik, Tetik, KovanYuvasi, Nisangah, Sarjor, OnTutamak; `ElHedefleri/<Karakter>/SagEl|SolEl|SarjorEli`),
kliplere Animation Event, karakter prefablarına HandGripPoser + WeaponAnimationEvents + ölçüler. `SCPrefabBuilder.BuildWeapons` ve `SCSetup.RunAll` buna bağlı.
Var olan profil varlığındaki elle ayar korunur (`Araçlar > Tutuş Profillerini Varsayılana Döndür` sıfırlar).

Yeni silahlar (Unity'de ilk kez): KSR29, R870, M60, VZ61, M1911 → `Art/Models/*.fbx`, `Art/Textures/<ad>*`, `Data/Tutus/silah_modelleri.json`
(malzeme yuvaları), `GunStats` varsayılanları, `ItemIds`, `SCItemBuilder` (9 mm ve 12 kalibre mermi dahil), `LootSpawner`, `SoundBank`.
FBX üretimi: `Tools/Silah/unity_fbx_yap.py`.

Editor'süz denetimler: `bash Tools/Silah/tutus/unity_denetle.sh <numpy+scipy python> <bpy python>` (6 adım, hepsi UYGUN):
el/parmak aynası 78 tutuş 0,000 mm; yerleşim 576 durum 0,000 mm / 0,0000°; karakter FBX dinlenme pozu 0,01 mm; silah FBX ↔ veri kutusu 0–3,8 mm.
Derleme: `compile_V` içindeki üç proje (Runtime, Editor, Tests) hatasız.

Bilinen eksikler: pompalıda fişek modeli yok (el hareketi var); AKM/M416/M16'da şarjör ayrı parça değil (el gider, şarjör yerinde kalır);
klip olay zamanı normalize varsayıldı; Mecanim yedek IK yolunda el dönüşü doğrulanmadı; köprücük/ön kol burulması tarayıcıdaki gibi dağıtılmıyor.

## Harita v2 (2026-12-22): tarayıcı v18 TAMAM, Unity tarafı sürüyor

Kullanıcı talimatı (bölüm 19–25 + ek mesaj): Tripo toplam en çok 2.000 kredi, aynı model iki kez üretilmez, önce ücretsiz
CC0 kaynak; aynı model çeşitlemeyle tekrar kullanılır; sekiz bölge; harita gerçek şehir planından esinlensin.
Kredi/limit bitince SORMADAN devam edilecek. Sonuç raporu: `Belgeler/HARITA_RAPORU.md`, kredi: `Belgeler/KREDI_DEFTERI.md`.

Tarayıcı (yayında: artifact sürüm v18.3, depo claude/oyun dalının ucu; uyarlamalı çözünürlük `Web/kalite.js`):
- `Web/sehir.js` (şehir + ayrıntı düzeyleri), `Web/doku.js` (fotoğraf dokular), `Web/kitveri.js` (üretilir), `Web/evler.js` (yamalandı).
- `game.js` ELLE DEĞİL: `Gelistirme/WebOyun/yama18.py` + `game_v17.js` → `python3 yama18.py` (site/ klasöründe üretir).
- Kit paketleme: `Tools/HaritaUretici/web_paketle.py <ph/out> <site> <Uzak.glb> <ad>=<glb>…`; lisans dökümü `lisans_uret.py`.
- Testler (depoda `Gelistirme/WebOyun/v18_*.cjs`): t31 = aynı şehir + yerleşim + kapı önü; t33 = bütün evlerde yürüyüş;
  t30 = 18 bakış + yük ölçümü; t35v = VPS derlemesi duman testi. Yerel sunucu: site/ içinde `python3 -m http.server 8765`.
- VPS derlemesi: `vps_build.sh` (sehir.js/doku.js/kitveri.js eklendi) → `SonCephe_VPS/web` → depo `web/`.
- Kit kaynakları geçici klasörde (scratchpad `ph/out/<Kit>`); kalıcı kopyalar: `Web/mj/Kit_*.json` ve Unity `Art/Map/Kitler/`.

Unity (SÜRÜYOR, görev #29): `Art/Map/Duzen/sehir_duzeni.json` (tarayıcıdan `SEHIR.dok()` ile alınan döküm) → yeni editör aracı
`SCSehirKurucu.cs` ("Son Cephe/Harita/Şehri Kur (v2)"), kitlerin `Art/Map/Kitler/` altına alınması, üç yeni Tripo modelinin
`tripo_proc.py` ile işlenmesi, EditMode testleri. Yalnız derleme denetimi yapılabilir (Editor yok).

Kalan: Unity ajanının çıktısını denetle + derle + depoya gönder; hafıza notunu güncelle; kullanıcıya son rapor.

## v19 (20 aşamalık plan)
Güncel durum: /home/user/SonCephe/DEVELOPMENT_PROGRESS.md. Kaynak: scratchpad/web/site (game.js elle düzenlenir), testler scratchpad/v19.

v19 kaynakları depoda: `Gelistirme/WebOyun/*.js` (elle düzenlenir), testler `Gelistirme/WebOyun/testler/`. Büyük harita modülü `bolgeler.js`.
test.html üretimi `testler/testhtml.py`; derleme `vps_build.sh`. Kalan: telefon geri bildirimi, sunucuda bot/hasar hesabı, Unity şehrini 1,9 km'ye taşımak, Unity Editor testleri, APK/IPA derlemesi.

## v20 (2026-12-22)
Kod: site/*.js (depoda Gelistirme/WebOyun). Yeni modül sandik.js. Ayarlar hesapta: game.js hesapVeri()/ayarAl(); sunucuda ID ile giriş gidIdx.
Harita 824 × 1.804 m (WORLD, sehir.js HALFZ); boş ormanlar mahalle/apartman oldu; Unity şehri eski düzende.
Uygulama sürümü 20.0-1 (uygulama/surum.txt değişince APK + imzasız IPA derlenir). Kalan: telefon geri bildirimi.

## v21 (2026-12-22): web + sunucu tamam. Sıradaki: IPA/APK derlemesini izle, telefondan gelen geri bildirim, düşman yapay zekâsını sunucuya taşıma.

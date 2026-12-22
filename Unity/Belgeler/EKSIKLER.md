# SON CEPHE – Özellik Durumu ve Eksikler Listesi

Bu liste her aşamada güncellenecek. "Tamam" yalnızca kodu yazılmış ve derlenmiş özellikler içindir; Unity içinde
Play modunda ve cihazda doğrulanmamış olanlar ayrıca belirtilir.

**Durum anahtarı:** ✅ yazıldı ve derlendi (Unity'de doğrulanacak) · 🟡 kısmen · ⏳ sonraki aşama · ❌ dış kaynak gerekli

## Aşama 1 – Karakter ve animasyon (bu teslimat)

| Özellik | Durum | Not |
|---|---|---|
| Erkek ana karakter, Humanoid avatar | ✅ | |
| Aşkım ve Terörist'e retargeting (kendi avatarlarıyla) | ✅ | Görünüm ve oranlar korunur |
| Zombiye retargeting | ✅ | Zombiye özel koşu ve saldırı animasyonu yok |
| Bekleme, nefes, etrafa bakma | ✅ | Etrafa bakma 9–16 saniyede bir |
| Yürüme, koşma, depar, 8 yön (blend tree) | ✅ | |
| Eğilme, eğilerek yürüme | ✅ | |
| Yere yatma, sürünme | ✅ | Duvara girme engelli |
| Zıplama (başla, havada, iniş) | ✅ | |
| Nişan alma, ateş etme (animasyon + geri tepme) | ✅ | Mermi ve hasar yok: Aşama 3 |
| Şarjör değiştirme (sol el şarjöre gider) | ✅ | Ayrı şarjör modeli yok; şarjör noktası kullanılıyor |
| Silah değiştirme, sırttaki/beldeki silahlar | ✅ | |
| Bıçak saldırısı | ✅ | Hasar yok: Aşama 3 |
| El bombası atma | 🟡 | Yalnızca animasyon; fizikli bomba Aşama 3 |
| Hasar alma, ölme | ✅ | Animasyon; can sistemi Aşama 3 |
| Serbest düşüş, paraşüt | 🟡 | Fizik ve animasyon var; paraşüt modeli, kumaş ve ipler yok |
| Araca binme/inme, sürücü/yolcu oturuşu | 🟡 | Oturuş pozları var; araçlar Aşama 4 |
| Foot IK (zemine basma, pelvis düşürme) | ✅ | |
| Hand IK (Animation Rigging TwoBoneIK) | ✅ | Konumlar ince ayar isteyebilir |
| Koşarken silah sallanması, nefes salınımı | ✅ | |
| FPP kamera (eller ve silah görünür, kafa gizli) | ✅ | Ayrı yüksek detaylı FPP kol modeli yok |
| TPP kamera, çarpışma, omuz değiştirme, uzaklık | ✅ | |
| Sağa/sola eğilme, serbest bakış, nişan yakınlaşma | ✅ | |
| Dürbün sistemi | 🟡 | Yakınlaşma ve dürbün hassasiyeti var; dürbün modelleri ve arayüzü yok |
| Kamera sarsıntısı, dinamik görüş açısı | ✅ | |
| Köpek: takip, yürüme, koşma, oturma, bekleme, havlama, kuyruk, etrafa bakma | ✅ | |
| Köpek: karakterin içinden geçmeme, engel dolaşma, merdiven (NavMesh) | ✅ | |
| Köpek: araç takip modu, lobi modu | ✅ | Araç ve lobi sonraki aşamalarda bağlanacak |
| Köpek havlama sesi | ❌ | ZIP'te ses yok |
| Ayarlar kaydı (hassasiyet, görüş açısı, kamera modu, kask gizleme) | ✅ | Ayarlar ekranı Aşama 8 |
| Klavye/fare kontrolleri, test paneli | ✅ | |
| Mobil dokunmatik kontroller | ⏳ | Giriş altyapısı hazır; ekran butonları Aşama 8 |

## Aşama 2 – Harita (bu teslimat)

| Özellik | Durum | Not |
|---|---|---|
| Mab.PNG'ye göre 2048×2048 m harita düzeni | ✅ | Ana bulvar, 8 cadde, ara sokaklar, nehir, 6 bölge (Merkez, Sanayi, Askerî Üs, Banliyö, Köy, Düşüş Alanı) |
| Arazi (yükseklik, 4 katmanlı doku, çimen, 8 798 ağaç) | ✅ | Unity Terrain; ağaçlar LOD'lu |
| Yollar, kaldırımlar, yaya geçitleri, refüj | ✅ | 52 hücre ağı, collider'lı |
| Köprüler (biri yıkık, nehre çökmüş) | ✅ | |
| İçine girilen binalar: apartman, dükkânlı apartman, okul, hastane, 3 ev, dükkânlar, depo, fabrika, otopark, benzinlik, kule | ✅ | Odalar, koridorlar, mobilya, merdiven, çatı, pencere; yürünebilirlik testinden geçti |
| Açılıp kapanan kapılar (F tuşu, otomatik kapı ayarı) | ✅ | Menteşe doğru konumda |
| Tripo ile gerçekçi modeller | ✅ | 11 model: 3 yıkık apartman, tuğla bina, depo, harabe ev, düşmüş nakliye uçağı, tank, otobüs, kamyon enkazı, su kulesi |
| Proplar: beton bariyer, kum torbası, tanksavar kirpisi, dikenli tel, konteyner, varil, moloz, elektrik direkleri, sokak lambaları, trafik lambası, durak, ağaçlar | ✅ | 42 prop, LOD ve collider'lı |
| Yanan variller (ışık + ateş/duman efekti) | ✅ | |
| Yağma (loot) noktaları | ✅ | Bina içinde oda türüne göre; eşya üretimi Aşama 3 |
| Gece ışıkları (bozuk/yanıp sönen lambalar) | 🟡 | Işıklar ve titreme hazır; gece/gündüz döngüsü Aşama 5 |
| Akışlı yükleme (256 m hücreler, uzak görünüm modelleri) | ✅ | Harita tamamı belleğe yüklenmez |
| LOD, GPU instancing, doku akışı | ✅ | |
| NavMesh, Occlusion Culling | 🟡 | Menüden bir kez fırınlanmalı (uzun sürüyor; otomatik kurulumda yapılmıyor) |
| Mini harita / tam ekran harita görseli | 🟡 | Harita görselleri ve konum dönüşümü hazır; HUD Aşama 8 |
| Tünel | ⏳ | Otoparkın kapalı katları var; ayrı yol tüneli yok |
| Hasarlı elektrik direkleri, kırık camlar, çatlak asfalt | 🟡 | Direkler ve camlar var; asfalt çatlağı dokuda |
| Hareketli ağaçlar/çimen (rüzgâr) | 🟡 | Arazi çimeni rüzgârla sallanır; ağaç dalları sallanmaz |
| Su birikintileri, yansımalar | ⏳ | Aşama 9 (grafik) |

**Tripo krediniz:** yaklaşık 14 HD üretim yapıldı. Bağlayıcıda bakiye gösteren bir araç olmadığı için kesin harcanan kredi
Tripo Studio hesabınızdan görülmeli.

## Aşama 3 – Oynanış (bu teslimat)

| Özellik | Durum | Not |
|---|---|---|
| 100 can, can çubuğu, hasar alma/ölme animasyonu | ✅ | |
| Gerçek mermi (hitscan), menzile göre hasar düşüşü, yayılma, geri tepme deseni | ✅ | AKM, M416, M16; tabanca değerleri hazır ama tabanca modeli yok |
| İsabet bölgeleri: kafa ×2.3, gövde, kol, bacak | ✅ | Kemiklere otomatik isabet kutuları |
| Şarjör değiştirme (mermi envanterden) | ✅ | |
| Atış modları (tam otomatik / tek / 3'lü seri) | 🟡 | Kodda var; değiştirme tuşu/butonu Aşama 8'de |
| Mermi izi, namlu alevi, yüzeye göre çarpma efekti (beton, metal, toprak, ahşap, cam, su, kan), kurşun deliği | ✅ | Havuzlanmış (mobil) |
| Bıçak hasarı | ✅ | 55 hasar |
| Kask, zırh, çanta (seviye 1-3), dayanıklılık | ✅ | Zırh/çanta modeli yok: basit kutu modeller |
| Kaskı gizleme (koruma sürer) | ✅ | Ayarlar: HideHelmet |
| Envanter: çanta kapasitesi, sürükle-bırak, yerden alma, bırakma, silah değiştirme, otomatik toplama | ✅ | Tab tuşu; dokunmatikte de çalışır |
| Yerdeki eşyaya yaklaşınca ad/ikon/miktar | ✅ | "AL: ..." istemi |
| Haritada yağma üretimi (bölge kalitesi + oda türü) | ✅ | Hücre yüklendikçe üretilir |
| Fizikli el bombası (sekme, fünye, alan hasarı, duvar arkası koruma, patlama efekti, kamera sarsıntısı) | ✅ | |
| Sis bombası (18 sn, görüş engelleme sorgusu) | ✅ | Model: gri el bombası |
| Bandaj, ilk yardım, sağlık çantası (süreli, iptal edilebilir) | ✅ | 7/8/9 tuşları |
| Düşme hasarı, patlama hasarı | ✅ | Araç çarpması Aşama 4 |
| Hasar yönü göstergesi, ekran kenarı kırmızı efekt | ✅ | |
| Ölüm ekranı: takım arkadaşını izle, sonraki/önceki oyuncu, maç istatistikleri, lobiye dön | ✅ | Lobi sahnesi Aşama 6'da; şimdilik ilk sahneye döner |
| İzleme modunda arkadaşın canı/silahı canlı | ✅ | |
| Maç sonu: sıralama, skor, hasar, öldürme, hayatta kalma süresi, XP | ✅ | |
| Ölen aynı maçta yeniden doğamaz | ✅ | |
| Silah/patlama/iyileştirme sesleri | ❌ | ZIP'te ses yok; ses yuvaları hazır |
| Ragdoll ölüm | ⏳ | Şimdilik ölüm animasyonu |
| Sunucu doğrulaması (hasar, envanter) | ⏳ | Aşama 7 (online) |

## Aşama 4 – Araçlar, uçaktan atlama ve paraşüt

| Özellik | Durum | Not |
|---|---|---|
| Zırhlı araç, askerî kamyon, nakliye uçağı modelleri | ✅ | Tripo HD (3 üretim) + Blender: ayrı tekerlekler, kule/namlu, pervaneler, enkaz modeli, LOD0-2, dışbükey çarpışma |
| Askerî araba ve helikopter (ZIP) | ✅ (kısıtlı) | Arabanın tekerlekleri ve kulesi gövdeyle tek parça: görünmez tekerleklerle sürülür, görsel tekerlek dönmez; helikopter rotorları döner |
| Tekerlekli sürüş (gaz, fren, geri, el freni, direksiyon, süspansiyon) | ✅ | WheelCollider; devrilen araç F ile çevrilir |
| Helikopter ve uçak uçuşu (kalkış, iniş, dönüş, yükseklik) | ✅ | Motor kapalıyken helikopter yavaş süzülür; uçakta stall var |
| Koltuklar, bin/in, koltuk değiştirme, takım arkadaşı aynı araçta | ✅ | Çıkış noktası kapalıysa diğer taraf/üst denenir |
| Araç silahı (zırhlı araç 12.7 mm, helikopter) | ✅ | Isınma; roket helikopterde |
| Can, yakıt, hız, yükseklik göstergesi; duman, ateş, patlama, enkaz | ✅ | |
| Araç çarpmasıyla yaya hasarı | ✅ | |
| "BİN" istemi, araçta mobil düzene geçiş olayı | ✅ (olay) | Mobil araç butonları Aşama 8'de bu olayı dinleyecek |
| Yakıt doldurma (benzinlik/bidon) | ⏳ | API hazır (`Vehicle.Refuel`), eşya ve istasyon etkileşimi yok |
| Motor, çarpma, patlama sesleri | ❌ | Ses dosyası yok; yuvalar hazır |
| Maç başında nakliye uçağı, ATLA | ✅ | Tohumlu rastgele rota; harita çıkışında içeride kalan otomatik atlar |
| Serbest düşüş, yön değiştirme, dalış | ✅ | |
| Elle ve otomatik (150 m) paraşüt, hareketli kumaş ve ipler | ✅ | Paraşüt kodla üretilen kanopi; inişte ayrılır ve kaybolur |
| Yükseklik ve düşüş hızı göstergesi, rota haritası | ✅ | M ile tam ekran |
| Lideri / arkadaşı takip | ✅ | Lider şimdilik takımın ilk üyesi; lobi lideri Aşama 6-7'de |
| Uçaktan çıkarken uçağın hızını alma | ⏳ | Karakter sıfır yatay hızla çıkar |
| Rüzgâr ve uçak sesi | ❌ | Ses dosyası yok |

## Aşama 5 – Düşmanlar, gece-gündüz, hava, zombiler

| Özellik | Durum | Not |
|---|---|---|
| ~50 terörist bot (Terörist modeli, oyuncu animasyonları) | ✅ | `BotDirector.botCount` |
| Devriye, algılama (duvar arkası görünmez, gece görüş kısalır), sese tepki | ✅ | Atış 130 m, patlama 160 m duyulur |
| Koşma, eğilme, yan adım, zombiden geri çekilme | ✅ | Gerçek siper arama yok (yan adım + eğilme) |
| Binalara girme, kapı açma, merdiven | ✅ | NavMesh fırınlanmış olmalı (Harita → 4 - NavMesh Fırınla) |
| Şarjör ve silah değiştirme | ✅ | Bot el bombası atmıyor |
| Kolay / orta / zor | ✅ | Tepki süresi, isabet, görüş, can |
| Kurgusal füze saldırısı (uyarı alanı, ekran uyarısı, dengeli hasar) | ✅ | Botların %12'si, 75-120 sn bekleme |
| Uzak botlarda seyrek güncelleme (mobil) | ✅ | 70 m: 0.12 sn, 220 m: 0.4 sn, ötesi 1.5 sn + animasyon kapalı |
| Gece-gündüz, güneş/ay, yıldızlar, gün batımı, sokak lambaları | ✅ | 24 dakikalık gün; prosedürel gökyüzü |
| Yağmur, sis, rüzgâr, bulutlu, fırtına | ✅ (kısmi) | Bulutlar ayrı model değil (gökyüzü + sis); su birikintisi shader'ı yok (_SC_Islaklik değişkeni hazır) |
| Gece zombileri: yavaş, koşan, güçlü, sürü | ✅ | Zombi bölgelerinde; nesne havuzu |
| Zombiler oyunculara ve botlara saldırır, botlar zombilere ateş eder | ✅ | |
| Sabah zombi sayısı azalır | ✅ | Görüş dışındakiler çekilir |
| El feneri | ✅ | L tuşu ve ekrandaki FENER butonu |
| Zombi ve ortam sesleri | ❌ | Ses dosyası yok; zombi ses yuvası hazır |
| Botlar araç kullanmıyor | ⏳ | |

## Sonraki aşamalar

| Aşama | İçerik | Durum |
|---|---|---|
| 2 – Harita | Yukarıdaki tablo | ✅ (Unity'de doğrulanacak) |
| 3 – Oynanış | Yukarıdaki tablo | ✅ (Unity'de doğrulanacak) |
| 4 – Araçlar | Yukarıdaki tablo | ✅ (Unity'de doğrulanacak) |
| 5 – Düşmanlar ve dünya | Yukarıdaki tablo | ✅ (Unity'de doğrulanacak) |
| 6 – Lobi | Referans görsele sadık SON CEPHE lobisi, bütün menüler, karakter seçimi, 3D karakter ve köpek | ⏳ |
| 7 – Online ve ses | Hesap, oyuncu ID, arkadaşlar, takım, özel oda, sunucu doğrulaması, yeniden bağlanma, sesli sohbet | ⏳ – **sizin Unity Gaming Services hesabınız gerekli** |
| 8 – Mobil arayüz | HUD, joystick, çoklu dokunma, çentik/güvenli alan, jiroskop, hassasiyet ekranı, HUD düzenleyici | ⏳ |
| 9 – Grafik ve derleme | Kalite seviyeleri, FPS seçenekleri, otomatik grafik ayarı, APK/AAB/Xcode/IPA | ⏳ – derleme sizin bilgisayarınızda veya bulut derleme ile |

## Dış kaynak gerektiren konular

- **Online, hesap, arkadaşlar, sesli sohbet:** gerçek sunucu gerekir. Önerilen: Unity Gaming Services
  (Authentication, Lobby/Relay, Friends, Cloud Save, Vivox). Ücretsiz katmanla başlanabilir; projeyi sizin hesabınıza
  bağlamanız gerekir. Sahte çevrim içi oyuncu kullanılmayacak.
- **APK/AAB/IPA:** Unity Editor + Android SDK + (iOS için) macOS ve Xcode gerekir. Bu ortamda yok.
- **Sesler:** ZIP'lerde hiç ses yok. Ücretsiz lisanslı ses paketi veya sizin sağlayacağınız sesler gerekir.
- **Eksik modeller:** tabanca, keskin nişancı, pompalı, hafif makineli, sis bombası, zırh, çanta, sağlık çantası
  (kamyon, zırhlı araç ve nakliye uçağı Aşama 4'te Tripo ile üretildi; paraşüt kodla üretiliyor) (bkz. `RAPOR_Varlik_Analizi.md` bölüm 5).

## Aşama 6 (lobi, mobil arayüz, ayarlar, grafik, profil) – eksikler
| Konu | Durum |
|---|---|
| Çevrim içi hesap, arkadaş listesi, mesajlar, takıma davet, 4/8 kişilik takım, özel oda | YOK – sunucu gerekir (Aşama 7, Unity Gaming Services hesabınız gerekli). Lobide bu butonlar devre dışıdır ve nedeni yazılıdır; sahte oyuncu yok. |
| Sesli konuşma (mikrofon/hoparlör) | YOK – Aşama 7 (Vivox). Mikrofon izinsiz açılmaz. |
| Profil, XP, görevler, maç geçmişi | Cihazda saklanır (profil.json); sunucu doğrulaması yok. |
| Lobi arka planı | Tripo harabe/uçak/tank modelleri + duman; referans görsele birebir değil, yakın. |
| Grafik otomatik ayarı | RAM/çekirdek/iPhone modeline göre; gerçek cihazda ölçülmedi. |
| Termal/pil | Odak kaybında 15 FPS, FPS sınırı; gerçek cihazda ölçülmedi. |
| IPA / APK / WebGL | Burada derlenemedi (Unity/Xcode yok). GitHub Actions iş akışı hazır, Unity lisansı gerekiyor. Hiç çalıştırılmadı. |
| Ses dosyaları | Yok (ZIP'lerde ses yok). |

## Aşama 7-8 ve tarayıcı sürümü (2026-12-21)
| Konu | Durum |
|---|---|
| Aşama 7: çevrim içi çok oyunculu, arkadaşlar, takım, sesli sohbet | YAPILMADI – Unity Gaming Services (Relay/Lobby/Vivox) projesi ve hesabınız gerekiyor. Sahte çevrim içi oyuncu konmadı. |
| Aşama 8: mobil arayüz | Aşama 6'da yapıldı (MobileHud, HUD düzenleyici, ayarlar). |
| Sesler | Sentezlenmiş (kayıt değil). Gerçek silah kayıtları bu ortamdan indirilemedi. |
| Tarayıcı sürümü | Unity derlemesi değil, aynı varlıklarla ayrı bir three.js oyunu. Binalara girilemiyor; harita 520 m; botlar yol bulma yerine basit kaçınma kullanıyor. Masaüstü Chromium'da (yazılımsal WebGL) test edildi; iPhone'da denenmedi. |
| IPA / APK | Hâlâ derlenmedi; GitHub Actions iş akışı hazır, Unity lisansı gerekli. |

## Silah tutuş sistemi (2026-12-22)

Yapılan: 8 tutuş profili, 10 silah × 3 karakter için hesaplanmış el bağlantıları (bilek + 15 parmak), silah prefablarında bağlantı noktaları
ve karakter başına el hedefleri, Animation Rigging ile iki kol IK'si, parmak pozlayıcı, şarjör yolu, Animation Event'ler, tür başına şarjör durumu.
Tarayıcı sürümünde çalışır durumda ve ölçüldü (bkz. TEST_RAPORU.md).

Eksik / doğrulanmamış:
- **Unity Editor'de hiç çalıştırılmadı.** Prefablar ve varlıklar `Son Cephe > Kurulumu Çalıştır` ile oluşur; oyun içi görünüş Unity'de görülmedi.
- **iPhone'da (ve hiçbir gerçek cihazda) denenmedi.**
- Pompalı tüfekte fişek modeli Unity'de yok: sol el kemer–yükleme ağzı arasında gider gelir, elde fişek görünmez (tarayıcıda var).
- AKM, M416, M16 modelleri tek parça: şarjör değiştirirken el şarjöre gider ama şarjör silahtan ayrılmaz
  (tarayıcıda çalışma anında ayrılıyor; Unity'de modelin şarjörünü ayrı nesne yapmak gerekir). KSR29, M60, VZ61, M1911'de şarjör ayrı parça.
- Ağır makinelide şerit değiştirme için ayrı klip yok: tüfek şarjör klibi yavaşlatılarak kullanılıyor.
- Yatarak ateş/şarjör, merdiven, pencereden geçme, 180° dönüş klipleri yok (Mixamo için Adobe hesabı gerekir).
- Yana koşarken ve deparda ayak kayması (tarayıcıda görüldü).
- Aşkım ve Terörist'in sol el parmakları bazı silahlarda yüzeyden birkaç mm açık.
- Kliplere yazılan Animation Event zamanı klibin normalize zamanı (0–1) varsayıldı; Unity'de klip önizlemesinde doğrulanmalı.
- Animation Rigging paketi yoksa devreye giren Mecanim yedek yolunda el dönüşü doğrulanmadı.
- Yuvarlanma ve ölümde silah tarayıcıda sağ elde kalıyor; Unity'de sırta gidiyor.

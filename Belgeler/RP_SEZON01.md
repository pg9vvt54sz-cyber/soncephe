# RP SEZON 01 – PEMBE KRALİÇE

Dal: `claude/rp-sezon1`, 148.0-1 ile ana sürüme (`claude/oyun`) girdi. Hiçbir gerçek oyuncunun UC'sine dokunulmadı. Sezon, sunucunun sahibi komut verene kadar kapalıdır.

## Nerede yapıldı
Oyuncuların oynadığı oyun `web/` altındaki three.js sürümüdür; APK, IPA ve EXE bunun aynısını paketler. RP bu sürüme ve onun Node sunucusuna yapıldı. `Unity/` projesine RP eklenmedi: bu ortamda Unity Editor yok, Unity prefabı ve Unity Profiler ölçümü yapılamaz. "Prefab" karşılığı burada: model dosyası (`web/img/rp/*.bin`) + doku (`*.webp`) + simge + envanter anahtarı.

## Sezonu açmak
Sunucuda, `sunucu` klasöründe:

| Komut | Ne yapar |
|---|---|
| `node yetki.js rp baslat` | Gece 03.00'te (Türkiye) başlatır, 30 gün sonra yine gece 03.00'te biter |
| `node yetki.js rp baslat hemen` | Hemen başlatır; o an oyunda olanlara birkaç saniye içinde kendiliğinden görünür |
| `node yetki.js rp durum` | Başlangıç, bitiş ve durum |

Süren sezonun üstüne yazılmaz. Rütbe sezonu (`sunucu/rank.js`) bitişini RP'den alır: ikisi aynı anda, gece 03.00'te döner ve bütün rütbe puanları sıfırlanır; damgalı çerçeveler ve geçmiş sezon özeti kalır. 2. sezon: `sunucu/rp_veri.js` içindeki `SEZONLAR`'a `2` numarasıyla yeni kayıt.

## Kurallar
- 660 UC, 100 seviye, seviye başına 100 RP. Fazla puan sonraki seviyeye geçer.
- RP almadan da görev yapılır ve seviye ilerler. RP sonradan alınırsa geçilmiş seviyelerin bütün RP ödülleri alınabilir olur.
- UC düşme ile RP'nin açılması sunucuda tek adımdır. Aynı anda gelen iki istek ikinci kez UC düşmez. UC yetmezse hiçbir şey değişmez ve "Yetersiz UC" yazar.
- UC tek yerde durur (oyunun eski UC'si, `sans.js`). Sıradan silah, sandık, eldiven, bıçak, araba ve kıyafet görünümleri 149.0-1'de sahibin isteğiyle kaldırıldı, yerlerine 5, 10 ve 25 UC'lik ödüller kondu: premium 62 seviyede 540 UC, ücretsiz 12 seviyede 60 UC, toplam 600 UC. RP'yi bitiren oyuncu gelecek sezon için 600 UC biriktirmiş olur. Miktarlar `rp_veri.js` içinde `UC_BUYUK` ve `UC_TOPLAM` satırlarındadır; toplam tutmazsa sunucu açılmaz.
- UC ödülü her seviye için bir kez, alındığı anda (ya da sezon sonunda kendiliğinden) bakiyeye eklenir ve sunucu günlüğüne yazılır. Sandık kuponu, oyun parası, jeton, geliştirme malzemesi ve sprey yoktur.
- 149.0-2'de sahibin isteğiyle üç UC kutusunun yerine sade eşya kondu: 22 AKM - Gül Kurusu (mat tek renk, öldürme efekti ve özel kutusu yok), 43 Pembe Kız Eldiveni, 82 Pembe Takım (üst, pantolon, bot, eldiven). Toplam 600 UC aynı kaldı (39, 59 ve 78. seviyeler 10 UC oldu).
- Kozmetikler sezon bitince de oyuncuda kalır. Alınmamış ama hak edilmiş ödüller sezon sonunda kendiliğinden verilir.
- Görevler: günde 5 görev 150 RP; 4 hafta × 10 görev, haftada 1.250 RP; sezon boyunca 20 görev × 150 RP. Toplam 12.500, gereken 10.000.
- Görevleri maç sunucusu sayar (vuruş, mesafe, iniş, bölge, kaldırma…). Telefon puan gönderemez. Özel oda sayılmaz.
- RP eşyaları yalnız görünüştür: M416'nın hasarı, tepmesi, hızı ve şarjör süresi; cabrionun hızı ve canı ötekilerle aynıdır.

## Dosyalar
| Dosya | İşi |
|---|---|
| `sunucu/rp_veri.js` | Ödül tablosu, görevler, fiyat: tek yer |
| `sunucu/rp.js` | Sezon saati, satın alma, seviye, ödül, sezon sonu |
| `sunucu/rpolc.js` | Maç içi görev sayaçları |
| `rpui.js`, `rpsahne.js`, `stil149.css` | RP ekranı ve 3B önizleme |
| `rpesya.js`, `rpmodel.js` | Giyilen eşyalar, model ve malzeme |
| `rparac.js` | Cabrio |
| `kelebek.js`, `rpsus.js`, `stil148.css` | Kelebek efektleri, profil süsleri |
| `aliDans.js`, `aliIncele.js` | Dans ve silah inceleme hareketleri |
| `Unity/Tools/RP1/` | Modelleri üreten Blender Python betikleri |
| `testler/rp1/` | RP sınamaları |

## Modeller
Hepsi gerçek 3B geometridir; şekil ve renk verilen görsellerden ölçülerek kuruldu. Üçgen sayıları ayrıntı düzeyine göre (yakın → uzak):

| Eşya | Üçgen | Dosya |
|---|---|---|
| Taç | 14.592 / 6.566 / 2.248 / 458 | 532 KB |
| Ayı çantası (3 boy) | 28.620–38.448 → 1.426–1.602 | 1,0–1,4 MB |
| Çanta askısı (kolçak) | 49.112 / 17.679 / 7.548 / 1.785 | 1,3 MB |
| M416 + şarjör | 20.354 / 7.886 / 2.289 / 793 | 0,8 MB |
| Cabrio gövdesi | 69.826 / 33.787 / 11.262 / 697 | 3,2 MB |
| Kanatlar | 25.094 / 10.539 / 4.303 / 1.042 | 0,8 MB |
| Kıyafet | 20.902 / 7.685 / 2.427 / 443 | 1,2 MB + karakter başına 0,35 MB |
| Öldürme sandığı | 26.352 / 11.063 / 2.805 / 922 | 1,0 MB |

Modeller yalnız gerektiğinde iner: RP ekranında yalnız seçili ödül, maçta yalnız görünen oyuncunun giydiği.

Tripo kullanılmadı (2.000 kredilik sınırın 1.980'i önceden harcanmıştı).

## Yük ölçümü
Yazılımsal çizimli test tarayıcısında, gerçek maçta, karşıdaki bir oyuncu için kare başına. **Bu bir FPS ölçümü değildir; gerçek telefonda ve Unity Profiler'da test edilmedi.**

| Uzaklık | RP seti tam giyimli: çizim çağrısı / üçgen | Sıradan oyuncu: çizim çağrısı / üçgen |
|---|---|---|
| 3 m | 12 / 64.700 | 21 / 21.700 |
| 12 m | 10 / 21.900 | 14 / 5.700 |
| 25 m | 6 / 3.100 | 6 / 1.500 |

Tam giyimli oyuncu daha az çağrıyla ama yakında yaklaşık üç kat üçgenle çizilir. 40 m için sonuç yok (oyuncu duvarın arkasında kaldı).

RP ekranı beş kez açılıp kapatıldı: birikme yok (kapalıyken her seferinde 25 geometri, 50 doku).

## Testler
| Sınama (`testler/rp1`) | Ne denendi | Sonuç |
|---|---|---|
| `sunucu_rp` | Satın alma, yetersiz UC, aynı anda iki istek, görev, puan, seviye, geç alım, ödül, sezon sonu, UC ödülleri, sahte istekler | 176/176 |
| `ekran_rp` | RP ekranı, satın alma, ödül alma, kutlama, sezon bitişi; 896×414 ve 640×320 | Geçti |
| `lobi_rp` | Envanterde giy, çıkar, varsayılana dön; seçim kalıcı; başkaları lobide görür | Geçti |
| `mac_rp` | Bütün set gerçek maçta, iki oyuncunun ekranında | Geçti |
| `mac_gorev` | Görevler gerçek maçta ilerler | Geçti |
| `mac_m416` | Kelebekler, namlu, eleme bildirimi, şarjör efekti; şarjör süresi eskisiyle aynı (2,3 sn) | Geçti |
| `mac_incele` | Silah inceleme hareketi iki ekranda ve 1. şahısta | Geçti |
| `mac_dans` | Kelebek Dansı lobide ve maçta; hakkı olmayan yapamaz | Geçti (iki parça hâlinde koşuldu) |
| `mac_araba` | Cabrio: binme, sürüş, direksiyon, fren, 1. şahıs, enkaz; hız ötekilerle aynı | Geçti |
| `mac_yolcu` | Cabrioda yolcu; pembe paraşütle iniş, öteki oyuncunun gözünden | Geçti |
| `mac_sus` | Avatar, çerçeve, arka plan, ünvan, emoji | Geçti |
| `mac_yuk` | Çizim yükü ve RP ekranının bellek iadesi | Geçti |

Eski sistemler: Karayel, Çanakkale ve Ambar genel denemesi, iki oyunculu araç, genel ayarlar, ses, düzen kodları, araçta oturuş, araçların devrilmemesi, tırmanma ve eski kostümler geçti.
`v118/desen118` 7 adımda, `v51/efekt_ayri` 6 adımda kalıyor; ikisi de RP öncesi sürümde (147.0-1) aynı adımlarda kalıyor.

## 150: Buz Perisi ve ücretsiz ödüller
- 20. seviyedeki saç kalktı, yerine 3B "Buz Perisi" kıyafeti geldi; 20 Buz Perisi, 22 AKM - Gül Kurusu ve 82 Pembe Takım ücretsiz sıradadır. UC toplamı 600 kaldı.
- Saç hakkı olan hesap ilk girişte Buz Perisi hakkını alır, saç silinir (`rp.js` goc).
- Kıyafet projede sıfırdan çizildi (`Unity/Tools/RP1/kis.py`, `kis_doku.py`, `kis_giy.py`); başka oyunun dosyası kullanılmadı. Etek bacak kemiklerine bağlı gerçek kumaş hareketi yapar, çömelince uyluğa oturur.
- Eldiveni kıyafetle birlikte gelir; oyuncu kendi eldivenini seçtiyse o görünür.

## Bilinen sınırlar
- Kelebek Dansı için görsel gelmedi; metindeki sıra uygulandı. Kalp hareketinin hazır kaydı bulunmadığından o bölümde kollar elle yerleştirildi; dansın geri kalanı gerçek hareket kaydıdır.
- Başörtülü karakterlerde taç örtünün üstünde durur.
- Taç takılıyken kask görünmez, koruması aynıdır. Çanakkale üniformasında taç ve kanat görünmez.
- Avatar, çerçeve, arka plan, ünvan ve emoji önizlemesi 2 boyutludur (eşyanın kendisi de öyle).
- Gerçek iPhone ve Android'de denenmedi.

## Bütün ödüller
| Seviye | RP (660 UC) | Ücretsiz |
|---|---|---|
| 1 | Kristal Kelebek Avatarı | Pembe Tomurcuk Avatarı |
| 2 | 5 UC |  |
| 3 | Kalp Emojisi |  |
| 4 | 5 UC |  |
| 5 | 5 UC | Selam Emojisi |
| 6 | 5 UC |  |
| 7 | Gül Kristali Profil Arka Planı |  |
| 8 | 5 UC |  |
| 9 | 10 UC |  |
| **10** | **Kristal Kelebek Tacı** | 5 UC |
| 11 | Kelebek Emojisi |  |
| 12 | 5 UC |  |
| 13 | 5 UC |  |
| 14 | Rose Gold Taç Avatarı |  |
| 15 | 25 UC | 5 UC |
| 16 | "Kristal Kalp" Ünvanı |  |
| 17 | 5 UC |  |
| 18 | 5 UC |  |
| 19 | 10 UC |  |
| **20** | Pembe Tomurcuk Profil Arka Planı | **Buz Perisi Kıyafeti** |
| 21 | Taç Emojisi |  |
| 22 | 5 UC | AKM - Gül Kurusu |
| 23 | 5 UC |  |
| 24 | Pembe Ayı Avatarı |  |
| 25 | 25 UC | 5 UC |
| 26 | 5 UC |  |
| 27 | 5 UC |  |
| 28 | İnci Beyazı Profil Arka Planı |  |
| 29 | 10 UC |  |
| **30** | **Pembe Kelebek Paraşütü** | Teşekkür Emojisi |
| 31 | 5 UC |  |
| 32 | Öpücük Emojisi |  |
| 33 | 10 UC |  |
| 34 | 5 UC |  |
| 35 | Kristal Kelebek Çerçevesi | 5 UC |
| 36 | 25 UC |  |
| 37 | 5 UC |  |
| 38 | Melek Kanadı Avatarı |  |
| 39 | 10 UC |  |
| **40** | **Pembe Kraliçe Oyuncak Ayı Çantası** | 5 UC |
| 41 | 5 UC |  |
| 42 | 5 UC |  |
| 43 | Pembe Kız Eldiveni |  |
| 44 | Gülen Yüz Emojisi |  |
| 45 | 10 UC | İnci Avatarı |
| 46 | 5 UC |  |
| 47 | "Kelebek Avcısı" Ünvanı |  |
| 48 | 25 UC |  |
| 49 | 5 UC |  |
| **50** | **M416 - Kelebek Kraliçesi** | 5 UC |
| 51 | 5 UC |  |
| 52 | Lavanta Gecesi Profil Arka Planı |  |
| 53 | 5 UC |  |
| 54 | 5 UC |  |
| 55 | 5 UC | Üzgün Emojisi |
| 56 | 25 UC |  |
| 57 | Yıldız Emojisi |  |
| 58 | Kristal Gül Avatarı |  |
| 59 | 5 UC |  |
| **60** | **Kelebek Dansı** | 5 UC |
| 61 | 5 UC |  |
| 62 | 10 UC |  |
| 63 | 5 UC |  |
| 64 | Zafer Emojisi |  |
| 65 | 5 UC | 5 UC |
| 66 | 5 UC |  |
| 67 | Kristal Saray Profil Arka Planı |  |
| 68 | 25 UC |  |
| 69 | 5 UC |  |
| 70 | 5 UC | "Sezon 1 Savaşçısı" Ünvanı |
| 71 | Kristal Kalkan Avatarı |  |
| 72 | 5 UC |  |
| 73 | 10 UC |  |
| 74 | "Kraliçenin Muhafızı" Ünvanı |  |
| **75** | **Pembe Kraliçe Cabrio** | 5 UC |
| 76 | 5 UC |  |
| 77 | 5 UC |  |
| 78 | 10 UC |  |
| 79 | 5 UC |  |
| 80 | 25 UC | 5 UC |
| 81 | 5 UC |  |
| 82 | 5 UC | Pembe Takım |
| 83 | 5 UC |  |
| 84 | 10 UC |  |
| 85 | Pembe Ateş Emojisi | Kupa Emojisi |
| 86 | 5 UC |  |
| 87 | 10 UC |  |
| 88 | Rose Gold Taç Çerçevesi |  |
| 89 | 5 UC |  |
| **90** | **Pembe Melek Kanatları** | Sezon 1 Çerçevesi |
| 91 | 5 UC |  |
| 92 | 10 UC |  |
| 93 | 5 UC |  |
| 94 | 5 UC |  |
| 95 | 25 UC | 5 UC |
| 96 | 5 UC |  |
| 97 | Pembe Kraliçe Avatarı |  |
| 98 | Pembe Kraliçe Profil Arka Planı |  |
| 99 | "Pembe Kraliçe" Ünvanı |  |
| **100** | **Pembe Kraliçe Kadın Kıyafeti** | 5 UC |

# RP SEZON 01 – PEMBE KRALİÇE

Dal: `claude/rp-sezon1`, 148.0-1 ile ana sürüme (`claude/oyun`) girdi. Hiçbir gerçek oyuncunun UC'sine dokunulmadı. Sezon, sunucunun sahibi komut verene kadar kapalıdır.

## Nerede yapıldı
Oyuncuların oynadığı oyun `web/` altındaki three.js sürümüdür; APK, IPA ve EXE bunun aynısını paketler. RP bu sürüme ve onun Node sunucusuna yapıldı. `Unity/` projesine RP eklenmedi: bu ortamda Unity Editor yok, Unity prefabı ve Unity Profiler ölçümü yapılamaz. "Prefab" karşılığı burada: model dosyası (`web/img/rp/*.bin`) + doku (`*.webp`) + simge + envanter anahtarı.

## Sezonu açmak
Sunucuda, `sunucu` klasöründe:

| Komut | Ne yapar |
|---|---|
| `node yetki.js rp baslat` | Bu gece 00.00'da (Türkiye) başlatır, 30 gün sürer |
| `node yetki.js rp baslat hemen` | Hemen başlatır; o an oyunda olanlara birkaç saniye içinde kendiliğinden görünür |
| `node yetki.js rp durum` | Başlangıç, bitiş ve durum |

Süren sezonun üstüne yazılmaz. 2. sezon: `sunucu/rp_veri.js` içindeki `SEZONLAR`'a `2` numarasıyla yeni kayıt.

## Kurallar
- 660 UC, 100 seviye, seviye başına 100 RP. Fazla puan sonraki seviyeye geçer.
- RP almadan da görev yapılır ve seviye ilerler. RP sonradan alınırsa geçilmiş seviyelerin bütün RP ödülleri alınabilir olur.
- UC düşme ile RP'nin açılması sunucuda tek adımdır. Aynı anda gelen iki istek ikinci kez UC düşmez. UC yetmezse hiçbir şey değişmez ve "Yetersiz UC" yazar.
- UC tek yerde durur (oyunun eski UC'si). RP ödüllerinde UC, sandık kuponu, oyun parası, jeton, geliştirme malzemesi ve sprey yoktur; bunlar oyunun ekonomisinde bulunmuyor, yenisi uydurulmadı.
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
| Saç | 66.394 / 23.901 / 9.808 / 680 | 2,0 MB |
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
| `sunucu_rp` | Satın alma, yetersiz UC, aynı anda iki istek, görev, puan, seviye, geç alım, ödül, sezon sonu, sahte istekler | 150/150 |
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

## Bilinen sınırlar
- Kelebek Dansı için görsel gelmedi; metindeki sıra uygulandı. Kalp hareketinin hazır kaydı bulunmadığından o bölümde kollar elle yerleştirildi; dansın geri kalanı gerçek hareket kaydıdır.
- Başörtülü karakterlerde RP saçı gösterilmez, taç örtünün üstünde durur.
- Taç takılıyken kask görünmez, koruması aynıdır. Çanakkale üniformasında taç, saç ve kanat görünmez.
- Avatar, çerçeve, arka plan, ünvan ve emoji önizlemesi 2 boyutludur (eşyanın kendisi de öyle).
- Gerçek iPhone ve Android'de denenmedi.

## Bütün ödüller
| Seviye | RP (660 UC) | Ücretsiz |
|---|---|---|
| 1 | Kristal Kelebek Avatarı | Pembe Tomurcuk Avatarı |
| 2 | Kiraz Çiçeği Silah Deseni |  |
| 3 | Kalp Emojisi |  |
| 4 | Şafak Sandık Deseni |  |
| 5 | Bayrak Eldiven | Selam Emojisi |
| 6 | Kum Rengi Paraşüt |  |
| 7 | Gül Kristali Profil Arka Planı |  |
| 8 | Şafak Silah Deseni |  |
| 9 | Kiraz Çiçeği Sandık Deseni |  |
| **10** | **Kristal Kelebek Tacı** | Bayrak Sandık Deseni |
| 11 | Kelebek Emojisi |  |
| 12 | Gece Kaskı |  |
| 13 | Çöl Silah Deseni |  |
| 14 | Rose Gold Taç Avatarı |  |
| 15 | Çöl Sandık Deseni | Mermilik |
| 16 | "Kristal Kalp" Ünvanı |  |
| 17 | Şafak Eldiven |  |
| 18 | Gaz Maskesi |  |
| 19 | Bayrak Silah Deseni |  |
| **20** | **Kelebek Prenses Saçı** | Pembe Tomurcuk Profil Arka Planı |
| 21 | Taç Emojisi |  |
| 22 | Kaplan Sandık Deseni |  |
| 23 | Şehir Kamuflajı Takımı |  |
| 24 | Pembe Ayı Avatarı |  |
| 25 | Gümüş Silah Deseni | Büyük Çöl Çantası |
| 26 | Avcı Bıçağı |  |
| 27 | Gümüş Sandık Deseni |  |
| 28 | İnci Beyazı Profil Arka Planı |  |
| 29 | Kaplan Eldiven |  |
| **30** | **Pembe Kelebek Paraşütü** | Teşekkür Emojisi |
| 31 | Kaplan Silah Deseni |  |
| 32 | Öpücük Emojisi |  |
| 33 | Okyanus Sandık Deseni |  |
| 34 | Küçük Siyah Çanta |  |
| 35 | Kristal Kelebek Çerçevesi | Gece Sandık Deseni |
| 36 | Zümrüt Silah Deseni |  |
| 37 | Zümrüt Sandık Deseni |  |
| 38 | Melek Kanadı Avatarı |  |
| 39 | Çini Eldiven |  |
| **40** | **Pembe Kraliçe Oyuncak Ayı Çantası** | Kar Kaskı |
| 41 | Zehir Silah Deseni |  |
| 42 | Gece Takımı |  |
| 43 | Zehir Sandık Deseni |  |
| 44 | Gülen Yüz Emojisi |  |
| 45 | Çini Silah Deseni | İnci Avatarı |
| 46 | Altın Gözlük |  |
| 47 | "Kelebek Avcısı" Ünvanı |  |
| 48 | Çini Sandık Deseni |  |
| 49 | Gece Eldiven |  |
| **50** | **M416 - Kelebek Kraliçesi** | Okyanus Silah Deseni |
| 51 | Gece Silah Deseni |  |
| 52 | Lavanta Gecesi Profil Arka Planı |  |
| 53 | Yakut Sandık Deseni |  |
| 54 | Kelebek Bıçak |  |
| 55 | Lacivert Paraşüt | Üzgün Emojisi |
| 56 | Yakut Silah Deseni |  |
| 57 | Yıldız Emojisi |  |
| 58 | Kristal Gül Avatarı |  |
| 59 | Neon Eldiven |  |
| **60** | **Kelebek Dansı** | Okyanus Eldiven |
| 61 | Neon Sandık Deseni |  |
| 62 | Neon Silah Deseni |  |
| 63 | Kar Kamuflajı Takımı |  |
| 64 | Zafer Emojisi |  |
| 65 | Mermer Sandık Deseni | Büyük Siyah Çanta |
| 66 | Mermer Silah Deseni |  |
| 67 | Kristal Saray Profil Arka Planı |  |
| 68 | Yakut Eldiven |  |
| 69 | Yıldırım Sandık Deseni |  |
| 70 | Yıldırım Silah Deseni | "Sezon 1 Savaşçısı" Ünvanı |
| 71 | Kristal Kalkan Avatarı |  |
| 72 | Turuncu Paraşüt |  |
| 73 | Kuzey Işıkları Sandık Deseni |  |
| 74 | "Kraliçenin Muhafızı" Ünvanı |  |
| **75** | **Pembe Kraliçe Cabrio** | Bayrak Paraşütü |
| 76 | Kuzey Işıkları Silah Deseni |  |
| 77 | Kuzey Işıkları Eldiven |  |
| 78 | Hatchback Araç Görünümü |  |
| 79 | Altın Sandık Deseni |  |
| 80 | Bordo Takım | Deniz Takımı |
| 81 | Buz Silah Deseni |  |
| 82 | Pala |  |
| 83 | Buz Sandık Deseni |  |
| 84 | Buz Eldiven |  |
| 85 | Pembe Ateş Emojisi | Kupa Emojisi |
| 86 | Alev Silah Deseni |  |
| 87 | Alev Sandık Deseni |  |
| 88 | Rose Gold Taç Çerçevesi |  |
| 89 | Galaksi Silah Deseni |  |
| **90** | **Pembe Melek Kanatları** | Sezon 1 Çerçevesi |
| 91 | Galaksi Sandık Deseni |  |
| 92 | Lav Silah Deseni |  |
| 93 | Ejder Eldiven |  |
| 94 | Lav Sandık Deseni |  |
| 95 | Ejder Silah Deseni | Anka Sandık Deseni |
| 96 | Spor Araba Görünümü |  |
| 97 | Pembe Kraliçe Avatarı |  |
| 98 | Pembe Kraliçe Profil Arka Planı |  |
| 99 | "Pembe Kraliçe" Ünvanı |  |
| **100** | **Pembe Kraliçe Kadın Kıyafeti** | Anka Silah Deseni |

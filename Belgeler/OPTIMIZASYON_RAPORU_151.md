# SON CEPHE – Optimizasyon raporu, 151.0-1

Tarih: 29.12.2026. İki ayrı parça var:

- **Web (telefondaki şimdiki oyun):** Çanakkale, Karayel Adası, Kum Kale 8v8 ve Ambar burada çalışıyor. Düzeltmeler eski ve yeni sürüm art arda ölçülerek yapıldı.
- **Unity (`Unity/`, 6000.3.31f1):** Dört haritanın sahnesi henüz yok. Eksik sistemler yazıldı, gerçek Unity kitaplıklarıyla derlendi; Editor'de ve telefonda çalıştırılmadı. Ayrıntı: `Unity/Belgeler/PERFORMANS_UNITY.md`, 10. ve 11. bölüm.

Grafik kalitesi, çözünürlük, doku, görüş mesafesi, gölge, efekt, menü, denetim, silah ve araç değerleri değişmedi. Kaliteyi kendiliğinden düşüren yeni bir sistem eklenmedi.

## Ölçüm koşulları

- Bulut bilgisayarı, yazılımla çizen Chromium (SwiftShader), 4 çekirdek. **Telefon değildir:** sayılar yalnız birbirleriyle karşılaştırılır, telefondaki kare hızını göstermez.
- Önce: 150.0-1. Sonra: bu sürüm. İki sürüm yan yana, aynı anda, aynı noktada, HDR düzeyinde ve sabit 1603×741 çizimle koştu. Oyunun kendi uyarlamalı çözünürlüğü ölçüm için iki tarafta da kilitlendi.
- Maç içeriği (botların yeri, eşya) her koşuda biraz farklıdır; birkaç karelik fark anlamlı sayılmamalıdır.
- "Oyun işi", kare başına JavaScript süresidir. "Çöp", kare başına atılan geçici bellektir (Unity'deki GC Alloc karşılığı).
- GPU süresi, gerçek telefonda FPS, ısınma ve pil: **Test edilmedi.**
- 30 dakikalık oyunda haritaya giriş dakikaları (yükleme perdesi) ayrı tutuldu; tabloda yalnız oyun dakikaları var.
- 30 dakikalık oyun bomba, tank ve havan düzeltmelerinden önceki kodla koştu. Düzeltmelerden sonra aynı harita sırası kısa sürelerle yeniden koşuldu: 9 giriş, 4,9 dakika, 0 hata

## Önce / sonra özeti

| Ölçüt | Önce | Sonra | Nereden |
|---|---|---|---|
| Ortalama FPS | 36,3 | 37,2 | 30 dakikalık oyun |
| 1% Low FPS (dakika ortancası) | 20,0 | 20,0 | 30 dakikalık oyun |
| CPU kullanımı (oyun işi, ms/kare) | 7,94 | 7,18 | 30 dakikalık oyun |
| GPU kullanımı | Test edilmedi | Test edilmedi | bu ortamda ekran kartı yok |
| RAM kullanımı (oyun belleği, en yüksek MB) | 258,9 | 257,4 | 30 dakikalık oyun |
| Draw Calls (kare başına) | 148 | 157 | dört harita, 1 tur; maç içeriği farklı |
| SetPass Calls (program değişimi) | 50 | 52 | dört harita, 1 tur; maç içeriği farklı |
| GC Alloc (KB/kare) | 390 | 274 | dört harita, 3 tur |
| Harita yükleme süresi (sn) | Çanakkale 7,7, Karayel Adası 4,0, Kum Kale 8v8 2,1, Ambar 1,7 | Çanakkale 9,6, Karayel Adası 4,9, Kum Kale 8v8 2,2, Ambar 1,8 | 3 tur |
| En yüksek kare süresi (oyun işi, ms) | 130,6 | 60,0 | 30 dakikalık oyun |
| Anlık takılma (33 ms üstü kare) | 11 | 9 | 30 dakikalık oyun |
| 16,7 ms üstü kare | 500 | 241 | 30 dakikalık oyun |
| Ağ veri kullanımı (inen KB/sn) | 2,5 | 2,2 | dört harita; ağ kodu değişmedi, fark maçtan |

Anlık takılmada 30 dakikalık fark küçüktür (11 → 9); asıl kazanç ilk kullanımlarda (uçak, ilk atış, araç, dalış) ve 16,7 ms üstü karelerdedir.

## Ayrıntılı ölçümler

### Harita yükleme

| Harita | Yükleme, önce | sonra | Perde açılana kadar, önce | sonra |
|---|---|---|---|---|
| Çanakkale | 7,7 sn | 9,6 sn | 8,8 sn | 10,3 sn |
| Karayel Adası | 4,0 sn | 4,9 sn | 4,5 sn | 5,4 sn |
| Kum Kale 8v8 | 2,1 sn | 2,2 sn | 2,6 sn | 2,8 sn |
| Ambar | 1,7 sn | 1,8 sn | 2,1 sn | 2,4 sn |

### Kare ölçümleri (3 tur, ortanca)

| Sahne | Ortalama FPS | İşlemci işi, ms/kare | En uzun iş, ms | 16,7 ms'yi aşan kare | Çöp, KB/kare | Maç içi derleme |
|---|---|---|---|---|---|---|
| Çanakkale, durma | 41,0 → 43,2 | 6,6 → 6,0 | 15,8 → 11,3 | 0 → 0 | 681 → 251 | 0 → 0 |
| Çanakkale, koşma | 39,5 → 42,0 | 7,3 → 6,8 | 19,5 → 18,1 | 1 → 1 | 486 → 370 | 0 → 0 |
| Çanakkale, hızlı kamera | 41,1 → 40,5 | 6,4 → 6,5 | 15,4 → 15,1 | 0 → 0 | 282 → 243 | 0 → 0 |
| Çanakkale, çatışma ve patlama | 39,5 → 39,0 | 6,1 → 6,6 | 25,8 → 17,4 | 1 → 1 | 266 → 195 | 1 → 0 |
| Çanakkale, araç | 38,9 → 38,4 | 8,2 → 8,0 | 27,1 → 25,5 | 8 → 5 | 1.004 → 848 | 4 → 0 |
| Karayel Adası, durma | 40,3 → 41,7 | 6,3 → 5,5 | 19,3 → 10,6 | 1 → 0 | 169 → 134 | 0 → 0 |
| Karayel Adası, koşma | 38,1 → 40,2 | 6,8 → 6,1 | 38,1 → 66,9 | 2 → 2 | 261 → 249 | 1 → 0 |
| Karayel Adası, hızlı kamera | 37,1 → 38,8 | 7,7 → 6,4 | 66,8 → 18,9 | 3 → 1 | 296 → 198 | 4 → 0 |
| Karayel Adası, çatışma ve patlama | 33,9 → 32,5 | 9,1 → 8,4 | 23,2 → 27,1 | 2 → 2 | 340 → 223 | 1 → 0 |
| Karayel Adası, araç | 34,6 → 34,6 | 9,3 → 9,0 | 41,8 → 48,6 | 12 → 9 | 427 → 338 | 3 → 0 |
| Kum Kale 8v8, durma | 43,2 → 44,2 | 6,2 → 6,0 | 15,5 → 13,9 | 0 → 0 | 580 → 323 | 0 → 0 |
| Kum Kale 8v8, koşma | 45,2 → 43,6 | 5,7 → 5,5 | 18,4 → 15,7 | 1 → 0 | 440 → 266 | 1 → 0 |
| Kum Kale 8v8, çatışma ve patlama | 45,6 → 40,7 | 4,9 → 5,3 | 25,9 → 11,5 | 1 → 0 | 264 → 181 | 1 → 0 |
| Ambar, durma | 46,8 → 47,4 | 5,0 → 4,8 | 11,4 → 10,0 | 0 → 0 | 284 → 226 | 1 → 0 |
| Ambar, koşma | 41,2 → 47,6 | 5,9 → 4,9 | 14,3 → 15,3 | 0 → 0 | 343 → 270 | 0 → 0 |
| Ambar, çatışma ve patlama | 39,8 → 44,4 | 6,2 → 5,1 | 29,9 → 13,1 | 1 → 0 | 242 → 188 | 1 → 0 |

### Atlama, su ve yeniden doğma (2 tur, ortanca)

| Sahne | Ortalama FPS | İşlemci işi, ms/kare | En uzun iş, ms | 16,7 ms'yi aşan kare | Çöp, KB/kare | Maç içi derleme |
|---|---|---|---|---|---|---|
| Çanakkale, uçak | 39,5 → 44,6 | 6,7 → 5,5 | 11,4 → 9,0 | 0 → 0 | 206 → 130 | 0 → 0 |
| Çanakkale, düşüş | 39,8 → 44,5 | 6,5 → 5,5 | 14,9 → 22,8 | 1 → 1 | 187 → 127 | 0 → 0 |
| Karayel Adası, uçak | 40,0 → 46,0 | 6,5 → 3,9 | 1.110,8 → 154,7 | 5 → 3 | 301 → 316 | 4 → 2 |
| Karayel Adası, düşüş | 40,1 → 42,0 | 5,2 → 4,8 | 30,3 → 25,0 | 1 → 1 | 214 → 158 | 0 → 0 |
| Karayel Adası, paraşüt ve iniş | 35,9 → 43,6 | 7,5 → 4,5 | 86,5 → 32,4 | 18 → 3 | 328 → 128 | 11 → 0 |
| Karayel Adası, suya giriş ve yüzme | 47,2 → 48,1 | 3,8 → 3,7 | 9,5 → 11,8 | 0 → 0 | 152 → 117 | 0 → 0 |
| Karayel Adası, dalma | 45,3 → 47,6 | 3,7 → 3,3 | 17,7 → 8,4 | 1 → 0 | 172 → 131 | 1 → 0 |
| Karayel Adası, sudan çıkış | 44,0 → 45,1 | 4,7 → 4,5 | 26,0 → 26,9 | 1 → 1 | 143 → 101 | 1 → 0 |
| Ambar, ölme ve yeniden doğma | 50,2 → 49,7 | 4,1 → 4,0 | 16,3 → 14,9 | 1 → 0 | 255 → 224 | 2 → 0 |

### Ağ ve sunucu (20 sn, tek gerçek oyuncu, gerisi bot)

| Harita | İnen veri, KB/sn | Giden, KB/sn | İnen paket/sn | Sunucu adımı, ms |
|---|---|---|---|---|
| Çanakkale | 2,2 → 1,0 | 0,12 → 0,12 | 32 → 32 | 1,36 → 1,00 |
| Karayel Adası | 2,8 → 2,5 | 0,12 → 0,13 | 32 → 32 | 0,34 → 0,36 |
| Kum Kale 8v8 | 3,1 → 3,2 | 0,12 → 0,12 | 31 → 31 | 0,77 → 0,70 |
| Ambar | 2,1 → 2,1 | 0,12 → 0,12 | 32 → 31 | 0,49 → 0,42 |

### Çizim sayaçları (kare başına)

| Sahne | Çizim çağrısı | Program değişimi (SetPass karşılığı) | Üçgen | Doku bağlama | Ekran kartına yazılan, KB |
|---|---|---|---|---|---|
| Çanakkale, durma | 179 → 182 | 59 → 64 | 497.256 → 571.154 | 160 → 129 | 96 → 79 |
| Çanakkale, koşma | 201 → 212 | 61 → 63 | 502.679 → 533.420 | 148 → 144 | 183 → 149 |
| Çanakkale, hızlı kamera | 199 → 207 | 61 → 64 | 527.376 → 525.932 | 144 → 150 | 76 → 69 |
| Çanakkale, çatışma ve patlama | 155 → 194 | 54 → 66 | 481.067 → 541.539 | 119 → 147 | 53 → 78 |
| Çanakkale, araç | 200 → 239 | 60 → 63 | 561.719 → 619.025 | 143 → 163 | 161 → 232 |
| Karayel Adası, durma | 152 → 212 | 46 → 53 | 294.920 → 370.126 | 101 → 130 | 0 → 0 |
| Karayel Adası, koşma | 189 → 193 | 51 → 50 | 340.545 → 363.733 | 127 → 122 | 35 → 34 |
| Karayel Adası, hızlı kamera | 193 → 223 | 52 → 60 | 348.631 → 372.294 | 130 → 148 | 18 → 19 |
| Karayel Adası, çatışma ve patlama | 191 → 221 | 54 → 62 | 341.184 → 337.678 | 121 → 145 | 4 → 4 |
| Karayel Adası, araç | 260 → 276 | 62 → 73 | 422.120 → 405.362 | 158 → 209 | 10 → 6 |
| Kum Kale 8v8, durma | 149 → 130 | 55 → 49 | 219.425 → 225.024 | 174 → 121 | 1 → 1 |
| Kum Kale 8v8, koşma | 87 → 94 | 39 → 42 | 188.751 → 183.117 | 94 → 78 | 0 → 1 |
| Kum Kale 8v8, çatışma ve patlama | 71 → 77 | 31 → 32 | 166.044 → 164.834 | 58 → 45 | 3 → 3 |
| Ambar, durma | 112 → 101 | 49 → 46 | 101.822 → 94.237 | 118 → 98 | 4 → 3 |
| Ambar, koşma | 80 → 80 | 39 → 38 | 81.663 → 88.163 | 73 → 56 | 5 → 5 |
| Ambar, çatışma ve patlama | 123 → 112 | 52 → 44 | 116.263 → 97.051 | 107 → 81 | 2 → 5 |

### 30 dakikalık kesintisiz oyun (haritadan haritaya)

| Ölçüm | Önce | Sonra |
|---|---|---|
| Süre, dk | 31,6 | 31,7 |
| Ortalama FPS | 36,3 | 37,2 |
| 1% Low FPS (dakika ortancası) | 20,0 | 20,0 |
| İşlemci işi, ms/kare | 7,94 | 7,18 |
| En uzun iş, ms | 130,6 | 60,0 |
| 16,7 ms'yi aşan kare | 500 | 241 |
| 33 ms'yi aşan kare | 11 | 9 |
| Bellek, ilk dakika (MB) | 143,3 | 137,4 |
| Bellek, son dakika (MB) | 258,9 | 253,9 |
| Doku sayısı, son | 198 | 194 |
| Model parçası, son | 543 | 619 |
| Program, son | 146 | 155 |

## Takılmaların nedenleri ve yapılanlar

| Neden (ölçüldü) | Yapılan | Dosya |
|---|---|---|
| İlk atış, dürbün, bıçak, bomba, ölüm sandığı, araç içi ve takım işareti maçın ortasında gölgelendirici derletiyordu | Hepsi yükleme perdesinin arkasında bir kez gerçekten çizilir | `isit151` `game` `akici98` `mac` `arac` `kokpit` `arenaui` `kovan` `sandik` `kopek51` |
| Aynı kişi malzemesi iki ayrı ayarla iki kez derleniyordu | Ayar doğarken verilir | `karlod` `kostum50` `kiyafet` `eldiven` |
| Gölge geçişinde kesimsiz malzemenin dokusu boşuna okunuyor, çizim sırasına ve ışık sayısına göre yeni gölge programı çıkıyordu | Doku yalnız kesimli malzemede bağlanır; yüz ayarı ve ışık sayısı ayrı program istemez | `lib/three.module` `golge` |
| Karayel Adası'nda gökyüzü resmi tam uçağa binildiği karede hazırlanıyordu (bu ortamda 0,9-1,2 sn donma) | Yükleme ekranının başında hazırlanır | `isit151` `game` |
| Çanakkale'ye ikinci girişte bomba, önceki maçın silinmiş dokusuyla çiziliyordu; hava saldırısında 3 kare yarıda kesiliyordu (150.0-1'de de olan hata) | Bomba her maçın kendi modelinden alınır; yarıda kesilen kare 3 → 0 | `hucum52` |
| Tank için de aynı hata vardı: birleşik parçaları ilk maçın silinmiş dokularını tutuyordu; ikinci Çanakkale maçının başında 6 kare yarıda kalıyordu (150.0-1'de de olan hata) | Parçalar saklanır, malzeme her maçın kendi modelinden alınır; yarıda kalan kare 6 → 0 | `tarama83` |
| Havanın yükleme hazırlığı, biten maçın bütün hazırlık nesnelerini lobide de bellekte tutuyordu (150.0-1'de de olan hata) | Hazırlık nesneleri iş bitince bırakılır; Çanakkale'den dönünce lobide kalan oyun belleği 149 → 106 MB (tek ölçüm) | `havan56` `isit151` |
| İlk turbo alevi, ilk dalış, inerken beliren ev ayrıntısı, sandık ve enkazlar maçta derleniyordu | Yükleme ekranında derlenir | `turboiz` `buyuk` `ada89` `game` |
| İki yüzü ayrı çizilen saydam malzeme her karede "değişti" sayılıyordu | İki yüzün programı saklanır | `lib/three.module` |
| Kutu, zemin, itme ve ışın sorguları her karede geçici liste üretiyordu | Sınırlar tek sayı dizisinde; kapı oynayınca yenilenir | `game` `kapi50` `buyuk` |
| Araçların uzak düzeyi yaklaşırken hesaplanıyordu (10-20 ms) | Boş karelerde önceden hesaplanır | `hafif50` |
| Araç gösterge dokusu binerken yükleniyordu (~20 ms) | Yakında araç varsa boş karede yüklenir | `kokpit` `arac` |
| Silah tutuşu ve ses dinleyicisi her karede yeni nesne üretiyordu | Nesneler yeniden kullanılır | `aliSilah` `uzuv` `sesler` |

Geliştirici paneli (`panel151`): yalnız sınama adresinde (`#test`) yüklenir; F8 ya da dört parmak. Oyuncular görmez.

**Görüntünün ve kuralların aynı kaldığının denetimi**

- Kutu, zemin, itme ve ışın sorguları: 200 bin rastgele soruda eski sürümle 0 fark.
- Silah tutuşu 200 bin, kol-bacak hesabı 24 bin örnekte 0 fark.
- Gölge: 90 rastgele cisimli sahnede 6 karenin görüntüsü ve gölge haritası bayt bayt aynı; gölge programı 51 → 14.
- İki geçişli saydam çizim: 0 farklı bayt.
- Dört haritada bozuk gölgelendirici: 0.
- Havan ve obüs: görünme, başına geçme ve bırakma eski sürümle aynı (7/7).
- Karayel Adası'nda uçaktan inişe kadar çizimi bekleten derleme: 17 → 0 veya 1 (üç koşu). Kalan 1-2 derleme boş karede yapılır, 2 ms sürer.
- Çanakkale'ye ikinci girişte, yükleme perdesi açıldıktan sonra 60 ms'yi aşan kare: 10 → 0.
- Dört haritada kapı açma ve kırmadan sonra kutu önbelleğinde 0 uyuşmazlık.

## 25 aşamanın durumu

| Aşama | Web (şimdiki oyun) | Unity |
|---|---|---|
| 1 Proje analizi | Yapıldı, dört haritada ölçüldü | Yapıldı (kod); ölçüm: Test edilmedi |
| 2 Merkezî sistem | Mevcut `kalite`, `akici98`, `havuz` korundu; ısıtma `isit151` eklendi | `GameOptimizationManager`, harita başına profil |
| 3 GPU Instancing | Zaten vardı (ağaç, ot, taş, kum torbası, ev parçaları); denetlendi | Zaten vardı |
| 4 Static batching | Bölgesel birleştirme zaten vardı | Bilerek açılmadı: SRP Batcher ve instancing ile çakışır, bellek ister. Çözümleme aracı grup grup raporlar |
| 5 World streaming | Zaten vardı (`buyuk`); uzak düzeyler boş kareye alındı | Vardı; harita başına değer ve küçük haritada tam yükleme eklendi |
| 6 Occlusion | Kapalı alan elemesi zaten vardı | Fırınlama aracı hazır; kapalı harita sahnesi olmadığı için çalıştırılmadı |
| 7 Frustum ve LOD | Vardı; geçiş hesabı takılması giderildi | Vardı |
| 8 Su | Yalnız Ada'da gerçek su var; yansıma kamerası yok. Suya giriş, dalış, çıkış ölçüldü | Yansıma ya da dalga yok, sistem eklenmedi |
| 9 Object pooling | Vardı; ilk kullanım hazırlığı eklendi | Vardı; maç başı yedeği, sis, patlama, roket ve ses eklendi |
| 10 Silah ve çatışma | İlk atış derlemesi kalktı, çöp azaldı; hasar, tepme, hız aynı | Hazırlık eklendi |
| 11 Araç ve uçak | İç mekân ve gösterge önceden hazır | 180 m ötesinde tekerlek görseli iki karede bir; duyulmayan motor sesi durur |
| 12 Loot | Merkezî ve bölgesel sorgu zaten vardı | Bölgesel ızgara eklendi |
| 13 Karakter ve animasyon | Uzak karakter seyreltmesi zaten vardı; çift derleme ve çöp giderildi | Vardı |
| 14 Fizik | Sorgular hızlandı; adım süresi değişmedi | Katman matrisi vardı; adım süresi değişmedi |
| 15 Bellek | Kare başına çöp azaldı; 0 bayt hedefi tutmadı | Vardı |
| 16 Shader warmup | Maç içi ilk çizim derlemesi Karayel Adası'na inişte görülen tek örnek dışında kalmadı | `GolgelendiriciIsitma` (öteki oturumun işi); harita yöneticisi ona bağlandı |
| 17 Ses | Düğüm havuzu denendi, kazanç ölçülmedi, eklenmedi | Ses havuzu hazırlığı, sessiz döngü durdurma |
| 18 Gölge ve ışık | Gölge geçişi sadeleşti, görüntü aynı | Değişmedi |
| 19 Ağ | Ölçüldü (yukarıda); paket biçimi ve sunucu değişmedi | Ağ istemcisi `Web/Ag` içinde (öteki oturumun işi); panel ping'i ondan okur. Yük: Test edilmedi |
| 20 Asenkron yükleme | Zaten vardı; ağır hazırlık perdenin arkasına alındı | Hazırlık kare kare bölünür |
| 21 Harita profilleri | Harita başına ayarlar zaten kodda | Beş profil |
| 22 Mobil | Mevcut FPS menüsü (30/45/60/90/120) korundu; 40 eklenmedi | ARM64, IL2CPP, Vulkan/GLES, Metal, ASTC ayarları vardı |
| 23 Geliştirici paneli | `panel151` | `PerformancePanel` |
| 24 Stres testleri | Yukarıdaki tablolar; telefonda: Test edilmedi | Test edilmedi |
| 25 Son kontrol | Bu rapor | C# derlemesi 65/65 temiz, saf testler 50/50 |

## Test edilemeyenler

- Gerçek iPhone ve Android'de FPS, GPU süresi, ısınma, pil ve kare aralığı düzeni.
- 30-40 / 60 / 90 / 120 FPS hedeflerinin telefonlarda tutup tutmadığı.
- Unity Editor, Unity Profiler, Frame Debugger, Memory Profiler; bu eklerle alınmış bir Android ya da iOS paketi. (Android derlemesi #5 başarılı oldu, ama bu ekleri içermiyor.)
- Birden çok gerçek oyuncuyla ağ yükü: ölçümde bir gerçek oyuncu, gerisi bottu. Gerçek mobil ağda ping ve paket kaybı da ölçülmedi.

## Kalan sorunlar

- Yükleme uzadı: Çanakkale'de yaklaşık 2 saniye, Karayel Adası'nda yaklaşık 1 saniye. Maç içindeki takılmaların bedeli budur.
- Kare başına sıfır çöp hedefi tutmadı; en çok çöp Çanakkale'de araç sürerken çıkıyor.
- Çizim çağrısını azaltan bir değişiklik yapılmadı. Aynı noktadan altı yöne bakışta toplam 3.462 → 3.441: fark maçın içeriğinden.
- Karayel Adası'nda koşarken arada bir uzun kare iki sürümde de görüldü (32-74 ms). Bu ortamın çizim sürecinden geliyor gibi görünüyor; telefonda olup olmadığı bilinmiyor.
- Unity'de dört haritanın sahnesi yok; harita profilleri ancak sahneler gelince denenebilir.

## Geri alma

Web değişiklikleri `web/` ve `Gelistirme/WebOyun/` içinde ayrı kayıtlardır; kayıtlar geri alınınca 150.0-1 davranışı döner. Sunucu kuralı, hesap ve veri biçimi değişmedi.

## Değişen web dosyaları

`ada89.js`, `akici98.js`, `aliSilah.js`, `arac.js`, `arenaui.js`, `buyuk.js`, `eldiven.js`, `game.js`, `golge.js`, `hafif50.js`, `harabeciz126.js`, `havan56.js`, `hucum52.js`, `kapi50.js`, `karlod.js`, `kiyafet.js`, `kokpit.js`, `kopek51.js`, `kostum50.js`, `kovan.js`, `lib/three.module.js`, `mac.js`, `sandik.js`, `sesler.js`, `tarama83.js`, `turboiz.js`, `uzuv.js`. Sürüm damgası: `index.html`, `paket.json`, `sw.js`.

Yeni: `isit151.js` (yükleme ekranındaki ön hazırlık), `panel151.js` (geliştirici paneli), `testler/v151/` (ölçüm ve denetim betikleri).

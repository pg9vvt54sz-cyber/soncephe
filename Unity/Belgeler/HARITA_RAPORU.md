# Harita v2 raporu (2026-12-22)

Kapsam: kullanıcının 19–25. bölüm talimatı (Tripo kredi sınırı, ücretsiz kaynaklar, tekrar kullanım, sekiz bölge,
mobil iyileştirme, maliyet raporu). Tarayıcı oyunu v18 olarak güncellendi; Unity tarafı ayrı bölümde.

## 1. Tripo AI kredisi
| | |
|---|---|
| İzin verilen üst sınır | 2.000 kredi |
| Bu talimattan önce | 15 üretim (en çok 750 kredi) |
| Bu talimatla | 3 üretim (en çok 150 kredi): Helikopter_Enkaz_1, Kum_Torbasi_Siper_1, Ucak_Parca_1 |
| Toplam kullanılan (tahmini üst değer) | en çok 900 |
| Sınırdan kalan | en az 1.100 |

Bağlayıcı hesap bakiyesini göstermiyor; kesin rakam Tripo Studio hesap sayfasındadır. Üç üretim de ilk denemede oldu,
hiçbir model ikinci kez üretilmedi. Ayrıntı: `KREDI_DEFTERI.md`.

## 2. Tripo ile üretilmiş modeller ve haritadaki kullanım sayıları
PatlamisAraba (kullanıcının kendi modeli) ×256 · Harabe_Ev_1 ×17 · Kamyon_Enkaz_1 ×16 · Harabe_Apt_3 ×15 · Harabe_Apt_2 ×10 ·
Kum_Torbasi_Siper_1 ×9 · Tank_Enkaz_1 ×8 · Harabe_Apt_1 ×8 · Ucak_Parca_1 ×6 · Tugla_Bina_1 ×5 · Otobus_Enkaz_1 ×5 ·
Depo_Tripo_1 ×4 · Su_Kulesi_1 ×3 · Helikopter ×1 · Helikopter_Enkaz_1 ×1 · Ucak_Enkaz_1 ×1.
Her kopya ortak ağ + ortak malzeme kullanır; fark dönüş, ölçek (0,94–1,08), renk tonu ve çevresindeki moloz/yanık izidir.

## 3. Ücretsiz kaynaklardan alınan içerik (hepsi CC0, ticari kullanım serbest)
| Kit | Model | Haritada örnek | Kaynak |
|---|---|---|---|
| Sokak | 19 | 934 | Poly Haven |
| Bitki | 12 | 3.331 | Poly Haven |
| Agac | 6 | 567 | Poly Haven |
| Esya | 16 | 418 | Poly Haven |
| Doga | 15 | 108 | Poly Haven |
| Mobilya | 16 | ~3.100 (ev içleri) | Poly Haven |
| Yikinti | 11 | 263 | OpenGameArt: Fleurman "Destroyed City Assets" (dokular Poly Haven) |
| Askeri | 7 | 81 | OpenGameArt: Yughues (Nobiax), rubberduck, Mixazzz |
| Dokular | 15 renk + 5 normal | yol, kaldırım, zemin, duvar, çatı | Poly Haven |

Model başına kaynak bağlantısı, yapan ve lisans: `Web/LISANSLAR.md` (kit kayıtlarından `Tools/HaritaUretici/lisans_uret.py` ile üretilir).
En çok tekrar kullanılanlar: çim/ot kartları (4 model, 2.672 örnek), PH_Elektrik_Diregi ×191, PH_Tel_Cit_1 ×159,
PH_Agac_Kucuk ×157, PH_Cop_Bidonu ×142, PH_Sokak_Lambasi_1 ×138.

Hesap istediği için KULLANILMAYAN kaynaklar: Sketchfab (indirme için hesap/anahtar), Unity Asset Store, Fab.
ambientCG ve Kenney bu ortamın ağ izinlerinde yok; gerek kalmadı.

## 4. Şehir
- Boyut 920 × 920 m, sabit tohum (20261222): her oyuncuda ve her açılışta aynı şehir (iki ayrı açılışta parmak izi eşit).
- Plan: 5 × 5 ana cadde (14–22 m), aralarında 16 ada; adalar ara sokaklarla bölünür. Ortada 22 m'lik bulvar ve meydan.
- Bölgeler: yıkık şehir merkezi (4 ada + Cumhuriyet Meydanı), hasarlı apartmanlar (2), terk edilmiş mahalleler (5; biri uçak izinde),
  harabe sanayi (2; duvarlı avlular, baca, depolar, hurdalık), Millet Parkı (helikopter enkazı), yanık cadde (araç kuyrukları),
  uçak enkazı alanı (sürüklenme izi, gövde, kopmuş kanatlar, yangın), askerî üs (duvar, nöbet binaları, çadırlar, tanklar, helikopter pisti).
- 418 girilebilir ev: dükkân 98, tek katlı ev 84, iki katlı ev 100, 2 katlı apartman 70, 3 katlı apartman 66
  (kapı, pencere, oda, koridor, merdiven, çatı; içlerinde kit mobilyaları).
- 6.142 çevre nesnesi + ev mobilyaları, 161 duvar parçası, 55 yangın, 27 duman sütunu, 141 sokak lambası, 8 yol barikatı, 75 trafik levhası (DUR, 50, park yasağı, yaya geçidi; oyun içinde çizilir, dış kaynak değil).
- Çarpışma: 71.433 kutu (bina tabanları gerçek taban alanından; küçük eşya kutu, ağaç gövdesi kapsül).

## 5. Mobil iyileştirme (tarayıcı)
- Model başına tek ağ + tek atlas; kopyalar GPU örneklemesiyle (InstancedMesh) çizilir.
- 57,5 m ve 115 m'lik iki parça ızgarası; nesneler mesafeye göre gizlenir (küçük eşya 22–32 m, mobilya ve ev içleri 30–45 m).
- Üç ayrıntı düzeyi: büyük modeller (yakın / ~3.000 üçgen / ~1.000 üçgen), ağaçlar (tam ağ / 11 üçgenlik kart, parça başına tek çizim),
  evler (tam / pencereli kutu, ev başına ~40 üçgen). Gölge yalnız yakın parçalarda.
- Uzak ganimet çizilmez (çizim çağrılarının yarısından fazlası buydu).
- Kamera uzaklığı dışındaki parçalar hiç çizilmez; büyük modeller dışında "occlusion culling" yok (tarayıcıda yok).

- Uyarlamalı kalite (`Web/kalite.js`, v18.3): kare hızı hedefin %82'sinin altına inerse çözünürlük basamak basamak (1 → 0,5) ve gölge
  yenileme sıklığı kısılır, cihaz rahatlayınca geri açılır. Çözünürlüğü kısmak işe yaramıyorsa tam kaliteye dönülür.
  7 cihaz modeliyle benzetim yapıldı; oyunda yazılım çiziciyle denendi (yaklaşık 1 → 2 kare/sn). Gerçek telefonda ölçülmedi.

Ölçümler (bu makinede yazılım çizici ile; kare hızı anlamlı değil, yük sayıları anlamlı):
| | İlk sürüm | Şimdi (masaüstü) | Şimdi (telefon boyutu, dokunmatik ayar) |
|---|---|---|---|
| Çizim çağrısı / kare | 133–1.524 | 55–471 | 110–383 |
| Üçgen / kare | 0,32–5,0 milyon | 0,26–1,2 milyon | 0,28–1,04 milyon |

- Bellek (Chromium, telefon boyutu): lobi 88 MB, maçta 316 MB JS belleği. Ekran kartı belleği ölçülmedi.
- İndirme: oyun seti 69,7 MB + lobi 19,7 MB (ilk açılışta; sonra önbellekten). v17'ye göre +19,4 MB.
- En ağır yer yanık cadde (yakındaki çok sayıda araç enkazı): ~1 milyon üçgen.

## 6. Yapılan testler (tarayıcı, otomatik)
- Aynı şehir: iki ayrı açılışta (masaüstü + telefon) parmak izi, ev ve nesne sayıları eşit.
- Yerleşim: ana yol üstünde bina/ağaç 0, dünya dışı nesne 0, yola taşan ev 0, çakışan ev çifti 0, ana yol ekseninin %99,6'sı açık (barikat boşlukları).
- Evler: 418 evin 418'inde kapı önü boş; fizik kopyasıyla kapı → koridor → merdiven → her kat → çatı yürüyüşü 418/418.
- Eski testler yeniden: çarpışma/araç (t22), hesap-rehine-uçak-gece (t15), yürüyüş/tırmanma/hasar animasyonları (t28): geçti.
- VPS derlemesi (yerel three.js + sunucu ağ katmanı): sayfa açılıyor, maç başlıyor, konsol hatası yok.
- Görsel: 18 bakış açısı + tam harita ekran görüntüleriyle bakıldı.

## 7. Eksikler ve bilinen kusurlar
- iPhone'da DENENMEDİ; gerçek kare hızı, ısınma ve bellek sınırı bilinmiyor.
- Plan düzgün ızgara (planlı şehir düzeni); eğri sokak yok. Hastane, okul, viyadük ve tünel v19'da eklendi (aşağıda).
- Uzak evler düz pencereli kutu olarak görünür. Yıkık bina kabuğunun dokusu yakından bulanık.
- Bazı hasarlı evlerde kendi moloz yığını (0,5 m) geçidi daraltır; zıplayarak aşılır.
- Araç ve patlama sesleri hâlâ sentez. Ateş/duman basit parçacık kartlarıdır.

## 8. v19: büyütülmüş şehir (2026-12-22, yalnız tarayıcı/sunucu sürümü)
- Boyut 0,92 × 1,9 km (öncesi 0,92 × 0,92). 877 ev, 115 hücre; hücre içleri 35 m kala yüklenir, uzaklaşınca atılır.
- Yeni bölgeler (`Web/bolgeler.js`): hastane, okullar, benzinlik, pazar, stadyum, gar, demiryolu seti ve 5 araç tüneli, ortası çökmüş viyadük, orman, yanık orman. Hepsi kodla kuruldu; yeni Tripo kredisi harcanmadı.
- Akış ölçümü (20 m/sn ile kuzeyden güneye, yazılım çizici): adım %95'te 4,0 ms, en çok 25 ms; aynı anda en çok 14/115 hücre; 45 m içinde ayrıntısız kare 0/2.715.
- Yük: çizim çağrısı 77–317, üçgen 178–709 bin; maçta 254–269 MB, baştan sona sürüş sonunda 386 MB JS belleği.
- Fizik: çakışan ev 0, yolda ev 0, kapısı kapalı ev 0; 5 tünelden 3 araçla geçiş 15/15.
- Unity tarafındaki şehir hâlâ 920 m'lik sürümdür.

## Sürüm 41 – büyük haritalar (2026-12-23)

| | Yıkık Şehir | Yeşil Vadi |
|---|---|---|
| Boyut / alan | 8 × 8 km / 64 km² (deniz dahil) | 2 × 2 km / 4 km² (deniz dahil) |
| Oyuncu | 100 | 52 |
| Hızlandırılmış deneme maçında süre | 1.722 sn (28,7 dk) | 814 sn (13,6 dk) |
| Yerleşim | 16 | 10 |
| Girilebilir ev | 1.933 yeni + 418 eski merkez | 209 |
| Eşya noktası | 12.550 | 833 |
| Araç | 141 | 50 |
| Köprü | 3 | 4 |

- Eski şehir (0,82 × 1,8 km) değişmeden yeni haritanın ortasında duruyor. Eski Yeşil Vadi'nin yerini yeni harita aldı.
- Ağaç, çalı, taş, çimen, zemin, duvar ve çatı dokuları Poly Haven (CC0); kaynak listesi LISANSLAR.md içinde. Tripo kredisi harcanmadı.
- Arazi 8 m (şehir) / 4 m (vadi) aralıklı yükseklik verisi; evler ve ağaçlar oyuncu yaklaştıkça kuruluyor. Yerde görüş 500 m sınırında, uçaktan yaklaşık 1.900 m.
- Sunucu aynı arazi, ev, ağaç, taş ve çit çarpışmasını kullanıyor: harita yükleme 0,14 sn (vadi) / 1,1 sn (şehir), maç adımı ortalama 0,18–0,25 ms.
- Eşya taraması yalnız yakındakilere bakıyor: şehirde kare başına 0,95 → 0,19 ms (bu makinede).
- Protokol 4: eski uygulamalar maça giremez, "Oyunu güncelle" ekranı çıkar.

Çevrim içi deneme (gerçek sunucu kodu, iki oyuncu): uçak konumu, atlayış, iniş yüksekliği, uzak köşede takım arkadaşını görme, eşya listesi, silah alma, araç sürme iki haritada da çalıştı.
Yapılmayanlar: gerçek iPhone/Android'de kare hızı ölçülmedi; haritalar yalnız tarayıcı/uygulama sürümünde, Unity projesinde yok.

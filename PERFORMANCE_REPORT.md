# SON CEPHE – Performans raporu (sürüm 34)

**Gerçek telefonda FPS, sıcaklık ve pil ölçülmedi.** Buradaki sayılar bulut bilgisayarında alındı.

## Sunucu

4 çekirdekli makine, her maçta 10 gerçek bağlantı ve 90 bot:

| Aynı anda maç | İşlemci (önce) | İşlemci (sonra) |
|---|---|---|
| 1 | %8,5 | %7,1 |
| 3 | %22 | %18 |
| 6 | %37 | %37 |
| 9 | %53 | %48 |
| 12 | %62 | %68 |
| 18 | %83 | %85 |

- Farklar ölçüm oynaklığı düzeyinde. Bu sürümde sunucu hızlanmadı.
- 12 maçta bellek yaklaşık 0,9 GB. Takılma görülmedi.
- Aynı anda açılacak maç sayısı artık işlemciye ve belleğe göre sınırlanıyor.

## Oyun

- Karakter başına animasyon ve el hesabı: kare başına yaklaşık 0,12 ms.
- Maça giriş (yerel sunucu): ilk maç 3,1–6,4 saniye, sonrakiler 2,3–4,1 saniye.
- Arka arkaya 10 maçta kod belleği 21,7 MB'tan 23,4 MB'a çıktı. Doku sayısı 65'te sabit kaldı.
- Geometri sayısı 3. maçtan 10. maça 53'ten 77'ye çıktı ve testin sınırını aştı (9/10). 12 maçlık koşuda 79'da durdu. Artışın nedeni ilk kez görülen modeller. Daha uzun koşu yapılmadı.

### Grafik düzeyleri

Bu makinede ekran kartı yok, çizim yazılımla yapılıyor. Kare süresi telefon FPS'i değildir; yalnız düzeyler arasında karşılaştırma içindir.

| Düzey | Çözünürlük | Gölge | Şehir (ms / çizim çağrısı) | Vadi (ms / çizim çağrısı) |
|---|---|---|---|---|
| Çok düşük | 675×312 | yok | 263 / 282 | 398 / 106 |
| Düşük | 844×390 | 512 | 419 / 421 | 627 / 190 |
| Orta | 1097×507 | 1024 | 393 / 314 | 650 / 171 |
| Yüksek | 1350×624 | 2048 | 427 / 315 | 652 / 172 |
| Ultra | 2532×1170 | 2048 | 441 / 315 | 668 / 172 |

Çözünürlük 3x telefon ekranı içindir; süreler 1x ekranda ölçüldü. 30, 45 ve 60 FPS sınırları çalışıyor. 90 ve 120 FPS'in kendisi görülemedi.

## Boyut

| Dosya | Boyut |
|---|---|
| APK | 114 MB |
| IPA (imzasız) | 110 MB |
| Oyun dosyaları (uygulamanın içinde) | 113 MB |

EXE GitHub Actions'ta derlenir; boyutu derleme sayfasında görünür.

- Bütün harita, karakter, araç, silah, desen ve ses dosyaları uygulamanın içinde. İlk açılışta kaynak indirilmez.
- Güncellemede yalnız değişen dosyalar iner.

## Ölçülmeyenler

- 60 dakikalık kesintisiz oyun.
- Telefonda RAM, GPU belleği, sıcaklık ve pil.

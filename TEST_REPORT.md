# SON CEPHE – Test raporu (sürüm 34)

Bütün testler otomatik ve bulut bilgisayarında yapıldı. Tarayıcı testlerinde Chromium kullanıldı, çok oyunculu testlerde oyunun kendi sunucusu çalıştırıldı.

## Sunucu

| Test | Sonuç |
|---|---|
| Birim | 9/9 |
| Düzeltilen hatalar | 9/9 |
| Rastgele bozuk veri | 3 × 10/10, ayrıca 82 maçta 0 hata |
| Arka arkaya 62 maç | 12/12 |
| Eşleştirme sırası | 5/5 |
| Günlük yedek | 13/13 |
| Kurulum ve geri dönüş (benzetim) | 27/27 ve 25/25 |
| Ajans | 94/94 |
| Ajans puanı | 13/13 |
| Rütbe | 61/61 |
| Lobi | 29/29 |
| Yumruk ve sandık | 19/20 |

Yumruk testinde kalan tek madde (sandık deseni önceliği) önceki sürümde de kalıyordu.

## Oyun

| Test | Sonuç |
|---|---|
| Bütün düğmelere basma (667×375, 844×390, 1280×720) | 1.336 basış, 0 sayfa hatası, ölü düğme yok |
| Maç ekranı | 844: 39/39, 667: 38/38 |
| Bilgisayar tuşları ve ayarları | 35/35 |
| Çentikli ekran | 12/12 |
| Ekran hızı (60–144 Hz) | 52/52 |
| Dürbün | 64/64 |
| Jiroskop yönleri | 96/96 (benzetim) |
| Ajans ekranı | 32/32 |
| Bomba (dokunuşla) | 12/12 |
| Bomba, sis ve eğilme, iki oyuncu | 17/17 |
| Hareketler, iki oyuncu | 14/14 |
| Hareket çarkı | 10/10 (iki telefon boyunda) |
| Eller silahta | 528 durum, en çok 9,8 mm |
| Güncelleme ve kaynak paketi | 64/64 ve 24/24 |
| Windows kabuğu (Linux'ta) | 22/22, eski kabukla 7/7 |
| Arena 8'e 8 | 17/17 |
| Beş parmak | 16/16 (yeni Hareketler düğmesi bu testin dışında) |
| Ses aktarma / LiveKit | 20/20 ve 24/24 |
| İki oyuncu, maçın tamamı | 23/23 |
| Araca binme görüntüsü | 3/3 |
| 10 maç bellek | 9/10 (geometri artışı, bkz. PERFORMANCE_REPORT.md) |
| Grafik düzeyleri | 32/32 |

Bu testlerin bir kısmı son hareket ve bomba değişikliklerinden önce koştu. Değişiklikten sonra maç ekranı (844), iki oyuncu, araca binme, bomba, çark ve sunucu testleri yeniden geçti.

## Denenmeyenler

- Gerçek iPhone, Android telefon ve Windows bilgisayar.
- Gerçek telefonda mikrofon, titreşim, jiroskop ve ısınma.
- 60 dakikalık kesintisiz oyun.
- Gerçek sistemde LiveKit kurulumu ve Docker derlemesi.
- Unity Editor: kod yalnızca derlendi.

## İmzalama

- APK sabit anahtarla imzalı; eski sürümün üstüne kurulur.
- iOS sertifikası olmadığı için IPA imzasız.
- Windows sertifikası olmadığı için EXE imzasız; Windows uyarı gösterebilir.

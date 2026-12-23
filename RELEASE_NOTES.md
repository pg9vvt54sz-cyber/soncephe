# SON CEPHE 36.0-1 – Yenilikler

## Lobi
- Profil sol üstte, arkadaş listesi onun altında dikey ve küçük. SON CEPHE yazısı kaldırıldı.
- BAŞLAT sol altta, üstünde harita; TEKLİ / 2'Lİ / 4'LÜ haritanın üstünden seçilir. Eski mod butonu kaldırıldı.
- Sağ altta sırayla SIRALAMA, AJANS, KARAKTER, ENVANTER, AYARLAR.
- Mikrofon ve hoparlör yalnız takımdayken görünür. Genel sohbet satırı yanlarında, Hareket butonu sağ köşede.

## Sıralama
- Yeni Genel sıralama: oyuncu adı, rütbesi ve puanı. Herkes en yüksek puanlı moduyla bir kez listelenir.

## Koşma
- Silahla koşarken silah iki elle göğüs önünde, namlu sola bakar.
- Silahla normal koşu yavaşladı (saniyede 4,2 metre). KOŞ butonu hızlı koşturur (6,4), yeniden basınca normale döner.

## Akıcılık
- Gündüz sönük lambalar ve uzak ışıklar ekran kartını artık yormuyor; telefonda gölge kenarı daha az işlemle çiziliyor.
- HDR ya da Ultra HD seçili telefonlarda grafik bir kez Otomatik'e alınır; Ayarlar'dan yeniden seçilebilir.
- Otomatik düzey iPhone X–11 sınıfında Dengeli başlar, rahatsa HD'ye çıkar; ağır kasmada iki kademe birden iner.
- Elle seçilen grafik telefona ağır gelirse maçtan sonra Otomatik önerilir.
- Oyun, maçtaki gerçek kare hızını kendi sunucusuna bildirir (ad, kimlik ve konum gönderilmez).

Hatalar: BUG_FIX_REPORT.md. Ölçümler: PERFORMANCE_REPORT.md. Testler: TEST_REPORT.md.

---

# SON CEPHE 35.0-1 – Yenilikler

## Grafik
- Altı düzey: Ultra Akıcı, Akıcı, Dengeli, HD, HDR, Ultra HD. Ayrıca Otomatik.
- HDR ve Ultra HD'de daha zengin ışık ve renk.
- FPS seçenekleri: 30, 45, 60, 90, 120. 90 ve 120, ekran destekliyorsa açılır.

## Akıcılık
- Kalabalıkta oyunun kare başına işi azaldı (şehirde ortalama %15, en yavaş karelerde %25).
- Zayıf internette karşı oyuncular daha az donuyor ve sıçramıyor.

## Sunucu
- Aynı makinede 12 yerine en çok 56 maç. 1.000 oyuncu rahat, 2.000 oyuncu sınırda denendi.
- Sunucu dolmaya başlayınca maç öncesi bekleme 40 saniyeden en çok 80 saniyeye uzar, maçlar daha dolu başlar.
- Aşırı yükte yeni oyuncular sıraya alınır, süren maçlar bozulmaz.
- İstenirse ikinci bir maç sunucusu eklenebilir (BENIOKU.md).

Hatalar: BUG_FIX_REPORT.md. Ölçümler: PERFORMANCE_REPORT.md. Testler: TEST_REPORT.md.

---

# SON CEPHE 34.0-1 – Yenilikler

## Hareketler
- Silahsız ve silahlı koşu, gönderilen iki videodaki duruş ve akışa göre yenilendi. Koşu, yürüme ve merdivende ayaklar yere basıyor.
- Sağa ve sola belden eğilme.
- Zıplama, iniş, yerinde dönüş, araca binme ve inme, yüzme, içecek içme.
- Hareket çarkı: selam, el sallama, zafer, danslar, perende. Lobide ve maçta herkes görür.

## Bomba
- Bombaya bas: eline alırsın. Ateşi basılı tut: kırmızı çizgi ve düşeceği yer çıkar. Bırak: atılır. Çarpı: vazgeçersin.

## Ajans
- Ajans kurma, katılma, yönetme ve ajans puanı.

## Uygulama
- Bütün paketler APK, IPA ve EXE'nin içinde.
- Windows'ta kenarlıksız pencere ve VSync seçenekleri.
- 120 ve 144 Hz ekranlar doğru tanınıyor.

## Sunucu
- Her gece yedek, 7 gün saklanır. Tek komutla önceki sürüme dönüş: `sudo bash kurulum.sh --geri`
- Güncellemede süren maçların bitmesi en çok 10 dakika beklenir.

Hatalar: BUG_FIX_REPORT.md. Testler: TEST_REPORT.md.

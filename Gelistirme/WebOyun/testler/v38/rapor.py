def E(p,a,b):
    s=open(p).read(); assert a in s,(p,a); open(p,'w').write(s.replace(a,b,1))
n=open('RELEASE_NOTES.md').read()
open('RELEASE_NOTES.md','w').write("""# SON CEPHE 37.0-1 – Yenilikler

**Uygulama ve sunucu birlikte güncellenmeli:** ganimet, silah kuralları ve şans sandığı iki tarafta da değişti.

## Silah ve çanta
- Her silahta açık kırmızı nokta nişangâh takılı gelir. 8x yalnız keskin nişancıya, 3x/4x/6x yalnız taarruz tüfeklerine takılır.
- Dürbün butonu küçük bir liste açar; her dürbünün kaç x olduğu yazar.
- Çantada ürün sağa sürüklenince yere atılır, silaha sürüklenince takılır. Silahın eksik parçası kendiliğinden takılır, fazlası alınmaz.
- Otomatik toplama sınırı: ilk yardım 3, enerji içeceği 3, bomba 2, sis 2, mermi 30 + 120.

## Maç
- Gece modu, gece gözlüğü ve fener kalktı; bütün haritalar hep gündüz.
- HIZ (basınca açık kalır) ve KOŞ (kendi kendine koşar) iki ayrı buton.
- Araçta 1. ve 3. şahıs kamerası yükseldi, yol görünür.
- Şehir büyük haritası kare açılır. Şehrin kuzey–güney ölçüsü kareye sığsın diye kısaltılmış görünür.
- 500 metreden uzaktaki yapı ve araçlar çizilmez.
- Sol üstteki takım listesinde can çubuğu; bayılan arkadaş için bir kez İLK YARDIM uyarısı.
- Maçtan ayrılırken onay sorulur. Kum Kale rütbe puanı vermez.

## Lobi
- Genel sohbet SIRALAMA'nın solunda. Tekli / 2'li / 4'lü yalnız harita sayfasında.
- Otomatik takım anahtarı: kapalıyken 2'li ve 4'lü maça yanına kimse eklenmeden girilir.
- Arkadaş listesi soldan tam boy açılır, hiçbir şeyi itmez. İsim menüsünde Ayrıl.
- Karakterlerin üstünde Çevrim içi / Çevrim dışı; konuşanın adının yanında mikrofon simgesi.
- Şans sandığı: 60 UC tek, 500 UC on çevirme; olasılıklar sayfada yazar. UC yalnız oynayarak kazanılır, parayla satılmaz. Seviye ve rütbe şartı kalktı; daha önce açılmış eşyalar korunur.

## Bağlantı
- MS ölçümü ve ağ trafiği oyunun çiziminden ayrıldı; ağır karede paketler beklemez.

Hatalar: BUG_FIX_REPORT.md. Ölçümler: PERFORMANCE_REPORT.md. Testler: TEST_REPORT.md.

---

"""+n)
E('BUG_FIX_REPORT.md','## Sürüm 36\n',"""## Sürüm 37

| Hata | Düzeltme |
|---|---|
| Ağ, oyunla aynı iş parçacığındaydı; ağır karede paketler bekliyor, MS olduğundan yüksek görünüyordu | Bağlantı ayrı iş parçacığında (`web/ws-isci.js`) |
| Takım listesindeki can çubuğu kutunun dışında kalıp görünmüyordu | Satır düzeni düzeltildi |
| Araç kamerası alçaktı, araba yolu kapatıyordu | Yükseltildi; sürücü gözü cama yaklaştırıldı (`arac.js`) |
| Çantadan çapraz sürükleme algılanmıyordu, atılan eşya hemen geri toplanıyordu | Algılama genişletildi, elle atılan 30 saniye toplanmaz |
| Başkasının üstündeki kıyafetin sahibine ait olduğu sunucuda denetlenmiyordu | Denetleniyor |

## Sürüm 36
""")
E('PERFORMANCE_REPORT.md','(sürüm 36)','(sürüm 37)')
E('PERFORMANCE_REPORT.md','## Sürüm 36: ekran kartı yükü',"""## Sürüm 37: ağ gecikmesi ve 500 metre sınırı

Ana iş parçacığı bilerek meşgul edilerek ölçülen MS (aynı bilgisayarda çalışan sunucu, gerçek uzaklık yok): eski yöntem 91,5 ms, yeni yöntem 0,9 ms. Telefon ile sunucu arasındaki gerçek hat süresi değişmez.

| Harita, 20 bakışın ortalaması | Çizim çağrısı, önce → sonra | Üçgen, önce → sonra |
|---|---|---|
| Yıkık Şehir | 227 → 223 | 430.455 → 414.372 |
| Yeşil Vadi | 156 → 142 | 360.692 → 336.992 |

Kazanç küçük: yerde görüş zaten 503 ve 585 metreydi. Asıl fark uçakta ve paraşütte beklenir, orada ölçülmedi.

## Sürüm 36: ekran kartı yükü""")
E('TEST_REPORT.md','## Sürüm 36\n',"""## Sürüm 37

| Test | Sonuç |
|---|---|
| Sunucu: birim, hatalar, sıra, bozuk veri | 9/9, 9/9, 5/5, 10/10 |
| Ajans | 94/94 |
| Şans sandığı: birim (200 bin çekiliş dahil), tarayıcı, Kum Kale, ekran boyları | 256/256, 20/20, 13/13, 27/27 |
| Lobi: yerleşim, iki kişi, eşleştirme, maça geçiş, kopma | 15/15, 35/35, 12/12, 5/5, 5/5 |
| Nişangâh 8 silahta; çanta ve otomatik toplama | 8/8, 14/14 |
| Gündüz, HIZ/KOŞ, kare harita, ayrılma onayı | 15/15 |
| HIZ ve KOŞ, gerçek dokunma olayları | 7/7 |
| Yetkili hesap kartı | 13/13 |
| İki oyuncu: hareketler; can çubuğu ve ilk yardım; bomba | 15/15, @IKI37@, 17/17 |
| Maç ekranı (844 ve 667) | @HUD844@, 39/39 |
| Arena, bilgisayar, çentik | @ARENA@, @PC@, 12/12 |
| Bütün düğmelere basma (667×375) | @TARA@ |

Gerçek telefonda deneme yapılmadı. Mikrofon simgesi gerçek sesle değil, taklit edilen "konuşuyor" bilgisiyle denendi. Büyük maçta kazanılan UC yalnız birim testinde denendi.

## Sürüm 36
""")
open('DEVELOPMENT_PROGRESS.md','a').write("""
## v37 – Nişangâh, çanta, hep gündüz, araç kamerası, şans sandığı, lobi (2026-12-23)

Gerçek telefonda DENENMEDİ.

- **Nişangâh ve dürbün** (`durbun.js`, `durbunray.js`, `durbuncanta.js`, `otoal.js`, `mj/Durbunler.json`): yeni model Tripo ile bir kez üretildi (kredi defterinde).
- **Çanta** (`canta.js`, `ganimet.js`): sürükleyip atma/takma, otomatik toplama sınırları.
- **Maç** (`gece.js`, `game.js`, `harita.js`, `bolgeciz.js`, `sehir.js`, `arac.js`, `gosterge.js`): hep gündüz, HIZ + KOŞ, kare harita, 500 m, kamera, can çubuğu, ayrılma onayı.
- **Lobi** (`stil37.css`, `lobiad.js`, `sosyal.js`; `sunucu/server.js`, `sunucu/sosyal.js`): otomatik takım, tam boy arkadaş listesi, Ayrıl, çevrim içi/dışı, mikrofon simgesi.
- **Şans sandığı** (`sans.js`, `stil38sans.css`, `sunucu/sans.js`): çekiliş ve bakiye yalnız sunucuda; seviye/rütbe kilitleri kalktı, eski açılmış eşyalar bir kez hesaba yazıldı.
- **Ağ** (`vps/ws-isci.js`, `vps/net-vps.js`): bağlantı ayrı iş parçacığında.
- **Yetkili hesap** (`gorme.js`, `sunucu/mac.js`): ayar kartı.
""")

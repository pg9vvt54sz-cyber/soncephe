# Ali: hareket, mekanik ve yönetim paneli (iç adı 110)

## Paketlerin incelenmesi

Beş paket yalnız okunarak incelendi, kodları çalıştırılmadı.

| Paket | Lisans | Kullanılan | Kullanılmayan ve nedeni |
|---|---|---|---|
| ecctrl | MIT | `AnimationLibrary.glb` (Quaternius, CC0) kayıtları | Fizik motoru: oyunun kendi çarpışma ve sunucu denetimiyle uyuşmaz |
| fpp-tpp-shooter-starter | Kod MIT, kayıtlar Mixamo | Silahlı yürüme, koşma, eğilme ve zıplama kayıtları (Ali'nin iskeletine çevrilmiş) | `RP_MAP_1.glb`: kaynağı belli değil |
| three-player-controller | Kod MIT | Yok | `josh`, `swat`, `maw`, `zombie` kayıtlarının kaynağı yazılmamış |
| bot-royale | Lisans dosyası yok | Yok | `hero.glb` Fortnite karakteri; lisans yok |
| emberfall | MIT | Yok | Hareket kaydı içermiyor |

Mixamo kayıtlarının ham dosyaları depoda yoktur, yalnız oyunun biçimine çevrilmiş veri vardır.

## Puanlar

Yalnız ölçülen bölüm puanlandı. **PUBG benzerliği (30): ölçülmedi**, karşılaştıracak ölçülü bir PUBG kaydı yok. **Mobil performans (20): ölçülmedi**, gerçek telefon gerekir. Bu yüzden 100 üzerinden toplam verilmedi.

Akıcılık (25) = ayak kayması (kare başına cm, 1,5'te sıfır), gövdenin yana salınımı (derece, 5'te sıfır) ve kalçanın inip kalkmasının (cm, 8'de sıfır) eşit ağırlıklı ortalaması. Sekiz yönün ortalamasıdır, oyunun içinde sabit adımlı saatle ölçüldü. Eşikler bu projede seçildi. Parantez: kayma / salınım / inip kalkma.

| Hareket | Önceki kayıt | Yeni (Mixamo) | Quaternius | Varsayılan |
|---|---|---|---|---|
| Silahlı yürüme | 23,9 (0,06 / 0,32 / 0,24) | 23,0 (0,12 / 0,59 / 0,29) | 23,8 (0,03 / 0,38 / 0,41) | **önceki** |
| Silahlı koşma | 23,9 (0,02 / 0,48 / 0,15) | 23,4 (0,05 / 0,69 / 0,14) | 21,6 (0,14 / 0,75 / 1,34) | **önceki** |
| Silahlı depar | 20,0 (0,23 / 1,66 / 0,96) | yok | 17,7 (0,49 / 0,82 / 3,04) | **önceki** |
| Silahsız yürüme | 18,3 (0,06 / 2,14 / 2,72) | yok | 19,0 (0,02 / 2,04 / 2,37) | **önceki** |
| Silahsız koşma | 17,9 (0,09 / 2,2 / 2,8) | yok | 15,1 (0,12 / 1,52 / 6,42) | **önceki** |
| Silahsız depar | 18,1 (0,25 / 2,02 / 2,03) | yok | 16,4 (0,45 / 1,18 / 4,0) | **önceki** |
| Silahlı eğilerek, tam hız | 23,6 (0,08 / 0,55 / 0) | 22,6 (0,2 / 0,78 / 0) | yok | **yeni** |
| Silahlı eğilerek, yavaş | 16,4 (1,19 / 1,17 / 0) | 21,3 (0,44 / 0,78 / 0) | yok | **yeni** |
| Silahsız eğilerek, yavaş | 15,3 (1,39 / 1,18 / 0) | 21,1 (0,47 / 0,8 / 0) | yok | **yeni** |

Zıplamada ölçüt, bir kemiğin tek karede en çok kaç derece döndüğüdür (az olan iyi):

| Zıplama | Önceki | Yeni | Varsayılan |
|---|---|---|---|
| Silahlı, yerinde / koşarak | 20° / 46° | 11° / 34° | **yeni** |
| Silahsız, yerinde / koşarak | 27° / 43° | 16° / 52° | **önceki** |

Altyapı uyumu (15) ve çok oyunculu uyumu (10) için puan yerine geçti/kaldı testleri vardır: `testler/yayin-testleri.sh`.

Önceki kayıtların hepsi oyunda durur. Panelden her hareket için set seçilebilir.

## Paketlerde bulunmayan hareketler

Yatarak bekleme ve sürünme, ayakta ↔ yatma geçişi, engelden atlama, pencere, 1 m tırmanma, eğilerek geri gitme, yana depar, silah değiştirme. Bunlarda Ali'nin önceki hareketleri çalışır.

## Merkezi ayar sistemi

- `sema110.js`: bütün ayarların adı, sınırı ve fabrika değeri. Sunucudaki kopyası `sunucu/sema110.mjs`.
- `ayar110.js`: oyunun okuduğu tek değer nesnesi.
- `sunucu/mekanik.js`: kalıcı kayıt (`sunucu/veri/mekanik.json`), geçmiş, profiller, yedekler. Güncelleme bu dosyaya dokunmaz. Şemadan kalkan değer silinmez, `eski` altında saklanır.
- Panel yalnız sunucunun hem yönetici hem Ali karakterinin sahibi olarak tanıdığı hesapta, eğitim alanında açılır. Ada bakılmaz.
- Taslak yalnız o cihazda ve eğitim alanında geçerlidir. "Onayla ve yayınla" herkese aynı kuralları gönderir.

## Yayın

`sudo bash yayinla.sh "ne değişti"` testleri koşar, sürümü artırır, GitHub'a gönderir, canlıya geçer ve doğrular. Test düşerse yayınlamaz, doğrulama düşerse önceki sürüme döner.

## Gerçek telefonda denenmesi gerekenler

Kare hızı ve ısınma, joystick hissi, nişan ve bakış hassasiyeti, panelin parmakla kullanımı, iPhone çentik payı, uygulama içi güncelleme ekranı.

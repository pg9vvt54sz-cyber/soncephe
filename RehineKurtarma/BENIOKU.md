# Rehine Kurtarma

SON CEPHE'den ayrı, yalnız Android ve iPhone için birinci şahıs askerî rehine kurtarma oyunu. Unity 6000.3.31f1 + URP. Web sürümü yoktur.

## Oyun
- 1-5 kişilik tim, 60 terörist (9 muhafız, 4 sokak devriyesi, 12 çatı, 18 pencere, 17 bina içi nöbetçi), 3 rehine, 20 dakika.
- Maç gece başlar, gece görüşü kendiliğinden açılır; 10. dakikada gün ağarır ve gözlük kapanır.
- Helikopter timi rastgele bir yere halatla indirir; oyuncu bir şey yapmaz.
- Kamera her zaman birinci şahıstır. Şarjör iki silahta da 30; mermi sınırsız, şarjörü oyuncu doldurur.
- El bombası, sis bombası, molotof, bıçak, ilk yardım, dürbün, zırhlı araç.
- Arkadaşlar: 7 haneli kod, istek, davet. Davet edilince gizli oda kendiliğinden kurulur.
- Sesli sohbet: lobi, oda ve maç; kendi sunucundaki LiveKit.
- "Tek başına oyna" internetsiz çalışır.

## Klasörler
| Yer | İçerik |
|---|---|
| `Assets/Rehine/Cekirdek` | Kurallar, hareket, yapay zekâ, ağ iletileri. Telefon ve sunucu aynı dosyaları kullanır |
| `Assets/Rehine/Oyun` | Görüntü, arayüz, kontrol, ses |
| `Assets/Rehine/Resources` | Modeller, dokular, sesler, simgeler, gölgelendiriciler |
| `Sunucu` | .NET 8 oyun sunucusu (TCP 7777), `kur.sh` |
| `Araclar/Blender` | Şehri, evleri, modelleri ve simgeleri üreten Blender betikleri (`REHINE_DEPO`, `REHINE_IS` klasörleri ortamdan) |
| `Araclar/Onizleme` | Botlu maçtan ekran görüntüsü. Unity değildir, gölgelendiriciler elle GLSL'e aktarılmıştır |
| `Araclar/Derleme` | C#, gölgelendirici ve meta denetimi; iPhone aktarımı |

## Sunucu
```
curl -fsSL https://raw.githubusercontent.com/pg9vvt54sz-cyber/soncephe/claude/gifted-keller-gatrln/RehineKurtarma/Sunucu/kur.sh | sudo bash
```
Aynı komut günceller: önce hesapları yedekler, yeni sürüm açılmazsa eskisine döner. SON CEPHE'ye, veritabanına, Caddy'ye, LiveKit'e ve SSH'ye dokunmaz.
- LiveKit anahtarı `/etc/soncephe/livekit.env` dosyasından okunur, telefona gitmez. Oda jetonu 120 saniye geçerlidir; oyuncu yalnız bulunduğu odaya girebilir.
- Hesaplar `/var/lib/rehine/hesaplar.json`: arkadaş kodu, takma ad, arkadaşlar. Telefonun gizli anahtarının yalnız özeti durur. Uygulama silinirse hesap ve arkadaş listesi geri gelmez.
- Bilinen sınır: oyun bağlantısı (TCP 7777) şifreli değildir. Takma ad, yazılı sohbet ve hesap anahtarı ağda açık gider. Ses, LiveKit üzerinden şifrelidir.

## Denetimler
`dotnet run --project Sunucu -- dene 5` botlu maç, `-- agdene 5 20` gerçek TCP üzerinden telefon taklidi, `python3 Araclar/Derleme/meta_uret.py --denetle`.
Paket alma: `DERLEME.md`. Kaynaklar ve lisanslar: `LISANSLAR.md`.

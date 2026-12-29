# Unity test sunucusu

**Durum: hazır, yayına ALINMADI.** VPS'te hiçbir komut çalıştırılmadı. Kurulumu kullanıcı başlatır.

Unity istemcisini telefonda çevrim içi denemek için, canlı oyunla aynı VPS'te ondan ayrı çalışan sunucu. Kod `unity-migration` dalındaki `sunucu/` klasörüdür.

| | Canlı oyun | Eski web test sürümü (`test_surumu.sh`) | Unity test sunucusu |
|---|---|---|---|
| Klasör | `/opt/soncephe` | `/opt/soncephe_test` | `/opt/soncephe_unity_test` |
| Kullanıcı, hizmet | `soncephe` | `soncephe`, `soncephe-test` | `soncephe-unity`, `soncephe-unity-test` |
| İç kapı / dış kapı | 8080 / 443 | 8090 / 8443 | **8092 / 8444** |
| Veri | `sunucu/veri` | kendi `veri` klasörü | kendi `veri` klasörü, boş başlar |

Oyunun veritabanı ayrı bir program değil, veri klasöründeki dosyalardır; ayrı klasör ayrı veritabanı demektir. Canlı hesaplar kopyalanmaz, test için yeni hesap açılır.

## Canlı oyunu koruyan önlemler
- Test hizmeti canlı klasörü ve hesapları göremez (`InaccessiblePaths`), yalnız kendi verisine yazar.
- İşlemci en çok bir çekirdeğin %80'i, bellek en çok 1200 MB, en düşük öncelik. Aynı anda en çok 2 maç işlemi.
- Canlı oyun sağlık yanıtı vermiyorsa kurulum başlamaz. Kurulumdan sonra yanıt kesilirse test sunucusu durdurulur.
- `kur` adımı Caddy'ye ve güvenlik duvarına dokunmaz. Canlıyla ortak tek parça Caddy'dir ve yalnız `adres-ac` adımında, ayrı dosyayla, önce doğrulanıp sonra yenilenir. Yenileme canlı oyuncuları düşürebilecekse (Caddy 2.7'den eski ya da `stream_close_delay` yok) adım reddedilir.

## Komutlar (VPS'te, `unity-migration` indirilmiş ayrı bir klasörde)
```
bash Unity/TestSunucusu/test_sunucusu.sh                              # yalnız denetler, değiştirmez
sudo bash Unity/TestSunucusu/test_sunucusu.sh kur                     # kurar; dışarıya kapalı
sudo AD=<alan adı> bash Unity/TestSunucusu/test_sunucusu.sh adres-ac  # telefondan erişim
bash Unity/TestSunucusu/test_sunucusu.sh durum
sudo bash Unity/TestSunucusu/test_sunucusu.sh durdur | adres-kapat | sifirla | kaldir
```
Adres açılınca Unity'nin geliştirme adresi `wss://<alan adı>:8444/ws` olur. Sağlayıcının ayrıca kendi güvenlik duvarı varsa 8444/tcp orada da açılmalıdır.

LiveKit anahtarı verilmez; takım sesi sunucu aktarmasıyla çalışır.

## Sınama
`sudo bash Unity/TestSunucusu/sinama/sina.sh`: sahte canlı oyun, sahte systemctl ve Caddy ile 20 durum. 29.12.2026: 20/20 geçti. `systemd-analyze verify` hizmet dosyasında sorun bulmadı.
Aynı ortam değişkenleriyle açılan gerçek sunucuda (web klasörü yalnız bu bilgi sayfası) iki Unity istemcisi hesap, takım, sohbet ve Ambar maçını oynadı: 112/112 denetim. Ana işlem yaklaşık 190 MB bellek kullandı.
Denenmeyen: gerçek VPS, gerçek systemd sınırları, gerçek Caddy ve sertifika.

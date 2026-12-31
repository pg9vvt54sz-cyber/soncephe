# Oyun içi içerik güncellemesi

Varsayılan: **kapalı**. `SC_ICERIK_ADRES` boşken bütün içerik uygulamanın içindedir, sunucu gerekmez, oyun eksiksiz çalışır.

31.12.2026: `sc-ios-xcode` ve `sc-android-apk` hedeflerinde `SC_ICERIK_ADRES=https://agsohbet.app/unity-icerik/` ve `SC_ICERIK_HEPSI=1` verildi: uygulama tamdır, açılışta bu klasöre bakar. Yeni kuruluştaki `son-cephe-ios` ve `sc-android-apk` da aynı ayardadır. Sunucudaki yeri `/opt/soncephe/web/unity-icerik` (kurulum.sh açar, güncelleme ve geri dönüş silmez; Caddy doğrudan verir). İlk içerik konana kadar boştur, inen bir şey olmaz. Yalnız değişen paketlerin konması yeter. Telefonda denenmedi.

## Ne nereden güncellenir
| Değişiklik | Yol |
|---|---|
| Harita, kostüm, silah kaplaması, model, doku, klip, ses, `Art/Web/Veri` tabloları, malzeme | Oyun içi: paketleri üret, sunucuya koy |
| C# kodu, yeni bileşen/alan isteyen prefab, yeni shader özelliği, sahneler (Lobi, test), arayüz kodu | Mağaza güncellemesi |
| Unity sürümü ya da paket sürümü | Mağaza güncellemesi (eski uygulamalar yeni içeriği indirmez) |
| `PaketListesi.Kabuk` artırılan her içerik | Mağaza güncellemesi: yeni kod isteyen içerik yayımlanırken **elle bir artırılır** |

Apple ve Google, içerik dosyası indirmeye izin verir; çalıştırılabilir kod indirilmez.

## Ortam değişkenleri (Unity Build Automation → Environment variables)
| Ad | Anlam |
|---|---|
| `SC_ICERIK_ADRES` | Yayım klasörü, `https://…`. Boş: güncelleme kapalı |
| `SC_ICERIK_HEPSI=1` | Adres olsa da her şey uygulamanın içinde. Paketleri APK/IPA içinden çıkarmanın yolu |
| `SC_ICERIK_AD` | Sürümün görünen adı (yoksa uygulama sürümü) |

Paketler oyuncu derlemesinin içinde kendiliğinden üretilir; UBA'daki ayrı "Addressables" seçeneği açılmaz, ücretli CCD kullanılmaz.

## Yayımlama
1. Yeni içerikle derle. `Derleme/Icerik/<Platform>` klasörü ya da (UBA'da) `SC_ICERIK_HEPSI=1` ile çıkan APK/IPA kullanılır.
2. `node Unity/Tools/Aktarim/icerik_paketle.mjs <klasör|apk|ipa> cikis --adres https://…` doğrular ve `cikis/` klasörünü hazırlar. **Yükleme yapmaz.**
3. Sunucuya kullanıcı onayıyla elle konur: önce `dosya/`, en son `paket_listesi.json`. nginx satırları `cikis/OKU.txt` içindedir.

Android ve iOS paketleri ayrıdır; ikisi de aynı kökün altında durur (`Android/`, `iOS/`).
Content update: `SCIcerikKurulumu.GuncellemePaketle`, önceki yayının `addressables_content_state.bin` dosyasını (`SC_ICERIK_DURUM`) kullanır. Dosya yoksa düz üretim de olur: paket adı içeriğe bağlıdır, telefon yine yalnız değişeni indirir.

## Telefonda
- Açılışta liste sorulur (en çok 6 sn). 20 MB'a kadar kendiliğinden, fazlası sorularak iner. Yüzde, boyut, hız, kalan süre; Duraklat, Sürdür, Sonra.
- Yarım kalan dosya kaldığı bayttan sürer. Her dosyanın SHA-256 özeti denetlenir; bozuksa bir kez yeniden iner.
- Yeni sürüm ancak bütün dosyaları inince açılır. İki açılışta hazır olmazsa son çalışana dönülür, o sürüm bir daha önerilmez.
- İnen dosyalar `persistentDataPath/icerik`; kullanılmayan silinir, haftada bir özetler baştan denetlenir.

## Hangi içerik nerede
Tek tablo: `Editor/WebIcerik/IcerikTablosu.cs`. Çanakkale, ada ve araçlar "Uzak"tır (adres verilince uygulamaya girmez, lobiden indirilir), gerisi uygulamayla gelir.

## Sınanan ve sınanmayan
- Sınandı (Unity'siz, gerçek yerel HTTP sunucusu): `Tools/Derleme/mantik/GuncellemeTesti.cs`, `PaketPlaniTesti.cs`, `icerik_paketle_testi.mjs`.
- **Sınanmadı:** Addressables paketlerinin Unity'de üretilmesi, telefonda indirme, inen kataloğun açılması. İlk adresli derlemede bakılır.

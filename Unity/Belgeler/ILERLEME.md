# Unity 6 geçişi: ilerleme

Kesilen iş buradan sürer. Tam özellik listesi: `GECIS_LISTESI.md`. Aktarım araçları: `Unity/Tools/Aktarim/BENIOKU.md`.
Durum sözcükleri: **Tamam** = yazıldı ve bu ortamda yapılabilen bütün denetimlerden geçti; Unity'de ya da telefonda çalıştığı anlamına GELMEZ.

Kaynak web sürümü: 150.0-1 (`d289c1c`). Son güncelleme: 29.12.2026.

## Tamam
| İş | Denetim |
|---|---|
| Aktarım temeli: web oyununu tarayıcıda açıp içeriği oyunun kendi kodundan döken araçlar (`Unity/Tools/Aktarim`) | 6 örnek model döküldü, görüntüsü doğru |
| `.glb` içe aktarıcı, malzeme, Humanoid iskelet ve klip çevirici (`Scripts/Editor/SCWeb*.cs`) | C# derlemesi 36/36 temiz; okuyucu 6 gerçek dosyada koşuldu, 0 hata. İçe aktarmanın kendisi Unity'de denenmedi |
| Gölgelendirici denetimi ve Unity'siz C# mantık testi (`Tools/Derleme/golge_denetimi.py`, `mantik_calistir.py`) | SC_WebLit 36 türev, 0 hata |
| Oyun içi güncelleme: içerik grupları, uzak katalog, kaldığı yerden devam eden indirici, bütünlük denetimi, geri dönüş (`Web/Guncelleme`, `GUNCELLEME.md`) | Gerçek yerel HTTP sunucusuyla 61 denetim, paket planı 36, yayım klasörü 8: 0 hata. Paket üretimi ve telefonda indirme denenmedi |
| Performans altyapısı: 5 grafik düzeyi, renk stilleri, kare bütçesi, havuzlar, ses havuzu, ısınma ve ölçüm kaydı (`Web/Performans`, `PERFORMANS_UNITY.md` 10. bölüm) | Web kodundan üretilen değerlerle 324 denetim, 0 hata. Cihazda FPS, ısı ve bellek ölçülmedi |

## Devam eden (1. dalga)
| Kol | Kapsam |
|---|---|
| karakter | 7 karakter, kıyafetler, Buz Perisi, etek kumaşı, eldiven, çanta, paraşüt görünümü, köpek |
| silah | Silahlar, eklentiler, dürbünler, desenler, bıçak, bomba, araç modelleri, eşyalar, sesler, denge tabloları |
| harita | Ambar, Kum Kale, Eğitim, Çanakkale, Karayel Adası; sunucuyla aynı çarpışma |
| hareket | Animasyonlar, Animator, hareket motoru, IK, kamera, dokunmatik, jiroskop |
| ag | Sunucu istemcisi: hesap, takım, eşleşme, maç, sosyal, RP, ses odası |

## Sıradaki (2. dalga, 1. dalga birleşince)
1. Çatışma mekaniği: ateş, tepme, mermi, bomba, sis, füze, eşya, sandık, efektler
2. Araç sürüşü, uçak, atlayış, paraşüt, tank, havan, obüs
3. Ekranlar: giriş, lobi, envanter, RP, rütbe, sans, arkadaş, klan, ayarlar, maç içi göstergeler
4. Birleştirme: giriş → lobi → eşleşme → maç → sonuç

## Test bekleyen
- Unity Editor içe aktarması, `SCDenetim`, sahne üretimi, IL2CPP, paket: yalnız Unity Cloud'da görülebilir.
- Telefonda görüntü, dokunma, FPS, ısınma: çalışan bir paket gerekir.

## Engellenen
| İş | Neden | Gereken |
|---|---|---|
| Unity Cloud derleme sonucu | Bu ortamdan günlük okunamıyor. #4 proje kurulumunda durdu, nedeni düzeltildi (`GECIS_DURUMU.md`); #5 bekleniyor | Kullanıcı sonucu ya da günlüğü iletir |
| iPhone paketi | İmza dosyaları yok | Apple Developer üyeliği |
| Uzak içerik dağıtımı | Canlı VPS'e yükleme yapılmayacak | Kullanıcı kararı |

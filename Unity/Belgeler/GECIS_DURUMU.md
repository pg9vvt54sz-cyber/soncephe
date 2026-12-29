# Unity 6 geçişi: durum

Dal: `unity-migration`. Temel: `claude/oyun` 149.0-2 (`cf88e3b`). `web/`, `sunucu/`, `uygulama/` ve mevcut iş akışları değişmedi.

**Tamamlanmış bir Unity derlemesi henüz yok.** Aşağıda "geçti" yazan her şey yalnız C# derleme denetimidir; sahne, görüntü, IL2CPP ve telefon denenmedi.

| Konu | Durum |
|---|---|
| Sürüm | 6000.3.31f1 (6.3 LTS), changeset 52445af23368 |
| Paketler | URP 17.3.0, Input System 1.20.2, AI Navigation 2.0.17, Animation Rigging 1.4.1, Test Framework 1.6.0: bu Editor'ün kendi listesiyle aynı |
| C# | 183 dosya; Editor, Android ve iOS tanımlarıyla 0 hata |
| ProjectSettings | Unity'nin bu sürümle gelen URP şablonundan; katmanlar, 6 kalite düzeyi, iOS 15+, Android 8+, ARM64, IL2CPP |
| .meta | 38 mevcut GUID korundu, eksikler üretildi (`Tools/Derleme/meta_uret.py`) |
| Paket kimliği | `com.soncephe.unity`. Yayındaki uygulama `com.soncephe.oyun`; aynı olsaydı telefonda onun üstüne kurulurdu |

## Bulutta kurulum sırasında üretilenler
Sahneler, prefablar, malzemeler ve Animator'lar `SCSetup.RunAll` ile üretilir, `SCBulut.Denetle` ile denetlenir. Eksik varsa derleme durur.
İlk derlemede yalnız Lobi ve Sahne_KarakterTest vardır. Harita aktarımı ilk başarılı derlemeden sonra başlar (önce Ambar).

## Derleme: Unity Build Automation
Kullanıcı 29.12.2026'da kurdu: proje Son Cephe, dal `unity-migration`, proje klasörü `Unity`, sürüm 6000.3.31f1, Android, Windows Micro, paket kimliği `com.soncephe.unity`, Auto Build kapalı.

- **Pre-export method** alanında `SonCephe.EditorTools.SCBulut.OnExport` yazmalıdır. Sahneler depoda yoktur, bu yöntem üretir. Boşsa derleme açıklamalı hatayla durur.
- iPhone paketi için Apple Developer üyeliği ve imza dosyaları gerekir.
- `UNITY_EMAIL` / `UNITY_PASSWORD` ile GitHub Actions üzerinden lisans açma yolu kullanıcının kararıyla kaldırıldı.

Lisanssız C# denetimi sürer: `.github/workflows/unity-kontrol.yml` ya da `Tools/Derleme/derleme_denetimi.py`.

| Derleme | Sonuç |
|---|---|
| İlk Android, 29.12.2026, elle başlatıldı | Bekleniyor |

## Denetim kayıtları
- 29.12.2026, GitHub'da `Unity Kod Denetimi` (522a827): 50/50 C# derlemesi temiz, 959 varlığın tamamında `.meta` var, yinelenen GUID yok.
- Bilerek hatalı dosya eklenen kopyada denetim hatayı yakaladı (CS0029).
- 29.12.2026, performans eki (`PERFORMANS_UNITY.md`, 10. bölüm): 6000.3.31f1 ile 50/50 C# derlemesi temiz, saf testler 48/48. Editor'de ve telefonda çalıştırılmadı.

# Unity 6 geçişi: durum

Dal: `unity-migration`. Temel: `claude/oyun` 149.0-2 (`cf88e3b`). `web/`, `sunucu/`, `uygulama/` ve mevcut iş akışları değişmedi.

**Hiçbir Unity derlemesi henüz yapılmadı.** Aşağıda "geçti" yazan her şey yalnız C# derleme denetimidir; sahne, görüntü, IL2CPP ve telefon denenmedi.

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

## Derleme yolları
1. **GitHub Actions** (`.github/workflows/unity-derleme.yml`): `UNITY_EMAIL` ve `UNITY_PASSWORD` gizli değerleri eklenir, `Unity/derle.txt` değişince başlar. iPhone için imzasız IPA, Android için APK verir.
2. **Unity Build Automation**: dal `unity-migration`, proje klasörü `Unity`, sürüm 6000.3.31f1, Pre-export method `SonCephe.EditorTools.SCBulut.OnExport`. iPhone paketi için Apple imza dosyaları gerekir.

Lisanssız denetim: `.github/workflows/unity-kontrol.yml` ya da `Tools/Derleme/derleme_denetimi.py`.

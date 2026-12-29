# GitHub Actions ile APK ve imzasız IPA

İş akışı: `.github/workflows/unity-paket.yml` (yalnız elle). **Hiç çalıştırılmadı.** Lisans yolu seçilmediği için "Ön denetim" bilerek durur.

## Eksik olanlar
1. **Unity lisansı.** Karar kullanıcının. Seçilen yol `Unity/Tools/Derleme/lisans_ac.sh` ve `lisans_birak.sh` olarak yazılır; gizli değerler yalnız GitHub'daki `unity-lisans` ortamında durur, depoya girmez.
2. **Run workflow düğmesi.** GitHub düğmeyi yalnız varsayılan daldaki (`main`) iş akışı için gösterir. Aynı dosya `main` dalına da konmalı (kullanıcı onayı gerekir). Kod her durumda `unity-migration` dalından alınır.

## Lisans seçenekleri (29.12.2026 araması; unity.com sayfaları buradan doğrudan açılamadı)
| Yol | Durum |
|---|---|
| Personal + GitHub makinesi | Resmî belge Personal'ı yalnız Unity Hub'da oturum açarak etkinleştiriyor. Komut satırı yolları belgesiz ve üçüncü taraf; hesap şifresi ister. Koşullar Personal ile Build Server'ı yasaklıyor, GitHub makinesinin buna girip girmediği açık değil. Kullanıcı bu yolu daha önce kaldırdı |
| Ücretli lisans (seri no ya da Build Server) | Resmî, ücretli |
| Unity Build Automation | Resmî; ayda 200 dk Windows, 100 dk Mac ücretsiz (Unity forumu). iOS için imzasız çıktı verip vermediği doğrulanmadı |

## Güvenlik
- Depo herkese açık: artifact'ları GitHub hesabı olan herkes indirebilir.
- `pull_request` tetikleyicisi yok, yetki `contents: read`, yalnız GitHub'ın kendi action'ları kullanılır.
- Kalıcı Android anahtarı bağlı değil: APK, makinenin geçici hata ayıklama anahtarıyla imzalanır; yeni sürüm eskisinin üstüne kurulmaz, önce eskisi silinir.

## Karar (29.12.2026)
Kullanıcı Unity Cloud yolunu seçti: Android APK Unity Cloud'da derlenir. `unity-paket.yml` korunur, kilitli kalır. Ücretli hizmet açılmaz, şifre üçüncü taraf araca verilmez.

## iPhone: Unity Cloud + GitHub Mac (araştırma, hiçbiri denenmedi)
unity.com belgeleri buradan açılamadı; bilgiler arama özetlerinden.

- Unity Cloud'da doğrudan imzasız IPA ya da Xcode projesi seçeneği belgelerde bulunamadı. Eski forum yanıtları (4 ve 10 yıllık) "yok" diyor. iOS ayarı .p12 ve provisioning profile istiyor; bunlarsız kaydedilip kaydedilmediği **bilinmiyor**.
- Belgeli açık kapı: "Post-export method", Xcode başlamadan önce Xcode projesinin yolunu alır. Yöntem projeyi ZIP yapabilir. ZIP'in imzalama düşerse indirilebilir kalıp kalmayacağı bilinmiyor.
- Xcode projesi elde olursa kalan adım Unity lisansı istemez: `ipa_olustur.sh` standart Mac makinesinde `CODE_SIGNING_ALLOWED=NO` ile derler (`unity-paket.yml` içindeki `ipa` işi). Gerçek Unity projesiyle denenmedi.
- Taşıma: ZIP elle GitHub Release'e konabilir (dosya sınırı 2 GB) ya da yöntem kendisi yükler. İkincisi Unity Cloud'a depoya yazabilen bir GitHub anahtarı koymayı gerektirir.
- Ücretsiz Mac süresi ayda 100 dk; sıfırdan içe aktarma ve IL2CPP'nin buna sığacağı bilinmiyor.

Sıra: (1) Android #6 sonucu, (2) kullanıcı Unity Cloud'da iOS ayarının imza dosyasız kaydedilip kaydedilmediğine bakar, derleme başlatmaz, (3) kaydediliyorsa ZIP yöntemi ve yalnız Mac adımını çalıştıran ayrı iş akışı yazılır.

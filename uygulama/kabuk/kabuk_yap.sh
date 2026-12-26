#!/usr/bin/env bash
# Android kabuğunu (oyun dosyaları olmadan, imzasız) derler: kabuk/android.kabuk + kabuk/android.json
# Yalnız uygulamanın yerel kodu değişince gerekir (yerel/android, android_ayarla.sh, manifest_ayarla.js, package.json, capacitor.config.json).
# Bu dosyada sunucu adresi, oyun ya da imza yoktur; onları sunucudaki apk_paketle.sh ekler. Gereken: Node 22, JDK 21, Android SDK 36 (ANDROID_HOME).
# KABUK_YER: derleme klasörü (yoksa uygulama/), KABUK_CIKTI: sonuç klasörü (yoksa uygulama/kabuk), GRADLE: gradle komutu (yoksa projenin gradlew betiği)
set -euo pipefail
U="$(cd "$(dirname "$0")/.." && pwd)"; YER="${KABUK_YER:-$U}"; CIKTI="${KABUK_CIKTI:-$U/kabuk}"; mkdir -p "$CIKTI"
if [ "$YER" != "$U" ]; then mkdir -p "$YER"; rsync -a --exclude /node_modules --exclude /android --exclude /ios --exclude /www --exclude /windows --exclude /kabuk "$U/" "$YER/"; fi
cd "$YER"
[ -d node_modules/@capacitor/android ] || npm install --no-audit --no-fund
rm -rf www && mkdir -p www && echo '<!DOCTYPE html><title>SON CEPHE</title>' > www/index.html
[ -d android ] || npx cap add android
bash android_ayarla.sh
npx cap sync android
cd android
if [ -n "${GRADLE:-}" ]; then $GRADLE assembleRelease -x lintVitalRelease -x lintVitalAnalyzeRelease -x lintVitalReportRelease; else chmod +x gradlew; ./gradlew --no-daemon assembleRelease -x lintVitalRelease -x lintVitalAnalyzeRelease -x lintVitalReportRelease; fi
cp app/build/outputs/apk/release/app-release-unsigned.apk "$CIKTI/android.kabuk"
cd "$U"
KOD=$(sed -n 's/.*versionCode \([0-9]*\).*/\1/p' "$YER/android/app/build.gradle" | head -1); AD=$(tr -d ' \r\n' < surum.txt)
printf '{"kod":%s,"ad":"%s","kaynak":"%s","ozet":"%s"}\n' "$KOD" "$AD" "$(bash kabuk/kaynak_ozet.sh)" "$(sha256sum "$CIKTI/android.kabuk" | cut -c1-64)" > "$CIKTI/android.json"
ls -la "$CIKTI"; cat "$CIKTI/android.json"

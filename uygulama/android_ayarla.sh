#!/usr/bin/env bash
# Android projesini oyuna göre ayarlar: yatay ekran, tam ekran, ikon, sesli konuşma izinleri.
set -euo pipefail
cd "$(dirname "$0")"
MF=android/app/src/main/AndroidManifest.xml
grep -q 'screenOrientation' "$MF" || sed -i.bak 's#<activity#<activity android:screenOrientation="sensorLandscape"#' "$MF"
# sesli konuşma: mikrofon izni yalnız oyuncu mikrofonu ilk açtığında sorulur; oturum anahtarı yedeklenmez
node manifest_ayarla.js "$MF"
ST=android/app/src/main/res/values/styles.xml
grep -q 'windowFullscreen' "$ST" || sed -i.bak 's#<style name="AppTheme.NoActionBar" parent="Theme.AppCompat.DayNight.NoActionBar">#&\n        <item name="android:windowFullscreen">true</item>\n        <item name="android:windowLayoutInDisplayCutoutMode">shortEdges</item>#' "$ST"
RES=android/app/src/main/res
rm -rf "$RES/mipmap-anydpi-v26"
for d in mdpi hdpi xhdpi xxhdpi xxxhdpi; do
  cp kaynak/android/ic_launcher-$d.png "$RES/mipmap-$d/ic_launcher.png"
  cp kaynak/android/ic_launcher-$d.png "$RES/mipmap-$d/ic_launcher_round.png"
done
rm -f "$MF.bak" "$ST.bak"
echo "Android ayarları tamam"

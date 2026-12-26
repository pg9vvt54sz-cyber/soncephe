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
# güncellenen dosyaları uygulama klasöründen okuyan kabuk (yerel/android)
cp yerel/android/*.java android/app/src/main/java/com/soncephe/oyun/
mkdir -p "$RES/xml"; cp yerel/android/ag_guvenligi.xml "$RES/xml/"
# uygulama içinden APK güncelleme: kurulum ekranına yalnız files/apk klasörü gösterilir
cp yerel/android/file_paths.xml "$RES/xml/file_paths.xml"
# MAGAZA=1 (Google Play): uygulama kendini kuramaz; kural gereği APK indiren parça ve kurulum izni pakete hiç girmez, yeni kabuk mağazadan gelir
if [ "${MAGAZA:-0}" = 1 ]; then
  J=android/app/src/main/java/com/soncephe/oyun; rm -f "$J/ApkKur.java" "$J/ApkIndirici.java"; sed -i.bak '/ApkKur.class/d' "$J/MainActivity.java"; rm -f "$J/MainActivity.java.bak"
  ! grep -rq "ApkKur\|REQUEST_INSTALL_PACKAGES" "$J" "$MF" || { echo "HATA: mağaza paketinde APK kurucusu kaldı"; exit 1; }
fi
# telefonda görünen sürüm: surum.txt (ör. 31.0-1 → 31.0-1, kod 31000001)
node -e "const fs=require('fs'),f='android/app/build.gradle',v=fs.readFileSync('surum.txt','utf8').trim(),n=(v.match(/\d+/g)||[1]).map(Number);let s=fs.readFileSync(f,'utf8').replace(/versionCode \d+/,'versionCode '+((n[0]||1)*1000000+(n[1]||0)*1000+(n[2]||0))).replace(/versionName \"[^\"]*\"/,'versionName \"'+v+'\"');fs.writeFileSync(f,s)"
rm -f "$MF.bak" "$ST.bak"
echo "Android ayarları tamam"

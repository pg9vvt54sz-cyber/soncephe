#!/usr/bin/env bash
# Android benzeticisinde: deneme APK'sıyla baştan sona deneme + oyuncu APK'sının (yayın kabuğu) açılması. .github/workflows/mobil.yml çağırır
D="$1"; YAYIN="${2:-}"; U="$(cd "$(dirname "$0")/.." && pwd)"; mkdir -p "$D/sonuc"
adb shell settings put system screen_off_timeout 1800000; adb shell svc power stayon true; adb shell settings put secure immersive_mode_confirmations confirmed
adb shell dumpsys package com.google.android.webview | grep -m1 versionName
adb install -r -g "$D/app-debug.apk" || exit 1
node "$U/deneme/cihaz.deneme.mjs" dene "$D" android; K=$?
if [ -n "$YAYIN" ] && [ -s "$YAYIN" ]; then # yayın kabuğu: hata ayıklaması kapalı; açılır, çökmez
  adb uninstall com.soncephe.oyun >/dev/null; adb logcat -c; adb install "$YAYIN" && adb shell am start -W -n com.soncephe.oyun/.MainActivity; sleep 60; adb exec-out screencap -p > "$D/sonuc/20-yayin-apk.png"
  if adb shell pidof com.soncephe.oyun >/dev/null && ! adb logcat -d | grep -q "FATAL EXCEPTION"; then echo "GEÇTİ  yayın kabuğu açılır ve çökmez" | tee -a "$D/sonuc/sonuc.txt"; else echo "**KALDI yayın kabuğu" | tee -a "$D/sonuc/sonuc.txt"; adb logcat -d | grep -A30 "FATAL" | head -60 >> "$D/sonuc/sonuc.txt"; K=1; fi
fi
exit $K

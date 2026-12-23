#!/usr/bin/env bash
# Kabuğu belirleyen kaynakların özeti: android.json'dakiyle farklıysa kabuk yeniden derlenmelidir (kabuk_yap.sh)
cd "$(dirname "$0")/.."; cat yerel/android/* android_ayarla.sh manifest_ayarla.js package.json capacitor.config.json kaynak/android/* | tr -d '\r' | sha256sum | cut -c1-16

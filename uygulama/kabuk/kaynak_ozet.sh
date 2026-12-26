#!/usr/bin/env bash
# Kabuğu belirleyen kaynakların özeti: android.json / ios.json'dakiyle farklıysa kabuk yeniden derlenmelidir (GitHub: .github/workflows/mobil.yml). Kullanım: kaynak_ozet.sh [ios]
cd "$(dirname "$0")/.."; ozet() { if command -v sha256sum >/dev/null; then sha256sum; else shasum -a 256; fi | cut -c1-16; }
if [ "${1:-}" = ios ]; then cat yerel/ios/*.* ios_ayarla.sh package.json capacitor.config.json kaynak/ikon-1024.png | LC_ALL=C tr -d '\r' | ozet; else cat yerel/android/* android_ayarla.sh manifest_ayarla.js package.json capacitor.config.json kaynak/android/* | LC_ALL=C tr -d '\r' | ozet; fi

#!/usr/bin/env bash
# Derlenen kurulumu gerçek Windows'ta dener (GitHub Actions): sessiz kurar, uygulamayı açar, açılış günlüğünü okur, kaldırır.
# Sunucuya hesap açmaz; yalnız kurulumun, yerel dosyaların ve açılış ekranının çalıştığını gösterir.
set -euo pipefail
cd "$(dirname "$0")"
HEDEF="$(cygpath -w "${RUNNER_TEMP:-/tmp}")\\SonCepheDeneme"; H="$(cygpath -u "$HEDEF")"; GUN="$(cygpath -u "$APPDATA")/SON CEPHE/gunluk.txt"
rm -f "$GUN"
MSYS2_ARG_CONV_EXCL='*' ./cikti/SON_CEPHE_Setup.exe /S "/D=$HEDEF"
for i in $(seq 60); do [ -f "$H/SonCephe.exe" ] && [ -f "$H/resources/www/oyun/paket.json" ] && break; sleep 2; done
ls -la "$H/SonCephe.exe"; echo "kurulu boyut: $(du -sm "$H" | cut -f1) MB"
sleep 5; "$H/SonCephe.exe" >/dev/null 2>&1 &
for i in $(seq 45); do grep -q ' açılış: ' "$GUN" 2>/dev/null && break; sleep 2; done
sleep 5; cat "$GUN" || true
SONUC=0; grep -q ' açılış: ' "$GUN" || { echo "HATA: uygulama açılış ekranını geçemedi"; SONUC=1; }
if grep -q 'yakalanmamış\|dosya verilemedi' "$GUN"; then echo "HATA: günlükte hata var"; SONUC=1; fi
taskkill //F //IM SonCephe.exe >/dev/null 2>&1 || true
exit $SONUC

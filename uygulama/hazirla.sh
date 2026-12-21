#!/usr/bin/env bash
# Oyunu (../web) uygulama klasörüne (www) kopyalar ve sunucu adresini yazar.
# Kullanım: bash hazirla.sh wss://oyun.alanadin.com/ws
#           bash hazirla.sh ws://SUNUCU_IP:8080/ws      (alan adı yoksa)
set -euo pipefail
cd "$(dirname "$0")"
SUNUCU="${1:-}"
if [ -n "$SUNUCU" ] && ! [[ "$SUNUCU" =~ ^wss?://[A-Za-z0-9.:-]+(/[A-Za-z0-9._/-]*)?$ ]]; then
  echo "Sunucu adresi wss://alan.adi/ws veya ws://IP:8080/ws biçiminde olmalı"; exit 1
fi
rm -rf www && mkdir www
cp -R ../web/. www/
rm -f www/sw.js
printf "window.SC_CONFIG = { server: '%s' };\n" "$SUNUCU" > www/config.js
[ -z "$SUNUCU" ] && echo "UYARI: sunucu adresi verilmedi; uygulamada arkadaş/takım özellikleri çalışmaz (tek oyunculu oynanır)."
echo "www hazır ($(du -sh www | cut -f1)), sunucu: ${SUNUCU:-yok}"

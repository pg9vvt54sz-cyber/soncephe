#!/usr/bin/env bash
# Oyunu (../web) uygulamanın içine (www/oyun) koyar, açılış ekranını (www/index.html) hazırlar ve sunucu adresini gömer.
# Kullanım: bash hazirla.sh wss://oyun.alanadin.com/ws
#           bash hazirla.sh ws://SUNUCU_IP:8080/ws      (alan adı yoksa; parçalı güncelleme yalnız wss:// adresinde çalışır)
# WEB=klasör ile oyun dosyaları başka yerden, HEDEF=klasör ile çıktı başka yere alınabilir.
set -euo pipefail
cd "$(dirname "$0")"
SUNUCU="${1:-}"; WEB="${WEB:-../web}"; HEDEF="${HEDEF:-www}"; SURUM="$(tr -d ' \r\n' < surum.txt)"
if [ -n "$SUNUCU" ] && ! [[ "$SUNUCU" =~ ^wss?://[A-Za-z0-9.:-]+(/[A-Za-z0-9._/-]*)?$ ]]; then
  echo "Sunucu adresi wss://alan.adi/ws veya ws://IP:8080/ws biçiminde olmalı"; exit 1
fi
rm -rf "$HEDEF"; mkdir -p "$HEDEF/oyun" "$HEDEF/acilis"
tar -C "$WEB" --exclude=./indir -chf - . | tar -C "$HEDEF/oyun" -xf -   # indir/: sunucuda yayınlanan APK, pakete girmez
rm -rf "$HEDEF/oyun/sw.js" "$HEDEF/oyun/indir"
find "$HEDEF/oyun" \( -name '*.gz' -o -name '*.br' -o -name '*.tmp' \) -delete   # sunucunun önceden sıkıştırdığı kopyalar pakete girmez
{ printf "window.SC_CONFIG = { server: '%s', uygulama: '%s' };\n" "$SUNUCU" "$SURUM"; cat ortak/kabuk-mobil.js; } > "$HEDEF/oyun/config.js"
cp ortak/acilis.html "$HEDEF/index.html"
cp ortak/acilis.js ortak/guncelle.js ortak/capacitor.js ortak/apk.js "$HEDEF/acilis/"
grep '^@font-face' "$HEDEF/oyun/stil19.css" | sed 's#url(img/#url(/oyun/img/#g' > "$HEDEF/acilis/yazi.css"
printf '{"sunucu":"%s","surum":"%s"}\n' "$SUNUCU" "$SURUM" > "$HEDEF/acilis/ayar.json"
node ../sunucu/paket_uret.js "$HEDEF/oyun" "$SURUM"
# Bütün haritalar, araçlar, karakterler ve desenler uygulamanın içindedir: oyuncu bir kez kurar, bir daha indirmez.
# KUCUK=1 (yalnız wss:// adresinde): bunlar uygulamanın dışında kalır, oyuncu lobideki İNDİR sayfasından telefonuna indirir.
case "${KUCUK:-0}$SUNUCU" in 1wss://*) node ortak/paket-ayir.js "$HEDEF/oyun";; esac
node ortak/paket-denetle.js "$HEDEF/oyun"
[ -z "$SUNUCU" ] && echo "Sunucu adresi verilmedi: uygulama ilk açılışta oyunun alan adını bir kez sorar; parçalı güncelleme çalışmaz."
case "$SUNUCU" in ws://*) echo "UYARI: şifresiz (ws://) adreste parçalı güncelleme kapalıdır; alan adı ve HTTPS kur.";; esac
echo "$HEDEF hazır ($(du -sh "$HEDEF" | cut -f1)), sunucu: ${SUNUCU:-yok}"

#!/usr/bin/env bash
# Oyunu (../web) uygulamanın içine (www/oyun) koyar, açılış ekranını (www/index.html) hazırlar ve sunucu adresini gömer.
# Kullanım: bash hazirla.sh wss://oyun.alanadin.com/ws
#           bash hazirla.sh "wss://203.0.113.5/ws wss://oyun.alanadin.com/ws"   (ilki asıl adres, sonrakiler yedek; IP adresi de olur, kapı: wss://IP:8443/ws)
# Şifresiz ws:// kabul edilmez (yalnız deneme için ws://localhost:KAPI/ws).
# ANAHTAR=… güncelleme listesini imzalayanın AÇIK anahtarı (gizli değildir). Verilmezse sunucunun yayınladığı listeden HTTPS ile alınır. ANAHTAR_GEREK=1: bulunamazsa durur (mağaza paketi).
# MAGAZA=1 Google Play / App Store paketi: uygulama kendini kurmaya çalışmaz, yeni kabuk için mağazaya yollar.
# WEB=klasör ile oyun dosyaları başka yerden, HEDEF=klasör ile çıktı başka yere alınabilir.
set -euo pipefail
cd "$(dirname "$0")"
read -r SUNUCU YEDEK <<< "$(tr -s ' ,\n' ' ' <<< "${1:-}")" || true; WEB="${WEB:-../web}"; HEDEF="${HEDEF:-www}"; SURUM="$(tr -d ' \r\n' < surum.txt)"
for A in $SUNUCU $YEDEK; do [[ "$A" =~ ^(wss://[A-Za-z0-9.-]+(:[0-9]{1,5})?|ws://localhost(:[0-9]{1,5})?)/ws$ ]] || { echo "Sunucu adresi wss://alan.adi/ws ya da wss://IP:KAPI/ws biçiminde olmalı (şifresiz ws:// kabul edilmez): $A"; exit 1; }; done
ANAHTAR="${ANAHTAR:-}"
if [ -z "$ANAHTAR" ]; then for A in $SUNUCU $YEDEK; do case "$A" in wss://*) ANAHTAR="$(curl -fsS -m 30 --proto '=https' -H 'Origin: https://localhost' "https://$(sed 's#^wss://##; s#/ws$##' <<< "$A")/paket.json" 2>/dev/null | node -e 'let s="";process.stdin.on("data",d=>s+=d).on("end",()=>{try{console.log(JSON.parse(s).imzaci||"")}catch{}})' || true)"; esac; [ -z "$ANAHTAR" ] || break; done; fi
if [ -n "$ANAHTAR" ]; then [[ "$ANAHTAR" =~ ^[A-Za-z0-9+/]{87}=$ ]] || { echo "Açık anahtar bozuk"; exit 1; }; echo "Güncelleme listesi imzalı olmak zorunda (açık anahtar ${ANAHTAR:0:12}…)"
else echo "UYARI: imza anahtarı bulunamadı; bu uygulama imzasız güncelleme listesini de kabul eder"; [ "${ANAHTAR_GEREK:-0}" != 1 ] || exit 1; fi
rm -rf "$HEDEF"; mkdir -p "$HEDEF/oyun" "$HEDEF/acilis"
tar -C "$WEB" --exclude=./indir -chf - . | tar -C "$HEDEF/oyun" -xf -   # indir/: sunucuda yayınlanan APK, pakete girmez
rm -rf "$HEDEF/oyun/sw.js" "$HEDEF/oyun/indir"
find "$HEDEF/oyun" \( -name '*.gz' -o -name '*.br' -o -name '*.tmp' \) -delete   # sunucunun önceden sıkıştırdığı kopyalar pakete girmez
{ printf "window.SC_CONFIG = { server: '%s', uygulama: '%s' };\n" "$SUNUCU" "$SURUM"; cat ortak/kabuk-mobil.js; } > "$HEDEF/oyun/config.js"
cp ortak/acilis.html "$HEDEF/index.html"
cp ortak/acilis.js ortak/imza.js ortak/guncelle.js ortak/capacitor.js ortak/apk.js "$HEDEF/acilis/"
grep '^@font-face' "$HEDEF/oyun/stil19.css" | sed 's#url(img/#url(/oyun/img/#g' > "$HEDEF/acilis/yazi.css"
node -e 'const [, s, y, v, a, m] = process.argv; console.log(JSON.stringify({ sunucu: s, yedek: y.split(" ").filter(Boolean), surum: v, anahtar: a, magaza: m === "1" ? 1 : 0 }))' "$SUNUCU" "$YEDEK" "$SURUM" "$ANAHTAR" "${MAGAZA:-0}" > "$HEDEF/acilis/ayar.json"
node ../sunucu/paket_uret.js "$HEDEF/oyun" "$SURUM"
# Bütün haritalar, araçlar, karakterler ve desenler uygulamanın içindedir: oyuncu bir kez kurar, bir daha indirmez.
# KUCUK=1 (yalnız wss:// adresinde): bunlar uygulamanın dışında kalır, oyuncu lobideki İNDİR sayfasından telefonuna indirir.
case "${KUCUK:-0}$SUNUCU" in 1wss://*) node ortak/paket-ayir.js "$HEDEF/oyun";; esac
node ortak/paket-denetle.js "$HEDEF/oyun"
[ -z "$SUNUCU" ] && echo "Sunucu adresi verilmedi: uygulama ilk açılışta oyunun alan adını bir kez sorar; parçalı güncelleme çalışmaz."
echo "$HEDEF hazır ($(du -sh "$HEDEF" | cut -f1)), sunucu: ${SUNUCU:-yok}${YEDEK:+, yedek: $YEDEK}"

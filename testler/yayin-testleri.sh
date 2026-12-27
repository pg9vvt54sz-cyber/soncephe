#!/usr/bin/env bash
# Yayından önce koşan testler. Biri bile düşerse çıkış kodu 1 olur ve yayinla.sh yayınlamaz.
# Tarayıcı testleri için playwright ve ws gerekir: SC_TEST_ARAC klasöründe (varsayılan Gelistirme/.test-araclari) node_modules, tarayici ve kitaplik bulunur. Kurmak: bash testler/arac-kur.sh
set -uo pipefail; cd "$(dirname "$0")/.."; T=Gelistirme/WebOyun/testler/v110; A="${SC_TEST_ARAC:-$PWD/Gelistirme/.test-araclari}"
[ -d "$A/node_modules/playwright" ] && [ -d "$A/node_modules/ws" ] || { echo "Test araçları yok ($A). Önce: bash testler/arac-kur.sh"; exit 1; }
export NODE_PATH="$A/node_modules" PLAYWRIGHT_BROWSERS_PATH="$A/tarayici" LD_LIBRARY_PATH="$A/kitaplik${LD_LIBRARY_PATH:+:$LD_LIBRARY_PATH}"
K="$(mktemp -d)"; trap 'rm -rf "$K"' EXIT; KAL=0
kos() { local ad="$1"; shift; if nice -n 10 timeout 400 "$@" > "$K/$ad" 2>&1; then echo "GEÇTİ  $ad  ($(grep -c '^GEÇTİ' "$K/$ad") denetim)"; else echo "KALDI  $ad"; grep -v '^GEÇTİ' "$K/$ad" | tail -n 15 | cut -c1-400; touch "$K/.kaldi"; fi; }
# hafif testler birlikte
kos esleme node Gelistirme/Betikler/web_esle.cjs --bak &
kos kapsam node $T/kapsam110.cjs &
kos karakter node sunucu/testler/karakter59.cjs &
kos sunucu node $T/sunucu110.cjs &
wait
kos mobil node testler/mobil-koruma.mjs &
kos kare-siniri node Gelistirme/WebOyun/testler/v98/sinir98.mjs &
wait
# tarayıcı testleri ağırdır: canlı oyun aynı makinede olduğu için en çok ikisi birlikte koşar
kos eylemler node $T/oyun110.cjs eylem110 &
kos ayarlar node $T/oyun110.cjs ayar110 &
wait
kos panel-islev node $T/panel110.cjs islev
kos panel-gorunum node $T/panel110.cjs gorunum
kos cevrimici node $T/mac110.cjs
[ ! -e "$K/.kaldi" ] || KAL=1; [ "$KAL" = 0 ] && echo "BÜTÜN TESTLER GEÇTİ" || echo "TEST DÜŞTÜ: yayınlanmaz"; exit "$KAL"

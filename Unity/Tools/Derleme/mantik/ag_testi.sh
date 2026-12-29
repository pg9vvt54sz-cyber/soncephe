#!/bin/bash
# Ağ istemcisinin sınamaları. Gerçek geliştirme sunucusunu kendi kapısında, geçici veriyle açar; bitince kapatır. Canlı sunucuya bağlanmaz.
#   SC_UNITY=… SC_IS=… AG_WEB=<150.0-1 web kaynağı: web/ ve sunucu/ > ag_testi.sh [hepsi|sayi|sunucu] [lobi]
# SC_IS'te derlenmiş dll'ler olmalı (derleme_denetimi.py editor). AG_SUNUCU: gelistirme.js klasörü, node_modules kurulu (yoksa bu deponun sunucu/ klasörü). AG_KAPI (18790), AG_GUNLUK=1: istemci günlüğü. AG_TEST=SavasAgTesti.cs (AG_VERI: Art/Web/Veri): savaş çekirdeği sunucuyla.
set -e; BU=$(cd "$(dirname "$0")" && pwd); export AG_WEB AG_YAGMA="$BU/savas_ag.mjs"; W=${AG_WEB:?AG_WEB: web kaynağı}; IS=${SC_IS:?SC_IS}; NE=${1:-hepsi}; GEC=$(mktemp -d "$IS/agtest-XXXX"); P=; K=0
bitir() { [ -n "$P" ] && kill "$P" 2>/dev/null && wait "$P" 2>/dev/null; rm -rf "$GEC"; }; trap bitir EXIT
if [ "$NE" != sunucu ]; then node "$BU/ag_sayi.cjs" "$W" "$GEC/sayi.json"; python3 "$BU/../mantik_calistir.py" "$BU/AgSayi.cs" "$GEC/sayi.json" || K=1; fi
if [ "$NE" != sayi ]; then
  SUN=${AG_SUNUCU:-$BU/../../../../sunucu}; KAPI=${AG_KAPI:-18790}; zcat "$W/sunucu/ambar.json.gz" > "$GEC/ambar.json"
  env PORT=$KAPI HOST=127.0.0.1 GELISTIRME_VERI="$GEC/veri" WEB_DIR="$W/web" KAYIT_SAAT=999 MAC_ICERIDE=1 MAC_ISCI=1 BEKLE_SN=5 SILAHLI=1 ATES_SN=0 HUCUM_ILK=9999 HELI_ILK=9999 AMBAR_HEDEF=${AMBAR_HEDEF:-3} node "$SUN/gelistirme.js" > "$IS/ag_sunucu.log" 2>&1 & P=$!
  for i in $(seq 80); do curl -s --noproxy '*' "http://127.0.0.1:$KAPI/api/durum" > /dev/null && break; kill -0 $P 2>/dev/null || { cat "$IS/ag_sunucu.log"; exit 1; }; sleep .25; done
  python3 "$BU/../mantik_calistir.py" "$BU/${AG_TEST:-AgTesti.cs}" "$KAPI" "$SUN" "$GEC/veri" "$GEC/ambar.json" $2 || K=1
fi
exit $K

#!/bin/bash
# Sürüş ve atlayışın ağ sınaması: iki C# istemcisi geliştirme sunucusunda aynı uçağa biner, birlikte atlar, paraşütle iner, araca biner, sürer ve iner. Canlı sunucuya bağlanmaz.
#   SC_UNITY=… SC_IS=… AG_WEB=<150.0-1 web kaynağı> surus_ag.sh     (AG_SUNUCU, AG_KAPI: ag_testi.sh ile aynı)
set -e; BU=$(cd "$(dirname "$0")" && pwd); W=${AG_WEB:?AG_WEB: web kaynağı}; IS=${SC_IS:?SC_IS}; GEC=$(mktemp -d "$IS/surusag-XXXX"); P=; K=0
bitir() { [ -n "$P" ] && kill "$P" 2>/dev/null && wait "$P" 2>/dev/null; rm -rf "$GEC"; }; trap bitir EXIT
SUN=${AG_SUNUCU:-$BU/../../../../sunucu}; KAPI=${AG_KAPI:-19010}
env PORT=$KAPI HOST=127.0.0.1 GELISTIRME_VERI="$GEC/veri" WEB_DIR="$W/web" KAYIT_SAAT=999 MAC_ICERIDE=1 MAC_ISCI=1 BEKLE_SN=6 ATES_SN=0 HUCUM_ILK=9999 node "$SUN/gelistirme.js" > "$IS/surus_sunucu.log" 2>&1 & P=$!
for i in $(seq 80); do curl -s --noproxy '*' "http://127.0.0.1:$KAPI/api/durum" > /dev/null && break; kill -0 $P 2>/dev/null || { cat "$IS/surus_sunucu.log"; exit 1; }; sleep .25; done
SURUS_BU="$BU" python3 "$BU/../mantik_calistir.py" "$BU/SurusAgTesti.cs" "$KAPI" "$SUN" "$GEC" "$BU/../../../Assets/SonCephe/Art/Web/Veri" || K=1
exit $K

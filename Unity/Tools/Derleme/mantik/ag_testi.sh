#!/bin/bash
# Ağ istemcisinin sınamaları. Gerçek geliştirme sunucusunu kendi kapısında, geçici veriyle açar; bitince kapatır. Canlı sunucuya bağlanmaz.
#   SC_UNITY=… SC_IS=… AG_WEB=<150.0-1 web kaynağı: web/ ve sunucu/ > ag_testi.sh [hepsi|sayi|sunucu|bomba|mac|ses] [bölüm] [haritalar]
# SC_IS'te derlenmiş dll'ler olmalı (derleme_denetimi.py editor). AG_SUNUCU: gelistirme.js klasörü, node_modules kurulu (yoksa bu deponun sunucu/ klasörü).
# AG_KAPI (18790; bir üstü denetim kapısı), AG_GUNLUK=1: istemci günlüğü, AG_ORTAM="AD=DEĞER …": sunucuya ek ortam değişkeni, AG_IZ: sunucu izinin yazılacağı dosya. AG_TEST=SavasAgTesti.cs (AG_VERI: Art/Web/Veri): savaş çekirdeği sunucuyla. AG_TEST=AkisTesti.cs: uygulama akışı (giriş, lobi, maç, sonuç, kopma, yeniden açılış).
set -e; BU=$(cd "$(dirname "$0")" && pwd); W=${AG_WEB:?AG_WEB: web kaynağı}; IS=${SC_IS:?SC_IS}; NE=${1:-hepsi}; GEC=$(mktemp -d "$IS/agtest-XXXX"); P=; T=; K=0
bitir() { [ -n "$T" ] && kill "$T" 2>/dev/null; [ -n "$P" ] && kill "$P" 2>/dev/null && wait "$P" 2>/dev/null; rm -rf "$GEC"; }; trap bitir EXIT
if [ "$NE" = hepsi ] || [ "$NE" = sayi ]; then node "$BU/ag_sayi.cjs" "$W" "$GEC/sayi.json"; python3 "$BU/../mantik_calistir.py" "$BU/AgSayi.cs" "$GEC/sayi.json" || K=1; fi
if [ "$NE" != sayi ]; then
  SUN=${AG_SUNUCU:-$BU/../../../../sunucu}; KAPI=${AG_KAPI:-18790}; export AG_DENETIM=$((KAPI + 1)); zcat "$W/sunucu/ambar.json.gz" > "$GEC/ambar.json"; GN="$IS/ag_sunucu_$KAPI.log"
  AM=3; [ "$NE" = bomba ] && AM=999
  # ses: sunucu LiveKit jetonu üretir (gerçek LiveKit yoktur; odayı SesTesti'nin sahte odası oynar)
  [ "$NE" = ses ] && AG_ORTAM="LIVEKIT_KEY=sinama LIVEKIT_SECRET=sinama-gizli-anahtar-0123456789abcdef LIVEKIT_URL=ws://127.0.0.1:1 $AG_ORTAM"
  # bomba mesafe: siperlerdeki rastgele bombardıman kapalı (sayımı bozar; 'eski' gerçek akıştır, orada açık). mac: bölümün gerektirdiği kısa süreler; hat: sunucu yeniden başlatılabilir
  [ "$NE$2" = bombamesafe ] && AG_ORTAM="SBOMBA_YOK=1 $AG_ORTAM"
  [ "$NE" = mac ] && case "${2:-hepsi}" in savas|hat) AG_ORTAM="KALE_SN=20 KALE_AL=4 KALE_ARAC_SN=12 SBOMBA_YOK=1 KIRMIZI_ARA=99999 DROP_ARA=99999 $AG_ORTAM";; esac
  [ "$NE" = mac ] && [ "$2" = arena ] && AG_ORTAM="ARENA_HIZ=5 $AG_ORTAM"
  [ "$NE$2" = machat ] && export AG_YENIDEN=1
  # shellcheck disable=SC2086
  env PORT=$KAPI HOST=127.0.0.1 GELISTIRME_VERI="$GEC/veri" WEB_DIR="$W/web" KAYIT_SAAT=9999 RANK_TARA_MS=500 RANK_BAK_MS=500 MAC_ICERIDE=1 MAC_ISCI=1 MAC_SINIR=30 BEKLE_SN=5 SILAHLI=1 ATES_SN=0 HUCUM_ILK=9999 HELI_ILK=9999 AMBAR_HEDEF=${AMBAR_HEDEF:-$AM} AG_SUNUCU="$SUN" $AG_ORTAM node "$BU/ag_sunucu.cjs" > "$GN" 2>&1 & P=$!
  for i in $(seq 160); do curl -s --noproxy '*' "http://127.0.0.1:$KAPI/api/durum" > /dev/null && break; kill -0 $P 2>/dev/null || { cat "$GN"; exit 1; }; sleep .25; done
  export AG_WEB; case "$NE" in bomba) KY=BombaTesti;; mac) KY=MacTesti;; ses) KY=SesTesti;; *) KY=${AG_TEST:-AgTesti}; KY=${KY%.cs}; EKK=; [ "$KY" = AkisTesti ] && { EKK="$BU/ArayuzDokum.cs"; export AG_UNITY="$BU/../../.."; }; export AG_WEB AG_YAGMA="$BU/savas_ag.mjs";; esac
  python3 "$BU/../mantik_calistir.py" "$BU/$KY.cs" "$BU/AgOrtak.cs" $EKK "$KAPI" "$SUN" "$GEC/veri" "$GEC/ambar.json" $2 $3 & T=$!; wait $T || K=1; T=
fi
exit $K

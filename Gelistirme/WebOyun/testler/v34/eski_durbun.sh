#!/bin/bash
S=/tmp/claude-0/s/063057783081/scratchpad; bash $S/v34/t/test_sayfa.sh; cd $S/v34/tw; python3 -m http.server 8765 --bind 127.0.0.1 >/dev/null 2>&1 & sp=$!; sleep 1; cd $S/v29/t
for t in "dlab_otur olc" "doyun_hud" "doyun_ui" "doyun_ads" "doyun_boy"; do set -- $t; echo "=== $t"; timeout -k 5 280 node $1.cjs $2 2>&1 | cut -c1-260 | tail -45; done; kill $sp

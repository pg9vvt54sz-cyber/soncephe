#!/bin/bash
# planı pişir, denetimden geçerse istemci+sunucu verisini birlikte koy
S=/tmp/claude-0/s/063057783081/scratchpad; V=/home/user/SonCephe_VPS/sunucu; set -e
mkdir -p $S/v56/H/veri; python3 $S/v56/H/plan_yama56.py; cd $S/v53/P; node pisir52.mjs $S/v56/H/veri > $S/v56/log/H_pisir.log 2>&1 || { tail -5 $S/v56/log/H_pisir.log; exit 1; }
for u in json bin; do cp $S/v56/H/veri/canakkale.$u $S/web/site/harita/; cp $S/v56/H/veri/canakkale.$u $V/buyuk/; done; cp $S/v56/H/veri/canakkale* $S/v53/P/veri/
grep -o '"KISI":[0-9]*' $V/buyuk/canakkale.json; md5sum $V/buyuk/canakkale.json $S/web/site/harita/canakkale.json $V/buyuk/canakkale.bin $S/web/site/harita/canakkale.bin | cut -c1-8

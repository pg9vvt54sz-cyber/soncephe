#!/bin/bash
# bash sunucu_yuk_seri.sh <klasör> <etiket> <port> "<maç sayıları>" : sırayla ölçer
cd "$(dirname "$0")"; G=../log/yuk_$2.txt; : > $G
for n in $4; do echo "load: $(cut -d' ' -f1-3 /proc/loadavg)" >> $G; K=$1 timeout 400 node sunucu_yuk.cjs $3 $n ${5:-10} ${6:-60} >> $G 2>&1; sleep 3; done; echo BITTI >> $G

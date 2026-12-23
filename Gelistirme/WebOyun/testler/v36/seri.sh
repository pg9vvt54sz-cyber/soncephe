#!/bin/bash
# bash seri.sh <klasör> <etiket> "<maç x gerçek listesi>" : kademeli gerçek oyuncu yükü
cd "$(dirname "$0")"; G=../log/$2.txt; : > $G; p=8710
for q in $3; do p=$((p+1)); echo "yük: $(cut -d' ' -f1-3 /proc/loadavg)" >> $G; K=$1 SINIR=40 timeout 420 node sunucu_yuk.cjs $p ${q%x*} ${q#*x} 30 >> $G 2>&1; echo "cikis $?" >> $G; sleep 2; done; echo BITTI >> $G

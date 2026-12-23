#!/bin/bash
# 1.000 oyuncu: Caddy (TLS) arkasında. bash caddy_yuk.sh <klasör> <etiket> <maç> <gerçek>
cd "$(dirname "$0")"; G=../log/$2.txt; : > $G; ../caddy/x/usr/bin/caddy run --config ../caddy/Caddyfile --adapter caddyfile > ../log/caddy.txt 2>&1 & CP=$!; sleep 2
( sleep ${6:-170}; for i in 1 2 3; do a=$(awk '{print $14+$15}' /proc/$CP/stat); sleep 5; b=$(awk '{print $14+$15}' /proc/$CP/stat); echo "caddy işlemci % $(( (b-a)/5 )) bellek MB $(awk '/VmRSS/{print int($2/1024)}' /proc/$CP/status)" >> $G; done ) &
K=$1 SINIR=$5 WSS=wss://localhost:9843/ws NODE_TLS_REJECT_UNAUTHORIZED=0 timeout 420 node sunucu_yuk.cjs 9811 $3 $4 40 >> $G 2>&1; kill $CP; echo BITTI >> $G

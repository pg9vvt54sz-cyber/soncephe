#!/bin/bash
# sırayla: kuyruk.sh  (her satır: ad saniye komut)
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v34/t; while read -r ad sn k; do [ -z "$ad" ] && continue; echo "$(date +%T) $ad" >> ../log/kuyruk.log; timeout -k 5 $sn bash -c "$k" > ../log/$ad.log 2>&1; echo "$(date +%T) $ad çıktı=$?" >> ../log/kuyruk.log; done

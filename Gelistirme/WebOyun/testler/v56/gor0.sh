#!/bin/bash
# gor.sh <json>: arka planda görüntü al
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v56/t; SURE=800000 ADRES=http://127.0.0.1:9703/site $S/v51/tar.sh timeout 820 node H_gor0.cjs $1 > $S/v56/t/$1.eski.log 2>&1; echo BITTI >> $S/v56/t/$1.eski.log

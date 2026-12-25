#!/bin/bash
# istek 70 sunucu testleri, ikişerli
S=/tmp/claude-0/s/063057783081/scratchpad; export K=/home/user/SonCephe_VPS/sunucu; L=$S/v56/log
(cd $S/v46/rg; timeout 170 node arena45.cjs arena 9791 > $L/70_arena.txt 2>&1; cd $S/v56/t; timeout 90 node hile70.cjs > $L/70_hile.txt 2>&1) &
(cd $S/v46/rg; timeout 170 node arena45.cjs ambar 9792 > $L/70_ambar.txt 2>&1; cd $S/v50/t; timeout 60 node bildir_birim49.cjs > $L/70_bildir.txt 2>&1; cd $S/v51/t; timeout 200 node guvenlik50.cjs > $L/70_guv.txt 2>&1) &
wait; for f in hile bildir ambar guv arena; do echo "== $f geçti $(grep -ci 'GEÇTİ' $L/70_$f.txt)"; grep -vi "GEÇTİ" $L/70_$f.txt | tail -5 | cut -c1-260; done

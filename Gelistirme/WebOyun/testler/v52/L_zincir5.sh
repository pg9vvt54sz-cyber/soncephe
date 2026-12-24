S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v52/t; T=$S/v51/tar.sh
while kill -0 18839 2>/dev/null; do sleep 1; done; echo "once sehir 5 bitti $(date +%T)" >> $S/v52/log/L_zincir.log
for q in ARAC IKI "sonra vadi 1"; do case $q in KAPI) $T node L_kapi_ev.cjs > $S/v52/log/L_kapi_ev.log 2>&1;; ARAC) $T node L_arac.cjs vadi 0 > $S/v52/log/L_arac_vadi.log 2>&1;; IKI) $T node L_iki.cjs sehir 1 > $S/v52/log/L_iki_sehir.log 2>&1;; *) set -- $q; $T node L_olc.cjs $q x > $S/v52/log/L_son_$1_$2$3.log 2>&1;; esac; echo "$q bitti $(date +%T)" >> $S/v52/log/L_zincir.log; done

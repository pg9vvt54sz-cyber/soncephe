S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v52/t; T=$S/v51/tar.sh
until grep -q "yakin_once bitti" $S/v52/log/L_zincir.log; do sleep 1; done
for q in "sonra vadi 5" "once vadi 5" "sonra sehir 5" "once sehir 5" ARAC "sonra vadi 1" "once vadi 1" "sonra sehir 1" "once sehir 1" IKI; do case $q in ARAC) $T node L_arac.cjs vadi 0 > $S/v52/log/L_arac_vadi.log 2>&1;; IKI) $T node L_iki.cjs sehir 1 > $S/v52/log/L_iki_sehir.log 2>&1;; *) set -- $q; $T node L_olc.cjs $q x > $S/v52/log/L_son_$1_$2$3.log 2>&1;; esac; echo "$q bitti $(date +%T)" >> $S/v52/log/L_zincir.log; done

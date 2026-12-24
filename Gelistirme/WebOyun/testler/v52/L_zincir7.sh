S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v52/t; T=$S/v51/tar.sh; while kill -0 10130 2>/dev/null; do sleep 1; done
$T node L_tur.cjs once sehir > $S/v52/log/L_tur_once.log 2>&1; $T node L_tur.cjs sonra sehir > $S/v52/log/L_tur_sonra.log 2>&1; $T node L_olc.cjs sonra vadi 1 x > $S/v52/log/L_son2_sonra_vadi1.log 2>&1; echo "HEPSI bitti $(date +%T)" >> $S/v52/log/L_zincir.log

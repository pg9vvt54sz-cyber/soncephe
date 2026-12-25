#!/bin/bash
# oyun içi tepme: her satır ayrı tarayıcı, sıra tar.sh'ta
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v56/t; for q in "M416 tpp" "M416 fpp" "AKM tpp" "AKM nisan" "Kar98 tpp"; do set -- $q; $S/v51/tar.sh timeout 170 node tepme_oyun.cjs $1 $2 > $S/v56/log/tep2_$1_$2.txt 2>&1 & done; wait; tail -n 9 $S/v56/log/tep2_*.txt | cut -c1-330

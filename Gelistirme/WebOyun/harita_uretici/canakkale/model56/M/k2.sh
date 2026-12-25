#!/bin/bash
# k.sh dosya.js : REPL'e komut2 yolla, sonucu bekle
S=/tmp/claude-0/s/063057783081/scratchpad; L=$S/v56/log/M_repl2.txt; n=$(grep -c ^TAMAM $L); cp "$1" $S/v56/M/komut2.tmp; mv $S/v56/M/komut2.tmp $S/v56/M/komut2.js; o=$(wc -l < $L); for i in $(seq 1 500); do [ $(grep -c ^TAMAM $L) -gt $n ] && break; sleep .2; done; tail -n +$((o+1)) $L | cut -c1-1500

#!/bin/bash
# hepsi.sh [test adları] : eski özelliklerin toplu denemesi (v26/t/r), donmuş kopyalarla; özet v26/log/r/OZET.txt
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S; mkdir -p v26/log/r; export WEB_DIR=$S/v26/w_son DATA_DIR=
unset DATA_DIR; L="$@"; [ -z "$L" ] && L="hesap_t sosyal_t ele_t cok kapi_t akis cvd hava sis iki iki23 iki_son isaret izin kopma menu profil sosyal_ui tek giysi"
bir() { t=$1; s=$(date +%s); [[ " sosyal_t ele_t iki iki23 iki_son isaret kopma " == *" $t "* ]] && export MAC_ICERIDE=1; case $t in hesap_t|sosyal_t|ele_t|cok) timeout -k 3 150 node v26/t/r/$t.cjs;; iki|iki23|iki_son) v26/kos.sh 590 v26/t/r/$t.cjs;; *) v26/kos.sh 240 v26/t/r/$t.cjs;; esac > v26/log/r/$t.txt 2>&1; k=$?; echo "$t kod=$k süre=$(( $(date +%s) - s )) kaldı=$(grep -acE 'KALDI|HATA|SÜRE' v26/log/r/$t.txt) son=$(tail -n1 v26/log/r/$t.txt | cut -c1-90)"; }
export -f bir; export S; printf '%s\n' $L | xargs -P ${ES:-2} -I{} bash -c 'bir {}' | tee v26/log/r/OZET.txt

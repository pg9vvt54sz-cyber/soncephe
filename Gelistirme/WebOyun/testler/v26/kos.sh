#!/bin/bash
# kos.sh <saniye> <deneme.cjs> [değişkenler...]  : iki yerden boş olanı bekler, süre dolunca keser
D=/tmp/claude-0/s/063057783081/scratchpad/v26; while :; do for i in 1 2 3; do exec 8>$D/.yer$i; if flock -n 8; then timeout -k 3 "$1" node "${@:2}"; k=$?; exit $k; fi; done; sleep 2; done

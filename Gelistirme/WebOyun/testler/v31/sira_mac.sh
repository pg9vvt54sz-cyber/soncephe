#!/bin/bash
S=/tmp/claude-0/s/063057783081/scratchpad; for x in "$@"; do set -- $x; bash $S/v26/kos.sh 445 $S/v31/t/$1.cjs ${@:2} > $S/v31/log/$1${3}.txt 2>&1; echo "$x bitti $?" >> $S/v31/log/mac_sira.txt; done

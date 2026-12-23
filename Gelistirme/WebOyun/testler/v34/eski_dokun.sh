#!/bin/bash
S=/tmp/claude-0/s/063057783081/scratchpad; bash $S/v34/t/test_sayfa.sh; cd $S/v34/tw; python3 -m http.server 8765 --bind 127.0.0.1 >/dev/null 2>&1 & sp=$!; sleep 1
cd $S/v34/t; echo "=== hrk_dokun"; timeout -k 5 280 node ist_eski_dokun.cjs 2>&1 | grep -v 404 | cut -c1-220 | tail -60
kill $sp

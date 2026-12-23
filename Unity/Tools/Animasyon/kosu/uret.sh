#!/bin/bash
# kaynak kayıtlardan klipleri üretir ve W/kosuklip.js'i yazar
D=/tmp/claude-0/s/063057783081/scratchpad/v27/kosu; cd $D && ../../tut/bin/python aktar.py ayar.json klip.json "$1" > uret.log && python3 yaz.py && grep -E "kayma|bayt" uret.log

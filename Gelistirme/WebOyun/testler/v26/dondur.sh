#!/bin/bash
# dondur.sh <ad> : sitenin o anki halini v26/d_<ad> içine alır (ağır klasörler bağ); http://localhost:8765 yerine 8766/d_<ad>/test.html
S=/tmp/claude-0/s/063057783081/scratchpad; T=$S/v26/d_$1; mkdir -p $T; python3 $S/v19/testhtml.py >/dev/null; rsync -a --delete --exclude mj --exclude s --exclude img --exclude lib --exclude m $S/web/site/ $T/; for d in mj s img lib m; do [ -e $S/web/site/$d ] && ln -sfn $S/web/site/$d $T/$d; done; echo $T

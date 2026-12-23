#!/bin/bash
# eski '#test' denemeleri için (8765): site'nin bağlantılı kopyası + test.html; site klasörüne dosya yazılmaz
S=/tmp/claude-0/s/063057783081/scratchpad; T=$S/v34/tw; rm -rf $T; mkdir -p $T; for f in $S/web/site/*; do ln -s "$f" $T/; done; rm -f $T/test.html; sed "s#d='[^']*'#d='$S/web/site/'#;s#open(d+'test.html'#open('$T/test.html'#" $S/web/test_yap.py > $S/v34/jt/test_yap.py; python3 $S/v34/jt/test_yap.py; ls -la $T/test.html

#!/bin/bash
# webyap.sh <ad>  -> scratchpad/v26/w_<ad> : gerçek sunucunun WEB_DIR'i (WEB_DIR=... node server.js)
set -e; S=/tmp/claude-0/s/063057783081/scratchpad; T=$S/v26/w_$1; exec 9>$S/v26/.web_kilit; flock 9; bash $S/web/vps_build.sh >/dev/null; mkdir -p $T; if [ -L $T/mj ]; then rm $T/mj; fi; rsync -a --delete --exclude s --exclude img /home/user/SonCephe_VPS/web/ $T/; for d in s img; do ln -sfn $S/web/site/$d $T/$d; done; echo "$T"

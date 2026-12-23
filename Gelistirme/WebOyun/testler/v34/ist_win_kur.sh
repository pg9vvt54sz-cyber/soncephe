#!/bin/bash
# yeni ve eski (depodaki v33) Windows kabuğunu v34/win ve v34/wineski'ye kurar; oyun w_v34i, sunucu ws://127.0.0.1:$1
set -e; S=/tmp/claude-0/s/063057783081/scratchpad; U=/home/user/SonCephe_VPS/uygulama; R=/home/user/soncephe/uygulama
for q in "win $U" "wineski $R"; do set -- $q $PORTU; D=$S/v34/$1; mkdir -p $D/ortak; cp $2/windows/{ana.js,onyuk.cjs,yardimci.js,package.json} $D/; cp -r $2/windows/simge $D/; cp $2/ortak/{guncelle.js,node-depo.js,package.json} $D/ortak/; ln -sfn $S/v28/platform/win/node_modules $D/node_modules; done
WEB=$S/v26/w_v34i HEDEF=$S/v34/wwwt bash $U/hazirla.sh ws://127.0.0.1:${PORTU}/ws

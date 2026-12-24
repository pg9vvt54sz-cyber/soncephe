S=/tmp/claude-0/s/063057783081/scratchpad; mkdir -p $S/v51/sunucu_D; rsync -a --exclude veri --exclude node_modules /home/user/SonCephe_VPS/sunucu/ $S/v51/sunucu_D/; [ -e /home/user/SonCephe_VPS/sunucu/node_modules ] && ln -sfn /home/user/SonCephe_VPS/sunucu/node_modules $S/v51/sunucu_D/node_modules
flock $S/v51/webyap.kilit bash $S/v26/webyap.sh v50_D; cd $S/v51/t; $S/v51/tar.sh node F_iki.cjs

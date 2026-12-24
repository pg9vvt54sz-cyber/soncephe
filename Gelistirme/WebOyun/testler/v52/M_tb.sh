# M_tb.sh <ad> <once|site> <tohum> <durumlar> [iz] [kar]
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v52/t; export EK_JS=$S/v52/t/M_ek2.js SK=$2 TOH=$3 SN=200 IZ=${5:-} HP=8806; setsid nohup $S/v51/tar.sh timeout 200 node M_toh.cjs ${6:-Erkek} "" $4 > $S/v52/log/M_$1.txt 2>&1 < /dev/null &

# M_bg.sh <ad> <SR> <ACI> <durumlar> [kar] [once|site]
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v52/t; export EK_JS=$S/v52/t/M_ek.js SK=${6:-site} SN=200 SR=$2 ACI=$3; K=${5:-Erkek}; [ "$2" = 0 ] && R="" || R=$S/v52/g/M_$1.jpg; [ "$2" = 0 ] && unset SR; setsid nohup bash M_kos.sh $K "$R" $4 > $S/v52/log/M_$1.txt 2>&1 < /dev/null & 

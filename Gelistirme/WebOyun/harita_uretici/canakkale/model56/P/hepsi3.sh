[ -f /tmp/claude-0/s/063057783081/scratchpad/v56/P/hepsi3_bitti ] && exit 0; mkdir /tmp/claude-0/s/063057783081/scratchpad/v56/P/kazandi3 2>/dev/null || exit 0
L=/tmp/claude-0/s/063057783081/scratchpad/v56/P; cd /tmp/claude-0/s/063057783081/scratchpad/v56/t; node P_repl.cjs 170 >/dev/null 2>&1
export WB=w_w56P; node P_prof55.cjs 800 360 9744 tas,baska > $L/t3.log 2>&1
node P_prof55.cjs 932 430 9745 tas,olc > $L/t8.log 2>&1
node P_prof55.cjs 1024 768 9746 tas,baska > $L/t9.log 2>&1
node P_prof55.cjs 1600 900 9747 tas > $L/t10.log 2>&1
WB=$ESKI node P_prof55.cjs 932 430 9748 olc > $L/t11.log 2>&1
touch $L/hepsi3_bitti; rmdir $L/kazandi3

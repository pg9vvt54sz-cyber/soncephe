export HP=8790 D=site; cd /tmp/claude-0/s/063057783081/scratchpad/v35/t
j(){ for d in 1 2; do timeout 170 node kosu_oyun.cjs "$1" "$2" "$3" "$4" "$5" "$6" > ../log_$1.txt 2>&1 && break; done; echo "$1 $(tail -n1 ../log_$1.txt | cut -c1-140)"; }
timeout 150 node su.cjs > ../log_su.txt 2>&1; echo "su $(tail -1 ../log_su.txt)"
S='[[2,{"KeyW":1,"ShiftLeft":1}],[60,{"KeyX":1}],[63,{"KeyX":0}],[120,{"Space":1}],[123,{"Space":0}],[185,{"KeyW":0,"ShiftLeft":0}],[215,{"js":"L.JST.yap(0)"}]]'
for k in Askim Tererist Can Mert Elif; do KAR=$k j k_$k capraz 12 "$S" 290 1; done
j j_yat2 yan 5 '[[2,{"KeyZ":1}],[5,{"KeyZ":0}],[60,{"KeyZ":1}],[63,{"KeyZ":0}]]' 120 1

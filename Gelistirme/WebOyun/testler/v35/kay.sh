cd /tmp/claude-0/s/063057783081/scratchpad/v35/t; SEN=$(python3 -c "
import json;a=[[2,{'KeyW':1}],[70,{'KeyD':1}],[110,{'KeyD':0,'ShiftLeft':1}],[285,{'KeyW':0,'ShiftLeft':0}],[320,{'KeyA':1}],[370,{'KeyA':0}]]
a+=[[n,{'js':'L.player.yaw+=%s'%(.09 if (n//40)%2 else -.09)}] for n in range(150,280,4)];print(json.dumps(sorted(a,key=lambda q:q[0])))")
HP=8790 D=$1 timeout 260 node kosu_oyun.cjs kay_$1 capraz 20 "$SEN" 400 ${2:-1} > ../log_kay_$1.txt 2>&1; grep basış ../log_kay_$1.txt | cut -c1-600; tail -1 ../log_kay_$1.txt | cut -c1-120

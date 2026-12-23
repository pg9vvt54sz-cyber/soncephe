# gözden geçirme: gz.sh <silahli 1/0> <kam>
cd /tmp/claude-0/s/063057783081/scratchpad/v35/t; SEN='[[8,{"KeyQ":1}],[70,{"KeyQ":0}],[90,{"KeyE":1}],[150,{"KeyE":0}],[170,{"KeyC":1}],[172,{"KeyC":0}],[200,{"KeyQ":1}],[250,{"KeyQ":0}]]'
HP=8790 D=site timeout 240 node kosu_oyun.cjs eg_$1_$2 $2 11 "$SEN" 264 $1 > ../log_eg_$1_$2.txt 2>&1; grep basış ../log_eg_$1_$2.txt | cut -c1-300; tail -1 ../log_eg_$1_$2.txt | cut -c1-120

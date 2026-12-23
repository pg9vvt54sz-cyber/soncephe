export HP=8790 D=site; cd /tmp/claude-0/s/063057783081/scratchpad/v35/t
j(){ for d in 1 2; do timeout 170 node kosu_oyun.cjs "$1" "$2" "$3" "$4" "$5" "$6" > ../log_$1.txt 2>&1 && break; done; echo "$1 $(tail -n1 ../log_$1.txt | cut -c1-140)"; }
j j_enerji on 14 '[[2,{"js":"const p=L.player;p.esya.enerji=2;p.en=0"}],[5,{"KeyH":1}],[8,{"KeyH":0}]]' 210 1
j j_med on 14 '[[2,{"js":"const p=L.player;p.esya.med=2;p.hp=40"}],[5,{"KeyH":1}],[8,{"KeyH":0}]]' 260 1
j j_don capraz 5 '[[2,{"js":"L.__d=1"}],[3,{"js":"let n=0;const t=()=>{if(n++<40){L.player.yaw+=.0393;requestAnimationFrame(t)}};t()"}]]' 120 1
j j_yat yan 8 '[[2,{"KeyZ":1}],[5,{"KeyZ":0}],[80,{"js":"let n=0;const t=()=>{if(n++<50){L.player.yaw+=.03;requestAnimationFrame(t)}};t()"}],[150,{"KeyZ":1}],[153,{"KeyZ":0}]]' 215 1
j j_arac yan 5 '[[2,{"js":"const A=L.ARAC,v=L.vehicles.find(v=>v.T.tip!==\"motor\"&&!v.T.kapali);const p=L.player;v.root.position.set(p.pos.x+2,v.pos.y,p.pos.z);v.pos.x=p.pos.x+2;v.pos.z=p.pos.z;v.yaw=0;window.__v=v"}],[20,{"js":"L.ARAC.bindi(__v,0)"}],[90,{"js":"L.ARAC.in()"}]]' 150 1

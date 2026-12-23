cd /tmp/claude-0/s/063057783081/scratchpad; K=v26/kos.sh; L=v31/log
$K 240 v31/t/lab.cjs v31/t/l_kavra.js kav1.jpg '{"kar":["Erkek","Can","Elif","Askim"],"tur":["karambit","avci","pala"],"aci":[[-1,0,0],[0,0,1],[0,1,0],[0,-1,0.1],[-0.6,0.4,0.8]],"n":10,"w":230,"h":220,"uz":0.36}' > $L/son_kav.txt 2>&1
$K 300 v31/t/sil_dugme.cjs > $L/son_dugme.txt 2>&1
KAM=1 AD=../../v31/g/sil_1p TUR=komando,karambit,kelebek,pala HAR=dur:0,sag:.25:.42,sol:.25,agir:.28:.55 $K 300 v31/t/r_bic_1p.cjs > $L/son_1p.txt 2>&1
bash v26/webyap.sh silah > $L/webyap.txt 2>&1
$K 580 v31/t/iki_sil.cjs > $L/son_iki.txt 2>&1
$K 240 v31/t/env_ef.cjs > $L/son_env.txt 2>&1
KAM=3 AD=../../v31/g/sil_3p TUR=komando,karambit,pala HAR=dur:0,sag:.25:.42,sol:.25,agir:.28:.55 $K 300 v31/t/r_bic_1p.cjs > $L/son_3p.txt 2>&1
$K 300 v31/t/r_bic_tus.cjs > $L/son_tus.txt 2>&1
$K 560 v31/t/r_iki_bicak.cjs > $L/son_ikib.txt 2>&1
echo bitti > $L/son_bitti.txt

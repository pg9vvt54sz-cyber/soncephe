#!/bin/bash
# SON CEPHE - Agac kiti denetim görüntüleri (oyunun three.js'i ile): uzak sıra, eğik sıra, çatıdan, ağaç başına 4 m göz hizası.
# kullanım: bash Agac_bak.sh <kit klasörü (…/out/Agac)> <çıktı klasörü>   -> uzak.jpg, yakin.jpg   (AGAC_L=1: yalnız <ad>_L uzak ağları)
S=/tmp/claude-0/s/063057783081/scratchpad; T=/home/user/SonCephe/Tools/HaritaUretici
K=$1; O=$2; G=$K/web/Kit_Agac.glb; L=$S/web/site/lib; mkdir -p $O; cd $T
N=$($S/venv/bin/python -I -c "import json,sys;m=json.load(open('$K/kit_Agac.json'));print(' '.join(m['models']))")
n=$(echo $N | wc -w); mid=$(( (n-1)*8 ))
node kitler/Agac_gor.cjs $L $G $O/u1.png 1500 430 $mid 5 62 $mid 5.5 0 26 16 > /dev/null
node kitler/Agac_gor.cjs $L $G $O/u2.png 1500 520 -9 2.2 15 $((mid+10)) 4 0 50 16 > /dev/null
node kitler/Agac_gor.cjs $L $G $O/u3.png 1500 560 $mid 26 34 $mid 2 0 62 16 > /dev/null
i=0; for ad in $N; do [ "$AGAC_L" = 1 ] && ad=${ad}_L; node kitler/Agac_gor.cjs $L $G $O/y$i.png 500 620 1.6 1.7 ${YAKIN:-4.2} 0 3.4 0 68 16 $ad > /dev/null; i=$((i+1)); done
$S/venv/bin/python -I - <<PY
from PIL import Image
O='$O'; n=$n
a=[Image.open(f'{O}/u{i}.png').convert('RGB') for i in (1,2,3)]
o=Image.new('RGB',(1500,sum(x.height for x in a))); y=0
for x in a: o.paste(x,(0,y)); y+=x.height
o.save(f'{O}/uzak.jpg',quality=88)
c=min(n,6); o=Image.new('RGB',(500*min(c,3),620*((c+2)//3)))
for i in range(c): o.paste(Image.open(f'{O}/y{i}.png').convert('RGB'),(500*(i%3),620*(i//3)))
o.save(f'{O}/yakin.jpg',quality=88)
PY
echo "tamam: $O/uzak.jpg $O/yakin.jpg ($N)"

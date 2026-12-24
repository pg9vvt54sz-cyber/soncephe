#!/bin/bash
# R_kos.sh etiket görünüş…  → kuyrukta çalıştırır, sonucu bekler, birleşik resim yapar
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v53; export NODE_PATH=$(npm root -g); e=$1; $S/v51/tar.sh timeout 178 node t/R_gor.cjs "$@" 2>&1 | grep -v "GPU stall"; shift; python3 - "$e" "$@" <<'P'
import sys; from PIL import Image; import os
e=sys.argv[1]; L=[a for a in sys.argv[2:] if os.path.exists(f'g/R_{e}_{a}.png')]; W,H=960,540; n=2 if len(L)>1 else 1; c=Image.new('RGB',(W*n,H*((len(L)+n-1)//n)))
for i,a in enumerate(L): c.paste(Image.open(f'g/R_{e}_{a}.png').convert('RGB'),((i%n)*W,(i//n)*H))
c.save(f'g/R_{e}.jpg',quality=88)
P

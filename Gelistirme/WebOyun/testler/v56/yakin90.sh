S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v56/t; A=$1; YER=${2:-300,300,1} DPR=2 HR=${3:-canakkale} SITE=site timeout 200 node dur90.cjs $A $4 2>&1 | grep -v SAYFA | cut -c1-230 > ../log/d90_$A.txt
python3 - $A <<'PY'
import sys
from PIL import Image
a=sys.argv[1]; g='/tmp/claude-0/s/063057783081/scratchpad/v38/g/d90_'+a+'_%s.png'; I=[Image.open(g%n).convert('RGB') for n in ('dur','sag','sol','ileri','geri')]; s=I[0].size[0]/1792
k=Image.new('RGB',(5*360,498))
for i,q in enumerate(I): k.paste(q.crop((int(620*s),int(330*s),int(980*s),int(828*s))).resize((360,498)),(i*360,0))
k.save('/tmp/claude-0/s/063057783081/scratchpad/v56/d90/yakin_'+a+'.jpg')
PY

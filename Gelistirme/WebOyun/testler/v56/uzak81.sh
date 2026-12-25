# uzak81.sh <silah> <dürbün> a b : iki uzaklığı aynı anda çeker, ortayı büyütür
S=/tmp/claude-0/s/063057783081/scratchpad; cd $S/v56/t
for u in $3 $4; do (DPR=2 timeout 100 node dur81_gor.cjs u $1 $2 $u 2>&1 | cut -c1-200 | tail -2) & done; wait
$S/tut/bin/python - $3 $4 <<'P'
import sys; from PIL import Image
k=Image.new('RGB',(1200,600))
for i,a in enumerate(sys.argv[1:]):
    q=Image.open('/tmp/claude-0/s/063057783081/scratchpad/v56/g/D81_u_%s.png'%a).convert('RGB'); w=q.size[0]//2; h=q.size[1]//2; k.paste(q.crop((w-100,h-100,w+100,h+100)).resize((600,600),3),(i*600,0))
k.save('/tmp/claude-0/s/063057783081/scratchpad/v56/g/D81_y.png')
P

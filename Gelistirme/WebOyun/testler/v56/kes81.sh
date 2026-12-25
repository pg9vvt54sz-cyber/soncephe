# kes81.sh <ad> <uzaklıklar>: ortadaki kişileri yan yana büyütür
cd /tmp/claude-0/s/063057783081/scratchpad/v56/g; /tmp/claude-0/s/063057783081/scratchpad/tut/bin/python - "$1" "$2" <<'P'
import sys; from PIL import Image
L=sys.argv[2].split(','); k=Image.new('RGB',(500*len(L),500))
for i,a in enumerate(L):
    q=Image.open('D81_%s_%s.png'%(sys.argv[1],a)).convert('RGB'); w,h=q.size[0]//2,q.size[1]//2; k.paste(q.crop((w-125,h-125,w+125,h+125)).resize((500,500),3),(i*500,0))
k.save('D81_y.png')
P

import sys
from PIL import Image
ek=sys.argv[1]; L=sys.argv[2].split(','); k=Image.new('RGB',(3*560,320*len(L)))
for i,a in enumerate(L):
    for j in range(3): k.paste(Image.open('/tmp/claude-0/s/063057783081/scratchpad/v56/d90/c89_%s_%s_%d.jpg'%(ek,a,j)).resize((560,320)),(j*560,i*320))
k.save('/tmp/claude-0/s/063057783081/scratchpad/v56/d90/c89_%s.jpg'%ek,quality=90)

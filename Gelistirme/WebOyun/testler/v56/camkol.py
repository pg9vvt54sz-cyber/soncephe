import sys
from PIL import Image
ek=sys.argv[1]; L=sys.argv[2].split(','); W=600; k=None
for i,a in enumerate(L):
    for j,b in enumerate(('on','arka','ic','icarka')):
        try: q=Image.open('/tmp/claude-0/s/063057783081/scratchpad/v51/g/cam_%s_%s_%s.jpg'%(ek,a,b)).convert('RGB')
        except Exception: continue
        h=int(W*q.size[1]/q.size[0]); k=k or Image.new('RGB',(W*4,h*len(L))); k.paste(q.resize((W,h)),(j*W,i*h))
k.save('/tmp/claude-0/s/063057783081/scratchpad/v56/d90/cam_%s.jpg'%ek,quality=88)

import sys
from PIL import Image
g='/tmp/claude-0/s/063057783081/scratchpad/v56/g/M_';o=sys.argv[1];n=int(sys.argv[2]);w=int(sys.argv[3]);L=sys.argv[4:]
I=[Image.open(g+f).convert('RGB') for f in L];h=[int(i.height*w/i.width) for i in I];H=max(h);R=-(-len(I)//n);c=Image.new('RGB',(n*w,R*H))
for k,i in enumerate(I):c.paste(i.resize((w,h[k])),(k%n*w,k//n*H))
c.save(g+o,quality=88)

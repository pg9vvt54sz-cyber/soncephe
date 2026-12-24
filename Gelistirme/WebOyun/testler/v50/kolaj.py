import sys
from PIL import Image
G='/tmp/claude-0/s/063057783081/scratchpad/v50/g/'; c=sys.argv[1]; n=int(sys.argv[2]); I=[Image.open(G+f+'.jpg') for f in sys.argv[3:]]; w,h=I[0].size; k=Image.new('RGB',(w*n,h*-(-len(I)//n)))
for i,q in enumerate(I): k.paste(q,(i%n*w,i//n*h))
k.save(G+c+'.jpg',quality=88)

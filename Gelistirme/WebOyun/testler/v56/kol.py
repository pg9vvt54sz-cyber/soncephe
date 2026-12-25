import sys,glob
from PIL import Image,ImageDraw
G='/tmp/claude-0/s/063057783081/scratchpad/v56/g/'; L=sys.argv[2:]; I=[Image.open(G+x+'.png').convert('RGB').resize((633,292)) for x in L]; n=3
k=Image.new('RGB',(633*n,292*((len(I)+n-1)//n)))
for i,q in enumerate(I): ImageDraw.Draw(q).text((180,270),L[i],fill=(255,0,255)); k.paste(q,(i%n*633,i//n*292))
k.save(G+sys.argv[1]+'.png')

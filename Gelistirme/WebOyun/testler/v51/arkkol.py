import sys,glob,os
from PIL import Image,ImageDraw
G='/tmp/claude-0/s/063057783081/scratchpad/v51/g/'; ek=sys.argv[1]; F=sorted(glob.glob(G+f'ark_{ek}_*_arka*.jpg')); w=700; kol=2
I=[]
for f in F:
    q=Image.open(f); q=q.resize((w,int(q.height*w/q.width))); ImageDraw.Draw(q).text((8,6),os.path.basename(f)[4:-4],fill='yellow'); I.append(q)
h=I[0].height; k=Image.new('RGB',(w*kol,h*((len(I)+1)//kol)))
for i,q in enumerate(I): k.paste(q,(i%kol*w,i//kol*h))
k.save(G+f'arkkol_{ek}.jpg',quality=88); print(k.size)

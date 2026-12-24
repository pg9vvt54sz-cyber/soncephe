import sys,glob,os; from PIL import Image,ImageDraw
G='/tmp/claude-0/s/063057783081/scratchpad/v51/g/'; ek=sys.argv[1]; A=sorted({os.path.basename(f).split('_')[2] for f in glob.glob(f'{G}cam_{ek}_*_ic.jpg')})
w,h=600,277; k=Image.new('RGB',(w*4,h*len(A)))
for i,a in enumerate(A):
    for j,n in enumerate(['ic','icarka','on','arka']):
        q=Image.open(f'{G}cam_{ek}_{a}_{n}.jpg').resize((w,h)); ImageDraw.Draw(q).text((6,4),f'{a} {n}',fill=(255,255,0)); k.paste(q,(j*w,i*h))
k.save(f'{G}camkol_{ek}.jpg',quality=90); print(k.size)

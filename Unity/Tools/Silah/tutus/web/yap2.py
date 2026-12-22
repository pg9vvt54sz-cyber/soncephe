import sys; from PIL import Image,ImageDraw
o,n,*f=sys.argv[1:]; n=int(n); I=[]
for p in f:
    try: im=Image.open(p).convert('RGB'); d=ImageDraw.Draw(im); d.rectangle((0,0,im.width,13),fill=(0,0,0)); d.text((4,1),p.split('/')[-1][2:-4],fill=(255,255,0)); I.append(im)
    except Exception as e: print(p,e)
w,h=I[0].size; W=Image.new('RGB',(w*n,h*((len(I)+n-1)//n))); [W.paste(im,((i%n)*w,(i//n)*h)) for i,im in enumerate(I)]; W.save(o,quality=86)

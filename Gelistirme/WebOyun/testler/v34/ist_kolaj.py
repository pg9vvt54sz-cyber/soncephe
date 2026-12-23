import sys,glob
from PIL import Image,ImageDraw
out,w,k,*fs=sys.argv[1:]; w=int(w);k=int(k); L=[Image.open(f).convert('RGB') for f in fs]; h=max(int(i.height*w/i.width) for i in L)
S=Image.new('RGB',(w*k,(h+14)*((len(L)+k-1)//k)))
d=ImageDraw.Draw(S)
for n,(i,f) in enumerate(zip(L,fs)):
    x,y=n%k*w,n//k*(h+14); S.paste(i.resize((w,int(i.height*w/i.width))),(x,y+14)); d.text((x+3,y+1),f.split('/')[-1],fill='yellow')
S.save(out,quality=85)

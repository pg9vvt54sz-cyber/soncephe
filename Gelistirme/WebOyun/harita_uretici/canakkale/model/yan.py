# referans kırpması + üretilen görüntü yan yana: yan.py çıktı.jpg yükseklik  ref.png:x0,y0,x1,y1  resim.jpg ...
import sys; from PIL import Image
R='/tmp/claude-0/s/063057783081/scratchpad/v53/'; H=int(sys.argv[2]); L=[]
for a in sys.argv[3:]:
    if ':' in a: f,k=a.split(':'); im=Image.open(R+'ref/'+f).convert('RGB').crop(tuple(map(int,k.split(','))))
    else: im=Image.open(R+'g/'+a).convert('RGB')
    L.append(im.resize((round(im.width*H/im.height),H),Image.LANCZOS))
o=Image.new('RGB',(sum(i.width for i in L)+8*(len(L)-1),H)); x=0
for i in L: o.paste(i,(x,0)); x+=i.width+8
o.save(R+'g/'+sys.argv[1],quality=88); print(o.size)

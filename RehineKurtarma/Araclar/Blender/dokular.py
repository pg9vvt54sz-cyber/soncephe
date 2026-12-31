import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
from PIL import Image; import numpy as np, shutil, glob
D=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/Doku/'; os.makedirs(D,exist_ok=True)
Y='Siva1 Siva2 Siva3 Kesit Beton BetonZemin Ic Moloz Moloz2 Ahsap Pas Oluklu Cuval Karo Tugla Asfalt Asfalt2 Toprak Kaldirim Boya'.split()
for a in Y:
    for t in('Renk','Normal'):
        i=Image.open(W+f'ph/{a}_{t}.jpg').convert('RGB'); s=512 if a in('Boya','Cuval','Oluklu','Karo','Ahsap') else 1024; i=i.resize((s,s),Image.LANCZOS) if i.size[0]!=s else i; i.save(D+f'H_{a}_{t}.jpg',quality=88)
for a in('Ali','Gurbet','Terorist1','Terorist2','Rehine1','Rehine2'): Image.open(W+f'doku/{a}.jpg').convert('RGB').resize((2048,2048),Image.LANCZOS).save(D+f'K_{a}_Renk.jpg',quality=90)
for a in('Ali','Gurbet'): Image.open(W+f'doku/{a}_Normal.jpg').convert('RGB').resize((1024,1024),Image.LANCZOS).save(D+f'K_{a}_Normal.jpg',quality=90)
for a,s in(('Tufek',2048),('Tabanca',1024),('Bicak',1024),('Zirhli',2048)):
    Image.open(W+f'doku/{a}_Renk.jpg').convert('RGB').resize((s,s),Image.LANCZOS).save(D+f'K_{a}_Renk.jpg',quality=90); Image.open(W+f'doku/{a}_Normal.jpg').convert('RGB').resize((1024,1024),Image.LANCZOS).save(D+f'K_{a}_Normal.jpg',quality=90)
    m,p=[np.asarray(Image.open(W+f'doku/{a}_{t}.jpg').convert('L').resize((512,512),Image.LANCZOS)) for t in('Metal','Puruz')]; Image.fromarray(np.dstack((m,p,np.zeros_like(m)))).save(D+f'K_{a}_MP.jpg',quality=90)
i=bpy.data.images.load(W+'ph/gok.hdr'); w,h=i.size; a=np.empty(w*h*4,np.float32); i.pixels.foreach_get(a); a=a.reshape(h,w,4)[::-1,:,:3]; g=a.mean(2,keepdims=True); a=g+(a-g)*.5; a=a/(1+a*.35)*1.0; a=np.clip(a,0,1)**(1/2.2); Image.fromarray((a*255).astype('uint8')).save(D+'Gok.jpg',quality=92); print(w,h)
os.makedirs(D+'../Yazi',exist_ok=True); shutil.copy(W+'yazi.ttf',D+'../Yazi/Barlow.ttf'); shutil.copy(W+'yazi_ofl.txt',D+'../../Barlow-OFL.txt')

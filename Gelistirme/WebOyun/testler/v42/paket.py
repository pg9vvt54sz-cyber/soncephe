from PIL import Image; import numpy as np, json
from scipy.ndimage import distance_transform_edt as edt
A=Image.new('RGBA',(1024,256))
for k in range(2):
    a=np.array(Image.open(f'agac/cim_{k}.png').convert('RGBA')).astype(float); al_=a[...,3]; ix=edt(al_<150,return_distances=False,return_indices=True); a[...,:3]=a[ix[0],ix[1],:3]; a[...,3]=np.clip(al_*1.5,0,255); A.paste(Image.fromarray(a.astype('u1')),(512*k,0))
A.save('tasarim/d/cimen.webp',quality=88,exact=True)
B=b'';M={}
for n in ('mese','cinar','koknar'):
    z=np.load(f'agac/{n}_ag.npz')
    for L in '01':
        V,N,U=z['p'+L],z['n'+L],z['u'+L]; M[n+L]=[len(B),len(V)]; B+=np.concatenate([V,N,U],1).astype('<f4').tobytes()
open('tasarim/d/agac.bin','wb').write(B); json.dump(M,open('tasarim/d/agac.json','w')); print(M)

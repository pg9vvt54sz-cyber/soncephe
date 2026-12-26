# (91) desenli araç boyası → düz tek renk: boyalı yerler renk ve doygunluktan bulunur, gölge ve ek yerleri kalır. python sade91.py girdi_klasoru cikti_klasoru   (girdi: dok_<ad>.png, oyunun dokusu)
import sys,numpy as np; from PIL import Image; from scipy import ndimage as nd
G,C=sys.argv[1:3]
def hsv(a): mx=a.max(2); mn=a.min(2); d=mx-mn; s=d/np.maximum(mx,1e-4); r,g,b=a[...,0],a[...,1],a[...,2]; dd=np.maximum(d,1e-5); h=np.where(mx==r,((g-b)/dd)%6,np.where(mx==g,(b-r)/dd+2,(r-g)/dd+4))*60; return h,s,mx
# ad: renk (sRGB), boya mı (h,s,v), dolgu (desenin içinde kalan açık yerler)
T={'Uaz':((92,98,66),lambda h,s,v:(h>12)&(h<68)&(s>.5)&(v>.40)|(h>=60)&(h<150)&(s>.35)&(v>.27)|(h>40)&(h<70)&(s>.25)&(v>.6),lambda h,s,v:(v>.30)&(s>.12)|(v>.5),12),
 'HiperAraba':((22,52,168),lambda h,s,v:(h>205)&(h<250)&(s>.42)&(v>.22),lambda h,s,v:(h>195)&(h<262)&(s>.16)|(v>.86),5),
 'UstuAcikBuz':((52,120,196),lambda h,s,v:(h>190)&(h<240)&(s>.30)&(v>.45)|(h>185)&(h<245)&(s>.05)&(v>.78),lambda h,s,v:(v>.68)&(s<.3)|(h>185)&(h<250)&(v>.42),20),
 'UstuAcikGun':((214,92,30),lambda h,s,v:((h<42)|(h>225))&(s>.28)&(v>.50)|(h>235)&(h<350)&(s>.3)&(v>.16)|((h<40)|(h>225))&(s>.05)&(v>.82),lambda h,s,v:(v>.68)&(s<.35)|((h<48)|(h>220))&(v>.16)&(s>.14),16)}
for ad,(renk,boya,dol,r) in T.items():
    a=np.asarray(Image.open(f'{G}/dok_{ad}.png').convert('RGB')).astype(float)/255; h,s,v=hsv(a); m=nd.binary_opening(boya(h,s,v),iterations=1); k=nd.generate_binary_structure(2,1); m2=nd.binary_closing(np.pad(m,20),k,iterations=r)[20:-20,20:-20]&dol(h,s,v)|m
    m2=nd.binary_dilation(m2,iterations=1)&(dol(h,s,v)|m2); w=nd.gaussian_filter(m2.astype(float),.8); L=a@[.3,.59,.11]; t=nd.gaussian_filter(L*m2,6)/np.maximum(nd.gaussian_filter(m2.astype(float),6),1e-3)
    d=np.clip(L/np.maximum(t,.05),.72,1.12); d=1+(d-1)*(.55 if ad=='Uaz' else .3); c=np.array(renk)/255*d[...,None]; d=np.where(L<.35,np.maximum(d,.9),d) if ad=='UstuAcikGun' else d; c=np.array(renk)/255*d[...,None]; o=a*(1-w[...,None])+c*w[...,None]
    Image.fromarray((np.clip(o,0,1)*255).round().astype('uint8')).save(f'{C}/{ad}_r.png'); print(ad,'boyalı %',round(m2.mean()*100,1))

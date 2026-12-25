exec(open('yuk.py').read()); from PIL import Image
print(H.min(),H.max(),'su%',(H<0).mean()*100,'<2.6',(H<2.6).mean()*100,len(u),2*NN+4*MN*MN)
for ad,e in dict(kuzey=H[0],guney=H[-1],bati=H[:,0],dogu=H[:,-1]).items(): print(ad,'su payi',(e<0).mean().round(2),'min',e.min(),'maks',e.max())
im=np.zeros((N,N,3),np.uint8); g=np.clip(H*2.2+40,0,255); im[...,0]=g; im[...,1]=g*.85; im[...,2]=g*.6; im[H<0]=[30,70,140]; im[(H>=0)&(H<2.6)]=[230,210,150]
P=lambda x,z:(int((x+1000)/2),int((z+1000)/2))
from collections import Counter
c=Counter()
for e in J['ESYA']:
    ad=J['ESAD'][e[0]]; i,j=P(e[1],e[2])
    if H[min(j,N-1),min(i,N-1)]<3.5: c[ad]+=1; im[max(0,j-2):j+3,max(0,i-2):i+3]=[255,0,0]
print('kiyida esya',c)
for u0 in J['UCURUM']: i,j=P(u0[1],u0[2]); im[max(0,j-1):j+2,max(0,i-1):i+2]=[255,0,255]
print('ucurum',len(J['UCURUM'])); print('YOL en alcak',min(H[P(*p)[1],P(*p)[0]] for y in J['YOL'] for p in y['L']))
for ad in ('ARAC','GAN'): print(ad,sum(1 for a in J[ad] if (H[P(a[1],a[2])[1],P(a[1],a[2])[0]] if ad=='ARAC' else H[P(a[0],a[2])[1],P(a[0],a[2])[0]])<2.6),len(J[ad]))
print(J['YER'])
Image.fromarray(im).save('../g/harita0.png')

# son işlem: renk canlılığı + 2400x1453 + webp (≤345 KB).  webp.py <png> <webp> [keskinlik]
import sys,os; from PIL import Image,ImageEnhance,ImageFilter; import numpy as np
a=Image.open(sys.argv[1]).convert('RGB').resize((2400,1453),Image.LANCZOS)
if len(sys.argv)>3: a=a.filter(ImageFilter.UnsharpMask(1.6,80,2))
x=np.asarray(a,np.float32)/255
Y=np.arange(1453,dtype=np.float32)[:,None]/1453*1190-150 # tasarım satırı
r=lambda a,b: np.clip((Y-a)/(b-a),0,1)
b=np.clip((x[...,2]-x[...,0]-.10)*3.5,0,1)*(1-r(455,470)) # yalnız dışarının mavisi
den=(b*r(254,262))[...,None]; gok=(b*(1-r(254,262)))[...,None]; ic=(r(462,480)*np.ones_like(b))[...,None]
x=np.clip((x-.012)*1.06,0,1)**.95
x=x*(1-den*np.array([.50,.19,.17],np.float32)) # deniz daha koyu ve mavi
x=x*(1-gok*np.array([.30,.08,-.04],np.float32))
g=x.mean(2,keepdims=True); x=g+(x-g)*(1.22-.22*ic); x=np.clip(x,0,1); x=x+(.20+.16*ic)*x*(1-x)*(2*x-1)
a=Image.fromarray((np.clip(x,0,1)*255).astype('uint8'))
for q in range(90,50,-3):
    a.save(sys.argv[2],quality=q,method=6)
    if os.path.getsize(sys.argv[2])<=345*1024: print(q,os.path.getsize(sys.argv[2])); break

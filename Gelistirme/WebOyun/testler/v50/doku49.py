# kullanıcının verdiği 3x3 doku sayfasından oyun dokuları: kenarları birbirine uydurulur (döşenebilir), 512 px, normal haritası parlaklıktan
import numpy as np
from PIL import Image, ImageFilter
S='/tmp/claude-0/s/063057783081/scratchpad/'; HD=S+'web/site/harita/d/'; ID=S+'web/site/img/d/'
im=np.asarray(Image.open('/root/.claude/uploads/a5c97f65-7a67-534c-9e37-8c900ebd1c8c/bda6e6d2-image.png').convert('RGB')).astype(np.float32)
AD=['siva','cati','tas','cim','asfalt','beton','kaya','metal','tahta']; T={}
def dik(t,k):
    t=t.copy()
    for ax in (0,1):
        u=np.moveaxis(t,ax,0); d=(u[0]-u[-1])/2; d=np.stack([np.convolve(np.pad(d[:,c],2,mode='wrap'),np.ones(5)/5,'valid') for c in range(3)],1)
        for i in range(k): w=.5+.5*np.cos(np.pi*i/k); u[i]-=d*w; u[-1-i]+=d*w
    return np.clip(t,0,255)
def karis(t,k): # dağınık dokular: bindirip erit
    for ax in (0,1):
        u=np.moveaxis(t,ax,0); W=u.shape[0]-k; o=u[:W].copy(); w=(np.arange(k)/k)[:,None,None]; w=w*w*(3-2*w); o[:k]=u[:k]*w+u[W:W+k]*(1-w); t=np.moveaxis(o,0,ax)
    return t
for n,ad in enumerate(AD):
    j,i=divmod(n,3); t=im[j*418+1:(j+1)*418-1,i*418+1:(i+1)*418-1]
    t=karis(t,44) if ad in('siva','cim','asfalt','kaya','metal') else karis(t,16) if ad=='tas' else dik(t,10)
    if ad in('siva','cim','asfalt','beton'): # geniş parlaklık farkını azalt: uzaktan döşeme belli olmasın
        g=Image.fromarray(np.uint8(np.tile(t,(3,3,1)))).resize((96,96),Image.BOX).filter(ImageFilter.GaussianBlur(7)).resize((t.shape[1]*3,t.shape[0]*3),Image.BICUBIC); g=np.asarray(g).astype(np.float32)[t.shape[0]:2*t.shape[0],t.shape[1]:2*t.shape[1]]; t=np.clip(t*(1+.7*(t.mean((0,1))/np.maximum(g,8)-1)),0,255)
    b=np.pad(t,((40,40),(40,40),(0,0)),mode='wrap'); r=512/t.shape[0]; B=Image.fromarray(np.uint8(b)).resize((round(b.shape[1]*r),round(b.shape[0]*r)),Image.LANCZOS).filter(ImageFilter.UnsharpMask(1.2,55,2)); q=round(40*r); T[ad]=B.crop((q,q,q+512,q+512))
def nor(m,k):
    g=np.asarray(m.convert('L').filter(ImageFilter.GaussianBlur(1.1))).astype(np.float32)/255; dx=(np.roll(g,-1,1)-np.roll(g,1,1))*k; dy=(np.roll(g,-1,0)-np.roll(g,1,0))*k; l=np.sqrt(dx*dx+dy*dy+1); return Image.fromarray(np.uint8(np.stack([(-dx/l*.5+.5)*255,(dy/l*.5+.5)*255,(1/l*.5+.5)*255],2)))
for ad in AD: T[ad].save(HD+ad+'_d.jpg',quality=88,optimize=True)
for ad,k in (('siva',2.6),('tas',3.2),('beton',2)): nor(T[ad],k).save(HD+ad+'_n.jpg',quality=86,optimize=True)
for ad,e in (('siva','siva'),('cati','cati'),('zemin_cim','cim'),('beton','beton')): T[e].save(ID+ad+'.jpg',quality=88,optimize=True)
K=Image.new('RGB',(9*200,400))
for n,ad in enumerate(AD): K.paste(Image.fromarray(np.tile(np.asarray(T[ad]),(2,2,1))).resize((200,200)),(n*200,0)); K.paste(T[ad].resize((200,200)),(n*200,200))
K.save(S+'v50/g/yenidoku.jpg',quality=88)
for ad in AD: print(ad,np.asarray(T[ad]).mean((0,1)).round())

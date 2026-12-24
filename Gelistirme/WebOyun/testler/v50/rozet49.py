# kullanıcının 2x2 rozet sayfası → rozet.webp/rozetb.webp hücreleri (elmas 4, taç 5, as 6, fatih 9) + 3B görünüm için rozet4.webp
import numpy as np
from PIL import Image
from scipy import ndimage as N
S='/tmp/claude-0/s/063057783081/scratchpad/'; D=S+'web/site/img/rutbe/'; Y=S+'v50/yedek/rutbe/'
m=np.asarray(Image.open('/root/.claude/uploads/a5c97f65-7a67-534c-9e37-8c900ebd1c8c/bed5ad31-image.png').convert('RGBA')).astype(np.float32)
R=[]
for i in range(4):
    j,k=divmod(i,2); q=m[j*627:(j+1)*627,k*627:(k+1)*627].copy(); a=np.clip((q[...,3]-60)/(225-60),0,1)
    L,n=N.label(a>.2); b=N.sum(a>.2,L,range(1,n+1)); t=1+int(np.argmax(b)); a*=N.binary_dilation(L==t,iterations=2)
    # kenarda saydam pikselin bozuk rengi yerine en yakın dolu pikselin rengi
    I=N.distance_transform_edt(a<.95,return_distances=False,return_indices=True); r=q[...,:3][I[0],I[1]]; w=a[...,None]; r=np.where(w>=.95,q[...,:3],r)
    y,x=np.where(a>.1); print(['elmas','tac','as','fatih'][i],'parca',n,'kutu',x.min(),x.max(),y.min(),y.max())
    c=np.dstack([r,a*255])[y.min():y.max()+1,x.min():x.max()+1]; R.append(Image.fromarray(np.uint8(np.clip(c,0,255))))
def koy(boy,pay):
    k=Image.new('RGBA',(boy,boy)); 
    return k,boy-2*pay
def olcekle(r,ic):
    o=ic/max(r.size); b=(max(1,round(r.width*o)),max(1,round(r.height*o))); p=np.asarray(r).astype(np.float32); al=p[...,3:]/255; kn=[Image.fromarray(z) for z in np.moveaxis(np.dstack([p[...,:3]*al,p[...,3]]),2,0)]
    z=np.dstack([np.asarray(t.resize(b,Image.LANCZOS)) for t in kn]); A=np.clip(z[...,3:],0,255); return Image.fromarray(np.uint8(np.clip(np.dstack([z[...,:3]/np.maximum(A/255,1/255),A]),0,255)))
for f,h,pay in (('rozet',96,1),('rozetb',320,3)):
    A=Image.open(Y+f+'.webp').convert('RGBA')
    for r,i in zip(R,(4,5,6,9)):
        s=olcekle(r,h-2*pay); x,y=i%5*h,i//5*h; A.paste(Image.new('RGBA',(h,h)),(x,y)); A.paste(s,(x+(h-s.width)//2,y+(h-s.height)//2))
    A.save(D+f+'.webp',quality=90,method=6,exact=False)
B=Image.new('RGBA',(1024,1024))
for i,r in enumerate(R): s=olcekle(r,496); B.paste(s,(i%2*512+(512-s.width)//2,i//2*512+(512-s.height)//2))
B.save(D+'rozet4.webp',quality=88,method=6)
k=Image.new('RGB',(1600,640),(30,34,42)); a=Image.open(D+'rozetb.webp').convert('RGBA'); k.paste(a,(0,0),a); k.save(S+'v50/g/rozetyeni.jpg',quality=88)

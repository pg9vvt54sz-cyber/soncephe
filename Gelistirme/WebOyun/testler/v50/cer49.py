# kullanıcının dört çerçeve görseli → iki atlas: cer4.webp (2x2, 512) ve cer4k.webp (2x2, 160; küçük boylarda Fatih plakası büyütülmüş)
import sys; from PIL import Image, ImageFilter; import numpy as np
S='/tmp/claude-0/s/063057783081/scratchpad/'; O=S+'web/site/img/rutbe/'
# [iç pencere x0,y0,x1,y1] 1254'lük görselde
W={'elmas':(182,205,1072,1095),'tac':(218,275,1036,1068),'ashakimi':(186,200,1070,1056),'fatih':(193,262,1060,1040)}
def temiz(ad):
    a=np.array(Image.open(S+f'v50/ref/cer_{ad}.png').convert('RGBA')).astype(np.float32); al=a[...,3]
    lo,hi=(150,235) if ad=='elmas' else (110,225)
    al=np.clip((al-lo)/(hi-lo),0,1)*255
    # kopuk benekler: yalnız ana gövdeye bağlı bölge kalır
    from scipy.ndimage import label
    L,n=label(al>90); b=np.bincount(L.ravel()); b[0]=0; buyuk=np.isin(L,np.where(b>4000)[0]); from scipy.ndimage import binary_dilation; al*=binary_dilation(buyuk,iterations=3)
    x0,y0,x1,y1=W[ad]; ic=np.zeros_like(al,bool); m=34; ic[y0+m:y1-m,x0+m:x1-m]=True
    a[...,3]=al
    # yarı saydam kenarda renk: en yakın dolu pikselden (siyah/renkli saçak kalmasın)
    from scipy.ndimage import distance_transform_edt
    i=distance_transform_edt(al<235,return_distances=False,return_indices=True); a[...,:3]=a[i[0],i[1],:3]
    return Image.fromarray(a.clip(0,255).astype(np.uint8),'RGBA')
def hucre(im,ad,B,pen=.70):
    # iç pencere hücrenin ortasında ve hep aynı genişlikte: avatar her çerçevede aynı yere oturur
    x0,y0,x1,y1=W[ad]; k=max(x1-x0,y1-y0); s=pen*B*4/k; n=round(1254*s); q=im.resize((n,n),Image.LANCZOS); c=Image.new('RGBA',(B*4,B*4)); c.alpha_composite(q,(0,0)) if 0 else None
    ox=round(B*2-(x0+x1)/2*s); oy=round(B*2-(y0+y1)/2*s); t=Image.new('RGBA',(B*4,B*4)); t.paste(q,(ox,oy)); return t.resize((B,B),Image.LANCZOS),(s/4,ox/4,oy/4)
I={k:temiz(k) for k in W}; SIRA=['elmas','tac','ashakimi','fatih']
b=Image.new('RGBA',(1024,1024)); PEN=.605
for i,k in enumerate(SIRA):
    h,(s,ox,oy)=hucre(I[k],k,512,PEN); b.paste(h,(i%2*512,i//2*512)); bb=h.getbbox(); print(k,'taşma',bb)
    if k=='fatih': print('plaka merkez %',round((628*s+ox)/5.12,2),round((1131*s+oy)/5.12,2),'yük %',round(112*s/5.12,2))
b.save(O+'cer4.webp',quality=90,method=6)

kk=Image.new('RGBA',(384,384))
for i,k in enumerate(SIRA):
    h,(s,ox,oy)=hucre(I[k],k,192,PEN); kk.paste(h,(i%2*192,i//2*192))

kk.save(O+'cer4k.webp',quality=90,method=6)
import os; print(os.path.getsize(O+'cer4.webp')//1024,os.path.getsize(O+'cer4k.webp')//1024,'KB')
Z=Image.new('RGB',(1500,750),(40,60,90)); Z.paste((200,190,170),(750,0,1500,750)); Z.paste(b.resize((740,740)),(0,0),b.resize((740,740))); Z.paste(b.resize((740,740)),(755,0),b.resize((740,740))); Z.save(S+'v50/g/cer4.jpg',quality=88)

# Çanakkale zemin dokuları: Poly Haven CC0. Renk + kabartma (alfa kanalında yükseklik) webp; bir ortak normal
import numpy as np
from PIL import Image, ImageFilter
H='/tmp/claude-0/s/063057783081/scratchpad/v53/zemin/ham/'; C='/tmp/claude-0/s/063057783081/scratchpad/v53/zemin/cikti/'
import os; os.makedirs(C,exist_ok=True)
def rd(a,ek='',L=False): return np.asarray(Image.open(H+a+ek+'.jpg').convert('L' if L else 'RGB')).astype(np.float32)/255
def duz(a,k=.75,r=160): # büyük lekeleri azalt: tekrar göze batmasın
    im=Image.fromarray((a*255).astype(np.uint8)); w=im.size[0]; t=Image.new('RGB',(w*2,w*2)); [t.paste(im,(x*w,y*w)) for x in (0,1) for y in (0,1)]; t=t.crop((w//2,w//2,w//2+w,w//2+w)) if 0 else t
    b=np.asarray(t.filter(ImageFilter.GaussianBlur(r)).crop((w//2,w//2,w//2+w,w//2+w))).astype(np.float32)/255; b=np.roll(b,(w//2,w//2),(0,1)); return np.clip(a*(1-k+k*b.mean((0,1))/np.maximum(b,.05)),0,1)
for ad,k,r,s in [('brown_mud_dry','toprak',1024,1),('dry_ground_rocks','okra',1024,1),('aerial_rocks_02','kaya',1024,1),('rock_boulder_dry','kirec',1024,1)]:
    a=duz(rd(ad)); h=rd(ad,'_h',True); h=(h-np.percentile(h,2))/(np.percentile(h,98)-np.percentile(h,2)); h=np.clip(h,0,1)
    # koyu çukurları hafif belirginleştir (AO)
    a=np.clip(a*(.80+.32*h[...,None]),0,1)
    im=Image.fromarray(np.dstack([a*255,np.clip(h*254+1,1,255)[...,None]]).astype(np.uint8),'RGBA')
    if r!=im.size[0]: im=im.resize((r,r),Image.LANCZOS)
    im.save(C+'z52_'+k+'.webp',quality=80,method=6,exact=True); print(k,im.size,os.path.getsize(C+'z52_'+k+'.webp'),(a.mean((0,1))*255).round())

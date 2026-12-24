# sezon plakası: kullanıcının Fatih çerçevesindeki altıgen plaka, her çerçevenin kendi metal renginde (8 satırlık şerit; sıra CERCEVE ile aynı)
import numpy as np; from PIL import Image, ImageDraw
S='/tmp/claude-0/s/063057783081/scratchpad/'; im=Image.open(S+'v50/ref/cer_fatih.png').convert('RGBA'); K=4
x0,y0,w,h=390,1061,475,158; c=im.crop((x0,y0,x0+w,y0+h)); m=Image.new('L',(w*K,h*K),0); P=[(394,1140),(456.5,1064.5),(799.5,1064.5),(861,1140),(799.5,1215.5),(456.5,1215.5)]; ImageDraw.Draw(m).polygon([((x-x0)*K,(y-y0)*K) for x,y in P],fill=255); m=m.resize((w,h),Image.LANCZOS)
a=np.array(c).astype(np.float32); L=(a[...,:3]*[.3,.59,.11]).sum(2)/255; L=np.clip(L/.86,0,1); al=np.array(m).astype(np.float32)
R={'bronz':('#2a1207','#a85c2a','#ffd8ae'),'gumus':('#1d242b','#93a5b5','#ffffff'),'altin':None,'platin':('#0f2b2f','#5fa9b3','#f0ffff'),'elmas':('#0a2342','#4aa9e6','#f2feff'),'tac':('#23093a','#8f45d8','#f6e2ff'),'ashakim':('#380505','#c62a22','#ffd2a0'),'fatih':None}
hx=lambda s:np.array([int(s[i:i+2],16) for i in (1,3,5)],np.float32); OW,OH=238,79; st=Image.new('RGBA',(OW,OH*len(R)))
for i,(k,r) in enumerate(R.items()):
    p=a.copy()
    if r:
        q=[np.array([4,5,8],np.float32),hx(r[0]),hx(r[1]),hx(r[2])]; X=[0,.18,.60,1]; p[...,:3]=np.stack([np.interp(L,X,[z[j] for z in q]) for j in range(3)],-1)
    ic=np.zeros((h,w),bool); yy,xx=np.mgrid[0:h,0:w]; t=np.clip((yy/h-.2)/.6,0,1)[...,None]; siyah=(L<.09)[...,None]; ton=hx(r[0]) if r else np.array([44,22,2],np.float32); p[...,:3]=np.where(siyah,p[...,:3]*.3+ton*(.25+.55*t),p[...,:3]); p[...,3]=al
    st.paste(Image.fromarray(p.clip(0,255).astype(np.uint8),'RGBA').resize((OW,OH),Image.LANCZOS),(0,OH*i))
st.save(S+'web/site/img/rutbe/plaka.webp',quality=90,method=6); import os; print(st.size,os.path.getsize(S+'web/site/img/rutbe/plaka.webp')//1024,'KB'); print('iç merkez %',(1139-y0)/h, 'iç yük %',112/h)

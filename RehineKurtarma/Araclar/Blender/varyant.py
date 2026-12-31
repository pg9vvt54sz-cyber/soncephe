# Ali/Gurbet dokusundan terorist ve rehine dokusu: her dokunun 3B yeri bulunur, bolge bolge boyanir
import sys; sys.path.insert(0,__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')); from ortak import *
import numpy as np
from PIL import Image, ImageFilter, ImageDraw, ImageFont
bpy.ops.wm.open_mainfile(filepath=W+'kar.blend'); N=2048
def yermap(o):
    me=o.data; me.calc_loop_triangles(); uv=np.empty(len(me.loops)*2); me.uv_layers[0].data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
    co=np.empty(len(me.vertices)*3); me.vertices.foreach_get('co',co); co=co.reshape(-1,3); no=np.empty(len(me.vertices)*3); me.vertices.foreach_get('normal',no); no=no.reshape(-1,3)
    tl=np.empty(len(me.loop_triangles)*3,int); me.loop_triangles.foreach_get('loops',tl); tv=np.empty(len(tl),int); me.loop_triangles.foreach_get('vertices',tv); tl=tl.reshape(-1,3); tv=tv.reshape(-1,3)
    P=np.full((N,N,3),np.nan,np.float32); NM=np.zeros((N,N,3),np.float32); T=uv[tl]*N; T[:,:,1]=N-T[:,:,1]
    for t,v in zip(T,tv):
        x0,y0=np.floor(t.min(0)-1).astype(int); x1,y1=np.ceil(t.max(0)+1).astype(int); x0=max(x0,0);y0=max(y0,0);x1=min(x1,N);y1=min(y1,N)
        if x1<=x0 or y1<=y0: continue
        a,b,c=t; d=(b[0]-a[0])*(c[1]-a[1])-(c[0]-a[0])*(b[1]-a[1])
        if abs(d)<1e-9: continue
        X,Y=np.meshgrid(np.arange(x0,x1)+.5,np.arange(y0,y1)+.5); w1=((X-a[0])*(c[1]-a[1])-(c[0]-a[0])*(Y-a[1]))/d; w2=((b[0]-a[0])*(Y-a[1])-(X-a[0])*(b[1]-a[1]))/d; w0=1-w1-w2; e=-.6/max(abs(d)**.5,1); m=(w0>=e)&(w1>=e)&(w2>=e)
        if not m.any(): continue
        W3=np.stack([w0,w1,w2],-1)[m]; P[y0:y1,x0:x1][m]=W3@co[v]; NM[y0:y1,x0:x1][m]=W3@no[v]
    return P,NM
def taban(o):
    for n in o.active_material.node_tree.nodes:
        if n.type=='BSDF_PRINCIPLED':
            l=n.inputs['Base Color'].links[0].from_node
            while l.type!='TEX_IMAGE': l=[i for i in l.inputs if i.links][0].links[0].from_node
            im=l.image; w,h=im.size; a=np.empty(w*h*4,np.float32); im.pixels.foreach_get(a); return a.reshape(h,w,4)[::-1,:,:3].copy()
def bulan(a,r):
    a=np.nan_to_num(a.astype(np.float32))
    for k in (0,1):
        p=[(0,0)]*a.ndim; p[k]=(r+1,r); c=np.cumsum(np.pad(a,p,mode='edge'),k,dtype=np.float64); n=c.shape[k]; a=((np.take(c,range(2*r+1,n),k)-np.take(c,range(0,n-2*r-1),k))/(2*r+1)).astype(np.float32)
    return a
def genis(m,r): return bulan(m.astype(np.float32),r)>.02
def bayraksiz(A,P):
    r,g,b=A[...,0],A[...,1],A[...,2]; z=P[...,2]
    kir=(r>.38)&(r>g*2.0)&(r>b*1.9)&(z>1.05)&(z<1.56); kir=bulan(kir.astype(np.float32),2)>.35   # govde/kol bayragi
    m=genis(kir,14)&(z>1.0)&(z<1.56)
    # icini cevre rengiyle doldur
    B=A.copy(); w=(~m)&~np.isnan(z); s=A*w[...,None]; 
    for R in (24,60): 
        u=bulan(w.astype(np.float32),R); d=bulan(s,R)/np.maximum(u,1e-4)[...,None]; ok=m&(u>.02); 
        if R==24: ilk=ok; B[ok]=d[ok]
        else: k=m&~ilk; B[k]=d[k]
    print('bayrak piksel',int(m.sum())); return B,m
rng=np.random.default_rng(3); GR=bulan(rng.random((N,N)),1); GR=(GR-GR.mean())/GR.std()
def dokuma(): y,x=np.mgrid[:N,:N]; return .5+.5*np.sin(x*1.6)*np.sin(y*1.6)
DK=dokuma()
def boya(A,L,renk,kontrast=.45,m=None,g=.05):
    # aydinlik ayrintisi (kirisik/golge) kalir, desen ezilir
    lb=bulan(L,10); ay=np.clip(lb/np.maximum(np.nanmedian(lb[m]),.02),.45,1.7)**kontrast*np.clip(L/np.maximum(lb,.02),.55,1.5)**.6
    A[m]=np.clip(np.array(renk)[None]*ay[m][:,None]*(1+g*GR[m]*.5+.05*(DK[m]-.5))[:,None],0,1)
def yazi(A,P,NM,metin,x0,x1,z0,z1,renk,arka,on=True):
    F=ImageFont.truetype(W+'yazi.ttf',220); im=Image.new('L',(1000,300)); d=ImageDraw.Draw(im); bb=d.textbbox((0,0),metin,font=F); d.text((500-(bb[2]+bb[0])/2,150-(bb[3]+bb[1])/2),metin,font=F,fill=255); t=np.asarray(im)/255.
    x,z=P[...,0],P[...,2]; yon=NM[...,1]<-.25 if on else NM[...,1]>.25; m=(x>x0)&(x<x1)&(z>z0)&(z<z1)&yon
    u=(x-x0)/(x1-x0) if on else (x1-x)/(x1-x0); u=np.where(m,u,0); v=np.where(m,1-(z-z0)/(z1-z0),0); q=t[np.clip((v*299).astype(int),0,299),np.clip((u*999).astype(int),0,999)]
    A[m]=np.array(arka)*(1-q[m][:,None])*np.clip(.9+.05*GR[m],.6,1.2)[:,None]+np.array(renk)*q[m][:,None]
def kaydet(A,ad): Image.fromarray((np.clip(np.nan_to_num(A),0,1)*255).astype(np.uint8)).save(W+f'doku/{ad}.jpg',quality=93)
for ad in ('Ali','Gurbet'):
    o=bpy.data.objects[ad]; P,NM=yermap(o); A=taban(o); A=A if A.shape[0]==N else np.asarray(Image.fromarray((A*255).astype(np.uint8)).resize((N,N)))/255.
    kaydet(A,ad); L=A@[.3,.59,.11]; x,y,z=P[...,0],P[...,1],P[...,2]; dolu=~np.isnan(z); ax=np.abs(x)
    B,bm=bayraksiz(A,P); L2=B@[.3,.59,.11]; ten=(B[...,0]>B[...,2]*1.35)&(B[...,0]>.42)&(L2>.3)
    el=ax>.70; govde=dolu&(z>1.02)&(z<1.50)&(ax<.21); kol=dolu&(z>1.2)&(z<1.56)&(ax>=.21)&~el; boyun=dolu&(z>=1.47)&(z<1.60)&(ax<.2); bacak=dolu&(z>.27)&(z<=.98)&(ax<.5); kemer=dolu&(z>.94)&(z<1.04)&(ax<.3); bot=dolu&(z<=.27); kafa=dolu&(z>=1.555)&(ax<.2)
    np.savez_compressed(W+f'yer_{ad}.npz',z=z.astype(np.float16),x=x.astype(np.float16),y=y.astype(np.float16))
    if ad=='Ali':
        for vn,kum,pan,yel,mask in(('Terorist1',(.115,.105,.095),(.20,.185,.15),(.085,.078,.066),(.035,.035,.038)),('Terorist2',(.30,.25,.185),(.13,.13,.135),(.15,.125,.09),(.33,.27,.20))):
            C=B.copy(); boya(C,L2,kum,m=kol|(dolu&(z>1.02)&(z<1.56)&(ax<.21)&~govde)); boya(C,L2,yel,.7,m=govde); boya(C,L2,pan,m=bacak); boya(C,L2,(.09,.08,.07),.8,m=kemer); boya(C,L2,(.10,.085,.07),.8,m=bot)
            goz=(z>1.612)&(z<1.662)&(y<-.035)&(ax<.075); ms=(kafa|boyun)&~goz; boya(C,L2*0+.3,mask,.2,m=ms,g=.25)
            # maskede orgu cizgileri
            C[ms]*=(1+.16*np.sin(z[ms]*1500))[:,None]
            pass
            kaydet(C,vn)
        C=B.copy(); boya(C,L2,(.36,.40,.44),m=kol|boyun&~ten); boya(C,L2,(.80,.33,.06),.6,m=govde); boya(C,L2,(.17,.19,.23),m=bacak); boya(C,L2,(.12,.11,.10),.7,m=kemer); boya(C,L2,(.16,.13,.11),.8,m=bot)
        C[kafa]=B[kafa]; yazi(C,P,NM,'YARDIM',-.115,.115,1.30,1.365,(.95,.95,.93),(.30,.10,.02)); yazi(C,P,NM,'YARDIM',-.14,.14,1.27,1.36,(.95,.95,.93),(.30,.10,.02),False); kaydet(C,'Rehine2')
    else:
        C=B.copy(); sac=dolu&(z>1.15)&(L2<.12)&(np.nanmax(B,-1)-np.nanmin(B,-1)<.06)&(ax<.2)
        boya(C,L2,(.55,.50,.42),m=kol|(boyun&~ten&~sac)); boya(C,L2,(.07,.15,.33),.6,m=govde&~sac); boya(C,L2,(.13,.17,.25),m=bacak); boya(C,L2,(.12,.10,.09),.7,m=kemer&~sac); boya(C,L2,(.25,.19,.14),.8,m=bot)
        yazi(C,P,NM,'BASIN',-.09,.09,1.325,1.385,(.95,.95,.95),(.04,.08,.18)); kaydet(C,'Rehine1')

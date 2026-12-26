# (88) üç UAZ (kullanıcının verdiği modeller) → oyunun araç modeli: Govde + dört teker, tek renk/kabartma/pürüz resmi. Paketleyen: paket88.mjs
# kullanım: python uret88.py kabak_klasoru cift_klasoru cikti_klasoru   (ham modeller ve dokular depoya konmaz)
import sys,os,json; sys.dont_write_bytecode=True; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__))); from kaynak88 import fbx; import numpy as np; from PIL import Image
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components as cc
A,B,C=sys.argv[1:4]; OL=.93; a=fbx(A+'/source/UAZ.fbx'); b=fbx(B+'/source/ic/uaz skin.fbx'); D=A+'/textures/mat0_'; E=B+'/textures/'
# ad: (ağ, renk, kabartma, resimdeki yer x,y,boy)
R={'UazKabak':((2048,1024),[(a[0],D+'Diffuse.png',D+'Bump.png',(0,0,1024)),(a[1],D+'Diffuse_0001.png',D+'Bump_0001.png',(1024,0,1024))],-1),'Uaz':((1024,1024),[(b[0],E+'uaz 1 col.png',E+'uaz 1 nor.png',(0,0,1024))],1),'UazUzay':((1536,1024),[(b[1],E+'uaz 2 col.png',E+'uaz 2 mor.png',(0,0,1024)),(b[2],E+'ban uaz 2 col.png',None,(1024,0,512))],1)}
def koseN(p,t,aci=50):
    f=np.cross(p[t[:,1]]-p[t[:,0]],p[t[:,2]]-p[t[:,0]]); ham=np.zeros_like(p); [np.add.at(ham,t[:,k],f) for k in range(3)]; n=ham/np.maximum(1e-12,np.linalg.norm(ham,axis=1))[:,None]; _,i=np.unique(np.round(p,4),axis=0,return_inverse=True); i=i.reshape(-1); s=np.argsort(i); o=n.copy(); c=np.cos(np.radians(aci))
    for G in np.split(s,np.where(np.diff(i[s]))[0]+1):
        if len(G)>1: o[G]=((n[G]@n[G].T)>c)@ham[G]
    return o/np.maximum(1e-12,np.linalg.norm(o,axis=1))[:,None]
for ad,(boy,L,yon) in R.items():
    P=[];U=[];T=[];n0=0; r=Image.new('RGB',boy,(30,30,30)); k=Image.new('RGB',boy,(128,128,255)); m=Image.new('RGB',boy,(255,170,0))
    for q,dr,dn,(x,y,w) in L:
        p=q['p'][:,[1,2,0]]/100
        if q['ad']=='uaz 1': p[:,0]-=(p[:,0].min()+p[:,0].max())/2
        p=p*[yon,1,1]; t=q['t']; uv=q['uv'].copy()
        us=uv[t].mean(1); kay=np.floor(us+1e-6); v=t.ravel(); kk=np.repeat(kay,3,0); c=np.c_[v,kk]; w_,i=np.unique(c,axis=0,return_inverse=True); vi=w_[:,0].astype(int); uv=uv[vi]-w_[:,1:]; p=p[vi]; t=i.reshape(-1,3) # döşenen uv her üçgende 0..1'e çekilir
        tas=((uv<-.02)|(uv>1.02)).any(1).mean(); uv=np.clip(np.c_[uv[:,0],1-uv[:,1]],.0008,.9992); uv=(uv*w+[x,y])/boy; print(' ',ad,q['ad'],len(p),len(t),'taşan uv',round(float(tas),4)); P.append(p);U.append(uv);T.append(t+n0);n0+=len(p)
        im=Image.open(dr).convert('RGB').resize((w,w),Image.LANCZOS); r.paste(im,(x,y)); g=np.asarray(im).astype(float)/255; mx,mn=g.max(2),g.min(2); pr=np.clip(.62+.25*(mx<.16)-.12*((mx-mn)>.25),.45,.92); me=.25*((mx-mn)<.08)*(mx>.35)*(mx<.75); m.paste(Image.fromarray((np.dstack([np.ones_like(pr),pr,me])*255).astype('u1')),(x,y))
        if dn: k.paste(Image.open(dn).convert('RGB').resize((w,w),Image.LANCZOS),(x,y))
    p=np.concatenate(P)*OL; uv=np.concatenate(U); t=np.concatenate(T); u,i=np.unique(np.round(p,4),axis=0,return_inverse=True); tt=i.reshape(-1)[t]; c,l=cc(coo_matrix((np.ones(tt.size),(tt.ravel(),np.roll(tt,1,1).ravel())),(len(u),len(u))),False); grup=np.zeros(c,int); say=[0]*6
    for j in range(c):
        e=u[l==j]; lo,hi=e.min(0),e.max(0); o=(lo+hi)/2; b_=hi-lo
        for g,(x,z) in enumerate(((1,1.5),(-1,1.5),(1,-1.29),(-1,-1.29)),1):
            if abs(o[1]-.42)<.05 and np.hypot(o[2]-z*OL,0)<.09 and x*o[0]>.6 and abs(b_[1]-b_[2])<.09 and .2<b_[1]<.95 and b_[0]<.6: grup[j]=g
        if abs(o[0]-.43)<.08 and 1.3<o[1]<1.56 and .22<o[2]<.5 and max(b_)<.56 and max(b_)>.24: grup[j]=5 # direksiyon: oyunun kendi direksiyonu takılır
    n=koseN(p,t); G=grup[l[tt[:,0]]]; N=[]; yf=p[:,1].min()
    for g,gad in enumerate(('Govde','Teker_OS','Teker_OG','Teker_AS','Teker_AG')):
        s=t[G==g]; v,i=np.unique(s,return_inverse=True); q=p[v]-[0,yf,0]; o=np.zeros(3)
        if g: o=(q.min(0)+q.max(0))/2; o[0]=np.sign(o[0])*.77
        N.append(dict(ad=gad,o=o.round(4).tolist(),p=(q-o).ravel().round(5).tolist(),n=n[v].ravel().round(4).tolist(),uv=uv[v].ravel().round(6).tolist(),t=i.reshape(-1).tolist())); print('   ',gad,len(s),o.round(3))
    print(ad,'boy',np.ptp(p,axis=0).round(3),'direksiyon üçgeni',int((G==5).sum())); os.makedirs(C,exist_ok=True); json.dump(N,open(f'{C}/{ad}.json','w')); r.save(f'{C}/{ad}_r.png'); k.resize((boy[0]//2,boy[1]//2),Image.LANCZOS).save(f'{C}/{ad}_n.png'); m.resize((boy[0]//4,boy[1]//4),Image.BOX).save(f'{C}/{ad}_m.png')

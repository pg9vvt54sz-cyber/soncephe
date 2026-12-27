from yat import *; import time,json; from js_ import J
tm=time.time(); G_={}; CB,CG=pickle.load(open('com.pkl','rb'))
def Rl_of(q,h):  # motor klibi (yerel, kalça ebeveynli) → dünya kalça
    r=R.from_quat(np.asarray(q).reshape(-1,4)).as_matrix().reshape(len(q),NB,3,3); r[:,0]=A.parG['Hips'].as_matrix()@r[:,0]; return r,np.asarray(h)
def koy(ad,o,T,c,**k): G_[ad]=dict(Rl=o[0],h=o[1],P=o[2],T=T,c=c,**k); print(ad.ljust(9),o[3],round(time.time()-tm),'sn',flush=True)
def bekle(ad,f,t0,t1,n,T,bas=16,kat=1):
    k=yatik(f,t0,t1); p,y=gorunum(k); donusle(k,Yd(np.full(k.n,-y.mean()))); s=ornek(k,np.linspace(0,k.n-1,n+1)); w=(np.arange(n+1)/n-.5)[:,None]; D={}
    for b in BONES: D[b]=(R.from_rotvec(w*(s.D[b][0]*s.D[b][-1].inv()).as_rotvec())*s.D[b])[np.arange(n)]
    if kat!=1:
        for b in('Spine','Chest','UpperChest','Neck','Head'): m=D[b].mean(); D[b]=R.from_rotvec((D[b]*m.inv()).as_rotvec()*kat)*m
    h=(s.h+w*(s.h[0]-s.h[-1]))[:n]; bas_kaldir(D,bas); h=h-h.mean(0)*[1,0,1]+[0,0,HZ]; q={b:D[b]*A.T[b] for b in BONES}; Rl=yer_(q); _,P=fkj(jn.array(Rl),jn.array(h)); P=np.asarray(P); K=P[:,AZ].mean(0); H=np.tile(K,(n,1,1))
    H[:,[0,1],0]=np.maximum(H[:,[0,1],0],[.24*M,.08*M]); H[:,[2,3],0]=np.minimum(H[:,[2,3],0],[-.24*M,-.08*M]); H[:,[4,6],0]=[.17*M,-.17*M]; H[:,[5,7],0]=[.2*M,-.2*M]
    H[:,[0,2],2]=.52*M; H[:,[1,3],2]=.80*M; W=np.tile([1.,.8,1,.8,.6,.6,.6,.6],(n,1)); T_=np.zeros((n,8)); T_[:,[0,1,2,3,4,6]]=1
    o=coz(Rl,h,T_,np.zeros((n,3)),hed=H,hedw=W,karin=np.full(n,.02*M),tur=500,poz=.5); koy(ad,o,T,np.ones(n)*0,dongu=True)
bekle('YatBek',D1+'A9_LieDown.bvh',1,7,24,4.6); bekle('YatNef',D1+'A9_LieDown.bvh',2,7.5,24,3.6,kat=1.6)
Y0=G_['YatBek']; 
def rkar(A_,B_,w): # yerel dönüşleri karıştır: A→B
    a=R.from_matrix(A_.reshape(-1,3,3)); b=R.from_matrix(B_.reshape(-1,3,3)); w=np.repeat(w,NB)[:,None]; return (a*R.from_rotvec((a.inv()*b).as_rotvec()*w)).as_matrix().reshape(A_.shape)
yk=lambda x:np.clip(x,0,1)**2*(3-2*np.clip(x,0,1))
def gec(ad,f,t0,t1,n,T,bas,son,on=None,ust=(.25,.3)):
    "kayıt → oyun: baş ve son karesi oyunun duruşlarına oturur; her uzuv yer payını kayıtta hareket ederken alır (basarken kaymaz)"
    k=yatik(f,t0,t1); p,y=gorunum(k); e=y[-6:].mean() if 'ToLie' in f else y[:6].mean(); donusle(k,Yd(np.full(k.n,-e))); s=ornek(k,np.linspace(0,k.n-1,n)); q={b:s.D[b]*A.T[b] for b in BONES}; Rl=yer_(q); h=s.h.copy(); t=np.arange(n)/(n-1)
    R0b,h0b=bas; R1,h1=son; _,Pb=fkj(jn.array(R0b[None]),jn.array(h0b[None])); _,Ps=fkj(jn.array(R1[None]),jn.array(h1[None])); Pb=np.asarray(Pb)[0]; Ps=np.asarray(Ps)[0]; _,P=fkj(jn.array(Rl),jn.array(h)); P=np.asarray(P)
    def tas(x,a,b):
        v=np.r_[0,np.linalg.norm(np.diff(x[:,[0,2]],axis=0),axis=1)]; v=np.convolve(v,[.25,.5,.25],'same'); v=np.maximum(v-.25*v.max(),0)+1e-5; c=np.cumsum(v); c=(c-c[0])/(c[-1]-c[0]); return x+(1-c)[:,None]*(a-x[0])+c[:,None]*(b-x[-1])
    H=np.stack([tas(P[:,b],Pb[b],Ps[b]) for b in AZ],1); hh=tas(h,h0b,h1); wa=yk(1-t/ust[0]); wb=yk((t-1+ust[1])/ust[1]); Rr=rkar(rkar(Rl,np.repeat(R0b[None],n,0),wa),np.repeat(R1[None],n,0),wb)
    sab=np.zeros(n); sab[0]=sab[-1]=1; hh[0]=h0b; hh[-1]=h1; H[0]=Pb[AZ]; H[-1]=Ps[AZ]
    v=np.linalg.norm(np.gradient(H,axis=0)[...,[0,2]],axis=-1)*(n-1)/T/M; yv=H[...,1]/M; esik=np.array([.13,.12,.13,.12,.13,.24,.13,.24]); tem=1/(1+np.exp((v-.45)/.1))/(1+np.exp((yv-esik-.03)/.012))
    kar=np.full(n,2.); o=coz(Rr,hh,tem,np.zeros((n,3)),hed=H,hedw=np.tile([.5,.7,.5,.7,.7,1.,.7,1.],(n,1)),dongu=False,karin=kar,sab=sab,tur=500,poz=.6,ayw=0.); y_=o[1][:,1]; c=np.clip((y_-y_[-1])/(y_[0]-y_[-1]) if 'ToLie' in f else (y_-y_[0])/(y_[-1]-y_[0]),0,1); koy(ad,o,T,c)
cb=Rl_of(CG['ComBekle']['q'][:1],CG['ComBekle']['h'][:1]); cb=(cb[0][0],cb[1][0]); y0=(Y0['Rl'][0],Y0['h'][0]); st=Rl_of(CG['Comel']['q'][:1],CG['Comel']['h'][:1]); st=(st[0][0],st[1][0])
gec('YatCom',D2+'A8_CrouchToLie.bvh',1.45,3.3,28,.85,cb,y0)
gec('YatDik',D2+'A8_CrouchToLie.bvh',1.2,3.3,34,1.05,st,y0,ust=(.42,.3))
gec('KalkCom',D2+'A10_LieToCrouch.bvh',.85,3.1,28,.85,y0,cb,ust=(.2,.35))
gec('KalkDik',D2+'A10_LieToCrouch.bvh',.85,3.1,34,1.05,y0,st,ust=(.17,.45))
pickle.dump(G_,open('yat3.pkl','wb')); json.dump([g for n,b in G_.items() for g in(J(b['Rl'],b['h'],n),J(b['Rl'],b['h'],n+' yan'))],open('g/yat3.json','w'))

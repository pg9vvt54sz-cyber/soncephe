# RP100 kıyafeti: pişmiş ağ (kiyafet.py) → kemik ağırlıkları → uzaklık kademeleri → yedi karakterin dinlenme duruşuna oturtma → img/rp/kiyafet_kralice*.bin
# kullanım: MO=<meshoptimizer klasörü> python kiyafet_giy.py <pis.npz> <web kökü> <çalışma klasörü>
import sys,os,json,struct,subprocess; sys.dont_write_bytecode=True; NPZ,WEB,IS=sys.argv[1:4]; BU=os.path.dirname(os.path.abspath(__file__)); sys.path[:0]=[BU,os.path.join(BU,'../Kostum86')]; sys.argv=['x','x','x','x',WEB,IS]
import numpy as np, uret86 as U; from uret86 import ss,KEMIK,NO,dort,oturt,iskelet,KARLAR
K=1/914.; M=lambda x,y,z:np.array([(x-510)*K,(1465-y)*K,z*K]); SAG={'Shoulder':(478,112,-22),'UpperArm':(362,158,-6),'LowerArm':(312,345,-5),'Hand':(249,558,1),'UpperLeg':(424,545,-4),'LowerLeg':(394,905,3),'Foot':(341,1362,-20),'Toes':(337,1430,58)}
SOL={'Shoulder':(542,112,-22),'UpperArm':(655,158,-6),'LowerArm':(705,345,-5),'Hand':(768,558,1),'UpperLeg':(593,545,-4),'LowerLeg':(613,905,3),'Foot':(620,1362,-20),'Toes':(648,1430,53)}
for k,y,z in(('Hips',500,-8),('Spine',440,-8),('Chest',340,-10),('UpperChest',230,-12),('Neck',95,-12),('Head',45,-4)): U.KS[k]=U.ORTA[k]=M(510,y,z)
eski={y+k:U.KS[y+k].copy() for y in('Left_','Right_') for k in('Hand',)}
for y,L in(('Left_',SOL),('Right_',SAG)):
    for k,v in L.items(): U.KS[y+k]=M(*v)
    for a in U.PAR:
        for b in U.BOG: U.KS[y+a+b]=U.KS[y+a+b]-eski[y+'Hand']+U.KS[y+'Hand']
def agirlik(p,tur):
    """p: metre; tur: 0 gövde, 1 kol, 2 bacak, 3 bot, 210 kapüşon"""
    W=np.zeros((len(p),len(KEMIK))); x,y,z=p.T; X=np.abs(x); sol=x>0; tur=np.broadcast_to(tur,len(p))
    O=np.zeros((len(p),6)); O[:,0]=1
    for i,(e,w) in enumerate(((1.10,.06),(1.19,.05),(1.30,.06),(1.485,.035),(1.565,.02))): t=ss(e-w,e+w,y); O[:,i+1]=O[:,i]*t; O[:,i]*=1-t
    h=tur==210; O[h]=0; t=ss(1.42,1.52,y)*ss(.20,.03,X); O[h,3]=(1-.45*t)[h]; O[h,4]=(.45*t)[h]
    govde=(tur==0)|h; kol=tur==1
    omz=np.where(govde,.75*ss(.05,.14,X)*ss(1.33,1.43,y),0); ust=np.where(tur==0,.50*ss(.115,.17,X)*ss(1.30,1.40,y),np.where(h,.12*ss(.12,.17,X),0))
    B={}
    for yn,sec in(('Left_',sol),('Right_',~sol)):
        T=lambda k:U.KS[yn+k]; du=lambda a,b:(T(b)-T(a))/np.linalg.norm(T(b)-T(a)); d1=du('UpperArm','LowerArm'); d2=du('LowerArm','Hand'); m=sec&govde; W[m,NO[yn+'Shoulder']]=(omz*(1-ust))[m]; W[m,NO[yn+'UpperArm']]=ust[m]; W[m,:6]=O[m]*((1-omz)*(1-ust))[m,None]
        m=sec&kol; q=p[m]; s=(q-T('UpperArm'))@d1; a=.42+.58*ss(-.035,.075,s); dr=(d1+d2)/np.linalg.norm(d1+d2); di=ss(-.05,.05,(q-T('LowerArm'))@dr); bl=.35*ss(-.02,.03,(q-T('Hand'))@d2); W[m,NO[yn+'UpperArm']]=a*(1-di); W[m,NO[yn+'LowerArm']]=a*di*(1-bl); W[m,NO[yn+'Hand']]=a*di*bl; W[m,NO[yn+'Shoulder']]=(1-a)*.7; W[m,NO['UpperChest']]=(1-a)*.3
    # bacaklar: kalça gövdesinin altı ve paçalar
    by=.985+.22*np.abs(X-.1); bac=np.where((tur==2)|(tur==3),1,1.)*(1-ss(by-.09,by+.055,y)); bac=np.where((tur==0)|(tur==2),bac,np.where(tur==3,1,0)); pay=ss(-.03,.03,x); pay=np.where(tur==2,np.where(p[:,1]<.86,np.where(sol,1,0),pay),np.where(tur==3,np.where(sol,1,0),pay))
    diz=1-ss(.555,.672,y); ayk=np.where(tur==3,1-ss(.115,.185,y+.10*np.clip(z,0,.2)*0),0); ucu=ss(.035,.085,z)*ayk; m=(tur==2)|(tur==3); W[m]=0; W[m,:6]=O[m]; W[m,2:6]=0; W[m,0]+=1-O[m,:2].sum(1); W*=(1-bac)[:,None]
    for yn,py in(('Left_',pay),('Right_',1-pay)): W[:,NO[yn+'UpperLeg']]+=bac*py*(1-diz); W[:,NO[yn+'LowerLeg']]+=bac*py*diz*(1-ayk); W[:,NO[yn+'Foot']]+=bac*py*diz*ayk*(1-ucu); W[:,NO[yn+'Toes']]+=bac*py*diz*ucu
    return W/W.sum(1,keepdims=True)
Z=np.load(NPZ); P,N,C,MM,S,UV,T=[Z[k] for k in 'PNCMSUT']; RIJ=json.load(open(NPZ+'.json')); no=np.round(S[:,2]*255).astype(int); W=np.zeros((len(P),len(KEMIK))); SAL=np.zeros((len(P),4)); kum=np.zeros(len(P),bool)
for n in np.unique(no):
    m=no==n
    if n in(0,1,2,3,210): W[m]=agirlik(P[m],n)
    else:
        r=RIJ[n-10]
        if isinstance(r,dict):
            w=np.zeros(len(KEMIK)); [w.__setitem__(NO[k],v) for k,v in r.items()]; W[m]=w
            if r.get('Hips')==.55: f=np.clip(S[m,0]/.5,0,1); h=np.clip((1465-478)*K-P[m,1],0,.8); W[m]=0; W[m,0]=1; kum[m]=True; SAL[m]=np.stack([.5*f,h/.8,ss(.05,.16,h),.4*f],1) # kuşak: kumaş gibi sarkar, bacağa değer
        else: W[m]=agirlik(M(*r[1:4])[None],r[4])[0]
i,a=dort(W); Wd=np.zeros_like(W); [np.add.at(Wd,(np.arange(len(P)),i[:,k]),a[:,k]/255) for k in range(4)]
from rpm import sade; O=np.c_[N*.25,C*.5,MM*.3,UV*1.5]; L=sade(P,O,T,[[.62,.004],[.24,.014],[.085,.04],[.03,.1]]); print('üçgen',[len(t) for t in L])
o=np.concatenate([t.reshape(-1) for t in L]); _,ilk=np.unique(o,return_index=True); sira=o[np.sort(ilk)]; yeni=np.full(len(P),-1); yeni[sira]=np.arange(len(sira)); P,N,C,MM,S,UV,Wd,SAL,kum,i,a=[q[sira] for q in(P,N,C,MM,S,UV,Wd,SAL,kum,i,a)]; L=[yeni[t] for t in L]; n=len(P)
def yazd(yol,h,D):
    b=b''; h=dict(h,n=n,d=[])
    for ad,t,q in D: b+=b'\0'*(-len(b)%4); q=np.asarray(q); h['d'].append([ad,t,len(b),q.size]); b+=q.astype({'u2':'<u2','u1':'u1','i1':'i1'}[t]).tobytes()
    j=json.dumps(h,separators=(',',':')).encode(); j+=b' '*(-len(j)%4); open(yol,'wb').write(struct.pack('<I',len(j))+j+b); return os.path.getsize(yol)//1024
by=lambda q:np.round(np.clip(q,0,1)*255); K_=WEB+'/img/rp/kiyafet_kralice'
print('ortak',n,yazd(K_+'.bin',dict(k=KEMIK,bac=[.098,.082,.074]),[('c','u1',np.c_[by(C),np.round(S[:,3])]),('m','u1',by(MM)),('s','u1',by(np.c_[np.zeros((n,3)),S[:,4]])),('u','u2',np.round(np.clip(UV,0,1)*65535)),('ki','u1',i),('ka','u1',a),('ks','u1',by(SAL))]+[('i%d'%k,'u2',t) for k,t in enumerate(L)]),'KB')
for kar in KARLAR:
    p,nr,g=oturt(P,N,Wd,iskelet(kar),kum); lo=p.min(0); en=np.ptp(p,0); b=yazd(f'{K_}_{kar}.bin',dict(lo=lo.round(6).tolist(),en=en.round(6).tolist()),[('p','u2',np.round((p-lo)/en*65535)),('n','i1',np.round(np.c_[nr,np.zeros(n)]*127))]); print(kar,'g %.3f'%g,'boy',lo[1].round(3),(lo+en)[1].round(3),'en',(lo+en)[0].round(3),b,'KB')

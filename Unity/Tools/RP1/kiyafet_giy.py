# RP100 kıyafeti: pişmiş ağ (kiyafet.py) → kemik ağırlıkları → uzaklık kademeleri → yedi karakterin dinlenme duruşuna oturtma → img/rp/kiyafet_kralice*.bin
# kullanım: MO=<meshoptimizer klasörü> python kiyafet_giy.py <pis.npz> <web kökü> <çalışma klasörü>
import sys,os,json,struct,subprocess; sys.dont_write_bytecode=True; NPZ,WEB,IS=sys.argv[1:4]; BU=os.path.dirname(os.path.abspath(__file__)); sys.path[:0]=[BU,os.path.join(BU,'../Kostum86')]; sys.argv=['x','x','x','x',WEB,IS]
import numpy as np, uret86 as U; from uret86 import ss,KEMIK,NO,dort,oturt,iskelet,KARLAR
K=1/914.; M=lambda x,y,z:np.array([(x-510)*K,(1465-y)*K,z*K]); SAG={'Shoulder':(478,112,-22),'UpperArm':(362,158,-6),'LowerArm':(312,345,-5),'Hand':(249,558,1),'UpperLeg':(424,545,-4),'LowerLeg':(394,905,3),'Foot':(341,1362,-20),'Toes':(337,1430,58)}
SOL={'Shoulder':(542,112,-22),'UpperArm':(655,158,-6),'LowerArm':(705,345,-5),'Hand':(768,558,1),'UpperLeg':(593,545,-4),'LowerLeg':(613,905,3),'Foot':(620,1362,-20),'Toes':(648,1430,53)}
import giy_ortak as GO; from giy_ortak import agirlik,yazd; GO.eklem({k:M(*v) for k,v in SAG.items()},{k:M(*v) for k,v in SOL.items()})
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
by=lambda q:np.round(np.clip(q,0,1)*255); K_=WEB+'/img/rp/kiyafet_kralice'
print('ortak',n,yazd(K_+'.bin',dict(k=KEMIK,bac=[.098,.082,.074]),n,[('c','u1',np.c_[by(C),np.round(S[:,3])]),('m','u1',by(MM)),('s','u1',by(np.c_[np.zeros((n,3)),S[:,4]])),('u','u2',np.round(np.clip(UV,0,1)*65535)),('ki','u1',i),('ka','u1',a),('ks','u1',by(SAL))]+[('i%d'%k,'u2',t) for k,t in enumerate(L)]),'KB')
for kar in KARLAR:
    p,nr,g=oturt(P,N,Wd,iskelet(kar),kum); lo=p.min(0); en=np.ptp(p,0); b=yazd(f'{K_}_{kar}.bin',dict(lo=lo.round(6).tolist(),en=en.round(6).tolist()),n,[('p','u2',np.round((p-lo)/en*65535)),('n','i1',np.round(np.c_[nr,np.zeros(n)]*127))]); print(kar,'g %.3f'%g,'boy',lo[1].round(3),(lo+en)[1].round(3),'en',(lo+en)[0].round(3),b,'KB')

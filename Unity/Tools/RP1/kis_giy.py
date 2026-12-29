# Buz Perisi kıyafeti: pişmiş ağ (kis.py) → kemik ağırlıkları → uzaklık kademeleri → yedi karaktere oturtma → img/rp/kiyafet_buzperisi*.bin
# kullanım: MO=<meshoptimizer klasörü> python kis_giy.py <pis.npz> <web kökü> <çalışma klasörü>
import sys,os,json; sys.dont_write_bytecode=True; NPZ,WEB,IS=sys.argv[1:4]; BU=os.path.dirname(os.path.abspath(__file__)); sys.path[:0]=[BU,os.path.join(BU,'../Kostum86')]; sys.argv=['x','x','x','x',WEB,IS]
import numpy as np, giy_ortak as GO; from uret86 import ss,KEMIK,NO,dort,oturt,iskelet,KARLAR; from giy_ortak import agirlik,yazd
SOL={'Shoulder':(.035,1.480,-.024),'UpperArm':(.160,1.430,-.006),'LowerArm':(.222,1.225,-.005),'Hand':(.285,.993,.001),'UpperLeg':(.090,1.006,-.004),'LowerLeg':(.102,.613,.003),'Foot':(.115,.113,-.022),'Toes':(.119,.038,.062)}
GO.eklem({k:(-x,y,z) for k,(x,y,z) in SOL.items()},SOL)
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
Z=np.load(NPZ); P,N,C,MM,S,UV,T=[Z[k] for k in 'PNCMSUT']; RIJ=json.load(open(os.path.dirname(NPZ)+'/sert.json')); no=np.round(S[:,2]*255).astype(int); kurk=(MM[:,1]>.8)&(S[:,4]<.5); C=np.where(kurk[:,None],1-(1-C)*.50,C) # kürk: pişmiş gölge yarıya iner, beyaz kalır
_,par=connected_components(coo_matrix((np.ones(len(T)*2),(np.r_[T[:,0],T[:,1]],np.r_[T[:,1],T[:,2]])),(len(P),len(P)))); on=np.bincount(par,P[:,0])/np.bincount(par) # parçanın hangi bacakta olduğu
W=np.zeros((len(P),len(KEMIK))); SAL=np.zeros((len(P),4)); kum=np.zeros(len(P),bool)
for n in np.unique(no):
    m=no==n
    if n<4: q=P[m].copy(); q[:,0]=np.where(np.abs(on[par[m]])>.03,np.sign(on[par[m]])*np.maximum(np.abs(q[:,0]),.045),q[:,0]) if n==3 else q[:,0]; W[m]=agirlik(q,n)
    elif n==5: # etek: üstü kalçaya, aşağısı uyluklara bağlı kumaş (önde uyluğa oturur, arkada daha serbest sarkar). Katlar bacaktan birlikte itilsin diye her köşe en içteki kata uzaklığını da taşır (sal.w: 0..12 cm)
        q=P[m]; h=np.clip(1.066-q[:,1],0,.8); kum[m]=True; a=np.arctan2(q[:,0],q[:,2]+.005); on_=(1+np.cos(a))/2; bu=(.45+.47*ss(.25,.75,on_))*ss(.05,.24,h); sl=ss(-.075,.075,q[:,0]); W[m,0]=1-bu; W[m,KEMIK.index('Left_UpperLeg')]=bu*sl; W[m,KEMIK.index('Right_UpperLeg')]=bu*(1-sl); r=np.hypot(q[:,0],q[:,2]+.005); NA,NH=36,16; ia=((a+np.pi)/(2*np.pi)*NA).astype(int)%NA; ih=np.minimum((h/.68*NH).astype(int),NH-1); R=np.full((NH,NA),np.nan)
        for y in range(NH):
            for x in range(NA): k=(ia==x)&(ih==y); R[y,x]=np.quantile(r[k],.05) if k.any() else (R[y-1,x]+.008 if y else .13)
        R=np.minimum(R,np.minimum(np.roll(R,1,1),np.roll(R,-1,1))); fa=(a+np.pi)/(2*np.pi)*NA-.5; fh=np.clip(h/.68*NH-.5,0,NH-1.001); a0=np.floor(fa).astype(int); h0=fh.astype(int); ua,uh=fa-a0,fh-h0; b=lambda dy,dx:R[h0+dy,(a0+dx)%NA]; rb=(b(0,0)*(1-ua)+b(0,1)*ua)*(1-uh)+(b(1,0)*(1-ua)+b(1,1)*ua)*uh
        SAL[m]=np.stack([(.62-.44*ss(.25,.75,on_))*ss(0,.10,h),h/.8,ss(.075,.19,h),np.clip((r-rb)/.12,0,1)],1)
    else: r=RIJ[n-10]; W[m]=agirlik(np.array([r[:3]]),r[3])[0]
i,a=dort(W); Wd=np.zeros_like(W); [np.add.at(Wd,(np.arange(len(P)),i[:,k]),a[:,k]/255) for k in range(4)]
from rpm import sade; O=np.c_[N*.25,C*.5,MM*.3,UV*1.5]; L=sade(P,O,T,[[.62,.004],[.22,.016],[.075,.05],[.022,.14]])
_b=lambda y:Wd[:,[KEMIK.index(y+k) for k in('_LowerLeg','_Foot','_Toes') if y+k in KEMIK]].sum(1); BL,BR=_b('Left'),_b('Right'); kopru=lambda t:~((BL[t].max(1)>.2)&(BR[t].max(1)>.2)) # iki bacağın köşesini birleştiren üçgen: yürürken iplik gibi gerilir
print('iki bacağı birleştiren üçgen',[int((~kopru(t)).sum()) for t in L]); L=[t[kopru(t)] for t in L] # sadeleştirme uzakta iki bacağı köprüleyebilir
print('üçgen',[len(t) for t in L])
o=np.concatenate([t.reshape(-1) for t in L]); _,ilk=np.unique(o,return_index=True); sira=o[np.sort(ilk)]; yeni=np.full(len(P),-1); yeni[sira]=np.arange(len(sira)); P,N,C,MM,S,UV,Wd,SAL,kum,i,a=[q[sira] for q in(P,N,C,MM,S,UV,Wd,SAL,kum,i,a)]; L=[yeni[t] for t in L]; n=len(P)
by=lambda q:np.round(np.clip(q,0,1)*255); K_=WEB+'/img/rp/kiyafet_buzperisi'
print('ortak',n,yazd(K_+'.bin',dict(k=KEMIK,bac=[.092,.074,.060]),n,[('c','u1',np.c_[by(C),np.round(S[:,3])]),('m','u1',by(MM)),('s','u1',by(np.c_[np.zeros((n,3)),S[:,4]])),('u','u2',np.round(np.clip(UV,0,1)*65535)),('ki','u1',i),('ka','u1',a),('ks','u1',by(SAL))]+[('i%d'%k,'u2' if n<65536 else 'u4',t) for k,t in enumerate(L)]),'KB')
for kar in KARLAR:
    p,nr,g=oturt(P,N,Wd,iskelet(kar),kum); lo=p.min(0); en=np.ptp(p,0); b=yazd(f'{K_}_{kar}.bin',dict(lo=lo.round(6).tolist(),en=en.round(6).tolist()),n,[('p','u2',np.round((p-lo)/en*65535)),('n','i1',np.round(np.c_[nr,np.zeros(n)]*127))]); print(kar,'g %.3f'%g,'boy',lo[1].round(3),(lo+en)[1].round(3),b,'KB')

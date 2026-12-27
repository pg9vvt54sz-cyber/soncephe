"""(109) Yere yatma ve sürünme klipleri → yat.pkl.
Gerçek kayıt (ACCAD Open Motion Project, CC BY 3.0): yatma, kalkma, yatarak bekleme, ileri/geri sürünme (normal ve hızlı ayrı oyuncular).
Yan, çapraz ve yerinde dönüş kaydı yoktur: gerçek sürünmenin zamanlaması ve gövdesi alınır, dirsek/diz basma yerleri gidiş yönüne göre yeniden çözülür; gövde döndürülmez.
Her klip modelin yüzeyiyle çözülür: yere gömülmez, basan dirsek ve diz kaymaz."""
import os; os.environ.setdefault('XLA_FLAGS','--xla_cpu_multi_thread_eigen=true intra_op_parallelism_threads=4')
from yatham import *; import jax, jax.numpy as jn, pickle, sys
jax.config.update('jax_enable_x64',True)
M=.535; HZ=.10*M  # 1 m = .535 iskelet birimi · yatarken kalçanın köke göre yeri (öne)
D2='accad/Male2_bvh/Male2_'; D1='accad/Male1_bvh/Male1_'; F1='accad/Female1_bvh/Female1_'
XV,XW=ag(); 
def sec_nokta(n=620):
    rng=np.random.default_rng(3); el=np.array([BONES.index(a+'Hand') for a in('Left_','Right_')]); i=[int(rng.integers(len(XV)))]; d=np.linalg.norm(XV-XV[i[0]],axis=1)
    for _ in range(n-1): j=int(np.argmax(d)); i.append(j); d=np.minimum(d,np.linalg.norm(XV-XV[j],axis=1))
    return np.array(i)
NI=sec_nokta(); PV=XV[NI]; PW=XW[NI]; KB=PW.argmax(1)
UST=[BONES.index(A.ust[b]) if A.ust[b] else -1 for b in BONES]; OF=np.array([A.of[b] if A.ust[b] else [0,0,0] for b in BONES]); BG=np.stack([A.G[b].as_matrix() for b in BONES]); BP=np.stack([A.p[b] for b in BONES]); PL=np.einsum('bji,vbj->vbi',BG,PV[:,None]-BP[None])  # nokta, kemik yerelinde
bi=BONES.index; AZ=[bi(a+b) for a in('Left_','Right_') for b in('LowerArm','Hand')]+[bi(a+b) for a in('Left_','Right_') for b in('LowerLeg','Foot')]  # sol dirsek, sol el, sağ dirsek, sağ el, sol diz, sol bilek, sağ diz, sağ bilek
def exp(v):
    t2=(v*v).sum(-1)+1e-12; t=jn.sqrt(t2); K=jn.stack([jn.zeros_like(t),-v[...,2],v[...,1],v[...,2],jn.zeros_like(t),-v[...,0],-v[...,1],v[...,0],jn.zeros_like(t)],-1).reshape(v.shape[:-1]+(3,3)); return jn.eye(3)+(jn.sin(t)/t)[...,None,None]*K+((1-jn.cos(t))/t2)[...,None,None]*(K@K)
def fkj(Rl,h):
    "Rl: [n,22,3,3] yerel (kalça dünya) → dünya dönüş, yer"
    G=[Rl[:,0]]; P=[h]
    for b in range(1,NB): u=UST[b]; G.append(G[u]@Rl[:,b]); P.append(P[u]+G[u]@OF[b])
    return jn.stack(G,1),jn.stack(P,1)
def yuzey(G,P): return jn.einsum('vb,nvbi->nvi',PW,jn.einsum('nbij,vbj->nvbi',G,PL)+P[:,None])
AG=np.ones(NB)*1.; 
for b in range(NB):
    n=BONES[b]; AG[b]=8 if n=='Hips' else 5 if n in('Spine','Chest','UpperChest','Neck','Head') else 4 if 'Shoulder' in n else 1.4 if 'Hand' in n else 1.2 if 'Foot' in n or 'Toes' in n else 1
def coz(Rl0,h0,tem,hiz,hed=None,hedw=None,dongu=True,tur=450,karin=None,sab=None,yum_=14.,donus=0.,poz=1.,ayw=1.,gvw=0.,kw_=1600.):
    """Rl0,h0: kaynak · tem [n,8]: basma · hiz [n,3]: basan noktanın köke göre bir karedeki yolu · hed/hedw: eklem hedefleri · karin [n]: karın yüksekliği üst sınırı · donus: karede kök dönüşü (rad)"""
    n=len(h0); R0=jn.array(Rl0); H0=jn.array(h0); T=jn.array(tem); V=jn.array(hiz); hed=jn.array(hed) if hed is not None else jn.zeros((n,8,3)); hw=jn.array(hedw) if hedw is not None else jn.zeros((n,8)); ka=jn.array(karin if karin is not None else np.full(n,.02)); sb=jn.array(sab if sab is not None else np.zeros(n)); GV=jn.array([BONES[b] in('Hips','Spine','Chest') for b in KB]); ny=jn.array([BONES[b][-4:] in('oot','Toes') or 'Hand' in BONES[b] for b in KB]); f=(lambda x:jn.roll(x,-1,0)-x) if dongu else (lambda x:x[1:]-x[:-1]); c,s=np.cos(donus),np.sin(donus); Rd=jn.array([[c,0,s],[0,1,0],[-s,0,c]]) # karede dünya kökünün ters dönüşü
    GI=jn.array([bi(b) for b in('Hips','Chest','UpperChest','Head')]); G0,_=fkj(R0,H0)
    def kayip(z):
        dq,dh=z; Rl=R0@exp(dq); h=H0+dh; G,P=fkj(Rl,h); Y_=yuzey(G,P); y=Y_[...,1]
        K=P[:,jn.array(AZ)]; Kn=(jn.roll(K,-1,0) if dongu else K[1:]); Tn=(jn.roll(T,-1,0) if dongu else T[1:]); k0=K if dongu else K[:-1]; t0=T if dongu else T[:-1]; v0=V if dongu else V[:-1]
        kay=Kn-(k0@Rd.T+v0[:,None]); L=0
        L+=poz*.06*(jn.array(AG)[None,:,None]*dq**2).sum()/n+ poz*3*(dh*jn.array([1,.3,1]))**2 .sum()/n if False else poz*(.06*(jn.array(AG)[None,:,None]*dq**2).sum()+6*((dh*jn.array([1,.4,1]))**2).sum())/n
        L+=yum_*(.05*(f(dq)**2).sum()*n/32+12*(f(dh)**2).sum()*n/32)/n*4
        L+=6000*(jn.minimum(y-.009,0)**2).sum()/n/6
        L+=kw_*((t0*Tn)[...,None]*kay[...,jn.array([0,2])]**2).sum()/n*8
        gm=-jax.nn.logsumexp(jn.where(GV[None],-y*220,-1e9),axis=1)/220; L+=400*(jn.maximum(gm-ka,0)**2).sum()/n*4
        L+=60*(hw[...,None]*(K-hed)**2).sum()/n*4
        L+=gvw*(jn.array([1.,.6,1.,1.6])[None,:,None,None]*(G[:,GI]-G0[:,GI])**2).sum()/n+400*(jn.maximum(h[:,1]-.265*M,0)**2).sum()/n*(gvw>0)
        hy=P[:,bi('Head'),1]; L+=gvw*160*((hy-hy.mean())**2).sum()/n
        L+=60*ayw*(jn.maximum(K[:,jn.array([5,7]),1]-.15*M,0)**2).sum()/n*4
        L+=200*(sb[:,None,None]*dq**2).sum()/n+2000*(sb[:,None]*dh**2).sum()/n
        return L
    g=jax.jit(jax.value_and_grad(kayip)); z=(jn.zeros((n,NB,3)),jn.zeros((n,3)))
    @jax.jit
    def gir(z):
        def adim(s_,i):
            z,m,v=s_; L,gr=jax.value_and_grad(kayip)(z); lr=jn.where(i<tur*.6,1.,jn.maximum(.03,1-(i-tur*.6)/(tur*.4))); t=i+1; m=jax.tree.map(lambda a,b:.9*a+.1*b,m,gr); v=jax.tree.map(lambda a,b:.99*a+.01*b*b,v,gr); o=(.012,.003)
            z=tuple(z[k]-lr*o[k]*(m[k]/(1-.9**t))/(jn.sqrt(v[k]/(1-.99**t))+1e-9) for k in(0,1)); return (z,m,v),L
        s0=(z,jax.tree.map(jn.zeros_like,z),jax.tree.map(jn.zeros_like,z)); return jax.lax.scan(adim,s0,jn.arange(tur))
    (z,_,_),Ls=gir(z); Rl=R0@exp(z[0]); h=H0+z[1]; G,P=fkj(Rl,h); y=yuzey(G,P); K=P[:,jn.array(AZ)]; Kn=jn.roll(K,-1,0) if dongu else K[1:]; k0=K if dongu else K[:-1]; TT=np.asarray(T*jn.roll(T,-1,0) if dongu else T[:-1]*T[1:]); ky=np.linalg.norm(np.asarray(Kn-(k0@Rd.T+(V if dongu else V[:-1])[:,None]))[...,[0,2]],axis=-1); gy=np.asarray(y)[:,np.asarray(GV)]
    rap=dict(gom=round(float(y[...,1].min())/M*100,1),kay=round(float((ky*TT).sum()/max(TT.sum(),1))/M*1000,1),kayen=round(float((ky*(TT>.5)).max())/M*1000,1),karin=(np.percentile(gy[...,1].min(1),[0,50,100])/M*100).round(1).tolist(),kalca=(np.percentile(np.asarray(h)[:,1],[0,50,100])/M).round(2).tolist(),sapma=round(float(jn.sqrt((z[0]**2).sum(-1)).mean())*57.3,1),L=round(float(Ls[-1]),3))
    return np.asarray(Rl),np.asarray(h),np.asarray(P),rap
def yer_(q): # {kemik: Rotation} dünya → yerel dizey
    return np.stack([(q[b] if not A.ust[b] else q[A.ust[b]].inv()*q[b]).as_matrix() for b in BONES],1)
def duny(Rl): 
    G=[Rl[:,0]]
    for b in range(1,NB): G.append(G[UST[b]]@Rl[:,b])
    return {b:R.from_matrix(np.asarray(G[i])) for i,b in enumerate(BONES)}
def bas_kaldir(D,pit,w=1):
    "baş ileri bakar: boyun ve baş arkaya kalkar. D: T duruşuna göre dünya dönüşleri"
    e=R.from_euler('x',pit,degrees=True); u=D['UpperChest']; f=(e*D['Head'].inv()).as_rotvec(); D['Head']=R.from_rotvec(f*w)*D['Head']; m=(D['Head']*u.inv()).as_rotvec(); D['Neck']=R.from_rotvec(m*.5)*u
N=32
def surun(ad,f,t0,t1,ref='sol diz',ks=.5,D=None,bas=24,ters=False):
    "kayıttan en düzenli çevrim: sol dizin öne geldiği anlar arası; çevrimler ortalanır, gövde salınımı ks ile kısılır"
    k=yatik(f); p,y=gorunum(k); ym=y[int(t0*60):int(t1*60)].mean(); donusle(k,Yd(np.full(k.n,-ym))); p=A.fk(k.q,k.h); z=yum((p['Left_LowerLeg']-p['Hips'])[:,2],6); from scipy.signal import find_peaks; pk,_=find_peaks(z,distance=60,prominence=.05); pk=pk[(pk>t0*60)&(pk<t1*60)]; su=np.diff(pk); md=np.median(su); C=[(a,b) for a,b in zip(pk[:-1],pk[1:]) if abs(b-a-md)<.3*md]
    S_=[]; hz=[]
    for a,b in C:
        s=ornek(k,np.linspace(a,b,N+1)); d=(s.h[-1]-s.h[0])*[1,0,1]; m=s.h[0]*[1,0,1]+np.outer(np.arange(N+1)/N,d); m+=(s.h[:-1]-m[:-1]).mean(0)*[1,0,1]; s.h=s.h-m; S_.append(s); hz.append(d[2])
    print(ad,'çevrim',len(C),'süre',(su/60).round(2).tolist(),'yol m',(np.array(hz)/M).round(2).tolist())
    DD={b:qort([s.D[b] for s in S_]) for b in BONES}; h=np.mean([s.h for s in S_],0); w=(np.arange(N+1)/N-.5)[:,None]
    for b in BONES: DD[b]=(R.from_rotvec(w*(DD[b][0]*DD[b][-1].inv()).as_rotvec())*DD[b])[np.arange(N)]
    h=(h+w*(h[0]-h[-1]))[:N]
    for b in('Hips','Spine','Chest','UpperChest'): m=DD[b].mean(); e=m.as_euler('yxz'); m2=R.from_euler('yxz',[0,e[1],0]) if abs(e[1])<1.5 else m; DD[b]=R.from_rotvec((DD[b]*m.inv()).as_rotvec()*ks)*m
    bas_kaldir(DD,bas); q={b:DD[b]*A.T[b] for b in BONES}; h=(h-h.mean(0)*[1,0,1])*[ks,1,ks if ters else .8]+[0,0,HZ]; return dict(D=DD,q=q,h=h,yol=float(np.mean(hz)),T=float(np.mean([b-a for a,b in C]))/60,ad=ad)
def basma(P,D):
    "dirsek ve diz: köke göre geriye giden bölüm basmadır (yumuşak kenarlı)"
    T=np.zeros((N,8)); 
    for i,j in((0,0),(1,0),(2,2),(3,2),(4,4),(6,6)):
        z=P[:,AZ[i],2]; v=(np.roll(z,-1)-np.roll(z,1))/2*np.sign(D); T[:,i]=1/(1+np.exp((v+.35*abs(D)/N)/(.12*abs(D)/N)))
    return T
def kay_et(c,o): pickle.dump(o,open(c,'wb'))

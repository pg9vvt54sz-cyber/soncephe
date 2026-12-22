# Kavrama çözücü: elin bilek konumunu ve parmak eklemlerini silahın gerçek yüzeyine göre bulur (temas var, iç içe geçme yok)
import json,sys,os,time,numpy as np,igl
from scipy.optimize import minimize
from scipy.ndimage import map_coordinates
from tarif import TARIF,KAR
nrm=lambda v:np.asarray(v,float)/np.linalg.norm(v)
def rv(k):  # dönme vektörü -> matris
    a=np.linalg.norm(k); 
    if a<1e-9: return np.eye(3)
    x,y,z=k/a; K=np.array([[0,-z,y],[z,0,-x],[-y,x,0]]); return np.eye(3)+np.sin(a)*K+(1-np.cos(a))*K@K
class El:
    PAR=['Index','Middle','Ring','Pinky']
    def __init__(s,kar,yan):
        r=json.load(open(f'geo/{kar}.json')); nm=[b['n'] for b in r['B']]; W=[np.array(b['w']).reshape(4,4).T for b in r['B']]; P=np.array(r['P']).reshape(-1,3); I=np.array(r['I']).reshape(-1,3); si=np.array(r['SI']).reshape(-1,4); sw=np.array(r['SW']).reshape(-1,4)
        s.kar,s.yan=kar,yan; ad=[yan+'_Hand']+[yan+'_'+f+g for f in ['Thumb']+s.PAR for g in('Proximal','Intermediate','Distal')]; s.ad=ad; ix=[nm.index(a) for a in ad]
        uc={f:W[nm.index(f'{yan}_{f}DistalEnd')][:3,3] for f in ['Thumb']+s.PAR}
        w=np.zeros((len(P),len(ad)))
        for j,i in enumerate(ix): w[np.arange(len(P))[:,None].repeat(4,1)[si==i],j]+=sw[si==i]
        for g in('Thumb','Index','Middle','Ring','Pinky'):  # uç kemikleri son boğuma
            i=nm.index(f'{yan}_{g}DistalEnd'); w[:,ad.index(f'{yan}_{g}Distal')]+=((si==i)*sw).sum(1)
        t=w.sum(1); s.vx=np.where(t>.5)[0]; w=w[s.vx]/t[s.vx,None]; s.w=w; s.P=P[s.vx]; m=-np.ones(len(P),int); m[s.vx]=np.arange(len(s.vx)); F=m[I]; s.F=F[(F>=0).all(1)]
        s.J=np.array([W[i][:3,3] for i in ix]); s.Q=np.array([W[i][:3,:3]/np.linalg.norm(W[i][:3,0]) for i in ix]); s.H=s.J[0]
        j=lambda f,g='Proximal':s.J[ad.index(f'{yan}_{f}{g}')]
        s.f=nrm(j('Middle')-s.H); i=j('Index')-j('Pinky'); i-=i@s.f*s.f; s.i=nrm(i); s.p=np.cross(s.i,s.f) if yan=='Right' else np.cross(s.f,s.i); s.p=nrm(s.p)  # parmak, işaret tarafı, avuç yönü
        if s.p[1]>0: print('UYARI avuç yukarı',kar,yan,s.p)
        s.uc=uc; s.boy={f:np.linalg.norm(uc[f]-j(f)) for f in uc}
        N=np.zeros_like(s.P); T=s.P[s.F]; n=np.cross(T[:,1]-T[:,0],T[:,2]-T[:,0]); [np.add.at(N,s.F[:,k],n) for k in range(3)]; s.N=N/(np.linalg.norm(N,axis=1,keepdims=True)+1e-12)
        if ((s.N@s.p)*((s.P-s.P.mean(0))@s.p)).sum()<0: s.N=-s.N
        # eklem eksenleri (dinlenme pozu, model uzayı)
        s.eks=[]; 
        for f in s.PAR:
            d=nrm(uc[f]-j(f)); k=nrm(np.cross(d,s.p)); s.eks.append((k,s.p))
        td=nrm(uc['Thumb']-j('Thumb','Intermediate')); s.td=td; tp=nrm(s.p*.75+s.f*.35+(-s.i)*.45); s.tk=nrm(np.cross(td,tp)); s.pz=s.p*(1 if yan=='Right' else -1)  # +x8: başparmak ileri
        dom=w.argmax(1); s.ped=[]  # temas yastıkları: (köşe listesi, ağırlık)
        for q,f in enumerate(['Thumb']+s.PAR):
            for g in range(3):
                b=1+q*3+g; pn=s.p if q else tp; v=np.where((dom==b)&(s.N@pn>.35))[0]
                if len(v)>2: s.ped.append((v,q,g))
        pv=np.where((dom==0)&(s.N@s.p>.4))[0]; a=(s.P[pv]-s.H)@s.f; b=(s.P[pv]-s.H)@s.i; L=(j('Middle')-s.H)@s.f; s.avuc=[pv[(a>.45*L)&(b>0)],pv[(a>.45*L)&(b<=0)],pv[(a<=.45*L)&(a>.12*L)]]; s.avuc=[v for v in s.avuc if len(v)>1]
    def poz(s,x):  # x: bilek 6, başparmak 3+1+1, 4 parmak x (açılma, 3 bükülme) -> köşeler, kemik dönüşleri
        R=rv(x[3:6])@s.R0; t=s.t0+x[:3]*.05; X=[np.eye(3)]*16
        X=list(X); X[1]=rv(x[6]*s.tk+x[7]*s.i+x[8]*s.pz); X[2]=rv(x[9]*s.tk); X[3]=rv(x[10]*s.tk)
        for q in range(4):
            k,n=s.eks[q]; b=4+q*3; y=x[11+q*4:15+q*4]; X[b]=rv(n*y[0]*(1 if s.yan=='Left' else -1))@rv(k*y[1]); X[b+1]=rv(k*y[2]); X[b+2]=rv(k*y[3])
        A=[None]*16; T=[None]*16; A[0]=R; T[0]=t-R@s.H   # köşe: A p + T
        for q in range(5):
            for g in range(3):
                b=1+q*3+g; p=0 if g==0 else b-1; A[b]=A[p]@X[b]; T[b]=A[p]@s.J[b]+T[p]-A[b]@s.J[b]
        A=np.array(A); T=np.array(T); s.A,s.T,s.X=A,T,X
        return np.einsum('vb,vbi->vi',s.w,np.einsum('bij,vj->vbi',A,s.P)+T[None])
    def nokta(s,b,p): return s.A[b]@p+s.T[b]
class Alan:  # işaretli uzaklık ızgarası
    def __init__(s,V,F,lo,hi,h=.003):
        s.lo,s.h=np.array(lo),h; n=np.ceil((np.array(hi)-lo)/h).astype(int)+1; g=np.stack(np.meshgrid(*[np.arange(k) for k in n],indexing='ij'),-1).reshape(-1,3)*h+s.lo
        V=np.asarray(V,float); F=np.asarray(F,np.int64); d=igl.point_mesh_squared_distance(g,V,F)[0]; w=igl.fast_winding_number(V,F,g); s.w=w; s.G=(np.sqrt(d)*np.where(np.abs(w)>.5,-1,1)).reshape(n)
    def __call__(s,p): return map_coordinates(s.G,((p-s.lo)/s.h).T,order=1,mode='nearest')
def temiz(P,I):  # tekrar eden köşeleri birleştir
    U,inv=np.unique(np.round(P,5),axis=0,return_inverse=True); F=inv.reshape(-1)[I]; F=F[(F[:,0]!=F[:,1])&(F[:,1]!=F[:,2])&(F[:,0]!=F[:,2])]; return U,F
def silah(n): r=json.load(open(f'geo/{n}.json')); return temiz(np.array(r['P']).reshape(-1,3),np.array(r['I']).reshape(-1,3))+(r['G'],r)
LO=[-.25,-.35,0, 0,0]; 
def sinir(serbest=False):
    b=[(-1.6,1.6)]*3+[(-.55,.55)]*3+[(-.45,1.0),(-.6,.6),(-.35,.9),(-.1,1.0),(-.15,1.1)]
    for q in range(4): b+=[(-.16,.16),(-.12,1.5),(0,1.75),(0,1.15)]
    return b
def smin(d,k=500):
    d=np.clip(d,-.012,.2); w=np.exp(-k*(d-d.min())); return (d*w).sum()/w.sum()
NAT={'kabza':[0,.95,1.15,.55],'kundak':[0,.55,.85,.45],'sarma':[0,.8,1.0,.5],'top':[0,.5,.7,.4]}
def yanas(el,al,x,ped_av):  # avuç yüzeye dayanana kadar palm yönünde ilerle, sonra parmakları temasa kadar kapat
    x=x.copy(); P=el.R0@el.p; hv=np.where(el.w[:,0]>.6)[0]; b0=x[:3].copy(); son=None
    y=x.copy(); y[12:15]=y[16:19]=y[20:23]=y[24:27]=[.25,.2,.1]; y[6:11]=[0,-.3,0,0,0]
    for s in np.arange(-.075,.06,.003):
        y[:3]=b0+P*s/.05; f=al(el.poz(y))
        if f[hv].min()<-.0005: break
        son=s
    y[:3]=b0+P*(son if son is not None else -.075)/.05
    for q in range(4):
        vx=np.where(el.w[:,4+q*3:7+q*3].sum(1)>.6)[0]; j=12+q*4; r=np.array([1.35,1.6,.9]); son=0
        for t in np.arange(.05,1.01,.06):
            z=y.copy(); z[j:j+3]=r*t
            if al(el.poz(z)[vx]).min()<-.001: break
            son=t
        y[j:j+3]=r*max(son,.1)
    y[6:11]=x[6:11]; return y
SABIT=[None]  # doluysa çözme, yalnız çerçeveyi kur
def coz(el,al,Ro,to,hedef=None,tip='kabza',it=90,basla=((0,0,0),),wrot=.14,wpos=.004,tohum=(),basparmak=(.35,0,0,.35,.3),serbest=False,wbas=1.):
    # Ro: (F,I,P) istenen el çerçevesi (silah uzayı); to: orta parmak kökünün yeri
    B0=np.stack([el.f,el.i,el.p],1); el.R0=np.stack(Ro,1)@B0.T; k=el.ad.index(el.yan+'_MiddleProximal'); el.t0=to-el.R0@(el.J[k]-el.H)
    if SABIT[0] is not None: return SABIT[0],0
    nat=np.array([0]*6+list(basparmak)+NAT[tip]*4,float); nat[11+0]=.0; ih=6
    if hedef is not None: nat[12:15]=[.35,.7,.35]
    def E(x):
        v=el.poz(x); f=al(v); e=9e3*np.sum(np.minimum(f+.0008,0)**2)+3e4*np.sum(np.minimum(f+.004,0)**2)
        for vx,q,g in el.ped:
            if hedef is not None and q==1: continue
            m=max(smin(f[vx]),0); w=((60,90,110)[g] if q else (10,25,70)[g]*wbas); e+=w*(m*m if m<.02 else .0004+(m-.02)*.04)
        for vx in el.avuc: m=max(smin(f[vx]),0); e+=170*(m*m if m<.03 else .0009+(m-.03)*.06)
        e+=wrot*np.sum(x[3:6]**2)+wpos*np.sum(x[:3]**2)+.0035*np.sum((x-nat)[11:]**2)+.012*np.sum((x-nat)[6:11]**2)
        y=x[11:].reshape(4,4); d=np.diff(y[1:] if hedef is not None else y,axis=0); e+=.006*np.sum(d[:,1:]**2)+.02*np.sum(np.maximum(y[:,3]-y[:,2]*.75-.1,0)**2)+.01*np.sum(np.diff(y[:,0])**2)
        if hedef is not None:
            u=el.nokta(ih,(el.J[ih]+el.uc['Index'])/2+el.p*.007); e+=130*np.sum((u-hedef)**2)
        return e
    en=None; bl=[]
    for b in basla: x0=nat.copy(); x0[:3]=np.array(b)/.05; bl.append(yanas(el,al,x0,None))
    bl+=[np.array(t,float) for t in tohum]
    for x0 in bl:
        r=minimize(E,x0,method='L-BFGS-B',bounds=[(max(l,c-w),min(h,c+w)) for (l,h),c,w in zip(sinir(),x0,[.6]*3+[.55]*3+[2]*21)],options=dict(maxiter=it,maxfun=it*40,eps=2e-4))
        if en is None or r.fun<en.fun: en=r
    r=minimize(E,en.x,method='L-BFGS-B',bounds=sinir(),options=dict(maxiter=it,maxfun=it*40,eps=5e-5)); return r.x,r.fun
def olc(el,al,x):
    f=al(el.poz(x)); o={'ic_mm':float(round(-1e3*min(f.min(),0),1)),'ic3':int((f<-.003).sum())}
    o['temas']={['bas','isaret','orta','yuzuk','serce'][q]+str(g+1):float(round(1e3*f[vx].min(),1)) for vx,q,g in el.ped}; o['avuc']=[float(round(1e3*f[v].min(),1)) for v in el.avuc]; return o
def cikti(el,x):  # bilek konumu, elin dönüşü (model uzayından), parmak yerel dönüşleri (model uzayı)
    el.poz(x); R=el.A[0]; H=el.A[0]@el.H+el.T[0]; return dict(p=H,R=R,X=[el.X[b] for b in range(1,16)])

def isaret_duz(el,al,x):  # tetik dışı: işaret parmağı gövde boyunca uzanır, diğer her şey sabit
    x=x.copy(); vx=np.where(el.w[:,4:7].sum(1)>.5)[0]
    def E(y):
        z=x.copy(); z[11:15]=y; v=el.poz(z)[vx]; f=al(v); m=max(smin(f),0); d=nrm(el.nokta(6,el.uc['Index'])-el.nokta(4,el.J[4]))
        return 9e3*np.sum(np.minimum(f+.0008,0)**2)+30*m*m+.05*(1-d@np.array([0,.10,.995]))+.002*np.sum((y-[0,.05,.12,.08])**2)
    en=min((minimize(E,b,method='L-BFGS-B',bounds=[(-.3,.3),(-.3,1.2),(0,1.2),(0,.8)],options=dict(maxiter=50)) for b in([0,.05,.12,.08],[-.1,.5,.2,.1],[.1,-.1,.2,.1])),key=lambda r:r.fun)
    x[11:15]=en.x; return x

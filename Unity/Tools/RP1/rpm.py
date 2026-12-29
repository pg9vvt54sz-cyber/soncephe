# RP Sezon 01 model hattı – ortak parçalar. Oyun uzayı: +Y yukarı, +Z karakterin önü, metre.
# Köşe: konum, normal, renk (sRGB), mal (metal, pürüz, ışıma, kristal), sal (hareket ağırlığı, evre, kemik no, desen: 0 yok · 1 saç teli · 2 peluş · 3 kumaş · 4 tüy · 5 deri), uv.
import numpy as np, os, json, struct, subprocess, tempfile
from numpy import sin,cos,pi
TAU=2*pi; V=lambda *a:np.array(a,float); BURA=os.path.dirname(os.path.abspath(__file__))
hx=lambda s:np.array([int(s[i:i+2],16) for i in(0,2,4)],float)/255
nrm=lambda a:a/np.maximum(np.linalg.norm(a,axis=-1,keepdims=True),1e-12)
ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((np.asarray(x,float)-a)/(b-a),0,1))
kar=lambda a,b,t:np.asarray(a)+(np.asarray(b)-np.asarray(a))*(np.asarray(t)[...,None] if np.ndim(t) else t)
# malzemeler: (metal, pürüz, ışıma, kristal)
GUL=dict(c=hx('eda184'),m=(1,.24,0,0)); ALTIN=dict(c=hx('f3c06a'),m=(1,.24,0,0)); INCI=dict(c=hx('f3dccb'),m=(.12,.20,.06,0)); GULK=dict(c=hx('b5654a'),m=(1,.32,0,0))
P_AC,P_OR,P_KO=hx('ff9ad8'),hx('f0459f'),hx('a3146a'); M_AC,M_OR,M_KO=hx('d9c2ff'),hx('9d7bea'),hx('5a37b8')
KRIS=(0,.08,.18,1); MINE=(.05,.30,.05,.25)
class Mod:
    def __init__(s,ad): s.ad=ad; s.P=[];s.C=[];s.M=[];s.S=[];s.U=[];s.T=[];s.A=[];s.n=0;s.parca=[]
    def ekle(s,P,T,c=(1,1,1),m=(0,.6,0,0),aci=50,sal=None,uv=None,mat=None,ters=False,d=0):
        """c/m/sal: tek değer ya da köşe başına. aci: bu açıdan küçük kenarlar yumuşar (0: düz yüzey)"""
        P=np.asarray(P,float).reshape(-1,3); T=np.asarray(T,int).reshape(-1,3); 
        if mat is not None:
            P=P@mat[:3,:3].T+mat[:3,3]
            if np.linalg.det(mat[:3,:3])<0: ters=not ters
        if ters: T=T[:,::-1]
        n=len(P); g=lambda a,w,d:np.broadcast_to(np.asarray(d if a is None else a,float),(n,w)).copy()
        s.P.append(P); s.C.append(g(c,3,0)); s.M.append(g(m,4,0)); S_=np.c_[g(sal,4,0),np.zeros(n)]; S_[:,3]=d; s.S.append(S_); s.U.append(g(uv,2,0)); s.T.append(T+s.n); s.A.append(np.full(len(T),aci,float)); s.parca.append((s.n,s.n+n)); s.n+=n; return s
    def yuzlu(s,P,T,C,m,**k):
        """üçgen başına renk: köşeler ayrılır, yüzey düz"""
        T=np.asarray(T,int); P=np.asarray(P,float)[T].reshape(-1,3); s.ekle(P,np.arange(len(P)).reshape(-1,3),np.repeat(np.asarray(C,float),3,0),m,aci=0,**k); return s
    def kat(s,o,mat=None):
        for i,(a,b) in enumerate(o.parca):
            pass
        P,C,M,S_,U,T,A=o.dizi(); 
        if mat is not None:
            P=P@mat[:3,:3].T+mat[:3,3]
            if np.linalg.det(mat[:3,:3])<0: T=T[:,::-1]
        s.P.append(P);s.C.append(C);s.M.append(M);s.S.append(S_);s.U.append(U);s.T.append(T+s.n);s.A.append(A); s.parca.append((s.n,s.n+len(P))); s.n+=len(P); return s
    def dizi(s): return [np.concatenate(x) for x in(s.P,s.C,s.M,s.S,s.U,s.T,s.A)]
    def dokula(s,f,i0=0,w=1.):
        """i0. parçadan sonrasına doku izdüşümü: f(P) → uv (0–1, sol üst köken)"""
        for i in range(i0,len(s.P)): s.U[i]=np.clip(np.asarray(f(s.P[i]),float),0,1); s.S[i]=s.S[i].copy(); s.S[i][:,4]=w
        return s
    def dokula2(s,f,i,w=1.): s.U[i]=np.clip(f(s.P[i]),0,1); s.S[i]=s.S[i].copy(); s.S[i][:,4]=w
    def ayna(s): o=Mod(s.ad); o.kat(s); return o.kat(s,np.diag([-1.,1,1,1]))
    def normal(s):
        """köşe normali (açıya göre ayrılır); döner: P,N,C,M,S,U,T (tekrarlar birleşik)"""
        P,C,M,S_,U,T,A=s.dizi(); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); al=np.linalg.norm(f,axis=1); ok=al>1e-13; T,A,f=T[ok],A[ok],f[ok]; fn=nrm(f)
        _,id_=np.unique(np.round(P*1e5).astype(np.int64),axis=0,return_inverse=True); id_=id_.reshape(-1); part=np.zeros(len(P),int)
        for i,(a,b) in enumerate(s.parca): part[a:b]=i
        kk=id_[T]*len(s.parca)+part[T]; kose=kk.reshape(-1); F=np.repeat(np.arange(len(T)),3); o=np.argsort(kose,kind='stable'); ks,Fs=kose[o],F[o]; bas=np.r_[0,np.flatnonzero(np.diff(ks))+1,len(ks)]; N=np.zeros((len(kose),3))
        for a,b in zip(bas,bas[1:]):
            g=Fs[a:b]
            if b-a==1 or A[g[0]]==0: N[o[a:b]]=fn[g]; continue
            d=fn[g]@fn[g].T>cos(np.radians(A[g]))[:,None]-1e-6; N[o[a:b]]=d@f[g]
        N=nrm(N); t=T.reshape(-1)
        for i,no in getattr(s,'NO',{}).items(): a,b=s.parca[i]; k=(t>=a)&(t<b); N[k]=no[t[k]-a]   # elle verilen normal (tüy tutamı bastığı yüzey gibi ışık alır)
        Z=np.c_[np.round(P[t]*2e5),np.round(N*120),np.round(C[t]*255),np.round(M[t]*255),np.round(S_[t]*255),np.round(U[t]*8192)].astype(np.int64)
        _,ilk,ti=np.unique(Z,axis=0,return_index=True,return_inverse=True); ti=ti.reshape(-1,3); return P[t][ilk],N[ilk],C[t][ilk],M[t][ilk],S_[t][ilk],U[t][ilk],ti
# ---- eğriler
def crom(Q,n,kapali=False):
    """noktalardan geçen yumuşak eğri (merkezcil Catmull–Rom), eşit yay aralıklı n nokta"""
    Q=np.asarray(Q,float); Z=np.concatenate([Q[-1:],Q,Q[:2]]) if kapali else np.concatenate([2*Q[:1]-Q[1:2],Q,2*Q[-1:]-Q[-2:-1]]); O=[]
    for i in range(len(Z)-3):
        p=Z[i:i+4]; t=np.r_[0,np.cumsum(np.maximum(np.linalg.norm(np.diff(p,axis=0),axis=1),1e-9)**.5)]; x=np.linspace(t[1],t[2],24,endpoint=False)[:,None]; L=lambda a,b,ta,tb:(tb-x)/(tb-ta)*a+(x-ta)/(tb-ta)*b
        a1,a2,a3=L(p[0],p[1],t[0],t[1]),L(p[1],p[2],t[1],t[2]),L(p[2],p[3],t[2],t[3]); b1,b2=L(a1,a2,t[0],t[2]),L(a2,a3,t[1],t[3]); O.append(L(b1,b2,t[1],t[2]))
    O=np.concatenate(O+([Q[:1]] if kapali else [Q[-1:]])); return esit(O,n,kapali)
def esit(O,n,kapali=False):
    d=np.r_[0,np.cumsum(np.linalg.norm(np.diff(O,axis=0),axis=1))]; x=np.linspace(0,d[-1],n,endpoint=not kapali); return np.stack([np.interp(x,d,O[:,k]) for k in range(O.shape[1])],1)
def kose(L,n):
    """köşeli kapalı kontur: L = eğri parçaları listesi (her biri noktalar); birleşimlerde köşe korunur"""
    B=[np.linalg.norm(np.diff(crom(p,40),axis=0),axis=1).sum() for p in L]; t=sum(B); return np.concatenate([crom(p,max(2,round(n*b/t))+1)[:-1] for p,b in zip(L,B)])
# ---- gövdeler
def cerceveler(Y,kapali=False,yukari=None):
    Y=np.asarray(Y,float); t=nrm((np.roll(Y,-1,0)-np.roll(Y,1,0)) if kapali else np.gradient(Y,axis=0)); 
    if yukari is not None: b=np.broadcast_to(np.asarray(yukari,float),Y.shape); a=nrm(np.cross(b,t)); return t,a,np.cross(t,a)
    a=np.zeros_like(Y); u=V(0,1,0) if abs(t[0,1])<.9 else V(1,0,0); a[0]=nrm(np.cross(u,t[0]))
    for i in range(1,len(Y)): v=a[i-1]-t[i]*(a[i-1]@t[i]); a[i]=nrm(v)
    if kapali:
        b=np.cross(t[0],a[0]); v=a[-1]-t[0]*(a[-1]@t[0]); f=np.arctan2(v@b,v@a[0]); q=-f*np.arange(len(Y))/len(Y); c=np.cross(t,a); a=a*cos(q)[:,None]+c*sin(q)[:,None]
    return t,a,np.cross(t,a)
def boru(Y,r,n=8,kapali=False,yukari=None,yassi=1.,uc=True,faz=0.,kesit=None):
    """eğri boyunca boru. r: yarıçap (sayı/dizi) a ekseninde, yassi: b eksenindeki oran. Döner P,T,(u,v)"""
    Y=np.asarray(Y,float); m=len(Y); r=np.broadcast_to(np.asarray(r,float),(m,)); ya=np.broadcast_to(np.asarray(yassi,float),(m,)); t,a,b=cerceveler(Y,kapali,yukari); f=faz+np.arange(n)*TAU/n; kx,ky=(cos(f),sin(f)) if kesit is None else np.asarray(kesit,float).T; n=len(kx)
    P=Y[:,None]+r[:,None,None]*(kx[None,:,None]*a[:,None]+ky[None,:,None]*b[:,None]*ya[:,None,None]); P=P.reshape(-1,3); T=[]; M=m if kapali else m-1
    i,j=np.meshgrid(np.arange(M),np.arange(n),indexing='ij'); i,j=i.ravel(),j.ravel(); i2=(i+1)%m; j2=(j+1)%n; T=np.concatenate([np.stack([i*n+j,i*n+j2,i2*n+j2],1),np.stack([i*n+j,i2*n+j2,i2*n+j],1)]); uv=np.stack(np.meshgrid(np.linspace(0,1,m),np.arange(n)/n,indexing='ij'),-1).reshape(-1,2)
    if uc and not kapali:
        k=len(P); P=np.concatenate([P,Y[:1],Y[-1:]]); uv=np.concatenate([uv,[[0,.5],[1,.5]]]); q=np.arange(n); T=np.concatenate([T,np.stack([np.full(n,k),(q+1)%n,q],1),np.stack([np.full(n,k+1),(m-1)*n+q,(m-1)*n+(q+1)%n],1)])
    return P,T,uv
def kure(o,r,nu=12,nv=8):
    r=np.broadcast_to(np.asarray(r,float),(3,)); u=np.arange(nu)*TAU/nu; v=np.linspace(0,pi,nv+1)[1:-1]; P=np.concatenate([[[0,1,0]],np.stack([np.outer(sin(v),cos(u)),np.outer(cos(v),np.ones(nu)),np.outer(sin(v),sin(u))],-1).reshape(-1,3),[[0,-1,0]]])*r+np.asarray(o,float); T=[]; q=np.arange(nu); w=(q+1)%nu; T=[np.stack([0*q,1+w,1+q],1)]; L=len(P)-1
    for i in range(nv-2): a=1+i*nu; b=a+nu; T+=[np.stack([a+q,a+w,b+w],1),np.stack([a+q,b+w,b+q],1)]
    T.append(np.stack([0*q+L,1+(nv-2)*nu+q,1+(nv-2)*nu+w],1)); return P,np.concatenate(T)
def donel(prof,n=12,faz=0,eks=(1,1)):
    """dönel gövde: prof [(yarıçap, y)] aşağıdan yukarı"""
    p=np.asarray(prof,float); f=faz+np.arange(n)*TAU/n; P=np.stack([np.outer(p[:,0],cos(f))*eks[0],np.outer(p[:,1],np.ones(n)),np.outer(p[:,0],sin(f))*eks[1]],-1).reshape(-1,3); q=np.arange(n); w=(q+1)%n; T=[]
    for i in range(len(p)-1): a=i*n; b=a+n; T+=[np.stack([a+q,b+w,a+w],1),np.stack([a+q,b+q,b+w],1)]
    return P,np.concatenate(T)
def alan2(K): x,y=K[:,0],K[:,1]; return .5*np.sum(x*np.roll(y,-1)-np.roll(x,-1)*y)
def kulak(K):
    """basit çokgeni üçgenler (saat yönü tersi)"""
    K=np.asarray(K,float); L=list(range(len(K))); T=[]; cr=lambda a,b,c:(b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
    if alan2(K)<0: L=L[::-1]
    g=0
    while len(L)>3 and g<9999:
        g+=1; en=None
        for i in range(len(L)):
            a,b,c=L[i-1],L[i],L[(i+1)%len(L)]; k=cr(K[a],K[b],K[c])
            if k<=1e-14: continue
            q=K[[j for j in L if j not in(a,b,c)]]
            if len(q) and np.any((((K[b][0]-K[a][0])*(q[:,1]-K[a][1])-(K[b][1]-K[a][1])*(q[:,0]-K[a][0]))>=-1e-12)&(((K[c][0]-K[b][0])*(q[:,1]-K[b][1])-(K[c][1]-K[b][1])*(q[:,0]-K[b][0]))>=-1e-12)&(((K[a][0]-K[c][0])*(q[:,1]-K[c][1])-(K[a][1]-K[c][1])*(q[:,0]-K[c][0]))>=-1e-12)): continue
            s=k/(np.linalg.norm(K[a]-K[b])**2+np.linalg.norm(K[b]-K[c])**2+np.linalg.norm(K[c]-K[a])**2)
            if en is None or s>en[0]: en=(s,i,(a,b,c))
        if en is None: break
        T.append(en[2]); L.pop(en[1])
    if len(L)==3: T.append(tuple(L))
    return np.array(T,int)
def icer(K,d):
    """kapalı konturu d kadar içeri alır"""
    K=np.asarray(K,float); s=np.sign(alan2(K)); t=nrm(np.roll(K,-1,0)-K); n=np.stack([-t[:,1],t[:,0]],1)*s; m=nrm(n+np.roll(n,1,0)); c=np.clip((m*n).sum(1),.45,1); return K+m*(d/c)[:,None]
def levha(K,h,pah=.0,arka=True,z0=0.):
    """2B konturdan pahlı levha: yan yüz + üst + (arka)"""
    K=np.asarray(K,float); K=K if alan2(K)>0 else K[::-1]; n=len(K); H=[(K,z0),(K,z0+h-pah)]+([(icer(K,pah),z0+h)] if pah else []); 
    if arka and pah: H=[(icer(K,pah),z0-0*h)]+[(K,z0+pah)]+H[1:]
    P=np.concatenate([np.c_[k,np.full(n,z)] for k,z in H]); q=np.arange(n); w=(q+1)%n; T=[]
    for i in range(len(H)-1): a=i*n; b=a+n; T+=[np.stack([a+q,a+w,b+w],1),np.stack([a+q,b+w,b+q],1)]
    t=kulak(H[-1][0]); T.append(t+(len(H)-1)*n)
    if arka: t=kulak(H[0][0]); T.append(t[:,::-1])
    return P,np.concatenate(T)
def tas(K,h,alt=.5,kat=.55,seed=1,ara=2,kay=.0):
    """yüzlü (fasetli) kristal: kontur K, ön yükseklik h, arka h*alt. Döner P,T, yüz tonu 0–1"""
    R=np.random.default_rng(seed); K=np.asarray(K,float); K=K if alan2(K)>0 else K[::-1]; n=len(K); o=K.mean(0); m=max(3,n//ara); ix=(np.arange(m)*n/m+kay).astype(int)%n; or_=o+(K[ix]-o)*(kat+R.uniform(-.06,.06,m))[:,None]; P=[np.c_[K,np.zeros(n)],np.c_[or_,h*(.72+R.uniform(-.14,.14,m))]]; T=[]; W=[]
    def bant(A,B,ia,ib): # iki halka arası (farklı sayıda)
        i=j=0; a,b=len(A),len(B); t=[]; fa=np.arange(a+1)/a; fb=(np.r_[ix,ix[0]+n])/n if len(B)==m else np.arange(b+1)/b
        while i<a or j<b:
            if j>=b or(i<a and fa[i+1]<=fb[min(j+1,b)]+1e-9 if i<a else False): t.append((ia+i%a,ia+(i+1)%a,ib+j%b)); i+=1
            else: t.append((ia+i%a,ib+(j+1)%b,ib+j%b)); j+=1
        return t
    T+=bant(P[0],P[1],0,n); c=n+m; o2=o+R.uniform(-.12,.12,2)*np.ptp(K,0); P.append(np.array([[*o2,h]])); T+=[(n+j,n+(j+1)%m,c) for j in range(m)]
    if alt>0:
        P.append(np.c_[o+(K[ix]-o)*kat*.9,np.full(m,-h*alt*.7)]); a0=c+1; t=[(a,cc,b) for a,b,cc in bant(P[0],P[1],0,a0)]; T+=t; P.append(np.array([[*o,-h*alt]])); T+=[(a0+(j+1)%m,a0+j,a0+m) for j in range(m)]
    P=np.concatenate(P); T=np.array(T,int); return P,T,R.uniform(0,1,len(T))
def tasEkle(s,K,h,ac,orta,koyu,m=KRIS,mat=None,yon=None,sal=None,**k):
    P,T,w=tas(K,h,**k); o=P[T].mean(1); g=np.zeros(len(T)) if yon is None else ss(0,1,(o[:,:2]-K.min(0))@np.asarray(yon,float)/max(1e-9,np.abs(np.ptp(K,0)*yon).sum())); x=np.clip(w*.85+.1-g*.35,0,1); C=np.where((x<.5)[:,None],kar(koyu,orta,x*2),kar(orta,ac,x*2-1)); return s.yuzlu(P,T,C,m,mat=mat,sal=sal)
def iksir(s,p,yon,L,r,ac,orta,koyu,n=6,bas=.62,dip=.55,m=KRIS,seed=3,sal=None):
    """sivri kristal: dipte ince, bas yerinde en geniş, uçta sivri"""
    R=np.random.default_rng(seed); d=nrm(np.asarray(yon,float)); a=nrm(np.cross(d,V(0,0,1) if abs(d[2])<.9 else V(1,0,0))); b=np.cross(d,a); f=np.arange(n)*TAU/n; ha=lambda s_,k:np.asarray(p)+d*L*s_+r*k*(cos(f)[:,None]*a+sin(f)[:,None]*b); P=np.concatenate([[np.asarray(p,float)],ha(.05,dip),ha(bas,1.),[np.asarray(p)+d*L]]); T=[]; q=range(n)
    for j in q: k=(j+1)%n; T+=[(0,1+k,1+j),(1+j,1+k,1+n+k),(1+j,1+n+k,1+n+j),(1+n+j,1+n+k,1+2*n)]
    T=np.array(T); w=R.uniform(0,1,len(T)); C=np.where((w<.5)[:,None],kar(koyu,orta,w*2),kar(orta,ac,w*2-1)); return s.yuzlu(P,T,C,m,sal=sal)
def yer(o=(0,0,0),x=(1,0,0),y=(0,1,0),s=1.):
    x=nrm(np.asarray(x,float)); y=np.asarray(y,float); y=nrm(y-x*(x@y)); M=np.eye(4); M[:3,0]=x; M[:3,1]=y; M[:3,2]=np.cross(x,y); M[:3,:3]*=s; M[:3,3]=o; return M
def ed(e): # kontur yönü yardımcı
    return np.asarray(e,float)
# ---- kelebek: bütün setin ortak motifi. Birim: yarım kanat açıklığı 1. tur: 'tac' (oval üst kanat) | 'uclu' (sivri uçlu) | 'kucuk'
KAN={'tac':([[(.04,.02),(.09,.22),(.22,.50),(.40,.62),(.60,.70),(.86,.72)],[(.86,.72),(.78,.58),(.72,.34),(.56,.10),(.36,.0),(.18,-.02),(.04,.02)]],[[(.03,-.05),(.22,-.07),(.40,-.16),(.50,-.32),(.46,-.56),(.41,-.66)],[(.41,-.66),(.28,-.50),(.14,-.36),(.06,-.20),(.03,-.05)]]),
'uclu':([[(.03,.02),(.10,.26),(.28,.48),(.55,.60),(.98,.66)],[(.98,.66),(.90,.44),(.76,.16),(.55,.02),(.28,-.02),(.03,.02)]],[[(.03,-.04),(.24,-.03),(.46,-.10),(.60,-.28),(.56,-.62)],[(.56,-.62),(.38,-.46),(.18,-.34),(.07,-.20),(.03,-.04)]])}
def doku(ref,kutu,en,yol,fon=None,buyu=0,kalite=88):
    """kullanıcının referans tasarımından renk dokusu: kutu (x0,y0,x1,y1) kesilir, mor fon en yakın tasarım rengiyle doldurulur (kenarda mor sızmaz)"""
    from PIL import Image; from scipy import ndimage as nd
    a=np.asarray(Image.open(ref).convert('RGB').crop(kutu)).astype(float); m=(a.max(2)>105)&~((a[...,2]>a[...,0]*1.12)&(a[...,0]<150)) if fon is None else fon(a); m=nd.binary_opening(m,iterations=1); m=nd.binary_erosion(m,iterations=2+buyu); ix=nd.distance_transform_edt(~m,return_distances=False,return_indices=True); a=a[ix[0],ix[1]]; g=Image.fromarray(a.astype(np.uint8)); g=g.resize((en,round(en*g.height/g.width)),Image.LANCZOS); os.makedirs(os.path.dirname(yol),exist_ok=True); g.save(yol,quality=kalite,method=6); print(os.path.basename(yol),g.size,os.path.getsize(yol)//1024,'KB'); return g
def kelebek(s,mat,tur='uclu',ayr=2,ac=P_AC,orta=P_OR,koyu=P_KO,cer=GUL,w=.045,h=.10,mine=False,anten=True,govde=True,sal=None,kat=0.,seed=5,damar=False):
    """kat: kanatların öne kapanma açısı (rad). ayr 0–3 ayrıntı"""
    ust,al=KAN[tur]; N=[10,16,24,40][ayr]; bn=[4,5,6,8][ayr]
    for yan in(1,-1):
        A=mat@np.diag([yan,1.,1,1])@np.array([[cos(kat),0,0,0],[0,1,0,0],[sin(kat),0,1,0],[0,0,0,1.]])
        for i,L in enumerate((ust,al)):
            K=kose(L,N if i==0 else round(N*.75)); K=K if alan2(K)>0 else K[::-1]; q=np.c_[K,np.zeros(len(K))]; P,T,_=boru(q,w,bn,kapali=True,yukari=(0,0,1),yassi=1.15); s.ekle(P,T,cer['c'],cer['m'],aci=70,mat=A,sal=sal); ic=icer(K,w*.7)
            if mine: P,T=levha(ic,w*.7,0,True,-w*.35); s.ekle(P,T,kar(orta,ac,np.clip(.35+.5*nrm(P[:,:2]).sum(1)*0+.4*np.linalg.norm(P[:,:2],axis=1),0,1)),MINE,aci=30,mat=A,sal=sal)
            else: tasEkle(s,ic,h,ac,orta,koyu,mat=A,yon=(1,.4 if i==0 else -.4),sal=sal,seed=seed+i,ara=[3,3,2,2][ayr],alt=.6)
            if damar and ayr>1:
                for t in((.35,.62) if i==0 else(.5,)):
                    j=int(len(K)*t); e=ic[j]; o=V(.06,0) if i==0 else V(.06,-.08); y=np.array([o,(o+e)/2+V(0,.03),e]); P,T,_=boru(np.c_[crom(y,6),np.full(6,w*.6)],w*.4,4,yukari=(0,0,1)); s.ekle(P,T,cer['c'],cer['m'],mat=A,sal=sal)
        if anten and ayr>0: y=crom([(.02,.16,.02),(.10,.42,.05),(.26,.62,.05)],4+ayr*3); P,T,_=boru(y,np.linspace(w*.5,w*.35,len(y)),4 if ayr<3 else 6); s.ekle(P,T,cer['c'],cer['m'],mat=A,sal=sal); P,T=kure(y[-1],w*.8,6,4); s.ekle(P,T,cer['c'],cer['m'],mat=A,sal=sal)
    if govde:
        g=[(.0,-.34),(.035,-.26),(.055,-.14),(.075,.02),(.06,.12),(.035,.17),(.055,.22),(.03,.27),(0,.28)] if ayr else [(0,-.32),(.07,0),(0,.26)]; P,T=donel(g,[4,6,8,12][ayr]); s.ekle(P,T,cer['c'],cer['m'],mat=mat@yer((0,0,h*.55)),sal=sal)
# ---- dışa yazma: LOD + .bin
def sade(P,O,T,L):
    """meshoptimizer ile azalan üçgen listeleri. O: köşe öznitelikleri (n×k). L: [(oran, hata)]"""
    with tempfile.TemporaryDirectory() as d:
        P.astype('<f4').tofile(d+'/p'); O.astype('<f4').tofile(d+'/o'); T.astype('<u4').tofile(d+'/t'); json.dump(dict(n=len(P),k=O.shape[1],L=L),open(d+'/j','w')); subprocess.run(['node',BURA+'/kademe.mjs',d],check=True); return [np.fromfile(f'{d}/c{i}','<u4').reshape(-1,3) for i in range(len(L))]
def yaz(s,yol,L=((.45,.004),(.18,.02),(.07,.06)),bilgi=None,uv=False,ilk=True,diz=None,buk=None):
    """ilk=False: ham (çok sık) ağ yazılmaz, yalnız sadeleştirilmiş düzeyler. buk: sadeleştirme bu bükülmüş biçimde ölçülür (oyunda bükülecek düz parçada boyuna bölmeler kaybolmasın)"""
    P,N,C,M,S_,U,T=diz if diz else s.normal(); O=np.c_[N*.25,C*.5,M*.3]+0; O=np.c_[O,U*1.5] if diz else O; LL=([T] if ilk else [])+(sade(buk(P) if buk else P,O,T,[list(x) for x in L]) if L else [])
    # köşeler ilk kullanım sırasına dizilir (önbellek)
    o=np.concatenate([t.reshape(-1) for t in LL]); _,ilk=np.unique(o,return_index=True); sira=o[np.sort(ilk)]; yeni=np.full(len(P),-1); yeni[sira]=np.arange(len(sira)); P,N,C,M,S_,U=[a[sira] for a in(P,N,C,M,S_,U)]; LL=[yeni[t] for t in LL]
    lo=P.min(0); en=np.maximum(np.ptp(P,0),1e-6); b=b''; h=dict(n=len(P),lo=lo.round(6).tolist(),en=en.round(6).tolist(),d=[],**(bilgi or {}))
    u4=len(P)>65535; D=[('p','u2',np.round((P-lo)/en*65535)),('n','i1',np.c_[np.round(N*127),np.zeros(len(P))]),('c','u1',np.c_[np.round(np.clip(C,0,1)*255),np.round(S_[:,3])]),('m','u1',np.round(np.clip(M,0,1)*255))]
    if np.abs(S_[:,[0,1,2,4]]).max()>0: D.append(('s','u1',np.round(np.clip(S_[:,[0,1,2,4]],0,1)*255)))
    if uv: D.append(('u','u2',np.round(np.clip(U,0,1)*65535)))
    for i,t in enumerate(LL): D.append((f'i{i}','u4' if u4 else 'u2',t))
    for ad,t,a in D: b+=b'\0'*(-len(b)%4); a=np.asarray(a); h['d'].append([ad,t,len(b),a.size]); b+=a.astype({'u2':'<u2','u1':'u1','i1':'i1','u4':'<u4'}[t]).tobytes()
    j=json.dumps(h,separators=(',',':')).encode(); j+=b' '*(-len(j)%4); os.makedirs(os.path.dirname(yol),exist_ok=True); open(yol,'wb').write(struct.pack('<I',len(j))+j+b); print(os.path.basename(yol),'köşe',len(P),'üçgen',[len(t) for t in LL],'boy',os.path.getsize(yol)//1024,'KB kutu',lo.round(3),(lo+en).round(3)); return h
class Res:
    """görsel düzleminde çalışma: parçalar referansın pikselleriyle kurulur (x sağa, y aşağı, z izleyene doğru, hepsi piksel).
    yer: piksel → oyun uzayı fonksiyonu; uv: piksel → doku. Yüz yönü otomatik (izleyene bakar)."""
    def __init__(s,ad,kutu): s.m=Mod(ad); s.k=kutu
    def uv(s,P): x0,y0,x1,y1=s.k; return np.c_[(P[:,0]-x0)/(x1-x0),(P[:,1]-y0)/(y1-y0)]
    def ekle(s,P,T,c=(1,1,1),m=(0,.6,0,0),dok=1.,uvp=None,**k):
        P=np.asarray(P,float); s.m.ekle(P,T,c,m,ters=True,**k); s.m.U[-1]=np.clip(s.uv(P if uvp is None else np.asarray(uvp,float)),0,1); s.m.S[-1][:,4]=dok; return s
    def tel(s,L,r,n=5,z=0.,ad=None,uc=.5,yassi=.9,c=GUL,kapali=False,**k):
        L=np.asarray(L,float); L=np.c_[L,np.full(len(L),z)] if L.shape[1]==2 else L; ad=ad or max(4,len(L)*3); Y=crom(L,ad,kapali); t=np.linspace(0,1,ad); rr=r if kapali else np.asarray(r)*(uc+(1-uc)*np.minimum(1,np.minimum(t,1-t)*5)); P,T,_=boru(Y,rr,n,kapali=kapali,yukari=(0,0,1),yassi=yassi); T=T[:,::-1]; return s.ekle(P,T[:,::-1],c['c'],c['m'],aci=80,**k)
    def cerceve(s,L,r,n=5,ad=20,z=0.,c=GUL,koseli=True,**k):
        K=kose(L,ad) if koseli else crom(L,ad,True); K=K if alan2(K)>0 else K[::-1]; P,T,_=boru(np.c_[K,np.full(len(K),z)],r,n,kapali=True,yukari=(0,0,1),yassi=1.15); s.ekle(P,T,c['c'],c['m'],aci=70,**k); return K
    def tas(s,K,h,z=0.,seed=1,ara=3,kat=.6,alt=.4,m=KRIS,c=None,**k):
        P,T,w=tas(K,h,alt=alt,seed=seed,ara=ara,kat=kat); P[:,2]+=z; P=P[T].reshape(-1,3); return s.ekle(P,np.arange(len(P)).reshape(-1,3),P_OR if c is None else c,m,aci=0,**k)
    def lev(s,K,h,pah=1.,z=0.,c=GUL,**k):
        K=np.asarray(K,float); P,T=levha(K,h,pah,True,z); return s.ekle(P,T,c['c'],c['m'],aci=k.pop('aci',35),**k)
    def top(s,o,r,nu=8,nv=6,c=P_OR,m=KRIS,aci=60,**k): P,T=kure(o,r,nu,nv); return s.ekle(P,T,c,m,aci=aci,**k)
    def zincir(s,L,hal,r=1.3,sarkma=None,yassi=False,sal=None,**k):
        L=np.asarray(L,float); L=np.c_[L,np.zeros(len(L))] if L.shape[1]==2 else L; n=max(3,int(np.linalg.norm(np.diff(crom(L,40),axis=0),axis=1).sum()/hal)); q=crom(L,n)
        for a in range(n-1):
            e=(q[a]+q[a+1])/2; d=q[a+1]-q[a]; u=d/np.linalg.norm(d); b=np.linalg.norm(d); v=V(0,0,1) if a%2 else nrm(np.cross(u,V(0,0,1))); f=np.arange(6)*TAU/6; P,T,_=boru(e+np.outer(cos(f)*b*.68,u)+np.outer(sin(f)*hal*.32,v),r,3,kapali=True); s.ekle(P,T,GUL['c'],GUL['m'],sal=None if sal is None else sal(P),**k)
        return s
    def tuy(s,L,w,z=0.,n=8,kub=.22,egim=0.,sal=None,c=(1,.9,.95),m=(0,.55,.04,0),uc=.0):
        """tüy: kökten uca eğri, ortada sırt (rachis), iki yanda aşağı kıvrılan yaprak, sivri uç"""
        L=np.asarray(L,float); Y=crom(L,n+1); t=np.linspace(0,1,n+1); d=nrm(np.gradient(Y,axis=0)); y=np.stack([-d[:,1],d[:,0]],1); W=w*np.interp(t,[0,.12,.4,.7,.88,1],[.35,.72,1.,.88,.52,uc]); zz=z+egim*t*w; P=[]
        for k_,o in((-1.,-kub),(-.45,-kub*.25),(0,.10),(.45,-kub*.25),(1.,-kub)): P.append(np.c_[Y+y*(W*k_)[:,None],zz+o*W])
        P=np.stack(P,1).reshape(-1,3); T=[]
        for i in range(n):
            for j in range(4): a=i*5+j; T+=[(a,a+1,a+6),(a,a+6,a+5)]
        T=np.array(T); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); T=T if f[:,2].sum()>0 else T[:,::-1]; T=T[np.linalg.norm(np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]),axis=1)>1e-6]; return s.ekle(P,T,c,m,aci=70,sal=None if sal is None else sal(P))
    def bitir(s,yer,ayna_x=None):
        """yer: (n,3) piksel → oyun uzayı. ayna_x: bu piksel sütununa göre bütün parçaların aynası da eklenir"""
        m=s.m; n0=len(m.P)
        if ayna_x is not None:
            o=Mod(m.ad)
            for i in range(n0):
                if getattr(s,'tek',{}).get(i): continue
                P=m.P[i].copy(); P[:,0]=2*ayna_x-P[:,0]; o.P.append(P); o.C.append(m.C[i]); o.M.append(m.M[i]); o.S.append(m.S[i]); o.U.append(m.U[i]); o.T.append((m.T[i]-m.parca[i][0])[:,::-1]+o.n); o.A.append(m.A[i]); o.parca.append((o.n,o.n+len(P))); o.n+=len(P)
            for i in range(len(o.P)): a=m.n; m.P.append(o.P[i]); m.C.append(o.C[i]); m.M.append(o.M[i]); m.S.append(o.S[i]); m.U.append(o.U[i]); m.T.append(o.T[i]-o.parca[i][0]+a); m.A.append(o.A[i]); m.parca.append((a,a+len(o.P[i]))); m.n+=len(o.P[i])
        q=np.array([[0,0,0],[1,0,0],[0,1,0],[0,0,1.]]); w=yer(q); d=np.linalg.det(w[1:]-w[0]); m.NO={i:nrm(yer(m.P[i]+n)-yer(m.P[i])) for i,n in getattr(s,'no',{}).items()}; m.P=[yer(p) for p in m.P]
        if d<0: m.T=[t[:,::-1] for t in m.T]
        m.T=[t[:,::-1] for t in m.T]; return m
def kabart(m,H,adim=3.,merkez=None,arka=1.):
    """silueti maskeden alınan kapalı hacim. m: bool maske (y,x), H: yarı kalınlık haritası (piksel birimi, kenarda 0'a iner), merkez: orta yüzeyin z kayması. Kenar köşeleri siluete tam oturur.
    döner: P (x,y,z piksel; +z izleyene), T, yuz (köşe öndeyse 1, arkadaysa -1, kenarda 0)"""
    from scipy import ndimage as nd
    sd=nd.gaussian_filter(nd.distance_transform_edt(m)-nd.distance_transform_edt(~m),.7); gy,gx=np.gradient(sd); h,w=m.shape; ny,nx=int(h/adim),int(w/adim); Y,X=np.mgrid[:ny,:nx]*adim; al=lambda a,y,x:nd.map_coordinates(a,[y,x],order=1,mode='nearest'); s=al(sd,Y,X)
    kose=np.stack([s[:-1,:-1],s[:-1,1:],s[1:,1:],s[1:,:-1]],-1); iyi=(kose>-.62*adim).all(-1)&((kose>0).sum(-1)>=2); id_=np.arange(ny*nx).reshape(ny,nx); q=np.stack([id_[:-1,:-1],id_[:-1,1:],id_[1:,1:],id_[1:,:-1]],-1)[iyi]
    k=np.unique(q); yeni=np.full(ny*nx,-1); yeni[k]=np.arange(len(k)); q=yeni[q]; p=np.stack([X.reshape(-1)[k],Y.reshape(-1)[k]],1).astype(float)
    # sınır köşeleri: yalnız bir hücre kenarında geçen köşeler siluete oturur
    e=np.sort(np.concatenate([q[:,[0,1]],q[:,[1,2]],q[:,[2,3]],q[:,[3,0]]]),1); eb,say=np.unique(e,axis=0,return_counts=True); sin_=np.zeros(len(k),bool); sin_[eb[say==1].reshape(-1)]=1
    for _ in range(4):
        d=al(sd,p[sin_,1],p[sin_,0]); g=np.stack([al(gx,p[sin_,1],p[sin_,0]),al(gy,p[sin_,1],p[sin_,0])],1); g/=np.maximum(np.linalg.norm(g,axis=1,keepdims=True),.3); p[sin_]-=np.clip(d,-adim,adim)[:,None]*g*.8
    z=al(H,p[:,1],p[:,0]); z[sin_]=0; mz=al(merkez,p[:,1],p[:,0]) if merkez is not None else np.zeros(len(p)); n=len(p); a2=np.where(sin_,np.arange(n),np.arange(n)+n); P=np.concatenate([np.c_[p,mz+z],np.c_[p,mz-z*arka]]); T1=np.concatenate([q[:,[0,1,2]],q[:,[0,2,3]]]); T2=a2[T1][:,::-1]; T=np.concatenate([T1,T2]); kl=np.unique(T); yy=np.full(2*n,-1); yy[kl]=np.arange(len(kl)); return P[kl],yy[T],np.r_[np.where(sin_,0,1),-np.ones(n)][kl]
def yerelyari(m,k=3):
    """her pikselde, içinde bulunduğu parçanın yarı genişliği (ince kıvrımlar ince, gövde kalın)"""
    from scipy import ndimage as nd
    d=nd.distance_transform_edt(m); o=d.copy()
    for r in(2,3,5,8,13,21,34,50): yy,xx=np.mgrid[-r:r+1,-r:r+1]; c=nd.binary_dilation(d>=r,structure=(xx*xx+yy*yy)<=r*r) if r<9 else nd.distance_transform_edt(~(d>=r))<=r; o=np.where(c&m,np.maximum(o,r),o)
    return nd.gaussian_filter(o,2)*m,d

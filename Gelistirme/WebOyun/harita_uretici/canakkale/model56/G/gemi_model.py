# Gemi56: 1915 dönemi zırhlı/kruvazör (özgün tasarım). Pruva +z, su yüzü y=0, 112 m. Düğümler: govde, kule_on, kule_arka, bayrak_kic, bayrak_direk × LOD0/1
import sys, json, struct, io; import numpy as np; from PIL import Image, ImageDraw
from scipy.ndimage import gaussian_filter as gf, zoom
K='/tmp/claude-0/s/063057783081/scratchpad/v56/G/'; WX,WY=2048,1024; A=np.array
AT=dict(gov=(0,0,2048,200),gv=(0,204,2048,560),celik=(0,564,700,1024),pencere=(704,564,1100,700),baca=(704,704,1100,1024),top=(1104,564,1500,800),koyu=(1104,804,1200,900),namlu=(1204,804,1500,900),tahta=(1104,904,1500,1024),bayrak=(1504,564,2048,926),bez=(1504,930,2048,1024))
def uv(ad,a,b): x0,y0,x1,y1=AT[ad]; e=2.; return np.stack([(x0+e+np.asarray(a,float)*(x1-x0-2*e))/WX,(y0+e+np.asarray(b,float)*(y1-y0-2*e))/WY],-1)
rs=np.random.RandomState(7)
class Ag:
    def __init__(s): s.p=[];s.n=[];s.u=[];s.i=[];s.k=0
    def ek(s,p,n,u,i): p=np.asarray(p,float).reshape(-1,3); s.p.append(p); s.n.append(np.asarray(n,float).reshape(-1,3)); s.u.append(np.asarray(u,float).reshape(-1,2)); s.i.append(np.asarray(i,int).reshape(-1,3)+s.k); s.k+=len(p)
    def izgara(s,P,U,ters=0,duz=0):
        n,m=P.shape[:2]; a,b=np.meshgrid(np.arange(n-1),np.arange(m-1),indexing='ij'); v=(a*m+b).ravel(); F=np.concatenate([np.c_[v,v+m,v+m+1],np.c_[v,v+m+1,v+1]]); F=F[:,::-1] if ters else F; p=P.reshape(-1,3); u=U.reshape(-1,2); c=np.cross(p[F[:,1]]-p[F[:,0]],p[F[:,2]]-p[F[:,0]]); ok=np.linalg.norm(c,axis=1)>1e-6; F,c=F[ok],c[ok]
        if duz: q=F.ravel(); nn=np.repeat(c/np.linalg.norm(c,axis=1,keepdims=True),3,0); return s.ek(p[q],nn,u[q],np.arange(len(q)))
        N=np.zeros_like(p); [np.add.at(N,F[:,j],c) for j in range(3)]
        key={}; # aynı yerdeki köşelerin normali birleşir (dikiş)
        for i,q in enumerate(np.round(p,3)): key.setdefault(tuple(q),[]).append(i)
        for L in key.values():
            if len(L)>1: N[L]=N[L].sum(0)
        s.ek(p,N/np.maximum(np.linalg.norm(N,axis=1,keepdims=True),1e-9),u,F)
    def kutu(s,c,b,ad='celik',olc=24.,yaw=0.,at='-y',ust=None,egim=None): # egim: üstte (x,z) daralma
        c,b=A(c,float),A(b,float)/2; cy,sy=np.cos(yaw),np.sin(yaw); R=A([[cy,0,sy],[0,1,0],[-sy,0,cy]])
        for ax,sg in ((0,1),(0,-1),(1,1),(1,-1),(2,1),(2,-1)):
            if ('+-'[sg<0]+'xyz'[ax]) in at.split(): continue
            o=[(1,2),(2,0),(0,1)][ax]; V=[]; w=[]
            for a,d in ((-1,-1),(1,-1),(1,1),(-1,1)):
                q=np.zeros(3); q[ax]=sg*b[ax]; q[o[0]]=a*b[o[0]]*sg; q[o[1]]=d*b[o[1]]
                if egim is not None and q[1]>0: q[0]*=egim[0]; q[2]*=egim[1]
                V.append(q); w.append([q[2] if ax==0 else q[0], q[2] if ax==1 else -q[1]])
            V=A(V); w=A(w); n=np.cross(V[1]-V[0],V[2]-V[0]); n/=np.linalg.norm(n); r=ust if ust and ax==1 else ad; x0,y0,x1,y1=AT[r]; W=A([x1-x0-4,y1-y0-4],float)
            if r in('pencere',): w=(w-w.min(0))/np.maximum(np.ptp(w,0),1e-6)*A([min(1,np.ptp(w[:,0])*20/W[0]),1.])
            else:
                w=(w-w.min(0))*olc; w*=min(1,(W/np.maximum(w.max(0),1)).min()); w=(w+rs.rand(2)*np.maximum(W-w.max(0),0))/W
            s.ek(V@R.T+c,np.repeat((R@n)[None],4,0),uv(r,w[:,0],w[:,1]),[[0,1,2],[0,2,3]])
    def boru(s,L,r,n,ad='celik',kap=0,olc=24.,tam=0,taban=0): # L: noktalar, r: yarıçaplar
        L=A(L,float); r=np.broadcast_to(A(r,float),len(L)); t=np.linspace(0,2*np.pi,n+1); P=[]; d0=None
        for i in range(len(L)):
            d=L[min(i+1,len(L)-1)]-L[max(i-1,0)]; d/=np.linalg.norm(d); h=A([0,0,1.]) if abs(d[2])<.9 else A([0,1.,0]); a=np.cross(h,d); a/=np.linalg.norm(a); b=np.cross(d,a); P.append(L[i]+r[i]*(np.cos(t)[:,None]*a+np.sin(t)[:,None]*b))
        P=np.stack(P); q=np.r_[0,np.cumsum(np.linalg.norm(np.diff(L,axis=0),axis=1))]; x0,y0,x1,y1=AT[ad]
        if tam: a=np.broadcast_to(t/(2*np.pi),(len(L),n+1)); b=np.broadcast_to((1-q/q[-1])[:,None],(len(L),n+1))
        else: o=rs.rand(2); a=np.broadcast_to(t/(2*np.pi)*min(1,2*np.pi*r.max()*olc/(x1-x0)),(len(L),n+1)); k=min(1,q[-1]*olc/(y1-y0)); b=np.broadcast_to((q/q[-1]*k)[:,None],(len(L),n+1)); a=a+o[0]*(1-a.max()); b=b+o[1]*(1-k)
        s.izgara(P,uv(ad,a,b),ters=1)
        for e,var in ((-1,kap),(0,taban)):
            if var: d=L[-1]-L[-2] if e else L[0]-L[1]; d/=np.linalg.norm(d); Q=P[e][:-1]; c=uv(var if isinstance(var,str) else ad,.5+.3*np.cos(t[:-1]),.5+.3*np.sin(t[:-1])); f=A([[0,i,i+1] for i in range(1,n-1)]); s.ek(Q,np.repeat(d[None],n,0),c,f if np.dot(np.cross(Q[1]-Q[0],Q[2]-Q[0]),d)>0 else f[:,::-1])
    def al(s): return [np.concatenate(s.p),np.concatenate(s.n),np.concatenate(s.u),np.concatenate(s.i)]
# ---- gövde biçimi
def yd(z): return 5.0+1.5*np.clip((z-14)/42,0,1)**1.6+.35*np.clip((-z-20)/36,0,1)**2 # güverte yüksekliği (şiyer)
def en(z,y): # yarı genişlik
    t=np.clip((z+57)/(114.),0,1); f=np.where(t>.5,1-np.clip((t-.56)/.44,0,1)**2.15,1-np.clip((.42-t)/.42,0,1)**2.9); return f*(9.7-.10*np.clip(y,0,9)**1.35*.5)
zb=lambda y: 57.6-.62*np.clip(y,0,9) -np.clip(-y,0,2)*.3; zk=lambda y: -54.6-.28*np.clip(y,0,9)+np.clip(-y,0,2)*1.
def govde(g,d):
    ns=(23,11)[d]; s=(1-np.cos(np.linspace(0,np.pi,ns)))/2*.55+np.linspace(0,1,ns)*.45; ys=[-1.3,0,1.4,1.42,3.2,None] if d==0 else [-1.3,1.4,None]
    R=[]; 
    for y in ys:
        z0=zk(5.2 if y is None else y)+s*((zb(6.3) if y is None else zb(y))-zk(5.2 if y is None else y)); yy=yd(z0) if y is None else np.full(ns,y,float); w=en(z0*(57/57.6),yy)+(.16 if y is not None and y<=1.4 else 0)*np.clip((1-s)*40,0,1); w[-1]=.02; w[0]=.02
        # kıç yuvarlak: uçta küçük genişlik yerine tekne ayna kıçı
        w=np.where(s<.06,np.maximum(w,np.sqrt(np.clip(s/.06,0,1))*en(np.full(ns,zk(5)+.06*112),yy)),w); R.append(np.c_[w,yy,z0])
    P=np.stack(R); a=(P[...,2]+57.6)/115.2; b=1-(P[...,1]+1.3)/8.; U=uv('gov',a,b); g.izgara(P,U,ters=0); M=P*A([-1,1,1]); g.izgara(M,U,ters=1)
    E=P[-1]; W=9.9; q=(0,.5,1.) if d==0 else (0,1.); D=np.stack([np.c_[E[:,0]*(1-2*k),E[:,1]+.12*(1-abs(1-2*k)),E[:,2]] for k in q]); g.izgara(D,uv('gv',(D[...,2]+57.6)/115.2,.5+D[...,0]/(2*W)),ters=1)
    n=(22,8)[d]; t=np.linspace(0,2*np.pi,n+1)
    # küpeşte korkuluğu ve direkleri
    if d==0:
        for sx in (1,-1):
            for h in (.55,1.05): L=E[1:-1]*A([sx,1,1])+A([-.12*sx,h,0]); P2=np.stack([L,L+A([0,.07,0])]); u=uv('celik',np.linspace(0,1,len(L))[None]*np.ones((2,1)),A([[.3],[.31]])*np.ones((1,len(L)))); g.izgara(P2,u); g.izgara(P2,u,ters=1)
            for z in np.arange(-50,53,5.6): x=np.interp(z,E[:,2],E[:,0])*sx-.12*sx; y=float(yd(z)); P2=A([[[x,y,z-.04],[x,y,z+.04]],[[x,y+1.1,z-.04],[x,y+1.1,z+.04]]]); u=uv('celik',A([[.2,.21],[.2,.21]]),A([[.3,.3],[.35,.35]])); g.izgara(P2,u); g.izgara(P2,u,ters=1)
    B=lambda *a,**k: g.kutu(*a,**k); T=lambda *a,**k: g.boru(*a,**k); c8,c6,c5=((14,8,5),(7,4,3))[d]
    # orta blok (kazamat), üst güverte
    if d==0:
        zz=A([-25,-22,-16,-8,0,8,16,21,25.]); ww=A([5.2,7.6,8.3,8.5,8.5,8.5,8.2,7.2,4.6]); 
        for sx in (1,-1): P2=np.stack([np.c_[ww*sx,yd(zz)-.1,zz],np.c_[(ww-.25)*sx,np.full(9,8.1),zz]]); u=uv('celik',np.linspace(0,1,9)[None]*np.ones((2,1)),A([[.98],[.80]])*np.ones((1,9))); g.izgara(P2,u,ters=int(sx<0))
        P2=np.stack([np.c_[(ww-.25),np.full(9,8.1),zz],np.c_[-(ww-.25),np.full(9,8.1),zz]]); g.izgara(P2,uv('gv',(P2[...,2]+57.6)/115.2,.5+P2[...,0]/19.8),ters=1)
        for z,yw in ((25,0),(-25,np.pi)): B((0,6.5,z-.05*np.sign(z)),(9.6 if z>0 else 10.6,3.2,.1),at='-y '+('-z' if z>0 else '+z'))
        for sx in (1,-1):
            for z in (-17,-9.5,1.5,10.5,18): # kazamat topları
                T([(sx*8.0,5.1,z),(sx*8.0,7.7,z)],1.55,7,kap=1); T([(sx*9.0,6.6,z),(sx*(14.2),6.95,z+(2.2 if z>0 else -2.2))],(.24,.15),6,'namlu',kap='koyu')
    else: B((0,6.6,0),(16.4,3.0,50),ust='gv')
    # köprü üstü
    T([(0,8,24.6),(0,12.2,24.6)],2.35,(14,6)[d],'top',kap=1); B((0,9.5,19.4),(9.2,2.9,7.6),'pencere',ust='celik'); B((0,12.2,18.8),(7.0,2.5,6.0),'pencere',ust='celik'); B((0,11.02,20.4),(17.2,.18,5.2),'tahta',at='')
    if d==0:
        B((0,11.6,22.9),(8.6,1.05,.12),'bez',at=''); [B((sx*8.5,11.6,20.4),(.1,1.05,5.0),'bez',at='') for sx in (1,-1)]; B((0,13.55,18.8),(8.2,.14,7.2),'tahta',at=''); B((0,14.05,22.3),(8.0,.95,.1),'bez',at=''); [B((sx*4.05,14.05,18.8),(.1,.95,7.0),'bez',at='') for sx in (1,-1)]
        for sx in (1,-1): [T([(sx*7.9,8.1,z),(sx*7.9,11,z)],.1,4) for z in (18.4,22.4)]; T([(sx*7.4,11.1,21.8),(sx*7.4,12.5,21.8)],.16,5); T([(sx*7.4,12.7,21.4),(sx*7.4,12.7,22.3)],.55,8,'koyu',kap=1,taban=1)
    # bacalar
    for z in (8.6,-4.4):
        n=(15,8)[d]; T([(0,8,z),(0,10.2,z)],(2.75,2.6),n,'baca'); T([(0,10.2,z),(0,21.6,z-.75)],2.12,n,'baca',tam=1)
        if d==0:
            T([(0,21.0,z-.72),(0,21.5,z-.74),(0,21.75,z-.76)],(2.3,2.36,2.2),n,'koyu'); T([(0,21.75,z-.76),(0,19.6,z-.7)],(2.2,1.9),n,'koyu'); T([(0,19.62,z-.7),(0,19.6,z-.7)],(1.9,.01),n,'koyu')
            for sx in (1,-1): T([(sx*1.0,8.5,z+2.2),(sx*.9,22.6,z+1.45)],.17,5,kap='koyu'); T([(sx*1.55,8.5,z-2.0),(sx*1.4,21.9,z-2.7)],.13,4)
            [T([(2.13*0,h,z-(h-10.2)*.066),(0,h+.16,z-(h-10.2)*.066)],2.2,n,'koyu') for h in (14.2,17.6)]
        else: T([(0,21.6,z-.75),(0,21.61,z-.75)],(2.12,.01),n,'koyu')
    # havalandırma külahları
    if d==0:
        for x,z in ((3.6,13),(4.4,3.2),(4.4,1),(3.9,-8.8),(3.6,-12)):
            for sx in (1,-1): X=x*sx; T([(X,8,z),(X,11.4,z),(X,12.1,z+.15),(X,12.45,z+.75)],(.42,.42,.55,.8),6,'celik'); T([(X,12.45,z+.75),(X,12.3,z+.5)],(.78,.05),6,'koyu')
    # filikalar + mataforalar
    for z in ((-15,-7.6,-.2,6.8) if d==0 else (-11,3)):
        for sx in (1,-1):
            L=6.6 if d==0 else 11; q=np.linspace(-1,1,(7,3)[d]); w=(1-np.abs(q)**2.6)*.98+.03; zz=z+q*L/2; X=sx*7.1; h=9.0
            P2=np.stack([np.c_[X+w*k,np.full(len(q),h+1.15*(1-abs(k))*0+[0,.55,1.2][j]*(1)+.28*np.abs(q)**2*(j>0)),zz] for k,j in ((-1,2),(-.72,1),(0,0),(.72,1),(1,2))]) if d==0 else np.stack([np.c_[X+w*k,np.full(3,h+[0,1.2][j]),zz] for k,j in ((-1,1),(0,0),(1,1))]); g.izgara(P2,uv('tahta',np.linspace(0,1,len(q))[None]*np.ones((len(P2),1)),np.linspace(0,.55,len(P2))[:,None]*np.ones((1,len(q)))),ters=1)
            C=np.stack([P2[0]-A([0,.05,0]),P2[0]*.5+P2[-1]*.5+A([0,.35,0]),P2[-1]-A([0,.05,0])]); g.izgara(C,uv('bez',np.linspace(0,1,len(q))[None]*np.ones((3,1)),A([[.1],[.5],[.9]])*np.ones((1,len(q)))),ters=0)
            if d==0:
                for e in (-1,1): T([(sx*7.3,8.0,z+e*2.5),(sx*8.0,10.9,z+e*2.5),(sx*7.7,11.7,z+e*2.5),(sx*7.1,11.6,z+e*2.5)],.09,4)
    # direkler: savaş çanaklı
    for z,bas,h1,H in ((16.4,8,24.5,39.),(-20.5,8,20.5,35.)):
        T([(0,bas,z),(0,h1,z)],(.72,.52),(9,4)[d],'celik'); T([(0,h1,z),(0,H,z-.6)],(.26,.09),(6,3)[d],'tahta')
        for y,r in ((h1-7.8,2.1),(h1-1.6,1.55)): T([(0,y-1.1,z),(0,y,z),(0,y+1.25,z)],(.6,r,r),(10,6)[d],'top'); T([(0,y+.62 if d==0 else y+1.25,z),(0,y+.6 if d==0 else y+1.24,z)],(r-.02,.5),(10,6)[d],'koyu')
        if d==0:
            for y,r in ((h1-7.8,2.1),(h1-1.6,1.55)): T([(0,y+1.25,z),(0,y+.6,z)],(r,r-.1),10,'koyu'); T([(0,y+3.0,z),(0,y+3.35,z)],(r*1.02,.5),10,'bez'); [T([(np.cos(a)*r*.93,y+1.2,z+np.sin(a)*r*.93),(np.cos(a)*r*.93,y+3.0,z+np.sin(a)*r*.93)],.05,3) for a in (.8,2.4,3.9,5.5)]
            for y,w in ((h1+3.4,6.6),(h1+8.2,4.2)): T([(-w,y,z-.3),(0,y+.1,z-.3),(w,y,z-.3)],(.07,.15,.07),4,'tahta')
            for sx in (1,-1):
                for e in (-3.2,3.4): T([(sx*.1,h1,z),(sx*7.6,8.2,z+e)],.045,3,'koyu'); 
                T([(0,H-6,z-.4),(sx*6.5,h1+3.4,z-.3)],.035,3,'koyu')
    if d==0:
        T([(0,38,15.8),(0,34,-21)],.035,3,'koyu'); T([(0,33,16),(0,7.1,53.6)],.05,3,'koyu'); T([(0,30,-20.8),(0,6.2,-52)],.05,3,'koyu')
        T([(0,10.6,-20.8),(0,14.2,-33)],(.2,.1),5,'tahta') # yük bumbası
    T([(0,22.2,-20.9),(0,25.6,-27.2)],(.14,.07),(5,3)[d],'tahta') # bayrak gizi
    # kıç üst yapı
    B((0,9.2,-20.6),(7.4,2.4,6.6),'pencere',ust='celik'); B((0,6.4,-27.2),(6.4,2.9,3.6))
    if d==0:
        B((0,10.55,-20.6),(9.6,.16,8.4),'tahta',at=''); T([(0,10.6,-23),(0,11.8,-23)],.16,5); T([(0,12.1,-23.5),(0,12.1,-22.5)],.6,8,'koyu',kap=1,taban=1)
        for sx in (1,-1): T([(sx*3.6,10.65,-18.2),(sx*3.6,11.7,-18.2)],.5,6); T([(sx*3.6,11.8,-18.9),(sx*6.7,12.2,-17.4)],(.11,.07),5,'namlu')
        # baş ve kıç güverte donanımı
        for z in (47.5,45): [T([(sx*1.5,yd(z),z),(sx*1.5,yd(z)+1.0,z)],(.55,.38),8,'koyu',kap=1) for sx in (1,-1)]
        for z in (51,-32,-48): [ [T([(sx*(en(z,6)-1.1),yd(z),z+e),(sx*(en(z,6)-1.1),yd(z)+.7,z+e)],.24,5,'koyu',kap=1) for e in (0,.9)] for sx in (1,-1)]
        for z,w,l in ((49.6,1.6,1.6),(-46.5,2.2,2.6),(-50.8,1.6,1.4),(29.3,2.4,1.2)): B((0,yd(z)+.4,z),(w,.8,l),'tahta')
        for sx in (1,-1): T([(sx*2.0,yd(52)+.12,52.3),(sx*1.5,yd(47)+.12,47.5)],.1,4,'koyu'); B((sx*2.62,3.2,50.6),(.35,2.2,1.5),'koyu',yaw=-.36*sx,at='')
        # demir (çapa) ızgarası ve parça sandıkları
        for x,z in ((3.4,-9.9),(-3.4,-9.9),(3.2,6),(-3.2,6),(2.8,-15.5),(-2.8,-15.5)): B((x,8.5,z),(1.5,.8,1.0),'tahta')
    T([(0,yd(-55),-55.2),(0,yd(-55)+7.6,-57.4)],(.1,.05),(5,3)[d],'tahta'); T([(0,yd(55),53.4),(0,yd(55)+5,54.4)],(.08,.04),(4,3)[d],'tahta')
    for z in (KON['kule_on'][2],KON['kule_arka'][2]): T([(0,yd(z)-.2,z),(0,KON['kule_on'][1] if z>0 else KON['kule_arka'][1],z)],4.65,(16,8)[d],'top')
KON=dict(kule_on=(0,6.75,36.5),kule_arka=(0,6.15,-38.5),bayrak_kic=(0,12.6,-57.15),bayrak_direk=(0,25.0,-26.3))
def kule(g,d,yon): # yerel: namlu +z*yon; döner taban ortada
    n=(18,8)[d]; t=np.linspace(0,2*np.pi,n+1); ov=lambda y,rx,z0,z1: np.c_[rx*np.sign(np.sin(t))*np.abs(np.sin(t))**.72,np.full(n+1,y,float),np.where(np.cos(t)>0,z1,-z0)*np.sign(np.cos(t))*np.abs(np.cos(t))**.72]
    P=np.stack([ov(0,4.5,-5.2,4.7),ov(1.6,4.45,-5.2,4.6),ov(2.35,4.15,-4.95,3.6),ov(2.75,3.4,-4.2,2.5),ov(2.9,.01,-.01,.01)] if d==0 else [ov(0,4.5,-5.2,4.7),ov(1.6,4.45,-5.2,4.6),ov(2.75,3.4,-4.2,2.6),ov(2.85,.01,-.01,.01)]); P[...,2]*=yon; P[...,0]*=yon
    q=np.linspace(0,1,n+1); U=uv('top',np.broadcast_to(q,(len(P),n+1)),np.broadcast_to(np.linspace(1,0,len(P))[:,None],(len(P),n+1))); g.izgara(P,U,ters=0)
    for x in (-1.45,1.45):
        g.boru([(x,1.35,3.9*yon),(x,1.42,6.6*yon),(x,1.5,7.0*yon),(x,1.95,13.4*yon),(x,1.97,13.6*yon)] if d==0 else [(x,1.35,3.9*yon),(x,1.95,13.6*yon)],(.56,.52,.42,.27,.33) if d==0 else (.5,.3),(9,4)[d],'namlu',kap='koyu',tam=1)
        if d==0: g.boru([(x,1.2,3.2*yon),(x,1.38,4.75*yon)],(.95,.85),9,'koyu',kap=1)
    if d==0:
        for x,z in ((0,-1.2),(2.3,.6),(-2.3,.6)): g.boru([(x,2.6,z*yon),(x,3.45,z*yon)],(.62,.5),8,'top',kap='koyu')
        g.kutu((0,2.2,-5.0*yon),(1.3,1.5,.4),'koyu',at='')
def bayrak(g,d,B): # göndere bağlı kenar z=0; uç -z yönünde (kıçın arkasına); boy B, en B/1.5
    n,m=((9,5),(4,2))[d]; a,b=np.meshgrid(np.linspace(0,1,n),np.linspace(0,1,m),indexing='ij'); P=np.stack([0*a,-b*B/1.5,-a*B],-1); g.izgara(P,uv('bayrak',a,b),ters=0); P2=P.copy(); P2[...,0]-=.02; g.izgara(P2,uv('bayrak',a,b),ters=1)
# ---- boya
def gur(h,w,sy,sx,t): r=np.random.RandomState(t); a=gf(r.rand(h,w),(sy,sx),mode='wrap'); a=(a-a.mean())/a.std(); return a
yum=lambda a,b,x:(lambda k:k*k*(3-2*k))(np.clip((x-a)/(b-a),0,1)); hx=lambda s:A([int(s[i:i+2],16)/255 for i in (0,2,4)])
def kar(c,d,k): k=np.asarray(k)[...,None]; return c*(1-k)+d*k
def boya():
    C=np.full((WY,WX,3),.4); 
    def yaz(ad,c): x0,y0,x1,y1=AT[ad]; C[y0:y1,x0:x1]=c
    def al(ad): x0,y0,x1,y1=AT[ad]; h,w=y1-y0,x1-x0; b,a=np.mgrid[0:h,0:w]; return h,w,a+.5,b+.5
    def celik(h,w,t,ton='717a7f',pas=1.,ps=60,py=30):
        c=np.ones((h,w,3))*hx(ton); g1,g2,g3=gur(h,w,14,24,t),gur(h,w,3,5,t+1),gur(h,w,30,1.2,t+2); c*=(1+.045*g1+.035*g2+.05*g3)[...,None]; b,a=np.mgrid[0:h,0:w]; pn=np.random.RandomState(t+5).rand(h//py+2,w//ps+2); r=b//py; c*=(.94+.12*pn[r,((a+(r%2)*ps//2)//ps)])[...,None]
        cz=((b%py)<1)|(((a+(r%2)*ps//2)%ps)<1); c=kar(c,c*.62,cz*.75); pr=(((b%py)==3)&(a%4<1.5))|((((a+(r%2)*ps//2)%ps)==3)&(b%4<1.5)); c=kar(c,c*1.18,pr*.55); # perçin
        p=yum(1.15,2.2,g2*.5+g3*.9+g1*.5); c=kar(c,hx('6e4327')*(1+.12*g2)[...,None],p*.72*pas); p2=yum(1.7,2.7,g3*.7+g2*.8); c=kar(c,hx('8a5a34'),p2*.6*pas); return np.clip(c,0,1)
    h,w,a,b=al('gov'); z=a/w*115.2-57.6; y=8*(1-b/h)-1.3; c=celik(h,w,1,'6b7479',.75,96,33); g1=gur(h,w,2,3,33); g4=gur(h,w,60,1.6,34)
    c=kar(c,c*.86,yum(1.6,1.2,y)*(y>-.2)); c=kar(c,c*.55,np.exp(-((y-1.32)/.09)**2)*.9) # kuşak zırhı altı gölge
    for yy,ar,za,zs in ((2.55,2.35,-47,49),(4.0,2.35,-49,46)): # lumbozlar + pas akıntısı
        k=np.round((z-za)/ar); zz=k*ar+za; ok=(zz>=za)&(zz<=zs)&((k%7)<6); r=np.hypot(z-zz,(y-yy)*1.0); c=kar(c,hx('9aa2a5'),ok*yum(.42,.34,r)*.8); c=kar(c,hx('14181b'),ok*yum(.31,.25,r)); s=np.exp(-((z-zz)/.13)**2)*yum(yy-1.5,yy-.3,y)*(y<yy-.25)*ok*(.35+.5*(np.sin(k*7.3+yy*3)*.5+.5)); c=kar(c,hx('70442a'),s*.75)
    ak=np.exp(-((z-50.6)/.55)**2)*(y<3.6)*yum(-.5,1.5,y); c=kar(c,hx('74401f'),np.clip(ak*(.8+.25*g4),0,.9))
    for q in (-44,-31,-13,3,19,33,41): c=kar(c,hx('6a4127'),np.exp(-((z-q)/.35)**2)*yum(-.2,1.5,y)*(y<4.9)*np.clip(.45+.3*g4,0,.8)) # güverte suyu olukları
    tz=yum(.55,1.5,y+.28*gur(h,w,3,18,35))*0+yum(1.5,.55,y+.22*gur(h,w,3,14,35)); c=kar(c,hx('99a09c'),tz*.22*(y>.55)); c=kar(c,hx('23262a'),yum(.75,.55,y)); c=kar(c,hx('5b2a22')*(1+.12*g1)[...,None],yum(.02,-.15,y)); c=kar(c,hx('3f4a34'),yum(.25,.05,y)*yum(-.3,0,y)*.6); c=kar(c,c*.7,yum(6.1,6.5,y)); yaz('gov',np.clip(c,0,1))
    h,w,a,b=al('gv'); z=a/w*115.2-57.6; x=(b/h-.5)*19.8; pl=b//4; r=np.random.RandomState(3); t1=r.rand(h//4+2,40)[pl.astype(int),((a+pl*37)//58).astype(int)%40]; c=np.ones((h,w,3))*hx('8d7a5e'); c*=(.86+.26*t1+.05*gur(h,w,2,6,40)+.05*gur(h,w,20,40,41))[...,None]; c=kar(c,c*.55,((b%4)<1)*.65+0.); c=kar(c,hx('4a3d30'),yum(1.1,2.3,gur(h,w,8,16,42))*.45); c=kar(c,hx('5f676b'),yum(.985,1.,np.abs(x)/np.maximum(en(z,6),.2)*1.02)); 
    for q,ww,l in ((41.8,1.0,1.2),(-44,1.1,1.3),(30.5,1,1.3)): c=kar(c,hx('3b3f41'),((np.abs(z-q)<l)&(np.abs(x)<ww))*.85)
    c=kar(c,hx('54483a'),np.exp(-((np.hypot(z-36.5,x)-5.2)/.5)**2)*.5+np.exp(-((np.hypot(z+38.5,x)-5.2)/.5)**2)*.5); yaz('gv',np.clip(c,0,1))
    h,w,a,b=al('celik'); yaz('celik',celik(h,w,50,'828a8c',.62,62,31))
    h,w,a,b=al('pencere'); c=celik(h,w,60,'868d8e',.6,66,45); v=b/h; k=(a%22)-11; pw=(np.abs(k)<7.2)&(v>.18)&(v<.46); c=kar(c,hx('a6a79f'),((np.abs(k)<8.6)&(v>.14)&(v<.50))*.7); c=kar(c,hx('1a2329')*(1.25-.8*(v-.18)/.28)[...,None],pw*.96); c=kar(c,c*.55,(v<.05)*1.+(v>.96)*.6); kp=(np.abs((a%132)-99)<7)&(v>.52)&(v<.97); c=kar(c,hx('3e4548'),kp*.7); yaz('pencere',np.clip(c,0,1))
    h,w,a,b=al('baca'); c=celik(h,w,70,'7b8386',.9,66,40); v=b/h; g=gur(h,w,26,3,72); c=kar(c,hx('17171a'),yum(.215,.18,v+.012*gur(h,w,2,6,73))); c=kar(c,hx('26262a'),yum(.55,.15,v+.06*g)*.55); c=kar(c,hx('8a4f28'),yum(.9,2.,g)*yum(.98,.6,v)*.5); yaz('baca',np.clip(c,0,1))
    h,w,a,b=al('top'); c=celik(h,w,80,'6f787c',.55,99,59); v=b/h; c=kar(c,c*1.12,yum(.55,.3,v)*.8); yaz('top',np.clip(c,0,1))
    for ad,t,k in (('koyu','2b2e30',90),('bez','9b9684',95)): h,w,a,b=al(ad); c=np.ones((h,w,3))*hx(t); c*=(1+.09*gur(h,w,3,5,k)+.06*gur(h,w,14,3,k+1))[...,None]; c=kar(c,hx('54361f'),yum(1.3,2.4,gur(h,w,4,3,k+2))*(.6 if ad=='koyu' else .15)); yaz(ad,np.clip(c,0,1))
    h,w,a,b=al('namlu'); c=celik(h,w,100,'5a6266',.35,148,48); v=b/h; c=kar(c,hx('1c1b1b'),yum(.09,.02,v)); c=kar(c,c*.6,np.exp(-((v-.55)/.012)**2)+np.exp(-((v-.3)/.008)**2)); yaz('namlu',np.clip(c,0,1))
    h,w,a,b=al('tahta'); c=np.ones((h,w,3))*hx('857a68'); r=np.random.RandomState(5).rand(h//9+2); c*=(.88+.22*r[(b//9).astype(int)]+.05*gur(h,w,1,14,110)+.05*gur(h,w,8,20,111))[...,None]; c=kar(c,c*.55,((b%9)<1)*.8); yaz('tahta',np.clip(c,0,1))
    x0,y0,x1,y1=AT['bayrak']; f=Image.open('/tmp/claude-0/s/063057783081/scratchpad/v53/O/ara/bayrak55_d.png').convert('RGB').resize((x1-x0,y1-y0),Image.LANCZOS); yaz('bayrak',np.asarray(f,'f4')/255)
    # gölge/oyuk taşmasın: komşu bölgeler arasındaki 4 px boşluğa kenar rengi
    im=Image.fromarray((np.clip(C,0,1)*255).astype('u1')); im.save(K+'ara/gemi56_d.png'); return np.asarray(im,'f4')/255
def filika(g):
    q=np.linspace(-1,1,9); w=(1-np.abs(q)**2.6)*1.02+.03; zz=q*3.4; kes=((-1,1.15),(-.9,.62),(-.5,.18),(0,0),(.5,.18),(.9,.62),(1,1.15)); P=np.stack([np.c_[w*k,np.full(9,h)+.30*np.abs(q)**2*(h>0),zz] for k,h in kes]); U=uv('tahta',np.linspace(0,1,9)[None]*np.ones((7,1)),np.linspace(0,.9,7)[:,None]*np.ones((1,9))); g.izgara(P,U,ters=1); g.izgara(P*A([.94,1,.98])+A([0,.05,0]),U,ters=0)
    for z in (-1.9,-.4,1.2): g.kutu((0,.78,z),(1.7,.05,.34),'tahta',at='')
    g.boru([(.3,.7,-2.4),(1.9,1.35,1.4)],.045,4,'tahta')
def samandira(g):
    g.boru([(0,-.6,0),(0,-.1,0),(0,.55,0),(0,.75,0)],(.9,1.25,1.25,.95),10,'top',kap=1)
    for k in range(4): a=k*np.pi/2+.4; g.boru([(.85*np.cos(a),.7,.85*np.sin(a)),(.16*np.cos(a),2.7,.16*np.sin(a))],.055,4)
    g.boru([(0,2.55,0),(0,2.75,0),(0,3.25,0),(0,3.4,0)],(.12,.42,.42,.1),8,'koyu',kap=1); g.boru([(0,1.6,0),(0,1.95,0)],(.34,.22),7,'koyu',kap=1,taban=1)
def batik(g): # ortadan kırılmış küçük buharlı teknenin baş yarısı
    n=9; s_=np.linspace(0,1,n); f=1-np.clip((s_-.35)/.65,0,1)**2.1; R=[]
    for y,b,u in ((-2.2,.55,.9),(-.6,.9,.95),(1.2,1,1.),(3.1,1.04,1.06)): R.append(np.c_[np.maximum(3.1*b*f,.03),y+.9*s_**2*(y>1),s_*17*u-6])
    P=np.stack(R); P[:,0,2]+=A([.9,-.5,.6,-.8]); U=uv('gov',.45+.5*np.broadcast_to(s_,(4,n)),np.linspace(.95,.05,4)[:,None]*np.ones((1,n))); M=A([-1,1,1])
    g.izgara(P,U,ters=0); g.izgara(P*M,U,ters=1); g.izgara(P*A([.96,1,.98]),U,ters=1); g.izgara(P*M*A([.96,1,.98]),U,ters=0); E=P[-1]-A([0,.55,0]); D=np.stack([E[3:],E[3:]*M]); g.izgara(D,uv('gv',np.linspace(.4,.55,n-3)[None]*np.ones((2,1)),A([[.2],[.8]])*np.ones((1,n-3))),ters=1); g.izgara(D,uv('gv',np.linspace(.4,.55,n-3)[None]*np.ones((2,1)),A([[.2],[.8]])*np.ones((1,n-3))))
    for z in (-3.5,-1.2,1.0): g.kutu((0,2.4,z),(5.9,.16,.2),'koyu',at='') # açıkta kalan kemereler
    g.boru([(0,2.6,3.2),(.3,11.2,2.2)],(.17,.09),6,'tahta'); g.boru([(-1.9,9.0,2.4),(2.4,9.3,2.5)],.07,4,'tahta'); g.boru([(.3,11,2.2),(0,4.3,11.2)],.035,3,'koyu'); g.kutu((0,3.3,5.6),(2.2,1.2,1.8),'tahta'); g.boru([(1.3,3.1,8.4),(1.3,3.8,8.4)],(.3,.22),6,'koyu',kap=1)
EK=['batik','filika','samandira']; TON=dict(batik=(1.,.66,.47),filika=(.95,.90,.82),samandira=(1.15,.42,.34))
def ekparca(ad):
    g=Ag(); global rs; rs=np.random.RandomState(9); globals()[ad](g); return g.al()
def parca(ad,d):
    g=Ag(); global rs; rs=np.random.RandomState(7)
    if ad=='govde': govde(g,d)
    elif ad.startswith('kule'): kule(g,d,1 if ad=='kule_on' else -1)
    else: bayrak(g,d,6.4 if ad=='bayrak_kic' else 8.4)
    return g.al()
AD=['govde','kule_on','kule_arka','bayrak_kic','bayrak_direk']
def ao(R,GR=None): # köşe ışığı: gövde + kuleler birlikte
    import bpy; from mathutils.bvhtree import BVHTree; from mathutils import Vector
    V=[];F=[];k=0
    for ad in (GR or AD[:3]): p,n,u,i=R[ad]; V.append(p+A(KON.get(ad,(0,0,0)))); F.append(i+k); k+=len(p)
    B=BVHTree.FromPolygons(np.concatenate(V).tolist(),np.concatenate(F).tolist()); n=40; i=np.arange(n)+.5; ph=np.arccos(1-i/n); th=np.pi*(1+5**.5)*i; Y=np.c_[np.cos(th)*np.sin(ph),np.sin(th)*np.sin(ph),np.cos(ph)]
    for ad in (GR or AD):
        p,nr,u,ix=R[ad]; q=p+A(KON.get(ad,(0,0,0))); o=np.ones(len(p))
        if ad[:3]!='bay':
            onb={}
            for j in range(len(p)):
                key=(*np.round(q[j],2),*np.round(nr[j],1))
                if key not in onb:
                    m=nr[j]; h=A([0,1.,0]) if abs(m[1])<.9 else A([1.,0,0]); a=np.cross(h,m); a/=np.linalg.norm(a); b=np.cross(m,a); D=Y[:,:1]*a+Y[:,1:2]*b+Y[:,2:]*m; s=Vector(q[j]+m*.06); w=t=0
                    for e in D:
                        kk=max(.05,e@m); t+=kk; h_=B.ray_cast(s,Vector(e),9.)
                        if h_[0] is None: w+=kk*(1 if e[1]>-.1 else .75)
                        else: w+=kk*min(1,(h_[3]/9)**.8)*.8
                    onb[key]=w/t
                o[j]=onb[key]
        c=np.clip(.30+.74*o,0,1); renkli=ad in EK; R[ad]=[p,nr,u,ix,np.repeat((c*255).round().astype('u1')[:,None],4,1)]; R[ad][4]=(np.clip(c[:,None]*A([*TON.get(ad,(1,1,1)),1.]),0,1)*255).round().astype('u1'); R[ad][4][:,3]=255
def glb(S,img):
    bin_=b''; bv=[]; ac=[]; me=[]; nd=[{'name':'Gemi56','children':[]}]
    def ek(a,tip,ct,mm=0):
        nonlocal bin_
        while len(bin_)%4: bin_+=b'\0'
        bv.append(dict(buffer=0,byteOffset=len(bin_),byteLength=a.nbytes)); bin_+=a.tobytes(); q=dict(bufferView=len(bv)-1,componentType=ct,count=len(a) if a.ndim>1 else a.size,type=tip)
        if mm: q.update(min=a.min(0).tolist(),max=a.max(0).tolist())
        if ct==5121: q['normalized']=True
        ac.append(q); return len(ac)-1
    for d,R in enumerate(S):
        for ad in list(R):
            p,n,u,i,c=R[ad]; pr=dict(attributes=dict(POSITION=ek(p.astype('f4'),'VEC3',5126,1),NORMAL=ek(n.astype('f4'),'VEC3',5126),TEXCOORD_0=ek(u.astype('f4'),'VEC2',5126),COLOR_0=ek(c,'VEC4',5121)),indices=ek(i.astype('u4').ravel(),'SCALAR',5125),material=0); me.append(dict(name=f'{ad}_LOD{d}',primitives=[pr])); nd.append(dict(name=f'{ad}_LOD{d}',mesh=len(me)-1,translation=list(map(float,KON.get(ad,(0,0,0)))))); nd[0]['children'].append(len(nd)-1)
    b=io.BytesIO(); Image.fromarray((img*255).round().astype('u1')).save(b,'PNG'); b=b.getvalue()
    while len(bin_)%4: bin_+=b'\0'
    bv.append(dict(buffer=0,byteOffset=len(bin_),byteLength=len(b))); bin_+=b
    while len(bin_)%4: bin_+=b'\0'
    j=dict(asset=dict(version='2.0'),scene=0,scenes=[dict(nodes=[0])],nodes=nd,meshes=me,accessors=ac,bufferViews=bv,buffers=[dict(byteLength=len(bin_))],images=[dict(name='gemi56_d',bufferView=len(bv)-1,mimeType='image/png')],samplers=[dict(magFilter=9729,minFilter=9987)],textures=[dict(source=0,sampler=0)],materials=[dict(name='gemi56',pbrMetallicRoughness=dict(baseColorTexture=dict(index=0),metallicFactor=0,roughnessFactor=.8))])
    t=json.dumps(j).encode(); t+=b' '*((4-len(t)%4)%4); open(K+'ham/Gemi56.glb','wb').write(struct.pack('<4sIII4s',b'glTF',2,28+len(t)+len(bin_),len(t),b'JSON')+t+struct.pack('<I4s',len(bin_),b'BIN\0')+bin_)
if __name__=='__main__':
    img=boya(); S=[]
    for d in (0,1): R={ad:parca(ad,d) for ad in AD}; print('LOD',d,{ad:len(R[ad][3]) for ad in AD},sum(len(R[ad][3]) for ad in AD),flush=True); ao(R); S.append(R)
    for ad in EK: Q={ad:ekparca(ad)}; print(ad,len(Q[ad][3])); ao(Q,[ad]); S[0][ad]=Q[ad]
    glb(S,img); np.save(K+'ara/s.npy',A([S],dtype=object),allow_pickle=True)

# Harabe sehir ureteci. Koordinat: Unity (x dogu, y yukari, z kuzey). Blender'a: (-x,-z,y)
import math, random
import numpy as np
from shapely.geometry import Polygon, box as sbox, MultiPolygon, Point
from shapely.ops import unary_union
from shapely import affinity
import mapbox_earcut as earcut
DOSE={'Siva1':4.6,'Siva2':5.2,'Siva3':3.4,'Tugla':2.4,'Kesit':1.1,'Beton':3.5,'BetonZemin':3.0,'Ic':3.0,'Asfalt':5,'Asfalt2':5,'Toprak':4,'Moloz':2.2,'Moloz2':3.6,'Kaldirim':2.0,'Ahsap':1.6,'Pas':1.6,'Oluklu':1.8,'Cuval':.5,'Karo':1.8}
MAT=list(DOSE)
class Ag:
    def __init__(s): s.v=[];s.uv=[];s.c=[];s.f=[];s.m=[]
    def ekle(s,P,UV,F,mat,renk):
        b=len(s.v); s.v+=P; s.uv+=UV; s.c+=(renk if isinstance(renk,list) else [renk]*len(P)); s.f+=[tuple(b+i for i in f) for f in F]; s.m+=[MAT.index(mat)]*len(F)
class Dunya:
    def __init__(s): s.ag={}; s.kutu=[]; s.rampa=[]; s.yigin=[]; s.nokta=dict(rehine=[],dusman=[],cati=[],ates=[]); s.is_=[]; s.oda=[]
    def a(s,ad): return s.ag.setdefault(ad,Ag())
    def k(s,c,h,yaw=0,tur=0): s.kutu.append((*c,*h,yaw,tur))
W=Dunya(); rnd=random.Random(41)
def gur(x,y,z=0,o=3.0):
    # ucuz deger gurultusu
    def h(i,j,k): n=math.sin(i*127.1+j*311.7+k*74.7)*43758.5453; return n-math.floor(n)
    x/=o;y/=o;z/=o; i,j,k=map(math.floor,(x,y,z)); f=[t*t*(3-2*t) for t in(x-i,y-j,z-k)]; r=0
    for a in(0,1):
        for b in(0,1):
            for c in(0,1): r+=h(i+a,j+b,k+c)*(f[0] if a else 1-f[0])*(f[1] if b else 1-f[1])*(f[2] if c else 1-f[2])
    return r
class Yer: # yerel -> dunya
    def __init__(s,x,z,yaw,y=0): s.x,s.z,s.yaw,s.y=x,z,math.radians(yaw),y; s.c,s.s=math.cos(s.yaw),math.sin(s.yaw)
    def p(s,q): x,y,z=q; return (s.x+x*s.c+z*s.s, s.y+y, s.z-x*s.s+z*s.c)   # Unity: +yaw saat yonu
    def d(s,q): x,y,z=q; return (x*s.c+z*s.s,y,-x*s.s+z*s.c)
def oy(poly):
    if poly.is_empty: return []
    if poly.geom_type=='Polygon': return [poly]
    return [g for g in getattr(poly,'geoms',[]) if g.geom_type=='Polygon' and g.area>.02]
def delik(c,R,o,u,v,n,tohum,t=0):
    d=sum((c[i]-o[i])*n[i] for i in range(3)); 
    if abs(d)>=R: return None
    r=math.sqrt(R*R-d*d); cu=sum((c[i]-o[i])*u[i] for i in range(3)); cv=sum((c[i]-o[i])*v[i] for i in range(3)); q=random.Random(tohum); N=max(14,int(r*9)); f=[q.random() for _ in range(4)]
    P=[]
    for i in range(N):
        a=2*math.pi*i/N; k=1+.16*math.sin(2*a+f[0]*6)+.10*math.sin(5*a+f[1]*6)+.16*(q.random()-.5); P.append((cu+r*k*math.cos(a),cv+r*k*math.sin(a)))
    g=Polygon(P); return g if g.is_valid else g.buffer(0)
def levha(ad,Y,o,u,v,n,t,poly,on,arka,kesit,renk,kesik=(),isler=(),kol=True,yuz_renk2=None,izgara=1.3,kirik_ton=(.62,.58,.54)):
    """o: yerel baslangic, u,v: eksen, n: on yuz yonu, t: kalinlik (on yuz o+n*t/2)"""
    ham=poly; kir=[]
    for i,(c,R,th) in enumerate(kesik):
        g=delik(c,R,o,u,v,n,th)
        if g is not None and g.intersects(poly): kir.append(g); poly=poly.difference(g)
    if kir: # havada asili kucuk parcalar atilir
        L=oy(poly); mb=max([g.area for g in L] or [0]); poly=MultiPolygon([g for g in L if g.area>max(1.6,.12*mb)])
    A=W.a(ad); kes_top=unary_union(kir) if kir else None
    dn=lambda a,b,s:tuple(o[i]+u[i]*a+v[i]*b+n[i]*s for i in range(3))
    for P in oy(poly):
        P=P.simplify(.01); x0,y0,x1,y1=P.bounds
        # izgara ile bol: kose rengi (is, kir, golge) icin
        nx=max(1,round((x1-x0)/izgara)); ny=max(1,round((y1-y0)/izgara)); par=[P]
        if nx*ny>1: par=[g for i in range(nx) for j in range(ny) for g in oy(P.intersection(sbox(x0+(x1-x0)*i/nx,y0+(y1-y0)*j/ny,x0+(x1-x0)*(i+1)/nx,y0+(y1-y0)*(j+1)/ny)))]
        V=[];idx={};F=[]
        def ek(q):
            k=(round(q[0],3),round(q[1],3))
            if k not in idx: idx[k]=len(V); V.append(q)
            return idx[k]
        for g in par:
            hs=[list(g.exterior.coords)[:-1]]+[list(r.coords)[:-1] for r in g.interiors]; pts=[p for r in hs for p in r]; e=np.cumsum([len(r) for r in hs]).astype(np.uint32)
            tr=earcut.triangulate_float64(np.array(pts,float),e).reshape(-1,3); ix=[ek(p) for p in pts]; F+=[(ix[a],ix[b],ix[c]) for a,b,c in tr if len({ix[a],ix[b],ix[c]})==3]
        # yon: u x v ile n
        cr=(u[1]*v[2]-u[2]*v[1],u[2]*v[0]-u[0]*v[2],u[0]*v[1]-u[1]*v[0]); sg=sum(cr[i]*n[i] for i in range(3))
        def duz(f): a,b,c=(V[i] for i in f); return (b[0]-a[0])*(c[1]-a[1])-(c[0]-a[0])*(b[1]-a[1])>0
        F=[f if duz(f) else f[::-1] for f in F]
        for yon,mat in((1,on),(-1,arka)):
            if mat is None: continue
            Q=[dn(p[0],p[1],yon*t/2) for p in V]; ds=DOSE[mat]; rk=[]
            for q in Q:
                w=Y.p(q); r=list(renk if (yon==1 or yuz_renk2 is None) else yuz_renk2); k=.80+.34*gur(w[0]*1.0,w[1],w[2],4.5)
                if abs(n[1])<.5: k*=.72+.28*min(1,max(0,(w[1]%100)/1.4)) if yon==1 else 1
                for s in isler: k*=s(q,yon,n)
                rk.append(tuple(max(0,min(1,c*k)) for c in r))
            ff=F if (sg>0)==(yon==1) else [f[::-1] for f in F]
            A.ekle([Y.p(q) for q in Q],[(p[0]/ds,p[1]/ds) for p in V],ff,mat,rk)
        # kenar yuzleri
        for r in [P.exterior]+list(P.interiors):
            C=list(r.coords); L=0; ccw=r.is_ccw
            for a,b in zip(C[:-1],C[1:]):
                l=math.hypot(b[0]-a[0],b[1]-a[1]); 
                if l<.004: continue
                m=((a[0]+b[0])/2,(a[1]+b[1])/2); kk=kes_top is not None and kes_top.boundary.distance(Point(m))<.05
                mt=kesit if kk else on or arka; ds=DOSE[mt]; q=[dn(*a,t/2),dn(*b,t/2),dn(*b,-t/2),dn(*a,-t/2)]; rk=kirik_ton if kk else renk; kk2=1
                for s in isler: kk2*=s(q[0],1,n)
                rk=tuple(c*kk2*.9 for c in rk)
                dis=1 if (r is P.exterior) else 1
                f=(0,1,2,3) if (sg>0) else (3,2,1,0)
                if not ccw: f=f[::-1] if r is P.exterior else f[::-1]
                if r is not P.exterior: f=f[::-1] if ccw else f[::-1]
                # dogrula: yuz disari baksin (malzemenin olmadigi yon)
                nu,nv=(b[1]-a[1])/l,-(b[0]-a[0])/l
                if P.contains(Point(m[0]+nu*.01,m[1]+nv*.01)): nu,nv=-nu,-nv
                N=[u[i]*nu+v[i]*nv for i in range(3)]; e1=[q[1][i]-q[0][i] for i in range(3)]; e2=[q[2][i]-q[0][i] for i in range(3)]; X=(e1[1]*e2[2]-e1[2]*e2[1],e1[2]*e2[0]-e1[0]*e2[2],e1[0]*e2[1]-e1[1]*e2[0])
                f=(0,1,2,3) if sum(X[i]*N[i] for i in range(3))>0 else (3,2,1,0)
                A.ekle([Y.p(z) for z in q],[(L/ds,0),((L+l)/ds,0),((L+l)/ds,t/ds),(L/ds,t/ds)],[f],mt,rk); L+=l
    if kol: carp(Y,o,u,v,n,t,poly)
    return poly
def carp(Y,o,u,v,n,t,poly,a=.25):
    """levhayi dikdortgen kutulara boler"""
    if poly.is_empty: return
    from shapely import contains_xy
    x0,y0,x1,y1=poly.bounds; nx=max(1,round((x1-x0)/a)); ny=max(1,round((y1-y0)/a)); sx,sy=(x1-x0)/nx,(y1-y0)/ny
    X,Yy=np.meshgrid(x0+sx*(np.arange(nx)+.5),y0+sy*(np.arange(ny)+.5)); M=contains_xy(poly,X.ravel(),Yy.ravel()).reshape(ny,nx)
    while M.any():
        j,i=np.argwhere(M)[0]; w=1
        while i+w<nx and M[j,i+w]: w+=1
        h=1
        while j+h<ny and M[j+h,i:i+w].all(): h+=1
        M[j:j+h,i:i+w]=False
        if w*sx*h*sy<.10: continue
        cu,cv=x0+(i+w/2)*sx,y0+(j+h/2)*sy; c=[o[k]+u[k]*cu+v[k]*cv for k in range(3)]; yar=[abs(u[k])*w*sx/2+abs(v[k])*h*sy/2+abs(n[k])*t/2 for k in range(3)]
        W.k(Y.p(c),yar,math.degrees(Y.yaw))
def kutu(ad,Y,c,h,mat,renk,kol=True,yaw=0,egim=(0,0),tur=0):
    """c merkez, h yari olcu; yaw: yerel donus; egim: x,z ekseninde yatma (yalniz gorunus)"""
    a=math.radians(yaw); ca,sa=math.cos(a),math.sin(a); ex,ez=map(math.radians,egim); V=[];UV=[];F=[]; ds=DOSE[mat]
    def don(p):
        x,y,z=p; y,z=y*math.cos(ex)-z*math.sin(ex),y*math.sin(ex)+z*math.cos(ex); x,y=x*math.cos(ez)-y*math.sin(ez),x*math.sin(ez)+y*math.cos(ez); return (c[0]+x*ca+z*sa,c[1]+y,c[2]-x*sa+z*ca)
    for ax in range(3):
        for s in(1,-1):
            b,d=[i for i in range(3) if i!=ax]; q=[]
            for i,j in((-1,-1),(1,-1),(1,1),(-1,1)): p=[0,0,0]; p[ax]=s*h[ax]; p[b]=i*h[b]; p[d]=j*h[d]; q.append(tuple(p))
            e1=[q[1][i]-q[0][i] for i in range(3)]; e2=[q[2][i]-q[0][i] for i in range(3)]; X=(e1[1]*e2[2]-e1[2]*e2[1],e1[2]*e2[0]-e1[0]*e2[2],e1[0]*e2[1]-e1[1]*e2[0]); f=(0,1,2,3) if X[ax]*s>0 else (3,2,1,0)
            k=len(V); V+=[Y.p(don(p)) for p in q]; UV+=[((p[b]+h[b])/ds,(p[d]+h[d])/ds) if ax!=0 else ((p[d]+h[d])/ds,(p[b]+h[b])/ds) for p in q]; F.append(tuple(k+i for i in f))
    W.a(ad).ekle(V,UV,F,mat,renk)
    if kol: W.k(Y.p(c),h,math.degrees(Y.yaw)+yaw,tur)
def silindir(ad,Y,c,r,h,mat,renk,n=10,kol=True,ust=True,egim=None,r2=None):
    V=[];UV=[];F=[];ds=DOSE[mat]; r2=r2 or r; eg=egim or (0,0); ex,ez=math.radians(eg[0]),math.radians(eg[1])
    def don(x,y,z): y,z=y*math.cos(ex)-z*math.sin(ex),y*math.sin(ex)+z*math.cos(ex); x,y=x*math.cos(ez)-y*math.sin(ez),x*math.sin(ez)+y*math.cos(ez); return Y.p((c[0]+x,c[1]+y,c[2]+z))
    for i in range(n+1): a=2*math.pi*i/n; V+=[don(r*math.cos(a),0,r*math.sin(a)),don(r2*math.cos(a),h,r2*math.sin(a))]; UV+=[(2*math.pi*r*i/n/ds,0),(2*math.pi*r*i/n/ds,h/ds)]
    F=[(2*i,2*i+1,2*i+3,2*i+2) for i in range(n)]
    if ust:
        for yy,rr,ters in((h,r2,0),(0,r,1)):
            k=len(V); V+=[don(rr*math.cos(2*math.pi*i/n),yy,rr*math.sin(2*math.pi*i/n)) for i in range(n)]; UV+=[(rr*math.cos(2*math.pi*i/n)/ds,rr*math.sin(2*math.pi*i/n)/ds) for i in range(n)]; f=tuple(range(k,k+n)); F.append(f if ters else f[::-1])
    W.a(ad).ekle(V,UV,F,mat,renk)
    if kol: W.k(Y.p((c[0],c[1]+h/2,c[2])),(r*.88,h/2,r*.88),math.degrees(Y.yaw))
def tas(ad,p,b,mat,renk,q=rnd):
    # duzensiz moloz parcasi
    V=[]; s=[b*(.5+q.random()*.7),b*(.25+q.random()*.45),b*(.5+q.random()*.7)]; a=q.random()*6.28; ca,sa=math.cos(a),math.sin(a); t=(q.random()-.5)*.9; ds=DOSE[mat]
    for i in(-1,1):
        for j in(-1,1):
            for k in(-1,1):
                x,y,z=[e*s[n]*(.65+.5*q.random()) for n,e in enumerate((i,j,k))]; x,y=x*math.cos(t)-y*math.sin(t),x*math.sin(t)+y*math.cos(t); V.append((p[0]+x*ca+z*sa,p[1]+y+s[1]*.5,p[2]-x*sa+z*ca))
    F=[(0,1,3,2),(4,6,7,5),(0,4,5,1),(2,3,7,6),(0,2,6,4),(1,5,7,3)]; P=[];U=[];G=[]
    m=[sum(v[i] for v in V)/8 for i in range(3)]
    for f in F:
        q0,q1,q2=[V[i] for i in f[:3]]; e1=[q1[i]-q0[i] for i in range(3)]; e2=[q2[i]-q0[i] for i in range(3)]; X=(e1[1]*e2[2]-e1[2]*e2[1],e1[2]*e2[0]-e1[0]*e2[2],e1[0]*e2[1]-e1[1]*e2[0])
        if sum(X[i]*(q0[i]-m[i]) for i in range(3))<0: f=f[::-1]
        k=len(P); P+=[V[i] for i in f]; U+=[(0,0),(b*1.4/ds,0),(b*1.4/ds,b/ds),(0,b/ds)]; G.append((k,k+1,k+2,k+3))
    W.a(ad).ekle(P,U,G,mat,renk)
def yigin(ad,x,z,R,h,ton=(.52,.49,.455),n=None,y=0,parca=1.0):
    """moloz tepesi: gorunus gurultulu koni, carpisma duzgun koni"""
    W.yigin.append((x,y,z,R,h)); N=max(12,int(R*6)); K=max(4,int(R*1.6)); V=[];UV=[];C=[];F=[]; q=random.Random(int(x*31+z*17)); V.append((x,y+h*1.02,z)); UV.append((x/2.2,z/2.2)); C.append(ton)
    for k in range(1,K+1):
        for i in range(N):
            a=2*math.pi*i/N; r=R*1.06*k/K*(1+(.42*(gur(x+math.cos(a)*2,z+math.sin(a)*2,7,1.1)-.45) if k>K//2 else 0)); yy=h*max(0,1-k/K)*(1+.30*(gur(x+r*math.cos(a),z+r*math.sin(a),0,.9)-.5))+(0.10*(q.random()-.3) if k<K else -.12); px,pz=x+r*math.cos(a),z+r*math.sin(a); V.append((px,y+yy,pz)); UV.append((px/2.2,pz/2.2)); g=.65+.5*gur(px,pz,3,1.2); C.append(tuple(min(1,c*g) for c in ton))
    for i in range(N): F.append((0,1+(i+1)%N,1+i))
    for k in range(K-1):
        for i in range(N): a,b=1+k*N+i,1+k*N+(i+1)%N; F.append((a,b,b+N,a+N))
    W.a(ad).ekle(V,UV,F,'Moloz',C)
    for _ in range(int(R*R*2.6*parca)):
        a=q.random()*6.28; r=R*1.25*math.sqrt(q.random()); b=.10+.34*q.random()**2.2; m=q.choice(['Beton','Kesit','Siva1','Beton','Moloz2']); g=.55+.4*q.random(); tas(ad,(x+r*math.cos(a),y+max(0,h*(1-r/R))-.03,z+r*math.sin(a)),b,m,(g,g*.97,g*.93),q)
    for _ in range(int(R*1.2)): # insaat demiri
        a=q.random()*6.28; r=R*.8*q.random(); demir(ad,(x+r*math.cos(a),y+h*(1-r/R)-.1,z+r*math.sin(a)),(q.random()-.5,.9,q.random()-.5),.5+q.random()*.9)
def demir(ad,p,yon,l,r=.012,renk=(.42,.34,.30)):
    n=math.sqrt(sum(a*a for a in yon)); d=[a/n for a in yon]; y=(1,0,0) if abs(d[0])<.8 else (0,0,1); e=(d[1]*y[2]-d[2]*y[1],d[2]*y[0]-d[0]*y[2],d[0]*y[1]-d[1]*y[0]); g=(d[1]*e[2]-d[2]*e[1],d[2]*e[0]-d[0]*e[2],d[0]*e[1]-d[1]*e[0]); V=[]
    for s in(0,l):
        for i in range(3): a=i*2.094; V.append(tuple(p[k]+d[k]*s+(e[k]*math.cos(a)+g[k]*math.sin(a))*r for k in range(3)))
    W.a(ad).ekle(V,[(0,0),(.3,0),(.6,0),(0,l),(.3,l),(.6,l)],[(0,3,4,1),(1,4,5,2),(2,5,3,0)],'Pas',renk)

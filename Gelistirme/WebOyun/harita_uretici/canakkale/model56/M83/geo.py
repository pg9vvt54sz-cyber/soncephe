# Zırhlı paletli taşıyıcı (özgün tasarım): parça listesi. Uzay oyunla aynı: +z ileri, +x sol, y yukarı, metre.
import numpy as np
A=np.array; PI=np.pi
CAM,CELIK,LASTIK,CAMX,SARI,KALKAN,KARA,FAR,KUTU,CIPLAK,KIRM,ACIK=range(12) # malzeme kodları
def birim(v): return v/np.maximum(np.linalg.norm(v,axis=-1,keepdims=True),1e-12)
def Rx(a): c,s=np.cos(a),np.sin(a); return A([[1,0,0],[0,c,-s],[0,s,c]])
def Ry(a): c,s=np.cos(a),np.sin(a); return A([[c,0,s],[0,1,0],[-s,0,c]])
def Rz(a): c,s=np.cos(a),np.sin(a); return A([[c,-s,0],[s,c,0],[0,0,1]])
class Parca:
    def __init__(s,ad,dg,m,V,F,ay=0,yum=0,yog=1.,gizli=0,ek=0): s.ad,s.dg,s.m,s.V,s.F,s.ay,s.yum,s.yog,s.gizli,s.ek=ad,dg,m,A(V,float),[list(f) for f in F],ay,yum,yog,gizli,ek
    def don(s,R): s.V=s.V@R.T; return s
    def git(s,*t): s.V=s.V+A(t,float); return s
def _dis(V,F): # yüzler dışa baksın (dışbükey parça)
    c=V.mean(0); O=[]
    for f in F:
        P=V[f]; n=np.cross(P[1]-P[0],P[2]-P[1]); O.append(f if n@(P.mean(0)-c)>0 else f[::-1])
    return O
def kutu(w,h,d,at=(),ust=(1,1),k=0): # at: çizilmeyecek yüzler; ust: üst yüzün x,z oranı; k: üst kenar pahı
    w,h,d=w/2,h/2,d/2; a,b=ust; V=A([[-w,-h,-d],[w,-h,-d],[w,-h,d],[-w,-h,d],[-w*a,h,-d*b],[w*a,h,-d*b],[w*a,h,d*b],[-w*a,h,d*b]]); F=dict(a=[0,1,2,3],u=[4,5,6,7],k=[0,1,5,4],s=[1,2,6,5],o=[2,3,7,6],g=[3,0,4,7])
    if k: # üst kenar pahlı
        V[4:,1]=h-k; U=A([[-w*a+k,h,-d*b+k],[w*a-k,h,-d*b+k],[w*a-k,h,d*b-k],[-w*a+k,h,d*b-k]]); V=np.r_[V,U]; F['u']=[8,9,10,11]; P=[[4,5,9,8],[5,6,10,9],[6,7,11,10],[7,4,8,11]]
    else: P=[]
    L=[v for q,v in F.items() if q not in at]+P; return V,_dis(V,L)
def sil(r1,r2,h,n,ek='y',kap=(1,1),faz=0,pah=0): # r1 altta, r2 üstte
    t=np.arange(n)/n*2*PI+faz; c,s=np.cos(t),np.sin(t); H=[(-h/2,r1),(h/2,r2)] if not pah else [(-h/2,r1-pah),(-h/2+pah,r1),(h/2-pah,r2),(h/2,r2-pah)]; V=np.concatenate([np.c_[c*r,np.full(n,y),s*r] for y,r in H]); F=[]
    for j in range(len(H)-1):
        for i in range(n): a,b=j*n+i,j*n+(i+1)%n; F.append([a,a+n,b+n,b])
    if kap[0]: F.append(list(range(n)))
    if kap[1]: F.append([(len(H)-1)*n+i for i in range(n)][::-1])
    if ek=='z': V=V@Rx(PI/2).T
    if ek=='x': V=V@Rz(-PI/2).T
    return V,_dis2(V,F)
def _dis2(V,F): return _dis(V,F)
def halka(H,n,faz=0): # kapalı kesit [(r,y)...] dönel; kesit saat yönü tersine
    t=np.arange(n)/n*2*PI+faz; c,s=np.cos(t),np.sin(t); m=len(H); V=np.concatenate([np.c_[c*r,np.full(n,y),s*r] for r,y in H]); F=[]
    for j in range(m):
        for i in range(n): k=(j+1)%m; F.append([j*n+i,k*n+i,k*n+(i+1)%n,j*n+(i+1)%n])
    # yön: kesitin dışı
    G=A(H,float); alan=sum(G[j,0]*G[(j+1)%m,1]-G[(j+1)%m,0]*G[j,1] for j in range(m)); return V,(F if alan>0 else [f[::-1] for f in F])
def cubuk(a,b,r,n=6,r2=None,kap=1): # iki nokta arası silindir
    a,b=A(a,float),A(b,float); d=b-a; L=np.linalg.norm(d); d/=L; h=A([0,0,1.]) if abs(d[2])<.9 else A([1.,0,0]); x=birim(np.cross(h,d)); z=np.cross(x,d); V,F=sil(r,r if r2 is None else r2,L,n,kap=(kap,kap)); return V@np.stack([x,d,z])+(a+b)/2,F
def yol(P,r,n=5): # köşeli boru
    Vs,Fs,k=[],[],0
    for a,b in zip(P[:-1],P[1:]): V,F=cubuk(a,b,r,n); Vs.append(V); Fs+=[[i+k for i in f] for f in F]; k+=len(V)
    return np.concatenate(Vs),Fs
def bir(*L):
    Vs,Fs,k=[],[],0
    for V,F in L: Vs.append(A(V,float)); Fs+=[[i+k for i in f] for f in F]; k+=len(V)
    return np.concatenate(Vs),Fs
def yt(q,R=None,t=(0,0,0)): V,F=q; V=A(V,float); V=V@R.T if R is not None else V; return V+A(t,float),F
def kati(Dz,B=4.): # yarı uzayların kesişimi: Dz=[(n,d)] n·p<=d
    P=[[( -B,-B,-B),(-B,B,-B),(-B,B,B),(-B,-B,B)],[(B,-B,-B),(B,-B,B),(B,B,B),(B,B,-B)],[(-B,-B,-B),(-B,-B,B),(B,-B,B),(B,-B,-B)],[(-B,B,-B),(B,B,-B),(B,B,B),(-B,B,B)],[(-B,-B,-B),(B,-B,-B),(B,B,-B),(-B,B,-B)],[(-B,-B,B),(-B,B,B),(B,B,B),(B,-B,B)]]; P=[A(p,float) for p in P]
    for n,d in Dz:
        n=A(n,float); L=np.linalg.norm(n); n=n/L; d=d/L; Y=[]; S=[]
        for p in P:
            q=p@n-d; o=[]
            for i in range(len(p)):
                a,b=q[i],q[(i+1)%len(p)]
                if a<=1e-9: o.append(p[i])
                if (a<-1e-9 and b>1e-9) or (a>1e-9 and b<-1e-9): x=p[i]+(p[(i+1)%len(p)]-p[i])*(a/(a-b)); o.append(x); S.append(x)
            if len(o)>2: Y.append(A(o))
        if S:
            S=A(S); u=np.unique(np.round(S,6),axis=0); c=u.mean(0); h=birim(u[np.argmax(np.linalg.norm(u-c,axis=1))]-c); g=np.cross(n,h); Y.append(u[np.argsort(np.arctan2((u-c)@g,(u-c)@h))])
        P=Y
    V=np.unique(np.round(np.concatenate(P),5),axis=0); F=[]
    for p in P:
        f=[int(np.argmin(((V-x)**2).sum(1))) for x in p]; f=[a for i,a in enumerate(f) if a!=f[i-1]]
        if len(f)>2: F.append(f)
    return V,_dis(V,F)
def duzlem(a,b,c): a,b,c=A(a,float),A(b,float),A(c,float); n=birim(np.cross(b-a,c-a)); return n,n@a
# ---- ölçüler
TX=1.045; TW=.40; R0=.29; YTZ=[1.72,1.02,.32,-.38,-1.08,-1.78]; ON=(2.36,.60,.25); AR=(-2.48,.55,.25); PK=.038 # palet: iz ortası, en; yol tekeri; ön/arka çember (z,y,r); bakla kalınlığı
N_B=64; TAV=1.95; HK=A([-.33,TAV,.48]); PV=A([0,.62,.84]); WO=A([0,.03,-.36]) # tavan, halka yeri, silah mili (halkaya göre), silah kökü (mile göre)
def palet_yol(): # (z,y) kapalı eğri: bakla ortası
    r=R0+PK/2; L=[]; C=[(YTZ[0]+.10,R0+PK/2+.005,r),(ON[0],ON[1],ON[2]+PK/2),(AR[0],AR[1],AR[2]+PK/2),(YTZ[-1]-.10,R0+PK/2+.005,r)]
    # dış teğetler, saat yönü: alt ön → ön çember → üst → arka çember → alt
    n=len(C); T=[]
    for i in range(n):
        z0,y0,r0=C[i]; z1,y1,r1=C[(i+1)%n]; d=A([z1-z0,y1-y0]); D=np.hypot(*d); u=d/D; k=(r0-r1)/D; w=np.sqrt(1-k*k); nn=A([u[1],-u[0]]); m=u*k+nn*w; T.append((A([z0,y0])+m*r0,A([z1,y1])+m*r1))
    P=[]
    for i in range(n):
        a=T[i-1][1]; b=T[i][0]; z,y,r=C[i]; t0=np.arctan2(a[1]-y,a[0]-z); t1=np.arctan2(b[1]-y,b[0]-z); t1+=2*PI*np.ceil((t0-t1)/(2*PI)-1e-6)
        for t in np.linspace(t0,t1,14): P.append([z+r*np.cos(t),y+r*np.sin(t)])
        if i==1: # üstte hafif sarkma
            c,e=T[i]; 
            for t in np.linspace(0,1,16)[1:-1]: q=c+(e-c)*t; P.append([q[0],q[1]-.035*np.sin(t*PI*4)**2])
    P=A(P); q=np.r_[P,P[:1]]; return q
def palet_yer(n=N_B):
    q=palet_yol(); s=np.r_[0,np.cumsum(np.linalg.norm(np.diff(q,axis=0),axis=1))]; t=(np.arange(n)+.5)/n*s[-1]; h=s[-1]/n*.5; at=lambda x:np.stack([np.interp(x%s[-1],s,q[:,j]) for j in (0,1)],-1); a,b=at(t-h*.9),at(t+h*.9); return (at(t),birim(b-a),s[-1]/n)
def parcalar(d):
    L=[]; ek=lambda ad,dg,m,q,**k: L.append(Parca(ad,dg,m,q[0],q[1],**k)); n_=lambda a,b,c=6: (a,b,c)[d]
    G='govde'
    # ---- gövde katıları
    yanE=1.235; yanU=1.06; Y0=.98
    kab=[((yanU*0+(TAV-Y0),(yanE-yanU),0),0)] # yer tutucu
    sx,sy=(TAV-Y0),(yanE-yanU); kab=[((s*sx,sy,0),sx*yanE+sy*Y0) for s in (1,-1)]+[((0,1,0),TAV),((0,-1,0),-Y0+.02),((0,.10,-1),2.95+.10*Y0),duz_on((0,TAV,1.10),(0,1.33,1.78))]+[((s*1,1.15,0),yanU-.055+1.15*TAV) for s in (1,-1)]
    ek('kabin',G,CAM,kati(kab),yog=1.05)
    ek('kaput',G,CAM,kati([((s*1.,.0,.10),1.20+.10*1.6) for s in (1,-1)]+[duz_on((0,1.36,1.70),(0,1.13,2.98)),((0,-1,0),-.92),((0,-.55,1),2.98-.55*1.10),((0,0,-1),-1.2)]),yog=1.)
    ek('burun',G,CAM,kati([((s,0,0),.80) for s in (1,-1)]+[((0,1,0),.94),((0,-.95,1),2.93-.95*.94),((0,-1,0),-.36),((0,0,-1),-1.9)]),yog=.6)
    ek('alt',G,CAM,kati([((s,0,0),.80) for s in (1,-1)]+[((0,1,0),1.0),((0,-1,0),-.36),((0,0,1),2.1),((0,-.35,-1),2.80-.35*.36)]),yog=.45)
    # çamurluk: palet üstünde, kaburgalı, önü yuvarlak inen
    prof=[(-2.97,1.0),(-2.97,.66),(-2.80,.60),(2.30,.60),(2.62,.52),(2.86,.56),(2.93,.72),(2.84,.90),(2.60,1.02)] if d<2 else [(-2.97,1.0),(-2.97,.64),(2.62,.56),(2.93,.72),(2.60,1.02)]
    x0,x1=.80,1.30; m=len(prof); V=[[x0,y,z] for z,y in prof]+[[x1,y,z] for z,y in prof]; F=[list(range(m))[::-1],[m+i for i in range(m)]]+[[i,(i+1)%m,m+(i+1)%m,m+i] for i in range(m)]
    # alt yüz atılır (palet boşluğu): yan etek ince levha olur
    V=A(V); pf=[(z,y) for z,y in prof]; dis=[[1.262,y,z] for z,y in prof]+[[1.300,y,z] for z,y in prof]; F2=_dis(A(dis),[list(range(m))[::-1],[m+i for i in range(m)]]+[[i,(i+1)%m,m+(i+1)%m,m+i] for i in range(m)]); ek('etek',G,CAM,(dis,F2),ay=1,yog=1.05)
    ust=[p for p in prof if p[1]>.70 or p[0]>2.5]; ust=[(-2.97,.98)]+[(2.60,1.0),(2.85,.885),(2.92,.72),(2.86,.56)] if d<2 else [(-2.97,.98),(2.60,1.0),(2.92,.72)]
    k=len(ust); V=[[.79,y,z] for z,y in ust]+[[1.27,y,z] for z,y in ust]; V+= [[.79,y-.02,z-.01] for z,y in ust]+[[1.27,y-.02,z-.01] for z,y in ust]; F=[[i,i+k,i+k+1,i+1] for i in range(k-1)]+([[2*k+i,2*k+i+1,3*k+i+1,3*k+i] for i in range(k-1)] if d==0 else []); F=[f if (np.cross(A(V[f[1]])-A(V[f[0]]),A(V[f[2]])-A(V[f[1]]))[1]>0)==(j<k-1) else f[::-1] for j,f in enumerate(F)]; ek('camurluk',G,CAM,(V,F),ay=1,yog=.8,yum=1)
    if d<2:
        for i,y in enumerate((.68,.75,.82,.89)): ek(f'kaburga{i}',G,CAM,yt(kutu(.022,.030,5.25 if i else 5.1,at=('g',)),t=(1.305,y,-.24)),ay=1,yog=.7)
    if d<2:
        ek('arkakutu',G,CAM,yt(kutu(.42,.36,.34,ust=(1,.86),k=.02 if d==0 else 0),t=(1.04,.80,-2.98)),ay=1,yog=.8)
    # ---- camlar: çerçeve + cam. Yan duvar düzlemi x=yanE-(y-Y0)*sy/sx
    wx=lambda y:yanE-(y-Y0)*sy/sx; eg=np.arctan2(sy,sx)
    def pencere(ad,z0,z1,y0,y1,on=None,c=.035): # on: ön kenarın üstte kayması (yamuk)
        zz=[z0,z1,z1-(on or 0),z0]; yy=[y0,y0,y1,y1]; dn=A([sx,sy,0])/np.hypot(sx,sy); P=A([[wx(y),y,z] for z,y in zip(zz,yy)]); c0=P.mean(0); O=c0+(P-c0)*A([1,1+c*2/(y1-y0),1+c*2/(z1-z0)]); O[:,0]=[wx(y) for y in O[:,1]]
        t=.028; V=np.r_[O,O+dn*t,P+dn*t,P+dn*.006]; F=[]
        for i in range(4): j=(i+1)%4; F+=[[i,j,4+j,4+i],[4+i,4+j,8+j,8+i],[8+i,8+j,12+j,12+i]]
        c1=V.mean(0); F=[yon(V,f,(V[f].mean(0)-c1)*A([1,1,1]) if q%3==0 else dn if q%3==1 else -(V[f].mean(0)-c1)+dn*.01) for q,f in enumerate(F)]
        if d<2: ek(ad+'_c',G,CAM,(V,F),ay=1)
        ek(ad,G,CAMX,((P+dn*.007),[yon(P,[0,1,2,3],dn)]),ay=1,yog=.8)
    pencere('cam1',-2.42,-1.32,1.40,1.71); pencere('cam2',-1.02,.12,1.40,1.71); pencere('cam3',.52,1.36,1.32,1.74,.30)
    # ön cam: iki yatık levha
    a,b=A([0,1.33,1.78]),A([0,TAV,1.10]); u=birim(b-a); nn=birim(A([0,-u[2],u[1]])*A([0,1,1])); nn=nn if nn[1]>0 else -nn
    for s,nm in ((1,'on1'),):
        P=A([a+u*.10+A([.06,0,0]),a+u*.10+A([.98,0,0]),a+u*.76+A([.90,0,0]),a+u*.76+A([.06,0,0])]); c0=P.mean(0); O=c0+(P-c0)*1.0; O=O+birim(P-c0)*.045; t=.03; V=np.r_[O,O+nn*t,P+nn*t,P+nn*.006]; F=[]
        for i in range(4): j=(i+1)%4; F+=[[i,j,4+j,4+i],[4+i,4+j,8+j,8+i],[8+i,8+j,12+j,12+i]]
        c1=V.mean(0); F=[yon(V,f,(V[f].mean(0)-c1) if q%3==0 else nn if q%3==1 else -(V[f].mean(0)-c1)+nn*.01) for q,f in enumerate(F)]
        if d<2: ek('oncam_c',G,CAM,(V,F),ay=1)
        ek('oncam',G,CAMX,(P+nn*.007,[yon(P,[0,1,2,3],nn)]),ay=1,yog=.8)
        if d==0: ek('silecek',G,CELIK,cubuk(a+u*.09+A([.5,0,0])+nn*.03,a+u*.55+A([.30,0,0])+nn*.03,.007,4),ay=1,yog=.6)
    # kaput kapağı ve ızgara
    a,b=A([0,1.36,1.70]),A([0,1.13,2.98]); hz=birim(b-a); hn=A([0,hz[2],-hz[1]]); hn=hn if hn[1]>0 else -hn; Rk=np.stack([A([1.,0,0]),hn,hz],1)
    if d<2: ek('kaputkap',G,CAM,yt(kutu(1.56,.022,.94,at=('a',),k=.012 if d==0 else 0),Rk,(a+b)/2+hz*.10+hn*.008),yog=1.)
    if d==0:
        for i in range(5): ek(f'izgara{i}',G,KARA,yt(kutu(.30,.02,.022,at=('a',)),Rk,(a+b)/2+hz*(-.12+i*.05)+hn*.026+A([-.42,0,0])),yog=.7)
        for z in (-.2,.36): ek(f'kmen{z}',G,CELIK,yt(kutu(.10,.03,.05,at=('a',)),Rk,(a+b)/2+hz*z+hn*.02+A([.80,0,0])),ay=1,yog=.6)
        ek('tutamak_k',G,CELIK,yol([a+hz*1.08+A([.16,0,0])+hn*.02,a+hz*1.08+A([.16,0,0])+hn*.06,a+hz*1.08+A([-.16,0,0])+hn*.06,a+hz*1.08+A([-.16,0,0])+hn*.02],.010,4),yog=.6)
    # farlar + koruma, çeki kancası, tampon
    if d<2:
        ek('far',G,CELIK,yt(sil(.085,.10,.14,n_(12,6),'z',kap=(1,0)),t=(1.05,1.03,2.60)),ay=1,yum=1); ek('farcam',G,FAR,yt(sil(.092,.092,.01,n_(12,6),'z',kap=(0,1)),t=(1.05,1.03,2.675)),ay=1,yum=1)
        ek('kanca',G,CELIK,yt(kutu(.07,.12,.13),t=(.46,.70,2.78)),ay=1,yog=.6)
        ek('tampon',G,CELIK,yt(kutu(1.72,.10,.07,k=.0),t=(0,.98,2.985)),yog=.7)
    if d==0:
        ek('farkor',G,CELIK,yol([(1.18,1.0,2.60),(1.18,1.18,2.68),(.92,1.18,2.68),(.92,1.0,2.60)],.011,5),ay=1,yog=.6)
        ek('basamak',G,CELIK,yol([(1.31,.78,1.02),(1.38,.76,1.02),(1.38,.76,1.32),(1.31,.78,1.32)],.012,4),ay=1,yog=.6)
        ek('kapikol',G,CELIK,yt(kutu(.03,.025,.14),t=(wx(1.24)+.03,1.24,.62)),ay=1,yog=.6)
        for z in (.50,): 
            for y in (1.18,1.60): ek(f'mente{y}',G,CELIK,yt(kutu(.03,.09,.05),t=(wx(y)+.012,y,z-.06)),ay=1,yog=.5)
        for z in (-1.87,-.45): ek(f'mazgal{z}',G,CELIK,yt(sil(.055,.045,.03,8,'x'),t=(wx(1.24)+.012,1.24,z)),ay=1,yog=.7)
    # aynalar
    ek('ayna',G,CELIK,yt(kutu(.15,.25,.035,k=0),Ry(.12),(1.36,1.52,1.62)),ay=1,yog=.8)
    if d<2: ek('aynakol',G,CELIK,yol([(1.18,1.30,1.60),(1.30,1.36,1.62),(1.36,1.42,1.62)],.013,n_(5,3)),ay=1,yog=.5)
    if d<2:
        ek('anten',G,KARA,cubuk((1.00,1.42,1.52),(1.02,3.55,1.38),.010,n_(4,3),.004,0),yog=.3); ek('antend',G,CELIK,yt(sil(.045,.028,.16,n_(8,4)),t=(1.0,1.42,1.52)),yog=.7)
    # ---- tavan: halka tabanı, kubbe, kapaklar, boru
    hx,_,hzz=HK
    if d<2: ek('taban',G,CAM,yt(sil(.60,.56,.09,n_(20,12),kap=(0,1),pah=0),t=(hx,TAV+.045,hzz)),yum=1)
    ek('kuyu',G,KARA,yt(sil(.45,.45,.004,n_(16,10),kap=(0,1)),t=(hx,TAV+.094,hzz)),yog=.3)
    ek('kubbe_t',G,CAM,yt(sil(.36,.33,.08,n_(16,8),kap=(0,1)),t=(.50,TAV+.04,.62)),yum=1)
    if d<2: ek('kubbe',G,CAM,yt(sil(.29,.17,.07,n_(16,8),kap=(0,1)),t=(.50,TAV+.115,.62)),yum=1)
    if d==0:
        for i in range(3): a=PI/2+(i-1)*.8; ek(f'periskop{i}',G,CELIK,yt(kutu(.10,.055,.05),Ry(PI/2-a),(.50+np.cos(a)*.345,TAV+.10,.62+np.sin(a)*.345)),yog=.6)
        ek('kubbekol',G,CELIK,yol([(.42,TAV+.15,.62),(.42,TAV+.19,.62),(.58,TAV+.19,.62),(.58,TAV+.15,.62)],.010,4),yog=.5)
    # ortadaki yükseltilmiş kapak
    ek('piramit',G,CAM,yt(kutu(1.06,.10,.86,at=('a',),ust=(.30,.30)),t=(0,TAV+.05,-.55)),yog=1.05)
    if d==0:
        for s in (-1,1): ek(f'pirmen{s}',G,CELIK,yt(kutu(.06,.03,.12),t=(s*.52,TAV+.02,-.75)),yog=.5)
    for s in (0,):
        ek('kapak',G,ACIK,yt(kutu(.70,.045,.66,at=('a',),k=.015 if d==0 else 0),t=(.40,TAV+.025,-1.62)),ay=1)
        if d==0:
            ek('kapaktut',G,CELIK,yol([(.28,TAV+.045,-1.84),(.28,TAV+.085,-1.84),(.52,TAV+.085,-1.84),(.52,TAV+.045,-1.84)],.010,4),ay=1,yog=.5)
            for x in (.18,.62): ek(f'kapmen{x}',G,CELIK,yt(kutu(.09,.035,.07),t=(x,TAV+.03,-1.28)),ay=1,yog=.5)
    if d<2:
        ek('boru',G,CELIK,cubuk((.90,TAV+.075,-2.35),(.90,TAV+.075,.15),.034,n_(8,5)),yum=1,yog=.7)
        for z in (-2.42,.22): ek(f'borub{z}',G,SARI,yt(sil(.048,.048,.16,n_(8,5),'z'),t=(.90,TAV+.075,z)),yum=1,yog=.6)
    if d==0:
        for z in (-1.9,-.6): ek(f'boruk{z}',G,CELIK,yt(kutu(.05,.08,.05),t=(.90,TAV+.03,z)),yog=.5)
        ek('korkuluk',G,CELIK,yol([(-.93,TAV,-2.5),(-.93,TAV+.09,-2.45),(-.93,TAV+.09,-.35),(-.93,TAV,-.30)],.013,5),yog=.5)
        for z in (-1.75,-1.05): ek(f'korkd{z}',G,CELIK,cubuk((-.93,TAV,z),(-.93,TAV+.09,z),.011,4),yog=.4)
    # ---- arka kapılar
    zr=lambda y:-2.95-.10*(Y0-y)*-1*-1 if 0 else -(2.95-.10*(y-Y0)); er=np.arctan(.10); Ra=Rx(er)
    kp=yt(kutu(.80,.80,.05,at=('k',)),t=(0,0,0))
    V,F=kutu(.80,.80,.05); V=V@Rx(0).T; ek('arkakapi',G,CAM,yt((V,F),Rx(er),(.43,1.44,zr(1.44)-.02)),ay=1)
    if d==0:
        for i,(p,q) in enumerate((((-.30,-.30),(.30,.30)),((-.30,.30),(.30,-.30)))):
            c=A([.43,1.44,zr(1.44)-.05]); ek(f'capraz{i}',G,CAM,yt(kutu(.045,.84,.022),Rx(er)@Rz(PI/4*(1 if i else -1)),c),ay=1,yog=.7)
        ek('kapikolu',G,CELIK,yt(kutu(.03,.30,.035),Rx(er),(.10,1.40,zr(1.40)-.07)),ay=1,yog=.6)
        for y in (1.18,1.70): ek(f'arkamen{y}',G,CELIK,yt(kutu(.07,.11,.05),Rx(er),(.85,y,zr(y)-.02)),ay=1,yog=.5)
        ek('arkabas',G,CELIK,yol([(-.55,.86,-2.92),(-.55,.80,-3.06),(.55,.80,-3.06),(.55,.86,-2.92)],.018,5),yog=.5)
        ek('cekidemir',G,CELIK,yt(kutu(.16,.14,.16),t=(0,.62,-2.86)),yog=.6)
        for x in (1.02,): ek('stop',G,KIRM,yt(kutu(.10,.06,.02),t=(x,.86,-3.145)),ay=1,yog=.7)
    # yakıt bidonu ve alet sandığı (yan arka)
    if d<2: ek('sandik',G,KUTU,yt(kutu(.24,.17,.62,k=.012 if d==0 else 0),t=(1.12,1.075,-.35)),yog=.8,gizli=1); 
    if d==0:
        ek('kurek',G,KUTU,cubuk((-1.225,1.13,-1.7),(-1.225,1.13,-.6),.014,5),yog=.5); ek('kurekb',G,CELIK,yt(kutu(.02,.17,.24),t=(-1.235,1.13,-.50)),yog=.6)
    # ---- tekerler (sol; sağ ayna). ek=(y,z,r) dönme ekseni
    nw=n_(14,12,6)
    def teker(ad,z,y,r,lst,dis=0):
        w=.30
        if d==0:
            q=halka([(r,-w/2),(r,w/2),(r-lst,w/2),(r-lst-.015,w/2-.05),(.10,w/2-.075),(.085,w/2-.01),(0.001,w/2-.01),(0.001,-w/2)],nw); V,F=q; V=V@Rz(-PI/2).T
            F=[f for f in F if len(set(map(tuple,np.round(V[f],4))))>2]; F=[f for f in F if not (np.abs(V[f][:,0]+w/2)<1e-6).all()]; ek(ad,'teker',LASTIK if lst>.03 else CELIK,yt((V,F),t=(TX+.02,y,z)),ay=1,yum=1,yog=1.,ek=(y,z,r))
        else: ek(ad,'teker',LASTIK,yt(sil(r,r,w,nw,'x',kap=(0,1)),t=(TX+.02,y,z)),ay=1,yum=1,ek=(y,z,r))
    if d<2:
        for i,z in enumerate(YTZ): teker(f'yol{i}',z,R0+PK+.005,R0,.055)
        teker('oncember',ON[0],ON[1],ON[2],.025); teker('arkacember',AR[0],AR[1],AR[2],.055)
        if d==0:
            for i,z in enumerate((1.1,-.35,-1.7)): teker(f'ust{i}',z,.735,.075,.02)
    # ---- palet
    P,T,adim=palet_yer(); 
    if d<2:
        w=TW; b=adim*.86; h=PK
        if d==0: q=bir(yt(kutu(w,h*.62,b)),yt(kutu(w*.94,.022,b*.34,at=('a',),ust=(1,.6)),t=(0,h*.31+.011,0)))
        else: V,F=kutu(w,h,adim*.98,at=('a','s','g')); q=(V,F)
        for i in range(N_B):
            z,y=P[i]; tz,ty=T[i]; R=np.stack([A([1.,0,0]),A([0,-tz,ty])*1.,A([0,ty,tz])],1); R[:,1]=np.cross(R[:,2],R[:,0]) # yerel +y dışa
            dis=R[:,1]; 
            c=A([0,.62,0]); 
            if dis@(A([0,y,z])-A([0,.45,0]))<0: R=R@np.diag([-1.,-1.,1.])
            ek(f'bakla{i}','palet',CELIK,yt(q,R,(TX,y,z)),ay=1,yog=1.1)
    else:
        pr=palet_yol()[:-1][::4]; m=len(pr); V=[[TX-TW/2,y,z] for z,y in pr]+[[TX+TW/2,y,z] for z,y in pr]; V=A(V); F=[[i,(i+1)%m,m+(i+1)%m,m+i] for i in range(m)]; F=_dis(V,F); F.append(yon(V,[m+i for i in range(m)],A([1.,0,0]))); ek('palet','palet',KARA,(V,F),ay=1)
    # ==== kule: dönen halka (yerel; HK'ye göre)
    H='halka'; n=n_(16,12,8)
    ek('halka',H,CELIK,halka([(.535,.095),(.555,.13),(.545,.255),(.505,.285),(.455,.285),(.455,.255)][:(6 if d<2 else 6)],n,PI/n),yog=1.); ek('halkaic',H,SARI,halka_ic(.455,.095,.255,n,PI/n),yog=1.)
    if d==0:
        for i in range(8): a=(i+.5)/8*2*PI; ek(f'hciv{i}',H,CIPLAK,yt(kutu(.05,.05,.022),Ry(-a+PI/2),(np.cos(a)*.556,.185,np.sin(a)*.556)),yog=.6)
    # kollar + dikme
    if d<2:
        for s in (1,-1):
            ek(f'kol{s}',H,CELIK,cubuk((s*.40,.20,.38),(s*.05,.24,.84),.030,n_(6,4)),yum=1,yog=.8)
            if d==0: ek(f'kolm{s}',H,CELIK,yt(kutu(.13,.11,.11),t=(s*.40,.205,.38)),yog=.7)
        ek('dikme',H,CELIK,yt(sil(.045,.036,.34,n_(10,5)),t=(0,.36,.84)),yum=1); 
    if d==0:
        ek('dikmet',H,CELIK,yt(sil(.065,.065,.07,10,pah=.01),t=(0,.24,.84)),yum=1)
        for s in (1,-1): ek(f'catal{s}',H,CELIK,yt(kutu(.014,.17,.07,ust=(1,.7)),t=(s*.052,.60,.84)),yog=.8)
        ek('catalt',H,CELIK,yt(kutu(.118,.02,.08),t=(0,.525,.84)),yog=.7)
    # kapak (menteşe solda): 'kapak' düğümü, gölgelendirici açar
    ek('kpk','kapak',CAM,bir(yt(sil(.45,.43,.035,n,faz=PI/n),t=(0,.303,0)),yt(sil(.36,.20,.05,n,kap=(0,1),faz=PI/n),t=(0,.345,0))),yum=0,yog=1.)
    if d==0: ek('kpkmen','kapak',CELIK,yt(kutu(.26,.05,.06),t=(0,.30,-.475)),yog=.6); ek('kpkkol','kapak',CELIK,yol([(-.10,.37,.0),(-.10,.41,.0),(.10,.41,0),(.10,.37,0)],.011,4),yog=.5)
    # ==== silah (silah uzayı: kök kabza çevresi, +z namlu) → WO eklenir
    I='silah'; S=len(L); y2=2.2
    if d==0:
        ek('govde_s',I,CELIK,yt(kutu(.060,.098,.40,ust=(.9,1.),k=.008),t=(0,.012,-.085)),yog=y2)
        ek('kapak_s',I,CELIK,yt(kutu(.066,.034,.27,ust=(.8,.97),k=.008),t=(0,.076,-.06)),yog=y2)
        ek('dipcik',I,KARA,kati([((s,0,0),.0235) for s in (1,-1)]+[((0,1,0),.040),((0,0,-1),.502),((0,0,1),-.28),((0,-1,-.42),.0385+.42*.28),((0,-1,0),.115)]),yog=y2)
        ek('dipalt',I,LASTIK,yt(kutu(.050,.150,.018),t=(0,-.036,-.508)),yog=y2)
        ek('kabza',I,KARA,yt(kutu(.034,.115,.048,ust=(1,1.1)),Rx(-.30),(0,-.090,-.152)),yog=y2)
        ek('tetikk',I,CELIK,yol([(0,-.040,-.055),(0,-.078,-.062),(0,-.078,-.115),(0,-.045,-.13)],.004,4),yog=1.2); ek('tetik',I,CELIK,yt(kutu(.006,.032,.008),Rx(.25),(0,-.052,-.088)),yog=1.2)
        ek('elust',I,KARA,yt(kutu(.062,.058,.20,k=.01),Rz(PI),(0,-.030,.130)),yog=y2)
        ek('gomlek',I,CELIK,yt(sil(.031,.031,.36,12,'z',kap=(1,1)),t=(0,.034,.40)),yum=1,yog=y2)
        ek('namlu',I,CELIK,yt(sil(.0145,.0135,.36,10,'z'),t=(0,.034,.74)),yum=1,yog=1.8)
        ek('agiz',I,CELIK,yt(sil(.017,.024,.10,10,'z',kap=(1,0)),t=(0,.034,.945)),yum=1,yog=2.); ek('agizic',I,KARA,yt(sil(.0225,.0225,.004,10,'z',kap=(0,1)),t=(0,.034,.985)),yog=1.)
        ek('gaz',I,CELIK,yt(sil(.013,.013,.40,8,'z'),t=(0,-.012,.42)),yum=1,yog=1.5); ek('gazb',I,CELIK,yt(kutu(.032,.070,.04),t=(0,.010,.62)),yog=1.6)
        ek('arpacik',I,CELIK,yt(kutu(.018,.030,.03),t=(0,.058,.80)),yog=1.6); ek('arpacikd',I,CELIK,yt(kutu(.0055,.106,.010),t=(0,.127,.80)),yog=1.6)
        for s in (1,-1): ek(f'arpk{s}',I,CELIK,yt(kutu(.004,.050,.022),Rz(-s*.12),(s*.019,.150,.80)),yog=1.2)
        # gez: iki kanatlı kalın levha, ortası çentikli; altında yan vidalı gövde
        ek('gezalt',I,CELIK,yt(kutu(.052,.030,.060,ust=(.8,.8)),t=(0,.105,-.10)),yog=2.4); ek('gezmil',I,CELIK,yt(sil(.015,.015,.118,10,'x',pah=.003),t=(0,.1235,-.10)),yum=1,yog=2.4); ek('gezvid',I,CIPLAK,yt(sil(.020,.020,.022,12,'x',pah=.003),t=(-.050,.1235,-.10)),yum=1,yog=2.2)
        g=[(-.013,.128),(.013,.128),(.017,.150),(.034,.160),(.036,.182),(.030,.187),(.0062,.187),(0,.1795),(-.0062,.187),(-.030,.187),(-.036,.182),(-.034,.160),(-.017,.150)]; m=len(g); V=A([[x,y,-.106] for x,y in g]+[[x,y,-.092] for x,y in g]); F=[]
        for q in ([0,1,2,12],[12,2,7],[2,3,4,5,6,7],[7,8,9,10,11,12]): F+=[yon(V,q,A([0,0,-1.])),yon(V,[m+i for i in q],A([0,0,1.]))]
        for i in range(m): j=(i+1)%m; o=A([g[j][1]-g[i][1],-(g[j][0]-g[i][0]),0]); F.append(yon(V,[i,j,m+j,m+i],o))
        ek('gez',I,CELIK,(V,F),yog=2.6)
        ek('tasima',I,CELIK,yol([(.026,.085,.10),(.060,.130,.10),(.060,.130,.24),(.026,.075,.24)],.007,5),yog=1.4)
        ek('kurma',I,CIPLAK,yt(sil(.007,.007,.06,6,'x'),t=(-.055,.02,.02)),yog=1.)
        ek('mil',I,CELIK,yt(sil(.022,.022,.15,10,'x',pah=.004),t=(0,-.03,.36)),yum=1,yog=1.3); ek('besik',I,CELIK,yt(kutu(.072,.022,.34),t=(0,-.066,.33)),yog=1.4)
        # mermi sandığı sağda, şerit yukarı kıvrılır
        ek('sandik_s',I,KUTU,yt(kutu(.125,.20,.27,k=.008),t=(-.150,-.165,.20-.02)),yog=1.6); ek('sandikk',I,KUTU,yt(kutu(.135,.022,.28),t=(-.150,-.058,.18)),yog=1.2); ek('sandikt',I,CELIK,yt(kutu(.05,.05,.05),t=(-.066,-.10,.20)),yog=1.)
        for i in range(8): t=i/7; ek(f'serit{i}',I,SARI if 0 else CIPLAK,yt(sil(.0062,.0045,.062,5,'z',kap=(1,1)),t=(-.115+.080*t,-.040+.075*np.sin(t*PI*.62),.045+.03*(1-t))),yog=.9)
    else:
        ek('govde_s',I,CELIK,yt(kutu(.064,.13,.42),t=(0,.022,-.085))); ek('dipcik',I,KARA,yt(kutu(.046,.12,.23),t=(0,-.02,-.39))); ek('gomlek',I,CELIK,yt(sil(.031,.031,.42,n_(8,6,4),'z'),t=(0,.034,.36)),yum=1); ek('namlu',I,CELIK,yt(sil(.016,.018,.44,n_(8,4,3),'z',kap=(0,1)),t=(0,.034,.78)),yum=1)
        if d==1: ek('gez',I,CELIK,yt(kutu(.05,.08,.03),t=(0,.14,-.10))); ek('sandik_s',I,KUTU,yt(kutu(.125,.21,.27),t=(-.150,-.16,.18)))
    for s in (1,-1):
        ek(f'levha{s}',I,KALKAN,yt(kutu(.40,.42,.014),t=(s*.285,-.035,.215)),yog=1.25)
        if d==0:
            ek(f'levhak{s}',I,CELIK,yt(kutu(.20,.035,.018),t=(s*.13,-.066,.232)),yog=.8)
            for x in (.12,.45):
                for y in (-.20,.13): ek(f'lciv{s}{x}{y}',I,CIPLAK,yt(sil(.010,.008,.008,6,'z',kap=(0,1)),t=(s*x,y,.226)),yog=.6)
    for p in L[S:]: p.V=p.V+WO
    return L
def yon(V,f,n): V=A(V,float); P=V[f]; c=sum(np.cross(P[i]-P[0],P[i+1]-P[0]) for i in range(1,len(f)-1)); return list(f) if c@A(n,float)>0 else list(f)[::-1]
def duz_on(a,b): # yz düzleminde a→b çizgisinin önü/üstü dışarıda kalan yarı uzay
    a,b=A(a,float),A(b,float); d=b-a; n=A([0,d[2],-d[1]]); n=n if n[1]>0 or n[2]>0 else -n; n=birim(n); return n,n@a
def halka_ic(r,y0,y1,n,faz): t=np.arange(n)/n*2*PI+faz; c,s=np.cos(t),np.sin(t); V=np.concatenate([np.c_[c*r,np.full(n,y),s*r] for y in (y0,y1)]); F=[[i,(i+1)%n,n+(i+1)%n,n+i] for i in range(n)]; F=[yon(V,f,-(V[f].mean(0)*A([1,0,1]))) for f in F]; return V,F
# her parçanın üçgenleri ve köşe normalleri
def dizi(p,aci=38):
    T=[]; Y=[]
    for k,f in enumerate(p.F):
        Q=p.V[f]; c=[i for i in range(len(f))]
        while len(c)>3: # kulak kesme (içbükey gez için)
            n=sum(np.cross(Q[c[i]]-Q[c[0]],Q[c[i+1]]-Q[c[0]]) for i in range(1,len(c)-1)); en=None
            for i in range(len(c)):
                a,b,e=c[i-1],c[i],c[(i+1)%len(c)]; x=np.cross(Q[b]-Q[a],Q[e]-Q[b])
                if x@n<=1e-14: continue
                ok=True
                for q in c:
                    if q in (a,b,e): continue
                    s=[np.cross(Q[v]-Q[u],Q[q]-Q[u])@n for u,v in ((a,b),(b,e),(e,a))]
                    if min(s)>=-1e-14: ok=False; break
                if ok:
                    kal=np.linalg.norm(x)/max(1e-9,(np.linalg.norm(Q[b]-Q[a])+np.linalg.norm(Q[e]-Q[b])+np.linalg.norm(Q[a]-Q[e]))**2)
                    if en is None or kal>en[0]: en=(kal,i)
            if en is None: break
            i=en[1]; T.append([f[c[i-1]],f[c[i]],f[c[(i+1)%len(c)]]]); Y.append(k); c.pop(i)
        if len(c)==3: T.append([f[q] for q in c]); Y.append(k)
    T=A(T); P=p.V[T]; fn=np.cross(P[:,1]-P[:,0],P[:,2]-P[:,0]); al=np.linalg.norm(fn,axis=1); ok=al>1e-9; T,P,fn,al,Y=T[ok],P[ok],fn[ok],al[ok],A(Y)[ok]; fn=fn/al[:,None]; N=np.repeat(fn[:,None],3,1)
    if p.yum:
        _,id=np.unique(np.round(P.reshape(-1,3),5),axis=0,return_inverse=True); id=id.ravel(); ord_=np.argsort(id,kind='stable'); f3=np.repeat(np.arange(len(T)),3); cs=np.cos(np.radians(aci)); b=np.r_[0,np.nonzero(np.diff(id[ord_]))[0]+1,len(id)]; O=N.reshape(-1,3).copy()
        for u,v in zip(b[:-1],b[1:]):
            q=ord_[u:v]; n=fn[f3[q]]; w=al[f3[q]]; M=(n@n.T>cs); O[q]=birim((M*w[None])@n)
        N=O.reshape(-1,3,3)
    return P,N,fn,Y
if __name__=='__main__':
    for d in range(3):
        L=parcalar(d); S={}
        for p in L: t=len(dizi(p)[0])*(2 if p.ay else 1); S[p.dg]=S.get(p.dg,0)+t
        V=np.concatenate([p.V for p in L if p.dg in('govde','teker','palet') and p.ad!='anten' ]); print(d,S,sum(S.values()),V.min(0).round(3),V.max(0).round(3))
    print('adim',palet_yer()[2])

# RP75 Pembe Kraliçe Cabrio: iki kişilik üstü açık spor araba. Uzay: X sol, Y yukarı, Z ileri, köken iki dingilin ortası, yer y=0.
# Gövde: kontrol noktalarından geçen yumuşak yüzey (satır: önden arkaya, sütun: ortadan yana ve marşpiyele).
import sys; from rpm import *; from rpm import nrm,kar,ss,hx; from scipy.interpolate import RectBivariateSpline
ZO,ZA,TX,R=1.32,-1.32,.93,.36
def st(z,*yx): return [(x,y,z+dz) for x,y,dz in yx]
KON=[ # j: 0 orta, 1, 2, 3 çamurluk içi, 4 tepe, 5 omuz, 6 yan üst, 7 yan orta, 8 yan alt, 9 marşpiyel, 10 alt
 st(2.16,(0,.17,0),(.22,.17,-.01),(.43,.17,-.045),(.61,.17,-.09),(.75,.17,-.15),(.86,.17,-.21),(.92,.17,-.27),(.95,.165,-.32),(.955,.155,-.36),(.955,.145,-.38),(.955,.14,-.40)),
 st(2.18,(0,.33,0),(.22,.33,-.01),(.43,.33,-.045),(.61,.33,-.10),(.75,.33,-.17),(.86,.33,-.24),(.92,.33,-.31),(.95,.30,-.38),(.955,.25,-.41),(.955,.20,-.435),(.955,.15,-.45)),
 st(2.255,(0,.445,0),(.22,.445,-.015),(.43,.45,-.07),(.60,.46,-.14),(.74,.47,-.23),(.85,.47,-.32),(.915,.46,-.40),(.945,.42,-.455),(.955,.34,-.505),(.955,.25,-.545),(.955,.16,-.575)),
 st(2.275,(0,.525,0),(.22,.527,-.02),(.42,.538,-.08),(.59,.558,-.145),(.73,.58,-.215),(.84,.585,-.295),(.915,.567,-.385),(.945,.52,-.46),(.955,.42,-.515),(.955,.30,-.575),(.955,.17,-.635)),
 st(2.19,(0,.612,0),(.21,.625,-.02),(.41,.648,-.07),(.58,.672,-.12),(.72,.695,-.18),(.84,.688,-.25),(.92,.655,-.32),(.95,.60,-.375),(.958,.49,-.42),(.958,.34,-.51),(.958,.18,-.61)),
 st(1.98,(0,.702,0),(.22,.722,0),(.41,.762,-.02),(.57,.79,-.05),(.71,.82,-.10),(.83,.805,-.15),(.915,.765,-.19),(.952,.675,-.21),(.96,.56,-.24),(.96,.39,-.33),(.96,.20,-.46)),
 st(1.65,(0,.815,0),(.24,.843,0),(.40,.878,0),(.57,.887,0),(.735,.920,0),(.845,.888,0),(.92,.805,0),(.955,.695,0),(.965,.57,0),(.965,.42,0),(.965,.25,-.04)),
 st(1.30,(0,.886,0),(.24,.902,0),(.43,.920,0),(.59,.922,0),(.755,.955,0),(.86,.915,0),(.93,.82,0),(.957,.70,0),(.963,.57,0),(.962,.42,0),(.96,.25,0)),
 st(.95,(0,.932,0),(.26,.932,0),(.46,.930,0),(.60,.922,0),(.735,.930,0),(.838,.895,0),(.905,.81,0),(.932,.68,0),(.937,.54,0),(.94,.36,0),(.93,.16,.02)),
 st(.58,(0,.945,0),(.28,.94,0),(.48,.922,0),(.61,.905,0),(.715,.900,0),(.805,.872,0),(.87,.79,0),(.895,.66,0),(.90,.50,0),(.92,.32,0),(.93,.19,0)),
 st(.15,(0,.96,0),(.29,.95,0),(.50,.93,0),(.63,.905,0),(.72,.885,0),(.80,.85,0),(.86,.77,0),(.88,.64,0),(.88,.48,0),(.915,.29,0),(.93,.17,0)),
 st(-.30,(0,.98,0),(.30,.97,0),(.50,.945,0),(.64,.915,0),(.73,.89,0),(.81,.85,0),(.865,.77,0),(.885,.64,0),(.885,.48,0),(.92,.29,0),(.93,.17,0)),
 st(-.70,(0,1.0,0),(.28,.995,0),(.48,.98,0),(.64,.955,0),(.755,.93,0),(.84,.885,0),(.90,.79,0),(.92,.66,0),(.92,.50,0),(.935,.32,0),(.94,.19,0)),
 st(-1.05,(0,1.01,0),(.27,1.005,0),(.47,.995,0),(.65,.985,0),(.785,.965,0),(.88,.905,0),(.935,.81,0),(.955,.69,0),(.955,.55,0),(.955,.38,0),(.95,.18,0)),
 st(-1.38,(0,.995,0),(.26,.995,0),(.46,.99,0),(.64,.98,0),(.785,.955,0),(.885,.895,0),(.94,.80,0),(.96,.69,0),(.96,.56,0),(.96,.41,0),(.955,.24,0)),
 st(-1.70,(0,.965,0),(.25,.965,0),(.45,.96,0),(.63,.945,0),(.77,.91,0),(.87,.85,0),(.925,.77,0),(.945,.67,0),(.95,.56,0),(.95,.43,0),(.945,.28,0)),
 st(-1.98,(0,.925,-.06),(.25,.922,-.055),(.44,.91,-.04),(.61,.885,-.01),(.74,.845,.04),(.83,.785,.10),(.885,.715,.15),(.91,.64,.19),(.915,.56,.21),(.915,.45,.21),(.91,.32,.19)),
 st(-2.05,(0,.80,-.04),(.25,.80,-.035),(.44,.79,-.02),(.60,.77,.01),(.73,.735,.06),(.81,.69,.12),(.865,.635,.18),(.89,.58,.22),(.90,.52,.25),(.90,.43,.26),(.90,.31,.27)),
 st(-2.03,(0,.55,-.02),(.25,.55,-.015),(.44,.545,0),(.60,.535,.03),(.72,.515,.08),(.80,.49,.13),(.855,.46,.18),(.88,.43,.23),(.89,.40,.26),(.89,.37,.28),(.89,.33,.29)),
 st(-1.95,(0,.27,0),(.25,.27,0),(.44,.27,.01),(.60,.27,.04),(.72,.27,.08),(.80,.27,.13),(.855,.27,.17),(.88,.27,.21),(.89,.27,.24),(.89,.27,.26),(.89,.27,.28))]
KON=np.array(KON); NI,NJ=KON.shape[:2]
YUZ=[RectBivariateSpline(np.arange(NI),np.arange(NJ),KON[...,k],kx=3,ky=3,s=0) for k in range(3)]
def govde(ni=170,nj=74):
    u=np.linspace(0,NI-1,ni); v=np.linspace(0,NJ-1,nj); P=np.stack([f(u,v) for f in YUZ],-1); P[:,0,0]=0; i,j=[q.ravel() for q in np.meshgrid(np.arange(ni-1),np.arange(nj-1),indexing='ij')]; a=i*nj+j; T=np.concatenate([np.stack([a,a+nj+1,a+nj],1),np.stack([a,a+1,a+nj+1],1)]); return P.reshape(-1,3),T
# kokpit açıklığı (yarım): önde cam dibi, yanda kapı üstü, arkada koltuk arkası
ACK=crom([(0,1.02),(.20,1.005),(.40,.945),(.57,.83),(.672,.70),(.705,.50),(.728,.20),(.738,-.15),(.742,-.45),(.725,-.70),(.655,-.90),(.50,-1.02),(.25,-1.06),(0,-1.065)],160)
ACIK=lambda x,z: x<np.interp(-z,-ACK[:,1],ACK[:,0],left=-1,right=-1)
# ---- görseldeki piksel ↔ gövde yüzeyi
KAMERA=[5857.319,-.795,.191,-.007,.149,-.501,15.92]
def _kam():
    f,yaw,pit,rol,tx,ty,tz=KAMERA; cy,sy,cp,sp,cr,sr=cos(yaw),sin(yaw),cos(pit),sin(pit),cos(rol),sin(rol); return np.array([[cr,-sr,0],[sr,cr,0],[0,0,1]])@np.array([[1,0,0],[0,cp,-sp],[0,sp,cp]])@np.array([[cy,0,sy],[0,1,0],[-sy,0,cy]])
KM=_kam()
def izd(P): f,*_,tx,ty,tz=KAMERA; q=np.asarray(P,float)@KM.T; z=tz-q[...,2]; return np.stack([836+f*(q[...,0]+tx)/z,470-f*(q[...,1]+ty)/z],-1)
def yP(q): q=np.asarray(q,float); return np.stack([f.ev(q[...,0],q[...,1]) for f in YUZ],-1)
def yN(q):
    q=np.asarray(q,float); du=np.stack([f.ev(q[...,0],q[...,1],dx=1) for f in YUZ],-1); dv=np.stack([f.ev(q[...,0],q[...,1],dy=1) for f in YUZ],-1); return nrm(np.cross(dv,du))
from scipy.spatial import cKDTree
_U=np.stack(np.meshgrid(np.linspace(0,NI-1,400),np.linspace(0,NJ-1,160),indexing='ij'),-1).reshape(-1,2); _P=yP(_U); _N=yN(_U); _g=np.flatnonzero((_N@KM.T)[:,2]>.03); _K=cKDTree(izd(_P[_g])); _t=np.flatnonzero(_N[:,1]>.25); _KX=cKDTree(_P[_t][:,[0,2]]); _r=np.flatnonzero(_N[:,2]<-.3); _KR=cKDTree(_P[_r][:,:2])
def _coz(hedef,q,F):
    """yüzey parametresini Newton ile bul: F(P)=hedef (2B)"""
    for _ in range(8):
        e=1e-3; r=F(yP(q))-hedef; a=(F(yP(q+[e,0]))-F(yP(q-[e,0])))/(2*e); b=(F(yP(q+[0,e]))-F(yP(q-[0,e])))/(2*e); D=a[:,0]*b[:,1]-a[:,1]*b[:,0]; D=np.where(np.abs(D)<1e-9,1e-9,D); s=np.stack([(r[:,0]*b[:,1]-r[:,1]*b[:,0])/D,(a[:,0]*r[:,1]-a[:,1]*r[:,0])/D],1); q=q-np.clip(s,-.3,.3); q=np.clip(q,[0,0],[NI-1,NJ-1])
    return q
def px(L): L=np.atleast_2d(np.asarray(L,float)); return _coz(L,_U[_g[_K.query(L)[1]]].copy(),izd)           # görsel pikseli → yüzey
def xz(L): L=np.atleast_2d(np.asarray(L,float)); return _coz(L,_U[_t[_KX.query(L)[1]]].copy(),lambda P:P[:,[0,2]])   # üstten (x,z) → yüzey
def xy(L): L=np.atleast_2d(np.asarray(L,float)); return _coz(L,_U[_r[_KR.query(L)[1]]].copy(),lambda P:P[:,:2])     # arkadan (x,y) → yüzey
OL=np.array([.21,.13])            # parametre → yaklaşık metre
def sik(K,n=120): return esit(np.concatenate([np.asarray(K,float),np.asarray(K,float)[:1]]),n+1)[:-1]
def egri(K,n=120): return crom(np.asarray(K,float),n,True)
def isdist(K,q):
    """çokgene işaretli uzaklık (içeride +)"""
    K=np.asarray(K,float); A,B=K,np.roll(K,-1,0); d=np.full(len(q),1e9); ic=np.zeros(len(q),bool)
    for a,b in zip(A,B):
        e=b-a; t=np.clip(((q-a)@e)/max(e@e,1e-12),0,1); d=np.minimum(d,np.linalg.norm(q-a-t[:,None]*e,axis=1)); k=(a[1]>q[:,1])!=(b[1]>q[:,1]); ic^=k&(q[:,0]<(b[0]-a[0])*(q[:,1]-a[1])/(b[1]-a[1]+(b[1]==a[1])*1e-12)+a[0])
    return np.where(ic,d,-d)
def kes(Q,T,f):
    """f>0 kalan parça; kenar tam çizgiden kesilir"""
    f=np.where(np.abs(f)<1e-6,1e-6,f); k=f[T]>0; n=k.sum(1); O=[T[n==3]]; Q=list(Q); y={}
    def ara(a,b):
        e=(min(a,b),max(a,b))
        if e not in y: t=f[a]/(f[a]-f[b]); y[e]=len(Q); Q.append(Q[a]*(1-t)+Q[b]*t)
        return y[e]
    Y=[]
    for t,m in zip(T[(n==1)|(n==2)],k[(n==1)|(n==2)]):
        i=int(np.flatnonzero(m if m.sum()==1 else ~m)[0]); a,b,c=t[i],t[(i+1)%3],t[(i+2)%3]
        if m.sum()==1: Y.append((a,ara(a,b),ara(a,c)))
        else: p,q=ara(a,b),ara(a,c); Y+=[(p,b,c),(p,c,q)]
    if Y: O.append(np.array(Y))
    return np.array(Q),np.concatenate(O)
def izgara(ni,nj,u=(0,NI-1),v=(0,NJ-1)):
    a,b=np.linspace(*u,ni),np.linspace(*v,nj); Q=np.stack(np.meshgrid(a,b,indexing='ij'),-1).reshape(-1,2); i,j=[q.ravel() for q in np.meshgrid(np.arange(ni-1),np.arange(nj-1),indexing='ij')]; a=i*nj+j; return Q,np.concatenate([np.stack([a,a+nj+1,a+nj],1),np.stack([a,a+1,a+nj+1],1)])
# ---- malzemeler (renkler görselden ölçüldü)
BOYA=dict(c=hx('c0508a'),m=(.30,.20,0,0),d=8); BAK=dict(c=hx('cf866e'),m=(1,.22,0,0),d=8); BAKK=dict(c=hx('8e4a3e'),m=(1,.3,0,0),d=8); SIY=dict(c=hx('17101a'),m=(0,.55,0,0)); LAS=dict(c=hx('201a22'),m=(0,.8,0,0)); KREM=dict(c=hx('e6cdbd'),m=(0,.5,0,0)); DERI=dict(c=hx('ac5062'),m=(0,.5,0,0)); DERK=dict(c=hx('7c3246'),m=(0,.55,0,0)); ZEM=dict(c=hx('5a2640'),m=(0,.7,0,0)); KURD_=0; KURD=dict(c=hx('e274ad'),m=(0,.35,0,0)); CIZ=dict(c=hx('4a1230'),m=(0,.6,0,0)); KIRM=dict(c=hx('b8202e'),m=(0,.2,.25,0)); IMG=dict(c=(1,1,1),m=(0,.3,0,0))
IW,IH=1672,941; REFH=IH+520                  # altına koltuk çizimi eklenir
s=Mod('cabrio'); 
def ko(P,T,M,aci=40,mat=None,sm=None,**k): (sm or s).ekle(P,T,M['c'],M['m'],aci=aci,d=M.get('d',0),mat=mat,**k); return len((sm or s).P)-1
def resimli(i,q): s.U[i]=np.clip(q/[IW,REFH],0,1); s.S[i]=s.S[i].copy(); s.S[i][:,4]=1
def yama(K,h,M,rs=False,ni=0,say=(90,60),aci=60):
    """K: parametre çokgeni → yüzeyden h kadar yukarıda/aşağıda duran parça"""
    a,b=K.min(0)-.05,K.max(0)+.05; a=np.maximum(a,0); b=np.minimum(b,[NI-1,NJ-1]); Q,T=izgara(*say,(a[0],b[0]),(a[1],b[1])); Q,T=kes(Q,T,isdist(K*OL,Q*OL)); k=np.unique(T); y=np.zeros(len(Q),int); y[k]=np.arange(len(k)); Q=Q[k]; T=y[T]; P=yP(Q); i=ko(P+yN(Q)*(h(Q)[:,None] if callable(h) else h),T,M,aci)
    if rs: resimli(i,izd(P))
    return i
def duvar(K,a,b,M,kat=2):
    """çokgen kenarı boyunca yüzeyin a üstünden b altına inen duvar"""
    n=len(K); P0,N0=yP(K),yN(K); H=np.linspace(a,b,kat); P=np.concatenate([P0+N0*h for h in H]); q=np.arange(n); w=(q+1)%n; g_=~((K[q,1]<=.02)&(K[w,1]<=.02)); q,w=q[g_],w[g_]; T=[]
    for i in range(kat-1): e=i*n; f=e+n; T+=[np.stack([e+q,f+w,e+w],1),np.stack([e+q,f+q,f+w],1)]
    T=np.concatenate(T); c=P.mean(0); g=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); ic=((P[T].mean(1)-c)*g).sum(1).sum()
    ko(P,T if (ic>0)==(b>a) or (ic<0)==(b<a) else T[:,::-1],M,50)
def cizgi(L,r,M=BAK,h=.002,n=6,ad=None,kapali=False,par=False,yassi=1.,sm=None):
    q=np.asarray(L,float) if par else px(crom(L,ad or len(L)*7,kapali)); P=yP(q); N=yN(q); P,T,_=boru(P+N*h,r,n,kapali=kapali,yukari=N,yassi=yassi); return ko(P,T,M,80,sm=sm)
def serit(L,w,M,h=.004,ad=None,r=.0024,par=False):
    """yüzeye oturan kabarık kurdele + iki altın kenar; w: piksel genişliği (dizi)"""
    m=ad or len(L)*7; q=px(crom(L,m)); P=yP(q); N=yN(q); t=nrm(np.gradient(P,axis=0)); y=np.cross(N,t); W=np.interp(np.linspace(0,1,m),np.linspace(0,1,len(np.atleast_1d(w))),np.atleast_1d(w))*.00150
    X=np.array([-1,-.8,-.3,.3,.8,1]); H=np.array([-.002,h*.8,h,h*.55,h*.8,-.002]); G=(P[:,None]+y[:,None]*(W[:,None]*X)[...,None]+N[:,None]*H[None,:,None]).reshape(-1,3); i,j=[a.ravel() for a in np.meshgrid(np.arange(m-1),np.arange(5),indexing='ij')]; a=i*6+j; T=np.concatenate([np.stack([a,a+7,a+1],1),np.stack([a,a+6,a+7],1)]); f=np.cross(G[T[:,1]]-G[T[:,0]],G[T[:,2]]-G[T[:,0]])
    if (f*N[T[:,0]//6]).sum()<0: T=T[:,::-1]
    c=np.where((X[None]>0)[...,None],hx('d4609c'),hx('f08fc4')); i_=ko(G,T,dict(c=(1,1,1),m=(0,.35,0,0)),60); resimli(i_,izd((P[:,None]+y[:,None]*(W[:,None]*X*.72)[...,None]).reshape(-1,3)))
    for e in(-1,1): Q,T,_=boru(P+y*(W*e)[:,None]+N*h*.7,np.minimum(r,W*.8+.0006),5,yukari=N); ko(Q,T,BAK,80)
def yildiz(x,y,b):
    a=np.arange(8)*TAU/8; r=np.where(np.arange(8)%2==0,1,.17)*b; K=np.c_[x+r*sin(a)*.62,y-r*cos(a)]; yama(px(sik(K,48)),lambda q:np.full(len(q),.003),dict(c=hx('ef86b6'),m=(.4,.3,.05,0)),say=(26,26)); cizgi(sik(K,48),.0011,BAK,.003,4,kapali=True,par=False)
# ---- gövde kabuğu: açıklıklar kesilir
SAG=lambda L:L
FAR=px(sik([(374,588),(420,571),(520,537),(600,521),(656,513),(628,539),(592,565),(562,581),(520,588),(440,590)],140))
UST=px(egri([(398,672),(420,661),(450,657),(480,658),(502,669),(526,697),(555,733),(505,726),(478,716),(440,692)],110)); ORT=np.concatenate([[[px([(275,671)])[0,0],-.6]],px([(300,675),(330,679),(352,683),(378,708),(403,737),(350,731),(300,722)]),[[px([(262,714)])[0,0],-.6]]]); ORT=sik(ORT,140); MAR=px(egri([(957,691),(1050,655),(1150,618),(1240,589),(1285,579),(1318,585),(1338,599),(1260,622),(1150,647),(1050,670)],150))
def govdeKur(ni,nj):
    Q,T=izgara(ni,nj); P=yP(Q); f=-isdist(np.concatenate([ACK,ACK[::-1][1:-1]*[-1,1]]),P[:,[0,2]]); f=np.where(P[:,1]>.72,f,1); Q,T=kes(Q,T,f)
    for z in(ZO,ZA): P=yP(Q); f=np.where(P[:,0]>.55,np.hypot(P[:,2]-z,P[:,1]-R)-.402,1); Q,T=kes(Q,T,f)
    for K in(FAR,UST,ORT,MAR): Q,T=kes(Q,T,-isdist(K*OL,Q*OL))
    k=np.unique(T); y=np.zeros(len(Q),int); y[k]=np.arange(len(k)); Q=Q[k]; P=yP(Q); P[np.abs(Q[:,1])<1e-6,0]=0; i=ko(P,y[T],BOYA,0); s.NO=getattr(s,'NO',{}); N=yN(Q); N[np.abs(Q[:,1])<1e-6,0]=0; s.NO[i]=nrm(N); s.A[i][:]=60
if __name__=='__main__':
    govdeKur(230,92)
    # farlar, ızgaralar, marşpiyel oluğu: içeri gömülü, yüzü görselden
    yama(FAR,-.012,dict(c=(1,1,1),m=(0,.12,.30,0)),True,say=(110,60)); duvar(FAR,0,-.013,SIY)
    yama(UST,-.045,IMG,True,say=(60,40)); duvar(UST,.002,-.046,BAK,3); yama(ORT,-.05,IMG,True,say=(40,70)); duvar(ORT,.002,-.051,BAKK,3); yama(MAR,-.035,IMG,True,say=(140,24)); duvar(MAR,0,-.036,BAKK,3)
    cizgi([(366,669),(384,659),(420,656),(480,656),(504,665),(530,692),(562,730),(592,753)],np.interp(np.arange(56),[0,20,34,55],[.003,.004,.011,.009]),h=.004,yassi=.5,n=8); cizgi([(335,679),(352,682),(378,707),(402,737),(420,752),(440,757),(500,760),(590,757)],.0045,h=.004); cizgi([(376,589),(440,592),(520,590),(562,583),(594,567),(630,541),(658,513)],.0022,BOYA,h=.001)
    cizgi([(957,691),(1050,668),(1150,645),(1260,620),(1337,600)],.0065,h=.003); cizgi([(1030,664),(1100,637),(1180,609),(1240,590),(1285,579),(1320,586),(1337,600)],.003,h=.002)
    # ön dudak: rose gold
    q=np.c_[np.zeros(40),np.linspace(0,7.5,40)]; P=yP(q); t=nrm(np.gradient(P*[1,0,1],axis=0)); y=np.cross(V(0,1,0),t); y=y*np.sign((y*[0,0,1]).sum(1)+1e-6).mean().round() if (y[:20,2].mean()<0) else y; y=-y if y[:20,2].mean()<0 else y; k=np.array([(-.10,-.040),(.030,-.050),(.042,-.044),(.040,-.032),(.022,-.020),(.010,.006),(-.02,.010)]); g=np.interp(np.linspace(0,1,40),[0,.6,1],[1,1,.12]); G=(P[:,None]+y[:,None]*(k[:,0]*g[:,None])[...,None]+V(0,1,0)*(k[None,:,1]*g[:,None])[...,None]).reshape(-1,3); i,j=[a.ravel() for a in np.meshgrid(np.arange(39),np.arange(6),indexing='ij')]; a=i*7+j; T=np.concatenate([np.stack([a,a+1,a+8],1),np.stack([a,a+8,a+7],1)]); f=np.cross(G[T[:,1]]-G[T[:,0]],G[T[:,2]]-G[T[:,0]]); o=G[T].mean(1)-(P-y*.03-V(0,.02,0))[T[:,0]//7]; T=T if (f*o).sum()>0 else T[:,::-1]; ko(G,T,BAK,35)
    # kaput çizgileri, taç, amblem
    KL=crom([(.150,2.150),(.215,2.08),(.273,1.98),(.321,1.86),(.360,1.72),(.391,1.56),(.420,1.40),(.450,1.25),(.480,1.10)],64); cizgi(xz(KL),np.interp(np.arange(64),[0,12,63],[.0008,.0034,.0038]),h=.0025,par=True)
    # kapı ek yeri, bagaj çizgisi
    cizgi([(905,388),(900,400),(912,425),(923,450),(926,490),(928,530),(934,580),(945,612),(960,630),(985,632),(1060,617),(1150,592),(1240,566),(1300,549),(1325,535),(1345,505),(1356,470),(1352,440),(1335,410),(1322,370),(1305,345),(1262,327)],.0016,CIZ,.0006,4,ad=150)
    # büyük kelebek: kabarık kanatlar (yüzü görselden) + rose gold çerçeve
    KANAT=[[(998,400),(1020,396),(1047,400),(1080,415),(1113,440),(1133,463),(1143,487),(1107,490),(1073,490),(1057,483),(1045,463),(1033,437),(1013,413)],[(1290,382),(1260,382),(1230,397),(1197,427),(1173,460),(1162,488),(1190,495),(1220,498),(1240,487),(1257,460),(1273,430),(1285,400)],[(1142,493),(1103,493),(1077,502),(1057,523),(1053,550),(1058,576),(1080,582),(1103,567),(1123,537),(1138,510)],[(1155,495),(1153,520),(1155,553),(1163,583),(1173,590),(1187,585),(1202,563),(1210,540),(1207,517),(1190,503),(1170,495)]]
    RS=np.random.default_rng(4)
    for K in KANAT:
        E=egri(K,90); q=px(E); f=.013; tp=q[RS.integers(0,90,26)]*.0+px(E.mean(0)+(E[RS.integers(0,90,26)]-E.mean(0))*RS.uniform(.1,.85,(26,1))); th=RS.uniform(.5,1.15,26); Kt=cKDTree(tp*OL)
        def yuk(Q,q=q,Kt=Kt,th=th): d=isdist(q*OL,Q*OL); e,i=Kt.query(Q*OL,3); w=1/(e+.01); return .003+np.minimum(d*.5,.012)*((w*th[i]).sum(1)/w.sum(1))
        yama(q,yuk,dict(c=(1,1,1),m=(0,.10,.05,.30)),True,say=(60,60),aci=22); duvar(q,.006,-.002,BAK); cizgi(E,.0062,h=.007,kapali=True,n=8,ad=90)
    cizgi([(1056,572),(1048,584),(1036,600),(1027,614)],np.array([.009,.008,.008,.007,.007,.006,.006,.005,.005,.004,.004,.003]),h=.006,n=6,ad=12)
    cizgi([(1153,500),(1148,520),(1141,540),(1133,558)],np.interp(np.arange(16),[0,3,12,15],[.012,.016,.012,.004]),h=.010,n=8,ad=16); cizgi([(1150,456),(1146,440),(1139,426),(1133,418)],.0028,h=.008,ad=12); cizgi([(1160,453),(1166,438),(1172,426),(1178,417)],.0028,h=.008,ad=12)
    def top(x,y,r,M,h): q=px([(x,y)]); P,T=kure((0,0,0),r,14,10); n=yN(q)[0]; ko(P,T,M,80,yer(yP(q)[0]+n*h,np.cross(V(0,1,0),n),V(0,1,0)))
    top(1153,464,(.018,.020,.016),BAK,.010); top(1133,418,(.006,.006,.006),BAK,.009); top(1178,417,(.006,.006,.006),BAK,.009); top(1153,492,(.024,.042,.016),BAK,.012); i=len(s.P); top(1153,492,(.016,.031,.012),dict(c=hx('f05fb8'),m=(0,.1,.05,.6)),.020)
    # küçük kelebekler ve yıldızlar
    KUCUK=[[(955,449),(968,465),(973,485),(966,503),(959,506),(945,496),(942,480),(946,462)],[(958,506),(946,497),(940,505),(941,518),(950,523),(958,515)],[(963,501),(978,496),(990,505),(986,512),(977,518),(973,531),(966,527),(960,508)],[(1033,539),(1034,552),(1027,566),(1013,577),(1011,570),(1018,553),(1026,542)],[(1010,574),(998,568),(985,574),(983,580),(990,591),(1003,591),(1010,581)],[(1012,580),(999,592),(1000,603),(1007,607),(1014,597)],[(1014,576),(1030,573),(1032,585),(1022,591),(1014,583)],[(1333,381),(1328,364),(1317,359),(1318,376),(1312,392),(1316,401),(1322,405),(1326,414),(1333,401),(1335,386)],[(1336,382),(1344,357),(1350,346),(1357,360),(1358,372),(1359,385),(1350,400),(1340,395)],[(1311,459),(1321,470),(1321,483),(1313,498),(1306,493),(1301,478),(1304,465)],[(1311,499),(1300,500),(1291,498),(1288,513),(1295,517),(1304,509)],[(1312,500),(1319,512),(1313,526),(1305,525),(1303,512)],[(1313,497),(1324,489),(1339,486),(1336,500),(1325,509),(1316,505)],[(878,431),(888,440),(896,452),(909,456),(898,462),(893,474),(886,463),(870,461),(867,452),(876,450)]]
    for K in KUCUK: E=egri(K,40); q=px(E); yama(q,.006,dict(c=(1,1,1),m=(0,.15,.04,.15)),True,say=(18,18)); duvar(q,.006,-.001,BAK); cizgi(E,.0018,h=.006,kapali=True,n=4,ad=40)
    for x,y,b in((1003,485,18),(1194,395,14),(1296,427,16),(1360,465,17),(1120,575,12),(968,600,13),(925,630,15),(1270,530,8),(603,672,13)): yildiz(x,y,b)
    # sarmaşık kurdeleler
    serit([(780,481),(820,479),(862,486),(885,490),(910,507),(930,526),(957,541),(983,537),(1010,523),(1037,507),(1066,498)],[2,7,12,15,15,14,13,12,9,6,3],KURD); serit([(896,581),(915,586),(940,580),(960,568),(985,550),(1005,530),(1030,512),(1058,501)],[2,9,14,15,13,11,7,3],KURD); serit([(1206,561),(1225,540),(1250,510),(1275,475),(1300,447),(1325,432),(1345,422),(1370,405),(1390,380),(1410,358),(1435,349),(1465,351),(1490,356),(1511,349)],[4,8,10,11,11,11,12,12,11,10,10,8,5,2],KURD); serit([(1325,434),(1350,424),(1380,425),(1400,418),(1409,405),(1404,393),(1397,398)],[3,6,6,5,4,3,1],KURD,.003); serit([(1240,537),(1262,516),(1282,500),(1293,492)],[2,6,6,2],KURD,.003)
    for L in([(897,580),(893,562),(897,545),(906,537),(913,543)],[(888,526),(897,531),(904,540)],[(1435,346),(1460,344),(1480,343),(1490,335),(1487,325),(1481,322)],[(1392,379),(1410,380),(1425,377),(1434,365)],[(1318,442),(1333,440),(1345,441),(1336,453),(1328,463)]): cizgi(L,.0028,h=.003,ad=26)
    # far çizgisinin devamı, tampon kırığı
    cizgi([(656,513),(672,510),(690,508)],.0014,CIZ,.0004,4,ad=8)
    # çamurluk ağzı ve tekerlek yuvası
    f=np.linspace(0,TAU,97)[:-1]
    for z in(ZO,ZA):
        E=np.c_[z+.402*cos(f),R+.402*sin(f)]; k=E[:,1]>.165; E=np.roll(E,-int(np.flatnonzero(~k)[-1])-1,0)[:k.sum()] if (~k).any() else E
        kd=np.flatnonzero((_P[:,0]>.6)&(_N[:,0]>.3)); q=_coz(E[:,[1,0]],_U[kd[cKDTree(_P[kd][:,[1,2]]).query(E[:,[1,0]])[1]]].copy(),lambda P:P[:,[1,2]]); P=yP(q); P,T,_=boru(P-yN(q)*.004,.0075,6,yukari=V(1,0,0)); ko(P,T,BOYA,80)
        X=yP(q)[:,0]; u_=E[:,1]>.30; X,E=X[u_],E[u_]; m=len(E); H=[np.c_[X-.004,E[:,1],E[:,0]],np.c_[np.full(m,.60),E[:,1],E[:,0]]]; P=np.concatenate(H+[[[.60,R-.1,z]]]); i=np.arange(m-1); T=np.concatenate([np.stack([i,i+1,i+m+1],1),np.stack([i,i+m+1,i+m],1),np.stack([i+m,i+m+1,0*i+2*m],1)]); g=np.cross(P[T[0,1]]-P[T[0,0]],P[T[0,2]]-P[T[0,0]]); T=T if g@(V(0,R,z)-P[0]*[0,1,1])>0 else T[:,::-1]; ko(P,T,dict(c=hx('0c070d'),m=(0,.95,0,0)),30)
        P,T=levha(np.c_[[-.10,.10,.10,-.10],[-.045,-.045,.045,.045]],.05,.008,False); ko(P,T,dict(c=hx('b02038'),m=(0,.3,0,0)),20,yer((.70,R+.02,z-.155),(0,1,0),(0,0,1)))
    # alt tabla
    u=np.linspace(0,NI-1,60); P=yP(np.c_[u,np.full(60,NJ-1.)]); w=np.minimum(P[:,0],np.where((np.abs(P[:,2]-ZO)<.47)|(np.abs(P[:,2]-ZA)<.47),.62,9)); P=np.concatenate([np.c_[0*u,P[:,1]*0+.17,P[:,2]],np.c_[w,np.minimum(P[:,1],.24),P[:,2]]]); i=np.arange(59); T=np.concatenate([np.stack([i,i+61,i+60],1),np.stack([i,i+1,i+61],1)]); g=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])[:,1].sum(); ko(P,T if g<0 else T[:,::-1],SIY)
    # arka: lamba, yarıklar, egzoz, amblem, difüzör
    LMB=sik(np.concatenate([xy([(.40,.800),(.58,.795),(.72,.778)]),px([(1553,306),(1537,318),(1520,331),(1530,335),(1546,338),(1556,340)]),xy([(.74,.725),(.60,.752),(.44,.778)])]),90); yama(LMB,.004,KIRM,say=(60,60)); duvar(LMB,.005,-.002,SIY); cizgi(LMB,.0018,SIY,h=.004,kapali=True,par=True,n=5)
    DIF=sik(np.concatenate([[[NI-1.95,-.5]],xy([(.30,.455),(.55,.440),(.66,.38),(.70,.29)]),[[NI-1.02,4.2],[NI-1.02,-.5]]]),90); yama(DIF,.004,SIY,say=(40,50)); cizgi(DIF[(DIF[:,1]>.02)&(DIF[:,0]<NI-1.05)],.006,h=.005,par=True)
    for x in(.42,.53):
        P,T=donel([(.030,-.02),(.040,-.02),(.043,.03),(.040,.05),(.033,.05),(.031,-.01)],22); ko(P,T,BAK,40,yer((x,.345,-1.985),(1,0,0),(0,0,-1))); P,T=donel([(0,0),(.032,0)],16); ko(P,T,SIY,20,yer((x,.345,-1.99),(1,0,0),(0,0,-1)))
    for x in(.10,.24): P,T=levha([(-.006,0),(.006,0),(.006,.17),(-.006,.13)],.05,.002,False); ko(P,T,BAKK,20,yer((x,.27,-1.955),(-1,0,0),(0,1,0)))
    HEDEF=.34; import kabin; kabin.kur(globals())

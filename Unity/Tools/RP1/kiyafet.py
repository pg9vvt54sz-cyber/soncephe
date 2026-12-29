# RP100 Pembe Kraliçe kıyafeti: kapüşonlu ceket, krem içlik, kargo pantolon, kemer ve askılar, cepler, dizlik, bot.
# Kurulum görselin pikselinde yapılır (x sağa, y aşağı, z izleyene; 1 px = 1/914 m); her parça gerçek 3B, rengi görselden. Kemik ağırlıkları ve yedi karaktere oturtma: kiyafet_giy.py
import sys,json; from rpm import *; from scipy.interpolate import LinearNDInterpolator,NearestNDInterpolator
K=1/914.; TG=3584.; TB=1536.; X0=510.; Y0=1465.; s=Mod('kiyafet'); RIJ=[]; DIP={}
def dun(P): P=np.asarray(P,float); return np.stack([(P[...,0]-X0)*K,(Y0-P[...,1])*K,P[...,2]*K],-1)
PAN=dict(O=0,F=1024,B=2048,Y=3072)
def uvp(x,y,p='O'): return np.stack([(np.asarray(x,float)+PAN[p])/TG,np.asarray(y,float)/TB],-1)
BEYAZ=(1,1,1); KUM=(0,.85,0,0)
def koy(P,T,uv=None,c=BEYAZ,m=KUM,d=0,no=0,aci=62,ref=None,dok=1.,ters=None):
    """no: ağırlık türü 0 gövde · 1 kol · 2 bacak · 3 bot · 10+ sert parça. ref: içeride kalan nokta (yüz yönü)"""
    P=np.asarray(P,float).reshape(-1,3); T=np.asarray(T,int); W=dun(P); f=np.cross(W[T[:,1]]-W[T[:,0]],W[T[:,2]]-W[T[:,0]]); r=W.mean(0) if ref is None else dun(ref); 
    if ters is None: ters=(f*(W[T].mean(1)-r)).sum()<0
    n=len(P); s.ekle(W,T[:,::-1] if ters else T,c,m,aci=aci,uv=uv if uv is not None else np.zeros((n,2)),d=d); s.S[-1][:,2]=no/255; s.S[-1][:,4]=dok if uv is not None else 0; return W
def sert(ag): RIJ.append(ag); return 9+len(RIJ) # ag: ('g',x,y,z,tür) o noktadaki kumaşın ağırlığı ya da {kemik: ağırlık}
def izg(m,n,kap=False):
    i,j=np.meshgrid(np.arange(m-1),np.arange(n if kap else n-1),indexing='ij'); i,j=i.ravel(),j.ravel(); a=i*n+j; b=i*n+(j+1)%n; return np.concatenate([np.stack([a,b,b+n],1),np.stack([a,b+n,a+n],1)])
def ara(R,n): # satır tablosu → n satıra yumuşak
    R=np.asarray(R,float); d=np.r_[0,np.cumsum(np.hypot(*(np.diff((R[:,:2]+R[:,2:4])/2,axis=0)).T))]; from scipy.interpolate import PchipInterpolator as PI; return PI(d,R,axis=0)(np.linspace(0,d[-1],n))
sF=lambda t:np.where(np.abs(t)<.96,np.sin(t),np.sign(t)*(.8192+.1808*(np.abs(t)-.96)/(pi/2-.96)))
GUL=dict(c=hx('cf866e'),m=GUL['m']); GULK=dict(c=hx('8a4a3c'),m=GULK['m'])
def kis(q,w,px=12.): l=1-px/w; a=np.abs(q); return np.sign(q)*np.where(a<l-.12,a,l-.12+.12*np.tanh((a-l+.12)/.12)) # kenar ışığına taşma
KAB=None
def kabart(x,y,g=3.): # görseldeki kıvrımın kabartısı
    global KAB
    if KAB is None:
        from PIL import Image; from scipy import ndimage as nd; a=np.asarray(Image.open(KAY).convert('L')).astype(float)[:,1024:2048]; KAB=np.clip((nd.gaussian_filter(a,5)-nd.gaussian_filter(a,17))/16,-1,1)
    from scipy import ndimage as nd; return g*nd.map_coordinates(KAB,[np.ravel(y),np.ravel(x)],order=1).reshape(np.shape(x))
def tup(R,n,no,nh=22,e=.92,ad=None,t0=-pi,t1=pi,kab=3.,on='F',ark='B',kes=None,buz=0,**k):
    """R satırı: Lx,Ly,Rx,Ry,zc,ön derinlik,arka derinlik. Ön yarı görselin önünden, arka yarı arka resimden boyanır"""
    Q=ara(R,n); L,Rr=Q[:,:2],Q[:,2:4]; c=(L+Rr)/2; h=(Rr-L)/2; w=np.linalg.norm(h,axis=1); u=h/w[:,None]
    def yarim(th,p):
        if kes is not None: th=np.clip(th[None],*[q[:,None] for q in kes(Q)]) 
        else: th=np.broadcast_to(th,(n,len(th)))
        S_,C=np.sin(th),np.cos(th); S2=np.sign(S_)*np.abs(S_)**e; C2=np.sign(C)*np.abs(C)**e; q=sF(np.arcsin(np.clip(S_,-1,1))); xy=c[:,None]+u[:,None]*(w[:,None]*S2)[...,None]; z=Q[:,4:5]+np.where(C>=0,Q[:,5:6],Q[:,6:7])*C2
        uvx=c[:,None]+u[:,None]*(w[:,None]*kis(q,w[:,None]))[...,None]; kk=kabart(uvx[...,0],uvx[...,1],kab)*np.abs(C)**.5 if kab else 0
        if buz: kk=kk+buz*np.sin(th*26)*np.abs(C)**.2
        nz=C2/np.maximum(np.hypot(S2,C2),1e-6); nx=S2/np.maximum(np.hypot(S2,C2),1e-6); xy=xy+u[:,None]*(kk*nx)[...,None]; z=z+kk*nz; return np.concatenate([xy,z[...,None]],-1),uvp(uvx[...,0],uvx[...,1],p)
    A,ua=yarim(np.linspace(max(t0,-pi/2),min(t1,pi/2),nh//2+1),on); P=[A.reshape(-1,3)]; U=[ua.reshape(-1,2)]; T=[izg(n,A.shape[1])]; o=A.shape[0]*A.shape[1]
    B,ub=yarim(np.linspace(pi/2,3*pi/2,nh//2+1),ark); P.append(B.reshape(-1,3)); U.append(ub.reshape(-1,2)); T.append(izg(n,B.shape[1])+o); P=np.concatenate(P)
    cc=np.concatenate([c,Q[:,4:5]],1); W=dun(P); T=np.concatenate(T); f=np.cross(W[T[:,1]]-W[T[:,0]],W[T[:,2]]-W[T[:,0]]); r=dun(np.concatenate([np.repeat(cc,A.shape[1],0),np.repeat(cc,B.shape[1],0)]))[T].mean(1); ters=(f*(W[T].mean(1)-r)).sum()<0
    koy(P,T,np.concatenate(U),no=no,ters=ters,aci=80,**k)
    if ad: DIP.setdefault(ad,[]).append(A.reshape(-1,3))
    return Q,A,B
YZ={}
def zy(ad,x,y,da=0.): # parçanın ön yüzündeki derinlik
    if ad not in YZ: q=np.concatenate(DIP[ad]); YZ[ad]=(LinearNDInterpolator(q[:,:2],q[:,2]),NearestNDInterpolator(q[:,:2],q[:,2]))
    a=YZ[ad][0](x,y); return np.where(np.isnan(a),YZ[ad][1](x,y),a)+da
def kutu(cx,cy,cz,W,H,D,yaw=0,roll=0,r=9,no=0,c=None,n=4,pan='O',m=KUM,d=0,es=.12,pitch=0,egim=0):
    """köşeleri yuvarlak kutu; izleyene bakan yüzü görselden"""
    P=[];T=[];o=0; a=np.linspace(-1,1,n+1)
    for ek in range(3):
        for sg in(1,-1):
            g,h=np.meshgrid(a,a,indexing='ij'); q=np.zeros((n+1,n+1,3)); q[...,ek]=sg; q[...,(ek+1)%3]=g; q[...,(ek+2)%3]=h; t=izg(n+1,n+1); P.append(q.reshape(-1,3)); T.append((t if sg>0 else t[:,::-1])+o); o+=(n+1)**2
    P=np.concatenate(P); T=np.concatenate(T); B=np.array([W,H,D])/2; r=min(r,B.min()*.95); q=P*B; i=np.clip(q,-(B-r),B-r); v=q-i; P=i+nrm(v)*r*(np.linalg.norm(v,axis=1,keepdims=True)>1e-6); N=nrm(np.where(np.abs(v)>1e-6,v,0)); P[:,0]+=egim*P[:,1]; P[:,2]+=es*D*(1-(P[:,0]/B[0])**2)*(1-(P[:,1]/B[1])**2)*(P[:,2]>0)
    co,si=cos(pitch),sin(pitch); Rx=np.array([[1,0,0],[0,co,-si],[0,si,co]]); co,si=cos(yaw),sin(yaw); Ry=np.array([[co,0,si],[0,1,0],[-si,0,co]]); co,si=cos(roll),sin(roll); Rz=np.array([[co,-si,0],[si,co,0],[0,0,1]]); M=Rz@Ry@Rx; P=P@M.T; N=N@M.T; P=P+[cx,cy,cz]; w=ss(.02,.25,N[:,2]); koy(P,T,uvp(P[:,0],P[:,1],pan),c=(hx('b57aa0') if c is None else c),m=m,d=d,no=no,dok=w,ref=(cx,cy,cz),aci=70); return M
def tel(L,r,n=5,no=0,c=GUL,ad=None,kapali=False,yassi=1.,d=8,uv=False,uc=True,duz=False):
    L=np.asarray(L,float); ad=ad or max(4,len(L)*3); Y=L if duz else crom(L,ad,kapali); W=dun(Y); P,T,_=boru(W,np.asarray(r)*K if np.ndim(r)==0 else np.interp(np.linspace(0,1,len(Y)),np.linspace(0,1,len(r)),r)*K,n,kapali=kapali,yassi=yassi,uc=uc); s.ekle(P,T,c['c'],c['m'],aci=80,d=d); s.S[-1][:,2]=no/255
def kontur(L,h,z,no,rim=None,c=None,pan='O',dome=0.,ks=None,m=KUM,hal=(1,.72,.38),y0=None,xe=0.):
    """kapalı konturdan kabartma levha: L noktaları (px), z(x,y) taban, h kalınlık, dome ortadaki bombe"""
    Q=np.asarray(L,float); o=Q.mean(0); n=len(Q); P=[];U=[]
    f=lambda q,dz:np.c_[q,z(q[:,0],q[:,1])+dz]
    P.append(f(Q,-3)); P.append(f(Q,h*.72)); 
    for t in hal: q=o+(Q-o)*(t if t<1 else .965); P.append(f(q,h+dome*(1-t*t)))
    P.append(f(o[None],h+dome)); P=np.concatenate(P); T=[izg(len(hal)+2,n,True)]; b=(len(hal)+1)*n; q=np.arange(n); T.append(np.stack([b+q,b+(q+1)%n,np.full(n,b+n)],1)); T=np.concatenate(T); w=np.ones(len(P)); koy(P,T,uvp(P[:,0],P[:,1],pan),no=no,ref=(*o,P[:,2].min()-60),aci=50,m=m)
    if rim: Z=np.c_[Q,z(Q[:,0],Q[:,1])+h*.75]; tel(Z,rim,6,no,kapali=True,ad=ks or n,duz=ks is None)
def bant(ad,L,h,off,no,R=None,c=None,pan='O',nb=9,kal=3.,Q=None,ek=None):
    """uzvu saran kayış: ön yüz görselden (L: orta çizgi noktaları), arka yarısı uzvun halkasından"""
    L=np.asarray(L,float); g=esit(L,nb); u=nrm(np.gradient(g,axis=0)); v=np.stack([-u[:,1],u[:,0]],1); v*=np.sign(v[:,1:2]); xs=g
    cx,w,zc,fo,ar=R; t=np.arcsin(np.clip((g[:,0]-cx)/w,-1,1)); t=np.interp(np.linspace(0,1,nb),[0,1],[-pi/2,pi/2]); on=np.stack([cx+(w+off)*np.sin(t),np.interp(np.sin(t),(g[:,0]-cx)/w,g[:,1])],1); zo=zc+(fo+off)*np.cos(t)
    tb=np.linspace(pi/2,3*pi/2,nb)[1:-1]; ab=np.stack([cx+(w+off)*np.sin(tb),np.interp(np.sin(tb),(g[:,0]-cx)/w,g[:,1])],1); zb=zc+(ar+off)*np.cos(tb); C=np.concatenate([np.c_[on,zo],np.c_[ab,zb]]); n=len(C); al=np.r_[np.ones(nb),np.zeros(n-nb)]
    ny=np.array([0,1.,0]); ds=nrm(np.c_[C[:,0]-cx,np.zeros(n),C[:,2]-zc]); P=[];U=[];D=[]
    for dy,do in((-.5,-3),(-.5,kal*.5),(-.42,kal),(.42,kal),(.5,kal*.5),(.5,-3)): q=C+ds*do; q[:,1]+=dy*h; P.append(q); U.append(uvp(np.r_[cx+w*.97*np.sin(t),np.full(n-nb,cx)],q[:,1],pan)); D.append(al)
    P=np.concatenate(P); koy(P,izg(6,n,True),np.concatenate(U),c=c,no=no,dok=np.concatenate(D),ref=(cx,L[:,1].mean(),zc),aci=60); return C
def toka(cx,cy,cz,W,H,yaw=0,roll=0,no=0,r=2.6,dil=True):
    co,si=cos(yaw),sin(yaw); Ry=np.array([[co,0,si],[0,1,0],[-si,0,co]]); co,si=cos(roll),sin(roll); M=np.array([[co,-si,0],[si,co,0],[0,0,1]])@Ry; a,b=W/2,H/2; k=3; Q=np.array([(-a+k,-b,0),(a-k,-b,0),(a,-b+k,0),(a,b-k,0),(a-k,b,0),(-a+k,b,0),(-a,b-k,0),(-a,-b+k,0)])@M.T+[cx,cy,cz]; tel(Q,r,5,no,kapali=True,duz=True)
    if dil: tel(np.array([(-a,0,1),(0,0,3),(a*.9,0,1)])@M.T+[cx,cy,cz],r*.6,4,no,ad=4)
def kel(cx,cy,cz,yari,no,roll=0,yaw=0,ac='ecc9c6',orta='d9a3a9',koyu='b8748a',w=.05,ayr=1): # kelebek arması
    co,si=cos(-roll),sin(-roll); x=np.array([co*cos(yaw),si,-sin(yaw)]); y=np.array([-si,co,0]); M=yer(dun([cx,cy,cz]),x,y,yari*K); i0=len(s.P); kelebek(s,M,'uclu',ayr,hx(ac),hx(orta),hx(koyu),GUL,w=w,h=.10,mine=True,kat=.12)
    for i in range(i0,len(s.P)): s.S[i][:,2]=no/255; s.S[i][:,3]=np.where(s.M[i][:,0]>.6,8,0)
KAY=sys.argv[3] if len(sys.argv)>3 else None
AY=lambda L:[(1017-x,y,*r) for x,y,*r in L] # görselde sağ-sol eş parçalar (eksen x=508.5)
# ---- pantolon: kalça gövdesi + iki bacak
B0=[(400,372,618,372,-2,76,72),(388,412,632,412,-2,82,82),(382,440,640,440,-3,80,84),(364,475,653,475,-5,84,98),(353,510,663,510,-7,86,106),(347,545,670,545,-8,84,106),(345,580,672,580,-8,78,100),(352,612,664,612,-8,62,80)]
_,A,_=tup(B0,16,0,28,.95,'pan')
SOLB=[(345,560,522,560,-4,80,98),(341,620,503,620,-3,80,94),(337,680,493,680,-2,77,88),(334,740,482,740,0,73,82),(331,790,473,790,2,70,76),(331,835,464,835,4,68,68),(339,868,456,868,5,62,58),(342,905,446,905,4,58,54),(326,935,438,935,1,58,60),(320,975,434,975,-3,58,64),(312,1015,437,1015,-7,60,68),(301,1050,426,1050,-10,60,68),(293,1085,417,1085,-13,60,68),(287,1115,419,1115,-15,62,70),(294,1138,410,1138,-16,58,62),(306,1152,392,1152,-17,46,48),(306,1170,391,1170,-18,44,46),(312,1190,386,1190,-19,38,40),(318,1215,378,1215,-20,32,34)]
SAGB=[(497,560,672,560,-4,80,98),(514,620,679,620,-3,80,94),(520,680,676,680,-2,77,88),(531,740,680,740,0,73,82),(535,790,677,790,2,70,76),(541,835,671,835,4,68,68),(552,868,661,868,5,62,58),(560,905,657,905,4,58,54),(556,935,665,935,1,58,60),(552,975,667,975,-3,58,64),(553,1015,671,1015,-7,60,68),(550,1050,673,1050,-10,60,68),(556,1085,680,1085,-13,60,68),(564,1115,677,1115,-15,62,70),(570,1138,668,1138,-16,58,62),(577,1152,660,1152,-17,46,48),(577,1170,660,1170,-18,44,46),(584,1190,654,1190,-19,38,40),(592,1215,646,1215,-20,32,34)]
for L,ad in((SOLB,'sol'),(SAGB,'sag')): tup(L[:15],38,2,22,.95,ad,kab=5.5); tup(L[14:],9,2,40,1.,ad,kab=0,buz=2.2)
def halka(L,y): L=np.array(L); return [np.interp(y,L[:,1],L[:,k]) for k in(0,2,4,5,6)]
def R_(L,y): a,b,z,f,r=halka(L,y); return ((a+b)/2,(b-a)/2,z,f,r)
# ---- içlik (krem) ve dik yaka
IC=[(462,48,555,48,-10,40,42),(456,66,560,66,-10,45,47),(452,92,566,92,-10,50,52),(440,112,578,112,-10,58,58),(410,140,610,140,-6,74,66),(396,175,626,175,-2,86,68),(392,215,630,215,-2,93,66),(398,260,624,260,-2,88,62),(404,310,616,310,-2,78,60),(406,350,614,350,-2,76,62),(402,392,618,392,-2,79,68)]
tup(IC,30,0,24,.95,'ic',kab=2,on='O')
Q=ara([(556,48,461,48,-10,38,40),(552,80,466,80,-10,40,42)],3); th=np.linspace(-pi,pi,25); P=np.stack([np.stack([(q[0]+q[2])/2+abs(q[0]-q[2])/2*sin(th),np.full(25,q[1]),q[4]+np.where(cos(th)>0,q[5],q[6])*cos(th)],-1) for q in Q]); koy(P,izg(3,25),None,c=hx('8a4668'),no=0,ref=(508,64,-10)); s.T[-1]=s.T[-1][:,::-1]
th=np.linspace(-pi,pi,29)[:-1]; tel(np.stack([508.5+46.5*sin(th),48-9*cos(th+pi)*0+ -7*(cos(th)<0)*-0+ -10*np.clip(-cos(th),0,1)+0*th,-10+np.where(cos(th)>0,40,42)*cos(th)],1),2.6,5,0,c=dict(c=hx('ddc3c6'),m=KUM),kapali=True,duz=True,d=0)
# ---- ceket: önü açık gövde
KS_=[(120,436,585),(150,464,556),(175,474,546),(200,476,544),(260,478,546),(320,476,548),(350,472,549),(372,468,552),(397,464,556)]
def kes(Q):
    y=Q[:,1]; a=np.interp(y,[k[0] for k in KS_],[k[1] for k in KS_]); b=np.interp(y,[k[0] for k in KS_],[k[2] for k in KS_]); c=(Q[:,0]+Q[:,2])/2; w=(Q[:,2]-Q[:,0])/2; e=.92; t=lambda x:np.sign(x)*np.arcsin(np.clip(np.abs(x),0,1)**(1/e)); return t((a-c)/w),t((b-c)/w)
CK=[(418,102,600,102,-14,40,62),(374,117,643,117,-12,58,76),(356,138,661,138,-8,76,86),(352,165,667,165,-4,92,90),(362,195,655,195,-3,102,88),(382,230,637,230,-3,107,84),(390,262,632,262,-3,104,80),(396,300,624,300,-3,97,75),(398,330,621,330,-3,92,73),(392,356,627,356,-3,92,76),(386,378,632,378,-3,94,80),(388,396,630,396,-3,92,78)]
# ön iki kanat ayrı, arka ayrı: kesim açısı satıra göre değişir
Q=ara(CK,30); tL,tR=kes(Q); c=(Q[:,0]+Q[:,2])/2; w=(Q[:,2]-Q[:,0])/2; e=.92; nk=9
def yuzey(T_,p,ic=0.):
    S_,C=np.sin(T_),np.cos(T_); S2=np.sign(S_)*np.abs(S_)**e; C2=np.sign(C)*np.abs(C)**e; x=c[:,None]+(w[:,None]-ic)*S2; y=np.broadcast_to(Q[:,1:2],x.shape); q=sF(np.arcsin(np.clip(S_,-1,1)))*np.where(np.abs(S_)<.95,1,1); qx=np.where(np.abs(T_)<pi/2,c[:,None]+w[:,None]*.975*np.where(np.abs(S2)<.9,S2,np.sign(S2)*np.minimum(np.abs(S2),1)),c[:,None]+w[:,None]*kis(q,w[:,None])); k=kabart(qx,y,3.)*np.abs(C)**.5 if not ic else 0; z=Q[:,4:5]+(np.where(C>=0,Q[:,5:6],Q[:,6:7])-ic)*C2+k*np.sign(C); return np.stack([x,y,z],-1),uvp(qx,y,p)
for T_,p in((np.linspace(-pi/2,tL,nk).T,'F'),(np.linspace(tR,pi/2,nk).T,'F'),(np.broadcast_to(np.linspace(pi/2,3*pi/2,17),(30,17)),'B')):
    A,U=yuzey(T_,p); r=np.repeat(np.c_[c,Q[:,1],Q[:,4]],A.shape[1],0); T=izg(30,A.shape[1]); W=dun(A.reshape(-1,3)); f=np.cross(W[T[:,1]]-W[T[:,0]],W[T[:,2]]-W[T[:,0]]); t=(f*(W[T].mean(1)-dun(r)[T].mean(1))).sum()<0; koy(A,T,U.reshape(-1,2),no=0,ters=t,aci=80)
    if p=='F': DIP.setdefault('cek',[]).append(A.reshape(-1,3))
    B_,_=yuzey(T_,p,5.); koy(B_,T,None,c=hx('8e3a6c'),no=0,ters=not t,aci=80) # iç yüz (astar)
    a=np.concatenate([A[-1],B_[-1]]); koy(a,izg(2,A.shape[1]),None,c=hx('b9578f'),no=0,ref=(508,300,0)) # etek ucu
    for j in((-1,) if T_[0,-1]<0 else (0,) if p=='F' else ()): a=np.concatenate([A[:,j],B_[:,j]]); koy(a,izg(2,30),None,c=hx('c8689f'),no=0,ref=(300 if j==-1 else 717,300,60))
    if p=='F': j=-1 if T_[0,-1]<0 else 0; Zf=A[:,j]+[0,0,1.5]; tel(Zf[3:],3.1,5,0,ad=60); FER=globals().setdefault('FER',[]); FER.append(Zf)
# fermuar dişleri
for Z in FER:
    q=crom(Z[3:],74); sg=1 if Z[5,0]<508 else -1
    for i in range(0,74,1): P,T=kure((0,0,0),(2.6*K,1.25*K,2.0*K),4,3); s.ekle(P+dun(q[i]+[sg*3.2,0,.6]),T,GUL['c'],GUL['m'],d=8,aci=30); s.S[-1][:,2]=0
# yaka fermuarı (içlik ortası)
y=np.linspace(76,386,26); q=np.c_[np.full(26,511.),y,zy('ic',np.full(26,511.),y,2.5)]; 
for dx in(-3.2,3.2): tel(q+[dx,0,0],1.7,4,0,ad=40)
for i in np.linspace(78,384,64): z=float(zy('ic',511.,i)); P,T=kure((0,0,0),(3.8*K,1.3*K,2.2*K),4,3); s.ekle(P+dun([511,i,z+3.5]),T,GUL['c'],GUL['m'],d=8,aci=30)
z=float(zy('ic',511.,92.)); kutu(511,88,z+7,9,22,5,r=2,c=GUL['c'],m=GUL['m'],d=8); tel([(511,98,z+8),(511,108,z+10),(511,116,z+11)],1.6,4,0); kel(511,124,float(zy('ic',511.,126.))+9,21,sert(('g',511,124,80,0)))
# ---- kapüşon: kenar eğrisi (yaka ucu → ense) ve arkaya sarkan torba
KEN=[(471,186,99),(462,152,92),(444,124,82),(420,104,72),(400,92,60),(384,72,38),(380,50,6),(392,35,-34),(432,24,-72),(508.5,17,-88)]
DIB=[(468,188,101),(440,168,99),(405,150,92),(376,140,78),(356,134,50),(350,134,6),(364,140,-48),(400,160,-88),(450,196,-104),(508.5,206,-108)]
BOM=[(471,188,100),(452,160,101),(425,136,95),(398,118,82),(366,100,52),(358,84,4),(366,78,-58),(398,92,-104),(446,112,-128),(508.5,118,-134)]
YAK=[(472,188,92),(466,158,84),(456,128,68),(452,108,50),(450,98,34),(450,92,8),(454,90,-24),(466,88,-48),(486,86,-60),(508.5,86,-64)] # astar: boynun dibine iner
DUD=[(471,187,99),(463,150,88),(450,116,74),(432,94,58),(420,80,44),(412,62,20),(416,50,-14),(432,42,-46),(462,36,-66),(508.5,34,-76)]
def serid(E,nu,nv,uvf,c=None,no=0,ter=False,dok=1.):
    G=np.stack([crom(np.array(e,float),nu) for e in E]); nr=len(G); t=np.linspace(0,nr-1,nv); from scipy.interpolate import PchipInterpolator as PI; G=PI(np.arange(nr),G,axis=0)(t); G2=G[:,::-1].copy()[:,1:]; G2[...,0]=1017-G2[...,0]; G=np.concatenate([G,G2],1); n=G.shape[1]; P=G.reshape(-1,3); T=izg(nv,n); W=dun(P); f=np.cross(W[T[:,1]]-W[T[:,0]],W[T[:,2]]-W[T[:,0]]); r=dun([508.5,95,-14]); t=(f*(W[T].mean(1)-r)).sum()<0; t=(not t) if ter else t; koy(P,T,uvf(P) if uvf else None,c=c if c is not None else BEYAZ,no=no,ters=t,aci=80,dok=dok); return G
HN=lambda P,a,b:ss(a,b,P[:,2])
kb=lambda P:uvp(P[:,0],P[:,1],'O')
dis=lambda P:np.where((P[:,2]>-20)[:,None],uvp(P[:,0],np.clip(P[:,1],40,1e3),'O'),uvp(508.5+(P[:,0]-508.5)*.8,np.clip(P[:,1]+60,130,335),'B'))
PEMB=hx('b8568f')
def kapd(P): w=ss(-34,6,P[:,2]); return w
G=np.stack([np.array(KEN),np.array(BOM),np.array(DIB)]); 
def yuk(E,nv,uvf,wf,c,ter): i=len(s.P); serid(E,17,nv,uvf,c=c,no=300-90,ter=ter); W=s.P[i]; P=np.c_[W[:,0]/K+X0,Y0-W[:,1]/K,W[:,2]/K]; s.S[i][:,4]=wf(P); return P
NOKAP=210
yuk((KEN,BOM,DIB),9,lambda P:np.where((P[:,2]>-12)[:,None],kb(P),dis(P)),lambda P:np.maximum(ss(8,40,P[:,2]),.85*ss(-20,-50,P[:,2])),PEMB,False)
for sg in(1,-1): G_=[crom(np.array(e,float),17)[12] for e in(KEN,BOM,DIB)]; from scipy.interpolate import PchipInterpolator as PI; q=PI([0,1,2],np.array(G_),axis=0)(np.linspace(0,2,14))+[0,-.6,-1.2]; q=q if sg>0 else q*[-1,1,1]+[1017,0,0]; tel(q,1.5,4,NOKAP,c=dict(c=hx('d987b4'),m=KUM),duz=True,d=0) # kapüşon dikişi
yuk((KEN,DUD,YAK),8,kb,lambda P:ss(-95,-60,P[:,2])*ss(10,30,P[:,1]),hx('8e3a68'),True)
e=crom(np.array(KEN,float),24); e=np.concatenate([e,(e[::-1]*[-1,1,1]+[1017,0,0])[1:]]); tel(e+[0,-1,1],3.,6,NOKAP,c=dict(c=hx('e2a6b4'),m=(.35,.4,0,0)),duz=True,d=0)
for sg in(1,-1): # ön kenarda fermuar dişleri
    q=crom(np.array(KEN[:5],float),26); q=q if sg>0 else q*[-1,1,1]+[1017,0,0]
    for i in range(26): P,T=kure((0,0,0),(2.6*K,1.5*K,2.2*K),4,3); s.ekle(P+dun(q[i]+[sg*3,2.,2]),T,GUL['c'],GUL['m'],d=8,aci=30); s.S[-1][:,2]=NOKAP/255
for L in([(403,102),(399,130),(388,165),(379,205),(376,240)],[(613,104),(625,128),(640,165),(645,205),(645,240)]): # bağcık
    q=np.array(L,float); z=np.maximum(zy('cek',q[:,0],q[:,1]),40)+np.array([10,10,9,9,10]); tel(np.c_[q,z],3.6,6,0,c=dict(c=hx('dda9bd'),m=KUM),ad=16,d=0); x,y=L[-1]; P,T,_=boru(dun([(x,y-2,z[-1]),(x,y+18,z[-1])]),4.4*K,8); s.ekle(P,T,GUL['c'],GUL['m'],d=8,aci=60)
# ---- kollar
KL=[(384,122,410,170,-6,24,26),(354,127,398,196,-6,36,40),(338,142,393,208,-6,43,46),(324,172,387,228,-6,45,48),(312,205,382,246,-6,46,50),(300,238,378,268,-6,46,50),(290,272,376,296,-6,45,48),(284,305,373,324,-6,45,48),(274,335,364,350,-6,45,48),(258,368,358,378,-5,48,52),(246,402,350,406,-4,51,54),(230,436,337,436,-3,53,55),(217,466,328,466,-2,54,56),(214,488,319,492,-1,50,52),(222,508,304,518,0,40,42),(222,516,290,524,1,34,35)]
MN=[(222,508,286,520,1,34,35),(220,522,284,534,1,35,36),(217,545,281,556,2,35,36),(217,558,280,570,2,35,36)]
for ay,ad in((0,'ksol'),(1,'ksag')):
    f=lambda L:[(1017-b,d,1017-a,c,*r) for a,c,b,d,*r in L] if ay else L
    tup(f(KL),32,1,22,.96,ad,kab=5.); tup(f(MN),5,1,20,1.,ad,kab=0,on='O'); Q=ara(f([(a+4,c,b-4,d,z,p-4,r-4) for a,c,b,d,z,p,r in MN]),3); th=np.linspace(-pi,pi,21); P=np.stack([np.concatenate([((q[:2]+q[2:4])/2)[None]+np.sin(th)[:,None]*(q[2:4]-q[:2])/2,(q[4]+np.where(cos(th)>0,q[5],q[6])*cos(th))[:,None]],1) for q in Q]); koy(P,izg(3,21),None,c=hx('6d2850'),no=1); s.T[-1]=s.T[-1][:,::-1]
    q=f(MN)[-1]; h=(np.array(q[2:4])-q[:2])/2; m=(np.array(q[2:4])+q[:2])/2; th=np.linspace(-pi,pi,21)[:-1]; tel(np.c_[m+np.sin(th)[:,None]*(h-1.5*np.sign(h)),q[4]+np.where(cos(th)>0,q[5]-1.5,q[6]-1.5)*cos(th)],3,5,1,c=dict(c=hx('c46a9c'),m=KUM),kapali=True,duz=True,d=0)
    toka(*( (236,536) if not ay else (781,536)),36,14,22,0,.15*(1 if ay else -1),no=1,r=1.6,dil=False)
kel(323,197,30,22,sert(('g',330,200,20,1)),roll=.45,yaw=-.95,ayr=0); kel(689,190,32,22,sert(('g',684,194,20,1)),roll=-.45,yaw=.95,ayr=0)
kel(600,182,float(zy('cek',600.,182.))+7,36,sert(('g',600,182,95,0)),roll=.06,w=.045)
# kol çantası ve kayışı
nk=sert(('g',690,265,20,1)); q=np.array(KL)[:, :]; Rk=(688,49,-6,46,50); C=bant('ks',[(641,330),(688,310),(735,296)],24,3,nk,Rk,c=hx('8c2f66')); toka(676,312,44,15,26,.0,-.2,nk)
kutu(714,265,38,58,96,30,.42,.02,9,nk,hx('c98db2')); kutu(719,242,52,46,46,8,.42,.02,4,nk,hx('dda9c4')); kutu(722,275,57,10,50,5,.42,.02,2,nk,hx('c76aa2')); toka(717,262,60,10,16,.42,0,nk,1.8); toka(735,262,53,8,16,.42,0,nk,1.6,False)
# fermuarlı yan cepler
for L in([(425,284),(418,305),(410,326),(403,346)],[(597,284),(603,305),(610,326),(617,346)]): q=np.array(L,float); tel(np.c_[q,zy('cek',q[:,0],q[:,1],2.5)],2.8,5,0,ad=10); kutu(*L[0],float(zy('cek',*map(float,L[0])))+4,8,18,5,0,.3 if L[0][0]<508 else -.3,2,0,GUL['c'],m=GUL['m'],d=8)
for x,y in((457,364),(455,387),(567,366),(568,387),(417,122)): z=float(zy('cek',float(x),float(y),1.)); P,T=kure((0,0,0),(4.5*K,4.5*K,2.5*K),8,4); s.ekle(P+dun([x,y,z]),T,GUL['c'],GUL['m'],d=8,aci=80)
for x in(456,566): kutu(x,376,float(zy('cek',float(x),376.))+1,20,44,6,0,0,3,0,hx('c86a9f')) # etek ucu çıtçıtlı parça
# omuz üstü krem kapak (sağ göğüs)
kontur([(400,134),(414,112),(446,134),(468,166),(474,196),(462,182),(440,158),(424,146)],3.5,lambda x,y:np.maximum(zy('cek',x,y),60)+1,0,None)
# ---- kemer, toka, köprüler
RB=(511,131,-3,82,82); C=bant('kemer',[(381,432),(445,433),(511,433),(575,433),(637,433)],42,6,0,RB,c=hx('b0578c'),nb=17,kal=5)
kz=lambda x:-3+88*np.sqrt(max(0,1-((x-511)/137)**2)); nt=sert(('g',511,433,85,0)); kutu(513,436,kz(513)+5,70,50,12,0,0,6,nt,GULK['c'],es=.05); toka(513,436,kz(513)+13,68,50,no=nt,r=3.2,dil=False); kel(514,438,kz(514)+15,30,nt,w=.055,ayr=2); kutu(515,413,kz(513)+11,26,10,8,0,0,2,nt,GUL['c'],m=GUL['m'],d=8)
for x,y,w_,h_ in((423,430,16,58),(588,434,18,62)): kutu(x,y,kz(x)+4,w_,h_,9,(x-511)/137*.8,0,3,sert(('g',x,433,70,0)),hx('c9a3b4'))
for x,y0,y1 in((420,384,404),(596,384,404)): kutu(x,394,float(zy('pan',float(x),398.))+3,17,30,6,(x-511)/110*.8,.0,2,0,hx('b98aa8'))
toka(634,433,30,10,40,.9,0,nt,2.4,False)
# sol yan çanta
nc=sert(('g',378,470,40,0)); kutu(374,458,42,62,96,34,-.55,.06,9,nc,hx('c07aa2')); kutu(364,432,58,44,44,8,-.55,.06,4,nc,hx('cf9cba')); kutu(355,452,60,12,32,6,-.55,.06,2,nc,hx('c76aa2')); toka(353,458,63,12,16,-.55,0,nc,1.8); tel([(388,416,58),(390,440,57),(388,470,55),(384,490,52)],2.,4,nc)
# halka, kelebek anahtarlık, püskül
nh=sert(('g',434,480,70,0)); z=float(zy('pan',434.,480.)); kutu(435,462,z+6,18,24,6,0,0,2,nh,hx('b0578c')); th=np.arange(20)*TAU/20; tel(np.c_[434+17.5*sin(th),484+18*cos(th),np.full(20,z+10)],2.6,6,nh,kapali=True,duz=True)
z2=float(zy('pan',432.,535.)); tel([(432,502,z+9),(432,512,z2+9),(432,522,z2+9)],2.2,5,nh); kel(432,528,z2+9,28,nh,ayr=2); tel([(432,548,z2+7),(432,562,z2+7)],2.4,5,nh); P,T=donel([(0,-55),(8,-55),(9.5,-52),(6.5,-10),(5,-6),(5,-2),(3,0)],10,eks=(1,.6)); P=P*K+dun([432,564,z2+8]); s.ekle(P,T,hx('dd9ab4'),(0,.6,0,0),aci=50,uv=uvp(P[:,0]/K+X0,Y0-P[:,1]/K)); s.S[-1][:,2]=nh/255; s.S[-1][:,4]=.9; P,T=donel([(4,-10),(5.5,-8),(5.5,-3),(4,0)],10,eks=(1,.7)); s.ekle(P*K+dun([432,561,z2+8]),T,GUL['c'],GUL['m'],d=8); s.S[-1][:,2]=nh/255
# sarkan kuşak (iki yüzlü, ucu hafif sallanır)
A=crom([(428,474),(396,494),(356,540),(322,602),(298,664),(284,724),(279,770)],22); B=crom([(436,492),(418,516),(376,566),(342,630),(326,690),(318,734),(281,773)],22); t=np.linspace(0,1,22); za=np.interp(t,[0,.2,.45,1],[74,72,64,46]); nk=sert({'Hips':.55,'Right_UpperLeg':.45}); G=np.stack([np.c_[A*(1-q)+B*q,za+4*sin(q*pi)+3*sin(t*9)] for q in np.linspace(0,1,5)],1)
for sg,da in((False,1.),(True,-1.)): P=G+[0,0,da]; koy(P,izg(22,5),uvp(P[...,0],P[...,1]).reshape(-1,2),no=nk,c=hx('c0689c'),ters=None,ref=(350,620,0 if not sg else 200),aci=80); s.S[-1][:,0]=np.repeat(.5*ss(.15,1,t),5)
for q in(A,B): i=len(s.P); tel(np.c_[q,za],2.2,4,nk,c=dict(c=hx('d988b0'),m=KUM),duz=True,d=0); n=len(s.P[i])-2; s.S[i][:n,0]=np.repeat(.5*ss(.15,1,t),4); s.S[i][n+1,0]=.5
# sağ uyluk askısı: düşey kayış, halka, iki yatay kayış, çanta
nu=sert(('g',600,640,70,2)); kay=lambda x,y,W,H,no,roll=0,c='a34a80',ek=3:kutu(x,y,float(zy('sag' if y>560 else 'pan',float(x),float(y)))+ek,W,H,6,(x-590)/90*.5+(.25 if y<560 else 0),roll,2,no,hx(c))
kay(585,480,20,60,sert(('g',585,480,70,0)),.12); kay(594,565,17,72,nu,.03); z=float(zy('pan',592.,515.)); th=np.arange(16)*TAU/16; tel(np.c_[592+14*sin(th),514+12*cos(th),np.full(16,z+9)],2.6,6,nu,kapali=True,duz=True); kay(616,672,22,70,nu,.06)
bant('u1',[(511,658),(560,640),(612,622),(676,606)],32,4,nu,R_(SAGB,635),c=hx('9c4478')); bant('u2',[(522,732),(575,716),(630,700),(680,688)],32,4,sert(('g',600,715,70,2)),R_(SAGB,712),c=hx('9c4478'))
Ru,Rv=R_(SAGB,635),R_(SAGB,712); zt=lambda R,x:R[2]+(R[3]+10)*np.sqrt(max(0,1-((x-R[0])/(R[1]+4))**2)); toka(568,634,zt(Ru,568),25,38,-.3,-.2,nu); toka(585,716,zt(Rv,585),27,36,-.15,-.2,nu); toka(629,704,zt(Rv,629),17,36,.3,-.15,nu,2.,False)
na=sert(('g',655,590,50,2)); kutu(652,590,64,86,128,38,.36,-.04,11,na,hx('c98db0')); kutu(664,560,82,68,70,9,.36,-.04,6,na,hx('d9b0c4')); kel(665,558,91,19,na,yaw=.36,roll=-.1); kutu(661,622,84,13,58,6,.36,0,2,na,hx('c25f98')); toka(661,611,89,14,18,.36,0,na,1.9); toka(693,606,72,8,18,.5,0,na,1.7,False); tel([(612,545,78),(613,575,79),(619,610,80),(626,638,80)],2.2,4,na)
# yan cepler (uyluk) ve baldır cepleri
def cep(cx,cy,cz,W,H,D,yaw,no,ro,kx,ky,kw,kh,sx,sy,sh,ty,pan='O',g='a27fb2'): M=kutu(cx,cy,cz,W,H,D,yaw,ro,8,no,hx(g)); n=M@[0,0,1]; kutu(*(np.array([kx,ky,cz])+n*D*.56*[0,0,1]),kw,kh,8,yaw,ro,4,no,hx('b99ac2')); z=cz+n[2]*D*.75; kutu(sx,sy,z,11,sh,6,yaw,ro,2,no,hx('b9629a')); toka(sx,ty,z+4,12,17,yaw,0,no,1.8)
np_=sert(('g',350,730,40,2)); cep(357,734,42,98,150,32,-.55,np_,.07,361,672,86,48,340,745,118,716)
nq=sert(('g',668,740,30,2)); cep(669,742,34,72,140,30,.72,nq,-.05,668,696,60,46,684,755,108,740)
nb=sert(('g',318,1000,20,2)); cep(316,1000,14,70,84,24,-.85,nb,.16,318,974,56,36,302,996,40,995); nr=sert(('g',668,1025,10,2)); cep(674,1028,4,66,128,22,1.0,nr,-.16,669,985,52,56,683,1010,40,1012)
# ---- dizlikler
DZ=[(383,844),(404,843),(427,848),(436,868),(441,884),(437,902),(432,915),(434,932),(424,950),(412,972),(395,978),(372,973),(356,957),(351,938),(354,920),(360,902),(355,888),(357,872),(368,856)]
for ay,L in((0,SOLB),(1,SAGB)):
    k_=(lambda q:[(1006-x+4,y+1) for x,y in q]) if ay else (lambda q:q); D_=k_(DZ); nd_=sert({('Left_' if ay else 'Right_')+'LowerLeg':.9,('Left_' if ay else 'Right_')+'UpperLeg':.1}); R=R_(L,908); cx=np.mean([p[0] for p in D_]); f=lambda x,y,R=R,cx=cx:R[2]+(R[3]+7)*np.sqrt(np.maximum(.05,1-((x-R[0])/(R[1]*1.18))**2))+5-((y-905)/75)**2*4
    kontur(crom(np.array(D_,float),44,True) if 0 else esit(np.array(D_+D_[:1],float),45)[:-1],11,f,nd_,3.8,dome=7,hal=(1,.80,.45),m=(.05,.35,0,0)); v=k_([(384,853),(394,870),(414,870),(428,853)]); q=np.array(v,float); tel(np.c_[q,f(q[:,0],q[:,1])+15],1.8,4,nd_,ad=8)
    bant('dk',[(R[0]-R[1],903),(R[0],908),(R[0]+R[1],908)] if not ay else [(R[0]-R[1],914),(R[0],910),(R[0]+R[1],902)],38,4,nd_,R,c=hx('c67aa8'))
    for x,y in(((347,905),(431,918)) if not ay else ((585,914),(653,900))): kutu(x,y,float(f(float(x),float(y)))-2,22,34,9,(x-cx)/60,0,4,nd_,hx('dcb6c4')); P,T=kure((0,0,0),(3.4*K,3.4*K,2.2*K),7,4); s.ekle(P+dun([x,y+8,float(f(float(x),float(y)))+5]),T,GUL['c'],GUL['m'],d=8); s.S[-1][:,2]=nd_/255
# ---- botlar
def bot(cx,yaw,on,ay):
    """cx: bilek ekseni px; on: burun ucu x kayması görselle örtüşsün diye yaw ile verilir"""
    co,si=cos(yaw),sin(yaw); no=3; dn=lambda a,y,f:np.stack([cx+a*co+f*si,y,-20+f*co-a*si],-1)
    H=[(1207,40,-52,40),(1225,42,-54,40),(1250,41,-55,38),(1275,39,-56,38),(1300,38,-58,40),(1322,38,-61,48),(1342,39,-64,62),(1358,41,-66,80),(1372,43,-68,104),(1383,45,-69,130),(1394,47,-70,152),(1404,48,-71,166),(1414,49,-71,173),(1424,49,-71,176)]
    H=np.array(H,float); from scipy.interpolate import PchipInterpolator as PI; yy=np.concatenate([np.linspace(1207,1330,8),np.linspace(1342,1424,13)]); w,b,f=PI(H[:,0],H[:,1:],axis=0)(yy).T; th=np.arange(28)*TAU/28
    def kont(w,b,f,g=0): m=np.minimum((f+b)/2,18.+0*f); C,S_=np.cos(th),np.sin(th); uz=np.where(C>0,f-m+g,m-b+g); pay=np.where(C>0,1-.10*C**2*np.clip((f-60)/110,0,1),1-.12*C**2*-1*-1); return (w+g)*np.sign(S_)*np.abs(S_)**.85*pay,m+uz*np.sign(C)*np.abs(C)**.9
    P=[]; F=[]
    for y,w_,b_,f_ in zip(yy,w,b,f): a_,ff=kont(w_,b_,f_); P.append(dn(a_,np.full(28,y),ff)); F.append(np.c_[a_,ff,np.full(28,y),cos(th)])
    P=np.array(P); F=np.array(F); T=izg(len(yy),28,True); X=P.reshape(-1,3); FF=F.reshape(-1,4)
    def yaz_(X,T,FF,ref,no=no,ust=0.):
        W=dun(X); fn=nrm(np.cross(W[T[:,1]]-W[T[:,0]],W[T[:,2]]-W[T[:,0]])); r=dun(ref); 
        if (fn*(W[T].mean(1)-r)).sum()<0: T=T[:,::-1]; fn=-fn
        on_=FF[T][:,:,3].min(1)>.42; t=T.reshape(-1); uo=uvp(np.clip(X[t,0],0,1023),X[t,1],'F'); uy=uvp((FF[t,1]+110)*1.6,FF[t,2],'Y'); m=np.repeat(on_,3); koy(X[t],np.arange(len(t)).reshape(-1,3),np.where(m[:,None],uo,uy),no=no,ters=False,aci=70)
    yaz_(X,T,FF,(cx+20*si,1330,0))
    # boğaz ağzı: içe kıvrılan yaka
    a_,ff=kont(w[0],b[0],f[0]); a2,f2=kont(w[0]-5,b[0]+5,f[0]-5); G=np.concatenate([dn(a_,np.full(28,1207.),ff),dn((a_+a2)/2,np.full(28,1203.),(ff+f2)/2),dn(a2,np.full(28,1207.),f2),dn(a2,np.full(28,1250.),f2)]); koy(G,izg(4,28,True),None,c=hx('c46a9c'),no=no,ref=(cx,1290,-20) ,aci=70)
    # taban: krem ara taban + dişli pembe
    wg,bg,fg=w[-1],b[-1],f[-1]; R=[]; FF2=[]
    for y,g in((1404,1),(1408,5),(1420,7),(1434,6),(1440,4)): a_,ff=kont(wg,bg,fg,g); y_=y+np.where((ff>-20)&(ff<46)&(y>1425),-9.,0)+np.where(ff>120,-4,0); R.append(dn(a_,y_,ff)); FF2.append(np.c_[a_,ff,np.full(28,y),cos(th)])
    yaz_(np.concatenate(R),izg(5,28,True),np.concatenate(FF2),(cx+30*si,1425,20))
    n=56; th=np.arange(n)*TAU/n; dis_=np.where(np.arange(n)%4<2,6.,0.)
    R=[]; FF2=[]
    for y,g,k in((1434,4,0),(1441,4,1),(1452,5,1),(1464,3,1)): a_,ff=kont(wg,bg,fg,g+k*dis_*.9); kem=(ff>-14)&(ff<40); y_=np.where(kem,np.minimum(y,1446.)-6,y)+np.where(k*(dis_==0)&(y>1450),-5,0); R.append(dn(a_,y_,ff)); FF2.append(np.c_[a_,ff,np.maximum(np.full(n,y),1444)])
    m=len(R)*n; X=np.concatenate(R+[dn(np.array([0.]),np.array([1460.]),np.array([50.]))]); FF2=np.concatenate(FF2+[[[0,50,1460]]]); q=np.arange(n); T=np.concatenate([izg(4,n,True),np.stack([m-n+q,m-n+(q+1)%n,np.full(n,m)],1)]); koy(X,T,uvp((FF2[:,1]+110)*1.6,FF2[:,2],'Y'),no=no,ref=(cx+30*si,1450,20),aci=28)
    # dil, bilek kayışı, bağcık
    zf=lambda y:np.interp(y,yy,f); on_=lambda a,y,e=0.:dn(np.asarray(a,float),np.asarray(y,float),zf(y)*np.sqrt(np.maximum(.1,1-(np.asarray(a,float)/np.interp(y,yy,w))**2*.55))+e)
    p=dn(0.,1222.,46.); kutu(p[0],p[1],p[2],52,66,12,yaw,0,7,no,hx('d9bcc6'),pitch=-.05); p=dn(0.,1222.,57.); kel(p[0],p[1]-1,p[2],17,no,yaw=yaw)
    nb=36; th=np.arange(nb)*TAU/nb; w_,b_,f_=PI(H[:,0],H[:,1:],axis=0)(1270); R=[];FF2=[]
    for dy,g in((-17,2),(-17,8),(-15,10),(15,10),(17,8),(17,2)): m_=(f_+b_)/2; a_=(w_+g)*np.sin(th); ff=m_+((f_-b_)/2+g)*np.cos(th); R.append(dn(a_,np.full(nb,1270.+dy),ff))
    X=np.concatenate(R); W=X; u=uvp(np.clip(X[:,0],290 if cx<508 else 576,383 if cx<508 else 672),X[:,1],'O'); koy(X,izg(6,nb,True),u,c=hx('d07aaa'),no=no,ref=(cx,1270,-20),aci=60,dok=np.tile(ss(-.1,.3,np.cos(th+yaw)),6)); p=dn((-24. if not ay else 20.),1268.,f_*.88+12); toka(p[0],p[1],p[2],23,34,yaw+(-.45 if not ay else .4),0,no,2.6)
    yb=np.linspace(1294,1372,6); LC=dict(c=hx('d0709c'),m=KUM)
    for i in range(5):
        for sg in(1,-1): a_=np.linspace(-19,19,7)*sg; y_=np.linspace(yb[i],yb[i+1],7); tel(on_(a_,y_,6+2.5*np.sin(np.linspace(0,pi,7))),2.7,4,no,c=LC,d=0,duz=True)
    for y in yb:
        for sg in(1,-1): p=on_(21*sg,y,3.); P,T=kure((0,0,0),(3.8*K,3.8*K,2.6*K),7,4); s.ekle(P+dun(p),T,GUL['c'],GUL['m'],d=8); s.S[-1][:,2]=no/255
bot(341,-.06,0,0); bot(620,.36,0,1)
if __name__=='__main__':
    P,N,C,M,S_,U,T=s.normal(); print('ham',len(P),len(T),'parça',len(s.P),'kutu',P.min(0).round(3),P.max(0).round(3)); W=sys.argv[4] if len(sys.argv)>4 else None
    if W: np.savez(W,P=P,N=N,C=C,M=M,S=S_,U=U,T=T)
    from pisir import pisir; D=list(pisir(s,sys.argv[1]+'/kiyafet_kralice.webp',.62,.0012,2048,8,.05,.0022,resim=KAY,kalite=88,isik=(-.38,.80,.46),tane=900.,aci=66,yogun=.9,buyut=1.5)) if '--ham' not in sys.argv else None
    if W: json.dump(RIJ,open(W.replace('ham','pis')+'.json','w'))
    if D: np.savez(W.replace('ham','pis'),**dict(zip('PNCMSUT',D))); print('pişti',len(D[0]),len(D[6]))

# Buz Perisi kıyafeti (RP seviye 20): özgün tasarım. Kürk yaka, buz işlemeli korse, bir yanı uzun kısa etek (altında kapalı şort), ince çorap, kürklü yarım çizme.
# Kurulum metreyle (dinlenme duruşu, +Z ön); renkler kis_doku.py'nin çizdiği kumaştan. Kemik ağırlığı ve yedi karaktere oturtma: kis_giy.py
import sys,json; from rpm import *; import kis_doku as D; from scipy.interpolate import PchipInterpolator as PI
s=Mod('kis'); RIJ=[]; KUM=(0,.62,0,0); SAT=(0,.42,0,0); GUM=dict(c=hx('d3e2f2'),m=(1,.20,0,0)); GUMK=dict(c=hx('8fa9c8'),m=(1,.30,0,0)); B_AC,B_OR,B_KO=hx('f6fcff'),hx('8fd2ff'),hx('2f7fd8'); BUZT=(0,.08,.20,1); KR_U,KR_D=hx('ffffff'),hx('dcebf8')
ETEK=5; R_=np.random.default_rng(51)
def sert(ag): RIJ.append(ag); return 9+len(RIJ) # ag: (x,y,z,tür) o noktadaki kumaşın ağırlığı
def tur(no): s.S[-1][:,2]=no/255
def koy(P,T,uv=None,c=(1,1,1),m=KUM,d=3,no=0,aci=62,ref=None,ters=None):
    P=np.asarray(P,float).reshape(-1,3); T=np.asarray(T,int)
    if ters is None: f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); r=P.mean(0) if ref is None else np.asarray(ref,float); r=r if r.ndim==1 else r[T].mean(1); ters=(f*(P[T].mean(1)-r)).sum()<0
    s.ekle(P,T[:,::-1] if ters else T,c,m,aci=aci,uv=uv,d=d); tur(no); s.S[-1][:,4]=0 if uv is None else 1
def izg(m,n,kap=False):
    i,j=np.meshgrid(np.arange(m-1),np.arange(n if kap else n-1),indexing='ij'); i,j=i.ravel(),j.ravel(); a=i*n+j; b=i*n+(j+1)%n; return np.concatenate([np.stack([a,b,b+n],1),np.stack([a,b+n,a+n],1)])
def tel(Y,r,n=5,no=0,c=GUM,kapali=False,yassi=1.,duz=True,ad=None,uc=True):
    Y=np.asarray(Y,float); Y=Y if duz else crom(Y,ad or len(Y)*3,kapali); r=r if np.ndim(r)==0 else np.interp(np.linspace(0,1,len(Y)),np.linspace(0,1,len(r)),r); P,T,_=boru(Y,r,n,kapali=kapali,yassi=yassi,uc=uc); s.ekle(P,T,c['c'],c['m'],aci=80,d=8); tur(no)
class Halka:
    """satır tablosundan gövde: y, x merkezi, yarım en, z merkezi, ön ve arka derinlik; n(açı,y) yüzey noktası (açı 0 ön, + sol)"""
    def __init__(h,R,us=.92): R=np.asarray(R,float); R=R[np.argsort(R[:,0])]; h.y0,h.y1=R[0,0],R[-1,0]; h.f=PI(R[:,0],R[:,1:],axis=0); h.us=us
    def n(h,a,y,dis=0.):
        a,y=np.broadcast_arrays(np.asarray(a,float),np.asarray(y,float)); cx,w,zc,f,b=np.moveaxis(h.f(np.clip(y,h.y0,h.y1)),-1,0); S_,C=np.sin(a),np.cos(a); q=lambda t:np.sign(t)*np.abs(t)**h.us
        dr=np.where(C>=0,f,b); p=np.stack([cx+w*q(S_),y,zc+dr*q(C)],-1); nr=nrm(np.stack([S_/w,0*S_,C/dr],-1)); return p+nr*np.asarray(dis)[...,None]
    def yon(h,a,y): e=1e-3; t=h.n(a+e,y)-h.n(a-e,y); v=h.n(a,y+e)-h.n(a,y-e); return nrm(np.cross(v,t))*1.
    def kabuk(h,ys,nh,ad,vf,no=0,kiv=None,m=KUM,uf=None,**k):
        a=np.linspace(-pi,pi,nh+1); A,Y=np.meshgrid(a,np.asarray(ys,float)); d=np.zeros_like(A) if kiv is None else kiv(A,Y); P=h.n(A,Y,d); u=A/(2*pi)+.5; u=u if uf is None else uf(u); c=np.stack([h.f(np.clip(Y,h.y0,h.y1))[...,0],Y,h.f(np.clip(Y,h.y0,h.y1))[...,2]],-1).reshape(-1,3); koy(P,izg(len(ys),nh+1),D.uv(ad,u,vf(Y)).reshape(-1,2),m=m,no=no,ref=c,aci=80,**k); return P
# ---- ortak süsler
def cer3(o,n,yuk=(0,1,0)): n=nrm(np.asarray(n,float)); y=np.asarray(yuk,float); y=nrm(y-n*(y@n)); x=np.cross(y,n); M=np.eye(4); M[:3,0],M[:3,1],M[:3,2],M[:3,3]=x,y,n,o; return M
def dok(P,M): return np.asarray(P,float)@M[:3,:3].T+M[:3,3]
def tas_(M,r,h,no,seed=1,uz=1.,n=6,ac=B_AC,orta=B_OR,koyu=B_KO):
    a=np.arange(n)*TAU/n+pi/2; K=np.stack([np.cos(a)*r,np.sin(a)*r*uz],1); tasEkle(s,K,h,ac,orta,koyu,m=BUZT,mat=M,seed=seed,ara=1 if n<=6 else 2,kat=.58,alt=.3); tur(no)
def damla(p,yon,L,r,no,seed=2): iksir(s,p,yon,L,r,B_AC,B_OR,B_KO,n=6,bas=.66,dip=.35,m=BUZT,seed=seed); tur(no)
def kar3(M,R,no,ince=.05,tas=True,dal=((.42,.30),(.68,.34)),seed=1,z=.0):
    """gümüş telden kar tanesi broş: altı kol, yan dallar, kol uçlarında ve ortada buz taşı"""
    for i in range(6):
        a=i*pi/3+pi/2; e=V(np.cos(a),np.sin(a),0); tel(dok([e*R*.12+V(0,0,z),e*R*.55+V(0,0,z+R*.05),e*R*.92+V(0,0,z)],M),[R*ince*1.2,R*ince,R*ince*.7],5,no,yassi=1.2)
        for t,l in dal:
            for sg in(1,-1): b=a+sg*pi/3; f=V(np.cos(b),np.sin(b),0); tel(dok([e*R*t+V(0,0,z),e*R*t+f*R*l+V(0,0,z)],M),[R*ince*.9,R*ince*.45],4,no)
        if tas: Q=M.copy(); Q[:3,3]=dok([e*R*.96+V(0,0,z)],M)[0]; c_,s_=np.cos(a-pi/2),np.sin(a-pi/2); Q[:3,:3]=M[:3,:3]@np.array([[c_,-s_,0],[s_,c_,0],[0,0,1]]); tas_(Q,R*.12,R*.12,no,int(seed)+i,1.7,4)
    f=np.arange(6)*pi/3; tel(dok(np.stack([np.cos(f)*R*.24,np.sin(f)*R*.24,0*f+z+R*.03],1),M),R*ince,4,no,kapali=True); Q=M.copy(); Q[:3,3]=dok([V(0,0,z+R*.03)],M)[0]; tas_(Q,R*.21,R*.16,no,seed+9)
def kurk(P,N,yat,L,w,no,egri=.62,seg=2,dip=KR_D,uc_=KR_U,seed=1):
    """kürk tutamları: P kök, N yüzey normali, yat: yatış yönü; her tutam kıvrılan ince külah"""
    g=np.random.default_rng(seed); n=len(P); N=nrm(np.asarray(N,float)); y=np.asarray(yat,float); y=nrm(y-N*(y*N).sum(1,keepdims=True)+g.normal(0,.30,(n,3))); x=nrm(np.cross(y,N)); L=L*g.uniform(.72,1.22,n)[:,None]; w=w*g.uniform(.8,1.2,n)[:,None]; q=[];c=[];nn=[]
    for k in range(seg):
        t=k/seg; o=P-N*.004+N*L*(.50*np.sin(t*1.5)-.10*t*t)+y*L*(1-np.cos(t*1.5))*(.55+egri); ww=w*[1.,.80][k]
        for j in range(3): a=j*TAU/3+pi/6; q.append(o+x*ww*np.cos(a)+N*ww*.75*np.sin(a)*(1-t*.5)+y*ww*.45*np.sin(a)*t); c.append(np.broadcast_to(kar(dip,uc_,.15+.85*t),(n,3))); nn.append(nrm(N+x*.22*np.cos(a)+V(0,.25,0)))
    q.append(P+N*L*.34+y*L*(.93*(.55+egri))); c.append(np.broadcast_to(uc_,(n,3))); nn.append(nrm(N+V(0,.35,0))); K=seg*3+1; Q=np.stack(q,1).reshape(-1,3); C=np.stack(c,1).reshape(-1,3); NN=np.stack(nn,1).reshape(-1,3); T=[]
    for k in range(seg-1):
        for j in range(3): a,b=k*3+j,k*3+(j+1)%3; T+=[(a,b,b+3),(a,b+3,a+3)]
    k=(seg-1)*3; T+=[(k+j,k+(j+1)%3,K-1) for j in range(3)]; T=(np.array(T)[None]+np.arange(n)[:,None,None]*K).reshape(-1,3)
    f=np.cross(Q[T[:,1]]-Q[T[:,0]],Q[T[:,2]]-Q[T[:,0]]); r=Q.reshape(n,K,3).mean(1)[np.repeat(np.arange(n),len(T)//n)]; T=T[:,::-1] if (f*(Q[T].mean(1)-r)).sum()<0 else T; s.ekle(Q,T,C,(0,.9,0,0),aci=180,d=2); tur(no); s.NO=getattr(s,'NO',{}); s.NO[len(s.P)-1]=NN
def kurkHalka(Y,r,adet,L,w,no,yat,yassi=1.,seed=1,kapali=False,nn=10,ustal=None):
    """kürk şerit: eğri boyunca tombul boru + üstünde tutamlar. ustal: hangi açılar tutam alır (iç yüz boş)"""
    Y=np.asarray(Y,float); rr=np.broadcast_to(np.asarray(r,float),(len(Y),)); P,T,_=boru(Y,rr*.92,nn,kapali=kapali,yassi=yassi); koy(P,T,None,c=kar(KR_D,KR_U,.45),m=(0,.9,0,0),d=2,no=no,ref=np.concatenate([np.repeat(Y,nn,0),Y[:1],Y[-1:]])if not kapali else np.repeat(Y,nn,0),aci=180)
    t,a,b=cerceveler(Y,kapali); g=np.random.default_rng(seed); d=np.r_[0,np.cumsum(np.linalg.norm(np.diff(Y,axis=0),axis=1))]; p=((np.arange(adet)+.5)/adet+g.uniform(-.4,.4,adet)/adet)%1; f=(np.arange(adet)*2.39996)%TAU; i=np.interp(p*d[-1],d,np.arange(len(Y))); j=i.astype(int).clip(0,len(Y)-2); u=(i-j)[:,None]; E=lambda q:q[j]*(1-u)+q[j+1]*u; A,B_,t_=E(a),E(b),E(t); Rr=np.interp(i,np.arange(len(Y)),rr)[:,None]; N=np.cos(f)[:,None]*A+np.sin(f)[:,None]*B_*yassi; K_=E(Y)+N*Rr*.92; N=nrm(N); ok=np.ones(adet,bool) if ustal is None else ustal(K_,N); yy=yat(K_,N,t_); kurk(K_[ok],N[ok],yy[ok],L,w,no,seed=seed+1)
# ---- GÖVDE (korse + roba): bel ince, göğüs hafif, omuzda kola karışır
GOV=Halka([(1.508,0,.058,-.012,.050,.058),(1.488,0,.078,-.014,.054,.068),(1.468,0,.112,-.014,.062,.078),(1.446,0,.142,-.012,.073,.086),(1.415,0,.153,-.008,.090,.092),(1.38,0,.149,-.005,.105,.092),(1.34,0,.139,-.004,.113,.088),(1.30,0,.130,-.004,.108,.083),(1.25,0,.119,-.004,.095,.078),(1.20,0,.111,-.003,.086,.074),(1.15,0,.108,-.003,.083,.075),(1.10,0,.116,-.004,.087,.083),(1.05,0,.132,-.005,.092,.095),(1.0,0,.146,-.007,.094,.104)])
gv=lambda y:(1.508-y)/.508
GOV.kabuk(np.linspace(1.508,1.02,34),44,'T',gv,0,m=SAT)
def egri(h,af,ys,dis): ys=np.asarray(ys,float); return h.n(np.array([af(y) for y in ys]),ys,dis)
def aciU(u): return u*pi # doku u'su (0 ön) → açı
vv=lambda y:gv(y)
onU=lambda y:.085+.135*np.clip(1-vv(y)/.62,0,1)**.9*float(ss(.12,.2,vv(y)))+.035*float(ss(.72,1,vv(y))); arU=lambda y:.80-.05*np.sin(np.clip((vv(y)-.2)/.8,0,1)*pi)
ust=1.508-.228*.508
for sg in(1,-1):
    y=np.linspace(ust,1.085,18); tel(egri(GOV,lambda q:sg*onU(q)*pi,y,.0015),.0028,5,0); tel(egri(GOV,lambda q:sg*arU(q)*pi,y,.001),.0022,4,0)
    y=np.linspace(ust-.004,1.09,14); tel(egri(GOV,lambda q:sg*(.44+.03*np.sin((ust-q)/.3*pi))*pi,y,.0),.0016,4,0,c=GUMK)
a=np.linspace(-pi,pi,49)[:-1]; tel(GOV.n(a,np.full(48,ust)+.012*np.cos(a)**2*(np.cos(a)<0)*0,.0015),.0034,5,0,kapali=True)
for k in range(6): # sırt bağcığı: gerçek ip, çapraz
    y0,y1=1.365-k*.043,1.365-(k+1)*.043
    for sg in(1,-1): t=np.linspace(0,1,7); an=pi+sg*(.115*(1-2*t))*pi; tel(GOV.n(an,y0+(y1-y0)*t,.003+.0022*np.sin(t*pi)*(1 if sg>0 else .3)),.0022,4,0,c=dict(c=hx('eef6ff'),m=(0,.5,0,0)))
    for sg in(1,-1): P,T=kure(GOV.n(pi+sg*.115*pi,y0,.002),.0042,7,5); s.ekle(P,T,GUM['c'],GUM['m'],d=8); tur(0)
# göğüs ortasında inen buz taşları
for i,(y,r) in enumerate(((1.352,.0105),(1.300,.0088),(1.252,.0076),(1.207,.0068),(1.163,.0062))): p=GOV.n(0,y,.002); tas_(cer3(p,GOV.yon(0.,y)*V(1,1,1)),r,r*.85,0,20+i,1.55); 
# dik yaka
YKA=Halka([(1.548,0,.0655,-.018,.048,.062),(1.532,0,.0625,-.016,.049,.061),(1.512,0,.062,-.013,.051,.062),(1.492,0,.074,-.013,.057,.070)])
YKA.kabuk(np.linspace(1.548,1.492,7),36,'YK',lambda y:(1.548-y)/.056,0); a=np.linspace(-pi,pi,41)[:-1]
P=np.stack([YKA.n(a,1.548,0.),YKA.n(a,1.548,-.0035),YKA.n(a,1.515,-.004)]); koy(P,izg(3,40,True),None,c=hx('8fb8e0'),no=0,ref=V(0,1.53,-.015)); s.T[-1]=s.T[-1][:,::-1]
tel(YKA.n(a,1.549,-.0015),.0030,5,0,kapali=True)
# ---- KÜRK YAKA: omuzların üstünde, önde V ile kavuşur
Q=[(.006,1.352,.124),(.040,1.395,.112),(.082,1.436,.086),(.118,1.462,.036),(.112,1.478,-.024),(.070,1.488,-.078),(0,1.490,-.098)]; Q=np.array(Q); Q=np.concatenate([Q*V(-1,1,1),Q[::-1][1:]]); Y=crom(Q,40); t=np.linspace(-1,1,40); rk=.024+.021*np.cos(t*pi/2)**.45+.006*np.exp(-(t/.35)**2)
ic=lambda K_,N:~((np.hypot(K_[:,0],K_[:,1]-1.340)<.034)|(N[:,1]<-.35)|((N*nrm(V(0,1.44,0)-K_*V(1,0,1)*1.-V(0,1.44,0)+1e-9)).sum(1)>.80))
kurkHalka(Y,rk,900,.040,.0056,0,lambda K_,N,t_:nrm(K_*V(1,0,1)*1.)+V(0,-1.05,0),yassi=.92,seed=4,ustal=ic)
M=cer3(GOV.n(0,1.340,.050),(0,.14,1)); br=sert((0,1.366,.11,0)); kar3(M,.046,br,seed=3,ince=.062); damla(dok([V(0,-.040,.003)],M)[0],(0,-1,.08),.040,.0072,br,5)
for sg in(1,-1): damla(dok([V(sg*.018,-.034,.002)],M)[0],(sg*.12,-1,.06),.026,.005,br,7+sg)
# ---- KOLLAR
OM,DR,EL=V(.160,1.430,-.006),V(.222,1.225,-.005),V(.285,.993,.001); KY=crom([V(.112,1.444,-.007),OM+V(.004,.0,0),V(.193,1.33,-.007),DR,V(.256,1.10,-.002),EL+V(-.003,.012,0)],30); kt=np.linspace(0,1,30)
kr=np.interp(kt,[0,.10,.20,.34,.48,.56,.70,.86,1],[.050,.0600,.0590,.0505,.0450,.0440,.0420,.0375,.0345])
t_,ka,kb=cerceveler(KY,yukari=(0,0,1)); nk=20; fk=np.linspace(0,TAU,nk+1); kol=lambda i,f,d=0.:KY[i]+(kr[i]+d)*(np.cos(f)*ka[i]+np.sin(f)*kb[i])
kv=np.random.default_rng(8).uniform(0,TAU,30)
P=np.stack([np.stack([kol(i,f,.0022*np.sin(f*3+kv[i//3])*float(np.exp(-((kt[i]-.52)/.10)**2)+.6*np.exp(-((kt[i]-.18)/.07)**2)+.35)) for f in fk]) for i in range(30)]); dis=np.sign((ka[10]*V(1,0,0)).sum()) # dış yüz u=.5
uo=(fk/TAU+(.5 if dis>0 else 0))%1; 
def kolYaz(sg):
    X=P*V(sg,1,1); u=(fk/TAU); du=.5 if dis>0 else 0.; uu=u+du; T=izg(30,nk+1); U=np.broadcast_to(uu,(30,nk+1)); c=np.repeat(KY*V(sg,1,1),nk+1,0); X_=X.reshape(-1,3)
    # doku dikişi iç yüzde: halka oradan başlatılır
    ky=nk//2 if dis>0 else 0; o=[(j+ky)%nk for j in range(nk)]; o=o+[o[0]]; X2=X[:,o]; koy(X2,T,D.uv('K',np.broadcast_to(np.linspace(0,1,nk+1),(30,nk+1)),np.broadcast_to(kt[:,None],(30,nk+1))).reshape(-1,2),m=SAT,no=1,ref=c,aci=80)
for sg in(1,-1):
    kolYaz(sg); f=fk[:-1]
    for i,r in((21,.0030),): tel(np.stack([kol(i,q,.001) for q in f])*V(sg,1,1),r,5,1,kapali=True)
    # pazubent: gümüş çift halka, arasında taşlar
    for i in(10,12): tel(np.stack([kol(i,q,.0015) for q in f])*V(sg,1,1),.0030,5,1,kapali=True)
    X=np.stack([np.stack([kol(i,q,.0025) for q in fk]) for i in(10,11,12)])*V(sg,1,1); koy(X,izg(3,nk+1),D.uv('KM',np.broadcast_to(np.linspace(.1,.6,nk+1),(3,nk+1)),np.array([.12,.5,.88])[:,None]*np.ones(nk+1)).reshape(-1,2),no=1,ref=np.repeat(KY[10:13]*V(sg,1,1),nk+1,0))
    fd=0 if dis>0 else pi
    for q in(-1.05,0,1.05): n_=(np.cos(fd+q)*ka[11]+np.sin(fd+q)*kb[11])*V(sg,1,1); tas_(cer3(kol(11,fd+q,.003)*V(sg,1,1),n_,-t_[11]*V(sg,1,1)),.0085 if q==0 else .006,.007,1,30+int(q*3),1.5)
    # el üstüne inen sivri manşet + kürk
    el=KY[-1]*V(sg,1,1); ta=t_[-1]*V(sg,1,1); kurkHalka(np.stack([KY[27]+(kr[27]+.010)*(np.cos(q)*ka[27]+np.sin(q)*kb[27]) for q in np.arange(16)*TAU/16])*V(sg,1,1),.0165,230,.026,.0044,1,lambda K_,N,tt:np.broadcast_to(ta*1.2,K_.shape),seed=11+sg,kapali=True,nn=7)
# ---- OMUZ: kabarık kolun üstünde gümüş kar tanesi, iki yanından inen inci
for sg in(1,-1):
    fd=0 if dis>0 else pi; n_=(np.cos(fd)*ka[5]+np.sin(fd)*kb[5])*V(sg,1,1); M=cer3(kol(5,fd,.004)*V(sg,1,1),n_+V(0,.25,0),V(0,1,0)); kar3(M,.030,1,seed=61+sg); damla(dok([V(0,-.026,.002)],M)[0],V(sg*.10,-1,0),.026,.0055,1,63)
# ---- KEMER
KEM=Halka([(1.112,0,.120,-.004,.091,.088),(1.085,0,.127,-.005,.094,.093),(1.055,0,.138,-.005,.098,.101)]); a=np.linspace(-pi,pi,49)
P=np.stack([KEM.n(a,y,d) for y,d in((1.110,-.004),(1.110,.005),(1.104,.0075),(1.066,.0075),(1.060,.005),(1.060,-.004))]); koy(P,izg(6,49),D.uv('KM',np.broadcast_to(a/TAU+.5,(6,49)),np.array([0,.04,.10,.90,.96,1])[:,None]*np.ones(49)).reshape(-1,2),no=0,ref=V(0,1.085,-.004),m=(0,.35,0,0))
for y in(1.110,1.060): tel(KEM.n(a[:-1],y,.0055),.0034,5,0,kapali=True)
M=cer3(KEM.n(0,1.085,.013),(0,.05,1)); tk=sert((0,1.085,.09,0)); P,T=levha(np.stack([np.cos(np.arange(6)*pi/3+pi/6)*.040,np.sin(np.arange(6)*pi/3+pi/6)*.040],1),.007,.002); s.ekle(P-V(0,0,.004),T,SAFIR:=hx('1f54a0'),(.2,.25,0,0),aci=35,mat=M,d=8); tur(tk); f=np.arange(6)*pi/3+pi/6; tel(dok(np.stack([np.cos(f)*.041,np.sin(f)*.041,0*f+.002],1),M),.0036,5,tk,kapali=True); kar3(M,.035,tk,seed=13,z=.0055)
for q in(.24,.46,.70): 
    for sg in(1,-1): tas_(cer3(KEM.n(sg*q*pi,1.085,.009),KEM.yon(sg*q*pi,1.085)),.0095,.008,0,40+int(q*10),1.2)
# ---- KALÇA + TAYT
KAL=Halka([(1.10,0,.112,-.004,.084,.082),(1.05,0,.128,-.005,.088,.092),(1.0,0,.143,-.007,.090,.101),(.965,0,.150,-.008,.089,.104),(.935,0,.150,-.009,.076,.096),(.915,0,.140,-.010,.050,.070)])
KAL.kabuk(np.linspace(1.10,.915,11),36,'L',lambda y:(1.10-y)/.9*0+.02+(1.10-y)*.5,2,uf=lambda u:(u*2)%1*0+np.abs((u*2+.0)%2-1))
BAC=Halka([(1.0,.084,.062,-.006,.070,.090),(.96,.087,.079,-.007,.082,.100),(.91,.089,.084,-.006,.085,.096),(.84,.092,.079,-.005,.080,.087),(.76,.096,.071,-.003,.072,.077),(.68,.100,.062,0,.064,.066),(.63,.102,.057,.003,.061,.058),(.59,.103,.055,.003,.059,.054),(.54,.105,.056,-.001,.055,.060),(.48,.107,.058,-.006,.053,.066),(.42,.109,.055,-.010,.049,.064),(.36,.110,.050,-.013,.046,.059),(.31,.111,.046,-.015,.043,.053)],.96)
def sagla(i0,sg):
    if sg>0: return
    for i in range(i0,len(s.P)): s.P[i]=s.P[i]*V(-1,1,1); s.T[i]=s.T[i][:,::-1]; 
def bacak(sg):
    i0=len(s.P); BAC.kabuk(np.r_[np.linspace(.985,.880,6),.8725,.8715,.867,np.linspace(.845,.33,28)],24,'L',lambda y:.02+(1.0-y)/.68*.98,2,uf=lambda u:(u+.25)%1.0001,kiv=lambda A,Y:np.where(Y>.872,.0030,0.)); a=np.linspace(-pi,pi,25)[:-1]; tel(BAC.n(a,np.full(24,D.CT-.002),.0012),.0022,4,2,kapali=True); sagla(i0,sg)
for sg in(1,-1): bacak(sg)
# ---- ETEK: kumaş (kalçaya asılı). Alt kat pilili beyaz, üst kat yaprak yaprak, en üstte kısa buz yaprakları
def kumas(P,U,no=ETEK,ic='5b97d6',m=SAT,kal=.0026,aci=70):
    ny,nx=P.shape[:2]; T=izg(ny,nx); X=P.reshape(-1,3); du=np.gradient(P,axis=1); dv=np.gradient(P,axis=0); n=nrm(np.cross(dv,du)); r=P*V(1,0,1)-V(0,0,-.005); n=n*np.sign((n*r).sum(-1).mean()); koy(P,T,U.reshape(-1,2),no=no,ref=V(0,0,0)+P.reshape(-1,3)*V(0,1,0),m=m,aci=aci); koy(P-n*kal,T,None,c=hx(ic) if isinstance(ic,str) else ic.reshape(-1,3),no=no,m=m,aci=aci); a,b=s.T[-2],s.T[-1]; f=lambda T_,X_:np.cross(X_[T_[:,1]-T_.min()]-X_[T_[:,0]-T_.min()],X_[T_[:,2]-T_.min()]-X_[T_[:,0]-T_.min()]).sum(0)
    s.T[-1]=np.where(True,s.T[-2]-s.T[-2].min()+s.T[-1].min(),0)[:,::-1]; return n
def etekN(a,h,dis=0.):
    """eteğin yüzeyi: kalçadan açılır, uzun yanda dikleşir"""
    h=np.asarray(h,float); b=KEM.n(a,np.full(np.shape(a),1.066),.002); k=KAL.n(a,np.clip(1.066-h,.965,1.1),.010); t=ss(0,.09,h)[...,None]; o=b*(1-t)+k*t+nrm(np.stack([np.sin(a),0*a,np.cos(a)],-1))*(.096*(1-np.exp(-h/.13))+.070*h+dis)[...,None]; o[...,1]=1.066-h; return o
yonA=lambda A:np.stack([np.sin(A),0*A,np.cos(A)],-1); boyA=lambda a:D.etekBoy(a/TAU+.5)
# alt kat: pilili beyaz, dıştakinden bir parmak uzun
nx,ny=145,12; aa=np.linspace(-pi,pi,nx); t=np.linspace(0,1,ny)[:,None]; A=np.broadcast_to(aa,(ny,nx)); bo=boyA(aa)+.026; H=t*bo; pil=np.abs((aa/TAU*36)%1*2-1)*2-1; P=etekN(A,H,-.004-.028*t)+yonA(A)*(pil[None]*(.002+.007*t))[...,None]; U=D.uv('E2',np.broadcast_to(np.linspace(0,1,nx),(ny,nx)),np.broadcast_to(t,(ny,nx))); kumas(P,U,ic='c4def4',aci=38,m=KUM); tel(P[-1],.0022,4,ETEK)
# dış kat: safir saten, ucu dalgalı düşer
nx,ny=97,17; aa=np.linspace(-pi,pi,nx); t=np.linspace(0,1,ny)[:,None]; A=np.broadcast_to(aa,(ny,nx)); H=t*boyA(aa); dal=.013*np.sin(aa*11)+.006*np.sin(aa*5+1); P=etekN(A,H,.012*t+.004)+yonA(A)*(dal[None]*ss(.25,1,t))[...,None]; kumas(P,D.uv('ET',np.broadcast_to(np.linspace(0,1,nx),(ny,nx)),H/D.ETB),ic='a9d0f1'); tel(P[-1],.0036,5,ETEK); UC=P[-1]
for k in range(3,nx-1,6): y=nrm(P[-1,k]-P[-3,k]); damla(P[-1,k],y,.020,.0046,ETEK,100+k)
# üst kat: kısa beyaz dantel
nx,ny=97,7; aa=np.linspace(-pi,pi,nx); t=np.linspace(0,1,ny)[:,None]; A=np.broadcast_to(aa,(ny,nx)); H=t*(.118+.010*np.abs(np.sin(aa*7))+.030*((1+np.cos(aa-pi*.56))/2)**2.6); P=etekN(A,H,.018*t+.010)+yonA(A)*(.007*np.sin(aa*14)*t)[...,None]; kumas(P,D.uv('UK',np.broadcast_to(np.linspace(0,1,nx),(ny,nx)),np.broadcast_to(t,(ny,nx))),ic='bcdcf5'); tel(P[-1],.0026,5,ETEK)
# kemerden sarkan zincirler
for sg in(1,-1):
    for a0,a1,sr,L in((.10,.34,.055,0),(.34,.62,.060,0)):
        t=np.linspace(0,1,15); A=sg*(a0+(a1-a0)*t)*pi; h=.012+sr*4*t*(1-t); Y=etekN(A,h,.024); 
        for k in range(14): P,T=kure((Y[k]+Y[k+1])/2,(.0036,.0036,.0036),6,4); s.ekle(P,T,INCI['c'] if 0 else hx('f2f8ff'),(.35,.15,.05,0),d=8); tur(ETEK)
        damla(Y[7]+V(0,-.003,0),(0,-1,0),.024,.0058,ETEK,50+int(a0*10))
# ---- ÇİZME
CIZ=Halka([(.512,.106,.0670,-.004,.0640,.0730),(.47,.107,.0655,-.006,.0610,.0735),(.40,.109,.0600,-.010,.0560,.0700),(.32,.111,.0520,-.015,.0490,.0600),(.24,.113,.0450,-.019,.0440,.0490),(.17,.114,.0420,-.019,.0450,.0460),(.135,.115,.0425,-.016,.0540,.0480),(.108,.116,.0410,-.006,.0760,.0580),(.085,.117,.0408,.010,.0990,.0760),(.062,.118,.0412,.024,.1150,.0920),(.045,.118,.0415,.030,.1230,.0990),(.034,.118,.0410,.032,.1230,.1010)],.96)
def cizme(sg):
    i0=len(s.P); CIZ.kabuk(np.r_[np.linspace(.362,.15,14),np.linspace(.135,.034,10)],30,'BT',lambda y:np.interp(y,[.034,.135,.42],[1,.74,0]),3,m=SAT)
    # taban ve topuk
    th=np.arange(34)*TAU/34; k0=CIZ.n(th,np.full(34,.036),.004)[:,[0,2]]
    def tab(K,y0,y1,c,m=(0,.3,0,.0),pah=.003): K=K if alan2(K)>0 else K[::-1]; P,T=levha(K,y1-y0,pah); P=np.stack([P[:,0],y0+P[:,2],P[:,1]],-1); koy(P,T,None,c=c,m=m,no=3,d=8,aci=40,ref=V(*P.mean(0)))
    tab(k0,.018,.038,hx('eaf4fd')); z=k0[:,1]; on=k0.copy(); on[:,1]=np.maximum(z,.018); ar=k0.copy(); ar[:,1]=np.minimum(z,-.022); o=k0.mean(0); tab(on*.98+o*.02,.001,.019,hx('2a63b0')); tab(ar*.98+np.array([o[0],-.05])*.02,.001,.019,hx('2a63b0')); tel(CIZ.n(th,np.full(34,.037),.0045),.0026,5,3,kapali=True)
    for yb,d in((.135,.002),): 
        a=np.linspace(-pi,pi,31)[:-1]; tel(CIZ.n(a,yb+.018*np.cos(a),d),.0032,5,3,kapali=True)
    # ön kenar şeritleri
    for q in(1,-1): y=np.linspace(.345,.155,10); tel(CIZ.n(q*pi*(.30-.16*np.clip((.42-y)/.285*.74/.7,0,1)),y,.0012),.0024,4,3)
    # bilek kemeri + taş, baldır broşu
    a=np.linspace(-pi,pi,31); X=np.stack([CIZ.n(a,y+.004*np.cos(a),d) for y,d in((.198,0),(.197,.0045),(.177,.0045),(.176,0))]); koy(X,izg(4,31),D.uv('KM',np.broadcast_to(np.linspace(0,.5,31),(4,31)),np.array([.05,.1,.9,.95])[:,None]*np.ones(31)).reshape(-1,2),no=3,ref=V(.114,.187,-.02))
    for y in(.198,.176): tel(CIZ.n(a[:-1],y+.004*np.cos(a[:-1]),.004),.0024,4,3,kapali=True)
    tas_(cer3(CIZ.n(0,.191,.006),(0,.1,1)),.0125,.010,3,60,1.25); kar3(cer3(CIZ.n(0,.298,.008),(0,.12,1)),.028,3,seed=23)
    for k_,y in enumerate((.252,.228)): tas_(cer3(CIZ.n(0,y,.003),(0,.15,1)),.0075-.0008*k_,.006,3,70+k_,1.6)
    # burunda gümüş uç + taşlı çizgi
    b=np.linspace(-1.15,1.15,13); tel(CIZ.n(b*.62,.050+.040*np.cos(b)**2,.002),.0026,5,3); tas_(cer3(CIZ.n(0,.088,.003),(0,.75,.6)),.0095,.008,3,90,1.5)
    yk=np.stack([CIZ.n(q,.358+.008*np.cos(q),.009) for q in np.arange(20)*TAU/20]); kurkHalka(yk,.0200,280,.031,.0050,3,lambda K_,N,tt:np.broadcast_to(V(0,-1.2,0),K_.shape)+nrm(K_*V(1,0,1)-V(.106,0,-.005))*.3,seed=31,kapali=True,nn=8)
    for q in(-.5,.5): Y=crom([CIZ.n(q+pi/2,.342,.024),CIZ.n(q+pi/2,.322,.024),CIZ.n(q+pi/2,.296,.018)],6); tel(Y,.0016,4,3); damla(Y[-1],(0,-1,0),.024,.0055,3,80)
    sagla(i0,sg)
for sg in(1,-1): cizme(sg)
if __name__=='__main__':
    P,N,C,M,S_,U,T=s.normal(); print('ham',len(P),len(T),'parça',len(s.P),'kutu',P.min(0).round(3),P.max(0).round(3)); KAY,W,CIK=sys.argv[1:4]; np.savez(W+'/ham.npz',P=P,N=N,C=C,M=M,S=S_,U=U,T=T); json.dump(RIJ,open(W+'/sert.json','w'))
    if '--ham' not in sys.argv:
        from pisir import pisir; D_=list(pisir(s,CIK+'/kiyafet_buzperisi.webp',.60,.0010,2048,8,.05,.0018,resim=KAY,kalite=90,isik=(-.38,.80,.46),tane=900.,aci=66,yogun=.75,buyut=1.5,isikli=.45)); np.savez(W+'/pis.npz',**dict(zip('PNCMSUT',D_))); print('pişti',len(D_[0]),len(D_[6]))

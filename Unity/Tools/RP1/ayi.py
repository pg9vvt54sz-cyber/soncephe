# RP40 Oyuncak ayı çantası, 3 seviye (3 = referansın tamamı; 2: kalp cep yok; 1: taç, kelebek toka ve cep yok). Yüzü karakterin arkasına (−Z) bakar.
# Kolçaklar (canta_kolcak): kapitone omuz askısı, delikli iç yüz, X dikişli yama, altın tokalar, dokuma kayış. Envanterde ve önizlemede bu parça görünür;
# karakterin üstünde aynı parçalar gövdenin eğrisine örülür.
import sys; from rpm import *
KUTU=(140,10,1110,1230); K0=.000345; X0,Y0=640,700; TUY=hx('ec8fab'); DERI=hx('b5598f'); LAV=hx('b57cbb'); PM=(0,.88,.03,0)
def yuz(a): y,x=np.mgrid[:a.shape[0],:a.shape[1]]; ol=a.shape[1]/(KUTU[2]-KUTU[0]); X=x/ol+KUTU[0]; Y=y/ol+KUTU[1]; return (X>500)&(X<850)&(Y>350)&(Y<505)
def ciz(sv,ayr=2):
    r=Res('ayi',KUTU); rs=np.random.default_rng(4); nu,nv=[(12,8),(18,12),(26,17)][ayr]; g=GUL; q=[3,4,6][ayr]; tuylu=[]
    def govde(P,T,c=TUY,m=PM,d=2,a0=.30,a1=.62,yasak=None,**k):
        """yüzü izleyene dönük köşeler görselden, arkada kalanlar düz tüy rengi"""
        N=np.zeros_like(P); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); [np.add.at(N,T[:,j],f) for j in range(3)]; N=nrm(N); w=ss(a0,a1,N[:,2]); w=w*(1-yasak(P)) if yasak else w; C=np.broadcast_to(c,P.shape)*(.93+.10*np.clip(-N[:,1:2],-1,1)); r.ekle(P,T,C,m,dok=w,aci=80,d=d,**k); return P,T,N
    def yum(o,b,e=1.,**k): # süper elipsoit (e<1 köşeli)
        P,T=kure((0,0,0),1.,nu,nv); P=np.sign(P)*np.abs(P)**e; P=P*np.array(b)+np.array(o); P+=nrm(P-np.array(o))*(sin(P[:,:1]*.09+P[:,2:]*.05)*1.6+sin(P[:,1:2]*.11)*1.2); return govde(P,T[:,::-1] if np.cross(P[T[0,1]]-P[T[0,0]],P[T[0,2]]-P[T[0,0]])@(P[T[0,0]]-np.array(o))<0 else T,**k)
    def kol(L,R): Y=crom(np.array(L,float),[7,10,15][ayr]); t=np.linspace(0,1,len(Y)); rr=np.interp(t,np.linspace(0,1,len(R)),R); P,T,_=boru(Y,rr,[8,12,18][ayr]); return govde(P,T)
    cep=sv>2; gz=lambda P:ss(0,1,(1-((P[:,0]-700)/215)**2-((P[:,1]-930)/190)**2)*4) if cep else np.zeros(len(P))
    F=[]
    # sırt çantası gövdesi (ayının arkasında): deri, fermuar
    P,T=kure((0,0,0),1.,nu,nv); P=np.sign(P)*np.abs(P)**.55*np.array([285,335,95])+np.array([640,880,-120]); r.ekle(P,T,DERI,(0,.5,.02,0),dok=0,aci=60,d=5)
    K=crom([(640+288*sin(a)*1.,880-338*cos(a)*1.) for a in np.arange(8)*TAU/8+.39],[14,24,40][ayr],True); r.tel(np.c_[K,np.full(len(K),-120.)],5,q,ad=len(K),kapali=True,dok=0)
    F.append(yum((640,860,0),(262,345,175),.92,yasak=lambda P:np.maximum(gz(P),ss(760,600,P[:,1])*ss(300,150,abs(P[:,0]-690))*.0)))
    F.append(yum((632,412,55),(287,200,205),.94))
    F.append(yum((432,272,10),(131,124,62),.96)); F.append(yum((853,280,10),(126,126,62),.96))
    F.append(yum((692,480,205),(114,93,88),.95,c=hx('ead3c6')))
    F.append(kol([(500,640,60),(430,700,110),(350,770,125),(300,815,110)],[70,104,104,52])); F.append(kol([(860,640,60),(900,700,110),(955,770,125),(990,815,110)],[70,96,100,52]))
    F.append(yum((380,1068,120),(152,150,125),.95)); F.append(yum((922,1064,120),(146,150,125),.95))
    # tüy tutamları: siluet kabarık görünsün
    for P,T,N in F:
        A=np.linalg.norm(np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]),axis=1); n=int(A.sum()/[1e9,1700,760][ayr]); 
        if not n: continue
        i=rs.choice(len(T),n,p=A/A.sum()); b=rs.dirichlet((1,1,1),n); o=(P[T[i]]*b[...,None]).sum(1); nn=nrm((N[T[i]]*b[...,None]).sum(1)); y=nrm(np.cross(nn,rs.normal(size=(n,3)))); d=nrm(nn*.75+np.array([0,.55,0])+rs.normal(size=(n,3))*.22); L=rs.uniform(9,17,n)[:,None]; tp=np.stack([o-nn*2+y*3.4,o-nn*2-y*3.4,o+d*L],1).reshape(-1,3); w=np.repeat(ss(.12,.42,nn[:,2]),3); c=np.repeat(np.broadcast_to(TUY,(n,3))*rs.uniform(.92,1.08,n)[:,None],3,0); Tt=np.arange(3*n).reshape(-1,3); Tt=np.concatenate([Tt,Tt[:,::-1]])
        r.ekle(tp,Tt,np.clip(c,0,1),PM,dok=w,uvp=np.repeat(o,3,0),aci=0); r.no=getattr(r,'no',{}); r.no[len(r.m.P)-1]=np.repeat(nn,3,0)
    # yüz
    for (x,z),y in(((568,238),405),((795,226),405)): r.top((x,y,z),(29,31,20),[8,12,18][ayr],[6,8,12][ayr],c=hx('1a0c0c'),m=(0,.30,0,0))
    for L in([(548,392),(530,389),(514,378)],[(543,398),(528,398),(513,392)],[(552,386),(540,375),(532,361)],[(813,390),(826,386),(836,381)],[(808,384),(817,374),(821,362)],[(815,397),(826,395),(835,389)]): r.tel([(*L[0],242),(*L[1],240),(*L[2],236)],3.6,q,ad=[3,5,8][ayr],uc=.25,c=dict(c=hx('24100f'),m=(0,.5,0,0)))
    r.top((700,430,288),(32,21,18),[8,12,18][ayr],[6,8,11][ayr],c=hx('5a2f2a'),m=(0,.45,0,0))
    for L in([(700,450,296),(701,470,297),(690,488,294),(672,493,287),(654,485,277),(650,476,274)],[(701,470,297),(712,488,294),(728,493,287),(742,486,277),(747,477,272)]): r.tel(L,3.4,q,ad=[5,9,16][ayr],c=dict(c=hx('4a2420'),m=(0,.7,0,0)))
    # kurdele
    PM2=dict(c=hx('d9609c'),m=(0,.38,.03,0))
    for L in([(622,585),(560,556),(500,565),(488,610),(500,672),(545,680),(622,640)],[(765,582),(800,560),(845,560),(878,640),(872,680),(820,672),(765,640)]): K=crom(L,[12,18,28][ayr],True); r.lev(K,36,12,222,c=PM2,aci=70)
    for L in([(640,640),(590,660),(560,690),(516,728),(560,738),(603,772),(625,720),(650,670)],[(740,660),(780,720),(812,765),(845,735),(877,728),(840,690),(790,658),(760,645)]): r.lev(L,16,5,206,c=PM2)
    r.top((695,620,240),(36,42,22),[8,12,16][ayr],[6,8,10][ayr],c=PM2['c'],m=PM2['m'])
    def kel(Ls,z,kr,h=9,ci=4.2,ic=5,m=MINE): # altın çerçeveli mineli kelebek
        for i,L in enumerate(Ls): K=r.cerceve(L,ci,q,[8,14,24][ayr],z); P,T=levha(icer(K,ci*.6),ic,0,True,z-ic*.5); r.ekle(P,T,P_AC,m,aci=30)
        a,b,(cx,cy),e=kr; r.top((cx,cy,z+3),(a,b,a),[6,8,10][ayr],[5,7,9][ayr],c=g['c'],m=g['m']); 
        for y in(1,-1): r.tel([(cx,cy-b*.8,z),(cx+y*b*.35,cy-b*1.35,z+2),(cx+y*b*.55,cy-b*1.5+e,z+2)],1.8,3,ad=[3,4,6][ayr])
    z=268
    kel(([[(686,622),(655,590),(617,584)],[(617,584),(630,628),(650,640),(686,634)]],[[(686,640),(655,642),(648,668)],[(648,668),(660,682),(684,672),(686,640)]],[[(706,622),(735,590),(761,582)],[(761,582),(752,625),(735,638),(706,634)]],[[(706,640),(735,645),(745,665)],[(745,665),(730,680),(706,665),(706,640)]]),z,(8,40,(696,636),0))
    def damla(x,y0,y1,b,z): r.tel([(x,y0-14,z),(x+5,y0-8,z),(x,y0,z),(x-5,y0-8,z)],2,3,ad=[4,6,10][ayr],kapali=True); K=np.array([(x,y0),(x+b,y0+(y1-y0)*.42),(x,y1),(x-b,y0+(y1-y0)*.42)],float); r.cerceve([K[[0,1]],K[[1,2]],K[[2,3]],K[[3,0]]],2.6,q,8,z); r.tas(K,9,z,seed=int(x),ara=1)
    damla(701,694,740,16,z-6)
    if sv>1:
        # taç: gerçek halka; öndeki desen görselden
        n=[20,36,60][ayr]; f=np.arange(n)*TAU/n; cx,cz=646,40; yt=lambda f:158-np.maximum.reduce([np.maximum(0,1-abs(((f-p+pi)%TAU)-pi)/.62)**1.35*h for p,h in((0,46),(1.22,32),(-1.22,32),(2.45,34),(-2.45,34))]); H=[(218,1.0,0),(206,1.03,0),(200,.985,0),(yt(f),1.02,0),(yt(f),.95,0),(218,.94,0)]; P=[]
        for y,e,_ in H: P.append(np.stack([cx+103*e*sin(f),np.broadcast_to(y,f.shape),cz+84*e*cos(f)],1))
        P=np.concatenate(P); a=np.arange(n); b=(a+1)%n; T=np.concatenate([np.concatenate([np.stack([a+j*n,b+j*n,b+(j+1)*n],1),np.stack([a+j*n,b+(j+1)*n,a+(j+1)*n],1)]) for j in range(5)]); u=P.copy(); u[:,0]=np.clip(u[:,0],552,740); r.ekle(P,T[:,::-1],g['c'],g['m'],aci=40,uvp=u,dok=ss(-.2,.2,np.tile(cos(f),6)))
        for p in(0,1.22,-1.22,2.45,-2.45): y=float(yt(np.array([p]))[0]); r.top((cx+103*sin(p),y-11,cz+84*cos(p)),13,[6,8,12][ayr],[5,6,9][ayr],c=g['c'],m=g['m'],dok=0.)
        kalp=lambda x,y,b:np.array([(0,-.45),(.35,-.85),(.8,-.8),(1,-.35),(.8,.2),(0,1),(-.8,.2),(-1,-.35),(-.8,-.8),(-.35,-.85)])*b+np.array([x,y]); K=kalp(652,180,27); r.cerceve(K,3.5,q,[10,16,24][ayr],cz+86,koseli=False); r.tas(K,13,cz+86,seed=2,ara=2)
        for p,b in((-.62,11),(.62,11),(-1.15,12),(1.15,12)): x=cx+106*sin(p); zz=cz+87*cos(p); r.top((x,183,zz),(b*max(.5,cos(p)),b*1.3,6),8,5,c=P_OR,aci=25)
        kel(([[(884,262),(866,215),(842,202)],[(842,202),(838,235),(855,258),(884,272)]],[[(882,275),(850,275),(842,290)],[(842,290),(858,303),(880,290),(882,275)]],[[(896,265),(925,245),(960,243)],[(960,243),(945,268),(925,278),(896,275)]],[[(896,278),(920,295),(915,322)],[(915,322),(898,318),(890,290),(896,278)]]),96,(7,26,(890,270),0)); damla(903,352,390,14,92)
    if cep:
        KL=[(700,812),(668,788),(610,778),(560,802),(532,850),(533,915),(560,975),(620,1042),(704,1098),(785,1045),(850,980),(888,915),(893,850),(872,800),(825,772),(775,776),(735,796)]; K=crom(KL,[20,34,60][ayr],True); D2=dict(c=hx('c8588f'),m=(0,.45,.02,0))
        r.lev(K+(K-np.array([706,930]))*.055+np.array([-6,6]),70,10,140,c=D2,aci=60); r.lev(K,40,16,196,c=D2,aci=60)
        # fermuar dişleri
        Z=crom([(538,880),(545,830),(575,795),(620,781),(665,788),(705,808),(745,790),(790,775),(835,780),(870,805),(890,850)],[10,34,76][ayr])
        for i,(x,y) in enumerate(Z): r.top((x-5,y-5+(i%2)*3,212),(3.4,3.0,3.4),4,3,c=ALTIN['c'],m=ALTIN['m'],aci=20)
        r.tel([(500,858,226),(508,880,232),(500,902,230),(492,880,230)],5,q,ad=[6,10,16][ayr],kapali=True); K=(np.array([(0,-.45),(.35,-.85),(.8,-.8),(1,-.35),(.8,.2),(0,1),(-.8,.2),(-1,-.35),(-.8,-.8),(-.35,-.85)])*31+np.array([494,955])); r.cerceve(K,4.5,q,[10,16,26][ayr],232,koseli=False); r.tas(K,13,232,seed=12,ara=2)
        kel(([[(716,905),(690,868),(650,860)],[(650,860),(658,898),(682,915),(716,918)]],[[(716,920),(685,920),(675,945)],[(675,945),(690,960),(712,945),(716,920)]],[[(732,905),(755,868),(791,860)],[(791,860),(785,898),(765,915),(732,918)]],[[(732,920),(762,922),(770,940)],[(770,940),(755,958),(735,945),(732,920)]]),244,(8,38,(724,918),0))
        for y in(1,-1): # defne dalları
            c=lambda a,b:((a if y>0 else 1438-a),b); r.tel([(*c(690,1002),240),(*c(650,990),240),(*c(612,955),238),(*c(590,915),236)],2.6,3,ad=[4,6,10][ayr])
            for a,b,e,f_ in((590,935,586,908),(600,945,578,928),(610,955,606,932),(622,968,590,955),(632,975,628,952),(645,985,612,980),(655,990,652,968),(668,996,640,1000)): r.tuy([c(a,b),c((a+e)/2,(b+f_)/2),c(e,f_)],7,240,[2,3,4][ayr],-.3,c=g['c'],m=g['m'])
        K=np.array([(723,984),(741,1005),(723,1028),(705,1005)],float); r.cerceve([K[[0,1]],K[[1,2]],K[[2,3]],K[[3,0]]],3,q,8,242); r.tas(K,9,242,seed=5,ara=1)
        # yan kayışlar ve altın halkalar
        for A,B,C in(([(405,808),(450,825),(500,840)],(445,810),(478,835)),([(925,848),(900,815),(882,800)],(905,820),(890,808))): L=[(*A[0],110),(*A[1],150),(*A[2],180)]; r.tel(L,18,6,ad=[4,6,9][ayr],yassi=.3,uc=.9,c=dict(c=hx('b9508a'),m=(0,.5,0,0))); [r.cerceve([np.array([(o[0]-14,o[1]-26),(o[0]+14,o[1]-20)]),np.array([(o[0]+14,o[1]-20),(o[0]+6,o[1]+30)]),np.array([(o[0]+6,o[1]+30),(o[0]-24,o[1]+22)]),np.array([(o[0]-24,o[1]+22),(o[0]-14,o[1]-26)])],4,q,[8,12,16][ayr],162) for o in(B,)]
    # taşıma kulpu
    Y=crom([(585,600,-190),(578,480,-206),(570,300,-190),(562,160,-170),(566,100,-160),(592,44,-150),(640,24,-148),(690,48,-150),(712,104,-160),(714,160,-170),(706,300,-190),(698,480,-206),(692,600,-190)],[11,20,36][ayr]); P,T,uvv=boru(Y,8,8,yukari=(0,0,1),yassi=4.0); r.ekle(P,T,LAV,(0,.7,0,0),dok=0,aci=50,d=3)
    # görselden gelen renk yalnız izleyene bakan yüzeyde: yan yüzler parçanın kendi renginde kalır (desen uzamaz)
    for i in range(len(r.m.P)):
        P,T,a=r.m.P[i],r.m.T[i]-r.m.parca[i][0],r.m.A[i]
        if a[0]==0 or r.m.S[i][:,4].max()==0 or len(P)<6: continue
        f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); N=np.zeros_like(P); [np.add.at(N,T[:,j],f) for j in range(3)]; N=nrm(N); N=N if (N*(P-P.mean(0))).sum()>0 else -N; r.m.S[i][:,4]*=ss(-.05,.35,N[:,2])
    return r.bitir(lambda P:np.c_[(X0-P[:,0])*K0,(Y0-P[:,1])*K0,-(P[:,2]+215)*K0]*[.80,.90,1.][sv-1])
def kolcak():
    r=Res('kolcak',KUTU); X=V(1.,0,0); KAP=hx('cf97d6'); BIYE=hx('b47cba'); IC=hx('a46fa8'); DEL=hx('74406c'); IP=hx('e6bff0'); YAMA=hx('ad72b4'); KAY=hx('a066a0'); KU=(0,.80,.02,0)
    def cat(Q,n): Y=crom(np.array(Q,float),n); t=nrm(np.gradient(Y,axis=0)); a=nrm(X-t*(t@X)[:,None]); return Y,t,a,np.cross(t,a)
    def serit(Q,w,kal,n,nu,c,dis=None,ci=None,m=KU,d=3): # düz şerit; dis(x,s) → (kabarma, koyuluk)
        Y,t,a,b=cat(Q,n); s=np.r_[0,np.cumsum(np.linalg.norm(np.diff(Y,axis=0),axis=1))]; w=np.broadcast_to(w,(n,)); u=np.linspace(-1,1,nu); x=np.r_[u[::-1],u]; ust=np.r_[np.ones(nu),np.zeros(nu)]; XX=np.outer(w/2,x); SS=np.outer(s,np.ones(2*nu)); h,k=dis(XX,SS) if dis else (0*XX,0*XX+1)
        H=np.where(ust>0,kal/2+h,-kal/2); P=(Y[:,None]+a[:,None]*XX[...,None]+b[:,None]*H[...,None]).reshape(-1,3); C=np.where(ust[None,:,None]>0,np.asarray(c)*k[...,None],np.asarray(c if ci is None else ci)).reshape(-1,3); N=2*nu; i,j=[q.ravel() for q in np.meshgrid(np.arange(n-1),np.arange(N),indexing='ij')]; j2=(j+1)%N
        T=np.concatenate([np.stack([i*N+j,i*N+j2,(i+1)*N+j2],1),np.stack([i*N+j,(i+1)*N+j2,(i+1)*N+j],1)]); uc=np.arange(N); T=np.concatenate([T]+[np.stack([np.full(N-2,o),o+(uc[2:] if z else uc[1:-1]),o+(uc[1:-1] if z else uc[2:])],1) for o,z in((0,1),((n-1)*N,0))]); r.ekle(P,T,np.clip(C,0,1),m,dok=0,aci=62,d=d)
        return lambda x_,s_,h_:(lambda q:np.stack([np.interp(s_,s,q[:,z]) for z in range(3)],-1))(Y)+(lambda q:np.stack([np.interp(s_,s,q[:,z]) for z in range(3)],-1))(a)*np.asarray(x_)[...,None]+(lambda q:np.stack([np.interp(s_,s,q[:,z]) for z in range(3)],-1))(b)*np.asarray(h_)[...,None],s[-1],(Y,t,a,b,s)
    def dikis(yer_,A,B,h,c=IP,uz=11,ara=8,en=1.7,ters=False): # yüzeye basan iplik dikişleri
        A,B=np.array(A,float),np.array(B,float); L=np.linalg.norm(B-A); n=max(1,int(L/(uz+ara))); t=(B-A)/L; q=np.array([-t[1],t[0]])*en; o=(np.arange(n)+.5)*L/n; p=A+t*o[:,None]; K=np.stack([p-t*uz/2,p-q,p+t*uz/2,p+q],1).reshape(-1,2); hh=h(K[:,0],K[:,1]) if callable(h) else np.full(len(K),float(h)); P=yer_(K[:,0],K[:,1],hh); i=np.arange(n)[:,None]*4; T=np.concatenate([i+[0,1,2],i+[0,2,3]]); r.ekle(P,T if ters else T[:,::-1],c,(0,.6,0,0),dok=0,aci=0)
    def toka(c,a,t,w,h,k=7.,orta=True):
        c,a,t=[np.asarray(v,float) for v in(c,a,t)]; R=16; K=[]
        for sx,sy,f0 in((1,1,0),(-1,1,pi/2),(-1,-1,pi),(1,-1,1.5*pi)): K+=[c+a*(sx*(w/2-R)+R*cos(f))+t*(sy*(h/2-R)+R*sin(f)) for f in f0+np.linspace(0,pi/2,6)]
        P,T,_=boru(np.array(K),k,10,kapali=True,yukari=np.cross(a,t),yassi=.85); r.ekle(P,T,GUL['c'],GUL['m'],dok=0,aci=60)
        if orta: P,T,_=boru(np.array([c-a*w/2,c,c+a*w/2]),k*.8,10); r.ekle(P,T,GUL['c'],GUL['m'],dok=0,aci=60)
    PR=62.
    def kap(x,s): f=lambda q:abs(((q/PR+.5)%1)-.5)*PR; e=np.minimum(f(x*1.15+s),f(x*1.15-s)); k=np.minimum(1,e/11)**.55; kn=np.clip((50-abs(x))/9,0,1)**.5; return (1+8.5*k)*kn,.70+.30*k*(.6+.4*kn)
    for y in(1,-1):
        o=lambda L:[((a if y>0 else 1272-a),b,c) for a,b,c in L]
        # kapitone omuz parçası
        Q=o([(560,628,-208),(556,540,-226),(545,400,-232),(524,260,-232),(496,150,-236),(415,62,-275),(340,82,-338),(290,165,-372),(262,280,-385),(243,385,-382),(238,440,-376)]); W=np.interp(np.linspace(0,1,150),[0,.3,.42,.85,1],[92,96,108,104,92]); f,L,(Y,t,a,b,sy)=serit(Q,W,15,150,17,KAP,kap,IC)
        for e in(1,-1): Z=Y+a*(W/2*e)[:,None]; P,T,_=boru(Z[::2],6.2,7,yassi=1.3); r.ekle(P,T,BIYE,KU,dok=0,aci=70,d=3); [dikis(f,(e*40,20+i*L/14),(e*40,20+(i+.92)*L/14 if i<13 else L-4),lambda x,s:8.8+0*x,uz=9,ara=7) for i in range(14) if 20+(i+1)*L/14<L+16]
        for z in np.arange(-3,int(L/PR)+4): # baklava dikişleri
            for g in(1,-1):
                s0,s1=(z+.5)*PR-g*36*1.15,(z+.5)*PR+g*36*1.15; k0,k1=np.clip([(6-s0)/(s1-s0),(L-6-s0)/(s1-s0)],0,1); k0,k1=min(k0,k1),max(k0,k1)
                if k1-k0>.15: dikis(f,(-36+72*k0,s0+(s1-s0)*k0),(-36+72*k1,s0+(s1-s0)*k1),lambda x,s:9.6+0*x,uz=8,ara=7,en=1.3)
        # delikli iç yüz
        gx,gs=np.meshgrid(np.arange(-40,41,8.),np.arange(10,L-8,8.)); gx=gx+((np.arange(len(gx))%2)*4)[:,None]; gx,gs=gx.ravel(),gs.ravel(); k=abs(gx)<43; gx,gs=gx[k],gs[k]; n=len(gx); K=(np.stack([gx,gs],1)[:,None]+np.array([[0,-2.7],[2.7,0],[0,2.7],[-2.7,0]])).reshape(-1,2); P=f(K[:,0],K[:,1],np.full(len(K),-8.4)); i=np.arange(n)[:,None]*4; r.ekle(P,np.concatenate([i+[0,1,2],i+[0,2,3]]),DEL,(0,.95,0,0),dok=0,aci=0)
        # X dikişli yama (iki yüzde)
        Q2=o([(247,418,-381),(238,455,-377),(231,500,-368)]); g,L2,_=serit(Q2,90,26,8,5,YAMA)
        for h,tr in((13.8,False),(-13.8,True)):
            for A,B in(((-37,8),(37,8)),((-37,L2-10),(37,L2-10)),((-37,8),(-37,L2-10)),((37,8),(37,L2-10)),((-37,8),(37,L2-10)),((37,8),(-37,L2-10))): dikis(g,A,B,h,uz=8,ara=5,ters=tr)
        # sırta gelen yastıklı panel (iki dilim, ortası havalandırma kanalı)
        Q3=[(640+y*98,y_,z) for y_,z in((640,-205),(700,-219),(860,-224),(1020,-221),(1110,-207))]; kp=lambda x,s,k0=kap:(lambda e,k:((3+9*k)*e,(.72+.28*k)*(.8+.2*e)))(np.clip((82-abs(x))/16,0,1)**.5,np.minimum(1,np.minimum(abs(((x*1.15+s)/PR+.5)%1-.5),abs(((x*1.15-s)/PR+.5)%1-.5))*PR/11)**.55); serit(Q3,166,10,64,25,hx('c98fd2'),kp)
        # dokuma kayış: tokadan alt tokaya, oradan çantanın dibine; geri dönen ikinci kat
        serit(o([(233,480,-372),(226,540,-362),(212,640,-345),(197,740,-322),(194,800,-306),(204,880,-280),(226,950,-250),(274,1040,-205),(345,1100,-165),(420,1112,-135)]),66,8,52,3,KAY); serit(o([(224,520,-372),(200,620,-360),(181,710,-340),(184,790,-318)]),62,6,20,3,KAY*.90)
        serit(o([(212,770,-316),(208,800,-310),(206,826,-304)]),70,9,6,3,KAY*.94)
        P,T,_=boru(np.array(o([(186,794,-318),(250,800,-276),(325,810,-222),(400,822,-150)]))[:],30,4,yukari=(0,0,1),yassi=.14,kesit=[(1,-1),(1,1),(-1,1),(-1,-1)]); r.ekle(P,T,KAY,KU,dok=0,aci=40,d=3)
        t1=nrm(V(-9*y,60,12)); a1=nrm(X-t1*(t1@X)); toka(o([(229,538,-364)])[0],a1,t1,104,92); t2=nrm(V(0,60,16)); toka(o([(190,797,-312)])[0],nrm(X-t2*(t2@X)),t2,86,80,6.4)
    return r.bitir(lambda P:np.c_[(X0-P[:,0])*K0,(Y0-P[:,1])*K0,-(P[:,2]+215)*K0])
def aski():
    """karakterin omzuna örülen askı: düz durur (y: boy, metre; ilk .40 kapitone, sonraki .46 dokuma kayış). Oyun bunu omuz çizgisine büker (rpesya.js)"""
    r=Res('aski',KUTU); X=V(1.,0,0); KAP=hx('cf97d6'); BIYE=hx('b47cba'); IC=hx('a46fa8'); DEL=hx('74406c'); IP=hx('e6bff0'); YAMA=hx('ad72b4'); KAY=hx('a066a0'); KU=(0,.80,.02,0)
    def cat(Q,n): Y=crom(np.array(Q,float),n); t=nrm(np.gradient(Y,axis=0)); a=nrm(X-t*(t@X)[:,None]); return Y,t,a,np.cross(t,a)
    def serit(Q,w,kal,n,nu,c,dis=None,ci=None,m=KU,d=3): # düz şerit; dis(x,s) → (kabarma, koyuluk)
        Y,t,a,b=cat(Q,n); s=np.r_[0,np.cumsum(np.linalg.norm(np.diff(Y,axis=0),axis=1))]; w=np.broadcast_to(w,(n,)); u=np.linspace(-1,1,nu); x=np.r_[u[::-1],u]; ust=np.r_[np.ones(nu),np.zeros(nu)]; XX=np.outer(w/2,x); SS=np.outer(s,np.ones(2*nu)); h,k=dis(XX,SS) if dis else (0*XX,0*XX+1)
        H=np.where(ust>0,kal/2+h,-kal/2); P=(Y[:,None]+a[:,None]*XX[...,None]+b[:,None]*H[...,None]).reshape(-1,3); C=np.where(ust[None,:,None]>0,np.asarray(c)*k[...,None],np.asarray(c if ci is None else ci)).reshape(-1,3); N=2*nu; i,j=[q.ravel() for q in np.meshgrid(np.arange(n-1),np.arange(N),indexing='ij')]; j2=(j+1)%N
        T=np.concatenate([np.stack([i*N+j,i*N+j2,(i+1)*N+j2],1),np.stack([i*N+j,(i+1)*N+j2,(i+1)*N+j],1)]); uc=np.arange(N); T=np.concatenate([T]+[np.stack([np.full(N-2,o),o+(uc[2:] if z else uc[1:-1]),o+(uc[1:-1] if z else uc[2:])],1) for o,z in((0,1),((n-1)*N,0))]); r.ekle(P,T,np.clip(C,0,1),m,dok=0,aci=62,d=d)
        return lambda x_,s_,h_:(lambda q:np.stack([np.interp(s_,s,q[:,z]) for z in range(3)],-1))(Y)+(lambda q:np.stack([np.interp(s_,s,q[:,z]) for z in range(3)],-1))(a)*np.asarray(x_)[...,None]+(lambda q:np.stack([np.interp(s_,s,q[:,z]) for z in range(3)],-1))(b)*np.asarray(h_)[...,None],s[-1],(Y,t,a,b,s)
    def dikis(yer_,A,B,h,c=IP,uz=11,ara=8,en=1.7,ters=False): # yüzeye basan iplik dikişleri
        A,B=np.array(A,float),np.array(B,float); L=np.linalg.norm(B-A); n=max(1,int(L/(uz+ara))); t=(B-A)/L; q=np.array([-t[1],t[0]])*en; o=(np.arange(n)+.5)*L/n; p=A+t*o[:,None]; K=np.stack([p-t*uz/2,p-q,p+t*uz/2,p+q],1).reshape(-1,2); hh=h(K[:,0],K[:,1]) if callable(h) else np.full(len(K),float(h)); P=yer_(K[:,0],K[:,1],hh); i=np.arange(n)[:,None]*4; T=np.concatenate([i+[0,1,2],i+[0,2,3]]); r.ekle(P,T if ters else T[:,::-1],c,(0,.6,0,0),dok=0,aci=0)
    def toka(c,a,t,w,h,k=7.,orta=True):
        c,a,t=[np.asarray(v,float) for v in(c,a,t)]; R=16; K=[]
        for sx,sy,f0 in((1,1,0),(-1,1,pi/2),(-1,-1,pi),(1,-1,1.5*pi)): K+=[c+a*(sx*(w/2-R)+R*cos(f))+t*(sy*(h/2-R)+R*sin(f)) for f in f0+np.linspace(0,pi/2,6)]
        P,T,_=boru(np.array(K),k,10,kapali=True,yukari=np.cross(a,t),yassi=.85); r.ekle(P,T,GUL['c'],GUL['m'],dok=0,aci=60)
        if orta: P,T,_=boru(np.array([c-a*w/2,c,c+a*w/2]),k*.8,10); r.ekle(P,T,GUL['c'],GUL['m'],dok=0,aci=60)
    PR=62.; LP=.40/K0; LK=.46/K0
    def kap(x,s): f=lambda q:abs(((q/PR+.5)%1)-.5)*PR; e=np.minimum(f(x*1.15+s),f(x*1.15-s)); k=np.minimum(1,e/11)**.55; kn=np.clip((58-abs(x))/9,0,1)**.5; return (1+9*k)*kn,.70+.30*k*(.6+.4*kn)
    duz=lambda a,b,z=0.:[(0,a+(b-a)*t,z) for t in(0,.33,.66,1)]
    n=130; Q=duz(0,LP); W=np.interp(np.linspace(0,1,n),[0,.3,.5,.85,1],[104,110,122,118,104]); f,L,(Y,t,a,b,sy)=serit(Q,W,16,n,15,KAP,kap,IC)
    for e in(1,-1): Z=Y+a*(W/2*e)[:,None]; P,T,_=boru(Z[::4],6.6,6,yassi=1.3); r.ekle(P,T,BIYE,KU,dok=0,aci=70,d=3); [dikis(f,(e*45,20+i*L/14),(e*45,20+(i+.92)*L/14 if i<13 else L-4),lambda x,s:8.8+0*x,uz=13,ara=10) for i in range(14)]
    dikis(f,(-40,L-86),(40,L-86),13.,uz=9,ara=6)
    # X dikişli yama, dokuma kayış (iki kat), kayış köprüsü, altın tokalar
    g,L2,_=serit(duz(LP-66,LP+54,-3.),96,30,8,5,YAMA)
    for A,B in(((-39,8),(39,8)),((-39,L2-10),(39,L2-10)),((-39,8),(-39,L2-10)),((39,8),(39,L2-10)),((-39,8),(39,L2-10)),((39,8),(-39,L2-10))): dikis(g,A,B,16.,uz=9,ara=6)
    serit(duz(LP+30,LP+LK),70,8,60,3,KAY); serit(duz(LP+60,LP+430,-9.),64,6,24,3,KAY*.90); serit(duz(LP+330,LP+372,-14.),78,8,5,3,KAY*.94)
    t1=V(0,1.,0); toka((0,LP+74,-16),X,t1,112,96); toka((0,LP+440,-12),X,t1,92,80,6.4)
    return r.bitir(lambda P:np.c_[P[:,0]*K0,P[:,1]*K0,-P[:,2]*K0])
if __name__=='__main__':
    yaz(aski(),sys.argv[1]+'/canta_aski.bin',L=((.40,.006),(.15,.02),(.05,.06)),buk=lambda P:np.stack([P[:,0]+P[:,1]*.25,(.11+P[:,2])*np.cos(P[:,1]/.11),(.11+P[:,2])*np.sin(P[:,1]/.11)],1))
    if len(sys.argv)>3: raise SystemExit # yalnız askı
    yaz(kolcak(),sys.argv[1]+'/canta_kolcak.bin',L=((.36,.008),(.12,.03),(.04,.1)))
    doku(sys.argv[2]+'/ayi.png',KUTU,814,sys.argv[1]+'/canta_ayi.webp',fon=lambda a:((a.max(2)>118)&(a[...,2]<a[...,0]*1.0))|yuz(a))
    for sv in(1,2,3): yaz(ciz(sv),sys.argv[1]+f'/canta_ayi{sv}.bin',L=((.42,.006),(.15,.02),(.05,.07)),uv=True,bilgi=dict(doku='canta_ayi'))

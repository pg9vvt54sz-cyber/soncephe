# M416 Kelebek Kraliçesi'nin öldürme sandığı: referans görseldeki sandık (ön yüz +Z). Kelebek görselden kabartılır, gövde ölçülü parçalarla kurulur.
import sys; from rpm import *; from scipy.spatial import ConvexHull; from scipy import ndimage as nd; from PIL import Image,ImageDraw
PEM=dict(c=hx('dd88b2'),m=(0,.40,0,0)); PEK=dict(c=hx('c9608f'),m=(0,.42,0,0)); LAV=dict(c=hx('b878c4'),m=(0,.38,0,0)); LAK=dict(c=hx('9c60b0'),m=(0,.42,0,0)); KREM=dict(c=hx('d6b9ae'),m=(0,.55,0,0)); KUM=dict(c=hx('e8cec4'),m=(0,.60,0,0)); KURD=dict(c=hx('ea86ae'),m=(0,.26,0,0)); KURI=dict(c=hx('b04a6e'),m=(0,.36,0,0)); AYAK=dict(c=hx('6e2c58'),m=(0,.45,0,0)); GOL=dict(c=hx('e09a82'),m=(1,.28,0,0)); GULK=dict(c=hx('a8604f'),m=(1,.34,0,0)) # renkler referans görselden ölçüldü
W,D=.5,.33; s=Mod('sandik'); OK=lambda m,**k:s.ekle(*m,**k)
def ko(P,T,M,mat=None,aci=26,d=0,**k):
    if M is PEM and not d: d=6
    s.ekle(P,T,M['c'],M['m'],aci=aci,mat=mat,d=d,**k)
def govde(R,M):
    """köşeleri pahlı dikdörtgen halkalar: [(yarı en, yarı derinlik, köşe pahı, y)]"""
    P=[]
    for w,d,c,y in R: P+=[(w,y,d-c),(w-c,y,d),(-w+c,y,d),(-w,y,d-c),(-w,y,-d+c),(-w+c,y,-d),(w-c,y,-d),(w,y,-d+c)]
    P=np.array(P,float); T=[]; q=np.arange(8); w=(q+1)%8
    for i in range(len(R)-1): a=i*8; b=a+8; T+=[np.stack([a+q,b+w,a+w],1),np.stack([a+q,b+q,b+w],1)]
    n=len(P)-8; T.append(np.array([(n,n+i+1,n+i) for i in range(1,7)])[:,[0,1,2]]); T.append(np.array([(0,i,i+1) for i in range(1,7)])); T=np.concatenate(T); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); o=P[T].mean(1)-P.mean(0); T=np.where(((f*o).sum(1)<0)[:,None],T[:,::-1],T); ko(P,T,M)
def kabuk(Q,b,M,mat=None,aci=24):
    """noktaların pahlı dışbükey kabuğu"""
    Q=np.asarray(Q,float); O=np.array([[x,y,z] for x in(-1,1) for y in(-1,1) for z in(-1,1)],float)*b*np.array([1,1,1])*.5; O=np.concatenate([np.diag([b]*3),-np.diag([b]*3)]) if b else np.zeros((1,3)); P=(Q[:,None]+O[None]).reshape(-1,3); h=ConvexHull(P); T=h.simplices.copy(); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); T=np.where(((f*h.equations[:,:3]).sum(1)<0)[:,None],T[:,::-1],T); k=np.unique(T); y=np.full(len(P),-1); y[k]=np.arange(len(k)); ko(P[k],y[T],M,mat,aci)
def kutu(a,b,bev,M,mat=None): kabuk([[x,y,z] for x in(a[0]+bev,b[0]-bev) for y in(a[1]+bev,b[1]-bev) for z in(a[2]+bev,b[2]-bev)],bev,M,mat)
ON=lambda z=D:yer((0,0,z)); SAG=lambda x=W:yer((x,0,0),(0,0,-1),(0,1,0)); SOL=lambda x=W:yer((-x,0,0),(0,0,1),(0,1,0)); ARKA=lambda z=D:yer((0,0,-z),(-1,0,0),(0,1,0))
# eğimli kapak yüzleri: x sağa, y eğim boyunca yukarı
K0,K1,KY,KU,KI=.425,.565,.655,.105,.095          # kapak altı, dik yüzün üstü, tepe; içeri çekilme x, z
eg=lambda n,o,x,y:yer(o,x,y); EON=yer((0,K1,D),(1,0,0),(0,KY-K1,-KI)); ESAG=yer((W,K1,0),(0,0,-1),(-KU,KY-K1,0)); ESOL=yer((-W,K1,0),(0,0,1),(KU,KY-K1,0))
def panel(K,mat,serit=0,kal=.006,al=True,ic=LAV):
    """çerçeveli lavanta panel: K kontur; serit: eğik şerit sayısı"""
    K=np.asarray(K,float); K=K if alan2(K)>0 else K[::-1]; q=np.c_[K,np.full(len(K),.001)]; k4=np.array([(-1,-1),(1,-1),(.45,1),(-.45,1)][::-1],float); P,T,_=boru(q,kal,4,kapali=True,yukari=(0,0,1),kesit=k4); ko(P,T,GOL if al else PEM,mat,aci=20); P,T=levha(icer(K,kal*.6),.0022,0,False,0); ko(P,T,ic,mat)
    if serit:
        x0,x1=K[:,0].min(),K[:,0].max(); y0,y1=K[:,1].min()+kal*1.6,K[:,1].max()-kal*1.6; h=y1-y0; g=(x1-x0)*.05
        for i in range(serit): x=x0+(x1-x0)*(.30+.16*i); P,T=levha([(x,y0),(x+g,y0),(x+g+h*.9,y1),(x+h*.9,y1)],.0045,.001,False,0); ko(P,T,LAK,mat)
def tel(L,r,mat=None,M=GOL,n=6,ad=None,kapali=False,yu=(0,0,1),duz=False): Y=np.asarray(L,float) if duz else crom(L,ad or len(L)*5,kapali); P,T,_=boru(Y,r,n,kapali=kapali,yukari=yu); ko(P,T,M,mat,aci=80)
def cubuk(L,en,kal,mat,M=GOL,z=0.,kapali=False):
    """köşeli çizgi boyunca pahlı dikdörtgen kesitli çıta"""
    L=np.asarray(L,float); k=np.array([(-1,0),(1,0),(1,.65),(.7,1),(-.7,1),(-1,.65)][::-1],float)*[en,kal]; O=[]
    n=len(L); t=nrm(np.diff(L,axis=0)); nr=np.stack([-t[:,1],t[:,0]],1); 
    for i in range(n): a,b=nr[max(0,i-1)],nr[min(n-2,i)]; m=nrm(a+b); m=m/max(.4,m@b); O.append(np.c_[L[i]+k[:,:1]*-m,np.full(6,z)+k[:,1]])
    P=np.concatenate(O); q=np.arange(6); w=(q+1)%6; T=[]
    for i in range(n-1): a=i*6; b=a+6; T+=[np.stack([a+q,a+w,b+w],1),np.stack([a+q,b+w,b+q],1)]
    e=(n-1)*6; T+=[np.array([(0,i+1,i) for i in range(1,5)]),np.array([(e,e+i,e+i+1) for i in range(1,5)])]; T=np.concatenate(T); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); 
    if (f[:,2]*(P[T][:,:,2].mean(1)-z-kal*.3)).sum()<0: T=T[:,::-1]
    ko(P,T,M,mat,aci=20)
# --- gövde, bant, kapak
govde([(W-.012,D-.012,.034,.045),(W,D,.036,.055),(W,D,.036,.375),(W-.008,D-.008,.034,.386)],PEM)
govde([(W+.004,D+.004,.037,.050),(W+.010,D+.010,.038,.056),(W+.010,D+.010,.038,.082),(W+.002,D+.002,.036,.090)],PEM)
govde([(W-.004,D-.004,.036,.378),(W+.011,D+.011,.040,.386),(W+.011,D+.011,.040,.417),(W-.004,D-.004,.036,.426)],GOL)
govde([(W-.006,D-.006,.036,.422),(W+.006,D+.006,.040,.430),(W+.006,D+.006,.040,.446),(W,D,.038,.453),(W,D,.038,K1-.004),(W-.006,D-.004,.040,K1+.004),(W-KU+.006,D-KI+.004,.060,KY-.004),(W-KU-.006,D-KI-.006,.058,KY)],PEM)
for a,b in(((-.355,-.17),(-.10,.17)),((.10,-.17),(.355,.17))):   # kapak üstünde kabartma çerçeve
    c=.03; K=[(a[0]+c,a[1]),(b[0],a[1]),(b[0],b[1]),(a[0]+c,b[1]),(a[0],b[1]-c),(a[0],a[1]+c)] if a[0]<0 else [(a[0],a[1]),(b[0]-c,a[1]),(b[0],a[1]+c),(b[0],b[1]-c),(b[0]-c,b[1]),(a[0],b[1])]; P,T=levha(K,.007,.006,False,0); ko(P,T,PEM,yer((0,KY,0),(1,0,0),(0,0,-1)))
# --- ön ve arka yüz
for mt in(ON(),ARKA()):
    for x in(-1,1):
        panel([(x*.235,.512),(x*.425,.512),(x*.392,.552),(x*.268,.552)],mt,al=False,kal=.007)
        panel([(x*.425,.150),(x*.448,.150),(x*.448,.352),(x*.425,.352)],mt,al=False,kal=.004); cubuk([(x*.414,.128),(x*.414,.356)],.0026,.004,mt)
        panel([(x*.180,.088),(x*.372,.088),(x*.334,.132),(x*.216,.132)],mt,3,kal=.005)
        cubuk([(x*.500,.446),(x*.450,.446),(x*.450,.446)],.001,.001,mt,PEM) if 0 else None
    cubuk([(-.178,.076),(-.128,.122),(.128,.122),(.178,.076)],.0075,.010,mt); P,T=levha([(-.170,.050),(.170,.050),(.170,.072),(.124,.112),(-.124,.112),(-.170,.072)],.014,.005,False,0); ko(P,T,PEM,mt)
# --- eğimli yan yüzlerde çizgili paneller
for mt in(ESAG,ESOL):
    for x in(-1,1): panel([(x*.100,.030),(x*.190,.030),(x*.175,.105),(x*.100,.105)],mt,2,kal=.004)
# --- kemerler: krem şerit + rose gold kenar
def kemer(L,en,mat):
    """L: yüzey boyunca (yatay, y) çizgisi; mat: yatay eksenin yönü"""
    L=np.asarray(L,float); O=[L[0]]
    for i in range(1,len(L)-1): a=L[i]+nrm(L[i-1]-L[i])*.018; b=L[i]+nrm(L[i+1]-L[i])*.018; O+=[a*(1-t)**2+2*L[i]*t*(1-t)+b*t*t for t in(0,.25,.5,.75,1)]
    O=np.array(O+[L[-1]]); Y=np.c_[np.zeros(len(O)),O[:,1],O[:,0]]; k=np.array([(-1,-1),(1,-1),(1,.6),(.96,1),(-.96,1),(-1,.6)])*[en,.005]; P,T,_=boru(Y,1.,6,yukari=(1,0,0),kesit=k[:,::-1]*[1,1]); 
    t=nrm(np.gradient(O,axis=0)); nr=np.stack([t[:,1],-t[:,0]],1); m=len(O); X=np.linspace(-1,1,9)
    if (nr*(O-[0,.35])).sum()<0: nr=-nr
    P=np.stack([np.c_[np.full(m,x*en),(O+nr*(.007+.002*(1-x*x)))[:,1],(O+nr*(.007+.002*(1-x*x)))[:,0]] for x in X],1).reshape(-1,3); i,j=[a.ravel() for a in np.meshgrid(np.arange(m-1),np.arange(8),indexing='ij')]; a=i*9+j; T=np.concatenate([np.stack([a,a+1,a+10],1),np.stack([a,a+10,a+9],1)]); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); o=P[T].mean(1)-[0,.35,0]
    if (f*o).sum()<0: T=T[:,::-1]
    ko(P,T,KUM,mat,aci=60,d=3)
    for x in(-1,1): q=O+nr*.004; Y=np.c_[np.full(m,x*en),q[:,1],q[:,0]]; P,T,_=boru(Y,.0062,6,yukari=(1,0,0),yassi=1.15); ko(P,T,GOL,mat,aci=80)
kemer([(D,.118),(D,.380),(D+.012,.386),(D+.012,.418),(D+.002,.430),(D,K1),(D-KI,KY),(-D+KI,KY),(-D,K1),(-D-.002,.430),(-D-.012,.418),(-D-.012,.386),(-D,.380),(-D,.118)],.064,None)
kemer([(W+.004,.432),(W,K1),(W-KU,KY),(-W+KU,KY),(-W,K1),(-W-.004,.432)],.060,yer((0,0,0),(0,0,-1),(0,1,0)))
# --- köşe koruyucular
for sx in(-1,1):
    for sz in(-1,1):
        mt=np.diag([sx,1.,sz,1]); o=.016
        ust=[(W+o,.436,D-.038),(W-.038,.436,D+o),(W+o,.548,D-.038),(W-.038,.548,D+o),(W-.110,.436,D+o),(W-.085,.552,D+o),(W+o,.436,D-.110),(W+o,.552,D-.085),(W-.070,.612,D-.030),(W-.030,.608,D-.075),(W-.115,.585,D-.012),(W-.010,.582,D-.118),(W-.10,.45,D-.10),(W-.10,.57,D-.10)]
        kabuk(ust,.004,KREM,mt); kabuk([(W+.007,.434,D-.045),(W-.045,.434,D+.007),(W-.122,.434,D+.007),(W-.098,.556,D+.007),(W+.007,.434,D-.122),(W+.007,.556,D-.098),(W-.127,.590,D-.017),(W-.014,.588,D-.130),(W-.080,.614,D-.036),(W-.036,.612,D-.085),(W-.1,.45,D-.1)],.002,GOL,mt)
        alt=[(W+o+.004,.040,D-.034),(W-.034,.040,D+o+.004),(W+o+.006,.075,D-.036),(W-.036,.075,D+o+.006),(W+o+.004,.150,D-.033),(W-.033,.150,D+o+.004),(W+.004,.178,D-.030),(W-.030,.178,D+.004),(W-.150,.036,D+o),(W-.140,.066,D+o),(W-.072,.158,D+o-.004),(W+o,.036,D-.150),(W+o,.066,D-.140),(W+o-.004,.158,D-.072),(W-.12,.04,D-.12)]
        kabuk(alt,.004,KREM,mt); kabuk([(W-.163,.052,D+.012),(W-.152,.076,D+.010),(W-.080,.172,D+.006),(W-.04,.186,D+.002),(W+.012,.052,D-.163),(W+.010,.076,D-.152),(W+.006,.172,D-.080),(W+.002,.186,D-.04),(W-.12,.06,D-.12)],.002,GOL,mt)
        kabuk([(W-.030,0,D-.030),(W-.150,0,D-.030),(W-.030,0,D-.150),(W-.150,0,D-.150),(W-.022,.045,D-.022),(W-.158,.045,D-.022),(W-.022,.045,D-.158),(W-.158,.045,D-.158),(W-.022,.022,D-.022)],.004,AYAK,mt)
# --- mandallar (önde), menteşeler (arkada)
def mandal(x,mt):
    g=mt@yer((x,0,0)); L=lambda K,h,p,z=0.,M=GOL:ko(*levha(K,h,p,False,z),M,g,aci=24)
    L([(-.050,.392),(.050,.392),(.060,.402),(.060,.446),(.046,.462),(-.046,.462),(-.060,.446),(-.060,.402)],.022,.005); L([(-.064,.372),(-.038,.372),(-.038,.336),(.038,.336),(.038,.372),(.064,.372),(.064,.262),(.054,.246),(.050,.232),(.036,.212),(-.036,.212),(-.050,.232),(-.054,.246),(-.064,.262)],.018,.005,0,GULK) if 0 else L([(-.064,.384),(.064,.384),(.064,.264),(.052,.246),(.050,.228),(.034,.208),(-.034,.208),(-.050,.228),(-.052,.246),(-.064,.264)],.018,.006)
    for i in(-1,1): kutu((i*.052-.012,.398,.012),(i*.052+.012,.436,.040),.006,GOL,g); kutu((i*.052-.011,.286,.012),(i*.052+.011,.376,.034),.005,GOL,g)
    P,T,_=boru([(-.050,.417,.028),(.050,.417,.028)],.013,12); ko(P,T,GOL,g,aci=50)
    kutu((-.032,.322,.016),(.032,.436,.046),.007,GOL,g); kabuk([(-.029,.318,.018),(.029,.318,.018),(-.029,.318,.034),(.029,.318,.034),(-.026,.250,.018),(.026,.250,.018),(-.026,.258,.044),(.026,.258,.044),(-.020,.236,.018),(.020,.236,.018)],.004,GOL,g)
    P,T,_=boru([(-.045,.318,.030),(.045,.318,.030)],.008,10); ko(P,T,GULK,g,aci=50)
for x in(-.285,.285): mandal(x,ON(D+.004)); g=ARKA(D+.004)@yer((x,0,0)); ko(*levha([(-.05,.33),(.05,.33),(.05,.47),(.04,.48),(-.04,.48),(-.05,.47)],.014,.005,False,0),GOL,g); P,T,_=boru([(-.052,.402,.016),(.052,.402,.016)],.012,10); ko(P,T,GOL,g,aci=50)
# --- yan tutamaklar ve altın kelebek çizgisi
for mt in(SAG(),SOL()):
    panel([(-.128,.222),(.128,.222),(.140,.236),(.140,.340),(.128,.354),(-.128,.354),(-.140,.340),(-.140,.236)],mt,al=False,kal=.006,ic=PEK)
    for i in(-1,1):
        kabuk([(i*.075,.338,.0),(i*.118,.338,.0),(i*.075,.338,.030),(i*.118,.338,.030),(i*.075,.300,.058),(i*.118,.300,.058),(i*.078,.236,.062),(i*.115,.236,.062),(i*.080,.236,.030),(i*.112,.236,.030),(i*.075,.300,.0),(i*.118,.300,.0)],.004,GOL,mt); P,T,_=boru([(i*.125,.316,.022),(i*.066,.316,.022)],.013,12); ko(P,T,GOL,mt,aci=50)
    P,T,_=boru(np.array([(x,.258,.046) for x in(-.092,-.07,0,.07,.092)]),[.016,.0205,.0215,.0205,.016],14); ko(P,T,dict(c=hx('c95a8e'),m=(.05,.46,0,0)),mt,aci=60,d=5)
    b=mt@yer((0,.150,.003),s=.052)
    for i in(-1,1):
        A=b@np.diag([i,1.,1,1])
        for K in KAN['uclu']: Q=kose(K,22); P,T,_=boru(np.c_[Q,np.zeros(len(Q))],.045,5,kapali=True,yukari=(0,0,1)); ko(P,T,GOL,A,aci=80)
        tel([(.03,.12,0),(.10,.46,0),(.26,.66,0)],.035,A); tel([(.95,-.42,0),(1.25,-.10,0),(1.65,-.12,0),(1.85,.14,0),(1.62,.30,0),(1.50,.12,0),(1.66,.04,0)],.045,A)
    tel([(0,-.4,0),(0,.2,0)],.06,b)
# --- fiyonk
def serit(Y,E,w,M,uc=0.,ic=None,bom=.0,kal=.006):
    """Y orta çizgi, E en yönü (nokta başına), w yarı en; uc: kırlangıç kuyruğu derinliği"""
    Y=np.asarray(Y,float); m=len(Y); t=nrm(np.gradient(Y,axis=0)); E=nrm(np.asarray(E,float)-t*((np.asarray(E,float)*t).sum(1)[:,None])); N=np.cross(E,t); X=np.linspace(-1,1,9); w=np.broadcast_to(w,(m,)); G=Y[:,None]+E[:,None]*(X[None,:,None]*w[:,None,None])+N[:,None]*(bom*(1-X**2))[None,:,None]
    if uc: k=np.linspace(0,1,m)**3; G+=t[:,None]*(k[:,None,None]*uc*(np.abs(X)-.45)[None,:,None])
    i,j=[a.ravel() for a in np.meshgrid(np.arange(m-1),np.arange(8),indexing='ij')]; a=i*9+j; T=np.concatenate([np.stack([a,a+1,a+10],1),np.stack([a,a+10,a+9],1)]); P=G.reshape(-1,3); nn=np.repeat(N,9,0); f=np.cross(P[T[0,1]]-P[T[0,0]],P[T[0,2]]-P[T[0,0]]); T=T if f@nn[T[0,0]]>0 else T[:,::-1]
    dis=(N*(Y-Y.mean(0))).sum()>0 if not uc else N[:,1].mean()>0; A,B=(M,ic or M) if dis else(ic or M,M); ko(P+nn*kal/2,T,A,aci=70,d=3); ko(P-nn*kal/2,T[:,::-1],B,aci=70,d=3)
    for q in(G[:,0],G[:,-1])+((G[-1],) if uc else ()): P,T,_=boru(q,.0042,6); ko(P,T,GOL,aci=80)
z=.03
for i in(-1,1):
    L=crom([(i*.045,.700,z),(i*.115,.768,z),(i*.195,.832,z),(i*.262,.836,z),(i*.292,.785,z),(i*.262,.735,z),(i*.190,.712,z),(i*.110,.700,z),(i*.045,.690,z)],40); u=np.linspace(0,1,40); w=.036+.064*np.sin(np.pi*np.clip(u*1.05,0,1))**.7; E=np.c_[i*.26*np.ones(40),-.24*np.ones(40),np.ones(40)]; serit(L,E,w,KURD,ic=KURI if i>0 else KURI,bom=.0)
    L=crom([(i*.040,.698,z+.02),(i*.095,.700,z+.085),(i*.155,.682,z+.155),(i*.205,.640,z+.215),(i*.238,.598,z+.262)],26); E=np.repeat([[1.,.10*i,-.55*i]],26,0); w=np.linspace(.036,.088,26); serit(L,E*[1,1,1],w,KURD,uc=.075,ic=KURI)
# --- taç (düğümün üstünde)
o=V(0,.676,z+.045); A=yer(o,s=1.22); n=40; f=np.arange(n)*TAU/n
P,T=donel([(.058,0),(.066,.004),(.068,.012),(.064,.018),(.062,.024),(.060,.026)],n); ko(P,T,GOL,A,aci=50)
def boy(f): d=np.abs((f/(TAU/8)+.5)%1-.5)*2; return .030+.034*(1-d)**1.3
yk=lambda f,v:np.stack([(.060+.014*v)*sin(f),.022+boy(f)*v,(.060+.014*v)*cos(f)],-1)
n=64; f=np.arange(n)*TAU/n; R=np.concatenate([yk(f,v) for v in(0,.5,1)]); q=np.arange(n); w=(q+1)%n; T=np.concatenate([np.concatenate([np.stack([a+q,a+w,a+n+w],1),np.stack([a+q,a+n+w,a+n+q],1)]) for a in(0,n)]); R2=R*[.93,1,.93]; ko(R,T,GOL,A,aci=60); ko(R2,T[:,::-1],GULK,A,aci=60); P,T,_=boru(yk(f,1.)*[.965,1,.965],.0036,6,kapali=True); ko(P,T,GOL,A,aci=80)
for i in range(8): p=yk(np.array([i*TAU/8]),1.)[0]; P,T=kure(p+[0,.010,0],.0105 if i else .001,12,8); ko(P,T,GOL,A,aci=80)
B=A@yer((0,.066,.071),(1,0,0),(0,1,.18)); K=esit(np.array([(0,-.040),(.017,-.018),(.022,.004),(.014,.026),(0,.046),(-.014,.026),(-.022,.004),(-.017,-.018),(0,-.040)]),20,True); P,T,_=boru(np.c_[K,np.zeros(20)],.0048,6,kapali=True,yukari=(0,0,1)); ko(P,T,GOL,B,aci=80); tasEkle(s,icer(K if alan2(K)>0 else K[::-1],.001),.012,hx('ff8fd8'),hx('ee2fa4'),hx('9a0c62'),mat=B,seed=4,ara=2); P,T=kure((0,.060,0),.013,12,8); ko(P,T,GOL,B,aci=80)
for i in(-1,1): f1=i*.62; B=A@yer((.068*sin(f1),.038,.068*cos(f1)),(cos(f1),0,-sin(f1)),(0,1,.1)); K=np.array([(0,-.014),(.009,0),(0,.014),(-.009,0)]); P,T,_=boru(np.c_[K,np.zeros(4)],.0028,6,kapali=True,yukari=(0,0,1)); ko(P,T,GOL,B,aci=80); tasEkle(s,K,.006,hx('ff8fd8'),hx('ee2fa4'),hx('9a0c62'),mat=B,seed=7,ara=1)
kutu((-.042,.655,z-.035),(.042,.700,z+.055),.012,KURD)
# --- kristal kelebek: görselden
KU_=(310,530,670,820); a=np.asarray(Image.open(sys.argv[2]+'/sandik.png').convert('RGB')).astype(float); im=Image.new('L',(a.shape[1],a.shape[0])); dr=ImageDraw.Draw(im)
KON=[[(324,547),(350,546),(385,557),(420,577),(450,605),(472,640),(480,665),(478,690),(465,697),(430,696),(400,693),(370,685),(352,660),(342,625),(331,582)],[(396,692),(470,697),(480,705),(470,735),(440,770),(410,790),(385,798),(371,795),(371,778),(379,758),(376,735),(382,710)],[(500,652),(520,620),(545,595),(575,579),(610,571),(645,570),(658,577),(657,595),(645,625),(630,655),(610,680),(585,695),(550,697),(512,693),(498,680)],[(505,698),(545,698),(585,697),(600,715),(612,740),(611,765),(610,790),(611,804),(600,808),(570,798),(540,780),(518,755),(503,725)],[(490,613),(500,622),(502,636),(499,648),(512,685),(502,730),(500,762),(495,775),(488,778),(482,765),(480,730),(470,690),(482,650),(479,632),(481,618)]]
for K in KON: dr.polygon([tuple(p) for p in crom(K,90,True)],fill=1)
m=np.asarray(im)>0; r,g_,b=a[...,0],a[...,1],a[...,2]; bl=lambda q,s_=1.2:nd.gaussian_filter(q.astype(float),s_); lw,d=yerelyari(m); ig=nd.distance_transform_edt(m)
pem=bl(((r-g_)>75)&((b-g_)>45)&(ig>9)); alt=1-pem; isik=bl(a.mean(2),1.); fas=np.clip((isik-bl(a.mean(2),9))/50,-1,1); u=np.clip(d/7,0,1); H=11*np.sqrt(1-(1-u)**2)*(1+.35*alt)+pem*(3.5*np.clip(ig/30,0,1)+fas*2.2); im2=Image.new('L',im.size); ImageDraw.Draw(im2).polygon([tuple(p) for p in crom(KON[4],90,True)],fill=1); H+=bl(np.asarray(im2),2)*7*m
Kp,Kt,yz=kabart(m,H*m,2.4,None,.25); al=lambda q:nd.map_coordinates(q,[Kp[:,1],Kp[:,0]],order=1); E=al(pem)[:,None]; uv=np.c_[(Kp[:,0]-KU_[0])/(KU_[2]-KU_[0]),(Kp[:,1]-KU_[1])/(KU_[3]-KU_[1])]; i0=len(s.P); s.ekle(np.c_[(Kp[:,0]-490)*.00104,.392-(Kp[:,1]-690)*.00104,D+.026+Kp[:,2]*.0011],Kt,E*P_AC+(1-E)*GUL['c'],E*V(0,.09,.10,.85)+(1-E)*V(1,.24,0,0),aci=60,ters=True); s.dokula2(lambda P:uv,i0)
kutu((-.05,.36,D),(.05,.42,D+.024),.004,GOL)
if __name__=='__main__':
    from pisir import pisir; import tempfile; g=tempfile.mkdtemp()+'/k.webp'
    doku(sys.argv[2]+'/sandik.png',KU_,760,g,fon=lambda q:nd.binary_dilation(m[KU_[1]:KU_[3],KU_[0]:KU_[2]]),kalite=96)
    yaz(s,sys.argv[1]+'/sandik_kelebek.bin',diz=pisir(s,sys.argv[1]+'/sandik_kelebek.webp',hedef=.45,resim=g),L=((.36,.01),(.12,.04),(.035,.12)),uv=True,bilgi=dict(doku=1))

from bina import *
def torba(ad,x,z,yaw,boy,sira=4,q=rnd):
    Y=Yer(x,z,yaw,0); n=int(boy/.52); h=.17
    for j in range(sira):
        for i in range(n-(j%2)):
            X=-boy/2+.26+i*.52+(j%2)*.26; V=[];UV=[];F=[]; hx,hy,hz=.285,h/2+.012,.19; N=8; a=q.uniform(-.09,.09); g=.75+.3*q.random()
            for k,(sx,s) in enumerate(((-1,.55),(-.72,.95),(.72,.95),(1,.55))):
                for m in range(N): t=2*math.pi*m/N; yy=hy*s*math.copysign(abs(math.sin(t))**.75,math.sin(t)); zz=hz*s*math.copysign(abs(math.cos(t))**.75,math.cos(t)); xx=sx*hx; V.append(Y.p((X+xx*math.cos(a)+zz*math.sin(a),h/2+j*h+yy,-xx*math.sin(a)+zz*math.cos(a)))); UV.append((xx*2,m/N*2))
            for k in range(3): F+=[(k*N+m,k*N+(m+1)%N,(k+1)*N+(m+1)%N,(k+1)*N+m) for m in range(N)]
            F+=[tuple(range(N))[::-1],tuple(range(3*N,4*N))]; W.a(ad).ekle(V,UV,F,'Cuval',(g*.86,g*.80,g*.66))
    W.k(Y.p((0,sira*h/2,0)),(boy/2,sira*h/2,.2),yaw)
def bariyer(ad,x,z,yaw,L=2.4,yik=0):
    Y=Yer(x,z,yaw,0); pr=[(-.32,0),(.32,0),(.32,.10),(.15,.34),(.09,.92),(-.09,.92),(-.15,.34),(-.32,.10)]; V=[];UV=[];F=[]; e=math.radians(yik)
    for s in(-L/2,L/2):
        for a,b in pr: a2,b2=a*math.cos(e)-b*math.sin(e),a*math.sin(e)+b*math.cos(e); V.append(Y.p((s,b2+(.3 if yik else 0),a2))); UV.append((s/2,(a+b)/2))
    n=len(pr); F=[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)]+[tuple(range(n))[::-1],tuple(range(n,2*n))]; W.a(ad).ekle(V,UV,F,'Beton',(.86,.85,.82)); W.k(Y.p((0,.46,0)),(L/2,.46,.18 if not yik else .4),yaw)
def tduvar(ad,x,z,yaw,H=3.4):
    Y=Yer(x,z,yaw,0); g=.72+.2*rnd.random(); kutu(ad,Y,(0,H/2+.2,0),(.98,H/2-.2,.12),'Beton',(g,g,g*.97)); kutu(ad,Y,(0,.2,0),(.98,.2,.55),'Beton',(g*.9,g*.9,g*.87))
def tekerlek(ad,Y,c,r,g,renk,egim=(90,0)): silindir(ad,Y,c,r,g,'Pas',renk,12,kol=False,egim=egim)
def araba(ad,x,z,yaw,tip=0,q=rnd,y=0):
    """yanmis arac iskeleti: kasa levhalari, bos camlar, coken jantlar"""
    Y=Yer(x,z,yaw,y); L=4.3 if tip==0 else 5.2; H=1.42 if tip==0 else 2.0; g=.82; r=lambda k=1.:tuple(c*k*(.85+.3*q.random()) for c in((.40,.29,.24) if q.random()<.7 else (.25,.23,.22)))
    a=L/2
    if tip==0: pr=[(-a,.32),(-a,.78),(-a+.75,.90),(-a+1.15,H),(a-1.75,H),(a-1.05,.92),(a-.05,.78),(a,.32)]; cam=[Polygon([(-a+.95,.92),(-a+1.22,H-.09),(-.15,H-.09),(-.15,.92)]),Polygon([(-.05,.92),(-.05,H-.09),(a-1.80,H-.09),(a-1.28,.92)])]; T=(-a+.82,a-.85)
    else: pr=[(-a,.42),(-a,H),(a-1.5,H),(a-.95,1.15),(a-.05,1.0),(a,.42)]; cam=[Polygon([(a-2.6,1.12),(a-2.6,H-.12),(a-1.6,H-.12),(a-1.15,1.12)]),sbox(-a+.5,1.15,-a+2.2,H-.15)]; T=(-a+.95,a-1.0)
    P=Polygon(pr)
    for c in cam: P=P.difference(c)
    for t in T: P=P.difference(Point(t,.33).buffer(.41,12))
    for s in(-1,1): levha(ad,Y,(0,0,s*g),(1,0,0),(0,1,0),(0,0,s),.05,P,'Pas','Pas','Pas',r(),kol=False,izgara=3)
    n=len(pr)
    for i in range(1,n-1):
        (x0,y0),(x1,y1)=pr[i],pr[i+1]; 
        if tip==0 and i in(2,4) or tip==1 and i==2: # on/arka cam boslugu: yalniz direkler
            continue
        V=[Y.p((x0,y0,-g)),Y.p((x1,y1,-g)),Y.p((x1,y1,g)),Y.p((x0,y0,g))]; W.a(ad).ekle(V+V,[(0,0),(1,0),(1,1),(0,1)]*2,[(0,1,2,3),(7,6,5,4)],'Pas',r())
    V=[Y.p((pr[0][0],pr[0][1],-g)),Y.p((pr[1][0],pr[1][1],-g)),Y.p((pr[1][0],pr[1][1],g)),Y.p((pr[0][0],pr[0][1],g))]; W.a(ad).ekle(V+V,[(0,0),(1,0),(1,1),(0,1)]*2,[(0,1,2,3),(7,6,5,4)],'Pas',r())
    kutu(ad,Y,(0,.36,0),(a-.1,.05,g-.02),'Pas',(.2,.17,.15),kol=False)
    for s in(-1,1): kutu(ad,Y,(.1 if tip==0 else a-2.2,.62,s*.4),(.25,.22,.25),'Pas',(.22,.19,.17),kol=False); kutu(ad,Y,(-.2 if tip==0 else a-2.5,.95,s*.4),(.05,.33,.24),'Pas',(.22,.19,.17),kol=False,egim=(0,12))
    kutu(ad,Y,(a-.65,.66,0),(.42,.18,.5),'Pas',(.18,.16,.15),kol=False)
    for t in T:
        for s in(-1,1): silindir(ad,Y,(t,.30-.05*q.random(),s*g-(.12 if s>0 else -.10)+(-.02)),.29,.18,'Pas',(.16,.14,.13),11,kol=False,egim=(90+q.uniform(-7,7),0))
    if tip==0: W.k(Y.p((0,.46,0)),(a,.46,g+.03),yaw); W.k(Y.p((-.3,1.15,0)),(1.15,.26,g),yaw)
    else: W.k(Y.p((-.6,H/2,0)),(a-.7,H/2,g+.03),yaw); W.k(Y.p((a-.7,.5,0)),(.7,.5,g),yaw)
def lamba(ad,x,z,yaw,egik=0):
    Y=Yer(x,z,yaw,0); silindir(ad,Y,(0,0,0),.10,7.0,'Pas',(.55,.52,.5),8,egim=(0,egik),r2=.06,kol=False); W.k((x,1.2,z),(.13,1.2,.13)); e=math.radians(egik); t=(-7*math.sin(e),7*math.cos(e)); kutu(ad,Y,(t[0]+.75,t[1],0),(.8,.04,.04),'Pas',(.55,.52,.5),kol=False,egim=(0,egik+6)); kutu(ad,Y,(t[0]+1.6,t[1]+.02,0),(.3,.06,.13),'Oluklu',(.5,.5,.5),kol=False,egim=(0,egik+6))
def direk(ad,x,z,yaw,e=0): Y=Yer(x,z,yaw,0); silindir(ad,Y,(0,0,0),.15,8.6,'Ahsap',(.6,.5,.42),8,egim=(e,0),r2=.11,kol=False); W.k((x,1.3,z),(.16,1.3,.16)); kutu(ad,Y,(0,8.0*math.cos(math.radians(e)),8.0*math.sin(math.radians(e))),(1.05,.07,.07),'Ahsap',(.55,.45,.4),kol=False); return [Y.p((s*.95,8.12*math.cos(math.radians(e)),8*math.sin(math.radians(e)))) for s in(-1,1)]
def tel(ad,a,b,sark=.9,kop=False):
    N=8; pts=[tuple(a[i]+(b[i]-a[i])*t+(-sark*4*t*(1-t) if i==1 else 0) for i in range(3)) for t in [k/N for k in range(N+1)]]
    if kop: pts=pts[:3]+[(pts[3][0],pts[3][1]-2.2,pts[3][2]),(pts[3][0]+.2,.05,pts[3][2]+.3)]
    for p,s in zip(pts[:-1],pts[1:]): demir(ad,p,[s[i]-p[i] for i in range(3)],math.dist(p,s),.013,(.10,.095,.09))
def varil(ad,x,z,renk,yat=False):
    Y=Yer(x,z,rnd.random()*360,0)
    if yat: silindir(ad,Y,(0,.29,-.44),.29,.88,'Pas',renk,12,kol=False,egim=(90,0)); W.k((x,.29,z),(.3,.29,.4),math.degrees(Y.yaw))
    else: silindir(ad,Y,(0,0,0),.29,.88,'Pas',renk,12); [silindir(ad,Y,(0,h,0),.305,.035,'Pas',tuple(c*.8 for c in renk),12,kol=False,ust=False) for h in(.28,.58)]

from cevre import *
import json, pickle
q=random.Random(77); S=120
YOL=[('d',0,12),('d',-62,7),('d',66,7),('y',-22,10),('y',54,9)] # d: kuzey-guney (x sabit), y: dogu-bati (z sabit)
dolu=[]; bol=lambda:''
def bolge(x,z): return f'c{int((x+S)//60)}{int((z+S)//60)}'
def dik(x,z,G,D,yaw,pay=0): return affinity.translate(affinity.rotate(sbox(-G/2-pay,-D/2-pay,G/2+pay,D/2+pay),-yaw,origin=(0,0)),x,z)
def bos(g): return not any(g.intersects(d) for d in dolu)
yolp=unary_union([sbox(c-w/2,-S,c+w/2,S) if t=='d' else sbox(-S,c-w/2,S,c+w/2) for t,c,w in YOL])
kalp=yolp.buffer(2.2,join_style=2).difference(yolp).intersection(sbox(-S+1,-S+1,S-1,S-1))
# --- binalar: (x,z,yaw,G,D,kat,hasar,ton,dukkan)
B=[]
def sira(x0,x1,z,yon,plan):
    """z kenarinda, on cephesi yola bakan sira; yon: 'g','k','d','b' (cephe yonu)"""
    t=x0
    for (tip,ha) in plan:
        G,D,k,dk={'ev':(9.6,9.4,2,0),'evk':(10.4,9.0,1,0),'apt':(17.5,11,4,0),'apt3':(15,10.6,3,0),'duk':(13.6,10,2,1),'duk1':(12.4,9.6,1,1),'blok':(22,11.4,3,1),'kule':(14,11,5,0)}[tip]
        if t+G>x1: break
        m=t+G/2; t+=G+q.uniform(2.6,4.6)
        p=dict(g=(m,z+D/2,0),k=(m,z-D/2,180),b=(z+D/2,m,90),d=(z-D/2,m,270))[yon]
        ha2=ha if q.random()<.42 or ha==0 else min(3,ha+1)
        B.append((p[0],p[1],p[2],G,D,k,ha2,q.randrange(9),bool(dk)))
kay=2.6 # kaldirim payi
# bati seridi x -112..-65.5 ; orta-bati -58.5..-6 ; orta-dogu 6..62.5 ; dogu 69.5..112  | guney -112..-27, orta -17..49.5, kuzey 58.5..112
sira(-110,-28,6+kay,'b',[('duk',1),('ev',2),('apt3',1),('blok',2),('ev',0)]); sira(-104,-28,-6-kay,'d',[('ev',0),('duk',2),('apt',1),('ev',1),('apt3',2)])
sira(-15,48,6+kay,'b',[('duk1',1),('apt',2),('ev',1),('duk',1)]); sira(-14,48,-6-kay,'d',[('blok',1),('kule',2),('duk1',2)])
sira(60,112,6+kay,'b',[('blok',2),('apt3',0),('ev',1)]); sira(61,112,-6-kay,'d',[('apt',1),('duk',2),('ev',2)])
sira(-108,-28,62.5-kay,'d',[('ev',1),('evk',0),('apt3',2),('ev',0),('duk1',1)]); sira(-14,48,62.5-kay,'d',[('ev',2),('ev',0),('blok',1)]); sira(62,112,62.5-kay,'d',[('duk',1),('ev',2),('evk',1)])
sira(-108,-28,-58.5+kay,'b',[('ev',2),('apt3',1),('evk',2),('ev',1)]); sira(-14,48,-58.5+kay,'b',[('apt3',2),('ev',1),('duk',0)]); sira(62,112,-58.5+kay,'b',[('ev',0),('apt3',1)])
sira(-106,-28,69.5+kay,'b',[('apt',2),('ev',1),('duk',0),('ev',2)]); sira(-14,48,69.5+kay,'b',[('ev',1),('evk',2),('apt3',1)]); sira(62,112,69.5+kay,'b',[('ev',2),('blok',1)])
sira(-106,-60,-65.5-kay,'d',[('ev',0),('blok',2)]); sira(-14,48,-65.5-kay,'d',[('apt',1),('ev',2),('ev',1)]); sira(62,112,-65.5-kay,'d',[('duk',2),('apt3',1)])
HN=[(-88,-44,90,24,15),(98,-60,270,26,15),(100,14,270,22,14)]
for x,z,yw,G,D in HN: dolu.append(dik(x,z,G,D,yw,1.2))
Bs=[]
for b in B:
    g=dik(b[0],b[1],b[3],b[4],b[2],.6)
    if bos(g) and not g.buffer(-.7).intersects(yolp) and g.within(sbox(-S+3,-S+3,S-3,S-3)): dolu.append(g); Bs.append(b)
print('bina',len(Bs),'+',len(HN))
binay=[]
for i,(x,z,yw,G,D,k,ha,tn,dk) in enumerate(Bs):
    yk=[q.randrange(k)] if ha and q.random()<.45 else []
    bina(f'bina{i:02d}',x,z,yw,G,D,k,ha,tn,random.Random(900+i),cati=(k<=3 or i%2==0),dukkan=dk,yanik=yk); binay.append((f'bina{i:02d}',x,z,yw,G,D,k*KH))
for i,(x,z,yw,G,D) in enumerate(HN): hangar(f'hangar{i}',x,z,yw,G,D,random.Random(70+i)); binay.append((f'hangar{i}',x,z,yw,G,D,5.8))
KL=[]
for _ in range(400):
    if len(KL)>=20: break
    x,z,yw=q.uniform(-S+12,S-12),q.uniform(-S+12,S-12),q.choice([0,90,180,270]); G,D=q.uniform(7,11),q.uniform(6,9); g=dik(x,z,G,D,yw,2.2)
    if bos(g) and not g.intersects(yolp.buffer(2)): dolu.append(g); KL.append((x,z,yw,G,D))
print('kalinti',len(KL))
for i,k in enumerate(KL): kalinti(f'kalinti{i%5}',*k,random.Random(40+i),i); binay.append((f'kalinti{i%5}',k[0],k[1],k[2],k[3],k[4],1.5))
# 'cevre' agi buraya kadar bina onu molozlari
kap=lambda x,z,r: not Point(x,z).buffer(r).intersects(D_bina)
D_bina=unary_union([dik(b[1],b[2],b[4],b[5],b[3],0) for b in binay])
# --- zemin
A=W.a('zemin'); n=120; st=2*(S+30)/n; Z=[(-S-30+st*i,-S-30+st*j) for j in range(n+1) for i in range(n+1)]
isn=[(q.uniform(-S,S),q.uniform(-S,S),q.uniform(1.8,5.5)) for _ in range(190)]
def zton(x,z,t=(.74,.70,.64)):
    k=.50+.62*gur(x,z,0,9)*(.6+.4*gur(x,z,5,2.5))
    for a,b,r in isn:
        d=math.hypot(x-a,z-b)
        if d<r: k*=.35+.65*(d/r)**2
    return tuple(min(1,c*k) for c in t)
A.ekle([(x,0,z) for x,z in Z],[(x/3.6,z/3.6) for x,z in Z],[(j*(n+1)+i,(j+1)*(n+1)+i,(j+1)*(n+1)+i+1,j*(n+1)+i+1) for j in range(n) for i in range(n)],'Moloz2',[zton(*p) for p in Z])
def serit(P,y,mat,ds,ton,iz=2.5):
    for g in oy(P):
        x0,z0,x1,z1=g.bounds
        for i in range(max(1,round((x1-x0)/iz))):
            for j in range(max(1,round((z1-z0)/iz))):
                a,b=(x1-x0)/max(1,round((x1-x0)/iz)),(z1-z0)/max(1,round((z1-z0)/iz)); c=sbox(x0+a*i,z0+b*j,x0+a*(i+1),z0+b*(j+1)).intersection(g)
                for h in oy(c): V=list(h.exterior.coords)[:-1]; V=V if not h.exterior.is_ccw else V[::-1]; A.ekle([(p[0],y,p[1]) for p in V],[(p[0]/ds,p[1]/ds) for p in V],[tuple(range(len(V)))],mat,[ton(*p) for p in V])
serit(yolp.intersection(sbox(-S-28,-S-28,S+28,S+28)),.02,'Asfalt2',5,lambda x,z:zton(x,z,(.52,.51,.50)),2.0)
for _ in range(46): # asfaltta kazinmis, yanik yamalar
    t,c,w=q.choice(YOL); u=q.uniform(-S,S); x,z=(c+q.uniform(-w/3,w/3),u) if t=='d' else (u,c+q.uniform(-w/3,w/3)); r=q.uniform(.8,2.4); P=Polygon([(x+r*(.7+.5*q.random())*math.cos(a*.524),z+r*(.7+.5*q.random())*math.sin(a*.524)) for a in range(12)]).buffer(0).intersection(yolp)
    for g in oy(P): V=list(g.exterior.coords)[:-1]; V=V if not g.exterior.is_ccw else V[::-1]; A.ekle([(p[0],.032,p[1]) for p in V],[(p[0]/3,p[1]/3) for p in V],[tuple(range(len(V)))],q.choice(['Toprak','Asfalt','Moloz2']),(.55,.53,.5))
for _ in range(130):
    x,z,r=q.uniform(-S,S),q.uniform(-S,S),q.uniform(2,6.5)
    P=Polygon([(x+r*(.6+.6*q.random())*math.cos(a*.314),z+r*(.6+.6*q.random())*math.sin(a*.314)) for a in range(20)]).buffer(0).difference(yolp.buffer(2.3)).difference(D_bina)
    m=q.choice(['Moloz','Toprak','Toprak','BetonZemin','Moloz']); serit(P,.006+.0008*(_%12),m,DOSE[m],(lambda x,z:zton(x,z,(.62,.58,.54))) if m!='Kum' else (lambda x,z:zton(x,z,(.62,.58,.56))),2.5)
# yol cizgileri
for u in np.arange(-S,S,6):
    if abs(u+22)>7 and abs(u-54)>7 and q.random()<.75: V=[(-.09,.034,u),(-.09,.034,u+2.6),(.09,.034,u+2.6),(.09,.034,u)]; A.ekle(V,[(0,0),(0,.5),(.05,.5),(.05,0)],[(0,1,2,3)],'Beton',(.95,.95,.9))
# kaldirim
kl=kalp.difference(yolp)
serit(kl.difference(unary_union([Point(q.uniform(-S,S),q.uniform(-S,S)).buffer(q.uniform(.6,1.6),4) for _ in range(160)])),.13,'Kaldirim',2,lambda x,z:zton(x,z,(.86,.83,.79)),2.2)
for t,c,w in YOL:
    for s in(-1,1):
        L=[]; u=-S+1
        while u<S-1:
            o=(c+s*(w/2+.09),u+1.4) if t=='d' else (u+1.4,c+s*(w/2+.09))
            if not Point(*o).buffer(1.5).intersects(unary_union([sbox(c2-w2/2-.3,-S,c2+w2/2+.3,S) if t2=='d' else sbox(-S,c2-w2/2-.3,S,c2+w2/2+.3) for t2,c2,w2 in YOL if (t2,c2)!=(t,c)])) and q.random()<.93: g=.6+.25*q.random(); kutu(bolge(*o),Yer(*o,0 if t=='d' else 90),(0,.07,0),(.09,.075,1.38),'Beton',(g,g,g*.97),kol=False)
            u+=2.8
for g in oy(kl): 
    pass
KP=[(c+s*(w/2+1.1),) for t,c,w in YOL for s in(-1,1)]
for t,c,w in YOL: # kaldirim yuksekligi (carpisma): parca parca
    for s in(-1,1):
        kes=sorted([(c2-w2/2-.0,c2+w2/2+.0) for t2,c2,w2 in YOL if t2!=t]); u=-S
        for a,b in kes+[(S,S)]:
            if a>u: m=(u+a)/2; ctr=(c+s*(w/2+1.1),m) if t=='d' else (m,c+s*(w/2+1.1)); W.kutu.append((ctr[0],.065,ctr[1],1.1 if t=='d' else (a-u)/2,.065,(a-u)/2 if t=='d' else 1.1,0,1))
            u=b
# --- sokak nesneleri
def koy(r,x,z):
    p=Point(x,z).buffer(r)
    if p.intersects(D_bina.buffer(.3)) or any(p.intersects(e) for e in ek): return False
    ek.append(p); return True
ek=[Point(0,-108).buffer(9),Point(0,-96).buffer(5)]
kol=[(-1.8,-70,18,0),(3.2,-46,-160,0),(-3.4,-8,95,1),(2.6,14,10,0),(-2.2,33,200,0),(3.4,70,-20,1),(-2.8,88,160,0),(1.5,101,80,0),(-30,-24,85,0),(-46,-19.5,100,1),(28,-20,-95,0),(48,-24,70,0),(-24,52,95,0),(34,56,-80,1),(-90,52.5,100,0),(94,-20,95,0),(-61,-60,5,0),(-63,20,190,0),(65,-70,12,0),(67,28,170,1),(-62,84,8,0),(66,92,185,0),(-30,-66,40,0),(36,-52,120,0),(-34,14,15,0),(38,20,60,1),(-32,84,75,0),(40,86,-20,0),(-90,10,20,0),(-92,88,120,1),(92,86,30,0)]
for i,(x,z,yw,t) in enumerate(kol):
    if koy(2.4,x,z): araba(bolge(x,z),x,z,yw,t,random.Random(300+i)); W.nokta['ates'].append([x,.9,z]) if i%5==0 else None
mev=[(0,-58,0),(-4.5,-33,20),(4.4,-12,170),(0,24,180),(-3.6,44,0),(3.8,62,0),(-20,-22,90),(20,-22,270),(-40,54,90),(44,54,270),(-62,-34,0),(66,-34,0),(-62,40,180),(66,42,180),(0,82,0),(-62,64,0),(66,66,0),(-84,-22,90),(88,-22,270)]
for x,z,yw in mev:
    if koy(1.8,x,z): torba(bolge(x,z),x,z,yw,3.4,5); 
    if q.random()<.6: a=math.radians(yw); torba(bolge(x,z),x+1.95*math.cos(a)-.7*math.sin(a),z-1.95*math.sin(a)-.7*math.cos(a),yw+90,1.6,5)
for _ in range(70):
    t,c,w=q.choice(YOL); u=q.uniform(-S+6,S-6); s=q.choice([-1,1]); x,z=(c+s*w*q.uniform(.1,.42),u) if t=='d' else (u,c+s*w*q.uniform(.1,.42))
    if koy(1.35,x,z): bariyer(bolge(x,z),x,z,q.choice([0,90])+q.uniform(-14,14),yik=0 if q.random()<.75 else q.choice([-80,80]))
for t,c,w in YOL: # lambalar ve direkler
    onc=None; j=0
    for u in np.arange(-S+8,S-4,22):
        x,z=(c+w/2+1.6,u) if t=='d' else (u,c+w/2+1.6)
        if not any(abs(u-c2)<w2/2+3 for t2,c2,w2 in YOL if t2!=t) and koy(.4,x,z): lamba(bolge(x,z),x,z,180 if t=='d' else 90,q.choice([0,0,0,14,-22]))
        x,z=(c-w/2-1.7,u+9) if t=='d' else (u+9,c-w/2-1.7)
        if not any(abs(u+9-c2)<w2/2+3 for t2,c2,w2 in YOL if t2!=t) and koy(.4,x,z) and abs(u+9)<S-3:
            uc=direk(bolge(x,z),x,z,0 if t=='d' else 90,q.choice([0,0,3,-4]))
            if onc and math.dist(onc[0],uc[0])<48: [tel(bolge(x,z),a,b,q.uniform(.8,1.7),q.random()<.3) for a,b in zip(onc,uc)]
            onc=uc
for _ in range(150): # avlulara moloz, varil, konteyner, sandik
    x,z=q.uniform(-S+8,S-8),q.uniform(-S+8,S-8)
    if Point(x,z).buffer(3).intersects(yolp): continue
    s=q.random(); b=bolge(x,z)
    if s<.34:
        R=q.uniform(1.8,4.2)
        if koy(R*.9,x,z): yigin(b,x,z,R,R*q.uniform(.24,.42),n=None)
    elif s<.52 and koy(3.6,x,z): konteyner(b,Yer(x,z,0),(0,0,0),q.choice([0,90,20,-35]),q.choice([(.55,.30,.24),(.30,.38,.45),(.42,.42,.36)]))
    elif s<.75 and koy(1.2,x,z):
        for i in range(q.randint(2,4)): varil(b,x+i*.62-.6,z+q.uniform(-.3,.3),q.choice([(.62,.28,.2),(.3,.36,.42),(.45,.4,.34)]),q.random()<.3)
    elif koy(1.3,x,z): [sandik(b,Yer(x,z,q.random()*90),(i*.95-.5,0 if i<2 else .9,0),.44,q.uniform(-10,10),(.95,.86,.72)) for i in range(q.randint(1,3))]
# yikik bahce duvarlari
for _ in range(34):
    x,z=q.uniform(-S+10,S-10),q.uniform(-S+10,S-10); yw=q.choice([0,90]); L=q.uniform(4,9); g=dik(x,z,L,.4,yw,.5)
    if g.intersects(D_bina.buffer(1.4)) or g.intersects(yolp.buffer(2)) or any(g.intersects(e) for e in ek): continue
    ek.append(g); Y=Yer(x,z,yw); levha(bolge(x,z),Y,(0,0,0),(1,0,0),(0,1,0),(0,0,-1),.22,sbox(-L/2,0,L/2,2.1),q.choice(['Siva1','Tugla','Siva2']),q.choice(['Siva1','Tugla']),'Kesit',(.85,.82,.78),kesik=[((q.uniform(-L/2,L/2),2.2,0),q.uniform(1.0,2.1),q.random()),((q.uniform(-L/2,L/2),1.8,0),q.uniform(.5,1.2),q.random())])
# dokuntu taslar
kenar=D_bina.buffer(1.8).difference(D_bina.buffer(.1))
for _ in range(4600):
    if q.random()<.6: b=q.choice(binay); a=math.radians(b[3]); G,D=b[4]/2+q.uniform(.2,2.4),b[5]/2+q.uniform(.2,2.4); X,Zz=(q.uniform(-G,G),q.choice([-1,1])*D) if q.random()<.5 else (q.choice([-1,1])*G,q.uniform(-D,D)); x,z=b[1]+X*math.cos(a)+Zz*math.sin(a),b[2]-X*math.sin(a)+Zz*math.cos(a)
    else: x,z=q.uniform(-S,S),q.uniform(-S,S)
    if abs(x)>S or abs(z)>S or D_bina.contains(Point(x,z)): continue
    g=.5+.4*q.random(); tas(bolge(x,z),(x,.02 if not kalp.contains(Point(x,z)) else .13,z),.06+.22*q.random()**2,q.choice(['Beton','Kesit','Siva1','Moloz2']),(g,g*.97,g*.92),q)
# sinir: T duvar ve dis harabeler
for s in(-1,1):
    for u in np.arange(-S+1,S,2.02):
        tduvar(f'sinir{(s+1)//2}0',s*S,u,90); tduvar(f'sinir{(s+1)//2}1',u,s*S,0)
    W.kutu.append((s*(S+.0),4,0,.4,4,S+1,0,2)); W.kutu.append((0,4,s*(S+.0),S+1,4,.4,0,2))
def uzak(i,x,z,yaw,G,H,D=9):
    Y=Yer(x,z,yaw); m,r=TON[i%len(TON)]; Q=random.Random(i); r=tuple(c*.82 for c in r); ks=[((Q.choice([-1,1])*G/2,H-Q.uniform(0,2),-D/2),Q.uniform(3.5,6.5),Q.random()),((Q.uniform(-G/3,G/3),H,-D/2),Q.uniform(2,4.5),Q.random()),((Q.uniform(-G/2,G/2),Q.uniform(3,H-3),-D/2),Q.uniform(1,2.2),Q.random())]; P=sbox(-G/2,0,G/2,H); PY=sbox(-D/2,0,D/2,H)
    for k in range(int(H//KH)):
        for w in np.arange(-G/2+1.8,G/2-1,3.1): P=P.difference(sbox(w-.65,k*KH+1,w+.65,k*KH+2.4))
    isl=[lambda p,y,n:(1-.5*math.exp(-max(0,min(math.dist(p,c)-R for c,R,_ in ks))/1.6))*(.75+.25*math.sin(p[0]*1.7+p[1]))]
    levha(f'uzak{i%4}',Y,(0,0,-D/2),(1,0,0),(0,1,0),(0,0,-1),.3,P,m,'Beton','Kesit',r,kesik=ks,isler=isl,kol=False,izgara=4,yuz_renk2=(.25,.24,.23))
    for s in(-1,1): levha(f'uzak{i%4}',Y,(s*G/2,0,0),(0,0,1),(0,1,0),(s,0,0),.3,PY,m,'Beton','Kesit',r,kesik=ks,isler=isl,kol=False,izgara=5,yuz_renk2=(.25,.24,.23))
    for k in range(1,int(H//KH)+1): levha(f'uzak{i%4}',Y,(0,k*KH,0),(1,0,0),(0,0,1),(0,1,0),.25,sbox(-G/2,-D/2,G/2,D/2),'Beton','Beton','Kesit',(.5,.49,.47),kesik=ks,kol=False,izgara=7)
i=0
for s in(-1,1):
    for u in np.arange(-S+6,S,23): uzak(i,s*(S+q.uniform(9,16)),u+q.uniform(-3,3),90 if s>0 else 270,q.uniform(14,20),KH*q.randint(3,7)); i+=1; uzak(i,u+q.uniform(-3,3),s*(S+q.uniform(9,16)),0 if s>0 else 180,q.uniform(14,20),KH*q.randint(3,7)); i+=1
nt=sum(sum(len(f)-2 for f in a.f) for a in W.ag.values()); print('ucgen',nt,'ag',len(W.ag),'kutu',len(W.kutu),'rampa',len(W.rampa),'yigin',len(W.yigin),'oda',len(W.oda))
print({k:sum(len(f)-2 for f in a.f) for k,a in W.ag.items()})
pickle.dump(dict(ag={k:(a.v,a.uv,a.c,a.f,a.m) for k,a in W.ag.items()},kutu=W.kutu,rampa=W.rampa,yigin=W.yigin,nokta=W.nokta,oda=W.oda,mat=MAT,binay=binay,YOL=YOL),open('sehir.pkl','wb'))

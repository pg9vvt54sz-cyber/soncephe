from yapi import *
KH=3.2; DS=.24; DD=.28; DI=.16
TON=[('Siva1',(.95,.93,.90)),('Siva2',(1.0,.98,.94)),('Siva1',(.86,.80,.70)),('Siva2',(.88,.84,.76)),('Siva3',(.80,.86,.84)),('Beton',(.92,.92,.92)),('Tugla',(.78,.80,.82)),('Siva2',(.80,.86,.92)),('Siva1',(.98,.90,.78))]
def bina(ad,x,z,yaw,G,D,kat,hasar,ton,q,cati=True,dukkan=False,yanik=None):
    """G: genislik(x) D: derinlik(z). On cephe -z. Arkada koridor ve merdiven."""
    Y=Yer(x,z,yaw,.02); mat,rk=TON[ton%len(TON)]; H=kat*KH; ic=(.92,.90,.86); kes=[]; isl=[]; yk=set() if yanik is None else set(yanik)
    mx0=-G/2+1.35; ML=4.7; mz=D/2-DD-.68; kor=D/2-DD-2.95  # merdiven baslangici, boyu, orta z; koridor duvari z
    # --- hasar kesicileri
    if hasar==2:
        sx=q.choice([-1,1]); R=q.uniform(3.4,5.2); ty=H-q.uniform(.2,1.4); kes.append(((sx*G/2,ty,-D/2),R,q.random())); molx=(sx*(G/2+.4),-D/2-.8); 
        if G>15: kes.append(((-sx*G*.32,H+.4,-D/2+.5),q.uniform(2.0,3.0),q.random()))
        if kat>=3: kes.append(((sx*G/2,ty-R*.95,-D/2+.6),R*.72,q.random()))
    if hasar==3: # ust katlar cokmus
        yy=max(KH*.9,H-KH*(1 if kat<3 else 1.6)); kes+=[((X,yy+2.6+q.uniform(-.5,.9),q.uniform(-D/2,-D/6)),q.uniform(3.0,4.3),q.random()) for X in np.arange(-G/2+1,G/2+1,4.2)]; molx=(q.uniform(-G/4,G/4),-D/2-1.4); sx=1
    for _ in range([0,3,5,4][hasar]): kes.append(((q.uniform(-G/2+1,G/2-1),q.uniform(1.4,H-.6),-D/2),q.uniform(.45,1.15),q.random()))
    if hasar and q.random()<.8: kes.append(((q.choice([-1,1])*G/2,q.uniform(1.2,H-1),q.uniform(-D/2+1.5,kor-1)),q.uniform(.6,1.5),q.random()))
    if hasar and kat>1: kes.append(((q.uniform(-G/4,G/3),KH*q.randint(1,kat-1),q.uniform(-D/2+2,kor-1.6)),q.uniform(.9,1.6),q.random()))
    kes=[k for k in kes if not(k[0][2]>kor-1 and k[0][0]<mx0+ML+1)]
    # --- pencere/kapi
    def bos(P,l): 
        for b in l: P=P.difference(b)
        return P
    nod=max(2,round((G-.6)/4.6)); ob=(G-2*DD)/nod; odax=[-G/2+DD+ob*i for i in range(nod+1)]; kapi=nod//2
    atesp=[]
    for k in range(kat):
        for i in range(nod):
            if k in yk or q.random()<[.05,.30,.45,.5][hasar]: atesp.append((k,i))
    def is_dis(p,yon,n):
        v=1.
        for k,i in atesp:
            wx=odax[i]+ob/2; wy=k*KH+2.25; dx=abs(p[0]-wx); dy=p[1]-wy
            if p[2]<-D/2+.6 and yon==1 and -1.6<dy<3.4: v*=1-.82*math.exp(-(dx/(.75+.22*max(0,dy)))**2)*(1 if 0<=dy<1.4 else math.exp(-((dy-1.4 if dy>0 else dy)/.9)**2))
        for (c,R,_) in kes:
            if R>1.8: d=math.dist(p,c)-R; v*=1-.45*math.exp(-max(0,d)/1.3)
            elif R>.5: d=math.dist(p,c)-R; v*=1-.35*math.exp(-max(0,d)/.35)
        k=int(min(kat-1,max(0,(p[1])//KH)))
        if k in yk and not(yon==1 and p[2]<-D/2+.3): v*=.42+.12*math.sin(p[0]*3+p[2]*2)
        return v
    isl=[is_dis]; Lv=lambda *a,**w: levha(ad,Y,*a,kesik=kes,isler=isl,**w)
    cam=[]
    for k in range(kat):
        y=k*KH; hh=KH-DS
        # on cephe
        P=sbox(-G/2,0,G/2,KH if k<kat-1 else KH); B=[]
        for i in range(nod):
            wx=odax[i]+ob/2
            if k==0 and i==kapi: B.append(sbox(wx-.62,-.1,wx+.62,2.25))
            elif k==0 and dukkan: B.append(sbox(wx-ob/2+.35,.45,wx+ob/2-.35,2.5))
            else: B.append(sbox(wx-.62,.92,wx+.62,2.25)); cam.append((k,wx,0))
        Lv((0,y,-D/2+DD/2),(1,0,0),(0,1,0),(0,0,-1),DD,bos(P,B),mat,'Ic','Kesit',rk,yuz_renk2=ic)
        # arka
        P=sbox(-G/2,0,G/2,KH); B=[]
        for wx in(mx0+ML+1.2,)+((G/2-1.6,) if G>14 else ()):
            if wx<G/2-.9: B.append(sbox(wx-.5,1.0,wx+.5,2.2))
        Lv((0,y,D/2-DD/2),(1,0,0),(0,1,0),(0,0,1),DD,bos(P,B),mat,'Ic','Kesit',rk,yuz_renk2=ic)
        # yanlar
        for s in(-1,1):
            P=sbox(-D/2+DD,0,D/2-DD,KH); B=[]
            if s==1 and k==0: B.append(sbox((kor+mz-.68)/2-.6,-.1,(kor+mz-.68)/2+.6,2.25))
            if D>8: B.append(sbox((-D/2+kor)/2-.6,.92,(-D/2+kor)/2+.6,2.25))
            Lv((s*(G/2-DD/2),y,0),(0,0,1),(0,1,0),(s,0,0),DD,bos(P,B),mat,'Ic','Kesit',rk,yuz_renk2=ic)
        # koridor duvari ve bolmeler
        P=sbox(-G/2+DD,0,G/2-DD,hh); B=[sbox(odax[i]+ob*f-.55,-.1,odax[i]+ob*f+.55,2.15) for i in range(nod) for f in(.5,)]
        Lv((0,y,kor),(1,0,0),(0,1,0),(0,0,-1),DI,bos(P,B),'Ic','Ic','Kesit',ic)
        for i in range(1,nod):
            P=sbox(-D/2+DD,0,kor-DI/2,hh); B=[]
            if q.random()<.45: o=q.uniform(-D/2+DD+.8,kor-1.6); B.append(sbox(o,-.1,o+1.05,2.15))
            Lv((odax[i],y,0),(0,0,1),(0,1,0),(1,0,0),DI,bos(P,B),'Ic','Ic','Kesit',ic)
        # doseme (ustu)
        son=k==kat-1; P=sbox(-G/2+.01,-D/2+.01,G/2-.01,D/2-.01); mer=(not son) or cati
        if mer: P=P.difference(sbox(mx0+1.05,mz-.70,mx0+ML+.02,mz+.70))
        if son and hasar==2 and q.random()<.6: kes_=kes
        Lv((0,y+KH-DS/2,0),(1,0,0),(0,0,1),(0,1,0),DS,P,'BetonZemin' if not son else 'Moloz2','Beton','Kesit',(1.0,.97,.92) if not son else (.80,.79,.77),yuz_renk2=(.82,.80,.77),kirik_ton=(.55,.53,.50))
        if mer:
            ns=16
            for i in range(ns): sy=(i+1)*KH/ns; kutu(ad,Y,(mx0+ML*(i+.5)/ns,y+sy-KH/ns/2-.06,mz),(ML/ns/2+.01,KH/ns/2+.06,.62),'BetonZemin',(.95,.92,.88),kol=False)
            W.rampa.append((*Y.p((mx0+ML/2,y,mz)),ML/2,.64,KH,yaw)) # +x yonunde yukselir
            # korkuluk (ust kat) 
            for (c,h) in(((mx0+1.05+(ML-1.05)/2,y+KH+.48,mz-.72),((ML-1.05)/2,.03,.02)),((mx0+1.05,y+KH+.48,mz),(.02,.03,.70))):
                kutu(ad,Y,c,h,'Pas',(.5,.45,.42),kol=False); W.k(Y.p((c[0],y+KH+.45,c[2])),(max(h[0],.04),.45,max(h[2],.04)),yaw)
            for i in range(6): t=mx0+1.05+(ML-1.05)*i/5; kutu(ad,Y,(t,y+KH+.24,mz-.72),(.018,.24,.018),'Pas',(.5,.45,.42),kol=False)
        # oda kayitlari + esya
        for i in range(nod):
            cx,cz=odax[i]+ob/2,(-D/2+DD+kor)/2; p=Y.p((cx,y+.02,cz)); sag=all(math.dist((cx,y+.5,cz),c)>R+1.4 and math.dist((cx,y+KH,cz),c)>R+.3 for c,R,_ in kes)
            W.oda.append(dict(p=[round(a,2) for a in p],kat=k,bina=ad,saglam=sag,yaw=yaw,boy=[round(ob-.6,2),round(kor+D/2-DD-.6,2)]))
            if sag: esya(ad,Y,odax[i]+.12,odax[i+1]-.12,-D/2+DD+.05,kor-DI/2-.05,y+.01,q,k in yk,i==kapi and k==0)
    # pencere denizlikleri, kirik cerceve, tahta
    for k,wx,_ in cam:
        y=k*KH; pc=(wx,y+1.55,-D/2)
        if any(math.dist(pc,c)<R+.5 for c,R,_ in kes): continue
        yan=(k,min(nod-1,max(0,int((wx+G/2-DD)//ob)))) in atesp; r=(.16,.15,.14) if yan else (.8,.79,.76)
        kutu(ad,Y,(wx,y+.89,-D/2-.05),(.74,.045,.10),'Beton',r,kol=False)
        for a in(-.59,.59): kutu(ad,Y,(wx+a,y+1.585,-D/2+.12),(.03,.665,.035),'Ahsap',tuple(c*.7 for c in r),kol=False)
        kutu(ad,Y,(wx,y+2.22,-D/2+.12),(.6,.03,.035),'Ahsap',tuple(c*.7 for c in r),kol=False)
        if q.random()<.16:
            for j in range(3): kutu(ad,Y,(wx,y+1.15+j*.36,-D/2-.03),(.78,.10,.02),'Ahsap',(.9,.8,.7),kol=False,egim=(0,q.uniform(-7,7)))
            W.k(Y.p((wx,y+1.55,-D/2-.03)),(.7,.6,.03),yaw)
        elif q.random()<.12 and k>0: kutu(ad,Y,(wx+1.15,y+1.2,-D/2-.22),(.38,.27,.18),'Oluklu',(.75,.75,.72) if not yan else (.2,.19,.18),kol=False)
    # kat silmesi, korkuluk duvari (parapet)
    for k in range(1,kat+1):
        if q.random()<.8: levha(ad,Y,(0,k*KH-.10,-D/2-.05),(1,0,0),(0,1,0),(0,0,-1),.10,sbox(-G/2-.05,-.11,G/2+.05,.11),'Beton','Beton','Kesit',(.82,.81,.78),kesik=kes,isler=isl,kol=False,izgara=2)
    if cati:
        for (o,u,L,n) in(((0,H,-D/2+.1),(1,0,0),G/2,(0,0,-1)),((0,H,D/2-.1),(1,0,0),G/2,(0,0,1)),((-G/2+.1,H,0),(0,0,1),D/2-.2,(-1,0,0)),((G/2-.1,H,0),(0,0,1),D/2-.2,(1,0,0))): levha(ad,Y,o,u,(0,1,0),n,.2,sbox(-L,0,L,.95),mat,'Beton','Kesit',tuple(c*.92 for c in rk),kesik=kes,isler=isl)
        W.nokta['cati'].append([round(a,2) for a in Y.p((G*.2,H+.02,-D/2+1.2))]+[yaw])
        if q.random()<.6: silindir(ad,Y,(G/2-2.0,H,D/2-2.2),.62,1.3,'Pas',(.75,.72,.7),12)
        demir(ad,Y.p((G/2-3.4,H,D/2-1.5)),(.05,1,.02),2.6,.02)
    if dukkan: # yirtik tente, tabela
        for i in range(nod):
            wx=odax[i]+ob/2
            if q.random()<.75 and all(math.dist((wx,2.8,-D/2),c)>R for c,R,_ in kes): e=math.radians(-24); levha(ad,Y,(wx,2.78,-D/2-.02),(1,0,0),(0,math.sin(e),-math.cos(e)),(0,math.cos(e),math.sin(e)),.03,sbox(-ob/2+.2,0,ob/2-.2,1.5),'Cuval','Cuval','Cuval',q.choice([(.62,.26,.2),(.25,.36,.42),(.55,.48,.3),(.3,.38,.3)]),kesik=[((wx+q.uniform(-1.6,1.6),2.2,-D/2-1.3),q.uniform(.3,.8),q.random()) for _ in range(2)],kol=False,izgara=.9)
        kutu(ad,Y,(q.uniform(-1,1),3.02,-D/2-.07),(min(2.4,G/3),.24,.04),'Oluklu',q.choice([(.6,.22,.16),(.2,.32,.5),(.7,.6,.25)]),kol=False,egim=(0,q.choice([0,0,4,-7])))
    # balkonlar
    if kat>=3 and G>13:
        for k in range(1,kat):
            for i in range(0,nod,2):
                wx=odax[i]+ob/2
                if any(math.dist((wx,k*KH,-D/2-.5),c)<R+1.2 for c,R,_ in kes): continue
                kutu(ad,Y,(wx,k*KH-.06,-D/2-.55),(1.15,.08,.55),'Beton',(.78,.77,.74)); 
                for (c,h) in(((wx,k*KH+.42,-D/2-1.07),(1.15,.40,.04)),((wx-1.12,k*KH+.42,-D/2-.55),(.04,.40,.55)),((wx+1.12,k*KH+.42,-D/2-.55),(.04,.40,.55))):
                    if q.random()<.85: kutu(ad,Y,c,h,mat,tuple(a*.85 for a in rk))
    # kirik kenarlarda demirler
    for (c,R,t) in kes:
        if R<1.8: continue
        for k in range(1,kat+1):
            yy=k*KH-DS/2; d=abs(yy-c[1])
            if d>=R: continue
            r=math.sqrt(R*R-d*d)
            for j in range(int(r*5)):
                a=q.random()*6.28; px,pz=c[0]+r*.98*math.cos(a),c[2]+r*.98*math.sin(a)
                if abs(px)<G/2-.1 and abs(pz)<D/2-.1 and not(px<mx0+ML and pz>kor): demir(ad,Y.p((px,yy,pz)),Y.d((c[0]-px+q.uniform(-1,1),q.uniform(-1.2,.2),c[2]-pz+q.uniform(-1,1))),q.uniform(.4,1.2))
    # dusen levha + moloz
    if hasar>=2:
        wx,_,wz=Y.p((molx[0],0,molx[1])); yigin('cevre',wx,wz,q.uniform(3.6,4.8),q.uniform(1.2,1.9))
        ix,_,iz=Y.p((molx[0]-sx*2.6,0,molx[1]+2.6)); yigin(ad,ix,iz,2.0,.7,y=.02)
        if kat>=2:
            lx=sx*G*.14 if hasar==2 else -G*.2; e=math.radians(33); levha('cevre',Y,(lx,.05,-D/2-3.3),(1,0,0),(0,math.sin(e),math.cos(e)),(0,math.cos(e),-math.sin(e)),.2,sbox(-1.75,0,1.75,3.9),'BetonZemin','Beton','Kesit',(.95,.92,.88),kesik=[((lx+1.7,2.2,-D/2),1.0,q.random()),((lx-1.8,1.0,-D/2-2.2),.8,q.random()),((lx,2.4,-D/2+.1),.7,q.random())],kol=False,izgara=1.2,yuz_renk2=(.6,.58,.55)); W.rampa.append((*Y.p((lx,.05,-D/2-1.66)),1.64,1.5,2.1,yaw-90))
            for j in range(7): demir('cevre',Y.p((lx-1.5+j*.5,2.15,-D/2-.1)),Y.d((q.uniform(-.3,.3),.5,.8)),q.uniform(.3,.9))
    elif hasar==1:
        wx,_,wz=Y.p((q.uniform(-G/3,G/3),0,-D/2-1.2))
        yigin('cevre',wx,wz,1.5,.42)
    for k,i in atesp:
        if k in yk and q.random()<.5: W.nokta['ates'].append([round(a,2) for a in Y.p((odax[i]+ob/2,k*KH+.3,-D/2+1.2))])
    kutu(ad,Y,(0,-.03,0),(G/2+.25,.05,D/2+.25),'BetonZemin',(.8,.78,.74),kol=False)
def esya(ad,Y,x0,x1,z0,z1,y,q,yan,giris):
    r=(lambda *c:tuple(a*.28 for a in c)) if yan else (lambda *c:c); g,d=x1-x0,z1-z0
    if g<2.4 or d<2.4: return
    tip=q.choice(['yatak','salon','mutfak','bos','depo']) if not giris else 'bos'
    def K(c,h,m,t,**w): kutu(ad,Y,(c[0],y+c[1],c[2]),h,m,r(*t),**w)
    if tip=='yatak':
        K((x0+1.05,.24,z1-.62),(1.0,.12,.50),'Ahsap',(.8,.6,.45)); K((x0+1.05,.44,z1-.62),(.98,.10,.48),'Cuval',(.85,.80,.72),egim=(0,2)); K((x0+.09,.55,z1-.62),(.05,.5,.5),'Ahsap',(.7,.5,.4)); K((x0+.35,.58,z1-.62),(.2,.07,.34),'Cuval',(1,.97,.9),kol=False)
        K((x1-.32,.95,z1-.75),(.28,.95,.6),'Ahsap',(.75,.6,.5))
    elif tip=='salon':
        c=q.choice([(.55,.25,.2),(.35,.4,.45),(.5,.45,.3)]); K((x0+.48,.22,(z0+z1)/2),(.42,.22,1.0),'Cuval',c); K((x0+.16,.62,(z0+z1)/2),(.12,.26,1.0),'Cuval',c); 
        for s in(-1,1): K((x0+.48,.42,(z0+z1)/2+s*.95),(.42,.2,.1),'Cuval',c,kol=False)
        K((x0+1.55,.36,(z0+z1)/2),(.32,.03,.55),'Ahsap',(.8,.6,.45)); [K((x0+1.55+a*.27,.17,(z0+z1)/2+b*.48),(.03,.17,.03),'Ahsap',(.6,.45,.35),kol=False) for a in(-1,1) for b in(-1,1)]
        K((x1-.22,.4,(z0+z1)/2+.3),(.18,.4,.75),'Ahsap',(.65,.5,.4))
    elif tip=='mutfak':
        K((x0+.34,.44,z1-1.3),(.30,.44,1.2),'Ahsap',(.8,.78,.72)); K((x0+.34,.9,z1-1.3),(.33,.025,1.22),'Karo',(.9,.9,.9),kol=False); mx,mz=(x0+x1)/2+.2,(z0+z1)/2; yat=q.random()<.4
        if yat: K((mx,.42,mz),(.7,.42,.04),'Ahsap',(.8,.62,.5))
        else: K((mx,.74,mz),(.65,.03,.42),'Ahsap',(.85,.65,.5)); [K((mx+a*.58,.36,mz+b*.36),(.03,.36,.03),'Ahsap',(.6,.45,.35),kol=False) for a in(-1,1) for b in(-1,1)]
        K((mx-1.0,.44,mz+.2),(.2,.025,.2),'Ahsap',(.7,.55,.4),kol=False); K((mx-1.18,.68,mz+.2),(.02,.24,.2),'Ahsap',(.7,.55,.4),kol=False); [K((mx-1.0+a*.17,.21,mz+.2+b*.17),(.02,.21,.02),'Ahsap',(.6,.45,.35),kol=False) for a in(-1,1) for b in(-1,1)]
    elif tip=='depo':
        for i in range(q.randint(2,4)): sandik(ad,Y,(x0+.45+q.random()*.2,y+(0 if i<3 else .8),z1-.5-i%3*.95),.40,q.uniform(-14,14),r(.95,.85,.7))
        if q.random()<.6: silindir(ad,Y,(x1-.5,y,z1-.5),.29,.88,'Pas',r(.7,.45,.35),12)
    for _ in range(q.randint(4,11)): b=.05+.14*q.random(); p=Y.p((q.uniform(x0+.2,x1-.2),y,q.uniform(z0+.2,z1-.2))); g=.6+.3*q.random(); tas(ad,p,b,q.choice(['Beton','Kesit','Siva1']),r(g,g,g*.95),q)
def sandik(ad,Y,c,b,yaw,renk):
    kutu(ad,Y,(c[0],c[1]+b,c[2]),(b,b,b),'Ahsap',renk,yaw=yaw); k=tuple(a*.7 for a in renk)
    for s in(-1,1):
        for t in(-1,1): 
            a=math.radians(yaw); dx,dz=s*(b-.04),t*(b-.04); X=(c[0]+dx*math.cos(a)+dz*math.sin(a),c[1]+b,c[2]-dx*math.sin(a)+dz*math.cos(a)); kutu(ad,Y,X,(.055,b+.012,.055),'Ahsap',k,kol=False,yaw=yaw)
def hangar(ad,x,z,yaw,G,D,q,H=5.6):
    Y=Yer(x,z,yaw,.02); kes=[((q.choice([-1,1])*G*.3,H+.5,q.uniform(-D/4,D/4)),q.uniform(3.2,4.2),q.random()),((-G/2,3,D*.2),1.6,q.random()),((G*.25,1.5,D/2),1.7,q.random())]; ic=(.7,.7,.68)
    def isl(p,yon,n): 
        v=1
        for c,R,_ in kes: v*=1-.5*math.exp(-max(0,math.dist(p,c)-R)/1.2)
        return v
    L=lambda *a,**w: levha(ad,Y,*a,kesik=kes,isler=[isl],**w); rk=(.86,.86,.84)
    for s in(-1,1):
        P=sbox(-G/2,0,G/2,H).difference(sbox(-2.4,-.1,2.4,3.9) if s==-1 else sbox(-G/2+2,-.1,-G/2+3.3,2.3))
        for wx in np.arange(-G/2+2.4,G/2-1,3.6):
            if abs(wx)>3.6 or s==1: P=P.difference(sbox(wx-.8,3.2,wx+.8,4.4))
        L((0,0,s*(D/2-.15)),(1,0,0),(0,1,0),(0,0,s),.3,P,'Beton','Beton','Kesit',rk,yuz_renk2=ic); P=sbox(-D/2+.3,0,D/2-.3,H).difference(sbox(-.65,-.1,.65,2.3)); L((s*(G/2-.15),0,0),(0,0,1),(0,1,0),(s,0,0),.3,P,'Beton','Beton','Kesit',rk,yuz_renk2=ic)
    L((0,H+.06,0),(1,0,0),(0,0,1),(0,1,0),.12,sbox(-G/2-.2,-D/2-.2,G/2+.2,D/2+.2),'Oluklu','Oluklu','Pas',(.62,.55,.48),yuz_renk2=(.55,.5,.45))
    for i in range(int(G//4)):
        X=-G/2+2+i*4; kutu(ad,Y,(X,H-.25,0),(.09,.18,D/2-.3),'Pas',(.5,.42,.38),kol=False); [kutu(ad,Y,(X,H/2-.2,s*(D/2-.45)),(.12,H/2-.2,.12),'Pas',(.5,.42,.38)) for s in(-1,1)]
    kutu(ad,Y,(0,-.03,0),(G/2+.3,.05,D/2+.3),'BetonZemin',(.9,.88,.85),kol=False)
    for i in range(9): sandik(ad,Y,(q.uniform(-G/2+1.2,G/2-1.2),0,q.uniform(-D/2+1.4,D/2-1.4)),q.choice([.4,.5,.6]),q.uniform(-30,30),(.95,.85,.7))
    konteyner(ad,Y,(-G/2+3.2,0,D/2-2.2),0,(.62,.42,.30)); yigin(ad,*[Y.p((kes[0][0][0],0,kes[0][0][2]))[i] for i in(0,2)],2.6,.9,y=.02)
    for i in(-1,0,1): W.oda.append(dict(p=[round(a,2) for a in Y.p((i*G*.3,.02,.5))],kat=0,bina=ad,saglam=True,yaw=yaw,boy=[4,4]))
def konteyner(ad,Y,c,yaw,renk,acik=False):
    a=math.radians(yaw); P=Yer(*[Y.p(c)[i] for i in(0,2)],math.degrees(Y.yaw)+yaw,Y.p(c)[1]); L,G,H=3.0,1.2,2.5
    for s in(-1,1): kutu(ad,P,(0,H/2,s*G),(L,H/2,.05),'Oluklu',renk); 
    kutu(ad,P,(0,H,0),(L,.06,G),'Oluklu',renk); kutu(ad,P,(0,.06,0),(L,.06,G),'Pas',(.5,.4,.35)); kutu(ad,P,(-L,H/2,0),(.05,H/2,G),'Oluklu',renk)
    for sx in(-1,1):
        for sz in(-1,1): kutu(ad,P,(sx*L,H/2,sz*G),(.09,H/2+.04,.09),'Pas',(.6,.5,.45),kol=False)
    for s in(-1,1): kutu(ad,P,(L+.45,H/2,s*(G+.35)),(.55,H/2-.06,.04),'Oluklu',renk,yaw=s*40)

def kalinti(ad,x,z,yaw,G,D,q,ton):
    """tamamen cokmus ev: kirik duvar dipleri ve ici moloz"""
    Y=Yer(x,z,yaw,.02); mat,rk=TON[ton%len(TON)]; H=3.0; kes=[]
    for X in np.arange(-G/2,G/2+1,2.6): kes+=[((X,H+q.uniform(-.7,.7),s*D/2),q.uniform(1.4,2.7),q.random()) for s in(-1,1)]
    for Z in np.arange(-D/2+2,D/2-1,2.6): kes+=[((s*G/2,H+q.uniform(-.7,.7),Z),q.uniform(1.4,2.7),q.random()) for s in(-1,1)]
    isl=[lambda p,y,n:.55+.45*gur(p[0]+x,p[1],p[2]+z,1.7)]
    for s in(-1,1):
        P=sbox(-G/2,0,G/2,H).difference(sbox(-.6,-.1,.6,2.2)) if s<0 else sbox(-G/2,0,G/2,H); levha(ad,Y,(0,0,s*D/2),(1,0,0),(0,1,0),(0,0,s),.28,P,mat,'Ic','Kesit',rk,kesik=kes,isler=isl)
        levha(ad,Y,(s*G/2,0,0),(0,0,1),(0,1,0),(s,0,0),.28,sbox(-D/2,0,D/2,H),mat,'Ic','Kesit',rk,kesik=kes,isler=isl)
    levha(ad,Y,(q.uniform(-1,1),0,0),(0,0,1),(0,1,0),(1,0,0),.16,sbox(-D/2,0,D/2,H),'Ic','Ic','Kesit',(.85,.83,.8),kesik=[((0,H,Z),q.uniform(1.6,2.6),q.random()) for Z in np.arange(-D/2,D/2+1,2.4)],isler=isl)
    kutu(ad,Y,(0,-.03,0),(G/2+.2,.05,D/2+.2),'Karo',(.8,.78,.74),kol=False)
    a,_,b=Y.p((q.uniform(-G/5,G/5),0,q.uniform(0,D/5))); yigin(ad,a,b,min(G,D)*.38,1.3,y=.02); a,_,b=Y.p((q.choice([-1,1])*G/2,0,-D/3)); yigin(ad,a,b,2.4,.8)

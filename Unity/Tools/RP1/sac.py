# RP20 saç: gümüşten pembeye geçen yüksek at kuyruğu, yan örgüler, kristal kelebek toka, küçük taç, altın zincirler, pembe taşlar.
# Tutamların akışı ve toka referans görselden piksel piksel alınır; renk dokusu yandan izdüşürülür.
# Uzay: Head kemiği kökte (0,0,0), +Z yüz. Kafa ölçüsü: x ±.087, z −.101..+.10, tepe .165 (Elif); öteki kafalara oyunda ölçeklenir.
import sys; from rpm import *
G0,G1,G2=hx('6d5c70'),hx('b5a3b3'),hx('dccfdb'); PB,PK=hx('ec94c6'),hx('ee4a97'); MS=(0,.42,.0,0)
rs=np.random.default_rng(20)
def renk(t,u): # t: 0 kök → 1 uç, u: tel tonu
    a=kar(kar(G0,G1,np.clip(u*1.5,0,1)),G2,np.clip(u*1.5-.7,0,1)); b=kar(PB,PK,ss(.55,.95,t)); return kar(a,b,ss(.34,.66,t+(u-.5)*.10))
K_=.000395; KUTU=(130,10,1100,1250)
def pz(x,y,X=0.): return V(X,.178-(y-50)*K_,.112-(1075-x)*K_)          # görsel pikseli → kafa uzayı (yandan bakış)
def px(P): return np.c_[1075-(.112-P[:,2])/K_,50+(.178-P[:,1])/K_]
AW,AH=1230,1240                                                        # atlas: solda saç (takısız), sağda toka ve zincirler
suv=lambda q:np.c_[(q[:,0]-130)/AW,(q[:,1]-10)/AH]
tuv=lambda q:np.c_[(970+np.clip(q[:,0],478,752)-478+(-8))/AW,(q[:,1]-10)/AH]
uv=lambda P:suv(px(P))
def atlas(ref,yol):
    from PIL import Image; from scipy import ndimage as nd
    a=np.asarray(Image.open(ref+'/sac.png').convert('RGB')).astype(float); r,g,b=a[...,0],a[...,1],a[...,2]; Yy,Xx=np.mgrid[:a.shape[0],:a.shape[1]]; ku=(Xx>475)&(Xx<760)&(Yy>18)&(Yy<560)
    tk=ku&((r-b>np.maximum(24,r*.15))|(r-g>78)); tk=nd.binary_dilation(nd.binary_opening(tk),iterations=5)&ku; doldur=lambda m:a[tuple(nd.distance_transform_edt(~m,return_distances=False,return_indices=True))]
    kafa=(Xx>585)&(Xx<1000)&(Yy>60)&(Yy<540); sac=(((a.max(2)>118)&(g>66))|(kafa&(a.max(2)>78)&(g>46)))&(b<r*np.where(kafa,1.16,1.0))&~tk; dis_=nd.distance_transform_edt(nd.binary_closing((a.max(2)>100),iterations=6)); sac&=(dis_>np.where(kafa,3,16)); sac=nd.binary_erosion(nd.binary_opening(sac,iterations=2),iterations=2); A=doldur(sac); kap=np.interp(Yy,[430,620,900],[.86,.74,.42]); A[...,1]=np.clip(A[...,1],A[...,0]*kap,A[...,0]*np.interp(Yy,[430,640],[.915,1.])); A[...,2]=np.minimum(A[...,2],A[...,0]*np.interp(Yy,[430,640,900],[1.03,.92,.86])); A[...,2]=np.maximum(A[...,2],A[...,0]*np.interp(Yy,[430,640,900],[.985,.86,.70])); bl=np.stack([nd.gaussian_filter(A[...,i],5) for i in range(3)],2); u=nd.gaussian_filter((~sac).astype(float),3)[...,None]; A=A*(1-u)+bl*u
    tm=ku&((r-b>10)&(a.max(2)>105)|((r-g>60)&(r>130))); B=doldur(nd.binary_erosion(tm)); O=np.zeros((AH,AW,3)); O[:,:970]=A[10:1250,130:1100]; O[:,970:]=B[10:1250,486:746]
    O=Image.fromarray(O.astype(np.uint8)).resize((1024,1032),Image.LANCZOS); O.save(yol,quality=90,method=6); print('doku',os.path.getsize(yol)//1024,'KB')
def tutam(s,Y,w,kal=.3,n=5,ton=.5,sal=None,t0=0.,t1=1.,yuk=None,uc=.12,u0=0.,serit=False,iz=None):
    """saç tutamı: yassı, ucu incelen şerit gövde"""
    m=len(Y); t=np.linspace(0,1,m); r=w*np.interp(t,[0,.12,.6,.9,1],[.55,1,.92,.45,uc]); P,T,uv=boru(Y,r,n*2,yukari=yuk,yassi=kal,uc=True); k=np.r_[np.repeat(t,2*n),0,1]; f=np.r_[np.tile(np.arange(2*n)/(2*n),m),0,0]; ku=np.clip(ton+.22*sin(f*TAU*2+ton*9)+.10*cos(f*TAU),0,1); s.ekle(P,T,renk(t0+(t1-t0)*k,ku),MS,aci=75,uv=np.c_[(u0+f*.5)%1,k*.9],d=1,sal=None if sal is None else sal(P,k))
    q=px(Y) if iz is None else iz; dq=nrm(np.gradient(q,axis=0)); yn=np.stack([-dq[:,1],dq[:,0]],1); of=np.repeat(r/K_,2*n)*np.cos(f[:-2]*TAU)*.75*(1. if np.mean(np.asarray(yuk)[...,0])>=0 else -1.); Q=np.r_[np.repeat(q,2*n,0)+np.repeat(yn,2*n,0)*of[:,None],q[:1],q[-1:]] if serit else px(P); s.U[-1]=np.clip(suv(Q),0,1); s.S[-1][:,4]=1.  # tutam kendi şeridini görselden alır
def elips(f,h,ek=0.): # kafa yüzeyi: f önden açı (0 ön), h yükseklik açısı
    return np.stack([sin(f)*cos(h)*(.0905+ek),.062+sin(h)*(.112+ek),-.004+cos(f)*cos(h)*(.103+ek)],-1)
# kuyruğun ana tutamları (piksel): kökten uca; w: yarıçap (piksel), k: katman (1 en dış yüz)
KUY=[(1,40,[(585,150),(530,55),(430,35),(340,95),(290,200),(262,330),(285,430),(250,520),(205,590),(195,640)]),
(1,44,[(585,155),(500,80),(400,120),(335,230),(300,380),(255,490),(190,590),(163,690),(190,790),(230,850)]),
(1,46,[(590,160),(530,90),(450,130),(385,250),(350,360),(280,460),(225,550),(215,640),(255,740),(250,830),(215,920),(235,1000),(280,1035)]),
(1,46,[(590,165),(540,110),(475,190),(440,300),(380,390),(300,450),(262,540),(300,620),(330,700),(290,800),(235,880),(210,950),(238,1000)]),
(1,46,[(590,170),(550,135),(515,220),(475,320),(480,430),(530,530),(545,630),(490,710),(390,765),(295,815),(245,890),(225,970),(255,1030),(300,1050)]),
(1,42,[(590,185),(555,190),(525,280),(520,390),(555,490),(590,590),(588,680),(545,750),(542,830),(500,885)]),
(1,46,[(580,165),(490,135),(425,260),(405,410),(372,520),(395,630),(440,730),(425,840),(362,930),(368,1030),(415,1100),(375,1170),(315,1195)]),
(1,46,[(580,165),(505,150),(445,280),(440,430),(420,560),(380,650),(335,760),(312,870),(332,980),(395,1060),(425,1120),(390,1175),(345,1190)]),
(1,46,[(580,170),(525,200),(485,330),(455,480),(470,610),(520,710),(500,820),(470,910),(505,990),(512,1060),(470,1120),(430,1150)]),
(1,44,[(580,170),(455,165),(375,310),(342,480),(312,640),(262,760),(265,880),(302,980),(342,1060),(340,1140),(312,1195),(320,1235)]),
(1,42,[(580,165),(435,140),(345,280),(315,430),(290,590),(335,700),(395,800),(420,910),(475,990),(520,1050),(500,1120)])]
PER=[(40,[(960,175),(1010,250),(1000,330),(940,400),(930,465),(962,540),(970,600),(932,660),(920,700),(938,738)]),(26,[(1000,180),(1050,250),(1058,320),(1030,390),(1012,440),(1020,500),(1045,545)]),(30,[(985,190),(1030,280),(1000,370),(965,430),(958,520),(975,590)]),(13,[(880,370),(868,420),(880,470),(862,520),(832,555),(845,615)])]
def izle(Q,n): q=crom(np.array(Q,float),n); return np.array([pz(a,b) for a,b in q])
def ciz(ayr=2):
    s=Mod('sac'); DU=pz(585,160)
    N=[14,20,30][ayr]; n=[2,3,4][ayr]; m=[5,7,10][ayr]
    for i in range(N): # kafayı saran tutamlar
        a=(i+.5)/N*TAU-pi; b=abs(a); on=b<1.15
        if on: p0=V(sin(a)*.078,.126-.030*(b/1.15)**2,.090-.028*(b/1.15)**2)
        elif b<1.9: q=(b-1.15)/.75; p0=V(np.sign(a)*(.0775+.010*q),.096-.066*q,.062-.050*q)
        else: q=(b-1.9)/(pi-1.9); p0=V(np.sign(a)*.0875*cos(q*pi/2)**.7,.028-.050*q**.8,.006-.100*sin(q*pi/2))
        L=[p0]; e=nrm(p0-V(0,.055,-.004)); d=nrm(DU-V(0,.055,-.004))
        for t in np.linspace(0,1,m)[1:-1]: v=nrm(e*(1-t)+d*t); r=1/np.sqrt((v[0]/.0935)**2+(v[1]/.1185)**2+(v[2]/.1085)**2); r+=.0045*sin(pi*t); L.append(V(0,.055,-.004)+v*r)
        L.append(DU*.97+V(sin(a)*.012,0,0)); Y=crom(np.array(L),m+2); dis=nrm(Y-V(0,.055,-.004)); tutam(s,Y,(.0235 if on else .0205)*(30/N)**.85,.36,n,ton=rs.uniform(.15,.75),t1=.28,yuk=dis,uc=.45,u0=rs.random())
    P,T=kure((0,.056,-.006),(.0895,.1125,.1035),[12,18,24][ayr],[8,10,14][ayr]); m_=((P[:,2]<.052-.55*np.maximum(0,.115-P[:,1]))|(P[:,1]>.146))&(P[:,1]>.0); al=m_[T].all(1); s.ekle(P,T[al],G0*.85,MS,aci=80,d=1); s.dokula2(uv,len(s.P)-1)
    # yan örgüler: görseldeki iki örgü ve altın halkaların yeri
    for y in(1,-1):
        for Q,hal in(([(700,195),(760,212),(825,232),(890,262),(965,318)],(825,232)),([(672,238),(722,272),(778,302),(845,328),(945,338)],(778,302))):
            q=crom(np.array(Q,float),[8,16,30][ayr]); Y=[]
            for a,b in q: p=pz(a,b); w=1-((p[1]-.055)/.1165)**2-((p[2]+.004)/.107)**2; Y.append(V(y*.0935*np.sqrt(max(.05,w)),p[1],p[2]))
            Y=np.array(Y); t=np.linspace(0,1,len(Y)); dis=nrm(Y-V(0,.055,-.004)); tg=cerceveler(Y)[0]; yn=np.cross(tg,dis); Y=Y+dis*.0055
            for j in range(3): f=t*TAU*[1.6,2.8,3.6][ayr]+j*TAU/3; Z=Y+yn*(sin(f)*.0050)[:,None]+dis*(sin(2*f)*.0024)[:,None]; tutam(s,Z,.0052*np.interp(t,[0,.8,1],[1,1,.6]),.75,max(2,n-1),ton=.5,t1=.25,yuk=dis,uc=.5,u0=j*.3)
            i=int(np.argmin(np.linalg.norm(q-np.array(hal),axis=1))); A=Y[i]-tg[i]*.0055; B=Y[i]+tg[i]*.0055; P,T,_=boru(np.array([A,A*.8+B*.2,A*.2+B*.8,B]),[.0078,.0090,.0090,.0078],[6,8,12][ayr]); s.ekle(P,T,GUL['c'],GUL['m'],aci=50)
            if ayr>1:
                for z in(.25,.75): c=A*(1-z)+B*z; f=np.arange(12)*TAU/12; P,T,_=boru(c+.0091*(cos(f)[:,None]*dis[i]+sin(f)[:,None]*yn[i]),.0008,4,kapali=True); s.ekle(P,T,GULK['c'],GULK['m'])
    # at kuyruğu: görseldeki tutamlar; iki yüzde de aynı akış, arada dolgu katmanları → oval, dolgun kesit
    m=[9,16,26][ayr]; orta=lambda y:np.interp(y,[40,150,300,500,700,900,1100,1240],[430,440,410,400,385,370,390,330]); yar=lambda y:np.interp(y,[40,150,300,500,700,900,1100,1240],[150,160,155,190,205,165,110,30]); sal=lambda i:(lambda P,k:np.c_[(np.clip((DU[1]+.02-P[:,1])/.46,0,1))**1.5,np.full(len(P),(i*.137)%1),np.zeros((len(P),2))])
    kat=[(1.,0,1.),(-1.,0,1.),(.45,14,1.15),(-.45,-14,1.15)]+([(.75,26,.9),(-.75,-24,.9),(0,6,1.3)] if ayr>1 else []); i=0
    for kx,dp,kw in kat:
        for _,w,Q in KUY:
            i+=1; q=crom(np.array(Q,float)+[0,0],m); t=np.linspace(0,1,m); q=q+np.c_[dp*sin(t*pi)*1.6+rs.uniform(-10,10)*t*(abs(kx)<1),rs.uniform(-24,14)*t*(abs(kx)<1)]; o=np.clip((q[:,0]-orta(q[:,1]))/np.maximum(yar(q[:,1]),20),-1,1); X=kx*(.010+.046*ss(0,.42,t)*np.sqrt(1-.86*o**2)*np.interp(q[:,1],[0,600,1000,1240],[1,1.,.62,.15]))+.012*t*sin(t*8+i*.9)*(abs(kx)<1)+.004*sin(t*7+i); Y=np.array([pz(a,b,x) for (a,b),x in zip(q,X)]); dis=nrm(np.c_[np.sign(kx or 1)*np.sqrt(1.05-o**2),0*o,o*.9]); tutam(s,Y,w*K_*kw*[1.5,1.2,1.][ayr],.45,n,ton=.5,yuk=dis,uc=.06,u0=rs.random(),sal=sal(i),serit=True)
    # arkadan görünen yüz: tokadan yelpaze gibi açılan, kendi dalgası olan tutamlar (her biri görselin ayrı bir tutamını taşır → bant olmaz)
    ARK=np.array([(588,165),(535,75),(440,24),(338,72),(262,185),(232,330),(212,480),(180,620),(160,760),(170,900),(205,1020),(262,1120),(305,1215)],float)
    for ks,(adet,ice,w) in enumerate([(9,34,50),(12,0,40)]):
        for j in range([adet//2+1,adet*2//3+1,adet][ayr]):
            nj=[adet//2+1,adet*2//3+1,adet][ayr]; i+=1; x0=-1+2*(j+.5)/nj; boy=rs.uniform(.80,1.); q=crom(ARK,60)[:max(8,int(60*boy))]; q=crom(q,m); t=np.linspace(0,1,m); fz=rs.uniform(0,TAU); q=q+np.c_[ice+(58*x0**2)*ss(0,.3,t)+rs.uniform(-8,16)*sin(t*7+fz)*t,0*t]
            X=x0*.060*ss(.02,.40,t)*np.interp(q[:,1],[0,600,1000,1240],[1,1.05,.70,.22])+.0125*sin(t*rs.uniform(7.5,10.5)+fz)*ss(.18,.5,t); Y=np.array([pz(a,b,x) for (a,b),x in zip(q,X)]); tg=cerceveler(Y)[0]; dis=nrm(np.cross(tg,np.broadcast_to(V(1,0,0),tg.shape))); dis=dis*np.sign((dis*(Y-pz(430,420))).sum(1).mean() or 1); dis=nrm(dis+np.c_[X*14,0*X,0*X])
            kq=crom(np.array(KUY[[0,1,2,3,1,9,6][(j*3+ks*2)%7]][2],float),80); kq=kq[int(np.argmin(kq[:40,1])):]; so=np.argsort(kq[:,1]); yy=np.clip(q[:,1]+rs.uniform(-30,30),60,1190); iz=np.c_[np.interp(yy,kq[so,1],kq[so,0]),yy]; tutam(s,Y,w*K_*[1.6,1.25,1.][ayr],.42,n,ton=rs.uniform(.3,.7),yuk=dis,uc=.05,u0=rs.random(),sal=sal(i),serit=True,iz=iz)
    # savruk ince teller
    for j in range([0,6,18][ayr]): Q=np.array(KUY[j%11][2],float); q=crom(Q+rs.uniform(-28,28,2)*np.linspace(.2,1,len(Q))[:,None],16); t=np.linspace(0,1,16); X=rs.uniform(-1,1)*.075*ss(0,.3,t)*np.interp(t,[0,.8,1],[1,.8,.5]); Y=np.array([pz(a,b,x) for (a,b),x in zip(q,X)]); P,T,_=boru(Y,.0013*(1-t*.8),3); s.ekle(P,T,G2,MS,aci=80,sal=sal(j)(P,0)); s.dokula2(uv,len(s.P)-1)
    # alın ve şakak perçemleri (iki yanda)
    for y in(1,-1):
        for w,Q in PER:
            q=crom(np.array(Q,float),m-4); Y=np.array([pz(a,b) for a,b in q]); g=np.interp(q[:,1],[170,260,400,740],[.050,.080,.0955,.090]) if w!=13 else np.interp(q[:,1],[370,620],[.093,.096]); g=g*(1 if w!=26 else .93); Y[:,0]=y*g; Y[:,2]-=np.interp(q[:,1],[170,300,740],[0,.006,.010]); tutam(s,Y,w*K_*.62,.36,n,ton=.7,t1=.42,yuk=nrm(Y*V(1,.2,1)),uc=.05,u0=rs.random(),sal=lambda P,k:np.c_[.18*np.clip((.05-P[:,1])/.14,0,1),np.full(len(P),.3),np.zeros((len(P),2))])
    # toka: görselden çizilen kelebek + üç uçlu taç + zincirler (iki yanda)
    W=[(1,[[(618,208),(640,150),(675,118),(740,99)],[(740,99),(726,150),(700,196),(662,212),(618,208)]]),(2,[[(616,214),(660,221),(668,245),(652,268),(660,302)],[(660,302),(634,276),(616,236),(616,214)]]),(3,[[(600,206),(568,150),(545,122),(527,117)],[(527,117),(530,155),(548,205),(575,213),(600,206)]]),(4,[[(600,214),(556,220),(535,245),(540,268),(520,302)],[(520,302),(560,280),(592,244),(600,214)]])]
    for y in(1,-1):
        c=pz(608,212); dis=nrm(V(y*.90,.18,-.40)); yu=nrm(V(0,1,0)-dis*dis[1]); il=np.cross(dis,yu)*y; 
        o=V(y*.062,c[1],c[2]-.006); J=lambda P:o+np.outer((P[:,0]-608)*K_,il)+np.outer((212-P[:,1])*K_,yu)+np.outer(P[:,2]*K_,dis)  # piksel düzlemi → başın yanı
        def ek(P,T,c_,m_,sl=None,**k):
            P=np.asarray(P,float); f=lambda _:tuv(P); s.ekle(J(P),T,c_,m_,ters=y>0,sal=sl,**k); s.dokula2(f,len(s.P)-1)
        for no,L in W:
            K=kose(L,[8,14,26][ayr]); K=K if alan2(K)>0 else K[::-1]; P,T,_=boru(np.c_[K,np.full(len(K),20.)],5.2,[4,5,6][ayr],kapali=True,yukari=(0,0,1),yassi=1.3); ek(P,T,GUL['c'],GUL['m'],aci=70); ic=icer(K,3.); P,T,w=tas(ic,9,alt=.5,seed=no,ara=3,kat=.6); P[:,2]+=20; P=P[T].reshape(-1,3); T=np.arange(len(P)).reshape(-1,3); ek(P,T,np.repeat(kar(P_OR,P_AC,w),3,0),KRIS,aci=0)
        P,T=kure((608,212,30),(13,24,9),[6,8,12][ayr],[4,6,8][ayr]); ek(P,T,P_OR,KRIS,aci=30); P,T,_=boru(np.array([(604,190,26),(607,212,24),(605,262,22)]),[5,14,4],[4,6,8][ayr]); ek(P,T,GUL['c'],GUL['m'])
        TC=[(604,128),(588,84),(601,98),(608,96),(616,62),(626,30),(636,62),(642,96),(650,98),(674,76),(652,116),(637,130),(625,146),(614,132)]; P,T=levha(np.array(TC,float),14,3,True,14); ek(P,T,GUL['c'],GUL['m'],aci=35); P,T=kure((624,62,29),(8,17,6),6,4); ek(P,T,P_OR,KRIS,aci=20)
        for a,b in(((588,80),4),((626,30),4),((674,76),4)): P,T=kure((*a,21),b,6,4); ek(P,T,GUL['c'],GUL['m'])
        Z=[([(602,280),(600,340),(599,410),(599,490)],0),([(598,270),(585,320),(560,350),(520,372),(478,345)],1),([(598,285),(590,350),(570,410),(545,445),(512,462)],1),([(600,290),(592,370),(578,430),(562,490),(550,532)],1)]
        for Q,tur in Z:
            nn=[5,12,int(np.linalg.norm(np.diff(Q,axis=0),axis=1).sum()/11)][ayr]; q=np.c_[crom(np.array(Q,float),nn),np.full(nn,26.)]; q[:,2]+=(q[:,1]-270)*-.05; sl=lambda P:np.c_[np.clip((P[:,1]-270)/1160,0,1)*.7,np.full(len(P),.2),np.zeros((len(P),2))]
            if ayr>1:
                for a in range(nn-1): e=(q[a]+q[a+1])/2; d_=q[a+1]-q[a]; L=np.linalg.norm(d_); u=d_/L; v=V(0,0,1) if a%2 else np.cross(u,V(0,0,1)); f=np.arange(6)*TAU/6; P,T,_=boru(e+np.outer(cos(f)*L*.66,u)+np.outer(sin(f)*3.6,v),1.4,3,kapali=True); ek(P,T,GUL['c'],GUL['m'],sl(P))
            else: P,T,_=boru(q,2.2,3); ek(P,T,GUL['c'],GUL['m'],sl(P))
        dm=[((601,299),9,13,5),((600,520),13,28,8)]
        for (a,b),rx,ry,rz in dm: P,T=kure((a,b,16),(rx,ry,rz),6,4); ek(P,T,P_OR,KRIS,np.c_[np.clip((P[:,1]-270)/1160,0,1)*.7,np.full(len(P),.2),np.zeros((len(P),2))],aci=20)
        for K in([(601,430),(585,412),(573,410),(578,428),(590,438),(583,450),(596,452)],[(601,430),(596,452),(612,451),(608,438),(622,428),(628,410),(614,414)]): P,T=levha(np.array(K,float),5,1.2,True,14); ek(P,T,GUL['c'],GUL['m'],np.c_[np.full(len(P),.1),np.full(len(P),.2),np.zeros((len(P),2))])
    return s
if __name__=='__main__': atlas(sys.argv[2],sys.argv[1]+'/sac_kelebek.webp'); yaz(ciz(2),sys.argv[1]+'/sac_kelebek.bin',L=((.36,.006),(.12,.02),(.04,.06)),uv=True,bilgi=dict(doku=1))

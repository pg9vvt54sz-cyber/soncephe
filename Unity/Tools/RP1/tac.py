# RP10 Kristal Kelebek Tacı: referans görselden sayısallaştırılmış çizgiler (piksel) → düz levha → kafanın elipsine bükülür.
import sys; from rpm import *
R0=.0905; k=R0/735; HB=lambda x:620+140*np.minimum(1.1,np.abs(x))**4
def q(p,z=0.):
    """görsel pikseli → düz uzay (yay boyu, bant üstü yükseklik, dışa)"""
    p=np.asarray(p,float).reshape(-1,2); x=(838-p[:,0])/735; return np.c_[np.arcsin(np.clip(x,-.995,.995))*R0,(HB(x)-p[:,1])*k,np.full(len(p),z)]
def buk(P,rx=R0,rz=.100):
    f=P[:,0]/R0; h=P[:,1]; ek=1+.10*np.maximum(h,0)/R0; r=P[:,2]; x=sin(f)*(rx*ek+r); z=cos(f)*(rz*ek+r); return np.stack([x,h-.030*np.maximum(0,1-cos(f)),z],1)
def ciz(ayr=3):
    s=Mod('tac'); g=GUL; n=[4,5,6,8][ayr]; m=[.35,.6,.8,1][ayr]
    def tel(p,r,z=0.,uc=.45,ya=.85,c=g,nn=None):
        L=q(p,z); ad=max(4,int(m*2.2*len(p)+3*m)); Y=crom(L,ad); t=np.linspace(0,1,ad); rr=np.asarray(r)*k*(uc+(1-uc)*np.minimum(1,np.minimum(t,1-t)*6)); P,T,_=boru(Y,rr,nn or n,yukari=(0,0,1),yassi=ya); s.ekle(P,T,c['c'],c['m'],aci=80)
    # bant: iki ray + arada mineli kristal yapraklar
    alt=[(108,768),(128,750),(175,720),(240,690),(370,648),(520,622),(640,628),(700,652),(748,672),(790,652),(806,634)]; ust=[(106,692),(130,676),(180,655),(260,618),(350,590),(420,574),(480,582),(540,603),(600,600),(660,560),(695,520)]
    tel(alt,12,uc=.8); tel(ust,10,z=.0004)
    tel([(345,648),(430,612),(540,596),(640,600),(690,632)],8,z=.0006)
    a=crom(q(alt[1:8]),60); b=crom(q(ust[1:9]),60); s1=np.linspace(0,1,9); fa=lambda C,t:np.array([np.interp(t,np.linspace(0,1,60),C[:,i]) for i in range(3)])
    for i in range(8):
        t0,t1=s1[i],s1[i+1]; K=np.array([fa(a,t0),fa(a,t1),fa(b,t1+.03 if i<7 else t1),fa(b,t0+.03)])[:,:2]; K=esit(np.r_[K,K[:1]],[4,6,8,10][ayr],True); K=icer(K if alan2(K)>0 else K[::-1],2.5*k); tasEkle(s,K,.0013,*((P_AC,hx('f58acb'),hx('c94a98')) if i%3 else (M_AC,hx('d3a2ea'),hx('a566c8'))),alt=.5,seed=20+i)
        if ayr>1: P,T,_=boru(np.stack([fa(a,t1),(fa(a,t1)+fa(b,t1+.03 if i<7 else t1))/2+V(.0009,0,.0004),fa(b,t1+.03 if i<7 else t1)]),4*k,n-2,yukari=(0,0,1)); s.ekle(P,T,g['c'],g['m'],aci=80)
    # kemerler ve kıvrımlar
    tel([(228,612),(236,520),(300,440),(380,406),(440,402),(510,442),(600,492),(692,492)],11)
    tel([(400,566),(366,505),(376,455),(420,430),(480,437),(540,482),(620,512),(702,482)],9,z=.0005)
    tel([(130,700),(106,625),(126,567),(180,546),(212,562),(230,605),(238,640)],11)
    tel([(230,540),(262,470),(320,425),(378,418)],7,z=.0005)
    tel([(705,498),(645,558),(592,584),(550,580),(538,560),(552,549)],7,z=.0006); tel([(655,512),(668,486),(652,470),(645,455),(660,450)],6,z=.0006)
    tel([(612,490),(585,470),(573,442)],7,uc=.2); tel([(600,492),(610,470),(606,452)],5,uc=.2)
    # kelebeğin dışındaki dikenli yaprak çerçeve
    tel([(522,247),(552,288),(562,330),(540,360),(510,374),(518,425),(560,482),(640,512)],9,uc=.3); tel([(522,247),(590,246),(660,268),(740,325),(800,392)],8,z=-.0008,uc=.3); tel([(700,590),(686,620),(712,658)],8,uc=.7)
    if ayr>0: K=q([(578,300),(573,360),(551,400),(549,438),(576,470),(540,442),(523,402),(520,383),(546,366),(566,335)])[:,:2]; tasEkle(s,K,.0010,P_AC,hx('f79ad2'),hx('d765ab'),alt=.4,seed=41,ara=1)
    # orta: büyük kelebek (kanatlar düz uzayda), göbek taşı, zincir, damla inci
    for tur,K,h,t in(('u',[[(812,432),(790,392),(720,320),(650,285),(596,284)],[(596,284),(590,315),(605,370),(640,420),(690,450),(760,455),(812,447)]],.0042,51),('a',[[(812,462),(760,462),(705,485),(688,520),(708,597)],[(708,597),(735,588),(775,545),(808,490),(812,462)]],.0034,53)):
        L=kose([q(np.array(e))[:,:2] for e in K],[10,16,24,36][ayr]); L=L if alan2(L)>0 else L[::-1]; P,T,_=boru(np.c_[L,np.full(len(L),.0012)],8.5*k,n,kapali=True,yukari=(0,0,1),yassi=1.2); s.ekle(P,T,g['c'],g['m'],aci=80); tasEkle(s,icer(L,5*k)+0,h,hx('ffa8dc'),hx('f04fa8'),hx('8e0f58'),alt=.5,seed=t,yon=(1,.5),ara=[3,3,4,5][ayr],kat=.62,mat=yer((0,0,.0012)))
    if ayr>1: tel([(800,470),(740,520),(712,585)],3,z=.0030); tel([(812,440),(740,380),(612,300)],0.1,z=.0) if 0 else None
    tel([(826,362),(808,312),(776,272),(738,250)],5,z=.0014,uc=.8); P,T=kure(q([(723,245)],.0014)[0],20*k,10*max(1,ayr//2),6); s.ekle(P,T,INCI['c'],INCI['m'])
    tel([(812,408),(786,372),(784,338),(812,318)],7,z=.0002,uc=.7)
    # yan kristaller
    def kule(p,uc,r,b):
        o=q([p])[0]; t=q([uc])[0]; d=t-o; L=np.linalg.norm(d); u=d/L; w=np.cross(V(0,0,1),u); bz=r*k; iksir(s,o+u*L*.42,u,L*.58+bz*.2,bz,M_AC,M_OR,M_KO,bas=.55,dip=.62,seed=b)
        for y in(1,-1):
            Y=crom([o+u*L*.12,o+u*L*.30+w*y*bz*.75,o+u*L*.44+w*y*bz*1.25,o+u*L*.56+w*y*bz*1.95],max(3,int(8*m))); rr=bz*np.interp(np.linspace(0,1,len(Y)),[0,.55,1],[.34,.42,.06]); P,T,_=boru(Y,rr,n,yukari=(0,0,1),yassi=.7); s.ekle(P,T,g['c'],g['m'],aci=80)
        for f,(a_,o_,c_),b_ in((.36,(hx('f1e4ff'),hx('c9aef5'),hx('9a74dc')),.62),(.10,(P_AC,P_OR,P_KO),.60)):
            c=o+u*L*f+V(0,0,bz*.35); K=np.array([(0,-1.25),(.72,0),(0,1.25),(-.72,0)])*bz*b_; M=yer(c,w,u); tasEkle(s,K,bz*.35,a_,o_,c_,mat=M,seed=b+7,ara=1); P,T,_=boru(np.c_[K,np.zeros(4)]*1.12,bz*.13,max(4,n-2),kapali=True,yukari=(0,0,1)); s.ekle(P,T,g['c'],g['m'],aci=30,mat=M)
    kule((396,435),(380,250),27,61); kule((187,545),(165,395),23,62)
    for x,y,r in((487,393,20),(357,497,13),(325,523,30),(283,547,19),(252,568,28),(215,592,15),(196,605,14),(170,628,28)):
        if ayr or r>18: P,T=kure(q([(x,y)],.0010)[0],r*k,[6,8,10,14][ayr],[4,5,7,9][ayr]); s.ekle(P,T,INCI['c'],INCI['m'])
    if ayr: tel([(357,497),(325,523),(283,547),(252,568),(215,592),(170,628)],3.4,z=.0010)
    kelebek(s,yer(q([(487,540)],.0016)[0],(1,-.05,0),(.05,1,0),62*k),'uclu',max(0,ayr-1),ac=hx('ffb4e0'),orta=hx('f277bd'),koyu=hx('cf4a96'),w=.075,h=.16,mine=ayr<2,anten=ayr>1)
    if ayr>1: P,T,_=boru(crom(q([(196,712),(214,690),(250,676)],.0008),6),3*k,4,yukari=(0,0,1)); s.ekle(P,T,g['c'],g['m'])
    # arkaya dönen uçlar: iki ray + çapraz dallar (düz uzayda 90°→128°)
    A=lambda f,h:V(np.radians(f)*R0,h,0); f=np.linspace(84,130,7); ha=lambda t:np.interp(t,[84,100,118,130],[.0095,.0085,.0055,.0005]); 
    for y0 in(0,1): Y=np.array([A(t,(ha(t) if y0 else 0)-.001) for t in f]); P,T,_=boru(Y,np.linspace(11,4,7)*k,n,yukari=(0,0,1),yassi=.8); s.ekle(P,T,g['c'],g['m'],aci=80)
    for i,t in enumerate(np.linspace(90,122,[2,3,5,6][ayr])): P,T,_=boru(crom([A(t,-.001),A(t+3,ha(t)*.4),A(t+1,ha(t)-.001)],5),5*k,max(3,n-2),yukari=(0,0,1)); s.ekle(P,T,(g['c']+hx('f7a6cf'))/2,g['m'],aci=80)
    s=s.ayna()
    # orta eksen (aynasız)
    c=lambda y,z=0.:V(0,(620-y)*k,z)
    mk=np.array([(0,-64),(16,-34),(27,0),(16,34),(0,64),(-16,34),(-27,0),(-16,-34)])*k; M=yer(c(452,.0042)); P,T,_=boru(np.c_[mk,np.zeros(8)],7*k,n,kapali=True,yukari=(0,0,1),yassi=1.2); s.ekle(P,T,g['c'],g['m'],aci=50,mat=M); tasEkle(s,mk,.0034,P_AC,P_OR,P_KO,mat=M,seed=71,ara=1)
    el=np.array([(0,-54),(31,0),(0,54),(-31,0)])*k; M=yer(c(622,.0016)); P,T,_=boru(np.c_[el,np.zeros(4)]*1.05,6*k,n,kapali=True,yukari=(0,0,1)); s.ekle(P,T,g['c'],g['m'],aci=30,mat=M); tasEkle(s,el,.0030,P_AC,P_OR,P_KO,mat=M,seed=72,ara=1)
    P,T,_=boru(np.array([c(560,.003),c(545,.0036),c(528,.0036),c(515,.003)]),np.array([5,13,13,6])*k,n); s.ekle(P,T,g['c'],g['m']); P,T,_=boru(np.array([c(390,.002),c(370,.003),c(350,.003),c(330,.002),c(312,.001),c(250,.0005),c(215,0)]),np.array([8,17,17,10,12,10,16])*k,n); s.ekle(P,T,g['c'],g['m'])
    for y,b,z,ren in((286,20,.0022,(P_AC,P_OR,P_KO)),(222,24,.0030,(hx('f3e8ff'),hx('cdb4f5'),hx('a07cdc'))),(370,11,.0042,(P_AC,P_OR,P_KO))): K=np.array([(0,-1.25),(.72,0),(0,1.25),(-.72,0)])*b*k; M=yer(c(y,z)); tasEkle(s,K,b*k*.5,*ren,mat=M,seed=y,ara=1); P,T,_=boru(np.c_[K,np.zeros(4)]*1.12,b*k*.16,max(4,n-2),kapali=True,yukari=(0,0,1)); s.ekle(P,T,g['c'],g['m'],aci=30,mat=M)
    iksir(s,c(216,-.0002),(0,1,0),166*k,43*k,M_AC,M_OR,M_KO,bas=.48,dip=.70,seed=5)
    for y in(1,-1): Y=crom([c(262),c(228,.001)+V(y*30*k,0,0),c(205,.001)+V(y*52*k,0,0),c(183,.001)+V(y*80*k,0,0)],max(3,int(8*m))); P,T,_=boru(Y,np.interp(np.linspace(0,1,len(Y)),[0,.55,1],[12,17,2])*k,n,yukari=(0,0,1),yassi=.7); s.ekle(P,T,g['c'],g['m'],aci=80)
    # sallanan damla inci (sal: menteşe altında ağırlık)
    y0=684; w=lambda P:np.c_[np.clip((c(y0)[1]-P[:,1])/(100*k),0,1),np.zeros((len(P),3))]
    P,T,_=boru(np.c_[cos(np.arange(8)*TAU/8)*10*k,sin(np.arange(8)*TAU/8)*10*k+c(y0)[1],np.full(8,.0012)],3*k,4,kapali=True); s.ekle(P,T,g['c'],g['m'],sal=w(P)); P,T=donel(np.array([(0,-36),(20,-30),(31,-10),(29,8),(16,28),(7,40),(6,48),(0,49)])*k,[6,8,12,16][ayr]); P=P+c(745,.0012); s.ekle(P,T,INCI['c'],INCI['m'],sal=w(P))
    for i,p in enumerate(s.P):
        s.dokula2(uv,i,w=(np.abs(p[:,0]/R0)<1.45)*1.)
    s.P=[buk(p) for p in s.P]; return s
KUTU=(95,30,1580,830)
def uv(P):
    f=np.clip(P[:,0]/R0,-1.5,1.5); x=838-735*sin(f); y=HB((838-x)/735)-P[:,1]/k; return np.c_[(x-KUTU[0])/(KUTU[2]-KUTU[0]),(y-KUTU[1])/(KUTU[3]-KUTU[1])]
if __name__=='__main__': doku(sys.argv[2]+'/tac.png',KUTU,1024,sys.argv[1]+'/tac_kelebek.webp'); yaz(ciz(2),sys.argv[1]+'/tac_kelebek.bin',uv=True,bilgi=dict(doku=1),L=((.45,.006),(.16,.03),(.05,.09)))

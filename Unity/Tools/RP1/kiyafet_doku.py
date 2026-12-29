# RP100 kıyafeti, kaynak resim: [görsel | aksesuarsız ön | arka | bot yanı] yan yana. Aksesuarlar ayrı 3B parça olduğu için altlarındaki kumaş temizlenir.
import numpy as np, cv2; from PIL import Image, ImageDraw; from scipy import ndimage as nd
EN,BOY=1024,1536
def polim(L,g=0):
    I=Image.new('L',(EN,BOY)); d=ImageDraw.Draw(I)
    for p in L: d.polygon([tuple(q) for q in (p if len(p)!=4 or hasattr(p[0],'__len__') else [(p[0],p[1]),(p[2],p[1]),(p[2],p[3]),(p[0],p[3])])],fill=255)
    m=np.asarray(I)>0; return nd.binary_dilation(m,iterations=g) if g else m
def doldur(A,ok): # itme-çekme: bilinmeyen yer çevredeki kumaşın renginden yumuşak dolar
    r=np.zeros_like(A); w=np.zeros(A.shape[:2]); 
    for s in(3,8,20,48,120,300):
        g=cv2.GaussianBlur(ok.astype(np.float32),(0,0),s); c=np.stack([cv2.GaussianBlur((A[...,k]*ok).astype(np.float32),(0,0),s) for k in range(3)],-1); a=np.clip(g*6,0,1)*(1-w); r+=c/np.maximum(g,1e-6)[...,None]*a[...,None]; w+=a
    return np.where(ok[...,None],A,r/np.maximum(w,1e-6)[...,None])
def dokuma(A,k,m): # kumaş ipliği: görseldeki balıksırtı dokunun aynısı ince desen
    y,x=np.mgrid[:BOY,:EN]; r=np.random.default_rng(5); n=cv2.GaussianBlur(r.normal(0,1,(BOY,EN)).astype(np.float32),(0,0),1.1); n/=n.std(); t=5*np.sin((x*.9+y*1.7)*1.15)*np.sin((x*.9-y*1.7)*1.15)+3.2*n; return (t*m)[...,None]
AKS=[[(400,98),(414,104),(397,170),(388,264),(368,264),(372,180)],[(610,104),(624,100),(652,170),(653,264),(636,264),(630,170)],(558,150,636,214),(672,210,746,320),[(634,308),(700,286),(704,328),(643,350)],
 (336,403,407,512),(404,455,464,626),[(446,452),(395,472),(335,545),(295,620),(270,780),(322,735),(340,640),(372,565),(430,500)],[(567,380),(600,380),(618,560),(660,700),(640,740),(608,720),(585,560)],(598,515,702,658),[(500,634),(612,598),(628,646),(512,678)],[(512,716),(660,676),(662,720),(524,756)],(632,664,702,822),(308,638,407,814),
 [(326,868),(350,866),(368,838),(432,838),(448,880),(446,945),(412,990),(348,980),(345,936),(326,930)],[(548,892),(572,878),(588,838),(646,838),(664,872),(668,935),(652,990),(603,990),(572,945),(550,938)],(284,948,346,1050),[(650,952),(672,958),(696,1030),(692,1098),(652,1098)],(276,1244,396,1300),(570,1244,684,1292),(468,404,555,466)]
def kaynak(ref,yol):
    A=np.asarray(Image.open(ref).convert('RGB')).astype(float); L=A.max(2); m=np.full((BOY,EN),cv2.GC_PR_BGD,np.uint8); m[L>120]=cv2.GC_PR_FGD; m[L>175]=cv2.GC_FGD; m[:15]=0; m[:,:190]=0; m[:,830:]=0; m[1475:]=0; m[L<62]=0
    b=np.zeros((1,65)); f=np.zeros((1,65)); cv2.grabCut(A.astype(np.uint8)[...,::-1].copy(),m,None,b,f,4,cv2.GC_INIT_WITH_MASK); M=nd.binary_closing(nd.binary_opening((m==1)|(m==3)),iterations=2); IZ=polim([(400,150,610,560),(360,600,470,830),(545,600,640,820),(310,1200,360,1390),(610,1200,660,1390)]); M0=M; M=nd.binary_erosion(M0,iterations=5)|IZ; MF=nd.binary_erosion(M0,iterations=10)|IZ
    O=doldur(A,M); a=polim(AKS,2); KB=np.ones(M.shape,bool); q=np.asarray(A,float); KB[455:660]=(q[455:660,:,2]>q[455:660,:,0]-6); KB[455:660,:285]=KB[455:660,730:]=True; bl=np.zeros(M.shape,bool); bl[458:,300:715]=True; F=doldur(A,MF&~a&~bl); F2=doldur(A,MF&~a&KB&bl); F[bl]=F2[bl]; # pantolon kendi renginden dolar, kemerin ve kolun pembesi bulaşmaz
    F+=dokuma(A,(415,560,485,640),a&(np.mgrid[:BOY,:EN][0]>400))*.8+dokuma(A,(560,215,610,262),a&(np.mgrid[:BOY,:EN][0]<=400))*.8
    # hood altında kalan omuz ve sırt: ceket kumaşı
    y,x=np.mgrid[:BOY,:EN]; c=polim([[(330,60),(690,60),(690,118),(640,128),(640,150),(620,190),(612,262),(598,345),(422,345),(408,262),(400,190),(380,150),(380,128),(330,118)]]); et=polim([(436,345,592,402)]); fl=polim([(478,455,552,625)])
    kum=A[212:300,560:592].reshape(-1,3).mean(0); B=F.copy(); s=1.04-.26*np.clip((y-120)/230,0,1)-.20*(np.abs(x-510)/125)**2; g=cv2.GaussianBlur(c.astype(np.float32),(0,0),4)[...,None]; B=B*(1-g)+kum*s[...,None]*g+dokuma(A,(560,215,592,262),c)
    e2=A[352:384,592:622].reshape(-1,3).mean(0); g=cv2.GaussianBlur(et.astype(np.float32),(0,0),2)[...,None]; B=B*(1-g)+e2*(1.05-.2*np.clip((y-360)/40,0,1))[...,None]*g; B[343:346,395:628]*=.62
    B=np.where(fl[...,None],doldur(B,~fl)+dokuma(A,(415,560,485,640),fl)*.8,B); d=np.exp(-((x-508)/1.6)**2)*((y>455)&(y<640)); B*=1-.45*d[...,None]
    gz=cv2.GaussianBlur(polim([(330,60,690,122)]).astype(np.float32),(0,0),4)[...,None]; F=F*(1-gz)+kum*gz
    # bot yanı: x = boyca yer (−110…210), y = görselle aynı
    q=3; I=Image.new('RGB',(512*q,300*q),(214,120,168)); dr=ImageDraw.Draw(I); X=lambda f:(f+110)*1.6*q; Y=lambda v:(v-1190)*q; P=lambda L,c:dr.polygon([(X(a),Y(b)) for a,b in L],fill=c); KR,PE,LA,KO,CI=(226,208,208),(206,98,152),(168,128,186),(176,66,122),(120,70,96)
    P([(-110,1190),(60,1190),(60,1300),(-110,1300)],PE); P([(-10,1190),(70,1190),(70,1330),(110,1372),(60,1392),(-2,1330)],KR); P([(-90,1330),(-45,1318),(-20,1405),(-95,1405)],KO); P([(-46,1318),(-6,1330),(40,1405),(-20,1405)],LA); P([(-52,1300),(-40,1300),(-8,1408),(-24,1408)],KR); P([(40,1392),(96,1366),(135,1392),(120,1412),(30,1412)],PE); P([(118,1392),(138,1388),(210,1400),(210,1440),(112,1440)],KR)
    for L in([(-10,1190),(-2,1330),(60,1392)],[(-46,1318),(-20,1405)],[(118,1392),(112,1420)],[(-52,1300),(-24,1408)],[(-40,1300),(-8,1408)]): dr.line([(X(a),Y(b)) for a,b in L],fill=CI,width=3)
    dr.rectangle([X(-110),Y(1404),X(210),Y(1440)],fill=KR); dr.line([(X(-110),Y(1421)),(X(210),Y(1421))],fill=(170,140,150),width=4); dr.rectangle([X(-110),Y(1439),X(210),Y(1490)],fill=(214,108,160))
    for v in(1290,1312,1334,1356): dr.ellipse([X(44+(v-1290)*.45)-9,Y(v)-9,X(44+(v-1290)*.45)+9,Y(v)+9],fill=(214,140,110))
    I=np.asarray(I.resize((512,300),Image.LANCZOS)).astype(float); yy=np.mgrid[:300,:512][0]/300; I=I*(1.02-.18*yy)[...,None]+np.random.default_rng(2).normal(0,4,(300,512,1)); YN=np.full((BOY,512,3),200.); YN[1190:1490]=I
    H=np.clip(np.concatenate([O,F,B,YN],1),0,255).astype(np.uint8); Image.fromarray(H).save(yol); return H
if __name__=='__main__': import sys; H=kaynak(sys.argv[1],sys.argv[2]); Image.fromarray(H).resize((1792,768)).save(sys.argv[3],quality=88)

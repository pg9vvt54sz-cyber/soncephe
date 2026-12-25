# yeni askerin dokusu: kamuflaj deseni atılır, gerçek kıvrım/dikiş kabartması ve gölgesi kalır; haki yün, dolak, postal, deri, bez, çelik
import sys; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v57/kar')
from asker56 import *
from raster import *
from scipy.ndimage import gaussian_filter as gf, zoom
N=2048; NB=1400
tga=lambda a:np.asarray(Image.open(D+'rb/sm022_'+a+'.tga').convert('RGB')).astype(np.float32)/255
def kucult(I,w,h): return np.asarray(Image.fromarray((I.clip(0,1)*255).round().astype('u1')).resize((w,h),Image.LANCZOS)).astype(np.float32)/255
def main():
    g,s,ad=pickle.load(open(D+'kur.pkl','rb')); J=g.J
    X=np.zeros((N,N,3),np.float32)+.3; NR=np.zeros((N,N,3),np.float32); NR[...]=(.5,.5,1)
    # ---- gövde
    C=kucult(tga('body_color_acu'),NB,NB); M=kucult(tga('body_normal'),NB,NB); m=M*2-1; yy,xx=np.mgrid[0:NB,0:NB]; U=xx/NB; V=yy/NB
    b=g.mt==0; Tb=g.T[b[g.T].all(1)]; deg=np.hstack([g.P,g.W]); F,Z=raster(g.uv/R_G,Tb,deg,Tb,NB); i=np.flatnonzero(Z.ravel()); f=F.reshape(-1,F.shape[-1])[i].astype(float); p=f[:,:3]; w=f[:,3:]; x,y,z=p.T
    sm=lambda q:w[:,[j for j,a in enumerate(ad) if q(a)]].sum(1); on=sm(lambda a:'LowerArm' in a); el=sm(lambda a:any(k in a for k in('Hand','Thumb','Index','Middle','Ring','Pinky'))); kol=on+el+sm(lambda a:'UpperArm' in a)
    # armalar, isimlikler, bayrak: kabartması düzlenir
    def kut(a,bx,c,d,e=.006): return ys(a-e,a+e,U)*ys(-c-e,-c+e,-U)*ys(bx-e,bx+e,V)*ys(-d-e,-d+e,-V)
    yama=np.zeros((NB,NB))
    for r in((.139,.498,.216,.630),(.784,.498,.872,.630),(.484,.582,.524,.624),(.392,.545,.458,.570),(.545,.545,.612,.570)): yama=np.maximum(yama,kut(*r))
    m2=np.stack([gf(m[...,k],14) for k in range(3)],-1); m=m*(1-yama[...,None])+m2*yama[...,None]; m/=np.linalg.norm(m,axis=2,keepdims=True)
    L=C@np.array([.3,.59,.11],np.float32); Lm=gf(np.where(Z,L,0),16)/np.maximum(gf(Z.astype(np.float32),16),.05); sh=np.clip(Lm/np.median(Lm[Z]),.55,1.18)**.85  # geniş gölge
    # kamuflaj parça boyundan ince karanlık çizgiler (dikiş, cep ağzı): kabartma eğiminden
    diverj=gf(np.gradient(m[...,0],axis=1)-np.gradient(m[...,1],axis=0)*(-1),1.0); egim=gf(1-m[...,2],1.2); oyuk=np.clip(diverj*4.2,-1,1); fold=1-.55*np.clip(egim*1.8,0,.75)+.16*oyuk
    fold=fold*(1+.16*m[...,1]*np.where(V>.41,1,0)+0)
    H=lambda a:a.reshape(-1)[i]
    f1,f2,f3=fbm(p,16,1,4),fbm(p,70,2,3),fbm(p,380,3,2); HAKI,PAN,TOZ,DOL=srgb(0x93824f),srgb(0x85764a),srgb(0xb59f76),srgb(0x7c7450)
    bel=g.bel; one=(y>bel-.075)&(sm(lambda a:'Leg' in a)<.45)|(kol>.5)|((U.reshape(-1)[i]>.33)&(U.reshape(-1)[i]<.67)&(V.reshape(-1)[i]<.86)); dz=J['Left_LowerLeg'][1]; R=np.where(one[:,None],HAKI,PAN)
    ton=(.95+.16*(f1-.5)+.16*(f2-.5)+.20*(f3-.5))*H(sh)*H(fold); dok=np.sin(x*2100+y*700)*np.sin(y*2100-x*500); ton=ton*(1+.045*dok)
    dl=(y<dz-.010)&(kol<.2); ax_=np.where(x>0,J['Left_LowerLeg'][0],J['Right_LowerLeg'][0]); zc=np.interp(y,[J['Left_Foot'][1],dz],[J['Left_Foot'][2],J['Left_LowerLeg'][2]]); th=np.arctan2(x-ax_,z-zc)/(2*np.pi); fz=(y/.0225+np.sign(x)*th+.03*np.sin(th*12+y*50))%1
    dk=(.62+.44*ys(0,.16,fz))*(1.04-.16*fz); ton=np.where(dl,(.96+.2*(f2-.5)+.2*(f3-.5))*dk*(.62+.38*H(sh)),ton); R=np.where(dl[:,None],DOL,R)
    # düğmeler: ön ortada, pirinç
    parl=np.zeros(len(p)); 
    for k in range(6):
        r=np.hypot(x-.001,y-(bel+.026+k*.0335)); q=(r<.0050)&(z>0)&(kol<.3)&(y>bel); parl=np.maximum(parl,q*(1.15-.35*(r/.0050)**2))
    toz=np.clip(ys(.55,.82,fbm(p,10,21,4))*.30+ys(dz+.04,dz-.03,y)*.22*(kol<.2)*fbm(p,30,22,3)*1.5,0,.5); R=R*(1-toz[:,None])+TOZ*toz[:,None]; Q=R*ton[:,None]; e=parl>0; Q[e]=srgb(0xc79a45)*parl[e][:,None]
    G_=np.zeros((NB*NB,3)); G_[i]=Q; G_=yay(G_.reshape(NB,NB,3),Z)
    # ten ve postal kendi rengiyle
    ten=((V>.848)&((U<.232)|(U>.768))); ten2=ys(.842,.852,V)*(((U<.232)|(U>.768))&(V>.835)); G_=G_*(1-ten2[...,None])+C*np.array([.93,.90,.86])*ten2[...,None]*(1-.0)
    bt=(((U>.205)&(U<.392))|((U>.608)&(U<.795)))&(V>.725)&~ten; T3=np.zeros((NB*NB)); T3[i]=(sm(lambda a:'Foot' in a or 'Toes' in a)>.5)&(kol<.1); bt=(yay(T3.reshape(NB,NB,1),Z)[...,0]>.5)&bt; Lb=L/np.median(L[bt&Z]); pos=srgb(0x5a3c25)*np.clip(.55+.5*Lb,.3,1.35)[...,None]; bk=gf(bt.astype(np.float32),1.0)[...,None]; G_=G_*(1-bk)+pos*bk
    # kol bayrağı (al bayrak: 3:2, ay-yıldız ölçüleri yasadaki oranlarla), iki kolda
    def bayrak(cx,cy,G,ac,I):
        c,s_=np.cos(ac),np.sin(ac); dx=(U-cx)*c+(V-cy)*s_; dy=-(U-cx)*s_+(V-cy)*c; a=dx/G+.75; bq=dy/G; ic=(np.abs(bq)<.5)&(a>0)&(a<1.5); r1=np.hypot(a-.5,bq)<.25; r2=np.hypot(a-.5625,bq)<.2; ay=r1&~r2; sx=a-(.5625-.2+1/3+.125); an=np.arctan2(bq,-sx); rr=np.hypot(sx,bq); k=np.pi/5; q=(an+k)%(2*k)-k; yl=rr*np.cos(q)<.125*np.cos(2*k)/1.0; 
        # beş köşeli yıldız: köşe yarıçapı .125, iç yarıçap .0477
        q2=np.abs(q)/k; ri=.0477;ro=.125; A1=np.array([ro,0]);B1=np.array([ri*np.cos(k),ri*np.sin(k)]); px,py=rr*np.cos(np.abs(q)),rr*np.sin(np.abs(q)); d=(B1[0]-A1[0])*(py-A1[1])-(B1[1]-A1[1])*(px-A1[0]); yl=d>0
        ken=(np.abs(bq)<.53)&(a>-.03)&(a<1.53)&~ic; k_=np.clip(sh*fold,.55,1.15)[...,None]; I=np.where(ic[...,None],np.where((ay|yl)[...,None],srgb(0xf3efe6),srgb(0xc8202a))*k_,I); return np.where(ken[...,None],srgb(0x5c5133)*k_,I)
    G_=bayrak(.176,.532,.0425,.09,G_); G_=bayrak(.826,.532,.0425,-.09,G_)
    X[:NB,:NB]=G_; k=np.clip(1-ys(.0,.5,yama)*.0,0,1); m[...,:2]*=1.15
    # dolak kabartması
    dd=np.zeros(NB*NB); dd[i]=np.where(dl,.9*(ys(0,.16,fz)-.6*fz),0); gd=np.gradient(gf(dd.reshape(NB,NB),.8)); dlm=np.zeros(NB*NB); dlm[i]=dl; dlm=gf(dlm.reshape(NB,NB),1.5)[...,None]; nd=np.dstack([-gd[1]*2.2,gd[0]*2.2,np.ones((NB,NB))]); nd/=np.linalg.norm(nd,axis=2,keepdims=True); m=m*(1-dlm)+nd*dlm; m/=np.linalg.norm(m,axis=2,keepdims=True); NR[:NB,:NB]=m*.5+.5
    # ---- yüz ve göz
    hC,hM=tga('head_color_acu'),tga('head_normal'); W_=int(round(.4727*N)); hc=kucult(hC,W_,W_); hm=kucult(hM,W_,W_); h=N-NB; hc=np.clip((hc-.5)*1.06+.5,0,1)*np.array([1.0,.965,.92]); X[NB:,:W_]=hc[:h]; NR[NB:,:W_]=hm[:h]
    x0=int(round(.4740*N)); y0=NB; q0=int(round(.6260*W_)); ew=int(.325*W_); eh=W_-q0; X[y0:y0+eh,x0:x0+ew]=kucult(hC,W_,W_)[q0:,:ew][:N-y0]*1.12; NR[y0:y0+eh,x0:x0+ew]=hm[q0:,:ew][:N-y0]
    # ---- teçhizat bölgeleri (2B)
    fb=lambda q,s,f,t,o=3:fbm(q,f,t,o).reshape(s)
    def alan(r,f,par=1):
        a0,b0,a1,b1=[int(round(v*N)) for v in r]; h_,wd=b1-b0,a1-a0; yy,xx=np.mgrid[0:h_,0:wd]; u=(xx+.5)/wd; v=(yy+.5)/h_; q=np.stack([xx/1100.,yy/1100.,np.full(xx.shape,r[0]*3)],-1).reshape(-1,3); c,Hh=f(u,v,q,(h_,wd)); gy,gx=np.gradient(gf(Hh,.8)); X[b0:b1,a0:a1]=np.clip(c*(1-.45*gy-.25*gx)[...,None].clip(.45,1.5),0,1); n=np.dstack([-gx*1.6,gy*1.6,np.ones_like(gx)]); n/=np.linalg.norm(n,axis=2,keepdims=True); NR[b0:b1,a0:a1]=n*.5+.5
    def bez(renk,katf,koyu=.5,kir=.25):
        def f(u,v,q,s_): a,b_,c=fb(q,s_,14,1),fb(q,s_,50,2),fb(q,s_,300,3,2); K=katf(u,v); t=.95+.26*(a-.5)+.2*(b_-.5)+.2*(c-.5); tz=ys(.5,.8,fb(q,s_,9,9))[...,None]*.3; k=ys(.55,.82,fb(q,s_,13,12))[...,None]*kir; g_=srgb(renk)*t[...,None]*(koyu+(1-koyu)*ys(0,1,K))[...,None]; return (g_*(1-tz)+TOZ*t[...,None]*tz)*(1-k),(K+.4*(b_-.5)+.15*(c-.5))*1.5
        return f
    def deri(renk,kat):
        def f(u,v,q,s_): a,b_,c=fb(q,s_,22,4),fb(q,s_,90,5),fb(q,s_,330,6,2); k=kat(u,v); t=(.92+.4*(a-.5)+.3*(b_-.5)+.22*(c-.5))*k; asn=ys(.58,.8,b_)[...,None]*.3; return srgb(renk)*t[...,None]*(1-asn)+srgb(0xb08a5e)*asn*t[...,None],(k+.3*c)*1.2
        return f
    alan((PAK[0],PAK[1],PAK[0]+.115*(PAK[2]-PAK[0])/.222,PAK[3]),bez(0x7f7148,lambda u,v:np.clip(np.minimum.reduce([u,1-u,v,1-v])*9,0,1)*np.where(np.abs(v-.42)<.012,.2,1)*np.where((np.abs(u-.3)<.045)|(np.abs(u-.7)<.045),.62,1)))
    alan((PAK[0]+.116,PAK[1],PAK[2],PAK[3]),bez(0x9a8c70,lambda u,v:.62+.38*np.sin(v*31)*np.where((np.abs(u-.34)<.025)|(np.abs(u-.66)<.025),0,1)-np.where((np.abs(u-.34)<.025)|(np.abs(u-.66)<.025),.55,0)))
    alan(DER,deri(0x7a4c28,lambda u,v:np.where((v<.27)&((np.minimum(v%.27,.27-v%.27))<.02),.6,1)))
    alan((DER[0],DER[1]+.044,DER[0]+.053,DER[1]+.106),deri(0x7e5029,lambda u,v:np.clip(np.minimum.reduce([u,1-u,v,1-v])*8,.45,1)*np.where(np.abs(v-.52-.10*(1-np.abs(u-.5)*2))<.02,.45,1)*np.where(np.hypot(u-.5,(v-.68))<.055,1.9,1)))
    alan((MAT[0],MAT[1],MAT[2],MAT[1]+.021),bez(0x9c8c62,lambda u,v:np.clip(np.minimum(v,1-v)*6,.2,1)))
    alan((MAT[0]+.001,MAT[1]+.022,MAT[0]+.067,MAT[3]),bez(0x978758,lambda u,v:np.clip(np.minimum.reduce([u,1-u,v,1-v])*9,.1,1)*np.where(np.abs(v-.45)<.012,.2,1)))
    alan((MAT[0]+.069,MAT[1]+.022,MAT[2],MAT[1]+.068),bez(0x6b6549,lambda u,v:np.clip((.5-np.hypot(u-.5,v-.5))*7,.2,1)))
    duz=lambda c,b_:(lambda u,v,q,s_:(srgb(c)*(.9+.3*(fb(q,s_,200,3)-.5)+b_*np.sin(v*40)*.12)[...,None],np.zeros(s_)))
    alan((YAK[0]+.060,YAK[1],YAK[0]+.091,YAK[1]+.014),duz(0xb0291f,1)); alan((YAK[0]+.092,YAK[1],YAK[0]+.118,YAK[1]+.030),duz(0xc7a553,3)); alan((YAK[0]+.092,YAK[1]+.031,YAK[0]+.151,YAK[1]+.061),lambda u,v,q,s_:(np.where((np.abs(v-.5)>.36)[...,None],srgb(0xb0291f),srgb(0xc7a553)*(.85+.25*np.sin((u*30+v*6)*3)[...,None])),np.zeros(s_))); alan((YAK[0]+.119,YAK[1],YAK[0]+.151,YAK[1]+.031),lambda u,v,q,s_:(srgb(0xc09a4c)*(.7+.4*np.clip(np.minimum.reduce([u,1-u,v,1-v])*7,0,1))[...,None],np.clip(np.minimum.reduce([u,1-u,v,1-v])*7,0,1)))
    alan(KAY,deri(0x6a4224,lambda u,v:np.clip(np.minimum(v,1-v)*6,.5,1)))
    # miğfer: mat haki boya, kenar bandı, ince çizik; önde küçük pirinç ay-yıldız
    def celik(u,v,q,s_):
        ii=2*np.pi*u; q=np.stack([np.sin(ii)*.35,v*.35,np.cos(ii)*.35],-1).reshape(-1,3); a,b_,c=fb(q,s_,9,31),fb(q,s_,42,32),fb(q,s_,260,33,2); R=srgb(0x7d7444)*(.98+.22*(a-.5)+.16*(b_-.5)+.12*(c-.5))[...,None]; R=R*(.82+.18*ys(.99,.7,v))[...,None]; ken=ys(.905,.93,v)*ys(-.985,-.96,-v); R=R*(1-.22*ken[...,None]); as_=ys(.66,.80,b_)*ys(.80,.93,v)*.5; R=R*(1-as_[...,None])+srgb(0xa79c84)*as_[...,None]; tz=ys(.52,.8,fb(q,s_,14,35))[...,None]*.18; R=R*(1-tz)+TOZ*tz
        W1=(KAS[2]-KAS[0])*N; H1=(KAS[3]-KAS[1])*N; sx=((u+.5)%1-.5)*.40; sy=(.62-v)*.115/.62*1.0; sx2=sx/.0135; sy2=(sy-.018)/.0135; r1=np.hypot(sx2+.25,sy2)<.62; r2=np.hypot(sx2+.08,sy2)<.50; ay=r1&~r2; rr=np.hypot(sx2-.48,sy2); an=np.arctan2(sy2,-(sx2-.48)); k=np.pi/5; qn=np.abs((an+k)%(2*k)-k); px,py=rr*np.cos(qn),rr*np.sin(qn); ro,ri=.32,.122; d=(ri*np.cos(k)-ro)*py-(ri*np.sin(k))*(px-ro); e=ay|(d>0); R=np.where(e[...,None],srgb(0xe2bd62)*(.95+.1*c)[...,None],R); return R,(e*1.2+ .10*c+.8*ken)
    alan(KAS,celik)
    I=Image.fromarray((X.clip(0,1)*255).round().astype('u1')); I.save(D+'renk.png'); Image.fromarray((NR.clip(0,1)*255).round().astype('u1')).save(D+'nor.png')
main()

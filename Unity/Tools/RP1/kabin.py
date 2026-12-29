# Pembe Kraliçe Cabrio: iç mekân, ön cam, aynalar, takla halkaları, kaput tacı, jantlar, direksiyon (cabrio.py çağırır)
from rpm import *; from PIL import Image,ImageDraw,ImageFilter
def tacCiz(d,cx,cy,w,renk,kal,b=.52):
    X=lambda x,y:(cx+x*w,cy-y*w*b); L=lambda P:d.line([X(*q) for q in crom(P,40)],fill=renk,width=kal,joint='curve')
    L([(-.40,-.30),(0,-.36),(.40,-.30)]); L([(-.38,-.20),(0,-.26),(.38,-.20)])
    for x,h,g in((-.36,.12,-.14),(-.17,.24,-.06),(0,.34,0),(.17,.24,.06),(.36,.12,.14)):
        for e in(-1,1): L([(x*.8,-.22),(x+e*.085+g*.3,h*.35),(x+g*.6,h)])
        q=X(x+g*.6,h+.05); r=kal*1.5; d.ellipse([q[0]-r,q[1]-r,q[0]+r,q[1]+r],fill=renk)
def koltukDoku(B=520):
    """koltuk yüzü: krem deri, pembe baklava dikiş, taç işlemesi (görseldeki koltuk). x: en, y: yukarıdan aşağı"""
    k=2; n=B*k; y,x=np.mgrid[0:n,0:n]/n; sx=x*2-1; t=1-y; a=np.ones((n,n,3))*hx('ecd6c8'); a*=(1-.16*np.clip((np.abs(sx)-.55)/.45,0,1)**2)[...,None]; a*=(1+.05*cos(sx*5))[...,None]
    ust=.70-.12*np.abs(sx/.52)**3; pem=(np.abs(sx)<.52-.05*np.clip(t-.35,0,1))&(t<ust); q=np.minimum(np.abs(((sx*.27+t*.40)/.062)%1-.5),np.abs(((sx*.27-t*.40)/.062)%1-.5)); kab=np.clip((.5-q)/.5,0,1); diki=np.clip(1-np.minimum(np.abs((((sx*.27+t*.40)/.062)+.5)%1-.5),np.abs((((sx*.27-t*.40)/.062)+.5)%1-.5))/.09,0,1)
    p=np.ones((n,n,3))*hx('dd8492'); p=p*(1.05-.34*diki**1.5)[...,None]; is_=np.clip(np.sin(((sx*.27+t*.40)/.062)*TAU/1)*.0+(.5-diki)*.12,0,1); p+=is_[...,None]*.5; a[pem]=p[pem]
    im=Image.fromarray((np.clip(a,0,1)*255).astype(np.uint8)); d=ImageDraw.Draw(im); K=[(sx_,t_) for t_ in(0,) for sx_ in(-.52,)]; T=np.linspace(-1,1,60); yay=[((.52*u+1)/2*n,(1-(.70-.12*abs(u)**3))*n) for u in T]; kn=[(( -.52+1)/2*n,n)]+yay+[((.52+1)/2*n,n)]; d.line(kn,fill=(150,82,84),width=5*k,joint='curve'); d.line([(a_,b_-7*k) for a_,b_ in kn],fill=(250,236,226),width=2*k); d.line([(a_,b_+6*k) for a_,b_ in kn],fill=(236,150,160),width=2*k)
    for e in(-1,1): L=[((e*u+1)/2*n,(1-t_)*n) for u,t_ in crom([(.80,0),(.80,.30),(.76,.56),(.62,.70),(.56,.78)],50)]; d.line(L,fill=(178,148,136),width=3*k); L=L[::3]; [d.line([L[i],((L[i][0]+L[i+1][0])/2,(L[i][1]+L[i+1][1])/2)],fill=(204,130,112),width=2*k) for i in range(len(L)-1)]
    tacCiz(d,n*.5+2*k,n*.150+3*k,n*.52,(120,58,46),6*k); tacCiz(d,n*.5,n*.150,n*.52,(196,120,94),5*k); tacCiz(d,n*.5-1*k,n*.150-1*k,n*.52,(236,176,148),2*k); return im.filter(ImageFilter.GaussianBlur(.8)).resize((B,B),3)
def kur(G):
    globals().update({k:v for k,v in G.items() if not k.startswith('__')}); ek=Mod('ek'); RSM=__import__('tempfile').gettempdir()+'/cabrio_ref.png'
    im=Image.new('RGB',(IW,REFH)); im.paste(Image.open(sys.argv[2]+'/araba.png').convert('RGB'),(0,0)); im.paste(koltukDoku(),(0,IH)); im.save(RSM)
    # ---- küvet: kenar, kapı içi, taban
    A=esit(ACK,90); q=xz(A); P0=yP(q); P0[[0,-1],0]=0; N0=yN(q); t=nrm(np.gradient(P0*[1,0,1],axis=0)); ic=np.cross(t,V(0,1,0)); ic*=np.sign((ic*(V(0,0,0)-P0*[1,0,1]+[0,0,0])).sum()); m=len(A)
    R_=[(0,0,None),(.012,.004,None),(.022,-.006,None),(.040,-.030,None),(.046,-.10,None),(.040,0,.66),(.052,0,.60),(.060,0,.33)]; P=[];C=[]
    for (a,b,y),c in zip(R_,(DERI,DERI,DERI,DERI,DERI,DERI,DERK,DERK)): p=P0+ic*a+V(0,1,0)*b; p[:,1]=p[:,1] if y is None else y; p[[0,-1],0]=0; p[:,0]=np.maximum(p[:,0],0); P.append(p); C.append(np.broadcast_to(c['c'],(m,3)))
    p=P[-1].copy(); p[:,0]=0; P.append(p); C.append(np.broadcast_to(ZEM['c'],(m,3))); P=np.concatenate(P); C=np.concatenate(C); T=[]; i=np.arange(m-1)
    for r in range(len(R_)): a=r*m; b=a+m; T+=[np.stack([a+i,b+i+1,b+i],1),np.stack([a+i,a+i+1,b+i+1],1)]
    T=np.concatenate(T); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); o=V(.0,.75,0)-P[T].mean(1); T=T if (f*o).sum()>0 else T[:,::-1]; ko(P,T,dict(c=C,m=DERI['m']),40)
    L=P0+N0*.003; w=np.interp(np.arange(m),[0,30,34,62,72,89],[.0095,.0095,.0055,.0055,.013,.016]); P,T,_=boru(L,w,8,yukari=N0,yassi=.7); ko(P,T,BAK,80)
    # ---- ön konsol (yarım, x: 0 → kenar)
    X=np.linspace(0,.665,26); zf=np.interp(X,A[:40,0],A[:40,1])-.035; ks=[(0,.862),(-.10,.895),(-.22,.900),(-.32,.878),(-.365,.835),(-.350,.780),(-.30,.735),(-.315,.700),(-.26,.60),(-.10,.55)]; O=np.array([[ (x,y-.02*(x/.665)**2,z+dz*(1-.25*(x/.665)**2)) for dz,y in ks] for x,z in zip(X,zf)]); n=len(ks); i,j=[a.ravel() for a in np.meshgrid(np.arange(25),np.arange(n-1),indexing='ij')]; a=i*n+j; T=np.concatenate([np.stack([a,a+n,a+n+1],1),np.stack([a,a+n+1,a+1],1)]); P=O.reshape(-1,3); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); T=T if (f*(P[T].mean(1)-V(0,.78,.72)*[0,1,1]-P[T].mean(1)*[1,0,0])).sum()>0 else T[:,::-1]; c=np.tile(np.array([hx('c9687f')]*5+[hx('a44e66')]*2+[DERK['c']]*3),(26,1)); ko(P,T,dict(c=c,m=DERI['m']),45)
    Y=O[:,5]+V(0,-.004,-.004); P,T,_=boru(Y,.006,6); ko(P,T,BAK,80)
    for x in(.55,): P,T,_=boru([(x-.05,.80,.0),(x+.05,.795,0)],.02,8); 
    ko(*donel([(0,.0),(.036,0),(.040,.010),(.030,.014),(.028,.006),(0,.006)],18),BAK,30,yer((.565,.800,np.interp(.565,X,zf)-.292),(1,0,0),(0,.25,-1)))
    # ---- orta konsol
    z=np.linspace(.50,-.80,22); yt=.565+.03*ss(.2,-.2,z)+.10*ss(-.55,-.80,z); K=[(0,.0),(.075,0),(.092,-.012),(.098,-.035),(.104,-.25)]; O=np.array([[(x,y+dy,zz) for x,dy in K] for zz,y in zip(z,yt)]); P=O.reshape(-1,3); n=5; i,j=[a.ravel() for a in np.meshgrid(np.arange(21),np.arange(4),indexing='ij')]; a=i*n+j; T=np.concatenate([np.stack([a,a+n+1,a+n],1),np.stack([a,a+1,a+n+1],1)]); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); T=T if f[:,1].sum()>0 else T[:,::-1]; ko(P,T,dict(c=np.tile(np.array([DERI['c']]*3+[DERK['c']]*2),(22,1)),m=DERI['m']),40); P,T,_=boru(O[:,2]+V(.002,.002,0),.004,5); ko(P,T,BAK,80)
    # ---- koltuk
    def yuzey(F,nu,nv,uv):
        a,b=[q.ravel() for q in np.meshgrid(np.linspace(0,1,nv),np.linspace(-1,1,nu),indexing='ij')]; P=F(b,a); i,j=[q.ravel() for q in np.meshgrid(np.arange(nv-1),np.arange(nu-1),indexing='ij')]; e=i*nu+j; T=np.concatenate([np.stack([e,e+1,e+nu+1],1),np.stack([e,e+nu+1,e+nu],1)]); return P,T,uv(b,a)
    KX,YA=.345,np.arctan2(.215,.80); _w=__import__('scipy.interpolate',fromlist=['x']).PchipInterpolator([0,.12,.30,.46,.56,.63,.70,.82,.92,.975,1],[.235,.258,.278,.284,.272,.232,.200,.186,.174,.150,.060]); wt=lambda t:_w(t); ku=lambda sx,t:np.maximum(.040*np.exp(-((np.abs(sx)-.78)/.22)**2)*(1-ss(.50,.66,t)),.018*(1-sx**2)*ss(.62,.74,t))
    def on(sx,t): w=wt(t); q=np.minimum(np.abs((((sx*.27+t*.40)/.062)+.5)%1-.5),np.abs((((sx*.27-t*.40)/.062)+.5)%1-.5)); pm=(np.abs(sx)<.5)&(t<.70-.12*np.abs(sx/.52)**3); d=.050+ku(sx,t)-.050*np.abs(sx)**5+pm*.010*np.clip(q/.25,0,1)-.004*pm; y=t*.83; return np.stack([KX+sx*w,.40+y*cos(YA)+d*sin(YA),-.50-y*sin(YA)+d*cos(YA)],1)
    def ark(sx,t): w=wt(t); d=-.085*(1-np.abs(sx)**4)-.02; y=t*.83; d=d+.005; return np.stack([KX+sx*w,.40+y*cos(YA)+d*sin(YA),-.50-y*sin(YA)+d*cos(YA)],1)
    P,T,uv=yuzey(on,45,64,lambda sx,t:np.c_[(sx*.985+1)/2*520,IH+(1-t*.99)*519]); T=T if np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])[:,2].sum()>0 else T[:,::-1]; resimli(ko(P,T,IMG,60),uv)
    P,T,_=yuzey(ark,15,24,lambda a,b:a); T=T if np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])[:,2].sum()<0 else T[:,::-1]; ko(P,T,DERK,60)
    f=np.linspace(0,1,64); E=np.concatenate([np.c_[-np.ones(64),f],np.c_[np.ones(64),f][::-1]]); a,b=on(E[:,0],E[:,1]),ark(E[:,0],E[:,1]); k=len(E); P=np.concatenate([a,(a+b)/2+(a-V(KX,.8,0)*[1,0,0]-a*[0,1,1])*V(.05,0,0),b]); q=np.arange(k-1); T=np.concatenate([np.concatenate([np.stack([r*k+q,r*k+q+1,(r+1)*k+q+1],1),np.stack([r*k+q,(r+1)*k+q+1,(r+1)*k+q],1)]) for r in(0,1)]); g=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); T=T if (g*(P[T].mean(1)-V(KX,.8,-.6))).sum()>0 else T[:,::-1]; ko(P,T,dict(c=np.concatenate([np.tile(KREM['c'],(k,1)),np.tile(hx('cfae9f'),(k,1)),np.tile(DERK['c'],(k,1))]),m=KREM['m']),60)
    e=np.linspace(-1,1,31); a,b=on(e,np.ones(31)),ark(e,np.ones(31)); P=np.concatenate([a,(a+b)/2+V(0,.012,0)*(1-e[:,None]**2),b]); q=np.arange(30); T=np.concatenate([np.concatenate([np.stack([r*31+q,r*31+q+1,r*31+q+32],1),np.stack([r*31+q,r*31+q+32,r*31+q+31],1)]) for r in(0,1)]); T=T if np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])[:,1].sum()>0 else T[:,::-1]; ko(P,T,KREM,60) # başlığın üstü
    def min_(sx,t): z=-.46+t*.48; w=.250+.02*sin(t*pi); q=np.minimum(np.abs((((sx*.27+t*.40)/.062)+.5)%1-.5),np.abs((((sx*.27-t*.40)/.062)+.5)%1-.5)); return np.stack([KX+sx*w,.485+.035*t+.035*np.exp(-((np.abs(sx)-.8)/.2)**2)-.06*np.abs(sx)**8-.05*np.clip((t-.9)/.1,0,1)**2+(np.abs(sx)<.5)*.008*np.clip(q/.25,0,1),z],1)
    P,T,uv=yuzey(min_,41,40,lambda sx,t:np.c_[(sx*.985+1)/2*520,IH+(1-.02-t*.44)*519]); T=T if np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])[:,1].sum()>0 else T[:,::-1]; resimli(ko(P,T,IMG,60),uv)
    e=np.linspace(-1,1,20); O=np.concatenate([min_(-np.ones(20),np.linspace(0,1,20)),min_(e,np.ones(20)),min_(np.ones(20),np.linspace(1,0,20))]); k=len(O); P=np.concatenate([O,(O-V(KX,0,-.2))*[.94,1,.94]*[1,0,1]+V(KX,.34,-.2)]); q=np.arange(k-1); T=np.concatenate([np.stack([q,q+1,k+q+1],1),np.stack([q,k+q+1,k+q],1)]); g=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); T=T if (g*(P[T].mean(1)-V(KX,.4,-.2))).sum()>0 else T[:,::-1]; ko(P,T,dict(c=hx('cfae9f'),m=KREM['m']),50)
    # ---- takla halkası, koltuk arkası yastık, bakır üçgen
    Y=crom([(.150,.965,-.93),(.165,1.09,-.885),(.230,1.205,-.855),(.350,1.262,-.840),(.460,1.225,-.862),(.535,1.125,-.925),(.590,1.035,-1.03),(.622,.955,-1.16)],46); rr=np.interp(np.linspace(0,1,46),[0,.25,.5,.75,.9,1],[.026,.030,.036,.046,.062,.050]); P,T,_=boru(Y,rr,14,yukari=(0,.25,1),yassi=np.interp(np.linspace(0,1,46),[0,.6,1],[.78,.62,.42])); ko(P,T,BAK,80)
    P,T=kure((0,0,0),1.,30,20); P=np.sign(P)*np.abs(P)**.55; ko(P*[.150,.185,.045]+V(.355,1.015,-.845),T,dict(c=hx('7c3049'),m=DERI['m']),80); P,T=kure((.36,.985,-1.10),(.20,.055,.22),20,10); ko(P,T,BOYA,80)
    K=px(sik([(1255,329),(1290,312),(1330,285),(1353,262),(1354,251),(1338,247),(1312,262),(1290,290)],70)); yama(K,.004,BAK,say=(30,30)); duvar(K,.005,-.004,BAKK); 
    # ---- ön cam: çerçeve (yarım) + cam (bütün, ayrı dosya)
    def isin0(p):
        from scipy.optimize import fsolve; return fsolve(lambda q:izd(np.array([0.,q[0],q[1]]))-np.array(p,float),[1.1,.3])
    ty,tz=isin0((800,214)); print('cam tepe',round(ty,3),round(tz,3)); i=np.flatnonzero(A[:,0]<=.672)[:60]; i=i[i<45]; bs=P0[i]+N0[i]*.008; dk=crom([bs[-1],(.645,.99,.575),(.606,1.075,.430),(.540,1.137,.325),(.445,1.172,.276)],26); us=crom([(.445,1.172,.276),(.30,ty-.034,(tz*.55+.276*.45)),(.15,ty-.006,tz-.012),(0,ty,tz),(-.15,ty-.006,tz-.012)],31)[:25]; us[-1]=(0,ty,tz); F=np.concatenate([bs,dk[1:],us[1:]]); w=np.interp(np.arange(len(F)),[0,len(bs)-4,len(bs)+6,len(F)-14,len(F)-1],[.008,.010,.0155,.0125,.0105]); c=V(0,1.0,.55); P,T,_=boru(F,w,8,yukari=nrm(F-c+V(0,.2,.6)),yassi=.8); ko(P,T,BAK,80)
    cam=Mod('cam'); U=esit(np.concatenate([bs]),30); S1=esit(np.concatenate([dk]),14); S2=esit(us[::-1],30); tt=np.linspace(0,1,14); sn=np.linspace(0,1,30); O=np.zeros((14,30,3))
    for a,t_ in enumerate(tt): e=U*(1-t_)+S2*t_; O[a]=e+(S1[a]-e[-1])*sn[:,None]**2+V(0,.35,1)*(.030*sin(pi*t_)*(1-sn**4))[:,None]
    O[:,0,0]=0; g=np.concatenate([(O*[-1,1,1])[:,::-1][:,:-1],O],1); nu=g.shape[1]; i,j=[a.ravel() for a in np.meshgrid(np.arange(13),np.arange(nu-1),indexing='ij')]; a=i*nu+j; T=np.concatenate([np.stack([a,a+1,a+nu+1],1),np.stack([a,a+nu+1,a+nu],1)]); P=g.reshape(-1,3); T=T if np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])[:,2].sum()>0 else T[:,::-1]; cam.ekle(P,T,hx('2a1236'),(0,.05,0,0),aci=80)
    # koyu cam kenarı (yarım gövdeyle birlikte): camın hemen içinde şerit
    for E,I_ in((O[0],O[1]*.9+O[0]*.1),(O[:,-1],O[:,-2]*.95+O[:,-1]*.05)):
        for sg in(1,-1): P=np.concatenate([E,I_])-V(0,.2,1)*.002*sg; k=len(E); q=np.arange(k-1); T=np.concatenate([np.stack([q,q+1,k+q+1],1),np.stack([q,k+q+1,k+q],1)]); g=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])[:,2].sum(); ko(P,T if g*sg>0 else T[:,::-1],SIY)
    # ---- yan ayna
    P,T=kure((0,0,0),1.,24,16); sx=P[:,0]; P=P*[.135,.066,.075]; P[:,1]*=np.where(P[:,1]<0,.72,1.05); P[:,2]*=np.where(P[:,2]<0,.55,1.15); P[:,1]+=.012*sx; ko(P,T,BAK,80,yer((.868,.955,.455),(1,.02,.12),(0,1,0))); g=yer((.868,.955,.455-.043),(-1,-.02,-.12),(0,1,0)); f=np.arange(24)*TAU/24; ko(*levha(np.c_[.115*cos(f),.050*sin(f)],.004,.001,False),dict(c=hx('54405e'),m=(.9,.08,0,0)),30,g)
    b=yP(px([(925,406)]))[0]; P,T,_=boru(crom([b-V(.01,.006,0),b+V(.03,.02,-.03),(.835,.925,.475),(.85,.94,.465)],14),np.interp(np.arange(14),[0,6,13],[.034,.020,.024]),10,yukari=(0,1,.3),yassi=.6); ko(P,T,BAK,80)
    # ---- ortadaki tekil parçalar (aynalanmaz): taç, amblem, sürücü göstergesi, orta gösterge, vites
    q=xz([(0,1.985)]); n=yN(q)[0]*[0,1,1]; n=nrm(n); p=yP(q)[0]; ta=yer(p+n*.004+V(0,0,0),(1,0,0),nrm(n*.75+V(0,.65,-.10))); W=.098
    ya=lambda a,r,y:V(r*sin(a),y,r*.62*(cos(a)-.35))
    for y0,y1,rr in((0,.010,.0058),(.030,.038,.0048)): Y=np.array([ya(a,W,y0+.010*0) for a in np.linspace(-1.35,1.35,30)]); P,T,_=boru(Y,rr,8,yukari=(0,1,0)); ek.ekle(P,T,hx('eab078'),BAK['m'],d=8,aci=80,mat=ta)
    a=np.linspace(-1.35,1.35,30); P=np.concatenate([[ya(x,W*.985,.002) for x in a],[ya(x,W*.985,.030) for x in a]]); i=np.arange(29); T=np.concatenate([np.stack([i,i+1,i+31],1),np.stack([i,i+31,i+30],1)]); [ek.ekle(P,t_,BAKK['c'],BAKK['m'],d=8,aci=60,mat=ta) for t_ in(T,T[:,::-1])]
    for x in np.linspace(-1.1,1.1,9): P,T=kure(ya(x,W*1.0,.016),(.0055,.0065,.0055),8,6); ek.ekle(P,T,hx('f6cf98'),BAK['m'],d=8,aci=80,mat=ta)
    for x,h,g in((-1.12,.092,-.030),(-.56,.108,-.012),(0,.122,0),(.56,.108,.012),(1.12,.092,.030)):
        for e in(-1,1): Y=crom([ya(x*.92,W,.034),ya(x*.95+e*.27,W*1.05,.058)+V(g*.3,0,0),ya(x+e*.25,W*1.07,h*.74)+V(g*.6,0,0),ya(x,W*1.0,h)+V(g*.8,0,-.004)],16); P,T,_=boru(Y,np.interp(np.arange(16),[0,8,15],[.0046,.0066,.0050]),7); ek.ekle(P,T,hx('eab078'),BAK['m'],d=8,aci=80,mat=ta)
        r=.0085 if x==0 else .0052; P,T=kure(ya(x,W,h)+V(g*.8,r*.6,-.004),r,10,8); ek.ekle(P,T,hx('f6cf98'),BAK['m'],d=8,aci=80,mat=ta)
    for L in([(0,.132,0),(0,.162,0)],[(-.012,.149,0),(.012,.149,0)]): Y=[ya(0,W,0)+V(*l) for l in L]; P,T,_=boru(np.linspace(Y[0],Y[1],4),.0042,6); ek.ekle(P,T,hx('f6cf98'),BAK['m'],d=8,aci=80,mat=ta)
    q=xz([(0,2.19)]); g=yer(yP(q)[0]+nrm(yN(q)[0]*[0,1,1])*.002,(1,0,0),nrm(np.cross(nrm(yN(q)[0]*[0,1,1]),V(1,0,0)))); f=np.arange(26)*TAU/26; P,T,_=boru(np.c_[.016*cos(f),.030*sin(f),0*f],.0022,6,kapali=True); ek.ekle(P,T,BAK['c'],BAK['m'],d=8,aci=80,mat=g)
    P,T=kure((.33,.885,.60),(.165,.060,.13),24,12); ek.ekle(P,T,hx('b85a72'),DERI['m'],aci=80); g=yer((.33,.885,.478),(-1,0,0),(0,1,-.15)); f=np.arange(32)*TAU/32; P,T=levha(np.c_[.125*cos(f),.044*sin(f)],.006,.001,False); ek.ekle(P,T,hx('1b1220'),(0,.2,0,0),aci=30,mat=g)
    for x in(-.055,.055): P,T,_=boru(np.c_[x+.032*cos(f),.032*sin(f),0*f+.008],.0028,6,kapali=True); ek.ekle(P,T,BAK['c'],BAK['m'],d=8,aci=80,mat=g); P,T=levha([(x-.002,0),(x+.002,0),(x+.018,.020),(x+.015,.022)],.009,0,False); ek.ekle(P,T,hx('ff7ad0'),(0,.3,.9,0),aci=30,mat=g)
    g=yer((0,.905,float(zf[0])-.17),(1,0,0),(0,.12,-1)); g[:3,1],g[:3,2]=g[:3,2].copy(),g[:3,1].copy(); g[:3,0]*=-1
    for a,b,c,r in((.115,.075,.0,.0085),(.085,.052,.006,.0055)): P,T,_=boru(np.c_[a*cos(f),0*f+c,b*sin(f)],r,8,kapali=True); ek.ekle(P,T,BAK['c'],BAK['m'],d=8,aci=80,mat=yer((0,.902,float(zf[0])-.17)))
    P,T=donel([(0,.012),(.080,.004)][::-1],32,eks=(1,.62)); ek.ekle(P,T,hx('3a1a38'),(0,.12,.05,.2),aci=60,mat=yer((0,.902,float(zf[0])-.17)))
    P,T,_=boru([(0,.59,.06),(0,.66,.04)],.007,8); ek.ekle(P,T,BAK['c'],BAK['m'],d=8,aci=80); P,T=kure((0,.675,.035),(.020,.022,.020),12,8); ek.ekle(P,T,hx('f05fb8'),(0,.1,.05,.5),aci=60)
    ek.ekle(*donel([(0,0),(.012,0),(.012,.03),(0,.03)],10),BAKK['c'],BAKK['m'],d=8,aci=40,mat=yer((0,.585,.055)))
    # ---- yazma: yarım gövde pişirilir, sonra aynalanır
    out=sys.argv[1]; from pisir import pisir; D=pisir(s,out+'/cabrio_govde.webp',hedef=HEDEF,hata=.0016,en=2048,ornek=12,ao=.16,kenar=.004,resim=RSM,kalite=86,isik=(0.,.84,.40),aci=60,yogun=.9,buyut=1.7)
    P,N,C,M,S_,U,T=D; n=len(P); a=V(-1,1,1); E=ek.normal(); sf=lambda *x:np.concatenate(x); D=(sf(P,P*a,E[0]),sf(N,N*a,E[1]),sf(C,C,E[2]),sf(M,M,E[3]),sf(S_,S_,E[4]),sf(U,U,E[5]),sf(T,T[:,::-1]+n,E[6]+2*n)); yaz(None,out+'/cabrio_govde.bin',((.62,.0015),(.30,.006),(.10,.03),(.03,.08)),dict(doku=1),uv=True,ilk=False,diz=D); yaz(cam,out+'/cabrio_cam.bin',((.3,.01),(.1,.05),(.05,.1)))
    # ---- tekerlek (sol; +X dış yüz)
    s2=Mod('teker'); X=yer((0,0,0),(0,0,-1),(1,0,0)) # donel y ekseni → +X
    X=np.eye(4); X[:3,0]=(0,0,-1); X[:3,1]=(1,0,0); X[:3,2]=(0,-1,0); o=lambda P,T,M,aci=40:s2.ekle(P,T,M['c'],M['m'],aci=aci,mat=X,d=M.get('d',0))
    o(*donel([(.290,-.118),(.312,-.128),(.342,-.124),(.355,-.108),(.360,-.07),(.361,0),(.360,.07),(.355,.108),(.342,.124),(.318,.129),(.300,.122),(.296,.110)],56),LAS,60)
    for i in range(56):
        f0=i*TAU/56
        for e in(-1,1): P=np.array([[r*cos(f0+da),y*e,r*sin(f0+da)] for r,y,da in((.3615,.035,0),(.3615,.035,.016),(.357,.112,.055),(.357,.112,.039))]); T=np.array([(0,1,2),(0,2,3)]); g=np.cross(P[1]-P[0],P[2]-P[0]); o(P,T if g@(P[0]*[1,0,1])>0 else T[:,::-1],dict(c=hx('0c080d'),m=(0,.9,0,0)),20)
    o(*donel([(.302,.106),(.304,.116),(.298,.124),(.291,.121),(.287,.113),(.281,.112),(.277,.118),(.270,.117),(.265,.106),(.262,.090)],56),BAK,40); o(*donel([(.262,.092),(.260,.02),(.262,-.10)],56),dict(c=hx('4a2620'),m=(1,.4,0,0),d=8),40)
    o(*donel([(0,.0),(.190,0),(.190,.014),(.07,.014)],40),dict(c=hx('3a323c'),m=(.6,.4,0,0)),30); o(*donel([(0,-.04),(.262,-.04)][::-1],40),dict(c=hx('0c070d'),m=(0,.95,0,0)),20)
    for i in range(6):
        a=i*TAU/6+TAU/4; yz=lambda r:np.interp(r,[.03,.10,.17,.22,.262],[.102,.088,.090,.100,.108])
        def kol(a,Y,r,**k): c_,s_=cos(a),sin(a); M4=np.eye(4); M4[:3,:3]=np.array([[0,0,1.],[s_,c_,0],[c_,-s_,0]]); Y=np.asarray(Y); P,T,_=boru(np.c_[Y,yz(Y[:,0])],r,10,yukari=(0,0,1),yassi=1.2,**k); s2.ekle(P,T,BAK['c'],BAK['m'],aci=80,mat=M4,d=8)
        K=[(.036,.010),(.090,.026),(.150,.052),(.200,.077),(.232,.080),(.254,.062),(.260,.036),(.242,.012),(.218,0)]; L=np.array(K+[(r,-t) for r,t in K[:-1]][::-1]); kol(a,crom(L,60),np.interp(np.abs(np.arange(60)-29.5),[0,8,29.5],[.0095,.0130,.0125]))
        for e in(-1,1): kol(a+TAU/12,crom([(.274,e*.034),(.262,e*.018),(.250,e*.005),(.236,0)],12),np.interp(np.arange(12),[0,11],[.0075,.0050]))
    o(*donel([(.0,.098),(.036,.104),(.044,.100),(.050,.088),(.052,.05)][::-1],28),BAK,50); P,T=kure((0,.106,0),(.027,.013,.027),16,10); s2.yuzlu(P,T,np.where(np.random.default_rng(2).uniform(0,1,(len(T),1))<.5,hx('f59ad6'),hx('e0409f')),(0,.08,.05,.8),mat=X)
    f=np.arange(5)*TAU/5
    for a in f: P,T=kure((.040*cos(a),.098,.040*sin(a)),.0055,8,6); o(P,T,BAKK,60)
    D=pisir(s2,out+'/cabrio_teker.webp',hedef=.5,hata=.003,en=1024,ornek=12,ao=.06,kenar=.0025,kalite=86,isik=(.70,.55,.45),aci=60,yogun=1.); yaz(None,out+'/cabrio_teker.bin',((.40,.006),(.12,.03),(.035,.10)),dict(doku=1),uv=True,diz=D)
    # ---- direksiyon (merkez köken, yüzü −Z)
    d=Mod('direksiyon'); f=np.arange(40)*TAU/40; P,T,_=boru(np.c_[.172*cos(f),.166*sin(f),0*f],.0155,10,kapali=True); d.ekle(P,T,KREM['c'],KREM['m'],aci=80)
    for a in(0,pi,-pi/2): Y=np.linspace(V(cos(a)*.045,sin(a)*.040,.018),V(cos(a)*.162,sin(a)*.156,.002),8); P,T,_=boru(Y,np.linspace(.020,.011,8),8,yukari=(0,0,1),yassi=.4); d.ekle(P,T,BAK['c'],BAK['m'],d=8,aci=80)
    P,T=kure((0,0,.010),(.058,.052,.030),20,12); d.ekle(P,T,DERI['c'],DERI['m'],aci=80); P,T,_=boru(np.c_[.034*cos(f),.030*sin(f),0*f-.016],.0035,6,kapali=True); d.ekle(P,T,BAK['c'],BAK['m'],d=8,aci=80); P,T,_=boru([(0,0,.03),(0,-.05,.20)],.022,10); d.ekle(P,T,DERK['c'],DERK['m'],aci=80)
    kelebek(d,yer((0,0,-.022),(-1,0,0),(0,1,0),.032),ayr=1); yaz(d,out+'/cabrio_direksiyon.bin',((.4,.006),(.15,.03),(.05,.08)))

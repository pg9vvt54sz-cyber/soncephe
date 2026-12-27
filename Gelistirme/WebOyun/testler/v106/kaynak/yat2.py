from yat import *
import time,json
tm=time.time(); B={}; YO=lambda a:np.array([-np.sin(np.radians(a)),0,np.cos(np.radians(a))])
def koy(ad,Rl,h,P,tem,D,aci,T,rap,**k): B[ad]=dict(Rl=Rl,h=h,P=P,tem=tem,D=D,aci=aci,T=T,rap=rap,**k); print(ad.ljust(9),f'yol {D/M:.2f}m',rap,round(time.time()-tm),'sn',flush=True)
def ayna(Rl,h,P,tem):
    ix=[BONES.index(ters(b)) for b in BONES]; D=duny(Rl); D={b:D[b]*A.T[b].inv() for b in BONES}; m=lambda r:R.from_quat(r.as_quat()*[1,-1,-1,1]); q={b:m(D[ters(b)])*A.T[b] for b in BONES}; return yer_(q),h*[-1,1,1],P[:,ix]*[-1,1,1],tem[:,[2,3,0,1,6,7,4,5]]
BZ={}
for ad,(f,a,b,kD,T) in dict(Sur_I=(D2+'A11_Crawl.bvh',2.4,10.5,1,.97),Hiz_I=(D1+'A11_CrawlForward.bvh',1.6,8.5,1.15,.87),Sur_G=(D1+'A12_CrawlBackward.bvh',3,13,1.1,.85),Hiz_G=(D2+'A12_CrawlBackwards.bvh',3,15,1.05,.86)).items():
    b=surun(ad,f,a,b,ters=ad[-1]=='G',bas=38 if ad=='Hiz_I' else 24); Rl=yer_(b['q']); G,P=fkj(jn.array(Rl),jn.array(b['h'])); tem=basma(np.asarray(P),b['yol']); D=b['yol']*kD
    o=coz(Rl,b['h'],tem,np.tile([0,0,-D/N],(N,1)),karin=np.full(N,.05*M),tur=400); BZ[ad]=dict(Rl=o[0],h=o[1],P=o[2],tem=tem,D=abs(D)); koy(ad,*o[:3],tem,abs(D),0 if D>0 else 180,T,o[3])
def yolu_(c):
    "basmada -1/N hızla geri, havada geri döner; toplam sıfır (kare başına, D=1)"
    v=-c/N; g=np.maximum(1-c,0)**2+1e-6; v=v-v.sum()*g/g.sum(); x=np.concatenate([[0],np.cumsum(v)[:-1]]); return x-x.mean()
def hedefler(b,dz,Dx,aci=None,aciD=None):
    "eklem hedefleri: dz ileri-geri payı · Dx: köke göre yan yol (sağ -x) ya da aciD: dönüş (rad)"
    K=b['P'][:,AZ].copy(); m=K.mean(0); H=m+(K-m)*[.35+.65*dz if aciD is None else .3,1,dz]
    for i in range(8):
        c=b['tem'][:,[0,0,2,2,4,4,6,6][i]]; x=yolu_(c); s=1 if i in(0,1,4,5) else -1
        if i>=4: H[:,i,0]=np.where(np.abs(H[:,i,0]).mean()<.2*M,H[:,i,0]+s*(.2*M-abs(m[i,0])),H[:,i,0])
        if aciD is None: H[:,i,0]+=x*Dx
        else: f=x*aciD; X0,Z0=H[:,i,0].copy(),H[:,i,2].copy(); H[:,i,0]=X0*np.cos(f)+Z0*np.sin(f); H[:,i,2]=-X0*np.sin(f)+Z0*np.cos(f)
        H[:,i,1]+=.05*M*np.maximum(1-c-.3,0)
    return H
def sakin(b,k):
    "gövdenin salınımı ortalamaya çekilir (yan gidişte ileri uzanma yok)"
    D=duny(b['Rl']); n={x:D[x] for x in D}
    for x in('Hips','Spine','Chest','UpperChest','Neck','Head'): m=D[x].mean(); e=(m*A.T[x].inv()).as_euler('yxz'); m0=R.from_euler('yxz',[0,e[1],0])*A.T[x]; n[x]=R.from_rotvec((D[x]*m.inv()).as_rotvec()*k)*m0
    return yer_(n)
def yanla(ad,baz,aci,D,T):
    b=BZ[baz]; yo=YO(aci); dz=abs(yo[2])*D/b['D']; dz=min(dz,1.); H=hedefler(b,dz,yo[0]*D); h0=b['h'].copy(); h0[:,2]=HZ+(h0[:,2]-HZ)*dz; W=np.tile([1,.5,1,.5,1,.45,1,.45],(N,1)); o=coz(sakin(b,.3+.5*dz),h0,b['tem'],np.tile(-yo*D/N,(N,1)),hed=H,hedw=W,karin=np.full(N,.05*M),tur=600,poz=.35,gvw=2.5,kw_=6000.)
    koy(ad,*o[:3],b['tem'],D,aci,T,o[3]); L_=ayna(*o[:3],b['tem']); y=ad[:-1]+'L'; B[y]=dict(Rl=L_[0],h=L_[1],P=L_[2],tem=L_[3],D=D,aci=-aci,T=T,rap=o[3],ayna=True)
yanla('Sur_S','Sur_I',90,.46*M,.80); yanla('Sur_IS','Sur_I',45,.62*M,.88); yanla('Sur_GS','Sur_G',135,.46*M,.80)
yanla('Hiz_S','Hiz_I',90,.58*M,.66); yanla('Hiz_IS','Hiz_I',45,.82*M,.78); yanla('Hiz_GS','Hiz_G',135,.66*M,.78)
# yerinde dönüş: sola 45°/çevrim
b=BZ['Sur_I']; TD=np.radians(62); H=hedefler(b,.25,0,aciD=TD); h0=b['h'].copy(); h0[:,2]=HZ+(h0[:,2]-HZ)*.2; o=coz(sakin(b,.4),h0,b['tem'],np.zeros((N,3)),hed=H,hedw=np.tile([1,.5,1,.5,1,.45,1,.45],(N,1)),karin=np.full(N,.05*M),tur=600,poz=.35,gvw=2.5,kw_=6000.,donus=-TD/N); koy('YatDonL',*o[:3],b['tem'],TD,0,.5,o[3]); L_=ayna(*o[:3],b['tem']); B['YatDonS']=dict(Rl=L_[0],h=L_[1],P=L_[2],tem=L_[3],D=TD,aci=0,T=.5,rap=o[3],ayna=True)
pickle.dump(B,open('yat2.pkl','wb'))
from js_ import J; json.dump([g for n,b in B.items() if n[-1]!='L' or 'Don' in n for g in(J(b['Rl'],b['h'],n),J(b['Rl'],b['h'],n+' yan')) if 'S' in n[3:] or 'Don' in n],open('g/yat2.json','w'))

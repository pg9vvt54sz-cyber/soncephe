"""Seçilen kayıtlar → Ali'nin klip paketi (web/aliKlip.js). Çevrimler 32 evreye, geçişler 30 kareye örneklenir."""
import sys,json,base64; from aktar import *
from scipy.interpolate import interp1d
Yd=lambda a:R.from_rotvec(np.outer(np.atleast_1d(a),Y))
N=32; NB=len(BONES); ANK=A.p['Left_Foot'][1]
SOL={}
for a in('Left_','Right_'):
    # taban noktaları, bilek çerçevesinde (T duruşu, taban yerde)
    k=A.T[a+'Foot']*A.G[a+'Foot'].inv(); o=A.p[a+'Foot']; t=k.apply(A.p[a+'Toes']-o); u=k.apply(A.uc[a]-o); SOL[a]=np.array([[0,-ANK,-.028],[t[0],-ANK,t[2]],[u[0],-ANK,u[2]*.96]])
def noktalar(k,a): return np.stack([k.a[a]+k.D[a+'Foot'].apply(p) if i<2 else k.a[a]+k.D[a+'Foot'].apply(SOL[a][1])+k.D[a+'Toes'].apply(SOL[a][2]-SOL[a][1]) for i,p in enumerate(SOL[a])],1)
def donusle(k,Rr,sag=None):
    "bütün gövdeyi dünya y çevresinde çevir (Rr: kare başına)"
    k.D={b:Rr*k.D[b] for b in BONES}; k.q={b:Rr*k.q[b] for b in BONES}; k.h=Rr.apply(k.h); k.a={a:Rr.apply(v) for a,v in k.a.items()}
def kes(k,i): 
    r=Klip(); r.fps=k.fps; r.s=k.s; r.D={b:k.D[b][i] for b in BONES}; r.q={b:k.q[b][i] for b in BONES}; r.h=k.h[i].copy(); r.a={a:v[i].copy() for a,v in k.a.items()}; r.n=len(i); return r
_on={}
def ters(b): return b.replace('Left_','#').replace('Right_','Left_').replace('#','Right_')
def aynala(k):
    "sağ ↔ sol: aynı gerçek adım, öteki yöne"
    m=lambda r:R.from_quat(r.as_quat()*[1,-1,-1,1]); k.D={b:m(k.D[ters(b)]) for b in BONES}; k.q={b:k.D[b]*A.T[b] for b in BONES}; k.h=k.h*[-1,1,1]; k.a={a:k.a[ters(a)]*[-1,1,1] for a in k.a}; return k
def yukle(f,ayna=False):
    if (f,ayna) not in _on:
        k=aktar(f); _on[f,ayna]=ik(aynala(k) if ayna else k)
    k=_on[f,ayna]; return kes(k,np.arange(k.n))
def temas(k,ust=None):
    "her ayak için basma: tabanın en alçak noktası yerde ve yavaş"
    o={}
    for a in('Left_','Right_'):
        P=noktalar(k,a); v=np.linalg.norm(np.gradient(yum(P,2),axis=0)[...,[0,2]],axis=-1)*k.fps/ .473; y=P[...,1]; j=np.argmin(y,1); vy=v[np.arange(k.n),j]; m=np.minimum(vy,v[:,1]); zem=np.percentile(y.min(1),12); esik=ust or max(.55,.22*np.percentile(v.max(1),95)); c=(m<esik)&(y.min(1)<zem+.035)
        # küçük boşlukları kapat, kısa parçaları at
        for d,t in((True,4),(False,5)):
            i=0
            while i<k.n:
                j2=i
                while j2<k.n and c[j2]==c[i]: j2+=1
                if c[i]!=d and j2-i<=t and i>0 and j2<k.n: c[i:j2]=d
                i=j2
        o[a]=c
    return o
def bas(c): return np.where(c[1:]&~c[:-1])[0]+1
def kalk(c): return np.where(~c[1:]&c[:-1])[0]+1
def qort(L):
    q=[L[0].as_quat()]
    for r in L[1:]: x=r.as_quat(); x*=np.sign((x*q[0]).sum(-1,keepdims=True)); q.append(x)
    return R.from_quat(np.mean(q,0))
def ornek(k,T):
    "kesirli karelerde örnekle"
    t=np.arange(k.n); T=np.clip(T,0,k.n-1); from scipy.spatial.transform import Slerp; r=Klip(); r.fps=k.fps; r.s=k.s; r.n=len(T)
    r.D={b:Slerp(t,k.D[b])(T) for b in BONES}; r.q={b:Slerp(t,k.q[b])(T) for b in BONES}; f=lambda v:np.stack([np.interp(T,t,v[:,i]) for i in range(3)],1); r.h=f(k.h); r.a={a:f(v) for a,v in k.a.items()}; return r
def parca(ad,f,t0,t1,ayna,aci,gorev,donus,esik):
    k=yukle(f,ayna); i=np.arange(int(t0*60),min(k.n,int(t1*60))); k=kes(k,i); c=temas(k,esik); L,Rr=c['Left_'],c['Right_']; bl,br=bas(L),bas(Rr); cl,cr=kalk(L),kalk(Rr); C=[]
    for x,y in zip(bl[:-1],bl[1:]):
        r=br[(br>x)&(br<y)]; l=cl[(cl>x)&(cl<y)]
        if len(r)!=1 or len(l)!=1: continue
        r=r[0]; z=cr[(cr>r)]; z=z[0] if len(z) else r+l[0]-x; C.append((k,x,l[0],r,z,y))
    if not C: print(f'{ad}: çevrim yok; sol {bl}/{cl} sağ {br}/{cr}')
    return C
def cevrim(ad,f,t0=None,t1=None,aci=0,gorev=.38,egim=None,kol=0,donus=False,esik=None,ilk=None,bic=None,sim=False,com=None):
    """f: dosya ya da [(dosya,baş,son,ayna)…]. aci: adın yönü (0 ileri, 90 sağ). gorev: basma oranı (aile ortak). Dönen: 32 örnek"""
    C=[]
    for p in ([(f,t0,t1,False)] if isinstance(f,str) else f): C+=parca(ad,*p,aci,gorev,donus,esik)
    if not C: raise SystemExit(f'{ad}: çevrim yok')
    su=np.array([c[5]-c[1] for c in C]); C=[c for c,s in zip(C,su) if abs(s-np.median(su))<=.22*np.median(su)]; 
    if ilk is not None: C=C[ilk:ilk+1]
    ph=np.arange(N+1)/N; S=[]; sure=[]; hiz=[]; yn=[]
    for k,x,l,r,z,y in C:
        n=y-x; P=[0,gorev,.5,.5+gorev,1]; V=[x,l,r,z,y]
        if z>=y: # sağ ayak sonraki sol basıştan sonra kalkıyor (yürüyüş)
            P=[0,.5+gorev-1,gorev,.5,1] if gorev>.5 else [0,gorev,.5,1]; zo=z-n; V=[x,max(x+1,zo),l,r,y] if gorev>.5 else [x,l,r,y]
        elif gorev>.5: # veri koşu gibi ama aile yürüyüş: yalnız basışlar hizalanır
            P=[0,.5,1]; V=[x,r,y]
        o=np.argsort(P); P=np.array(P)[o]; V=np.maximum.accumulate(np.array(V,float)[o]); 
        if gorev>.5 and l>=r: P=np.array([0,.5,1]); V=np.array([x,r,y],float)
        from scipy.interpolate import PchipInterpolator as PC
        for q in range(1,len(V)): V[q]=max(V[q],V[q-1]+.5)
        T=PC(P,V)(ph); s=ornek(k,T); 
        g=govde(s); g0=g[:-1].mean(); dg=(g[-1]-g[0]) if donus else 0; yaw=g0+dg*(ph-.5)
        d=(s.h[-1]-s.h[0]); d[1]=0
        if donus: # eğri yol: yerel çerçevede kalça hızı
            yol=s.h.copy(); yol[:,1]=0; yol=yum(yol,2); m=yol
        else: m=s.h[0]*[1,0,1]+np.outer(ph,d); m=m+ (s.h[:-1]-m[:-1]).mean(0)*[1,0,1]
        s.h=s.h-m*[1,0,1]
        for a in s.a: s.a[a]=s.a[a]-m*[1,0,1]
        donusle(s,Yd(-yaw)); dv=R.from_euler('y',-g0).apply(d); S.append(s); sure.append(n/60); hiz.append(np.linalg.norm(d)/.473/(n/60)); yn.append(np.degrees(np.arctan2(-dv[0],dv[2])))
    o=Klip(); o.n=N; o.gorev=gorev; o.D={b:qort([s.D[b] for s in S]) for b in BONES}; o.q={b:qort([s.q[b] for s in S]) for b in BONES}; o.h=np.mean([s.h for s in S],0); o.a={a:np.mean([s.a[a] for s in S],0) for a in('Left_','Right_')}
    # döngüyü kapat: son-ilk farkı evreye doğrusal dağıtılır
    w=(ph-.5)[:,None]
    for X_ in(o.D,o.q):
        for b in BONES: e=(X_[b][0]*X_[b][-1].inv()).as_rotvec(); X_[b]=(R.from_rotvec(w*e)*X_[b])
    o.h=o.h+w*(o.h[0]-o.h[-1]); 
    for a in o.a: o.a[a]=o.a[a]+w*(o.a[a][0]-o.a[a][-1])
    ix=np.arange(N); o.D={b:v[ix] for b,v in o.D.items()}; o.q={b:v[ix] for b,v in o.q.items()}; o.h=o.h[ix]; o.a={a:v[ix] for a,v in o.a.items()}
    T=float(np.mean(sure)); v=float(np.mean(hiz)); y=float(np.mean([(q-aci+180)%360-180 for q in yn]))+aci; y=(y+180)%360-180; o.T=T; o.v=v; o.yon=y; o.say=len(C); D=v*T*.473
    # yön düzeltmesi: ayak yolu tam ada göre (en çok 15°); kalça gezintisi de
    f=np.radians(aci-y); f=(f+np.pi)%(2*np.pi)-np.pi; ry=R.from_euler('y',-f); o.duz=np.degrees(f)
    for a in o.a: m=o.a[a].mean(0)*[1,0,1]; o.a[a]=ry.apply(o.a[a]-m)+m
    yo=np.array([-np.sin(np.radians(aci)),0,np.cos(np.radians(aci))]); o.Dv=yo*D; o.aci=aci
    if ad=='Depar':
        for a in('Left_','Right_'): # tek çevrimlik kaydın bilek titreşimi alınır
            for b in(a+'Foot',a+'Toes'):
                m_=o.D[b].mean(); rv=np.tile((o.D[b]*m_.inv()).as_rotvec(),(3,1)); r=R.from_rotvec(yum(rv,1.1)[N:2*N])*m_; o.q[b]=r*o.D[b].inv()*o.q[b]; o.D[b]=r
    if sim: simetri(o)
    if bic: bicim(o,yo,**bic)
    if com: com(o,yo)
    if ad=='Tempo':
        for a in('Left_','Right_'):
            for b,u in(('Shoulder',None),('UpperArm','Shoulder'),('LowerArm','UpperArm'),('Hand','LowerArm')): KOLP[a+b]=(o.D[a+u if u else 'UpperChest'].inv()*o.D[a+b]).mean()
    duzelt(o,egim,kol); basla(o,gorev,yo,D); return o
def simetri(o):
    "sol ve sağ adım aynı kalitede: yarım çevrim kaydırılmış ayna ile ortalama"
    r=lambda v:np.roll(v,-N//2,0); D0=dict(o.D); m=lambda b:R.from_quat(r(D0[ters(b)].as_quat())*[1,-1,-1,1])
    y={b:qort([D0[b],m(b)]) for b in BONES}; o.D=y; o.q={b:y[b]*A.T[b] for b in BONES}; o.h=(o.h+r(o.h)*[-1,1,1])/2; a=dict(o.a); o.a={k:(a[k]+r(a[ters(k)])*[-1,1,1])/2 for k in a}
KOLP={}
def bicim(o,yo,zip=1,surge=1,yan=1,govde=(1,1,1),kalca=(1,1,1),kol=1,yumusak=0,poz=0):
    """aşırılıkları kısar, hareketi değiştirmez: ortalama duruş kalır, salınım çarpanla ölçeklenir. govde/kalca: (öne eğilme, dönme, yana yatma)"""
    G0=dict(o.D); m=o.h.mean(0); h=o.h-m; g=(h*yo).sum(1); y2=np.cross(Y,yo); e=(h*y2).sum(1); o.h=m+np.outer(g*surge,yo)+np.outer(e*yan,y2)+np.outer(h[:,1]*zip,Y)
    for b in('Hips','Spine','Chest','UpperChest','Neck','Head'):
        c=kalca if b=='Hips' else govde; M=G0[b].mean(); o.D[b]=R.from_rotvec((G0[b]*M.inv()).as_rotvec()*c)*M
    for a in('Left_','Right_'):
        for b in('Shoulder','UpperArm','LowerArm','Hand'):
            n=a+b; u='UpperChest' if b=='Shoulder' else a+{'UpperArm':'Shoulder','LowerArm':'UpperArm','Hand':'LowerArm'}[b]; l=G0[u].inv()*G0[n]; M0=l.mean(); M=R.from_rotvec((KOLP[n]*M0.inv()).as_rotvec()*poz)*M0 if poz else M0; rv=(M0.inv()*l).as_rotvec()*kol
            if yumusak: rv=yum(np.tile(rv,(3,1)),yumusak)[N:2*N]
            o.D[n]=o.D[u]*M*R.from_rotvec(rv)
    for b in BONES:
        if 'Leg' not in b and 'Foot' not in b and 'Toes' not in b: o.q[b]=o.D[b]*A.T[b]
BEK=None
def duzelt(o,egim,kol):
    "gövde ve baş duruşu: ortalama yana yatma alınır, öne eğim hedefe, baş ileri bakar; kollar duruşa yaklaşır"
    if egim is not None:
        pit,ay=egim; yat=0 if ay is not None else o.D['UpperChest'].mean().as_euler('yxz',degrees=True)[2]; ch=o.D['UpperChest']; e=ch.mean().as_euler('yxz',degrees=True); hd=R.from_euler('yxz',[0,pit,yat],degrees=True); fark=(hd*R.from_euler('yxz',[e[0],e[1],e[2]],degrees=True).inv())
        rv=fark.as_rotvec(); dl=(ch.mean().inv()*ch).as_rotvec(); 
        for b,w in(('Spine',.4),('Chest',.7),('UpperChest',1)):
            for X_ in(o.D,o.q): X_[b]=R.from_rotvec(rv*w)*X_[b]
        sr=[k for k in BONES if k[-8:] in('Shoulder','UpperArm','LowerArm') or k.endswith('Hand') or k in('Neck','Head')]
        for b in sr:
            for X_ in(o.D,o.q): X_[b]=R.from_rotvec(rv)*X_[b]
    # baş
    m=o.D['Head'].mean(); e=m.as_euler('yxz',degrees=True); h=R.from_euler('yxz',[0,2,0],degrees=True)*m.inv(); rv=h.as_rotvec()
    for b,w in(('Neck',.5),('Head',1)):
        for X_ in(o.D,o.q): X_[b]=R.from_rotvec(rv*w)*X_[b]
    if kol: # yan ve çapraz: ayak ucu içe dönmez, taban yana kıvrılmaz
        for a,s_ in(('Left_',1),('Right_',-1)):
            e=o.D[a+'Foot'].as_euler('yxz'); y=R.from_euler('yxz',np.stack([e[:,0]*.3+s_*.1,e[:,1]*.9,e[:,2]*.5],1)); r=y*o.D[a+'Foot'].inv()
            for b in('Foot','Toes'): o.D[a+b]=r*o.D[a+b]; o.q[a+b]=r*o.q[a+b]
    if kol and BEK is not None:
        G=o.D['UpperChest']
        for a in('Left_','Right_'):
            for b in('UpperArm','LowerArm','Hand'):
                n=a+b; hed=G*BEK['UpperChest'].inv()*BEK[n]; f=(hed*o.D[n].inv()).as_rotvec(); r=R.from_rotvec(f*kol); o.D[n]=r*o.D[n]; o.q[n]=r*o.q[n]
def alt(o,a,i=None):
    P=noktalar(o,a); return P
def basla(o,gorev,yo,D):
    """basan ayağın yerdeki noktası gövdeye göre tam sabit hızla geri gider (kayma sıfır), taban yere oturur. o.c: temas"""
    ph=np.arange(N)/N; o.c={}
    for a,b0 in(('Left_',0),('Right_',.5)):
        F=(ph-b0)%1; c=F<gorev-1e-9; o.c[a]=c; ix=np.argsort(F); f=F[ix]; P=noktalar(o,a)[ix]; an=o.a[a][ix].copy()
        # yere oturtma
        y=P[...,1].min(1); m=f<gorev; ofs=np.where(m,-y,np.nan); s=int(m.sum()); sw=np.arange(s,N); 
        ofs[sw]=np.linspace(ofs[s-1],ofs[0],len(sw)+2)[1:-1]; an[:,1]+=ofs; P[...,1]+=ofs[:,None]; tt=np.arange(1,len(sw)+1)/(len(sw)+1); ek=np.zeros(N); al=P[sw,:,1].min(1); hd=.028*np.sin(np.pi*tt)**.55; ek[sw]=np.where(al<hd,hd-al,0); ek[sw]=yum(ek[sw],1.3) if len(sw)>4 else ek[sw]; an[:,1]+=ek
        # temas noktası: topuk→taban önü ağırlığı yüksekliğe göre
        w=np.exp(-P[...,1]/.006); w/=w.sum(1,keepdims=True); d=np.zeros((N,3)); 
        for i in range(1,s): u=(P[i]-P[i-1]); wo=(w[i]+w[i-1])/2; d[i]=d[i-1]+(-yo*D/N)-(wo[:,None]*u).sum(0)
        d[:,1]=0; d[:s]-=d[:s].mean(0); t=(np.arange(1,len(sw)+1)/(len(sw)+1)); t=t*t*(3-2*t); d[sw]=d[s-1]+(d[0]-d[s-1])*t[:,None]; an+=d; o.kay=max(getattr(o,'kay',0),np.linalg.norm(d,axis=1).max()/.473*100); o.a[a]=an[np.argsort(ix)]
def son(o):
    "IK ile bacakları hedefe oturt, yerel dönüşleri çıkar"
    ik(o,getattr(o,'gorev',0)>.5); q,h=yerel(o); return q,h

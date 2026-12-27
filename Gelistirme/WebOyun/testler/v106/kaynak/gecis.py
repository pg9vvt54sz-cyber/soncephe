"""Tek seferlik klipler: kalkış, duruş, yerinde dönüş. 30 kare/sn; kök yolu ya da dönüş ayrı kanalda, basan ayak dünyada sabit."""
from sec import *
def kilitle(k,esik=None):
    "dünya yerinde: basma aralığında taban noktası sabit, yere oturur"
    c=temas(k,esik); k.c=c; k.kay=0
    for a in('Left_','Right_'):
        P=noktalar(k,a); an=k.a[a]; w=np.exp(-(P[...,1]-P[...,1].min(1,keepdims=True))/.006); w/=w.sum(1,keepdims=True); d=np.full((k.n,3),np.nan); i=0
        while i<k.n:
            if c[a][i]:
                j=i; q=np.zeros((0,3)); e=np.zeros(3); L=[e]
                while j+1<k.n and c[a][j+1]: u=P[j+1]-P[j]; e=e-(((w[j]+w[j+1])/2)[:,None]*u).sum(0); L.append(e); j+=1
                L=np.array(L); L[:,1]=0; L-=L.mean(0); L[:,1]=-P[i:j+1,:,1].min(1); d[i:j+1]=L; i=j
            i+=1
        ok=np.where(~np.isnan(d[:,0]))[0]; d=np.stack([np.interp(np.arange(k.n),ok,d[ok,x]) for x in range(3)],1); d[:,1]=np.maximum(d[:,1],-P[...,1].min(1)); k.kay=max(k.kay,np.abs(d[:,[0,2]]).max()/.473*100); k.a[a]=an+d
        P=noktalar(k,a)[...,1].min(1); i=0
        while i<k.n: # havadaki ayak yerden belirgin kalkar
            if not c[a][i]:
                j=i
                while j<k.n and not c[a][j]: j+=1
                if i>0 and j<k.n: t=(np.arange(i,j)-i+1)/(j-i+1); hd=.028*np.sin(np.pi*t)**.7; k.a[a][i:j,1]+=yum(np.maximum(0,hd-P[i:j]),2)
                i=j
            i+=1
def evre(k):
    bl,br=bas(k.c['Left_']),bas(k.c['Right_']); o=sorted([(x,0) for x in bl]+[(x,.5) for x in br]); 
    if len(o)<2: return np.zeros(k.n)
    t=[o[0][0]]; p=[o[0][1]]
    for x,s in o[1:]:
        if (p[-1]%1)==s: continue
        t.append(x); p.append(p[-1]+.5)
    t=np.array(t,float); p=np.array(p); f=np.interp(np.arange(k.n),t,p); r=np.arange(k.n)
    if len(t)>1: f=np.where(r>t[-1],p[-1]+(r-t[-1])*(.5/(t[-1]-t[-2])),f); f=np.where(r<t[0],p[0]-(t[0]-r)*(.5/(t[1]-t[0])),f)
    return f
def paketle(k,kanal,ev,adim=2):
    ik(k); q,h=yerel(k); i=np.arange(0,k.n,adim); return dict(q=q[i],h=h[i],a=np.concatenate([k.a['Left_'],k.a['Right_']],1)[i],c=np.stack([k.c['Left_'],k.c['Right_']],1)[i].astype(float),x=kanal[i],e=ev[i],k=k)
def duz(ad,f,t0,t1,egim=None,ters=False,esik=None):
    "kalkış / duruş. kanal: kökün aldığı yol (raw)"
    k=yukle(f); k=kes(k,np.arange(int(t0*60),min(k.n,int(t1*60)))); g=govde(k); d=(k.h[-1]-k.h[0]); y=np.arctan2(d[0],d[2]); donusle(k,Yd(np.full(k.n,-y))); kilitle(k,esik)
    o=k.h.copy(); s=yum(o[:,2],5); s=np.maximum.accumulate(s); x0=o[:,0].mean() if not ters else o[-20:,0].mean(); x=yum(o[:,0],14)
    m=np.stack([x,0*x,s+(o[-1,2]-s[-1])*0],1); k.h=k.h-m; k.a={a:v-m for a,v in k.a.items()}; s=s-s[0] if not ters else s[-1]-s; duzelt2(k); r=paketle(k,s,evre(k)); print(f'{ad:10s} süre {k.n/60:.2f} yol {np.ptp(s)/.473:.2f}m kilit {k.kay:.1f}cm evre {r["e"][0]:.2f}→{r["e"][-1]:.2f} hız {" ".join("%.1f"%v for v in abs(np.gradient(s))[::8]*60/.473)}'); return r
def duzelt2(k):
    m=k.D['Head'].mean(); e=m.as_euler('yxz',degrees=True); h=R.from_euler('yxz',[0,2,0],degrees=True)*m.inv(); rv=h.as_rotvec()
    for b,w in(('Neck',.5),('Head',1)):
        for X_ in(k.D,k.q): X_[b]=R.from_rotvec(rv*w)*X_[b]
def don(ad,f,par,top,ustal=True):
    "yerinde dönüş: par parçaları arka arkaya; kanal: dönüş ilerlemesi 0-1; üst gövde beklemeden"
    P=[]
    k=yukle(f); G=govde(k); H=yum(k.h,8)
    P=[kes(k,np.arange(int(a*60),int(b*60))) for a,b in par]
    # her parça bir öncekinin bittiği yere ve yöne taşınır
    for i in range(1,len(P)):
        o,n=P[i-1],P[i]; dy=govde(o)[-1]-govde(n)[0]; donusle(n,Yd(np.full(n.n,dy))); t=(o.h[-1]-n.h[0])*[1,0,1]; n.h=n.h+t; n.a={a:v+t for a,v in n.a.items()}
        w=np.maximum(0,1-np.arange(n.n)/10)[:,None]; w=w*w*(3-2*w)
        for X1,X2 in((o.D,n.D),(o.q,n.q)):
            for b in BONES: X2[b]=R.from_rotvec(w*(X1[b][-1]*X2[b][0].inv()).as_rotvec())*X2[b]
        n.h=n.h+w*(o.h[-1]-n.h[0]); n.a={a:v+w*(o.a[a][-1]-v[0]) for a,v in n.a.items()}
    r=Klip(); r.fps=60; r.s=k.s; r.n=sum(p.n for p in P); r.D={b:R.concatenate([p.D[b] for p in P]) for b in BONES}; r.q={b:R.concatenate([p.q[b] for p in P]) for b in BONES}; r.h=np.concatenate([p.h for p in P]); r.a={a:np.concatenate([p.a[a] for p in P]) for a in('Left_','Right_')}
    kilitle(r,.55); v=r.D['Hips'].apply(Z); y=yum(np.unwrap(np.arctan2(v[:,0],v[:,2])),4); y-=y[0]; tam=y[-1]; ph=np.maximum.accumulate(y/tam); 
    m=yum(r.h,9)*[1,0,1]; r.h=r.h-m; r.a={a:v-m for a,v in r.a.items()}; donusle(r,Yd(-(ph*tam+0*y)-np.arctan2(v[0,0],v[0,2])))
    if ustal:
        g=r.D['Hips']; B=BEK
        for b in BONES:
            if b in('Hips',) or 'Leg' in b or 'Foot' in b or 'Toes' in b: continue
            f_=R.from_quat(np.tile(paket.BEK[b].as_quat(),(r.n,1))); r.q[b]=f_*(r.D[b].inv()*r.q[b]); r.D[b]=f_
        r.h[:,1]+=paket.BEKH-r.h[:,1].max()
    for a in r.a: # duruş bekleme duruşundan başlar, orada biter
        v=r.a[a]; q0=v[:6].mean(0); q1=v[-6:].mean(0); r.a[a]=v-(q0+(q1-q0)*ph[:,None])*[1,0,1]+paket.BEKA[a]*[1,0,1]
        f=r.q[a+'Foot']; n=len(ph); f0=paket.BEKQ[a]; e0=(f0*f[0].inv()).as_rotvec(); e1=(f0*f[-1].inv()).as_rotvec(); w=ph[:,None]; dq=R.from_rotvec(e0*(1-w)+e1*w); r.q[a+'Foot']=dq*f; r.D[a+'Foot']=dq*r.D[a+'Foot']; r.q[a+'Toes']=dq*r.q[a+'Toes']; r.D[a+'Toes']=dq*r.D[a+'Toes']
    o=paketle(r,ph,np.zeros(r.n)); print(f'{ad:8s} süre {r.n/60:.2f} açı {np.degrees(tam):.0f}→{top} kilit {r.kay:.1f}cm'); return o
def dongu(f,t0,t1,kat,n):
    "bekleme döngüsü: n örnek; yavaş salınım kat kadar büyütülür; ayaklar bekleme yerinde"
    k=yukle(f); k=kes(k,np.arange(int(t0*60),min(k.n,int(t1*60)))); g=govde(k).mean(); donusle(k,Yd(np.full(k.n,-g))); k.h=k.h-k.h.mean(0)*[1,0,1]
    for b in BONES:
        m=k.D[b].mean(); rv=(k.D[b]*m.inv()).as_rotvec(); rv=yum(rv,9); rv=rv-np.linspace(0,1,k.n)[:,None]*(rv[-1]-rv[0])-rv.mean(0); r=R.from_rotvec(rv*kat); k.q[b]=r*(m*k.D[b].inv())*k.q[b]; k.D[b]=r*m
    k.h=yum(k.h,9); k.h=k.h-np.linspace(-.5,.5,k.n)[:,None]*(k.h[-1]-k.h[0]); k.h[:,1]+=paket.BEKH-k.h[:,1].mean(); 
    for a in k.a: k.a[a]=np.tile(paket.BEKA[a],(k.n,1)); k.q[a+'Foot']=R.from_quat(np.tile(paket.BEKQ[a].as_quat(),(k.n,1)))
    duzelt2(k); ch=k.D['UpperChest'].as_euler('yxz',degrees=True); print('bekleme',os.path.basename(f),'göğüs salınımı (yön,eğim,yana)°',np.ptp(ch,axis=0).round(2),'ort',ch.mean(0).round(1)); k=ornek(k,np.arange(n)*(k.n-1)/n); k.c={a:np.ones(n) for a in k.a}; r=paketle(k,np.zeros(n),np.zeros(n),1); r['T']=(t1-t0); return r
paket.BEKH=float(b.h[:,1].mean()); _m=b.h.mean(0)*[1,0,1]; paket.BEKA={a:b.a[a].mean(0)-_m for a in b.a}; paket.BEKQ={a:b.q[a+'Foot'].mean() for a in b.a}
E1,E2=a2+'E1_TurnAroundRight.bvh',a2+'E2_TurnAroundLeft.bvh'
ad1=[(2.3,3.4),(3.95,4.75),(5.6,6.5),(7.27,8.1)]; ad2=[(8.4,8.4)]; so=[(2.1,3.1),(3.55,4.4),(6.27,7.12),(7.67,8.52)]
def hepsi():
    G={}
    G['Bekle']=dongu(a2+'A1_Stand.bvh',0,3.8,2.5,24); G['Nefes']=dongu(s1+'Neutral_ID.bvh',8,16,1,48)
    G['YuruBasla']=duz('YuruBasla',a1+'B1_StandToWalk.bvh',2.1,4.9); G['KosBasla']=duz('KosBasla',a2+'C1_StandToRun.bvh',1.65,3.62); G['DeparBasla']=duz('DeparBasla','accad/sprint_BVH/ericrun.bvh',0.36,1.72)
    G['YuruDur']=duz('YuruDur',a1+'B2_WalkToStand.bvh',4.4,6.9,ters=True); G['KosDur']=duz('KosDur',a2+'C2_RunToStand.bvh',.75,2.2,ters=True); G['DeparDur']=duz('DeparDur',a1+'C02_RunToStand.bvh',1.2,3.3,ters=True)
    for n,y in((45,1),(90,2),(135,3)): G[f'DonS{n}']=don(f'DonS{n}',E1,ad1[1:1+y],-n); G[f'DonL{n}']=don(f'DonL{n}',E2,so[1:1+y],n)
    G['DonS180']=don('DonS180',a1+'B15_WalkTurnAround.bvh',[(4.55,6.7)],-180); G['DonL180']=don('DonL180',a2+'B15_WalkTurnAround.bvh',[(2.5,5.2)],180); return G
if __name__=='__main__':
    G=hepsi(); import pickle; pickle.dump({n:{k:v for k,v in g.items() if k!='k'} for n,g in G.items()},open('gec.pkl','wb')); G={k:v for k,v in G.items() if k in('Bekle','Nefes','DeparBasla') or k[:3]=='Don'}
    ad=list(G)
    for j,gr in enumerate([ad[:7],ad[7:]]): json.dump([dict(ad=n,q=np.round(G[n]['q'],4).tolist(),h=np.round(G[n]['h'],4).tolist(),kemik=BONES,yaw=([float(x)*np.radians(float(n[4:])*(1 if n[3]=='L' else -1)) for x in G[n]['x']] if n.startswith('Don') else None)) for n in gr],open(f'g{j+1}.json','w'))

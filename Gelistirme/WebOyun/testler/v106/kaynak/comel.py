"""Çömelme klipleri. Duruş, bekleme, nefes ve yerinde dönüş: gerçek çömelik kayıt (MMVR). Gidişler: yön yön gerçek adım kaydı, kalça ve gövde çömelik kayda göre. Çömelme, kalkma, kalkış, duruş: ACCAD."""
from gecis import *; import gecis, pickle
MM='mmvr/locomotion_squat_vr_high.bvh'; c1='100style/Crouched_'; m1='accad/Male1_bvh/Male1_'
ORAN=.56; CW=.52   # kalçanın bileğe göre yüksekliği / bacak boyu · basma oranı
STD=dict(BEK=paket.BEK,BEKH=paket.BEKH,BEKA=paket.BEKA,BEKQ=paket.BEKQ)
# ---- duruş: bekleme bölümünden gövde, yürüme bölümünden kollar
def duz_al(a,b):
    k=yukle(MM); k=kes(k,np.arange(int(a*60),int(b*60))); g=govde(k); donusle(k,Yd(-g)); return k
kb=duz_al(2,7); ky=duz_al(10,15); POZ={b:kb.D[b].mean() for b in BONES}
def duzle(r,yaw=0.,yat=0.):  # yana yatma ve dönme alınır, öne eğim kalır
    e=r.as_euler('yxz'); return R.from_euler('yxz',[yaw,e[1],yat])
for b in('Hips','Spine','Chest','UpperChest','Neck'): POZ[b]=duzle(POZ[b])
KOLY={}
for a in('Left_','Right_'):
    for b,u in(('Shoulder','UpperChest'),('UpperArm',a+'Shoulder'),('LowerArm',a+'UpperArm'),('Hand',a+'LowerArm')): KOLY[a+b]=(u,(ky.D[u].inv()*ky.D[a+b]).mean())
# iki kol aynalı aynı duruşta
ay=lambda r:R.from_quat(r.as_quat()*[1,-1,-1,1])
for b in('Shoulder','UpperArm','LowerArm','Hand'):
    u,l=KOLY['Left_'+b]; v,r=KOLY['Right_'+b]; m=qort([R.from_quat([l.as_quat()]),R.from_quat([ay(r).as_quat()])]); m=R.from_quat(m.as_quat()[0]); KOLY['Left_'+b]=(u,m); KOLY['Right_'+b]=(v,ay(m))
EG=R.from_euler('x',5,degrees=True)
for b,w in(('Spine',.4),('Chest',.7),('UpperChest',1),('Neck',1)): POZ[b]=R.from_rotvec(EG.as_rotvec()*w)*POZ[b]
for n,(u,l) in KOLY.items(): POZ[n]=POZ[u]*l
# eller kayıtta kumanda tutar gibi önde birleşik: önkollar yanlara açılır, üst kollar gövdeye iner
for a,s in(('Left_',1),('Right_',-1)):
    r1=R.from_euler('yxz',[s*6,16,0],degrees=True); r2=R.from_euler('y',s*19,degrees=True)*r1; POZ[a+'UpperArm']=r1*POZ[a+'UpperArm']; POZ[a+'LowerArm']=r2*POZ[a+'LowerArm']; POZ[a+'Hand']=r2*POZ[a+'Hand']
for n,(u,l) in list(KOLY.items()): KOLY[n]=(u,POZ[u].inv()*POZ[n])
for a,s in(('Left_',1),('Right_',-1)):
    for b in('UpperLeg','LowerLeg'): e=kb.D[a+b].mean().as_euler('yxz'); POZ[a+b]=R.from_euler('yxz',[s*.22,e[1],0])
ORT_H=ANK+ORAN*A.bacak
_f=(kb.a['Left_']+kb.a['Right_'])/2-kb.h; KAY=float(R.from_euler('y',0).apply(_f)[:,2].mean()); print('çömelik kalça oranı',((kb.h[:,1]-ANK)/A.bacak).mean().round(3),'ayaklar kalçanın',round(KAY/.473*100),'cm önünde; gövde eğimi',np.degrees(POZ['UpperChest'].as_euler('yxz')).round())
GERI=.5*KAY; GERB=.64*KAY  # yürürken ağırlık ayakların üstünde, beklerken kayıttaki gibi biraz geride
def com(sal=.35,gov=.5,kol=.7,en=0.):
    def f(o,yo):
        h=o.h; m=h.mean(0); o.h=np.stack([m[0]+(h[:,0]-m[0])*.8,ORT_H+(h[:,1]-m[1])*sal,m[2]+(h[:,2]-m[2])*.6-GERI*.55],1)
        G0=dict(o.D)
        for b in('Hips','Spine','Chest','UpperChest','Neck','Head'): M=G0[b].mean(); o.D[b]=R.from_rotvec((G0[b]*M.inv()).as_rotvec()*gov)*POZ[b]
        for n,(u,l) in KOLY.items(): q=G0[u].inv()*G0[n]; o.D[n]=o.D[u]*l*R.from_rotvec((q.mean().inv()*q).as_rotvec()*kol)
        for a,s in(('Left_',1),('Right_',-1)):
            o.a[a]=o.a[a]+[s*en,0,GERI*.45]
            for b in('UpperLeg','LowerLeg'): e=G0[a+b].as_euler('yxz'); o.D[a+b]=R.from_euler('yxz',np.stack([e[:,0]*.5+s*.2,e[:,1],e[:,2]*.5],1))
        for b in BONES:
            if 'Foot' not in b and 'Toes' not in b: o.q[b]=o.D[b]*A.T[b]
    return f
SF=[(c1+'FR.bvh',46.7,56.1,False),(c1+'FR.bvh',8.1,9.7,False)]; SB=[(a1+'B6_WalkBackwards.bvh',1.5,9,False)]
SS=[(c1+'SR.bvh',33.8,36.2,False),(c1+'SR.bvh',7,12,False)]; SL=[(c1+'SR.bvh',36.7,38.3,False),(c1+'SR.bvh',24.2,33.3,False)]
CL=dict(Com_I=dict(f=SF,aci=0,gorev=CW,sim=True,com=com()),Com_G=dict(f=SB,aci=180,gorev=CW,sim=True,com=com()),
 Com_S=dict(f=SS,aci=90,gorev=CW,kol=.05,com=com(gov=.35,kol=.5)),Com_L=dict(f=SL,aci=-90,gorev=CW,kol=.05,com=com(gov=.35,kol=.5)),
 Com_IS=dict(f=CAP_Y,aci=45,gorev=CW,kol=.05,com=com(gov=.4,kol=.5)),Com_IL=dict(f=globals()['L']['Yuru_IL']['f'],aci=-45,gorev=CW,kol=.05,com=com(gov=.4,kol=.5)),
 Com_GS=dict(f=GCAP_Y,aci=135,gorev=CW,kol=.05,com=com(gov=.4,kol=.5)),Com_GL=dict(f=globals()['L']['Yuru_GL']['f'],aci=-135,gorev=CW,kol=.05,com=com(gov=.4,kol=.5)))
# ---- çömelik bekleme ölçüleri (tek seferlik klipler bunlara oturur): sol ayak önde, sağ ayak geride
G_ON,G_AR=.085,-.085
CB=dict(BEK=POZ,BEKH=ORT_H,BEKA={'Left_':np.array([STD['BEKA']['Left_'][0]+.02,ANK,GERB*.45+G_ON]),'Right_':np.array([STD['BEKA']['Right_'][0]-.025,ANK,GERB*.45+G_AR])},BEKQ=dict(STD['BEKQ']))
def olcu(d):
    for k,v in d.items(): setattr(paket,k,v)
HZ=-GERB*.55
def cdon(ad,par,aci):
    o=don(ad,MM,par,aci); return o
def gecis2(ad,f,t0,t1,ters):
    "ayakta ↔ çömelik, yerinde. kanal: çömelme miktarı 0-1 (kaydın kalça yüksekliğinden)"
    k=yukle(f); k=kes(k,np.arange(int(t0*60),int(t1*60))); g=govde(k).mean(); donusle(k,Yd(np.full(k.n,-g))); y=yum(k.h[:,1],2); p=(y-y[0])/(y[-1]-y[0]); p=np.maximum.accumulate(np.clip(p,0,1)); c=1-p if ters else p; w=c[:,None]
    if1,if0=(0,-1) if ters else (-1,0)  # çömelik ve ayakta uç kareleri
    B0,B1=STD['BEK'],POZ
    for b in BONES:
        if 'Foot' in b or 'Toes' in b: d=R.from_quat(np.tile(STD['BEK'][b].as_quat(),(k.n,1)))
        else:
            e0=(B0[b]*k.D[b][if0].inv()).as_rotvec(); e1=(B1[b]*k.D[b][if1].inv()).as_rotvec(); d=R.from_rotvec(e0*(1-w)+e1*w)*k.D[b]
        k.D[b]=d; k.q[b]=d*A.T[b]
    # yatay kalça yolu kayıttan, uçlar bekleme yerinde
    hz=k.h[:,2]-k.h[if0,2]; h1=hz[if1]; hz=hz+(HZ-h1)*c; k.h=np.stack([0*c,STD['BEKH']+(ORT_H-STD['BEKH'])*c,hz],1)
    k.a={a:STD['BEKA'][a]*(1-w)+CB['BEKA'][a]*w for a in k.a}; k.c={a:np.ones(k.n) for a in k.a}; k.kay=0
    for a in('Left_','Right_'): k.a[a][:,1]=STD['BEKA'][a][1]
    r=paketle(k,c,np.zeros(k.n)); print(f'{ad} süre {k.n/60:.2f}'); r['c1']=c[::2]; return r
def yolcu(ad,f,t0,t1,ters,son_=None):
    "kalkış / duruş: ayak yolu kayıttan, kalça ve gövde çömelik"
    k=yukle(f); k=kes(k,np.arange(int(t0*60),min(k.n,int(t1*60)))); d=(k.h[-1]-k.h[0]); y=np.arctan2(d[0],d[2]); donusle(k,Yd(np.full(k.n,-y))); kilitle(k)
    o=k.h.copy(); s=np.maximum.accumulate(yum(o[:,2],5)); m=np.stack([yum(o[:,0],14),0*s,s],1); k.h=k.h-m; k.a={a:v-m for a,v in k.a.items()}; s=s-s[0] if not ters else s[-1]-s
    for a in k.a: u=np.maximum(k.a[a][:,1]-ANK-.05,0); k.a[a][:,1]-=u-.09*np.tanh(u/.09)*.6
    if son_: s=np.maximum(0,s-s[int((son_-t0)*60)])  # kalan yol, gövdenin durduğu ana kadar; sonrası yerleşme
    G0=dict(k.D); t=np.linspace(0,1,k.n); w=np.clip(((1-t) if not ters else t)*2.2-1.2,0,1); w=w*w*(3-2*w)  # durma ucu: çömelik bekleme duruşu
    for b in('Hips','Spine','Chest','UpperChest','Neck','Head'): M=G0[b].mean(); rv=np.clip((G0[b]*M.inv()).as_rotvec(),-.35,.35); k.D[b]=R.from_rotvec(rv*.45*(1-w)[:,None])*POZ[b]
    for n,(u,l) in KOLY.items(): q=G0[u].inv()*G0[n]; rv=(q.mean().inv()*q).as_rotvec(); k.D[n]=k.D[u]*l*R.from_rotvec(np.clip(yum(rv,2),-.6,.6)*.5*(1-w)[:,None])
    for a,s_ in(('Left_',1),('Right_',-1)):
        for b in('UpperLeg','LowerLeg'): e=G0[a+b].as_euler('yxz'); k.D[a+b]=R.from_euler('yxz',np.stack([e[:,0]*.4+s_*.2,e[:,1],e[:,2]*.4],1))
        k.a[a]=k.a[a]+[0,0,GERI*.45]
    for b in BONES:
        if 'Foot' not in b and 'Toes' not in b: k.q[b]=k.D[b]*A.T[b]
    hy=yum(k.h[:,1],3); hy=(hy-yum(hy,20)); k.h=np.stack([k.h[:,0]*.7,ORT_H+hy*.3,HZ+(k.h[:,2]-k.h[:,2].mean())*.4],1); r=paketle(k,s,evre(k)); print(f'{ad:10s} süre {k.n/60:.2f} yol {np.ptp(s)/.473:.2f}m kilit {k.kay:.1f}cm evre {r["e"][0]:.2f}→{r["e"][-1]:.2f}'); return r
def beklet(t0,t1,kat,n):
    r=dongu(MM,t0,t1,kat,n); return r
def uret():
    C={}; G={}; paket.BEK=POZ
    for n,x in CL.items():
        o=cevrim(n,**x); q,h=son(o); C[n]=(q,h,o); print(f'{n:8s} çevrim {o.say} süre {o.T:.2f} hız {o.v:.2f} yön {o.yon:.0f}→{o.aci} yol {np.linalg.norm(o.Dv)/.473:.2f} kalça indi {o.ek.max()/.473*100:.1f}cm düzeltme {o.kay:.1f}cm')
    olcu(CB)
    # bekleme: ortalama duruş POZ, salınım kayıttan
    for ad,a,b,kt,n in(('ComBekle',2,7,1.6,20),('ComNefes',53.2,55.3,2.6,20)):
        k=yukle(MM); sv={}; r=dongu(MM,a,b,kt,n); kk=r['k']
        for b_ in BONES:
            if 'Foot' in b_ or 'Toes' in b_: d=R.from_quat(np.tile(STD['BEK'][b_].as_quat(),(kk.n,1)))
            else: M=kk.D[b_].mean(); d=(kk.D[b_]*M.inv())*POZ[b_] if b_ not in KOLY else None
            if d is None: u,l=KOLY[b_]; q=k0[u].inv()*kk.D[b_] if False else None; d=kk.D[u]*l
            kk.D[b_]=d; kk.q[b_]=d*A.T[b_]
        kk.h=kk.h+[0,0,HZ]; kk.h[:,1]+=ORT_H-kk.h[:,1].mean(); kk.a={x:np.tile(CB['BEKA'][x]*[1,0,1]+[0,STD['BEKA'][x][1],0],(kk.n,1)) for x in kk.a}; T=r['T']; r=paketle(kk,np.zeros(n),np.zeros(n),1); r['T']=T*(.8 if ad=='ComBekle' else 1.6); G[ad]=r
    for ad,p,ac in(('ComDonS45',[(28.7,29.55)],-45),('ComDonS90',[(28.7,30.35)],-90),('ComDonS135',[(28.7,32.4)],-135),('ComDonL45',[(35.3,36.15)],45),('ComDonL90',[(35.3,37.3)],90),('ComDonL135',[(35.3,38.0)],135)):
        o=don(ad,MM,p,ac); k=o['k']; y=k.h[:,1]; k.h[:,1]=ORT_H+(yum(y,3)-y.mean())*.35; k.h[:,2]+=HZ; x=np.repeat(o['x'],2)[:k.n]; x=np.interp(np.arange(k.n),np.arange(len(o['x']))*2,o['x']); G[ad]=paketle(k,x,np.zeros(k.n),4); G[ad]['T']=k.n/60
    G['ComBasla']=yolcu('ComBasla',m1+'C27_CrouchToRun.bvh',.85,2.05,False); G['ComDur']=yolcu('ComDur',m1+'C26_RunToCrouch.bvh',.95,2.7,True,2.0)
    G['Comel']=gecis2('Comel',m1+'A7_Crouch.bvh',.95,2.02,False); G['Kalk']=gecis2('Kalk',m1+'A7_Crouch.bvh',3.62,4.62,True)
    for n in('ComBasla','ComDur','Comel','Kalk'): G[n]['T']=(len(G[n]['q'])-1)/30
    olcu(STD); return C,G
if __name__=='__main__':
    C,G=uret(); pickle.dump((C,{n:{k:v for k,v in g.items() if k!='k'} for n,g in G.items()}),open('com.pkl','wb'))
    J=lambda ad,q,h,**x:dict(ad=ad,q=np.round(q,4).tolist(),h=np.round(h,4).tolist(),kemik=BONES,**x)
    json.dump([J(n,c[0],c[1]) for n,c in C.items()],open('zen/c1.json','w')); json.dump([J(n,g['q'],g['h'],yaw=([float(x)*np.radians(float(n[7:])*(1 if n[6]=='L' else -1)) for x in g['x']] if 'Don' in n else None)) for n,g in G.items()],open('zen/c2.json','w'))

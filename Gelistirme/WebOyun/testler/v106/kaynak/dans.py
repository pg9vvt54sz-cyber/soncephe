"""RP60 “Kelebek Dansı” → aliDansKlip.js:  python3 dans.py CMU_KLASORU ../../../aliDansKlip.js [önizleme.jpg]
Gövde ve bacaklar gerçek kayıttır (CMU Graphics Lab Motion Capture Database, mocap.cs.cmu.edu; ticari kullanım serbest): sağa sola adım ve tek kolun kalkışı 94_13, kollar açılıp kapanarak tam dönüş ve bir ayak geride duruş 05_02.
Kalp için kayıt yoktur: kollar aynı kaydın üstüne iki kemikli IK ile kurulur, parmaklar oyunda (aliDans.js). Basan ayak yerinde kalır; dans başladığı yerde ve yönde biter."""
import sys; from aktar import *; from scipy.spatial.transform import Slerp; from scipy.ndimage import gaussian_filter1d as gf
KL,CIK=sys.argv[1:3]; F=60; CF=24; YAN=('Left_','Right_'); ANK=A.p['Left_Foot'][1]; ORT=lambda t:t*t*(3-2*t); yum_=lambda a,b,x:ORT(np.clip((x-a)/(b-a),0,1))
ESK={**dict(Hips='Hips',Spine='LowerBack',Chest='Spine',UpperChest='Spine1',Neck='Neck1',Head='Head')}
for a,k in(('Left_','Left'),('Right_','Right')): ESK.update({a+'Shoulder':k+'Shoulder',a+'UpperArm':k+'Arm',a+'LowerArm':k+'ForeArm',a+'Hand':k+'Hand',a+'UpperLeg':k+'UpLeg',a+'LowerLeg':k+'Leg',a+'Foot':k+'Foot',a+'Toes':k+'ToeBase'})
M=1/.473*.853  # iskelet birimi → m (Ali'nin bacağı 0,853 m); yalnız eşikler ve yazı için
def oku_(ad): # → D (T duruşuna göre dünya dönüşü), kalça ortası, parmak kökü yerleri; 60 kare/sn
    b=Bvh(KL+'/'+ad+'.bvh'); s=A.bacak/(np.linalg.norm(b.of[b.i('LeftLeg')])+np.linalg.norm(b.of[b.i('LeftFoot')])); t=(np.arange(b.n)-1)*b.dt; g=lambda n:b.g[b.i(n)]
    T=np.arange(0,t[-1]-1e-6,1/F); ik_=lambda v:np.stack([np.interp(T,t[1:],v[1:,i]) for i in range(3)],1); r=dict(n=len(T))
    r['D']={k:Slerp(t[1:],(g(m)*g(m)[0].inv())[1:])(T) for k,m in ESK.items()}; kal=(b.p[:,b.i('LeftUpLeg')]+b.p[:,b.i('RightUpLeg')])/2; r['kal']=ik_(kal)*s
    r['top']={a:ik_(b.p[:,b.i(a[:-1]+'ToeBase')])*s for a in YAN}; z=min(np.percentile(r['top'][a][:,1],10) for a in YAN); r['kal'][:,1]-=z; w=[np.linalg.norm(b.p[1,b.i('LeftUpLeg')]-b.p[1,b.i('RightUpLeg')])*s,np.linalg.norm(A.p['Left_UpperLeg']-A.p['Right_UpperLeg'])]
    e=nrm(r['D']['Hips'].apply(X)*[1,0,1]); 
    for a,i in(('Left_',1),('Right_',-1)): r['top'][a][:,1]-=z; r['top'][a]+=e*(w[1]-w[0])/2*i
    for a in YAN: # köprücük bu kayıtta fazla döner: yarısı alınır
        U=r['D']['UpperChest']; k=U.inv()*r['D'][a+'Shoulder']; r['D'][a+'Shoulder']=U*R.from_rotvec(k.as_rotvec()*.5)
        f=r['D'][a+'Foot']; e_=f.as_euler('YXZ'); r['D'][a+'Foot']=R.from_euler('YXZ',e_*[1,1,.4]); r['D'][a+'Toes']=r['D'][a+'Foot']*(f.inv()*r['D'][a+'Toes'])
    return r
def yon(r,i): v=nrm(r['D']['Hips'].apply(Z)*[1,0,1])[i].mean(0)+nrm(r['D']['UpperChest'].apply(Z)*[1,0,1])[i].mean(0); return np.arctan2(v[0],v[2])
def kes_(r,a,b,zam,yaw,cok=1.): # zam: (0..1)→(0..1) zaman eğrisi ve süre
    sure,eg=zam; n=int(round(sure*F)); t=(a+(b-a)*eg(np.linspace(0,1,n)))*F; ix=np.arange(r['n']); ip=lambda v:np.stack([np.interp(t,ix,v[:,i]) for i in range(3)],1); Q=R.from_euler('y',-yaw)
    o=dict(n=n,D={k:Q*Slerp(ix,v)(t) for k,v in r['D'].items()},kal=Q.apply(ip(r['kal'])),top={k:Q.apply(ip(v)) for k,v in r['top'].items()}); o['kal'][:,1]=DUR-(DUR-o['kal'][:,1])*cok; return o
DUR=0
def bekle(): # oyunun kendi duruşu (aliKlip Bekle): dansın başı ve sonu
    import re,base64; s=open(os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../aliKlip.js')).read(); kl={k[0]:k for k in json.loads(re.search(r'KLIP = (\[\[.*?\]\]);',s).group(1))}; ka=int(re.search(r'KANAL = (\d+)',s).group(1)); v=np.frombuffer(base64.b64decode(re.search(r'VERI = "([^"]+)"',s).group(1)),'<i2').reshape(-1,ka)[kl['Bekle'][1]]
    q={}; 
    for i,b in enumerate(BONES): l=R.from_quat(v[i*4:i*4+4]/32767); q[b]=(q[A.ust[b]] if A.ust[b] else A.parG['Hips'])*l
    h=v[88:91]/16384; h=np.array(h); p=A.fk(q,h); return {b:q[b]*A.T[b].inv() for b in BONES},h,p
BD,BH,BP=bekle(); io=A.G['Hips'].inv().apply((A.p['Left_UpperLeg']+A.p['Right_UpperLeg'])/2-A.p['Hips'])
print('bekle kalça',BH.round(3),'ayaklar',{a:BP[a+'Toes'].round(3).tolist() for a in YAN},'bilek',ANK)
TY=np.mean([BP[a+'Toes'][1] for a in YAN]); DUR=(BP['Left_UpperLeg'][1]+BP['Right_UpperLeg'][1])/2-TY
def durus(n): return dict(n=n,D={b:R.from_quat(np.tile(BD[b].as_quat(),(n,1))) for b in BONES},kal=np.tile((BP['Left_UpperLeg']+BP['Right_UpperLeg'])/2-[0,TY,0],(n,1)),top={a:np.tile(BP[a+'Toes']-[0,TY,0],(n,1)) for a in YAN})
def kay(o,d): o['kal']=o['kal']+d; o['top']={a:v+d for a,v in o['top'].items()}; return o
def ekle(p,s,g,ayak): # geçiş g sn; `ayak` yerinde kalır, öteki ayak kalkıp yeni yerine basar
    k=int(g*F); w=ORT(np.linspace(0,1,k)); d=(p['top'][ayak][-k:].mean(0)-s['top'][ayak][:k].mean(0))*[1,0,1]; kay(s,d); o=dict(n=p['n']+s['n']-k,D={},top={}); kar=lambda x,y:np.concatenate([x[:-k],x[-k:]*(1-w)[:,None]+y[:k]*w[:,None],y[k:]])
    for b in BONES:
        x,y=p['D'][b],s['D'][b]; m=R.concatenate([Slerp([0,1],R.concatenate([x[-k+i],y[i]]))(w[i]) for i in range(k)]); o['D'][b]=R.concatenate([x[:-k],m,y[k:]])
    o['kal']=kar(p['kal'],s['kal']); an=np.zeros(o['n']); an[p['n']-k:p['n']]=np.sin(np.pi*np.linspace(0,1,k))
    for a in YAN: o['top'][a]=kar(p['top'][a],s['top'][a]); f=np.linalg.norm((p['top'][a][-k]-s['top'][a][k-1])*[1,0,1]); o['top'][a][:,1]+=an*min(.045,f*.35)*(a!=ayak)
    return o
d94,d05=oku_('94_13'),oku_('05_02'); dz=lambda t:t
I=lambda a,b:slice(int(a*F),int(b*F))
adim=kes_(d94,10.15,13.62,(3.45,lambda t:t+.045*np.sin(np.pi*np.clip((t-.72)/.28,0,1))**2),yon(d94,I(10.2,13.4)),.42)
y0=yon(d05,I(4.0,4.5)); d5=kes_(d05,4.02,7.15,(3.0,dz),y0,.8)
v=nrm(d5['D']['Hips'].apply(Z)*[1,0,1]); don=np.unwrap(np.arctan2(v[:,0],v[:,2])); print('dönüş %.0f°'%np.degrees(don[-1]-don[0]))
# dönüş tam 360° olur: eksik kalan, dönüş boyunca yayılır (dönen ayağın çevresinde)
son_=yon(dict(D=d5['D']),slice(-10,None)); eks=-son_; pay=np.clip((don-don[0])/(don[-1]-don[0]),0,1)*eks; K=R.from_rotvec(np.outer(pay,Y)); mrk=d5['top']['Right_'].copy(); mrk[:,1]=0
d5['D']={b:K*q for b,q in d5['D'].items()}; d5['kal']=K.apply(d5['kal']-mrk)+mrk; d5['top']={a:K.apply(x-mrk)+mrk for a,x in d5['top'].items()}
yk=yon(d05,I(7.0,8.0)); kalp=kes_(d05,7.10,8.30,(2.35,dz),yk,.8); kap=kes_(d05,8.30,9.28,(.95,dz),yk,.8)
o=durus(int(.34*F)); o=ekle(o,adim,.30,'Right_'); n1=o['n']; o=ekle(o,d5,.44,'Right_'); n2=o['n']; o=ekle(o,kalp,.12,'Right_'); n3=o['n']; o=ekle(o,kap,.10,'Right_'); n4=o['n']; o=ekle(o,durus(int(.42*F)),.36,'Right_')
n=o['n']; print('bölümler (sn): adım',round(n1/F,2),'dönüş',round(n2/F,2),'kalp',round(n3/F,2),'son poz',round(n4/F,2),'toplam',round(n/F,2))
# ---- ayak basışları: yavaş ve alçak parmak kökü yere kilitlenir; kaçıklık yalnız ayak havadayken alınır
BAS={}; top={}
for a in YAN:
    x=gf(o['top'][a],1.5,axis=0); hz=np.linalg.norm(np.gradient(x[:,[0,2]],axis=0),axis=1)*F*M; c=((hz<.42)&(x[:,1]*M<.055))|((hz<.26)&(x[:,1]*M<.32)); i=0
    for d,t in((True,5),(False,6)):
        i=0
        while i<n:
            j=i
            while j<n and c[j]==c[i]: j+=1
            if c[i]!=d and j-i<=t and i>0 and j<n: c[i:j]=d
            i=j
    top[a]=x; BAS[a]=c
def parca(c):
    e=np.flatnonzero(np.diff(np.concatenate([[0],c.astype(int),[0]]))); return e.reshape(-1,2)
# başladığı yere dönüş: bütün yol boyunca, basışlara bölünerek
geri=(BP['Right_Toes']-top['Right_'][-1])*[1,0,1]; sw=~(BAS['Left_']&BAS['Right_']); cum=np.cumsum(sw)/sw.sum(); print('kaçıklık %.2f m'%(np.linalg.norm(geri)*M))
KAY=np.zeros((n,3)); say=0; agr=np.zeros(n)
for a in YAN:
    B=parca(BAS[a]); y=np.zeros((n,3)); w=[]
    for i,(s,e) in enumerate(B):
        yer=np.median(top[a][s:e],0)*[1,0,1]; ht=yer+geri*cum[(s+e)//2]; 
        if s==0: ht=BP[a+'Toes']*[1,0,1]
        if e==n: ht=BP[a+'Toes']*[1,0,1]
        w.append((s,e,ht))
        y[s:e]=ht-top[a][s:e]*[1,0,1]
    for (s0,e0,_),(s1,e1,_) in zip(w[:-1],w[1:]):
        u=ORT(np.linspace(0,1,s1-e0+2))[1:-1,None]; y[e0:s1]=y[e0-1]*(1-u)+y[s1]*u
    top[a]=top[a]+y; top[a][:,1]=np.where(BAS[a],np.minimum(top[a][:,1],.02),np.maximum(top[a][:,1],0)); top[a][:,1]=gf(top[a][:,1],1.5); KAY+=y/2
    print(a,'basış',[(float(round(s/F,2)),float(round(e/F,2))) for s,e,_ in w])
kal=o['kal']+gf(KAY,9,axis=0); D={b:R.from_quat(gf(np.where((np.cumprod(np.concatenate([[1],np.sign((q[1:]*q[:-1]).sum(1))]))[:,None])>0,q,-q),1.6,axis=0)) for b,q in((b,o['D'][b].as_quat()) for b in BONES)}
# ---- kalp: iki el göğsün önünde
kw=yum_(n2/F-.25,n2/F+.42,np.arange(n)/F)*(1-yum_(n3/F-.12,n3/F+.45,np.arange(n)/F)); T_=np.arange(n)/F
k=Klip(); k.fps=F; k.n=n; k.D=D; k.q={b:D[b]*A.T[b] for b in BONES}; k.h=kal+[0,TY,0]-k.q['Hips'].apply(io)
def ayaklar():
    k.a={}
    for a in YAN:
        k.D[a+'Toes']=k.D[a+'Foot']*R.from_rotvec((k.D[a+'Foot'].inv()*k.D[a+'Toes']).as_rotvec()*.6)
        fd=nrm(k.D[a+'Foot'].apply(Z)*[1,0,1]); duz=R.from_rotvec(np.outer(np.arctan2(fd[:,0],fd[:,2]),Y)); w_=gf(BAS[a].astype(float),2); kal=w_*np.clip(np.degrees(np.arcsin(np.clip(k.D[a+'Foot'].apply(Z)[:,1],-1,1)))/4,0,1); k.D[a+'Foot']=R.from_quat([Slerp([0,1],R.concatenate([k.D[a+'Foot'][i],duz[i]]))(kal[i]).as_quat() for i in range(n)]) # basan ayağın burnu havada kalmaz; topuk kalkması kayıttaki gibidir
        k.D[a+'Toes']=R.from_quat([Slerp([0,1],R.concatenate([k.D[a+'Toes'][i],duz[i]]))(w_[i]).as_quat() for i in range(n)])
        t=top[a]+[0,TY,0]; bl=t-(k.D[a+'Foot']*A.T[a+'Foot']).apply(A.of[a+'Toes']); al=np.minimum(bl[:,1]+k.D[a+'Foot'].apply([0,-ANK,-.028])[:,1],t[:,1]-TY); ek=gf(np.maximum(0,-al),1.2); bl[:,1]+=ek; k.a[a]=bl; k.q[a+'Toes']=k.D[a+'Toes']*A.T[a+'Toes']; k.q[a+'Foot']=k.D[a+'Foot']*A.T[a+'Foot']
for a in YAN: # el bileği: kayıttaki savrulma yumuşatılır
    y=(k.D[a+'LowerArm'].inv()*k.D[a+'Hand']).as_rotvec(); y=gf(y*np.minimum(1,1.0/np.maximum(np.linalg.norm(y,axis=1),1e-6))[:,None]*.8,4,axis=0); k.D[a+'Hand']=k.D[a+'LowerArm']*R.from_rotvec(y); k.q[a+'Hand']=k.D[a+'Hand']*A.T[a+'Hand']
ayaklar(); ik(k); p=A.fk(k.q,k.h)
# baş ve gövde: kalpte öne bakar
u_=np.outer(np.sin(2*np.pi*T_/1.9)*.03*kw,Z); 
for b,g in(('Spine',.25),('Chest',.5),('UpperChest',.8),('Neck',.8),('Head',.85)):
    dq=k.D[b]; hd=R.from_rotvec(u_*g)*R.from_euler('x',{'Neck':3,'Head':5}.get(b,0),degrees=True); k.D[b]=R.from_quat([ (Slerp([0,1],R.concatenate([dq[i],hd[i]]))(kw[i]*g)).as_quat() for i in range(n)])
    k.q[b]=k.D[b]*A.T[b]
for a in YAN: # kollar göğse bağlı kalır
    for b in('Shoulder',): k.D[a+b]=k.D['UpperChest']*R.from_rotvec((o['D']['UpperChest'].inv()*o['D'][a+b]).as_rotvec()*(1-.5*kw)[:,None]); k.q[a+b]=k.D[a+b]*A.T[a+b]
p=A.fk(k.q,k.h); gog=k.D['UpperChest']; bk=(p['Left_UpperArm']+p['Right_UpperArm'])/2; nab=1+.03*np.sin(2*np.pi*T_/.62)
for i_,a in enumerate(YAN):
    sg=1-2*i_; l1,l2=np.linalg.norm(A.of[a+'LowerArm']),np.linalg.norm(A.of[a+'Hand']); U,L,E=a+'UpperArm',a+'LowerArm',a+'Hand'; S0=p[U]
    HED=bk+gog.apply(np.stack([sg*.0775/M*nab,np.full(n,.005/M),np.full(n,.285/M)],1)); v=HED-S0; d=np.clip(np.linalg.norm(v,axis=1),.05,(l1+l2)*.995); e=nrm(v); h=gog.apply([sg*.78,-.62,-.05]); h=nrm(h-(h*e).sum(1)[:,None]*e); ca=np.clip((l1*l1+d*d-l2*l2)/(2*l1*d),-1,1); dr=S0+e*(l1*ca)[:,None]+h*(l1*np.sqrt(1-ca**2))[:,None]; bl=S0+e*d[:,None]
    def yonel(b,v_,c): m=k.q[b].apply(nrm(A.of[c])); ax=np.cross(m,v_); s_=np.linalg.norm(ax,axis=1); return R.from_rotvec(ax/np.maximum(s_,1e-9)[:,None]*np.arctan2(s_,(m*v_).sum(1))[:,None])*k.q[b]
    qU=yonel(U,nrm(dr-S0),L); 
    # el: parmak yönü içe-yukarı, avuç içi öteki ele ve aşağı bakar; önkol elin dönüşünün yarısını alır
    t_=np.radians(48); f=np.array([-sg*np.cos(t_),np.sin(t_),.10]); f/=np.linalg.norm(f); av=np.array([-sg*np.sin(t_),-np.cos(t_),0]); av-=av@f*f; av/=np.linalg.norm(av)
    f0=np.array([sg,0,0.]); av0=-Y; ce=lambda x,y:np.stack([x,y,np.cross(x,y)],-1); DE=gog*R.from_matrix(ce(f,av)@ce(f0,av0).T); qE=DE*A.T[E]
    qL0=yonel(L,nrm(bl-dr),E); y_=nrm(bl-dr); fk_=(DE*(qL0*A.T[L].inv()).inv()).as_rotvec(); bur=(fk_*y_).sum(1); qL=R.from_rotvec(y_*(bur*.5)[:,None])*qL0
    for b,q in((U,qU),(L,qL),(E,qE)): 
        u=A.ust[b]; yr=k.q[u].inv()*k.q[b] if b==U else yr2; hy=(k.q[u].inv()*q) if b==U else hy2
        if b==U: a_yr,a_hy=yr,hy; son=k.q[u]
        else: a_yr,a_hy=yr,hy
        r_=R.from_quat([Slerp([0,1],R.concatenate([a_yr[i],a_hy[i]]))(kw[i]).as_quat() for i in range(n)]); nxt={U:L,L:E}.get(b)
        if nxt: yr2=k.q[b].inv()*k.q[nxt]; hy2=q.inv()*{L:qL,E:qE}[nxt]
        yeni=son*r_; k.q[b]=yeni; son=yeni
p=A.fk(k.q,k.h)
# ---- ölçüm
for a in YAN:
    c=BAS[a]; tt=p[a+'Toes'][:,[0,2]]; kayma=max((np.ptp(tt[s+2:e-2],0).max() for s,e in parca(c) if e-s>8),default=0)*M*100; print(a,'basarken en çok kayma %.2f cm'%kayma,'en alçak %.2f cm'%((p[a+'Toes'][:,1].min()-TY)*M*100),'IK %.2f cm'%(np.abs(p[a+'Foot']-k.a[a]).max()*M*100))
h_=np.array([np.degrees((k.q[b][1:]*k.q[b][:-1].inv()).magnitude())*F for b in BONES]); print('en hızlı eklem',BONES[h_.max(1).argmax()],'%.0f°/sn'%h_.max(),'kare',round(h_.max(0).argmax()/F,2)); print('başlangıç-son farkı %.2f cm'%(np.linalg.norm(k.h[0]-k.h[-1])*M*100))
Q,H=yerel(k); m=int(round((n-1)/F*CF))+1; t=np.linspace(0,n-1,m); Q=np.stack([Slerp(np.arange(n),R.from_quat(Q[:,j]))(t).as_quat() for j in range(22)],1); H=np.stack([np.interp(t,np.arange(n),(A.parG['Hips'].inv().apply(H))[:,i]) for i in range(3)],1)
for i in range(1,m): s=np.sign((Q[i]*Q[i-1]).sum(-1,keepdims=True)); s[s==0]=1; Q[i]*=s
V=np.round(np.concatenate([Q.reshape(m,-1)*32767,H*16384],1)); assert np.abs(V).max()<32768; import base64
AN=dict(sure=round((n-1)/F,3),adim=round(n1/F,2),kol=round(n1/F-.35,2),don=round(n1/F+1.0,2),kalp=round(n2/F+.42,2),birak=round(n3/F-.12,2),son=round(n4/F,2)); print(m,'örnek',AN)
open(CIK,'w').write('''// SON CEPHE – RP60 “Kelebek Dansı” klibi. Üretici: Gelistirme/WebOyun/testler/v106/kaynak/dans.py (elle değiştirilmez).
// Kaynak: Carnegie Mellon University Graphics Lab Motion Capture Database, mocap.cs.cmu.edu (ticari kullanım serbest): 94_13 (adımlar, kolun kalkışı), 05_02 (dönüş, duruş). Kalpte kolların kaydı yoktur, IK ile kuruldu.
// örnek: 22 kemik × dönüş(4) · kalça(3). DANS: örnek sayısı ve anlar (sn)
export const DANS = '''+json.dumps(dict(n=m,**AN))+''';
export const DVERI = "'''+base64.b64encode(V.astype('<i2').tobytes()).decode()+'";\n'); print(os.path.getsize(CIK)//1024,'KB')
if len(sys.argv)>3:
    from PIL import Image,ImageDraw; mk=26; w,h=72,140; im=Image.new('RGB',(w*mk,h*4),'white'); g=ImageDraw.Draw(im); Zn=[(['Left_Toes','Left_Foot','Left_LowerLeg','Left_UpperLeg','Hips'],(40,90,230)),(['Right_Toes','Right_Foot','Right_LowerLeg','Right_UpperLeg','Hips'],(220,60,40)),(['Left_Hand','Left_LowerArm','Left_UpperArm','Neck'],(40,140,250)),(['Right_Hand','Right_LowerArm','Right_UpperArm','Neck'],(250,110,60)),(['Hips','UpperChest','Neck','Head'],(40,40,40))]
    for j in range(mk*2):
        i=int(j*(n-1)/(mk*2-1)); st=j//mk*2
        for r in(0,1):
            f=lambda b:((j%mk)*w+w/2+(-p[b][i,0] if r==0 else p[b][i,2])*105,(st+r)*h+h-8-p[b][i,1]*118)
            for z,c in Zn: g.line([f(b) for b in z],fill=c,width=3)
            for a in YAN: q0=p[a+'Hand'][i]+k.q[a+'Hand'][i].apply(nrm(A.of[a+'Hand']))*.09; g.line([f(a+'Hand'),((j%mk)*w+w/2+(-q0[0] if r==0 else q0[2])*105,(st+r)*h+h-8-q0[1]*118)],fill=(0,160,60),width=2)
            x,y=f('Head'); g.ellipse([x-5,y-10,x+5,y+2],outline=(0,0,0))
        g.text(((j%mk)*w+2,st*h+1),'%.1f'%(i/F),fill=(0,0,0))
    im.save(sys.argv[3])

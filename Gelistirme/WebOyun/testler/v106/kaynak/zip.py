"""(110) Zıplama, düşme ve iniş klipleri → aliZipKlip.js. Kalkış (çöküş → ayak kesilir), uçuş ve iniş ayrı ayrı örneklenir; yükseklik oyunun fiziğinden gelir."""
import sys,json,pickle,base64; from paket import *
GEC=pickle.load(open('gec.pkl','rb')); B0=GEC['Bekle']; BQ=B0['q'][0]; IX={b:i for i,b in enumerate(BONES)}; M=.535
def dunya(q):
    g={}
    for i,b in enumerate(BONES): u=A.ust[b]; g[b]=(g[u] if u else A.parG['Hips'])*R.from_quat(q[i])
    return g
BG=dunya(BQ); BP=A.fk(BG,B0['h'][0]); BA={a:BP[a+'Foot'] for a in('Left_','Right_')}; BO=(BA['Left_']+BA['Right_'])/2*[1,0,1]; BH=B0['h'][0]
KOLK=[a+b for a in('Left_','Right_') for b in('Shoulder','UpperArm','LowerArm','Hand')]
fyaw=lambda r:np.arctan2(r.apply(Z)[...,0],r.apply(Z)[...,2])
def tabany(k,a): return noktalar(k,a)[...,1].min(1)
def al(f,t0,t1,ayna=False,dur=True,iniT=.75,cok=1,kol=.6,yon=0):
    k=yukle(f,ayna); i0,i1=int(t0*60),int(t1*60); m=np.minimum(tabany(k,'Left_'),tabany(k,'Right_')); z=np.percentile(m[max(0,i0-60):i1+60],15)
    za=m[i0-14:i0+1].min(); zb=m[i1:i1+15].min()
    while m[i0]-za>.01: i0-=1
    while m[i1]-zb>.01: i1+=1
    w=int((.45 if dur else .2)*60); d0=i0-w+int(np.argmin(k.h[i0-w:i0,1])); son=min(k.n-1,i1+int(iniT*60)); k=kes(k,np.arange(d0,son+1)); T0,T1=i0-d0,i1-d0; n=k.n
    for a in k.a: k.a[a][:,1]-=z
    k.h[:,1]-=z
    # yön: gövde ileri bakar; uçuş boyunca dönme alınır
    g=govde(k); g=yum(g,3); donusle(k,Yd(-g))
    # yatay: donusle dünyadaki yolu da döndürdü; kalçaya göre ayaklar korunur
    yolh=k.h*[1,0,1]
    for a in k.a: k.a[a]=k.a[a]-yolh
    k.h=k.h*[0,1,0]
    t=np.arange(n); hu=np.interp(t,[T0,T1],[0,1])
    if dur:
        # yerdeyken: iki ayak bekleme duruşundaki yerinde; kalça ayaklara göre kayıttaki gibi
        for a in('Left_','Right_'):
            hy=float(fyaw(BG[a+'Foot']*A.T[a+'Foot'].inv())); dy=np.unwrap(hy-fyaw(k.D[a+'Foot'])); dy=(dy+np.pi)%(2*np.pi)-np.pi; dy=np.where((t>T0)&(t<T1),np.interp(t,[T0,T1],[dy[T0],dy[T1]]),dy); r=Yd(dy); print('   ayak yönü',a,np.degrees(dy[[0,T0,T1,-1]]).round())
            for b in('Foot','Toes'): k.D[a+b]=r*k.D[a+b]; k.q[a+b]=r*k.q[a+b]
        H=np.zeros((n,3)); or_=lambda i:(k.a['Left_'][i]+k.a['Right_'][i])/2*[1,0,1]
        for i in range(n):
            if i<=T0: H[i]=-or_(i)
            elif i>=T1: H[i]=-or_(i)
            else: s=hu[i]; H[i]=-or_(T0)*(1-s)-or_(T1)*s
        ofs={a:{} for a in k.a}
        for a in k.a:
            e0=[BA[a]-(k.a[a][i]+H[i]+BO) for i in range(n)]; e0=np.array(e0)*[1,0,1]
            E=np.where((t<=T0)[:,None],e0,np.where((t>=T1)[:,None],e0,e0[T0]*(1-hu[:,None])+e0[T1]*hu[:,None])); k.a[a]=k.a[a]+H+BO+E
        k.h=k.h+H+BO
    # yükseklik: uçuşta kök fiziği izler, kalça köke göre kalkış ve iniş yüksekliği arasında kalır
    y0,y1=k.h[T0,1],k.h[T1,1]; yb=y0*(1-hu)+y1*hu; uc=(t>T0)&(t<T1); fark=np.where(uc,k.h[:,1]-yb,0)
    k.h[:,1]-=fark
    for a in k.a: k.a[a][:,1]-=fark
    # taban yere tam değer (yerde olan evrelerde)
    for a in k.a:
        p=tabany(k,a); yer=~uc; p2=np.where(yer&(p<.02),p,0) if not dur else np.where(yer,p,0); k.a[a][:,1]-=np.where(uc,p2[T0]*(1-hu)+p2[T1]*hu,p2)
    if cok!=1: h1=k.h[T1:,1]; k.h[T1:,1]=h1-np.maximum(0,h1[0]-h1)*(cok-1)
    k.T0,k.T1=T0,T1; ik(k); q,h=yerel(k)
    for b in KOLK:
        i=IX[b]; e=(R.from_quat(BQ[i]).inv()*R.from_quat(q[:,i])).as_rotvec(); q[:,i]=(R.from_quat(BQ[i])*R.from_rotvec(e*kol)).as_quat()
    return q,h,T0,T1
def orn(q,h,a,b,n):
    from scipy.spatial.transform import Slerp
    t=np.linspace(a,b,n); x=np.arange(len(q)); o=np.stack([Slerp(x,R.from_quat(q[:,j]))(t).as_quat() for j in range(NB)],1); return o,np.stack([np.interp(t,x,h[:,c]) for c in range(3)],1)
def ayakyum(p,s=1.6):
    "kayıttaki bilek ve parmak ucu titremesi: yerel dönüşler yumuşatılır"
    from scipy.ndimage import gaussian_filter1d
    q=p[0].copy()
    for b in [a+c for a in('Left_','Right_') for c in('Foot','Toes')]:
        i=IX[b]; x=q[:,i].copy()
        for t in range(1,len(x)): x[t]*=1 if x[t]@x[t-1]>=0 else -1
        y=gaussian_filter1d(x,s,axis=0,mode='nearest'); y[0],y[-1]=x[0],x[-1]; y[1]=(y[1]+x[1])/2; y[-2]=(y[-2]+x[-2])/2; q[:,i]=y/np.linalg.norm(y,axis=1,keepdims=True)
    return q,p[1]
def kar(p,r,w):
    "iki örneklenmiş parçanın karışımı"
    q=np.stack([(R.from_quat(p[0][:,j])*R.from_rotvec((R.from_quat(p[0][:,j]).inv()*R.from_quat(r[0][:,j])).as_rotvec()*w)).as_quat() for j in range(NB)],1); return q,p[1]*(1-w)+r[1]*w
def ayna(p):
    k=Klip(); q,h=p; G=[dunya(x) for x in q]; m=lambda r:R.from_quat(r.as_quat()*[1,-1,-1,1]); o=np.zeros_like(q)
    for t,g in enumerate(G):
        D={b:g[b]*A.T[b].inv() for b in BONES}; n={b:m(D[ters(b)])*A.T[b] for b in BONES}
        for b in BONES: u=A.ust[b]; o[t,IX[b]]=((n[u] if u else A.parG['Hips']).inv()*n[b]).as_quat()
    return o,h*[-1,1,1]
NK_,NU,NI=6,16,16
P={}
def koy(ad,p,T,tip): P[ad]=(p[0],p[1],T,tip)
def uc(ad,s,iniT,inad=None,**kw):
    f,a,b=s; q,h,T0,T1=al(f,a,b,iniT=iniT,**kw); k=orn(q,h,0,T0,NK_); u=ayakyum(orn(q,h,T0,T1,NU)); i=orn(q,h,T1,len(q)-1,NI); print(ad,'çöküş %.0f cm'%((k[1][-1,1]-k[1][0,1])/M*100),'uçuş',round((T1-T0)/60,2),'iniş çökme %.0f cm'%((i[1][0,1]-i[1][:,1].min())/M*100),'kalça',np.round(u[1][[0,8,-1]],3).tolist()); return k,u,i,(len(q)-1-T1)/60
J1='emm/jumps.bvh'; J2='emm/jump_extra.bvh'
k,u,i,t=uc('Dur',(J1,4.78,5.38),.85,kol=.55); koy('Dur_K',k,0,0); koy('Dur_U',u,0,1); koy('In_Normal',i,t,2); DURK,DURU=k,u
k,u,i,t=uc('Ileri',(J2,9.20,9.77),.85,kol=.5); koy('Ileri_K',k,0,0); koy('Ileri_U',u,0,1)
_,_,i,t=uc('Sert',(J2,23.30,23.87),1.0,kol=.6,cok=1.45); koy('In_Sert',i,t*1.05,2)
_,_,i,t=uc('Hafif',('tfj/TwoFootJump_SW.bvh',54.92,55.15),.55,kol=.8); koy('In_Hafif',i,t,2)
k,u,i,t=uc('Yan',('sr/TwoFootJump_SR.bvh',14.82,15.12),.3,kol=.9); k=ayna(kar(k,DURK,.45)); u=ayna(kar(u,DURU,.4)); koy('Yan_S_K',k,0,0); koy('Yan_S_U',u,0,1); koy('Yan_L_K',ayna(k),0,0); koy('Yan_L_U',ayna(u),0,1)
k,u,i,t=uc('Geri',('tfj/TwoFootJump_BW.bvh',18.13,18.37),.3,kol=.9); koy('Geri_K',kar(k,DURK,.45),0,0); koy('Geri_U',kar(u,DURU,.35),0,1)
for ad,s in(('Yuru',(J1,24.73,25.03)),('Kos',(J1,52.65,53.10)),('Depar',(J1,65.93,66.47))):
    k,u,i,t=uc(ad,s,.32,dur=False,kol=.8)
    for y in('S','L'): # S: sağ ayakla kalkar, sol ayakla iner
        for n,p,T,tip in((ad+'_%s_K',k,0,0),(ad+'_%s_U',u,0,1),('In_'+ad+'_%s',i,t,2)): koy(n%y,p if y=='S' else ayna(p),T,tip)
# düşme döngüsü: kaydı yoktur. Kayıttaki alçalma duruşundan; kollar dengeler, bacaklar sırayla ağır ağır itilir
def dusme(n=32):
    q0,h0=DURU[0][11],DURU[1][11]; G=dunya(q0); O=np.zeros((n,NB,4)); ph=np.arange(n)/n*2*np.pi
    for t in range(n):
        g=dict(G); don_=lambda bs,r:[g.__setitem__(b,r*g[b]) for b in bs]; s,c=np.sin(ph[t]),np.cos(ph[t]); e=lambda x,y,z:R.from_euler('yxz',[y,x,z],degrees=True)
        ust=['Spine','Chest','UpperChest','Neck','Head']+KOLK; don_(ust,e(7+1.5*np.sin(ph[t]),1.5*s,1.2*c)); don_(['Neck','Head'],e(4,0,0))
        for a,x in(('Left_',1),('Right_',-1)):
            f=ph[t]+(0 if x>0 else np.pi*.86); kl=[a+b for b in('UpperArm','LowerArm','Hand')]; don_(kl,e(-16+8*np.sin(f),0,x*(3+6*np.cos(f)))); don_([a+'LowerArm',a+'Hand'],e(-38+7*np.cos(f),0,0))
            f2=ph[t]+(0 if x<0 else np.pi); bc=[a+b for b in('UpperLeg','LowerLeg','Foot','Toes')]; don_(bc,e(-7+15*np.sin(f2),0,x*3)); don_(bc[1:],e(12+14*np.sin(f2-1.1),0,0)); don_(bc[2:],e(8+4*np.sin(f2-1.5),0,0))
        for b in BONES: u=A.ust[b]; O[t,IX[b]]=((g[u] if u else A.parG['Hips']).inv()*g[b]).as_quat()
    return O,np.tile(h0,(n,1))
koy('Dusme',dusme(),1.25,3)
if __name__=='__main__':
    pickle.dump(P,open('zip.pkl','wb')); T=[]; D=[]; o=0
    for n,(q,h,t,tip) in P.items():
        q=q.copy()
        for i in range(1,len(q)): s=np.sign((q[i]*q[i-1]).sum(-1,keepdims=True)); s[s==0]=1; q[i]*=s
        D.append(np.concatenate([q.reshape(len(q),-1)*32767,h*16384],1)); T.append([n,o,len(q),round(t,3)]); o+=len(q)
    X=np.round(np.concatenate(D)); assert np.abs(X).max()<32768; print(o,'örnek')
    open(sys.argv[1],'w').write('''// SON CEPHE – (110) Ali'nin zıplama, düşme ve iniş klipleri. Üretici: Gelistirme/WebOyun/testler/v106/kaynak/zip.py (elle değiştirilmez).
// Kaynaklar: Environment-aware Motion Matching veri kümesi, Ponton, Andrews, Andújar ve Pelechano, zenodo.org/records/17220516 (CC BY 4.0) · The 100STYLE Dataset, Ian Mason ve ark., zenodo.org/records/8127870 (CC BY 4.0): yan, geri ve hafif iniş. Dusme (düşme döngüsü) kayıt değildir: kayıttaki alçalma duruşundan üretildi.
// örnek: 22 kemik × dönüş(4) · kalça(3). satır: ad, ilk örnek, örnek sayısı, süre (sn). _K kalkış (çöküş → ayak kesilir), _U uçuş (kesilme → değme), In_ iniş
export const ZKLIP = '''+json.dumps(T)+''';
export const ZKANAL = 91, ZVERI = "'''+base64.b64encode(X.astype('<i2').tobytes()).decode()+'";\n'); print(os.path.getsize(sys.argv[1])//1024,'KB')
    O=[]
    par=A.parG['Hips'].inv()
    for n in('Dur','Ileri','Yan_S','Geri','Yuru_S','Kos_S','Depar_S'):
        L_={'Dur':'In_Normal','Yuru_S':'In_Yuru_S','Kos_S':'In_Kos_S','Depar_S':'In_Depar_S','Ileri':'In_Sert','Yan_S':'In_Hafif','Geri':'In_Hafif'}[n]; q=np.concatenate([P[n+'_K'][0][[0,3]],P[n+'_U'][0][[0,3,7,11,15]],P[L_][0][[2,4,7,11,15]]]); h=np.concatenate([P[n+'_K'][1][[0,3]],P[n+'_U'][1][[0,3,7,11,15]]+np.array([[0,y,0] for y in(0,.15,.2,.15,0)]),P[L_][1][[2,4,7,11,15]]])
        O.append(dict(ad=n+' > '+L_,yan=0 if 'Yan' in n else 1,kemik=BONES,q=q.round(5).tolist(),h=par.apply(h).round(5).tolist()))
    q,h,_,_=P['Dusme']; O.append(dict(ad='Dusme',yan=0,kemik=BONES,q=q[::2].round(5).tolist()[:12],h=par.apply(h[::2]+[0,.1,0]).round(5).tolist()[:12])); json.dump(O,open('zc.json','w'))

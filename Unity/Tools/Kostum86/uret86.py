# (86) iki kıyafeti (Firavun X, Kuzgun X) oyunun iskeletine bağlar: A duruşundaki iskeletsiz ağ → kemik ağırlıkları → her karakterin dinlenme duruşu → kostum50.js dosyaları.
# kullanım: python uret86.py firavun.glb kuzgun.fbx kuzgun_dokular web_kökü çalışma_klasörü [firavunx|kuzgunx]   (kademe.mjs önce/sonra kendisi çağrılır)
import sys,os,json,struct,subprocess; sys.dont_write_bytecode=True; sys.path.insert(0,os.path.dirname(os.path.abspath(__file__)))
import numpy as np; from PIL import Image,ImageFilter; from kaynak86 import glb,fbx,norm
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
GLB,FBX,DOK,WEB,IS=sys.argv[1:6]; TEK=sys.argv[6:] or ['firavunx','kuzgunx']; KARLAR=['Can','Ali','Askim','Elif','Ahu','Aysun','Kumru']
V=lambda *a:np.array(a,float); PAR=['Thumb','Index','Middle','Ring','Pinky']; BOG=['Proximal','Intermediate','Distal']
# kaynağın eklem yerleri (m, sol taraf; ölçülerek bulundu). İki kıyafet aynı gövdededir
SOL={'Shoulder':V(.03,1.47,-.03),'UpperArm':V(.165,1.46,-.045),'LowerArm':V(.313,1.262,-.028),'Hand':V(.445,1.10,.065),'UpperLeg':V(.098,.955,-.01),'LowerLeg':V(.142,.50,-.02),'Foot':V(.168,.115,-.06),'Toes':V(.18,.03,.06)}
ORTA={'Hips':V(0,1.0,-.01),'Spine':V(0,1.07,-.02),'Chest':V(0,1.19,-.03),'UpperChest':V(0,1.31,-.04),'Neck':V(0,1.52,-.03),'Head':V(0,1.60,-.005)}
UCP={'Thumb':[V(.440,1.065,.105),V(.434,1.022,.150),V(.434,.985,.183)],'Index':[V(.474,1.012,.139),V(.492,.972,.162),V(.500,.935,.178)],'Middle':[V(.491,1.012,.122),V(.510,.968,.143),V(.520,.927,.157)],'Ring':[V(.503,1.015,.105),V(.522,.970,.124),V(.534,.930,.136)],'Pinky':[V(.505,1.022,.085),V(.520,.982,.098),V(.531,.943,.105)]}
def parmakYol(a): # (dip, orta, uç) → üç eklem + uç
    d,o,u=UCP[a]; return [d,o,o+(u-o)*.45,u]
KEMIK=list(ORTA)+[y+k for y in('Left_','Right_') for k in list(SOL)+[p+b for p in PAR for b in BOG]]
AY=V(-1,1,1); KS=dict(ORTA)
for k,p in SOL.items(): KS['Left_'+k]=p; KS['Right_'+k]=p*AY
for a in PAR:
    for b,p in zip(BOG,parmakYol(a)): KS['Left_'+a+b]=p; KS['Right_'+a+b]=p*AY
NO={k:i for i,k in enumerate(KEMIK)}; ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def doksaz(T,n): a=np.concatenate([T[:,[0,1]],T[:,[1,2]]]); return connected_components(coo_matrix((np.ones(len(a)),(a[:,0],a[:,1])),(n,n)),False)
def cokHat(p,Y): # çok parçalı hatta en yakın yer: uzaklık, boyca konum
    d=np.full(len(p),9.); s=np.zeros(len(p)); L=0
    for a,b in zip(Y,Y[1:]):
        ab=b-a; l=np.linalg.norm(ab); t=np.clip(((p-a)@ab)/l/l,0,1); e=np.linalg.norm(p-a-t[:,None]*ab,axis=1); m=e<d; d[m]=e[m]; s[m]=L+t[m]*l; L+=l
    return d,s
def govdeAgirlik(p): # gövdeye oturan yüzeyin ağırlığı (sağ taraf aynadan)
    W=np.zeros((len(p),len(KEMIK))); sol=p[:,0]>=0; q=p*np.where(sol,1,-1)[:,None]**np.array([1,0,0]); x,y,z=q.T
    # orta hat
    s=[('Hips',None),('Spine',1.09),('Chest',1.20),('UpperChest',1.32),('Neck',1.535),('Head',1.60)]; g=[.07,.06,.06,.03,.03]; O=np.zeros((len(p),6)); O[:,0]=1
    for i,((k,e),w) in enumerate(zip(s[1:],g)): t=ss(e-w,e+w,y); O[:,i+1]=O[:,i]*t; O[:,i]*=1-t
    # kol: koltuk altından geçen ayırma çizgisi
    c=[V(.150,1.60),V(.192,1.37),V(.30,1.04),V(.36,.80)]; r=np.stack([x,y],1); d=np.full(len(p),9.); isr=np.zeros(len(p))
    for a,b in zip(c,c[1:]): ab=b-a; t=np.clip(((r-a)@ab)/(ab@ab),0,1); f=r-a-t[:,None]*ab; e=np.linalg.norm(f,axis=1); m=e<d; d[m]=e[m]; isr[m]=np.where(ab[0]*f[m,1]-ab[1]*f[m,0]>0,1,-1)
    kol=ss(-.045,.04,d*isr)*(y>.8); omz=ss(.05,.15,x)*ss(1.33,1.46,y)*(1-ss(1.52,1.58,y))*.75*(1-kol)
    T=lambda k:SOL[k]; du=lambda a,b:(T(b)-T(a))/np.linalg.norm(T(b)-T(a)); dir_=ss(-.045,.045,(q-T('LowerArm'))@((du('UpperArm','LowerArm')+du('LowerArm','Hand'))/np.linalg.norm(du('UpperArm','LowerArm')+du('LowerArm','Hand')))); bil=ss(-.022,.022,(q-T('Hand'))@du('LowerArm','Hand'))
    # bacak
    by=.965+.25*np.abs(x-.1); bac=1-ss(by-.10,by+.05,y); bac=bac*ss(-.005,.035,x)+.5*bac*(1-ss(-.005,.035,x)); diz=1-ss(.455,.545,y); ayk=1-ss(.09,.145,y+ .15*(z+.06)); ucu=ss(.02,.07,z)*ayk
    B={}; B['UpperLeg']=bac*(1-diz); B['LowerLeg']=bac*diz*(1-ayk); B['Foot']=bac*ayk*(1-ucu); B['Toes']=bac*ucu
    gv=(1-kol)*(1-omz); W[:,:6]=O*(gv*(1-bac))[:,None]; El=kol*dir_*bil
    for i in range(len(p)):
        Y='Left_' if sol[i] else 'Right_'; w=W[i]; w[NO[Y+'Shoulder']]+=omz[i]*(1-bac[i]); w[NO[Y+'UpperArm']]+=kol[i]*(1-dir_[i]); w[NO[Y+'LowerArm']]+=kol[i]*dir_[i]*(1-bil[i]); w[NO[Y+'Hand']]+=El[i]
        for k,v in B.items(): w[NO[Y+k]]+=v[i]*(1-kol[i])
    # orta çizgide iki bacak eşit pay alır
    m=np.abs(p[:,0])<.035
    for k in B: a,b=NO['Left_'+k],NO['Right_'+k]; t=ss(-.035,.035,p[m,0]); f=W[m,a]+W[m,b]; f=f*np.where(np.abs(p[m,0])<.035,1,1); W[m,a]=f*t; W[m,b]=f*(1-t)
    # parmaklar
    D=[]; Sx=[]
    for a in PAR: e,s_=cokHat(q,parmakYol(a)); D.append(e); Sx.append(s_)
    D=np.array(D); en=D.argmin(0)
    for i in np.where(El>.98)[0]:
        a=PAR[en[i]]; Y=parmakYol(a); L=np.cumsum([0]+[np.linalg.norm(b-c_) for b,c_ in zip(Y,Y[1:])]); s_=Sx[en[i]][i]; t0=(q[i]-Y[0])@(Y[1]-Y[0])/L[1]; f=ss(-.012,.010,np.array([t0]))[0]; k1=ss(L[1]-.008,L[1]+.008,np.array([s_]))[0]; k2=ss(L[2]-.006,L[2]+.006,np.array([s_]))[0]; y_='Left_' if sol[i] else 'Right_'; h=W[i,NO[y_+'Hand']]
        W[i,NO[y_+'Hand']]=h*(1-f)
        for b,v in zip(BOG,(f*(1-k1),f*k1*(1-k2),f*k1*k2)): W[i,NO[y_+a+b]]+=h*v
    return W/W.sum(1,keepdims=True)
def dort(W): # köşe başına dört kemik
    i=np.argsort(-W,1)[:,:4]; w=np.take_along_axis(W,i,1); w/=w.sum(1,keepdims=True); a=np.floor(w*255+.5).astype(int); a[:,0]+=255-a.sum(1); i[a==0]=0; return i.astype('u1'),a.astype('u1')
# ---- parça kuralları: ada (ayrık parça) → 'govde' yüzey | 'sert' tek ağırlık | 'kumas' (kemik, askı yüksekliği) | sabit kemik karışımı
def sabit(**k): w=np.zeros(len(KEMIK)); [w.__setitem__(NO[a],v) for a,v in k.items()]; return w/w.sum()
def yanli(c,k): return ('Left_' if c>0 else 'Right_')+k
def bagla(kim,L):
    P=[];UV=[];T=[];W=[];SAL=[];N=[];n0=0
    for q in L:
        p=q['p']; t=q['t']; u,ters=np.unique(np.round(p,4),axis=0,return_inverse=True); ters=ters.reshape(-1); c,l=doksaz(ters[t],len(u)); say=np.bincount(l[ters[t][:,0]],minlength=c); w=govdeAgirlik(u); sal=np.zeros((len(u),4)); kum=np.zeros(len(u)); ad=q['ad']
        for a in range(c):
            m=l==a; e=u[m]; lo,hi=e.min(0),e.max(0); o=(lo+hi)/2; k=None; ku=None
            if ad in('Object_0','Object_4','Mask') or lo[1]>1.56: k=sabit(Head=1)
            if ad=='Object_0' and hi[2]<.06 and say[a] in(65,111): ku=dict(ust=hi[1]-.03,esnek=.45 if say[a]==111 else .3,bacak=0,arac=0,k=sabit(Head=1))
            if ad=='Object_1': k='govde'
            if ad=='Object_2':
                if say[a]==1929: ku=dict(ust=.97,esnek=.55,bacak=1,arac=.35,k=sabit(Hips=1))
                elif say[a]==1850: k='govde'
                elif say[a]==412: k=sabit(**{yanli(o[0],'LowerLeg'):.62,yanli(o[0],'UpperLeg'):.38})
                elif hi[1]<.5: k=sabit(**{yanli(o[0],'LowerLeg'):1})
                elif say[a]==326: ku=dict(ust=1.03,esnek=.6,bacak=1,arac=.4,k=sabit(Hips=1))
                elif say[a]==142: ku=dict(ust=.98,esnek=.7,bacak=1,arac=.45,k=sabit(Hips=1))
                elif hi[1]<.99 and abs(o[0])>.1: k=sabit(**{yanli(o[0],'UpperLeg'):.8,'Hips':.2}) # kalçadan sarkan levha ve püsküller uylukla döner
                elif say[a]==188: k=sabit(**{yanli(o[0],'UpperLeg'):.3,'Hips':.7})
                else: k=sabit(Hips=1) if o[1]<1.12 else 'sert'
            if ad=='Object_3':
                if say[a] in(3790,998): k='govde'
                elif say[a]==353: ku=dict(ust=1.40,esnek=.65,bacak=.8,arac=.6,k=sabit(UpperChest=.75,Chest=.25))
                elif say[a]==418 or(abs(o[0])>.25 and o[1]>1.4): k=sabit(**{yanli(o[0],'UpperArm'):.5,yanli(o[0],'Shoulder'):.5})
                elif say[a]==167: k=sabit(**{yanli(o[0],'LowerArm'):1})
                else: k='sert'
            if ad=='Wings': ku=dict(ust=1.36,esnek=.55,bacak=.8,arac=.6,k=sabit(UpperChest=.8,Chest=.2))
            if ad=='Pant':
                if hi[1]>.78 and lo[1]<.93 and say[a]<1000 and hi[1]-lo[1]>.12: ku=dict(ust=min(hi[1]-.03,.99),esnek=.55,bacak=1,arac=.4,k=sabit(Hips=1))
                elif say[a]>300: k='govde'
                elif hi[1]<.78: k='sert' if lo[1]<.44 or hi[1]<.5 else sabit(**{yanli(o[0],'UpperLeg'):.6,yanli(o[0],'LowerLeg'):.4}) if lo[1]<.5 else sabit(**{yanli(o[0],'UpperLeg'):.85,'Hips':.15})
                else: k=sabit(Hips=1)
            if ad=='Top': k=k if k is not None else 'govde' if say[a]>260 or abs(o[0])>.4 and o[1]<1.12 else 'sert'
            if ku:
                w[m]=ku['k']; h=np.clip(ku['ust']-e[:,1],0,.8*1.0*1.8); f=ss(0,.18,h); sal[m]=np.stack([ku['esnek']*f,h,ku['bacak']*ss(.05,.16,h),ku['arac']*f],1); kum[m]=1
            elif isinstance(k,str) and k=='sert': r=w[m].mean(0); r[r<.08]=0; w[m]=r/r.sum()
            elif isinstance(k,np.ndarray): w[m]=k
        P.append(p);W.append(w[ters]);SAL.append(np.c_[sal,kum][ters]);T.append(t+n0);UV.append(q['uv']);N.append(koseN(p,t)); n0+=len(p)
    return [np.concatenate(a) for a in(P,UV,T,W,SAL,N)]
def koseN(p,t,aci=55): # yumuşak yüzey yönü: aynı yerdeki köşeler, araları aci'dan küçükse birleşir
    n=norm(p,t); u,i=np.unique(np.round(p,4),axis=0,return_inverse=True); i=i.reshape(-1); f=np.cross(p[t[:,1]]-p[t[:,0]],p[t[:,2]]-p[t[:,0]]); L=[[] for _ in u]
    ham=np.zeros_like(p); [np.add.at(ham,t[:,k],f) for k in range(3)]
    for k,j in enumerate(i): L[j].append(k)
    o=n.copy(); c=np.cos(np.radians(aci))
    for G in L:
        if len(G)>1: a=n[G]; m=(a@a.T)>c; o[G]=m@ham[G]
    return o/np.maximum(1e-12,np.linalg.norm(o,axis=1))[:,None]
# ---- hedef karakter
def iskelet(k):
    b=open(f'{WEB}/mj/{k}.glb','rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); X=j['nodes']; G={}
    def D(q): x,y,z,w=q; return np.array([[1-2*(y*y+z*z),2*(x*y-z*w),2*(x*z+y*w)],[2*(x*y+z*w),1-2*(x*x+z*z),2*(y*z-x*w)],[2*(x*z-y*w),2*(y*z+x*w),1-2*(x*x+y*y)]])
    def g(i,M): x=X[i]; L=np.eye(4); L[:3,:3]=D(x.get('rotation',[0,0,0,1]))*np.array(x.get('scale',[1,1,1])); L[:3,3]=x.get('translation',[0,0,0]); M=M@L; G[x.get('name')]=M[:3,3]; [g(c,M) for c in x.get('children',[])]
    [g(r,np.eye(4)) for r in j['scenes'][0]['nodes']]; return G
def don(a,b): # a yönünü b'ye götüren en kısa dönüş
    a=a/np.linalg.norm(a); b=b/np.linalg.norm(b); v=np.cross(a,b); c=a@b; K=np.array([[0,-v[2],v[1]],[v[2],0,-v[0]],[-v[1],v[0],0]]); return np.eye(3)+K+K@K/(1+c)
def cer(x,y): x=x/np.linalg.norm(x); y=y-(y@x)*x; y/=np.linalg.norm(y); return np.stack([x,y,np.cross(x,y)],1)
def donusum(H): # her kemik için p → A(p−S)+T
    g=H['Head'][1]/KS['Head'][1]; A={}; T={}; son=lambda k:H.get(k)
    def uzat(R,d,b,e=g): d=d/np.linalg.norm(d); return R@(e*np.eye(3)+(b-e)*np.outer(d,d)) # d boyunca b, enine e ölçek
    O=list(ORTA)
    for a,b in zip(O,O[1:]+[None]): A[a]=np.diag([g,(H[b][1]-H[a][1])/(KS[b][1]-KS[a][1]) if b and a in('Chest','UpperChest','Spine') else g,g]); T[a]=H[a]
    # gövde parçalarının boyu karakterin eklemlerine göre; öne arkaya konum kaynağınki kalır (ortalanır)
    for y,s in(('Left_',1),('Right_',-1)):
        k=lambda n:y+n
        A[k('Shoulder')]=np.eye(3)*g; T[k('Shoulder')]=H[k('Shoulder')]
        R=np.eye(3)
        for a,b in(('UpperArm','LowerArm'),('LowerArm','Hand')): ds=KS[k(b)]-KS[k(a)]; dt=H[k(b)]-H[k(a)]; R=don(R@ds,dt)@R; A[k(a)]=uzat(R,ds,np.linalg.norm(dt)/np.linalg.norm(ds)); T[k(a)]=H[k(a)]
        F=lambda M:cer(M[k('MiddleProximal')]-M[k('Hand')],M[k('IndexProximal')]-M[k('PinkyProximal')]); Rh=F(H)@F(KS).T; b=np.linalg.norm(H[k('MiddleProximal')]-H[k('Hand')])/np.linalg.norm(KS[k('MiddleProximal')]-KS[k('Hand')]); A[k('Hand')]=uzat(Rh,KS[k('MiddleProximal')]-KS[k('Hand')],b); T[k('Hand')]=H[k('Hand')]
        for a in PAR:
            Yk=[p*(1 if s>0 else AY) for p in parmakYol(a)]; uc=H.get(k(a+'DistalEnd')); Yh=[H[k(a+b)] for b in BOG]; Yh.append(uc if uc is not None and np.linalg.norm(uc-Yh[2])>.004 else Yh[2]+(Yh[2]-Yh[1])*.9); R=Rh
            for i,b in enumerate(BOG): ds=Yk[i+1]-Yk[i]; dt=Yh[i+1]-Yh[i]; R=don(R@ds,dt)@R; A[k(a+b)]=uzat(R,ds,np.linalg.norm(dt)/np.linalg.norm(ds)); T[k(a+b)]=Yh[i]
        R=np.eye(3)
        for a,b in(('UpperLeg','LowerLeg'),('LowerLeg','Foot')): ds=KS[k(b)]-KS[k(a)]; dt=H[k(b)]-H[k(a)]; R=don(R@ds,dt)@R; A[k(a)]=uzat(R,ds,np.linalg.norm(dt)/np.linalg.norm(ds)); T[k(a)]=H[k(a)]
        yon=lambda M:np.arctan2(*(M[k('Toes')]-M[k('Foot')])[[0,2]]); a_=yon(H)-yon(KS); c,s_=np.cos(a_),np.sin(a_); A[k('Foot')]=A[k('Toes')]=np.array([[c,0,s_],[0,1,0],[-s_,0,c]])@np.diag([g,H[k('Foot')][1]/KS[k('Foot')][1],g]); T[k('Foot')]=T[k('Toes')]=H[k('Foot')]; KS2=KS[k('Foot')]; TOP[k('Toes')]=KS2
    return A,T,g
TOP={}
def oturt(P,N,W,H,kum):
    A,T,g=donusum(H); M=np.stack([A[k] for k in KEMIK]); D=np.stack([T[k]-A[k]@TOP.get(k,KS[k]) for k in KEMIK]); B=np.einsum('vk,kij->vij',W,M); B[kum]=np.eye(3)*g; D=np.stack([D]*1)[0]; # kumaş gövdeyle uzamaz: kanat ve pelerin ölçüsü bozulmaz
    D2=np.stack([T[k]-g*KS[k] for k in KEMIK]); p=np.einsum('vij,vj->vi',B,P)+np.where(kum[:,None],W@D2,W@D); p[kum,1]=np.maximum(p[kum,1],.012); n=np.einsum('vij,vj->vi',np.linalg.inv(B).transpose(0,2,1),N); return p,n/np.linalg.norm(n,axis=1)[:,None],g
def yazbin(yol,h,L): # başlık + diziler (dört bayta hizalı)
    b=b''; h=dict(h); h['p']=[]
    for ad,t,w,a in L: b+=b'\0'*(-len(b)%4); h['p'].append([ad,t,w,len(b),len(a)//w]); b+=a.astype({'u2':'<u2','u1':'u1','i1':'i1'}[t]).tobytes()
    j=json.dumps(h,separators=(',',':')).encode(); j+=b' '*(-len(j)%4); open(yol,'wb').write(struct.pack('<I',len(j))+j+b)
# ---- dokular tek resimde: _r renk (alfa: parıltı), _n kabartma + metal
def atlas(kim,L,Y,boy):
    R=Image.new('RGBA',boy,(20,20,22,255)); M=Image.new('RGB',boy,(128,128,0))
    for q in L:
        x,y,w=Y[q['ad']]; r=np.asarray(q['doku'].convert('RGB').resize((w,w),Image.LANCZOS)).astype(float)/255; mx,mn=r.max(2),r.min(2); do=(mx-mn)/np.maximum(mx,.02); a=np.zeros((w,w)); r_,g_,b_=r[...,0],r[...,1],r[...,2]
        if kim=='firavunx':
            mr=np.asarray(q['mr'].convert('RGB').resize((w,w),Image.LANCZOS)).astype(float)/255; altin=ss(.10,.30,r_-b_)*ss(.35,.6,mx); met=np.clip(np.maximum(altin,.6*ss(.4,.9,mr[...,2])*(mx<.35)),0,1)
            a=np.maximum(.75*ss(.12,.3,g_-np.maximum(r_,b_)),.30*ss(.25,.5,b_-r_)*(b_>.4)) # yeşil gözler parlar, lacivert hafif
        else:
            met=np.clip(.75*ss(.35,.7,mx)*(do<.3)+.35*ss(.15,.4,r_-b_),0,1)*(q['ad']!='Wings'); a=.5*ss(.55,.8,r_)*ss(.75,.95,do)
            if q['ad']=='Mask': a=np.maximum(a,ss(.25,.45,r_-g_))
        l=np.asarray(Image.fromarray((mx*255).astype('u1')).filter(ImageFilter.GaussianBlur(w/1024*.8))).astype(float)/255; gx=np.gradient(l,axis=1);gy=np.gradient(l,axis=0); gu=1.6*w/1024*2; nx=np.clip(-gx*gu,-.5,.5);ny=np.clip(gy*gu,-.5,.5)
        R.paste(Image.fromarray(np.dstack([r*255,255*(1-.7*a)]).round().astype('u1'),'RGBA'),(x,y)); M.paste(Image.fromarray((np.dstack([nx*.5+.5,ny*.5+.5,met])*255).round().astype('u1')),(x,y)); q['uv']=(np.clip(q['uv'],.0005,.9995)*w+[x,y])/boy
    return R,M
AY_={'firavunx':((2048,1536),{'Object_2':(0,0,1024),'Object_3':(1024,0,1024),'Object_0':(0,1024,512),'Object_4':(512,1024,512),'Object_1':(1024,1024,512)}),'kuzgunx':((2048,2048),{'Pant':(0,0,1024),'Top':(1024,0,1024),'Wings':(0,1024,1024),'Mask':(1024,1024,1024)})}
if __name__=='__main__':
    os.makedirs(IS,exist_ok=True)
    for kim in TEK:
        L=glb(GLB) if kim=='firavunx' else [q for q in fbx(FBX,DOK) if q['ad'] not in('Bag','HEAD')]
        for q in L:
            if q['ad']=='Mask': q['p']=q['p']*1.0+V(-.0065,1.605,.012) # maske yüze takılır
        R,M=atlas(kim,L,AY_[kim][1],AY_[kim][0]); P,UV,T,W,SAL,N=bagla(kim,L); i,a=dort(W); Wd=np.zeros_like(W)
        for k in range(4): np.add.at(Wd,(np.arange(len(P)),i[:,k]),a[:,k]/255)
        json.dump(dict(p=P.ravel().round(5).tolist(),n=N.ravel().round(3).tolist(),uv=UV.ravel().round(5).tolist(),t=T.ravel().tolist(),sal=(SAL[:,0]>.02).astype(int).tolist()),open(f'{IS}/{kim}_g.json','w')); subprocess.check_call(['node',os.path.join(os.path.dirname(os.path.abspath(__file__)),'kademe.mjs'),f'{IS}/{kim}_g.json',f'{IS}/{kim}_i.json']); I=json.load(open(f'{IS}/{kim}_i.json'))
        kul=np.unique(np.concatenate([np.array(x) for x in I])); yeni=np.full(len(P),-1); yeni[kul]=np.arange(len(kul)); I=[yeni[np.array(x)] for x in I]; P,UV,N,Wd,SAL,i,a=[x[kul] for x in(P,UV,N,Wd,SAL,i,a)]; n=len(P)
        K=f'{WEB}/img/kostum/{kim}'; R.save(K+'_r.webp',quality=86,alpha_quality=80,method=6,exact=True); M.save(K+'_n.webp',quality=82,method=6); g0=None
        for kar in KARLAR:
            p,nr,g=oturt(P,N,Wd,iskelet(kar),SAL[:,4]>0); g0=g0 or g; lo=p.min(0); en=np.ptp(p,axis=0); yazbin(f'{K}_{kar}.bin',dict(lo=lo.round(6).tolist(),en=en.round(6).tolist()),[('p','u2',3,np.round((p-lo)/en*65535).ravel()),('n','i1',4,np.round(np.c_[nr,np.zeros(n)]*127).ravel())]); print(kim,kar,'boy',p[:,1].min().round(4),p[:,1].max().round(3),'en',p[:,0].max().round(3))
            json.dump([dict(ad=kim,p=p.ravel().round(5).tolist(),n=nr.ravel().round(3).tolist(),uv=UV.ravel().round(5).tolist(),t=I[0].tolist(),d=0)],open(f'{IS}/v.json','w')) if kar==os.environ.get('GOR','Ali') else 0
        sal=np.c_[SAL[:,0],SAL[:,1]*g0/.8,SAL[:,2],SAL[:,3]]; yazbin(K+'.bin',dict(n=n,k=KEMIK,bac=[.066,.056,.042]),[('uv','u2',2,np.round(np.clip(UV,0,1)*65535).ravel()),('ki','u1',4,i.ravel()),('ka','u1',4,a.ravel())]+[('i%d'%k,'u2',1,I[k]) for k in range(4)]+[('sal','u1',4,np.round(np.clip(sal,0,1)*255).ravel())])
        R.convert('RGB').save(f'{IS}/0.png'); os.makedirs(f'{IS}/{kim}',exist_ok=True); [os.replace(f'{IS}/{f}',f'{IS}/{kim}/{f}') for f in('v.json','0.png')]; print(kim,'köşe',n,'üçgen',[len(x)//3 for x in I],{e:os.path.getsize(K+e) for e in('.bin','_Ali.bin','_r.webp','_n.webp')})

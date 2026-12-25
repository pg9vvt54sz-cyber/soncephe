# SON CEPHE sürüm 61 (119): bütün kıyafetler bütün karakterlere oturur.
# 1) destansı kıyafetler: Esma'ya oturtulmuş ağ, aynı kemik eşlemesiyle Ahu, Aysun ve Kumru'nun iskeletine taşınır.
# 2) sivil giysi gövdesi: kadınlarda Kobra'nın, erkeklerde eski sivil erkek modelinin baş dışındaki gövdesi her karakterin iskeletine taşınır.
import sys,os; sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v51/kostum')
from oku import *; import oturt,types; from oturt import donusum,uygula,EKSEN; from ortak import normaller
import subprocess
B0=oturt.B; C='/tmp/claude-0/s/063057783081/scratchpad/web/site/img/kostum/'; os.makedirs(G+'tmp',exist_ok=True)
def bin_yaz(yol,bas,par):
    o=0;P=[]
    for k,a in par: a=np.ascontiguousarray(a); o=(o+3)//4*4; P.append([k,a.dtype.str[1:],a.shape[1] if a.ndim>1 else 1,o,len(a)]); o+=a.nbytes
    h=json.dumps({**bas,'p':P},separators=(',',':')).encode(); h+=b' '*(-(len(h)+4)%4); b=bytearray(struct.pack('<I',len(h))+h); t0=len(b)
    for (k,a),q in zip(par,P): b+=b'\0'*(t0+q[3]-len(b)); b+=np.ascontiguousarray(a).tobytes()
    open(yol,'wb').write(b); return len(b)
def lod(P,uv,T,h,hata):
    f=G+'tmp/l'; np.concatenate([[len(P),len(T),h],[hata]]).astype('<f4').tofile(f+'.h'); np.hstack([P,uv]).astype('<f4').tofile(f+'.v'); T.astype('<u4').tofile(f+'.t'); subprocess.run(['node',B0+'sade.mjs',f],check=True,stdout=subprocess.DEVNULL); return np.fromfile(f+'.o','<u4').reshape(-1,3)
def konum(yol,p,N,ek=[],bas={}):
    lo,hi=p.min(0),p.max(0); N4=np.zeros((len(p),4),'i1'); N4[:,:3]=np.round(N*127); return bin_yaz(yol,{'lo':lo.round(6).tolist(),'en':(hi-lo).round(6).tolist(),**bas},[('p',np.round((p-lo)/(hi-lo)*65535).astype('<u2')),('n',N4)]+ek)
KS={a:isk(*glb(a)) for a in ['Can','EskiCan','Elif','Ali','Askim','Ahu','Aysun','Kumru']}
def tas(kay,hed):
    """kaynak iskelet → hedef iskelet köşe taşıma işlevi"""
    J=KS[kay][0]; g=types.SimpleNamespace(J=J,K={**{f'{s}_{p}Distal':J[f'{s}_{p}DistalEnd'] for s in('Left','Right') for p in('Thumb','Index','Middle','Ring','Pinky')}}); return donusum(g,KS[hed][0])
def ay(x): return x/np.maximum(np.linalg.norm(x,axis=1,keepdims=True),1e-9)
def kaynak_n(P,T,uv): # dikişte normal bölünmesin: aynı yerdeki köşeler ortak
    _,ix=np.unique(P.round(5),axis=0,return_inverse=True); ix=ix.ravel(); n=ix.max()+1; N=np.zeros((n,3)); f=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]])
    for k in range(3): np.add.at(N,ix[T[:,k]],f)
    return ay(N[ix])
# --- 1
for ad in ['firavun','mumya_mavi','mumya_sari','mumya_beyaz','kopekbaligi']:
    Z=np.load(f'{B0}cikti/{ad}.npz'); L=[str(x) for x in Z['ad']]; P0=Z['P_Askim'].astype(float); W=Z['W'].astype(float); W=W/W.sum(1,keepdims=True)
    for a in ['Ahu','Aysun','Kumru']:
        T=tas('Askim',a); p=uygula(T,L,P0,W); e=.0004; N0=ay(Z['N_Askim'].astype(float)); 
        # normal: yüzeyin iki teğeti taşınıp yeniden çarpılır
        u=ay(np.cross(N0,np.where(np.abs(N0[:,:1])<.8,[[1.,0,0]],[[0,1.,0]]))); v=np.cross(N0,u); N=ay(np.cross(uygula(T,L,P0+u*e,W)-p,uygula(T,L,P0+v*e,W)-p)); s=konum(f'{C}{ad}_{a}.bin',p,N); print(ad,a,p.min(0).round(3),p.max(0).round(3),s)
# --- 2
def renk(j,D,t,uv): im=np.array(resim(j,D,t).convert('RGB').resize((1024,1024),Image.LANCZOS)).astype(float)/255; q=uv%1; return im[np.minimum((q[:,1]*1024).astype(int),1023),np.minimum((q[:,0]*1024).astype(int),1023)]
def kirp(V,T,d):
    """d>0 yanı kalır; sınırdaki üçgenler tam çizgide bölünür"""
    ek={}; n=len(d); Y=[]; o=[]
    def ara(a,b):
        k=(min(a,b),max(a,b))
        if k not in ek: ek[k]=n+len(Y); Y.append((k[0],k[1],d[k[0]]/(d[k[0]]-d[k[1]])))
        return ek[k]
    for t in T:
        v=[]
        for i in range(3):
            a,b=int(t[i]),int(t[(i+1)%3])
            if d[a]>0: v.append(a)
            if (d[a]>0)!=(d[b]>0): v.append(ara(a,b))
        for i in range(1,len(v)-1): o.append((v[0],v[i],v[i+1]))
    if Y: a,b,t=(np.array(x) for x in zip(*Y)); t=t[:,None]; V={k:np.concatenate([x,x[a]*(1-t)+x[b]*t]) for k,x in V.items()}
    return V,np.array(o,int).reshape(-1,3)
def topar(V,T): k,i=np.unique(T,return_inverse=True); return {a:x[k] for a,x in V.items()},i.reshape(-1,3)
def boyun(V,T,K,L,uv,rx,rz,y0=.797,y1=.905,dz=0,inc=.10):
    """dik boyun (ya da örtü) halkaları; alt ucu giysinin içinde kalsın diye aşağı doğru öne kayar ve incelir"""
    n,h=20,7; b=K['Neck']; e=K['Head']; P=[];N=[];W=[]
    for i in range(h):
        y=y0+(y1-y0)*i/(h-1); t=(y-b[1])/(e[1]-b[1]); u=min(1,max(0,-t)/.6); z=b[2]+(e[2]-b[2])*max(t,0)+dz+u*.010*(inc>0); k=1-inc*u; w=np.zeros(len(L)); q=np.clip((y-.80)/.03,0,1); r=np.clip((y-.845)/.04,0,1); w[L.index('UpperChest' if 'UpperChest' in L else 'Chest')]=1-q; w[L.index('Neck')]=q*(1-r); w[L.index('Head')]=q*r
        for s in range(n): a=2*np.pi*s/n; P.append((b[0]+np.sin(a)*rx*k,y,z+np.cos(a)*rz*k)); N.append((np.sin(a)/rx,0,np.cos(a)/rz)); W.append(w)
    m=len(V['P']); f=[]
    for i in range(h-1):
        for s in range(n): a,c=m+i*n+s,m+i*n+(s+1)%n; f+=[(a,c,a+n),(c,c+n,a+n)]
    P=np.array(P); N=ay(np.array(N)); ek=dict(P=P,N=N,W=np.array(W),uv=np.tile(uv,(len(P),1)),pan=np.zeros((len(P),3)),pn=N); return {k:np.concatenate([V[k],ek[k]]) for k in V},np.concatenate([T,f])
# karakterin kendi başı: d = y − (a + b·z) çizgisinin üstü kalır; renk: y sınırının altında yalnız bu kumaş (başörtüsü) kalır, üniforma yakası kalmaz
ZEYTIN=lambda c:c[:,0]>c[:,1]*1.45
BAS=dict(Can=(.850,-.28,(.905,ZEYTIN)),Ali=(.858,-.45,None),Askim=(.822,0,None),Ahu=(.830,0,None),Aysun=(.797,0,(.862,lambda c:c.max(1)<.24)),Kumru=(.800,0,(.888,lambda c:(c.min(1)>.46)&(c.max(1)-c.min(1)<.13))))
def bas(a):
    j,D=glb(a); pr=j['meshes'][0]['primitives'][0]; A={k:ac(j,D,v) for k,v in pr['attributes'].items()}; T=ac(j,D,pr['indices']).reshape(-1,3).astype(int); K,L=KS[a]; P=A['POSITION'].astype(float); W=np.zeros((len(P),len(L)))
    for c in range(4): np.add.at(W,(np.arange(len(P)),A['JOINTS_0'][:,c]),A['WEIGHTS_0'][:,c])
    uv=A['TEXCOORD_0'].astype(float); y0,e,R=BAS[a]; ort=a in('Aysun','Kumru'); O=P[T].mean(1); T=T[(np.abs(O[:,0]-K['Head'][0])<.13)&(O[:,1]>.77)]
    if R: c=renk(j,D,j['materials'][0]['pbrMetallicRoughness']['baseColorTexture']['index'],uv); iyi=np.atleast_1d(R[1](c)).astype(bool); ten=ort&(P[:,2]>.0)&(P[:,1]>.832)&((a!='Kumru')|(P[:,2]>.022))&(c[:,0]>c[:,2]*1.35)&(c[:,0]>.30); T=T[(P[T].mean(1)[:,1]>np.where((a=='Kumru')&(P[T].mean(1)[:,2]>.018),.858,R[0]))|((iyi|ten)[T].sum(1)>=2)]
    V,T=kirp(dict(P=P,W=W,N=ay(A['NORMAL'].astype(float)),uv=uv),T,P[:,1]-y0-e*P[:,2]); V,T=topar(V,T)
    # kopuk küçük parçalar atılır
    from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components as cc
    _,ix=np.unique(V['P'].round(5),axis=0,return_inverse=True); ix=ix.ravel(); t=ix[T]; n=ix.max()+1; _,g=cc(coo_matrix((np.ones(2*len(t)),(np.r_[t[:,0],t[:,1]],np.r_[t[:,1],t[:,2]])),(n,n)),False); s=np.bincount(g[t[:,0]]); T=T[s[g[t[:,0]]]>(60 if R else 12)]; V,T=topar(V,T)
    if ort: # başörtüsü boynu bütün çevresinde sarar
        o=np.where(iyi&(P[:,1]>.88)&(P[:,2]<-.02))[0]; o=o[np.argmin(np.abs(c[o]-np.median(c[o],0)).sum(1))]; V['pan']=V['pn']=np.zeros((len(V['P']),3)); V,T=boyun(V,T,K,L,uv[o],.040,.0375,.795,.893 if a=='Kumru' else .875,inc=0)
    print('  baş',a,len(V['P']),len(T)); return V,T,L
def qw(W): i=np.argsort(-W,1)[:,:4]; w=np.take_along_axis(W,i,1); w/=w.sum(1,keepdims=True); q=np.floor(w*255+.5).astype(int); q[:,0]+=255-q.sum(1); return i.astype('u1'),q.astype('u1')
def nb(N): o=np.zeros((len(N),4),'i1'); o[:,:3]=np.round(N*127); return o
def sivil(kay,cik,hedefler):
    j,D=glb(kay); prim=j['meshes'][0]['primitives'][0]; A={k:ac(j,D,v) for k,v in prim['attributes'].items()}; T=ac(j,D,prim['indices']).reshape(-1,3).astype(int); K,L=KS[kay]; P=A['POSITION'].astype(float); W=np.zeros((len(P),len(L)))
    for c in range(4): np.add.at(W,(np.arange(len(P)),A['JOINTS_0'][:,c]),A['WEIGHTS_0'][:,c])
    # omuz kemiği bazı karakterlerde duruşta kendi ekseninde döner (Ahu'da 128°) ve kumaşı buruşturur: ağırlığı göğüsle üst kola dağıtılır
    def omuz(P,W):
        for S in('Left','Right'):
            i=L.index(S+'_Shoulder'); t=np.clip((np.abs(P[:,0])-.045)/(np.abs(K[S+'_UpperArm'][0])+.012-.045),0,1); t=t*t*(3-2*t); W[:,L.index(S+'_UpperArm')]+=W[:,i]*t; W[:,L.index('UpperChest')]+=W[:,i]*(1-t); W[:,i]=0
    omuz(P,W)
    # baş, saç ve boynun üstü düz bir çizgiyle kesilir; karakterin kendi başının altına ten rengi yeni bir boyun konur
    m=j['materials'][0]; uv=A['TEXCOORD_0'].astype(float); c=renk(j,D,m['pbrMetallicRoughness']['baseColorTexture']['index'],uv); mk=renk(j,D,m['emissiveTexture']['index'],uv); kum=mk[:,0]>.5; erkek=kay!='Elif'
    koyu=(c.mean(1)<.30)&~kum&(P[:,1]>.79)&(np.abs(P[:,0])<.08); yk=.848 if erkek else .842; bez=kum[T].sum(1)>=2; orta=P[T].mean(1); ic=(np.abs(orta[:,0])<.10)&(orta[:,1]>.79)
    at=ic&~bez&(koyu[T].any(1)|(orta[:,1]>yk+.03)|((orta[:,2]<-.058)&(orta[:,1]>.835))); at|=bez&(orta[:,1]>yk)&(orta[:,2]>-.03); Tb=T[bez&~at]; Tt=T[~bez&~at]
    V=dict(P=P,W=W,N=ay(A['NORMAL'].astype(float)),uv=uv,pan=A['_PAN'][:,:3]*.1,pn=ay(A['_PANN'][:,:3].astype(float)+1e-9)); V,Tt=kirp(V,Tt,np.where(np.abs(P[:,0])<.10,yk-P[:,1],1.)); T=np.concatenate([Tb,Tt])
    V,T=topar(V,T); ten=(np.abs(P[:,0])>.24)&(np.abs(P[:,0])<.36)&(P[:,1]>.6)&(mk.max(1)<.2)&(c[:,0]>.55); i=np.where(ten)[0]; o=i[np.argmin(np.abs(c[i]-np.median(c[i],0)).sum(1))]; ys=V['P']; km=renk(j,D,m['emissiveTexture']['index'],V['uv'])[:,0]>.4; V['uv'][~km&(np.abs(ys[:,0])<.085)&(ys[:,1]>.79)]=uv[o]; V,T=boyun(V,T,K,L,uv[o],*((.042,.039) if erkek else (.031,.0305)),dz=.002 if erkek else .001)
    P,W,N0,uv,pan,pn=[V[k] for k in('P','W','N','uv','pan','pn')]
    E=None
    if len(j['meshes'])>1:
        q=j['meshes'][1]['primitives'][0]; X={k:ac(j,D,v) for k,v in q['attributes'].items()}; et=ac(j,D,q['indices']).reshape(-1,3).astype(int); EW=np.zeros((len(X['POSITION']),len(L)))
        for c in range(4): np.add.at(EW,(np.arange(len(EW)),X['JOINTS_0'][:,c]),X['WEIGHTS_0'][:,c])
        E=(X['POSITION'].astype(float),EW,ay(X['NORMAL'].astype(float)),et)
    print(kay,'gövde köşe',len(P),'üçgen',len(T),'etek',None if E is None else len(E[3]))
    TL=[T]+[lod(P,uv,T,h,e) for h,e in((5200,.02),(1900,.05),(650,.12))]; ki,ka=qw(W); par=[('uv',np.round(np.mod(uv,1.00001)*65535).astype('<u2')),('ki',ki),('ka',ka)]+[(f'i{k}',t.astype('<u2').ravel()) for k,t in enumerate(TL)]
    if E: a,b=qw(E[1]); par+=[('eki',a),('eka',b),('ei',E[3].astype('<u2').ravel())]
    print(cik,bin_yaz(f'{C}sivil_{cik}.bin',{'n':len(P),'en':0 if E is None else len(E[0]),'k':L},par),[len(t) for t in TL])
    def tasi(Tr,P,W,N0):
        p=uygula(Tr,L,P,W); e=.0004; u=ay(np.cross(N0,np.where(np.abs(N0[:,:1])<.8,[[1.,0,0]],[[0,1.,0]]))); v=np.cross(N0,u); return p,ay(np.cross(uygula(Tr,L,P+u*e,W)-p,uygula(Tr,L,P+v*e,W)-p))
    # taşınmayan kemiklerin (uç, göz) ağırlığı komşusuna
    bil=set(EKSEN)|{f'{s}_{b}' for s in('Left','Right') for b in('Shoulder','UpperArm','LowerArm','Hand','UpperLeg','LowerLeg','Foot','Toes')}|{f'{s}_{p}{q}' for s in('Left','Right') for p in('Thumb','Index','Middle','Ring','Pinky') for q in('Proximal','Intermediate','Distal')}
    def topla(W):
        W=W.copy()
        for i,k in enumerate(L):
            if k not in bil and W[:,i].any(): u={'Neck_Twist_A':'Neck'}.get(k) or (k[:-3] if k.endswith('End') else 'Head'); W[:,L.index(u)]+=W[:,i]; W[:,i]=0
        return W/W.sum(1,keepdims=True)
    W=topla(W)
    for h in hedefler:
        Tr=tas(kay,h) if h!=('Can' if kay=='EskiCan' else kay) else None
        if Tr is None: p,N=P,N0; q=P+pan; M=pn
        else: p,N=tasi(Tr,P,W,N0); q,M=tasi(Tr,P+pan,W,pn)
        dp=q-p; m=np.abs(dp).max() or 1; ek=[('pa',np.concatenate([np.round(dp/m*127),np.zeros((len(p),1))],1).astype('i1')),('pn',np.concatenate([np.round(M*127),np.zeros((len(p),1))],1).astype('i1')),('kp',np.concatenate([np.round(np.clip(P,-1,1.1)/1.1*32767),np.zeros((len(p),1))],1).astype('<i2'))][:2]; bas0={'pm':round(float(m),6)}
        if E is not None:
            ep,eN=(E[0],E[2]) if Tr is None else tasi(Tr,E[0],topla(E[1]),E[2]); lo,hi=ep.min(0),ep.max(0); n4=np.zeros((len(ep),4),'i1'); n4[:,:3]=np.round(eN*127); bas0.update(elo=lo.round(6).tolist(),een=(hi-lo).round(6).tolist()); ek+=[('ep',np.round((ep-lo)/(hi-lo)*65535).astype('<u2')),('enr',n4)]
        V,TB,LB=bas(h); lo,hi=V['P'].min(0),V['P'].max(0); BL=[TB]+[lod(V['P'],V['uv'],TB,x,e) for x,e in((int(len(TB)*.4),.02),(int(len(TB)*.16),.05),(int(len(TB)*.06),.12))]; a,b=qw(V['W'])
        bas_={'blo':lo.round(6).tolist(),'ben':(hi-lo).round(6).tolist(),'bk':LB}; bas0.update(bas_); ek+=[('bp',np.round((V['P']-lo)/(hi-lo)*65535).astype('<u2')),('bn',nb(ay(V['N']))),('buv',np.round(np.clip(V['uv'],0,1)*65535).astype('<u2')),('bki',a),('bka',b)]+[(f'b{q}',t.astype('<u2').ravel()) for q,t in enumerate(BL)]
        print(' ',h,p.min(0).round(3),p.max(0).round(3),konum(f'{C}sivil_{h}.bin',p,N,ek,bas0))
    # kaynak uzayındaki yer (bölge ölçüleri kaynağa göredir): ortak dosyada
    par.append(('kp',np.concatenate([np.round(np.clip(P,-1,1.1)/1.1*32767),np.zeros((len(P),1))],1).astype('<i2'))); bin_yaz(f'{C}sivil_{cik}.bin',{'n':len(P),'en':0 if E is None else len(E[0]),'k':L},par)
    m=j['materials'][0]; r=resim(j,D,m['pbrMetallicRoughness']['baseColorTexture']['index']).convert('RGB').resize((1024,1024),Image.LANCZOS); r.save(f'{C}sivil_{cik}_r.webp',quality=86,method=6); k=resim(j,D,m['emissiveTexture']['index']).convert('RGB').resize((512,512),Image.LANCZOS); k.save(f'{C}sivil_{cik}_m.webp',quality=88,method=6); print('doku',os.path.getsize(f'{C}sivil_{cik}_r.webp'),os.path.getsize(f'{C}sivil_{cik}_m.webp'))
    # ten rengi (doğrusal): maske dışı, kırmızımsı
    a=np.array(r).astype(float)/255; q=np.array(k.resize((1024,1024))).max(2); s=(q<40)&(a[...,0]>.45)&(a[...,0]/np.maximum(a[...,2],.01)>1.35); print('ten',((a[s]**2.2).mean(0)).round(3).tolist())
sivil('Elif','k',['Askim','Ahu','Aysun','Kumru']); sivil('EskiCan','e',['Can','Ali'])

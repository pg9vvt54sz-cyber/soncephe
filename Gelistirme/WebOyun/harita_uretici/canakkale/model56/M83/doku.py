# uv atlas + pişirme + kaplama + GLB. Kullanım: doku.py [hizli]
import sys,os,numpy as np,cv2,json
from scipy import ndimage as nd
S='/tmp/claude-0/s/063057783081/scratchpad'; M=S+'/v56/M83/'; sys.path[:0]=[M,S+'/v53/O/kod']
from geo import *; import geo
HIZ='hizli' in sys.argv; SZ=1024
import re
def kok(ad): return re.sub(r'\d+$','',ad) if re.match(r'(bakla|yol|ust|serit|kaburga|izgara|periskop)\d+$',ad) else None
def ada(P,fn,yum):
    n=len(P); id=np.unique(np.round(P.reshape(-1,3),5),axis=0,return_inverse=True)[1].reshape(n,3); E={}
    for t in range(n):
        for k in range(3): E.setdefault(tuple(sorted((id[t,k],id[t,(k+1)%3]))),[]).append((t,k))
    cs=np.cos(np.radians(40 if yum else .6)); bit=-np.ones(n,int); UV=np.zeros((n,3,2)); ic=np.zeros((n,3),bool); A_=0
    def yerles(t):
        a,b,c=P[t]; x=b-a; L=np.linalg.norm(x); x=x/L; y=np.cross(fn[t],x); return A([[0,0],[L,0],[(c-a)@x,(c-a)@y]])
    def cak(T,L): # üçgen çakışması (SAT, küçük pay)
        c=T.mean(0); T=c+(T-c)*.97
        for q in L:
            ay=False
            for X,Yy in ((T,q),(q,T)):
                for i in range(3):
                    e=X[(i+1)%3]-X[i]; m=A([-e[1],e[0]]); a=X@m; b=Yy@m
                    if a.max()<=b.min() or b.max()<=a.min(): ay=True; break
                if ay: break
            if not ay: return True
        return False
    for s in np.argsort(-np.linalg.norm(np.cross(P[:,1]-P[:,0],P[:,2]-P[:,0]),axis=1)):
        if bit[s]>=0: continue
        bit[s]=A_; UV[s]=yerles(s); L=[UV[s]]; Q=[s]
        while Q:
            t=Q.pop(0)
            for k in range(3):
                for (u,j) in E[tuple(sorted((id[t,k],id[t,(k+1)%3])))]:
                    if u==t or bit[u]>=0 or fn[u]@fn[t]<cs: continue
                    W=yerles(u); p,q=UV[t,k],UV[t,(k+1)%3]
                    if id[u,j]==id[t,k]: continue # ters yön
                    a,b=W[(j+1)%3],W[j]; d0,d1=b-a,q-p; r=np.arctan2(d1[1],d1[0])-np.arctan2(d0[1],d0[0]); c_,s_=np.cos(r),np.sin(r); W=(W-a)@A([[c_,s_],[-s_,c_]])+p
                    if cak(W,L): continue
                    bit[u]=A_; UV[u]=W; L.append(W); Q.append(u); ic[t,k]=ic[u,j]=True
        A_+=1
    # keskin kenarlar: ada içinde birleşmeyen ve açısı büyük
    kes=np.zeros((n,3),bool)
    for e,L in E.items():
        for t,k in L:
            if ic[t,k]: continue
            kes[t,k]=len(L)<2 or min(fn[t]@fn[u] for u,_ in L if u!=t)<np.cos(np.radians(25))
    return bit,UV,kes
def topla(dgs,lodyog):
    IS=[]; T=[] # adalar; üçgenler
    for d in range(3):
        onb={}
        for p in parcalar(d):
            if p.dg not in dgs: continue
            P,N,fn,Y=dizi(p); k=kok(p.ad); q=dict(p=p,d=d,P=P,N=N,fn=fn,ada=None); T.append(q)
            if k and (k,len(P)) in onb: q['ayni']=onb[(k,len(P))]; continue
            bit,UV,kes=ada(P,fn,p.yum); q['ada']=[]; 
            if k: onb[(k,len(P))]=q
            for a in range(bit.max()+1):
                t=np.nonzero(bit==a)[0]; W=UV[t]; H=cv2.convexHull(W.reshape(-1,2).astype('f4')).reshape(-1,2); en=None
                for i in range(len(H)):
                    e=H[i]-H[i-1]; 
                    if np.hypot(*e)<1e-6: continue
                    r=np.arctan2(e[1],e[0]); R=A([[np.cos(r),-np.sin(r)],[np.sin(r),np.cos(r)]]); X=H@R; b=X.max(0)-X.min(0); al=b[0]*b[1]
                    if en is None or al<en[0]-1e-9: en=(al,R if b[0]>=b[1] else R@A([[0,-1],[1,0]]))
                W=W@en[1]; mn=W.reshape(-1,2).min(0); W=W-mn; b=W.reshape(-1,2).max(0); yo=p.yog*lodyog[d]
                if fn[t][0]@A([0,1,0])<-.8 and p.dg=='govde': yo*=.14 # alt yüzler
                x=dict(q=q,t=t,W=W,b=b,yo=yo,kes=kes[t]); q['ada'].append(x); IS.append(x)
    return IS,T
def paketle(IS,pad=2):
    I=sorted(IS,key=lambda x:-x['b'][1]*x['yo'])
    def dene(s,yaz=False):
        # ufuk çizgisi yerleşimi
        sky=[(0,0,SZ)]
        for x in I:
            w=int(np.ceil(x['b'][0]*x['yo']*s))+pad*2; h=int(np.ceil(x['b'][1]*x['yo']*s))+pad*2; h=max(h,pad*2+1); w=max(w,pad*2+1)
            if w>SZ: return False
            en=None
            for i in range(len(sky)):
                X=sky[i][0]
                if X+w>SZ: break
                y=0; k=i; kal=w
                while kal>0: y=max(y,sky[k][1]); kal-=sky[k][2]; k+=1
                if y+h<=SZ and (en is None or (y+h,X)<en[:2]): en=(y+h,X,i,y)
            if en is None: return False
            yh,X,i,y=en; yeni=[]; son=X+w
            for (a,b,c) in sky:
                if a+c<=X or a>=son: yeni.append((a,b,c)); continue
                if a<X: yeni.append((a,b,X-a))
                if a+c>son: yeni.append((son,b,a+c-son))
            yeni.append((X,yh,w)); yeni.sort(); sky=[]
            for q in yeni:
                if sky and sky[-1][1]==q[1]: sky[-1]=(sky[-1][0],q[1],sky[-1][2]+q[2])
                else: sky.append(q)
            if yaz: x['yer']=(X+pad,y+pad); x['s']=x['yo']*s
        return True
    a,b=5.,4000.
    for _ in range(22): m=(a*b)**.5; a,b=(m,b) if dene(m) else (a,m)
    dene(a,True); return a
# ---- gürültü
rg=np.random.RandomState(83); TB=rg.rand(1<<16).astype('f4')
def gur(P,f):
    X=P*f+1000.; I=np.floor(X).astype(np.int64); F=X-I; F=F*F*(3-2*F); r=0
    for a in (0,1):
        for b in (0,1):
            for c in (0,1): h=((I[:,0]+a)*73856093^(I[:,1]+b)*19349663^(I[:,2]+c)*83492791)&0xffff; h=(h*40503+(h>>5))&0xffff; r=r+TB[h]*(F[:,0] if a else 1-F[:,0])*(F[:,1] if b else 1-F[:,1])*(F[:,2] if c else 1-F[:,2])
    return r
def fbm(P,f,n=4): r=0;g=.5;t=0
def fbm(P,f,n=4):
    r=0;g=1.;t=0
    for i in range(n): r=r+gur(P+i*17.3,f)*g; t+=g; g*=.5; f*=2.03
    return r/t
ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1))
def raster(IS):
    n=SZ*SZ; pos=np.zeros((n,3),'f4'); nor=np.zeros((n,3),'f4'); mat=-np.ones(n,int); ken=np.full(n,9.,'f4'); boy=np.zeros(n,'f4'); olc=np.ones(n,'f4'); alan=np.zeros(n,'f4'); dgno=np.zeros(n,int); kenb=np.zeros(n,'f4')
    for x in IS:
        q=x['q']; p=q['p']; s=x['s']; W=x['W']*s+A(x['yer']); x['uvpx']=W; al=np.linalg.norm(np.cross(q['P'][x['t'],1]-q['P'][x['t'],0],q['P'][x['t'],2]-q['P'][x['t'],0]),axis=1).sum()/2; ix=[]
        for t,w in zip(x['t'],W):
            a=np.floor(w.min(0)-1).astype(int); b=np.ceil(w.max(0)+1).astype(int); a=np.maximum(a,0); b=np.minimum(b,SZ); X,Y=np.meshgrid(np.arange(a[0],b[0]),np.arange(a[1],b[1])); Q=np.stack([X.ravel()+.5,Y.ravel()+.5],1); D=(w[1][0]-w[0][0])*(w[2][1]-w[0][1])-(w[2][0]-w[0][0])*(w[1][1]-w[0][1])
            if abs(D)<1e-9: continue
            l1=((Q[:,0]-w[0][0])*(w[2][1]-w[0][1])-(w[2][0]-w[0][0])*(Q[:,1]-w[0][1]))/D; l2=((w[1][0]-w[0][0])*(Q[:,1]-w[0][1])-(Q[:,0]-w[0][0])*(w[1][1]-w[0][1]))/D; l0=1-l1-l2; e=.75/max(1.,np.sqrt(abs(D))); m=np.minimum(np.minimum(l0,l1),l2)>-min(e,.5); k=(Y.ravel()*SZ+X.ravel())[m]; L=np.stack([l0[m],l1[m],l2[m]],1); pos[k]=L@q['P'][t]; nor[k]=L@q['N'][t]; mat[k]=p.m; olc[k]=s; alan[k]=al; ix.append(k)
        if not ix: continue
        ix=np.unique(np.concatenate(ix)); dgno[ix]={'govde':0,'teker':1,'palet':2,'halka':3,'kapak':4,'silah':5}[p.dg]; Q=np.stack([ix%SZ+.5,ix//SZ+.5],1); K=[(W[i,j],W[i,(j+1)%3]) for i in range(len(W)) for j in range(3) if x['kes'][i,j]]
        if K:
            en=np.full(len(ix),1e9); bo=np.zeros(len(ix))
            for a,b in K: d=b-a; L=max(np.hypot(*d),1e-6); t=np.clip(((Q-a)@d)/L/L,0,1); u=np.linalg.norm(Q-a-t[:,None]*d,axis=1); m=u<en; en[m]=u[m]; bo[m]=t[m]*L; 
            ken[ix]=en/s; boy[ix]=bo/s
    return dict(pos=pos,nor=birim(nor),mat=mat,ken=ken,boy=boy,olc=olc,alan=alan,dg=dgno)
def dol(X,mat): i=nd.distance_transform_edt((mat<0).reshape(SZ,SZ),return_distances=False,return_indices=True); return X.reshape(SZ,SZ,-1)[i[0],i[1]]
def pisir(T,IS,ad): # Cycles ile ışık kapanması
    yol=M+f'ara/{ad}_ao{"h" if HIZ else ""}.npy'; imza=str(round(sum(float(x['P'].sum()) for x in T),3))+str(len(IS))+str(round(IS[0]['s'],3))
    if os.path.exists(yol) and open(yol+'.txt').read()==imza: return np.load(yol)
    import bpy
    son=np.ones(SZ*SZ,'f4')
    for d in range(3):
        bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; sc.render.engine='CYCLES'; sc.cycles.device='CPU'; sc.cycles.samples=16 if HIZ else 96; w=bpy.data.worlds.new('d'); sc.world=w; w.light_settings.distance=1.1 if ad=='govde' else .35
        def ag(adi,P,U=None):
            m=bpy.data.meshes.new(adi); V=P.reshape(-1,3); m.from_pydata(V.tolist(),[],np.arange(len(V)).reshape(-1,3).tolist()); 
            if U is not None: l=m.uv_layers.new(name='u'); l.data.foreach_set('uv',U.astype('f4').ravel())
            o=bpy.data.objects.new(adi,m); sc.collection.objects.link(o); return o
        X=[(x['q']['P'][x['t']],np.stack([x['uvpx'][...,0]/SZ,1-x['uvpx'][...,1]/SZ],-1)) for x in IS if x['q']['d']==d]; Pp=np.concatenate([a for a,_ in X]); Uu=np.concatenate([b for _,b in X]); o=ag('h',Pp,Uu)
        im=bpy.data.images.new('ao',SZ,SZ,float_buffer=True); mt=bpy.data.materials.new('m'); mt.use_nodes=True; nn=mt.node_tree.nodes.new('ShaderNodeTexImage'); nn.image=im; mt.node_tree.nodes.active=nn; o.data.materials.append(mt)
        ayna=[]
        for q in T:
            if q['d']!=d: continue
            if q['ada'] is None: ayna.append(q['P'])
            if q['p'].ay: ayna.append((q['P']*A([-1,1,1]))[:,::-1])
        if ad=='kule' : # silahın altında tavan, gövde etkisi yok
            pass
        if ayna: ag('a',np.concatenate(ayna))
        ye=A([[-6,-.06,-6],[6,-.06,6],[6,-.06,-6],[-6,-.06,-6],[-6,-.06,6],[6,-.06,6.]]); 
        if ad=='govde': ag('yer',ye)
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active=o; sc.render.bake.margin=4; bpy.ops.object.bake(type='AO'); a=np.empty(SZ*SZ*4,'f4'); im.pixels.foreach_get(a); a=a.reshape(SZ,SZ,4)[::-1,:,0].ravel(); m=np.zeros(SZ*SZ,bool)
        R=raster_maske([x for x in IS if x['q']['d']==d]); son[R]=a[R]
    np.save(yol,son); open(yol+'.txt','w').write(imza); return son
def raster_maske(IS):
    m=np.zeros((SZ,SZ),bool)
    for x in IS: a=np.maximum(np.floor(A(x['yer'])-2).astype(int),0); b=np.ceil(A(x['yer'])+x['b']*x['s']+2).astype(int); m[a[1]:b[1],a[0]:b[0]]=True
    return m.ravel()
RENK={CELIK:(.105,.108,.102),LASTIK:(.050,.049,.047),CAMX:(.045,.058,.060),SARI:(.62,.43,.045),KALKAN:(.072,.088,.046),KARA:(.032,.032,.032),FAR:(.62,.62,.56),KUTU:(.125,.135,.072),CIPLAK:(.36,.25,.10),KIRM:(.30,.03,.02),ACIK:(.26,.225,.14)} # doğrusal
def boya(R,ao,ad):
    m=R['mat']; k=np.nonzero(m>=0)[0]; P=R['pos'][k].astype('f8'); N=R['nor'][k]; mm=m[k]; ke=R['ken'][k]; bo=R['boy'][k]; s=R['olc'][k]; al=R['alan'][k]; dg=R['dg'][k]; a=np.clip(ao[k],0,1); Pd=P.copy(); Pd[dg>=3]+=HK if 0 else A([-.33,1.95,.48])
    C=np.zeros((len(k),3)); rp=np.full(len(k),.82); me=np.zeros(len(k)); h=np.zeros(len(k)) # h metre
    for q,c in RENK.items(): C[mm==q]=c
    # kamuflaj: toprak, orman yeşili, kum; büyük yumuşak lekeler
    Q=Pd*A([1,1.15,.72])+np.stack([fbm(Pd,1.1,2),fbm(Pd+9,1.1,2),fbm(Pd+31,1.1,2)],1)*1.1; g1=fbm(Q,.92,3); g2=fbm(Q+57,1.05,3); ince=fbm(Pd,9,3)
    cam=A([.150,.158,.082])*np.ones((len(k),1)); w=ss(.515,.535,g1+(ince-.5)*.03)[:,None]; cam=cam*(1-w)+A([.165,.118,.068])*w; w=ss(.575,.592,g2+(ince-.5)*.03)[:,None]; cam=cam*(1-w)+A([.335,.275,.165])*w; w=ss(.415,.40,g2+(ince-.5)*.03)[:,None]; cam=cam*(1-w)+A([.062,.070,.042])*w
    c=(mm==CAM); C[c]=cam[c]; 
    # sac yüzey: pahlı kenar, kaynak ve cıvata sırası, hafif dalga
    buyuk=c&(al>.12); b=np.maximum(.007,1.3/s); b=np.where(dg==5,np.maximum(.0022,1.2/s),b); b=np.where((mm==CAMX),.0001,b); h-=np.where(ke<b,(b-ke)**2/(2*b),0)
    kay=buyuk&(ke>.012)&(ke<.026); h+=np.where(kay,.0022*np.sin((ke-.012)/.014*PI)*(.7+.6*gur(P,60)),0)
    ad_=.17; u=(bo%ad_)-ad_/2; r=np.hypot(u,ke-.055); civ=buyuk&(r<.0135)&(al>.3); h+=np.where(civ,.0045*np.sqrt(np.clip(1-(r/.0135)**2,0,1)),0); civg=buyuk&(al>.3)&(r<.026)&~civ
    def cizgi(d,w=.0065): # oluk
        global _; return ss(w,w*.35,np.abs(d))
    ol=np.zeros(len(k)); x,y,z=P.T; yan=(np.abs(N[:,0])>.75)&(x>0)&(dg==0)
    def cerc(u,v,a,b,c_,d): # dikdörtgen oluk
        ix_=(u>a-.01)&(u<b+.01)&(v>c_-.01)&(v<d+.01); e=np.minimum(np.minimum(np.abs(u-a),np.abs(u-b)),np.minimum(np.abs(v-c_),np.abs(v-d))); return np.where(ix_,cizgi(e),0)
    if ad=='govde':
        ol=np.maximum(ol,np.where(yan&c,cerc(z,y,.44,1.44,1.02,1.86),0)); ust=(N[:,1]>.9)&(np.abs(P[:,1]-1.95)<.01)&c; ol=np.maximum(ol,np.where(ust,np.maximum(cizgi(z+1.12),cizgi(z-.02)),0)); ol=np.maximum(ol,np.where(ust&(z>-1.12)&(z<.02),cizgi(np.abs(x)-.60),0)); ol=np.maximum(ol,np.where(yan&c&(y>1.0),cizgi(z+1.20,.005),0))
    h-=ol*.004
    # göçük ve vuruk
    dal=(fbm(P,5,2)-.5)*.004; h+=np.where(buyuk|(mm==KALKAN),dal,0); h+=np.where(np.isin(mm,[CAM,CELIK,KALKAN,KUTU]),(gur(P,220)-.5)*.0004,0)
    if ad=='kule': ka=mm==KALKAN; yz=np.abs(N[:,2])>.8; h-=np.where(ka&yz,ss(.02,.012,ke)*.002,0)
    # aşınma: kenarlarda açık boya + çıplak çelik
    gz=fbm(P,26 if ad=='govde' else 60,3); ince2=fbm(P,70,2); Z=np.where(dg==5,.45,1.); as1=ss(.030*Z,.0,ke)*ss(.44,.62,gz); as2=ss(.016*Z,.0,ke)*ss(.52,.66,gz*.6+ince2*.4)
    boyali=np.isin(mm,[CAM,KALKAN,KUTU,ACIK]); C=np.where((boyali&(as1>0))[:,None],C*(1+.75*as1[:,None])+.03*as1[:,None],C); C=np.where(boyali[:,None],C*(1-as2[:,None])+A([.20,.195,.185])*as2[:,None],C); me=np.where(boyali,as2*.75,me); rp=np.where(boyali,.84-.32*as2,rp)
    ce=np.isin(mm,[CELIK]); par=ss(.012*Z,0,ke)*ss(.35,.6,gz); C=np.where(ce[:,None],C*(1+1.7*par[:,None]),C); me=np.where(ce,.55+.3*par,me); rp=np.where(ce,.56-.18*par+(ince2-.5)*.25,rp)
    pal=dg==2; ds=ss(.35,.65,gz); C=np.where(pal[:,None],(A([.115,.095,.072])*(1-ds[:,None])+A([.20,.155,.105])*ds[:,None])*(1+.9*par[:,None]),C); me=np.where(pal,.25*(1-ds)+.4*par,me); rp=np.where(pal,.85-.3*par,rp)
    C=np.where((mm==CIPLAK)[:,None],C*(.7+.6*ince2[:,None]),C); me=np.where(mm==CIPLAK,.85,me); rp=np.where(mm==CIPLAK,.38,rp); 
    sr=mm==SARI; w=sr*ss(.63,.72,gz)*.8; C=C*(1-w[:,None])+A([.16,.13,.09])*w[:,None]; rp=np.where(sr,.62,rp)
    la=mm==LASTIK; rp=np.where(la,.93,rp); cm=mm==CAMX; rp=np.where(cm,.13+.25*ss(.45,.7,gz),rp); C=np.where(cm[:,None],C+A([.07,.065,.05])*(ss(.10,0,ke)*.7+ss(.5,.75,gz)*.4)[:,None],C); fa=mm==FAR; rp=np.where(fa,.2,rp); rp=np.where(mm==KARA,.74,rp)
    # tekerin göbeği boyalı: lastikten içeride
    if ad=='govde':
        tk=dg==1; ey=[(R0+PK+.005,q,R0) for q in YTZ]+[(ON[1],ON[0],ON[2]),(AR[1],AR[0],AR[2])]; rr=np.min([np.hypot(P[:,1]-e[0],P[:,2]-e[1])/e[2] for e in ey],0); gb=tk&(rr<.80); C=np.where(gb[:,None],A([.128,.132,.072])*(.8+.5*gz[:,None]),C); rp=np.where(gb,.85,rp); me=np.where(gb,0,me)
        an=np.arctan2(P[:,1]-ey[0][0],P[:,2]-ey[0][1]); bi=tk&(np.abs(P[:,2]-ey[0][1])<R0)&(rr>.36)&(rr<.50); w=np.hypot((an*8/(2*PI)%1-.5)*2*PI/8*rr*R0,(rr-.43)*R0); h+=np.where(bi&(w<.014),.006,0); d_=np.where(tk&(rr>.55)&(rr<.72)&(np.abs(P[:,2]-ey[0][1])<R0),ss(.05,.035,np.hypot((an*6/(2*PI)%1-.5)*2*PI/6*rr*R0,(rr-.635)*R0*1.3)),0); C*=(1-.72*d_)[:,None]; h-=d_*.012
    C*=(1-.62*ol)[:,None]; C*=(1-.35*civg)[:,None]
    # AO + kir: altta toz-çamur, girintide koyu, yatayda toz, düşey akıntı
    kir=np.clip((1-a)*1.1,0,1); al_=ss(1.15,.25,Pd[:,1])*(.55+.6*fbm(Pd,3.2,3)); toz=A([.255,.205,.135]); t=np.clip(al_*.85,0,.85)*np.where(mm==CAMX,.4,1); yt_=np.clip(N[:,1],0,1)*ss(.40,.70,fbm(Pd,2.6,4))*.50; yt_=np.where((dg==5),yt_*.35,yt_); t=1-(1-t)*(1-yt_); C=C*(1-t[:,None])+toz*(.72+.5*ince[:,None])*t[:,None]; me*=1-t; rp=rp+(.92-rp)*t
    ak=ss(.52,.72,fbm(P*A([1,.09,1]),13,3))*(np.abs(N[:,1])<.5)*np.where(c,1,.4); C*=(1-.30*ak)[:,None]; C*=(.86+.28*ince)[:,None]
    C*=(.30+.70*np.clip(a,0,1)**1.15)[:,None]; C=C*(1-.25*kir[:,None])
    hp=h*s # metre→piksel eğimi
    F=lambda X:dol((lambda Z:(Z.__setitem__(k,X),Z)[1])(np.zeros((SZ*SZ,)+X.shape[1:])),m)
    Hh=F(hp)[...,0]; gx=np.gradient(Hh,axis=1); gy=np.gradient(Hh,axis=0); n=birim(np.stack([-gx,gy,np.ones_like(gx)],-1)) # v yukarı: gltf +Y
    col=np.clip(F(C),0,1); col=np.where(col<=.0031308,col*12.92,1.055*col**(1/2.4)-.055); orm=np.stack([F(np.ones(len(k)))[...,0],np.clip(F(rp)[...,0],.05,1),np.clip(F(me)[...,0],0,1)],-1)
    u8=lambda X:np.round(np.clip(X,0,1)*255).astype('u1'); cv2.imwrite(M+f'ara/z83_{ad}_d.png',u8(col)[...,::-1]); cv2.imwrite(M+f'ara/z83_{ad}_n.png',u8(n*.5+.5)[...,::-1]); cv2.imwrite(M+f'ara/z83_{ad}_o.png',u8(orm)[...,::-1])
def koseler(T,dg,d):
    Pp,Nn,Uu=[],[],[]
    for q in T:
        if q['d']!=d or q['p'].dg!=dg or q['p'].ad=='gizle': continue
        s=q.get('ayni',q); U=np.zeros((len(q['P']),3,2))
        for x in s['ada']: U[x['t']]=x['uvpx']/SZ
        Pp.append(q['P']); Nn.append(q['N']); Uu.append(U)
        if q['p'].ay: Pp.append((q['P']*A([-1,1,1]))[:,::-1]); Nn.append((q['N']*A([-1,1,1]))[:,::-1]); Uu.append(U[:,::-1])
    if not Pp: return None
    return np.concatenate(Pp).reshape(-1,3),np.concatenate(Nn).reshape(-1,3),np.concatenate(Uu).reshape(-1,2)
def hepsi():
    from kit import Glb
    g=Glb(); mal={}; TT={}
    for ad,dgs,ly in (('govde',('govde','teker','palet'),(1,.27,.10)),('kule',('halka','kapak','silah'),(1,.26,.11))):
        IS,T=topla(dgs,ly); s=paketle(IS); print(ad,'ada',len(IS),'px/m',round(s,1),flush=True); R=raster(IS); print(' doluluk',(R['mat']>=0).mean().round(3)); ao=pisir(T,IS,ad); boya(R,ao,ad); TT[ad]=T
        mal[ad]=g.malzeme('z83_'+ad,g.doku(M+f'ara/z83_{ad}_d.png'),g.doku(M+f'ara/z83_{ad}_n.png'),g.doku(M+f'ara/z83_{ad}_o.png'),pur=1.,metal=1.)
    for ad,dgs in (('govde',('govde','teker','palet')),('kule',('halka','kapak','silah'))):
        for dg in dgs:
            for d in range(3):
                k=koseler(TT[ad],dg,d)
                if k is None: continue
                me,top=g.ag(f'{dg}_LOD{d}',[(k[0],k[1],k[2],None,mal[ad])]); g.dugum(f'{dg}_LOD{d}',me); print(dg,d,top)
    P,T_,a=palet_yer(); json.dump(dict(P=[[round(float(x),4) for x in p] for p in P],T=[[round(float(x),4) for x in p] for p in T_],adim=round(float(a),5)),open(M+'ara/palet.json','w')); print('ham',g.yaz(M+'ham/ZirhliPaletli.glb')//1024,'KB')
    np.savez(M+'ara/koseler.npz',**{f'{dg}_{d}_{n}':v for ad,dgs in (('govde',('govde','teker','palet')),('kule',('halka','kapak','silah'))) for dg in dgs for d in range(3) for n,v in zip('PNU',koseler(TT[ad],dg,d) or ())})
if __name__=='__main__': hepsi()

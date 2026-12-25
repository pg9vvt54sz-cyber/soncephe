# SON CEPHE – 1915 Osmanlı piyadesi üniforması: tek ağ, tek 1024 doku. Gövde/eller MakeHuman (CC0) kalıbı, baş oyunun kendi karakterlerinden (Ali, Esma, kız).
import sys,os,io,json,struct
sys.path.insert(0,'/tmp/claude-0/s/063057783081/scratchpad/v51/kostum')
from ortak import *; from mumya import temel_govde,corap,PARCA,dik
from scipy.spatial import cKDTree
K0=os.path.dirname(os.path.abspath(__file__))+'/'; CIK='/tmp/claude-0/s/063057783081/scratchpad/web/site/img/kostum/'
N=1024; KAR=['Ali','Askim','Elif']; YUZ=[(.662,.212,.998,.420),(.662,.422,.998,.630),(.662,.632,.998,.840)]
KAB=(.772,.006,.994,.100); PAK=(.772,.106,.994,.200); CIZ=(.02,.848,.355,.995); DER=(.768,.858,.878,.992); MAT=(.886,.858,.994,.992); ETK=(.004,.50,.112,.80); YAK=(.006,.006,.185,.095)
BAZ,KBL,TEC,CAN,CVS,KMT=range(6)
RS=np.random.RandomState
class Par(Ag):
    def __init__(s,ad): super().__init__(ad); s.G=[]; s.TP=[]; s.gn=1
    def kat(s,P,uv,W,T,par,sert=False):
        P=np.asarray(P,float).reshape(-1,3); s.ekle(P,np.asarray(uv,float).reshape(-1,2),np.asarray(W,float).reshape(len(P),-1),T,str(par)); s.TP+= [par]*len(T)
        if sert: s.G.append(np.asarray(sert)+s.gn); s.gn+=int(np.max(sert))+1
        else: s.G.append(np.full(len(P),s.gn if par else 0)); s.gn+=1
def kutu(c,sag,ust,dis,w,h,d,yuv,pah=.18):
    """pahlı kutu: ön yüz küçük, arka açık; yüz başına ayrı köşe"""
    c,sag,ust,dis=[np.asarray(q,float) for q in(c,sag,ust,dis)]; a=lambda x,y,z:c+sag*x*w/2+ust*y*h/2+dis*z*d
    p=1-pah; o=[a(-p,-p,1),a(p,-p,1),a(p,p,1),a(-p,p,1)]; b=[a(-1,-1,0),a(1,-1,0),a(1,1,0),a(-1,1,0)]; P=[];U=[];T=[];G=[]
    def yz(q,uv,g): n=len(P); P.extend(q); U.extend(uv); G.extend([g]*4); T.extend([[n,n+1,n+2],[n,n+2,n+3]])
    e=.12; k=lambda x,y:(x,1-y); yz(o,[k(e,e),k(1-e,e),k(1-e,1-e),k(e,1-e)],0)
    uv4=[k(0,0),k(1,0),k(1,1),k(0,1)]; ic=[k(e,e),k(1-e,e),k(1-e,1-e),k(e,1-e)]
    for i in range(4): j=(i+1)%4; yz([b[i],b[j],o[j],o[i]],[uv4[i],uv4[j],ic[j],ic[i]],0)
    U=np.array(U,float); return np.array(P),dik(U[:,0],U[:,1],yuv),np.array(T),G
def tup(yol,r,A,yuv,basy=1):
    yol=np.asarray(yol,float); n=len(yol); P=[];U=[]
    for i in range(n):
        t=birim(yol[min(i+1,n-1)]-yol[max(i-1,0)]); x=birim(np.cross(t,[0,0,1.] if abs(t[2])<.9 else [1.,0,0])); y=np.cross(t,x); rr=r*(1 if 0<i<n-1 else .97)
        for a in range(A+1): th=2*np.pi*a/A; P.append(yol[i]+x*np.cos(th)*rr+y*np.sin(th)*rr); U.append((i/(n-1),a/A))
    T=izgara(n,A+1); U=np.array(U); P=np.array(P); b=len(P)
    for u,k in((0,0),(1,n-1)): # uçlar
        P=np.vstack([P,yol[k]]); U=np.vstack([U,[u,.5]]); c=len(P)-1; T=np.vstack([T,[[c,k*(A+1)+a,k*(A+1)+a+1] if u else [c,k*(A+1)+a+1,k*(A+1)+a] for a in range(A)]])
    return P,dik(U[:,0],U[:,1],yuv),T
def don(P,T,ic):
    """üçgen yönünü merkezden dışa çevirir (parça başına)"""
    n=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); s=((P[T].mean(1)-ic)*n).sum(1).sum(); return T if s>0 else T[:,::-1]
def giysi(g):
    """gövdeyi kumaş payı kadar şişirir + kıvrım"""
    P=g.P.copy(); Nn=normaller(P[:len(P)],g.T); ad=g.ad; w=lambda *a:g.W[:,[ad.index(x) for s in('Left_','Right_') for x in [s+y for y in a]]].sum(1); kol=w('UpperArm'); on=w('LowerArm'); but=w('UpperLeg'); bal=w('LowerLeg'); el=w('Hand','ThumbProximal','ThumbIntermediate','ThumbDistal','IndexProximal','IndexIntermediate','IndexDistal','MiddleProximal','MiddleIntermediate','MiddleDistal','RingProximal','RingIntermediate','RingDistal','PinkyProximal','PinkyIntermediate','PinkyDistal'); ay=w('Foot','Toes'); gov=np.clip(1-kol-on-but-bal-el-ay,0,1)
    y=P[:,1]; dz=g.J['Left_LowerLeg'][1]
    e=gov*.0085+kol*.0085+on*.0068+but*(.0100+.0055*ys(dz,dz+.09,y)*(1-ys(.42,.48,y)))+bal*np.where(y>dz-.030,.0105,.0052)
    f=gurultu(P*[1,1.6,1],34,4)*.0022*(gov*.7+kol+on+but)+gurultu(P*[1,2.6,1],70,9)*.0011*(kol+on+but)
    e=(e+f*(1-el))*(1-ys(.45,.8,el)); e=e*(1-ys(.6,.95,ay)); return P+Nn*e[:,None],el,ay
def bas_oku(a,ad):
    j,D=oku_glb(a); m=j['meshes'][0]['primitives'][0]; at=m['attributes']; P=acc(j,D,at['POSITION']).astype(float); uv=acc(j,D,at['TEXCOORD_0']).astype(float); J=acc(j,D,at['JOINTS_0']); W=acc(j,D,at['WEIGHTS_0']).astype(float); W/=W.sum(1,keepdims=True); T=acc(j,D,m['indices']).reshape(-1,3).astype(int); ks=[j['nodes'][q]['name'] for q in j['skins'][0]['joints']]; X=np.zeros((len(P),len(ad)))
    for c in range(4):
        for i,k in enumerate(ks): q=J[:,c]==i; X[q,ad.index(k) if k in ad else ad.index('Head')]+=W[q,c]
    t=j['materials'][m['material']]['pbrMetallicRoughness']['baseColorTexture']['index']; v=j['bufferViews'][j['images'][j['textures'][t]['source']]['bufferView']]; o=v.get('byteOffset',0); I=np.asarray(Image.open(io.BytesIO(D[o:o+v['byteLength']])).convert('RGB')).astype(np.float32)/255
    return P,uv,X,T,I
class Bas: pass
def bas_yap(a,ad,K,sira,hedef=1500):
    P,uv,X,T,I=bas_oku(a,ad); hb=X[:,ad.index('Head')]+X[:,ad.index('Neck')]; ny=K['Neck'][1]; m=((hb[T]>.45).sum(1)>=2)&(P[T][:,:,1].min(1)>ny-.022)&(np.abs(P[T][:,:,0]).max(1)<.115); T=T[m]
    # dokunun yoğun örnekleri
    R=RS(3); n=70; r=R.rand(len(T),n,2); f=r.sum(2)>1; r[f]=1-r[f]; b=np.concatenate([1-r.sum(2,keepdims=True),r],2); SP=np.einsum('tnk,tkd->tnd',b,P[T]).reshape(-1,3); SU=np.einsum('tnk,tkd->tnd',b,uv[T]).reshape(-1,2)%1; h,w=I.shape[:2]; SC=I[np.minimum((SU[:,1]*h).astype(int),h-1),np.minimum((SU[:,0]*w).astype(int),w-1)]
    # kaynaştır + sadeleştir
    q=np.round(P*30000).astype(int); _,ilk,inv=np.unique(q,axis=0,return_index=True,return_inverse=True); inv=inv.ravel(); P2,X2=P[ilk],X[ilk]; T2=inv[T]; T2=T2[(T2[:,0]!=T2[:,1])&(T2[:,1]!=T2[:,2])&(T2[:,0]!=T2[:,2])]; T3=sade(P2,np.zeros((len(P2),2)),T2,hedef,.02); u,i3=np.unique(T3,return_inverse=True); T3=i3.reshape(-1,3); P2,X2=P2[u],X2[u]
    _k=np.interp(P2[:,1],[ny-.022,ny+.008],[.70,1.]); P2=P2.copy(); P2[:,0]*=_k; P2[:,2]=K['Neck'][2]+(P2[:,2]-K['Neck'][2])*_k
    zc=K['Head'][2]+.004; y1,y0=P2[:,1].max()+.002,P2[:,1].min()-.002; th=np.arctan2(P2[:,0],P2[:,2]-zc)/np.pi; fu=lambda t:.5+.5*np.sign(t)*(1-(1-np.abs(t))**1.55); U=np.stack([fu(th),(y1-P2[:,1])/(y1-y0)],1)
    TT=T3.copy(); ek=[];n=len(P2)
    for i,t in enumerate(T3): # arkadaki dikiş
        s=th[t]
        if s.max()-s.min()>1:
            for c in range(3):
                if s[c]<0: ek.append(t[c]); TT[i,c]=n+len(ek)-1
    if ek: ek=np.array(ek); P2=np.vstack([P2,P2[ek]]); X2=np.vstack([X2,X2[ek]]); u2=U[ek].copy(); u2[:,0]=1; U=np.vstack([U,u2])
    U=U*.97+.015; o=Bas(); o.P,o.W,o.T,o.uv=P2,X2,TT,dik(U[:,0],U[:,1],YUZ[sira]); o.SP,o.SC=SP,SC; o.zc=zc
    on=(np.abs(np.arctan2(SP[:,0],SP[:,2]-zc))<.7)&(SP[:,1]>K['Head'][1]+.008)&(SP[:,1]<K['Head'][1]+.045); c=SC[on]; sk=(c[:,0]>c[:,2]*1.25)&(c.sum(1)>1.0); o.ten=np.median(c[sk],0) if sk.sum()>50 else np.array([.72,.52,.42]); print(a,'baş',len(o.P),len(o.T),'ten',o.ten.round(2)); return o
def hal(P,T,W,merkez,x,y,A,ease,bul=(.5,.7),en=None):
    gg=type('G',(),{})(); gg.W=W; return halka(gg,P,T,np.array(merkez,float),np.array(x,float),np.array(y,float),A,ease,bul,en=en)
def ser(ag,Q,W,yuv,par,ic=None,cevir=False,u=None,v=None):
    m,n=Q.shape[:2]; uu,vv=np.meshgrid(np.linspace(0,1,n) if u is None else u,np.linspace(0,1,m) if v is None else v); U=dik(vv,uu,yuv) if cevir else dik(uu,vv,yuv); T=izgara(m,n); P=Q.reshape(-1,3); T=don(P,T,P.mean(0) if ic is None else ic); ag.kat(P,U,W.reshape(-1,W.shape[-1]),T,par)
def kur():
    tem=temel(); out={}; ortak_ix=None; HAR={}
    for c in(1-1,1):
        g=temel_govde(c,tem); G,el,ay=giysi(g); J=g.J; ad=g.ad
        if c==0:
            yb=J['Neck'][1]-.002; cen=g.P[g.T].mean(1); iy=(cen[:,1]<yb)&(cen[:,1]>.040); T,Tt=g.T[iy],g.Tt[iy]; k,inv=np.unique(np.stack([T.ravel(),Tt.ravel()],1),axis=0,return_inverse=True); T2=inv.ravel().reshape(-1,3); me=(el[k[:,0]][T2]>.5).all(1); Ta=sade(G[k[:,0]],g.uvT[k[:,1]],T2[~me],2900,.05); Tb=sade(G[k[:,0]],g.uvT[k[:,1]],T2[me],1250,.05); T3=np.vstack([Ta,Tb]); u,i3=np.unique(T3,return_inverse=True); ortak_ix=(k[u],i3.reshape(-1,3))
        k,T=ortak_ix; ag=Par(ad); ag.kat(G[k[:,0]],g.uvT[k[:,1]],g.W[k[:,0]],T,BAZ); ag.G[0][:]=0; g.elm=el[k[:,0]]
        gv=g.W[:,[ad.index(a) for a in PARCA['govde']]].sum(1); bt=g.W[:,[ad.index(a) for s in('Left','Right') for a in(s+'_UpperLeg',)]].sum(1); Tg=g.T[(gv[g.T]>.35).all(1)]; Tl=g.T[((gv+bt)[g.T]>.5).all(1)]; HP=J['Hips']; bel=J['Spine'][1]+.030; zc=J['Spine'][2]-.002
        bas_w=g.W[:,[ad.index('Head')]].sum(1); Tx=g.T[(np.abs(G[g.T][:,:,0]).max(1)<.125)&(G[g.T][:,:,1].min(1)>.40)&(bas_w[g.T].max(1)<.5)&(G[g.T][:,:,1].max(1)<J['Neck'][1]+.050)]; Ty0=g.T[(bas_w[g.T].max(1)<.3)&(G[g.T][:,:,1].max(1)<J['Neck'][1]+.050)]; g.bel=bel; wv=lambda **q:ag.w(**q)
        # ceket eteği
        sat=np.linspace(bel+.004,HP[1]-.085,6); fl=np.interp(sat,[sat[-1],bel],[.0215,.0060]); Q,W,_=hal(G,Tl,g.W,[[0,y,zc+.004*(i>1)] for i,y in enumerate(sat)],[1,0,0],[0,0,1],24,np.repeat(fl[:,None],24,1),(.6,1.2),en=.17)
        for i in range(6): # etek bacakla az gider
            b=W[i]; h=np.zeros_like(b); h[:,ad.index('Hips')]=1; W[i]=h*(1-.45*i/5)+b*(.45*i/5); W[i]/=W[i].sum(1,keepdims=True)
        ser(ag,Q,W,ETK,BAZ,cevir=True); etP=Q
        # postal
        for s in('Left','Right'):
            Q,W=corap(g,s,12,.0062); Q[...,1]=np.maximum(Q[...,1],-.0015); f=J[s+'_Toes']-J[s+'_Foot']; ser(ag,Q,W,CIZ,BAZ)
            an=J[s+'_Foot']; Ty=g.T[(g.W[:,[ad.index(s+'_Foot'),ad.index(s+'_LowerLeg')]].sum(1)[g.T]>.6).all(1)]; Q,W,_=hal(G,Ty,g.W,[[an[0],y,an[2]+dz] for y,dz in((.028,.004),(.045,.002),(.062,0),(.078,0))],[1,0,0],[0,0,1],12,np.array([.004,.0055,.0055,.0035]).reshape(-1,1).repeat(12,1),(.4,.8),en=.062); ser(ag,Q,W,CIZ,BAZ,v=[.75,.5,.25,.02])
        # kemer
        kem=[[0,bel+d,zc] for d in(-.0115,-.0105,.0105,.0115)]; H2=np.vstack([G,etP.reshape(-1,3)]); W2=np.vstack([g.W,np.zeros((etP.size//3,len(ad)))]); W2[len(G):,ad.index('Hips')]=1; TE=np.vstack([Tg,izgara(6,25)+len(G)]); Q,W,_=hal(H2,TE,W2,kem,[1,0,0],[0,0,1],24,np.array([.001,.0042,.0042,.001]).reshape(-1,1).repeat(24,1),(0,1.0),en=.16); hb=wv(Hips=.45,Spine=.55); W[:]=hb; ser(ag,Q,W,DER,TEC,u=np.linspace(0,.98,25)*.98,v=[.02,.05,.20,.24]); kQ=Q
        def yuzey(th,y,PP=H2,TT=TE): d=np.array([np.sin(th),0,np.cos(th)]); r=isin([[0,y,zc]],[d],PP,TT)[0][0]; return np.array([0,y,zc])+d*(r+.002),d
        # toka + fişeklikler
        p,d=yuzey(0,bel); ag.kat(*(lambda q:(q[0],q[1],np.repeat(hb[None],len(q[0]),0),q[2]))(kutu(p+d*.003,[1,0,0],[0,1,0],d,.030,.027,.004,(YAK[0]+.120,YAK[1],YAK[0]+.150,YAK[1]+.03),.1)),TEC,sert=kutu(p,[1,0,0],[0,1,0],d,1,1,1,YAK)[3])
        for s in(-1,1):
            for t in(.34,.62,.92):
                p,d=yuzey(s*t,bel-.004); d=birim(d+[0,-.06,0]); sg=birim(np.cross([0,1.,0],d)); q=kutu(p-d*.002,sg,np.cross(d,sg),d,.034,.044,.021,(DER[0],DER[1]+.045,DER[0]+.052,DER[1]+.105)); ag.kat(q[0],q[1],np.repeat(hb[None],len(q[0]),0),q[2],TEC,sert=q[3])
        # omuz kayışları: iki yanda önden arkaya
        for s in(-1,1):
            x0=.050*s; zs=zc+.040; me=[x0,J['Chest'][1]+.05,zs]; A=27; an=np.interp(np.linspace(0,1,A),[0,.18,.82,1],[-.95,.35,np.pi-.15,np.pi+.95]); Q=[];W=[]
            for e_ in(-1,1):
                xx=[(x0+s*(.012*np.sin(max(0,min(np.pi,a)))))+e_*.0072 for a in an]; O=np.array([[x,me[1],zs] for x in xx]); D=np.array([[0,np.sin(a),np.cos(a)] for a in an]); r=isin(O,D,G,Tx); t=r[:,0]; ok=~np.isnan(t); t=np.interp(np.arange(A),np.flatnonzero(ok),t[ok]); t=np.maximum(t,gaussian_filter(t,.8)); pts=O+D*(t+.0072)[:,None]; pts[:,1]=np.maximum(pts[:,1],bel); Q.append(pts); W.append(yakin(g,pts))
            Q=np.array(Q);W=np.array(W); ser(ag,Q,W,(DER[0],DER[1],DER[2],DER[1]+.034),TEC,ic=np.array(me))
        # çapraz askı (ekmek torbası + matara)
        for yon,ek_ in((1,0),(-1,.0012)):
            a=np.array([.085*yon,J['Neck'][1]-.030,zc+.035]); b=np.array([-.10*yon,bel-.035,zc+.035]); t=birim(b-a); nn=birim(np.cross(t,[0,0,1.])); c0=(a+b)/2; Q,W,_=hal(G,Tx,g.W,[c0-nn*.0062,c0+nn*.0062],t,[0,0,1.],34,.0062+ek_*1.4,(0,.5),en=.26); W=yakin(g,Q.reshape(-1,3)).reshape(W.shape); ser(ag,Q,W,(MAT[0],MAT[1],MAT[2],MAT[1]+.020),TEC,ic=c0)
        hw=wv(Hips=.8,Spine=.2); p,d=yuzey(-1.75,bel-.052); sg=birim(np.cross([0,1.,0],d)); q=kutu(p-d*.004,sg,[0,1.,0],d,.088,.080,.026,(MAT[0]+.002,MAT[1]+.024,MAT[0]+.066,MAT[1]+.130),.14); ag.kat(q[0],q[1],np.repeat(hw[None],len(q[0]),0),q[2],TEC,sert=q[3])
        p,d=yuzey(1.80,bel-.050); sg=birim(np.cross([0,1.,0],d)); th=np.linspace(0,2*np.pi,11); Q=np.array([[p+d*(.006+z)+sg*np.cos(t)*r+np.array([0,1.,0])*np.sin(t)*r*1.12 for t in th] for z,r in((-.004,.030),(.004,.0365),(.014,.0365),(.022,.029),(.0245,.0))]); ag.kat(Q,dik(*[(.5+.5*np.array([[np.cos(t)*r if k else np.sin(t)*r for t in th] for r in(1.,.93,.86,.6,0)])).ravel() for k in(1,0)],(MAT[0]+.070,MAT[1]+.024,MAT[2],MAT[1]+.066)),np.repeat(hw[None],Q.size//3,0),don(Q.reshape(-1,3),izgara(5,11),p),TEC)
        q=kutu(p+d*.012+[0,.038,0],sg,[0,1.,0],d,.012,.020,.010,(DER[0],DER[1],DER[0]+.02,DER[1]+.03)); ag.kat(q[0],q[1],np.repeat(hw[None],len(q[0]),0),q[2],TEC,sert=q[3])
        # sırt çantası + rulo battaniye
        yc=J['UpperChest'][1]+.004; O=np.array([[x,yc+y,zc] for x in(-.05,0,.05) for y in(-.06,0,.05)]); r=isin(O,np.tile([0,0,-1.],(9,1)),G,Tg)[:,0]; zb=zc-np.nanmax(r); cw=wv(UpperChest=.6,Chest=.4); q=kutu([0,yc-.012,zb+.012],[-1,0,0],[0,1,0],[0,0,-1],.150,.150,.062,(PAK[0],PAK[1],PAK[0]+.112,PAK[3]),.10); ag.kat(q[0],q[1],np.repeat(cw[None],len(q[0]),0),q[2],CAN,sert=q[3])
        yol=[[-.086,yc-.085,zb-.022],[-.088,yc-.03,zb-.022],[-.086,yc+.035,zb-.022],[-.066,yc+.068,zb-.022],[-.025,yc+.078,zb-.022],[.025,yc+.078,zb-.022],[.066,yc+.068,zb-.022],[.086,yc+.035,zb-.022],[.088,yc-.03,zb-.022],[.086,yc-.085,zb-.022]]; P,U,T=tup(yol,.0205,8,(PAK[0]+.118,PAK[1],PAK[2],PAK[3])); T=don(P[:90],T[:144],None) if False else T; n=np.cross(P[T[:,1]]-P[T[:,0]],P[T[:,2]]-P[T[:,0]]); mr=np.array(yol)[cKDTree(yol).query(P[T].mean(1))[1]]; f=((P[T].mean(1)-mr)*n).sum(1)<0; T[f]=T[f][:,::-1]; ag.kat(P,U,np.repeat(cw[None],len(P),0),T,CAN)
        # kol işaretleri (Çavuş: üç kırmızı şerit, Komutan: sırma apolet + kol şeridi)
        for s in('Left','Right'):
            a,b=J[s+'_UpperArm'],J[s+'_LowerArm']; t=birim(b-a); L=np.linalg.norm(b-a); Tk=g.T[(g.W[:,[ad.index(s+'_UpperArm'),ad.index(s+'_LowerArm')]].sum(1)[g.T]>.6).all(1)]; dx=birim(np.array([0,0,1.])-t*t[2]); up=birim(np.cross(t,dx)); up=up if up[1]>0 else -up
            for i in range(3):
                Q=[]
                for h_ in(0,.0055): Q.append([a+t*(L*.46+i*.0125+h_+.013*abs(x))+dx*0 for x in np.linspace(-1,1,7)])
                aci=np.linspace(-.95,.95,7); O=np.array(Q); D=np.array([[up*np.cos(q_)+dx*np.sin(q_) for q_ in aci]]*2); r=isin(O.reshape(-1,3),D.reshape(-1,3),G,Tk)[:,0]; r=np.where(np.isnan(r),np.nanmean(r),r); Q=(O.reshape(-1,3)+D.reshape(-1,3)*(r+.0022)[:,None]).reshape(2,7,3); ser(ag,Q,yakin(g,Q.reshape(-1,3)).reshape(2,7,-1),(YAK[0]+.062,YAK[1],YAK[0]+.090,YAK[1]+.012),CVS,ic=a+t*L*.5)
            fa,fb=J[s+'_LowerArm'],J[s+'_Hand']; t2=birim(fb-fa); Q,W,_=hal(G,Tk,g.W,[fa+(fb-fa)*q_ for q_ in(.70,.71,.79,.80)],dx,birim(np.cross(t2,dx)),12,np.array([.0005,.0022,.0022,.0005]).reshape(-1,1).repeat(12,1),(0,.6),en=.06); W=yakin(g,Q.reshape(-1,3)).reshape(W.shape); ser(ag,Q,W,(YAK[0]+.093,YAK[1],YAK[0]+.117,YAK[1]+.028),KMT,ic=fa+(fb-fa)*.75)
            sx=np.sign(a[0]); O=[];
            xs=np.linspace(J['Neck'][0]+sx*.042,a[0]*.97,5); r=isin(np.array([[x,a[1]-.05,a[2]+e_] for e_ in(-.016,.016) for x in xs]),np.tile([0,1.,0],(10,1)),G,Ty0)[:,0]; Q=np.array([[x,a[1]-.05,a[2]+e_] for e_ in(-.016,.016) for x in xs]); r=np.where(np.isnan(r),np.nanmean(r),r); Q[:,1]+=r+.0035; Q=Q.reshape(2,5,3); W=np.repeat(wv(**{s+'_Shoulder':.75,'UpperChest':.25})[None],10,0).reshape(2,5,-1); ser(ag,Q,W,(YAK[0]+.093,YAK[1]+.032,YAK[0]+.150,YAK[1]+.060),KMT,ic=np.array([a[0]*.6,a[1]-.1,a[2]]))
        out[c]=(g,ag,G)
    son={}
    for i,a in enumerate(KAR):
        c=int(a!='Ali'); g,ag0,G=out[c]; K,_=iskelet(a); Tf=donusum(g,K); ad=g.ad; P,uv,W,T=ag0.son(); O=uygula(Tf,ad,P,W); ag=Par(ad); ag.kat(O,uv,W,T,0); ag.TP=list(ag0.TP); ag.G=[np.concatenate(ag0.G)]; ag.gn=ag0.gn+1; nb=len(O)
        b=bas_yap(a,ad,K,i); ag.kat(b.P,b.uv,b.W,b.T,BAZ); GO=uygula(Tf,ad,G,g.W)
        # dik yaka
        ny=K['Neck'][1]; nz=K['Neck'][2]; hw=K['Head']; Tn=g.T[(GO[g.T][:,:,1].max(1)<ny+.02)&(np.abs(GO[g.T][:,:,0]).max(1)<.09)&(GO[g.T][:,:,1].min(1)>ny-.04)]; H=np.vstack([b.P,GO]); HT=np.vstack([b.T,Tn+len(b.P)]); HW=np.vstack([b.W,g.W]); egim=(hw[2]-nz)/(hw[1]-ny); sat=[-.020,-.007,.008,.0225,.0235,.012]; eas=[-.0040,.0062,.0062,.0060,.0010,-.0040]
        Q,Wq,r=hal(H,HT,HW,[[0,ny+s,nz+egim*s*.6] for s in sat],[1,0,0],[0,0,1],20,0.,(.5,1.1),en=.078); M=np.array([[0,ny+s,nz+egim*s*.6] for s in sat]); D=Q-M[:,None]; L=np.linalg.norm(D,axis=2); L[:]=np.median(L[2:5],0)[None]*np.array([1.06,1.0,.98,.98,.98,.98])[:,None]; on=np.clip(D[...,2]/np.maximum(L,1e-6),0,1); Q=M[:,None]+D/np.linalg.norm(D,axis=2,keepdims=True)*(L+np.array(eas)[:,None])[...,None]; Q[2:,:,1]-=(.010*on**2)[2:]; Wq=np.zeros_like(Wq); wy=np.clip(np.array(sat)/.03+.45,0,.75)[:,None]; Wq[...,ad.index('Neck')]=wy; Wq[...,ad.index('UpperChest')]=1-wy; ser(ag,Q,Wq,(YAK[0],YAK[1]+.032,YAK[0]+.088,YAK[3]),BAZ,u=np.linspace(0,.98,21),v=[1,.8,.45,.06,.02,0])
        # kabalak: kat kat sarılmış bez başlık
        yb=hw[1]+.062; ust=b.P[:,1].max(); A=22; hs=ust-yb; hb=b.P[(b.P[:,1]>yb-.005)&(np.abs(b.P[:,0])<.1)]; cz=(hb[:,2].min()+hb[:,2].max())/2; ya=np.array([-.006,.004,.012,.020,.029,.038,.048]); ya=np.concatenate([ya,.048+(hs+.010-.048)*np.array([.50,.80,.95])]); M=np.array([[0,yb+q,cz] for q in ya]); Tb=b.T; Q,Wq,r=hal(b.P,Tb,b.W,M,[1,0,0],[0,0,1],A,0.,(0,0),en=.13); D=Q-M[:,None]; L=np.linalg.norm(D,axis=2); D/=np.maximum(L,1e-9)[...,None]; alt=gaussian_filter(np.maximum.reduce(L[:5,:-1]),1.0,mode='wrap'); alt=np.r_[alt,alt[:1]]; prof=np.array([.0090,.0145,.0115,.0152,.0122,.0150,.0115]); th=np.arctan2(D[...,0],D[...,2]); on=np.clip(np.cos(th),0,1); ar=np.clip(-np.cos(th),0,1)
        R=np.zeros_like(L); tpr=np.array([1,1,1,.985,.96,.925,.875])[:,None]; R[:7]=np.maximum(alt[None]*tpr+prof[:,None],L[:7]+.006); R[7:]=(alt[None]+.004)*np.array([.76,.55,.29])[:,None]; dal=.0022*np.sin(3*th+np.arange(len(ya))[:,None]*1.7); R+=dal*(np.arange(len(ya))[:,None]<8); R[0]+=.031*on[0]**2+.016*ar[0]**2; R[1]+=.007*on[1]**2; Q=M[:,None]+D*R[...,None]; Q[0,:,1]-=.007*on[0]**2+.016*ar[0]**1.5; Q[1:7,:,1]+=.0035*np.sin(th[1:7]*1+.6)+.004*on[1:7]; Q[7:,:,1]+=.010*on[7:]*np.array([1,.8,.4])[:,None]; tp=np.repeat((Q[-1,:-1].mean(0)+[0,.004,.0])[None,None],A+1,1); Q=np.concatenate([Q,tp]); Wq=np.zeros((len(Q),A+1,len(ad))); Wq[...,ad.index('Head')]=1; mm,nn=Q.shape[:2]; ser(ag,Q,Wq,KAB,KBL,u=np.linspace(0,.99,nn),v=np.r_[np.linspace(1,.36,7),.24,.13,.05,0])
        P,uv,W,T=ag.son(); TP=np.array(ag.TP); Nn=normaller(P,T,np.concatenate(ag.G)); son[a]=dict(P=P,uv=uv,W=W,T=T,TP=TP,N=Nn,b=b,nb=nb); print(a,'köşe',len(P),'üçgen',len(T),[(int(x),int((TP==x).sum())) for x in range(6)])
    return out,son
NY={a:iskelet(a)[0]['Neck'][1] for a in KAR}
def boya(out,son):
    g,ag,G=out[0]; k_uv=ag.uv[0]; T=ag.T[0]; P=ag.P[0]; W=ag.W[0]; F,Z=raster(k_uv,T,np.hstack([P,W,normaller(P,T)]),T,N); i=np.flatnonzero(Z.ravel()); F=F.reshape(-1,F.shape[-1])[i].astype(float); p=F[:,:3]; w=F[:,3:3+W.shape[1]]; ad=g.ad; J=g.J; sm=lambda f:w[:,[j for j,a in enumerate(ad) if f(a)]].sum(1); el=sm(lambda a:any(x in a for x in('Hand','Thumb','Index','Middle','Ring','Pinky'))); on=sm(lambda a:'LowerArm' in a); kol=sm(lambda a:'UpperArm' in a)+on
    x,y,z=p.T; dz=J['Left_LowerLeg'][1]; one=F[:,-1]>.15; bel=g.bel
    f1,f2,f3=fbm(p,18,1,4),fbm(p,70,2,3),fbm(p,420,3,2); HAKI,PAN,TOZ,DOL=srgb(0x7b6d4d),srgb(0x746748),srgb(0xa3916f),srgb(0x6d6547)
    kiv=.0016*gurultu(p*[1,1.7,1],46,5)+.0010*gurultu(p*[1.3,2.4,1],95,6); H=kiv+.00022*(f3-.5)+.0003*(f2-.5); cizgi=np.zeros(len(p)); parlak=np.zeros((len(p),4)); C=np.where((y>bel-.02)[:,None]|(kol>.5)[:,None],HAKI,PAN)
    def dikis(d,kal=.0009): nonlocal H,cizgi; q=1-ys(kal*.5,kal*1.6,np.abs(d)); H=H-.0012*q; cizgi=np.maximum(cizgi,q)
    ust=(y>bel)&(kol<.45)&one
    dikis(np.where(ust,x-.009,9)); 
    for s in(-1,1): # göğüs cepleri
        cx,cy,hx,hy=s*.046,bel+.62*(J['Neck'][1]-bel),.0215,.025; dx,dy=np.abs(x-cx)-hx,np.abs(y-cy)-hy; d=np.maximum(dx,dy); H=H+np.where(ust&(d<0),.0010,0); dikis(np.where(ust&(d<.003),d,9)); kap=cy+hy-.016-.006*(1-np.abs(x-cx)/hx); dikis(np.where(ust&(d<0),y-kap,9),.0012); H=H+np.where(ust&(d<0)&(y>kap),.0008,0); r=np.hypot(x-cx,y-(kap-(-.004))); m=ust&(r<.0038); parlak[m]=[.62,.50,.27,1]
    for k in range(6): r=np.hypot(x-.002,y-(bel+.022+k*.0335)); m=ust&(r<.0046); parlak[m]=np.stack([.66-.05*r[m]/.0046,.53-.08*r[m]/.0046,.28*np.ones(m.sum()),np.ones(m.sum())],1); H=H-np.where(ust&(r<.0062)&(r>=.0046),.0010,0)
    dikis(np.where((kol<.5)&~one&(y>bel),x,9)); dikis(np.where((kol>.3)&(kol<.7),kol-.5,9)*.05,.0010)
    # kol kapağı ve dirsek kıvrımı
    kapk=np.abs(on-0) if False else None; bil=sm(lambda a:a.endswith('_Hand')); dikis(np.where((on>.35)&(bil>.02)&(bil<.2),bil-.07,9)*.06,.0012)
    # dolak: baldırda çapraz sarılı şerit
    dl=(y<dz-.014)&(kol<.2); a_=np.where(x>0,J['Left_LowerLeg'][0],J['Right_LowerLeg'][0]); zz=np.interp(y,[J['Left_Foot'][1],dz],[J['Left_Foot'][2],J['Left_LowerLeg'][2]]); th=np.arctan2(x-a_,z-zz)/(2*np.pi); fz=(y/.0215+np.sign(x)*th*1.0+.10*np.sin(th*12+y*50)*.5)%1; H=np.where(dl,.0017*ys(0,.16,fz)*(1-.55*fz)+.00025*(f3-.5)+.0004*gurultu(p,60,8),H); C=np.where(dl[:,None],DOL,C); ko=np.where(dl,.55+.45*ys(.0,.20,fz),1)
    ko=ko*np.where((~dl)&(y<dz-.004)&(kol<.2),.72,1)
    O=np.full((N*N,),0.); Hm=O.copy(); Hm[i]=H; Hm=gaussian_filter(Hm.reshape(N,N),.6); Pm=np.zeros((N*N,3)); Pm[i]=p; nor=normalharita(Hm,Pm.reshape(N,N,3),Z,1.0).reshape(-1,3)[i]
    isik=1+.40*np.clip(-nor[:,1],-1,1)+.20*nor[:,0]; oyuk=np.clip(kiv/.0022,-1,1); ton=(.93+.17*(f1-.5)+.20*(f2-.5)+.24*(f3-.5))*isik*(1+.09*oyuk)*(1-.42*cizgi)*ko
    R=C*ton[:,None]; dok=np.sin(x*2600+y*900)*np.sin(y*2600); R*=(1+.05*dok)[:,None]
    toz=np.clip(ys(.52,.78,fbm(p,11,21,4))*.42+ys(dz+.05,dz-.02,y)*.30*(kol<.2)*fbm(p,30,22,3)*1.6+ys(.05,0,y-.05)*.4*(kol<.2),0,.62); R=R*(1-toz[:,None])+TOZ*(ton*.95)[:,None]*toz[:,None]; kir=ys(.58,.82,fbm(p,16,31,4))*.24; R*=(1-kir)[:,None]*np.array([1,.985,.95])+0
    R*=np.array([.80,.785,.765]); m=parlak[:,3]>0; R[m]=parlak[m,:3]*(.75+.5*f2[m])[:,None]
    ten=son['Ali']['b'].ten; e=ys(.60,.68,el)[:,None]; sk=ten*(.93+.10*(f1-.5)+.20*(f2-.5)+.18*(f3-.5))[:,None]*(1-.22*ys(.52,.75,fbm(p,40,41,3)))[:,None]; R=R*(1-e)+sk*e; R*=(1-.45*np.exp(-((el-.62)/.05)**2))[:,None]
    X=np.zeros((N*N,3)); X[i]=R; X=X.reshape(N,N,3); X=yay(X,Z); X=np.broadcast_to(X,(N,N,3)).copy()
    # yüzler
    for a in KAR:
        s=son[a]; b=s['b']; F,Z2=raster(b.uv,b.T,b.P,b.T,N); j=np.flatnonzero(Z2.ravel()); q=F.reshape(-1,3)[j]; d,k=cKDTree(b.SP).query(q,k=5); ww=1/(d+2e-4); ww/=ww.sum(1,keepdims=True); c=(b.SC[k]*ww[...,None]).sum(1); n1=fbm(q,38,7,3); a_=ys(NY[a]+.016,NY[a]+.004,q[:,1])[:,None]; c=c*(1-a_)+b.ten*.86*a_; c=c*(1-.20*ys(.5,.8,n1))[:,None]; V=np.zeros((N*N,3)); V[j]=c; V=yay(V.reshape(N,N,3),Z2); r=YUZ[KAR.index(a)]; x0,y0,x1,y1=[int(round(v*N)) for v in r]; X[y0:y1,x0:x1]=V[y0:y1,x0:x1]
    def alan(r,f): # 2B desenli bölge; f(u,v,P)->renk,yükseklik
        x0,y0,x1,y1=[int(round(v*N)) for v in r]; h,wd=y1-y0,x1-x0; yy,xx=np.mgrid[0:h,0:wd]; u=(xx+.5)/wd; v=(yy+.5)/h; q=np.stack([xx/560.,yy/560.,np.full(xx.shape,r[0]*3)],-1).reshape(-1,3); c,H=f(u,v,q,(h,wd)); gy,gx=np.gradient(gaussian_filter(H,.6)); X[y0:y1,x0:x1]=np.clip(c*np.array([.84,.825,.805])*(1-.55*gy*1-.35*gx)[...,None].clip(.35,1.6),0,1)
    fb=lambda q,s,f,t,o=3:fbm(q,f,t,o).reshape(s)
    def bez(renk,katf,koyu=.5,kir=.4):
        def f(u,v,q,s):
            a,b,c=fb(q,s,14,1),fb(q,s,50,2),fb(q,s,300,3,2); H=katf(u,v)*1.0+.5*(b-.5)+.25*(c-.5); t=.92+.34*(a-.5)+.26*(b-.5)+.24*(c-.5); tz=ys(.5,.8,fb(q,s,9,9))[...,None]*.40; k=ys(.55,.82,fb(q,s,13,12))[...,None]*kir; g_=srgb(renk)*t[...,None]*(koyu+(1-koyu)*ys(0,1,katf(u,v)))[...,None]; return (g_*(1-tz)+TOZ*t[...,None]*tz)*(1-k),H*1.6
        return f
    alan(KAB,bez(0x7f7252,lambda u,v:.5+.5*np.cos((v*5.6+.25*np.sin(u*9.4))*2*np.pi)*(v>.28)+.5*(v<=.28)*0+.35*(v<=.28)))
    alan((PAK[0],PAK[1],PAK[0]+.115,PAK[3]),bez(0x6f6343,lambda u,v:np.clip(np.minimum.reduce([u,1-u,v,1-v])*9,0,1)*np.where(np.abs(v-.42)<.012,.2,1)*np.where((np.abs(u-.3)<.045)|(np.abs(u-.7)<.045),.62,1)))
    alan((PAK[0]+.116,PAK[1],PAK[2],PAK[3]),bez(0x857a66,lambda u,v:.62+.38*np.sin(v*31)*np.where((np.abs(u-.34)<.025)|(np.abs(u-.66)<.025),0,1)-np.where((np.abs(u-.34)<.025)|(np.abs(u-.66)<.025),.55,0)))
    alan(ETK,bez(0x7b6d4d,lambda u,v:np.clip(.75+.25*np.sin(v*44+3*np.sin(u*5)),0,1)*np.where(np.abs(v-.27)<.006,.25,1)*np.where(u>.93,.5,1)*np.where((np.abs(np.abs(v-.27)-.15)<.075)&(np.abs(u-.40)<.012),.25,1)))
    def deri(renk,kat):
        def f(u,v,q,s): a,b,c=fb(q,s,22,4),fb(q,s,90,5),fb(q,s,330,6,2); k=kat(u,v); t=(.85+.5*(a-.5)+.35*(b-.5)+.3*(c-.5))*k; asn=ys(.58,.8,b)[...,None]*.30; return srgb(renk)*t[...,None]*(1-asn)+srgb(0x9a7a55)*asn*t[...,None],(k+.3*c)*1.2
        return f
    alan(CIZ,deri(0x4a3524,lambda u,v:np.where(np.abs(((u+.0)%1)-.75)<.16,.40,1)*np.where((np.abs(u-.25)<.05)&((v*26%1)<.4),.55,1)))
    alan(DER,deri(0x6a4527,lambda u,v:np.where((v<.27)&((np.minimum(v%.27,.27-v%.27))<.02),.6,1)))
    alan((DER[0],DER[1]+.044,DER[0]+.053,DER[1]+.106),deri(0x6b4628,lambda u,v:np.clip(np.minimum.reduce([u,1-u,v,1-v])*8,.45,1)*np.where(np.abs(v-.52-.10*(1-np.abs(u-.5)*2))<.02,.45,1)*np.where(np.hypot(u-.5,(v-.68))<.055,1.9,1)))
    alan((MAT[0],MAT[1],MAT[2],MAT[1]+.021),bez(0x8a7c5a,lambda u,v:np.clip(np.minimum(v,1-v)*6,.2,1)))
    alan((MAT[0]+.001,MAT[1]+.022,MAT[0]+.067,MAT[3]),bez(0x857853,lambda u,v:np.clip(np.minimum.reduce([u,1-u,v,1-v])*9,.1,1)*np.where(np.abs(v-.45)<.012,.2,1)))
    alan((MAT[0]+.069,MAT[1]+.022,MAT[2],MAT[1]+.068),bez(0x5f5a45,lambda u,v:np.clip((.5-np.hypot(u-.5,v-.5))*7,.2,1)))
    alan((YAK[0],YAK[1]+.031,YAK[0]+.089,YAK[3]),bez(0x7b6d4d,lambda u,v:np.where(v<.06,.45,1)*np.where(np.abs(u-.25)<.008,.15,1)))
    duz=lambda c,b:(lambda u,v,q,s:(srgb(c)*(.85+.4*(fb(q,s,200,3)-.5)+b*np.sin(v*40)*.12)[...,None],np.zeros(s)))
    alan((YAK[0]+.060,YAK[1],YAK[0]+.091,YAK[1]+.014),duz(0x8e2f24,1)); alan((YAK[0]+.092,YAK[1],YAK[0]+.118,YAK[1]+.030),duz(0xa88f4e,3)); alan((YAK[0]+.092,YAK[1]+.031,YAK[0]+.151,YAK[1]+.061),lambda u,v,q,s:(np.where((np.abs(v-.5)>.36)[...,None],srgb(0x8e2f24),srgb(0xab9354)*(.8+.25*np.sin((u*30+v*6)*3)[...,None])),np.zeros(s))); alan((YAK[0]+.119,YAK[1],YAK[0]+.151,YAK[1]+.031),lambda u,v,q,s:(srgb(0x9c8148)*(.62+.38*np.clip(np.minimum.reduce([u,1-u,v,1-v])*7,0,1)+.25*(fb(q,s,60,3)-.5))[...,None],np.zeros(s)))
    return Image.fromarray((X.clip(0,1)*255).round().astype('u1'))
def bin_yaz(yol,bas,par):
    o=0;P=[]
    for k,a in par: a=np.ascontiguousarray(a); o=(o+3)//4*4; P.append([k,a.dtype.str[1:],a.shape[1] if a.ndim>1 else 1,o,len(a)]); o+=a.nbytes
    h=json.dumps({**bas,'p':P},separators=(',',':')).encode(); h+=b' '*(-(len(h)+4)%4); b=bytearray(struct.pack('<I',len(h))+h); t0=len(b)
    for (k,a),q in zip(par,P): b+=b'\0'*(t0+q[3]-len(b)); b+=np.ascontiguousarray(a).tobytes()
    open(yol,'wb').write(b); return len(b)
def yazk(son,ad):
    ten0=son['Ali']['b'].ten
    for a in KAR:
        s=son[a]; P,uv,W,T,TP,Nn=[s[k] for k in('P','uv','W','T','TP','N')]; n=len(P); i=np.argsort(-W,1)[:,:4]; w=np.take_along_axis(W,i,1); w[w<.02]=0; w/=np.maximum(w.sum(1,keepdims=True),1e-9); q=np.floor(w*255+.5).astype(int); q[:,0]+=255-q.sum(1); L=[]; say=[]
        HED=[{BAZ:2450,KBL:150,TEC:430,CAN:150,CVS:36,KMT:70},{BAZ:700,KBL:70,TEC:110,CAN:60,CVS:12,KMT:20},{BAZ:290,KBL:36,TEC:36,CAN:30,CVS:0,KMT:0}]; par=[]
        for l in range(4):
            for p_ in range(6):
                t=T[TP==p_]
                if l and len(t): h=HED[l-1][p_]; t=sade(P,uv*(.35 if l>1 else 1),t,h,(.05,.16,.40)[l-1]) if h and len(t)>h else (t if h else t[:0])
                par.append((f'i{l}_{p_}',t.astype('<u2').ravel())); say.append(len(t))
        lo,hi=P.min(0),P.max(0); N4=np.zeros((n,4),'i1'); N4[:,:3]=np.round(Nn*127); renk=np.full((n,4),255,'u1'); el=W[:,[j for j,x in enumerate(ad) if any(y in x for y in('Hand','Thumb','Index','Middle','Ring','Pinky'))]].sum(1); r=np.clip(s['b'].ten/ten0,0,1.6); m=(el>.62)&(np.arange(n)<s['nb'])&(TP_v(T,TP,n)==0); renk[m,:3]=np.clip(r*160,0,255); renk[~m,:3]=160
        b=bin_yaz(f'{CIK}asker59_{a}.bin',{'n':n,'lo':lo.round(6).tolist(),'en':(hi-lo).round(6).tolist(),'k':ad},[('p',np.round((P-lo)/(hi-lo)*65535).astype('<u2')),('n',N4),('uv',np.round(uv.clip(0,1)*65535).astype('<u2')),('ki',i.astype('u1')),('ka',q.astype('u1')),('c',renk)]+par); S_=np.array(say).reshape(4,6); print(a,'bayt',b,'LOD (parça)',S_.tolist(),'tam er',S_[:,:4].sum(1).tolist())
def TP_v(T,TP,n):
    v=np.zeros(n,int)
    for p_ in range(6): v[T[TP==p_].ravel()]=p_
    return v
if __name__=='__main__':
    import pickle; out,son=kur(); yazk(son,out[0][0].ad); I=boya(out,son); I.save(K0+'asker59.png'); I.save(CIK+'asker59.webp',quality=86,method=6); print('doku',os.path.getsize(CIK+'asker59.webp'))
    pickle.dump({a:{k:son[a][k] for k in('P','uv','T','TP','N')} for a in KAR},open(K0+'son.pkl','wb'))

"""BVH kaydını Ali'nin iskeletine aktarır. Dünya dönüş farkı (T duruşuna göre) taşınır; diz ve dirsek menteşesi veriden bulunur."""
import numpy as np, json, struct, glob, os, warnings; warnings.filterwarnings('ignore')
from scipy.spatial.transform import Rotation as R
from bvh import Bvh, yum
import os; GLB=os.path.join(os.path.dirname(os.path.abspath(__file__)),'../../../../../web/mj/Ali.glb')
X,Y,Z=np.eye(3); nrm=lambda v:v/np.linalg.norm(v,axis=-1,keepdims=True)
BONES=['Hips','Spine','Chest','UpperChest','Neck','Head']+[a+b for a in('Left_','Right_') for b in('Shoulder','UpperArm','LowerArm','Hand')]+[a+b for a in('Left_','Right_') for b in('UpperLeg','LowerLeg','Foot','Toes')]
class Ali:
    def __init__(s):
        d=open(GLB,'rb').read(); n=struct.unpack('<I',d[12:16])[0]; j=json.loads(d[20:20+n])['nodes']; P={c:i for i,x in enumerate(j) for c in x.get('children',[])}
        ad={x.get('name'):i for i,x in enumerate(j)}; s.ust={b:(j[P[ad[b]]]['name'] if j[P[ad[b]]]['name'] in BONES else None) for b in BONES}
        s.ust['Head']='Neck'; G={}
        def g(i):
            if i in G: return G[i]
            x=j[i]; q=R.from_quat(x.get('rotation',[0,0,0,1])); t=np.array(x.get('translation',[0,0,0]))
            if i in P: pq,pt=g(P[i]); G[i]=(pq*q,pt+pq.apply(t))
            else: G[i]=(q,t)
            return G[i]
        s.G={b:g(ad[b])[0] for b in BONES}; s.p={b:g(ad[b])[1] for b in BONES}; s.parG={'Hips':g(P[ad['Hips']])[0]}
        s.uc={a:g(ad[a+'ToesEnd'])[1] for a in('Left_','Right_')}
        s.of={b:s.G[s.ust[b]].inv().apply(s.p[b]-s.p[s.ust[b]]) for b in BONES if s.ust[b]}
        # T düzeltmesi: kollar tam yana, bacaklar tam aşağı
        s.T=dict(s.G)
        def duz(b,c,y):
            r,_=R.align_vectors([y],[nrm(s.p[c]-s.p[b])]); s.T[b]=r*s.G[b]; return r
        for a,x in(('Left_',X),('Right_',-X)):
            k=duz(a+'UpperArm',a+'LowerArm',x); k=duz(a+'LowerArm',a+'Hand',x); s.T[a+'Hand']=k*s.G[a+'Hand']
            duz(a+'UpperLeg',a+'LowerLeg',-Y); duz(a+'LowerLeg',a+'Foot',-Y)
        for a in('Left_','Right_'): # ayak ucu tam öne
            v=s.p[a+'Toes']-s.p[a+'Foot']; k=R.from_euler('y',-np.arctan2(v[0],v[2])); s.T[a+'Foot']=k*s.G[a+'Foot']; s.T[a+'Toes']=k*s.G[a+'Toes']
        s.bacak=np.linalg.norm(s.of['Left_LowerLeg'])+np.linalg.norm(s.of['Left_Foot'])
    def fk(s,q,h):
        "q: {kemik: dünya dönüşü}, h: kalça yeri → yerler"
        p={'Hips':h}
        for b in BONES[1:]: p[b]=p[s.ust[b]]+q[s.ust[b]].apply(s.of[b])
        return p
A=Ali()
M100=dict(Hips='Hips',Spine='Chest2',Chest='Chest3',UpperChest='Chest4',Neck='Neck',Head='Head')
MACC=dict(Hips='Hips',Spine='ToSpine',Chest='Spine',UpperChest='Spine1',Neck='Neck',Head='Head')
for a,k in(('Left_','Left'),('Right_','Right')):
    M100.update({a+'Shoulder':k+'Collar',a+'UpperArm':k+'Shoulder',a+'LowerArm':k+'Elbow',a+'Hand':k+'Wrist',a+'UpperLeg':k+'Hip',a+'LowerLeg':k+'Knee',a+'Foot':k+'Ankle',a+'Toes':k+'Toe'})
    MACC.update({a+'Shoulder':k+'Shoulder',a+'UpperArm':k+'Arm',a+'LowerArm':k+'ForeArm',a+'Hand':k+'Hand',a+'UpperLeg':k+'UpLeg',a+'LowerLeg':k+'Leg',a+'Foot':k+'Foot',a+'Toes':k+'ToeBase'})
MER=dict(Hips='root',Spine='lowerback',Chest='upperback',UpperChest='thorax',Neck='neck',Head='head')
for a,k in(('Left_','l'),('Right_','r')): MER.update({a+'Shoulder':k+'shoulderjoint',a+'UpperArm':k+'humerus',a+'LowerArm':k+'radius',a+'Hand':k+'hand',a+'UpperLeg':k+'femur',a+'LowerLeg':k+'tibia',a+'Foot':k+'foot',a+'Toes':k+'toes'})
def cer(a,b):  # iki eksenden dönüş: a tam, b yaklaşık
    a=nrm(a); c=nrm(np.cross(a,b)); return np.stack([a,np.cross(c,a),c],-1)
def ort(q): return q.mean()
_kal={}
def kalibre(kisi):
    "ACCAD: durma kaydından ve menteşelerden T duruşu"
    if kisi in _kal: return _kal[kisi]
    D='accad/%s_bvh/'%kisi; st=Bvh(glob.glob(D+'*_A*1_Stand.bvh')[0]); C={}; ko=Bvh(glob.glob(D+('*_C3_Run.bvh' if kisi=='Male2' else '*_C03_Run.bvh'))[0])
    n=slice(0,st.n); g=lambda b:st.g[st.i(MACC[b])]; r=(st.p[:,st.i('RightUpLeg')]-st.p[:,st.i('LeftUpLeg')]).mean(0); yaw=np.arctan2(r[2]*1.0,-r[0]); # sağ = -X olacak biçimde
    H=R.from_euler('y',-np.arctan2(-r[2],-r[0])*-1) if False else R.align_vectors([nrm(np.array([r[0],0,r[2]]))],[-X])[0]
    for b in BONES: C[b]=(H.inv()*ort(g(b))).inv()  # ΔG = G(t)·C  (dururken yalnız yön kalır)
    for a,s in(('Left_',1),('Right_',-1)):
        for u,l,e,dT,hT in((a+'UpperArm',a+'LowerArm',a+'Hand',s*X,-s*Y),(a+'UpperLeg',a+'LowerLeg',a+'Foot',-Y,X)):
            iu,il,ie=[ko.i(MACC[k]) for k in(u,l,e)]; au=nrm(ko.of[il]); al=nrm(ko.of[ie]); Q=ko.g[iu].inv()*ko.g[il]; d=Q.apply(al); nx=np.cross(np.tile(au,(ko.n,1)),d); hu=nrm(nx.sum(0)); hl=nrm(Q.inv().apply(np.tile(hu,(ko.n,1))).mean(0))
            C[u]=R.from_matrix(cer(au,hu)@cer(dT,hT).T); C[l]=R.from_matrix(cer(al,hl)@cer(dT,hT).T)
        # el: dururken önkolla aynı hizada
        gl=g(a+'LowerArm')*C[a+'LowerArm']; C[a+'Hand']=ort(g(a+'Hand').inv()*gl)
        f=st.i(MACC[a+'Foot']); v=(st.p[:,st.i(MACC[a+'Toes'])]-st.p[:,f]).mean(0); v[1]=0; dg=R.from_matrix(np.stack([np.cross(Y,nrm(v)),Y,nrm(v)],-1)); C[a+'Foot']=ort(g(a+'Foot')).inv()*dg; C[a+'Toes']=ort(g(a+'Toes')).inv()*dg
    zem=min(np.median(st.p[:,st.i(k+'Foot'),1]) for k in('Left','Right')); bac=np.linalg.norm(st.of[st.i('LeftLeg')])+np.linalg.norm(st.of[st.i('LeftFoot')])
    _kal[kisi]=(C,zem,bac); return _kal[kisi]
def bacakIK(k,a,q,p):
    """k: kalça eklemi, a: bilek hedefi, q: üst/alt bacak dünya dönüşleri → düzeltilmiş dönüşler. Diz düzlemi korunur"""
    pass
class Klip: pass
def aktar(f,fps=60):
    b=Bvh(f); acc='LeftUpLeg' in b.ad; eri='ltibia' in b.ad; M=MACC if acc else MER if eri else M100
    if acc: C,zem,bac=kalibre(os.path.basename(f).split('_')[0])
    elif eri:
        C={k:R.identity() for k in BONES}; bac=np.linalg.norm(b.of[b.i('ltibia')])+np.linalg.norm(b.of[b.i('lfoot')]); zem=None
        for a,s_ in(('Left_',X),('Right_',-X)):
            for x,y_,d in((a+'UpperArm',a+'LowerArm',s_),(a+'LowerArm',a+'Hand',s_),(a+'UpperLeg',a+'LowerLeg',-Y),(a+'LowerLeg',a+'Foot',-Y)): C[x]=R.align_vectors([nrm(b.of[b.i(M[y_])])],[d])[0]
    else: C=None; bac=np.linalg.norm(b.of[b.i('LeftKnee')])+np.linalg.norm(b.of[b.i('LeftAnkle')]); zem=None
    D={k:(b.g[b.i(M[k])]*C[k] if C else b.g[b.i(M[k])]) for k in BONES}; n=b.n
    if not acc:
        zem=np.percentile(np.minimum(b.p[:,b.i(M['Left_Foot']),1],b.p[:,b.i(M['Right_Foot']),1]),8)
        for a in('Left_','Right_'): # bilek yana az kıvrılır (bot)
            e=D[a+'Foot'].as_euler('yxz'); u=D[a+'Toes']; f0=D[a+'Foot']; D[a+'Foot']=R.from_euler('yxz',e*[1,1,.3]); D[a+'Toes']=D[a+'Foot']*(f0.inv()*u)
    if eri: # bu kayıtta köprücük kemiği aşırı döner; omuz göğsü izler
        for a in('Left_','Right_'): D[a+'Shoulder']=D['UpperChest']
    # 60 kareye getir
    t=np.arange(n)*b.dt; T=np.arange(0,t[-1],1/fps); from scipy.interpolate import CubicSpline as CS; from scipy.spatial.transform import Slerp
    D={k:Slerp(t,v)(T) for k,v in D.items()}; pos={k:CS(t,b.p[:,b.i(M[k])])(T) for k in('Hips','Left_UpperLeg','Right_UpperLeg','Left_Foot','Right_Foot','Left_Toes','Right_Toes')}
    s=A.bacak/bac; k=Klip(); k.fps=fps; k.n=len(T); k.s=s; k.D=D; k.q={e:D[e]*A.T[e] for e in BONES}; ank=A.p['Left_Foot'][1]
    y=lambda v:(v-[0,zem,0])*s+[0,ank,0]
    # kalça: iki kalça ekleminin ortası eşlenir
    ko=(pos['Left_UpperLeg']+pos['Right_UpperLeg'])/2; io=A.G['Hips'].inv().apply((A.p['Left_UpperLeg']+A.p['Right_UpperLeg'])/2-A.p['Hips']); k.h=y(ko)-k.q['Hips'].apply(io)
    dar=.5*(np.linalg.norm(A.p['Left_UpperLeg']-A.p['Right_UpperLeg'])-s*np.linalg.norm(pos['Left_UpperLeg'][0]-pos['Right_UpperLeg'][0])); yan=nrm(pos['Left_UpperLeg']-pos['Right_UpperLeg'])
    k.a={'Left_':y(pos['Left_Foot'])+yan*dar,'Right_':y(pos['Right_Foot'])-yan*dar}
    return k
def ik(k,dongu=False):
    "bilek hedeflerine iki kemikli IK; q güncellenir, erişilemeyen hedefte kalça iner"
    for tur in range(2):
        p=A.fk(k.q,k.h); ek=np.zeros(k.n)
        for a in('Left_','Right_'):
            l1=np.linalg.norm(A.of[a+'LowerLeg']); l2=np.linalg.norm(A.of[a+'Foot']); v=k.a[a]-p[a+'UpperLeg']; d=np.linalg.norm(v,axis=1); en=(l1+l2)*.997; fz=d>en; hx=v[:,0]**2+v[:,2]**2; g=np.sqrt(np.maximum(en**2-hx,.01)); ek=np.maximum(ek,np.where(fz,-v[:,1]-g,0))
        if tur==0: k.ek=ek; k.h=k.h-np.outer(np.maximum(yum(np.tile(ek,3),4)[k.n:2*k.n]*.6+ek.max()*.4,0) if dongu else yum(ek,1.5),Y)
    for a in('Left_','Right_'):
        U,L,F=a+'UpperLeg',a+'LowerLeg',a+'Foot'; l1=np.linalg.norm(A.of[L]); l2=np.linalg.norm(A.of[F]); K=p[U]; v=k.a[a]-K; d=np.clip(np.linalg.norm(v,axis=1),.1,(l1+l2)*.9995); e=nrm(v)
        eks=k.D[L].apply(X); e2=nrm(np.cross(eks,e)); # diz öne: eksen × aşağı = ileri?
        ca=np.clip((l1*l1+d*d-l2*l2)/(2*l1*d),-1,1); sa=np.sqrt(1-ca**2); il=k.D[L].apply(Z)*.5+k.D[U].apply(Z); il=nrm(il-(il*e).sum(1)[:,None]*e); diz=K+e*(l1*ca)[:,None]+il*(l1*sa)[:,None]
        for b,c0,c1 in((U,K,diz),(L,diz,K+e*d[:,None])):
            y=nrm(c1-c0); m=k.q[b].apply(nrm(A.of[L if b==U else F])); ax=np.cross(m,y); s_=np.linalg.norm(ax,axis=1); an=np.arctan2(s_,(m*y).sum(1)); k.q[b]=R.from_rotvec(ax/np.maximum(s_,1e-9)[:,None]*an[:,None])*k.q[b]
    return k
def yerel(k,sec=None):
    "yerel dönüşler [n,kemik,4] ve kalça yeri"
    o=[]
    for b in BONES: u=A.ust[b]; o.append(((k.q[u] if u else A.parG['Hips']).inv()*k.q[b]).as_quat())
    o=np.stack(o,1); return (o,k.h) if sec is None else (o[sec],k.h[sec])
def govde(k):
    "gövdenin yönü (göğüs+kalça ortalaması), radyan"
    v=k.D['UpperChest'].apply(Z)+k.D['Hips'].apply(Z); return np.unwrap(np.arctan2(v[:,0],v[:,2]))
if __name__=='__main__':
    print('Ali bacak',A.bacak,'bilek',A.p['Left_Foot'],'sol +x?',A.p['Left_UpperArm']); 
    for a in('Left_','Right_'): print(a,{b:np.round(nrm(A.p[a+c]-A.p[a+b]),2).tolist() for b,c in(('UpperArm','LowerArm'),('LowerArm','Hand'),('UpperLeg','LowerLeg'),('LowerLeg','Foot'),('Foot','Toes'))})
    k=ik(aktar('accad/Male1_bvh/Male1_C03_Run.bvh')); p=A.fk(k.q,k.h); print(k.s,k.n,'IK hata',max(np.abs(p[a+'Foot']-k.a[a]).max() for a in('Left_','Right_')),'kalça indi',k.ek.max()); print('bilek y',k.a['Left_'][:,1].min(),k.a['Right_'][:,1].min())

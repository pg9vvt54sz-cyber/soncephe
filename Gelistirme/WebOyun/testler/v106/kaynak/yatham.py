"""Yüzüstü kayıtlar: aktarım, gövde ağı, çevrim bulma (yat.py kullanır)."""
from paket import *
import json,struct
def ag():
    "modelin yüzeyi: köşe, kemik (22), ağırlık – bağlama duruşu"
    d=open(GLB,'rb').read(); n=struct.unpack('<I',d[12:16])[0]; j=json.loads(d[20:20+n]); b=d[28+n:]
    def ac(i):
        a=j['accessors'][i]; v=j['bufferViews'][a['bufferView']]; t={5121:'u1',5123:'<u2',5125:'<u4',5126:'<f4'}[a['componentType']]; c={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}[a['type']]; o=v.get('byteOffset',0)+a.get('byteOffset',0); st=v.get('byteStride',0); w=np.dtype(t).itemsize*c
        if st and st!=w: x=np.frombuffer(b,'u1',count=st*(a['count']-1)+w,offset=o); x=np.stack([x[k*st:k*st+w] for k in range(a['count'])]).tobytes(); x=np.frombuffer(x,t)
        else: x=np.frombuffer(b,t,count=a['count']*c,offset=o)
        x=x.reshape(-1,c); return x/255. if a.get('normalized') and t=='u1' else x/65535. if a.get('normalized') else x
    p=j['meshes'][0]['primitives'][0]; sk=j['skins'][0]; V=ac(p['attributes']['POSITION']).astype(float); J=ac(p['attributes']['JOINTS_0']).astype(int); W=ac(p['attributes']['WEIGHTS_0']).astype(float); ib=ac(sk['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1).astype(float)
    P={c:i for i,x in enumerate(j['nodes']) for c in x.get('children',[])}
    def kem(i):
        while j['nodes'][i].get('name') not in BONES:
            if i not in P: return 0
            i=P[i]
        return BONES.index(j['nodes'][i]['name'])
    m=np.array([kem(i) for i in sk['joints']])
    # köşeleri kemik uzayından düğüm uzayına getir (bağlama = düğüm duruşu)
    h=sk['joints'].index([i for i,x in enumerate(j['nodes']) if x.get('name')=='Hips'][0]); 
    from numpy.linalg import inv
    G=np.eye(4); G[:3,:3]=A.G['Hips'].as_matrix(); G[:3,3]=A.p['Hips']; B=inv(ib[h]); s=np.cbrt(np.linalg.det(B[:3,:3])); D=ib[h]; 
    # ölçek: kalça-baş uzaklığıyla
    hh=sk['joints'].index([i for i,x in enumerate(j['nodes']) if x.get('name')=='Head'][0]); a0=inv(ib[h])[:3,3]; a1=inv(ib[hh])[:3,3]; ol=np.linalg.norm(A.p['Head']-A.p['Hips'])/np.linalg.norm(a1-a0)
    R0=A.G['Hips'].as_matrix()@np.linalg.inv(B[:3,:3]/s); X_=(V-a0)*ol@R0.T+A.p['Hips']
    W22=np.zeros((len(V),NB)); 
    for c in range(4): np.add.at(W22,(np.arange(len(V)),m[J[:,c]]),W[:,c])
    return X_,W22/W22.sum(1,keepdims=True)
def gorunum(k):
    "gövde yönü: kalça → omuz ortası (rad)"
    p=A.fk(k.q,k.h); d=(p['Left_UpperArm']+p['Right_UpperArm'])/2-k.h; return p,np.unwrap(np.arctan2(d[:,0],d[:,2]))
def yatik(f,t0=None,t1=None,ayna=False):
    k=aktar(f); 
    if ayna: k=aynala(k)
    if t0 is not None: k=kes(k,np.arange(int(t0*60),min(k.n,int(t1*60))))
    return k

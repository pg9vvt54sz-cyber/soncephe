# kaynak klipleri ölç: kalça yüksekliği, omurga eğimi, basan ayağın hızı ve yönü, döngü farkı. Yalnız okur.
import json,struct,sys,os,numpy as np
from scipy.spatial.transform import Rotation as R
CT={5126:('<f4',4),5123:('<u2',2),5121:('u1',1)};NC={'SCALAR':1,'VEC3':3,'VEC4':4,'MAT4':16}
def glb(p):
    b=open(p,'rb').read(); l=struct.unpack('<I',b[12:16])[0]; J=json.loads(b[20:20+l]); return J,b[20+l+8:]
def acc(J,B,i):
    a=J['accessors'][i]; v=J['bufferViews'][a['bufferView']]; d,s=CT[a['componentType']]; n=NC[a['type']]; o=v.get('byteOffset',0)+a.get('byteOffset',0); assert v.get('byteStride',s*n)==s*n; return np.frombuffer(B,d,a['count']*n,o).reshape(-1,n).astype(float)
def oku(p,ad=None,fps=30):
    J,B=glb(p); N=J['nodes']; A=[a for a in J['animations'] if ad is None or a['name']==ad][0]; par={c:i for i,n in enumerate(N) for c in n.get('children',[])}; tr={}
    T=0
    for c in A['channels']:
        s=A['samplers'][c['sampler']]; t=acc(J,B,s['input'])[:,0]; v=acc(J,B,s['output']); assert s.get('interpolation','LINEAR')!='CUBICSPLINE'; tr[c['target']['node'],c['target']['path']]=(t,v); T=max(T,t[-1])
    n=int(round(T*fps))+1; tt=np.linspace(0,T,n); q={};p_={};rq={};rp={};sc={}
    def ip(k,path,df):
        if (k,path) not in tr: return np.tile(df,(n,1))
        t,v=tr[k,path]
        if path=='rotation':
            v=v.copy()
            for i in range(1,len(v)):
                if v[i]@v[i-1]<0: v[i]=-v[i]
        o=np.stack([np.interp(tt,t,v[:,j]) for j in range(v.shape[1])],1); return o/np.linalg.norm(o,axis=1)[:,None] if path=='rotation' else o
    def yap(i):
        if i in q: return
        d=N[i]; lr=np.array(d.get('rotation',[0,0,0,1.])); lt=np.array(d.get('translation',[0,0,0.])); s=np.array(d.get('scale',[1,1,1.])); u=par.get(i); L=R.from_quat(ip(i,'rotation',lr)); P=ip(i,'translation',lt)
        if u is None: q[i]=L;p_[i]=P;rq[i]=R.from_quat(lr);rp[i]=lt;sc[i]=s
        else: yap(u); q[i]=q[u]*L; p_[i]=p_[u]+q[u].apply(P*sc[u]); rq[i]=rq[u]*R.from_quat(lr); rp[i]=rp[u]+rq[u].apply(lt*sc[u]); sc[i]=sc[u]*s
    for i in range(len(N)): yap(i)
    ad_=lambda i:N[i].get('name','').split(':')[-1]
    return dict(T=T,n=n,q={ad_(i):q[i] for i in q},p={ad_(i):p_[i] for i in q},rq={ad_(i):rq[i] for i in q},rp={ad_(i):rp[i] for i in q})
def hiz(K,kemik=('LeftToeBase','RightToeBase')):
    V=[]
    for k in kemik:
        P=K['p'][k]; v=np.gradient(P,K['T']/(K['n']-1),axis=0); a=P[:,1]<=np.percentile(P[:,1],30); V.append(-np.median(v[a][:,[0,2]],0))
    return np.mean(V,0)
if __name__=='__main__':
    for p in sys.argv[1:]:
        K=oku(p); P=K['p']; h=P['Hips']; om=P['Neck']-P['Hips']; v=hiz(K); w=R.from_matrix((K['q']['Hips']*K['rq']['Hips'].inv()).as_matrix()).as_euler('yxz',degrees=True)
        w2=(K['q']['Spine2']*K['rq']['Spine2'].inv()).as_euler('yxz',degrees=True); f=lambda x:f'{x.mean():6.1f}±{np.ptp(x)/2:4.1f}'
        print(f"{os.path.basename(p)[:-4]:22s} {K['T']:.2f}s kalça y {h[:,1].mean():.2f}±{np.ptp(h[:,1])/2:.2f} yol xz {h[-1,0]-h[0,0]:5.2f} {h[-1,2]-h[0,2]:5.2f} ayak hız x {v[0]:5.2f} z {v[1]:5.2f} | kalça yön {f(w[:,0])} göğüs yön {f(w2[:,0])} | yana {f(np.degrees(np.arctan2(om[:,0],om[:,1])))} öne {f(np.degrees(np.arctan2(om[:,2],om[:,1])))} döngü farkı {np.degrees(max((K['q'][b][0].inv()*K['q'][b][-1]).magnitude() for b in('Hips','LeftUpLeg','RightUpLeg','LeftLeg','RightLeg','Spine2'))):.1f}°")

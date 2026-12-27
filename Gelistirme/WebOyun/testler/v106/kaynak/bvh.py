import numpy as np, re
from scipy.spatial.transform import Rotation as R
class Bvh:
    def __init__(s,f,fps=60):
        L=open(f,errors='replace').read(); h,m=L.split('MOTION'); s.ad=[];s.ust=[];s.of=[];s.ch=[];s.uc=[]; y=[]; son=None
        for l in h.splitlines():
            t=l.split()
            if not t: continue
            if t[0] in('ROOT','JOINT'): s.ad.append(t[1]); s.ust.append(y[-1] if y else -1); s.of.append(None); s.ch.append(None); son=len(s.ad)-1
            elif t[0]=='End': son='e'
            elif t[0]=='{': y.append(son if son!='e' else y[-1])
            elif t[0]=='}': y.pop(); 
            elif t[0]=='OFFSET':
                if son=='e': s.uc.append((y[-1],np.array(t[1:4],float)))
                else: s.of[y[-1]]=np.array(t[1:4],float)
            elif t[0]=='CHANNELS': s.ch[y[-1]]=t[2:]
        m=m.strip().splitlines(); s.dt=float(m[1].split()[-1]); D=np.array([np.array(x.split(),float) for x in m[2:] if x.strip()]); s.n=len(D)
        s.of=np.array(s.of); k=0; s.q=[]; s.kp=None
        for j,c in enumerate(s.ch):
            v=D[:,k:k+len(c)]; k+=len(c); p=[i for i,x in enumerate(c) if 'pos' in x]; r=[i for i,x in enumerate(c) if 'rot' in x]
            if p: s.kp=v[:,p]
            s.q.append(R.from_euler(''.join(c[i][0] for i in r),v[:,r],degrees=True))
        s.fk()
    def i(s,n): return s.ad.index(n)
    def fk(s):
        s.g=[];s.p=np.zeros((s.n,len(s.ad),3))
        for j,u in enumerate(s.ust):
            if u<0: s.g.append(s.q[j]); s.p[:,j]=s.kp
            else: s.g.append(s.g[u]*s.q[j]); s.p[:,j]=s.p[:,u]+s.g[u].apply(s.of[j])
def yum(x,s):
    from scipy.ndimage import gaussian_filter1d as g
    return g(x,s,axis=0,mode='nearest')
def yon(b,sag,sol,kisa=8):
    "gövde yönü (kalça çizgisinden), hız: ileri/sag m/sn"
    a=b.p[:,b.i(sag)]-b.p[:,b.i(sol)]; f=np.stack([a[:,2]*-1,a[:,0]],1); # sağ × yukarı = ileri
    # sağ kalça - sol kalça = karakterin sağı r; ileri = up × r → (r.z*1? )
    r=a[:,[0,2]]; f=np.stack([r[:,1],-r[:,0]],1); f/=np.linalg.norm(f,axis=1)[:,None]
    f=yum(f,.12/b.dt); f/=np.linalg.norm(f,axis=1)[:,None]; r=np.stack([-f[:,1],f[:,0]],1)
    k=yum(b.p[:,0][:,[0,2]],.12/b.dt)/100; v=np.gradient(k,b.dt,axis=0); return f,(v*f).sum(1),(v*r).sum(1),v

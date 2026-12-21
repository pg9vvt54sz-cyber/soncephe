import numpy as np, math, sys
from scipy.spatial import cKDTree
V=np.load(sys.argv[1]).astype(np.float64)
rng=np.random.default_rng(0); S=V[rng.choice(len(V),15000,replace=False)]
S=S-S.mean(0)
tree=None
def rot(rz,rx,ry):
    cz,sz=math.cos(rz),math.sin(rz); cx,sx=math.cos(rx),math.sin(rx); cy,sy=math.cos(ry),math.sin(ry)
    Rz=np.array([[cz,-sz,0],[sz,cz,0],[0,0,1]]); Rx=np.array([[1,0,0],[0,cx,-sx],[0,sx,cx]]); Ry=np.array([[cy,0,sy],[0,1,0],[-sy,0,cy]])
    return Ry@Rx@Rz
def score(rz,ry):
    P=S@rot(rz,0,ry).T
    P[:,0]-=np.median(P[:,0])
    M=P.copy(); M[:,0]*=-1
    d,_=cKDTree(P).query(M); return np.mean(np.minimum(d,2.0))
best=(1e9,0,0)
for rz in np.radians(np.arange(-180,180,2)):
    s=score(rz,0)
    if s<best[0]: best=(s,rz,0)
for step,span in ((0.5,3),(0.1,0.6)):
    b=best
    for rz in np.radians(np.arange(math.degrees(b[1])-span,math.degrees(b[1])+span,step)):
        for ry in np.radians(np.arange(math.degrees(b[2])-span*2,math.degrees(b[2])+span*2+1e-9,step)):
            s=score(rz,ry)
            if s<best[0]: best=(s,rz,ry)
print('best score',best[0],'rz',math.degrees(best[1]),'roll(ry)',math.degrees(best[2]))

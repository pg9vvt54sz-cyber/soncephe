import numpy as np
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components as cc
d=np.load('/tmp/claude-0/s/063057783081/scratchpad/v57/kar/rb05.npz'); P,T,L,mt,uv=[d[k] for k in('P','T','L','mt','uv')]
n=len(uv)
# uv adaları: aynı köşe + aynı uv
key=np.round(np.c_[np.zeros(n),uv]*1e5).astype(int); vi=np.zeros(n,int); vi[L.ravel()]=T.ravel(); key[:,0]=vi; _,i=np.unique(key,axis=0,return_inverse=True); i=i.ravel(); F=i[L]; m=i.max()+1
e=np.vstack([F[:,[0,1]],F[:,[1,2]]]); c,lab=cc(coo_matrix((np.ones(len(e)),(e[:,0],e[:,1])),(m,m)),directed=False); fl=lab[F[:,0]]
for k in np.unique(fl):
    s=fl==k; q=P[T[s]].reshape(-1,3); u=uv[L[s]].reshape(-1,2); print(k,'mt',np.unique(mt[s]),'üçgen',s.sum(),'yer',q.min(0).round(3).tolist(),q.max(0).round(3).tolist(),'uv',u.min(0).round(3).tolist(),u.max(0).round(3).tolist())
print(dict(zip(d['vg'],(d['W']>0).sum(0))))

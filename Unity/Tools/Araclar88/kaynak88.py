# (88) UAZ kaynakları: FBX ağları → {ad,p(m),uv,t,n0,doku,kab} listesi. y yukarı, +z ön, +x sol
import sys,os; sys.dont_write_bytecode=True; sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','Animasyon','ali71')); from fbxoku import oku; import numpy as np
def fbx(f):
    R,_=oku(f); O=[r for r in R if r[0]=='Objects'][0][2]; L=[]
    for o in O:
        if o[0]!='Geometry': continue
        d={c[0]:c for c in o[2]}; v=np.array(d['Vertices'][1][0],float).reshape(-1,3); ix=np.array(d['PolygonVertexIndex'][1][0]); u={c[0]:c[1] for c in d['LayerElementUV'][2]}; uv=np.array(u['UV'][0]).reshape(-1,2); ui=np.array(u['UVIndex'][0]) if 'UVIndex' in u else np.arange(len(ix)); m={c[0]:c[1] for c in d['LayerElementMaterial'][2]}; mt=np.array(m['Materials'][0]) if b'ByPolygon' in m['MappingInformationType'] else None
        k=np.where(ix<0,-ix-1,ix); T=[];MT=[]; s=0;pn=0
        for e in np.where(ix<0)[0]:
            for j in range(s+1,e): T.append((s,j,j+1)); MT.append(mt[pn] if mt is not None else 0)
            s=e+1; pn+=1
        T=np.array(T); c=np.c_[k,ui]; w,i=np.unique(c,axis=0,return_inverse=True); L.append(dict(ad=o[1][1].split(b'\0')[0].decode('latin1'),p=v[w[:,0]],uv=uv[w[:,1]],t=i.reshape(-1)[T],m=np.array(MT)))
    return L

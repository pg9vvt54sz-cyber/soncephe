import json,struct,sys,numpy as np
b=open('/tmp/claude-0/s/063057783081/scratchpad/v53/O/ham/SiperKit.glb','rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[28+n:]
CT={5120:np.int8,5121:np.uint8,5122:np.int16,5123:np.uint16,5125:np.uint32,5126:np.float32}; NC={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4}
def acc(i):
    a=j['accessors'][i]; v=j['bufferViews'][a['bufferView']]; o=v.get('byteOffset',0)+a.get('byteOffset',0); t=np.dtype(CT[a['componentType']]); c=NC[a['type']]; st=v.get('byteStride',0) or t.itemsize*c
    r=np.lib.stride_tricks.as_strided(np.frombuffer(B,t,offset=o,count=1) if 0 else np.frombuffer(B[o:o+st*(a['count']-1)+t.itemsize*c],np.uint8),(0,)) if 0 else np.stack([np.frombuffer(B,t,count=c,offset=o+k*st) for k in range(a['count'])])
    return r.astype(float)/(np.iinfo(t).max if a.get('normalized') else 1)
for ad in sys.argv[1:]:
    nd=[x for x in j['nodes'] if x.get('name')==ad][0]; print(ad,{k:v for k,v in nd.items() if k not in('name',)})
    for p in j['meshes'][nd['mesh']]['primitives']:
        P=acc(p['attributes']['POSITION']); N=acc(p['attributes']['NORMAL']); U=acc(p['attributes']['TEXCOORD_0']); C=acc(p['attributes']['COLOR_0']); I=acc(p['indices']).astype(int).reshape(-1,3)
        g=np.cross(P[I[:,1]]-P[I[:,0]],P[I[:,2]]-P[I[:,0]]); s=(g*N[I].mean(1)).sum(1); print(' mat',j['materials'][p['material']]['name'],'ucgen',len(I),'ters',(s<0).sum(),'renk ort',C.mean(0).round(2),'min',C.min(0).round(2),'uv v',U[:,1].min().round(3),U[:,1].max().round(3),'u',U[:,0].min().round(2),U[:,0].max().round(2),'N ort',N.mean(0).round(2),'P',P.min(0).round(2),P.max(0).round(2))
if len(sys.argv)<2:
  for x in j['nodes']:
    if '_LOD' not in x.get('name',''): continue
    for p in j['meshes'][x['mesh']]['primitives']:
        P=acc(p['attributes']['POSITION']); N=acc(p['attributes']['NORMAL']); I=acc(p['indices']).astype(int).reshape(-1,3)
        key={}; up=list(range(len(P)))
        def f(i):
            while up[i]!=i: up[i]=up[up[i]]; i=up[i]
            return i
        for i,q in enumerate(P):
            k=tuple(np.round(q*2000).astype(int)); 
            if k in key: up[f(i)]=f(key[k])
            else: key[k]=i
        for t in I: up[f(t[0])]=f(t[1]); up[f(t[2])]=f(t[1])
        G={}
        for t in I: G.setdefault(f(t[0]),[]).append(t)
        ne=0; tn=0
        for g in G.values():
            g=np.array(g); c=P[g].reshape(-1,3).mean(0); a=P[g[:,0]]-c; bb=P[g[:,1]]-c; cc=P[g[:,2]]-c; v=(np.cross(a,bb)*cc).sum()/6
            if v<-1e-5: ne+=1; tn+=len(g)
        if ne: print(x['name'],j['materials'][p['material']]['name'],'ada',len(G),'ters ada',ne,'ucgen',tn,'/',len(I))

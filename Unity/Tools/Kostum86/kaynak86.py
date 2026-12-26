# (86) iki kıyafetin kaynağını okur: parça listesi [{ad,p(m),n,uv,t,doku,mr}]. y yukarı, yüz +z, sol +x.
import sys,os,json,struct,io; import numpy as np; from PIL import Image
sys.path.insert(0,os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','Animasyon','ali71')); sys.dont_write_bytecode=True
import fbxoku
def norm(p,t):
    n=np.zeros_like(p); f=np.cross(p[t[:,1]]-p[t[:,0]],p[t[:,2]]-p[t[:,0]]); [np.add.at(n,t[:,i],f) for i in range(3)]; return n/np.maximum(1e-12,np.linalg.norm(n,axis=1))[:,None]
def glb(f):
    b=open(f,'rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[28+n:]; C={5126:'<f4',5125:'<u4',5123:'<u2',5121:'u1'}; W={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4}
    def acc(i): a=j['accessors'][i]; v=j['bufferViews'][a['bufferView']]; w=W[a['type']]; d=np.dtype(C[a['componentType']]); o=v.get('byteOffset',0)+a.get('byteOffset',0); s=v.get('byteStride',0) or w*d.itemsize; r=np.ndarray((a['count'],w),d,B,o,(s,d.itemsize)); return r.astype(float) if d.kind=='f' else r.astype(np.int64)
    def img(t): i=j['images'][j['textures'][t]['source']]; v=j['bufferViews'][i['bufferView']]; o=v.get('byteOffset',0); return Image.open(io.BytesIO(B[o:o+v['byteLength']]))
    L=[]
    def gez(i,M):
        x=j['nodes'][i]
        if 'matrix' in x: M=M@np.array(x['matrix']).reshape(4,4).T
        else: assert not any(k in x for k in('rotation','scale','translation')),x
        if 'mesh' in x:
            for q in j['meshes'][x['mesh']]['primitives']: a=q['attributes']; p=acc(a['POSITION'])@M[:3,:3].T+M[:3,3]; p=p/100 if abs(p).max()>9 else p; t=acc(q['indices']).reshape(-1,3); m=j['materials'][q['material']]['pbrMetallicRoughness']; L.append(dict(ad=j['meshes'][x['mesh']]['name'],p=p,uv=acc(a['TEXCOORD_0']),t=t,doku=img(m['baseColorTexture']['index']),mr=img(m['metallicRoughnessTexture']['index']),mruv=acc(a['TEXCOORD_%d'%m['metallicRoughnessTexture'].get('texCoord',0)]),n0=acc(a['NORMAL'])@M[:3,:3].T))
        for c in x.get('children',[]): gez(c,M)
    for r in j['scenes'][0]['nodes']: gez(r,np.eye(4))
    return L
def fbx(f,dokular):
    R,_=fbxoku.oku(f); D={r[0]:r for r in R}; O=D['Objects'][2]; ad={}; [ad.__setitem__(o[1][0],o[1][1].split(b'\0')[0].decode()) for o in O if o[0]=='Model']; bag={c[1][1]:c[1][2] for c in D['Connections'][2] if c[1][0]==b'OO'}; L=[]
    for o in O:
        if o[0]!='Geometry': continue
        c={x[0]:x for x in o[2]}; v=np.array(c['Vertices'][1][0],float).reshape(-1,3); pi=np.array(c['PolygonVertexIndex'][1][0]); U={x[0]:x[1][0] for x in c['LayerElementUV'][2]}; uv=np.array(U['UV'],float).reshape(-1,2); ui=np.array(U['UVIndex']) if 'UVIndex' in U else np.arange(len(uv)); assert U['MappingInformationType']==b'ByPolygonVertex',U['MappingInformationType']
        t=[]; s=0
        for i,e in enumerate(pi):
            if e<0: t+=[(s,k,k+1) for k in range(s+1,i)]; s=i+1
        ki=np.where(pi<0,~pi,pi); anah=np.stack([ki,ui],1); u,ters=np.unique(anah,axis=0,return_inverse=True); ters=ters.reshape(-1); p=v[u[:,0]]; w=uv[u[:,1]].copy(); w[:,1]=1-w[:,1]; a=ad[bag[o[1][0]]]
        L.append(dict(ad=a,p=np.stack([-p[:,0],p[:,2],p[:,1]],1)/100,uv=w,t=ters[np.array(t)],doku=Image.open(os.path.join(dokular,{'Bag':'bag.tga.png','HEAD':'head.tga.png','Mask':'mask.tga.png','Pant':'pant.tga.png','Top':'top.tga.png','Wings':'wings-tex.png'}[a]))))
    return L
def yaz(L,k):
    os.makedirs(k,exist_ok=True); J=[]
    for i,q in enumerate(L): q['doku'].convert('RGB').save(f'{k}/{i}.png'); J.append(dict(ad=q['ad'],p=np.round(q['p'],5).ravel().tolist(),uv=np.round(q['uv'],5).ravel().tolist(),t=q['t'].ravel().tolist(),n=np.round(norm(q['p'],q['t']),3).ravel().tolist()))
    json.dump(J,open(k+'/v.json','w'))
if __name__=='__main__':
    for L,k in((glb(sys.argv[1]),'fir'),(fbx(sys.argv[2],sys.argv[3]),'kuz')):
        for q in L: print(k,q['ad'],len(q['p']),len(q['t']),q['p'].min(0).round(3),q['p'].max(0).round(3),q['uv'].min(0).round(2),q['uv'].max(0).round(2),q['doku'].mode,q['doku'].size)
        yaz(L,sys.argv[4]+'/'+k)

import json,struct,io,numpy as np
from PIL import Image
G='/tmp/claude-0/s/063057783081/scratchpad/v61/G/'
CT={5126:'<f4',5123:'<u2',5125:'<u4',5121:'u1',5120:'i1',5122:'<i2'}; NC={'SCALAR':1,'VEC2':2,'VEC3':3,'VEC4':4,'MAT4':16}
def ac(j,D,i):
    A=j['accessors'][i]; v=j['bufferViews'][A['bufferView']]; o=v.get('byteOffset',0)+A.get('byteOffset',0); c=NC[A['type']]; t=np.dtype(CT[A['componentType']]); st=v.get('byteStride') or t.itemsize*c
    r=np.lib.stride_tricks.as_strided(np.frombuffer(D,'u1')[o:],(A['count'],t.itemsize*c),(st,1)).copy().view(t).reshape(-1,c); 
    return r.astype('f4')/np.iinfo(t).max if A.get('normalized') else r
def glb(a):
    b=open(G+a+'.glb','rb').read(); n=struct.unpack('<I',b[12:16])[0]; return json.loads(b[20:20+n]),b[20+n+8:]
def resim(j,D,tex):
    im=j['images'][j['textures'][tex]['source']]; v=j['bufferViews'][im['bufferView']]; return Image.open(io.BytesIO(D[v.get('byteOffset',0):v.get('byteOffset',0)+v['byteLength']]))
def isk(j,D):
    s=j['skins'][0]; I=ac(j,D,s['inverseBindMatrices']).reshape(-1,4,4).transpose(0,2,1).astype(float); L=[j['nodes'][q]['name'] for q in s['joints']]; return {k:np.linalg.inv(I[i])[:3,3] for i,k in enumerate(L)},L

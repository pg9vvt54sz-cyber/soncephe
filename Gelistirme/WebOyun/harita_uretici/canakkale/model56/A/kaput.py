import json,base64,struct,sys
import numpy as np
S='/tmp/claude-0/s/063057783081/scratchpad/'
b=base64.b64decode(json.load(open(S+'web/site/mj/AskeriKamyon.json'))['glb']); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[28+n:]
P=[]
for m in j['meshes']:
    for p in m['primitives']:
        a=j['accessors'][p['attributes']['POSITION']]; v=j['bufferViews'][a['bufferView']]; t={5126:'f4',5122:'i2',5123:'u2'}[a['componentType']]; st=v.get('byteStride') or 0; o=v.get('byteOffset',0)+a.get('byteOffset',0); sz=np.dtype(t).itemsize*3
        st=st or sz; q=np.ndarray((a['count'],3),dtype='<'+t,buffer=B,offset=o,strides=(st,np.dtype(t).itemsize)).astype(float)
        P.append(q)
P=np.concatenate(P); mn,mx=P.min(0),P.max(0); k=7/(mx-mn).max(); P=(P-[(mn[0]+mx[0])/2,mn[1],(mn[2]+mx[2])/2])*k
print(k, P.min(0),P.max(0))
for z in np.arange(1.5,3.6,.15):
    r=[]
    for x in np.arange(-1.2,1.21,.2):
        s=P[(abs(P[:,2]-z)<.12)&(abs(P[:,0]-x)<.12)]; r.append('%.2f'%s[:,1].max() if len(s) else ' -- ')
    print('%.2f'%z,' '.join(r))

import json,struct,sys,numpy as np
b=open(sys.argv[1],'rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[20+n+8:]
def acc(i):
    a=j['accessors'][i]; v=j['bufferViews'][a['bufferView']]; c={'SCALAR':1,'VEC3':3,'VEC4':4}[a['type']]
    o=v.get('byteOffset',0)+a.get('byteOffset',0); return np.frombuffer(B,dtype='<f4',count=a['count']*c,offset=o).reshape(-1,c)
bad=[]
for a in j['animations']:
    mv=0;keys=0
    for c in a['channels']:
        if c['target']['path']!='rotation': continue
        q=acc(a['samplers'][c['sampler']]['output']); keys=max(keys,len(q)); mv=max(mv,2*np.degrees(np.arccos(np.clip(np.abs((q@q[0]).astype("f8")),0,1))).max())
    print(f"{a['name']:18s} kare {keys:4d}  en cok kemik donusu {mv:6.1f} derece")
    if mv<3: bad.append(a['name'])
print('HAREKETSIZ:',bad)

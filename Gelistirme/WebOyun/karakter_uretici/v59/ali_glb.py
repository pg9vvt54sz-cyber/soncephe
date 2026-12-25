# Ali gövdesi: eski Erkek modelinden klipler çıkarılır (iskelet ve klipler mj/Erkek'te durur). Ağ, doku ve ağırlık aynen kalır.
import json,struct,base64
S='/tmp/claude-0/s/063057783081/scratchpad/'
b=base64.b64decode(json.load(open(S+'v32/yedek/site/mj/Erkek.json'))['glb']); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); D=b[28+n:]
print('klip',len(j.pop('animations'))); ac=set()
for m in j['meshes']:
    for p in m['primitives']: ac|=set(p['attributes'].values())|({p['indices']} if 'indices' in p else set()); assert not p.get('targets')
for s in j.get('skins',[]): ac.add(s['inverseBindMatrices'])
bvs={j['accessors'][a]['bufferView'] for a in ac}|{i['bufferView'] for i in j.get('images',[])}
O=bytearray(); nv=[]; mv={}
for k in sorted(bvs):
    v=dict(j['bufferViews'][k]); o=v.get('byteOffset',0); O+=b'\0'*(-len(O)%4); v['byteOffset']=len(O); O+=D[o:o+v['byteLength']]; mv[k]=len(nv); nv.append(v)
na=[]; ma={}
for a in sorted(ac): q=dict(j['accessors'][a]); q['bufferView']=mv[q['bufferView']]; ma[a]=len(na); na.append(q)
for m in j['meshes']:
    m['name']=m['name'].replace('Erkek','Ali')
    for p in m['primitives']:
        p['attributes']={x:ma[i] for x,i in p['attributes'].items()}
        if 'indices' in p: p['indices']=ma[p['indices']]
for s in j.get('skins',[]): s['inverseBindMatrices']=ma[s['inverseBindMatrices']]
for i in j.get('images',[]): i['bufferView']=mv[i['bufferView']]; i['name']=i.get('name','').replace('Erkek','Ali')
j['bufferViews']=nv; j['accessors']=na; O+=b'\0'*(-len(O)%4); j['buffers']=[{'byteLength':len(O)}]
h=json.dumps(j,separators=(',',':'),ensure_ascii=False).encode(); h+=b' '*(-len(h)%4)
g=struct.pack('<III',0x46546C67,2,28+len(h)+len(O))+struct.pack('<II',len(h),0x4E4F534A)+h+struct.pack('<II',len(O),0x4E4942)+bytes(O)
json.dump({'glb':base64.b64encode(g).decode()},open(S+'web/site/mj/Ali.json','w')); print(len(b),'->',len(g),[x.get('name') for x in j['nodes']][:6],[m['name'] for m in j['meshes']])

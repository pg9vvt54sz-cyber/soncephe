# paketten değiştirilen klipleri çıkarır: python3 glb_ayikla.py kaynak.json hedef.json ad…
import json,base64,struct,sys
k,h,*sil=sys.argv[1:]; D=json.load(open(k)); b=base64.b64decode(D['glb']); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[28+n:]
j['animations']=[a for a in j['animations'] if a['name'] not in sil]; BO={5120:1,5121:1,5122:2,5123:2,5125:4,5126:4}; NO=dict(SCALAR=1,VEC2=2,VEC3=3,VEC4=4,MAT4=16)
kul=[]; ani=set()
for m in j.get('meshes',[]):
    for p in m['primitives']: kul+=list(p['attributes'].values())+([p['indices']] if 'indices' in p else [])+[v for t in p.get('targets',[]) for v in t.values()]
for s in j.get('skins',[]): kul.append(s['inverseBindMatrices'])
for a in j['animations']:
    for s in a['samplers']: ani|={s['input'],s['output']}
sira=list(dict.fromkeys(kul))+sorted(ani-set(kul)); ob=bytearray(); V=[]; A=[]; Y={}; av=None
def gorsel(i): # accessor olmayan bufferView (resim)
    v=j['bufferViews'][i]; ob.extend(b'\0'*(-len(ob)%4)); y={**v,'byteOffset':len(ob)}; ob.extend(B[v.get('byteOffset',0):v.get('byteOffset',0)+v['byteLength']]); V.append(y); return len(V)-1
for im in j.get('images',[]):
    if 'bufferView' in im: im['bufferView']=gorsel(im['bufferView'])
for i in sira:
    a=dict(j['accessors'][i]); v=j['bufferViews'][a['bufferView']]; e=BO[a['componentType']]*NO[a['type']]; st=v.get('byteStride',e); o=v.get('byteOffset',0)+a.get('byteOffset',0); d=b''.join(B[o+q*st:o+q*st+e] for q in range(a['count'])); ob.extend(b'\0'*(-len(ob)%4))
    if i in ani and i not in kul:
        if av is None: av=len(V); V.append(dict(buffer=0,byteOffset=len(ob),byteLength=0))
        a['bufferView']=av; a['byteOffset']=len(ob)-V[av]['byteOffset']; ob.extend(d); V[av]['byteLength']=len(ob)-V[av]['byteOffset']
    else:
        y=dict(buffer=0,byteOffset=len(ob),byteLength=len(d)); 
        if 'target' in v: y['target']=v['target']
        V.append(y); a['bufferView']=len(V)-1; a.pop('byteOffset',None); ob.extend(d)
    Y[i]=len(A); A.append(a)
for m in j.get('meshes',[]):
    for p in m['primitives']:
        p['attributes']={q:Y[v] for q,v in p['attributes'].items()}
        if 'indices' in p: p['indices']=Y[p['indices']]
        if 'targets' in p: p['targets']=[{q:Y[v] for q,v in t.items()} for t in p['targets']]
for s in j.get('skins',[]): s['inverseBindMatrices']=Y[s['inverseBindMatrices']]
for a in j['animations']:
    for s in a['samplers']: s['input']=Y[s['input']]; s['output']=Y[s['output']]
ob.extend(b'\0'*(-len(ob)%4)); j['accessors']=A; j['bufferViews']=V; j['buffers']=[{'byteLength':len(ob)}]; t=json.dumps(j,separators=(',',':'),ensure_ascii=False).encode(); t+=b' '*(-len(t)%4)
g=struct.pack('<4sII',b'glTF',2,28+len(t)+len(ob))+struct.pack('<I4s',len(t),b'JSON')+t+struct.pack('<I4s',len(ob),b'BIN\0')+bytes(ob); D['glb']=base64.b64encode(g).decode(); json.dump(D,open(h,'w'),separators=(',',':')); print(h.split('/')[-1],len(b),'→',len(g),[a['name'] for a in j['animations']])

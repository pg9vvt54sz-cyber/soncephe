import json,sys,struct,base64,gzip
for n in ('Kit_Agac','Kit_Doga','Kit_Bitki','Uzak'):
    d=json.load(open('web/site/mj/'+n+'.json')); b=base64.b64decode(d['glb']); L=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+L])
    print('##',n,j.get('extensionsUsed'),'img',[ (i.get('name'),i.get('mimeType')) for i in j.get('images',[])][:6])
    for m in j['meshes']: print('  ',m['name'],[ (j['accessors'][p['indices']]['count']//3) for p in m['primitives']],end=';')
    print()

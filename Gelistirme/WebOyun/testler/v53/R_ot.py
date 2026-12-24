import json,struct,sys
from PIL import Image; import io
b=open(sys.argv[1],'rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n]); B=b[28+n:]
print([m['name']+':'+str(m.get('alphaMode'))+':'+str(m['pbrMetallicRoughness'].get('baseColorTexture')) for m in j['materials']], j.get('extensionsUsed'))
for nd in j['nodes']:
    if nd.get('name','').startswith(('KuruOt_A_LOD0','OluCali_A_LOD0','Kok_A_LOD1')) and 'mesh' in nd:
        for p in j['meshes'][nd['mesh']]['primitives']:
            a=j['accessors'][p['attributes']['TEXCOORD_0']]; print(nd['name'], j['materials'][p['material']]['name'], a.get('min'), a.get('max'), a['componentType'], a.get('normalized'), a['count'])

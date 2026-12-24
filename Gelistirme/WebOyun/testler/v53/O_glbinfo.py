import struct,json,sys
for p in sys.argv[1:]:
    b=open(p,'rb').read(); n=struct.unpack('<I',b[12:16])[0]; j=json.loads(b[20:20+n])
    print('##',p.split('/')[-1],len(b),'ext',j.get('extensionsUsed'),'img',[(i.get('mimeType'),j['bufferViews'][i['bufferView']]['byteLength'] if 'bufferView' in i else i.get('uri')) for i in j.get('images',[])])
    print('   nodes',[(x.get('name'),x.get('mesh'),x.get('translation')) for x in j['nodes']][:12],'mats',[m.get('name') for m in j.get('materials',[])])
    tri=0
    for m in j.get('meshes',[]):
        for q in m['primitives']: tri+=j['accessors'][q['indices']]['count']//3
    print('   tri',tri,{k:(j['accessors'][v]['componentType'],j['accessors'][v].get('normalized')) for k,v in j['meshes'][0]['primitives'][0]['attributes'].items()})

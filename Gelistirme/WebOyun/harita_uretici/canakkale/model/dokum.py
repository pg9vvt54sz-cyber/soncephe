# glb boyut dökümü: doku ve öznitelik başına KB
import sys, json, struct, os
from collections import Counter
S = '/tmp/claude-0/s/063057783081/scratchpad/v53/O/'; 
for f in sys.argv[1:]:
    b = open(f if '/' in f else f'{S}cikti/{f}.glb', 'rb').read(); n = struct.unpack('<I', b[12:16])[0]; j = json.loads(b[20:20 + n]); C = Counter(); vb = {}
    for i, v in enumerate(j['bufferViews']): vb[i] = v.get('extensions', {}).get('EXT_meshopt_compression', v)['byteLength']
    for im in j.get('images', []): C['doku ' + im['name']] += vb[im['bufferView']]
    L = Counter(); gor = set(); kos = Counter(); uc = Counter()
    for m in j['meshes']:
        for p in m['primitives']:
            for k, i in [*p['attributes'].items(), ('INDEX', p['indices'])] + [('MORPH', x) for t in p.get('targets', []) for x in t.values()]:
                bv = j['accessors'][i]['bufferView']
                if bv in gor: continue
                gor.add(bv); C[k] += vb[bv]; L[m['name'][-4:]] += vb[bv]
            kos[m['name'][-4:]] += j['accessors'][p['attributes']['POSITION']]['count']; uc[m['name'][-4:]] += j['accessors'][p['indices']]['count'] // 3
    print(os.path.basename(f), len(b) // 1024, 'KB | json', n // 1024, '|', ', '.join(f'{k} {v // 1024}' for k, v in C.most_common())); print('   düzey KB', {k: v // 1024 for k, v in L.items()}, 'köşe', dict(kos), 'üçgen', dict(uc))

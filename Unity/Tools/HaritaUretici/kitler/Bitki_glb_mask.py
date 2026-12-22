# SON CEPHE - Bitki kiti: web GLB'sindeki malzemeyi alphaMode=MASK (alphaCutoff 0.5) yapar.
# Neden: Blender 5 glTF aktarıcısı alfa bağlı malzemeyi BLEND yazar; three.js BLEND'de depthWrite=false kurar,
# bitkiler zeminin arkasında kaybolur / sıralama hatası verir. MASK = alfa testi, derinliğe yazar, telefonda ucuz.
# kullanım: python3 -I Bitki_glb_mask.py <kit.glb> [kesim=0.5]
import sys, json, struct

p = sys.argv[1]; cut = float(sys.argv[2]) if len(sys.argv) > 2 else 0.5
d = open(p, 'rb').read()
assert d[:4] == b'glTF'
n = struct.unpack('<I', d[12:16])[0]
assert d[16:20] == b'JSON'
j = json.loads(d[20:20 + n]); rest = d[20 + n:]
for m in j.get('materials', []):
    m['alphaMode'] = 'MASK'; m['alphaCutoff'] = cut; m['doubleSided'] = True
js = json.dumps(j, separators=(',', ':')).encode()
js += b' ' * ((4 - len(js) % 4) % 4)
out = b'glTF' + struct.pack('<II', 2, 12 + 8 + len(js) + len(rest)) + struct.pack('<I', len(js)) + b'JSON' + js + rest
open(p, 'wb').write(out)
print('MASK', p, len(out), 'bayt')

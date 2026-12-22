# SON CEPHE - kitleri ve yeni modelleri tarayıcı oyununun biçimine paketler.
#   mj/Kit_<Kit>.json, mj/Uzak.json, mj/<TripoModel>.json, img/d/*.jpg ve kitveri.js
# Kullanım: python3 web_paketle.py <kit_kok(ph/out)> <site> <uzak.glb|-> [<ad>=<model.glb> ...]
import sys, os, json, base64, shutil, glob
kok, site, uzak = sys.argv[1], sys.argv[2], sys.argv[3]
def mj(ad, yol):
    b = open(yol, 'rb').read(); open(os.path.join(site, 'mj', ad + '.json'), 'w').write(json.dumps({'glb': base64.b64encode(b).decode()}))
    return len(b)
kitler, veri, boyut = [], {}, {}
for d in sorted(os.listdir(kok)):
    man, glb = os.path.join(kok, d, 'kit_%s.json' % d), os.path.join(kok, d, 'web', 'Kit_%s.glb' % d)
    if not (os.path.exists(man) and os.path.exists(glb)): continue
    m = json.load(open(man)); ms = m.get('models') or []
    ms = list(ms.values()) if isinstance(ms, dict) else ms
    kitler.append(d); boyut['Kit_' + d] = mj('Kit_' + d, glb)
    for x in ms:
        e = {}
        c = x.get('col', 'box')
        if c != 'box': e['c'] = c
        if x.get('govde_r'): e['r'] = round(float(x['govde_r']), 3)
        L = x.get('lights') or []
        if L: e['i'] = [round(float(v), 3) for v in L[0]['pos']]
        if e: veri[x['name']] = e
if uzak != '-': boyut['Uzak'] = mj('Uzak', uzak)
for cift in sys.argv[4:]:
    ad, yol = cift.split('=', 1); boyut[ad] = mj(ad, yol)
os.makedirs(os.path.join(site, 'img', 'd'), exist_ok=True)
n = 0
for f in glob.glob(os.path.join(kok, 'Dokular', 'web', '*.jpg')): shutil.copy(f, os.path.join(site, 'img', 'd', os.path.basename(f))); n += 1
open(os.path.join(site, 'kitveri.js'), 'w', encoding='utf-8').write(
    '// SON CEPHE - kit verisi (web_paketle.py üretir; elle düzenleme)\n'
    'export const KITLER = %s;\nexport const KITV = %s;\n' % (json.dumps(kitler), json.dumps(veri, separators=(',', ':'))))
print('kitler', kitler, '| model verisi', len(veri), '| doku', n)
for k, v in boyut.items(): print('  %-22s %7.2f MB' % (k, v / 1e6))
print('  toplam %.2f MB' % (sum(boyut.values()) / 1e6))

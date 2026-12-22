# SON CEPHE - Bitki kiti son adımı: (1) web GLB malzemesini alphaMode=MASK yapar (Bitki_glb_mask.py ile aynı iş),
# (2) kit_Bitki.json'a model başına kaynak slug'ları / yazar / lisans / adres ve kart bilgisini ekler.
# Kart modellerinin kaynakları <kaynak kök>/<slug>/kart.json dosyasından okunur (Bitki_kart.py ve Bitki_cit.py yazar).
# kullanım: python3 -I Bitki_son.py <çıktı klasörü (S/ph/out/Bitki)> <kaynak kök (S/ph/src_Bitki)> <S/ph/models.json> [alfa kesimi=0.5]
import sys, os, json, struct

out, src, cat = sys.argv[1], sys.argv[2], json.load(open(sys.argv[3], encoding='utf-8'))
cut = float(sys.argv[4]) if len(sys.argv) > 4 else 0.5
mp = os.path.join(out, 'kit_Bitki.json'); man = json.load(open(mp, encoding='utf-8'))
# ---- GLB: MASK (Blender 5 aktarıcısı BLEND yazıyor; three.js BLEND'de derinliğe yazmaz, bitkiler sıralama hatası verir)
p = os.path.join(out, 'web', man['web']['glb']); d = open(p, 'rb').read()
assert d[:4] == b'glTF' and d[16:20] == b'JSON'
n = struct.unpack('<I', d[12:16])[0]; j = json.loads(d[20:20 + n]); rest = d[20 + n:]
for m in j.get('materials', []):
    m['alphaMode'] = 'MASK'; m['alphaCutoff'] = cut; m['doubleSided'] = True
js = json.dumps(j, separators=(',', ':')).encode(); js += b' ' * ((4 - len(js) % 4) % 4)
open(p, 'wb').write(b'glTF' + struct.pack('<II', 2, 12 + 8 + len(js) + len(rest)) + struct.pack('<I', len(js)) + b'JSON' + js + rest)
man['web']['alphaMode'] = 'MASK'; man['web']['alphaCutoff'] = cut; man['web']['doubleSided'] = True
# ---- kayıt: kaynak / yazar
for ad, e in man['models'].items():
    kp = os.path.join(src, e['slug'], 'kart.json')
    if os.path.exists(kp):
        k = json.load(open(kp, encoding='utf-8')); slugs = k['kaynak']
        e['kart'] = {a: b for a, b in k.items() if a not in ('ad', 'kaynak')}
        e['tip'] = 'kart' if e['slug'].startswith('kart_') else 'kurulu'
    else:
        slugs = [e['slug']]; e['tip'] = 'geometri'
    yz = []
    for s in slugs:
        for a in (cat.get(s, {}).get('authors') or {}):
            if a not in yz:
                yz.append(a)
    e['sources'] = slugs; e['author'] = ', '.join(yz); e['licence'] = 'CC0'
    e['url'] = [f'https://polyhaven.com/a/{s}' for s in slugs]
    e['notes'] = 'Poly Haven ' + ', '.join(f'"{s}"' for s in slugs) + f' ({e["author"]}), CC0' + \
                 ('; render edilmiş çapraz kart' if e['tip'] == 'kart' else '; doku Poly Haven, geometri yeniden kuruldu' if e['tip'] == 'kurulu' else '')
json.dump(man, open(mp, 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
print('SON', len(man['models']), 'model; GLB', os.path.getsize(p), 'bayt; kesim', cut)

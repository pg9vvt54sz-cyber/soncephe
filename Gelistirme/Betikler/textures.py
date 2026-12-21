import json, struct, io, os, sys, glob
from PIL import Image
import numpy as np
sys.path.insert(0, '.')
from ibm_check import load
OUT = '/home/user/SonCephe/Assets/SonCephe/Art/Textures'
SP = '/tmp/claude-0/s/063057783081/scratchpad'
def g(d, pred): return [x for x in glob.glob(f'{SP}/raw/{d}/*.glb') if pred(os.path.basename(x))][0]
SRC = {'Erkek': f'{SP}/raw/Assit4/Erkek.glb', 'Askim': f'{SP}/Askim_repaired.glb', 'Tererist': f'{SP}/raw/Downloads/Tererist.glb',
       'Zombi': f'{SP}/raw/2/zombi.glb', 'Kopek': g('Assitler1', lambda n: not n.startswith('Araba')), 'Araba': f'{SP}/raw/Assitler1/Araba.glb',
       'PatlamisAraba': g('Downloads', lambda n: n.startswith('Patlam')), 'Helikopter': f'{SP}/raw/2/Ucak.glb', 'YikikBina': g('2', lambda n: n.startswith('Y')),
       'Kask': f'{SP}/raw/Assit3/Kask.glb', 'ElBombasi': g('Assit3', lambda n: n.startswith('El')), 'AKM': f'{SP}/raw/Assitler/AKM.glb',
       'M416': f'{SP}/raw/Assitler/M416.glb', 'M16': f'{SP}/raw/Assit4/M16.glb', 'Bicak': g('Assitler', lambda n: n.startswith('B'))}
meta = {}
for name, path in SRC.items():
    gl, b = load(path)
    mat = gl['materials'][0]; pbr = mat.get('pbrMetallicRoughness', {})
    os.makedirs(f'{OUT}/{name}', exist_ok=True)
    def img_bytes(texinfo):
        tex = gl['textures'][texinfo['index']]
        src = tex.get('source')
        if src is None:
            src = list(tex.get('extensions', {}).values())[0]['source']
        im = gl['images'][src]; bv = gl['bufferViews'][im['bufferView']]
        return b[bv.get('byteOffset', 0): bv.get('byteOffset', 0) + bv['byteLength']], im['mimeType']
    info = {'metallic': pbr.get('metallicFactor', 1.0), 'roughness': pbr.get('roughnessFactor', 1.0), 'maps': []}
    if 'baseColorTexture' in pbr:
        data, mime = img_bytes(pbr['baseColorTexture'])
        ext = 'jpg' if 'jpeg' in mime else 'png'
        open(f'{OUT}/{name}/{name}_BaseColor.{ext}', 'wb').write(data); info['maps'].append(f'{name}_BaseColor.{ext}')
    if 'normalTexture' in mat:
        data, mime = img_bytes(mat['normalTexture'])
        ext = 'jpg' if 'jpeg' in mime else 'png'
        open(f'{OUT}/{name}/{name}_Normal.{ext}', 'wb').write(data); info['maps'].append(f'{name}_Normal.{ext}')
    if 'metallicRoughnessTexture' in pbr:
        data, mime = img_bytes(pbr['metallicRoughnessTexture'])
        a = np.asarray(Image.open(io.BytesIO(data)).convert('RGB')).astype(np.float32) / 255.0
        metal = np.clip(a[..., 2] * info['metallic'], 0, 1); rough = np.clip(a[..., 1] * info['roughness'], 0, 1)
        out = np.zeros(a.shape[:2] + (4,), np.uint8)
        out[..., 0] = (metal * 255).astype(np.uint8); out[..., 1] = out[..., 0]; out[..., 2] = out[..., 0]
        out[..., 3] = ((1 - rough) * 255).astype(np.uint8)
        Image.fromarray(out, 'RGBA').save(f'{OUT}/{name}/{name}_MetallicSmoothness.png', optimize=True)
        info['maps'].append(f'{name}_MetallicSmoothness.png')
        info['avg_metal'] = round(float(metal.mean()), 3); info['avg_smooth'] = round(float(1 - rough.mean()), 3)
    meta[name] = info
    print(name, info)
json.dump(meta, open(f'{OUT}/_materials.json', 'w'), indent=1)

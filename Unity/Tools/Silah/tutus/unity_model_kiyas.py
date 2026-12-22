# Unity silah FBX'leri, tutuş verisinin hesaplandığı silah uzayına (kutu) oturtulunca tarayıcıdaki geometriyle çakışıyor mu?
# FBX → Unity ekseni (-x, z, -y) → kutuya oturt (tek ölçek, X/Z merkez, Y taban; SCGripBuilder'ın yaptığı) → en yakın nokta uzaklığı.
# Veri Unity prefab uzayındadır (X aynalı, kabza orijinde); tarayıcı geometrisi de aynı uzaya çevrilir.
# kullanım: python unity_model_kiyas.py -- <Unity tutus_unity.json> <Art/Models> <geo> <ham tutus_unity.json> [çıktı.json]
import bpy, sys, json, numpy as np
from mathutils import kdtree
a = sys.argv[sys.argv.index('--') + 1:]; U = json.load(open(a[0])); M = a[1]; GEO = a[2]; HAM = json.load(open(a[3])); out = {}
for s in U['silahlar']:
    ad = s['ad']; bpy.ops.wm.read_factory_settings(use_empty=True)
    try: bpy.ops.import_scene.fbx(filepath=f'{M}/{ad}.fbx')
    except Exception as e: print(ad, 'FBX yok/okunamadı', e); continue
    V = []; adlar = []
    for o in bpy.data.objects:
        if o.type != 'MESH' or o.name.endswith(('_LOD1', '_LOD2')): continue
        adlar.append(o.name); V += [o.matrix_world @ v.co for v in o.data.vertices]
    V = np.array([[-v.x, v.z, -v.y] for v in V]); lo, hi = V.min(0), V.max(0); kmin, kmax = np.array(s['kutuMin']), np.array(s['kutuMax'])
    g = json.load(open(f'{GEO}/{ad}.json')); G = (np.array(g['P']).reshape(-1, 3) - np.array(HAM['silah'][ad]['kabza'])) * [-1, 1, 1]
    en = None
    for adi, D in (('aynı', [1, 1, 1]), ('Z ters', [-1, 1, -1]), ('X ayna', [-1, 1, 1]), ('Z ayna', [1, 1, -1])):
        W = V * D; lo, hi = W.min(0), W.max(0); sc = (kmax[2] - kmin[2]) / (hi[2] - lo[2])
        t = np.array([(kmin[0] + kmax[0]) / 2 - (lo[0] + hi[0]) / 2 * sc, kmin[1] - lo[1] * sc, (kmin[2] + kmax[2]) / 2 - (lo[2] + hi[2]) / 2 * sc]); W = W * sc + t
        kd = kdtree.KDTree(len(G))
        for i, p in enumerate(G): kd.insert(p, i)
        kd.balance(); ornek = W[:: max(1, len(W) // 1500)]; d = np.array([kd.find(p)[2] for p in ornek]) * 1000
        oran = ((hi - lo) * sc) / (kmax - kmin)
        r = dict(yon=adi, olcek=float(sc), kayma=t.round(5).tolist(), ort=float(d.mean()), enCok=float(d.max()), oran=oran.round(3).tolist())
        if en is None or r['ort'] < en['ort']: en = r
    out[ad] = en; print(f"{ad:10s} parçalar {adlar} | en iyi yön: {en['yon']}, ölçek {en['olcek']:.4f}, yüzey farkı ort {en['ort']:.2f} mm en çok {en['enCok']:.1f} mm, kutu oranı {en['oran']}")
if len(a) > 4: json.dump(out, open(a[4], 'w'), indent=1, ensure_ascii=False)
kotu = [k for k, v in out.items() if v['yon'] != 'aynı' or v['ort'] > 6]
print('SONUÇ:', 'UYGUN' if not kotu and len(out) == len(U['silahlar']) else 'UYUŞMUYOR ' + str(kotu)); sys.exit(1 if kotu else 0)

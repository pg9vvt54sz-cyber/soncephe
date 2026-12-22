# Unity FBX'lerinin dinlenme (bind) pozu, tutuş verisinin hesaplandığı tarayıcı modelininkiyle aynı mı?
import bpy, sys, json, numpy as np
from mathutils import Vector
d = json.load(open(sys.argv[sys.argv.index('--') + 1])); M = sys.argv[sys.argv.index('--') + 2]
ESLE = {'Hand': ['Hand'], 'ThumbProximal': ['Thumb1', 'ThumbProximal'], 'ThumbIntermediate': ['Thumb2', 'ThumbIntermediate'], 'ThumbDistal': ['Thumb3', 'ThumbDistal']}
for kar in ('Erkek', 'Askim', 'Tererist'):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f'{M}/{kar}.fbx')
    arm = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); ad = {b.name.lower().replace('_', '').replace('.', '').replace(' ', ''): b for b in arm.data.bones}
    P = {}; eksik = []
    for yan in ('Right', 'Left'):
        for k, v in d['kar'][kar]['kemik'][yan].items():
            b = ad.get(k.lower().replace('_', ''))
            if b is None: eksik.append(k); continue
            w = arm.matrix_world @ b.head_local; P[k] = (np.array([w.x, w.z, -w.y]), np.array(v['p']))
    if not P: print(kar, 'kemik adı eşleşmedi; örnek:', list(ad)[:12]); continue
    a = np.array([x[0] for x in P.values()]); b = np.array([x[1] for x in P.values()])
    s = np.linalg.norm(b - b.mean(0)) / np.linalg.norm(a - a.mean(0)); a2 = (a - a.mean(0)) * s + b.mean(0)
    hata = np.linalg.norm(a2 - b, axis=1) * 1000
    print(f'{kar}: {len(P)} kemik, FBX→tarayıcı ölçeği {s:.4f}, hizalanmış konum farkı ortalama {hata.mean():.2f} mm, en çok {hata.max():.2f} mm ({list(P)[int(hata.argmax())]}); merkez farkı {np.round((a.mean(0)*s-b.mean(0))*1000,1)} mm; eksik {len(eksik)}')

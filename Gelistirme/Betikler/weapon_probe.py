import bpy, glob, sys, bmesh
from mathutils import Vector
for f in ['raw/Assitler/AKM.glb', 'raw/Assitler/M416.glb', 'raw/Assit4/M16.glb', [x for x in glob.glob('raw/Assitler/B*.glb')][0], [x for x in glob.glob('raw/Assit3/El*.glb')][0], 'raw/Assit3/Kask.glb']:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=f)
    o = [o for o in bpy.context.scene.objects if o.type == 'MESH' and len(o.data.vertices) > 100][0]
    vs = [o.matrix_world @ v.co for v in o.data.vertices]
    mn = Vector((min(v.x for v in vs), min(v.y for v in vs), min(v.z for v in vs)))
    mx = Vector((max(v.x for v in vs), max(v.y for v in vs), max(v.z for v in vs)))
    print('W', f, 'min', tuple(round(a, 3) for a in mn), 'max', tuple(round(a, 3) for a in mx))
    L = mx.x - mn.x
    # profile along X: z-extent per 10 slices
    prof = []
    for i in range(10):
        a = mn.x + L * i / 10; b = a + L / 10
        sl = [v for v in vs if a <= v.x < b]
        if sl: prof.append((round(min(v.z for v in sl), 3), round(max(v.z for v in sl), 3), len(sl)))
        else: prof.append(None)
    print('  zprofile(x low->high)', prof)

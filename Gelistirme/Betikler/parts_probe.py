import bpy, sys, bmesh, time
from mathutils import Vector
f = sys.argv[sys.argv.index('--') + 1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=f)
o = [o for o in bpy.context.scene.objects if o.type == 'MESH' and len(o.data.vertices) > 100][0]
bm = bmesh.new(); bm.from_mesh(o.data)
bm.verts.ensure_lookup_table()
# connected components
seen = set(); comps = []
for v in bm.verts:
    if v.index in seen: continue
    stack = [v]; comp = []
    seen.add(v.index)
    while stack:
        x = stack.pop(); comp.append(x)
        for e in x.link_edges:
            y = e.other_vert(x)
            if y.index not in seen: seen.add(y.index); stack.append(y)
    comps.append(comp)
comps.sort(key=len, reverse=True)
print(f, 'components', len(comps))
for c in comps[:12]:
    mn = Vector((min(v.co.x for v in c), min(v.co.y for v in c), min(v.co.z for v in c)))
    mx = Vector((max(v.co.x for v in c), max(v.co.y for v in c), max(v.co.z for v in c)))
    print(' verts', len(c), 'min', tuple(round(a, 3) for a in mn), 'max', tuple(round(a, 3) for a in mx))

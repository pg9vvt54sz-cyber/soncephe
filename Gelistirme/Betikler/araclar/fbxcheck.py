import sys, bpy
a = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=a[0])
for o in sorted(bpy.context.scene.objects, key=lambda o: o.name):
    mats = [m.name for m in o.data.materials] if o.type == 'MESH' else []
    print(f'{o.name:18s} parent={o.parent.name if o.parent else "-":8s} loc={tuple(round(x,3) for x in o.location)} rot={tuple(round(x,3) for x in o.rotation_euler)} tris={sum(len(p.vertices)-2 for p in o.data.polygons) if o.type=="MESH" else 0} mats={mats}')

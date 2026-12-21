import sys, bpy
from mathutils import Vector
a = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.open_mainfile(filepath=a[0]); n = a[2]
sc = bpy.context.scene
sc.render.engine = 'BLENDER_WORKBENCH'; sc.render.resolution_x, sc.render.resolution_y = 900, 600
sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_cavity = True
for o in sc.objects:
    o.hide_render = not (o.name == f'{n}_LOD0' or o.name.split('.')[0] in ('Kule', 'Namlu') or o.name.startswith(('Teker_', 'Pervane_')))
for i, spec in enumerate(a[3:]):
    v = [float(x) for x in spec.split(',')]
    cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); sc.collection.objects.link(cam); sc.camera = cam
    cam.location = Vector(v[:3]); cam.rotation_euler = (Vector(v[3:6]) - cam.location).to_track_quat('-Z', 'Y').to_euler(); cd.lens = v[6] if len(v) > 6 else 35
    sc.render.filepath = f'{a[1]}_z{i}.png'; bpy.ops.render.render(write_still=True); bpy.data.objects.remove(cam)

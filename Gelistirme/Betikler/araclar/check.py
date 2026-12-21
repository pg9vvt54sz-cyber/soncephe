# Görsel kontrol: build sonrası .blend dosyasından Workbench görüntüleri
import sys, bpy, math
from mathutils import Vector
a = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.open_mainfile(filepath=a[0]); out = a[1]
n = a[2]; zoom = [float(x) for x in a[3].split(',')] if len(a) > 3 else None
sc = bpy.context.scene
sc.render.engine = 'BLENDER_WORKBENCH'; sc.render.resolution_x, sc.render.resolution_y = 1000, 620
sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_cavity = True; sh.show_shadows = False
obs = {o.name: o for o in sc.objects}
def vis(names):
    for o in sc.objects:
        o.hide_render = not any(o.name == x or o.name.startswith(x) for x in names)
body = obs[f'{n}_LOD0']
ext = max(body.dimensions); h = body.dimensions.z
def shot(name, loc, tgt, lens=35):
    cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); sc.collection.objects.link(cam); sc.camera = cam
    cam.location = Vector(loc); cam.rotation_euler = (Vector(tgt) - cam.location).to_track_quat('-Z', 'Y').to_euler(); cd.lens = lens; cd.clip_end = 2000
    sc.render.filepath = f'{out}_{name}.png'; bpy.ops.render.render(write_still=True); bpy.data.objects.remove(cam)
live = [f'{n}_LOD0', 'Teker_', 'Kule', 'Namlu', 'Pervane_']
vis(live)
shot('a34', (ext * 0.75, -ext * 0.95, h * 0.9 + ext * 0.12), (0, 0, h * 0.35))
shot('side', (ext * 1.25, 0, h * 0.45), (0, 0, h * 0.45))
shot('b34', (-ext * 0.8, ext * 0.9, h * 0.6), (0, 0, h * 0.35))
if zoom:
    shot('zoom', (zoom[0], zoom[1], zoom[2]), (zoom[3], zoom[4], zoom[5]), 35)
vis([f'{n}_Enkaz'])
shot('enkaz', (ext * 0.75, -ext * 0.95, h * 0.9 + ext * 0.12), (0, 0, h * 0.3))
vis([f'{n}_COL', f'{n}_LOD2'])
sh.color_type = 'OBJECT'
for o in sc.objects:
    o.color = (1, 0.3, 0.2, 1) if o.name.endswith('_COL') else (0.7, 0.7, 0.7, 1)
obs[f'{n}_COL'].display_type = 'WIRE'
shot('col', (ext * 0.75, -ext * 0.95, h * 0.9 + ext * 0.12), (0, 0, h * 0.35))

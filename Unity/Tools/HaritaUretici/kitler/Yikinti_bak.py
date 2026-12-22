# SON CEPHE - kit GLB'sini (web) arkadan ve üstten gösteren hızlı denetim görüntüsü (Workbench, doku renkli).
# kit_gor.cjs yalnız önden baktığı için duvarların arka yüzü, yığınların üstü burada denetlenir.
# kullanım: python -I Yikinti_bak.py -- <Kit.glb> <çıktı.png> [genişlik=1800]
import sys, os, math
import bpy
from mathutils import Vector

a = sys.argv[sys.argv.index('--') + 1:]
glb, out = a[0], a[1]; W = int(a[2]) if len(a) > 2 else 1800
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=glb)
sc = bpy.context.scene
ms = sorted([o for o in bpy.data.objects if o.type == 'MESH'], key=lambda o: o.name)
x = 0.0; hmax = 0.0; dmax = 0.0
for o in ms:
    d = o.dimensions
    o.location.x = x + d.x / 2; x += d.x + max(0.4, d.x * 0.15); hmax = max(hmax, d.z); dmax = max(dmax, d.y)
tot = x
sc.render.engine = 'BLENDER_WORKBENCH'
sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_shadows = False; sh.show_cavity = False
sh.show_backface_culling = True
sc.world = bpy.data.worlds.new('W')
cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); sc.collection.objects.link(cam); sc.camera = cam
cd.type = 'ORTHO'
from PIL import Image
parts = []
for i, (az, el) in enumerate(((180, 14), (0, 62))):
    c = Vector((tot / 2 - 0.2, 0, hmax * 0.45))
    e = math.radians(el); z = math.radians(az)
    dirv = Vector((math.cos(e) * math.sin(z), -math.cos(e) * math.cos(z), math.sin(e)))
    vis_h = hmax * math.cos(e) + dmax * math.sin(e) + 0.6
    cd.ortho_scale = tot * 1.02
    sc.render.resolution_x = W; sc.render.resolution_y = int(max(200, W * vis_h / (tot * 1.02)))
    cam.location = c + dirv * 120; cam.rotation_euler = (c - cam.location).to_track_quat('-Z', 'Y').to_euler()
    p = out + f'.{i}.png'; sc.render.filepath = p; bpy.ops.render.render(write_still=True); parts.append(p)
ims = [Image.open(p).convert('RGB') for p in parts]
sheet = Image.new('RGB', (W, sum(i.size[1] for i in ims)))
y = 0
for im in ims:
    sheet.paste(im, (0, y)); y += im.size[1]
sheet.save(out)
for p in parts:
    os.remove(p)
print('sıra (soldan sağa, arka görünüşte ters):', [o.name for o in ms])

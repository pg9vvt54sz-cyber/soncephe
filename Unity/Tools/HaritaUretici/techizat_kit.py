# Teçhizat kiti: ücretsiz modelleri (Poly Haven CC0, OpenGameArt CC0 / CC-BY) tek GLB'de toplar.
# python techizat_kit.py -- <indirilenler> <poly haven src> <cikti.glb>
import bpy, sys, os, bmesh
from mathutils import Vector
IND, PH, OUT = sys.argv[sys.argv.index('--')+1:][:3]
bpy.ops.wm.read_factory_settings(use_empty=True); C = bpy.context
def yeni(fn):
    a = set(bpy.data.objects); fn(); return [o for o in bpy.data.objects if o not in a]
def birlestir(obs, ad, boy=None, eksen='max', dec=None, uret=None):
    ms = [o for o in obs if o.type == 'MESH']
    for o in bpy.data.objects: o.select_set(False)
    for o in ms:
        if o.name not in C.scene.collection.objects and not o.users_collection: C.scene.collection.objects.link(o)
        o.select_set(True)
    C.view_layer.objects.active = ms[0]
    bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    if len(ms) > 1: bpy.ops.object.join()
    o = C.view_layer.objects.active; bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if uret: uret(o)
    if dec and len(o.data.polygons) > dec:
        m = o.modifiers.new('d', 'DECIMATE'); m.ratio = dec/len(o.data.polygons); bpy.ops.object.modifier_apply(modifier='d')
    v = [w.co for w in o.data.vertices]; mn = Vector(map(min, zip(*v))); mx = Vector(map(max, zip(*v))); d = mx-mn
    s = 1 if boy is None else boy/(max(d) if eksen == 'max' else d['xyz'.index(eksen)])
    c = (mn+mx)/2
    for w in o.data.vertices: w.co = (w.co-c)*s
    for p in o.data.polygons: p.use_smooth = True
    o.name = o.data.name = ad; print('##', ad, len(o.data.polygons), [round(x*s, 3) for x in d]); return o
def mat(ad, img=None, renk=None, metal=0, ruf=.8):
    m = bpy.data.materials.new(ad); m.use_nodes = True; b = next(n for n in m.node_tree.nodes if n.type == 'BSDF_PRINCIPLED')
    b.inputs['Metallic'].default_value = metal; b.inputs['Roughness'].default_value = ruf
    if img:
        t = m.node_tree.nodes.new('ShaderNodeTexImage'); t.image = bpy.data.images.load(img); m.node_tree.links.new(t.outputs['Color'], b.inputs['Base Color'])
    if renk: b.inputs['Base Color'].default_value = (*renk, 1)
    return m
def tek(o, m): o.data.materials.clear(); o.data.materials.append(m); [setattr(p, 'material_index', 0) for p in o.data.polygons]
# sırt çantaları (gerçek boy: 45 / 58 cm)
bl = os.path.join(IND, 'canta1/Backpack/Backpacks.blend'); td = os.path.dirname(bl)+'/'
with bpy.data.libraries.load(bl) as (a, b): b.objects = [n for n in a.objects if n.startswith('BackPack')]
for ad, kay, boy, tx in [('Canta_Kucuk_Col', 'BackPack_Tan', .44, 'Tex_Tan_BackPack.png'), ('Canta_Kucuk_Siyah', 'BackPack_Black', .44, 'Tex_Black_BackPack.png'), ('Canta_Buyuk_Col', 'BackPack_Tan_L', .56, 'Tex_Tan_LBackPack.png'), ('Canta_Buyuk_Siyah', 'BackPack_Black_L', .56, 'Tex_Black_LBackPack.png')]:
    o = birlestir([bpy.data.objects[kay]], ad, boy, 'z'); tek(o, mat(ad, td+tx, ruf=.9))
# gaz maskesi: uzun hortumun altı kesilir
def kes(o):
    v = [w.co.z for w in o.data.vertices]; z1 = max(v); bm = bmesh.new(); bm.from_mesh(o.data)
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_center_median().z < z1-.30], context='FACES'); bm.to_mesh(o.data); bm.free()
birlestir(yeni(lambda: bpy.ops.import_scene.gltf(filepath=os.path.join(IND, 'ph/old_gas_mask/old_gas_mask.gltf'))), 'Gaz_Maskesi', dec=5200, uret=kes)
g = birlestir(yeni(lambda: bpy.ops.wm.obj_import(filepath=os.path.join(IND, 'gozluk/Glasses 1/Glasses1.obj'))), 'Gozluk', .150, 'x', dec=1500); tek(g, mat('Gozluk', renk=(.012, .013, .016), metal=.3, ruf=.18))
birlestir(yeni(lambda: bpy.ops.wm.obj_import(filepath=os.path.join(IND, 'ilkyardim/FirstAid.obj'))), 'Ilkyardim_Kucuk', .20)
birlestir(yeni(lambda: bpy.ops.import_scene.gltf(filepath=os.path.join(PH, 'medical_box/medical_box_1k.gltf'))), 'Ilkyardim_Kutu', .40, dec=1800)
birlestir(yeni(lambda: bpy.ops.import_scene.gltf(filepath=os.path.join(PH, 'ammo_box/ammo_box_1k.gltf'))), 'Mermi_Kutusu', dec=2200)
birlestir(yeni(lambda: bpy.ops.import_scene.gltf(filepath=os.path.join(IND, 'ph/medical_tape/medical_tape.gltf'))), 'Bandaj', dec=700)
k = birlestir(yeni(lambda: bpy.ops.wm.obj_import(filepath=os.path.join(IND, 'icecek/a.obj'))), 'Enerji_Icecegi', .135, 'z')
# içecek: silindirik UV + kendi etiketimiz (marka yok)
from PIL import Image, ImageDraw, ImageFont
im = Image.new('RGB', (512, 512), (14, 26, 58)); dr = ImageDraw.Draw(im); 
for i in range(0, 512, 256):
    dr.polygon([(i+20, 400), (i+120, 90), (i+236, 90), (i+136, 400)], fill=(226, 160, 28)); dr.polygon([(i+140, 110), (i+92, 262), (i+128, 262), (i+104, 392), (i+176, 232), (i+138, 232), (i+184, 110)], fill=(12, 18, 32))
dr.rectangle([0, 0, 512, 52], fill=(168, 172, 178)); dr.rectangle([0, 452, 512, 512], fill=(150, 154, 160))
p = os.path.join(os.path.dirname(OUT), 'icecek.png'); im.save(p)
import math
uv = k.data.uv_layers.active or k.data.uv_layers.new()
for f in k.data.polygons:
    us = []
    for li in f.loop_indices:
        c = k.data.vertices[k.data.loops[li].vertex_index].co; us.append([li, math.atan2(c.y, c.x)/(2*math.pi)+.5, c.z/.135+.5])
    if max(u[1] for u in us)-min(u[1] for u in us) > .5:
        for u in us:
            if u[1] < .5: u[1] += 1
    for li, a, b in us: uv.data[li].uv = (a, b) if abs(f.normal.z) < .8 else (.5, .97)
tek(k, mat('Enerji_Icecegi', p, metal=.35, ruf=.35))
for im in bpy.data.images:
    if im.size[0] > 512: im.scale(512, 512)
for i, o in enumerate(o for o in C.scene.objects if o.type == 'MESH'): o.location = (0, 0, 0)
for o in list(bpy.data.objects):
    if o.type != 'MESH': bpy.data.objects.remove(o)
bpy.ops.export_scene.gltf(filepath=OUT, export_format='GLB', export_image_format='JPEG', export_jpeg_quality=82, export_apply=True)
print(os.path.getsize(OUT))

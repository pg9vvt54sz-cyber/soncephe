# SON CEPHE - büyük modellerin orta/uzak ağlarını tek GLB'de toplar (yalnız geometri; malzeme asıl modelden gelir).
# Kullanım: python -I web_uzak_birlestir.py -- <cikti.glb> <ad>=<dosya.glb> [<ad>=<dosya.glb> ...]
import bpy, sys
a = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True)
toplam = 0
for cift in a[1:]:
    ad, yol = cift.split('=', 1)
    once = set(bpy.context.scene.objects)
    bpy.ops.import_scene.gltf(filepath=yol)
    yeni = [o for o in bpy.context.scene.objects if o not in once]
    ms = [o for o in yeni if o.type == 'MESH']
    for o in bpy.context.scene.objects: o.select_set(o in ms)
    bpy.context.view_layer.objects.active = ms[0]
    if len(ms) > 1: bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active
    bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    ob.name = ad; ob.data.name = ad; ob.data.materials.clear()
    for o in yeni:
        if o is not ob and o.type != 'MESH': bpy.data.objects.remove(o)
    toplam += sum(len(p.vertices) - 2 for p in ob.data.polygons)
for o in bpy.context.scene.objects: o.select_set(o.type == 'MESH')
bpy.ops.export_scene.gltf(filepath=a[0], export_format='GLB', use_selection=True, export_materials='NONE', export_tangents=False, export_yup=True, export_apply=True)
print('## %d ag, %d ucgen' % (len([o for o in bpy.context.scene.objects if o.type == 'MESH']), toplam))

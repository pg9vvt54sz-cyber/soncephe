# SON CEPHE - çok parçalı modeller (araç enkazı gibi) için kaba "uzak" ağ:
# voksel yeniden örme + azaltma, UV'ler asıl ağdan aktarılır (aynı malzeme/doku kullanılır).
# Kullanım: python -I web_uzak.py -- <girdi.glb> <cikti.glb> <nesne_adi> <ucgen> [voksel_m=0.12]
import bpy, sys
a = sys.argv[sys.argv.index('--') + 1:]
girdi, cikti, ad, hedef = a[0], a[1], a[2], int(a[3]); voksel = float(a[4]) if len(a) > 4 else 0.12
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=girdi)
obs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
for o in bpy.context.scene.objects: o.select_set(o in obs)
bpy.context.view_layer.objects.active = obs[0]
if len(obs) > 1: bpy.ops.object.join()
src = bpy.context.view_layer.objects.active
bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
dst = src.copy(); dst.data = src.data.copy(); dst.name = ad; dst.data.name = ad; bpy.context.scene.collection.objects.link(dst)
for o in bpy.context.scene.objects: o.select_set(o is dst)
bpy.context.view_layer.objects.active = dst
m = dst.modifiers.new('v', 'REMESH'); m.mode = 'VOXEL'; m.voxel_size = voksel; m.adaptivity = 0
bpy.ops.object.modifier_apply(modifier='v')
n = sum(len(p.vertices) - 2 for p in dst.data.polygons)
m = dst.modifiers.new('d', 'DECIMATE'); m.ratio = max(0.001, hedef / max(1, n)); m.use_collapse_triangulate = True
bpy.ops.object.modifier_apply(modifier='d')
if not dst.data.uv_layers: dst.data.uv_layers.new(name=src.data.uv_layers[0].name)
m = dst.modifiers.new('t', 'DATA_TRANSFER'); m.object = src; m.use_loop_data = True; m.data_types_loops = {'UV'}; m.loop_mapping = 'POLYINTERP_NEAREST'
bpy.ops.object.datalayout_transfer(modifier='t')
bpy.ops.object.modifier_apply(modifier='t')
bpy.ops.object.shade_smooth()
dst.data.materials.clear()
for o in bpy.context.scene.objects: o.select_set(o is dst)
bpy.ops.export_scene.gltf(filepath=cikti, export_format='GLB', use_selection=True, export_materials='NONE', export_tangents=False, export_yup=True, export_apply=True)
print('## %s %d ucgen' % (ad, sum(len(p.vertices) - 2 for p in dst.data.polygons)))

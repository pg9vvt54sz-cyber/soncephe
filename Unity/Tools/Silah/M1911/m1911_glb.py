# M1911 (loafbrr_1, CC0) -> oyun GLB'si: tek yedek şarjör atılır, namlu +Z, 512 px doku
import bpy,sys,os
src,out=sys.argv[-2:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=src)
bpy.data.objects.remove(bpy.data.objects['Pistol_Magazine'])
import math,mathutils
r=bpy.data.objects['Pistol_Frame']; r.matrix_world=mathutils.Matrix.Rotation(-math.pi/2,4,'Z')@r.matrix_world
for i in bpy.data.images:
    if max(i.size)>512: i.scale(512,512)
bpy.ops.export_scene.gltf(filepath=out,export_format='GLB',export_image_format='JPEG',export_jpeg_quality=85,export_animations=False)
print('BOYUT',os.path.getsize(out))

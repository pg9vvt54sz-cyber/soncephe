import bpy, sys
from mathutils import Vector
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath='raw/Assit4/Erkek.glb')
arm = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE'][0]
print('ARM', arm.name, arm.matrix_world, arm.rotation_mode)
for o in bpy.context.scene.objects: print('OBJ', o.name, o.type, o.parent.name if o.parent else None, tuple(round(x,3) for x in o.location), tuple(round(x,3) for x in o.rotation_euler) , tuple(round(x,3) for x in o.scale))
arm.data.pose_position = 'REST'
bpy.context.view_layer.update()
for b in arm.data.bones:
    if any(k in b.name for k in ('Thumb','Index','Middle','Ring','Pinky')): continue
    print('BONE', b.name, 'parent', b.parent.name if b.parent else None, 'head', tuple(round(x,3) for x in b.head_local), 'tail', tuple(round(x,3) for x in b.tail_local), 'conn', b.use_connect)
pb = arm.pose.bones[0]
print('rotmode', pb.rotation_mode)
print([a.name for a in bpy.data.actions])
a = bpy.data.actions['fire']
print('fcurves', len(a.fcurves) if hasattr(a,'fcurves') else 'layered')

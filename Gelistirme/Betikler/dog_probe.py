import bpy
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath='raw/Assitler1/Köpek.glb')
arm = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE'][0]
arm.data.pose_position = 'REST'
for b in arm.data.bones:
    print('B', b.name, '<', b.parent.name if b.parent else None, 'h', tuple(round(x, 3) for x in b.head_local), 't', tuple(round(x, 3) for x in b.tail_local))
print([a.name for a in bpy.data.actions], [tuple(a.frame_range) for a in bpy.data.actions])

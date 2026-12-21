import bpy, sys
p=sys.argv[sys.argv.index('--')+1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=p)
arm=next(o for o in bpy.data.objects if o.type=='ARMATURE')
for b in arm.data.bones:
    h=arm.matrix_world@b.head_local
    print(b.name,'<',b.parent.name if b.parent else '-', tuple(round(v,3) for v in h))
print('MATS', [m.name for m in bpy.data.materials])
print('OBJS', [(o.name,o.type,o.parent.name if o.parent else None) for o in bpy.data.objects])

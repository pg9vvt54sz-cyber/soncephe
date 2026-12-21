import bpy, sys
p=sys.argv[sys.argv.index('--')+1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=p)
arm=next(o for o in bpy.data.objects if o.type=='ARMATURE')
print('bones', len(arm.data.bones), [b.name for b in arm.data.bones][:50])
print('actions', [a.name for a in bpy.data.actions])
print('meshes', [(o.name, len(o.data.polygons)) for o in bpy.data.objects if o.type=='MESH'])

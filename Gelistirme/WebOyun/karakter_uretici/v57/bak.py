import bpy,sys
for n in ('02','05'):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath='/tmp/claude-0/s/063057783081/scratchpad/v57/kar/rb/a%s.fbx'%n)
    for o in bpy.data.objects:
        if o.type=='MESH': print(n,o.name,len(o.data.vertices),len(o.data.polygons),[m.name for m in o.data.materials],tuple(round(x,3) for x in o.dimensions),tuple(o.scale))
        elif o.type=='ARMATURE': print(n,o.name,len(o.data.bones),tuple(o.scale),tuple(o.rotation_euler)); print([b.name for b in o.data.bones])

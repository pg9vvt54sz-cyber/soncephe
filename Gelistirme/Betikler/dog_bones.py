import bpy
bpy.ops.wm.open_mainfile(filepath='/tmp/claude-0/s/063057783081/scratchpad/kopek_anim.blend')
arm = next(o for o in bpy.data.objects if o.type=='ARMATURE')
for b in arm.data.bones:
    print(b.name, '| parent:', b.parent.name if b.parent else None, '| head', tuple(round(v,3) for v in b.head_local))
for a in bpy.data.actions:
    fc = [f.data_path for f in a.fcurves][:3] if hasattr(a,'fcurves') else None
    print('ACTION', a.name, a.frame_range[:], 'slots', len(a.slots) if hasattr(a,'slots') else '-')

import bpy
bpy.ops.wm.open_mainfile(filepath='/tmp/claude-0/s/063057783081/scratchpad/kopek_anim.blend')
arm = next(o for o in bpy.data.objects if o.type=='ARMATURE')
print('arm matrix', [list(map(lambda v: round(v,3), r)) for r in arm.matrix_world])
rb = arm.data.bones['tripo::Root']
print('root matrix_local', [list(map(lambda v: round(v,3), r)) for r in rb.matrix_local])
def fcurves(a):
    out=[]
    for l in a.layers:
        for s in l.strips:
            for cb in s.channelbags:
                out += list(cb.fcurves)
    return out
for a in bpy.data.actions:
    fcs = [f for f in fcurves(a) if f.data_path=='pose.bones["tripo::Root"].location']
    for f in fcs:
        ks=[k.co[1] for k in f.keyframe_points]
        print(a.name, 'loc', f.array_index, 'n', len(ks), 'first', round(ks[0],3), 'last', round(ks[-1],3), 'min', round(min(ks),3), 'max', round(max(ks),3))
    print(a.name, 'total fcurves', len(fcurves(a)))
for o in bpy.data.objects:
    print('OBJ', o.name, o.type, o.parent.name if o.parent else None)

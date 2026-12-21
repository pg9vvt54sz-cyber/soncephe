import bpy
bpy.ops.wm.open_mainfile(filepath='/tmp/claude-0/s/063057783081/scratchpad/kopek_anim_fixed.blend')
arm = next(o for o in bpy.data.objects if o.type=='ARMATURE')
for an in ('preset:quadruped:walk.001','Dog_Run'):
    a=bpy.data.actions[an]; arm.animation_data.action=a; arm.animation_data.action_slot=a.slots[0]
    f0,f1=int(a.frame_range[0]),int(a.frame_range[1])
    ys=[];zs=[]
    for f in range(f0,f1+1):
        bpy.context.scene.frame_set(f)
        p=arm.matrix_world @ arm.pose.bones['FrontLeg_L_3'].head
        ys.append(round(p.y,3)); zs.append(round(p.z,3))
    print(an, 'y', ys[::3]); print(an, 'z', zs[::3])

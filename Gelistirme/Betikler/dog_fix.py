# Kopek: anlamli kemik isimleri + kosu animasyonunu yerinde oynat + yurume/kosu adim uzunlugu olc
import bpy, json
from mathutils import Vector
SP='/tmp/claude-0/s/063057783081/scratchpad'
bpy.ops.wm.open_mainfile(filepath=f'{SP}/kopek_anim.blend')
arm = next(o for o in bpy.data.objects if o.type=='ARMATURE')
mesh = next(o for o in bpy.data.objects if o.type=='MESH' and o.parent==arm)
M = {'tripo::Root':'Root','bone_12':'Scapula_R','tripo::Head_0':'Neck_0','bone_19':'Neck_1','bone_20':'Head',
     'bone_21':'Jaw','bone_22':'Ears','bone_23':'Ear_L','bone_24':'Ear_R','bone_34':'TailBase_0','bone_35':'TailBase_1','bone_40':'Tail_4'}
for b in arm.data.bones:
    n=b.name
    if n in M: continue
    if n.startswith('tripo::Spine_'): M[n]=n.replace('tripo::','')
    elif n.startswith('tripo::Tail_'): M[n]=n.replace('tripo::','')
    elif n.startswith('tripo::0_Left_Limb_'): M[n]='FrontLeg_L_'+n[-1]
    elif n.startswith('tripo::0_Right_Limb_'): M[n]='FrontLeg_R_'+n[-1]
    elif n.startswith('tripo::1_Left_Limb_'): M[n]='HindLeg_L_'+n[-1]
    elif n.startswith('tripo::1_Right_Limb_'): M[n]='HindLeg_R_'+n[-1]
assert len(M)==len(arm.data.bones), (len(M), len(arm.data.bones))
def fcurves(a):
    out=[]
    for l in a.layers:
        for s in l.strips:
            for cb in s.channelbags: out += list(cb.fcurves)
    return out
# paw stride before changes (world, in armature units)
def paw_range(action, bone, axis=1):
    arm.animation_data.action = action
    if action.slots: arm.animation_data.action_slot = action.slots[0]
    f0,f1 = int(action.frame_range[0]), int(action.frame_range[1])
    vals=[]
    for f in range(f0,f1+1):
        bpy.context.scene.frame_set(f)
        vals.append((arm.matrix_world @ arm.pose.bones[bone].head)[axis])
    return max(vals)-min(vals), f1-f0
if not arm.animation_data: arm.animation_data_create()
info={}
for an in ('preset:quadruped:walk.001','Dog_Run'):
    a=bpy.data.actions[an]
    rng, n = paw_range(a, 'tripo::0_Left_Limb_3')
    info[an]={'paw_y_range':round(rng,4),'frames':n}
# zero root forward translation of Dog_Run (local X == world -Y forward); keep bob
run=bpy.data.actions['Dog_Run']
for f in fcurves(run):
    if f.data_path=='pose.bones["tripo::Root"].location' and f.array_index==0:
        ks=f.keyframe_points; x0=ks[0].co[1]; x1=ks[-1].co[1]; t0=ks[0].co[0]; t1=ks[-1].co[0]
        info['Dog_Run']['root_travel']=round(x1-x0,4)
        for k in ks:
            lin = x0+(x1-x0)*(k.co[0]-t0)/(t1-t0)
            d = k.co[1]-lin
            k.co[1]=d; k.handle_left[1]-=lin; k.handle_right[1]-=lin
        f.update()
# rename: fcurve paths + groups, vertex groups, bones
for a in bpy.data.actions:
    for f in fcurves(a):
        for old,new in M.items():
            tag=f'pose.bones["{old}"]'
            if tag in f.data_path:
                f.data_path=f.data_path.replace(tag,f'pose.bones["{new}"]'); break
    for l in a.layers:
        for s in l.strips:
            for cb in s.channelbags:
                for g in cb.groups:
                    if g.name in M: g.name=M[g.name]
for vg in mesh.vertex_groups:
    if vg.name in M: vg.name=M[vg.name]
# bone rename (do last; Blender may also try to fix paths, already done)
for b in arm.data.bones:
    b.name=M[b.name]
bad=[f.data_path for a in bpy.data.actions for f in fcurves(a) if 'tripo::' in f.data_path or 'bone_' in f.data_path]
print('leftover paths', len(bad))
print('vgroups unmatched', [vg.name for vg in mesh.vertex_groups if vg.name not in arm.data.bones][:10])
arm.animation_data.action=None
bpy.ops.wm.save_as_mainfile(filepath=f'{SP}/kopek_anim_fixed.blend')
json.dump(info, open(f'{SP}/dog_fix_info.json','w'), indent=1)
print('INFO', json.dumps(info))

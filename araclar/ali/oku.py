import bpy,sys
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=sys.argv[-2])
a=next(o for o in bpy.data.objects if o.type=='ARMATURE')
for act in list(bpy.data.actions):
 if act.name.split('|')[-1] not in ['A_TPose','ClimbUp_1m','Consume','OverhandThrow','Hit_Knockback']:bpy.data.actions.remove(act)
import json,mathutils,math
for track in list(a.animation_data.nla_tracks): a.animation_data.nla_tracks.remove(track)
scene=bpy.context.scene
m=mathutils.Matrix.Rotation(-math.pi/2,4,'X')
for act in bpy.data.actions:
 a.animation_data.action=act
 out=[]
 for f in range(int(act.frame_range[0]),int(act.frame_range[1])+1):
  scene.frame_set(f)
  bones={}
  for b in a.pose.bones:
   mat=m@a.matrix_world@b.matrix
   q=mat.to_quaternion()
   bones[b.name]=[list(mat.translation),[q.x,q.y,q.z,q.w]]
  out.append(bones)
 name=act.name.split('|')[-1]
 print(name,len(out),scene.render.fps,out[0]['pelvis'][0],out[-1]['pelvis'][0])
 with open(sys.argv[-1]+'/'+name+'.json','w') as f: json.dump({'fps':scene.render.fps,'frames':out},f)

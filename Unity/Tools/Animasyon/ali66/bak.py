import bpy,sys,json
import numpy as np
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=sys.argv[-1],ignore_leaf_bones=False)
A=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; sc=bpy.context.scene
print([tuple(x) for x in A.matrix_world])
D={'rest':{b.name:[[float(v) for v in r] for r in A.matrix_world@b.matrix_local] for b in A.data.bones},'par':{b.name:b.parent.name if b.parent else None for b in A.data.bones},'k':[]}
a=A.animation_data.action; print('kare',a.frame_range)
for f in range(1,24):
  sc.frame_set(f); D['k'].append({b.name:[[float(v) for v in r] for r in A.matrix_world@b.matrix] for b in A.pose.bones})
  g=lambda n:[round(float(D['k'][-1][n][i][3]),3) for i in range(3)]
  print(f,*[n[:8]+str(g(n)) for n in ('Hips','Left_Foot','Left_Toes','Right_Foot','Right_Toes','Left_Hand','Right_Hand','Head')])
json.dump(D,open(sys.argv[-2],'w'))

import bpy,numpy as np
D='/tmp/claude-0/s/063057783081/scratchpad/v57/kar/'
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=D+'rb/a05.fbx')
o=[q for q in bpy.data.objects if q.type=='MESH'][0]; a=[q for q in bpy.data.objects if q.type=='ARMATURE'][0]
M=np.array(o.matrix_world); A=np.array(a.matrix_world); m=o.data; m.calc_loop_triangles()
P=np.array([v.co for v in m.vertices]); P=(np.c_[P,np.ones(len(P))]@M.T)[:,:3]
n=[g.name for g in o.vertex_groups]; W=np.zeros((len(P),len(n)),'f4')
for v in m.vertices:
    for g in v.groups: W[v.index,g.group]=g.weight
T=np.array([t.vertices for t in m.loop_triangles]); L=np.array([t.loops for t in m.loop_triangles]); mt=np.array([t.material_index for t in m.loop_triangles])
uv=np.array([l.uv for l in m.uv_layers[0].data]); 
b={q.name:((A@np.append(q.head_local,1))[:3],(A@np.append(q.tail_local,1))[:3]) for q in a.data.bones}
y=lambda p:np.stack([p[...,0],p[...,2],-p[...,1]],-1)
np.savez(D+'rb05.npz',P=y(P),W=W,vg=np.array(n),T=T,L=L,mt=mt,uv=uv,bn=np.array(list(b)),bh=y(np.array([v[0] for v in b.values()])),bt=y(np.array([v[1] for v in b.values()])))
print(P.min(0),P.max(0),uv.min(0),uv.max(0)); print({k:y(np.array(b[k][0])).round(3).tolist() for k in('Bip01 Pelvis','Bip01 Head','Bip01 L UpperArm','Bip01 L Hand','Bip01 L Foot','Bip01 L Finger1','Bip01 L Finger12')})

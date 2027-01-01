import bpy,sys
import numpy as np
fb,cik=sys.argv[1:3]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=fb)
M=[o for o in bpy.data.objects if o.type=='MESH'][0]; A=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; m=M.data; m.calc_loop_triangles()
n=len(m.vertices); P=np.zeros(n*3); m.vertices.foreach_get('co',P); P=P.reshape(-1,3); P=np.c_[P[:,0],P[:,2],-P[:,1]]
nl=len(m.loops); U=np.zeros(nl*2); m.uv_layers[0].data.foreach_get('uv',U); U=U.reshape(-1,2); LV=np.zeros(nl,'i4'); m.loops.foreach_get('vertex_index',LV); LN=np.zeros(nl*3); m.corner_normals.foreach_get('vector',LN); LN=LN.reshape(-1,3); LN=np.c_[LN[:,0],LN[:,2],-LN[:,1]]
T=np.zeros(len(m.loop_triangles)*3,'i4'); m.loop_triangles.foreach_get('loops',T); T=T.reshape(-1,3)
ad=[g.name for g in M.vertex_groups]; W=np.zeros((n,len(ad)))
for v in m.vertices:
    for g in v.groups: W[v.index,g.group]+=g.weight
kem={b.name:np.array(A.matrix_world@b.matrix_local) for b in A.data.bones}
np.savez(cik,P=P,U=U,LV=LV,LN=LN,T=T,W=W,ad=np.array(ad),kad=np.array(list(kem)),K=np.array(list(kem.values())))
print(n,nl,T.shape,W.sum(1).min(),W.sum(1).max(),(W>0).sum(1).max())

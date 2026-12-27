# fbx -> npz: dünya kemik konum/dönüş (y yukarı, z ileri, m), 30 kare/sn
import sys,bpy,os,numpy as np
from mathutils import Matrix
out,*fs=sys.argv[sys.argv.index('--')+1:]
C=Matrix(((1,0,0),(0,0,1),(0,-1,0))) # blender(x,y,z)->(x,z,-y)
for f in fs:
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f); sc=bpy.context.scene; fps=sc.render.fps
    a=[o for o in bpy.data.objects if o.type=='ARMATURE'][0]; B=[b.name for b in a.data.bones]
    acts=list(bpy.data.actions); sec=os.environ.get('SEC')
    if sec: acts=[x for x in acts if any(x.name.split('|')[-1]==s for s in sec.split(','))]
    if os.environ.get('LISTE'): print('AKT',[(x.name,round((x.frame_range[1]-x.frame_range[0])/fps,2)) for x in acts]); continue
    def al(M): 
        m=C@M.to_3x3().normalized(); q=m.to_quaternion(); p=C@M.translation; return [q.x,q.y,q.z,q.w],list(p)
    R=[al(a.matrix_world@b.matrix_local) for b in a.data.bones]
    for x in acts:
        a.animation_data.action=x
        try: a.animation_data.action_slot=x.slots[0]
        except Exception: pass
        n0,n1=x.frame_range; N=int(round((n1-n0)/fps*30))+1; Q=[];P=[]
        for i in range(N):
            t=n0+i/30*fps; sc.frame_set(int(t),subframe=t-int(t)); r=[al(a.matrix_world@a.pose.bones[b].matrix) for b in B]; Q.append([v[0] for v in r]); P.append([v[1] for v in r])
        ad=(x.name.split('|')[-1] if sec else os.path.splitext(os.path.basename(f))[0]).replace(' ','_')
        np.savez(f'{out}/{ad}.npz',b=B,par=[b.parent.name if b.parent else '' for b in a.data.bones],rq=[v[0] for v in R],rp=[v[1] for v in R],q=Q,p=P); print(ad,N)

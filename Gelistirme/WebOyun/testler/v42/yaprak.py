# yüksek ayrıntılı ağaçtan yaprak kümesi + bütün ağaç görüntüsü (gerçek modelin kendi yaprak ve dalları)
import bpy,sys,numpy as np,math
from mathutils import Vector,Matrix
K='/tmp/claude-0/s/063057783081/scratchpad/v42/'; n=sys.argv[1]; obn=sys.argv[2]; tur=sys.argv[3]; ad=sys.argv[4]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=K+'model/'+n+'/'+n+'.gltf')
S=bpy.context.scene; S.render.engine='CYCLES'; S.cycles.device='CPU'; S.cycles.samples=20; S.cycles.use_denoising=False; S.cycles.max_bounces=3; S.cycles.transparent_max_bounces=24; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.threads_mode='FIXED'; S.render.threads=2; S.render.image_settings.color_mode='RGBA'
w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1); w.node_tree.nodes['Background'].inputs[1].default_value=1.15
o=bpy.data.objects[obn]
for q in list(bpy.data.objects):
    if q!=o: bpy.data.objects.remove(q)
o.location=(0,0,0); m=o.data; nv=len(m.vertices); co=np.empty(nv*3); m.vertices.foreach_get('co',co); co=co.reshape(-1,3); R=np.array(o.matrix_world.to_3x3()); co=co@R.T
np_=len(m.polygons); mi=np.empty(np_,int); m.polygons.foreach_get('material_index',mi); lt=np.empty(np_,int); m.polygons.foreach_get('loop_total',lt); ls=np.empty(np_,int); m.polygons.foreach_get('loop_start',ls); lv=np.empty(len(m.loops),int); m.loops.foreach_get('vertex_index',lv); uv=np.empty(len(m.loops)*2); m.uv_layers[0].data.foreach_get('uv',uv); uv=uv.reshape(-1,2)
assert (lt==3).all(); T=lv.reshape(-1,3); UV=uv.reshape(-1,3,2)
from scipy.sparse import coo_matrix; from scipy.sparse.csgraph import connected_components
_,wl=np.unique(np.round(co,5),axis=0,return_inverse=True); wl=wl.ravel(); a=wl[T]; nn=wl.max()+1
_,lab=connected_components(coo_matrix((np.ones(len(a)*2),(np.r_[a[:,0],a[:,1]],np.r_[a[:,1],a[:,2]])),shape=(nn,nn)),directed=False); fl=lab[a[:,0]]
yi=[i for i,s in enumerate(m.materials) if ('leaves' in s.name or 'twigs' in s.name)][0]; yap=mi==yi; fc=co[T].mean(1)
nl=fl.max()+1; cnt=np.bincount(fl,minlength=nl); cc=np.stack([np.bincount(fl,fc[:,k],nl) for k in range(3)],1)/np.maximum(cnt,1)[:,None]
Y=yap; C=cc[fl]; print('SINIR',co[a.min()>=0 and slice(None)].min(0).round(2),co.max(0).round(2),'yaprak parça',len(np.unique(fl[Y])),'yaprak sınır',fc[Y].min(0).round(2),fc[Y].max(0).round(2))
np.savez(K+'agac/'+ad+'_nokta.npz',p=cc[np.unique(fl[Y])],n=cnt[np.unique(fl[Y])])
cam=bpy.data.objects.new('c',bpy.data.cameras.new('c')); S.collection.objects.link(cam); S.camera=cam; cam.data.type='ORTHO'
def cek(sel,mer,yon,yuk,en,cik,px=(512,512)):
    me=bpy.data.meshes.new('q'); f=T[sel]; u,inv=np.unique(f,return_inverse=True); me.from_pydata(co[u].tolist(),[],inv.reshape(-1,3).tolist())
    for s in m.materials: me.materials.append(s)
    me.polygons.foreach_set('material_index',mi[sel]); ul=me.uv_layers.new(name=m.uv_layers[0].name); ul.data.foreach_set('uv',UV[sel].reshape(-1)); me.polygons.foreach_set('use_smooth',np.ones(len(f),bool)); me.update()
    q=bpy.data.objects.new('q',me); S.collection.objects.link(q); z=Vector(yon).normalized(); y=(Vector(yuk)-z*Vector(yuk).dot(z)).normalized(); x=y.cross(z); M=Matrix((x,y,z)).transposed().to_4x4(); M.translation=Vector(mer)+z*20; cam.matrix_world=M; cam.data.ortho_scale=en; cam.data.clip_end=60
    S.render.resolution_x,S.render.resolution_y=px; S.render.filepath=K+'agac/'+cik; bpy.ops.render.render(write_still=True); bpy.data.objects.remove(q); bpy.data.meshes.remove(me)
o.hide_render=True; rnd=np.random.default_rng(4); hep=np.arange(np_)
lo,hi=co.min(0),co.max(0); H=hi[2]-lo[2]; en=max(H,hi[0]-lo[0])*1.04
cek(hep,((lo[0]+hi[0])/2,0,(lo[2]+hi[2])/2),(0,-1,0),(0,0,1),en,ad+'_tam.png',(640,640))
P=cc[np.unique(fl[Y])]
if tur=='yaprakli':
    mk=np.median(P,0); r=float(sys.argv[5])
    U=P-mk; d=np.linalg.norm(U,axis=1); aday=P[(d>np.percentile(d,55))&(d<np.percentile(d,88))]
    for i in range(4):
        # en dolu 40 adaydan biri
        A=aday[rnd.choice(len(aday),60)]; say=[(np.linalg.norm(P-c,axis=1)<r).sum() for c in A]; c=A[int(np.argsort(say)[-1-3*i])]
        yon=(c-mk); yon/=np.linalg.norm(yon); sel=np.where((np.linalg.norm(C-c,axis=1)<r)&Y | ((np.linalg.norm(fc-c,axis=1)<r*.8)&~Y))[0]
        yk=(0,0,1) if abs(yon[2])<.85 else (0,1,0); cek(sel,c,yon,yk,r*2.15,f'{ad}_{i}.png')
else: # iğne yapraklı: gövdeden dışa bir dal katı, üstten
    for i,(z0,ac) in enumerate(((.22,0.4),(.36,2.2),(.52,4.0),(.72,5.2))):
        z=lo[2]+H*z0; an=np.arctan2(C[:,1],C[:,0]); rr=np.hypot(C[:,0],C[:,1]); da=np.abs((an-ac+math.pi)%(2*math.pi)-math.pi); egim=C[:,2]-z
        sel=np.where((da<.62)&(np.abs(egim)<H*.075)&(rr>.05))[0]; L=np.percentile(rr[sel],99.5); print('dal',i,len(sel),L.round(2))
        cek(sel,(math.cos(ac)*L/2,math.sin(ac)*L/2,z),(0,0,1),(math.cos(ac),math.sin(ac),0),L*1.06,f'{ad}_{i}.png')
print('TAMAM')

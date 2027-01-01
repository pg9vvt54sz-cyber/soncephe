#!/usr/bin/env python3
"""Eldiven resimleri (envanter, mağaza, RP): Ali modelinin elinden, oyundaki eldiven gölgelendiricisinin aynı hesabıyla (web/eldiven.js) bir çift eldiven çizer. bpy gerekir.
  python eldiven_ikon.py <çıktı klasörü> karbon pembe … eldiven_orman=#495132 …   (ad: desen; ad=#renk: düz asker eldiveni)"""
import warnings; warnings.simplefilter('ignore'); import bpy, bmesh, numpy as np, sys, json, math, os
from mathutils import Matrix, Vector
U=os.path.join(os.path.dirname(os.path.abspath(__file__)),'..','..','Assets/SonCephe/Art/Web/'); C=sys.argv[1]; os.makedirs(C,exist_ok=True); IST=sys.argv[2:]; N=int(os.environ.get('BOY','384'))
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=U+'Karakter/Ali.glb')
o=bpy.data.objects['Govde']; m=o.data; M=o.matrix_world; G={g.index:g.name for g in o.vertex_groups}
def el(v): return sum(g.weight for g in v.groups if G[g.group].startswith('Left_') and ('Hand' in G[g.group] or any(q in G[g.group] for q in ('Index','Middle','Pinky','Ring','Thumb'))))
w=np.array([el(v) for v in m.vertices]); P=np.array([M@v.co for v in m.vertices]); print('el',(w>.55).sum(),P[w>.55].min(0),P[w>.55].max(0))
B=P[w>.55]; x0=np.abs(B[:,0]).min(); L=np.abs(B[:,0]).max()-x0; zc=-(B[:,1].min()+B[:,1].max())/2; yc=(B[:,2].min()+B[:,2].max())/2
bm=bmesh.new(); bm.from_mesh(m); bm.verts.ensure_lookup_table(); lw=bm.verts.layers.float.new('w')
for v in bm.verts: v[lw]=w[v.index]; v.co=P[v.index]
sgx=np.sign(B[:,0].mean()); KES=-.17; bmesh.ops.delete(bm,geom=[f for f in bm.faces if max((v.co.x*sgx-x0)/L for v in f.verts)<KES or min(v.co.x*sgx for v in f.verts)<0],context='FACES'); bmesh.ops.bisect_plane(bm,geom=bm.verts[:]+bm.edges[:]+bm.faces[:],plane_co=(sgx*(x0+KES*L),0,0),plane_no=(sgx,0,0),clear_inner=True); bmesh.ops.delete(bm,geom=[v for v in bm.verts if not v.link_faces],context='VERTS'); bmesh.ops.remove_doubles(bm,verts=bm.verts,dist=L*.002)
k=bpy.data.meshes.new('el'); bm.to_mesh(k); k.polygons.foreach_set('use_smooth',[True]*len(k.polygons)); e=bpy.data.objects.new('el',k)
for q in list(bpy.data.objects):
    if q is not e: bpy.data.objects.remove(q)
S=bpy.context.scene; S.collection.objects.link(e); s=e.modifiers.new('s','SUBSURF'); s.levels=s.render_levels=4; s.boundary_smooth='PRESERVE_CORNERS'; s.subdivision_type='CATMULL_CLARK'
dg=bpy.context.evaluated_depsgraph_get(); k2=bpy.data.meshes.new_from_object(e.evaluated_get(dg)); e.modifiers.clear(); e.data=k2
n=len(k2.vertices); p=np.empty(n*3); k2.vertices.foreach_get('co',p); p=p.reshape(-1,3); nr=np.empty(n*3); k2.vertices.foreach_get('normal',nr); nr=nr.reshape(-1,3); sg=np.sign(p[:,0].mean())
ex=(np.abs(p[:,0])-x0)/L; ey=(-p[:,1]-zc)/L; ez=(p[:,2]-yc)/L; print('n',n,'ex',ex.min(),ex.max(),'ey',ey.min(),ey.max(),'ez',ez.min(),ez.max())
p2=p+nr*.014*L; man=1-np.clip((ex-.10)/.025,0,1); p2+=nr*(man*(.018+.030*np.clip(-ex/.15,0,1))*L)[:,None] # manşet kalın
# el kendi ekseninde: parmaklar yukarı (ekranda +z), elin üstü kameraya (-y)
q=np.c_[ey*sg, -ez, ex-.5]*1.0; q[:,0]*=1; k2.vertices.foreach_set('co',np.c_[(-p2[:,1]-zc)/L*sg, -(p2[:,2]-yc)/L, (np.abs(p2[:,0])-x0)/L-.5].ravel()); k2.update()
ss=lambda a,b,x:(lambda t:t*t*(3-2*t))(np.clip((x-a)/(b-a),0,1)); J=json.load(open(U+'Veri/desenler.json'))['desenler']; kt=.34
ad_=k2.attributes.new('renk','FLOAT_COLOR','POINT'); pu=k2.attributes.new('puruz','FLOAT','POINT'); me=k2.attributes.new('metal','FLOAT','POINT'); isi=k2.attributes.new('isi','FLOAT','POINT')
def lin(c): c=np.asarray(c,float); return np.where(c<=.04045,c/12.92,((c+.055)/1.055)**2.4)
def boya(id):
    ust=ss(-.25,.30,nr[:,2]); mn=1-ss(.10,.125,ex); dik=(1-ss(.004,.012,np.abs(ex-.125)))*(np.mod(ey*26,1)>.35); par=(1-ss(.004,.016,np.abs(ex-.60)))+(1-ss(.003,.013,np.abs(ex-.80))); kr=.82+.36*min(1,kt*2.2)
    deri=np.array([.030,.031,.034])*(1+.5*np.sin(ex*210)*np.sin(ey*210))[:,None]; eD=ust*(1-mn)*(1-.75*np.minimum(1,par))
    if id.startswith('#'): # asker eldiveni: düz renk kumaş, koyu avuç ve şeritler
        r=lin([int(id[i:i+2],16)/255 for i in (1,3,5)]); eC=np.tile(r,(n,1)); al=np.zeros(n); mt=0; pz=.72; ek=0; kiz=0; eC=eC*(1+.10*np.sin(ex*330)*np.sin(ey*330))[:,None]
    else:
        im=bpy.data.images.load(U+f'KarakterDoku/eldiven_{id}_Renk.png',check_existing=True); W,H=im.size; a=np.array(im.pixels[:]).reshape(H,W,4); u=np.mod(ex*.62+.08,1)*W-.5; v=np.mod((ey+ez*.5)*1.15+.5,1)*H-.5; i0=np.floor(u).astype(int); j0=np.floor(v).astype(int); fu=(u-i0)[:,None]; fv=(v-j0)[:,None]; A=lambda i,j:a[j%H,i%W]
        t=(A(i0,j0)*(1-fu)+A(i0+1,j0)*fu)*(1-fv)+(A(i0,j0+1)*(1-fu)+A(i0+1,j0+1)*fu)*fv; eC=lin(t[:,:3]); al=t[:,3]; d=J.get(id); mt,pz,ek=(d['metal'],d['puruz'],d['isima']) if d else (.02,.46,0); kiz=id=='kiz'
    if not id.startswith('#') and kiz: deri=np.tile(np.array([.78,.26,.46]),(n,1))
    c=deri*(1-eD[:,None])+eC*kr*eD[:,None]; c=c*(1-mn*.35)[:,None]+eC*.55*(mn*.35)[:,None] if not kiz else c*(1-mn)[:,None]+eC*.92*mn[:,None]; c=c*(1-dik*.8*(not kiz))[:,None]+np.array([.72,.68,.58])*(dik*.8*(not kiz))[:,None]
    ad_.data.foreach_set('color',np.c_[np.clip(c,0,1),np.ones(n)].ravel().astype('f')); pu.data.foreach_set('value',(.62+(max(.26,pz)-.62)*eD).astype('f')); me.data.foreach_set('value',(mt*.6*eD).astype('f')); isi.data.foreach_set('value',(al*ek*.8*eD).astype('f'))
mal=bpy.data.materials.new('e'); mal.use_nodes=True; nt=mal.node_tree; b=nt.nodes['Principled BSDF']
def at(ad,g,ren=False): a=nt.nodes.new('ShaderNodeAttribute'); a.attribute_name=ad; nt.links.new(a.outputs['Color' if ren else 'Fac'],b.inputs[g])
at('renk','Base Color',1); at('puruz','Roughness'); at('metal','Metallic'); at('renk','Emission Color',1); at('isi','Emission Strength'); k2.materials.clear(); k2.materials.append(mal)
S.render.engine='CYCLES'; S.cycles.samples=24; S.cycles.use_denoising=False; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.resolution_x=S.render.resolution_y=N; S.render.image_settings.file_format='PNG'; S.render.image_settings.color_mode='RGBA'
W=bpy.data.worlds.new('w'); S.world=W; W.use_nodes=True; W.node_tree.nodes['Background'].inputs[0].default_value=(.85,.9,1,1); W.node_tree.nodes['Background'].inputs[1].default_value=.55
def isik(r,g,re=(1,1,1),aci=6): l=bpy.data.lights.new('l','SUN'); l.energy=g; l.color=re; l.angle=math.radians(aci); q=bpy.data.objects.new('l',l); q.rotation_euler=[math.radians(t) for t in r]; S.collection.objects.link(q)
isik((48,0,-38),2.7,(1,.97,.92)); isik((70,0,130),1.3,(.7,.82,1)); isik((20,0,60),.7)
e2=bpy.data.objects.new('el2',k2); S.collection.objects.link(e2)
e.matrix_world=Matrix.Translation((.20,-.14,-.02))@Matrix.Rotation(math.radians(9),4,'Y')@Matrix.Rotation(math.radians(-16),4,'Z'); e2.matrix_world=Matrix.Translation((-.22,.16,.03))@Matrix.Rotation(math.radians(-11),4,'Y')@Matrix.Rotation(math.radians(18),4,'Z')@Matrix.Scale(-1,4,(1,0,0))
cam=bpy.data.cameras.new('c'); cam.type='ORTHO'; cam.ortho_scale=1.42; co=bpy.data.objects.new('c',cam); co.location=(0,-6,.45); co.rotation_euler=(math.radians(85),0,0); S.collection.objects.link(co); S.camera=co
for i in IST:
    ad,_,kod=i.partition('='); boya(kod or ad); S.render.filepath=f'{C}/{ad}.png'; bpy.ops.render.render(write_still=True)

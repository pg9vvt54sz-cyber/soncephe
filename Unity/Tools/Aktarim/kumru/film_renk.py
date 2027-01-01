# film_renk.py <film klasörü> <çıktı.png> <açı> <glb> ad|no … : dokulu kareler (tek satır)
import bpy,sys,json,math,struct,numpy as np,os
D,out,ac,G=sys.argv[1:5]; L=sys.argv[5:]; z=np.load(D+'/kare.npz'); B=json.loads(str(z['bilgi'])); bpy.ops.wm.read_factory_settings(use_empty=True); S=bpy.context.scene; S.render.engine='CYCLES'; S.cycles.samples=8; S.cycles.use_denoising=True; S.view_settings.view_transform='Standard'
b=open(G,'rb').read(); n=struct.unpack('<I',b[12:16])[0]; d=json.loads(b[20:20+n]); p=d['meshes'][0]['primitives'][0]; a=d['accessors'][p['attributes']['TEXCOORD_0']]; v=d['bufferViews'][a['bufferView']]; UV=np.frombuffer(b,'<u2',a['count']*2,28+n+v['byteOffset']).reshape(-1,2)/65535; UV=np.c_[UV[:,0],1-UV[:,1]]
W=bpy.data.worlds.new('w'); S.world=W; W.use_nodes=True; W.node_tree.nodes['Background'].inputs[0].default_value=(.55,.62,.7,1); W.node_tree.nodes['Background'].inputs[1].default_value=.9
m=bpy.data.materials.new('k'); m.use_nodes=True; nt=m.node_tree; pr=nt.nodes['Principled BSDF']; pr.inputs['Roughness'].default_value=.75; im=nt.nodes.new('ShaderNodeTexImage'); im.image=bpy.data.images.load(os.path.join(os.path.dirname(G),d['images'][0]['uri'])); nt.links.new(im.outputs[0],pr.inputs['Base Color'])
def duz(ad,c): q=bpy.data.materials.new(ad); q.use_nodes=True; q.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(*c,1); return q
MS,MY=duz('s',(.05,.05,.055)),duz('y',(.2,.28,.2))
def ag(v,f,mt,x,r,uv=None):
    c,s=math.cos(r),math.sin(r); X,Y,Z=v[:,0]*c+v[:,2]*s,v[:,1],-v[:,0]*s+v[:,2]*c; k=bpy.data.meshes.new('m'); k.from_pydata(np.c_[X+x,-Z,Y].tolist(),[],f.tolist()); 
    if uv is not None: u=k.uv_layers.new(); u.data.foreach_set('uv',uv[f.ravel()].ravel()); k.polygons.foreach_set('use_smooth',[True]*len(k.polygons))
    k.materials.append(mt); o=bpy.data.objects.new('o',k); S.collection.objects.link(o)
AR=1.15; r=math.radians(float(ac))
for i,a in enumerate(L):
    f=a.split('|')[0]; ag(z['g|'+a],z['yuz'],m,i*AR,r,UV)
    if 's|'+a in z: ag(z['s|'+a],z['yuz_'+B['silah'][f]],MS,i*AR,r)
IK=os.environ.get('IKON')
if not IK: ag(np.array([[-9,0,2],[30,0,2],[30,0,-2],[-9,0,-2]],float),np.array([[0,1,2],[0,2,3]]),MY,0,0)
for e,g in(((.9,0,.5),2.4),((-.9,0,.3),1.2)): l=bpy.data.lights.new('l','SUN'); l.energy=g; o=bpy.data.objects.new('l',l); o.rotation_euler=e; S.collection.objects.link(o)
c=bpy.data.cameras.new('c'); c.type='ORTHO'; co=bpy.data.objects.new('c',c); S.collection.objects.link(co); S.camera=co; gen=AR*len(L); c.ortho_scale=max(gen,2.2); S.render.resolution_x=int(gen*230); S.render.resolution_y=int(2.2*230); co.location=((len(L)-1)*AR/2,-20,1.0+.9); co.rotation_euler=(math.pi/2-.045,0,0); 
if IK: S.render.film_transparent=True; S.render.image_settings.color_mode='RGBA'; S.cycles.samples=64; S.render.resolution_x,S.render.resolution_y=720,960; c.ortho_scale=1.706*480/383*1.0; co.location=(0,-20,.853+.9); MS.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.085,.088,.095,1)
S.render.filepath=out; bpy.ops.render.render(write_still=True)

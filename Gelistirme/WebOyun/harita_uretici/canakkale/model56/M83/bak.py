# hızlı görünüş: bak.py CIKTI d  (Cycles, düşük örnek) açılar
import sys,numpy as np,bpy,math; from mathutils import Matrix,Vector
M='/tmp/claude-0/s/063057783081/scratchpad/v56/M83/'; Z=np.load(M+'ara/koseler.npz'); d=int(sys.argv[2]); GOR=sys.argv[3:]
bpy.ops.wm.read_factory_settings(use_empty=True); sc=bpy.context.scene; sc.render.engine='CYCLES'; sc.cycles.samples=20; sc.cycles.use_denoising=False
try: sc.cycles.use_denoising=True
except Exception: pass
w=bpy.data.worlds.new('w'); sc.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.62,.72,.9,1); w.node_tree.nodes['Background'].inputs[1].default_value=.9
sl=bpy.data.lights.new('g','SUN'); sl.energy=3.6; sl.angle=.02; so=bpy.data.objects.new('g',sl); so.rotation_euler=(.7,.25,.6); sc.collection.objects.link(so)
G=Matrix(((1,0,0,0),(0,0,-1,0),(0,1,0,0),(0,0,0,1))) # oyun(x,y,z)->blender(x,-z,y)
def mat(ad):
    m=bpy.data.materials.new(ad); m.use_nodes=True; t=m.node_tree; b=t.nodes['Principled BSDF']
    def im(e,cs): n=t.nodes.new('ShaderNodeTexImage'); n.image=bpy.data.images.load(M+f'ara/z83_{ad}_{e}.png'); n.image.colorspace_settings.name=cs; return n
    t.links.new(im('d','sRGB').outputs[0],b.inputs['Base Color']); s=t.nodes.new('ShaderNodeSeparateColor'); t.links.new(im('o','Non-Color').outputs[0],s.inputs[0]); t.links.new(s.outputs[1],b.inputs['Roughness']); t.links.new(s.outputs[2],b.inputs['Metallic']); n=t.nodes.new('ShaderNodeNormalMap'); t.links.new(im('n','Non-Color').outputs[0],n.inputs[1]); t.links.new(n.outputs[0],b.inputs['Normal']); return m
MT={a:mat(a) for a in('govde','kule')}; HK=(-.33,1.95,.48); PV=(0,.62,.84)
for dg in('govde','teker','palet','halka','kapak','silah'):
    if f'{dg}_{d}_P' not in Z: continue
    P,N,U=(Z[f'{dg}_{d}_{k}'] for k in 'PNU'); m=bpy.data.meshes.new(dg); m.from_pydata(P.tolist(),[],np.arange(len(P)).reshape(-1,3).tolist()); l=m.uv_layers.new(); U=U.copy(); U[:,1]=1-U[:,1]; l.data.foreach_set('uv',U.astype('f4').ravel()); m.normals_split_custom_set(N.tolist()); m.materials.append(MT['govde' if dg in('govde','teker','palet') else 'kule']); o=bpy.data.objects.new(dg,m); sc.collection.objects.link(o)
    T=Matrix.Identity(4)
    if dg in('halka','kapak','silah'): T=Matrix.Translation(HK)
    if dg=='kapak': T=T@Matrix.Translation((0,.29,-.46))@Matrix.Rotation(-3.0,4,'X')@Matrix.Translation((0,-.29,.46))
    if dg=='silah': T=T@Matrix.Translation(PV)
    o.matrix_world=G@T
m=bpy.data.meshes.new('y'); m.from_pydata([(-40,-40,-.04),(40,-40,-.04),(40,40,-.04),(-40,40,-.04)],[],[(0,1,2,3)]); y=bpy.data.materials.new('y'); y.use_nodes=True; y.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.22,.17,.10,1); m.materials.append(y); sc.collection.objects.link(bpy.data.objects.new('y',m))
A={'on':((5.2,3.0,7.2),(0,1.1,.3),40),'arka':((-5.2,3.2,-7.0),(0,1.1,-.2),40),'yan':((9,1.8,0),(0,1.15,0),38),'omuz':((-.33-.68,3.35,-.95),(-.33-.25,3.0,3),68),'burun':((1.6,1.5,6.2),(0,.8,2),42),'nisan':((-.33,1.95+.62+.03+.1875,.48+.84-.36-.42),(-.33,1.95+.62+.03+.185,30),50),'tavan':((2.6,5.2,-3.2),(0,1.9,.1),42),'ust':((-1.6,3.5,2.9),(-.33,2.4,.9),40),'silah':((-1.5,3.0,1.2),(-.33,2.6,1.2),40)}
sc.render.resolution_x=760; sc.render.resolution_y=520; sc.view_settings.view_transform='Standard'
import cv2; R=[]
for g in GOR:
    e,t,f=A[g]; c=bpy.data.cameras.new(g); c.angle=math.radians(f); c.clip_start=.02; o=bpy.data.objects.new(g,c); sc.collection.objects.link(o); e=G@Vector(e); t=G@Vector(t); o.location=e; o.rotation_euler=(t-e).to_track_quat('-Z','Y').to_euler(); sc.camera=o; sc.render.filepath=M+f'ara/_b_{g}.png'; bpy.ops.render.render(write_still=True); R.append(cv2.imread(sc.render.filepath))
while len(R)%2: R.append(R[-1]*0)
cv2.imwrite(sys.argv[1],np.vstack([np.hstack(R[i:i+2]) for i in range(0,len(R),2)]),[1,88])

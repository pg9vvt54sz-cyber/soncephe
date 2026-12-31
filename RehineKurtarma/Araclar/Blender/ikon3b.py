from yukle import *
from PIL import Image
R=__import__('os').environ.get('REHINE_DEPO','.')+'/RehineKurtarma/Assets/Rehine/Resources/Ikon/'; os.makedirs(R,exist_ok=True)
J=json.load(open(W+'dn/poz.json'))['kisi']
bos(); sc=bpy.context.scene; sc.render.film_transparent=True; m=bpy.data.materials.new('b'); m.use_nodes=True; t=m.node_tree; [t.nodes.remove(n) for n in list(t.nodes)]; e=t.nodes.new('ShaderNodeEmission'); o=t.nodes.new('ShaderNodeOutputMaterial'); g=t.nodes.new('ShaderNodeNewGeometry'); 
# hafif sekil golgesi: kenar koyu, yuz acik
r=t.nodes.new('ShaderNodeVectorMath'); r.operation='DOT_PRODUCT'; r.inputs[1].default_value=(-.35,-.6,.72); t.links.new(g.outputs['Normal'],r.inputs[0]); mr=t.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value=-.6; mr.inputs[3].default_value=.35; t.links.new(r.outputs['Value'],mr.inputs[0]); t.links.new(mr.outputs[0],e.inputs[0]); t.links.new(e.outputs[0],o.inputs[0])
cam=bpy.data.cameras.new('k'); cam.type='ORTHO'; co=bpy.data.objects.new('k',cam); bpy.context.collection.objects.link(co); sc.camera=co; sc.render.engine='CYCLES'; sc.cycles.samples=8; sc.render.resolution_x=sc.render.resolution_y=256; sc.view_settings.view_transform='Standard'; sc.render.image_settings.file_format='PNG'; sc.render.image_settings.color_mode='RGBA'
def cek(ad,obs,yon=(0,0,-1)):
    P=[]; 
    for x in obs: x.data.materials.clear(); x.data.materials.append(m); P+= [UB.T@np.array(v.co[:]) for v in list(x.data.vertices)[::7]]
    P=np.array(P); a,b=P.min(0),P.max(0); c=(a+b)/2; s=max(b-a)*1.06; y=np.array(yon,float); co.location=tuple(UB@(c+y*8)); co.rotation_euler=(Vector(tuple(UB@c))-co.location).to_track_quat('-Z','Y').to_euler(); cam.ortho_scale=s; sc.render.filepath=W+f'ik/{ad}.png'; bpy.ops.render.render(write_still=True); [bpy.data.objects.remove(x) for x in obs]
    im=Image.open(W+f'ik/{ad}.png'); im.resize((192,192),Image.LANCZOS).save(R+ad+'.png')
def k(i,yaw): x=dict(J[i]); x['p']=[0,0,0]; x['yaw']=yaw; return kisi(x,1)
for ad,i,y in(('ayakta',0,90),('egil',4,90),('yat',6,90),('kos',3,90),('zipla',16,90),('sola',8,180),('saga',7,180)): cek(ad,k(i,y))
for ad in('Tufek','Tabanca','Bicak'): cek(ad.lower(),[kati(ad,(0,0,0),(0,0,0,1))],(-1,0,0))
cek('zirhli',[kati('Zirhli',(0,0,0),(0,0,0,1),1)],(-1,.25,.35))

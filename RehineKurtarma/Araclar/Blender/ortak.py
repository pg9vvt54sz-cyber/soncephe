import bpy,math,sys,os
from mathutils import Vector,Matrix,Quaternion,Euler
W=__import__('os').environ.get('REHINE_IS','/tmp/rehine-is')+'/'; M=W+'m/'
def bos(): bpy.ops.wm.read_factory_settings(use_empty=True)
def fbx(f):
    v=set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f,use_anim=False); return [o for o in bpy.data.objects if o not in v]
def isik(g=3.5,dunya=(.55,.62,.72),guc=.9):
    w=bpy.data.worlds.new('w'); bpy.context.scene.world=w; w.use_nodes=True; n=w.node_tree.nodes.get('Background') or w.node_tree.nodes.new('ShaderNodeBackground'); n.inputs[0].default_value=(*dunya,1); n.inputs[1].default_value=guc
    l=bpy.data.lights.new('g','SUN'); l.energy=g; l.angle=.02; o=bpy.data.objects.new('g',l); o.rotation_euler=(math.radians(50),0,math.radians(35)); bpy.context.collection.objects.link(o); return o
def kamera(p,h,lens=50):
    c=bpy.data.cameras.new('k'); c.lens=lens; c.clip_end=2000; o=bpy.data.objects.new('k',c); o.location=p; o.rotation_euler=(Vector(h)-Vector(p)).to_track_quat('-Z','Y').to_euler(); bpy.context.collection.objects.link(o); bpy.context.scene.camera=o; return o
def ciz(yol,w=960,h=540,s=16):
    r=bpy.context.scene; r.render.engine='CYCLES'; r.cycles.device='CPU'; r.cycles.samples=s; r.cycles.use_denoising=True; r.cycles.max_bounces=4; r.render.resolution_x=w; r.render.resolution_y=h; r.render.resolution_percentage=100; r.render.filepath=yol; r.view_settings.view_transform='AgX'; r.render.threads_mode='AUTO'; bpy.ops.render.render(write_still=True)

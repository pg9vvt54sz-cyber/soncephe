import bpy,math,numpy as np
from mathutils import Vector,Matrix
K='/tmp/claude-0/s/063057783081/scratchpad/v42/'; bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=K+'model/grass_medium_02/grass_medium_02.gltf'); G=[o for o in bpy.data.objects if o.type=='MESH']
S=bpy.context.scene; S.render.engine='CYCLES'; S.cycles.samples=24; S.cycles.use_denoising=False; S.cycles.transparent_max_bounces=24; S.render.film_transparent=True; S.view_settings.view_transform='Standard'; S.render.image_settings.color_mode='RGBA'; S.render.resolution_x=512; S.render.resolution_y=256
w=bpy.data.worlds.new('w'); S.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(1,1,1,1); w.node_tree.nodes['Background'].inputs[1].default_value=1.3
cam=bpy.data.objects.new('c',bpy.data.cameras.new('c')); S.collection.objects.link(cam); S.camera=cam; cam.data.type='ORTHO'; cam.data.ortho_scale=1.0; cam.matrix_world=Matrix.Translation((0,-3,.245))@Matrix.Rotation(math.pi/2,4,'X')
rnd=np.random.default_rng(2)
for k in range(2):
    L=[]
    for i in range(15):
        g=G[int(rnd.integers(1,5))]; q=g.copy(); q.location=(rnd.uniform(-.36,.36),rnd.uniform(-.2,.2),0); q.rotation_mode='XYZ'; q.rotation_euler=(g.matrix_world.to_euler().x if False else 0,0,rnd.uniform(0,6.28)); s=rnd.uniform(.85,1.2)*(1 if k==0 else .8); q.scale=(s,s,s*(1.1 if k==0 else .9)); S.collection.objects.link(q); L.append(q)
    for g in G: g.hide_render=True
    for q in L: q.hide_render=False
    S.render.filepath=K+f'agac/cim_{k}.png'; bpy.ops.render.render(write_still=True)
    for q in L: bpy.data.objects.remove(q)

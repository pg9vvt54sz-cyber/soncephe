import bpy,sys,math; from mathutils import Vector
K='/tmp/claude-0/s/063057783081/scratchpad/v56/G/'; bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=K+'ham/Gemi56.glb'); L=int(sys.argv[1])
for o in bpy.data.objects:
    if o.type=='MESH' and not o.name.endswith(f'LOD{L}'): o.hide_render=True
for m in bpy.data.materials:
    if not m.use_nodes: continue
    n=m.node_tree; b=[x for x in n.nodes if x.type=='BSDF_PRINCIPLED'][0]; t=[x for x in n.nodes if x.type=='TEX_IMAGE'][0]; v=n.nodes.new('ShaderNodeVertexColor'); v.layer_name='Color' if 'Color' in bpy.data.meshes[0].color_attributes else bpy.data.meshes[0].color_attributes[0].name; x=n.nodes.new('ShaderNodeMix'); x.data_type='RGBA'; x.blend_type='MULTIPLY'; x.inputs[0].default_value=1; n.links.new(t.outputs[0],x.inputs[6]); n.links.new(v.outputs[0],x.inputs[7]); n.links.new(x.outputs[2],b.inputs['Base Color'])
s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.samples=20; s.cycles.use_denoising=False; s.render.resolution_x,s.render.resolution_y=1300,620; s.render.image_settings.file_format='JPEG'; w=bpy.data.worlds.new('w'); s.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.55,.65,.8,1); w.node_tree.nodes['Background'].inputs[1].default_value=.8
u=bpy.data.objects.new('g',bpy.data.lights.new('g','SUN')); u.data.energy=3.2; u.rotation_euler=(math.radians(50),0,math.radians(40)); s.collection.objects.link(u); bpy.ops.mesh.primitive_plane_add(size=900); d=bpy.data.materials.new('s'); d.use_nodes=True; d.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.03,.10,.15,1); bpy.context.object.data.materials.append(d); s.view_settings.view_transform='Standard'
c=bpy.data.objects.new('c',bpy.data.cameras.new('c')); s.collection.objects.link(c); s.camera=c
for ad,p,h,f in (('a',(95,14,-95),(0,10,0),50),('b',(60,30,95),(0,9,5),50),('c',(40,16,62),(0,9,18),45),('d',(-34,22,-70),(0,9,-20),45)):
    if len(sys.argv)>2 and ad not in sys.argv[2]: continue
    y=lambda q: Vector((q[0],-q[2],q[1])); c.location=y(p); c.rotation_euler=(y(h)-y(p)).to_track_quat('-Z','Y').to_euler(); c.data.lens=f*.6; c.data.clip_end=2000; s.render.filepath=f'{K}ara/r{L}{ad}.jpg'; bpy.ops.render.render(write_still=True)

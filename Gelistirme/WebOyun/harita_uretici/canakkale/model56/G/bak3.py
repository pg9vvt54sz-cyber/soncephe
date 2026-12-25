import bpy,math; from mathutils import Vector
K='/tmp/claude-0/s/063057783081/scratchpad/v56/G/'; bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.gltf(filepath=K+'ham/Gemi56.glb')
for o in bpy.data.objects:
    if o.type=='MESH' and not o.name.split('_')[0] in('batik','filika','samandira'): o.hide_render=True
    if o.name.startswith('filika'): o.location=(9,0,-.4); o.rotation_mode='XYZ'; o.rotation_euler=(.1,.35,.5)
    if o.name.startswith('samandira'): o.location=(-8,4,0)
    if o.name.startswith('batik'): o.rotation_mode='XYZ'; o.rotation_euler=(.12,.3,.6)
for m in bpy.data.materials:
    if not m.use_nodes: continue
    n=m.node_tree; b=[x for x in n.nodes if x.type=='BSDF_PRINCIPLED'][0]; t=[x for x in n.nodes if x.type=='TEX_IMAGE'][0]; v=n.nodes.new('ShaderNodeVertexColor'); v.layer_name=bpy.data.meshes[0].color_attributes[0].name; x=n.nodes.new('ShaderNodeMix'); x.data_type='RGBA'; x.blend_type='MULTIPLY'; x.inputs[0].default_value=1; n.links.new(t.outputs[0],x.inputs[6]); n.links.new(v.outputs[0],x.inputs[7]); n.links.new(x.outputs[2],b.inputs['Base Color'])
s=bpy.context.scene; s.render.engine='CYCLES'; s.cycles.samples=10; s.cycles.use_denoising=False; s.render.resolution_x,s.render.resolution_y=1000,520; s.render.image_settings.file_format='JPEG'; w=bpy.data.worlds.new('w'); s.world=w; w.use_nodes=True; w.node_tree.nodes['Background'].inputs[0].default_value=(.6,.7,.8,1)
u=bpy.data.objects.new('g',bpy.data.lights.new('g','SUN')); u.data.energy=3; u.rotation_euler=(.8,0,.6); s.collection.objects.link(u); bpy.ops.mesh.primitive_plane_add(size=400); d=bpy.data.materials.new('s'); d.use_nodes=True; d.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value=(.03,.10,.15,1); bpy.context.object.data.materials.append(d); s.view_settings.view_transform='Standard'
c=bpy.data.objects.new('c',bpy.data.cameras.new('c')); s.collection.objects.link(c); s.camera=c; c.location=(14,-26,9); c.rotation_euler=(Vector((0,0,2))-c.location).to_track_quat('-Z','Y').to_euler(); c.data.lens=36; s.render.filepath=K+'ara/ek.jpg'; bpy.ops.render.render(write_still=True)

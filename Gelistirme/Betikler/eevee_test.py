import bpy, time
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.mesh.primitive_monkey_add(); bpy.ops.mesh.primitive_plane_add(size=10, location=(0,0,-1))
sc=bpy.context.scene
print([e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items])
sun=bpy.data.lights.new('s','SUN'); o=bpy.data.objects.new('s',sun); sc.collection.objects.link(o); o.rotation_euler=(0.8,0.2,0.5)
cd=bpy.data.cameras.new('c'); c=bpy.data.objects.new('c',cd); sc.collection.objects.link(c); c.location=(0,-6,2); c.rotation_euler=(1.3,0,0); sc.camera=c
sc.world=bpy.data.worlds.new('w')
for eng in ['BLENDER_EEVEE','CYCLES']:
    sc.render.engine=eng; sc.render.resolution_x=320; sc.render.resolution_y=200
    if eng=='CYCLES': sc.cycles.samples=16; sc.cycles.device='CPU'
    sc.render.filepath=f'/tmp/claude-0/s/063057783081/scratchpad/t_{eng}.png'; t=time.time()
    try:
        bpy.ops.render.render(write_still=True); print(eng,'ok',time.time()-t)
    except Exception as e: print(eng,'fail',e)

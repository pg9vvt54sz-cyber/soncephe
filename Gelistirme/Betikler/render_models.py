import bpy, sys, os, math, glob
from mathutils import Vector
files = sys.argv[sys.argv.index('--') + 1:]
outdir = '/tmp/claude-0/s/063057783081/scratchpad/renders'
def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
for f in files:
    reset()
    sc = bpy.context.scene
    bpy.ops.import_scene.gltf(filepath=f)
    meshes = [o for o in sc.objects if o.type == "MESH" and o.visible_get() and not o.name.lower().startswith("icosphere") and len(o.data.vertices) > 100]
    dg = bpy.context.evaluated_depsgraph_get()
    mn = Vector((1e9,)*3); mx = Vector((-1e9,)*3)
    for o in meshes:
        ev = o.evaluated_get(dg); me = ev.to_mesh()
        for v in list(me.vertices)[::7]:
            w = ev.matrix_world @ v.co
            mn = Vector(map(min, mn, w)); mx = Vector(map(max, mx, w))
        ev.to_mesh_clear()
    ctr = (mn + mx) / 2; size = (mx - mn).length
    for view, ang in (('a', 35), ('b', 215)):
        cam_data = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cam_data); sc.collection.objects.link(cam)
        cam_data.lens = 50
        d = size * 1.55
        a = math.radians(ang)
        cam.location = ctr + Vector((math.sin(a) * d, -math.cos(a) * d, size * 0.45))
        dirv = ctr - cam.location
        cam.rotation_euler = dirv.to_track_quat('-Z', 'Y').to_euler()
        sc.camera = cam
        if 'sun' not in bpy.data.objects:
            sun = bpy.data.lights.new('sun', 'SUN'); sun.energy = 3.5
            so = bpy.data.objects.new('sun', sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
            w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
            w.node_tree.nodes['Background'].inputs[1].default_value = 0.9
            w.node_tree.nodes['Background'].inputs[0].default_value = (0.75, 0.78, 0.82, 1)
        sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.samples = 24; sc.cycles.use_denoising = False
        sc.render.resolution_x = 480; sc.render.resolution_y = 480
        name = os.path.splitext(os.path.basename(f))[0]
        sc.render.filepath = os.path.join(outdir, f'{name}_{view}.png')
        bpy.ops.render.render(write_still=True)
    print('RENDERED', f, 'size', tuple(round(v, 3) for v in (mx - mn)))

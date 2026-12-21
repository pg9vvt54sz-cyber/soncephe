import bpy, sys, os, math
from mathutils import Vector
f = sys.argv[sys.argv.index('--') + 1]
tag = sys.argv[sys.argv.index('--') + 2]
outdir = '/tmp/claude-0/s/063057783081/scratchpad/anim'
os.makedirs(outdir, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
bpy.ops.import_scene.gltf(filepath=f)
arm = [o for o in sc.objects if o.type == 'ARMATURE'][0]
acts = list(bpy.data.actions)
print('ACTIONS', [(a.name, tuple(a.frame_range)) for a in acts])
sun = bpy.data.lights.new('sun', 'SUN'); sun.energy = 3.5
so = bpy.data.objects.new('sun', sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
w.node_tree.nodes['Background'].inputs[0].default_value = (0.75, 0.78, 0.82, 1)
cam_data = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cam_data); sc.collection.objects.link(cam); sc.camera = cam
cam_data.type = 'ORTHO'; cam_data.ortho_scale = 1.3
cam.location = Vector((0.9, -2.2, 0.55)); cam.rotation_euler = (Vector((0, 0, 0.45)) - cam.location).to_track_quat('-Z', 'Y').to_euler()
sc.render.engine = 'CYCLES'; sc.cycles.samples = 8; sc.cycles.use_denoising = False
sc.render.resolution_x = 220; sc.render.resolution_y = 260
# rest pose
arm.data.pose_position = 'REST'
sc.render.filepath = f'{outdir}/{tag}_REST.png'; bpy.ops.render.render(write_still=True)
arm.data.pose_position = 'POSE'
for a in acts:
    if arm.animation_data is None: arm.animation_data_create()
    arm.animation_data.action = a
    try:
        slot = a.slots[0] if hasattr(a, 'slots') and len(a.slots) else None
        if slot: arm.animation_data.action_slot = slot
    except Exception as e: print('slot', e)
    s, e = a.frame_range
    for k in range(4):
        fr = int(s + (e - s) * k / 4)
        sc.frame_set(fr)
        sc.render.filepath = f'{outdir}/{tag}_{a.name.replace(":", "_")}_{k}.png'
        bpy.ops.render.render(write_still=True)

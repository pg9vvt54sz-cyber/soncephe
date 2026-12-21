import bpy, sys, math
from mathutils import Vector
f, act, tag, n = sys.argv[sys.argv.index('--') + 1:]
n = int(n)
bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
bpy.ops.import_scene.gltf(filepath=f)
arm = [o for o in sc.objects if o.type == 'ARMATURE'][0]
a = bpy.data.actions[act]
arm.animation_data.action = a
try: arm.animation_data.action_slot = a.slots[0]
except Exception: pass
sun = bpy.data.lights.new('sun', 'SUN'); sun.energy = 3.5
so = bpy.data.objects.new('sun', sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
w.node_tree.nodes['Background'].inputs[0].default_value = (0.75, 0.78, 0.82, 1)
cam_data = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cam_data); sc.collection.objects.link(cam); sc.camera = cam
cam_data.type = 'ORTHO'; cam_data.ortho_scale = 1.4
sc.render.engine = 'CYCLES'; sc.cycles.samples = 8; sc.cycles.use_denoising = False
sc.render.resolution_x = 200; sc.render.resolution_y = 240
s, e = a.frame_range
hips = arm.pose.bones.get('Hips') or arm.pose.bones[0]
for k in range(n):
    fr = int(s + (e - s) * k / max(1, n - 1))
    sc.frame_set(fr)
    hp = arm.matrix_world @ hips.head
    print('frame', fr, 'hips', tuple(round(x, 3) for x in hp))
    cam.location = Vector((hp.x + 1.0, hp.y - 2.2, 0.55)); cam.rotation_euler = (Vector((hp.x, hp.y, 0.45)) - cam.location).to_track_quat('-Z', 'Y').to_euler()
    sc.render.filepath = f'/tmp/claude-0/s/063057783081/scratchpad/anim/{tag}_{k:02d}.png'
    bpy.ops.render.render(write_still=True)

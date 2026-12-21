import bpy, sys, os, math
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector
import anim_author as AA
import anim_clips as CL
args = sys.argv[sys.argv.index('--') + 1:]
glb = args[0]; out_blend = args[1]; only = args[2].split(',') if len(args) > 2 and args[2] != 'all' else None
render = '--render' in args
rig = AA.Rig(glb)
rig.setup_ik()
ctx = {'AIM': rig.capture('fire', 0), 'UPPER': CL.upper_names(rig)}
made = []
for name, n, fn, loop in CL.CLIPS:
    if only and name not in only:
        continue
    rig.author(name, n, (lambda r, t, f, fn=fn: fn(r, ctx, t, f)), loop=loop)
    made.append((name, n, loop))
# clean helper objects
for o in list(bpy.data.objects):
    if o.name.startswith(('IK_', 'POLE_')) or o.name.lower().startswith('icosphere'):
        bpy.data.objects.remove(o)
for b in rig.pb:
    for c in list(b.constraints):
        b.constraints.remove(c)
bpy.ops.wm.save_as_mainfile(filepath=out_blend)
print('SAVED', out_blend, [m[0] for m in made])
if render:
    sc = bpy.context.scene
    od = '/tmp/claude-0/s/063057783081/scratchpad/anim_v'
    os.makedirs(od, exist_ok=True)
    bpy.ops.mesh.primitive_plane_add(size=6, location=(0, 0, 0))
    pl = bpy.context.active_object
    m = bpy.data.materials.new('ground'); m.use_nodes = True
    bsdf = m.node_tree.nodes.get('Principled BSDF')
    chk = m.node_tree.nodes.new('ShaderNodeTexChecker'); chk.inputs['Scale'].default_value = 30
    chk.inputs['Color1'].default_value = (0.35, 0.35, 0.35, 1); chk.inputs['Color2'].default_value = (0.55, 0.55, 0.55, 1)
    m.node_tree.links.new(chk.outputs['Color'], bsdf.inputs['Base Color'])
    pl.data.materials.append(m)
    sun = bpy.data.lights.new('sun', 'SUN'); sun.energy = 3.5
    so = bpy.data.objects.new('sun', sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
    w.node_tree.nodes['Background'].inputs[0].default_value = (0.75, 0.78, 0.82, 1)
    cam_data = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cam_data); sc.collection.objects.link(cam); sc.camera = cam
    cam_data.type = 'ORTHO'; cam_data.ortho_scale = 1.25
    sc.render.engine = 'CYCLES'; sc.cycles.samples = 6; sc.cycles.use_denoising = False
    sc.render.resolution_x = 180; sc.render.resolution_y = 210
    arm = rig.arm
    for name, n, loop in made:
        a = bpy.data.actions[name]
        arm.animation_data.action = a
        try: arm.animation_data.action_slot = a.slots[0]
        except Exception: pass
        for k in range(5):
            fr = int(round((n - (0 if not loop else 1)) * k / 4)) if k < 4 else n - 1
            sc.frame_set(fr)
            hp = arm.matrix_world @ arm.pose.bones['Hips'].head
            side = 'side' if name.startswith(('Walk_F', 'Crouch_Walk_F', 'Prone', 'Death', 'Jump', 'Freefall', 'Vehicle', 'Reload', 'Grenade_T', 'Knife_A')) else 'front'
            if side == 'side':
                cam.location = Vector((hp.x - 2.4, hp.y - 0.35, 0.45)); tgt = Vector((hp.x, hp.y, 0.42))
            else:
                cam.location = Vector((hp.x + 0.9, hp.y - 2.2, 0.55)); tgt = Vector((hp.x, hp.y, 0.45))
            cam.rotation_euler = (tgt - cam.location).to_track_quat('-Z', 'Y').to_euler()
            sc.render.filepath = f'{od}/{name}_{k}.png'
            bpy.ops.render.render(write_still=True)

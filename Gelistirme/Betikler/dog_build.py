# SON CEPHE - dog (K9) animation authoring. Dog faces -Y, up +Z, left +X.
import bpy, sys, os, math, glob
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mathutils import Vector, Quaternion
import anim_author as AA
from anim_author import X, Y, Z, S, C, PI, keys, smooth

args = sys.argv[sys.argv.index('--') + 1:]
src = [x for x in glob.glob('raw/Assitler1/*.glb') if 'Araba' not in x][0]
out_blend = args[0]
render = '--render' in args

R = 'tripo::'
FL = [R + '0_Left_Limb_%d' % i for i in range(5)]
FR = [R + '0_Right_Limb_%d' % i for i in range(5)]
HL = [R + '1_Left_Limb_%d' % i for i in range(4)]
HR = [R + '1_Right_Limb_%d' % i for i in range(5)]
TAIL = ['bone_34', 'bone_35', R + 'Tail_0', R + 'Tail_1', R + 'Tail_2', R + 'Tail_3', 'bone_40']
HEAD = R + 'Head_0'; NECK2 = 'bone_19'; SKULL = 'bone_20'; JAW = 'bone_21'; EARS = 'bone_22'; EAR_L = 'bone_23'; EAR_R = 'bone_24'


class DogRig(AA.Rig):
    CHAINS = {'FL': (FL[1], (0, 1, 0)), 'FR': (FR[1], (0, 1, 0)),
              'HL': (HL[1], (0, -1, 0)), 'HR': (HR[1], (0, -1, 0))}

    def ik(self, key, target, pole=None, weight=1.0):
        t, p, c, pole_dir, bname = self.targets[key]
        t.location = Vector(target)
        root = self.pb[bname].parent.head
        p.location = Vector(pole) if pole is not None else (root + Vector(target)) / 2 + pole_dir * 0.4
        c.influence = weight
        self.ik_used = getattr(self, 'ik_used', set()) | {key}


rig = DogRig(src)
rig.setup_ik()
walk = rig.original_actions[0]
WALK_N = 62


def wag(rig, t, amp=18.0, speed=4.0, lift=10.0):
    for i, b in enumerate(TAIL[2:]):
        rig.rot(b, Z, amp * (0.5 + 0.2 * i) * S(2 * PI * speed * t - i * 0.6))
    rig.rot(TAIL[1], X, -lift)


def breathe(rig, t, amt=1.2):
    rig.rot(R + 'Spine_2', X, amt * S(2 * PI * t))


def clip_idle(rig, t, f):
    breathe(rig, t * 2)
    rig.rot(HEAD, Z, 6 * S(2 * PI * t))
    rig.rot(SKULL, X, 3 * S(2 * PI * t * 2))
    rig.rot(EAR_L, Y, 4 * S(2 * PI * t * 3)); rig.rot(EAR_R, Y, -4 * S(2 * PI * t * 3 + 1))
    wag(rig, t, amp=14, speed=3, lift=6)


def clip_lookaround(rig, t, f):
    breathe(rig, t * 3)
    yaw = keys(t, [(0, 0), (0.2, 0), (0.35, 40), (0.5, 38), (0.68, -40), (0.82, -36), (1, 0)])
    rig.rot(R + 'Spine_4', Z, yaw * 0.3)
    rig.rot(HEAD, Z, yaw * 0.7)
    rig.rot(SKULL, X, keys(t, [(0, 0), (0.35, -8), (0.68, -6), (1, 0)]))
    rig.rot(EAR_L, X, -10 * keys(t, [(0, 0), (0.3, 1), (0.9, 1), (1, 0)]))
    rig.rot(EAR_R, X, -10 * keys(t, [(0, 0), (0.3, 1), (0.9, 1), (1, 0)]))
    wag(rig, t, amp=8, speed=2, lift=4)


def clip_bark(rig, t, f):
    k = max(0.0, S(2 * PI * t * 2)) ** 2   # two barks per cycle
    breathe(rig, t * 2, 2.0)
    rig.rot(R + 'Spine_3', X, -3 * k)
    rig.rot(HEAD, X, -10 * k)
    rig.rot(JAW, X, 22 * k)
    rig.rot(EAR_L, X, -12 * k); rig.rot(EAR_R, X, -12 * k)
    wag(rig, t, amp=10, speed=4, lift=12)


def clip_sit(rig, t, f):
    breathe(rig, t * 2, 1.0)
    pivot = rig.head(FL[0])
    rig.rot(R + 'Root', X, -34, pivot=Vector((0, pivot.y, pivot.z)))
    # front legs vertical, paws on ground slightly forward
    for key, leg, sgn in (('FL', FL, 1), ('FR', FR, -1)):
        sh = rig.head(leg[0])
        rig.ik(key, (0.07 * sgn, sh.y - 0.04, 0.045), pole=sh + Vector((0, 0.4, -0.2)))
    for key, leg, sgn in (('HL', HL, 1), ('HR', HR, -1)):
        hip = rig.head(leg[0])
        rig.ik(key, (0.085 * sgn, hip.y + 0.04, 0.035), pole=hip + Vector((0.05 * sgn, -0.5, 0.25)))
    rig.rot(HEAD, X, -12)
    rig.rot(HEAD, Z, 5 * S(2 * PI * t))
    rig.bake_ik()
    for leg in (FL, FR):
        b = rig.pb[leg[2]]
        rest = rig.rest[leg[2]].to_3x3().to_4x4(); rest.translation = b.head.copy(); b.matrix = rest; rig.update()
    for leg in (HL, HR):
        b = rig.pb[leg[2]]
        rest = rig.rest[leg[2]].to_3x3()
        M = (Quaternion(X, math.radians(-82)).to_matrix() @ rest).to_4x4(); M.translation = b.head.copy(); b.matrix = M; rig.update()
        p3 = rig.pb[leg[3]]; r3 = rig.rest[leg[3]].to_3x3(); M3 = (Quaternion(X, math.radians(-10)).to_matrix() @ r3).to_4x4(); M3.translation = p3.head.copy(); p3.matrix = M3; rig.update()
    wag(rig, t, amp=10, speed=2, lift=-30)


def clip_run(rig, t, f):
    # gallop-ish: replay walk at double rate with amplified bone rotations
    ft = (t * 2 % 1.0) * (WALK_N - 1) + 1
    pose = rig._walk_cache[int(ft) % len(rig._walk_cache)]
    for b in rig.pb:
        if b.name in pose:
            loc, q = pose[b.name]
            b.location = loc * 1.4
            ax, ang = q.to_axis_angle()
            b.rotation_quaternion = Quaternion(ax, ang * 1.4) if ang > 1e-5 else q
    rig.update()
    rig.rot(R + 'Spine_2', X, 5 * S(2 * PI * t * 2))
    rig.move(R + 'Root', (0, -0.9 * t, 0.012 * abs(S(2 * PI * t * 2))))
    wag(rig, t, amp=6, speed=2, lift=-5)


rig._walk_cache = []
for fr in range(1, 63):
    rig._walk_cache.append(rig.capture(walk, fr))

CLIPS = [('Dog_Idle', 90, clip_idle, True), ('Dog_LookAround', 150, clip_lookaround, True),
         ('Dog_Bark', 30, clip_bark, True), ('Dog_Sit', 60, clip_sit, True), ('Dog_Run', 31, clip_run, True)]
for name, n, fn, loop in CLIPS:
    rig.author(name, n, fn, loop=loop)
for o in list(bpy.data.objects):
    if o.name.startswith(('IK_', 'POLE_')) or o.name.lower().startswith('icosphere'):
        bpy.data.objects.remove(o)
for b in rig.pb:
    for c in list(b.constraints):
        b.constraints.remove(c)
bpy.ops.wm.save_as_mainfile(filepath=out_blend)
print('SAVED dog', [c[0] for c in CLIPS])

if render:
    sc = bpy.context.scene
    od = '/tmp/claude-0/s/063057783081/scratchpad/anim_v'
    os.makedirs(od, exist_ok=True)
    bpy.ops.mesh.primitive_plane_add(size=6, location=(0, 0, 0))
    sun = bpy.data.lights.new('sun', 'SUN'); sun.energy = 3.5
    so = bpy.data.objects.new('sun', sun); sc.collection.objects.link(so); so.rotation_euler = (math.radians(50), 0, math.radians(30))
    w = bpy.data.worlds.new('w'); sc.world = w; w.use_nodes = True
    w.node_tree.nodes['Background'].inputs[0].default_value = (0.75, 0.78, 0.82, 1)
    cam_data = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cam_data); sc.collection.objects.link(cam); sc.camera = cam
    cam_data.type = 'ORTHO'; cam_data.ortho_scale = 1.1
    sc.render.engine = 'CYCLES'; sc.cycles.samples = 6; sc.cycles.use_denoising = False
    sc.render.resolution_x = 180; sc.render.resolution_y = 210
    arm = rig.arm
    names = [c[0] for c in CLIPS] + [walk]
    for name in names:
        a = bpy.data.actions[name]
        arm.animation_data.action = a
        try: arm.animation_data.action_slot = a.slots[0]
        except Exception: pass
        s0, e0 = a.frame_range
        for k in range(5):
            sc.frame_set(int(s0 + (e0 - s0) * k / 4))
            hp = arm.matrix_world @ arm.pose.bones[R + 'Root'].head
            cam.location = Vector((hp.x - 2.0, hp.y - 0.6, 0.45)); tgt = Vector((hp.x, hp.y, 0.3))
            cam.rotation_euler = (tgt - cam.location).to_track_quat('-Z', 'Y').to_euler()
            sc.render.filepath = f'{od}/{name.replace(":", "_")}_{k}.png'
            bpy.ops.render.render(write_still=True)

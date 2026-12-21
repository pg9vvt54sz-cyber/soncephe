# SON CEPHE - Humanoid animation authoring on the Tripo rig (Blender / bpy)
# Character space (Blender, after glTF import): UP=+Z, FORWARD=-Y, LEFT=+X
# Rotations are applied in armature/world space around a pivot (bone head), parent first.
import bpy, math, sys, os
from mathutils import Vector, Matrix, Quaternion

X = Vector((1, 0, 0)); Y = Vector((0, 1, 0)); Z = Vector((0, 0, 1))
FPS = 30
S = math.sin; C = math.cos; PI = math.pi


def smooth(x):
    x = max(0.0, min(1.0, x))
    return x * x * (3 - 2 * x)


def lerp(a, b, t):
    return a + (b - a) * t


def keys(t, pts):
    """piecewise smooth interpolation over [(t0,v0),(t1,v1),...]; v may be float or tuple"""
    if t <= pts[0][0]:
        return pts[0][1]
    for (t0, v0), (t1, v1) in zip(pts, pts[1:]):
        if t <= t1:
            u = smooth((t - t0) / max(1e-6, t1 - t0))
            if isinstance(v0, (tuple, list)):
                return tuple(lerp(a, b, u) for a, b in zip(v0, v1))
            return lerp(v0, v1, u)
    return pts[-1][1]


class Rig:
    def __init__(self, glb):
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.context.scene.render.fps = FPS
        bpy.ops.import_scene.gltf(filepath=glb)
        self.arm = [o for o in bpy.context.scene.objects if o.type == 'ARMATURE'][0]
        self.pb = self.arm.pose.bones
        for b in self.pb:
            b.rotation_mode = 'QUATERNION'
        self.original_actions = [a.name for a in bpy.data.actions]
        if self.arm.animation_data is None:
            self.arm.animation_data_create()
        self.arm.animation_data.action = None
        self.rest_basis()
        self.update()
        # rest measurements
        self.rest = {b.name: b.matrix.copy() for b in self.pb}
        self.ik_ready = False
        self.order = sorted(self.pb, key=lambda b: len(b.parent_recursive))

    def update(self):
        bpy.context.view_layer.update()

    def rest_basis(self):
        for b in self.pb:
            b.location = (0, 0, 0)
            b.rotation_quaternion = (1, 0, 0, 0)
            b.scale = (1, 1, 1)

    # ---- capture a pose from an existing action frame
    def capture(self, action, frame):
        a = bpy.data.actions[action]
        self.arm.animation_data.action = a
        try:
            self.arm.animation_data.action_slot = a.slots[0]
        except Exception:
            pass
        bpy.context.scene.frame_set(int(frame))
        self.update()
        pose = {b.name: (b.location.copy(), b.rotation_quaternion.copy()) for b in self.pb}
        self.arm.animation_data.action = None
        self.rest_basis(); self.update()
        return pose

    def apply_basis(self, pose, names=None):
        for b in self.pb:
            if names is not None and b.name not in names:
                continue
            if b.name in pose:
                b.location = pose[b.name][0]
                b.rotation_quaternion = pose[b.name][1]
        self.update()

    # ---- world-space operations
    def rot(self, name, axis, deg, pivot=None):
        if abs(deg) < 1e-6:
            return
        b = self.pb[name]
        M = b.matrix.copy()
        h = (b.head.copy() if pivot is None else Vector(pivot))
        R = Matrix.Rotation(math.radians(deg), 4, axis)
        b.matrix = Matrix.Translation(h) @ R @ Matrix.Translation(-h) @ M
        self.update()

    def move(self, name, v):
        b = self.pb[name]
        M = b.matrix.copy()
        M.translation = M.translation + Vector(v)
        b.matrix = M
        self.update()

    def head(self, name):
        return self.pb[name].head.copy()

    def tail(self, name):
        return self.pb[name].tail.copy()

    # ---- two-bone IK solved with Blender constraints (visual result read back)
    CHAINS = {'LF': ('Left_LowerLeg', (0, -1, 0)), 'RF': ('Right_LowerLeg', (0, -1, 0)),
              'LH': ('Left_LowerArm', (0.3, 1, -0.6)), 'RH': ('Right_LowerArm', (-0.3, 1, -0.6))}

    def setup_ik(self):
        if self.ik_ready:
            return
        sc = bpy.context.scene
        self.targets = {}
        for key, (bone, pole_dir) in self.CHAINS.items():
            t = bpy.data.objects.new('IK_' + key, None); sc.collection.objects.link(t)
            p = bpy.data.objects.new('POLE_' + key, None); sc.collection.objects.link(p)
            c = self.pb[bone].constraints.new('IK')
            c.target = t; c.pole_target = p; c.chain_count = 2; c.influence = 0.0; c.use_tail = True
            self.targets[key] = (t, p, c, Vector(pole_dir).normalized(), bone)
        self.update()
        for key, (t, p, c, pole_dir, bname) in self.targets.items():
            bone = self.pb[bname]; upper = bone.parent
            root = upper.head.copy(); tip = bone.tail.copy()
            best = None
            for ang in range(-180, 180, 10):
                c.pole_angle = math.radians(ang)
                tgt = root + (tip - root) * 0.75
                t.location = tgt
                mid0 = (root + tgt) / 2
                p.location = mid0 + pole_dir * 0.5
                c.influence = 1.0
                self.update()
                d = (bone.head - mid0).normalized().dot(pole_dir)
                err = (bone.tail - tgt).length
                score = d - err * 20
                if best is None or score > best[0]:
                    best = (score, ang, round(err, 4))
                c.influence = 0.0
                self.update()
            c.pole_angle = math.radians(best[1])
            print('POLE', key, best)
        self.rest_basis(); self.update()
        self.ik_ready = True
        self.ik_err = 0.0

    def ik(self, key, target, pole=None, weight=1.0):
        t, p, c, pole_dir, bname = self.targets[key]
        t.location = Vector(target)
        root = self.pb[bname].parent.head
        p.location = Vector(pole) if pole is not None else (root + Vector(target)) / 2 + pole_dir * 0.5
        c.influence = weight
        self.ik_used = getattr(self, 'ik_used', set()) | {key}

    def ik_off(self):
        if not self.ik_ready:
            return
        for t, p, c, _, _b in self.targets.values():
            c.influence = 0.0

    def bake_ik(self):
        """turn current constraint result into plain FK basis (parents first)"""
        self.update()
        if self.ik_ready:
            for key in getattr(self, 'ik_used', set()):
                t, p, c, _, bname = self.targets[key]
                if c.influence > 0.99:
                    self.ik_err = max(self.ik_err, (self.pb[bname].tail - t.location).length)
        self.ik_used = set()
        mats = {b.name: b.matrix.copy() for b in self.pb}
        self.ik_off(); self.update()
        depth = -1
        for b in self.order:
            d = len(b.parent_recursive)
            if d != depth:
                self.update(); depth = d
            b.matrix = mats[b.name]
        self.update()

    def foot_flat(self, side, pitch=0.0, yaw=0.0):
        """orient foot: rest orientation + pitch (toe down +) around X, yaw around Z"""
        name = side + '_Foot'
        b = self.pb[name]
        rest = self.rest[name].to_3x3().to_4x4()
        R = Matrix.Rotation(math.radians(yaw), 4, Z) @ Matrix.Rotation(math.radians(pitch), 4, X)
        M = R @ rest
        M.translation = b.head.copy()
        b.matrix = M
        self.update()

    # ---- keying
    def new_action(self, name):
        if name in bpy.data.actions:
            bpy.data.actions.remove(bpy.data.actions[name])
        a = bpy.data.actions.new(name)
        a.use_fake_user = True
        self.arm.animation_data.action = a
        return a

    def key_all(self, frame):
        for b in self.pb:
            b.keyframe_insert('rotation_quaternion', frame=frame, group=b.name)
            b.keyframe_insert('location', frame=frame, group=b.name)

    def author(self, name, nframes, fn, loop=True):
        """fn(rig, t, f) must build the full pose for normalized time t"""
        a = self.new_action(name)
        last = nframes if loop else nframes - 1
        for f in range(0, last + 1):
            t = f / nframes if loop else f / max(1, nframes - 1)
            self.arm.animation_data.action = None
            self.rest_basis(); self.ik_off(); self.update()
            fn(self, t, f)
            self.bake_ik()
            self.arm.animation_data.action = a
            try:
                if a.slots and self.arm.animation_data.action_slot is None:
                    self.arm.animation_data.action_slot = a.slots[0]
            except Exception:
                pass
            self.key_all(f)
        self.arm.animation_data.action = None
        self.rest_basis(); self.update()
        a['sc_loop'] = 1 if loop else 0
        print('AUTHORED', name, nframes, 'frames', 'max IK err', round(self.ik_err, 4))
        self.ik_err = 0.0
        return a

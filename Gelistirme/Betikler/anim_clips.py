# SON CEPHE - authored humanoid clips (built on Erkek's Tripo rig)
import math
from mathutils import Vector
from anim_author import X, Y, Z, S, C, PI, smooth, lerp, keys

ANKLE_Z = 0.073          # rest ankle height above ground
FWD = Vector((0, -1, 0))
LEFT = Vector((1, 0, 0))

UPPER = None  # filled by build(): names of spine/arm/head/finger bones


def upper_names(rig):
    legs = ('Hips', 'Left_UpperLeg', 'Left_LowerLeg', 'Left_Foot', 'Left_Toes', 'Left_ToesEnd',
            'Right_UpperLeg', 'Right_LowerLeg', 'Right_Foot', 'Right_Toes', 'Right_ToesEnd', 'neutral_bone')
    return [b.name for b in rig.pb if b.name not in legs]


# ---------------------------------------------------------------- arm presets
def arms_relaxed(rig, swing=0.0, elbow=14):
    rig.rot('Left_UpperArm', Y, 74)
    rig.rot('Right_UpperArm', Y, -74)
    rig.rot('Left_UpperArm', X, swing, pivot=rig.head('Left_UpperArm'))
    rig.rot('Right_UpperArm', X, -swing, pivot=rig.head('Right_UpperArm'))
    rig.rot('Left_LowerArm', Z, -elbow - max(0, -swing) * 0.6)
    rig.rot('Right_LowerArm', Z, elbow + max(0, swing) * 0.6)


def rifle_hold(rig, ctx, lower=20):
    """upper body from the original 'fire' capture, rifle lowered to low-ready"""
    rig.apply_basis(ctx['AIM'], ctx['UPPER'])
    rig.rot('Left_UpperArm', X, lower)
    rig.rot('Right_UpperArm', X, lower)


# ---------------------------------------------------------------- locomotion core
def gait(rig, t, dirv, stride, hip_h, bob=0.008, foot_w=0.085, lift=0.05, stance=0.6,
         yaw=4.0, lean=0.0, heel=0.03, toe_pitch=22.0, stagger=0.0):
    dirv = Vector(dirv).normalized()
    side = Vector((-dirv.y, dirv.x, 0)) if abs(dirv.x) < 0.5 else Vector((0, 0, 0))
    hip = dirv * stride * t
    z = hip_h - bob * C(4 * PI * (t - 0.05))
    rest_hip = rig.rest['Hips'].translation
    rig.move('Hips', (hip.x, hip.y, z - rest_hip.z))
    rig.rot('Hips', Z, yaw * S(2 * PI * t))
    rig.rot('Spine', Z, -yaw * 0.8 * S(2 * PI * t))
    if lean:
        rig.rot('Spine', X, lean)
    res = {}
    for key, sgn, off in (('LF', 1, 0.0), ('RF', -1, 0.5)):
        p = (t + off) % 1.0
        strike = t - p
        land = dirv * stride * strike + dirv * (stance * stride / 2)
        pos = Vector(land)
        zlift = 0.0
        pitch = 0.0
        if p < stance:
            if p < 0.08:
                pitch = lerp(-12, 0, p / 0.08)
            hs = stance - 0.16
            if p > hs:
                u = smooth((p - hs) / 0.16)
                zlift = heel * u
                pitch = toe_pitch * u
        else:
            s = (p - stance) / (1 - stance)
            pos = land + dirv * stride * smooth(s)
            zlift = heel * (1 - smooth(s * 2)) + lift * S(PI * s)
            pitch = lerp(toe_pitch, -12, smooth(s))
        lat = LEFT * (foot_w * sgn)
        if abs(dirv.x) > 0.5:  # strafing: keep feet apart on X, small stagger on Y
            lat = LEFT * (foot_w * sgn)
        tgt = Vector((pos.x + lat.x, pos.y + stagger * sgn, ANKLE_Z + zlift))
        knee_fwd = rig.head('Hips') + FWD * 0.6 + LEFT * (0.08 * sgn) + Vector((0, 0, -0.2))
        rig.ik(key, tgt, pole=knee_fwd)
        res[key] = pitch
    return res


def finish_feet(rig, pitches):
    rig.bake_ik()
    rig.foot_flat('Left', pitches.get('LF', 0))
    rig.foot_flat('Right', pitches.get('RF', 0))


# ---------------------------------------------------------------- clips
def clip_idle(rig, ctx, t, f):
    br = S(2 * PI * t)
    arms_relaxed(rig, swing=1.5 * br, elbow=14)
    rig.move('Hips', (0.004 * S(2 * PI * t), 0, -0.012 + 0.0015 * br))
    rig.rot('Hips', Z, 1.5 * S(2 * PI * t))
    rig.rot('Chest', X, -1.2 * br)
    rig.rot('UpperChest', X, -0.8 * br)
    rig.rot('Head', Z, 3 * S(2 * PI * t + 0.6))
    rig.rot('Head', X, 1.5 * S(4 * PI * t))
    for key, sgn, yoff in (('LF', 1, -0.025), ('RF', -1, 0.02)):
        rig.ik(key, (0.092 * sgn, yoff, ANKLE_Z), pole=rig.head('Hips') + FWD * 0.6 + LEFT * 0.08 * sgn)
    finish_feet(rig, {})
    rig.foot_flat('Left', 0, 6); rig.foot_flat('Right', 0, -6)


def clip_look_around(rig, ctx, t, f):
    clip_idle(rig, ctx, (t * 2) % 1.0, f)
    yaw = keys(t, [(0, 0), (0.15, 0), (0.3, 55), (0.45, 50), (0.62, -55), (0.78, -50), (0.92, 0), (1, 0)])
    pitch = keys(t, [(0, 0), (0.3, -6), (0.62, 4), (1, 0)])
    rig.rot('UpperChest', Z, yaw * 0.25)
    rig.rot('Neck', Z, yaw * 0.35)
    rig.rot('Head', Z, yaw * 0.4)
    rig.rot('Head', X, pitch)


def clip_walk(rig, ctx, t, f):
    arms_relaxed(rig, swing=-16 * S(2 * PI * t), elbow=16)
    p = gait(rig, t, FWD, stride=0.42, hip_h=0.512, bob=0.01, foot_w=0.082, lift=0.045)
    finish_feet(rig, p)


def clip_walk_left(rig, ctx, t, f):
    arms_relaxed(rig, swing=0, elbow=16)
    p = gait(rig, t, LEFT, stride=0.26, hip_h=0.505, bob=0.006, foot_w=0.1, lift=0.04, yaw=0, toe_pitch=12)
    finish_feet(rig, p)


def clip_crouch_idle(rig, ctx, t, f):
    br = S(2 * PI * t)
    arms_relaxed(rig, swing=0, elbow=30)
    rig.move('Hips', (0, 0.03, -0.17 + 0.002 * br))
    rig.rot('Spine', X, 16)
    rig.rot('Chest', X, 6 - 1.0 * br)
    rig.rot('Head', X, -14)
    for key, sgn, yoff in (('LF', 1, -0.07), ('RF', -1, 0.05)):
        rig.ik(key, (0.11 * sgn, yoff, ANKLE_Z), pole=rig.head('Hips') + FWD * 0.6 + LEFT * 0.14 * sgn)
    finish_feet(rig, {})


def clip_crouch_walk(rig, ctx, t, f):
    arms_relaxed(rig, swing=-8 * S(2 * PI * t), elbow=30)
    rig.rot('Head', X, -14)
    p = gait(rig, t, FWD, stride=0.34, hip_h=0.355, bob=0.006, foot_w=0.105, lift=0.05, lean=18, yaw=3)
    rig.move('Hips', (0, 0.03, 0))
    finish_feet(rig, p)


def clip_crouch_walk_left(rig, ctx, t, f):
    arms_relaxed(rig, swing=0, elbow=30)
    rig.rot('Head', X, -14)
    p = gait(rig, t, LEFT, stride=0.22, hip_h=0.36, bob=0.005, foot_w=0.12, lift=0.045, lean=18, yaw=0, toe_pitch=10)
    finish_feet(rig, p)


def prone_base(rig, crawl=0.0, arm_phase=0.0):
    h = rig.head('Hips')
    rig.rot('Hips', X, 86, pivot=h)
    rig.move('Hips', (0, 0.10, -0.405))
    rig.rot('Spine', X, -10)
    rig.rot('Chest', X, -8)
    rig.rot('UpperChest', X, -6)
    rig.rot('Neck', X, -28)
    rig.rot('Head', X, -30)
    # legs splayed on the ground, toes down
    rig.rot('Left_UpperLeg', Z, -9 - 14 * max(0, crawl))
    rig.rot('Right_UpperLeg', Z, 9 + 14 * max(0, -crawl))
    rig.rot('Left_LowerLeg', Z, -38 * max(0, crawl))
    rig.rot('Right_LowerLeg', Z, 38 * max(0, -crawl))
    # forearms on the ground, rifle in front (hand IK)
    sh_l = rig.head('Left_UpperArm'); sh_r = rig.head('Right_UpperArm')
    a = arm_phase
    rig.ik('RH', (-0.05, sh_r.y - 0.19 - 0.04 * a, 0.075), pole=sh_r + Vector((-0.25, 0.05, -0.5)))
    rig.ik('LH', (0.05, sh_l.y - 0.29 + 0.04 * a, 0.07), pole=sh_l + Vector((0.25, 0.05, -0.5)))


def clip_prone_idle(rig, ctx, t, f):
    prone_base(rig, 0.0, 0.0)
    rig.rot('Chest', X, -0.8 * S(2 * PI * t))
    rig.bake_ik()


def clip_prone_crawl(rig, ctx, t, f):
    c = S(2 * PI * t)
    prone_base(rig, crawl=c, arm_phase=-c)
    rig.move('Hips', (0.012 * c, -0.22 * t, 0.004 * abs(c)))
    rig.rot('Hips', Z, 6 * c)
    rig.rot('Chest', Z, -5 * c)
    rig.bake_ik()


def clip_jump_start(rig, ctx, t, f):
    arms_relaxed(rig, swing=keys(t, [(0, 0), (0.5, -20), (1, 30)]), elbow=30)
    dz = keys(t, [(0, -0.01), (0.5, -0.07), (1.0, 0.03)])
    rig.move('Hips', (0, 0, dz))
    rig.rot('Spine', X, keys(t, [(0, 4), (0.5, 14), (1, 2)]))
    lift = keys(t, [(0, 0), (0.75, 0), (1, 0.03)])
    for key, sgn in (('LF', 1), ('RF', -1)):
        rig.ik(key, (0.095 * sgn, -0.01, ANKLE_Z + lift), pole=rig.head('Hips') + FWD * 0.6 + LEFT * 0.1 * sgn)
    finish_feet(rig, {'LF': keys(t, [(0.7, 0), (1, 30)]), 'RF': keys(t, [(0.7, 0), (1, 30)])})


def clip_jump_air(rig, ctx, t, f):
    w = S(2 * PI * t)
    arms_relaxed(rig, swing=10 + 4 * w, elbow=35)
    rig.rot('Left_UpperArm', Y, -25); rig.rot('Right_UpperArm', Y, 25)
    rig.rot('Left_UpperLeg', X, -32 - 3 * w); rig.rot('Right_UpperLeg', X, -18 + 3 * w)
    rig.rot('Left_LowerLeg', X, 55 + 4 * w); rig.rot('Right_LowerLeg', X, 38 - 4 * w)
    rig.rot('Left_Foot', X, 18); rig.rot('Right_Foot', X, 18)
    rig.rot('Spine', X, 6)


def clip_jump_land(rig, ctx, t, f):
    arms_relaxed(rig, swing=keys(t, [(0, 12), (0.4, -6), (1, 0)]), elbow=keys(t, [(0, 35), (1, 14)]))
    dz = keys(t, [(0, -0.01), (0.3, -0.11), (1.0, -0.012)])
    rig.move('Hips', (0, 0.01, dz))
    rig.rot('Spine', X, keys(t, [(0, 4), (0.3, 20), (1, 1)]))
    for key, sgn in (('LF', 1), ('RF', -1)):
        rig.ik(key, (0.1 * sgn, -0.01, ANKLE_Z), pole=rig.head('Hips') + FWD * 0.6 + LEFT * 0.1 * sgn)
    finish_feet(rig, {})


def stand_legs(rig, dz=-0.012, w=0.095):
    rig.move('Hips', (0, 0, dz))
    for key, sgn, yoff in (('LF', 1, -0.03), ('RF', -1, 0.025)):
        rig.ik(key, (w * sgn, yoff, ANKLE_Z), pole=rig.head('Hips') + FWD * 0.6 + LEFT * 0.08 * sgn)


def clip_rifle_hold(rig, ctx, t, f):
    br = S(2 * PI * t)
    rifle_hold(rig, ctx)
    rig.rot('Chest', X, -1.0 * br)
    rig.rot('Left_UpperArm', X, 0.8 * br); rig.rot('Right_UpperArm', X, 0.8 * br)
    stand_legs(rig)
    finish_feet(rig, {})


def clip_rifle_sprint(rig, ctx, t, f):
    rig.apply_basis(ctx['AIM'], ctx['UPPER'])
    b = S(4 * PI * t)
    sh_r = rig.head('Right_UpperArm'); sh_l = rig.head('Left_UpperArm')
    rig.ik('RH', (-0.07, -0.12, 0.6 + 0.01 * b), pole=sh_r + Vector((-0.4, 0.2, -0.3)))
    rig.ik('LH', (0.07, -0.17, 0.72 + 0.01 * b), pole=sh_l + Vector((0.4, 0.2, -0.3)))
    stand_legs(rig)
    rig.bake_ik()
    rig.foot_flat('Left'); rig.foot_flat('Right')


def hand_pose(rig, ctx, rh, lh=None, aim=False, lh_w=1.0):
    rig.apply_basis(ctx['AIM'], ctx['UPPER'])
    sh_r = rig.head('Right_UpperArm'); sh_l = rig.head('Left_UpperArm')
    rig.ik('RH', rh, pole=sh_r + Vector((-0.35, 0.25, -0.45)))
    if lh is not None:
        rig.ik('LH', lh, pole=sh_l + Vector((0.35, 0.25, -0.45)), weight=lh_w)


def clip_pistol_hold(rig, ctx, t, f):
    br = 0.004 * S(2 * PI * t)
    stand_legs(rig)
    hand_pose(rig, ctx, (-0.06, -0.17, 0.62 + br), (-0.035, -0.165, 0.615 + br))
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')


def clip_pistol_aim(rig, ctx, t, f):
    br = 0.002 * S(2 * PI * t)
    stand_legs(rig)
    hand_pose(rig, ctx, (-0.045, -0.235, 0.75 + br), (-0.02, -0.225, 0.745 + br))
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')


def clip_knife_hold(rig, ctx, t, f):
    br = 0.004 * S(2 * PI * t)
    stand_legs(rig)
    hand_pose(rig, ctx, (-0.13, -0.15, 0.62 + br), (0.11, -0.13, 0.66 + br))
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')


def clip_grenade_hold(rig, ctx, t, f):
    br = 0.004 * S(2 * PI * t)
    stand_legs(rig)
    hand_pose(rig, ctx, (-0.1, -0.16, 0.68 + br), (0.1, -0.14, 0.62 + br))
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')


def clip_reload(rig, ctx, t, f):
    rifle_hold(rig, ctx)
    stand_legs(rig)
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')
    rh = rig.tail('Right_Hand')
    fwd = Vector((0, -0.94, -0.34)).normalized()
    well = rh + fwd * 0.05 + Vector((0, 0, -0.02))
    pouch = Vector((0.07, -0.09, 0.6))
    handle = rh + fwd * 0.0 + Vector((0.03, 0.0, 0.05))
    pts = [(0.0, well), (0.12, well), (0.24, well + Vector((0, 0, -0.08))), (0.4, pouch),
           (0.52, pouch), (0.62, well + Vector((0, 0, -0.07))), (0.72, well), (0.8, well), (0.88, handle), (1.0, handle)]
    pos = keys(t, [(a, tuple(b)) for a, b in pts])
    w = keys(t, [(0, 0.0), (0.12, 1.0), (0.88, 1.0), (1.0, 0.0)])
    sh_l = rig.head('Left_UpperArm')
    rig.ik('LH', pos, pole=sh_l + Vector((0.35, 0.2, -0.5)), weight=w)
    rig.rot('Spine', X, keys(t, [(0, 0), (0.3, 6), (0.7, 4), (1, 0)]))
    rig.rot('Head', X, keys(t, [(0, 0), (0.25, 14), (0.75, 10), (1, 0)]))
    rig.bake_ik()


def clip_weapon_switch(rig, ctx, t, f):
    rifle_hold(rig, ctx)
    stand_legs(rig)
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')
    start = tuple(rig.tail('Right_Lower' + 'Arm'))
    back = (-0.13, 0.1, 0.79)
    pos = keys(t, [(0, start), (0.45, back), (0.55, back), (1.0, start)])
    w = keys(t, [(0, 0), (0.2, 1), (0.8, 1), (1, 0)])
    sh_r = rig.head('Right_UpperArm')
    rig.ik('RH', pos, pole=sh_r + Vector((-0.3, -0.2, -0.4)), weight=w)
    rig.rot('UpperChest', Z, keys(t, [(0, 0), (0.45, -14), (1, 0)]))
    rig.bake_ik()


def clip_knife_attack(rig, ctx, t, f):
    stand_legs(rig, w=0.11)
    rig.apply_basis(ctx['AIM'], ctx['UPPER'])
    rig.rot('UpperChest', Z, keys(t, [(0, 0), (0.25, -22), (0.5, 24), (1, 0)]))
    rig.rot('Spine', X, keys(t, [(0, 0), (0.5, 12), (1, 0)]))
    pos = keys(t, [(0, (-0.13, -0.15, 0.62)), (0.25, (-0.2, 0.02, 0.84)), (0.5, (0.05, -0.23, 0.6)), (1.0, (-0.13, -0.15, 0.62))])
    sh_r = rig.head('Right_UpperArm'); sh_l = rig.head('Left_UpperArm')
    rig.ik('RH', pos, pole=sh_r + Vector((-0.4, 0.1, -0.3)))
    rig.ik('LH', (0.11, -0.13, 0.66), pole=sh_l + Vector((0.4, 0.2, -0.4)))
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')


def clip_grenade_throw(rig, ctx, t, f):
    stand_legs(rig, w=0.11)
    rig.apply_basis(ctx['AIM'], ctx['UPPER'])
    rig.rot('Spine', Z, keys(t, [(0, 0), (0.35, -28), (0.55, 22), (1, 0)]))
    rig.rot('Spine', X, keys(t, [(0, 0), (0.35, -8), (0.55, 16), (1, 0)]))
    rpos = keys(t, [(0, (-0.1, -0.16, 0.68)), (0.35, (-0.17, 0.13, 0.9)), (0.55, (-0.05, -0.22, 0.86)), (0.75, (0.0, -0.2, 0.62)), (1.0, (-0.1, -0.16, 0.66))])
    lpos = keys(t, [(0, (0.1, -0.14, 0.62)), (0.35, (0.14, -0.23, 0.8)), (0.55, (0.15, -0.08, 0.64)), (1.0, (0.1, -0.14, 0.62))])
    sh_r = rig.head('Right_UpperArm'); sh_l = rig.head('Left_UpperArm')
    rig.ik('RH', rpos, pole=sh_r + Vector((-0.4, 0.1, -0.3)))
    rig.ik('LH', lpos, pole=sh_l + Vector((0.4, 0.2, -0.4)))
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')


def clip_hit_react(rig, ctx, t, f):
    rifle_hold(rig, ctx)
    stand_legs(rig)
    k = keys(t, [(0, 0), (0.2, 1), (1, 0)])
    rig.rot('Spine', X, -9 * k)
    rig.rot('UpperChest', Z, 8 * k)
    rig.rot('Head', X, -14 * k)
    rig.bake_ik(); rig.foot_flat('Left'); rig.foot_flat('Right')


def clip_death_forward(rig, ctx, t, f):
    arms_relaxed(rig, swing=keys(t, [(0, 0), (0.4, 20), (0.8, 70), (1, 80)]), elbow=keys(t, [(0, 14), (0.8, 40), (1, 55)]))
    h = rig.head('Hips')
    pitch = keys(t, [(0, 0), (0.35, 14), (0.75, 72), (1.0, 86)])
    hy = keys(t, [(0, 0), (0.35, -0.02), (0.75, -0.3), (1.0, -0.39)])
    hz = keys(t, [(0, 0.51), (0.35, 0.31), (0.75, 0.2), (1.0, 0.117)])
    rig.rot('Hips', X, pitch, pivot=h)
    rig.move('Hips', (0, hy - h.y, hz - h.z))
    rig.rot('Spine', X, keys(t, [(0, 0), (0.5, 10), (1, -6)]))
    rig.rot('Head', Z, keys(t, [(0, 0), (0.6, 10), (1, 65)]))
    rig.rot('Head', X, keys(t, [(0, 0), (0.5, 15), (1, -15)]))
    fy = keys(t, [(0, 0.0), (0.55, 0.0), (1.0, 0.06)])
    fz = keys(t, [(0, ANKLE_Z), (0.55, ANKLE_Z), (1.0, 0.085)])
    for key, sgn in (('LF', 1), ('RF', -1)):
        hp = rig.head('Hips')
        pole_fwd = keys(t, [(0, 1.0), (0.4, 1.0), (1.0, 0.0)])
        pole = hp + Vector((0.1 * sgn, -0.6 * pole_fwd, -0.6 * (1 - pole_fwd)))
        rig.ik(key, (0.095 * sgn, fy + (0.02 if sgn < 0 else -0.02), fz), pole=pole)
    rig.bake_ik()
    fp = keys(t, [(0, 0), (0.4, 0), (0.75, 40), (1, 80)])
    rig.foot_flat('Left', fp); rig.foot_flat('Right', fp)


def clip_freefall(rig, ctx, t, f):
    w = S(2 * PI * t)
    h = rig.head('Hips')
    rig.rot('Hips', X, 80, pivot=h)
    rig.rot('Spine', X, -12); rig.rot('Chest', X, -6)
    rig.rot('Neck', X, -20); rig.rot('Head', X, -22)
    rig.rot('Left_UpperArm', Z, -14 + 3 * w); rig.rot('Right_UpperArm', Z, 14 - 3 * w)
    rig.rot('Left_UpperArm', Y, -16); rig.rot('Right_UpperArm', Y, 16)
    rig.rot('Left_LowerArm', Z, -82); rig.rot('Right_LowerArm', Z, 82)
    rig.rot('Left_UpperLeg', Z, -20 + 2 * w); rig.rot('Right_UpperLeg', Z, 20 - 2 * w)
    rig.rot('Left_LowerLeg', X, 62 + 4 * w); rig.rot('Right_LowerLeg', X, 62 - 4 * w)


def clip_parachute(rig, ctx, t, f):
    w = S(2 * PI * t)
    rig.rot('Hips', Y, 2.5 * w)
    rig.rot('Left_UpperArm', Y, -62); rig.rot('Right_UpperArm', Y, 62)
    rig.rot('Left_UpperArm', Z, -12); rig.rot('Right_UpperArm', Z, 12)
    rig.rot('Left_LowerArm', Y, -55 + 3 * w); rig.rot('Right_LowerArm', Y, 55 + 3 * w)
    rig.rot('Left_UpperLeg', X, -16 - 4 * w); rig.rot('Right_UpperLeg', X, -10 + 4 * w)
    rig.rot('Left_LowerLeg', X, 22); rig.rot('Right_LowerLeg', X, 18)
    rig.rot('Left_Foot', X, 25); rig.rot('Right_Foot', X, 25)
    rig.rot('Head', X, -8)


def seated(rig):
    rig.move('Hips', (0, 0.02, -0.245))
    rig.rot('Spine', X, -6)
    for key, sgn in (('LF', 1), ('RF', -1)):
        rig.ik(key, (0.1 * sgn, -0.25, ANKLE_Z + 0.0), pole=rig.head('Hips') + FWD * 0.8 + Vector((0, 0, 0.35)) + LEFT * 0.1 * sgn)


def clip_vehicle_driver(rig, ctx, t, f):
    seated(rig)
    w = S(2 * PI * t) * 0.006
    sh_r = rig.head('Right_UpperArm'); sh_l = rig.head('Left_UpperArm')
    rig.ik('RH', (-0.13, -0.2, 0.46 + w), pole=sh_r + Vector((-0.4, 0.2, -0.5)))
    rig.ik('LH', (0.13, -0.2, 0.46 - w), pole=sh_l + Vector((0.4, 0.2, -0.5)))
    rig.bake_ik(); rig.foot_flat('Left', -20); rig.foot_flat('Right', -20)


def clip_vehicle_passenger(rig, ctx, t, f):
    seated(rig)
    sh_r = rig.head('Right_UpperArm'); sh_l = rig.head('Left_UpperArm')
    rig.ik('RH', (-0.075, -0.13, 0.31), pole=sh_r + Vector((-0.4, 0.2, -0.5)))
    rig.ik('LH', (0.075, -0.15, 0.32), pole=sh_l + Vector((0.4, 0.2, -0.5)))
    rig.rot('Head', Z, 18 * S(2 * PI * t))
    rig.bake_ik(); rig.foot_flat('Left', -20); rig.foot_flat('Right', -20)


def clip_unarmed_arms(rig, ctx, t, f):
    br = S(2 * PI * t)
    arms_relaxed(rig, swing=1.2 * br, elbow=14)
    stand_legs(rig)
    finish_feet(rig, {})


# name, frames, fn, loop
CLIPS = [
    ('Idle', 120, clip_idle, True),
    ('Idle_LookAround', 180, clip_look_around, True),
    ('Walk_F', 24, clip_walk, True),
    ('Walk_L', 22, clip_walk_left, True),
    ('Crouch_Idle', 90, clip_crouch_idle, True),
    ('Crouch_Walk_F', 30, clip_crouch_walk, True),
    ('Crouch_Walk_L', 28, clip_crouch_walk_left, True),
    ('Prone_Idle', 90, clip_prone_idle, True),
    ('Prone_Crawl_F', 42, clip_prone_crawl, True),
    ('Jump_Start', 9, clip_jump_start, False),
    ('Jump_Air', 24, clip_jump_air, True),
    ('Jump_Land', 12, clip_jump_land, False),
    ('Rifle_Hold', 90, clip_rifle_hold, True),
    ('Rifle_Sprint', 20, clip_rifle_sprint, True),
    ('Pistol_Hold', 90, clip_pistol_hold, True),
    ('Pistol_Aim', 60, clip_pistol_aim, True),
    ('Knife_Hold', 90, clip_knife_hold, True),
    ('Grenade_Hold', 60, clip_grenade_hold, True),
    ('Unarmed_Arms', 120, clip_unarmed_arms, True),
    ('Reload_Rifle', 66, clip_reload, False),
    ('Weapon_Switch', 30, clip_weapon_switch, False),
    ('Knife_Attack', 22, clip_knife_attack, False),
    ('Grenade_Throw', 36, clip_grenade_throw, False),
    ('Hit_React', 12, clip_hit_react, False),
    ('Death_Forward', 36, clip_death_forward, False),
    ('Freefall', 40, clip_freefall, True),
    ('Parachute', 60, clip_parachute, True),
    ('Vehicle_Driver', 60, clip_vehicle_driver, True),
    ('Vehicle_Passenger', 120, clip_vehicle_passenger, True),
]

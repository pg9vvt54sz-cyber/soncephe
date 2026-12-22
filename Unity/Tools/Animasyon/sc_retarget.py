# SON CEPHE - animasyon aktarma (retarget) hattı, Blender (bpy) ile çalışır.
#
# Kaynak: Quaternius Universal Animation Library 1+2 (CC0, FBX) ve CMU mocap (BVH, ticari kullanım serbest).
# Hedef: Erkek (Ali) iskeleti (Tripo rig, glTF). Aşkım (Esma) ve Terörist aynı kemik adlarını kullandığı için
# web oyununda doğrudan, Unity'de Humanoid avatar üzerinden çalışır.
#
# Yöntem: kemik yönü hizalamalı dünya uzayı rotasyon aktarımı.
#   1) Kaynak dinlenme pozunun kemik yönleri hedef dinlenme pozuna hizalanır (T/A poz farkı kapanır).
#   2) Her karede kaynak kemiğin hizalı referansa göre dünya dönüşü (D) hedef dinlenme dönüşüne uygulanır.
#   3) Kalça konumu bacak boyu oranıyla ölçeklenir. Parmaklar (kaynakta varsa) aynı yöntemle aktarılır.
#   4) Döngüler: mocap çekiminde en benzer iki poz arası otomatik bulunur, yöne göre seçilir, yerinde hale
#      getirilir (doğrusal kayma çıkarılır), doğal hız rapora yazılır.
#
# Kullanım: python -I sc_retarget.py -- ayar.json
import bpy, sys, json, math, os
from mathutils import Matrix, Quaternion, Vector

ARGS = sys.argv[sys.argv.index('--') + 1:]
CFG = json.load(open(ARGS[0]))
FPS = 30

MAP_UAL = {
    'pelvis': 'Hips', 'spine_01': 'Spine', 'spine_02': 'Chest', 'spine_03': 'UpperChest', 'neck_01': 'Neck', 'Head': 'Head',
    'thigh_l': 'Left_UpperLeg', 'calf_l': 'Left_LowerLeg', 'foot_l': 'Left_Foot', 'ball_l': 'Left_Toes',
    'thigh_r': 'Right_UpperLeg', 'calf_r': 'Right_LowerLeg', 'foot_r': 'Right_Foot', 'ball_r': 'Right_Toes',
}
for s, S in (('l', 'Left'), ('r', 'Right')):
    MAP_UAL.update({f'clavicle_{s}': f'{S}_Shoulder', f'upperarm_{s}': f'{S}_UpperArm', f'lowerarm_{s}': f'{S}_LowerArm', f'hand_{s}': f'{S}_Hand'})
    for f, F in (('index', 'Index'), ('middle', 'Middle'), ('ring', 'Ring'), ('pinky', 'Pinky'), ('thumb', 'Thumb')):
        MAP_UAL.update({f'{f}_01_{s}': f'{S}_{F}Proximal', f'{f}_02_{s}': f'{S}_{F}Intermediate', f'{f}_03_{s}': f'{S}_{F}Distal'})

MAP_CMU = {
    'Hips': 'Hips', 'LowerBack': 'Spine', 'Spine': 'Chest', 'Spine1': 'UpperChest', 'Neck1': 'Neck', 'Head': 'Head',
    'LeftUpLeg': 'Left_UpperLeg', 'LeftLeg': 'Left_LowerLeg', 'LeftFoot': 'Left_Foot', 'LeftToeBase': 'Left_Toes',
    'RightUpLeg': 'Right_UpperLeg', 'RightLeg': 'Right_LowerLeg', 'RightFoot': 'Right_Foot', 'RightToeBase': 'Right_Toes',
    'LeftShoulder': 'Left_Shoulder', 'LeftArm': 'Left_UpperArm', 'LeftForeArm': 'Left_LowerArm', 'LeftHand': 'Left_Hand',
    'RightShoulder': 'Right_Shoulder', 'RightArm': 'Right_UpperArm', 'RightForeArm': 'Right_LowerArm', 'RightHand': 'Right_Hand',
}
# OpenGameArt "Humanoid SoulsLike Animations" (Gres, CC0) - Blender insan iskeleti
MAP_SLS = {'spine': 'Hips', 'spine.001': 'Spine', 'spine.002': 'Chest', 'spine.003': 'UpperChest', 'spine.005': 'Neck', 'spine.006': 'Head'}
# OpenGameArt "Character: US soldier" (CC-BY 3.0) - Rigify deform kemikleri
MAP_RIG = {'DEF-' + k: v for k, v in MAP_SLS.items()}
for s, S in (('L', 'Left'), ('R', 'Right')):
    for k, v in (('shoulder', 'Shoulder'), ('upper_arm', 'UpperArm'), ('forearm', 'LowerArm'), ('hand', 'Hand'),
                 ('thigh', 'UpperLeg'), ('shin', 'LowerLeg'), ('foot', 'Foot'), ('toe', 'Toes')):
        MAP_SLS[f'{k}.{s}'] = f'{S}_{v}'
        MAP_RIG[f'DEF-{k}.{s}'] = f'{S}_{v}'
MAPS = {'UAL': MAP_UAL, 'SLS': MAP_SLS, 'RIG': MAP_RIG}
NO_ALIGN = {'Hips'}            # kök: yön hizalaması yok, yalnız dünya farkı
FEAT = ('Left_UpperLeg', 'Left_LowerLeg', 'Left_Foot', 'Right_UpperLeg', 'Right_LowerLeg', 'Right_Foot',
        'Left_UpperArm', 'Right_UpperArm', 'Spine', 'Chest')


def q_of(m):
    return m.to_quaternion().normalized()


def bone_dir(mw, b):
    return (mw @ b.tail_local - mw @ b.head_local).normalized()


# ------------------------------------------------------------------ hedef
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=CFG['target_glb'])
TGT = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
TGT.name = 'SC_Hedef'
TGT.animation_data_create()
for _a in list(bpy.data.actions):
    bpy.data.actions.remove(_a)
TMW = TGT.matrix_world.copy()
TB = TGT.data.bones
T_REST_W = {b.name: q_of(TMW @ b.matrix_local) for b in TB}
T_DIR = {b.name: bone_dir(TMW, b) for b in TB}
T_HIPS = TMW @ TB['Hips'].head_local
T_FOOT_Z = min((TMW @ TB[n].head_local).z for n in ('Left_Foot', 'Right_Foot'))
T_TOE_Z = min((TMW @ TB[n].head_local).z for n in ('Left_Toes', 'Right_Toes'))
T_ORDER = []
def _walk(b):
    T_ORDER.append(b)
    for c in b.children:
        _walk(c)
for b in TB:
    if b.parent is None:
        _walk(b)
T_LOCAL_REST = {b.name: (b.parent.matrix_local.inverted() @ b.matrix_local) if b.parent else b.matrix_local.copy() for b in TB}
TMW_inv = TMW.inverted()
TMW_q_inv = q_of(TMW).inverted()


class Source:
    def __init__(self, kind, path, amap=None, fps=None, obj=None):
        self.kind = kind
        before = set(bpy.data.objects)
        acts_before = set(bpy.data.actions)
        if kind == 'BVH':
            bpy.ops.import_anim.bvh(filepath=path, global_scale=1.0, frame_start=0, use_fps_scale=False,
                                    update_scene_fps=False, update_scene_duration=False, rotate_mode='QUATERNION')
            self.fps = 1.0 / float([l for l in open(path) if l.startswith('Frame Time')][0].split(':')[1])
        elif kind == 'BLEND':
            with bpy.data.libraries.load(path, link=False) as (_, to):
                to.objects = [obj]
                to.actions = [n for n in _.actions]
            for o in to.objects:
                bpy.context.scene.collection.objects.link(o)
                o.hide_viewport = False
                o.hide_set(False)
            self.fps = fps
        else:
            bpy.ops.import_scene.fbx(filepath=path, automatic_bone_orientation=False)
            self.fps = bpy.context.scene.render.fps / bpy.context.scene.render.fps_base
        new = [o for o in bpy.data.objects if o not in before]
        self.obj = [o for o in new if o.type == 'ARMATURE' and (obj is None or o.name.split('.')[0] == obj)][0]
        for o in new:
            if o.type == 'MESH' and kind != 'BLEND':
                bpy.data.objects.remove(o)
        self.actions = {a.name.split('|')[-1]: a for a in bpy.data.actions if a not in acts_before}
        self.map = MAP_CMU if kind == 'BVH' else MAPS[amap or 'UAL']
        self.obj.animation_data_create()
        bones = self.obj.data.bones
        self.map = {k: v for k, v in self.map.items() if k in bones and v in TB}
        mw = self.obj.matrix_world.copy()
        # yön düzeltmesi: kaynağın sol tarafı hedefin sol tarafına (+X) baksın
        lt = [k for k, v in self.map.items() if v == 'Left_UpperLeg'][0]
        rt = [k for k, v in self.map.items() if v == 'Right_UpperLeg'][0]
        left = (mw @ bones[lt].head_local) - (mw @ bones[rt].head_local)
        ang = -math.atan2(left.y, left.x)
        self.F = Matrix.Rotation(ang, 4, 'Z') @ mw
        self.Fq = q_of(self.F)
        # referans (hizalanmış dinlenme pozu)
        self.ref = {}
        acc = {}
        order = []
        def walk(b):
            order.append(b)
            for c in b.children:
                walk(c)
        for b in bones:
            if b.parent is None:
                walk(b)
        for b in order:
            A = acc[b.parent.name] if b.parent else Quaternion()
            if b.name in self.map and self.map[b.name] not in NO_ALIGN and b.length > 1e-4:
                d_src = A @ bone_dir(self.F, b)
                d_tgt = T_DIR[self.map[b.name]]
                A = d_src.rotation_difference(d_tgt) @ A
            # gövde/boyun/baş: iki dinlenme pozu da dik ve öne bakar; kemik eğimi farkı aktarılmaz (yoksa baş yukarı bakar)
            if self.map.get(b.name) in ('Spine', 'Chest', 'UpperChest', 'Neck', 'Head'):
                A = Quaternion()
            acc[b.name] = A
            self.ref[b.name] = A @ q_of(self.F @ b.matrix_local)
        hips = [k for k, v in self.map.items() if v == 'Hips'][0]
        self.hips = hips
        self.rest_hips = self.F @ bones[hips].head_local
        self.rest_toe = min((self.F @ bones[k].head_local).z for k, v in self.map.items() if v in ('Left_Toes', 'Right_Toes'))
        fl = [k for k, v in self.map.items() if v in ('Left_Foot', 'Right_Foot')]
        foot_z = min((self.F @ bones[k].head_local).z for k in fl)
        self.scale = (T_HIPS.z - T_FOOT_Z) / max(1e-4, self.rest_hips.z - foot_z)
        self.ref_inv = {k: q.inverted() for k, q in self.ref.items()}
        self.toes = [k for k, v in self.map.items() if v in ('Left_Toes', 'Right_Toes')]

    def set_action(self, take):
        self.obj.animation_data.action = self.actions[take]
        a = self.actions[take]
        return a.frame_range

    def sample(self, t_src_frame):
        sc = bpy.context.scene
        f = int(math.floor(t_src_frame))
        sc.frame_set(f, subframe=t_src_frame - f)
        pb = self.obj.pose.bones
        rot = {}
        for s, t in self.map.items():
            S = self.Fq @ q_of(pb[s].matrix)
            rot[t] = S @ self.ref_inv[s]          # dünya farkı D
        hp = self.F @ pb[self.hips].head
        hp = hp.copy(); hp.resize_4d(); hp.w = min((self.F @ pb[k].head).z for k in self.toes)
        feat = [q_of(pb[s].matrix_basis) for s, t in self.map.items() if t in FEAT]
        return rot, hp, feat


def target_basis(D, hips_w):
    """D: hedef kemik adı -> dünya farkı. Dönen: kemik -> (loc, quat) temel (basis) değerleri."""
    pose = {}
    out = {}
    for b in T_ORDER:
        n = b.name
        par = pose[b.parent.name] if b.parent else Matrix.Identity(4)
        base = par @ T_LOCAL_REST[n]
        if n in D:
            arm_q = TMW_q_inv @ (D[n] @ T_REST_W[n])
            if n == 'Hips':
                pos = TMW_inv @ hips_w
            else:
                pos = base.translation
            desired = Matrix.Translation(pos) @ arm_q.to_matrix().to_4x4()
        else:
            desired = base
        basis = base.inverted() @ desired
        pose[n] = desired
        if n in D:
            loc, q, _ = basis.decompose()
            out[n] = (loc, q)
    return out, pose


def ang(a, b):
    return sum(1.0 - abs(x.dot(y)) for x, y in zip(a, b))


def find_cycle(src, fr, clip):
    """Kaynak çekimde döngü arar. clip: cycle=[min,max] sn, dir=F/B/L/R, range=[a,b] sn."""
    fps = src.fps
    a0 = fr[0] + 1 + (clip.get('range', [0.6, None])[0] * fps)
    b0 = fr[1] - 2 if clip.get('range', [0, None])[1] is None else fr[0] + clip['range'][1] * fps
    step = fps / FPS
    frames = []
    t = a0
    while t <= b0:
        rot, hp, feat = src.sample(t)
        fwd = rot['Hips'] @ Vector((0, -1, 0))
        frames.append((t, hp.copy(), feat, math.atan2(fwd.x, -fwd.y)))
        t += step
    cmin, cmax = (int(c * FPS) for c in clip.get('cycle', [0.8, 1.6]))
    want = {'F': 0.0, 'B': math.pi, 'L': math.pi / 2, 'R': -math.pi / 2}.get(clip.get('dir'))
    best = None
    for i in range(0, len(frames) - cmin - 1, 2):
        for L in range(cmin, min(cmax, len(frames) - i - 2) + 1):
            j = i + L
            d = ang(frames[i][2], frames[j][2]) + 0.5 * ang(frames[i + 1][2], frames[j + 1][2])
            if want is not None:
                mv = frames[j][1] - frames[i][1]
                heading = sum(f[3] for f in frames[i:j]) / L
                sp = mv.xy.length / (L / FPS)
                if sp < clip.get('min_speed', 0.25):
                    continue
                # hareket yönünün yüze göre açısı (hedefte ileri = -Y, sol = +X)
                mdir = math.atan2(mv.x, -mv.y) - heading
                mdir = (mdir + math.pi) % (2 * math.pi) - math.pi
                dev = abs(((mdir - want) + math.pi) % (2 * math.pi) - math.pi)
                if dev > math.radians(35):
                    continue
                d += dev * 0.5
                # dönmeyen kısım: yön sapması düşük olsun
                d += abs(frames[j][3] - frames[i][3]) * 2
            if best is None or d < best[0]:
                best = (d, frames[i][0], frames[j][0], L)
    return best


def bake(src, clip, report):
    fr = src.set_action(clip['take'])
    loop = clip.get('loop', False)
    fps = src.fps
    if src.kind == 'BVH' and loop:
        cyc = find_cycle(src, fr, clip)
        if cyc is None:
            report['atlanan'].append({'ad': clip['name'], 'neden': 'uygun döngü bulunamadı'})
            return None
        t0, t1 = cyc[1], cyc[2]
        n = cyc[3]
    else:
        if 'range' in clip:
            t0 = fr[0] + clip['range'][0] * fps
            t1 = fr[0] + clip['range'][1] * fps if clip['range'][1] is not None else fr[1]
        else:
            t0 = fr[0] + (1 if src.kind == 'BVH' else 0)
            t1 = fr[1]
        n = max(2, int(round((t1 - t0) / fps * FPS)))
    samples = []
    for k in range(n + 1):
        t = t0 + (t1 - t0) * k / n
        rot, hp, _ = src.sample(t)
        samples.append((rot, hp.copy()))
    # tek seferlik mocap: hareketsiz baş/son kısmı kırp
    if clip.get('auto_trim') and len(samples) > 10:
        keyb = ('Hips', 'Spine', 'Left_UpperLeg', 'Right_UpperLeg', 'Left_UpperArm', 'Right_UpperArm')
        en = [0.0]
        for k in range(1, len(samples)):
            a, b = samples[k - 1], samples[k]
            e = sum(1.0 - abs(a[0][x].dot(b[0][x])) for x in keyb if x in a[0]) * 50 + (b[1].to_3d() - a[1].to_3d()).length * src.scale * 10
            en.append(e)
        mx = max(en)
        act_idx = [k for k, e in enumerate(en) if e > mx * 0.08]
        k0 = max(0, act_idx[0] - int(0.25 * FPS)); k1 = min(len(samples) - 1, act_idx[-1] + int(0.35 * FPS))
        samples = samples[k0:k1 + 1]
        n = len(samples) - 1
    # yön: döngüde ortalama, tek seferlikte ilk kare ileri baksın
    def heading(rot):
        f = rot['Hips'] @ Vector((0, -1, 0))
        return math.atan2(f.x, -f.y)
    if clip.get('keep_facing'):
        h = 0.0
    elif loop:
        hs = [heading(r) for r, _ in samples]
        h = math.atan2(sum(math.sin(x) for x in hs), sum(math.cos(x) for x in hs))
    else:
        h = heading(samples[0][0])
    Rz = Quaternion((0, 0, 1), -h)
    Rm = Rz.to_matrix().to_4x4()
    floor = min(hp.w for _, hp in samples) if not clip.get('floor_rest') else src.rest_toe
    samples = [(r, hp.to_3d()) for r, hp in samples]
    feet = []
    p0 = Rm @ samples[0][1]
    pN = Rm @ samples[-1][1]
    drift = (pN - p0)
    drift.z = 0
    inplace = clip.get('inplace', loop)
    act = bpy.data.actions.new(clip['name'])
    TGT.animation_data.action = act
    slot = None
    if hasattr(act, 'slots'):
        slot = act.slots.new(id_type='OBJECT', name=TGT.name)
        TGT.animation_data.action_slot = slot
    prev = {}
    fc = {}
    def fcurve(path, idx, group):
        key = (path, idx)
        if key not in fc:
            if hasattr(act, 'fcurve_ensure_for_datablock'):
                fc[key] = act.fcurve_ensure_for_datablock(TGT, path, index=idx, group_name=group)
            else:
                fc[key] = act.fcurves.new(path, index=idx, action_group=group)
        return fc[key]
    keys = {}
    for k, (rot, hp) in enumerate(samples):
        D = {t: Rz @ q for t, q in rot.items()}
        P = Rm @ hp
        if inplace and n > 0:
            P = P - drift * (k / n)
        hips_w = Vector((T_HIPS.x + (P.x - p0.x) * src.scale, T_HIPS.y + (P.y - p0.y) * src.scale,
                         T_TOE_Z + (P.z - floor) * src.scale))
        out, pose = target_basis(D, hips_w)
        feet.append([TMW @ pose[n].translation for n in ('Left_Toes', 'Right_Toes')])
        for bn, (loc, q) in out.items():
            if bn in prev and prev[bn].dot(q) < 0:
                q = -q
            prev[bn] = q
            keys.setdefault(bn, []).append((k, loc, q))
    for bn, lst in keys.items():
        base = f'pose.bones["{bn}"]'
        for i in range(4):
            c = fcurve(base + '.rotation_quaternion', i, bn)
            c.keyframe_points.add(len(lst))
            for j, (k, loc, q) in enumerate(lst):
                c.keyframe_points[j].co = (k, q[i]); c.keyframe_points[j].interpolation = 'LINEAR'
        if bn == 'Hips':
            for i in range(3):
                c = fcurve(base + '.location', i, bn)
                c.keyframe_points.add(len(lst))
                for j, (k, loc, q) in enumerate(lst):
                    c.keyframe_points[j].co = (k, loc[i]); c.keyframe_points[j].interpolation = 'LINEAR'
    act.use_fake_user = True
    if loop and n > 1:
        # son kare = ilk kare (kusursuz döngü)
        pass
    dur = n / FPS
    speed = drift.length * src.scale / dur if dur > 0 else 0
    # yerinde döngülerde doğal hız: yere basan ayağın kalçaya göre geriye kayma hızı
    foot_speed = 0.0
    if inplace and len(feet) > 3:
        vs = []
        for k in range(1, len(feet)):
            for side in (0, 1):
                a, b = feet[k - 1][side], feet[k][side]
                lo = min(f[side].z for f in feet)
                if a.z < lo + 0.006 and b.z < lo + 0.006:
                    vs.append(((b - a).xy).length * FPS)
        if vs:
            vs.sort(); foot_speed = vs[int(len(vs) * 0.35)]
    report['klipler'].append({'ad': clip['name'], 'kaynak': clip['src'], 'cekim': clip['take'], 'dongu': loop,
                              'sure_sn': round(dur, 3), 'kare': n + 1, 'yerinde': inplace,
                              'dogal_hiz_hedef_birim': round(speed, 4),
                              'dogal_hiz_m_sn': round(speed * CFG.get('real_scale', 1.0), 3),
                              'ayak_hizi_hedef_birim': round(foot_speed, 4), 'ayak_hizi_m_sn': round(foot_speed * CFG.get('real_scale', 1.0), 3)})
    return act


report = {'klipler': [], 'atlanan': []}
sources = {}
made = []
for clip in CFG['clips']:
    key = clip['src'] if clip['src'] != 'CMU' else 'CMU:' + clip['take']
    if key not in sources:
        if clip['src'] == 'CMU':
            sources[key] = Source('BVH', os.path.join(CFG['cmu_dir'], clip['take'] + '.bvh'))
            sources[key].actions = {clip['take']: list(sources[key].actions.values())[0]}
        else:
            sd = CFG['sources'][clip['src']]
            if isinstance(sd, str):
                sources[key] = Source('FBX', sd)
            else:
                sources[key] = Source(sd.get('kind', 'FBX'), sd['path'], sd.get('map'), sd.get('fps'), sd.get('obj'))
    src = sources[key]
    if clip['take'] not in src.actions:
        report['atlanan'].append({'ad': clip['name'], 'neden': 'kaynakta yok: ' + clip['take']})
        continue
    a = bake(src, clip, report)
    if a is not None:
        made.append(a)
        print('KLIP', clip['name'], len(made), flush=True)

TGT.animation_data.action = None
# ------------------------------------------------------------------ önizleme kareleri
if CFG.get('render_dir'):
    import shutil
    os.makedirs(CFG['render_dir'], exist_ok=True)
    for s in sources.values():
        s.obj.hide_render = True
    sc = bpy.context.scene
    cam_data = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cam_data); sc.collection.objects.link(cam); sc.camera = cam
    cam.location = (0.9, -1.25, 0.62); cam.rotation_euler = (math.radians(84), 0, math.radians(36))
    cam_data.lens = 30
    light = bpy.data.objects.new('sun', bpy.data.lights.new('sun', 'SUN')); sc.collection.objects.link(light)
    light.rotation_euler = (math.radians(40), 0, math.radians(30))
    sc.render.engine = 'CYCLES'; sc.cycles.samples = 6; sc.cycles.use_denoising = False
    sc.render.resolution_x = 200; sc.render.resolution_y = 240
    bpy.ops.mesh.primitive_plane_add(size=6, location=(0, 0, T_FOOT_Z - 0.07))
    for a in made:
        if CFG.get('render_only') and a.name not in CFG['render_only']:
            continue
        TGT.animation_data.action = a
        if hasattr(a, 'slots') and len(a.slots):
            TGT.animation_data.action_slot = a.slots[0]
        f0, f1 = a.frame_range
        for k, fr in enumerate([f0, f0 + (f1 - f0) * 0.33, f0 + (f1 - f0) * 0.66, f1]):
            sc.frame_set(int(fr))
            sc.render.filepath = f"{CFG['render_dir']}/{a.name}_{k}.png"
            bpy.ops.render.render(write_still=True)
    TGT.animation_data.action = None

# ------------------------------------------------------------------ dışa aktarma
for s in sources.values():
    bpy.data.objects.remove(s.obj)
for o in list(bpy.data.objects):
    if o.type != 'ARMATURE':
        bpy.data.objects.remove(o)
for a in list(bpy.data.actions):
    if a not in made:
        bpy.data.actions.remove(a)
# NLA: her klip bir iz (glTF ve FBX ikisi de okur)
# hedef GLB ile gelen eski izler silinir (aynı adlı izler yeni kliplerin yerine geçiyordu)
for tr in list(TGT.animation_data.nla_tracks):
    TGT.animation_data.nla_tracks.remove(tr)
for a in made:
    tr = TGT.animation_data.nla_tracks.new(); tr.name = a.name
    st = tr.strips.new(a.name, int(a.frame_range[0]), a)
    if hasattr(st, 'action_slot') and len(a.slots):
        st.action_slot = a.slots[0]
    tr.mute = False
bpy.ops.object.select_all(action='DESELECT')
TGT.select_set(True); bpy.context.view_layer.objects.active = TGT
if CFG.get('out_glb'):
    bpy.ops.export_scene.gltf(filepath=CFG['out_glb'], export_format='GLB', use_selection=True,
                              export_animations=True, export_animation_mode='NLA_TRACKS', export_force_sampling=True,
                              export_frame_range=False, export_skins=True, export_def_bones=False, export_optimize_animation_size=False)
if CFG.get('out_fbx'):
    bpy.ops.export_scene.fbx(filepath=CFG['out_fbx'], use_selection=True, object_types={'ARMATURE'}, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y', add_leaf_bones=False,
                             primary_bone_axis='Y', secondary_bone_axis='X', armature_nodetype='NULL',
                             bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False,
                             bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0, bake_space_transform=False)
json.dump(report, open(CFG['report'], 'w'), ensure_ascii=False, indent=1)
print('BITTI', len(made), 'klip,', len(report['atlanan']), 'atlandı')

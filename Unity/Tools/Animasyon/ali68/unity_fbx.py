# (129) Ali'nin koşu ve yana gidiş kayıtlarını (oyundaki klip66.js) Unity'nin okuyacağı SC_AnimAli.fbx + rapora çevirir.
# Yana gidişte kollar koşu kaydından gelir (silahsız el); silahlıyken kolları Animator'ın üst gövde katmanı ve el IK'sı yönetir.
# kullanım: python -I unity_fbx.py klip66.js kosuklip.js Kaynak/Erkek_hedef.glb cikti_klasoru     (python: bpy kurulu Blender Python'u)
import bpy, sys, json, re, base64, struct, os, tempfile
import numpy as np
KL, KM, GLB, CIK = sys.argv[1:5]; OLC = 1.8387; FPS = 60
KLIP = json.loads(re.search(r'KLIP66 = (\{.*\})', open(KL).read(), re.S)[1])
m = re.search(r'KEMIK = (\[.*?\])', open(KM).read(), re.S)[1]; KEMIK = json.loads(m.replace("'", '"'))
AD = {'Ali_Run_F': 'Ali_Kos', 'Ali_Sprint_F': 'Ali_Depar', 'Ali_Walk_L': 'Ali_Sol', 'Ali_Jog_L': 'Ali_SolO', 'Ali_Run_L': 'Ali_SolK', 'Ali_Walk_R': 'Ali_Sag', 'Ali_Jog_R': 'Ali_SagO', 'Ali_Run_R': 'Ali_SagK'}
KOL = [b for b in KEMIK if re.search(r'_(Shoulder|UpperArm|LowerArm|Hand)$', b)]
i16 = lambda s: np.frombuffer(base64.b64decode(s), '<i2').astype(float)
def yonle(q):
    q = q / np.linalg.norm(q, axis=1, keepdims=True)
    for i in range(1, len(q)):
        if (q[i] * q[i - 1]).sum() < 0: q[i] = -q[i]
    return q
def slerp(a, b, t):
    d = (a * b).sum(); b = -b if d < 0 else b; d = min(1, abs(d)); o = np.arccos(d)
    return b if o < 1e-5 else (np.sin((1 - t) * o) * a + np.sin(t * o) * b) / np.sin(o)
def oku(ad):
    c = KLIP[ad]; Q = i16(c['q']).reshape(len(KEMIK), c['k'], 4); return c, {n: yonle(Q[i]) for i, n in enumerate(KEMIK)}, i16(c['p']).reshape(c['k'], 3) / 30000
_, KOS, _ = oku('Ali_Kos'); KOLLAR = {}
for n in KOL: o = KOS[n].mean(0); o /= np.linalg.norm(o); KOLLAR[n] = yonle(np.stack([slerp(o, q, .6) for q in KOS[n]]))
b = open(GLB, 'rb').read(); n0 = struct.unpack('<I', b[12:16])[0]; J = json.loads(b[20:20 + n0]); BIN = bytearray(b[20 + n0 + 8:]); NO = {n.get('name'): i for i, n in enumerate(J['nodes'])}
def ekle(a, tip):
    a = np.asarray(a, '<f4'); a = a.reshape(len(a), -1)
    while len(BIN) % 4: BIN.append(0)
    J['bufferViews'].append(dict(buffer=0, byteOffset=len(BIN), byteLength=a.nbytes)); BIN.extend(a.tobytes())
    J['accessors'].append(dict(bufferView=len(J['bufferViews']) - 1, componentType=5126, count=len(a), type=tip, min=a.min(0).tolist(), max=a.max(0).tolist())); return len(J['accessors']) - 1
J['animations'] = []; RAP = []
for ad, kay in AD.items():
    c, Q, p = oku(kay); kare = round(c['s'] * FPS); s = kare / FPS; hiz = c['v'] * OLC * c['s'] / s   # süre tam kareye yuvarlanır, hız aynı oranda düzelir
    if ad[-1] in 'LR': Q = {**Q, **KOLLAR}
    t = ekle(np.arange(c['k'] + 1) * s / c['k'], 'SCALAR'); an = dict(name=ad, samplers=[], channels=[])
    def iz(kemik, yol, v, tt=t):
        an['samplers'].append(dict(input=tt, output=ekle(v, 'VEC4' if yol == 'rotation' else 'VEC3'), interpolation='LINEAR')); an['channels'].append(dict(sampler=len(an['samplers']) - 1, target=dict(node=NO[kemik], path=yol)))
    for n, q in Q.items(): e = q[0] if (q[0] * q[-1]).sum() >= 0 else -q[0]; iz(n, 'rotation', np.concatenate([q, [e]]))
    iz('Hips', 'translation', np.concatenate([p, p[:1]]))
    t2 = ekle(np.array([0, s]), 'SCALAR')
    for n, q in KLIP['Ali_Kos']['f'].items(): iz(n, 'rotation', np.array([q, q]), t2)
    J['animations'].append(an); RAP.append(dict(ad=ad, kaynak='Mixamo (kullanıcının kendi hesabıyla indirdiği Running / Strafe)', cekim=kay, dongu=True, sure_sn=round(s, 4), kare=kare, yerinde=True, dogal_hiz_m_sn=0.0, ayak_hizi_m_sn=round(hiz, 3)))
J['buffers'][0]['byteLength'] = len(BIN); js = json.dumps(J).encode(); js += b' ' * (-len(js) % 4)
while len(BIN) % 4: BIN.append(0)
g = os.path.join(tempfile.mkdtemp(), 'ali.glb'); open(g, 'wb').write(struct.pack('<4sII', b'glTF', 2, 28 + len(js) + len(BIN)) + struct.pack('<I4s', len(js), b'JSON') + js + struct.pack('<I4s', len(BIN), b'BIN\0') + bytes(BIN))
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps = FPS; bpy.ops.import_scene.gltf(filepath=g)
T = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
for o in list(bpy.data.objects):
    if o.type != 'ARMATURE': bpy.data.objects.remove(o)
print([(a.name, tuple(a.frame_range)) for a in bpy.data.actions])
# aktarma öncesi başvuru: her klipte 4 karede kemiklerin dünya yeri (denetim için)
def ornek(T, act, fr):
    T.animation_data.action = act
    if hasattr(act, 'slots') and len(act.slots): T.animation_data.action_slot = act.slots[0]
    r = {}
    for f in fr: bpy.context.scene.frame_set(int(f)); bpy.context.view_layer.update(); r[f] = {x.name: np.array(T.matrix_world @ x.head) for x in T.pose.bones}
    return r
for tr in T.animation_data.nla_tracks: tr.mute = True
KA = {a.name.split('_Armature')[0]: a for a in bpy.data.actions}; BAS = {k: ornek(T, a, np.linspace(*a.frame_range, 5).round()) for k, a in KA.items()}; ilk = {k: a.frame_range[0] for k, a in KA.items()}
T.animation_data.action = None; bpy.ops.object.select_all(action='DESELECT'); T.select_set(True); bpy.context.view_layer.objects.active = T; os.makedirs(CIK, exist_ok=True); F = os.path.join(CIK, 'SC_AnimAli.fbx')
bpy.ops.export_scene.fbx(filepath=F, use_selection=True, object_types={'ARMATURE'}, apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y', add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', armature_nodetype='NULL',
    bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0, bake_space_transform=False)
json.dump(dict(klipler=RAP), open(os.path.join(CIK, 'SC_AnimAli_rapor.json'), 'w'), ensure_ascii=False, indent=1)
# geri okuma: FBX'teki her klip kaynakla aynı mı?
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps = FPS; bpy.ops.import_scene.fbx(filepath=F); T = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); T.animation_data_create()
print('FBX klipleri', [a.name for a in bpy.data.actions]); kotu = 0
for a in bpy.data.actions:
    k = a.name.split('|')[-1] if a.name.split('|')[-1] in BAS else a.name.split('|')[1]; o0 = ilk[k]; R = ornek(T, a, [f - o0 + a.frame_range[0] for f in BAS[k]]); en = max(np.linalg.norm(R[f - o0 + a.frame_range[0]][n] - BAS[k][f][n]) for f in BAS[k] for n in BAS[k][f] if n in T.pose.bones); kotu = max(kotu, en); print(k, 'kare', tuple(a.frame_range), 'en büyük sapma', round(float(en), 5))
print('TAMAM' if kotu < .002 and len(bpy.data.actions) == len(AD) else 'KALDI', [(r['ad'], r['sure_sn'], r['ayak_hizi_m_sn']) for r in RAP])

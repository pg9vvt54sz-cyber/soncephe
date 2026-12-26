# (71) Ali'nin engel aşma ve tırmanma kayıtlarını (oyundaki aliTirVeri.js) Unity'nin Humanoid olarak okuyacağı SC_AliTirman.fbx + rapora çevirir; kökün yolunu AliClimbPath.cs olarak yazar.
# kullanım: python -I unity_fbx71.py aliTirVeri.js kosuklip.js Kaynak/Erkek_hedef.glb cikti_klasoru AliClimbPath.cs     (python: bpy kurulu Blender Python'u)
import bpy, sys, json, re, base64, struct, os, tempfile
import numpy as np
VERI, KM, GLB, CIK, CS = sys.argv[1:6]; FPS = 30
s0 = open(VERI).read(); al = lambda ad: json.JSONDecoder().raw_decode(s0[re.search(ad + r'\s*=\s*', s0).end():])[0]
KLIP, TABLO = al('TIRKLIP'), al('TABLO'); m = re.search(r'KEMIK = (\[.*?\])', open(KM).read(), re.S)[1]; KEMIK = json.loads(m.replace("'", '"'))
AD = {'Ali_Climb_Vault': ('Ali_Atla', 'Vault Over Box.fbx'), 'Ali_Climb_Onto': ('Ali_Cik', 'Braced Hang To Crouch.fbx'), 'Ali_Climb_Wall': ('Ali_Tirman', 'Climbing.fbx')}
i16 = lambda s: np.frombuffer(base64.b64decode(s), '<i2').astype(float)
def yonle(q):
    q = q / np.linalg.norm(q, axis=1, keepdims=True)
    for i in range(1, len(q)):
        if (q[i] * q[i - 1]).sum() < 0: q[i] = -q[i]
    return q
b = open(GLB, 'rb').read(); n0 = struct.unpack('<I', b[12:16])[0]; J = json.loads(b[20:20 + n0]); BIN = bytearray(b[20 + n0 + 8:]); NO = {n.get('name'): i for i, n in enumerate(J['nodes'])}
def ekle(a, tip):
    a = np.asarray(a, '<f4'); a = a.reshape(len(a), -1)
    while len(BIN) % 4: BIN.append(0)
    J['bufferViews'].append(dict(buffer=0, byteOffset=len(BIN), byteLength=a.nbytes)); BIN.extend(a.tobytes())
    J['accessors'].append(dict(bufferView=len(J['bufferViews']) - 1, componentType=5126, count=len(a), type=tip, min=a.min(0).tolist(), max=a.max(0).tolist())); return len(J['accessors']) - 1
J['animations'] = []; RAP = []
for ad, (kay, dosya) in AD.items():
    c = KLIP[kay]; k = c['k']; Q = i16(c['q']).reshape(len(KEMIK), k, 4); p = i16(c['p']).reshape(k, 3) / 30000; s = (k - 1) / FPS
    t = ekle(np.arange(k) / FPS, 'SCALAR'); an = dict(name=ad, samplers=[], channels=[])
    def iz(kemik, yol, v, tt=t):
        an['samplers'].append(dict(input=tt, output=ekle(v, 'VEC4' if yol == 'rotation' else 'VEC3'), interpolation='LINEAR')); an['channels'].append(dict(sampler=len(an['samplers']) - 1, target=dict(node=NO[kemik], path=yol)))
    for i, n in enumerate(KEMIK): iz(n, 'rotation', yonle(Q[i]))
    iz('Hips', 'translation', p); t2 = ekle(np.array([0, s]), 'SCALAR')
    for n, q in (c.get('f') or {}).items(): iz(n, 'rotation', np.array([q, q]), t2)
    J['animations'].append(an); RAP.append(dict(ad=ad, kaynak=dosya, cekim=kay, dongu=False, sure_sn=round(s, 4), kare=k - 1, yerinde=True, dogal_hiz_m_sn=0.0, ayak_hizi_m_sn=0.0))
J['buffers'][0]['byteLength'] = len(BIN); js = json.dumps(J).encode(); js += b' ' * (-len(js) % 4)
while len(BIN) % 4: BIN.append(0)
g = os.path.join(tempfile.mkdtemp(), 'ali.glb'); open(g, 'wb').write(struct.pack('<4sII', b'glTF', 2, 28 + len(js) + len(BIN)) + struct.pack('<I4s', len(js), b'JSON') + js + struct.pack('<I4s', len(BIN), b'BIN\0') + bytes(BIN))
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps = FPS; bpy.ops.import_scene.gltf(filepath=g)
T = next(o for o in bpy.data.objects if o.type == 'ARMATURE')
for o in list(bpy.data.objects):
    if o.type != 'ARMATURE': bpy.data.objects.remove(o)
def ornek(T, act, fr):
    T.animation_data.action = act
    if hasattr(act, 'slots') and len(act.slots): T.animation_data.action_slot = act.slots[0]
    r = {}
    for f in fr: bpy.context.scene.frame_set(int(f)); bpy.context.view_layer.update(); r[f] = {x.name: np.array(T.matrix_world @ x.head) for x in T.pose.bones}
    return r
for tr in T.animation_data.nla_tracks: tr.mute = True
KA = {a.name.split('_Armature')[0]: a for a in bpy.data.actions}; BAS = {k: ornek(T, a, np.linspace(*a.frame_range, 7).round()) for k, a in KA.items()}; ilk = {k: a.frame_range[0] for k, a in KA.items()}
T.animation_data.action = None; bpy.ops.object.select_all(action='DESELECT'); T.select_set(True); bpy.context.view_layer.objects.active = T; os.makedirs(CIK, exist_ok=True); F = os.path.join(CIK, 'SC_AliTirman.fbx')
bpy.ops.export_scene.fbx(filepath=F, use_selection=True, object_types={'ARMATURE'}, apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y', add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', armature_nodetype='NULL',
    bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, bake_anim_simplify_factor=0.0, bake_space_transform=False)
json.dump(dict(klipler=RAP), open(os.path.join(CIK, 'SC_AliTirman_rapor.json'), 'w'), ensure_ascii=False, indent=1)
# kökün yolu: C# tablosu
sayi = lambda L: ', '.join(f'{x:g}f' for x in L)
o = ['// Tools/Animasyon/ali71/unity_fbx71.py üretir, elle değiştirmeyin.', 'namespace SonCephe.Character', '{', '    /// <summary>Tırmanma kayıtlarında kökün engele göre yolu (30 kare/sn). Z: engelin yüzüne uzaklık (m, içeri +), Y: başlangıç zemininden yükseklik (m), Top: kaydın kendi engel yüksekliği.</summary>', '    public static partial class AliClimbPath', '    {']
for ad, (kay, _) in AD.items():
    t = TABLO[kay]; n = ad.split('_')[-1]
    o += [f'        static readonly Table {n} = new Table({t["ust"]:g}f,', f'            new[] {{ {sayi(t["z"])} }},', f'            new[] {{ {sayi(t["y"])} }},', '            new[] { ' + ', '.join(f'new Contact({"true" if e[0] > 0 else "false"}, {e[1] - t["a"]:g}f, {e[2] - t["a"]:g}f, {-e[3]:g}f, {e[4]:g}f, {e[5]:g}f)' for e in t['el']) + ' });']
open(CS, 'w').write('\n'.join(o + ['    }', '}', '']))
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps = FPS; bpy.ops.import_scene.fbx(filepath=F); T = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); T.animation_data_create(); kotu = 0
for a in bpy.data.actions:
    k = next(x for x in a.name.split('|') if x in BAS); o0 = ilk[k]; R = ornek(T, a, [f - o0 + a.frame_range[0] for f in BAS[k]]); en = max(np.linalg.norm(R[f - o0 + a.frame_range[0]][n] - BAS[k][f][n]) for f in BAS[k] for n in BAS[k][f] if n in T.pose.bones); kotu = max(kotu, en); print(k, 'kare', tuple(a.frame_range), 'en büyük sapma (m)', round(float(en), 6))
print('TAMAM' if kotu < .002 and len(bpy.data.actions) == len(AD) else 'KALDI', [(r['ad'], r['sure_sn']) for r in RAP])

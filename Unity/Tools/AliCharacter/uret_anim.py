# Ali.fbx (gerçek model + dokular) ve kategori kategori animasyon FBX'leri üretir, geri okuyup kaynakla karşılaştırır.
# kullanım: python -B uret_anim.py klip.json Ali.glb Unity/Assets/AliCharacter [Model | kategori ...]   (kategoriler ayrı süreçlerde aynı anda çalıştırılabilir)
import bpy, sys, os, json, struct, tempfile
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from klipler import *
KJ, GLB, CIK = sys.argv[1:4]; SEC = sys.argv[4:]; I = Iskelet(GLB); H = kur(I, json.load(open(KJ)))
AYAR = dict(object_types={'ARMATURE', 'MESH'}, use_selection=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y', add_leaf_bones=False, primary_bone_axis='Y', secondary_bone_axis='X', armature_nodetype='NULL', bake_space_transform=False)
def glb_yaz(klipler): # klipleri GLB'ye koy
    J = json.loads(json.dumps(I.J)); B = bytearray(I.BIN); J['animations'] = []
    def ekle(a, tip):
        a = np.asarray(a, '<f4'); a = a.reshape(len(a), -1); B.extend(b'\0' * (-len(B) % 4)); J['bufferViews'].append(dict(buffer=0, byteOffset=len(B), byteLength=a.nbytes)); B.extend(a.tobytes())
        J['accessors'].append(dict(bufferView=len(J['bufferViews']) - 1, componentType=5126, count=len(a), type=tip, min=a.min(0).tolist(), max=a.max(0).tolist())); return len(J['accessors']) - 1
    for ad, k in klipler.items():
        n = k.K + (1 if k.dongu else 0); t = ekle(np.arange(n) / FPS, 'SCALAR'); an = dict(name=ad, samplers=[], channels=[])
        def iz(kem, yol, v): an['samplers'].append(dict(input=t, output=ekle(v, 'VEC4' if yol == 'rotation' else 'VEC3'), interpolation='LINEAR')); an['channels'].append(dict(sampler=len(an['samplers']) - 1, target=dict(node=I.no[kem], path=yol)))
        for b, q in k.Q.items():
            q = q.as_quat(); q = np.concatenate([q, q[:1]]) if k.dongu else q.copy()
            for i in range(1, n):
                if q[i] @ q[i - 1] < 0: q[i] = -q[i]
            iz(b, 'rotation', q)
        iz('Hips', 'translation', np.concatenate([k.h, k.h[:1]]) if k.dongu else k.h); J['animations'].append(an)
    B.extend(b'\0' * (-len(B) % 4)); J['buffers'][0]['byteLength'] = len(B); js = json.dumps(J).encode(); js += b' ' * (-len(js) % 4); g = os.path.join(tempfile.mkdtemp(), 'a.glb')
    open(g, 'wb').write(struct.pack('<4sII', b'glTF', 2, 28 + len(js) + len(B)) + struct.pack('<I4s', len(js), b'JSON') + js + struct.pack('<I4s', len(B), b'BIN\0') + bytes(B)); return g
def ac(g): bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.render.fps = FPS; (bpy.ops.import_scene.gltf if g.endswith('glb') else bpy.ops.import_scene.fbx)(filepath=g); return next(o for o in bpy.data.objects if o.type == 'ARMATURE')
def sec(L): bpy.ops.object.select_all(action='DESELECT'); [o.select_set(True) for o in L]; bpy.context.view_layer.objects.active = L[0]
def ornek(T, act, fr):
    T.animation_data.action = act
    if len(getattr(act, 'slots', [])): T.animation_data.action_slot = act.slots[0]
    r = []
    for f in fr: bpy.context.scene.frame_set(int(f)); bpy.context.view_layer.update(); r.append({x.name: np.array(T.matrix_world @ x.head) for x in T.pose.bones})
    return r
if not SEC or 'Model' in SEC:
    T = ac(glb_yaz({})); ag = [o for o in bpy.data.objects if o.type == 'MESH' and any(m.type == 'ARMATURE' for m in o.modifiers)]; M = os.path.join(CIK, 'Models'); os.makedirs(M, exist_ok=True); os.makedirs(os.path.join(CIK, 'Materials'), exist_ok=True)
    for im in bpy.data.images: print('doku', im.name, tuple(im.size), im.file_format)
    for im in I.J['images']: v = I.J['bufferViews'][im['bufferView']]; o = v.get('byteOffset', 0); open(os.path.join(CIK, 'Materials', ('T_' + im.get('name', 'Ali')) + ('.jpg' if 'jpeg' in im['mimeType'] else '.png')), 'wb').write(I.BIN[o:o + v['byteLength']])
    for o in ag: o.name = 'Ali_Govde'; print('ağ', o.name, len(o.data.polygons), 'yüz')
    sec([T] + ag); bpy.ops.export_scene.fbx(filepath=os.path.join(M, 'Ali.fbx'), bake_anim=False, mesh_smooth_type='FACE', path_mode='STRIP', **AYAR)
en_ = 0; RAP = []
for kat, K in H.items():
    RAP += [dict(ad=n, kategori=kat, dosya=f'Animations/{kat}/Ali_{kat}.fbx', dongu=bool(k.dongu), sure=round(k.sure, 4), hiz=round(k.v, 3), kaynak=k.kay) for n, k in K.items()]
    if SEC and kat not in SEC: continue
    T = ac(glb_yaz(K)); [bpy.data.objects.remove(o) for o in list(bpy.data.objects) if o.type != 'ARMATURE']
    for tr in T.animation_data.nla_tracks: tr.mute = True
    A = {next(n for n in sorted(K, key=len, reverse=True) if a.name.startswith(n)): a for a in bpy.data.actions}; assert len(A) == len(K), (kat, set(K) - set(A)); BAS = {}
    for n, a in A.items(): a.name = n; f0, f1 = a.frame_range; fr = np.linspace(f0, f1, 3).round(); BAS[n] = (fr - f0, ornek(T, a, fr))
    T.animation_data.action = None; sec([T]); D = os.path.join(CIK, 'Animations', kat); os.makedirs(D, exist_ok=True); F = os.path.join(D, f'Ali_{kat}.fbx')
    bpy.ops.export_scene.fbx(filepath=F, bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True, bake_anim_simplify_factor=.02, **{**AYAR, 'object_types': {'ARMATURE'}})
    T = ac(F); T.animation_data_create(); kotu = 0; assert len(bpy.data.actions) == len(K)
    for a in bpy.data.actions: n = next(x for x in a.name.split('|') if x in BAS); fr, B0 = BAS[n]; R = ornek(T, a, fr + a.frame_range[0]); kotu = max(kotu, max(np.linalg.norm(x[b] - y[b]) for x, y in zip(R, B0) for b in y))
    print(kat, len(K), 'klip', os.path.getsize(F) // 1024, 'KB, sapma', round(float(kotu), 5), flush=True); en_ = max(en_, kotu)
json.dump(dict(aciklama='sure: sn, hiz: ayağın kaymadığı yer hızı (m/sn, 1.80 m Ali)', klipler=RAP), open(os.path.join(CIK, 'Animations', 'klipler.json'), 'w'), ensure_ascii=False, indent=0) if not SEC or 'Model' in SEC else None; print('TAMAM' if en_ < .002 else 'KALDI', SEC)

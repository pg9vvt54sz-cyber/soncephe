"""Üretilen takımı (uret.py önbelleği) Blender kaynağı ve FBX olarak yazar: bölge başına bir .blend (bütün LOD'lar, malzemeler, çarpışma kutuları) ve bir .fbx (LOD'lar). python blend_yaz.py <scratch>
Oyun bu dosyaları okumaz; web ve Unity aynı ikili takımı (web/harita/c1915/kit.bin) kullanır. Dosyalar elle düzenlemek ve başka yerde açmak içindir."""
import sys, os, pickle, importlib, math, numpy as np, bpy
D = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, D); ONB = sys.argv[1] + '/kit_onbellek'; CIK = D + '/cikti'; os.makedirs(CIK, exist_ok=True); DOK = os.path.normpath(D + '/../../web/harita/c1915')
MOD = ['m_ortak', 'm_koy', 'm_kale', 'm_iskele', 'm_kopru', 'm_meydan', 'm_siper', 'm_doga', 'm_sehir', 'm_gemi']; KAT = ['blok', 'moloz', 'siva', 'kiremit', 'tahta', 'kalas', 'parke', 'doseme', 'pas', 'demir', 'cuval', 'branda', 'kaya', 'saz', 'kabuk', 'atlas']
AD = {'m_ortak': '0_ortak', 'm_koy': '1_harabe_koy', 'm_siper': '2-3_krater_ve_camlik', 'm_iskele': '4_ates_iskelesi', 'm_kopru': '5_tas_kopru', 'm_kale': '6_bogaz_kalesi', 'm_meydan': '7_hava_meydani', 'm_doga': '8_doga', 'm_sehir': '9_canakkale_sehri', 'm_gemi': '10_gemi_ve_silahlar'}
def malzeme(i):
    m = bpy.data.materials.new('sc15_' + (KAT[i] if i < len(KAT) else 'yaprak')); m.use_nodes = True; n, l = m.node_tree.nodes, m.node_tree.links; b = n['Principled BSDF']; t = n.new('ShaderNodeTexImage'); vc = n.new('ShaderNodeVertexColor'); vc.layer_name = 'renk'
    if i < 16:
        t.image = bpy.data.images.load(f'{DOK}/d{i:02d}.jpg'); k = n.new('ShaderNodeMix'); k.data_type = 'RGBA'; k.blend_type = 'MULTIPLY'; k.inputs[0].default_value = 1; l.new(t.outputs[0], k.inputs[6]); l.new(vc.outputs[0], k.inputs[7]); l.new(k.outputs[2], b.inputs['Base Color'])
        # n dokusu: kırmızı ve yeşil normal, mavi pürüzlülük (oyun da böyle okur)
        q = n.new('ShaderNodeTexImage'); q.image = bpy.data.images.load(f'{DOK}/n{i:02d}.jpg'); q.image.colorspace_settings.name = 'Non-Color'; s = n.new('ShaderNodeSeparateColor'); c = n.new('ShaderNodeCombineColor'); c.inputs[2].default_value = 1; nm = n.new('ShaderNodeNormalMap'); l.new(q.outputs[0], s.inputs[0]); l.new(s.outputs[0], c.inputs[0]); l.new(s.outputs[1], c.inputs[1]); l.new(c.outputs[0], nm.inputs['Color']); l.new(nm.outputs[0], b.inputs['Normal']); l.new(s.outputs[2], b.inputs['Roughness'])
    else: t.image = bpy.data.images.load(f'{DOK}/yaprak.png'); l.new(t.outputs[0], b.inputs['Base Color']); l.new(t.outputs[1], b.inputs['Alpha'])
    return m
top = 0
for mod in MOD:
    bpy.ops.wm.read_factory_settings(use_empty=True); S = bpy.context.scene; S.unit_settings.system = 'METRIC'; MZ = [malzeme(i) for i in range(17)]; X = 0
    for ad in importlib.import_module(mod).MODEL:
        fn = f'{ONB}/{ad}.pkl'
        if not os.path.exists(fn): continue
        L, meta = pickle.load(open(fn, 'rb')); C = bpy.data.collections.new(ad); S.collection.children.link(C); yc = max(1.5, float(np.abs(L[0]['P'][:, [0, 2]]).max())); X += yc
        for d, A in enumerate(L):
            P, N, I, K, U, R = A['P'], A['N'], A['I'], A['K'], A['U'], A['C']; kul = sorted(set(K[I[:, 0]].tolist())); me = bpy.data.meshes.new(f'{ad}_LOD{d}'); me.from_pydata(np.column_stack([P[:, 0], -P[:, 2], P[:, 1]]).tolist(), [], I.tolist())
            [me.materials.append(MZ[q]) for q in kul]; ix = {q: e for e, q in enumerate(kul)}; lv = np.empty(len(me.loops), np.int32); me.loops.foreach_get('vertex_index', lv); me.polygons.foreach_set('material_index', np.array([ix[q] for q in K[I[:, 0]].tolist()], np.int32)); uv = me.uv_layers.new(name='UV'); uv.data.foreach_set('uv', U[lv].astype(np.float32).reshape(-1)); rn = me.color_attributes.new('renk', 'BYTE_COLOR', 'POINT'); rn.data.foreach_set('color', np.column_stack([np.clip(R, 0, 1), np.ones(len(R))]).astype(np.float32).reshape(-1)); me.polygons.foreach_set('use_smooth', np.ones(len(me.polygons), bool)); me.normals_split_custom_set_from_vertices(np.column_stack([N[:, 0], -N[:, 2], N[:, 1]]).tolist())
            o = bpy.data.objects.new(f'{ad}_LOD{d}', me); C.objects.link(o); o.location = (X, 0, 0); o.hide_viewport = o.hide_render = d > 0; top += 1
        for j, b in enumerate(meta['B']): # çarpışma kutuları: tel kafes boş nesne
            e = bpy.data.objects.new(f'{ad}_kutu{j}', None); e.empty_display_type = 'CUBE'; e.empty_display_size = 1; C.objects.link(e); e.location = (X + (b[0] + b[1]) / 2, -(b[4] + b[5]) / 2, (b[2] + b[3]) / 2); e.scale = ((b[1] - b[0]) / 2, (b[5] - b[4]) / 2, (b[3] - b[2]) / 2); e.hide_viewport = True
        X += yc + 2
    bl = f'{CIK}/{AD[mod]}.blend'; bpy.ops.wm.save_as_mainfile(filepath=bl, compress=True); bpy.ops.file.make_paths_relative(); bpy.ops.wm.save_as_mainfile(filepath=bl, compress=True)
    for o in S.objects: o.hide_viewport = False; o.select_set(o.type == 'MESH')
    for o in S.objects:
        if o.type == 'MESH': o.location = (0, 0, 0)
    bpy.ops.export_scene.fbx(filepath=f'{CIK}/{AD[mod]}.fbx', use_selection=True, apply_unit_scale=True, apply_scale_options='FBX_SCALE_UNITS', axis_forward='-Z', axis_up='Y', mesh_smooth_type='OFF', colors_type='LINEAR', path_mode='STRIP', bake_anim=False, add_leaf_bones=False)
    print(AD[mod], os.path.getsize(bl) >> 10, 'KB', os.path.getsize(bl[:-5] + 'fbx') >> 10, 'KB')
print('ağ', top); [os.remove(f'{CIK}/{f}') for f in os.listdir(CIK) if f.endswith('.blend1')]

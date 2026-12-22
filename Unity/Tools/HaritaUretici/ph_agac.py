# SON CEPHE - Poly Haven (CC0) film kalitesindeki ağaçlardan (1-8 M üçgen) MELEZ OYUN AĞACI kiti.
#   gövde   : gerçek geometri (gövde malzemesinin yüzleri -> kaynak -> üçgen azaltma -> yeni UV -> kabuk dokusu yüksek modelden PİŞİRİLİR;
#             göz hizasındaki alt gövde karonun büyük payını alır)
#   taç     : dal+yaprak Cycles ile ortografik, saydam zeminli çizilir (yumuşak gökyüzü ışığı pişmiş) -> alfa-testli KARTLAR:
#             taç merkezinden geçen 3 dikey kart (her biri taçın kendi düzlemine yakın DİLİMİNİ gösterir) + üstten çizilmiş
#             "çadır" biçimli yatay kart(lar): çatıdan/alttan bakınca ağaç kaybolmaz
#   normal  : kart normal haritası = küresel "taç" normali + çizilmiş ayrıntı -> oyun ışığında kartlar değil HACİM okunur
#             (three.js çift yüzlü malzemede teğet uzayı iki yüzde de dünyaya göre doğru kalır)
#   LOD     : LOD0 = ayrıntılı gövde + kartlar, LOD1 = web ile aynı, LOD2 = 2 çapraz dikey kart + çok kaba gövde
# glTF dosyası Blender içe aktarıcısıyla DEĞİL numpy ile okunur (4 M üçgende dakikalar yerine saniyeler).
# Çıktı düzeni ph_kit.py ile AYNI: web/Kit_<Kit>.glb (tek alfa-testli çift yüzlü malzeme, ağaç başına bir mesh),
#   unity/Proplar/<ad>.fbx (<ad>_LOD0/_LOD1/_LOD2), unity/Textures/PH_<Kit>_BaseColor.png(RGBA)/_Normal.png/_MetallicSmoothness.png,
#   kit_<Kit>.json, onizleme/
# kullanım (ağaç başına AYRI süreç önerilir; bellek):
#   python -I ph_agac.py -- hazirla <kit.json> <kaynak_klasör> <önbellek_klasör> <ad> [ad ...]   (ağaç başına dakikalar; önbelleğe yazar)
#       (ad listesine "govde" eklenirse yalnız gövde yeniden pişirilir, kart çizimleri korunur: saniyeler)
#   python -I ph_agac.py -- kit     <kit.json> <önbellek_klasör> <çıktı_klasör>                  (saniyeler; atlas + meshler + dışa aktarım)
# kit.json:
#   {"kit": "Agac", "atlas": 2048, "models": [
#     {"ad": "PH_Agac_Jakaranda", "slug": "jacaranda_tree", "nesne": "…_LOD0" (birden çok ağaç varsa), "yukseklik": 11.0,
#      "govde": ["trunk"],  "yaprak": ["leaves", "twig"]      (malzeme adı düzenli ifadeleri; kalan her şey "dal" sayılır)
#      "kuru": false        (true: yapraklar çizilmez -> çıplak ağaç),  "yanik": 0.0..1.0 (kit aşamasında kabuk/dal karartılır)
#      "yan": [0, 60, 120]  (dikey kartların açıları),  "dilim": 0.7 (kartın gösterdiği derinlik dilimi; 1 = bütün taç)
#      "kabuk": 256         (kabuk karosu 2*kabuk x kabuk piksel),  "tri": [web_govde, lod0_govde],
#      "tepe": [{"z": 0.5, "olcek": 1.0, "cadir": 0.34}]  (yatay kartlar: kenar yüksekliği (taç oranı), ölçek, tepe yükselmesi)
#      "alfa_kazanc": 1.5, "yogunluk": 1.0 (piksel yoğunluğu çarpanı), "parlak": 1.0, "ornek": 24 }]}
import sys, os, json, math, glob, re, struct, time
import bpy, bmesh
import numpy as np
from mathutils import Vector, Matrix
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
SS = 2          # kartlar bu katla çizilip küçültülür
YAN_PX = 512    # dikey kartın uzun kenarı (SS öncesi)
TEPE_PX = 288   # üst kartın uzun kenarı (SS öncesi)


def log(*a):
    print('[agac]', *a, flush=True)


def only(ob, extra=()):
    for o in bpy.context.view_layer.objects:
        o.select_set(o is ob or o in extra)
    bpy.context.view_layer.objects.active = ob


def tri_count(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


# ------------------------------------------------------------------ glTF (numpy)
def gltf_oku(path, node_name=None):
    g = json.load(open(path, encoding='utf-8')); d = os.path.dirname(path)
    bufs = [np.memmap(os.path.join(d, b['uri']), dtype=np.uint8, mode='r') for b in g['buffers']]
    CT = {5126: np.float32, 5125: np.uint32, 5123: np.uint16, 5121: np.uint8}
    NC = {'SCALAR': 1, 'VEC2': 2, 'VEC3': 3, 'VEC4': 4}

    def acc(i):
        a = g['accessors'][i]; bv = g['bufferViews'][a['bufferView']]
        ct = np.dtype(CT[a['componentType']]); nc = NC[a['type']]; n = a['count']; isz = ct.itemsize * nc
        off = bv.get('byteOffset', 0) + a.get('byteOffset', 0); st = bv.get('byteStride') or isz
        buf = bufs[bv['buffer']]
        if st == isz:
            return np.frombuffer(buf[off: off + n * isz].tobytes(), ct).reshape(n, nc)
        idx = (np.arange(n, dtype=np.int64)[:, None] * st + off + np.arange(isz)[None, :])
        return np.frombuffer(buf[idx].tobytes(), ct).reshape(n, nc)

    def img(texref):
        if not texref:
            return None
        return os.path.join(d, g['images'][g['textures'][texref['index']]['source']]['uri'])

    nodes = [n for n in g['nodes'] if 'mesh' in n]
    if node_name:
        nodes = [n for n in nodes if n.get('name') == node_name]
    assert len(nodes) == 1, [n.get('name') for n in g['nodes'] if 'mesh' in n]
    prims = []
    for p in g['meshes'][nodes[0]['mesh']]['primitives']:
        m = g['materials'][p['material']]
        P = acc(p['attributes']['POSITION']).astype(np.float32); UV = acc(p['attributes']['TEXCOORD_0']).astype(np.float32)
        I = acc(p['indices']).reshape(-1, 3).astype(np.int32)
        prims.append(dict(mat=m['name'], P=P, UV=UV, I=I, diff=img(m.get('pbrMetallicRoughness', {}).get('baseColorTexture')),
                          nor=img(m.get('normalTexture'))))
    # tek dizi: Blender eksenleri (x, -z, y), UV v ters
    names = []; Vs = []; Fs = []; UVs = []; MI = []; tex = []; base = 0
    for k, p in enumerate(prims):
        P = p['P']; Vs.append(np.stack([P[:, 0], -P[:, 2], P[:, 1]], 1)); Fs.append(p['I'] + base); base += len(P)
        uv = p['UV'][p['I']].copy(); uv[..., 1] = 1.0 - uv[..., 1]; UVs.append(uv)
        MI.append(np.full(len(p['I']), k, np.int32)); names.append(p['mat']); tex.append((p['diff'], p['nor']))
    return np.vstack(Vs), np.vstack(Fs), np.concatenate(UVs), np.concatenate(MI), names, tex


def mesh_yap(name, V, F, uvc=None, link=True):
    """numpy -> Blender mesh (üçgen). uvc: (nf,3,2) ya da None."""
    n = len(F); me = bpy.data.meshes.new(name)
    me.vertices.add(len(V)); me.vertices.foreach_set('co', np.ascontiguousarray(V, np.float32).ravel())
    me.loops.add(n * 3); me.loops.foreach_set('vertex_index', np.ascontiguousarray(F, np.int32).ravel())
    me.polygons.add(n); me.polygons.foreach_set('loop_start', np.arange(0, n * 3, 3, dtype=np.int32))
    try:
        me.polygons.foreach_set('loop_total', np.full(n, 3, np.int32))
    except Exception:
        pass
    if uvc is not None:
        ul = me.uv_layers.new(name='UVMap'); ul.data.foreach_set('uv', np.ascontiguousarray(uvc, np.float32).ravel())
    me.update(calc_edges=True)
    ob = bpy.data.objects.new(name, me)
    if link:
        bpy.context.scene.collection.objects.link(ob)
    return ob


def alt_mesh(name, V, F, uvc, mi, mask, mats, weld=False):
    f = F[mask]; used, inv = np.unique(f, return_inverse=True)
    v = V[used]; f2 = inv.reshape(-1, 3).astype(np.int32)
    if weld:
        q = np.round(v / 2e-5).astype(np.int64)
        _, first, inv2 = np.unique(q, axis=0, return_index=True, return_inverse=True)
        v = v[first]; f2 = inv2.reshape(-1)[f2].astype(np.int32)
        ok = (f2[:, 0] != f2[:, 1]) & (f2[:, 1] != f2[:, 2]) & (f2[:, 0] != f2[:, 2])
        # aynı üç köşeyi kullanan yinelenen yüzler (bazı kaynaklarda gövde çift kabuk: her kenarda 4 yüz -> üçgen azaltma hiç çalışmaz)
        _, first = np.unique(np.sort(f2, 1), axis=0, return_index=True)
        tek = np.zeros(len(f2), bool); tek[first] = True
        if (ok & ~tek).any():
            log(name, 'yinelenen yüz atıldı:', int((ok & ~tek).sum()))
        ok &= tek
        # yön: imzalı hacim eksi ise sarımı çevir (dışa bakan normal)
        c0 = v.mean(0); a_, b_, c_ = v[f2[ok, 0]] - c0, v[f2[ok, 1]] - c0, v[f2[ok, 2]] - c0
        if float(np.einsum('ij,ij->i', a_, np.cross(b_, c_)).sum()) < 0:
            f2 = f2[:, ::-1].copy(); uvc = uvc.copy(); uvc[mask] = uvc[mask][:, ::-1]; log(name, 'sarım çevrildi')
    else:
        ok = np.ones(len(f2), bool)
    ob = mesh_yap(name, v, f2[ok], uvc[mask][ok])
    me = ob.data; m_ = mi[mask][ok]
    old = sorted(set(m_.tolist())); remap = np.zeros(max(old) + 1, np.int32)
    for k, o in enumerate(old):
        remap[o] = k; me.materials.append(mats[o])
    me.polygons.foreach_set('material_index', remap[m_])
    me.polygons.foreach_set('use_smooth', np.ones(len(m_), bool))
    me.update()
    return ob


def cizim_malzemesi(name, diff, is_leaf, mode_nodes):
    """Kart çizimi için sade malzeme: (yayınık + biraz ışıma) ya da (kamera uzayı normal rengi); yaprak alfası ayrı dosyadan."""
    m = bpy.data.materials.new('R_' + name); m.use_nodes = True
    nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new('ShaderNodeOutputMaterial')
    tc = nt.nodes.new('ShaderNodeTexImage'); tc.image = bpy.data.images.load(diff, check_existing=True)
    dif = nt.nodes.new('ShaderNodeBsdfDiffuse'); nt.links.new(tc.outputs['Color'], dif.inputs['Color'])
    em = nt.nodes.new('ShaderNodeEmission'); nt.links.new(tc.outputs['Color'], em.inputs['Color']); em.inputs['Strength'].default_value = 0.30
    add = nt.nodes.new('ShaderNodeAddShader'); nt.links.new(dif.outputs[0], add.inputs[0]); nt.links.new(em.outputs[0], add.inputs[1])
    geo = nt.nodes.new('ShaderNodeNewGeometry')
    vt = nt.nodes.new('ShaderNodeVectorTransform'); vt.vector_type = 'NORMAL'; vt.convert_from = 'WORLD'; vt.convert_to = 'CAMERA'
    nt.links.new(geo.outputs['Normal'], vt.inputs[0])
    ma = nt.nodes.new('ShaderNodeVectorMath'); ma.operation = 'MULTIPLY_ADD'
    ma.inputs[1].default_value = (0.5, 0.5, -0.5); ma.inputs[2].default_value = (0.5, 0.5, 0.5)   # Cycles kamera uzayında z ileri
    nt.links.new(vt.outputs[0], ma.inputs[0])
    en = nt.nodes.new('ShaderNodeEmission'); nt.links.new(ma.outputs[0], en.inputs['Color'])
    mix = nt.nodes.new('ShaderNodeMixShader'); val = nt.nodes.new('ShaderNodeValue'); val.outputs[0].default_value = 0.0; mode_nodes.append(val)
    nt.links.new(val.outputs[0], mix.inputs[0]); nt.links.new(add.outputs[0], mix.inputs[1]); nt.links.new(en.outputs[0], mix.inputs[2])
    last = mix
    alpha = diff.replace('_diff_', '_alpha_') if is_leaf else None
    if alpha and os.path.exists(alpha):
        ta = nt.nodes.new('ShaderNodeTexImage'); ta.image = bpy.data.images.load(alpha, check_existing=True); ta.image.colorspace_settings.name = 'Non-Color'
        tr = nt.nodes.new('ShaderNodeBsdfTransparent'); mx = nt.nodes.new('ShaderNodeMixShader')
        nt.links.new(ta.outputs['Color'], mx.inputs[0]); nt.links.new(tr.outputs[0], mx.inputs[1]); nt.links.new(last.outputs[0], mx.inputs[2]); last = mx
    elif is_leaf:
        log('UYARI: yaprak alfa haritası yok:', name)
    nt.links.new(last.outputs[0], out.inputs['Surface'])
    return m


def kabuk_malzemesi(name, diff, nor):
    m = bpy.data.materials.new('K_' + name); m.use_nodes = True
    nt = m.node_tree; nt.nodes.clear()
    out = nt.nodes.new('ShaderNodeOutputMaterial'); b = nt.nodes.new('ShaderNodeBsdfPrincipled')
    nt.links.new(b.outputs[0], out.inputs['Surface'])
    tc = nt.nodes.new('ShaderNodeTexImage'); tc.image = bpy.data.images.load(diff, check_existing=True)
    nt.links.new(tc.outputs['Color'], b.inputs['Base Color'])
    if nor and os.path.exists(nor):
        tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = bpy.data.images.load(nor, check_existing=True); tn.image.colorspace_settings.name = 'Non-Color'
        nm = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(tn.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], b.inputs['Normal'])
    return m


def azalt(ob, target):
    n = tri_count(ob)
    if n > target:
        only(ob)
        m = ob.modifiers.new('dec', 'DECIMATE'); m.ratio = max(0.0005, target / n); m.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier='dec')


def iki_bolge_uv(ob, zsplit, f_low):
    """Alt gövde (z < zsplit) karonun sol f_low payına, kalan sağ payına açılır."""
    me = ob.data
    if not me.uv_layers:
        me.uv_layers.new(name='UVMap')
    only(ob)
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.context.tool_settings.mesh_select_mode = (False, False, True)
    for zone in (0, 1):
        bm = bmesh.from_edit_mesh(me)
        any_ = False
        for f in bm.faces:
            s = (f.calc_center_median().z < zsplit) == (zone == 0)
            f.select_set(s); any_ = any_ or s
        bm.select_flush_mode(); bmesh.update_edit_mesh(me)
        if not any_:
            continue
        bpy.ops.uv.smart_project(angle_limit=math.radians(66), island_margin=0.02, area_weight=0.0, correct_aspect=False, scale_to_bounds=False)
        bm = bmesh.from_edit_mesh(me); uvl = bm.loops.layers.uv.active
        u0, su = (0.0, f_low) if zone == 0 else (f_low, 1.0 - f_low)
        for f in bm.faces:
            if f.select:
                for l in f.loops:
                    l[uvl].uv.x = u0 + (0.012 + l[uvl].uv.x * 0.976) * su
        bmesh.update_edit_mesh(me)
    bpy.ops.object.mode_set(mode='OBJECT')


def dok(ob, key, store):
    mm = ob.data
    v = np.zeros(len(mm.vertices) * 3, np.float32); mm.vertices.foreach_get('co', v)
    mm.calc_loop_triangles()
    lt_ = np.zeros(len(mm.loop_triangles) * 3, np.int32); mm.loop_triangles.foreach_get('loops', lt_)
    lv_ = np.zeros(len(mm.loops), np.int32); mm.loops.foreach_get('vertex_index', lv_)
    u = np.zeros(len(mm.loops) * 2, np.float32); mm.uv_layers[0].data.foreach_get('uv', u); u = u.reshape(-1, 2)
    store[key + '_v'] = v.reshape(-1, 3); store[key + '_f'] = lv_[lt_].reshape(-1, 3); store[key + '_uv'] = u[lt_].reshape(-1, 3, 2)


def hazirla_bir(mc, src_root, cache, yalniz_govde=False):
    ad = mc['ad']; t0 = time.time()
    od = os.path.join(cache, ad); os.makedirs(od, exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene
    g = glob.glob(os.path.join(src_root, mc['slug'], '*.gltf'))
    V, F, uvc, mi, names, tex = gltf_oku(g[0], mc.get('nesne'))

    def match(pats, nm):
        return any(re.search(p, nm) for p in pats)
    gov = [i for i, nm in enumerate(names) if match(mc.get('govde', ['trunk']), nm)]
    yap = [i for i, nm in enumerate(names) if i not in gov and match(mc.get('yaprak', ['leaves', 'twig']), nm)]
    dal = [i for i in range(len(names)) if i not in gov and i not in yap]
    log(ad, 'malzemeler', names, 'gövde', gov, 'yaprak', yap, 'dal', dal, 'üçgen', len(F), 'okuma s', round(time.time() - t0, 1))
    mg = np.isin(mi, gov); my = np.isin(mi, yap); md = np.isin(mi, dal)
    # köken: gövdenin zemindeki merkezi, en alt nokta z=0; ölçek: istenen yükseklik
    gv = V[np.unique(F[mg])]
    H0 = float(V[:, 2].max() - gv[:, 2].min())
    base = gv[gv[:, 2] < gv[:, 2].min() + 0.03 * H0 + 0.1]
    org = np.array([base[:, 0].mean(), base[:, 1].mean(), gv[:, 2].min()], np.float32)
    s = mc['yukseklik'] / H0
    V = ((V - org) * s).astype(np.float32)
    kes = mc.get('govde_kes')      # bu yüksekliğin (m) üstündeki gövde yüzleri karta gider (ince dallar gerçek geometride çirkin azalır)
    if kes:
        cz = V[F][:, :, 2].mean(1); up = mg & (cz > float(kes)); mg = mg & ~up; md = md | up
    kuru = bool(mc.get('kuru', False))
    mode_nodes = []
    rmats = [cizim_malzemesi(nm, tex[i][0], i in yap, mode_nodes) for i, nm in enumerate(names)]
    kmats = [kabuk_malzemesi(nm, tex[i][0], tex[i][1]) for i, nm in enumerate(names)]
    hi = alt_mesh('govde_hi', V, F, uvc, mi, mg, kmats, weld=True)
    gv = V[np.unique(F[mg])]
    band = gv[(gv[:, 2] > 0.9) & (gv[:, 2] < 1.5)]
    if len(band) > 20:
        c = band[:, :2].mean(0); govde_r = float(np.percentile(np.linalg.norm(band[:, :2] - c, axis=1), 70)); govde_c = [float(c[0]), float(c[1])]
    else:
        govde_r, govde_c = 0.2, [0.0, 0.0]
    govde_ust = float(gv[:, 2].max())
    cmask = md if kuru else (md | my)
    full = dict(mn=V.min(0).tolist(), mx=V.max(0).tolist())
    meta = dict(ad=ad, slug=mc['slug'], scale=s, govde_r=govde_r, govde_c=govde_c, govde_ust=govde_ust, bounds=full, kuru=kuru, kartlar=[])
    log(ad, 'ölçek', round(s, 3), 'gövde r', round(govde_r, 3), 'taç üçgen', int(cmask.sum()), 'gövde üçgen', tri_count(hi), 's', round(time.time() - t0, 1))

    # ---------- gövde: azalt, UV, pişir
    t_web, t_l0 = mc.get('tri', [400, 1200])
    l0 = hi.copy(); l0.data = hi.data.copy(); l0.name = 'govde_l0'; sc.collection.objects.link(l0)
    while l0.data.uv_layers:
        l0.data.uv_layers.remove(l0.data.uv_layers[0])
    l0.data.materials.clear()
    azalt(l0, t_l0)
    # alan payı: alt gövde (göz hizası) 3 kat yoğun
    zsplit = float(mc.get('alt_z', 3.0))
    me = l0.data; areas = np.zeros(len(me.polygons), np.float32); me.polygons.foreach_get('area', areas)
    cen = np.zeros(len(me.polygons) * 3, np.float32); me.polygons.foreach_get('center', cen); cz = cen.reshape(-1, 3)[:, 2]
    a_lo = float(areas[cz < zsplit].sum()); a_up = float(areas[cz >= zsplit].sum())
    f_low = float(np.clip(3.0 * a_lo / max(1e-6, 3.0 * a_lo + a_up), 0.3, 0.78)) if a_up > 1e-4 else 1.0
    iki_bolge_uv(l0, zsplit, f_low)
    kh = int(mc.get('kabuk', 256)); kw = kh * 2
    bmat = bpy.data.materials.new('bake'); bmat.use_nodes = True
    bnode = bmat.node_tree.nodes.new('ShaderNodeTexImage'); bmat.node_tree.nodes.active = bnode
    l0.data.materials.append(bmat)
    sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.cycles.samples = 4; sc.cycles.use_denoising = False
    ext = 0.03 + 0.45 * govde_r
    for kind in ('DIFFUSE', 'NORMAL'):
        img = bpy.data.images.new('bake_' + kind, kw * 2, kh * 2, alpha=True, is_data=(kind == 'NORMAL'))
        bnode.image = img
        only(l0, extra=(hi,))
        kwb = dict(type=kind, use_selected_to_active=True, cage_extrusion=ext, max_ray_distance=ext * 2.5, margin=12, use_clear=True)
        if kind == 'DIFFUSE':
            kwb['pass_filter'] = {'COLOR'}
        else:
            kwb['normal_space'] = 'TANGENT'
        bpy.ops.object.bake(**kwb)
        img.filepath_raw = os.path.join(od, 'kabuk_' + ('renk' if kind == 'DIFFUSE' else 'normal') + '.png'); img.file_format = 'PNG'; img.save()
    store = {}
    dok(l0, 'l0', store)
    w = l0.copy(); w.data = l0.data.copy(); sc.collection.objects.link(w); azalt(w, t_web); dok(w, 'web', store)
    w2 = w.copy(); w2.data = w.data.copy(); sc.collection.objects.link(w2); azalt(w2, int(mc.get('tri_lod2', 56))); dok(w2, 'l2', store)
    np.savez(os.path.join(od, 'govde.npz'), **store)
    meta['govde_tri'] = dict(l0=int(len(store['l0_f'])), web=int(len(store['web_f'])), l2=int(len(store['l2_f'])))
    meta['kabuk'] = dict(px=[kw, kh], f_low=f_low, zsplit=zsplit)
    log(ad, 'gövde pişti', meta['govde_tri'], 'f_low', round(f_low, 2), 's', round(time.time() - t0, 1))
    for o in (hi, l0, w, w2):
        mesh = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(mesh)
    if yalniz_govde:
        # yalnız gövde yeniden pişirildi: kart çizimleri ve taç bilgisi önbellekteki meta.json'dan korunur
        old = json.load(open(os.path.join(od, 'meta.json')))
        for k_ in ('kartlar', 'tac'):
            meta[k_] = old[k_]
        json.dump(meta, open(os.path.join(od, 'meta.json'), 'w'), indent=1)
        log(ad, 'GÖVDE BİTTİ', round(time.time() - t0, 1), 's'); return

    # ---------- taç kartları
    world = bpy.data.worlds.new('W'); sc.world = world
    try:
        world.use_nodes = True
    except Exception:
        pass
    nt = world.node_tree; bg = next(n for n in nt.nodes if n.type == 'BACKGROUND')
    geo = nt.nodes.new('ShaderNodeNewGeometry'); sep = nt.nodes.new('ShaderNodeSeparateXYZ'); nt.links.new(geo.outputs['Incoming'], sep.inputs[0])
    mr = nt.nodes.new('ShaderNodeMapRange'); mr.inputs[1].default_value = -0.35; mr.inputs[2].default_value = 0.35
    mr.inputs[3].default_value = 1.0; mr.inputs[4].default_value = 0.45   # Incoming.z > 0 = aşağıdan gelen ışık (zemin yansıması)
    nt.links.new(sep.outputs['Z'], mr.inputs[0]); nt.links.new(mr.outputs[0], bg.inputs['Strength']); bg.inputs['Color'].default_value = (1, 1, 1, 1)
    sc.render.film_transparent = True; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_mode = 'RGBA'
    sc.cycles.max_bounces = 2; sc.cycles.diffuse_bounces = 1; sc.cycles.transparent_max_bounces = 48; sc.cycles.use_adaptive_sampling = False
    sc.render.use_persistent_data = True; sc.render.threads_mode = 'FIXED'; sc.render.threads = 4
    sc.view_settings.look = 'None'
    cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); sc.collection.objects.link(cam); sc.camera = cam; cd.type = 'ORTHO'
    cF = F[cmask]; cuv = uvc[cmask]; cmi = mi[cmask]
    del F, uvc, mi
    cen = (V[cF[:, 0]] + V[cF[:, 1]] + V[cF[:, 2]]) / 3.0
    sub = cen[::max(1, len(cen) // 600000)]
    lo = np.percentile(sub, 0.2, axis=0); hi_ = np.percentile(sub, 99.8, axis=0)
    C = (lo + hi_) / 2; C[:2] = np.median(sub[:, :2], axis=0) * 0.5 + C[:2] * 0.5
    # taç profili: yüksekliğe göre yarıçap (çadır kartları ve oyun için)
    prof = []
    for k in range(8):
        za = lo[2] + (hi_[2] - lo[2]) * k / 8; zb = lo[2] + (hi_[2] - lo[2]) * (k + 1) / 8
        q = sub[(sub[:, 2] >= za) & (sub[:, 2] < zb)]
        prof.append([float((za + zb) / 2), float(np.percentile(np.linalg.norm(q[:, :2] - C[:2], axis=1), 95)) if len(q) > 10 else 0.0])
    meta['tac'] = dict(mn=lo.tolist(), mx=hi_.tolist(), c=C.tolist(), profil=prof)
    dilim = float(mc.get('dilim', 0.7)); L = 200.0
    all_mask = np.ones(len(cF), bool)

    def shoot(name, pos, fwd, up, w_, h_, px_long):
        px = max(w_, h_) / (px_long * SS)
        sc.render.resolution_x = max(8, int(round(w_ / px))); sc.render.resolution_y = max(8, int(round(h_ / px))); sc.render.resolution_percentage = 100
        cd.ortho_scale = max(w_, h_); cd.clip_start = 1.0; cd.clip_end = 2 * L
        cam.location = Vector([float(v) for v in pos])
        f = Vector(fwd).normalized(); u = Vector(up).normalized(); r = f.cross(u).normalized(); u = r.cross(f)
        cam.rotation_euler = Matrix((r, u, -f)).transposed().to_euler()
        bpy.context.view_layer.update()
        for mode, smp, vt in ((0.0, int(mc.get('ornek', 24)), 'Standard'), (1.0, 6, 'Raw')):
            for v in mode_nodes:
                v.outputs[0].default_value = mode
            sc.cycles.samples = smp; sc.view_settings.view_transform = vt
            sc.render.filepath = os.path.join(od, name + ('_renk' if mode == 0 else '_normal') + '.png')
            bpy.ops.render.render(write_still=True)
        log(ad, name, sc.render.resolution_x, 'x', sc.render.resolution_y, 's', round(time.time() - t0, 1))

    def sahne(mask):
        old = bpy.data.objects.get('tac')
        if old is not None:
            m_ = old.data; bpy.data.objects.remove(old); bpy.data.meshes.remove(m_)
        return alt_mesh('tac', V, cF, cuv, cmi, mask, rmats)

    for az in mc.get('yan', [0, 60, 120]):
        a = math.radians(az); d = np.array([math.cos(a), math.sin(a), 0.0], np.float32); r = np.array([-math.sin(a), math.cos(a), 0.0], np.float32)
        dep = (cen - C) @ d
        D = dilim * float(np.percentile(np.abs(dep[::7]), 99.8)) if dilim < 0.999 else 1e9
        mask = np.abs(dep) <= D
        ins = (cen[mask] - C)[::max(1, int(mask.sum()) // 500000)]
        pr = ins @ r; a0, a1 = [float(v) for v in np.percentile(pr, [0.15, 99.85])]
        z0, z1 = [float(v) + float(C[2]) for v in np.percentile(ins[:, 2], [0.15, 99.85])]
        pad = 0.02 * max(a1 - a0, z1 - z0); a0 -= pad; a1 += pad; z0 -= pad; z1 += pad
        sahne(mask if dilim < 0.999 else all_mask)
        pos = C * np.array([1, 1, 0]) + r * (a0 + a1) / 2 + d * L + np.array([0, 0, (z0 + z1) / 2])
        name = f'yan_{az}'
        shoot(name, pos, -d, (0, 0, 1), a1 - a0, z1 - z0, YAN_PX)
        meta['kartlar'].append(dict(ad=name, tur='yan', az=az, c=[float(C[0]), float(C[1])], a=[a0, a1], z=[z0, z1], D=min(D, 1e6)))
    if mc.get('tepe', [{}]):
        x0, x1 = [float(v) for v in np.percentile(sub[:, 0], [0.15, 99.85])]; y0, y1 = [float(v) for v in np.percentile(sub[:, 1], [0.15, 99.85])]
        pad = 0.02 * max(x1 - x0, y1 - y0); x0 -= pad; x1 += pad; y0 -= pad; y1 += pad
        sahne(all_mask)
        shoot('tepe', ((x0 + x1) / 2, (y0 + y1) / 2, L + C[2]), (0, 0, -1), (0, 1, 0), x1 - x0, y1 - y0, TEPE_PX)
        meta['kartlar'].append(dict(ad='tepe', tur='tepe', x=[x0, x1], y=[y0, y1]))
    json.dump(meta, open(os.path.join(od, 'meta.json'), 'w'), indent=1)
    log(ad, 'BİTTİ', round(time.time() - t0, 1), 's')


def hazirla(args):
    cfg = json.load(open(args[0], encoding='utf-8')); src_root, cache = args[1], args[2]; want = args[3:]
    yg = 'govde' in want; want = [w for w in want if w != 'govde']     # "govde" sözcüğü: yalnız gövdeyi yeniden pişir (saniyeler)
    for mc in cfg['models']:
        if want and mc['ad'] not in want:
            continue
        hazirla_bir(mc, src_root, cache, yg)


# ------------------------------------------------------------------ kit (hafif kısım)
PAD = 4   # atlas karoları arası boşluk (piksel; kenar rengi taşırılır)
EPS = 0.006     # kartın ön ve arka yüzü arasındaki yarı aralık (m)
EPS_UZAK = 0.03  # uzak ağda (<ad>_L): derinlik çakışması olmasın


def paketle(sizes, W, H):
    """Ufuk çizgisi (skyline) dikdörtgen paketleme; sığmazsa None."""
    for key in (lambda k: (-sizes[k][1], -sizes[k][0]), lambda k: (-sizes[k][0], -sizes[k][1]), lambda k: -sizes[k][0] * sizes[k][1],
                lambda k: (-max(sizes[k]), -min(sizes[k]))):
        pos = paketle1(sizes, W, H, sorted(range(len(sizes)), key=key))
        if pos is not None:
            return pos
    return None


def paketle1(sizes, W, H, order):
    sky = [(0, 0, W)]; pos = [None] * len(sizes)
    for i in order:
        w, h = sizes[i]; best = None
        for k in range(len(sky)):
            x = sky[k][0]
            if x + w > W:
                continue
            y = 0; rem = w; j = k
            while rem > 0 and j < len(sky):
                y = max(y, sky[j][1]); rem -= sky[j][2]; j += 1
            if y + h > H:
                continue
            if best is None or (y, x) < best:
                best = (y, x)
        if best is None:
            return None
        y, x = best; pos[i] = (x, y); x2 = x + w; new = []
        for (sx, sy, sw) in sky:
            ex = sx + sw
            if ex <= x or sx >= x2:
                new.append((sx, sy, sw))
            else:
                if sx < x:
                    new.append((sx, sy, x - sx))
                if ex > x2:
                    new.append((x2, sy, ex - x2))
        new.append((x, y + h, w)); new.sort(); sky = [new[0]]
        for seg in new[1:]:
            if seg[1] == sky[-1][1]:
                sky[-1] = (sky[-1][0], sky[-1][1], sky[-1][2] + seg[2])
            else:
                sky.append(seg)
    return pos


def tasir(rgb, mask):
    """mask dışındaki piksellerin rengini en yakın mask pikselinden al (alfa kenarında koyu hale olmasın)."""
    from scipy import ndimage
    if mask.all() or not mask.any():
        return rgb
    idx = ndimage.distance_transform_edt(~mask, return_distances=False, return_indices=True)
    return rgb[idx[0], idx[1]]


def yak(rgb, y):
    """Yanık / kuru ağaç: doygunluğu düşür, karart (kömür tonu)."""
    if y <= 0:
        return rgb
    g = (rgb @ np.array([0.3, 0.59, 0.11], np.float32))[..., None]
    out = rgb * (1 - 0.8 * y) + g * (0.8 * y)
    return out * (1 - 0.66 * y) * np.array([1.0, 0.97, 0.94], np.float32) ** y


def u8(a):
    return (np.clip(a, 0, 1) * 255 + 0.5).astype(np.uint8)


def kart_yukle(od, name, w, h, gain, yanik, parlak):
    im = np.asarray(Image.open(os.path.join(od, name + '_renk.png')).convert('RGBA')).astype(np.float32) / 255
    a = im[..., 3]; rgb = tasir(im[..., :3], a > 0.4)
    rgb = yak(rgb, yanik) * parlak
    R = np.asarray(Image.fromarray(u8(rgb), 'RGB').resize((w, h), Image.LANCZOS))
    a2 = np.clip(np.asarray(Image.fromarray(u8(a), 'L').resize((w, h), Image.BOX)).astype(np.float32) / 255 * gain, 0, 1)
    nim = np.asarray(Image.open(os.path.join(od, name + '_normal.png')).convert('RGBA')).astype(np.float32) / 255
    na = nim[..., 3:4]; n = (nim[..., :3] * 2 - 1) * na
    w2, h2 = w // 2, h // 2
    nn = np.dstack([np.asarray(Image.fromarray(n[..., k], 'F').resize((w2, h2), Image.BOX)) for k in range(3)])
    ca = np.asarray(Image.fromarray(na[..., 0], 'F').resize((w2, h2), Image.BOX))
    return np.dstack([R, u8(a2)]), nn


def kure_normal(w, h, ex, ey, ic=0.4, azami=0.95):
    """ex (w,), ey (h,) -1..1 (taç merkezine göre konum) -> "taç küresi" normali (h,w,3): merkezden uzaklaştıkça tümüyle ışınsal
    (kart düzleminin içinde), merkeze yakın izleyiciye dönük. Kartlar merkezden geçtiği için ışınsal yön = gerçek küre normali."""
    EX, EY = np.meshgrid(ex, ey); L = np.maximum(np.sqrt(EX ** 2 + EY ** 2), 1e-6); s = np.minimum(L / ic, 1.0) * azami / L; EX = EX * s; EY = EY * s
    return np.dstack([EX, EY, np.sqrt(np.maximum(0.0, 1 - EX ** 2 - EY ** 2))]).astype(np.float32)


def kose_normal(V, F):
    """Alan ağırlıklı köşe normalleri."""
    fn = np.cross(V[F[:, 1]] - V[F[:, 0]], V[F[:, 2]] - V[F[:, 0]]); N = np.zeros_like(V)
    for k in range(3):
        np.add.at(N, F[:, k], fn)
    return N / np.maximum(1e-12, np.linalg.norm(N, axis=1, keepdims=True))


def kose_kes(a):
    """Alfa maskesine göre kartın 4 köşesinden kesilebilecek üçgenler (aşırı çizimi azaltır): [sol-alt, sağ-alt, sağ-üst, sol-üst]."""
    h, w = a.shape; ys, xs = np.nonzero(a > 0.1)
    if len(xs) == 0:
        return [0, 0, 0, 0]
    u = (xs + 0.5) / w; v = 1 - (ys + 0.5) / h; m = 3.0 / min(w, h)
    return [float(np.clip(c - m, 0, 0.5)) for c in ((u + v).min(), (1 - u + v).min(), (2 - u - v).min(), (u + 1 - v).min())]


def glb_duzelt(path, images, cutoff, cift):
    """Blender'ın GLB'sinde: gömülü görüntüleri kendi WebP'lerimizle değiştir (saydam piksel rengi korunur), malzemeyi MASK yap."""
    d = open(path, 'rb').read(); assert d[:4] == b'glTF'
    n = struct.unpack('<I', d[12:16])[0]; j = json.loads(d[20:20 + n]); bo = 20 + n
    bl = struct.unpack('<I', d[bo:bo + 4])[0]; binb = d[bo + 8: bo + 8 + bl]
    views = j['bufferViews']; chunks = [binb[bv.get('byteOffset', 0): bv.get('byteOffset', 0) + bv['byteLength']] for bv in views]
    done = []
    for im in j.get('images', []):
        for key, data in images.items():
            if key in im.get('name', ''):
                chunks[im['bufferView']] = data; im['mimeType'] = 'image/webp'; done.append(key)
    out = bytearray()
    for i, bv in enumerate(views):
        while len(out) % 4:
            out.append(0)
        bv['byteOffset'] = len(out); bv['byteLength'] = len(chunks[i]); out += chunks[i]
    while len(out) % 4:
        out.append(0)
    j['buffers'][0]['byteLength'] = len(out)
    for m in j.get('materials', []):
        m['alphaMode'] = 'MASK'; m['alphaCutoff'] = cutoff; m['doubleSided'] = cift
    js = json.dumps(j, separators=(',', ':')).encode(); js += b' ' * ((4 - len(js) % 4) % 4)
    res = b'glTF' + struct.pack('<II', 2, 12 + 8 + len(js) + 8 + len(out)) + struct.pack('<I', len(js)) + b'JSON' + js + struct.pack('<I', len(out)) + b'BIN\x00' + bytes(out)
    open(path, 'wb').write(res)
    return done, j


def kit(args):
    cfg = json.load(open(args[0], encoding='utf-8')); cache, out = args[1], args[2]
    kitad = cfg['kit']; A = int(cfg.get('atlas', 2048)); matname = f'PH_{kitad}'; cutoff = float(cfg.get('alfa_esik', 0.5)); cift = bool(cfg.get('cift_yuzlu', False))
    for d in ('web', 'unity/Proplar', 'unity/Textures', 'onizleme'):
        os.makedirs(os.path.join(out, d), exist_ok=True)
    report = []; trees = []
    for mc in cfg['models']:
        od = os.path.join(cache, mc['ad'])
        if not os.path.exists(os.path.join(od, 'meta.json')):
            report.append(f'{mc["ad"]}: önbellek yok (hazirla çalıştırılmamış)'); continue
        trees.append(dict(mc=mc, od=od, meta=json.load(open(os.path.join(od, 'meta.json'))), g=np.load(os.path.join(od, 'govde.npz'))))
    Href = 8.0

    # ---- atlas yerleşimi: ortak piksel yoğunluğu (küçük ağaçlara hafif artı), ikili aramayla en büyük sığan
    def boyutlar(d0):
        R = []
        for ti, t in enumerate(trees):
            mc = t['mc']; di = d0 * float(mc.get('yogunluk', 1.0)) * (Href / mc['yukseklik']) ** 0.35
            for k in t['meta']['kartlar']:
                if k['tur'] == 'yan':
                    wm, hm = k['a'][1] - k['a'][0], k['z'][1] - k['z'][0]; dd = di; cap = YAN_PX * SS
                else:
                    wm, hm = k['x'][1] - k['x'][0], k['y'][1] - k['y'][0]; dd = di * float(mc.get('tepe_yog', 0.6)); cap = TEPE_PX * SS
                sc_ = min(dd, cap / max(wm, hm))
                R.append((ti, k['ad'], max(16, int(round(wm * sc_ / 4)) * 4), max(16, int(round(hm * sc_ / 4)) * 4)))
            kw, kh = t['meta']['kabuk']['px']; R.append((ti, 'kabuk', kw, kh))
        return R
    lo_, hi_ = 8.0, 400.0; best = None
    for _ in range(22):
        mid = (lo_ + hi_) / 2; R = boyutlar(mid); P = paketle([(r[2] + PAD, r[3] + PAD) for r in R], A, A)
        if P is None:
            hi_ = mid
        else:
            lo_ = mid; best = (mid, R, P)
    d0, R, P = best
    used = sum(r[2] * r[3] for r in R) / (A * A)
    log('atlas yoğunluk (8 m ağaç için) px/m', round(d0, 1), 'doluluk', round(used, 3))
    for t in trees:
        t['rect'] = {}
    for (ti, nm, w, h), (x, y) in zip(R, P):
        trees[ti]['rect'][nm] = (x + PAD // 2, y + PAD // 2, w, h)

    # ---- atlas görüntüleri
    col = np.zeros((A, A, 4), np.uint8); occ = np.zeros((A, A), bool)
    nor = np.zeros((A // 2, A // 2, 3), np.float32); nor[..., 2] = 1.0
    sm = np.full((A // 2, A // 2), 0.18, np.float32)
    for t in trees:
        mc = t['mc']; meta = t['meta']; od = t['od']; yanik = float(mc.get('yanik', 0.0)); parlak = float(mc.get('parlak', 1.0))
        gain = float(mc.get('alfa_kazanc', 1.5)); kd = float(mc.get('ayrinti', 0.3)); t['kes'] = {}
        zlo, zhi = meta['tac']['mn'][2], meta['tac']['mx'][2]
        for k in meta['kartlar']:
            x, y, w, h = t['rect'][k['ad']]
            rgba, det = kart_yukle(od, k['ad'], w, h, gain, yanik, parlak)
            w2, h2 = w // 2, h // 2; u = (np.arange(w2) + 0.5) / w2; v = 1 - (np.arange(h2) + 0.5) / h2
            if k['tur'] == 'yan':
                a = k['a'][0] + u * (k['a'][1] - k['a'][0]); z = k['z'][0] + v * (k['z'][1] - k['z'][0])
                # kubbe alanı: taç tabanının altındaki bir noktadan ışınsal -> orta sütun yukarı, yanlar dışa+yukarı. Kartın kendi
                # yüz yönündeki bileşen küçük tutulur: kesişen kartlar aynı yerde aynı ışığı alır (çapraz kart dikişi görünmez).
                zc = zlo - 0.25 * (zhi - zlo)
                EX, EY = np.meshgrid(a / max(abs(k['a'][0]), abs(k['a'][1])), 1.2 * (z - zc) / (zhi - zc))
                L_ = np.maximum(1e-6, np.sqrt(EX ** 2 + EY ** 2)); q_ = 0.98
                blob = np.dstack([EX / L_ * q_, EY / L_ * q_, np.full_like(EX, math.sqrt(1 - q_ * q_))]).astype(np.float32)
                t['kes'][k['ad']] = kose_kes(rgba[..., 3].astype(np.float32) / 255)
            else:
                blob = kure_normal(w2, h2, (u * 2 - 1) * 0.75, (v * 2 - 1) * 0.75, ic=1.0, azami=1.0)
            det[..., 2] = 0.0      # ayrıntıdan yalnız düzlem içi sapma alınır (kartın yüz yönüne ek ağırlık vermesin)
            n = blob + det * kd; n /= np.maximum(1e-6, np.linalg.norm(n, axis=2, keepdims=True))
            col[y:y + h, x:x + w] = rgba; occ[y:y + h, x:x + w] = True
            nor[y // 2:y // 2 + h2, x // 2:x // 2 + w2] = n; sm[y // 2:y // 2 + h2, x // 2:x // 2 + w2] = 0.2
        # kabuk
        x, y, w, h = t['rect']['kabuk']
        im = np.asarray(Image.open(os.path.join(od, 'kabuk_renk.png')).convert('RGBA')).astype(np.float32) / 255
        rgb = yak(tasir(im[..., :3], im[..., 3] > 0.5), yanik) * float(mc.get('kabuk_parlak', 1.0))
        kb = np.asarray(Image.fromarray(u8(rgb), 'RGB').resize((w, h), Image.LANCZOS))
        col[y:y + h, x:x + w, :3] = kb; col[y:y + h, x:x + w, 3] = 255
        # uzak ağın gövdesi için: alt gövde bölgesinin ortalama rengine en yakın piksel (tek renk örneklenir)
        zw = max(8, int(meta['kabuk']['f_low'] * w)); zon = kb[4:h - 4, 4:zw - 4].astype(np.float32); pk = im[..., 3] > 0.5
        ort = rgb[:, :int(rgb.shape[1] * meta['kabuk']['f_low'])][pk[:, :int(rgb.shape[1] * meta['kabuk']['f_low'])]].mean(0) * 255
        iy, ix = np.unravel_index(np.argmin(((zon - ort) ** 2).sum(2)), zon.shape[:2])
        t['kabuk_uv'] = ((ix + 4 + 0.5) / w, 1 - (iy + 4 + 0.5) / h)
        occ[y:y + h, x:x + w] = True
        nm_ = np.asarray(Image.open(os.path.join(od, 'kabuk_normal.png')).convert('RGBA')).astype(np.float32) / 255
        nb = tasir(nm_[..., :3], nm_[..., 3] > 0.5)
        nb = np.asarray(Image.fromarray(u8(nb), 'RGB').resize((w // 2, h // 2), Image.LANCZOS)).astype(np.float32) / 255 * 2 - 1
        nor[y // 2:y // 2 + h // 2, x // 2:x // 2 + w // 2] = nb; sm[y // 2:y // 2 + h // 2, x // 2:x // 2 + w // 2] = 0.08 if yanik < 0.5 else 0.14
    col[..., :3] = tasir(col[..., :3], occ)
    tdir = os.path.join(out, 'unity/Textures')
    p_col = os.path.join(tdir, f'{matname}_BaseColor.png'); p_nor = os.path.join(tdir, f'{matname}_Normal.png')
    colim = Image.fromarray(col, 'RGBA'); colim.save(p_col)
    norim = Image.fromarray(u8(nor * 0.5 + 0.5), 'RGB'); norim.save(p_nor)
    ms = np.zeros((A // 2, A // 2, 4), np.uint8); ms[..., 3] = u8(sm)
    Image.fromarray(ms, 'RGBA').save(os.path.join(tdir, f'{matname}_MetallicSmoothness.png'))
    import io
    b1 = io.BytesIO(); colim.save(b1, 'WEBP', quality=int(cfg.get('webp', 80)), method=6, exact=True, alpha_quality=int(cfg.get('webp_alfa', 90)))
    b2 = io.BytesIO(); norim.save(b2, 'WEBP', quality=int(cfg.get('webp_normal', 82)), method=6)
    open(os.path.join(out, 'web', f'{matname}_col.webp'), 'wb').write(b1.getvalue())
    open(os.path.join(out, 'web', f'{matname}_nor.webp'), 'wb').write(b2.getvalue())
    log('atlas yazıldı; web renk', len(b1.getvalue()), 'normal', len(b2.getvalue()), 'bayt')

    # ---- sahne, ortak malzeme
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene; root = sc.collection
    mat = bpy.data.materials.new(matname); mat.use_nodes = True
    nt = mat.node_tree; nt.nodes.clear()
    mo = nt.nodes.new('ShaderNodeOutputMaterial'); bsdf = nt.nodes.new('ShaderNodeBsdfPrincipled'); nt.links.new(bsdf.outputs[0], mo.inputs['Surface'])
    tc = nt.nodes.new('ShaderNodeTexImage'); tc.image = bpy.data.images.load(p_col)
    nt.links.new(tc.outputs['Color'], bsdf.inputs['Base Color']); nt.links.new(tc.outputs['Alpha'], bsdf.inputs['Alpha'])
    try:
        mat.blend_method = 'CLIP'; mat.alpha_threshold = cutoff
    except Exception:
        pass
    mat.use_backface_culling = not cift
    tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = bpy.data.images.load(p_nor); tn.image.colorspace_settings.name = 'Non-Color'
    nm = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(tn.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], bsdf.inputs['Normal'])
    bsdf.inputs['Roughness'].default_value = float(cfg.get('puruz', 0.86)); bsdf.inputs['Metallic'].default_value = 0.0

    def auv(uv, rect):
        x, y, w, h = rect; o = np.empty_like(uv)
        o[..., 0] = (x + 0.5 + uv[..., 0] * (w - 1)) / A
        o[..., 1] = 1.0 - (y + h - 0.5 - uv[..., 1] * (h - 1)) / A
        return o

    def parcalar(t, lod):
        mc = t['mc']; meta = t['meta']; g = t['g']; Vs = []; Fs = []; UVs = []; SM = []; Ns = []; nv = [0]

        def ekle(v, f, uvc, smooth, n=None):
            v = np.asarray(v, np.float32); f = np.asarray(f, np.int32)
            n = kose_normal(v, f) if n is None else np.broadcast_to(np.asarray(n, np.float32), v.shape)
            Vs.append(v); Fs.append(f + nv[0]); UVs.append(np.asarray(uvc, np.float32)); Ns.append(n)
            SM.append(np.full(len(f), smooth, bool)); nv[0] += len(v)

        def kart(v, f, uvc, n, smooth, EPS=EPS, n_arka=None):
            # three.js çift yüzlü malzemede arka yüzün normalini (teğetleriyle birlikte) ters çevirir -> "taç küresi" normali arkadan
            # bakınca bozulur. Bu yüzden her kart ön + arka iki ayrı yüzdür (aynı UV, ters sarım, ±EPS): iki yönden de doğru ışık.
            n = np.broadcast_to(np.asarray(n, np.float32), v.shape)
            ekle(v + n * EPS, f, uvc, smooth, n); ekle(v - n * EPS, f[:, ::-1], uvc[:, ::-1], smooth, -n if n_arka is None else n_arka)
        uzak = lod in ('LOD2', 'L')
        if lod == 'L':
            # uzak ağ (<ad>_L): gövde = 3 üçgenlik sivri piramit (taban gövde yarıçapı, tepe taç merkezi yüksekliğinde gövde ekseni)
            gv = g['web_v']; h_ap = float(min(meta['govde_ust'], meta['tac']['c'][2]))
            top = gv[(gv[:, 2] > 0.75 * h_ap) & (gv[:, 2] <= h_ap)]; ap = 0.5 * top[:, :2].mean(0) if len(top) else np.zeros(2)
            rr = float(np.clip(meta['govde_r'], 0.06, 0.42)) * 1.25
            v = np.array([[rr * math.cos(a_), rr * math.sin(a_), 0.0] for a_ in (0.5, 0.5 + 2.0944, 0.5 + 4.1888)] + [[ap[0], ap[1], h_ap]], np.float32)
            f = np.array([(0, 1, 3), (1, 2, 3), (2, 0, 3)], np.int32)
            tuv = np.tile(np.array(t['kabuk_uv'], np.float32)[None, :], (4, 1))
            ekle(v, f, auv(tuv, t['rect']['kabuk'])[f], True)
        else:
            key = {'LOD0': 'l0', 'WEB': 'web', 'LOD1': 'web', 'LOD2': 'l2'}[lod]
            ekle(g[key + '_v'], g[key + '_f'], auv(g[key + '_uv'], t['rect']['kabuk']), True)
        yan = [k for k in meta['kartlar'] if k['tur'] == 'yan']
        for j, k in enumerate(yan[:2] if uzak else yan):
            az = math.radians(yan[0]['az'] + 90 * j if uzak else k['az'])
            r = np.array([-math.sin(az), math.cos(az), 0.0], np.float32)
            if uzak:
                poly = [(0, 0), (1, 0), (1, 1), (0, 1)]
            else:
                bl, br, tr, tl = t['kes'][k['ad']]
                poly = [(bl, 0), (1 - br, 0), (1, br), (1, 1 - tr), (1 - tr, 1), (tl, 1), (0, 1 - tl), (0, bl)]
                poly = [p for i, p in enumerate(poly) if p != poly[i - 1]]
            uv = np.array(poly, np.float32)
            a = k['a'][0] + uv[:, 0] * (k['a'][1] - k['a'][0]); z = k['z'][0] + uv[:, 1] * (k['z'][1] - k['z'][0])
            v = np.array([k['c'][0], k['c'][1], 0.0], np.float32)[None, :] + r[None, :] * a[:, None]; v[:, 2] = z
            f = np.array([(0, i, i + 1) for i in range(1, len(poly) - 1)], np.int32)
            kart(v, f, auv(uv, t['rect'][k['ad']])[f], np.array([math.cos(az), math.sin(az), 0.0]), False, EPS_UZAK if uzak else EPS)
        tk = [k for k in meta['kartlar'] if k['tur'] == 'tepe']
        if tk and not uzak:
            k = tk[0]; zlo, zhi = meta['tac']['mn'][2], meta['tac']['mx'][2]; hc = zhi - zlo
            cx, cy = (k['x'][0] + k['x'][1]) / 2, (k['y'][0] + k['y'][1]) / 2; wx, wy = k['x'][1] - k['x'][0], k['y'][1] - k['y'][0]
            c8 = 1.0 / (2 + math.sqrt(2))
            okt = np.array([(c8, 0), (1 - c8, 0), (1, c8), (1, 1 - c8), (1 - c8, 1), (c8, 1), (0, 1 - c8), (0, c8)], np.float32) - 0.5
            for tp in mc.get('tepe', [{}]):
                # kubbe: kenarda dikleşir (yandan bakınca düz levha görünmez, taçın dış kabuğu gibi durur); koni: iğne yapraklı katları
                # (kubbe taçtan biraz küçük ve alçak tutulur: siluet dikey kartların saçaklı kenarlarından gelsin, kubbe "şemsiye" gibi durmasın)
                rim = zlo + float(tp.get('z', 0.42)) * hc; rise = float(tp.get('cadir', 0.40)) * hc; s_ = float(tp.get('olcek', 0.88))
                koni = tp.get('bicim', 'kubbe') == 'koni'; hal = (0.5, 1.0) if koni else (0.42, 0.75, 1.0)
                th = math.radians(float(tp.get('aci', 65.0)))      # küre kapağının yarı açısı: kenardaki eğim

                def yuk(h_):
                    return (1 - h_) if koni else (math.cos(h_ * th) - math.cos(th)) / (1 - math.cos(th))
                uv = np.vstack([np.zeros((1, 2), np.float32)] + [okt * h_ for h_ in hal]) + 0.5
                zz = np.concatenate([[rim + rise]] + [np.full(8, rim + rise * yuk(h_)) for h_ in hal])
                v = np.stack([cx + (uv[:, 0] - 0.5) * wx * s_, cy + (uv[:, 1] - 0.5) * wy * s_, zz], 1).astype(np.float32)
                f = []
                for i in range(8):
                    i2 = (i + 1) % 8; f.append((0, 1 + i, 1 + i2))
                    for q in range(len(hal) - 1):
                        a0_ = 1 + 8 * q; b0_ = a0_ + 8
                        f += [(a0_ + i, b0_ + i, b0_ + i2), (a0_ + i, b0_ + i2, a0_ + i2)]
                f = np.array(f, np.int32); nn = kose_normal(v, f)
                # alt yüz de ÜST yüzün normalini taşır: alttan bakınca kapkara tavan yerine ışık geçiren yaprak gibi aydınlanır
                kart(v, f, auv(uv, t['rect']['tepe'])[f], nn, True, n_arka=nn)
        return np.vstack(Vs), np.vstack(Fs), np.vstack(UVs), np.concatenate(SM), np.vstack(Ns)

    def nesne(name, t, lod, coll):
        V, F, UV, SMf, N = parcalar(t, lod)
        ob = mesh_yap(name, V, F, UV, link=False); coll.objects.link(ob)
        ob.data.polygons.foreach_set('use_smooth', np.ones(len(F), bool)); ob.data.materials.append(mat); ob.data.update()
        ob.data.normals_split_custom_set_from_vertices([tuple(float(c) for c in n_) for n_ in N])
        return ob, V

    info = {}
    webc = bpy.data.collections.new('web'); root.children.link(webc)
    for t in trees:
        mc = t['mc']; meta = t['meta']; ad = mc['ad']
        coll = bpy.data.collections.new(ad); root.children.link(coll)
        w, V = nesne(ad, t, 'WEB', webc)
        wl, _ = nesne(ad + '_L', t, 'L', webc)
        objs = {}
        for lod in ('LOD0', 'LOD1', 'LOD2'):
            objs[lod], _ = nesne(f'{ad}_{lod}', t, lod, coll)
        bpy.context.view_layer.update()
        for o in bpy.context.view_layer.objects:
            o.select_set(o.name in [x.name for x in objs.values()])
        bpy.context.view_layer.objects.active = objs['LOD0']
        assert len(bpy.context.selected_objects) == 3, bpy.context.selected_objects
        bpy.ops.export_scene.fbx(filepath=os.path.join(out, 'unity/Proplar', f'{ad}.fbx'), use_selection=True, object_types={'MESH'},
                                 apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y',
                                 path_mode='STRIP', mesh_smooth_type='FACE', bake_space_transform=True, add_leaf_bones=False)
        mn = V.min(0); mx = V.max(0); tac = meta['tac']; gc = meta['govde_c']
        yaz = mc.get('yazar', '')
        info[ad] = dict(
            name=ad, cat=mc.get('kat', 'agac'), dims=[round(float(v), 2) for v in (mx - mn)],
            bounds_unity=[[round(float(-mn[0]), 3), round(float(mn[2]), 3), round(float(-mn[1]), 3)],
                          [round(float(-mx[0]), 3), round(float(mx[2]), 3), round(float(-mx[1]), 3)]],
            tris=dict({k: tri_count(o) for k, o in objs.items()}, WEB=tri_count(w), UZAK=tri_count(wl)), uzak=ad + '_L', col='capsule',
            govde_r=round(float(np.clip(meta['govde_r'], 0.06, 0.9)), 3), govde_h=round(float(min(meta['govde_ust'], tac['c'][2])), 2),
            govde_merkez_unity=[round(-gc[0], 3), 0.0, round(-gc[1], 3)],
            tac_merkez_unity=[round(-tac['c'][0], 2), round(tac['c'][2], 2), round(-tac['c'][1], 2)],
            tac_yaricap=round(float(max(p[1] for p in tac['profil'])), 2), tac_alt=round(float(tac['mn'][2]), 2),
            yapraksiz=bool(meta.get('kuru')), lights=[], mat=matname, slug=mc['slug'], scale=round(float(meta['scale']), 4),
            yazar=yaz, lisans='CC0', kaynak=f'https://polyhaven.com/a/{mc["slug"]}',
            notes=f'Poly Haven "{mc["slug"]}" (CC0, {yaz}); melez ağaç: gerçek gövde + alfa-testli taç kartları')
        for o in objs.values():
            o.hide_render = True; o.hide_set(True)
        log(ad, info[ad]['dims'], info[ad]['tris'], 'govde_r', info[ad]['govde_r'])

    # ---- web GLB
    for o in bpy.context.view_layer.objects:
        o.hide_set(o.name not in webc.objects); o.select_set(o.name in webc.objects)
    glb = os.path.join(out, 'web', f'Kit_{kitad}.glb')
    bpy.context.view_layer.objects.active = webc.objects[0]
    kw = dict(filepath=glb, export_format='GLB', use_selection=True, export_apply=True, export_yup=True, export_animations=False,
              export_cameras=False, export_lights=False, export_tangents=False, export_image_format='WEBP')
    try:
        bpy.ops.export_scene.gltf(**kw, export_image_quality=60)
    except TypeError:
        bpy.ops.export_scene.gltf(**kw)
    done, j = glb_duzelt(glb, {'BaseColor': b1.getvalue(), 'Normal': b2.getvalue()}, cutoff, cift)
    if sorted(done) != ['BaseColor', 'Normal']:
        report.append(f'GLB görüntü değişimi eksik: {done}')
    man = dict(kit=kitad, mat=matname, atlas=A, alfa=True, alfa_esik=cutoff, cift_yuzlu=cift, iki_yonlu_geometri=True, lisans='CC0 (Poly Haven, https://polyhaven.com/license)',
               web=dict(glb=f'Kit_{kitad}.glb'), textures=dict(baseColor=f'{matname}_BaseColor.png', normal=f'{matname}_Normal.png',
                                                            ms=f'{matname}_MetallicSmoothness.png'),
               uzak_ek='_L',
               ipucu=dict(web='Kartlar ön+arka çift sarımlı geometri: malzeme tek yüzlü (FrontSide) yeterli ve aşırı çizimi yarıya indirir; '
                              'DoubleSide zorlanırsa da doğru görünür. Öneri: castShadow=true, receiveShadow=false (kartlar birbirini karartmasın). '
                              '<ad>_L = uzak ağ (2 çapraz kart + sivri gövde, 11 üçgen).',
                          unity='URP Lit, Alpha Clipping 0.5, Render Face: Front (geometri iki yönlü); Normal dokusu Normal map olarak içe aktarılmalı; '
                                'FBX normalleri "Import" kalsın (tepe kubbesinin alt yüzü bilerek yukarı normalli).'),
               models=info, uyarilar=report)
    json.dump(man, open(os.path.join(out, f'kit_{kitad}.json'), 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
    log('KIT', kitad, len(info), 'model; web GLB', os.path.getsize(glb), 'bayt; malzeme', j.get('materials'), 'uzantı', j.get('extensionsUsed'))
    for r in report:
        log('UYARI', r)




if __name__ == '__main__':
    a = sys.argv[sys.argv.index('--') + 1:]
    if a[0] == 'hazirla':
        hazirla(a[1:])
    elif a[0] == 'kit':
        kit(a[1:])

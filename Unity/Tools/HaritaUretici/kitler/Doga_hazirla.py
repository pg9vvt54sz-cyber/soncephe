# SON CEPHE - "Doga" kiti icin Poly Haven taramalarini hazirlar (ph_kit.py'den ONCE calisir).
# Neden: taramalarin UV'si cok parcali ve glTF'te dikis boyunca kopuk; dogrudan %2'ye indirince delik/doku kaymasi oluyor.
# Yapilan: (1) istenen nesne secilir, kopuk koseler kaynatilir, zemin altinda kalan kisim kesilir (ph_kit min Z = 0'a oturtur),
#          (2) kaynak ag hedef ucgen sayisina (Unity LOD0) indirilir, YENI UV acilir,
#          (3) renk / normal / puruzluluk yuksek cozunurluklu taramadan dusuk aga Cycles ile PISIRILIR (kenar tasmasi ile),
#          (4) istenirse renk soldurulur; sonuc <cikti>/<ad>/<ad>.gltf + textures/<ad>_diff_1k.jpg, _nor_gl_1k.jpg, _arm_1k.jpg.
# kullanim: python -I Doga_hazirla.py -- Doga_hazirla.json <kaynak_1k> <kaynak_2k> <cikti> [yalniz_bu_ad ...]
# json: [{"ad": "doga_x", "slug": "...", "kaynak": "1k"|"2k", "nesne": ["..."], "kes": 0.0, "tri": 2400, "px": 1024,
#         "doygunluk": 0.6, "parlaklik": 1.0, "kafes": 0.04}]
import sys, os, json, glob, math
import bpy, bmesh
import numpy as np
from PIL import Image, ImageEnhance

Image.MAX_IMAGE_PIXELS = None


def only(ob):
    for o in bpy.context.view_layer.objects:
        if o is not None:
            o.select_set(o is ob)
    bpy.context.view_layer.objects.active = ob


def tri_count(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def smooth(ob, angle=math.radians(42)):
    me = ob.data
    bm = bmesh.new(); bm.from_mesh(me)
    for f in bm.faces:
        f.smooth = True
    for e in bm.edges:
        e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0.0) < angle
    bm.to_mesh(me); bm.free(); me.update()


def mark_charts(ob, iters, small):
    """Yuzleri yumusatilmis normalin baskin eksenine gore 6 yonde kumeler, kucuk kumeleri komsusuna katar, kume sinirlarini dikis yapar."""
    me = ob.data
    bm = bmesh.new(); bm.from_mesh(me); bm.faces.ensure_lookup_table()
    nf = len(bm.faces)
    N = np.array([f.normal[:] for f in bm.faces]); A = np.array([f.calc_area() for f in bm.faces])[:, None]
    pairs = np.array([(e.link_faces[0].index, e.link_faces[1].index) for e in bm.edges if len(e.link_faces) == 2])
    S = N * A
    for _ in range(iters):
        T = S.copy()
        np.add.at(T, pairs[:, 0], S[pairs[:, 1]]); np.add.at(T, pairs[:, 1], S[pairs[:, 0]])
        S = T / (np.linalg.norm(T, axis=1, keepdims=True) + 1e-12) * A
    D = S / (np.linalg.norm(S, axis=1, keepdims=True) + 1e-12)
    axes = np.array([[1, 0, 0], [-1, 0, 0], [0, 1, 0], [0, -1, 0], [0, 0, 1], [0, 0, -1]], float)
    lab = (D @ axes.T).argmax(1)
    nb = [[] for _ in range(nf)]
    for a_, b_ in pairs:
        nb[a_].append(b_); nb[b_].append(a_)
    for _round in range(40):
        comp = -np.ones(nf, int); sizes = []
        for i in range(nf):
            if comp[i] >= 0:
                continue
            c = len(sizes); st = [i]; comp[i] = c; n = 0
            while st:
                x = st.pop(); n += 1
                for y in nb[x]:
                    if comp[y] < 0 and lab[y] == lab[x]:
                        comp[y] = c; st.append(y)
            sizes.append(n)
        lim = max(6, small * nf); changed = False
        for c in np.argsort(sizes):
            if sizes[c] >= lim:
                break
            idx = np.where(comp == c)[0]; votes = {}
            for x in idx:
                for y in nb[x]:
                    if comp[y] != c:
                        votes[lab[y]] = votes.get(lab[y], 0) + 1
            if votes:
                lab[idx] = max(votes, key=votes.get); changed = True
        if not changed:
            break
    for e in bm.edges:
        lf = e.link_faces
        e.seam = bool(len(lf) == 2 and comp[lf[0].index] != comp[lf[1].index])
    bm.to_mesh(me); bm.free(); me.update()
    return len(sizes)


def main():
    a = sys.argv[sys.argv.index('--') + 1:]
    cfg = json.load(open(a[0], encoding='utf-8')); roots = {'1k': a[1], '2k': a[2]}; out_root = a[3]; pick = set(a[4:])
    for e in cfg:
        ad = e['ad']
        if pick and ad not in pick:
            continue
        sdir = os.path.join(roots[e.get('kaynak', '1k')], e['slug'])
        g = glob.glob(os.path.join(sdir, '*.gltf'))
        if not g:
            print('YOK', ad, e['slug']); continue
        bpy.ops.wm.read_factory_settings(use_empty=True)
        sc = bpy.context.scene
        bpy.ops.import_scene.gltf(filepath=g[0])
        meshes = [o for o in bpy.data.objects if o.type == 'MESH']
        if e.get('nesne'):
            meshes = [o for o in meshes if o.name in e['nesne']]
        if not meshes:
            print('MESH YOK', ad, [o.name for o in bpy.data.objects]); continue
        for o in bpy.data.objects:
            o.select_set(o in meshes)
        bpy.context.view_layer.objects.active = meshes[0]
        bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        if len(meshes) > 1:
            bpy.ops.object.join()
        hi = bpy.context.view_layer.objects.active
        for o in list(bpy.data.objects):
            if o is not hi:
                bpy.data.objects.remove(o)
        me = hi.data
        while me.color_attributes:
            me.color_attributes.remove(me.color_attributes[0])
        V = np.array([v.co[:] for v in me.vertices]); size = float((V.max(0) - V.min(0)).max())
        n0 = tri_count(hi)
        bm = bmesh.new(); bm.from_mesh(me)
        bmesh.ops.remove_doubles(bm, verts=bm.verts[:], dist=size * 1e-5)
        if e.get('kes') is not None:
            bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, float(e['kes'])), plane_no=(0, 0, 1),
                                   clear_inner=True, clear_outer=False)
        # kucuk kopuk parcalari at (tarama kirintilari): en buyuk adanin %2'sinden kucuk adalar
        seen = set(); islands = []
        for f in bm.faces:
            if f in seen:
                continue
            st = [f]; seen.add(f); isl = []
            while st:
                x = st.pop(); isl.append(x)
                for ed in x.edges:
                    for y in ed.link_faces:
                        if y not in seen:
                            seen.add(y); st.append(y)
            islands.append(isl)
        big = max(len(i) for i in islands); lim = float(e.get('ada', 0.02)) * big
        dead = [f for i in islands if len(i) < lim for f in i]
        if dead:
            bmesh.ops.delete(bm, geom=dead, context='FACES')
        bm.to_mesh(me); bm.free(); me.update()
        V = np.array([v.co[:] for v in me.vertices]); size = float((V.max(0) - V.min(0)).max())
        smooth(hi, math.radians(180))
        # ---- dusuk ag
        lo = hi.copy(); lo.data = hi.data.copy(); lo.name = ad; lo.data.name = ad; sc.collection.objects.link(lo)
        only(lo)
        n = tri_count(lo); target = int(e.get('tri', 2400))
        if n > target:
            m = lo.modifiers.new('dec', 'DECIMATE'); m.ratio = target / n; m.use_collapse_triangulate = True
            bpy.ops.object.modifier_apply(modifier='dec')
        smooth(lo)
        while lo.data.uv_layers:
            lo.data.uv_layers.remove(lo.data.uv_layers[0])
        lo.data.uv_layers.new(name='UVMap')
        charts = mark_charts(lo, int(e.get('yumusat', 25)), float(e.get('kucuk_ada', 0.02)))
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
        bpy.ops.uv.unwrap(method='ANGLE_BASED', margin=float(e.get('uv_bosluk', 0.02)))
        bpy.ops.uv.select_all(action='SELECT')
        bpy.ops.uv.pack_islands(margin=float(e.get('uv_bosluk', 0.02)), rotate=True)
        bpy.ops.object.mode_set(mode='OBJECT')
        # ---- pisirme
        px = int(e.get('px', 1024))
        od = os.path.join(out_root, ad); td = os.path.join(od, 'textures'); os.makedirs(td, exist_ok=True)
        lo.data.materials.clear()
        mat = bpy.data.materials.new(ad); mat.use_nodes = True; nt = mat.node_tree
        bsdf = next(x for x in nt.nodes if x.type == 'BSDF_PRINCIPLED')
        bn = nt.nodes.new('ShaderNodeTexImage'); nt.nodes.active = bn
        lo.data.materials.append(mat)
        sc.render.engine = 'CYCLES'; sc.cycles.device = 'CPU'; sc.render.threads_mode = 'FIXED'; sc.render.threads = 3
        k = float(e.get('kafes', 0.03)) * size
        paths = {}
        for key, typ, samples in (('diff', 'DIFFUSE', 4), ('nor', 'NORMAL', 2), ('rough', 'ROUGHNESS', 1)):
            img = bpy.data.images.new(f'{ad}_{key}', px, px, alpha=False, float_buffer=False)
            if key != 'diff':
                img.colorspace_settings.name = 'Non-Color'
            bn.image = img
            sc.cycles.samples = samples
            hi.select_set(True); lo.select_set(True); bpy.context.view_layer.objects.active = lo
            kw = dict(type=typ, use_selected_to_active=True, cage_extrusion=k, max_ray_distance=k * 2.5, margin=max(4, px // 48), margin_type='EXTEND')
            if typ == 'DIFFUSE':
                kw['pass_filter'] = {'COLOR'}
            if typ == 'NORMAL':
                kw['normal_space'] = 'TANGENT'
            bpy.ops.object.bake(**kw)
            arr = np.zeros(px * px * 4, np.float32); img.pixels.foreach_get(arr); arr = arr.reshape(px, px, 4)[::-1, :, :3]
            im = Image.fromarray((np.clip(arr, 0, 1) * 255 + 0.5).astype(np.uint8), 'RGB')
            if key == 'diff':
                if e.get('doygunluk') is not None:
                    im = ImageEnhance.Color(im).enhance(float(e['doygunluk']))
                if e.get('parlaklik') is not None:
                    im = ImageEnhance.Brightness(im).enhance(float(e['parlaklik']))
                paths['diff'] = os.path.join(td, f'{ad}_diff_1k.jpg'); im.save(paths['diff'], quality=94)
            elif key == 'nor':
                paths['nor'] = os.path.join(td, f'{ad}_nor_gl_1k.jpg'); im.save(paths['nor'], quality=94)
            else:
                r = im.convert('L')
                paths['arm'] = os.path.join(td, f'{ad}_arm_1k.jpg')
                Image.merge('RGB', (Image.new('L', r.size, 255), r, Image.new('L', r.size, 0))).save(paths['arm'], quality=90)
        # ---- yalin malzeme + disa aktarim
        nt.nodes.remove(bn)
        tc = nt.nodes.new('ShaderNodeTexImage'); tc.image = bpy.data.images.load(paths['diff'])
        nt.links.new(tc.outputs['Color'], bsdf.inputs['Base Color'])
        tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = bpy.data.images.load(paths['nor']); tn.image.colorspace_settings.name = 'Non-Color'
        nm = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(tn.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], bsdf.inputs['Normal'])
        ta = nt.nodes.new('ShaderNodeTexImage'); ta.image = bpy.data.images.load(paths['arm']); ta.image.colorspace_settings.name = 'Non-Color'
        sp = nt.nodes.new('ShaderNodeSeparateColor'); nt.links.new(ta.outputs['Color'], sp.inputs['Color'])
        nt.links.new(sp.outputs['Green'], bsdf.inputs['Roughness']); nt.links.new(sp.outputs['Blue'], bsdf.inputs['Metallic'])
        only(lo)
        for f in glob.glob(os.path.join(od, '*.gltf')) + glob.glob(os.path.join(od, '*.bin')):
            os.remove(f)
        bpy.ops.export_scene.gltf(filepath=os.path.join(od, ad + '.gltf'), export_format='GLTF_SEPARATE', use_selection=True,
                                  export_keep_originals=True, export_yup=True, export_animations=False, export_apply=True)
        V = np.array([v.co[:] for v in lo.data.vertices])
        dcol = np.asarray(Image.open(paths['diff']).convert('RGB')).reshape(-1, 3).mean(0).round(0).tolist()
        print('HAZIR', ad, 'ucgen', n0, '->', tri_count(lo), 'boyut', (V.max(0) - V.min(0)).round(2).tolist(), 'minZ', round(float(V[:, 2].min()), 3),
              'atilan ada yuzu', len(dead), 'UV adasi', charts, 'ort renk', dcol, flush=True)


main()

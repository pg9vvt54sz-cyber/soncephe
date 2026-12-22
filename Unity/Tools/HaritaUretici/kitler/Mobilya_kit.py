# SON CEPHE - "Mobilya" kiti için ph_kit.py çatalı (ph_kit.py ile AYNI çıktı düzeni ve kayıt alanları).
# Farklar (mobilyada ince borular/çıtalar olduğu için gerekli):
#   1) içe aktarılan mesh önce KAYNAKLANIR (glTF, UV dikişlerinde köşeleri ayırır; kaynaksız azaltma yırtık bırakır),
#   2) model başına hazırlık: "kucuk_at": 0.08 (köşegeni bundan küçük kopuk parçalar atılır: cıvata, tel),
#      "hazirlik": "hastane_yatagi" | "tekerlekli" (aşağıdaki özel fonksiyonlar),
#   3) kayda "yer", "arka" (duvara dayanan yerel yüz, Blender uzayı), "arka_three", "arka_unity", "taban" [x, y] eklenir.
# kullanım: python -I Mobilya_kit.py -- <kit.json> <kaynak_klasör> <çıktı_klasör>
import sys, os, json, math, glob
import bpy, bmesh
import numpy as np
from mathutils import Vector
from PIL import Image

Image.MAX_IMAGE_PIXELS = None


def tri_count(ob):
    return sum(len(p.vertices) - 2 for p in ob.data.polygons)


def only(ob):
    for o in bpy.context.view_layer.objects:
        if o is not None:
            o.select_set(o is ob)
    bpy.context.view_layer.objects.active = ob


def decimated(src, name, target, coll, planar_first=False):
    if src.get('parca'):
        return decimated_parts(src, name, target, coll)
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; ob.data.name = name
    coll.objects.link(ob)
    n = tri_count(ob)
    if n > target:
        only(ob)
        m = ob.modifiers.new('dec', 'DECIMATE'); m.ratio = max(0.002, target / n); m.use_collapse_triangulate = True
        bpy.ops.object.modifier_apply(modifier='dec')
    smooth(ob)
    return ob


def smooth(ob, angle=math.radians(42)):
    me = ob.data
    bm = bmesh.new(); bm.from_mesh(me)
    for f in bm.faces:
        f.smooth = True
    for e in bm.edges:
        if len(e.link_faces) == 2:
            e.smooth = e.calc_face_angle(0.0) < angle
        else:
            e.smooth = False
    bm.to_mesh(me); bm.free(); me.update()


def loose_parts(bm):
    """kopuk parçalar: [(köşeler, yüzler)]"""
    bm.verts.ensure_lookup_table(); seen = set(); parts = []
    for v in bm.verts:
        if v.index in seen:
            continue
        st = [v]; seen.add(v.index); vs = []
        while st:
            a = st.pop(); vs.append(a)
            for e in a.link_edges:
                b = e.other_vert(a)
                if b.index not in seen:
                    seen.add(b.index); st.append(b)
        fs = {f for x in vs for f in x.link_faces}
        parts.append((vs, fs))
    return parts


def part_box(vs):
    P = np.array([v.co[:] for v in vs]); return P.min(0), P.max(0)


def weld(ob, dist=1e-5):
    bm = bmesh.new(); bm.from_mesh(ob.data); n = len(bm.verts)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=dist)
    bm.to_mesh(ob.data); bm.free(); ob.data.update()
    return n - len(ob.data.vertices)


def drop_small(ob, diag, keep_box=None):
    """köşegeni diag'dan küçük kopuk parçaları at; atılan üçgen sayısı"""
    bm = bmesh.new(); bm.from_mesh(ob.data); dead = []; nf = 0
    for vs, fs in loose_parts(bm):
        mn, mx = part_box(vs)
        if np.linalg.norm(mx - mn) < diag:
            dead += vs; nf += len(fs)
    bmesh.ops.delete(bm, geom=dead, context='VERTS')
    bm.to_mesh(ob.data); bm.free(); ob.data.update()
    return nf


def import_parts(src_root, slug, pick):
    """başka bir Poly Haven modelinden seçilen kopuk parçaları ayrı nesne olarak getir (malzemesiyle)"""
    before = set(bpy.data.objects)
    bpy.ops.import_scene.gltf(filepath=glob.glob(os.path.join(src_root, slug, '*.gltf'))[0])
    new = [o for o in bpy.data.objects if o not in before]
    meshes = [o for o in new if o.type == 'MESH']
    for o in bpy.context.view_layer.objects:
        o.select_set(o in meshes)
    bpy.context.view_layer.objects.active = meshes[0]
    bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    if len(meshes) > 1:
        bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active
    for o in new:
        if o is not ob and o.name in bpy.data.objects:
            bpy.data.objects.remove(o)
    weld(ob)
    while ob.data.color_attributes:
        ob.data.color_attributes.remove(ob.data.color_attributes[0])
    bm = bmesh.new(); bm.from_mesh(ob.data); dead = []
    for vs, fs in loose_parts(bm):
        mn, mx = part_box(vs)
        if not pick(mn, mx, len(fs)):
            dead += vs
    bmesh.ops.delete(bm, geom=dead, context='VERTS')
    bm.to_mesh(ob.data); bm.free(); ob.data.update()
    return ob


def prep_hastane_yatagi(ob, mc, src_root, report):
    """old_bed_frame: yay teli ağı (45 bin üçgen, azaltınca çöp olur) atılır; yalnız baş/ayak ucu ve yan kirişler kalır.
    Üstüne vintage_day_bed'in gerçek şiltesi ve yastığı (aynı kit atlasındaki karo) boyuna çevrilip oturtulur."""
    drop_small(ob, 0.5)
    m = import_parts(src_root, 'vintage_day_bed',
                     lambda mn, mx, nf: (mx[0] - mn[0] > 1.5 and 0.3 < mn[2] and mx[2] < 0.6 and nf > 400) or
                                        (mx[0] - mn[0] < 0.9 and mn[2] > 0.4 and mx[2] < 0.8 and nf > 400))
    me = m.data
    V = np.array([v.co[:] for v in me.vertices]); mn = V.min(0); mx = V.max(0)
    # şilte uzun ekseni x -> y (90 derece), 0.80 x 1.84 m, alt yüzü kirişlerin üstüne (z = 0.40)
    c = (mn + mx) / 2
    W = np.zeros_like(V)
    W[:, 0] = -(V[:, 1] - c[1]) * (0.80 / (mx[1] - mn[1]))
    W[:, 1] = (V[:, 0] - c[0]) * (1.84 / (mx[0] - mn[0]))
    W[:, 2] = (V[:, 2] - mn[2]) * 0.9 + 0.40
    me.vertices.foreach_set('co', W.ravel()); me.update()
    # şiltenin altı açık olmasın: en alt halkayı kapatan düz yüz yerine basit çözüm - alt sınır kenarlarını doldur
    bm = bmesh.new(); bm.from_mesh(me)
    be = [e for e in bm.edges if e.is_boundary]
    if be:
        try:
            bmesh.ops.holes_fill(bm, edges=be, sides=0)
        except Exception as ex:
            report.append(f'{mc["ad"]}: şilte altı kapatılamadı ({ex})')
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free(); me.update()
    for o in bpy.context.view_layer.objects:
        o.select_set(o is ob or o is m)
    bpy.context.view_layer.objects.active = ob
    bpy.ops.object.join()
    return bpy.context.view_layer.objects.active


def prep_tekerlekli(ob, mc, src_root, report):
    """wheelchair_01 (40 bin üçgen, 155 kopuk parça): tek geçişte azaltınca boru iskelet ve çemberler parçalanıyor.
    - cıvata/somun gibi küçük parçalar atılır,
    - 2 mm'lik 36 jant teli yerine tekerlek başına 9 tane 3 kenarlı ince çubuk (6 üçgen) üretilir,
    - kalan her parçaya KENDİ üçgen payı yazılır (yüz özniteliği "pid" + nesne özelliği "parca");
      decimated() bu payları hedefe oranlayıp parça parça azaltır."""
    drop_small(ob, float(mc.get('kucuk_at', 0.105)))
    me = ob.data
    bm = bmesh.new(); bm.from_mesh(me)
    uvl = bm.loops.layers.uv.active
    pidl = bm.faces.layers.int.new('pid')
    base = {}; spokes = {1: [], -1: []}; pid = 0
    for vs, fs in loose_parts(bm):
        mn, mx = part_box(vs); d = mx - mn; diag = float(np.linalg.norm(d)); area = sum(f.calc_area() for f in fs); nf = len(fs)
        if area < 0.004 and 0.2 < diag < 0.3 and nf <= 110:
            spokes[1 if (mn[0] + mx[0]) > 0 else -1].append((vs, fs)); continue
        thin_x = d[0] < 0.07 and max(d[1], d[2]) > 0.55
        if diag > 1.2:
            t = int(mc.get('govde_tri', 240))           # boru iskelet
        elif thin_x and area > 0.15:
            t = 84                                       # arka lastik
        elif thin_x:
            t = 40                                       # jant / el çemberi
        elif area > 0.4:
            t = 24                                       # oturak, sırtlık
        elif area > 0.2:
            t = 16                                       # yan panel
        elif nf >= 700:
            t = 26                                       # ön teker lastiği / göbeği
        else:
            t = 8
        pid += 1; base[str(pid)] = min(t, nf)
        for f in fs:
            f[pidl] = pid
    r = 0.004; dead = []
    for side, lst in spokes.items():
        if not lst:
            continue
        C = np.mean([v.co[:] for vs, fs in lst for v in vs], axis=0)
        def ang(it):
            c = np.mean([v.co[:] for v in it[0]], axis=0) - C
            return math.atan2(c[2], c[1])
        lst.sort(key=ang)
        for k, (vs, fs) in enumerate(lst):
            dead += vs
            if k % 2:
                continue
            P = np.array([v.co[:] for v in vs]); c = P.mean(0)
            u, sv, vt = np.linalg.svd(P - c, full_matrices=False); ax = vt[0]
            tproj = (P - c) @ ax; a = c + ax * tproj.min(); b = c + ax * tproj.max()
            n1 = np.cross(ax, [1.0, 0.0, 0.0]); n1 /= np.linalg.norm(n1); n2 = np.cross(ax, n1)
            uv = next(iter(fs)).loops[0][uvl].uv.copy()
            ring = []
            for q in (a, b):
                ring.append([bm.verts.new(Vector(q + r * (math.cos(t_) * n1 + math.sin(t_) * n2))) for t_ in (0.0, 2.094, 4.189)])
            pid += 1; nfaces = []
            for i3 in range(3):
                j3 = (i3 + 1) % 3
                f = bm.faces.new((ring[0][i3], ring[0][j3], ring[1][j3], ring[1][i3])); nfaces.append(f)
                f[pidl] = pid
                for lp in f.loops:
                    lp[uvl].uv = uv
            bmesh.ops.recalc_face_normals(bm, faces=nfaces)
            base[str(pid)] = 6
    bmesh.ops.delete(bm, geom=list(set(dead)), context='VERTS')
    bm.to_mesh(me); bm.free(); me.update()
    ob['parca'] = json.dumps(base)
    return ob


def decimated_parts(src, name, target, coll):
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; ob.data.name = name
    coll.objects.link(ob)
    base = json.loads(src['parca']); k = target / max(1, sum(base.values()))
    only(ob)
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.mesh.separate(type='LOOSE')
    bpy.ops.object.mode_set(mode='OBJECT')
    pieces = [o for o in bpy.context.view_layer.objects if o.select_get()]
    if ob not in pieces:
        pieces.append(ob)
    for p in pieces:
        pid = p.data.attributes['pid'].data[0].value if len(p.data.polygons) else 0
        t = max(4, int(round(base.get(str(pid), 8) * k))); n = tri_count(p)
        if n > t:
            only(p)
            m = p.modifiers.new('dec', 'DECIMATE'); m.ratio = max(0.002, t / n); m.use_collapse_triangulate = True
            bpy.ops.object.modifier_apply(modifier='dec')
    for o in bpy.context.view_layer.objects:
        o.select_set(o in pieces)
    bpy.context.view_layer.objects.active = ob
    bpy.ops.object.join()
    ob = bpy.context.view_layer.objects.active; ob.name = name; ob.data.name = name
    a = ob.data.attributes.get('pid')
    if a:
        ob.data.attributes.remove(a)
    if 'parca' in ob:
        del ob['parca']
    smooth(ob)
    return ob


PREP = {'hastane_yatagi': prep_hastane_yatagi, 'tekerlekli': prep_tekerlekli}


def mat_images(mat):
    """diff / nor / arm / alpha dosya yolları (TEX_IMAGE düğümlerinin dosya adından)."""
    out = {}
    if not mat or not mat.node_tree:
        return out
    for n in mat.node_tree.nodes:
        if n.type != 'TEX_IMAGE' or not n.image:
            continue
        p = bpy.path.abspath(n.image.filepath); b = os.path.basename(p).lower()
        for key, tags in (('nor', ('_nor_gl_', '_nor_')), ('arm', ('_arm_',)), ('diff', ('_diff_', '_col_', '_color_', '_albedo_'))):
            if any(t in b for t in tags) and key not in out:
                out[key] = p
    if 'diff' in out:
        d = out['diff']
        for cand in (d.replace('_diff_', '_alpha_'), d.replace('_diff_', '_Alpha_'), d.replace('_diff_', '_opacity_')):
            if cand != d and os.path.exists(cand):
                out['alpha'] = cand
    return out


class Atlas:
    def __init__(self, size):
        self.size = size; self.free = [(0, 0, size)]; self.tiles = {}

    def alloc(self, key, ts):
        if key in self.tiles:
            return self.tiles[key]
        self.free.sort(key=lambda f: (f[2], f[1], f[0]))
        for i, (x, y, s) in enumerate(self.free):
            if s >= ts:
                self.free.pop(i)
                while s > ts:
                    s //= 2
                    self.free += [(x + s, y, s), (x, y + s, s), (x + s, y + s, s)]
                self.tiles[key] = (x, y, ts)
                return self.tiles[key]
        raise RuntimeError(f'atlas doldu: {key} ({ts})')


def main():
    a = sys.argv[sys.argv.index('--') + 1:]
    cfg = json.load(open(a[0], encoding='utf-8')); src_root, out = a[1], a[2]
    kit = cfg['kit']; A = int(cfg.get('atlas', 2048)); alfa = bool(cfg.get('alfa', False))
    matname = f'PH_{kit}'
    for d in ('web', 'unity/Proplar', f'unity/Textures', 'onizleme'):
        os.makedirs(os.path.join(out, d), exist_ok=True)
    bpy.ops.wm.read_factory_settings(use_empty=True)
    sc = bpy.context.scene; root = sc.collection
    atlas = Atlas(A)
    srcs = []          # (cfg, kaynak nesne, {malzeme indeksi: doku anahtarı})
    texsets = {}       # anahtar -> dosyalar
    report = []
    for mc in cfg['models']:
        ad = mc['ad']; d = os.path.join(src_root, mc['slug'])
        g = glob.glob(os.path.join(d, '*.gltf'))
        if not g:
            report.append(f'{ad}: kaynak yok ({mc["slug"]})'); continue
        before = set(bpy.data.objects)
        bpy.ops.import_scene.gltf(filepath=g[0])
        new = [o for o in bpy.data.objects if o not in before]
        new_names = [o.name for o in new]
        meshes = [o for o in new if o.type == 'MESH']
        if mc.get('nesne'):
            meshes = [o for o in meshes if o.name in mc['nesne']]
        if not meshes:
            report.append(f'{ad}: mesh bulunamadı'); continue
        for o in new:
            o.select_set(False)
        for o in meshes:
            o.select_set(True)
        bpy.context.view_layer.objects.active = meshes[0]
        bpy.ops.object.parent_clear(type='CLEAR_KEEP_TRANSFORM')
        bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
        if len(meshes) > 1:
            bpy.ops.object.join()
        ob = bpy.context.view_layer.objects.active
        keep = ob.name
        for nm_ in new_names:
            o = bpy.data.objects.get(nm_)
            if o is not None and nm_ != keep:
                bpy.data.objects.remove(o)
        bpy.context.view_layer.update()
        nw = weld(ob)
        if mc.get('hazirlik'):
            ob = PREP[mc['hazirlik']](ob, mc, src_root, report)
        elif mc.get('kucuk_at'):
            drop_small(ob, float(mc['kucuk_at']))
        me = ob.data
        # atılacak malzemeler
        drop = [i for i, m in enumerate(me.materials) if m and any(t.lower() in m.name.lower() for t in mc.get('at', []))]
        if drop:
            bm = bmesh.new(); bm.from_mesh(me)
            bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in drop], context='FACES')
            bm.to_mesh(me); bm.free()
        # doku setleri ve karolar
        ts = int(mc.get('tile', 512)); mmap = {}
        used = sorted({p.material_index for p in me.polygons})
        for i in used:
            im = mat_images(me.materials[i] if i < len(me.materials) else None)
            if 'diff' not in im:
                report.append(f'{ad}: malzeme {i} için renk dokusu yok'); continue
            key = im['diff']; texsets[key] = im; atlas.alloc(key, ts); mmap[i] = key
        # köşe renkleri atılır (three.js'te ayrı malzeme kopyasına yol açar, Unity'de de kullanılmıyor)
        while me.color_attributes:
            me.color_attributes.remove(me.color_attributes[0])
        # ölçek + zemine oturtma
        V = np.array([v.co[:] for v in me.vertices]); mn = V.min(0); mx = V.max(0); dim = mx - mn
        if 'yukseklik' in mc:
            s = mc['yukseklik'] / dim[2]
        elif 'uzunluk' in mc:
            s = mc['uzunluk'] / max(dim[0], dim[1])
        else:
            s = float(mc.get('olcek', 1.0))
        c = np.array([(mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2, mn[2]])
        V2 = (V - c) * s
        me.vertices.foreach_set('co', V2.ravel()); me.update()
        # UV -> atlas
        uvl = me.uv_layers.active
        if uvl is None:
            report.append(f'{ad}: UV yok'); continue
        uv = np.zeros(len(me.loops) * 2); uvl.data.foreach_get('uv', uv); uv = uv.reshape(-1, 2)
        lo, hi = uv.min(0), uv.max(0)
        if lo.min() < -0.02 or hi.max() > 1.02:
            report.append(f'{ad}: UV 0..1 dışında ({lo.round(2).tolist()}..{hi.round(2).tolist()}), mod alındı')
            uv = uv - np.floor(uv)
        uv = np.clip(uv, 0, 1)
        for p in me.polygons:
            key = mmap.get(p.material_index)
            if key is None:
                continue
            x, y, t = atlas.tiles[key]
            sl = slice(p.loop_start, p.loop_start + p.loop_total)
            uv[sl, 0] = (x + 0.5 + uv[sl, 0] * (t - 1)) / A
            uv[sl, 1] = 1.0 - (y + t - 0.5 - uv[sl, 1] * (t - 1)) / A
        uvl.data.foreach_set('uv', uv.ravel())
        ob.name = f'{ad}_SRC'; me.name = ob.name
        srcs.append((mc, ob, s, (V2.min(0), V2.max(0))))
        print('OK', ad, tri_count(ob), 'üçgen', 'ölçek', round(s, 3), 'boyut', (V2.max(0) - V2.min(0)).round(2).tolist(), flush=True)

    # ---- atlas görüntüleri
    col = Image.new('RGBA' if alfa else 'RGB', (A, A), (90, 90, 90, 255) if alfa else (90, 90, 90))
    nor = Image.new('RGB', (A // 2, A // 2), (128, 128, 255))
    arm = Image.new('RGB', (A // 2, A // 2), (255, 200, 0))
    for key, (x, y, t) in atlas.tiles.items():
        im = texsets[key]
        d = Image.open(im['diff']).convert('RGB').resize((t, t), Image.LANCZOS)
        if alfa:
            if 'alpha' in im:
                al = Image.open(im['alpha']).convert('L').resize((t, t), Image.LANCZOS)
            else:
                al = Image.new('L', (t, t), 255)
            d.putalpha(al)
        col.paste(d, (x, y))
        if 'nor' in im:
            nor.paste(Image.open(im['nor']).convert('RGB').resize((t // 2, t // 2), Image.LANCZOS), (x // 2, y // 2))
        if 'arm' in im:
            arm.paste(Image.open(im['arm']).convert('RGB').resize((t // 2, t // 2), Image.LANCZOS), (x // 2, y // 2))
    tdir = os.path.join(out, 'unity/Textures')
    web_col = os.path.join(out, 'web', f'{matname}_col.' + ('png' if alfa else 'jpg'))
    web_nor = os.path.join(out, 'web', f'{matname}_nor.jpg'); web_arm = os.path.join(out, 'web', f'{matname}_arm.jpg')
    if alfa:
        # saydam piksellerin rengini kenardaki renkle doldur (mip sızıntısı olmasın)
        arr = np.asarray(col).copy(); rgb = arr[..., :3].astype(np.float32); al = arr[..., 3]
        from scipy import ndimage
        mask = al > 96
        if mask.any() and not mask.all():
            idx = ndimage.distance_transform_edt(~mask, return_distances=False, return_indices=True)
            rgb = rgb[idx[0], idx[1]]
        arr[..., :3] = rgb.astype(np.uint8); col = Image.fromarray(arr, 'RGBA')
        col.save(web_col); col.save(os.path.join(tdir, f'{matname}_BaseColor.png'))
    else:
        col.save(web_col, quality=86); col.save(os.path.join(tdir, f'{matname}_BaseColor.jpg'), quality=92)
    nor.save(web_nor, quality=88); nor.save(os.path.join(tdir, f'{matname}_Normal.png'))
    arm.save(web_arm, quality=84)
    an = np.asarray(arm).astype(np.uint8)
    ms = np.zeros((A // 2, A // 2, 4), np.uint8); ms[..., 0] = an[..., 2]; ms[..., 1] = an[..., 2]; ms[..., 2] = an[..., 2]; ms[..., 3] = 255 - an[..., 1]
    Image.fromarray(ms, 'RGBA').save(os.path.join(tdir, f'{matname}_MetallicSmoothness.png'))

    # ---- ortak malzeme
    mat = bpy.data.materials.new(matname); mat.use_nodes = True
    nt = mat.node_tree; bsdf = next(n for n in nt.nodes if n.type == 'BSDF_PRINCIPLED')
    tc = nt.nodes.new('ShaderNodeTexImage'); tc.image = bpy.data.images.load(web_col)
    nt.links.new(tc.outputs['Color'], bsdf.inputs['Base Color'])
    if alfa:
        nt.links.new(tc.outputs['Alpha'], bsdf.inputs['Alpha'])
        try:
            mat.blend_method = 'CLIP'; mat.alpha_threshold = 0.5
        except Exception:
            pass
    mat.use_backface_culling = not alfa
    tn = nt.nodes.new('ShaderNodeTexImage'); tn.image = bpy.data.images.load(web_nor); tn.image.colorspace_settings.name = 'Non-Color'
    nm = nt.nodes.new('ShaderNodeNormalMap'); nt.links.new(tn.outputs['Color'], nm.inputs['Color']); nt.links.new(nm.outputs['Normal'], bsdf.inputs['Normal'])
    # ARM haritası web GLB'sine gömülmez (telefon belleği); pürüzlülük kit başına sabit. Unity tarafında MetallicSmoothness dokusu var.
    bsdf.inputs['Roughness'].default_value = float(cfg.get('puruz', 0.82)); bsdf.inputs['Metallic'].default_value = float(cfg.get('metal', 0.0))

    # ---- LOD'lar, web meshleri, FBX
    info = {}
    webc = bpy.data.collections.new('web'); root.children.link(webc)
    for mc, ob, s, (mn, mx) in srcs:
        ad = mc['ad']; t = mc.get('tri', [600, 2500, 800, 150])
        ob.data.materials.clear(); ob.data.materials.append(mat)
        for p in ob.data.polygons:
            p.material_index = 0
        coll = bpy.data.collections.new(ad); root.children.link(coll)
        w = decimated(ob, ad, t[0], webc)
        l0 = decimated(ob, f'{ad}_LOD0', t[1], coll)
        objs = {'LOD0': l0}
        if tri_count(l0) > t[2] * 1.3:
            objs['LOD1'] = decimated(ob, f'{ad}_LOD1', t[2], coll)
        if tri_count(l0) > t[3] * 1.5 and t[3] > 0:
            objs['LOD2'] = decimated(ob, f'{ad}_LOD2', t[3], coll)
        colk = mc.get('col', 'box')
        if colk == 'box':
            bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
            for v in bm.verts:
                v.co = Vector(((mn[0] + mx[0]) / 2 + v.co.x * (mx[0] - mn[0]), (mn[1] + mx[1]) / 2 + v.co.y * (mx[1] - mn[1]),
                               (mn[2] + mx[2]) / 2 + v.co.z * (mx[2] - mn[2])))
            cm = bpy.data.meshes.new(f'{ad}_COL'); bm.to_mesh(cm); bm.free()
            co = bpy.data.objects.new(f'{ad}_COL', cm); coll.objects.link(co); objs['COL'] = co
        elif colk == 'mesh':
            co = decimated(ob, f'{ad}_COL', int(mc.get('col_tri', 200)), coll); co.data.materials.clear(); objs['COL'] = co
        for o in bpy.context.view_layer.objects:
            o.select_set(o.name in [x.name for x in objs.values()])
        bpy.context.view_layer.objects.active = l0
        bpy.ops.export_scene.fbx(filepath=os.path.join(out, 'unity/Proplar', f'{ad}.fbx'), use_selection=True, object_types={'MESH'},
                                 apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y',
                                 path_mode='STRIP', mesh_smooth_type='FACE', bake_space_transform=True, add_leaf_bones=False)
        e = dict(name=ad, cat=mc.get('kat', 'prop'), dims=[round(float(v), 2) for v in (mx - mn)],
                 # Unity = (-x, z, -y) (bgen/pgen ile aynı dönüşüm: FBX -Z ileri, Y yukarı)
                 bounds_unity=[[round(float(-mn[0]), 3), round(float(mn[2]), 3), round(float(-mn[1]), 3)],
                               [round(float(-mx[0]), 3), round(float(mx[2]), 3), round(float(-mx[1]), 3)]],
                 tris=dict({k: tri_count(o) for k, o in objs.items()}, WEB=tri_count(w)), col=colk, lights=[],
                 mat=matname, slug=mc['slug'], scale=round(float(s), 4),
                 notes=mc.get('not') or f'Poly Haven "{mc["slug"]}" (CC0)')
        # yerleşim bilgisi: Blender (x, y, z) -> three.js (x, z, -y), Unity (-x, z, -y)
        arka = mc.get('arka', '+y')
        e['yer'] = mc.get('yer', 'zemin'); e['arka'] = arka
        e['arka_three'] = {'+y': '-z', '-y': '+z', '+x': '+x', '-x': '-x'}[arka]
        e['arka_unity'] = {'+y': '-z', '-y': '+z', '+x': '-x', '-x': '+x'}[arka]
        e['taban'] = [round(float(mx[0] - mn[0]), 2), round(float(mx[1] - mn[1]), 2)]
        if mc.get('duvara'):
            e['duvara'] = mc['duvara']
        if 'isik' in mc:
            x, y, z = mc['isik']
            e['lights'] = [dict(pos=[round(-x * s, 3), round(z * s, 3), round(-y * s, 3)], kind='sokak', range=16, intensity=1.0, flicker=False)]
        info[ad] = e
        for o in objs.values():
            o.hide_render = True; o.hide_set(True)
        ob.hide_render = True; ob.hide_set(True)

    # ---- web GLB (yalnız web meshleri, tek malzeme)
    for o in bpy.context.view_layer.objects:
        o.select_set(False)
    for o in webc.objects:
        o.select_set(True)
    if webc.objects:
        bpy.context.view_layer.objects.active = webc.objects[0]
        kw = dict(filepath=os.path.join(out, 'web', f'Kit_{kit}.glb'), export_format='GLB', use_selection=True, export_apply=True,
                  export_yup=True, export_animations=False, export_cameras=False, export_lights=False, export_tangents=False,
                  export_image_format='WEBP' if alfa else 'JPEG')
        try:
            bpy.ops.export_scene.gltf(**kw, export_image_quality=82)
        except TypeError:
            bpy.ops.export_scene.gltf(**kw)

    # ---- önizleme: web meshleri yan yana
    try:
        x = 0.0; gap = 0.4; row_h = 0.0; placed = []
        for o in webc.objects:
            d = o.dimensions
            o.location.x = x + d.x / 2; x += d.x + gap + d.x * 0.15; placed.append(o); row_h = max(row_h, d.z)
        W = max(x, 1.0)
        sc.render.engine = 'BLENDER_WORKBENCH'
        sh = sc.display.shading; sh.light = 'STUDIO'; sh.color_type = 'TEXTURE'; sh.show_shadows = True; sh.show_cavity = True
        Hh = row_h * 1.25 + 0.6
        sc.render.resolution_x = 2400; sc.render.resolution_y = int(max(420, min(1500, 2400 * Hh / W)))
        sc.world = bpy.data.worlds.new('W')
        cd = bpy.data.cameras.new('C'); cam = bpy.data.objects.new('C', cd); root.objects.link(cam); sc.camera = cam
        cd.type = 'ORTHO'; cd.ortho_scale = max(W * 1.03, Hh * 2400 / sc.render.resolution_y)
        cx = W / 2 - gap / 2; tz = row_h * 0.5
        cam.location = Vector((cx, -80, tz + 80 * math.tan(math.radians(14))))
        cam.rotation_euler = (Vector((cx, 0, tz)) - cam.location).to_track_quat('-Z', 'Y').to_euler()
        sc.render.filepath = os.path.join(out, 'onizleme', f'Kit_{kit}.png')
        bpy.ops.render.render(write_still=True)
        for o in placed:
            o.location.x = 0
    except Exception as ex:
        report.append(f'önizleme başarısız: {ex}')

    man = dict(kit=kit, mat=matname, atlas=A, alfa=alfa, lisans='CC0 (Poly Haven, https://polyhaven.com/license)',
               web=dict(glb=f'Kit_{kit}.glb'), textures=dict(baseColor=f'{matname}_BaseColor.' + ('png' if alfa else 'jpg'),
                                                            normal=f'{matname}_Normal.png', ms=f'{matname}_MetallicSmoothness.png'),
               models=info, uyarilar=report)
    json.dump(man, open(os.path.join(out, f'kit_{kit}.json'), 'w', encoding='utf-8'), indent=1, ensure_ascii=False)
    print('KIT', kit, len(info), 'model; web GLB', os.path.getsize(os.path.join(out, 'web', f'Kit_{kit}.glb')) if webc.objects else 0, 'bayt')
    for r in report:
        print('UYARI', r)


main()

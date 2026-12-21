# SON CEPHE - road / sidewalk / median / crosswalk / bridge / river meshes from _harita_duzeni.json
# Rasterised at 0.5 m so overlapping roads never z-fight; runs merged into rectangles; exported per 256 m cell.
# Blender coords are built so that Unity gets (X=east, Y=up, Z=north): blender (x,y,z) = (-X, -Z, Y) relative to cell origin.
import sys, os, json, math, time
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
import numpy as np
from mathutils import Matrix, Vector
import bgen_core as C
from bgen_core import Acc, mdef, cyl, cbox
import bgen_run as RUN

ART = '/home/user/SonCephe/Assets/SonCephe/Art/Map'
DUZ = f'{ART}/Duzen'
OUT = f'{ART}/Yollar'
LAY = json.load(open(f'{DUZ}/_harita_duzeni.json'))
MAP = LAY['harita_m']; CELL = LAY['hucre_m']; H0 = LAY['zemin_yuksekligi']; WATER = LAY['su_seviyesi']
A = LAY['arazi']
HR = A['cozunurluk']
HM = np.fromfile(f'{DUZ}/{A["yukseklik_raw"]}', dtype='<u2').reshape(HR, HR).astype(np.float64) / 65535.0 * A['yukseklik_olcegi']
RES = 0.5
G = int(MAP / RES)

mdef('Yol_2Serit', 'Yol_2Serit')
mdef('Yol_YayaGecidi', 'Yol_YayaGecidi')
mdef('Cim', 'Cim')
mdef('Su', None, kind='water', color=(0.14, 0.22, 0.24, 0.85), smooth=0.95)
mdef('Kaldirim', 'Kaldirim')
mdef('Pasli_Metal', 'Yanik_Metal', (1.25, 0.85, 0.65))


def hgt(x, y):
    fx = min(max(x / MAP * (HR - 1), 0), HR - 1.001); fy = min(max(y / MAP * (HR - 1), 0), HR - 1.001)
    i, j = int(fy), int(fx); ty, tx = fy - i, fx - j
    return float(HM[i, j] * (1 - tx) * (1 - ty) + HM[i, j + 1] * tx * (1 - ty) + HM[i + 1, j] * (1 - tx) * ty + HM[i + 1, j + 1] * tx * ty)


roads = LAY['yollar']
by_id = {r['id']: r for r in roads}


def rect(r, half):
    if r['eksen'] == 'y':
        return (r['c'] - half, r['a0'], r['c'] + half, r['a1'])
    return (r['a0'], r['c'] - half, r['a1'], r['c'] + half)


# snap road ends onto crossing roads (T junctions / alleys stopping at a sidewalk)
for r in roads:
    for end in ('a0', 'a1'):
        e = r[end]
        best = None
        for s in roads:
            if s is r or s['eksen'] == r['eksen']:
                continue
            # s is perpendicular: its centre line coordinate along r's axis is s['c']
            if abs(s['c'] - e) <= s['toplam_yarim'] + 1.0 and s['a0'] - 1 <= r['c'] <= s['a1'] + 1:
                if best is None or abs(s['c'] - e) < abs(best - e):
                    best = s['c']
        if best is not None:
            r[end] = best


def cells(x0, y0, x1, y1):
    return (max(0, int(round(x0 / RES))), max(0, int(round(y0 / RES))), min(G, int(round(x1 / RES))), min(G, int(round(y1 / RES))))


K = np.zeros((G, G), np.int32)      # [y, x] class*1000 + road index
CNT = np.zeros((G, G), np.uint8)
RID = np.zeros((G, G), np.int16)
SIDE, MED, CAR, INT, CW, ALY = 4, 5, 1, 2, 3, 6
for i, r in enumerate(roads):
    if r['kaldirim'] > 0:
        a, b, c, d = cells(*rect(r, r['toplam_yarim']))
        K[b:d, a:c] = SIDE * 1000
for i, r in enumerate(roads):
    if r['refuj'] > 0:
        a, b, c, d = cells(*rect(r, r['refuj'] / 2))
        K[b:d, a:c] = MED * 1000
for i, r in enumerate(roads):
    hc = r['serit_yarim']
    strips = [(-hc, hc)] if r['refuj'] == 0 else [(-hc, -r['refuj'] / 2), (r['refuj'] / 2, hc)]
    for s0, s1 in strips:
        if r['eksen'] == 'y':
            a, b, c, d = cells(r['c'] + s0, r['a0'], r['c'] + s1, r['a1'])
        else:
            a, b, c, d = cells(r['a0'], r['c'] + s0, r['a1'], r['c'] + s1)
        CNT[b:d, a:c] += 1
        RID[b:d, a:c] = i
carr = CNT >= 1
K[carr] = np.where(CNT[carr] >= 2, INT * 1000, 0) + np.where(CNT[carr] == 1, CAR * 1000 + RID[carr], 0)
# alleys -> plain asphalt class
for i, r in enumerate(roads):
    if r['tur'] == 'sokak':
        K[K == CAR * 1000 + i] = ALY * 1000 + i
# crosswalk bands next to every intersection box on roads that have sidewalks
for I in LAY['kavsaklar']:
    if not I['yaya_gecidi']:
        continue
    r1, r2 = by_id[I['yollar'][0]], by_id[I['yollar'][1]]
    for R, S in ((r1, r2), (r2, r1)):
        if R['kaldirim'] <= 0:
            continue
        i = roads.index(R)
        p = I['pos'][1] if R['eksen'] == 'y' else I['pos'][0]
        for sgn in (-1, 1):
            b0 = p + sgn * (S['serit_yarim'] + 0.5); b1 = b0 + sgn * 4.0
            lo, hi = min(b0, b1), max(b0, b1)
            if R['eksen'] == 'y':
                a, b, c, d = cells(R['c'] - R['serit_yarim'], lo, R['c'] + R['serit_yarim'], hi)
            else:
                a, b, c, d = cells(lo, R['c'] - R['serit_yarim'], hi, R['c'] + R['serit_yarim'])
            sub = K[b:d, a:c]
            sub[sub == CAR * 1000 + i] = CW * 1000 + i
# bridges replace the road over the river
for B in LAY['kopruler']:
    a, b, c, d = cells(B['x'] - B['width'] / 2 - 6, B['y'] - B['length'] / 2, B['x'] + B['width'] / 2 + 6, B['y'] + B['length'] / 2)
    K[b:d, a:c] = 0
# river: nothing on water
riv = LAY['nehir']['merkez']
rx = np.array([p[0] for p in riv], float); ryv = np.array([p[1] for p in riv], float)
xs = (np.arange(G) + 0.5) * RES
ry_full = np.interp(xs, rx, ryv)
yy = (np.arange(G) + 0.5) * RES
for j in range(0, G, 64):
    pass
water_band = LAY['nehir']['genislik'] / 2 + 4
for jx in range(0, G, 256):
    seg = slice(jx, jx + 256)
    ymin = int(max(0, (ry_full[seg].min() - water_band) / RES)); ymax = int(min(G, (ry_full[seg].max() + water_band) / RES))
    sub = K[ymin:ymax, seg]
    dy = np.abs((np.arange(ymin, ymax)[:, None] + 0.5) * RES - ry_full[None, seg])
    sub[dy < water_band] = 0


def runs_rects(Kc, maxlen):
    """merge equal-key horizontal runs into rectangles (cell units, chunk-local)"""
    out = []
    openr = {}
    H, W = Kc.shape
    for r in range(H + 1):
        cur = {}
        if r < H:
            k = Kc[r]
            ch = np.flatnonzero(np.diff(k)) + 1
            starts = np.concatenate(([0], ch)); ends = np.concatenate((ch, [W]))
            for s, e in zip(starts, ends):
                key = int(k[s])
                if key == 0:
                    continue
                # split long runs
                for s2 in range(s, e, maxlen):
                    cur[(s2, min(e, s2 + maxlen), key)] = None
        for kk in list(openr):
            y0 = openr[kk]
            if kk not in cur or r - y0 >= maxlen:
                out.append((kk[0], y0, kk[1], r, kk[2]))
                del openr[kk]
        for kk in cur:
            if kk not in openr:
                openr[kk] = r
    return out


def emit(acc, col, rects, ox, oy):
    """rects in metres (map coords). Blender verts: (-(x-ox), -(y-oy), z)."""
    def V(x, y, z):
        return (-(x - ox), -(y - oy), z)
    ntri = 0
    for (x0, y0, x1, y1, key) in rects:
        cls, ri = key // 1000, key % 1000
        R = roads[ri] if cls in (CAR, CW, ALY) else None
        zs = [hgt(x0, y0), hgt(x1, y0), hgt(x1, y1), hgt(x0, y1)]
        if cls in (CAR, INT, CW, ALY):
            z = [q + 0.04 for q in zs]
            if cls == CAR:
                mat = 'Yol_2Serit'
                if R['eksen'] == 'y':
                    st = R['c'] - R['serit_yarim'] if (x0 + x1) / 2 < R['c'] else R['c'] + R['refuj'] / 2
                    uv = lambda x, y: ((x - st) / 7.0, y / 7.0)
                else:
                    st = R['c'] - R['serit_yarim'] if (y0 + y1) / 2 < R['c'] else R['c'] + R['refuj'] / 2
                    uv = lambda x, y: ((y - st) / 7.0, x / 7.0)
            elif cls == CW:
                mat = 'Yol_YayaGecidi'
                if R['eksen'] == 'y':
                    uv = lambda x, y, y0=y0: (x / 4.0, (y - y0) / 4.0)
                else:
                    uv = lambda x, y, x0=x0: (y / 4.0, (x - x0) / 4.0)
            else:
                mat = 'Asfalt'
                uv = lambda x, y: (x / 6.0, y / 6.0)
            P = [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
            acc.poly([V(p[0], p[1], z[k]) for k, p in enumerate(P)], mat, [uv(*p) for p in P])
            col.poly([V(p[0], p[1], z[k]) for k, p in enumerate(P)], 'COL', [(0, 0)] * 4)
            ntri += 2
        else:
            top = sum(zs) / 4 + (0.19 if cls == SIDE else 0.24)
            bot = min(zs) - 0.05
            mt = 'Kaldirim' if cls == SIDE else 'Cim'
            ms = {'+z': mt, 'side': 'Beton', '-z': 'Beton'}
            tmp = Acc()
            tmp.box((-(x1 - ox), -(y1 - oy), bot), (-(x0 - ox), -(y0 - oy), top), ms, skip=('-z',))
            acc.extend(tmp)
            c2 = Acc(); c2.box((-(x1 - ox), -(y1 - oy), bot), (-(x0 - ox), -(y0 - oy), top), 'COL', skip=('-z',)); col.extend(c2)
    return ntri


def river_chunk(acc, cx, cy, ox, oy):
    x0, x1 = cx * CELL, (cx + 1) * CELL
    hw = LAY['nehir']['genislik'] / 2 + 6
    xs_ = np.arange(x0, x1 + 0.1, 8.0)
    pts = [(x, float(np.interp(x, rx, ryv))) for x in xs_]
    if not any(cy * CELL - hw <= y <= (cy + 1) * CELL + hw for _, y in pts):
        return False
    for (xa, ya), (xb, yb) in zip(pts[:-1], pts[1:]):
        quad = [(xa, ya - hw), (xb, yb - hw), (xb, yb + hw), (xa, ya + hw)]
        cyq = (ya + yb) / 2
        if not (cy * CELL <= cyq < (cy + 1) * CELL):
            continue
        acc.poly([(-(x - ox), -(y - oy), WATER) for x, y in quad], 'Su', [(x / 20.0, y / 20.0) for x, y in quad])
    return True


def export(objs, path):
    for ob in bpy.context.scene.objects:
        ob.select_set(ob in objs)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, object_types={'MESH'}, apply_unit_scale=True,
                             apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y', path_mode='STRIP',
                             mesh_smooth_type='FACE', use_mesh_modifiers=False, bake_anim=False, bake_space_transform=True, add_leaf_bones=False)


# ------------------------------------------------------------------ bridges (local: axis along +Y north, origin = bridge centre at height 0)
def bridge(B):
    L, Wd = B['length'], B['width']
    zt = H0 + 0.04
    a = Acc(); col = Acc()
    hw = Wd / 2; cw = 3.5; walk = hw - cw
    segs = [(-L / 2, L / 2)] if not B['yikik'] else [(-L / 2, -13.0), (13.0, L / 2)]
    for y0, y1 in segs:
        # deck slab + road surface + walkways
        a.box((-hw, y0, zt - 0.9), (hw, y1, zt - 0.02), {'side': 'Beton', '+z': 'Beton', '-z': 'Beton_Koyu'})
        P = [(-cw, y0), (cw, y0), (cw, y1), (-cw, y1)]
        a.poly([(x, y, zt) for x, y in P], 'Yol_2Serit', [((x + cw) / 7.0, y / 7.0) for x, y in P])
        for s in (-1, 1):
            xa, xb = sorted((s * cw, s * hw))
            a.box((xa, y0, zt - 0.02), (xb, y1, zt + 0.17), {'+z': 'Kaldirim', 'side': 'Beton'})
            xp0, xp1 = sorted((s * (hw - 0.25), s * hw))
            a.box((xp0, y0, zt + 0.17), (xp1, y1, zt + 1.05), 'Beton')
            col.box((xp0, y0, zt - 0.9), (xp1, y1, zt + 1.05), 'COL')
        col.box((-hw, y0, zt - 0.9), (hw, y1, zt), 'COL')
        # girders
        for x in (-hw * 0.55, hw * 0.55):
            a.box((x - 0.4, y0, zt - 2.0), (x + 0.4, y1, zt - 0.9), 'Beton_Koyu')
    for yp in (-28.0, -14.0, 14.0, 28.0):
        zb = WATER - 6.0
        a.box((-hw + 0.8, yp - 0.7, zb), (hw - 0.8, yp + 0.7, zt - 2.0), 'Beton_Koyu')
        a.box((-hw + 0.4, yp - 0.9, zt - 2.4), (hw - 0.4, yp + 0.9, zt - 2.0), 'Beton')
        col.box((-hw + 0.8, yp - 0.7, zb), (hw - 0.8, yp + 0.7, zt - 2.0), 'COL')
    if B['yikik']:
        # fallen centre span: hinged at the north pier, nose in the river bed
        span = Acc(); sc = Acc()
        Ls = 24.0
        span.box((-hw, -Ls, -0.9), (hw, 0, -0.02), {'side': 'Beton', '-z': 'Beton_Koyu', '+z': 'Beton'})
        P = [(-cw, -Ls), (cw, -Ls), (cw, 0), (-cw, 0)]
        span.poly([(x, y, 0.0) for x, y in P], 'Yol_2Serit', [((x + cw) / 7.0, y / 7.0) for x, y in P])
        for s in (-1, 1):
            xp0, xp1 = sorted((s * (hw - 0.25), s * hw))
            span.box((xp0, -Ls * 0.6, 0.0), (xp1, 0, 1.0), 'Beton')
        sc.box((-hw, -Ls, -0.9), (hw, 0, 0.0), 'COL')
        drop = zt - (WATER - 3.0)
        ang = math.asin(min(0.95, drop / Ls))
        M = Matrix.Translation((0, 12.5, zt)) @ Matrix.Rotation(ang, 4, 'X') @ Matrix.Rotation(0.05, 4, 'Y')
        a.part(span, M); col.part(sc, M, 'COL')
        # broken stubs: jagged rebar at both gap edges
        import random
        rr = random.Random(5)
        for yedge, sgn in ((-13.0, 1), (13.0, -1)):
            for k in range(18):
                x = -hw + 0.4 + k * (Wd - 0.8) / 17
                z = zt - rr.uniform(0.2, 0.8)
                p0 = Vector((x, yedge, z)); p1 = p0 + Vector((rr.uniform(-0.2, 0.2), -sgn * rr.uniform(0.4, 1.4), rr.uniform(-0.5, 0.3)))
                tmp = Acc(); cyl(tmp, (0, 0, 0), 0.012, (p1 - p0).length, 'Pasli_Metal', seg=4)
                q = (p1 - p0).normalized().to_track_quat('Z', 'Y')
                a.part(tmp, Matrix.Translation(p0) @ q.to_matrix().to_4x4())
        for k in range(14):
            s = rr.uniform(0.4, 1.2)
            tmp = Acc(); cbox(tmp, (-s, -s * 0.7, 0), (s, s * 0.7, s * 0.6), rr.choice(['Beton', 'Beton_Koyu']), 0.05)
            a.part(tmp, Matrix.Translation((rr.uniform(-hw, hw), rr.uniform(-12, 12), WATER - 4.0 + rr.uniform(0, 1.2))) @ Matrix.Rotation(rr.random() * 6, 4, 'Z'))
    # rotate 180° about z so Unity gets +Z = north
    R = Matrix.Rotation(math.pi, 4, 'Z')
    fa = Acc(); fa.part(a, R); fc = Acc(); fc.part(col, R, 'COL')
    return fa, fc


if __name__ == '__main__':
    t0 = time.time()
    os.makedirs(OUT, exist_ok=True)
    meta = dict(hucreler=[], kopruler=[])
    n = MAP // CELL
    step = int(CELL / RES)
    for cy in range(n):
        for cx in range(n):
            Kc = K[cy * step:(cy + 1) * step, cx * step:(cx + 1) * step]
            rects_c = runs_rects(Kc, 32)
            ox, oy = cx * CELL, cy * CELL
            rects = [(ox + a * RES, oy + b * RES, ox + c * RES, oy + d * RES, k) for a, b, c, d, k in rects_c]
            RUN.reset()
            acc = Acc(); col = Acc(); wat = Acc()
            emit(acc, col, rects, ox, oy)
            has_w = river_chunk(wat, cx, cy, ox, oy)
            objs = []
            name = f'Yol_{cx}_{cy}'
            if acc.f:
                objs.append(RUN.make_obj(name, acc, (0, 0, 0)))
                objs.append(RUN.make_obj(name + '_COL', col, (0, 0, 0)))
            if wat.f:
                objs.append(RUN.make_obj(f'Nehir_{cx}_{cy}', wat, (0, 0, 0)))
            if not objs:
                continue
            export(objs, f'{OUT}/{name}.fbx')
            meta['hucreler'].append(dict(dosya=f'{name}.fbx', hucre=[cx, cy], koken=[ox, 0, oy], tris=acc.tris(), su=bool(wat.f)))
    for B in LAY['kopruler']:
        RUN.reset()
        a, c = bridge(B)
        o1 = RUN.make_obj(B['ad'], a, (0, 0, 0)); o2 = RUN.make_obj(B['ad'] + '_COL', c, (0, 0, 0))
        export([o1, o2], f'{OUT}/{B["ad"]}.fbx')
        meta['kopruler'].append(dict(dosya=f'{B["ad"]}.fbx', konum=[B['x'], 0, B['y']], tris=a.tris(), yikik=B['yikik']))
        # preview
        sc = RUN.setup_render((960, 540))
        sc.display.shading.color_type = 'MATERIAL'
        o2.hide_render = True
        RUN.render(fos.path.join(os.path.dirname(os.path.abspath(__file__)), 'onizleme', B['ad'] + '.png'), (40, 35, H0 + 14), (0, 0, H0 - 4), 28)
    json.dump(meta, open(f'{OUT}/_yollar.json', 'w'), indent=1, ensure_ascii=False)
    # merge material table
    mp = f'{ART}/_malzemeler.json'
    mt = json.load(open(mp)) if os.path.exists(mp) else {}
    for k, d in C.MATDEF.items():
        if k in mt:
            continue
        e = dict(kind=d.get('kind', 'opaque'))
        if d.get('tex'):
            e.update(tex=d['tex'], tint=[round(v, 3) for v in d['tint']], tile_m=d['tile'])
        if d.get('color'):
            e['color'] = list(d['color'])
        for q in ('smooth', 'metallic'):
            if q in d:
                e[q] = d[q]
        mt[k] = e
    json.dump(mt, open(mp, 'w'), indent=1, ensure_ascii=False)
    tot = sum(c['tris'] for c in meta['hucreler'])
    print('cells', len(meta['hucreler']), 'road tris', tot, 'bridges', [(b['dosya'], b['tris']) for b in meta['kopruler']], f'{time.time() - t0:.1f}s')

# SON CEPHE - building archetype plans
import math, random
from mathutils import Vector, Matrix
import bgen_core as C
from bgen_core import Acc, B, FH, ST, T_EXT, T_INT, CEIL, cbox, cyl, wall_boxes, rect_minus
from bgen_build import Building, DOOR_W, DOOR_H
import bgen_furn as FU

INT_TINTS = ['Ic_Beyaz', 'Ic_Krem', 'Ic_Mavi', 'Ic_Yesil', 'Ic_Pembe']


def area(r):
    return (r[2] - r[0]) * (r[3] - r[1])


def bsp_rooms(rect, n, rng, bdoors, min_dim=2.4):
    leaves = [dict(r=rect, doors=list(bdoors))]; parts = []
    guard = 0
    while len(leaves) < n and guard < 60:
        guard += 1
        leaves.sort(key=lambda l: area(l['r']), reverse=True)
        split = False
        for li, L in enumerate(leaves):
            x0, y0, x1, y1 = L['r']; w = x1 - x0; h = y1 - y0
            for ax in (['v', 'h'] if w >= h else ['h', 'v']):
                lo, hi = (x0, x1) if ax == 'v' else (y0, y1)
                if hi - lo < 2 * min_dim + T_INT:
                    continue
                for _ in range(12):
                    c = round((lo + (hi - lo) * rng.uniform(0.36, 0.64)) / 0.05) * 0.05
                    if c - T_INT / 2 - lo < min_dim or hi - (c + T_INT / 2) < min_dim:
                        continue
                    if any(abs((dx if ax == 'v' else dy) - c) < 0.8 for dx, dy in L['doors']):
                        continue
                    a0, a1 = (y0, y1) if ax == 'v' else (x0, x1)
                    du = round(rng.uniform(a0 + 0.75, a1 - 0.75) / 0.05) * 0.05
                    if ax == 'v':
                        A = dict(r=(x0, y0, c - T_INT / 2, y1), doors=[d for d in L['doors'] if d[0] < c] + [(c - T_INT / 2, du)])
                        Bq = dict(r=(c + T_INT / 2, y0, x1, y1), doors=[d for d in L['doors'] if d[0] >= c] + [(c + T_INT / 2, du)])
                        parts.append(('y', c, y0, y1, du))
                    else:
                        A = dict(r=(x0, y0, x1, c - T_INT / 2), doors=[d for d in L['doors'] if d[1] < c] + [(du, c - T_INT / 2)])
                        Bq = dict(r=(x0, c + T_INT / 2, x1, y1), doors=[d for d in L['doors'] if d[1] >= c] + [(du, c + T_INT / 2)])
                        parts.append(('x', c, x0, x1, du))
                    leaves[li:li + 1] = [A, Bq]
                    split = True
                    break
                if split:
                    break
            if split:
                break
        if not split:
            break
    return [l['r'] for l in leaves], parts


def assign_types(rooms, entry_pt):
    idx = sorted(range(len(rooms)), key=lambda i: area(rooms[i]))
    types = ['yatak'] * len(rooms)
    if len(rooms) >= 1: types[idx[-1]] = 'salon'
    if len(rooms) >= 3: types[idx[0]] = 'banyo'
    if len(rooms) >= 3: types[idx[1]] = 'mutfak'
    elif len(rooms) == 2: types[idx[0]] = 'mutfak'
    # entry room should be the living room
    ex, ey = entry_pt
    for i, r in enumerate(rooms):
        if r[0] - 0.2 <= ex <= r[2] + 0.2 and r[1] - 0.2 <= ey <= r[3] + 0.2:
            if types[i] == 'banyo' and len(rooms) > 3:
                j = types.index('salon'); types[i], types[j] = types[j], types[i]
            elif types[i] == 'banyo':
                j = types.index('salon'); types[i], types[j] = types[j], types[i]
            break
    return types


FLOOR_MAT = {'salon': 'Ahsap_Zemin', 'yatak': 'Ahsap_Zemin', 'mutfak': 'Fayans', 'banyo': 'Fayans_Mavi', 'hol': 'Fayans',
             'lobi': 'Fayans', 'dukkan': 'Fayans', 'depo': 'Beton', 'ofis': 'Ahsap_Zemin', 'sinif': 'Ahsap_Zemin',
             'hasta': 'Fayans', 'koridor': 'Fayans', 'kogus': 'Beton', 'fabrika': 'Beton'}


def floor_quad(b, rect, z, mat):
    b.floors.append((rect, z, mat))


def place_windows(b, level, side, ax, c, u0, u1, zf, rtype, rng, wtype='normal'):
    """windows evenly along an exterior span of a room"""
    span = u1 - u0
    if span < 1.2:
        return []
    if rtype == 'banyo':
        w, zb, zt = 0.6, zf + 1.6, zf + 2.2; n = 1
    elif rtype == 'mutfak':
        w, zb, zt = 1.2, zf + 1.1, zf + 2.3; n = max(1, int(span / 3.0))
    elif wtype == 'tall':
        w, zb, zt = 1.4, zf + 0.6, zf + 2.4; n = max(1, int(span / 2.6))
    elif wtype == 'strip':
        w, zb, zt = min(2.4, span - 0.8), zf + 1.0, zf + 2.3; n = max(1, int(span / 3.2))
    else:
        w, zb, zt = (1.3 if span >= 2.0 else 0.9), zf + 0.9, zf + 2.3; n = max(1, int(span / 2.8))
    out = []
    for i in range(n):
        m = u0 + span * (i + 0.5) / n
        o = dict(level=level, axis=ax, c=c, u0=m - w / 2, u1=m + w / 2, zb=zb, zt=zt, kind='window', ext=True, side=side)
        b.ops.append(o); out.append(o)
    return out


SIDE_DEF = None


def ext_sides(W, D):
    T = T_EXT
    # side: (axis, centre c, a0, a1, outward sign)
    return {'S': ('x', T / 2, 0.0, W, -1), 'N': ('x', D - T / 2, 0.0, W, +1),
            'W': ('y', T / 2, T, D - T, -1), 'E': ('y', W - T / 2, T, D - T, +1)}


def room_ext_spans(rect, W, D):
    x0, y0, x1, y1 = rect; T = T_EXT; out = []
    if abs(y0 - T) < 0.05: out.append(('S', x0, x1))
    if abs(y1 - (D - T)) < 0.05: out.append(('N', x0, x1))
    if abs(x0 - T) < 0.05: out.append(('W', y0, y1))
    if abs(x1 - (W - T)) < 0.05: out.append(('E', y0, y1))
    return out


def build_exterior(b, facade, plinth, inner, blind=(), parapet=True, roof_mat='Cati', penthouse=None, trims=True, levels=None,
                   zspans=None, plinth_h=0.45, lod1_roof=True):
    """exterior walls per level from registered ext openings, parapets, trims, LOD1 shells.
    zspans: optional [(level, z0, z1)] for non-standard storey heights"""
    W, D, F = b.W, b.D, b.F
    S = ext_sides(W, D)
    levels = levels if levels is not None else range(F)
    spans = zspans if zspans is not None else [(k, -1.0 if k == 0 else k * FH, (k + 1) * FH) for k in levels]
    for (k, z0, z1) in spans:
        zf = max(z0, 0.0)
        for sk, (ax, c, a0, a1, out) in S.items():
            ops = [(o['u0'], o['u1'], o['zb'], o['zt']) for o in b.ops if o.get('ext') and o['level'] == k and o['side'] == sk]
            mo, mi = (facade, inner) if out < 0 else (inner, facade)
            bands = []
            if k == 0 and plinth:
                bands.append((-1.0, plinth_h, plinth if out < 0 else None, plinth if out > 0 else None))
            b.boxes.extend(wall_boxes(ax, c, a0, a1, T_EXT, z0, z1, mo, mi, ops, bands, mat_end=facade, tag='ext'))
            # LOD1 shell (no openings) + dark window quads
            for bb in wall_boxes(ax, c, a0, a1, T_EXT, z0, z1, mo, mi, (), bands, mat_end=facade, tag='l1'):
                bb.vis = False; bb.col = False
                b.l1boxes.append(bb)
            for o in b.ops:
                if o.get('ext') and o['level'] == k and o['side'] == sk:
                    mid = (o['u0'] + o['u1']) / 2
                    oc = c + out * (T_EXT / 2 + 0.012)
                    if ax == 'x':
                        pts = [(o['u0'], oc, o['zb']), (o['u1'], oc, o['zb']), (o['u1'], oc, o['zt']), (o['u0'], oc, o['zt'])]
                        if out > 0: pts = pts[::-1]
                    else:
                        pts = [(oc, o['u1'], o['zb']), (oc, o['u0'], o['zb']), (oc, o['u0'], o['zt']), (oc, o['u1'], o['zt'])]
                        if out > 0: pts = pts[::-1]
                    if b.alive(*(b.pt(ax, c, mid) + (o['zb'],))):
                        b.l1.poly(pts, 'Pencere_Uzak')
        if trims and k >= 1 and zspans is None:
            e = 0.06
            for (mn, mx) in (((-e, -e, zf - ST), (W + e, 0.0, zf)), ((-e, D, zf - ST), (W + e, D + e, zf)),
                             ((-e, 0.0, zf - ST), (0.0, D, zf)), ((W, 0.0, zf - ST), (W + e, D, zf))):
                bb = B(mn, mx, 'Beton', col=False, lod1=True, tag='trim'); b.boxes.append(bb)
    # roof parapets
    zr = b.roofz
    if parapet:
        ph = 0.9
        for sk, (ax, c, a0, a1, out) in S.items():
            mo, mi = (facade, 'Beton') if out < 0 else ('Beton', facade)
            segs = [(a0, a1)]
            if penthouse and sk == 'N':
                px0, px1 = penthouse
                segs = [(a0, px0), (px1, a1)]
                hb = wall_boxes(ax, c, px0, px1, T_EXT, zr, zr + 2.75, mo, mi, (), (), mat_end=facade, tag='ph')
                for bb in hb:
                    bb.lod1 = True
                b.boxes.extend(hb)
            for (s0, s1) in segs:
                pb = wall_boxes(ax, c, s0, s1, T_EXT, zr, zr + ph, mo, mi, (), (), mat_end='Beton', tag='parapet')
                for bb in pb:
                    bb.lod1 = True
                b.boxes.extend(pb)
    # LOD1 roof
    if lod1_roof:
        b.l1boxes.append(B((0, 0, zr - 0.06), (W, D, zr), {'+z': roof_mat, 'side': facade}, vis=False, col=False))
    for bb in b.boxes:
        if bb.lod1:
            b.l1boxes.append(B(bb.mn, bb.mx, bb.mats, vis=False, col=False))


def slabs(b, holes_by_level, roof_mat='Cati', ground=True):
    W, D, F = b.W, b.D, b.F
    T = T_EXT
    if ground:
        b.boxes.append(B((T, T, -0.3), (W - T, D - T, 0.0), {'+z': 'Beton', 'side': 'Beton'}, tag='slab'))
    for k in range(1, F + 1):
        z = k * FH
        top = roof_mat if k == F else 'Beton'
        for r in rect_minus((T, T, W - T, D - T), holes_by_level.get(k, [])):
            b.boxes.append(B((r[0], r[1], z - ST), (r[2], r[3], z), {'+z': top, '-z': 'Tavan', 'side': 'Beton'}, tag='slab'))


def lod2_box(b, facade, roof_mat='Cati', top=None):
    W, D = b.W, b.D
    top = top if top is not None else b.F * FH + 0.9
    mats = {'+z': roof_mat, 'side': facade, '-z': facade}
    if b.collapse:
        region, zf, m = b.collapse
        b.l2.box((0, 0, -1.0), (W, D, zf), mats)
        for r in rect_minus((0, 0, W, D), [region]):
            b.l2.box((r[0], r[1], zf), (r[2], r[3], top), mats)
    else:
        b.l2.box((0, 0, -1.0), (W, D, top), mats)


def penthouse_core(b, cx, cy0, facade):
    """stair housing on the roof over a U core whose near end is at cy0 (core runs +y to the back wall)"""
    zr = b.F * FH; D = b.D
    hb = C.CORE_IW / 2
    x0, x1 = cx - hb - 0.15, cx + hb + 0.15
    # front wall with door
    b.door(b.F, 'x', cy0 - 0.075, cx - 0.5, cx + 0.5, zr, -1, 'Metal_Gri', 0.5, kind='cati', t=0.15)
    ops = [(cx - 0.5, cx + 0.5, zr, zr + DOOR_H)]
    for bb in wall_boxes('x', cy0 - 0.075, x0, x1, 0.15, zr, zr + 2.75, facade, 'Beton', ops, (), mat_end=facade, tag='ph'):
        bb.lod1 = True; b.boxes.append(bb)
    for xc in (x0 + 0.075, x1 - 0.075):
        for bb in wall_boxes('y', xc, cy0 - 0.15, D - T_EXT, 0.15, zr, zr + 2.75, facade if xc < cx else 'Beton', 'Beton' if xc < cx else facade, (), (), mat_end=facade, tag='ph'):
            bb.lod1 = True; b.boxes.append(bb)
    bb = B((x0 - 0.1, cy0 - 0.35, zr + 2.75), (x1 + 0.1, D, zr + 2.95), {'+z': 'Cati', '-z': 'Tavan', 'side': 'Beton'}, lod1=True, tag='ph')
    b.boxes.append(bb)
    b.entr.append(('roof', (cx, cy0 - 1.0, zr)))
    return (x0, x1)


def roof_props(b, keepout, rng, n=None):
    """water tanks, AC units, antennas on a flat roof"""
    zr = b.F * FH; W, D = b.W, b.D
    n = n if n is not None else rng.randint(2, 6)
    placed = list(keepout)
    for i in range(n):
        kind = rng.choice(['tank', 'tank', 'klima', 'klima', 'anten', 'canak'])
        for _ in range(10):
            x = rng.uniform(1.0, W - 1.0); y = rng.uniform(1.0, D - 1.0)
            s = 1.3 if kind == 'tank' else 0.8
            r = (x - s / 2, y - s / 2, x + s / 2, y + s / 2)
            if any(r[0] < q[2] + 0.6 and r[2] > q[0] - 0.6 and r[1] < q[3] + 0.6 and r[3] > q[1] - 0.6 for q in placed):
                continue
            if not b.alive(x, y, zr + 0.5):
                continue
            a = b.det
            if kind == 'tank':
                for sx in (-0.45, 0.4):
                    a.box((x + sx, y - 0.55, zr), (x + sx + 0.05, y + 0.55, zr + 0.5), 'Metal_Gri')
                cyl(a, (x - 0.65, y, zr + 0.5), 0.5, 1.3, rng.choice(['Metal_Beyaz', 'Metal_Gri', 'Metal_Mavi']), 12, axis='x')
                b.colx.append(((x - 0.65, y - 0.55, zr), (x + 0.65, y + 0.55, zr + 1.5)))
            elif kind == 'klima':
                cbox(a, (x - 0.4, y - 0.15, zr), (x + 0.4, y + 0.15, zr + 0.6), 'Metal_Beyaz', 0.02)
                cyl(a, (x, y - 0.151, zr + 0.3), 0.2, 0.005, 'Siyah_Plastik', 10, axis='y')
                b.colx.append(((x - 0.4, y - 0.15, zr), (x + 0.4, y + 0.15, zr + 0.6)))
            elif kind == 'anten':
                cyl(a, (x, y, zr), 0.02, 2.5, 'Metal_Gri', 5)
                for k in range(4):
                    a.box((x - 0.4 + k * 0.05, y - 0.01, zr + 2.0 + k * 0.1), (x + 0.4 - k * 0.05, y + 0.01, zr + 2.02 + k * 0.1), 'Metal_Gri')
            else:
                cyl(a, (x, y, zr), 0.03, 0.8, 'Metal_Gri', 5)
                cyl(a, (x, y - 0.05, zr + 0.8), 0.35, 0.12, 'Metal_Beyaz', 12, axis='y', r2=0.05)
            placed.append(r)
            break
    if rng.random() < 0.5:
        b.loot.append((W * rng.uniform(0.3, 0.7), D * 0.15 + 0.5, zr + 0.02, 'cati'))


# ================================================================== APARTMENT
def apartment(name, W, D, F, seed, ground='lobby', facade='Siva_Bej', plinth='Beton_Koyu', damage=0, balcony=True,
              blind=(), roof=True):
    b = Building(name, 'apartman' if ground == 'lobby' else 'apartman_dukkan', W, D, F, seed)
    rng = b.rng
    T = T_EXT; hb = C.CORE_IW / 2; bw = 0.15
    cx = round(W / 2 / 0.05) * 0.05
    cy1 = D - T; cy0 = cy1 - C.CORE_IL
    ax0, ax1 = T, cx - hb - bw
    bx0, bx1 = cx + hb + bw, W - T
    yd = round(((T + cy0) / 2) / 0.05) * 0.05
    mir = lambda x: 2 * cx - x
    n = max(2, min(5, int((ax1 - ax0) * (D - 2 * T) / 11.0)))
    roomsL, partsL = bsp_rooms((ax0, T, ax1, D - T), n, rng, [(ax1, yd)])
    roomsR = [(mir(r[2]), r[1], mir(r[0]), r[3]) for r in roomsL]
    partsR = []
    for (ax, c, a0, a1, du) in partsL:
        if ax == 'y':
            partsR.append((ax, mir(c), a0, a1, du))
        else:
            partsR.append((ax, c, mir(a1), mir(a0), mir(du)))
    typesL = assign_types(roomsL, (ax1, yd))
    typesR = typesL[:]
    hall_mat_lo, hall_mat_hi = rng.choice([('Ic_Yesil', 'Ic_Beyaz'), ('Ic_Mavi', 'Ic_Beyaz'), ('Ic_Krem', 'Ic_Beyaz')])
    hall_bands = [(0.0, 1.3, None, None)]
    # ---------------------------------------------------------------- per floor interiors
    for k in range(F):
        zf = k * FH
        shop = (k == 0 and ground == 'shops')
        hall = (cx - hb, T, cx + hb, cy0)
        b.rooms.append(dict(level=k, rect=hall, type='lobi' if k == 0 else 'hol', z=zf))
        floor_quad(b, (cx - hb, T, cx + hb, cy0 + C.NEAR_L), zf, 'Fayans')
        for side, (rooms, parts, types, rx0, rx1, bandx, swing) in (('L', (roomsL, partsL, typesL, ax0, ax1, cx - hb - bw / 2, -1)),
                                                                   ('R', (roomsR, partsR, typesR, bx0, bx1, cx + hb + bw / 2, +1))):
            tint = rng.choice(INT_TINTS)
            if shop:
                ys = round(min(T + 6.0, T + 0.62 * (D - 2 * T)) / 0.05) * 0.05
                r_shop = (rx0, T, rx1, ys - T_INT / 2); r_dep = (rx0, ys + T_INT / 2, rx1, D - T)
                du = round(rng.uniform(rx0 + 0.8, rx1 - 0.8) / 0.05) * 0.05
                b.door(k, 'x', ys, du - 0.45, du + 0.45, zf, rng.choice([-1, 1]), 'Ahsap_Koyu', 0.6)
                b.boxes.extend(wall_boxes('x', ys, rx0, rx1, T_INT, zf, zf + CEIL, 'Ic_Beyaz', 'Ic_Beyaz',
                                          [(du - 0.45, du + 0.45, zf, zf + DOOR_H)], tag='int'))
                b.rooms.append(dict(level=k, rect=r_shop, type='dukkan', z=zf))
                b.rooms.append(dict(level=k, rect=r_dep, type='depo', z=zf))
                floor_quad(b, r_shop, zf, 'Fayans'); floor_quad(b, r_dep, zf, 'Beton')
                # storefront(s)
                wv = rx1 - rx0
                nst = 2 if wv > 4.8 else 1
                for i in range(nst):
                    m = rx0 + wv * (i + 0.5) / nst
                    sw = min(3.0, wv / nst - 0.8)
                    b.ops.append(dict(level=k, axis='x', c=T / 2, u0=m - sw / 2, u1=m + sw / 2, zb=zf, zt=zf + 2.7, kind='store', ext=True, side='S', first=(i == 0)))
                    b.entr.append(('shop', (m, -1.2, 0.0)))
                # side / back windows of shop rooms
                for (rr, rt) in ((r_shop, 'dukkan'), (r_dep, 'depo')):
                    for (sk, u0, u1) in room_ext_spans(rr, W, D):
                        if sk in blind or sk == 'S':
                            continue
                        ax, c, a0, a1, out = ext_sides(W, D)[sk]
                        place_windows(b, k, sk, ax, c, u0 + 0.3, u1 - 0.3, zf, rt, rng, 'strip' if rt == 'depo' else 'normal')
                hall_ops = []
                if r_dep[1] < yd < r_dep[3]:
                    b.door(k, 'y', bandx, yd - 0.45, yd + 0.45, zf, swing, 'Metal_Gri', 0.7, t=bw)
                    hall_ops.append((yd - 0.45, yd + 0.45, zf, zf + DOOR_H))
            else:
                for (ax, c, a0, a1, du) in parts:
                    sw = rng.choice([-1, 1])
                    b.door(k, ax, c, du - 0.45, du + 0.45, zf, sw, rng.choice(['Ahsap', 'Ahsap_Koyu', 'Metal_Beyaz']), 0.75 - 0.15 * damage)
                    b.boxes.extend(wall_boxes(ax, c, a0, a1, T_INT, zf, zf + CEIL, tint, tint,
                                              [(du - 0.45, du + 0.45, zf, zf + DOOR_H)], tag='int'))
                for r, t in zip(rooms, types):
                    b.rooms.append(dict(level=k, rect=r, type=t, z=zf))
                    floor_quad(b, r, zf, FLOOR_MAT[t])
                    for (sk, u0, u1) in room_ext_spans(r, W, D):
                        if sk in blind:
                            continue
                        ax, c, a0, a1, out = ext_sides(W, D)[sk]
                        wins = place_windows(b, k, sk, ax, c, u0 + 0.35, u1 - 0.35, zf, t, rng)
                        if balcony and k >= 1 and sk == 'S' and t == 'salon' and wins:
                            o = wins[0]
                            m = (o['u0'] + o['u1']) / 2
                            o.update(u0=m - 0.45, u1=m + 0.45, zb=zf, zt=zf + 2.15, kind='balc')
                            bx_0 = max(m - 1.4, r[0] - 0.1); bx_1 = min(m + 1.4, r[2] + 0.1)
                            bb = B((bx_0, -1.2, zf - 0.18), (bx_1, 0.0, zf), {'+z': 'Beton', 'side': facade, '-z': facade}, lod1=True, tag='balc')
                            b.boxes.append(bb)
                            for wbx in (wall_boxes('x', -1.15, bx_0, bx_1, 0.1, zf, zf + 1.0, facade, facade, tag='balc') +
                                        wall_boxes('y', bx_0 + 0.05, -1.1, 0.0, 0.1, zf, zf + 1.0, facade, facade, tag='balc') +
                                        wall_boxes('y', bx_1 - 0.05, -1.1, 0.0, 0.1, zf, zf + 1.0, facade, facade, tag='balc')):
                                wbx.lod1 = True; b.boxes.append(wbx)
                            b.extent[1] = min(b.extent[1], -1.3)
                b.door(k, 'y', bandx, yd - 0.45, yd + 0.45, zf, swing, rng.choice(['Metal_Gri', 'Ahsap_Koyu']), 0.7 - 0.15 * damage, kind='daire', t=bw)
                hall_ops = [(yd - 0.45, yd + 0.45, zf, zf + DOOR_H)]
            mats = (tint, hall_mat_hi) if side == 'L' else (hall_mat_hi, tint)
            bands = [(zf, zf + 1.3, None, hall_mat_lo)] if side == 'L' else [(zf, zf + 1.3, hall_mat_lo, None)]
            b.boxes.extend(wall_boxes('y', bandx, T, D - T, bw, zf, zf + CEIL, mats[0], mats[1], hall_ops, bands, mat_end=hall_mat_hi, tag='band'))
        # hall front opening
        if k == 0:
            for (u0, u1, hl) in ((cx - 0.8, cx, True), (cx, cx + 0.8, False)):
                b.add_open(0, 'x', T / 2, u0, u1, 0.0, 2.4, 'door', ext=True, side='S')
                if rng.random() < 0.6:
                    b.doors.append(dict(level=0, axis='x', c=T / 2, u0=u0, u1=u1, z=0.0, h=2.38, swing=+1, hinge_lo=hl, mat='Metal_Gri', kind='bina'))
            b.entr.append(('main', (cx, -1.2, 0.0)))
            cb = B((cx - 1.3, -1.1, 2.6), (cx + 1.3, 0.0, 2.78), {'side': 'Beton'}, lod1=True, tag='canopy')
            b.boxes.append(cb)
        else:
            b.ops.append(dict(level=k, axis='x', c=T / 2, u0=cx - 0.6, u1=cx + 0.6, zb=zf + 1.0, zt=zf + 2.2, kind='window', ext=True, side='S'))
    # ---------------------------------------------------------------- damage holes
    if damage >= 1:
        for _ in range(rng.randint(1, 2 + 2 * damage)):
            k = rng.randrange(F); sk = rng.choice(['S', 'N', 'W', 'E'])
            if sk in blind:
                continue
            ax, c, a0, a1, out = ext_sides(W, D)[sk]
            w = rng.uniform(1.0, 2.6); zb = k * FH + rng.uniform(0.25, 1.0); zt = min(k * FH + rng.uniform(1.9, 2.6), k * FH + 2.65)
            for _t in range(12):
                u = rng.uniform(a0 + 0.6 + w / 2, a1 - 0.6 - w / 2)
                if all(u + w / 2 < o['u0'] - 0.25 or u - w / 2 > o['u1'] + 0.25 for o in b.ops if o.get('ext') and o['level'] == k and o['side'] == sk):
                    # avoid partition junctions (interior walls meeting this exterior wall)
                    o = dict(level=k, axis=ax, c=c, u0=u - w / 2, u1=u + w / 2, zb=zb, zt=zt, kind='hole', ext=True, side=sk)
                    b.ops.append(o)
                    break
    # ---------------------------------------------------------------- stairs, slabs, exterior
    hole = C.stair_core(b.boxes, cx, cy0, 0.0, 'Beton', 'Beton', hall_mat_hi, F)
    slabs(b, {k: [hole] for k in range(1, F + 1)})
    ph = penthouse_core(b, cx, cy0, facade) if roof else None
    if damage >= 1 and F >= 2 and rng.random() < 0.3 * damage:
        pass
    build_exterior(b, facade, plinth, 'Ic_Beyaz', blind, penthouse=ph)
    # partial collapse (damage 2+): a corner away from the stair core
    if damage >= 2 and F >= 2:
        left = rng.random() < 0.5; front = rng.random() < 0.5
        xc = (cx - hb - 0.6) * rng.uniform(0.55, 0.95)
        yc = D * rng.uniform(0.4, 0.65)
        if left:
            reg_x = (-3.0, min(xc, cx - hb - 0.5))
        else:
            reg_x = (max(W - xc, cx + hb + 0.5), W + 3.0)
        reg_y = (-3.0, yc) if front else (yc, D + 3.0)
        m = max(1, F - rng.randint(1, min(3, F - 1)))
        b.set_collapse((reg_x[0], reg_y[0], reg_x[1], reg_y[1]), m)
        b.apply_collapse()
        b.notes.append(f'çökmüş köşe: kat {m} ve üstü')
    # ---------------------------------------------------------------- details
    S = ext_sides(W, D)
    for o in b.ops:
        if o.get('ext'):
            out = S[o['side']][4]
            if o['kind'] == 'window':
                b.window_detail(o, out, rng.choice(['Metal_Beyaz', 'Metal_Beyaz', 'Ahsap_Koyu']))
            elif o['kind'] == 'hole':
                if b.alive(*(b.pt(o['axis'], o['c'], (o['u0'] + o['u1']) / 2) + (o['zb'],))):
                    b.hole_rims(o, out)
            elif o['kind'] == 'store':
                storefront_detail(b, o, rng)
        elif o['kind'] == 'door':
            b.door_frame(o)
    if roof:
        roof_props(b, [(cx - hb - 0.6, cy0 - 1.5, cx + hb + 0.6, D)], rng)
    # ---------------------------------------------------------------- furniture
    for room in b.rooms:
        if room['type'] in ('hol', 'lobi'):
            continue
        keys = [k for k, p in FU.ROOM_SETS.get(room['type'], []) if rng.random() < p]
        b.furnish(room, keys, rng, debris=0.3 + 0.25 * damage)
    lod2_box(b, facade)
    b.facade = facade
    return b


def storefront_detail(b, o, rng):
    """roll-up shutter box + shutter at random height"""
    a = b.det; c = o['c']; u0, u1, zb, zt = o['u0'], o['u1'], o['zb'], o['zt']
    a.box((u0 - 0.05, c - T_EXT / 2 - 0.3, zt), (u1 + 0.05, c - T_EXT / 2, zt + 0.3), 'Metal_Gri')
    state = rng.random()
    if o.get('first'):
        state = state * 0.74   # at least one passable storefront per shop
    if state < 0.45:
        return  # open / torn off
    bottom = zb + (2.0 if state < 0.75 else 1.1)
    bend = rng.uniform(-0.15, 0.15) if state < 0.75 else 0.0
    yo = c - T_EXT / 2 - 0.1
    n = 6
    for i in range(n):
        ua = u0 + (u1 - u0) * i / n; ub = u0 + (u1 - u0) * (i + 1) / n
        sag = bend * math.sin(math.pi * (i + 0.5) / n)
        a.box((ua, yo - 0.02, bottom + sag), (ub, yo + 0.02, zt), 'Metal_Gri')
    b.colx.append(((u0, yo - 0.03, bottom), (u1, yo + 0.03, zt)))
    b.notes.append('kepenk yarı/aşağı' if state >= 0.75 else 'kepenk yarı açık')

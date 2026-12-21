# SON CEPHE - more building archetypes: corridor blocks (school / hospital / barracks / HQ), houses,
# shop rows, warehouses / factories, parking garage, gas station, watch tower
import math, random
from mathutils import Vector, Matrix
import bgen_core as C
from bgen_core import Acc, B, FH, ST, T_EXT, T_INT, CEIL, cbox, cyl, wall_boxes, rect_minus
from bgen_build import Building, DOOR_W, DOOR_H
import bgen_furn as FU
from bgen_plans import (bsp_rooms, assign_types, FLOOR_MAT, floor_quad, place_windows, ext_sides, room_ext_spans,
                        build_exterior, slabs, lod2_box, penthouse_core, roof_props, storefront_detail, INT_TINTS)

FLOOR_MAT.update({'wc': 'Fayans', 'resepsiyon': 'Fayans', 'yemekhane': 'Fayans', 'cephanelik': 'Beton',
                  'depo_buyuk': 'Beton', 'fabrika_buyuk': 'Beton', 'garaj': 'Beton', 'otopark': 'Beton', 'kule': 'Beton'})
NO_FURN = ('koridor', 'hol', 'lobi', 'otopark', 'kule')


def snap(v, s=0.05):
    return round(v / s) * s


# ------------------------------------------------------------------ shared helpers
def ext_door(b, level, side, u0, u1, zf=0.0, mat='Metal_Gri', p_leaf=0.6, h=DOOR_H, kind='bina'):
    ax, c, a0, a1, out = ext_sides(b.W, b.D)[side]
    b.add_open(level, ax, c, u0, u1, zf, zf + h, 'door', ext=True, side=side)
    b.ops[-1]['t'] = T_EXT
    if b.rng.random() < p_leaf:
        b.doors.append(dict(level=level, axis=ax, c=c, u0=u0, u1=u1, z=zf, h=h - 0.02, swing=-out,
                            hinge_lo=b.rng.random() < 0.5, mat=mat, kind=kind))
    m = (u0 + u1) / 2
    p = {'S': (m, -1.2), 'N': (m, b.D + 1.2), 'W': (-1.2, m), 'E': (b.W + 1.2, m)}[side]
    if zf < 0.5:
        b.entr.append(('door', (p[0], p[1], 0.0)))


def idoor(b, k, ax, c, u, zf, mat=None, p=0.7, kind='ic', t=T_INT, w=0.9):
    mat = mat or b.rng.choice(['Ahsap', 'Ahsap_Koyu', 'Metal_Beyaz'])
    b.door(k, ax, c, u - w / 2, u + w / 2, zf, b.rng.choice([-1, 1]), mat, p, kind=kind, t=t)
    return (u - w / 2, u + w / 2, zf, zf + DOOR_H)


def iwall(b, ax, c, a0, a1, zf, mats, ops=(), t=T_INT, h=CEIL, tag='int', bands=(), mat_end=None):
    b.boxes.extend(wall_boxes(ax, c, a0, a1, t, zf, zf + h, mats[0], mats[1], list(ops), list(bands), mat_end=mat_end, tag=tag))


def finish_details(b, frames=('Metal_Beyaz', 'Metal_Beyaz', 'Ahsap_Koyu')):
    S = ext_sides(b.W, b.D); rng = b.rng
    for o in b.ops:
        if o.get('noframe'):
            continue
        if o.get('ext'):
            out = S[o['side']][4]
            if o['kind'] == 'window':
                b.window_detail(o, out, rng.choice(frames))
            elif o['kind'] == 'hole':
                if b.alive(*(b.pt(o['axis'], o['c'], (o['u0'] + o['u1']) / 2) + (o['zb'],))):
                    b.hole_rims(o, out)
            elif o['kind'] == 'store':
                storefront_detail(b, o, rng)
            elif o['kind'] == 'door':
                b.door_frame(o, T_EXT)
            elif o['kind'] == 'gate':
                gate_detail(b, o, out)
        elif o['kind'] == 'door':
            b.door_frame(o)


def damage_holes(b, damage, blind=(), spans=None, zmax_rel=2.65):
    """random breaches in exterior walls; spans = [(level, zf)]"""
    rng = b.rng; W, D = b.W, b.D
    spans = spans or [(k, k * FH) for k in range(b.F)]
    for _ in range(rng.randint(1, 2 + 2 * damage)):
        k, zf = rng.choice(spans); sk = rng.choice(['S', 'N', 'W', 'E'])
        if sk in blind:
            continue
        ax, c, a0, a1, out = ext_sides(W, D)[sk]
        w = rng.uniform(1.0, 2.6); zb = zf + rng.uniform(0.25, 1.0); zt = min(zf + rng.uniform(1.9, 2.6), zf + zmax_rel)
        for _t in range(12):
            if a1 - a0 < w + 1.4:
                break
            u = rng.uniform(a0 + 0.6 + w / 2, a1 - 0.6 - w / 2)
            if all(u + w / 2 < o['u0'] - 0.25 or u - w / 2 > o['u1'] + 0.25 for o in b.ops
                   if o.get('ext') and o['level'] == k and o['side'] == sk):
                b.ops.append(dict(level=k, axis=ax, c=c, u0=u - w / 2, u1=u + w / 2, zb=zb, zt=zt, kind='hole', ext=True, side=sk))
                break


def furnish_all(b, damage, skip=NO_FURN):
    rng = b.rng
    for room in b.rooms:
        if room['type'] in skip:
            continue
        keys = [k for k, p in FU.ROOM_SETS.get(room['type'], []) if rng.random() < p]
        b.furnish(room, keys, rng, debris=0.3 + 0.25 * damage)


def split_seg(a0, a1, specs, rng, tw=T_INT, minw=2.6):
    """split [a0,a1] into rooms following (type, width) specs; returns [(r0, r1, type)]"""
    out = []; x = a0; i = 0
    if a1 - a0 < minw:
        return [(a0, a1, specs[0][0])] if a1 - a0 > 1.4 else []
    while a1 - x > 0.1:
        t, w = specs[i % len(specs)]; i += 1
        w = snap(w * rng.uniform(0.92, 1.08))
        if a1 - x - w - tw < minw:
            out.append((x, a1, t)); break
        out.append((x, x + w, t)); x = x + w + tw
    return out


def quad_up(acc, pts, mat, up=True):
    """add polygon with normal z sign forced (up=True -> normal.z>0)"""
    a, b2, c = Vector(pts[0]), Vector(pts[1]), Vector(pts[2])
    n = (b2 - a).cross(c - a)
    if (n.z > 0) != up:
        pts = pts[::-1]
    acc.poly(pts, mat)


def prism_y(acc, poly2d, x0, x1, mat_lo, mat_hi, mat_edge):
    """extrude a polygon given in (y, z) between x0 and x1 (faces at x0 -> mat_lo, x1 -> mat_hi)"""
    lo = [(x0, y, z) for (y, z) in poly2d]; hi = [(x1, y, z) for (y, z) in poly2d]
    acc.poly(lo[::-1], mat_lo); acc.poly(hi, mat_hi)
    n = len(poly2d)
    for i in range(n):
        j = (i + 1) % n
        acc.poly([lo[i], lo[j], hi[j], hi[i]], mat_edge)


def prism_x(acc, poly2d, y0, y1, mat_lo, mat_hi, mat_edge):
    """extrude a polygon given in (x, z) between y0 and y1"""
    lo = [(x, y0, z) for (x, z) in poly2d]; hi = [(x, y1, z) for (x, z) in poly2d]
    acc.poly(lo, mat_lo); acc.poly(hi[::-1], mat_hi)
    n = len(poly2d)
    for i in range(n):
        j = (i + 1) % n
        acc.poly([lo[j], lo[i], hi[i], hi[j]], mat_edge)


def frame_box(acc, p0, p1, w, h, mat):
    """thin beam box between two 3D points (w across, h up-ish)"""
    a = Vector(p0); d = Vector(p1) - a; L = d.length
    if L < 1e-4:
        return
    e1 = d.normalized()
    up = Vector((0, 0, 1)) if abs(e1.z) < 0.95 else Vector((1, 0, 0))
    e2 = up.cross(e1).normalized(); e3 = e1.cross(e2).normalized()
    M = Matrix(((e1.x, e2.x, e3.x, a.x), (e1.y, e2.y, e3.y, a.y), (e1.z, e2.z, e3.z, a.z), (0, 0, 0, 1)))
    sub = Acc(); sub.box((0, -w / 2, -h / 2), (L, w / 2, h / 2), mat)
    acc.part(sub, M)


def railing(b, p0, p1, z, h=1.0, mat='Metal_Gri', col=True, posts=1.2):
    """straight horizontal railing from p0 to p1 (x,y) at floor height z; invisible collider plate"""
    a = Vector((p0[0], p0[1], z)); c = Vector((p1[0], p1[1], z))
    L = (c - a).length
    if L < 0.05:
        return
    for hh in (h, h * 0.5):
        frame_box(b.det, a + Vector((0, 0, hh)), c + Vector((0, 0, hh)), 0.04, 0.04, mat)
    n = max(1, int(L / posts))
    for i in range(n + 1):
        p = a + (c - a) * (i / n)
        b.det.box((p.x - 0.025, p.y - 0.025, z), (p.x + 0.025, p.y + 0.025, z + h), mat)
    if col:
        x0, x1 = sorted((p0[0], p1[0])); y0, y1 = sorted((p0[1], p1[1]))
        b.colx.append(((x0 - 0.03, y0 - 0.03, z), (x1 + 0.03, y1 + 0.03, z + h)))


def sloped_rail(b, axis, c, u_lo, z_lo, u_hi, z_hi, h=1.0, mat='Metal_Gri'):
    """railing along a stair flight (axis 'x' -> runs along x at y=c). collider = slanted plate"""
    def P(u, z):
        return (u, c, z) if axis == 'x' else (c, u, z)
    frame_box(b.det, P(u_lo, z_lo + h), P(u_hi, z_hi + h), 0.045, 0.045, mat)
    n = max(1, int(abs(u_hi - u_lo) / 0.9))
    for i in range(n + 1):
        t = i / n; u = u_lo + (u_hi - u_lo) * t; z = z_lo + (z_hi - z_lo) * t
        x, y, _ = P(u, z)
        b.det.box((x - 0.02, y - 0.02, z), (x + 0.02, y + 0.02, z + h), mat)
    q = [P(u_lo, z_lo - 0.2), P(u_hi, z_hi - 0.2), P(u_hi, z_hi + h), P(u_lo, z_lo + h)]
    b.colacc.poly(q, 'COL'); b.colacc.poly(q[::-1], 'COL')


def straight_stair(b, axis, w0, w1, u_start, direction, z0, rise, mat='Metal_Gri', side='Metal_Gri', solid=False):
    """straight flight: across [w0,w1], starting at u_start going `direction` along axis, from z0 up `rise`.
    returns u at the top edge of the last tread (where the landing starts)"""
    n = max(2, int(round(rise / 0.1667))); rh = rise / n
    for i in range(n - 1):
        ztop = z0 + (i + 1) * rh
        ua = u_start + direction * i * C.STAIR_TREAD; ub = u_start + direction * (i + 1) * C.STAIR_TREAD
        u0, u1 = min(ua, ub), max(ua, ub)
        zb = z0 if solid else max(z0, ztop - rh - 0.2)
        if axis == 'x':
            b.boxes.append(B((u0, w0, zb), (u1, w1, ztop), {'+z': mat, 'side': side, '-z': side}, tag='stair'))
        else:
            b.boxes.append(B((w0, u0, zb), (w1, u1, ztop), {'+z': mat, 'side': side, '-z': side}, tag='stair'))
    return u_start + direction * (n - 1) * C.STAIR_TREAD


def gate_detail(b, o, out):
    """industrial roller gate: frame + shutter box; open / half / closed (first gate always passable)"""
    rng = b.rng; a = b.det; c = o['c']; u0, u1, zb, zt = o['u0'], o['u1'], o['zb'], o['zt']
    yi = c - out * (T_EXT / 2)          # inner face
    d0, d1 = sorted((yi, yi - out * 0.45))
    if o['axis'] == 'x':
        a.box((u0 - 0.1, d0, zt), (u1 + 0.1, d1, zt + 0.55), 'Metal_Gri')
        for uu in (u0 - 0.12, u1):
            a.box((uu, c - T_EXT / 2 - 0.04, zb), (uu + 0.12, c + T_EXT / 2 + 0.04, zt + 0.1), 'Metal_Sari')
    state = rng.random()
    if o.get('first'):
        state *= 0.7
    if state < 0.4:
        b.notes.append('kapı açık')
        return
    bottom = zb + (rng.uniform(2.3, 3.2) if state < 0.72 else 0.0)
    ys = c + out * 0.0
    n = int((zt - bottom) / 0.12)
    for i in range(max(1, n)):
        za = bottom + i * (zt - bottom) / max(1, n); zc = bottom + (i + 1) * (zt - bottom) / max(1, n)
        a.box((u0, ys - 0.03 - (0.015 if i % 2 else 0), za), (u1, ys + 0.03, zc), 'Metal_Oluklu' if i % 2 else 'Metal_Gri')
    b.colx.append(((u0, ys - 0.04, bottom), (u1, ys + 0.04, zt)))
    b.notes.append('kapı yarı açık' if bottom > zb + 0.5 else 'kapı kapalı')


def entrance_canopy(b, cx, zc=2.6, w=2.6, d=1.1):
    b.boxes.append(B((cx - w / 2, -d, zc), (cx + w / 2, 0.0, zc + 0.18), {'side': 'Beton'}, lod1=True, tag='canopy'))


def collapse_end(b, x_lo, x_hi, y_choices, rng):
    """collapse a corner/end region of the building, limited to x outside [x_lo, x_hi] (keeps cores)"""
    F = b.F
    left = rng.random() < 0.5
    if left:
        xc = T_EXT + (x_lo - T_EXT) * rng.uniform(0.5, 0.9)
        reg_x = (-3.0, xc)
    else:
        xc = x_hi + (b.W - T_EXT - x_hi) * rng.uniform(0.1, 0.5)
        reg_x = (xc, b.W + 3.0)
    y1 = rng.choice(y_choices)
    m = max(1, F - rng.randint(1, max(1, min(3, F - 1))))
    b.set_collapse((reg_x[0], -3.0, reg_x[1], y1), m)
    b.apply_collapse()
    b.notes.append(f'çökmüş bölüm: kat {m} ve üstü')


# ================================================================== CORRIDOR BLOCK
CB_KINDS = {
    'okul': dict(cat='okul', S=[('sinif', 7.0)], N=[('sinif', 6.5), ('wc', 3.2), ('ofis', 4.0), ('depo', 3.2)],
                 lobby='resepsiyon', facade='Siva_Sari', win='tall'),
    'hastane': dict(cat='hastane', S=[('hasta', 4.2), ('hasta', 4.2), ('ofis', 3.8)], N=[('hasta', 4.2), ('wc', 3.0), ('depo', 3.4), ('ofis', 3.8)],
                    lobby='resepsiyon', facade='Siva_Beyaz', win='normal'),
    'kisla': dict(cat='kisla', S=[('kogus', 7.5)], N=[('kogus', 7.0), ('wc', 3.2), ('cephanelik', 4.0), ('yemekhane', 7.0)],
                  lobby='resepsiyon', facade='Siva_Yesil', win='normal'),
    'karargah': dict(cat='karargah', S=[('ofis', 4.5)], N=[('ofis', 4.5), ('wc', 3.0), ('cephanelik', 4.0), ('ofis', 5.0)],
                     lobby='resepsiyon', facade='Siva_Gri', win='normal'),
}


def corridor_block(name, W, F, seed, kind='okul', facade=None, plinth='Beton_Koyu', damage=0, sdepth=6.0, roof=True):
    spec = CB_KINDS[kind]
    facade = facade or spec['facade']
    T = T_EXT; tw = 0.15; cw = 2.4; hb = C.CORE_IW / 2
    yS1 = T + sdepth
    yc0 = yS1 + tw / 2
    cy0 = yS1 + tw + cw
    yc1 = cy0 + tw / 2
    D = round(cy0 + C.CORE_IL + T, 3)
    b = Building(name, spec['cat'], W, D, F, seed)
    rng = b.rng
    cx = snap(W / 2)
    cores = [snap(W * 0.5)] if (W < 26 or F < 2) else [snap(W * 0.25), snap(W * 0.75)]
    # ------------------------------------------------ N band segments around cores
    segN = []; xa = T
    for ck in cores:
        segN.append((xa, ck - hb - tw)); xa = ck + hb + tw
    segN.append((xa, W - T))
    lx0, lx1 = cx - 2.0, cx + 2.0
    segS = [(T, lx0 - T_INT), (lx1 + T_INT, W - T)]
    roomsS = []
    for (a0, a1) in segS:
        roomsS += split_seg(a0, a1, spec['S'], rng)
    roomsN = []
    for (a0, a1) in segN:
        roomsN += split_seg(a0, a1, spec['N'], rng)
    hall_lo, hall_hi = rng.choice([('Ic_Yesil', 'Ic_Beyaz'), ('Ic_Mavi', 'Ic_Beyaz'), ('Ic_Krem', 'Ic_Beyaz')])
    door_u = {}
    for i, (r0, r1, t) in enumerate(roomsS + roomsN):
        door_u[i] = snap(r0 + 0.75 if rng.random() < 0.5 else r1 - 0.75) if r1 - r0 > 1.8 else snap((r0 + r1) / 2)
    # ------------------------------------------------ per floor
    for k in range(F):
        zf = k * FH
        corr = (T, yS1 + tw, W - T, cy0)
        b.rooms.append(dict(level=k, rect=corr, type='koridor', z=zf))
        floor_quad(b, (T, yS1 + tw, W - T, cy0), zf, 'Fayans')
        for ck in cores:
            floor_quad(b, (ck - hb, cy0, ck + hb, cy0 + C.NEAR_L), zf, 'Fayans')
        tint = rng.choice(INT_TINTS)
        opsS = []; opsN = []
        for i, (r0, r1, t) in enumerate(roomsS):
            rect = (r0, T, r1, yS1)
            b.rooms.append(dict(level=k, rect=rect, type=t, z=zf)); floor_quad(b, rect, zf, FLOOR_MAT.get(t, 'Fayans'))
            opsS.append(idoor(b, k, 'x', yc0, door_u[i], zf, p=0.75 - 0.15 * damage, t=tw))
            if i < len(roomsS) - 1 and abs(roomsS[i + 1][0] - r1 - T_INT) < 0.01:
                iwall(b, 'y', r1 + T_INT / 2, T, yS1, zf, (tint, tint))
            for (sk, u0, u1) in room_ext_spans(rect, W, D):
                ax, c, a0, a1, out = ext_sides(W, D)[sk]
                place_windows(b, k, sk, ax, c, u0 + 0.35, u1 - 0.35, zf, 'banyo' if t == 'wc' else t, rng, spec['win'])
        nS = len(roomsS)
        for i, (r0, r1, t) in enumerate(roomsN):
            rect = (r0, cy0 + tw / 2 + tw / 2, r1, D - T)
            b.rooms.append(dict(level=k, rect=rect, type=t, z=zf)); floor_quad(b, rect, zf, FLOOR_MAT.get(t, 'Fayans'))
            opsN.append(idoor(b, k, 'x', yc1, door_u[nS + i], zf, p=0.75 - 0.15 * damage, t=tw))
            if i < len(roomsN) - 1 and abs(roomsN[i + 1][0] - r1 - T_INT) < 0.01:
                iwall(b, 'y', r1 + T_INT / 2, rect[1], D - T, zf, (tint, tint))
            for (sk, u0, u1) in room_ext_spans(rect, W, D):
                ax, c, a0, a1, out = ext_sides(W, D)[sk]
                place_windows(b, k, sk, ax, c, u0 + 0.35, u1 - 0.35, zf, 'banyo' if t == 'wc' else t, rng, spec['win'])
        # lobby / hall alcove in the S band
        lob = (lx0, T, lx1, yS1)
        if k == 0:
            b.rooms.append(dict(level=k, rect=lob, type=spec['lobby'], z=zf))
            for (u0, u1, hl) in ((cx - 0.8, cx, True), (cx, cx + 0.8, False)):
                b.add_open(0, 'x', T / 2, u0, u1, 0.0, 2.4, 'door', ext=True, side='S'); b.ops[-1]['t'] = T_EXT
                if rng.random() < 0.6:
                    b.doors.append(dict(level=0, axis='x', c=T / 2, u0=u0, u1=u1, z=0.0, h=2.38, swing=+1, hinge_lo=hl, mat='Metal_Gri', kind='bina'))
            b.entr.append(('main', (cx, -1.2, 0.0)))
            for (u0, u1) in ((lx0 + 0.3, cx - 1.1), (cx + 1.1, lx1 - 0.3)):
                if u1 - u0 > 0.8:
                    b.ops.append(dict(level=0, axis='x', c=T / 2, u0=u0, u1=u1, zb=0.9, zt=2.3, kind='window', ext=True, side='S'))
            entrance_canopy(b, cx, 2.75, 3.4, 1.6)
        else:
            b.rooms.append(dict(level=k, rect=lob, type='hol', z=zf))
            place_windows(b, k, 'S', 'x', T / 2, lx0 + 0.4, lx1 - 0.4, zf, 'hol', rng, spec['win'])
        floor_quad(b, lob, zf, 'Fayans')
        opsS.append((lx0 + 0.6, lx1 - 0.6, zf, zf + 2.4))
        b.add_open(k, 'x', yc0, lx0 + 0.6, lx1 - 0.6, zf, zf + 2.4, 'door'); b.ops[-1]['t'] = tw
        iwall(b, 'y', lx0 - T_INT / 2, T, yS1, zf, (tint, hall_hi))
        iwall(b, 'y', lx1 + T_INT / 2, T, yS1, zf, (hall_hi, tint))
        # corridor walls (two-tone on corridor side)
        iwall(b, 'x', yc0, T, W - T, zf, (tint, hall_hi), opsS, t=tw, tag='band', bands=[(zf, zf + 1.2, None, hall_lo)])
        for (a0, a1) in segN:
            ops = [o for o in opsN if a0 - 0.01 <= o[0] and o[1] <= a1 + 0.01]
            iwall(b, 'x', yc1, a0, a1, zf, (hall_hi, tint), ops, t=tw, tag='band', bands=[(zf, zf + 1.2, hall_lo, None)])
        # core side walls
        for ck in cores:
            for xw, mats in ((ck - hb - tw / 2, (tint, hall_hi)), (ck + hb + tw / 2, (hall_hi, tint))):
                iwall(b, 'y', xw, cy0, D - T, zf, mats, t=tw, tag='band')
        # corridor ends
        for sk in ('W', 'E'):
            ax, c, a0, a1, out = ext_sides(W, D)[sk]
            if k == 0 and (sk == 'W' or kind == 'hastane'):
                m = (yS1 + tw + cy0) / 2
                ext_door(b, 0, sk, m - 0.55, m + 0.55, 0.0, 'Metal_Gri', 0.5, h=2.3)
            else:
                place_windows(b, k, sk, ax, c, yS1 + tw + 0.3, cy0 - 0.3, zf, 'hol', rng, 'normal')
    # ------------------------------------------------ stairs, slabs, exterior
    holes = {}
    for i, ck in enumerate(cores):
        levels = F if (i == 0 and roof) else F - 1
        if levels < 1:
            continue
        h = C.stair_core(b.boxes, ck, cy0, 0.0, 'Beton', 'Beton', hall_hi, levels)
        for lv in range(1, levels + 1):
            holes.setdefault(lv, []).append(h)
    slabs(b, holes)
    ph = penthouse_core(b, cores[0], cy0, facade) if roof else None
    if damage >= 1:
        damage_holes(b, damage)
    build_exterior(b, facade, plinth, 'Ic_Beyaz', penthouse=ph)
    if kind == 'hastane':
        a = b.det; zr = b.roofz + 0.9
        a.box((cx - 1.1, 0.0, zr), (cx + 1.1, 0.12, zr + 2.2), 'Metal_Beyaz')
        a.box((cx - 0.8, -0.03, zr + 0.95), (cx + 0.8, 0.0, zr + 1.25), 'Kirmizi_Isaret')
        a.box((cx - 0.15, -0.03, zr + 0.3), (cx + 0.15, 0.0, zr + 1.9), 'Kirmizi_Isaret')
        b.colx.append(((cx - 1.1, 0.0, zr), (cx + 1.1, 0.12, zr + 2.2)))
    if kind == 'okul':
        cyl(b.det, (cx + 4.0, -3.0, 0.0), 0.05, 8.0, 'Metal_Gri', 8)
        b.colx.append(((cx + 3.94, -3.06, 0.0), (cx + 4.06, -2.94, 8.0)))
        b.extent[1] = min(b.extent[1], -3.5)
    if damage >= 2 and F >= 2:
        collapse_end(b, cores[0] - hb - 0.8, cores[-1] + hb + 0.8, [yS1 * 0.8, D + 3.0], rng)
    finish_details(b)
    if roof:
        roof_props(b, [(cores[0] - hb - 0.6, cy0 - 1.5, cores[0] + hb + 0.6, D)], rng, rng.randint(3, 7))
    furnish_all(b, damage)
    lod2_box(b, facade)
    b.facade = facade
    return b


# ================================================================== PITCHED ROOF
def gable_roof(b, z0, pitch_deg, ov=0.4, roof_mat='Kiremit', under='Ahsap', gable_mat='Siva_Beyaz', hole=None,
               cell=1.0, thick=0.16, skylights=0.0):
    """gable roof over the whole footprint, ridge along the longer side. hole=(u_c, v_c, ru, rv) ellipse of
    missing roof cells (local coords: u along ridge, v across). returns ridge height"""
    W, D = b.W, b.D; tp = math.tan(math.radians(pitch_deg)); rng = b.rng
    along_x = W >= D
    L, S = (W, D) if along_x else (D, W)
    def P(u, v, z):
        return (u, v, z) if along_x else (v, u, z)
    def zt(v):
        return z0 + (S / 2 - abs(v - S / 2)) * tp
    hr = S / 2 * tp
    us = [-ov + i * (L + 2 * ov) / max(1, int((L + 2 * ov) / cell)) for i in range(int((L + 2 * ov) / cell) + 1)]
    for (va, vb) in ((-ov, S / 2), (S / 2, S + ov)):
        nv = max(1, int((vb - va) / cell))
        vs = [va + (vb - va) * j / nv for j in range(nv + 1)]
        for i in range(len(us) - 1):
            for j in range(nv):
                u0, u1, v0, v1 = us[i], us[i + 1], vs[j], vs[j + 1]
                cu, cv = (u0 + u1) / 2, (v0 + v1) / 2
                pts = [P(u0, v0, zt(v0)), P(u1, v0, zt(v0)), P(u1, v1, zt(v1)), P(u0, v1, zt(v1))]
                quad_up(b.l1, pts, roof_mat, True)
                if hole and ((cu - hole[0]) / hole[2]) ** 2 + ((cv - hole[1]) / hole[3]) ** 2 < 1.0 + rng.uniform(-0.3, 0.3):
                    continue
                mat = 'Cam' if skylights and abs(cv - S / 4 if cv < S / 2 else cv - 3 * S / 4) < 0.6 and i % 3 == 1 else roof_mat
                quad_up(b.det, pts, mat, True)
                quad_up(b.colacc, pts, 'COL', True)
                low = [(p[0], p[1], p[2] - thick) for p in pts]
                quad_up(b.det, low, under, False)
                if mat == 'Cam':
                    quad_up(b.det, pts, mat, False)
    # eave fascia + ridge cap
    for v in (-ov, S + ov):
        e0 = P(-ov, v, zt(v) - thick - 0.05); e1 = P(L + ov, v, zt(v) + 0.02)
        b.det.box(tuple(min(a, c) for a, c in zip(e0, e1)), tuple(max(a, c) for a, c in zip(e0, e1)), under)
    r0 = P(-ov, S / 2 - 0.12, z0 + hr - 0.02); r1 = P(L + ov, S / 2 + 0.12, z0 + hr + 0.1)
    b.det.box(tuple(min(a, c) for a, c in zip(r0, r1)), tuple(max(a, c) for a, c in zip(r0, r1)), roof_mat)
    # gable walls (triangles) at u=0..T and u=L-T..L
    dd = thick / math.cos(math.radians(pitch_deg)) + 0.02
    va = dd / tp
    tri = [(va, z0), (S - va, z0), (S / 2, z0 + hr - dd)]
    for (ua, ub, mlo, mhi) in ((0.0, T_EXT, gable_mat, 'Beton'), (L - T_EXT, L, 'Beton', gable_mat)):
        for acc in (b.det, b.l1, b.colacc):
            if along_x:
                prism_y(acc, tri, ua, ub, mlo if acc is not b.colacc else 'COL', mhi if acc is not b.colacc else 'COL',
                        gable_mat if acc is not b.colacc else 'COL')
            else:
                prism_x(acc, tri, ua, ub, mlo if acc is not b.colacc else 'COL', mhi if acc is not b.colacc else 'COL',
                        gable_mat if acc is not b.colacc else 'COL')
    # exposed rafters in the hole
    if hole:
        side = 0 if hole[1] < S / 2 else 1
        for i in range(int(L / 0.6) + 1):
            u = i * 0.6
            if abs(u - hole[0]) > hole[2] * 1.1:
                continue
            if rng.random() < 0.25:
                continue
            if side == 0:
                p0 = P(u, 0.0, z0 - 0.08); p1 = P(u, S / 2, z0 + hr - 0.08)
            else:
                p0 = P(u, S, z0 - 0.08); p1 = P(u, S / 2, z0 + hr - 0.08)
            if rng.random() < 0.3:   # broken rafter
                p1 = tuple(a + (c - a) * rng.uniform(0.4, 0.8) for a, c in zip(p0, p1))
            frame_box(b.det, p0, p1, 0.06, 0.14, 'Ahsap_Koyu')
        b.notes.append('çatı kısmen çökmüş')
    # LOD2 roof prism
    l2 = b.l2
    for (va, vb) in ((-ov, S / 2), (S / 2, S + ov)):
        quad_up(l2, [P(-ov, va, zt(va)), P(L + ov, va, zt(va)), P(L + ov, vb, zt(vb)), P(-ov, vb, zt(vb))], roof_mat, True)
    for u in (0.0, L):
        pts = [P(u, 0.0, z0), P(u, S, z0), P(u, S / 2, z0 + hr)]
        l2.poly(pts, gable_mat); l2.poly(pts[::-1], gable_mat)
    b.roofz = z0 + hr
    return hr


def chimney(b, x, y, z0, z1, mat='Tugla'):
    cbox(b.det, (x - 0.3, y - 0.3, z0), (x + 0.3, y + 0.3, z1), mat, 0.02)
    b.det.box((x - 0.36, y - 0.36, z1), (x + 0.36, y + 0.36, z1 + 0.08), 'Beton')
    b.colx.append(((x - 0.3, y - 0.3, z0), (x + 0.3, y + 0.3, z1)))


# ================================================================== HOUSE
def house(name, W, D, F, seed, facade='Siva_Beyaz', roof='kiremit', damage=0, plinth='Tugla'):
    b = Building(name, 'ev', W, D, F, seed)
    rng = b.rng; T = T_EXT; hb = C.CORE_IW / 2; bw = 0.15
    flat = roof == 'duz'
    du_b = None
    if F == 1:
        du_f = snap(rng.uniform(W * 0.3, W * 0.7)); du_b = snap(rng.uniform(W * 0.25, W * 0.75))
        n = max(3, min(5, int((W - 2 * T) * (D - 2 * T) / 12)))
        rooms, parts = bsp_rooms((T, T, W - T, D - T), n, rng, [(du_f, T), (du_b, D - T)])
        types0 = assign_types(rooms, (du_f, T))
        types_by = [types0]
        hall = None
    else:
        hx1 = T + C.CORE_IW; cx = T + hb; bandx = hx1 + bw / 2
        cy0 = D - T - C.CORE_IL
        yd = snap((T + cy0) / 2)
        rx0 = hx1 + bw
        du_b = snap(rng.uniform(rx0 + 0.8, W - T - 0.8))
        n = max(2, min(4, int((W - T - rx0) * (D - 2 * T) / 11)))
        rooms, parts = bsp_rooms((rx0, T, W - T, D - T), n, rng, [(rx0, yd), (du_b, D - T)])
        types0 = assign_types(rooms, (rx0, yd))
        idx = sorted(range(len(rooms)), key=lambda i: (rooms[i][2] - rooms[i][0]) * (rooms[i][3] - rooms[i][1]))
        up = ['yatak'] * len(rooms)
        up[idx[0]] = 'banyo'
        types_by = [types0] + [up] * (F - 1)
        hall = (T, T, hx1, cy0)
    for k in range(F):
        zf = k * FH
        types = types_by[min(k, len(types_by) - 1)]
        tint = rng.choice(INT_TINTS)
        for (ax, c, a0, a1, du) in parts:
            b.door(k, ax, c, du - 0.45, du + 0.45, zf, rng.choice([-1, 1]), rng.choice(['Ahsap', 'Ahsap_Koyu']), 0.75 - 0.15 * damage)
            iwall(b, ax, c, a0, a1, zf, (tint, tint), [(du - 0.45, du + 0.45, zf, zf + DOOR_H)])
        for r, t in zip(rooms, types):
            b.rooms.append(dict(level=k, rect=r, type=t, z=zf)); floor_quad(b, r, zf, FLOOR_MAT[t])
            for (sk, u0, u1) in room_ext_spans(r, W, D):
                ax, c, a0, a1, out = ext_sides(W, D)[sk]
                place_windows(b, k, sk, ax, c, u0 + 0.35, u1 - 0.35, zf, t, rng)
        if hall:
            b.rooms.append(dict(level=k, rect=hall, type='hol', z=zf))
            floor_quad(b, (T, T, hx1, cy0 + C.NEAR_L), zf, 'Ahsap_Zemin')
            b.door(k, 'y', bandx, yd - 0.45, yd + 0.45, zf, +1, 'Ahsap', 0.6, t=bw)
            iwall(b, 'y', bandx, T, D - T, zf, ('Ic_Beyaz', tint), [(yd - 0.45, yd + 0.45, zf, zf + DOOR_H)], t=bw)
            if k == 0:
                ext_door(b, 0, 'S', cx - 0.5, cx + 0.5, 0.0, rng.choice(['Ahsap_Koyu', 'Metal_Gri']), 0.7)
            else:
                b.ops.append(dict(level=k, axis='x', c=T / 2, u0=cx - 0.5, u1=cx + 0.5, zb=zf + 0.9, zt=zf + 2.3, kind='window', ext=True, side='S'))
    if F == 1:
        ext_door(b, 0, 'S', du_f - 0.5, du_f + 0.5, 0.0, rng.choice(['Ahsap_Koyu', 'Metal_Gri']), 0.7)
        # remove windows overlapping the door
    ext_door(b, 0, 'N', du_b - 0.45, du_b + 0.45, 0.0, 'Ahsap', 0.6)
    # drop windows that collide with exterior doors
    doors_ext = [o for o in b.ops if o.get('ext') and o['kind'] == 'door']
    b.ops = [o for o in b.ops if not (o.get('ext') and o['kind'] == 'window' and any(
        d['level'] == o['level'] and d['side'] == o['side'] and o['u0'] < d['u1'] + 0.3 and o['u1'] > d['u0'] - 0.3 for d in doors_ext))]
    holes = {}
    ph = None
    if hall:
        levels = F if flat else F - 1
        h = C.stair_core(b.boxes, cx, cy0, 0.0, 'Ahsap', 'Ic_Beyaz', 'Ic_Beyaz', levels)
        for lv in range(1, levels + 1):
            holes[lv] = [h]
    slabs(b, holes, roof_mat='Cati' if flat else 'Beton')
    if hall and flat:
        ph = penthouse_core(b, cx, cy0, facade)
    if damage >= 1:
        damage_holes(b, damage)
    build_exterior(b, facade, plinth, 'Ic_Beyaz', parapet=flat, penthouse=ph, trims=F > 1, lod1_roof=flat, plinth_h=0.6)
    if flat:
        if damage >= 2:
            collapse_end(b, (hx1 + 0.8) if hall else T + 2.5, W, [D * 0.6, D + 3.0], rng)
        if hall:
            roof_props(b, [(cx - hb - 0.6, cy0 - 1.5, cx + hb + 0.6, D)], rng, rng.randint(1, 3))
        lod2_box(b, facade)
    else:
        hole = None
        if damage >= 2:
            along_x = W >= D; L, S = (W, D) if along_x else (D, W)
            hole = (L * rng.uniform(0.3, 0.7), S * rng.choice([0.25, 0.75]), rng.uniform(1.2, 2.2), rng.uniform(1.0, 1.8))
        z0 = F * FH
        lod2_box(b, facade, top=z0)
        gable_roof(b, z0, rng.uniform(26, 34), 0.45, rng.choice(['Kiremit', 'Kiremit', 'Cati']), 'Ahsap', facade, hole)
        if rng.random() < 0.7:
            chimney(b, W * rng.uniform(0.2, 0.8), D * rng.uniform(0.3, 0.45), z0, b.roofz + 0.6)
    finish_details(b, ('Ahsap_Koyu', 'Metal_Beyaz', 'Ahsap'))
    furnish_all(b, damage)
    b.facade = facade
    return b


# ================================================================== SHOP ROW
def shop_row(name, n, uw, D, seed, facade='Siva_Bej', damage=0, plinth='Beton_Koyu'):
    W = n * uw
    b = Building(name, 'dukkanlar', W, D, 1, seed)
    rng = b.rng; T = T_EXT; pw = 0.2
    zf = 0.0
    for i in range(n):
        ux0 = T if i == 0 else i * uw + pw / 2
        ux1 = W - T if i == n - 1 else (i + 1) * uw - pw / 2
        if i < n - 1:
            iwall(b, 'y', (i + 1) * uw, T, D - T, zf, ('Ic_Beyaz', 'Ic_Beyaz'), t=pw)
        ys = snap(T + (D - 2 * T) * 0.64)
        rs = (ux0, T, ux1, ys - T_INT / 2); rd = (ux0, ys + T_INT / 2, ux1, D - T)
        du = snap(rng.uniform(ux0 + 0.7, ux1 - 0.7))
        op = idoor(b, 0, 'x', ys, du, zf, 'Ahsap_Koyu', 0.6)
        iwall(b, 'x', ys, ux0, ux1, zf, ('Ic_Beyaz', 'Ic_Beyaz'), [op])
        typ = rng.choice(['dukkan', 'dukkan', 'dukkan', 'ofis'])
        b.rooms.append(dict(level=0, rect=rs, type=typ, z=zf)); floor_quad(b, rs, zf, FLOOR_MAT[typ])
        b.rooms.append(dict(level=0, rect=rd, type='depo', z=zf)); floor_quad(b, rd, zf, 'Beton')
        sw = min(3.2, ux1 - ux0 - 1.0); m = (ux0 + ux1) / 2
        b.ops.append(dict(level=0, axis='x', c=T / 2, u0=m - sw / 2, u1=m + sw / 2, zb=0.0, zt=2.7, kind='store', ext=True, side='S', first=True))
        b.entr.append(('shop', (m, -1.2, 0.0)))
        bd = snap(rng.uniform(ux0 + 0.7, ux1 - 0.7))
        ext_door(b, 0, 'N', bd - 0.45, bd + 0.45, 0.0, 'Metal_Gri', 0.7)
        for (sk, u0, u1) in room_ext_spans(rs, W, D) + room_ext_spans(rd, W, D):
            if sk in ('S', 'N'):
                continue
            ax, c, a0, a1, out = ext_sides(W, D)[sk]
            place_windows(b, 0, sk, ax, c, u0 + 0.3, u1 - 0.3, zf, 'depo', rng, 'strip')
        # awning + sign
        if rng.random() < 0.75:
            col = rng.choice(['Kumas_Kirmizi', 'Kumas_Mavi', 'Kumas_Yesil', 'Kumas_Bej'])
            a0, a1 = m - sw / 2 - 0.2, m + sw / 2 + 0.2
            torn = rng.random() < 0.4
            dep = 1.3 if not torn else rng.uniform(0.5, 0.9)
            pts = [(a0, 0.0, 2.95), (a1, 0.0, 2.95), (a1, -dep, 2.95 - dep * 0.35), (a0, -dep, 2.95 - dep * 0.35)]
            b.det.poly(pts, col); b.det.poly(pts[::-1], col)
            frame_box(b.det, (a0, 0.0, 2.95), (a0, -1.3, 2.95 - 1.3 * 0.35), 0.03, 0.03, 'Metal_Gri')
            frame_box(b.det, (a1, 0.0, 2.95), (a1, -1.3, 2.95 - 1.3 * 0.35), 0.03, 0.03, 'Metal_Gri')
        b.det.box((m - sw / 2, -0.12, 3.15), (m + sw / 2, 0.0, 3.75), rng.choice(['Metal_Kirmizi', 'Metal_Mavi', 'Metal_Sari', 'Metal_Beyaz', 'Metal_Yesil']))
    b.extent[1] = min(b.extent[1], -1.4)
    slabs(b, {})
    if damage >= 1:
        damage_holes(b, damage)
    build_exterior(b, facade, plinth, 'Ic_Beyaz')
    if damage >= 2 and n >= 3:
        j = rng.choice([0, n - 1])
        reg = (-3.0 if j == 0 else (n - 1) * uw + 0.6, -3.0, uw - 0.6 if j == 0 else W + 3.0, D + 3.0)
        b.set_collapse(reg, 1); b.apply_collapse()
        b.notes.append('bir dükkânın çatısı çökmüş')
    finish_details(b)
    furnish_all(b, damage)
    lod2_box(b, facade)
    b.facade = facade
    return b


# ================================================================== WAREHOUSE / FACTORY
def warehouse(name, W, D, seed, kind='depo', roof='testere', wall='Metal_Oluklu', plinth='Beton', damage=0, Hw=7.0):
    b = Building(name, kind, W, D, 1, seed)
    rng = b.rng; T = T_EXT
    b.roofz = Hw; b.facade_wall = wall
    b.boxes.append(B((T, T, -0.3), (W - T, D - T, 0.0), {'+z': 'Beton', 'side': 'Beton'}, tag='slab'))
    b.floors.append(((T, T, W - T, D - T), 0.0, 'Beton'))
    # ------------------------------------------------ office block (SW corner) + mezzanine
    ow = snap(min(9.0, W * 0.34)); od = 5.6
    ox1 = T + ow; oy1 = T + od
    wt = 0.2
    ofw = snap(ow - 3.0)
    px = T + ofw + T_INT / 2
    iwall(b, 'x', oy1 + wt / 2, T, ox1 + wt, 0.0, ('Ic_Beyaz', wall), [idoor(b, 0, 'x', oy1 + wt / 2, T + 1.0, 0.0, 'Metal_Gri', 0.8, t=wt)], t=wt)
    iwall(b, 'y', ox1 + wt / 2, T, oy1, 0.0, ('Ic_Beyaz', 'Beton'), t=wt)
    iwall(b, 'y', px, T, oy1, 0.0, ('Ic_Beyaz', 'Fayans'), [idoor(b, 0, 'y', px, snap(oy1 - 1.0), 0.0, 'Ahsap', 0.8)])
    r_of = (T, T, T + ofw, oy1); r_wc = (px + T_INT / 2, T, ox1, oy1)
    b.rooms.append(dict(level=0, rect=r_of, type='ofis', z=0.0)); floor_quad(b, r_of, 0.004, 'Ahsap_Zemin')
    b.rooms.append(dict(level=0, rect=r_wc, type='wc', z=0.0)); floor_quad(b, r_wc, 0.004, 'Fayans')
    ext_door(b, 0, 'S', T + 0.6, T + 1.5, 0.0, 'Metal_Gri', 0.6)
    b.ops.append(dict(level=0, axis='x', c=T / 2, u0=T + 2.0, u1=T + 3.6, zb=0.9, zt=2.2, kind='window', ext=True, side='S'))
    b.ops.append(dict(level=0, axis='y', c=T / 2, u0=T + 2.0, u1=T + 3.4, zb=0.9, zt=2.2, kind='window', ext=True, side='W'))
    # mezzanine slab over the office
    mz = 3.0
    b.boxes.append(B((T, T, mz - 0.25), (ox1 + wt, oy1 + wt, mz), {'+z': 'Beton', '-z': 'Tavan', 'side': 'Beton'}, tag='slab'))
    # straight stair along the office's E wall, top landing at the S wall
    sx0, sx1 = ox1 + wt, ox1 + wt + 1.1
    land_y1 = T + 1.2
    n = 18; run = (n - 1) * C.STAIR_TREAD
    y_start = land_y1 + run
    straight_stair(b, 'y', sx0, sx1, y_start, -1, 0.0, mz, 'Metal_Gri', 'Metal_Gri')
    b.boxes.append(B((sx0, T, mz - 0.2), (sx1, land_y1, mz), {'+z': 'Metal_Gri', 'side': 'Metal_Gri'}, tag='stair'))
    sloped_rail(b, 'y', sx1 - 0.03, y_start, 0.0, land_y1, mz - mz / n)
    railing(b, (sx1, T), (sx1, land_y1), mz)
    railing(b, (T, oy1 + wt), (ox1 + wt, oy1 + wt), mz)
    railing(b, (ox1 + wt, land_y1 + 0.05), (ox1 + wt, oy1 + wt), mz)
    b.add_open(1, 'y', ox1 + wt, T, land_y1, mz, mz + 2.2, 'door'); b.ops[-1]['noframe'] = True
    b.rooms.append(dict(level=1, rect=(T, T, ox1 + wt - 0.05, oy1 + wt - 0.05), type='ofis', z=mz, ceil=0))
    stair_fp = (sx0, T, sx1, y_start + 0.3)
    # ------------------------------------------------ gates, doors, high windows
    g0 = sx1 + 2.6
    ng = 2 if W - T - g0 > 11 else 1
    gates = []
    for i in range(ng):
        m = snap(g0 + (W - T - 2.4 - g0) * (i + 0.5) / ng) if ng > 1 else snap(max(g0 + 0.2, (g0 + W - T - 2.2) / 2))
        o = dict(level=0, axis='x', c=T / 2, u0=m - 2.0, u1=m + 2.0, zb=0.0, zt=4.5, kind='gate', ext=True, side='S', first=(i == 0))
        b.ops.append(o); gates.append(o); b.entr.append(('gate', (m, -2.5, 0.0)))
    m = snap(rng.uniform(W * 0.3, W * 0.7))
    b.ops.append(dict(level=0, axis='x', c=D - T / 2, u0=m - 2.0, u1=m + 2.0, zb=0.0, zt=4.5, kind='gate', ext=True, side='N'))
    b.entr.append(('gate', (m, D + 2.5, 0.0)))
    ext_door(b, 0, 'E', snap(D * 0.5) - 0.5, snap(D * 0.5) + 0.5, 0.0, 'Metal_Gri', 0.6)
    ext_door(b, 0, 'W', snap(D * 0.7) - 0.5, snap(D * 0.7) + 0.5, 0.0, 'Metal_Gri', 0.6)
    for sk, (ax, c, a0, a1, out) in ext_sides(W, D).items():
        nwin = int((a1 - a0) / 5.0)
        for i in range(nwin):
            u = a0 + (a1 - a0) * (i + 0.5) / nwin
            if any(u + 1.6 > o['u0'] and u - 1.6 < o['u1'] for o in b.ops if o.get('ext') and o['side'] == sk and o['kind'] == 'gate'):
                continue
            b.ops.append(dict(level=0, axis=ax, c=c, u0=u - 1.4, u1=u + 1.4, zb=4.7, zt=6.1, kind='window', ext=True, side=sk))
    if damage >= 1:
        damage_holes(b, damage, spans=[(0, 0.0)], zmax_rel=3.4)
    build_exterior(b, wall, plinth, wall, parapet=False, trims=False, zspans=[(0, -1.0, Hw)], plinth_h=1.2, lod1_roof=False)
    # ------------------------------------------------ roof
    hole = None
    if damage >= 1:
        hole = (W * rng.uniform(0.45, 0.8), D * rng.uniform(0.35, 0.65), rng.uniform(2.0, 3.0) + 2.0 * (damage - 1), rng.uniform(1.5, 2.5) + 1.5 * (damage - 1))
    if roof == 'testere':
        sawtooth_roof(b, Hw, hole)
    else:
        b2 = b
        gable_roof(b2, Hw, 11.0, 0.35, 'Metal_Oluklu', 'Metal_Gri', wall, None if hole is None else (hole[0], hole[1], hole[2], hole[3]) if W >= D else (hole[1], hole[0], hole[3], hole[2]), cell=2.0, thick=0.1, skylights=1)
        trusses(b, Hw)
    b.notes.append('çatı delik' if hole else 'çatı sağlam')
    if hole and damage >= 2:
        hx, hy = hole[0], hole[1]
        rr = (max(sx1 + 1.0, hx - 2.0), max(oy1 + 1.5, hy - 1.6), min(W - T - 1.0, hx + 2.0), min(D - T - 1.0, hy + 1.6))
        if rr[2] - rr[0] > 1.5 and rr[3] - rr[1] > 1.5:
            b.mound(rr, 0.0, 0.8, None)
            b.notes.append('içeride çatı enkazı')
            hall_obst = [rr]
        else:
            hall_obst = []
    else:
        hall_obst = []
    # ------------------------------------------------ furnishing
    big = 'fabrika_buyuk' if kind == 'fabrika' else 'depo_buyuk'
    clear_gates = []
    for o in b.ops:
        if o.get('ext') and o['kind'] in ('gate', 'door') and o['level'] == 0:
            if o['axis'] == 'x':
                yy = (o['c'], o['c'] + 3.0) if o['c'] < D / 2 else (o['c'] - 3.0, o['c'])
                clear_gates.append((o['u0'] - 0.5, yy[0], o['u1'] + 0.5, yy[1]))
            else:
                xx = (o['c'], o['c'] + 2.0) if o['c'] < W / 2 else (o['c'] - 2.0, o['c'])
                clear_gates.append((xx[0], o['u0'] - 0.5, xx[1], o['u1'] + 0.5))
    stair_clear = (sx0 - 0.2, y_start - 0.2, sx1 + 0.3, y_start + 1.4)
    hall_main = dict(level=0, rect=(T, oy1 + wt, W - T, D - T), type=big, z=0.0, ceil=Hw - 0.4,
                     obst=[stair_fp] + hall_obst, clear=clear_gates + [stair_clear, (T + 0.3, oy1 + wt, T + 1.8, oy1 + wt + 1.3)])
    hall_side = dict(level=0, rect=(ox1 + wt, T, W - T, oy1 + wt), type='garaj', z=0.0, ceil=Hw - 0.4,
                     obst=[stair_fp] + hall_obst, clear=clear_gates + [stair_clear])
    b.rooms += [hall_main, hall_side]
    furnish_all(b, damage)
    if kind == 'fabrika':
        cx_, cy_ = W + 2.2, D * 0.7
        cyl(b.det, (cx_, cy_, 0.0), 0.95, 22.0, 'Tugla', 14, r2=0.7)
        b.colx.append(((cx_ - 0.9, cy_ - 0.9, 0.0), (cx_ + 0.9, cy_ + 0.9, 22.0)))
        b.extent[2] = max(b.extent[2], W + 3.4)
    finish_details(b, ('Metal_Gri',))
    b.l2.box((0, 0, -1.0), (W, D, Hw + 1.0), {'+z': 'Metal_Oluklu', 'side': wall, '-z': wall})
    b.facade = wall
    return b


def sawtooth_roof(b, Hw, hole=None, ht=2.2):
    W, D = b.W, b.D; rng = b.rng
    nt = max(2, int(round(D / 7.0))); td = D / nt
    for j in range(nt):
        ya, yb = j * td, (j + 1) * td
        ncx = max(1, int(W / 2.0))
        for i in range(ncx):
            x0, x1 = W * i / ncx, W * (i + 1) / ncx
            pts = [(x0, ya, Hw), (x1, ya, Hw), (x1, yb, Hw + ht), (x0, yb, Hw + ht)]
            quad_up(b.l1, pts, 'Metal_Oluklu', True)
            cxm, cym = (x0 + x1) / 2, (ya + yb) / 2
            if hole and ((cxm - hole[0]) / hole[2]) ** 2 + ((cym - hole[1]) / hole[3]) ** 2 < 1.0 + rng.uniform(-0.3, 0.3):
                continue
            quad_up(b.det, pts, 'Metal_Oluklu', True); quad_up(b.colacc, pts, 'COL', True)
            quad_up(b.det, [(p[0], p[1], p[2] - 0.08) for p in pts], 'Metal_Gri', False)
        # vertical north glazing at yb
        nm = max(1, int(W / 1.5))
        for i in range(nm):
            x0, x1 = W * i / nm, W * (i + 1) / nm
            g = [(x0, yb, Hw), (x1, yb, Hw), (x1, yb, Hw + ht), (x0, yb, Hw + ht)]
            b.l1.poly(g, 'Pencere_Uzak')
            b.colacc.poly(g, 'COL')
            b.det.box((x0, yb - 0.05, Hw), (x0 + 0.06, yb + 0.05, Hw + ht), 'Metal_Gri')
            if rng.random() < 0.55:
                b.det.poly(g, 'Cam'); b.det.poly(g[::-1], 'Cam')
        b.det.box((0, yb - 0.08, Hw - 0.3), (W, yb + 0.08, Hw), 'Metal_Gri')
        # valley truss / beam spanning x at ya
        b.det.box((T_EXT, ya - 0.12, Hw - 0.7), (W - T_EXT, ya + 0.12, Hw - 0.5), 'Metal_Gri')
        b.det.box((T_EXT, ya - 0.12, Hw - 0.1), (W - T_EXT, ya + 0.12, Hw + 0.05), 'Metal_Gri')
        for xi in range(int(W / 2.5)):
            x = T_EXT + 0.3 + xi * 2.5
            frame_box(b.det, (x, ya, Hw - 0.6), (x + 1.25, ya, Hw), 0.06, 0.06, 'Metal_Gri')
            frame_box(b.det, (x + 1.25, ya, Hw), (x + 2.5, ya, Hw - 0.6), 0.06, 0.06, 'Metal_Gri')
        # end wall sawtooth infill
        tri = [(ya, Hw), (yb, Hw), (yb, Hw + ht)]
        for (xa, xb) in ((0.0, T_EXT), (W - T_EXT, W)):
            for acc, mats in ((b.det, (b.facade_wall, b.facade_wall, b.facade_wall)), (b.l1, (b.facade_wall,) * 3), (b.colacc, ('COL',) * 3)):
                prism_y(acc, tri, xa, xb, *mats)
    b.l2.box((0, 0, Hw), (W, D, Hw + ht * 0.6), {'+z': 'Metal_Oluklu', 'side': b.facade_wall})
    b.roofz = Hw + ht


def trusses(b, Hw, pitch=11.0):
    W, D = b.W, b.D; tp = math.tan(math.radians(pitch))
    along_x = W >= D
    L, S = (W, D) if along_x else (D, W)
    def P(u, v, z):
        return (u, v, z) if along_x else (v, u, z)
    for i in range(1, int(L / 6.0) + 1):
        u = min(L - 0.5, i * 6.0)
        frame_box(b.det, P(u, T_EXT, Hw - 0.05), P(u, S - T_EXT, Hw - 0.05), 0.12, 0.12, 'Metal_Gri')
        frame_box(b.det, P(u, T_EXT, Hw), P(u, S / 2, Hw + S / 2 * tp - 0.15), 0.12, 0.12, 'Metal_Gri')
        frame_box(b.det, P(u, S - T_EXT, Hw), P(u, S / 2, Hw + S / 2 * tp - 0.15), 0.12, 0.12, 'Metal_Gri')
        nseg = max(2, int(S / 3.0))
        for k in range(1, nseg):
            v = S * k / nseg
            zt = Hw + (S / 2 - abs(v - S / 2)) * tp - 0.15
            frame_box(b.det, P(u, v, Hw - 0.05), P(u, v, zt), 0.06, 0.06, 'Metal_Gri')


# ================================================================== PARKING GARAGE
def garage(name, W, D, F, seed, damage=0, facade='Beton'):
    """multi-storey car park: stacked straight ramps (15%) on the east lane, U stair core NW, roof deck"""
    b = Building(name, 'otopark', W, D, F, seed)
    rng = b.rng; T = T_EXT; hb = C.CORE_IW / 2
    xl0, xl1 = W - T - 3.8, W - T
    yr0 = 6.0; yr1 = yr0 + FH / 0.15
    cx = T + hb; cy0 = D - T - C.CORE_IL
    ce = cx + hb + 0.15
    b.boxes.append(B((T, T, -0.3), (W - T, D - T, 0.0), {'+z': 'Beton', 'side': 'Beton'}, tag='slab'))
    core_hole = C.stair_core(b.boxes, cx, cy0, 0.0, 'Beton', 'Beton', 'Ic_Beyaz', F)
    lane_hole = (xl0 - 0.15, yr0, xl1, yr1)
    for k in range(1, F + 1):
        z = k * FH
        for r in rect_minus((T, T, W - T, D - T), [lane_hole, core_hole]):
            b.boxes.append(B((r[0], r[1], z - ST), (r[2], r[3], z), {'+z': 'Beton', '-z': 'Beton', 'side': 'Beton'}, tag='slab'))
    # core walls (W/N perimeter full height, E interior)
    for k in range(F):
        z = k * FH
        b.boxes.append(B((0, cy0, -1.0 if k == 0 else z), (T, D, z + FH), {'side': facade, '+x': 'Ic_Beyaz'}, lod1=True, tag='core'))
        b.boxes.append(B((T, D - T, -1.0 if k == 0 else z), (ce, D, z + FH), {'side': facade, '-y': 'Ic_Beyaz'}, lod1=True, tag='core'))
        b.boxes.append(B((cx + hb, cy0, z), (ce, D - T, z + CEIL), {'side': 'Ic_Beyaz'}, tag='core'))
    # ramps + ramp walls + deck parapets along the lane
    for k in range(F):
        z0, z1 = k * FH, (k + 1) * FH
        top = [(xl0, yr0, z0), (xl1, yr0, z0), (xl1, yr1, z1), (xl0, yr1, z1)]
        bot = [(p[0], p[1], p[2] - 0.25) for p in top]
        for acc, mt, mb, ms in ((b.det, 'Asfalt', 'Beton', 'Beton'), (b.colacc, 'COL', 'COL', 'COL'), (b.l1, 'Beton', 'Beton', 'Beton')):
            quad_up(acc, top, mt, True); quad_up(acc, bot, mb, False)
            for i in range(4):
                j = (i + 1) % 4
                acc.poly([top[j], top[i], bot[i], bot[j]], ms)
        prof = [(yr0, z0 - 0.25), (yr1, z1 - 0.25), (yr1, z1 + 1.0), (yr0, z0 + 1.0)]
        for (xa, xb) in ((xl0 - 0.15, xl0), (xl1 - 0.15, xl1)):
            prism_y(b.det, prof, xa, xb, 'Beton', 'Beton', 'Beton')
            prism_y(b.colacc, prof, xa, xb, 'COL', 'COL', 'COL')
        # direction arrows
        for t in (0.25, 0.6):
            y = yr0 + (yr1 - yr0) * t; zz = z0 + FH * t + 0.01
            b.det.poly([((xl0 + xl1) / 2 - 0.12, y, zz), ((xl0 + xl1) / 2 + 0.12, y, zz), ((xl0 + xl1) / 2 + 0.12, y + 1.2, zz + 0.18), ((xl0 + xl1) / 2 - 0.12, y + 1.2, zz + 0.18)], 'Beyaz_Seramik')
    for k in range(1, F + 1):
        z = k * FH
        b.boxes.append(B((xl0 - 0.3, yr0, z), (xl0 - 0.15, yr1, z + 1.0), {'side': 'Beton'}, tag='parapet'))
    b.boxes.append(B((xl0 - 0.3, yr0 - 0.15, F * FH), (xl1, yr0, F * FH + 1.0), {'side': 'Beton'}, tag='parapet'))
    # perimeter spandrels per deck (ground: low wall with entrance gaps)
    gate = (snap(W / 2) - 3.5, snap(W / 2) + 3.5)
    ped = (3.0 - 0.7, 3.0 + 0.7)
    for k in range(F + 1):
        z = k * FH
        zb = -1.0 if k == 0 else z - ST - 0.5
        zt = z + 1.0
        segs = {'S': [(0.0, gate[0]), (gate[1], W)] if k == 0 else [(0.0, W)],
                'N': [(ce, W)] if k < F else [(0.0, W)],
                'W': [(T, ped[0]), (ped[1], cy0)] if k == 0 else ([(T, cy0)] if k < F else [(T, D - T)]),
                'E': [(T, D - T)]}
        for sk, lst in segs.items():
            for (a0, a1) in lst:
                if a1 - a0 < 0.05:
                    continue
                if sk == 'S': mn, mx = (a0, 0.0, zb), (a1, T, zt)
                elif sk == 'N': mn, mx = (a0, D - T, zb), (a1, D, zt)
                elif sk == 'W': mn, mx = (0.0, a0, zb), (T, a1, zt)
                else: mn, mx = (W - T, a0, zb), (W, a1, zt)
                b.boxes.append(B(mn, mx, {'side': facade}, lod1=True, tag='spandrel'))
        if k < F:
            # perimeter + interior columns
            for (px, py) in [(x, y) for x in (0.0, W - 0.5) for y in [D * i / 4 for i in range(5)]] + \
                            [(x, y) for y in (0.0, D - 0.5) for x in [W * i / 4 for i in range(5)]]:
                px = min(max(px, 0.0), W - 0.5); py = min(max(py, 0.0), D - 0.5)
                if px < ce and py > cy0 - 0.5:
                    continue
                if k == 0 and py < 0.6 and gate[0] - 0.5 < px < gate[1]:
                    continue
                b.boxes.append(B((px, py, zt), (px + 0.5, py + 0.5, (k + 1) * FH - ST - 0.5), {'side': facade}, lod1=True, tag='col'))
            for cxp in (W * 0.33, W * 0.6):
                for cyp in (D * 0.3, D * 0.62):
                    if cxp > xl0 - 1.5 or (cxp < ce + 1 and cyp > cy0 - 1.5):
                        continue
                    b.boxes.append(B((cxp - 0.25, cyp - 0.25, z), (cxp + 0.25, cyp + 0.25, (k + 1) * FH - ST), {'side': 'Beton'}, tag='col'))
            # stall lines + parked wreck slots along the west wall (and east of the core)
            for i in range(int((cy0 - 2.0 - T) / 2.6)):
                y = T + 0.8 + i * 2.6
                if k == 0 and ped[0] - 1.0 < y < ped[1] + 1.0:
                    continue
                b.det.poly([(T + 0.2, y, z + 0.006), (T + 5.2, y, z + 0.006), (T + 5.2, y + 0.1, z + 0.006), (T + 0.2, y + 0.1, z + 0.006)], 'Beyaz_Seramik')
                if rng.random() < 0.3 + 0.15 * damage and y + 2.6 < cy0 - 1.0:
                    b.props.append(('arac_yanik' if rng.random() < 0.5 + 0.2 * damage else 'arac', (T + 2.7, y + 1.3, z), 0.0 if rng.random() < 0.5 else math.pi))
            # lights
            for lx in (W * 0.25, W * 0.5):
                for ly in (D * 0.3, D * 0.65):
                    zc = (k + 1) * FH - ST
                    b.det.box((lx - 0.6, ly - 0.08, zc - 0.06), (lx + 0.6, ly + 0.08, zc), 'Lamba')
                    b.lights.append((lx, ly, zc - 0.3))
        b.rooms.append(dict(level=k, rect=(T + 0.6, T + 0.6, xl0 - 0.6, cy0 - 0.6), type='otopark', z=z))
    # LOD1 dark openings between spandrels
    for k in range(F):
        za, zb_ = k * FH + 1.0, (k + 1) * FH - ST - 0.5
        b.l1.poly([(0, -0.01, za), (W, -0.01, za), (W, -0.01, zb_), (0, -0.01, zb_)], 'Pencere_Uzak')
        b.l1.poly([(W, D + 0.01, za), (0, D + 0.01, za), (0, D + 0.01, zb_), (W, D + 0.01, zb_)], 'Pencere_Uzak')
        b.l1.poly([(-0.01, D, za), (-0.01, 0, za), (-0.01, 0, zb_), (-0.01, D, zb_)], 'Pencere_Uzak')
        b.l1.poly([(W + 0.01, 0, za), (W + 0.01, D, za), (W + 0.01, D, zb_), (W + 0.01, 0, zb_)], 'Pencere_Uzak')
    b.l1boxes.append(B((0, 0, F * FH - 0.06), (W, D, F * FH), {'+z': 'Beton', 'side': facade}, vis=False, col=False))
    for bb in b.boxes:
        if bb.lod1:
            b.l1boxes.append(B(bb.mn, bb.mx, bb.mats, vis=False, col=False))
    # penthouse on the roof deck
    b.roofz = F * FH
    ph = penthouse_core(b, cx, cy0, facade)
    zr = F * FH
    b.boxes.append(B((ph[0], D - T, zr), (ph[1], D, zr + 2.75), {'side': facade}, lod1=True, tag='ph'))
    b.entr.append(('main', (W / 2, -2.0, 0.0))); b.entr.append(('door', (-1.2, 3.0, 0.0)))
    b.notes.append(f'{F} katlı otopark, rampa eğimi %15')
    b.extent = [-0.5, -0.5, W + 0.5, D + 0.5]
    b.l2.box((0, 0, -1.0), (W, D, F * FH + 1.0), {'+z': 'Beton', 'side': facade, '-z': facade})
    b.facade = facade
    return b


# ================================================================== GAS STATION
def gas_station(name, seed, damage=0, facade='Siva_Beyaz', brand='Metal_Kirmizi'):
    W, D = 10.0, 7.0
    b = Building(name, 'benzinlik', W, D, 1, seed)
    rng = b.rng; T = T_EXT
    yb = snap(D - T - 2.4)
    xw = snap(W * 0.62)
    r_shop = (T, T, W - T, yb - T_INT / 2); r_dep = (T, yb + T_INT / 2, xw - T_INT / 2, D - T); r_wc = (xw + T_INT / 2, yb + T_INT / 2, W - T, D - T)
    o1 = idoor(b, 0, 'x', yb, snap(T + 1.2), 0.0, 'Ahsap_Koyu', 0.7)
    o2 = idoor(b, 0, 'x', yb, snap(xw + 1.0), 0.0, 'Metal_Beyaz', 0.7)
    iwall(b, 'x', yb, T, W - T, 0.0, ('Ic_Beyaz', 'Ic_Beyaz'), [o1, o2])
    iwall(b, 'y', xw, yb + T_INT / 2, D - T, 0.0, ('Ic_Beyaz', 'Fayans'))
    for r, t in ((r_shop, 'dukkan'), (r_dep, 'depo'), (r_wc, 'wc')):
        b.rooms.append(dict(level=0, rect=r, type=t, z=0.0)); floor_quad(b, r, 0.0, FLOOR_MAT[t])
    b.ops.append(dict(level=0, axis='x', c=T / 2, u0=1.2, u1=5.2, zb=0.5, zt=2.6, kind='window', ext=True, side='S'))
    ext_door(b, 0, 'S', 6.2, 7.3, 0.0, 'Metal_Gri', 0.5, h=2.3)
    ext_door(b, 0, 'N', 1.4, 2.3, 0.0, 'Metal_Gri', 0.7)
    b.ops.append(dict(level=0, axis='y', c=W - T / 2, u0=1.5, u1=3.0, zb=0.9, zt=2.2, kind='window', ext=True, side='E'))
    slabs(b, {})
    if damage >= 1:
        damage_holes(b, damage)
    build_exterior(b, facade, 'Beton_Koyu', 'Ic_Beyaz')
    b.det.box((-0.05, -0.1, 3.0), (W + 0.05, 0.0, 3.9), brand)
    # canopy + pumps in front (negative y)
    cx = W / 2; cy0, cy1 = -14.0, -4.0
    cols = [(cx - 4.5, cy0 + 2.0), (cx + 4.5, cy0 + 2.0), (cx - 4.5, cy1 - 2.0), (cx + 4.5, cy1 - 2.0)]
    zc = 5.2
    tilt = damage >= 2
    for i, (px, py) in enumerate(cols):
        if tilt and i < 2:
            # fallen column lying on the ground
            frame_box(b.det, (px, py, 0.2), (px + rng.uniform(-3, 3), py - 4.5, 0.2), 0.35, 0.35, 'Metal_Beyaz')
            continue
        b.det.box((px - 0.2, py - 0.2, 0.0), (px + 0.2, py + 0.2, zc), {'side': 'Metal_Beyaz', '+z': 'Metal_Beyaz'})
        b.colx.append(((px - 0.2, py - 0.2, 0.0), (px + 0.2, py + 0.2, zc)))
    can = Acc()
    can.box((-7.0, 0.0, 0.0), (7.0, cy1 - cy0, 0.7), {'side': brand, '-z': 'Metal_Beyaz', '+z': 'Cati'})
    for gx in (-4.0, 0.0, 4.0):
        can.box((gx - 0.6, 2.0, -0.01), (gx + 0.6, cy1 - cy0 - 2.0, 0.0), 'Lamba')
    if tilt:
        ang = math.radians(rng.uniform(14, 20))
        M = Matrix.Translation(Vector((cx, cy1, zc))) @ Matrix.Rotation(ang, 4, 'X') @ Matrix.Translation(Vector((0, cy0 - cy1, 0)))
        b.notes.append('kanopi çökmüş')
    else:
        M = Matrix.Translation(Vector((cx, cy0, zc)))
    b.det.part(can, M); b.l1.part(can, M)
    colc = Acc(); colc.box((-7.0, 0.0, 0.0), (7.0, cy1 - cy0, 0.7), 'COL'); b.colacc.part(colc, M)
    for i in range(3):
        b.lights.append((cx + (i - 1) * 4.0, (cy0 + cy1) / 2, zc - 0.4 if not tilt else 2.5))
    for ix in (cx - 2.4, cx + 2.4):
        b.det.box((ix - 0.6, -12.0, 0.0), (ix + 0.6, -6.0, 0.2), {'side': 'Metal_Sari', '+z': 'Beton'})
        b.colx.append(((ix - 0.6, -12.0, 0.0), (ix + 0.6, -6.0, 0.2)))
        for py in (-10.6, -7.4):
            pump = Acc()
            knocked = damage >= 1 and rng.random() < 0.35
            cbox(pump, (-0.3, -0.45, 0.0), (0.3, 0.45, 1.85), brand, 0.03)
            pump.box((-0.31, -0.3, 1.2), (0.31, 0.3, 1.6), 'Siyah_Plastik')
            for sx in (-1, 1):
                cyl(pump, (sx * 0.31, 0.0, 0.7), 0.04, 0.12, 'Siyah_Plastik', 6, axis='x')
            if knocked:
                Mp = Matrix.Translation(Vector((ix + 0.9, py, 0.3))) @ Matrix.Rotation(math.radians(80), 4, 'Y')
                b.det.part(pump, Mp)
            else:
                b.det.part(pump, Matrix.Translation(Vector((ix, py, 0.2))))
                b.colx.append(((ix - 0.3, py - 0.45, 0.2), (ix + 0.3, py + 0.45, 2.05)))
    for (tx, ty) in ((-2.0, -2.0), (-2.0, -3.5)):
        cyl(b.det, (tx, ty, 0.0), 0.35, 0.03, 'Metal_Gri', 12)
    # price pylon
    px, py = W + 3.0, -15.5
    b.det.box((px - 0.15, py - 0.15, 0.0), (px + 0.15, py + 0.15, 6.0), 'Metal_Gri')
    b.det.box((px - 0.9, py - 0.2, 4.0), (px + 0.9, py + 0.2, 7.2), {'side': brand, '-y': 'Metal_Beyaz'})
    b.colx.append(((px - 0.15, py - 0.15, 0.0), (px + 0.15, py + 0.15, 6.0)))
    b.props.append(('arac_yanik' if damage else 'arac', (cx, -9.0, 0.0), math.pi / 2))
    b.entr.append(('main', (cx, -17.0, 0.0)))
    b.extent = [-2.5, -17.0, W + 4.5, D]
    b.rooms.append(dict(level=0, rect=(cx - 6.0, -13.5, cx - 3.4, -4.5), type='kule', z=0.0))
    finish_details(b)
    furnish_all(b, damage)
    lod2_box(b, facade)
    b.l2.box((cx - 7.0, cy0, zc), (cx + 7.0, cy1, zc + 0.7), {'side': brand})
    b.facade = facade
    return b


# ================================================================== WATCH TOWER
def watchtower(name, seed, levels=2, damage=0, clad='Metal_Oluklu', frame='Metal_Yesil'):
    hb = C.CORE_IW / 2
    W = round(C.CORE_IW + 0.3 + 1.6, 2)
    cy0 = 1.2
    D = round(cy0 + C.CORE_IL + 0.15, 2)
    b = Building(name, 'kule', W, D, levels, seed)
    rng = b.rng
    cx = W / 2
    xl0, xr1 = cx - hb, cx + hb
    zt = levels * FH
    b.boxes.append(B((xl0 - 0.6, 0.0, -0.3), (xr1 + 0.6, D, 0.0), {'+z': 'Beton', 'side': 'Beton'}, tag='slab'))
    hole = C.stair_core(b.boxes, cx, cy0, 0.0, 'Metal_Gri', 'Metal_Gri', clad, levels)
    yf0 = hole[1]
    for k in range(1, levels):
        b.boxes.append(B((xl0, cy0, k * FH - 0.2), (xr1, yf0, k * FH), {'+z': 'Metal_Gri', 'side': 'Metal_Gri'}, tag='stair'))
        railing(b, (xl0, cy0), (xr1, cy0), k * FH, 1.0, 'Metal_Gri')
    # cladding on W, E, N sides of the stair
    for (mn, mx) in (((xl0 - 0.12, cy0, 0.0), (xl0, D - 0.15, zt)), ((xr1, cy0, 0.0), (xr1 + 0.12, D - 0.15, zt)),
                     ((xl0 - 0.12, D - 0.15, 0.0), (xr1 + 0.12, D, zt))):
        b.boxes.append(B(mn, mx, {'side': clad}, lod1=True, tag='clad'))
    # top platform (whole footprint minus stair hole)
    for r in rect_minus((0.0, 0.0, W, D), [hole]):
        b.boxes.append(B((r[0], r[1], zt - 0.2), (r[2], r[3], zt), {'+z': 'Metal_Gri', 'side': frame, '-z': frame}, lod1=True, tag='deck'))
    railing(b, (xl0, yf0), (cx - 0.1, yf0), zt, 1.0, 'Metal_Gri')
    # sandbag parapet + posts + roof
    sb = Acc()
    def bags(x0, y0, x1, y1):
        L = max(x1 - x0, y1 - y0); n = max(1, int(L / 0.55))
        for row in range(4):
            off = 0.27 if row % 2 else 0.0
            for i in range(n):
                t0 = min(1.0, (i * 0.55 + off) / L); t1 = min(1.0, (i * 0.55 + off + 0.52) / L)
                if t1 - t0 < 0.05:
                    continue
                ax0 = x0 + (x1 - x0) * t0; ax1 = x0 + (x1 - x0) * t1 if x1 - x0 > 0.3 else x1
                ay0 = y0 + (y1 - y0) * t0; ay1 = y0 + (y1 - y0) * t1 if y1 - y0 > 0.3 else y1
                if x1 - x0 <= 0.3: ax0, ax1 = x0, x1
                if y1 - y0 <= 0.3: ay0, ay1 = y0, y1
                cbox(sb, (ax0, ay0, zt + row * 0.24), (ax1, ay1, zt + row * 0.24 + 0.23), 'Cuval', 0.05)
    bags(0.0, 0.0, W, 0.35); bags(0.0, D - 0.35, W, D); bags(0.0, 0.35, 0.35, D - 0.35); bags(W - 0.35, 0.35, W, D - 0.35)
    b.det.extend(sb)
    for (mn, mx) in (((0, 0, zt), (W, 0.35, zt + 0.96)), ((0, D - 0.35, zt), (W, D, zt + 0.96)),
                     ((0, 0.35, zt), (0.35, D - 0.35, zt + 0.96)), ((W - 0.35, 0.35, zt), (W, D - 0.35, zt + 0.96))):
        b.colx.append((mn, mx))
        b.l1boxes.append(B(mn, mx, 'Cuval', vis=False, col=False))
    for (px, py) in ((0.05, 0.05), (W - 0.25, 0.05), (0.05, D - 0.25), (W - 0.25, D - 0.25)):
        b.boxes.append(B((px, py, 0.0 if (px < 0.5 and py < 0.5) or (px > 0.5 and py < 0.5) else zt), (px + 0.2, py + 0.2, zt + 2.4), {'side': frame}, lod1=True, tag='post'))
    for (px, py) in ((0.05, 0.05), (W - 0.25, 0.05)):
        frame_box(b.det, (px + 0.1, py + 0.1, 0.2), (px + 0.1, py + 0.1 + cy0 - 0.2, zt - 1.5), 0.08, 0.08, frame)
    rb = Acc(); rb.box((-0.4, -0.4, 0.0), (W + 0.4, D + 0.4, 0.08), {'side': clad, '+z': clad, '-z': 'Metal_Gri'})
    Mroof = Matrix.Translation(Vector((0, 0, zt + 2.4))) @ Matrix.Rotation(math.radians(5), 4, 'X')
    b.det.part(rb, Mroof); b.l1.part(rb, Mroof)
    b.boxes.append(B((cx - 0.05, D * 0.5, zt + 2.6), (cx + 0.05, D * 0.5 + 0.1, zt + 4.0), 'Metal_Gri', col=False))
    b.rooms.append(dict(level=levels, rect=(0.4, 0.4, W - 0.4, cy0 + 0.6), type='kule', z=zt))
    b.loot.append((cx, 0.8, zt + 0.02, 'kule'))
    b.entr.append(('main', (cx, -1.5, 0.0))); b.entr.append(('roof', (cx, 0.8, zt)))
    b.roofz = zt + 2.6
    b.extent = [-0.6, -0.6, W + 0.6, D + 0.6]
    b.l2.box((0, 0, 0), (W, D, zt + 2.6), {'side': clad, '+z': clad})
    b.lights.append((cx, D / 2, zt + 2.2))
    b.facade = clad
    return b

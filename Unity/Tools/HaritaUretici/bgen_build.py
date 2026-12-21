# SON CEPHE - building assembly: plans -> boxes/details/furniture -> LODs/collider -> blender objects + metadata
import math, random
from mathutils import Vector, Matrix
import bgen_core as C
from bgen_core import Acc, B, FH, ST, T_EXT, T_INT, CEIL, cbox, cyl, wall_boxes, rect_minus, clip_box_xy
import bgen_furn as FU

DOOR_W = 0.9
DOOR_H = 2.1


class Building:
    def __init__(self, name, cat, W, D, F, seed):
        self.name = name; self.cat = cat; self.W = W; self.D = D; self.F = F
        self.rng = random.Random(seed)
        self.boxes = []          # structural B
        self.det = Acc()         # LOD0 visual details (frames, glass, trims)
        self.ic = Acc()          # interior furniture / debris
        self.l1 = Acc(); self.l2 = Acc()
        self.l1boxes = []
        self.colx = []           # extra collider boxes (mn, mx)
        self.colacc = Acc()      # extra collider meshes (rubble mounds)
        self.doors = []          # dict
        self.loot = []; self.lights = []; self.rooms = []
        self.ops = []            # registered openings: dict(level, axis, c, u0, u1, zb, zt, kind, ext, side)
        self.entr = []           # outside points (x,y,z)
        self.collapse = None     # (region, zfrom, m)
        self.extent = [0, 0, W, D]  # footprint incl. balconies/spills
        self.roofz = F * FH
        self.notes = []
        self.floors = []         # (rect, z, mat) floor finishes
        self.props = []          # (kind, (x,y,z), yaw_rad) external prefab slots (vehicles etc.)

    # ------------------------------------------------------------ helpers
    def alive(self, x, y, z):
        if not self.collapse:
            return True
        (x0, y0, x1, y1), zf, m = self.collapse
        return not (x0 < x < x1 and y0 < y < y1 and z >= zf - 1e-3)

    def add_open(self, level, axis, c, u0, u1, zb, zt, kind, ext=False, side=None):
        self.ops.append(dict(level=level, axis=axis, c=c, u0=u0, u1=u1, zb=zb, zt=zt, kind=kind, ext=ext, side=side))

    def door(self, level, axis, c, u0, u1, zf, swing, leaf_mat, p_leaf=0.75, height=DOOR_H, kind='ic', t=T_INT, register=True):
        """register door opening + leaf. swing: +1/-1 = side (perpendicular axis) the leaf opens into"""
        if register:
            self.add_open(level, axis, c, u0, u1, zf, zf + height, 'door')
            self.ops[-1]['t'] = t
        if self.rng.random() < p_leaf:
            hinge_lo = self.rng.random() < 0.5
            self.doors.append(dict(level=level, axis=axis, c=c, u0=u0, u1=u1, z=zf, h=height - 0.02, swing=swing,
                                   hinge_lo=hinge_lo, mat=leaf_mat, kind=kind))
        return (u0 + u1) / 2

    # ------------------------------------------------------------ windows / doors visual detail
    def window_detail(self, o, outward, frame_mat):
        rng = self.rng
        a = self.det; ax = o['axis']; c = o['c']; u0, u1, zb, zt = o['u0'], o['u1'], o['zb'], o['zt']
        mid = (u0 + u1) / 2
        if not self.alive(*(self.pt(ax, c, mid) + (zb,))):
            return
        def bx(ua, ub, za, zc, d0, d1, mat):
            if ax == 'x':
                a.box((ua, c + d0, za), (ub, c + d1, zc), mat)
            else:
                a.box((c + d0, ua, za), (c + d1, ub, zc), mat)
        # sill (outside)
        if o['kind'] == 'window':
            so = outward * (T_EXT / 2)
            d0, d1 = sorted((so - outward * 0.02, so + outward * 0.07))
            bx(u0 - 0.06, u1 + 0.06, zb - 0.05, zb, d0, d1, 'Beton')
        if o['kind'] != 'window' or rng.random() < 0.1:
            return  # frame blown out
        fw = 0.055; d0, d1 = -0.04, 0.04
        bx(u0, u1, zb, zb + fw, d0, d1, frame_mat)
        bx(u0, u1, zt - fw, zt, d0, d1, frame_mat)
        bx(u0, u0 + fw, zb, zt, d0, d1, frame_mat)
        bx(u1 - fw, u1, zb, zt, d0, d1, frame_mat)
        panes = [(u0 + fw, u1 - fw)]
        if u1 - u0 > 0.85:
            bx(mid - 0.03, mid + 0.03, zb, zt, d0, d1, frame_mat)
            panes = [(u0 + fw, mid - 0.03), (mid + 0.03, u1 - fw)]
        for (pa, pb) in panes:
            za, zc = zb + fw, zt - fw
            corners = [(pa, za), (pb, za), (pb, zc), (pa, zc)]
            intact = rng.random() < 0.08
            shards = [] if not intact else [corners]
            if not intact:
                for ci in range(4):
                    if rng.random() < 0.55:
                        cu, cz = corners[ci]
                        nu = corners[(ci + 1) % 4]; pv = corners[(ci - 1) % 4]
                        t1 = rng.uniform(0.15, 0.6); t2 = rng.uniform(0.15, 0.6)
                        p1 = (cu + (nu[0] - cu) * t1, cz + (nu[1] - cz) * t1)
                        p2 = (cu + (pv[0] - cu) * t2, cz + (pv[1] - cz) * t2)
                        shards.append([(cu, cz), p1, p2])
            for sh in shards:
                pts = [self.pt3(ax, c, u, z) for (u, z) in sh]
                a.poly(pts, 'Cam'); a.poly(pts[::-1], 'Cam')

    def pt(self, ax, c, u):
        return (u, c) if ax == 'x' else (c, u)

    def pt3(self, ax, c, u, z):
        return (u, c, z) if ax == 'x' else (c, u, z)

    def door_frame(self, o, t=None):
        t = o.get('t', T_INT) if t is None else t
        a = self.det; ax = o['axis']; c = o['c']; u0, u1, zb, zt = o['u0'], o['u1'], o['zb'], o['zt']
        if not self.alive(*(self.pt(ax, c, (u0 + u1) / 2) + (zb,))):
            return
        for side in (-1, 1):
            d0 = side * t / 2; d1 = d0 + side * 0.02
            lo, hi = sorted((d0, d1))
            for (ua, ub, za, zc) in ((u0 - 0.07, u0, zb, zt + 0.07), (u1, u1 + 0.07, zb, zt + 0.07), (u0, u1, zt, zt + 0.07)):
                if ax == 'x':
                    a.box((ua, c + lo, za), (ub, c + hi, zc), 'Ahsap')
                else:
                    a.box((c + lo, ua, za), (c + hi, ub, zc), 'Ahsap')

    # ------------------------------------------------------------ furniture placement
    def conn_ok(self, room, cols, zones, rad=0.3, res=0.1):
        import numpy as np
        from scipy import ndimage
        x0, y0, x1, y1 = room['rect']
        nx = max(1, int((x1 - x0) / res)); ny = max(1, int((y1 - y0) / res))
        occ = np.zeros((nx, ny), bool)
        e = int(math.ceil(rad / res))
        occ[:e, :] = True; occ[-e:, :] = True; occ[:, :e] = True; occ[:, -e:] = True
        for r in cols:
            i0 = max(0, int((r[0] - rad - x0) / res)); i1 = min(nx, int(math.ceil((r[2] + rad - x0) / res)))
            j0 = max(0, int((r[1] - rad - y0) / res)); j1 = min(ny, int(math.ceil((r[3] + rad - y0) / res)))
            if i1 > i0 and j1 > j0:
                occ[i0:i1, j0:j1] = True
        lab, n = ndimage.label(~occ)
        sets = []
        for z in zones:
            i0 = max(0, int((z[0] - x0) / res)); i1 = min(nx, int(math.ceil((z[2] - x0) / res)))
            j0 = max(0, int((z[1] - y0) / res)); j1 = min(ny, int(math.ceil((z[3] - y0) / res)))
            if i1 <= i0 or j1 <= j0:
                continue
            ids = set(np.unique(lab[i0:i1, j0:j1])) - {0}
            sets.append(ids)
        if not sets:
            return True
        common = set.intersection(*sets) if len(sets) > 1 else sets[0]
        return len(common) > 0

    def room_sides(self, room):
        x0, y0, x1, y1 = room['rect']
        return {'S': ('x', y0, x0, x1, (0, 1)), 'N': ('x', y1, x0, x1, (0, -1)),
                'W': ('y', x0, y0, y1, (1, 0)), 'E': ('y', x1, y0, y1, (-1, 0))}

    def side_openings(self, room, sidekey):
        ax, cpos, a0, a1, inw = self.room_sides(room)[sidekey]
        res = []
        for o in self.ops:
            if o['level'] != room['level'] or o['axis'] != ax:
                continue
            if abs(o['c'] - cpos) > 0.35 or o['u1'] < a0 or o['u0'] > a1:
                continue
            res.append(o)
        return res

    def furnish(self, room, keys, rng, debris=0.5):
        x0, y0, x1, y1 = room['rect']; zf = room['z']
        placed = [tuple(r) + ('obst',) for r in room.get('obst', [])]   # footprints (x0,y0,x1,y1,name)
        clear = list(room.get('clear', []))    # door clearance zones
        sides = self.room_sides(room)
        for sk, (ax, cpos, a0, a1, inw) in sides.items():
            for o in self.side_openings(room, sk):
                if o['kind'] in ('door', 'store', 'balc', 'hole', 'gate'):
                    u0, u1 = o['u0'] - 0.25, o['u1'] + 0.25
                    dep = {'hole': 0.6, 'gate': 2.6}.get(o['kind'], 1.15)
                    if ax == 'x':
                        zy = (cpos, cpos + dep) if inw[1] > 0 else (cpos - dep, cpos)
                        clear.append((u0, zy[0], u1, zy[1]))
                    else:
                        zx = (cpos, cpos + dep) if inw[0] > 0 else (cpos - dep, cpos)
                        clear.append((zx[0], u0, zx[1], u1))
        def overl(r, lst, m=0.04):
            return any(r[0] < q[2] + m and r[2] > q[0] - m and r[1] < q[3] + m and r[3] > q[1] - m for q in lst)
        def alive_rect(r):
            return all(self.alive(px, py, zf + 0.1) for px, py in ((r[0], r[1]), (r[2], r[1]), (r[0], r[3]), (r[2], r[3]), ((r[0] + r[2]) / 2, (r[1] + r[3]) / 2)))
        rw, rd = x1 - x0, y1 - y0
        colr = [tuple(r) for r in room.get('obst', [])]
        for key in keys:
            if key.startswith('grid:'):
                self.hall_grid(room, key[5:], placed, clear, rng, colr); continue
            if key == 'siralar':
                self.desk_grid(room, placed, clear, rng, colr); continue
            it = FU.make(key, rng, room)
            if it.center:
                if min(rw, rd) < 3.0:
                    continue
                for _ in range(8):
                    rot = rng.choice([0, math.pi / 2]) if abs(rw - rd) < 1 else (0 if rw > rd else math.pi / 2)
                    w, d = (it.w, it.d) if rot == 0 else (it.d, it.w)
                    cxp = (x0 + x1) / 2 + rng.uniform(-0.3, 0.3); cyp = (y0 + y1) / 2 + rng.uniform(-0.3, 0.3)
                    r = (cxp - w / 2, cyp - d / 2, cxp + w / 2, cyp + d / 2)
                    if r[0] < x0 + 0.7 or r[2] > x1 - 0.7 or r[1] < y0 + 0.7 or r[3] > y1 - 0.7:
                        continue
                    if overl(r, placed, 0.5 if it.name != 'hali' else -10) or overl(r, clear, 0.1) or not alive_rect(r):
                        continue
                    if it.col and not self.conn_ok(room, colr + [r], clear):
                        continue
                    if it.name == 'hali':
                        if overl(r, [p for p in placed if p[4] != 'hali'], -0.0):
                            pass
                    M = Matrix.Translation(Vector((cxp, cyp, zf))) @ Matrix.Rotation(rot, 4, 'Z') @ Matrix.Translation(Vector((0, -it.d / 2, 0)))
                    self.ic.part(it.acc, M)
                    placed.append(r + (it.name,))
                    if it.col:
                        self.colx.append(((r[0], r[1], zf), (r[2], r[3], zf + it.col_h))); colr.append(r)
                    if it.loot_h:
                        self.loot.append((cxp, cyp, zf + it.loot_h, room['type']))
                    break
                continue
            ok = False
            order = list(sides.keys()); rng.shuffle(order)
            for sk in order:
                ax, cpos, a0, a1, inw = sides[sk]
                opens = self.side_openings(room, sk)
                L = a1 - a0
                if it.w > L - 0.1:
                    continue
                cands = [a0 + 0.05 + it.w / 2 + i * 0.1 for i in range(int((L - it.w - 0.1) / 0.1) + 1)]
                rng.shuffle(cands)
                for u in cands[:24]:
                    ua, ub = u - it.w / 2, u + it.w / 2
                    bad = False
                    for o in opens:
                        if ub > o['u0'] - 0.05 and ua < o['u1'] + 0.05:
                            if o['kind'] == 'window' and (it.tall or it.h > (o['zb'] - zf) - 0.03) and not it.wall:
                                bad = True
                            elif o['kind'] == 'window' and it.wall and it.h > (o['zb'] - zf):
                                bad = True
                            elif o['kind'] != 'window':
                                bad = True
                    if bad:
                        continue
                    if ax == 'x':
                        if inw[1] > 0:
                            r = (ua, cpos + 0.01, ub, cpos + 0.01 + it.d); rot = 0.0; org = (u, cpos + 0.01)
                        else:
                            r = (ua, cpos - 0.01 - it.d, ub, cpos - 0.01); rot = math.pi; org = (u, cpos - 0.01)
                    else:
                        if inw[0] > 0:
                            r = (cpos + 0.01, ua, cpos + 0.01 + it.d, ub); rot = -math.pi / 2; org = (cpos + 0.01, u)
                        else:
                            r = (cpos - 0.01 - it.d, ua, cpos - 0.01, ub); rot = math.pi / 2; org = (cpos - 0.01, u)
                    if r[0] < x0 - 1e-3 or r[2] > x1 + 1e-3 or r[1] < y0 - 1e-3 or r[3] > y1 + 1e-3:
                        continue
                    if overl(r, placed) or overl(r, clear, 0.0) or not alive_rect(r):
                        continue
                    if it.col and not it.wall and not self.conn_ok(room, colr + [r], clear):
                        continue
                    M = Matrix.Translation(Vector((org[0], org[1], zf))) @ Matrix.Rotation(rot, 4, 'Z')
                    self.ic.part(it.acc, M)
                    placed.append(r + (it.name,))
                    if it.col and not it.wall:
                        self.colx.append(((r[0], r[1], zf), (r[2], r[3], zf + it.col_h))); colr.append(r)
                    if it.loot_h is not None:
                        lx = (r[0] + r[2]) / 2; ly = (r[1] + r[3]) / 2
                        self.loot.append((lx, ly, zf + it.loot_h, room['type']))
                    if key == 'tezgah' and rng.random() < 0.9:
                        up = FU.upper_cabinets(rng, it.w)
                        okw = all(not (ub > o['u0'] and ua < o['u1']) for o in opens if o['kind'] == 'window')
                        if okw:
                            self.ic.part(up.acc, M)
                    ok = True
                    break
                if ok:
                    break
        # debris & papers
        npiles = 1
        if self.collapse and room['level'] == self.collapse[2] - 1:
            (rx0, ry0, rx1, ry1) = self.collapse[0]
            if x0 < rx1 and x1 > rx0 and y0 < ry1 and y1 > ry0:
                debris = 1.0; npiles = 4
        for _pi in range(npiles):
          if rng.random() < debris:
            big = npiles > 1
            pile = FU.rubble_pile(rng, rng.uniform(0.6, 1.0) if big else rng.uniform(0.4, 0.8), rng.uniform(0.2, 0.35) if big else rng.uniform(0.12, 0.3), 30 if big else 18)
            for _ in range(8):
                px = rng.uniform(x0 + 0.5, x1 - 0.5); py = rng.uniform(y0 + 0.2, y1 - 0.9)
                r = (px - pile.w / 2, py, px + pile.w / 2, py + pile.d)
                if r[0] >= x0 and r[2] <= x1 and r[3] <= y1 and not overl(r, placed, 0) and not overl(r, clear, 0):
                    self.ic.part(pile.acc, Matrix.Translation(Vector((px, py, zf))))
                    placed.append(r + ('moloz',))
                    break
        if rng.random() < 0.6:
            pp = FU.papers(rng, rng.randint(3, 9), min(rw, rd) * 0.3)
            px = (x0 + x1) / 2; py = (y0 + y1) / 2 - pp.d / 2
            if self.alive(px, py, zf + 0.1):
                self.ic.part(pp.acc, Matrix.Translation(Vector((px, py, zf))))
        # floor loot if room has none
        if not any(abs(l[2] - zf) < 2.0 and x0 <= l[0] <= x1 and y0 <= l[1] <= y1 for l in self.loot):
            px = (x0 + x1) / 2 + rng.uniform(-0.3, 0.3); py = (y0 + y1) / 2 + rng.uniform(-0.3, 0.3)
            if self.alive(px, py, zf + 0.1):
                self.loot.append((px, py, zf + 0.02, room['type']))
        # ceiling lamp(s)
        ceil = room.get('ceil', CEIL)
        if ceil:
            nlx = max(1, int(rw / 8.0)); nly = max(1, int(rd / 8.0))
            for i in range(nlx):
                for j in range(nly):
                    lx, ly = x0 + rw * (i + 0.5) / nlx, y0 + rd * (j + 0.5) / nly
                    if self.alive(lx, ly, zf + 1):
                        FU.ceiling_lamp(self.ic, lx, ly, zf + ceil, rng)
                        self.lights.append((lx, ly, zf + ceil - 0.35))

    def hall_grid(self, room, key, placed, clear, rng, colr):
        """rows of large items (racks / machines) in a big hall with aisles; spec 'key@pitchx@pitchy@prob'"""
        parts = key.split('@')
        key = parts[0]; px = float(parts[1]) if len(parts) > 1 else 4.0; py = float(parts[2]) if len(parts) > 2 else 3.0
        prob = float(parts[3]) if len(parts) > 3 else 0.85
        x0, y0, x1, y1 = room['rect']; zf = room['z']
        for xi in range(int((x1 - x0 - 3.0) / px) + 1):
            for yi in range(int((y1 - y0 - 3.0) / py) + 1):
                if rng.random() > prob:
                    continue
                it = FU.make(key, rng, room)
                rot = math.pi / 2 if it.w > it.d and px < py else 0.0
                w, d = (it.w, it.d) if rot == 0 else (it.d, it.w)
                cxp = x0 + 1.5 + xi * px + w / 2; cyp = y0 + 1.5 + yi * py + d / 2
                r = (cxp - w / 2, cyp - d / 2, cxp + w / 2, cyp + d / 2)
                if r[2] > x1 - 1.5 or r[3] > y1 - 1.5:
                    continue
                if any(r[0] < q[2] + 0.3 and r[2] > q[0] - 0.3 and r[1] < q[3] + 0.3 and r[3] > q[1] - 0.3 for q in placed + clear):
                    continue
                if not all(self.alive(qx, qy, zf + 0.1) for qx, qy in ((r[0], r[1]), (r[2], r[3]), (cxp, cyp))):
                    continue
                if not self.conn_ok(room, colr + [r], clear):
                    continue
                M = Matrix.Translation(Vector((cxp, cyp, zf))) @ Matrix.Rotation(rot, 4, 'Z') @ Matrix.Translation(Vector((0, -it.d / 2, 0)))
                self.ic.part(it.acc, M)
                placed.append(r + (it.name,))
                self.colx.append(((r[0], r[1], zf), (r[2], r[3], zf + it.col_h))); colr.append(r)
                if it.loot_h is not None and rng.random() < 0.5:
                    self.loot.append((cxp, cyp, zf + it.loot_h, room['type']))

    def desk_grid(self, room, placed, clear, rng, colr=None):
        colr = colr if colr is not None else []
        x0, y0, x1, y1 = room['rect']; zf = room['z']
        # rows facing -y (board on S wall assumed handled), leave 1.2 m aisle on one side
        cols = int((x1 - x0 - 1.6) / 1.6); rows = int((y1 - y0 - 3.2) / 1.25)
        for i in range(max(cols, 0)):
            for j in range(max(rows, 0)):
                if rng.random() < 0.12:
                    continue
                it = FU.school_desk(rng)
                cxp = x0 + 0.9 + i * 1.6 + 0.6; cyp = y0 + 2.4 + j * 1.25
                r = (cxp - 0.6, cyp, cxp + 0.6, cyp + 1.0)
                if r[2] > x1 - 1.1 or r[3] > y1 - 0.2:
                    continue
                if any(r[0] < q[2] and r[2] > q[0] and r[1] < q[3] and r[3] > q[1] for q in placed + clear):
                    continue
                if not self.alive(cxp, cyp, zf + 0.1):
                    continue
                cr = (cxp - 0.6, cyp, cxp + 0.6, cyp + 0.5)
                if not self.conn_ok(room, colr + [cr], clear):
                    continue
                self.ic.part(it.acc, Matrix.Translation(Vector((cxp, cyp, zf))))
                placed.append(r + ('sira',))
                self.colx.append(((cxp - 0.6, cyp, zf), (cxp + 0.6, cyp + 0.5, zf + 0.75))); colr.append(cr)
                if rng.random() < 0.3:
                    self.loot.append((cxp, cyp + 0.25, zf + 0.75, room['type']))

    # ------------------------------------------------------------ damage
    def set_collapse(self, region, m):
        self.collapse = (region, m * FH - ST, m)

    def apply_collapse(self):
        if not self.collapse:
            return
        region, zf, m = self.collapse
        def clip_list(lst):
            out = []
            for b in lst:
                if b.mx[2] > zf + 1e-3:
                    if b.mn[2] >= zf - 1e-3:
                        out.extend(clip_box_xy(b, region))
                    else:
                        # box straddles cut height: lower part stays, upper part clipped
                        lo = B(b.mn, (b.mx[0], b.mx[1], zf), b.mats, b.vis, b.col, b.lod1, b.skip, b.tag)
                        hi = B((b.mn[0], b.mn[1], zf), b.mx, b.mats, b.vis, b.col, b.lod1, b.skip, b.tag)
                        out.append(lo); out.extend(clip_box_xy(hi, region))
                else:
                    out.append(b)
            return out
        self.boxes = clip_list(self.boxes)
        self.l1boxes = clip_list(self.l1boxes)
        self.doors = [d for d in self.doors if self.alive(*(self.pt(d['axis'], d['c'], (d['u0'] + d['u1']) / 2) + (d['z'] + 0.5,)))]
        rng = self.rng
        x0, y0, x1, y1 = region
        fx0, fy0, fx1, fy1 = max(x0, 0), max(y0, 0), min(x1, self.W), min(y1, self.D)
        # jagged edges along cut lines at each removed slab level and on top of remaining walls
        lines = []
        if x0 > 0: lines.append(('y', x0, fy0, fy1))
        if x1 < self.W: lines.append(('y', x1, fy0, fy1))
        if y0 > 0: lines.append(('x', y0, fx0, fx1))
        if y1 < self.D: lines.append(('x', y1, fx0, fx1))
        for lev in range(m, self.F + 1):
            z = lev * FH - 0.12
            for (ax, c, a0, a1) in lines:
                u = a0
                while u < a1:
                    s = rng.uniform(0.15, 0.4)
                    sub = Acc(); cbox(sub, (-s, -s * 0.6, -s * 0.4), (s, s * 0.6, s * 0.4), rng.choice(['Beton', 'Beton_Koyu', 'Moloz']), 0.02)
                    p = (u, c + rng.uniform(-0.1, 0.1), z) if ax == 'x' else (c + rng.uniform(-0.1, 0.1), u, z)
                    M = Matrix.Translation(Vector(p)) @ Matrix.Rotation(rng.uniform(0, 6.28), 4, 'Z') @ Matrix.Rotation(rng.uniform(-0.6, 0.6), 4, 'X')
                    self.det.part(sub, M)
                    if rng.random() < 0.35:  # rebar
                        d = Vector((rng.uniform(-0.3, 0.3), rng.uniform(-0.3, 0.3), rng.uniform(-0.2, 0.25)))
                        if ax == 'x':
                            d.y = abs(d.y) + 0.3 if (y0 <= 0) else -(abs(d.y) + 0.3)
                        else:
                            d.x = abs(d.x) + 0.3 if (x1 >= self.W) else -(abs(d.x) + 0.3)
                        a = Vector(p); b = a + d
                        self.rebar(a, b)
                    u += s * 1.6
        # rubble mound inside on floor m-1 and outside spill
        self.collapsed_rooms = m - 1
        # outside spill on the open facade sides (never in front of ground-floor entrances)
        hh = min(1.0, 0.3 + 0.25 * (self.F - m + 1))
        def segs(side, a0, a1):
            opens = [(o['u0'] - 0.9, o['u1'] + 0.9) for o in self.ops
                     if o.get('ext') and o['level'] == 0 and o.get('side') == side and o['kind'] in ('door', 'store', 'gate', 'balc') and o['zb'] < 0.6]
            out = [(a0, a1)]
            for (u0, u1) in opens:
                nxt = []
                for (s0, s1) in out:
                    if u1 <= s0 or u0 >= s1:
                        nxt.append((s0, s1)); continue
                    if u0 - s0 > 1.0: nxt.append((s0, u0))
                    if s1 - u1 > 1.0: nxt.append((u1, s1))
                out = nxt
            return out
        if y0 <= 0:
            for (s0, s1) in segs('S', fx0 + 0.3, fx1 - 0.3):
                self.mound((s0, -2.6, s1, -0.02), 0.0, hh, None, edge='+y')
            self.extent[1] = min(self.extent[1], -2.8)
        if y1 >= self.D:
            for (s0, s1) in segs('N', fx0 + 0.3, fx1 - 0.3):
                self.mound((s0, self.D + 0.02, s1, self.D + 2.6), 0.0, hh, None, edge='-y')
            self.extent[3] = max(self.extent[3], self.D + 2.8)
        if x0 <= 0:
            for (s0, s1) in segs('W', fy0 + 0.3, fy1 - 0.3):
                self.mound((-2.6, s0, -0.02, s1), 0.0, hh, None, edge='+x')
            self.extent[0] = min(self.extent[0], -2.8)
        if x1 >= self.W:
            for (s0, s1) in segs('E', fy0 + 0.3, fy1 - 0.3):
                self.mound((self.W + 0.02, s0, self.W + 2.6, s1), 0.0, hh, None, edge='-x')
            self.extent[2] = max(self.extent[2], self.W + 2.8)

    def rebar(self, a, b):
        d = b - a; L = d.length
        if L < 0.05:
            return
        sub = Acc(); cyl(sub, (0, 0, 0), 0.008, L, 'Metal_Gri', 5)
        rot = Vector((0, 0, 1)).rotation_difference(d.normalized()).to_matrix().to_4x4()
        self.det.part(sub, Matrix.Translation(a) @ rot)

    def mound(self, rect, z0, h, region, edge=None, res=0.4):
        """walkable rubble heightfield over rect; peak toward `edge` side (building wall) or centre"""
        x0, y0, x1, y1 = rect
        if x1 - x0 < 0.6 or y1 - y0 < 0.6:
            return
        nx = max(2, int((x1 - x0) / res)); ny = max(2, int((y1 - y0) / res))
        rng = self.rng
        def H(i, j):
            u = i / nx; v = j / ny
            if edge == '+y': t = v
            elif edge == '-y': t = 1 - v
            elif edge == '+x': t = u
            elif edge == '-x': t = 1 - u
            else: t = 1 - max(abs(u - 0.5), abs(v - 0.5)) * 2
            base = h * (max(0.0, t) ** 1.3)
            if i in (0, nx) or j in (0, ny):
                base = 0.0 if edge is None else base * (0.0 if (i in (0, nx) and edge in ('+y', '-y')) or (j in (0, ny) and edge in ('+x', '-x')) else 1.0)
            return z0 + base + (rng.uniform(-0.04, 0.06) if 0 < i < nx and 0 < j < ny else 0) + 0.005
        grid = [[(x0 + (x1 - x0) * i / nx, y0 + (y1 - y0) * j / ny, H(i, j)) for j in range(ny + 1)] for i in range(nx + 1)]
        for i in range(nx):
            for j in range(ny):
                q = [grid[i][j], grid[i + 1][j], grid[i + 1][j + 1], grid[i][j + 1]]
                self.det.poly(q, 'Moloz'); self.colacc.poly(q, 'COL')
        # chunks on top
        for _ in range(int((x1 - x0) * (y1 - y0) * 2.5)):
            i = rng.randrange(nx); j = rng.randrange(ny)
            p = grid[i][j]
            s = rng.uniform(0.08, 0.35)
            sub = Acc(); cbox(sub, (-s, -s * 0.7, -s * 0.3), (s, s * 0.7, s * 0.4), rng.choice(['Beton', 'Moloz', 'Tugla', 'Beton_Koyu']), 0.02)
            self.det.part(sub, Matrix.Translation(Vector(p)) @ Matrix.Rotation(rng.uniform(0, 6.28), 4, 'Z') @ Matrix.Rotation(rng.uniform(-0.5, 0.5), 4, 'Y'))

    def hole_rims(self, o, outward):
        rng = self.rng
        ax, c, u0, u1, zb, zt = o['axis'], o['c'], o['u0'], o['u1'], o['zb'], o['zt']
        per = 2 * ((u1 - u0) + (zt - zb)); n = int(per / 0.25)
        for i in range(n):
            t = i / n * per
            if t < u1 - u0: u, z = u0 + t, zb
            elif t < (u1 - u0) + (zt - zb): u, z = u1, zb + (t - (u1 - u0))
            elif t < 2 * (u1 - u0) + (zt - zb): u, z = u1 - (t - (u1 - u0) - (zt - zb)), zt
            else: u, z = u0, zt - (t - 2 * (u1 - u0) - (zt - zb))
            s = rng.uniform(0.07, 0.2)
            sub = Acc(); cbox(sub, (-s, -T_EXT * 0.55, -s), (s, T_EXT * 0.55, s), rng.choice(['Tugla', 'Beton', 'Moloz']), 0.02)
            p = self.pt3(ax, c, u, z)
            rotz = 0 if ax == 'x' else math.pi / 2
            self.det.part(sub, Matrix.Translation(Vector(p)) @ Matrix.Rotation(rotz, 4, 'Z') @ Matrix.Rotation(rng.uniform(-0.6, 0.6), 4, 'Y'))
        if zb < 0.5 + o.get('zf', 0):
            pass

    # ------------------------------------------------------------ assembly
    def emit_floors(self):
        for (rect, z, mat) in self.floors:
            rs = [rect]
            if self.collapse:
                region, zf, m = self.collapse
                if z >= zf - 1e-3:
                    rs = rect_minus(rect, [region])
            for (x0, y0, x1, y1) in rs:
                self.det.poly([(x0, y0, z + 0.004), (x1, y0, z + 0.004), (x1, y1, z + 0.004), (x0, y1, z + 0.004)], mat)
        self.floors = []

    def assemble(self):
        self.emit_floors()
        lod0 = Acc(); col = Acc()
        for b in self.boxes:
            if b.vis:
                lod0.box(b.mn, b.mx, b.mats, b.skip)
            if b.col:
                col.box(b.mn, b.mx, 'COL')
        for (mn, mx) in self.colx:
            col.box(mn, mx, 'COL')
        col.extend(self.colacc)
        lod1 = Acc()
        for b in self.l1boxes:
            lod1.box(b.mn, b.mx, b.mats)
        lod1.extend(self.l1)
        return dict(LOD0=lod0, Detay=self.det, Ic=self.ic, LOD1=lod1, LOD2=self.l2, COL=col)

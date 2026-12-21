# SON CEPHE - building generator core: materials, mesh accumulation, boxes, walls, slabs, stairs, blender output
import math, json, os
import bpy, bmesh
from mathutils import Vector, Matrix

TEXDIR = '/home/user/SonCephe/Assets/SonCephe/Art/Map/Textures'
TEXREG = json.load(open(os.path.join(TEXDIR, '_map_materials.json')))

FH = 3.0      # floor to floor
ST = 0.25     # slab thickness
T_EXT = 0.3   # exterior wall
T_INT = 0.12  # partition
CEIL = FH - ST

# ------------------------------------------------------------------ materials (name -> texture, tint, smoothness mul)
MATDEF = {}


def mdef(name, tex, tint=(1, 1, 1), tile=None, **kw):
    d = dict(tex=tex, tint=tint, tile=tile or (TEXREG.get(tex, {}).get('tile_m') or 1.0))
    d.update(kw)
    MATDEF[name] = d


mdef('Siva_Bej', 'Siva', (0.93, 0.85, 0.72))
mdef('Siva_Gri', 'Siva', (0.78, 0.78, 0.76))
mdef('Siva_Sari', 'Siva', (0.95, 0.84, 0.58))
mdef('Siva_Pembe', 'Siva', (0.92, 0.74, 0.68))
mdef('Siva_Mavi', 'Siva', (0.70, 0.78, 0.82))
mdef('Siva_Yesil', 'Siva', (0.72, 0.80, 0.66))
mdef('Siva_Beyaz', 'Siva', (0.97, 0.96, 0.93))
mdef('Tugla', 'Tugla')
mdef('Beton', 'Beton')
mdef('Beton_Koyu', 'Beton', (0.62, 0.62, 0.6))
mdef('Cati', 'Cati')
mdef('Kiremit', 'Kiremit')
mdef('Metal_Oluklu', 'Metal_Oluklu')
mdef('Metal_Oluklu_Kirmizi', 'Metal_Oluklu', (1.15, 0.62, 0.52))
mdef('Metal_Beyaz', 'Metal_Boyali', (0.95, 0.95, 0.93))
mdef('Metal_Gri', 'Metal_Boyali', (0.55, 0.57, 0.58))
mdef('Metal_Yesil', 'Metal_Boyali', (0.42, 0.48, 0.32))
mdef('Metal_Mavi', 'Metal_Boyali', (0.35, 0.48, 0.62))
mdef('Metal_Kirmizi', 'Metal_Boyali', (0.72, 0.18, 0.14))
mdef('Metal_Sari', 'Metal_Boyali', (0.88, 0.70, 0.18))
mdef('Yanik_Metal', 'Yanik_Metal')
mdef('Ahsap', 'Ahsap')
mdef('Ahsap_Koyu', 'Ahsap', (0.62, 0.55, 0.5))
mdef('Ahsap_Zemin', 'Ahsap_Zemin')
mdef('Fayans', 'Fayans')
mdef('Fayans_Mavi', 'Fayans', (0.78, 0.88, 0.95))
mdef('Ic_Beyaz', 'Ic_Duvar', (0.98, 0.97, 0.94))
mdef('Ic_Krem', 'Ic_Duvar', (0.98, 0.92, 0.80))
mdef('Ic_Yesil', 'Ic_Duvar', (0.80, 0.90, 0.78))
mdef('Ic_Mavi', 'Ic_Duvar', (0.80, 0.86, 0.94))
mdef('Ic_Pembe', 'Ic_Duvar', (0.96, 0.84, 0.82))
mdef('Tavan', 'Ic_Duvar', (1.0, 1.0, 0.98))
mdef('Kumas_Kirmizi', 'Kumas', (0.72, 0.28, 0.24))
mdef('Kumas_Mavi', 'Kumas', (0.34, 0.44, 0.62))
mdef('Kumas_Bej', 'Kumas', (0.86, 0.78, 0.64))
mdef('Kumas_Yesil', 'Kumas', (0.44, 0.52, 0.34))
mdef('Kumas_Gri', 'Kumas', (0.55, 0.55, 0.56))
mdef('Kumas_Beyaz', 'Kumas', (0.96, 0.96, 0.95))
mdef('Moloz', 'Moloz')
mdef('Cuval', 'Cuval')
mdef('Toprak', 'Toprak')
mdef('Kaldirim', 'Kaldirim')
mdef('Asfalt', 'Asfalt')
mdef('Cam', None, kind='transparent')
mdef('Pencere_Uzak', None, kind='solid', color=(0.06, 0.07, 0.08, 1), smooth=0.6)
mdef('Is_Lekesi', None, kind='solid', color=(0.05, 0.045, 0.04, 1), smooth=0.05)
mdef('Kagit', None, kind='solid', color=(0.80, 0.78, 0.72, 1), smooth=0.1)
mdef('Siyah_Plastik', None, kind='solid', color=(0.05, 0.05, 0.055, 1), smooth=0.45)
mdef('Beyaz_Seramik', None, kind='solid', color=(0.92, 0.92, 0.9, 1), smooth=0.8)
mdef('Krom', None, kind='solid', color=(0.75, 0.75, 0.75, 1), smooth=0.85, metallic=1.0)
mdef('Lamba', None, kind='emissive', color=(1.0, 0.86, 0.62, 1))
mdef('Kara_Tahta', None, kind='solid', color=(0.12, 0.2, 0.16, 1), smooth=0.2)
mdef('Kirmizi_Isaret', None, kind='solid', color=(0.75, 0.08, 0.08, 1), smooth=0.4)
mdef('COL', None, kind='collider')

MATNAMES = list(MATDEF.keys())


def tile_of(m):
    return MATDEF[m]['tile'] if MATDEF[m].get('tex') else 1.0


# ------------------------------------------------------------------ accumulator
class Acc:
    """polygon soup with per-face material + auto box-projected UVs (in metres / tile)"""

    def __init__(self):
        self.v = []; self.f = []; self.uv = []; self.m = []

    def poly(self, pts, mat, uvs=None):
        if len(pts) < 3:
            return
        a = Vector(pts[0]); b = Vector(pts[1]); c = Vector(pts[2])
        n = (b - a).cross(c - a)
        if n.length < 1e-12:
            # try other triangle (degenerate first triple)
            if len(pts) > 3:
                n = (Vector(pts[2]) - a).cross(Vector(pts[3]) - a)
            if n.length < 1e-12:
                return
        n.normalize()
        base = len(self.v)
        self.v.extend(tuple(p) for p in pts)
        self.f.append(tuple(range(base, base + len(pts))))
        self.m.append(mat)
        if uvs is None:
            t = tile_of(mat)
            ax = max(range(3), key=lambda i: abs(n[i]))
            out = []
            for p in pts:
                x, y, z = p
                if ax == 2:
                    u, v = (x, y) if n.z > 0 else (x, -y)
                elif ax == 1:
                    u, v = (x if n.y < 0 else -x), z
                else:
                    u, v = (y if n.x > 0 else -y), z
                out.append((u / t, v / t))
            uvs = out
        self.uv.append(tuple(uvs))

    def box(self, mn, mx, mats, skip=()):
        """mats: str or dict with keys -x +x -y +y -z +z (missing -> 'side' or first)"""
        x0, y0, z0 = mn; x1, y1, z1 = mx
        if x1 - x0 < 1e-4 or y1 - y0 < 1e-4 or z1 - z0 < 1e-4:
            return
        def M(k):
            if isinstance(mats, str):
                return mats
            return mats.get(k) or mats.get('side') or next(iter(mats.values()))
        F = {
            '-x': [(x0, y1, z0), (x0, y0, z0), (x0, y0, z1), (x0, y1, z1)],
            '+x': [(x1, y0, z0), (x1, y1, z0), (x1, y1, z1), (x1, y0, z1)],
            '-y': [(x0, y0, z0), (x1, y0, z0), (x1, y0, z1), (x0, y0, z1)],
            '+y': [(x1, y1, z0), (x0, y1, z0), (x0, y1, z1), (x1, y1, z1)],
            '-z': [(x0, y1, z0), (x1, y1, z0), (x1, y0, z0), (x0, y0, z0)],
            '+z': [(x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)],
        }
        for k, pts in F.items():
            if k in skip:
                continue
            self.poly(pts, M(k))

    def part(self, other, matrix, mat_override=None):
        """append another Acc transformed by a 4x4 Matrix (UVs recomputed in target space for tiling materials)"""
        for f, m, uv in zip(other.f, other.m, other.uv):
            pts = [tuple(matrix @ Vector(other.v[i])) for i in f]
            mm = mat_override or m
            self.poly(pts, mm, None if MATDEF[mm].get('tex') else uv)

    def extend(self, other):
        base = len(self.v)
        self.v.extend(other.v)
        self.f.extend(tuple(i + base for i in f) for f in other.f)
        self.uv.extend(other.uv); self.m.extend(other.m)

    def tris(self):
        return sum(len(f) - 2 for f in self.f)

    def translate(self, d):
        self.v = [(x + d[0], y + d[1], z + d[2]) for x, y, z in self.v]


# ------------------------------------------------------------------ primitives (into Acc, local coords)
def cyl(acc, c, r, h, mat, seg=10, z0=None, caps=True, axis='z', r2=None):
    """cylinder/cone along axis starting at c, length h (local ring in xy, permuted for x/y axes)"""
    r2 = r if r2 is None else r2
    def T(px, py, pz):
        if axis == 'z': return (c[0] + px, c[1] + py, c[2] + pz)
        if axis == 'x': return (c[0] + pz, c[1] + px, c[2] + py)
        return (c[0] + py, c[1] + pz, c[2] + px)
    p0 = [T(r * math.cos(2 * math.pi * i / seg), r * math.sin(2 * math.pi * i / seg), 0) for i in range(seg)]
    p1 = [T(r2 * math.cos(2 * math.pi * i / seg), r2 * math.sin(2 * math.pi * i / seg), h) for i in range(seg)]
    for i in range(seg):
        j = (i + 1) % seg
        acc.poly([p0[i], p0[j], p1[j], p1[i]], mat)
    if caps:
        if r2 > 1e-4:
            acc.poly(p1, mat)
        acc.poly(p0[::-1], mat)


def cbox(acc, mn, mx, mat, r=0.015):
    """chamfered box (45° bevel on all edges)"""
    x0, y0, z0 = mn; x1, y1, z1 = mx
    r = min(r, (x1 - x0) * 0.45, (y1 - y0) * 0.45, (z1 - z0) * 0.45)
    if r < 0.002:
        acc.box(mn, mx, mat); return
    X = (x0, x0 + r, x1 - r, x1); Y = (y0, y0 + r, y1 - r, y1); Z = (z0, z0 + r, z1 - r, z1)
    # 6 main faces
    acc.poly([(X[1], Y[0], Z[1]), (X[2], Y[0], Z[1]), (X[2], Y[0], Z[2]), (X[1], Y[0], Z[2])], mat)
    acc.poly([(X[2], Y[3], Z[1]), (X[1], Y[3], Z[1]), (X[1], Y[3], Z[2]), (X[2], Y[3], Z[2])], mat)
    acc.poly([(X[0], Y[2], Z[1]), (X[0], Y[1], Z[1]), (X[0], Y[1], Z[2]), (X[0], Y[2], Z[2])], mat)
    acc.poly([(X[3], Y[1], Z[1]), (X[3], Y[2], Z[1]), (X[3], Y[2], Z[2]), (X[3], Y[1], Z[2])], mat)
    acc.poly([(X[1], Y[1], Z[3]), (X[2], Y[1], Z[3]), (X[2], Y[2], Z[3]), (X[1], Y[2], Z[3])], mat)
    acc.poly([(X[1], Y[2], Z[0]), (X[2], Y[2], Z[0]), (X[2], Y[1], Z[0]), (X[1], Y[1], Z[0])], mat)
    # 12 edge chamfers
    acc.poly([(X[1], Y[0], Z[2]), (X[2], Y[0], Z[2]), (X[2], Y[1], Z[3]), (X[1], Y[1], Z[3])], mat)
    acc.poly([(X[2], Y[0], Z[1]), (X[1], Y[0], Z[1]), (X[1], Y[1], Z[0]), (X[2], Y[1], Z[0])], mat)
    acc.poly([(X[2], Y[3], Z[2]), (X[1], Y[3], Z[2]), (X[1], Y[2], Z[3]), (X[2], Y[2], Z[3])], mat)
    acc.poly([(X[1], Y[3], Z[1]), (X[2], Y[3], Z[1]), (X[2], Y[2], Z[0]), (X[1], Y[2], Z[0])], mat)
    acc.poly([(X[0], Y[2], Z[2]), (X[0], Y[1], Z[2]), (X[1], Y[1], Z[3]), (X[1], Y[2], Z[3])], mat)
    acc.poly([(X[0], Y[1], Z[1]), (X[0], Y[2], Z[1]), (X[1], Y[2], Z[0]), (X[1], Y[1], Z[0])], mat)
    acc.poly([(X[3], Y[1], Z[2]), (X[3], Y[2], Z[2]), (X[2], Y[2], Z[3]), (X[2], Y[1], Z[3])], mat)
    acc.poly([(X[3], Y[2], Z[1]), (X[3], Y[1], Z[1]), (X[2], Y[1], Z[0]), (X[2], Y[2], Z[0])], mat)
    acc.poly([(X[0], Y[1], Z[1]), (X[1], Y[0], Z[1]), (X[1], Y[0], Z[2]), (X[0], Y[1], Z[2])], mat)
    acc.poly([(X[2], Y[0], Z[1]), (X[3], Y[1], Z[1]), (X[3], Y[1], Z[2]), (X[2], Y[0], Z[2])], mat)
    acc.poly([(X[3], Y[2], Z[1]), (X[2], Y[3], Z[1]), (X[2], Y[3], Z[2]), (X[3], Y[2], Z[2])], mat)
    acc.poly([(X[1], Y[3], Z[1]), (X[0], Y[2], Z[1]), (X[0], Y[2], Z[2]), (X[1], Y[3], Z[2])], mat)
    # 8 corner triangles
    for (xa, xb) in ((0, 1), (3, 2)):
        for (ya, yb) in ((0, 1), (3, 2)):
            for (za, zb) in ((0, 1), (3, 2)):
                p1 = (X[xa], Y[yb], Z[zb]); p2 = (X[xb], Y[ya], Z[zb]); p3 = (X[xb], Y[yb], Z[za])
                # orient outward
                ctr = Vector(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2))
                n = (Vector(p2) - Vector(p1)).cross(Vector(p3) - Vector(p1))
                if n.dot(Vector(p1) - ctr) < 0:
                    p2, p3 = p3, p2
                acc.poly([p1, p2, p3], mat)


def slab_tri(acc, pts, h, mat_top, mat_side, mat_bot):
    """extrude a convex polygon (ccw) up by h"""
    top = [(x, y, z + h) for x, y, z in pts]
    acc.poly(top, mat_top); acc.poly(pts[::-1], mat_bot)
    n = len(pts)
    for i in range(n):
        j = (i + 1) % n
        acc.poly([pts[i], pts[j], top[j], top[i]], mat_side)


# ------------------------------------------------------------------ structural boxes (kept as data for clipping)
class B:
    __slots__ = ('mn', 'mx', 'mats', 'vis', 'col', 'lod1', 'skip', 'tag')

    def __init__(self, mn, mx, mats, vis=True, col=True, lod1=False, skip=(), tag=''):
        self.mn = tuple(mn); self.mx = tuple(mx); self.mats = mats
        self.vis = vis; self.col = col; self.lod1 = lod1; self.skip = tuple(skip); self.tag = tag


def wall_boxes(axis, c, a0, a1, t, z0, z1, mat_neg, mat_pos, openings=(), bands=(), mat_end=None, tag='', col=True, lod1=False):
    """Wall running along `axis` ('x' or 'y') at centre coordinate c (other axis), from a0..a1, height z0..z1.
    openings: list of (u0, u1, zb, zt). bands: list of (zb, zt, mat_neg, mat_pos) material bands overriding by height."""
    out = []
    ops = sorted([o for o in openings if o[1] > a0 + 1e-4 and o[0] < a1 - 1e-4], key=lambda o: o[0])
    mat_end = mat_end or mat_neg

    def mk(u0, u1, zb, zt):
        if u1 - u0 < 1e-3 or zt - zb < 1e-3:
            return
        # split by bands
        cuts = sorted(set([zb, zt] + [b[0] for b in bands if zb < b[0] < zt] + [b[1] for b in bands if zb < b[1] < zt]))
        for i in range(len(cuts) - 1):
            za, zc = cuts[i], cuts[i + 1]
            mn_, mp_ = mat_neg, mat_pos
            for b in bands:
                if b[0] <= za + 1e-4 and zc <= b[1] + 1e-4:
                    mn_ = b[2] or mn_; mp_ = b[3] or mp_
            if axis == 'x':
                mats = {'-y': mn_, '+y': mp_, 'side': mat_end, '-x': mat_end, '+x': mat_end, '-z': mat_end, '+z': mat_end}
                out.append(B((u0, c - t / 2, za), (u1, c + t / 2, zc), mats, col=col, lod1=lod1, tag=tag))
            else:
                mats = {'-x': mn_, '+x': mp_, 'side': mat_end, '-y': mat_end, '+y': mat_end, '-z': mat_end, '+z': mat_end}
                out.append(B((c - t / 2, u0, za), (c + t / 2, u1, zc), mats, col=col, lod1=lod1, tag=tag))
    cur = a0
    for (u0, u1, zb, zt) in ops:
        u0 = max(u0, a0); u1 = min(u1, a1)
        if u0 > cur:
            mk(cur, u0, z0, z1)
        mk(u0, u1, z0, max(z0, zb))
        mk(u0, u1, min(z1, zt), z1)
        cur = max(cur, u1)
    if cur < a1:
        mk(cur, a1, z0, z1)
    return out


def rect_minus(rect, holes):
    """axis-aligned rect (x0,y0,x1,y1) minus holes -> list of rects (grid decomposition, merged per row)"""
    x0, y0, x1, y1 = rect
    xs = sorted(set([x0, x1] + [min(max(h[0], x0), x1) for h in holes] + [min(max(h[2], x0), x1) for h in holes]))
    ys = sorted(set([y0, y1] + [min(max(h[1], y0), y1) for h in holes] + [min(max(h[3], y0), y1) for h in holes]))
    out = []
    for j in range(len(ys) - 1):
        row = []
        for i in range(len(xs) - 1):
            cxm = (xs[i] + xs[i + 1]) / 2; cym = (ys[j] + ys[j + 1]) / 2
            inside = any(h[0] < cxm < h[2] and h[1] < cym < h[3] for h in holes)
            if not inside and xs[i + 1] - xs[i] > 1e-4:
                if row and abs(row[-1][2] - xs[i]) < 1e-6:
                    row[-1] = (row[-1][0], ys[j], xs[i + 1], ys[j + 1])
                else:
                    row.append((xs[i], ys[j], xs[i + 1], ys[j + 1]))
        out.extend(row)
    return [r for r in out if r[3] - r[1] > 1e-4]


def clip_box_xy(b, region):
    """subtract region (x0,y0,x1,y1) from box footprint -> list of boxes"""
    x0, y0, x1, y1 = region
    if b.mx[0] <= x0 or b.mn[0] >= x1 or b.mx[1] <= y0 or b.mn[1] >= y1:
        return [b]
    rs = rect_minus((b.mn[0], b.mn[1], b.mx[0], b.mx[1]), [region])
    out = []
    for r in rs:
        out.append(B((r[0], r[1], b.mn[2]), (r[2], r[3], b.mx[2]), b.mats, b.vis, b.col, b.lod1, b.skip, b.tag))
    return out


# ------------------------------------------------------------------ U stair core
STAIR_RISERS = 9          # per flight (2 flights per floor)
STAIR_TREAD = 0.28
STAIR_W = 1.2             # flight width
CORE_IW = 2.6             # interior width
NEAR_L = 1.3
FLIGHT_L = (STAIR_RISERS - 1) * STAIR_TREAD   # 2.24
FAR_L = 1.46
CORE_IL = NEAR_L + FLIGHT_L + FAR_L           # 5.0


def stair_flight(boxes, x0, x1, y_start, direction, z_start, rise_total, mat_tread, mat_side, tag='stair'):
    """straight flight: risers=STAIR_RISERS (last riser onto landing). direction +1/-1 along y.
    each tread is a box with a thick underside (sawtooth soffit)."""
    rh = rise_total / STAIR_RISERS
    for i in range(STAIR_RISERS - 1):
        ztop = z_start + (i + 1) * rh
        ya = y_start + direction * i * STAIR_TREAD
        yb = y_start + direction * (i + 1) * STAIR_TREAD
        y0, y1 = min(ya, yb), max(ya, yb)
        zb = max(z_start, ztop - rh - 0.22)
        boxes.append(B((x0, y0, zb), (x1, y1, ztop), {'+z': mat_tread, 'side': mat_side, '-z': mat_side}, tag=tag))


def stair_core(boxes, cx, cy0, z0, mat_tread, mat_side, mat_wall_in, levels):
    """U stair from z0 up `levels` floors. Flight 1 on -x half going +y, flight 2 on +x half going -y.
    central wall between flights. returns slab hole rect (x0,y0,x1,y1) for upper slabs."""
    xl0, xl1 = cx - CORE_IW / 2, cx - 0.1
    xr0, xr1 = cx + 0.1, cx + CORE_IW / 2
    yf0 = cy0 + NEAR_L; yf1 = yf0 + FLIGHT_L; yend = cy0 + CORE_IL
    for k in range(levels):
        zb = z0 + k * FH
        stair_flight(boxes, xl0, xl1, yf0, +1, zb, FH / 2, mat_tread, mat_side)
        # far landing
        boxes.append(B((xl0, yf1, zb + FH / 2 - 0.2), (xr1, yend, zb + FH / 2), {'+z': mat_tread, 'side': mat_side, '-z': 'Tavan'}, tag='stair'))
        stair_flight(boxes, xr0, xr1, yf1, -1, zb + FH / 2, FH / 2, mat_tread, mat_side)
        # central wall
        boxes.append(B((xl1, yf0, zb), (xr0, yf1, zb + FH), {'side': mat_wall_in}, tag='stairwall'))
    return (xl0, yf0, xr1, yend)

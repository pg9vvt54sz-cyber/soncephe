# SON CEPHE - prop kit generator (street furniture, military barriers, wrecks, rubble, trees)
# run: venv/bin/python -I pgen_props.py -- [all|Name,Name] [noprev] [noexport]
import sys, os, json, math, time, random
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import bpy
from mathutils import Vector, Matrix
import numpy as np
import bgen_core as C
from bgen_core import Acc, cyl, cbox, mdef
import bgen_run as RUN

OUT = '/home/user/SonCephe/Assets/SonCephe/Art/Map/Proplar'
PREV = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'onizleme', 'proplar')

# extra materials for props
mdef('Kabuk', 'Kabuk')
mdef('Yaprak', 'Yaprak', kind='cutout')
mdef('Oluklu_Mavi', 'Metal_Oluklu', (0.45, 0.62, 0.85))
mdef('Oluklu_Yesil', 'Metal_Oluklu', (0.55, 0.75, 0.50))
mdef('Oluklu_Turuncu', 'Metal_Oluklu', (1.25, 0.72, 0.38))
mdef('Oluklu_Kirmizi', 'Metal_Oluklu', (1.10, 0.50, 0.42))
mdef('Metal_Koyu', 'Metal_Boyali', (0.30, 0.31, 0.32))
mdef('Metal_Turuncu', 'Metal_Boyali', (0.95, 0.48, 0.15))
mdef('Pasli_Metal', 'Yanik_Metal', (1.25, 0.85, 0.65))
mdef('Beton_Acik', 'Beton', (1.08, 1.06, 1.02))
mdef('Kirmizi_Beyaz', 'Metal_Boyali', (0.85, 0.20, 0.16))
mdef('Ates', None, kind='emissive', color=(1.0, 0.45, 0.12, 1))
mdef('Lastik', None, kind='solid', color=(0.035, 0.035, 0.035, 1), smooth=0.25)
mdef('Isik_Kapali', None, kind='solid', color=(0.10, 0.09, 0.06, 1), smooth=0.8)


# ------------------------------------------------------------------ helpers
def T(x=0, y=0, z=0):
    return Matrix.Translation((x, y, z))


def Rz(a):
    return Matrix.Rotation(a, 4, 'Z')


def Rx(a):
    return Matrix.Rotation(a, 4, 'X')


def Ry(a):
    return Matrix.Rotation(a, 4, 'Y')


def seg_cyl(acc, p0, p1, r0, r1, mat, seg=8, caps=False):
    """tapered cylinder between two points"""
    p0 = Vector(p0); p1 = Vector(p1); d = p1 - p0
    L = d.length
    if L < 1e-4:
        return
    tmp = Acc()
    cyl(tmp, (0, 0, 0), r0, L, mat, seg=seg, caps=caps, r2=r1)
    q = d.normalized().to_track_quat('Z', 'Y')
    acc.part(tmp, T(*p0) @ q.to_matrix().to_4x4())


def ext_profile(acc, prof, x0, x1, mat):
    """extrude convex (y,z) profile (ccw seen from +x) along x"""
    n = len(prof)
    for i in range(n):
        j = (i + 1) % n
        (ya, za), (yb, zb) = prof[i], prof[j]
        acc.poly([(x0, ya, za), (x0, yb, zb), (x1, yb, zb), (x1, ya, za)][::-1], mat)
    acc.poly([(x1, y, z) for y, z in prof], mat)
    acc.poly([(x0, y, z) for y, z in prof][::-1], mat)


def col_box(col, mn, mx, M=None):
    a = Acc(); a.box(mn, mx, 'COL')
    col.part(a, M or Matrix.Identity(4), 'COL')


class P:
    def __init__(self, name, cat):
        self.name = name; self.cat = cat
        self.L0 = Acc(); self.L1 = None; self.L2 = None; self.COL = Acc()
        self.lights = []; self.notes = ''; self.decim = 0.4; self.colkind = 'box'
        self.extra = {}


# ------------------------------------------------------------------ street furniture
def street_lamp(name, bent=0.0, broken=False):
    p = P(name, 'sokak')
    a = Acc()
    cbox(a, (-0.18, -0.18, 0), (0.18, 0.18, 0.45), 'Beton', 0.03)
    cyl(a, (0, 0, 0.45), 0.10, 7.6, 'Metal_Gri', seg=10, r2=0.06)
    pts = [(0, 0, 7.9), (0.25, 0, 8.25), (0.7, 0, 8.45), (1.4, 0, 8.5), (1.9, 0, 8.45)]
    for i in range(len(pts) - 1):
        seg_cyl(a, pts[i], pts[i + 1], 0.05, 0.045, 'Metal_Gri', seg=8)
    cbox(a, (1.55, -0.18, 8.3), (2.25, 0.18, 8.48), 'Metal_Koyu', 0.04)
    a.box((1.62, -0.13, 8.29), (2.18, 0.13, 8.3), 'Isik_Kapali' if broken else 'Lamba')
    light = (1.9, 0, 8.2)
    M = Matrix.Identity(4)
    if bent:
        piv = 2.2
        M = T(0, 0, piv) @ Ry(bent) @ T(0, 0, -piv)
        low = Acc(); high = Acc()
        # split: rebuild pole in two pieces so the base stays vertical
        cbox(low, (-0.18, -0.18, 0), (0.18, 0.18, 0.45), 'Beton', 0.03)
        cyl(low, (0, 0, 0.45), 0.10, piv - 0.45, 'Metal_Gri', seg=10, r2=0.092)
        cyl(high, (0, 0, piv), 0.092, 7.6 - piv + 0.45, 'Metal_Gri', seg=10, r2=0.06)
        for i in range(len(pts) - 1):
            seg_cyl(high, pts[i], pts[i + 1], 0.05, 0.045, 'Metal_Gri', seg=8)
        cbox(high, (1.55, -0.18, 8.3), (2.25, 0.18, 8.48), 'Metal_Koyu', 0.04)
        high.box((1.62, -0.13, 8.29), (2.18, 0.13, 8.3), 'Isik_Kapali')
        a = low
        a.part(high, M)
        p.notes = 'eğilmiş direk, lamba bozuk'
    else:
        if not broken:
            p.lights.append(dict(pos=light, kind='sokak', range=18, intensity=1.0, flicker=False))
        else:
            p.notes = 'lamba kırık; gece titreyen ışık için flicker=true'
            p.lights.append(dict(pos=light, kind='sokak', range=14, intensity=0.6, flicker=True))
    p.L0 = a
    col_box(p.COL, (-0.18, -0.18, 0), (0.18, 0.18, 2.2))
    col_box(p.COL, (-0.09, -0.09, 2.2), (0.09, 0.09, 8.1), M)
    return p


def utility_pole(name, tilt=0.0, transformer=False):
    p = P(name, 'sokak')
    a = Acc()
    cyl(a, (0, 0, 0), 0.17, 10.0, 'Beton', seg=8, r2=0.10)
    a.box((-1.1, -0.06, 9.2), (1.1, 0.06, 9.32), 'Ahsap_Koyu')
    for x in (-0.95, -0.35, 0.35, 0.95):
        cyl(a, (x, 0, 9.32), 0.045, 0.14, 'Beyaz_Seramik', seg=8, r2=0.03)
    seg_cyl(a, (-0.7, 0, 9.24), (0, 0, 8.6), 0.025, 0.025, 'Metal_Koyu', 5)
    seg_cyl(a, (0.7, 0, 9.24), (0, 0, 8.6), 0.025, 0.025, 'Metal_Koyu', 5)
    if transformer:
        cbox(a, (-0.45, 0.18, 6.0), (0.45, 0.78, 7.2), 'Metal_Gri', 0.04)
        for x in (-0.25, 0, 0.25):
            cyl(a, (x, 0.48, 7.2), 0.05, 0.25, 'Beyaz_Seramik', seg=8)
        a.box((-0.4, 0.15, 5.95), (0.4, 0.2, 6.05), 'Metal_Koyu')
        p.notes = 'trafolu direk'
    M = T(0, 0, 0) @ Rx(tilt) if tilt else Matrix.Identity(4)
    if tilt:
        b = Acc(); b.part(a, M); a = b
        p.notes = (p.notes + ' ' if p.notes else '') + f'{math.degrees(tilt):.0f}° yatmış'
    p.L0 = a
    col_box(p.COL, (-0.16, -0.16, 0), (0.16, 0.16, 9.4), M)
    return p


def jersey(name, length=3.0, color='Beton_Acik', damaged=False):
    p = P(name, 'bariyer')
    prof = [(-0.3, 0), (0.3, 0), (0.3, 0.08), (0.17, 0.33), (0.075, 0.81), (-0.075, 0.81), (-0.17, 0.33), (-0.3, 0.08)]
    a = Acc()
    if damaged:
        ext_profile(a, prof, -length / 2, length / 2 - 0.55, color)
        prof2 = [(y, min(z, 0.45 + 0.4 * (y + 0.3))) for y, z in prof]
        ext_profile(a, [q for q in prof2], length / 2 - 0.55, length / 2, color)
        seg_cyl(a, (length / 2 - 0.1, -0.05, 0.5), (length / 2 + 0.15, -0.1, 0.78), 0.008, 0.008, 'Pasli_Metal', 4)
        seg_cyl(a, (length / 2 - 0.1, 0.05, 0.5), (length / 2 + 0.1, 0.12, 0.85), 0.008, 0.008, 'Pasli_Metal', 4)
    else:
        ext_profile(a, prof, -length / 2, length / 2, color)
    for x in (-length / 2 + 0.4, length / 2 - 0.4):
        a.box((x - 0.12, -0.31, 0.0), (x + 0.12, 0.31, 0.08), 'Beton_Koyu')
    p.L0 = a
    col_box(p.COL, (-length / 2, -0.3, 0), (length / 2, 0.3, 0.4))
    col_box(p.COL, (-length / 2, -0.12, 0.4), (length / 2, 0.12, 0.81))
    p.decim = 1.0
    return p


def sandbag_acc():
    b = Acc()
    cbox(b, (-0.29, -0.17, 0), (0.29, 0.17, 0.14), 'Cuval', 0.05)
    return b


def sandbag_wall(name, length=3.0, rows=4):
    p = P(name, 'askeri')
    bag = sandbag_acc(); rng = random.Random(hash(name) & 0xffff)
    a = Acc()
    for r in range(rows):
        n = int(length / 0.56)
        off = 0.28 if r % 2 else 0.0
        for i in range(n - (1 if r % 2 else 0)):
            x = -length / 2 + 0.28 + i * 0.56 + off
            for dy in ((-0.17, 0.17) if r < 2 else (0.0,)):
                M = T(x + rng.uniform(-0.02, 0.02), dy, r * 0.13) @ Rz(rng.uniform(-0.06, 0.06))
                a.part(bag, M)
    p.L0 = a
    col_box(p.COL, (-length / 2, -0.34, 0), (length / 2, 0.34, 0.26))
    col_box(p.COL, (-length / 2, -0.17, 0.26), (length / 2, 0.17, rows * 0.13 + 0.01))
    return p


def sandbag_nest(name, radius=1.7, rows=6, arc=270):
    """U/ring shaped firing position, opening at -y"""
    p = P(name, 'askeri')
    bag = sandbag_acc(); rng = random.Random(7)
    a = Acc()
    a0 = math.radians(-90 + (360 - arc) / 2)
    span = math.radians(arc)
    for r in range(rows):
        rad = radius - (0.0 if r < 3 else 0.0)
        n = int(rad * span / 0.56)
        off = 0.5 if r % 2 else 0.0
        for i in range(n):
            t = a0 + (i + off + 0.5) / n * span
            for dr in ((-0.17, 0.17) if r < 3 else (0.0,)):
                rr = rad + dr
                M = T(rr * math.cos(t), rr * math.sin(t), r * 0.13) @ Rz(t + math.pi / 2 + rng.uniform(-0.05, 0.05))
                a.part(bag, M)
    p.L0 = a
    for k in range(12):
        t0 = a0 + k / 12 * span; t1 = a0 + (k + 1) / 12 * span
        tm = (t0 + t1) / 2; seg = radius * (t1 - t0) + 0.1
        M = T(radius * math.cos(tm), radius * math.sin(tm), 0) @ Rz(tm + math.pi / 2)
        col_box(p.COL, (-seg / 2, -0.32, 0), (seg / 2, 0.32, rows * 0.13 + 0.01), M)
    p.notes = 'mevzi; giriş -y (Unity +z) tarafında'
    return p


def hedgehog(name):
    p = P(name, 'askeri')
    L = 1.9
    beam = Acc()
    beam.box((-L / 2, -0.07, -0.006), (L / 2, 0.07, 0.006), 'Pasli_Metal')
    beam.box((-L / 2, -0.006, -0.07), (L / 2, 0.006, 0.07), 'Pasli_Metal')
    # rotate so (1,1,1) diagonal points up -> stands on three beam ends
    up = Vector((1, 1, 1)).normalized()
    q = up.rotation_difference(Vector((0, 0, 1)))
    R = q.to_matrix().to_4x4()
    h = (L / 2) / math.sqrt(3) + 0.05
    a = Acc()
    a.part(beam, T(0, 0, h) @ R)
    a.part(beam, T(0, 0, h) @ R @ Rz(math.pi / 2))
    a.part(beam, T(0, 0, h) @ R @ Ry(math.pi / 2))
    for x, y, z in ((0.0, 0, 0),):
        cbox(a, (-0.09, -0.09, h - 0.09), (0.09, 0.09, h + 0.09), 'Pasli_Metal', 0.01)
    p.L0 = a
    for M in (T(0, 0, h) @ R, T(0, 0, h) @ R @ Rz(math.pi / 2), T(0, 0, h) @ R @ Ry(math.pi / 2)):
        col_box(p.COL, (-L / 2, -0.07, -0.07), (L / 2, 0.07, 0.07), M)
    p.decim = 1.0
    return p


def concertina(name, length=4.0):
    p = P(name, 'askeri')
    a = Acc()
    R0 = 0.45; pitch = 0.16
    n = int(length / pitch); segs = 14
    pts = []
    for i in range(n * segs + 1):
        t = i / segs * 2 * math.pi
        x = -length / 2 + i / segs * pitch
        pts.append((x, R0 * math.cos(t), R0 + 0.02 + R0 * math.sin(t)))
    for i in range(len(pts) - 1):
        seg_cyl(a, pts[i], pts[i + 1], 0.006, 0.006, 'Pasli_Metal', 3)
    for x in (-length / 2, 0.0, length / 2):
        seg_cyl(a, (x, 0, 0), (x, 0, 1.0), 0.025, 0.02, 'Pasli_Metal', 5)
    p.L0 = a
    col_box(p.COL, (-length / 2, -0.47, 0), (length / 2, 0.47, 0.94))
    p.notes = 'dikenli tel; COL sadece engel (oyuncu üstünden atlayamaz)'
    p.decim = 0.5
    return p


def container(name, mat='Oluklu_Mavi', burnt=False, doors_open=False):
    p = P(name, 'konteyner')
    Lx, W, H = 6.06, 2.44, 2.59
    side = 'Yanik_Metal' if burnt else mat
    frame = 'Yanik_Metal' if burnt else 'Metal_Koyu'
    a = Acc()
    a.box((-Lx / 2 + 0.06, -W / 2 + 0.02, 0.12), (Lx / 2 - 0.06, W / 2 - 0.02, H - 0.08), {'-y': side, '+y': side, '+z': side, '-z': frame, '-x': side, '+x': frame})
    # corner posts & rails
    for sx in (-1, 1):
        for sy in (-1, 1):
            x0 = sx * Lx / 2 - (0.16 if sx > 0 else 0); y0 = sy * W / 2 - (0.16 if sy > 0 else 0)
            a.box((x0, y0, 0), (x0 + 0.16, y0 + 0.16, H), frame)
        a.box((-Lx / 2, sx * W / 2 - (0.1 if sx > 0 else 0), 0), (Lx / 2, sx * W / 2 + (0 if sx > 0 else 0.1), 0.16), frame)
        a.box((-Lx / 2, sx * W / 2 - (0.1 if sx > 0 else 0), H - 0.12), (Lx / 2, sx * W / 2 + (0 if sx > 0 else 0.1), H), frame)
    # doors at +x
    xd = Lx / 2 - 0.02
    if doors_open:
        a.box((Lx / 2 - 0.08, -W / 2 + 0.08, 0.12), (Lx / 2 - 0.06, W / 2 - 0.08, H - 0.1), 'Metal_Koyu')
        for sy in (-1, 1):
            M = T(Lx / 2, sy * (W / 2 - 0.05), 0) @ Rz(sy * math.radians(100))
            d = Acc(); d.box((0, -0.03, 0.15), (W / 2 - 0.08, 0.03, H - 0.12), side)
            a.part(d, M)
        p.notes = 'kapıları açık; içine girilebilir (boş)'
    else:
        a.box((xd, -W / 2 + 0.12, 0.14), (xd + 0.03, W / 2 - 0.12, H - 0.12), side)
        for y in (-0.75, -0.35, 0.35, 0.75):
            seg_cyl(a, (xd + 0.06, y, 0.25), (xd + 0.06, y, H - 0.2), 0.022, 0.022, 'Krom' if not burnt else 'Yanik_Metal', 6)
    p.L0 = a
    if doors_open:
        col_box(p.COL, (-Lx / 2, -W / 2, 0), (Lx / 2, -W / 2 + 0.1, H))
        col_box(p.COL, (-Lx / 2, W / 2 - 0.1, 0), (Lx / 2, W / 2, H))
        col_box(p.COL, (-Lx / 2, -W / 2, H - 0.12), (Lx / 2, W / 2, H))
        col_box(p.COL, (-Lx / 2, -W / 2, 0), (-Lx / 2 + 0.1, W / 2, H))
        col_box(p.COL, (-Lx / 2, -W / 2, 0), (Lx / 2, W / 2, 0.14))
    else:
        col_box(p.COL, (-Lx / 2, -W / 2, 0), (Lx / 2, W / 2, H))
    p.decim = 1.0
    return p


def barrel(name, mat='Metal_Mavi', fire=False):
    p = P(name, 'kucuk')
    a = Acc()
    cyl(a, (0, 0, 0), 0.29, 0.88, mat, seg=14)
    for z in (0.29, 0.59):
        cyl(a, (0, 0, z), 0.3, 0.03, mat, seg=14)
    if fire:
        cyl(a, (0, 0, 0.7), 0.26, 0.02, 'Ates', seg=12)
        for i in range(5):
            t = i / 5 * 2 * math.pi
            seg_cyl(a, (0.12 * math.cos(t), 0.12 * math.sin(t), 0.7), (0.05 * math.cos(t + 1), 0.05 * math.sin(t + 1), 0.95), 0.03, 0.02, 'Ahsap_Koyu', 5)
        p.lights.append(dict(pos=(0, 0, 1.1), kind='ates', range=7, intensity=1.2, flicker=True))
        p.extra['vfx'] = dict(kind='ates', pos=(0, 0, 0.9))
        p.notes = 'yanan varil: ışık + ateş/duman efekti noktası'
    p.L0 = a
    col_box(p.COL, (-0.29, -0.29, 0), (0.29, 0.29, 0.88))
    p.colkind = 'capsule'
    return p


def crates(name, stack=3):
    p = P(name, 'kucuk')
    a = Acc(); rng = random.Random(11)
    pos = [(0, 0, 0, 0.1), (1.05, 0.08, 0, -0.06), (0.5, 0.0, 1.0, 0.25)][:stack]
    for x, y, z, r in pos:
        c = Acc()
        cbox(c, (-0.5, -0.5, 0), (0.5, 0.5, 1.0), 'Ahsap', 0.02)
        for s in (-1, 1):
            c.box((-0.52, s * 0.5 - 0.02, 0.0), (-0.44, s * 0.5 + 0.02, 1.0), 'Ahsap_Koyu')
            c.box((0.44, s * 0.5 - 0.02, 0.0), (0.52, s * 0.5 + 0.02, 1.0), 'Ahsap_Koyu')
        a.part(c, T(x, y, z) @ Rz(r))
        col_box(p.COL, (-0.5, -0.5, 0), (0.5, 0.5, 1.0), T(x, y, z) @ Rz(r))
    p.L0 = a
    p.extra['loot'] = [(0.5, 0.0, 2.0)] if stack >= 3 else [(0, 0, 1.0)]
    p.decim = 1.0
    return p


def pallets(name, n=4):
    p = P(name, 'kucuk')
    a = Acc()
    for k in range(n):
        z = k * 0.145; r = (k % 2) * 0.05
        pl = Acc()
        for y in (-0.5, -0.25, 0, 0.25, 0.5):
            pl.box((-0.6, y - 0.05, 0.12), (0.6, y + 0.05, 0.145), 'Ahsap')
        for y in (-0.45, 0, 0.45):
            pl.box((-0.6, y - 0.05, 0.0), (0.6, y + 0.05, 0.12), 'Ahsap_Koyu')
        a.part(pl, T(0, 0, z) @ Rz(r))
    p.L0 = a
    col_box(p.COL, (-0.62, -0.55, 0), (0.62, 0.55, n * 0.145))
    p.decim = 1.0
    return p


def dumpster(name, mat='Metal_Yesil'):
    p = P(name, 'sokak')
    a = Acc()
    prof = [(-0.6, 0.18), (0.6, 0.18), (0.75, 1.25), (-0.75, 1.25)]
    ext_profile(a, [(y, z) for y, z in prof], -0.95, 0.95, mat)
    lid = Acc(); lid.box((-0.98, -0.8, 0), (0.98, 0.8, 0.05), 'Siyah_Plastik')
    a.part(lid, T(0, -0.8, 1.25) @ Rx(-0.25) @ T(0, 0.8, 0))
    for x in (-0.8, 0.8):
        for y in (-0.45, 0.45):
            cyl(a, (x, y - 0.03, 0.09), 0.08, 0.06, 'Lastik', seg=10, axis='y')
            a.box((x - 0.04, y - 0.04, 0.12), (x + 0.04, y + 0.04, 0.2), 'Metal_Koyu')
    p.L0 = a
    col_box(p.COL, (-0.95, -0.7, 0.0), (0.95, 0.7, 1.3))
    return p


def bus_stop(name, broken=True):
    p = P(name, 'sokak')
    a = Acc(); W = 4.0; D = 1.5; H = 2.5
    for x in (-W / 2 + 0.05, W / 2 - 0.05):
        for y in (-D / 2 + 0.05, D / 2 - 0.05):
            a.box((x - 0.05, y - 0.05, 0), (x + 0.05, y + 0.05, H), 'Metal_Gri')
    a.box((-W / 2 - 0.15, -D / 2 - 0.2, H), (W / 2 + 0.15, D / 2 + 0.1, H + 0.12), 'Metal_Gri')
    # back glass panels (some broken)
    rng = random.Random(3)
    n = 3
    for i in range(n):
        x0 = -W / 2 + 0.1 + i * (W - 0.2) / n; x1 = x0 + (W - 0.2) / n - 0.04
        a.box((x0, D / 2 - 0.08, 0.1), (x1, D / 2 - 0.06, 0.14), 'Metal_Gri')
        if broken and i == 1:
            a.poly([(x0, D / 2 - 0.07, 1.6), (x1, D / 2 - 0.07, 2.1), (x1, D / 2 - 0.07, 2.4), (x0, D / 2 - 0.07, 2.4)][::-1], 'Cam')
        else:
            a.box((x0, D / 2 - 0.075, 0.14), (x1, D / 2 - 0.065, H - 0.05), 'Cam')
    # side panel + ad board
    a.box((-W / 2 + 0.02, -D / 2 + 0.1, 0.4), (-W / 2 + 0.1, D / 2 - 0.1, 2.2), 'Metal_Koyu')
    a.box((-W / 2 + 0.1, -0.5, 0.6), (-W / 2 + 0.12, 0.5, 2.0), 'Kagit')
    # bench
    a.box((-1.3, D / 2 - 0.55, 0.42), (1.3, D / 2 - 0.15, 0.47), 'Ahsap')
    for x in (-1.1, 1.1):
        a.box((x - 0.04, D / 2 - 0.4, 0), (x + 0.04, D / 2 - 0.3, 0.42), 'Metal_Koyu')
    # sign pole
    cyl(a, (W / 2 + 0.4, -D / 2, 0), 0.04, 2.8, 'Metal_Gri', seg=8)
    cyl(a, (W / 2 + 0.4, -D / 2 - 0.02, 2.5), 0.25, 0.03, 'Metal_Mavi', seg=14, axis='y')
    p.L0 = a
    col_box(p.COL, (-W / 2, D / 2 - 0.12, 0), (W / 2, D / 2, H))
    col_box(p.COL, (-W / 2, -D / 2, 0), (-W / 2 + 0.12, D / 2, H))
    col_box(p.COL, (W / 2 - 0.1, -D / 2, 0), (W / 2, -D / 2 + 0.1, H))
    col_box(p.COL, (-W / 2 - 0.15, -D / 2 - 0.2, H), (W / 2 + 0.15, D / 2 + 0.1, H + 0.12))
    col_box(p.COL, (-1.3, D / 2 - 0.55, 0), (1.3, D / 2 - 0.15, 0.47))
    p.decim = 1.0
    return p


def traffic_light(name, fallen=False):
    p = P(name, 'sokak')
    a = Acc()
    cyl(a, (0, 0, 0), 0.08, 3.4, 'Metal_Gri', seg=10, r2=0.07)
    cbox(a, (-0.18, -0.14, 3.0), (0.18, 0.14, 3.95), 'Metal_Koyu', 0.03)
    for i, z in enumerate((3.78, 3.48, 3.18)):
        cyl(a, (0, -0.14, z), 0.1, 0.02, 'Isik_Kapali', seg=12, axis='y')
        a.box((-0.13, -0.3, z + 0.1), (0.13, -0.14, z + 0.12), 'Metal_Koyu')
    M = Matrix.Identity(4)
    if fallen:
        b = Acc(); M = T(0, 0, 0.0) @ Rx(math.radians(-84)); b.part(a, M); a = b
        a.box((-0.2, -0.2, 0), (0.2, 0.2, 0.08), 'Beton_Koyu')
        p.notes = 'devrilmiş'
    p.L0 = a
    col_box(p.COL, (-0.08, -0.08, 0), (0.08, 0.08, 3.0), M)
    col_box(p.COL, (-0.18, -0.14, 3.0), (0.18, 0.14, 3.95), M)
    return p


def road_sign(name, kind='dur'):
    p = P(name, 'sokak')
    a = Acc()
    cyl(a, (0, 0, 0), 0.035, 2.6, 'Metal_Gri', seg=8)
    if kind == 'dur':
        n = 8; r = 0.38
        pts = [(r * math.cos(math.pi / 8 + i * 2 * math.pi / n), -0.05, 2.2 + r * math.sin(math.pi / 8 + i * 2 * math.pi / n)) for i in range(n)]
        a.poly(pts[::-1], 'Kirmizi_Isaret'); a.poly([(x, -0.04, z) for x, _, z in pts], 'Metal_Gri')
    else:
        a.box((-0.45, -0.06, 2.0), (0.45, -0.04, 2.6), 'Metal_Mavi')
    p.L0 = a
    col_box(p.COL, (-0.04, -0.04, 0), (0.04, 0.04, 2.6))
    p.decim = 1.0
    return p


def concrete_wall(name, length=4.0, H=2.4, broken=False, seed=5):
    p = P(name, 'duvar')
    rng = random.Random(seed)
    a = Acc()
    t = 0.22
    # pillars
    for x in (-length / 2, length / 2):
        a.box((x - 0.18, -0.18, 0), (x + 0.18, 0.18, H + 0.15), 'Beton_Koyu')
    # panel top edge as column strips with jitter (damaged top)
    n = 16; xs = [-length / 2 + 0.18 + i * (length - 0.36) / n for i in range(n + 1)]
    hole = (-0.4, 1.0, 0.0, 1.9) if broken else None
    for i in range(n):
        x0, x1 = xs[i], xs[i + 1]
        top = H - (rng.random() ** 3) * 0.5
        if hole and x1 > hole[0] and x0 < hole[1]:
            zb = hole[3] - rng.random() * 0.3
            if top > zb:
                a.box((x0, -t / 2, zb), (x1, t / 2, top), 'Beton')
            a.box((x0, -t / 2, 0), (x1, t / 2, 0.1 + rng.random() * 0.25), 'Beton')
            continue
        a.box((x0, -t / 2, 0), (x1, t / 2, top), 'Beton')
    if broken:
        for k in range(8):
            x = rng.uniform(-0.5, 1.1); y = rng.uniform(-1.2, 1.2)
            c = Acc(); s = rng.uniform(0.15, 0.4)
            cbox(c, (-s, -s * 0.7, 0), (s, s * 0.7, s * 0.6), 'Beton', 0.03)
            a.part(c, T(x, y, 0) @ Rz(rng.random() * 6) @ Rx(rng.uniform(-0.3, 0.3)))
        for k in range(5):
            x = rng.uniform(-0.35, 0.95)
            seg_cyl(a, (x, 0, rng.uniform(0.1, 0.3)), (x + rng.uniform(-0.2, 0.2), rng.uniform(-0.3, 0.3), rng.uniform(0.5, 1.2)), 0.008, 0.008, 'Pasli_Metal', 4)
        p.notes = 'yıkık duvar; delikten geçilebilir'
        col_box(p.COL, (-length / 2 - 0.18, -t / 2, 0), (hole[0], t / 2, H))
        col_box(p.COL, (hole[1], -t / 2, 0), (length / 2 + 0.18, t / 2, H))
        col_box(p.COL, (hole[0], -t / 2, hole[3] - 0.3), (hole[1], t / 2, H))
    else:
        col_box(p.COL, (-length / 2 - 0.18, -t / 2, 0), (length / 2 + 0.18, t / 2, H))
    p.L0 = a
    p.decim = 1.0
    return p


# ------------------------------------------------------------------ rubble / debris
def rubble(name, R=3.0, H=1.4, seed=1, chunks=26, brick=0.4):
    p = P(name, 'moloz')
    rng = np.random.default_rng(seed); rr = random.Random(seed)
    n = 22
    xs = np.linspace(-R, R, n)
    X, Y = np.meshgrid(xs, xs)
    ang = np.arctan2(Y, X)
    rad = np.hypot(X, Y) / (R * (0.82 + 0.18 * np.sin(3 * ang + seed) * np.cos(2 * ang)))
    noise = np.zeros_like(X)
    for k, amp in ((2, 0.25), (5, 0.12), (9, 0.06)):
        ph = rng.uniform(0, 6, 4)
        noise += amp * np.sin(k * X / R + ph[0]) * np.cos(k * Y / R + ph[1])
    Z = H * np.clip(1 - rad ** 2, 0, None) ** 1.1 * (1 + noise)
    Z = np.where(rad >= 1, -0.05, np.maximum(Z, 0.0))
    hf = Acc(); col = Acc()
    for j in range(n - 1):
        for i in range(n - 1):
            q = [(X[j, i], Y[j, i], Z[j, i]), (X[j, i + 1], Y[j, i + 1], Z[j, i + 1]), (X[j + 1, i + 1], Y[j + 1, i + 1], Z[j + 1, i + 1]), (X[j + 1, i], Y[j + 1, i], Z[j + 1, i])]
            if max(v[2] for v in q) <= -0.04:
                continue
            hf.poly([q[0], q[1], q[2]], 'Moloz'); hf.poly([q[0], q[2], q[3]], 'Moloz')
    # coarse collider heightfield
    m = 9; xc = np.linspace(-R, R, m)
    from scipy.interpolate import RegularGridInterpolator
    f = RegularGridInterpolator((xs, xs), Z.T)
    for j in range(m - 1):
        for i in range(m - 1):
            pts = [(xc[i], xc[j]), (xc[i + 1], xc[j]), (xc[i + 1], xc[j + 1]), (xc[i], xc[j + 1])]
            q = [(x, y, float(f((x, y))) - 0.03) for x, y in pts]
            if max(v[2] for v in q) <= 0:
                continue
            col.poly([q[0], q[1], q[2]], 'COL'); col.poly([q[0], q[2], q[3]], 'COL')
    a = hf
    fz = RegularGridInterpolator((xs, xs), Z.T)
    for k in range(chunks):
        r = R * 0.85 * math.sqrt(rr.random()); t = rr.random() * 6.283
        x, y = r * math.cos(t), r * math.sin(t)
        z = max(0.0, float(fz((x, y)))) - 0.08
        s = rr.uniform(0.18, 0.6)
        mat = 'Tugla' if rr.random() < brick else rr.choice(['Beton', 'Beton_Koyu', 'Siva_Gri', 'Siva_Bej'])
        c = Acc()
        if rr.random() < 0.3:  # slab piece
            cbox(c, (-s * 1.6, -s, 0), (s * 1.6, s, 0.14), mat, 0.02)
            for q in range(3):
                seg_cyl(c, (-s * 1.6 + q * s, 0, 0.07), (-s * 1.6 - 0.3 + q * s + rr.uniform(-.1, .1), rr.uniform(-.2, .2), 0.07 + rr.uniform(0, 0.3)), 0.007, 0.007, 'Pasli_Metal', 4)
        else:
            cbox(c, (-s, -s * 0.7, 0), (s, s * 0.7, s * 0.55), mat, 0.03)
        a.part(c, T(x, y, z) @ Rz(rr.random() * 6.28) @ Rx(rr.uniform(-0.5, 0.5)) @ Ry(rr.uniform(-0.4, 0.4)))
    p.L0 = a; p.COL = col; p.colkind = 'mesh'
    p.decim = 0.35
    p.notes = 'üstüne çıkılabilir moloz yığını (COL kaba yükseklik ağı)'
    return p


def slab_debris(name, seed=3):
    p = P(name, 'moloz')
    rr = random.Random(seed)
    a = Acc()
    L, W, Th = 4.2, 2.6, 0.22
    s = Acc()
    cbox(s, (-L / 2, -W / 2, 0), (L / 2, W / 2, Th), 'Beton', 0.03)
    for i in range(7):
        y = -W / 2 + 0.2 + i * (W - 0.4) / 6
        seg_cyl(s, (L / 2 - 0.05, y, Th / 2), (L / 2 + 0.35 + rr.uniform(0, .3), y + rr.uniform(-.15, .15), Th / 2 + rr.uniform(-0.25, 0.2)), 0.008, 0.008, 'Pasli_Metal', 4)
    M = T(0, 0, 0.05) @ Ry(math.radians(-17)) @ T(L / 2 - 0.2, 0, 0)
    M = T(-1.6, 0, 0) @ Ry(math.radians(-17))
    a.part(s, M)
    for k in range(10):
        c = Acc(); sz = rr.uniform(0.12, 0.35)
        cbox(c, (-sz, -sz * .7, 0), (sz, sz * .7, sz * .6), rr.choice(['Beton', 'Beton_Koyu']), 0.02)
        a.part(c, T(rr.uniform(-1.8, 2.4), rr.uniform(-1.6, 1.6), -0.04) @ Rz(rr.random() * 6) @ Rx(rr.uniform(-.4, .4)))
    p.L0 = a
    col_box(p.COL, (0, -W / 2, 0), (L, W / 2, Th), T(-1.6, 0, 0) @ Ry(math.radians(-17)))
    p.notes = 'eğik beton döşeme parçası (rampa gibi üstüne çıkılır)'
    p.decim = 0.6
    return p


# ------------------------------------------------------------------ vegetation
QUADS = [(0, 0), (1, 0), (0, 1), (1, 1)]


def leaf_card(acc, c, s, rot, tilt, q, rng):
    cx, cy, cz = c
    qx, qy = q
    u0, v0 = qx * 0.5, qy * 0.5
    uvs = [(u0, v0), (u0 + 0.5, v0), (u0 + 0.5, v0 + 0.5), (u0, v0 + 0.5)]
    for k in range(2):
        a = rot + k * math.pi / 2
        dx, dy = math.cos(a) * s / 2, math.sin(a) * s / 2
        tz = tilt * s / 2
        pts = [(cx - dx, cy - dy, cz - s / 2 + tz), (cx + dx, cy + dy, cz - s / 2 - tz), (cx + dx, cy + dy, cz + s / 2 - tz), (cx - dx, cy - dy, cz + s / 2 + tz)]
        acc.poly(pts, 'Yaprak', uvs)
    # horizontal card for top view fill
    if rng.random() < 0.5:
        a = rot + 0.4
        dx, dy = math.cos(a) * s / 2, math.sin(a) * s / 2
        ex, ey = -dy, dx
        pts = [(cx - dx - ex, cy - dy - ey, cz + 0.1), (cx + dx - ex, cy + dy - ey, cz + 0.1), (cx + dx + ex, cy + dy + ey, cz + 0.1), (cx - dx + ex, cy - dy + ey, cz + 0.1)]
        acc.poly(pts, 'Yaprak', uvs)


def grow(acc, p, d, L, r, depth, rng, ends, seg):
    p1 = p + d * L
    seg_cyl(acc, p, p1, r, r * 0.72, 'Kabuk', seg=seg)
    if depth <= 1:
        ends.append((p1, d))
    if depth == 0:
        return
    nkids = 2 if depth > 2 else rng.choice((2, 3))
    for k in range(nkids):
        az = rng.uniform(0, 2 * math.pi)
        spread = rng.uniform(0.6, 1.0)
        perp = d.orthogonal().normalized()
        q = Matrix.Rotation(az, 3, d) @ Matrix.Rotation(spread, 3, perp)
        nd = (q @ d)
        nd.z += 0.12; nd.normalize()
        grow(acc, p1, nd, L * rng.uniform(0.62, 0.78), r * 0.68, depth - 1, rng, ends, max(4, seg - 1))
    if depth >= 2 and rng.random() < 0.7:
        grow(acc, p1, (d + Vector((0, 0, 0.3))).normalized(), L * 0.75, r * 0.72, depth - 1, rng, ends, max(4, seg - 1))


def tree(name, seed=1, height=9.0, dead=False, depth=4):
    p = P(name, 'bitki')
    rng = random.Random(seed)
    out = {}
    for lod, dp, sg, card_mul in (('L0', depth, 8, 1.0), ('L1', max(2, depth - 2), 5, 2.0)):
        rng.seed(seed)
        a = Acc(); ends = []
        trunk_h = height * 0.24
        seg_cyl(a, (0, 0, -0.2), (0.05, 0.03, trunk_h), 0.24 * height / 9, 0.19 * height / 9, 'Kabuk', seg=sg)
        # root flare
        if lod == 'L0':
            for k in range(4):
                t = k * math.pi / 2 + 0.4
                seg_cyl(a, (0, 0, 0.5), (0.55 * math.cos(t), 0.55 * math.sin(t), -0.05), 0.09, 0.03, 'Kabuk', seg=5)
        for k in range(3):  # low lateral scaffold limbs widen the crown
            az = k * 2.1 + seed
            dd = Vector((math.cos(az), math.sin(az), 0.9)).normalized()
            grow(a, Vector((0.03, 0.02, trunk_h * (0.75 + 0.1 * k))), dd, height * 0.2, 0.1 * height / 9, max(1, dp - 2), rng, ends, max(4, sg - 2))
        grow(a, Vector((0.05, 0.03, trunk_h)), Vector((0.05, 0.02, 1)).normalized(), height * 0.26, 0.17 * height / 9, dp, rng, ends, sg)
        if not dead:
            rng2 = random.Random(seed * 7 + 1)
            for e, d in ends:
                s = rng2.uniform(2.0, 2.8) * (height / 9) * (card_mul ** 0.5)
                leaf_card(a, (e.x, e.y, e.z + 0.15), s, rng2.uniform(0, 3.14), rng2.uniform(-0.3, 0.3), rng2.choice(QUADS), rng2)
        out[lod] = a
    p.L0 = out['L0']; p.L1 = out['L1']
    # LOD2: 3 crossed big cards (or trunk only) - impostor-like
    a = Acc()
    seg_cyl(a, (0, 0, -0.2), (0.05, 0.03, height * 0.45), 0.22 * height / 9, 0.12 * height / 9, 'Kabuk', seg=4)
    if not dead:
        for k in range(3):
            leaf_card(a, (0, 0, height * 0.66), height * 0.75, k * 1.05, 0, QUADS[k], random.Random(0))
    p.L2 = a
    rt = 0.24 * height / 9
    col_box(p.COL, (-rt, -rt, 0), (rt, rt, height * 0.35))
    p.colkind = 'capsule'
    p.notes = ('kuru ağaç' if dead else 'yapraklı ağaç; Yaprak malzemesi çift yüzlü cutout + rüzgâr shader') + f'; boy {height:.0f} m'
    return p


def bush(name, seed=2, R=1.2, H=1.3):
    p = P(name, 'bitki')
    rng = random.Random(seed)
    a = Acc()
    for k in range(9):
        t = rng.random() * 6.28; r = R * 0.6 * math.sqrt(rng.random())
        leaf_card(a, (r * math.cos(t), r * math.sin(t), H * rng.uniform(0.35, 0.6)), rng.uniform(0.9, 1.3) * R, rng.uniform(0, 3), rng.uniform(-0.2, 0.2), rng.choice(QUADS), rng)
    p.L0 = a
    b = Acc()
    for k in range(2):
        leaf_card(b, (0, 0, H * 0.5), R * 1.8, k * 0.8, 0, QUADS[k], random.Random(1))
    p.L1 = b
    p.colkind = 'none'
    p.notes = 'çalı; collider yok (içinden geçilir, görüşü kapatır)'
    return p


# ------------------------------------------------------------------ registry
PROPS = [
    ('Sokak_Lambasi', street_lamp, (), {}),
    ('Sokak_Lambasi_Bozuk', street_lamp, (), dict(broken=True)),
    ('Sokak_Lambasi_Egik', street_lamp, (), dict(bent=math.radians(28))),
    ('Elektrik_Diregi', utility_pole, (), {}),
    ('Elektrik_Diregi_Trafolu', utility_pole, (), dict(transformer=True)),
    ('Elektrik_Diregi_Yatik', utility_pole, (), dict(tilt=math.radians(18))),
    ('Beton_Bariyer', jersey, (), {}),
    ('Beton_Bariyer_Kirmizi', jersey, (), dict(color='Kirmizi_Beyaz')),
    ('Beton_Bariyer_Kirik', jersey, (), dict(damaged=True)),
    ('Kum_Torbasi_Duz', sandbag_wall, (), {}),
    ('Kum_Torbasi_Alcak', sandbag_wall, (), dict(length=2.2, rows=3)),
    ('Kum_Torbasi_Mevzi', sandbag_nest, (), {}),
    ('Tanksavar_Kirpi', hedgehog, (), {}),
    ('Dikenli_Tel', concertina, (), {}),
    ('Konteyner_Mavi', container, (), dict(mat='Oluklu_Mavi')),
    ('Konteyner_Kirmizi', container, (), dict(mat='Oluklu_Kirmizi')),
    ('Konteyner_Yesil_Acik', container, (), dict(mat='Oluklu_Yesil', doors_open=True)),
    ('Konteyner_Turuncu', container, (), dict(mat='Oluklu_Turuncu')),
    ('Konteyner_Yanik', container, (), dict(burnt=True)),
    ('Varil_Mavi', barrel, (), dict(mat='Metal_Mavi')),
    ('Varil_Kirmizi', barrel, (), dict(mat='Metal_Kirmizi')),
    ('Varil_Yanan', barrel, (), dict(mat='Yanik_Metal', fire=True)),
    ('Ahsap_Kasalar', crates, (), {}),
    ('Paletler', pallets, (), {}),
    ('Cop_Konteyneri', dumpster, (), {}),
    ('Otobus_Duragi', bus_stop, (), {}),
    ('Trafik_Lambasi', traffic_light, (), {}),
    ('Trafik_Lambasi_Devrik', traffic_light, (), dict(fallen=True)),
    ('Tabela_Dur', road_sign, (), dict(kind='dur')),
    ('Tabela_Mavi', road_sign, (), dict(kind='mavi')),
    ('Beton_Duvar', concrete_wall, (), {}),
    ('Beton_Duvar_Yikik', concrete_wall, (), dict(broken=True)),
    ('Moloz_Yigini_Kucuk', rubble, (), dict(R=2.2, H=0.9, seed=4, chunks=16)),
    ('Moloz_Yigini_Buyuk', rubble, (), dict(R=4.5, H=2.2, seed=9, chunks=40)),
    ('Moloz_Tugla', rubble, (), dict(R=3.0, H=1.2, seed=12, chunks=30, brick=0.85)),
    ('Beton_Doseme_Parca', slab_debris, (), {}),
    ('Agac_1', tree, (), dict(seed=3, height=9.0)),
    ('Agac_2', tree, (), dict(seed=8, height=7.5)),
    ('Agac_3', tree, (), dict(seed=21, height=11.0, depth=5)),
    ('Agac_Kuru', tree, (), dict(seed=5, height=8.0, dead=True, depth=5)),
    ('Cali_1', bush, (), dict(seed=2)),
    ('Cali_2', bush, (), dict(seed=6, R=0.9, H=1.0)),
]


def decimated(ob, ratio, name):
    me = ob.data.copy()
    o2 = bpy.data.objects.new(name, me)
    ob.users_collection[0].objects.link(o2)
    md = o2.modifiers.new('d', 'DECIMATE'); md.ratio = ratio
    bpy.context.view_layer.objects.active = o2
    for o in bpy.context.view_layer.objects:
        o.select_set(o is o2)
    bpy.ops.object.modifier_apply(modifier='d')
    return o2


def build(name, fn, a, kw, preview=True, export=True):
    RUN.reset()
    p = fn(name, *a, **kw)
    coll = bpy.data.collections.new(name); bpy.context.scene.collection.children.link(coll)
    o0 = RUN.make_obj(f'{name}_LOD0', p.L0, (0, 0, 0), coll)
    objs = {'LOD0': o0}
    if p.L1 is not None:
        objs['LOD1'] = RUN.make_obj(f'{name}_LOD1', p.L1, (0, 0, 0), coll)
    elif p.decim < 0.99 and p.L0.tris() > 400:
        objs['LOD1'] = decimated(o0, p.decim, f'{name}_LOD1')
    if p.L2 is not None:
        objs['LOD2'] = RUN.make_obj(f'{name}_LOD2', p.L2, (0, 0, 0), coll)
    if p.COL.f:
        objs['COL'] = RUN.make_obj(f'{name}_COL', p.COL, (0, 0, 0), coll)
    vs = np.array(p.L0.v)
    mn = vs.min(0); mx = vs.max(0)
    tris = {k: sum(len(pl.vertices) - 2 for pl in o.data.polygons) for k, o in objs.items()}
    info = dict(name=name, cat=p.cat, dims=[round(float(v), 2) for v in (mx - mn)],
                bounds_unity=[RUN.to_unity(tuple(mn), (0, 0, 0)), RUN.to_unity(tuple(mx), (0, 0, 0))],
                tris=tris, col=p.colkind if p.COL.f else 'none',
                lights=[dict(l, pos=RUN.to_unity(l['pos'], (0, 0, 0))) for l in p.lights],
                notes=p.notes)
    for k, v in p.extra.items():
        if k == 'loot':
            info['loot'] = [RUN.to_unity(q, (0, 0, 0)) for q in v]
        elif k == 'vfx':
            info['vfx'] = dict(v, pos=RUN.to_unity(v['pos'], (0, 0, 0)))
    if preview:
        os.makedirs(PREV, exist_ok=True)
        sc = RUN.setup_render((480, 360))
        sc.display.shading.color_type = 'TEXTURE'
        for k, o in objs.items():
            o.hide_render = (k != 'LOD0')
        R = float(max(mx[0] - mn[0], mx[1] - mn[1], mx[2] - mn[2], 1.0))
        c = (mn + mx) / 2
        RUN.render(f'{PREV}/{name}.png', (c[0] - R * 1.2, c[1] - R * 1.6, c[2] + R * 0.8), tuple(c), 35)
    if export:
        os.makedirs(OUT, exist_ok=True)
        for ob in bpy.context.scene.objects:
            ob.select_set(ob.name in coll.objects)
        bpy.ops.export_scene.fbx(filepath=f'{OUT}/{name}.fbx', use_selection=True, object_types={'MESH'},
                                 apply_unit_scale=True, apply_scale_options='FBX_SCALE_NONE', axis_forward='-Z', axis_up='Y',
                                 path_mode='STRIP', mesh_smooth_type='FACE', use_mesh_modifiers=False, bake_anim=False,
                                 bake_space_transform=True, add_leaf_bones=False)
    return info


def get_mat_patch():
    """make cutout materials show alpha in workbench/texture previews"""
    orig = RUN.get_mat

    def gm(name):
        m = orig(name)
        d = C.MATDEF[name]
        if d.get('kind') == 'cutout' and m.use_nodes:
            nt = m.node_tree
            tn = next((n for n in nt.nodes if n.type == 'TEX_IMAGE'), None)
            if tn and not nt.nodes['Principled BSDF'].inputs['Alpha'].is_linked:
                nt.links.new(tn.outputs['Alpha'], nt.nodes['Principled BSDF'].inputs['Alpha'])
                try:
                    m.surface_render_method = 'DITHERED'
                except Exception:
                    pass
                try:
                    m.blend_method = 'CLIP'
                except Exception:
                    pass
        return m
    RUN.get_mat = gm


if __name__ == '__main__':
    get_mat_patch()
    args = sys.argv[sys.argv.index('--') + 1:] if '--' in sys.argv else sys.argv[1:]
    only = args[0].split(',') if args and args[0] != 'all' else None
    flags = set(args[1:])
    meta_path = os.path.join(OUT, '_proplar.json')
    meta = json.load(open(meta_path)) if os.path.exists(meta_path) else {}
    for name, fn, a, kw in PROPS:
        if only and name not in only:
            continue
        t0 = time.time()
        info = build(name, fn, a, kw, preview='noprev' not in flags, export='noexport' not in flags)
        meta[name] = info
        print(f"[{name}] dims={info['dims']} tris={info['tris']} col={info['col']} {time.time() - t0:.1f}s", flush=True)
        if 'noexport' not in flags:
            json.dump(meta, open(meta_path, 'w'), indent=1, ensure_ascii=False)
    if 'noexport' not in flags:
        # material table shared by buildings and props (Unity SCMapBuilder reads this)
        mt = {}
        for k, d in C.MATDEF.items():
            e = dict(kind=d.get('kind', 'opaque'))
            if d.get('tex'):
                e.update(tex=d['tex'], tint=[round(v, 3) for v in d['tint']], tile_m=d['tile'])
            if d.get('color'):
                e['color'] = list(d['color'])
            for q in ('smooth', 'metallic'):
                if q in d:
                    e[q] = d[q]
            mt[k] = e
        json.dump(mt, open('/home/user/SonCephe/Assets/SonCephe/Art/Map/_malzemeler.json', 'w'), indent=1, ensure_ascii=False)
        print('malzemeler:', len(mt))

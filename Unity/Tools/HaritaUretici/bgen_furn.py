# SON CEPHE - furniture kit. Local frame: x across (centred), y from wall (0) into room (d), z up from floor.
import math, random
from bgen_core import Acc, cbox, cyl, MATDEF


class Item:
    def __init__(self, name, w, d, h, acc, col=True, loot_h=None, tall=False, wall=False, center=False, col_h=None):
        self.name = name; self.w = w; self.d = d; self.h = h; self.acc = acc
        self.col = col            # add collider box
        self.col_h = col_h or h
        self.loot_h = loot_h      # loot surface height (None = floor in front)
        self.tall = tall          # blocks windows
        self.wall = wall          # wall mounted (may float)
        self.center = center      # placed in room centre


def legs(a, w, d, h, r, mat, inset=0.04):
    for sx in (-1, 1):
        for sy in (0, 1):
            x = sx * (w / 2 - inset - r); y = inset + r if sy == 0 else d - inset - r
            a.box((x - r, y - r, 0), (x + r, y + r, h), mat)


def sofa(rng, seats=3):
    w = 0.7 * seats + 0.3; d = 0.9; a = Acc()
    m = rng.choice(['Kumas_Kirmizi', 'Kumas_Mavi', 'Kumas_Bej', 'Kumas_Gri', 'Kumas_Yesil'])
    cbox(a, (-w / 2, 0.0, 0.1), (w / 2, d, 0.42), m, 0.04)
    cbox(a, (-w / 2, 0.0, 0.42), (w / 2, 0.22, 0.85), m, 0.05)
    for s in (-1, 1):
        cbox(a, (s * w / 2 - (0.16 if s > 0 else 0), 0.0, 0.42), (s * w / 2 + (0.16 if s < 0 else 0), d, 0.64), m, 0.04)
    cw = (w - 0.32) / seats
    for i in range(seats):
        x0 = -w / 2 + 0.16 + i * cw
        cbox(a, (x0 + 0.01, 0.22, 0.42), (x0 + cw - 0.01, d - 0.02, 0.55), m, 0.04)
    legs(a, w, d, 0.1, 0.025, 'Ahsap_Koyu')
    return Item('kanepe', w, d, 0.85, a, loot_h=0.55)


def armchair(rng):
    return Item('koltuk', 0.95, 0.9, 0.85, sofa(rng, 1).acc, loot_h=0.55)


def coffee_table(rng):
    a = Acc(); w, d = 1.0, 0.55
    cbox(a, (-w / 2, 0, 0.38), (w / 2, d, 0.42), 'Ahsap', 0.01)
    legs(a, w, d, 0.38, 0.02, 'Ahsap')
    cbox(a, (-w / 2 + 0.05, 0.05, 0.12), (w / 2 - 0.05, d - 0.05, 0.14), 'Ahsap', 0.005)
    return Item('sehpa', w, d, 0.42, a, loot_h=0.42, center=True)


def rug(rng):
    a = Acc(); w, d = 2.0, 1.4
    m = rng.choice(['Kumas_Kirmizi', 'Kumas_Bej', 'Kumas_Mavi'])
    a.box((-w / 2, 0, 0.0), (w / 2, d, 0.008), m)
    return Item('hali', w, d, 0.01, a, col=False, center=True)


def tv_unit(rng):
    a = Acc(); w, d = 1.6, 0.45
    cbox(a, (-w / 2, 0, 0.05), (w / 2, d, 0.5), 'Ahsap_Koyu', 0.01)
    a.box((-w / 2 + 0.02, d, 0.1), (-0.01, d + 0.005, 0.45), 'Ahsap')
    a.box((0.01, d, 0.1), (w / 2 - 0.02, d + 0.005, 0.45), 'Ahsap')
    if rng.random() < 0.7:  # tv (some fallen/missing)
        cbox(a, (-0.55, 0.15, 0.55), (0.55, 0.21, 1.18), 'Siyah_Plastik', 0.01)
        a.box((-0.08, 0.12, 0.5), (0.08, 0.28, 0.55), 'Siyah_Plastik')
    return Item('tv_unite', w, d, 1.18, a, loot_h=0.5, tall=True, col_h=0.5)


def bookshelf(rng):
    a = Acc(); w, d, h = 1.0, 0.35, 1.9
    m = rng.choice(['Ahsap', 'Ahsap_Koyu'])
    a.box((-w / 2, 0, 0), (-w / 2 + 0.02, d, h), m); a.box((w / 2 - 0.02, 0, 0), (w / 2, d, h), m)
    a.box((-w / 2, 0, 0), (w / 2, 0.01, h), m)
    for i in range(6):
        z = i * (h - 0.02) / 5
        a.box((-w / 2, 0, z), (w / 2, d, z + 0.02), m)
        if 0 < i < 5:
            x = -w / 2 + 0.04
            while x < w / 2 - 0.08:
                bw = 0.03 + rng.random() * 0.04; bh = 0.2 + rng.random() * 0.1
                if rng.random() < 0.75:
                    a.box((x, 0.04, z + 0.02), (x + bw, d - 0.04, z + 0.02 + bh), rng.choice(['Kumas_Kirmizi', 'Kumas_Mavi', 'Kumas_Bej', 'Kagit']))
                x += bw + 0.005
    return Item('kitaplik', w, d, h, a, tall=True)


def dining(rng, chairs=4):
    a = Acc(); w, d = 1.4, 0.85
    cbox(a, (-w / 2, 0, 0.72), (w / 2, d, 0.76), 'Ahsap', 0.01)
    legs(a, w, d, 0.72, 0.025, 'Ahsap')
    for i in range(chairs):
        side = i % 2; x = (-0.35 if i < 2 else 0.35)
        ch = chair(rng)
        rot = 0 if side == 0 else math.pi
        y = -0.35 if side == 0 else d + 0.35
        if rng.random() < 0.2:
            continue
        tip = rng.random() < 0.2
        place(a, ch.acc, (x, y, 0), rot + (0 if side == 0 else 0), tipped=tip)
    return Item('yemek_masasi', w, d + 0.9, 0.76, a, loot_h=0.76, center=True, col_h=0.76)


def chair(rng, mat=None):
    a = Acc(); m = mat or rng.choice(['Ahsap', 'Ahsap_Koyu'])
    w, d = 0.44, 0.44
    cbox(a, (-w / 2, -d / 2, 0.44), (w / 2, d / 2, 0.48), m, 0.008)
    for sx in (-1, 1):
        for sy in (-1, 1):
            a.box((sx * (w / 2 - 0.04) - 0.018, sy * (d / 2 - 0.04) - 0.018, 0), (sx * (w / 2 - 0.04) + 0.018, sy * (d / 2 - 0.04) + 0.018, 0.44), m)
    a.box((-w / 2, -d / 2, 0.48), (w / 2, -d / 2 + 0.03, 0.9), m)
    return Item('sandalye', w, d, 0.9, a, col=False)


def place(dst, src, pos, rot, tipped=False):
    from mathutils import Matrix, Vector
    M = Matrix.Translation(Vector(pos)) @ Matrix.Rotation(rot, 4, 'Z')
    if tipped:
        M = M @ Matrix.Translation((0, 0, 0.22)) @ Matrix.Rotation(math.radians(90), 4, 'X') @ Matrix.Translation((0, 0, 0.22))
    dst.part(src, M)


def bed(rng, double=True):
    a = Acc(); w = 1.6 if double else 0.95; d = 2.05
    fm = rng.choice(['Ahsap', 'Ahsap_Koyu'])
    cbox(a, (-w / 2, 0.06, 0.12), (w / 2, d, 0.32), fm, 0.01)
    cbox(a, (-w / 2 - 0.03, 0.0, 0.0), (w / 2 + 0.03, 0.06, 1.0), fm, 0.012)
    legs(a, w, d, 0.12, 0.03, fm)
    cbox(a, (-w / 2 + 0.03, 0.07, 0.32), (w / 2 - 0.03, d - 0.02, 0.5), 'Kumas_Beyaz', 0.05)
    bm = rng.choice(['Kumas_Mavi', 'Kumas_Kirmizi', 'Kumas_Bej', 'Kumas_Yesil'])
    cbox(a, (-w / 2 + 0.01, 0.6, 0.48), (w / 2 - 0.01, d, 0.55), bm, 0.03)
    for i in range(2 if double else 1):
        x = (-0.38 + 0.76 * i) if double else 0
        cbox(a, (x - 0.33, 0.1, 0.5), (x + 0.33, 0.48, 0.62), 'Kumas_Beyaz', 0.05)
    return Item('yatak', w + 0.06, d, 1.0, a, loot_h=0.55, col_h=0.55)


def wardrobe(rng):
    a = Acc(); w, d, h = 1.6, 0.6, 2.1
    m = rng.choice(['Ahsap', 'Ahsap_Koyu', 'Metal_Beyaz'])
    cbox(a, (-w / 2, 0, 0), (w / 2, d, h), m, 0.01)
    for i in range(1, 3):
        x = -w / 2 + i * w / 3
        a.box((x - 0.004, d, 0.05), (x + 0.004, d + 0.004, h - 0.05), 'Siyah_Plastik')
    for i in range(3):
        x = -w / 2 + (i + 0.5) * w / 3 + 0.18
        a.box((x - 0.01, d, 1.0), (x + 0.01, d + 0.03, 1.2), 'Krom')
    if rng.random() < 0.4:  # open door
        place(a, door_panel(w / 3 - 0.01, h - 0.1, m), (w / 2, d, 0.05), math.radians(-100))
    return Item('gardirop', w, d, h, a, tall=True)


def door_panel(w, h, m):
    a = Acc(); a.box((-w, 0, 0), (0, 0.02, h), m); return a


def nightstand(rng):
    a = Acc(); w, d, h = 0.45, 0.4, 0.5
    cbox(a, (-w / 2, 0, 0), (w / 2, d, h), rng.choice(['Ahsap', 'Ahsap_Koyu']), 0.01)
    a.box((-0.15, d, 0.3), (0.15, d + 0.004, 0.32), 'Krom')
    if rng.random() < 0.6:
        cyl(a, (0, 0.2, h), 0.06, 0.25, 'Kumas_Beyaz', 8)
    return Item('komodin', w, d, h, a, loot_h=h)


def desk(rng, w=1.1):
    a = Acc(); d, h = 0.6, 0.75
    m = rng.choice(['Ahsap', 'Ahsap_Koyu', 'Metal_Gri'])
    cbox(a, (-w / 2, 0, h - 0.04), (w / 2, d, h), m, 0.008)
    a.box((-w / 2, 0.02, 0), (-w / 2 + 0.03, d - 0.02, h - 0.04), m)
    a.box((w / 2 - 0.03, 0.02, 0), (w / 2, d - 0.02, h - 0.04), m)
    a.box((-w / 2 + 0.03, 0.02, 0.35), (w / 2 - 0.03, 0.04, h - 0.04), m)
    if rng.random() < 0.7:
        ch = chair(rng)
        place(a, ch.acc, (rng.uniform(-0.2, 0.2), d + 0.15, 0), math.pi + rng.uniform(-0.4, 0.4), tipped=rng.random() < 0.15)
    for i in range(rng.randint(0, 3)):
        a.box((-0.3 + i * 0.2, 0.1, h), (-0.1 + i * 0.2, 0.4, h + 0.004), 'Kagit')
    return Item('masa', w, d + 0.45, h, a, loot_h=h, col_h=h)


def counter_run(rng, length):
    a = Acc(); d, h = 0.6, 0.9
    n = max(1, int(length / 0.6)); L = n * 0.6
    m = rng.choice(['Ahsap', 'Metal_Beyaz', 'Ahsap_Koyu'])
    cbox(a, (-L / 2, 0, 0.1), (L / 2, d - 0.03, h - 0.04), m, 0.005)
    a.box((-L / 2, 0.05, 0), (L / 2, d - 0.08, 0.1), 'Siyah_Plastik')
    a.box((-L / 2, 0, h - 0.04), (L / 2, d, h), 'Beton')
    sink = rng.randrange(n); stove = (sink + 2) % n if n > 2 else None
    for i in range(n):
        x0 = -L / 2 + i * 0.6
        a.box((x0 + 0.01, d - 0.03, 0.12), (x0 + 0.59, d - 0.025, h - 0.06), m)
        a.box((x0 + 0.25, d - 0.025, h - 0.15), (x0 + 0.35, d - 0.005, h - 0.13), 'Krom')
        if i == sink:
            a.box((x0 + 0.08, 0.1, h - 0.005), (x0 + 0.52, 0.5, h + 0.002), 'Krom')
            cyl(a, (x0 + 0.3, 0.06, h), 0.012, 0.25, 'Krom', 6)
        if i == stove:
            a.box((x0 + 0.03, 0.05, h), (x0 + 0.57, 0.55, h + 0.01), 'Siyah_Plastik')
            for (px, py) in ((0.15, 0.15), (0.42, 0.15), (0.15, 0.42), (0.42, 0.42)):
                cyl(a, (x0 + px, py, h + 0.01), 0.07, 0.01, 'Metal_Gri', 8)
    return Item('tezgah', L, d, h, a, loot_h=h)


def upper_cabinets(rng, length):
    a = Acc(); d = 0.35; n = max(1, int(length / 0.6)); L = n * 0.6
    m = rng.choice(['Ahsap', 'Metal_Beyaz'])
    cbox(a, (-L / 2, 0, 1.5), (L / 2, d, 2.2), m, 0.005)
    for i in range(1, n):
        x = -L / 2 + i * 0.6
        a.box((x - 0.003, d, 1.52), (x + 0.003, d + 0.003, 2.18), 'Siyah_Plastik')
    return Item('ust_dolap', L, d, 2.2, a, col=False, wall=True)


def fridge(rng):
    a = Acc(); w, d, h = 0.65, 0.65, 1.8
    cbox(a, (-w / 2, 0, 0), (w / 2, d, h), rng.choice(['Metal_Beyaz', 'Metal_Gri']), 0.02)
    a.box((-w / 2 + 0.01, d, 1.2), (w / 2 - 0.01, d + 0.003, 1.21), 'Siyah_Plastik')
    a.box((w / 2 - 0.08, d, 0.9), (w / 2 - 0.06, d + 0.04, 1.15), 'Krom')
    return Item('buzdolabi', w, d, h, a, tall=True, loot_h=None)


def bathtub(rng):
    a = Acc(); w, d, h = 1.6, 0.75, 0.55
    cbox(a, (-w / 2, 0, 0), (w / 2, d, 0.12), 'Beyaz_Seramik', 0.02)
    for (x0, y0, x1, y1) in ((-w / 2, 0, w / 2, 0.07), (-w / 2, d - 0.07, w / 2, d), (-w / 2, 0, -w / 2 + 0.07, d), (w / 2 - 0.07, 0, w / 2, d)):
        cbox(a, (x0, y0, 0.12), (x1, y1, h), 'Beyaz_Seramik', 0.02)
    cyl(a, (w / 2 - 0.15, 0.03, h), 0.015, 0.2, 'Krom', 6)
    return Item('kuvet', w, d, h, a)


def toilet(rng):
    a = Acc()
    cyl(a, (0, 0.45, 0), 0.17, 0.4, 'Beyaz_Seramik', 10)
    cbox(a, (-0.19, 0.25, 0.4), (0.19, 0.65, 0.43), 'Beyaz_Seramik', 0.01)
    cbox(a, (-0.2, 0.0, 0.4), (0.2, 0.2, 0.78), 'Beyaz_Seramik', 0.02)
    return Item('klozet', 0.42, 0.66, 0.78, a)


def washbasin(rng):
    a = Acc()
    cyl(a, (0, 0.2, 0), 0.07, 0.65, 'Beyaz_Seramik', 8)
    cbox(a, (-0.28, 0.0, 0.65), (0.28, 0.45, 0.85), 'Beyaz_Seramik', 0.03)
    a.box((-0.2, 0.1, 0.85), (0.2, 0.38, 0.852), 'Krom')
    a.box((-0.25, 0.0, 1.1), (0.25, 0.02, 1.6), 'Krom')  # mirror
    return Item('lavabo', 0.56, 0.45, 0.85, a, tall=True, col_h=0.85)


def shelf_unit(rng, w=1.2, d=0.45, h=1.9, mat='Metal_Gri', fill=0.7):
    a = Acc()
    for sx in (-1, 1):
        for sy in (0, 1):
            x = sx * (w / 2 - 0.02); y = 0.02 if sy == 0 else d - 0.02
            a.box((x - 0.02, y - 0.02, 0), (x + 0.02, y + 0.02, h), mat)
    levels = max(3, int(h / 0.45))
    for i in range(levels):
        z = 0.1 + i * (h - 0.15) / (levels - 1)
        a.box((-w / 2, 0, z - 0.02), (w / 2, d, z), mat)
        if i < levels - 1:
            x = -w / 2 + 0.05
            while x < w / 2 - 0.2:
                bw = 0.15 + rng.random() * 0.25
                if rng.random() < fill:
                    bh = min(0.12 + rng.random() * 0.25, (h - 0.15) / (levels - 1) - 0.05)
                    a.box((x, 0.05, z), (x + bw, d - 0.05, z + bh), rng.choice(['Cuval', 'Kagit', 'Kumas_Bej', 'Ahsap']))
                x += bw + 0.03
    return Item('raf', w, d, h, a, tall=True, loot_h=0.1 + (h - 0.15) / (levels - 1))


def crate(rng, s=None):
    a = Acc(); s = s or rng.uniform(0.5, 0.9)
    cbox(a, (-s / 2, 0, 0), (s / 2, s, s), 'Ahsap', 0.02)
    for z in (0.05, s - 0.1):
        a.box((-s / 2 - 0.005, -0.005, z), (s / 2 + 0.005, s + 0.005, z + 0.05), 'Ahsap_Koyu')
    return Item('kasa', s, s, s, a, loot_h=s)


def cardboard(rng):
    a = Acc(); s = rng.uniform(0.3, 0.55)
    cbox(a, (-s / 2, 0, 0), (s / 2, s * 0.8, s * 0.7), 'Cuval', 0.01)
    return Item('koli', s, s * 0.8, s * 0.7, a, col=False, loot_h=s * 0.7)


def barrel(rng):
    a = Acc(); m = rng.choice(['Metal_Mavi', 'Metal_Kirmizi', 'Metal_Yesil', 'Yanik_Metal'])
    cyl(a, (0, 0.3, 0), 0.29, 0.88, m, 12)
    for z in (0.28, 0.6):
        cyl(a, (0, 0.3, z), 0.3, 0.03, m, 12)
    return Item('varil', 0.6, 0.6, 0.88, a)


def pallet(rng):
    a = Acc()
    for i in range(5):
        x = -0.5 + i * 0.24
        a.box((x, 0, 0.1), (x + 0.12, 1.2, 0.13), 'Ahsap')
    for x in (-0.5, -0.05, 0.4):
        a.box((x, 0, 0), (x + 0.1, 1.2, 0.1), 'Ahsap_Koyu')
    return Item('palet', 1.0, 1.2, 0.13, a, col=False, loot_h=0.13)


def machine(rng):
    a = Acc(); w, d, h = rng.uniform(1.6, 2.4), rng.uniform(1.0, 1.4), rng.uniform(1.3, 1.8)
    m = rng.choice(['Metal_Yesil', 'Metal_Gri', 'Metal_Mavi'])
    cbox(a, (-w / 2, 0, 0), (w / 2, d, h * 0.6), m, 0.03)
    cbox(a, (-w / 2 + 0.2, 0.1, h * 0.6), (w / 2 - 0.5, d - 0.1, h), m, 0.03)
    cyl(a, (w / 2 - 0.3, d / 2, h * 0.6), 0.18, 0.35, 'Metal_Gri', 10)
    a.box((-w / 2 + 0.1, d, h * 0.3), (-w / 2 + 0.5, d + 0.02, h * 0.5), 'Siyah_Plastik')
    return Item('makine', w, d, h, a, tall=True, loot_h=h * 0.6)


def locker(rng):
    a = Acc(); w, d, h = 0.9, 0.45, 1.9
    m = rng.choice(['Metal_Gri', 'Metal_Yesil', 'Metal_Mavi'])
    cbox(a, (-w / 2, 0, 0), (w / 2, d, h), m, 0.01)
    for i in range(1, 3):
        x = -w / 2 + i * w / 3
        a.box((x - 0.003, d, 0.05), (x + 0.003, d + 0.003, h - 0.05), 'Siyah_Plastik')
    for i in range(3):
        x = -w / 2 + (i + 0.5) * w / 3
        for k in range(4):
            a.box((x - 0.08, d, 1.6 + k * 0.03), (x + 0.08, d + 0.003, 1.61 + k * 0.03), 'Siyah_Plastik')
    return Item('dolap', w, d, h, a, tall=True)


def bunk(rng):
    a = Acc(); w, d, h = 0.95, 2.0, 1.75
    m = 'Metal_Yesil' if rng.random() < 0.6 else 'Metal_Gri'
    for sx in (-1, 1):
        for sy in (0, 1):
            x = sx * (w / 2 - 0.025); y = 0.025 if sy == 0 else d - 0.025
            a.box((x - 0.025, y - 0.025, 0), (x + 0.025, y + 0.025, h), m)
    for z in (0.35, 1.3):
        a.box((-w / 2, 0, z - 0.05), (w / 2, d, z), m)
        cbox(a, (-w / 2 + 0.03, 0.03, z), (w / 2 - 0.03, d - 0.03, z + 0.14), 'Kumas_Yesil', 0.04)
        cbox(a, (-0.3, 0.06, z + 0.14), (0.3, 0.4, z + 0.22), 'Kumas_Beyaz', 0.04)
    a.box((-w / 2, -0.01, 1.45), (w / 2, 0.01, 1.5), m)
    return Item('ranza', w, d, h, a, tall=True, loot_h=0.49, col_h=1.75)


def hospital_bed(rng):
    a = Acc(); w, d = 0.95, 2.1
    m = 'Metal_Beyaz'
    a.box((-w / 2, 0.0, 0.45), (w / 2, d, 0.5), m)
    for sx in (-1, 1):
        for sy in (0, 1):
            x = sx * (w / 2 - 0.05); y = 0.05 if sy == 0 else d - 0.05
            a.box((x - 0.02, y - 0.02, 0.08), (x + 0.02, y + 0.02, 0.45), 'Krom')
            cyl(a, (x, y, 0), 0.04, 0.08, 'Siyah_Plastik', 6)
    cbox(a, (-w / 2 + 0.03, 0.03, 0.5), (w / 2 - 0.03, d - 0.03, 0.66), 'Kumas_Beyaz', 0.05)
    a.box((-w / 2, 0, 0.5), (w / 2, 0.04, 1.1), m)
    a.box((-w / 2, d - 0.04, 0.5), (w / 2, d, 0.9), m)
    for sx in (-1, 1):
        a.box((sx * w / 2 - 0.015, 0.4, 0.66), (sx * w / 2 + 0.015, 1.4, 0.9), 'Krom')
    cbox(a, (-0.3, 0.08, 0.66), (0.3, 0.45, 0.75), 'Kumas_Beyaz', 0.04)
    if rng.random() < 0.6:  # IV stand
        cyl(a, (w / 2 + 0.15, 0.3, 0), 0.015, 1.9, 'Krom', 6)
        cyl(a, (w / 2 + 0.15, 0.3, 0), 0.25, 0.03, 'Krom', 8)
    return Item('hasta_yatagi', w, d, 1.1, a, loot_h=0.66, col_h=0.66)


def school_desk(rng):
    a = Acc(); w, d = 1.2, 0.5
    cbox(a, (-w / 2, 0, 0.72), (w / 2, d, 0.75), 'Ahsap', 0.01)
    for sx in (-1, 1):
        a.box((sx * (w / 2 - 0.05) - 0.02, 0.05, 0), (sx * (w / 2 - 0.05) + 0.02, d - 0.05, 0.72), 'Metal_Gri')
    a.box((-w / 2 + 0.03, 0.05, 0.55), (w / 2 - 0.03, d - 0.05, 0.57), 'Metal_Gri')
    for x in (-0.3, 0.3):
        if rng.random() < 0.85:
            ch = chair(rng, 'Ahsap')
            place(a, ch.acc, (x + rng.uniform(-0.05, 0.05), d + 0.25, 0), math.pi + rng.uniform(-0.3, 0.3), tipped=rng.random() < 0.1)
    return Item('sira', w, d + 0.5, 0.9, a, loot_h=0.75, col_h=0.75)


def blackboard(rng):
    a = Acc(); w = 3.0
    a.box((-w / 2, 0, 0.9), (w / 2, 0.03, 2.1), 'Kara_Tahta')
    a.box((-w / 2 - 0.04, 0, 0.86), (w / 2 + 0.04, 0.05, 0.9), 'Ahsap')
    a.box((-w / 2 - 0.04, 0, 2.1), (w / 2 + 0.04, 0.05, 2.14), 'Ahsap')
    return Item('tahta', w, 0.05, 2.14, a, col=False, wall=True, tall=True)


def rubble_pile(rng, r=0.9, h=0.35, n=26, mats=('Beton', 'Moloz', 'Siva_Gri')):
    a = Acc()
    for i in range(n):
        ang = rng.random() * 2 * math.pi; d = (rng.random() ** 0.7) * r
        x = math.cos(ang) * d; y = math.sin(ang) * d + r
        s = 0.06 + rng.random() * 0.22 * (1 - d / r * 0.6)
        z = max(0.0, (1 - d / r) * h - s * 0.4)
        from mathutils import Matrix, Vector
        sub = Acc()
        cbox(sub, (-s, -s * 0.7, 0), (s, s * 0.7, s * 0.6), rng.choice(mats), 0.01)
        M = Matrix.Translation(Vector((x, y, z))) @ Matrix.Rotation(rng.random() * 6.28, 4, 'Z') @ Matrix.Rotation(rng.uniform(-0.5, 0.5), 4, 'X')
        a.part(sub, M)
    return Item('moloz', 2 * r, 2 * r, h, a, col=False)


def papers(rng, n=6, r=1.2):
    a = Acc()
    for i in range(n):
        x = rng.uniform(-r, r); y = rng.uniform(0, 2 * r); ang = rng.random() * 6.28
        c, s = math.cos(ang), math.sin(ang); hw, hd = 0.105, 0.148
        pts = [(x + c * px - s * py, y + s * px + c * py, 0.004 + i * 0.0005) for px, py in ((-hw, -hd), (hw, -hd), (hw, hd), (-hw, hd))]
        a.poly(pts, 'Kagit')
    return Item('kagit', 2 * r, 2 * r, 0.01, a, col=False)


def ceiling_lamp(a, x, y, zc, rng):
    if rng.random() < 0.25:
        return
    cyl(a, (x, y, zc - 0.03), 0.06, 0.03, 'Metal_Beyaz', 8)
    cyl(a, (x, y, zc - 0.33), 0.006, 0.3, 'Siyah_Plastik', 4, caps=False)
    if rng.random() < 0.7:
        cyl(a, (x, y, zc - 0.45), 0.16, 0.12, 'Kumas_Beyaz', 10)
        cyl(a, (x, y, zc - 0.43), 0.05, 0.08, 'Lamba', 6)


ROOM_SETS = {
    'salon': [('kanepe', 1.0), ('koltuk', 0.7), ('koltuk', 0.4), ('tv_unite', 0.9), ('kitaplik', 0.6), ('hali', 0.8), ('sehpa', 0.8), ('yemek', 0.5)],
    'yatak': [('yatak2', 0.6), ('yatak1', 0.4), ('gardirop', 0.9), ('komodin', 0.8), ('masa', 0.5), ('kitaplik', 0.3)],
    'mutfak': [('tezgah', 1.0), ('buzdolabi', 0.9), ('mutfak_masa', 0.7)],
    'banyo': [('kuvet', 0.9), ('klozet', 1.0), ('lavabo', 1.0)],
    'dukkan': [('raf', 1.0), ('raf', 1.0), ('raf', 0.9), ('raf', 0.7), ('tezgah_dukkan', 1.0), ('koli', 0.8), ('koli', 0.6)],
    'depo': [('raf', 1.0), ('raf', 0.8), ('kasa', 0.9), ('kasa', 0.7), ('koli', 0.8), ('varil', 0.5), ('palet', 0.6)],
    'ofis': [('masa', 1.0), ('masa', 0.8), ('masa', 0.5), ('dolap', 0.9), ('kitaplik', 0.6), ('raf', 0.3)],
    'sinif': [('tahta', 1.0), ('ogretmen', 1.0), ('siralar', 1.0), ('dolap', 0.5)],
    'hasta': [('hasta_yatagi', 1.0), ('hasta_yatagi', 0.8), ('komodin', 0.9), ('dolap', 0.5)],
    'kogus': [('ranza', 1.0), ('ranza', 1.0), ('ranza', 0.9), ('ranza', 0.7), ('dolap', 1.0), ('dolap', 0.8), ('dolap', 0.5)],
    'hol': [],
    'wc': [('klozet', 1.0), ('klozet', 0.8), ('lavabo', 1.0), ('lavabo', 0.7)],
    'resepsiyon': [('tezgah_dukkan', 1.0), ('koltuk', 0.6), ('koltuk', 0.5), ('dolap', 0.5)],
    'yemekhane': [('yemek', 1.0), ('tezgah', 0.9), ('buzdolabi', 0.6), ('raf', 0.5)],
    'cephanelik': [('raf', 1.0), ('raf', 1.0), ('raf', 0.8), ('kasa', 1.0), ('kasa', 0.9), ('kasa', 0.7), ('dolap', 0.8)],
    'depo_buyuk': [('grid:raf_buyuk@4.4@3.4@0.9', 1.0), ('kasa', 0.9), ('kasa', 0.8), ('palet', 0.9), ('palet', 0.7), ('varil', 0.7), ('koli', 0.8)],
    'fabrika_buyuk': [('grid:makine@5.0@4.5@0.75', 1.0), ('raf_buyuk', 1.0), ('raf_buyuk', 0.8), ('kasa', 0.9), ('varil', 0.8), ('varil', 0.6), ('palet', 0.8)],
    'garaj': [('raf', 0.8), ('kasa', 0.7), ('varil', 0.6)],
    'fabrika': [('makine', 1.0), ('makine', 0.9), ('makine', 0.7), ('raf_buyuk', 1.0), ('raf_buyuk', 0.8), ('kasa', 0.9), ('kasa', 0.9), ('varil', 0.8), ('varil', 0.6), ('palet', 0.8), ('palet', 0.6)],
}


def make(key, rng, room=None):
    if key == 'kanepe': return sofa(rng, 3)
    if key == 'koltuk': return armchair(rng)
    if key == 'tv_unite': return tv_unit(rng)
    if key == 'kitaplik': return bookshelf(rng)
    if key == 'hali': return rug(rng)
    if key == 'sehpa': return coffee_table(rng)
    if key == 'yemek': return dining(rng)
    if key == 'yatak2': return bed(rng, True)
    if key == 'yatak1': return bed(rng, False)
    if key == 'gardirop': return wardrobe(rng)
    if key == 'komodin': return nightstand(rng)
    if key == 'masa': return desk(rng)
    if key == 'ogretmen': return desk(rng, 1.4)
    if key == 'tezgah': return counter_run(rng, rng.uniform(1.8, 3.0))
    if key == 'tezgah_dukkan':
        it = counter_run(rng, 1.8); it.name = 'tezgah_dukkan'; return it
    if key == 'buzdolabi': return fridge(rng)
    if key == 'mutfak_masa':
        a = Acc(); w, d = 0.9, 0.7
        cbox(a, (-w / 2, 0, 0.72), (w / 2, d, 0.76), 'Ahsap', 0.01); legs(a, w, d, 0.72, 0.02, 'Metal_Gri')
        for x in (-0.25, 0.25):
            if rng.random() < 0.8:
                place(a, chair(rng).acc, (x, d + 0.32, 0), math.pi + rng.uniform(-0.3, 0.3), tipped=rng.random() < 0.2)
        return Item('mutfak_masa', w, d + 0.6, 0.76, a, loot_h=0.76, col_h=0.76)
    if key == 'kuvet': return bathtub(rng)
    if key == 'klozet': return toilet(rng)
    if key == 'lavabo': return washbasin(rng)
    if key == 'raf': return shelf_unit(rng, 1.2, 0.45, 1.9, rng.choice(['Metal_Gri', 'Metal_Beyaz']), 0.6)
    if key == 'raf_buyuk': return shelf_unit(rng, 2.4, 1.0, 3.0, 'Metal_Mavi', 0.7)
    if key == 'kasa': return crate(rng)
    if key == 'koli': return cardboard(rng)
    if key == 'varil': return barrel(rng)
    if key == 'palet': return pallet(rng)
    if key == 'makine': return machine(rng)
    if key == 'dolap': return locker(rng)
    if key == 'ranza': return bunk(rng)
    if key == 'hasta_yatagi': return hospital_bed(rng)
    if key == 'tahta': return blackboard(rng)
    if key == 'siralar': return 'grid'
    raise KeyError(key)

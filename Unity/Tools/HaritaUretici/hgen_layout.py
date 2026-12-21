# SON CEPHE - map layout generator (2d): road network, districts, building/prop placement,
# heightmap + splat, minimap image, layout JSON for Unity SCMapBuilder.
# Pure python (numpy/scipy/PIL). Run: venv/bin/python -I hgen_layout.py
# Map coords: x = east, y = north, metres, origin = SW corner.  Unity: X = x, Z = y, Y = height.
import json, math, os, random, sys
import numpy as np
from scipy import ndimage
from PIL import Image, ImageDraw, ImageFont

ROOT = '/home/user/SonCephe/Assets/SonCephe'
ART = f'{ROOT}/Art/Map'
OUTD = f'{ART}/Duzen'
UI = f'{ROOT}/Art/UI/Harita'
SEED = 20261221
MAP = 2048
H0 = 20.0          # flat ground level of the town (m)
HSCALE = 120.0     # Unity terrain height size
HRES = 1025        # heightmap resolution (2 m)
SRES = 1024        # splat resolution (2 m)
CELL = 256         # streaming cell size
WATER = 15.0       # river water level
rng = random.Random(SEED)
nrng = np.random.default_rng(SEED)

# ------------------------------------------------------------------ assets: footprints in Unity local space (x0,x1,z0,z1), front = +Z
BIN = json.load(open(f'{ART}/Binalar/_binalar.json'))
PROPS = json.load(open(f'{ART}/Proplar/_proplar.json'))
TRIPO = {}
for n in os.listdir(f'{ART}/Tripo'):
    p = f'{ART}/Tripo/{n}/{n}.json'
    if os.path.exists(p):
        TRIPO[n] = json.load(open(p))
ZIPM = json.load(open(f'{ROOT}/Art/Models/_export_report.json'))

FOOT = {}
for k, v in BIN.items():
    x0, y0, x1, y1 = v['extent']
    FOOT[k] = dict(kind='bina', fp=(-x1, -x0, -y1, -y0), h=v['roof'], cat=v['cat'])
for k, v in TRIPO.items():
    dx, dy, dz = v['dims']
    FOOT[k] = dict(kind='tripo', fp=(-dx / 2, dx / 2, -dy / 2, dy / 2), h=dz, cat=v['cat'])
for k, v in PROPS.items():
    (ax, ay, az), (bx, by, bz) = v['bounds_unity']
    FOOT[k] = dict(kind='prop', fp=(min(ax, bx), max(ax, bx), min(az, bz), max(az, bz)), h=abs(by - ay), cat=v['cat'])
for k in ('Araba', 'PatlamisAraba', 'Helikopter', 'YikikBina'):
    sx, sy, sz = ZIPM[k]['size_m']
    FOOT[k] = dict(kind='zip', fp=(-sx / 2, sx / 2, -sz / 2, sz / 2), h=sy, cat='zip')

# ------------------------------------------------------------------ occupancy grid (1 m)
OCC = np.zeros((MAP, MAP), np.uint8)      # [y, x]; 1 road, 2 building, 3 prop, 4 water, 5 sidewalk, 6 reserved
FLAT = np.zeros((MAP, MAP), np.float32)   # 1 where ground must be flat at H0


def mark(r, v, flat=True, pad=0):
    x0, y0, x1, y1 = [int(round(q)) for q in (r[0] - pad, r[1] - pad, r[2] + pad, r[3] + pad)]
    x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, MAP), min(y1, MAP)
    if x1 > x0 and y1 > y0:
        OCC[y0:y1, x0:x1] = np.maximum(OCC[y0:y1, x0:x1], v) if v != 0 else 0
        if flat:
            FLAT[y0:y1, x0:x1] = 1


def free(r, pad=0.0, allow=()):
    x0, y0, x1, y1 = [int(round(q)) for q in (r[0] - pad, r[1] - pad, r[2] + pad, r[3] + pad)]
    if x0 < 4 or y0 < 4 or x1 > MAP - 4 or y1 > MAP - 4:
        return False
    sub = OCC[y0:y1, x0:x1]
    if allow:
        return bool(np.isin(sub, (0,) + tuple(allow)).all())
    return not sub.any()


# ------------------------------------------------------------------ river
def river_y(x):
    return 1660 + 38 * math.sin(x / 310.0) + 14 * math.sin(x / 97.0 + 1.3)


RIVER_W = 46.0

# ------------------------------------------------------------------ roads
ROADS = []   # dict(id, kind, axis, c, a0, a1, carriage, side, median)
KIND = {
    'bulvar': dict(carriage=7.0, side=5.0, median=4.0, tex='Yol_2Serit'),
    'cadde': dict(carriage=7.0, side=3.5, median=0.0, tex='Yol_2Serit'),
    'yol': dict(carriage=7.0, side=0.0, median=0.0, tex='Yol_2Serit'),
    'sokak': dict(carriage=5.0, side=0.0, median=0.0, tex='Asfalt'),
}


def road(kind, axis, c, a0, a1, name=None):
    k = KIND[kind]
    half_c = k['carriage'] * (2 if kind == 'bulvar' else 1) / 2 + k['median'] / 2
    total = half_c + k['side']
    r = dict(id=name or f'{kind}_{len(ROADS)}', kind=kind, axis=axis, c=c, a0=a0, a1=a1,
             half_carriage=half_c, half_total=total, **k)
    ROADS.append(r)
    return r


def road_rect(r, part='total'):
    h = r['half_total'] if part == 'total' else r['half_carriage']
    if r['axis'] == 'y':
        return (r['c'] - h, r['a0'], r['c'] + h, r['a1'])
    return (r['a0'], r['c'] - h, r['a1'], r['c'] + h)


BX = 1024.0                 # boulevard centre line x
CITY_Y0, CITY_Y1 = 230.0, 1560.0
CROSS = [300, 470, 640, 810, 980, 1150, 1320, 1490]
BACK_W, BACK_E = 899.0, 1149.0
ALLEY_OFF = 66.0
road('bulvar', 'y', BX, 120, river_y(BX) - RIVER_W / 2 - 4, 'Ana_Bulvar')
for i, y in enumerate(CROSS):
    x0 = 600 if y in (640, 1150, 300) else BACK_W - 7
    x1 = 1500 if y in (640, 1150, 300, 980) else BACK_E + 7
    if y == 980:
        x1 = 1900
    road('cadde', 'x', y, x0, x1, f'Cadde_{i + 1}')
road('cadde', 'y', BACK_W, 300 - 7, 1490 + 7, 'Bati_Arka_Cadde')
road('cadde', 'y', BACK_E, 300 - 7, 1490 + 7, 'Dogu_Arka_Cadde')
road('yol', 'y', 600, 60, 1990, 'Bati_Yolu')
road('yol', 'y', 1500, 120, 1500, 'Dogu_Yolu')
road('yol', 'x', 120, 600 - 3.5, 1500 + 3.5, 'Guney_Yolu')
road('yol', 'x', 1900, 600 - 3.5, 1420, 'Kuzey_Koy_Yolu')
road('yol', 'y', 1700, 300, 980 - 3.5, 'Sanayi_Yolu')
road('yol', 'x', 1530, 1500 - 3.5, 1880, 'Us_Yolu')

# alleys: mid-block lanes parallel to boulevard
ALLEYS = []
for side in (-1, 1):
    xa = BX + side * ALLEY_OFF
    for i in range(len(CROSS) - 1):
        ya, yb = CROSS[i] + 7, CROSS[i + 1] - 7
        ALLEYS.append(road('sokak', 'y', xa, ya, yb, f'Ara_Sokak_{"B" if side < 0 else "D"}{i + 1}'))

# intersections
def inter(r1, r2):
    if r1['axis'] == r2['axis']:
        return None
    a, b = (r1, r2) if r1['axis'] == 'y' else (r2, r1)
    x, y = a['c'], b['c']
    if a['a0'] - 1 <= y <= a['a1'] + 1 and b['a0'] - 1 <= x <= b['a1'] + 1:
        return (x, y)
    return None


INTER = []
for i in range(len(ROADS)):
    for j in range(i + 1, len(ROADS)):
        p = inter(ROADS[i], ROADS[j])
        if p:
            INTER.append(dict(pos=p, roads=[ROADS[i]['id'], ROADS[j]['id']],
                              cross=(ROADS[i]['kind'] != 'sokak' and ROADS[j]['kind'] != 'sokak')))

def set_occ(rect, v):
    x0, y0, x1, y1 = [int(round(q)) for q in rect]
    OCC[max(0, y0):max(0, y1), max(0, x0):max(0, x1)] = v
    FLAT[max(0, y0):max(0, y1), max(0, x0):max(0, x1)] = 1


for r in ROADS:
    set_occ(road_rect(r), 5)
for r in ROADS:
    set_occ(road_rect(r, 'carriage'), 1)
    # flat corridor around every road
    x0, y0, x1, y1 = road_rect(r)
    FLAT[max(0, int(y0) - 12):int(y1) + 12, max(0, int(x0) - 12):int(x1) + 12] = 1

# ------------------------------------------------------------------ districts
DIST = dict(
    Merkez=(BX - 130, CITY_Y0, BX + 130, 1500),
    Sanayi=(1515, 250, 1900, 960),
    Askeri_Us=(1515, 1000, 1900, 1480),
    Banliyo=(180, 260, 585, 1300),
    Koy=(640, 1760, 1400, 1990),
    Dusus_Alani=(180, 1340, 560, 1600),
)
for k, (x0, y0, x1, y1) in DIST.items():
    if k != 'Dusus_Alani':
        FLAT[int(y0):int(y1), int(x0):int(x1)] = 1

# river occupancy
YY, XX = np.mgrid[0:MAP, 0:MAP]
ry = np.array([river_y(x) for x in range(MAP)])
dist_river = np.abs(YY - ry[None, :])
OCC[dist_river < RIVER_W / 2 + 6] = 4

PLACE = []


def cell_of(x, y):
    return [int(x // CELL), int(y // CELL)]


def put(asset, x, y, yaw, district, extra=None, ground=None):
    f = FOOT[asset]
    d = dict(asset=asset, kind=f['kind'], x=round(x, 2), y=round(y, 2), yaw=round(yaw % 360, 1),
             district=district, cell=cell_of(x, y))
    if ground is not None:
        d['ground'] = ground
    if extra:
        d.update(extra)
    PLACE.append(d)
    return d


def world_offsets(asset, yaw_deg):
    x0, x1, z0, z1 = FOOT[asset]['fp']
    t = math.radians(yaw_deg)
    c, s = math.cos(t), math.sin(t)
    out = []
    for lx, lz in ((x0, z0), (x1, z0), (x1, z1), (x0, z1)):
        out.append((lx * c + lz * s, -lx * s + lz * c))
    return out


def aabb(asset, x, y, yaw):
    o = world_offsets(asset, yaw)
    xs = [x + a for a, _ in o]; ys = [y + b for _, b in o]
    return (min(xs), min(ys), max(xs), max(ys))


def try_place(asset, x, y, yaw, district, pad=1.0, val=2, allow=(), extra=None):
    r = aabb(asset, x, y, yaw)
    if not free(r, pad, allow):
        return None
    mark(r, val)
    return put(asset, x, y, yaw, district, extra)


# ------------------------------------------------------------------ frontage packing
def frontage(E, u, n, L, depth, pool, district, setback=(1.0, 3.0), gap=(1.5, 6.0), quotas=None, fill_props=True):
    """E: start point on the road-side edge, u: unit dir along road, n: unit normal into the lot,
    L: frontage length, depth: available depth, pool: [(asset, weight)]"""
    t = 0.0
    yaw = math.degrees(math.atan2(-n[0], -n[1]))
    placed = []
    while t < L - 6:
        cand = [(a, w) for a, w in pool if (quotas is None or quotas.get(a, 99) > 0)]
        ok = False
        for attempt in range(8):
            a = rng.choices([c[0] for c in cand], [c[1] for c in cand])[0]
            o = world_offsets(a, yaw)
            pu = [ox * u[0] + oy * u[1] for ox, oy in o]
            pn = [ox * n[0] + oy * n[1] for ox, oy in o]
            w = max(pu) - min(pu); d = max(pn) - min(pn)
            if t + w > L or d > depth - 1.0:
                continue
            s = rng.uniform(*setback)
            if s + d > depth - 0.5:
                s = max(0.5, depth - 0.5 - d)
            px = E[0] + u[0] * (t - min(pu)) + n[0] * (s - min(pn))
            py = E[1] + u[1] * (t - min(pu)) + n[1] * (s - min(pn))
            pl = try_place(a, px, py, yaw, district, pad=0.6)
            if pl:
                placed.append(pl)
                if quotas is not None and a in quotas:
                    quotas[a] -= 1
                t += w
                ok = True
                break
        g = rng.uniform(*gap)
        if fill_props and g > 3.0 and ok:
            # something in the gap: rubble, dumpster, barrels, bush/tree
            gx = E[0] + u[0] * (t + g / 2) + n[0] * rng.uniform(2.5, 6)
            gy = E[1] + u[1] * (t + g / 2) + n[1] * rng.uniform(2.5, 6)
            pa = rng.choice(['Moloz_Yigini_Kucuk', 'Cop_Konteyneri', 'Varil_Mavi', 'Cali_1', 'Cali_2', 'Agac_2', 'Moloz_Tugla', 'Ahsap_Kasalar'])
            try_place(pa, gx, gy, rng.uniform(0, 360), district, pad=0.2, val=3)
        t += g if ok else 5.0
    return placed


CITY_FRONT = [('Apt_A1', 5), ('Apt_A2', 5), ('Harabe_Apt_1', 3), ('Harabe_Apt_2', 3), ('Harabe_Apt_3', 3), ('Tugla_Bina_1', 2),
              ('Dukkan_1', 3), ('YikikBina', 1), ('Otopark_1', 1), ('Hastane_1', 1), ('Okul_1', 1), ('Moloz_Yigini_Buyuk', 1)]
CITY_BACK = [('Apt_A1', 3), ('Ev_2', 3), ('Ev_3', 3), ('Harabe_Ev_1', 2), ('Dukkan_1', 2), ('Tugla_Bina_1', 1), ('Harabe_Apt_2', 1),
             ('Moloz_Tugla', 1), ('Apt_A2', 2)]
CITY_FRONT = [(a, w) for a, w in CITY_FRONT if a in FOOT]
CITY_BACK = [(a, w) for a, w in CITY_BACK if a in FOOT]
QUOTA = dict(Otopark_1=1, Hastane_1=1, Okul_1=1, YikikBina=1, Harabe_Apt_3=6, Harabe_Apt_1=6, Harabe_Apt_2=8, Moloz_Yigini_Buyuk=8)

# Mab reference: special lots placed first (landmarks), then frontage fill
# south-east: brick shop building + big warehouse + water tower near boulevard (like the reference image)
LANDMARKS = [
    ('Tugla_Bina_1', BX + 14 + 3 + 7.5, 330, 'Merkez', -90),
    ('Depo_1', BX + 14 + 3 + 16, 520, 'Merkez', -90),
    ('Su_Kulesi_1', BX + 60, 760, 'Merkez', -90),
    ('Hastane_1', BX - 14 - 3 - 8, 1060, 'Merkez', 90),
    ('Okul_1', BX + 14 + 3 + 8, 1235, 'Merkez', -90),
    ('Otopark_1', BX - 14 - 3 - 17, 720, 'Merkez', 90),
]
for a, x, y, dist, yaw in LANDMARKS:
    if a not in FOOT:
        continue
    r = aabb(a, x, y, yaw)
    # snap so the front sits just behind the sidewalk
    if yaw == -90:
        x += (BX + 14 + 2.0) - r[0]
    else:
        x -= r[2] - (BX - 14 - 2.0)
    pl = try_place(a, x, y, yaw, dist, pad=0.5)
    if pl and a in QUOTA:
        QUOTA[a] -= 1
    if pl:
        pl['landmark'] = True

# boulevard frontage (both sides), block by block
for i in range(len(CROSS) - 1):
    ya = CROSS[i] + 7 + 2; yb = CROSS[i + 1] - 7 - 2
    for side in (-1, 1):
        edge = BX + side * 14.0
        n = (side, 0.0)
        frontage((edge, ya), (0.0, 1.0), n, yb - ya, 26, CITY_FRONT, 'Merkez', quotas=QUOTA, setback=(0.8, 2.0), gap=(0.5, 4.0))
        # rows facing the alley (both sides) and the back street
        al = BX + side * (ALLEY_OFF - 2.5)
        frontage((al, ya), (0.0, 1.0), (-side, 0.0), yb - ya, 22, CITY_BACK, 'Merkez', quotas=QUOTA, setback=(0.8, 2.5), gap=(1.0, 5.0))
        al2 = BX + side * (ALLEY_OFF + 2.5)
        frontage((al2, ya), (0.0, 1.0), (side, 0.0), yb - ya, 24, CITY_BACK, 'Merkez', quotas=QUOTA, setback=(0.8, 2.5), gap=(1.0, 5.0))
        back = (BACK_W + 7.0) if side < 0 else (BACK_E - 7.0)
        frontage((back, ya), (0.0, 1.0), (-side, 0.0), yb - ya, 24, CITY_FRONT, 'Merkez', quotas=QUOTA, setback=(0.8, 2.5), gap=(0.5, 4.0))
# cross street frontage in the outer city ring (between back streets and outer roads)
for y in (640, 1150):
    for (xa, xb) in ((620, BACK_W - 8), (BACK_E + 8, 1480)):
        for sgn in (-1, 1):
            frontage((xa, y + sgn * 10.5), (1.0, 0.0), (0.0, sgn), xb - xa, 40, CITY_BACK, 'Merkez', quotas=QUOTA)

# ------------------------------------------------------------------ industry
IND_POOL = [('Depo_1', 3), ('Fabrika_1', 3), ('Depo_Tripo_1', 2)]
for y0, y1 in ((310, 630), (650, 970)):
    frontage((1500 + 3.5 + 2, y0), (0, 1), (1, 0), y1 - y0, 1700 - 3.5 - 1510 - 4, IND_POOL, 'Sanayi', setback=(6, 14), gap=(8, 18), fill_props=False)
    frontage((1700 + 3.5 + 2, y0), (0, 1), (1, 0), y1 - y0, 190, IND_POOL, 'Sanayi', setback=(6, 14), gap=(8, 18), fill_props=False)
if 'Su_Kulesi_1' in FOOT:
    try_place('Su_Kulesi_1', 1640, 940, 0, 'Sanayi', pad=1)
try_place('Benzinlik_1', 1500 + 3.5 + 21, 250, -90, 'Sanayi', pad=0.5)
# container yards
for k in range(26):
    x = rng.uniform(1530, 1890); y = rng.uniform(260, 960)
    a = rng.choice(['Konteyner_Mavi', 'Konteyner_Kirmizi', 'Konteyner_Turuncu', 'Konteyner_Yanik', 'Konteyner_Yesil_Acik'])
    try_place(a, x, y, rng.choice([0, 90, 180, 270]) + rng.uniform(-6, 6), 'Sanayi', pad=1.5, val=3)
for k in range(30):
    x = rng.uniform(1530, 1890); y = rng.uniform(260, 960)
    try_place(rng.choice(['Paletler', 'Ahsap_Kasalar', 'Varil_Kirmizi', 'Varil_Mavi', 'Kamyon_Enkaz_1']), x, y, rng.uniform(0, 360), 'Sanayi', pad=0.8, val=3)

# ------------------------------------------------------------------ military base
x0, y0, x1, y1 = DIST['Askeri_Us']
# perimeter wall (concrete wall segments 4.36 m) with gate on the Us_Yolu side
def wall_line(p0, p1, gate=None):
    L = math.hypot(p1[0] - p0[0], p1[1] - p0[1]); u = ((p1[0] - p0[0]) / L, (p1[1] - p0[1]) / L)
    yaw = math.degrees(math.atan2(u[0], u[1])) - 90
    n = int(L / 4.36)
    for i in range(n):
        t = (i + 0.5) * L / n
        x = p0[0] + u[0] * t; y = p0[1] + u[1] * t
        if gate and math.hypot(x - gate[0], y - gate[1]) < 7:
            continue
        a = 'Beton_Duvar_Yikik' if rng.random() < 0.12 else 'Beton_Duvar'
        put(a, x, y, yaw, 'Askeri_Us')
        mark(aabb(a, x, y, yaw), 3)


wall_line((x0, y0), (x1, y0)); wall_line((x1, y0), (x1, y1)); wall_line((x1, y1), (x0, y1))
wall_line((x0, y1), (x0, y0), gate=(x0, 1150))
GATE = (x0, 1150)
for dy in (-9, 9):
    try_place('Kule_1', x0 + 6, 1150 + dy * 1.6, -90, 'Askeri_Us', pad=0.3)
for k, (gx, gy) in enumerate([(x0 - 8, 1143), (x0 - 8, 1157), (x0 - 14, 1150)]):
    try_place('Beton_Bariyer_Kirmizi', gx, gy, 0 if k < 2 else 90, 'Askeri_Us', pad=0.0, val=3, allow=(1, 5))
MIL_POOL = [('Okul_1', 1), ('Depo_1', 2), ('Apt_A1', 1)]
frontage((x0 + 20, y0 + 20), (0, 1), (1, 0), 120, 60, [('Depo_1', 1)], 'Askeri_Us', setback=(2, 4), gap=(10, 20), fill_props=False)
frontage((x0 + 20, 1200), (0, 1), (1, 0), 250, 60, [('Okul_1', 1), ('Apt_A1', 1)], 'Askeri_Us', setback=(2, 4), gap=(10, 20), fill_props=False)
for k in range(5):
    try_place('Kule_1', rng.choice([x0 + 8, x1 - 8]), rng.uniform(y0 + 20, y1 - 20), rng.choice([90, -90]), 'Askeri_Us', pad=0.5)
for a, n in (('Tank_Enkaz_1', 3), ('Helikopter', 1), ('Kum_Torbasi_Mevzi', 6), ('Tanksavar_Kirpi', 14), ('Kum_Torbasi_Duz', 10),
             ('Konteyner_Yesil_Acik', 3), ('Konteyner_Yanik', 2), ('Dikenli_Tel', 8), ('Ahsap_Kasalar', 6), ('Kamyon_Enkaz_1', 2)):
    for k in range(n):
        for tr in range(30):
            if try_place(a, rng.uniform(x0 + 15, x1 - 15), rng.uniform(y0 + 15, y1 - 15), rng.uniform(0, 360), 'Askeri_Us', pad=1.5, val=3):
                break
HELIPAD = (x1 - 60, y1 - 60)
mark((HELIPAD[0] - 12, HELIPAD[1] - 12, HELIPAD[0] + 12, HELIPAD[1] + 12), 6)

# ------------------------------------------------------------------ suburb: local lanes + houses with gardens
SUB_LANES = []
for y in range(330, 1290, 95):
    SUB_LANES.append(road('sokak', 'x', y, 200, 600 - 3.5, f'Banliyo_Sokak_{len(SUB_LANES) + 1}'))
for r in SUB_LANES:
    mark(road_rect(r, 'carriage'), 1)
    x0_, y0_, x1_, y1_ = road_rect(r)
    FLAT[int(y0_) - 12:int(y1_) + 12, int(x0_):int(x1_)] = 1
HOUSES = [('Ev_1', 3), ('Ev_2', 3), ('Ev_3', 3), ('Harabe_Ev_1', 2)]
for r in SUB_LANES:
    for sgn in (-1, 1):
        frontage((210, r['c'] + sgn * 3.0), (1, 0), (0, sgn), 380, 38, HOUSES, 'Banliyo', setback=(4, 8), gap=(8, 16), fill_props=False)
# gardens: trees + bushes around houses
for p in [q for q in PLACE if q['district'] == 'Banliyo' and q['kind'] in ('bina', 'tripo')]:
    for k in range(3):
        a = rng.choice(['Agac_1', 'Agac_2', 'Cali_1', 'Cali_2'])
        try_place(a, p['x'] + rng.uniform(-14, 14), p['y'] + rng.uniform(-14, 14), rng.uniform(0, 360), 'Banliyo', pad=0.5, val=3)
try_place('Benzinlik_1', 600 - 3.5 - 21, 900, 90, 'Banliyo', pad=0.5)

# ------------------------------------------------------------------ village north of the river
VR = road('sokak', 'y', 1000, 1780, 1990, 'Koy_Sokagi')
set_occ(road_rect(VR, 'carriage'), 1)
for sgn in (-1, 1):
    frontage((1000 + sgn * 2.5, 1785), (0, 1), (sgn, 0), 200, 34, HOUSES, 'Koy', setback=(4, 9), gap=(10, 22), fill_props=False)
    frontage((660, 1900 + sgn * 3.5), (1, 0), (0, sgn), 720, 34, HOUSES, 'Koy', setback=(4, 9), gap=(14, 30), fill_props=False)
VIL = []
for k in range(6):
    for tr in range(40):
        x = rng.uniform(660, 1380); y = rng.uniform(1780, 1980)
        a = rng.choice(['Ev_1', 'Ev_2', 'Ev_3', 'Harabe_Ev_1'])
        # face the village road (y=1900)
        yaw = 180.0 if y > 1900 else 0.0
        if abs(y - 1900) < 14:
            continue
        if try_place(a, x, y, yaw, 'Koy', pad=6):
            break

# ------------------------------------------------------------------ crash site (plane wreck in a forest clearing + debris trail)
cx, cy = 360, 1470
FLAT[cy - 60:cy + 60, cx - 70:cx + 70] = np.maximum(FLAT[cy - 60:cy + 60, cx - 70:cx + 70], 0.6)
try_place('Ucak_Enkaz_1', cx, cy, 63, 'Dusus_Alani', pad=1)
for k in range(14):
    t = rng.uniform(0.15, 1.0)
    x = cx - 150 * t * math.sin(math.radians(63)) + rng.uniform(-10, 10)
    y = cy - 150 * t * math.cos(math.radians(63)) + rng.uniform(-10, 10)
    try_place(rng.choice(['Beton_Doseme_Parca', 'Moloz_Yigini_Kucuk', 'Varil_Yanan', 'Konteyner_Yanik', 'Ahsap_Kasalar']), x, y, rng.uniform(0, 360), 'Dusus_Alani', pad=1, val=3)
# yoğun enkaz izi (ayrı rastgele üreteç: haritanın geri kalanı değişmesin)
rng_c = random.Random(SEED + 77)
CRASH_DIR = (-math.sin(math.radians(63)), -math.cos(math.radians(63)))
for k in range(46):
    t = rng_c.uniform(0.04, 1.0) ** 0.8
    w = rng_c.gauss(0, 7 + 10 * t)
    x = cx + 170 * t * CRASH_DIR[0] - w * CRASH_DIR[1]
    y = cy + 170 * t * CRASH_DIR[1] + w * CRASH_DIR[0]
    a = rng_c.choices(['Beton_Doseme_Parca', 'Moloz_Yigini_Kucuk', 'Moloz_Tugla', 'Varil_Yanan', 'Konteyner_Yanik', 'Agac_Kuru', 'Moloz_Yigini_Buyuk'],
                      [5, 4, 3, 3, 1, 2, 1])[0]
    try_place(a, x, y, rng_c.uniform(0, 360), 'Dusus_Alani', pad=0.5, val=3)

# ------------------------------------------------------------------ street furniture along roads
def along(r, step, offset, assets, district, jitter=0.0, both=True, yaw_face=True, skip_inter=12):
    a0, a1 = r['a0'], r['a1']
    t = a0 + step / 2
    while t < a1:
        near = any(math.hypot((r['c'] if r['axis'] == 'y' else t) - I['pos'][0], (t if r['axis'] == 'y' else r['c']) - I['pos'][1]) < skip_inter for I in INTER)
        if not near:
            for sgn in ((-1, 1) if both else (1,)):
                off = sgn * offset
                if r['axis'] == 'y':
                    x, y = r['c'] + off, t + rng.uniform(-jitter, jitter)
                    yaw = 90 if sgn < 0 else -90
                else:
                    x, y = t + rng.uniform(-jitter, jitter), r['c'] + off
                    yaw = 0 if sgn < 0 else 180
                a = assets() if callable(assets) else assets
                d = dict(asset=a, x=x, y=y)
                try_place(a, x, y, (yaw if yaw_face else rng.uniform(0, 360)), district, pad=0.0, val=3, allow=(5,))
        t += step


def lamp_pick():
    q = rng.random()
    return 'Sokak_Lambasi' if q < 0.55 else ('Sokak_Lambasi_Bozuk' if q < 0.85 else 'Sokak_Lambasi_Egik')


B = ROADS[0]
along(B, 32, B['half_total'] - 0.6, lamp_pick, 'Merkez')
# median trees
t = B['a0'] + 9
while t < B['a1']:
    if not any(abs(t - I['pos'][1]) < 14 and abs(I['pos'][0] - BX) < 1 for I in INTER):
        put(rng.choice(['Agac_1', 'Agac_2', 'Agac_Kuru']), BX + rng.uniform(-0.4, 0.4), t, rng.uniform(0, 360), 'Merkez', ground=0.15)
    t += 16
for r in ROADS:
    if r['kind'] == 'cadde':
        along(r, 36, r['half_total'] - 0.5, lamp_pick, 'Merkez')
        along(r, 23, r['half_total'] - 1.3, lambda: rng.choice(['Agac_2', 'Agac_1', 'Cop_Konteyneri', 'Agac_2', 'Agac_Kuru', 'Agac_1', 'Tabela_Dur']), 'Merkez', jitter=3)
    if r['kind'] == 'yol':
        along(r, 42, r['half_total'] + 3.0, lambda: rng.choice(['Elektrik_Diregi', 'Elektrik_Diregi', 'Elektrik_Diregi_Trafolu', 'Elektrik_Diregi_Yatik']), 'Dis', both=False)
# bus stops on the boulevard
for y in (400, 760, 1060, 1400):
    for sgn in (-1, 1):
        try_place('Otobus_Duragi', BX + sgn * (B['half_total'] - 1.4), y + sgn * 20, 90 if sgn < 0 else -90, 'Merkez', pad=0, val=3, allow=(5,))
# traffic lights + stop signs at boulevard crossings
for I in INTER:
    if 'Ana_Bulvar' in I['roads']:
        x, y = I['pos']
        for sx, sy in ((-1, -1), (1, 1)):
            a = 'Trafik_Lambasi' if rng.random() < 0.7 else 'Trafik_Lambasi_Devrik'
            try_place(a, x + sx * (B['half_total'] - 0.8), y + sy * 9.5, 0, 'Merkez', pad=0, val=3, allow=(5, 1))

# wrecked vehicles on carriageways (lane-aligned)
WRECKS = ['Otobus_Enkaz_1', 'Kamyon_Enkaz_1', 'PatlamisAraba', 'PatlamisAraba', 'Araba', 'Araba', 'Tank_Enkaz_1']
for k in range(34):
    r = rng.choice([q for q in ROADS if q['kind'] in ('bulvar', 'cadde', 'yol')])
    t = rng.uniform(r['a0'] + 15, r['a1'] - 15)
    lane = rng.choice([-1, 1])
    if r['kind'] == 'bulvar':
        off = lane * (r['median'] / 2 + rng.uniform(1.5, 5.5))
    else:
        off = lane * rng.uniform(0.5, 2.5)
    a = rng.choice(WRECKS)
    dirn = 0 if r['axis'] == 'y' else 90
    yaw = dirn + (0 if lane > 0 else 180) + rng.uniform(-35, 35)
    # vehicles modelled along local X -> turn 90° so they run along the road
    if FOOT[a]['fp'][1] - FOOT[a]['fp'][0] > FOOT[a]['fp'][3] - FOOT[a]['fp'][2]:
        yaw += 90
    x, y = (r['c'] + off, t) if r['axis'] == 'y' else (t, r['c'] + off)
    try_place(a, x, y, yaw, 'Yol', pad=1.0, val=3, allow=(1,))

# savaş enkazı: merkezdeki bulvar ve caddelerde moloz, kırık beton, yanmış araçlar (sokak seviyesinde savaş hissi)
MZ = DIST['Merkez']
DEBRIS = [('Moloz_Yigini_Kucuk', 5), ('Moloz_Tugla', 4), ('Beton_Doseme_Parca', 3), ('Beton_Bariyer_Kirik', 2),
          ('PatlamisAraba', 3), ('Varil_Yanan', 1), ('Konteyner_Yanik', 1), ('Trafik_Lambasi_Devrik', 1), ('Elektrik_Diregi_Yatik', 1)]
for r in [q for q in ROADS if q['kind'] in ('bulvar', 'cadde')]:
    t = r['a0'] + 12
    while t < r['a1'] - 12:
        t += rng.uniform(16, 34)
        side = rng.choice([-1, 1])
        a = rng.choices([d[0] for d in DEBRIS], [d[1] for d in DEBRIS])[0]
        edge = r['half_carriage'] - (2.0 if a in ('PatlamisAraba', 'Konteyner_Yanik') else 1.2)
        off = side * (edge - rng.uniform(0.0, 1.5))
        x, y = (r['c'] + off, t) if r['axis'] == 'y' else (t, r['c'] + off)
        if not (MZ[0] <= x <= MZ[2] and MZ[1] <= y <= MZ[3]):
            continue
        dirn = 0 if r['axis'] == 'y' else 90
        yaw = dirn + rng.uniform(-30, 30) + (90 if a in ('PatlamisAraba',) and FOOT[a]['fp'][1] - FOOT[a]['fp'][0] > FOOT[a]['fp'][3] - FOOT[a]['fp'][2] else 0)
        if a in ('Moloz_Yigini_Kucuk', 'Moloz_Tugla', 'Beton_Doseme_Parca'):
            yaw = rng.uniform(0, 360)
        try_place(a, x, y, yaw, 'Yol', pad=0.3, val=3, allow=(1, 5))

# checkpoints (sandbags, barriers, hedgehogs, wire) at the boulevard south entrance and at the broken bridge
for (cxp, cyp) in ((BX, 190), (BX, river_y(BX) - RIVER_W / 2 - 18), (600, river_y(600) - RIVER_W / 2 - 18)):
    for k, (dx, a, yaw) in enumerate([(-9, 'Beton_Bariyer', 90), (-5.5, 'Beton_Bariyer_Kirmizi', 90), (5.5, 'Beton_Bariyer', 90), (9, 'Beton_Bariyer_Kirik', 90),
                                      (-12, 'Kum_Torbasi_Mevzi', 0), (12, 'Kum_Torbasi_Mevzi', 180), (0, 'Tanksavar_Kirpi', 0)]):
        try_place(a, cxp + dx, cyp + (6 if a == 'Tanksavar_Kirpi' else 0), yaw, 'Kontrol_Noktasi', pad=0.0, val=3, allow=(1, 5))
    try_place('Dikenli_Tel', cxp - 4, cyp - 4, 0, 'Kontrol_Noktasi', pad=0, val=3, allow=(1, 5))

# alleys: dumpsters, barrels, rubble, burning barrels
for r in ALLEYS:
    t = r['a0'] + 8
    while t < r['a1'] - 8:
        a = rng.choice(['Cop_Konteyneri', 'Varil_Mavi', 'Varil_Yanan', 'Moloz_Yigini_Kucuk', 'Paletler', 'Ahsap_Kasalar'])
        try_place(a, r['c'] + rng.choice([-1, 1]) * 3.4, t, rng.uniform(0, 360), 'Merkez', pad=0.0, val=3)
        t += rng.uniform(14, 30)

# city park on one block (Cadde_5..6 west side, behind the hospital?) -> scattered trees in free merkez space
for k in range(260):
    x = rng.uniform(DIST['Merkez'][0], DIST['Merkez'][2]); y = rng.uniform(DIST['Merkez'][1], DIST['Merkez'][3])
    try_place(rng.choice(['Agac_1', 'Agac_2', 'Agac_3', 'Cali_1', 'Cali_2', 'Agac_Kuru']), x, y, rng.uniform(0, 360), 'Merkez', pad=1.5, val=3)

# ------------------------------------------------------------------ heightmap
hy, hx = np.mgrid[0:HRES, 0:HRES] * (MAP / (HRES - 1))


def fbm(shape, scales, seed):
    g = np.random.default_rng(seed)
    out = np.zeros(shape)
    for s, a in scales:
        n = int(MAP / s) + 3
        base = g.standard_normal((n, n))
        z = ndimage.zoom(base, shape[0] / n, order=3)[:shape[0], :shape[1]]
        out += a * z
    return out


noise = fbm((HRES, HRES), [(512, 14.0), (256, 7.0), (96, 2.5), (40, 0.8)], SEED)
edge = np.minimum.reduce([hx, hy, MAP - hx, MAP - hy])
hills = noise + 30.0 * np.clip(1 - edge / 260.0, 0, 1) ** 1.6      # rising border hills
flat_s = ndimage.zoom(ndimage.gaussian_filter(FLAT, 14), HRES / MAP, order=1)[:HRES, :HRES]
flat_s = np.clip(flat_s * 1.6, 0, 1)
H = H0 + (1 - flat_s) * np.maximum(hills, -4)
# river channel
dr = np.abs(hy - np.interp(hx, np.arange(MAP), ry))
bed = WATER - 4.5
H = np.where(dr < RIVER_W / 2 + 18, np.minimum(H, bed + (H0 - bed) * np.clip((dr - RIVER_W / 2 + 6) / 24, 0, 1) ** 1.3), H)
H = np.clip(H, 1, HSCALE - 1)
raw = np.round(H / HSCALE * 65535).astype('<u2')
os.makedirs(OUTD, exist_ok=True)
raw.tofile(f'{OUTD}/Arazi_Yukseklik_1025.raw')


def ground_h(x, y):
    i = min(HRES - 1, max(0, int(round(y / MAP * (HRES - 1))))); j = min(HRES - 1, max(0, int(round(x / MAP * (HRES - 1)))))
    return float(H[i, j])


# ------------------------------------------------------------------ forest (outside town, avoiding water/roads)
TREES = []
forest_mask = (flat_s < 0.35)
fy, fx = np.nonzero(forest_mask[::6, ::6])
cand = list(zip(fx * 6 * MAP / (HRES - 1), fy * 6 * MAP / (HRES - 1)))
rng.shuffle(cand)
dens = fbm((HRES, HRES), [(300, 1.0), (120, 0.6)], SEED + 5)
for x, y in cand:
    x += rng.uniform(-5, 5); y += rng.uniform(-5, 5)
    xi, yi = int(x), int(y)
    if not (5 < xi < MAP - 5 and 5 < yi < MAP - 5):
        continue
    if OCC[yi, xi] or dist_river[yi, xi] < RIVER_W / 2 + 4:
        continue
    d = dens[int(y / MAP * (HRES - 1)), int(x / MAP * (HRES - 1))]
    if d < -0.3:
        continue
    a = rng.choices(['Agac_1', 'Agac_2', 'Agac_3', 'Agac_Kuru', 'Cali_1', 'Cali_2'], [4, 4, 3, 1, 2, 2])[0]
    TREES.append(dict(asset=a, x=round(x, 1), y=round(y, 1), z=round(ground_h(x, y), 2), yaw=round(rng.uniform(0, 360)), s=round(rng.uniform(0.85, 1.2), 2)))
    OCC[max(0, yi - 1):yi + 2, max(0, xi - 1):xi + 2] = 3

# ------------------------------------------------------------------ splat (Cim, Toprak, Orman_Zemini, Moloz)
sy_, sx_ = np.mgrid[0:SRES, 0:SRES]
fl = ndimage.zoom(ndimage.gaussian_filter(FLAT, 6), SRES / MAP, order=1)[:SRES, :SRES]
occ_s = OCC[::2, ::2]
forest_s = ndimage.gaussian_filter((ndimage.zoom(forest_mask.astype(float), SRES / HRES, order=0)[:SRES, :SRES]), 3)
n2 = fbm((SRES, SRES), [(64, 1.0), (24, 0.5)], SEED + 9)
w_cim = np.clip(0.6 + 0.4 * n2, 0, 1) * (1 - fl) * (1 - forest_s) + 0.25 * fl * np.clip(n2, 0, 1)
w_orman = forest_s * (1 - fl)
w_toprak = 0.25 + 0.4 * np.clip(-n2, 0, 1) + 0.6 * (np.abs(sy_ * 2 - np.interp(sx_ * 2, np.arange(MAP), ry)) < RIVER_W / 2 + 14)
URB = np.zeros((MAP, MAP), np.float32)
for k in ('Merkez', 'Sanayi', 'Askeri_Us'):
    x0_, y0_, x1_, y1_ = [int(v) for v in DIST[k]]
    URB[y0_:y1_, x0_:x1_] = 1
URB = np.maximum(URB, (OCC == 5) | (OCC == 1))
urb = ndimage.zoom(ndimage.gaussian_filter(URB, 5), SRES / MAP, order=1)[:SRES, :SRES]
w_moloz = urb * (0.7 + 0.3 * np.clip(n2, 0, 1))
w_cim = w_cim + fl * (1 - urb) * 0.9
# uçak düşüş izi: gövdenin sürtündüğü yanık toprak ve moloz şeridi
_px = sx_ * (MAP / SRES); _py = sy_ * (MAP / SRES)
_rx, _ry = _px - cx, _py - cy
_along = _rx * CRASH_DIR[0] + _ry * CRASH_DIR[1]
_across = -_rx * CRASH_DIR[1] + _ry * CRASH_DIR[0]
_n3 = fbm((SRES, SRES), [(12, 1.0), (5, 0.6)], SEED + 31)
scar = np.exp(-(_across / (9 + 0.05 * np.clip(_along, 0, None))) ** 2) * (np.clip(_along + 25, 0, 1)) * np.clip((185 - _along) / 30, 0, 1)
scar = np.maximum(scar, np.exp(-((_rx ** 2 + _ry ** 2) / 30.0 ** 2)))
scar = np.clip(scar * (0.85 + 0.35 * _n3), 0, 1)
w_moloz = w_moloz + 1.4 * scar
w_toprak = w_toprak + 0.9 * scar
w_cim = w_cim * (1 - scar)
w_orman = w_orman * (1 - scar)
W = np.stack([w_cim, w_toprak, w_orman, w_moloz], -1).clip(0, None) + 1e-4
W /= W.sum(-1, keepdims=True)
Image.fromarray((W * 255).round().astype(np.uint8), 'RGBA').transpose(Image.FLIP_TOP_BOTTOM).save(f'{OUTD}/Arazi_Splat_1024.png')

# ------------------------------------------------------------------ spawn / gameplay points
SPAWN = dict(bot_devriye=[], zombi_bolge=[], arac=[], yagma_bolge=[], helikopter_pisti=[round(HELIPAD[0], 1), round(HELIPAD[1], 1)])
for r in ROADS:
    if r['kind'] in ('bulvar', 'cadde', 'sokak'):
        t = r['a0'] + 10
        while t < r['a1'] - 10:
            x, y = (r['c'], t) if r['axis'] == 'y' else (t, r['c'])
            SPAWN['bot_devriye'].append([round(x, 1), round(y, 1)])
            t += 45
for name, (x, y, rad) in dict(Hastane=(BX - 30, 1060, 60), Park=(BX + 120, 980, 70), Ara_Sokaklar=(BX - 92, 560, 90),
                               Sanayi=(1700, 600, 120), Dusus_Alani=(360, 1470, 80), Koy=(1000, 1880, 120), Mezarlik_Orman=(250, 1750, 90)).items():
    SPAWN['zombi_bolge'].append(dict(ad=name, pos=[x, y], yaricap=rad))
for kind, x, y, yaw in (('ZirhliArac', 1600, 1200, 90), ('ZirhliArac', 1780, 1380, 0), ('AskeriAraba', 1520 + 30, 260, 0), ('AskeriAraba', 560, 900, 0),
                         ('Kamyon', 1650, 450, 90), ('AskeriAraba', BX - 40, 1520, 0), ('Kamyon', 640, 1880, 90), ('Helikopter', HELIPAD[0], HELIPAD[1], 0)):
    SPAWN['arac'].append(dict(tur=kind, pos=[x, y], yaw=yaw))
for k, (x0_, y0_, x1_, y1_) in DIST.items():
    SPAWN['yagma_bolge'].append(dict(ad=k, rect=[x0_, y0_, x1_, y1_], kalite={'Askeri_Us': 3, 'Sanayi': 2, 'Merkez': 2, 'Dusus_Alani': 3}.get(k, 1)))

# ------------------------------------------------------------------ bridges
BRIDGES = [dict(ad='Kuzey_Koprusu_Yikik', x=BX, y=round(river_y(BX), 1), axis='y', length=RIVER_W + 36, width=14.0, yikik=True),
           dict(ad='Bati_Koprusu', x=600.0, y=round(river_y(600), 1), axis='y', length=RIVER_W + 36, width=12.0, yikik=False)]
for b in BRIDGES:
    mark((b['x'] - b['width'] / 2, b['y'] - b['length'] / 2, b['x'] + b['width'] / 2, b['y'] + b['length'] / 2), 1)

# ------------------------------------------------------------------ ground heights for placements
for p in PLACE:
    p['z'] = round(ground_h(p['x'], p['y']) + p.pop('ground', 0.0), 2)

# ------------------------------------------------------------------ minimap image (1 px = 1 m, north up)
img = Image.new('RGB', (MAP, MAP))
base = np.zeros((MAP, MAP, 3), np.float32)
Hf = ndimage.zoom(H, MAP / HRES, order=1)[:MAP, :MAP]
shade = np.clip(1.0 + (np.gradient(Hf, axis=1) - np.gradient(Hf, axis=0)) * 0.35, 0.6, 1.4)
Wm = ndimage.zoom(W, (MAP / SRES, MAP / SRES, 1), order=0)[:MAP, :MAP]
cols = np.array([[86, 104, 60], [112, 96, 72], [52, 70, 42], [118, 112, 100]], np.float32)
base = (Wm @ cols) * shade[..., None]
base[dist_river < RIVER_W / 2] = [44, 70, 86]
img = Image.fromarray(np.clip(base, 0, 255).astype(np.uint8)[::-1])
dr_ = ImageDraw.Draw(img)


def Y(y):
    return MAP - y


for r in ROADS:
    x0, y0, x1, y1 = road_rect(r)
    if r['side'] > 0:
        dr_.rectangle([x0, Y(y1), x1, Y(y0)], fill=(150, 146, 138))
    x0, y0, x1, y1 = road_rect(r, 'carriage')
    dr_.rectangle([x0, Y(y1), x1, Y(y0)], fill=(70, 70, 72) if r['kind'] != 'sokak' else (88, 86, 84))
    if r['kind'] == 'bulvar':
        dr_.rectangle([r['c'] - 2, Y(y1), r['c'] + 2, Y(y0)], fill=(80, 98, 60))
for b in BRIDGES:
    x0, y0 = b['x'] - b['width'] / 2, b['y'] - b['length'] / 2
    dr_.rectangle([x0, Y(y0 + b['length']), x0 + b['width'], Y(y0)], fill=(120, 116, 110))
    if b['yikik']:
        dr_.rectangle([x0, Y(b['y'] + 12), x0 + b['width'], Y(b['y'] - 12)], fill=(44, 70, 86))
for p in PLACE:
    if p['kind'] in ('bina', 'tripo') or p['asset'] == 'YikikBina':
        r = aabb(p['asset'], p['x'], p['y'], p['yaw'])
        c = (58, 54, 52) if FOOT[p['asset']]['cat'] not in ('harabe',) else (92, 80, 70)
        if p['asset'].startswith(('Depo', 'Fabrika')):
            c = (78, 82, 88)
        if p['asset'] in ('Ucak_Enkaz_1', 'Tank_Enkaz_1', 'Kamyon_Enkaz_1', 'Otobus_Enkaz_1'):
            c = (40, 36, 32)
        dr_.rectangle([r[0], Y(r[3]), r[2], Y(r[1])], fill=c, outline=(30, 28, 26))
for tr in TREES[::2]:
    dr_.ellipse([tr['x'] - 2.5, Y(tr['y']) - 2.5, tr['x'] + 2.5, Y(tr['y']) + 2.5], fill=(40, 58, 34))
os.makedirs(UI, exist_ok=True)
img.save(f'{UI}/Harita_Tam_2048.png')
lab = img.copy(); dl = ImageDraw.Draw(lab)
try:
    font = ImageFont.truetype('/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf', 34)
except Exception:
    font = ImageFont.load_default()
NAMES = dict(Merkez='MERKEZ', Sanayi='SANAYİ', Askeri_Us='ASKERİ ÜS', Banliyo='BANLİYÖ', Koy='KÖY', Dusus_Alani='DÜŞÜŞ ALANI')
for k, (x0, y0, x1, y1) in DIST.items():
    dl.text(((x0 + x1) / 2, Y((y0 + y1) / 2)), NAMES[k], fill=(240, 200, 90), font=font, anchor='mm', stroke_width=3, stroke_fill=(0, 0, 0))
dl.text((BX, Y(river_y(BX) + 70)), 'YIKIK KÖPRÜ', fill=(240, 120, 90), font=font, anchor='mm', stroke_width=3, stroke_fill=(0, 0, 0))
lab.save(f'{UI}/Harita_Tam_Etiketli_2048.png')
lab.resize((1024, 1024), Image.LANCZOS).save('/tmp/claude-0/s/063057783081/scratchpad/map/harita_onizleme.jpg', quality=88)

# ------------------------------------------------------------------ write layout JSON
counts = {}
for p in PLACE:
    counts[p['kind']] = counts.get(p['kind'], 0) + 1
layout = dict(
    surum=1, tohum=SEED, harita_m=MAP, hucre_m=CELL, zemin_yuksekligi=H0, su_seviyesi=WATER,
    arazi=dict(yukseklik_raw='Arazi_Yukseklik_1025.raw', cozunurluk=HRES, yukseklik_olcegi=HSCALE, bayt_sirasi='little-endian 16 bit',
               splat='Arazi_Splat_1024.png', katmanlar=['Cim', 'Toprak', 'Orman_Zemini', 'Moloz']),
    nehir=dict(genislik=RIVER_W, merkez=[[x, round(river_y(x), 1)] for x in range(0, MAP + 1, 32)]),
    yollar=[dict(id=r['id'], tur=r['kind'], eksen=r['axis'], c=r['c'], a0=round(r['a0'], 2), a1=round(r['a1'], 2), serit_yarim=r['half_carriage'],
                 toplam_yarim=r['half_total'], kaldirim=r['side'], refuj=r['median'], doku=r['tex']) for r in ROADS],
    kavsaklar=[dict(pos=list(I['pos']), yollar=I['roads'], yaya_gecidi=I['cross']) for I in INTER],
    kopruler=BRIDGES,
    bolgeler={k: list(v) for k, v in DIST.items()},
    yerlesimler=PLACE,
    agaclar=TREES,
    noktalar=SPAWN,
)
json.dump(layout, open(f'{OUTD}/_harita_duzeni.json', 'w'), ensure_ascii=False)
print('roads', len(ROADS), 'inters', len(INTER), 'placements', len(PLACE), counts, 'trees', len(TREES))
used = {}
for p in PLACE:
    used[p['asset']] = used.get(p['asset'], 0) + 1
print(sorted(used.items(), key=lambda q: -q[1]))
print('H range', H.min().round(1), H.max().round(1))

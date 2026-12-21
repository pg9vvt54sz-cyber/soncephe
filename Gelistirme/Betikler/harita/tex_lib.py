# SON CEPHE - procedural tileable PBR texture library for the map
# Output: <out>/<Name>_BaseColor.(jpg|png), <Name>_Normal.png, <Name>_MetallicSmoothness.png + _map_materials.json
import json, os, sys, math
import numpy as np
from scipy import ndimage
from PIL import Image

N = 1024


def R(seed):
    return np.random.default_rng(seed)


# ------------------------------------------------------------------ noise
def vnoise(cells, seed, n=N):
    r = R(seed).random((cells, cells))
    z = n / cells
    out = ndimage.zoom(r, z, order=3, mode='grid-wrap', grid_mode=True)
    return out[:n, :n]


def fbm(base, octaves, seed, pers=0.5, n=N):
    acc = np.zeros((n, n)); amp = 1.0; tot = 0.0
    for i in range(octaves):
        c = base * (2 ** i)
        if c > n:
            break
        acc += vnoise(c, seed + i * 101, n) * amp
        tot += amp; amp *= pers
    acc /= tot
    return norm(acc)


def norm(a):
    lo, hi = np.percentile(a, 0.5), np.percentile(a, 99.5)
    return np.clip((a - lo) / max(hi - lo, 1e-6), 0, 1)


def blur(a, s):
    return ndimage.gaussian_filter(a, s, mode='wrap')


def worley(cells, seed, n=N, jitter=1.0):
    """periodic F1, F2 and cell id"""
    rg = R(seed)
    pts = rg.random((cells, cells, 2)) * jitter + (1 - jitter) * 0.5
    ys, xs = np.mgrid[0:n, 0:n] * (cells / n)
    cx = np.floor(xs).astype(int); cy = np.floor(ys).astype(int)
    f1 = np.full((n, n), 9.0); f2 = np.full((n, n), 9.0); idd = np.zeros((n, n), int)
    for dy in (-1, 0, 1):
        for dx in (-1, 0, 1):
            gx = cx + dx; gy = cy + dy
            p = pts[gy % cells, gx % cells]
            px = gx + p[..., 0]; py = gy + p[..., 1]
            d = np.sqrt((px - xs) ** 2 + (py - ys) ** 2)
            cid = (gy % cells) * cells + (gx % cells)
            m1 = d < f1
            f2 = np.where(m1, f1, np.minimum(f2, d))
            idd = np.where(m1, cid, idd)
            f1 = np.where(m1, d, f1)
    return f1, f2, idd


def warp(arrs, seed, amp, n=N, base=6, stretch=(1.0, 1.0)):
    """sample periodic arrays at domain-warped coordinates (wrap)"""
    wx = (fbm(base, 4, seed, n=n) - 0.5) * amp * n
    wy = (fbm(base, 4, seed + 1, n=n) - 0.5) * amp * n
    ys, xs = np.mgrid[0:n, 0:n].astype(float)
    cy = (ys * stretch[1] + wy) % n; cx = (xs * stretch[0] + wx) % n
    return [ndimage.map_coordinates(a, [cy, cx], order=1, mode='grid-wrap') for a in arrs]


def cracks(cells, seed, width=0.035, coverage=0.55, n=N):
    f1, f2, _ = worley(cells, seed, n)
    f1, f2 = warp([f1, f2], seed + 3, 0.09, n)
    fine1, fine2, _ = worley(cells * 3, seed + 5, n)
    fine1, fine2 = warp([fine1, fine2], seed + 6, 0.05, n)
    edge = np.minimum(f2 - f1, (fine2 - fine1) * 3.0 + 0.25 * (fbm(6, 3, seed + 8, n=n) > 0.6))
    wn = 0.5 + fbm(8, 4, seed + 7, n=n)
    c = np.clip(1 - edge / (width * wn), 0, 1)
    mask = np.clip((fbm(4, 4, seed + 13, n=n) - (1 - coverage)) * 6, 0, 1)
    c = c * mask
    # thin & jagged
    jag = fbm(64, 2, seed + 17, n=n)
    return np.clip(c * (0.6 + 0.8 * jag), 0, 1)


def lerp(a, b, t):
    t = np.asarray(t)[..., None] if np.ndim(t) == 2 else t
    return a + (b - a) * t


def col(*rgb):
    return np.array(rgb, float) / 255.0


def normal_from_height(h, strength):
    gx = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) * 0.5
    gy = (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * 0.5
    nx = -gx * strength; ny = gy * strength  # image y down -> OpenGL +Y up
    nz = np.ones_like(h)
    l = np.sqrt(nx * nx + ny * ny + nz * nz)
    return np.stack([nx / l, ny / l, nz / l], -1)


# ------------------------------------------------------------------ save
REG = {}


def save(out, name, albedo, height, nstrength, smooth, metal=None, tile_m=2.0, alpha=None,
         tint=(1, 1, 1), kind='opaque', notes=''):
    os.makedirs(out, exist_ok=True)
    a = np.clip(albedo, 0, 1)
    if alpha is not None:
        im = Image.fromarray((np.dstack([a, np.clip(alpha, 0, 1)[..., None]]) * 255).astype(np.uint8), 'RGBA')
        bc = f'{name}_BaseColor.png'
        im.save(os.path.join(out, bc), optimize=True)
    else:
        bc = f'{name}_BaseColor.jpg'
        Image.fromarray((a * 255).astype(np.uint8), 'RGB').save(os.path.join(out, bc), quality=92)
    nm = normal_from_height(height, nstrength)
    Image.fromarray(((nm * 0.5 + 0.5) * 255).astype(np.uint8), 'RGB').save(os.path.join(out, f'{name}_Normal.png'), optimize=True)
    m = np.zeros_like(smooth) if metal is None else metal
    ms = np.dstack([m, m, m, np.clip(smooth, 0, 1)])
    Image.fromarray((ms * 255).astype(np.uint8), 'RGBA').save(os.path.join(out, f'{name}_MetallicSmoothness.png'), optimize=True)
    REG[name] = {'baseColor': bc, 'normal': f'{name}_Normal.png', 'ms': f'{name}_MetallicSmoothness.png',
                 'tile_m': tile_m, 'tint': list(tint), 'kind': kind, 'notes': notes}
    # shaded preview tile
    L = np.array([-0.45, 0.55, 0.7]); L /= np.linalg.norm(L)
    sh = np.clip((nm @ L), 0, 1)
    pv = np.clip(a * (0.35 + 0.85 * sh[..., None]), 0, 1)
    if alpha is not None:
        bg = np.full_like(pv, 0.5)
        pv = lerp(bg, pv, alpha)
    REG[name]['_preview'] = (pv * 255).astype(np.uint8)


# ------------------------------------------------------------------ materials
def asphalt_base(seed, wear=0.5):
    big = fbm(3, 5, seed)
    mid = fbm(24, 4, seed + 1)
    agg = vnoise(512, seed + 2)
    agg2 = vnoise(256, seed + 3)
    stones = np.clip((agg - 0.62) * 6, 0, 1) * (agg2 > 0.45)
    g = 0.14 + 0.05 * big + 0.03 * mid + 0.12 * stones
    a = np.dstack([g, g * 0.99, g * 0.975])
    # patches (repairs) – darker, smoother
    f1, f2, idd = worley(5, seed + 4, jitter=0.6)
    f1 = warp([f1], seed + 11, 0.12)[0]
    rnd = R(seed + 5).random(25)[idd]
    patch = (rnd < 0.18) & (f1 < 0.3)
    patch = blur(patch.astype(float), 1.5) * 0.7
    a = lerp(a, a * 0.72, patch)
    # oil stains
    oil = np.clip((fbm(6, 5, seed + 6) - 0.72) * 5, 0, 1)
    a = lerp(a, a * 0.55, oil * 0.8)
    # dust
    dust = fbm(5, 5, seed + 8)
    a = lerp(a, col(118, 110, 98), np.clip((dust - 0.55) * 1.6, 0, 1) * 0.35 * wear)
    cr = cracks(6, seed + 9, 0.025, 0.45)
    a = lerp(a, col(18, 17, 16), cr * 0.9)
    h = 0.35 * mid + 0.25 * stones + 0.2 * agg - 0.9 * cr - 0.15 * patch
    sm = 0.12 + 0.12 * oil + 0.05 * patch - 0.05 * stones
    return a, h, sm


def tex_asphalt(out):
    a, h, sm = asphalt_base(10)
    save(out, 'Asfalt', a, h, 2.5, sm, tile_m=6.0, notes='yol, kavşak, otopark')


def tex_road(out, name, lanes, width_m, center='solid', seed=20):
    """road strip texture: U across full road width, V along road (tile = width_m along)"""
    a, h, sm = asphalt_base(seed)
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * width_m          # metres across
    v = ys / N * width_m          # metres along
    paint = np.zeros((N, N))
    lw = 0.12

    def line(pos, dashed, w=lw):
        m = np.abs(u - pos) < w / 2
        if dashed:
            m &= (v % 7.0) < 3.0
        return m
    lane_w = width_m / lanes
    for i in range(1, lanes):
        pos = i * lane_w
        if i == lanes // 2:
            if center == 'solid':
                paint = np.maximum(paint, line(pos - 0.1, False)); paint = np.maximum(paint, line(pos + 0.1, False))
            else:
                paint = np.maximum(paint, line(pos, True))
        else:
            paint = np.maximum(paint, line(pos, True))
    # edge lines
    paint = np.maximum(paint, line(0.35, False)); paint = np.maximum(paint, line(width_m - 0.35, False))
    wear = fbm(16, 5, seed + 30)
    paint = paint * np.clip((wear - 0.2) * 2.4, 0, 1) * np.clip((vnoise(128, seed + 31) - 0.1) * 6, 0, 1)
    paint = blur(paint, 0.6)
    a = lerp(a, col(205, 203, 192), paint * 0.85)
    sm = sm + paint * 0.1
    h = h + paint * 0.15
    save(out, name, a, h, 2.5, sm, tile_m=width_m, notes=f'{lanes} şeritli yol, U=enine')


def tex_crosswalk(out):
    a, h, sm = asphalt_base(40)
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * 4.0  # 4 m deep crossing, stripes across 4 m length along V (8 m tile)
    v = ys / N * 4.0
    stripe = ((u % 1.0) < 0.5) & (v > 0.4) & (v < 3.6)
    wear = fbm(12, 5, 41)
    paint = stripe * np.clip((wear - 0.15) * 2.5, 0, 1) * np.clip((vnoise(128, 42) - 0.08) * 6, 0, 1)
    paint = blur(paint.astype(float), 0.7)
    a = lerp(a, col(210, 208, 198), paint * 0.88)
    save(out, 'Yol_YayaGecidi', a, h + paint * 0.15, 2.5, sm + paint * 0.1, tile_m=4.0, notes='yaya geçidi şeritleri')


def tex_pavers(out):
    s = 0.5; tile = 2.0; per = int(tile / s)
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * tile; v = ys / N * tile
    fu = (u % s) / s; fv = (v % s) / s
    iu = (u // s).astype(int); iv = (v // s).astype(int)
    sid = iv * per + iu
    rg = R(50)
    tone = rg.random(per * per)[sid]
    tilt = (rg.random((per * per, 2)) - 0.5)[sid]
    gap = np.minimum(np.minimum(fu, 1 - fu), np.minimum(fv, 1 - fv)) * s
    groove = np.clip(1 - gap / 0.012, 0, 1)
    edge = np.clip(1 - gap / 0.03, 0, 1)
    n1 = fbm(16, 5, 51)
    base = col(150, 146, 138) * (0.82 + 0.2 * tone[..., None]) * (0.9 + 0.15 * n1[..., None])
    dirt = fbm(6, 5, 52)
    base = lerp(base, col(92, 84, 72), np.clip((dirt - 0.5) * 1.5, 0, 1) * 0.6)
    base = lerp(base, col(45, 42, 38), groove * 0.85)
    moss = np.clip((fbm(10, 4, 53) - 0.6) * 3, 0, 1) * groove
    base = lerp(base, col(70, 82, 46), moss * 0.7)
    cr = cracks(6, 54, 0.02, 0.35)
    base = lerp(base, col(40, 38, 35), cr * 0.85)
    h = 0.6 - 0.7 * groove - 0.15 * edge + 0.08 * (tilt[..., 0] * (fu - 0.5) + tilt[..., 1] * (fv - 0.5)) + 0.15 * n1 - 0.6 * cr
    sm = 0.2 + 0.05 * tone - 0.1 * groove
    save(out, 'Kaldirim', base, h, 4.0, sm, tile_m=tile, notes='kaldırım taşı 50 cm')


def tex_concrete(out):
    n1 = fbm(4, 6, 60); n2 = fbm(32, 4, 61); fine = vnoise(512, 62)
    a = col(152, 150, 145)[None, None] * (0.85 + 0.15 * n1[..., None] + 0.05 * n2[..., None])
    # formwork joints every 1.0 x 2.0 m (tile 4 m)
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * 4.0; v = ys / N * 4.0
    jo = (np.abs((u % 2.0) - 1.0) > 0.992) | (np.abs((v % 1.0) - 0.5) > 0.4975)
    jo = blur(jo.astype(float), 0.8)
    stains = np.clip((fbm(5, 6, 63) - 0.55) * 2, 0, 1)
    streak = blur(np.clip((vnoise(64, 64) - 0.55) * 3, 0, 1), (18, 0.8))  # vertical streaks
    a = lerp(a, col(88, 84, 78), np.clip(stains * 0.5 + streak * 0.5, 0, 1) * 0.6)
    a = lerp(a, a * 0.65, jo)
    pores = np.clip((fine - 0.86) * 8, 0, 1)
    a = lerp(a, a * 0.6, pores * 0.6)
    cr = cracks(4, 65, 0.016, 0.3)
    a = lerp(a, col(50, 48, 46), cr * 0.8)
    h = 0.3 * n2 + 0.1 * fine - 0.5 * pores - 0.6 * cr - 0.4 * jo
    sm = 0.22 - 0.06 * stains
    save(out, 'Beton', a, h, 2.5, sm, tile_m=4.0, notes='beton duvar/zemin')


def tex_plaster(out):
    """neutral light plaster; materials tint it (Sıva_Bej, Sıva_Gri ...)"""
    n1 = fbm(3, 6, 70); n2 = fbm(24, 5, 71); fine = vnoise(512, 72)
    a = col(222, 218, 210)[None, None] * (0.86 + 0.1 * n1[..., None] + 0.06 * n2[..., None] + 0.03 * fine[..., None])
    # dirt streaks from top (vertical)
    st = blur(np.clip((vnoise(48, 73) - 0.45) * 2.5, 0, 1), (40, 1.2)) * (0.5 + 0.5 * fbm(4, 4, 74))
    a = lerp(a, col(110, 100, 88), st * 0.45)
    grime = np.clip((fbm(5, 6, 75) - 0.5) * 1.8, 0, 1)
    a = lerp(a, col(120, 112, 100), grime * 0.35)
    # chipped plaster exposing brick/concrete
    chip = fbm(6, 6, 76)
    hole = np.clip((chip - 0.80) * 12, 0, 1)
    rim = np.clip((chip - 0.775) * 12, 0, 1) - hole
    bricks = brick_pattern(2.0, seed=77)[0]
    a = lerp(a, bricks * 0.9, hole)
    a = lerp(a, a * 0.75, np.clip(rim, 0, 1) * 0.8)
    cr = cracks(4, 78, 0.018, 0.35)
    a = lerp(a, col(70, 64, 58), cr * 0.75)
    h = 0.6 + 0.15 * n2 + 0.08 * fine - 0.5 * hole - 0.5 * cr
    sm = 0.15 + 0.03 * n1
    save(out, 'Siva', a, h, 3.0, sm, tile_m=3.0, notes='açık sıva; renkler malzeme tonuyla verilir')


def brick_pattern(tile, seed=80, bw=0.25, bh=0.0769, mortar=0.011):
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * tile; v = ys / N * tile
    row = (v // bh).astype(int)
    uo = u + (row % 2) * bw * 0.5
    col_i = (uo // bw).astype(int)
    fu = (uo % bw); fv = (v % bh)
    rows = int(round(tile / bh)); cols = int(round(tile / bw)) + 1
    bid = (row % rows) * cols + (col_i % (cols - 1))
    rg = R(seed)
    tone = rg.random(rows * cols)[bid]
    tone2 = rg.random(rows * cols)[bid]
    d = np.minimum(np.minimum(fu, bw - fu), np.minimum(fv, bh - fv))
    mort = np.clip(1 - (d - mortar * 0.5) / 0.004, 0, 1)
    edge = np.clip(1 - d / 0.012, 0, 1)
    n = fbm(32, 4, seed + 1)
    base = lerp(col(128, 58, 40)[None, None] * np.ones((N, N, 1)), col(160, 92, 62)[None, None] * np.ones((N, N, 1)), tone)
    base = lerp(base, col(95, 50, 38), (tone2 > 0.85) * 0.7)
    base = base * (0.85 + 0.25 * n[..., None])
    base = lerp(base, col(150, 142, 128), mort)
    h = 0.7 - 0.9 * mort - 0.2 * edge * (1 - mort) + 0.1 * n
    return base, h, mort


def tex_brick(out):
    base, h, mort = brick_pattern(2.0, 80)
    soot = np.clip((fbm(4, 6, 85) - 0.55) * 1.8, 0, 1)
    base = lerp(base, col(40, 34, 30), soot * 0.55)
    st = blur(np.clip((vnoise(40, 86) - 0.5) * 2.5, 0, 1), (35, 1.0))
    base = lerp(base, col(150, 140, 125), st * 0.25)
    cr = cracks(5, 87, 0.02, 0.3)
    base = lerp(base, col(40, 30, 26), cr * 0.7)
    save(out, 'Tugla', base, h - 0.4 * cr, 4.0, 0.12 + 0.05 * mort, tile_m=2.0, notes='kırmızı tuğla')


def tex_roof(out):
    n1 = fbm(4, 6, 90); grav = vnoise(512, 91); grav2 = vnoise(256, 92)
    a = col(62, 60, 58)[None, None] * (0.8 + 0.3 * n1[..., None]) + 0.12 * np.clip((grav - 0.6) * 4, 0, 1)[..., None]
    puddle = np.clip((fbm(3, 5, 93) - 0.68) * 5, 0, 1)
    a = lerp(a, a * 0.6, puddle * 0.7)
    moss = np.clip((fbm(8, 5, 94) - 0.62) * 3, 0, 1)
    a = lerp(a, col(68, 72, 44), moss * 0.5)
    h = 0.3 * grav + 0.2 * grav2 + 0.2 * n1
    save(out, 'Cati', a, h, 3.0, 0.15 + 0.5 * puddle, tile_m=4.0, notes='düz çatı bitüm/çakıl')


def tex_rooftile(out):
    tile = 2.0; tw = 0.22; th = 0.18
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * tile; v = ys / N * tile
    row = (v // th).astype(int)
    uo = u + (row % 2) * tw * 0.5
    fu = (uo % tw) / tw; fv = (v % th) / th
    rows = int(round(tile / th)); cols = int(round(tile / tw))
    bid = (row % max(rows, 1)) * (cols + 1) + ((uo // tw).astype(int) % max(cols, 1))
    tone = R(100).random((rows + 1) * (cols + 2))[bid]
    curve = np.sin(fu * np.pi)  # barrel
    overlap = np.clip((fv - 0.82) / 0.18, 0, 1)
    h = 0.5 * curve - 0.6 * overlap + 0.1 * fbm(32, 3, 101)
    base = lerp(col(150, 68, 42)[None, None] * np.ones((N, N, 1)), col(178, 92, 58)[None, None] * np.ones((N, N, 1)), tone)
    base = base * (0.75 + 0.3 * curve[..., None]) * (1 - 0.4 * overlap[..., None])
    dirt = np.clip((fbm(5, 5, 102) - 0.45) * 1.6, 0, 1)
    base = lerp(base, col(70, 60, 50), dirt * 0.45)
    moss = np.clip((fbm(9, 5, 103) - 0.6) * 3, 0, 1)
    base = lerp(base, col(80, 86, 50), moss * 0.4)
    save(out, 'Kiremit', base, h, 5.0, 0.25 - 0.1 * dirt, tile_m=tile, notes='kiremit çatı')


def tex_corrugated(out):
    tile = 2.0
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * tile
    per = tile / 26.0
    wave = 0.5 + 0.5 * np.sin(u / per * 2 * np.pi)
    paint = col(96, 112, 118)
    n1 = fbm(4, 6, 110)
    rust = np.clip((fbm(6, 6, 111) - 0.5) * 2.4 + 0.25 * blur(np.clip((vnoise(32, 112) - 0.5) * 3, 0, 1), (60, 1)), 0, 1)
    rust_c = lerp(col(110, 52, 24)[None, None] * np.ones((N, N, 1)), col(150, 82, 38)[None, None] * np.ones((N, N, 1)), fbm(32, 4, 113))
    a = paint * (0.75 + 0.3 * n1[..., None])
    a = lerp(a, rust_c, rust)
    holes = np.clip((fbm(10, 5, 114) - 0.93) * 25, 0, 1)
    a = lerp(a, col(15, 12, 10), holes)
    h = wave + 0.1 * fbm(64, 3, 115) * rust - holes
    metal = 0.75 * (1 - rust)
    sm = 0.45 * (1 - rust) + 0.1
    save(out, 'Metal_Oluklu', a, h, 6.0, sm, metal=metal, tile_m=tile, notes='paslı oluklu sac')


def tex_paintedmetal(out):
    n1 = fbm(4, 6, 120)
    chip = fbm(12, 6, 121)
    bare = np.clip((chip - 0.72) * 10, 0, 1)
    rust = np.clip((fbm(8, 6, 122) - 0.55) * 3, 0, 1) * np.clip(bare + 0.3, 0, 1)
    a = col(200, 200, 196)[None, None] * (0.85 + 0.15 * n1[..., None])   # neutral, tinted per material
    a = lerp(a, col(120, 118, 115), bare)
    a = lerp(a, col(118, 60, 30), rust)
    dirt = np.clip((fbm(5, 5, 123) - 0.5) * 1.6, 0, 1)
    a = lerp(a, col(90, 82, 70), dirt * 0.4)
    h = 0.5 - 0.3 * bare + 0.1 * rust * fbm(64, 2, 124)
    metal = np.clip(bare * 0.9 * (1 - rust), 0, 1)
    sm = 0.35 + 0.2 * bare - 0.25 * rust
    save(out, 'Metal_Boyali', a, h, 3.0, sm, metal=metal, tile_m=1.5, notes='boyalı metal, renk tonla')


def tex_burnt(out):
    n1 = fbm(4, 6, 130); n2 = fbm(24, 5, 131)
    soot = col(28, 24, 22)
    rust = lerp(col(90, 40, 20)[None, None] * np.ones((N, N, 1)), col(140, 70, 35)[None, None] * np.ones((N, N, 1)), n2)
    ash = col(120, 116, 110)
    t = np.clip((n1 - 0.35) * 2, 0, 1)
    a = lerp(np.ones((N, N, 3)) * soot, rust, t)
    a = lerp(a, ash, np.clip((fbm(8, 5, 132) - 0.7) * 4, 0, 1) * 0.6)
    flakes = np.clip((vnoise(256, 133) - 0.7) * 5, 0, 1)
    h = 0.4 * n2 + 0.3 * flakes
    save(out, 'Yanik_Metal', a, h, 3.0, 0.15 + 0.1 * t, metal=0.3 * t, tile_m=2.0, notes='yanmış araç')


def tex_woodfloor(out):
    tile = 2.0; pw = 0.14
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * tile; v = ys / N * tile
    col_i = (u // pw).astype(int)
    rg = R(140)
    offs = rg.random(64) * 2.0
    lens = 0.9 + rg.random(64) * 0.8
    vv = (v + offs[col_i % 64]) % tile
    seg = (vv // lens[col_i % 64]).astype(int)
    pid = col_i * 17 + seg
    tone = R(141).random(4096)[pid % 4096]
    fu = (u % pw) / pw
    fv = (vv % lens[col_i % 64]) / lens[col_i % 64]
    gap = np.clip(1 - np.minimum(fu, 1 - fu) * pw / 0.003, 0, 1)
    gap = np.maximum(gap, np.clip(1 - np.minimum(fv, 1 - fv) * lens[col_i % 64] / 0.003, 0, 1))
    grain = ndimage.zoom(R(142).random((N // 64, 16)), (64, N // 16), order=3, mode='grid-wrap', grid_mode=True)[:N, :N]
    grain = norm(grain + 0.3 * vnoise(256, 143))
    base = lerp(col(120, 78, 46)[None, None] * np.ones((N, N, 1)), col(160, 112, 70)[None, None] * np.ones((N, N, 1)), tone)
    base = base * (0.8 + 0.3 * grain[..., None])
    dirt = np.clip((fbm(4, 5, 144) - 0.45) * 1.6, 0, 1)
    base = lerp(base, col(80, 66, 52), dirt * 0.5)
    base = lerp(base, col(30, 22, 16), gap)
    h = 0.6 - 0.8 * gap + 0.08 * grain
    save(out, 'Ahsap_Zemin', base, h, 3.0, 0.3 - 0.15 * dirt, tile_m=tile, notes='parke')


def tex_tiles(out):
    tile = 1.2; ts = 0.3
    ys, xs = np.mgrid[0:N, 0:N]
    u = xs / N * tile; v = ys / N * tile
    fu = (u % ts); fv = (v % ts)
    d = np.minimum(np.minimum(fu, ts - fu), np.minimum(fv, ts - fv))
    grout = np.clip(1 - (d - 0.002) / 0.002, 0, 1)
    tid = (v // ts).astype(int) * 8 + (u // ts).astype(int)
    tone = R(150).random(64)[tid % 64]
    base = col(205, 205, 200)[None, None] * (0.9 + 0.1 * tone[..., None])
    dirt = np.clip((fbm(4, 6, 151) - 0.45) * 1.5, 0, 1)
    base = lerp(base, col(120, 112, 98), dirt * 0.45)
    base = lerp(base, col(90, 86, 80), grout)
    cr = cracks(5, 152, 0.012, 0.25)
    base = lerp(base, col(60, 58, 55), cr * 0.8)
    h = 0.6 - 0.7 * grout - 0.5 * cr
    save(out, 'Fayans', base, h, 3.0, 0.6 - 0.4 * dirt - 0.3 * grout, tile_m=tile, notes='seramik karo (mutfak, banyo, hastane)')


def tex_wallpaint(out):
    n1 = fbm(3, 6, 160)
    a = col(214, 210, 200)[None, None] * (0.9 + 0.1 * n1[..., None])
    peel = fbm(7, 6, 161)
    bare = np.clip((peel - 0.74) * 10, 0, 1)
    rim = np.clip((peel - 0.72) * 10, 0, 1) - bare
    a = lerp(a, col(150, 140, 125), bare)
    a = lerp(a, a * 0.8, np.clip(rim, 0, 1))
    damp = np.clip((fbm(4, 5, 162) - 0.6) * 2, 0, 1) * blur(np.clip((vnoise(16, 163) - 0.3), 0, 1), (30, 2))
    a = lerp(a, col(140, 126, 96), np.clip(damp * 1.5, 0, 1) * 0.5)
    soot = np.clip((fbm(5, 5, 164) - 0.7) * 2.5, 0, 1)
    a = lerp(a, col(50, 46, 42), soot * 0.4)
    cr = cracks(3, 165, 0.012, 0.25)
    a = lerp(a, col(90, 84, 76), cr * 0.6)
    h = 0.5 + 0.2 * rim - 0.2 * bare - 0.4 * cr
    save(out, 'Ic_Duvar', a, h, 3.0, 0.2, tile_m=3.0, notes='iç duvar boyası (tonlanır)')


def tex_wood(out):
    grain = ndimage.zoom(R(170).random((N // 32, 8)), (32, N // 8), order=3, mode='grid-wrap', grid_mode=True)[:N, :N]
    rings = 0.5 + 0.5 * np.sin((grain * 18 + vnoise(16, 171) * 4) * np.pi)
    a = lerp(col(105, 70, 42)[None, None] * np.ones((N, N, 1)), col(150, 106, 66)[None, None] * np.ones((N, N, 1)), rings * 0.7 + 0.3 * grain)
    dirt = np.clip((fbm(5, 5, 172) - 0.5) * 1.5, 0, 1)
    a = lerp(a, col(70, 58, 46), dirt * 0.4)
    save(out, 'Ahsap', a, 0.3 * rings + 0.2 * grain, 2.0, 0.28 - 0.1 * dirt, tile_m=1.0, notes='mobilya, kapı, kasa')


def tex_fabric(out):
    ys, xs = np.mgrid[0:N, 0:N]
    weave = 0.5 + 0.25 * np.sin(xs / N * 2 * np.pi * 160) + 0.25 * np.sin(ys / N * 2 * np.pi * 160)
    n1 = fbm(4, 6, 180)
    a = col(190, 186, 178)[None, None] * (0.8 + 0.15 * n1[..., None] + 0.05 * weave[..., None])
    stain = np.clip((fbm(6, 5, 181) - 0.62) * 3, 0, 1)
    a = lerp(a, col(110, 96, 80), stain * 0.5)
    save(out, 'Kumas', a, 0.3 * weave + 0.2 * n1, 1.5, 0.08, tile_m=1.0, notes='kanepe, yatak, perde (tonlanır)')


def tex_ground(out, name, c1, c2, seed, stones=0.0, leaves=0.0, grass=0.0, tile=5.0, notes=''):
    n1 = fbm(3, 6, seed); n2 = fbm(32, 4, seed + 1); fine = vnoise(512, seed + 2)
    a = lerp(np.ones((N, N, 3)) * col(*c1), np.ones((N, N, 3)) * col(*c2), np.clip(n1 * 0.7 + n2 * 0.3, 0, 1))
    h = 0.4 * n2 + 0.1 * fine
    if stones:
        f1, f2, idd = worley(40, seed + 3)
        st = np.clip((0.32 - f1) * 6, 0, 1) * (R(seed + 4).random(1600)[idd] < stones)
        st_c = (0.45 + 0.3 * R(seed + 5).random(1600)[idd])[..., None] * col(200, 195, 185)
        a = lerp(a, st_c, np.clip(st * 2, 0, 1))
        h = h + 0.8 * st
    if leaves:
        f1, f2, idd = worley(70, seed + 6)
        lf = np.clip((0.4 - f1) * 4, 0, 1) * (R(seed + 7).random(4900)[idd] < leaves)
        lc = lerp(np.ones((N, N, 3)) * col(92, 62, 30), np.ones((N, N, 3)) * col(140, 104, 50), R(seed + 8).random(4900)[idd])
        a = lerp(a, lc, lf)
        h = h + 0.3 * lf
    if grass:
        bl = np.clip((blur(vnoise(512, seed + 9), (2.5, 0.3)) - 0.5) * 4, 0, 1)
        gm = np.clip((fbm(6, 5, seed + 10) - (1 - grass)) * 3, 0, 1)
        gc = lerp(np.ones((N, N, 3)) * col(70, 86, 36), np.ones((N, N, 3)) * col(118, 128, 60), fbm(16, 4, seed + 11))
        a = lerp(a, gc, np.clip(gm * (0.4 + 0.6 * bl), 0, 1))
        h = h + 0.3 * bl * gm
    save(out, name, a, h, 3.0, 0.12 + 0.05 * n2, tile_m=tile, notes=notes)


def tex_rubble(out):
    h = np.zeros((N, N)); base = np.zeros((N, N, 3)); cover = np.zeros((N, N))
    for li, (cells, sd) in enumerate(((10, 190), (22, 195), (48, 199))):
        f1, f2, idd = worley(cells, sd)
        f1, f2 = warp([f1, f2], sd + 1, 0.04)
        tone = R(sd + 2).random(cells * cells)[idd]
        present = R(sd + 3).random(cells * cells)[idd] < (0.55 + 0.15 * li)
        chunk = np.clip(1 - f1 * 1.6, 0, 1) ** 0.7 * np.clip((f2 - f1) * 5, 0, 1)
        top = present & (chunk > 0.05) & (chunk * (1.0 - 0.25 * li) + 0.02 > h)
        brick = R(sd + 4).random(cells * cells)[idd] < 0.18
        c = lerp(np.ones((N, N, 3)) * col(118, 114, 106), np.ones((N, N, 3)) * col(178, 172, 160), tone)
        c = lerp(c, col(136, 78, 58) * (0.8 + 0.3 * tone[..., None]), brick * 0.9)
        c = c * (0.5 + 0.5 * chunk[..., None])
        base = np.where(top[..., None], c, base)
        h = np.where(top, chunk * (1.0 - 0.25 * li), h)
        cover = np.maximum(cover, top.astype(float))
    gap = col(52, 48, 44) * (0.7 + 0.3 * fbm(16, 3, 197)[..., None])
    base = np.where(cover[..., None] > 0, base, gap)
    dust = fbm(5, 5, 193)
    base = lerp(base, col(150, 142, 128), np.clip(dust - 0.3, 0, 1) * 0.55)
    h = h + 0.08 * fbm(64, 3, 194)
    save(out, 'Moloz', base, h, 6.0, 0.12, tile_m=3.0, notes='moloz, kırık beton')


def tex_sandbag(out):
    ys, xs = np.mgrid[0:N, 0:N]
    weave = 0.5 + 0.25 * np.sin(xs / N * 2 * np.pi * 220) * np.sin(ys / N * 2 * np.pi * 220)
    n1 = fbm(6, 6, 200)
    a = col(150, 132, 96)[None, None] * (0.75 + 0.3 * n1[..., None] + 0.08 * weave[..., None])
    dirt = np.clip((fbm(4, 5, 201) - 0.45) * 2, 0, 1)
    a = lerp(a, col(96, 80, 58), dirt * 0.5)
    save(out, 'Cuval', a, 0.4 * weave + 0.4 * n1, 2.0, 0.08, tile_m=1.0, notes='kum torbası, branda')


def tex_bark(out):
    f1, f2, idd = worley(10, 211)
    f1, f2 = warp([f1, f2], 212, 0.05, stretch=(1.0, 0.25))
    groove = np.clip(1 - (f2 - f1) * 5, 0, 1)
    fib = ndimage.zoom(R(213).random((8, 128)), (N // 8, N // 128), order=3, mode='grid-wrap', grid_mode=True)[:N, :N]
    h = norm(0.7 * (1 - groove) + 0.3 * fib)
    a = lerp(np.ones((N, N, 3)) * col(40, 33, 27), np.ones((N, N, 3)) * col(112, 100, 86), h)
    moss = np.clip((fbm(6, 5, 214) - 0.6) * 3, 0, 1)
    a = lerp(a, col(76, 88, 48), moss * 0.45)
    save(out, 'Kabuk', a, h, 6.0, 0.1, tile_m=1.5, notes='ağaç kabuğu')


def leaf_atlas(out, name='Yaprak', seed=220, kind='leaf'):
    rg = R(seed)
    rgba = np.zeros((N, N, 4))
    hgt = np.zeros((N, N))
    ys, xs = np.mgrid[0:N, 0:N]
    nleaf = 2600 if kind == 'leaf' else 0
    for i in range(nleaf):
        cx, cy = rg.random(2) * N
        # keep leaves clustered in blob shape (circle) for clump cards, 2x2 atlas of clumps
        q = (int(cx // 512), int(cy // 512))
        lc = np.array([q[0] * 512 + 256, q[1] * 512 + 256])
        d = np.hypot(cx - lc[0], cy - lc[1])
        if d > 230 * (0.75 + 0.25 * rg.random()):
            continue
        L = 20 + rg.random() * 16; W = L * (0.38 + rg.random() * 0.12)
        ang = rg.random() * np.pi * 2
        x0, x1 = int(max(cx - L, 0)), int(min(cx + L, N)); y0, y1 = int(max(cy - L, 0)), int(min(cy + L, N))
        if x1 <= x0 or y1 <= y0:
            continue
        X = xs[y0:y1, x0:x1] - cx; Y = ys[y0:y1, x0:x1] - cy
        u = X * np.cos(ang) + Y * np.sin(ang); v = -X * np.sin(ang) + Y * np.cos(ang)
        m = (u / L) ** 2 + (v / W) ** 2 < 1
        shade = 0.6 + 0.4 * (1 - d / 240)
        c = np.array([0.20 + 0.10 * rg.random(), 0.30 + 0.14 * rg.random(), 0.09 + 0.05 * rg.random()]) * shade
        if rg.random() < 0.12:
            c = np.array([0.42, 0.36, 0.14]) * shade  # dry leaf
        vein = 1 - 0.25 * (np.abs(v) < 1.2)
        sub = rgba[y0:y1, x0:x1]
        for k in range(3):
            sub[..., k] = np.where(m, c[k] * vein * (0.85 + 0.15 * (u / L + 1) / 2), sub[..., k])
        sub[..., 3] = np.where(m, 1.0, sub[..., 3])
        hgt[y0:y1, x0:x1] = np.where(m, 0.5 + 0.5 * (1 - (u / L) ** 2), hgt[y0:y1, x0:x1])
    a = rgba[..., :3]
    # dilate colours under transparent pixels (avoid dark fringes with mip maps)
    alpha = rgba[..., 3]
    fill = a.copy()
    for _ in range(6):
        m = alpha > 0
        for k in range(3):
            g = ndimage.grey_dilation(np.where(m, fill[..., k], 0), size=5)
            fill[..., k] = np.where(m, fill[..., k], g)
        alpha_d = ndimage.binary_dilation(m, iterations=2)
        alpha = np.where(alpha_d & ~m, 0.001, alpha)
    a = fill
    save(out, name, a, hgt, 3.0, 0.2, alpha=rgba[..., 3], tile_m=1.0, kind='cutout', notes='2x2 yaprak kümesi atlası')


def grass_blades(out):
    rg = R(230)
    rgba = np.zeros((N, N, 4))
    for i in range(420):
        x = rg.random() * N
        hgt = (0.45 + 0.55 * rg.random()) * N * 0.95
        w = 6 + rg.random() * 7
        bend = (rg.random() - 0.5) * 120
        c = np.array([0.24 + 0.1 * rg.random(), 0.34 + 0.12 * rg.random(), 0.1 + 0.05 * rg.random()])
        if rg.random() < 0.2:
            c = np.array([0.5, 0.45, 0.22])
        for yy in range(int(N - hgt), N):
            t = (N - yy) / hgt
            cx = x + bend * t * t
            ww = w * (1 - t) + 0.6
            x0, x1 = int(max(cx - ww, 0)), int(min(cx + ww, N - 1))
            if x1 <= x0:
                continue
            shade = 0.55 + 0.45 * t
            rgba[yy, x0:x1, :3] = c * shade
            rgba[yy, x0:x1, 3] = 1
    a = rgba[..., :3]
    alpha = rgba[..., 3]
    fill = a.copy()
    for _ in range(4):
        m = fill.sum(-1) > 0
        for k in range(3):
            g = ndimage.grey_dilation(np.where(m, fill[..., k], 0), size=5)
            fill[..., k] = np.where(m, fill[..., k], g)
    im = Image.fromarray((np.dstack([fill, alpha]) * 255).astype(np.uint8), 'RGBA').resize((512, 512), Image.LANCZOS)
    im.save(os.path.join(out, 'Cim_Detay.png'))
    REG['Cim_Detay'] = {'baseColor': 'Cim_Detay.png', 'kind': 'detail', 'notes': 'arazi çim detayı'}


def tex_glass(out):
    REG['Cam'] = {'kind': 'transparent', 'color': [0.55, 0.62, 0.62, 0.28], 'smoothness': 0.92, 'notes': 'kırık cam (dokusuz)'}


def tex_simple(out):
    REG['Is_Lekesi'] = {'kind': 'solid', 'color': [0.06, 0.055, 0.05, 1], 'smoothness': 0.05}
    REG['Kagit'] = {'kind': 'solid', 'color': [0.78, 0.76, 0.7, 1], 'smoothness': 0.1}
    REG['Lamba'] = {'kind': 'emissive', 'color': [1.0, 0.86, 0.62, 1], 'smoothness': 0.5}


MATS = [tex_asphalt, lambda o: tex_road(o, 'Yol_4Serit', 4, 14.0, 'solid', 20), lambda o: tex_road(o, 'Yol_2Serit', 2, 7.0, 'dashed', 25),
        tex_crosswalk, tex_pavers, tex_concrete, tex_plaster, tex_brick, tex_roof, tex_rooftile, tex_corrugated,
        tex_paintedmetal, tex_burnt, tex_woodfloor, tex_tiles, tex_wallpaint, tex_wood, tex_fabric,
        lambda o: tex_ground(o, 'Toprak', (104, 88, 66), (132, 114, 88), 240, stones=0.08, tile=5.0, notes='toprak'),
        lambda o: tex_ground(o, 'Cim', (70, 78, 40), (104, 108, 58), 250, grass=0.9, tile=5.0, notes='çimen zemin'),
        lambda o: tex_ground(o, 'Orman_Zemini', (66, 54, 38), (96, 80, 54), 260, leaves=0.55, grass=0.25, tile=5.0, notes='orman zemini'),
        lambda o: tex_ground(o, 'Cakil', (112, 106, 96), (150, 142, 130), 270, stones=0.7, tile=3.0, notes='çakıl'),
        tex_rubble, tex_sandbag, tex_bark, leaf_atlas, grass_blades, tex_glass, tex_simple]


if __name__ == '__main__':
    out = sys.argv[1]
    prev = sys.argv[2] if len(sys.argv) > 2 else None
    only = sys.argv[3].split(',') if len(sys.argv) > 3 else None
    for f in MATS:
        f(out)
    tiles = [(k, v.pop('_preview')) for k, v in REG.items() if '_preview' in v]
    reg_path = os.path.join(out, '_map_materials.json')
    old = json.load(open(reg_path)) if os.path.exists(reg_path) else {}
    old.update(REG)
    json.dump(old, open(reg_path, 'w'), indent=1, ensure_ascii=False)
    if prev:
        from PIL import ImageDraw
        cols = 6; s = 300
        rows = (len(tiles) + cols - 1) // cols
        sheet = Image.new('RGB', (cols * s, rows * (s + 18)), (30, 30, 30))
        d = ImageDraw.Draw(sheet)
        for i, (k, p) in enumerate(tiles):
            im = Image.fromarray(p).resize((s, s), Image.LANCZOS)
            x, y = (i % cols) * s, (i // cols) * (s + 18)
            sheet.paste(im, (x, y + 18)); d.text((x + 4, y + 3), k, fill=(255, 220, 120))
        sheet.save(prev, quality=88)
    print('OK', len(REG), 'materials')

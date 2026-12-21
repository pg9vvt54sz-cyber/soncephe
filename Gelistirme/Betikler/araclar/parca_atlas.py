# SON CEPHE - araç parça dokusu (1024 atlas): [0,0.5]x[0,0.5] lastik sırtı, [0.5,1]x[0,0.5] lastik yanağı+jant (disk),
# [0,0.5]x[0.5,1] koyu silah metali, [0.5,1]x[0.5,1] pervane boyası. UV v=0 alt.
# kullanım: python -I parca_atlas.py <cikis_klasoru> <ad> <jant_r,g,b 0-255>
import sys, os
import numpy as np
from PIL import Image
N = 1024; H = N // 2
rng = np.random.default_rng(7)

def noise(n, cells, seed):
    r = np.random.default_rng(seed)
    g = r.random((cells + 1, cells + 1))
    x = np.linspace(0, cells, n, endpoint=False)
    i = x.astype(int); f = x - i; f = f * f * (3 - 2 * f)
    a = g[i][:, i]; b = g[i + 1][:, i]; c = g[i][:, i + 1]; d = g[i + 1][:, i + 1]
    fy = f[:, None]; fx = f[None, :]
    return (a * (1 - fy) + b * fy) * (1 - fx) + (c * (1 - fy) + d * fy) * fx

def fbm(n, seed):
    return sum(noise(n, 4 * 2 ** k, seed + k) * 0.5 ** k for k in range(5)) / 1.94

def normal_from_height(h, s):
    gy, gx = np.gradient(h)
    nx, ny, nz = -gx * s, gy * s, np.ones_like(h)
    l = np.sqrt(nx * nx + ny * ny + nz * nz)
    return np.stack([nx / l, ny / l, nz / l], -1) * 0.5 + 0.5

def main():
    out, name = sys.argv[1], sys.argv[2]
    rim = (np.array([float(c) for c in sys.argv[3].split(',')]) / 255.0) ** 2.2   # sRGB -> linear
    alb = np.zeros((N, N, 3)); hgt = np.zeros((N, N)); met = np.zeros((N, N)); smo = np.zeros((N, N))
    # image rows: row 0 = top (v=1). Region helper uses (row slice, col slice)
    bot = slice(H, N); top = slice(0, H); L = slice(0, H); R = slice(H, N)
    # 1) tread: u along circumference (x), v across width (y). Chevron lugs.
    yy, xx = np.mgrid[0:H, 0:H] / H
    lug = ((xx * 24 + np.abs(yy - 0.5) * 3.0) % 1.0) < 0.55
    centre = np.abs(yy - 0.5) < 0.06
    th = np.where(lug & ~centre, 1.0, 0.25) * (np.abs(yy - 0.5) < 0.47)
    n1 = fbm(H, 11)
    alb[bot, L] = (0.014 + 0.01 * n1[..., None]) * np.array([1, 1, 1.05]) + (th[..., None] * 0.03)
    hgt[bot, L] = th * 0.8 + n1 * 0.1
    smo[bot, L] = 0.1 + 0.08 * th
    # 2) sidewall + rim disc: centre of the square = wheel axis, radius 1 = tire outer
    cy, cx = np.mgrid[0:H, 0:H]; dx = (cx + 0.5) / H * 2 - 1; dy = (cy + 0.5) / H * 2 - 1
    r = np.sqrt(dx * dx + dy * dy); ang = np.arctan2(dy, dx)
    rim_r = 0.62
    rubber = r > rim_r
    side = np.zeros((H, H, 3)); hs = np.zeros((H, H)); ms = np.zeros((H, H)); ss = np.zeros((H, H))
    n2 = fbm(H, 21)
    side[rubber] = (0.025 + 0.015 * n2[rubber])[:, None] * np.array([1, 1, 1.05])
    hs[rubber] = 0.6 + 0.2 * np.sin(np.clip((r[rubber] - rim_r) / (1 - rim_r), 0, 1) * np.pi)
    ss[rubber] = 0.14
    disc = ~rubber
    dirt = 0.75 + 0.25 * n2
    side[disc] = (rim[None, :] * dirt[disc][:, None])
    # bolt circle, hub, lip
    lip = (r > rim_r - 0.05) & disc
    hub = r < 0.2
    bolts = (np.abs(r - 0.3) < 0.03) & ((np.mod(ang, np.pi / 4) < 0.12) | (np.mod(ang, np.pi / 4) > np.pi / 4 - 0.12))
    holes = (np.abs(r - 0.45) < 0.06) & (np.mod(ang + np.pi / 8, np.pi / 4) < 0.25)
    side[lip] *= 0.8; side[hub] *= 0.7; side[bolts] = [0.25, 0.25, 0.24]; side[holes] = [0.03, 0.03, 0.03]
    hs[disc] = 0.4; hs[hub] = 0.7; hs[bolts] = 0.8; hs[holes] = 0.0; hs[lip] = 0.55
    ms[disc] = 0.55; ms[holes] = 0; ss[disc] = 0.35
    alb[bot, R] = side; hgt[bot, R] = hs; met[bot, R] = ms; smo[bot, R] = ss
    # 3) dark gun metal (parkerized), slight wear
    n3 = fbm(H, 31)
    alb[top, L] = (0.07 + 0.05 * n3[..., None]) * np.array([1, 1.02, 1.0])
    hgt[top, L] = n3 * 0.2; met[top, L] = 0.85; smo[top, L] = 0.35 + 0.15 * n3
    # 4) propeller blades: matte black with yellow-ish tips at u>0.9 (tips toward +u)
    n4 = fbm(H, 41)
    pa = np.ones((H, H, 3)) * (0.04 + 0.02 * n4[..., None])
    xx4 = np.mgrid[0:H, 0:H][1] / H
    pa[xx4 > 0.92] = [0.55, 0.45, 0.08]
    alb[top, R] = pa; hgt[top, R] = n4 * 0.1; met[top, R] = 0.2; smo[top, R] = 0.35
    os.makedirs(out, exist_ok=True)
    srgb = np.clip(alb, 0, 1) ** (1 / 2.2)
    Image.fromarray((srgb * 255).astype(np.uint8)).save(os.path.join(out, f'{name}_Parca_BaseColor.png'))
    Image.fromarray((normal_from_height(hgt, 6.0) * 255).astype(np.uint8)).save(os.path.join(out, f'{name}_Parca_Normal.png'))
    ms_img = np.stack([met, met, met, smo], -1)
    Image.fromarray((np.clip(ms_img, 0, 1) * 255).astype(np.uint8), 'RGBA').save(os.path.join(out, f'{name}_Parca_MetallicSmoothness.png'))
    print('atlas ok', name)

main()

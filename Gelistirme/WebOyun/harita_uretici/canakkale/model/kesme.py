# kesme atlası (2048x1024 RGBA + normal): tel, sarmal tel, hasır örgü, kök, ölü çalı, kuru ot, kuru dal, yırtık bayrak
from parca import *
from PIL import ImageDraw, ImageFilter
from scipy.ndimage import gaussian_filter as gf
AR = KOK + '/ara/'; OS = 3
def tuval(ad): x0, y0, x1, y1 = KES[ad]; return KCZ.get(ad, (x1 - x0, y1 - y0))
class Cizgi:  # derinlik sıralı kalın çizgiler: renk + yükseklik + alfa
    def __init__(s, w, h, sar=False): s.w, s.h = w * OS, h * OS; s.L = []; s.sar = sar
    def yol(s, Y, r, renk_, z=0.): s.L.append((z, A(Y, F8) * OS, np.broadcast_to(r, (len(Y),)) * OS, renk_))
    def bas(s, t=0, gur=1.):
        C = np.zeros((s.h, s.w, 3), 'f4'); H = np.full((s.h, s.w), -1e3, 'f4'); al = np.zeros((s.h, s.w), 'f4'); z = np.random.RandomState(t)
        for zz, Y, r, rk in sorted(s.L, key=lambda q: q[0]):
            for i in range(len(Y) - 1):
                a, b, ra, rb = Y[i], Y[i + 1], r[i], r[i + 1]; R = max(ra, rb) + 1
                for kay in ((0, s.w, -s.w) if s.sar else (0,)):
                    x0, x1 = int(min(a[0], b[0]) - R + kay), int(max(a[0], b[0]) + R + kay) + 2; y0, y1 = int(min(a[1], b[1]) - R), int(max(a[1], b[1]) + R) + 2; x0c, x1c, y0c, y1c = max(x0, 0), min(x1, s.w), max(y0, 0), min(y1, s.h)
                    if x1c <= x0c or y1c <= y0c: continue
                    yy, xx = np.mgrid[y0c:y1c, x0c:x1c]; d = b - a; L2 = max(d @ d, 1e-6); tt = np.clip(((xx - kay - a[0]) * d[0] + (yy - a[1]) * d[1]) / L2, 0, 1); dx = xx - kay - a[0] - d[0] * tt; dy = yy - a[1] - d[1] * tt; u = np.hypot(dx, dy); rr = ra + (rb - ra) * tt; m = u < rr
                    if not m.any(): continue
                    hh = zz * OS + np.sqrt(np.maximum(rr * rr - u * u, 0)); sl = (slice(y0c, y1c), slice(x0c, x1c)); m &= hh > H[sl]; H[sl][m] = hh[m]; al[sl][m] = 1; k = np.asarray(rk)[None, None] * (.55 + .45 * np.clip(1 - (u / np.maximum(rr, .1)) ** 2, 0, 1) ** .5)[..., None]; C[sl][m] = np.broadcast_to(k, C[sl].shape)[m]
        H2 = np.where(H < -500, H[H > -500].min() if al.any() else 0, H); kuc = lambda q: np.asarray(Image.fromarray(q.astype('f4')).resize((s.w // OS, s.h // OS), Image.BOX)); a = kuc(al); c = np.stack([kuc(C[..., i] * al) for i in range(3)], -1) / np.maximum(a, 1e-3)[..., None]; h = kuc(H2) / OS; n = birim(np.stack([-np.gradient(h, axis=1), np.gradient(h, axis=0), np.ones_like(h)], -1)); w, he = a.shape[1], a.shape[0]; yy, xx = np.mgrid[0:he, 0:w]; g = gurultu(np.stack([xx.ravel(), yy.ravel(), np.zeros(w * he)], 1), 7., t + 3).reshape(he, w); g2 = gurultu(np.stack([xx.ravel(), yy.ravel(), np.zeros(w * he)], 1), 50., t + 4).reshape(he, w); c = c * (1 + gur * ((g - .5) * .6 + (g2 - .5) * .5))[..., None]; return c, a, n, h
D = np.zeros((KH, KW, 4), 'f4'); NM = np.zeros((KH, KW, 3), 'f4'); NM[..., 2] = 1
def koy(ad, c, a, n):  # gerekirse küçült (renk alfayla ağırlıklı)
    x0, y0, x1, y1 = KES[ad]; w, h = x1 - x0, y1 - y0; a = np.broadcast_to(a, c.shape[:2]).astype('f4')
    if c.shape[:2] != (h, w): kc = lambda q: np.asarray(Image.fromarray(np.ascontiguousarray(q, 'f4')).resize((w, h), Image.BOX)); a2 = kc(a); ag = np.maximum(a, .004); c = np.stack([kc(c[..., i] * ag) for i in range(3)], -1) / np.maximum(kc(ag), 1e-4)[..., None]; n = np.stack([kc(n[..., i]) for i in range(3)], -1); a = np.clip(a2 * 1.12, 0, 1)
    D[y0:y1, x0:x1, :3] = c; D[y0:y1, x0:x1, 3] = a; NM[y0:y1, x0:x1] = n
z = np.random.RandomState(5); met = lambda: karis(renk('5a4638'), renk('7b6350'), z.rand()) * z.uniform(.7, 1.05)
# --- tek dikenli tel (2 m, u sarmalı): iki burulmuş tel + dikenler
w, h = tuval('tel'); T = Cizgi(w, h, True); x = np.linspace(0, w, 420)
for f in (0, np.pi): T.yol(np.c_[x, h / 2 + 2.6 * np.sin(x / w * 2 * np.pi * 34 + f)], 2.3, renk('6b5444'), z=0)
for i in range(9):
    cx = (i + .5) * w / 9 + z.uniform(-10, 10)
    for k in range(2): a = z.uniform(.7, 1.3) * (1 if k else -1); dx, dy = np.cos(a) * 17, np.sin(a) * 17; T.yol([(cx - dx, h / 2 - dy), (cx + dx, h / 2 + dy)], [1.1, 1.9][::1], renk('806a58'), z=2)
    T.yol([(cx - 5, h / 2 - 4), (cx + 5, h / 2 + 4), (cx - 3, h / 2 + 5)], 2.4, renk('5a4638'), z=3)
koy('tel', *T.bas(1)[:3])
# --- sarmal (4 m, u sarmalı): halkalar + dikenler
w, h = tuval('sarmal'); T = Cizgi(w, h, True); ns = 7; tt = np.linspace(0, 2 * np.pi * ns, ns * 40 + 1); f1 = lambda t: 1 + .10 * np.sin(t * 2 / ns * 1.) + .07 * np.sin(t * 6 / ns + 1); X = tt / (2 * np.pi * ns) * w + 78 * np.cos(tt) * f1(tt); Yy = h / 2 + 124 * np.sin(tt) * f1(tt)
def tel(X, Yy, t, zk): 
    for i in range(0, len(X) - 1, 1): T.yol([(X[i], Yy[i]), (X[i + 1], Yy[i + 1])], 1.75, renk('65503f'), z=zk(t[i]))
    s_ = np.r_[0, np.cumsum(np.hypot(np.diff(X), np.diff(Yy)))]
    for q in np.arange(10, s_[-1], 36.):
        i = np.searchsorted(s_, q) - 1; cx, cy = X[i], Yy[i]; a = z.uniform(0, np.pi)
        for b in (a, a + 1.4): T.yol([(cx - np.cos(b) * 9, cy - np.sin(b) * 9), (cx + np.cos(b) * 9, cy + np.sin(b) * 9)], [.8, 1.2], renk('8b7462'), z=zk(t[i]) + 1)
tel(X, Yy, tt, lambda t: 6 * np.cos(t)); X2 = tt / (2 * np.pi * ns) * w + 60 * np.cos(tt * -1 + 1.9) * f1(tt + 3) + 40; Y2 = h / 2 + 6 + 112 * np.sin(-tt + 1.9) * f1(tt + 9); tel(X2, Y2, tt, lambda t: -8 + 5 * np.cos(t)); koy('sarmal', *T.bas(2)[:3])
# --- hasır örgü (2 m x .74 m, u sarmalı DEĞİL ama uçları eş): dikey kazıklar arasında dallar
w, h = tuval('orgu'); T = Cizgi(w, h, True); nk = 8
for i in range(nk): x0 = (i + .5) * w / nk; T.yol(np.c_[x0 + np.cumsum(z.randn(12)) * .8, np.linspace(-6, h + 6, 12)], z.uniform(6.5, 8.5), karis(renk('5c4632'), renk('7a6048'), z.rand()), z=0)
y = 9.; j = 0
while y < h - 5:
    r = z.uniform(4.2, 7.2); f = (j % 2) * np.pi; xs = np.linspace(0, w, 129); rk = karis(renk('4e3a28'), renk('86694b'), z.rand()) * z.uniform(.8, 1.15); dy = gf(z.randn(129), 9, mode='wrap') * 9; dal_ = 7.5 * np.cos(xs / w * np.pi * nk + f + np.pi / 2 * 0) * np.sign(1)
    for i in range(128): T.yol([(xs[i], y + dy[i]), (xs[i + 1], y + dy[i + 1])], [r * (1 + .12 * np.sin(xs[i] * .11 + j)), r * (1 + .12 * np.sin(xs[i + 1] * .11 + j))], rk * (1 + .12 * np.sin(xs[i] * .3)), z=9.5 * np.cos((xs[i] / w * nk - .5) * np.pi + f))
    for _ in range(z.randint(0, 2)): bx = z.uniform(30, w - 60); T.yol([(bx, y), (bx + z.uniform(18, 40), y + z.uniform(-14, 10))], [r * .6, 1.5], rk * 1.1, z=12)
    y += r * 1.72 + z.uniform(0, 1.2); j += 1
c, a, n, hh = T.bas(3); gol = np.clip((hh - gf(hh, 7)) * .05 + .82, .35, 1.1); koy('orgu', c * gol[..., None], a, n)
# --- kök kümeleri: üstten sarkan, çatallanan
def dallan(T, p, a, r, L, rk, dal, der=0, yer=.10, don=.28, inc=.985, zz=0):
    n = int(L / 6); Y = [np.array(p, F8)]; rr = [r]; aa = a
    for i in range(n):
        aa += z.normal(0, don * .45) + yer * np.sin(np.pi / 2 - aa) * .6; Y.append(Y[-1] + 6 * np.array([np.cos(aa), np.sin(aa)])); rr.append(rr[-1] * inc)
        if der < 3 and z.rand() < dal and rr[-1] > .9: dallan(T, Y[-1], aa + z.choice([-1, 1]) * z.uniform(.35, 1.0), rr[-1] * z.uniform(.45, .72), (L - i * 6) * z.uniform(.45, .85), rk * z.uniform(.85, 1.12), dal, der + 1, yer, don, inc, zz - 1)
    rr = np.array(rr); rr[-min(4, len(rr)):] *= np.linspace(1, .4, min(4, len(rr))); T.yol(Y, np.maximum(rr, .75), rk, z=zz + z.uniform(-1, 1))
for k, ad in enumerate(('kok0', 'kok1')):
    w, h = tuval(ad); T = Cizgi(w, h)
    for i in range(15 if k == 0 else 11): x = w * (.10 + .80 * (i + z.uniform(0, 1)) / (15 if k == 0 else 11)); b = 1 - abs(x / w - .5) * 1.1; dallan(T, (x, -4), np.pi / 2 + z.normal(0, .5) + (x / w - .5) * -.6, z.uniform(2.0, 5.2), h * z.uniform(.55, 1.0) * b * 1.15, karis(renk('6b4c33'), renk('9a7757'), z.rand()), .11)
    koy(ad, *T.bas(4 + k)[:3])
# --- ölü çalı: alttan yukarı, yapraksız
for k, ad in enumerate(('cali0', 'cali1', 'dal0')):
    w, h = tuval(ad); T = Cizgi(w, h); m = (13, 10, 5)[k]
    for i in range(m): a = -np.pi / 2 + (i / (m - 1) - .5) * (2.1, 2.5, 1.2)[k] + z.normal(0, .1); dallan(T, (w / 2 + (i / (m - 1) - .5) * (60, 90, 30)[k], h + 3), a, z.uniform(1.9, 3.4) * (1, 1, 1.3)[k], h * z.uniform(.6, .95), karis(renk('6f5a45'), renk('9a8468'), z.rand()), (.16, .14, .17)[k], yer=-.03, don=.32, inc=.975)
    koy(ad, *T.bas(8 + k)[:3])
# --- kuru ot tutamı: sarı-kahverengi ince saplar
for k, ad in enumerate(('ot0', 'ot1')):
    w, h = tuval(ad); T = Cizgi(w, h)
    for i in range(95): a = z.normal(0, .40); L = h * z.uniform(.35, .93) * (1 - abs(a) * .28); x0 = w / 2 + z.normal(0, 26); t = np.linspace(0, 1, 9); eg = a * 1.0 + z.normal(0, .35); X = x0 + np.sin(a) * L * t + eg * 34 * t ** 2.4; Yb = h + 2 - np.cos(a) * L * t + abs(eg) * 22 * t ** 3; rk = (karis(renk('94683c'), renk('d3a76c'), z.rand() ** 1.1) if z.rand() < (.80, .55)[k] else karis(renk('6d6a3c'), renk('918b52'), z.rand())) * z.uniform(.75, 1.05); T.yol(np.c_[X, Yb], np.linspace(2.0, .8, 9), rk, z=z.uniform(-6, 6))
    c, a, n, _ = T.bas(12 + k, .5); y = np.linspace(1, 0, h)[:, None, None]; koy(ad, c * (.55 + .45 * y ** .5), a, n)
# --- yırtık bayrak (3:2): ay yıldız ölçüleri bayrak kanununa göre; uçuş kenarı yıpranmış
w, h = tuval('bayrak'); W2, H2 = w * 4, h * 4; im = Image.new('RGB', (W2, H2), (168, 22, 30)); d = ImageDraw.Draw(im); G = H2; ox = W2 * 0; cy = H2 / 2; X = lambda v: ox + v * G * (W2 / (G * 1.5)); e = lambda cx, r, f: d.ellipse([X(cx) - r * G * W2 / (G * 1.5), cy - r * G, X(cx) + r * G * W2 / (G * 1.5), cy + r * G], fill=f); e(.5, .25, (232, 224, 210)); e(.5625, .20, (168, 22, 30)); sx = .5625 - .20 + 1 / 3 + .125; r1, r2 = .125, .125 * .381966; P = [(X(sx - (r1 if i % 2 == 0 else r2) * np.cos(i * np.pi / 5)), cy - (r1 if i % 2 == 0 else r2) * np.sin(i * np.pi / 5) * G) for i in range(10)]; d.polygon(P, fill=(232, 224, 210)); c = np.asarray(im.resize((w, h), Image.LANCZOS), 'f4') / 255
yy, xx = np.mgrid[0:h, 0:w]; q = np.stack([xx.ravel(), yy.ravel(), np.zeros(w * h)], 1); g = gurultu(q, 60, 41).reshape(h, w); g2 = gurultu(q * A([1, 1, 0]), 9, 42).reshape(h, w); wv = .5 + .5 * np.sin(xx / w * 13 + yy / h * 1.6 + g * 2); c = c * (.80 + .22 * wv + .12 * (g - .5))[..., None]; c = karis(c, renk('5b2a1c'), puruz(.55, .8, g2 * .4 + g * .6) * .3); ke = w * (.965 - .055 * puruz(.45, .8, gurultu(np.c_[np.zeros(h), np.arange(h), np.zeros(h)], 22, 43)) - .05 * gurultu(np.c_[np.zeros(h), np.arange(h), np.zeros(h)], 5, 44)); a = (xx < ke[:, None]).astype('f4'); dl = np.hypot((xx - w * .86) / 13, (yy - h * .74) / 8) + (g2 - .5); a *= dl > .9; dl = np.hypot((xx - w * .66) / 7, (yy - h * .16) / 6) + (g2 - .5); a *= dl > .8; hh = wv * 9; ip = np.sin(xx * 2.1) * .12 + np.sin(yy * 2.1) * .12; koy('bayrak', c, a, birim(np.stack([-np.gradient(hh, axis=1), np.gradient(hh, axis=0), np.ones_like(hh)], -1)))
x0, y0, x1, y1 = KES['duz']; yy, xx = np.mgrid[0:y1 - y0, 0:x1 - x0]; X_ = np.abs((xx + .5) / (x1 - x0) * 2 - 1); Y_ = (yy + .5) / (y1 - y0); par = np.exp(-(X_ / .55) ** 2 - ((Y_ - .62) / .26) ** 2) * 1.15; al = np.exp(-(X_ / (.10 + .22 * np.clip((Y_ - .28) / .45, 0, 1))) ** 2) * puruz(.24, .42, Y_) * puruz(.86, .74, Y_); D[y0:y1, x0:x1] = np.dstack([np.clip(A([.30, .13, .035]) + par[..., None] * A([.70, .36, .10]) + al[..., None] * A([.6, .75, .62]), 0, 1), np.ones_like(X_)])
dolu = D[..., 3] > .15; D[..., :3] = genislet(D[..., :3], dolu); NM = genislet(NM, dolu)
D[..., 3] = np.clip(D[..., 3] * 1.35, 0, 1)
Image.fromarray((np.clip(D, 0, 1) * 255 + .5).astype('u1'), 'RGBA').save(AR + 'kesme_d.png'); Image.fromarray(((birim(NM) * .5 + .5) * 255 + .5).astype('u1')).save(AR + 'kesme_n.png'); print('kesme')

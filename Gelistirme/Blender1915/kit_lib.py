"""SON CEPHE – Çanakkale 1915 model kitaplığı (Blender/bpy). Birim metre, oyun ekseni: x sağ, y yukarı, z öne (güney). Model ayağı y = 0.
Her model bir işlevdir: f(k) ; k.d ayrıntı düzeyi (0 yakın, 1 orta, 2 uzak). Köşe rengi: rgb = ton × kapanma (AO), a = fener ışığı payı."""
import math, numpy as np, random
from math import sin, cos, pi, hypot, sqrt, atan2, floor, ceil
import mapbox_earcut as earcut
from shapely.geometry import Polygon, MultiPolygon, box, Point, LineString
from shapely.ops import unary_union
KAT = ['blok', 'moloz', 'siva', 'kiremit', 'tahta', 'kalas', 'parke', 'doseme', 'pas', 'demir', 'cuval', 'branda', 'kaya', 'saz', 'kabuk', 'atlas', 'yaprak']
OLC = dict(blok=2.6, moloz=2.6, siva=3.2, kiremit=2.2, tahta=1.5, kalas=1.1, parke=2.6, doseme=3.4, pas=1.6, demir=2.4, cuval=.62, branda=1.4, kaya=2.6, saz=1.5, kabuk=1.1, atlas=1, yaprak=1)
# atlas kutuları: u0, v0 (alttan), u1, v1
_p = lambda x, y, w, h: (x / 1024, 1 - (y + h) / 1024, (x + w) / 1024, 1 - y / 1024)
ATL = dict(bayrak=_p(2, 2, 668, 444), isaret=_p(706, 2, 188, 188), harita=_p(706, 226, 296, 220), cam=_p(2, 482, 252, 252), isik=_p(300, 492, 100, 100), duz=_p(456, 488, 240, 240), at=_p(744, 488, 240, 240), halat=(0, 8 / 1024, 1, 136 / 1024))
YAP = dict(cam=_p(60, 40, 424, 400), zeytin=_p(590, 0, 420, 512), servi=_p(4, 514, 236, 252), cali=_p(258, 520, 234, 246), ot=_p(518, 540, 244, 227), ot2=_p(772, 560, 248, 207), gelincik=_p(18, 780, 220, 243), sari=_p(258, 905, 252, 118), bahar=_p(514, 770, 252, 252), sarmasik=_p(770, 790, 252, 233))
V = lambda *a: np.array(a, float)
def birim(v): n = np.linalg.norm(v); return v / n if n > 1e-12 else v
def rot(yaw=0, pitch=0, roll=0):
    cy, sy, cp, sp, cr, sr = cos(yaw), sin(yaw), cos(pitch), sin(pitch), cos(roll), sin(roll)
    return np.array([[cy, 0, sy], [0, 1, 0], [-sy, 0, cy]]) @ np.array([[1, 0, 0], [0, cp, -sp], [0, sp, cp]]) @ np.array([[cr, -sr, 0], [sr, cr, 0], [0, 0, 1]])
def taban(d, yuk=V(0, 1, 0)):
    """d yönüne bakan dik eksen takımı: sütunlar x, y=d, z"""
    d = birim(d); y = yuk if abs(d @ yuk) < .95 else V(1, 0, 0); x = birim(np.cross(d, y)); return np.column_stack([x, d, np.cross(x, d)])
_g = np.random.default_rng(1915).random((64, 64, 64))
def gur3(p):
    i = np.floor(p).astype(int); f = p - i; f = f * f * (3 - 2 * f); r = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1): r = r + _g[(i[..., 0] + a) % 64, (i[..., 1] + b) % 64, (i[..., 2] + c) % 64] * (f[..., 0] if a else 1 - f[..., 0]) * (f[..., 1] if b else 1 - f[..., 1]) * (f[..., 2] if c else 1 - f[..., 2])
    return r - .5
def fbm3(p, n=4): return sum(gur3(p * 2.03 ** i + i * 7.3) * .5 ** i for i in range(n))

class Ag:
    def __init__(s, d=0, tohum=1): s.d = d; s.P = []; s.N = []; s.U = []; s.C = []; s.K = []; s.I = []; s.n = 0; s.r = random.Random(tohum); s.M = [np.eye(4)]; s.fener = []; s.ton = (1, 1, 1)
    # ---- dönüşüm yığını
    def it(s, x=0, y=0, z=0, yaw=0, pitch=0, roll=0, olc=1): m = np.eye(4); m[:3, :3] = rot(yaw, pitch, roll) * olc; m[:3, 3] = (x, y, z); s.M.append(s.M[-1] @ m); return s
    def __enter__(s): return s
    def __exit__(s, *a): s.M.pop()
    def ham(s, P, N, U, I, kat, renk=1):
        P = np.asarray(P, float); N = np.asarray(N, float); m = s.M[-1]; P = P @ m[:3, :3].T + m[:3, 3]; N = N @ m[:3, :3].T; L = np.linalg.norm(N, axis=1, keepdims=True); N = N / np.where(L < 1e-9, 1, L)
        c = np.array(renk if hasattr(renk, '__len__') else (renk,) * 3, float); C = np.broadcast_to(c, (len(P), 3)) * np.array(s.ton)
        s.P.append(P); s.N.append(N); s.U.append(np.asarray(U, float)); s.C.append(C); s.K.append(np.full(len(P), KAT.index(kat))); s.I.append(np.asarray(I, int).reshape(-1, 3) + s.n); s.n += len(P)
    def j(s, a): return s.r.uniform(-a, a)
    def tonla(s, a=.12): v = 1 + s.j(a); return (v * (1 + s.j(a * .25)), v, v * (1 + s.j(a * .25)))
    def duzUV(s, P, n, kat, kay=(0, 0), don=0):
        o = OLC[kat]; a = np.abs(n); P = np.asarray(P, float)
        if a[1] > a[0] and a[1] > a[2]: U = P[:, [0, 2]]
        elif a[0] > a[2]: U = P[:, [2, 1]]
        else: U = P[:, [0, 1]]
        U = U / o + kay; return U[:, ::-1] if don else U
    # ---- pahlı kutu: merkez, boyut, dönüş. boy: dokunun damar ekseni (0 x, 1 y, 2 z)
    def kutu(s, c, b, kat, renk=None, R=None, pah=.02, damar=None, oyn=0):
        h = np.array(b, float) / 2; c = np.array(c, float); R = np.eye(3) if R is None else R; renk = s.tonla() if renk is None else renk; f = min(pah, h.min() * .45) if s.d == 0 and pah else 0
        if damar is None: damar = int(np.argmax(b))
        o = OLC[kat]; kay = (s.r.random(), s.r.random()); J = np.array([[s.j(oyn) for _ in range(3)] for _ in range(8)]) if oyn else np.zeros((8, 3)); P = []; N = []; U = []; I = []; no = {}
        for ax in range(3):
            for sg in (-1, 1):
                u, v = (ax + 1) % 3, (ax + 2) % 3; n = np.zeros(3); n[ax] = sg; q = []
                for su, sv in ((-1, -1), (1, -1), (1, 1), (-1, 1)):
                    k = np.zeros(3); k[ax] = sg; k[u] = su; k[v] = sv; i8 = int(k[0] > 0) + 2 * int(k[1] > 0) + 4 * int(k[2] > 0); p = k * h + J[i8]; p[u] -= su * f; p[v] -= sv * f; no[(i8, ax)] = len(P); q.append(len(P)); P.append(p); N.append(n)
                    if u == damar: U.append((p[v] / o + kay[0], p[u] / o + kay[1]))
                    elif v == damar: U.append((p[u] / o + kay[0], p[v] / o + kay[1]))
                    else: U.append((p[u] / o + kay[0], p[v] / o + kay[1]))
                I += [q[0], q[1], q[2], q[0], q[2], q[3]] if sg > 0 else [q[0], q[2], q[1], q[0], q[3], q[2]]
        if f:
            for a in range(3):
                u, v = (a + 1) % 3, (a + 2) % 3
                for su in (0, 1):
                    for sv in (0, 1):
                        i0 = (su << u) | (sv << v); i1 = i0 | (1 << a); q = [no[(i0, u)], no[(i1, u)], no[(i1, v)], no[(i0, v)]]; I += [q[0], q[1], q[2], q[0], q[2], q[3]]
            for i8 in range(8): I += [no[(i8, 0)], no[(i8, 1)], no[(i8, 2)]]
            P = np.array(P); I = np.array(I).reshape(-1, 3); a = P[I[:, 0]]; nn = np.cross(P[I[:, 1]] - a, P[I[:, 2]] - a); ters = np.einsum('ij,ij->i', nn, P[I].mean(1)) < 0; I[ters] = I[ters][:, ::-1]
        s.ham(np.array(P) @ R.T + c, np.array(N) @ R.T, U, I, kat, renk)
    # iki nokta arasında kalas (kesit e × e2)
    def kalas(s, a, b, e=.14, e2=None, kat='kalas', renk=None, pah=.012, don=0):
        a, b = np.array(a, float), np.array(b, float); L = np.linalg.norm(b - a)
        if L < 1e-4: return
        R = taban(b - a); R = R @ rot(don) if don else R; s.kutu((a + b) / 2, (e, L, e2 or e), kat, renk, R, pah, 1)
    def boru(s, yol, r, kat, renk=1, n=8, kapak=True, uv=None, kapali=False):
        """yol boyunca silindir; r sayı ya da liste"""
        Y = [np.array(p, float) for p in yol]; m = len(Y); r = [r] * m if not hasattr(r, '__len__') else r; n = max(3, n if s.d == 0 else n * 2 // 3 if s.d == 1 else 4); P = []; N = []; U = []; I = []; S = 0; o = OLC[kat]; ust = None
        for i in range(m):
            d = birim((Y[(i + 1) % m] if kapali or i < m - 1 else Y[i]) - (Y[i - 1] if kapali or i else Y[i])); R = taban(d) if ust is None else None
            if R is None: x = birim(ust - d * (ust @ d)); R = np.column_stack([x, d, np.cross(x, d)])
            ust = R[:, 0]; S += np.linalg.norm(Y[i] - Y[i - 1]) if i else 0
            for q in range(n + 1):
                a = q / n * 2 * pi; nv = R[:, 0] * cos(a) + R[:, 2] * sin(a); P.append(Y[i] + nv * r[i]); N.append(nv); U.append((q / n * max(1, round(2 * pi * max(r) / o)) if uv is None else uv[0](S, q / n), S / o if uv is None else uv[1](S, q / n)))
        for i in range(m - (0 if kapali else 1)):
            for q in range(n): a = i * (n + 1) + q; b = ((i + 1) % m) * (n + 1) + q; I += [a, a + 1, b + 1, a, b + 1, b]
        Pn = np.array(P); t = np.array(I).reshape(-1, 3); nn = np.cross(Pn[t[:, 1]] - Pn[t[:, 0]], Pn[t[:, 2]] - Pn[t[:, 0]]); ort = np.array(N)[t].mean(1); k = np.einsum('ij,ij->i', nn, ort) < 0; t[k] = t[k][:, ::-1]; s.ham(P, N, U, t, kat, renk)
        if kapak and not kapali:
            for i, sg in ((0, -1), (m - 1, 1)):
                if r[i] < .004: continue
                d = birim(Y[min(i + 1, m - 1)] - Y[max(i - 1, 0)]) * sg; c = Pn[i * (n + 1):i * (n + 1) + n]; Q = np.vstack([c, Y[i]]); R = taban(d); W = (Q - Y[i]) @ R[:, [0, 2]] / o + .5; T = [(q, (q + 1) % n, n) for q in range(n)]; T = np.array(T); nn = np.cross(Q[T[0, 1]] - Q[T[0, 0]], Q[T[0, 2]] - Q[T[0, 0]])
                if nn @ d < 0: T = T[:, ::-1]
                s.ham(Q, np.tile(d, (n + 1, 1)), W, T, kat, renk)
    def halat(s, yol, r=.022, renk=1, n=6): u0, v0, u1, v1 = ATL['halat']; s.boru(yol, r, 'atlas', renk, n if s.d == 0 else 4, uv=(lambda S, q: S / (r * 50), lambda S, q: v0 + (v1 - v0) * q))
    def torna(s, pr, kat, renk=1, n=16, c=(0, 0, 0), R=None, uv=None):
        """(yarıçap, yükseklik) çizgisini y çevresinde döndürür"""
        n = n if s.d == 0 else max(6, n // 2) if s.d == 1 else max(5, n // 3); P = []; N = []; U = []; I = []; o = OLC[kat]; L = 0; m = len(pr); ro = max(1, round(2 * pi * max(p[0] for p in pr) / o)); R = np.eye(3) if R is None else R
        for i in range(m - 1):
            (r0, y0), (r1, y1) = pr[i], pr[i + 1]; l = hypot(r1 - r0, y1 - y0)
            if l < 1e-6: continue
            nr, ny = (y1 - y0) / l, -(r1 - r0) / l; b = len(P)
            for q in range(n + 1): a = q / n * 2 * pi; P += [(cos(a) * r0, y0, sin(a) * r0), (cos(a) * r1, y1, sin(a) * r1)]; N += [(cos(a) * nr, ny, sin(a) * nr)] * 2; U += [(q / n * ro, L / o), (q / n * ro, (L + l) / o)]
            for q in range(n): a = b + q * 2; I += [a, a + 1, a + 3, a, a + 3, a + 2]
            L += l
        # komşu halkaların normallerini yumuşat (keskin açı değilse)
        P = np.array(P); N = np.array(N); H = {}
        for i, p in enumerate(np.round(P, 4)): H.setdefault(tuple(p), []).append(i)
        N2 = N.copy()
        for L_ in H.values():
            for i in L_: v = sum((N[j] for j in L_ if N[j] @ N[i] > .55), np.zeros(3)); N2[i] = birim(v) if np.linalg.norm(v) > 0 else N[i]
        s.ham(P @ R.T + np.array(c, float), N2 @ R.T, U, I, kat, renk)
    # ---- düz levha: shapely çokgeni, çerçeve (o, u, v) → iki yüz + kenar. kalin: n yönünde
    def levha(s, pol, o, u, v, kalin, kat, arka=None, kenar=None, renk=1, iz=None, on=True, ren2=None, kenar_yok=None, n_ters=False):
        o, u, v = (np.array(q, float) for q in (o, u, v)); n = np.cross(u, v) * (-1 if n_ters else 1); ren2 = renk if ren2 is None else ren2
        for p in (pol.geoms if hasattr(pol, 'geoms') else [pol]):
            if p.geom_type != 'Polygon' or p.area < 1e-4: continue
            parca = [p]
            if iz and s.d == 0:
                x0, y0, x1, y1 = p.bounds; parca = [q for i in range(floor(x0 / iz), ceil(x1 / iz)) for j in range(floor(y0 / iz), ceil(y1 / iz)) for q0 in [p.intersection(box(i * iz, j * iz, (i + 1) * iz, (j + 1) * iz))] for q in (q0.geoms if hasattr(q0, 'geoms') else [q0]) if q.geom_type == 'Polygon' and q.area > 1e-5]
            for q in parca:
                H = [list(q.exterior.coords)[:-1]] + [list(h.coords)[:-1] for h in q.interiors]; Q = np.array([c[:2] for h in H for c in h], float); T = earcut.triangulate_float64(Q, np.cumsum([len(h) for h in H]).astype(np.uint32)).reshape(-1, 3).astype(int)
                if len(T) == 0: continue
                a = Q[T[:, 1]] - Q[T[:, 0]]; b = Q[T[:, 2]] - Q[T[:, 0]]; t = (a[:, 0] * b[:, 1] - a[:, 1] * b[:, 0] < 0) != n_ters; T[t] = T[t][:, ::-1]; Pn = o + Q[:, :1] * u + Q[:, 1:] * v
                if on: P = Pn + n * kalin / 2; s.ham(P, np.tile(n, (len(P), 1)), Q / OLC[kat], T, kat, renk)
                if arka: P = Pn - n * kalin / 2; s.ham(P, np.tile(-n, (len(P), 1)), Q * (-1, 1) / OLC[arka], T[:, ::-1], arka, ren2)
            if kenar:
                for h, dis in [(p.exterior, 1)] + [(h, 0) for h in p.interiors]:
                    C = np.array(h.coords)[:, :2]
                    if (np.sum((C[1:, 0] - C[:-1, 0]) * (C[1:, 1] + C[:-1, 1])) < 0) != bool(dis): C = C[::-1]
                    S = 0
                    for a, b in zip(C[:-1], C[1:]):
                        l = hypot(*(b - a))
                        if l < 1e-5 or kenar_yok and kenar_yok(a, b): S += l; continue
                        nn = (u * (b - a)[1] - v * (b - a)[0]) / l; A, B_ = o + u * a[0] + v * a[1], o + u * b[0] + v * b[1]; w = n * kalin / 2; P = np.array([A - w, B_ - w, B_ + w, A + w]); ok = OLC[kenar]; U = [(0, S / ok), (0, (S + l) / ok), (kalin / ok, (S + l) / ok), (kalin / ok, S / ok)]; T = np.array([[0, 1, 2], [0, 2, 3]]); m = np.cross(P[1] - P[0], P[2] - P[0])
                        if m @ nn < 0: T = T[:, ::-1]
                        s.ham(P, np.tile(nn, (4, 1)), U, T, kenar, renk); S += l
    # ---- kum torbası: x boyunca L
    def torba(s, c, yaw=0, L=.66, g=.34, h=.17, R=None, renk=None, patlak=False):
        nu, nv = ((10, 7), (6, 5), (4, 4))[s.d]; renk = s.tonla(.16) if renk is None else renk; R = rot(yaw, s.j(.05), s.j(.05)) if R is None else R; t = s.r.random() * 50; P = []; U = []; I = []
        for i in range(nu + 1):
            a = -1 + 2 * i / nu; k = (1 - abs(a) ** 3.2) ** .5 if abs(a) < 1 else 0; k = max(k, .12); bu = 1 + .10 * sin(a * 3 + t)
            for q in range(nv): b = q / nv * 2 * pi; cy, cz = cos(b), sin(b); P.append((a * L / 2, h / 2 + np.sign(sin(b)) * abs(sin(b)) ** .7 * h / 2 * k * bu - .012 * (1 - a * a), np.sign(cy) * abs(cy) ** .75 * g / 2 * (k * .86 + .14) * bu)); U.append((a * L / 2 / OLC['cuval'] + t, q / nv * 1.4))
        for i in range(nu):
            for q in range(nv): a = i * nv + q; b = i * nv + (q + 1) % nv; I += [a, b, b + nv, a, b + nv, a + nv]
        P = np.array(P); 
        if s.d == 0: P += fbm3(P * 5 + t, 2)[:, None] * np.array([.02, .05, .05])
        s.agac(P @ R.T + np.array(c, float), U, I, 'cuval', renk)
    def agac(s, P, U, I, kat, renk, disa=None):
        """normalleri yüzeyden hesaplayıp ekler (kapalı/yumuşak biçim)"""
        P = np.asarray(P, float); T = np.asarray(I, int).reshape(-1, 3); c = P.mean(0) if disa is None else disa; n = np.cross(P[T[:, 1]] - P[T[:, 0]], P[T[:, 2]] - P[T[:, 0]]); v = P[T].mean(1) - c
        if np.einsum('ij,ij->', n, v) < 0: T = T[:, ::-1]; n = -n
        N = np.zeros_like(P); [np.add.at(N, T[:, q], n) for q in range(3)]; s.ham(P, N, U, T, kat, renk)
    def torbaSira(s, a, b, kat=3, L=.62, R=None, renk=None):
        """a→b arasında şaşırtmalı torba duvarı (yer yüksekliği a[1]..b[1])"""
        a, b = np.array(a, float), np.array(b, float); T = np.linalg.norm(b - a); d = (b - a) / T; yaw = -atan2(d[2], d[0]); n = max(1, round(T / (L * .93))); l = T / n
        if s.d == 2: L *= 2; n = max(1, round(T / (L * .93))); l = T / n
        for k in range(kat):
            m = n if k % 2 == 0 else n - 1 if n > 1 else 1
            for i in range(m):
                p = a + d * l * (i + .5 + (0 if k % 2 == 0 else .5)); s.torba(p + V(s.j(.02), k * .15 + s.j(.008), s.j(.03)), yaw + s.j(.08), l * 1.08, .36 + s.j(.02), .175)
    # ---- taş / kaya
    def tas(s, c, b, kat='kaya', renk=None, tohum=None, don=True, alt=None):
        """b: (en, boy, derinlik) yaklaşık; köşeli doğal kaya"""
        t = s.r.random() * 90 if tohum is None else tohum; n = (2 if max(b) > .75 else 1, 1 if max(b) > .75 else 0, 0 if max(b) < 1.6 else 1)[s.d]; P, T = _ico(n); P = P.copy(); r = random.Random(t); kk = kat == 'kaya' and max(b) < 1
        for _ in range(9 if s.d < 2 else 4): d = birim(V(r.gauss(0, 1), r.gauss(0, 1), r.gauss(0, 1))); k = r.uniform(*((.42, .82) if kk else (.62, .88))); u = P @ d; P -= np.outer(np.maximum(0, u - k), d) # düz yüzler keser
        P *= (1 + fbm3(P * 1.7 + t, 3) * .22)[:, None]; P *= np.array(b) / 2; R = rot(r.random() * 6.3, r.uniform(-.2, .2), r.uniform(-.2, .2)) if don else np.eye(3); P = P @ R.T
        if alt is not None: P[:, 1] = np.maximum(P[:, 1], alt)
        # köşeler yüz yönüne (üstten, yandan, önden) göre ayrılır, aynı yöndeki komşu üçgenler köşe paylaşır: köşe sayısı düz yüzlü kayanın dörtte biri
        o = OLC[kat]; T = T.copy(); G = P[T]; fn = np.cross(G[:, 1] - G[:, 0], G[:, 2] - G[:, 0]); k = np.einsum('ij,ij->i', fn, G.mean(1)) < 0; T[k] = T[k][:, ::-1]; fn[k] *= -1; VN = np.zeros_like(P); [np.add.at(VN, T[:, q], fn) for q in range(3)]; VN /= np.linalg.norm(VN, axis=1, keepdims=True) + 1e-9
        a = np.abs(fn); e = np.where(a[:, 1] >= np.maximum(a[:, 0], a[:, 2]), 0, np.where(a[:, 0] > a[:, 2], 1, 2)); H, T2 = np.unique(T * 3 + e[:, None], return_inverse=True); T2 = T2.reshape(-1, 3); X = P[H // 3]; gn = np.zeros_like(X); [np.add.at(gn, T2[:, q], fn) for q in range(3)]; gn /= np.linalg.norm(gn, axis=1, keepdims=True) + 1e-9
        N = gn * .7 + VN[H // 3] * .3; N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9; E = np.array([[0, 2], [2, 1], [0, 1]])[H % 3]; U = np.take_along_axis(X, E, 1) / o + t
        s.ham(X + np.array(c, float), N, U, T2, kat, s.tonla(.1) if renk is None else renk)
    def moloz(s, c, r, n, kat='blok', bo=(.12, .42), yuk=.5, yer=None):
        """döküntü yığını"""
        n = n if s.d == 0 else n // 2 if s.d == 1 else max(3, n // 6)
        for _ in range(n): a = s.r.random() * 6.283; q = s.r.random() ** .7 * r; x, z = c[0] + cos(a) * q, c[2] + sin(a) * q; b = s.r.uniform(*bo) * (1.25 - .5 * q / r) * (1, 1.25, 1.9)[s.d]; h = yuk * max(0, 1 - q / r) ** 1.3 * s.r.random(); g = yer(x, z) if yer else 0; s.tas((x, c[1] + g + h + b * .22, z), (b * s.r.uniform(.9, 1.5), b * s.r.uniform(.6, .9), b * s.r.uniform(.8, 1.2)), kat if s.r.random() < .75 else 'moloz')
    def kirikTas(s, c, b, kat='blok', renk=None, alt=-.05):
        """yıkılan duvardan düşmüş kesme taş: düz yüzlü, köşeleri kopmuş, gelişigüzel yatık"""
        n = (3, 2, 1)[s.d]; g = np.linspace(-1, 1, n + 1); r = s.r; P, T = [], []
        for e in range(3):
            for yn in (-1, 1):
                o = len(P); a1, a2 = (e + 1) % 3, (e + 2) % 3
                for i in range(n + 1):
                    for j in range(n + 1): q = np.zeros(3); q[e] = yn; q[a1] = g[i]; q[a2] = g[j]; P.append(q)
                for i in range(n):
                    for j in range(n): x = [o + i * (n + 1) + j, o + (i + 1) * (n + 1) + j, o + (i + 1) * (n + 1) + j + 1, o + i * (n + 1) + j + 1]; x = x if yn > 0 else x[::-1]; T += [[x[0], x[1], x[2]], [x[0], x[2], x[3]]]
        P = np.array(P); t = r.random() * 50; P += np.stack([fbm3(P * 1.1 + t + w * 9, 2) for w in range(3)], 1) * .16
        for _ in range(3): d = birim(V(r.choice([-1, 1]) * r.uniform(.5, 1), r.choice([-1, 1]) * r.uniform(.4, 1), r.choice([-1, 1]) * r.uniform(.5, 1))); u = P @ d; P -= np.outer(np.maximum(0, u - r.uniform(.95, 1.25)), d)
        X = P * np.array(b) / 2; R = rot(r.random() * 6.3, r.uniform(-.45, .45), r.uniform(-.4, .4)); X = X @ R.T; X[:, 1] = np.maximum(X[:, 1], alt - 0 * c[1] - b[1] * .32); T = np.array(T); G = X[T]; fn = np.cross(G[:, 1] - G[:, 0], G[:, 2] - G[:, 0]); N = np.zeros_like(X); [np.add.at(N, T[:, q], fn) for q in range(3)]; N /= np.linalg.norm(N, axis=1, keepdims=True) + 1e-9
        e = np.repeat(np.arange(6) // 2, (n + 1) ** 2); E = np.array([[1, 2], [2, 0], [0, 1]])[e]; Y = P * np.array(b) / 2; U = np.take_along_axis(Y, E, 1) / OLC[kat] + t; s.ham(X + np.array(c, float), N, U, T, kat, s.tonla(.12) if renk is None else renk)
    def blokMoloz(s, c, r, n, bo=(.35, .95), yuk=.9):
        """kırık sur blokları + aralarında küçük döküntü"""
        m = n if s.d == 0 else n * 2 // 3 if s.d == 1 else max(3, n // 3)
        for i in range(m): a = i * 2.39996 + s.j(.5); q = sqrt((i + .2) / m) * r; b = s.r.uniform(*bo) * (1.2 - .5 * q / r); h = yuk * max(0, 1 - q / r) ** 1.2; f = s.r.uniform(.85, 1.15); s.kirikTas((c[0] + cos(a) * q, c[1] + h + b * .2, c[2] + sin(a) * q), (b * s.r.uniform(1.1, 1.6), b * s.r.uniform(.6, .85), b * s.r.uniform(.8, 1.1)), 'blok' if s.r.random() < .8 else 'kaya', (1.12 * f, .99 * f, .84 * f))
        s.moloz(c, r * 1.25, n * 2, bo=(.06, .2), yuk=yuk * .6) if s.d < 2 else None
    # ---- kiremitli çatı yüzeyi: sol alt köşe o, en yönü u (saçak boyu), yukarı yönü v (eğim), ölçü w × h. delik(x, y) → True: kiremit yok
    def kiremit(s, o, u, v, w, h, delik=None, mertek=True, aks=.26, boy=.42, renk=(1, 1, 1), hx=None):
        o, u, v = (np.array(q, float) for q in (o, u, v)); n = np.cross(u, v); n = n * np.sign(n[1] if abs(n[1]) > 1e-6 else 1); aks, boy = aks * getattr(s, 'kirOl', 1), boy * getattr(s, 'kirOl', 1); nx = max(1, round(w / aks)); aks = w / nx; ny = max(1, round(h / boy)); boy = h / ny; ok = OLC['kiremit']
        if mertek:
            m = max(2, round(w / .75)) + 1
            for i in range(m): x = .06 + (w - .12) * i / (m - 1); s.kalas(o + u * x - n * .13, o + u * x + v * (hx(x) if hx else h) - n * .13, .09, .13) if s.d < 2 and (not hx or hx(x) > .3) else None
            if s.d == 0:
                for q in range(0, ny + 1, 1): y = min(h - .03, q * boy + .05); X = [x / 20 * w for x in range(21) if not hx or hx(x / 20 * w) > y]; s.kalas(o + v * y - n * .05 + u * (X[0] + .02), o + v * y - n * .05 + u * (X[-1] - .02), .045, .03, renk=.85) if len(X) > 1 else None
        D = delik or (lambda x, y: False)
        if s.d == 2: # uzak: oluklu tek yüzey yerine düz parça
            p = Polygon([(0, 0), (w, 0), (w, h), (0, h)]); g = [box(i * w / 8, j * h / 4, (i + 1) * w / 8, (j + 1) * h / 4) for i in range(8) for j in range(4) if not D((i + .5) * w / 8, (j + .5) * h / 4)]
            if g: s.levha(unary_union(g), o, u, v, .03, 'kiremit', 'kiremit', renk=renk, n_ters=np.cross(u, v) @ n < 0)
            return
        k = 3 if s.d == 0 else 2; adim = 1 if s.d == 0 else 2; P = []; N = []; U = []; I = []; C = []
        for i in range(nx):
            for q in range(0, ny, adim):
                hh = min(adim, ny - q) * boy
                if D((i + .5) * aks, (q + .5) * boy): continue
                f = 1 + s.j(.17); x0 = i * aks; kx, ky, kr = (s.j(.012), s.j(.016), s.j(.02)) if s.d == 0 else (0, 0, 0); b = len(P); tu = s.r.random() * 3
                for e, (yy, yk) in enumerate(((q * boy - .05, .030), (q * boy + hh, 0))):
                    for a in range(k + 1): t = a / k * pi; r = aks * .56 * (1.06 if e == 0 else .94); P.append(o + u * (x0 + aks / 2 - cos(t) * r + kx + kr * e) + v * (yy + ky) + n * (sin(t) * r * .62 + yk)); N.append(-u * cos(t) + n * sin(t)); U.append((a / k * .28 + tu, yy / ok + tu)); C.append(f)
                for a in range(k): I += [b + a, b + a + 1, b + a + k + 2, b + a, b + a + k + 2, b + a + k + 1]
                if s.d == 0: # alın: kiremidin kalınlığı görünür
                    b2 = len(P)
                    for a in range(k + 1): t = a / k * pi; r = aks * .56 * 1.06; P += [o + u * (x0 + aks / 2 - cos(t) * r + kx) + v * (q * boy - .05 + ky) + n * (sin(t) * r * .62 + .03 - z) for z in (0, .022)]; N += [-v] * 2; U += [(a / k * .28 + tu, 0), (a / k * .28 + tu, .02)]; C += [f * .72] * 2
                    for a in range(k): z = b2 + a * 2; I += [z, z + 1, z + 3, z, z + 3, z + 2]
        if P:
            Pn = np.array(P); T = np.array(I).reshape(-1, 3); nn = np.cross(Pn[T[:, 1]] - Pn[T[:, 0]], Pn[T[:, 2]] - Pn[T[:, 0]]); k_ = np.einsum('ij,ij->i', nn, np.array(N)[T].mean(1)) < 0; T[k_] = T[k_][:, ::-1]; s.ham(P, N, U, T, 'kiremit', 1); s.C[-1] = np.outer(C, renk) * np.array(s.ton)
    # ---- atlas dörtgeni (bayrak, harita, cam, işaret): iz: bölüm sayısı, sek: (u, v)→kayma
    def resim(s, ad, o, u, v, w, h, nu=1, nv=1, sek=None, cift=True, renk=1, ters=False):
        o, u, v = (np.array(q, float) for q in (o, u, v)); a = ATL[ad]; nu, nv = (nu, nv) if s.d == 0 else (max(1, nu // 2), max(1, nv // 2)); P = []; U = []; I = []
        for j in range(nv + 1):
            for i in range(nu + 1): x, y = i / nu, j / nv; p = o + u * x * w + v * y * h; p = p + np.array(sek(x, y)) if sek else p; P.append(p); U.append((a[0] + (a[2] - a[0]) * (1 - x if ters else x), a[1] + (a[3] - a[1]) * y))
        for j in range(nv):
            for i in range(nu): q = j * (nu + 1) + i; I += [q, q + 1, q + nu + 2, q, q + nu + 2, q + nu + 1]
        P = np.array(P); T = np.array(I).reshape(-1, 3); n = np.cross(P[T[:, 1]] - P[T[:, 0]], P[T[:, 2]] - P[T[:, 0]]); N = np.zeros_like(P); [np.add.at(N, T[:, q], n) for q in range(3)]; s.ham(P, N, U, T, 'atlas', renk)
        if cift: s.ham(P, -N, U, T[:, ::-1], 'atlas', renk)
    def yaprak(s, ad, c, u, v, w, h, renk=1, mer=None, orta=True):
        """saydamlı yaprak kartı. c: orta (orta=True) ya da alt kenar ortası; mer: normalin dışına baktığı taç merkezi"""
        c, u, v = V(*c), birim(V(*u)), birim(V(*v)); a = YAP[ad]; o = c - u * w / 2 - (v * h / 2 if orta else 0); P = np.array([o, o + u * w, o + u * w + v * h, o + v * h]); N = np.tile(V(0, 1, 0), (4, 1)) if mer is None else np.array([birim(p - V(*mer)) + V(0, .25, 0) for p in P]); s.ham(P, N, [(a[0], a[1]), (a[2], a[1]), (a[2], a[3]), (a[0], a[3])], [0, 1, 2, 0, 2, 3], 'yaprak', renk)
    def duzKat(s, ad, f):
        """f içinde 'atlas' dışı katmanla üretilen parçaların dokusunu düz atlas kutusuna çevirir (boya, at kılı)"""
        b = len(s.P); f(); a = ATL[ad]
        for i in range(b, len(s.P)): U = s.U[i]; w, h = a[2] - a[0], a[3] - a[1]; t = np.abs(((U * .5) % 2) - 1) * .96 + .02; s.U[i] = t * (w, h) + (a[0], a[1]); s.K[i][:] = 15
    def birlestir(s):
        return dict(P=np.vstack(s.P), N=np.vstack(s.N), U=np.vstack(s.U), C=np.vstack(s.C), K=np.concatenate(s.K), I=np.vstack(s.I))
_ic = {}
def _ico(n):
    if n in _ic: return _ic[n]
    t = (1 + sqrt(5)) / 2; P = [birim(V(*p)) for p in ((-1, t, 0), (1, t, 0), (-1, -t, 0), (1, -t, 0), (0, -1, t), (0, 1, t), (0, -1, -t), (0, 1, -t), (t, 0, -1), (t, 0, 1), (-t, 0, -1), (-t, 0, 1))]; F = [(0, 11, 5), (0, 5, 1), (0, 1, 7), (0, 7, 10), (0, 10, 11), (1, 5, 9), (5, 11, 4), (11, 10, 2), (10, 7, 6), (7, 1, 8), (3, 9, 4), (3, 4, 2), (3, 2, 6), (3, 6, 8), (3, 8, 9), (4, 9, 5), (2, 4, 11), (6, 2, 10), (8, 6, 7), (9, 8, 1)]
    for _ in range(n):
        H = {}; G = []
        def o(a, b):
            k = (min(a, b), max(a, b))
            if k not in H: H[k] = len(P); P.append(birim(P[a] + P[b]))
            return H[k]
        for a, b, c in F: x, y, z = o(a, b), o(b, c), o(c, a); G += [(a, x, z), (b, y, x), (c, z, y), (x, y, z)]
        F = G
    _ic[n] = (np.array(P), np.array(F)); return _ic[n]
def puruzlu(L, gen=.18, ad=.28, tohum=1, kapali=False):
    """kırık kenar: çizgiyi sıklaştırıp dişler"""
    r = random.Random(tohum); o = []
    for (a, b) in zip(L[:-1], L[1:]):
        l = hypot(b[0] - a[0], b[1] - a[1]); n = max(1, round(l / ad))
        for i in range(n): t = i / n; d = 0 if i == 0 else r.uniform(-gen, gen); o.append((a[0] + (b[0] - a[0]) * t - (b[1] - a[1]) / l * d, a[1] + (b[1] - a[1]) * t + (b[0] - a[0]) / l * d))
    o.append(L[-1]); return o
def leke(cx, cy, rx, ry, tohum, n=18, diz=.3):
    r = random.Random(tohum); f = [r.uniform(0, 6.28) for _ in range(3)]; return Polygon([(cx + cos(a) * rx * k, cy + sin(a) * ry * k) for i in range(n) for a in [i / n * 2 * pi] for k in [1 + diz * (.5 * sin(2 * a + f[0]) + .35 * sin(3 * a + f[1]) + .3 * sin(5 * a + f[2])) + r.uniform(-.06, .06)]]).buffer(0)
def kemerP(x0, x1, y0, yk, n=10):
    """kemerli açıklık çokgeni: taban y0, kemer başlangıcı yk (yarım daire)"""
    c, r = (x0 + x1) / 2, (x1 - x0) / 2; return Polygon([(x0, y0), (x1, y0)] + [(c + cos(i / n * pi) * r, yk + sin(i / n * pi) * r) for i in range(n + 1)])

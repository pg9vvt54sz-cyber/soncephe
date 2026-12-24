# Fuzeatar ve SavasJeti ortak yardımcıları (ucak.py'nin atlas/ada düzeni üstünde)
import sys; import ucak as U; from ucak import *
def kur(AD_): U.AD.clear(); U.AD.update(AD_)
def kapla(g, ad, olc=1400., kenar=None, n0=None):  # son eklenen parça(lar): baskın eksene göre düzlem izdüşümü, 2048'lik atlasta olc px/m
    AD = U.AD
    for k in range(len(g.f) - (n0 or 1), len(g.f)):
        F = g.f[k]; P = np.concatenate(g.p)[F]; n = np.cross(P[:, 1] - P[:, 0], P[:, 2] - P[:, 0]); n = np.abs(n) / np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-12); a = n.argmax(1); q = np.where(a[:, None, None] == 0, P[..., [2, 1]], np.where(a[:, None, None] == 1, P[..., [2, 0]], P[..., [0, 1]])); o = np.zeros((len(F), 3, 2))
        pk = (n.max(1) < .92) if kenar else np.zeros(len(F), bool)
        for ad_, m in ((ad, ~pk), (kenar, pk)):
            if not m.any(): continue
            x0, y0, x1, y1 = AD[ad_]; w = A([x1 - x0 - 8, y1 - y0 - 8], F8)
            for e in range(3):
                s = m & (a == e)
                if not s.any(): continue
                c = q[s] - q[s].reshape(-1, 2).min(0); c = c * olc; b = c.reshape(-1, 2).max(0); c = c * min(1, (w / np.maximum(b, 1)).min()); b = c.reshape(-1, 2).max(0); h = abs(np.sin((k + 1) * 12.9898 + e * 78.233 + A([0, 4.1]))) * np.maximum(w - b, 0); o[s] = (c + h + A([x0 + 4, y0 + 4])) / U.W
        g.u[-1 if k == len(g.f) - 1 else k] = o
class Boya:
    def __init__(s): s.C = np.full((1024, 1024, 3), .3); s.H = np.zeros((1024, 1024)); s.R = np.full((1024, 1024), .6); s.M = np.zeros((1024, 1024))
    def yer(s, ad): x0, y0, x1, y1 = [v // 2 for v in U.AD[ad]]; return slice(y0, y1), slice(x0, x1), y1 - y0, x1 - x0
    def koy(s, ad, c, h, ro, me): y, x, hh, ww = s.yer(ad); s.C[y, x] = c; s.H[y, x] = h; s.R[y, x] = ro; s.M[y, x] = me
    def yaz(s, ad, guc=1.5):
        H = gf(s.H, .5); gy, gx = np.gradient(H); N = birim(np.stack([-gx * guc, gy * guc, np.ones_like(H)], -1)); u8 = lambda a: Image.fromarray((np.clip(a, 0, 1) * 255).astype('u1')); O = u8(np.stack([np.ones_like(s.R), s.R, s.M], -1)).resize((512, 512), Image.LANCZOS)
        for k, im in (('d', u8(s.C)), ('n', u8(N * .5 + .5)), ('o', O)): im.save(f'{AR}{ad}_{k}.png'); im.save(f'{AR}{ad}_{k}.jpg', quality=92)
def par(g): Q = g.dizi(); q = kaynak(Q[0], Q[1], Q[2], Q[5]); return [q[0], q[1], kis(q[0], q[2], (U.W, U.W))]
kt = lambda X: [[round(float(v), 3) for v in X.min(0)], [round(float(v), 3) for v in X.max(0)]]
def resim(ad, sahneler, D, yol):
    ac = lambda f: np.asarray(Image.open(AR + f).convert('RGB'), 'f4') / 255; DK = dict(renk=ac(f'{D}_d.png'), normal=ac(f'{D}_n.png')); im = [ciz([(q[0] + A(t, F8), *q[1:], DK) for q, t in L], k, h, 700, 480, f, zemin=z, gunes=(.5, .7, .5)) for L, k, h, f, z in sahneler]; m = (len(im) + 1) // 2; s = Image.new('RGB', (1400, 480 * m)); [s.paste(q, (i % 2 * 700, i // 2 * 480)) for i, q in enumerate(im)]; s.save(yol, quality=88)

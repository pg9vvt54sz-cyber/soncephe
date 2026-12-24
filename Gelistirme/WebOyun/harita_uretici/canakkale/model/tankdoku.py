# SiperTanki: uv açma (xatlas), dokuları pişirme, glb yazma
import time
from tankag import *; from ciz import *; import xatlas
from scipy.spatial import cKDTree
t0 = time.time(); say = lambda *a: print(f'{time.time() - t0:6.1f}', *a, flush=True); I3 = np.eye(3); BOY = int(sys.argv[1]) if len(sys.argv) > 1 else 2048; AR = KOK + '/ara/'
YER = dict(govde=(I3, A([0, 0, 0.])), yan=(I3, A([0, 0, 0.])), kule=(I3, A([0, YT, ZT])), namlu=(I3, A([0, YT, ZT]) + PN), on=(I3, A([PX, CEMBER[0][1], CEMBER[0][0]])), arka=(I3, A([PX, CEMBER[3][1], CEMBER[3][0]])), yolteker=(I3, A([PX, .245, YOLTEKER[2]])))
OLCEK = [dict(govde=1., yan=1., kule=1.12, namlu=1.1, on=.95, arka=.8, yolteker=.6), dict.fromkeys(YER, .36), dict.fromkeys(YER, .22)]
MOD = [tank(d) for d in range(3)]; at = xatlas.Atlas(); PAR = []  # (d, ad, P, F, N, M, R, tekil üçgenler)
for d in range(3):
    for ad, g in MOD[d].items():
        if not g.p: continue
        P, F, U, M, R, K = g.dizi(); N = normaller(P, F, K); yama = np.isin(M, (CELIK, KARA)) & (ad != 'yolteker')
        fn = np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]]); PAR.append(dict(d=d, ad=ad, P=P, F=F, N=N, M=M, R=R, K=K, tek=np.flatnonzero(~yama), yama=np.flatnonzero(yama), g=g)); q = PAR[-1]; Ft = F[q['tek']]; kul, ye = np.unique(Ft, return_inverse=True); at.add_mesh((P[kul] * OLCEK[d][ad]).astype('f4'), ye.reshape(-1, 3).astype('u4')); q['kul'] = kul
YAMA_M = .16; ypos = A([[0, 0, 0], [YAMA_M, 0, 0], [YAMA_M, YAMA_M, 0], [0, YAMA_M, 0], [YAMA_M + .03, 0, 0], [YAMA_M + .06, 0, 0], [YAMA_M + .06, .03, 0], [YAMA_M + .03, .03, 0]], 'f4'); at.add_mesh(ypos * 1.6, A([[0, 1, 2], [0, 2, 3], [4, 5, 6], [4, 6, 7]], 'u4'))
co = xatlas.ChartOptions(); co.max_iterations = 3; co.max_cost = 3.; po = xatlas.PackOptions(); po.resolution = BOY; po.padding = 4 * BOY // 2048 or 1; po.bruteForce = False; po.rotate_charts = True
at.generate(co, po); say('atlas', at.width, at.height, 'ada', at.chart_count, 'doluluk', round(at.utilization, 3)); GW, GH = at.width, at.height
def uvler(i, tekil):  # köşe-köşe uv
    vm, ix, uv = at[i]; return uv[ix.reshape(-1, 3)]
W = H = BOY; T_ = np.full((H, W), -1, int); B_ = np.zeros((H, W, 3), 'f4'); PI_ = np.full((H, W), -1, int)
for i, q in enumerate(PAR):
    q['U'] = np.zeros((len(q['F']), 3, 2)); q['U'][q['tek']] = uvler(i, 1); t, b = tara(q['U'][q['tek']], W, H); m = t >= 0; T_[m] = q['tek'][t[m]]; B_[m] = b[m]; PI_[m] = i
yu = uvler(len(PAR), 1); y0 = yu[0, 0]; ykose = {k: v for k, v in zip([(0, 0), (1, 0), (1, 1)], yu[0])}; y01 = yu[1, 2]; kara = yu[2:].reshape(-1, 2).mean(0); yt, yb_ = tara(yu, W, H)
say('tarama', (PI_ >= 0).mean())
# ---- yama uv: kutu izdüşümü, YAMA_M içinde
def yamauv(P, F):
    fn = birim(np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]])); a = np.abs(fn).argmax(1); X = P[F]; uv = np.where((a == 0)[:, None, None], X[:, :, [2, 1]], np.where((a == 1)[:, None, None], X[:, :, [0, 2]], X[:, :, [0, 1]])); mn = uv.min(1, keepdims=True); by = np.maximum((uv.max(1, keepdims=True) - mn).max(2, keepdims=True), 1e-6); uv = (uv - mn) * np.minimum(1, YAMA_M * .9 / by); r = np.random.RandomState(3).rand(len(F), 1, 2); bs = YAMA_M - (uv.max(1, keepdims=True)); uv = (uv + r * np.maximum(bs, 0)) / YAMA_M; return y0 + uv[..., :1] * (ykose[1, 0] - y0) + uv[..., 1:] * (ykose[1, 1] - ykose[1, 0])
for q in PAR:
    if len(q['yama']): q['U'][q['yama']] = yamauv(q['P'], q['F'][q['yama']]); k = q['M'] == KARA; q['U'][k] = kara
# ---- ışık kapanması sahneleri
def dunya(d, perc=True, palet=True):
    X = []; 
    for ad, g in MOD[d].items():
        if not g.p: continue
        P, F = g.dizi()[:2]; pp, pf, _, _ = percinle(g) if perc else (np.zeros((0, 3)), np.zeros((0, 3), int), 0, 0); P2 = np.concatenate([P, pp]); F2 = np.concatenate([F, pf + len(P)]).astype(int); R, t = YER[ad]
        for s in ((1, -1) if ad in ('yan', 'on', 'arka', 'yolteker') else (1,)):
            for z in (YOLTEKER if ad == 'yolteker' else [None]): tt = t.copy(); tt[2] = t[2] if z is None else z; Q = P2 + tt; X.append(((Q * A([s, 1, 1]))[F2]).reshape(-1, 3))
    if palet:
        for s in (1, -1):
            if d == 0: bp, bf = bakla().dizi()[:2]; X += [(bp @ palet_yer(i, s)[0].T + palet_yer(i, s)[1])[bf].reshape(-1, 3) for i in range(BAKLA)]
            else: kp, kf = kemer(s).dizi()[:2]; X.append(kp[kf].reshape(-1, 3))
    P = np.concatenate(X); return P, np.arange(len(P)).reshape(-1, 3)
DW = [dunya(d) for d in range(3)]; ISN = [Isin(*q) for q in DW]; say('sahne', [len(q[1]) for q in DW])
# ---- texel verileri
ys, xs = np.nonzero(PI_ >= 0); n = len(ys); pi = PI_[ys, xs]; tr = T_[ys, xs]; bc = B_[ys, xs]; bc = np.clip(bc, 0, 1); bc /= bc.sum(1, keepdims=True); PP = np.zeros((n, 3)); NN = np.zeros((n, 3)); MM = np.zeros(n, int); DD = np.zeros(n, int); LP = np.zeros((n, 3)); OL = np.zeros(n)
for i, q in enumerate(PAR):
    s = pi == i; k = q['F'][tr[s]]; p = (q['P'][k] * bc[s][:, :, None]).sum(1); LP[s] = p; PP[s] = p + YER[q['ad']][1]; NN[s] = birim((q['N'][tr[s]] * bc[s][:, :, None]).sum(1)); MM[s] = q['M'][tr[s]]; DD[s] = q['d']; OL[s] = OLCEK[q['d']][q['ad']]
AO = np.ones(n); yar = ((ys // 2) * (W) + xs // 2); _, ilk, ters = np.unique(yar, return_index=True, return_inverse=True); ters = ters.ravel(); a_ = np.ones(len(ilk))
for d in range(3): s = DD[ilk] == d; a_[s] = ao(ISN[d], PP[ilk][s], NN[ilk][s], (40, 32, 32)[d], 1.1, zemin=0.)
AO = a_[ters]; say('ao', AO.mean())
# keskin dışbükey kenarlar -> aşınma uzaklığı
def kenarlar(q):
    P, F = q['P'], q['F']; e = np.concatenate([F[:, [0, 1]], F[:, [1, 2]], F[:, [2, 0]]]); fi = np.tile(np.arange(len(F)), 3); es = np.sort(e, 1); k = es[:, 0].astype(np.int64) * len(P) + es[:, 1]; o = np.argsort(k); k = k[o]; ayni = np.flatnonzero(k[1:] == k[:-1]); a, b = fi[o[ayni]], fi[o[ayni + 1]]; ed = es[o[ayni]]; fn = birim(np.cross(P[F[:, 1]] - P[F[:, 0]], P[F[:, 2]] - P[F[:, 0]])); me = P[F].mean(1); c = np.einsum('ij,ij->i', fn[a], fn[b]); dis = np.einsum('ij,ij->i', fn[a], me[b] - me[a]) < 0; m = (c < .80) & dis & (q['M'][a] == BOYA); ed = ed[m]; A0, A1 = P[ed[:, 0]], P[ed[:, 1]]; L = np.linalg.norm(A1 - A0, axis=1); out = [A0[i] + (A1[i] - A0[i]) * np.linspace(0, 1, max(2, int(L[i] / .012)))[:, None] for i in range(len(L)) if L[i] > .015]; return np.concatenate(out) if out else np.zeros((1, 3)) + 99
KU = np.full(n, 9.); PU = np.full(n, 9.); PH = np.zeros(n); PV = np.zeros((n, 3)); PR = np.full(n, .012); PC = np.zeros(n, int)
for i, q in enumerate(PAR):
    s = pi == i; KU[s] = cKDTree(kenarlar(q)).query(LP[s])[0]; g0 = MOD[0][q['ad']]
    if g0.per: C = A([w['c'] for w in g0.per]); Nn = A([w['n'] for w in g0.per]); Rr = A([w['r'] for w in g0.per]); u, k = cKDTree(C).query(LP[s], k=4); uy = (Nn[k] * NN[s][:, None]).sum(2) > .55; u = np.where(uy, u, 9.); j = u.argmin(1); r_ = np.arange(len(j)); PU[s] = u[r_, j]; k = k[r_, j]; PV[s] = LP[s] - C[k]; PR[s] = Rr[k]; PC[s] = k
say('kenar/perçin')
# ---- boyama
G = lambda b, t, o=3: gurultu(PP, b, t, o)
gm = uclu(foto('green_metal_rust_d.jpg'), PP, NN, 1.25); gl = gri(gm); gl = gl / np.median(gl); n1, n2, n3 = G(.9, 1), G(.16, 2, 4), G(.035, 3, 3); up = np.clip(NN[:, 1], 0, 1); dik = 1 - np.abs(NN[:, 1])
c = karis(renk('4b4735'), renk('5f5843'), np.clip(n1 * 1.5 - .4 + up * .35, 0, 1)) * np.clip(gl, .62, 1.35)[:, None] ** .8 * (.90 + .2 * n2)[:, None]
h = (gl - 1) * .0008 + (n3 - .5) * .0009 + (n2 - .5) * .0025  # metre
akin = gurultu(PP * A([1, .07, 1]), .045, 5, 3); c *= (1 - .22 * puruz(.55, .8, akin) * dik)[:, None]  # dikey akıntı
rs = foto('rust_coarse_01_d.jpg'); rp = uclu(rs, PP, NN, .8); ce = karis(rp * .62, renk('4a4038') * 1.0, puruz(.35, .65, n2) * .6)
sar = puruz(.02, .14, gm[:, 0] - gm[:, 1]) # fotoğraftaki pas izleri
as_ = puruz(.52, .68, n3 * .45 + n2 * .55 + np.clip(.013 - KU, -.03, .013) * 13) * (KU < .03); as_ = np.maximum(as_, puruz(.70, .76, n2 * .6 + n3 * .4) * .8); kenarp = puruz(.004, .001, KU) * puruz(.48, .66, n2 * .5 + n3 * .5) * .75; as_ = np.maximum(as_, kenarp)
pas = np.clip(np.maximum(puruz(.50, .66, n3 * .45 + n2 * .55 + np.clip(.018 - KU, -.03, .02) * 11) * (KU < .045), sar * .8), 0, 1); c = karis(c, c * .5 + renk('5a3a22') * .5, pas * .5); c = karis(c, ce, as_ * .92); h -= as_ * .0007
# perçin: halka gölgesi, altında pas akıntısı, uzak düzeyde kubbe kabartması
d0 = DD == 0; x = PU / PR; hal = np.exp(-((x - 1.15) / .33) ** 2) * (x < 3); c *= (1 - .42 * hal)[:, None]; tac = (x < 1); c = np.where((tac & (~d0))[:, None], c * 1.16, c); c = np.where((tac & d0)[:, None], c * 1.07, c)
rr = np.random.RandomState(4).rand(4096); as2 = -PV[:, 1]; ya = np.sqrt(np.maximum(PU ** 2 - as2 ** 2, 0)); iz = np.exp(-(ya / (PR * .75)) ** 2) * np.exp(-as2 / (PR * (3 + 10 * rr[(PC * 7) % 4096]))) * (as2 > PR * .6) * (PU < .3) * dik * (rr[PC % 4096] > .35); c = karis(c, renk('4d3a2a'), iz * .55)
h += np.where(x < 1, np.sqrt(np.maximum(0, 1 - np.minimum(x, 1) ** 2)) * PR * .62 * np.where(d0, .22, 1.), 0)
# malzemeler
def koy(m, renkler, yuk=None):
    s = MM == m
    if s.any(): c[s] = renkler(s); 
    if yuk is not None and s.any(): h[s] = yuk(s)
koy(CELIK, lambda s: rp[s] * .42 + renk('4a443e') * .42 * (.8 + .4 * n3[s])[:, None], lambda s: (n3[s] - .5) * .001)
koy(PAS, lambda s: karis(rp[s] * .55, renk('4a3527'), .35 + n2[s] * .4) * (.7 + .5 * n3[s])[:, None], lambda s: (n3[s] - .5) * .002)
wd = foto('brown_planks_09_d.jpg'); koy(AHSAP, lambda s: ornek(wd, PP[s][:, 2] / 1.2, .16 + PP[s][:, 1] * 1.5) * .85)
hs = foto('hessian_230_d.jpg'); koy(BRANDA, lambda s: karis(renk('7a6c4b'), renk('5a5039'), n2[s]) * (gri(uclu(hs, PP[s], NN[s], .30)) / .5)[:, None] ** .5 * (.82 + .36 * puruz(.35, .65, gurultu(PP[s] * A([1, 1, .25]), .07, 9)))[:, None], lambda s: gurultu(PP[s] * A([1, 1, .3]), .06, 9) * .009)
s = MM == CAM; r_ = np.linalg.norm(PV[s], axis=1); c[s] = karis(renk('716d62'), renk('4c483d'), n3[s] * .8); h[s] = np.sin(LP[s][:, 0] * 420) * .0008
# kir lekeleri (geniş, dikey akan), toz ve çamur
kl = puruz(.50, .72, gurultu(PP * A([1, .22, 1]), .30, 14, 4)) * .55 + puruz(.55, .75, gurultu(PP * A([1, .12, 1]), .06, 15, 3)) * dik * .35; s = MM == BOYA; c[s] = karis(c[s], renk('54432e') * (.8 + .4 * n3[s])[:, None], kl[s] * .62)
toz = np.clip(puruz(1.15, .25, PP[:, 1]) * .62 + up * .26 + (1 - AO) * .28, 0, 1) * (.45 + .9 * puruz(.25, .75, n1 * .45 + n2 * .55)); toz = np.clip(toz, 0, .82); md = uclu(foto('brown_mud_dry_d.jpg'), PP, NN, .7); tc = karis(md * 1.12, renk('9a7c57'), .55) * (.88 + .24 * n3)[:, None]; toz[MM == CAM] *= .5; c = karis(c, tc, toz * .86)
cam = puruz(.60, .68, n2 * .7 + n3 * .3 + puruz(.95, .2, PP[:, 1]) * .16 - .05) * (PP[:, 1] < 1.1) * (MM != CAM); c = karis(c, md * .86, cam * .85); h += cam * (.002 + .002 * n3)
c *= (.30 + .70 * np.clip(AO * 1.12, 0, 1) ** 1.05)[:, None]
pur = np.clip(.72 + .22 * toz - .14 * as_ + .1 * cam + (n2 - .5) * .12, .35, 1); pur[MM == CAM] = .12; pur[MM == BRANDA] = .95; met = np.clip(as_ * .5, 0, 1) * (1 - toz)
say('boyama')
dolu = np.zeros((H, W), bool); dolu[ys, xs] = True; R_ = np.zeros((H, W, 3), 'f4'); R_[ys, xs] = c; HY = np.zeros((H, W), 'f4'); HY[ys, xs] = h; OM = np.zeros((H, W, 3), 'f4'); OM[ys, xs] = np.stack([AO, pur, met], 1); PO = np.zeros((H, W), 'f4'); ppm = GW / BOY  # px/m
# yama: çelik ve kara
yy, xx = np.nonzero(yt >= 0); f = yt[yy, xx]; q = np.c_[xx, yy, np.zeros(len(xx))] / BOY * 6.; k3 = gurultu(q, .05, 21, 4); st = ornek(rs, q[:, 0], q[:, 1]) * .40 + renk('5a5148') * .42 * (.75 + .5 * k3)[:, None]; st = karis(st, renk('8f7553'), .22 * puruz(.45, .7, k3)); st = np.where((f >= 2)[:, None], renk('0b0a08'), st); R_[yy, xx] = st; HY[yy, xx] = np.where(f >= 2, 0, k3 * .0012); OM[yy, xx] = np.stack([np.ones(len(xx)), np.where(f >= 2, 1, .62), np.where(f >= 2, 0, .35)], 1); dolu[yy, xx] = True; OLH = np.ones((H, W), 'f4'); OLH[ys, xs] = OL
R_ = genislet(R_, dolu); HY = genislet(HY, dolu); OM = genislet(OM, dolu); OLH = genislet(OLH, dolu)
pxm = at.texels_per_unit * BOY / GW * OLH; gx = (np.roll(HY, -1, 1) - np.roll(HY, 1, 1)) / 2 * pxm; gy = (np.roll(HY, -1, 0) - np.roll(HY, 1, 0)) / 2 * pxm; NM = birim(np.stack([-gx, gy, np.ones_like(gx)], 2)); say('px/m', at.texels_per_unit)
Image.fromarray((np.clip(R_, 0, 1) * 255 + .5).astype('u1')).save(AR + 'tank_d.png'); Image.fromarray(((NM * .5 + .5) * 255 + .5).astype('u1')).save(AR + 'tank_n.png'); Image.fromarray((np.clip(OM, 0, 1) * 255).astype('u1')).save(AR + 'tank_o.png')
# ---------------------------------------------------------------- palet dokusu: sol yarı uzak kuşak (kabartmalı), sağ yarı yakın bakla (yalnız ince doku)
PH_, PW_ = 256, 512; bp, bf = bakla().dizi()[:2]; X = np.concatenate([bp[bf].reshape(-1, 3) + (0, 0, i * HAT) for i in range(-1, 4)]); ip = Isin(X, np.arange(len(X)).reshape(-1, 3)); uu = (np.arange(PW_ // 2) + .5) / (PW_ // 2); vv = (np.arange(PH_) + .5) / PH_; VV, UU = np.meshgrid(vv, uu, indexing='ij'); o = np.stack([(UU.ravel() - .5) * PW * 1.0, np.full(UU.size, 1.), (VV.ravel() * 2 - .5) * HAT], 1); pr, tf, _, _ = ip.vur(o, np.tile(A([0, -1., 0]), (len(o), 1))); hh = np.where(pr >= 0, 1 - tf, -.012); hp = o.copy(); hp[:, 1] = hh; a = ao(ip, hp + (0, .001, 0), np.tile(A([0, 1., 0]), (len(o), 1)), 48, .10)
def per_g(b, t, okt=3): q = np.c_[UU.ravel() * .4, np.cos(VV.ravel() * 2 * np.pi) * .16 / 1., np.sin(VV.ravel() * 2 * np.pi) * .16]; return gurultu(q * A([1, .33, .33]), b, t, okt)
g1, g2 = per_g(.05, 31, 4), per_g(.012, 32, 3); rst = ornek(rs, UU.ravel() * .35, VV.ravel() * .25 + .1) ; cp = karis(rst * .55, renk('6b5646'), .5) * (.7 + .6 * g1)[:, None]; ust = puruz(.026, .040, hh); cp = karis(cp, renk('85705d') * (.8 + .4 * g2)[:, None], ust * puruz(.40, .66, g2 * .5 + g1 * .5) * .6); cp = karis(cp, renk('a5835c') * (.8 + .4 * g2)[:, None], (1 - ust) * puruz(.3, .65, g1) * .5); hz = hh.reshape(PH_, -1); hz2 = hz + (g2.reshape(PH_, -1) - .5) * .0015; ppx, ppy = (PW_ // 2) / PW, PH_ / (2 * HAT)
def nrm(z): gx = np.gradient(z, axis=1) * ppx; gy = (np.roll(z, -1, 0) - np.roll(z, 1, 0)) / 2 * ppy; return birim(np.stack([-gx, gy, np.ones_like(gx)], 2))
D1 = np.clip(cp * (.35 + .65 * a)[:, None], 0, 1).reshape(PH_, -1, 3); D2 = np.clip(cp * (.62 + .38 * a)[:, None], 0, 1).reshape(PH_, -1, 3); from scipy.ndimage import gaussian_filter as gf
hz2 = gf(hz2, .7, mode='wrap'); Image.fromarray((np.concatenate([D1, D2], 1) * 255).astype('u1')).save(AR + 'palet_d.png'); Image.fromarray(((np.concatenate([nrm(hz2), nrm((g2.reshape(PH_, -1) - .5) * .0022)], 1) * .5 + .5) * 255).astype('u1')).save(AR + 'palet_n.png'); say('palet')
import pickle; pickle.dump(dict(PAR=[{k: v for k, v in q.items() if k != 'g'} for q in PAR]), open(AR + 'tank_uv.pkl', 'wb')); say('bitti')

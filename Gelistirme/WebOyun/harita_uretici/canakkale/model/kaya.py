# KayaKit: Ucurum_A/B/C, KiyiKaya_A/B – Poly Haven taramaları (CC0) azaltılıp krem kireçtaşına boyanır; tek atlas 2048²
import subprocess
from kit import *; from ciz import *
from scipy.ndimage import gaussian_filter as gf
D = KOK + '/indir/kaya/'; AR = KOK + '/ara/'
KAY = dict(c2=('namaqualand_cliff_02', '2k', (0, 0, 1408, 1408), [9000, 2200, 420]), c1=('namaqualand_cliff_01', '2k', (1408, 0, 2048, 640), [5200, 1300, 260]), b4=('namaqualand_boulder_04', '1k', (1408, 640, 2048, 1280), [1500, 380, 90]), b2=('namaqualand_boulder_02', '1k', (1408, 1280, 2048, 1920), [1300, 320, 80]))
YM = (0, 1408, 1408, 2048)  # etek ve onarım yaması: 60 px/m, üç düzlemden izdüşüm
def oku(ad):
    j = json.load(open(D + ad + '.gltf')); b = open(D + ad + '.bin', 'rb').read(); p = j['meshes'][0]['primitives'][0]
    def ac(i): a = j['accessors'][i]; v = j['bufferViews'][a['bufferView']]; n = dict(SCALAR=1, VEC2=2, VEC3=3, VEC4=4)[a['type']]; t = {5126: '<f4', 5123: '<u2', 5125: '<u4'}[a['componentType']]; return np.frombuffer(b, t, a['count'] * n, v.get('byteOffset', 0) + a.get('byteOffset', 0)).reshape(-1, n)
    return ac(p['attributes']['POSITION']), ac(p['attributes']['NORMAL']), ac(p['attributes']['TEXCOORD_0']), ac(p['indices']).reshape(-1, 3).astype('u4')
def boya(q, nn, k, H, W):
    g1, g2, g3 = gurultu(q, 3.2, 71, 3), gurultu(q, .7, 72, 4), gurultu(q, .16, 73, 3); eg = q[:, 1] + (g1 - .5) * 1.6 + .10 * q[:, 0]; kat = gurultu(np.c_[eg * 0, eg, eg * 0], .55, 74, 3); ince = gurultu(np.c_[eg * 0, eg + (g2 - .5) * .12, eg * 0], .11, 75, 2)
    c = karis(renk('a5937a')[None], renk('c3b69e')[None], puruz(.35, .65, kat)); c = karis(c, renk('b08a62'), puruz(.58, .74, kat * .55 + g1 * .45) * .55); c = c * (.86 + .28 * ince)[:, None] * (.86 + .28 * g2)[:, None]
    oy = puruz(.25, .85, nn[:, 1]); c = karis(c, renk('9b815c') * (.8 + .4 * g3)[:, None], oy * puruz(.40, .62, g2) * .75)  # düzlüklerde toprak
    ak = gurultu(np.c_[q[:, 0], q[:, 1] * .10, q[:, 2]], .38, 76, 3); c = c * (1 - .26 * puruz(.55, .75, ak) * (1 - oy))[:, None]
    if k[0] == 'c': c = karis(c, renk('5b5042') * (.8 + .4 * g2)[:, None], puruz(1.1, .3, q[:, 1] + (g2 - .5) * .7) * .72)  # su çizgisi üstü ıslak kuşak
    return np.asarray(Image.fromarray((np.clip(c, 0, 1).reshape(H // 2, W // 2, 3) * 255).astype('u1')).resize((W, H), Image.BICUBIC), 'f4') / 255
if __name__ == '__main__':
    M = {}; 
    for k, (ad, bo, yer, h) in KAY.items(): P, N, U, F = oku(ad); M[k] = (P, N, U, F); P.astype('<f4').tofile(AR + k + '_p.bin'); np.c_[N, U % 1 if U.max() > 1.01 else U].astype('<f4').tofile(AR + k + '_a.bin'); F.tofile(AR + k + '_i.bin')
    subprocess.run(['node', KOK + '/kod/kayasade.mjs', json.dumps({k: v[3] for k, v in KAY.items()})], check=True)
    AT = np.zeros((2048, 2048, 3), 'f4'); NM = np.zeros((2048, 2048, 3), 'f4'); L = {}
    for k, (ad, bo, (x0, y0, x1, y1), h) in KAY.items():
        P, N, U, F = M[k]; W, H = x1 - x0, y1 - y0; im = np.asarray(Image.open(D + f'{ad}_diff_{bo}.jpg').convert('RGB').resize((W, H), Image.LANCZOS), 'f4') / 255; nm = np.asarray(Image.open(D + f'{ad}_nor_gl_1k.jpg').convert('RGB').resize((W, H), Image.LANCZOS), 'f4') / 255 * 2 - 1
        L[k] = [np.fromfile(AR + f'{k}_l{d}.bin', '<u4').reshape(-1, 3) for d in range(3)]; f0 = L[k][0]; t, b = tara((U % 1)[f0] if U.max() > 1.01 else U[f0], W // 2, H // 2); m = t >= 0; p = np.zeros((H // 2, W // 2, 3)); p[m] = (P[f0[t[m]]] * b[m][:, :, None]).sum(1); n3 = np.zeros((H // 2, W // 2, 3)); n3[m] = birim((N[f0[t[m]]] * b[m][:, :, None]).sum(1)); p, n3 = genislet(p, m), genislet(n3, m); q = p.reshape(-1, 3); nn = n3.reshape(-1, 3)
        c = boya(q, nn, k, H, W)
        l = gri(im); l = l / np.maximum(gf(l, 60), .05); l = np.clip(l, .35, 1.7) ** .95; ren = im / np.maximum(gri(im)[..., None], .05); c = c * l[..., None] * (1 + (ren / ren.reshape(-1, 3).mean(0) - 1) * .12); AT[y0:y1, x0:x1] = c; NM[y0:y1, x0:x1] = nm
        u = U % 1 if U.max() > 1.01 else U; M[k] = (P, N, np.c_[(x0 + np.clip(u[:, 0], .001, .999) * W) / 2048, (y0 + np.clip(u[:, 1], .001, .999) * H) / 2048], F); print(k, 'uv', U.min(0), U.max(0), 'dolu', m.mean().round(2))
    x0, y0, x1, y1 = YM; W, H = x1 - x0, y1 - y0; yy, xx = np.mgrid[0:H // 2, 0:W // 2] * 2 / 60.; q = np.stack([xx.ravel(), 3 + yy.ravel(), 0 * xx.ravel()], 1); c = boya(q, np.tile(A([0, 0, 1.]), (len(q), 1)), 'b', H, W); im = np.asarray(Image.open(KOK + '/indir/marble_cliff_01_d.jpg').convert('RGB').resize((704, 704), Image.LANCZOS), 'f4') / 255; nm = np.asarray(Image.open(KOK + '/indir/marble_cliff_01_n.jpg').convert('RGB').resize((704, 704), Image.LANCZOS), 'f4') / 255 * 2 - 1; ds = lambda a: np.tile(a, (1, 2, 1))[:H, :W]; l = gri(ds(im)); l = np.clip(l / np.maximum(gf(l, 60), .05), .35, 1.7) ** .95; AT[y0:y1, x0:x1] = c * l[..., None]; NM[y0:y1, x0:x1] = ds(nm)
    Image.fromarray((np.clip(AT, 0, 1) * 255).astype('u1')).save(AR + 'kaya_d.png'); Image.fromarray(((birim(NM) * .5 + .5) * 255).astype('u1')).save(AR + 'kaya_n.png')
    def al(k, d, s=(1, 1, 1), yaw=0., t=(0, 0, 0), ton=1.):
        P, N, U, _ = M[k]; F = L[k][d]; s = A(s, F8); R = donY(yaw); X = (P[F].reshape(-1, 3) * s) @ R.T + A(t, F8); n = birim((N[F].reshape(-1, 3) / s)) @ R.T; u = U[F].reshape(-1, 2)
        if np.prod(s) < 0: r = lambda a: a.reshape(-1, 3, a.shape[-1])[:, ::-1].reshape(-1, a.shape[-1]); X, n, u = r(X), r(n), r(u)
        return [X, n, u, np.full((len(X), 3), ton)]
    def yuv(X):  # (m,3,3) -> atlas uv: üç düzlemden izdüşüm, yama içinde
        n = np.cross(X[:, 1] - X[:, 0], X[:, 2] - X[:, 0]); e = np.abs(n).argmax(1)[:, None]; x, y, z = X[..., 0], X[..., 1], X[..., 2]; va = (11 - y) * 60; va = va - 300 * (va.max(1, keepdims=True) > 636); u = np.where(e == 0, (y + 4) * 60, (x + 11.7) * 60); v = np.where(e == 2, va, (z + 9) * 50); return np.stack([(YM[0] + np.clip(u, 2, 1405)) / 2048, (YM[1] + np.clip(v, 2, 637)) / 2048], -1)
    def onar(q):  # azaltma sonrası 2 katı aşan üçgenleri yamadan boya
        from parca import yogun; X, U = q[0].reshape(-1, 3, 3), q[2].reshape(-1, 3, 2).copy(); al, s1, s2, *_ = yogun(X, U * 2048); k = (s1 > 2 * np.maximum(s2, 1e-9)) & (al > 1e-9); U[k] = yuv(X[k]); print('    onar', int(k.sum()), '/', len(k), '%%%.1f alan' % (100 * al[k].sum() / al.sum())); return [q[0], q[1], U.reshape(-1, 2), q[3]]
    def etek(q, y0=.9, der=3.):  # açık kenarı suyun altına (alt) ya da araziye (yan/üst) uzat
        X = q[0].reshape(-1, 3, 3); kul, te = np.unique(np.round(X.reshape(-1, 3) * 500).astype(np.int64), axis=0, return_inverse=True); T = te.ravel().reshape(-1, 3); E = {}
        for i, f in enumerate(T):
            for a, b in ((0, 1), (1, 2), (2, 0)): E[(f[a], f[b])] = (i, a, b)
        P = []
        for (a, b), (i, s, t) in E.items():
            if (b, a) in E or a == b: continue
            p, r = X[i, s], X[i, t]; d = A([0, -der, 0]) if max(p[1], r[1]) <= y0 else A([0, -2.2, -3.6]); P += [p, p + d, r + d, p, r + d, r]
        if not P: return q
        P = A(P); f = P.reshape(-1, 3, 3); g_ = birim(np.cross(f[:, 1] - f[:, 0], f[:, 2] - f[:, 0])); return [np.concatenate([q[0], P]), np.concatenate([q[1], np.repeat(g_, 3, 0)]), np.concatenate([q[2], yuv(f).reshape(-1, 2)]), np.concatenate([q[3], np.full((len(P), 3), .85)])]
    bir = lambda *Q: [np.concatenate(p) for p in zip(*Q)]; MOD = dict(Ucurum_A=lambda d: bir(etek(al('c2', d, (1, 1.05, 1))), al('b4', d, (2.5, 2.0, 1.9), .5, (7.4, -1.0, -.9), .95), al('b2', d, (1.9, 2.1, 1.7), 2.9, (4.9, -.55, 1.5), .93), al('b4', min(d + 1, 2), (1.7, 1.6, 1.5), 2.3, (10.0, -.9, -1.4), .95)), Ucurum_B=lambda d: etek(al('c1', d, (1.75, 1.75, 1.6))), Ucurum_C=lambda d: bir(etek(al('c2', d, (-.92, 1.36, 1.0), 0., (0, 0, 0), .97)), al('b4', d, (2.2, 2.3, 1.8), 2.0, (-6.9, -1.0, -.9), .95), al('b2', d, (1.8, 2.2, 1.7), .3, (-4.4, -.55, 1.5), .93), al('b2', min(d + 1, 2), (1.6, 1.9, 1.6), 1.7, (-9.2, -.6, -1.3), .95)),
        KiyiKaya_A=lambda d: bir(al('b4', d, (1.35, 1.25, 1.3), .4, (0, -.25, 0)), al('b2', min(d + (d < 2), 2), (.7, .8, .7), 2.0, (1.9, -.10, .9), .95), al('b4', min(d + (d < 2), 2), (.42, .4, .42), 3.6, (-1.7, -.12, 1.2), .93)), KiyiKaya_B=lambda d: bir(al('b2', d, (1.7, 1.7, 1.7), .1, (0, -.15, 0)), al('b4', min(d + (d < 2), 2), (.62, .5, .66), 1.2, (-2.2, -.12, .7), .95), al('b2', min(d + (d < 2), 2), (-.6, .7, .6), 1.4, (2.2, -.05, .8), .94)))
    g = Glb(); jp = lambda k, q, b: (Image.open(AR + k + '.png').convert('RGB').resize((b, b), Image.LANCZOS).save(AR + k + '.jpg', quality=q), AR + k + '.jpg')[1]; m0 = g.malzeme('kaya', g.doku(jp('kaya_d', 90, 2048)), g.doku(jp('kaya_n', 90, 1024)), None, .95, 0.); OL = {}; T0 = {}
    for ad, f in MOD.items():
        ko = g.dugum(ad); uc = []
        for d in range(3):
            q = onar(f(d)); isn = Isin(q[0], np.arange(len(q[0])).reshape(-1, 3)); il, te = kaynat(q[0], q[1], np.zeros((len(q[0]), 2))); a = ao(isn, q[0][il], q[1][il], 32, 2.2, kay=.03, zemin=-3.)[te]; q[3] = np.clip(q[3] * (.34 + .66 * np.clip(a * 1.1, 0, 1))[:, None], 0, 1); me, u = g.ag(f'{ad}_LOD{d}', [(*q, m0)]); g.dugum(f'{ad}_LOD{d}', me, ata=ko); uc.append(u); T0[ad, d] = q
        X = T0[ad, 0][0]; X = X[X[:, 1] > -1.]; OL[ad] = dict(tur='kaya', dosya='KayaKit.glb', kutu=[[round(float(v), 3) for v in X.min(0)], [round(float(v), 3) for v in X.max(0)]], lod=[f'{ad}_LOD{d}' for d in range(3)], ucgen=uc, malzeme=['kaya']); print(ad, OL[ad]['kutu'], uc)
    json.dump(OL, open(AR + 'kaya_olcu.json', 'w')); print(g.yaz(KOK + '/ham/KayaKit.glb') // 1024, 'KB')
    ac = lambda f: np.asarray(Image.open(AR + f).convert('RGB'), 'f4') / 255; DK = dict(renk=ac('kaya_d.png'), normal=ac('kaya_n.png')); im = []
    for ad, k, h in (('Ucurum_A', (4, 4, 17), (0, 3, 0)), ('Ucurum_B', (4, 4, 14), (0, 3.6, 0)), ('Ucurum_C', (-3, 4, 18), (0, 4.6, 0)), ('KiyiKaya_A', (2, 2.4, 6), (0, .7, 0)), ('KiyiKaya_B', (2, 2.4, 6), (0, .5, 0)), ('Ucurum_A', (-14, 9, 9), (0, 3, -1))): im.append(ciz([(*T0[ad, 0], DK)], k, h, 640, 480, 46, gunes=(.55, .6, .6), zemin=-.1, zr=(.25, .33, .36)))
    im2 = Image.new('RGB', (1920, 960)); [im2.paste(q, (i % 3 * 640, i // 3 * 480)) for i, q in enumerate(im)]; im2.save(KOK + '/../g/O_kaya_ham.jpg', quality=88)

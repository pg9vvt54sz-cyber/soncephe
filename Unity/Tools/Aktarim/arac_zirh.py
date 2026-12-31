#!/usr/bin/env python3
"""Zırhlı araç, çöl tankı ve askeri kamyonun gövdesi: yırtık ağ yerine sıfırdan kurulan, kenarı kırık (pahlı) düzgün levhalar.
Düğüm adları ve yerleri (Kasa, Kule, Namlu_Mil, Namlu, Teker_i, Kokpit …) aynı kalır; iç mekân ve ölçüler değişmez. Kaynak: TEMEL kaydı.
  python3 arac_zirh.py [ZirhliArac] [TankCol] [AskeriKamyon]"""
import sys, os, json, numpy as np
from PIL import Image
from scipy import ndimage as nd
from scipy.spatial import ConvexHull
import arac_ic_kesim as K, arac_parca as PR, arac_parlat as AP
A, KOK = AP.A, AP.KOK; yt = PR.yonelt
ek = lambda *L: np.concatenate([x for x in L if x is not None and len(x)])
def ayna(V): V = V.copy(); V[:, :, 0] *= -1; V[:, :, 3] *= -1; return V[:, ::-1]
def iki(V): return ek(V, ayna(V))
def tasi(V, t): V = V.copy(); V[:, :, :3] += t; return V

def zirh(n, b=.018):
    """Noktaların dışbükey zarfı; her kenar b kadar kırılır, köşe normalleri kırık boyunca döner."""
    n = np.array(n, float); H = ConvexHull(n, qhull_options='QJ1e-7'); g = {}
    for q, e in zip(H.simplices, H.equations):
        for a in g:
            if np.dot(a[:3], e[:3]) > .9995 and abs(a[3] - e[3]) < .004: g[a] |= set(q); break
        else: g[tuple(e)] = set(q)
    P, N = [], []
    for e, s in g.items():
        k = np.array(e[:3]); q = n[list(s)]; c = q.mean(0); u = np.cross(k, [0, 1, 0] if abs(k[1]) < .9 else [1, 0, 0]); u /= np.linalg.norm(u); v = np.cross(k, u); p2 = np.stack([(q - c) @ u, (q - c) @ v], 1); h = ConvexHull(p2, qhull_options='QJ1e-7'); p2 = p2[h.vertices]; m = len(p2); ic = []
        d = np.roll(p2, -1, 0) - p2; L = np.linalg.norm(d, axis=1); d /= L[:, None]; nr = np.stack([-d[:, 1], d[:, 0]], 1); bb = min(b, .3 * min(np.ptp(p2 @ x) for x in nr))
        for i in range(m):   # komşu iki kenar içeri alınır, kesişimleri yeni köşe
            a, z = i - 1, i; M = np.array([nr[a], nr[z]]); r = np.array([nr[a] @ p2[a] + bb, nr[z] @ p2[z] + bb]); w = np.linalg.lstsq(M, r, rcond=None)[0] if abs(np.linalg.det(M)) > .02 else p2[i] + nr[z] * bb; ic.append(w)
        for w in ic: P.append(c + u * w[0] + v * w[1]); N.append(k)
    P, N = np.array(P), np.array(N); H = ConvexHull(P, qhull_options='QJ1e-7'); return yt(PR.yuz(P[H.simplices], N[H.simplices]))
def kt(x, y, z, b=.012): return zirh([(a, c, d) for a in x for c in y for d in z], b)
def don(V, m, R): V = PR.dondur(V, np.asarray(R).T); V[:, :, :3] += m; return V
def lev(m, n, w, h, t, b=.008, x=0, y=0, sek=None):
    """n yönüne bakan levha: w en, h boy, t kalınlık; x, y düzlem içinde kayma; sek: köşeleri kesik."""
    k = sek or 0; q = [(-w / 2 + k, -h / 2), (w / 2 - k, -h / 2), (w / 2, -h / 2 + k), (w / 2, h / 2 - k), (w / 2 - k, h / 2), (-w / 2 + k, h / 2), (-w / 2, h / 2 - k), (-w / 2, -h / 2 + k)] if k else [(-w / 2, -h / 2), (w / 2, -h / 2), (w / 2, h / 2), (-w / 2, h / 2)]
    return don(zirh([(a + x, c + y, z) for a, c in q for z in (-.01, t)], b), m, PR.bak(n))
def boru(a, b, r, n=12, r2=None):
    a, b = np.array(a, float), np.array(b, float); L = np.linalg.norm(b - a); r2 = r if r2 is None else r2; V = PR.cevir([(0, .0005), (.0, r * .8), (r * .2, r), (L - r2 * .2, r2), (L, r2 * .8), (L, .0005)], n, keskin=(1, 4)); d = (b - a) / L; u = np.cross(d, [0, 1, 0] if abs(d[1]) < .9 else [1, 0, 0]); u /= np.linalg.norm(u); V = PR.dondur(V, np.stack([d, u, np.cross(d, u)], 1)); V[:, :, :3] += a; return V
def yol(L, r, n=10): return ek(*[boru(a, b, r, n) for a, b in zip(L[:-1], L[1:])])
def disk(m, n, prof, k=24, keskin=()): V = PR.zcevir(prof, k, keskin); return don(V, m, PR.bak(n) if abs(np.asarray(n, float)[1]) < .95 else np.array([[1., 0, 0], [0, 0, -1], [0, 1, 0]]))
def civ(m, n, r=.012): return disk(m, n, [(0, r), (r * .55, r * .95), (r * .7, r * .6), (r * .7, .0005)], 6, (1, 2))
def civler(a, b, n, adet, r=.012): a, b = np.array(a, float), np.array(b, float); return ek(*[civ(a + (b - a) * t, n, r) for t in np.linspace(0, 1, adet)])
def izgara(m, n, w, h, adet, cer=.03):
    """Havalandırma: çerçeve ve eğik kanatlar; arkası koyu."""
    R = PR.bak(n); G = [lev(m, n, w, cer, .035, .006, 0, h / 2), lev(m, n, w, cer, .035, .006, 0, -h / 2), lev(m, n, cer, h, .035, .006, w / 2), lev(m, n, cer, h, .035, .006, -w / 2)]
    for i in range(adet): y = -h / 2 + (i + .5) * h / adet; c, s = np.cos(.7), np.sin(.7); q = PR.dondur(kt((-w / 2, w / 2), (-.004, .004), (-.024, .024), .003), np.array([[1, 0, 0], [0, c, -s], [0, s, c]])); q = tasi(q, [0, y, .014]); G.append(don(q, m, R))
    return ek(*G), lev(m, n, w, h, .002, .001)
def kapak(m, r, menteşe=1):
    """Üstte yuvarlak kapak: halka, kubbe, kol, menteşe."""
    G = [disk(m, (0, 1, 0), [(-.02, r * 1.1), (.018, r * 1.1), (.03, r * 1.05), (.03, r * .97), (.014, r * .95), (.02, r * .93), (.042, r * .84), (.050, .0005)], 32, (1, 3, 4)), kt((m[0] - .05, m[0] + .05), (m[1], m[1] + .05), (m[2] - r * 1.2, m[2] - r * .9), .01)]
    return ek(*G), yol([(m[0] - .07, m[1] + .035, m[2] + r * .4), (m[0] - .07, m[1] + .08, m[2] + r * .4), (m[0] + .07, m[1] + .08, m[2] + r * .4), (m[0] + .07, m[1] + .035, m[2] + r * .4)], .009, 8)
def periskop(m, yon=(0, 0, 1), w=.17):
    n = np.array(yon, float); y = np.array([0, 1., 0]); x = np.cross(y, n); q = lambda a, b, c: np.array(m) + x * a + y * b + n * c; G = zirh([q(a, b, c) for a in (-w / 2, w / 2) for b, c in ((-.02, .06), (.05, .065), (.105, .03), (.105, -.05), (-.02, -.06))], .008); return G, lev(q(0, .042, .062), n + y * .1, w * .78, .05, .006, .002)
def far(m, n, r):   # yuvarlak lamba
    return {'gri': [disk(m, n, [(-.05, r * .7), (-.03, r), (.012, r * 1.03), (.022, r), (.026, r * .93), (.014, r * .86)], 28), disk(m, n, [(.014, r * .86), (-.01, r * .5), (-.018, .0005)], 28)], 'farcam': [disk(m, n, [(.015, r * .87), (.028, r * .62), (.034, r * .3), (.036, .0005)], 28)]}
def stop(m, n, w, h): return {'koyu': [lev(m, n, w + .024, h + .024, .02, .005)], 'stop': [lev(m, n, w * .62, h, .036, .006, -w * .19)], 'sinyal': [lev(m, n, w * .33, h, .036, .006, w * .335)]}
def halat(a, b, r=.02, sark=.03):
    t = np.linspace(0, 1, 9); a, b = np.array(a, float), np.array(b, float); return yol([a + (b - a) * u + [0, -sark * 4 * u * (1 - u), 0] for u in t], r, 8)
def bidon(m, n):
    R = PR.bak(n); L = [zirh([(x, y, z) for x in (-.17, .17) for y in (-.23, .20) for z in (0, .15)], .025), kt((-.13, .13), (.19, .235), (.04, .11), .012), PR.dondur(kt((-.012, .012), (-.20, .17), (.146, .158), .004), np.eye(3))]; return ek(*[don(v, m, R) for v in L])
def kanca(m, n): R = PR.bak(n); return don(ek(kt((-.045, .045), (-.05, .05), (-.01, .03), .008), yol([(0, .03, .03), (0, .03, .09), (0, -.01, .115), (0, -.045, .09), (0, -.045, .05)], .016, 8)), m, R)

def agir_teker(r, w, yon, jr=.56, bijon=8):
    """Arazi lastiği: iri tırnak, çelik jant. Dış yüz +x."""
    h = w / 2; R = r * .945; las = [PR.cevir([(-.92 * h, jr * r), (-h, .66 * r), (-1.02 * h, .80 * r), (-.95 * h, .90 * r), (-.80 * h, R), (.80 * h, R), (.95 * h, .90 * r), (1.02 * h, .80 * r), (h, .66 * r), (.92 * h, jr * r)], 48), PR.cevir([(-.3 * h, .02), (-.3 * h, jr * r)], 24, ters=-1)]; n = 26
    for i in range(n):
        for s in (1, -1):   # ok biçimli tırnaklar
            t = zirh([(s * x, y, z) for x, z in ((.02 * h, .0), (.02 * h, .075 * r), (.97 * h, .055 * r), (.97 * h, .135 * r)) for y in ((R - .02) if x < .5 * h else (.90 * r - .03), r if x < .5 * h else .955 * r)], .006); las.append(PR.dondur(t, PR.donx(2 * np.pi * (i + (.5 if s > 0 else 0)) / n)))
    jan = [PR.cevir([(.92 * h, jr * r), (1.0 * h, (jr - .01) * r), (.95 * h, (jr - .04) * r), (.55 * h, (jr - .07) * r), (.42 * h, .36 * r), (.60 * h, .30 * r), (.62 * h, .22 * r), (.70 * h, .20 * r), (.98 * h, .16 * r), (1.05 * h, .10 * r), (1.05 * h, .0005)], 40, keskin=(1, 2, 8, 9))]; koy = []
    for i in range(bijon): a = 2 * np.pi * i / bijon; koy.append(tasi(PR.cevir([(0, .019), (.030, .019), (.036, .012), (.036, .0005)], 6, keskin=(1, 2)), [.60 * h, .255 * r * np.cos(a), .255 * r * np.sin(a)])); koy.append(PR.dondur(PR.kutu(np.array([.475 * h, .435 * r, 0]), (.02 * h, .03 * r, .05 * r), pah=.5), PR.donx(a + np.pi / bijon)))
    o = {'lastik': ek(*las), 'kamo': jan[0], 'koyu': ek(*koy)}; return o if yon > 0 else {k: ayna(v) for k, v in o.items()}

# ---- dokular: kendini yineleyen kamuflaj
def gur(b, sig, t):
    r = np.random.RandomState(t); g = nd.gaussian_filter(r.randn(b, b), sig, mode='wrap'); return (g - g.mean()) / g.std()
def kamo(yol_, taban, L, t, kir=.05):
    b = 1024; c = np.ones((b, b, 3)) * taban
    for i, (rk, sig, es) in enumerate(L): g = gur(b, sig, t + i) + .22 * gur(b, sig / 4, t + 50 + i); m = np.clip((g - es) / .10, 0, 1)[..., None]; c = c * (1 - m) + np.array(rk, float) * m
    c *= (1 + kir * gur(b, 40, t + 90) + kir * .5 * gur(b, 6, t + 91) + .012 * gur(b, .8, t + 92))[..., None]; Image.fromarray(c.clip(0, 255).round().astype('u1')).save(yol_, quality=93, subsampling=0)
def dokular():
    D = KOK + '/Dokular/'; kamo(D + 'kamo_yesil.jpg', (84, 97, 62), [((48, 58, 38), 62, .35), ((92, 70, 47), 58, .75), ((30, 33, 28), 40, 1.45)], 11); kamo(D + 'kamo_col.jpg', (193, 163, 116), [((150, 112, 72), 60, .55), ((214, 190, 146), 52, .9), ((112, 88, 62), 36, 1.6)], 23); kamo(D + 'kamo_haki.jpg', (82, 92, 56), [((74, 83, 50), 70, .4)], 37, .045)
MAL = {   # renk (doğrusal), metal, parlaklık, ışıma
    'koyu': ((.022, .023, .022), .1, .42, None), 'metal': ((.16, .16, .155), .85, .55, None), 'cam': ((.010, .016, .020), .35, .97, None), 'far': ((.80, .85, .90), .1, .96, (1.1, 1.2, 1.3)), 'farcam': ((.42, .46, .50), .55, .95, (.07, .075, .08)), 'gri': ((.55, .56, .58), .9, .72, None), 'stop': ((.34, .006, .010), .15, .9, (.05, 0, 0)),
    'sinyal': ((.75, .22, .01), .1, .92, (.16, .04, 0)), 'taban': ((.012, .012, .014), .3, .6, None), 'lastik': ((.016, .016, .016), 0, .28, None), 'ahsap': ((.20, .115, .055), 0, .35, None), 'branda': ((.085, .095, .045), 0, .12, None), 'pas': ((.10, .045, .022), .4, .3, None)}
KAMO = {'ZirhliArac': ('kamo_yesil', 2.6, .27), 'TankCol': ('kamo_col', 2.8, .24), 'AskeriKamyon': ('kamo_haki', 2.4, .32)}

class Kur:
    def __init__(s, ad):
        s.ad = ad; s.J, s.B = AP.glb(AP.temel(A + ad + '.glb')); s.N = s.J['nodes']; s.Y = AP.Yazici(s.J, s.B); s.ka = next(n for n in s.N if n['name'] == 'Kasa'); s.m = {}
        if s.N[-1]['name'] == K.AD: s.ka['children'].remove(len(s.N) - 1); s.N.pop(); s.J['meshes'].pop()
    def bul(s, ad): return next((n for n in s.N if n['name'] == ad), None)
    def doku(s, ad): s.J['images'].append({'uri': f'../Dokular/{ad}.jpg', 'mimeType': 'image/jpeg'}); s.J['textures'].append({'source': len(s.J['images']) - 1}); return {'index': len(s.J['textures']) - 1}
    def mal(s, k):
        if k not in s.m:
            if k == 'kamo': d, _, pz = KAMO[s.ad]; m = {'name': 'govde_kamo', 'pbrMetallicRoughness': {'baseColorTexture': s.doku(d), 'metallicFactor': .05, 'roughnessFactor': 1 - pz}}
            elif k == 'plaka': m = {'name': 'plaka', 'pbrMetallicRoughness': {'baseColorTexture': s.doku('plakalar'), 'metallicFactor': 0, 'roughnessFactor': .4}}
            else: c, me, pz, isi = MAL[k]; m = {'name': 'ek_' + k, 'pbrMetallicRoughness': {'baseColorFactor': [*c, 1], 'metallicFactor': me, 'roughnessFactor': round(1 - pz, 3)}, **({'emissiveFactor': list(isi)} if isi else {})}
            s.J['materials'].append(m); s.m[k] = len(s.J['materials']) - 1
        return s.m[k]
    def uv(s, V):   # kutu izdüşümü: kamuflaj levhadan levhaya sürer
        ol = KAMO[s.ad][1]; n = np.abs(V[:, :, 3:6].sum(1)); e = n.argmax(1); p = V[:, :, :3]; V = V.copy(); V[:, :, 6] = np.where((e == 0)[:, None], p[:, :, 2], p[:, :, 0]) / ol; V[:, :, 7] = np.where((e == 1)[:, None], p[:, :, 2], p[:, :, 1]) / ol; return V
    def ag(s, ad, D, kayma=(0, 0, 0)):
        pr = []; t = 0
        for k, v in D.items():
            v = ek(*v) if isinstance(v, list) else v; v = s.uv(v) if k == 'kamo' else v; v = v.copy(); v[:, :, :3] -= kayma; pr.append(s.Y.parca(v, s.mal(k))); t += len(v)
        s.J['meshes'].append({'name': ad, 'primitives': pr}); print(f'     {ad}: {t} yüz'); return len(s.J['meshes']) - 1
    def koy(s, dugum, D, kayma=(0, 0, 0)):
        """Düğümün çizilen her şeyi yeni ağla değişir (alt düğümlerden adı 'tut'takiler kalır)."""
        dugum['mesh'] = s.ag(dugum['name'], D, kayma)
    def ekle(s, ust, ad, D, kayma=(0, 0, 0)): s.N.append({'name': ad, 'mesh': s.ag(ad, D, kayma)}); ust.setdefault('children', []).append(len(s.N) - 1)
    def sok(s, ust, *adlar):
        c = ust.get('children', []); ust['children'] = [i for i in c if s.N[i]['name'] not in adlar]
        if not ust['children']: ust.pop('children')
    def tekerler(s, r, w, dis, **k):
        me = {}
        for n in s.N:
            if n['name'].startswith('Teker_'):
                t = n['translation']; yon = 1 if t[0] > 0 else -1; t[0] = yon * (dis - w / 2); q = s.N[s.N[n['children'][0]]['children'][0]]
                if yon not in me: me[yon] = s.ag('Teker', agir_teker(r, w, yon, **k))
                q['mesh'] = me[yon]
    def yaz(s): B2 = AP.topla(s.J, s.B); K.yaz(A + s.ad + '.glb', s.J, B2)

def zirhli():
    s = Kur('ZirhliArac'); k = lambda L: [(x * i, y, z) for x, y, z in L for i in (1, -1)]; G, D = {}, []; ekl = lambda *q: G.update(PR.kat(G, *q))
    # tekne: üst (kuşaktan tavana), alt (tekerler arası), orta yan
    ust = k([(1.16, 1.60, 3.06), (1.10, 1.40, 2.98), (1.12, 2.55, 1.44), (1.12, 2.52, -2.72), (1.40, 1.92, -2.94), (1.36, 1.36, -2.80), (1.58, 1.90, 2.05), (1.58, 1.92, -2.62), (1.46, 1.36, 2.36), (1.46, 1.36, -2.62)]); alt = k([(.80, 1.42, 2.92), (.80, 1.02, 2.62), (.70, .68, 2.05), (.70, .68, -2.25), (.80, 1.05, -2.70), (.80, 1.42, -2.78)]); orta = k([(1.50, 1.40, .84), (1.50, 1.40, -1.06), (1.42, .84, .58), (1.42, .84, -.82), (.75, .74, .58), (.75, .74, -.82), (.75, 1.40, .84), (.75, 1.40, -1.06)])
    ekl({'kamo': [zirh(ust, .028), zirh(alt, .03), zirh(orta, .025)]})
    on = np.array([0, 1.62, .95]); on = on / np.linalg.norm(on); Oz = lambda y, x=0: np.array([x, y, 3.06 - (y - 1.60) * 1.62 / .95])   # ön levha
    yn = np.array([.65, .46, 0]); yn = yn / np.linalg.norm(yn); Yz = lambda y, z: np.array([1.58 - (y - 1.90) * .46 / .65, y, z])   # üst yan levha
    an = np.array([1.62, .0, 0]); Az = lambda y, x=0: np.array([x, y, -2.94 + ((y - 1.92) * .22 / .60 if y > 1.92 else (1.92 - y) * .25)]); arn = np.array([0, .22, -.60]); arn = arn / np.linalg.norm(arn)
    P = {'kamo': [], 'koyu': [], 'cam': [], 'metal': []}
    for x in (.52, -.52):   # zırhlı ön camlar
        m = Oz(2.26, x); P['kamo'].append(lev(m, on, .80, .46, .045, .014, sek=.06)); P['cam'].append(lev(m, on, .68, .34, .052, .006, sek=.04)); P['koyu'].append(lev(m, on, .72, .38, .048, .004, sek=.05)); P['kamo'].append(ek(*[civ(m + PR.bak(on).T @ [a, b, .045], on, .013) for a in (-.36, -.12, .12, .36) for b in (-.205, .205)])); P['koyu'].append(don(ek(boru((-.05, -.20, .06), (.20, .10, .062), .007, 8), boru((.02, .02, .064), (.28, -.02, .064), .006, 8)), m, PR.bak(on)))
    P['kamo'] += [lev(Oz(1.93), on, 1.55, .30, .028, .01, sek=.05), lev(Oz(2.26), on, .10, .46, .05, .01)]; P['koyu'].append(ek(*[lev(Oz(1.93), on, .34, .014, .034, .004, i * .42, j * .06) for i in (-1, 1) for j in (-1, 0, 1)]))
    for z, w in ((.36, .62), (-.62, .46)): m = Yz(2.20, z); Q = lev(m, yn, w + .13, .43, .04, .012, sek=.05); P['kamo'].append(iki(Q)); P['koyu'].append(iki(lev(m, yn, w + .05, .35, .044, .004, sek=.04))); P['cam'].append(iki(lev(m, yn, w, .30, .048, .005, sek=.03))); P['kamo'].append(iki(ek(*[civ(m + PR.bak(yn).T @ [a * (w / 2 + .045), b, .04], yn, .012) for a in (-1, 0, 1) for b in (-.195, .195)])))
    for z in (-1.52, -2.24): g, d = izgara(Yz(2.21, z), yn, .56, .42, 7); P['kamo'].append(iki(g)); P['koyu'].append(iki(d))
    # yan kapılar, aralıklar, tutamaklar, menteşeler
    al = np.array([1., 0, 0]); al2 = np.array([.54, -.12, 0]); al2 = al2 / np.linalg.norm(al2); Al = lambda y, z: np.array([1.58 - (1.90 - y) * .12 / .54, y, z])
    for z0, z1 in ((.78, -.10), (-.16, -1.0)):
        for a, b in (((z0, 1.44), (z0, 1.86)), ((z1, 1.44), (z1, 1.86)), ((z0, 1.44), (z1, 1.44))): p, q = Al(a[1], a[0]), Al(b[1], b[0]); P['koyu'].append(iki(boru(p + al2 * .002, q + al2 * .002, .008, 6)))
        zc = (z0 + z1) / 2; P['metal'].append(iki(yol([Al(1.70, zc + .12) + al * .0, Al(1.70, zc + .12) + al * .05, Al(1.70, zc - .12) + al * .05, Al(1.70, zc - .12)], .011, 8))); P['kamo'].append(iki(ek(*[boru(Al(y, z0 - .0) + al * .012, Al(y + .10, z0) + al * .012, .022, 10) for y in (1.50, 1.72)])))
        P['kamo'].append(iki(lev(Al(1.63, zc), al2, .66, .30, .018, .008, sek=.05)))
    P['kamo'].append(iki(ek(kt((1.42, 1.60), (1.86, 1.945), (-2.66, 2.12), .012))))   # kuşak çıtası
    P['kamo'].append(iki(civler(Al(1.42, 2.1), Al(1.42, -2.5), al, 24, .012))); P['kamo'].append(iki(civler(Yz(2.47, 1.3), Yz(2.47, -2.6), yn, 22, .012)))
    # basamak, çamurluk, yakıt bidonu, takım
    P['koyu'].append(iki(ek(kt((1.36, 1.56), (.70, .735), (-.55, .45), .008), *[kt((1.38, 1.42), (.72, .92), (z, z + .04), .006) for z in (-.5, .4)])))
    for z, r1 in ((1.54, .80), (-1.79, .80)): V = PR.cevir([(1.02, r1), (1.62, r1), (1.63, r1 - .015), (1.62, r1 - .03), (1.02, r1 - .03)], 18, -1.02, 1.02, keskin=(1, 3)); V[:, :, 1] += .62; V[:, :, 2] += z; P['koyu'].append(iki(V))
    P['koyu'].append(iki(ek(kt((1.02, 1.52), (.42, 1.02), (-2.66, -2.635), .006), kt((1.00, 1.54), (1.0, 1.05), (-2.68, -2.62), .008))))
    P['kamo'].append(ek(bidon(Az(2.18, .92), arn), bidon(Az(2.18, -.92), arn))); P['koyu'].append(iki(lev(Az(2.18, .92), arn, .40, .035, .165, .006, 0, -.02)))
    # arka kapılar
    for x in (.33, -.33): P['kamo'].append(lev(Az(1.64, x), (0, -.25, -1), .60, .52, .05, .014, sek=.05)); P['kamo'].append(lev(Az(2.18, x), arn, .60, .50, .045, .014, sek=.05)); P['metal'].append(yol([Az(1.95, x * .55) + [0, 0, -.05], Az(1.95, x * .55) + [0, 0, -.11], Az(1.72, x * .55) + [0, 0, -.13], Az(1.72, x * .55) + [0, 0, -.06]], .012, 8)); P['cam'].append(lev(Az(2.26, x), arn, .26, .13, .055, .006, sek=.02)); P['kamo'].append(ek(*[boru(Az(y, np.sign(x) * .64) + [0, 0, -.05], Az(y + .12, np.sign(x) * .64) + [0, 0, -.045], .022, 10) for y in (1.52, 1.76, 2.05, 2.28)]))
    # tavan: kapaklar, periskoplar, kutular, anten, egzoz
    for x in (.56, -.56): g, t = kapak((x, 2.545, .98), .27); P['kamo'].append(g); P['metal'].append(t); q = [periskop((x + a, 2.54, 1.36), (a * 1.2, 0, 1) / np.linalg.norm((a * 1.2, 0, 1))) for a in (-.24, 0, .24)]; P['kamo'] += [g for g, _ in q]; P['cam'] += [c for _, c in q]
    P['kamo'].append(ek(*[kt((x - .22, x + .22), (2.50, 2.60), (z - .34, z + .34), .016) for x in (.78, -.78) for z in (-1.62,)], kt((-.62, .62), (2.50, 2.575), (-2.55, -1.95), .016))); P['koyu'].append(ek(*[kt((-.52, .52), (2.57, 2.585), (z, z + .05), .004) for z in np.linspace(-2.48, -2.06, 6)]))
    P['kamo'].append(iki(boru((1.02, 2.50, -2.35), (1.02, 2.62, -2.35), .035, 12))); P['koyu'].append(iki(boru((1.02, 2.60, -2.35), (1.04, 4.05, -2.62), .008, 6, .003)))
    P['pas'] = [ek(boru((-1.44, 2.02, -1.10), (-1.44, 2.02, -2.55), .075, 16), boru((-1.44, 2.02, -2.50), (-1.52, 2.10, -2.78), .05, 12))]; P['koyu'].append(tasi(ek(*[kt((-.09, .09), (-.09, .09), (z, z + .03), .01) for z in (-1.35, -1.85, -2.35)]), [-1.44, 2.02, 0]))
    P['metal'].append(ek(halat((1.30, 1.76, 2.62), (-1.30, 1.76, 2.62), .016, .02))) if 0 else None
    # ön: lambalar ve koruyucuları, kancalar, vinç, aynalar, plaka
    for i in (1, -1):
        m = np.array([i * .98, 1.70, 2.86]); P['kamo'].append(zirh([(i * x, y, z) for x in (.78, 1.18) for y, z in ((1.58, 3.02), (1.84, 2.98), (1.90, 2.60), (1.62, 2.70))], .016)); ekl(far((i * .90, 1.71, 3.01), (0, 0, 1), .085), far((i * 1.09, 1.71, 3.01), (0, 0, 1), .055)); P['sinyal'] = P.get('sinyal', []) + [lev((i * 1.24, 1.70, 2.92), (i * .5, 0, 1), .10, .07, .03, .008)]
        P['metal'].append(ek(*[yol([(i * a, 1.60, 3.06), (i * a, 1.60, 3.13), (i * a, 1.82, 3.10), (i * a, 1.86, 2.96)], .010, 8) for a in (.80, .99, 1.18)], boru((i * .80, 1.66, 3.13), (i * 1.18, 1.66, 3.13), .009, 8), boru((i * .80, 1.77, 3.115), (i * 1.18, 1.77, 3.115), .009, 8)))
        P['koyu'].append(kanca((i * .62, 1.22, 2.80), (0, -.3, 1))); P['koyu'].append(kanca((i * .62, 1.20, -2.76), (0, -.3, -1)))
        P['koyu'].append(yol([(i * 1.40, 2.05, 1.62), (i * 1.72, 2.16, 1.70), (i * 1.72, 2.36, 1.70)], .012, 8)); P['kamo'].append(lev((i * 1.74, 2.36, 1.71), (0, 0, 1), .19, .30, .035, .012, sek=.03)); P['cam'].append(lev((i * 1.74, 2.36, 1.69), (0, 0, -1), .165, .27, .012, .003, sek=.025))
        ekl(stop((i * 1.20, 1.52, -2.86), (0, -.1, -1), .26, .10))
    P['koyu'].append(ek(kt((-.30, .30), (1.16, 1.30), (2.70, 2.90), .012), boru((-.24, 1.23, 2.91), (.24, 1.23, 2.91), .035, 12))); P['metal'].append(yol([(.0, 1.23, 2.93), (.0, 1.18, 2.98), (0, 1.13, 2.95)], .018, 8))
    # aks ve kardan
    P['koyu'].append(ek(*[boru((-1.0, .62, z), (1.0, .62, z), .075, 14) for z in (1.54, -1.79)], *[disk((0, .62, z + .15), (0, 0, 1), [(-.35, .06), (-.24, .17), (-.06, .17), (.05, .06), (.05, .0005)], 18) for z in (1.54, -1.79)], *[iki(boru((.78, .60, z), (.86, 1.20, z - .10), .05, 12)) for z in (1.42, 1.70, -1.67, -1.95)]))
    ekl(P, PR.plaka('ZirhliArac', np.array([0, 1.50, 3.045]), (0, -.18, 1)), PR.plaka('ZirhliArac', np.array([0, 1.27, -2.80]), (0, -.1, -1)))
    s.sok(s.bul('Dugum1'), 'Scene'); s.ekle(s.bul('Dugum1'), 'Tekne', G, (0, .38, 0)); s.tekerler(.62, .42, 1.46, jr=.55)
    kule_makineli(s, (0, 2.694595225091031, -.48)); s.yaz()

def kule_makineli(s, k0):
    k0 = np.array(k0); G = {'kamo': [], 'koyu': [], 'cam': [], 'metal': []}; se = lambda x, y, z: [(a * i, b, c) for a, b, c in ((x, y, z),) for i in (1, -1)]
    T = {'koyu': [disk((0, 2.60, -.48), (0, 1, 0), [(0, .86), (.10, .86), (.13, .83), (.13, .0005)], 40, (1, 2))], 'kamo': [disk((0, 2.60, -.48), (0, 1, 0), [(0, .92), (.06, .92), (.075, .90), (.075, .80)], 40, (1, 2))]}; s.bul('Kule_Taban')['mesh'] = None
    c = s.bul('Kule_Taban'); c.pop('mesh', None); c.pop('children', None); s.ekle(c, 'Kule_Taban_ag', T, k0)
    q = [p for t in ((.34, .06, .74), (.30, .40, .52), (.74, .06, .26), (.60, .44, .16), (.76, .06, -.52), (.62, .46, -.48), (.52, .06, -.92), (.44, .44, -.80)) for p in se(*t)]; G['kamo'].append(zirh(q, .022))
    G['kamo'] += [kt((-.46, .46), (.10, .36), (-1.12, -.84), .02), kt((-.05, .05), (.30, .36), (.40, .66), .01)]; G['koyu'].append(ek(*[boru((-.44, y, -1.10), (.44, y, -1.10), .012, 8) for y in (.14, .23, .32)]))
    g, t = kapak((.26, .455, -.32), .22); G['kamo'].append(g); G['metal'].append(t)
    for a in np.linspace(-1.2, 1.2, 5): n = (np.sin(a), 0, np.cos(a)); g, c = periskop((.26 + n[0] * .31, .43, -.32 + n[2] * .31), n, .13); G['kamo'].append(g); G['cam'].append(c)
    G['kamo'] += [kt((-.44, -.16), (.42, .70), (-.02, .30), .018), boru((-.30, .40, .14), (-.30, .46, .14), .10, 20)]; G['cam'] += [lev((-.30, .58, .30), (0, 0, 1), .19, .15, .012, .004), lev((-.44, .58, .16), (-1, 0, 0), .10, .08, .008, .003)]
    for i in (1, -1):   # sis havanları
        for j in range(3): a = np.array([i * (.66 + .02 * j), .16 + .05 * j, .18 - .14 * j]); d = np.array([i * .75, .45, .55]); d /= np.linalg.norm(d); G['koyu'].append(boru(a, a + d * .20, .042, 14)); G['metal'].append(boru(a + d * .195, a + d * .203, .030, 12))
        G['kamo'].append(kt(sorted((i * .60, i * .76)), (.08, .30), (-.20, .26), .012)); G['kamo'].append(ek(*[civ((i * (.755 - .002), .12, z), (i, .3, 0), .012) for z in np.linspace(-.48, .10, 6)]))
    G['koyu'].append(boru((-.40, .44, -.72), (-.40, .52, -.72), .025, 10)); G['koyu'].append(boru((-.40, .52, -.72), (-.42, 1.55, -.86), .007, 6, .003))
    s.sok(s.bul('Kule'), 'Parca2'); s.ekle(s.bul('Kule'), 'Kule_Govde', G)
    n = s.bul('Namlu'); n.pop('mesh', None); n.pop('children', None); N_ = {'kamo': [kt((-.19, .19), (-.16, .16), (-.12, .16), .02), disk((0, 0, .14), (0, 0, 1), [(0, .13), (.10, .12), (.14, .09), (.16, .07)], 24, (1,))], 'koyu': [disk((0, 0, .28), (0, 0, 1), [(0, .062), (.50, .055), (.52, .044), (1.40, .038), (1.41, .036)], 24, (1, 2)), disk((0, 0, 1.68), (0, 0, 1), [(0, .040), (.02, .060), (.10, .060), (.12, .052), (.14, .060), (.23, .060), (.255, .052), (.255, .026), (.10, .024)], 24, (1, 2, 3, 4, 5, 6, 7)), boru((.11, .06, .10), (.11, .06, .72), .018, 10)], 'metal': [kt((-.13, .13), (.14, .19), (-.08, .10), .01)]}; s.ekle(n, 'Namlu_ag', N_)

def palet(s, taraf, x0, x1, daire):
    """Palet: teğet yaylarla çevrilen yol, eşit aralıklı baklalar; UV2/UV3 sıradaki baklanın yeri ve yönü (SC_Palet, _Bakla 1)."""
    L = []; n = len(daire); T = []
    for i in range(n):   # saat yönü (+z öne): önden aşağı, arkaya, yukarı, öne
        (za, ya, ra), (zb, yb, rb) = daire[i], daire[(i + 1) % n]; d = np.array([zb - za, yb - ya]); uz = np.linalg.norm(d); d /= uz; nr = np.array([-d[1], d[0]]); s_ = (ra - rb) / uz; c_ = np.sqrt(1 - s_ * s_); m = nr * c_ + d * s_; T.append((np.array([za, ya]) + m * ra, np.array([zb, yb]) + m * rb, m))
    for i in range(n):
        z, y, r = daire[i]; a0 = np.arctan2(T[i - 1][2][1], T[i - 1][2][0]); a1 = np.arctan2(T[i][2][1], T[i][2][0]); da = -((a0 - a1) % (2 * np.pi)); k = max(2, int(abs(da) * r / .02)); L += [np.array([z, y]) + r * np.array([np.cos(a0 + da * t), np.sin(a0 + da * t)]) for t in np.linspace(0, 1, k)]; L += [T[i][0] + (T[i][1] - T[i][0]) * t for t in np.linspace(0, 1, max(3, int(np.linalg.norm(T[i][1] - T[i][0]) / .02)))[1:-1]]
    L = np.array(L); q = np.concatenate([L, L[:1]]); u = np.concatenate([[0], np.cumsum(np.linalg.norm(np.diff(q, axis=0), axis=1))]); ad = round(u[-1] / .17); adim = u[-1] / ad; yer = lambda t: np.array([np.interp(t % u[-1], u, q[:, j]) for j in (0, 1)]); xm, w = (x0 + x1) / 2, x1 - x0
    # bakla: yerel eksen x = en, y = dışa, z = yol yönü
    b = ek(kt((-w / 2, w / 2), (-.012, .032), (-.080, .080), .008), PR.kutu(np.array([-w * .265, .042, 0]), (w * .205, .016, .062), pah=.8), PR.kutu(np.array([w * .265, .042, 0]), (w * .205, .016, .062), pah=.8), PR.kutu(np.array([0, -.045, 0]), (.016, .045, .022), pah=.6), boru((-w / 2 - .012, .012, .085), (w / 2 + .012, .012, .085), .014, 5)); V = []
    def poz(i): p0, p1 = yer(i * adim - .06), yer(i * adim + .06); p = (yer(i * adim) + (p0 + p1) / 2) / 2; t = p1 - p0; t /= np.linalg.norm(t); dz = np.array([0, t[1], t[0]]); dy = np.array([0, t[0], -t[1]]); return np.array([xm, p[1], p[0]]), np.stack([np.cross(dy, dz), dy, dz], 1)
    for i in range(ad):
        (p, R), (p2, R2) = poz(i), poz(i + 1); a = np.zeros((len(b), 3, 16)); v = b if np.linalg.det(R) > 0 else b[:, ::-1]; a[:, :, :3] = v[:, :, :3] @ R.T + p; a[:, :, 3:6] = v[:, :, 3:6] @ R.T; a[:, :, 8:11] = v[:, :, :3] @ R2.T + p2; a[:, :, 12:15] = v[:, :, 3:6] @ R2.T; V.append(a)
    print(f'     palet {taraf}: {ad} bakla, adım {adim * 1000:.0f} mm'); return np.concatenate(V)
def parca_uv23(s, V, mt):
    T, ix = np.unique(np.round(V.reshape(-1, V.shape[-1]), 5).astype('<f4'), axis=0, return_inverse=True); ix = ix.reshape(-1); p = T[:, :3].copy(); e = lambda a, t: s.Y.ekle(a.copy(), t, 5126, 34962); return {'attributes': {'POSITION': s.Y.ekle(p, 'VEC3', 5126, 34962, min=p.min(0).tolist(), max=p.max(0).tolist()), 'NORMAL': e(T[:, 3:6], 'VEC3'), 'TEXCOORD_0': e(T[:, 6:8], 'VEC2'), '_UV2': e(T[:, 8:12], 'VEC4'), '_UV3': e(T[:, 12:16], 'VEC4')}, 'indices': s.Y.ekle(ix.astype('<u4'), 'SCALAR', 5125, 34963), 'material': mt}

def tank():
    s = Kur('TankCol'); k = lambda L: [(x * i, y, z) for x, y, z in L for i in (1, -1)]; P = {'kamo': [], 'koyu': [], 'cam': [], 'metal': [], 'pas': []}; G = {}; ekl = lambda *q: G.update(PR.kat(G, *q)); m = P['kamo']
    # tekne ve palet üstü
    m.append(zirh(k([(.86, .92, 2.42), (.86, .52, 1.95), (.86, .42, 1.6), (.86, .42, -2.5), (.86, .62, -2.95), (.86, 1.36, -3.02), (.86, 1.34, 1.42)]), .025))
    m.append(zirh(k([(1.42, 1.34, 1.40), (1.42, 1.18, 1.86), (1.42, 1.13, 1.86), (1.42, 1.13, -2.98), (1.42, 1.40, -2.98), (1.42, 1.34, .4), (1.42, 1.40, -1.75)]), .02))
    m.append(zirh(k([(1.0, 1.36, -1.72), (1.0, 1.47, -1.80), (1.0, 1.47, -2.98), (1.0, 1.36, -3.02)]), .02))
    on = np.array([0, 1.0, .42]); on = on / np.linalg.norm(on); O_ = lambda z, x=0: np.array([x, .92 + (2.42 - z) * .42, z])
    m += [lev(O_(1.98), on, 1.40, .72, .03, .012, sek=.06), lev(O_(1.62), on, 1.5, .06, .06, .01)]; m.append(civler(O_(1.70, -.64) + on * .03, O_(1.70, .64) + on * .03, on, 9, .013)); m.append(civler(O_(2.26, -.64) + on * .03, O_(2.26, .64) + on * .03, on, 9, .013))
    for i in (1, -1):
        m.append(zirh([(i * x, y, z) for x in (.88, 1.43) for y, z in ((1.13, 1.84), (1.17, 1.84), (1.04, 2.30), (.80, 2.52), (.78, 2.49), (1.00, 2.26))], .008)); m.append(zirh([(i * x, y, z) for x in (.88, 1.43) for y, z in ((1.13, -2.96), (1.17, -2.96), (1.06, -3.18), (.84, -3.34), (.82, -3.31), (1.02, -3.15))], .008))
        for j, (z0, z1) in enumerate(((1.84, .92), (.88, -.04), (-.08, -1.0), (-1.04, -1.96), (-2.0, -2.94))):   # yan zırh levhaları
            m.append(zirh([(i * x, y, z) for x in (1.435, 1.475) for y, z in ((1.30, z0), (1.30, z1), (.62 if j < 4 else .76, z1), (.62 if j else .80, z0))], .010)); m.append(ek(*[civ((i * 1.475, y, z), (i, 0, 0), .016) for z in (z0 - .10, z1 + .10) for y in (1.22, .92)])); P['metal'].append(yol([(i * 1.47, 1.02, (z0 + z1) / 2 + .09), (i * 1.505, 1.02, (z0 + z1) / 2 + .09), (i * 1.505, 1.02, (z0 + z1) / 2 - .09), (i * 1.47, 1.02, (z0 + z1) / 2 - .09)], .009, 8))
        P['koyu'].append(kt(sorted((i * 1.440, i * 1.462)), (.50, .64), (-1.96, 1.80), .006))
        m += [kt(sorted((i * 1.06, i * 1.38)), (1.36, 1.52), (z - .32, z + .32), .014) for z in (-.25, -1.05, -2.35)]; P['koyu'].append(ek(*[kt(sorted((i * 1.05, i * 1.39)), (1.35, 1.525), (z + a, z + a + .03), .004) for z in (-.25, -1.05, -2.35) for a in (-.2, .17)]))
        for z in (1.0,): P['metal'].append(ek(boru((i * 1.18, 1.38, .30), (i * 1.18, 1.38, 1.25), .018, 10), kt(sorted((i * 1.12, i * 1.24)), (1.365, 1.40), (1.18, 1.40), .008)))   # kürek
        P['metal'].append(halat((i * 1.0, 1.05, 2.30), (i * 1.0, 1.36, .75), .018, 0)); P['koyu'].append(ek(kanca((i * .56, .74, 2.26), (0, -.4, 1)), kanca((i * .56, .74, -3.0), (0, -.2, -1))))
        b = O_(1.86, i * .72) + on * .02; m.append(zirh([(i * x, y, z) for x in (.56, .90) for y, z in ((1.12, 2.06), (1.34, 2.04), (1.36, 1.80), (1.14, 1.84))], .012)); ekl(far((i * .66, 1.235, 2.07), (0, 0, 1), .075), far((i * .81, 1.235, 2.07), (0, 0, 1), .05)); P['metal'].append(ek(*[yol([(i * a, 1.12, 2.10), (i * a, 1.13, 2.17), (i * a, 1.35, 2.15), (i * a, 1.38, 1.96)], .009, 8) for a in (.56, .735, .90)], boru((i * .56, 1.24, 2.165), (i * .90, 1.24, 2.165), .008, 8)))
        ekl(stop((i * 1.12, 1.27, -2.985), (0, 0, -1), .24, .085)); P['sinyal'] = P.get('sinyal', []) + [lev((i * 1.24, 1.02, 2.33), (0, .7, 1), .10, .05, .03, .006)]
    # motor kapağı, egzoz, arka
    for x in (-.5, .5): g, d = izgara((x, 1.472, -2.40), (0, 1, .001), .78, .86, 11); m.append(g); P['koyu'].append(d)
    g, d = izgara((0, 1.13, -3.0), (0, 0, -1), 1.05, .30, 6); m.append(g); P['koyu'].append(d); P['pas'].append(iki(ek(boru((.70, 1.12, -2.96), (.70, 1.12, -3.12), .075, 16)))); P['koyu'].append(iki(boru((.70, 1.12, -3.10), (.70, 1.12, -3.125), .058, 14)))
    m.append(ek(boru((-.62, .72, -3.10), (.62, .72, -3.10), .13, 24), *[kt((x - .02, x + .02), (.56, .88), (-3.24, -2.94), .006) for x in (-.4, .4)]))   # arka varil
    g, t = kapak((.52, 1.335, 1.05), .25); m.append(g); P['metal'].append(t); q = [periskop((.52 + a, 1.34, 1.36), np.array([a, 0, 1]) / np.linalg.norm([a, 0, 1])) for a in (-.22, 0, .22)]; m += [g for g, _ in q]; P['cam'] += [c for _, c in q]
    # yol tekerleri tek ağda döner (_Bakla 2), palet baklaları yürür (_Bakla 1)
    te = [(z, .335, .295) for z in (1.42, .79, .16, -.47, -1.10, -1.73, -2.32)]; one, ark = (2.02, .66, .27), (-2.70, .66, .30)
    for i, t in ((1, 'sol'), (-1, 'sag')):
        x0, x1 = .93, 1.37; V = palet(s, t, *(sorted((i * x0, i * x1))), [(one[0], one[1], one[2] + .012), (1.42, .335, .307), (-2.32, .335, .307), (ark[0], ark[1], ark[2] + .012)]); R = []
        for z, y, r in [*te, one, ark]:
            for a in (.075, -.075):   # çift teker; iç tekerin göbeği görünmez
                g = PR.cevir([(-.055, r * .72), (-.055, r * .97), (-.045, r), (.045, r), (.055, r * .97), (.055, r * .72), (.035, r * .70)], 26, keskin=(5,)); d_ = [g, PR.cevir([(.035, r * .74), (.030, r * .62), (.0, r * .50), (.012, r * .30), (.05, r * .26), (.06, r * .12), (.06, .0005)], 26), PR.cevir([(-.04, .0005), (-.04, r * .74)], 20, ters=-1)] + [tasi(PR.cevir([(0, .014), (.02, .013), (.02, .0005)], 6, keskin=(1,)), [.022, r * .38 * np.cos(q), r * .38 * np.sin(q)]) for q in np.arange(8) * np.pi / 4]
                d_ = d_ if a > 0 else d_[:1] + d_[2:3]
                d_ += [PR.dondur(kt((-.03, .03), (r - .02, r + .035), (-.02, .02), .006), PR.donx(q * 2 * np.pi / 13)) for q in range(13)] if (z, y, r) == ark else []
                rn = [0] + [1] * (len(d_) - 1); ek_ = []
                for v, c in zip(d_, rn): v = tasi(v, [a, 0, 0]); v = v if i > 0 else ayna(v); v = tasi(v, [i * (x0 + x1) / 2, y, z]); w = np.zeros((len(v), 3, 16)); w[:, :, :8] = v; w[:, :, 8] = y; w[:, :, 9] = z; w[:, :, 10] = 1 / r; w[:, :, 15] = c; ek_.append(w)
                R += ek_
        R = np.concatenate(R); c = R[:, 0, 15] > .5; R[:, :, 15] = 0; Mt = []
        for ad, rk, bk, pz in (('boya_palet', (.055, .050, .044), 1, .45), ('boya_teker_lastik', (.018, .018, .018), 2, .25), ('boya_teker', (.42, .30, .16), 2, .40)): s.J['materials'].append({'name': ad, 'pbrMetallicRoughness': {'baseColorFactor': [*rk, 1], 'metallicFactor': .5 if bk == 1 else 0, 'roughnessFactor': 1 - pz}, 'extras': {'sc': {'sh': 'SC_Palet', 'sayi': {'_Bakla': bk}}}}); Mt.append(len(s.J['materials']) - 1)
        for ad, V_, mt in (('palet_' + t, V, Mt[0]), ('tekerlastik_' + t, R[~c], Mt[1]), ('tekerjant_' + t, R[c], Mt[2])): s.J['meshes'].append({'name': ad, 'primitives': [parca_uv23(s, V_, mt)]}); s.N.append({'name': ad, 'mesh': len(s.J['meshes']) - 1}); s.ka['children'].append(len(s.N) - 1); print(f'     {ad}: {len(V_)} yüz')
        P['koyu'].append(ek(*[boru((i * .84, y, z), (i * (x0 + x1) / 2, y, z), .05, 10) for z, y, r in [*te, one, ark]], kt(sorted((i * .84, i * .90)), (.40, 1.15), (-2.6, 1.9), .01)))
    ekl(P, PR.plaka('TankCol', O_(2.40) + [0, -.13, .02], (0, -.45, 1)), PR.plaka('TankCol', np.array([0, 1.40, -3.035]), (0, 0, -1)))
    s.sok(s.ka, 'Parca2'); s.ekle(s.ka, 'Tekne', G)
    # kule
    k0 = np.array([0, 0, -.35]); c = s.bul('Kule_Taban'); c.pop('mesh', None); c.pop('children', None); s.ekle(c, 'Kule_Taban_ag', {'kamo': [disk((0, 1.33, -.35), (0, 1, 0), [(0, .98), (.05, .98), (.07, .96), (.07, .5)], 48, (1, 2))]})
    T = {'kamo': [], 'koyu': [], 'cam': [], 'metal': []}; m = T['kamo']; m.append(zirh(k([(.42, 1.42, .92), (.36, 1.86, .60), (1.02, 1.42, .30), (.84, 1.98, .02), (1.10, 1.42, -.60), (.92, 2.06, -.55), (1.04, 1.44, -1.42), (.88, 2.06, -1.38), (.40, 1.90, .50)]), .025)); m.append(zirh(k([(.92, 1.50, -1.38), (.82, 2.02, -1.36), (.86, 1.52, -1.86), (.78, 1.98, -1.84)]), .02))
    for i in (1, -1):   # ek zırh yanakları
        q = np.array([[i * .50, 1.50, .92], [i * .44, 1.84, .66], [i * 1.06, 1.50, .34], [i * .90, 1.90, .12]]); n = np.cross(q[1] - q[0], q[2] - q[0]); n /= np.linalg.norm(n); n *= np.sign(n[2]); m.append(zirh([p + n * a for p in q for a in (-.02, .06)], .014)); m.append(ek(*[civ(q.mean(0) + (p - q.mean(0)) * .82 + n * .06, n, .016) for p in q]))
        yn = np.array([i * .62, .17, 0]); yn /= np.linalg.norm(yn); m += [lev((i * 1.02, 1.74, z), yn, .62, .42, .05, .014, sek=.05) for z in (-.32, -1.02)]; m.append(ek(*[civ(np.array([i * 1.02, 1.74, z]) + PR.bak(yn).T @ [a, b, .05], yn, .015) for z in (-.32, -1.02) for a in (-.25, .25) for b in (-.15, .15)]))
        for j in range(4): a = np.array([i * (1.02 + .015 * j), 1.58 + .045 * j, .20 - .115 * j]); d = np.array([i * .8, .42, .5]); d /= np.linalg.norm(d); T['koyu'].append(boru(a, a + d * .19, .040, 14)); T['metal'].append(boru(a + d * .186, a + d * .194, .028, 12))
        T['koyu'].append(ek(*[boru((i * .92, y, -1.86), (i * .92, y, -2.16), .012, 8) for y in (1.52, 1.72, 1.92)]))
    T['koyu'].append(ek(*[boru((-.92, y, -2.16), (.92, y, -2.16), .012, 8) for y in (1.52, 1.72, 1.92)], *[boru((x, 1.52, -2.16), (x, 1.92, -2.16), .010, 8) for x in np.linspace(-.92, .92, 7)], *[boru((x, 1.52, -1.84), (x, 1.52, -2.16), .010, 8) for x in np.linspace(-.92, .92, 7)]))
    T['branda'] = [boru((-.80, 1.62, -2.01), (-.05, 1.62, -2.01), .10, 18), boru((-.80, 1.80, -2.0), (-.10, 1.80, -2.0), .075, 16)]; m += [bidon((x, 1.76, -1.88), (0, 0, -1)) for x in (.25, .66)]
    # komutan kubbesi, nişancı görüşü, makineli
    m.append(disk((.44, 2.04, -.62), (0, 1, 0), [(0, .40), (.10, .39), (.115, .37), (.115, .30)], 36, (1, 2))); g, t = kapak((.44, 2.155, -.62), .25); m.append(g); T['metal'].append(t)
    for a in np.arange(8) * np.pi / 4: n = np.array([np.sin(a), 0, np.cos(a)]); g, c_ = periskop(np.array([.44, 2.13, -.62]) + n * .335, n, .15); m.append(g); T['cam'].append(c_)
    g, t = kapak((-.44, 2.055, -.72), .25); m.append(g); T['metal'].append(t); m.append(kt((-.62, -.26), (1.94, 2.26), (-.12, .20), .02)); T['cam'] += [lev((-.44, 2.12, .20), (0, 0, 1), .26, .17, .012, .004)]; m.append(kt((-.64, -.24), (2.24, 2.275), (-.14, .24), .01))
    q0 = np.array([-.44, 2.10, -.40]); T['koyu'].append(ek(boru(q0, q0 + [0, .26, 0], .03, 12), kt((-.485, -.395), (2.34, 2.45), (-.72, -.18), .012), boru((-.44, 2.40, -.18), (-.44, 2.41, .62), .017, 12), boru((-.44, 2.40, -.18), (-.44, 2.405, .16), .030, 12), kt((-.60, -.485), (2.30, 2.44), (-.52, -.34), .01), *[boru((-.44 + a, 2.38, -.70), (-.44 + a, 2.40, -.84), .010, 8) for a in (-.05, .05)]))
    T['koyu'] += [boru((-.70, 2.02, -1.52), (-.70, 2.12, -1.52), .025, 10), boru((-.70, 2.12, -1.52), (-.73, 3.05, -1.70), .007, 6, .003), boru((.70, 2.02, -1.52), (.70, 2.12, -1.52), .025, 10), boru((.70, 2.12, -1.52), (.73, 2.80, -1.70), .007, 6, .003)]; m.append(disk((0, 2.05, -1.35), (0, 1, 0), [(0, .07), (.16, .06), (.24, .09), (.26, .08), (.26, .0005)], 20, (1,)))
    s.sok(s.bul('Kule'), 'Parca3'); s.ekle(s.bul('Kule'), 'Kule_Govde', T, k0)
    nm = s.bul('Namlu_Mil'); s.sok(nm, 'Parca4'); s.ekle(nm, 'Mil', {'kamo': [zirh([(x, y, z) for x in (-.30, .30) for y, z in ((-.24, -.10), (.20, -.12), (-.20, .22), (.14, .24), (0, .30))], .025), disk((0, 0, .26), (0, 0, 1), [(0, .19), (.10, .18), (.16, .14), (.17, .11)], 28, (1, 2))], 'koyu': [disk((.20, .05, .24), (0, 0, 1), [(0, .035), (.05, .032), (.05, .012)], 14, (1,))]})
    n = s.bul('Namlu'); n.pop('mesh', None); n.pop('children', None); s.ekle(n, 'Namlu_ag', {'kamo': [disk((0, 0, .30), (0, 0, 1), [(0, .115), (.30, .108), (.32, .100), (.72, .096), (.74, .102), (.78, .102), (.80, .096), (1.02, .094), (1.04, .135), (1.08, .145), (1.36, .145), (1.40, .135), (1.42, .092), (1.74, .088), (1.76, .094), (1.80, .094), (1.82, .086), (2.30, .080), (2.31, .092), (2.40, .092), (2.41, .078), (2.44, .074), (2.44, .058), (2.0, .056)], 32, (1, 2, 3, 4, 5, 6, 7, 11, 12, 13, 14, 15, 16, 17, 18, 19, 20, 21, 22))], 'koyu': [kt((-.03, .03), (.09, .125), (2.64, 2.70), .006)]}); s.yaz()

def kamyon():
    s = Kur('AskeriKamyon'); k = lambda L: [(x * i, y, z) for x, y, z in L for i in (1, -1)]; P = {'kamo': [], 'koyu': [], 'cam': [], 'metal': []}; m = P['kamo']; G = {}; ekl = lambda *q: G.update(PR.kat(G, *q))
    # kabin: alt gövde, direkler, tavan (camlar koyu ve parlak)
    m.append(zirh(k([(.98, .98, 1.92), (.98, .98, .74), (1.00, 2.02, .74), (1.00, 2.02, 1.96), (1.00, 1.5, 1.98)]), .03)); m.append(zirh(k([(1.0, 2.0, .74), (1.0, 2.0, 1.96), (.90, 2.68, .78), (.90, 2.68, 1.70)]), .03)); m.append(zirh(k([(.94, 2.66, .70), (.94, 2.66, 1.78), (.86, 2.77, .80), (.86, 2.77, 1.62)]), .03))
    on = np.array([0, .26, .68]); on /= np.linalg.norm(on); O_ = lambda y, x=0: np.array([x, y, 1.96 - (y - 2.0) * .26 / .68]); yn = np.array([.68, .10, 0]); yn /= np.linalg.norm(yn); Y_ = lambda y, z: np.array([1.0 - (y - 2.0) * .10 / .68, y, z])
    for x in (.44, -.44): P['koyu'].append(lev(O_(2.35, x), on, .82, .54, .012, .005, sek=.07)); P['cam'].append(lev(O_(2.35, x), on, .76, .48, .018, .004, sek=.06)); P['koyu'].append(don(ek(boru((-.24, -.27, .03), (.10, .10, .032), .008, 8), boru((-.10, .16, .034), (.24, .0, .034), .008, 8)), O_(2.35, x), PR.bak(on)))
    for t in (1, -1):
        w = lambda V: V if t > 0 else ayna(V); P['koyu'].append(w(lev(Y_(2.33, 1.27), yn, .80, .52, .012, .005, sek=.06))); P['cam'].append(w(lev(Y_(2.33, 1.27), yn, .74, .46, .018, .004, sek=.05)))
        for a, b in (((1.76, 1.02), (1.76, 2.02)), ((.80, 1.02), (.80, 2.02)), ((1.76, 1.02), (.80, 1.02))): P['koyu'].append(w(boru((.985 if a[1] < 1.5 else 1., a[1], a[0]), (.985 if b[1] < 1.5 else 1.0, b[1], b[0]), .007, 6)))
        P['metal'].append(w(yol([(.99, 1.86, .98), (1.04, 1.86, .98), (1.04, 1.86, .86), (.99, 1.86, .86)], .010, 8))); m.append(w(ek(*[boru((1.0, y, 1.77), (1.0, y + .12, 1.77), .02, 10) for y in (1.18, 1.80)]))); m.append(w(lev((.992, 1.52, 1.28), (1, .02, 0), .70, .52, .014, .008, sek=.06)))
        P['koyu'].append(w(yol([(.98, 2.46, 1.80), (1.28, 2.50, 1.98), (1.28, 2.06, 1.98), (1.0, 2.04, 1.96)], .011, 8))); m.append(w(lev((1.29, 2.28, 1.995), (0, 0, 1), .19, .36, .03, .012, sek=.03))); P['cam'].append(w(lev((1.29, 2.28, 1.985), (0, 0, -1), .165, .33, .012, .003, sek=.025)))
        # ön çamurluk, basamak, depo
        V = PR.cevir([(.80, .74), (1.22, .74), (1.235, .725), (1.235, .66), (1.22, .66), (1.22, .70), (.80, .70)], 22, -1.12, 1.25, keskin=(1, 2, 3, 4, 5)); V[:, :, 1] += .53; V[:, :, 2] += 2.06; m.append(w(V)); m.append(w(zirh([(x, y, z) for x in (.60, 1.20) for y, z in ((1.10, 2.62), (1.26, 2.58), (1.24, 3.26), (.92, 3.34), (.90, 2.80))], .03)))
        P['koyu'].append(w(ek(kt((.80, 1.20), (.52, .56), (.86, 1.42), .008), kt((.80, 1.16), (.78, .82), (.86, 1.36), .008), *[kt((1.02, 1.06), (.54, .98), (z, z + .03), .006) for z in (.90, 1.32)])))
        m.append(w(boru((.92, .80, .62), (.92, .80, -.12), .24, 28))); P['koyu'].append(w(ek(*[disk((.92, .80, z), (0, 0, 1), [(-.02, .247), (.02, .247), (.02, .235)], 28, (1,)) for z in (.45, .05)])))
        ekl({a: [w(b) for b in v] for a, v in far((.93, 1.12, 3.33), (0, -.05, 1), .115).items()}); P['sinyal'] = P.get('sinyal', []) + [w(disk((1.06, 1.27, 3.10), (0, .6, 1), [(-.02, .045), (.02, .043), (.03, .03), (.032, .0005)], 18))]
        P['metal'].append(w(ek(*[yol([(x, .98, 3.38), (x, .98, 3.47), (x, 1.24, 3.45), (x, 1.27, 3.30)], .009, 8) for x in (.82, .93, 1.04)]))); P['koyu'].append(w(kanca((.62, .80, 3.55), (0, 0, 1))))
        ekl({a: [w(b) for b in v] for a, v in stop((.90, .91, -3.505), (0, 0, -1), .26, .10).items()}); P['koyu'].append(w(ek(kt((.78, 1.22), (.36, 1.02), (-2.80, -2.775), .006), kt((.76, 1.24), (1.0, 1.05), (-2.82, -2.75), .008), boru((.80, 1.03, -2.78), (1.10, 1.30, -2.78), .015, 8))))
        # arka çamurluklar
        V = PR.cevir([(.78, .66), (1.20, .66), (1.21, .645), (1.20, .63), (.78, .63)], 14, -.80, .80, keskin=(1, 3)); P['koyu'].append(w(ek(*[tasi(V, [0, .53, z]) for z in (-.88, -2.03)])))
    # kaput, ızgara, tampon
    m.append(zirh(k([(.66, 1.0, 1.9), (.66, 1.0, 3.30), (.64, 1.52, 3.34), (.60, 1.80, 3.24), (.74, 1.62, 1.92), (.70, 1.98, 1.94), (.40, 1.88, 3.20), (.44, 2.06, 1.94)]), .03)); P['koyu'].append(ek(*[boru((i * .615, 1.60, 3.22), (i * .72, 1.72, 1.98), .007, 6) for i in (1, -1)])); hn = np.array([0, 1.26, .18]); hn /= np.linalg.norm(hn); m.append(ek(*[zirh([(x + a, y, z) for a in (-.025, .025) for y, z in ((1.88, 3.10), (1.90, 3.08), (2.045, 2.06), (2.06, 2.08), (2.03, 2.08))], .006) for x in (-.26, .26)]))
    P['koyu'].append(lev((0, 1.30, 3.325), (0, .02, 1), 1.12, .50, .012, .004, sek=.05)); m.append(ek(*[kt((x - .018, x + .018), (1.06, 1.54), (3.33, 3.375), .008) for x in np.linspace(-.50, .50, 11)], kt((-.60, .60), (1.53, 1.58), (3.30, 3.385), .012), kt((-.60, .60), (1.02, 1.07), (3.30, 3.385), .012)))
    for i in (1, -1): g, d = izgara((i * .69, 1.42, 2.60), (i, .1, 0), .60, .22, 5); m.append(g); P['koyu'].append(d)
    m.append(zirh(k([(1.18, .66, 3.42), (1.18, .92, 3.42), (1.16, .66, 3.54), (1.16, .92, 3.54), (1.22, .70, 3.30), (1.22, .88, 3.30)]), .02)); P['koyu'].append(iki(ek(*[boru((.52, .90, 3.48), (.52, 1.35, 3.50), .014, 8)]))) if 0 else None
    # şasi, akslar, kasa altı
    P['koyu'].append(ek(*[kt(sorted((i * .40, i * .50)), (.86, 1.06), (-3.42, 3.36), .012) for i in (1, -1)], *[kt((-.42, .42), (.90, 1.02), (z, z + .08), .01) for z in (-3.3, -2.4, -1.45, -.4, .5, 2.8)], *[boru((-1.0, .53, z), (1.0, .53, z), .07, 14) for z in (2.06, -.88, -2.03)], *[disk((0, .53, z + .12), (0, 0, 1), [(-.32, .05), (-.22, .17), (-.05, .17), (.06, .05), (.06, .0005)], 18) for z in (2.06, -.88, -2.03)], boru((0, .60, 1.9), (0, .60, -.75), .045, 12), boru((0, .58, -1.0), (0, .58, -1.9), .045, 12), *[iki(ek(*[kt((.52, .60), (.60 + .025 * j, .622 + .025 * j), (z - .55 + .07 * j, z + .55 - .07 * j), .004) for j in range(6)])) for z in (2.06, -1.455)]))
    P['pas'] = [ek(boru((-.80, 1.10, .58), (-.80, 2.95, .58), .06, 16), boru((-.80, 2.92, .58), (-.80, 3.05, .50), .055, 14))]; P['metal'].append(tasi(ek(*[disk((0, 0, 0), (0, 1, 0), [(0, .078), (.5, .078)], 16)]), [-.80, 1.75, .58]))
    m.append(kt((-1.22, 1.22), (1.30, 1.38), (-3.42, .56), .014)); hy = lambda z0, z1, x: ek(kt(sorted((x, x + np.sign(x) * .035)), (1.36, 1.80), (z0, z1), .010), *[kt(sorted((x + np.sign(x) * .03, x + np.sign(x) * .055)), (1.37, 1.79), (z, z + .05), .006) for z in np.linspace(z0 + .06, z1 - .11, 7)], *[kt(sorted((x + np.sign(x) * .03, x + np.sign(x) * .05)), (y, y + .035), (z0, z1), .006) for y in (1.38, 1.57, 1.755)])
    m += [hy(-3.42, .56, 1.19), hy(-3.42, .56, -1.19)]; m.append(ek(kt((-1.22, 1.22), (1.36, 1.80), (-3.46, -3.42), .010), *[kt((x - .025, x + .025), (1.37, 1.79), (-3.485, -3.45), .006) for x in np.linspace(-1.1, 1.1, 7)], *[kt((-1.2, 1.2), (y, y + .035), (-3.48, -3.45), .006) for y in (1.38, 1.755)], kt((-1.22, 1.22), (1.36, 2.55), (.54, .575), .010), *[kt((x - .025, x + .025), (1.37, 2.54), (.565, .60), .006) for x in np.linspace(-1.1, 1.1, 6)])); P['metal'].append(iki(ek(*[boru((1.25, y, -3.44), (1.25, y + .12, -3.44), .018, 10) for y in (1.42, 1.66)], yol([(1.10, 1.70, -3.47), (1.10, 1.70, -3.54), (1.0, 1.66, -3.54)], .010, 8))))
    P['koyu'].append(ek(kt((-1.10, 1.10), (.80, 1.02), (-3.50, -3.42), .012), kanca((0, .91, -3.50), (0, 0, -1)))); P['kamo'].append(tasi(ek(PR.dondur(agir_teker(.52, .30, 1)['kamo'], np.array([[0, -1., 0], [1, 0, 0], [0, 0, 1]]))), [0, 0, 0])) if 0 else None
    ekl(P, PR.plaka('AskeriKamyon', np.array([0, .79, 3.552]), (0, 0, 1)), PR.plaka('AskeriKamyon', np.array([-.42, .91, -3.505]), (0, 0, -1)))
    # eski ağdan kalanlar: kasa sıraları, kasnaklar, sarılı branda (z < 0.7); kaput ve ön parçalar yeniden kuruldu
    p2 = s.bul('Parca2'); q = s.N[p2['children'][0]] if 'mesh' not in p2 else p2; p = s.J['meshes'][q['mesh']]['primitives'][0]; v = K.dizi(s.J, s.B, p['attributes']['POSITION']); f = K.dizi(s.J, s.B, p['indices'])[:, 0].astype(int).reshape(-1, 3); al = v[f].mean(1); t = (al[:, 2] < .75) & (al[:, 1] > 1.36) & (np.abs(v[f][:, :, 0]).max(1) < 1.19); print(f'     kasadan kalan {t.sum()} / {len(f)}'); p['indices'] = s.Y.ekle(f[t].reshape(-1).astype('<u4'), 'SCALAR', 5125, 34963)
    s.sok(s.bul('Dugum1'), 'Scene'); s.ekle(s.bul('Dugum1'), 'Govde', G, (0, .1, 0)); s.tekerler(.52, .34, 1.18, jr=.52, bijon=10); s.yaz()

IS = {'ZirhliArac': zirhli, 'TankCol': tank, 'AskeriKamyon': kamyon}
def main():
    sec = sys.argv[1:] or list(IS); dokular()
    for a in sec: print(a); IS[a]()
    sys.argv = [sys.argv[0], *sec]; K.main(); AP.sade(sec)
if __name__ == '__main__': main()

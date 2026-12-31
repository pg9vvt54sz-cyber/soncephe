#!/usr/bin/env python3
"""Motosikletler: lekeli boya yerine temiz parlak boya, köşeli tekerler yerine düzgün lastik/jant/disk, tam takım lamba, ön ve arka plaka. Kaynak: TEMEL kaydı.
  python3 arac_moto.py [MotoSpor] [MotoKafe] [MotoKros] [Motosiklet]"""
import sys, os, io, numpy as np
from PIL import Image
from scipy import ndimage as nd
import arac_ic_kesim as K, arac_parca as PR, arac_parlat as AP, arac_zirh as ZR
from arac_zirh import ek, ayna, iki, tasi, lev, boru, yol, disk, far, zirh, kt, civ
OL = 1.11   # kök ölçeği
AYAR = {   # boya: ton aralığı, doygunluk, parlaklık; ek: yerden seçilen boya kutuları (x en az, y, z; Kasa ölçüsü)
    'MotoSpor': dict(ton=(356, 26), doy=(.30, 1), par=(.12, 1), renk=(200, 6, 14), met=.25, puz=.93, tur='spor', on=(.300, .115), ar=(.350, .185)),
    'MotoKafe': dict(ton=(18, 16), doy=(.42, 1), par=(.14, 1), renk=(150, 28, 14), met=.30, puz=.93, tur='tel', on=(.318, .105), ar=(.370, .130), kutu=[(.0, (.755, 1.0), (-.04, .47))], doku=0),
    'MotoKros': dict(ton=(125, 34), doy=(.28, 1), par=(.10, 1), renk=(36, 190, 18), met=0, puz=.86, tur='kros', on=(.335, .085), ar=(.348, .115)),
    'Motosiklet': dict(ton=(140, 40), doy=(.10, 1), par=(.10, .62), renk=(38, 62, 40), met=.10, puz=.80, tur='kros', on=(.325, .085), ar=(.325, .110))}

def lastik(r, w, tur, jr):
    h = w / 2; r0 = r; r = r - (.013 if tur == 'kros' else 0); aci = np.linspace(-1.32, 1.32, 13); pr = [(-h * .62, jr * r), (-h * .86, (jr + .05) * r)] + [(h * np.sin(a) / np.sin(1.32), r - h * .72 * (1 - np.cos(a))) for a in aci] + [(h * .86, (jr + .05) * r), (h * .62, jr * r)]
    G = [PR.cevir(pr, 40), PR.cevir([(h * .62, jr * r), (h * .30, (jr - .03) * r), (-h * .30, (jr - .03) * r), (-h * .62, jr * r)][::-1], 40, ters=-1)]
    if tur == 'kros':   # iri takozlar
        n = 22
        for i in range(n):
            for x, e, kay in ((0, .30, 0), (.52, .20, .5), (-.52, .20, .5)): a = np.arcsin(np.clip(x * .97, -1, 1)); t = ZR.kt((-h * e, h * e), (-.014, .012), (-.016, .016), .004); c, s = np.cos(-a), np.sin(-a); t = PR.dondur(t, np.array([[c, -s, 0], [s, c, 0], [0, 0, 1.]])); t = tasi(t, [h * x, r0 - .012 - h * .72 * (1 - np.cos(a * 1.1)), 0]); G.append(PR.dondur(t, PR.donx(2 * np.pi * (i + kay) / n)))
    return ek(*G)
def teker(r, w, tur, on):
    jr = .74 if tur == 'spor' else .80; h = w / 2; D = {'lastik': lastik(r, w, tur, jr), 'jant': [], 'koyu': [], 'gri': []}; R = jr * r
    D['jant'].append(PR.cevir([(-h * .66, R * 1.01), (-h * .70, R * .985), (-h * .55, R * .955), (-h * .2, R * .90), (h * .2, R * .90), (h * .55, R * .955), (h * .70, R * .985), (h * .66, R * 1.01)], 40)); D['jant'].append(PR.cevir([(-h * .66, R * 1.01), (h * .66, R * 1.01)], 40, ters=-1))
    D['koyu'].append(PR.cevir([(-h * .80, .0005), (-h * .80, .020), (-h * .5, .026), (-h * .45, .040), (h * .45, .040), (h * .5, .026), (h * .80, .020), (h * .80, .0005)], 20, keskin=(1, 2, 5, 6)))
    if tur == 'spor':
        for i in range(5):
            for s in (-1, 1): b = zirh([(x, y, z + s * (.012 + (y - .03) * .13)) for y, xx, zz in ((.028, .030, .013), (R * .93, .020, .010)) for x in (-xx, xx) for z in (-zz, zz)], .005); D['jant'].append(PR.dondur(b, PR.donx(2 * np.pi * i / 5)))
    else:   # tel jant
        for i in range(18):
            for s in (-1, 1): a, b = 2 * np.pi * (i + (.5 if s > 0 else 0)) / 18, 2 * np.pi * (i + (.5 if s > 0 else 0) + (1.3 if i % 2 else -1.3)) / 18; D['gri'].append(boru((s * h * .42, .036 * np.cos(b), .036 * np.sin(b)), (s * h * .10, R * .91 * np.cos(a), R * .91 * np.sin(a)), .0022, 5))
    for s in ((1, -1) if tur == 'spor' and on else (1,)):   # fren diski
        rd = (.150 if on else .115); d = PR.cevir([(-.0025, rd * .66), (-.0025, rd), (.0025, rd), (.0025, rd * .66), (-.0025, rd * .66)], 32, keskin=(1, 2, 3)); D['gri'].append(tasi(d, [s * (h * .80 + .012 if tur == 'spor' else h * .72 + .010), 0, 0]))
        for i in range(5): a = 2 * np.pi * i / 5; x = s * (h * .80 + .012 if tur == 'spor' else h * .72 + .010); D['koyu'].append(boru((s * h * .5, .024 * np.cos(a), .024 * np.sin(a)), (x, rd * .70 * np.cos(a), rd * .70 * np.sin(a)), .006, 6))
    if not on: rd = .085; x = -(h * .80 + .012); D['gri'].append(tasi(PR.cevir([(-.003, rd * .6), (-.003, rd), (.003, rd), (.003, rd * .6), (-.003, rd * .6)], 30, keskin=(1, 2, 3)), [x, 0, 0])); D['koyu'] += [PR.dondur(kt((x - .003, x + .003), (rd - .003, rd + .007), (-.004, .004), .002), PR.donx(2 * np.pi * i / 30)) for i in range(30)]; D['koyu'] += [boru((x * .6, .024 * np.cos(a), .024 * np.sin(a)), (x, rd * .64 * np.cos(a), rd * .64 * np.sin(a)), .006, 6) for a in np.arange(5) * 1.2566]
    return {k: ek(*v) if isinstance(v, list) else v for k, v in D.items()}
def sinyal(m, yon, x, geri=0.):   # saplı dönüş lambası
    m = np.array(m, float); u = m + [x, 0, 0]; n = np.array([0, 0, yon], float); return {'koyu': [boru(m, u, .006, 8), disk(u - n * .028, n, [(0, .010), (.012, .021), (.030, .023)], 14)], 'sinyal': [disk(u, n, [(0, .023), (.010, .019), (.016, .010), (.018, .0005)], 14)]}

def isle(ad):
    a = AYAR[ad]; J, B = AP.glb(AP.temel(AP.A + ad + '.glb')); N = J['nodes']; Y = AP.Yazici(J, B); uri = lambda i: J['images'][J['textures'][i]['source']]['uri']; ka = next(n for n in N if n['name'] == 'Kasa'); M = {}
    def gez(i, m):
        n = N[i]; m = m @ K.matris(n); M[i] = m
        for c in n.get('children', []): gez(c, m)
    for c in ka['children']: gez(c, np.eye(4))
    m0 = J['materials'][0]; ru, nu, mu = uri(m0['pbrMetallicRoughness']['baseColorTexture']['index']), uri(m0['normalTexture']['index']), uri(m0['extras']['sc']['mos']); rgb = np.array(Image.open(io.BytesIO(AP.temel(os.path.normpath(AP.A + ru)))).convert('RGB')); MS = AP.maske(rgb, a)
    MT = {}; GD = [i for i, n in enumerate(N) if n['name'] in ('Govde_ag', 'Gidon_ag') and i in M]
    def mal(k):
        if k not in MT:
            if k == 'boya': r = [((c / 255 + .055) / 1.055) ** 2.4 if c > 10 else c / 255 / 12.92 for c in a['renk']]; m = {'name': 'govde_parlak', 'pbrMetallicRoughness': {'baseColorFactor': [*r, 1], 'metallicFactor': a['met'], 'roughnessFactor': round(1 - a['puz'], 3)}, 'doubleSided': True}
            elif k == 'plaka': J['images'].append({'uri': '../Dokular/plakalar.jpg', 'mimeType': 'image/jpeg'}); J['textures'].append({'source': len(J['images']) - 1}); m = {'name': 'plaka', 'pbrMetallicRoughness': {'baseColorTexture': {'index': len(J['textures']) - 1}, 'metallicFactor': 0, 'roughnessFactor': .35}}
            else:
                c, me, pz, isi = {**ZR.MAL, 'lastik': ((.014, .014, .015), 0, .30, None), 'jant': ({'spor': (.030, .031, .034), 'tel': (.46, .47, .49), 'kros': (.030, .031, .034)}[a['tur']], .85, .72, None), 'gri': ((.42, .43, .45), .9, .62, None), 'stopisik': ((.7, .02, .02), .1, .9, (1.2, .03, .03))}[k]; m = {'name': 'ek_' + k, 'pbrMetallicRoughness': {'baseColorFactor': [*c, 1], 'metallicFactor': me, 'roughnessFactor': round(1 - pz, 3)}, **({'emissiveFactor': list(isi)} if isi else {})}
            J['materials'].append(m); MT[k] = len(J['materials']) - 1
        return MT[k]
    PG = {}
    for i in GD:
        p = J['meshes'][N[i]['mesh']]['primitives'][0]; V = np.concatenate([K.dizi(J, B, p['attributes'][q]) for q in ('POSITION', 'NORMAL', 'TEXCOORD_0')], 1)[K.dizi(J, B, p['indices'])[:, 0].astype(int)].reshape(-1, 3, 8); m = M[i]; o = V[:, :, :3].mean(1) @ m[:3, :3].T + m[:3, 3]
        pay = AP.uv_oku(MS, np.einsum('sk,fkd->fsd', AP.ORN, V[:, :, 6:8])).mean(1); boya = pay > .5; xo = np.median(V[:, :, 0] @ np.ones(3) / 3 + m[0, 3]) if 0 else 0.
        for xa, (y0, y1), (z0, z1) in a.get('kutu', ()): boya |= (np.abs(o[:, 0] - KX[ad]) > xa) & (o[:, 1] > y0) & (o[:, 1] < y1) & (o[:, 2] > z0) & (o[:, 2] < z1) & (N[i]['name'] == 'Govde_ag')
        W = np.unique(np.round(V[:, :, :3].reshape(-1, 3), 4), axis=0, return_inverse=True)[1].reshape(-1, 3); ke = {}
        for f, w in enumerate(W):
            for q in range(3): ke.setdefault(tuple(sorted((w[q], w[(q + 1) % 3]))), []).append(f)
        for _ in range(3):   # tek tük lekeler komşularına uyar
            s, t = np.zeros(len(W)), np.zeros(len(W))
            for fs in ke.values():
                if len(fs) == 2: s[fs[0]] += boya[fs[1]]; s[fs[1]] += boya[fs[0]]; t[fs] += 1
            boya = np.where(s >= 2, True, np.where((s == 0) & (t > 1), False, boya))
        n = int(W.max()) + 1; X = np.stack([np.bincount(W.reshape(-1), V[:, :, q].reshape(-1), n) for q in range(3)], 1) / np.maximum(np.bincount(W.reshape(-1), minlength=n), 1)[:, None]; iyi = (W[:, 0] != W[:, 1]) & (W[:, 1] != W[:, 2]) & (W[:, 0] != W[:, 2]); V, W, boya = V[iyi], W[iyi], boya[iyi]; X2, Nf, al = AP.duzelt(X, W, boya); s = X2 - X; b = np.linalg.norm(s, axis=1); X2 = X + s * np.minimum(1, .007 / np.maximum(b, 1e-9))[:, None]; C = AP.kose_normal(W, Nf, al, 72); V[:, :, :3] = X2[W]; V[boya, :, 3:6] = C[boya]
        if N[i]['name'] == 'Govde_ag':   # gövdeye yapışık eski lastik parçaları
            for n2, m2 in [(N[j], M[j]) for j in M if N[j]['name'] == 'Tekerlek_ag']:
                r, w = a['on' if m2[2, 3] > 0 else 'ar']; q = V[:, :, :3] @ m[:3, :3].T + m[:3, 3] - m2[:3, 3]; u = np.hypot(q[:, :, 1], q[:, :, 2]); t = (u.max(1) < r * 1.10) & (u.min(1) > r * (.55 if ad == 'MotoKafe' else .70)) & (np.abs(q[:, :, 0]).max(1) < w * .95); V, boya = V[~t], boya[~t]; print(f'     eski lastik parçası {t.sum()}')
        J['meshes'][N[i]['mesh']]['primitives'] = [Y.parca(V[~boya], p['material'])] + ([Y.parca(V[boya], mal('boya'))] if boya.any() else []); q = V.copy(); q[:, :, :3] = V[:, :, :3] @ m[:3, :3].T + m[:3, 3]; PG[N[i]['name']] = q; print(f"     {N[i]['name']} boya {boya.sum()} / {len(boya)}")
    # tekerler
    TX = []
    for i, n in enumerate(N):
        if n['name'] != 'Tekerlek_ag' or i not in M: continue
        on = M[i][2, 3] > 0
        if ad == 'MotoKafe' and not on: k_ = next(t for t in N if t['name'] == 'Teker_1'); k_['translation'][1] -= .038
        p = J['meshes'][n['mesh']]['primitives'][0]; v = K.dizi(J, B, p['attributes']['POSITION']); r0 = np.percentile(np.hypot(v[:, 1], v[:, 2]), 97); r, w = a['on' if on else 'ar']; D = teker(r, w, a['tur'], on); J['meshes'][n['mesh']]['primitives'] = [Y.parca(q, mal(k)) for k, q in D.items() if len(q)]; TX.append((on, M[i][:3, 3].copy(), r, r0)); print(f"     {'ön' if on else 'arka'} teker {np.round(M[i][:3, 3], 3)} eski yarıçap {r0:.3f} yeni {r}")
    EK = {'Kasa': {}, 'Gidon': {}}; koy = lambda d, *L: EK.__setitem__(d, PR.kat(EK[d], *L)); x0 = KX[ad]; SUS[ad](koy, PG, x0, ad)
    gi = next(i for i, n in enumerate(N) if n['name'] == 'Gidon' and i in M and i in ka['children']); GM = np.linalg.inv(M[gi])
    for d, E in EK.items():
        if not E: continue
        pr = []
        for k, v in E.items():
            v = ek(*v) if isinstance(v, list) else v; v = v.copy()
            if d == 'Gidon': v[:, :, :3] = v[:, :, :3] @ GM[:3, :3].T + GM[:3, 3]; v[:, :, 3:6] = v[:, :, 3:6] @ GM[:3, :3].T
            pr.append(Y.parca(v, mal(k)))
        J['meshes'].append({'name': 'Ek_' + d, 'primitives': pr}); N.append({'name': 'Ek_' + d, 'mesh': len(J['meshes']) - 1}); (ka if d == 'Kasa' else N[gi])['children'].append(len(N) - 1)
    g = next(n for n in N if n['name'] == 'Dugum2'); g['translation'] = (np.array(g['translation']) + GOS[ad]).tolist()
    # doku: boya bölgesi düz renk, kalan yerlerde beneği azalt
    yum = 0 * MS[..., None] if a.get('doku') == 0 else np.clip(nd.gaussian_filter(nd.binary_dilation(MS, iterations=1).astype(float), .8) * 1.4 - .2, 0, 1)[..., None]; sade = np.stack([nd.median_filter(rgb[..., q], 5) for q in range(3)], -1).astype(float); Image.fromarray((sade * (1 - yum) + np.array(a['renk']) * yum).clip(0, 255).astype('u1')).save(os.path.normpath(AP.A + ru), quality=93, subsampling=0)
    B2 = AP.topla(J, B); K.yaz(AP.A + ad + '.glb', J, B2)

KX = {'MotoSpor': -.084, 'MotoKafe': .067, 'MotoKros': .005, 'Motosiklet': 0.}   # gövdenin orta düzlemi
GOS = {'MotoSpor': (0, 0, 0), 'MotoKafe': (0, -.03, 0), 'MotoKros': (0, 0, 0), 'Motosiklet': (0, -.075, 0)}
def plk(ad, m, n): return PR.plaka(ad, np.array(m, float), n)
def on_z(P, x, y): I = PR.Izgara(P[:, :, :3], (-.6, .6, .3, 1.4)); return float(I.al(np.array([x]), np.array([y]))[0])
def ar_z(P, x, y): q = P[(np.abs(P[:, :, 0] - x) < .07).any(1) & (np.abs(P[:, :, 1] - y) < .03).any(1)]; return float(np.percentile(q[:, :, 2], 1)) if len(q) else -.8
def spor(koy, P, x, ad):
    x0 = x
    G = P['Govde_ag']
    for s in (1, -1):
        X, y = x + s * .085, .748; z = on_z(G, X, y); n = (s * .45, -.25, 1); koy('Kasa', {'koyu': [lev((X, y, z), n, .125, .052, .008, .004, sek=.012)], 'farcam': [lev((X, y, z), n, .115, .044, .013, .004, sek=.010)], 'far': [lev((X, y + .012, z), n, .10, .010, .016, .002)]}, sinyal((x + s * .15, .87, on_z(G, x + s * .15, .87) - .05), 1, s * .07))
    ku = G[(G[:, :, 1].min(1) > 1.03) & (G[:, :, 2].max(1) < -.45)]; x = float(np.median(ku[:, :, 0])); y = 1.095; z = ar_z(G, x, y) + .022; print(f'     kuyruk x {x:.3f} z {z:.3f}'); koy('Kasa', {'stop': [lev((x, y, z + .008), (0, -.1, -1), .13, .030, .018, .005)], 'stopisik': [lev((x, y, z + .008), (0, -.1, -1), .10, .008, .022, .002)], 'koyu': [boru((x + s * .02, .95, -.40), (x + s * .012, .845, -.63), .009, 8) for s in (1, -1)] + [lev((x, .80, -.645), (0, .2, -1), .19, .14, .006, .002)]}, plk(ad, (x, .795, -.655), (0, .2, -1)), *[sinyal((x + s * .02, .865, -.60), -1, s * .10) for s in (1, -1)])
    x = x0; koy('Kasa', plk(ad, (x, .640, .850), (0, -.15, 1)), {'koyu': [lev((x, .640, .841), (0, -.15, 1), .205, .11, .006, .002), boru((x, .68, .84), (x, .74, .76), .010, 8)]})
def kafe(koy, P, x, ad):
    koy('Gidon', far((x, .880, .772), (0, 0, 1), .096), *[sinyal((x + s * .10, .875, .67), 1, s * .06) for s in (1, -1)], {'koyu': [lev((x, .712, .690), (0, 0, 1), .205, .11, .006, .002), boru((x, .74, .685), (x, .82, .70), .010, 8)]}, plk(ad, (x, .712, .697), (0, 0, 1)))
    koy('Kasa', {'stop': [disk((x, .965, -.845), (0, 0, -1), [(-.03, .034), (.012, .036), (.020, .028), (.022, .0005)], 20)], 'koyu': [disk((x, .965, -.845), (0, 0, -1), [(-.06, .026), (-.03, .041), (.006, .041)], 20), boru((x, .91, -.87), (x, .81, -.912), .010, 8), lev((x, .80, -.913), (0, .1, -1), .205, .11, .006, .002)]}, plk(ad, (x, .80, -.921), (0, .1, -1)), *[sinyal((x + s * .02, .905, -.845), -1, s * .10) for s in (1, -1)])
def kros(koy, P, x, ad):
    k = {'MotoKros': dict(f=1.005, p=1.115, t=1.050, z=-.80), 'Motosiklet': dict(f=.98, p=1.08, t=.970, z=-.88)}[ad]; e = np.array([0, .25, 1.]); e /= np.linalg.norm(e); G = P['Gidon_ag']; L = PR.Izgara(G[G[:, :, 1].min(1) > k['f'] - .10][:, :, :3], (-.6, .6, .3, 1.4)); yz = lambda y: float(np.median(L.al(np.linspace(x - .05, x + .05, 7), np.full(7, y)))); zf = yz(k['f']); zp = max(yz(k['p'] + .02), zf - .06); print(f'     numara levhası z {zf:.3f} {zp:.3f}')
    koy('Gidon', {'koyu': [lev((x, k['f'], zf - .01), e, .150, .090, .022, .008, sek=.02)], 'farcam': [lev((x, k['f'], zf), e, .130, .070, .018, .006, sek=.018)], 'far': [lev((x, k['f'] + .012, zf + .003), e, .10, .016, .018, .003)]}, plk(ad, (x, k['p'] + .02, zp + .012), e), *[sinyal((x + s * .07, k['f'] + .005, zf - .05), 1, s * .08) for s in (1, -1)])
    y, z = k['t'], k['z']; koy('Kasa', {'stop': [lev((x, y - .040, z), (0, -.1, -1), .10, .034, .018, .005)], 'stopisik': [lev((x, y - .040, z), (0, -.1, -1), .078, .008, .022, .002)], 'koyu': [lev((x, y - .040, z + .008), (0, -.1, -1), .12, .05, .010, .004), kt((x - .045, x + .045), (y - .05, y + .0), (z + .0, z + .12), .008), boru((x, y - .05, z + .02), (x, y - .10, z + .002), .011, 8), lev((x, y - .135, z - .002), (0, .12, -1), .205, .11, .006, .002)]}, plk(ad, (x, y - .135, z - .010), (0, .12, -1)), *[sinyal((x + s * .03, y - .055, z + .05), -1, s * .10) for s in (1, -1)])
SUS = {'MotoSpor': spor, 'MotoKafe': kafe, 'MotoKros': kros, 'Motosiklet': kros}
def main():
    sec = sys.argv[1:] or list(AYAR)
    for a in sec: print(a); isle(a)
    AP.sade(sec)
if __name__ == '__main__': main()

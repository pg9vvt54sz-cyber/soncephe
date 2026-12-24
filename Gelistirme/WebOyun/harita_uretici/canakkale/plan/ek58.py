#!/usr/bin/env python3
# istek 58: Çanakkale'de yalnız 6 silah, tünel ve sığınak ganimeti. python3 ek58.py <site> <sunucu>
import sys, re, os
W, V = sys.argv[1].rstrip('/'), sys.argv[2].rstrip('/'); D = {}
def yama(f, *c):
    s = D.get(f) or open(f, encoding='utf-8').read()
    for a, b in c:
        if s.count(a) != 1: sys.exit(f'ÇIPA ({s.count(a)}): {f}\n  {a[:140]}')
        s = s.replace(a, b)
    D[f] = s
GN = [
 ("export const tohumla = t =>", """// Çanakkale: yerde, tünelde ve botlarda yalnız bu silahlar; AWM yalnız yardım sandığından. cnk: { tun: [[x, y, z, ux, uz, tür]] } tünel ve sığınak öbekleri
export const CNK_SILAH = ['Groza', 'Groza', 'AKM', 'AKM', 'AKM', 'M416', 'M416', 'M416', 'M16', 'M16', 'Kar98', 'Kar98', 'M24', 'M24'];
export const tohumla = t =>"""),
 ("export function macGanimet(tohum, { nokta, dolu, X, Z, dis }) { const R =", "export function macGanimet(tohum, { nokta, dolu, X, Z, dis, cnk }) { const SL = cnk ? CNK_SILAH : SILAHLAR, R ="),
 ("if (r[2] < 0.5) { const w = al(SILAHLAR, r[3]);", "if (r[2] < 0.5) { const w = al(SL, r[3]);"),
 (": t < 0.47 ? mer(al(SILAHLAR, q))", ": t < 0.47 ? mer(al(SL, q))"),
 ("if (a < 0.3) { const w = al(SILAHLAR, b);", "if (a < 0.3) { const w = al(SL, b);"),
 ("ek('n' + i, b < .38 ? 'holo' : b < .56 ? 'yan' : b < .86 ? 'x3' : 'x4', px, pz, y); });", """ek('n' + i, b < .38 ? 'holo' : b < .56 ? 'yan' : b < .86 ? 'x3' : 'x4', px, pz, y); });
  // tünel ve sığınak öbekleri: duvar dibinde, tünel boyunca dizili (geçişi kapatmaz). Tür 0 can, 1 silah + mermi, 2 bomba, sis + mermi
  if (cnk?.tun) { const T = tohumla((tohum ^ 0x7C15) >>> 0); cnk.tun.forEach(([x, y, z, ux, uz, t], i) => { const a = T(), b = T(), c = T(), w = al(CNK_SILAH, a), O = t === 0 ? ['med', 'bandaj', b < .7 ? 'enerji' : 'bandaj', mer(w)] : t === 1 ? ['w_' + w, mer(w), c < .6 ? mer(w) : 'bandaj'] : [b < .75 ? 'nade' : 'sis', c < .2 ? 'm_AWM' : c < .6 ? 'm_M416' : 'm_AKM', 'sis', b < .5 ? 'bandaj' : 'enerji']; O.forEach((k, j) => { const s = (j - (O.length - 1) / 2) * .52; ek('t' + i + '_' + j, k, x + ux * s, z + uz * s, y); }); }); }"""),
]
yama(W + '/ganimet.js', *GN); yama(V + '/ganimet.mjs', *GN)
yama(W + '/buyuk.js', ("  M.tavan = (x, z, y) =>", "  M.ozelGan = () => cnk && J ? { tun: J.TGAN || [] } : null; // yalnız Çanakkale: silah listesi ve tünel ganimeti (ganimet.js; sunucuda H.ozelGan)\n  M.tavan = (x, z, y) =>"))
yama(W + '/game.js', ("Z: HALFZ, dis: haritaBilgi().dis }))", "Z: HALFZ, dis: haritaBilgi().dis, cnk: buyukH ? SEHIR.ozelGan?.() : null }))"))
yama(V + '/mac.js',
 ("X, Z, dis: H.dis }))", "X, Z, dis: H.dis, cnk: H.ozelGan || null }))"),
 ("silah: SILAHLI || H.secim ? silahSec() : null,", "silah: SILAHLI || H.secim ? silahSec(H) : null,"))
yama(V + '/bot.js',
 ("const silahSec = () => { const r = Math.random();", "const silahSec = H => { const r = Math.random(); if (H?.silahlar) return H.silahlar[r * H.silahlar.length | 0];"),
 ("return silahla(b, silahSec()); // çevrede", "return silahla(b, silahSec(M.H)); // çevrede"))
yama(V + '/buyukharita.js',
 ("[1680, .08], [1800, .02]] },", "[1680, .08], [1800, .02]], dropSon: 1560, secim: 1, silahlar: ['Groza', 'AKM', 'AKM', 'M416', 'M416', 'M16', 'M16', 'Kar98', 'M24'] },"),
 ("tempo: AY.tempo || null,", "tempo: AY.tempo || null, secim: AY.secim || 0, silahlar: AY.silahlar || null, ozelGan: SP ? { tun: J.TGAN || [] } : null,"))
for p, t in D.items(): open(p + '.yeni58', 'w', encoding='utf-8').write(t); os.replace(p + '.yeni58', p)
print('ek58:', len(D), 'dosya')

# arazi.js: tüneller (istemci ve sunucu ortak)
p='/tmp/claude-0/s/063057783081/scratchpad/web/site/arazi.js'; s=open(p).read()
def d(a,b,n=1):
    global s
    assert s.count(a)==n,(s.count(a),a[:90]); s=s.replace(a,b)
d("  const zem = (x, z) => { const h = al(x, z); return h < DIP ? DIP : h; }, suda",
"""  // tüneller: tepenin içinden geçen düz yol. İki kat vardır: üstte arazi (tepe), altta tünel tabanı; hangisi olduğuna ayağın (ya da merminin) yüksekliği karar verir.
  // J.TUN: { e: eksen, c: eksenin yeri, a..b: ağızdan ağıza, y: taban, g: yarı genişlik, h: tavan, p: ağızdaki üstü açık yarma boyu, S: siperler }. Yarmada (a..a+p) arazi hiç yoktur, yer her yükseklikte tabandır.
  const TUN = (J.TUN || []).map(t => { const yx = t.e === 'x', k = t.g + TDV; return { ...t, yx, m: t.y + t.h + .3, x0: yx ? t.a : t.c - k, x1: yx ? t.b : t.c + k, z0: yx ? t.c - k : t.a, z1: yx ? t.c + k : t.b }; }), TN = TUN.length;
  const tunBul = (x, z) => { for (let i = 0; i < TN; i++) { const t = TUN[i]; if (x >= t.x0 && x <= t.x1 && z >= t.z0 && z <= t.z1) return t; } return null; }, tunYan = (t, x, z) => Math.abs(t.yx ? z - t.c : x - t.c), tunAcik = (t, x, z) => { const s = t.yx ? x : z; return s < t.a + t.p || s > t.b - t.p; }, tunTab = (t, x, z) => t.y + (tunYan(t, x, z) > t.g - TKL ? .15 : 0);
  const tunAlt = (x, z, y) => { const t = tunBul(x, z); return t && y < t.m && !tunAcik(t, x, z) ? tunTab(t, x, z) : null; }; // tepenin altındaki taban; tünelde değilse null
  const zem = (x, z) => { if (TN) { const t = tunBul(x, z); if (t && tunAcik(t, x, z) && tunYan(t, x, z) <= t.g) return tunTab(t, x, z); } const h = al(x, z); return h < DIP ? DIP : h; }, suda""")
d("  const yerY = (x, z, y) => { const h = zem(x, z);","  const yerY = (x, z, y) => { if (TN) { const q = tunAlt(x, z, y); if (q !== null) return q; } const h = zem(x, z);")
d("y = oy + dy * t; let g = zem(x, z);","y = oy + dy * t; if (TN) { const q = tunAlt(x, z, y); if (q !== null) return y - q; } let g = zem(x, z);")
d("  return { J, ad: J.ad, W, N,","""  // tünel duvarı, tavanı, ağız duvarı, yarma duvarları ve içerideki siperler. gec: ağız üstündeki duvar yalnız mermiyi durdurur (sunucudaki botlar takılmasın)
  const tunelKutu = (t, it, gec) => { const F = t.y, G1 = t.g + TDV, b = (s0, s1, v0, v1, y0, h, ek) => it({ x0: t.yx ? s0 : t.c + v0, x1: t.yx ? s1 : t.c + v1, z0: t.yx ? t.c + v0 : s0, z1: t.yx ? t.c + v1 : s1, y0, h, mat: 'beton', nm: 1, ...ek }), T1 = F + t.h + .5;
    for (const y of [-1, 1]) { const v0 = y < 0 ? -G1 : t.g, v1 = y < 0 ? -t.g : G1; b(t.a + t.p, t.b - t.p, v0, v1, F - 1, T1); for (const [s0, s1, h] of tunYarma(t, y)) b(s0, s1, v0, v1, F - 1, h); }
    b(t.a + t.p, t.b - t.p, -G1, G1, F + t.h, T1); for (const u of [0, 1]) { const s0 = u ? t.b - t.p - TAK : t.a + t.p; b(s0, s0 + TAK, -G1 - .7, G1 + .7, F + t.h, tunAgiz(t, u), gec ? { gec: 1 } : {}); }
    for (const [tip, s, v, yaw] of t.S || []) { const [R, h, mat] = SIPER[tip]; dikd(R, t.yx ? s : t.c + v, t.yx ? t.c + v : s, t.yx ? yaw : yaw - PI / 2, F - .3, F + h, mat, q => { q.nm = 1; it(q); }); } };
  // yarma duvarının üstü arazinin 35 cm üstünden gider: [baş, son, üst]; ağız duvarının üstü
  const tunYarma = (t, yan) => { const n = 7, v = t.c + yan * (t.g + TDV), L = [], al2 = s => t.yx ? al(s, v) : al(v, s); for (const u of [0, 1]) for (let i = 0; i < n; i++) { const s0 = (u ? t.b - t.p : t.a) + t.p * i / n, s1 = s0 + t.p / n; L.push([s0, s1, Math.max(t.y + .5, al2(s0), al2(s1), (al2(s0) + al2(s1)) / 2) + .35]); } return L; };
  const tunAgiz = (t, u) => { let m = t.y + t.h + .6; const s = u ? t.b - t.p - TAK : t.a + t.p; for (const q of [s, s + TAK]) for (let v = -t.g - 1; v <= t.g + 1.01; v += (t.g + 1) / 4) m = Math.max(m, t.yx ? al(q, t.c + v) : al(t.c + v, q)); return m + .3; };
  return { J, TUN, tunBul, tunYan, tunAcik, tunAlt, tunelKutu, tunYarma, tunAgiz, ad: J.ad, W, N,""")
d("export const tohumAd = ","""export const TDV = .5, TKL = .9, TAK = .7; // tünel: duvar kalınlığı, kaldırım eni, ağız duvarının kalınlığı
// tünel siperleri: [dikdörtgenler [x, z, yarım en, yarım boy], yükseklik, malzeme]
export const SIPER = { hurda: [[[0, 0, 2.05, .85]], 1.25, 'metal'], bar: [[[0, 0, 1.2, .26]], .95, 'beton'], kum: [[[0, 0, 1.3, .38]], 1.05, 'toprak'], san: [[[0, 0, .5, .5]], 1, 'tahta'], varil: [[[0, 0, .27, .27]], .88, 'metal'] };
export const tohumAd = """)
open(p,'w').write(s)

// SON CEPHE – kapıların saf verisi (three.js bilmez): her evin kapı boşlukları, kanat ölçüsü, menteşe yanı, başlangıç durumu; ayrıca ev içi merdivenler.
// Tarayıcı (kapi50.js) ve sunucu (V/kapi50.js) AYNI dosyayı okur; kapı numaraları bu yüzden herkeste aynıdır. Ölçüler evler.js/buildHouse ile birebir: orada boşluk değişirse burası da değişir.
// Kapı durumu: 0 kapalı · 1 artı yöne açık · 2 eksi yöne açık · 3 kapı yok (yıkılmış) · 4 kırık, menteşede asılı (ikisi de oynatılamaz). Artı yön: duvar x boyuncaysa +z, z boyuncaysa +x.
export const SURE = .35, KALIN = .05, KUTU = .07, CESIT = { tablali: 0, kalas: 1, metal: 2 }; // dönüş süresi (sn), kanat ve çarpışma kalınlığı (m)
const T = .25, TI = .14;
// ölçü takımı: [0] eski haritalar, [1] geniş evler (tarif.gen, Karayel Adası). FH kat yüksekliği, SW merdiven eni, KG/KY dış kapı, IG/IG2/IY iç kapı, PG/PA/PU pencere eni/altı/üstü, PS pencere aralığı, PY pencere payı, LM merdiven boyu, LS sahanlık, KH koridorun yarısı, HG/HY koridor kapısı, XA/XB bölme duvarının yeri
// Aynı satır evler.js, kapiveri50.js ve camveri89.js'te de vardır; biri değişirse üçü de değişir.
const OLC = [{ FH: 3, SW: 1.3, KG: 1.35, KY: 2.25, IG: 1.15, IG2: 1.1, IY: 2.2, PG: 1.15, PA: .95, PU: 2.1, PS: 2.7, PY: .8, LM: 4.6, LS: 1.25, KH: 1.25, HG: 1.9, HY: 2.4, XA: .42, XB: .58 }, { FH: 3.4, SW: 1.6, KG: 1.55, KY: 2.6, IG: 1.4, IG2: 1.35, IY: 2.5, PG: 1.5, PA: .95, PU: 2.4, PS: 3.2, PY: 1, LM: 5.2, LS: 1.5, KH: 1.55, HG: 2.2, HY: 2.75, XA: .52, XB: .64 }];
function rng(seed) { let a = (seed * 2654435761) >>> 0 || 1; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; }
const zar = (a, b) => { let h = Math.imul(a ^ 0x9e3779b9, 0x85ebca6b) ^ Math.imul(b + 0x3c6ef372, 0xc2b2ae35); h = Math.imul(h ^ h >>> 15, 0x2c1b3c6d); h = Math.imul(h ^ h >>> 12, 0x297a2d39); return ((h ^ h >>> 15) >>> 0) / 4294967296; };
const TON = 8; // evler.js'teki sıva tonu sayısı: tohum sırası oradakiyle aynı ilerler
// t: buildHouse tarifi { x, z, y, w, d, floors, yaw, damage, seed, cati, style, gen }
export function evPlan(t) {
  const R = rng(t.seed || 1), rr = (a, b) => a + R() * (b - a), w = Math.max(8, t.w || 10), d = Math.max(8.6, t.d || 10), n = Math.max(1, Math.min(3, t.floors | 0 || 1)), st = t.style || 'ev', dmg = t.damage ?? .4, KOR = st === 'hastane' || st === 'okul', y = t.y || 0, { FH, SW, KG, KY, IG, IG2, IY, LM, LS, KH, HG, HY, XA, XB } = OLC[t.gen ? 1 : 0];
  R(); const c = Math.round(Math.cos(t.yaw || 0)), s = Math.round(Math.sin(t.yaw || 0)), W = (lx, lz) => [t.x + lx * c + lz * s, t.z - lx * s + lz * c];
  const ix0 = -w / 2 + T, ix1 = w / 2 - T, iz0 = -d / 2 + T, iz1 = d / 2 - T, sx1 = ix1, sx0 = ix1 - SW, zs1 = iz1 - LS, L = Math.min(LM, zs1 - iz0 - 1.5), zs0 = zs1 - L, xm = KOR ? sx0 - 4.4 : Math.max(ix0 + 2.6, Math.min(sx0 - 1.3, ix0 + (sx0 - ix0) * rr(XA, XB)));
  const KN = KOR ? Math.max(2, Math.round((xm - ix0) / 5.6)) : 0, KW = KOR ? (xm - TI / 2 - ix0) / KN : 0, zm = (iz0 + iz1) / 2 + rr(-.8, .8), xd = Math.max(xm + 1, Math.min(sx1 - .9, (xm + sx1) / 2)), Y = k => k ? k * FH : .12;
  const K = []; let no = 0;
  // ax: duvarın yerel ekseni, cc: öbür eksendeki yeri, u: boşluğun ortası, g: genişliği, y0: altı, h: yüksekliği, f: evler.js'in çizdiği 6 cm'lik söve var mı
  const ekle = (tur, ax, cc, u, g, y0, h, th, f, kat, a, b, yan) => { if (!(u - g / 2 > a + .15 && u + g / 2 < b - .15)) return; const [x, z] = ax === 'x' ? W(u, cc) : W(cc, u), eks = (ax === 'x') === (c !== 0) ? 0 : 1, r = k => zar(t.seed | 0, no * 16 + k + 1);
    const ic = f ? 0 : 1, soveG = f ? .06 : g * .04, soveU = f ? .01 : h * .021, alt = f ? .012 : .008, dir = ax === 'x' ? (eks ? -s : c) : (eks ? c : s); // dir: yerel eksenin dünya eksenindeki işareti
    const yikik = ic ? Math.max(0, dmg - .25) * .5 : Math.max(0, dmg - .3) * .55, kir = r(0), acik = kat && !ic ? .1 : ic ? .3 : .14; let ilk = 0; if (kir < yikik * .6) ilk = 3; else if (kir < yikik) ilk = 4; else if (r(1) < acik) ilk = r(2) < .5 ? 1 : 2;
    const iki = g > 1.6 ? 1 : 0, ce = iki && !ic || st === 'apartman' && !ic && r(3) < .75 || st === 'dukkan' && !ic ? 2 : KOR ? (r(3) < .3 ? 2 : 0) : r(3) < (ic ? .12 : .16) + Math.max(0, dmg - .5) * .8 ? 1 : 0;
    K.push({ tur, kat, ic, x, z, y: y + y0 + alt, yb: y + y0, h: h - soveU - alt, hb: h, w: g - 2 * soveG, wb: g, th, eks, iki, me: yan ? yan * dir : r(4) < .5 ? 1 : -1, ilk, ce, renk: r(5), yon: r(6) < .5 ? 1 : 2 }); no++; };
  for (let k = 0; k < n; k++) { const y0 = k * FH, fy = Y(k), kt = IY - (fy - y0);
    if (!k) { if (st === 'dukkan') ekle('dukkan', 'x', -d / 2 + T / 2, xd, Math.min(3.4, sx1 - xm - .5), y0, 2.8, T, 1, k, -w / 2, w / 2); else ekle('dis', 'x', -d / 2 + T / 2, xd, KG, y0, KY, T, 1, k, -w / 2, w / 2); } else if (st === 'apartman') ekle('balkon', 'x', -d / 2 + T / 2, (ix0 + xm) / 2, IG, y0, KY, T, 1, k, -w / 2, w / 2);
    if (KOR) { ekle('koridor', 'z', xm, 0, HG, fy, HY - (fy - y0), TI, 0, k, iz0, iz1); for (const q of [-1, 1]) for (let i = 0; i < KN; i++) ekle('oda', 'x', q * KH, ix0 + KW * (i + .5), IG, fy, kt, TI, 0, k, ix0, xm - TI / 2); }
    else { ekle('oda', 'z', xm, iz0 + 1.45, IG, fy, kt, TI, 0, k, iz0, iz1, -1); ekle('oda', 'x', zm, (ix0 + xm) / 2, IG2, fy, kt, TI, 0, k, ix0, xm - TI / 2); } }
  const a = W(-w / 2, -d / 2), b = W(w / 2, d / 2), sxc = (sx0 + sx1) / 2, MER = []; for (let k = 0; k < n; k++) if (!(t.cati && k === n - 1)) MER.push({ kat: k, y0: y + Y(k), y1: y + (k + 1) * FH, alt: W(sxc, zs0 - .62), bas: W(sxc, zs0), son: W(sxc, zs1), ust: W(sxc, zs1 + .6) });
  return { K, n, y, x0: Math.min(a[0], b[0]), x1: Math.max(a[0], b[0]), z0: Math.min(a[1], b[1]), z1: Math.max(a[1], b[1]), katY: k => y + (k < n ? Y(k) : n * FH), MER, cati: !!t.cati, dis: W(xd, -d / 2 - 1) }; }
// Kum Kale: ara sokakla bölgeyi bağlayan pencereli evin iki geçidi (ve yarım turla eşi). Geçit 2 m genişlik, 2,4 m yükseklik; kanatlar evin iç yüzünde.
const KALE = [[-28.2, -20.5], [-13.8, -22.5]];
export const arenaKapi = () => [1, -1].flatMap(s => KALE.map(([x, z], i) => ({ tur: 'gecit', kat: 0, ic: 0, x: x * s, z: z * s, y: .01, yb: 0, h: 2.38, hb: 2.4, w: 1.98, wb: 2, th: .3, eks: 1, iki: 1, me: 1, ilk: 0, ce: 2, renk: (s > 0 ? .1 : .6) + i * .2, yon: 1 })));
// bir haritanın bütün kapıları: CEK (eski şehrin evleri) sonra J.EV (yeni evler). ev: kapının evi
export function kapiListe(tarifler) { const K = [], E = []; for (const t of tarifler) { const p = evPlan(t); p.i = E.length; p.k0 = K.length; for (const k of p.K) { k.ev = p.i; K.push(k); } p.k1 = K.length; p.K = null; E.push(p); } return { K, E }; }
export const ozet = K => { let h = K.length | 0; for (const k of K) h = Math.imul(h ^ Math.round(k.x * 50) ^ Math.round(k.z * 50) * 7 ^ Math.round(k.w * 500) ^ k.ilk * 131 ^ k.me * 17, 0x01000193) >>> 0; return h.toString(36); };
// kanatlar: [menteşe x, z, kapalıyken serbest uca giden birim yön x, z, uzunluk]
export function kanatlar(k) { const X = k.eks ? 0 : 1, Z = k.eks ? 1 : 0, y = k.w / 2, m = k.me; if (!k.iki) return [[k.x + X * m * y, k.z + Z * m * y, -X * m, -Z * m, k.w - .008]]; return [1, -1].map(s => [k.x + X * s * y, k.z + Z * s * y, -X * s, -Z * s, y - .006]); }
// çarpışma kutuları: [x0, x1, z0, z1, y0, y1]
export function kutular(k, durum) { if (durum === 3) return []; const y0 = k.yb - (k.ic ? 0 : .3), y1 = k.y + k.h, e = KUTU / 2, X = k.eks ? 0 : 1, Z = k.eks ? 1 : 0; if (!durum) return [[k.x - X * k.w / 2 - Z * e, k.x + X * k.w / 2 + Z * e, k.z - Z * k.w / 2 - X * e, k.z + Z * k.w / 2 + X * e, y0, y1]];
  const s = (durum === 4 ? k.yon : durum) === 1 ? 1 : -1; return kanatlar(k).map(([hx, hz, dx, dz, L]) => { const ax = hx + dx * KUTU / 2, az = hz + dz * KUTU / 2, bx = ax + Z * s * L, bz = az + X * s * L; return [Math.min(ax, bx) - X * e, Math.max(ax, bx) + X * e, Math.min(az, bz) - Z * e, Math.max(az, bz) + Z * e, k.yb, y1]; }); }
export const yan = (k, x, z) => (k.eks ? x - k.x : z - k.z) >= 0 ? 1 : -1; // kapının hangi yanında (artı/eksi)
export const acYonu = (k, x, z) => yan(k, x, z) > 0 ? 2 : 1; // oyuncunun durduğu yanın tersine
// boşlukta duran var mı (kapanmayı durdurur): düzleme uzaklık ve boşluk içi
export const arada = (k, x, y, z, r = .42) => { const n = k.eks ? x - k.x : z - k.z, u = k.eks ? z - k.z : x - k.x; return Math.abs(n) < r && Math.abs(u) < k.w / 2 + .15 && y > k.yb - 1.6 && y < k.y + k.h - .2; };

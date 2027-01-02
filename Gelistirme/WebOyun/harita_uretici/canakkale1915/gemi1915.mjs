// SON CEPHE – Çanakkale 1915: savaş gemilerinin bağlama yerleri, gemi derinlik haritası, tünel ağzı roketatarları ve bomba sandıkları.
// Arazi dosyasında deniz dibi −1,3 m'de kesilir (yüzen kişi için); geminin gereksindiği gerçek derinlik burada 8 m'lik hücrelerle ayrıca yazılır.
const y2 = v => Math.round(v * 100) / 100, hyp = Math.hypot;
// [x, z, yön (0: pruva +z), ad]. Pruvası açığa bakar; yer, tekne altında en az 3,3 m su kalacak biçimde denetlenir
export const YERLER = [[782.4, -11, 3.1416, 'ATEŞ İSKELESİ'], [1160, -1097, 0, 'ÇANAKKALE RIHTIMI'], [799, 500, 0, 'BOĞAZ KALESİ'], [1598, -330, 3.1416, 'KİLİTBAHİR'], [591.6, 1610, 3.1416, 'SEDDÜLBAHİR'], [643, -240, 0, 'HARABE KÖY KOYU']];
const SU = 3.3;
export function tekneNokta() { const P = []; for (let z = -32; z <= 32; z += 4) { const w = z > 16 ? 6.2 * (1 - ((z - 16) / 17) ** 2) + .5 : z < -24 ? 6.2 * (1 - ((-24 - z) / 9) ** 2 * .6) : 6.2; P.push([-w, z], [0, z], [w, z]); } return P; }
export function gemiVeri(P, al) {
  const TN = tekneNokta(); for (const [x, z, w, ad] of YERLER) { let m = -99; for (const [a, b] of TN) m = Math.max(m, al(x + a * Math.cos(w) + b * Math.sin(w), z - a * Math.sin(w) + b * Math.cos(w))); if (m > -SU) throw Error(`gemi yeri sığ: ${ad} ${m.toFixed(2)}`); }
  // derinlik: hücre ortası ve köşelerinin en sığı, yarım metrelik basamak 0–9 (9: 4,5 m ve üstü), satır satır "basamak×adet"
  const a = 8, n = 500, O = []; let son = -1, k = 0; const yaz = () => { if (k) O.push(son + (k > 1 ? k.toString(36) : '') + ','); };
  const K = new Float32Array((n + 1) * (n + 1)); for (let j = 0; j <= n; j++) for (let i = 0; i <= n; i++) K[j * (n + 1) + i] = al(i * a - 2000, j * a - 2000);
  for (let j = 0; j < n; j++) for (let i = 0; i < n; i++) { const q = j * (n + 1) + i, h = Math.max(K[q], K[q + 1], K[q + n + 1], K[q + n + 2]), d = Math.max(0, Math.min(9, Math.floor(-h * 2))); if (d === son) k++; else { yaz(); son = d; k = 1; } } yaz();
  { const D = []; for (const q of O) { const [, b, c] = q.match(/^(\d)(\w*),?$/); for (let m = c ? parseInt(c, 36) : 1; m--;) D.push(+b); } for (const [x, z, w, ad] of YERLER) for (const [p, q] of TN) { const X = x + p * Math.cos(w) + q * Math.sin(w), Z = z - p * Math.sin(w) + q * Math.cos(w); if (D[Math.floor((Z + 2000) / a) * n + Math.floor((X + 2000) / a)] < 6) throw Error(`gemi yeri sunucu ızgarasında sığ: ${ad} ${X | 0} ${Z | 0}`); } }
  // tünel ağızları: ağzın yanında, siperin dışında, önü en açık yer. Çizgi görüşü arazi üstünden 420 m'ye kadar bakılır
  const ROKET = [], BOMBA = [], acik = (x, z, y, w) => { for (let d = 6; d < 420; d += 6) if (al(x + Math.sin(w) * d, z + Math.cos(w) * d) > y + 1.35 + d * .02) return d; return 420; };
  for (const t of P.TUN) for (const uc of [0, 1]) { const L = uc ? [...t.P].reverse() : t.P, Y = uc ? [...t.y].reverse() : t.y, [x0, z0] = L[0]; let i = 1, dx = L[1][0] - x0, dz = L[1][1] - z0, l = hyp(dx, dz); dx /= l; dz /= l; let en = null;
    for (let r = 2.6; r <= 15; r += .8) for (let a = 0; a < 6.28; a += .32) { const x = x0 + Math.sin(a) * r, z = z0 + Math.cos(a) * r, y = al(x, z); if (y < 1.2 || P.sipD(x, z) < 2.1 || P.egim(x, z, 2) > .3 || !P.bos(x, z, 2) || P.KRATER.some(k => hyp(k[0] - x, k[1] - z) < k[2] + 1) || P.TEL.some(q => q.some((v, j) => j % 2 === 0 && hyp(v - x, q[j + 1] - z) < 3)) || ROKET.some(q => hyp(q[0] - x, q[1] - z) < 12)) continue;
      for (let k = 0; k < 24; k++) { const w = k / 24 * 6.283 - 3.1416; let s = 0; for (const o of [-.7, -.35, 0, .35, .7]) s += acik(x, z, y, w + o); const p = s / 5 - r * 9 + 60 * Math.cos(w - Math.atan2(-dx, -dz)); /* eşitse tünelden dışarıya bakan yön */ if (!en || p > en.p) en = { p, x, z, y, w }; } }
    if (en) { ROKET.push([y2(en.x), y2(en.z), y2(en.y), +en.w.toFixed(3)]); const c = Math.cos(en.w), s = Math.sin(en.w), bx = en.x - 1.7 * c - .7 * s, bz = en.z + 1.7 * s - .7 * c; BOMBA.push([y2(bx), y2(bz), y2(al(bx, bz)), +en.w.toFixed(3)]); }
    let s = 0; i = 0; while (i < L.length - 2 && s + hyp(L[i + 1][0] - L[i][0], L[i + 1][1] - L[i][1]) < 6.5) { s += hyp(L[i + 1][0] - L[i][0], L[i + 1][1] - L[i][1]); i++; } { const [ax, az] = L[i], [bx, bz] = L[i + 1], q = hyp(bx - ax, bz - az), u = Math.min(1, (6.5 - s) / q), ux = (bx - ax) / q, uz = (bz - az) / q, x = ax + (bx - ax) * u - uz * .82, z = az + (bz - az) * u + ux * .82; BOMBA.push([y2(x), y2(z), y2(Y[i] + (Y[i + 1] - Y[i]) * u), +Math.atan2(uz, -ux).toFixed(3)]); } } // ağzın 6,5 m içinde, duvar dibinde
  return { GEMI15: { L: YERLER.map(v => [...v]), a, n, D: O.join('').replace(/,$/, '') }, ROKET15: ROKET, BOMBA15: BOMBA };
}

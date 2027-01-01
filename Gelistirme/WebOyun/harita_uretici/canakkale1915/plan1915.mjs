// Çanakkale 1915 planı: siperler, tüneller, kraterler, teller, doğuş ve ganimet yerleri. Yapılar yerlesim1915.mjs'tedir.
import { arazi, YER, YOLLAR, DERE2, DERE_G, hatD, fbm, kar, rasgele, kis, yum, TOHUM, W, N, B, Y } from './arazi1915.mjs';
import { yapilar, PAD } from './yerlesim1915.mjs';
const hyp = Math.hypot, cos = Math.cos, sin = Math.sin, y2 = v => Math.round(v * 100) / 100, DER = 2.1, TH = 3.2;
export const boyla = P => { const S = [0]; for (let i = 1; i < P.length; i++) S.push(S[i - 1] + hyp(P[i][0] - P[i - 1][0], P[i][1] - P[i - 1][1])); return S; };
export function planla() {
  const A = arazi(PAD), { al, egim, kiyiD, yolD, dereD } = A, R = rasgele(TOHUM), rr = (a, b) => a + R() * (b - a), SIP = [], TUN = [], SEG = [];
  const ekle = h => { const no = SIP.length; h.d ||= h.P.map(() => DER); SIP.push(h); for (let i = 1; i < h.P.length; i++) SEG.push([...h.P[i - 1], ...h.P[i], h.t === 1 || h.t === 2 ? .95 : 1.5, no]); return h; };
  const sipD = (x, z, haric = -1) => { let e = 99; for (const [ax, az, bx, bz, w, n] of SEG) { if (n === haric) continue; const dx = bx - ax, dz = bz - az, L = dx * dx + dz * dz || 1, t = kis(((x - ax) * dx + (z - az) * dz) / L, 0, 1), d = hyp(x - ax - dx * t, z - az - dz * t) - w; if (d < e) e = d; } return e; };
  // zikzak: kaba çizgi verilir, düşmana karşı kırıklı siper çıkar (8–11 m'lik kollar, ±1,9 m)
  const zik = (L, gen = 1.9, ad = 9) => { const S = boyla(L), T = S.at(-1), n = Math.max(2, Math.round(T / ad)), o = [L[0].slice()]; for (let k = 1; k < n; k++) { const s = T * k / n; let i = 1; while (S[i] < s) i++; const u = (s - S[i - 1]) / (S[i] - S[i - 1]), a = L[i - 1], b = L[i], l = S[i] - S[i - 1], g = (k & 1 ? 1 : -1) * gen * (.75 + R() * .5); o.push([y2(a[0] + (b[0] - a[0]) * u - (b[1] - a[1]) / l * g), y2(a[1] + (b[1] - a[1]) * u + (b[0] - a[0]) / l * g)]); } o.push(L.at(-1).slice()); return o; };
  // uç: 'r' rampa ile yüzeye çıkar (4,2 m), 'b' bağlı/kapalı
  const siper = (b, L, { uc = 'bb', yan = 0, k = 3, duz = 0, gen, t = 0 } = {}) => { const P = duz ? L.map(p => p.slice()) : zik(L, gen), d = P.map(() => DER); const rampa = bas => { const i = bas ? 0 : P.length - 1, j = bas ? 1 : P.length - 2, l = hyp(P[i][0] - P[j][0], P[i][1] - P[j][1]), u = Math.min(.9, 5 / l), m = [y2(P[i][0] + (P[j][0] - P[i][0]) * u), y2(P[i][1] + (P[j][1] - P[i][1]) * u)]; d[i] = 0; if (bas) { P.splice(1, 0, m); d.splice(1, 0, DER); } else { P.splice(P.length - 1, 0, m); d.splice(d.length - 1, 0, DER); } }; if (uc[0] === 'r') rampa(1); if (uc[1] === 'r') rampa(0); return ekle({ t, b, y: yan, k, P, d }); };
  // ---- 3 Çamlık Siperleri: karargâh çukuru yan yana siper kollarının birleşimidir (22 × 15 m, 2,1 m derin)
  const KX = -500, KZ = -300; for (let i = 0; i < 6; i++) ekle({ t: 0, b: 2, y: 0, k: i === 0 ? 1 : i === 5 ? 2 : 0, cukur: 1, P: [[KX - 9.5, KZ - 6.25 + i * 2.5], [KX + 9.5, KZ - 6.25 + i * 2.5]] });
  siper(2, [[KX - 9.5, KZ], [-528, -300], [-552, -296], [-590, -286], [-622, -270]], { yan: 0 });
  siper(2, [[-622, -270], [-640, -306], [-628, -346], [-590, -368], [-548, -372]]);
  siper(2, [[-506, KZ - 6.25], [-510, -328], [-520, -350], [-548, -372]]);
  siper(2, [[-548, -372], [-520, -400], [-470, -410], [-424, -396], [-396, -376]]);
  siper(2, [[-506, KZ + 6.25], [-510, -272], [-500, -246], [-474, -222], [-470, -196]]);
  siper(2, [[-622, -270], [-604, -236], [-560, -222], [-500, -246]]);
  siper(2, [[-470, -196], [-462, -140], [-420, -80], [-370, -30], [-318, 18], [-250, 34], [-186, 46]], { uc: 'br' }); // köprüye giden bağlantı
  siper(2, [[-404, -268], [-398, -300], [-396, -340], [-396, -376]], { uc: 'rb' });
  siper(2, [[KX + 7, KZ + 6.25], [KX + 7, KZ + 13.6]], { duz: 1, uc: 'br' }); // geniş merdivenin yarığı
  // ---- 2 Krater Sırtı
  siper(1, [[-742, 250], [-716, 268], [-690, 274], [-662, 280], [-640, 287], [-618, 276], [-612, 260]], { uc: 'rr', yan: 0 });
  siper(1, [[-690, 274], [-706, 306], [-700, 340], [-668, 362], [-622, 366], [-580, 352], [-554, 332]], { uc: 'br' }); // değirmene korunaklı yol
  siper(1, [[-622, 366], [-596, 392], [-548, 410], [-500, 412], [-462, 404], [-420, 392]]);
  siper(1, [[-420, 392], [-330, 340], [-250, 304], [-160, 282], [-70, 308], [20, 344], [110, 384], [210, 410], [300, 436], [372, 474], [414, 502]], { gen: 2.4 }); // kaleye giden büyük bağlantı
  // ---- 5 Taş Köprü: suya inen tahta basamaklı siper
  siper(4, [[-150, 84], [-132, 104], [-112, 112], [-97, 101], [-90, 86]], { uc: 'rr' });
  siper(4, [[6, 62], [22, 84], [20, 112], [44, 134]], { uc: 'rr' });
  // ---- 7 Hava Meydanı: pist boyunca
  siper(6, [[-78, -538], [-40, -537], [0, -538], [44, -536], [104, -539]], { uc: 'rr', gen: 1.3 });
  siper(6, [[140, -538], [190, -536], [250, -542], [300, -556]], { uc: 'rr', gen: 1.5 });
  siper(6, [[44, -536], [52, -506], [70, -478], [66, -440]], { uc: 'br' });
  // ---- 1 Harabe Köy: kıyıya bakan savunma; 4 iskele: sahil yolu; 6 kale: kara kapısı
  siper(0, [[512, -352], [506, -320], [510, -290], [504, -262]], { uc: 'rr' });
  siper(0, [[250, -214], [262, -180], [292, -160], [330, -166]], { uc: 'rr' });
  siper(3, [[448, 40], [432, 84], [416, 130], [410, 190], [420, 250], [432, 282]], { uc: 'rr' });
  siper(5, [[520, 536], [528, 560], [552, 584], [576, 588]], { uc: 'rr' });

  // ---- tüneller. Ağız: siperden (ya da çukurdan) inen yarma; tavan üstünde en az 0,9 m toprak
  const ORT = .9; const tunel = (b, ad, P0, oda, bas, son, hedef) => { // P0: kaba çizgi; ilk ve son nokta siper tabanındadır. bas/son: yarma başlangıç kotu (yoksa arazi − DER)
    const Sk = [], S0 = boyla(P0), T = S0.at(-1), n = Math.round(T / 2); for (let k = 0; k <= n; k++) { const s = T * k / n; let i = 1; while (i < S0.length - 1 && S0[i] < s) i++; const u = (s - S0[i - 1]) / (S0[i] - S0[i - 1]); Sk.push([P0[i - 1][0] + (P0[i][0] - P0[i - 1][0]) * u, P0[i - 1][1] + (P0[i][1] - P0[i - 1][1]) * u]); }
    const m = Sk.length, h = Sk.map(p => Math.min(...[[0, 0], [1.5, 0], [-1.5, 0], [0, 1.5], [0, -1.5]].map(q => al(p[0] + q[0], p[1] + q[1])))), dL = T / n, EG = .36, y = new Array(m), ya = bas ?? al(...P0[0]) - DER, yb = son ?? al(...P0.at(-1)) - DER;
    // üst sınır: örtü; iki uçtan EG eğimiyle iner. hedef: düz gidilecek kot
    const tv = h.map((v, i) => v - TH - ORT - (i * dL < 30 || (m - 1 - i) * dL < 30 ? 0 : 1)), alt = i => Math.max(ya - EG * i * dL, yb - EG * (m - 1 - i) * dL); for (let i = 0; i < m; i++) y[i] = Math.max(alt(i), Math.min(hedef ?? 1e9, tv[i]));
    // eğim sınırı (.2; ağızlarda EG), sonra örtüyü bozmadan yumuşatma
    const E1 = .2; for (let i = 1; i < m; i++) y[i] = Math.min(y[i], y[i - 1] + (m - i < 24 ? EG : E1) * dL); for (let i = m - 2; i >= 0; i--) y[i] = Math.min(y[i], y[i + 1] + (i < 24 ? EG : E1) * dL); for (let t = 0; t < 40; t++) { const e = y.slice(); for (let i = 1; i < m - 1; i++) y[i] = Math.max(alt(i), Math.min(e[i], (e[i - 1] + e[i] + e[i + 1]) / 3)); }
    let i0 = 0; while (i0 < m && y[i0] > h[i0] - TH - ORT + .25) i0++; let i1 = m - 1; while (i1 > 0 && y[i1] > h[i1] - TH - ORT + .25) i1--; if (i1 - i0 < 4) { console.log(y.map(v => v.toFixed(1)).join(' '), '\n', h.map(v => v.toFixed(1)).join(' ')); throw Error('tünel örtüsüz: ' + ad); }; for (let i = i0; i <= i1; i++) if (y[i] > h[i] - TH - .5) console.log('örtü az', ad, Sk[i].map(Math.round), (h[i] - TH - y[i]).toFixed(2));
    const no = TUN.length, yar = (a, c, k) => { const P = [], d = []; const g = a < c ? 1 : -1; for (let i = a; i !== c + g; i += g) if (i === a || i === c || Math.abs(i - a) % 3 === 0) { P.push(Sk[i].map(y2)); d.push(y2(y[i])); } return ekle({ t: 3, b, y: 0, k, P, d, tun: no }); }; yar(0, i0, 3); yar(m - 1, i1, 3);
    const P = [], yy = []; for (let i = i0; i <= i1; i++) if (i === i0 || i === i1 || (i - i0) % 4 === 0 && i1 - i > 1) { P.push(Sk[i].map(y2)); yy.push(y2(y[i])); }
    const S = boyla(P), O = oda.map(o => { const s = S.at(-1) * o; let i = 1; while (i < P.length - 1 && S[i] < s) i++; const a = P[i - 1], c = P[i], l = S[i] - S[i - 1], u = (s - S[i - 1]) / l; return [y2(a[0] + (c[0] - a[0]) * u), y2(a[1] + (c[1] - a[1]) * u), y2(yy[i - 1] + (yy[i] - yy[i - 1]) * u), +((c[0] - a[0]) / l).toFixed(6), +((c[1] - a[1]) / l).toFixed(6)]; }); const t = { ad, P, y: yy, O, boy: S.at(-1), u: ['siper', 'siper'], b }; TUN.push(t); return t; };
  tunel(2, 'KARARGÂH SIĞINAĞI', [[KX + 9.6, KZ], [-470, -300], [-440, -302], [-416, -296], [-398, -300]], [.3, .62], al(KX, KZ) - DER);
  tunel(2, 'ÇAMLIK – KRATER TÜNELİ', [[-510, -272], [-534, -258], [-560, -196], [-590, -100], [-612, 20], [-640, 130], [-672, 210], [-690, 274]], [.12, .5, .86]);
  tunel(2, 'ÇAMLIK – KALE TÜNELİ', [[-462, -140], [-440, -128], [-420, -40], [-396, 60], [-372, 160], [-350, 250], [-330, 318], [-330, 340]], [.2, .55, .85]);
  tunel(5, 'KALE TÜNELİ', [[414, 502], [470, 528], [556, 546], [610, 548], [642, 548]], [.3, .72], null, 18); // avluya çıkar
  tunel(5, 'KALE ALT GEÇİDİ', [[626, 420], [626, 440], [629, 480], [628, 526]], [.5], 5, 18); // sahilden avluya

  // ---- yapılar (kit1915 yerleri): [ad, x, z, yaw, y]
  const bos0 = []; const PROP = yapilar({ A, al, R, rr, sipD, yolD, kiyiD, dereD, egim, KX, KZ }); for (const p of PROP) bos0.push([p[1], p[2], p[5] || 2]);
  const bos = (x, z, r) => !bos0.some(q => hyp(q[0] - x, q[1] - z) < q[2] + r);
  // ---- kraterler: [x, z, r, derinlik]
  const KRATER = [[-640, 308, 9.5, 2.6], [-600, 320, 5, 1.5], [-655, 334, 6.5, 1.8], [-672, 302, 3.4, 1.1], [-594, 262, 6, 1.7], [-562, 276, 4.4, 1.3], [-530, 300, 5.5, 1.6], [-540, 356, 4, 1.2], [-478, -318, 2.6, .8], [-524, -284, 3, .9], [-10, 66, 5, 1.5], [14, -588, 5.4, 1.5], [74, -588, 4.2, 1.2], [352, -247, 2.2, .5]], KSU = [0, 2, 4]; // KSU: yağmur suyu birikenler
  const krOk = (x, z, r) => al(x, z) > 2.5 && kiyiD(x, z) > r + 12 && dereD(x, z) > r + 16 && sipD(x, z) > r * 1.35 + 1.4 && yolD(x, z) > r * 1.35 + .6 && bos(x, z, r * 1.35) && !KRATER.some(k => hyp(k[0] - x, k[1] - z) < (k[2] + r) * 1.25) && !TUN.some(t => t.P.some((p, i) => hyp(p[0] - x, p[1] - z) < r + 6 && al(x, z) - t.y[i] - TH < 4)) && Math.abs(x) < Y - 40 && Math.abs(z) < Y - 40;
  const krSerp = (cx, cz, yr, n) => { for (let i = 0, k = 0; k < n && i < n * 40; i++) { const a = R() * 6.283, d = Math.sqrt(R()) * yr, x = cx + cos(a) * d, z = cz + sin(a) * d, r = 1.8 + R() * R() * 4.6; if (!krOk(x, z, r)) continue; KRATER.push([y2(x), y2(z), y2(r), y2(Math.min(r * .32, 1.9))]); k++; } }; krSerp(-630, 300, 180, 120); krSerp(-500, -300, 190, 40); krSerp(-250, 180, 260, 44); krSerp(90, -560, 260, 16); krSerp(200, 420, 260, 30); krSerp(300, -100, 260, 18); krSerp(0, 0, 900, 90);
  // ---- dikenli tel: cephe siperlerinin önünde, 4 m'lik kazık aralığı
  const TEL = [], tel = L => { const S = boyla(L), T = S.at(-1), n = Math.round(T / 4); let p = []; const at = () => { if (p.length >= 6) TEL.push(p); p = []; }; for (let k = 0; k <= n; k++) { const s = T * k / n; let i = 1; while (i < S.length - 1 && S[i] < s) i++; const u = (s - S[i - 1]) / (S[i] - S[i - 1]), x = L[i - 1][0] + (L[i][0] - L[i - 1][0]) * u + rr(-.7, .7), z = L[i - 1][1] + (L[i][1] - L[i - 1][1]) * u + rr(-.7, .7); if (sipD(x, z) < 1.6 || yolD(x, z) < 2.4 || KRATER.some(k => hyp(k[0] - x, k[1] - z) < k[2] + .8) || !bos(x, z, 1) || al(x, z) < 2) { at(); continue; } p.push(y2(x), y2(z)); } at(); };
  for (const o of [0, 5]) { tel([[-610 - o, 300], [-604 - o, 330], [-620 - o, 352]]); tel([[-745, 236 - o], [-690, 256 - o], [-640, 268 - o], [-625, 256 - o]]); tel([[-382 + o, -380], [-380 + o, -330], [-384 + o, -280]]); tel([[-560, 318 + o], [-530, 340 + o], [-520, 380 + o]]); tel([[-400, 408 + o], [-320, 356 + o], [-240, 322 + o], [-160, 298 + o]]); tel([[522 + o, -352], [518 + o, -310], [516 + o, -262]]); tel([[462 + o, 130], [456 + o, 210], [452 + o, 262]]); tel([[-80, -522 + o], [0, -522 + o], [30, -522 + o]]); tel([[140, -522 + o], [230, -524 + o], [290, -536 + o]]); }
  // ---- siper köprüleri ve merdivenleri
  const SKOP = [], MERD = [], uz2 = (L, x, z, r) => L.some(q => hyp(q[0] - x, q[1] - z) < r); SIP.forEach((h, n) => { if (h.t || h.cukur) return; let s = 30 + R() * 30; for (let i = 0; i < h.P.length - 1; i++) { const [ax, az] = h.P[i], [bx, bz] = h.P[i + 1], L = hyp(bx - ax, bz - az); s += L; if (s < 62 || L < 6.5 || h.d[i] < 2 || h.d[i + 1] < 2) continue; const x = (ax + bx) / 2, z = (az + bz) / 2, ux = (bx - ax) / L, uz = (bz - az) / L; if (SIP.some((o, m) => m !== n && o.P.some(p => hyp(p[0] - x, p[1] - z) < 6)) || sipD(x - uz * 2.7, z + ux * 2.7, n) < 1.4 || sipD(x + uz * 2.7, z - ux * 2.7, n) < 1.4) continue; SKOP.push([y2(x), y2(z), +(-uz).toFixed(6), +ux.toFixed(6)]); s = R() * 20; } });
  for (const [a, b] of [[1, 20], [-1, 9]]) SIP.forEach((h, n) => { if (h.t || h.cukur) return; let s = b; for (let i = 0; i < h.P.length - 1; i++) { const [ax, az] = h.P[i], [bx, bz] = h.P[i + 1], L = hyp(bx - ax, bz - az), ux = (bx - ax) / L, uz = (bz - az) / L; s += L; if (L < 4 || s < 26 || h.d[i] < 2 || h.d[i + 1] < 2) continue; for (const t of [.5, .35, .65, .25, .75]) { const cx = ax + ux * L * t, cz = az + uz * L * t, nx = -uz * a, nz = ux * a, x = cx + nx * 1.5, z = cz + nz * 1.5; if (uz2(MERD, x, z, 2.6) || uz2(SKOP, cx, cz, 2.8) || [.6, 1.4, 2.2].some(d => sipD(x + nx * d, z + nz * d, n) < .9) || sipD(cx, cz, n) < 2.4 || !bos(x, z, .6)) continue; MERD.push([y2(x), y2(z), +Math.atan2(nx, nz).toFixed(3)]); s = 0; break; } } });
  for (const [x, z, a] of [[KX - 5, KZ + 7.75, 0], [KX + 4, KZ - 7.75, Math.PI]]) MERD.push([x, z, +a.toFixed(3)]);
  // ---- ganimet
  const GAN = [], TGAN = [], TSIP = [], gek = (x, y, z) => GAN.push([y2(x), y2(y), y2(z)]);
  for (const h of SIP) { if (h.t) continue; let s = R() * 5; for (let i = 0; i < h.P.length - 1; i++) { const [ax, az] = h.P[i], [bx, bz] = h.P[i + 1], L = hyp(bx - ax, bz - az); while (s < L - .8) { if (s > .8 && h.d[i] > 2 && h.d[i + 1] > 2) { const t = s / L, v = rr(-.5, .5), x = ax + (bx - ax) * t - (bz - az) / L * v, z = az + (bz - az) * t + (bx - ax) / L * v; gek(x, al(x, z) - DER, z); } s += rr(3.6, 6.6); } s -= L; } }
  TUN.forEach((t, n) => { const S = boyla(t.P), T = S.at(-1), at = s => { let i = 1; while (i < S.length - 1 && S[i] < s) i++; const a = t.P[i - 1], b = t.P[i], l = S[i] - S[i - 1], u = (s - S[i - 1]) / l; return [a[0] + (b[0] - a[0]) * u, a[1] + (b[1] - a[1]) * u, t.y[i - 1] + (t.y[i] - t.y[i - 1]) * u, (b[0] - a[0]) / l, (b[1] - a[1]) / l]; }; let no = 0, yan = 1; const tg = (x, y, z, ux, uz) => TGAN.push([y2(x), y2(y), y2(z), y2(ux), y2(uz), no++ % 3]), k = kis(Math.round(T / 40) + 2, 3, 12);
    for (let i = 0; i < k; i++) { const [x, z, y, ux, uz] = at(5 + (T - 10) * i / (k - 1)); yan = -yan; tg(x - uz * 1.12 * yan, y, z + ux * 1.12 * yan, ux, uz); } for (const [x, z, y, ux, uz] of t.O) { for (const [a, v] of [[-.9, -2.3], [.9, 2.35]]) tg(x + ux * a - uz * v, y, z + uz * a + ux * v, ux, uz); for (const [a, v] of [[-3, 1.7], [1.2, 1.7], [-2.6, -1.8], [2.6, -1.8]]) gek(x + ux * a - uz * v, y, z + uz * a + ux * v); }
    for (let s = 24; s < T - 18; s += rr(26, 40)) { const [x, z, y, ux, uz] = at(s); if (t.O.some(o => hyp(o[0] - x, o[1] - z) < 7)) continue; yan = -yan; TSIP.push([n, y2(x - uz * .95 * yan), y2(z + ux * .95 * yan), y2(y), +Math.atan2(ux, uz).toFixed(3), R() * 4 | 0]); } });
  // ---- doğuş yerleri: bölge başına birkaç; düz, açık, siper ve yapı dışında
  const INIS = []; const inOk = (x, z) => al(x, z) > 2.2 && egim(x, z, 5) < .24 && sipD(x, z) > 4 && bos(x, z, 2.5) && kiyiD(x, z) > 12 && dereD(x, z) > 20 && !KRATER.some(k => hyp(k[0] - x, k[1] - z) < k[2] * 1.3 + 2) && !TEL.some(t => t.some((v, i) => i % 2 === 0 && hyp(v - x, t[i + 1] - z) < 5)) && Math.abs(x) < 900 && Math.abs(z) < 900;
  for (const [ad, x, z, r] of YER) for (let i = 0, n = 0; i < 400 && n < 4; i++) { const a = R() * 6.283, d = r * (.35 + R() * .85), X = x + cos(a) * d, Z = z + sin(a) * d; if (!inOk(X, Z) || uz2(INIS, X, Z, 75)) continue; INIS.push([Math.round(X), Math.round(Z), y2(Math.atan2(X - x, Z - z))]); n++; }
  for (let i = 0; i < 3000 && INIS.length < 34; i++) { const X = rr(-860, 480), Z = rr(-860, 860); if (inOk(X, Z) && !uz2(INIS, X, Z, 210)) INIS.push([Math.round(X), Math.round(Z), y2(R() * 6.283)]); }
  return { A, al, egim, kiyiD, yolD, dereD, SIP, TUN, sipD, SEG, R, rr, KX, KZ, bos, PROP, KRATER, KSU, TEL, SKOP, MERD, GAN, TGAN, TSIP, INIS }; }

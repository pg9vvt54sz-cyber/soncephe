// SON CEPHE – "Kum Kale" arena planı: duvarlar, kemerli geçitler, pencereler, balkonlar, siperler. Saf veri; three.js bilmez.
// Oyun (arena.js) hem görüntüyü hem çarpışmayı buradan kurar; sunucudaki arena.json.gz aynı plandan dökülür (v27/t/ar_dok.mjs).
export const HALF = 60, HALFZ = 50, WORLD = 120, C = 0.5, NX = 240, NZ = 200;
// Hücre (0,5 m): [eşik, tavan, üst]. Açık hava: eşik 0, tavan 99. Dolu bina: eşik = üst. Kemer/tünel: eşik 0, tavan c, üst h. Pencere: eşik 1, tavan 2,2.
export const esik = new Float32Array(NX * NZ), tavan = new Float32Array(NX * NZ), ust = new Float32Array(NX * NZ), renk = new Uint8Array(NX * NZ);
export const ACIK = 99, KUTU = [], KAT = [], ESYA = [], KEMER = [], NOKTA = [], ISARET = [], TENTE = [], IP = [];
export const RENK = [0xf2e6cf, 0xe9d3ab, 0xe2bf8c, 0xf5eee0, 0xd9a878, 0xe6cbb0, 0xd8c6a0, 0xcf9a72];
export const DOGUS = [[[-51, -9], [-51, -5.5], [-51, -2], [-51, 1.5], [-51, 5], [-51, 8.5], [-47.5, -7], [-47.5, 7]], []]; DOGUS[1] = DOGUS[0].map(([x, z]) => [-x, -z]);
export const BOLGELER = [['BATI KARARGÂH', -48, 0, 13], ['DOĞU KARARGÂH', 48, 0, 13], ['MEYDAN', 0, 0, 16], ['A BÖLGESİ', 0, -31, 13], ['B BÖLGESİ', 0, 31, 13], ['DAR SOKAK', -27, -38, 12], ['DAR SOKAK', 27, -38, 12], ['KAPALI ÇARŞI', -27, 34, 13], ['KAPALI ÇARŞI', 27, 34, 13]];
const X = [-60, -54, -42, -33, -22, -12, -2.5, 2.5, 12, 22, 33, 42, 54, 60], Z = [-50, -42, -35, -26, -14, -5, 5, 14, 26, 30, 38, 43, 50], ara = (L, v) => { let i = 0; while (i < L.length - 2 && v >= L[i + 1]) i++; return i; };
const gez = (x0, x1, z0, z1, f) => { for (let j = Math.round((z0 + HALFZ) / C); j < Math.round((z1 + HALFZ) / C); j++) for (let i = Math.round((x0 + HALF) / C); i < Math.round((x1 + HALF) / C); i++) if (i >= 0 && j >= 0 && i < NX && j < NZ) f(j * NX + i); };
const ayna = f => { f((a, b, c, d, ...o) => [a, b, c, d, ...o], 1); f((a, b, c, d, ...o) => [-b, -a, c, d, ...o], -1); }; // doğu-batı aynası
const don = f => { f((a, b, c, d, ...o) => [a, b, c, d, ...o], 1); f((a, b, c, d, ...o) => [-b, -a, -d, -c, ...o], -1); }; // yarım tur
const ac = (x0, x1, z0, z1, c = ACIK, s = 0) => gez(x0, x1, z0, z1, k => { if (c === ACIK) { esik[k] = 0; tavan[k] = ACIK; } else { esik[k] = s; tavan[k] = c; } });
const boy = (x0, x1, z0, z1, h) => gez(x0, x1, z0, z1, k => { ust[k] = h; });
const kapat = (x0, x1, z0, z1, h) => gez(x0, x1, z0, z1, k => { tavan[k] = ACIK; esik[k] = ust[k] = h; if (x1 - x0 < 0.6 && z1 - z0 < 0.6) renk[k] = 7; });
const kemer = (x0, x1, z0, z1, h, en) => KEMER.push([x0, x1, z0, z1, h, en]); // en: kemerin açıldığı eksen
const kutu = (x0, x1, z0, z1, y0, h, mat = 'beton', gor) => KUTU.push([Math.min(x0, x1), Math.max(x0, x1), Math.min(z0, z1), Math.max(z0, z1), y0 || null, h, mat, gor || 'tas']);

// ---- dolu bina kütlesi: parsellere göre yükseklik ve sıva rengi
for (let j = 0; j < NZ; j++) for (let i = 0; i < NX; i++) { const x = -HALF + (i + 0.5) * C, z = -HALFZ + (j + 0.5) * C, a = ara(X, x), b = ara(Z, z), h = ((a * 73856093) ^ (b * 19349663) ^ 0x5f3) >>> 0, dis = Math.abs(x) > 54 || z < -42 || z > 43, k = j * NX + i; esik[k] = ust[k] = 5.6 + (h % 5) * 0.65 + (dis ? 1.4 : 0); tavan[k] = ACIK; renk[k] = (h >> 5) % RENK.length; }
// ---- sokaklar ve meydanlar
ayna(m => { ac(...m(-54, -42, -18, 18)); ac(...m(-50, -42, -42, -19)); ac(...m(-54, -50, -29, -19)); ac(...m(-54, -42, 19, 40));
  boy(...m(-54, -42, -19, -18, 4.4)); boy(...m(-54, -42, 18, 19, 4.4)); ac(...m(-50, -46, -19, -18, 3.3)); ac(...m(-50, -46, 18, 19, 3.3)); kemer(...m(-50, -46, -19, -18, 3.3, 'x')); kemer(...m(-50, -46, 18, 19, 3.3, 'x'));
  // dar sokak (kuzey)
  ac(...m(-42, -12, -41, -35)); ac(...m(-29, -24, -41, -35, 3.5)); kemer(...m(-29, -24, -41, -35, 3.5, 'z')); kapat(...m(-37, -35.5, -41, -38, 3.2)); kapat(...m(-19.5, -18, -38, -35, 3.2));
  // orta yol ve ara sokaklar
  ac(...m(-42, -26, -5, 5)); ac(...m(-33, -30, -35, -5)); ac(...m(-33, -30, -17, -14, 3.2)); kemer(...m(-33, -30, -17, -14, 3.2, 'x')); ac(...m(-33, -30, 5, 30)); ac(...m(-33, -30, 13, 16, 3.2)); kemer(...m(-33, -30, 13, 16, 3.2, 'x'));
  // kapalı çarşı (güney): kubbeli tünel, tepe ışıklıkları
  ac(...m(-42, -12, 30, 38, 4.3)); boy(...m(-42, -12, 30, 38, 6.2)); for (const x of [-38, -29.5, -21]) ac(...m(x, x + 2, 32.5, 35.5)); for (const x of [-40.5, -34.5, -26, -17.5]) for (const z of [31.5, 36]) kapat(...m(x, x + 0.5, z, z + 0.5, 6.2)); kemer(...m(-42, -41.5, 30, 38, 4.3, 'z')); kemer(...m(-13, -12, 30, 38, 4.3, 'z')); });
ac(-12, 12, -42, -20); ac(-26, 26, -14, 14); ac(-12, 12, 20, 42); // A bölgesi, meydan, B bölgesi
for (const s of [-1, 1]) { const [a, b] = s < 0 ? [-20, -14] : [14, 20]; boy(-2.5, 2.5, a, b, 5.6); ac(-2.5, 2.5, a, b, 3.6); kemer(-2.5, 2.5, a, b, 3.6, 'x'); }
don(m => { // orta kapılar şaşırtmalı: üsten üsse görüş hattı yok
  kapat(...m(-27, -26, -0.5, 5, 5)); boy(...m(-27, -26, -5, -0.5, 5)); ac(...m(-27, -26, -5, -0.5, 3.8)); kemer(...m(-27, -26, -5, -0.5, 3.8, 'z'));
  // pencereli ev: ara sokak ↔ bölge, meydana bakan pencereler
  ac(...m(-28, -14, -25, -14.5, 3)); ac(...m(-30, -28, -21.5, -19.5, 2.4)); ac(...m(-14, -12, -23.5, -21.5, 2.4)); for (const x of [-25, -21, -17]) ac(...m(x, x + 1.5, -14.5, -14, 2.3, 1)); kapat(...m(-21.5, -21, -25, -21, 6.9)); });

// ---- balkonlar: 3 m yüksekte, merdivenli
don((m, s) => { const [x0, x1, z0, z1] = m(10, 24, -14, -10.5); KUTU.push([x0, x1, z0, z1, 2.72, 3, 'beton', 'blok']); KAT.push([x0, x1, z0, z1, 3]); const r = m(3.5, 10, -14, -11.5); KAT.push([r[0], r[1], r[2], r[3], 'x', s > 0 ? 0 : 3, s > 0 ? 3 : 0]);
  for (let i = 0; i < 13; i++) { const h = (i + 0.5) * 3 / 13, a = m(3.5 + i * 0.5, 4 + i * 0.5, -14, -11.5); ESYA.push(['basamak', a[0], a[1], a[2], a[3], Math.max(0, h - 0.5), h + 0.115]); }
  const yan = m(7, 10, -11.5, -11.3); kutu(...yan, 0, 1.4, 'beton', 'siva'); // merdiven altı duvarı
  for (const x of [10.2, 14.6, 19.2, 23.6]) kutu(...m(x, x + 0.4, -10.9, -10.5), 0, 2.72, 'beton', 'tas'); kutu(...m(10, 24, -10.62, -10.5), 3, 3.95, 'beton', 'korkuluk'); kutu(...m(23.88, 24, -14, -10.5), 3, 3.95, 'beton', 'korkuluk'); kutu(...m(9.9, 10.02, -11.4, -10.5), 3, 3.95, 'beton', 'korkuluk'); });
// ---- meydanın ortası: taş çeşme (sebil)
KAT.push([-3.2, 3.2, -3.2, 3.2, 0.3]); ESYA.push(['cesme', -3.2, 3.2, -3.2, 3.2, 0, 0.3]); kutu(-1.8, 1.8, -1.8, 1.8, 0, 3.6, 'beton', 'cesme');
// ---- siperler
const sandik = (x, z, w = 1.3, h = w, y = 0, d = w) => { kutu(x - w / 2, x + w / 2, z - d / 2, z + d / 2, y, y + h, 'tahta', 'sandik'); KAT.push([x - w / 2, x + w / 2, z - d / 2, z + d / 2, y + h]); };
const varil = (x, z) => { ESYA.push(['varil', x, z]); KUTU.push([x - 0.3, x + 0.3, z - 0.3, z + 0.3, null, 0.95, 'metal', '']); };
const torba = (x, z, w, d) => kutu(x - w / 2, x + w / 2, z - d / 2, z + d / 2, 0, 1.05, 'toprak', 'torba');
const duvar = (x, z, w, d, h = 1.15) => kutu(x - w / 2, x + w / 2, z - d / 2, z + d / 2, 0, h, 'beton', 'duvar');
const saksi = (x, z, r = 0.75) => { kutu(x - r, x + r, z - r, z + r, 0, 0.75, 'beton', 'saksi'); ESYA.push(['hurma', x, z]); KUTU.push([x - 0.18, x + 0.18, z - 0.18, z + 0.18, 0.75, 5.4, 'agac', '']); };
don((m, s) => { const P = (f, x, z, ...o) => f(x * s, z * s, ...o);
  P(sandik, -14, -4.5, 1.5); P(sandik, -14, -2.9, 1.5, 1.1); P(sandik, -14.1, -4.4, 1.0, 1.0, 1.5); P(torba, -9.5, 6.2, 3.4, 0.8); P(duvar, -19, 6.5, 0.7, 4); P(sandik, -22.5, 0.5, 1.4); P(varil, -22.4, 1.7); P(saksi, -18.5, -9.5); P(saksi, -6.5, -9.2); P(sandik, 13.6, -12.6, 1.3); P(varil, 21.6, -12.8); P(varil, 22.3, -12.6); });
ayna((m, s) => { const P = (f, x, z, ...o) => f(x * s, z, ...o);
  P(sandik, -36, 0, 1.6); P(sandik, -36, 1.65, 1.5, 1.2); P(sandik, -40.6, -4.1, 1.4); P(torba, -45.2, -11, 0.8, 3.2); P(torba, -45.2, 11, 0.8, 3.2); P(sandik, -53, -14.5, 1.6); P(sandik, -53, 14.4, 1.6); P(sandik, -52.9, 12.8, 1.2); P(saksi, -44, -16.4); P(saksi, -44, 16.4);
  P(sandik, -48.6, -30, 1.5); P(sandik, -47, -30.1, 1.5, 1.2); P(varil, -49.4, -35); P(sandik, -43, -40.9, 1.3); P(sandik, -51.8, 29, 1.6); P(sandik, -46, 26.5, 1.5); P(varil, -46.2, 28); P(sandik, -53, 37, 1.5);
  P(sandik, -33.9, -36, 1.4); P(varil, -22.4, -40.4); P(sandik, -15, -40, 1.5); P(varil, -32.5, -24); P(sandik, -30.7, 22, 1.2);
  P(tezgah, -32, 30.6, 3); P(tezgah, -23.5, 37.4, 3); P(tezgah, -15.2, 30.6, 3); P(sandik, -37, 34.5, 1.4); P(sandik, -24.2, 33.6, 1.5); P(sandik, -24.2, 35.1, 1.3, 1); P(torba, -16.2, 34.6, 0.8, 2.6);
  P(duvar, -7.5, -24.5, 0.7, 3.4); P(sandik, -9.5, -33, 1.6); P(sandik, -7.8, -33.1, 1.6, 1.2); P(sandik, -4.2, -39.8, 1.5); P(varil, -11.3, -21); P(saksi, -10.6, -28.6);
  P(torba, -7, 25.2, 3, 0.8); P(sandik, -8.6, 36.5, 1.6); P(sandik, -8.5, 38, 1.4, 1.1); P(varil, -10.9, 21); P(varil, -10.9, 21.8); });
function tezgah(x, z, w) { kutu(x - w / 2, x + w / 2, z - 0.55, z + 0.55, 0, 0.98, 'tahta', 'tezgah'); }
sandik(0, -32, 1.8); sandik(1.75, -31.9, 1.6, 1.2); sandik(-0.1, -30.2, 1.6, 1.2); sandik(0.05, -32, 1.1, 1.1, 1.8); // A bölgesinin ortası
duvar(0, 30.4, 4.6, 0.8, 1.2); sandik(-1.5, 32, 1.6); sandik(1.6, 32.2, 1.6, 1.3); torba(0, 38.6, 3.4, 0.8); // B bölgesinin ortası
ISARET.push(['A', 0, -26.2, 2.1], ['B', 0, 26.6, 2.1]);
// ---- bez tenteler [x0,x1,z0,z1,y duvar, y uç, yön, renk], sokağa gerili ipler [x0,z0,x1,z1,y]
ayna((m, s) => { const T = (x0, x1, z0, z1, y0, y1, yon, r) => TENTE.push([...m(x0, x1, z0, z1), y0, y1, yon === 'x+' && s < 0 ? 'x-' : yon, r]); // yön: duvardan sokağa
  T(-34, -30, 30.02, 31.7, 2.75, 2.35, 'z+', 0); T(-25.4, -21.6, 36.3, 37.98, 2.75, 2.35, 'z-', 1); T(-17, -13.4, 30.02, 31.7, 2.75, 2.35, 'z+', 2); T(-11.98, -9.6, 22, 27.5, 3.2, 2.6, 'x+', 1); T(-41, -37.5, 3.2, 4.98, 3, 2.5, 'z-', 2); T(-22, -17, 12, 13.98, 3, 2.5, 'z-', s > 0 ? 0 : 1); });
for (const [x, z] of [[-31.5, -28], [31.5, -28], [-31.5, 24], [31.5, 24]]) IP.push([x - 1.5, z, x + 1.5, z, 4.3]); for (const x of [-40, -21.5, -15.5, 15.5, 21.5, 40]) IP.push([x, -41, x + (x > 0 ? 0.6 : -0.6), -35, 4.6]);
// ---- bot dolaşma noktaları (zeminde)
for (const [x, z] of [[0, -23], [-5, -28], [5, -28], [-5, -36], [5, -36], [10, -38], [-10, -38], [0, 23], [-5, 28], [5, 28], [-5, 40], [5, 40], [-10, 34], [10, 34], [0, -6], [0, 6], [-7, 0], [7, 0], [-12, 8], [12, -8], [-20, 9], [20, -9], [-24, -3], [24, 3], [-20, -4], [20, 4]]) NOKTA.push([x, z]);
for (const s of [-1, 1]) for (const [x, z] of [[48, -24], [47, -38], [40, -38], [32, -38], [26, -38], [16, -37], [31.5, -30], [31.5, -20], [31.5, -10], [38, 3], [31, 0], [31.5, 10], [31.5, 19], [31.5, 27], [48, 24], [46, 34], [39, 36], [31, 34], [27, 32], [19, 34.5], [48, 0]]) NOKTA.push([x * s, z]);
for (const [x, z] of [[-25, -19], [-17, -19], [25, 19], [17, 19]]) NOKTA.push([x, z]);

// ---- hücreler → çarpışma kutuları (aynı değerli dikdörtgenler birleştirilir)
export function kutular() { const L = [], d = new Uint8Array(NX * NZ), es = (a, b) => esik[a] === esik[b] && tavan[a] === tavan[b] && ust[a] === ust[b];
  for (let j = 0; j < NZ; j++) for (let i = 0; i < NX; i++) { const k = j * NX + i; if (d[k]) continue; let w = 1, h = 1; while (i + w < NX && !d[k + w] && es(k, k + w)) w++; dis: while (j + h < NZ) { for (let t = 0; t < w; t++) if (d[k + h * NX + t] || !es(k, k + h * NX + t)) break dis; h++; } for (let b = 0; b < h; b++) for (let t = 0; t < w; t++) d[k + b * NX + t] = 1;
    const r = [-HALF + i * C, -HALF + (i + w) * C, -HALFZ + j * C, -HALFZ + (j + h) * C]; if (esik[k] > 0) L.push([...r, null, esik[k], 'beton']); if (tavan[k] < ACIK) L.push([...r, tavan[k], ust[k], 'beton']); }
  for (const [x0, x1, z0, z1, h, en] of KEMER) { const a = en === 'x' ? x0 : z0, b = en === 'x' ? x1 : z1, w = b - a, yk = Math.min(0.9, w * 0.24); for (const [u, v] of [[0.12, 0.85], [0.26, 0.42]]) for (const s of [0, 1]) { const p = s ? b - u * w * 0.5 : a, q = s ? b : a + u * w * 0.5; L.push(en === 'x' ? [p, q, z0, z1, h - yk * v, h, 'beton'] : [x0, x1, p, q, h - yk * v, h, 'beton']); } } // kemer omuzları
  for (const k of KUTU) L.push(k.slice(0, 7)); return L; }
export const hucre = (x, z) => { const i = Math.floor((x + HALF) / C), j = Math.floor((z + HALFZ) / C); return i < 0 || j < 0 || i >= NX || j >= NZ ? -1 : j * NX + i; };
export function bolgeAdi(x, z) { let e = 'KUM KALE', m = 1.25; for (const [ad, a, b, r] of BOLGELER) { const d = Math.hypot(x - a, z - b) / r; if (d < m) { m = d; e = ad; } } return e; }

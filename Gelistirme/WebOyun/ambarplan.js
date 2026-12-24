// SON CEPHE – "Ambar" 4v4 planı: konteynerler, raflar, yürüme yolu, sandıklar. Saf veri; three.js bilmez. Batı ile doğu yarısı yarım turla aynıdır.
// Oyun (ambar.js) hem görüntüyü hem çarpışmayı buradan kurar; sunucudaki ambar.json.gz aynı plandan dökülür (ar_dok.mjs).
export const HALF = 30, HALFZ = 20, WORLD = 60, TAVAN = 8.6;
export const KUTU = [], KAT = [], NOKTA = [], NESNE = []; // KUTU: [x0,x1,z0,z1,y0|null,h,malzeme] · NESNE: görüntü [tür, x0,x1,y0,y1,z0,z1, ek]
export const DOGUS = [[[-27.6, -4.5], [-27.6, 4.5], [-27.6, -10], [-27.6, 10], [-25.4, -15.5], [-25.4, 15.5], [-25.2, -7], [-25.2, 7]], []]; DOGUS[1] = DOGUS[0].map(([x, z]) => [-x, -z]);
export const BOLGELER = [['MAVİ ÜS', -26, 0, 7], ['KIZIL ÜS', 26, 0, 7], ['ORTA', 0, 0, 7], ['KUZEY YOLU', 0, -17, 8], ['GÜNEY YOLU', 0, 17, 8], ['RAFLAR', -15, 12, 6], ['RAFLAR', 15, -12, 6], ['KONTEYNERLER', -11, -8, 7], ['KONTEYNERLER', 11, 8, 7]];
const kutu = (tur, x0, x1, y0, y1, z0, z1, mat, ek, ust) => { [x0, x1] = [Math.min(x0, x1), Math.max(x0, x1)]; [z0, z1] = [Math.min(z0, z1), Math.max(z0, z1)]; KUTU.push([x0, x1, z0, z1, y0 || null, y1, mat]); if (ust) KAT.push([x0, x1, z0, z1, y1]); if (tur) NESNE.push([tur, x0, x1, y0, y1, z0, z1, ek]); };
const iki = f => { for (const s of [1, -1]) f((tur, x0, x1, y0, y1, z0, z1, mat, ek, ust) => kutu(tur, x0 * s, x1 * s, y0, y1, z0 * s, z1 * s, mat, typeof ek === 'function' ? ek(s) : ek, ust), s); };
// ---- dış duvarlar ve çatı
for (const s of [-1, 1]) { kutu('duvar', -HALF, HALF, 0, TAVAN, s * HALFZ, s * (HALFZ + .4), 'metal'); kutu('duvar', s * HALF, s * (HALF + .4), 0, TAVAN, -HALFZ, HALFZ, 'metal'); } kutu('', -HALF, HALF, TAVAN, TAVAN + .4, -HALFZ, HALFZ, 'metal');
// konteyner 6,06 × 2,44 × 2,59 m; yon: uzun kenar x ya da z
const KU = 3.03, KE = 1.22, KH = 2.59;
iki((k, s) => {
  const kont = (x, z, yon, y, renk) => { const a = yon === 'x' ? KU : KE, b = yon === 'x' ? KE : KU; k('konteyner', x - a, x + a, y, y + KH, z - b, z + b, 'metal', [yon, renk], 1); };
  const sandik = (x, z, w = 1.2, h = w, y = 0) => k('sandik', x - w / 2, x + w / 2, y, y + h, z - w / 2, z + w / 2, 'tahta', null, 1);
  const palet = (x, z, h = 1.15) => k('palet', x - .6, x + .6, 0, h, z - .5, z + .5, 'tahta', s, 1);
  const varil = (x, z) => k('varil', x - .3, x + .3, 0, .9, z - .3, z + .3, 'metal', s > 0 ? 0 : 1);
  const raf = (x0, x1, z) => k('raf', x0, x1, 0, 4.1, z - .55, z + .55, 'metal', s);
  // üs duvarı: üç kapılı (2,6 m), üssü sahadan ayırır
  for (const [a, b] of [[-20, -16.2], [-12.6, -1.6], [1.6, 12.6], [16.2, 20]]) k('blok', -22.6, -22.2, 0, 3.4, a, b, 'beton', s); for (const z of [-14.4, 0, 14.4]) { const y = z ? 1.8 : 1.6; k('blok', -22.6, -22.2, 2.6, 3.4, z - y, z + y, 'beton', s); }
  kont(-17.4, 0, 'z', 0, s > 0 ? 0 : 1);                                   // orta kapının önü: üsten üsse görüş yok
  kont(-10.9, -7.6, 'x', 0, s > 0 ? 2 : 3); kont(-10.9, -7.6, 'x', KH, s > 0 ? 4 : 0);
  kont(-9.4, 5.2, 'x', 0, s > 0 ? 3 : 2);                                  // üstüne çıkılabilen konteyner
  sandik(-13.1, 5.0, 1.3); sandik(-14.45, 5.1, 1.1, .75);
  raf(-20.6, -13.2, 11.6); raf(-10.6, -4.4, 11.6);
  sandik(-6.2, -5.4, 1.25); sandik(-6.1, -6.8, 1.35, 1.1); sandik(-3.9, 3.4, 1.2); palet(-5.4, -.2); palet(-14.2, -3.6); varil(-13.2, -2.9); varil(-13.2, -4.2);
  sandik(-18.4, -16.3, 1.5); sandik(-18.4, -16.3, 1.2, 1.2, 1.5); sandik(-18.3, -14.9, 1.25, 1); sandik(-18.5, 15.6, 1.4); sandik(-18.5, 15.6, 1.15, 1.15, 1.4); sandik(-18.6, 17, 1.2, 1); palet(-8.2, 16.2); palet(-8.2, 17.3, 1.35); varil(-20.9, 7.4); sandik(-15.2, 18.6, 1.4); palet(-2.6, 13.6);
  // yüksek yol (kuzeyde batıdan, güneyde doğudan çıkılır)
  k('yol', -9.6, 9.6, 2.82, 3, -19.9, -17.7, 'metal', null, 1); KAT.push(s > 0 ? [-15.6, -9.6, -19.9, -17.9, 'x', 0, 3] : [9.6, 15.6, 17.9, 19.9, 'x', 3, 0]); NESNE.push(['merdiven', ...(s > 0 ? [-15.6, -9.6, 0, 3, -19.9, -17.9] : [9.6, 15.6, 0, 3, 17.9, 19.9]), s]);
  k('korkuluk', -9.6, 6.4, 3, 3.95, -17.78, -17.7, 'metal', 'x'); k('korkuluk', 9.52, 9.6, 3, 3.95, -19.9, -17.7, 'metal', 'z'); for (const x of [-9.3, -3.1, 3.1, 9.3]) k('ayak', x - .09, x + .09, 0, 2.82, -17.98, -17.8, 'metal');
  for (const x of [-20.4, -6.8, 6.8]) k('kolon', x - .2, x + .2, 0, TAVAN, -11.7, -11.3, 'metal');
});
// ortadaki açık konteyner: içinden geçilir, üstüne çıkılır
for (const s of [-1, 1]) kutu('', -KU, KU, 0, KH, s * (KE - .07), s * KE, 'metal'); kutu('', -KU, KU, KH - .12, KH, -KE, KE, 'metal', null, 1); NESNE.push(['tunel', -KU, KU, 0, KH, -KE, KE, 1]);
// ---- masalar: iki üssün dış duvarında uzun masalar, ortadaki konteynerde AWM masası. MASA: [eşya, x, y, z, dönüş]; sıra sunucudaki 't<sıra>' kimliğidir
export const MASA = [], MY = .82; const masa = (x0, x1, z0, z1) => kutu('masa', x0, x1, 0, MY, z0, z1, 'tahta', null, 1);
const MASA_S = ['M416', 'AKM', 'M16', 'AUG', 'Groza', 'M249', 'Uzi', 'UMP', 'R870', 'Kar98', 'M24'], MASA_E = ['armor3', 'helmet3', 'm_M416', 'm_AKM', 'm_Uzi', 'm_UMP', 'm_R870', 'm_AWM', 'nade', 'sis', 'holo', 'x3', 'x4', 'x6', 'x8'];
for (const s of [-1, 1]) { const X = [s * 28.95, s * 29.8]; for (const t of [-1, 1]) { masa(...X, t * 1.6, t * 8.7); masa(...X, t * 10.2, t * 17.4); }
  MASA_S.forEach((g, i) => MASA.push(['w_' + g, s * 29.38, MY, s * (i < 5 ? -2.3 - i * 1.42 : 2.25 + (i - 5) * 1.17), 0])); MASA_E.forEach((e, i) => MASA.push([e, s * 29.38, MY, s * (i < 7 ? -10.8 - i * 1.03 : 10.7 + (i - 7) * .9), 0])); }
masa(-.8, .8, .5, 1.12); export const AWM = [0, MY, .82];
for (const [x, z] of [[-19.8, 0], [-20.6, -14], [-20.6, 14], [-20, 9], [-20, -9.5], [-14.6, 1.5], [-15.2, -10.4], [-11, -11], [-11, -2.4], [-10, 1.8], [-15, 8.6], [-9, 8.9], [-12, 14.6], [-16.6, 13.4], [-5.4, 15.4], [-6.4, 2.4], [-4.6, -3.2], [-3.4, -8.6], [-12, -14.6], [-6, -14.4], [-1, -5.4], [-1.4, -12.6], [-25, -12], [-25, 12]]) NOKTA.push([x, z], [-x, -z]);
export const kutular = () => KUTU;
export function bolgeAdi(x, z) { let e = 'AMBAR', m = 1.25; for (const [ad, a, b, r] of BOLGELER) { const d = Math.hypot(x - a, z - b) / r; if (d < m) { m = d; e = ad; } } return e; }

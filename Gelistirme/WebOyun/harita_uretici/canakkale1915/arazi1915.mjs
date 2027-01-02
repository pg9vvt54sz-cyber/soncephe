// SON CEPHE – Çanakkale 1915 arazisi: yedi bölge, Boğaz kıyısı, dere vadisi, kale burnu. Birim metre; x doğu, z güney, y = 0 deniz.
// 4 × 4 km: ilk yedi bölge ortadadır; kuzeydoğuda Çanakkale şehri, boğazın karşısında Kilitbahir, güneyde Seddülbahir, batıda Conkbayırı ve köyler.
// Eski haritanın (arazi52/plan52) yerine geçer. Çıktısı 2 m'lik yükseklik ızgarasıdır; siper ve krater üstüne ayrıca oyulur (siper52.js).
export const W = 4000, N = 2001, B = W / (N - 1), Y = W / 2, TOHUM = 1915;
export const kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, v) => { const t = kis((v - a) / (b - a), 0, 1); return t * t * (3 - 2 * t); }, kar1 = (a, b, k) => a + (b - a) * k;
export const kar = (x, z, s) => { let h = Math.imul(x | 0, 374761393) ^ Math.imul(z | 0, 668265263) ^ Math.imul(s | 0, 1274126177); h = Math.imul(h ^ h >>> 13, 1103515245); h ^= h >>> 16; h = Math.imul(h, 2246822519); return ((h ^ h >>> 15) >>> 0) / 4294967296; };
export const rasgele = s => { let a = s >>> 0 || 1; return () => { a = a + 0x6D2B79F5 | 0; let t = Math.imul(a ^ a >>> 15, 1 | a); t = t + Math.imul(t ^ t >>> 7, 61 | t) ^ t; return ((t ^ t >>> 14) >>> 0) / 4294967296; }; };
const gur = (x, z, s) => { const i = Math.floor(x), j = Math.floor(z), u = x - i, v = z - j, a = u * u * (3 - 2 * u), b = v * v * (3 - 2 * v); return (kar(i, j, s) * (1 - a) + kar(i + 1, j, s) * a) * (1 - b) + (kar(i, j + 1, s) * (1 - a) + kar(i + 1, j + 1, s) * a) * b; };
export const fbm = (x, z, s, n = 4) => { let t = 0, g = .5, f = 1; for (let i = 0; i < n; i++) { t += (gur(x * f, z * f, s + i) - .5) * g; g *= .5; f *= 2.03; } return t * 2; }; // ~ -1…1

// ---- bölgeler: [ad, x, z, r, tür, harita no]
export const YER = [['HARABE KÖY', 400, -235, 150, 'koy'], ['KRATER SIRTI', -560, 310, 190, 'siper'], ['ÇAMLIK SİPERLERİ', -500, -310, 190, 'siper'], ['ATEŞ İSKELESİ', 620, -30, 120, 'iskele'], ['TAŞ KÖPRÜ', -60, 40, 110, 'kopru'], ['BOĞAZ KALESİ', 640, 500, 120, 'kale'], ['HAVA MEYDANI', 90, -560, 210, 'meydan'],
  ['ÇANAKKALE ŞEHRİ', 1150, -1275, 190, 'koy'], ['ÇİMENLİK KALESİ', 1400, -1232, 90, 'kale'], ['KİLİTBAHİR', 1745, -330, 110, 'kale'], ['SEDDÜLBAHİR', 400, 1610, 140, 'kale'], ['CONKBAYIRI', -1440, -230, 220, 'siper'], ['ALÇITEPE KÖYÜ', -1280, 880, 130, 'koy'], ['ŞEHİTLİK', -480, 1240, 130, 'siper'], ['KİREÇTEPE', -1150, -1270, 170, 'siper'], ['KOMUTA KALESİ', 185, 90, 105, 'kale']];
export const MERKEZ = { x: 185, z: 90, y: 31, ic: 49.5, dis: 69.6 }; // haritanın ortasındaki büyük kale: iç sur ve taş örme dış duvarın yarım enleri
// ---- kıyı çizgisi (kuzeyden güneye); doğusu deniz
export const KIYI = [[2120, -150], [1930, -150], [1790, -170], [1690, -225], [1652, -330], [1662, -450], [1700, -600], [1694, -760], [1652, -900], [1596, -1020], [1530, -1110], [1470, -1164], [1400, -1180], [1330, -1182], [1250, -1182], [1150, -1182], [1060, -1182], [985, -1181], [930, -1160], [856, -1106], [790, -1052], [720, -1026], [655, -1010], [610, -880], [560, -760], [530, -650], [535, -540], [575, -430], [592, -320], [585, -215], [562, -130], [560, -66], [600, -58], [706, -58], [714, -30], [706, 12], [590, 12], [556, 30], [520, 78], [496, 140], [488, 205], [500, 262], [516, 305], [512, 335], [524, 362], [560, 384], [620, 394], [686, 414], [728, 452], [746, 508], [732, 566], [690, 612], [624, 640], [566, 664], [532, 716], [528, 800], [560, 900], [600, 1010], [642, 1120], [676, 1240], [640, 1360], [570, 1450], [528, 1540], [536, 1630], [512, 1704], [440, 1752], [330, 1748], [210, 1716], [90, 1752], [-60, 1822], [-250, 1862], [-430, 2120]];
// ---- dere: [x, z, taban y]
export const DERE = [[-470, -1900, 28.6], [-430, -1660, 27.9], [-330, -1440, 27.1], [-290, -1230, 26.4], [-262, -1100, 25.7], [-250, -1000, 25], [-262, -860, 22.5], [-236, -720, 20.2], [-214, -600, 18.4], [-206, -480, 16.6], [-172, -330, 14.4], [-122, -190, 12.3], [-82, -80, 10.3], [-62, 0, 9], [-60, 40, 8.5], [-58, 90, 7.9], [-36, 170, 6.6], [14, 250, 5], [96, 312, 3.4], [200, 344, 2.2], [310, 346, 1.3], [410, 336, .55], [480, 326, 0], [540, 322, -1.1]];
// bir noktanın çizgiye uzaklığı, dizi ayırmadan: sonuç HD (uzaklık), HY (y), HN (parça + oran)
export let HD = 0, HY = 0, HN = 0; const duzL = new Map(), duzle = L => { let a = duzL.get(L); if (!a) { a = new Float64Array(L.length * 3); L.forEach((p, i) => { a[i * 3] = p[0]; a[i * 3 + 1] = p[1]; a[i * 3 + 2] = p[2] ?? 0; }); duzL.set(L, a); } return a; };
export const hatU = (L, x, z) => { const a = duzle(L), n = L.length; let e = 1e18, q = 0, qt = 0; for (let i = 0, k = 0; i < n - 1; i++, k += 3) { const ax = a[k], az = a[k + 1], dx = a[k + 3] - ax, dz = a[k + 4] - az, px = x - ax, pz = z - az; let t = (px * dx + pz * dz) / (dx * dx + dz * dz); t = t < 0 ? 0 : t > 1 ? 1 : t; const u = px - dx * t, v = pz - dz * t, d = u * u + v * v; if (d < e) { e = d; q = i; qt = t; } } HD = Math.sqrt(e); HN = q + qt; HY = a[q * 3 + 2] + (a[q * 3 + 5] - a[q * 3 + 2]) * qt; return HD; };
const parcaUz = (x, z, a, b) => { const dx = b[0] - a[0], dz = b[1] - a[1], t = kis(((x - a[0]) * dx + (z - a[1]) * dz) / (dx * dx + dz * dz), 0, 1); return [Math.hypot(x - a[0] - dx * t, z - a[1] - dz * t), t]; };
export const hatD = (L, x, z) => { hatU(L, x, z); return [HD, HY, HN]; };
// Catmull-Rom ile sıklaştırma
export const yumusat = (L, ad = 8) => { const o = [], g = i => L[kis(i, 0, L.length - 1)]; for (let i = 0; i < L.length - 1; i++) { const [a, b, c, d] = [g(i - 1), g(i), g(i + 1), g(i + 2)], n = Math.max(1, Math.round(Math.hypot(c[0] - b[0], c[1] - b[1]) / ad)); for (let k = 0; k < n; k++) { const t = k / n, t2 = t * t, t3 = t2 * t; o.push(b.map((v, q) => .5 * (2 * v + (c[q] - a[q]) * t + (2 * a[q] - 5 * v + 4 * c[q] - d[q]) * t2 + (3 * v - a[q] - 3 * c[q] + d[q]) * t3))); } } o.push(L[L.length - 1].slice()); return o; };
export const DERE2 = yumusat(DERE, 10), DERE_G = 4.6; // dere yatağının yarı eni
// ---- yollar: toprak, 5–6 m. İki ucundaki bölge çiftleri istemdeki bağlantılardır
const KOPRU_B = [-92, 40], KOPRU_D = [-28, 40];
export const YOLLAR = [
  { ad: '3-7', g: 5, L: [[-430, -330], [-360, -400], [-290, -455], [-206, -482], [-165, -530], [-120, -556]] },
  { ad: '7-1', g: 5.5, L: [[120, -535], [190, -470], [238, -380], [270, -300], [304, -250]] },
  { ad: '3-5', g: 5, L: [[-452, -240], [-380, -150], [-290, -60], [-200, 10], [-130, 38], KOPRU_B] },
  { ad: '3-2', g: 5, L: [[-560, -190], [-610, -80], [-640, 40], [-630, 150], [-600, 232]] },
  { ad: '2-5', g: 5, L: [[-600, 232], [-500, 220], [-400, 180], [-290, 110], [-200, 60], [-130, 38]] },
  { ad: '2-degirmen', g: 4, L: [[-600, 232], [-570, 290], [-520, 330], [-478, 352]] },
  { ad: '5-7', g: 5, L: [KOPRU_D, [10, 30], [34, -60], [20, -200], [-10, -340], [-30, -440], [-96, -496], [-132, -552]] },
  { ad: '5-1', g: 5, L: [KOPRU_D, [10, 30], [80, -20], [160, -110], [230, -190], [304, -240]] },
  { ad: '5-6', g: 5, L: [[10, 30], [62, 96], [84, 180], [150, 205], [200, 235], [240, 246], [300, 300], [322, 346], [350, 400], [430, 460], [520, 500], [574, 504]] },
  { ad: '1-4', g: 6, L: [[330, -244], [410, -236], [480, -224], [520, -180], [536, -120], [548, -62], [590, -34]] },
  { ad: '4-6', g: 5, L: [[560, -10], [500, 50], [466, 130], [452, 220], [458, 300], [466, 345], [494, 404], [540, 452], [574, 490]] },
  { ad: '5-guney', g: 4, L: [KOPRU_D, [-25.5, 50], [-24, 64], [-20.5, 78], [-17, 92], [-15, 108], [-11, 126], [8, 148], [40, 160], [79, 162]] },
  { ad: 'kale-b', g: 5, L: [[62, 96], [88, 91], [116, 90], [140, 90]] }, { ad: 'kale-g', g: 5, L: [[185, 136], [185, 160], [189, 200], [200, 235]] }, // komuta kalesinin dört kapısına çıkan yollar
  { ad: 'kale-k', g: 5, L: [[185, 44], [185, 18], [194, -28], [207, -66], [208, -105], [196, -150]] }, { ad: 'kale-d', g: 5, L: [[231, 90], [258, 90], [322, 98], [350, 168], [322, 250], [300, 300]] }, // köprüden dönen araba yolu
  // ---- 4 km'lik haritanın yeni yolları
  { ad: '7-8', g: 5.5, L: [[190, -470], [262, -590], [330, -720], [420, -860], [520, -985], [640, -1096], [780, -1172], [880, -1214], [960, -1216], [1005, -1216]] },
  { ad: '8-9', g: 5.5, L: [[1295, -1216], [1330, -1226], [1356, -1232]] },
  { ad: '8-10', g: 5, L: [[1295, -1296], [1400, -1312], [1540, -1262], [1670, -1130], [1766, -970], [1806, -790], [1800, -610], [1764, -470], [1746, -400], [1745, -374]] },
  { ad: '3-11', g: 5, L: [[-560, -190], [-700, -210], [-820, -290], [-1000, -400], [-1180, -380], [-1300, -290]] },
  { ad: '11-12', g: 5, L: [[-1300, -290], [-1345, -60], [-1330, 190], [-1362, 440], [-1330, 690], [-1290, 820], [-1280, 880]] },
  { ad: '2-12', g: 5, L: [[-640, 40], [-800, 120], [-930, 300], [-1010, 520], [-1120, 740], [-1190, 880]] },
  { ad: '12-sokak', g: 6, L: [[-1374, 880], [-1280, 880], [-1186, 880]] },
  { ad: '12-13', g: 5, L: [[-1186, 880], [-1040, 1020], [-820, 1150], [-620, 1226], [-480, 1216], [-250, 1230]] },
  { ad: '13-10', g: 5, L: [[-250, 1230], [-10, 1300], [170, 1420], [280, 1530], [356, 1610]] },
  { ad: '13-orta', g: 4.5, L: [[-250, 1230], [-200, 1010], [-180, 800], [-60, 650], [80, 650], [250, 690], [416, 690]] },
  { ad: '6-10', g: 5, L: [[520, 500], [494, 530], [468, 584], [416, 690], [420, 810], [446, 960], [498, 1120], [478, 1300], [400, 1440], [330, 1530], [280, 1530]] },
  { ad: '3-14', g: 5, L: [[-360, -400], [-430, -560], [-560, -760], [-760, -960], [-960, -1120], [-1150, -1230]] },
  { ad: '14-11', g: 5, L: [[-1150, -1230], [-1230, -1010], [-1250, -770], [-1230, -540], [-1180, -380]] },
  { ad: '14-8', g: 5, L: [[-960, -1120], [-720, -1240], [-460, -1290], [-300, -1290], [-100, -1316], [200, -1356], [480, -1340], [760, -1306], [920, -1296], [1005, -1296]] },
  // ---- Çanakkale şehrinin taş sokakları (t: 1)
  ...[-1216, -1256, -1296, -1336].map((z, i) => ({ ad: 'sokak' + i, g: 7, t: 1, L: [[1005, z], [1100, z], [1200, z], [1295, z]] })), ...[1060, 1150, 1240].map((x, i) => ({ ad: 'cadde' + i, g: i === 1 ? 10 : 6, t: 1, L: [[x, -1216], [x, -1280], [x, -1336]] })),
];
for (const y of YOLLAR) y.L = yumusat(y.L, 6);

// ---- düzlenen alanlar: [x, z, yarım en, yarım boy, yükseklik, kenar geçişi]. Evlerin tabanı koy1915.mjs'ten eklenir
export const KALE = { x: 650, z: 505, ust: 18, alt: 8.5 };
export const DUZ = [
  [100, -560, 320, 46, 22, 110, 1], [100, -560, 290, 16, 22, 50], // pist
  [-40, -632, 110, 60, 22.6, 70, 1], [200, -632, 130, 56, 22.3, 70, 1], // hangar ve çadır yeri
  [584, 505, 20, 34, 17.4, 30], [KALE.x, KALE.z, 52, 62, KALE.ust, 26], // kara kapısı önü, sonra kale avlusu (avlu düz kalsın: sur merdiveni yere otursun)
  [734, 500, 22, 40, 9, 14], // kemerin önünde alçalan burun: avludan deniz görünür
  [626, 412, 52, 9, KALE.alt - 3.5, 7], // kalenin alt geçidinin önündeki sahil şeridi
  [640, -23, 68, 33, 2.6, 1.9], [577, -26, 14, 30, 2.7, 16], // rıhtım ve dolgusu
  [326, -244, 26, 24, 25.5, 12], // köy meydanı
  [185, 90, 78, 78, 31, 34], // komuta kalesinin düzlüğü
  [-500, -300, 170, 140, 36, 110, 1], [-640, 282, 120, 100, 34, 100, 1], [-470, 372, 12, 12, 53, 34, 1], // çamlık, krater düzlüğü, değirmen tepesi
  [-474, -300, 7, 8, 39.4, 9], // karargâh sığınağının toprak örtüsü
  [762, -20, 5, 5, 1.7, 9], // fener kayalığı
  [-118, 40, 18, 9, 21, 16], [-4, 40, 16, 9, 21, 16], // köprü başları
  [1150, -1216, 166, 34, 2.6, 1.9], [1150, -1200, 168, 18, 2.6, 12], // şehir rıhtımı
  [1400, -1232, 47, 42, 4.6, 24], [1745, -330, 47, 47, 9, 26], [400, 1610, 47, 47, 15, 26], // Çimenlik, Kilitbahir, Seddülbahir
  [-1280, 880, 96, 26, 20, 50, 1], [-480, 1260, 90, 44, 26, 50, 1], [-1150, -1270, 90, 60, 34, 70, 1],
];
export function arazi(evler = [], yolEk = []) {
  const H = new Float64Array(N * N), D = new Float32Array(N * N), DR = new Float32Array(N * N), DRY = new Float32Array(N * N), K = yumusat(KIYI, 14), F = [...DUZ, ...evler];
  // kıyıya işaretli uzaklık: + kara. Kıyı çizgisi z'ye göre tekdüze olmadığı için çokgen içi sınaması
  const PG = [...K, [-3000, 2200], [-3000, -3000], [3000, -3000], [3000, -150]]; const icte = (x, z) => { let c = false; for (let i = 0, j = PG.length - 1; i < PG.length; j = i++) { const [xi, zi] = PG[i], [xj, zj] = PG[j]; if (zi > z !== zj > z && x < (xj - xi) * (z - zi) / (zj - zi) + xi) c = !c; } return c; };
  // uzaklıklar 4 m'de hesaplanıp 2 m'ye ara değerlenir
  const n4 = (N - 1) / 2 + 1, a4 = 2 * B, k4 = new Float32Array(n4 * n4), d4 = new Float32Array(n4 * n4), y4 = new Float32Array(n4 * n4); for (let j = 0; j < n4; j++) for (let i = 0; i < n4; i++) { const x = i * a4 - Y, z = j * a4 - Y; const e = hatU(K, x, z); k4[j * n4 + i] = icte(x, z) ? e : -e; d4[j * n4 + i] = hatU(DERE2, x, z); y4[j * n4 + i] = HY; }
  const ar = (A, i, j) => { const u = i / 2, v = j / 2, a = Math.min(n4 - 2, u | 0), b = Math.min(n4 - 2, v | 0), p = u - a, q = v - b, k = b * n4 + a; return (A[k] * (1 - p) + A[k + 1] * p) * (1 - q) + (A[k + n4] * (1 - p) + A[k + n4 + 1] * p) * q; };
  const tepe = (x, z, X, Z, r, h, us = 2) => h * Math.exp(-Math.pow(Math.hypot(x - X, z - Z) / r, us));
  for (let j = 0, k = 0; j < N; j++) for (let i = 0; i < N; i++, k++) { const x = i * B - Y, z = j * B - Y; let s = ar(k4, i, j); D[k] = s; const gk = fbm(x / 60, z / 60, 11) * 5; let h;
    if (s < 0) { const d = -s; h = -(.045 * Math.min(d, 22) + .11 * Math.max(0, d - 22)); h = Math.max(-16, h) + fbm(x / 30, z / 30, 21) * .25; }
    else { const sk = s + gk * yum(8, 50, s); h = 2.2 * yum(0, 34, sk) + 5 * yum(20, 120, sk) + 9 * yum(70, 300, sk); // kumsal, kıyı düzü, içeri doğru yükselen zemin
      h += yum(60, 260, s) * (6 + fbm(x / 260, z / 260, 31) * 15 + fbm(x / 90, z / 90, 32) * 4.2); h += fbm(x / 26, z / 26, 33) * .7 * yum(12, 60, s);
      h += tepe(x, z, -470, 372, 150, 30) + tepe(x, z, -720, 470, 210, 22) + tepe(x, z, -700, -430, 240, 16) + tepe(x, z, 160, -70, 170, 15) /* köprünün doğusundaki harap evli yamaç */ + tepe(x, z, 300, -330, 130, 8) + tepe(x, z, -330, -820, 230, 24) + tepe(x, z, 300, 620, 190, 20) + tepe(x, z, -120, 560, 260, 26) + tepe(x, z, 330, -880, 180, 14)
        + yum(0, 90, s) /* kıyıda yalıyar olmasın, kumsala insin */ * (tepe(x, z, -1500, -250, 260, 44) + tepe(x, z, -1600, -760, 300, 34) + tepe(x, z, -1560, 420, 260, 26) + tepe(x, z, -900, -700, 240, 20) + tepe(x, z, -1000, 120, 220, 18) + tepe(x, z, -1500, -1500, 330, 40) + tepe(x, z, -760, -1560, 300, 34) + tepe(x, z, 120, -1620, 330, 38) + tepe(x, z, 420, -1180, 170, 14) + tepe(x, z, 760, -1560, 280, 40) + tepe(x, z, 1240, -1680, 300, 46) + tepe(x, z, 1720, -1560, 300, 44) + tepe(x, z, 1900, -700, 190, 44) + tepe(x, z, -780, 800, 250, 30) + tepe(x, z, 120, 1060, 240, 30) + tepe(x, z, -240, 1560, 230, 22) + tepe(x, z, -900, 1500, 300, 30) + tepe(x, z, -1560, 1300, 300, 34));
      const kn = Math.max(Math.abs(x), Math.abs(z)); h += 40 * yum(1830, 2010, kn + fbm(x / 120, z / 120, 41) * 60) * yum(0, 160, s); } // haritanın kara kenarı yükselen sırtlardır
    if (x > 900 && x < 1400 && z < -1150 && z > -1480) { const a = yum(900, 980, x) * yum(1400, 1320, x) * yum(-1480, -1370, z); h += (2.6 + 11 * yum(0, 1, (-1222 - z) / 210) - h) * a * (s > 0 ? 1 : 0); } // şehir: rıhtımdan yukarı hafif yokuş
    H[k] = h; DR[k] = ar(d4, i, j); DRY[k] = ar(y4, i, j); }
  // kale burnu: dik kayalık
  for (let j = 0, k = 0; j < N; j++) for (let i = 0; i < N; i++, k++) { const x = i * B - Y, z = j * B - Y, s = D[k]; if (s <= 0 || x < 540 || z < 380 || z > 680) continue; const u = yum(2, 20, s + fbm(x / 9, z / 9, 51) * 5) , t = 17.5 + fbm(x / 40, z / 40, 52) * 1.6, kuz = yum(440, 420, z) /* kuzeyde kumsal kalır */, hk = 1.5 + (t - 1.5) * u, a = yum(540, 580, x) * (1 - kuz) * yum(690, 640, z); H[k] = H[k] * (1 - a) + Math.max(H[k], hk) * a; }
  // dere vadisi: yatak düz, yamaçlar yukarı açılır
  for (let k = 0; k < N * N; k++) { if (D[k] < -40) continue; const d = DR[k], yt = DRY[k]; if (d > 150) continue; const i = k % N, j = k / N | 0, x = i * B - Y, z = j * B - Y, g = DERE_G + fbm(x / 14, z / 14, 61) * 1.8, e = Math.max(0, d - g), kay = fbm(x / 8, z / 8, 62) * yum(0, 8, e) * 1.1, hv = yt + .50 * e + .0016 * e * e + kay + (d < g ? fbm(x / 5, z / 5, 63) * .16 - .15 : 0); const h = H[k]; if (hv < h) { const m = h - hv, y = 3; H[k] = m < y ? h - m * m / (2 * y) - 0 * m : hv + y / 2 * 0 + 0; if (m < y) H[k] = h - m * m / (2 * y); else H[k] = hv + y / 2; if (H[k] > h) H[k] = h; if (d < g + 1.5) H[k] = Math.min(H[k], hv); } else if (d < g) H[k] = hv; }
  // düzlükler
  const duz = (f, zor) => { const [x0, z0, hx, hz, y, p] = f; for (let j = Math.max(0, Math.floor((z0 - hz * 1.25 - p + Y) / B)); j <= Math.min(N - 1, (z0 + hz * 1.25 + p + Y) / B); j++) for (let i = Math.max(0, Math.floor((x0 - hx * 1.25 - p + Y) / B)); i <= Math.min(N - 1, (x0 + hx * 1.25 + p + Y) / B); i++) { const a = Math.max(0, Math.abs(i * B - Y - x0) - hx), b = Math.max(0, Math.abs(j * B - Y - z0) - hz), X0 = i * B - Y, Z0 = j * B - Y, u = f[6] ? Math.max(0, (Math.hypot((X0 - x0) / (hx + p * .5), (Z0 - z0) / (hz + p * .5)) + fbm(X0 / 50, Z0 / 50, 71) * .22 - .62) / .55) : Math.hypot(a, b) / p; if (u >= 1) continue; const k = j * N + i; if (!zor && D[k] < 0 && u > 0 && x0 !== 762) continue; const w = 1 - u * u * (3 - 2 * u), hf = y; H[k] = H[k] * (1 - w) + hf * w; } };
  DUZ.forEach(f => duz(f)); // pist kenarı denize doğru iner
  // rıhtımın önü: taş duvarın dibinde su derindir (sandal ve iskele altı)
  for (let j = 0, k = 0; j < N; j++) for (let i = 0; i < N; i++, k++) { const x = i * B - Y, z = j * B - Y; if (x < 584 || x > 800 || z < -110 || z > 60) continue; const dx = Math.max(0, x - 708), dz = Math.max(0, z - 10, -56 - z), d = Math.hypot(dx, dz); if (d < 1 || Math.hypot(x - 762, z + 20) < 11) continue; const q = -2.6 * yum(1, 4, d) * yum(584, 600, x) - .02 * d; if (H[k] > q) H[k] = H[k] + (q - H[k]) * (1 - yum(14, 46, d)); }
  for (let j = Math.floor((-1186 + Y) / B); j <= (-1120 + Y) / B; j++) for (let i = Math.floor((960 + Y) / B); i <= (1340 + Y) / B; i++) { const k = j * N + i, x = i * B - Y, z = j * B - Y, d = z + 1182, ic = yum(960, 990, x) * yum(1340, 1312, x); if (d < 1) continue; const q = -2.6 * yum(1, 4, d) - .02 * d; if (H[k] > q) H[k] += (q - H[k]) * (1 - yum(20, 60, d)) * ic; } // şehir rıhtımının önü
  // çekek yerleri: denize düşen yüzerek buradan rıhtıma çıkar (rıhtım duvarı tırmanılamayacak kadar yüksek). [x, z, denize doğru yön]
  for (const [X, Z, nx, nz] of [[1050, -1181, 0, 1], [1196, -1181, 0, 1], [1262, -1181, 0, 1], [709, -44, 1, 0]]) for (let j = Math.floor((Z - 16 + Y) / B); j <= (Z + 16 + Y) / B; j++) for (let i = Math.floor((X - 16 + Y) / B); i <= (X + 16 + Y) / B; i++) { const dx = i * B - Y - X, dz = j * B - Y - Z, a = dx * nx + dz * nz, e = Math.max(0, Math.abs(dx * nz - dz * nx) - 3); if (a < -1 || a > 15 || e > 4) continue; const q = 2.5 - .34 * Math.max(0, a) - .9 * e, k = j * N + i; if (H[k] < q) H[k] = q; }
  // yollar: boyuna yumuşatılmış kot, enine yol + 3 m düz, 9 m geçiş
  const al0 = (x, z) => { const u = kis((x + Y) / B, 0, N - 1.001), v = kis((z + Y) / B, 0, N - 1.001), i = u | 0, j = v | 0, a = u - i, b = v - j, k = j * N + i; return (H[k] * (1 - a) + H[k + 1] * a) * (1 - b) + (H[k + N] * (1 - a) + H[k + N + 1] * a) * b; };
  for (const y of [...YOLLAR, ...yolEk]) { let yk = y.L.map(p => al0(p[0], p[1])); const sab = y.L.map(p => p[2]); const duz15 = y.L.map(p => Math.max(Math.abs(p[0] - MERKEZ.x), Math.abs(p[1] - MERKEZ.z)) < MERKEZ.dis + 9); /* kalenin düzlüğünde yol avluyla aynı kottadır: kapıların altı oyulmaz */ for (let t = 0; t < 60; t++) { const e = yk.slice(); for (let i = 1; i < yk.length - 1; i++) yk[i] = duz15[i] ? MERKEZ.y : (e[i - 1] + 2 * e[i] + e[i + 1]) / 4; } y.y = yk; const R = y.g / 2 + 1.2, P = 9; const gor = new Map(); y.L.forEach((p, n) => { if (!n) return; const a = y.L[n - 1]; for (let j = Math.floor((Math.min(a[1], p[1]) - R - P + Y) / B); j <= (Math.max(a[1], p[1]) + R + P + Y) / B; j++) for (let i = Math.floor((Math.min(a[0], p[0]) - R - P + Y) / B); i <= (Math.max(a[0], p[0]) + R + P + Y) / B; i++) { if (i < 0 || j < 0 || i >= N || j >= N) continue; const [d, t] = parcaUz(i * B - Y, j * B - Y, a, p); if (d > R + P) continue; const k = j * N + i, o = gor.get(k); if (!o || d < o[0]) gor.set(k, [d, yk[n - 1] + (yk[n] - yk[n - 1]) * t]); } }); for (const [k, [d, h]] of gor) { const w = 1 - yum(R, R + P, d); H[k] = H[k] * (1 - w) + h * w; } }
  evler.forEach(f => duz(f, 1));
  // dere yatağı yol dolgusundan sonra yeniden açılır (taş köprünün altı; geçitler sığdır)
  for (let k = 0; k < N * N; k++) { const d = DR[k]; if (d < DERE_G + 9 && D[k] > -40) { const i = k % N, j = k / N | 0, x = i * B - Y, z = j * B - Y, e = Math.max(0, d - DERE_G), kop = Math.abs(z - 40) < 26 ? 1 : 0, hv = DRY[k] + (kop ? .62 : .34) * e + fbm(x / 8, z / 8, 62) * .35 * yum(0, 5, e) + (d < DERE_G ? fbm(x / 5, z / 5, 63) * .16 - .15 : 0); if (H[k] > hv) H[k] = hv + (H[k] - hv) * yum(DERE_G + 2, DERE_G + 9, d); } }
  const al = (x, z) => { const u = kis((x + Y) / B, 0, N - 1.001), v = kis((z + Y) / B, 0, N - 1.001), i = u | 0, j = v | 0, a = u - i, b = v - j, k = j * N + i; return a + b <= 1 ? H[k] + (H[k + 1] - H[k]) * a + (H[k + N] - H[k]) * b : H[k + N + 1] + (H[k + N] - H[k + N + 1]) * (1 - a) + (H[k + 1] - H[k + N + 1]) * (1 - b); };
  const gz = (A, x, z) => A[kis(Math.round((z + Y) / B), 0, N - 1) * N + kis(Math.round((x + Y) / B), 0, N - 1)];
  const YD = new Float32Array(N * N).fill(60); for (const y of YOLLAR) y.L.forEach((p, n) => { if (!n) return; const a = y.L[n - 1], R = 40; for (let j = Math.max(0, Math.floor((Math.min(a[1], p[1]) - R + Y) / B)); j <= Math.min(N - 1, (Math.max(a[1], p[1]) + R + Y) / B); j++) for (let i = Math.max(0, Math.floor((Math.min(a[0], p[0]) - R + Y) / B)); i <= Math.min(N - 1, (Math.max(a[0], p[0]) + R + Y) / B); i++) { const d = parcaUz(i * B - Y, j * B - Y, a, p)[0] - y.g / 2, k = j * N + i; if (d < YD[k]) YD[k] = d; } });
  const yolD = (x, z) => { const u = kis((x + Y) / B, 0, N - 1.001), v = kis((z + Y) / B, 0, N - 1.001), i = u | 0, j = v | 0, a = u - i, b = v - j, k = j * N + i; return (YD[k] * (1 - a) + YD[k + 1] * a) * (1 - b) + (YD[k + N] * (1 - a) + YD[k + N + 1] * a) * b; };
  return { H, D, DR, al, kiyiD: (x, z) => gz(D, x, z), dereD: (x, z) => gz(DR, x, z), dereY: (x, z) => gz(DRY, x, z), egim: (x, z, r = 3) => Math.hypot(al(x + r, z) - al(x - r, z), al(x, z + r) - al(x, z - r)) / (2 * r), yolD }; }

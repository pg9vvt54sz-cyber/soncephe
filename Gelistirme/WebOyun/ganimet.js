// SON CEPHE – yağma dağılımı ve sandık içeriği. Oyun ile maç sunucusu aynı dosyayı kullanır: tohum aynıysa liste de aynıdır.
export const EK_YUVA = { susturucu: 'namlu', telafi: 'namlu', alev: 'namlu', dikey: 'kabza', acili: 'kabza', genis: 'sarjor', hizli: 'sarjor', dipcik: 'dipcik' };
export const LOOT_RND = ['med', 'bandaj', 'bandaj', 'enerji', 'm_M416', 'm_M416', 'm_AKM', 'm_AKM', 'm_KSR29', 'm_VZ61', 'm_R870', 'm_M1911', 'nade', 'sis', 'armor', 'helmet2', 'helmet3', 'x2', 'x3', 'x4', 'x6', 'x8', ...Object.keys(EK_YUVA)];
// yerdeki mermi kutusunda kaç mermi var
const MERMI_N = { M416: 60, AKM: 60, KSR29: 15, VZ61: 40, R870: 14, M1911: 30 };
export const mermiSay = k => k.startsWith('m_') ? MERMI_N[k.slice(2)] || 1 : 1;
const SILAHLAR = ['M16', 'M16', 'VZ61', 'VZ61', 'R870', 'R870', 'M60', 'KSR29', 'KSR29', 'AKM', 'M416'];
export const tohumla = t => { let a = t >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let q = Math.imul(a ^ a >>> 15, 1 | a); q = q + Math.imul(q ^ q >>> 7, 61 | q) ^ q; return ((q ^ q >>> 14) >>> 0) / 4294967296; }; };
// Maç yağması. Rastgele sayılar engel denetiminden önce çekilir: iki taraftaki ufak yuvarlama farkı sırayı kaydırmaz.
export function macGanimet(tohum, { nokta, dolu, X, Z }) { const R = tohumla(tohum), L = [], ek = (no, kind, x, z, y = 0) => L.push({ kind, x, z, y, n: mermiSay(kind), id: 'g' + no }), kose = (a, b) => a + R() * (b - a);
  nokta.forEach((p, i) => { const a = R(), k = LOOT_RND[R() * LOOT_RND.length | 0]; if (a < 0.3) ek('n' + i, k, p[0], p[2], p[1]); });
  for (let i = 0; i < 340; i++) { const x = kose(-X + 10, X - 10), z = kose(-Z + 10, Z - 10), k = LOOT_RND[R() * LOOT_RND.length | 0]; if (!dolu(x, z, 0.8)) ek('y' + i, k, x, z); }
  for (let i = 0; i < 170; i++) { const ev = R() < 0.7, q = nokta[R() * nokta.length | 0], x = ev ? q[0] + kose(-0.5, 0.5) : kose(-X + 10, X - 10), z = ev ? q[2] + kose(-0.5, 0.5) : kose(-Z + 10, Z - 10), k = 'w_' + SILAHLAR[R() * SILAHLAR.length | 0]; if (ev || !dolu(x, z, 0.8)) ek('s' + i, k, x, z, ev ? q[1] : 0); }
  // her silahın yanında mermisi; ayrıca evlerde ek silahlar (uçaktan silahsız inilir). Sona eklenir: eski kayıtların numaraları değişmez.
  const mer = w => 'm_' + (MERMI_TUR[w] || w), once = L.filter(l => l.kind[0] === 'w'); once.forEach((l, i) => ek('a' + i, mer(l.kind.slice(2)), l.x + 0.55, l.z + 0.2, l.y));
  for (let i = 0; i < 230; i++) { const q = nokta[R() * nokta.length | 0], x = q[0] + kose(-0.6, 0.6), z = q[2] + kose(-0.6, 0.6), w = SILAHLAR2[R() * SILAHLAR2.length | 0]; ek('b' + i, 'w_' + w, x, z, q[1]); ek('c' + i, mer(w), x + 0.5, z - 0.25, q[1]); }
  return L; }
const MERMI_TUR = { M16: 'M416', M60: 'AKM' }, SILAHLAR2 = ['AKM', 'AKM', 'M416', 'M416', 'M16', 'VZ61', 'VZ61', 'R870', 'M1911', 'M1911', 'KSR29', 'M60'];
const MERMI = { R870: [8, 22], KSR29: [10, 24], M60: [50, 110], M1911: [14, 35] };
// düşman sandığının içi
export function botIcerik(silah, R) { const ar = (a, b) => a + Math.floor(R() * (b - a + 1)), [a, b] = MERMI[silah] || [30, 90], mr = ar(a, b), bn = ar(1, 5), L = silah ? [['w_' + silah, 1], ['m_' + silah, mr], ['bandaj', bn]] : [['bandaj', bn]]; // silahsız elenenin sandığında silah olmaz
  if (R() < 0.55) L.push(['med', 1]); if (R() < 0.4) L.push(['enerji', ar(1, 2)]); if (R() < 0.35) L.push(['nade', 1]); if (R() < 0.25) L.push(['sis', 1]);
  if (R() < 0.4) { const k = Object.keys(EK_YUVA); L.push([k[Math.floor(R() * k.length)], 1]); } if (R() < 0.22) L.push([['x2', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]);
  if (R() < 0.3) L.push(['armor', 1]); if (R() < 0.25) L.push([R() < 0.7 ? 'helmet2' : 'helmet3', 1]); return L; }

// SON CEPHE – yağma dağılımı ve sandık içeriği. Oyun ile maç sunucusu aynı dosyayı kullanır: tohum aynıysa liste de aynıdır.
export const EK_YUVA = { susturucu: 'namlu', telafi: 'namlu', alev: 'namlu', dikey: 'kabza', acili: 'kabza', genis: 'sarjor', hizli: 'sarjor', dipcik: 'dipcik' };
export const LOOT_RND = ['med', 'bandaj', 'bandaj', 'enerji', 'm_M416', 'm_M416', 'm_AKM', 'm_AKM', 'm_Uzi', 'm_UMP', 'm_R870', 'nade', 'sis', 'armor', 'helmet2', 'helmet3', 'x3', 'x4', 'x6', 'x8', ...Object.keys(EK_YUVA)];
// yerdeki mermi kutusunda kaç mermi var
const MERMI_N = { M416: 60, AKM: 60, AWM: 15, Uzi: 60, UMP: 50, R870: 14, M1911: 30 };
export const mermiSay = k => k.startsWith('m_') ? MERMI_N[k.slice(2)] || 1 : 1;
const SILAHLAR = ['M416', 'M416', 'M416', 'M416', 'AKM', 'AKM', 'AKM', 'AKM', 'M16', 'M16', 'M16', 'Uzi', 'Uzi', 'Uzi', 'UMP', 'UMP', 'UMP', 'R870', 'R870', 'Kar98', 'Kar98', 'M24', 'M249', 'AUG', 'Groza', 'M1911', 'M1911']; // Groza, AUG, M24 ve M249 seyrek; AWM yalnız yardım sandığında
// Çanakkale (istek 85): bütün silahlar yerde, tünelde ve botlarda bulunur; yalnız AWM yardım sandığından çıkar. cnk: { tun: [[x, y, z, ux, uz, tür]] } tünel ve sığınak öbekleri
export const CNK_SILAH = ['M416', 'M416', 'M416', 'M416', 'AKM', 'AKM', 'AKM', 'AKM', 'M16', 'M16', 'M16', 'Groza', 'Groza', 'AUG', 'AUG', 'Uzi', 'Uzi', 'UMP', 'UMP', 'M249', 'M249', 'R870', 'R870', 'Kar98', 'Kar98', 'M24', 'M24', 'M1911'];
// Çanakkale'de yalnız lazer nişangâh ve 6x çıkar (sürüm 55): öbür türler aynı yerde bunlara döner, sıra ve kimlikler değişmez. 8x yalnız yardım sandığındaki AWM'nin üstünde gelir
export const cnkDurbun = k => k === 'yan' || k === 'x3' ? 'genis' : k === 'x4' || k === 'x8' ? 'x6' : k; // Çanakkale: her silahta takılı lazer nişangâh ve 6x; ötekilerin yerine geniş şarjör
export const tohumla = t => { let a = t >>> 0; return () => { a = a + 0x6D2B79F5 | 0; let q = Math.imul(a ^ a >>> 15, 1 | a); q = q + Math.imul(q ^ q >>> 7, 61 | q) ^ q; return ((q ^ q >>> 14) >>> 0) / 4294967296; }; };
// Maç yağması: uçaktan herkes silahsız atlar, bu yüzden evlerin hemen her odasında bir öbek eşya vardır (silah + yanında mermisi, can, yelek, kask, çanta, bomba, eklenti).
// nokta: oda ortaları · dolu(x, z, r, y): o yükseklikte engel var mı · dis: açık alandaki eşya sayısı.
// Nokta başına çekilen rastgele sayı adedi ve kimlikler sabittir: iki taraftaki ufak yuvarlama farkı ne sırayı ne de listeyi değiştirir, en çok eşyanın yeri 60 cm oynar.
export function macGanimet(tohum, { nokta, dolu, X, Z, dis, cnk }) { const SL = cnk ? CNK_SILAH : SILAHLAR, R = tohumla(tohum), L = [], ek = (id, kind, x, z, y = 0) => L.push({ kind, x, z, y, n: mermiSay(kind), id: 'g' + id }), al = (l, r) => l[r * l.length | 0], yog = Math.min(0.92, Math.max(0.6, 2900 / (nokta.length || 1)));
  nokta.forEach((p, i) => { const r = []; for (let k = 0; k < 16; k++) r.push(R()); if (r[0] > yog) return; const [x, y, z] = p, bas = r[1] * 6.283; let no = 0, yon = 0;
    const koy = kind => { let px = x, pz = z; if (no) for (; yon < 8;) { const a = bas + yon++ * 0.785 * 3, qx = x + Math.cos(a) * 0.62, qz = z + Math.sin(a) * 0.62; if (!dolu(qx, qz, 0.2, y)) { px = qx; pz = qz; break; } } ek(i + '_' + no++, kind, px, pz, y); };
    if (r[2] < 0.5) { const w = al(SL, r[3]); koy('w_' + w); koy(mer(w)); if (r[4] < 0.45) koy(mer(w)); }
    const n = 1 + (r[5] < 0.6) + (r[6] < 0.22); for (let k = 0; k < n; k++) { const t = r[7 + k * 2], q = r[8 + k * 2]; koy(t < 0.32 ? al(CAN, q) : t < 0.47 ? mer(al(SL, q)) : t < 0.68 ? al(ZIRH, q) : t < 0.77 ? al(CANTA, q) : t < 0.87 ? al(BOMBA, q) : al(EKLER, q)); } });
  dis ??= Math.round(X * Z * 4 / 9000); for (let i = 0; i < dis; i++) { const x = -X + 10 + R() * (2 * X - 20), z = -Z + 10 + R() * (2 * Z - 20), a = R(), b = R(); if (dolu(x, z, 0.8)) continue; if (a < 0.3) { const w = al(SL, b); ek('y' + i, 'w_' + w, x, z); ek('z' + i, mer(w), x + 0.6, z + 0.2); } else ek('y' + i, al(LOOT_RND, b), x, z); }
  // nişangâhlar: ayrı tohum ve ayrı kimlik ('gn'); yukarıdaki sıra değişmez, bu türleri tanımayan eski uygulama yalnız bunları görmez
  const N = tohumla((tohum ^ 0x5D1E) >>> 0); nokta.forEach(([x, y, z], i) => { const a = N(), b = N(), c = N() * 6.283; if (a > 0.2) return; let px = x, pz = z; for (let k = 0; k < 6; k++) { const q = c + k * 1.047, qx = x + Math.cos(q) * 1.05, qz = z + Math.sin(q) * 1.05; if (!dolu(qx, qz, 0.2, y)) { px = qx; pz = qz; break; } } ek('n' + i, b < .20 ? 'genis' : b < .38 ? 'dikey' : b < .56 ? 'yan' : b < .86 ? 'x3' : 'x4', px, pz, y); });
  // tünel ve sığınak öbekleri: duvar dibinde, tünel boyunca dizili (geçişi kapatmaz). Tür 0 can, 1 silah + mermi, 2 bomba, sis + mermi
  if (cnk?.tun) { const T = tohumla((tohum ^ 0x7C15) >>> 0); cnk.tun.forEach(([x, y, z, ux, uz, t], i) => { const a = T(), b = T(), c = T(), w = al(CNK_SILAH, a), O = t === 0 ? ['med', 'bandaj', b < .7 ? 'enerji' : 'bandaj', mer(w)] : t === 1 ? ['w_' + w, mer(w), c < .6 ? mer(w) : 'bandaj'] : [b < .75 ? 'nade' : 'sis', c < .2 ? 'm_AWM' : c < .6 ? 'm_M416' : 'm_AKM', 'sis', b < .5 ? 'bandaj' : 'enerji']; O.forEach((k, j) => { const s = (j - (O.length - 1) / 2) * .52; ek('t' + i + '_' + j, k, x + ux * s, z + uz * s, y); }); }); }
  for (const l of L.filter(l => l.kind === 'w_Kar98' || l.kind === 'w_M24')) L.push({ kind: 'x8', x: l.x + .5, z: l.z - .35, y: l.y, n: 1, id: 'gk' + l.id.slice(1) }); // 8x yalnız keskin nişancıya takılır: tüfeğin yanında durur
  if (cnk) for (const l of L) l.kind = cnkDurbun(l.kind);
  return L; }
// düşmanın silahındaki dürbün: numarasından belli olur (herkes aynı dürbünü görür), elenince sandığından çıkar
export const DURBUNSUZ = ['Uzi', 'R870', 'M1911']; // yalnız küçük nişangâh takılır (durbuncanta.js ile aynı)
export const botDurbun = (no, silah, cnk) => { const r = tohumla(no * 7919 + 13)(), k = r < .78 || DURBUNSUZ.includes(silah) ? null : r < .93 ? 'x3' : 'x4'; return cnk ? k === 'x4' || r > .87 && k ? 'x6' : null : k; };
const MERMI_TUR = { M16: 'M416', AUG: 'M416', M249: 'M416', Groza: 'AKM', Kar98: 'AKM', M24: 'AKM', M1911: 'UMP' }, mer = w => 'm_' + (MERMI_TUR[w] || w), CAN = ['bandaj', 'bandaj', 'bandaj', 'med', 'med', 'enerji', 'enerji'], ZIRH = ['armor', 'armor', 'helmet2', 'helmet2', 'helmet3'], CANTA = ['canta2', 'canta2', 'canta3'], BOMBA = ['nade', 'nade', 'sis'], EKLER = [...Object.keys(EK_YUVA), 'x3', 'x3', 'x4', 'x4', 'x6', 'x8'];
const MERMI = { R870: [8, 22], Kar98: [10, 30], M24: [10, 30], AWM: [5, 15], M249: [50, 110], M1911: [14, 35] };
// uçaktan düşen yardım sandığı: ara ve son = maç saniyesi, gel = uçağın sandığı bırakmasına, in = paraşütle inişe kadar geçen saniye
export const DROP = { ara: 300, son: 1360, hiz: 82, y: 130, gel: 12, in: 13 };
// içinde her zaman: yalnız buradan çıkan üç silahtan biri + mermisi + dürbünü, 3. seviye kask ve yelek, ilk yardım
// ozel: Çanakkale sandığı. Omuz füzesi + 10 füze ve AWM yalnız buradan çıkar; kask ve yelek yalnız 3. seviye, iki renk kamuflaj
export function dropIcerik(R, ozel) { if (ozel) return [['w_Fuzeatar', 1], ['fuze', 10], ['w_AWM', 1], ['m_AWM', 15], ['helmet3', 1], ['armor3', 1], ['kamo_t', 1], ['kamo_y', 1], ['med', 2], ['enerji', 3]]; const w = ['Groza', 'AUG', 'AWM'][Math.min(2, R() * 3 | 0)], k = w === 'AWM'; return [['w_' + w, 1], [mer(w), k ? 25 : 120], [k ? 'x8' : R() < .5 ? 'x4' : 'x6', 1], ['helmet3', 1], ['armor3', 1], ['med', 2], ['enerji', 3]]; }
// düşman sandığının içi
export function botIcerik(silah, R, cnk) { const ar = (a, b) => a + Math.floor(R() * (b - a + 1)), [a, b] = MERMI[silah] || [30, 90], mr = ar(a, b), bn = ar(1, 3), L = silah ? [['w_' + silah, 1], ['m_' + silah, mr], ['bandaj', bn]] : [['bandaj', bn]]; // silahsız elenenin sandığında silah olmaz
  if (R() < 0.55) L.push(['med', 1]); if (R() < 0.4) L.push(['enerji', ar(1, 2)]); if (R() < 0.35) L.push(['nade', 1]); if (R() < 0.25) L.push(['sis', 1]);
  if (R() < 0.4) { const k = Object.keys(EK_YUVA); L.push([k[Math.floor(R() * k.length)], 1]); } if (R() < 0.22) L.push([['x3', 'x3', 'x4', 'x6'][Math.floor(R() * 4)], 1]);
  if (R() < 0.3) L.push(['armor', 1]); if (R() < 0.25) L.push([R() < 0.7 ? 'helmet2' : 'helmet3', 1]); if (cnk) for (const q of L) q[0] = cnkDurbun(q[0]); return L; }

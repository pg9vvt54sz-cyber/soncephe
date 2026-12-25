// SON CEPHE – karargâhın araçları (sürüm 55, Çanakkale): askeri kamyon, oyuncunun uçurduğu savaş uçağı, çatıdaki helikopter ve iki Siper Tankı.
// Yerleri canakkale.json kale.arac verir. Yalnız karargâhı tutan taraf biner (kale56.js binebilir); yok edilen araç 4 dakika sonra yerine gelir.
// Uçuş denetimi, makineli ve düşme hava51.js'tedir; burada yerleştirme, yeniden gelme ve uçağın bombası var.
'use strict';
const say = Number.isFinite, sin = (v, a, b) => v < a ? a : v > b ? b : v, y2 = v => Math.round(v * 100) / 100, HVR = () => require('./hava51.js');
// koltuklar istemcideki arac56.js ile aynı sıra: [x sol, y (kök; kalça 0,95 m yukarıda), z]
const KAMYON = { k: [[.46, .65, 1.10], [-.46, .65, 1.10], [.78, .97, -.35], [-.78, .97, -.35], [.78, .97, -1.45], [-.78, .97, -1.45], [.78, .97, -2.55], [-.78, .97, -2.55]], can: 4200, hv: 26, r: 3.6 };
// hzAz: bunun altındaki hızla yükselemez (perdövites denetimi), bom: bomba sayısı, bomD: birinin yeniden dolma süresi (sn)
const UCAK = { k: [[0, .95, 3.35]], can: 1500, hv: 116, hava: 2, jet: 1, tir: 46, tavan: 300, r: 6, mg: 600, hzAz: 10, bom: 4, bomD: 12 };
const TUR = { AskeriKamyon: KAMYON, SavasUcagi: UCAK }, HAVA = { SavasUcagi: UCAK };
// g: yerçekimi (istemciyle aynı), ara: iki bomba arası (ms), r/hasar: patlama, arac: araca hasar, enAz: en az bırakma yüksekliği (m), omur: sn
const BOM = { g: 9.81, ara: 700, r: 13, hasar: 230, arac: 1500, enAz: 9, omur: 14 }, SN = +process.env.KALE_ARAC_SN || 240;

// ---- yerleştirme: önce yerdekiler, sonra hava araçları (istemci sırayı buna göre kurar)
function koy(M, T) { const V = M.kale?.V, L = V?.arac; if (!L?.length) return; const HV = HVR(); for (const hv of [false, true]) for (const q of L) { const t = T[q.ad]; if (!t || !!t.hava !== hv) continue; const y = M.H.zemin(q.x, q.z, (q.y ?? V.y ?? 0) + .6), a = { i: M.arac.length, ad: q.ad, x: q.x, y, z: q.z, yaw: q.yaw || 0, hiz: 0, sur: null, no: 0, kol: t.k.map(() => null), t, kale: 1, ev: [q.x, y, q.z, q.yaw || 0] }; sifir(a, HV); M.arac.push(a); } }
function sifir(a, HV) { const t = a.t; [a.x, a.y, a.z, a.yaw] = a.ev; Object.assign(a, { can: t.can, canD: 0, gor: '', hiz: 0, vy: 0, pit: 0, yat: 0, ky: 0, kp: 0, rot: 0, hzO: 0, dvr: 0, top: t.top ? HV.TOP.hak : 0, topT: 0, mg: t.mg || 0, mgD: 0, bom: t.bom || 0, bomT: 0, bomD: 0, patladi: 0, vuran: null, oluT: null, nis: null, tur: 0, suT: 0, yHak: undefined, dHak: undefined, bosT: null }); a.kno = (a.kno || 0) + 1; a.no++; }
// yok edilen araç yerinde yeniden belirir; o an yerinde başka araç duruyorsa beklenir
function yenile(M, a) { const [x, , z] = a.ev; if (M.arac.some(q => q !== a && Math.hypot(q.x - x, q.z - z) < 5 && Math.abs(q.y - a.ev[1]) < 3)) { a.oluT += 5; return; } sifir(a, HVR()); M.herkes({ k: 'aYeni', i: a.i, x: y2(a.x), y: y2(a.y), z: y2(a.z), r: y2(a.yaw) }); }
const eve = a => Math.hypot(a.x - a.ev[0], a.z - a.ev[2]);

// ---- uçağın bombası: { k: 'hb' }. Yer ve hız sunucudaki uçaktan alınır; bakış ya da konum istemciden gelmez
const bomBil = (M, a, u = a.sur) => { if (u && !u.bot) M.yolla(u, { k: 'hbM', i: a.i, n: a.bom, d: a.bomD ? Math.max(0, y2(a.bomD - M.t)) : 0 }); };
function bomba(M, u, m, now) { const a = M.arac[u.vh], HV = HVR(); if (!a?.t.bom || u.kol || M.faz !== 'savas' || !u.al || u.dn || !(a.can > 0) || a.patladi) return; if (!(a.bom > 0) || now - (a.bomT || 0) < BOM.ara * .93 || HV.yerden(M, a) < BOM.enAz) return bomBil(M, a, u); a.bomT = now; a.bom--; if (!a.bomD) a.bomD = M.t + a.t.bomD;
  const hz = sin(a.hiz, 0, Math.min(a.t.hv, (a.hzO || 0) * 1.5 + 8)), s = Math.sin(a.yaw), c = Math.cos(a.yaw), yn = (a.bom & 1 ? 1 : -1) * 2.3, p = { x: a.x + c * yn, y: a.y + .4, z: a.z - s * yn, vx: s * hz, vy: sin(a.vy || 0, -40, 25), vz: c * hz, t: 0, by: u, a }; (M.hbom ||= []).push(p);
  M.yayin3({ k: 'hbA', i: a.i, x: y2(p.x), y: y2(p.y), z: y2(p.z), a: y2(p.vx), b: y2(p.vy), c: y2(p.vz) }, a.x, a.z, 900); bomBil(M, a, u); }
function bombaVur(M, s) { M.patla(s.x, s.y + .7, s.z, BOM.r, BOM.hasar, s.by); M.yayin3({ k: 'pat', x: y2(s.x), y: y2(s.y), z: y2(s.z), r: BOM.r, bm: 1 }, s.x, s.z, 900);
  for (const a of [...M.arac]) { if (!(a.can > 0) || a === s.a || a.kol.some(q => q && M.dost(q, s.by))) continue; const r = BOM.r + (a.t.r || 2.4) * .5, d = Math.hypot(a.x - s.x, a.y + 1.2 - s.y, a.z - s.z); if (d < r && M.H.gorur(s.x, s.y + 1.4, s.z, a.x, a.y + 1.6, a.z, 2.8)) M.aracHasar(a, BOM.arac * (1 - d / r * .85), s.by, 'top'); } }
function dusenler(M, dt) { const L = M.hbom; for (let i = L.length - 1; i >= 0; i--) { const s = L[i], n = Math.max(1, Math.ceil(dt / .05)), q = dt / n; let bit = 0; for (let k = 0; k < n && !bit; k++) { s.vy -= BOM.g * q; const hz = Math.hypot(s.vx, s.vy, s.vz), en = hz * q, t = M.H.isin(s.x, s.y, s.z, s.vx / hz, s.vy / hz, s.vz / hz, en), w = Math.min(t, en) / hz; s.x += s.vx * w; s.y += s.vy * w; s.z += s.vz * w; if (t < en) bit = 1; else if (s.y < -.3) { s.y = -.2; bit = 1; } } s.t += dt; if (bit) bombaVur(M, s); if (bit || s.t > BOM.omur || Math.abs(s.x) > M.H.X + 150 || Math.abs(s.z) > M.H.Z + 150) L.splice(i, 1); } }

// ---- her adım
function adim(M, dt) { if (M.hbom?.length) dusenler(M, dt); if (M.tik % 6) return; const HV = HVR(); for (const a of M.arac) { if (!a.kale) continue;
    if (!(a.can > 0)) { if (a.t.hava && !a.patladi) continue; if (a.oluT == null) a.oluT = M.t; else if (M.t - a.oluT >= SN) yenile(M, a); continue; } a.oluT = null;
    if (a.t.bom && a.bomD && M.t >= a.bomD) { if (a.bom < a.t.bom) a.bom++; a.bomD = a.bom < a.t.bom ? M.t + a.t.bomD : 0; bomBil(M, a); }
    if (!a.t.hava) continue; const h = HV.yerden(M, a);
    if (a.t.jet && !a.sur && h > 18) { M.aracHasar(a, 1e9, null); continue; } // havada bırakılan uçak düşer
    if (h < 1 && Math.abs(a.hiz) < 2 && a.mg < a.t.mg && eve(a) < 150) { a.mg = a.t.mg; HV.muh(M, a); } // yuvasında durunca makineli dolar
    if (!a.sur && a.y < 1 && M.H.suda(a.x, a.z)) { if ((a.suT = (a.suT || 0) + 1) > 12) M.aracHasar(a, 1e9, null); } else a.suT = 0; } }
module.exports = { TUR, HAVA, BOM, SN, koy, sifir, yenile, bomba, adim, bomBil };

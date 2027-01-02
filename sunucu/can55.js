// SON CEPHE – sürüm 55, Çanakkale: bir kez canlanma hakkı, revir, kişiye özel uçak (uçaksız haritada yürüyerek) ve takım rolleri. Bütün yetki sunucuda; telefon yalnız gösterir.
// Akış: ölüm → (2,2 sn) → revirde boş bir yatak, doktor 8 sn iyileştirir → kısa uçuş (~12 sn), ATLA ya da kendiliğinden → maça devam. (145) M.yerde olan maçta revire yakın, silahı olan güvenli bir yerde ayağa kalkar.
// Revirdeki oyuncu al=0'dır: vurulamaz, ateş edemez. u.rv55 doluyken takım sayımlarında "yaşıyor" sayılır (YAS).
// 1915: herkesin (botların da) iki canı vardır. Maç uçaktan atlayarak başlar; ölen için revir ve ikinci uçuş yoktur (M.yerde): DOG sn sonra haritanın rasgele bir yerinde, yerde doğar, ikinci ölümünde elenir.
'use strict';
const HAK = 1 /* ilk doğuştan sonraki doğma hakkı */, DOG = +process.env.DOG_SN || 6, DUSME = 2.2, IYI = 8, UC = { bas: 4.5, atla: 6, irt: 620, sn: 12, pay: 9 }; // UC.bas/atla: istemci giris.js saatinin başladığı an ve atlamanın açıldığı an
const YATAK = [[-2, -3], [2, -3], [-2, -.4], [2, -.4], [-2, 2.2], [2, 2.2]], ROL = ['komutan', 'cavus', 'tankci', 'asker'];
const rnd = (a, b) => a + Math.random() * (b - a), y2 = v => Math.round(v * 100) / 100, YAS = u => !!(u.al || u.rv55);
const acik = M => M.hr === 'canakkale' && !M.AY;
// son aşama (en küçük alan ya da son iki dakika): yeniden doğma kapanır, maç asılı kalmaz
function kapali(M) { const D = M.blD, S = M.H.maxSn || 2030; return !!(D && (D.bit || D.var_ && D.hr < 20)) || M.t > S - 120; }
const son = (M, u) => acik(M) && (!(u.can55 > 0) || kapali(M)); // hakkı bitmiş oyuncu bayılmadan ölür
const kendi = (M, u, ek) => M.yolla(u, { k: 'c55', n: u.can55 | 0, kp: M.kap55 ? 1 : undefined, ...ek });
// uçağa binerken: haklar ve roller
function basla(M) { if (!acik(M)) return; for (const u of M.birim) { u.can55 = HAK; u.rv55 = u.uc55 = null; u.rvN = 0; }
  if (M.boy === 2 || M.boy === 4) for (const T of M.takim) { const L = T.uye.filter(u => !u.bot); if (!L.length) continue; const s = [...L].sort(() => Math.random() - .5), R = M.boy === 2 ? ['komutan', 'asker'] : ROL; s.forEach((u, i) => { u.rol = R[i] || 'asker'; }); } }
// (145) süren maça katılan: hakkı ve takımda boş kalan rolü
function katil(M, T, L) { if (!acik(M)) return; const D = new Set(T.uye.filter(u => !u.bot && !u.terk && !L.includes(u)).map(u => u.rol)), R = M.boy === 2 ? ['komutan', 'asker'] : M.boy === 4 ? ROL : null; for (const u of L) { u.can55 = HAK; u.rv55 = u.uc55 = null; u.rvN = 0; if (R) { u.rol = R.find(r => !D.has(r)) || 'asker'; D.add(u.rol); } } }
const roller = T => T.uye.filter(u => u.rol).map(u => [u.i, u.rol]);
const bilgi = M => { if (!acik(M)) return undefined; return { hak: HAK, rol: M.gercek.filter(u => u.rol).map(u => [u.i, u.rol]), rv: M.gercek.filter(u => u.rv55?.c).map(u => rvMesaj(M, u)) }; };
// yeniden bağlanan oyuncunun kendi durumu
const benim = (M, u) => acik(M) && u.can55 != null ? { n: u.can55, kp: M.kap55 ? 1 : undefined, rv: u.rv55 ? 1 : undefined, uc: u.uc55 && u.durum === 1 ? ucMesaj(M, u) : undefined } : undefined;
const rvMesaj = (M, u) => ({ i: u.i, c: u.rv55.c, b: u.rv55.b, y: y2(M.t - u.rv55.t1), s: IYI, n: u.can55 });
const ucMesaj = (M, u) => ({ r: u.uc55.r, irt: UC.irt, y: y2(UC.bas + M.t - u.uc55.t0), hiz: M.HIZ });
// ele() içinden, al=0 yapıldıktan hemen sonra: hakkı varsa revire gider
function oldu(M, u, tur) { if (!acik(M) || tur === 'terk' || u.terk) return false; if (!(u.can55 > 0) || kapali(M)) { u.can55 = 0; return false; } u.can55--; u.rvN = (u.rvN || 0) + 1; u.uc55 = null; u.rv55 = { t0: M.t, t1: 0, c: null, b: -1 }; return true; }
// maçtan ayrılan ya da maçı biten kişi yatağı boşaltır; takımı artık onu beklemez
function vazgec(M, u) { if (!u.rv55) return false; u.rv55 = null; u.can55 = 0; u.erken = 1; M.herkes({ k: 'rvc', i: u.i }); u.sirala = M.birim.filter(YAS).length + 1; M.sayim(); const T = M.takim[u.tk]; if (!T.uye.some(YAS)) M.takimSon(T, false); return true; }
function revirler(M) { if (M.rev55) return M.rev55; const C = (M.H.SP?.CADIR || M.H.CADIR || []).filter(c => c.t === 'revir'); const L = C.length ? C : (M.H.inis || [[0, 0, 0]]).slice(0, 8).map(([x, z, a]) => ({ x, z, a, y: M.H.yer(x, z) })); return M.rev55 = L.map(c => [y2(c.x), y2(c.y ?? M.H.yer(c.x, c.z)), y2(c.z), y2(c.a || 0)]); }
// en yakın revirdeki boş yatak; hepsi doluysa null (sıra bekler)
function yatak(M, u) { const R = revirler(M), D = new Set(); for (const q of M.gercek) if (q.rv55?.c) D.add(q.rv55.ci * 6 + q.rv55.b); const S = R.map((c, i) => [Math.hypot(c[0] - u.x, c[2] - u.z), i]).sort((a, b) => a[0] - b[0]); for (const [, i] of S) { const L = YATAK.map((_, b) => b).filter(b => !D.has(i * 6 + b)); if (L.length) { const Y = YATAK.map((_, b) => b).filter(b => D.has(i * 6 + b)), k = L.filter(b => Y.some(q => Math.abs(q - b) === 2)); /* çadırda biri varsa aynı sıradaki komşu yatak: birbirlerini görürler */ const Q = k.length ? k : L; return [i, Q[Math.random() * Q.length | 0]]; } } return null; }
// kişiye özel uçuş çizgisi: bir noktası güvenli alanın içinden geçer, iki ucu da haritada kalır
function rota(M) { const H = M.H, D = M.blD, b = D && D.var_ ? D : null, L = Math.round(M.HIZ * UC.sn), E = Math.min(H.X, H.Z) - 40; let en = null, q = null;
  for (let i = 0; i < 400; i++) { const a = rnd(0, 6.283), k = Math.sqrt(Math.random()), x = b ? b.hx + Math.cos(a) * k * b.hr * .7 : rnd(-.72, .72) * H.X, z = b ? b.hz + Math.sin(a) * k * b.hr * .7 : rnd(-.72, .72) * H.Z; if (Math.abs(x) > E || Math.abs(z) > E || i < 300 && (H.suda(x, z) || !H.yurunur(x, z))) continue; q ||= [x, z]; const y = rnd(0, 6.283), o = b && b.hr < 250 ? .82 : .5, sx = Math.sin(y), sz = Math.cos(y), x0 = x - sx * L * o, z0 = z - sz * L * o, x1 = x0 + sx * L, z1 = z0 + sz * L; if ([x0, z0, x1, z1].some(v => Math.abs(v) > E) || i < 300 && [0, .15, .3, .45, .6, .75, .9, 1].some(k => H.suda(x0 + sx * L * k, z0 + sz * L * k))) continue; /* hangi anda atlarsa atlasın altı kara */ en = [y2(x0), y2(z0), y2(y), L]; q = [x, z]; break; }
  q ||= [0, 0]; return { r: en || [y2(q[0]), y2(q[1]), y2(Math.atan2(-q[0], -q[1])), Math.min(L, 400)], q }; }
const yer = (M, u, t) => { const [x, z, y, L] = u.uc55.r, k = Math.max(0, Math.min(L, (t - u.uc55.t0 + UC.bas - UC.atla) * M.HIZ)); return { x: x + Math.sin(y) * k, y: UC.irt - 3, z: z + Math.cos(y) * k }; };
// doktor işini bitirdi: ilk doğuşta seçtiği iki silah ve malzemeyle kendi uçağına biner
// (158) ikinci canına başlayanın elinde rasgele bir hafif makineli vardır: şarjörde 30, yedekte 30 mermi
const SON_SL = ['UMP', 'Uzi'], sonSilah = () => SON_SL[Math.random() * SON_SL.length | 0];
const DOGKOR = 10; // yerden canlananın korunduğu süre (sn)
function kalk(M, u) { const SS = require('./malzeme52.js'), R = M.yerde ? null : rota(M); u.rv55 = null; u.uc55 = R ? { t0: M.t, r: R.r, q: R.q } : null; Object.assign(u, { al: 1, dn: 0, kal: 0, hp: 100, enT: 0, kan: 0, zirh: 0, kask: { lvl: 1, dur: 100 }, durum: 1, durus: 0, bayiltan: null, kaldiran: null, kurtaran: null, sonV: null, vr: null, bayVr: null, izle: null, snk: 0, vh: -1, kol: 0, tkp: null, hvY: null, silah: null });
  u.esya = { ...u.esya, med: 0, bandaj: 0, enerji: 0, nade: 0, sis: 0, fuze: 0, ...SS.KIT }; u.elde.clear(); u.silahli = 0; u.srj = null; u.cnt = null; u.gec.length = 0; u.sinT = Date.now();
  if (!R) { const YD = require('./yerde145.js'); YD.koy(M, [u], YD.bolge(M, 110, null, u.tk) /* rasgele yer */); u.kor = M.t + DOGKOR; const sl = sonSilah(); u.silah = sl; u.silahli = 1; u.elde.set('w_' + sl, 1); u.elde.set('m_' + sl, 30); M.herkes({ k: 'dog55', i: u.i, x: y2(u.x), y: y2(u.y), z: y2(u.z), yd: 1 }); M.yolla(u, { k: 'kalk55', n: u.can55, sl, mr: 30, yd: 30, x: y2(u.x), y: y2(u.y), z: y2(u.z), a: y2(u.yaw) }); YD.ates(M, u); M.can(u); M.sayim(); M.takimBilgi(); return; }
  Object.assign(u, yer(M, u, M.t)); u.hak = 60;
  M.herkes({ k: 'dog55', i: u.i, x: y2(u.x), y: y2(u.y), z: y2(u.z) }); M.yolla(u, { k: 'uc55', n: u.can55, ...ucMesaj(M, u) }); M.can(u); M.sayim(); M.takimBilgi(); }
// bot: aynı kural, aynı silahlar, rasgele bir yerde
function kalkBot(M, u) { const YD = require('./yerde145.js'); u.rv55 = null; Object.assign(u, { al: 1, dn: 0, kal: 0, hp: 100, enT: 0, kan: 0, zirh: 0, kask: { lvl: 1, dur: 100 }, durum: 3, durus: 0, bayiltan: null, bitiren: null, kaldiran: null, kurtaran: null, sonV: null, vr: null, bayVr: null, vh: -1, kol: 0, tkp: null, silah: sonSilah(), silahli: 1, klip: 'Rifle_Hold', s: 0, rl: 0, silT: 0, silB: 0, mer: null, atl: null }); u.elde.clear(); u.gec.length = 0; YD.koy(M, [u], YD.bolge(M, 110, null, u.tk)); require('./bot.js').botKur(u); u.kor = M.t + DOGKOR; M.herkes({ k: 'dog55', i: u.i, x: y2(u.x), y: y2(u.y), z: y2(u.z), yd: 1 }); M.sayim(); }
function adim(M) { if (!acik(M)) return; if (M.tik % 6 === 0) { let n = 0; for (const u of M.birim) if (u.bot && u.rv55 && M.t - u.rv55.t0 >= DOG) { kalkBot(M, u); if (++n > 1) break; } } if (!M.kap55 && kapali(M)) { M.kap55 = 1; for (const u of M.gercek) if (u.can55 > 0 || u.rv55) kendi(M, u); }
  for (const u of M.gercek) { const v = u.rv55;
    if (v) { if (M.yerde) { if (M.t - v.t0 >= DOG) kalk(M, u); continue; } if (!v.c) { if (M.t - v.t0 < DUSME || (M.tik + u.i) % 3) continue; const y = yatak(M, u); if (!y) continue; const c = revirler(M)[y[0]], [bx, bz] = YATAK[y[1]], s = Math.sin(c[3]), k = Math.cos(c[3]); Object.assign(v, { ci: y[0], c, b: y[1], t1: M.t }); u.x = c[0] + bx * k + bz * s; u.z = c[2] - bx * s + bz * k; u.y = c[1] + .55; M.herkes({ k: 'rv', ...rvMesaj(M, u) }); } else if (M.t - v.t1 >= IYI) kalk(M, u); continue; }
    if (u.uc55 && u.al) { if (u.durum !== 1) { u.uc55 = null; continue; } Object.assign(u, yer(M, u, M.t)); // telefon kapalıysa ya da atlama bildirimi hiç gelmezse güvenli alana indirilir
      if (M.t - u.uc55.t0 > UC.atla - UC.bas + UC.sn + UC.pay) { const [x, z] = u.uc55.q, p = M.H.yakinBos?.(x, z, 14) || { x, z }; u.x = p.x; u.z = p.z; u.y = M.H.yer(p.x, p.z); u.durum = 3; u.uc55 = null; u.hak = 40; M.yolla(u, { k: 'duz', x: y2(u.x), y: y2(u.y), z: y2(u.z) }); } } } }
// konum paketi: kişisel uçuştaki oyuncu yalnız uçağının geçtiği yerden atlayabilir. true: paket işlenmeye devam eder
function konum(M, u, ds, x, z) { if (u.durum !== 1) { u.uc55 = null; return true; } if (ds !== 2 || M.t - u.uc55.t0 < UC.atla - UC.bas - .6) return false; let en = null, d = 1e9; for (let k = -4; k <= 1; k += .1) { const p = yer(M, u, M.t + k), q = Math.hypot(x - p.x, z - p.z); if (q < d) { d = q; en = p; } } Object.assign(u, en); u.durum = 2; u.hak = 60; u.uc55 = null; return true; }
module.exports = { HAK, IYI, YAS, acik, son, kapali, basla, katil, roller, bilgi, benim, oldu, vazgec, adim, konum, ROL, YATAK };

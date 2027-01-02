// SON CEPHE – Ali'nin elle hazırlanan hareketleri (aliEkKlip.js): bayılma, yaralı sürünme, kaldırma, yerden ve sandıktan alma, bomba. Bütün karakterlerde aynı çalışır (aliIsk.js).
// Normal hareketlerden sonra, silahlı katmandan önce çağrılır: ayakta dururken iş bütün gövdeyle oynar, yürürken yalnız belden yukarısı. Silah eldeyse eller ne kadar işte, ne kadar silahta
// sayılar silKare'ye verilir (eySol, eySag). Unity'deki HareketAnimator.cs ile aynı kurallar.
import * as THREE from './lib/three.module.js';
import { KEMIK, PARMAK } from './aliKlip.js'; import { EKLIP, EKANAL, EILK, EPAD, EVERI, EPARMAK } from './aliEkKlip.js';
import { ISK, ayakZemin, silBirak } from './aliSilah.js';
const coz = s => { const b = atob(s), u = new Uint8Array(b.length); for (let i = 0; i < b.length; i++) u[i] = b.charCodeAt(i); return u; }, V = new Int16Array(coz(EVERI).buffer), F = new Int8Array(coz(EPARMAK).buffer), NK = KEMIK.length, KY = NK * 4, NP = EPAD.length, EN = KY + 3 + NP * 4;
export const KN = {}; EKLIP.forEach(([ad, o, n, T, dongu]) => { KN[ad] = { ad, o, n, T, dongu }; });
const kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); }, git = (v, h, d) => v + kis(h - v, -d, d);
export const AL = Object.freeze({ sure: .9, silah: 1, yuru: .5, an: .5 }); // sn; an: eşyanın ele geldiği an (sürenin oranı)
export const BOMBA = Object.freeze({ cikis: .15, son: .74, devam: .66 }); // sn: elden çıkış, hareketin sonu, elde bomba kaldıysa yeniden hazır
const BAYIL = 1.25, KALK = 4, ADIM = .8, TUR = { Sandik_Sec: 2.4, Bomba_Tut: 3.8, Bomba_Ger: 1.9 }, diz = ad => ad === 'Kaldir' || ad.startsWith('Sandik_'), UST0 = 1, UST1 = 14; // kemik 1–13: omurga, baş, kollar

// ---- örnek: [kemikler, kalça, parmaklar]
function oku(k, e, out, w, ilk) { const u = k.dongu ? (e - Math.floor(e)) * k.n : kis(e, 0, 1) * (k.n - 1); let i = Math.floor(u), f = u - i, j = i + 1; if (k.dongu) { i %= k.n; j %= k.n; } else { i = Math.min(i, k.n - 1); j = Math.min(j, k.n - 1); } if (ilk) out.fill(0);
  for (const [s, a] of [[k.o + i, w * (1 - f)], [k.o + j, w * f]]) { if (a < .0005) continue; const v = s * EKANAL; dort(V, v, out, 0, NK, a / 32767); for (let c = 0; c < 3; c++) out[KY + c] += V[v + KY + c] * a / 16384; if (s >= EILK) dort(F, (s - EILK) * NP * 4, out, KY + 3, NP, a / 127); } }
function dort(D, s, out, o, n, a) { for (let b = 0; b < n; b++, s += 4, o += 4) { const g = out[o] * D[s] + out[o + 1] * D[s + 1] + out[o + 2] * D[s + 2] + out[o + 3] * D[s + 3] < 0 ? -a : a; for (let c = 0; c < 4; c++) out[o + c] += g * D[s + c]; } }
function bir(P) { for (let b = 0; b < EN; b += 4) { if (b === KY) b = KY + 3; const n = Math.hypot(P[b], P[b + 1], P[b + 2], P[b + 3]) || 1; for (let c = 0; c < 4; c++) P[b + c] /= n; } }
// a → b, pay w (a değişir)
function kar(a, b, w) { dort2(a, b, 0, NK, w); for (let c = 0; c < 3; c++) a[KY + c] += (b[KY + c] - a[KY + c]) * w; dort2(a, b, KY + 3, NP, w); }
function dort2(a, b, o, n, w) { for (let i = 0; i < n; i++, o += 4) { const g = a[o] * b[o] + a[o + 1] * b[o + 1] + a[o + 2] * b[o + 2] + a[o + 3] * b[o + 3] < 0 ? -w : w; let m = 0; for (let c = 0; c < 4; c++) { a[o + c] = a[o + c] * (1 - w) + b[o + c] * g; m += a[o + c] ** 2; } m = Math.sqrt(m) || 1; for (let c = 0; c < 4; c++) a[o + c] /= m; } }

// tek kayıt örneği (aliTir.js): e 0–1; L: kemik dönüşleri, H: kalça (iskelet birimi)
const _P = new Float64Array(EN); export function ekOku(ad, e, L, H) { oku(KN[ad], e, _P, 1, true); bir(_P); for (let i = 0; i < NK; i++) L[i].set(_P[i * 4], _P[i * 4 + 1], _P[i * 4 + 2], _P[i * 4 + 3]); H.set(_P[KY], _P[KY + 1], _P[KY + 2]); }

const yeni = () => ({ ad: '', t: 0, s: 0, tut: false, ardi: '', is: '', ag: 0, tp: 0, tam: false, dur: false, iki: false, sol: 0, sag: 0, yw: 0, yT: -1, yK: 0, ev: 0, ilk: true, gec: 0, gecT: .06, var: false, P: new Float64Array(EN), O: new Float64Array(EN), S: new Float64Array(EN), bx: NaN, bz: 0, hiz: 0, ile: 0, sanB: false, sonAl: null });
export const ekBirak = rig => { const E = rig.anim?.EK; if (E) { rig.anim.EK = null; if (rig.al98) rig.al98 = null; } };
function basla(E, ad, sure, tut, gt = .1) { if (!KN[ad]) return; E.ardi = ''; if (ad === 'Bomba_Ger' && E.ad === 'Bomba_Tut') { ad = 'Bomba_Ac'; E.ardi = 'Bomba_Ger'; } else if (ad === 'Sandik_Ac') E.ardi = 'Sandik_Sec'; gecis(E, gt); E.ad = ad; E.t = 0; E.s = Math.max(.05, sure); E.tut = tut; }
const gecis = (E, t) => { if (E.var) { E.S.set(E.O); E.gec = 1; E.gecT = t; } }, birak = E => { E.s = 0; E.ardi = ''; };
const suruyor = E => !!E.ad && E.s > 0 && (E.tut || E.t < E.s);

// bomba: rig.bmb { f: 'tut' | 'ger' | 'at' } bombaat.js'in kurduğu durum; elden çıktığı an oyunun attığı andır
function bomba(rig, E, dt) { const b = rig.bmb; if (!b) { if (E.ad.startsWith('Bomba_') && suruyor(E) && E.ad !== 'Bomba_At') birak(E); return; }
  if (b.f === 'at') { if (!b.bas) { b.bas = true; b.at = 0; basla(E, 'Bomba_At', BOMBA.son, false, .05); } b.at += dt; if (b.at >= BOMBA.cikis) rig.esyaGitti = true; if (b.at >= (b.devam ? BOMBA.devam : BOMBA.son)) { if (!b.devam) { rig.bmb = null; return; } b.f = 'tut'; b.bas = false; b.devam = false; b.yeni = 1; rig.esyaGitti = false; } }
  if (b.f !== 'at') { b.bas = false; const ger = b.f === 'ger'; if (ger ? !/^Bomba_(Ac|Ger)$/.test(E.ad) || !suruyor(E) : E.ad !== 'Bomba_Tut' || !suruyor(E)) { if (ger && !(E.ad === 'Bomba_Tut' && suruyor(E))) basla(E, 'Bomba_Ger', .23, true, .12); else if (ger) basla(E, 'Bomba_Ger', .26, true, .06); else basla(E, 'Bomba_Tut', .3, true, .12); } } }

const _q = new THREE.Quaternion(), _r = new THREE.Quaternion(), _v = new THREE.Vector3(), X = new THREE.Vector3(1, 0, 0);
// Her kare. o: { kapali: iş yapılamaz (araç, tırmanma, yüzme, hava), yarali, kalkiyor: biri kaldırıyor, kurtar: birini kaldırıyor, sandik: açık sandığın başında, yerde, atis, fpp, zemin, sabit }
export function ekKare(rig, dt, o) { const A = rig.anim; let E = A.EK; if (!E) { const ilk = A.ekIlk !== false; A.ekIlk = false; if (!o.yarali && !o.kurtar && !o.sandik && !rig.bmb && (!rig.al98 || A.Y?.hal)) return; E = A.EK = yeni(); E.ilk = ilk; } dt = kis(dt, 1e-4, .1); const P = rig.root.position, psi = rig.root.rotation.y;
  if (o.kapali) { if (rig.bmb && rig.bmb.f === 'at') bomba(rig, E, dt); E.ad = ''; E.ag = E.tp = E.yw = E.sol = E.sag = 0; E.tam = E.dur = E.iki = E.var = false; E.yT = -1; rig.al98 = null; return; }
  if (E.bx === E.bx) { const vx = (P.x - E.bx) / dt, vz = (P.z - E.bz) / dt, h = Math.hypot(vx, vz), k = 1 - Math.exp(-dt / .07); if (h < 20) { E.hiz += (h - E.hiz) * k; E.ile += (vx * Math.sin(psi) + vz * Math.cos(psi) - E.ile) * k; } } E.bx = P.x; E.bz = P.z;
  // ---- yaralı: denge kaybı, dizlere düşüş, yere kapanma; sonra dirsek ve diz üstünde sürünme; kaldırılırken diz üstüne, oradan ayağa
  if (o.yarali) { if (E.yT < 0) { E.yT = E.ilk ? BAYIL : A.Y?.hal && A.Y.m > .5 ? BAYIL * .66 : (A.com || 0) > .5 ? BAYIL * .3 : 0; E.yK = 0; E.yh = ''; rig.al98 = null; } else E.yT += dt; birak(E); E.ev += E.hiz > .05 ? (E.ile < -.05 ? -1 : 1) * E.hiz / ADIM * dt : dt / 3; E.ev -= Math.floor(E.ev);
    let h; if (o.kalkiyor) { E.yK = Math.min(1, E.yK + dt / KALK); h = 'K'; } else { E.yK = 0; h = E.yT < BAYIL ? 'B' : 'S'; } if (h !== E.yh) { gecis(E, h === 'K' ? .2 : .16); E.yh = h; } if (h === 'K') oku(KN.Yarali_Kalk, E.yK, E.P, 1, true); else if (h === 'B') oku(KN.Bayil, E.yT / BAYIL, E.P, 1, true); else { const w = kis(E.hiz / .35, 0, 1); E.P.fill(0); if (w < 1) oku(KN.Yarali_Bekle, E.ev, E.P, 1 - w); if (w > 0) oku(KN.Yarali_Surun, E.ev, E.P, w); } bir(E.P);
    E.yw = E.ilk ? 1 : git(E.yw, 1, dt / .1); E.ilk = false; E.ad = ''; E.ag = E.tp = 1; E.tam = E.dur = E.iki = true; E.sol = E.sag = 1; const yt = h === 'K' ? 1 - yum(.45, .9, E.yK) : h === 'B' ? yum(.5, 1, E.yT / BAYIL) : 1; E.sirt = h === 'K' ? 1 - yum(.12, .4, E.yK) : h === 'B' ? yum(.35, .7, E.yT / BAYIL) : 1; uygula(rig, E, dt, E.yw, 1, o, yt); return; }
  E.sirt = 0;
  E.ilk = false; if (E.yT >= 0) { A.ekKalkti = E.yK > .5; E.yT = -1; E.yh = ''; E.ag = 0; E.tp = 0; } // ayağa kalktı
  // ---- işler
  const yat = !!A.Y?.hal, yer = o.yerde && !yat && !A.Z?.hal, dur = yer && E.hiz < .3; bomba(rig, E, dt);
  const D = rig.al98; if (D && !yat) { /* yatarken eli aliAl.js uzatır */ if (D !== E.sonAl) { E.sonAl = D; if (!rig.bmb && !o.atis && !o.sandik && !(suruyor(E) && diz(E.ad))) { E.birK = D.tur === 'silah' && !!D.ele && o.elde; const ad = D.tur === 'silah' && (D.ele || !o.elde) ? 'Al_Silah' : o.elde ? 'Al_Sol' : 'Al'; basla(E, ad, dur ? ad === 'Al_Silah' ? AL.silah : AL.sure : AL.yuru, false, .08); } } D.t += dt; if (D.t >= (D.sure || AL.sure)) rig.al98 = null; }
  if (o.kurtar) { if (E.ad !== 'Kaldir' || !suruyor(E)) basla(E, 'Kaldir', KALK, true, .16); } else if (E.ad === 'Kaldir' && suruyor(E)) birak(E);
  if (!!o.sandik !== E.sanB) { E.sanB = !!o.sandik; if (E.sanB) { if (dur && !rig.bmb && !o.fpp) basla(E, 'Sandik_Ac', .8, true, .12); } else if (suruyor(E) && /^Sandik_(Ac|Sec)$/.test(E.ad)) basla(E, 'Sandik_Koy', .7, false, .1); }
  const sr0 = suruyor(E); E.tam = sr0 && dur && !(o.fpp && E.ad !== 'Kaldir') && (diz(E.ad) || (A.com || 0) < .3 && !(o.atis && !E.ad.startsWith('Bomba_')));
  if (sr0 && !E.tam && E.t > .25 && E.ad !== 'Kaldir' && diz(E.ad) || sr0 && o.atis && /^(Sandik_|Al)/.test(E.ad)) birak(E);
  const sr = suruyor(E), bk = E.ad.startsWith('Bomba_'), iki = diz(E.ad); E.dur = E.tam && sr && iki; E.iki = iki && !sr && E.ag > .3 || sr && (iki || E.ad === 'Al_Silah' && E.birK && E.t / E.s < .46);
  if (E.birK && E.ad === 'Al_Silah' && E.t / E.s >= .44) { E.birK = false; if (A.S && !(A.S.w > .3)) silBirak(rig); } // yerden alınan silah sırttan değil elden başlar
  E.tp = git(E.tp, E.tam && sr ? 1 : 0, dt / .14); E.ag = git(E.ag, sr && (yer || yat && bk || A.Z?.hal && bk) ? 1 : 0, dt / (sr ? iki ? .2 : .08 : iki ? .22 : .16)); if (!sr && E.ag <= 0 && E.tp <= 0) { E.ad = ''; E.var = false; E.sol = E.sag = 0; if (!o.sandik && !rig.bmb && !rig.al98) A.EK = null; return; }
  if (E.ad) { if (sr) E.t += dt; if (E.ardi && E.s > 0 && E.t >= E.s) { const y = E.ardi; E.ardi = ''; gecis(E, .1); E.ad = y; E.t = 0; } const T = TUR[E.ad]; oku(KN[E.ad], T ? E.t / T : E.s > 0 ? E.t / E.s : E.e0 ?? 1, E.P, 1, true); bir(E.P); if (E.s > 0) E.e0 = T ? E.t / T : Math.min(1, E.t / E.s); }
  const al = E.ad === 'Al_Silah' ? 1 - yum(.46, .7, E.s > 0 ? E.t / E.s : 1) : 1; E.sol = E.ag * al; E.sag = E.ad === 'Al_Sol' ? 0 : E.ag * al; uygula(rig, E, dt, yum(0, 1, E.tp), yum(0, 1, E.ag), o, iki ? 1 : 0); }

// duruşu iskelete yazar: g bütün gövdenin, u belden yukarısının payı, yt: gövde yerde (yamaca yatar)
function uygula(rig, E, dt, g, u, o, yt) { const A = rig.anim, K = A.kemik, P = E.P; if (E.gec > 0) { E.gec = Math.max(0, E.gec - dt / E.gecT); if (E.gec > 0) { E.O.set(P); kar(E.O, E.S, E.gec * E.gec * (3 - 2 * E.gec)); } else E.O.set(P); } else E.O.set(P); E.var = true; const Q = E.O;
  const b = (i, w) => { _q.set(Q[i * 4], Q[i * 4 + 1], Q[i * 4 + 2], Q[i * 4 + 3]); if (w > .999) K[i].quaternion.copy(_q); else K[i].quaternion.slerp(_q, w); }; if (g > .001) { for (let i = 0; i < NK; i++) b(i, g); _v.set(Q[KY], Q[KY + 1], Q[KY + 2]); K[0].position.lerp(_v, g); } if (u > .001 && g < .999) for (let i = UST0; i < UST1; i++) b(i, u);
  if (g > .05 && o.zemin) zemine(rig, E, dt, g, o, yt); // sırttaki ve kılıftaki silah göğsü ve kalçayı izler
  ISK.oku(A); const B = A.silB; if (B) { B.el.copy(ISK.P[RH]).applyMatrix4(A.M); B.gog.compose(ISK.P[UC], ISK.G[UC], BIR).premultiply(A.M); ISK.fk(BU); B.but.compose(ISK.P[BU], ISK.G[BU], BIR).premultiply(A.M); } }
const RH = KEMIK.indexOf('Right_Hand'), UC = KEMIK.indexOf('UpperChest'), BU = KEMIK.indexOf('Right_UpperLeg'), BIR = new THREE.Vector3(1, 1, 1);
function zemine(rig, E, dt, g, o, yt) { const A = rig.anim, K = A.kemik, R = rig.root, psi = R.rotation.y, si = Math.sin(psi), co = Math.cos(psi), Py = R.position.y, Us = A.U * (rig.boyS || 1), zem = (x, z) => { const h = o.zemin(R.position.x + x * co + z * si, R.position.z - x * si + z * co, Py); return Math.abs(h - Py) < .5 ? h - Py : 0; };
  if (yt > .01) { const a = zem(0, .62), c = zem(0, -.62), h = zem(0, 0), eg = kis(Math.atan2(a - c, 1.24), -.6, .6) * yt, yk = (kis((a + c) / 2, -.3, .3) * .5 + h * .5) * yt; E.eg = (E.eg || 0) + (eg - (E.eg || 0)) * (1 - Math.exp(-dt / .09)); E.yk = (E.yk || 0) + (yk - (E.yk || 0)) * (1 - Math.exp(-dt / .07)); _r.setFromAxisAngle(X, -E.eg * g); K[0].quaternion.premultiply(_r); K[0].position.applyQuaternion(_r); K[0].position.y += E.yk * g / Us; }
  else { const d = ayakYeri(A); for (let i = 0; i < 2; i++) { const h = kis(zem(d[i * 2] * Us, d[i * 2 + 1] * Us), -.3, .3) * g / Us; (E.ay ||= [0, 0])[i] += (h - E.ay[i]) * (1 - Math.exp(-dt / .05)); } if (Math.abs(E.ay[0]) + Math.abs(E.ay[1]) > .002) ayakZemin(A, E.ay[0], E.ay[1]); } }
const _ay = [0, 0, 0, 0], ayakYeri = A => { ISK.oku(A); ISK.BACAK.forEach((y, i) => { _ay[i * 2] = ISK.P[y.E].x; _ay[i * 2 + 1] = ISK.P[y.E].z; }); return _ay; };

// silahlı katmandan sonra: işteki elin parmakları da kayıttan gelir
export function ekEl(rig) { const A = rig.anim, E = A.EK; if (!E?.var || !(E.sol > .01 || E.sag > .01)) { if (A.ekPar) { A.ekPar = false; A.el = -1; if (A.S) A.S.pad = '~'; } return; } if (!A.ekPar) A.ekPar = true; if (A.S) A.S.pad = '~'; const L = A.ekP ||= EPAD.map(k => A.pr ? A.pr[k] : rig.bones[k]), w0 = yum(0, 1, E.sol), w1 = yum(0, 1, E.sag); const silah = E.sag < .01 && A.S?.v;
  for (let i = 0; i < NP; i++) { const b = L[i], sag = EPAD[i][0] === 'R'; if (!b || sag && silah) continue; const w = sag ? w1 : w0, r = PARMAK[EPAD[i]], s = KY + 3 + i * 4; if (w < .01) continue; if (!A.S?.v) b.quaternion.fromArray(r, 0); _q.set(E.O[s], E.O[s + 1], E.O[s + 2], E.O[s + 3]); b.quaternion.slerp(_q, w); } }

// SON CEPHE – (110) Ali'nin zıplaması, düşmesi ve inişi. animKare'nin kurduğu iskeletin üstüne biner; ayaktaki, çömelik ve yatan motorlar değişmez.
// · Kalkış ve uçuş, zamana değil gövdenin gerçek düşey hareketine bağlıdır: evre düşey hızdan, inişe hazırlık yere kalan süreden okunur. Bu yüzden başka oyuncularda da aynı çalışır.
// · Kök fiziği izler; kalkışta bacaklar açılana kadar ayaklar yerde kalır. İnişte çöküş kaydı oynar; giderken inilirse ayakları hemen adım çevrimi alır, hareket kesilmez.
import * as THREE from './lib/three.module.js';
import { KEMIK, SABIT } from './aliKlip.js'; import { olcuEkle } from './aliIsk.js';
import { ZKLIP, ZKANAL, ZVERI } from './aliZipKlip.js';
const NK = KEMIK.length, KY = NK * 4, PI = Math.PI, KN = {}, V = (() => { const s = atob(ZVERI), b = new Uint8Array(s.length); for (let i = 0; i < s.length; i++) b[i] = s.charCodeAt(i); return new Int16Array(b.buffer); })();
ZKLIP.forEach(([ad, o, n, T]) => { KN[ad] = { ad, o, n, T }; });
// iniş hızı (m/sn): altı hafif, üstü sert. Sert iniş 2,8 m'den, düşme hasarı 4,3 m'den başlar (ali103.js)
export const INIS = Object.freeze({ hafif: 4.2, sert: 8.8 });
const HIZ_EN = 34; // rad/sn: eklem hızı sınırı
const G0 = 14, KALK = .2, YERSN = .35; // yerçekimi; ayakların yerde kaldığı ilk yükselme (m); inişe hazırlanma süresi (sn)
const sar = a => Math.atan2(Math.sin(a), Math.cos(a)), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
const Q = new Float64Array(KY), H = new Float64Array(3); let wT = 0;
function kat(s, w) { for (let b = 0; b < KY; b += 4) { const i = s + b, x = V[i], y = V[i + 1], z = V[i + 2], c = V[i + 3], g = Q[b] * x + Q[b + 1] * y + Q[b + 2] * z + Q[b + 3] * c < 0 ? -w : w; Q[b] += g * x; Q[b + 1] += g * y; Q[b + 2] += g * z; Q[b + 3] += g * c; } for (let i = 0; i < 3; i++) H[i] += w * V[s + KY + i] / 16384; wT += w; }
function ekle(k, u, w, dongu) { if (w < .002) return; let i = Math.floor(u), f = u - i, j; if (dongu) { i %= k.n; j = (i + 1) % k.n; } else { i = kis(i, 0, k.n - 1); j = Math.min(i + 1, k.n - 1); if (i === j) f = 0; } if (f < .999) kat((k.o + i) * ZKANAL, w * (1 - f)); if (f > .001) kat((k.o + j) * ZKANAL, w * f); }
const I = Object.fromEntries(KEMIK.map((k, i) => [k, i])), UST = KEMIK.map(k => SABIT.ust[k] ? I[SABIT.ust[k]] : -1), OF = KEMIK.map(k => new THREE.Vector3(...(SABIT.ofs[k] || [0, 0, 0]))), PAR = new THREE.Quaternion(...SABIT.par), PARt = PAR.clone().invert();
const L = KEMIK.map(() => new THREE.Quaternion()), G = KEMIK.map(() => new THREE.Quaternion()), Pz = KEMIK.map(() => new THREE.Vector3()), _q = new THREE.Quaternion(), _r = new THREE.Quaternion(), _v = new THREE.Vector3(), _n = new THREE.Vector3(), _a = new THREE.Vector3(), _b = new THREE.Vector3(), BIR = new THREE.Vector3(1, 1, 1);
const fk = (a, b) => { for (let i = a; i < b; i++) { G[i].copy(UST[i] < 0 ? PAR : G[UST[i]]).multiply(L[i]); if (UST[i] >= 0) Pz[i].copy(OF[i]).applyQuaternion(G[UST[i]]).add(Pz[UST[i]]); } };
const YAN = ['Left_', 'Right_'].map((a, i) => ({ i, U: I[a + 'UpperLeg'], D: I[a + 'LowerLeg'], F: I[a + 'Foot'], T: I[a + 'Toes'], l1: OF[I[a + 'LowerLeg']].length(), l2: OF[I[a + 'Foot']].length(), hu: new THREE.Vector3(...SABIT.diz[a + 'UpperLeg']), hd: new THREE.Vector3(...SABIT.diz[a + 'LowerLeg']), tb: SABIT.taban[a].map(v => new THREE.Vector3(...v)), bn: new THREE.Vector3(...SABIT.burun[a]) })), ANK = SABIT.taban ? -SABIT.taban.Left_[0][1] : .05; olcuEkle({ OF, YAN: [YAN] });
const cevir = (g, of, x, y, z) => { _v.copy(of).normalize().applyQuaternion(g); g.premultiply(_r.setFromUnitVectors(_v, _n.set(x, y, z).normalize())); };
// bilek hedefe: diz düzlemi korunur, tabanın dünyadaki eğimi değişmez
function bacak(y, tx, ty, tz) { const U = G[y.U], D = G[y.D], K = Pz[y.U]; _q.copy(G[y.F]); let vx = tx - K.x, vy = ty - K.y, vz = tz - K.z; const dd = Math.hypot(vx, vy, vz) || 1, d = kis(dd, .1, (y.l1 + y.l2) * .9985); vx /= dd; vy /= dd; vz /= dd; _a.copy(y.hu).applyQuaternion(U); _b.copy(y.hd).applyQuaternion(D); _a.addScaledVector(_b, .5); const g = _a.x * vx + _a.y * vy + _a.z * vz; _a.x -= g * vx; _a.y -= g * vy; _a.z -= g * vz; _a.normalize();
  const ca = kis((y.l1 * y.l1 + d * d - y.l2 * y.l2) / (2 * y.l1 * d), -1, 1), sa = Math.sqrt(1 - ca * ca) * y.l1, r = y.l1 * ca, ax = vx * r + _a.x * sa, ay = vy * r + _a.y * sa, az = vz * r + _a.z * sa, f = _q.clone(); cevir(U, OF[y.D], ax, ay, az); cevir(D, OF[y.F], vx * d - ax, vy * d - ay, vz * d - az);
  L[y.U].copy(G[0]).invert().multiply(U); L[y.D].copy(U).invert().multiply(D); L[y.F].copy(D).invert().multiply(f); fk(y.U, y.T + 1); }
const ST = [0, 1].map(() => new THREE.Vector3()); { const s = (KN.In_Normal.o + KN.In_Normal.n - 1) * ZKANAL; for (let i = 0; i < NK; i++) L[i].set(V[s + i * 4], V[s + i * 4 + 1], V[s + i * 4 + 2], V[s + i * 4 + 3]).normalize(); Pz[0].set(V[s + KY] / 16384, V[s + KY + 1] / 16384, V[s + KY + 2] / 16384); fk(0, NK); for (const y of YAN) ST[y.i].copy(Pz[y.F]); }
const taban = y => { let e = 9; for (let i = 0; i < 2; i++) e = Math.min(e, _v.copy(y.tb[i]).applyQuaternion(G[y.F]).y); _a.copy(y.tb[1]).applyQuaternion(G[y.F]); e = Math.min(e, _v.copy(y.bn).applyQuaternion(G[y.T]).add(_a).y); return e + Pz[y.F].y; };

export const zipMi = rig => (rig.anim?.Z?.hal || 0) > 0;
export function zipBirak(rig) { const Z = rig.anim?.Z; if (Z) { Z.hal = 0; Z.t0 = 0; Z.yerde = true; Z.vy = 0; } }

// animKare'den sonra çağrılır. o: { yerde, hedef, zemin } + { vy?: düşey hız (m/sn; bilmeyen vermez, yükseklikten okunur), hazir?: kalkış çöküşü 0-1 }
export function zipKare(rig, dt, o) {
  const A = rig.anim, Z = A.Z ||= { hal: 0, yerde: true, t0: 0, y: NaN, vy: 0, vo: 0, v0: 5.2, kd: 0, ht: 0, y0: 0, p: 0, p1: 0, aile: 0, ad: '', ay: 'S', w: [1, 0, 0, 0], top: 0, dus: 0, dfaz: 0, t: 0, T: 1, k: null, gid: false, gw: 1, gec: 0, gecT: .08, pin: [[0, 0, 0, 0], [0, 0, 0, 0]], art: [new THREE.Vector3(), new THREE.Vector3()], ilk: [new THREE.Vector3(), new THREE.Vector3()], on: new Float64Array(KY + 3), sn: new Float64Array(KY + 3), son: 0, iv: 0, hareket: '' };
  dt = kis(dt, 1e-4, .25); const P = rig.root.position, psi = rig.root.rotation.y, U = A.U * (rig.boyS || 1), si = Math.sin(psi), co = Math.cos(psi); let yerde = o.yerde !== false, hazir = o.hazir || 0;
  if (o.vy === undefined) { // başka oyuncu: durum adı konumdan önce ulaşır. Gövde yerden kesilene kadar çöker, yere değene kadar havada sayılır
    if (yerde && !Z.hal || Z.yz === undefined) Z.yz = P.y; const yk = P.y - (o.zemin ? o.zemin(P.x, P.z, P.y) : Z.yz); if (!yerde && Z.hal < 2 && yk < .04 && (Z.bk = (Z.bk || 0) + dt) < .25) { yerde = true; hazir = Math.min(1, Z.bk / .1); } else if (yerde && Z.hal === 2 && yk > .06 && Z.ht < (o.zemin ? 6 : .8)) yerde = false; else if (yerde) Z.bk = 0; }
  let vy = o.vy; if (vy === undefined) { const d = P.y - Z.y; Z.vo += ((Math.abs(d) < 3 ? d / dt : 0) - Z.vo) * (1 - Math.exp(-dt / .03)); vy = Z.vo; } const vOn = Z.vy, yOn = Number.isFinite(Z.y) && Math.abs(P.y - Z.y) < 1 ? Z.y : P.y; Z.y = P.y; Z.vy = vy; Z.son = 0;
  if (!Z.hal && yerde && !(hazir > 0)) { Z.yerde = true; return false; }
  const s = A.s, th = A.yon, ath = Math.abs(th), yeni = T => { if (Z.hal) Z.sn.set(Z.on); else for (let i = 0; i < NK; i++) A.kemik[i].quaternion.toArray(Z.sn, i * 4); if (!Z.hal) { Z.sur = false; _v.copy(A.kemik[0].position).applyQuaternion(PAR).toArray(Z.sn, KY); } Z.gec = 1; Z.gecT = T; };
  const basla = () => { // koşuda tek ayakla, dururken ve yana/geriye iki ayakla
    Z.aile = s > 1 && ath < .7 ? 1 : 0; Z.ad = s < 2.7 ? 'Yuru' : s < 6.2 ? 'Kos' : 'Depar'; Z.ay = A.faz > .42 && A.faz < .92 ? 'S' : 'L'; Z.w[0] = 1; Z.w[1] = Z.w[2] = Z.w[3] = 0; Z.ilkW = true; Z.dus = 0; Z.p = 0; Z.p1 = 0; Z.top = 0; };
  if (Z.hal !== 1 && yerde && hazir > 0) { yeni(s > 1 ? .13 : .085); basla(); Z.hal = 1; }
  if (Z.hal === 1 && yerde && !(hazir > 0)) { Z.hal = 0; return false; } // kalkış iptal
  if (Z.hal !== 2 && !yerde) { const zip = o.vy === undefined ? vy > -1 : vy > 1; if (Z.hal !== 1) { yeni(zip ? .12 : .16); basla(); } Z.hal = 2; Z.art[0].set(0, 0, 0); Z.art[1].set(0, 0, 0); Z.zip = zip; Z.y0 = zip ? yOn : P.y; Z.v0 = o.vy === undefined ? 5.2 : Math.max(.6, Math.sqrt(vy * vy + 2 * G0 * Math.max(0, P.y - Z.y0))); Z.ht = 0; Z.kd = 0; Z.p = zip ? 0 : .5; Z.kf = zip ? 0 : 1; Z.tepe = P.y; Z.iv = 0; Z.tl = 9; }
  if (Z.hal === 2 && yerde) { // değdi
    const vi = Math.max(Z.iv, -vOn, Math.sqrt(2 * G0 * Math.max(0, Z.tepe - P.y))); Z.vi = vi; Z.gid = o.hedef === undefined ? s > 1 : o.hedef > .5; Z.kac = false; const ile = ath < .9; Z.t = 0; let ad; if (vi >= INIS.sert) ad = 'In_Sert'; else if (Z.gid && s > 1 && ile && vi >= 2.2) { ad = 'In_' + (s < 2.7 ? 'Yuru' : s < 6.2 ? 'Kos' : 'Depar') + '_' + Z.ay; A.faz = Z.ay === 'S' ? .03 : .53; } else if (Z.gid) { A.faz = A.faz > .25 && A.faz < .75 ? .53 : .03; ad = vi < INIS.hafif ? 'In_Hafif' : 'In_Normal'; } else ad = vi < INIS.hafif ? 'In_Hafif' : 'In_Normal';
    Z.k = KN[ad]; Z.T = Z.gid ? ad === 'In_Sert' ? .7 : .34 : Z.k.T; Z.gw = 1; yeni(.08); Z.hal = 3; Z.iki = !Z.aile; Z.pinle = true; }

  Q.fill(0); H.fill(0); wT = 0; let w = 1, dy = 0, ayak = 0; // ayak: bilek hedefinin animKare'ye payı
  if (Z.hal < 3) {
    if (!Z.aile) { // iki ayakla: duruş, ileri, yan ve geri kayıtları gerçek gidiş yönüne göre karışır (çapraz = ileri/geri + yan)
      const m = yum(.25, 1.3, s), ile = Math.cos(th), yan = Math.abs(Math.sin(th)), tp = Math.abs(ile) + yan || 1, t = [1 - m, m * Math.max(0, ile) / tp, m * yan / tp, m * Math.max(0, -ile) / tp], h = Z.ilkW ? 1 : 1 - Math.exp(-dt / .09); for (let i = 0; i < 4; i++) Z.w[i] += (t[i] - Z.w[i]) * h; if (yan > .1) Z.yn = th > 0 ? 'S' : 'L'; Z.ilkW = false; }
    const koy = (ek, u, a) => { if (Z.aile) ekle(KN[Z.ad + '_' + Z.ay + ek], u, a); else { ekle(KN['Dur' + ek], u, a * Z.w[0]); ekle(KN['Ileri' + ek], u, a * Z.w[1]); ekle(KN['Yan_' + (Z.yn || 'S') + ek], u, a * Z.w[2]); ekle(KN['Geri' + ek], u, a * Z.w[3]); } };
    if (Z.hal === 1) { koy('_K', yum(.4, 1, hazir) * .5 * (KN.Dur_K.n - 1), 1); ayak = 1; Z.hareket = 'Kalkis'; }
    else { Z.ht += dt; if (o.vy === undefined && Z.ht < .3) { if (Z.zip && Z.ht > .09 && vy < .4 && P.y - Z.y0 < .05) { Z.zip = false; Z.kf = 1; } else if (!Z.zip && vy > 1.5) { Z.zip = true; Z.p = 0; } } /* ağdan gelen gövde: durum adı yükselişten önce ulaşabilir; zıplama sayılır, yükselmiyorsa düşmedir */
      Z.iv = Math.max(Z.iv, -vy); Z.tepe = Math.max(Z.tepe, P.y); if (Z.kf < 1) { Z.kf += kis((vy < 1 && (o.vy !== undefined || Z.ht > .12) ? 1 : kis((P.y - Z.y0) / KALK, 0, 1)) - Z.kf, 0, dt / .06); Z.kd = kis(P.y - Z.y0, 0, KALK); Z.p1 = .5 * (1 - kis(vy / Z.v0, 0, 1)); }
      // yere kalan süre: gidilen yöndeki zemine göre
      let tl = 9; if (o.zemin) { for (let i = 0; i < 2; i++) { const e = i ? Math.min(tl, .6) : Math.max(0, vy) / G0, g = o.zemin(P.x + A.wx * e, P.z + A.wz * e, P.y); const h = Math.max(0, P.y - g); tl = (vy + Math.sqrt(vy * vy + 2 * G0 * h)) / G0; } } else if (vy < 0) tl = Math.max(0, (vy + Math.sqrt(Math.max(0, vy * vy + 2 * G0 * (P.y - Z.y0)))) / G0);
      Z.tl = tl; if (vy > 0) Z.p += kis(.5 * (1 - vy / Z.v0 - Z.p1 * 2) / Math.max(.2, 1 - Z.p1 * 2) - Z.p, 0, dt * 6); else { const h = 1 - .5 * kis(tl / YERSN, 0, 1); Z.p += kis(h - Z.p, -dt * 1.2, dt * 5); } Z.p = kis(Z.p, 0, 1);
      const d = yum(5.4, 8.2, -vy) * yum(.1, .34, tl); Z.dus += (d - Z.dus) * (1 - Math.exp(-dt / .07)); Z.dfaz = (Z.dfaz + dt / KN.Dusme.T) % 1;
      if (Z.kf < 1) { koy('_K', (.5 + .5 * Z.kf) * (KN.Dur_K.n - 1), 1); dy = -Z.kd / U; ayak = P.y - Z.y0 < KALK * 1.2 ? 2 : 0; } else { koy('_U', Z.p * (KN.Dur_U.n - 1), 1 - Z.dus); ekle(KN.Dusme, Z.dfaz * KN.Dusme.n, Z.dus, true); if (Z.zip) dy = -Z.kd / U * (1 - yum(0, .46, Z.p)); }
      Z.hareket = Z.dus > .5 ? 'Dusme' : vy > 1.4 || Z.zip && Z.kf < 1 ? 'Yukselme' : vy > -1.4 ? 'Tepe' : 'Alcalma'; } }
  else { // iniş
    Z.t += dt; const u = kis(Z.t / Z.T, 0, 1), git = s > (o.hedef < .3 ? 2.6 : .6) || o.hedef > .3 || o.comel; /* (115) kol bırakılmışsa kalan az hız gidiş sayılmaz: basan ayak yerinde kalır, gövde üstünde durur */ if (!Z.gid && git) { Z.gid = true; Z.kac = true; } if (Z.kac) { Z.gw *= Math.exp(-dt / .07); }
    ekle(Z.k, u * (Z.k.n - 1), 1); w = (1 - (Z.gid && Z.k.ad !== 'In_Sert' ? yum(.12, 1, u) : yum(.55, 1, u))) * Z.gw; ayak = 3; Z.hareket = Z.k.ad; Z.ayakW = Z.gid ? yum(-.02, .11, Z.t) : yum(.5, 1, u); if (Z.kac) Z.ayakW = Math.max(Z.ayakW, 1 - Z.gw);
    if (u >= 1 || w < .01) { w = 0; if (!Z.hizli || (Z.bit = (Z.bit || 0) + dt) > .1) { Z.hal = 0; Z.kac = false; Z.bit = 0; return true; } } else Z.bit = 0; }

  // duruş: klip → (iniş sonunda) animKare → önceki duruştan geçiş
  const an = Z.on; for (let i = 0; i < NK; i++) { const b = i * 4; L[i].set(Q[b], Q[b + 1], Q[b + 2], Q[b + 3]).normalize(); }
  let hx = H[0] / wT, hy = H[1] / wT + dy, hz = H[2] / wT; const kh = _v.copy(A.kemik[0].position).applyQuaternion(PAR), kx = kh.x, ky = kh.y, kz = kh.z;
  let ank = null; if (ayak === 1 || ayak === 3) { ank = Z.ank ||= [new THREE.Vector3(), new THREE.Vector3()]; const l0 = Z.l0 ||= KEMIK.map(() => new THREE.Quaternion()); for (let i = 0; i < NK; i++) l0[i].copy(L[i]), L[i].copy(A.kemik[i].quaternion); Pz[0].set(kx, ky, kz); fk(0, NK); for (const y of YAN) { ank[y.i].copy(Pz[y.F]); Z.fq ||= [new THREE.Quaternion(), new THREE.Quaternion()]; Z.fq[y.i].copy(G[y.F]); Z.alt ||= [0, 0]; Z.alt[y.i] = taban(y); } for (let i = 0; i < NK; i++) { L[i].copy(l0[i]); if (w < 1) L[i].slerp(A.kemik[i].quaternion, 1 - w); } if (w < 1) { hx += (kx - hx) * (1 - w); hy += (ky - hy) * (1 - w); hz += (kz - hz) * (1 - w); } }
  if (Z.gec > 0) { Z.gec = Math.max(0, Z.gec - dt / Z.gecT); const g = Z.gec * Z.gec * (3 - 2 * Z.gec); if (g > .001) { for (let i = 0; i < NK; i++) L[i].slerp(_q.fromArray(Z.sn, i * 4), g); hx += (Z.sn[KY] - hx) * g; hy += (Z.sn[KY + 1] - hy) * g; hz += (Z.sn[KY + 2] - hz) * g; } }
  Pz[0].set(hx, hy, hz); fk(0, NK);
  // ayaklar
  const yerel = (X, Y, Zz, v) => { const a = (X - P.x) / U, b = (Zz - P.z) / U; return v.set(a * co - b * si, (Y - P.y) / U, a * si + b * co); }, dunya = (v, p) => { p[0] = P.x + (v.x * co + v.z * si) * U; p[1] = P.y + v.y * U; p[2] = P.z + (-v.x * si + v.z * co) * U; };
  const durak = (y, t) => { const e = Math.min(.5, s / 84) / U; return t.set(ST[y.i].x + (A.wx * co - A.wz * si) * e, 0, ST[y.i].z + (A.wx * si + A.wz * co) * e); }; // bekleme duruşunun ayağı + fren yolu
  for (const y of YAN) { const p = Z.pin[y.i], F = Pz[y.F];
    if (ayak === 1) { dunya(ank[y.i], p); p[3] = Z.alt[y.i] < .02 ? 1 : 0; bacak(y, ank[y.i].x, ank[y.i].y, ank[y.i].z); }
    else if (ayak === 2) { if (p[3] === 1) { const t = yerel(p[0], p[1], p[2], new THREE.Vector3()); const e = Math.max(0, F.y - t.y - .06); if (Math.hypot(t.x - F.x, t.z - F.z) < .3) { Z.art[y.i].set(t.x - F.x, t.y + e - F.y, t.z - F.z); bacak(y, t.x, t.y + e, t.z); } } }
    else if (Z.hal === 2 && Z.art[y.i].lengthSq() > 1e-5) { const a = Z.art[y.i].multiplyScalar(Math.exp(-dt / .05)); bacak(y, F.x + a.x, F.y + a.y, F.z + a.z); } // yerden kesilen ayak kayıttaki yerine yumuşak geçer
    else if (ayak === 3) { let h = 0; if (Z.pinle) { if (Z.gid || o.hedef === undefined && s > 1) dunya(F, p); else { const t = durak(y, new THREE.Vector3()); t.y = F.y; dunya(t, p); } p[3] = 2; } if (o.zemin && o.ince !== false) { const g = o.zemin(p[0], p[2], P.y) - P.y; if (Math.abs(g) < .45) h = g / U; } const t = yerel(p[0], p[1], p[2], new THREE.Vector3()), q = Z.ayakW, al = taban(y) - F.y, yy = Math.max(F.y, -al) + h; if (Z.gid) { t.x = F.x; t.z = F.z; } const uz = Math.hypot(ank[y.i].x - t.x, ank[y.i].z - t.z); t.y = yy; t.lerp(ank[y.i], q); if (Z.gid) t.y += .075 * Math.sin(PI * q) * yum(.04, .14, uz); /* yeni adım: ayak sürünmez, kalkıp basar */ const fw = Z.gid ? q : Math.max(q, yum(0, .16, Z.t)); if (fw > 0) { L[y.T].slerp(A.kemik[y.T].quaternion, fw); G[y.F].slerp(Z.fq[y.i], fw); L[y.F].copy(G[y.D]).invert().multiply(G[y.F]); } bacak(y, t.x, t.y, t.z); }
    else if (Z.hal === 2 && vy < 0 && Z.tl < (s > .5 ? .3 : .16) && !(o.hedef > .5)) { const k = 1 - yum(.02, s > .5 ? .3 : .16, Z.tl), t = durak(y, new THREE.Vector3()), al = taban(y), g = o.zemin ? (o.zemin(P.x, P.z, P.y) - P.y) / U : -9; t.lerp(F, 1 - k); bacak(y, t.x, F.y + (al < g && g - al < .3 ? g - al : 0), t.z); } // duracaksa ayaklar gövdenin duracağı yere uzanır
    else if (Z.dus < .5 && Z.tl < .12 || Z.kf >= 1 && Z.p < .2) { const al = taban(y), g = o.zemin ? (o.zemin(P.x + (F.x * co + F.z * si) * U, P.z + (-F.x * si + F.z * co) * U, P.y) - P.y) / U : -9; if (al < g && g - al < .25) bacak(y, F.x, F.y + g - al, F.z); } } // ayak yere değmeden önce zemine girmez
  Z.pinle = false;
  if (Z.hal === 2 && vy > 0 && P.y - Z.y0 < .35) for (const y of YAN) { const al = taban(y), g = (Z.y0 - P.y) / U; if (al < g) bacak(y, Pz[y.F].x, Pz[y.F].y + g - al, Pz[y.F].z); } // iterken ayak ucu yere girmez
  Z.hizli = false; if (Z.sur) { const en = HIZ_EN * dt; for (let i = 1; i < NK; i++) { _q.fromArray(an, i * 4); const a = 2 * Math.acos(Math.min(1, Math.abs(_q.dot(L[i])))); if (a > en) { Z.hizli = true; L[i].copy(_q.slerp(L[i], en / a)); } } fk(0, NK); if (Z.hal === 2 && vy > 0 && P.y - Z.y0 < .35) { let e = 0; for (const y of YAN) e = Math.max(e, (Z.y0 - P.y) / U - taban(y)); if (e > .004) { e = Math.min(e, .12 / U); hy += e; for (const p of Pz) p.y += e; } } } Z.sur = true; // hiçbir eklem insan hızını aşmaz; (115) bacak yetişemezse gövde o kadar yükselir, ayak ucu yere girmez
  for (let i = 0; i < NK; i++) { L[i].toArray(an, i * 4); A.kemik[i].quaternion.copy(L[i]); } an[KY] = hx; an[KY + 1] = hy; an[KY + 2] = hz; A.kemik[0].position.set(hx, hy, hz).applyQuaternion(PARt);
  const B = A.silB; B.el.copy(Pz[I.Right_Hand]).applyMatrix4(A.M); B.gog.compose(Pz[I.UpperChest], G[I.UpperChest], BIR).premultiply(A.M); B.but.compose(Pz[I.Right_UpperLeg], G[I.Right_UpperLeg], BIR).premultiply(A.M); A.hareket = Z.hareket; return true;
}

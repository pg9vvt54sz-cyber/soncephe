// SON CEPHE – hareket klipleri ve seçici (istek 120). Bütün yürüme, koşma, zıplama, eğilme ve sürünme hareketleri gerçek insan kaydından gelir (klip62.js).
// Oyundaki mantıksal adlar (rig.curName: Walk_F, Run_F, Prone_Idle…) aynı kalır: ağ, ses ve isabet kutusu eskisi gibi çalışır; hangi kaydın oynayacağını yalnız burası seçer.
// Oyuncu, takım arkadaşı, rakip ve bot aynı seçiciden geçer. S_ silahlı, B_ silahsız, E_ eğilmiş, Y_/Surun_ yerde, *_Gecis duruştan duruşa.
import * as THREE from './lib/three.module.js';
import { geri97 } from './dalis97.js'; import { ALI69 } from './ali69.js'; 
import { ALI100 } from './ali100.js'; import { ALI110 } from './ali110.js'; import { ALI110Q } from './ali110q.js'; import { A, kayit, ziplaKayit, klipHiz } from './ayar110.js';
import { TIRKLIP } from './aliTirVeri.js'; const TIRAD = /^(Climb_1m|Kenar_Cik|Pencere_Gec)$/;
import { KEMIK } from './kosuklip.js'; import { KLIP } from './klip62.js';
const clamp = (x, a, b) => x < a ? a : x > b ? b : x, coz = s => { const b = atob(s), u = new Uint8Array(b.length); for (let i = 0; i < b.length; i++) u[i] = b.charCodeAt(i); return new Int16Array(u.buffer); };
const ADIM = /^(S_Yuru|S_Kos|S_Depar|B_Yuru|B_Kos|B_Depar|Ali_(Yuru|Kos|Depar|Crouch_Walk)_[FBLR]+\d?)$/, PARMAK = /(Thumb|Index|Middle|Ring|Pinky|Little)/;
// kayıt → klip. fm: parmakların duracağı klip (silahlıda kavrar, silahsızda gevşek)
export function klipKur(ad, c, fm) { const K = c.k, son = c.t ? K - 1 : K, Q = coz(c.q), P = coz(c.p), T = new Float32Array(son + 1); for (let i = 0; i <= son; i++) T[i] = c.s * i / son;
  const tr = KEMIK.map((n, b) => { const v = new Float32Array((son + 1) * 4), g = b * K * 4; for (let i = 0; i <= son; i++) { const a = g + (i % K) * 4, q = i * 4, x = Q[a], y = Q[a + 1], z = Q[a + 2], w = Q[a + 3]; let l = 1 / Math.hypot(x, y, z, w); if (i && v[q - 4] * x + v[q - 3] * y + v[q - 2] * z + v[q - 1] * w < 0) l = -l; v[q] = x * l; v[q + 1] = y * l; v[q + 2] = z * l; v[q + 3] = w * l; } return new THREE.QuaternionKeyframeTrack(n + '.quaternion', T, v); });
  const h = new Float32Array((son + 1) * 3); for (let i = 0; i <= son; i++) for (let e = 0; e < 3; e++) h[i * 3 + e] = P[(i % K) * 3 + e] / 30000; tr.push(new THREE.VectorKeyframeTrack('Hips.position', T, h));
  for (const t of fm?.tracks || []) if (PARMAK.test(t.name) && t.name.endsWith('.quaternion')) { const q = t.values.slice(0, 4); tr.push(new THREE.QuaternionKeyframeTrack(t.name, [0, c.s], [...q, ...q])); }
  for (const n in c.f || {}) tr.push(new THREE.QuaternionKeyframeTrack(n + '.quaternion', [0, c.s], [...c.f[n], ...c.f[n]]));
  const y = new THREE.AnimationClip(ad, c.s, tr); y.userData = { lib: 1, mocap: 1, ev: 0, natZ: c.v, natY: c.y || 0, kapali: true, a62: 1, adim: ADIM.test(ad) ? 1 : 0, yon: c.d === undefined ? undefined : c.d * Math.PI / 180 }; return y; }
// Ali'nin gidiş yönü (a: 0 ileri, + sağ): yana çekilince yana gidiş kaydı oynar ve yüz ileride kalır, ileri çaprazda koşu. Sınırda gidip gelmesin diye eşikler iki yönlüdür. null: olağan seçim
export function aliYon(r, a) { const m = Math.abs(a), y = r.curName === 'Walk_L' || r.curName === 'Walk_R'; if (r.kar !== 'Ali' || r.kolRig || m < (y ? .87 : 1) || m > (y ? 2.36 : 2.2)) return null; return a > 0 ? ['Walk_R', a - Math.PI / 2] : ['Walk_L', a + Math.PI / 2]; }
// mantıksal ad → silahsız (temel) kayıt. Silahlı karşılığını sec62 seçer
const TEMEL = { Walk_F: 'B_Yuru', Run_F: 'B_Kos', Sprint_F: 'B_Depar', Rifle_Sprint: 'S_Depar', Walk_B: 'S_Geri', Walk_L: 'B_Sol', Walk_R: 'B_Sag', Crouch_Idle: 'E_Bekle', Crouch_Walk_F: 'E_Yuru', Prone_Idle: 'Y_Bekle', Prone_Crawl_F: 'Surun_Ileri', Jump_Air: 'B_Zipla' };
// (100) gidiş yönünün sekizde biri: F ileri, L sol, B geri, R sağ ve araları. Sınırda gidip gelmesin diye 6° pay vardır
const YON8 = ['F', 'FL', 'L', 'BL', 'B', 'BR', 'R', 'FR'];
function yon100(r, E, nw) { const p = r.root.position, e = E.y8 ||= { x: p.x, z: p.z, a: 0, b: 1, t: nw, i: 0 }, dx = p.x - e.x, dz = p.z - e.z, l = Math.hypot(dx, dz), dt = Math.min(.1, (nw - e.t) / 1000); e.x = p.x; e.z = p.z; e.t = nw;
  if (l > 1e-4 && l < 1 && dt > 0) { const k = 1 - Math.exp(-dt * 22); if (dt >= .1) { e.a = dx / l; e.b = dz / l; } else { e.a += (dx / l - e.a) * k; e.b += (dz / l - e.b) * k; } } const a = Math.atan2(e.a, e.b) - r.root.rotation.y, f = Math.atan2(Math.sin(a - e.i * Math.PI / 4), Math.cos(a - e.i * Math.PI / 4)); if (Math.abs(f) > Math.PI / 8 + .1) e.i = ((Math.round(a / (Math.PI / 4)) % 8) + 8) % 8; return YON8[e.i]; }
let LK = null;
export function a62Kur(o) { if (!LK) { LK = {}; for (const ad in ALI69) LK[ad] = klipKur(ad, ALI69[ad], o.Idle); for (const ad in ALI100) LK[ad] = klipKur(ad, ALI100[ad], o.Idle); for (const K of [ALI110, ALI110Q]) for (const ad in K) LK[ad] = klipKur(ad, K[ad], o.Idle); /* (110) yeni kayıtlar öncekilerin yanında durur, hangisinin oynayacağını ayar110.js seçer */ for (const ad in TIRKLIP) LK[ad] = klipKur(ad, TIRKLIP[ad]); for (const ad in KLIP) LK[ad] = klipKur(ad, KLIP[ad], ad[0] === 'S' && ad[1] === '_' ? o.Rifle_Hold : o.Idle); } Object.assign(o, LK); for (const n in TEMEL) o[n] = LK[TEMEL[n]]; return o; }

const SINIF = n => n === 'Downed_Crawl' || n.startsWith('Prone') ? 2 : n.startsWith('Crouch') ? 1 : /^(Idle|Rifle_|Pistol_|Fire_|Reload_|Walk_|Run_|Sprint_)/.test(n) ? 0 : -1, YURUR = /^(Walk|Run_|Sprint|Rifle_Sprint|Crouch_Walk|Prone_Crawl|Downed)/, DUR = /^(Rifle_Hold|Fire_Rifle|Reload_Rifle)$/;
const son = { ad: '', hiz: 1, tek: false, fade: 0, bas: 0 }, ver = (ad, hiz = 1, tek = false, fade = 0, bas = 0) => { son.ad = ad; son.hiz = hiz; son.tek = tek; son.fade = fade; son.bas = bas; return son; };
const silahli = r => !!r.weapon && !r.holstered && !r.yok && !r.silahGizli && !r.bmb && !(r.bicakT > 0);
const GEC = { '01': 'Egil_Gecis', '10': 'Kalk_Gecis', '02': 'Yat_Gecis', '12': 'Yat_Gecis', '21': 'Dogrul_Gecis', '20': 'Dogrul_Gecis' }, TERS = { Egil_Gecis: 'Kalk_Gecis', Kalk_Gecis: 'Egil_Gecis', Yat_Gecis: 'Dogrul_Gecis', Dogrul_Gecis: 'Yat_Gecis' }, GHIZ = { Egil_Gecis: 1.1, Kalk_Gecis: 1.1, Yat_Gecis: 1.2, Dogrul_Gecis: 1.25 };
// duruş değişince araya giren gerçek geçiş kaydı. Yarıda vazgeçilirse karşı hareket kaldığı yükseklikten başlar
function gecis(r, E, s, yur, nw) { const o = E.s; if (E.g) { const a = r.actions[E.g], d = r.clips[E.g].duration, u = r.cur === a ? a.time / d : 0;
    if (s !== E.h) { const t = TERS[E.g]; if (s >= 0 && (s === 2) !== (E.h === 2) && GEC['' + E.h + s] === t) { E.g = t; E.h = s; E.t0 = nw; return ver(t, GHIZ[t], true, .10, clamp(1 - u, 0, .9)); } if (E.h === 2 || s < 0 || s === 2) E.g = null; else E.h = s; }
    if (E.g) { const kos = yur && s === 0, bit = u > .97 || nw - E.t0 > d * 1000 / GHIZ[E.g] + 260 || yur && E.g !== 'Yat_Gecis' && u > (E.g === 'Dogrul_Gecis' ? .62 : 0) || yur && E.g === 'Yat_Gecis' && u > .85; if (!bit) { E.s = s; return ver(E.g, GHIZ[E.g] * (kos ? 1.45 : 1), true, .12); }
      const ilk = E.g; E.g = null; E.s = s; if (ilk === 'Dogrul_Gecis' && s === 0 && !yur) { E.g = 'Kalk_Gecis'; E.h = 0; E.t0 = nw; return ver('Kalk_Gecis', GHIZ.Kalk_Gecis, true, .10); } return null; } }
  if (s < 0 || o === undefined || o < 0 || o === s) { E.s = s; return null; } const g = GEC['' + o + s]; E.s = s; if (yur && s !== 2 && o !== 2) return null; E.g = g; E.h = s; E.t0 = nw; return ver(g, GHIZ[g], true, o === 0 && s === 2 ? .2 : .12); }
// n: istenen hareket, hiz: istenen oynatma hızı → oynatılacak kayıt ya da null (kütüphanedeki klip aynen oynar)
export function sec62(r, n, hiz) { if (!r.clips.S_Yuru) return null; if (r.oniz && r.clips[r.oniz]) return ver(r.oniz, klipHiz(r.oniz), false, .15); /* (110) yönetim panelinde önizleme */ const E = r.a62 ||= { s: undefined, g: null, h: 0, t0: 0, z: '', kos: false, dep: false, f: 1, x: 0, zz: 0, geri: false }; if (r.carry === 'lobi' || r.hv) { E.s = undefined; E.g = null; return r.hv && n === 'Jump_Air' ? ver('B_Zipla', 0, false, 0, .45) : null; } /* havada gövdeyi hareket.js tutar */ const sl = silahli(r), yur = YURUR.test(n), nw = performance.now();
  if (r.aliT?.on && r.kar === 'Ali' && !r.kolRig && TIRAD.test(n)) { E.s = -1; E.g = null; E.z = ''; return ver(r.aliT.klip, 0, true, .1); } // (71) tırmanma: aliTirman.js
  const ali = r.kar === 'Ali' && !r.kolRig;
  if (ali && (n === 'Jump_Air' || n === 'Jump_Land' || n === 'Roll')) { const s = r.clips, c = r.cur, ad = c?.getClip().name, tz = /^Ali_(Kos)?Zipla\d?$/.test(ad); E.s = -1; E.g = null; E.z = '';
    if (n === 'Roll') return ver('Ali_Yuvarlan', 1.35 * klipHiz('Ali_Yuvarlan'), true, .06);
    // Yer değiştirmeyi fizik yapar. Kayıt uçuş süresine yayılır; düşüş ondan uzun sürerse düşüş kaydı döner.
    if (n === 'Jump_Air') { if (ad === 'Ali_Dus' || tz && c.time >= c.getClip().duration - .02 && (E.hv ||= nw) + 140 < nw) return ver('Ali_Dus', klipHiz('Ali_Dus'), false, .22);
      if (!tz) { E.hv = 0; E.kz = (r.aliHiz ?? r.sl?.v ?? 0) > 2.4; } const k = tz ? ad : ziplaKayit(s, E.kz ? 'Ali_KosZipla' : 'Ali_Zipla', sl); return ver(k, s[k].duration / (r.aliUcus || 2 * 5.2 / 14) * klipHiz(k), true, A.gZipla); }
    const b = E.kz && (r.aliHiz ?? r.sl?.v ?? 0) > 1.6 ? 'Ali_KosInis' : 'Ali_Inis', k = /^Ali_(Kos)?Inis\d?$/.test(ad) ? ad : ziplaKayit(s, b, sl); return ver(k, (/KosInis/.test(k) ? 1.1 : 1.3) * klipHiz(k), true, A.gInis); }
  if (n === 'Jump_Air') { if (!E.z || r.curName !== 'Jump_Air') E.z = (r.sl?.v || 0) > 2.4 && !/Hold|Idle|Aim/.test(r.curName || '') ? 'B_KosZipla' : sl ? 'S_Zipla' : 'B_Zipla'; E.s = -1; E.g = null; return ver(E.z, 1.05, true, .10); } E.z = '';
  // (100) Ali: her gidiş sekiz yönlü kayıttan (depar beş yön). Yön, gövdenin baktığı yer ile yer değiştirmenin arasındaki açıdır; kalan küçük farkı salin.js çevirir.
  if (ali) { const v = r.aliHiz ?? (Math.abs(hiz) * r.natSpeed(n) || r.sl?.v || 0), git = (k, y) => { let ad = r.clips['Ali_' + k + '_' + y] ? kayit(r.clips, k, y, sl) : kayit(r.clips, 'Kos', y, sl); const o = E.gt; E.gt = k + sl; E.g = null; E.s = undefined; return ver(ad, clamp(v / (r.natSpeed(ad) || 1), .25, 3) * klipHiz(ad), false, o === k + sl && r.cur && /_[FBLR]+\d?$/.test(r.cur.getClip().name) ? A.gYon : 0); };
    if (n === 'Idle' && !sl) { E.g = null; E.s = undefined; return ver('Ali_Bekle', klipHiz('Ali_Bekle')); }
    if (DUR.test(n) && sl && !r.pistol) { E.g = null; E.s = undefined; return ver('Ali_SBekle', .8 * klipHiz('Ali_SBekle')); } // ayakta silahlı: nişan ve ateşte canlı (donuk65.js)
    if (n === 'Crouch_Idle') { E.g = null; E.s = undefined; const c = sl ? 'Ali_Crouch_IdleS' : 'Ali_Crouch_Idle'; return ver(c, klipHiz(c)); }
    if (n.startsWith('Crouch_Walk')) { E.cb = v > (E.cb ? 1.9 : 2.2) ? 1 : 0; return git(E.cb ? 'Kos' : 'Crouch_Walk', yon100(r, E, nw)); }
    if (/^(Walk_[FBLR]|Run_[FB]|Sprint_F|Rifle_Sprint)$/.test(n)) { const nk = r.natSpeed('Ali_Kos_F'); E.kos = v > nk * (E.kos ? .45 : .51); E.dep = v > nk * (E.dep ? 1.15 : 1.18); return git(E.dep ? 'Depar' : E.kos ? 'Kos' : 'Yuru', yon100(r, E, nw)); }
    if (n === 'Prone_Crawl_F' || n === 'Prone_Idle') { const ad = 'Ali_' + n; E.g = null; E.s = undefined; if (!ALI69[ad].v) return ver(ad, klipHiz(ad));
      let g = r.aliGeri; if (g === undefined) { // (80) rakip ve takım arkadaşı: geri sürünme yer değiştirmeden anlaşılır, ağa ek veri gitmez
        const p = r.root.position, dx = p.x - E.x, dz = p.z - E.zz, l = Math.hypot(dx, dz), y = r.root.rotation.y + (r.legYaw || 0); E.x = p.x; E.zz = p.z; if (l > 1e-4 && l < .5) E.f += clamp((dx * Math.sin(y) + dz * Math.cos(y)) / l - E.f, -.16, .16); g = E.geri = E.f < (E.geri ? -.28 : -.5); }
      return ver(ad, ((g ?? hiz < 0) ? -1 : 1) * v / (r.natSpeed(ad) || 1) * klipHiz(ad)); } }
  const g = gecis(r, E, SINIF(n), yur, nw); if (g) return g;
  if (n.startsWith('Crouch_Walk') && !r.kolRig) { // (99) çömelerek hızlı gidiş: adım yürüyüş ve koşu kaydından, kalça çömelik yükseklikte (comel99.js)
    const v = Math.abs(hiz) * r.natSpeed(n), b = hiz < 0 || n === 'Crouch_Walk_B'; E.cb = v < (E.cb ? 1.5 : 1.8) ? 0 : v < (E.cb === 2 ? 2.6 : 3) ? 1 : 2; const g = E.cb ? b ? v > 2 && r.clips.Run_B ? 'Run_B' : 'S_Geri' : (sl ? 'S_' : 'B_') + (E.cb === 2 ? 'Kos' : 'Yuru') : null;
    if (g && r.clips[g]) return ver(g, v / (r.natSpeed(g) || 1)); if (b) return ver('E_Yuru', -v / (r.natSpeed('E_Yuru') || 1)); }
  if ((n === 'Swim_F' || n === 'Downed_Crawl' || n === 'Yarali_Yuru') && geri97(r)) return ver(n, -Math.abs(hiz) * (n === 'Swim_F' ? .8 : 1)); // (97) geri yüzme, yaralıyken geri gitme
  if (n === 'Prone_Crawl_F') { // gidiş yönü yer değiştirmeden okunur: uzaktaki oyuncuda da ağa ek veri gitmez
    const p = r.root.position, dx = p.x - E.x, dz = p.z - E.zz, l = Math.hypot(dx, dz); E.x = p.x; E.zz = p.z; if (l > 1e-4 && l < .5) { const y = r.root.rotation.y; E.f += clamp((dx * Math.sin(y) + dz * Math.cos(y)) / l - E.f, -.16, .16); } E.geri = r.geri97 !== undefined ? r.geri97 : E.f < (E.geri ? .1 : -.35); return ver(E.geri ? 'Surun_Geri' : 'Surun_Ileri', clamp(Math.abs(hiz), .6, 1.7)); }
  E.x = r.root.position.x; E.zz = r.root.position.z;
  if (DUR.test(n)) return sl && !r.pistol ? ver('S_Bekle', n === 'Rifle_Hold' ? .6 : .4) : null;
  if (n !== 'Walk_F' && n !== 'Run_F' && n !== 'Sprint_F' && n !== 'Rifle_Sprint') { if (sl && (n === 'Walk_L' || n === 'Walk_R')) { const k = n === 'Walk_L' ? 'S_Sol' : 'S_Sag'; return ver(k, hiz * r.natSpeed(n) / r.natSpeed(k)); } return null; }
  // ileri gidiş: kayıt gerçek hıza göre seçilir, ayak kaymaz
  const v = Math.abs(hiz) * r.natSpeed(n), P = sl ? 'S_' : 'B_', ny = r.natSpeed(P + 'Yuru'), nk = r.natSpeed(P + 'Kos'), nd = r.natSpeed(P + 'Depar'); E.kos = v > ny * (E.kos ? 1.35 : 1.5); E.dep = E.kos && v > nk + (nd - nk) * (E.dep ? .35 : .6); const k = P + (E.dep ? 'Depar' : E.kos ? 'Kos' : 'Yuru'); return ver(k, clamp(v / r.natSpeed(k), .25, 3) * Math.sign(hiz || 1)); }
// yatış/kalkış geçişinde gövdenin ne kadar yatık olduğu (0–1), geçiş yoksa −1; tutuş ve gövde katmanları ağırlıklarını buna bağlar (göğüs ve baş tek karede dönmez)
// Ali silahsız koşarken kollar ve eller de kayıttan gelir. (130) Silah eldeyken, dururken olduğu gibi iki el silahtadır: olağan tutuş çalışır, kayıttan yalnız bacak ve gövde gelir
export const serbest62 = r => !silahli(r) && r.kar === 'Ali' && !r.kolRig && !!r.cur && /^Ali_(Bekle|(Yuru|Kos|Depar)_\w+|(Kos)?(Zipla|Inis)\d?|Dus|Atla|Cik|Tirman|Crouch_\w+|Prone_\w+)$/.test(r.cur.getClip().name) && !r.nisanda && !(r.T?.rl >= 0) && !r.bmb && !r.yum;
export function yatik62(r) { const g = r.a62?.g; if (g !== 'Yat_Gecis' && g !== 'Dogrul_Gecis' || !r.actions || r.cur !== r.actions[g]) return -1; const u = r.cur.time / r.cur.getClip().duration, t = clamp((u - .12) / .70, 0, 1), k = t * t * (3 - 2 * t); return g === 'Yat_Gecis' ? k : 1 - k; }
export function durus62(r, klip) { const y = yatik62(r); return y < 0 ? klip : y > .5 ? 'Prone_Idle' : r.cur.time > r.cur.getClip().duration * .97 ? klip : 'Crouch_Idle'; }

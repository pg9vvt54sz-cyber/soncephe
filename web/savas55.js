// SON CEPHE – sürüm 54: Çanakkale'de asker gibi hareket. Hareketler gerçek kayıttır (savasklip55.js); burada yalnız hangi kaydın oynayacağı seçilir,
// üstüne küçük ve yumuşak katmanlar eklenir: mermi/patlama irkilmesi, siperde dizleri kırma, etrafı kollayan baş. Yalnız görünüştür: hız, nişan, ateş ve isabet kutusu değişmez.
// Klibin mantıksal adı (rig.curName) aynı kalır: ağ, ses ve isabet eskisi gibi çalışır. Başka haritada SV.acik kapalıdır, hiçbir satır iş yapmaz.
import * as THREE from './lib/three.module.js';
import { KEMIK } from './kosuklip.js'; import { KLIP } from './savasklip55.js'; import { SAVAS } from './kavrama.js';
const clamp = (x, a, b) => x < a ? a : x > b ? b : x, coz = s => { const b = atob(s), u = new Uint8Array(b.length); for (let i = 0; i < b.length; i++) u[i] = b.charCodeAt(i); return new Int16Array(u.buffer); };
export const MERDIVEN = 'Merdiven_Tirman';
let LK = null;
export function savas55Kur(o) { const PM = (o.Rifle_Hold?.tracks || []).filter(t => /(Thumb|Index|Middle|Ring|Pinky|Little)/.test(t.name) && t.name.endsWith('.quaternion')); // kütüphaneye savaş kliplerini ekler (bir kez açılır)
  if (!LK) { LK = {}; for (const ad in KLIP) { const c = KLIP[ad], K = c.k, Q = coz(c.q), P = coz(c.p), T = new Float32Array(K + 1); for (let i = 0; i <= K; i++) T[i] = c.s * i / K;
    const tr = KEMIK.map((n, b) => { const v = new Float32Array((K + 1) * 4), g = b * K * 4; for (let i = 0; i <= K; i++) { const a = g + (i % K) * 4, q = i * 4, x = Q[a], y = Q[a + 1], z = Q[a + 2], w = Q[a + 3]; let l = 1 / Math.hypot(x, y, z, w); if (i && v[q - 4] * x + v[q - 3] * y + v[q - 2] * z + v[q - 1] * w < 0) l = -l; v[q] = x * l; v[q + 1] = y * l; v[q + 2] = z * l; v[q + 3] = w * l; } return new THREE.QuaternionKeyframeTrack(n + '.quaternion', T, v); });
    const h = new Float32Array((K + 1) * 3); for (let i = 0; i <= K; i++) for (let e = 0; e < 3; e++) h[i * 3 + e] = P[(i % K) * 3 + e] / 30000; tr.push(new THREE.VectorKeyframeTrack('Hips.position', T, h));
    for (const t of PM) { const q = t.values.slice(0, 4); tr.push(new THREE.QuaternionKeyframeTrack(t.name, [0, c.s], [...q, ...q])); } /* parmaklar kavrar durumda */ const y = new THREE.AnimationClip(ad, c.s, tr); y.userData = { lib: 1, mocap: 1, ev: 0, natZ: c.v, natY: c.y || 0, kapali: true }; LK[ad] = y; } }
  for (const ad in LK) o[ad] ||= LK[ad]; return o; }
// merdivende oynatma hızı: vy (m/sn, inerken eksi) → el ve ayak basamakta kayar gibi durmaz
export function merdivenHiz(rig, vy) { const c = rig.clips[MERDIVEN]; if (!c) return 1; if (!rig.hs) rig.natSpeed('Run_F'); return clamp(vy / (c.userData.natY * (rig.hs || 1)), -3.2, 3.2); }
const DUR = { Rifle_Hold: 1, Fire_Rifle: 1, Reload_Rifle: 1 }, GIT = { Walk_F: 'Savas_Yuru', Run_F: 'Savas_Kos', Rifle_Sprint: 'Savas_Depar' }, son = { ad: '', hiz: 1 };
export const SV = { acik: false, siperde: null, L: null };
// n: istenen klip, hız: istenen oynatma hızı → { ad, hiz } ya da null (eski klip)
SV.sec = (r, n, hiz) => { if (!SV.acik || !r.weapon || r.holstered || r.yok || r.carry === 'lobi' || r.bmb) return null;
  if (DUR[n]) { if (r.pistol || !r.clips.Savas_Bekle) return null; son.ad = 'Savas_Bekle'; son.hiz = n === 'Rifle_Hold' ? .62 : .4; return son; }
  const g = GIT[n]; if (!g || !r.clips[g] || !(hiz > 0)) return null; const v = hiz * r.natSpeed(n); let k = g; if (n === 'Run_F') { r.svH = v > (r.svH ? 4.4 : 4.7); if (r.svH) k = 'Savas_Depar'; } // hızlı koşuda uzun adım
  son.ad = k; son.hiz = clamp(v / r.natSpeed(k), .3, 3); return son; };
// ---- katmanlar
const st = r => r.sv ||= { irk: 0, hed: 0, bekle: 0, cok: 0, t: Math.random() * 60, eg: 0, bas: 0, don: 0, sip: false, sT: Math.random() };
function irkil(u, g) { const r = u.rig; if (!r?.T || !u.alive || u.downed || u.vehicle || u.stance === 2) return; const s = st(r); if (s.bekle > 0) return; s.hed = Math.max(s.hed, g); s.bekle = .9 + Math.random() * .5; }
const _d = new THREE.Vector3(), _e = new THREE.Vector3();
SV.mermi = (a, b) => { if (!SV.acik || !SV.L) return; const L = SV.L; _d.subVectors(b, a); const l = _d.length(); if (l < 3) return; _d.divideScalar(l); for (let i = -1; i < L.bots.length; i++) { const u = i < 0 ? L.oyuncu() : L.bots[i]; if (!u?.alive || !u.pos) continue; _e.copy(u.pos).sub(a); _e.y += 1.3; const t = _e.dot(_d); if (t < 3 || t > l + 1.5) continue; if (_e.addScaledVector(_d, -t).lengthSq() < 2.6) irkil(u, .75); } };
SV.patla = p => { if (!SV.acik || !SV.L) return; const L = SV.L; for (let i = -1; i < L.bots.length; i++) { const u = i < 0 ? L.oyuncu() : L.bots[i]; if (!u?.pos) continue; const d = u.pos.distanceTo(p); if (d < 26) irkil(u, clamp(1.25 - d / 30, .4, 1)); } };
// karıştırıcıdan ÖNCE: siperde ya da irkilince ayakta duran gövde dizlerini kırıp alçalır (Savas_Siper)
SV.once = (r, dt) => { const s = r.sv; if (!SV.acik) { if (s?.act) { s.act.stop(); r.sv = null; } return; } if (r.curName === MERDIVEN) { const S = st(r), y = r.root.position.y, d = S.y === undefined || !(dt > 0) ? 0 : clamp((y - S.y) / dt, -4, 4); S.y = y; S.vy = (S.vy || 0) + (d - (S.vy || 0)) * (1 - Math.exp(-dt * 14)); if (r.cur) r.cur.timeScale = Math.abs(S.vy) < .03 ? 0 : merdivenHiz(r, S.vy); return; } /* tırmanma adımı gerçek yükselmeye uyar (herkeste) */ if (!r.weapon) return; const S = st(r); S.y = undefined; S.t += dt; S.bekle -= dt; S.irk += (S.hed - S.irk) * (1 - Math.exp(-dt * (S.hed > S.irk ? 16 : 4.2))); if (S.irk > S.hed * .92) S.hed = 0;
  if ((S.sT -= dt) < 0) { S.sT = .4; const p = r.root.position; S.sip = !!SV.siperde?.(p.x, p.z, p.y + .1); }
  const dur = r.cur && r.cur === r.actions.Savas_Bekle, h = dur ? Math.min(.8, (S.sip ? .42 : 0) + S.irk * .6) : 0; S.cok += (h - S.cok) * (1 - Math.exp(-dt * 7));
  if (S.cok > .012 && r.clips.Savas_Siper) { const c = S.act ||= r.act('Savas_Siper'); if (!S.biz) { c.reset(); c.setLoop(THREE.LoopRepeat, Infinity); c.play(); S.biz = true; } c.enabled = true; c.timeScale = 0; c.time = r.actions.Savas_Bekle.time; c.setEffectiveWeight(S.cok / (1 - S.cok) * Math.max(.02, r.actions.Savas_Bekle.getEffectiveWeight())); } // aynı kaydın dizleri daha kırık hâli, aynı evrede: ayaklar yerinden oynamaz
  else if (S.biz) { S.biz = false; S.act.stop(); } };
// tutuştan (kavrama.js) okunur: eg ek öne eğim, bas başın eğimi, don başın sağa sola bakışı
SAVAS.kare = (r, klip, dt, nis) => { if (!SV.acik || !r.weapon || r.carry === 'lobi') return null; const S = st(r), k = 1 - Math.exp(-Math.min(dt, .25) * 8), dur = DUR[klip] && !nis, i = S.irk * (nis ? .3 : 1); S.eg = i * .30 + (DUR[klip] ? (S.sip && !nis ? .10 : .05) : klip === 'Walk_F' ? .10 : klip === 'Run_F' ? .20 : 0); S.bas = i * .42;
  const t = S.t, w = dur ? Math.sin(t * .43) + .55 * Math.sin(t * 1.03 + 1.7) : klip === 'Walk_F' && !nis ? .45 * Math.sin(t * .8) : 0; S.don += ((r.kendi ? 0 : .30 * w) - S.don) * k; S.nefes = Math.sin(t * 1.75) * (dur ? .012 : .006); return S; };
// silahın duruşu: yürürken namlu aşağı-sola hazır (low ready), koşarken gövdeye çapraz (port arms); nişanda omuzda (değişmez)
SAVAS.capraz = (r, klip, nis) => SV.acik && klip === 'Run_F' && !nis && !r.pistol && !!r.weapon && !r.holstered && Math.abs(r.legYaw || 0) < .9;
const YOK = { tabanca: 1, bicak: 1, bomba: 1 }, HAZ = new WeakMap();
SAVAS.poz = (r, mod, Pf, klip, tur) => { if (!SV.acik || YOK[tur] || mod !== 'hazir' && mod !== 'kos') return Pf[mod]; let o = HAZ.get(Pf); if (!o) { const h = Pf.hazir, k = Pf.kos; HAZ.set(Pf, o = { dur: [h[0], h[1] - .015, h[2], h[3] + .10, h[4] + .10, h[5]], yur: [h[0] - .005, h[1] - .035, h[2], h[3] + .24, h[4] + .20, h[5] - .04], kos: [k[0], k[1] - .01, k[2], k[3] + .05, k[4] + .04, k[5]] }); } return mod === 'kos' ? o.kos : DUR[klip] ? o.dur : o.yur; };

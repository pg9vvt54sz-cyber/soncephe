// SON CEPHE – elindeki silahı inceleme (bütün karakterlerde, 3. ve 1. şahısta aynı kayıt). Hareket gerçek insan kaydından gelir (anim51klip.js “Silah_Incele”): sağ elin göğse göre dönüşü ve
// yer değişimi silaha uygulanır, iki el silahın kendi tutma yerlerinde kalır (aliSilah.js). Durum adı “Silah_Incele” olduğu sürece oynar; kendi oyuncunda çarktan ya da yuvaya basılı tutarak, ötekilerde ağdan gelen addan başlar.
import * as THREE from './lib/three.module.js';
import { KEMIK, SABIT } from './aliKlip.js';
import { klip51Kur } from './anim51klip.js';
export const INC_AD = 'Silah_Incele', INC_SURE = 3.2;
const v3 = () => new THREE.Vector3(), q4 = () => new THREE.Quaternion(), kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
// silah göğse çekilir, namlu yukarı ve sola: [x, y, z, namlu aşağı, sola, yatış, sol elin payı, göğsün dönüşü] (aliSilah.js duruşlarıyla aynı düzen)
export const INC_DUR = [.0, -.06, .085, -.10, .42, -.06, 1, .22];
let E = null;
// kök uzayında (+Z ileri) eğri: { N, q: dönüş, p: yer (iskelet birimi) }; ilk isteyişte bir kez kurulur
export function inceEgri() { if (E) return E; const c = klip51Kur({}, [INC_AD])[INC_AD], T = Object.fromEntries(c.tracks.map(t => [t.name, t.values])), NK = KEMIK.length, UST = KEMIK.map(k => SABIT.ust[k] ? KEMIK.indexOf(SABIT.ust[k]) : -1), G = KEMIK.map(q4), P = KEMIK.map(v3), EL = KEMIK.indexOf('Right_Hand'), UC = KEMIK.indexOf('UpperChest'), n = T['Hips.position'].length / 3, N = 40, q = [], p = [], a = q4(), b = q4(), PAR = SABIT.par ? q4().fromArray(SABIT.par) : q4();
  for (let i = 0; i <= N; i++) { const x = Math.min(i / N, .9999) * (n - 1), k = x | 0, f = x - k; for (let j = 0; j < NK; j++) { const t = T[KEMIK[j] + '.quaternion']; a.fromArray(t, k * 4); b.fromArray(t, Math.min(n - 1, k + 1) * 4); a.slerp(b, f).normalize(); const u = UST[j]; if (u < 0) { G[j].copy(PAR).multiply(a); continue; } G[j].copy(G[u]).multiply(a); P[j].fromArray(SABIT.ofs[KEMIK[j]] || [0, 0, 0]).applyQuaternion(G[u]).add(P[u]); } q.push(G[EL].clone()); p.push(P[EL].clone().sub(P[UC])); }
  const q0 = q[6].clone().invert(), p0 = p[6].clone(); for (let i = 0; i <= N; i++) { q[i].multiply(q0); p[i].sub(p0); } return E = { N, D: INC_SURE, q, p }; }
// her kare: { w: katman payı, q: silahın dönüşü (kök uzayı), p: yer değişimi (m) } ya da null
const _e = new THREE.Euler(), _q = q4(), C = { w: 0, q: q4(), p: v3() };
export function inceAn(rig, dt, izin = true) { const ad = izin && rig.curName === INC_AD; let S = rig.inc; if (!S) { if (!ad) return null; S = rig.inc = { t: 0, w: 0, on: true }; } if (ad && !S.on) { S.t = 0; S.on = true; } if (!ad) S.on = false; S.t += dt;
  const h = S.on ? Math.min(yum(0, .3, S.t), 1 - yum(INC_SURE - .4, INC_SURE - .05, S.t)) : 0; S.w += (h - S.w) * (1 - Math.exp(-dt * (S.on ? 14 : 16))); if (S.w < .003) { if (!S.on) rig.inc = null; return null; }
  const g = inceEgri(), x = kis(S.t / g.D, 0, .9999) * g.N, i = x | 0, f = x - i, yan = yum(.40, .58, S.t / g.D); C.w = S.w; C.q.copy(g.q[i]).slerp(g.q[i + 1], f).multiply(_q.setFromEuler(_e.set(-(.16 + .05 * yan), .30 - .62 * yan, -(.42 - .95 * yan), 'YXZ'))); C.p.copy(g.p[i]).lerp(g.p[i + 1], f); return C; }

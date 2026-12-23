// SON CEPHE – yumruk: sağ (Punch_Cross) ve sol (Punch_Jab) gerçek hareket kaydı (yumrukklip.js), yürüyüş/koşu klibinin üstüne üst gövdeden bindirilir.
// Dururken ayak hareketi de kayıttan gelir; koşarken bacaklar kendi klibinde kalır. Oyuncu, takım arkadaşı ve rakipte aynı kod çalışır (kavrama.js tutus içinden).
import * as THREE from './lib/three.module.js';
import { yumrukVeri } from './yumrukklip.js';
const Q4 = THREE.Quaternion, V3 = THREE.Vector3, clamp = (x, a, b) => x < a ? a : x > b ? b : x, ss = (a, b, x) => { x = clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
// a–b: kaydın kullanılan aralığı (oran), an: kolun en uzun olduğu an (vuruş süresine oran), T: süre (sn). Hasar ve hız sınırı sunucuda: mac.js vur() "yumruk"
export const YUM = { sag: { ad: 'Punch_Cross', a: .02, b: .92, T: .56, an: .26 }, sol: { ad: 'Punch_Jab', a: .02, b: .92, T: .52, an: .25 }, erim: 1.75, hasar: 22 };
const VERI = {}, veri = k => VERI[k] ||= yumrukVeri(YUM[k].ad);
const BACAK = /UpperLeg|LowerLeg|Foot|Toes/, _q = new Q4(), _a = new Q4(), _b = new Q4(), _c = new Q4(), _d = new Q4(), _p = new V3();
// u: 0–1 → kayıttaki kare
const oku = (v, n, x, o) => { const i = Math.min(n - 2, x | 0), f = x - i; _a.fromArray(v, i * 4); _b.fromArray(v, i * 4 + 4); return o.slerpQuaternions(_a, _b, f); };
const ornek = (V, x, O, x2, gc, k, o) => { oku(V.q[k], V.n, x, o); if (O) { oku(O.q[k], O.n, x2, _c); o.slerp(_c, gc); } return o; };
const kare = (k, u) => { const c = YUM[k], V = veri(k); return clamp(c.a + (c.b - c.a) * u, 0, 1) * (V.n - 1); };
const kalca = (V, x, o) => { const i = Math.min(V.n - 2, x | 0), f = x - i, P = V.p; return o.set(P[i * 3] + (P[i * 3 + 3] - P[i * 3]) * f, P[i * 3 + 1] + (P[i * 3 + 4] - P[i * 3 + 1]) * f, P[i * 3 + 2] + (P[i * 3 + 5] - P[i * 3 + 2]) * f); };

// yumruğu başlat (kendisi, arkadaş, rakip). Önceki yumruk bitmeden gelirse aradaki poz ondan yumuşakça akar
export function vur(rig, k) { const o = rig.yum; rig.yum = { k, t: 0, T: YUM[k].T, on: o && o.t < 1 && o.t > .2 ? { k: o.k, t: o.t } : null, l: o ? o.l : null }; rig.bicakT = 0; }
export const suruyor = rig => !!rig.yum;
// yumruk sıkılı: kayıttaki parmaklar yarı açık kalıyor; dinlenme pozundan kayda doğru bükülme biraz ileri götürülür (sabit poz, bir kez hesaplanır)
const SIK = new Map(); function sikili(rig) { let m = SIK.get(rig.kar); if (m) return m; SIK.set(rig.kar, m = {}); const V = veri('sag').f, L = veri('sol').f; for (const y of ['Right', 'Left']) { const A = rig.T?.el?.[y]; if (!A) { SIK.delete(rig.kar); return null; } A.g.forEach((b, i) => { const f = b && (y === 'Right' ? V[b.name] || L[b.name] : L[b.name] || V[b.name]); if (!f) return; const q = new Q4().fromArray(f), d = A.g0[i].clone().invert().multiply(q); if (d.w < 0) d.set(-d.x, -d.y, -d.z, -d.w); const a = 2 * Math.acos(clamp(d.w, -1, 1)), s = Math.sin(a / 2) || 1, c = Math.min(i < 3 ? 1.1 : 1.9, a * FP.sik[i < 3 ? 0 : 1 + i % 3]); m[b.name] = A.g0[i].clone().multiply(new Q4().setFromAxisAngle(new V3(d.x / s, d.y / s, d.z / s), c)); }); } return m; }
function sik(rig, w) { const m = sikili(rig); if (m) for (const k in m) { const b = rig.bones[k]; if (b) b.quaternion.slerp(m[k], w); } }
// her karede, animasyon pozu okunduktan sonra ve silah/kol hesabından önce. klip: alttaki hareket
export function uygula(rig, klip, dt) { const y = rig.yum; if (!y) return false; y.t += dt / y.T; if (y.t >= 1) { rig.yum = null; return false; }
  const u = y.t, w = (y.on ? 1 : ss(0, .14, u)) * (1 - ss(.72, 1, u)), gc = y.on ? 1 - ss(0, .2, u) : 0, dur = /^(Idle|Rifle_Hold|Pistol_Hold)$/.test(klip) ? 1 : 0, eg = klip.startsWith('Crouch') ? .82 : .72; y.l = y.l == null ? dur : y.l + (dur - y.l) * (1 - Math.exp(-dt * 12));
  const V = veri(y.k), x = kare(y.k, u), O = gc > 0 ? veri(y.on.k) : null, x2 = O ? kare(y.on.k, Math.min(1, y.on.t + u * .3)) : 0, B = rig.bones;
  for (const k in V.q) { const b = B[k]; if (!b) continue; const s = k === 'Hips' || BACAK.test(k) ? w * y.l : w; if (s < .003 || k === 'Spine') continue; ornek(V, x, O, x2, gc, k, _q); b.quaternion.slerp(_q, s); }
  // koşarken ve çömelikken kalça kendi klibinde öne eğiktir: gövde yine kayıttaki doğrultuya kalkar, yumruk yere değil karşıya gider
  if (B.Spine && V.q.Spine) { ornek(V, x, O, x2, gc, 'Spine', _q); if (y.l < .999 && B.Hips && V.q.Hips) { ornek(V, x, O, x2, gc, 'Hips', _d); _d.multiply(_q).premultiply(_b.copy(B.Hips.quaternion).invert()); _q.slerp(_d, eg * (1 - y.l)); } B.Spine.quaternion.slerp(_q, w); }
  sik(rig, w);
  if (B.Hips && y.l > .01) { const h = B.Hips.position, s = rig.yumH ||= { y: new V3(9, 9, 9), a: new V3() }; if (!h.equals(s.y)) s.a.copy(h); h.lerpVectors(s.a, kalca(V, x, _p), w * y.l); s.y.copy(h); }
  return true; }
// birinci şahıs: aynı kayıt, kamera başın içinde; yalnız ön kollar çizilir. st: { k, t, g (gard ağırlığı 0–1), sn, yur, kos, faz }
export function fpp(r, st) { const k = st.k || 'sol', V = veri(k), x = kare(k, st.k ? st.t : 0), B = r.bones; for (const n in V.q) if (B[n]) oku(V.q[n], V.n, x, B[n].quaternion); 
  if (st.on && st.t < .2) { const O = veri(st.on.k), x2 = kare(st.on.k, Math.min(1, st.on.t + st.t * .3)), g = 1 - ss(0, .2, st.t); for (const n in O.q) if (B[n]) B[n].quaternion.slerp(oku(O.q[n], O.n, x2, _q), g); }
  sik(r, 1); r.root.position.set(0, 0, 0); r.root.rotation.set(FP.eg, Math.PI, 0); r.root.updateMatrixWorld(true); B.Head.getWorldPosition(_p); const e = st.k ? ss(.08, .24, st.t) * (1 - ss(.50, .82, st.t)) : 0; r.root.position.set(FP.x, FP.y, FP.z).sub(_p); r.root.updateMatrixWorld(true);
  // yalnız ön kol çizildiği için uzanan kol omuzdan geriye alınır: dirsek görüntünün altında kalır, öbür yumruk yerinde durur
  for (const y of ['Right', 'Left']) { const b = B[y + '_Shoulder']; if (!b) continue; r.omzK = 1; const h = b.userData.y0 ||= b.position.clone(), w = y === (k === 'sag' ? 'Right' : 'Left') ? e : 0; if (w > .001) { b.position.copy(h); b.updateWorldMatrix(true, false); b.getWorldPosition(_p); _p.x += (y === 'Right' ? 1 : -1) * FP.ux * w; _p.y += FP.uy * w; _p.z += FP.uz * w; b.position.copy(b.parent.worldToLocal(_p)); } else b.position.copy(h); }
  const s = st.sn, y = st.yur || 0, z = st.kos || 0;
  r.root.position.y += -.42 * (1 - ss(0, 1, st.g)) + Math.sin(s * 1.6) * .003 - Math.abs(Math.cos(st.faz)) * (.008 * y + .016 * z); r.root.position.x += Math.sin(st.faz) * (.006 * y + .014 * z); r.root.updateMatrixWorld(true); }
// yumruktan silaha ya da bıçağa geçerken omuzlar asıl yerine
export function fppSon(r) { if (!r.omzK) return; r.omzK = 0; for (const y of ['Right', 'Left']) { const b = r.bones[y + '_Shoulder']; if (b?.userData.y0) b.position.copy(b.userData.y0); } }
export const FP = { x: .02, y: .05, z: -.17, ux: .02, uy: -.015, uz: .30, eg: 0, sik: [1.15, 1.12, 1.35, 1.5] };

// ---------------------------------------------------------------- ağ: karşı tarafın yumruk biti her vuruşta değişir (1 sağ, 0 sol); bıçağın elde olduğu da bildirilir. Yeni yumruk başladıysa true
export function uzak(r, sirt, bc, bit) { bit = bit ? 1 : 0; if (bc && sirt) r.bicakT = Math.max(r.bicakT || 0, .6); else if (r.bcU && r.bicakT > 0) r.bicakT = 0; r.bcU = !!bc; const o = r.yumB; r.yumB = bit; if (o === undefined || o === bit || !sirt) return false; vur(r, bit ? 'sag' : 'sol'); return true; }

// ---------------------------------------------------------------- ateş düğmesi: silah elde değilken yumruk, bıçak eldeyken bıçak simgesi (özgün çizim); yerleşim ve düzenleyici aynı kalır
const YUMSVG = '<svg class="ic elY" viewBox="0 0 48 48" aria-hidden="true"><g fill="currentColor" stroke="rgba(0,0,0,.55)" stroke-width="1.1" stroke-linejoin="round"><path d="M8.500 25.500h31v7.200c0 5.600-3.900 9.800-9.300 9.800H18.600c-6 0-10.100-4.300-10.100-10z"/><rect x="8.200" y="8.500" width="8" height="19.500" rx="3.900"/><rect x="16.200" y="6.500" width="8" height="21.500" rx="3.900"/><rect x="24.200" y="6.900" width="8" height="21.100" rx="3.900"/><rect x="32.200" y="9.700" width="7.600" height="18.300" rx="3.700"/><path d="M8.500 27.300c0-2.500 1.900-4.300 4.300-4.300h13.400c2.900 0 5 1.900 5 4.400s-2.100 4.400-5 4.400h-4.700c-1 3-3.300 4.700-6.300 4.700"/></g></svg>',
  SAPSVG = '<svg class="ic elS" viewBox="0 0 48 48" aria-hidden="true"><g fill="currentColor" stroke="rgba(0,0,0,.55)" stroke-width="1" stroke-linejoin="round"><path d="M20.300 19h7.400v14.500L24 42.500l-3.700-9z"/><path d="M13.500 15.200h21v3.800h-21z"/><path d="M21 4.500h6v10.700h-6z"/></g><path d="M24 21.500v14" stroke="rgba(0,0,0,.45)" stroke-width="1.200"/><path d="M10 34.500c2.800 5.300 7.800 8.300 14 8.300s11.200-3 14-8.300" fill="none" stroke="currentColor" stroke-width="2.200" stroke-linecap="round" opacity=".55"/></svg>';
export function butonKur($) { for (const id of ['bFire', 'bFire2']) $(id)?.insertAdjacentHTML('beforeend', YUMSVG + '<i class="ic hi elB" style="--i:3;--j:1"></i><i class="ic hi elN" style="--i:0;--j:2"></i>'); $('bAim')?.insertAdjacentHTML('beforeend', SAPSVG + '<svg class="ic elX" viewBox="0 0 48 48" aria-hidden="true" fill="none" stroke="currentColor" stroke-width="4.5" stroke-linecap="round"><path d="M13 13l22 22M35 13L13 35"/></svg>'); let son = null; const AD = { silah: ['Ateş', 'Sol ateş', 'Nişan al'], yumruk: ['Yumruk', 'Sol yumruk', 'Nişan al'], bicak: ['Bıçak savur', 'Sol bıçak', 'Sapla'], bomba: ['Basılı tut: nişan al, bırak: at', 'Bombayı at (sol)', 'Atıştan vazgeç'] };
  return m => { if (m === son) return; son = m; const c = document.body.classList; c.toggle('m-yumruk', m === 'yumruk'); c.toggle('m-bicak', m === 'bicak'); c.toggle('m-bomba', m === 'bomba'); const a = AD[m] || AD.silah; ['bFire', 'bFire2', 'bAim'].forEach((id, i) => $(id)?.setAttribute('aria-label', a[i])); $('bKnife')?.classList.toggle('on', m === 'bicak'); }; }

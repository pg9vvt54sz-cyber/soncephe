// El bombası ve sis: ele al, ateşe basılı tutarken nişan al (kırmızı çizgi ve düşme işareti), parmak kalkınca at. Kol hareketi gerçek atış klibinden (Grenade_Throw) okunur.
import * as THREE from './lib/three.module.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, ss = (a, b, x) => { x = Math.min(1, Math.max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x); };
export const FIZ = { hiz: 17, yukari: 5, g: 9.8 };
// klip saniyeleri: kol geride beklerken, bomba elden çıkarken, kol inerken
const K = { bas: .10, geri: .27, yuk: .195, cik: .385, son: 1.12, hiz: 1.15 }, BACAK = /Leg|Foot|Toe/, KOL = /Shoulder|Arm$|ForeArm$|Hand$/, GOGUS = { klip: 'Reload_Rifle', t: 1.92 }, DIK = .40; // GOGUS: bomba elde beklerken iki elin göğüste durduğu kayıt anı · DIK: savurduktan sonra gövdenin en çok eğileceği açı
export const _GOGUS = GOGUS;
const _n = new V3(), _m = new V3(), _u = new V3(0, 1, 0);
// kemiği dünya ekseninde döndür
function don(k, eks, a) { _d.setFromAxisAngle(eks, a); k.parent.getWorldQuaternion(_b); k.quaternion.premultiply(_b).premultiply(_d).premultiply(_b.invert()); k.updateWorldMatrix(false, true); }
const _q = new Q4(), _d = new Q4(), _b = new Q4(), _p = new V3(), OKU = new WeakMap();
function izler(c) { let o = OKU.get(c); if (!o) { o = { q: {}, p: null }; for (const t of c.tracks) { const [k, n] = t.name.split('.'); if (/Eye|End$/.test(k)) continue; if (n === 'quaternion') o.q[k] = t.createInterpolant(); else if (k === 'Hips' && n === 'position') o.p = t.createInterpolant(); } OKU.set(c, o); } return o; }
// rig.bmb: { f: 'tut' | 'ger' | 'at', t, w }
export function al(rig, tur) { rig.bmb = { f: 'tut', t: K.bas, w: 0 }; rig.bombaTur = tur; rig.esyaGitti = false; }
export function ger(rig) { const b = rig.bmb; if (b && b.f === 'tut') { b.f = 'ger'; if (b.w < .05) b.t = K.bas; } }
export function indir(rig) { const b = rig.bmb; if (b && b.f === 'ger') b.f = 'tut'; }
export function at(rig, tur) { if (!rig.bmb) al(rig, tur || 'nade'); const b = rig.bmb; if (b.f !== 'at') { b.f = 'at'; b.yk = 1; b.t = Math.min(b.t, K.geri); } }
export function birak(rig) { if (rig.bmb) { rig.bmb = null; rig.esyaGitti = false; } }
// ağdaki kişi: elde mi, kol geride mi. Atış anı sunucudan 'nd' ile gelir
export function uzak(rig, elde, nisan, tur) { const b = rig.bmb; if (!elde) { if (b && b.f !== 'at') birak(rig); else if (b) b.devam = false; return; } if (!b) al(rig, tur || 'nade'); if (rig.bmb.f === 'at') { rig.bmb.devam = true; return; } if (nisan) ger(rig); else indir(rig); }
// kare: karıştırıcıdan sonra, silah tutuşundan önce
// karıştırıcı değişmeyen kemiği yeniden yazmaz; üstüne bindirilen duruş bacakta kalmasın diye sıradaki karede hepsini yazdır
function tazele(m) { const i = m._accuIndex, L = m._bindings; for (let k = 0; k < m._nActiveBindings; k++) L[k].buffer[(i + 1) * L[k].valueSize] += 1; }
export function uygula(rig, klip, dt) { const b = rig.bmb, c = rig.kar === 'Ali' && !rig.kolRig ? rig.clips.Ali_At : rig.clips.Grenade_Throw; if (!b || !c) return; tazele(rig.mixer); dt = Math.min(dt, .1);
  if (b.f === 'at') { if (b.yk) { b.t -= dt * 1.5; if (b.t <= K.yuk) { b.t = K.yuk; b.yk = 0; } } else b.t += dt * (b.t < K.cik ? K.hiz : 1.3); if (b.t >= K.cik) rig.esyaGitti = true; if (b.t >= (b.devam ? .98 : K.son)) { if (!b.devam) { rig.bmb = null; return; } b.f = 'tut'; b.t = K.bas; b.w = 0; b.devam = false; rig.esyaGitti = false; } } else if (b.f === 'ger') b.t = Math.min(K.geri, b.t + dt * .75); else b.t = Math.max(K.bas, b.t - dt * .6);
  const hd = b.f === 'tut' ? 0 : b.t > .66 ? 1 - ss(.66, b.devam ? .96 : K.son, b.t) : 1; b.w += (hd - b.w) * (1 - Math.exp(-dt * (b.f === 'tut' ? 10 : 16))); const w = b.f === 'at' && b.t > .66 ? Math.min(b.w, hd) : b.w; const eh = b.f === 'tut' || (b.f === 'at' && b.devam && b.t > .74) ? 1 : 0; b.e = (b.e || 0) + (eh - (b.e || 0)) * (1 - Math.exp(-dt * (eh ? 11 : 15))); if (w < .004) { gogus(rig, b, dt); return; }
  const dur = /^(Idle|Rifle_Hold|Pistol_Hold)$/.test(klip) ? 1 : 0; b.l = b.l == null ? dur : b.l + (dur - b.l) * (1 - Math.exp(-dt * 10)); const I = izler(c), B = rig.bones, x = b.t + (b.f === 'ger' && b.t >= K.geri ? Math.sin(b.n = (b.n || 0) + dt * 2.2) * .008 : 0);
  for (const k in I.q) { const o = B[k]; if (!o || k === 'Spine') continue; const s = k === 'Hips' || BACAK.test(k) ? w * b.l : w; if (s > .003) o.quaternion.slerp(_q.fromArray(I.q[k].evaluate(x)), s); }
  // yürürken ve çömelikken kalça kendi klibindedir: gövde yine atış kaydındaki doğrultuya döner
  if (B.Spine && I.q.Spine) { _q.fromArray(I.q.Spine.evaluate(x)); if (b.l < .999 && B.Hips && I.q.Hips) { _d.fromArray(I.q.Hips.evaluate(x)).multiply(_q).premultiply(_b.copy(B.Hips.quaternion).invert()); _q.slerp(_d, .75 * (1 - b.l)); } B.Spine.quaternion.slerp(_q, w); }
  if (B.Hips && I.p && b.l > .01) { const h = B.Hips.position, s = b.H ||= { y: new V3(9, 9, 9), a: new V3() }; if (!h.equals(s.y)) s.a.copy(h); h.lerpVectors(s.a, _p.fromArray(I.p.evaluate(x)), w * b.l); s.y.copy(h); }
  // bomba elden çıktıktan sonra gövde yere kapanmaz: belin üstü en çok DIK kadar eğilir
  if (b.f === 'at' && b.t > K.cik - .03 && B.Spine && B.Neck) { rig.root.updateWorldMatrix(true, true); B.Spine.getWorldPosition(_n); B.Neck.getWorldPosition(_m); _m.sub(_n).normalize(); const a = Math.acos(Math.min(1, Math.max(-1, _m.y))); if (a > DIK) { _n.crossVectors(_m, _u); if (_n.lengthSq() > 1e-6) don(B.Spine, _n.normalize(), (a - DIK) * ss(K.cik - .03, K.cik + .05, b.t)); } }
  gogus(rig, b, dt); }
// bomba elde, daha pim çekilmedi: iki el göğsün önünde (tüfek doldurma kaydındaki kol duruşu)
function gogus(rig, b, dt) { const ali=rig.kar === 'Ali' && !rig.kolRig, c = ali ? rig.clips.Ali_Sarjor : rig.clips[GOGUS.klip], e = b.e || 0; if (!c || e < .004) return; const I = izler(c), B = rig.bones; for (const k in I.q) if (KOL.test(k) && B[k]) B[k].quaternion.slerp(_q.fromArray(I.q[k].evaluate(ali ? c.duration*.44 : GOGUS.t)), e); }
// uçuş adımı: önizleme çizgisi ve gerçek bomba aynı işlevi kullanır. Dönüş: 0 yok, 1 zemin / çatı, 2 duvar
export function ucus(p, v, dt, D) { const o = p.clone(); v.y -= FIZ.g * dt; p.addScaledVector(v, dt); if (D.siper?.(p, v)) return 2; const y = D.zemin(p.x, p.z, Math.max(o.y, p.y)) + .05; if (p.y < y) { p.y = y; v.nx = 0; v.nz = 0; return 1; }
  for (const b of D.kutular(p.x, p.z)) if (p.y < b.h && !(b.y0 > p.y) && p.x > b.x0 && p.x < b.x1 && p.z > b.z0 && p.z < b.z1) { if (o.y >= b.h - .02) { p.y = b.h + .05; v.nx = v.nz = 0; return 1; } const yan = o.x <= b.x0 || o.x >= b.x1; v.nx = yan ? Math.sign(o.x - (b.x0 + b.x1) / 2) : 0; v.nz = yan ? 0 : Math.sign(o.z - (b.z0 + b.z1) / 2); p.copy(o); return 2; } return 0; }
// kırmızı atış çizgisi ve düşme işareti
export function cizgiKur(scene) { const N = 56, g = new THREE.BufferGeometry(), P = new Float32Array(N * 6), C = new Float32Array(N * 8), I = []; for (let i = 0; i < N; i++) for (const j of [0, 1]) { C.set([1, .16, .10, 1], (i * 2 + j) * 4); if (i < N - 1 && !j) I.push(i * 2, i * 2 + 1, i * 2 + 2, i * 2 + 1, i * 2 + 3, i * 2 + 2); }
  g.setAttribute('position', new THREE.BufferAttribute(P, 3)); g.setAttribute('color', new THREE.BufferAttribute(C, 4)); g.setIndex(I); const M = o => new THREE.MeshBasicMaterial({ transparent: true, depthWrite: false, side: THREE.DoubleSide, toneMapped: false, fog: false, ...o });
  const L = new THREE.Mesh(g, M({ vertexColors: true })); L.frustumCulled = false; L.renderOrder = 6; const H = new THREE.Group(), kr = (a, b, op) => { const m = new THREE.Mesh(new THREE.RingGeometry(a, b, 40), M({ color: 0xff2a1c, opacity: op, polygonOffset: true, polygonOffsetFactor: -4, polygonOffsetUnits: -4 })); m.renderOrder = 7; H.add(m); return m; };
  kr(.47, .56, .92); kr(0, .47, .62);
  L.visible = H.visible = false; scene.add(L, H); const a = new V3(), t = new V3(), e = new V3(), Z = new V3(0, 0, 1); let sn = 0;
  return { L, H, yer: new V3(), gizle() { L.visible = H.visible = false; },
    goster(o, d, D, cam, dt, beyaz) { const rk = beyaz ? [.93, .95, .90] : [1, .09, .07]; if (this.rk !== !!beyaz) { this.rk = !!beyaz; for (let i = 0; i < N * 2; i++) C.set(rk, i * 4); for (const m of H.children) m.material.color.setRGB(...rk); } if (!L.parent) scene.add(L, H); sn += dt; const p = o.clone(), v = d.clone().multiplyScalar(FIZ.hiz); v.y += FIZ.yukari; const Y = [p.clone()]; let c = 0; for (let i = 0; i < 300 && !c; i++) { c = ucus(p, v, 1 / 60, D); Y.push(p.clone()); } this.yer.copy(p); const n = Y.length;
      for (let i = 0; i < N; i++) { const f = i / (N - 1) * (n - 1), k = Math.min(n - 2, f | 0); a.lerpVectors(Y[k], Y[k + 1], f - k); t.subVectors(Y[Math.min(n - 1, k + 1)], Y[k]); e.subVectors(cam.position, a); const uz = e.length(); t.cross(e).normalize().multiplyScalar(Math.min(.20, .016 + uz * .0056) * (.42 + .58 * f / (n - 1))); P.set([a.x + t.x, a.y + t.y, a.z + t.z, a.x - t.x, a.y - t.y, a.z - t.z], i * 6); const al = Math.min(1, Math.max(0, (f / (n - 1) - .02) / .10)) * (beyaz ? .62 : .88); C[i * 8 + 3] = C[i * 8 + 7] = al; }
      g.attributes.position.needsUpdate = g.attributes.color.needsUpdate = true; e.set(0, 1, 0); if (c === 2) e.set(v.nx, 0, v.nz); H.position.copy(p).addScaledVector(e, c === 2 ? .05 : .0); H.quaternion.setFromUnitVectors(Z, e); const uz = cam.position.distanceTo(p); H.scale.setScalar(Math.max(1.15, uz / 11)); L.visible = true; H.visible = !!c; } }; }

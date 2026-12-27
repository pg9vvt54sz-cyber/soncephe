// SON CEPHE – (99) çömelme: hızlı giderken adım koşu kaydından gelir, kalça çömelik yükseklikte sabit kalır (bacak titremez, karakter kalkmaz);
// eller boşken kollar dizlerin üstünde hazır durur, yürürken dirsekler kırık hafif sallanır; gövde burkulmaz, baş karşıya bakar.
// Oyuncu, takım arkadaşı ve rakipte aynı kod çalışır (kavrama.js), ağa ek veri gitmez. Duruş kemiklere yazılır, sıradaki kareden önce geri alınır.
import * as THREE from './lib/three.module.js';
import { kalcaTasi } from './salin.js'; import { kolIK, dirsek, dondur } from './kavrama.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, Y = new V3(0, 1, 0), kis = (x, a, b) => x < a ? a : x > b ? b : x, sar = a => Math.atan2(Math.sin(a), Math.cos(a));
const _a = new V3(), _b = new V3(), _c = new V3(), _on = new V3(), _sol = new V3(), _q = new Q4(), _qk = new Q4(), I = new Q4(), BAC = ['Left', 'Right'].flatMap(y => ['UpperLeg', 'LowerLeg', 'Foot'].map(n => y + '_' + n));
const hal = (rig, T) => rig.c99 ||= { h: 0, a: 0, g: 0, on: 0, K: ['Hips', 'Spine', 'Head', ...BAC].map(n => rig.bones[n]).concat(...['Left', 'Right'].map(y => { const e = T.el[y]; return [e?.U, e?.F, e?.H]; })).filter(Boolean).map(b => ({ b, a: new Q4(), y: new Q4() })), pa: new V3(), py: new V3() };
export function geri99(rig) { const C = rig.c99; if (!C?.on) return; C.on = 0; for (const o of C.K) if (o.b.quaternion.equals(o.y)) o.b.quaternion.copy(o.a); const H = rig.bones.Hips; if (H.position.equals(C.py)) H.position.copy(C.pa); }
const basla = (C, rig) => { if (C.on) return; C.on = 1; for (const o of C.K) o.a.copy(o.b.quaternion); C.pa.copy(rig.bones.Hips.position); }, bitir = (C, rig) => { for (const o of C.K) o.y.copy(o.b.quaternion); C.py.copy(rig.bones.Hips.position); };
// çömelik kalça yüksekliği: karakterin kendi çömelme kaydından
function boy(rig) { const t = rig.clips.E_Bekle?.tracks.find(t => t.name === 'Hips.position')?.values; if (!t) return 0; let x = 0, y = 0, z = 0; const n = t.length / 3; for (let i = 0; i < n; i++) { x += t[i * 3]; y += t[i * 3 + 1]; z += t[i * 3 + 2]; } return rig.root.worldToLocal(rig.bones.Hips.parent.localToWorld(_a.set(x / n, y / n, z / n))).y; }
// 1) kalça (kollardan önce)
export function kalca99(rig, T, dt, klip) { if (rig.kar === 'Ali' || !rig.tek99 || rig.kolRig || rig.hv || !rig.cur) { if (rig.c99) rig.c99.h = 0; return; } const cm = klip.startsWith('Crouch'), C = rig.c99; if (!cm && !(C?.h > .01)) return; const D = C || hal(rig, T); dt = Math.min(dt, .1);
  D.h += ((cm ? 1 : 0) - D.h) * (1 - Math.exp(-dt * (cm ? 12 : 9))); D.by ??= boy(rig); if (!D.by) return; rig.root.updateMatrixWorld(true); const H = rig.bones.Hips, p = rig.root.worldToLocal(H.getWorldPosition(new V3())), dy = (D.by - p.y) * D.h; if (Math.abs(dy) < .004 || Math.abs(dy) > .7) return;
  basla(D, rig); p.y += dy; kalcaTasi(rig, rig.root.localToWorld(p)); bitir(D, rig); }
// 2) silahsız çömelmede gövde ve baş (sırttaki silah yerleşmeden önce, govde99), sonra kollar (bütün katmanlardan sonra, kol99)
export const govde99 = (rig, T, dt, lod, klip, kendi) => cok99(rig, T, dt, lod, klip, kendi, 0), kol99 = (rig, T, dt, lod, klip, kendi) => cok99(rig, T, dt, lod, klip, kendi, 1);
function cok99(rig, T, dt, lod, klip, kendi, kol) { /* kendi: tutuş katmanı çalışmıyor (hiç silah yok), kemikleri bu dosya geri alır */ const bos = !rig.weapon || rig.holstered || rig.yok, cm = bos && klip.startsWith('Crouch') && !rig.hv && !rig.kolRig && !rig.bmb && !rig.yum && !(rig.bicakT > 0) && !rig.al98 && rig.carry !== 'lobi' && !rig.ceset, C0 = rig.c99; if (!cm && !(C0?.a > .01) || !T?.el?.Left?.U || lod > 1) return; const C = C0 || hal(rig, T); dt = Math.min(dt, .1);
  if (!kol) C.a += ((cm ? 1 : 0) - C.a) * (1 - Math.exp(-dt * (cm ? 11 : 16))); if (C.a < .01) return; const B = rig.bones, kok = rig.root, w = C.a, cl = rig.cur.getClip(), yur = /^Crouch_Walk/.test(klip); if (!kol) C.g += ((yur ? 1 : 0) - C.g) * (1 - Math.exp(-dt * 8)); if (kendi) basla(C, rig);
  kok.updateMatrixWorld(true); kok.getWorldQuaternion(_qk); const ky = Math.atan2(2 * (_qk.w * _qk.y + _qk.x * _qk.z), 1 - 2 * (_qk.y * _qk.y + _qk.x * _qk.x)), L = T.el.Left, R = T.el.Right;
  const omuz = () => { L.U.getWorldPosition(_a); R.U.getWorldPosition(_b); _sol.subVectors(_a, _b); _sol.y = 0; _sol.normalize(); _on.crossVectors(_sol, Y); return Math.atan2(_on.x, _on.z); };
  if (!kol) {
  // omuzlar kalçanın baktığı yöne döner; adımda omuz salınımının küçük payı kalır
  dondur(B.Spine, Y, -sar(omuz() - ky) * .9 * w * (1 - C.g * .5));
  { const N = B.Neck || B.Head, e = .5; B.Spine.getWorldPosition(_a); N.getWorldPosition(_b); _b.sub(_a).normalize(); _c.set(Math.sin(ky) * Math.sin(e), Math.cos(e), Math.cos(ky) * Math.sin(e)); const a = Math.acos(kis(_b.dot(_c), -1, 1)); if (a > .004) { _a.crossVectors(_b, _c).normalize(); dondur(B.Spine, _a.clone(), a * w); } // gövde öne ~29° eğik, yana yatmaz
    L.U.getWorldPosition(_a); R.U.getWorldPosition(_b); _a.sub(_b); const y = Math.asin(kis(_a.y / _a.length(), -1, 1)); _c.set(Math.sin(ky), 0, Math.cos(ky)); dondur(B.Chest || B.Spine, _c.clone(), -y * .8 * w); } // omuzlar aynı yükseklikte
  // baş bakılan yöne
  { const by = ky + (rig.legYaw || 0) * .55; B.Head.getWorldQuaternion(_q).multiply(_qk.copy(T.qH).invert()); _c.set(0, 0, 1).applyQuaternion(_q); const e = Math.asin(kis(_c.y, -1, 1)); dondur(B.Head, Y, sar(by - Math.atan2(_c.x, _c.z)) * .7 * w * (1 - C.g * .5)); if (Math.abs(e + .08) > .01) { _c.set(Math.cos(by), 0, -Math.sin(by)); dondur(B.Head, _c.clone(), (e + .08) * .8 * w); } }
  if (kendi) bitir(C, rig); return; }
  // kollar: eller dizlerin önünde, göğse yakın
  omuz();
  const s = Math.sin((rig.cur.time / cl.duration - (cl.userData?.ev || 0)) * 6.2832) * C.g, b = T.kolB * (rig.root.scale.y || 1);
  for (const y of ['Left', 'Right']) { const e = T.el[y], sg = y === 'Left' ? 1 : -1, f = -sg * s, Q = [e.U, e.F, e.H].map(k => k.quaternion.clone()); e.U.getWorldPosition(_c); _c.addScaledVector(_on, b * (.42 + .16 * f)).addScaledVector(_sol, -sg * b * (.05 + .05 * f)); _c.y -= b * (.66 - .12 * f - .02 * C.g);
    const hd = _c.clone(); kolIK(e.U, e.F, e.H, hd); dirsek(e.U, e.F, e.H, _a.copy(_sol).multiplyScalar(sg * .45).addScaledVector(_on, -.5).addScaledVector(Y, -.8).clone()); kolIK(e.U, e.F, e.H, hd); e.H.quaternion.slerp(e.h0, .8); if (w < .999) [e.U, e.F, e.H].forEach((k, i) => k.quaternion.copy(Q[i].slerp(k.quaternion.clone(), w))); e.U.updateMatrixWorld(true); }
  if (kendi) bitir(C, rig); }

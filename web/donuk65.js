// (126) Animasyonsuz karakterler: gövde hareket oynatmaz, heykel gibi durur. Oyun kuralları (rig.curName: ağ, isabet kutusu, ses) aynen işler,
// yalnız görünen kemikler dondurulur. Dört sabit duruş vardır (ayakta, çömelmiş, yatmış, oturmuş): isabet kutusu ile görünen gövde aynı yerde kalsın diye.
import { AnimationMixer } from './lib/three.module.js';
export const DONUK = new Set(['Ali']);
const YAT = /^(Prone|Downed|Death|Swim|One_Atil|Surun|Yat_)/, COK = /^(Crouch|Revive)/, OTUR = /^(Vehicle|Seat_)/;
const KLIP = { dik: ['Idle', 'S_Bekle'], cok: ['Crouch_Idle', 'Crouch_Idle'], yat: ['Prone_Idle', 'Prone_Idle'], otur: ['Vehicle_Driver', 'Vehicle_Driver'] };
const hali = r => { const k = r.curName || ''; return r.ceset || YAT.test(k) ? 'yat' : OTUR.test(k) ? 'otur' : COK.test(k) ? 'cok' : 'dik'; };
const SAKLA = ['cur', 'curName', 'legYaw', 'nisanda', 'hv', 'bmb', 'yum', 'bicakT', 'a62', 'sl', 'carry', 'climb', 'svK', 'ceset'];
// tek kare: seçilen duruşun ilk karesi + silahın eldeki yeri; sonuç saklanır, sonra oyunun kendi değerleri geri konur
function cek(r, hal, tut) {
  const T = r.T, S = {}; for (const k of SAKLA) S[k] = r[k]; const silahli = !!T?.ad && !r.holstered && !r.pistol, m = new AnimationMixer(r.model), klip = r.clips[KLIP[hal][+(silahli && r.carry !== 'lobi')]] || r.clips.Idle, a = m.clipAction(klip);
  a.play(); m.setTime(.001); Object.assign(r, { cur: a, curName: KLIP[hal][0], legYaw: 0, nisanda: false, hv: null, bmb: null, yum: null, bicakT: 0, a62: undefined, sl: undefined, climb: null, ceset: null });
  if (T?.ad) { Object.assign(T, { rl: -1, tep: 0, sek: 0, ilk: true }); for (const k in T.esya) T.esya[k].visible = false; for (let i = 0; i < 3; i++) tut(r, 0, i ? .1 : .016, 0); }
  const L = []; r.model.traverse(o => { if (o.isBone || o === r.model) L.push([o, o.position.clone(), o.quaternion.clone(), o.scale.clone()]); }); const W = []; if (T) for (const k in T.sil) W.push([T.sil[k].w, T.sil[k].w.matrix.clone()]);
  m.stopAllAction(); m.uncacheRoot(r.model); Object.assign(r, S); if (T) T.ilk = true; return { L, W }; }
export function donukKur(rig, tut) { const kok = rig.root, asil = kok.updateMatrixWorld, mu = rig.mixer.update; let mesgul = false, an = '', P = null; rig.donuk = true;
  const koy = () => { if (mesgul || rig.kolRig) return; const T = rig.T, hal = hali(rig), k = `${hal}|${T?.ad || ''}|${rig.holstered ? 1 : 0}|${rig.carry === 'lobi' ? 1 : 0}|${T ? Object.keys(T.sil) : ''}`;
    if (k !== an) { mesgul = true; try { P = cek(rig, hal, tut); an = k; } finally { mesgul = false; } }
    for (const [o, p, q, s] of P.L) { o.position.copy(p); o.quaternion.copy(q); o.scale.copy(s); } for (const [w, m] of P.W) { w.matrix.copy(m); w.matrixWorldNeedsUpdate = true; } };
  rig.mixer.update = function (dt) { const x = mu.call(this, dt); koy(); return x; }; // klip saati işler (adım sesi, süreler), gövdeye yansımaz
  kok.updateMatrixWorld = function (f) { koy(); return asil.call(this, f); }; }

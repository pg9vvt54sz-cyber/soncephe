// (127, 128, 129) Canlı hareketler koşu (Ali_Kos, Ali_Depar) ile sola/sağa gidiştir (Ali_Sol*, Ali_Sag*), silahlı ve silahsız: o sırada gövde ve tutuş öteki karakterlerdeki gibi işler, donuk duruşa ve duruştan yumuşak geçilir.
// (126) Animasyonsuz karakterler: gövde başka hareket oynatmaz, heykel gibi durur. Oyun kuralları (rig.curName: ağ, isabet kutusu, ses) aynen işler,
// yalnız görünen kemikler dondurulur. Dört sabit duruş vardır (ayakta, çömelmiş, yatmış, oturmuş): isabet kutusu ile görünen gövde aynı yerde kalsın diye.
import { AnimationMixer, Matrix4, Quaternion, Vector3 } from './lib/three.module.js';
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
const KOSU = /^Ali_(Kos|Depar|Zipla|Inis|S\w+)$/, GIR = .20, CIK = .22, yum = x => x * x * (3 - 2 * x), _p = new Vector3(), _q = new Quaternion(), _s = new Vector3(), _p2 = new Vector3(), _q2 = new Quaternion(), _s2 = new Vector3();
const kosar = r => !r.kolRig && !!r.cur && KOSU.test(r.cur.getClip().name);
const mat = (m, k, u) => { m.decompose(_p, _q, _s); k.decompose(_p2, _q2, _s2); return m.compose(_p.lerp(_p2, u), _q.slerp(_q2, u), _s.lerp(_s2, u)); };
export function donukKur(rig, tut) { const kok = rig.root, asil = kok.updateMatrixWorld, mu = rig.mixer.update; let mesgul = false, an = '', P = null, S = null, g = 0, canli = false, ham = null; rig.donuk = true; // g: canlı koşunun ağırlığı (0 donuk, 1 koşu)
  // ham: karıştırıcının ve tutuş katmanının kendi bıraktığı poz. Donuk duruş bunun üstüne yazılır; sıradaki kareden önce geri konur, yoksa değişmeyen kemikler (parmaklar) donuk pozu animasyon sanır
  const kem = []; rig.model.traverse(o => { if (o.isBone) kem.push(o); }); const sakla = () => { ham ||= kem.map(() => [new Vector3(), new Quaternion()]); kem.forEach((o, i) => { ham[i][0].copy(o.position); ham[i][1].copy(o.quaternion); }); }, geri = () => { if (ham) kem.forEach((o, i) => { o.position.copy(ham[i][0]); o.quaternion.copy(ham[i][1]); }); };
  const poz = () => { const T = rig.T, hal = hali(rig), k = `${hal}|${T?.ad || ''}|${rig.holstered ? 1 : 0}|${rig.carry === 'lobi' ? 1 : 0}|${T ? Object.keys(T.sil) : ''}`; if (k !== an) { mesgul = true; try { P = cek(rig, hal, tut); an = k; S = null; } finally { mesgul = false; } } return P; };
  const koy = () => { if (mesgul || rig.kolRig || canli) return; if (!ham) sakla(); poz(); const u = S && g > 0 ? yum(g) : 0;
    P.L.forEach(([o, p, q, s], i) => { o.position.copy(p); o.quaternion.copy(q); o.scale.copy(s); if (u) { const k = S.L[i]; o.position.lerp(k[0], u); o.quaternion.slerp(k[1], u); } });
    P.W.forEach(([w, m], i) => { w.matrix.copy(m); if (u) mat(w.matrix, S.W[i], u); w.matrixWorldNeedsUpdate = true; }); };
  rig.mixer.update = function (dt) { if (rig.kolRig) return mu.call(this, dt); const k = kosar(rig); if (k) { if (!ham) sakla(); poz(); if (!canli && rig.T) rig.T.ilk = true; } canli = k; g = k ? Math.min(1, g + dt / (rig.curName === 'Jump_Air' ? .08 : GIR)) : Math.max(0, g - dt / CIK); geri(); const x = mu.call(this, dt); if (!k) { sakla(); koy(); } return x; }; // klip saati hep işler (adım sesi, süreler)
  kok.updateMatrixWorld = function (f) { koy(); return asil.call(this, f); };
  // koşu karesinin tutuşu bittikten sonra: girişte donuk duruştan karışır, sonuç çıkış için saklanır. false: bu karede canlı değil
  rig.donukCanli = () => canli; rig.donukSon = () => { if (!canli || !P) return; sakla(); const u = 1 - yum(g); if (u > 0) { P.L.forEach(([o, p, q]) => { o.position.lerp(p, u); o.quaternion.slerp(q, u); }); P.W.forEach(([w, m]) => { mat(w.matrix, m, u); w.matrixWorldNeedsUpdate = true; }); }
    S ||= { L: P.L.map(() => [new Vector3(), new Quaternion()]), W: P.W.map(() => new Matrix4()) }; P.L.forEach(([o], i) => { S.L[i][0].copy(o.position); S.L[i][1].copy(o.quaternion); }); P.W.forEach(([w], i) => S.W[i].copy(w.matrix)); asil.call(kok, true); }; }

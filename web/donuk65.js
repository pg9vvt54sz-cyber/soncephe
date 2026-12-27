// (69) Geri, çömelme ve sürünme de canlıdır.
// (127, 128, 129) Canlı hareketler koşu (Ali_Kos, Ali_Depar) ile sola/sağa gidiştir (Ali_Sol*, Ali_Sag*), silahlı ve silahsız: o sırada gövde ve tutuş öteki karakterlerdeki gibi işler, donuk duruşa ve duruştan yumuşak geçilir.
// (126) Animasyonsuz karakterler: gövde başka hareket oynatmaz, heykel gibi durur. Oyun kuralları (rig.curName: ağ, isabet kutusu, ses) aynen işler,
// yalnız görünen kemikler dondurulur. Dört sabit duruş vardır (ayakta, çömelmiş, yatmış, oturmuş): isabet kutusu ile görünen gövde aynı yerde kalsın diye.
import { AnimationMixer, Matrix4, Quaternion, Vector3 } from './lib/three.module.js';
import { dikBacak, kalcaTasi, sabitAdim } from './salin.js'; import { A, M as MEK } from './ayar110.js';
export const DONUK = new Set(['Ali']);
const YAT = /^(Prone|Downed|Death|Swim|One_Atil|Surun|Yat_)/, COK = /^(Crouch|Revive)/, OTUR = /^(Vehicle|Seat_)/;
const KLIP = { dik: ['Ali_Bekle', 'Ali_SBekle'], cok: ['Ali_Crouch_Idle', 'Ali_Crouch_IdleS'], yat: ['Prone_Idle', 'Prone_Idle'], otur: ['Vehicle_Driver', 'Vehicle_Driver'] };
const hali = r => { const k = r.curName || ''; return r.ceset || YAT.test(k) ? 'yat' : OTUR.test(k) ? 'otur' : COK.test(k) || r.alCok && (k === 'Pickup' || ELISI.test(k)) ? 'cok' : 'dik'; };
const SAKLA = ['cur', 'curName', 'legYaw', 'nisanda', 'hv', 'bmb', 'yum', 'bicakT', 'a62', 'sl', 'carry', 'climb', 'svK', 'ceset'];
// (84) çömelmiş sabit duruşta kalça, çömelerek giderken olduğu yüksekliğe iner; ayaklar yerinde kalır. Dönen değer: inişi (kökün ölçüsünde), silah da o kadar taşınır
function comelAlcal(r) { const K = r.bones?.Hips, kok = r.root; if (!K || !r.bones.Left_Foot) return 0; kok.updateMatrixWorld(true); const p = kok.worldToLocal(K.getWorldPosition(new Vector3())), dy = COMEL_Y / kok.matrixWorld.elements[5] - p.y; if (!(Math.abs(dy) < .4)) return 0; p.y += dy; kalcaTasi(r, kok.localToWorld(p)); return dy; }
// tek kare: seçilen duruşun ilk karesi + silahın eldeki yeri; sonuç saklanır, sonra oyunun kendi değerleri geri konur
function cek(r, hal, tut) {
  const kd = r.root.rotation, dx = kd.x, dz = kd.z; kd.x = kd.z = 0; r.root.updateMatrixWorld(true); // duruş, kökün o anki yatıklığı olmadan çekilir
  const T = r.T, S = {}; for (const k of SAKLA) S[k] = r[k]; const silahli = !!T?.ad && !r.holstered && !r.pistol, m = new AnimationMixer(r.model), klip = r.clips[KLIP[hal][+(silahli && r.carry !== 'lobi')]] || r.clips.Idle, a = m.clipAction(klip);
  a.play(); m.setTime(.001); Object.assign(r, { cur: a, curName: KLIP[hal][0], legYaw: 0, nisanda: false, hv: null, bmb: null, yum: null, bicakT: 0, a62: undefined, sl: undefined, climb: null, ceset: null });
  if (T?.ad) { Object.assign(T, { rl: -1, tep: 0, sek: 0, ilk: true }); for (const k in T.esya) T.esya[k].visible = false; for (let i = 0; i < 3; i++) tut(r, 0, i ? .1 : .016, 0); }
  const yuk = hal === 'dik' ? dikBacak(r) / (r.root.matrixWorld.elements[5] || 1) : hal === 'cok' ? comelAlcal(r) : 0; // (80) ayakta dizler ve ayaklar düz
  const L = []; r.model.traverse(o => { if (o.isBone || o === r.model) L.push([o, o.position.clone(), o.quaternion.clone(), o.scale.clone()]); }); const W = []; if (T) for (const k in T.sil) { const m = T.sil[k].w.matrix.clone(); if (T.sil[k].w.parent === r.root) m.elements[13] += yuk; W.push([T.sil[k].w, m]); }
  m.stopAllAction(); m.uncacheRoot(r.model); Object.assign(r, S); if (T) T.ilk = true; kd.x = dx; kd.z = dz; return { L, W }; }
const KOSU = /^Ali_(Bekle|(Yuru|Kos|Depar)_\w+|(Kos)?(Zipla|Inis)\d?|Dus|Atla|Cik|Tirman|Yuvarlan|Crouch_\w+|Prone_\w+)$/, GIR = .26, CIK = .28, yum = x => x * x * (3 - 2 * x), _p = new Vector3(), _q = new Quaternion(), _s = new Vector3(), _p2 = new Vector3(), _q2 = new Quaternion(), _s2 = new Vector3();
// (76) yerden eşya alma ve şarjör değiştirme öteki karakterlerdeki (Esma) ortak kayıttan canlı oynar
const BACAK = /^(Hips|(Left|Right)_(UpperLeg|LowerLeg|Foot|Toes))$/, CANLI = /^(Pickup|Loot_Open)$/,
  // (91) Ali'de yalnız durma, tutma ve ateş duruşu sabittir; geri kalan bütün hareketler (ölme, vurulma, bomba, bıçak, sağlık, kaldırma, yüzme, paraşüt, takla, tırmanma, araç, emoji) Esma'daki ortak kayıttan canlı oynar
  SABIT = /^(Idle|Rifle_Hold|Pistol_Hold|Fire_Rifle|Pistol_Fire|Reload_Rifle|Pistol_Reload|Crouch_Idle|Prone_Idle|Lobby_FoldArms|Hit_React|Walk_\w+|Run_\w+|Sprint_F|Rifle_Sprint|Crouch_Walk\w*|Prone_Crawl_F|Jump_\w+)$/,
  // ayakta yapılan el işleri: bacaklar duruştaki gibi düz kalır (kayıttaki dizler bükük)
  ELISI = /^(Heal_Use|Grenade_Throw|Knife_\w+|Interact|Silah_Incele|Icecek|Kask_\w+|El_Salla|Asker_Selami|Emote_Yes)$/, ortak = r => !!r.curName && !SABIT.test(r.curName) && !!r.cur || !!r.ceset || !!r.hv || !!r.bmb || !!r.yum || r.bicakT > 0 || !!r.al98, dolduruyor = r => r.T?.rl >= 0 && r.T.rl < 1 && !r.holstered && !r.ceset && /^(Idle|Rifle_Hold|Pistol_Hold|Reload_Rifle|Pistol_Reload|Fire_Rifle|Pistol_Fire)$/.test(r.curName || '');
// (100) ayakta nişan alırken ve ateş ederken silah omza kalkar; bırakınca sabit duruşa yumuşak döner
const nisanli = r => !r.holstered && !r.yok && !r.ceset && (!!r.nisanda && /^(Rifle_Hold|Pistol_Hold)$/.test(r.curName || '') || /^(Fire_Rifle|Pistol_Fire)$/.test(r.curName || ''));
const kosar = r => !r.kolRig && !!r.cur && (KOSU.test(r.cur.getClip().name) || CANLI.test(r.curName) || nisanli(r) || dolduruyor(r) || ortak(r));
const mat = (m, k, u) => { m.decompose(_p, _q, _s); k.decompose(_p2, _q2, _s2); return m.compose(_p.lerp(_p2, u), _q.slerp(_q2, u), _s.lerp(_s2, u)); };
// Ali.glb'nin yürüyüş, yatış ve karışım karelerinde en altta kalan temas noktaları.
// Tüfek IK'sı dirseği kaldırdığında desteği dizlere aktar. Fizik kökü değişmez.
const yerHareketi = r => /^Ali_(Crouch_|Prone_)/.test(r.cur?.getClip().name || "");
const TEMAS = [1221, 1637, 2151, 2561, 3365, 4030, 4300, 4445, 4584, 5078, 5528, 5602, 5603, 5653, 5827, 6080, 6645, 6880, 6921, 7078, 7211, 7276, 7300, 7373, 7500, 7569, 8450, 8516, 8788, 8880, 8939, 8986, 9017, 9094, 9097, 9127, 9158, 9435, 9560, 12135, 12142, 12147, 12717, 13607, 13897, 14181, 14215, 14221, 14243, 14471, 14492, 14496, 14612];
function zeminKur(rig, guncelle) {
  let govde;
  rig.model.traverse(o => { if (o.isSkinnedMesh && o.geometry.attributes.position.count === 15237) govde = o; });
  const kalca = rig.bones?.Hips, kok = rig.root, nokta = new Vector3();
  if (!govde || !kalca) return () => {};
  let sonKare, dy; const ust = new Vector3();
  return kare => {
    if (sonKare !== kare) {
      sonKare = kare;
      guncelle.call(kok, true);
      let alt = Infinity; const E = kok.matrixWorld.elements; ust.set(E[4], E[5], E[6]).normalize(); // (100) yokuşa yatmış gövdede yükseklik bedenin kendi dikine göre ölçülür
      for (const i of TEMAS) {
        govde.getVertexPosition(i, nokta).applyMatrix4(govde.matrixWorld);
        alt = Math.min(alt, (nokta.x - E[12]) * ust.x + (nokta.y - E[13]) * ust.y + (nokta.z - E[14]) * ust.z);
      }
      dy = .003 - alt;
    }
    if (Math.abs(kalca.parent.matrixWorld.elements[5]) < .1 || Math.abs(kok.matrixWorld.elements[5]) < .1) return;
    if (!Number.isFinite(dy) || Math.abs(dy) < .001 || Math.abs(dy) > .35) return;
    const boy = m => Math.hypot(m[4], m[5], m[6]); kalca.position.y += dy / boy(kalca.parent.matrixWorld.elements);
    const y = dy / boy(kok.matrixWorld.elements);
    for (const k in rig.T?.sil) {
      const w = rig.T.sil[k].w;
      w.matrix.elements[13] += y;
      w.matrixWorldNeedsUpdate = true;
    }
  };
}
// (70) Ali yürürken, yana giderken ve çömelmiş giderken gövde inip kalkmaz, sağa sola kaymaz: kalça son bir adım döngüsünün ortalamasında tutulur, silah gövdeyle birlikte taşınır.
// Ortalama tam bir döngü üzerinden alındığı için adımın salınımı bütünüyle silinir. ALCAK: bacak en açık adımda da yere yetişsin diye ayakta kalça biraz aşağıda durur.
const ALCAK = 0 /* (80) duruşta dizler düz: yürürken de kalça alçalmaz, durup yürürken baş zıplamaz */, COMEL_Y = .64 /* (84) .78'di: kafa siperin üstünden görünüyordu */; // COMEL_Y: çömelerek koşarken kalçanın yerden yüksekliği (m)
function govdeSabitKur(rig) { const Q = [], kok = rig.root, kalca = rig.bones?.Hips, p = new Vector3(), o = new Vector3(), d = new Vector3(); let sure = 0, w = 0, wy = 0 /* çömelik kalça yüksekliğinin payı */; if (!kalca || !['Left', 'Right'].every(y => ['UpperLeg', 'LowerLeg', 'Foot'].every(n => rig.bones[y + '_' + n]))) return { sifirla() {}, uygula() {} };
  return { sifirla() { Q.length = 0; sure = w = wy = 0; }, uygula(dt) { const n = rig.curName || '', cok = n.startsWith('Crouch_Walk'), ac = cok || /^Walk_[LR]$/.test(n) || sabitAdim(rig, n) && n !== 'Crouch_Idle';
    kok.worldToLocal(p.setFromMatrixPosition(kalca.matrixWorld)); dt = Math.min(Math.max(dt, .001), .1); Q.push([dt, p.x, p.y, p.z]); sure += dt; const c = rig.cur, pen = Math.min(1.4, Math.max(.3, c.getClip().duration / Math.max(.05, Math.abs(c.timeScale)))); while (Q.length > 2 && sure - Q[0][0] >= pen) sure -= Q.shift()[0];
    w += ((ac ? A.altSabit : 0) - w) * (1 - Math.exp(-dt * 9)); wy += ((n.startsWith('Crouch') ? 1 : 0) - wy) * (1 - Math.exp(-dt * 9)); if (w < .004 && wy < .004) return; o.set(0, 0, 0); for (const q of Q) { o.x += q[1] * q[0]; o.y += q[2] * q[0]; o.z += q[3] * q[0]; } o.divideScalar(sure); if (!cok) o.y -= ALCAK;
    d.subVectors(o, p).multiplyScalar(w); d.y += (COMEL_Y / kok.matrixWorld.elements[5] - p.y - d.y) * wy; /* durma, yürüme ve koşma arasında kalça inip kalkmaz */ if (!(d.lengthSq() < .3)) return; kalcaTasi(rig, kok.localToWorld(o.copy(p).add(d)));
    for (const L of [rig.T?.sil, rig.T?.esya]) for (const k in L) { const m = L[k].w || L[k]; if (m.parent !== kok || m.matrixAutoUpdate) continue; const e = m.matrix.elements; e[12] += d.x; e[13] += d.y; e[14] += d.z; m.matrixWorldNeedsUpdate = true; } } }; }
export function donukKur(rig, tut) { const kok = rig.root, asil = kok.updateMatrixWorld, mu = rig.mixer.update, zemin = zeminKur(rig, asil), sabit = govdeSabitKur(rig); let kare = 0, sonDt = 1 / 60, sabitKare = -1, yerdenCikis = false, tirmanCik = false /* tırmanıştan ayağa kalkış: daha yavaş, ayak yüzeyde */, mesgul = false, an = '', P = null, S = null, g = 0, canli = false, ham = null; rig.donuk = true; // g: canlı koşunun ağırlığı (0 donuk, 1 koşu)
  // ham: karıştırıcının ve tutuş katmanının kendi bıraktığı poz. Donuk duruş bunun üstüne yazılır; sıradaki kareden önce geri konur, yoksa değişmeyen kemikler (parmaklar) donuk pozu animasyon sanır
  let cokP = null, cokAl = 0, dikW = 0 /* düz bacak duruşunun payı */; const kem = []; rig.model.traverse(o => { if (o.isBone) kem.push(o); }); const sakla = () => { ham ||= kem.map(() => [new Vector3(), new Quaternion()]); kem.forEach((o, i) => { ham[i][0].copy(o.position); ham[i][1].copy(o.quaternion); }); }, geri = () => { if (ham) kem.forEach((o, i) => { o.position.copy(ham[i][0]); o.quaternion.copy(ham[i][1]); }); };
  const poz = () => { const T = rig.T, hal = hali(rig), k = `${hal}|${T?.ad || ''}|${rig.holstered ? 1 : 0}|${rig.carry === 'lobi' ? 1 : 0}|${T ? Object.keys(T.sil) : ''}|${MEK.no}`; if (k !== an) { mesgul = true; try { P = cek(rig, hal, tut); an = k; S = null; } finally { mesgul = false; } } return P; };
  const koy = () => { if (mesgul || rig.kolRig || canli) return; if (!ham) sakla(); poz(); const u = S && g > 0 ? yum(g) : 0;
    P.L.forEach(([o, p, q, s], i) => { o.position.copy(p); o.quaternion.copy(q); o.scale.copy(s); if (u) { const k = S.L[i]; o.position.lerp(k[0], u); o.quaternion.slerp(k[1], u); } });
    P.W.forEach(([w, m], i) => { w.matrix.copy(m); if (u) mat(w.matrix, S.W[i], u); w.matrixWorldNeedsUpdate = true; });
    if (u && yerdenCikis && !rig.ceset && hali(rig) === 'dik') zemin(kare);
  };
  rig.mixer.update = function (dt) { if (rig.kolRig) return mu.call(this, dt); { const n = rig.curName || '', al = n === 'Pickup' || ELISI.test(n); if (!al) { if (!rig.alCok || !COK.test(n)) cokAl = 0; rig.alCok = COK.test(n); } else if (rig.alCok && !cokAl) cokP = kem.filter(o => BACAK.test(o.name)).map(o => [o, o.position.clone(), o.quaternion.clone()]); if (al && rig.alCok) cokAl = 1; else cokAl = Math.max(0, cokAl - dt / .24); } kare++; sonDt = dt; const k = kosar(rig), onceCanli = canli; if (k && !canli) sabit.sifirla(); if (k) { tirmanCik = /^Ali_(Atla|Cik|Tirman)$/.test(rig.cur.getClip().name); yerdenCikis = yerHareketi(rig) || tirmanCik; } if (k) { if (!ham) sakla(); if (!P || !yerHareketi(rig)) poz(); if (rig.T) { if (CANLI.test(rig.curName) || ortak(rig)) rig.T.ilk = false; else if (!canli) rig.T.ilk = true; } /* eşya alırken silah sırta yumuşak geçer */ } canli = k; g = k ? Math.min(1, g + dt / (rig.curName === 'Jump_Air' ? .08 : GIR)) : Math.max(0, g - dt / (tirmanCik ? .34 : CIK)); geri(); const x = mu.call(this, dt); if (k && cokAl > 0 && cokP) { const u = yum(cokAl); for (const [o, p, q] of cokP) { o.position.lerp(p, u); o.quaternion.slerp(q, u); } } /* çömelmişken eşya alınca ayağa kalkmaz: bacaklar çömelik kalır */ { const dk = k && P && !rig.ceset && !rig.hv && (dolduruyor(rig) || ELISI.test(rig.curName || '') || SABIT.test(rig.curName || '') && !/^(Walk|Run|Sprint|Rifle_Sprint|Crouch|Prone|Jump)/.test(rig.curName)) && hali(rig) === 'dik'; dikW = dk && !onceCanli ? 1 : Math.max(0, Math.min(1, dikW + (dk ? dt : -dt) / .24)); if (!k) dikW = 0; if (dikW > 0 && P && !rig.ceset && !rig.hv && hali(rig) === 'dik') { const u = yum(dikW); for (const [o, p, q] of P.L) if (BACAK.test(o.name)) { o.position.lerp(p, u); o.quaternion.slerp(q, u); } } } /* (100) koşudan durunca bacaklar düz duruşa .24 sn'de geçer, tek karede atlamaz */ /* (80) ayakta şarjör değiştirirken de dizler düz */ if (!k) { sakla(); koy(); } else if (rig.ceset || !rig.T?.ad) sakla(); /* (98) ölünce tutuş katmanı çalışmaz: düşme klibi bitince eski ayakta poz geri gelip cesedi doğrultuyordu */
    // Yeni kayıtlarda ilk karışımı el IK'sından önce yap. Sonradan karışırsa eller silahtan ayrılır.
    else if (yerHareketi(rig) && g < 1) {
      sakla();
      const u = 1 - yum(g);
      P.L.forEach(([o, p, q]) => { o.position.lerp(p, u); o.quaternion.slerp(q, u); });
    }
    return x; }; // klip saati hep işler (adım sesi, süreler)
  kok.updateMatrixWorld = function (f) { koy(); return asil.call(this, f); };
  // koşu karesinin tutuşu bittikten sonra: girişte donuk duruştan karışır, sonuç çıkış için saklanır. false: bu karede canlı değil
  rig.donukCanli = () => canli; rig.donukSon = () => { if (!canli || !P) return; const yer = yerHareketi(rig); if (!yer || g >= 1) sakla(); const u = yer ? 0 : 1 - yum(g); if (u > 0) { P.L.forEach(([o, p, q]) => { o.position.lerp(p, u); o.quaternion.slerp(q, u); }); P.W.forEach(([w, m]) => { mat(w.matrix, m, u); w.matrixWorldNeedsUpdate = true; }); }
    if (yer) zemin(kare); asil.call(kok, true);
    if (sabitKare !== kare) { sabitKare = kare; sabit.uygula(sonDt); }
    S ||= { L: P.L.map(() => [new Vector3(), new Quaternion()]), W: P.W.map(() => new Matrix4()) }; P.L.forEach(([o], i) => { S.L[i][0].copy(o.position); S.L[i][1].copy(o.quaternion); }); P.W.forEach(([w], i) => S.W[i].copy(w.matrix)); asil.call(kok, true); }; }

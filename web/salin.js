// SON CEPHE – koşu üslubu: gerçek koşu kaydının üstüne binen ek hareket. Silahsız koşuda kollar gövdenin yanında, dirsek hafif kırık, öne arkaya az sallanır (istek 109);
// gövde gidilen yöne bütünüyle döner; zıplama kalkış → tepe → iniş diye akar; koşarken yere inince adım bozulmadan dizler çöker.
// Oyuncu, takım arkadaşı, rakip ve botlarda aynı kod çalışır (kavrama.js tutus içinden); ağa ek veri gitmez. Zaman klibin evresinden, hız kökün yer değiştirmesinden okunur.
import * as THREE from './lib/three.module.js';
import { serbest62 } from './anim62.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, clamp = (x, a, b) => x < a ? a : x > b ? b : x, ss = (a, b, x) => { x = clamp((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
const X = new V3(1, 0, 0), Y = new V3(0, 1, 0), Z = new V3(0, 0, 1), _a = new V3(), _b = new V3(), _c = new V3(), _d = new V3(), _e = new V3(), _f = new V3(), _q = new Q4(), _q1 = new Q4(), _q2 = new Q4(), _qr = new Q4(), I = new Q4();
const PI = Math.PI, sar = a => Math.atan2(Math.sin(a), Math.cos(a)), DUR = /^(Idle|Rifle_Hold|Pistol_Hold|Fire_Rifle|Pistol_Fire|Reload_Rifle|Pistol_Reload|Crouch_Idle)$/, AYAKTA = /^(Idle|Rifle_|Pistol_|Fire_|Reload_|Walk_|Run_|Sprint_|Crouch_|Hit_|Jump_Land|Yarali_|Kask_|Silah_)/;
let ZEMIN = null; export function zeminKur(f) { ZEMIN = f; } // (x, z, y) → ayağın altındaki yükseklik; merdiven, yokuş ve kaldırım için
const KOSU = { Sprint_F: 1, Rifle_Sprint: 1, Run_F: .82 }, YAN = ['Left', 'Right'];
// Yönler kök uzayında ve karakterin solu için: +X dışa (sol), +Y yukarı, +Z öne. Sağ taraf X'te aynalanır.
const KOL = { on: { UpperArm: [.17, -.94, .30], LowerArm: [-.02, -.58, .81] }, orta: { UpperArm: [.19, -.98, -.06], LowerArm: [.04, -.80, .60] }, arka: { UpperArm: [.21, -.89, -.41], LowerArm: [.08, -.95, .30] } };
// zıplama: kalkışta bir kol başın yanına kalkar, öteki yana açılır; öndeki diz yükselir, arkadaki bacak geride uzanır. İnerken bacaklar yere uzanır
const HAVA = { kalk: { ust: { UpperArm: [.88, .0, .44], LowerArm: [-.22, .76, .62] }, alt: { UpperArm: [.84, -.36, -.40], LowerArm: [.52, -.80, .20] }, on: { UpperLeg: [.12, -.58, .80], LowerLeg: [.05, -.84, -.54] }, arka: { UpperLeg: [.07, -.90, -.43], LowerLeg: [.04, -.66, -.75] } },
  in: { ust: { UpperArm: [.90, -.22, .36], LowerArm: [.10, -.02, 1] }, alt: { UpperArm: [.88, -.42, -.20], LowerArm: [.50, -.62, .60] }, on: { UpperLeg: [.12, -.82, .56], LowerLeg: [.05, -.98, -.16] }, arka: { UpperLeg: [.10, -.97, -.12], LowerLeg: [.04, -.84, -.54] } } };
const INIS = { UpperArm: [.80, -.52, .06], LowerArm: [.46, -.62, .62] };
function dondur(b, eksen, ang) { if (!(Math.abs(ang) > 1e-5)) return; b.parent.getWorldQuaternion(_q).invert(); _f.copy(eksen).applyQuaternion(_q).normalize(); b.quaternion.premultiply(_q1.setFromAxisAngle(_f, ang)); b.updateMatrixWorld(true); }
// kemiği, ucu verilen kök-uzayı yönüne bakacak biçimde w kadar çevirir (burulma korunur)
function yonelt(b, uc, yon, w) { if (w < .004) return; b.getWorldPosition(_a); uc.getWorldPosition(_b); _b.sub(_a).normalize(); _c.copy(yon).normalize().applyQuaternion(_qr); _q2.setFromUnitVectors(_b, _c); if (w < 1) _q2.slerpQuaternions(I, _q2.clone(), w); b.parent.getWorldQuaternion(_q); b.quaternion.premultiply(_q1.copy(_q).invert().multiply(_q2).multiply(_q)); b.updateMatrixWorld(true); }
const kar3 = (o, p, q, k, s) => o.set((p[0] + (q[0] - p[0]) * k) * s, p[1] + (q[1] - p[1]) * k, p[2] + (q[2] - p[2]) * k);
function bacakIK(U, L, F, hedef) { U.getWorldPosition(_a); L.getWorldPosition(_b); F.getWorldPosition(_c); const ab = _a.distanceTo(_b), bc = _b.distanceTo(_c), m = clamp(_a.distanceTo(hedef), Math.abs(ab - bc) + 1e-4, (ab + bc) * .998), c0 = Math.acos(clamp(_d.subVectors(_a, _b).normalize().dot(_e.subVectors(_c, _b).normalize()), -1, 1)), c1 = Math.acos(clamp((ab * ab + bc * bc - m * m) / (2 * ab * bc), -1, 1)); _f.crossVectors(_d, _e); { const s = Math.max(0, .35 - _f.length()); if (s > 0) _f.addScaledVector(_dz.copy(X).applyQuaternion(_qr), -s); } /* bacak neredeyse düzken diz yönü kaybolur: diz gövdenin önüne bükülür, tek karede yana dönmez */ dondur(L, _f.clone().normalize(), c1 - c0);
  F.getWorldPosition(_c); _d.subVectors(_c, _a).normalize(); _e.subVectors(hedef, _a).normalize(); const an = Math.acos(clamp(_d.dot(_e), -1, 1)); _f.crossVectors(_d, _e); if (_f.lengthSq() > 1e-12) dondur(U, _f.clone().normalize(), an); }
const _dz = new V3(), SINIF = k => k.startsWith('Prone') ? 2 : k.startsWith('Crouch') || k === 'Revive_Kneel' ? 1 : k === 'Jump_Air' ? 3 : k === 'Downed_Crawl' ? 4 : 0, AYAK = [new V3(), new V3()], AYAKQ = [new Q4(), new Q4()], _y = new V3(), _hp = new V3(), _u = new V3();

// Ali: kalça ve bacak kaydı çalışır. Silahlı yürüyüşte omurga,
 // kalçanın dönüşünü tersine çevirerek aynı hazır duruşu korur.
export const sabitAdim = (r, n) => r.kar === 'Ali' && !r.kolRig && !r.hv &&
  !r.holstered && !r.yok && !r.silahGizli && !r.bmb && !r.yum && !(r.bicakT > 0) &&
  /^(Walk_[FLRB]|Run_[FB]|Crouch_(Walk_[FLRB]|Idle))$/.test(n);
function omurgaKur(r) {
  const tracks = r.clips?.S_Bekle?.tracks;
  if (!tracks) return null;
  const oku = n => new Q4().fromArray(tracks.find(t => t.name === n + '.quaternion').values);
  return { bel: oku('Hips').multiply(oku('Spine')), ust: ['Chest','UpperChest','Neck','Head'].map(n => [n, oku(n)]) };
}
// (71) Ali'de kalça, gövde ve bacak tek yöne bakar: sağa, sola, çapraz giderken bacaklar gövdenin altında ayrıca dönmez. Kalçanın yönü sabittir;
// gidiş yönü değişince yalnız adımın yönü değişir: ayağın kendi orta yerinden uzaklığı gidilen yöne çevrilir, ayak ve diz ileri bakmayı sürdürür.
// Yön kökün yer değiştirmesinden okunur: rakipte, takım arkadaşında ve botta da aynı işler, ağa ek veri gitmez.
const TEK = /^(?:(?:Walk|Run|Sprint|Crouch_Walk)_([FLRB])|Rifle_Sprint|Crouch_Idle)$/, KAYIT_YON = { F: 0, B: Math.PI, L: Math.PI / 2, R: -Math.PI / 2 }, YANKAYIT = /_(Sol|Sag)[OK]?(_B)?$/, KALCA = { dik: 0, cok: 0 }, AYAK_AC = .22 /* (74) çömelirken ayak ucu en çok bu kadar dışa bakar */, AYAK0 = [new V3(), new V3()], DAR = { orta: .24, yarim: .30, sik: 2.5 }; // DAR: yana giderken iki ayağın yana açıklığı orta ± yarim metredir (bacak açılmaz, makas yapmaz); sik: kısalan adımın saniyedeki en çok döngüsü
// kısalan yana adım daha sık atılır (anim62.js okur)
export const adimSik = (rig, hiz, sure) => { const e = rig.sl?.ty; if (!e || !e.w || !(e.dar < 1)) return hiz; const h = Math.abs(hiz); return Math.sign(hiz || 1) * Math.max(h, Math.min(h / e.dar, DAR.sik * sure)); };
function ayakOrta(rig, cl) { const H = rig.bones.Hips, T = n => cl.tracks.find(t => t.name === n)?.values, hq = T('Hips.quaternion'), hp = T('Hips.position'), M = new THREE.Matrix4().copy(rig.root.matrixWorld).invert().multiply(H.parent.matrixWorld);
  const iz = [[], []], orta = YAN.map((y, yi) => { const K = ['UpperLeg', 'LowerLeg'].map(n => rig.bones[y + '_' + n]), F = rig.bones[y + '_Foot'], uq = T(y + '_UpperLeg.quaternion'), lq = T(y + '_LowerLeg.quaternion'), fq = T(y + '_Foot.quaternion'), P = rig.bones[y + '_Toes'], u2 = new V3(), o = new V3(), v = new V3(), q = new Q4(); if (!hq || !uq || !lq) return null; const n = Math.max(1, hq.length / 4 - 1);
    for (let i = 0; i < n; i++) { v.copy(F.position).applyQuaternion(q.fromArray(lq, i * 4)).add(K[1].position).applyQuaternion(q.fromArray(uq, i * 4)).add(K[0].position).applyQuaternion(q.fromArray(hq, i * 4)); if (hp) v.add(_u.fromArray(hp, i * 3)); else v.add(H.position); o.add(v.applyMatrix4(M)); iz[yi].push(v.x, v.z); if (fq && P) { u2.copy(P.position).applyQuaternion(q.fromArray(fq, i * 4)).applyQuaternion(q.fromArray(lq, i * 4)).applyQuaternion(q.fromArray(uq, i * 4)).applyQuaternion(q.fromArray(hq, i * 4)).transformDirection(M); if (!(v.y >= o.alt)) { o.alt = v.y; o.uc = Math.atan2(u2.x, u2.z); } } } /* uc: basan ayağın baktığı yön */ return o.divideScalar(n); });
  // ac: kaydın kendi gidiş ekseninde (yana kayıtta x, ileri kayıtta z) iki ayağın ortalamadan en çok ne kadar ayrıldığı
  if (orta[0] && orta[1]) { const j = YANKAYIT.test(cl.name) ? 0 : 1, f = j ? orta[0].z - orta[1].z : orta[0].x - orta[1].x; let en = 0; for (let i = j; i < iz[0].length; i += 2) en = Math.max(en, Math.abs(iz[0][i] - iz[1][i] - f)); orta.ac = en; } return orta; }
function tekYon(rig, E, klip, dx, dz, d, ilk) { const m = rig.kar === 'Ali' && !rig.kolRig && !rig.hv && !rig.climb ? TEK.exec(klip) : null, e = E.ty ||= { w: 0, c: 1, s: 0, o: null, kay: 0, say: {}, d: 0 }, k = h => ilk ? 1 : 1 - Math.exp(-d * h); e.w += ((m ? 1 : 0) - e.w) * k(12); if (!m) { if (e.w < .01) { e.w = 0; e.o = null; e.c = 1; e.s = 0; } return e.w > 0 ? e : null; }
  const cl = rig.cur.getClip(), ky = KAYIT_YON[YANKAYIT.test(cl.name) ? m[1] : m[1] === 'B' ? 'B' : 'F'], o = e.say[cl.name] ||= ayakOrta(rig, cl); if (!o[0] || !o[1]) return null; if (!e.o) e.o = o.map(v => v.clone()); else e.o.forEach((v, i) => v.lerp(o[i], k(12)));
  if (Math.hypot(dx, dz) > .3 * d) { const t = Math.atan2(dx, dz) - rig.root.rotation.y - ky; e.hc = Math.cos(t); e.hs = Math.sin(t); e.hy = Math.abs(Math.sin(t + ky)); } if (e.hc !== undefined) { e.c += (e.hc - e.c) * k(12); e.s += (e.hs - e.s) * k(12); e.yan = (e.yan || 0) + (e.hy - (e.yan || 0)) * k(12); } // sağdan sola geçerken adım küçülür, sonra öteki yana açılır: ayak savrulmaz
  e.ac = e.ac === undefined ? o.ac : e.ac + (o.ac - e.ac) * k(12); e.dar = Math.min(1, DAR.yarim / Math.max(.01, e.ac * (e.yan || 0))); if (!(Math.hypot(dx, dz) > .3 * d)) e.hy = 0; { const c = klip.startsWith('Crouch') ? 1 : 0; e.cok = (e.cok ?? c) + (c - (e.cok ?? c)) * k(12); e.uc ||= [0, 0]; for (let i = 0; i < 2; i++) { const h = c && o[i].uc !== undefined ? sar((i ? -AYAK_AC : AYAK_AC) - o[i].uc) : 0; e.uc[i] += (h - e.uc[i]) * k(12); } } e.hedef = klip.startsWith('Crouch') ? KALCA.cok : KALCA.dik; e.ayak = YANKAYIT.test(cl.name) ? 1 : 0; return e; }
export function salinim(rig, T, klip, dt, lod) { const B = rig.bones, kok = rig.root, a = rig.cur, E = rig.sl ||= { w: 0, s: 0, c: 1, yon: 0, hw: 0, k: 1, cok: 9, hava: false, on: 1, x: kok.position.x, y: kok.position.y, z: kok.position.z, v: 0, vy: 0, py: new V3(1e9), pa: new V3(), yaz: null, ani: null }; if (!B.Hips || !a) return E; const ilk = dt > 1; const d = clamp(dt, 1 / 240, .25), k = r => ilk ? 1 : 1 - Math.exp(-d * r);
  // önceki karede yazılan bacak ve kalça geri alınır (karıştırıcı değişmeyen değeri yeniden yazmaz)
  const L = E.L ||= YAN.flatMap(y => ['UpperLeg', 'LowerLeg', 'Foot'].map(n => B[y + '_' + n])).filter(Boolean); if (!E.yaz) { E.yaz = L.map(() => new Q4(9, 9, 9, 9)); E.ani = L.map(() => new Q4()); } for (let i = 0; i < L.length; i++) { const q = L[i].quaternion; if (q.x === E.yaz[i].x && q.y === E.yaz[i].y && q.z === E.yaz[i].z && q.w === E.yaz[i].w) q.copy(E.ani[i]); else E.ani[i].copy(q); } if (B.Hips.position.equals(E.py)) B.Hips.position.copy(E.pa); else E.pa.copy(B.Hips.position);
  const p = kok.position, dx = p.x - E.x, dy = p.y - E.y, dz = p.z - E.z; E.x = p.x; E.y = p.y; E.z = p.z; if (!ilk && dx * dx + dy * dy + dz * dz < 9) { E.v += (Math.hypot(dx, dz) / d - E.v) * k(10); E.vy += (dy / d - E.vy) * k(22); }
  const sabit = sabitAdim(rig, klip), ty = tekYon(rig, E, klip, dx, dz, d, ilk);
  const bos = !!rig.holstered || !!rig.yok, ak = serbest62(rig), kg = KOSU[klip] || 0, cl = a.getClip(), hafif = klip === 'Run_F' && cl.name.endsWith('Yuru'), u = kg ? (a.time / cl.duration - (cl.userData?.ev || 0)) * 6.2832 : 0; if (kg) { E.s = Math.sin(u); E.c = Math.cos(u); }
  const el = rig.yum || rig.bicakT > 0 ? .35 : 1, hw = kg && bos && !ak ? (hafif ? .55 : kg) * el : 0; E.w += (hw - E.w) * k(9); E.sw = (E.sw || 0) + ((klip === 'Rifle_Sprint' && !ak ? 1 : 0) - (E.sw || 0)) * k(9);
  // silah eldeyken koşu (nişan ve ateş yokken): gövde öne eğilir, omuzlar adıma karşı döner; yana koşarken bütün üst gövde o yöne döner ve yatar
  const sk = !sabit && !bos && !ak && !rig.nisanda && !rig.yum && (klip === 'Run_F' || klip === 'Jump_Air' && !rig.hv && E.v > 1.5) ? 1 : 0; E.tk = (E.tk || 0) + (sk - (E.tk || 0)) * k(rig.nisanda ? 18 : 9);
  // gövde gidilen yöne döner: silahsız koşuda ve silahlı deparda; nişan alırken ve ateş ederken göğüs yine nişana bakar
  const yon = sabit || rig.nisanda || rig.yum ? 0 : klip === 'Rifle_Sprint' || (kg && (bos || ak)) ? .9 : bos && klip === 'Jump_Air' ? E.yon : bos && /^Walk/.test(klip) ? .5 : sk ? (klip === 'Jump_Air' ? E.yon : .28) : 0; const tekG = rig.kar === 'Ali' && !rig.kolRig && !rig.hv && (AYAKTA.test(klip) || /^Prone_/.test(klip)); if (!tekG) E.yon += (yon - E.yon) * k(rig.nisanda ? 18 : 8);
  // (73) Ali'nin bütün vücudu gidilen yöne tek parça döner (açı: game.js, legYaw): omuz ve silah kalçayla gelir, baş bakılan yere yakın kalır. Nişan alırken üst gövde nişandadır. (80) Sürünürken de böyledir
  if (tekG) E.yon += ((rig.nisanda ? 0 : 1) - E.yon) * k(18);
  E.cm = (E.cm || 0) + ((bos && !ak && klip.startsWith('Crouch') ? 1 : 0) - (E.cm || 0)) * k(9); // silahsız çömelme: gövde dik
  E.eg = (E.eg || 0) + ((!hvEg(klip, rig) ? rig.egil || 0 : 0) - (E.eg || 0)) * k(9); // sağa/sola eğilme (belden): +1 sağ
  if (sabit && B.Spine) {
    const poz = E.aliPoz ||= omurgaKur(rig);
    if (poz) {
      const agirlik = E.aliW = (E.aliW || 0) + (1 - (E.aliW || 0)) * k(22);
      _q.copy(B.Hips.quaternion).invert().multiply(poz.bel);
      B.Spine.quaternion.slerp(_q, agirlik);
      for (const [n, q] of poz.ust) if (B[n]) B[n].quaternion.slerp(q, agirlik);
      E.tk = 0;
    }
  } else E.aliW = 0;
  // hava ve iniş
  const hv = klip === 'Jump_Air' && !rig.hv; if (hv && !E.hava) { E.on = E.s > 0 ? 0 : 1; E.kos = clamp(E.v / 4.5, .3, 1); E.k = 1; } if (!hv && E.hava && E.v > 2 && !rig.hv) E.cok = 0; E.hava = hv; E.cok += d; E.hw += ((hv && !cl.userData?.a62 ? 1 : 0) - E.hw) * k(hv ? 12 : 10); if (hv) E.k += (clamp(E.vy / 4.4, -1, 1) - E.k) * k(12);
  const cok = kg || klip.startsWith('Walk') ? ss(0, .09, E.cok) * (1 - ss(.15, .48, E.cok)) : 0; E.ck = cok;
  // yerinde dönüş: kök döndükçe ayaklar sırayla kalkıp basar
  const ry = kok.rotation.y, dn0 = E.ry === undefined || ilk ? 0 : Math.abs(sar(ry - E.ry)); E.ry = ry; E.dw = (E.dw || 0) + (Math.min(6, dn0 / d) - (E.dw || 0)) * k(14); E.dn = (E.dn || 0) + dn0 / .60; E.ad = (E.ad || 0) + ((DUR.test(klip) && E.v < .4 ? ss(.4, 2, E.dw) : 0) - (E.ad || 0)) * k(10);
  // merdiven / yokuş: iki ayağın altındaki yükseklik (yalnız yakındaki karakterlerde)
  const G = E.g ||= [0, 0]; let zem = 0; if (ZEMIN && lod === 0 && !rig.hv && AYAKTA.test(klip) && E.on3) { const sy = Math.sin(ry) * .26, cy = Math.cos(ry) * .26, y0 = ZEMIN(p.x, p.z, p.y); if (Math.abs(y0 - p.y) < .07 && (Math.abs(ZEMIN(p.x + sy, p.z + cy, p.y) - y0) > .012 || Math.abs(ZEMIN(p.x - sy, p.z - cy, p.y) - y0) > .012)) zem = 1; } E.on3 = true; E.zem = zem;
  const yer = zem || Math.abs(G[0]) > .004 || Math.abs(G[1]) > .004;
  // ayak kilidi: yere basan ayağın ucu, basış bitene kadar dünyada bastığı noktada kalır (yürümeye başlarken, dönerken, dururken kayma olmaz)
  const KL = E.kl ||= [0, 1].map(() => ({ on: false, x: 0, z: 0, ox: 0, oz: 0, mn: 9 })), kil = lod === 0 && !ilk && !hv && !rig.hv && AYAKTA.test(klip) && (E.v > .12 || KL.some(q => Math.abs(q.ox) + Math.abs(q.oz) > .004)); if (!kil) KL.forEach(q => { q.on = false; q.ox = q.oz = 0; });
  { const s = SINIF(klip); if (E.sn !== undefined && s !== E.sn) { E.gz = s === 3 ? 0 : .7; } E.sn = s; if (E.gz > 0) E.gz -= d; } const gz = E.gz > 0 && lod < 2 && !ilk && !rig.hv && s3(klip);
  if (!ty && lod > 1 || !ty && !gz && E.w < .01 && E.hw < .01 && cok < .01 && E.sw < .01 && E.tk < .01 && E.ad < .02 && E.cm < .01 && Math.abs(E.eg) < .01 && !yer && !kil) { E.yaz.forEach(q => q.set(9, 9, 9, 9)); E.py.set(1e9, 0, 0); return E; }
  kok.updateMatrixWorld(true); kok.getWorldQuaternion(_qr); if (ty) kalcaKilit(rig, ty, d); const w = E.w, s = E.s, top = sabit ? 0 : Math.max(w, E.sw * .5, E.tk * .55);
  if (E.cm > .01 && B.Spine && B.Neck) { B.Spine.getWorldPosition(_a); B.Neck.getWorldPosition(_b); _b.sub(_a).normalize(); _c.copy(Z).applyQuaternion(_qr); _c.y = 0; _c.normalize(); const eg = Math.atan2(_b.dot(_c), _b.y), ax = X.clone().applyQuaternion(_qr), f = Math.min(0, .52 - eg) * E.cm; for (const n of ['Spine', 'Chest']) if (B[n]) dondur(B[n], ax, f * .5); if (B.Neck) dondur(B.Neck, ax, -f * .28); for (const y of YAN) if (B[y + '_UpperArm']) { dondur(B[y + '_UpperArm'], ax, -f * .55); if (B[y + '_LowerArm']) dondur(B[y + '_LowerArm'], ax, -.35 * E.cm); } }
  // 1) gövde: omuzlar adıma karşı döner, basan ayağın üstüne yaslanır, koşunca öne eğilir; baş karşıya bakmayı sürdürür
  const ex = _hp.copy(X).applyQuaternion(_qr).clone(), ez = _hp.copy(Z).applyQuaternion(_qr).clone(), dn = s * .20 * top * (1 - E.hw), yt = E.c * .055 * top * (1 - E.hw), one = .10 * top * (1 - E.hw) + .16 * E.hw + .24 * cok;
  for (const [n, o] of [['Spine', .4], ['Chest', .35], ['UpperChest', .25]]) if (B[n]) { dondur(B[n], Y, dn * o); dondur(B[n], ez, yt * o); dondur(B[n], ex, one * o); } if (B.Head) { dondur(B.Head, Y, -dn * .85); dondur(B.Head, ez, -yt * .8); dondur(B.Head, ex, -one * .8); }
  // 2) kollar (yalnız eller boşken)
  E.bm = (E.bm || 0) + ((rig.bmb ? 1 : 0) - (E.bm || 0)) * k(14); const by = 1 - E.bm; // elde bomba varken kollar atış duruşundadır
  if (bos && !rig.yum && by > .01) for (const y of YAN) { const sg = y === 'Left' ? 1 : -1, f = -sg * s, U = B[y + '_UpperArm'], A = B[y + '_LowerArm'], H = B[y + '_Hand']; if (!U || !A || !H) continue; const kw = Math.min(1, w * (hafif ? 1.75 : 1)) * .97 * (1 - E.hw) * (1 - cok * .8) * by;
    if (kw > .01) { const g = f >= 0 ? KOL.on : KOL.arka, m = Math.pow(Math.abs(f), .85); yonelt(U, A, kar3(_y, KOL.orta.UpperArm, g.UpperArm, m, sg), kw); yonelt(A, H, kar3(_y, KOL.orta.LowerArm, g.LowerArm, m, sg), kw); }
    if (E.hw > .01) { const t = (y === 'Right') === (E.on === 1) ? 'ust' : 'alt', j = 1 - ss(-.8, .75, E.k), gn = .45 + .55 * E.kos; for (const [n, b, c] of [['UpperArm', U, A], ['LowerArm', A, H]]) yonelt(b, c, kar3(_y, HAVA.kalk[t][n], HAVA.in[t][n], j, sg), E.hw * .92 * gn * by); }
    if (cok > .01) { yonelt(U, A, kar3(_y, INIS.UpperArm, INIS.UpperArm, 0, sg), cok * .8 * by); yonelt(A, H, kar3(_y, INIS.LowerArm, INIS.LowerArm, 0, sg), cok * .8 * by); } }
  // 3) bacaklar: havada öndeki diz yukarıda, arkadaki geride
  if (E.hw > .01) { const j = 1 - ss(-.9, .6, E.k), gn = E.hw * (.25 + .7 * E.kos); YAN.forEach((y, i) => { const sg = i ? -1 : 1, t = i === E.on ? 'on' : 'arka', U = B[y + '_UpperLeg'], A = B[y + '_LowerLeg'], F = B[y + '_Foot']; if (!U || !A || !F) return; yonelt(U, A, kar3(_y, HAVA.kalk[t].UpperLeg, HAVA.in[t].UpperLeg, j, sg), gn); yonelt(A, F, kar3(_y, HAVA.kalk[t].LowerLeg, HAVA.in[t].LowerLeg, j, sg), gn); }); }
  // 4) ayaklar: inişte kalça çöker, ayaklar koşu adımındaki yerinde kalır; merdiven ve yokuşta her ayak kendi basamağına basar; yerinde dönerken adım atılır
  if (cok > .01 || E.ad > .02 || yer || kil || ty || Math.abs(E.eg) > .01) { const F = YAN.map(y => B[y + '_Foot']); F.forEach((f, i) => { f.getWorldPosition(AYAK[i]); f.getWorldQuaternion(AYAKQ[i]); }); if (ty) adimYonu(rig, ty); B.Hips.getWorldPosition(_hp); const by = B.Left_UpperLeg.getWorldPosition(_u).distanceTo(B.Left_LowerLeg.getWorldPosition(_y)); let dus = cok * by * .72;
    if (kil) YAN.forEach((y, i) => { const t = B[y + '_Toes'], q = KL[i]; if (!t) return; t.getWorldPosition(_u); if (ty) ucTasi(ty, i, _u); const h = _u.y - p.y; q.mn = Math.min(q.mn + d * .05, h); const bas = !(ty && ty.dar < .98) && h < q.mn + (/^Crouch_/.test(klip) ? .036 : .022) && E.ad < .3, o2 = KL[1 - i]; if (q.st > 0) { q.st -= d; q.on = false; AYAK[i].y += Math.sin(clamp(1 - q.st / .2, 0, 1) * PI) * .07; } else if (!bas) q.on = false; else if (!q.on) { q.on = true; q.x = _u.x + q.ox; q.z = _u.z + q.oz; }
      if (q.on) { q.ox = q.x - _u.x; q.oz = q.z - _u.z; const m = Math.hypot(q.ox, q.oz); if (m > .32 || E.v < .4 && m > .05 && !(o2.st > 0)) { q.on = false; q.st = .2; } } if (!q.on) { const f = 1 - k(15); q.ox *= f; q.oz *= f; } AYAK[i].x += q.ox; AYAK[i].z += q.oz; });
    YAN.forEach((y, i) => { let h = 0; if (zem) { const t = B[y + '_Toes'] || F[i]; t.getWorldPosition(_u); if (ty) ucTasi(ty, i, _u); const ux = _u.x - AYAK[i].x, uz = _u.z - AYAK[i].z; h = clamp(Math.max(ZEMIN(AYAK[i].x, AYAK[i].z, p.y), ZEMIN(_u.x + ux * .7, _u.z + uz * .7, p.y)) - p.y, -.42, .42); } G[i] += (h - G[i]) * k(h > G[i] ? 34 : 18); }); dus -= Math.min(G[0], G[1], 0); for (let i = 0; i < 2; i++) AYAK[i].y += G[i] + Math.max(0, Math.sin((E.dn + i) * PI)) * .11 * E.ad;
    _hp.y -= dus + .02 * E.ad; if (Math.abs(E.eg) > .01) { const h = _qr2(rig, _qr), n = by * .19 * E.eg; _hp.x -= Math.cos(h) * n; _hp.z += Math.sin(h) * n; _hp.y -= Math.abs(E.eg) * by * .05; } B.Hips.position.copy(B.Hips.parent.worldToLocal(_hp)); B.Hips.updateMatrixWorld(true);
    YAN.forEach((y, i) => { bacakIK(B[y + '_UpperLeg'], B[y + '_LowerLeg'], F[i], AYAK[i]); F[i].parent.getWorldQuaternion(_q).invert(); F[i].quaternion.copy(_q.multiply(AYAKQ[i])); F[i].updateMatrixWorld(true); }); }
  // 5) duruş değişirken (yatma, kalkma, çömelme, iniş) ayak yere girmez: ayaktayken diz bükülür, yatarken bacak kalçadan geriye uzanır
  if (gz) { B.Hips.getWorldPosition(_a); (B.Neck || B.Head).getWorldPosition(_b); const yk = 1 - ss(.35, .85, _b.sub(_a).normalize().y); /* gövde ne kadar yatık */ for (let tur = 0; tur < 2; tur++) YAN.forEach(y => { const U = B[y + '_UpperLeg'], A = B[y + '_LowerLeg'], F = B[y + '_Foot'], P = B[y + '_Toes']; if (!U || !A || !F) return; F.getWorldPosition(_u); let g = p.y + .085 - _u.y; if (P) { P.getWorldPosition(_y); g = Math.max(g, p.y + .03 - _y.y); } if (g < .004) return; const gi = g * (1 - yk);
    if (gi > .002) { F.getWorldQuaternion(_fq); _u.y += gi; bacakIK(U, A, F, _u.clone()); F.parent.getWorldQuaternion(_q).invert(); F.quaternion.copy(_q.multiply(_fq)); F.updateMatrixWorld(true); g -= gi; F.getWorldPosition(_u); } if (g < .002) return;
    U.getWorldPosition(_a); _b.subVectors(_u, _a); const l = _b.length(), ny = clamp(_b.y + g, -l * .999, l * .999); _c.set(_b.x, 0, _b.z).normalize().add(_dz.copy(Z).applyQuaternion(_qr).setY(0).normalize().multiplyScalar(-.3)).normalize().multiplyScalar(Math.sqrt(l * l - ny * ny)); _c.y = ny; _b.normalize(); _c.normalize(); _e.crossVectors(_b, _c); if (_e.lengthSq() > 1e-10) dondur(U, _e.clone().normalize(), Math.acos(clamp(_b.dot(_c), -1, 1))); }); }
  for (let i = 0; i < L.length; i++) E.yaz[i].copy(L[i].quaternion); E.py.copy(B.Hips.position); return E; }
// kalça hedef yöne döner, omurga ve bacağın dünyadaki açısı değişmez (ayaklar adimYonu'nda yerine konur)
function kalcaKilit(rig, e, d) { const B = rig.bones; e.F ||= YAN.map(y => B[y + '_Foot']); AYAK0.forEach((v, i) => B[YAN[i] + '_Foot'].getWorldPosition(v)); e.q ||= [new Q4(), new Q4()]; YAN.forEach((y, i) => B[y + '_Foot'].getWorldQuaternion(e.q[i])); B.Left_UpperLeg.getWorldPosition(_a); B.Right_UpperLeg.getWorldPosition(_b); _a.sub(_b);
  const y = Math.atan2(_a.x, _a.z) - PI / 2 - rig.root.rotation.y; e.d = sar(e.hedef - y) * e.w; if (B.Spine) B.Spine.getWorldQuaternion(_fq); dondur(B.Hips, Y, e.d); if (B.Spine) { B.Hips.getWorldQuaternion(_q).invert(); B.Spine.quaternion.copy(_q.multiply(_fq)); B.Spine.updateMatrixWorld(true); }
  e.don = (e.don || 0) + (e.ayak * e.d - (e.don || 0)) * (1 - Math.exp(-d * 12)); }
const _r = new V3(), _w = new V3();
function adimYonu(rig, e) { const kok = rig.root; const oz = e.o[0].z - e.o[1].z, ayr = Math.max(0, .26 - oz) * .5 * Math.min(1, Math.abs(e.s)) * e.w; /* yana adımda sol ayak önden, sağ ayak arkadan geçer (kalça da hafif sağa dönük): bacaklar birbirine girmez */ rig.bones.Hips.getWorldPosition(_w); kok.worldToLocal(_w); for (let i = 0; i < 2; i++) { const o = e.o[i]; kok.worldToLocal(_r.copy(AYAK0[i])); const x = _r.x - o.x, z = _r.z - o.z, X1 = (x * e.c + z * e.s) * e.dar + (i ? -.5 : .5) * (DAR.orta - (e.o[0].x - e.o[1].x)) * (e.yan || 0), Z1 = z * e.c - x * e.s; _r.x += (X1 - x) * e.w; _r.z += (Z1 - z) * e.w + (i ? -1 : 1) * ayr; if (e.cok > .01) { /* ayakların orta yeri de kalçayla döner: bacaklar düz karşıya bakar */ const a = e.d * e.cok, c = Math.cos(a), n = Math.sin(a), ox = o.x - _w.x, oz = o.z - _w.z; _r.x += ox * c + oz * n - ox; _r.z += oz * c - ox * n - oz; } AYAK[i].copy(kok.localToWorld(_r)); (e.son ||= [new V3(), new V3()])[i].copy(AYAK[i]); AYAKQ[i].copy(_q1.setFromAxisAngle(Y, e.don + e.uc[i] * e.w)).multiply(e.q[i]); } }
// ayak ucu: kemik kalçayla birlikte döndü, yeni ayak yerine ve yönüne taşınır
function ucTasi(e, i, v) { const F = e.F[i]; F.getWorldPosition(_w); v.sub(_w); F.getWorldQuaternion(_q2).invert(); v.applyQuaternion(_q2).applyQuaternion(AYAKQ[i]).add(e.son[i]); }
const _fq = new Q4(), s3 = k => /^(Prone|Crouch|Revive|Downed|Idle|Rifle_|Pistol_|Fire_|Reload_|Walk_|Run_|Jump_Land)/.test(k);
const hvEg = (klip, rig) => !!rig.hv || /^(Prone|Jump_Air|Climb|Pencere|Swim|Vehicle|Seat|Death|Down|Free|Para|Roll|Takla)/.test(klip), _qr2 = (rig, q) => Math.atan2(2 * (q.w * q.y + q.x * q.z), 1 - 2 * (q.y * q.y + q.x * q.x)) + (rig.legYaw || 0);
// belden eğilme: ayaklar yerinde, omurga yana kıvrılır, baş ufka yakın kalır. Gövde çözümünden sonra
const EGIL = [['Spine', .31], ['Chest', .29], ['UpperChest', .20], ['Neck', -.17], ['Head', -.27]];
// Gövde dik durur (istek 90): boyun ile bel arasındaki eğim bakılan yöne göre ölçülür; yana yatış en çok 3°, öne eğim duruşa göre sınırlı. Bilerek eğilme (sağa/sola) ve hava/yatış dışarıda.
const COMEL_EG = .60; // (84) Ali çömelince ve çömelmiş giderken gövde öne eğilir, baş siperin altında kalır (~34°)
const EGIK = .19, EGIK_Y = .22, EGIK_K = .29, EGIK_B = .24; // (90) giderken gövde silaha doğru eğik: silahlı yürüyüş ~13°, silahlı koşu ~17°, silahsız koşu ~14°; bacaklar dik (dik90.js). Eskisi: yürürken ve koşarken daha az: yön değişince gövde savrulmaz; (80) Ali'nin eli silahlıyken ayakta gövdesi silaha doğru hafif eğik (~11°); silahsız ve çömelmişken dik
const KOLIN = { Left: 1.45, Right: 1.15 }, YANA = .05, _dk = new V3();
export function dikGovde(rig, klip, bak, dt) { const B = rig.bones, E = rig.sl; if (!E || !B.Spine || !B.Neck) return; const h = !hvEg(klip, rig) && klip !== 'One_Atil' && !rig.climb && !rig.aliT?.on ? 1 : 0; E.dk = (E.dk ?? h) + (h - (E.dk ?? h)) * (1 - Math.exp(-Math.min(dt, .25) * 9)); if (E.dk < .02) return;
  const s = Math.sin(bak), c = Math.cos(bak); B.Spine.getWorldPosition(_a); B.Neck.getWorldPosition(_b); _b.sub(_a); const yan = Math.atan2(_b.x * c - _b.z * s, _b.y), on = Math.atan2(_b.x * s + _b.z * c, _b.y), co = klip.startsWith('Crouch'), sil = !rig.holstered && !rig.yok && !rig.yum && !(rig.bicakT > 0) && !rig.bmb, hz = klip === 'Rifle_Sprint' || klip === 'Sprint_F', kos = /^Run_/.test(klip);
  // silah eldeyken sırt hep biraz öne eğik (istek 109, 114): üst gövde silahın üstüne eğilir; dururken ve yürürken ~23°, koşarken ~27°, hızlı koşuda ~31°; baş karşıya bakar
  // (75) Ali silahlı, silahsız ve çömelmişken dik durur, yalnız koşarken belli belirsiz öne; iniş ve öteki karakterler eskisi gibi
  const dik = rig.kar === 'Ali' && !rig.kolRig && /^(Idle|Rifle_|Pistol_|Walk_|Run_|Sprint|Crouch|Fire_|Reload_)/.test(klip), ak = serbest62(rig), dk = (kos || hz) && !(sil && !co) ? EGIK_B : co ? COMEL_EG : sil && !co ? (kos || hz ? EGIK_K : /^Walk_/.test(klip) ? EGIK_Y : EGIK) : .02;
  const al = dik ? dk : ak ? .21 : sil && !co ? (hz ? .55 : kos ? .48 : .40) : -.08; E.al = (E.al ?? al) + (al - (E.al ?? al)) * (1 - Math.exp(-Math.min(dt, .25) * 7)); const ust = Math.max(E.al + .03, dik ? 0 : ak ? .33 : co ? .62 : hz ? .30 : kos ? .20 : .13);
  // Elle eğilme bundan sonra uygulanır. Çömelirken yana yatmayı sıfırla.
  const duz = (co && rig.kar === 'Ali' && !rig.kolRig) || sabitAdim(rig, klip);
  const fy = duz ? -yan : clamp(yan, -YANA, YANA) - yan, fo = on > ust ? ust - on : on < E.al ? E.al - on : 0; if (Math.abs(fy) > .002) dondur(B.Spine, _dk.set(s, 0, c), -fy * E.dk); if (Math.abs(fo) > .002) dondur(B.Spine, _dk.set(c, 0, -s), fo * E.dk); if (B.Head && Math.abs(fo) > .002) dondur(B.Head, _dk.set(c, 0, -s), -fo * E.dk * (fo > 0 ? .85 : .75));
  // Silahlı koşuda göğsü tüfeğe yaklaştır. El IK'si bu pozdan sonra çözülür.
  const kosEg = dik && sil && rig.weapon && !rig.silahGizli && !rig.nisanda &&
    !(rig.T?.rl >= 0 && rig.T.rl < 1) && (hz || klip === 'Run_F');
  E.kosEg = (E.kosEg || 0) + ((kosEg ? 1 : 0) - (E.kosEg || 0)) * (1 - Math.exp(-dt * 12));
  if (dik && E.kosEg > .001) {
    const w = E.kosEg * E.dk;
    dondur(B.Spine, _dk.set(c, 0, -s), .07 * w);
    dondur(B.Neck, _dk.set(c, 0, -s), .035 * w);
  }
  // silahsız çömelmede kayıt tüfek tutar gibi elleri yüze kaldırır: kollar göğsün altına iner
  E.kolIn = (E.kolIn || 0) + ((dik && co && ak && /^Ali_Crouch/.test(rig.cur?.getClip().name || '') ? 1 : 0) - (E.kolIn || 0)) * (1 - Math.exp(-Math.min(dt, .25) * 9)); if (E.kolIn > .01) for (const y of YAN) if (B[y + '_UpperArm']) dondur(B[y + '_UpperArm'], _dk.set(c, 0, -s), KOLIN[y] * E.kolIn * E.dk); }
// (80) Ayakta duruş: iki bacak dümdüz iner, ayaklar yan yana, tabanlar yere tam basar ve ileri bakar. Dönen değer: kalçanın yükselmesi (m); silah da o kadar taşınır
const DIZ = { ara: .13, ac: .10, bilek: .121, uc: .042, boy: .9965, ust: [new V3(.429, -.507, .747), new V3(.684, -.507, .525)] /* tabanın yukarı yönü, ayak kemiğinin kendi ekseninde (bağlama duruşundan) */ }; // ölçüler karakterin kendi ölçeğinde
export function dikBacak(rig) { const B = rig.bones, kok = rig.root; if (!B.Hips || !YAN.every(y => B[y + '_UpperLeg'] && B[y + '_LowerLeg'] && B[y + '_Foot'] && B[y + '_Toes'])) return 0; kok.updateMatrixWorld(true); kok.getWorldQuaternion(_qr);
  const ol = kok.matrixWorld.elements[5], hx = kok.worldToLocal(B.Hips.getWorldPosition(new V3())), hedef = YAN.map((y, i) => kok.localToWorld(new V3(hx.x + (i ? -DIZ.ara : DIZ.ara), DIZ.bilek, hx.z - .018)));
  let dy = 9; YAN.forEach((y, i) => { B[y + '_UpperLeg'].getWorldPosition(_a); B[y + '_LowerLeg'].getWorldPosition(_b); B[y + '_Foot'].getWorldPosition(_c); const n = (_a.distanceTo(_b) + _b.distanceTo(_c)) * DIZ.boy, d = Math.hypot(_a.x - hedef[i].x, _a.z - hedef[i].z); dy = Math.min(dy, hedef[i].y + Math.sqrt(Math.max(0, n * n - d * d)) - _a.y); });
  if (!(Math.abs(dy) < .3)) return 0; B.Hips.position.copy(B.Hips.parent.worldToLocal(B.Hips.getWorldPosition(new V3()).add(new V3(0, dy, 0)))); B.Hips.updateMatrixWorld(true);
  YAN.forEach((y, i) => { const F = B[y + '_Foot']; bacakIK(B[y + '_UpperLeg'], B[y + '_LowerLeg'], F, hedef[i]); F.updateMatrixWorld(true); F.getWorldPosition(_a); B[y + '_Toes'].getWorldPosition(_b); _b.sub(_a); const boy = _b.length(), dus = (DIZ.bilek - DIZ.uc) * ol, a = i ? -DIZ.ac : DIZ.ac, yat = Math.sqrt(Math.max(.0001, boy * boy - dus * dus)); const ist = new V3(Math.sin(a) * yat, 0, Math.cos(a) * yat).applyQuaternion(_qr); ist.y = -dus; ist.normalize(); const taban = (u, v) => { const n = new V3().crossVectors(u, v).normalize(); return new THREE.Matrix4().makeBasis(u, new V3().crossVectors(n, u), n); }, L = taban(B[y + '_Toes'].position.clone().normalize(), DIZ.ust[i]), W = taban(ist, new V3(0, 1, 0)); F.parent.getWorldQuaternion(_q).invert(); F.quaternion.setFromRotationMatrix(W.multiply(L.transpose())).premultiply(_q); F.updateMatrixWorld(true); });
  return dy; }
// (70) Kalça verilen yere (dünya) taşınır, ayaklar bastığı yerde ve açıda kalır: gövde sabitlenirken adımı yalnız bacaklar atar
const _ky = new V3();
export function kalcaTasi(rig, hedef) { const B = rig.bones, F = YAN.map(y => B[y + '_Foot']); rig.root.getWorldQuaternion(_qr); F.forEach((f, i) => { f.getWorldPosition(AYAK[i]); f.getWorldQuaternion(AYAKQ[i]); });
  B.Hips.position.copy(B.Hips.parent.worldToLocal(_ky.copy(hedef))); B.Hips.updateMatrixWorld(true);
  YAN.forEach((y, i) => { bacakIK(B[y + '_UpperLeg'], B[y + '_LowerLeg'], F[i], AYAK[i]); F[i].parent.getWorldQuaternion(_q).invert(); F[i].quaternion.copy(_q.multiply(AYAKQ[i])); F[i].updateMatrixWorld(true); }); }
export function egilGovde(rig) { const E = rig.sl; if (!E || !(Math.abs(E.eg) > .01)) return 0; rig.root.getWorldQuaternion(_q2); const h = _qr2(rig, _q2), f = _y.set(Math.sin(h), 0, Math.cos(h)).clone(); for (const [n, a] of EGIL) if (rig.bones[n]) dondur(rig.bones[n], f, a * E.eg); return E.eg; }
// baş, gövde gidilen yöne dönse de bakılan yöne çevrilir (gövde çözümünden sonra)
export function basCevir(rig, ly) { const B = rig.bones, E = rig.sl; if (!E || !B.Head || Math.abs(ly * E.yon) < .01) return; const h = clamp(ly * E.yon, -1.15, 1.15) * .72 * (1 - .45 * (E.tk || 0)); if (B.Neck) dondur(B.Neck, Y, h * .45); dondur(B.Head, Y, h * .55); }

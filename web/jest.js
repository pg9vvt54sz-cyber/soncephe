// SON CEPHE – sosyal hareketler (selam, el sallama, zafer, danslar): çark menüsü, oynatma ve asker selamı klibi.
// Hareketler gerçek kayıttır (sosyalklip.js); yalnız asker selamının kol pozu iskelete göre çözülür. Maçta herkes görür (klip numarası ağdan gider), lobide takım görür.
import * as THREE from './lib/three.module.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion;
const I = d => `<svg viewBox="0 0 48 48" aria-hidden="true" fill="none" stroke="currentColor" stroke-width="3.4" stroke-linecap="round" stroke-linejoin="round">${d}</svg>`, BAS = (x, y) => `<circle cx="${x}" cy="${y}" r="4.6" fill="currentColor" stroke="none"/>`;
// [klip, ad, süre (0: döngü, sn), simge]
export const JEST = [
  ['Asker_Selami', 'Asker selamı', 2.3, I(BAS(24, 10) + '<path d="M24 18v14M24 32l-5 12M24 32l5 12M24 20l-7 9M24 20l9-2-5-7"/>')],
  ['El_Salla', 'El salla', 0, I(BAS(22, 11) + '<path d="M22 19v14M22 33l-5 11M22 33l5 11M22 21l-8 8M22 21l9-5 3-9M38 5l3 2M39 11h4"/>')],
  ['Zafer', 'Zafer', 0, I(BAS(24, 13) + '<path d="M24 21v13M24 34l-6 10M24 34l6 10M24 23l-9-6-2-10M24 23l9-6 2-10"/>')],
  ['Emote_Yes', 'Onayla', 0, I(BAS(24, 10) + '<path d="M24 18v14M24 32l-5 12M24 32l5 12M24 21l-9 6M24 21l8 5 6-6M33 8l3 3 6-6"/>')],
  ['Emote_Dance', 'Dans', 6, I(BAS(26, 9) + '<path d="M25 17l-3 14M22 31l-8 5 2 8M22 31l9 5-1 8M25 19l-9 4-6-5M25 19l8 5 6-5"/>')],
  ['Dans_Tavuk', 'Tavuk dansı', 0, I(BAS(24, 13) + '<path d="M24 21v10M24 31l-8 5 1 8M24 31l8 5-1 8M24 23l-10-3 4 8M24 23l10-3-4 8"/>')],
  ['Dans_Salsa', 'Salsa', 0, I(BAS(20, 10) + '<path d="M21 18l3 13M24 31l-11 6-3 7M24 31l10 4 6 8M21 20l-8 6-5-4M21 20l10 1 6-8"/>')],
  ['Perende', 'Perende', 0, I('<circle cx="24" cy="33" r="4.4" fill="currentColor" stroke="none"/><path d="M24 26V16M24 26l-10 16M24 26l10 16M24 16L11 8M24 16l13-8"/>')],
  // yalnız Firavun X giyene görünür (sıra numarası sona eklendi: eski sürüm tanımadığını yok sayar)
  ['Firavun_Selami', 'Firavun Selamı', 0, I(BAS(24, 15) + '<path d="M24 23v12M24 35l-5 10M24 35l5 10M15 25l9 6 9-6M24 3v3M14 6l2 3M34 6l-2 3"/>'), 'firavun'],
  // yalnız maçta: durarak yapılır; yürüme, ateş, nişan, şarjör anında keser
  ['Silah_Incele', 'Silahı incele', 3.2, I('<path d="M5 20h27l3-4h8v7h-7l-4 5h-8l-3 9h-7l2-9H5z"/><path d="M36 34a8 8 0 0 0 7-8M43 26l-3 2M43 26l2 3"/>'), 'mac'],
  ['Kask', 'Kask tak / çıkar', 1.28, I('<path d="M9 29a15 15 0 0 1 30 0v4H9z"/><path d="M24 14v7M9 33l-3 3M39 33l3 3M18 40l6-4 6 4"/>'), 'mac'],
  // (87) yalnız mumya kıyafetleri: lobiye gelince kendiliğinden oynar (A.mumya)
  ['Mumya_Selami', 'Mumya', 0, I(BAS(17, 11) + '<path d="M17 19v14M17 33l-5 11M17 33l5 11M17 21h24M17 26h21M13 7l9 2M12 12l10 1"/>'), 'mumya']];
let MACTA = () => true; const uygun = (j, r) => !j[4] || (j[4] === 'mac' ? MACTA() : j[4] === 'mumya' ? /^mumya/.test(r?.kosId || '') : r?.kosId === j[4]);
// Firavun Selamı: iki gerçek kayıttan kurulur – kollar göğüste çapraz (Lobby_FoldArms) → kollar göğe (Zafer kaydının kolları) → yine çapraz. Bacak, gövde ve baş ilk kayıttan gelir (ayak kaymaz).
export function firavunKlip(o) { const A = o.Lobby_FoldArms, Z = o.Zafer; if (!A || !Z) return null; const SR = 3.2, N = Math.round(SR * 24), T = Array.from({ length: N + 1 }, (_, i) => SR * i / N), ss = (a, b, x) => { x = Math.min(1, Math.max(0, (x - a) / (b - a))); return x * x * x * (x * (x * 6 - 15) + 10); }, KOL = /^(Left|Right)_(Shoulder|UpperArm|LowerArm|Hand|Thumb|Index|Middle|Ring|Pinky)/, q = new Q4(), h = new Q4(), tr = [];
  for (const t of A.tracks) { const f = t.createInterpolant(), z = KOL.test(t.name) && t.name.endsWith('.quaternion') ? Z.tracks.find(x => x.name === t.name) : /^(Spine|Chest|UpperChest)\.q/.test(t.name) ? 0 : null, v = [], g = z ? z.createInterpolant() : null, sag = /^Right/.test(t.name) ? .07 : 0;
    for (const s of T) { const a = f.evaluate(Math.min(s * .8, A.duration)); if (!g) { v.push(...a.slice ? Array.from(a) : a); continue; } const w = ss(.75 + sag, 1.35 + sag, s) * (1 - ss(2.2 + sag, 2.8 + sag, s)); q.fromArray(a); h.fromArray(g.evaluate(Math.min(.88 + Math.min(1.5, Math.max(0, s - .9)) * .13, Z.duration))); v.push(...q.slerp(h, w).toArray()); }
    tr.push(new t.constructor(t.name, T, v)); }
  const y = new THREE.AnimationClip('Firavun_Selami', SR, tr); y.userData = { lib: 1, natZ: 0 }; return y; }
// asker selamı: bekleme pozundan sağ el kask siperinin kenarına gider, kısa durur, iner
export function selamKlip(idle, kaynak) {
  const kok = kaynak.clone(true), K = {}; kok.traverse(o => { if (o.isBone) K[o.name] = o; }); const mx = new THREE.AnimationMixer(kok), a = mx.clipAction(idle); a.play(); mx.update(0); kok.updateMatrixWorld(true);
  const U = K.Right_UpperArm, F = K.Right_LowerArm, H = K.Right_Hand, B = K.Head, orta = K.Right_MiddleProximal, isa = K.Right_IndexProximal, ser = K.Right_PinkyProximal; if (!U || !F || !H || !B || !orta) return null; const P = o => o.getWorldPosition(new V3()), q0 = [U, F, H].map(o => o.quaternion.clone());
  const dunya = (b, dq) => { const p = b.parent.getWorldQuaternion(new Q4()); b.quaternion.premultiply(p.clone().invert().multiply(dq).multiply(p)); b.updateMatrixWorld(true); }, yon = (b, uc, h) => dunya(b, new Q4().setFromUnitVectors(P(uc).sub(P(b)).normalize(), h.clone().normalize()));
  const s = P(U), bas = P(B), bo = s.distanceTo(P(F)), on = P(F).distanceTo(P(H)), k = (bo + on) / .54, hd = bas.clone().add(new V3(-.150, .055, .075).multiplyScalar(k)); // elin duracağı yer: siperin sağ kenarı
  const d = Math.min(hd.distanceTo(s), (bo + on) * .995), e = hd.clone().sub(s).normalize(), c = Math.acos(THREE.MathUtils.clamp((bo * bo + d * d - on * on) / (2 * bo * d), -1, 1)); let dis = new V3(-1, -.25, .12); dis.addScaledVector(e, -dis.dot(e)).normalize(); // dirsek yana açık
  yon(U, F, e.clone().multiplyScalar(Math.cos(c)).addScaledVector(dis, Math.sin(c))); yon(F, H, hd.clone().sub(P(F)));
  { const x = P(orta).sub(P(H)).normalize(), y = P(isa).sub(P(ser)); y.addScaledVector(x, -y.dot(x)).normalize(); const M = new THREE.Matrix4().makeBasis(x, y, new V3().crossVectors(x, y)), x2 = P(H).sub(P(F)).normalize().lerp(new V3(.55, .45, .30).normalize(), .55).normalize(), y2 = new V3(.15, .75, .62); y2.addScaledVector(x2, -y2.dot(x2)).normalize(); const N = new THREE.Matrix4().makeBasis(x2, y2, new V3().crossVectors(x2, y2)); dunya(H, new Q4().setFromRotationMatrix(N).multiply(new Q4().setFromRotationMatrix(M).invert())); }
  const q1 = [U, F, H].map(o => o.quaternion.clone()), T = [], SR = 2.3, ss = (a, b, x) => { x = Math.min(1, Math.max(0, (x - a) / (b - a))); return x * x * (3 - 2 * x); }; for (let i = 0; i <= 34; i++) T.push(SR * i / 34);
  const tr = idle.tracks.filter(t => !/^Right_(UpperArm|LowerArm|Hand)\.q/.test(t.name)).map(t => { const n = t.getValueSize(), v = Array.from(t.values.slice(0, n)); return new t.constructor(t.name, [0, SR], [...v, ...v]); });
  [U, F, H].forEach((o, i) => { const v = []; for (const t of T) { const w = ss(0, .38, t) * (1 - ss(1.75, 2.2, t)); v.push(...q0[i].clone().slerp(q1[i], w).toArray()); } tr.push(new THREE.QuaternionKeyframeTrack(o.name + '.quaternion', T, v)); });
  const y = new THREE.AnimationClip('Asker_Selami', SR, tr); y.userData = { lib: 1, natZ: 0 }; return y; }
// içecek kutusu: sağ avuçta, yalnız içme klibi oynarken görünür
let KUTU = null; const _a = new V3(), _b = new V3(), _c = new V3(), _d = new V3(), _m = new THREE.Matrix4(), _q = new Q4();
export function icecek(rig) { const ac = rig.curName === 'Icecek' && !rig.silahGizli; if (!ac) { if (rig.kutu) rig.kutu.visible = false; return; } const B = rig.bones, H = B.Right_Hand, o = B.Right_MiddleProximal, i = B.Right_IndexProximal, s = B.Right_PinkyProximal; if (!H || !o || !i || !s) return;
  if (!rig.kutu) { KUTU ||= { g: new THREE.CylinderGeometry(.031, .031, .125, 14), m: new THREE.MeshStandardMaterial({ color: 0x1f6fe0, metalness: .55, roughness: .32 }), k: new THREE.CylinderGeometry(.0315, .0315, .03, 14), n: new THREE.MeshStandardMaterial({ color: 0xffd23a, metalness: .4, roughness: .4 }) }; const g = rig.kutu = new THREE.Group(); g.add(new THREE.Mesh(KUTU.g, KUTU.m), new THREE.Mesh(KUTU.k, KUTU.n)); g.matrixAutoUpdate = false; rig.root.add(g); }
  H.getWorldPosition(_a); o.getWorldPosition(_b); i.getWorldPosition(_c); s.getWorldPosition(_d); const ileri = _b.clone().sub(_a).normalize(), ust = _c.sub(_d); ust.addScaledVector(ileri, -ust.dot(ileri)).normalize(); const avuc = new V3().crossVectors(ileri, ust); const m = _a.lerp(_b, .95).addScaledVector(avuc, .043); _m.makeBasis(ileri, ust, avuc).setPosition(m); rig.root.updateMatrixWorld(true); rig.kutu.matrix.copy(rig.root.matrixWorld).invert().multiply(_m); rig.kutu.matrixWorldNeedsUpdate = true; rig.kutu.visible = true; }

export function jestKur(C) { const { $ } = C, k = document.createElement('div'); k.id = 'jestP'; k.setAttribute('role', 'dialog'); k.setAttribute('aria-label', 'Hareketler');
  k.innerHTML = `<div class="jeC"><button class="jeK" aria-label="Kapat">✕</button>${JEST.map((j, i) => { return `<button class="jeB" data-i="${i}">${j[3]}<span>${j[1]}</span></button>`; }).join('')}</div>`; document.body.append(k); const lob = () => { const s = document.getElementById('lobUst'); if (!s) return void setTimeout(lob, 200); { const b = document.createElement('button'); b.id = 'lbJest'; b.setAttribute('aria-label', 'Emoji: selam, dans'); b.innerHTML = '<svg viewBox="0 0 48 48" aria-hidden="true" fill="none" stroke="currentColor" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"><circle cx="24" cy="24" r="18.5"/><path d="M15.500 28c1.600 5 4.700 7.300 8.500 7.300s6.900-2.300 8.500-7.300z" fill="currentColor"/><circle cx="17.500" cy="19" r="2.700" fill="currentColor" stroke="none"/><circle cx="30.500" cy="19" r="2.700" fill="currentColor" stroke="none"/></svg><span>Emoji</span>'; b.addEventListener('click', () => A.ac()); document.getElementById('lobby').append(b); /* (121) Global mesaj kutusunun sağında */ } }; setTimeout(lob, 0);
  // çarkta yalnız kullanılabilen hareketler dizilir (kıyafete özel olan ancak o kıyafet giyiliyken)
  const diz = r => { const L = [...k.querySelectorAll('.jeB')].filter(b => { const u = uygun(JEST[+b.dataset.i], r); b.style.display = u ? '' : 'none'; return u; }); L.forEach((b, n) => { const a = n / L.length * 6.28319 - 1.5708; b.style.left = (50 + Math.cos(a) * 37).toFixed(1) + '%'; b.style.top = (50 + Math.sin(a) * 37).toFixed(1) + '%'; }); }, benRig = () => C.durum() === 'lobby' ? C.lobi()?.rig : C.oyuncu()?.rig; diz(null);
  MACTA = () => C.durum() !== 'lobby'; const A = { liste: JEST, get acik() { return k.classList.contains('on'); } };
  // durarak yapılan kısa iş (silah inceleme, kask): kamera değişmez, silah ya da şarjör beklemez
  A.is = (p, klip, sure) => { if (!A.olur(p) || !p.rig.clips[klip] || p.reload > 0 || p.shotT > 0 || p.curSpeed > .1) return false; p.rig.play(klip, .16, p.rig.clips[klip].duration / sure, true); if (p.rig.cur) p.rig.cur.time = 0; p.jest = { i: -1, k: klip, t: 0, T: sure - .04 }; return true; };
  A.incele = p => { if (!p || p.jest?.k === 'Silah_Incele') return false; if (p.holstered || p.gun === 'YOK' || p.bicakta) { C.msg('Önce silahı eline al', 1.2); return false; } if (!A.olur(p)) { C.msg('Ayakta ve dururken yapılır', 1.2); return false; } return A.is(p, 'Silah_Incele', JEST[9][2]); }; let son = 0, acT = 0;
  A.ac = v => { const on = v ?? !A.acik; if (on) { const p = C.oyuncu(); if (C.durum() !== 'lobby' && !A.olur(p)) return C.msg('Ayakta ve yerdeyken yapılır', 1.2); acT = performance.now(); diz(benRig()); } k.classList.toggle('on', on); };
  A.olur = p => !!p && p.alive && !p.su && !p.downed && !p.vehicle && !p.climb && !p.heal && p.state === 'ground' && p.onGround && p.stance === 0 && !(p.knifeT > 0) && !p.nd;
  A.yap = i => { const j = JEST[i]; if (!j) return; A.ac(false); if (C.durum() === 'lobby') { const l = C.lobi(); if (!l || !uygun(j, l.rig) || !l.rig.clips[j[0]]) return; A.oynat(l.rig, i); l.emoteT = A.sure(l.rig, i); l.rotH = 0; C.yay([i, ++son]); return; }
    const p = C.oyuncu(); if (j[4] === 'mac') return void (j[0] === 'Kask' ? C.kask(p) : A.incele(p)); if (!A.olur(p) || !p.rig.clips[j[0]] || !uygun(j, p.rig)) return; p.reload = 0; A.oynat(p.rig, i); p.jest = { i, t: 0, T: A.sure(p.rig, i), fpp: p.fpp }; p.fpp = false; C.birak(); };
  A.firavun = l => { if (l?.rig?.kosId !== 'firavun' || !l.rig.clips.Firavun_Selami) return false; A.yap(8); return true; }; // lobide karaktere dokununca
  document.addEventListener('kostumGiyildi', e => { if (e.detail !== 'firavun') return; let n = 0; const b = () => { const l = C.durum() === 'lobby' && C.lobi(); if (!l || l.rig.kosId !== 'firavun') return; if (l.rig.kosM) A.yap(8); else if (++n < 40) setTimeout(b, 150); }; setTimeout(b, 120); }); // yeni giyilince bir kez
  // (87) mumya: lobiye her gelişte ve kıyafet giyilince bir kez, karaktere dokununca yeniden
  let muR = '', muT = 0; A.mumya = (l, dokun) => { const s = performance.now(), ara = s - muT > 1500; if (!dokun) { muT = s; if (ara) muR = ''; } const r = l?.rig, k = r?.kosId || ''; if (!/^mumya/.test(k) || !r.clips.Mumya_Selami) { if (!dokun) muR = ''; return false; } if (!dokun && (l.kim || !r.kosM || muR === k)) return false; muR = k; A.yap(11); return true; };
  A.sure = (r, i) => JEST[i][2] || (r.clips[JEST[i][0]]?.duration || 2) - .12;
  A.oynat = (r, i) => { const j = JEST[i], dongu = j[0] === 'Emote_Dance'; if (r.curName === j[0]) r.cur.time = 0; r.play(j[0], .2, 1, !dongu); };
  // maçta her kare: hareket, ateş, zıplama, hasar keser. true: hareket sürüyor
  A.adim = (p, dt, kes) => { const e = p.jest; if (!e) return false; e.t += dt; if (kes || e.t >= e.T || !A.olur(p) || p.hp < (e.hp ??= p.hp)) { p.jest = null; if (e.fpp !== undefined) p.fpp = e.fpp; return false; } return true; };
  let uz = null; A.uzak = (gid, je, r) => { if (!je || !r) return; uz ||= new Map(); const e = uz.get(gid); if (e === je[1]) return; uz.set(gid, je[1]); if (e === undefined && je[1] > 1) return; const i = je[0] | 0; if (JEST[i] && r.clips[JEST[i][0]]) { A.oynat(r, i); r.jeT = A.sure(r, i); } };
  // çark açıkken öteki butonlar çalışır: çarkın dışına basınca çark kapanır, basılan yer yine işini yapar
  document.addEventListener('pointerdown', e => { if (A.acik && performance.now() - acT > 120 && !e.target.closest?.('.jeC,#bJest,#lbJest')) A.ac(false); }, true);
  k.addEventListener('pointerdown', e => { e.stopPropagation(); e.preventDefault(); if (performance.now() - acT < 120) return; const b = e.target.closest('.jeB'); if (b) return A.yap(+b.dataset.i); if (e.target === k || e.target.closest('.jeK')) A.ac(false); });
  k.addEventListener('click', e => { if (e.detail === 0) { const b = e.target.closest('.jeB'); b ? A.yap(+b.dataset.i) : e.target.closest('.jeK') && A.ac(false); } }); // klavye ve ekran okuyucu
  for (const t of ['touchstart', 'touchend']) k.addEventListener(t, e => e.stopPropagation(), { passive: true });
  return A; }

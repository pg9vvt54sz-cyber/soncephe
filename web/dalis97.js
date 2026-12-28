// SON CEPHE – (97) suya dalma, nefes, su altı görüntüsü ve yön hareketleri: geri/yan yüzme, geri/yan sürünme, yaralıyken geri gitme, yatarken şarjör değiştirme.
// Yön ve derinlik kökün yer değiştirmesinden okunur: oyuncuda, takım arkadaşında, rakipte ve botta aynı kod çalışır, ağa ek veri gitmez.
import * as THREE from './lib/three.module.js';
const V3 = THREE.Vector3, Q4 = THREE.Quaternion, kis = (x, a, b) => x < a ? a : x > b ? b : x, ss = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
const _q = new Q4(), _q1 = new Q4(), _x = new V3(), F = new V3(), R = new V3(), Y = new V3(0, 1, 0);
const dondur = (b, e, a) => { if (!b || !(Math.abs(a) > 1e-4)) return; b.parent.getWorldQuaternion(_q).invert(); _x.copy(e).applyQuaternion(_q).normalize(); b.quaternion.premultiply(_q1.setFromAxisAngle(_x, a)); b.updateMatrixWorld(true); };

// ---- gidiş yönü (gövdeye göre): on ileri, yan sağa, dik yukarı (m/sn). geri: gövdenin tersine gidiyor
const YONLU = /^(Swim_|Downed_Crawl|Prone_|Yarali_Yuru)/;
function olc(rig, klip, dt) { const p = rig.root.position, E = rig.y97 ||= { x: p.x, y: p.y, z: p.z, on: 0, yan: 0, dik: 0, geri: false, t: 0, eg: 0, ya: 0, sr: 0, ge: 0, b: null }, dx = p.x - E.x, dy = p.y - E.y, dz = p.z - E.z; E.x = p.x; E.y = p.y; E.z = p.z; E.t = performance.now(); if (dx * dx + dy * dy + dz * dz > 4) return E;
  const y = rig.root.rotation.y, s = Math.sin(y), c = Math.cos(y), k = 1 - Math.exp(-dt * 9), v = (o, h) => { E[o] += (h / dt - E[o]) * k; }; v('on', dx * s + dz * c); v('yan', dz * s - dx * c); v('dik', dy); const h = Math.hypot(E.on, E.yan); E.h = h; E.geri = h > .15 && E.on / h < (E.geri ? -.25 : -.5); return E; }
// klip ters mi oynasın (anim62.js seçicisi sorar). Oyuncunun kendisinde yön joystick'ten bilinir (rig.geri97)
export const geri97 = r => r.geri97 !== undefined ? !!r.geri97 : !!r.y97?.geri && performance.now() - r.y97.t < 500;

// ---- bacaklar bu katmana aittir: her karede önce eski hâline döner (karıştırıcı değişmeyen kemiği yeniden yazmaz)
const BACAK = ['Left_UpperLeg', 'Left_LowerLeg', 'Right_UpperLeg', 'Right_LowerLeg'];
export function once97(rig) { const L = rig.y97?.b; if (!L || !L.on) return; L.on = false; for (const o of L) if (o.b.quaternion.equals(o.y)) o.b.quaternion.copy(o.a); }
const bacak = (rig, E, f) => { const L = E.b ||= BACAK.map(n => rig.bones[n]).filter(Boolean).map(b => ({ b, a: new Q4(), y: new Q4() })); for (const o of L) o.a.copy(o.b.quaternion); f(rig.bones); for (const o of L) o.y.copy(o.b.quaternion); L.on = true; };

// ---- gövde katmanı: tutuştan (silah ve el çözümünden) hemen önce çalışır (kavrama.js)
export function yon97(rig, T, klip, dt) { if (!YONLU.test(klip)) { if (rig.y97) { rig.y97 = null; } return; }
  const B = rig.bones, ilk = dt > 1; dt = kis(dt, 1 / 240, .25); const E = olc(rig, klip, dt), kr = rig.root.rotation.y, k = h => ilk ? 1 : 1 - Math.exp(-dt * h); F.set(Math.sin(kr), 0, Math.cos(kr)); R.set(-Math.cos(kr), 0, Math.sin(kr));
  const h = E.h || 0, yan = h > .15 ? kis(E.yan / h, -1, 1) * ss(.15, .5, h) : 0, a = rig.cur, u = a ? a.time / a.getClip().duration * Math.PI * 2 : 0;
  if (klip[0] === 'S') { // yüzme: gövde inerken baş aşağı, çıkarken yukarı bakar; yana giderken yan yüzer; geri giderken doğrulup suyu iter
    const f = klip === 'Swim_F', al = rig.root.position.y < (f ? -.8 : -1.75), g = geri97(rig), eg = f ? al || Math.abs(E.dik) > .5 ? kis(Math.atan2(E.dik, Math.max(h, .3)) * .95, -1.15, 1.15) + (g ? .55 : 0) : g ? .75 : 0 : al ? -.42 : 0;
    E.eg += (eg - E.eg) * k(4.5); E.ya += ((f && !g ? kis(yan * 1.7, -.85, .85) : 0) - E.ya) * k(5); dondur(B.Hips, R, E.eg); if (Math.abs(E.ya) > .01) { dondur(B.Hips, _x.set(0, 0, 0).add(F).applyAxisAngle(R, E.eg).clone(), E.ya); dondur(B.Head, F, -E.ya * .5); }
    if (f && E.eg > .35 && !g) dondur(B.Head, R, -E.eg * .35); return; }
  E.ya += (yan - E.ya) * k(7);
  const w = E.ya, m = Math.abs(w), rl = T && T.rl >= 0 && T.rl < 1 && !rig.holstered && klip[0] === 'P' ? T.rl : -1; E.sr += ((rl >= 0 ? ss(0, .1, rl) * (1 - ss(.86, .99, rl)) : 0) - E.sr) * k(12);
  E.ge += ((klip[0] !== 'Y' && h > .15 && (klip[0] === 'D' ? geri97(rig) : E.geri) ? 1 : 0) - E.ge) * k(7); if (klip === 'Yarali_Yuru' || m < .02 && E.sr < .01 && E.ge < .01) return;
  const gm = E.ge * (1 - m); if (gm >= .02) { // geri sürünme: göğüs hafif kalkar, dizler sırayla yana açılıp gövdeyi geri çeker
    const s = Math.sin(u), D = klip[0] === 'D' ? .35 : 1; dondur(B.Hips, Y, gm * .09 * s * D); dondur(B.Hips, F, gm * .05 * s * D); if (klip[0] === 'P' && rig.holstered) dondur(B.Chest, R, gm * .16);
    if (m < .02) bacak(rig, E, B => { for (const [n, y, q] of [['Right', 1, s], ['Left', -1, -s]]) { const a = gm * D * (.16 + .22 * q); dondur(B[n + '_UpperLeg'], Y, y * a); dondur(B[n + '_LowerLeg'], Y, -y * a * 1.2); } }); }
  if (m >= .02) { // yana sürünme: kalça gidilen yöne kayar, öndeki bacak açılıp yeri iter, arkadaki toplanır
    const s = Math.sin(u), y = Math.sign(w); dondur(B.Hips, F, w * .07 * s); dondur(B.Hips, Y, -w * .10 * s); if (klip === 'Downed_Crawl' || rig.holstered) { dondur(B.Spine, Y, w * .16); dondur(B.UpperChest, Y, w * .16); }
    bacak(rig, E, B => { const on = y > 0 ? 'Right' : 'Left', ar = y > 0 ? 'Left' : 'Right'; dondur(B[on + '_UpperLeg'], Y, y * m * (.34 + .30 * s)); dondur(B[on + '_LowerLeg'], Y, -y * m * (.30 + .30 * s)); dondur(B[ar + '_UpperLeg'], Y, y * m * (.10 - .16 * s)); }); }
  if (E.sr >= .01) { // yatarken şarjör: ağırlık sağ dirseğe geçer, sol omuz kalkar, sol diz yana çekilip destek olur; baş şarjöre bakar (basSarjor97)
    const g = E.sr * (h > .25 ? .45 : 1); dondur(B.Hips, F, g * .20); dondur(B.Spine, F, g * .10); dondur(B.Chest, F, g * .08); if (m < .02 && gm < .02) bacak(rig, E, B => { dondur(B.Left_UpperLeg, F, -g * .20); dondur(B.Right_UpperLeg, F, -g * .20); dondur(B.Left_UpperLeg, Y, -g * .62); dondur(B.Left_LowerLeg, Y, g * .95); }); } }
export function basSarjor97(rig, T) { const g = rig.y97?.sr || 0; if (g < .01) return; const kr = rig.root.rotation.y; R.set(-Math.cos(kr), 0, Math.sin(kr)); dondur(rig.bones.Head, R, -.34 * g); dondur(rig.bones.Head, Y, .20 * g); }

// ---- oyuncunun dalışı
export const DALIS = { en: 4.3, in: 1.35, cik: 1.7, sure: 30, dol: 4, zarar: 10, bas: .45 }; // en: en çok inilen derinlik (sunucunun kabul ettiği alt sınırın üstünde) · sure: nefes (sn) · zarar: nefes bitince saniyede can
export function dalisKur(C) { // C: { $, play, msg, baloncuk(p), suYuzu(altta), al(x, z), hasar(n), dokunmatik }
  const D = { in: 0, cik: 0, o2: 1, z: 0, bl: 0, soy: 0, gor: '', alt: false }, tut = { bCrouch: new Set(), bProne: new Set(), bJump: new Set() }; let kutu = null, ic = null;
  for (const id in tut) { const e = C.$(id); if (!e) continue; e.addEventListener('touchstart', v => { for (const t of v.changedTouches) tut[id].add(t.identifier); }, { passive: true }); } const sil = v => { for (const t of v.changedTouches) for (const id in tut) tut[id].delete(t.identifier); }; for (const n of ['touchend', 'touchcancel']) window.addEventListener(n, sil, { passive: true, capture: true });
  D.asagi = () => { D.in = .5; D.cik = 0; }; D.yukari = () => { D.cik = .5; D.in = 0; };
  const cubuk = () => { const s = D.o2 < .999 ? `${Math.ceil(D.o2 * 100)}` : ''; if (s === D.gor) return; D.gor = s; if (!kutu) { if (!s) return; kutu = document.createElement('div'); kutu.id = 'nefes97'; kutu.setAttribute('role', 'progressbar'); kutu.setAttribute('aria-label', 'Nefes'); kutu.style.cssText = 'position:absolute;left:50%;bottom:82px;transform:translateX(-50%);width:172px;pointer-events:none;font:600 11px/1 inherit;color:#eaf6ff;text-align:center;text-shadow:0 1px 2px rgba(0,0,0,.7);z-index:5'; kutu.innerHTML = '<span>Nefes</span><div style="height:6px;margin-top:4px;background:rgba(0,0,0,.45);overflow:hidden"><i style="display:block;height:100%;background:#7fd0ff"></i></div>'; ic = kutu.querySelector('i'); (C.$('hud') || document.body).appendChild(kutu); } kutu.style.display = s ? '' : 'none'; if (s) { ic.style.width = s + '%'; ic.style.background = D.o2 < .25 ? '#ff5a4a' : '#7fd0ff'; kutu.setAttribute('aria-valuenow', s); } };
  D.birak = p => { p.dalD = p.dalV = 0; D.in = D.cik = 0; D.suT = 0; for (const id in tut) tut[id].clear(); };
  // yeni can ya da yeni maç: nefes dolu başlar
  D.sifirla = p => { D.birak(p); D.o2 = 1; D.z = 0; cubuk(); };
  D.kare = (p, dt, g) => { // g: { keys, mv, my, hiz, derin }
    if (!p.su) { if (p.dalD || D.suT) D.birak(p); if (D.o2 < 1) { D.o2 = Math.min(1, D.o2 + dt / DALIS.dol); cubuk(); } return 0; }
    D.suT = (D.suT || 0) + dt; D.in -= dt; D.cik -= dt; const en = Math.min(DALIS.en, g.derin - (g.mv ? .75 : 1.5)), ina = D.in > 0 || tut.bCrouch.size || tut.bProne.size || g.keys.KeyC || g.keys.KeyZ, cika = D.cik > 0 || tut.bJump.size || g.keys.Space; p.dalD ||= 0; p.dalV ||= 0;
    if (D.suT > 1.4 && en > .9 && !D.soy) { D.soy = 1; C.msg(C.dokunmatik ? 'Dalmak için EĞİL’e, çıkmak için ZIPLA’ya basılı tut' : 'Dalmak için EĞİL, çıkmak için ZIPLA tuşuna basılı tut', 3.2); }
    let v = 0; if (cika) v = DALIS.cik; else if (ina && en > .6 && D.suT > 1.2) v = -DALIS.in; else if (p.dalD > .6 && g.mv && g.my > .3 && Math.abs(p.pitch) > .14) v = Math.sin(p.pitch) * g.hiz; else if (p.dalD > 0 && p.dalD < .6) v = .5;
    p.dalV += (v - p.dalV) * (1 - Math.exp(-dt * 6)); let d = p.dalD - p.dalV * dt; if (d > en) { d = Math.max(en, p.dalD - dt * 3); if (d > en + .02) ; else p.dalV = Math.max(0, p.dalV); } if (d <= 0) { d = 0; p.dalV = 0; } p.dalD = Math.max(0, d);
    const alt = p.dalD > (D.alt ? DALIS.bas - .1 : DALIS.bas); if (alt !== D.alt) { D.alt = alt; C.play('su_sicrama', null, alt ? .22 : .3, alt ? .72 : 1.12); }
    if (alt) { D.o2 = Math.max(0, D.o2 - dt / DALIS.sure); if ((D.bl -= dt) <= 0) { D.bl = .35 + Math.random() * .5; C.baloncuk(p); } if (D.o2 <= 0) { D.z += dt; if (D.z >= 1) { D.z -= 1; C.hasar(DALIS.zarar); } } else D.z = 0; if (D.o2 < .25 && !D.uy) { D.uy = 1; C.msg('Nefesin bitiyor · yüzeye çık', 2.4); } } else { D.z = 0; D.uy = 0; D.o2 = Math.min(1, D.o2 + dt / DALIS.dol); } cubuk(); return p.dalD; };
  // kameranın yüksekliği: oyuncu su altındayken kamera da su altında ve dibin üstünde kalır
  D.goz = p => .75 - p.dalD - 1.05 * ss(0, .9, p.dalD);
  D.kamera = (cam, p) => { if (!(p.dalD > .3)) return; const o = cam.position, ust = .75 - 1.1 * ss(.3, .8, p.dalD), dip = C.al(o.x, o.z) + .3; if (o.y > ust) o.y = ust; if (o.y < dip && dip < 0) o.y = dip; };
  // su altı görüntüsü: her karede updateSky'dan sonra çağrılır (sis ve ışık her karede yeniden kurulduğu için geri alma gerekmez)
  const RENK = new THREE.Color(), SIG = new THREE.Color('#2f8796'), DER = new THREE.Color('#0f3f52'); let onA = false;
  D.ortam = (scene, cam, sky, hemi, sun, su) => { const a = su && cam.position.y < 0; if (a !== onA) { onA = a; C.suYuzu(a); } D.altta = a; if (!a) return; const k = kis(-cam.position.y / 5, 0, 1); RENK.lerpColors(SIG, DER, k); scene.fog.color.copy(RENK); scene.fog.near = .8; scene.fog.far = 36 - 9 * k; /* (131) su berrak */ scene.background = RENK; scene.backgroundIntensity = 1; sky.visible = false; sun.intensity *= .55 - .25 * k; hemi.intensity *= 1.15 - .25 * k; hemi.color.lerp(SIG, .45); hemi.groundColor.lerp(DER, .5); };
  return D; }

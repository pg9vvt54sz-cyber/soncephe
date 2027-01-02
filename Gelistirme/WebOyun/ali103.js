// SON CEPHE – (103) Ali'nin hareketi: hareketMotoru.js oyunun dünyasına burada bağlanır. Eski joystick, eski hareket ve eski animasyon seçicisiyle bağı yoktur.
// Duruş olarak ayakta gidiş, çömelme (108), yere yatma ve sürünme (109), zıplama ve iniş (110), engelden geçme ve tırmanma (111) vardır; yüzme sonraki aşamalara aittir. Girdi: cubuk104.js.
import { hareketMotoru } from './hareketMotoru.js';
import { INIS } from './aliZip.js';
import { TIR, tirBasla, tirPlan, tirYer } from './aliTir.js';
import { surunHizi, yerdelik, SURUNME } from './aliYat.js';
// m/sn. Sunucunun yaya sınırı 10 m/sn (V/mac.js durumAl)
export const HIZ103 = Object.freeze({ kosu: 24 / 3.6, kosuBos: 25 / 3.6, hizli: 25.5 / 3.6, hizliBos: 26.5 / 3.6, geri: 5.7, geriBos: 6, /* (129) normal koşu eski KOŞ hızındadır; KOŞ biraz daha hızlıdır. geri: bakışa dönük giderken (geri geri, ateşin hemen ardından yan adım) */ ates: 4.1, nisan: 2.2, yarali: .9,
  comel: 2.3, comelBos: 2.5, comelHizli: 3.1, comelHizliBos: 3.3, comelAtes: 1.9, comelNisan: 1.4 }); // çömelik: depar ayağa kaldırmaz, yalnız sınırlı hızlandırır
// çömelme miktarına (0-1) göre gövde boyu: engel, merdiven altı
export const COMEL = Object.freeze({ boy: 1.6, boyC: 1.19, alt: 1.78, altC: 1.36, goz: 1.2 });
// (109) yatan gövdenin çarpışma hacmi: gövde boyunca dört daire (kalçaya göre ileri uzaklık, yarıçap; m)
export const YATAK = Object.freeze({ boy: .65, alt: .73, daire: [[.77, .22], [.22, .3], [-.36, .24], [-.86, .17]] });
// (110) kalkış çöküşü (sn: dururken, yürürken, koşarken), dururken zıplamanın yatay hızı (m/sn: ileri, yan, geri), inişten sonra yeniden zıplama arası, sert inişte yavaşlama süresi
export const ZIPLA = Object.freeze({ dur: .1, yuru: .07, kos: .05, ileri: 2.4, yan: 2.1, geri: 1.8, ara: .18, sert: .5, bekle: .9 });
const BOY = 2, SU = 1.15, HASAR = 11, sar = a => Math.atan2(Math.sin(a), Math.cos(a));

// C: { groundAt, boxTopAt, collide, kenar?(p, önce, dt), alti(p, boy, önce), tavan?(x, z, y), derin(x, z), ziplaTavan?(x, z, y), hasar(p, n), ses(ad, siddet), adim(p, hiz) }
export function ali103Kur(C) {
  const yer = { x: 0, y: 0, z: 0 }, G = { x: 0, z: 0, hiz: 0, zipla: 0, it: null }; let sure = 0, hzT = 0, hzD = false, bek = 0, tusT = 0, araT = 0, sertT = 0, sapK = 0, havada = false; let kim = null, yanG = false, sonT = 0, adimT = 0, geri = false, boyK = 0, yatK = 0, gvd = 0, dhiz = 0, donuk = false, kimY = null; const D1 = { x: 0, y: 0, z: 0 }, D2 = { x: 0, y: 0, z: 0 };
  // yatan gövde: baş, göğüs, kalça ve ayaklar ayrı ayrı engelden çıkarılır; kök toplam itmeyi alır. yon: başın baktığı yön
  const yatIt = (p, yon, boy) => { const sx = Math.sin(yon) * yatK, sz = Math.cos(yon) * yatK; let top = 0; for (let t = 0; t < 3; t++) { let it = 0; for (const [u, r] of YATAK.daire) { D1.x = p.x + sx * u; D1.z = p.z + sz * u; const g = zemin(D1.x, D1.z, p.y); D1.y = Math.max(p.y, Math.min(g, p.y + .45)); const x = D1.x, z = D1.z; C.collide(D1, r, D1.y, boy); const a = D1.x - x, b = D1.z - z; if (a || b) { p.x += a; p.z += b; it += Math.hypot(a, b); } } top += it; if (it < 1e-4) return top; } return top; };
  const zemin = (x, z, y) => { const g = Math.max(C.groundAt(x, z, y), C.boxTopAt(x, z, y)), d = C.derin(x, z); return d > SU ? Math.max(g, -SU) : g; };
  const S = hareketMotoru({
    zemin(x, z, y) { const g = Math.max(C.groundAt(x, z, y), C.boxTopAt(x, z, y)), d = C.derin(x, z); return d > SU ? Math.max(g, -SU) : g; }, // derin suda omza kadar batar, dibe inmez
    siper: C.siper, it: (p, r, y) => yatK > .02 ? yatIt(p, gvd, COMEL.boyC - (COMEL.boyC - YATAK.boy) * yatK) : C.collide(p, r, y, boyK ? COMEL.boy - (COMEL.boy - COMEL.boyC) * boyK : 0), tavan: (x, z, y) => C.tavan(x, z, y) - BOY - .1, /* (110) sıçrarken gövde uzar */
    son(p, once, dt) { C.kenar(p, once, dt); if (S.yerde) C.alti(p, yatK > .02 ? COMEL.altC - (COMEL.altC - YATAK.alt) * yatK : COMEL.alt - (COMEL.alt - COMEL.altC) * boyK, once); } });
  const A = { S, hazir: 0, tir: null, tirB: 0 }, birak = () => { tirBek = hzT = sure = bek = tusT = A.hazir = 0; hzD = false; }; let tirBek = 0;
  // (110) düğme: önce kısa çöküş, sonra kalkış. Havadayken, çökerken ve inişin hemen ardından basmak bir şey yapmaz (çift zıplama yoktur). kalkarak: çömelikten; gövde doğrulunca kendiliğinden zıplar
  const pay = P => C.ziplaTavan(P.x, P.z, P.y) - P.y;
  // (111) önünde uygun engel varsa düğme zıplatmaz: üstünden geçer, pencereden geçer ya da tırmanır. Gövde ve gidiş engele dönük olmalı, engel yakın olmalı
  const tirman = p => { if (!C.engel || p.downed) return false; const P = p.pos, b = S.bak ?? p.yaw + Math.PI, git = S.hiz > .6, yon = git ? Math.atan2(S.vx, S.vz) : b; if (git && Math.abs(sar(yon - b)) > (yanG ? 1.9 : 1.05)) return false; /* (118) ateşte ve nişanda gövde kameraya dönüktür: yana ya da çapraz yürürken de gittiği yöndeki engele tırmanır */ const o = C.engel(P, yon - Math.PI, S.hiz, p.radius); if (!o || Math.abs(sar(o.yaw + Math.PI - yon)) > TIR.aci) return false; if (o.yuz - p.radius > Math.min(TIR.enUzak, TIR.uzak + TIR.uzakHiz * S.hiz)) return false;
    if (!p.su && S.hiz > 2.6 && o.yuz > tirBasla(o) + S.hiz * .02) { tirBek = Math.max(tirBek, .01); return true; } // (156) koşarken erken basıldı: engele o kadar yaklaşınca başlar
    const v = Math.max(0, -S.vx * Math.sin(o.yaw) - S.vz * Math.cos(o.yaw)), f = p.rig.anim?.faz ?? 0; A.tir = { T: tirPlan(o, P, v, f > .5), t: 0 }; birak(); p.reload = 0; p.heal = null; C.ses('tirman', .55); return true; };
  // tırmanırken gövde plandaki yolu izler; joystick yolu bozmaz. Bitince hız ve denetim aynı karede motora döner
  const tirKare = (p, dt, L) => { const P = p.pos, Q = A.tir, T = Q.T, x = P.x, z = P.z, yy = P.y; Q.t = Math.min(T.sure, Q.t + dt); tirYer(T, Q.t, P); const son = Q.t >= T.sure || !T.dus && L > .05 && Q.t > T.sure - .12 && Math.abs(P.y - T.g) < .03; { const f = sar(T.psi - S.bak), a = Math.abs(f); S.bak = sar(S.bak + Math.sign(f) * Math.min(a, a * (1 - Math.exp(-dt * 18)))); } S.yon8 = -1; S.gorY = 0; S.inis = 0; S.kalkti = false; S.yerde = true; S.vy = 0;
    const v = Math.hypot(P.x - x, P.z - z) / Math.max(dt, 1e-4); S.hiz = Math.min(v, 7); S.vx = T.nx * S.hiz; S.vz = T.nz * S.hiz; if (son) { A.tir = null; const e = T.e1 * (T.dus || L > .05 ? 1 : 0); S.vx = T.nx * e; S.vz = T.nz * e; S.kx = S.vx; S.kz = S.vz; S.hiz = e; sapK = sar(p.yaw + Math.PI - T.psi); if (T.dus) { const g = zemin(P.x, P.z, P.y); S.yerde = P.y - g < .06; if (S.yerde) P.y = Math.max(P.y, g); else S.vy = Math.max(-2.2, (P.y - yy) / Math.max(dt, 1e-4)); } else P.y = Math.max(P.y, zemin(P.x, P.z, T.s)); havada = !S.yerde; if (T.dus && S.yerde || !T.dus) araT = ZIPLA.ara; C.collide(P, p.radius, P.y, 0); }
    yer.x = P.x; yer.y = P.y; yer.z = P.z; A.hedef = L > .05 ? HIZ103.kosu : 0; p.onGround = true; p.vel.set(0, 0, 0); p.hiz = p.curSpeed = S.hiz; p.kosu = false; p.su = false; p.animLock = 0; p.climb = p.atil = null; p.cool = Math.max(p.cool || 0, .1); p.rig.legYaw = sar(p.yaw + Math.PI - S.bak); p.rig.root.rotation.set(0, S.bak, 0); return S; };
  A.tirman = tirman;
  A.zipla = (p, kalkarak = false) => { if (S.yerde && araT > 0 && !kalkarak) { tusT = .2; return false; } /* inişin hemen ardından basıldı: birazdan zıplar */ if (A.tir || !S.yerde || S.dik || sure > 0 || bek > 0 || araT > 0 || yerdelik(p.rig) > 0 || pay(p.pos) < .1) return false; if (kalkarak) { bek = ZIPLA.bekle; return true; } if (tirman(p)) return true; hzD = S.hiz < 1.2; sure = hzD ? ZIPLA.dur : S.hiz < 3.2 ? ZIPLA.yuru : ZIPLA.kos; hzT = 0; A.hazir = .01; sapK = sar(p.yaw + Math.PI - (S.bak ?? p.yaw + Math.PI)); return true; };
  // ileri/sag: -1…1 (girdinin kaynağı önemsizdir) · bakış: p.yaw. Dönüş: motorun durumu
  A.kare = (p, dt, ileri, sag, { hizli = false, ates = false, nisan = false, bos = false, dik = false, silahli = false, yavas = 1, comel = false, yatik = false } = {}) => {
    const P = p.pos, now = performance.now(); const uzk = Math.hypot(P.x - yer.x, P.y - yer.y, P.z - yer.z); if (kim !== p || now - sonT > (uzk < .02 ? 1500 : 400) /* (118) telefon bir an takılınca basılan zıplama/tırmanma boşa gitmez */ || uzk > 1.5) { kim = p; G.zipla = 0; G.it = null; birak(); A.tir = null; araT = sertT = 0; havada = false; S.tasindi(P); } sonT = now;
    const L = Math.hypot(ileri, sag), k = Math.min(1, L), si = Math.sin(p.yaw), co = Math.cos(p.yaw); G.x = L ? (-si * ileri + co * sag) / L : 0; G.z = L ? (-co * ileri - si * sag) / L : 0;
    if (A.tir) { if (!p.downed && p.alive !== false) return tirKare(p, dt, L); A.tir = null; S.tasindi(P); }
    // gövde gittiği yöne döner; ateşte ve nişanda kameraya bakar. Geri giderken arkasını dönmez, kameraya bakarak geri gider; geriye depar yoktur
    const yon = L > .05 ? Math.atan2(sag, ileri) : 0; geri = Math.abs(yon) > (geri ? 1.65 : 1.8); if (geri && !yatik) hizli = false; yanG = silahli && dik; /* (128) silah eldeyken de gövde, silahsızda olduğu gibi joystickle gittiği yöne döner; ateşte ve nişanda bakılan yöne dönük kalır, sekiz yöne gerçek adımla gider */ const sap = dik || p.downed || geri || yatik ? 0 : havada || hzD ? sapK : yon; /* havada gövde kalkıştaki yönünü korur: joystick yalnız gidişi biraz eğer */ // (132) çömelik gövde de ayaktaki gibi gittiği yöne döner; ateşte ve nişanda bakışa dönük kalır, gerçek yan adımla gider
    const c = p.rig.anim?.com || 0; boyK = comel ? c : 0; const yd = yerdelik(p.rig), yat = yatik || yd > 0; yatK = yatik ? yd : 0; // çömelirken boy gövdeyle birlikte kısalır; kalkarken yer zaten denetlendiği için hemen tam boydur
    const suda = C.derin(P.x, P.z) > SU && P.y < -SU + .3;
    const H = HIZ103, hc = (nisan ? H.comelNisan : ates ? H.comelAtes : hizli ? bos ? H.comelHizliBos : H.comelHizli : bos ? H.comelBos : H.comel) * (!geri && !dik ? 1 : 1 - .15 * Math.min(1, Math.abs(yon) / 1.571) - .07 * Math.max(0, Math.abs(yon) / 1.571 - 1)); // nişanda yana ve geriye biraz daha ağır
    G.hiz = L < .05 ? 0 : k * yavas * (p.downed ? HIZ103.yarali : nisan ? HIZ103.nisan : ates ? HIZ103.ates : hizli ? bos ? HIZ103.hizliBos : HIZ103.hizli : geri || dik ? bos ? HIZ103.geriBos : HIZ103.geri : bos ? HIZ103.kosuBos : HIZ103.kosu); if (c > 0 && !p.downed && !suda) G.hiz += (Math.min(G.hiz, L < .05 ? 0 : k * yavas * hc) - G.hiz) * c;
    // (109) yerde: depar ayağa kaldırmaz, yalnız daha hızlı süründürür. Yatarken ve kalkarken gövde yer değiştirmez, hız yerdeliğe göre açılır
    if (yat && !p.downed) { const s = L < .05 ? 0 : k * yavas * surunHizi(yon, hizli && !ates && !nisan) * (ates || nisan ? .7 : 1); if (yatik) G.hiz = s * Math.max(0, Math.min(1, (yd - .75) / .25)); else G.hiz *= Math.max(0, Math.min(1, (.45 - yd) / .45)); G.zipla = 0; }
    // (110) zıplama: çöküş sürer, bitince gövde kalkar. Dururken basılınca ayaklar kalkışa kadar yerde kalır, joystick yönüne ayak değiştirmeden sıçrar
    araT = Math.max(0, araT - dt); if (sertT > 0) { sertT = Math.max(0, sertT - dt); G.hiz *= 1 - .7 * Math.min(1, sertT / (ZIPLA.sert * .6)); }
    if ((sure > 0 || bek > 0) && (p.downed || comel || yatik || !S.yerde || S.dik || suda)) birak();
    if (tusT > 0 && (tusT -= dt) > -dt && araT <= 0) { tusT = 0; if (!comel && !yatik && !p.downed) A.zipla(p); }
    if (tirBek > 0 && !A.tir) { tirBek += dt; if (tirBek > .6 || !S.yerde || L < .05 || !tirman(p)) tirBek = 0; if (A.tir) return tirKare(p, dt, L); }
    if (bek > 0) { bek -= dt; if (c < .22) { bek = 0; A.zipla(p); } else if (bek <= 0) bek = 0; }
    if (sure > 0) { hzT += dt; if (hzD) G.hiz = 0; A.hazir = Math.min(1, hzT / sure); if (hzT >= sure) { const t = pay(P), d = hzD, h = sure; birak(); if (t >= .1) { G.zipla = t > .97 ? 5.2 : Math.sqrt(28 * t); if (d && L > .05) { const a = Math.abs(sar(yon - sapK)), v = k * yavas * (a < 1.571 ? ZIPLA.ileri + (ZIPLA.yan - ZIPLA.ileri) * a / 1.571 : ZIPLA.yan + (ZIPLA.geri - ZIPLA.yan) * (a - 1.571) / 1.571); G.it = { x: G.x * v, z: G.z * v }; } sapK = sar(p.yaw + Math.PI - S.bak); } } }
    // yatan gövde bakışa kendi hızıyla döner (kollar ve dizler çevrede adım atar). Duvara değecekse kök kayar; dar yerde dönüş durur, titremez
    let hedefY = p.yaw + Math.PI - sap; if (yatik && !p.downed) { if (kimY !== p || !(yd > 0)) { gvd = S.bak ?? hedefY; dhiz = 0; kimY = p; } const f = sar(hedefY - gvd), m = Math.abs(f); if (m > (L > .05 || ates || nisan ? .01 : .12) || Math.abs(dhiz) > .05) donuk = true; if (m < .012) donuk = false; const h = donuk && yd > .9 ? Math.sign(f) * Math.min(SURUNME.donus, m * 6) : 0; dhiz += (h - dhiz) * (1 - Math.exp(-dt / .06)); let a = dhiz * dt; if (Math.abs(a) > m && a * f > 0) a = f;
      if (a) { D2.x = P.x; D2.y = P.y; D2.z = P.z; const it = yatIt(D2, gvd + a, YATAK.boy), d = Math.hypot(D2.x - P.x, D2.z - P.z); if (it < .002) gvd = sar(gvd + a); else { const son = D2.x, soz = D2.z; if (d < .05 && yatIt(D2, gvd + a, YATAK.boy) < .002) { P.x = son; P.z = soz; gvd = sar(gvd + a); } else dhiz = 0; } } hedefY = gvd; S.bak = gvd; } else { kimY = null; if (yd > .3) hedefY = S.bak ?? hedefY; }
    if (p.downed) G.zipla = 0; A.hedef = G.hiz; S.hizliDon = dik; const yerdeydi = S.yerde;
    S.kare(P, G, dt, p.radius, hedefY); G.it = null; if (yerdeydi && !S.yerde && !S.kalkti) sapK = sar(p.yaw + Math.PI - S.bak); havada = !S.yerde; if (S.inis > 0) { araT = ZIPLA.ara; if (S.inis >= INIS.sert) sertT = ZIPLA.sert; } yer.x = P.x; yer.y = P.y; yer.z = P.z;
    p.onGround = S.yerde; p.vel.set(0, S.vy, 0); p.hiz = p.curSpeed = S.hiz; p.kosu = !comel && !yat && S.hiz > (p.kosu ? 2.6 : 3); p.su = false; p.animLock = 0; p.climb = p.atil = null; { const y = p.yon ||= { x: 0, y: 1 }; if (S.hiz > .05) { y.y = (-S.vx * si - S.vz * co) / S.hiz; y.x = (S.vx * co - S.vz * si) / S.hiz; } }
    if (S.kalkti) C.ses('zipla', .4); if (S.inis > 4) { if (S.inis > HASAR && !suda) C.hasar(p, Math.min(60, (S.inis - HASAR) * 9)); if (!suda) C.ses(S.inis > 9 ? 'inis_sert' : 'inis', .55); }
    if (S.yerde && S.hiz > .6 && !comel && !yat && (adimT -= dt * (.7 + S.hiz * .36)) <= 0) { adimT = .92; C.adim(P, S.hiz); }
    p.rig.legYaw = sar(p.yaw + Math.PI - S.bak); p.rig.root.rotation.set(0, S.bak, 0); return S; };
  // (131) yüzmeden dönüş: hız ve gövde yönü sürer · yüzerken motorun bildiği yer güncel kalır
  A.devral = (p, vx, vz, yon) => { const P = p.pos; kim = p; sonT = performance.now(); birak(); A.tir = null; S.sifirla(); S.vx = vx; S.vz = vz; S.hiz = Math.hypot(vx, vz); S.bak = yon; P.y = Math.max(P.y, zemin(P.x, P.z, P.y + .4)); yer.x = P.x; yer.y = P.y; yer.z = P.z; havada = false; };
  A.yerlestir = p => { const P = p.pos; kim = p; sonT = performance.now(); yer.x = P.x; yer.y = P.y; yer.z = P.z; S.yerde = true; S.gorY = S.inis = S.vy = 0; S.hiz = p.hiz; S.vx = S.vz = 0; S.bak = sar(p.yaw + Math.PI - p.rig.legYaw); A.hedef = 0; if (A.tir || sure > 0) { A.tir = null; birak(); } };
  // ağa giden durum adı: başka oyuncunun ekranında da animasyon başlatmaz, yalnız durumu bildirir
  A.durum = p => p.downed ? 'Prone_Idle' : A.tir ? A.tir.T.klip : p.stance === 2 ? S.hiz < .12 ? 'Prone_Idle' : 'Prone_Crawl_F' : !S.yerde ? 'Jump_Air' : p.stance === 1 ? S.hiz < .15 ? 'Crouch_Idle' : 'Crouch_Walk_' + 'FFRBBBLF'[Math.max(0, S.yon8)] : S.hiz < .15 ? p.holstered ? 'Idle' : 'Rifle_Hold' : p.kosu ? 'Run_F' : 'Walk_F';
  return A;
}

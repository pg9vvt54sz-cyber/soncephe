// SON CEPHE – (103) Ali'nin hareketi: hareketMotoru.js oyunun dünyasına burada bağlanır. Eski joystick, eski hareket ve eski animasyon seçicisiyle bağı yoktur.
// Duruş olarak ayakta gidiş, çömelme (108) ve fizik zıplaması vardır; sürünme, tırmanma ve yüzme sonraki aşamalara aittir. Girdi: cubuk104.js.
import { hareketMotoru } from './hareketMotoru.js';
// m/sn. Sunucunun yaya sınırı 10 m/sn (V/mac.js durumAl)
export const HIZ103 = Object.freeze({ kosu: 4.9, kosuBos: 5.6, hizli: 22 / 3.6, hizliBos: 23 / 3.6, ates: 4.1, nisan: 2.2, su: 1.6, yarali: .9,
  comel: 2.3, comelBos: 2.5, comelHizli: 3.1, comelHizliBos: 3.3, comelAtes: 1.9, comelNisan: 1.4 }); // çömelik: depar ayağa kaldırmaz, yalnız sınırlı hızlandırır
// çömelme miktarına (0-1) göre gövde boyu: engel, merdiven altı
export const COMEL = Object.freeze({ boy: 1.6, boyC: 1.23, alt: 1.78, altC: 1.36, goz: 1.18 });
const BOY = 1.82, SU = 1.15, HASAR = 11, sar = a => Math.atan2(Math.sin(a), Math.cos(a));

// C: { groundAt, boxTopAt, collide, kenar?(p, önce, dt), alti(p, boy, önce), tavan?(x, z, y), derin(x, z), ziplaTavan?(x, z, y), hasar(p, n), ses(ad, siddet), adim(p, hiz) }
export function ali103Kur(C) {
  const yer = { x: 0, y: 0, z: 0 }, G = { x: 0, z: 0, hiz: 0, zipla: 0 }; let kim = null, sonT = 0, adimT = 0, geri = false, boyK = 0;
  const S = hareketMotoru({
    zemin(x, z, y) { const g = Math.max(C.groundAt(x, z, y), C.boxTopAt(x, z, y)), d = C.derin(x, z); return d > SU ? Math.max(g, -SU) : g; }, // derin suda omza kadar batar, dibe inmez
    it: (p, r, y) => C.collide(p, r, y, boyK ? COMEL.boy - (COMEL.boy - COMEL.boyC) * boyK : 0), tavan: (x, z, y) => C.tavan(x, z, y) - BOY,
    son(p, once, dt) { C.kenar(p, once, dt); if (S.yerde) C.alti(p, COMEL.alt - (COMEL.alt - COMEL.altC) * boyK, once); } });
  const A = { S };
  A.zipla = p => { if (!S.yerde || S.dik) return false; const t = C.ziplaTavan(p.pos.x, p.pos.z, p.pos.y) - p.pos.y; G.zipla = t > .97 ? 5.2 : Math.sqrt(28 * Math.max(.02, t)); return true; };
  // ileri/sag: -1…1 (girdinin kaynağı önemsizdir) · bakış: p.yaw. Dönüş: motorun durumu
  A.kare = (p, dt, ileri, sag, { hizli = false, ates = false, nisan = false, bos = false, dik = false, yavas = 1, comel = false } = {}) => {
    const P = p.pos, now = performance.now(); if (kim !== p || now - sonT > 400 || Math.hypot(P.x - yer.x, P.y - yer.y, P.z - yer.z) > 1.5) { kim = p; G.zipla = 0; S.tasindi(P); } sonT = now;
    const L = Math.hypot(ileri, sag), k = Math.min(1, L), si = Math.sin(p.yaw), co = Math.cos(p.yaw); G.x = L ? (-si * ileri + co * sag) / L : 0; G.z = L ? (-co * ileri - si * sag) / L : 0;
    // gövde gittiği yöne döner; ateşte ve nişanda kameraya bakar. Geri giderken arkasını dönmez, kameraya bakarak geri gider; geriye depar yoktur
    const yon = L > .05 ? Math.atan2(sag, ileri) : 0; geri = Math.abs(yon) > (geri ? 1.65 : 1.8); if (geri) hizli = false; const sap = dik || p.downed || geri || comel ? 0 : yon; // çömelik gövde hep baktığı yöne dönük kalır: yanlara ve çapraza gerçek yan adımla gider
    const c = p.rig.anim?.com || 0; boyK = comel ? c : 0; // çömelirken boy gövdeyle birlikte kısalır; kalkarken yer zaten denetlendiği için hemen tam boydur
    const suda = C.derin(P.x, P.z) > SU && P.y < -SU + .3;
    const H = HIZ103, hc = (nisan ? H.comelNisan : ates ? H.comelAtes : hizli ? bos ? H.comelHizliBos : H.comelHizli : bos ? H.comelBos : H.comel) * (1 - .15 * Math.min(1, Math.abs(yon) / 1.571) - .07 * Math.max(0, Math.abs(yon) / 1.571 - 1)); // yana ve geriye biraz daha ağır
    G.hiz = L < .05 ? 0 : k * yavas * (p.downed ? HIZ103.yarali : suda ? HIZ103.su : nisan ? HIZ103.nisan : ates ? HIZ103.ates : hizli ? bos ? HIZ103.hizliBos : HIZ103.hizli : bos ? HIZ103.kosuBos : HIZ103.kosu); if (c > 0 && !p.downed && !suda) G.hiz += (Math.min(G.hiz, L < .05 ? 0 : k * yavas * hc) - G.hiz) * c;
    if (p.downed) G.zipla = 0; A.hedef = G.hiz;
    S.kare(P, G, dt, p.radius, p.yaw + Math.PI - sap); yer.x = P.x; yer.y = P.y; yer.z = P.z;
    p.onGround = S.yerde; p.vel.set(0, S.vy, 0); p.hiz = p.curSpeed = S.hiz; p.kosu = !comel && S.hiz > (p.kosu ? 2.6 : 3); p.su = false; p.animLock = 0; p.climb = p.atil = null; { const y = p.yon ||= { x: 0, y: 1 }; if (S.hiz > .05) { y.y = (-S.vx * si - S.vz * co) / S.hiz; y.x = (S.vx * co - S.vz * si) / S.hiz; } }
    if (S.kalkti) C.ses('zipla', .4); if (S.inis > 4) { if (S.inis > HASAR) C.hasar(p, Math.min(60, (S.inis - HASAR) * 9)); C.ses(S.inis > 9 ? 'inis_sert' : 'inis', .55); }
    if (S.yerde && S.hiz > .6 && !comel && (adimT -= dt * (.7 + S.hiz * .36)) <= 0) { adimT = .92; C.adim(P, S.hiz); }
    p.rig.legYaw = sar(p.yaw + Math.PI - S.bak); p.rig.root.rotation.set(0, S.bak, 0); return S; };
  // ağa giden durum adı: başka oyuncunun ekranında da animasyon başlatmaz, yalnız durumu bildirir
  A.durum = p => p.downed ? 'Prone_Idle' : !S.yerde ? 'Jump_Air' : p.stance === 1 ? S.hiz < .15 ? 'Crouch_Idle' : 'Crouch_Walk_' + 'FFRBBBLF'[Math.max(0, S.yon8)] : S.hiz < .15 ? p.holstered ? 'Idle' : 'Rifle_Hold' : p.kosu ? 'Run_F' : 'Walk_F';
  return A;
}

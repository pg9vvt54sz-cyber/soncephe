// SON CEPHE – (115) Ali'nin üst gövde durumları: nişan eğimi, dürbüne eğilme, sağa ve sola eğilme, geri tepme, vurulma sarsıntısı, şarjör evresi.
// Burada yalnız sayı üretilir (kemik bilmez): girdiler oyundan ya da ağdan gelir, çıktıyı aliSilah.js ve aliEl.js iskelete uygular. Kendi oyuncunda da başkasında da aynı kod çalışır.
// Geri tepme ve sarsıntı görseldir: nişan noktası, saçılma, kamera tepmesi ve hasar tepme56.js / sunucudadır, buradan etkilenmez.
const kis = (v, a, b) => v < a ? a : v > b ? b : v, yum = (a, b, x) => { x = kis((x - a) / (b - a), 0, 1); return x * x * (3 - 2 * x); };
// kritik sönümlü yay: kare hızından bağımsız (kesin çözüm). y: [yer, hız], w: 1/sn
const yay = (y, w, dt, h = 0) => { const x = y[0] - h, c = y[1] + w * x, e = Math.exp(-w * dt); y[0] = h + (x + c * dt) * e; y[1] = (y[1] - w * c * dt) * e; };
const it = (y, tepe, w) => { y[1] += tepe * w * Math.E; }; // dürtme: 1/w sn sonra 'tepe' kadar sapar, geri döner

// silah sınıfına göre görsel tepme: geri (m), namlu yukarı (rad), yana (rad), gövde (rad), toparlanma (1/sn), üst üste binince en çok (kat)
export const TEPKI = {
  taarruz: [.017, .020, .006, .016, 26, 1.7], keskin: [.042, .060, .010, .050, 13, 1.2], smg: [.011, .014, .006, .010, 30, 1.7], hafif: [.013, .026, .008, .010, 28, 1.7],
  pompali: [.046, .070, .012, .058, 12, 1.2], agir: [.015, .012, .008, .018, 27, 1.8], fuze: [.050, .040, .010, .070, 9, 1.1], tabanca: [.014, .085, .010, .012, 21, 1.4] };
export const NISAN = Object.freeze({ yukari: 1, asagi: -1.15, yatYukari: .46, yatAsagi: -.16 });

export const ustKur = rig => rig.anim.X ||= { pit: 0, nis: 0, ads: 0, egil: [0, 0], eh: 0, tg: [0, 0], tp: [0, 0], ty: [0, 0], tv: [0, 0], vp: [0, 0], vr: [0, 0], vy: [0, 0], rl: -1, on: false,
  /* çıktılar (rad, m) */ gov: 0, sil: 0, bas: 0, yan: 0, donus: 0, geri: 0, kalk: 0, yana: 0, egri: 0 };
export function ustSifirla(rig) { const X = rig.anim?.X; if (!X) return; for (const k of ['egil', 'tg', 'tp', 'ty', 'tv', 'vp', 'vr', 'vy']) X[k][0] = X[k][1] = 0; X.rl = -1; X.pit = X.nis = X.ads = 0; X.on = false; rig.vurS = null; }

// vurulma: yon 'Hit_Front' | 'Hit_Back' | 'Hit_Left' | 'Hit_Right' (kurşunun geldiği yan), n: hasar. Sıradaki karede işlenir
export function vurul(rig, yon, n = 20) { if (!rig?.sade) return; const t = performance.now(), v = rig.vurS; if (v && !v.is && v.n >= n) return; rig.vurS = { yon: yon || 'Hit_Front', n, t, is: false }; }

// g: { pitch: bakışın dikey açısı, egil: -1 sol / 1 sağ (duvarda küçülür), ads: dürbün/nişangâh açık, rl: şarjör evresi 0-1 ya da -1, kapali: üst gövde serbest değil }
export function ustDurum(rig, dt, g, w) { const X = ustKur(rig), A = rig.anim, T = rig.T; dt = kis(dt, 1e-4, .1); const kap = g.kapali || g.sabit, k = t => X.on ? 1 - Math.exp(-dt / t) : 1;
  const ym = A.Y?.hal ? A.Y.m : 0, dep = kap ? 0 : (A.dep || 0) * (1 - ym); /* (121) hızlı koşudan yatınca silah bakışa uyar */ let p = kap ? 0 : kis(+g.pitch || 0, NISAN.asagi, NISAN.yukari); p += (kis(p, NISAN.yatAsagi, NISAN.yatYukari) - p) * ym; X.pit += (p - X.pit) * k(kap ? .12 : g.ben ? .022 : .055);
  X.nis = w.nis; X.ads += ((g.ads && !kap && w.el ? 1 : 0) - X.ads) * k(g.ads ? .055 : .08);
  // eğilme: hızlanır, yumuşak durur; deparda ve havada kapanır
  X.eh = kap ? 0 : (+g.egil || 0) * (1 - .9 * dep); if (X.on) yay(X.egil, 17, dt, X.eh); else { X.egil[0] = X.eh; X.egil[1] = 0; }
  // geri tepme (KV.atis: T.tep)
  const tur = T?.sil?.[T.ad]?.S.tur, R = TEPKI[tur] || TEPKI.taarruz; if (w.atis && !kap) { const c = 1 - .25 * ym, b = R[5], art = (y, t) => { if (y[0] < t * b) it(y, t * (1 - .55 * kis(y[0] / (t * b), 0, 1)), R[4]); }; art(X.tg, R[0] * c); art(X.tp, R[1] * c); art(X.tv, R[3] * c); X.sy = -(X.sy || 1); it(X.ty, R[2] * X.sy * (.6 + .4 * Math.random()), R[4]); }
  yay(X.tg, R[4], dt); yay(X.tp, R[4] * .8, dt); yay(X.ty, R[4] * .7, dt); yay(X.tv, R[4] * .75, dt);
  // vurulma: kısa ve yöne göre; çömelik ve yerde küçük. Nişanı ve yürüyüşü bozmaz
  const v = rig.vurS; if (v && !v.is) { v.is = true; if (!kap && performance.now() - v.t < 400) { const q = kis(.45 + v.n / 70, .5, 1.15) * (1 - .35 * (A.com || 0)) * (1 - .6 * ym); if (v.yon === 'Hit_Front') { it(X.vp, -.17 * q, 15); it(X.vy, .07 * q, 13); } else if (v.yon === 'Hit_Back') it(X.vp, .20 * q, 15); else { const s = v.yon === 'Hit_Left' ? 1 : -1; it(X.vr, .15 * s * q, 15); it(X.vy, -.10 * s * q, 13); it(X.vp, .05 * q, 15); } } }
  yay(X.vp, 14, dt); yay(X.vr, 14, dt); yay(X.vy, 13, dt);
  X.rl = kap || !(g.rl >= 0) ? -1 : Math.min(1, g.rl); X.on = true;
  // ---- dağılım: silah bakışa tam uyar; gövde açının bir payını alır, kalanını omuz ve boyun
  const n = w.nis, e = w.el, d = 1 - .75 * dep, q = X.pit; X.sil = q * (n + (1 - n) * .32) * e * d; const gp = (e * (n * .40 + (1 - n) * .16) + (1 - e) * .10) * d; X.gov = q * (gp + (.62 - gp) * ym * (q > 0 ? 1 : .3)); X.bas = q * (e * (n * .86 + (1 - n) * .55) + (1 - e) * .55) * (1 - .4 * dep);
  const L = X.egil[0]; X.yan = L * (.40 - .14 * ym) + X.vr[0]; X.kalca = L * (1 - ym); X.donus = X.vy[0] - X.tv[0] * .6; X.oneri = X.vp[0] - X.tv[0] * .55; X.geri = X.tg[0]; X.kalk = X.tp[0]; X.yana = X.ty[0]; X.egri = L * .30 * n;
  X.var = Math.abs(X.gov) + Math.abs(X.bas) + Math.abs(X.yan) + Math.abs(X.donus) + Math.abs(X.oneri) > .0015; return X; }

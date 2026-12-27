// SON CEPHE – kırılan pencere camları (sürüm 89, sunucu). Cam listesi tarayıcıyla aynı dosyadan gelir (camveri89.mjs). Cam kimseyi ve mermiyi durdurmaz; yalnız kırılır, sesi duyulur.
// Kim kırar: içinden geçen kişi ya da bot (her adımda iki konum arası denetlenir), yakında patlayan bomba, botun mermisi ve oyuncunun bildirdiği kendi mermisi.
// Oyuncu iletisi { k: 'cam', L: [numara…] } denetlenir: sayı, sıklık, uzaklık. Kırık bir daha onarılmaz; maça geri dönen kırık listesini alır.
'use strict';
let CV = null; const hazir = import('./camveri89.mjs').then(m => { CV = m; }).catch(e => { console.error('cam verisi yok, camlar kırılmaz:', e.message); }), SABIT = {};
function sabit(ad, H) { if (SABIT[ad]) return SABIT[ad]; if (!CV || ad !== 'ada' || !H.evTarif) return null; const C = CV.camListe(H.evTarif().map(t => ({ ...t, y: t.y + .05 }))); return SABIT[ad] = { C, izg: CV.izgara(C), n: C.length, h: CV.ozet(C) }; }
class Camlar {
  constructor(M, s) { this.M = M; this.s = s; this.kirik = new Set(); this.yay = []; }
  kir(i) { if (this.kirik.has(i)) return; this.kirik.add(i); this.yay.push(i); }
  // iki nokta arasındaki bütün camlar
  yol(ax, ay, az, bx, by, bz, pay = 0) { CV.gez(this.s.izg, ax, az, bx, bz, c => { if (!this.kirik.has(c.i) && CV.keser(c, ax, ay, az, bx, by, bz, pay) >= 0) this.kir(c.i); }); }
  adim() { for (const u of this.M.birim) { const x = u.x, y = u.y, z = u.z, ox = u.cmX, oy = u.cmY, oz = u.cmZ; u.cmX = x; u.cmY = y; u.cmZ = z; if (ox === undefined || !u.al || u.durum !== 3 || u.vh >= 0) continue; const d = Math.abs(x - ox) + Math.abs(z - oz); if (d < .02 || d > 4) continue; for (const h of [.55, 1.05, 1.5]) this.yol(ox, oy + h, oz, x, y + h, z, .16); } }
  patla(x, y, z, r) { const R = Math.min(9, r * .85); CV.yakin(this.s.izg, x, z, R, c => { if (!this.kirik.has(c.i) && Math.hypot(c.x - x, (c.y0 + c.y1) / 2 - y, c.z - z) < R) this.kir(c.i); }); }
  ates(b, h, sapma = 0) { if (!h) return; const s = () => (Math.random() - .5) * sapma; this.yol(b.x, b.y + 1.45, b.z, h.x + s(), h.y + 1.1 + s() * .5, h.z + s(), .02); }
  mesaj(u, m, now) { if (!u.al || u.durum !== 3 || !Array.isArray(m.L) || !m.L.length || m.L.length > 6) return; if (now - (u.cmP || 0) > 5000) { u.cmP = now; u.cmS = 0; } u.cmS += m.L.length; if (u.cmS > 90) return; for (const i of m.L) { const c = Number.isInteger(i) ? this.s.C[i] : null; if (c && Math.hypot(c.x - u.x, c.z - u.z) < 420) this.kir(i); } }
  bosalt() { if (!this.yay.length) return; const L = this.yay; this.yay = []; for (let i = 0; i < L.length; i += 200) this.M.herkes({ k: 'cm', L: L.slice(i, i + 200) }); }
  bilgi() { return { n: this.s.n, h: this.s.h, d: [...this.kirik] }; }
  sifirla() { if (!this.kirik.size) return; this.kirik.clear(); this.yay = []; this.M.herkes({ k: 'cm', s: 1 }); } }
function camKur(M) { try { const s = sabit(M.H.ad, M.H); return s ? new Camlar(M, s) : null; } catch (e) { console.error('cam kurulamadı', e); return null; } }
module.exports = { camKur, hazir, sabit };

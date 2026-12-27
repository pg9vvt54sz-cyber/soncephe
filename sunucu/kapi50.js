// SON CEPHE – açılıp kapanan kapılar (sürüm 50, sunucu). Kapı listesi tarayıcıyla aynı dosyadan gelir (kapiveri50.mjs, kapicek50.mjs; vps_build.sh kopyalar).
// Her maçın kendi kapı durumu vardır; harita ise bütün maçlarda ortaktır. Bu yüzden maç, haritanın üstüne ince bir örtü (Object.create) kullanır: mermi, görüş, itme ve engel soruları kapıları da sayar.
// Kötü ileti (yanlış numara, uzak kapı, çok sık istek) sessizce geri çevrilir. Eski istemci kapı iletisini tanımaz ama oyundan düşmez; kapalı kapıdan yürürse kapı onun için açılır.
'use strict';
let KV = null, CEK = null; const HK = 16, SABIT = {}, sin = (v, a, b) => v < a ? a : v > b ? b : v, say = Number.isFinite;
const hazir = Promise.all([import('./kapiveri50.mjs').then(m => { KV = m; }), import('./kapicek50.mjs').then(m => { CEK = m.CEK; })]).catch(e => { KV = null; console.error('kapı verisi yok, kapılar kapalı:', e.message); });
const YUM = 650, UZAK = 3.4; // kapı dönerken ve hemen ardından mermiyi kesmez (ms, gecikme payı) · en çok erişim (m)
const cell = (a, b) => a * 8192 + b;
// haritanın değişmeyen kapı bilgisi (süreç başına bir kez)
function sabit(ad, H) { if (SABIT[ad]) return SABIT[ad]; if (!KV) return null; let K; if (ad === 'arena') K = KV.arenaKapi(); else if (H.evTarif && (ad === 'sehir' || ad === 'vadi' || ad === 'ada')) K = KV.kapiListe([...(ad === 'sehir' ? CEK : []), ...H.evTarif().map(t => ({ ...t, y: t.y + .05 }))]).K; else return null;
  const izg = new Map(); K.forEach((k, i) => { k.i = i; k.kut = [0, 1, 2, 3, 4].map(d => d < 3 || d === k.ilk ? KV.kutular(k, d) : null); if (k.ilk === 3) return; const r = k.w / (k.iki ? 2 : 1) + .2, u = k.w / 2 + .2, rx = k.eks ? r : u, rz = k.eks ? u : r; for (let a = Math.floor((k.x - rx) / HK); a <= Math.floor((k.x + rx) / HK); a++) for (let b = Math.floor((k.z - rz) / HK); b <= Math.floor((k.z + rz) / HK); b++) { const c = cell(a, b); let L = izg.get(c); if (!L) izg.set(c, L = []); L.push(k); } });
  return SABIT[ad] = { K, izg, n: K.length, h: KV.ozet(K) }; }

class Kapilar {
  constructor(M, s) { this.M = M; this.s = s; this.d = Uint8Array.from(s.K, k => k.ilk); this.t = new Map(); this.degisen = new Set(); this.yay = []; this.H = this.ort(M.H); }
  // ---- haritanın örtüsü
  ort(H) { const O = Object.create(H), ben = this, SI = { t: 0, i: -1, kb: null }, KB = new Float32Array(6); O.duz = H; O.sonIsin = SI;
    O.isin = (ox, oy, oz, dx, dy, dz, en) => { const t = H.isin(ox, oy, oz, dx, dy, dz, en), q = ben.isin(ox, oy, oz, dx, dy, dz, t); if (q < t) { SI.t = q; SI.i = 0; KB.set(ben.vuran); SI.kb = KB; return q; } SI.t = t; SI.i = H.sonIsin.i; SI.kb = null; return t; };
    O.gorur = (ax, ay, az, bx, by, bz, pay = .3) => { if (!H.gorur(ax, ay, az, bx, by, bz, pay)) return false; const dx = bx - ax, dy = by - ay, dz = bz - az, L = Math.hypot(dx, dy, dz); return L < .01 || ben.isin(ax, ay, az, dx / L, dy / L, dz / L, L) >= L - pay; };
    O.it = (p, r, y = 0) => { H.it(p, r, y); ben.it(p, r, y); return p; }; O.engel = (x, z, r = .4, y = 0) => H.engel(x, z, r, y) || ben.engel(x, z, r, y); return O; }
  // kapının şu an engel sayılan kutuları (dönerken yok)
  kutu(k, now) { const t = this.t.get(k.i); return t && now - t < YUM ? null : k.kut[this.d[k.i]]; }
  isin(ox, oy, oz, dx, dy, dz, en) { const izg = this.s.izg, now = Date.now(), ax = Math.abs(dx), az = Math.abs(dz); let gx = Math.floor(ox / HK), gz = Math.floor(oz / HK), tc = 0; const sx = dx > 0 ? 1 : -1, sz = dz > 0 ? 1 : -1, tdx = ax > 1e-9 ? HK / ax : Infinity, tdz = az > 1e-9 ? HK / az : Infinity; let tmx = ax > 1e-9 ? (sx > 0 ? (gx + 1) * HK - ox : ox - gx * HK) / ax : Infinity, tmz = az > 1e-9 ? (sz > 0 ? (gz + 1) * HK - oz : oz - gz * HK) / az : Infinity;
    for (let n = 0; n < 600 && tc <= en; n++) { const L = izg.get(cell(gx, gz)); if (L) for (const k of L) { if (oy + dy * tc > k.y + 40 && dy > -.05) continue; const Q = this.kutu(k, now); if (Q) for (const q of Q) { let t0 = 0, t1 = en;
          if (ax < 1e-8) { if (ox < q[0] || ox > q[1]) continue; } else { let a = (q[0] - ox) / dx, c = (q[1] - ox) / dx; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
          if (az < 1e-8) { if (oz < q[2] || oz > q[3]) continue; } else { let a = (q[2] - oz) / dz, c = (q[3] - oz) / dz; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
          if (Math.abs(dy) < 1e-8) { if (oy < q[4] || oy > q[5]) continue; } else { let a = (q[4] - oy) / dy, c = (q[5] - oy) / dy; if (a > c) { const w = a; a = c; c = w; } if (a > t0) t0 = a; if (c < t1) t1 = c; if (t0 > t1) continue; }
          if (t0 < en) { en = t0; this.vuran = q; this.vurulan = k; } } }
      if (tmx < tmz) { tc = tmx; tmx += tdx; gx += sx; } else { tc = tmz; tmz += tdz; gz += sz; } if (tc === Infinity) break; } return en; }
  yanda(x, z, r, f) { const izg = this.s.izg; for (let a = Math.floor((x - r) / HK); a <= Math.floor((x + r) / HK); a++) for (let b = Math.floor((z - r) / HK); b <= Math.floor((z + r) / HK); b++) { const L = izg.get(cell(a, b)); if (L) for (const k of L) if (f(k)) return k; } return null; }
  it(p, r, y) { if (!say(p.x) || !say(p.z)) return; const now = Date.now(); this.yanda(p.x, p.z, r, k => { if (Math.abs(k.x - p.x) > 3 || Math.abs(k.z - p.z) > 3 || y > k.y + k.h - .3 || y + 1.6 < k.yb) return; const Q = this.kutu(k, now); if (Q) for (const q of Q) { const cx = sin(p.x, q[0], q[1]), cz = sin(p.z, q[2], q[3]), dx = p.x - cx, dz = p.z - cz, d2 = dx * dx + dz * dz; if (d2 >= r * r) continue; if (d2 > 1e-6) { const d = Math.sqrt(d2); p.x = cx + dx / d * r; p.z = cz + dz / d * r; } else { const l = p.x - q[0], o = q[1] - p.x, t = p.z - q[2], u = q[3] - p.z, m = Math.min(l, o, t, u); if (m === l) p.x = q[0] - r; else if (m === o) p.x = q[1] + r; else if (m === t) p.z = q[2] - r; else p.z = q[3] + r; } } }); }
  engel(x, z, r, y) { const now = Date.now(); return !!this.yanda(x, z, r, k => { const Q = this.kutu(k, now); return !!Q && Q.some(q => q[5] > y + .12 && q[4] <= y + .7 && x > q[0] - r && x < q[1] + r && z > q[2] - r && z < q[3] + r); }); }
  // ---- durum
  ayarla(k, d, kim, now = Date.now()) { if (this.d[k.i] === 3 || this.d[k.i] === d) return; this.d[k.i] = d; this.t.set(k.i, now); if (d === k.ilk) this.degisen.delete(k.i); else this.degisen.add(k.i); this.yay.push([k.i, d, kim]); }
  bosalt() { if (this.yay.length) { const M = this.M; /* kapıyı kimin açtığını yalnız kendi takımı öğrenir: yoksa hile yazılımı bütün haritadaki oyuncuların yerini kapılardan okurdu */ for (const [i, d, kim] of this.yay) { const b = M.birim[kim]; if (b && !b.bot) for (const q of M.takim[b.tk]?.uye || []) if (!q.bot && q.conn) M.yolla(q, { k: 'kp', L: [[i, d, kim]] }); } M.herkes({ k: 'kp', L: this.yay.map(([i, d]) => [i, d, -1]) }); this.yay = []; } if (this.t.size > 400) { const n = Date.now(); for (const [i, t] of this.t) if (n - t > 5000) this.t.delete(i); } } // her adımda bir kez, tek ileti
  bilgi() { const d = []; for (const i of this.degisen) d.push(i, this.d[i]); return { n: this.s.n, h: this.s.h, d }; }
  sifirla() { if (!this.degisen.size && !this.yay.length) return; for (const i of this.degisen) this.d[i] = this.s.K[i].ilk; this.degisen.clear(); this.t.clear(); this.yay = []; this.M.herkes({ k: 'kp', s: 1 }); }
  // oyuncu isteği: { i, d }
  mermi(m, menzil, now) {
    const k = this.s.K[m.i];
    if (!Number.isInteger(m.i) || !k || k.ilk > 2 || this.d[k.i] === 3) return;
    const engel = this.H.duz.isin(m.x, m.y, m.zz, m.a, m.b, m.c, menzil);
    const t = this.isin(m.x, m.y, m.zz, m.a, m.b, m.c, engel);
    if (t < engel && this.vurulan === k) this.ayarla(k, 3, -1, now);
  }
  mesaj(u, m, now) { const k = Number.isInteger(m.i) ? this.s.K[m.i] : null; if (!k || k.ilk > 2) return; const red = () => this.M.yolla(u, { k: 'kp', L: [[k.i, this.d[k.i], -1]] }); if (m.d !== 0 && m.d !== 1 && m.d !== 2) return; if (now - (u.kpP || 0) > 5000) { u.kpP = now; u.kpS = 0; } if (++u.kpS > 40) return; // 5 sn'de 40 istekten fazlası yanıtsız
    if (!u.al || u.dn || u.durum !== 3 || u.vh >= 0 || Math.hypot(u.x - k.x, u.z - k.z) > UZAK + (k.iki ? .8 : 0) || Math.abs(u.y - k.yb) > 2.4 || now - (u.kpT || 0) < 110 || now - (this.t.get(k.i) || 0) < 200) return red(); if (this.d[k.i] === m.d) return red(); if (!m.d && this.M.birim.some(b => b.al && b.durum === 3 && b !== u && KV.arada(k, b.x, b.y, b.z))) return red(); u.kpT = now; this.ayarla(k, m.d, u.i, now); }
  // eski istemci kapalı kapıdan yürüyüp geçerse (kapıyı bilmez) kapı açılır; yeni istemcide de kopuk durum böyle düzelir
  gecti(u, x0, z0) { if (Math.abs(u.x - x0) + Math.abs(u.z - z0) < .02 || u.durum !== 3) return; this.yanda(u.x, u.z, .1, k => { if (this.d[k.i] || Math.abs(u.y - k.yb) > 1.6) return; const a = k.eks ? x0 - k.x : z0 - k.z, b = k.eks ? u.x - k.x : u.z - k.z; if (a * b >= 0) return; const f = a / (a - b), v = k.eks ? z0 + (u.z - z0) * f - k.z : x0 + (u.x - x0) * f - k.x; if (Math.abs(v) < k.w / 2) this.ayarla(k, a > 0 ? 2 : 1, u.i); }); }
  // ---- botlar. Önündeki kapalı kapıyı kısa bir duraklamadan sonra açar. true: bu adım bekle
  bot(b, hx, hz) { const M = this.M; if (b.kpB) { const k = this.s.K[b.kpB.i]; if (M.t < b.kpB.t) return true; b.kpB = null; if (!this.d[k.i] && Math.hypot(b.x - k.x, b.z - k.z) < 2.2) this.ayarla(k, KV.acYonu(k, b.x, b.z), b.i); return false; }
    const dx = hx - b.x, dz = hz - b.z, L = Math.hypot(dx, dz); if (L < .05) return false; const k = this.yanda(b.x, b.z, 1.3, k => { if (this.d[k.i] || Math.abs(k.yb - b.y) > 1.2) return false; const n = k.eks ? k.x - b.x : k.z - b.z, vn = (k.eks ? dx : dz) / L, vu = (k.eks ? dz : dx) / L; if (Math.abs(n) > 1 || n * vn <= 0 || Math.abs(n) > Math.abs(vn) * (L + .4)) return false; const u = b[k.eks ? 'z' : 'x'] + vu * n / vn - (k.eks ? k.z : k.x); return Math.abs(u) < k.w / 2 + .1; }); if (!k) return false; b.kpB = { i: k.i, t: M.t + .25 + Math.random() * .45 }; return true; }
  // açık kanat yolu kesiyorsa ucundan dolaşılacak nokta
  dolan(b, hx, hz) { const now = Date.now(); let R = null; this.yanda(b.x, b.z, 1.6, k => { const d = this.d[k.i]; if (!d || d === 3 || Math.abs(k.yb - b.y) > 1.2 || Math.abs(k.x - b.x) > 2.4 || Math.abs(k.z - b.z) > 2.4) return false; const Q = this.kutu(k, now); if (Q) for (const q of Q) { const X = k.eks, A = X ? 'z' : 'x', c = X ? (q[2] + q[3]) / 2 : (q[0] + q[1]) / 2, bu = b[A] - c, hu = (X ? hz : hx) - c; if (bu * hu >= 0) continue; const f = bu / (bu - hu), bn = X ? b.x : b.z, hn = X ? hx : hz, n = bn + (hn - bn) * f, lo = X ? q[0] : q[2], hi = X ? q[1] : q[3]; if (n < lo - .34 || n > hi + .34) continue; const dis = Math.abs(lo - (X ? k.x : k.z)) < Math.abs(hi - (X ? k.x : k.z)) ? hi + .5 : lo - .5, yan = Math.abs(bu) < .3 && (dis > hi ? bn > hi + .3 : bn < lo - .3) ? c - Math.sign(bu) * .5 : c + Math.sign(bu) * .1; /* ucuna varınca öbür yanına geçer: orada takılmaz */ R = X ? [dis, yan] : [yan, dis]; return true; } return false; }); return R; } }

// maç kurulurken: kapılı harita ise örtüyü takar
function kapiKur(M) { try { const s = sabit(M.H.ad, M.H); if (!s) return null; const q = new Kapilar(M, s); M.H = q.H; return q; } catch (e) { console.error('kapı kurulamadı', e); return null; } }
module.exports = { kapiKur, hazir, sabit, Kapilar };

// SON CEPHE – siper havanı (sürüm 55, Çanakkale): siperlerde yere kurulu 16 havan, her birinde 150 mermi. Kim kullanıyor, mermi, atış aralığı, yön ve
// uzaklık sınırı, uçuş, patlama ve hasar burada hesaplanır; telefon yalnız ister ve çizer. Yerler haritadan (HAVAN), yoksa ateş siperlerinden seçilir. Ortak bölüm: kurulu56.js.
'use strict';
const { Kurulu, say, sin, rnd, y1, y2, y3, aci } = require('./kurulu56.js');
const AY = { sayi: 16 /* haritada yer yoksa seçilen */, enCok: 40 /* haritadan gelen (1915: 30) */, n: 150, dol: 1.8 /* sn: sandıktan mermi alma; her atıştan sonra elle istenir */, ara: 2200, hazir: 700, birak: .5 /* elden bırakma → namludan çıkış */, aci: Math.PI / 3, en: 420, az: 40, r: 7, hasar: 110, arac: 450 /* tank topunun (900) yarısı */, yakin: 2.6, kop: 1.7, h: 1.12 };
// yay: istemcideki havan56.js ile aynı. d: yatay uzaklık → tepe yüksekliği ve uçuş süresi
const tepe = d => Math.max(38, d * .45), sure = d => 2.6 + d / 85;
const yay = (d, dy) => { const T = sure(d), h = tepe(d); return { T, g: 8 * h / T / T, vy: (dy + 4 * h) / T }; };
const gok = (H, x, y, z) => H.isin(x, y, z, 0, 1, 0, 60) >= 59;
// namlunun önü ve üstü açık mı (en alçak atış açısı ~61°)
function acik(H, x, y, z, yaw) { if (!gok(H, x, y + 1.3, z)) return false; for (const a of [0, -.8, .8]) { const c = .5, s = Math.sqrt(1 - c * c); if (H.isin(x, y + 1.25, z, Math.sin(yaw + a) * c, s, Math.cos(yaw + a) * c, 40) < 39) return false; } return true; }
// yanında çömelecek yer: önce sol, olmazsa sağ
function yan(H, m) { const fx = Math.sin(m.yaw), fz = Math.cos(m.yaw); for (const s of [-1, 1]) { const x = m.x - fz * s * .5 - fx * .24, z = m.z + fx * s * .5 - fz * .24, y = H.zemin(x, z, m.y + .3); if (Math.abs(y - m.y) < .35 && (H.engel ? !H.engel(x, z, .22, y) : true)) return [s, x, y, z]; } return [-1, m.x - fx * .24 + fz * .5, m.y, m.z - fz * .24 - fx * .5]; }
// haritada yer yoksa: ateş siperlerinde arka duvar dibi, birbirinden en uzak 16 nokta
function gecici(H) { const SP = H.SP, L = []; if (!SP) return L; for (const s of SP.S) { if (s.tip !== 0 || s.L < 4 || !s.yan || s.mut) continue; const k = s.L / 2, rx = -s.uz * s.yan, rz = s.ux * s.yan, x = s.ax + s.ux * k - rx * .74, z = s.az + s.uz * k - rz * .74, y = H.yer(x, z), yaw = Math.atan2(rx, rz); if (!Number.isFinite(y) || !acik(H, x, y, z, yaw)) continue; L.push([x, z, y, yaw]); }
  if (!L.length) return L; const S = [L.reduce((a, b) => Math.hypot(a[0], a[1]) < Math.hypot(b[0], b[1]) ? a : b)]; while (S.length < AY.sayi && S.length < L.length) { let en = null, ed = -1; for (const q of L) { let d = 1e9; for (const s of S) d = Math.min(d, Math.hypot(q[0] - s[0], q[1] - s[1])); if (d > ed) { ed = d; en = q; } } if (ed <= 0) break; S.push(en); } return S; }

class Havan extends Kurulu {
  constructor(M, L) { super(M, { kod: 'hvn', tur: 'havan', r: AY.r, hasar: AY.hasar, us: 1.2, ses: 260, araca: (a, k) => AY.arac * k, botEn: 3, botUzak: 320, botGel: 85, botAt: [2, 3], botAra: [35, 70] });
    this.L = L.slice(0, 
AY.enCok).map((h, i) => { const m = { i, x: +h[0], z: +h[1], y: +h[2], yaw: +h[3] || 0, n: AY.n, b: null, a: 0, d: 160, t: -1e9, bt: 0, sus: 0, yay: 0, dol: 1 /* 0 boş, 1 dolu, 2 dolduruluyor */, dT: 0 }; const [s, sx, sy, sz] = yan(M.H, m); return Object.assign(m, { s, sx, sy, sz }); }); }
  bilgi() { return this.L.map(m => [y2(m.x), y2(m.y), y2(m.z), y3(m.yaw), m.s, m.n, m.b ? m.b.i : -1, y2(m.a), Math.round(m.d), m.dol]); }
  durum(m, kime) { const o = { k: 'hvn', i: m.i, b: m.b ? m.b.i : -1, n: m.n, a: y2(m.a), d: Math.round(m.d), q: m.dol }; kime ? this.M.yolla(kime, o) : this.M.herkes(o); }
  bin(u, i, now) { const m = Number.isInteger(i) ? this.L[i] : null; if (!m) return false; if (u.hvn === m) return true; if (u.hvn || u.obs || u.rkt || !this.uygun(u) || m.b || m.n <= 0 || Math.hypot(u.x - m.x, u.z - m.z) > AY.yakin || Math.abs(u.y - m.y) > 1.6) { if (!u.bot) this.durum(m, u); return false; }
    m.b = u; u.hvn = m; m.bt = now; m.t0 = this.M.t; m.a = 0; m.d = 160; this.durum(m); return true; }
  in(u) { const m = u.hvn; if (!m) return; u.hvn = null; if (m.b === u) { m.b = null; if (m.dol === 2) m.dol = 0; /* yarım dolum sayılmaz; mermi eksilmemiştir */ this.durum(m); } }
  // her atıştan sonra mermi elle istenir; süre dolunca dolu sayılır, mermi yalnız atışta eksilir
  doldur(u) { const m = u.hvn; if (!m || m.b !== u || m.dol !== 0 || m.n <= 0 || !this.uygun(u) || this.M.t - m.aT < .8) { if (m && !u.bot) this.durum(m, u); return false; } m.dol = 2; m.dT = this.M.t; this.M.yayin3({ k: 'hvnD', i: m.i, b: u.i }, m.x, m.z, 300); return true; }
  nisan(u, y, d) { const m = u.hvn; if (!m || !say(y) || !say(d) || Math.abs(y) > AY.aci + .01 || d < AY.az - 1 || d > AY.en + 1) return false; m.a = sin(y, -AY.aci, AY.aci); m.d = sin(d, AY.az, AY.en); return true; }
  at(u, y, d, now) { const m = u.hvn; if (!m || m.b !== u || !this.uygun(u) || m.n <= 0 || m.dol !== 1 || now - m.t < AY.ara * .95 || now - (u.hvT || 0) < AY.ara * .95 || now - m.bt < AY.hazir * .9 || !this.nisan(u, y, d)) { if (m && !u.bot) this.durum(m, u); return false; }
    m.n--; m.dol = 0; m.aT = this.M.t; m.t = u.hvT = now; m.yay = 0; const M = this.M, w = m.yaw + m.a, sw = Math.sin(w), cw = Math.cos(w), q = M.H.yer(m.x + sw * m.d, m.z + cw * m.d), ty = Number.isFinite(q) ? q : m.y, y0 = m.y + AY.h, Y = yay(m.d, ty - y0), v = (m.d - .2) / Y.T;
    const s = this.firlat({ i: m.i, by: u, t: -AY.birak, T: Y.T + 4, g: Y.g, x0: m.x + sw * .2, y0, z0: m.z + cw * .2, vx: sw * v, vy: Y.vy, vz: cw * v, tx: m.x + sw * m.d, tz: m.z + cw * m.d }); M.yayin3({ k: 'hvnA', i: m.i, b: u.i, id: s.id, a: y3(m.a), d: y1(m.d), y: y2(ty), n: m.n }, m.x, m.z, 1200); return true; }
  bak(m) { const u = m.b; return this.bagli(u, m.t0) && Math.hypot(u.x - m.sx, u.z - m.sz) < (this.M.t - m.t0 < 1.2 ? AY.yakin + .4 : AY.kop) && Math.abs(u.y - m.sy) < 1.5; }
  adim(dt) { const M = this.M; for (const m of this.L) { if (m.b && !this.bak(m)) this.in(m.b); if (m.dol === 2 && M.t - m.dT >= AY.dol) { m.dol = 1; this.durum(m); } } if (this.uc.length) this.ucus(dt);
    if (M.tik % 4 === 0) for (const m of this.L) if (m.b) { const q = Math.round(m.a * 50) * 1000 + Math.round(m.d); if (q !== m.yay) { m.yay = q; M.yayin3({ k: 'hvnN', i: m.i, a: y2(m.a), d: Math.round(m.d) }, m.x, m.z, 120); } }
    if (M.t > this.botT) { this.botT = M.t + rnd(5, 9); this.botSec(); } }
  mesaj(u, m, now) { if (m.is === 'bin') this.bin(u, m.i, now); else if (m.is === 'in') this.in(u); else if (m.is === 'dol') this.doldur(u); else if (m.is === 'nis') { if (now - (u.hvN || 0) < 90) return; u.hvN = now; this.nisan(u, m.y, m.u); } else if (m.is === 'at') this.at(u, m.y, m.u, now); }

  // ---- botlar: çatışmadaki oyuncunun çevresinde, seyrek ve sapmalı
  kullanan(m) { return m.b; } bosMu(m) { return !m.b && m.n > 0; } botYer(m) { return [m.sx, m.sy, m.sz]; } hedef(b, m) { return this.dusman(b, m, 60, 330, .95); }
  botIs(b, m, h, dt) { const M = this.M; b.kx = b.kz = 0; b.leg = 0; b.durus = 1; b.klip = 'Crouch_Idle'; b.pitch = .1; b.x = m.sx; b.z = m.sz; b.y = m.sy; b.yaw += aci(m.yaw + m.a - b.yaw) * Math.min(1, dt * 5);
    if (h.yeni) { m.a += (h.a - m.a) * Math.min(1, dt * 2); m.d += (h.d - m.d) * Math.min(1, dt * 2); } if (m.dol === 0) this.doldur(b); if (M.t < h.son || m.dol !== 1) return true;
    if (h.n-- <= 0) { this.botBirak(b); return true; } if (!h.yeni) { h.n++; const t = this.hedef(b, m); if (!t) return this.botBirak(b); const q = rnd(0, 6.283), s = t.bot ? 2 + Math.random() * 12 : 5 + Math.random() * 17, x = t.x + Math.sin(q) * s, z = t.z + Math.cos(q) * s; h.a = sin(aci(Math.atan2(x - m.x, z - m.z) - m.yaw), -AY.aci, AY.aci); h.d = sin(Math.hypot(x - m.x, z - m.z), AY.az, AY.en); h.yeni = 1; h.son = M.t + rnd(1.8, 3); return true; }
    h.yeni = 0; this.at(b, h.a, h.d, Date.now()); h.son = M.t + rnd(3.5, 6.5); return true; }
}
// yalnız Çanakkale maçı (arenada yok)
function kur(M) { M.havan = null; if (M.hr !== 'canakkale' || M.AY || !M.H.SP) return; const J = M.H.havan, L = Array.isArray(J) && J.length ? J : gecici(M.H.duz || M.H); if (L.length) M.havan = new Havan(M, L); }
module.exports = { AY, kur, Havan, gecici, tepe, sure, yay };

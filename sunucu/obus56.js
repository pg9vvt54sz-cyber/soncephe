// SON CEPHE – topçu mevzisi (sürüm 55, Çanakkale): torba halkası içinde 6 ağır obüs, her birinde 40 mermi. İki yer: nişancı ve doldurucu; tek kişi ikisini de yapar.
// Kim kullanıyor, dolum, mermi, namlu hızı ve sınırı, uçuş, patlama ve hasar burada hesaplanır; telefon yalnız ister ve çizer. Ortak bölüm: kurulu56.js.
'use strict';
const { Kurulu, say, sin, rnd, y1, y2, y3, aci } = require('./kurulu56.js');
const D2 = Math.PI / 180, AY = { n: 40, v: 152, g: 12, aci: 35 * D2, az: -3 * D2, en: 45 * D2, don: 26 * D2 /* rad/sn, en çok */, tek: 7, iki: 4, ara: 1500, r: 10, hasar: 240, yakin: 3.2, kop: 5, h: 1.35, uz: 3.3 };
// yatay uzaklık d, yükseklik farkı dy → alçak yörüngenin namlu açısı (yetişmezse en uzun atış)
const cozum = (d, dy = 0) => { const v2 = AY.v * AY.v, k = v2 * v2 - AY.g * (AY.g * d * d + 2 * dy * v2); return k < 0 ? AY.en : sin(Math.atan2(v2 - Math.sqrt(k), AY.g * d), AY.az, AY.en); };
const EV = [[.86, -.98], [-.52, -1.62], [-2.25, -.95]]; // yerler (topun önü +z, solu +x): nişancı, kamanın yanı, kasanın önü

class Obus extends Kurulu {
  constructor(M, L, KS) { super(M, { kod: 'obs', tur: 'obus', r: AY.r, hasar: AY.hasar, us: 1.4, ses: 600, sesUzak: 420, govde: 1, araca: (a, k) => (a.t.can || 3000) * (a.t.top || a.t.siper ? .52 : 1.02) * k, botEn: 2, botUzak: 750, botGel: 130, botAt: [1, 2], botAra: [60, 110] });
    this.L = L.map((h, i) => ({ i, x: +h[0], z: +h[1], y: +h[2], yaw: +h[3] || 0, ks: KS?.[i] || null, n: AY.n, b: null, y2: null, dol: 1, dT: 0, dS: 0, dK: null, a: 0, e: 6 * D2, t: -1e9, nT: 0, sus: 0, yay: 0 })); }
  yerel(m, x, z) { const s = Math.sin(m.yaw), c = Math.cos(m.yaw); return [m.x + x * c + z * s, m.y, m.z - x * s + z * c]; }
  don(m, x, z) { const s = Math.sin(m.a), c = Math.cos(m.a); return this.yerel(m, x * c + z * s, z * c - x * s); } // namluyla dönen yer
  // [x, y, z, yaw, nişancı, doldurucu, mermi, dolum (0 boş, 1 dolu, 2 dolduruluyor), geçen süre, dolduran, tek mi, yön, yükseliş]
  bilgi() { return this.L.map(m => [y2(m.x), y2(m.y), y2(m.z), y3(m.yaw), m.b ? m.b.i : -1, m.y2 ? m.y2.i : -1, m.n, m.dol, m.dol === 2 ? y1(this.M.t - m.dT) : 0, m.dK ? m.dK.i : -1, m.dS === AY.tek ? 1 : 0, y3(m.a), y3(m.e)]); }
  durum(m, kime) { const o = { k: 'obs', i: m.i, b: m.b ? m.b.i : -1, y: m.y2 ? m.y2.i : -1, n: m.n, d: m.dol }; kime ? this.M.yolla(kime, o) : this.M.herkes(o); }
  bin(u, i, now) { const m = Number.isInteger(i) ? this.L[i] : null; if (!m) return false; if (u.obs === m) return true; const y = m.b && !m.y2; if (u.obs || u.hvn || u.rkt || !this.uygun(u) || m.n <= 0 || m.b && (!y || !this.M.dost(m.b, u)) || Math.hypot(u.x - m.x, u.z - m.z) > AY.yakin || Math.abs(u.y - m.y) > 1.6) { if (!u.bot) this.durum(m, u); return false; }
    if (y) { m.y2 = u; } else { m.b = u; m.nT = now; } u.obs = m; u.obT = this.M.t; this.durum(m); return true; }
  // nişancı ayrılırsa doldurucu nişancı olur; dolduran ayrılırsa mermi sürülmemiş sayılır
  in(u) { const m = u.obs; if (!m) return; u.obs = null; if (m.dK === u && m.dol === 2) { m.dol = 0; m.dK = null; } if (m.y2 === u) m.y2 = null; else if (m.b === u) { m.b = m.y2; m.y2 = null; m.nT = Date.now(); } this.durum(m); }
  // namlu ağırdır: telefondan gelen açı, geçen süreye göre dönebileceği kadar kabul edilir
  nisan(u, a, e, now) { const m = u.obs; if (!m || m.b !== u || !say(a) || !say(e) || Math.abs(a) > AY.aci + .01 || e < AY.az - .01 || e > AY.en + .01) return false; const en = AY.don * 1.15 * (sin((now - m.nT) / 1000, 0, .6) + .015); m.nT = now; m.a = sin(m.a + sin(a - m.a, -en, en), -AY.aci, AY.aci); m.e = sin(m.e + sin(e - m.e, -en, en), AY.az, AY.en); return true; }
  doldur(u) { const m = u.obs; if (!m) return false; const kim = m.y2 || m.b; if (kim !== u || m.dol !== 0 || m.n <= 0 || !this.uygun(u)) { if (!u.bot) this.durum(m, u); return false; } m.dol = 2; m.dK = u; m.dS = m.y2 ? AY.iki : AY.tek; m.dT = this.M.t; this.M.herkes({ k: 'obsD', i: m.i, b: u.i, s: m.y2 ? 0 : 1 }); return true; }
  at(u, a, e, now) { const m = u.obs; if (!m || m.b !== u || !this.uygun(u) || m.n <= 0 || m.dol !== 1 || now - m.t < AY.ara * .95 || !this.nisan(u, a, e, now)) { if (m && !u.bot) this.durum(m, u); return false; }
    m.n--; m.dol = 0; m.dK = null; m.t = now; const w = m.yaw + m.a, ce = Math.cos(m.e), dx = Math.sin(w) * ce, dy = Math.sin(m.e), dz = Math.cos(w) * ce, s = this.firlat({ i: m.i, by: u, t: 0, T: 40, g: AY.g, x0: m.x + dx * AY.uz, y0: m.y + AY.h + dy * AY.uz, z0: m.z + dz * AY.uz, vx: dx * AY.v, vy: dy * AY.v, vz: dz * AY.v }); u.atT = this.M.t; u.obT = this.M.t; this.M.herkes({ k: 'obsA', i: m.i, b: u.i, id: s.id, a: +m.a.toFixed(4), e: +m.e.toFixed(4), n: m.n }); return true; }
  bak(m, u) { return this.bagli(u, u.obT, true) && Math.hypot(u.x - m.x, u.z - m.z) < AY.kop && Math.abs(u.y - m.y) < 1.7; }
  adim(dt) { const M = this.M; for (const m of this.L) { if (m.y2 && !this.bak(m, m.y2)) this.in(m.y2); if (m.b && !this.bak(m, m.b)) this.in(m.b); if (m.dol === 2 && M.t - m.dT >= m.dS) { m.dol = 1; m.dK = null; this.durum(m); } } if (this.uc.length) this.ucus(dt);
    if (M.tik % 4 === 0) for (const m of this.L) if (m.b) { const q = Math.round(m.a * 200) * 1000 + Math.round(m.e * 200); if (q !== m.yay) { m.yay = q; M.yayin3({ k: 'obsN', i: m.i, a: y3(m.a), e: y3(m.e) }, m.x, m.z, 260); } }
    if (M.tik % 3 === 0) for (const b of M.birim) if (b.bot && b.al && b.vh < 0) for (const m of this.L) this.it(m, b); if (M.t > this.botT) { this.botT = M.t + rnd(9, 15); this.botSec(); } }
  // gövde ve kasa yığını botları geçirmez (oyuncuyu telefonu durdurur)
  it(m, b) { const dx = b.x - m.x, dz = b.z - m.z; if (Math.abs(dx) > 4 || Math.abs(dz) > 4 || Math.abs(b.y - m.y) > 1.5 || b.obs || b.hvB?.m === m) return; const q = itme(m, dx, dz); if (q) { b.x = m.x + q[0]; b.z = m.z + q[1]; } }
  mesaj(u, m, now) { if (m.is === 'bin') this.bin(u, m.i, now); else if (m.is === 'in') this.in(u); else if (m.is === 'dol') this.doldur(u); else if (m.is === 'nis') { if (now - (u.obN || 0) < 60) return; u.obN = now; this.nisan(u, m.y, m.u, now); } else if (m.is === 'at') this.at(u, m.y, m.u, now); }

  // ---- botlar: seyrek (dakikada en çok 2 atış) ve sapmalı
  kullanan(m) { return m.b; } bosMu(m) { return !m.b && m.n > 0; } botYer(m) { return this.don(m, ...EV[0]); }
  hedef(b, m) { const M = this.M, t = this.dusman(b, m, 110, 1100, AY.aci * .95); if (t) return t; const V = M.kale?.V, k = V && { x: V.x, y: M.kale.y || 0, z: V.z }; if (!k || !say(k.x) || !say(k.z) || M.kale.kapali?.(k.x, k.y + 1, k.z)) return null; const d = Math.hypot(k.x - m.x, k.z - m.z); return d > 110 && Math.abs(aci(Math.atan2(k.x - m.x, k.z - m.z) - m.yaw)) < AY.aci * .95 && Math.random() < .5 ? { x: k.x, y: k.y + 1, z: k.z, bot: 1 } : null; }
  botIs(b, m, h, dt) { const M = this.M, L = m.dol === 2 ? this.yol(m, M.t - m.dT, m.dS) : null, P = L || this.don(m, ...EV[0]); h.t = Math.max(h.t, M.t - 60); b.kx = b.kz = 0; b.leg = 0; b.durus = 0; b.pitch = 0; const dx = P[0] - b.x, dz = P[2] - b.z, d = Math.hypot(dx, dz); if (d > .06) { this.kay(b, dx, dz, d, 3.6, dt); } else { b.klip = 'Idle'; b.yaw += aci(m.yaw + m.a - b.yaw) * Math.min(1, dt * 6); }
    if (m.dol === 2) return true; if (m.dol === 0) { if (h.n <= 0) { this.botBirak(b); return true; } this.doldur(b); return true; }
    if (h.yeni) { const now = Date.now(); this.nisan(b, h.a, h.e, now); } if (M.t < h.son) return true;
    if (!h.yeni) { if (h.n <= 0) { this.botBirak(b); return true; } const t = this.hedef(b, m); if (!t) return this.botBirak(b); const q = rnd(0, 6.283), s = t.bot ? 3 + Math.random() * 16 : 9 + Math.random() * 20, x = t.x + Math.sin(q) * s, z = t.z + Math.cos(q) * s; h.a = sin(aci(Math.atan2(x - m.x, z - m.z) - m.yaw), -AY.aci, AY.aci); h.e = cozum(Math.hypot(x - m.x, z - m.z), t.y - m.y - AY.h); h.yeni = 1; h.son = M.t + rnd(3, 5); return true; }
    if (Date.now() - (this.bA?.[m.i] || 0) < 30000) return true; (this.bA ||= {})[m.i] = Date.now(); h.yeni = 0; h.n--; this.at(b, h.a, h.e, Date.now()); h.son = M.t + rnd(1.5, 3); return true; }
  // dolum yürüyüşü (istemcideki obus56.js ile aynı): kasaya git, al, kamaya dön, sür, yerine dön
  yol(m, t, S) { const E = S === AY.tek ? EVRE.tek : EVRE.iki; return t < E[1] ? this.yerel(m, ...EV[2]) : t < E[5] ? this.don(m, ...EV[1]) : this.don(m, ...EV[0]); }
}
// evre sonları (sn): kasaya varış, mermiyi alış, kamaya varış, kama açıldı, mermi sürüldü, kama kapandı, bitti
const EVRE = { tek: [1.6, 2.5, 4.2, 4.7, 5.9, 6.4, 7], iki: [.8, 1.3, 2.3, 2.6, 3.4, 3.8, 4] };
// kişi (topa göre dx, dz) gövdenin ya da kasaların içindeyse dışarı itilmiş yeri verir
function itme(m, dx, dz) { const s = Math.sin(m.yaw), c = Math.cos(m.yaw); let x = dx * c - dz * s, z = dx * s + dz * c, v = 0; { const k = sin(z, -1.0, .9), a = x, b = z - k, d = Math.hypot(a, b); if (d < .72) { const q = d > .01 ? .72 / d : 0; x = d > .01 ? a * q : .72; z = k + b * q; v = 1; } } for (const w of [1, -1]) { const a = x - w, k = sin(z, -.45, .45), b = z - k, d = Math.hypot(a, b); if (d < .42 && d > .01) { x = w + a * .42 / d; z = k + b * .42 / d; v = 1; } }
  { const a = x + 3.3, b = z + .5; if (Math.abs(a) < .95 && Math.abs(b) < 2.05 && x > -5) { const p = .95 - Math.abs(a), q = 2.05 - Math.abs(b); if (p < q) x += Math.sign(a || 1) * p; else z += Math.sign(b || 1) * q; v = 1; } } return v ? [x * c + z * s, z * c - x * s] : null; }
function kur(M) { M.obus = null; if (M.hr !== 'canakkale' || M.AY) return; const L = M.H.OBUS; if (Array.isArray(L) && L.length) M.obus = new Obus(M, L, M.H.OBUS_KASA); }
module.exports = { AY, EV, EVRE, kur, Obus, cozum, itme };

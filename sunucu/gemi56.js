// SON CEPHE – topçu gemileri (sürüm 56, Çanakkale): açıkta ağır ağır dolaşan üç gemiden rasgele biri yaklaşık 2 dakikada bir karaya 3–5 mermilik salvo atar.
// Hava saldırısının (hucum52.js) parçasıdır: patlamayı, düşme sırasını ve hasar kuralını o yürütür (can 15'in altına inmez, siper ve tünel korur). Belirli kişiyi hedeflemez.
// Merminin yolu burada hesaplanır; telefon aynı eğriyi çizer (site/gemi56.js). Kalkan varken karargâha düşmez, kubbenin içinden de geçmez.
'use strict';
const rnd = (a, b) => a + Math.random() * (b - a), y1 = v => Math.round(v * 10) / 10, y2 = v => Math.round(v * 100) / 100;
// YOL: dolaştığı halkanın ortası [x, z] ve başlangıç açısı; r: halkanın yarıçapı, tur: bir turun süresi (sn). KULE: [z, namlu yüksekliği, namlu ucu]. İstemcide de aynı (test karşılaştırır)
const GM = { YOL: [[-40, -1120, 0], [815, 860, 2.1], [-1120, -265, 4.2]], r: 90, tur: 330, KULE: [[36.5, 8.7, 13.6], [-38.5, 8.1, 13.6]], G: 9.81 };
const AT = { ilk: [60, 90], ara: [110, 130], hazir: 5, bos: [1.5, 2.4], hiz: 150, enAz: 3.4, enCok: 8.5, dag: 26, R: 13, kalkan: 62 }; // hazir: kulelerin dönme süresi; dag: mermilerin dağılması (m)
// geminin t anındaki yeri ve başı (pruva yönü): halkada saat yönünün tersine, saniyede yaklaşık 1,7 m
const gemiYer = (i, t) => { const [x, z, a0] = GM.YOL[i], a = a0 + t / GM.tur * 6.283185; return [x + Math.sin(a) * GM.r, z + Math.cos(a) * GM.r, a + 1.570796]; };
const aci = a => Math.atan2(Math.sin(a), Math.cos(a));
class Gemi {
  constructor(hc) { this.hc = hc; this.M = hc.M; this.no = 0; this.s = null; this.sonra = +process.env.GEMI_ILK || this.sec((this.M.OTO || 0), AT.ilk); }
  // bir sonraki salvo: uçak saldırısıyla aynı ana denk gelmeyecek bir an
  sec(t, [a, b]) { const h = this.hc; let en = null; for (let i = 0; i < 40; i++) { const q = t + rnd(a, b); let u = Infinity; for (const p of [h.s ? h.s.t0 : -999, h.sonra, h.sonra + 120]) u = Math.min(u, q >= p ? q - p - 27 : p - q - 25); if (!en || u > en[0]) en = [u, q]; if (u > 5) break; } return en[1]; }
  bilgi() { const s = this.s; return s && this.M.t < s.bit ? { gm: s.m, gmy: y1(this.M.t - s.t0) } : {}; } // maça sonradan dönene
  // kalkan yerinde mi: merkez ve yarıçap
  kub() { const k = this.M.kale; if (!k || k.d !== 0) return null; const h = this.M.H.kale; return [h?.x || 0, h?.y || 0, h?.z || 0, h?.r || AT.kalkan]; }
  // hedef: haritanın rasgele bir kara parçası; yarısında çatışmanın olduğu yöre (hucum52 yer)
  yer() { const M = this.M, H = M.H, D = M.blD || {}, k = this.kub(); for (let i = 0; i < 80; i++) { let p; if (Math.random() < .5) p = this.hc.yer(); else { const a = rnd(0, 6.283), q = Math.sqrt(Math.random()) * Math.min(D.hr || 1e4, H.X - 80); p = [(D.hx || 0) + Math.cos(a) * q, (D.hz || 0) + Math.sin(a) * q]; } if (!p || Math.abs(p[0]) > H.X - 60 || Math.abs(p[1]) > H.Z - 60 || H.suda(p[0], p[1]) || k && Math.hypot(p[0] - k[0], p[1] - k[2]) < k[3] + AT.R + AT.dag) continue; return p; } return null; }
  // tek mermi: eğri boyunca ilk çarptığı yüzeyde biter. [an, kule, çıkış xyz, değdiği xyz, uçuş süresi] ya da null (kubbeye girer)
  mermi(g, tl, x, z) { const H = this.M.H, G = GM.G, [gx, gz, yon] = gemiYer(g, this.M.t + tl), hed = Math.atan2(x - gx, z - gz), rel = aci(hed - yon), on = Math.abs(rel) < 2.4, ar = Math.abs(rel) > .74, q = on && ar ? this.nk++ & 1 : on ? 0 : 1, [kz, ky, uc] = GM.KULE[q];
    const ax = gx + Math.sin(yon) * kz + Math.sin(hed) * uc, az = gz + Math.cos(yon) * kz + Math.cos(hed) * uc, ay = ky, hy = Math.max(0, H.yer(x, z)), L = Math.hypot(x - ax, z - az); let T = Math.max(AT.enAz, Math.min(AT.enCok, L / AT.hiz)); const vx = (x - ax) / T, vz = (z - az) / T, vy = (hy - ay) / T + G * T / 2, yr = t => [ax + vx * t, ay + vy * t - G * t * t / 2, az + vz * t], k = this.kub();
    if (k) for (let t = 0; t <= T; t += .05) { const p = yr(t); if (Math.hypot(p[0] - k[0], p[1] - k[1], p[2] - k[2]) < k[3] + 3) return null; }
    let bit = T + .6; for (let t = Math.min(T * .3, .9), p = yr(t); t < bit; t += .1) { const n = yr(t + .1), dx = n[0] - p[0], dy = n[1] - p[1], dz = n[2] - p[2], u = Math.hypot(dx, dy, dz); if (p[1] < H.yer(p[0], p[2]) + 22) { const e = H.isin(p[0], p[1], p[2], dx / u, dy / u, dz / u, u); if (e < u - .01) { bit = t + .1 * e / u; break; } } if (n[1] < 0) { bit = t + .1 * p[1] / (p[1] - n[1]); break; } p = n; } T = bit; const s = yr(T); if (H.suda(s[0], s[2]) || k && Math.hypot(s[0] - k[0], s[2] - k[2]) < k[3] + AT.R) return null;
    return [y2(tl), q, y1(ax), y1(ay), y1(az), y1(s[0]), y1(Math.max(0, s[1])), y1(s[2]), y2(T)]; }
  basla(p, g = Math.random() * GM.YOL.length | 0, n = 3 + (Math.random() * 3 | 0)) { const M = this.M, L = []; this.nk = 0; let tl = AT.hazir; for (let i = 0; i < n; i++) { let f = null; for (let j = 0; j < 8 && !f; j++) { const a = rnd(0, 6.283), k = Math.sqrt(Math.random()) * AT.dag; f = this.mermi(g, tl, p[0] + Math.cos(a) * k, p[1] + Math.sin(a) * k); } if (f) L.push(f); tl += rnd(...AT.bos); } if (L.length < 3) return null;
    const m = [++this.no, g, y1(p[0]), y1(p[1]), L]; this.s = { t0: M.t, m, bit: M.t + Math.max(...L.map(f => f[0] + f[8])) + 3 }; for (const f of L) this.hc.dusen.push({ t: M.t + f[0] + f[8], x: f[5], y: f[6], z: f[7], bom: 1, gemi: 1 }); M.herkes({ k: 'gm', gm: m, gmy: 0 }); M.S.gunluk?.(`maç ${M.id} gemi topu ${this.no}: gemi ${g + 1}, ${m[2]}, ${m[3]} · ${L.length} mermi`); return this.s; }
  adim() { const t = this.M.t; if (t < this.sonra) return; const h = this.hc; if (!process.env.GEMI_ARA && (h.sonra - t < 24 && h.sonra > t || h.s && t - h.s.t0 < h.s.m[5] + 12)) { this.sonra = t + 2; return; } // uçaklar geliyor ya da üstümüzde: biraz bekle
    for (let i = 0; i < 6; i++) { const p = this.yer(); if (p && this.basla(p)) break; } this.sonra = +process.env.GEMI_ARA ? t + +process.env.GEMI_ARA : this.sec(t, AT.ara); }
}
module.exports = { Gemi, GM, AT, gemiYer };

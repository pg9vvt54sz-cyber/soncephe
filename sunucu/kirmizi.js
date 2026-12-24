// SON CEPHE – kırmızı bölge: yaklaşık 7 dakikada bir haritanın rastgele bir yerine havadan bomba yağar.
// Yer, saat ve her bombanın düştüğü nokta sunucuda belirlenir. Oyuncuya önce bölge ('kb'), sonra her bomba düşmeden az önce ('kbb') bildirilir.
// Çatının altındaki korunur (bomba ilk çarptığı yüzeyde patlar, duvarın arkasını görmez). Yerde yatan yaralı yeniden vurulursa ölür (mac.js hasar).
'use strict';
const rnd = (a, b) => a + Math.random() * (b - a), y1 = v => Math.round(v * 10) / 10;
const ARA = +process.env.KIRMIZI_ARA || 420, UYARI = 12, SURE = 48, DUS = 1.6, YARICAP = 9.5, HASAR = 125;
class Kirmizi {
  constructor(m) { this.m = m; this.no = 0; this.z = null; this.sonra = 0; this.dusen = []; }
  bilgi() { const z = this.z; return z ? { kb: [z.n, z.x, z.z, z.r, UYARI, SURE], kby: y1(this.m.t - z.t0) } : {}; } // maça sonradan dönene
  sec(R) { const m = this.m, H = m.H, can = m.birim.filter(u => u.al && u.durum === 3), ger = can.filter(u => !u.bot);
    for (let i = 0; i < 60; i++) { const L = ger.length && Math.random() < .5 ? ger : can, u = L[Math.random() * L.length | 0]; if (!u) return null; const a = rnd(0, 6.283), k = Math.sqrt(Math.random()) * R * 1.1, x = u.x + Math.cos(a) * k, z = u.z + Math.sin(a) * k; if (Math.abs(x) > H.X - 60 || Math.abs(z) > H.Z - 60 || H.suda(x, z)) continue; return [x, z]; } return null; }
  adim() { const m = this.m, t = m.t, D = m.blD;
    for (let i = this.dusen.length - 1; i >= 0; i--) { const b = this.dusen[i]; if (t < b.t) continue; this.dusen.splice(i, 1); m.patla(b.x, b.y, b.z, YARICAP, HASAR, null, 'kirmizi'); }
    const z = this.z; if (z) { const y = t - z.t0; if (y > UYARI + SURE) { this.z = null; return; } if (y < UYARI || t < this.sonra) return; this.sonra = t + rnd(.42, .8);
      const a = rnd(0, 6.283), k = Math.sqrt(Math.random()) * z.r, x = z.x + Math.cos(a) * k, q = z.z + Math.sin(a) * k, H = m.H, ust = H.yer(x, q) + 90, y0 = ust - H.isin(x, ust, q, 0, -1, 0, 140), b = { x: y1(x), y: y1(Math.max(H.yer(x, q), y0 || 0)), z: y1(q), t: t + DUS }; this.dusen.push(b); m.yayin3({ k: 'kbb', x: b.x, y: b.y, z: b.z, s: DUS }, b.x, b.z, 900); return; }
    if (t < (this.no + 1) * ARA) return; this.no++; if (D.bit || D.hr < 60) return; // son dar alanlarda atılmaz
    const R = Math.min(m.H.X > 2000 ? 220 : 150, D.hr * .5), p = this.sec(R); if (!p) return; this.z = { n: this.no, x: y1(p[0]), z: y1(p[1]), r: Math.round(R), t0: t }; this.sonra = 0; m.herkes({ k: 'kb', ...this.bilgi() }); m.S.gunluk?.(`maç ${m.id} kırmızı bölge ${this.no}: ${this.z.x}, ${this.z.z} r ${this.z.r}`); }
}
module.exports = { Kirmizi, ARA, UYARI, SURE };

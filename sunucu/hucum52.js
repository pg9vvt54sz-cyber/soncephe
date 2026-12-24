// SON CEPHE – hava saldırısı (sürüm 52, Çanakkale): arada bir savaş uçağı kolu geçer ve füze atar.
// Rota, her füzenin atıldığı an ve değdiği nokta burada hesaplanır; telefon yalnız çizer. Önce siren çalar, füzeler sonra gelir.
// Füzeler belirli bir oyuncuyu hedeflemez. İlk çarptığı yüzeyde patlar: siper, tünel, sığınak ve kaya korur (mac.js patla görüş denetimi).
'use strict';
const rnd = (a, b) => a + Math.random() * (b - a), y1 = v => Math.round(v * 10) / 10, y2 = v => Math.round(v * 100) / 100;
// V: uçağın hızı, ust: yerden yükseklik, F: füzenin hızı (m/sn), bas: füzenin hedeften kaç metre önce bırakıldığı, R/hasar: patlama. İlk dördü istemcide de aynı (site/hucum52.js)
const AY = { V: 140, ust: 95, F: 235, bas: 440, uyari: 7.5, adet: 4, R: 10, hasar: 130, arac: 620, ilk: [130, 190], ara: [60, 150] };
const KOL = [[0, 0], [-34, 42], [34, 42]]; // uçakların kol düzeni: [yana, geride]
const acik = M => !!M.H.hucum || !!process.env.HUCUM_HR && process.env.HUCUM_HR === M.hr;
const kur = M => acik(M) && M.blg ? new Hucum(M) : null;
class Hucum {
  constructor(M) { this.M = M; this.no = 0; this.s = null; this.dusen = []; this.sonra = +process.env.HUCUM_ILK || rnd(...AY.ilk); }
  bilgi() { const s = this.s; return s && this.M.t - s.t0 < 18 ? { hc: s.m, hcy: y1(this.M.t - s.t0) } : {}; } // maça sonradan dönene
  // saldırının ortası: çoğu kez savaşın olduğu yere yakın, kimsenin tam üstüne değil; bazen alanın rasgele bir yeri
  yer() { const M = this.M, H = M.H, D = M.blD, L = M.birim.filter(u => u.al && u.durum === 3), ger = L.filter(u => !u.bot); if (!L.length) return null;
    for (let i = 0; i < 60; i++) { let x, z; const a = rnd(0, 6.283); if (Math.random() < .7) { const q = ger.length && Math.random() < .5 ? ger : L, u = q[Math.random() * q.length | 0], k = rnd(45, 240); x = u.x + Math.cos(a) * k; z = u.z + Math.sin(a) * k; } else { const k = Math.sqrt(Math.random()) * Math.min(D.hr || 1e4, H.X - 200); x = (D.hx || 0) + Math.cos(a) * k; z = (D.hz || 0) + Math.sin(a) * k; }
      if (Math.abs(x) > H.X - 120 || Math.abs(z) > H.Z - 120 || H.suda(x, z)) continue; return [x, z]; } return null; }
  basla(p, a = rnd(0, 6.283), n = Math.random() < .55 ? 3 : 2) { const M = this.M, H = M.H, [x, z] = p, sx = Math.sin(a), sz = Math.cos(a); let Y = -1e9; for (let k = -520; k <= 520; k += 80) Y = Math.max(Y, H.yer(x + sx * k, z + sz * k)); Y = Math.max(0, Y) + AY.ust;
    const tg = AY.uyari + (AY.bas + 48) / AY.V, F = []; // tg: öndeki uçağın saldırı ortasının üstüne geldiği an
    for (let i = 0; i < n; i++) { const [l, b] = KOL[i]; for (let j = 0; j < AY.adet; j++) { const ks = (j - (AY.adet - 1) / 2) * 25 + rnd(-8, 8), kl = l * .7 + rnd(-13, 13), hx = x + sx * ks + sz * kl, hz = z + sz * ks - sx * kl, tl = tg + (ks - AY.bas + b) / AY.V, us = ks - AY.bas, kn = j & 1 ? 2.3 : -2.3, ax = x + sx * us + sz * (l + kn), az = z + sz * us - sx * (l + kn), ay = Y - 1.2;
      const hy = H.yer(hx, hz) - 1, dx = hx - ax, dy = hy - ay, dz = hz - az, L = Math.hypot(dx, dy, dz), t = Math.min(L, H.isin(ax, ay, az, dx / L, dy / L, dz / L, L)); let vx = ax + dx / L * t, vy = ay + dy / L * t, vz = az + dz / L * t; if (vy < 0) { const k = ay / (ay - vy); vx = ax + (vx - ax) * k; vz = az + (vz - az) * k; vy = 0; } F.push([i, y2(tl), y1(ax), y1(ay), y1(az), y1(vx), y1(vy), y1(vz), y2(t / AY.F)]); } }
    F.sort((p, q) => p[1] - q[1]); const m = [++this.no, y1(x), y1(z), y2(a), y1(Y), y2(tg), n, F]; this.s = { t0: M.t, m }; for (const f of F) this.dusen.push({ t: M.t + f[1] + f[8], x: f[5], y: f[6], z: f[7] }); M.herkes({ k: 'hc', hc: m, hcy: 0 }); M.S.gunluk?.(`maç ${M.id} hava saldırısı ${this.no}: ${y1(x)}, ${y1(z)} · ${n} uçak`); return this.s; }
  patla(b) { const M = this.M; M.patla(b.x, b.y + .2, b.z, AY.R, AY.hasar, null, 'kirmizi'); for (const a of [...M.arac]) { if (!(a.can > 0)) continue; const r = AY.R * .8 + (a.t.r || 2.4) * .6, d = Math.hypot(a.x - b.x, (a.y || 0) + 1.2 - b.y, a.z - b.z); if (d < r && M.H.gorur(b.x, b.y + .6, b.z, a.x, (a.y || 0) + 1.5, a.z, 2.6)) M.aracHasar(a, AY.arac * (1 - d / r * .7), null); } }
  adim() { const M = this.M, t = M.t; for (let i = this.dusen.length - 1; i >= 0; i--) { const b = this.dusen[i]; if (t < b.t) continue; this.dusen.splice(i, 1); this.patla(b); }
    if (t < this.sonra) return; this.sonra = t + (+process.env.HUCUM_ARA || rnd(...AY.ara)); const D = M.blD; if (D && (D.bit || D.var_ && D.hr < 60)) return; const p = this.yer(); if (p) this.basla(p); } // son dar alanda uçak gelmez
}
module.exports = { kur, AY, KOL };

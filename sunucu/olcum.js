// SON CEPHE – telefonlardan gelen akıcılık ölçümleri. Son 120 kayıt tutulur; ad ve kimlik yazılmaz. /saglik yanıtında son 12 kayıt görünür.
'use strict';
const fs = require('fs'), path = require('path');
const SAYI = { fps: 400, dus: 400, dus1: 400, isi: 9, tem: 9, kor: 1, gol: 1, ucMs: 600000, atMs: 600000, parMs: 600000, inMs: 600000, gun: 5000, p95: 5000, is: 5000, is95: 5000, takilma: 5000, sn: 600, d: 9, oto: 1, cizim: 20000, ucgen: 5e7, olcek: 9, hedef: 400, en: 9000, boy: 9000, dpr: 9, kisi: 400, ms: 60000, hat: 60000, hatO: 60000, ekr: 5000, hiz: 500, mac: 36000, ekz: 5000, kom: 5000, kart: 5000, bsm: 9, krt: 1, tuv: 5000, krk: 5000 }, YAZI = { gpu: 48, ist: 24, hr: 12, sur: 12, tur: 12 };
const ADIM = ['bos', 'c60', 'c240', 'u400', 'piksel', 'piksel2', 'golge512', 'golge2048', 'iskelet', 'arayuz', 'filtre', 'lobi', 'bos2']; // FPS testi (fpstest51.js): adım → [kare hızı, %95 aralık, kare işi, komut süresi, ekran kartı süresi]
class Olcum {
  constructor(veri) { this.f = path.join(veri, 'olcum.json'); this.L = []; this.D = []; this.T = new Map(); try { const j = JSON.parse(fs.readFileSync(this.f, 'utf8')); if (Array.isArray(j)) { this.L = j.filter(o => !o.deney).slice(-120); this.D = j.filter(o => o.deney).slice(-20); } } catch {} }
  al(gid, m) { const n = Date.now(); if (n - (this.T.get(gid) || 0) < 15000) return false; if (this.T.size > 5000) this.T.clear(); this.T.set(gid, n); const o = { t: new Date(n).toISOString().slice(0, 16) }; for (const k in SAYI) if (Number.isFinite(m[k]) && m[k] >= -1 && m[k] <= SAYI[k]) o[k] = Math.round(m[k] * 100) / 100; for (const k in YAZI) if (typeof m[k] === 'string') o[k] = m[k].replace(/[^\p{L}\p{N} ().,_-]/gu, '').slice(0, YAZI[k]);
    const dn = m.deney && typeof m.deney === 'object' ? m.deney : null; if (dn) { const q = {}; for (const a of ADIM) { const v = dn[a]; if (Array.isArray(v) && v.length === 5 && v.every(x => Number.isFinite(x) && x >= -1 && x < 5000)) q[a] = v.map(x => Math.round(x * 10) / 10); } if (!Object.keys(q).length) return false; o.deney = q; this.D.push(o); if (this.D.length > 20) this.D.shift(); }
    else { if (o.fps == null) return false; this.L.push(o); if (this.L.length > 120) this.L.shift(); } clearTimeout(this.y); this.y = setTimeout(() => this.yaz(), 5000); this.y.unref?.(); return true; }
  yaz() { clearTimeout(this.y); fs.writeFile(this.f + '.tmp', JSON.stringify([...this.L, ...this.D]), { mode: 0o600 }, e => { if (!e) fs.rename(this.f + '.tmp', this.f, () => {}); }); }
  ozet() { return this.L.slice(-12).reverse(); }
  deneyler() { return this.D.slice(-4).reverse(); }
}
module.exports = { Olcum };

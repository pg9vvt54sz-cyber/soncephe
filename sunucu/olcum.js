// SON CEPHE – telefonlardan gelen akıcılık ölçümleri. Son 120 kayıt tutulur; ad ve kimlik yazılmaz. /saglik yanıtında son 12 kayıt görünür.
'use strict';
const fs = require('fs'), path = require('path');
const SAYI = { fps: 400, dus: 400, p95: 5000, is: 5000, is95: 5000, takilma: 5000, sn: 600, d: 9, oto: 1, cizim: 20000, ucgen: 5e7, olcek: 9, hedef: 400, en: 9000, boy: 9000, dpr: 9, kisi: 400, ms: 60000, hat: 60000, hatO: 60000, ekr: 5000, hiz: 500, mac: 36000 }, YAZI = { gpu: 48, ist: 24, hr: 12, sur: 12, tur: 12 };
class Olcum {
  constructor(veri) { this.f = path.join(veri, 'olcum.json'); this.L = []; this.T = new Map(); try { const j = JSON.parse(fs.readFileSync(this.f, 'utf8')); if (Array.isArray(j)) this.L = j.slice(-120); } catch {} }
  al(gid, m) { const n = Date.now(); if (n - (this.T.get(gid) || 0) < 15000) return false; if (this.T.size > 5000) this.T.clear(); this.T.set(gid, n); const o = { t: new Date(n).toISOString().slice(0, 16) }; for (const k in SAYI) if (Number.isFinite(m[k]) && m[k] >= -1 && m[k] <= SAYI[k]) o[k] = Math.round(m[k] * 100) / 100; for (const k in YAZI) if (typeof m[k] === 'string') o[k] = m[k].replace(/[^\p{L}\p{N} ().,_-]/gu, '').slice(0, YAZI[k]);
    if (o.fps == null) return false; this.L.push(o); if (this.L.length > 120) this.L.shift(); clearTimeout(this.y); this.y = setTimeout(() => this.yaz(), 5000); this.y.unref?.(); return true; }
  yaz() { clearTimeout(this.y); fs.writeFile(this.f + '.tmp', JSON.stringify(this.L), { mode: 0o600 }, e => { if (!e) fs.rename(this.f + '.tmp', this.f, () => {}); }); }
  ozet() { return this.L.slice(-12).reverse(); }
}
module.exports = { Olcum };

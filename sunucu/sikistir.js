// Web dosyalarının .gz kopyalarını önceden üretir: node sikistir.js <web klasörü>. Dosyaları Caddy bu kopyalardan verir, oyun süreci dosya sıkıştırmaz.
// Yalnız değişen dosya yeniden sıkıştırılır (kopyanın tarihi kaynağınkiyle aynıdır); kaynağı kalmayan kopya silinir.
'use strict';
const fs = require('fs'), path = require('path'), zlib = require('zlib'), K = path.resolve(process.argv[2] || '../web'), TUR = /\.(html|m?js|json|css|svg|webmanifest|wasm)$|[\\/]harita[\\/][^\\/]+\.bin$/i; let yeni = 0, eski = 0, sil = 0;
(function gez(d) { for (const e of fs.readdirSync(d, { withFileTypes: true })) { const f = path.join(d, e.name); if (e.isDirectory()) { gez(f); continue; }
  if (f.endsWith('.gz')) { if (TUR.test(f.slice(0, -3)) && !fs.existsSync(f.slice(0, -3))) { fs.unlinkSync(f); sil++; } continue; }
  if (!TUR.test(f)) continue; const s = fs.statSync(f), g = f + '.gz'; let v = null; try { v = fs.statSync(g); } catch {} if (v && Math.abs(v.mtimeMs - s.mtimeMs) < 1500) { eski++; continue; }
  const b = zlib.gzipSync(fs.readFileSync(f), { level: s.size > 2e6 ? 6 : 9 }); if (b.length > s.size * .95) { if (v) fs.unlinkSync(g); continue; } fs.writeFileSync(g + '.tmp', b); fs.utimesSync(g + '.tmp', s.atime, s.mtime); fs.renameSync(g + '.tmp', g); yeni++; } })(K);
console.log(`sıkıştırılmış kopyalar: ${yeni} yeni, ${eski} güncel, ${sil} silinen`);

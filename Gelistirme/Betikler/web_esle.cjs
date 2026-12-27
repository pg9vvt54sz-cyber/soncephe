// (110) Kaynak (Gelistirme/WebOyun) → yayın klasörü (web) ve sunucunun ortak dosyaları. vps_build.sh'nin kod adımlarının bu makinede çalışan hali.
// node web_esle.cjs [--bak]    --bak: hiçbir şey yazmaz, farkları listeler (fark varsa çıkış kodu 1)
// Yalnız kod ve stil eşlenir; modeller, resimler ve index.html elle/derlemeyle yönetilir. Kaynağı olmayan ya da başka araçla üretilen dosyaya dokunmaz.
'use strict';
const fs = require('fs'), path = require('path'), K = path.resolve(__dirname, '../..'), G = K + '/Gelistirme/WebOyun', W = K + '/web', S = K + '/sunucu', bak = process.argv.includes('--bak'), oku = f => fs.readFileSync(f, 'utf8');
const yol = s => s.replace(/((?:from|import)\s*\(?\s*)(['"])three\/addons\//g, (m, a, b) => a + b + './lib/x/').replace(/((?:from|import)\s*\(?\s*)(['"])three\2/g, (m, a, b) => a + b + './lib/three.module.js' + b);
const L = new Map(), ek = (h, i) => { if (!fs.existsSync(h) || oku(h) !== i) L.set(h, i); };
const kod = new Set(fs.readdirSync(W).filter(a => /\.js$/.test(a) && fs.existsSync(G + '/' + a) && !['config.js', 'sw.js'].includes(a)));
for (const a of kod) for (const m of oku(G + '/' + a).matchAll(/(?:from|import)\s*\(?\s*['"]\.\/([\w.-]+\.js)['"]/g)) if (fs.existsSync(G + '/' + m[1])) kod.add(m[1]); // yeni eklenen modüller (küme büyürken gezilir)
for (const a of kod) ek(W + '/' + a, yol(oku(G + '/' + a)));
const stil = new Set(fs.readdirSync(W).filter(a => /\.css$/.test(a))); for (const m of oku(W + '/index.html').matchAll(/href="([\w-]+\.css)"/g)) stil.add(m[1]); for (const a of stil) if (fs.existsSync(G + '/' + a)) ek(W + '/' + a, oku(G + '/' + a)); else if (!fs.existsSync(W + '/' + a) && !fs.existsSync(G + '/vps/' + a)) throw Error('stil dosyası yok: ' + a);
for (const a of ['net-vps.js', 'ws-isci.js', 'kapi.js', 'kapi.css']) if (fs.existsSync(G + '/vps/' + a)) ek(W + '/' + a, a.endsWith('.js') ? yol(oku(G + '/vps/' + a)) : oku(G + '/vps/' + a));
ek(W + '/LISANSLAR.md', oku(G + '/LISANSLAR.md'));
for (const a of ['ganimet', 'kapiveri50', 'kapicek50', 'tirman', 'sema110']) ek(`${S}/${a}.mjs`, oku(`${G}/${a}.js`));
for (const [h, i] of L) { console.log((bak ? 'farklı: ' : 'yazıldı: ') + path.relative(K, h)); if (!bak) fs.writeFileSync(h, i); } console.log(`${kod.size} kod, ${stil.size} stil denetlendi, ${L.size} fark`); process.exit(bak && L.size ? 1 : 0);

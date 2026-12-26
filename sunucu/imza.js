// SON CEPHE – güncelleme listesini imzalar (ECDSA P-256). Özel anahtar YALNIZ sunucudadır: /etc/soncephe/guncelleme/ozel.pem (root okur). Uygulamanın içine açık anahtar konur.
// Böylece alan adı, sertifika ya da aradaki bir sunucu ele geçse bile uygulamalar bizim imzalamadığımız dosyayı kurmaz.
//   node imza.js uret <ozel.pem>    anahtar yoksa üretir (varsa dokunmaz), açık anahtarı yazar
//   node imza.js acik <ozel.pem>    açık anahtarı yazar (gizli değildir)
'use strict';
const fs = require('fs'), path = require('path'), crypto = require('crypto');
const acik = k => crypto.createPublicKey(k).export({ type: 'spki', format: 'der' }).subarray(-65).toString('base64');
// uygulama/ortak/imza.js içindeki imzaYazisi ile harfi harfine aynı olmalı
const yazi = o => { const d = o.dosyalar, i = o.istege || {}; return ['SC-GUNCELLEME-1', String(o.ad || ''), String(o.kabuk), (Array.isArray(o.sunucular) ? o.sunucular : []).join(' '), ...Object.keys(i).sort().map(p => `+${p} ${i[p].join(' ')}`), ...Object.keys(d).sort().map(y => `${y} ${d[y][0]} ${d[y][1]}`)].join('\n') + '\n'; };
function imzala(o, pem) { const k = crypto.createPrivateKey(pem); return { imzaci: acik(k), imza: crypto.sign('sha256', Buffer.from(yazi(o)), { key: k, dsaEncoding: 'ieee-p1363' }).toString('base64') }; }
function uret(f) {
  if (!fs.existsSync(f)) { fs.mkdirSync(path.dirname(f), { recursive: true, mode: 0o700 }); const { privateKey } = crypto.generateKeyPairSync('ec', { namedCurve: 'prime256v1' }), g = f + '.yeni'; fs.writeFileSync(g, privateKey.export({ type: 'pkcs8', format: 'pem' }), { mode: 0o600 }); fs.renameSync(g, f); }
  return acik(fs.readFileSync(f)); }
module.exports = { imzala, uret, yazi, acik };
if (require.main === module) { const [, , ne, f] = process.argv; if (!f || !['uret', 'acik'].includes(ne)) { console.error('Kullanım: node imza.js uret|acik <ozel.pem>'); process.exit(1); } try { console.log(ne === 'uret' ? uret(f) : acik(fs.readFileSync(f))); } catch (e) { console.error('Anahtar okunamadı:', e.message); process.exit(1); } }

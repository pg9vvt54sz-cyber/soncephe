// Arayüz sınaması için geliştirme sunucusu: sunucu/gelistirme.js'i olduğu gibi açar, yanına yalnız bu makineden erişilen bir ayar kapısı koyar (PORT + 70).
// Kapı, sınama hesabının kaydına alan yazar (UC bakiyesi, RP puanı, seviye, rütbe puanı…); oyun kuralları değişmez, istemci yine yalnız sunucu yanıtını görür.
//   PORT=19101 GELISTIRME_VERI=<boş klasör> SUNUCU=<sunucu klasörü> node sinama_sunucusu.cjs     POST /{ "gid": "…", "alan": { "sans.uc": 5000, "rp.p": 1200 } }
'use strict';
const path = require('path'), http = require('http'), S = path.resolve(process.env.SUNUCU || path.join(__dirname, '../../../../sunucu')); process.env.HOST = '127.0.0.1'; let H = null;
const M = require(S + '/hesap.js'), E = M.Hesaplar; M.Hesaplar = class extends E { constructor(...a) { super(...a); H = this; } };
const RK = require(S + '/rank.js'), ER = RK.Rank; let R = null; RK.Rank = class extends ER { constructor(...a) { super(...a); R = this; } };
// Yönetim ekranı sınaması: yöneticiler yalnız sınama verisindeki yetki.json'a yazılır; "ortak" iki hesabı aynı maçta oynamış sayar (bildirme kuralı)
const BL = require(S + '/bildir.js'), EB = BL.Bildir, ortak = new Set(); BL.Bildir = class extends EB { ortak(a, b) { return ortak.has(a + b) || ortak.has(b + a) ? { id: 'sinama', hr: 'canakkale', mod: 'manga' } : super.ortak(a, b); } };
const yetkiYaz = L => require('fs').writeFileSync(path.join(process.env.GELISTIRME_VERI, 'yetki.json'), JSON.stringify({ yonetici: L }));
require(S + '/gelistirme.js');
http.createServer((q, r) => { let g = ''; q.on('data', d => g += d); q.on('end', () => { try { const m = JSON.parse(g); if (m.yonetici) { yetkiYaz(m.yonetici); return r.end('{"ok":1}'); } if (m.ortak) { ortak.add(m.ortak.join('')); return r.end('{"ok":1}'); } const a = H.gid.get(m.gid); if (!a) throw new Error('hesap yok'); for (const [y, v] of Object.entries(m.alan)) { const p = y.split('.'); let o = a; while (p.length > 1) o = o[p[0]] ??= {}, p.shift(); if (v === null) delete o[p[0]]; else o[p[0]] = v; } H.kirli.add(a); if (a.rank && R) { R.yansit(a); R.aday(a); R.tara(true); } r.end('{"ok":1}'); } catch (e) { r.statusCode = 400; r.end(String(e.message)); } }); }).listen(+process.env.PORT + 70, '127.0.0.1');

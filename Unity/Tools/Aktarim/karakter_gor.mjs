// SON CEPHE – karakter görüntüsü, web | aktarılan: node karakter_gor.mjs çıktıKlasörü '{"kar":"Can","eq":{"kostum":"firavun"}}' …   (ayrıntı: sayfa/karakter_gor.js)
import fs from 'node:fs';
import path from 'node:path';
import { oyunAc, UNITY } from './tarayici.mjs';
const [, , D, ...L] = process.argv, A = await oyunAc({ ara: '?isik0' }); fs.mkdirSync(D, { recursive: true });
await A.p.route('**/__sh/*', r => r.fulfill({ contentType: 'text/plain', body: fs.readFileSync(path.join(UNITY, 'Assets/SonCephe/Art/Shaders', path.basename(new URL(r.request().url()).pathname)), 'utf8') }));
await A.p.evaluate(async () => { window.__K = await import('/__aktar/karakter.js'); await __K.yukle(); window.__G = await import('/__aktar/karakter_gor.js'); }); let n = 0;
for (const s of L) { const o = JSON.parse(s), r = await A.p.evaluate(async o => { try { const v = await __G.cek(o); return { v, h: __G.HATA.splice(0) }; } catch (e) { return { h: [e.stack] }; } }, o), ad = o.ad || String(n++); if (r.h.length) console.log(ad, 'HATA', r.h.slice(0, 2).join('\n').slice(0, 1500)); if (r.v) { fs.writeFileSync(path.join(D, ad + '.jpg'), Buffer.from(r.v, 'base64')); console.log(ad, 'yazıldı'); } }
await A.kapat();

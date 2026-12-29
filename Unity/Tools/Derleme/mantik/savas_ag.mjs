// Süren maçın yağma soruları ve yanıtları (SavasAgTesti.cs çağırır): SC_WEB=<…/web> node savas_ag.mjs <harita> <tohum> cikti.json
import fs from 'fs'; import path from 'path'; import { createRequire } from 'module'; import { pathToFileURL } from 'url';
const SUN = path.join(path.resolve(process.env.SC_WEB), '../sunucu'), req = createRequire(path.join(SUN, 'mac.js')), [ad, t, cikti] = process.argv.slice(2), tohum = +t;
const { haritaAl, araziHazir } = req('./harita.js'); await araziHazir; const G = await import(pathToFileURL(path.join(SUN, 'ganimet.mjs')).href), H = haritaAl(ad), og = H.ozelGan || null, S = [];
G.macGanimet(tohum, { nokta: H.ganimet, dolu: (x, z, r, y) => { const c = !!(H.duz || H).engel(x, z, r, y); S.push(c ? 1 : 0); return c; }, X: H.X, Z: H.Z, dis: H.dis, cnk: og });
fs.writeFileSync(cikti, JSON.stringify({ nokta: H.ganimet.map(q => [...q]), X: H.X, Z: H.Z, dis: H.dis ?? null, cnk: !!og, tun: og?.tun ? og.tun.map(t => Array.isArray(t) ? [...t] : t) : null, soru: S })); process.exit(0);

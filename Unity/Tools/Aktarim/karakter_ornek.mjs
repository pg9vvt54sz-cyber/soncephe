// SON CEPHE – karakter sınamasının web'den alınan örnekleri: node karakter_ornek.mjs → ../Derleme/mantik/karakter_ornek.json (sınama: mantik/KarakterTesti.cs)
import fs from 'node:fs';
import { oyunAc } from './tarayici.mjs';
import { bagla } from './yaz.mjs';
const A = await oyunAc({}), J = {}; await bagla(A.p); const c = (f, ...a) => A.p.evaluate(async ([f, a]) => { try { return { v: await __O[f](...a) }; } catch (e) { return { hata: e.stack }; } }, [f, a]).then(r => { if (r.hata) { console.log('HATA', f, a, r.hata.slice(0, 700)); process.exitCode = 1; return []; } return r.v; });
await A.p.evaluate(async () => { window.__K = await import('/__aktar/karakter.js'); await __K.yukle(); window.__O = await import('/__aktar/karakter_ornek.js'); });
// kolçak en başta: web ölçüyü kıyafet değişirken alırsa yanlış saklıyor (firavuncanta.js › OLC)
J.ayi = await c('ayi'); J.giyim = []; for (const k of ['Can', 'Elif', 'Ali', 'Askim', 'Ahu', 'Aysun', 'Kumru']) J.giyim.push(...await c('giyim', k, 60)); J.uniforma = []; for (const k of ['Can', 'Elif', 'Kumru']) J.uniforma.push(...await c('uniforma', k, 30));
J.kumas = await c('kumas'); J.lod = await c('lod'); J.parasut = await c('parasut'); await A.kapat();
fs.writeFileSync(new URL('../Derleme/mantik/karakter_ornek.json', import.meta.url), JSON.stringify(J)); console.log(Object.entries(J).map(([k, v]) => k + ' ' + (v.length ?? v.O?.length)).join(', '));

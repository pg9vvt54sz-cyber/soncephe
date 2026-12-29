// Hareket klipleri → Art/Web/Klip/<aile>.glb (yalnız iskelet + klipler). node is_klip.mjs [aile…] [--hepsi]
import { oyunAc } from './tarayici.mjs';
import { bagla, sayac, kaynakOzet, guncelMi, isBitti } from './yaz.mjs';
const ALI = ['aliSade.js', 'aliAnim.js', 'aliKlip.js', 'aliKatman.js', 'aliIsk.js', 'aliSilah.js', 'aliUst.js', 'aliEl.js', 'ali103.js', 'mj/Ali.glb'], EK = { yat: ['aliYat.js', 'aliYatKlip.js'], zip: ['aliZipKlip.js'], tir: ['aliTir.js', 'aliTirKlip.js', 'merdiven95.js'], dans: ['aliDans.js', 'aliDansKlip.js'], olum: ['aliOlum.js', 'anim51klip.js'], yuz: ['aliYuz.js'], hava: ['aliHava.js'], el: ['aliAl.js'] };
const TUR = ['taarruz', 'keskin', 'smg', 'hafif', 'pompali', 'agir', 'fuze', 'tabanca'], KOD = ['sayfa/klip.js'];
const IS = [...['ali', 'comel', 'yat', 'zip', 'tir', 'dans', 'olum', 'yuz', 'hava', 'el'].map(a => [a, [...ALI, ...(EK[a] || [])], `KL.IS['${a}']()`]), ...TUR.map(t => ['silah_' + t, [...ALI, 'tutus.js', 'kavrama.js', 'aliYat.js', 'aliIncele.js'], `KL.silah('${t}')`]),
  ['eski', ['mj/Erkek.glb', 'mj/AnimEk.glb', 'mj/AnimTabanca.glb', 'anim51klip.js', 'klip62.js', 'anim62.js', 'kosuklip.js', 'savasklip55.js', 'sosyalklip.js', 'mumya87.js', 'tirmanklip.js', 'yumrukklip.js', 'jest.js'], 'KL.eski()']];
const sec = process.argv.slice(2).filter(a => !a.startsWith('--')), yap = IS.filter(([a]) => !sec.length || sec.includes(a)).map(([a, w, k]) => [a, kaynakOzet(w, KOD), k]).filter(([a, o]) => !guncelMi(a, o)); if (!yap.length) { console.log('klip: hepsi güncel'); process.exit(0); }
const { p, kapat } = await oyunAc({}), D = await bagla(p); await p.evaluate(async () => { await __scL.loadSet(['Ali', 'Erkek', 'AnimEk', 'AnimTabanca'], 'x', () => {}); window.KL = await import('/__aktar/klip.js'); });
for (const [ad, oz, k] of yap) { const n0 = D.length; console.log(await p.evaluate(`(async () => { try { return await ${k}; } catch (e) { return 'HATA ${ad}: ' + (e.stack || e).slice(0, 700); } })()`)); if (D.length > n0) isBitti(ad, oz, D.slice(n0)); }
await kapat(); console.log(JSON.stringify({ yeni: sayac.yeni, degisen: sayac.degisen, ayni: sayac.ayni }));

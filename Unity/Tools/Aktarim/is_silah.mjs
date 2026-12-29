// Silah, bıçak, bomba, eklenti, dürbün modelleri ve nişan görüntüleri → Art/Web/Silah
import { oyunAc } from './tarayici.mjs';
import { bagla, sayac, yaz, png, kaynakOzet, guncelMi, isBitti } from './yaz.mjs';
const SIL = ['M416', 'M16', 'AUG', 'M249', 'AKM', 'Groza', 'Kar98', 'M24', 'AWM', 'Uzi', 'UMP', 'R870', 'M1911', 'Fuzeatar'], BIC = ['komando', 'karambit', 'avci', 'kelebek', 'pala'], DUR = ['kirmizi', 'x3', 'x4', 'x6', 'x8', 'yan'], EK = ['susturucu', 'telafi', 'alev', 'dikey', 'acili', 'genis', 'hizli', 'dipcik'];
const ORT = ['kavrama.js', 'tutus.js', 'durbun.js', 'durbunray.js', 'game.js'], KOD = ['sayfa/silah.js'];
const IS = [...SIL.map(a => ['silah/' + a, [`mj/${a}.glb`, ...ORT], `silah('${a}', D)`]), ...DUR.map(a => ['durbun/' + a, ['mj/Durbunler.glb', 'durbun.js', 'durbunray.js'], `durbun('${a}', D)`]), ...BIC.map(a => ['bicak/' + a, ['mj/Bicak.glb', 'bicak.js'], `bicak('${a}', D)`]),
  ...EK.map(a => ['ek/' + a, ['canta.js'], `esya('Silah/Ek_${a}', __scL.ekModel('${a}'), D)`]),
  ['fuze', ['fuzeatar52.js', 'mj/Fuzeatar.glb'], `esya('Silah/Fuze', __scL.lootModel ? __scL.FUZE.fuzeModel() : null, D)`], ['optik', ['optik.js', 'keskin81.js'], null]];
const yap = IS.map(([a, w, k]) => [a, kaynakOzet(w, KOD), k]).filter(([a, o]) => !guncelMi(a, o)); if (!yap.length) { console.log('silah: hepsi güncel'); process.exit(0); }
const { p, kapat } = await oyunAc({}), D = await bagla(p); await p.exposeFunction('scPng', (ad, w, h, d) => { yaz(ad, png(w, h, Buffer.from(d, 'base64'))); D.push(ad); });
await p.evaluate(async L => { await __scL.loadSet([...L, 'Durbunler', 'Bicak', 'ElBombasi'], 'x', () => {}); window.SM = await import('/__aktar/silah.js'); const M = await import('/__aktar/dok.js'); window.DK = new M.Dokucu(); }, SIL);
for (const [ad, oz, k] of yap) { const n0 = D.length; if (ad === 'optik') { const r = await p.evaluate(() => SM.optik()); yaz('Veri/optik.json', JSON.stringify(r.veri, null, 1)); D.push('Veri/optik.json'); console.log(r.S.join(', ')); }
  else { const r = await p.evaluate(`(async () => { const D = DK, k = Object.keys(D.L).length, t = await SM.${k}; return [t, D.kul || []]; })()`); console.log(r[0]); }
  isBitti(ad, oz, D.slice(n0)); }
await kapat(); console.log(JSON.stringify({ yeni: sayac.yeni, degisen: sayac.degisen, ayni: sayac.ayni }));

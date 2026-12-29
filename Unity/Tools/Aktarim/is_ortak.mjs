// SON CEPHE – aktarım: haritaların ortak parçaları. Ortam yansıması (three.js RoomEnvironment, game.js:245), kapı kalıpları ve dokuları (kapi50.js), cam dokusu (cam89.js), ortak malzeme listesi (küçük haritalar).
// node is_ortak.mjs [--hepsi]
import { oyunAc } from './tarayici.mjs'; import { bagla, sayac, kaynakOzet, guncelMi, isBitti } from './yaz.mjs';
const KY = ['kapi50.js', 'cam89.js', 'game.js', 'bolgeciz.js'], KOD = ['is_ortak.mjs', 'sayfa/ag.js', 'sayfa/ortam.js'], O = kaynakOzet(KY, KOD); if (guncelMi('ortak', O)) { console.log('güncel'); process.exit(0); }
const { p, hata, kapat } = await oyunAc({ degistir: { 'kapi50.js': s => s + '\nwindow.__KP={tablaliG,kalasG,metalG,kasaG,uzakG,dokuKur,uzakDoku,fotoAl,foto,FOTO};', 'cam89.js': s => s + '\nwindow.__CM={camDoku};' } }), dosyalar = await bagla(p);
await p.addScriptTag({ type: 'module', content: `import * as D from '/__aktar/dok.js'; import * as O from '/__aktar/ortam.js'; window.__D = D; window.__O = O; window.__dk = new D.Dokucu();` }); await p.waitForFunction(() => window.__O);
console.log(JSON.stringify(await p.evaluate(() => __O.hepsi())));
if (hata.length) console.log(hata.slice(0, 3)); else isBitti('ortak', O, dosyalar); console.log(sayac.yeni, 'yeni', sayac.degisen, 'değişen', sayac.ayni, 'aynı'); await kapat();

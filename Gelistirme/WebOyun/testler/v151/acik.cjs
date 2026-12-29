// açık oturum: node acik.cjs KÖK harita port cdpPort ; bağlanan: calis.cjs
const [, , KOK, harita, port, cdpPort] = process.argv, { kur } = require('./ort.cjs'); const YER = { ada: [420, 300], canakkale: [-26, 289] };
(async () => { await kur({ KOK, port: +port, cdpPort: +cdpPort, harita, yer: process.env.YER ? process.env.YER.split(',').map(Number) : YER[harita], gfx: +process.env.GFX || 3, ciz: !!process.env.CIZ }); console.log('HAZIR'); })().catch(e => { console.log('KALDI', e.stack.slice(0, 600)); process.exit(1); });

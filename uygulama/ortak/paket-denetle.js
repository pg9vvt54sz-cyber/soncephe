// Derlemeden önce: uygulamanın içindeki liste, uygulamanın kendi denetiminden geçiyor mu ve her dosya listedekiyle aynı mı
import path from 'node:path'; import { Guncelleyici } from './guncelle.js'; import { nodeDepo, ozetle } from './node-depo.js';
const D = nodeDepo(path.resolve(process.argv[2], '.yok'), path.resolve(process.argv[2])), g = new Guncelleyici({ D, ozetle }), P = await g.dogrula(await D.paketOku()); let n = 0;
for (const [y, [b, s]] of Object.entries(P.dosyalar)) { if (!await D.paketVar(y, b, s)) { console.error('Dosya listeyle uyuşmuyor:', y); process.exit(1); } n++; } console.log(`Paket denetlendi: ${n} dosya, sürüm ${P.surum}`);

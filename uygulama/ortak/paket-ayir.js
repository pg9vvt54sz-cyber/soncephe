// İsteğe bağlı paketlerin dosyalarını uygulamanın içinden çıkarır ve paket.json'a "dis" olarak yazar (hazirla.sh çağırır).
import fs from 'node:fs'; import path from 'node:path'; import { Guncelleyici } from './guncelle.js'; import { ozetle } from './node-depo.js';
const K = path.resolve(process.argv[2]), f = path.join(K, 'paket.json'), P = JSON.parse(fs.readFileSync(f)), g = new Guncelleyici({ ozetle }), L = [...new Set(Object.values(g.istegeAl(P)).flat())].sort(); let b = 0;
if (L.length) { for (const y of L) { b += P.dosyalar[y][0]; fs.rmSync(path.join(K, ...y.split('/'))); } P.dis = L; fs.writeFileSync(f, JSON.stringify(P)); }
console.log(`Uygulamanın dışında: ${L.length} dosya, ${(b / 1e6).toFixed(1)} MB (oyuncu lobiden indirir)`);

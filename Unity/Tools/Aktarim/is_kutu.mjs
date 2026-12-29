// Ölüm sandıklarının hareket bilgisi: is_desen.mjs'in yazdığı Desen/Kutu_*.glb dosyalarının ek alanından Veri/kutular.json. Kullanım: is_desen.mjs'ten sonra node is_kutu.mjs
import fs from 'node:fs';
import { yaz } from './yaz.mjs';
const K = process.env.SC_HEDEF || new URL('../../Assets/SonCephe/Art/Web', import.meta.url).pathname, R = {};
for (const f of fs.readdirSync(K + '/Desen').filter(a => /^Kutu_.*\.glb$/.test(a)).sort()) { const b = fs.readFileSync(K + '/Desen/' + f), s = JSON.parse(b.subarray(20, 20 + b.readUInt32LE(12))).asset.extras.sc; if (s.hareket) R[s.desen] = { model: 'Desen/' + f.slice(0, -4), hareket: s.hareket, eksen: s.eksen || '', ust: s.ust, bicim: s.bicim }; }
yaz('Veri/kutular.json', JSON.stringify({ aciklama: 'Kaynak: kutu50.js, efekt50veri.js. hareket: KUTU_HAR adı, eksen: kapağın döndüğü eksen, ust: gövdenin üstü (m).', kutular: R }, null, 1) + '\n'); console.log(Object.keys(R).length, 'sandık');

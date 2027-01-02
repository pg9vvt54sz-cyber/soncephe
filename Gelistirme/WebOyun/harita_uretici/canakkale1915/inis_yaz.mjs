// Pişirmeden sonra: canakkale.json'daki doğuş yerlerini web/haritalar.js ve kaynağına yazar (çevrimdışı deneme maçı bu listeyi kullanır)
import fs from 'node:fs'; const K = new URL('../../../../', import.meta.url), J = JSON.parse(fs.readFileSync(new URL('web/harita/canakkale.json', K)));
for (const f of ['web/haritalar.js', 'Gelistirme/WebOyun/haritalar.js']) { const u = new URL(f, K), s = fs.readFileSync(u, 'utf8'), y = s.replace(/B2\.INIS = \[.*?\]\];/, () => 'B2.INIS = ' + JSON.stringify(J.INIS.map(a => a.map(v => +v.toFixed(2)))) + ';'); if (y === s && !s.includes(JSON.stringify(J.INIS[0].map(v => +v.toFixed(2))))) throw Error(f + ': INIS satırı bulunamadı'); fs.writeFileSync(u, y); }
console.log('INIS', J.INIS.length);

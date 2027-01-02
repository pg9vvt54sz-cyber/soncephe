// SON CEPHE – harita kataloğunun büyük harita satırları: boy, iniş yerleri ve kişi sayısı haritanın kendi verisinden (harita/<ad>.json) gelir; yazılar haritalar.js'tendir. Tarayıcı gerekmez.
// Lobi kartı da kopyalanır. node katalog.mjs canakkale   ya da   buyukSatir(KT, 'canakkale') (is_harita.mjs)
import fs from 'node:fs'; import path from 'node:path'; import { pathToFileURL } from 'node:url';
import { WEB } from './tarayici.mjs'; import { yaz, HEDEF } from './yaz.mjs';
export function buyukSatir(KT, ad) {
  const J = JSON.parse(fs.readFileSync(path.join(WEB, `harita/${ad}.json`), 'utf8')), s = fs.readFileSync(path.join(WEB, 'haritalar.js'), 'utf8').match(new RegExp(`^  ${ad}: \\{[\\s\\S]*?^  (?:\\w+: \\{|\\})`, 'm'))?.[0] || '', o = KT[ad], al = a => s.match(new RegExp(`\\b${a}: '([^']*)'`))?.[1], sayi = a => s.match(new RegExp(`\\b${a}: (-?[\\d.]+)`))?.[1];
  for (const a of ['ad', 'boy', 'kisa', 'acik', 'yukle']) if (al(a) !== undefined) o[a] = al(a); for (const a of ['sis', 'dropSon', 'ucak', 'gorus']) if (sayi(a) !== undefined) o[a] = +sayi(a);
  const ek = s.match(/\bek: \[([^\]]*)\]/)?.[1]; if (ek && !ek.includes('...')) o.ek = [...ek.matchAll(/'([^']+)'/g)].map(m => m[1]);
  const km = `${J.W / 1000} × ${J.W / 1000} km`; for (const a of ['boy', 'acik', 'kisa']) o[a] = o[a].replace(/\d+ × \d+ km/, km); o.WORLD = J.W; o.HALFZ = J.W / 2; if (J.INIS?.length) o.INIS = J.INIS; return o;
}
if (import.meta.url === pathToFileURL(process.argv[1]).href) { const f = path.join(HEDEF, 'Veri/harita_katalog.json'), KT = JSON.parse(fs.readFileSync(f)); for (const ad of process.argv.slice(2)) { const o = buyukSatir(KT, ad); console.log('katalog', ad, o.boy, '·', o.kisa, '·', o.INIS.length, 'iniş yeri'); } yaz('Veri/harita_katalog.json', Buffer.from(JSON.stringify(KT))); 
  for (const ad of process.argv.slice(2)) { const al = f => fs.readFileSync(path.join(WEB, 'img', f)); for (const k of ['Harita/kart_' + ad, 'Arayuz/Kart/harita_' + ad]) yaz(k + '.jpg', al(`harita_${ad}.jpg`)); } // lobi kartı
}

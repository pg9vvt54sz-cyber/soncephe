// Yükleme çubuğunun web tarafı: node yukleme_web.mjs çıktı.json. Ardından: mantik_calistir.py YuklemeTesti.cs çıktı.json
// game.js'teki YUK kaynaktan alınır, sahte saat ve sahte sayfayla koşturulur. Tarayıcı gerekmez. SC_WEB: web klasörü (158 ve sonrası).
import fs from 'node:fs'; import path from 'node:path'; import { WEB } from '../../Aktarim/tarayici.mjs';
const src = fs.readFileSync(path.join(WEB, 'game.js'), 'utf8'), i = src.indexOf('const YUK = '), j = src.indexOf('const yukGoster', i); if (i < 0 || j < 0) throw Error('game.js değişmiş: YUK');
let an = 0, kare = null; const dugum = () => ({ style: {}, classList: { contains: () => true }, append() {}, offsetWidth: 0 }); const b = dugum(), u = dugum(), kutu = { ...dugum(), firstChild: b, querySelector: () => u };
const YUK = new Function('$', 'document', 'performance', 'setInterval', 'clearInterval', 'getComputedStyle', src.slice(i, j) + '\nreturn YUK;')(() => dugum(), { createElement: () => kutu }, { now: () => an }, f => { kare = f; return 1; }, () => { kare = null; }, () => ({ transform: '' }));
const rast = t => { let s = t >>> 0; return () => { s = (s + 0x6D2B79F5) >>> 0; let x = Math.imul(s ^ s >>> 15, 1 | s); x = x + Math.imul(x ^ x >>> 7, 61 | x) ^ x; return ((x ^ x >>> 14) >>> 0) / 4294967296; }; };
const S = []; for (let n = 1; n <= 20; n++) { const R = rast(n), K = []; YUK.sifirla(); let x = 0; const P = [0, 4, 10, 60, 66, 76, 82, 88, 92, 95, 99.6];
  for (let a = 0; a + 1 < P.length; a++) { YUK.bas(P[a], P[a + 1]); K.push([0, P[a], P[a + 1]]); const m = 1 + Math.floor(R() * 30); for (let q = 0; q < m; q++) { if (R() < .6) { const k = R() * 1.2 - .1; YUK.oran(k); K.push([1, k]); } const d = R() < .1 ? R() * 3 : .05 + R() * .1; an += d * 1000; kare(); K.push([2, d, YUK.g, parseInt(b.textContent)]); } } YUK.bitti(); K.push([3, YUK.g, parseInt(b.textContent)]); S.push(K); }
fs.writeFileSync(process.argv[2], JSON.stringify(S)); console.log(process.argv[2], S.map(k => k.length).join(' '));

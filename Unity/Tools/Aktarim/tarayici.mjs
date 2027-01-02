// SON CEPHE – aktarım: web oyununu (değiştirmeden) yerel bir sunucudan başsız tarayıcıda açar. Oyunun sınama kancası (__scL) kullanılır.
// SC_WEB: web klasörü (varsayılan: depodaki web/). Canlı sunucuya bağlanılmaz; bütün istekler bu makinede kalır.
import http from 'node:http';
import fs from 'node:fs';
import path from 'node:path';
import { createRequire } from 'node:module';
import { fileURLToPath } from 'node:url';
const { chromium } = createRequire(import.meta.url)('playwright');
export const BU = path.dirname(fileURLToPath(import.meta.url));
export const UNITY = path.resolve(BU, '../..');
export const WEB = path.resolve(process.env.SC_WEB || path.join(UNITY, '../web'));
const CIKTI = path.resolve(process.env.SC_HEDEF || path.join(UNITY, 'Assets/SonCephe/Art/Web'));
const TUR = { '.js': 'text/javascript', '.mjs': 'text/javascript', '.html': 'text/html', '.css': 'text/css', '.json': 'application/json', '.wasm': 'application/wasm', '.webp': 'image/webp', '.jpg': 'image/jpeg', '.png': 'image/png', '.mp3': 'audio/mpeg', '.glb': 'model/gltf-binary' };
export async function sunucuAc() {
  const s = http.createServer((q, r) => {
    let p = decodeURIComponent(new URL(q.url, 'http://x').pathname); if (p === '/') p = '/index.html';
    const kok = p.startsWith('/__aktar/') ? path.join(BU, 'sayfa') : p.startsWith('/__cikti/') ? CIKTI : WEB, f = path.join(kok, p.replace(/^\/__(aktar|cikti)\//, '/'));
    if (!f.startsWith(kok) || !fs.existsSync(f) || !fs.statSync(f).isFile()) { r.writeHead(404); return r.end(); }
    r.writeHead(200, { 'content-type': TUR[path.extname(f)] || 'application/octet-stream', 'cache-control': 'no-store' }); fs.createReadStream(f).pipe(r);
  });
  await new Promise(t => s.listen(0, '127.0.0.1', t)); return s;
}
// oyunu lobiye kadar açar ve { p (sayfa), kapat } döner. ara: sorgu dizgesi; degistir: { 'x.js': kaynak → kaynak }
export async function oyunAc({ ara = '', en = 960, boy = 540, gunluk = false, degistir = {} } = {}) {
  const s = await sunucuAc(), b = await chromium.launch({ args: ['--use-gl=angle', '--use-angle=swiftshader', '--enable-unsafe-swiftshader', '--js-flags=--max-old-space-size=8192', '--autoplay-policy=no-user-gesture-required'] });
  const p = await b.newPage({ viewport: { width: en, height: boy } }), hata = [];
  p.on('pageerror', e => { hata.push(e.message); if (hata.length < 6) console.log('SAYFA HATASI', (e.stack || e.message).slice(0, 500)); });
  if (gunluk) p.on('console', m => console.log('[sayfa]', m.text().slice(0, 300)));
  const kok = `http://127.0.0.1:${s.address().port}`;
  await p.route('**/*', r => r.request().url().startsWith(kok) || /^(blob|data):/.test(r.request().url()) ? r.continue() : r.abort());
  // giriş ekranı (kapi.js) yerine oyun doğrudan açılır: hesap ve sunucu gerekmez, web dosyaları değişmez
  await p.route('**/kapi.js', r => r.fulfill({ contentType: 'text/javascript', body: `import './yatay.js'; document.querySelector('#kapi')?.remove(); document.body.classList.remove('kapida'); import('./game.js');` }));
  for (const [ad, f] of Object.entries(degistir)) await p.route('**/' + ad, r => r.fulfill({ contentType: 'text/javascript', body: f(fs.readFileSync(path.join(WEB, ad), 'utf8')) })); // modülün iç işlevlerini döküme açar; dosya diskte değişmez
  await p.goto(`${kok}/${ara}#test`); await p.waitForFunction(() => window.__scL?.state === 'lobby', null, { timeout: +(process.env.SC_SURE || 100000) });
  return { p, hata, kok, kapat: async () => { await b.close(); s.close(); } };
}

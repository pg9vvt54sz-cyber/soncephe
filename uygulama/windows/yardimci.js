// SON CEPHE Windows – dosya yolu ve tür yardımcıları (Electron'a bağlı değildir, ayrıca denenir)
import path from 'node:path';
export const TUR = { '.html': 'text/html; charset=utf-8', '.js': 'text/javascript; charset=utf-8', '.mjs': 'text/javascript; charset=utf-8', '.json': 'application/json', '.css': 'text/css; charset=utf-8', '.png': 'image/png', '.jpg': 'image/jpeg', '.jpeg': 'image/jpeg', '.svg': 'image/svg+xml', '.webp': 'image/webp', '.mp3': 'audio/mpeg', '.ogg': 'audio/ogg', '.woff2': 'font/woff2', '.wasm': 'application/wasm', '.glb': 'model/gltf-binary', '.ico': 'image/x-icon', '.md': 'text/plain; charset=utf-8' };
const YOL = /^\/(?:[A-Za-z0-9_][A-Za-z0-9_.-]*\/)*(?:[A-Za-z0-9_][A-Za-z0-9_.-]*)?$/;
// İstenen adres → { ana, yol }. ana: 'kabuk' (açılış ekranı), 'paket' (uygulamanın içindeki oyun), 'surum' (etkin sürüm). Uygun değilse null.
export function yolCoz(adres) {
  let u, y; try { u = new URL(adres); y = decodeURIComponent(u.pathname); } catch { return null; } if (u.protocol !== 'soncephe:' || u.hostname !== 'oyun') return null; if (y === '/' || y === '') y = '/index.html'; if (y.endsWith('/')) y += 'index.html'; if (!YOL.test(y)) return null;
  const m = /^\/o\/[0-9a-f]{1,16}\/(.+)$/.exec(y); if (m) return { ana: m[1] === 'config.js' ? 'paket' : 'surum', yol: m[1] };
  if (y.startsWith('/oyun/')) return { ana: 'paket', yol: y.slice(6) }; if (y === '/index.html' || y.startsWith('/acilis/')) return { ana: 'kabuk', yol: y.slice(1) }; return null; }
export function aralik(h, n) { const m = /^bytes=(\d*)-(\d*)$/.exec(h || ''); if (!m || !(m[1] || m[2])) return null; const a = m[1] ? +m[1] : Math.max(0, n - +m[2]), b = m[1] && m[2] ? Math.min(+m[2], n - 1) : n - 1; return a <= b && a < n ? [a, b] : 'yok'; }
export const tur = y => TUR[path.extname(y).toLowerCase()] || 'application/octet-stream';
export const BOYLAR = [[1024, 576], [1280, 720], [1366, 768], [1600, 900], [1920, 1080], [2560, 1440], [3200, 1800]]; // pencere boyu seçenekleri: ekrana sığanlar gösterilir

// Son Cephe: önbellek. Modeller/sesler/görseller önbellekten, sayfa ve kod ağdan (çevrim dışıysa önbellekten).
const CACHE = 'soncephe-v17';
self.addEventListener('install', () => self.skipWaiting());
self.addEventListener('activate', e => e.waitUntil(caches.keys().then(ks => Promise.all(ks.filter(k => k !== CACHE).map(k => caches.delete(k)))).then(() => self.clients.claim())));
self.addEventListener('fetch', e => {
  const r = e.request; if (r.method !== 'GET') return;
  const u = new URL(r.url), same = u.origin === location.origin, heavy = same && /\/(mj|s|img)\//.test(u.pathname);
  if (!same && !u.host.includes('cdn.jsdelivr.net') && !u.host.includes('fonts.g')) return;
  e.respondWith(caches.open(CACHE).then(async c => {
    if (heavy || !same) { const hit = await c.match(r); if (hit) return hit; const res = await fetch(r); if (res.ok) c.put(r, res.clone()); return res; }
    try { const res = await fetch(r); if (res.ok) c.put(r, res.clone()); return res; } catch { const hit = await c.match(r); if (hit) return hit; throw new Error('çevrim dışı'); }
  }));
});

// Son Cephe: önbellek. Modeller/sesler/görseller önbellekten, sayfa ve kod ağdan (çevrim dışıysa önbellekten).
// Ağır dosyalar ayrı ve kalıcı bir önbellektedir: oyun güncellenince yalnız içeriği değişen dosya (agir.json özeti) yeniden iner.
const CACHE = 'soncephe-v29', AGIR = 'soncephe-agir', OZET = new URL('__ozet', self.registration.scope).href; let taze = new Set();
self.addEventListener('install', () => self.skipWaiting());
async function agirDenetle() { try { const yeni = await (await fetch('agir.json', { cache: 'no-store' })).json(), c = await caches.open(AGIR), e = await c.match(OZET), eski = e ? await e.json() : {};
  for (const r of await c.keys()) { const k = r.url.slice(self.registration.scope.length); if (k !== '__ozet' && yeni[k] !== eski[k]) await c.delete(r); }
  taze = new Set(Object.keys(yeni).filter(k => eski[k] !== yeni[k])); await c.put(OZET, new Response(JSON.stringify(yeni))); } catch {} }
self.addEventListener('activate', e => e.waitUntil(agirDenetle().then(() => caches.keys()).then(ks => Promise.all(ks.filter(k => k !== CACHE && k !== AGIR && k.startsWith('soncephe')).map(k => caches.delete(k)))).then(() => self.clients.claim())));
self.addEventListener('fetch', e => {
  const r = e.request; if (r.method !== 'GET') return;
  const u = new URL(r.url), same = u.origin === location.origin, heavy = same && /\/(mj|s|img)\//.test(u.pathname);
  if (!same && !u.host.includes('cdn.jsdelivr.net')) return;
  e.respondWith((async () => { const c = await caches.open(heavy ? AGIR : CACHE);
    if (heavy || !same) { const hit = await c.match(r); if (hit) return hit; const k = r.url.slice(self.registration.scope.length), res = await fetch(r, taze.has(k) ? { cache: 'reload' } : undefined); if (res.status === 200) e.waitUntil(c.put(r, res.clone()).then(() => taze.delete(k)).catch(() => {})); return res; }
    try { const res = await fetch(r); if (res.ok) c.put(r, res.clone()); return res; } catch { const hit = await c.match(r); if (hit) return hit; throw new Error('çevrim dışı'); }
  })());
});

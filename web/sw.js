// Son Cephe: önbellek. Modeller/sesler/görseller önbellekten, sayfa ve kod ağdan (çevrim dışıysa önbellekten).
// Ağır dosyalar ayrı ve kalıcı bir önbellektedir: oyun güncellenince yalnız içeriği değişen dosya (agir.json özeti) yeniden iner.
const CACHE = 'soncephe-v36', AGIR = 'soncephe-agir', OZET = new URL('__ozet', self.registration.scope).href; const SURUM = 'e7aaf6b867787353'; let ozet = null; // SURUM: paket_uret.js yazar; içerik değişince bu dosya da değişir ve yeni servis çalışanı kurulur
self.addEventListener('install', () => self.skipWaiting());
async function agirDenetle() { try { const yeni = await (await fetch('agir.json', { cache: 'no-store' })).json(), c = await caches.open(AGIR), e = await c.match(OZET), eski = e ? await e.json() : {};
  for (const r of await c.keys()) { const k = r.url.slice(self.registration.scope.length); if (k !== '__ozet' && yeni[k] !== eski[k]) await c.delete(r); }
  await c.put(OZET, new Response(JSON.stringify(yeni))); ozet = yeni; } catch {} }
async function ozetAl(c) { try { return ozet ||= await (await c.match(OZET)).json(); } catch { return {}; } }
self.addEventListener('activate', e => e.waitUntil(agirDenetle().then(() => caches.keys()).then(ks => Promise.all(ks.filter(k => k !== CACHE && k !== AGIR && k.startsWith('soncephe')).map(k => caches.delete(k)))).then(() => self.clients.claim())));
self.addEventListener('fetch', e => {
  const r = e.request; if (r.method !== 'GET') return;
  const u = new URL(r.url), same = u.origin === location.origin; if (same && /^\/(indir|api)\//.test(u.pathname)) return; // APK ve hesap yanıtları önbelleğe girmez
  const heavy = same && /\/(mj|s|img|harita)\//.test(u.pathname);
  if (!same && !u.host.includes('cdn.jsdelivr.net')) return;
  e.respondWith((async () => { const c = await caches.open(heavy ? AGIR : CACHE);
    if (heavy || !same) { const hit = await c.match(r); if (hit) return hit; const h = same && r.mode !== 'navigate' && (await ozetAl(c))[u.pathname.slice(new URL(self.registration.scope).pathname.length)];
      const res = await (h ? fetch(new Request(u.origin + u.pathname + '?v=' + h, r)) : fetch(r)); if (res.status === 200) e.waitUntil(c.put(r, res.clone()).catch(() => {})); return res; } // ?v=özet: tarayıcıda ya da aradaki vekilde (CDN) kalan eski kopya kullanılmaz
    try { const res = await (r.mode === 'navigate' || r.cache !== 'default' ? fetch(r) : fetch(r, { cache: 'no-cache' })); if (res.ok) /* kod her zaman sunucuya sorulur */ c.put(r, res.clone()); return res; } catch { const hit = await c.match(r); if (hit) return hit; throw new Error('çevrim dışı'); }
  })());
});

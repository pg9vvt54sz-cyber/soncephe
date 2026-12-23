// SON CEPHE – aynı silahtan iki tane taşıma. Şarjör, eklenti ve dürbün kayıtları silah adıyla tutulur; iki yuvada aynı silah varsa elde olmayanın durumu burada bekler:
// p.ikz = { i: bekleyenin yuvası, mag: şarjöründeki mermi, ek: eklentileri, tk: dürbünleri }. Yuva değişince ikisi yer değiştirir. Yedek mermi zaten ortaktır.
export const ikizMi = p => !!p?.slots[0] && p.slots[0] === p.slots[1];
export const bekleyen = (p, i) => ikizMi(p) && p.ikz?.i === i ? p.ikz : null;
// eldeki silahın yuvası
export const elYuva = p => ikizMi(p) && p.gun === p.slots[0] && p.ikz ? 1 - p.ikz.i : p.slots.indexOf(p.gun);
// kayıt tutarlı mı: ikiz varsa bekleyen durum vardır, yoksa yoktur
export function duzelt(p, dolu = 0) { if (!ikizMi(p)) p.ikz = null; else if (!p.ikz) p.ikz = { i: 1, mag: dolu, ek: {}, tk: {} }; return p.ikz; }
export function degis(p) { const z = p.ikz, g = p.slots[0]; if (!z || !ikizMi(p)) return false; const a = p.ammo[g], m = a[0]; a[0] = z.mag; z.mag = m; const e = p.ekler[g] || {}; p.ekler[g] = z.ek || {}; z.ek = e; const t = (p.tk ||= {})[g] || {}; p.tk[g] = z.tk || {}; z.tk = t; if (p.gst) delete p.gst[g]; z.i = 1 - z.i; return true; }
// bekleyen silah üzerinde iş yap: geçici olarak öne alınır
export function ile(p, f) { if (!degis(p)) return; try { return f(p.slots[0]); } finally { degis(p); } }
// çantadaki arayüzde bekleyen silahın adı "M416~" diye yazılır
export const taban = g => g && g.endsWith('~') ? g.slice(0, -1) : g;
export const isaret = (p, i) => bekleyen(p, i) ? p.slots[i] + '~' : p.slots[i];
export const uygula = (p, g, f) => g?.endsWith('~') ? ile(p, f) : f(g);
export const kaydet = p => ikizMi(p) && p.ikz ? { i: p.ikz.i, mag: p.ikz.mag, ek: p.ikz.ek, tk: p.ikz.tk } : undefined;
export function yukle(p, z) { p.ikz = ikizMi(p) && z && typeof z === 'object' ? { i: z.i === 0 ? 0 : 1, mag: Math.max(0, Math.min(200, z.mag | 0)), ek: { ...z.ek }, tk: { ...z.tk } } : null; duzelt(p); }

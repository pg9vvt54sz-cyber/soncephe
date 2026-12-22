// SON CEPHE – dosya indirme: takılan bağlantıyı fark eder, yeniden dener, gerçek ilerlemeyi bildirir.
import { BOYUT } from './boyut.js';
import { modelYol } from './ikili.js';
export const INEN = {}; // ad -> inen bayt
const TAKILMA = 15000, DENEME = 3, bekle = ms => new Promise(r => setTimeout(r, ms));
export class AgHatasi extends Error { constructor(m) { super(m); this.ag = true; } }
export class DosyaHatasi extends Error { constructor(m) { super(m); this.dosya = true; } }
// 15 sn hiç bayt gelmezse bağlantı kesilmiş sayılır ("Modeller yükleniyor…" sonsuza kadar kalmaz)
export async function indir(url, onBytes = () => {}, takilma = TAKILMA) {
  const ac = new AbortController(); let z = 0; const kur = () => { clearTimeout(z); z = setTimeout(() => ac.abort(), takilma); }; kur();
  try {
    let r; try { r = await fetch(url, { signal: ac.signal }); } catch { throw new AgHatasi('bağlantı kurulamadı'); }
    if (!r.ok) throw r.status >= 500 || r.status === 429 ? new AgHatasi('sunucu yanıt vermedi') : new DosyaHatasi('dosya bulunamadı');
    const rd = r.body?.getReader?.(); if (!rd) { try { const b = await r.arrayBuffer(); onBytes(b.byteLength); return b; } catch { throw new AgHatasi('indirme kesildi'); } }
    const L = []; let n = 0; for (;;) { let q; try { q = await rd.read(); } catch { throw new AgHatasi('indirme kesildi'); } if (q.done) break; kur(); L.push(q.value); n += q.value.length; onBytes(q.value.length); }
    const out = new Uint8Array(n); let o = 0; for (const p of L) { out.set(p, o); o += p.length; } return out.buffer;
  } finally { clearTimeout(z); } }
// is(buf) -> model. Ağ hatasında artan aralıkla, dosya hatasında bir kez daha dener.
export async function modelIndir(ad, is) { let e;
  for (let i = 0; i < DENEME; i++) { INEN[ad] = 0; try { return await is(await indir(modelYol(ad), b => INEN[ad] += b)); } catch (x) { e = x; if (!x.ag && i) break; if (i < DENEME - 1) await bekle(700 * 2 ** i); } }
  INEN[ad] = 0; throw e.ag ? e : new DosyaHatasi(ad + ': ' + e.message); }
export const toplam = l => l.reduce((a, n) => a + (BOYUT[n] || 1e6), 0);
export const inen = (l, bitti) => l.reduce((a, n) => a + (bitti(n) ? BOYUT[n] || 1e6 : Math.min(INEN[n] || 0, BOYUT[n] || 1e6) * 0.95), 0);

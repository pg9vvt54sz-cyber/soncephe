// SON CEPHE – aktarım: sürüşün modelden ölçülen sayıları (gövde altı, tekerler, kule ve namlu yerleri, göz noktaları) → Veri/surus.json.
// Oyunun kendi Vehicle sınıfı kurulur; uzay web'in uzayıdır (+Z ileri, +X sol, metre). Ölçek (ARAC_BOY) uygulanmış kök uzayı: len/wid/hgt/hx/hz/taban/alt/tek.r; tek.x/y/z ve koltuklar ölçeksiz model uzayı.
import { oyunAc } from './tarayici.mjs'; import { yaz } from './yaz.mjs';
const { p, kapat } = await oyunAc({});
const R = await p.evaluate(async () => { const A = __scL.ARAC, T = await import('/arac.js'), K = (await import('/kokpit.js')).KOK, D = {}; const ad = Object.keys(T.ARACLAR).filter(a => !/Hiper|TankKutup|TankKizil|TaksiSpor/.test(a));
  for (const a of ad) { try { await __scL.loadSet(T.ARAC_YUK(a), 'x', () => {}); } catch { continue; } if (!T.ARAC_YUK(a).every(k => __scL.ASSETS[k])) continue;
    const v = A.model(a), t = v.T, u = v.tu; if (v.gor !== a) continue; v.root.updateMatrixWorld(true);
    D[a] = { len: v.len, wid: v.wid, hgt: v.hgt, hx: v.hx, hz: v.hz, taban: v.taban, alt: t.hava || t.siper || t.tip === 'motor' ? 0 : A.tk.alt(v), tek: (v.tek || []).map(w => [w.x, w.y, w.z, w.r]), isinY: t.isinY || 0, yb: t.ic?.yb || 0, yt: t.ic?.yt || 0, yuk: t.yuk || 0, yon: t.k.map(k => k[5] || 0), gizli: t.k.map(k => k[4] ? 1 : 0), goz: t.goz || null, gozA: t.gozA || { Uaz: [1.68, -.06], AskeriKamyon: [2.34, .93], ZirhliArac: [2.18, .86] }[a] || null /* web'de göz direksiyona değiyordu */, kok: v.kok || K[a] || K[t.kopya] || /^Toros/.test(a) ? 1 : 0, el: t.el || null, one: t.one || 0, onF: t.onF ?? null, yat: t.yat || 0, tavan: t.tavan ? 1 : 0, dR: t.dj?.R || 0,
      kule: u ? { top: u.top ? 1 : 0, din: u.din || 0, G: u.G ? u.G.position.toArray() : null, P: u.P ? u.P.position.toArray() : null, uc: Array.isArray(u.uc) ? u.uc : u.uc?.toArray?.() || null, ucu: u.ucu || null } : null }; }
  return D; });
await kapat(); const yv = o => Array.isArray(o) ? o.map(yv) : typeof o === 'number' ? Math.round(o * 1e9) / 1e9 : o && typeof o === 'object' ? Object.fromEntries(Object.entries(o).map(([k, v]) => [k, yv(v)])) : o;
yaz('Veri/surus.json', JSON.stringify({ aciklama: 'Kaynak: arac.js Vehicle.kur, takla145.js alt, top51.js/tank52.js/tarama83.js kule. Üretici: Tools/Aktarim/is_surus.mjs', araclar: yv(R) }, null, 0).replace(/("[A-Za-z]+":\{"len")/g, '\n$1') + '\n'); console.log(Object.keys(R).length, 'araç');

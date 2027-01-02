// SON CEPHE – araçta ve gemide düğmelerin yeri. Oyuncu ateş, nişan ve küçük düğmeleri istediği yere koyabilir; araç ve gemi düğmeleri onların üstüne gelmesin diye burada boş yer bulunur.
// Düğmenin kendi yeri (düzenleyici, CSS) değişmez; yalnız bu sürüşte "translate" ve "scale" ile kaydırılır. Unity karşılığı: MacHudYer.cs.
import { EK, kutu } from './yatay.js';
const ENGEL = ['pauseBtn', 'bBil', 'bSpk', 'bMic', 'yazB', 'aGor', 'mm', 'sMed', 'sayac', 'teamBox', 'joy'], ARACTA = ['aIn', 'aKam', 'aKoltuk', 'aIleri', 'aGeri', 'aFren', 'aTurbo', 'aKorna', 'aSol', 'aSag', 'aOto', 'aGos'], YUVARLAK = new Set(['bFire', 'bAim', 'bAct', 'mm', 'joy', ...ARACTA.slice(0, -1), 'pauseBtn', 'bBil', 'bSpk', 'bMic', 'yazB', 'aGor']);
const css = `body.yer60.gemide:not(.editing) #hud #joy#joy{display:block!important}body.yer60.gemide:not(.editing) #hud #bFire#bFire{display:grid!important}`;
export function yerKur({ $, duzen }) {
  const B = document.body, hud = $('hud'), s = document.createElement('style'); s.textContent = css; document.head.append(s);
  let D = [], son = '', oynak = new Set(), sira = 0, olcum = false, ic = null;
  const sil = () => { for (const e of oynak) { e.style.translate = ''; e.style.scale = ''; } oynak.clear(); };
  const ol = e => { if (!e) return null; const r = kutu(e); return r.width > 1 && r.height > 1 ? { x: r.left + r.width / 2, y: r.top + r.height / 2, a: r.width / 2, b: r.height / 2, yu: YUVARLAK.has(e.id) } : null; };
  const ekle = (x, y, a, b, yu = false) => D.push({ x, y, a, b, yu });
  function bos(x, y, a, b, yu, pay) { if (x - a < ic.l + 2 || y - b < ic.t + 2 || x + a > ic.r - 2 || y + b > ic.b - 2) return false;
    for (const d of D) { const ax = Math.abs(x - d.x), ay = Math.abs(y - d.y); if (ax >= a + d.a + pay || ay >= b + d.b + pay) continue; if (!yu && !d.yu) return false; if (yu && d.yu) { if (Math.hypot(ax, ay) < a + d.a + pay) return false; continue; } const r = (yu ? a : d.a) + pay, kx = Math.max(0, ax - (yu ? d.a : a)), ky = Math.max(0, ay - (yu ? d.b : b)); if (Math.hypot(kx, ky) < r) return false; } return true; }
  // istenen yere en yakın boş yer: [x, y, uzaklık] ya da null
  function ara(x, y, a, b, yu, pay = 4) { x = Math.max(ic.l + a + 2, Math.min(ic.r - a - 2, x)); y = Math.max(ic.t + b + 2, Math.min(ic.b - b - 2, y)); for (let r = 0; r <= 520; r += 8) { const n = r ? (r * .7 | 0) + 6 : 1; for (let i = 0; i < n; i++) { const q = Math.PI * 2 * i / n, u = x + Math.cos(q) * r, v = y + Math.sin(q) * r; if (bos(u, v, a, b, yu, pay)) return [u, v, r]; } } return null; }
  function koy(L, m, x, y) { const dx = x - m.x, dy = y - m.y; if (Math.abs(dx) < .5 && Math.abs(dy) < .5) return; for (const e of L) { oynak.add(e); e.style.translate = `${dx.toFixed(1)}px ${dy.toFixed(1)}px`; } }
  // yuvarlak düğme: sığmazsa küçülür
  function dugme(e, enUzak) { const m = ol(e); if (!m) return; let y = null, k = 1; for (const q of [1, .85, .7, .58, .48]) { const a = m.a * q; if (q < 1 && a < 23) break; const w = ara(m.x, m.y, a, a, true); if (w && (!y || w[2] + 40 < y[2])) { y = w; k = q; } if (y && y[2] < enUzak) break; } if (!y) return; if (k < 1) { oynak.add(e); e.style.scale = k; const n = ol(e); koy([e], n, y[0], y[1]); } else koy([e], m, y[0], y[1]); ekle(y[0], y[1], m.a * k, m.a * k, true); }

  function yap() {
    const c = B.classList, tank = c.contains('a-top') && c.contains('touch'), gemi = c.contains('gemide'); sil(); if (!tank && !gemi || duzen() || c.contains('editing') || !hud.offsetWidth) return; olcum = true;
    try {
      D = []; if (gemi) c.add('yer60'); const k = getComputedStyle(document.documentElement), p = n => parseFloat(k.getPropertyValue(n)) || 0; ic = { l: p('--sal'), t: p('--sat'), r: EK.W - p('--sar'), b: EK.H - p('--sab') };
      for (const id of gemi ? ENGEL : [...ENGEL.filter(q => q !== 'sayac' && q !== 'teamBox' /* ateşi takım listesinin üstüne koyan oyuncu orada görür */), ...ARACTA]) { const e = $(id), m = ol(e); if (!m || e.classList.contains('gizli')) continue; D.push(m); if (!gemi && ARACTA.includes(id) && e.querySelector('.tl')) { const t = ol(e.querySelector('.tl')); if (t) D.push(t); } }
      const X = EK.W / 2, Y = EK.H / 2; if (tank && !gemi) { ekle(X, Y, 62, 46); dugme($('bFire'), 150); dugme($('bAim'), 150); return; }
      { const m = ol($('bFire')); if (m) { const a = Math.max(m.a, 1); D.push({ ...m, a, b: a }); } } ekle(X, Y, 74, 74); const gmB = ol($('gmB')); if (gmB) { ekle(X, gmB.y - 5, Math.max(157, gmB.a), gmB.b + 5); } const buy = [ic.r - 158, ic.b - 156, 32, 40];
      const T = $('gmT'), G = $('gmG'), t = ol(T), g = ol(G); if (t && g) { const ust = t.y - t.b, alt = g.y + g.b, m = { x: t.x, y: (ust + alt) / 2 }, yr = (alt - ust) / 2; let y = ara(m.x, m.y, t.a, yr, false); if (y) koy([T, G], m, y[0], y[1]); else if ((y = ara(m.x, m.y, t.a * .8, yr * .8, false))) for (const [e, q] of [[T, t], [G, g]]) { oynak.add(e); e.style.scale = .8; koy([e], ol(e), y[0], y[1] + (q.y - m.y) * .8); } ekle(y ? y[0] : m.x, y ? y[1] : m.y, t.a, (alt - ust) / 2); } else ekle(ic.r - 76, ic.t + 242, 56, 98);
      ekle(...buy); dugme($('bAct'), 190);
      const Kk = $('gmK'), h = Kk?.querySelector('.hdf'); if (Kk) { Kk.style.gridTemplateColumns = ''; const hv = h?.style.display; if (h) h.style.display = 'none'; let en = null; const S = EK.H <= 450 ? [2, 1, 4] : [1, 2, 4]; S.forEach((n, i) => { Kk.style.gridTemplateColumns = `repeat(${n},max-content)`; const m = ol(Kk); if (!m) return; const y = ara(m.x, m.y, m.a, m.b, false); if (y && (!en || y[2] + i * 24 < en.u)) en = { n, y, m, u: y[2] + i * 24 }; }); if (en) { Kk.style.gridTemplateColumns = `repeat(${en.n},max-content)`; koy([Kk], en.m, en.y[0], en.y[1]); ekle(en.y[0], en.y[1], en.m.a, en.m.b); } else Kk.style.gridTemplateColumns = ''; if (h && en) { h.style.display = 'block'; h.style.left = h.style.top = ''; const m = ol(h), y = m && ara(m.x, m.y, 61, m.b, false, 2); if (y) { h.style.left = (y[0] - 61 - (en.y[0] - en.m.a)).toFixed(1) + 'px'; h.style.top = (y[1] - m.b - (en.y[1] - en.m.b)).toFixed(1) + 'px'; } } if (h) h.style.display = hv; }
    } finally { c.remove('yer60'); olcum = false; son = B.className; }
  }
  const iste = () => { if (!sira) sira = requestAnimationFrame(() => { sira = 0; yap(); }); };
  new MutationObserver(() => { if (olcum || B.className === son) return; const tk = /\b(a-top|gemide)\b/; if (tk.test(B.className) || tk.test(son) || oynak.size) { son = B.className; sira && cancelAnimationFrame(sira); sira = 0; yap(); } else son = B.className; }).observe(B, { attributes: true, attributeFilter: ['class'] });
  addEventListener('resize', iste); addEventListener('sc-hud', iste); setInterval(() => { if (B.classList.contains('a-top') || B.classList.contains('gemide')) { const im = [...document.querySelectorAll('#hud .tb,#hud .ib,#mates>*')].reduce((a, e) => a + (e.offsetWidth ? 1 : 0), 0); if (im !== yerKur.im) { yerKur.im = im; iste(); } } }, 900);
  return { yap };
}

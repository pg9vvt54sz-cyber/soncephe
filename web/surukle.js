// SON CEPHE – parmakla gezdirilen lobi butonu: kısa dokunuş butonun kendi işini yapar, sürükleyince yer değiştirir. Yer, ekranın oranı olarak saklanır; ekran değişse de içeride kalır.
export function surukle(el, { kap, oku, yaz, pay = 4 }) {
  let q = null, kaydi = 0;
  const kis = (v, a, b) => Math.max(a, Math.min(Math.max(a, b), v));
  function koy(yer) { if (!yer || !Number.isFinite(yer.x) || !Number.isFinite(yer.y)) return false; const W = kap.clientWidth - el.offsetWidth, H = kap.clientHeight - el.offsetHeight; if (W <= 0 || !el.offsetWidth) return false; el.style.left = kis(yer.x * W, pay, W - pay).toFixed(1) + 'px'; el.style.top = kis(yer.y * H, pay, H - pay).toFixed(1) + 'px'; el.style.right = el.style.bottom = 'auto'; return true; }
  const yerlesir = () => koy(oku());
  el.style.touchAction = 'none';
  el.addEventListener('pointerdown', e => { if (e.button > 0 || q) return; q = { id: e.pointerId, x: e.clientX, y: e.clientY, l: el.offsetLeft, t: el.offsetTop, o: el.offsetWidth / (el.getBoundingClientRect().width || 1), git: false }; try { el.setPointerCapture(e.pointerId); } catch { /* */ } });
  el.addEventListener('pointermove', e => { if (!q || e.pointerId !== q.id) return; const dx = (e.clientX - q.x) * q.o, dy = (e.clientY - q.y) * q.o; if (!q.git && Math.hypot(dx, dy) < 8) return; q.git = true; el.classList.add('surer'); const W = kap.clientWidth - el.offsetWidth, H = kap.clientHeight - el.offsetHeight; q.yer = { x: kis(q.l + dx, pay, W - pay) / W, y: kis(q.t + dy, pay, H - pay) / H }; koy(q.yer); });
  const bit = e => { if (!q || e.pointerId !== q.id) return; if (q.git) { kaydi = performance.now(); if (q.yer) yaz(q.yer); } el.classList.remove('surer'); q = null; };
  el.addEventListener('pointerup', bit); el.addEventListener('pointercancel', bit);
  el.addEventListener('click', e => { if (performance.now() - kaydi < 350) { e.stopImmediatePropagation(); e.preventDefault(); } }, true); // sürükleme bitince sayfa açılmaz
  new ResizeObserver(yerlesir).observe(kap); new ResizeObserver(yerlesir).observe(el); yerlesir();
  return { yerlesir };
}

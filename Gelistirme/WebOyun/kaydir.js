// SON CEPHE – telefon dik tutulurken (arayüz 90° döndürülmüşken) listeleri parmakla kaydırma.
// Tarayıcı döndürülmüş kutuda hareketi sahiplenip kaydırmıyor; burada parmağın yolu oyun eksenine çevrilip kutu elle kaydırılır, bırakınca süzülerek durur.
import { EK, nok } from './yatay.js';
let T = null, sur = 0;
export const kaydirilan = e => { for (; e && e.nodeType === 1 && e !== document.body; e = e.parentElement) { if (e.matches('input,textarea,select,canvas')) return null; const s = getComputedStyle(e), y = /auto|scroll/.test(s.overflowY) && e.scrollHeight > e.clientHeight + 1, x = /auto|scroll/.test(s.overflowX) && e.scrollWidth > e.clientWidth + 1; if (x || y) return { e, x, y }; } return null; };
addEventListener('touchstart', ev => { cancelAnimationFrame(sur); T = null; if (!EK.don || ev.touches.length !== 1) return; const k = kaydirilan(ev.target); if (!k) return; const t = ev.changedTouches[0], N = nok(t); T = { ...k, id: t.identifier, X: N.x, Y: N.y, sx: k.e.scrollLeft, sy: k.e.scrollTop, on: false, vx: 0, vy: 0, lx: N.x, ly: N.y, z: performance.now() }; }, { passive: true, capture: true });
addEventListener('touchmove', ev => { if (!T) return; const t = [...ev.changedTouches].find(t => t.identifier === T.id); if (!t) return; const N = nok(t), dx = N.x - T.X, dy = N.y - T.Y;
  if (!T.on) { if (Math.hypot(dx, dy) < 7) return; const yan = Math.abs(dx) > Math.abs(dy); if (yan ? !T.x : !T.y) { T = null; return; } T.on = true; T.yan = yan; T.X = N.x; T.Y = N.y; }
  if (ev.cancelable) ev.preventDefault(); if (T.yan) T.e.scrollLeft = T.sx - (N.x - T.X); else T.e.scrollTop = T.sy - (N.y - T.Y);
  const z = performance.now(), d = Math.max(4, z - T.z); T.vx += ((N.x - T.lx) / d - T.vx) * .5; T.vy += ((N.y - T.ly) / d - T.vy) * .5; T.lx = N.x; T.ly = N.y; T.z = z; }, { passive: false, capture: true });
const birak = ev => { if (!T || ![...ev.changedTouches].some(t => t.identifier === T.id)) return; const k = T; T = null; if (!k.on) return; if (ev.cancelable) ev.preventDefault(); /* kaydırma dokunuş sayılmaz */
  let v = performance.now() - k.z > 70 ? 0 : k.yan ? k.vx : k.vy, o = performance.now(), p = k.yan ? k.e.scrollLeft : k.e.scrollTop; const adim = () => { const z = performance.now(), d = Math.min(40, z - o); o = z; p -= v * d; v *= Math.exp(-d / 320); if (k.yan) k.e.scrollLeft = p; else k.e.scrollTop = p; if (Math.abs(v) > .03) sur = requestAnimationFrame(adim); }; adim(); };
addEventListener('touchend', birak, { passive: false, capture: true }); addEventListener('touchcancel', birak, { passive: false, capture: true });

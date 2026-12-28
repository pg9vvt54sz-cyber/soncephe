// SON CEPHE – dokunuşlar birbirinden bağımsız (lobi ve maç). Tarayıcı, ekranda başka parmak ya da avuç dururken 'click' üretmez;
// kısa ve kaymayan her dokunuşun tıklaması burada üretilir. Tek parmakta tarayıcının kendi tıklaması kullanılır, ikisi birden çalışmaz.
import { kaydirilan } from './kaydir.js';
const KISA = 700, KAY = 14, KENAR = 12; // ms, px, px
export const cap = t => Math.max(t.radiusX || 0, t.radiusY || 0); // temasın yarıçapı (px): parmak ucu 10-30, yassı başparmak 40-55, avuç 62+
export const GENIS = 40, AVUC = 62;
const ATLA = '#look,#joy,input[type=range]', YAZI = 'input:not([type=checkbox],[type=radio],[type=button],[type=submit],[type=file],[type=color]),textarea,select,[contenteditable]';
const basilir = h => !!h.closest('button,a,label,input,select,[role=button]') || getComputedStyle(h).cursor === 'pointer';
export function tikKur({ oyunda }) { // (115) maçta düğmelere değen parmağı telefon hiç kendine almaz: iPhone ve Android bunu kaydırma ya da yakınlaştırma sayıp joystickteki parmağı da iptal edebiliyordu. Tıklama aşağıda üretilir
  const K = new Map(); let bek = [], son = null, yerli = null; // K: parmak → kayıt · son: burada üretilen · yerli: tarayıcının ürettiği son tıklama
  const T = { sil() { K.clear(); bek = []; } }, dis = { capture: true, passive: true };
  addEventListener('touchstart', e => { son = yerli = null; const cok = e.touches.length > 1; if (cok) for (const q of K.values()) q.cok = 1;
    for (const t of e.changedTouches) { const h = t.target; if (h.nodeType !== 1 || h.closest(ATLA)) continue; K.set(t.identifier, { h, x: t.clientX, y: t.clientY, z: e.timeStamp, e, cok, genis: cap(t) >= AVUC, kenar: false }); } }, dis);
  // ekranın kenarından başlayan parmak: tarayıcının kenar hareketi (geri gitme, yenileme) başlamasın; tıklaması aşağıda üretilir
  addEventListener('touchstart', e => { if (e.defaultPrevented || !e.cancelable) return; for (const t of e.changedTouches) { const q = K.get(t.identifier); if (!q || !(oyunda() && q.h.closest('#hud')) && !(q.x < KENAR || q.y < KENAR || q.x > innerWidth - KENAR || q.y > innerHeight - KENAR) || q.h.closest(YAZI) || kaydirilan(q.h)) continue; q.kenar = true; e.preventDefault(); } }, { passive: false });
  addEventListener('touchmove', e => { for (const t of e.changedTouches) { const q = K.get(t.identifier); if (q && Math.hypot(t.clientX - q.x, t.clientY - q.y) > KAY) K.delete(t.identifier); } }, dis);
  addEventListener('touchcancel', e => { for (const t of e.changedTouches) K.delete(t.identifier); }, dis);
  function uret(e) { const L = bek; bek = []; for (const q of L) {
    if (!(q.kenar || q.cok) || (q.e.defaultPrevented && !q.kenar) || e.defaultPrevented && !q.yut || e.timeStamp - q.z > KISA) continue; // butonun kendi dokunma kodu çalıştıysa ya da uzun basışsa tıklama yok
    if (yerli && performance.now() - yerli.z < 400 && Math.hypot(yerli.x - q.x, yerli.y - q.y) < 24) continue;
    let h = q.h; if (!h.isConnected) h = document.elementFromPoint(q.x, q.y); if (!h || h.closest(':disabled,[disabled],[inert]')) continue; if (q.genis && !basilir(h)) continue; // boşluğa değen avuç
    const y = h.closest(YAZI); if (y) { y.focus?.(); if (y.tagName === 'SELECT') try { y.showPicker?.(); } catch { /* */ } continue; }
    if (e.cancelable && !e.defaultPrevented) { e.preventDefault(); for (const o of L) o.yut = 1; }
    h.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, composed: true, view: window, detail: 1, clientX: q.x, clientY: q.y })); son = { x: q.x, y: q.y, z: performance.now() }; } } // svg simgelerde click() yok: olay elle yollanır
  addEventListener('touchend', e => { for (const t of e.changedTouches) { const q = K.get(t.identifier); if (!q) continue; K.delete(t.identifier); if (e.touches.length) q.cok = 1; bek.push(q); } if (bek.length) setTimeout(() => bek.length && uret(e)); }, dis); // olayı yukarı geçirmeyen pencerelerde (izin sorusu gibi) sırası gelince
  addEventListener('touchend', e => { if (bek.length) uret(e); }, { passive: false });
  addEventListener('click', e => { if (!e.isTrusted || (!e.clientX && !e.clientY)) return; if (son && performance.now() - son.z < 450 && Math.hypot(e.clientX - son.x, e.clientY - son.y) < 24) { e.stopImmediatePropagation(); e.preventDefault(); son = null; return; } yerli = { x: e.clientX, y: e.clientY, z: performance.now() }; }, true);
  return T; }
// Bakış alanına değen geniş temas kamerayı oynatmasın: yassı başparmak 8 px, avuç 30 px (başka bakış parmağı varken 56 px) kayana kadar beklenir (hiçbir parmak bütünüyle kilitlenmez)
export function avucKur() { const M = new Map(); return { M, yeni(t) { M.delete(t.identifier); const c = cap(t); if (c < GENIS) return false; M.set(t.identifier, { x: t.clientX, y: t.clientY, e: c >= AVUC ? 30 : 8, c }); return true; },
  bekler(t, mesgul) { const q = M.get(t.identifier); if (!q) return false; if (cap(t) >= AVUC) q.e = 30; if (Math.hypot(t.clientX - q.x, t.clientY - q.y) < (q.e === 30 && mesgul ? 56 : q.e)) return true; M.delete(t.identifier); return false; },
  mi: t => cap(t) >= AVUC, sil(c) { for (const i of M.keys()) if (!c.has(i)) M.delete(i); } }; }

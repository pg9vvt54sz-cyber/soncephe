// SON CEPHE – çoklu dokunma: her parmak kendi butonunu tutar (5 parmak ve üstü). Bir parmağın kalkması, kayması ya da
// telefonun dokunuşu yarıda kesmesi ötekileri etkilemez. Kaybolan bitiş olayları her yeni olayda e.touches ile mutabakat yapılarak kapatılır.
import { tikKur, avucKur } from './dokun.js';
export function dokunKur({ oyunda }) { const P = new Map(), IZ = [], AVUC = avucKur(); // P: parmak → { el, k, bit }
  const D = { P, AVUC, benim: (e, el) => [...(e.changedTouches || [])].filter(t => t.target === el || el.contains(t.target)), // aynı karede başka butona inen parmak sayılmaz
    iz(f) { IZ.push(f); }, // f(yaşayan parmaklar): joystick, bakış ve araç okları kendi parmağını bununla denetler
    // el: buton; bas(dokunuş, olay) ilk parmakta, bit() son parmak kalkınca; k: aynı işi yapan butonların ortak adı
    tut(el, k, bas, bit) { el.addEventListener('touchstart', e => { for (const t of D.benim(e, el)) { const ilk = ![...P.values()].some(q => q.k === k); P.set(t.identifier, { el, k, bit }); el.classList.add('on'); bas(t, e, ilk); } e.preventDefault(); e.stopPropagation(); }, { passive: false }); },
    birak(ids) { for (const id of ids) { const q = P.get(id); if (!q) continue; P.delete(id); const L = [...P.values()]; if (!L.some(o => o.el === q.el)) q.el.classList.remove('on'); if (!L.some(o => o.k === q.k)) q.bit?.(); } },
    hepsi() { D.birak([...P.keys()]); for (const f of IZ) f(new Set(), true); TIK.sil(); } };
  const uz = e => { const c = new Set([...e.touches].map(t => t.identifier)); if (e.type === 'touchstart') for (const t of e.changedTouches) c.delete(t.identifier); D.birak([...P.keys()].filter(i => !c.has(i))); AVUC.sil(c); for (const f of IZ) f(c); };
  for (const o of ['touchstart', 'touchend', 'touchcancel']) addEventListener(o, uz, { capture: true, passive: true });
  addEventListener('blur', () => setTimeout(() => { if (!document.hasFocus()) D.hepsi(); }, 350)); /* (79) odak bir an gidip gelirse basılı parmaklar sürer, karakter durmaz */ document.addEventListener('visibilitychange', () => { if (document.hidden) D.hepsi(); });
  const TIK = tikKur({ oyunda }); // yalnız 'click' dinleyen butonlar: başka parmak ekrandayken de çalışır (lobi ve maç)
  // çift dokunuşta yakınlaştırma, seçim ve uzun basış menüsü oyunda yok
  document.addEventListener('dblclick', e => { if (oyunda() && !e.target.closest?.('input,textarea')) e.preventDefault(); }, { passive: false }); document.addEventListener('contextmenu', e => { if (oyunda() && e.pointerType !== 'mouse' && !e.target.closest?.('input,textarea')) e.preventDefault(); }); document.addEventListener('selectstart', e => { if (oyunda() && !e.target.closest?.('input,textarea,[contenteditable]')) e.preventDefault(); });
  return D; }

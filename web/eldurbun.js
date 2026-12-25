// SON CEPHE – çift gözlü el dürbünü: herkeste vardır, silahsızken de çalışır. Yalnız büyütür; duvar arkasını ya da kişinin yerini göstermez.
// Düğmeye (ya da tuşa) basınca göze gelir, yine basınca iner. Ateş, nişan, koşu, zıplama, araç ve yaralanma dürbünü indirir.
export const BUYUTME = [4, 8, 16], EN_UZAK = 500;
const YOL = 'M0,-335A450,450 0 1 1 0,335A450,450 0 1 1 0,-335Z'; // kesişen iki dairenin dış çizgisi (yarıçap 450, merkezler ±300)
function camSvg() { let c = ''; // ortada mil çizgileri: 10 mil arayla kısa, 50'de uzun
  for (let i = -5; i <= 5; i++) if (i) { const u = i % 5 ? 9 : 17; c += `M${i * 42},${-u}V${u}M${-u * .8},${i * 42}H${u * .8}`; }
  return `<svg viewBox="-760 -460 1520 920" preserveAspectRatio="xMidYMid meet" aria-hidden="true"><defs><radialGradient id="eldG" gradientUnits="userSpaceOnUse" cx="0" cy="0" r="760"><stop offset=".62" stop-color="#05070a" stop-opacity="0"/><stop offset="1" stop-color="#05070a" stop-opacity=".62"/></radialGradient></defs>`
    + `<path d="${YOL}" fill="url(#eldG)"/><path d="M-6000,-6000H6000V6000H-6000Z${YOL}" fill="#050607" fill-rule="evenodd"/>`
    + [[46, .16], [30, .24], [16, .4], [6, .8]].map(([w, o]) => `<path d="${YOL}" fill="none" stroke="#050607" stroke-width="${w}" stroke-opacity="${o}"/>`).join('')
    + `<path d="M-250,0H-14M14,0H250M0,-250V-14M0,14V250${c}" fill="none" stroke="#0b0d0f" stroke-opacity=".82" stroke-width="2.600"/><circle r="3.200" fill="#e5231b"/></svg>`; }
export function elDurbunKur(C) { // C: { $, player(), state(), editing(), ates(), nisan(), kosu(), nisanBirak(), isin(o, d, en), camera, ses() }
  const k = C.$('elD'), b = C.$('bElD'); k.innerHTML = camSvg() + '<div class="eM"></div><button class="eY" aria-label="Yakınlaştır"></button>'; const mE = k.querySelector('.eM'), yE = k.querySelector('.eY');
  const E = { acik: false, k: 0, z: 1, m: 0 }; let mT = 0;
  const olur = () => { const p = C.player(); return C.state() === 'game' && !C.editing() && !!p?.alive && !p.downed && p.state === 'ground' && !p.vehicle && !p.climb && !p.su && !p.nd && !p.heal && !document.body.classList.contains('havanda'); };
  const yaz = () => { yE.textContent = BUYUTME[E.z] + 'x'; };
  function ayar(on) { if (on === E.acik || on && !olur()) return; E.acik = on; if (on) { C.nisanBirak(); mT = 0; } C.ses(on); b.classList.toggle('on', on); b.setAttribute('aria-pressed', on); k.classList.toggle('on', on); document.body.classList.toggle('eldurbun', on); yaz(); }
  function yakin(d) { E.z = d ? Math.max(0, Math.min(BUYUTME.length - 1, E.z + d)) : (E.z + 1) % BUYUTME.length; yaz(); }
  yE.addEventListener('touchstart', e => { yakin(); e.preventDefault(); e.stopPropagation(); }, { passive: false }); yE.addEventListener('click', () => yakin());
  // her kare, oyuncu ateşi işlenmeden önce
  function kare(dt) { if (E.acik) { const p = C.player(); if (!olur()) ayar(false); else if (C.ates()) { p.atesK = true; ayar(false); } /* dürbünü indiren dokunuş mermi atmaz */ else if (C.nisan() || C.kosu() || (p.curSpeed || 0) > 6.2 || !p.onGround && p.vel.y > 1.5) ayar(false); }
    E.k += ((E.acik ? 1 : 0) - E.k) * (1 - Math.exp(-dt * 12)); if (E.k < .004) E.k = 0; if (!E.acik) return;
    const n = performance.now(); if (n < mT) return; mT = n + 200; const q = C.camera, d = q.getWorldDirection(E.v ||= q.position.clone()), m = C.isin(q.position, d, EN_UZAK); if (m === E.m) return; E.m = m; mE.textContent = m ? m + ' m' : EN_UZAK + '+ m'; }
  return Object.assign(E, { kare, ayar, bas: () => ayar(!E.acik), yakin, buyut: () => E.acik ? BUYUTME[E.z] : 1, olur }); }
